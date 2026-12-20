using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Poligon 4-sudut dinamis untuk masking panel komik miring khas Zenless Zone Zero.
/// Koordinat sudut (tl, tr, br, bl) dalam ruang ternormalisasi 0..1 (x: kiri->kanan, y: bawah->atas).
/// Dipasang bersama komponen UnityEngine.UI.Mask (showMaskGraphic = false).
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public class UIQuadMask : MaskableGraphic
{
    public Vector2 tl = new Vector2(0f, 1f);
    public Vector2 tr = new Vector2(1f, 1f);
    public Vector2 br = new Vector2(1f, 0f);
    public Vector2 bl = new Vector2(0f, 0f);

    public void SetCorners(Vector2 topLeft, Vector2 topRight, Vector2 bottomRight, Vector2 bottomLeft)
    {
        tl = topLeft;
        tr = topRight;
        br = bottomRight;
        bl = bottomLeft;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r = GetPixelAdjustedRect();
        Color32 c = color;

        Vector2 p0 = ToLocal(r, bl);
        Vector2 p1 = ToLocal(r, tl);
        Vector2 p2 = ToLocal(r, tr);
        Vector2 p3 = ToLocal(r, br);

        vh.AddVert(p0, c, new Vector2(0f, 0f));
        vh.AddVert(p1, c, new Vector2(0f, 1f));
        vh.AddVert(p2, c, new Vector2(1f, 1f));
        vh.AddVert(p3, c, new Vector2(1f, 0f));

        vh.AddTriangle(0, 1, 2);
        vh.AddTriangle(2, 3, 0);
    }

    static Vector2 ToLocal(Rect r, Vector2 n)
    {
        return new Vector2(r.xMin + r.width * n.x, r.yMin + r.height * n.y);
    }
}

/// <summary>
/// Garis tepi putih komik mengikuti 4 sudut poligon miring yang sama dengan UIQuadMask.
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public class UIQuadOutline : MaskableGraphic
{
    public Vector2 tl = new Vector2(0f, 1f);
    public Vector2 tr = new Vector2(1f, 1f);
    public Vector2 br = new Vector2(1f, 0f);
    public Vector2 bl = new Vector2(0f, 0f);
    public float thickness = 4f;

    public void SetCorners(Vector2 topLeft, Vector2 topRight, Vector2 bottomRight, Vector2 bottomLeft)
    {
        tl = topLeft;
        tr = topRight;
        br = bottomRight;
        bl = bottomLeft;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r = GetPixelAdjustedRect();
        Color32 c = color;

        Vector2[] pts =
        {
            ToLocal(r, bl),
            ToLocal(r, tl),
            ToLocal(r, tr),
            ToLocal(r, br)
        };

        Vector2 center = (pts[0] + pts[1] + pts[2] + pts[3]) * 0.25f;

        for (int i = 0; i < 4; i++)
        {
            Vector2 a = pts[i];
            Vector2 b = pts[(i + 1) % 4];
            Vector2 edge = (b - a).normalized;
            Vector2 normal = new Vector2(-edge.y, edge.x);
            // Arahkan normal ke dalam poligon agar garis rapi di dalam bingkai
            if (Vector2.Dot(normal, center - (a + b) * 0.5f) < 0f)
                normal = -normal;

            Vector2 aIn = a + normal * thickness;
            Vector2 bIn = b + normal * thickness;

            int idx = vh.currentVertCount;
            vh.AddVert(a, c, Vector2.zero);
            vh.AddVert(b, c, Vector2.zero);
            vh.AddVert(bIn, c, Vector2.zero);
            vh.AddVert(aIn, c, Vector2.zero);

            vh.AddTriangle(idx, idx + 1, idx + 2);
            vh.AddTriangle(idx + 2, idx + 3, idx);
        }
    }

    static Vector2 ToLocal(Rect r, Vector2 n)
    {
        return new Vector2(r.xMin + r.width * n.x, r.yMin + r.height * n.y);
    }
}

/// <summary>
/// Ekor segitiga tajam khas balon dialog Zenless Zone Zero (border luar + isi dalam).
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public class UIBubbleTail : MaskableGraphic
{
    public ArahEkorBalon arah = ArahEkorBalon.BottomLeft;
    public Color warnaIsi = new Color(0.043f, 0.047f, 0.063f, 1f);
    public float tebalBorder = 3.5f;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (arah == ArahEkorBalon.None) return;

        Rect r = GetPixelAdjustedRect();
        Color32 cBorder = color;
        Color32 cFill = warnaIsi;

        Vector2 a, b, tip;
        switch (arah)
        {
            case ArahEkorBalon.BottomLeft:
                a = new Vector2(r.xMin, r.yMax);
                b = new Vector2(r.xMax, r.yMax);
                tip = new Vector2(r.xMin + r.width * 0.12f, r.yMin);
                break;
            case ArahEkorBalon.BottomRight:
                a = new Vector2(r.xMin, r.yMax);
                b = new Vector2(r.xMax, r.yMax);
                tip = new Vector2(r.xMax - r.width * 0.12f, r.yMin);
                break;
            case ArahEkorBalon.Left:
                a = new Vector2(r.xMax, r.yMax);
                b = new Vector2(r.xMax, r.yMin);
                tip = new Vector2(r.xMin, r.yMin + r.height * 0.5f);
                break;
            default: // Right
                a = new Vector2(r.xMin, r.yMax);
                b = new Vector2(r.xMin, r.yMin);
                tip = new Vector2(r.xMax, r.yMin + r.height * 0.5f);
                break;
        }

        // Segitiga luar (border)
        vh.AddVert(a, cBorder, Vector2.zero);
        vh.AddVert(b, cBorder, Vector2.zero);
        vh.AddVert(tip, cBorder, Vector2.zero);
        vh.AddTriangle(0, 1, 2);

        // Segitiga dalam (isi hitam, agak menjorok ke pangkal supaya menyatu mulus)
        Vector2 mid = (a + b) * 0.5f;
        Vector2 aIn = Vector2.Lerp(a, mid, 0.24f);
        Vector2 bIn = Vector2.Lerp(b, mid, 0.24f);
        Vector2 tipIn = Vector2.Lerp(tip, mid, 0.3f);

        vh.AddVert(aIn, cFill, Vector2.zero);
        vh.AddVert(bIn, cFill, Vector2.zero);
        vh.AddVert(tipIn, cFill, Vector2.zero);
        vh.AddTriangle(3, 4, 5);
    }
}
