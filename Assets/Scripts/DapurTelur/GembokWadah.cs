using UnityEngine;
using UnityEngine.UI;

// Wadah bahan/topping yang barangnya belum dibeli di Toko: gambar diredupkan + gembok kecil di pojok kanan bawah.
public static class GembokWadah
{
    public static readonly Color Redup = new Color(0.55f, 0.55f, 0.55f, 0.75f);

    public static void Pasang(Image img, Sprite gembok)
    {
        img.color = Redup;
        if (gembok == null) return;
        var g = new GameObject("Gembok", typeof(RectTransform), typeof(Image));
        g.transform.SetParent(img.transform, false);
        var r = (RectTransform)g.transform;
        r.anchorMin = new Vector2(0.6f, 0f);
        r.anchorMax = new Vector2(1f, 0.4f);
        r.offsetMin = r.offsetMax = Vector2.zero;
        var gi = g.GetComponent<Image>();
        gi.sprite = gembok;
        gi.preserveAspect = true;
        gi.raycastTarget = false;
    }

    public static void PesanBelumPunya(string nama) => PesanDapur.Tampil($"Belum punya {nama}. Beli di Toko dulu");
}
