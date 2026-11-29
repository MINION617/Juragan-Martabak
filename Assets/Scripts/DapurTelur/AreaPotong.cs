using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Tempat memotong di meja kecil. Martabak yang sudah digoreng ditaruh di sini, muncul garis bantu sesuai jumlah potongan,
// lalu pemain memegang pisau, menekan dan menyeret: seretan pertama ke atas/bawah = sayatan vertikal, ke samping = horizontal.
// Sesudah itu garis pratinjau mengikuti pisau; saat dilepas martabak langsung terpotong di posisi garis itu.
[RequireComponent(typeof(Image))]
public class AreaPotong : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] DataDapurTelur data;
    [SerializeField] Sprite sayatanVertikal, sayatanHorizontal, garisVertikal, garisHorizontal;
    [Tooltip("Martabak di sini diperbesar supaya mudah dipotong.")]
    [SerializeField, Min(0.5f)] float skalaMartabak = 1.4f;
    [Tooltip("Seretan minimal untuk menentukan arah, relatif terhadap lebar martabak.")]
    [SerializeField, Range(0.01f, 0.5f)] float arahMinimal = 0.05f;

    RectTransform garisBantu;
    readonly List<(bool vertikal, float posisi, GameObject garis)> daftarGaris = new List<(bool, float, GameObject)>();
    ScrollRect geser;
    Vector2 awalGesek;
    bool memotong;
    int arahTerkunci;   // 0 = belum terbaca, 1 = vertikal, 2 = horizontal
    Image pratinjau;

    MartabakTelur Isi => GetComponentInChildren<MartabakTelur>();

    void Awake() => geser = GetComponentInParent<ScrollRect>();

    void Update()
    {
        if (garisBantu != null && Isi == null)
        {
            Destroy(garisBantu.gameObject);
            garisBantu = null;
        }
    }

    public void OnPointerClick(PointerEventData e)
    {
        var p = PeganganDapur.I;
        if (e.button != PointerEventData.InputButton.Left || p == null || p.Martabak == null) return;
        if (Isi != null) { PesanDapur.Tampil("Masih ada martabak di sini"); return; }
        if (p.Martabak.Masak <= 0f) { PesanDapur.Tampil("Goreng dulu"); return; }
        var m = p.Martabak;
        p.TaruhMartabak(transform);
        m.transform.localScale = Vector3.one * skalaMartabak;
        BuatGarisBantu(((RectTransform)m.transform).rect.width * skalaMartabak);
    }

    void BuatGarisBantu(float lebar)
    {
        garisBantu = new GameObject("GarisBantu", typeof(RectTransform)).GetComponent<RectTransform>();
        garisBantu.SetParent(transform, false);
        daftarGaris.Clear();
        var pesanan = AntreanPelanggan.I != null ? AntreanPelanggan.I.PesananDibuat : null;
        int jumlahPotong = pesanan != null ? pesanan.potong : data.jumlahPotong;   // tanpa pesanan: angka bawaan data
        int vertikal = Mathf.Max(1, jumlahPotong / 2 - 1);   // 4 = 1+1, 6 = 2+1, 8 = 3+1
        var bidang = MartabakTelur.BidangAtas;
        for (int i = 1; i <= vertikal; i++) Garis(garisVertikal, true, bidang.xMin + bidang.width * i / (vertikal + 1), lebar);
        Garis(garisHorizontal, false, bidang.center.y, lebar);
    }

    void Garis(Sprite sprite, bool vertikal, float posisi, float lebar)
    {
        var img = new GameObject(sprite.name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        img.rectTransform.SetParent(garisBantu, false);
        img.sprite = sprite;
        img.raycastTarget = false;
        MartabakTelur.AturGaris(img.rectTransform, sprite, vertikal, posisi, lebar);
        daftarGaris.Add((vertikal, posisi, img.gameObject));
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (PeganganDapur.I.Pisau == null || Isi == null)
        {
            // bukan memotong: serahkan ke penggeser dapur seperti biasa
            if (geser == null) return;
            e.pointerDrag = geser.gameObject;
            geser.OnInitializePotentialDrag(e);
            geser.OnBeginDrag(e);
            return;
        }
        memotong = true;
        arahTerkunci = 0;
        awalGesek = e.pressPosition;
    }

    // Selama diseret: garis pratinjau mengikuti pisau.
    public void OnDrag(PointerEventData e)
    {
        if (!memotong) return;
        var m = Isi;
        bool vertikal = false;
        float posisi = 0f;
        if (m == null || !Arahkan(m, e.position, out vertikal, out posisi))
        {
            if (pratinjau != null) pratinjau.gameObject.SetActive(false);
            return;
        }
        if (pratinjau == null)
        {
            pratinjau = new GameObject("PratinjauSayatan", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            pratinjau.raycastTarget = false;
            pratinjau.color = new Color(1f, 1f, 1f, 0.5f);
        }
        pratinjau.rectTransform.SetParent(m.transform, false);
        pratinjau.rectTransform.SetAsLastSibling();
        pratinjau.sprite = vertikal ? sayatanVertikal : sayatanHorizontal;
        MartabakTelur.AturGaris(pratinjau.rectTransform, pratinjau.sprite, vertikal, posisi, ((RectTransform)m.transform).rect.width);
        pratinjau.gameObject.SetActive(true);
    }

    // Dilepas: langsung terpotong sepanjang martabak di posisi garis terakhir.
    public void OnEndDrag(PointerEventData e)
    {
        if (!memotong) return;
        memotong = false;
        if (pratinjau != null) { Destroy(pratinjau.gameObject); pratinjau = null; }
        var m = Isi;
        if (m == null || !Arahkan(m, e.position, out bool vertikal, out float posisi)) return;
        if (!m.Sayat(vertikal, posisi, vertikal ? sayatanVertikal : sayatanHorizontal)) return;
        foreach (var g in daftarGaris)   // garis bantu yang sudah terpotong di dekatnya disembunyikan supaya sayatannya terlihat
            if (g.vertikal == vertikal && Mathf.Abs(g.posisi - posisi) < 0.06f) g.garis.SetActive(false);
    }

    // Arah dikunci dari seretan pertama (lebih tegak = vertikal, lebih mendatar = horizontal); sesudah itu garis mengikuti
    // posisi pisau. Gagal kalau arah belum terbaca atau pisau di luar permukaan martabak (lepas di luar = batal).
    bool Arahkan(MartabakTelur m, Vector2 posisiLayar, out bool vertikal, out float posisi)
    {
        var mrt = (RectTransform)m.transform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(mrt, awalGesek, null, out var a);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(mrt, posisiLayar, null, out var b);
        float lebar = mrt.rect.width;
        if (arahTerkunci == 0 && (b - a).magnitude / lebar >= arahMinimal)
            arahTerkunci = Mathf.Abs(b.y - a.y) > Mathf.Abs(b.x - a.x) ? 1 : 2;
        vertikal = arahTerkunci == 1;
        posisi = (vertikal ? b.x : b.y) / lebar;
        var bidang = MartabakTelur.BidangAtas;
        bool diLuar = vertikal ? posisi <= bidang.xMin || posisi >= bidang.xMax : posisi <= bidang.yMin || posisi >= bidang.yMax;
        return arahTerkunci != 0 && !diLuar;
    }
}
