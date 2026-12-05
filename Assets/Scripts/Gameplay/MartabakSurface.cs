using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Objek martabak interaktif pada layout dapur ringkas (1 Kompor Martabak Manis + 1 Meja Kerja Utama):
/// - Mendukung mekanik klik-ambil mengikuti kursor lalu klik-taruh ke tujuan (identik PeganganDapur di DapurTelur)
///   sekaligus tetap mendukung drag-and-drop.
/// - Di Wajan: hanya dapat diangkat ke AreaKerjaMartabak jika sudah Matang atau Gosong (namun tahap apa pun bisa dibuang ke Tong Sampah).
/// - Di AreaKerjaMartabak: dapat ditaburi/diolesi 7 topping secara melimpah (clamped aman di dalam crust),
///   dipotong beruntun menggunakan Pisau, lalu dipindahkan ke Kotak Pembungkus atau dibuang ke Tong Sampah.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(Image))]
public class MartabakSurface : MonoBehaviour, IPointerDownHandler, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerUpHandler
{
    public static MartabakSurface MartabakDiMejaKerja { get; private set; }
    public static MartabakSurface MartabakDipegang { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic()
    {
        MartabakDiMejaKerja = null;
        MartabakDipegang = null;
    }

    [Header("Status Martabak")]
    [SerializeField] private TipeAdonan tipeAdonan = TipeAdonan.AdonanCairManis;
    [SerializeField] private TahapKematangan tahap = TahapKematangan.Mentah;
    [SerializeField] private LokasiMartabak lokasi = LokasiMartabak.Wajan;
    [SerializeField, Range(0f, 1f)] private float progresTuang = 1f;
    [SerializeField] private bool siapDiberiTopping = false;

    [Header("Batas Aman Dalam Crust Martabak (Anti-Keluar Tepi)")]
    // Topping boleh sedikit masuk ke bawah kerak (lapisan Kerak menutupinya), jadi batasnya mengikuti bibir kerak.
    [SerializeField, Range(0.25f, 0.46f)] private float rasioRadiusDalamX = 0.43f;
    [SerializeField, Range(0.22f, 0.44f)] private float rasioRadiusDalamY = 0.36f;
    [SerializeField, Range(-0.08f, 0.10f)] private float offsetPusatDalamY = 0.015f;
    [SerializeField, Min(2f)] private float marginAmanCrust = 3f;

    [Header("Topping Menyatu Dengan Martabak")]
    [Tooltip("Topping dipipihkan vertikal agar rebah mengikuti sudut pandang 2,5D martabak.")]
    [SerializeField, Range(0.5f, 1f)] private float pipihTopping = 0.8f;
    [SerializeField] private Vector2 arahBayangan = new Vector2(2f, -3f);
    [SerializeField, Range(0f, 1f)] private float alphaBayangan = 0.3f;
    [Tooltip("Olesan sedikit tembus supaya tekstur martabak masih terlihat (selai meresap).")]
    [SerializeField, Range(0.5f, 1f)] private float alphaOles = 0.82f;
    [SerializeField, Range(0f, 1f)] private float peluangKilapOles = 0.18f;

    [Header("Kepadatan & Jumlah Topping Melimpah")]
    [Tooltip("Jarak antar titik topping sejenis yang dihitung. Mencegah topping menumpuk jadi gundukan; jumlah titik dipakai Pesanan untuk takaran Sedikit/Sedang/Banyak.")]
    [SerializeField, Min(0f)] private float jarakMinimumAntarTopping = 26f;
    [SerializeField, Min(0f)] private float sebaranAcakKursor = 18f;
    [SerializeField, Min(0.02f)] private float intervalTaburSaatDitahan = 0.07f;
    [SerializeField, Min(20)] private int batasMaksTaburanPerJenis = 250;

    [Header("Data Topping & Potongan")]
    [SerializeField] private List<DataToppingMartabak> daftarTopping = new List<DataToppingMartabak>();
    [SerializeField] private int jumlahGarisPotong = 0;
    [SerializeField] private int jumlahPotongan = 1;


    private RectTransform rectTransform;
    private RectTransform wadahTaburan;
    private RectTransform wadahOles, wadahKilap;   // anak pertama ToppingLayer: olesan selalu di bawah taburan
    private Image gambarKerak;
    private RectTransform wadahPanduanPotong;
    private Image pratinjauPotong;
    private Sprite spritePanduanTerakhir;
    private RectTransform wadahGarisPotong;
    private Image gambarPermukaan;
    private CanvasGroup canvasGroup;
    private Canvas rootCanvas;
    private RectTransform rootCanvasRect;
    private Camera canvasCamera;

    private WajanMasakController wajanAsal;
    private RectTransform slotMejaAsal;

    private readonly Dictionary<JenisTopping, int> hitungTopping = new Dictionary<JenisTopping, int>();
    private readonly Dictionary<JenisTopping, List<Vector2>> titikToppingPerJenis = new Dictionary<JenisTopping, List<Vector2>>();
    private readonly List<Vector2> semuaTitikTopping = new List<Vector2>();
    private readonly Dictionary<JenisTopping, List<Vector2>> titikOlesPerJenis = new Dictionary<JenisTopping, List<Vector2>>();   // hanya visual
    private static Sprite spriteOles;   // lingkaran lembut putih, diwarnai per selai
    private readonly List<float> sudutSudahDipotong = new List<float>();

    private bool sedangMenaburTopping;
    private Vector2 posisiKursorTaburTerakhir;
    private Vector2 posisiLayarTerakhir;
    private float timerTaburTahan;

    private bool sedangDiseretMartabak;
    private bool sedangDipegangKlik;
    private int frameMulaiPegang = -1;
    private Vector2 offsetDragMartabak;
    private Transform parentSebelumDrag;
    private int siblingSebelumDrag;
    private Vector2 anchoredSebelumDrag;
    private Vector3 skalaSebelumDrag = Vector3.one;
    private Coroutine korutinFeedbackPotong;

    public TipeAdonan TipeAdonan => tipeAdonan;
    public TahapKematangan Tahap => tahap;
    public LokasiMartabak Lokasi => lokasi;
    public float ProgresTuang => progresTuang;
    public bool SiapDiberiTopping => siapDiberiTopping;
    public int JumlahPotongan => jumlahPotongan;
    public bool SudahDipotong => jumlahGarisPotong > 0;
    public bool BisaDipotong => (tahap == TahapKematangan.Matang || tahap == TahapKematangan.Gosong)
                                && lokasi == LokasiMartabak.MejaKerja
                                && jumlahGarisPotong < MaksGarisPotong;
    public IReadOnlyList<DataToppingMartabak> DaftarTopping => daftarTopping;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        gambarPermukaan = GetComponent<Image>();
        if (gambarPermukaan != null)
        {
            gambarPermukaan.raycastTarget = true;
            gambarPermukaan.preserveAspect = true;
        }

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

        PerbaruiReferensiCanvas();
        PastikanLayerInternal();
        SinkronkanDictionaryDariList();
    }

