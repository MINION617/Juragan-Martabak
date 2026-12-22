using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Intro awal masuk gim di MainMenu:
/// 1) Kamera mulai menghadap langit pagi penuh seukuran layar (bagian atas latar_menu_dan_langit).
/// 2) Logo Juragan Martabak muncul lembut di tengah langit (+ bunyi chime), seluruh tombol & HUD masih tersembunyi.
/// 3) Logo memudar hilang.
/// 4) Kamera bergerak turun mulus melewati atap ruko menuju depan kedai & jalanan (+ kicau burung & angin pagi),
///    lalu tombol-tombol MainMenu & HUD muncul halus.
/// </summary>
public class LogoAwal : MonoBehaviour
{
    static bool sudahIntroSesiIni;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => sudahIntroSesiIni = false;

    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] float waktuTampil = 1.45f;
    [SerializeField] float durasiHilang = 0.65f;

    [Header("Intro Turun dari Langit")]
    [SerializeField] float durasiMunculLogo = 0.45f;
    [SerializeField] float durasiTurunLangit = 1.95f;
    [SerializeField] bool bisaLewatiDenganKlik = true;

    struct EntriHud
    {
        public CanvasGroup grup;
        public RectTransform rect;
        public Vector3 skalaAsli;
        public bool pakaiEfekMembal;
    }

    RectTransform rootCanvasRect;
    RectTransform latarTinggiRect;
    Image gambarLatarLama;
    MainMenuCarMotion mobilMenu;
    readonly List<EntriHud> daftarHud = new List<EntriHud>();

    RectTransform logoRect;
    Vector2 anchorMinAsli, anchorMaxAsli, posAsli, sizeAsli;
    bool dilewati;
    bool sedangIntro;
    float waktuMulaiIntro;

    void Awake()
    {
        if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
        logoRect = transform as RectTransform;
        if (logoRect != null)
        {
            anchorMinAsli = logoRect.anchorMin;
            anchorMaxAsli = logoRect.anchorMax;
            posAsli = logoRect.anchoredPosition;
            sizeAsli = logoRect.sizeDelta;
        }
    }

    IEnumerator Start()
    {
        var canvas = GetComponentInParent<Canvas>();
        rootCanvasRect = canvas != null ? canvas.rootCanvas.GetComponent<RectTransform>() : null;
        Sprite spriteLangit = Resources.Load<Sprite>("UpdateKedai/Art/latar_menu_dan_langit");

        // Bila sudah pernah melewati intro di sesi ini (mis. kembali dari GamePlay / AturDekorasi), langsung tampilkan menu.
        if (sudahIntroSesiIni || rootCanvasRect == null || spriteLangit == null)
        {
            if (canvasGroup != null) canvasGroup.alpha = 0f;
            gameObject.SetActive(false);
            yield break;
        }

        sudahIntroSesiIni = true;
        sedangIntro = true;
        dilewati = false;
        waktuMulaiIntro = Time.unscaledTime;

        Canvas.ForceUpdateCanvases();
        SiapkanLatarLangit(spriteLangit);
        AturPosisiKameraLangit(0f);
        KumpulkanDanSembunyikanSemuaHud();

        if (mobilMenu != null) mobilMenu.DitahanIntro = true;

        // Pastikan Logo berada di urutan depan di atas latar langit & pusatkan di tengah layar
        if (logoRect != null)
        {
            logoRect.SetAsLastSibling();
            logoRect.anchorMin = new Vector2(0.18f, 0.28f);
            logoRect.anchorMax = new Vector2(0.82f, 0.74f);
            logoRect.anchoredPosition = Vector2.zero;
            logoRect.sizeDelta = Vector2.zero;
            logoRect.localScale = Vector3.one * 0.86f;
        }

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;

        // Jeda singkat menatap langit pagi
        yield return TungguAtauLewati(0.18f);

        // 1) Logo Martabak muncul membal halus di langit
        PutarKlipIntro("UpdateKedai/Audio/sfx_intro_logo_pop", 0.82f);
        float t = 0f;
        float dMasuk = Mathf.Max(0.15f, durasiMunculLogo);
        while (t < dMasuk && !dilewati)
        {
            t += Time.unscaledDeltaTime;
            float u = Mathf.Clamp01(t / dMasuk);
            AturPosisiKameraLangit(0f);
            canvasGroup.alpha = Mathf.SmoothStep(0f, 1f, u);
            if (logoRect != null)
            {
                float s = EaseOutBack(u, 0.86f, 1f);
                logoRect.localScale = new Vector3(s, s, 1f);
            }
            yield return null;
        }
        if (!dilewati)
        {
            canvasGroup.alpha = 1f;
            if (logoRect != null) logoRect.localScale = Vector3.one;
        }

        // Tahan logo di tengah langit
        float tahan = Mathf.Clamp(waktuTampil, 0.8f, 1.65f);
        t = 0f;
        while (t < tahan && !dilewati)
        {
            t += Time.unscaledDeltaTime;
            AturPosisiKameraLangit(0f);
            if (logoRect != null)
                logoRect.anchoredPosition = new Vector2(0f, Mathf.Sin(t * 2.4f) * 5f);
            yield return null;
        }

        // 2) Logo memudar hilang di langit
        float dHilang = Mathf.Clamp(durasiHilang, 0.35f, 0.8f);
        t = 0f;
        while (t < dHilang && !dilewati)
        {
            t += Time.unscaledDeltaTime;
            float u = Mathf.Clamp01(t / dHilang);
            AturPosisiKameraLangit(0f);
            canvasGroup.alpha = 1f - Mathf.SmoothStep(0f, 1f, u);
            if (logoRect != null)
            {
                float s = Mathf.Lerp(1f, 0.95f, u);
                logoRect.localScale = new Vector3(s, s, 1f);
            }
            yield return null;
        }
        canvasGroup.alpha = 0f;

        // 3) Setelah logo hilang, BARU kamera bergerak turun mulus dari langit menuju depan kedai
        if (!dilewati)
        {
            PutarKlipIntro("UpdateKedai/Audio/sfx_intro_langit_turun", 0.78f);
            float dTurun = Mathf.Max(0.6f, durasiTurunLangit);
            t = 0f;
            while (t < dTurun && !dilewati)
            {
                t += Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(t / dTurun);
                AturPosisiKameraLangit(EaseInOutCubic(u));
                yield return null;
            }
        }

        // Selesai: kamera pas di depan kedai, pulihkan latar asli, jalankan mobil, munculkan semua tombol & HUD
        AturPosisiKameraLangit(1f);
        KembalikanLatarAsliBersih();
        if (mobilMenu != null) mobilMenu.DitahanIntro = false;

        if (dilewati)
        {
            TampilkanSemuaHudLangsung();
        }
        else
        {
            yield return AnimasiMunculHud();
        }

        PulihkanRectLogo();
        sedangIntro = false;
        gameObject.SetActive(false);
    }

    void Update()
    {
        if (!sedangIntro || !bisaLewatiDenganKlik || dilewati) return;

        // Abaikan klik di 0.25 detik pertama agar klik tombol Play di Unity Editor tidak langsung men-skip intro!
        if (Time.unscaledTime - waktuMulaiIntro < 0.25f) return;

        bool klik = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool sentuh = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
        bool tombol = Keyboard.current != null &&
                      (Keyboard.current.spaceKey.wasPressedThisFrame ||
                       Keyboard.current.enterKey.wasPressedThisFrame ||
                       Keyboard.current.escapeKey.wasPressedThisFrame);

        if (klik || sentuh || tombol) dilewati = true;
    }

    void SiapkanLatarLangit(Sprite spriteLangit)
    {
        Transform bgTr = rootCanvasRect.Find("Background");
        if (bgTr != null)
            gambarLatarLama = bgTr.GetComponentInChildren<Image>(true);

        mobilMenu = rootCanvasRect.GetComponentInChildren<MainMenuCarMotion>(true);

        // PENTING: Jadikan anak LANGSUNG dari rootCanvasRect (1920x1080), BUKAN anak dari Background (yang ukurannya 100x100)!
        var go = new GameObject("LatarLangitIntro", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        latarTinggiRect = go.GetComponent<RectTransform>();
        latarTinggiRect.SetParent(rootCanvasRect, false);
        if (bgTr != null)
            latarTinggiRect.SetSiblingIndex(bgTr.GetSiblingIndex() + 1);
        else
            latarTinggiRect.SetAsFirstSibling();

        // Bentang penuh kiri-ke-kanan layar (anchor X 0..1), jangkar tengah vertikal (anchor Y 0.5)
        latarTinggiRect.anchorMin = new Vector2(0f, 0.5f);
        latarTinggiRect.anchorMax = new Vector2(1f, 0.5f);
        latarTinggiRect.pivot = new Vector2(0.5f, 0.5f);
        latarTinggiRect.localScale = Vector3.one;

        var img = go.GetComponent<Image>();
        img.sprite = spriteLangit;
        img.raycastTarget = false;
        img.preserveAspect = false;
    }

    // progres 0 = paruh atas tekstur (Langit Pagi) menutup layar penuh;
    // progres 1 = paruh bawah tekstur (Kedai bgMainMenu) menutup layar penuh persis 1:1.
    void AturPosisiKameraLangit(float progres)
    {
        if (latarTinggiRect == null || rootCanvasRect == null) return;
        float h = rootCanvasRect.rect.height > 100f ? rootCanvasRect.rect.height : 1080f;
        latarTinggiRect.sizeDelta = new Vector2(0f, h * 2f);
        latarTinggiRect.anchoredPosition = new Vector2(0f, Mathf.Lerp(-h * 0.5f, h * 0.5f, progres));
    }

    void KembalikanLatarAsliBersih()
    {
        if (gambarLatarLama != null) gambarLatarLama.enabled = true;
        if (latarTinggiRect != null) Destroy(latarTinggiRect.gameObject);
        latarTinggiRect = null;
    }

    void KumpulkanDanSembunyikanSemuaHud()
    {
        daftarHud.Clear();
        Transform bgTr = rootCanvasRect.Find("Background");
        Transform carTr = mobilMenu != null ? mobilMenu.transform : null;

        for (int i = 0; i < rootCanvasRect.childCount; i++)
        {
            var tr = rootCanvasRect.GetChild(i) as RectTransform;
            if (tr == null || !tr.gameObject.activeSelf) continue;
            if (tr == transform || tr == latarTinggiRect || tr == bgTr || tr == carTr) continue;
            if (tr.name == "LoadingOverlay") continue;

            var cg = tr.GetComponent<CanvasGroup>();
            if (cg == null) cg = tr.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            cg.interactable = false;
            cg.blocksRaycasts = false;

            // Hanya tombol individual (MAIN!, Dekorasi, HP-ku) yang diberi efek scale bounce;
            // container layar penuh (MartabakMenuRoot, HudUang, UI) cukup fade-in halus agar posisi pojoknya tidak bergeser.
            bool membal = tr.name.StartsWith("Tombol");
            daftarHud.Add(new EntriHud
            {
                grup = cg,
                rect = tr,
                skalaAsli = tr.localScale,
                pakaiEfekMembal = membal
            });
        }
    }

    void TampilkanSemuaHudLangsung()
    {
        foreach (var e in daftarHud)
        {
            if (e.grup == null) continue;
            e.grup.alpha = 1f;
            e.grup.interactable = true;
            e.grup.blocksRaycasts = true;
            if (e.rect != null) e.rect.localScale = e.skalaAsli;
        }
    }

    IEnumerator AnimasiMunculHud()
    {
        float durasiPerItem = 0.28f;
        float jedaStagger = 0.055f;
        float total = durasiPerItem + jedaStagger * Mathf.Max(0, daftarHud.Count - 1);
        float waktu = 0f;

        while (waktu < total)
        {
            waktu += Time.unscaledDeltaTime;
            for (int i = 0; i < daftarHud.Count; i++)
            {
                var e = daftarHud[i];
                if (e.grup == null) continue;
                float lokal = Mathf.Clamp01((waktu - i * jedaStagger) / durasiPerItem);
                e.grup.alpha = Mathf.SmoothStep(0f, 1f, lokal);
                if (e.pakaiEfekMembal && e.rect != null)
                {
                    float faktor = EaseOutBack(lokal, 0.85f, 1f);
                    e.rect.localScale = e.skalaAsli * faktor;
                }
            }
            yield return null;
        }
        TampilkanSemuaHudLangsung();
    }

    void PulihkanRectLogo()
    {
        if (logoRect == null) return;
        logoRect.anchorMin = anchorMinAsli;
        logoRect.anchorMax = anchorMaxAsli;
        logoRect.anchoredPosition = posAsli;
        logoRect.sizeDelta = sizeAsli;
        logoRect.localScale = Vector3.one;
    }

    IEnumerator TungguAtauLewati(float detik)
    {
        float t = 0f;
        while (t < detik && !dilewati)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }
    }

    static void PutarKlipIntro(string pathResources, float vol)
    {
        if (AudioManager.Instance == null) return;
        var klip = Resources.Load<AudioClip>(pathResources);
        if (klip != null) AudioManager.Instance.PlaySfx(klip, vol);
    }

    static float EaseInOutCubic(float x) =>
        x < 0.5f ? 4f * x * x * x : 1f - Mathf.Pow(-2f * x + 2f, 3f) * 0.5f;

    static float EaseOutBack(float x, float dari, float ke)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float p = 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        return Mathf.LerpUnclamped(dari, ke, p);
    }
}
