using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum Kematangan { Mentah, KurangMatang, Matang, Gosong }

// Satu martabak telur dari kulit sampai digoreng. Semua gambar lapisan memakai kanvas 640 px yang sama, jadi cukup ditumpuk.
[RequireComponent(typeof(Image))]
public class MartabakTelur : MonoBehaviour, IPointerClickHandler
{
    public enum Status { Melebar, SiapIsi, Diaduk, Lipat }

    [SerializeField] DataDapurTelur data;
    [SerializeField] Sprite[] frameKulit;   // kulit_01..08
    [SerializeField] Sprite adukAwal, adukLanjut, teraduk, lipatSetengah, lipatMentah;
    [Tooltip("Sisi bawah yang masih mentah, tampil begitu martabak masuk wajan.")]
    [SerializeField] Sprite mentahBalik;
    [SerializeField] Sprite kurangMatang, matang, gosong;

    // Posisi kepala pengocok di dalam gambarnya (relatif terhadap ukuran gambar), supaya kepalanya tepat di tengah kulit.
    static readonly Vector2 KepalaPengocok = new Vector2(0.22f, 0.26f);

    // Letak balok di gambar 2,5D (kanvas 640, balok 384 px di tengah), relatif lebar martabak dengan titik tengah = 0:
    // permukaan atas x -0.3..0.3, y -0.197..0.3; sisi depan sampai y -0.3.
    public static readonly Rect BidangAtas = new Rect(-0.3f, -0.197f, 0.6f, 0.497f);
    public const float AtasBalok = 0.3f, DasarBalok = -0.3f;

    public Status Keadaan { get; private set; }
    // Posisi sayatan (relatif lebar martabak), untuk dinilai saat diserahkan.
    public readonly List<float> PotongVertikal = new List<float>(), PotongHorizontal = new List<float>();
    public readonly List<JenisBahan> Telur = new List<JenisBahan>();
    readonly List<WadahBahan> isian = new List<WadahBahan>();
    readonly List<GameObject> lapisan = new List<GameObject>();
    Image img;
    RectTransform rt;
    float masak;

    // 0 = belum digoreng, 1 = mulai gosong. Hanya diubah wajan, jadi semua gambarnya sisi "balik".
    public float Masak
    {
        get => masak;
        set
        {
            masak = value;
            var k = Kematangan;
            img.sprite = k == Kematangan.Gosong ? gosong : k == Kematangan.Matang ? matang : k == Kematangan.KurangMatang ? kurangMatang : mentahBalik;
        }
    }

    public Kematangan Kematangan =>
        masak >= 1f ? Kematangan.Gosong :
        masak >= data.batasMatang ? Kematangan.Matang :
        masak >= data.batasKurangMatang ? Kematangan.KurangMatang : Kematangan.Mentah;

    // Satu entri per taruh, jadi bahan yang sama bisa muncul berkali-kali (mis. sosis 20 biji).
    public IEnumerable<JenisBahan> Isian => isian.Select(w => w.jenis);

    void Awake()
    {
        img = GetComponent<Image>();
        rt = (RectTransform)transform;
    }

    IEnumerator Start()
    {
        Keadaan = Status.Melebar;
        var jeda = new WaitForSeconds(data.durasiKulit / frameKulit.Length);
        foreach (var f in frameKulit)
        {
            img.sprite = f;
            yield return jeda;
        }
        Keadaan = Status.SiapIsi;
    }

