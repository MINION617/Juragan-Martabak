using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

// Pelanggan datang selama warung buka sampai slot penuh. Mengatur tombol aksi di kasir depan:
// - "Buat Martabak Telur" jika pesanan aktif adalah Martabak Telur -> membuka Dapur Telur.
// - "Buat Martabak Manis" jika pesanan aktif adalah Martabak Manis -> membuka Dapur Manis.
public class AntreanPelanggan : MonoBehaviour
{
    [SerializeField] DataPesanan data;
    [SerializeField] GameClock jam;
    [SerializeField] Pelanggan prefab;
    [SerializeField] RectTransform[] slot;
    [SerializeField] DataPelanggan[] tokoh;
    [SerializeField] GameObject tombolBuat;
    [SerializeField] TMP_Text labelTombolBuat;

    public static AntreanPelanggan I { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => I = null;

    Pelanggan[] isi;
    float tunggu;

    void Awake()
    {
        I = this;
        isi = new Pelanggan[slot.Length];
        tunggu = data.jedaPertama;
        if (labelTombolBuat == null && tombolBuat != null)
        {
            labelTombolBuat = tombolBuat.GetComponentInChildren<TMP_Text>(true);
        }
    }

    void OnDestroy() { if (I == this) I = null; }

    public bool AdaPelanggan => isi.Any(p => p != null);

    // Pelanggan yang masih menunggu, urut kedatangan.
    public IEnumerable<Pelanggan> Antre => isi.Where(p => p != null && p.Menunggu).OrderBy(p => p.Datang);

    // Pelanggan menunggu paling awal yang belum memiliki kotak siap sejenis di meja depan.
    public Pelanggan PelangganDibuat => CariPelangganBelumAdaKotak();
    public Pesanan PesananDibuat => PelangganDibuat != null ? PelangganDibuat.Pesanan : null;

    public Pelanggan PelangganUntukDapur(JenisMartabak jenisDapur)
    {
        if (Stasiun.I != null && Stasiun.I.PelangganAktif != null
            && Stasiun.I.PelangganAktif.Menunggu
            && Stasiun.I.PelangganAktif.Pesanan != null
            && Stasiun.I.PelangganAktif.Pesanan.jenis == jenisDapur)
        {
            return Stasiun.I.PelangganAktif;
        }

        int sedia = KotakSiap.Daftar.Count(k => k.jenis == jenisDapur);
        foreach (var p in Antre)
        {
            if (p.Pesanan != null && p.Pesanan.jenis == jenisDapur)
            {
                if (sedia > 0) { sedia--; continue; }
                return p;
            }
        }

        return Antre.FirstOrDefault(p => p.Pesanan != null && p.Pesanan.jenis == jenisDapur) ?? PelangganDibuat;
    }

    Pelanggan CariPelangganBelumAdaKotak()
    {
        int sediaTelur = KotakSiap.Daftar.Count(k => k.jenis == JenisMartabak.Telur);
        int sediaManis = KotakSiap.Daftar.Count(k => k.jenis == JenisMartabak.Manis);

        foreach (var p in Antre)
        {
            if (p.Pesanan != null && p.Pesanan.jenis == JenisMartabak.Manis)
            {
                if (sediaManis > 0) { sediaManis--; continue; }
                return p;
            }
            else
            {
                if (sediaTelur > 0) { sediaTelur--; continue; }
                return p;
            }
        }
        return null;
    }

    void Update()
    {
        tunggu -= Time.deltaTime;
        int kosong = System.Array.IndexOf(isi, null);
        if (tunggu <= 0f && kosong >= 0 && kosong < data.maksPelanggan && jam.IsOpen)
        {
            Datangkan(kosong);
            tunggu = Random.Range(data.jedaDatang.x, data.jedaDatang.y);
        }

        var pesananAktif = PesananDibuat;
        bool tampilTombol = pesananAktif != null && (Stasiun.I == null || !Stasiun.I.DiDapur);
        if (tombolBuat != null)
        {
            tombolBuat.SetActive(tampilTombol);
            if (tampilTombol && labelTombolBuat != null)
            {
                labelTombolBuat.text = pesananAktif.jenis == JenisMartabak.Manis
                    ? "Buat Martabak Manis"
                    : "Buat Martabak Telur";
            }
        }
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
