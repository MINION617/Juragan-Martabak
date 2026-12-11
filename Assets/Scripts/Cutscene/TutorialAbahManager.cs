using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Tutorial bersama Abah (sekali per save). Jenis Manis = "Martabak Pertama Bersama Abah" (Hari 1, lanjutan cutscene
// pembuka, di dapur manis). Jenis Telur = martabak telur (awal Hari 2, sesudah event cerita hari itu, di dapur telur).
// Dua komponen ini boleh ada di objek yang sama; hanya yang harinya cocok yang berjalan.
// Mode penjelasan: Abah besar di kanan + kotak dialog (Log/Auto/Skip), layar sedikit diredupkan, target disorot.
// Mode interaksi (mini-guide): Abah mengecil ke pojok kanan bawah dengan balon petunjuk, target berkedip,
// selain target dikunci oleh PenghalangTutorial (anti soft-lock). Langkah selesai = dibaca langsung dari state dapur.
// Aturan santai selama tutorial: jam ditahan, pelanggan acak ditahan, tekan merah tidak menambah gosong,
// waktu meratakan adonan diperpanjang. Skip = tutorial langsung selesai (warung dibuka).
public class TutorialAbahManager : MonoBehaviour
{
    [SerializeField] TutorialSequence sequence;
    [SerializeField] CutsceneStageController stage;
    [SerializeField] DialogueUIController ui;
    [Tooltip("Kotak dialog + penangkap ketukan selayar (aktif hanya di mode penjelasan).")]
    [SerializeField] GameObject layar;
    [SerializeField] PenghalangTutorial penghalang;
    [Tooltip("Lapisan hitam: redup di mode penjelasan, gelap penuh saat pindah ke dapur.")]
    [SerializeField] Image redup;
    [Tooltip("Cetakan cincin sorot (diperbanyak bila targetnya lebih dari satu).")]
    [SerializeField] RectTransform sorot;
    [SerializeField] RectTransform panah;
    [SerializeField] CanvasGroup petunjuk;
    [SerializeField] TMP_Text teksPetunjuk;

    [Header("Referensi gim")]
    [SerializeField] OpeningCutsceneManager pembuka;
    [Tooltip("Pelanggan pertama (pelanggan lama Abah).")]
    [SerializeField] DataPelanggan tamuPertama;
    [Tooltip("Opsional: cerita (DialogCerita) yang diputar begitu pelanggan pertama menerima martabaknya, mis. Bang Udin " +
             "memperkenalkan diri. Ditandai terbuka juga bila tutorial dilewati.")]
    [SerializeField] DataCerita ceritaTamu;
    [Tooltip("Telur: kalimat pesanan pelanggan. {telur} = \"dua telur ayam\", {isi} = \" Isinya daun bawang.\", {potong} = \"empat\".")]
    [TextArea(2, 4)]
    [SerializeField] string kalimatPesananTelur = "Kak, katanya sekarang ada martabak telur ya? Satu dong, {telur}.{isi} Dipotong {potong} ya!";

    [Header("Jenis tutorial")]
    [Tooltip("Manis = dapur manis. Telur = dapur telur (baki, mangkuk kocok, minyak, wajan, pisau, kotak).")]
    [SerializeField] JenisMartabak jenis = JenisMartabak.Manis;
    [Tooltip("Telur: telur ayam minimal di mangkuk.")]
    [SerializeField, Min(1)] int telurMinimal = 2;
    [Tooltip("Telur: isian yang diajarkan (harus sudah dimiliki di hari itu).")]
    [SerializeField] JenisBahan isianContoh = JenisBahan.DaunBawang;

    [Header("Kapan diputar")]
    [SerializeField, Min(1)] int hariPutar = 1;
    [Tooltip("Mulai sendiri setelah cutscene pembuka selesai (atau langsung bila cutscene sudah pernah ditonton).")]
    [SerializeField] bool mulaiOtomatis = true;
    [Tooltip("Jeda sebelum mulai (detik), supaya event cerita hari itu sempat muncul duluan; tutorial menunggu event selesai.")]
    [SerializeField, Min(0f)] float jedaAwal = 0f;

    [Header("Posisi Abah (anchor kanan bawah)")]
    [SerializeField] Vector2 posPenjelasan = new Vector2(-400f, 40f);
    [SerializeField] Vector2 posMini = new Vector2(-150f, 0f);
    [SerializeField, Range(0.2f, 1f)] float skalaMini = 0.42f;
    [SerializeField, Range(0f, 1f)] float redupPenjelasan = 0.35f;

    [Header("Syarat selesai langkah")]
    [SerializeField, Range(0.1f, 1f)] float menteganMinimal = 0.75f;
    [SerializeField, Min(1)] int mesesMinimal = 12;
    [SerializeField, Min(2)] int potonganMinimal = 8;

    public UnityEvent OnTutorialCompleted;

    public static bool Berjalan { get; private set; }
    // Ada tutorial yang akan / sedang berjalan hari ini (kiriman Bang Udin menunggu sampai selesai).
    public static bool AdaTutorial => menunggu > 0;
    static int menunggu;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() { Berjalan = false; menunggu = 0; }

    bool aktif, selesai, papanDiklik, lewati;
    bool jalanku;   // tutorial INI yang sedang berjalan (Berjalan statis dipakai bersama komponen lain)
    bool Telur => jenis == JenisMartabak.Telur;
    LangkahTutorial langkahAktif = LangkahTutorial.None;
    Coroutine jalan, reaksi;
    float jedaReaksi;
    MartabakSurface martabak;
    Pelanggan tamu;
    RectTransform kanvas;
    readonly List<RectTransform> cincin = new List<RectTransform>();
    readonly List<Rect> rectSorot = new List<Rect>();
    string teksPetunjukAktif = "";

    // ===== referensi dapur (dicari saat dibutuhkan; dapur dimuat additive) =====
    WajanMasakController wajan;
    TekoAdonanController teko;
    TaburGulaController toplesGula;
    PisauController pisau;
    RectTransform areaKerja, tombolKeMeja;

    // dapur telur
    BakiAdonan baki;
    MangkukKocok mangkuk;
    Pengocok pengocok;
    LayarKocok layarKocok;
    BotolMinyak botol;
    Wajan[] wajanTelur = new Wajan[0];
    AreaPotong areaPotong;
    Pisau pisauTelur;
    KotakMartabak kotakTelur;
    MartabakTelur martabakTelur;
    bool pernahAdaTelur;

    bool HarusMain => sequence != null && sequence.beats.Count > 0 && !GameModeManager.IsRushMode
                      && DataPemain.HariIni == hariPutar && !DataPemain.CeritaTerbuka(sequence.tutorialId);

    void Awake()
    {
        kanvas = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        if (ui != null) ui.SkipDiminta += Lewati;
        if (penghalang != null) penghalang.Diklik += KlikTerhalang;
        WajanMasakController.TekanMerah += SaatTekanMerah;
        Wajan.TekanMerah += SaatTekanMerah;
        if (sorot != null) { cincin.Add(sorot); sorot.gameObject.SetActive(false); }
        if (panah != null) panah.gameObject.SetActive(false);
        SetPetunjuk(0f);
        SetRedup(0f);
        if (layar != null) layar.SetActive(false);
        if (penghalang != null) penghalang.Aktif = false;

        aktif = HarusMain;
        // tutorial sudah pernah selesai tapi ceritanya belum tercatat (simpanan lama): catat supaya barangnya terbuka
        if (!aktif && ceritaTamu != null && sequence != null && DataPemain.CeritaTerbuka(sequence.tutorialId))
            DataPemain.BukaCerita(ceritaTamu.id);
        if (aktif)
        {
            menunggu++;
            Tahan(true);
            if (pembuka != null) pembuka.SetPapan(false);
        }
    }

    IEnumerator Start()
    {
        if (stage != null) stage.SembunyikanSemua();
        if (!aktif || !mulaiOtomatis) yield break;
        yield return null;
        while (OpeningCutsceneManager.Berjalan) yield return null;
        yield return Tunggu(0.9f);   // layar cutscene selesai terang & HUD muncul
        if (jedaAwal > 0f)
        {
            yield return Tunggu(jedaAwal);
            while (FindObjectsByType<DialogCerita>().Any(d => d.Tampil)) yield return null;   // event cerita hari ini dulu
            yield return Tunggu(0.4f);
        }
        Mulai();
    }

    void OnDestroy()
    {
        if (ui != null) ui.SkipDiminta -= Lewati;
        if (penghalang != null) penghalang.Diklik -= KlikTerhalang;
        WajanMasakController.TekanMerah -= SaatTekanMerah;
        Wajan.TekanMerah -= SaatTekanMerah;
        if (jalanku || aktif)
        {
            if (jalanku) Berjalan = false;
            Tahan(false);
        }
        if (aktif && !selesai) menunggu = Mathf.Max(0, menunggu - 1);
    }

    // Juga bisa dipanggil dari OpeningCutsceneManager.OnCutsceneCompleted (aman dipanggil berulang).
    public void Mulai()
    {
        if (!aktif || Berjalan || selesai) return;
        Berjalan = jalanku = true;
        jalan = StartCoroutine(Jalan());
    }

    void KeDapurIni()
    {
        if (Stasiun.I == null) return;
        if (Telur) { if (!Stasiun.I.DiDapurTelur) Stasiun.I.KeDapurTelur(); }
        else if (!Stasiun.I.DiDapurManis) Stasiun.I.KeDapurManis();
    }

    LangkahTutorial LangkahAwalDapur => Telur ? LangkahTutorial.AmbilKulit : LangkahTutorial.TuangAdonan;

    static void Tahan(bool ya)
    {
        GameClock.Ditahan = ya;
        AntreanPelanggan.Ditahan = ya;
        OpeningCutsceneManager.TahanPapan = ya;
        WajanMasakController.ModeTutorial = ya;
        if (!ya) WajanMasakController.InputDitahan = false;
    }

    // ===================== ALUR =====================

    IEnumerator Jalan()
    {
        // pindah ke dapur (manis / telur) di balik layar gelap
        yield return Redup(1f, 0.3f);
        KeDapurIni();
        CariReferensiDapur();
        yield return Tunggu(0.15f);

        var B = sequence.beats;
        for (int i = 0; i < B.Count; i++)
        {
            var b = B[i];
            if (SudahSelesai(b.langkah) && b.langkah != LangkahTutorial.None && Dapur(b.langkah)) continue;   // sudah dikerjakan duluan
            if (b.lines.Count > 0) yield return Penjelasan(b);
            if (b.langkah == LangkahTutorial.None) continue;
            int ulang = -1;
            yield return Interaksi(b, x => ulang = x);
            if (ulang >= 0) i = ulang - 1;   // martabak dibuang: kembali ke tuang adonan / ambil kulit
        }
        jalan = null;
        yield return Akhiri();
    }

    // ----- mode penjelasan -----
    IEnumerator Penjelasan(BeatTutorial b)
    {
        langkahAktif = LangkahTutorial.None;
        WajanMasakController.InputDitahan = true;
        PisauController.LepasYangDipegang();
        if (ToppingPrepManager.Instance != null) ToppingPrepManager.Instance.LepasTopping();
        if (PeganganDapur.I != null && PeganganDapur.I.Martabak == null) PeganganDapur.I.Batal();   // lepas bahan / kembalikan pisau
        if (penghalang != null) penghalang.Aktif = false;
        HentikanReaksi();
        StartCoroutine(PudarPetunjuk(0f));
        if (layar != null) layar.SetActive(true);
        StartCoroutine(Redup(redupPenjelasan, 0.3f));
        AturTargetSorot(b.langkah);
        if (stage.Tampil(Speaker.Abah)) yield return stage.Pindah(Speaker.Abah, posPenjelasan, 1f, 0.35f);
        else stage.AturPosisi(Speaker.Abah, posPenjelasan, 1f);

        foreach (var asli in b.lines)
        {
            var l = Salin(asli);
            if (l.customSfx != null && AudioManager.Instance != null) AudioManager.Instance.PlaySfx(l.customSfx);
            bool masuk = l.stageAction == StageAction.EnterFromLeft || l.stageAction == StageAction.EnterFromRight;
            if (!stage.Tampil(Speaker.Abah) && !masuk) { masuk = true; l.stageAction = StageAction.EnterFromRight; }
            if (masuk && !stage.Tampil(Speaker.Abah)) { yield return ui.Hilang(); yield return stage.Jalankan(l.stageAction, Speaker.Abah); }
            yield return ui.Muncul();
            stage.Pose(l);
            yield return ui.Tampilkan(l, ya => { if (ya) stage.Bicara(l.speaker, true); else stage.SelesaiBicara(l); });
            if (l.stageAction == StageAction.ExitToLeft || l.stageAction == StageAction.ExitToRight)
            {
                yield return ui.Hilang();
                yield return stage.Jalankan(l.stageAction, Speaker.Abah);
            }
        }
        yield return ui.Hilang();
    }

    // ----- mode interaksi (mini-guide) -----
    IEnumerator Interaksi(BeatTutorial b, System.Action<int> ulangDari)
    {
        var l = b.langkah;
        if (layar != null) layar.SetActive(false);
        StartCoroutine(Redup(0f, 0.25f));
        WajanMasakController.InputDitahan = false;
        if (l == LangkahTutorial.Kemas) PisauController.LepasYangDipegang();   // martabak tidak bisa diseret selama pisau dipegang
        if (l == LangkahTutorial.KemasTelur && PeganganDapur.I != null && PeganganDapur.I.Pisau != null) PeganganDapur.I.KembalikanPisau();
        if (l == LangkahTutorial.BalikPapan) papanDiklik = false;
        if (Dapur(l)) KeDapurIni();
        CariReferensiDapur();

        teksPetunjukAktif = Ganti(b.petunjuk);
        if (teksPetunjuk != null) teksPetunjuk.text = teksPetunjukAktif;
        StartCoroutine(PudarPetunjuk(1f));
        if (stage.Tampil(Speaker.Abah)) StartCoroutine(stage.Pindah(Speaker.Abah, posMini, skalaMini, 0.4f));
        else { stage.AturPosisi(Speaker.Abah, posMini, skalaMini); yield return stage.Masuk(Speaker.Abah, true); }
        stage.Pose(new DialogueLine { speaker = Speaker.Abah, raut = RautCutscene.Senang, gerak = GerakCutscene.Angguk });

        langkahAktif = l;
        if (penghalang != null) penghalang.Aktif = true;
        while (!SudahSelesai(l))
        {
            if (Dapur(l) && MartabakHilang())
            {
                langkahAktif = LangkahTutorial.None;
                if (penghalang != null) penghalang.Aktif = false;
                yield return Reaksi(sequence.reaksiDibuang, 2.6f);
                martabak = null;
                martabakTelur = null;
                pernahAdaTelur = false;
                var awal = LangkahAwalDapur;
                ulangDari(sequence.beats.FindIndex(x => x.langkah == awal));
                yield break;
            }
            yield return null;
        }

        langkahAktif = LangkahTutorial.None;
        if (penghalang != null) penghalang.Aktif = false;
        HentikanReaksi();
        AturTargetSorot(LangkahTutorial.None);
        yield return SetelahLangkah(l);
    }

    IEnumerator SetelahLangkah(LangkahTutorial l)
    {
        switch (l)
        {
            case LangkahTutorial.TuangAdonan:
                yield return Tunggu(0.9f);   // biarkan teko selesai menuang
                break;
            case LangkahTutorial.OlesMentega:
            case LangkahTutorial.TaburCokelat:
                if (ToppingPrepManager.Instance != null) ToppingPrepManager.Instance.LepasTopping();
                yield return Tunggu(0.4f);
                break;
            case LangkahTutorial.Kemas:
                yield return Tunggu(0.8f);
                break;
            case LangkahTutorial.KocokAdonan:
                yield return Tunggu(0.6f);   // kulit selesai terlipat
                break;
            case LangkahTutorial.KemasTelur:
                // kotak terbang ke atas lalu layar pindah sendiri ke meja depan
                for (float t = 0f; t < 4f && Stasiun.I != null && Stasiun.I.DiDapur; t += Time.unscaledDeltaTime) yield return null;
                yield return Tunggu(0.4f);
                break;
            case LangkahTutorial.KembaliKeMeja:
                yield return Tunggu(0.3f);
                break;
            case LangkahTutorial.BalikPapan:
                // papan berputar jadi BUKA, jam mulai jalan, 1 detik kemudian pelanggan lama Abah datang
                if (pembuka != null) pembuka.BukaPapan();
                GameClock.Ditahan = false;
                yield return Tunggu(1f);
                DatangkanTamu();
                yield return Tunggu(1.6f);
                break;
            case LangkahTutorial.SerahkanKotak:
                if (ceritaTamu != null && !DataPemain.CeritaTerbuka(ceritaTamu.id))
                {
                    // pelanggan masih di meja (gim dijeda selama cerita), lalu cerita perkenalannya diputar
                    yield return Tunggu(0.8f);
                    var dialogCerita = FindAnyObjectByType<DialogCerita>(FindObjectsInactive.Include);
                    if (dialogCerita != null)
                    {
                        StartCoroutine(PudarPetunjuk(0f));
                        if (stage.Tampil(Speaker.Abah)) yield return stage.Keluar(Speaker.Abah, true);
                        dialogCerita.Putar(ceritaTamu, false, tamu != null ? tamu : null);
                        yield return null;
                        while (dialogCerita.Tampil) yield return null;
                    }
                }
                // tunggu reaksi pelanggan & pelanggan pergi
                for (float t = 0f; t < 4f && tamu != null; t += Time.unscaledDeltaTime) yield return null;
                break;
            default:
                yield return Tunggu(0.35f);
                break;
        }
    }

    void Lewati()
    {
        if (!jalanku || selesai) return;
        lewati = true;
        if (jalan != null) StopCoroutine(jalan);
        jalan = null;
        StartCoroutine(Akhiri());
    }

    IEnumerator Akhiri()
    {
        if (selesai) yield break;
        selesai = true;
        langkahAktif = LangkahTutorial.None;
        if (penghalang != null) penghalang.Aktif = false;
        HentikanReaksi();
        AturTargetSorot(LangkahTutorial.None);
        StartCoroutine(PudarPetunjuk(0f));
        yield return ui.Hilang();
        if (layar != null) layar.SetActive(false);
        StartCoroutine(Redup(0f, 0.25f));
        if (stage.Tampil(Speaker.Abah)) yield return stage.Keluar(Speaker.Abah, true);

        Tahan(false);
        if (pembuka != null) pembuka.BukaPapan();
        if (tamu != null) tamu.SabarTanpaBatas = false;
        DataPemain.BukaCerita(sequence.tutorialId);
        if (ceritaTamu != null) DataPemain.BukaCerita(ceritaTamu.id);   // dilewati: barang dari cerita itu tetap terbuka
        Berjalan = jalanku = false;
        menunggu = Mathf.Max(0, menunggu - 1);
        rectSorot.Clear();
        GambarSorot();
        if (penghalang != null) penghalang.lolos.Clear();
        if (lewati && Stasiun.I != null && Stasiun.I.DiDapur && KotakSiap.Daftar.Count == 0 && martabak == null
            && martabakTelur == null) Stasiun.I.KeMeja();
        OnTutorialCompleted?.Invoke();
    }

    // ===================== LANGKAH =====================

    static bool Dapur(LangkahTutorial l) => (l >= LangkahTutorial.TuangAdonan && l <= LangkahTutorial.Kemas)
                                            || (l >= LangkahTutorial.AmbilKulit && l <= LangkahTutorial.KemasTelur);

    bool SudahSelesai(LangkahTutorial l)
    {
        if (l >= LangkahTutorial.AmbilKulit) return SudahSelesaiTelur(l);
        var m = martabak;
        bool dalamKotak = m != null && m.Lokasi == LokasiMartabak.DalamKotak;
        bool dikemas = KotakSiap.Daftar.Any(k => k.jenis == JenisMartabak.Manis);
        switch (l)
        {
            case LangkahTutorial.None: return true;
            case LangkahTutorial.TuangAdonan:
                if (wajan != null && wajan.MartabakAktif != null) { martabak = wajan.MartabakAktif; return true; }
                return dikemas;
            case LangkahTutorial.RatakanAdonan:
                return m == null ? dikemas : wajan == null || !wajan.FaseMeratakan || m.Lokasi != LokasiMartabak.Wajan;
            case LangkahTutorial.MasakSampaiSarang:
                return m == null ? dikemas : m.Lokasi != LokasiMartabak.Wajan || Matang(m)
                       || (wajan != null && (wajan.SarangPasUntukGula || wajan.SudahDitaburGula));
            case LangkahTutorial.TaburGula:
                return m == null ? dikemas : m.Lokasi != LokasiMartabak.Wajan
                       || (wajan != null && (wajan.SudahDitaburGula || !wajan.BisaDitaburGula));
            case LangkahTutorial.MasakSampaiMatang:
                return m == null ? dikemas : m.Lokasi != LokasiMartabak.Wajan || Matang(m);
            case LangkahTutorial.AngkatKeTalenan:
                return m == null ? dikemas : m.Lokasi == LokasiMartabak.MejaKerja || dalamKotak;
            case LangkahTutorial.OlesMentega:
                return m == null ? dikemas : m.RataMentega >= menteganMinimal || m.SudahDilipat || dalamKotak;
            case LangkahTutorial.TaburCokelat:
                return m == null ? dikemas : m.GetJumlahTopping(JenisTopping.Meses) >= mesesMinimal || m.SudahDilipat || dalamKotak;
            case LangkahTutorial.Lipat:
                return m == null ? dikemas : m.SudahDilipat || m.SudahDipotong || dalamKotak;
            case LangkahTutorial.Potong:
                return m == null ? dikemas : m.JumlahPotongan >= potonganMinimal || dalamKotak;
            case LangkahTutorial.Kemas:
                return dikemas;
            case LangkahTutorial.KembaliKeMeja:
                return Stasiun.I == null || !Stasiun.I.DiDapur;
            case LangkahTutorial.BalikPapan:
                return papanDiklik;
            case LangkahTutorial.SerahkanKotak:
                return tamu == null || !tamu.Menunggu;
        }
        return true;
    }

    // ----- langkah martabak telur -----
    bool DikemasTelur => KotakSiap.Daftar.Any(k => k.jenis == JenisMartabak.Telur);

    MartabakTelur CariMartabakTelur()
    {
        if (martabakTelur == null)
        {
            martabakTelur = FindObjectsByType<MartabakTelur>().FirstOrDefault(x => x.isActiveAndEnabled);
            if (martabakTelur != null) pernahAdaTelur = true;
        }
        return martabakTelur;
    }

    bool DiWajan(MartabakTelur m) => m != null && m.GetComponentInParent<Wajan>() != null;
    bool DiTalenan(MartabakTelur m) => m != null && m.GetComponentInParent<AreaPotong>() != null;
    bool Dipegang(MartabakTelur m) => m != null && PeganganDapur.I != null && PeganganDapur.I.Martabak == m;

    static bool MatangTelur(MartabakTelur m) => m.Kematangan == Kematangan.Matang || m.Kematangan == Kematangan.AgakGosong
                                                 || m.Kematangan == Kematangan.Gosong;

    bool SudahSelesaiTelur(LangkahTutorial l)
    {
        var m = CariMartabakTelur();
        bool dikemas = DikemasTelur;
        bool terlipat = m != null && m.Keadaan == MartabakTelur.Status.Lipat;
        switch (l)
        {
            case LangkahTutorial.AmbilKulit:
                return m != null || dikemas;
            case LangkahTutorial.MasukkanTelur:
                if (m == null) return dikemas;
                return (mangkuk != null && mangkuk.JumlahTelur >= telurMinimal) || m.Keadaan >= MartabakTelur.Status.Diaduk;
            case LangkahTutorial.MasukkanIsian:
                if (m == null) return dikemas;
                return (mangkuk != null && mangkuk.JumlahIsian >= 1) || m.Keadaan >= MartabakTelur.Status.Diaduk;
            case LangkahTutorial.KocokAdonan:
                return m == null ? dikemas : terlipat && (layarKocok == null || !layarKocok.Terbuka);
            case LangkahTutorial.TuangMinyak:
                return m == null ? dikemas : wajanTelur.Any(w => w != null && w.Berminyak) || DiWajan(m) || m.Masak > 0f;
            case LangkahTutorial.TaruhDiWajan:
                return m == null ? dikemas : DiWajan(m) || m.Masak > 0f;
            case LangkahTutorial.GorengTelur:
                return m == null ? dikemas : MatangTelur(m);
            case LangkahTutorial.AngkatTelurKeTalenan:
                return m == null ? dikemas : m.Masak > 0f && DiTalenan(m);
            case LangkahTutorial.PotongTelur:
                return m == null ? dikemas : m.PotongVertikal.Count >= 1 && m.PotongHorizontal.Count >= 1;
            case LangkahTutorial.KemasTelur:
                return dikemas;
        }
        return true;
    }

    static bool Matang(MartabakSurface m) => m.Tahap == TahapKematangan.Matang || m.Tahap == TahapKematangan.Gosong;

    // Martabak yang sedang dibuat dibuang ke tong (atau hilang) sebelum dikemas.
    bool MartabakHilang()
    {
        if (Telur) return langkahAktif != LangkahTutorial.AmbilKulit && pernahAdaTelur && martabakTelur == null && !DikemasTelur;
        if (KotakSiap.Daftar.Any(k => k.jenis == JenisMartabak.Manis)) return false;
        if (martabak == null)
            return langkahAktif != LangkahTutorial.TuangAdonan && (wajan == null || wajan.SedangKosong)
                   && MartabakSurface.MartabakDiMejaKerja == null;
        return martabak.Lokasi == LokasiMartabak.SedangDibuang;
    }

    // ===================== PELANGGAN PERTAMA =====================

    void DatangkanTamu()
    {
        var antre = AntreanPelanggan.I;
        if (antre == null) return;
        tamu = antre.DatangkanKhusus(tamuPertama, Telur ? PesananTamuTelur(antre.Data, kalimatPesananTelur) : PesananTamu(antre.Data));
        if (tamu != null) tamu.SabarTanpaBatas = true;   // santai, nggak usah buru-buru
    }

    // Pesanan pelanggan pertama = martabak cokelat yang baru dibuat (takaran, lipat, jumlah potong mengikuti kotaknya),
    // jadi pesanan pertama pasti cocok selama martabaknya matang.
    static Pesanan PesananTamu(DataPesanan d)
    {
        var kotak = KotakSiap.Daftar.LastOrDefault(k => k.jenis == JenisMartabak.Manis);
        int meses = kotak?.toppingManis?.Where(t => t != null && t.jenis == JenisTopping.Meses).Sum(t => t.jumlah) ?? 0;
        int potong = kotak != null && kotak.sudahDipotongManis && (kotak.jumlahPotonganManis == 4 || kotak.jumlahPotonganManis == 6
                     || kotak.jumlahPotonganManis == 8) ? kotak.jumlahPotonganManis : 8;
        bool dilipat = kotak == null || kotak.dilipatManis;
        var p = new Pesanan { jenis = JenisMartabak.Manis, harusDipotong = true, harusDilipat = dilipat, potong = potong };
        p.toppingManis[JenisTopping.Meses] = meses < 7 ? TakaranTopping.Sedikit : meses > 32 ? TakaranTopping.Banyak : TakaranTopping.Sedang;
        p.harga = d != null ? (d.hargaDasarManis > 0 ? d.hargaDasarManis : d.hargaDasar) + d.tambahanPerToppingManis : 28000;
        string angka = potong == 4 ? "empat" : potong == 6 ? "enam" : "delapan";
        p.kalimat = $"Wah, kiosnya buka lagi! Martabak manis cokelat satu ya, Nak. {(dilipat ? "Dilipat, " : "Nggak usah dilipat, ")}dipotong {angka}. Kangen rasanya!";
        return p;
    }

    // Pesanan pelanggan martabak telur = persis yang baru dibuat (telur, isian, jumlah potong mengikuti kotaknya).
    static Pesanan PesananTamuTelur(DataPesanan d, string kalimat)
    {
        var kotak = KotakSiap.Daftar.LastOrDefault(k => k.jenis == JenisMartabak.Telur);
        var p = new Pesanan { jenis = JenisMartabak.Telur, telur = JenisBahan.TelurAyam, jumlahTelur = 2, potong = 4 };
        if (kotak != null)
        {
            if (kotak.telur != null && kotak.telur.Count > 0)
            {
                p.telur = kotak.telur[0];
                p.jumlahTelur = kotak.telur.Count;
            }
            if (kotak.isian != null) foreach (var g in kotak.isian.GroupBy(j => j)) p.isian[g.Key] = g.Count();
            int potongan = (kotak.potongVertikal + 1) * (kotak.potongHorizontal + 1);
            if (potongan == 4 || potongan == 6 || potongan == 8) p.potong = potongan;
        }
        else p.isian[JenisBahan.DaunBawang] = 1;
        int harga = d != null ? d.hargaDasar + p.isian.Count * d.tambahanPerIsian : 30000;
        p.harga = harga;

        string angkaTelur = p.jumlahTelur switch { 1 => "satu", 2 => "dua", 3 => "tiga", 4 => "empat", _ => p.jumlahTelur.ToString() };
        string jenisTelur = p.telur == JenisBahan.TelurBebek ? "bebek" : "ayam";
        var isi = p.isian.Keys.Select(j => NamaIsian[(int)j]).ToList();
        string kalimatIsi = isi.Count == 0 ? "" : " Isinya " + string.Join(" sama ", isi) + ".";
        string angkaPotong = p.potong == 4 ? "empat" : p.potong == 6 ? "enam" : "delapan";
        p.kalimat = (kalimat ?? "").Replace("{telur}", $"{angkaTelur} telur {jenisTelur}").Replace("{isi}", kalimatIsi)
                                   .Replace("{potong}", angkaPotong);
        return p;
    }

    static readonly string[] NamaIsian = { "telur ayam", "telur bebek", "ayam", "kornet", "daging sapi", "sosis", "daun bawang" };

    string NamaTamu => tamu != null && tamu.Tokoh != null ? tamu.Tokoh.nama : tamuPertama != null ? tamuPertama.nama : "pelanggan";

    // ===================== TARGET, SOROT & PENGHALANG =====================

    void CariReferensiDapur()
    {
        if (Telur) { CariReferensiDapurTelur(); return; }
        if (wajan == null) wajan = FindObjectsByType<WajanMasakController>().FirstOrDefault(w => w.TipeWajan == TipeAdonan.AdonanCairManis);
        if (teko == null) teko = FindAnyObjectByType<TekoAdonanController>();
        if (toplesGula == null) toplesGula = FindAnyObjectByType<TaburGulaController>();
        if (pisau == null) pisau = FindAnyObjectByType<PisauController>();
        if (DapurManis.I != null)
        {
            if (areaKerja == null) areaKerja = CariAnak(DapurManis.I.transform, "AreaKerjaMartabak") ?? CariAnak(DapurManis.I.transform, "Talenan");
            if (tombolKeMeja == null) tombolKeMeja = CariAnak(DapurManis.I.transform, "TombolKeMeja");
        }
    }

    void CariReferensiDapurTelur()
    {
        if (baki == null) baki = FindAnyObjectByType<BakiAdonan>();
        if (mangkuk == null) mangkuk = FindAnyObjectByType<MangkukKocok>();
        if (pengocok == null) pengocok = FindAnyObjectByType<Pengocok>();
        if (layarKocok == null) layarKocok = FindAnyObjectByType<LayarKocok>();
        if (botol == null) botol = FindAnyObjectByType<BotolMinyak>();
        if (wajanTelur.Length == 0 || wajanTelur.Any(w => w == null)) wajanTelur = FindObjectsByType<Wajan>();
        if (areaPotong == null) areaPotong = FindAnyObjectByType<AreaPotong>();
        if (pisauTelur == null) pisauTelur = FindAnyObjectByType<Pisau>();
        if (kotakTelur == null) kotakTelur = FindAnyObjectByType<KotakMartabak>();
    }

    static RectTransform WadahBahanDari(JenisBahan j)
    {
        var w = FindObjectsByType<WadahBahan>().FirstOrDefault(x => x.jenis == j && x.isActiveAndEnabled);
        return w != null ? (RectTransform)w.transform : null;
    }

    // Persegi target dapur telur (diloloskan penghalang sekaligus disorot).
    void TargetTelur(LangkahTutorial l, List<Rect> hasil)
    {
        var m = martabakTelur;
        bool bisaDitunjuk = m != null && !Dipegang(m);
        switch (l)
        {
            case LangkahTutorial.AmbilKulit: Tambah(hasil, baki); break;
            case LangkahTutorial.MasukkanTelur: Tambah(hasil, WadahBahanDari(JenisBahan.TelurAyam)); Tambah(hasil, mangkuk); break;
            case LangkahTutorial.MasukkanIsian: Tambah(hasil, WadahBahanDari(isianContoh)); Tambah(hasil, mangkuk); break;
            case LangkahTutorial.KocokAdonan:
                if (layarKocok != null && layarKocok.Terbuka) { hasil.Add(new Rect(0f, 0f, Screen.width, Screen.height)); break; }
                Tambah(hasil, mangkuk); Tambah(hasil, pengocok);
                break;
            case LangkahTutorial.TuangMinyak:
                foreach (var b in FindObjectsByType<BotolMinyak>()) Tambah(hasil, b);
                break;
            case LangkahTutorial.TaruhDiWajan:
                if (bisaDitunjuk) Tambah(hasil, m);
                foreach (var w in wajanTelur) if (w != null && w.Berminyak) Tambah(hasil, w);
                if (!wajanTelur.Any(w => w != null && w.Berminyak)) foreach (var w in wajanTelur) Tambah(hasil, w);
                break;
            case LangkahTutorial.GorengTelur:
                { var w = m != null ? m.GetComponentInParent<Wajan>() : null; if (w != null) Tambah(hasil, w); else foreach (var x in wajanTelur) Tambah(hasil, x); }
                break;
            case LangkahTutorial.AngkatTelurKeTalenan:
                if (bisaDitunjuk && DiWajan(m)) Tambah(hasil, m.GetComponentInParent<Wajan>());
                Tambah(hasil, areaPotong);
                break;
            case LangkahTutorial.PotongTelur: Tambah(hasil, pisauTelur); Tambah(hasil, areaPotong); break;
            case LangkahTutorial.KemasTelur: Tambah(hasil, areaPotong); Tambah(hasil, kotakTelur); break;
        }
    }

    static RectTransform CariAnak(Transform akar, string nama)
    {
        foreach (var rt in akar.GetComponentsInChildren<RectTransform>(true)) if (rt.name == nama) return rt;
        return null;
    }

    static RectTransform Wadah(JenisTopping j)
    {
        var w = FindObjectsByType<WadahTopping>().FirstOrDefault(x => x.Jenis == j);
        return w != null ? (RectTransform)w.transform : null;
    }

    // Persegi layar yang ketukannya diloloskan untuk langkah ini (sekaligus yang disorot).
    void TargetLolos(LangkahTutorial l, List<Rect> hasil)
    {
        hasil.Clear();
        if (l >= LangkahTutorial.AmbilKulit) { TargetTelur(l, hasil); return; }
        RectTransform wjn = wajan != null ? wajan.RectWajan : null;
        switch (l)
        {
            case LangkahTutorial.TuangAdonan: Tambah(hasil, teko); break;
            case LangkahTutorial.RatakanAdonan:
            case LangkahTutorial.MasakSampaiSarang:
            case LangkahTutorial.MasakSampaiMatang: Tambah(hasil, wjn); break;
            case LangkahTutorial.TaburGula: Tambah(hasil, toplesGula); break;
            case LangkahTutorial.AngkatKeTalenan: Tambah(hasil, wjn); Tambah(hasil, areaKerja); break;
            case LangkahTutorial.OlesMentega: Tambah(hasil, Wadah(JenisTopping.Mentega)); Tambah(hasil, areaKerja); break;
            case LangkahTutorial.TaburCokelat: Tambah(hasil, Wadah(JenisTopping.Meses)); Tambah(hasil, areaKerja); break;
            case LangkahTutorial.Lipat: Tambah(hasil, areaKerja); break;
            case LangkahTutorial.Potong: Tambah(hasil, pisau); Tambah(hasil, areaKerja); break;
            case LangkahTutorial.Kemas:
                Tambah(hasil, areaKerja);
                if (KotakPembungkusController.Instance != null) Tambah(hasil, KotakPembungkusController.Instance);
                break;
            case LangkahTutorial.KembaliKeMeja: Tambah(hasil, tombolKeMeja); break;
            case LangkahTutorial.SerahkanKotak:
                foreach (var k in FindObjectsByType<KotakMejaKlik>()) Tambah(hasil, k);
                if (tamu != null) hasil.Add(LayarGrafis(tamu.transform));
                break;
        }
    }

    // Yang disorot: target lolos, ditambah papan (ketukan papan ditangkap penghalang, bukan diloloskan).
    void TargetSorot(LangkahTutorial l, List<Rect> hasil)
    {
        if (l == LangkahTutorial.BalikPapan) { hasil.Clear(); if (pembuka != null) Tambah(hasil, pembuka.Papan); return; }
        if (l == LangkahTutorial.KocokAdonan && layarKocok != null && layarKocok.Terbuka) { hasil.Clear(); return; }   // layar kocok penuh: tanpa cincin
        TargetLolos(l, hasil);
    }

    LangkahTutorial sorotPenjelasan = LangkahTutorial.None;
    void AturTargetSorot(LangkahTutorial l) => sorotPenjelasan = l;

    static void Tambah(List<Rect> hasil, Component c)
    {
        if (c == null || !c.gameObject.activeInHierarchy || !(c.transform is RectTransform rt)) return;
        var r = Layar(rt);
        if (r.width > 1f && r.height > 1f) hasil.Add(r);
    }

    static readonly Vector3[] sudut = new Vector3[4];
    static Rect Layar(RectTransform rt)
    {
        var c = rt.GetComponentInParent<Canvas>();
        Camera kam = c != null && c.rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay ? c.rootCanvas.worldCamera : null;
        rt.GetWorldCorners(sudut);
        Vector2 a = RectTransformUtility.WorldToScreenPoint(kam, sudut[0]), b = a;
        for (int i = 1; i < 4; i++)
        {
            var p = RectTransformUtility.WorldToScreenPoint(kam, sudut[i]);
            a = Vector2.Min(a, p); b = Vector2.Max(b, p);
        }
        return Rect.MinMaxRect(a.x, a.y, b.x, b.y);
    }

    // Gabungan grafis yang bisa diketuk (mis. badan pelanggan).
    static Rect LayarGrafis(Transform akar)
    {
        bool ada = false; Rect u = default;
        foreach (var g in akar.GetComponentsInChildren<Graphic>())
        {
            if (!g.raycastTarget || !g.gameObject.activeInHierarchy) continue;
            var r = Layar(g.rectTransform);
            u = ada ? Rect.MinMaxRect(Mathf.Min(u.xMin, r.xMin), Mathf.Min(u.yMin, r.yMin), Mathf.Max(u.xMax, r.xMax), Mathf.Max(u.yMax, r.yMax)) : r;
            ada = true;
        }
        return ada ? u : Layar((RectTransform)akar);
    }

    void LateUpdate()
    {
        if (!jalanku) return;
        if (penghalang != null)
        {
            if (penghalang.Aktif) TargetLolos(langkahAktif, penghalang.lolos);
            else penghalang.lolos.Clear();
        }
        var l = langkahAktif != LangkahTutorial.None ? langkahAktif : sorotPenjelasan;
        if (l == LangkahTutorial.None) rectSorot.Clear(); else TargetSorot(l, rectSorot);
        GambarSorot();
    }

    void GambarSorot()
    {
        if (sorot == null) return;
        while (cincin.Count < rectSorot.Count)
        {
            var baru = (RectTransform)Instantiate(sorot.gameObject, sorot.parent).transform;
            baru.name = sorot.name + cincin.Count;
            cincin.Add(baru);
        }
        float t = Time.unscaledTime;
        float denyut = 0.5f + 0.5f * Mathf.Sin(t * 5.5f);
        for (int i = 0; i < cincin.Count; i++)
        {
            bool tampil = i < rectSorot.Count;
            if (cincin[i].gameObject.activeSelf != tampil) cincin[i].gameObject.SetActive(tampil);
            if (!tampil) continue;
            var r = rectSorot[i];
            Vector2 a = KeLokal(r.min), b = KeLokal(r.max);
            float tepi = 18f + 8f * denyut;
            cincin[i].anchoredPosition = (a + b) * 0.5f;
            cincin[i].sizeDelta = new Vector2(Mathf.Abs(b.x - a.x) + tepi * 2f, Mathf.Abs(b.y - a.y) + tepi * 2f);
            var img = cincin[i].GetComponent<Image>();
            if (img != null) { var c = img.color; c.a = 0.55f + 0.45f * denyut; img.color = c; }
        }

        if (panah == null) return;
        bool adaPanah = rectSorot.Count > 0;
        if (panah.gameObject.activeSelf != adaPanah) panah.gameObject.SetActive(adaPanah);
        if (!adaPanah) return;
        // panah menunjuk target pertama: dari atas (atau dari bawah bila target terlalu dekat tepi atas)
        var t0 = rectSorot[0];
        Vector2 atas = KeLokal(new Vector2(t0.center.x, t0.yMax)), bawah = KeLokal(new Vector2(t0.center.x, t0.yMin));
        float batasAtas = kanvas.rect.height * 0.5f - 150f;
        bool dariBawah = atas.y + 120f > batasAtas;
        float ayun = 14f * Mathf.Abs(Mathf.Sin(t * 4f));
        panah.anchoredPosition = dariBawah ? bawah + Vector2.down * (60f + ayun) : atas + Vector2.up * (60f + ayun);
        panah.localRotation = Quaternion.Euler(0f, 0f, dariBawah ? 90f : -90f);   // sprite panah menghadap kanan
    }

    Vector2 KeLokal(Vector2 layar)
    {
        var induk = sorot != null && sorot.parent is RectTransform p ? p : kanvas;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(induk, layar, null, out Vector2 lokal);
        return lokal;
    }

    void KlikTerhalang(Vector2 layar)
    {
        if (!jalanku) return;
        if (langkahAktif == LangkahTutorial.BalikPapan && pembuka != null && pembuka.Papan != null
            && Layar(pembuka.Papan).Contains(layar))
        {
            papanDiklik = true;
            return;
        }
        if (langkahAktif == LangkahTutorial.OlesMentega
            && FindObjectsByType<WadahTopping>().Any(w => w.Jenis != JenisTopping.Mentega && Layar((RectTransform)w.transform).Contains(layar)))
        {
            MulaiReaksi(sequence.reaksiMenteganDulu, 3.2f);
            return;
        }
        if (Time.unscaledTime >= jedaReaksi) MulaiReaksi(sequence.reaksiSalahTempat, 2.4f);
    }

    void SaatTekanMerah()
    {
        if (jalanku && langkahAktif != LangkahTutorial.None) MulaiReaksi(sequence.reaksiTerlaluCepat, 3.4f);
    }

    // ===================== REAKSI & PETUNJUK =====================

    void MulaiReaksi(DialogueLine l, float lama)
    {
        if (l == null || string.IsNullOrEmpty(l.dialogueText)) return;
        HentikanReaksi();
        reaksi = StartCoroutine(Reaksi(l, lama));
    }

    void HentikanReaksi()
    {
        if (reaksi != null) StopCoroutine(reaksi);
        reaksi = null;
        if (teksPetunjuk != null) teksPetunjuk.text = teksPetunjukAktif;
        if (stage != null) stage.Bicara(Speaker.Abah, false);
    }

    IEnumerator Reaksi(DialogueLine asli, float lama)
    {
        if (asli == null) yield break;
        jedaReaksi = Time.unscaledTime + lama + 1.5f;
        var l = Salin(asli);
        if (teksPetunjuk != null) teksPetunjuk.text = l.dialogueText;
        if (petunjuk != null && petunjuk.alpha < 1f) StartCoroutine(PudarPetunjuk(1f));
        StartCoroutine(Letup(petunjuk != null ? (RectTransform)petunjuk.transform : null));
        stage.Pose(l);
        stage.Bicara(Speaker.Abah, true);
        yield return Tunggu(Mathf.Min(1.4f, 0.03f * l.dialogueText.Length));
        stage.SelesaiBicara(l);
        yield return Tunggu(lama);
        if (teksPetunjuk != null) teksPetunjuk.text = teksPetunjukAktif;
        stage.Pose(new DialogueLine { speaker = Speaker.Abah, raut = RautCutscene.Senang });
        reaksi = null;
    }

    void SetPetunjuk(float a)
    {
        if (petunjuk == null) return;
        petunjuk.alpha = a;
        petunjuk.blocksRaycasts = false;
        petunjuk.interactable = false;
    }

    IEnumerator PudarPetunjuk(float ke)
    {
        if (petunjuk == null) yield break;
        float dari = petunjuk.alpha;
        if (ke > dari) StartCoroutine(Letup((RectTransform)petunjuk.transform));
        for (float t = 0f; t < 0.2f; t += Time.unscaledDeltaTime) { SetPetunjuk(Mathf.Lerp(dari, ke, t / 0.2f)); yield return null; }
        SetPetunjuk(ke);
    }

    void SetRedup(float a)
    {
        if (redup == null) return;
        var c = redup.color; c.a = a; redup.color = c;
        redup.raycastTarget = false;
    }

    IEnumerator Redup(float ke, float lama)
    {
        if (redup == null) yield break;
        float dari = redup.color.a;
        for (float t = 0f; t < lama; t += Time.unscaledDeltaTime) { SetRedup(Mathf.Lerp(dari, ke, t / lama)); yield return null; }
        SetRedup(ke);
    }

    static IEnumerator Letup(RectTransform r)
    {
        if (r == null) yield break;
        for (float t = 0f; t < 0.25f; t += Time.unscaledDeltaTime)
        {
            float k = t / 0.25f;
            r.localScale = Vector3.one * (1f + 0.08f * Mathf.Sin(k * Mathf.PI));
            yield return null;
        }
        r.localScale = Vector3.one;
    }

    // ===================== BANTUAN =====================

    string Ganti(string s) => string.IsNullOrEmpty(s) ? "" : s.Replace("{tamu}", NamaTamu);

    DialogueLine Salin(DialogueLine a) => new DialogueLine
    {
        speaker = a.speaker,
        speakerDisplayName = a.speakerDisplayName,
        animationTrigger = a.animationTrigger,
        moodIcon = a.moodIcon,
        voiceCueSfx = a.voiceCueSfx,
        customSfx = a.customSfx,
        dialogueText = Ganti(a.dialogueText),
        stageAction = a.stageAction,
        raut = a.raut,
        pejamSetelahBicara = a.pejamSetelahBicara,
        gerak = a.gerak,
    };

    static IEnumerator Tunggu(float detik)
    {
        for (float t = 0f; t < detik; t += Time.unscaledDeltaTime) yield return null;
    }
}