    public void OnPointerClick(PointerEventData e)
    {
        var pegangan = PeganganDapur.I;
        if (e.button != PointerEventData.InputButton.Left || pegangan == null) return;
        if (pegangan.Bahan != null) TerimaBahan(pegangan.Bahan, e.position);   // bahan tetap terpegang, jadi bisa ditaruh lagi
        else if (pegangan.Martabak != null) ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, e, ExecuteEvents.pointerClickHandler);   // tempat di bawahnya yang menjawab (mis. "Wajan masih terisi")
        else if (pegangan.Pisau == null && Keadaan == Status.Lipat) pegangan.PegangMartabak(this);   // memegang pisau = memotong, bukan mengangkat
    }

    // Sayatan pisau di posisi itu; ditolak kalau sudah ada sayatan searah yang hampir sama.
    public bool Sayat(bool vertikal, float posisi, Sprite sprite)
    {
        var daftar = vertikal ? PotongVertikal : PotongHorizontal;
        if (daftar.Exists(p => Mathf.Abs(p - posisi) < 0.03f)) return false;
        daftar.Add(posisi);
        var r = Lapisan(sprite, Vector2.zero).rectTransform;
        AturGaris(r, sprite, vertikal, posisi, rt.rect.width);
        StartCoroutine(Memanjang(r, vertikal));
        return true;
    }

    // Sayatan muncul memanjang dari tengah, seperti pisau menekan martabak.
    static IEnumerator Memanjang(RectTransform r, bool vertikal)
    {
        const float durasi = 0.12f;
        for (float t = 0f; t < durasi && r; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / durasi);
            r.localScale = vertikal ? new Vector3(1f, k, 1f) : new Vector3(k, 1f, 1f);
            yield return null;
        }
        if (r) r.localScale = Vector3.one;
    }

    // Garis lurus melintasi balok: vertikal dari atas balok sampai dasar sisi depan, horizontal selebar permukaan atas.
    public static void AturGaris(RectTransform r, Sprite sprite, bool vertikal, float posisi, float lebarMartabak)
    {
        float panjang = (vertikal ? AtasBalok - DasarBalok : BidangAtas.width) * lebarMartabak;
        float tebal = vertikal ? panjang * sprite.rect.width / sprite.rect.height : panjang * sprite.rect.height / sprite.rect.width;
        r.sizeDelta = vertikal ? new Vector2(tebal, panjang) : new Vector2(panjang, tebal);
        r.anchoredPosition = vertikal
            ? new Vector2(posisi, (AtasBalok + DasarBalok) / 2f) * lebarMartabak
            : new Vector2(BidangAtas.center.x, posisi) * lebarMartabak;
    }

    public void BisaDiklik(bool bisa)
    {
        if (!TryGetComponent(out CanvasGroup g)) g = gameObject.AddComponent<CanvasGroup>();
        g.blocksRaycasts = bisa;
    }

    bool TerimaBahan(WadahBahan w, Vector2 posisiLayar)
    {
        if (Keadaan == Status.Melebar) return false;
        if (Keadaan != Status.SiapIsi) { PesanDapur.Tampil("Martabak sudah dilipat"); return false; }
        if (w.Telur && Telur.Count >= data.telurMaks) { PesanDapur.Tampil("Telurnya sudah cukup"); return false; }
        if (!DataPemain.Belanja(data.HargaBahan(w.jenis))) { PesanDapur.Tampil("Uang tidak cukup"); return false; }

        RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, posisiLayar, null, out var p);
        float batas = rt.rect.width * 0.23f;   // tumpukan tetap di atas kulit
        var l = Lapisan(w.spriteIsian, new Vector2(Mathf.Clamp(p.x, -batas, batas), Mathf.Clamp(p.y, -batas, batas)), w.skalaIsian);
        if (!w.Telur) l.transform.localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f));   // taruhan yang sama tidak tampak kembar
        if (w.frameMasuk.Length > 0) StartCoroutine(PutarLapisan(l, w.frameMasuk));
        if (w.Telur) Telur.Add(w.jenis);
        else isian.Add(w);
        return true;
    }

    IEnumerator PutarLapisan(Image l, Sprite[] frame)
    {
        var jeda = new WaitForSeconds(data.durasiPecah / frame.Length);
        foreach (var f in frame)
        {
            if (!l) yield break;   // lapisan sudah dihapus karena mulai diaduk
            l.sprite = f;
            yield return jeda;
        }
    }

    public void MulaiAduk(Sprite spritePengocok, Sprite spriteEfek, Action selesaiAduk)
    {
        StartCoroutine(AdukLaluLipat(spritePengocok, spriteEfek, selesaiAduk));
    }

    IEnumerator AdukLaluLipat(Sprite spritePengocok, Sprite spriteEfek, Action selesaiAduk)
    {
        Keadaan = Status.Diaduk;
        HapusLapisan();
        var adonan = Lapisan(adukAwal, Vector2.zero);
        var efek = Lapisan(spriteEfek, Vector2.zero, 1.6f);
        var alat = Lapisan(spritePengocok, Vector2.zero, 0.5f);
        Vector2 pusatAlat = -KepalaPengocok * alat.rectTransform.sizeDelta;
        bool bintikMuncul = false;

        for (float t = 0f; t < data.durasiAduk; t += Time.deltaTime)
        {
            float k = t / data.durasiAduk;
            adonan.sprite = k < 1f / 3f ? adukAwal : k < 2f / 3f ? adukLanjut : teraduk;
            if (k >= 2f / 3f && !bintikMuncul)
            {
                bintikMuncul = true;
                int urutan = adonan.transform.GetSiblingIndex();
                foreach (var w in isian.Distinct()) Lapisan(w.spriteBintik, Vector2.zero).transform.SetSiblingIndex(++urutan);
            }
            float sudut = t * 12f;
            alat.rectTransform.anchoredPosition = pusatAlat + new Vector2(Mathf.Cos(sudut), Mathf.Sin(sudut)) * rt.rect.width * 0.04f;
            efek.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -t * 540f);
            yield return null;
        }

        Destroy(alat.gameObject);
        Destroy(efek.gameObject);
        lapisan.Remove(alat.gameObject);
        lapisan.Remove(efek.gameObject);
        selesaiAduk?.Invoke();
        yield return new WaitForSeconds(0.15f);

        // gambar lipat sudah memuat isian, jadi lapisan lain disembunyikan
        HapusLapisan();
        img.sprite = lipatSetengah;
        yield return new WaitForSeconds(data.durasiLipat * 0.5f);
        img.sprite = lipatMentah;
        yield return new WaitForSeconds(data.durasiLipat * 0.5f);
        Keadaan = Status.Lipat;
    }

    Image Lapisan(Sprite sprite, Vector2 posisi, float skala = 1f)
    {
        var go = new GameObject(sprite.name, typeof(RectTransform), typeof(Image));
        var lrt = (RectTransform)go.transform;
        lrt.SetParent(transform, false);
        lrt.sizeDelta = rt.rect.size * skala;
        lrt.anchoredPosition = posisi;
        var limg = go.GetComponent<Image>();
        limg.sprite = sprite;
        limg.preserveAspect = true;
        limg.raycastTarget = false;
        lapisan.Add(go);
        return limg;
    }

    void HapusLapisan()
    {
        foreach (var l in lapisan) Destroy(l);
        lapisan.Clear();
    }
}
