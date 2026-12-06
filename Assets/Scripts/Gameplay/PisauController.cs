using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Pisau dapur manis, sama dengan dapur telur: ketuk pisau = terpegang & mengikuti kursor (klik kanan / Esc = kembali).
/// Selama dipegang muncul garis bantu di martabak; tekan-seret di mana saja di talenan (seperti AreaPotong dapur telur):
/// seretan pertama ke atas/bawah = sayatan tegak, ke samping = mendatar, garis pratinjau mengikuti pisau, dilepas = terpotong.
/// Pisau tetap dipegang sesudah memotong.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(Image))]
public class PisauController : MonoBehaviour, IPointerClickHandler
{
    public static PisauController Dipegang { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic() => Dipegang = null;

    [Header("Pengaturan Potong")]
    [SerializeField] private float sudutSaatMemotong = -18f;
    [Tooltip("Titik mata pisau (lokal) yang ditaruh tepat di kursor.")]
    [SerializeField] private Vector2 offsetMataPisau = new Vector2(-80f, 0f);
    [Tooltip("Sama dengan dapur telur: sayatan_horizontal & garis_bantu_horizontal (diputar sesuai arah potong).")]
    [SerializeField] private Sprite spriteSayatan;
    [SerializeField] private Sprite spriteGarisBantu;
    [Tooltip("Seretan minimal untuk menentukan arah, relatif lebar martabak (sama dengan dapur telur).")]
    [SerializeField, Range(0.01f, 0.5f)] private float arahMinimal = 0.05f;

    [Header("Audio & Visual Feedback")]
    [SerializeField] private AudioClip suaraPotong;
    [SerializeField, Range(0f, 1f)] private float volumeSuaraPotong = 0.65f;
    [SerializeField, Min(0.05f)] private float durasiKembali = 0.24f;

    private RectTransform rectTransform;
    private Image gambarPisau;
    private CanvasGroup canvasGroup;
    private Canvas rootCanvas;
    private RectTransform rootCanvasRect;
    private Camera canvasCamera;
    private AudioSource audioSource;

    private Transform parentAsal;
    private int siblingAsal;
    private Vector2 anchoredAsal;
    private Vector3 skalaAsal;
    private Quaternion rotasiAsal;

    private MartabakSurface martabakBerpanduan;
    private MartabakSurface martabakDisayat;
    private Vector2 awalGesek;
    private int arahTerkunci;   // 0 = belum terbaca, 1 = tegak, 2 = mendatar

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        gambarPisau = GetComponent<Image>();
        if (gambarPisau != null) gambarPisau.raycastTarget = true;

        parentAsal = transform.parent;
        siblingAsal = transform.GetSiblingIndex();
        anchoredAsal = rectTransform.anchoredPosition;
        skalaAsal = rectTransform.localScale;
        rotasiAsal = rectTransform.localRotation;

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

        var c = GetComponentInParent<Canvas>();
        if (c != null)
        {
            rootCanvas = c.rootCanvas;
            rootCanvasRect = rootCanvas.transform as RectTransform;
            canvasCamera = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;
        }

        SiapkanAudioPotong();
    }

    private void OnDestroy()
    {
        if (Dipegang == this) Dipegang = null;
    }

