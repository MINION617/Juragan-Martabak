using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum Kematangan { Mentah, KurangMatang, Matang, Gosong, AgakGosong }   // nilai baru di akhir supaya angka lama tetap

// Satu martabak telur dari kulit sampai digoreng. Semua gambar lapisan memakai kanvas 640 px yang sama, jadi cukup ditumpuk.
[RequireComponent(typeof(Image))]
public class MartabakTelur : MonoBehaviour, IPointerClickHandler
{
    public enum Status { Melebar, SiapIsi, Diaduk, Lipat }

    [SerializeField] DataDapurTelur data;
    [SerializeField] Sprite[] frameKulit;   // kulit_01..08
    [Tooltip("Adonan teraduk yang tertuang dari mangkuk ke atas kulit.")]
    [SerializeField] Sprite teraduk;
    [SerializeField] Sprite lipatSetengah, lipatMentah;
    [Tooltip("Sisi bawah yang masih mentah, tampil begitu martabak masuk wajan.")]
    [SerializeField] Sprite mentahBalik;
    [SerializeField] Sprite kurangMatang, matang, gosong;
    [Tooltip("Matang tapi sempat 1x kena zona merah.")]
    [SerializeField] Sprite agakGosong;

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

    // 0 = belum digoreng, 1 = gosong. Hanya diubah wajan, jadi semua gambarnya sisi "balik".
    public float Masak
    {
        get => masak;
        set
        {
            masak = value;
            switch (Kematangan)
            {
                case Kematangan.Gosong: img.sprite = gosong; break;
                case Kematangan.AgakGosong: img.sprite = agakGosong; break;
                case Kematangan.Matang: img.sprite = matang; break;
                case Kematangan.KurangMatang: img.sprite = kurangMatang; break;
                default: img.sprite = mentahBalik; break;
            }
        }
    }

    // Berapa kali kena zona merah di minigame goreng. Gambar baru berganti saat Masak diisi (waktu martabak dibalik).
    public int TandaGosong { get; set; }

    public Kematangan Kematangan =>
        masak >= 1f ? Kematangan.Gosong :
        masak >= data.batasMatang ? (TandaGosong > 0 ? Kematangan.AgakGosong : Kematangan.Matang) :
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
        if (pegangan.Bahan != null) PesanDapur.Tampil("Masukkan ke mangkuk kocok");   // bahan & telur dikocok di mangkuk, lalu dituang ke kulit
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

    // Isi mangkuk kocok yang sudah rata dituang ke kulit: adonan melebar, bintik isian muncul, lalu kulit terlipat.
    public void TerimaTuangan(IEnumerable<WadahBahan> bahan, IEnumerable<JenisBahan> telur)
    {
        isian.AddRange(bahan);
        Telur.AddRange(telur);
        StartCoroutine(TuanganLaluLipat());
    }

    IEnumerator TuanganLaluLipat()
    {
        Keadaan = Status.Diaduk;
        var adonan = Lapisan(teraduk, Vector2.zero).rectTransform;
        const float melebar = 0.3f;
        for (float t = 0f; t < melebar; t += Time.deltaTime)
        {
            adonan.localScale = Vector3.one * Mathf.SmoothStep(0.3f, 1f, t / melebar);
            yield return null;
        }
        adonan.localScale = Vector3.one;
        foreach (var w in isian.Distinct())
        {
            int n = isian.Count(x => x == w);
            if (w.jedaTabur > 0f && w.potongan.Length > 0) TaburDiAdonan(w, Mathf.Min(n, 14));   // sosis tampil sebanyak yang dimasukkan
            else Lapisan(w.spriteBintik, Vector2.zero);
        }
        yield return new WaitForSeconds(0.3f);

        // lipat setengah polos + potongan bahan yang sebenarnya di dua celah kuning
        HapusLapisan();
        DataSuara.Putar(Suara.Lipat);
        img.sprite = lipatSetengah;
        IsiCelah(CelahAtas);
        IsiCelah(CelahBawah);
        yield return new WaitForSeconds(data.durasiLipat * 0.5f);
        HapusLapisan();   // lipat penuh menutup celahnya
        img.sprite = lipatMentah;
        yield return new WaitForSeconds(data.durasiLipat * 0.5f);
        Keadaan = Status.Lipat;
    }

    // Celah isian kuning yang terlihat di gambar lipat setengah (relatif lebar martabak, titik tengah = 0).
    const float CelahAtas = 0.275f, CelahBawah = -0.267f, LebarCelah = 0.19f, PotonganPerCelah = 7;

    // Ukuran potongan di kanvas 640 dijadikan relatif lebar martabak.
    static float SkalaPotongan(WadahBahan w, Sprite s, float kali) => s.rect.width / 640f * w.skalaPotongan * kali;

    void TaburDiAdonan(WadahBahan w, int jumlah)
    {
        for (int i = 0; i < jumlah; i++)
        {
            var s = w.potongan[Random.Range(0, w.potongan.Length)];
            var p = Random.insideUnitCircle;
            var l = Lapisan(s, new Vector2(p.x * 0.13f, p.y * 0.085f) * rt.rect.width, SkalaPotongan(w, s, 1.25f));   // dalam genangan adonan
            l.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        }
    }

    // Potongan tiap bahan berjajar acak di satu celah, jumlahnya sebanding banyak porsi (minimal 1 per bahan).
    void IsiCelah(float y)
    {
        var daftar = new List<WadahBahan>();
        foreach (var w in isian.Distinct())
        {
            if (w.potongan.Length == 0) continue;
            int n = Mathf.Clamp(Mathf.RoundToInt(PotonganPerCelah * isian.Count(x => x == w) / (float)isian.Count), 1, (int)PotonganPerCelah);
            for (int i = 0; i < n; i++) daftar.Add(w);
        }
        for (int i = daftar.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (daftar[i], daftar[j]) = (daftar[j], daftar[i]); }

        for (int i = 0; i < daftar.Count; i++)
        {
            var w = daftar[i];
            var s = w.potongan[Random.Range(0, w.potongan.Length)];
            float x = Mathf.Lerp(-LebarCelah, LebarCelah, (i + 0.5f) / daftar.Count) + Random.Range(-0.015f, 0.015f);
            var l = Lapisan(s, new Vector2(x, y + Random.Range(-0.01f, 0.01f)) * rt.rect.width, SkalaPotongan(w, s, Random.Range(0.9f, 1.1f)));
            l.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        }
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
