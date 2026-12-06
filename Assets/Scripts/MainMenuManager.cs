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
/// MAIN! = mode cerita/harian biasa (hari terjauh). Mode Rush dimulai dari HP-ku (PilihHariUI -> MulaiRush).
/// </summary>
[DisallowMultipleComponent]
public class MainMenuManager : MonoBehaviour
{
    [Header("Tujuan Scene")]
    [SerializeField] private string namaSceneGameplay = "GamePlay";
    [SerializeField] private string namaSceneDekorasi = "AturDekorasi";

    [Header("Referensi Tombol Utama")]
    [SerializeField] private Button tombolMain;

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

    public bool SedangMemuat => sedangMemuat;

    private void Awake()
    {
        sedangMemuat = false;
        GameModeManager.KeModeNormal();   // kembali ke Menu Pagi dari Rush mana pun = mode biasa lagi
        if (panelLoadingOverlay != null)
        {
            panelLoadingOverlay.SetActive(false);
        }
    }

    private void Start()
    {
        // Panel Pilih Hari pindah ke HP-ku sebagai aplikasi Mode Rush
        var rush = FindAnyObjectByType<PilihHariUI>(FindObjectsInactive.Include);
        if (rush != null) rush.PasangKeHp();
    }

    // Tombol MAIN!: langsung main hari cerita terjauh (mode biasa).
    public void MulaiGame()
    {
        if (sedangMemuat) return;
        GameModeManager.KeModeNormal();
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
