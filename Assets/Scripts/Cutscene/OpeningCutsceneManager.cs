using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Cutscene pembuka (Hari 1, sekali per save): layar terang dari gelap ke meja kios dengan papan TUTUP, Pak Kumis
// melongok dari kanan, lalu Abah masuk dari kiri; tiap baris memicu pose/raut tokoh + kotak dialog.
// Akhir (atau Skip): kotak dialog hilang, layar gelap ±0,4 detik, HUD gameplay muncul, gim berjalan,
// OnCutsceneCompleted dipanggil, papan dibalik jadi BUKA.
// Selama cutscene gim dijeda (timeScale 0): jam tidak jalan, pelanggan belum datang.
// Papan juga mengikuti jam di luar cutscene: BUKA saat warung buka, TUTUP setelah tutup.
public class OpeningCutsceneManager : MonoBehaviour
{
    [SerializeField] DialogueSequence sequence;
    [SerializeField] CutsceneStageController stage;
    [SerializeField] DialogueUIController ui;
    [Tooltip("Lapisan cutscene (penangkap ketukan + kotak dialog + log). Nonaktif di luar cutscene.")]
    [SerializeField] GameObject layar;
    [SerializeField] Image layarHitam;
    [Tooltip("HUD gameplay yang disembunyikan selama cutscene (jam, uang, tombol dapur, menu...). " +
             "Kosong = otomatis: semua anak Canvas yang aktif kecuali objek ini & nama di daftar pengecualian.")]
    [SerializeField] GameObject[] hudDisembunyikan;
    [SerializeField] string[] kecualiHud = { "Background", "DialogCerita", "PanelTutupHari" };

    [Header("Papan TUTUP / BUKA")]
    [SerializeField] RectTransform papan;
    [SerializeField] TMP_Text teksPapan;
    [SerializeField] GameClock jam;
    [SerializeField] Color warnaTutup = new Color(0.78f, 0.2f, 0.16f), warnaBuka = new Color(0.27f, 0.52f, 0.2f);

    [Header("Kapan diputar")]
    [SerializeField, Min(1)] int hariPutar = 1;
    [Tooltip("Hanya sekali per save (ditandai lewat sequenceId). Matikan untuk menguji berulang kali.")]
    [SerializeField] bool hanyaSekali = true;

    [Header("Waktu & audio")]
    [SerializeField, Min(0f)] float lamaFadeMasuk = 0.8f;
    [SerializeField, Min(0f)] float lamaGelap = 0.4f;
    [SerializeField, Min(0f)] float jedaAntarTokoh = 0.5f;
    [Tooltip("Opsional: BGM selama cutscene (akustik/lo-fi sore). Kosong = BGM gameplay tetap.")]
    [SerializeField] AudioClip bgmCutscene;

    public UnityEvent OnCutsceneCompleted;

    public static bool Berjalan { get; private set; }
    // Diisi tutorial Abah: papan tetap TUTUP sampai pemain membaliknya sendiri (BukaPapan).
    public static bool TahanPapan;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() { Berjalan = false; TahanPapan = false; }

    public RectTransform Papan => papan;
    public bool PapanBuka => papanBuka;

    Coroutine jalan;
    bool mengakhiri, papanBuka;
    CanvasGroup[] cgHud;

    void Awake()
    {
        if (hudDisembunyikan == null || hudDisembunyikan.Length == 0) hudDisembunyikan = CariHud();
        cgHud = new CanvasGroup[hudDisembunyikan.Length];
        for (int i = 0; i < cgHud.Length; i++)
        {
            if (hudDisembunyikan[i] == null) continue;
            cgHud[i] = hudDisembunyikan[i].GetComponent<CanvasGroup>();
            if (cgHud[i] == null) cgHud[i] = hudDisembunyikan[i].AddComponent<CanvasGroup>();
        }
        if (ui != null) ui.SkipDiminta += Lewati;

        bool digantiKomik = false;
        if (!GameModeManager.IsRushMode && DataPemain.HariIni == hariPutar)
        {
            var komikH1 = DataKomik.UntukHari(hariPutar);
            if (komikH1 != null && komikH1.SiapDiputar && komikH1.gantikanOpeningHari1)
                digantiKomik = true;
        }

        bool putar = !digantiKomik && sequence != null && sequence.lines.Count > 0 && !GameModeManager.IsRushMode
                     && DataPemain.HariIni == hariPutar && !(hanyaSekali && DataPemain.CeritaTerbuka(sequence.sequenceId));
        if (putar) Siapkan();
        else
        {
            if (layar != null) layar.SetActive(false);
            if (layarHitam != null) layarHitam.gameObject.SetActive(false);
            papanBuka = !TahanPapan && (jam == null || jam.IsOpen);
            AturPapan(papanBuka);
            if (digantiKomik && sequence != null) DataPemain.BukaCerita(sequence.sequenceId);
        }
    }

