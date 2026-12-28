using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Mengelola aksi tombol utama "MAIN!" di scene MainMenu:
/// mencegah klik ganda, memutar efek suara klik melalui AudioManager,
/// menampilkan overlay transisi loading ("MEMUAT KEDAI...") dengan progress bar dinamis,
/// lalu berpindah mulus ke scene GamePlay.
/// Papan mode kanan bawah: Cerita / Rush membuka panel pilih hari (PanelHariModeUI), Bebas langsung main.
/// Main pertama langsung ke prolog + Hari 1.
/// </summary>
[DisallowMultipleComponent]
public class MainMenuManager : MonoBehaviour
{
    [Header("Tujuan Scene")]
    [SerializeField] private string namaSceneGameplay = "GamePlay";
    [SerializeField] private string namaSceneDekorasi = "AturDekorasi";

    [Header("Referensi Tombol Utama")]
    [SerializeField] private Button tombolMain;

    [Header("Papan Mode (kanan bawah): kartu Bebas terbuka / terkunci")]
    [SerializeField] private Sprite kertasBebas;
    [SerializeField] private Sprite kertasBebasKunci;
    [SerializeField] private Sprite ikonBebas;
    [SerializeField] private Sprite ikonGembok;

    [Header("Efek Suara Klik")]
    [SerializeField] private AudioClip sfxButtonClick;
    [SerializeField, Range(0f, 1f)] private float volumeKlik = 0.85f;

    [Header("Overlay Transisi Loading (Opsional)")]
    [SerializeField] private GameObject panelLoadingOverlay;
    [SerializeField] private CanvasGroup canvasGroupLoading;
    [SerializeField] private Image barLoadingIsi;
    [SerializeField] private TMP_Text teksStatusLoading;
    [SerializeField] private TMP_Text teksPersenLoading;
    [SerializeField, Min(0.05f)] private float durasiFadeIn = 0.22f;
    [SerializeField, Min(0.20f)] private float durasiMinimalLoading = 0.65f;

    private bool sedangMemuat;
    private PanelHariModeUI panelCerita, panelRush;
    private PeringkatUI peringkat;

    public bool SedangMemuat => sedangMemuat;

    private void Awake()
    {
        sedangMemuat = false;
        GameModeManager.KeModeNormal();   // kembali ke Menu Pagi dari Rush mana pun = mode biasa lagi
        if (panelLoadingOverlay != null)
        {
            panelLoadingOverlay.SetActive(false);
        }
        if (tombolMain != null) peringkat = PeringkatUI.Pasang(tombolMain.transform.parent);
    }

    private void Start()
    {
        foreach (var p in FindObjectsByType<PanelHariModeUI>(FindObjectsInactive.Include))
            if (p.Cerita) panelCerita = p; else panelRush = p;
        // cadangan: tanpa panel Rush di scene, Mode Rush tetap bisa lewat aplikasi HP-ku
        var rushHp = FindAnyObjectByType<PilihHariUI>(FindObjectsInactive.Include);
        if (panelRush == null && rushHp != null) rushHp.PasangKeHp();
        if (panelCerita != null && panelRush != null) AturPapanMode();
        DataTugas.CekHarian();   // tanggal baru = misi harian diulang + absen (Login)
        if (peringkat != null && Peringkat.Baru >= 0) peringkat.Buka();   // baru masuk 10 besar Mode Bebas: isi nama
    }

    // Tombol MAIN!: pemain baru langsung ke prolog + Hari 1; selain itu buka panel Pilih Mode (Cerita / Rush).
    public void MulaiGame()
    {
        if (sedangMemuat) return;
        // main pertama (prolog belum dilihat) langsung ke prolog + Hari 1; selain itu pilih mode
        if (panelCerita != null && !PemainBaru)
        {
            KlikTombol();
            panelCerita.Buka(this);
            return;
        }
        Lanjut();
    }

    // ===== Tombol mode di kanan bawah: Rush (kiri), Cerita (kanan), Bebas di bawahnya =====
    static bool PemainBaru
    {
        get
        {
            var awal = DataKomik.Prolog;
            return awal != null && awal.SiapDiputar && !DataPemain.CeritaTerbuka(awal.id) && DataPemain.HariTerbuka == 1;
        }
    }