    private void OnDestroy()
    {
        if (MartabakDiMejaKerja == this) MartabakDiMejaKerja = null;
        if (MartabakDipegang == this)
        {
            MartabakDipegang = null;
            KitchenPanController.SedangMenyeretItem = false;
        }
    }

    private void Update()
    {
        if (sedangDipegangKlik)
        {
            PerbaruiModePegangKlik();
            return;
        }

        if (!sedangMenaburTopping) return;

        var manager = ToppingPrepManager.Instance;
        if (manager == null || manager.ToppingAktif == JenisTopping.None || !BolehDitaburiSekarang())
        {
            sedangMenaburTopping = false;
            return;
        }

        timerTaburTahan += Time.deltaTime;
        if (timerTaburTahan >= intervalTaburSaatDitahan)
        {
            timerTaburTahan = 0f;
            if (CobaKonversiKeLokal(posisiLayarTerakhir, out Vector2 lokal))
            {
                CobaTaburMelimpahDiTitik(manager.KonfigurasiAktif, lokal, true);
            }
        }
    }

    public void Inisialisasi(TipeAdonan tipe, Sprite spritePermukaan, bool siapTopping, float progresAwal = 1f)
    {
        tipeAdonan = tipe;
        progresTuang = Mathf.Clamp01(progresAwal);
        siapDiberiTopping = siapTopping;

        if (gambarPermukaan == null) gambarPermukaan = GetComponent<Image>();
        if (gambarPermukaan != null && spritePermukaan != null)
        {
            gambarPermukaan.sprite = spritePermukaan;
            gambarPermukaan.preserveAspect = true;
            gambarPermukaan.raycastTarget = true;
        }

        PastikanLayerInternal();
    }

    // spriteKerak = cincin pinggiran martabak saja (tengahnya transparan), digambar di atas topping. null = tanpa kerak.
    public void SetTahapKematangan(TahapKematangan tahapBaru, Sprite spriteTahap, Sprite spriteKerak = null)
    {
        tahap = tahapBaru;
        if (gambarPermukaan == null) gambarPermukaan = GetComponent<Image>();
        if (gambarPermukaan != null && spriteTahap != null)
        {
            gambarPermukaan.sprite = spriteTahap;
        }

        PastikanLayerInternal();
        gambarKerak.sprite = spriteKerak;
        gambarKerak.enabled = spriteKerak != null;

        if (tahap == TahapKematangan.Matang || tahap == TahapKematangan.Gosong)
        {
            siapDiberiTopping = true;
        }
    }

    public void PasangKeWajan(WajanMasakController wajan)
    {
        if (MartabakDiMejaKerja == this) MartabakDiMejaKerja = null;

        wajanAsal = wajan;
        slotMejaAsal = null;
        lokasi = LokasiMartabak.Wajan;
    }

    public void PasangKeMeja(RectTransform targetSlotMeja, LokasiMartabak jenisMeja = LokasiMartabak.MejaKerja)
    {
        wajanAsal = null;
        slotMejaAsal = targetSlotMeja;
        lokasi = jenisMeja;

        if (targetSlotMeja != null)
        {
            transform.SetParent(targetSlotMeja, false);
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = Vector2.zero;
            rectTransform.localScale = Vector3.one;
        }

        if (jenisMeja == LokasiMartabak.MejaKerja)
        {
            MartabakDiMejaKerja = this;
            siapDiberiTopping = true;
        }
    }

    public void TandaiMasukKotak(RectTransform parentKotak)
    {
        if (MartabakDiMejaKerja == this) MartabakDiMejaKerja = null;
        wajanAsal = null;
        slotMejaAsal = null;
        lokasi = LokasiMartabak.DalamKotak;
        siapDiberiTopping = false;

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        if (parentKotak != null)
        {
            transform.SetParent(parentKotak, true);
        }
    }

    public void SetSiapDiberiTopping(bool siap)
    {
        siapDiberiTopping = siap;
    }

    public void SetProgresTuang(float progres)
    {
        progresTuang = Mathf.Clamp01(progres);
    }

