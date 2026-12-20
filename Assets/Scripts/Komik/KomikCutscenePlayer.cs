using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Pemutar komik cutscene bergaya Zenless Zone Zero (1:1 dengan KomikPreview):
/// - Panel pertama tiap halaman mulai FULL 100% (belum terpotong), lalu menyusut & terpotong diagonal
///   secara dinamis saat diklik/Spasi untuk memunculkan panel ke-2, ke-3, dan ke-4.
/// - Multi-halaman bergeser horizontal sambil meredupkan halaman lama.
/// - Balon dialog hitam berbingkai putih khas ZZZ menempel di tiap slot panel (ikut bergerak mulus),
///   efek typewriter TMP + blip suara, zoom-punch, shake, sepia -> warna, tombol Auto/Log/Skip.
/// - Membangun Canvas UI sendiri secara otomatis (sortingOrder = 50), bekerja di GamePlay maupun MainMenu.
/// </summary>
public class KomikCutscenePlayer : MonoBehaviour
{
    public static KomikCutscenePlayer I { get; private set; }
    public static bool Berjalan { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic()
    {
        I = null;
        Berjalan = false;
    }

    // Warna tema ZZZ x Juragan Martabak
    static readonly Color ColVoid = new Color(0.024f, 0.024f, 0.035f, 1f);
    static readonly Color ColHudBg = new Color(0.047f, 0.051f, 0.071f, 0.90f);
    static readonly Color ColGold = new Color(0.961f, 0.725f, 0.259f, 1f);
    static readonly Color ColCyan = new Color(0.220f, 0.882f, 1.000f, 1f);
    static readonly Color ColBubbleBg = new Color(0.043f, 0.047f, 0.063f, 0.98f);
    static readonly Color ColNarasiBg = new Color(0.035f, 0.039f, 0.055f, 0.94f);
    static readonly Color ColNarasiText = new Color(0.965f, 0.918f, 0.824f, 1f);
    static readonly Color ColMuted = new Color(0.65f, 0.67f, 0.72f, 1f);

    Canvas rootCanvas;
    CanvasGroup rootCg;
    RectTransform comicTrack;
    TMP_Text txtTagHari, txtJudul, txtHalaman, txtAutoLabel;
    Image btnAutoBg, autoDotImg;
    RectTransform progressBarParent;
    readonly List<Image> progressDots = new List<Image>();

    GameObject logOverlay;
    TMP_Text logTextContent;
    ScrollRect logScroll;

    TMP_FontAsset fontAktif;
    Sprite spRoundedFill, spRoundedBorder, spHalftone;
    Shader shaderSepia;

    AudioSource sfxSource;
    AudioClip clipTick, clipPop, clipSwoosh, clipImpact, clipPageTurn;

    DataKomik dataAktif;
    bool modePutarUlang;
    Action onSelesai;

    readonly List<PageRuntime> pages = new List<PageRuntime>();
    readonly List<LogEntry> logHistory = new List<LogEntry>();

    int stepIndex = -1;
    int currentPage = 0;
    float trackTargetX = 0f;
    float trackCurrentX = 0f;
    float trackVelocity = 0f;

    bool isTyping;
    bool autoPlay;
    float autoCountdown = -1f;
    bool closing;

    Coroutine typingCo;
    TMP_Text activeTypingTmp;
    string activeFullText = "";

    float savedTimeScale = 1f;
    bool changedTimeScale;

    class LogEntry
    {
        public int stepIdx;
        public string speaker;
        public string text;
        public bool isNarration;
    }

    class PageRuntime
    {
        public RectTransform root;
        public CanvasGroup cg;
        public LayoutHalamanKomik layout;
        public readonly List<PanelSlotRuntime> slots = new List<PanelSlotRuntime>();
    }

    class PanelSlotRuntime
    {
        public RectTransform root;
        public CanvasGroup cg;
        public RectTransform frameRoot;
        public UIQuadMask quadMask;
        public UIQuadOutline quadOutline;
        public Image panelImage;
        public Material sepiaMat;
        public RectTransform bubbleLayer;
        public GameObject stampObj;

        public PanelKomikData data;
        public bool visible;
        public bool active;
        public bool colorRestored;

        // State animasi halus
        public Vector2 curMin, curMax, tgtMin, tgtMax;
        public Vector2 curTL, curTR, curBR, curBL;
        public Vector2 tgtTL, tgtTR, tgtBR, tgtBL;
        public Vector2 curOffset;
        public float curAlpha, tgtAlpha;
        public float curBrightness, tgtBrightness;
        public float curSepia, tgtSepia;
        public float curScale = 1.06f, tgtScale = 1f;
        public float shakeTimer;
        public float revealElapsed;
    }

    /// <summary>Memastikan KomikCutscenePlayer tersedia di scene aktif.</summary>
    public static KomikCutscenePlayer PastikanAda()
    {
        if (I != null) return I;
        var existing = FindAnyObjectByType<KomikCutscenePlayer>(FindObjectsInactive.Include);
        if (existing != null)
        {
            I = existing;
            return I;
        }
        var go = new GameObject("KomikCutsceneZZZ");
        I = go.AddComponent<KomikCutscenePlayer>();
        return I;
    }

    /// <summary>Memutar satu bab DataKomik bergaya Zenless Zone Zero.</summary>
    public static bool Putar(DataKomik data, bool putarUlang = false, Action selesai = null)
    {
        if (data == null || !data.SiapDiputar)
        {
            selesai?.Invoke();
            return false;
        }
        var player = PastikanAda();
        player.MulaiPutar(data, putarUlang, selesai);
        return true;
    }

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
        SiapkanSumberDaya();
        BangunUI();
        rootCanvas.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (I == this) I = null;
        if (Berjalan)
        {
            Berjalan = false;
            if (changedTimeScale) Time.timeScale = savedTimeScale;
        }
        BersihkanMaterial();
    }

    // =========================================================================
    // PERSIAPAN PROCEDURAL ASSETS & SFX
    // =========================================================================
    void SiapkanSumberDaya()
    {
        // Cari TMP font dari game agar konsisten
        fontAktif = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        var existingTmp = FindAnyObjectByType<TMP_Text>(FindObjectsInactive.Include);
        if (existingTmp != null && existingTmp.font != null) fontAktif = existingTmp.font;
        if (fontAktif == null) fontAktif = TMP_Settings.defaultFontAsset;

        var baseMat = Resources.Load<Material>("Komik/KomikSepiaBase");
        shaderSepia = baseMat != null ? baseMat.shader : Shader.Find("UI/KomikPanelSepia");

        spRoundedFill = BuatSpriteRounded(64, 14, true, 0);
        spRoundedBorder = BuatSpriteRounded(64, 14, false, 4);
        spHalftone = BuatSpriteHalftone(16);

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;
        sfxSource.ignoreListenerPause = true;

        clipTick = BuatClipTick();
        clipPop = BuatClipPop();
        clipSwoosh = BuatClipSwoosh();
        clipImpact = BuatClipImpact();
        clipPageTurn = BuatClipPageTurn();
    }

    // Tulisan efek suara panel (TIN TIN!, KWEK!) meletup di atas panel, lalu bunyinya diputar.
    void MunculkanEfekTulisan(PanelSlotRuntime slot, bool bunyi, bool instan)
    {
        if (slot.data.efekTulisan == null) return;
        foreach (var e in slot.data.efekTulisan)
        {
            if (e == null || string.IsNullOrWhiteSpace(e.teks)) continue;
            KomikEfekTulisan.Buat(slot.root, slot.panelImage.rectTransform, e, fontAktif, instan).transform.SetAsLastSibling();
            if (instan) continue;   // bunyi juga untuk panel yang terbuka otomatis (panel pertama komik)
            var clip = e.clip != null ? e.clip : BunyiKomikProsedural.Ambil(e.bunyi);
            if (clip != null) StartCoroutine(BunyiTertunda(clip, e.jeda + 0.08f));
        }
    }

