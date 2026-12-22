using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Mengatur proses memasak di atas penggorengan:
/// - KomporMartabakManis (wajan kecil, menerima TekoAdonan)
/// - KomporMartabakTelor (wajan besar, menerima Adonan Bulat / Pipih)
/// Minigame goreng sama dengan dapur telur (Wajan.cs): sutil menyapu bar bolak-balik, tekan (klik wajan / Spasi):
/// hijau = +1 menuju matang, kuning = 1 tanda gosong, merah = 2 tanda (2 tanda = gosong). Tidak ditekan = tidak gosong sendiri.
/// Wajan manis: adonan dituang jadi genangan → pemain meratakan (seret melingkar) → minigame mulai →
/// tiap tekan hijau sarang (lubang) makin banyak → gula ditabur saat bersarang (TaburGulaController) → hijau terakhir = matang.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class WajanMasakController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic()
    {
        sudahDiberiTahuRatakan = false; sudahDiberiTahuGula = false;
        ModeTutorial = false; InputDitahan = false; TekanMerah = null;
    }
    private static bool sudahDiberiTahuRatakan, sudahDiberiTahuGula;

    // Tutorial Abah (aturan santai): tekan di zona merah tidak menambah tanda gosong (TekanMerah dipanggil untuk
    // dialog reaksi), dan waktu meratakan adonan diperpanjang.
    public static bool ModeTutorial;
    // Tutorial sedang menampilkan penjelasan: klik/Spasi tidak menekan wajan & waktu meratakan berhenti.
    public static bool InputDitahan;
    public static event System.Action TekanMerah;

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

    [Header("Minigame Goreng (sama dengan dapur telur, indeks 0 = hari 1)")]
    [Tooltip("Isi > 0 untuk mencoba hari tertentu. 0 = ikut permainan.")]
    [SerializeField, Min(0)] private int hariUji;
    [Tooltip("Jumlah tekan hijau sampai matang.")]
    [SerializeField] private int[] hijauPerHari = { 3, 3, 3, 4, 4, 4, 4, 5, 5, 5 };
    [Tooltip("Detik sutil dari ujung ke ujung bar.")]
    [SerializeField] private float[] sapuanPerHari = { 1.4f, 1.4f, 1.4f, 1.1f, 1.1f, 1.1f, 1.1f, 0.9f, 0.9f, 0.9f };
    [Tooltip("Lebar zona hijau (bagian bar). Dikali upgrade Panggangan Manis.")]
    [SerializeField] private float[] lebarHijauPerHari = { 0.2f, 0.2f, 0.2f, 0.18f, 0.18f, 0.18f, 0.18f, 0.14f, 0.14f, 0.14f };
    [SerializeField, Range(0f, 0.3f)] private float lebarMerah = 0.12f;
    [Tooltip("Titik per tekan hijau (opsional; kosong = dibuat otomatis di atas bar).")]
    [SerializeField] private RectTransform wadahTitik;
    [SerializeField] private Color warnaTitikIsi = new Color(0.4f, 0.8f, 0.35f), warnaTitikKosong = new Color(0.25f, 0.2f, 0.25f, 0.5f);

    [Header("Gula telat (detik sesudah matang)")]
    [Tooltip("Dulu timer; sekarang hanya menilai gula: selisih kedua angka = detik nilai gula telat turun ke 0,4.")]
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
    [SerializeField] private Color warnaPeringatanGosong = new Color(1.00f, 0.45f, 0.12f, 1f);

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
    private Image gambarWajan;
    private Image gambarBibirDepan;
    private Sprite spriteWajanAsli;
    private Sprite spriteBibirAsli;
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
    private float waktuSuaraRatakan = -10f;
    private RectTransform wadahSarang;
    private readonly List<RectTransform> sarang = new List<RectTransform>();
    private readonly List<float> ambangSarang = new List<float>();
    private bool gulaSudahDitabur;

    // minigame goreng
    private int hijau, target = 1, tandaGosong;
    private float sapuan = 1f, lebarHijau = 0.2f, pusatHijau = 0.5f, waktuSapu, posisi, pop, sesudahMatang, sarangTampil;
    private RectTransform zonaMerahKiri;
    // Selama digoreng martabak tidak bisa diangkat (sama dengan dapur telur); klik = balik.
    public bool MinigameBerjalan => MinigameJalan;
    private bool MinigameJalan => martabakAktif != null && sedangMemasak && !faseMeratakan
                                  && martabakAktif.Tahap != TahapKematangan.Matang && martabakAktif.Tahap != TahapKematangan.Gosong;
    private int Hari => hariUji > 0 ? hariUji : DataPemain.HariIni;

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
    // 0 = belum ada hijau; naik tiap tekan hijau, 1 = satu hijau lagi matang (sarang penuh).
    public float ProgresSarang => hijau <= 0 ? 0f : target <= 1 ? 1f : Mathf.Clamp01(hijau / (float)(target - 1));
    private bool SudahMatang => martabakAktif != null && martabakAktif.Tahap == TahapKematangan.Matang;
    public bool BisaDitaburGula => martabakAktif != null && sedangMemasak && !faseMeratakan && !gulaSudahDitabur
                                   && tipeWajan == TipeAdonan.AdonanCairManis && hijau > 0
                                   && martabakAktif.Tahap != TahapKematangan.Gosong;
    public bool SarangPasUntukGula => BisaDitaburGula && ProgresSarang >= sarangPasGula
                                      && (!SudahMatang || sesudahMatang <= toleransiGulaSesudahMatang);

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        var c = GetComponentInParent<Canvas>();
        if (c != null)
        {
            var root = c.rootCanvas;
            canvasCamera = root.renderMode == RenderMode.ScreenSpaceOverlay ? null : root.worldCamera;
        }

        gambarWajan = GetComponent<Image>();
        if (gambarWajan != null)
        {
            gambarWajan.raycastTarget = true;
            spriteWajanAsli = gambarWajan.sprite;
        }
        if (bibirDepanWajan == null)
        {
            var bibirTr = transform.Find("BibirDepan");
            if (bibirTr != null) bibirDepanWajan = bibirTr as RectTransform;
        }
        if (bibirDepanWajan != null)
        {
            gambarBibirDepan = bibirDepanWajan.GetComponent<Image>();
            if (gambarBibirDepan != null) spriteBibirAsli = gambarBibirDepan.sprite;
        }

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

        if (zonaMerahIndikator != null && zonaMerahKiri == null)
        {
            // bar dapur telur punya merah di kedua ujung; scene manis hanya punya satu, jadi salin untuk kiri
            zonaMerahKiri = Instantiate(zonaMerahIndikator.gameObject, zonaMerahIndikator.parent).GetComponent<RectTransform>();
            zonaMerahKiri.name = "MerahKiri";
        }
        AturZona();
        PerbaruiVisualBarKematangan();
        SegarkanVisualTingkatWajan();
    }

    private void OnEnable()
    {
        DataPemain.UangBerubah += SegarkanVisualTingkatWajan;
        SegarkanVisualTingkatWajan();
    }

    private void OnDisable()
    {
        DataPemain.UangBerubah -= SegarkanVisualTingkatWajan;
        DataSuara.AturLoop(this, Suara.DesisWajan, false);
    }

    private void SegarkanVisualTingkatWajan()
    {
        if (tipeWajan != TipeAdonan.AdonanCairManis || gambarWajan == null) return;
        int lv = DataPemain.LevelAlat("PangganganManis");
        Sprite targetWajan = spriteWajanAsli;
        Sprite targetBibir = spriteBibirAsli;

        if (lv >= 4)
        {
            targetWajan = Resources.Load<Sprite>("UpdateKedai/Art/skin_loyang_manis_emas") ?? spriteWajanAsli;
            targetBibir = Resources.Load<Sprite>("UpdateKedai/Art/skin_loyang_manis_emas_bibir") ?? spriteBibirAsli;
        }
        else if (lv >= 2)
        {
            targetWajan = Resources.Load<Sprite>("UpdateKedai/Art/skin_loyang_manis_tembaga") ?? spriteWajanAsli;
            targetBibir = Resources.Load<Sprite>("UpdateKedai/Art/skin_loyang_manis_tembaga_bibir") ?? spriteBibirAsli;
        }

        if (targetWajan != null) gambarWajan.sprite = targetWajan;
        if (gambarBibirDepan != null && targetBibir != null) gambarBibirDepan.sprite = targetBibir;
    }
    private void OnDestroy() => DataSuara.AturLoop(this, Suara.DesisWajan, false);

    private void Update()
    {
        bool desisAktif = martabakAktif != null && sedangMemasak && (Stasiun.I == null || Stasiun.I.DiDapurManis);
        DataSuara.AturLoop(this, Suara.DesisWajan, desisAktif);

        if (faseMeratakan && martabakAktif != null)
        {
            if (!InputDitahan) timerMeratakan += Time.deltaTime;
            PerbaruiVisualGenangan(false);
            if (timerMeratakan >= batasWaktuMeratakan * (ModeTutorial ? 4f : 1f)) SelesaiMeratakan();
        }
        else if (sedangMemasak && martabakAktif != null && !timerDijedaSementara)
        {
            timerMasak += Time.deltaTime;
            if (MinigameJalan)
            {
                waktuSapu += Time.deltaTime;
                posisi = Mathf.PingPong(waktuSapu / Mathf.Max(0.1f, sapuan), 1f);
                if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && !InputDitahan
                    && (Stasiun.I == null || Stasiun.I.DiDapurManis)) Tekan();
            }
            else if (SudahMatang) sesudahMatang += Time.deltaTime;
            PerbaruiSarang();
        }

        pop = Mathf.Max(0f, pop - Time.deltaTime * 6f);
        PerbaruiVisualBarKematangan();
    }

    // Klik wajan (atau martabak di atasnya) = balik martabak. Seretan (meratakan / mengangkat) tidak dihitung.
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || eventData.dragging || InputDitahan) return;
        if (MinigameJalan) Tekan();
    }

    private void ResetGoreng()
    {
        hijau = 0;
        tandaGosong = 0;
        sesudahMatang = 0f;
        sarangTampil = 0f;
    }

    private void MulaiGoreng()
    {
        int hari = Hari;
        hijau = 0;
        tandaGosong = 0;
        sesudahMatang = 0f;
        sarangTampil = 0f;
        target = Mathf.Max(1, DataDapurTelur.TargetHijau(hijauPerHari, hari));
        sapuan = DataDapurTelur.PerHari(sapuanPerHari, hari);
        // upgrade Panggangan Manis: zona hijau lebih lebar (dulu: masak lebih cepat)
        lebarHijau = Mathf.Min(0.6f, DataDapurTelur.LebarHijau(lebarHijauPerHari, hari) * DataItemToko.KaliMasakManis);
        pusatHijau = 0.5f;
        waktuSapu = 0f;
        martabakAktif.CatatTandaGosong(0);
        AturZona();
        PerbaruiTitik();
    }

    private void Tekan()
    {
        var m = martabakAktif;
        bool kenaHijau = Mathf.Abs(posisi - pusatHijau) <= lebarHijau / 2f;
        bool kenaMerah = !kenaHijau && (posisi < lebarMerah || posisi > 1f - lebarMerah);
        bool kenaKuning = !kenaHijau && !kenaMerah;
        if (!kenaHijau && ModeTutorial)
        {
            // tutorial: kuning/merah tidak jadi gosong, Abah menegur pelan
            DataSuara.Putar(Suara.GorengBalik);
            PesanDapur.Tampil("Sabar... tunggu zona hijau");
            pop = 1f;
            TekanMerah?.Invoke();
            return;
        }
        if (kenaHijau) hijau++;
        if (!kenaHijau) m.CatatTandaGosong(tandaGosong += kenaMerah ? 2 : 1);   // kuning 2x = gosong, merah 1x = langsung gosong
        DataSuara.Putar(kenaHijau ? Suara.GorengPas : Suara.GorengGosong);

        if (tandaGosong >= 2) PesanDapur.Tampil("Gosong!");
        else if (hijau >= target) { DataSuara.Putar(Suara.Matang); PesanDapur.Tampil(tandaGosong > 0 ? "Matang, agak gosong" : "Matang!"); }
        else if (kenaKuning) PesanDapur.Tampil("Awas, hampir gosong!");

        if (kenaHijau && hijau < target)
        {
            pusatHijau = Random.Range(lebarMerah + lebarHijau / 2f, 1f - lebarMerah - lebarHijau / 2f);
            AturZona();
        }
        pop = 1f;
        PerbaruiTitik();
        PerbaruiTahap();
    }

    private void PerbaruiTitik()
    {
        if (barKematangan == null) return;
        if (wadahTitik == null) BuatWadahTitik();
        for (int i = wadahTitik.childCount; i < target; i++) Instantiate(wadahTitik.GetChild(0).gameObject, wadahTitik);
        for (int i = 0; i < wadahTitik.childCount; i++)
        {
            var t = wadahTitik.GetChild(i);
            t.gameObject.SetActive(i < target);
            t.GetComponent<Image>().color = i < hijau ? warnaTitikIsi : warnaTitikKosong;
        }
    }

    // Baris titik di bawah bar (sama dengan dapur telur), dibuat dari kode karena scene manis belum punya.
    private void BuatWadahTitik()
    {
        wadahTitik = new GameObject("Titik", typeof(RectTransform), typeof(HorizontalLayoutGroup)).GetComponent<RectTransform>();
        wadahTitik.SetParent(barKematangan, false);
        wadahTitik.anchorMin = wadahTitik.anchorMax = new Vector2(0.5f, 0f);
        wadahTitik.pivot = new Vector2(0.5f, 1f);
        wadahTitik.anchoredPosition = new Vector2(0f, -6f);
        wadahTitik.sizeDelta = new Vector2(200f, 18f);
        var lg = wadahTitik.GetComponent<HorizontalLayoutGroup>();
        lg.spacing = 8f;
        lg.childAlignment = TextAnchor.MiddleCenter;
        lg.childControlWidth = lg.childControlHeight = false;
        lg.childForceExpandWidth = lg.childForceExpandHeight = false;
        var titik = new GameObject("Titik", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).GetComponent<Image>();
        titik.rectTransform.SetParent(wadahTitik, false);
        titik.rectTransform.sizeDelta = new Vector2(18f, 18f);
        titik.sprite = MartabakSurface.SpriteOles();
        titik.raycastTarget = false;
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
        ResetGoreng();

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
        else MulaiGoreng();

        PerbaruiTahap();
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
        ResetGoreng();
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
        if (dorong > 0.005f) DataSuara.PutarBerjeda(Suara.KocokRatakan, ref waktuSuaraRatakan, 0.26f);   // klip 0,30 dtk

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
        MulaiGoreng();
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

    // Lubang sarang muncul bertahap tiap tekan hijau; hilang saat gambar matang (sudah berlubang) dipasang.
    private void PerbaruiSarang()
    {
        if (tipeWajan != TipeAdonan.AdonanCairManis || martabakAktif == null) return;
        if (hijau <= 0 || martabakAktif.Tahap == TahapKematangan.Matang || martabakAktif.Tahap == TahapKematangan.Gosong)
        {
            HapusSarang();
            sarangTampil = 0f;
            return;
        }
        sarangTampil = Mathf.MoveTowards(sarangTampil, ProgresSarang, Time.deltaTime * 1.5f);   // tumbuh halus, bukan melompat
        float s = sarangTampil;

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
        float lewat = SudahMatang ? sesudahMatang - toleransiGulaSesudahMatang : 0f;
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

    // Zona bar sama dengan dapur telur: [merah | kuning | hijau (pindah acak) | kuning | merah].
    private void AturZona()
    {
        if (zonaHijauIndikator != null)
        {
            zonaHijauIndikator.anchorMin = new Vector2(pusatHijau - lebarHijau / 2f, 0f);
            zonaHijauIndikator.anchorMax = new Vector2(pusatHijau + lebarHijau / 2f, 1f);
            zonaHijauIndikator.offsetMin = zonaHijauIndikator.offsetMax = Vector2.zero;
        }
        if (zonaMerahIndikator != null)
        {
            zonaMerahIndikator.anchorMin = new Vector2(1f - lebarMerah, 0f);
            zonaMerahIndikator.anchorMax = Vector2.one;
            zonaMerahIndikator.offsetMin = zonaMerahIndikator.offsetMax = Vector2.zero;
        }
        if (zonaMerahKiri != null)
        {
            zonaMerahKiri.anchorMin = Vector2.zero;
            zonaMerahKiri.anchorMax = new Vector2(lebarMerah, 1f);
            zonaMerahKiri.offsetMin = zonaMerahKiri.offsetMax = Vector2.zero;
        }
    }

    // Bar tampil hanya selama minigame berjalan (seperti dapur telur); hilang saat matang/gosong.
    private void PerbaruiVisualBarKematangan()
    {
        if (barKematangan == null) return;

        bool tampil = MinigameJalan;
        if (barKematangan.gameObject.activeSelf != tampil) barKematangan.gameObject.SetActive(tampil);
        if (!tampil) return;

        if (penunjukBar != null)
        {
            penunjukBar.anchorMin = new Vector2(posisi, penunjukBar.anchorMin.y);
            penunjukBar.anchorMax = new Vector2(posisi, penunjukBar.anchorMax.y);
            penunjukBar.localScale = Vector3.one * (1f + 0.3f * pop);
            penunjukBar.localRotation = Quaternion.identity;
        }
        else if (isiBarKematangan != null)
        {
            // gaya lama tanpa sutil: isi bar menunjukkan posisi sapuan
            var rtIsi = isiBarKematangan.rectTransform;
            rtIsi.anchorMin = Vector2.zero;
            rtIsi.anchorMax = new Vector2(Mathf.Max(0.02f, posisi), 1f);
            isiBarKematangan.color = tandaGosong > 0 ? warnaPeringatanGosong : hijau > 0 ? warnaSetengahMatang : warnaMentah;
        }
    }

    // Tahap dari hasil tekan: 2 merah = gosong, hijau cukup = matang, ada hijau = setengah matang, belum = mentah.
    private void PerbaruiTahap()
    {
        if (martabakAktif == null) return;

        if (tandaGosong >= 2)
        {
            if (martabakAktif.Tahap != TahapKematangan.Gosong)
                martabakAktif.SetTahapKematangan(TahapKematangan.Gosong, spriteGosong, spriteKerakGosong);
            if (asapPanci != null) asapPanci.SetMode(AsapPanciUI.ModeAsap.Gosong);
        }
        else if (hijau >= target && sedangMemasak && !faseMeratakan)
        {
            if (martabakAktif.Tahap != TahapKematangan.Matang)
            {
                martabakAktif.SetTahapKematangan(TahapKematangan.Matang, spriteMatang, spriteKerakMatang);
                sesudahMatang = 0f;
            }
            if (asapPanci != null) asapPanci.SetMode(tandaGosong > 0 ? AsapPanciUI.ModeAsap.Gosong : AsapPanciUI.ModeAsap.MemasakPenuh);
        }
        else if (hijau > 0)
        {
            if (martabakAktif.Tahap != TahapKematangan.SetengahMatang)
                martabakAktif.SetTahapKematangan(TahapKematangan.SetengahMatang, spriteSetengahMatang);
            if (asapPanci != null) asapPanci.SetMode(tandaGosong > 0 ? AsapPanciUI.ModeAsap.Gosong : AsapPanciUI.ModeAsap.MemasakRingan);
        }
        else
        {
            Sprite spAwal = spriteBaruDituang != null ? spriteBaruDituang : spriteSetengahMatang;
            martabakAktif.SetTahapKematangan(TahapKematangan.Mentah, spAwal);
            if (asapPanci != null) asapPanci.SetMode(tandaGosong > 0 ? AsapPanciUI.ModeAsap.Gosong : AsapPanciUI.ModeAsap.MemasakRingan);
        }
    }
}
