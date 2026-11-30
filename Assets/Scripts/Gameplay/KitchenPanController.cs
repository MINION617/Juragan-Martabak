using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Mengatur pergeseran layar/dapur secara horizontal sesuai lebar lantai dapur saat ini
/// (dari area kiri: Tong Sampah & Meja Utama, hingga area kanan: Kompor Martabak Manis).
/// Otomatis menonaktifkan tombol panah < atau > saat mencapai batas ujung kiri/kanan.
/// </summary>
[DisallowMultipleComponent]
public class KitchenPanController : MonoBehaviour
{
    public static KitchenPanController Instance { get; private set; }
    public static bool SedangMenyeretItem { get; set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic()
    {
        Instance = null;
        SedangMenyeretItem = false;
    }

    [Header("Referensi Area Dapur")]
    [SerializeField] private RectTransform dapurWorldContainer;
    [SerializeField] private RectTransform dragOverlayLayer;
    [SerializeField] private RectTransform referensiLantaiDapur;

    [Header("Batas Pergeseran Horizontal (Pos X)")]
    [SerializeField] private bool hitungBatasOtomatisDariLantai = true;
    [SerializeField] private float batasMinX = 0f;
    [SerializeField] private float batasMaxX = 1735.25f;

    [Header("Kecepatan & Kehalusan Geser")]
    [SerializeField, Min(0.01f)] private float waktuHalus = 0.12f;
    [SerializeField, Min(100f)] private float langkahKlikTombol = 900f;
    [SerializeField, Min(200f)] private float kecepatanTahanTombol = 1500f;
    [SerializeField, Min(200f)] private float kecepatanAutoPanTepi = 1350f;
    [SerializeField, Min(30f)] private float lebarZonaTepiLayar = 125f;

    [Header("Tombol Navigasi UI")]
    [SerializeField] private Button tombolKiri;
    [SerializeField] private Button tombolKanan;

    private float targetPanX;
    private float posisiPanX;
    private float kecepatanDamp;
    private int arahTombolDitahan;

    public RectTransform DapurWorldContainer => dapurWorldContainer;
    public RectTransform DragOverlayLayer => dragOverlayLayer;
    public float PosisiPanX => posisiPanX;
    public float BatasMinX => batasMinX;
    public float BatasMaxX => batasMaxX;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        SedangMenyeretItem = false;

        HitungBatasDariLantaiJikaPerlu();

        if (dapurWorldContainer != null)
        {
            posisiPanX = Mathf.Clamp(-dapurWorldContainer.anchoredPosition.x, batasMinX, batasMaxX);
            targetPanX = posisiPanX;
            TerapkanPosisi();
        }
        PerbaruiStatusTombolUI();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        SedangMenyeretItem = false;
    }

    private void Update()
    {
        if (DapurManis.I != null && !DapurManis.I.TampilAktif)
        {
            arahTombolDitahan = 0;
            return;
        }

        float dt = Time.deltaTime;

        float inputArah = arahTombolDitahan;
        if (Mathf.Approximately(inputArah, 0f))
        {
            inputArah = BacaInputKeyboardHorizontal();
        }

        if (!Mathf.Approximately(inputArah, 0f))
        {
            targetPanX = Mathf.Clamp(targetPanX + inputArah * kecepatanTahanTombol * dt, batasMinX, batasMaxX);
        }

        // Auto-pan saat menyeret Teko Adonan / Martabak mendekati tepi kiri atau kanan layar
        if (SedangMenyeretItem)
        {
            Vector2 pointer = BacaPosisiPointer();
            float lebarLayar = Mathf.Max(1f, Screen.width);
            if (pointer.x >= 0f && pointer.x <= lebarZonaTepiLayar)
            {
                float faktor = 1f - Mathf.Clamp01(pointer.x / lebarZonaTepiLayar);
                targetPanX = Mathf.Clamp(targetPanX - kecepatanAutoPanTepi * (0.45f + 0.55f * faktor) * dt, batasMinX, batasMaxX);
            }
            else if (pointer.x <= lebarLayar && pointer.x >= lebarLayar - lebarZonaTepiLayar)
            {
                float faktor = 1f - Mathf.Clamp01((lebarLayar - pointer.x) / lebarZonaTepiLayar);
                targetPanX = Mathf.Clamp(targetPanX + kecepatanAutoPanTepi * (0.45f + 0.55f * faktor) * dt, batasMinX, batasMaxX);
            }
        }

        posisiPanX = Mathf.SmoothDamp(posisiPanX, targetPanX, ref kecepatanDamp, waktuHalus);
        if (Mathf.Abs(posisiPanX - targetPanX) < 0.15f)
        {
            posisiPanX = targetPanX;
        }

        TerapkanPosisi();
        PerbaruiStatusTombolUI();
    }