    private void Update()
    {
        var m = MartabakSurface.MartabakDiMejaKerja;
        if (Dipegang == this)
        {
            if (BatalDitekan() || (DapurManis.I != null && !DapurManis.I.TampilAktif))
            {
                Kembalikan();
                return;
            }
            IkutiKursor();
            // garis bantu ikut muncul/hilang bila martabak di talenan berganti atau baru selesai dilipat
            var target = m != null && m.BisaDipotong ? m : null;
            if (target != martabakBerpanduan)
            {
                if (martabakBerpanduan != null) martabakBerpanduan.TampilkanPanduanPotong(false);
                if (target != null) target.TampilkanPanduanPotong(true, spriteGarisBantu);
                martabakBerpanduan = target;
            }
            BacaGesekan(target);
            return;
        }

        // Beri highlight halus pada pisau jika ada martabak siap potong di talenan
        if (gambarPisau == null) return;
        if (m != null && m.BisaDipotong)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 4.5f);
            gambarPisau.color = Color.Lerp(Color.white, new Color(1f, 0.96f, 0.72f, 1f), pulse);
        }
        else
        {
            gambarPisau.color = Color.white;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || Dipegang != null) return;
        Pegang();
    }

    private void Pegang()
    {
        if (ToppingPrepManager.Instance != null) ToppingPrepManager.Instance.LepasTopping();
        StopAllCoroutines();
        Dipegang = this;
        martabakBerpanduan = null;
        if (gambarPisau != null) gambarPisau.color = Color.white;

        Transform layerAtas = (KitchenPanController.Instance != null && KitchenPanController.Instance.DragOverlayLayer != null)
            ? KitchenPanController.Instance.DragOverlayLayer
            : (rootCanvas != null ? rootCanvas.transform : transform.parent);
        transform.SetParent(layerAtas, true);
        transform.SetAsLastSibling();
        rectTransform.localScale = skalaAsal * 1.08f;
        rectTransform.localRotation = Quaternion.Euler(0f, 0f, sudutSaatMemotong);
        canvasGroup.blocksRaycasts = false;   // klik & gesekan tembus ke martabak di bawahnya
        IkutiKursor();
    }

    public static void LepasYangDipegang()
    {
        if (Dipegang != null) Dipegang.Kembalikan();
    }

    private void Kembalikan()
    {
        if (martabakBerpanduan != null) martabakBerpanduan.TampilkanPanduanPotong(false);
        if (martabakDisayat != null) martabakDisayat.TampilkanPratinjauPotong(false, false, 0f, null);
        martabakBerpanduan = martabakDisayat = null;
        Dipegang = null;
        canvasGroup.blocksRaycasts = true;
        StartCoroutine(AnimasiKembaliKeMejaPotong());
    }

    private void IkutiKursor()
    {
        if (rootCanvasRect == null) return;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(rootCanvasRect, PosisiPointer(), canvasCamera, out Vector3 dunia))
            rectTransform.position = dunia - rectTransform.TransformVector(offsetMataPisau);
    }

    // ==================== GESEKAN ====================

    // Dibaca langsung dari pointer, jadi tekan boleh mulai di luar martabak asal masih di talenan (area kerja).
    private void BacaGesekan(MartabakSurface target)
    {
        if (!TekanSekarang(out bool ditekan, out bool dilepas)) return;
        Vector2 layar = PosisiPointer();
        if (ditekan && martabakDisayat == null)
        {
            if (target != null && DiAreaPotong(target, layar)) MulaiGesek(target, layar);
            return;
        }
        if (martabakDisayat == null) return;
        if (dilepas) AkhiriGesek(layar);
        else Gesek(layar);
    }

    private bool DiAreaPotong(MartabakSurface m, Vector2 layar)
    {
        if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)m.transform, layar, canvasCamera)) return true;
        return m.transform.parent is RectTransform area && RectTransformUtility.RectangleContainsScreenPoint(area, layar, canvasCamera);
    }

    // false = tidak ada pointer. ditekan = baru ditekan frame ini, dilepas = baru dilepas frame ini.
    private static bool TekanSekarang(out bool ditekan, out bool dilepas)
    {
#if ENABLE_INPUT_SYSTEM
        var p = Pointer.current;
        ditekan = p != null && p.press.wasPressedThisFrame;
        dilepas = p != null && p.press.wasReleasedThisFrame;
        return p != null && (ditekan || dilepas || p.press.isPressed);
#else
        ditekan = Input.GetMouseButtonDown(0);
        dilepas = Input.GetMouseButtonUp(0);
        return ditekan || dilepas || Input.GetMouseButton(0);
#endif
    }

    public void MulaiGesek(MartabakSurface m, Vector2 layarTekan)
    {
        martabakDisayat = m;
        awalGesek = layarTekan;
        arahTerkunci = 0;
    }

    public void Gesek(Vector2 layar)
    {
        if (martabakDisayat == null) return;
        if (Arahkan(martabakDisayat, layar, out bool vertikal, out float posisi))
            martabakDisayat.TampilkanPratinjauPotong(true, vertikal, posisi, spriteSayatan);
        else
            martabakDisayat.TampilkanPratinjauPotong(false, false, 0f, null);
    }

    // Dilepas: langsung terpotong di posisi garis terakhir (lepas di luar martabak = batal).
    public void AkhiriGesek(Vector2 layar)
    {
        var m = martabakDisayat;
        martabakDisayat = null;
        if (m == null) return;
        m.TampilkanPratinjauPotong(false, false, 0f, null);
        if (Arahkan(m, layar, out bool vertikal, out float posisi) && m.Potong(vertikal, posisi, spriteSayatan)) MainkanSuaraPotong();
    }

    // Arah dikunci dari seretan pertama (lebih tegak = tegak, lebih mendatar = mendatar); sesudah itu garis mengikuti pisau.
    private bool Arahkan(MartabakSurface m, Vector2 layar, out bool vertikal, out float posisi)
    {
        var mrt = (RectTransform)m.transform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(mrt, awalGesek, canvasCamera, out Vector2 a);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(mrt, layar, canvasCamera, out Vector2 b);
        if (arahTerkunci == 0 && (b - a).magnitude / Mathf.Max(1f, mrt.rect.width) >= arahMinimal)
            arahTerkunci = Mathf.Abs(b.y - a.y) > Mathf.Abs(b.x - a.x) ? 1 : 2;
        vertikal = arahTerkunci == 1;
        posisi = 0f;
        return arahTerkunci != 0 && m.PosisiPotong(vertikal, b, out posisi);
    }

    private static Vector2 PosisiPointer()
    {
#if ENABLE_INPUT_SYSTEM
        if (Pointer.current != null) return Pointer.current.position.ReadValue();
        if (Mouse.current != null) return Mouse.current.position.ReadValue();
        return Vector2.zero;
#else
        return Input.mousePosition;
#endif
    }

    private static bool BatalDitekan()
    {
#if ENABLE_INPUT_SYSTEM
        return (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            || (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1);
#endif
    }

    private IEnumerator AnimasiKembaliKeMejaPotong()
    {
        Vector3 posMulai = rectTransform.position;
        Quaternion rotMulai = rectTransform.localRotation;
        Vector3 skalaMulai = rectTransform.localScale;

        float t = 0f;
        while (t < durasiKembali)
        {
            t += Time.deltaTime;
            float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / durasiKembali));
            Vector3 posTarget = HitungPosisiWorldAsal();
            rectTransform.position = Vector3.Lerp(posMulai, posTarget, u);
            rectTransform.localRotation = Quaternion.Lerp(rotMulai, rotasiAsal, u);
            rectTransform.localScale = Vector3.Lerp(skalaMulai, skalaAsal, u);
            yield return null;
        }

        if (parentAsal != null)
        {
            transform.SetParent(parentAsal, false);
            transform.SetSiblingIndex(siblingAsal);
        }

        rectTransform.anchoredPosition = anchoredAsal;
        rectTransform.localRotation = rotasiAsal;
        rectTransform.localScale = skalaAsal;
    }

    private Vector3 HitungPosisiWorldAsal()
    {
        if (parentAsal is RectTransform parentRt)
        {
            var pSblm = transform.parent;
            var posSblm = rectTransform.position;
            transform.SetParent(parentRt, false);
            rectTransform.anchoredPosition = anchoredAsal;
            Vector3 hasil = rectTransform.position;
            transform.SetParent(pSblm, true);
            rectTransform.position = posSblm;
            return hasil;
        }
        return parentAsal != null ? parentAsal.TransformPoint(anchoredAsal) : (Vector3)anchoredAsal;
    }

    private void SiapkanAudioPotong()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        // Jika belum ada aset suara potong eksternal, sintesis suara iris pisau singkat agar selalu ada feedback audio
        if (suaraPotong == null)
        {
            int sampleRate = 22050;
            int samples = Mathf.RoundToInt(sampleRate * 0.095f);
            float[] data = new float[samples];
            System.Random rng = new System.Random(42);
            for (int i = 0; i < samples; i++)
            {
                float progress = (float)i / samples;
                float env = Mathf.Exp(-progress * 18f);
                float crisp = ((float)rng.NextDouble() * 2f - 1f) * 0.55f;
                float thud = Mathf.Sin(2f * Mathf.PI * 145f * (i / (float)sampleRate)) * 0.45f;
                data[i] = (crisp + thud) * env;
            }
            suaraPotong = AudioClip.Create("SliceSFX_Runtime", samples, 1, sampleRate, false);
            suaraPotong.SetData(data, 0);
        }
    }

    private void MainkanSuaraPotong()
    {
        if (audioSource != null && suaraPotong != null)
        {
            audioSource.pitch = Random.Range(0.94f, 1.08f);
            audioSource.PlayOneShot(suaraPotong, volumeSuaraPotong);
        }
    }
}