    public void SetBisaDiinteraksi(bool bisa)
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        canvasGroup.blocksRaycasts = bisa;
    }

    // ==================== INTERAKSI POINTER, KLIK-PEGANG & DRAG ====================

    private static bool PisauSedangAktif() => PisauController.Instance != null && PisauController.Instance.SedangDipegang;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (lokasi == LokasiMartabak.SedangDibuang || lokasi == LokasiMartabak.DalamKotak) return;
        if (PisauSedangAktif() || sedangDipegangKlik) return;

        var manager = ToppingPrepManager.Instance;
        if (manager != null && manager.ToppingAktif != JenisTopping.None)
        {
            if (!BolehDitaburiSekarang()) return;
            sedangMenaburTopping = true;
            posisiLayarTerakhir = eventData.position;
            timerTaburTahan = 0f;

            if (CobaKonversiKeLokal(eventData.position, out Vector2 lokal))
            {
                posisiKursorTaburTerakhir = lokal;
                CobaTaburMelimpahDiTitik(manager.KonfigurasiAktif, lokal, false);
            }
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (eventData.dragging || sedangDiseretMartabak || sedangDipegangKlik) return;
        if (lokasi == LokasiMartabak.SedangDibuang || lokasi == LokasiMartabak.DalamKotak) return;
        if (PisauSedangAktif()) return;

        var manager = ToppingPrepManager.Instance;
        if (manager != null && manager.ToppingAktif != JenisTopping.None) return;
        if (MartabakDipegang != null) return;

        if (lokasi == LokasiMartabak.Wajan && tahap != TahapKematangan.Matang && tahap != TahapKematangan.Gosong)
        {
            return;
        }

        MulaiPegangKlik();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (lokasi == LokasiMartabak.SedangDibuang || lokasi == LokasiMartabak.DalamKotak) return;
        if (PisauSedangAktif() || sedangDipegangKlik) return;
        if (MartabakDipegang != null && MartabakDipegang != this) return;

        // Jika pemain sedang memilih salah satu dari 7 topping -> drag menaburkan topping di atas martabak
        var manager = ToppingPrepManager.Instance;
        if (manager != null && manager.ToppingAktif != JenisTopping.None)
        {
            sedangMenaburTopping = BolehDitaburiSekarang();
            return;
        }

        // Mode mengangkat/memindahkan martabak dengan seret-lepas (drag-and-drop)
        PerbaruiReferensiCanvas();
        sedangDiseretMartabak = true;
        KitchenPanController.SedangMenyeretItem = true;

        SimpanTransformAsalSebelumPindah();

        if (wajanAsal != null)
        {
            wajanAsal.SetJedaSementaraSaatDiseret(true);
        }

        NaikKeLayerAtas();

        if (rootCanvasRect != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rootCanvasRect, eventData.position, canvasCamera, out Vector2 pointerCanvas))
        {
            Vector3 posCanvas = rootCanvasRect.InverseTransformPoint(rectTransform.position);
            offsetDragMartabak = new Vector2(posCanvas.x, posCanvas.y) - pointerCanvas;
        }
        else
        {
            offsetDragMartabak = Vector2.zero;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        if (sedangMenaburTopping)
        {
            var manager = ToppingPrepManager.Instance;
            if (manager == null || manager.ToppingAktif == JenisTopping.None || !BolehDitaburiSekarang())
            {
                sedangMenaburTopping = false;
                return;
            }

            var config = manager.KonfigurasiAktif;
            if (config == null) return;

            posisiLayarTerakhir = eventData.position;
            if (CobaKonversiKeLokal(eventData.position, out Vector2 lokal))
            {
                float langkah = Mathf.Max(4f, config.jarakMinimalTabur);
                float jarakTotal = Vector2.Distance(posisiKursorTaburTerakhir, lokal);
                if (jarakTotal >= langkah)
                {
                    int jumlahLangkah = Mathf.Min(8, Mathf.FloorToInt(jarakTotal / langkah));
                    Vector2 titikMulai = posisiKursorTaburTerakhir;
                    for (int i = 1; i <= jumlahLangkah; i++)
                    {
                        float t = (float)i / jumlahLangkah;
                        Vector2 titikAntara = Vector2.Lerp(titikMulai, lokal, t);
                        CobaTaburMelimpahDiTitik(config, titikAntara, true);
                    }
                    posisiKursorTaburTerakhir = lokal;
                    timerTaburTahan = 0f;
                }
            }
            return;
        }

        if (sedangDiseretMartabak && rootCanvasRect != null)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rootCanvasRect, eventData.position, canvasCamera, out Vector2 pointerCanvas))
            {
                Vector2 targetLokal = pointerCanvas + offsetDragMartabak;
                rectTransform.position = rootCanvasRect.TransformPoint(targetLokal);
            }
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        if (sedangMenaburTopping)
        {
            sedangMenaburTopping = false;
            return;
        }

        if (!sedangDiseretMartabak) return;

        sedangDiseretMartabak = false;
        KitchenPanController.SedangMenyeretItem = false;
        canvasGroup.blocksRaycasts = true;

        SelesaikanDropMartabak(eventData.position);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        sedangMenaburTopping = false;
    }

    // ==================== MODE KLIK-PEGANG MENGIKUTI KURSOR (SEPERTI DAPUR TELUR) ====================

    private void SimpanTransformAsalSebelumPindah()
    {
        parentSebelumDrag = transform.parent;
        siblingSebelumDrag = transform.GetSiblingIndex();
        anchoredSebelumDrag = rectTransform.anchoredPosition;
        skalaSebelumDrag = rectTransform.localScale;
    }

    private void NaikKeLayerAtas()
    {
        Transform layerAtas = (KitchenPanController.Instance != null && KitchenPanController.Instance.DragOverlayLayer != null)
            ? KitchenPanController.Instance.DragOverlayLayer
            : (rootCanvas != null ? rootCanvas.transform : transform.parent);

        transform.SetParent(layerAtas, true);
        transform.SetAsLastSibling();
        rectTransform.localScale = skalaSebelumDrag * 1.05f;
        canvasGroup.blocksRaycasts = false;
    }

    private void MulaiPegangKlik()
    {
        PerbaruiReferensiCanvas();
        sedangDipegangKlik = true;
        MartabakDipegang = this;
        frameMulaiPegang = Time.frameCount;
        KitchenPanController.SedangMenyeretItem = true;

        SimpanTransformAsalSebelumPindah();
        if (wajanAsal != null)
        {
            wajanAsal.SetJedaSementaraSaatDiseret(true);
        }

        NaikKeLayerAtas();
        IkutiKursorPegang();
    }

    private void AkhiriStatusPegangKlik()
    {
        sedangDipegangKlik = false;
        if (MartabakDipegang == this) MartabakDipegang = null;
        KitchenPanController.SedangMenyeretItem = false;
        if (canvasGroup != null) canvasGroup.blocksRaycasts = true;
    }

    public void KembalikanDariPegangKeWajan()
    {
        AkhiriStatusPegangKlik();
        if (wajanAsal != null)
        {
            wajanAsal.KembalikanMartabakKeTengahWajan();
        }
        else
        {
            KembalikanKeTempatSebelumDrag();
        }
    }

    public void BatalPegangKlik()
    {
        if (!sedangDipegangKlik) return;
        AkhiriStatusPegangKlik();

        if (wajanAsal != null)
        {
            wajanAsal.KembalikanMartabakKeTengahWajan();
        }
        else
        {
            KembalikanKeTempatSebelumDrag();
        }
    }

    private void PerbaruiModePegangKlik()
    {
        if (DapurManis.I != null && !DapurManis.I.TampilAktif)
        {
            BatalPegangKlik();
            return;
        }

        IkutiKursorPegang();
        if (Time.frameCount <= frameMulaiPegang) return;

        if (BacaInputBatal())
        {
            BatalPegangKlik();
            return;
        }

        if (BacaKlikKiriBaru(out Vector2 screenPos))
        {
            if (ApakahKlikDiOverlayHud(screenPos, out bool klikTombolKeluar))
            {
                if (klikTombolKeluar) BatalPegangKlik();
                return;
            }
            SelesaikanTaruhDariPegangKlik(screenPos);
        }
    }

    private void IkutiKursorPegang()
    {
        if (rootCanvasRect == null) PerbaruiReferensiCanvas();
        if (rootCanvasRect == null) return;

        Vector2 pointer = BacaPosisiPointerLayar();
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rootCanvasRect, pointer, canvasCamera, out Vector2 lokal))
        {
            rectTransform.position = rootCanvasRect.TransformPoint(lokal);
        }
    }

    private void SelesaikanTaruhDariPegangKlik(Vector2 screenPos)
    {
        // 1. Tong Sampah -> telan martabak
        if (TongSampahInteraksi.Instance != null && TongSampahInteraksi.Instance.ApakahDiAtasTongSampah(screenPos))
        {
            AkhiriStatusPegangKlik();
            BuangMartabakIniKeSampah();
            return;
        }

        // 2. Kotak Pembungkus -> kemas martabak
        if (KotakPembungkusController.Instance != null && KotakPembungkusController.Instance.ApakahDiAtasKotak(screenPos))
        {
            if (!KotakPembungkusController.Instance.SiapMenerimaMartabak)
            {
                return;
            }
            AkhiriStatusPegangKlik();
            SelesaikanDropMartabak(screenPos);
            return;
        }

        // 3. Area Kerja Meja (Talenan / Meja)
        RectTransform slotMeja = CariSlotMejaKerjaDiTitik(screenPos);
        if (slotMeja != null)
        {
            if (MartabakDiMejaKerja != null && MartabakDiMejaKerja != this)
            {
                PesanDapur.Tampil("Masih ada martabak di sini");
                return;
            }
            AkhiriStatusPegangKlik();
            SelesaikanDropMartabak(screenPos);
            return;
        }

        // 4. Diklik kembali ke wajan asal
        if (wajanAsal != null && wajanAsal.ApakahTitikDiAtasWajan(screenPos))
        {
            KembalikanDariPegangKeWajan();
            return;
        }

        // 5. Diklik pada wajan yang sedang terisi martabak lain
        if (rootCanvas != null)
        {
            var semuaWajan = rootCanvas.GetComponentsInChildren<WajanMasakController>(true);
            for (int i = 0; i < semuaWajan.Length; i++)
            {
                if (semuaWajan[i] != null && semuaWajan[i].ApakahTitikDiAtasWajan(screenPos))
                {
                    if (!semuaWajan[i].SedangKosong)
                    {
                        PesanDapur.Tampil("Wajan masih terisi");
                        return;
                    }
                }
            }
        }

        // 6. Klik di luar target sah -> batal kembali ke asal (sama seperti DapurTelur)
        BatalPegangKlik();
    }

    private static bool ApakahKlikDiOverlayHud(Vector2 screenPos, out bool tombolKeMeja)
    {
        tombolKeMeja = false;
        if (EventSystem.current == null) return false;

        var data = new PointerEventData(EventSystem.current) { position = screenPos };
        var hasil = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, hasil);
        for (int i = 0; i < hasil.Count; i++)
        {
            var go = hasil[i].gameObject;
            if (go == null) continue;
            Transform t = go.transform;
            while (t != null)
            {
                string n = t.name;
                if (n == "TombolKeMeja")
                {
                    tombolKeMeja = true;
                    return true;
                }
                if (n == "SlipPesanan" || n == "HpKecil" || n == "KertasPesanan")
                {
                    return true;
                }
                t = t.parent;
            }
        }
        return false;
    }

    private static Vector2 BacaPosisiPointerLayar()
    {
#if ENABLE_INPUT_SYSTEM
        if (Pointer.current != null) return Pointer.current.position.ReadValue();
        if (Mouse.current != null) return Mouse.current.position.ReadValue();
        return new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
#else
        return Input.mousePosition;
#endif
    }

    private static bool BacaKlikKiriBaru(out Vector2 posisi)
    {
        posisi = BacaPosisiPointerLayar();
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }

    private static bool BacaInputBatal()
    {
#if ENABLE_INPUT_SYSTEM
        bool esc = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool kanan = Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
        return esc || kanan;
#else
        return Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1);
