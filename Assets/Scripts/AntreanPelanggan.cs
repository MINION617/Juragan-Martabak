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
    static void ResetStatic() { I = null; sudahDiberiTahuPilih = false; Ditahan = false; }
    static bool sudahDiberiTahuPilih;

    // Tutorial Abah: pelanggan acak tidak datang (pelanggan pertama didatangkan tutorial lewat DatangkanKhusus).
    public static bool Ditahan;
    public DataPesanan Data => data;

    Pelanggan[] isi;
    float tunggu;
    DataPelanggan terakhir;   // tokoh yang datang terakhir: tidak datang lagi berturut-turut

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

    // Mode Bebas: ramainya ikut jam. Pagi & menjelang tutup santai (satu-satu, ngobrol), siang normal (maks 2),
    // sore-malam jam sibuk (seperti Rush).
    public enum FaseBebas { Santai, Normal, Sibuk }
    public FaseBebas Fase
    {
        get
        {
            float h = jam.GameHour;
            return h >= 16f && h < 20f ? FaseBebas.Sibuk : h >= 12f && h < 16f ? FaseBebas.Normal : FaseBebas.Santai;
        }
    }
    FaseBebas faseTadi = FaseBebas.Santai;

    void Update()
    {
        bool bebas = GameModeManager.IsBebasMode;
        var fase = bebas ? Fase : FaseBebas.Santai;
        if (bebas && fase != faseTadi)
        {
            faseTadi = fase;
            PesanDapur.Tampil(fase == FaseBebas.Sibuk ? "Jam sibuk! Pelanggan datang barengan"
                            : fase == FaseBebas.Normal ? "Siang mulai ramai" : "Pelanggan mulai sepi");
        }
        bool rush = GameModeManager.IsRushMode || fase == FaseBebas.Sibuk;
        if (!Ditahan)
        {
            // Jeda hanya berjalan selama masih ada tempat, jadi pelanggan baru tidak langsung mengisi tempat yang baru kosong.
            // Santai: jeda baru dihitung setelah meja kosong, jadi pelanggan datang satu per satu tanpa menumpuk.
            int kosong = SlotKosong(rush, fase == FaseBebas.Normal);
            if (kosong >= 0 && (rush || fase == FaseBebas.Normal || !AdaPelanggan)) tunggu -= Time.deltaTime;
            if (tunggu <= 0f && kosong >= 0 && jam.IsOpen)
            {
                Datangkan(kosong);
                // Rush: datang terus, makin cepat tiap hari; Bebas jam sibuk setara Rush Hari 10
                var jeda = !rush ? data.jedaDatangSantai : data.JedaRush(GameModeManager.IsRushMode ? GameModeManager.HariRush : DataPemain.HariCerita);
                tunggu = Random.Range(jeda.x, jeda.y);
            }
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

    // Rush: slot kosong pertama (maks 2 pelanggan di Rush Hari awal, lalu data.maksPelanggan).
    // Santai: maks data.maksPelangganSantai, mulai dari slot tengah.
    int SlotKosong(bool rush, bool normal = false)
    {
        int maks = normal ? data.maksPelangganRushAwal
            : !rush ? data.maksPelangganSantai
            : GameModeManager.IsBebasMode ? data.maksPelanggan
            : GameModeManager.HariRush < data.hariRushMaksPenuh ? data.maksPelangganRushAwal : data.maksPelanggan;
        if (isi.Count(p => p != null) >= Mathf.Min(maks, isi.Length)) return -1;
        if (rush) return System.Array.IndexOf(isi, null);
        int tengah = isi.Length / 2;
        if (isi[tengah] == null) return tengah;
        return System.Array.IndexOf(isi, null);
    }

    // Tutorial: pelanggan tertentu dengan pesanan tertentu (slot tengah bila kosong).
    public Pelanggan DatangkanKhusus(DataPelanggan t, Pesanan pesanan)
    {
        int i = SlotKosong(false);
        if (i < 0) i = System.Array.IndexOf(isi, null);
        if (i < 0 || pesanan == null) return null;
        if (t == null) t = tokoh[Random.Range(0, tokoh.Length)];
        var p = Instantiate(prefab, slot[i], false);
        isi[i] = p;
        p.Mulai(pesanan, data, t, pergi => isi[i] = null);
        return p;
    }

    void Datangkan(int i)
    {
        // tokoh yang sedang ada di meja tidak muncul dua kali
        var pilihan = tokoh.Where(t => t != terakhir && !isi.Any(p => p != null && p.Tokoh == t)).ToArray();
        if (pilihan.Length == 0) pilihan = tokoh;
        bool bebas = GameModeManager.IsBebasMode;
        bool cerita = !GameModeManager.IsRushMode && (!bebas || Fase == FaseBebas.Santai);   // Bebas: ngobrol hanya di jam santai
        // mode cerita: tokoh event hari ini (belum dilihat) datang lebih dulu, ceritanya jadi obrolan sebelum pesan
        var ev = cerita && !bebas ? DataCerita.Semua.FirstOrDefault(c => c.hari == DataPemain.HariIni && c.tokoh != null
                                                               && !DataPemain.CeritaTerbuka(c.id) && !isi.Any(p => p != null && p.Tokoh == c.tokoh)) : null;
        var t = ev != null ? ev.tokoh : pilihan[Random.Range(0, pilihan.Length)];
        terakhir = t;
        var p = Instantiate(prefab, slot[i], false);
        isi[i] = p;
        var khusus = Pesanan.AcakTema(data, jam.GameHour);
        if (khusus != null) PesanDapur.Tampil($"Pesanan khusus! Bonus Rp {HudUang.FormatAngka(khusus.bonusTema)} kalau pas");
        p.Mulai(khusus ?? Pesanan.Acak(data), data, t, pergi => isi[i] = null, cerita, ev);
    }
}