    GameObject[] CariHud()
    {
        var canvas = GetComponentInParent<Canvas>();
        if (canvas == null) return new GameObject[0];
        var akar = canvas.rootCanvas.transform;
        var hasil = new System.Collections.Generic.List<GameObject>();
        foreach (Transform anak in akar)
            if (anak != transform && anak.gameObject.activeSelf && System.Array.IndexOf(kecualiHud, anak.name) < 0)
                hasil.Add(anak.gameObject);
        return hasil.ToArray();
    }

    void OnDestroy()
    {
        if (ui != null) ui.SkipDiminta -= Lewati;
        if (Berjalan) { Berjalan = false; Time.timeScale = 1f; }
    }

    void Start()
    {
        if (Berjalan) jalan = StartCoroutine(Jalan());
        else if (!GameModeManager.IsRushMode && DataPemain.HariIni == hariPutar)
        {
            var komikH1 = DataKomik.UntukHari(hariPutar);
            if (komikH1 != null && komikH1.SiapDiputar && komikH1.gantikanOpeningHari1)
                StartCoroutine(TungguKomikLaluSelesai());
        }
    }

    IEnumerator TungguKomikLaluSelesai()
    {
        yield return null;
        while (KomikCutscenePlayer.Berjalan) yield return null;
        OnCutsceneCompleted?.Invoke();
    }

    // Bisa dipanggil dari tombol/panel lain untuk memutar ulang.
    public void Putar()
    {
        if (Berjalan || sequence == null) return;
        Siapkan();
        jalan = StartCoroutine(Jalan());
    }

    void Siapkan()
    {
        Berjalan = true;
        mengakhiri = false;
        Time.timeScale = 0f;
        if (layar != null) layar.SetActive(true);
        if (ui != null) ui.Bersihkan();
        if (stage != null) stage.SembunyikanSemua();
        if (layarHitam != null) { layarHitam.gameObject.SetActive(true); layarHitam.raycastTarget = false; SetHitam(1f); }
        SetHud(false);
        papanBuka = false;
        AturPapan(false);
        if (bgmCutscene != null && AudioManager.Instance != null) AudioManager.Instance.PastikanBgmBerjalan(bgmCutscene);
    }

    void Update()
    {
        if (Berjalan) { if (Time.timeScale != 0f) Time.timeScale = 0f; }   // jaga gim tetap dijeda
        else if (!TahanPapan && jam != null && jam.IsOpen != papanBuka) { papanBuka = jam.IsOpen; StartCoroutine(BalikPapan(papanBuka)); }
        if (papan != null && papan.gameObject.activeInHierarchy)
            papan.localRotation = Quaternion.Euler(0f, 0f, 1.6f * Mathf.Sin(Time.unscaledTime * 1.3f));   // papan bergoyang pelan
    }

    IEnumerator Jalan()
    {
        yield return Fade(1f, 0f, lamaFadeMasuk);
        yield return Tunggu(0.35f);
        var L = sequence.lines;
        for (int i = 0; i < L.Count; i++)
        {
            var b = L[i];
            if (b.customSfx != null && AudioManager.Instance != null) AudioManager.Instance.PlaySfx(b.customSfx);
            if (b.stageAction == StageAction.EnterFromLeft || b.stageAction == StageAction.EnterFromRight)
            {
                yield return ui.Hilang();
                yield return stage.Jalankan(b.stageAction, b.speaker);
            }
            yield return ui.Muncul();
            stage.Pose(b);
            yield return ui.Tampilkan(b, ya => { if (ya) stage.Bicara(b.speaker, true); else stage.SelesaiBicara(b); });
            if (b.stageAction == StageAction.ExitToLeft || b.stageAction == StageAction.ExitToRight)
            {
                yield return ui.Hilang();
                yield return stage.Jalankan(b.stageAction, b.speaker);
                if (i < L.Count - 1) yield return Tunggu(jedaAntarTokoh);
            }
        }
        jalan = null;
        yield return Akhiri();
    }