    public void GeserDenganDeltaLayar(float deltaLayarX)
    {
        if (SedangMenyeretItem) return;
        targetPanX = Mathf.Clamp(targetPanX - deltaLayarX, batasMinX, batasMaxX);
    }

    public void KlikGeserKiri()
    {
        targetPanX = Mathf.Clamp(targetPanX - langkahKlikTombol, batasMinX, batasMaxX);
    }

    public void KlikGeserKanan()
    {
        targetPanX = Mathf.Clamp(targetPanX + langkahKlikTombol, batasMinX, batasMaxX);
    }

    public void SetTahanTombol(int arah)
    {
        arahTombolDitahan = Mathf.Clamp(arah, -1, 1);
    }

    public void FokusKePosisiX(float xTarget)
    {
        targetPanX = Mathf.Clamp(xTarget, batasMinX, batasMaxX);
    }

    private void TerapkanPosisi()
    {
        if (dapurWorldContainer == null) return;
        Vector2 pos = dapurWorldContainer.anchoredPosition;
        pos.x = -posisiPanX;
        dapurWorldContainer.anchoredPosition = pos;
    }

    private void PerbaruiStatusTombolUI()
    {
        bool diUjungKiri = posisiPanX <= batasMinX + 1.5f;
        bool diUjungKanan = posisiPanX >= batasMaxX - 1.5f;

        if (diUjungKiri && arahTombolDitahan < 0) arahTombolDitahan = 0;
        if (diUjungKanan && arahTombolDitahan > 0) arahTombolDitahan = 0;

        if (tombolKiri != null)
        {
            tombolKiri.interactable = !diUjungKiri;
        }
        if (tombolKanan != null)
        {
            tombolKanan.interactable = !diUjungKanan;
        }
    }

    private void HitungBatasDariLantaiJikaPerlu()
    {
        if (!hitungBatasOtomatisDariLantai || referensiLantaiDapur == null) return;

        var canvas = GetComponentInParent<Canvas>();
        RectTransform canvasRt = canvas != null ? canvas.rootCanvas.transform as RectTransform : null;
        float lebarViewport = canvasRt != null && canvasRt.rect.width > 0f ? canvasRt.rect.width : 1920f;
        float separuhViewport = lebarViewport * 0.5f;

        float tengahLantaiX = referensiLantaiDapur.anchoredPosition.x;
        float separuhLantai = referensiLantaiDapur.rect.width * 0.5f;

        float tepiKiriLantai = tengahLantaiX - separuhLantai;
        float tepiKananLantai = tengahLantaiX + separuhLantai;

        float minHitung = tepiKiriLantai + separuhViewport;
        float maxHitung = tepiKananLantai - separuhViewport;
        if (maxHitung >= minHitung)
        {
            batasMinX = minHitung;
            batasMaxX = maxHitung;
        }
    }

    private static float BacaInputKeyboardHorizontal()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return 0f;
        float v = 0f;
        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed) v -= 1f;
        if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed) v += 1f;
        return v;
#else
        return Input.GetAxisRaw("Horizontal");
#endif
    }

    private static Vector2 BacaPosisiPointer()
    {
#if ENABLE_INPUT_SYSTEM
        if (Pointer.current != null) return Pointer.current.position.ReadValue();
        if (Mouse.current != null) return Mouse.current.position.ReadValue();
        return new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
#else
        return Input.mousePosition;
#endif
    }
}
