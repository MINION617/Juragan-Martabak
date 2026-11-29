using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Yang sedang dipegang pemain (satu bahan, satu martabak, ATAU pisau) mengikuti kursor. Klik kanan / Esc = batal.
public class PeganganDapur : MonoBehaviour
{
    public static PeganganDapur I { get; private set; }
    public WadahBahan Bahan { get; private set; }
    public MartabakTelur Martabak { get; private set; }
    public Pisau Pisau { get; private set; }
    public bool Kosong => Bahan == null && Martabak == null && Pisau == null;

    RectTransform kanvas, gambar;
    Image img;
    Transform asalMartabak, asalPisau;
    Vector3 posisiAsalPisau;
    int urutanAsalPisau;

    void Awake()
    {
        I = this;
        kanvas = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        var go = new GameObject("BahanDipegang", typeof(RectTransform), typeof(Image));
        gambar = (RectTransform)go.transform;
        gambar.SetParent(kanvas, false);
        img = go.GetComponent<Image>();
        img.raycastTarget = false;   // jangan menghalangi klik ke kulit
        img.preserveAspect = true;
        go.SetActive(false);
    }

    void OnDestroy()
    {
        if (I == this) I = null;
    }

    public void Pegang(WadahBahan w)
    {
        if (Martabak != null || Pisau != null) return;
        Bahan = w;
        img.sprite = w.spritePegang;
        gambar.sizeDelta = Vector2.one * w.ukuranPegang;
        gambar.SetAsLastSibling();
        gambar.gameObject.SetActive(true);
        Ikuti();
    }

    public void Lepas()
    {
        Bahan = null;
        gambar.gameObject.SetActive(false);
    }

    public void PegangMartabak(MartabakTelur m)
    {
        if (!Kosong) return;
        Martabak = m;
        asalMartabak = m.transform.parent;
        var rt = (RectTransform)m.transform;
        Vector2 ukuran = rt.rect.size;   // kulit awalnya membentang penuh di area kulit; mulai sekarang ukurannya tetap
        rt.SetParent(kanvas, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = ukuran;
        rt.localScale = Vector3.one;   // area potong/kotak bisa memperbesar atau memperkecil
        rt.SetAsLastSibling();
        m.BisaDiklik(false);   // supaya klik tembus ke tempat tujuan
        Ikuti();
    }

    public void TaruhMartabak(Transform tujuan)
    {
        var rt = (RectTransform)Martabak.transform;
        rt.SetParent(tujuan, false);
        rt.anchoredPosition = Vector2.zero;
        Martabak.BisaDiklik(true);
        Martabak = null;
    }

    public void PegangPisau(Pisau p)
    {
        if (!Kosong) return;
        Pisau = p;
        var t = p.transform;
        asalPisau = t.parent;
        posisiAsalPisau = t.localPosition;
        urutanAsalPisau = t.GetSiblingIndex();
        t.SetParent(kanvas, true);
        t.SetAsLastSibling();
        p.BisaDiklik(false);   // klik & gesekan tembus ke martabak di bawahnya
        Ikuti();
    }

    public void KembalikanPisau()
    {
        var t = Pisau.transform;
        t.SetParent(asalPisau, true);
        t.SetSiblingIndex(urutanAsalPisau);
        t.localPosition = posisiAsalPisau;
        Pisau.BisaDiklik(true);
        Pisau = null;
    }

    public void Batal()
    {
        if (Pisau != null) { KembalikanPisau(); return; }
        if (Martabak == null) { Lepas(); return; }
        // tempat asal bisa sudah terisi kulit baru selama martabak dipegang
        if (asalMartabak.GetComponentInChildren<MartabakTelur>() != null) { PesanDapur.Tampil("Taruh di tempat lain"); return; }
        TaruhMartabak(asalMartabak);
    }

    void Update()
    {
        if (Kosong) return;
        bool batal = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
                     (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame);
        if (batal) Batal();
        else Ikuti();
    }

    void Ikuti()
    {
        if (Mouse.current == null) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(kanvas, Mouse.current.position.ReadValue(), null, out var p);
        if (Pisau != null) Pisau.transform.position = kanvas.TransformPoint(p);   // jangkar pisau tidak diubah, jadi pakai posisi dunia
        else (Martabak != null ? (RectTransform)Martabak.transform : gambar).anchoredPosition = p;
    }
}
