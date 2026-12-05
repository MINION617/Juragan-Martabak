using System.Collections;
<<<<<<< HEAD
=======
using System.Collections.Generic;
>>>>>>> origin/main
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
<<<<<<< HEAD
/// Mengatur proses memasak di atas penggorengan KomporMartabakManis dengan mekanik minigame bar timing
/// yang identik dengan Wajan.cs di DapurTelur:
/// - Penunjuk menyapu bar bolak-balik melintasi zona [Merah | Kuning | Hijau | Kuning | Merah].
/// - Tekan (klik wajan atau tombol Spasi saat DapurManis tampil):
///   * Zona Hijau  -> +1 titik progres (zona hijau berpindah acak), naik tahap Baru Dituang -> Setengah Matang -> Matang.
///   * Zona Kuning -> animasi pantul masak tanpa penalti.
///   * Zona Merah  -> +1 tanda gosong (peringatan asap gelap; 2 tanda merah = Gosong).
/// - Selama proses memasak berlangsung, martabak tidak bisa diklik sehingga klik jatuh ke wajan.
/// - Begitu mencapai Matang atau Gosong, BarMatang disembunyikan dan martabak siap diangkat ke meja kerja.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(Image))]
public class WajanMasakController : MonoBehaviour, IPointerClickHandler
{
    private const string IdAlat = "PangganganManis";

    private static readonly int[] DefaultHijauPerHari = { 3, 3, 3, 4, 4, 4, 4, 5, 5, 5 };
    private static readonly float[] DefaultSapuanPerHari = { 1.4f, 1.4f, 1.4f, 1.1f, 1.1f, 1.1f, 1.1f, 0.9f, 0.9f, 0.9f };
    private static readonly float[] DefaultLebarHijauPerHari = { 0.2f, 0.2f, 0.2f, 0.18f, 0.18f, 0.18f, 0.18f, 0.14f, 0.14f, 0.14f };
    private static readonly float[] DefaultKaliHijauWajan = { 1f, 1.25f, 1.5f };

    [Header("Data Ritme Memasak (Selaras Dapur Telur)")]
    [SerializeField] private DataDapurTelur data;
    [Tooltip("Isi > 0 untuk mencoba hari tertentu. 0 = ikut progres permainan.")]
    [SerializeField, Min(0)] private int hariUji;
=======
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
>>>>>>> origin/main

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

    [Header("Bar Goreng Minigame (Identik Wajan Dapur Telur)")]
    [SerializeField] private RectTransform barKematangan;
<<<<<<< HEAD
    [SerializeField] private Image bingkaiBar;
    [SerializeField] private RectTransform zonaHijau;
    [SerializeField] private RectTransform zonaMerahKiri;
    [SerializeField] private RectTransform zonaMerahKanan;
    [SerializeField] private RectTransform penunjukBar;
    [SerializeField] private RectTransform wadahTitik;
    [SerializeField] private Color warnaTitikIsi = new Color(0.4f, 0.8f, 0.35f, 1f);
    [SerializeField] private Color warnaTitikKosong = new Color(0.25f, 0.2f, 0.25f, 0.5f);
    [SerializeField] private Sprite[] spriteBingkai;
    [SerializeField] private Sprite spritePenunjuk;
=======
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
>>>>>>> origin/main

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
    private Vector2 posisiAsalWajan;
    private MartabakSurface martabakAktif;

    private bool sedangMemasak;
    private bool timerDijedaSementara;
    private int hijau;
    private int target;
    private int tandaGosong;
    private float sapuan = 1.4f;
    private float lebarHijau = 0.2f;
    private float lebarMerah = 0.12f;
    private float pusatHijau = 0.5f;
    private float waktu;
    private float posisi;
    private float pop;
    private float goyang;
    private Coroutine animasiTahap;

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
<<<<<<< HEAD
    public float TimerMasak => waktu;

    private int Hari => hariUji > 0 ? hariUji : new[] { 1, 4, 8 }[Mathf.Clamp(DataPemain.Tahap, 1, 3) - 1];
    private int Tingkat => (spriteBingkai != null && spriteBingkai.Length > 0)
        ? Mathf.Clamp(DataPemain.LevelAlat(IdAlat), 0, spriteBingkai.Length - 1)
        : 0;

