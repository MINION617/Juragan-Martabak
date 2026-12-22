using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Intro awal masuk gim di MainMenu (sekali tiap gim dibuka):
/// 1) Layar hitam berisi logo tim MBG (introTim), lalu hitamnya memudar jadi langit pagi.
/// 2) Logo Juragan Martabak muncul di tengah langit dan MENUNGGU ketukan (klik / sentuh / Spasi / Enter).
/// 3) Setelah diketuk: logo memudar, kamera turun melewati atap ruko ke depan kedai, tombol & HUD muncul halus.
///    Ketukan kedua saat kamera turun = langsung ke menu.
/// </summary>
public class LogoAwal : MonoBehaviour
{
    static bool sudahIntroSesiIni;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => sudahIntroSesiIni = false;

    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] float durasiHilang = 0.65f;

    [Header("Logo tim di layar hitam")]
    [Tooltip("Panel hitam + lencana MBG (nonaktif di scene). Kosong = langsung ke langit.")]
    [SerializeField] CanvasGroup introTim;
    [SerializeField] float waktuLogoTim = 1.5f;
    [SerializeField] float durasiHitamKeLangit = 1.2f;

    [Header("Intro Turun dari Langit")]
    [SerializeField] string teksKetuk = "Ketuk layar untuk mulai";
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

    // Awan & burung di langit: anak latar langit, jadi ikut naik saat kamera turun.
    struct Melayang
    {
        public RectTransform rect;
        public Vector2 awal;
        public float laju, ayun, lebar;
        public Image gambar;
        public Sprite[] kepak;   // null = awan
    }
    readonly List<Melayang> isiLangit = new List<Melayang>();

    RectTransform logoRect;
    Vector2 anchorMinAsli, anchorMaxAsli, posAsli, sizeAsli;
    bool dilewati, bolehLewati;
    TMP_Text petunjukKetuk;
    bool sedangIntro;
    float waktuMulaiIntro;

    void Awake()
    {
        if (introTim != null && !sudahIntroSesiIni)   // hitam sejak frame pertama
        {
            introTim.gameObject.SetActive(true);
            introTim.alpha = 1f;
            introTim.blocksRaycasts = true;
        }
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
            if (introTim != null) introTim.gameObject.SetActive(false);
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

        yield return HitamKeLangit();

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

        // Tahan logo di tengah langit sampai pemain mengetuk
        BuatPetunjukKetuk();
        for (t = 0f; !BaruDiketuk(); t += Time.unscaledDeltaTime)
        {
            AturPosisiKameraLangit(0f);
            if (logoRect != null)
                logoRect.anchoredPosition = new Vector2(0f, Mathf.Sin(t * 2.4f) * 5f);
            if (petunjukKetuk != null)
                petunjukKetuk.alpha = Mathf.Clamp01(t / 0.4f) * (0.7f + 0.3f * Mathf.Cos(t * 3.5f));
            yield return null;
        }
        if (petunjukKetuk != null) Destroy(petunjukKetuk.gameObject);
        bolehLewati = bisaLewatiDenganKlik;
        yield return null;   // ketukan yang sama tidak dihitung lagi sebagai "lewati"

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
        if (sedangIntro && bolehLewati && BaruDiketuk()) dilewati = true;
        if (latarTinggiRect != null) GerakkanLangit(Time.unscaledTime - waktuMulaiIntro);
    }

    // Abaikan 0,25 detik pertama supaya klik tombol Play di Unity Editor tidak ikut terhitung.
    bool BaruDiketuk()
    {
        if (Time.unscaledTime - waktuMulaiIntro < 0.25f) return false;
        var tuts = Keyboard.current;
        return (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            || (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            || (tuts != null && (tuts.spaceKey.wasPressedThisFrame || tuts.enterKey.wasPressedThisFrame || tuts.escapeKey.wasPressedThisFrame));
    }

    // Logo tim di layar hitam (ketuk = percepat), lalu hitamnya memudar memperlihatkan langit.
    IEnumerator HitamKeLangit()
    {
        if (introTim == null) yield break;
        introTim.transform.SetAsLastSibling();
        for (float t = 0f; t < waktuLogoTim && !BaruDiketuk(); t += Time.unscaledDeltaTime) yield return null;
        for (float t = 0f; t < durasiHitamKeLangit; t += Time.unscaledDeltaTime)
        {
            introTim.alpha = 1f - Mathf.SmoothStep(0f, 1f, t / durasiHitamKeLangit);
            yield return null;
        }
        introTim.gameObject.SetActive(false);
    }

    void BuatPetunjukKetuk()
    {
        var contoh = rootCanvasRect.GetComponentInChildren<TMP_Text>(true);
        var go = new GameObject("PetunjukKetuk", typeof(RectTransform), typeof(TextMeshProUGUI));
        var r = (RectTransform)go.transform;
        r.SetParent(rootCanvasRect, false);
        r.anchorMin = new Vector2(0.2f, 0.245f);
        r.anchorMax = new Vector2(0.8f, 0.315f);
        r.offsetMin = r.offsetMax = Vector2.zero;
        petunjukKetuk = go.GetComponent<TMP_Text>();
        if (contoh != null) petunjukKetuk.font = contoh.font;
        petunjukKetuk.text = teksKetuk;
        petunjukKetuk.fontSize = 46f;
        petunjukKetuk.alignment = TextAlignmentOptions.Center;
        petunjukKetuk.color = Color.white;
        petunjukKetuk.outlineWidth = 0.25f;   // terbaca di atas langit maupun atap
        petunjukKetuk.outlineColor = new Color32(92, 51, 26, 255);
        petunjukKetuk.raycastTarget = false;
        petunjukKetuk.alpha = 0f;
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
        IsiLangit();
    }

    // x, y dari pojok kiri atas langit (kanvas 1920x1080); laju dalam satuan kanvas per detik.
    void IsiLangit()
    {
        isiLangit.Clear();
        TambahMelayang("awan_2", 1180f, 95f, 0.75f, 14f, 3f);
        TambahMelayang("awan_1", 150f, 120f, 1f, 24f, 5f);
        TambahMelayang("awan_2", 640f, 60f, 0.9f, 19f, 4f);
        TambahMelayang("awan_3", 1330f, 330f, 1.1f, 38f, 6f);
        TambahMelayang("awan_1", -60f, 470f, 0.85f, 32f, 5f);
        TambahMelayang("burung_1", 420f, 250f, 1f, 85f, 14f, "burung_2");
        TambahMelayang("burung_1", 350f, 290f, 0.8f, 85f, 12f, "burung_2");
        TambahMelayang("burung_1", 330f, 225f, 0.7f, 85f, 10f, "burung_2");
        GerakkanLangit(0f);
    }

    void TambahMelayang(string nama, float x, float y, float skala, float laju, float ayun, string kepak = null)
    {
        var sp = Resources.Load<Sprite>("UpdateKedai/Art/" + nama);
        if (sp == null) return;
        var go = new GameObject(nama, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var r = (RectTransform)go.transform;
        r.SetParent(latarTinggiRect, false);
        r.anchorMin = r.anchorMax = new Vector2(0f, 1f);
        r.pivot = new Vector2(0f, 1f);
        r.sizeDelta = sp.rect.size * skala;
        var gambar = go.GetComponent<Image>();
        gambar.sprite = sp;
        gambar.raycastTarget = false;
        isiLangit.Add(new Melayang
        {
            rect = r, awal = new Vector2(x, -y), laju = laju, ayun = ayun, lebar = r.sizeDelta.x, gambar = gambar,
            kepak = kepak == null ? null : new[] { sp, Resources.Load<Sprite>("UpdateKedai/Art/" + kepak) }
        });
    }

    void GerakkanLangit(float t)
    {
        float layar = rootCanvasRect.rect.width;
        for (int i = 0; i < isiLangit.Count; i++)
        {
            var m = isiLangit[i];
            // lewat tepi kanan = muncul lagi dari luar tepi kiri
            float x = Mathf.Repeat(m.awal.x + m.lebar + m.laju * t, layar + m.lebar) - m.lebar;
            m.rect.anchoredPosition = new Vector2(x, m.awal.y + Mathf.Sin(t * (m.kepak == null ? 0.7f : 1.6f) + i) * m.ayun);
            if (m.kepak != null) m.gambar.sprite = m.kepak[(int)(t * 5f + i * 0.4f) % 2];
        }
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
        isiLangit.Clear();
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
            if (tr.name == "LoadingOverlay" || (introTim != null && tr == introTim.transform)) continue;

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
