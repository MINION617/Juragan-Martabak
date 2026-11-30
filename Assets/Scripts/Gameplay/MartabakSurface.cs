using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Objek martabak interaktif pada layout dapur ringkas (1 Kompor Martabak Manis + 1 Meja Kerja Utama):
/// - Di Wajan: hanya dapat diangkat ke AreaKerjaMartabak jika sudah Matang atau Gosong (namun tahap apa pun bisa dibuang ke Tong Sampah).
/// - Di AreaKerjaMartabak: dapat ditaburi/diolesi 7 topping secara melimpah (clamped aman di dalam crust),
///   dipotong menggunakan Pisau, lalu di-drag masuk ke Kotak Pembungkus atau dibuang ke Tong Sampah.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(Image))]
public class MartabakSurface : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerUpHandler
{
    public static MartabakSurface MartabakDiMejaKerja { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic() => MartabakDiMejaKerja = null;

    [Header("Status Martabak")]
    [SerializeField] private TipeAdonan tipeAdonan = TipeAdonan.AdonanCairManis;
    [SerializeField] private TahapKematangan tahap = TahapKematangan.Mentah;
    [SerializeField] private LokasiMartabak lokasi = LokasiMartabak.Wajan;
    [SerializeField, Range(0f, 1f)] private float progresTuang = 1f;
    [SerializeField] private bool siapDiberiTopping = false;

    [Header("Batas Aman Dalam Crust Martabak (Anti-Keluar Tepi)")]
    [SerializeField, Range(0.25f, 0.46f)] private float rasioRadiusDalamX = 0.39f;
    [SerializeField, Range(0.22f, 0.44f)] private float rasioRadiusDalamY = 0.32f;
    [SerializeField, Range(-0.08f, 0.10f)] private float offsetPusatDalamY = 0.03f;
    [SerializeField, Min(2f)] private float marginAmanCrust = 5f;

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

    private static readonly float[] SudutPotongStandar = { 0f, 90f, 45f, -45f };

    private RectTransform rectTransform;
    private RectTransform wadahTaburan;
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
    private Vector2 offsetDragMartabak;
    private Transform parentSebelumDrag;
    private int siblingSebelumDrag;
    private Vector2 anchoredSebelumDrag;
    private Vector3 skalaSebelumDrag = Vector3.one;

    public TipeAdonan TipeAdonan => tipeAdonan;
    public TahapKematangan Tahap => tahap;
    public LokasiMartabak Lokasi => lokasi;
    public float ProgresTuang => progresTuang;
    public bool SiapDiberiTopping => siapDiberiTopping;
    public int JumlahPotongan => jumlahPotongan;
    public bool SudahDipotong => jumlahGarisPotong > 0;
    public bool BisaDipotong => (tahap == TahapKematangan.Matang || tahap == TahapKematangan.Gosong)
                                && lokasi == LokasiMartabak.MejaKerja
                                && jumlahGarisPotong < SudutPotongStandar.Length;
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
    }