    private static bool Selesai(MartabakSurface m) =>
        m != null && (m.Tahap == TahapKematangan.Matang || m.Tahap == TahapKematangan.Gosong);
=======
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
>>>>>>> origin/main

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        posisiAsalWajan = rectTransform.anchoredPosition;

        var c = GetComponentInParent<Canvas>();
        if (c != null)
        {
            var root = c.rootCanvas;
            canvasCamera = root.renderMode == RenderMode.ScreenSpaceOverlay ? null : root.worldCamera;
        }

        var img = GetComponent<Image>();
        if (img != null) img.raycastTarget = true;

        if (asapPanci == null) asapPanci = GetComponentInChildren<AsapPanciUI>(true);
<<<<<<< HEAD
        PastikanStrukturBarMinigame();
        if (barKematangan != null) barKematangan.gameObject.SetActive(false);
=======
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
>>>>>>> origin/main
    }

    private void Update()
    {
<<<<<<< HEAD
        if (bingkaiBar != null && spriteBingkai != null && spriteBingkai.Length > 0)
        {
            Sprite sb = spriteBingkai[Tingkat];
            if (sb != null) bingkaiBar.sprite = sb;
=======
        if (faseMeratakan && martabakAktif != null)
        {
            timerMeratakan += Time.deltaTime;
            PerbaruiVisualGenangan(false);
            if (timerMeratakan >= batasWaktuMeratakan) SelesaiMeratakan();
        }
        else if (sedangMemasak && martabakAktif != null && !timerDijedaSementara)
        {
            timerMasak += Time.deltaTime;
            PerbaruiTahapBerdasarkanTimer();
            PerbaruiSarang();
>>>>>>> origin/main
        }

        if (goyang > 0f)
        {
            goyang = Mathf.Max(0f, goyang - Time.deltaTime * 5f);
            if (goyang <= 0f)
            {
                rectTransform.anchoredPosition = posisiAsalWajan;
            }
            else
            {
                float s = goyang * goyang * 6f;
                rectTransform.anchoredPosition = posisiAsalWajan + new Vector2(Mathf.Sin(Time.time * 47f), Mathf.Sin(Time.time * 61f)) * s;
            }
        }

        var m = martabakAktif;
        bool diWajan = m != null && m.transform.parent == rectTransform;
        bool main = diWajan && sedangMemasak && !Selesai(m);

        if (barKematangan != null && barKematangan.gameObject.activeSelf != main)
        {
            barKematangan.gameObject.SetActive(main);
        }

        if (m == null) return;

        // Selama dituang atau dimasak, martabak tidak menerima klik agar klik jatuh ke wajan (= tekan minigame).
        // Sesudah matang/gosong dan animasi selesai, martabak bisa diklik/diseret untuk diangkat ke meja kerja.
        if (diWajan)
        {
            bool bisaDiangkat = Selesai(m) && animasiTahap == null;
            m.SetBisaDiinteraksi(bisaDiangkat);
        }

        if (!main || timerDijedaSementara) return;

        waktu += Time.deltaTime;
        posisi = Mathf.PingPong(waktu / Mathf.Max(0.15f, sapuan), 1f);
        if (penunjukBar != null)
        {
            penunjukBar.anchorMin = new Vector2(posisi, penunjukBar.anchorMin.y);
            penunjukBar.anchorMax = new Vector2(posisi, penunjukBar.anchorMax.y);
            pop = Mathf.Max(0f, pop - Time.deltaTime * 6f);
            penunjukBar.localScale = Vector3.one * (1f + 0.3f * pop);
        }

        if (SpasiDitekanDiDapurManis())
        {
            Tekan();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        var dipegang = MartabakSurface.MartabakDipegang;
        if (dipegang != null)
        {
            if (martabakAktif != null && martabakAktif != dipegang)
            {
                PesanDapur.Tampil("Wajan masih terisi");
                return;
            }
            if (dipegang == martabakAktif)
            {
                dipegang.KembalikanDariPegangKeWajan();
            }
            return;
        }

        // Selama martabak sedang dimasak, klik wajan memicu tekan zona bar (sama seperti Wajan.cs di DapurTelur)
        Tekan();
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
        surface.SetBisaDiinteraksi(false);

        martabakAktif = surface;
        waktu = 0f;
        hijau = 0;
        tandaGosong = 0;
        sedangMemasak = false;
        timerDijedaSementara = false;

        if (asapPanci != null)
        {
            asapPanci.transform.SetAsLastSibling();
            asapPanci.SetMode(AsapPanciUI.ModeAsap.MemasakRingan);
        }
        if (barKematangan != null)
        {
            barKematangan.SetAsLastSibling();
            barKematangan.gameObject.SetActive(false);
        }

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
            asapPanci.transform.SetAsLastSibling();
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
<<<<<<< HEAD
        Sprite spAwal = spriteBaruDituang != null ? spriteBaruDituang : spriteSetengahMatang;
        martabakAktif.SetTahapKematangan(TahapKematangan.Mentah, spAwal);
        martabakAktif.SetBisaDiinteraksi(false);
=======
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
>>>>>>> origin/main

        if (asapPanci != null)
        {
            asapPanci.SetMode(AsapPanciUI.ModeAsap.MemasakRingan);
        }

        timerDijedaSementara = false;
        sedangMemasak = true;
        MulaiGoreng();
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
            asapPanci.transform.SetAsLastSibling();
        }
        TaruhBibirDiAtas(martabakAktif.transform);
        if (barKematangan != null)
        {
            barKematangan.SetAsLastSibling();
        }

        var rt = martabakAktif.GetComponent<RectTransform>();
        rt.anchoredPosition = offsetPosisiMartabak;
        rt.sizeDelta = UkuranMartabakDiWajan;
        rt.localScale = Vector3.one;
        timerDijedaSementara = false;
        martabakAktif.SetBisaDiinteraksi(Selesai(martabakAktif) && animasiTahap == null);
    }

    public void LepasMartabakDariWajan(bool dibuangKeSampah)
    {
<<<<<<< HEAD
        if (animasiTahap != null)
        {
            StopCoroutine(animasiTahap);
            animasiTahap = null;
        }

=======
        faseMeratakan = false;
        sedangDigosok = false;
        HapusSarang();
>>>>>>> origin/main
        martabakAktif = null;
        sedangMemasak = false;
        timerDijedaSementara = false;
        waktu = 0f;
        hijau = 0;
        tandaGosong = 0;
        goyang = 0f;
        if (rectTransform != null) rectTransform.anchoredPosition = posisiAsalWajan;

        if (asapPanci != null)
        {
            asapPanci.SetMode(dibuangKeSampah
                ? AsapPanciUI.ModeAsap.Mati
                : AsapPanciUI.ModeAsap.SisaPanasTipis);
        }

        if (barKematangan != null)
        {
            barKematangan.gameObject.SetActive(false);
        }
    }

<<<<<<< HEAD
    // ==================== LOGIKA MINIGAME BAR (IDENTIK WAJAN.CS DAPUR TELUR) ====================

    private void MulaiGoreng()
    {
        int hari = Hari;
        int tingkat = Tingkat;

        int[] arrHijau = (data != null && data.hijauPerHari != null && data.hijauPerHari.Length > 0) ? data.hijauPerHari : DefaultHijauPerHari;
        float[] arrSapuan = (data != null && data.sapuanPerHari != null && data.sapuanPerHari.Length > 0) ? data.sapuanPerHari : DefaultSapuanPerHari;
        float[] arrLebar = (data != null && data.lebarHijauPerHari != null && data.lebarHijauPerHari.Length > 0) ? data.lebarHijauPerHari : DefaultLebarHijauPerHari;
        float[] arrKali = (data != null && data.kaliHijauWajan != null && data.kaliHijauWajan.Length > 0) ? data.kaliHijauWajan : DefaultKaliHijauWajan;

        hijau = 0;
        tandaGosong = 0;
        target = DataDapurTelur.PerHari(arrHijau, hari);
        sapuan = DataDapurTelur.PerHari(arrSapuan, hari);
        lebarMerah = data != null ? data.lebarMerah : 0.12f;
        float pengali = arrKali[Mathf.Min(tingkat, arrKali.Length - 1)];
        lebarHijau = Mathf.Min(1f - 2f * lebarMerah - 0.04f, DataDapurTelur.PerHari(arrLebar, hari) * pengali);
        pusatHijau = 0.5f;
        waktu = 0f;
        posisi = 0f;
        pop = 0f;

        AturZona();
        PerbaruiTitik();

        if (barKematangan != null)
        {
            barKematangan.SetAsLastSibling();
            barKematangan.gameObject.SetActive(true);
=======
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
>>>>>>> origin/main
        }
    }

    private void Tekan()
    {
        var m = martabakAktif;
        if (m == null || !sedangMemasak || Selesai(m) || animasiTahap != null) return;
        if (m.transform.parent != rectTransform) return;

        bool kenaHijau = Mathf.Abs(posisi - pusatHijau) <= lebarHijau * 0.5f;
        bool kenaMerah = !kenaHijau && (posisi < lebarMerah || posisi > 1f - lebarMerah);
        if (kenaHijau) hijau++;
        if (kenaMerah) tandaGosong++;

        TahapKematangan tahapBaru;
        Sprite spriteBaru;
        Sprite kerakBaru = null;

        if (tandaGosong >= 2)
        {
            tahapBaru = TahapKematangan.Gosong;
            spriteBaru = spriteGosong;
            kerakBaru = spriteKerakGosong;
            PesanDapur.Tampil("Gosong!");
        }
        else if (hijau >= target)
        {
            tahapBaru = TahapKematangan.Matang;
            spriteBaru = spriteMatang;
            kerakBaru = spriteKerakMatang;
            PesanDapur.Tampil(tandaGosong > 0 ? "Matang, hampir gosong!" : "Matang!");
        }
        else if (hijau > 0)
        {
            tahapBaru = TahapKematangan.SetengahMatang;
            spriteBaru = spriteSetengahMatang;
            if (kenaMerah) PesanDapur.Tampil("Awas, hampir gosong!");
        }
        else
        {
            tahapBaru = TahapKematangan.Mentah;
            spriteBaru = spriteBaruDituang != null ? spriteBaruDituang : spriteSetengahMatang;
            if (kenaMerah) PesanDapur.Tampil("Awas, hampir gosong!");
        }

        if (kenaHijau && tahapBaru != TahapKematangan.Matang && tahapBaru != TahapKematangan.Gosong)
        {
            float batasKiri = lebarMerah + lebarHijau * 0.5f;
            float batasKanan = 1f - lebarMerah - lebarHijau * 0.5f;
            pusatHijau = batasKanan > batasKiri ? Random.Range(batasKiri, batasKanan) : 0.5f;
            AturZona();
        }

        PerbaruiTitik();
        pop = 1f;
        animasiTahap = StartCoroutine(AnimasiTransisiTahap(m, tahapBaru, spriteBaru, kerakBaru));
    }

    private void AturZona()
    {
        if (zonaHijau != null)
        {
            zonaHijau.anchorMin = new Vector2(pusatHijau - lebarHijau * 0.5f, 0f);
            zonaHijau.anchorMax = new Vector2(pusatHijau + lebarHijau * 0.5f, 1f);
            zonaHijau.offsetMin = Vector2.zero;
            zonaHijau.offsetMax = Vector2.zero;
        }
        if (zonaMerahKiri != null)
        {
            zonaMerahKiri.anchorMin = new Vector2(0f, 0f);
            zonaMerahKiri.anchorMax = new Vector2(lebarMerah, 1f);
            zonaMerahKiri.offsetMin = Vector2.zero;
            zonaMerahKiri.offsetMax = Vector2.zero;
        }
        if (zonaMerahKanan != null)
        {
            zonaMerahKanan.anchorMin = new Vector2(1f - lebarMerah, 0f);
            zonaMerahKanan.anchorMax = new Vector2(1f, 1f);
            zonaMerahKanan.offsetMin = Vector2.zero;
            zonaMerahKanan.offsetMax = Vector2.zero;
        }
    }

    private void PerbaruiTitik()
    {
        if (wadahTitik == null || wadahTitik.childCount == 0) return;

        for (int i = wadahTitik.childCount; i < target; i++)
        {
            Instantiate(wadahTitik.GetChild(0).gameObject, wadahTitik);
        }
        for (int i = 0; i < wadahTitik.childCount; i++)
        {
            var t = wadahTitik.GetChild(i);
            t.gameObject.SetActive(i < target);
            var img = t.GetComponent<Image>();
            if (img != null) img.color = i < hijau ? warnaTitikIsi : warnaTitikKosong;
        }
    }

    private IEnumerator AnimasiTransisiTahap(MartabakSurface m, TahapKematangan tahapBaru, Sprite spriteBaru, Sprite kerakBaru)
    {
        const float turun = 0.10f;
        const float naik = 0.16f;
        var r = m.GetComponent<RectTransform>();
        float lompat = r.rect.height * 0.14f;

        for (float t = 0f; t < turun; t += Time.deltaTime)
        {
            if (r == null) { animasiTahap = null; yield break; }
            float k = t / turun;
            r.localScale = new Vector3(1f + 0.08f * k, 1f - 0.35f * k, 1f);
            r.anchoredPosition = offsetPosisiMartabak + Vector2.up * (lompat * Mathf.Sin(k * Mathf.PI * 0.5f));
            yield return null;
        }

        if (m != null)
        {
            m.SetTahapKematangan(tahapBaru, spriteBaru, kerakBaru);
            PerbaruiModeAsap(tahapBaru);
        }

        for (float t = 0f; t < naik; t += Time.deltaTime)
        {
            if (r == null) { animasiTahap = null; yield break; }
            float k = t / naik;
            float pantul = KeluarMemantul(k);
            r.localScale = new Vector3(Mathf.Lerp(1.08f, 1f, k), Mathf.LerpUnclamped(0.65f, 1f, pantul), 1f);
            r.anchoredPosition = offsetPosisiMartabak + Vector2.up * (lompat * (1f - k * k));
            yield return null;
        }

        if (r != null)
        {
            r.localScale = Vector3.one;
            r.anchoredPosition = offsetPosisiMartabak;
        }

        goyang = 1f;
        animasiTahap = null;

        if (m != null && m.transform.parent == rectTransform && Selesai(m))
        {
            if (barKematangan != null) barKematangan.gameObject.SetActive(false);
            m.SetBisaDiinteraksi(true);
        }
    }

    private void PerbaruiModeAsap(TahapKematangan tahap)
    {
        if (asapPanci == null) return;
        if (tahap == TahapKematangan.Gosong || tandaGosong > 0)
        {
            asapPanci.SetMode(AsapPanciUI.ModeAsap.Gosong);
        }
        else if (tahap == TahapKematangan.Matang)
        {
            asapPanci.SetMode(AsapPanciUI.ModeAsap.MemasakPenuh);
        }
        else
        {
            asapPanci.SetMode(AsapPanciUI.ModeAsap.MemasakRingan);
        }
    }

    private static float KeluarMemantul(float k)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float x = k - 1f;
        return 1f + c3 * x * x * x + c1 * x * x;
    }

    private static bool SpasiDitekanDiDapurManis()
    {
        bool aktifDiManis = Stasiun.I != null
            ? Stasiun.I.DiDapurManis
            : (DapurManis.I == null || DapurManis.I.TampilAktif);
        if (!aktifDiManis) return false;

#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Space);
#endif
    }

    private void PastikanStrukturBarMinigame()
    {
        if (barKematangan == null)
        {
            var barTr = transform.Find("BarMatang");
            if (barTr != null) barKematangan = barTr as RectTransform;
        }
        if (barKematangan == null) return;

        if (zonaHijau == null)
        {
            var t = barKematangan.Find("Zona/Hijau");
            if (t != null) zonaHijau = t as RectTransform;
        }
<<<<<<< HEAD
        if (zonaMerahKiri == null)
=======
        if (!tampil)
>>>>>>> origin/main
        {
            var t = barKematangan.Find("Zona/MerahKiri");
            if (t != null) zonaMerahKiri = t as RectTransform;
        }
        if (zonaMerahKanan == null)
        {
            var t = barKematangan.Find("Zona/MerahKanan");
            if (t != null) zonaMerahKanan = t as RectTransform;
        }
        if (bingkaiBar == null)
        {
            var t = barKematangan.Find("Bingkai");
            if (t != null) bingkaiBar = t.GetComponent<Image>();
        }
        if (penunjukBar == null)
        {
            var t = barKematangan.Find("Jalur/Penunjuk");
            if (t != null) penunjukBar = t as RectTransform;
        }
        if (wadahTitik == null)
        {
            var t = barKematangan.Find("Titik");
            if (t != null) wadahTitik = t as RectTransform;
        }

<<<<<<< HEAD
        // Fallback otomatis bila BarMatang masih memakai struktur lama di prefab/scene lain
        if (zonaHijau != null && penunjukBar != null && wadahTitik != null) return;

        var imgBarLama = barKematangan.GetComponent<Image>();
        if (imgBarLama != null) imgBarLama.enabled = false;
        for (int i = barKematangan.childCount - 1; i >= 0; i--)
        {
            Destroy(barKematangan.GetChild(i).gameObject);
=======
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
>>>>>>> origin/main
        }
        if (isiBarKematangan == null) return;

<<<<<<< HEAD
        var zonaRt = BuatAnakRect("Zona", barKematangan, new Vector2(0.08f, 0.22f), new Vector2(0.92f, 0.78f));
        BuatGambarPolos(zonaRt.gameObject, new Color(1f, 0.83f, 0.32f, 1f));

        zonaMerahKiri = BuatAnakRect("MerahKiri", zonaRt, new Vector2(0f, 0f), new Vector2(0.12f, 1f));
        BuatGambarPolos(zonaMerahKiri.gameObject, new Color(0.9f, 0.32f, 0.26f, 1f));

        zonaMerahKanan = BuatAnakRect("MerahKanan", zonaRt, new Vector2(0.88f, 0f), new Vector2(1f, 1f));
        BuatGambarPolos(zonaMerahKanan.gameObject, new Color(0.9f, 0.32f, 0.26f, 1f));

        zonaHijau = BuatAnakRect("Hijau", zonaRt, new Vector2(0.4f, 0f), new Vector2(0.6f, 1f));
        BuatGambarPolos(zonaHijau.gameObject, new Color(0.42f, 0.8f, 0.36f, 1f));

        var bingkaiRt = BuatAnakRect("Bingkai", barKematangan, Vector2.zero, Vector2.one);
        bingkaiBar = BuatGambarPolos(bingkaiRt.gameObject, Color.white);
        if (spriteBingkai != null && spriteBingkai.Length > 0 && spriteBingkai[0] != null)
        {
            bingkaiBar.sprite = spriteBingkai[0];
        }

        var jalurRt = BuatAnakRect("Jalur", barKematangan, new Vector2(0.08f, 0.22f), new Vector2(0.92f, 0.78f));
        penunjukBar = BuatAnakRect("Penunjuk", jalurRt, new Vector2(0.5f, 0.35f), new Vector2(0.5f, 0.35f));
        penunjukBar.pivot = new Vector2(0.5f, 0f);
        penunjukBar.sizeDelta = new Vector2(31f, 72f);
        var imgPenunjuk = BuatGambarPolos(penunjukBar.gameObject, Color.white);
        if (spritePenunjuk != null) imgPenunjuk.sprite = spritePenunjuk;

        wadahTitik = BuatAnakRect("Titik", barKematangan, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f));
        wadahTitik.pivot = new Vector2(0.5f, 1f);
        wadahTitik.anchoredPosition = new Vector2(0f, -3f);
        wadahTitik.sizeDelta = new Vector2(180f, 20f);
        var hlg = wadahTitik.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.spacing = 6f;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;

        var contohTitik = BuatAnakRect("Titik", wadahTitik, new Vector2(0f, 1f), new Vector2(0f, 1f));
        contohTitik.sizeDelta = new Vector2(16f, 16f);
        BuatGambarPolos(contohTitik.gameObject, warnaTitikKosong);
