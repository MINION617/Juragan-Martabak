using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Satu bulatan adonan di dalam NampanAdonan:
/// - Klik: mengambil 1 adonan ke MejaPersiapan (atau langsung ke KomporMartabakTelor jika meja terisi).
/// - Drag: dapat digeser langsung ke KomporMartabakTelor (wajan besar), MejaPersiapan, atau TongSampah.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(Image))]
public class SlotAdonanBulat : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private NampanAdonanController controller;

    private Image gambarAdonan;
    private RectTransform rectTransform;
    private Canvas rootCanvas;
    private RectTransform rootCanvasRect;
    private Camera canvasCamera;

    private bool sudahDiambil;
    private bool sedangDiseret;
    private RectTransform visualSeretSementara;

    public bool Tersedia => !sudahDiambil && gameObject.activeSelf;
    public Sprite SpriteAdonan => gambarAdonan != null ? gambarAdonan.sprite : null;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        gambarAdonan = GetComponent<Image>();
        if (gambarAdonan != null) gambarAdonan.raycastTarget = true;
        if (controller == null) controller = GetComponentInParent<NampanAdonanController>();

        var c = GetComponentInParent<Canvas>();
        if (c != null)
        {
            rootCanvas = c.rootCanvas;
            rootCanvasRect = rootCanvas.transform as RectTransform;
            canvasCamera = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (eventData.dragging || sedangDiseret || sudahDiambil) return;
        if (controller == null) controller = GetComponentInParent<NampanAdonanController>();
        if (controller == null) return;

        controller.AmbilSatuAdonanKlik(this);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (sudahDiambil) return;
        if (controller == null) controller = GetComponentInParent<NampanAdonanController>();
        if (controller == null) return;

        if (ToppingPrepManager.Instance != null)
        {
            ToppingPrepManager.Instance.LepasTopping();
        }

        sedangDiseret = true;
        KitchenPanController.SedangMenyeretItem = true;

        // Sembunyikan bulatan di nampan sementara dan munculkan visual adonan yang mengikuti kursor
        gambarAdonan.enabled = false;

        Transform layerAtas = (KitchenPanController.Instance != null && KitchenPanController.Instance.DragOverlayLayer != null)
            ? KitchenPanController.Instance.DragOverlayLayer
            : (rootCanvas != null ? rootCanvas.transform : transform.parent);

        var go = new GameObject("AdonanBulat_Drag", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(layerAtas, false);
        visualSeretSementara = go.GetComponent<RectTransform>();
        visualSeretSementara.sizeDelta = rectTransform.rect.size * 1.1f;
        visualSeretSementara.position = rectTransform.position;

        var img = go.GetComponent<Image>();
        img.sprite = SpriteAdonan;
        img.preserveAspect = true;
        img.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!sedangDiseret || visualSeretSementara == null || rootCanvasRect == null) return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rootCanvasRect, eventData.position, canvasCamera, out Vector2 lokal))
        {
            visualSeretSementara.position = rootCanvasRect.TransformPoint(lokal);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!sedangDiseret) return;
        sedangDiseret = false;
        KitchenPanController.SedangMenyeretItem = false;

        gambarAdonan.enabled = true;
        if (controller != null)
        {
            controller.SelesaikanDragSlotAdonan(this, visualSeretSementara, eventData.position);
        }
        else if (visualSeretSementara != null)
        {
            Destroy(visualSeretSementara.gameObject);
        }
        visualSeretSementara = null;
    }

    public void SetSudahDiambil(bool diambil)
    {
        sudahDiambil = diambil;
        if (gambarAdonan != null) gambarAdonan.enabled = !diambil;
        gameObject.SetActive(!diambil);
    }
}
