using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Ketuk pisau -> terpegang dan mengikuti kursor; gesek di atas martabak di area potong untuk memotong.
[RequireComponent(typeof(Image))]
public class Pisau : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData e)
    {
        if (e.button == PointerEventData.InputButton.Left && PeganganDapur.I != null) PeganganDapur.I.PegangPisau(this);
    }

    public void BisaDiklik(bool bisa)
    {
        if (!TryGetComponent(out CanvasGroup g)) g = gameObject.AddComponent<CanvasGroup>();
        g.blocksRaycasts = bisa;
    }
}
