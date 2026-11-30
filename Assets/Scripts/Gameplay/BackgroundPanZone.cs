using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Dipasang pada latar belakang dapur agar pemain dapat klik-tahan-geser area kosong
/// untuk menggeser tampilan dapur secara horizontal tanpa mengganggu objek interaktif di atasnya.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(Image))]
public class BackgroundPanZone : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private float sensitivitasDrag = 1.15f;

    private Canvas rootCanvas;
    private bool sedangGeserLayar;

    private void Awake()
    {
        var img = GetComponent<Image>();
        if (img != null) img.raycastTarget = true;

        var c = GetComponentInParent<Canvas>();
        if (c != null) rootCanvas = c.rootCanvas;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (KitchenPanController.SedangMenyeretItem) return;
        sedangGeserLayar = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!sedangGeserLayar || eventData.button != PointerEventData.InputButton.Left) return;
        if (KitchenPanController.Instance == null) return;

        float skala = (rootCanvas != null && rootCanvas.scaleFactor > 0.001f) ? rootCanvas.scaleFactor : 1f;
        float deltaCanvasX = (eventData.delta.x / skala) * sensitivitasDrag;
        KitchenPanController.Instance.GeserDenganDeltaLayar(deltaCanvasX);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        sedangGeserLayar = false;
    }
}
