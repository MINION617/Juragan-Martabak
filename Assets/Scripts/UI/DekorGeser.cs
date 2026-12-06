using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Satu dekorasi di pratinjau "Atur Dekorasi" (Main Menu) yang bisa diseret. Dipasang oleh AturDekorasiUI.
// Posisi = anchoredPosition di dalam pratinjau (kanvas 1920x1080), dibatasi supaya tetap di layar.
public class DekorGeser : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    const float SkalaAngkat = 1.08f;

    public Action<DekorGeser> Dilepas;
    RectTransform rt, area;
    Vector2 selisih;
    Vector3 skalaAwal;

    public void Siapkan(RectTransform pratinjau)
    {
        rt = (RectTransform)transform;
        area = pratinjau;
        skalaAwal = rt.localScale;
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (!AmbilTitik(e, out var p)) return;
        selisih = rt.anchoredPosition - p;
        rt.localScale = skalaAwal * SkalaAngkat;
    }

    public void OnDrag(PointerEventData e)
    {
        if (AmbilTitik(e, out var p)) rt.anchoredPosition = Batasi(p + selisih);
    }

    public void OnEndDrag(PointerEventData e)
    {
        rt.localScale = skalaAwal;
        Dilepas?.Invoke(this);
    }

    bool AmbilTitik(PointerEventData e, out Vector2 p) =>
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out p);

    // Titik tengah dekorasi tetap di dalam layar, dengan sisa minimal seperempat gambar yang terlihat.
    Vector2 Batasi(Vector2 p)
    {
        Vector2 setengah = area.rect.size * 0.5f, batas = setengah - rt.rect.size * 0.25f;
        batas = Vector2.Max(batas, Vector2.zero);
        return new Vector2(Mathf.Clamp(p.x, -batas.x, batas.x), Mathf.Clamp(p.y, -batas.y, batas.y));
    }
}