    IEnumerator BunyiTertunda(AudioClip clip, float jeda)
    {
        yield return new WaitForSecondsRealtime(jeda);
        PlaySfx(clip, 0.8f);
    }

    void PlaySfx(AudioClip clip, float vol = 0.7f)
    {
        if (clip == null || sfxSource == null) return;
        float master = AudioManager.Instance != null && AudioManager.Instance.SfxSource != null
            ? Mathf.Clamp01(AudioManager.Instance.SfxSource.volume)
            : 0.8f;
        sfxSource.PlayOneShot(clip, vol * Mathf.Max(0.25f, master));
    }

    // =========================================================================
    // BANGUN CANVAS & HUD KHAS ZENLESS ZONE ZERO
    // =========================================================================
    void BangunUI()
    {
        var canvasGo = new GameObject("CanvasKomikZZZ", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);

        rootCanvas = canvasGo.GetComponent<Canvas>();
        rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        rootCanvas.sortingOrder = 50;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        rootCg = canvasGo.AddComponent<CanvasGroup>();

        // Latar gelap penuh + penangkap klik layar
        var backdrop = BuatRect("Backdrop", canvasGo.transform, Vector2.zero, Vector2.one);
        var bgImg = backdrop.gameObject.AddComponent<Image>();
        bgImg.color = ColVoid;
        bgImg.raycastTarget = true;
        var clickBtn = backdrop.gameObject.AddComponent<Button>();
        clickBtn.transition = Selectable.Transition.None;
        clickBtn.onClick.AddListener(OnStageClicked);

        // Viewport horizontal halaman komik
        var viewport = BuatRect("ComicViewport", canvasGo.transform, Vector2.zero, Vector2.one);
        viewport.gameObject.AddComponent<RectMask2D>();
        comicTrack = BuatRect("ComicTrack", viewport, Vector2.zero, Vector2.one);

        // Rel halftone titik di sisi kiri & kanan (ciri khas ZZZ!)
        BuatHalftoneRail("RailLeft", canvasGo.transform, new Vector2(0f, 0f), new Vector2(0.062f, 1f));
        BuatHalftoneRail("RailRight", canvasGo.transform, new Vector2(0.938f, 0f), new Vector2(1f, 1f));

        // --- TOP HUD ---
        var hudTop = BuatRect("HudTop", canvasGo.transform, new Vector2(0f, 1f), new Vector2(1f, 1f));
        hudTop.pivot = new Vector2(0.5f, 1f);
        hudTop.sizeDelta = new Vector2(0f, 92f);
        hudTop.anchoredPosition = Vector2.zero;
        var hudTopBg = hudTop.gameObject.AddComponent<Image>();
        hudTopBg.color = new Color(0.02f, 0.02f, 0.03f, 0.72f);
        hudTopBg.raycastTarget = false;

        // Badge bab kiri atas
        var badge = BuatRect("ChapterBadge", hudTop, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f));
        badge.pivot = new Vector2(0f, 0.5f);
        badge.anchoredPosition = new Vector2(36f, 0f);
        badge.sizeDelta = new Vector2(620f, 54f);
        var badgeImg = badge.gameObject.AddComponent<Image>();
        badgeImg.sprite = spRoundedFill;
        badgeImg.type = Image.Type.Sliced;
        badgeImg.color = ColHudBg;
        badgeImg.raycastTarget = false;

        var accentBar = BuatRect("AccentBar", badge, new Vector2(0f, 0f), new Vector2(0f, 1f));
        accentBar.pivot = new Vector2(0f, 0.5f);
        accentBar.sizeDelta = new Vector2(6f, 0f);
        accentBar.gameObject.AddComponent<Image>().color = ColGold;

        var hlg = badge.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(22, 18, 8, 8);
        hlg.spacing = 14f;
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.childControlWidth = false;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        txtTagHari = BuatTeks("TagHari", badge, "HARI 01", 19, ColGold, FontStyles.Bold);
        txtTagHari.rectTransform.sizeDelta = new Vector2(96f, 36f);
        txtTagHari.alignment = TextAlignmentOptions.Center;

        txtJudul = BuatTeks("JudulBab", badge, "Kios Abah Buka Lagi", 23, Color.white, FontStyles.Bold);
        txtJudul.rectTransform.sizeDelta = new Vector2(350f, 36f);
        txtJudul.alignment = TextAlignmentOptions.MidlineLeft;
        txtJudul.overflowMode = TextOverflowModes.Ellipsis;

        txtHalaman = BuatTeks("HalPill", badge, "HAL 1 / 1", 18, ColMuted, FontStyles.Bold);
        txtHalaman.rectTransform.sizeDelta = new Vector2(115f, 36f);
        txtHalaman.alignment = TextAlignmentOptions.MidlineRight;

