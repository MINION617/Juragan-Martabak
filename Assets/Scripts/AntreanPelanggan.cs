using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

// Pelanggan datang selama warung buka sampai slot penuh. Ketuk pelanggan = pilih pesanan yang dibuat dulu (disorot).
// Mengatur tombol aksi di kasir depan:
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
    static void ResetStatic() { I = null; sudahDiberiTahuPilih = false; }
    static bool sudahDiberiTahuPilih;

    Pelanggan[] isi;
    float tunggu;

    void Awake()
    {
        I = this;
        isi = new Pelanggan[slot.Length];
        tunggu = GameModeManager.IsRushMode ? Mathf.Min(data.jedaPertama, data.jedaDatangRush.x) : data.jedaPertama;
        if (labelTombolBuat == null && tombolBuat != null)
        {
            labelTombolBuat = tombolBuat.GetComponentInChildren<TMP_Text>(true);
        }
    }

    void OnDestroy() { if (I == this) I = null; }

    public bool AdaPelanggan => isi.Any(p => p != null);

    // Panel developer: pelanggan berikutnya datang sekarang (kalau ada slot kosong & warung buka).
    public void DatangkanSekarang() => tunggu = 0f;

    // Pelanggan yang masih menunggu, urut kedatangan.
    public IEnumerable<Pelanggan> Antre => isi.Where(p => p != null && p.Menunggu).OrderBy(p => p.Datang);

    // Pelanggan yang dipilih pemain (ketuk pelanggan di meja depan) untuk dibuatkan lebih dulu.
    public Pelanggan Dipilih { get; private set; }

    static bool BisaDibuat(Pelanggan p) => p != null && p.Menunggu && !p.SudahDibuatkan && p.Pesanan != null;

    // Pesanan yang dibuat berikutnya: pilihan pemain, atau pelanggan paling awal yang belum dibuatkan.
    public Pelanggan PelangganDibuat => BisaDibuat(Dipilih) ? Dipilih : CariBerikutnya(null);
    public Pesanan PesananDibuat => PelangganDibuat != null ? PelangganDibuat.Pesanan : null;

    // Pelanggan yang pesanannya sedang dikerjakan di dapur jenis ini (untuk kertas pesanan & garis potong).
    public Pelanggan PelangganUntukDapur(JenisMartabak jenisDapur)
    {
        var aktif = Stasiun.I != null ? Stasiun.I.PelangganAktif : null;
        if (BisaDibuat(aktif) && aktif.Pesanan.jenis == jenisDapur) return aktif;
        if (BisaDibuat(Dipilih) && Dipilih.Pesanan.jenis == jenisDapur) return Dipilih;
        return CariBerikutnya(jenisDapur);
    }

    public bool Pilih(Pelanggan p)
    {
        if (!BisaDibuat(p)) return false;
        Dipilih = p;
        return true;
    }

    // Dipanggil KotakSiap sebelum kotak baru masuk: kotak itu milik pelanggan yang sedang dibuatkan.
    public void CatatKotakDibuat(JenisMartabak jenis)
    {
        var p = PelangganUntukDapur(jenis);
        if (BisaDibuat(p) && p.Pesanan.jenis == jenis) p.SudahDibuatkan = true;
    }

    // Kotak bisa diserahkan ke pelanggan lain: bila tanda "sudah dibuatkan" lebih banyak dari kotak sejenis di meja,
    // pelanggan bertanda yang datang paling akhir dibuatkan lagi.
    void RapikanTanda()
    {
        foreach (JenisMartabak j in new[] { JenisMartabak.Telur, JenisMartabak.Manis })
        {
            var bertanda = Antre.Where(p => p.SudahDibuatkan && p.Pesanan != null && p.Pesanan.jenis == j).ToList();
            int lebih = bertanda.Count - KotakSiap.Daftar.Count(k => k.jenis == j);
            for (int i = 0; i < lebih; i++) bertanda[bertanda.Count - 1 - i].SudahDibuatkan = false;
        }
    }

    // Urut kedatangan, lewati yang sudah dibuatkan; kotak sejenis yang belum bertuan (mis. pemiliknya kabur)
    // dianggap untuk pelanggan paling awal.
    Pelanggan CariBerikutnya(JenisMartabak? jenis)
    {
        var antre = Antre.Where(p => p.Pesanan != null).ToList();
        int sediaTelur = KotakSiap.Daftar.Count(k => k.jenis == JenisMartabak.Telur)
                         - antre.Count(p => p.SudahDibuatkan && p.Pesanan.jenis == JenisMartabak.Telur);
        int sediaManis = KotakSiap.Daftar.Count(k => k.jenis == JenisMartabak.Manis)
                         - antre.Count(p => p.SudahDibuatkan && p.Pesanan.jenis == JenisMartabak.Manis);

        foreach (var p in antre)
        {
            if (p.SudahDibuatkan) continue;
            bool manis = p.Pesanan.jenis == JenisMartabak.Manis;
            if (manis && sediaManis > 0) { sediaManis--; continue; }
            if (!manis && sediaTelur > 0) { sediaTelur--; continue; }
            if (jenis == null || p.Pesanan.jenis == jenis) return p;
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
            var jeda = GameModeManager.IsRushMode ? data.jedaDatangRush : data.jedaDatang;   // Rush: datang terus dengan cepat
            tunggu = Random.Range(jeda.x, jeda.y);
        }

        RapikanTanda();
        var dibuat = PelangganDibuat;
        var pesananAktif = dibuat != null ? dibuat.Pesanan : null;
        bool diMeja = Stasiun.I == null || !Stasiun.I.DiDapur;
        foreach (var p in isi) if (p != null) p.Sorot(diMeja && p == dibuat && Antre.Count() > 1);
        if (diMeja && !sudahDiberiTahuPilih && Antre.Count(BisaDibuat) > 1)
        {
            sudahDiberiTahuPilih = true;
            PesanDapur.Tampil("Ketuk pelanggan untuk memilih pesanan yang dibuat dulu");
        }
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
