using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Satu dekorasi di pratinjau "Atur Dekorasi" (Main Menu) yang bisa diseret. Dipasang oleh AturDekorasiUI.
// Posisi = anchoredPosition di dalam pratinjau (kanvas 1920x1080), dibatasi supaya tetap di layar.
// Roda mouse di atas dekorasi = perbesar / perkecil (Skala, kali ukuran bawaan).
public class DekorGeser : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
{
    const float SkalaAngkat = 1.08f, SkalaMin = 0.5f, SkalaMaks = 2f, LangkahSkala = 0.1f;

    public float Skala { get; private set; } = 1f;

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

    public void AturSkala(float s)
    {
        Skala = Mathf.Clamp(Mathf.Round(s * 100f) / 100f, SkalaMin, SkalaMaks);
        rt.localScale = skalaAwal * Skala;
    }

    public void OnScroll(PointerEventData e)
    {
        if (e.scrollDelta.y == 0f) return;
        AturSkala(Skala + Mathf.Sign(e.scrollDelta.y) * LangkahSkala);
        rt.anchoredPosition = Batasi(rt.anchoredPosition);
        Dilepas?.Invoke(this);
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (!AmbilTitik(e, out var p)) return;
        selisih = rt.anchoredPosition - p;
        rt.localScale = skalaAwal * Skala * SkalaAngkat;
    }

    public void OnDrag(PointerEventData e)
    {
        if (AmbilTitik(e, out var p)) rt.anchoredPosition = Batasi(p + selisih);
    }

    public void OnEndDrag(PointerEventData e)
    {
        rt.localScale = skalaAwal * Skala;
        Dilepas?.Invoke(this);
    }

    bool AmbilTitik(PointerEventData e, out Vector2 p) =>
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out p);

    // Titik tengah dekorasi tetap di dalam layar, dengan sisa minimal seperempat gambar yang terlihat.
    Vector2 Batasi(Vector2 p)
    {
        Vector2 setengah = area.rect.size * 0.5f, batas = setengah - rt.rect.size * Skala * 0.25f;
        batas = Vector2.Max(batas, Vector2.zero);
        return new Vector2(Mathf.Clamp(p.x, -batas.x, batas.x), Mathf.Clamp(p.y, -batas.y, batas.y));
    }
}
