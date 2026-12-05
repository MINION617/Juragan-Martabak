using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Mekanik Teko Adonan (Adonan Cair) -> Penggorengan Kecil (KomporMartabakManis):
/// Sekali klik (atau di-drag dan dilepas di atas wajan kecil), teko terbang ke wajan, miring menuangkan adonan cair
/// langsung ke dalam wajan kecil dan memulai 3 tahapan memasak, lalu otomatis kembali ke MejaPersiapan.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(Image))]
public class TekoAdonanController : MonoBehaviour, IPointerDownHandler, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerUpHandler
{
    [Header("Target Penggorengan Kecil (KomporMartabakManis)")]
    [SerializeField] private WajanMasakController wajanKecilManis;
    [SerializeField] private RectTransform targetWajan;
    [SerializeField] private Sprite spriteAdonanCair;
    [Tooltip("Harga adonan sekali tuang (dipotong saat menuang, seperti dapur telur).")]
    [SerializeField, Min(0)] private int hargaAdonan = 4000;

    [Header("Pengaturan Miring & Tuang")]
    [SerializeField] private float sudutSiapDiAtasWajan = -20f;
    [SerializeField] private float sudutMiringSaatTuang = -42f;
    [SerializeField, Min(0.25f)] private float durasiTuangPenuh = 0.78f;
    [SerializeField] private float skalaAwalAdonan = 0.16f;
    [SerializeField] private Vector2 offsetPosisiTuangDariWajan = new Vector2(-115f, 125f);
    [SerializeField] private Vector2 offsetMulutTeko = new Vector2(75f, 45f);
    [SerializeField] private Color warnaAliranAdonan = new Color(0.98f, 0.89f, 0.62f, 0.92f);

    [Header("Pengaturan Kembali ke MejaPersiapan")]
    [SerializeField, Min(0.08f)] private float durasiKembali = 0.30f;

    private RectTransform rectTransform;
    private Canvas rootCanvas;
    private RectTransform rootCanvasRect;
    private Camera canvasCamera;
    private CanvasGroup canvasGroup;

    private Transform parentAsal;
    private int siblingIndexAsal;
    private Vector2 anchoredPosAsal;
    private Vector3 skalaAsal;
    private Quaternion rotasiAsal;

    private Vector2 offsetDrag;
    private bool sedangDiseret;
    private bool sedangAnimasiTuangAtauKembali;
    private Coroutine korutinAktif;

    private RectTransform aliranTuangRect;
    private Image aliranTuangImage;

    public MartabakSurface AdonanDiWajan => wajanKecilManis != null ? wajanKecilManis.MartabakAktif : null;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        parentAsal = transform.parent;
        siblingIndexAsal = transform.GetSiblingIndex();
        anchoredPosAsal = rectTransform.anchoredPosition;
        skalaAsal = rectTransform.localScale;
        rotasiAsal = rectTransform.localRotation;

        var c = GetComponentInParent<Canvas>();
        if (c != null)
        {
            rootCanvas = c.rootCanvas;
            rootCanvasRect = rootCanvas.transform as RectTransform;
            canvasCamera = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;
        }

        if (wajanKecilManis == null && targetWajan != null)
        {
            wajanKecilManis = targetWajan.GetComponent<WajanMasakController>();
        }
        if (targetWajan == null && wajanKecilManis != null)
        {
            targetWajan = wajanKecilManis.RectWajan;
        }

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

        var img = GetComponent<Image>();
        if (img != null) img.raycastTarget = true;