    // Papan Mode tersimpan di scene (Canvas/PapanMode). Di sini hanya isi keterangan,
    // tampilan Bebas terkunci/terbuka, dan aksi ketuk.
    void AturPapanMode()
    {
        var papan = tombolMain != null ? tombolMain.transform.parent.Find("PapanMode") : null;
        if (papan == null) return;   // papan belum dipasang: tombol MAIN! lama tetap dipakai
        tombolMain.gameObject.SetActive(false);

        int main = DataPemain.HariMain;
        bool bebas = DataPemain.BebasTerbuka;
        string subCerita = PemainBaru ? "Mulai Cerita!" : bebas ? "Main Ulang"
                         : DataPemain.HariTertahan ? $"Ulang Hari {main}" : $"Lanjut Hari {main}";
        string subBebas = bebas ? $"Hari {DataPemain.HariBebas}" : "Tamatkan Cerita";

        Kartu(papan, "KartuRush", $"Hari {DataPemain.RushTerbuka}", () => { KlikTombol(); panelRush.Buka(this); });
        Kartu(papan, "KartuCerita", subCerita, () => { if (PemainBaru) MulaiGame(); else { KlikTombol(); panelCerita.Buka(this); } });
        var kb = Kartu(papan, "KartuBebas", subBebas, () => { if (DataPemain.BebasTerbuka) MulaiBebas(); else KlikTombol(); });
        if (kb != null)
        {
            if (kertasBebas != null && kertasBebasKunci != null) kb.GetComponent<Image>().sprite = bebas ? kertasBebas : kertasBebasKunci;
            var ikon = kb.Find("Ikon");
            if (ikon != null && ikonBebas != null && ikonGembok != null) ikon.GetComponent<Image>().sprite = bebas ? ikonBebas : ikonGembok;
        }
    }

    static Transform Kartu(Transform papan, string nama, string sub, UnityEngine.Events.UnityAction klik)
    {
        var k = papan.Find(nama);
        if (k == null) return null;
        var b = k.GetComponent<Button>();
        b.onClick.RemoveAllListeners();
        b.onClick.AddListener(klik);
        var tx = k.Find("Sub");
        if (tx != null) tx.GetComponent<TMP_Text>().text = sub;
        return k;
    }