=======
        var rtIsi = isiBarKematangan.rectTransform;
        rtIsi.anchorMin = Vector2.zero;
        rtIsi.anchorMax = new Vector2(Mathf.Max(0.02f, progres), 1f);
        isiBarKematangan.color = gosong ? warnaGosong
            : peringatan ? Color.Lerp(warnaPeringatanGosong, warnaGosong, kedip)
            : martabakAktif.Tahap == TahapKematangan.Matang || (sedangMemasak && timerMasak >= waktuKeMatang) ? warnaMatang
            : martabakAktif.Tahap == TahapKematangan.SetengahMatang || (sedangMemasak && timerMasak >= waktuKeSetengahMatang) ? warnaSetengahMatang
            : warnaMentah;
>>>>>>> origin/main
    }

    private static RectTransform BuatAnakRect(string nama, Transform induk, Vector2 min, Vector2 max)
    {
        var go = new GameObject(nama, typeof(RectTransform));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(induk, false);
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return rt;
    }

    private static Image BuatGambarPolos(GameObject go, Color warna)
    {
        if (!go.TryGetComponent(out CanvasRenderer _)) go.AddComponent<CanvasRenderer>();
        var img = go.GetComponent<Image>();
        if (img == null) img = go.AddComponent<Image>();
        img.color = warna;
        img.raycastTarget = false;
        return img;
    }
}
