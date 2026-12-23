using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Mengelola pilihan topping aktif (pilih-lalu-tabur ala Good Pizza, Great Pizza),
/// ikon kecil mengikuti kursor, dan visual feedback pada wadah topping yang aktif.
/// </summary>
[DisallowMultipleComponent]
public class ToppingPrepManager : MonoBehaviour
{
    public static ToppingPrepManager Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic() => Instance = null;

    [Header("Referensi Canvas")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform parentIkonKursor;

    [Header("Konfigurasi Topping")]
    [SerializeField] private List<KonfigurasiTopping> daftarKonfigurasi = new List<KonfigurasiTopping>();

    [Header("Lipat Martabak")]
    [Tooltip("Martabak terlipat seperti hasil akhir (setengah lingkaran di belahan bawah kanvas, ukuran kanvas sama dengan gambar martabak). Kosong = gambar martabak digelapkan.")]
    [SerializeField] private Sprite spriteKulitLipat;
    public Sprite SpriteKulitLipat => spriteKulitLipat;

    [Header("Ikon Kursor Saat Topping Aktif")]
    [SerializeField, Min(16f)] private float ukuranIkonKursor = 72f;
    [SerializeField] private Vector2 offsetIkonKursor = new Vector2(28f, -24f);

    private readonly List<WadahTopping> semuaWadah = new List<WadahTopping>();
    private WadahTopping wadahAktif;
    private KonfigurasiTopping konfigurasiAktif;

    private RectTransform rootCanvasRect;
    private Camera canvasCamera;
    private RectTransform ikonKursorRect;
    private Image ikonKursorImage;

    public JenisTopping ToppingAktif => konfigurasiAktif != null ? konfigurasiAktif.jenis : JenisTopping.None;
    public KonfigurasiTopping KonfigurasiAktif => konfigurasiAktif;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        if (GetComponent<MeteranTakaran>() == null) gameObject.AddComponent<MeteranTakaran>();

        if (canvas == null) canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            var root = canvas.rootCanvas;
            rootCanvasRect = canvas.transform as RectTransform;
            canvasCamera = root.renderMode == RenderMode.ScreenSpaceOverlay ? null : root.worldCamera;
        }

        BuatIkonKursor();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (ikonKursorRect != null) Destroy(ikonKursorRect.gameObject);
    }

    private void Update()
    {
        if (ToppingAktif == JenisTopping.None) return;
        if (DapurManis.I != null && !DapurManis.I.TampilAktif)
        {
            LepasTopping();
            return;
        }

        if (BatalDitekan())
        {
            LepasTopping();
            return;
        }

        PerbaruiPosisiIkonKursor();
    }

    public void DaftarkanWadah(WadahTopping wadah)
    {
        if (wadah != null && !semuaWadah.Contains(wadah))
        {
            semuaWadah.Add(wadah);
        }
    }

    public void HapusPendaftaranWadah(WadahTopping wadah)
    {
        semuaWadah.Remove(wadah);
        if (wadahAktif == wadah)
        {
            LepasTopping();
        }
    }

    public void ToggleTopping(WadahTopping wadah)
    {
        DataSuara.Putar(Suara.AmbilBahan);
        if (wadah == null) return;

        if (wadahAktif == wadah && ToppingAktif == wadah.Jenis)
        {
            LepasTopping();
            return;
        }

        PilihTopping(wadah);
    }

    public void PilihTopping(WadahTopping wadah)
    {
        if (wadah == null) return;

        var config = CariKonfigurasi(wadah.Jenis);
        if (config == null)
        {
            Debug.LogWarning($"[ToppingPrepManager] Konfigurasi untuk topping {wadah.Jenis} belum diisi.", this);
            return;
        }

        PisauController.LepasYangDipegang();   // satu tangan: memilih topping = pisau dikembalikan
        wadahAktif = wadah;
        konfigurasiAktif = config;

        for (int i = 0; i < semuaWadah.Count; i++)
        {
            if (semuaWadah[i] != null)
            {
                semuaWadah[i].SetTerpilih(semuaWadah[i] == wadahAktif);
            }
        }

        if (ikonKursorImage != null && ikonKursorRect != null)
        {
            ikonKursorImage.sprite = config.spriteIkonKursor != null ? config.spriteIkonKursor : config.spriteTaburan;
            ikonKursorRect.sizeDelta = Vector2.one * (config.ukuranIkon > 0f ? config.ukuranIkon : ukuranIkonKursor);
            ikonKursorRect.SetAsLastSibling();
            ikonKursorRect.gameObject.SetActive(ikonKursorImage.sprite != null);
            PerbaruiPosisiIkonKursor();
        }
    }

    // Topping yang dipegang dibuang ke tong: salinan ikon kursor untuk animasi, lalu lepas.
    public RectTransform BuangTopping()
    {
        RectTransform salinan = null;
        if (ikonKursorRect != null && ikonKursorRect.gameObject.activeSelf)
            salinan = (RectTransform)Instantiate(ikonKursorRect.gameObject, ikonKursorRect.parent).transform;
        LepasTopping();
        return salinan;
    }

    public void LepasTopping()
    {
        wadahAktif = null;
        konfigurasiAktif = null;

        for (int i = 0; i < semuaWadah.Count; i++)
        {
            if (semuaWadah[i] != null)
            {
                semuaWadah[i].SetTerpilih(false);
            }
        }

        if (ikonKursorRect != null)
        {
            ikonKursorRect.gameObject.SetActive(false);
        }
    }

    public KonfigurasiTopping CariKonfigurasi(JenisTopping jenis)
    {
        for (int i = 0; i < daftarKonfigurasi.Count; i++)
        {
            if (daftarKonfigurasi[i] != null && daftarKonfigurasi[i].jenis == jenis)
            {
                return daftarKonfigurasi[i];
            }
        }
        return null;
    }

    private void BuatIkonKursor()
    {
        if (canvas == null) return;

        Transform induk = parentIkonKursor != null ? (Transform)parentIkonKursor : canvas.transform;
        var go = new GameObject("HeldToppingCursor_Runtime",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(induk, false);

        ikonKursorRect = go.GetComponent<RectTransform>();
        ikonKursorRect.anchorMin = new Vector2(0.5f, 0.5f);
        ikonKursorRect.anchorMax = new Vector2(0.5f, 0.5f);
        ikonKursorRect.pivot = new Vector2(0.5f, 0.5f);
        ikonKursorRect.sizeDelta = new Vector2(ukuranIkonKursor, ukuranIkonKursor);

        ikonKursorImage = go.GetComponent<Image>();
        ikonKursorImage.preserveAspect = true;
        ikonKursorImage.raycastTarget = false;

        go.SetActive(false);
    }

    private void PerbaruiPosisiIkonKursor()
    {
        if (ikonKursorRect == null || rootCanvasRect == null) return;

        RectTransform ruangAcuan = ikonKursorRect.parent as RectTransform ?? rootCanvasRect;
        Vector2 posisiPointer = PosisiPointer();
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                ruangAcuan, posisiPointer, canvasCamera, out Vector2 lokal))
        {
            ikonKursorRect.anchoredPosition = lokal + (konfigurasiAktif != null && konfigurasiAktif.ukuranIkon > 0f ? konfigurasiAktif.offsetIkon : offsetIkonKursor);
            ikonKursorRect.SetAsLastSibling();
        }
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
        bool esc = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool klikKanan = Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
        return esc || klikKanan;
#else
        return Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1);
#endif
    }
}