    private void Update()
    {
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

    public void SetTahapKematangan(TahapKematangan tahapBaru, Sprite spriteTahap)
    {
        tahap = tahapBaru;
        if (gambarPermukaan == null) gambarPermukaan = GetComponent<Image>();
        if (gambarPermukaan != null && spriteTahap != null)
        {
            gambarPermukaan.sprite = spriteTahap;
        }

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

    // ==================== INTERAKSI POINTER & DRAG ====================

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (lokasi == LokasiMartabak.SedangDibuang || lokasi == LokasiMartabak.DalamKotak) return;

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

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (lokasi == LokasiMartabak.SedangDibuang || lokasi == LokasiMartabak.DalamKotak) return;

        // Jika pemain sedang memilih salah satu dari 7 topping -> drag menaburkan topping di atas martabak
        var manager = ToppingPrepManager.Instance;
        if (manager != null && manager.ToppingAktif != JenisTopping.None)
        {
            sedangMenaburTopping = BolehDitaburiSekarang();
            return;
        }

        // Mode mengangkat/memindahkan martabak (ke meja kerja, kotak pembungkus, atau tong sampah)
        PerbaruiReferensiCanvas();
        sedangDiseretMartabak = true;
        KitchenPanController.SedangMenyeretItem = true;

        parentSebelumDrag = transform.parent;
        siblingSebelumDrag = transform.GetSiblingIndex();
        anchoredSebelumDrag = rectTransform.anchoredPosition;
        skalaSebelumDrag = rectTransform.localScale;

        if (wajanAsal != null)
        {
            wajanAsal.SetJedaSementaraSaatDiseret(true);
        }

        Transform layerAtas = (KitchenPanController.Instance != null && KitchenPanController.Instance.DragOverlayLayer != null)
            ? KitchenPanController.Instance.DragOverlayLayer
            : (rootCanvas != null ? rootCanvas.transform : transform.parent);

        transform.SetParent(layerAtas, true);
        transform.SetAsLastSibling();
        rectTransform.localScale = skalaSebelumDrag * 1.05f;
        canvasGroup.blocksRaycasts = false;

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

            if (slotMejaKerja != null && MartabakDiMejaKerja == null)
            {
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

    public bool CobaPotongDenganPisau(float sudutSwipeDerajat)
    {
        if (!BisaDipotong) return false;

        float sudutTerpilih = SudutPotongStandar[jumlahGarisPotong];
        float selisihTerbaik = float.MaxValue;
        for (int i = 0; i < SudutPotongStandar.Length; i++)
        {
            float kandidat = SudutPotongStandar[i];
            if (SudutSudahDipakai(kandidat)) continue;

            float diff1 = Mathf.Abs(Mathf.DeltaAngle(sudutSwipeDerajat, kandidat));
            float diff2 = Mathf.Abs(Mathf.DeltaAngle(sudutSwipeDerajat + 180f, kandidat));
            float diff = Mathf.Min(diff1, diff2);
            if (diff < selisihTerbaik)
            {
                selisihTerbaik = diff;
                sudutTerpilih = kandidat;
            }
        }

        sudutSudahDipotong.Add(sudutTerpilih);
        jumlahGarisPotong++;
        jumlahPotongan = jumlahGarisPotong * 2;

        BuatVisualGarisPotong(sudutTerpilih, jumlahGarisPotong);
        StartCoroutine(AnimasiFeedbackPotong());
        return true;
    }

    private bool SudutSudahDipakai(float sudut)
    {
        for (int i = 0; i < sudutSudahDipotong.Count; i++)
        {
            if (Mathf.Abs(Mathf.DeltaAngle(sudutSudahDipotong[i], sudut)) < 5f) return true;
        }
        return false;
    }

    private void BuatVisualGarisPotong(float sudutDerajat, int indeks)
    {
        PastikanLayerInternal();
        wadahGarisPotong.SetAsLastSibling();

        Rect r = rectTransform.rect;
        float rad = sudutDerajat * Mathf.Deg2Rad;
        float rx = r.width * 0.43f;
        float ry = r.height * 0.36f;
        float radiusArah = (rx * ry) / Mathf.Max(1f, Mathf.Sqrt(
            Mathf.Pow(ry * Mathf.Cos(rad), 2f) + Mathf.Pow(rx * Mathf.Sin(rad), 2f)));

        var garisGo = new GameObject($"GarisPotong_{indeks}",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        garisGo.transform.SetParent(wadahGarisPotong, false);

        var rt = garisGo.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, r.height * (offsetPusatDalamY * 0.5f));
        rt.sizeDelta = new Vector2(radiusArah * 2f, 5.5f);
        rt.localRotation = Quaternion.Euler(0f, 0f, sudutDerajat);

        var img = garisGo.GetComponent<Image>();
        img.color = new Color(0.24f, 0.12f, 0.05f, 0.88f);
        img.raycastTarget = false;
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

        float rxAman = Mathf.Max(8f, r.width * rasioRadiusDalamX - radiusTerluarSprite - marginAmanCrust);
        float ryAman = Mathf.Max(6f, r.height * rasioRadiusDalamY - radiusTerluarSprite - marginAmanCrust);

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
        var go = new GameObject($"Olesan_{config.jenis}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(wadahTaburan, false);
        go.transform.SetAsFirstSibling();   // olesan selalu di bawah taburan
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posisi;
        rt.sizeDelta = Vector2.one * ukuran;
        var img = go.GetComponent<Image>();
        img.sprite = SpriteOles();
        img.color = config.warnaOles;
        img.raycastTarget = false;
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
            float terang = Mathf.Lerp(1f, 0.86f, d * d);     // sedikit lebih gelap ke tepi, kesan selai mengkilap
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

        var objekTabur = new GameObject($"Taburan_{config.jenis}_{urut}",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        objekTabur.transform.SetParent(wadahTaburan, false);

        var rt = objekTabur.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posisiLokalAman;

        float variasi = Random.Range(0.90f, 1.08f);
        rt.sizeDelta = new Vector2(ukuranDasar * variasi, ukuranDasar * variasi);
        rt.localRotation = config.acakRotasi
            ? Quaternion.Euler(0f, 0f, Random.Range(0f, 360f))
            : Quaternion.Euler(0f, 0f, Random.Range(-14f, 14f));

        var img = objekTabur.GetComponent<Image>();
        img.sprite = config.spriteTaburan;
        img.preserveAspect = true;
        img.raycastTarget = false;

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