    void KlikTombol()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick(sfxButtonClick, volumeKlik);
    }

    // Main ulang hari cerita yang sudah selesai: komik & event tidak diputar lagi, uang tetap didapat, progres tidak mundur.
    public void MainUlang(int hari)
    {
        if (sedangMemuat) return;
        GameModeManager.KeModeNormal();
        DataPemain.HariIni = hari;
        Muat();
    }

    // Lanjut cerita: hari terjauh (atau hari terakhir diulang selama syarat hari berikutnya belum lengkap).
    public void Lanjut()
    {
        if (sedangMemuat) return;
        GameModeManager.KeModeNormal();
        DataPemain.HariIni = DataPemain.HariMain;
        // Awal mula: pemain baru (Hari 1) melihat komik prolog dulu, sekali per simpanan.
        var prolog = DataKomik.Prolog;
        if (prolog != null && prolog.SiapDiputar && !DataPemain.CeritaTerbuka(prolog.id) && DataPemain.HariMain == 1)
        {
            sedangMemuat = true;
            KomikCutscenePlayer.Putar(prolog, false, Muat);
            return;
        }
        Muat();
    }

    // Mode Bebas (setelah Tamat): satu hari campuran santai & sibuk.
    public void MulaiBebas()
    {
        if (sedangMemuat) return;
        GameModeManager.MulaiBebas();
        Muat();
    }

    // Kartu hari di aplikasi Mode Rush (HP-ku).
    public void MulaiRush(int hari)
    {
        if (sedangMemuat) return;
        GameModeManager.MulaiRush(hari);
        Muat();
    }

    // Tombol "Dekorasi": buka scene AturDekorasi (pasang & atur letak dekorasi milik pemain).
    public void BukaDekorasi()
    {
        if (sedangMemuat) return;
        sedangMemuat = true;
        Time.timeScale = 1f;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick(sfxButtonClick, volumeKlik);
        SceneManager.LoadScene(namaSceneDekorasi);
    }

    private void Muat()
    {
        sedangMemuat = true;

        // 1. Halangi klik ganda pada tombol MAIN!
        if (tombolMain != null)
        {
            tombolMain.interactable = false;
        }

        Time.timeScale = 1f;

        // 2. Putar efek suara klik melalui AudioManager (atau fallback lokal bila belum ada)
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick(sfxButtonClick, volumeKlik);
        }
        else if (sfxButtonClick != null)
        {
            var cam = Camera.main;
            Vector3 pos = cam != null ? cam.transform.position : Vector3.zero;
            AudioSource.PlayClipAtPoint(sfxButtonClick, pos, volumeKlik * MartabakMenuUI.SfxVolume);
        }

        // 3. Jalankan transisi loading asinkron bila overlay tersedia, atau langsung muat scene GamePlay
        if (panelLoadingOverlay != null)
        {
            StartCoroutine(ProsesTransisiKeGameplay());
        }
        else
        {
            SceneManager.LoadScene(namaSceneGameplay);
        }
    }

    private IEnumerator ProsesTransisiKeGameplay()
    {
        panelLoadingOverlay.transform.SetAsLastSibling();
        panelLoadingOverlay.SetActive(true);

        if (canvasGroupLoading == null)
        {
            canvasGroupLoading = panelLoadingOverlay.GetComponent<CanvasGroup>();
        }
        if (canvasGroupLoading != null)
        {
            canvasGroupLoading.alpha = 0f;
            canvasGroupLoading.blocksRaycasts = true;
            canvasGroupLoading.interactable = true;
        }

        if (teksStatusLoading != null)
        {
            teksStatusLoading.text = "MEMUAT KEDAI...";
        }
        AturProgresBar(0f);

        // Animasi fade-in lembut pada layar loading
        float waktuFade = 0f;
        while (waktuFade < durasiFadeIn)
        {
            waktuFade += Time.unscaledDeltaTime;
            if (canvasGroupLoading != null)
            {
                canvasGroupLoading.alpha = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(waktuFade / durasiFadeIn));
            }
            yield return null;
        }
        if (canvasGroupLoading != null) canvasGroupLoading.alpha = 1f;

        // Mulai pemuatan scene GamePlay secara asinkron & isi loading bar secara dinamis
        AsyncOperation operasi = SceneManager.LoadSceneAsync(namaSceneGameplay);
        if (operasi == null)
        {
            SceneManager.LoadScene(namaSceneGameplay);
            yield break;
        }

        operasi.allowSceneActivation = false;
        float progresTampil = 0f;
        float waktuBerjalan = 0f;

        while (!operasi.isDone)
        {
            waktuBerjalan += Time.unscaledDeltaTime;
            float progresAsli = Mathf.Clamp01(operasi.progress / 0.9f);
            float batasWaktu = Mathf.Clamp01(waktuBerjalan / Mathf.Max(0.1f, durasiMinimalLoading));
            float targetProgres = Mathf.Min(progresAsli, batasWaktu);

            progresTampil = Mathf.MoveTowards(progresTampil, targetProgres, Time.unscaledDeltaTime * 2.4f);
            AturProgresBar(progresTampil);

            if (progresAsli >= 0.99f && progresTampil >= 0.99f)
            {
                AturProgresBar(1f);
                yield return null;
                operasi.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    private void AturProgresBar(float nilai)
    {
        float p = Mathf.Clamp01(nilai);
        if (barLoadingIsi != null)
        {
            if (barLoadingIsi.type == Image.Type.Filled)
            {
                barLoadingIsi.fillAmount = p;
            }
            else
            {
                var rt = barLoadingIsi.rectTransform;
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = new Vector2(Mathf.Max(0.02f, p), 1f);
            }
        }

        if (teksPersenLoading != null)
        {
            teksPersenLoading.text = Mathf.RoundToInt(p * 100f) + "%";
        }
    }
}