        // Tombol kontrol kanan atas: Auto, Log, Skip
        var controls = BuatRect("HudControls", hudTop, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f));
        controls.pivot = new Vector2(1f, 0.5f);
        controls.anchoredPosition = new Vector2(-36f, 0f);
        controls.sizeDelta = new Vector2(410f, 52f);
        var ctrlHlg = controls.gameObject.AddComponent<HorizontalLayoutGroup>();
        ctrlHlg.spacing = 12f;
        ctrlHlg.childAlignment = TextAnchor.MiddleRight;
        ctrlHlg.childControlWidth = false;
        ctrlHlg.childControlHeight = true;
        ctrlHlg.childForceExpandWidth = false;

        var autoBtn = BuatHudPill(controls, "BtnAuto", "Auto", 136f, out btnAutoBg, out txtAutoLabel);
        autoBtn.onClick.AddListener(ToggleAuto);
        var dotRt = BuatRect("AutoDot", autoBtn.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f));
        dotRt.anchoredPosition = new Vector2(24f, 0f);
        dotRt.sizeDelta = new Vector2(14f, 14f);
        autoDotImg = dotRt.gameObject.AddComponent<Image>();
        autoDotImg.sprite = spRoundedFill;
        autoDotImg.color = ColMuted;
        autoDotImg.raycastTarget = false;
        txtAutoLabel.margin = new Vector4(16f, 0f, 0f, 0f);

        var logBtn = BuatHudPill(controls, "BtnLog", "Log", 112f, out _, out _);
        logBtn.onClick.AddListener(BukaLog);

        var skipBtn = BuatHudPill(controls, "BtnSkip", "Skip", 112f, out _, out _);
        skipBtn.onClick.AddListener(Lewati);

        // --- BOTTOM PROGRESS BAR & HINT ---
        var hudBot = BuatRect("HudBottom", canvasGo.transform, new Vector2(0f, 0f), new Vector2(1f, 0f));
        hudBot.pivot = new Vector2(0.5f, 0f);
        hudBot.sizeDelta = new Vector2(0f, 64f);
        var hudBotBg = hudBot.gameObject.AddComponent<Image>();
        hudBotBg.color = new Color(0.02f, 0.02f, 0.03f, 0.78f);
        hudBotBg.raycastTarget = false;

        progressBarParent = BuatRect("ProgressDots", hudBot, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f));
        progressBarParent.pivot = new Vector2(0f, 0.5f);
        progressBarParent.anchoredPosition = new Vector2(40f, 0f);
        progressBarParent.sizeDelta = new Vector2(620f, 14f);
        var pHlg = progressBarParent.gameObject.AddComponent<HorizontalLayoutGroup>();
        pHlg.spacing = 8f;
        pHlg.childAlignment = TextAnchor.MiddleLeft;
        pHlg.childControlWidth = false;
        pHlg.childControlHeight = false;

        var hint = BuatTeks("PromptHint", hudBot, "Klik layar atau tekan [Spasi] untuk lanjut  >", 20, new Color(1f, 1f, 1f, 0.82f), FontStyles.Bold);
        var hr = hint.rectTransform;
        hr.anchorMin = new Vector2(1f, 0.5f);
        hr.anchorMax = new Vector2(1f, 0.5f);
        hr.pivot = new Vector2(1f, 0.5f);
        hr.anchoredPosition = new Vector2(-40f, 0f);
        hr.sizeDelta = new Vector2(560f, 36f);
        hint.alignment = TextAlignmentOptions.MidlineRight;

        // --- LOG MODAL OVERLAY ---
        BangunPanelLog(canvasGo.transform);
    }

    void BuatHalftoneRail(string nama, Transform parent, Vector2 min, Vector2 max)
    {
        var rt = BuatRect(nama, parent, min, max);
        var bg = rt.gameObject.AddComponent<Image>();
        bg.color = new Color(0.02f, 0.02f, 0.03f, 0.58f);
        bg.raycastTarget = false;

        var dots = BuatRect("Dots", rt, Vector2.zero, Vector2.one);
        var raw = dots.gameObject.AddComponent<RawImage>();
        raw.texture = spHalftone.texture;
        raw.color = new Color(1f, 1f, 1f, 0.10f);
        raw.uvRect = new Rect(0f, 0f, 8f, 68f);
        raw.raycastTarget = false;
    }

    void BangunPanelLog(Transform parent)
    {
        logOverlay = new GameObject("LogOverlay", typeof(RectTransform), typeof(Image));
        logOverlay.transform.SetParent(parent, false);
        var lr = logOverlay.GetComponent<RectTransform>();
        lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one;
        lr.offsetMin = Vector2.zero; lr.offsetMax = Vector2.zero;
        logOverlay.GetComponent<Image>().color = new Color(0.01f, 0.01f, 0.02f, 0.82f);

        var card = BuatRect("LogCard", logOverlay.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        card.sizeDelta = new Vector2(1040f, 720f);
        var cardImg = card.gameObject.AddComponent<Image>();
        cardImg.sprite = spRoundedFill;
        cardImg.type = Image.Type.Sliced;
        cardImg.color = new Color(0.055f, 0.059f, 0.082f, 0.98f);

        var cardBorder = BuatRect("Border", card, Vector2.zero, Vector2.one);
        var cbImg = cardBorder.gameObject.AddComponent<Image>();
        cbImg.sprite = spRoundedBorder;
        cbImg.type = Image.Type.Sliced;
        cbImg.color = new Color(1f, 1f, 1f, 0.28f);
        cbImg.raycastTarget = false;

        var title = BuatTeks("Title", card, "RIWAYAT DIALOG KOMIK", 26, ColGold, FontStyles.Bold);
        title.rectTransform.anchorMin = new Vector2(0f, 1f);
        title.rectTransform.anchorMax = new Vector2(1f, 1f);
        title.rectTransform.pivot = new Vector2(0.5f, 1f);
        title.rectTransform.anchoredPosition = new Vector2(0f, -24f);
        title.rectTransform.sizeDelta = new Vector2(-60f, 44f);
        title.alignment = TextAlignmentOptions.MidlineLeft;

        var closeBtn = BuatHudPill(card, "BtnCloseLog", "Tutup", 120f, out _, out _);
        var cbr = closeBtn.GetComponent<RectTransform>();
        cbr.anchorMin = new Vector2(1f, 1f); cbr.anchorMax = new Vector2(1f, 1f);
        cbr.pivot = new Vector2(1f, 1f);
        cbr.anchoredPosition = new Vector2(-24f, -22f);
        closeBtn.onClick.AddListener(() => logOverlay.SetActive(false));

        var scrollRt = BuatRect("Scroll", card, Vector2.zero, Vector2.one);
        scrollRt.offsetMin = new Vector2(30f, 28f);
        scrollRt.offsetMax = new Vector2(-30f, -84f);
        scrollRt.gameObject.AddComponent<RectMask2D>();
        logScroll = scrollRt.gameObject.AddComponent<ScrollRect>();
        logScroll.horizontal = false;
        logScroll.vertical = true;
        logScroll.scrollSensitivity = 36f;

        var contentRt = BuatRect("Content", scrollRt, new Vector2(0f, 1f), new Vector2(1f, 1f));
        contentRt.pivot = new Vector2(0.5f, 1f);
        var csf = contentRt.gameObject.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        logTextContent = BuatTeks("LogText", contentRt, "", 24, Color.white, FontStyles.Normal);
        logTextContent.rectTransform.anchorMin = Vector2.zero;
        logTextContent.rectTransform.anchorMax = Vector2.one;
        logTextContent.rectTransform.offsetMin = new Vector2(8f, 8f);
        logTextContent.rectTransform.offsetMax = new Vector2(-8f, -8f);
        logTextContent.alignment = TextAlignmentOptions.TopLeft;
        logTextContent.textWrappingMode = TextWrappingModes.Normal;
        logTextContent.lineSpacing = 12f;
        logTextContent.richText = true;

        logScroll.content = contentRt;
        logOverlay.SetActive(false);
    }

    // =========================================================================
    // MULAI & BANGUN HALAMAN KOMIK
    // =========================================================================
    void MulaiPutar(DataKomik data, bool putarUlang, Action selesai)
    {
        if (typingCo != null) { StopCoroutine(typingCo); typingCo = null; }
        BersihkanHalaman();

        dataAktif = data;
        modePutarUlang = putarUlang;
        onSelesai = selesai;
        stepIndex = -1;
        currentPage = 0;
        isTyping = false;
        closing = false;
        autoCountdown = -1f;
        logHistory.Clear();
        logOverlay.SetActive(false);

        if (!Berjalan)
        {
            savedTimeScale = Time.timeScale;
            changedTimeScale = savedTimeScale != 0f;
            Time.timeScale = 0f;
            Berjalan = true;
        }

        txtTagHari.text = string.IsNullOrEmpty(data.tagHari) ? $"HARI {data.hari:00}" : data.tagHari;
        txtJudul.text = data.judul;
        PerbaruiStatusAutoUI();

        if (data.bgmKhusus != null && AudioManager.Instance != null)
            AudioManager.Instance.PastikanBgmBerjalan(data.bgmKhusus);

        rootCanvas.gameObject.SetActive(true);
        rootCg.alpha = 0f;

        BangunHalamanDOM(data);
        BangunProgressDots(data.langkah.Count);
        PerbaruiIndikatorHalaman(0);

        trackCurrentX = 0f;
        trackTargetX = 0f;
        comicTrack.anchoredPosition = Vector2.zero;

        StartCoroutine(FadeMasukLaluMulai());
    }

    IEnumerator FadeMasukLaluMulai()
    {
        for (float t = 0f; t < 0.25f; t += Time.unscaledDeltaTime)
        {
            rootCg.alpha = Mathf.Clamp01(t / 0.25f);
            yield return null;
        }
        rootCg.alpha = 1f;
        LanjutLangkah(false);
    }

    void BangunHalamanDOM(DataKomik data)
    {
        float pageW = ((RectTransform)comicTrack.parent).rect.width;
        if (pageW < 100f) pageW = 1920f;

        for (int pIdx = 0; pIdx < data.halaman.Count; pIdx++)
        {
            var hData = data.halaman[pIdx];
            var pageGo = new GameObject($"Page_{pIdx}", typeof(RectTransform), typeof(CanvasGroup));
            pageGo.transform.SetParent(comicTrack, false);
            var pr = pageGo.GetComponent<RectTransform>();
            pr.anchorMin = Vector2.zero;
            pr.anchorMax = Vector2.one;
            pr.offsetMin = new Vector2(pIdx * pageW, 0f);
            pr.offsetMax = new Vector2(pIdx * pageW, 0f);

            var pageRt = new PageRuntime
            {
                root = pr,
                cg = pageGo.GetComponent<CanvasGroup>(),
                layout = hData.layout
            };
            pageRt.cg.alpha = pIdx == 0 ? 1f : 0.18f;

            // Area aman komik di dalam 16:9 (menghindari HUD atas/bawah & rel halftone samping)
            var gridRt = BuatRect("PageGrid", pr, new Vector2(0.072f, 0.072f), new Vector2(0.928f, 0.905f));

            for (int sIdx = 0; sIdx < hData.panel.Count; sIdx++)
            {
                var pData = hData.panel[sIdx];
                var slot = BangunPanelSlot(gridRt, hData.layout, sIdx, pData);
                pageRt.slots.Add(slot);
            }

            pages.Add(pageRt);
        }
    }

    PanelSlotRuntime BangunPanelSlot(RectTransform gridRt, LayoutHalamanKomik layout, int slotIndex, PanelKomikData pData)
    {
        var init = KomikLayoutPresets.GetTarget(layout, 1, slotIndex);

        var slotRt = BuatRect($"Slot_{slotIndex}", gridRt, init.anchorMin, init.anchorMax);
        var cg = slotRt.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.blocksRaycasts = false;

        var frameRt = BuatRect("Frame", slotRt, Vector2.zero, Vector2.one);

        // Mask poligon miring dinamis
        var maskGo = new GameObject("PolyMask", typeof(RectTransform), typeof(UIQuadMask), typeof(Mask));
        maskGo.transform.SetParent(frameRt, false);
        var maskRt = maskGo.GetComponent<RectTransform>();
        maskRt.anchorMin = Vector2.zero; maskRt.anchorMax = Vector2.one;
        maskRt.offsetMin = Vector2.zero; maskRt.offsetMax = Vector2.zero;
        var quadMask = maskGo.GetComponent<UIQuadMask>();
        quadMask.color = Color.white;
        quadMask.raycastTarget = false;
        quadMask.SetCorners(init.tl, init.tr, init.br, init.bl);
        maskGo.GetComponent<Mask>().showMaskGraphic = false;

        // Gambar panel di dalam mask (EnvelopeParent = selalu cover penuh tanpa gepeng)
        var imgGo = new GameObject("ArtImage", typeof(RectTransform), typeof(Image), typeof(AspectRatioFitter));
        imgGo.transform.SetParent(maskRt, false);
        var imgRt = imgGo.GetComponent<RectTransform>();
        imgRt.anchorMin = new Vector2(0.5f, 0.5f);
        imgRt.anchorMax = new Vector2(0.5f, 0.5f);
        imgRt.pivot = pData.fokus;
        imgRt.anchoredPosition = Vector2.zero;

        var img = imgGo.GetComponent<Image>();
        img.sprite = pData.gambar;
        img.raycastTarget = false;
        img.color = Color.white;

        var arf = imgGo.GetComponent<AspectRatioFitter>();
        arf.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        if (pData.gambar != null && pData.gambar.rect.height > 0f)
            arf.aspectRatio = pData.gambar.rect.width / pData.gambar.rect.height;
        else
            arf.aspectRatio = 1.5f;

        Material sepiaMat = null;
        if (shaderSepia != null)
        {
            sepiaMat = new Material(shaderSepia);
            sepiaMat.SetFloat("_Sepia", pData.mulaiSepia ? 0.86f : 0f);
            img.material = sepiaMat;
        }

        // Cap kilas balik opsional
        GameObject stampObj = null;
        if (!string.IsNullOrEmpty(pData.capKilasBalik))
        {
            var stampRt = BuatRect("FlashbackStamp", maskRt, new Vector2(0f, 1f), new Vector2(0f, 1f));
            stampRt.pivot = new Vector2(0f, 1f);
            stampRt.anchoredPosition = new Vector2(18f, -16f);
            stampRt.sizeDelta = new Vector2(360f, 34f);
            var stImg = stampRt.gameObject.AddComponent<Image>();
            stImg.sprite = spRoundedFill;
            stImg.type = Image.Type.Sliced;
            stImg.color = new Color(0.06f, 0.04f, 0.025f, 0.85f);
            stImg.raycastTarget = false;
            var stTxt = BuatTeks("Label", stampRt, pData.capKilasBalik, 16, new Color(0.94f, 0.79f, 0.53f, 1f), FontStyles.Bold);
            stTxt.rectTransform.anchorMin = Vector2.zero; stTxt.rectTransform.anchorMax = Vector2.one;
            stTxt.rectTransform.offsetMin = new Vector2(12f, 2f); stTxt.rectTransform.offsetMax = new Vector2(-12f, -2f);
            stTxt.alignment = TextAlignmentOptions.MidlineLeft;
            stampObj = stampRt.gameObject;
        }

        // Garis tepi putih komik
        var outGo = new GameObject("PolyOutline", typeof(RectTransform), typeof(UIQuadOutline));
        outGo.transform.SetParent(frameRt, false);
        var outRt = outGo.GetComponent<RectTransform>();
        outRt.anchorMin = Vector2.zero; outRt.anchorMax = Vector2.one;
        outRt.offsetMin = Vector2.zero; outRt.offsetMax = Vector2.zero;
        var outline = outGo.GetComponent<UIQuadOutline>();
        outline.color = new Color(1f, 1f, 1f, 0.56f);
        outline.thickness = 4f;
        outline.raycastTarget = false;
        outline.SetCorners(init.tl, init.tr, init.br, init.bl);

        // Layer balon dialog di luar Mask poligon agar ekor & tag nama tak terpotong,
        // namun tetap anak dari slot panel sehingga ikut bergerak saat panel menyusut!
        var bubbleLayer = BuatRect("PanelBubbles", slotRt, Vector2.zero, Vector2.one);

        return new PanelSlotRuntime
        {
            root = slotRt,
            cg = cg,
            frameRoot = frameRt,
            quadMask = quadMask,
            quadOutline = outline,
            panelImage = img,
            sepiaMat = sepiaMat,
            bubbleLayer = bubbleLayer,
            stampObj = stampObj,
            data = pData,
            curMin = init.anchorMin, curMax = init.anchorMax,
            tgtMin = init.anchorMin, tgtMax = init.anchorMax,
            curTL = init.tl, curTR = init.tr, curBR = init.br, curBL = init.bl,
            tgtTL = init.tl, tgtTR = init.tr, tgtBR = init.br, tgtBL = init.bl,
            curOffset = init.entryOffset,
            curAlpha = 0f, tgtAlpha = 0f,
            curBrightness = 1f, tgtBrightness = 1f,
            curSepia = pData.mulaiSepia ? 0.86f : 0f,
            tgtSepia = pData.mulaiSepia ? 0.86f : 0f,
            curScale = 1.07f, tgtScale = 1f
        };
    }

    void BangunProgressDots(int count)
    {
        foreach (Transform t in progressBarParent) Destroy(t.gameObject);
        progressDots.Clear();
        for (int i = 0; i < count; i++)
        {
            var rt = BuatRect($"Dot_{i}", progressBarParent, Vector2.zero, Vector2.zero);
            rt.sizeDelta = new Vector2(28f, 6f);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = spRoundedFill;
            img.type = Image.Type.Sliced;
            img.color = new Color(1f, 1f, 1f, 0.2f);
            img.raycastTarget = false;
            progressDots.Add(img);
        }
    }

    // =========================================================================
    // UPDATE LOOP (UNSCALED — HALUS SAAT TIMESCALE = 0)
    // =========================================================================
    void Update()
    {
        if (!Berjalan || dataAktif == null) return;
        if (Time.timeScale != 0f) Time.timeScale = 0f;

        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);

        // Input keyboard (Unity New Input System)
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (logOverlay.activeSelf)
            {
                if (kb.escapeKey.wasPressedThisFrame || kb.lKey.wasPressedThisFrame)
                    logOverlay.SetActive(false);
            }
            else
            {
                if (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame)
                    LanjutLangkah(true);
                else if (kb.leftArrowKey.wasPressedThisFrame)
                    MundurLangkah();
                else if (kb.aKey.wasPressedThisFrame)
                    ToggleAuto();
                else if (kb.lKey.wasPressedThisFrame)
                    BukaLog();
                else if (kb.escapeKey.wasPressedThisFrame)
                    Lewati();
            }
        }

        // Auto-play countdown
        if (autoPlay && !isTyping && !closing && !logOverlay.activeSelf && autoCountdown > 0f)
        {
            autoCountdown -= dt;
            if (autoCountdown <= 0f) LanjutLangkah(false);
        }

        // Denyut ikon Auto aktif
        if (autoPlay && autoDotImg != null)
        {
            float s = 1f + 0.16f * Mathf.Sin(Time.unscaledTime * 6f);
            autoDotImg.rectTransform.localScale = new Vector3(s, s, 1f);
        }

        // Geser horizontal halaman komik
        trackCurrentX = Mathf.SmoothDamp(trackCurrentX, trackTargetX, ref trackVelocity, 0.22f, Mathf.Infinity, dt);
        comicTrack.anchoredPosition = new Vector2(trackCurrentX, 0f);

        // Animasi morphing tiap panel (full -> 2-split -> 3-split -> 4-split!)
        float kMorph = 1f - Mathf.Exp(-9.5f * dt);
        float kFade = 1f - Mathf.Exp(-12f * dt);
        float kSepia = 1f - Mathf.Exp(-2.2f * dt);
        float kKenBurns = 1f - Mathf.Exp(-0.85f * dt);

        for (int p = 0; p < pages.Count; p++)
        {
            var page = pages[p];
            float targetPageAlpha = p == currentPage ? 1f : (p < currentPage ? 0.35f : 0.12f);
            page.cg.alpha = Mathf.Lerp(page.cg.alpha, targetPageAlpha, kFade);

            for (int s = 0; s < page.slots.Count; s++)
            {
                var slot = page.slots[s];
                slot.curMin = Vector2.Lerp(slot.curMin, slot.tgtMin, kMorph);
                slot.curMax = Vector2.Lerp(slot.curMax, slot.tgtMax, kMorph);
                slot.root.anchorMin = slot.curMin;
                slot.root.anchorMax = slot.curMax;
                slot.root.offsetMin = Vector2.zero;
                slot.root.offsetMax = Vector2.zero;

                slot.curTL = Vector2.Lerp(slot.curTL, slot.tgtTL, kMorph);
                slot.curTR = Vector2.Lerp(slot.curTR, slot.tgtTR, kMorph);
                slot.curBR = Vector2.Lerp(slot.curBR, slot.tgtBR, kMorph);
                slot.curBL = Vector2.Lerp(slot.curBL, slot.tgtBL, kMorph);
                slot.quadMask.SetCorners(slot.curTL, slot.curTR, slot.curBR, slot.curBL);
                slot.quadOutline.SetCorners(slot.curTL, slot.curTR, slot.curBR, slot.curBL);

                slot.curOffset = Vector2.Lerp(slot.curOffset, Vector2.zero, kMorph);
                Vector2 shakeOff = Vector2.zero;
                if (slot.shakeTimer > 0f)
                {
                    slot.shakeTimer = Mathf.Max(0f, slot.shakeTimer - dt);
                    float mag = (slot.shakeTimer / 0.42f) * 10f;
                    shakeOff = new Vector2(Mathf.Sin(Time.unscaledTime * 70f) * mag, Mathf.Cos(Time.unscaledTime * 55f) * mag * 0.6f);
                }
                slot.frameRoot.anchoredPosition = slot.curOffset + shakeOff;

                slot.curAlpha = Mathf.Lerp(slot.curAlpha, slot.tgtAlpha, kFade);
                slot.cg.alpha = slot.curAlpha;

                slot.curBrightness = Mathf.Lerp(slot.curBrightness, slot.tgtBrightness, kFade);
                slot.panelImage.color = new Color(slot.curBrightness, slot.curBrightness, slot.curBrightness, 1f);
                slot.quadOutline.color = new Color(1f, 1f, 1f, slot.active ? 0.62f : 0.22f);

                if (slot.visible)
                {
                    slot.revealElapsed += dt;
                    slot.curScale = Mathf.Lerp(slot.curScale, slot.tgtScale, slot.data.efek == EfekPanelKomik.ZoomPunch ? kMorph : kKenBurns);
                    slot.panelImage.rectTransform.localScale = new Vector3(slot.curScale, slot.curScale, 1f);
                }

                if (slot.sepiaMat != null)
                {
                    slot.curSepia = Mathf.Lerp(slot.curSepia, slot.tgtSepia, kSepia);
                    slot.sepiaMat.SetFloat("_Sepia", slot.curSepia);
                }
            }
        }
    }

    // =========================================================================
    // NAVIGASI LANGKAH KOMIK
    // =========================================================================
    void OnStageClicked()
    {
        if (logOverlay.activeSelf || closing) return;
        LanjutLangkah(true);
    }

    void LanjutLangkah(bool dariUser)
    {
        if (closing || dataAktif == null) return;

        if (isTyping)
        {
            SelesaikanKetikLangsung();
            return;
        }

        autoCountdown = -1f;
        int next = stepIndex + 1;
        if (next >= dataAktif.langkah.Count)
        {
            StartCoroutine(Akhiri());
            return;
        }

        stepIndex = next;
        TerapkanLangkah(stepIndex, dariUser || autoPlay, false);
    }

    void MundurLangkah()
    {
        if (closing || stepIndex <= 0) return;
        if (typingCo != null) { StopCoroutine(typingCo); typingCo = null; }
        isTyping = false;
        autoCountdown = -1f;

        int target = stepIndex - 1;
        BersihkanHalaman();
        BangunHalamanDOM(dataAktif);
        logHistory.Clear();
        stepIndex = -1;
        for (int i = 0; i <= target; i++)
        {
            stepIndex = i;
            TerapkanLangkah(i, false, true);
        }
        // Langsung snap posisi halaman
        trackCurrentX = trackTargetX;
        comicTrack.anchoredPosition = new Vector2(trackCurrentX, 0f);
    }

    void TerapkanLangkah(int idx, bool bunyi, bool instan)
    {
        var step = dataAktif.langkah[idx];
        if (step.halaman < 0 || step.halaman >= pages.Count) return;

        if (currentPage != step.halaman)
        {
            if (bunyi) PlaySfx(clipPageTurn, 0.7f);
            currentPage = step.halaman;
            float pageW = ((RectTransform)comicTrack.parent).rect.width;
            if (pageW < 100f) pageW = 1920f;
            trackTargetX = -currentPage * pageW;
            PerbaruiIndikatorHalaman(currentPage);
        }

        var page = pages[step.halaman];
        int activeIdx = step.bukaPanel >= 0 ? step.bukaPanel : step.panelAktif;

        if (step.bukaPanel >= 0 && step.bukaPanel < page.slots.Count)
        {
            var slot = page.slots[step.bukaPanel];
            if (!slot.visible)
            {
                slot.visible = true;
                slot.tgtAlpha = 1f;
                if (instan) slot.curAlpha = 1f;
                if (slot.data.efek == EfekPanelKomik.ZoomPunch)
                {
                    slot.curScale = 1.18f;
                    slot.tgtScale = 1.02f;
                }
                else
                {
                    slot.curScale = 1.07f;
                    slot.tgtScale = 1f;
                }
                if (slot.data.efek == EfekPanelKomik.Shake && !instan)
                    slot.shakeTimer = 0.42f;

                if (bunyi) PlaySfx(step.sfxImpact ? clipImpact : clipSwoosh, 0.75f);
                MunculkanEfekTulisan(slot, bunyi, instan);
            }
        }

        // Hitung jumlah panel yang sudah muncul di halaman ini -> trigger ZZZ dynamic split!
        int visibleCount = 0;
        for (int i = 0; i < page.slots.Count; i++)
            if (page.slots[i].visible) visibleCount++;

        for (int i = 0; i < page.slots.Count; i++)
        {
            var slot = page.slots[i];
            var target = KomikLayoutPresets.GetTarget(page.layout, Mathf.Max(1, visibleCount), i);
            slot.tgtMin = target.anchorMin;
            slot.tgtMax = target.anchorMax;
            slot.tgtTL = target.tl;
            slot.tgtTR = target.tr;
            slot.tgtBR = target.br;
            slot.tgtBL = target.bl;

            if (instan)
            {
                slot.curMin = target.anchorMin; slot.curMax = target.anchorMax;
                slot.curTL = target.tl; slot.curTR = target.tr; slot.curBR = target.br; slot.curBL = target.bl;
                slot.curOffset = Vector2.zero;
            }

            slot.active = (i == activeIdx);
            slot.tgtBrightness = slot.active ? 1f : 0.64f;
            if (slot.active) slot.root.SetAsLastSibling();

            if (step.pulihkanWarnaPanel == i)
            {
                slot.colorRestored = true;
                slot.tgtSepia = 0f;
                if (slot.stampObj != null) slot.stampObj.SetActive(false);
            }
        }

        if (step.bersihkanBalonPanel && activeIdx >= 0 && activeIdx < page.slots.Count)
        {
            foreach (Transform t in page.slots[activeIdx].bubbleLayer) Destroy(t.gameObject);
        }

        if (step.adaBalon && step.balon != null && !string.IsNullOrEmpty(step.balon.teks)
            && activeIdx >= 0 && activeIdx < page.slots.Count)
        {
            BuatBalonZZZ(page.slots[activeIdx], step.balon, idx, bunyi, instan);
        }
        else if (!instan)
        {
            JadwalkanAuto();
        }

        PerbaruiProgressDots();
    }

    // =========================================================================
    // BALON DIALOG KHAS ZENLESS ZONE ZERO
    // =========================================================================
    void BuatBalonZZZ(PanelSlotRuntime slot, BalonKomikData b, int stepIdx, bool bunyi, bool instan)
    {
        // Redupkan sedikit balon lama di halaman ini
        foreach (var pg in pages)
            foreach (var sl in pg.slots)
                foreach (Transform old in sl.bubbleLayer)
                {
                    var ocg = old.GetComponent<CanvasGroup>();
                    if (ocg != null) ocg.alpha = 0.86f;
                }

        var bubbleGo = new GameObject($"Bubble_{stepIdx}", typeof(RectTransform), typeof(CanvasGroup));
        bubbleGo.transform.SetParent(slot.bubbleLayer, false);
        var br = bubbleGo.GetComponent<RectTransform>();
        br.anchorMin = b.anchor;
        br.anchorMax = b.anchor;
        br.pivot = b.pivot;
        br.anchoredPosition = Vector2.zero;

        bool isNarasi = b.tipe == TipeBalonKomik.Narasi;
        bool isPemain = b.tipe == TipeBalonKomik.Pemain;
        Color colBorder = isPemain ? ColGold : (isNarasi ? new Color(0.96f, 0.72f, 0.26f, 0.65f) : Color.white);
        Color colFill = isNarasi ? ColNarasiBg : ColBubbleBg;

        // Ukur teks supaya ukuran balon pas rapi (persis seperti max-width CSS!)
        float maxW = Mathf.Clamp(b.lebarMaks > 100f ? b.lebarMaks : 460f, 220f, 640f);
        float padX = isNarasi ? 26f : 22f;
        float padY = 16f;

        var fillImg = bubbleGo.AddComponent<Image>();
        fillImg.sprite = spRoundedFill;
        fillImg.type = Image.Type.Sliced;
        fillImg.color = colFill;
        fillImg.raycastTarget = false;

        // Ekor segitiga ZZZ (hanya untuk Dialog & Pemain)
        if (!isNarasi && b.ekor != ArahEkorBalon.None)
        {
            var tailGo = new GameObject("Tail", typeof(RectTransform), typeof(UIBubbleTail));
            tailGo.transform.SetParent(br, false);
            var tr = tailGo.GetComponent<RectTransform>();
            var tail = tailGo.GetComponent<UIBubbleTail>();
            tail.arah = b.ekor;
            tail.color = colBorder;
            tail.warnaIsi = colFill;
            tail.raycastTarget = false;

            switch (b.ekor)
            {
                case ArahEkorBalon.BottomLeft:
                    tr.anchorMin = new Vector2(0f, 0f); tr.anchorMax = new Vector2(0f, 0f);
                    tr.pivot = new Vector2(0f, 1f);
                    tr.anchoredPosition = new Vector2(28f, 3f);
                    tr.sizeDelta = new Vector2(24f, 20f);
                    break;
                case ArahEkorBalon.BottomRight:
                    tr.anchorMin = new Vector2(1f, 0f); tr.anchorMax = new Vector2(1f, 0f);
                    tr.pivot = new Vector2(1f, 1f);
                    tr.anchoredPosition = new Vector2(-28f, 3f);
                    tr.sizeDelta = new Vector2(24f, 20f);
                    break;
                case ArahEkorBalon.Left:
                    tr.anchorMin = new Vector2(0f, 1f); tr.anchorMax = new Vector2(0f, 1f);
                    tr.pivot = new Vector2(1f, 1f);
                    tr.anchoredPosition = new Vector2(3f, -20f);
                    tr.sizeDelta = new Vector2(20f, 22f);
                    break;
                case ArahEkorBalon.Right:
                    tr.anchorMin = new Vector2(1f, 1f); tr.anchorMax = new Vector2(1f, 1f);
                    tr.pivot = new Vector2(0f, 1f);
                    tr.anchoredPosition = new Vector2(-3f, -20f);
                    tr.sizeDelta = new Vector2(20f, 22f);
                    break;
            }
        }

        // Border putih / emas tebal
        var borderRt = BuatRect("Border", br, Vector2.zero, Vector2.one);
        var bImg = borderRt.gameObject.AddComponent<Image>();
        bImg.sprite = spRoundedBorder;
        bImg.type = Image.Type.Sliced;
        bImg.color = colBorder;
        bImg.raycastTarget = false;

        // Garis aksen kiri emas untuk narasi
        if (isNarasi)
        {
            var bar = BuatRect("GoldBar", br, new Vector2(0f, 0f), new Vector2(0f, 1f));
            bar.pivot = new Vector2(0f, 0.5f);
            bar.sizeDelta = new Vector2(7f, -4f);
            bar.anchoredPosition = new Vector2(0f, 0f);
            var barImg = bar.gameObject.AddComponent<Image>();
            barImg.color = ColGold;
            barImg.raycastTarget = false;
        }

        // Teks TMP
        var txt = BuatTeks("Text", br, b.teks, 23, isNarasi ? ColNarasiText : Color.white,
            isNarasi ? FontStyles.Italic : FontStyles.Bold);
        txt.textWrappingMode = TextWrappingModes.Normal;
        txt.alignment = TextAlignmentOptions.TopLeft;
        txt.lineSpacing = 4f;

        Vector2 pref = txt.GetPreferredValues(b.teks, maxW - padX * 2f, 600f);
        float boxW = Mathf.Clamp(pref.x + padX * 2f + 12f, 220f, maxW);
        float boxH = Mathf.Max(60f, pref.y + padY * 2f + 6f);
        br.sizeDelta = new Vector2(boxW, boxH);

        txt.rectTransform.anchorMin = Vector2.zero;
        txt.rectTransform.anchorMax = Vector2.one;
        txt.rectTransform.offsetMin = new Vector2(padX, padY);
        txt.rectTransform.offsetMax = new Vector2(-padX, -padY);

        // Tag nama pembicara berwarna di atas tepi balon
        if (!isNarasi && !string.IsNullOrEmpty(b.pembicara))
        {
            var pillRt = BuatRect("SpeakerPill", br, new Vector2(0f, 1f), new Vector2(0f, 1f));
            pillRt.pivot = new Vector2(0f, 0.5f);
            pillRt.anchoredPosition = new Vector2(16f, 2f);
            var pillImg = pillRt.gameObject.AddComponent<Image>();
            pillImg.sprite = spRoundedFill;
            pillImg.type = Image.Type.Sliced;
            pillImg.color = b.warnaTag;
            pillImg.raycastTarget = false;

            var pillTxt = BuatTeks("Name", pillRt, b.pembicara.ToUpperInvariant(), 15, b.warnaTeksTag, FontStyles.Bold);
            Vector2 np = pillTxt.GetPreferredValues(b.pembicara.ToUpperInvariant());
            pillRt.sizeDelta = new Vector2(Mathf.Max(92f, np.x + 26f), 28f);
            pillTxt.rectTransform.anchorMin = Vector2.zero;
            pillTxt.rectTransform.anchorMax = Vector2.one;
            pillTxt.rectTransform.offsetMin = Vector2.zero;
            pillTxt.rectTransform.offsetMax = Vector2.zero;
            pillTxt.alignment = TextAlignmentOptions.Center;
        }

        // Catat ke riwayat Log
        if (!logHistory.Exists(x => x.stepIdx == stepIdx))
        {
            logHistory.Add(new LogEntry
            {
                stepIdx = stepIdx,
                speaker = isNarasi ? "Narasi" : b.pembicara,
                text = b.teks,
                isNarration = isNarasi
            });
        }

        if (instan)
        {
            txt.text = b.teks;
            br.localScale = Vector3.one;
            return;
        }

        // Animasi pop-in + typewriter
        if (bunyi) PlaySfx(clipPop, 0.65f);
        StartCoroutine(AnimasiPopBalon(br));

        activeTypingTmp = txt;
        activeFullText = b.teks;
        isTyping = true;
        if (typingCo != null) StopCoroutine(typingCo);
        typingCo = StartCoroutine(KetikTeks(txt, b.teks, bunyi));
    }

    IEnumerator AnimasiPopBalon(RectTransform rt)
    {
        float dur = 0.26f;
        for (float t = 0f; t < dur; t += Time.unscaledDeltaTime)
        {
            if (rt == null) yield break;
            float p = t / dur;
            float overshoot = 1f + 1.4f * Mathf.Pow(p - 1f, 3f) + 0.8f * Mathf.Pow(p - 1f, 2f);
            float s = Mathf.LerpUnclamped(0.82f, 1f, overshoot);
            rt.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        if (rt != null) rt.localScale = Vector3.one;
    }

    IEnumerator KetikTeks(TMP_Text tmp, string full, bool bunyi)
    {
        tmp.text = "";
        for (int i = 1; i <= full.Length; i++)
        {
            if (tmp == null) yield break;
            tmp.text = full.Substring(0, i);
            if (bunyi && i % 2 == 0 && full[i - 1] != ' ')
                PlaySfx(clipTick, 0.45f);
            float wait = 0.022f;
            for (float t = 0f; t < wait; t += Time.unscaledDeltaTime) yield return null;
        }
        isTyping = false;
        typingCo = null;
        JadwalkanAuto();
    }

    void SelesaikanKetikLangsung()
    {
        if (!isTyping) return;
        if (typingCo != null) { StopCoroutine(typingCo); typingCo = null; }
        isTyping = false;
        if (activeTypingTmp != null) activeTypingTmp.text = activeFullText;
        JadwalkanAuto();
    }

    void JadwalkanAuto()
    {
        if (!autoPlay || closing) return;
        autoCountdown = Mathf.Clamp(activeFullText.Length * 0.036f, 1.5f, 3.4f);
    }

    // =========================================================================
    // KONTROL HUD (AUTO / LOG / SKIP / AKHIRI)
    // =========================================================================
    void ToggleAuto()
    {
        autoPlay = !autoPlay;
        PerbaruiStatusAutoUI();
        if (autoPlay && !isTyping) JadwalkanAuto();
        else if (!autoPlay) autoCountdown = -1f;
    }

    void PerbaruiStatusAutoUI()
    {
        if (btnAutoBg != null)
            btnAutoBg.color = autoPlay ? new Color(0.055f, 0.133f, 0.18f, 0.96f) : ColHudBg;
        if (autoDotImg != null)
        {
            autoDotImg.color = autoPlay ? ColCyan : ColMuted;
            if (!autoPlay) autoDotImg.rectTransform.localScale = Vector3.one;
        }
    }

    void BukaLog()
    {
        var sb = new System.Text.StringBuilder();
        if (logHistory.Count == 0)
        {
            sb.Append("<color=#A6AAB8>Belum ada dialog yang diputar.</color>");
        }
        else
        {
            foreach (var entry in logHistory)
            {
                sb.Append($"<color=#F5B942><b>{entry.speaker.ToUpperInvariant()}</b></color>\n");
                sb.Append(entry.isNarration ? $"<i>{entry.text}</i>\n\n" : $"{entry.text}\n\n");
            }
        }
        logTextContent.text = sb.ToString();
        logOverlay.SetActive(true);
        Canvas.ForceUpdateCanvases();
        if (logScroll != null) logScroll.verticalNormalizedPosition = 0f;
    }

    void Lewati()
    {
        if (closing) return;
        StartCoroutine(Akhiri());
    }

    IEnumerator Akhiri()
    {
        if (closing) yield break;
        closing = true;
        autoCountdown = -1f;
        if (typingCo != null) { StopCoroutine(typingCo); typingCo = null; }
        isTyping = false;

        for (float t = 0f; t < 0.30f; t += Time.unscaledDeltaTime)
        {
            rootCg.alpha = 1f - Mathf.Clamp01(t / 0.30f);
            yield return null;
        }
        rootCg.alpha = 0f;
        rootCanvas.gameObject.SetActive(false);

        if (!modePutarUlang && dataAktif != null && !string.IsNullOrEmpty(dataAktif.id))
            DataPemain.BukaCerita(dataAktif.id);

        if (dataAktif != null && dataAktif.bgmKhusus != null && AudioManager.Instance != null)
            AudioManager.Instance.PastikanBgmBerjalan(AudioManager.Instance.BgmSesuaiMode);

        BersihkanHalaman();
        Berjalan = false;
        if (changedTimeScale)
        {
            Time.timeScale = savedTimeScale;
            changedTimeScale = false;
        }

        var cb = onSelesai;
        onSelesai = null;
        dataAktif = null;
        cb?.Invoke();
    }

    void PerbaruiIndikatorHalaman(int halIdx)
    {
        int total = dataAktif != null ? dataAktif.halaman.Count : 1;
        txtHalaman.text = $"HAL {halIdx + 1} / {total}";
    }

    void PerbaruiProgressDots()
    {
        for (int i = 0; i < progressDots.Count; i++)
        {
            bool current = (i == stepIndex);
            bool done = (i < stepIndex);
            progressDots[i].rectTransform.sizeDelta = new Vector2(current ? 46f : 26f, 6f);
            progressDots[i].color = current ? ColGold : (done ? new Color(0.96f, 0.72f, 0.26f, 0.55f) : new Color(1f, 1f, 1f, 0.2f));
        }
    }

    void BersihkanHalaman()
    {
        BersihkanMaterial();
        pages.Clear();
        if (comicTrack != null)
            foreach (Transform t in comicTrack) Destroy(t.gameObject);
    }

    void BersihkanMaterial()
    {
        foreach (var pg in pages)
            foreach (var sl in pg.slots)
                if (sl.sepiaMat != null) Destroy(sl.sepiaMat);
    }

    // =========================================================================
    // HELPERS UI & PROCEDURAL TEXTURES / CLIPS
    // =========================================================================
    RectTransform BuatRect(string nama, Transform parent, Vector2 min, Vector2 max)
    {
        var go = new GameObject(nama, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = min; rt.anchorMax = max;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        return rt;
    }

    TMP_Text BuatTeks(string nama, Transform parent, string isi, float size, Color warna, FontStyles style)
    {
        var go = new GameObject(nama, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        if (fontAktif != null) tmp.font = fontAktif;
        tmp.text = isi;
        tmp.fontSize = size;
        tmp.color = warna;
        tmp.fontStyle = style;
        tmp.raycastTarget = false;
        return tmp;
    }

    Button BuatHudPill(Transform parent, string nama, string label, float width, out Image bgImg, out TMP_Text txtOut)
    {
        var rt = BuatRect(nama, parent, Vector2.zero, Vector2.zero);
        rt.sizeDelta = new Vector2(width, 46f);
        bgImg = rt.gameObject.AddComponent<Image>();
        bgImg.sprite = spRoundedFill;
        bgImg.type = Image.Type.Sliced;
        bgImg.color = ColHudBg;

        var border = BuatRect("Border", rt, Vector2.zero, Vector2.one);
        var bImg = border.gameObject.AddComponent<Image>();
        bImg.sprite = spRoundedBorder;
        bImg.type = Image.Type.Sliced;
        bImg.color = new Color(1f, 1f, 1f, 0.28f);
        bImg.raycastTarget = false;

        txtOut = BuatTeks("Label", rt, label, 20, Color.white, FontStyles.Bold);
        txtOut.rectTransform.anchorMin = Vector2.zero; txtOut.rectTransform.anchorMax = Vector2.one;
        txtOut.alignment = TextAlignmentOptions.Center;

        var btn = rt.gameObject.AddComponent<Button>();
        var cols = btn.colors;
        cols.highlightedColor = new Color(1.2f, 1.2f, 1.25f, 1f);
        cols.pressedColor = new Color(0.85f, 0.85f, 0.9f, 1f);
        btn.colors = cols;
        return btn;
    }

    static Sprite BuatSpriteRounded(int size, int radius, bool filled, int borderPx)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color32[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = SdfRoundedBox(x - size * 0.5f + 0.5f, y - size * 0.5f + 0.5f, size * 0.5f - 1f, size * 0.5f - 1f, radius);
                float a;
                if (filled)
                {
                    a = Mathf.Clamp01(0.5f - d);
                }
                else
                {
                    float outer = Mathf.Clamp01(0.5f - d);
                    float inner = Mathf.Clamp01(0.5f - (d + borderPx));
                    a = Mathf.Clamp01(outer - inner);
                }
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply();
        int pad = radius + 2;
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(pad, pad, pad, pad));
    }

    static float SdfRoundedBox(float px, float py, float bx, float by, float r)
    {
        float qx = Mathf.Abs(px) - bx + r;
        float qy = Mathf.Abs(py) - by + r;
        return Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f)) + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
    }

    static Sprite BuatSpriteHalftone(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Repeat;
        var pixels = new Color32[size * size];
        float c = size * 0.5f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(c, c));
                byte a = (byte)(Mathf.Clamp01(2.2f - dist) * 255f);
                pixels[y * size + x] = new Color32(255, 255, 255, a);
            }
        tex.SetPixels32(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    // --- Procedural Audio Clips (Zero external dependencies!) ---
    static AudioClip BuatClipTick()
    {
        int sr = 22050; int len = (int)(sr * 0.028f);
        var d = new float[len];
        for (int i = 0; i < len; i++)
        {
            float t = (float)i / sr;
            float env = 1f - (float)i / len;
            d[i] = Mathf.Sin(2f * Mathf.PI * 690f * t) * env * 0.18f;
        }
        var c = AudioClip.Create("KomikTick", len, 1, sr, false);
        c.SetData(d, 0);
        return c;
    }

    static AudioClip BuatClipPop()
    {
        int sr = 22050; int len = (int)(sr * 0.085f);
        var d = new float[len];
        float phase = 0f;
        for (int i = 0; i < len; i++)
        {
            float p = (float)i / len;
            float freq = Mathf.Lerp(280f, 580f, p);
            phase += 2f * Mathf.PI * freq / sr;
            d[i] = Mathf.Sin(phase) * (1f - p) * 0.35f;
        }
        var c = AudioClip.Create("KomikPop", len, 1, sr, false);
        c.SetData(d, 0);
        return c;
    }

    static AudioClip BuatClipSwoosh()
    {
        int sr = 22050; int len = (int)(sr * 0.17f);
        var d = new float[len];
        var rng = new System.Random(101);
        float phase = 0f;
        for (int i = 0; i < len; i++)
        {
            float p = (float)i / len;
            float freq = Mathf.Lerp(150f, 48f, p);
            phase += 2f * Mathf.PI * freq / sr;
            float thud = Mathf.Sin(phase) * (1f - p) * 0.45f;
            float noise = ((float)rng.NextDouble() * 2f - 1f) * Mathf.Sin(p * Mathf.PI) * 0.16f;
            d[i] = thud + noise;
        }
        var c = AudioClip.Create("KomikSwoosh", len, 1, sr, false);
        c.SetData(d, 0);
        return c;
    }

    static AudioClip BuatClipImpact()
    {
        int sr = 22050; int len = (int)(sr * 0.25f);
        var d = new float[len];
        var rng = new System.Random(202);
        float phase = 0f;
        for (int i = 0; i < len; i++)
        {
            float p = (float)i / len;
            float freq = Mathf.Lerp(115f, 34f, p);
            phase += 2f * Mathf.PI * freq / sr;
            float boom = Mathf.Sign(Mathf.Sin(phase)) * 0.35f * Mathf.Pow(1f - p, 1.5f);
            float noise = ((float)rng.NextDouble() * 2f - 1f) * (1f - p) * 0.18f;
            d[i] = Mathf.Clamp(boom + noise, -0.8f, 0.8f);
        }
        var c = AudioClip.Create("KomikImpact", len, 1, sr, false);
        c.SetData(d, 0);
        return c;
    }

    static AudioClip BuatClipPageTurn()
    {
        int sr = 22050; int len = (int)(sr * 0.26f);
        var d = new float[len];
        var rng = new System.Random(303);
        float lp = 0f;
        for (int i = 0; i < len; i++)
        {
            float p = (float)i / len;
            float raw = (float)rng.NextDouble() * 2f - 1f;
            lp = Mathf.Lerp(lp, raw, 0.18f);
            d[i] = lp * Mathf.Sin(p * Mathf.PI) * 0.38f;
        }
        var c = AudioClip.Create("KomikPageTurn", len, 1, sr, false);
        c.SetData(d, 0);
        return c;
    }
}