    void Lewati()
    {
        if (!Berjalan || mengakhiri) return;
        if (jalan != null) StopCoroutine(jalan);
        jalan = null;
        StartCoroutine(Akhiri());
    }

    IEnumerator Akhiri()
    {
        mengakhiri = true;
        yield return ui.Hilang();
        bool gelap = sequence.fadeToGameplayOnEnd && layarHitam != null;
        if (gelap) yield return Fade(0f, 1f, lamaGelap);
        stage.SembunyikanSemua();
        if (layar != null) layar.SetActive(false);
        SetHud(true);
        if (bgmCutscene != null && AudioManager.Instance != null) AudioManager.Instance.PastikanBgmBerjalan(AudioManager.Instance.BgmSesuaiMode);
        DataPemain.BukaCerita(sequence.sequenceId);
        Berjalan = false;
        Time.timeScale = 1f;
        if (gelap) yield return Fade(1f, 0f, lamaGelap);
        if (layarHitam != null) layarHitam.gameObject.SetActive(false);
        OnCutsceneCompleted?.Invoke();
        yield return Tunggu(0.35f);
        if (!TahanPapan && (jam == null || jam.IsOpen)) { papanBuka = true; yield return BalikPapan(true); }
    }

    // Papan langsung (tanpa animasi), mis. tutorial memastikan papan TUTUP di awal.
    public void SetPapan(bool buka)
    {
        papanBuka = buka;
        AturPapan(buka);
    }

    // Papan berputar jadi BUKA (dipanggil tutorial saat pemain mengetuk papan).
    public void BukaPapan()
    {
        if (papanBuka) return;
        papanBuka = true;
        StartCoroutine(BalikPapan(true));
    }

    // ===== Bantuan =====

    void SetHud(bool tampil)
    {
        foreach (var cg in cgHud)
        {
            if (cg == null) continue;
            cg.alpha = tampil ? 1f : 0f;
            cg.blocksRaycasts = tampil;
        }
    }

    void SetHitam(float a)
    {
        if (layarHitam == null) return;
        var c = layarHitam.color; c.a = a; layarHitam.color = c;
    }

    IEnumerator Fade(float dari, float ke, float lama)
    {
        if (layarHitam == null) yield break;
        for (float t = 0f; t < lama; t += Time.unscaledDeltaTime) { SetHitam(Mathf.Lerp(dari, ke, t / lama)); yield return null; }
        SetHitam(ke);
    }

    static IEnumerator Tunggu(float detik)
    {
        for (float t = 0f; t < detik; t += Time.unscaledDeltaTime) yield return null;
    }

    void AturPapan(bool buka)
    {
        if (teksPapan == null) return;
        teksPapan.text = buka ? "BUKA" : "TUTUP";
        teksPapan.color = buka ? warnaBuka : warnaTutup;
    }

    // papan diputar (menyempit lalu melebar lagi dengan sisi lain)
    IEnumerator BalikPapan(bool buka)
    {
        if (papan == null) { AturPapan(buka); yield break; }
        for (float t = 0f; t < 0.14f; t += Time.unscaledDeltaTime) { papan.localScale = new Vector3(1f - t / 0.14f, 1f, 1f); yield return null; }
        AturPapan(buka);
        DataSuara.Putar(Suara.AmbilBahan);
        for (float t = 0f; t < 0.3f; t += Time.unscaledDeltaTime)
        {
            float k = t / 0.3f;
            float e = 1f + 2.2f * Mathf.Pow(k - 1f, 3f) + 1.2f * Mathf.Pow(k - 1f, 2f);
            papan.localScale = new Vector3(e, 1f, 1f);
            yield return null;
        }
        papan.localScale = Vector3.one;
    }
}
