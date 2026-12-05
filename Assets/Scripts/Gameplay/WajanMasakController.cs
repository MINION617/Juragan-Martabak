using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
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

    [Header("Jenis Wajan")]
    [SerializeField] private TipeAdonan tipeWajan = TipeAdonan.AdonanCairManis;
    [Tooltip("Ukuran martabak di wajan sebagai bagian dari ukuran wajan (x lebar, y tinggi), jadi ikut membesar/mengecil bersama wajan.")]
    [SerializeField] private Vector2 rasioMartabakDiWajan = new Vector2(0.77f, 0.70f);
    [SerializeField] private Vector2 offsetPosisiMartabak = new Vector2(0f, -6f);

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

    [Header("Visual Asap Panas")]
    [SerializeField] private AsapPanciUI asapPanci;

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

    public TipeAdonan TipeWajan => tipeWajan;
    public RectTransform RectWajan => rectTransform;
    public Vector2 UkuranMartabakDiWajan => Vector2.Scale(((RectTransform)transform).rect.size, rasioMartabakDiWajan);
    public Vector2 OffsetPosisiMartabak => offsetPosisiMartabak;
    public MartabakSurface MartabakAktif => martabakAktif;
    public bool SedangKosong => martabakAktif == null;
    public float TimerMasak => waktu;

    private int Hari => hariUji > 0 ? hariUji : new[] { 1, 4, 8 }[Mathf.Clamp(DataPemain.Tahap, 1, 3) - 1];
    private int Tingkat => (spriteBingkai != null && spriteBingkai.Length > 0)
        ? Mathf.Clamp(DataPemain.LevelAlat(IdAlat), 0, spriteBingkai.Length - 1)
        : 0;

    private static bool Selesai(MartabakSurface m) =>
        m != null && (m.Tahap == TahapKematangan.Matang || m.Tahap == TahapKematangan.Gosong);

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
        PastikanStrukturBarMinigame();
        if (barKematangan != null) barKematangan.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (bingkaiBar != null && spriteBingkai != null && spriteBingkai.Length > 0)
        {
            Sprite sb = spriteBingkai[Tingkat];
            if (sb != null) bingkaiBar.sprite = sb;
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
        Sprite spAwal = spriteBaruDituang != null ? spriteBaruDituang : spriteSetengahMatang;
        martabakAktif.SetTahapKematangan(TahapKematangan.Mentah, spAwal);
        martabakAktif.SetBisaDiinteraksi(false);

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
        if (animasiTahap != null)
        {
            StopCoroutine(animasiTahap);
            animasiTahap = null;
        }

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
        if (zonaMerahKiri == null)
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

        // Fallback otomatis bila BarMatang masih memakai struktur lama di prefab/scene lain
        if (zonaHijau != null && penunjukBar != null && wadahTitik != null) return;

        var imgBarLama = barKematangan.GetComponent<Image>();
        if (imgBarLama != null) imgBarLama.enabled = false;
        for (int i = barKematangan.childCount - 1; i >= 0; i--)
        {
            Destroy(barKematangan.GetChild(i).gameObject);
        }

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
