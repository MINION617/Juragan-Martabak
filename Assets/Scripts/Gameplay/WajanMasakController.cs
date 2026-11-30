using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mengatur proses memasak di atas penggorengan:
/// - KomporMartabakManis (wajan kecil, menerima TekoAdonan)
/// - KomporMartabakTelor (wajan besar, menerima Adonan Bulat / Pipih)
/// Mengatur progres waktu: Baru Dituang -> Setengah Matang -> Matang (zona hijau) -> Peringatan -> Gosong
/// beserta Progress Bar Kematangan di atas kompor dan animasi asap panas.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class WajanMasakController : MonoBehaviour
{
    [Header("Jenis Wajan")]
    [SerializeField] private TipeAdonan tipeWajan = TipeAdonan.AdonanCairManis;
    [Tooltip("Ukuran martabak di wajan sebagai bagian dari ukuran wajan (x lebar, y tinggi), jadi ikut membesar/mengecil bersama wajan.")]
    [SerializeField] private Vector2 rasioMartabakDiWajan = new Vector2(0.77f, 0.70f);
    [SerializeField] private Vector2 offsetPosisiMartabak = new Vector2(0f, -6f);

    [Header("Sprite Tahapan Kematangan")]
    [SerializeField] private Sprite spriteBaruDituang;
    [SerializeField] private Sprite spriteSetengahMatang;
    [SerializeField] private Sprite spriteMatang;
    [SerializeField] private Sprite spriteGosong;
    [Tooltip("Cincin pinggiran martabak (tengah transparan) yang digambar di atas topping supaya topping terlihat di dalam martabak.")]
    [SerializeField] private Sprite spriteKerakMatang;
    [SerializeField] private Sprite spriteKerakGosong;

    [Header("Timer Memasak (Detik)")]
    [SerializeField, Min(0.5f)] private float waktuKeSetengahMatang = 3.5f;
    [SerializeField, Min(1f)] private float waktuKeMatang = 9.0f;
    [SerializeField, Min(2f)] private float waktuKeGosong = 18.0f;

    [Header("Progress Bar Kematangan")]
    [SerializeField] private RectTransform barKematangan;
    [SerializeField] private Image isiBarKematangan;
    [SerializeField] private RectTransform zonaHijauIndikator;
    [SerializeField] private Color warnaMentah = new Color(0.90f, 0.90f, 0.90f, 1f);
    [SerializeField] private Color warnaSetengahMatang = new Color(1.00f, 0.80f, 0.20f, 1f);
    [SerializeField] private Color warnaMatang = new Color(0.35f, 0.85f, 0.30f, 1f);
    [SerializeField] private Color warnaPeringatanGosong = new Color(1.00f, 0.45f, 0.12f, 1f);
    [SerializeField] private Color warnaGosong = new Color(0.85f, 0.20f, 0.15f, 1f);
    [SerializeField, Range(0.55f, 0.95f)] private float rasioMulaiPeringatanGosong = 0.78f;

    [Header("Visual Asap Panas")]
    [SerializeField] private AsapPanciUI asapPanci;

    private RectTransform rectTransform;
    private Camera canvasCamera;
    private MartabakSurface martabakAktif;
    private float timerMasak;
    private bool sedangMemasak;
    private bool timerDijedaSementara;

    public TipeAdonan TipeWajan => tipeWajan;
    public RectTransform RectWajan => rectTransform;
    public Vector2 UkuranMartabakDiWajan => Vector2.Scale(((RectTransform)transform).rect.size, rasioMartabakDiWajan);
    public Vector2 OffsetPosisiMartabak => offsetPosisiMartabak;
    public MartabakSurface MartabakAktif => martabakAktif;
    public bool SedangKosong => martabakAktif == null;
    public float TimerMasak => timerMasak;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        var c = GetComponentInParent<Canvas>();
        if (c != null)
        {
            var root = c.rootCanvas;
            canvasCamera = root.renderMode == RenderMode.ScreenSpaceOverlay ? null : root.worldCamera;
        }

        var img = GetComponent<Image>();
        if (img != null) img.raycastTarget = true;

        if (asapPanci == null) asapPanci = GetComponentInChildren<AsapPanciUI>(true);
        if (barKematangan == null)
        {
            var barTr = transform.Find("BarMatang");
            if (barTr != null) barKematangan = barTr as RectTransform;
        }
        if (barKematangan != null && isiBarKematangan == null)
        {
            var isiTr = barKematangan.Find("Isi");
            if (isiTr != null) isiBarKematangan = isiTr.GetComponent<Image>();
        }
        if (barKematangan != null && zonaHijauIndikator == null)
        {
            var zonaTr = barKematangan.Find("ZonaHijau");
            if (zonaTr != null) zonaHijauIndikator = zonaTr as RectTransform;
        }

        SinkronkanZonaHijau();
        PerbaruiVisualBarKematangan();
    }

    private void Update()
    {
        if (sedangMemasak && martabakAktif != null && !timerDijedaSementara)
        {
            timerMasak += Time.deltaTime;
            PerbaruiTahapBerdasarkanTimer();
        }

        PerbaruiVisualBarKematangan();
    }

    public bool ApakahTitikDiAtasWajan(Vector2 screenPoint)
    {
        if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
        return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, screenPoint, canvasCamera);
    }

    public MartabakSurface BuatAdonanBaruDiWajan()
    {
        if (martabakAktif != null) return martabakAktif;

        var go = new GameObject(tipeWajan == TipeAdonan.AdonanCairManis ? "MartabakManis_Aktif" : "MartabakTelor_Aktif",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(MartabakSurface));
        go.transform.SetParent(rectTransform, false);

        if (asapPanci != null && asapPanci.transform.parent == rectTransform)
        {
            go.transform.SetSiblingIndex(asapPanci.transform.GetSiblingIndex());
        }

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = offsetPosisiMartabak;
        rt.sizeDelta = UkuranMartabakDiWajan;

        var surface = go.GetComponent<MartabakSurface>();
        Sprite spAwal = spriteBaruDituang != null ? spriteBaruDituang : spriteSetengahMatang;
        surface.Inisialisasi(tipeWajan, spAwal, false, 0f);
        surface.PasangKeWajan(this);

        martabakAktif = surface;
        timerMasak = 0f;
        sedangMemasak = false;
        timerDijedaSementara = false;

        if (asapPanci != null)
        {
            asapPanci.SetMode(AsapPanciUI.ModeAsap.MemasakRingan);
        }
        if (barKematangan != null)
        {
            barKematangan.SetAsLastSibling();
        }

        PerbaruiVisualBarKematangan();
        return surface;
    }

    public void MulaiProsesMemasak(MartabakSurface martabak)
    {
        if (martabak == null) return;

        martabakAktif = martabak;
        martabakAktif.transform.SetParent(rectTransform, false);
        if (asapPanci != null && asapPanci.transform.parent == rectTransform)
        {
            martabakAktif.transform.SetSiblingIndex(asapPanci.transform.GetSiblingIndex());
        }
        if (barKematangan != null)
        {
            barKematangan.SetAsLastSibling();
        }

        var rt = martabakAktif.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = offsetPosisiMartabak;
        rt.sizeDelta = UkuranMartabakDiWajan;
        rt.localScale = Vector3.one;

        martabakAktif.PasangKeWajan(this);
        timerMasak = 0f;
        sedangMemasak = true;
        timerDijedaSementara = false;

        PerbaruiTahapBerdasarkanTimer();
        PerbaruiVisualBarKematangan();
    }

    public void SetJedaSementaraSaatDiseret(bool dijeda)
    {
        timerDijedaSementara = dijeda;
    }

    public void KembalikanMartabakKeTengahWajan()
    {
        if (martabakAktif == null) return;

        martabakAktif.transform.SetParent(rectTransform, false);
        if (asapPanci != null && asapPanci.transform.parent == rectTransform)
        {
            martabakAktif.transform.SetSiblingIndex(asapPanci.transform.GetSiblingIndex());
        }
        if (barKematangan != null)
        {
            barKematangan.SetAsLastSibling();
        }

        var rt = martabakAktif.GetComponent<RectTransform>();
        rt.anchoredPosition = offsetPosisiMartabak;
        rt.localScale = Vector3.one;
        timerDijedaSementara = false;
    }

    public void LepasMartabakDariWajan(bool dibuangKeSampah)
    {
        martabakAktif = null;
        sedangMemasak = false;
        timerDijedaSementara = false;
        timerMasak = 0f;

        if (asapPanci != null)
        {
            asapPanci.SetMode(dibuangKeSampah
                ? AsapPanciUI.ModeAsap.Mati
                : AsapPanciUI.ModeAsap.SisaPanasTipis);
        }

        PerbaruiVisualBarKematangan();
    }

    private void SinkronkanZonaHijau()
    {
        if (zonaHijauIndikator == null || waktuKeGosong <= 0.1f) return;
        float mulaiHijau = Mathf.Clamp01(waktuKeMatang / waktuKeGosong);
        float batasPeringatan = Mathf.Clamp(rasioMulaiPeringatanGosong, mulaiHijau + 0.05f, 0.98f);
        zonaHijauIndikator.anchorMin = new Vector2(mulaiHijau, 0f);
        zonaHijauIndikator.anchorMax = new Vector2(batasPeringatan, 1f);
        zonaHijauIndikator.offsetMin = new Vector2(0f, 3f);
        zonaHijauIndikator.offsetMax = new Vector2(0f, -3f);
    }

    private void PerbaruiVisualBarKematangan()
    {
        if (barKematangan == null) return;

        bool tampil = martabakAktif != null;
        if (barKematangan.gameObject.activeSelf != tampil)
        {
            barKematangan.gameObject.SetActive(tampil);
        }
        if (!tampil || isiBarKematangan == null)
        {
            if (barKematangan.localScale != Vector3.one) barKematangan.localScale = Vector3.one;
            return;
        }

        float durasiTotal = Mathf.Max(1f, waktuKeGosong);
        float progres;
        if (!sedangMemasak)
        {
            // Saat adonan sedang dituang dari teko (0..5% awal bar)
            progres = Mathf.Lerp(0.02f, 0.06f, martabakAktif.ProgresTuang);
        }
        else
        {
            progres = Mathf.Clamp01(0.06f + 0.94f * (timerMasak / durasiTotal));
        }

        var rtIsi = isiBarKematangan.rectTransform;
        rtIsi.anchorMin = Vector2.zero;
        rtIsi.anchorMax = new Vector2(Mathf.Max(0.02f, progres), 1f);

        float waktuPeringatan = Mathf.Lerp(waktuKeMatang, durasiTotal, Mathf.Clamp01((rasioMulaiPeringatanGosong - (waktuKeMatang / durasiTotal)) / Mathf.Max(0.05f, 1f - (waktuKeMatang / durasiTotal))));
        if (waktuPeringatan <= waktuKeMatang) waktuPeringatan = Mathf.Lerp(waktuKeMatang, durasiTotal, 0.65f);

        if (martabakAktif.Tahap == TahapKematangan.Gosong || timerMasak >= durasiTotal)
        {
            isiBarKematangan.color = warnaGosong;
            barKematangan.localScale = Vector3.one;
        }
        else if (sedangMemasak && timerMasak >= waktuPeringatan)
        {
            // Peringatan sebelum Gosong: berkedip oranye-merah & berdenyut halus
            float kedip = Mathf.PingPong(Time.time * 6.5f, 1f);
            isiBarKematangan.color = Color.Lerp(warnaPeringatanGosong, warnaGosong, kedip);
            float denyut = 1f + 0.05f * kedip;
            barKematangan.localScale = new Vector3(denyut, denyut, 1f);
        }
        else if (martabakAktif.Tahap == TahapKematangan.Matang || (sedangMemasak && timerMasak >= waktuKeMatang))
        {
            // Zona hijau: Matang & siap diangkat ke meja kerja
            isiBarKematangan.color = warnaMatang;
            barKematangan.localScale = Vector3.one;
        }
        else if (martabakAktif.Tahap == TahapKematangan.SetengahMatang || (sedangMemasak && timerMasak >= waktuKeSetengahMatang))
        {
            isiBarKematangan.color = warnaSetengahMatang;
            barKematangan.localScale = Vector3.one;
        }
        else
        {
            isiBarKematangan.color = warnaMentah;
            barKematangan.localScale = Vector3.one;
        }
    }

    private void PerbaruiTahapBerdasarkanTimer()
    {
        if (martabakAktif == null) return;

        if (timerMasak >= waktuKeGosong)
        {
            if (martabakAktif.Tahap != TahapKematangan.Gosong)
            {
                martabakAktif.SetTahapKematangan(TahapKematangan.Gosong, spriteGosong, spriteKerakGosong);
            }
            if (asapPanci != null) asapPanci.SetMode(AsapPanciUI.ModeAsap.Gosong);
        }
        else if (timerMasak >= waktuKeMatang)
        {
            if (martabakAktif.Tahap != TahapKematangan.Matang)
            {
                martabakAktif.SetTahapKematangan(TahapKematangan.Matang, spriteMatang, spriteKerakMatang);
            }
            if (asapPanci != null) asapPanci.SetMode(AsapPanciUI.ModeAsap.MemasakPenuh);
        }
        else if (timerMasak >= waktuKeSetengahMatang)
        {
            if (martabakAktif.Tahap != TahapKematangan.SetengahMatang)
            {
                martabakAktif.SetTahapKematangan(TahapKematangan.SetengahMatang, spriteSetengahMatang);
            }
            if (asapPanci != null) asapPanci.SetMode(AsapPanciUI.ModeAsap.MemasakRingan);
        }
        else
        {
            Sprite spAwal = spriteBaruDituang != null ? spriteBaruDituang : spriteSetengahMatang;
            martabakAktif.SetTahapKematangan(TahapKematangan.Mentah, spAwal);
            if (asapPanci != null) asapPanci.SetMode(AsapPanciUI.ModeAsap.MemasakRingan);
        }
    }
}