        BuatVisualAliranTuang();
    }

    private void OnDestroy()
    {
        if (aliranTuangRect != null) Destroy(aliranTuangRect.gameObject);
    }

    private void Update()
    {
        if (!sedangDiseret) return;

        bool diAtasWajanValid = ApakahDiAtasWajanKecil() && (wajanKecilManis == null || wajanKecilManis.SedangKosong);
        float targetSudut = diAtasWajanValid ? sudutSiapDiAtasWajan : 0f;
        rectTransform.localRotation = Quaternion.Lerp(
            rectTransform.localRotation,
            Quaternion.Euler(0f, 0f, targetSudut),
            Time.deltaTime * 10f);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (sedangAnimasiTuangAtauKembali) return;
        if (MartabakSurface.MartabakDipegang != null) return;

        if (ToppingPrepManager.Instance != null)
        {
            ToppingPrepManager.Instance.LepasTopping();
        }
        if (PisauController.Instance != null && PisauController.Instance.SedangDipegang)
        {
            PisauController.Instance.KembalikanPisau(true);
        }

        rectTransform.localScale = skalaAsal * 1.06f;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (sedangAnimasiTuangAtauKembali) return;
        if (MartabakSurface.MartabakDipegang != null) return;

        sedangDiseret = true;
        KitchenPanController.SedangMenyeretItem = true;
        NaikKeLapisanAtas();

        if (CobaKonversiKeCanvasLokal(eventData.position, out Vector2 pointerLokal))
        {
            Vector3 posisiTekoLokal = rootCanvasRect.InverseTransformPoint(rectTransform.position);
            offsetDrag = new Vector2(posisiTekoLokal.x, posisiTekoLokal.y) - pointerLokal;
        }
        else
        {
            offsetDrag = Vector2.zero;
        }
    }

    // Sekali klik: teko langsung terbang ke wajan dan menuang sendiri (seretan tetap bisa dipakai).
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (sedangAnimasiTuangAtauKembali || sedangDiseret) return;
        if (MartabakSurface.MartabakDipegang != null) return;
        if (wajanKecilManis == null || !wajanKecilManis.SedangKosong)
        {
            rectTransform.localScale = skalaAsal;   // wajan masih terisi: tidak menuang
            PesanDapur.Tampil("Wajan masih terisi");
            return;
        }
        if (!BayarAdonan()) { rectTransform.localScale = skalaAsal; return; }

        NaikKeLapisanAtas();
        if (korutinAktif != null) StopCoroutine(korutinAktif);
        korutinAktif = StartCoroutine(SekuensTuangLaluKembali());
    }

    private void NaikKeLapisanAtas()
    {
        Transform layerAtas = (KitchenPanController.Instance != null && KitchenPanController.Instance.DragOverlayLayer != null)
            ? KitchenPanController.Instance.DragOverlayLayer
            : (rootCanvas != null ? rootCanvas.transform : transform.parent);

        transform.SetParent(layerAtas, true);
        transform.SetAsLastSibling();
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!sedangDiseret || eventData.button != PointerEventData.InputButton.Left) return;
        if (rootCanvasRect == null) return;

        if (CobaKonversiKeCanvasLokal(eventData.position, out Vector2 pointerLokal))
        {
            Vector2 targetLokal = pointerLokal + offsetDrag;
            rectTransform.position = rootCanvasRect.TransformPoint(targetLokal);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (!sedangDiseret) return;

        sedangDiseret = false;
        KitchenPanController.SedangMenyeretItem = false;

        bool tuangKeWajan = ApakahDiAtasWajanKecil(eventData.position) &&
                            wajanKecilManis != null &&
                            wajanKecilManis.SedangKosong &&
                            BayarAdonan();

        if (korutinAktif != null) StopCoroutine(korutinAktif);
        korutinAktif = StartCoroutine(tuangKeWajan ? SekuensTuangLaluKembali() : SekuensKembaliKeAsal());
    }

    // Adonan dibayar tiap kali dituang, seperti bola adonan dapur telur.
    private bool BayarAdonan()
    {
        if (DataPemain.Belanja(hargaAdonan)) return true;
        PesanDapur.Tampil("Uang tidak cukup");
        return false;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (!eventData.dragging && !sedangAnimasiTuangAtauKembali)
        {
            rectTransform.localScale = skalaAsal;
        }
    }

    public void HapusAdonanDiWajan()
    {
        if (wajanKecilManis != null && wajanKecilManis.MartabakAktif != null)
        {
            wajanKecilManis.MartabakAktif.BuangMartabakIniKeSampah();
        }
    }

    private IEnumerator SekuensTuangLaluKembali()
    {
        sedangAnimasiTuangAtauKembali = true;
        canvasGroup.blocksRaycasts = false;

        RectTransform wajanRt = wajanKecilManis.RectWajan;

        // 1. Posisikan teko miring tepat di atas wajan kecil (mengikuti posisi wajan di dunia)
        float waktuArahkan = 0.16f;
        Vector3 posAwal = rectTransform.position;
        Quaternion rotAwal = rectTransform.localRotation;
        Quaternion rotTuang = Quaternion.Euler(0f, 0f, sudutMiringSaatTuang);

        float t = 0f;
        while (t < waktuArahkan)
        {
            t += Time.deltaTime;
            float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / waktuArahkan));
            Vector3 targetTuangWorld = wajanRt.TransformPoint(offsetPosisiTuangDariWajan);
            rectTransform.position = Vector3.Lerp(posAwal, targetTuangWorld, u);
            rectTransform.localRotation = Quaternion.Lerp(rotAwal, rotTuang, u);
            yield return null;
        }

        // 2. Tuangkan adonan cair ke tengah wajan kecil hingga membentuk lingkaran penuh
        MartabakSurface martabakBaru = wajanKecilManis.BuatAdonanBaruDiWajan();
        martabakBaru.transform.localScale = Vector3.one * skalaAwalAdonan;

        t = 0f;
        while (t < durasiTuangPenuh)
        {
            t += Time.deltaTime;
            float u = Mathf.Clamp01(t / durasiTuangPenuh);
            rectTransform.position = wajanRt.TransformPoint(offsetPosisiTuangDariWajan);
            rectTransform.localRotation = rotTuang;

            martabakBaru.SetProgresTuang(u);
            float skala = Mathf.Lerp(skalaAwalAdonan, wajanKecilManis.SkalaGenangan, Mathf.SmoothStep(0f, 1f, u));   // genangan; diratakan pemain
            martabakBaru.transform.localScale = Vector3.one * skala;

            PerbaruiVisualAliran(true, wajanRt);
            yield return null;
        }

        PerbaruiVisualAliran(false, null);
        wajanKecilManis.MulaiProsesMemasak(martabakBaru);

        // 3. Kembalikan teko otomatis ke posisi asalnya di MejaPersiapan
        yield return StartCoroutine(AnimasiTerbangKeAsal());

        canvasGroup.blocksRaycasts = true;
        sedangAnimasiTuangAtauKembali = false;
        korutinAktif = null;
    }

    private IEnumerator SekuensKembaliKeAsal()
    {
        sedangAnimasiTuangAtauKembali = true;
        PerbaruiVisualAliran(false, null);

        yield return StartCoroutine(AnimasiTerbangKeAsal());

        canvasGroup.blocksRaycasts = true;
        sedangAnimasiTuangAtauKembali = false;
        korutinAktif = null;
    }

    private IEnumerator AnimasiTerbangKeAsal()
    {
        Vector3 posMulaiWorld = rectTransform.position;
        Quaternion rotMulai = rectTransform.localRotation;
        Vector3 skalaMulai = rectTransform.localScale;

        float t = 0f;
        while (t < durasiKembali)
        {
            t += Time.deltaTime;
            float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / durasiKembali));

            // Hitung posisi world asal secara dinamis karena DapurWorldContainer bisa bergeser
            Vector3 posTargetWorld = HitungPosisiWorldAsal();
            rectTransform.position = Vector3.Lerp(posMulaiWorld, posTargetWorld, u);
            rectTransform.localRotation = Quaternion.Lerp(rotMulai, rotasiAsal, u);
            rectTransform.localScale = Vector3.Lerp(skalaMulai, skalaAsal, u);
            yield return null;
        }

        if (parentAsal != null)
        {
            transform.SetParent(parentAsal, false);
            transform.SetSiblingIndex(siblingIndexAsal);
        }

        rectTransform.anchoredPosition = anchoredPosAsal;
        rectTransform.localRotation = rotasiAsal;
        rectTransform.localScale = skalaAsal;
    }

    private Vector3 HitungPosisiWorldAsal()
    {
        if (parentAsal is RectTransform parentRt)
        {
            var pSblm = transform.parent;
            var posSblm = rectTransform.position;
            transform.SetParent(parentRt, false);
            rectTransform.anchoredPosition = anchoredPosAsal;
            Vector3 hasil = rectTransform.position;
            transform.SetParent(pSblm, true);
            rectTransform.position = posSblm;
            return hasil;
        }
        return parentAsal != null ? parentAsal.TransformPoint(anchoredPosAsal) : (Vector3)anchoredPosAsal;
    }

    private bool ApakahDiAtasWajanKecil(Vector2? pointerOverride = null)
    {
        RectTransform wajanRt = wajanKecilManis != null ? wajanKecilManis.RectWajan : targetWajan;
        if (wajanRt == null) return false;

        if (pointerOverride.HasValue &&
            RectTransformUtility.RectangleContainsScreenPoint(wajanRt, pointerOverride.Value, canvasCamera))
        {
            return true;
        }

        Vector3 mulutWorld = rectTransform.TransformPoint(offsetMulutTeko);
        Vector2 mulutScreen = RectTransformUtility.WorldToScreenPoint(canvasCamera, mulutWorld);
        Vector2 tengahScreen = RectTransformUtility.WorldToScreenPoint(canvasCamera, rectTransform.position);

        return RectTransformUtility.RectangleContainsScreenPoint(wajanRt, mulutScreen, canvasCamera) ||
               RectTransformUtility.RectangleContainsScreenPoint(wajanRt, tengahScreen, canvasCamera);
    }

    private void BuatVisualAliranTuang()
    {
        if (rootCanvas == null) return;

        Transform parentAliran = (KitchenPanController.Instance != null && KitchenPanController.Instance.DragOverlayLayer != null)
            ? KitchenPanController.Instance.DragOverlayLayer
            : rootCanvas.transform;

        var go = new GameObject("AliranAdonan_Runtime",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parentAliran, false);

        aliranTuangRect = go.GetComponent<RectTransform>();
        aliranTuangRect.anchorMin = new Vector2(0.5f, 0.5f);
        aliranTuangRect.anchorMax = new Vector2(0.5f, 0.5f);
        aliranTuangRect.pivot = new Vector2(0.5f, 1f);

        aliranTuangImage = go.GetComponent<Image>();
        aliranTuangImage.color = warnaAliranAdonan;
        aliranTuangImage.raycastTarget = false;

        go.SetActive(false);
    }

    private void PerbaruiVisualAliran(bool aktif, RectTransform wajanRt)
    {
        if (aliranTuangRect == null || rootCanvasRect == null) return;

        aliranTuangRect.gameObject.SetActive(aktif && wajanRt != null);
        if (!aktif || wajanRt == null) return;

        if (aliranTuangRect.parent != rectTransform.parent)
        {
            aliranTuangRect.SetParent(rectTransform.parent, false);
        }

        RectTransform refRect = aliranTuangRect.parent as RectTransform ?? rootCanvasRect;
        Vector2 mulutLokal = refRect.InverseTransformPoint(rectTransform.TransformPoint(offsetMulutTeko));
        Vector2 wajanLokal = refRect.InverseTransformPoint(wajanRt.position);

        Vector2 arah = wajanLokal - mulutLokal;
        float panjang = Mathf.Max(20f, arah.magnitude);
        float sudut = Mathf.Atan2(arah.y, arah.x) * Mathf.Rad2Deg + 90f;

        aliranTuangRect.anchoredPosition = mulutLokal;
        aliranTuangRect.sizeDelta = new Vector2(16f, panjang);
        aliranTuangRect.localRotation = Quaternion.Euler(0f, 0f, sudut);
        aliranTuangRect.SetAsLastSibling();
        rectTransform.SetAsLastSibling();
    }

    private bool CobaKonversiKeCanvasLokal(Vector2 screenPos, out Vector2 lokal)
    {
        lokal = Vector2.zero;
        if (rootCanvasRect == null) return false;
        return RectTransformUtility.ScreenPointToLocalPointInRectangle(rootCanvasRect, screenPos, canvasCamera, out lokal);
    }
}
