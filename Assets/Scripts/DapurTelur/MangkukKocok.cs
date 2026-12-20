using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Mangkuk kocok: bahan & telur dimasukkan ke sini sebagai gumpalan. Ketuk mangkuk (atau pengocok) = LayarKocok terbuka,
// gumpalan digosok di sana sampai pecah semua; layar menutup sendiri lalu mangkuk miring di atas kulit dan adonan tertuang.
[RequireComponent(typeof(Image))]
public class MangkukKocok : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    class Gumpalan { public Image img; public float sisa, awal, sudut; }

    [SerializeField] DataDapurTelur data;
    [Tooltip("Tempat kulit di talenan (anak = MartabakTelur).")]
    [SerializeField] RectTransform areaKulit;
    [Tooltip("Kosong, telur baru masuk, setengah teraduk, rata.")]
    [SerializeField] Sprite[] spriteTahap;
    [Tooltip("Wadah gambar gumpalan: anak mangkuk, jangkar tengah, seukuran mangkuk. Dipinjam LayarKocok selama mengocok.")]
    [SerializeField] RectTransform wadahGumpalan;
    [SerializeField] LayarKocok layar;

    [Header("Gosok")]
    [SerializeField] Sprite[] framePecah;
    [Tooltip("Jangkauan gosokan dari kepala pengocok, relatif lebar mangkuk.")]
    [SerializeField, Range(0.05f, 0.5f)] float radiusGosok = 0.18f;

    [Header("Tuang")]
    [Tooltip("Aliran adonan; saudara mangkuk (tidak ikut miring).")]
    [SerializeField] Image aliran;
    [SerializeField] Sprite[] frameAliran;

    readonly List<Gumpalan> gumpalan = new List<Gumpalan>();
    readonly List<WadahBahan> isian = new List<WadahBahan>();
    readonly List<JenisBahan> telur = new List<JenisBahan>();
    Image img;
    RectTransform rt;
    bool sibuk;
    WadahBahan tabur;   // bahan yang sedang ditabur (klik ditahan)
    Vector2 posTabur;
    float sisaJedaTabur;

    int Jumlah => isian.Count + telur.Count;
    public bool Rata => Jumlah > 0 && gumpalan.Count == 0;
    public Sprite Gambar => img.sprite;
    public int SisaGumpalan => gumpalan.Count;
    public int JumlahTelur => telur.Count;
    public int JumlahIsian => isian.Count;
    public int JumlahBahan(JenisBahan j) => isian.Count(w => w.jenis == j);
    public bool BisaDiisi => !sibuk && !Rata;
    public RectTransform WadahGumpalan => wadahGumpalan;

    void Awake()
    {
        img = GetComponent<Image>();
        rt = (RectTransform)transform;
        if (GetComponent<MeteranTakaran>() == null) gameObject.AddComponent<MeteranTakaran>();   // takaran isian, sama seperti topping manis
        AturTahap();
    }

    public void OnPointerClick(PointerEventData e)
    {
        var p = PeganganDapur.I;
        if (e.button != PointerEventData.InputButton.Left || sibuk || p == null) return;
        if (p.Kosong) Kocok();   // bahan sudah masuk saat ditekan (OnPointerDown)
    }

    // Bahan masuk begitu ditekan; bahan tabur (jedaTabur > 0) terus bertambah selama ditahan, mengikuti seretan.
    public void OnPointerDown(PointerEventData e)
    {
        var p = PeganganDapur.I;
        if (e.button != PointerEventData.InputButton.Left || sibuk || p == null || p.Bahan == null) return;
        var w = p.Bahan;   // bahan tetap terpegang, jadi bisa ditaruh lagi
        if (!Masukkan(w, e.position) || w.jedaTabur <= 0f) return;
        tabur = w;
        posTabur = e.position;
        sisaJedaTabur = w.jedaTabur * 3f;   // jeda awal lebih lama supaya ketuk sekali tetap = satu biji
    }

    public void OnDrag(PointerEventData e) => posTabur = e.position;

    public void OnPointerUp(PointerEventData e) => tabur = null;

    void Update()
    {
        if (tabur == null) return;
        sisaJedaTabur -= Time.deltaTime;
        if (sisaJedaTabur > 0f) return;
        sisaJedaTabur += tabur.jedaTabur;
        if (PeganganDapur.I.Bahan != tabur || !Masukkan(tabur, posTabur, 0.06f)) tabur = null;
    }

    // Dari ketuk mangkuk atau pengocok di meja. Bahan yang masih dipegang dilepas dulu.
    public void Kocok()
    {
        var p = PeganganDapur.I;
        if (sibuk || p.Martabak != null || p.Pisau != null) return;
        if (Jumlah == 0) { PesanDapur.Tampil("Masukkan telur & isian ke mangkuk"); return; }
        if (Rata) { Tuang(); return; }   // sudah dikocok, tadi kulitnya belum siap
        if (telur.Count == 0) { PesanDapur.Tampil("Pecahkan telur dulu"); return; }
        p.Lepas();
        layar.Buka(this);
    }

    // acak = geseran acak (relatif lebar mangkuk) supaya taburan di satu titik tidak bertumpuk persis
    bool Masukkan(WadahBahan w, Vector2 layarPos, float acak = 0f)
    {
        if (w.Telur && telur.Count >= data.telurMaks) { PesanDapur.Tampil("Telurnya sudah cukup"); return false; }
        if (!DataPemain.Belanja(data.HargaBahan(w.jenis))) { PesanDapur.Tampil("Uang tidak cukup"); return false; }
        DataSuara.Putar(w.Telur ? Suara.TelurPecah : Suara.BahanMasukMangkuk);

        var pos = KeLokal(layarPos, 0.22f) + Random.insideUnitCircle * rt.rect.width * acak;
        var go = new GameObject(w.spriteIsian.name, typeof(RectTransform), typeof(Image));
        var g = new Gumpalan { img = go.GetComponent<Image>(), sisa = w.kekuatanGumpalan, awal = w.kekuatanGumpalan,
            sudut = w.Telur ? 0f : Random.Range(0f, 360f) };   // taruhan yang sama tidak tampak kembar
        var grt = g.img.rectTransform;
        grt.SetParent(wadahGumpalan, false);
        grt.sizeDelta = rt.rect.size * w.skalaIsian;
        grt.anchoredPosition = pos;
        grt.localRotation = Quaternion.Euler(0f, 0f, g.sudut);
        g.img.sprite = w.spriteIsian;
        g.img.preserveAspect = true;
        g.img.raycastTarget = false;
        if (w.frameMasuk.Length > 0) StartCoroutine(Putar(g.img, w.frameMasuk, data.durasiPecah, false));
        gumpalan.Add(g);
        if (w.Telur) telur.Add(w.jenis);
        else isian.Add(w);
        AturTahap();
        StartCoroutine(Jatuh(grt));
        return true;
    }

    // Gumpalan baru jatuh ke mangkuk: membesar melewati ukuran lalu mengendap, mangkuk sedikit tertekan.
    IEnumerator Jatuh(RectTransform g)
    {
        const float lama = 0.18f;
        for (float t = 0f; t < lama && g; t += Time.deltaTime)
        {
            float k = t / lama;
            g.localScale = Vector3.one * Mathf.LerpUnclamped(1.35f, 1f, 1f - (1f - k) * (1f - k));
            rt.localScale = new Vector3(1f + 0.04f * (1f - k), 1f - 0.04f * (1f - k), 1f);
            yield return null;
        }
        if (g) g.localScale = Vector3.one;
        if (!sibuk) rt.localScale = Vector3.one;
    }

    // Gosokan sejauh jarak (relatif lebar mangkuk) di pos (koordinat wadahGumpalan). True = semua gumpalan sudah pecah.
    public bool Gosok(Vector2 pos, float jarak)
    {
        float jangkau = rt.rect.width * radiusGosok;
        for (int i = gumpalan.Count - 1; i >= 0; i--)
        {
            var g = gumpalan[i];
            var grt = g.img.rectTransform;
            if ((grt.anchoredPosition - pos).magnitude > jangkau) continue;
            g.sisa -= jarak / data.gosokPerGumpalan;
            grt.localScale = Vector3.one * (0.5f + 0.5f * Mathf.Max(g.sisa / g.awal, 0f));
            grt.localRotation = Quaternion.Euler(0f, 0f, g.sudut + Mathf.Sin(Time.time * 50f) * 10f);
            if (g.sisa <= 0f) Pecah(i);
        }
        return Rata;
    }

    void Pecah(int i)
    {
        var g = gumpalan[i];
        gumpalan.RemoveAt(i);
        var efek = Instantiate(g.img, wadahGumpalan);
        efek.rectTransform.localScale = Vector3.one;
        efek.rectTransform.localRotation = Quaternion.identity;
        efek.rectTransform.sizeDelta = rt.rect.size * 0.5f;
        Destroy(g.img.gameObject);
        StartCoroutine(Putar(efek, framePecah, 0.25f, true));
        AturTahap();
    }

    void AturTahap()
    {
        float f = Jumlah == 0 ? 0f : 1f - gumpalan.Count / (float)Jumlah;
        img.sprite = spriteTahap[f <= 0f ? 0 : f < 0.5f ? 1 : f < 1f ? 2 : 3];
    }

    public void Tuang()
    {
        DataSuara.Putar(Suara.Tuang);
        if (!Rata) return;
        var m = areaKulit.GetComponentInChildren<MartabakTelur>();
        if (m == null) { PesanDapur.Tampil("Adonan siap! Ambil kulit dulu, lalu ketuk mangkuk"); return; }
        if (m.Keadaan == MartabakTelur.Status.Melebar) { PesanDapur.Tampil("Tunggu kulitnya melebar"); return; }
        if (m.Keadaan != MartabakTelur.Status.SiapIsi) { PesanDapur.Tampil("Kulit sudah terisi"); return; }
        StartCoroutine(Menuang(m));
    }

    // Mangkuk terbang ke atas kanan kulit, miring, adonan mengalir ke tengah kulit, lalu kembali.
    IEnumerator Menuang(MartabakTelur m)
    {
        sibuk = true;
        Vector3 asal = rt.position;
        int urutan = rt.GetSiblingIndex();
        rt.SetAsLastSibling();
        var kulit = (RectTransform)m.transform;
        float lebar = rt.rect.width * rt.lossyScale.x;
        Vector3 tujuan = kulit.position + new Vector3(lebar * 0.45f, lebar * 0.8f, 0f);   // cukup tinggi supaya aliran terlihat jatuh

        yield return Gerak(asal, tujuan, 0f, 35f);

        var art = aliran.rectTransform;
        Vector3 bibir = rt.TransformPoint(new Vector2(-rt.rect.width * 0.42f, 0f));
        float tinggi = (bibir.y - kulit.position.y) / art.lossyScale.y;
        art.position = bibir;
        art.sizeDelta = new Vector2(tinggi, tinggi);   // gambar aliran persegi, aliran dari tengah atas ke bawah
        art.SetAsLastSibling();
        rt.SetAsLastSibling();
        yield return Putar(aliran, frameAliran, 0.4f, false);
        m.TerimaTuangan(isian.ToList(), telur);
        isian.Clear();
        telur.Clear();
        AturTahap();
        aliran.gameObject.SetActive(false);

        yield return Gerak(tujuan, asal, 35f, 0f);
        rt.SetSiblingIndex(urutan);
        sibuk = false;
    }

    IEnumerator Gerak(Vector3 dari, Vector3 ke, float sudutDari, float sudutKe)
    {
        const float lama = 0.25f;
        for (float t = 0f; t < lama; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / lama);
            rt.position = Vector3.Lerp(dari, ke, k);
            rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(sudutDari, sudutKe, k));
            yield return null;
        }
        rt.position = ke;
        rt.localRotation = Quaternion.Euler(0f, 0f, sudutKe);
    }

    // Memutar deretan sprite sekali; hapus = objeknya dibuang di akhir (efek pecah).
    static IEnumerator Putar(Image l, Sprite[] frame, float lama, bool hapus)
    {
        l.gameObject.SetActive(true);
        var jeda = new WaitForSeconds(lama / frame.Length);
        foreach (var f in frame)
        {
            if (!l) yield break;   // gumpalan sudah pecah sebelum animasi masuknya selesai
            l.sprite = f;
            yield return jeda;
        }
        if (hapus && l) Destroy(l.gameObject);
    }

    // Titik layar -> koordinat wadahGumpalan (satuan mangkuk kecil, di mana pun wadahnya sedang dipinjam),
    // dibatasi lingkaran relatif lebar mangkuk supaya tetap di dalam.
    public Vector2 KeLokal(Vector2 layarPos, float batas)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(wadahGumpalan, layarPos, null, out var p);
        float r = rt.rect.width * batas;
        return p.magnitude > r ? p.normalized * r : p;
    }

    public float Lebar => rt.rect.width;
}
