using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Mengatur proses memasak di atas penggorengan:
/// - KomporMartabakManis (wajan kecil, menerima TekoAdonan)
/// - KomporMartabakTelor (wajan besar, menerima Adonan Bulat / Pipih)
/// Mengatur progres waktu: Baru Dituang -> Setengah Matang -> Matang (zona hijau) -> Peringatan -> Gosong
/// beserta Progress Bar Kematangan di atas kompor dan animasi asap panas.
/// Wajan manis: adonan dituang jadi genangan → pemain meratakan (seret melingkar) → timer jalan →
/// saat setengah matang sarang (lubang) muncul bertahap → gula ditabur (TaburGulaController) → matang.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class WajanMasakController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic() { sudahDiberiTahuRatakan = false; sudahDiberiTahuGula = false; }
    private static bool sudahDiberiTahuRatakan, sudahDiberiTahuGula;

    [Header("Jenis Wajan")]
    [SerializeField] private TipeAdonan tipeWajan = TipeAdonan.AdonanCairManis;
    [Tooltip("Ukuran martabak di wajan sebagai bagian dari ukuran wajan (x lebar, y tinggi), jadi ikut membesar/mengecil bersama wajan.")]
    [SerializeField] private Vector2 rasioMartabakDiWajan = new Vector2(0.77f, 0.70f);
    [SerializeField] private Vector2 offsetPosisiMartabak = new Vector2(0f, -6f);
    [Tooltip("Bibir depan wajan (potongan gambar wajan) yang digambar di atas martabak, supaya martabak tampak di dalam wajan.")]
    [SerializeField] private RectTransform bibirDepanWajan;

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
    [Tooltip("Zona merah (menjelang gosong) di ujung kanan bar, gaya bar goreng dapur telur.")]
    [SerializeField] private RectTransform zonaMerahIndikator;
    [Tooltip("Sutil penunjuk yang bergerak kiri→kanan sesuai lama memasak. Kalau diisi, bar memakai gaya dapur telur (tanpa Isi).")]
    [SerializeField] private RectTransform penunjukBar;
    [SerializeField] private Color warnaMentah = new Color(0.90f, 0.90f, 0.90f, 1f);
    [SerializeField] private Color warnaSetengahMatang = new Color(1.00f, 0.80f, 0.20f, 1f);
    [SerializeField] private Color warnaMatang = new Color(0.35f, 0.85f, 0.30f, 1f);
    [SerializeField] private Color warnaPeringatanGosong = new Color(1.00f, 0.45f, 0.12f, 1f);
    [SerializeField] private Color warnaGosong = new Color(0.85f, 0.20f, 0.15f, 1f);
    [SerializeField, Range(0.55f, 0.95f)] private float rasioMulaiPeringatanGosong = 0.78f;

    [Header("Visual Asap Panas")]
    [SerializeField] private AsapPanciUI asapPanci;

    [Header("Ratakan Adonan (wajan manis)")]
    [Tooltip("Besar genangan adonan setelah dituang, dibanding martabak penuh.")]
    [SerializeField, Range(0.3f, 0.9f)] private float skalaGenangan = 0.55f;
    [Tooltip("Detik untuk meratakan; lewat dari ini adonan mengembang sendiri dan timer masak jalan.")]
    [SerializeField, Min(1f)] private float batasWaktuMeratakan = 6f;
    [Tooltip("Pertambahan rata per jarak gosok (dalam lebar martabak). 0,75 ≈ satu setengah sampai dua putaran di pinggir.")]
    [SerializeField, Min(0.05f)] private float lajuMeratakan = 0.75f;

    [Header("Gula Saat Bersarang (wajan manis)")]
    [Tooltip("Bagian sarang yang sudah muncul (0..1 sepanjang setengah matang) saat gula mulai dianggap pas.")]
    [SerializeField, Range(0f, 1f)] private float sarangPasGula = 0.6f;
    [Tooltip("Detik sesudah matang gula masih dianggap pas.")]
    [SerializeField, Min(0f)] private float toleransiGulaSesudahMatang = 2.5f;
    [SerializeField, Range(8, 80)] private int jumlahSarang = 38;


    private RectTransform rectTransform;
    private Camera canvasCamera;
    private MartabakSurface martabakAktif;
    private float timerMasak;
    private bool sedangMemasak;
    private bool timerDijedaSementara;

    private const int SektorRata = 8;
    private readonly float[] rataSektor = new float[SektorRata];
    private bool faseMeratakan;
    private float timerMeratakan;
    private bool sedangDigosok;
    private Vector2 titikGosokTerakhir;   // dinormalkan ke setengah ukuran martabak
    private RectTransform wadahSarang;
    private readonly List<RectTransform> sarang = new List<RectTransform>();
    private readonly List<float> ambangSarang = new List<float>();
    private bool gulaSudahDitabur;

    public TipeAdonan TipeWajan => tipeWajan;
    public RectTransform RectWajan => rectTransform;
    public Vector2 UkuranMartabakDiWajan => Vector2.Scale(((RectTransform)transform).rect.size, rasioMartabakDiWajan);
    public Vector2 OffsetPosisiMartabak => offsetPosisiMartabak;
    public MartabakSurface MartabakAktif => martabakAktif;
    public bool SedangKosong => martabakAktif == null;
    public float TimerMasak => timerMasak;
    public float SkalaGenangan => tipeWajan == TipeAdonan.AdonanCairManis ? skalaGenangan : 1f;
    public bool FaseMeratakan => faseMeratakan;
    public bool SudahDitaburGula => gulaSudahDitabur;
    // 0..1 sepanjang setengah matang; > 1 sesudah matang.
    public float ProgresSarang => (timerMasak - waktuKeSetengahMatang) / Mathf.Max(0.1f, waktuKeMatang - waktuKeSetengahMatang);
    public bool BisaDitaburGula => martabakAktif != null && sedangMemasak && !faseMeratakan && !gulaSudahDitabur
                                   && tipeWajan == TipeAdonan.AdonanCairManis && timerMasak >= waktuKeSetengahMatang;
    public bool SarangPasUntukGula => BisaDitaburGula && ProgresSarang >= sarangPasGula
                                      && timerMasak <= waktuKeMatang + toleransiGulaSesudahMatang;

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
        if (barKematangan != null && penunjukBar == null) penunjukBar = barKematangan.Find("Jalur/Penunjuk") as RectTransform;

        SinkronkanZonaHijau();
        PerbaruiVisualBarKematangan();
    }

    private void Update()
    {
        if (faseMeratakan && martabakAktif != null)
        {
            timerMeratakan += Time.deltaTime;
            PerbaruiVisualGenangan(false);
            if (timerMeratakan >= batasWaktuMeratakan) SelesaiMeratakan();
        }
        else if (sedangMemasak && martabakAktif != null && !timerDijedaSementara)
        {
            timerMasak += Time.deltaTime * DataItemToko.KaliMasakManis;
            PerbaruiTahapBerdasarkanTimer();
            PerbaruiSarang();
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
        TaruhBibirDiAtas(go.transform);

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
        TaruhBibirDiAtas(martabakAktif.transform);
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
        gulaSudahDitabur = false;
        HapusSarang();

        if (tipeWajan == TipeAdonan.AdonanCairManis)
        {
            // adonan masih genangan: pemain meratakan dulu, timer masak menunggu
            faseMeratakan = true;
            timerMeratakan = 0f;
            sedangDigosok = false;
            for (int i = 0; i < SektorRata; i++) rataSektor[i] = 0f;
            martabakAktif.CatatRataAdonan(0f);
            martabakAktif.CatatGula(0f, false);
            PerbaruiVisualGenangan(true);
            if (!sudahDiberiTahuRatakan)
            {
                sudahDiberiTahuRatakan = true;
                PesanDapur.Tampil("Seret melingkar di wajan untuk meratakan adonan!");
            }
        }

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
        TaruhBibirDiAtas(martabakAktif.transform);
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
        faseMeratakan = false;
        sedangDigosok = false;
        HapusSarang();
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

    // ==================== RATAKAN ADONAN ====================

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!faseMeratakan || eventData.button != PointerEventData.InputButton.Left) return;
        sedangDigosok = KeTitikGenangan(eventData.position, out titikGosokTerakhir);
        if (sedangDigosok) KitchenPanController.SedangMenyeretItem = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!faseMeratakan || !sedangDigosok || !KeTitikGenangan(eventData.position, out Vector2 q)) return;

        float jarak = Vector2.Distance(q, titikGosokTerakhir) * 0.5f;   // dalam lebar martabak
        titikGosokTerakhir = q;
        float r = q.magnitude;
        if (r < 0.15f || jarak <= 0f) return;

        // adonan didorong ke arah kursor; makin ke pinggir makin efektif, tetangga ikut setengahnya
        float sudut = Mathf.Atan2(q.y, q.x) * Mathf.Rad2Deg;
        int i = Mathf.RoundToInt(Mathf.Repeat(sudut, 360f) / (360f / SektorRata)) % SektorRata;
        float dorong = jarak * lajuMeratakan * Mathf.Clamp01(r * 1.25f);
        float batas = Mathf.Clamp01(r * 1.15f);   // adonan tidak bisa lebih jauh dari kursor
        TambahSektor(i, dorong, batas);
        TambahSektor((i + 1) % SektorRata, dorong * 0.5f, batas);
        TambahSektor((i + SektorRata - 1) % SektorRata, dorong * 0.5f, batas);

        float min = 1f;
        for (int k = 0; k < SektorRata; k++) min = Mathf.Min(min, rataSektor[k]);
        if (min >= 0.9f) SelesaiMeratakan();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!sedangDigosok) return;
        sedangDigosok = false;
        KitchenPanController.SedangMenyeretItem = false;
    }

    private void TambahSektor(int i, float jumlah, float batas)
    {
        if (rataSektor[i] < batas) rataSektor[i] = Mathf.Min(batas, rataSektor[i] + jumlah);
    }

    // Titik layar → koordinat relatif pusat martabak, dinormalkan ke setengah ukuran martabak penuh (pinggir = 1).
    private bool KeTitikGenangan(Vector2 layar, out Vector2 q)
    {
        q = Vector2.zero;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, layar, canvasCamera, out Vector2 lokal)) return false;
        Vector2 setengah = UkuranMartabakDiWajan * 0.5f;
        q = new Vector2((lokal.x - offsetPosisiMartabak.x) / Mathf.Max(1f, setengah.x), (lokal.y - offsetPosisiMartabak.y) / Mathf.Max(1f, setengah.y));
        return true;
    }

    private float RataRataSektor()
    {
        float jumlah = 0f;
        for (int k = 0; k < SektorRata; k++) jumlah += rataSektor[k];
        return jumlah / SektorRata;
    }

    // Genangan membesar sesuai rata-rata sektor dan bergeser ke sisi yang lebih penuh (tanda belum rata).
    private void PerbaruiVisualGenangan(bool langsung)
    {
        if (martabakAktif == null) return;
        float rata = RataRataSektor();
        Vector2 condong = Vector2.zero;
        for (int k = 0; k < SektorRata; k++)
        {
            float a = k * (360f / SektorRata) * Mathf.Deg2Rad;
            condong += new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (rataSektor[k] - rata);
        }
        Vector2 setengah = UkuranMartabakDiWajan * 0.5f * (1f - skalaGenangan);
        Vector2 posTarget = offsetPosisiMartabak + Vector2.Scale(condong / SektorRata * 2f, setengah);
        float skalaTarget = Mathf.Lerp(skalaGenangan, 1f, rata);

        var rt = (RectTransform)martabakAktif.transform;
        float u = langsung ? 1f : 1f - Mathf.Exp(-12f * Time.deltaTime);
        rt.localScale = Vector3.one * Mathf.Lerp(rt.localScale.x, skalaTarget, u);
        rt.anchoredPosition = Vector2.Lerp(rt.anchoredPosition, posTarget, u);
    }

    private void SelesaiMeratakan()
    {
        if (!faseMeratakan) return;
        faseMeratakan = false;
        if (sedangDigosok) { sedangDigosok = false; KitchenPanController.SedangMenyeretItem = false; }

        float rata = RataRataSektor();
        martabakAktif.CatatRataAdonan(rata);
        PesanDapur.Tampil(rata >= 0.9f ? "Adonan rata!" : rata < 0.05f ? "Adonan tidak diratakan..." : "Adonan kurang rata");
        StartCoroutine(AnimasiMengembang(martabakAktif));
    }

    // Sisa genangan mengembang sendiri sampai penuh (nilai kerataan sudah dicatat).
    private IEnumerator AnimasiMengembang(MartabakSurface m)
    {
        var rt = (RectTransform)m.transform;
        float s0 = rt.localScale.x;
        Vector2 p0 = rt.anchoredPosition;
        for (float t = 0f; t < 0.35f && m != null && m == martabakAktif; t += Time.deltaTime)
        {
            float u = Mathf.SmoothStep(0f, 1f, t / 0.35f);
            rt.localScale = Vector3.one * Mathf.Lerp(s0, 1f, u);
            rt.anchoredPosition = Vector2.Lerp(p0, offsetPosisiMartabak, u);
            yield return null;
        }
        if (m != null && m == martabakAktif && m.Lokasi == LokasiMartabak.Wajan)
        {
            rt.localScale = Vector3.one;
            rt.anchoredPosition = offsetPosisiMartabak;
        }
    }

    // ==================== SARANG & GULA ====================

    // Lubang sarang muncul satu per satu sepanjang setengah matang; hilang saat gambar matang (sudah berlubang) dipasang.
    private void PerbaruiSarang()
    {
        if (tipeWajan != TipeAdonan.AdonanCairManis || martabakAktif == null) return;
        float s = ProgresSarang;
        if (s < 0f || martabakAktif.Tahap == TahapKematangan.Matang || martabakAktif.Tahap == TahapKematangan.Gosong)
        {
            HapusSarang();
            return;
        }

        if (wadahSarang == null) BuatSarang();
        for (int i = 0; i < sarang.Count; i++)
        {
            float k = Mathf.Clamp01((s - ambangSarang[i]) / 0.12f);
            sarang[i].localScale = Vector3.one * Mathf.SmoothStep(0f, 1f, k);
        }

        if (!sudahDiberiTahuGula && SarangPasUntukGula)
        {
            sudahDiberiTahuGula = true;
            PesanDapur.Tampil("Sudah bersarang! Tabur gula sekarang");
        }
    }

    private void BuatSarang()
    {
        var mrt = (RectTransform)martabakAktif.transform;
        wadahSarang = new GameObject("SarangLayer", typeof(RectTransform)).GetComponent<RectTransform>();
        wadahSarang.SetParent(mrt, false);
        wadahSarang.anchorMin = Vector2.zero;
        wadahSarang.anchorMax = Vector2.one;
        wadahSarang.offsetMin = wadahSarang.offsetMax = Vector2.zero;
        wadahSarang.SetAsLastSibling();

        Vector2 ukuran = mrt.rect.size;
        float skalaUkuran = ukuran.x / 340f;
        sarang.Clear();
        ambangSarang.Clear();
        for (int i = 0; i < jumlahSarang; i++)
        {
            // sebar merata di elips dalam (akar acak = rapat sama di tengah & pinggir)
            float a = Random.value * Mathf.PI * 2f;
            float d = Mathf.Sqrt(Random.value);
            var pos = new Vector2(Mathf.Cos(a) * d * ukuran.x * 0.38f, Mathf.Sin(a) * d * ukuran.y * 0.32f + ukuran.y * 0.01f);
            float besar = Random.Range(7f, 15f) * skalaUkuran;

            var img = new GameObject("Sarang", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).GetComponent<Image>();
            img.rectTransform.SetParent(wadahSarang, false);
            img.rectTransform.anchoredPosition = pos;
            img.rectTransform.sizeDelta = new Vector2(besar, besar * 0.72f);
            img.rectTransform.localScale = Vector3.zero;
            img.sprite = MartabakSurface.SpriteOles();
            img.color = new Color(0.72f, 0.5f, 0.26f, 0.6f);
            img.raycastTarget = false;
            sarang.Add(img.rectTransform);
            ambangSarang.Add(Random.Range(0f, 0.85f));
        }
    }

    private void HapusSarang()
    {
        if (wadahSarang != null) Destroy(wadahSarang.gameObject);
        wadahSarang = null;
        sarang.Clear();
        ambangSarang.Clear();
    }

    // Dipanggil TaburGulaController saat gula jatuh. Nilai: pas (sarang ≥ sarangPasGula sampai sedikit lewat matang) = 1;
    // terlalu cepat = 0,3..0,9; terlambat = turun ke 0,4 menjelang gosong.
    public void TerimaGula()
    {
        DataSuara.Putar(Suara.TaburGula);
        if (!BisaDitaburGula) return;
        gulaSudahDitabur = true;
        float s = ProgresSarang;
        float lewat = timerMasak - (waktuKeMatang + toleransiGulaSesudahMatang);
        if (s < sarangPasGula)
        {
            martabakAktif.CatatGula(Mathf.Lerp(0.3f, 0.9f, Mathf.Clamp01(s / Mathf.Max(0.01f, sarangPasGula))), false);
            PesanDapur.Tampil("Kecepatan... sarangnya belum terbentuk");
        }
        else if (lewat > 0f)
        {
            float sisa = Mathf.Max(0.1f, waktuKeGosong - waktuKeMatang - toleransiGulaSesudahMatang);
            martabakAktif.CatatGula(Mathf.Lerp(1f, 0.4f, Mathf.Clamp01(lewat / sisa)), true);
            PesanDapur.Tampil("Gulanya telat, kurang meleleh");
        }
        else
        {
            martabakAktif.CatatGula(1f, false);
            PesanDapur.Tampil("Gula pas!");
        }
    }

    // ==================== BIBIR DEPAN WAJAN ====================

    private void TaruhBibirDiAtas(Transform martabak)
    {
        // urutan: martabak → bibir depan → asap (bar dinaikkan pemanggil)
        if (bibirDepanWajan == null) return;
        bibirDepanWajan.SetAsLastSibling();
        if (asapPanci != null && asapPanci.transform.parent == rectTransform) asapPanci.transform.SetAsLastSibling();
    }

    // Posisi di bar (0..1) untuk detik memasak; 6% awal dipakai saat menuang.
    private float BarDari(float detik) => Mathf.Clamp01(0.06f + 0.94f * detik / Mathf.Max(1f, waktuKeGosong));
    private float BatasPeringatanBar => Mathf.Clamp(rasioMulaiPeringatanGosong, BarDari(waktuKeMatang) + 0.05f, 0.98f);

    // Bar 0..waktuKeGosong: kuning (latar) = belum matang, hijau = matang, merah = menjelang gosong.
    private void SinkronkanZonaHijau()
    {
        if (zonaHijauIndikator == null || waktuKeGosong <= 0.1f) return;
        float mulaiHijau = BarDari(waktuKeMatang);
        float batasPeringatan = BatasPeringatanBar;
        zonaHijauIndikator.anchorMin = new Vector2(mulaiHijau, 0f);
        zonaHijauIndikator.anchorMax = new Vector2(batasPeringatan, 1f);
        Vector2 sela = penunjukBar != null ? Vector2.zero : new Vector2(0f, 3f);   // gaya lama: sedikit menjorok
        zonaHijauIndikator.offsetMin = sela;
        zonaHijauIndikator.offsetMax = -sela;
        if (zonaMerahIndikator != null)
        {
            zonaMerahIndikator.anchorMin = new Vector2(batasPeringatan, 0f);
            zonaMerahIndikator.anchorMax = Vector2.one;
            zonaMerahIndikator.offsetMin = zonaMerahIndikator.offsetMax = Vector2.zero;
        }
    }

    private void PerbaruiVisualBarKematangan()
    {
        if (barKematangan == null) return;

        bool tampil = martabakAktif != null;
        if (barKematangan.gameObject.activeSelf != tampil)
        {
            barKematangan.gameObject.SetActive(tampil);
        }
        if (!tampil)
        {
            if (barKematangan.localScale != Vector3.one) barKematangan.localScale = Vector3.one;
            return;
        }

        float durasiTotal = Mathf.Max(1f, waktuKeGosong);
        // Saat adonan sedang dituang dari teko: 0..5% awal bar
        float progres = !sedangMemasak ? Mathf.Lerp(0.02f, 0.06f, martabakAktif.ProgresTuang) : BarDari(timerMasak);
        bool gosong = martabakAktif.Tahap == TahapKematangan.Gosong || timerMasak >= durasiTotal;
        bool peringatan = !gosong && sedangMemasak && progres >= BatasPeringatanBar;
        float kedip = peringatan ? Mathf.PingPong(Time.time * 6.5f, 1f) : 0f;
        barKematangan.localScale = Vector3.one * (1f + 0.05f * kedip);   // berdenyut menjelang gosong

        if (penunjukBar != null)
        {
            // gaya dapur telur: sutil berjalan di atas zona, bergoyang saat hampir gosong
            penunjukBar.anchorMin = new Vector2(progres, penunjukBar.anchorMin.y);
            penunjukBar.anchorMax = new Vector2(progres, penunjukBar.anchorMax.y);
            penunjukBar.localRotation = Quaternion.Euler(0f, 0f, peringatan || gosong ? Mathf.Sin(Time.time * 30f) * 8f : 0f);
            return;
        }
        if (isiBarKematangan == null) return;

        var rtIsi = isiBarKematangan.rectTransform;
        rtIsi.anchorMin = Vector2.zero;
        rtIsi.anchorMax = new Vector2(Mathf.Max(0.02f, progres), 1f);
        isiBarKematangan.color = gosong ? warnaGosong
            : peringatan ? Color.Lerp(warnaPeringatanGosong, warnaGosong, kedip)
            : martabakAktif.Tahap == TahapKematangan.Matang || (sedangMemasak && timerMasak >= waktuKeMatang) ? warnaMatang
            : martabakAktif.Tahap == TahapKematangan.SetengahMatang || (sedangMemasak && timerMasak >= waktuKeSetengahMatang) ? warnaSetengahMatang
            : warnaMentah;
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
