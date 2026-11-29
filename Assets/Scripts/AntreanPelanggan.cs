using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Pelanggan datang selama warung buka sampai slot penuh. Mengatur tombol "Buat Martabak Telur"
// (hanya saat ada pesanan yang belum dibuatkan kotak).
public class AntreanPelanggan : MonoBehaviour
{
    [SerializeField] DataPesanan data;
    [SerializeField] GameClock jam;
    [SerializeField] Pelanggan prefab;
    [SerializeField] RectTransform[] slot;
    [SerializeField] DataPelanggan[] tokoh;
    [SerializeField] GameObject tombolBuat;

    public static AntreanPelanggan I { get; private set; }

    Pelanggan[] isi;
    float tunggu;

    void Awake()
    {
        I = this;
        isi = new Pelanggan[slot.Length];
        tunggu = data.jedaPertama;
    }

    void OnDestroy() { if (I == this) I = null; }

    // Pelanggan yang masih menunggu, urut kedatangan.
    public IEnumerable<Pelanggan> Antre => isi.Where(p => p != null && p.Menunggu).OrderBy(p => p.Datang);

    // Yang sedang dibuat di dapur: pelanggan menunggu paling lama yang belum kebagian kotak di meja.
    // shortcut: kotak tidak terikat ke pelanggan tertentu; pemain bebas menyerahkannya ke siapa saja.
    public Pelanggan PelangganDibuat => Antre.Skip(KotakSiap.Daftar.Count).FirstOrDefault();
    public Pesanan PesananDibuat => PelangganDibuat != null ? PelangganDibuat.Pesanan : null;

    void Update()
    {
        tunggu -= Time.deltaTime;
        int kosong = System.Array.IndexOf(isi, null);
        if (tunggu <= 0f && kosong >= 0 && kosong < data.maksPelanggan && jam.IsOpen)
        {
            Datangkan(kosong);
            tunggu = Random.Range(data.jedaDatang.x, data.jedaDatang.y);
        }
        tombolBuat.SetActive(PesananDibuat != null && !Stasiun.I.DiDapur);
    }

    void Datangkan(int i)
    {
        // tokoh yang sedang ada di meja tidak muncul dua kali
        var pilihan = tokoh.Where(t => !isi.Any(p => p != null && p.Tokoh == t)).ToArray();
        if (pilihan.Length == 0) pilihan = tokoh;
        var p = Instantiate(prefab, slot[i], false);
        isi[i] = p;
        p.Mulai(Pesanan.Acak(data), data, pilihan[Random.Range(0, pilihan.Length)], pergi => isi[i] = null);
    }
}