#endif
    }

    // ==================== RESOLUSI DROP MARTABAK ====================

    private void SelesaikanDropMartabak(Vector2 screenPos)
    {
        // 1. Cek Tong Sampah terlebih dahulu -> semua tahap (mentah, setengah matang, matang, gosong) BISA dibuang!
        if (TongSampahInteraksi.Instance != null && TongSampahInteraksi.Instance.ApakahDiAtasTongSampah(screenPos))
        {
            BuangMartabakIniKeSampah();
            return;
        }

        // 2. Cek Kotak Pembungkus -> menerima martabak Matang / Gosong untuk dikemas & me-reset meja kerja
        if (KotakPembungkusController.Instance != null &&
            KotakPembungkusController.Instance.SiapMenerimaMartabak &&
            KotakPembungkusController.Instance.ApakahDiAtasKotak(screenPos))
        {
            bool sudahMatangAtauGosong = (tahap == TahapKematangan.Matang || tahap == TahapKematangan.Gosong);
            if (!sudahMatangAtauGosong)
            {
                PesanDapur.Tampil("Martabak belum matang!");
                if (wajanAsal != null)
                {
                    StartCoroutine(AnimasiTolakDanKembaliKeWajan());
                }
                else
                {
                    KembalikanKeTempatSebelumDrag();
                }
                return;
            }

            if (wajanAsal != null)
            {
                wajanAsal.LepasMartabakDariWajan(false);
                wajanAsal = null;
            }

            if (KotakPembungkusController.Instance.KemasMartabak(this))
            {
                return;
            }
        }

        // 3. Jika berasal dari Wajan Kompor Martabak Manis -> pindah ke Area Kerja Tengah Meja
        if (lokasi == LokasiMartabak.Wajan && wajanAsal != null)
        {
            bool bolehDiangkatKeMeja = (tahap == TahapKematangan.Matang || tahap == TahapKematangan.Gosong);
            RectTransform slotMejaKerja = CariSlotMejaKerjaDiTitik(screenPos);

            if (!bolehDiangkatKeMeja)
            {
                if (slotMejaKerja != null)
                {
                    PesanDapur.Tampil("Tunggu matang dulu di wajan!");
                }
                StartCoroutine(AnimasiTolakDanKembaliKeWajan());
                return;
            }

            if (slotMejaKerja != null)
            {
                if (MartabakDiMejaKerja != null && MartabakDiMejaKerja != this)
                {
                    PesanDapur.Tampil("Masih ada martabak di sini");
                    wajanAsal.KembalikanMartabakKeTengahWajan();
                    return;
                }

                wajanAsal.LepasMartabakDariWajan(false);
                PasangKeMeja(slotMejaKerja, LokasiMartabak.MejaKerja);
                rectTransform.sizeDelta = new Vector2(340f, 265f);
                return;
            }

            wajanAsal.KembalikanMartabakKeTengahWajan();
            return;
        }

        // Default: kembalikan ke posisi semula di meja kerja
        KembalikanKeTempatSebelumDrag();
    }

    public void BuangMartabakIniKeSampah()
    {
        if (lokasi == LokasiMartabak.SedangDibuang || lokasi == LokasiMartabak.DalamKotak) return;
        lokasi = LokasiMartabak.SedangDibuang;

        if (MartabakDiMejaKerja == this) MartabakDiMejaKerja = null;

        if (wajanAsal != null)
        {
            wajanAsal.LepasMartabakDariWajan(true);
            wajanAsal = null;
        }

        if (TongSampahInteraksi.Instance != null)
        {
            TongSampahInteraksi.Instance.BuangObjekDenganAnimasi(rectTransform);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator AnimasiTolakDanKembaliKeWajan()
    {
        canvasGroup.blocksRaycasts = false;
        Vector3 posAwal = rectTransform.position;
        float skalaDuniaX = Mathf.Abs(rectTransform.lossyScale.x) > 0.0001f ? Mathf.Abs(rectTransform.lossyScale.x) : 1f;
        for (int i = 0; i < 2; i++)
        {
            rectTransform.position = posAwal + new Vector3(12f * skalaDuniaX, 0f, 0f);
            yield return new WaitForSeconds(0.035f);
            rectTransform.position = posAwal - new Vector3(12f * skalaDuniaX, 0f, 0f);
            yield return new WaitForSeconds(0.035f);
        }

        canvasGroup.blocksRaycasts = true;
        if (wajanAsal != null)
        {
            wajanAsal.KembalikanMartabakKeTengahWajan();
        }
        else
        {
            KembalikanKeTempatSebelumDrag();
        }
    }

    private void KembalikanKeTempatSebelumDrag()
    {
        if (parentSebelumDrag != null)
        {
            transform.SetParent(parentSebelumDrag, false);
            transform.SetSiblingIndex(siblingSebelumDrag);
        }
        rectTransform.anchoredPosition = anchoredSebelumDrag;
        rectTransform.localScale = skalaSebelumDrag;
    }

    // ==================== PEMOTONGAN DENGAN PISAU ====================

    // Martabak manis dipotong lewat pusat (diameter), seperti memotong pizza. 4 garis = 8 potong.
    private const int MaksGarisPotong = 4;
    private const float SnapKePanduan = 12f;   // derajat; sayatan yang dekat garis bantu ditarik pas ke garis itu

    private Vector2 PusatPotong => new Vector2(0f, rectTransform.rect.height * offsetPusatDalamY);

    // Sudut garis (0..180) yang lewat pusat martabak dan titik lokal ini.
    public float SudutPotongDariTitik(Vector2 titikLokal)
    {
        Vector2 arah = titikLokal - PusatPotong;
        return Mathf.Repeat(Mathf.Atan2(arah.y, arah.x) * Mathf.Rad2Deg, 180f);
    }

    public bool DekatPusatPotong(Vector2 titikLokal) => (titikLokal - PusatPotong).magnitude < rectTransform.rect.height * 0.08f;

    private static float SelisihGaris(float a, float b) => Mathf.Abs(Mathf.DeltaAngle(a * 2f, b * 2f)) * 0.5f;   // garis: 0° = 180°

    public float SnapSudutPotong(float sudut)
    {
        for (int i = 0; i < MaksGarisPotong; i++)
        {
            float panduan = i * 180f / MaksGarisPotong;
            if (SelisihGaris(sudut, panduan) < SnapKePanduan) return panduan;
        }
        return sudut;
    }

    // Garis bantu putus-putus di sudut yang belum dipotong (tampil selama pisau dipegang).
    public void TampilkanPanduanPotong(bool tampil, Sprite spriteGaris = null)
    {
        if (wadahPanduanPotong != null) Destroy(wadahPanduanPotong.gameObject);
        wadahPanduanPotong = null;
        if (!tampil) { TampilkanPratinjauPotong(false, 0f, null); return; }

        spritePanduanTerakhir = spriteGaris;
        wadahPanduanPotong = BuatLapisanPenuh("PanduanPotongLayer", transform);
        for (int i = 0; i < MaksGarisPotong; i++)
        {
            float sudut = i * 180f / MaksGarisPotong;
            if (!SudutSudahDipakai(sudut)) BuatGarisDiameter(wadahPanduanPotong, sudut, spriteGaris, new Color(1f, 1f, 1f, 0.9f));
        }
    }

    // Garis pratinjau mengikuti pisau; dilepas = terpotong di garis ini.
    public void TampilkanPratinjauPotong(bool tampil, float sudut, Sprite spriteSayatan)
    {
        if (!tampil)
        {
            if (pratinjauPotong != null) Destroy(pratinjauPotong.gameObject);
            pratinjauPotong = null;
            return;
        }
        if (pratinjauPotong == null)
        {
            pratinjauPotong = BuatGarisDiameter(transform as RectTransform, sudut, spriteSayatan, new Color(1f, 1f, 1f, 0.55f));
            pratinjauPotong.name = "PratinjauPotong";
        }
        AturGarisDiameter(pratinjauPotong, sudut);
        pratinjauPotong.transform.SetAsLastSibling();
    }

    public bool PotongDiSudut(float sudut, Sprite spriteSayatan)
    {
        if (!BisaDipotong) return false;
        sudut = SnapSudutPotong(sudut);
        if (SudutSudahDipakai(sudut)) return false;

        sudutSudahDipotong.Add(sudut);
        jumlahGarisPotong++;
        jumlahPotongan = jumlahGarisPotong * 2;

        PastikanLayerInternal();
        wadahGarisPotong.SetAsLastSibling();
        var garis = BuatGarisDiameter(wadahGarisPotong, sudut, spriteSayatan,
            spriteSayatan != null ? Color.white : new Color(0.24f, 0.12f, 0.05f, 0.88f));
        garis.name = $"GarisPotong_{jumlahGarisPotong}";
        StartCoroutine(MemanjangGarisPotong(garis.rectTransform));

        if (wadahPanduanPotong != null) TampilkanPanduanPotong(true, spritePanduanTerakhir);   // garis bantu yang sudah terpotong hilang
        if (korutinFeedbackPotong != null)
        {
            StopCoroutine(korutinFeedbackPotong);
            rectTransform.localScale = Vector3.one;
        }
        korutinFeedbackPotong = StartCoroutine(AnimasiFeedbackPotong());
        return true;
    }

    private bool SudutSudahDipakai(float sudut)
    {
        for (int i = 0; i < sudutSudahDipotong.Count; i++)
        {
            if (SelisihGaris(sudutSudahDipotong[i], sudut) < 8f) return true;
        }
        return false;
    }

    private Image BuatGarisDiameter(RectTransform induk, float sudut, Sprite sprite, Color warna)
    {
        var go = new GameObject("GarisDiameter", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var img = go.GetComponent<Image>();
        img.rectTransform.SetParent(induk, false);
        img.sprite = sprite;
        img.color = warna;
        img.raycastTarget = false;
        AturGarisDiameter(img, sudut);
        return img;
    }

    // Panjang garis = diameter permukaan (elips di dalam kerak) pada sudut itu; tebal mengikuti perbandingan sprite.
    private void AturGarisDiameter(Image img, float sudut)
    {
        Rect r = rectTransform.rect;
        float rad = sudut * Mathf.Deg2Rad;
        float rx = r.width * 0.43f;
        float ry = r.height * 0.36f;
        float radius = (rx * ry) / Mathf.Max(1f, Mathf.Sqrt(Mathf.Pow(ry * Mathf.Cos(rad), 2f) + Mathf.Pow(rx * Mathf.Sin(rad), 2f)));
        float panjang = radius * 2f;
        float tebal = img.sprite != null ? panjang * img.sprite.rect.height / img.sprite.rect.width : 5.5f;

        var rt = img.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = PusatPotong;
        rt.sizeDelta = new Vector2(panjang, tebal);
        rt.localRotation = Quaternion.Euler(0f, 0f, sudut);
    }

    private static IEnumerator MemanjangGarisPotong(RectTransform r)
    {
        const float durasi = 0.12f;
        for (float t = 0f; t < durasi && r != null; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / durasi);
            r.localScale = new Vector3(k, 1f, 1f);
            yield return null;
        }
        if (r != null) r.localScale = Vector3.one;
    }

    private IEnumerator AnimasiFeedbackPotong()
    {
        Vector3 normal = Vector3.one;
        float t = 0f;
        while (t < 0.14f)
        {
            t += Time.deltaTime;
            float u = Mathf.Sin((t / 0.14f) * Mathf.PI);
            rectTransform.localScale = new Vector3(1f + u * 0.05f, 1f - u * 0.04f, 1f);
            yield return null;
        }
        rectTransform.localScale = normal;
        korutinFeedbackPotong = null;
    }

    // ==================== TABURAN TOPPING MELIMPAH & CLAMPED DALAM CRUST ====================

    private bool BolehDitaburiSekarang()
    {
        if (!siapDiberiTopping) return false;
        return lokasi == LokasiMartabak.MejaKerja ||
               (lokasi == LokasiMartabak.Wajan && (tahap == TahapKematangan.Matang || tahap == TahapKematangan.Gosong));
    }

    private bool CobaTaburMelimpahDiTitik(KonfigurasiTopping config, Vector2 titikKursorLokal, bool beriSebaranAcak)
    {
        if (config == null || config.jenis == JenisTopping.None || config.spriteTaburan == null) return false;
        if (GetJumlahTopping(config.jenis) >= batasMaksTaburanPerJenis) return false;

        Rect r = rectTransform.rect;
        Vector2 pusatDalam = new Vector2(0f, r.height * offsetPusatDalamY);

        float rxLuar = Mathf.Max(10f, r.width * 0.49f);
        float ryLuar = Mathf.Max(10f, r.height * 0.47f);
        Vector2 relLuar = titikKursorLokal - pusatDalam;
        if ((relLuar.x * relLuar.x) / (rxLuar * rxLuar) + (relLuar.y * relLuar.y) / (ryLuar * ryLuar) > 1.15f)
        {
            return false;
        }

        float skalaProporsional = Mathf.Clamp(r.width / 340f, 0.72f, 1.12f);
        float ukuranAktual = config.ukuranTaburan * skalaProporsional;
        float radiusTerluarSprite = ukuranAktual * 0.54f;

        // separuh topping boleh masuk ke bawah kerak; lapisan Kerak menutupinya
        float rxAman = Mathf.Max(8f, r.width * rasioRadiusDalamX - radiusTerluarSprite * 0.5f - marginAmanCrust);
        float ryAman = Mathf.Max(6f, r.height * rasioRadiusDalamY - radiusTerluarSprite * 0.5f - marginAmanCrust);

        Vector2 kandidat = titikKursorLokal;
        if (beriSebaranAcak && !config.dioles && sebaranAcakKursor > 0.01f)
        {
            kandidat += Random.insideUnitCircle * sebaranAcakKursor;
        }

        Vector2 terclamp = ClampKeElipsAman(kandidat, pusatDalam, rxAman, ryAman);

        // Selai dioles: lapisan digambar mengikuti jari walau titik hitungannya belum bertambah.
        if (config.dioles) SpawnOlesan(config, terclamp, ukuranAktual);

        if (AdaTitikDekat(titikToppingPerJenis, config.jenis, terclamp, jarakMinimumAntarTopping)) return config.dioles;

        if (config.dioles) CatatTitikTopping(config.jenis, terclamp);
        else SpawnSpriteTopping(config, terclamp, ukuranAktual);
        return true;
    }

    private static bool AdaTitikDekat(Dictionary<JenisTopping, List<Vector2>> peta, JenisTopping jenis, Vector2 titik, float jarak)
    {
        if (jarak <= 0.01f || !peta.TryGetValue(jenis, out List<Vector2> daftar)) return false;
        float minSq = jarak * jarak;
        for (int i = 0; i < daftar.Count; i++)
        {
            if ((daftar[i] - titik).sqrMagnitude < minSq) return true;
        }
        return false;
    }

    private void SpawnOlesan(KonfigurasiTopping config, Vector2 posisi, float ukuran)
    {
        if (AdaTitikDekat(titikOlesPerJenis, config.jenis, posisi, ukuran * 0.22f)) return;   // jangan menumpuk di tempat yang sudah teroles
        if (!titikOlesPerJenis.TryGetValue(config.jenis, out List<Vector2> daftar))
        {
            daftar = new List<Vector2>();
            titikOlesPerJenis[config.jenis] = daftar;
        }
        daftar.Add(posisi);

        PastikanLayerInternal();
        var img = BuatGambarTopping($"Olesan_{config.jenis}", wadahOles, posisi, Vector2.one * ukuran, SpriteOles());
        var c = config.warnaOles; c.a *= alphaOles;
        img.color = c;

        // kilap kecil sesekali supaya olesan terlihat basah
        if (Random.value < peluangKilapOles)
        {
            var kilap = BuatGambarTopping("KilapOles", wadahKilap, posisi + Random.insideUnitCircle * ukuran * 0.2f,
                new Vector2(ukuran * 0.34f, ukuran * 0.2f), SpriteOles());
            kilap.color = new Color(1f, 1f, 1f, 0.32f);
            kilap.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-25f, 25f));
        }
    }

    // posisi dalam ruang martabak; ToppingLayer dipipihkan, jadi y dibagi pipihTopping agar tampil tepat di titik itu.
    private Image BuatGambarTopping(string nama, RectTransform induk, Vector2 posisi, Vector2 ukuran, Sprite sprite)
    {
        var go = new GameObject(nama, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var rt = (RectTransform)go.transform;
        rt.SetParent(induk, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(posisi.x, posisi.y / pipihTopping);
        rt.sizeDelta = ukuran;
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        return img;
    }

    // Dibuat sekali; objek runtime ikut hancur saat keluar Play, jadi dicek ulang dengan == null.
    private static Sprite SpriteOles()
    {
        if (spriteOles != null) return spriteOles;
        const int n = 64;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var px = new Color32[n * n];
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f)) / (n / 2f);
            float a = Mathf.Clamp01((1f - d) * 6f);          // tepi lembut
            float terang = Mathf.Lerp(1f, 0.74f, d * d);     // lebih gelap ke tepi: tumpukan olesan memberi kesan tebal-tipis
            byte c = (byte)(terang * 255f);
            px[y * n + x] = new Color32(c, c, c, (byte)(a * 255f));
        }
        tex.SetPixels32(px);
        tex.Apply();
        spriteOles = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        return spriteOles;
    }

    private static Vector2 ClampKeElipsAman(Vector2 titik, Vector2 pusat, float rxAman, float ryAman)
    {
        float dx = titik.x - pusat.x;
        float dy = titik.y - pusat.y;
        float nx = dx / rxAman;
        float ny = dy / ryAman;
        float dSq = nx * nx + ny * ny;
        if (dSq > 1f)
        {
            float inv = 1f / Mathf.Sqrt(dSq);
            dx *= inv;
            dy *= inv;
        }
        return new Vector2(pusat.x + dx, pusat.y + dy);
    }

    private void SpawnSpriteTopping(KonfigurasiTopping config, Vector2 posisiLokalAman, float ukuranDasar)
    {
        PastikanLayerInternal();
        int urut = GetJumlahTopping(config.jenis) + 1;

        float variasi = Random.Range(0.90f, 1.08f);
        var img = BuatGambarTopping($"Taburan_{config.jenis}_{urut}", wadahTaburan, posisiLokalAman,
            Vector2.one * ukuranDasar * variasi, config.spriteTaburan);
        img.preserveAspect = true;
        float sudut = config.acakRotasi ? Random.Range(0f, 360f) : Random.Range(-14f, 14f);
        img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, sudut);

        // bayangan tipis, arahnya dibalik terhadap rotasi supaya semua bayangan jatuh ke arah yang sama
        if (config.bayangan)
        {
            var bayangan = img.gameObject.AddComponent<Shadow>();
            bayangan.effectColor = new Color(0.25f, 0.12f, 0.02f, alphaBayangan);
            bayangan.effectDistance = Quaternion.Euler(0f, 0f, -sudut) * arahBayangan;
        }

        CatatTitikTopping(config.jenis, posisiLokalAman);
    }

    private void CatatTitikTopping(JenisTopping jenis, Vector2 posisi)
    {
        if (!titikToppingPerJenis.TryGetValue(jenis, out List<Vector2> listJenis))
        {
            listJenis = new List<Vector2>();
            titikToppingPerJenis[jenis] = listJenis;
        }
        listJenis.Add(posisi);
        semuaTitikTopping.Add(posisi);

        CatatTopping(jenis);
    }

    // ==================== DATA PENILAIAN PESANAN ====================

    public int GetJumlahTopping(JenisTopping jenis)
    {
        return hitungTopping.TryGetValue(jenis, out int jumlah) ? jumlah : 0;
    }

    public int GetTotalTopping()
    {
        int total = 0;
        foreach (var kv in hitungTopping) total += kv.Value;
        return total;
    }

    public Dictionary<JenisTopping, int> GetSemuaTopping()
    {
        return new Dictionary<JenisTopping, int>(hitungTopping);
    }

    public string GetRingkasanTopping()
    {
        if (daftarTopping.Count == 0) return "Kosong";
        var sb = new StringBuilder();
        for (int i = 0; i < daftarTopping.Count; i++)
        {
            if (i > 0) sb.Append(", ");
            sb.Append(daftarTopping[i].jenis).Append(": ").Append(daftarTopping[i].jumlah);
        }
        return sb.ToString();
    }

    public void BersihkanTopping()
    {
        hitungTopping.Clear();
        daftarTopping.Clear();
        titikToppingPerJenis.Clear();
        titikOlesPerJenis.Clear();
        semuaTitikTopping.Clear();
        if (wadahTaburan != null)
        {
            for (int i = wadahTaburan.childCount - 1; i >= 0; i--)
            {
                Destroy(wadahTaburan.GetChild(i).gameObject);
            }
            wadahOles = wadahKilap = null;   // dibuat ulang oleh PastikanLayerInternal
        }
    }

    // ==================== HELPER INTERNAL ====================

    private void CatatTopping(JenisTopping jenis)
    {
        int baru = GetJumlahTopping(jenis) + 1;
        hitungTopping[jenis] = baru;

        for (int i = 0; i < daftarTopping.Count; i++)
        {
            if (daftarTopping[i].jenis == jenis)
            {
                daftarTopping[i].jumlah = baru;
                return;
            }
        }
        daftarTopping.Add(new DataToppingMartabak(jenis, baru));
    }

    private static RectTransform BuatLapisanPenuh(string nama, Transform induk)
    {
        var rt = new GameObject(nama, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(induk, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return rt;
    }

    private void PastikanLayerInternal()
    {
        if (wadahTaburan == null)
        {
            var existing = transform.Find("ToppingLayer");
            if (existing != null)
            {
                wadahTaburan = existing as RectTransform;
            }
            else
            {
                var go = new GameObject("ToppingLayer", typeof(RectTransform));
                go.transform.SetParent(transform, false);
                wadahTaburan = go.GetComponent<RectTransform>();
                wadahTaburan.anchorMin = Vector2.zero;
                wadahTaburan.anchorMax = Vector2.one;
                wadahTaburan.offsetMin = Vector2.zero;
                wadahTaburan.offsetMax = Vector2.zero;
            }
            wadahTaburan.localScale = new Vector3(1f, pipihTopping, 1f);   // posisi anak dibagi pipihTopping saat ditaruh
        }

        if (wadahOles == null)
        {
            wadahOles = BuatLapisanPenuh("OlesLayer", wadahTaburan);
            wadahOles.SetSiblingIndex(0);
            wadahKilap = BuatLapisanPenuh("KilapOlesLayer", wadahTaburan);
            wadahKilap.SetSiblingIndex(1);
        }

        if (gambarKerak == null)
        {
            var kerak = BuatLapisanPenuh("KerakLayer", transform);
            kerak.SetSiblingIndex(wadahTaburan.GetSiblingIndex() + 1);
            gambarKerak = kerak.gameObject.AddComponent<Image>();
            gambarKerak.preserveAspect = true;   // sama dengan gambar permukaan, jadi cincin kerak pas menimpa pinggiran
            gambarKerak.raycastTarget = false;
            gambarKerak.enabled = false;
        }

        if (wadahGarisPotong == null)
        {
            var existingCut = transform.Find("CutLinesLayer");
            if (existingCut != null)
            {
                wadahGarisPotong = existingCut as RectTransform;
            }
            else
            {
                var go = new GameObject("CutLinesLayer", typeof(RectTransform));
                go.transform.SetParent(transform, false);
                wadahGarisPotong = go.GetComponent<RectTransform>();
                wadahGarisPotong.anchorMin = Vector2.zero;
                wadahGarisPotong.anchorMax = Vector2.one;
                wadahGarisPotong.offsetMin = Vector2.zero;
                wadahGarisPotong.offsetMax = Vector2.zero;
            }
        }
    }

    private void SinkronkanDictionaryDariList()
    {
        hitungTopping.Clear();
        for (int i = 0; i < daftarTopping.Count; i++)
        {
            var item = daftarTopping[i];
            if (item != null && item.jenis != JenisTopping.None && item.jumlah > 0)
            {
                hitungTopping[item.jenis] = item.jumlah;
            }
        }
    }

    private void PerbaruiReferensiCanvas()
    {
        var c = GetComponentInParent<Canvas>();
        if (c != null)
        {
            rootCanvas = c.rootCanvas;
            rootCanvasRect = rootCanvas.transform as RectTransform;
            canvasCamera = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;
        }
    }

    private bool CobaKonversiKeLokal(Vector2 screenPos, out Vector2 lokal)
    {
        lokal = Vector2.zero;
        if (rectTransform == null) return false;
        if (rootCanvas == null) PerbaruiReferensiCanvas();
        return RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPos, canvasCamera, out lokal);
    }

    private RectTransform CariSlotMejaKerjaDiTitik(Vector2 screenPos)
    {
        RectTransform slotRt = null;
        RectTransform mejaRt = null;

        if (rootCanvas != null)
        {
            var rts = rootCanvas.GetComponentsInChildren<RectTransform>(true);
            for (int i = 0; i < rts.Length; i++)
            {
                if (slotRt == null && rts[i].name == "AreaKerjaMartabak") slotRt = rts[i];
                else if (mejaRt == null && rts[i].name == "meja") mejaRt = rts[i];
            }
        }
        if (slotRt == null)
        {
            var slotGo = GameObject.Find("AreaKerjaMartabak");
            if (slotGo != null) slotRt = slotGo.GetComponent<RectTransform>();
        }
        if (mejaRt == null)
        {
            var mejaGo = GameObject.Find("meja");
            if (mejaGo != null) mejaRt = mejaGo.GetComponent<RectTransform>();
        }

        if (slotRt != null && RectTransformUtility.RectangleContainsScreenPoint(slotRt, screenPos, canvasCamera))
        {
            return slotRt;
        }
        if (mejaRt != null && slotRt != null && RectTransformUtility.RectangleContainsScreenPoint(mejaRt, screenPos, canvasCamera))
        {
            return slotRt;
        }
        return null;
    }
}
