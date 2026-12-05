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
        DataSuara.Putar(Suara.AmbilBahan);
        if (Martabak != null || Pisau != null) return;
        Bahan = w;
        img.sprite = w.spritePegang;
        gambar.sizeDelta = Vector2.one * w.ukuranPegang * SkalaDiKanvas(w.transform);
        gambar.SetAsLastSibling();
        gambar.gameObject.SetActive(true);
        Ikuti();
    }

    // Bahan yang dipegang dibuang: kembalikan salinan gambarnya (untuk animasi tong) lalu lepas.
    public RectTransform BuangBahan()
    {
        var salinan = (RectTransform)Instantiate(gambar.gameObject, gambar.parent).transform;
        Lepas();
        return salinan;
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
        float skala = SkalaDiKanvas(rt);   // meja di dapur 1 layar diperkecil; saat dipegang ukurannya tetap seperti di meja
        rt.SetParent(kanvas, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = ukuran;
        rt.localScale = Vector3.one * skala;
        rt.SetAsLastSibling();
        m.BisaDiklik(false);   // supaya klik tembus ke tempat tujuan
        Ikuti();
    }

    public void TaruhMartabak(Transform tujuan)
    {
        var rt = (RectTransform)Martabak.transform;
        rt.SetParent(tujuan, false);
        rt.localScale = Vector3.one;   // ikut skala meja tujuan; area potong/kotak mengatur skalanya sendiri sesudah ini
        rt.anchoredPosition = Vector2.zero;
        Martabak.BisaDiklik(true);
        Martabak = null;
    }

    // Martabak berhenti dipegang tanpa ditaruh (mis. ditelan tempat sampah, yang lalu menghancurkannya).
    public MartabakTelur LepasMartabak()
    {
        var m = Martabak;
        Martabak = null;
        return m;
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

    float SkalaDiKanvas(Transform t) => t.lossyScale.x / kanvas.lossyScale.x;

    void Ikuti()
    {
        if (Mouse.current == null) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(kanvas, Mouse.current.position.ReadValue(), null, out var p);
        if (Pisau != null) Pisau.transform.position = kanvas.TransformPoint(p);   // jangkar pisau tidak diubah, jadi pakai posisi dunia
        else (Martabak != null ? (RectTransform)Martabak.transform : gambar).anchoredPosition = p;
    }
}
