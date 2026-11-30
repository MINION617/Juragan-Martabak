using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Mendukung klik cepat maupun tekan-tahan pada tombol panah navigasi kiri (<) dan kanan (>) dapur,
/// serta otomatis berhenti saat tombol dinonaktifkan di ujung batas lantai.
/// </summary>
[DisallowMultipleComponent]
public class PanNavButtonHold : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField, Range(-1, 1)] private int arah = 1;

    private Button tombol;
    private float waktuMulaiTekan;
    private bool sedangDitahan;

    private void Awake()
    {
        tombol = GetComponent<Button>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (tombol != null && !tombol.interactable) return;

        sedangDitahan = true;
        waktuMulaiTekan = Time.unscaledTime;
        if (KitchenPanController.Instance != null)
        {
            KitchenPanController.Instance.SetTahanTombol(arah);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        HentikanTahan();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (sedangDitahan)
        {
            HentikanTahan();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (tombol != null && !tombol.interactable) return;
        if (KitchenPanController.Instance == null) return;

        if (Time.unscaledTime - waktuMulaiTekan < 0.18f)
        {
            if (arah < 0) KitchenPanController.Instance.KlikGeserKiri();
            else if (arah > 0) KitchenPanController.Instance.KlikGeserKanan();
        }
    }

    private void OnDisable()
    {
        HentikanTahan();
    }

    private void HentikanTahan()
    {
        sedangDitahan = false;
        if (KitchenPanController.Instance != null)
        {
            KitchenPanController.Instance.SetTahanTombol(0);
        }
    }
}
