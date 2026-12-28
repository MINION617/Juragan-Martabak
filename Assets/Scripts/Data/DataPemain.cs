using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Data pemain yang bertahan antar scene, disimpan sebagai satu JSON di PlayerPrefs.
public static class DataPemain
{
    const string KunciSimpan = "JuraganMartabak_Save";
    const int VersiDekor = 1;      // naikkan untuk mengulang SiapkanDekorTerpasang pada semua simpanan
    const int Versi = 2;           // 1 = tahap 1–3 × 10 level; 2 = hari
    public const int HariCerita = 10;  // hari bercerita; sesudahnya hari berlanjut dengan angka hari 10

    [Serializable] struct LevelAlatEntri { public string id; public int level; }
    [Serializable] struct TugasEntri { public string id; public int progres; public bool diklaim; }
#pragma warning disable 0649   // diisi JsonUtility dari simpanan lama
    [Serializable] struct DipakaiEntri { public string slot, id; }
#pragma warning restore 0649
    [Serializable] struct PosisiDekorEntri { public string id; public float x, y, s; }   // s = kali ukuran (0 di simpanan lama = 1)
    [Serializable] struct TrenEntri { public string id; public int sampai; }

    [Serializable]
    class Isi
    {
        public int versi;          // tanpa nilai awal: simpanan lama tidak punya kolom ini -> 0
        public int uang = ModalAwal;
        public int tahap = 1;      // hanya untuk migrasi dari versi 1
        public int hariTerbuka = 1;               // hari terjauh yang boleh dimainkan
        public List<int> bintangHari = new List<int>();   // indeks 0 = hari 1, hasil terbaik
        public List<int> pendapatanHari = new List<int>(); // mode santai: indeks 0 = hari 1, pendapatan main terakhir hari itu
        public int rushTerbuka = 1;                        // Mode Rush: hari terjauh yang terbuka (terpisah dari cerita)
        public List<int> bintangRush = new List<int>();    // Mode Rush: indeks 0 = hari 1, hasil terbaik
        public List<string> itemDimiliki = new List<string>();
        public List<LevelAlatEntri> levelAlat = new List<LevelAlatEntri>();
        public List<string> ceritaTerbuka = new List<string>();
        public List<TugasEntri> tugas = new List<TugasEntri>();
        public List<DipakaiEntri> dipakai = new List<DipakaiEntri>();   // lama (slot BumbuMeja); hanya untuk migrasi ke dekorTerpasang
        public List<PosisiDekorEntri> posisiDekor = new List<PosisiDekorEntri>();   // diatur di scene AturDekorasi
        public List<string> dekorTerpasang = new List<string>();   // dekorasi yang tampil di toko (beli = belum terpasang)
        public int versiDekor;                                      // < VersiDekor = isi ulang dekorTerpasang (lihat SiapkanDekorTerpasang)
        public List<string> kirimanTertunda = new List<string>();   // topping/dekorasi dibeli di Toko, belum diantar Bang Udin
        public int hariDimainkan;                                   // hitungan hari dimainkan (cerita + Rush), untuk masa tren
        public List<TrenEntri> tren = new List<TrenEntri>();        // topping baru dibeli: lebih sering dipesan sampai hari ke-'sampai'
        public string tanggalHarian;                                // tanggal asli (yyyy-MM-dd) terakhir misi harian direset
        public int hariBebas;                                       // Mode Bebas: jumlah hari yang sudah diselesaikan
        public int rekorBebas;                                      // Mode Bebas: pendapatan terbanyak dalam satu hari
    }

    static Isi isi;
    static Isi D { get { if (isi == null) Muat(); return isi; } }

    public static event Action UangBerubah;
    public static event Action DipakaiBerubah;

    // Domain reload dimatikan di project ini, jadi static harus dikosongkan tiap masuk Play.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() { isi = null; UangBerubah = null; DipakaiBerubah = null; hariIni = 0; UangTakTerbatas = false; }

    // Panel developer (F1): belanja tidak memotong uang. Tidak disimpan.
    public static bool UangTakTerbatas;

    // Modal simpanan baru, juga batas bantuan Abah: cukup untuk bahan ±3 pesanan.
    public const int ModalAwal = 50000;

    public static int Uang => D.uang;

    // Awal hari: uang di bawah modal awal ditambah sampai modal awal, supaya pemain tidak macet tanpa uang untuk bahan.
    public static bool TambahModal()
    {
        if (D.uang >= ModalAwal) return false;
        TambahUang(ModalAwal - D.uang);
        return true;
    }

    public static int HariTerbuka => D.hariTerbuka;

    // Hari yang sedang/akan dimainkan. Tidak disimpan; bawaan = hari terjauh. Di Mode Rush = hari Rush yang dipilih
    // (dipakai juga untuk tingkat kesulitan wajan & stok adonan).
    static int hariIni;
    public static int HariIni
    {
        get => GameModeManager.IsRushMode ? GameModeManager.HariRush : GameModeManager.IsBebasMode ? HariCerita
             : hariIni > 0 ? hariIni : HariMain;   // Bebas: kesulitan & menu setara Hari 10
        set => hariIni = Mathf.Clamp(value, 1, D.hariTerbuka);
    }

    // Hari cerita yang dimainkan MAIN!: hari terjauh, atau hari sebelumnya (diulang) selama syarat hari terjauh
    // (DataSyaratHari: Rush selesai + barang dibeli) belum lengkap. Lewat hari 10 tidak ada syarat.
    public static int HariMain => HariTertahan ? D.hariTerbuka - 1 : D.hariTerbuka;

    // true = hari terjauh sudah dicapai, tapi syaratnya belum lengkap.
    public static bool HariTertahan => D.hariTerbuka > 1 && D.hariTerbuka <= HariCerita && !DataSyaratHari.Terpenuhi(D.hariTerbuka);

    // Indeks angka per hari (0 = hari 1); lewat hari 10 memakai angka hari 10.
    public static int IndeksHari(int hari) => Mathf.Clamp(hari, 1, HariCerita) - 1;

    public static void TambahUang(int jumlah)
    {
        D.uang = Mathf.Max(0, D.uang + jumlah);
        Simpan();
        UangBerubah?.Invoke();
    }

    public static bool BisaBayar(int biaya) => biaya >= 0 && (UangTakTerbatas || D.uang >= biaya);

    public static bool Belanja(int biaya)
    {
        if (!BisaBayar(biaya)) { DataSuara.Putar(Suara.UangKurang); return false; }
        if (UangTakTerbatas) return true;
        TambahUang(-biaya);
        return true;
    }

    public static bool PunyaItem(string id) => D.itemDimiliki.Contains(id);

    public static void BeriItem(string id)
    {
        if (PunyaItem(id)) return;
        D.itemDimiliki.Add(id);
        Simpan();
    }

    // Dekorasi yang dipasang di toko. Beli di Toko hanya menambah ke milik; pemasangan lewat scene AturDekorasi
    // (atau tombol Pakai di Toko untuk barang ber-slot). Barang ber-slot sama saling menggantikan.
    public static bool DekorTerpasang(string id) => D.dekorTerpasang.Contains(id);

    // lokasi hanya untuk skin per dapur (kompor/tong sampah): null = pasang/lepas di kedua dapur sekaligus (tombol Pakai di Toko).
    public static void PasangDekor(DataItemToko item, bool pasang, bool simpan = true, LokasiStasiun? lokasi = null)
    {
        if (item.SkinPerDapur)
        {
            PasangSkinPerDapur(item, pasang, lokasi);
            if (simpan) SelesaiAturDekor();
            return;
        }
        D.dekorTerpasang.Remove(item.id);
        if (pasang)
        {
            foreach (var lain in DataItemToko.Semua)
                if (item.Bentrok(lain)) D.dekorTerpasang.Remove(lain.id);
            D.dekorTerpasang.Add(item.id);
        }
        if (simpan) SelesaiAturDekor();
    }

    static void PasangSkinPerDapur(DataItemToko item, bool pasang, LokasiStasiun? lokasi)
    {
        var semua = DataItemToko.Semua;
        // Simpanan lama menyimpan id polos (= kedua dapur): pecah dulu jadi kunci per dapur.
        foreach (var lain in semua)
            if (lain.slot == item.slot && D.dekorTerpasang.Remove(lain.id))
            {
                D.dekorTerpasang.Add(DataItemToko.KunciLokasi(lain.id, LokasiStasiun.DapurTelur));
                D.dekorTerpasang.Add(DataItemToko.KunciLokasi(lain.id, LokasiStasiun.DapurManis));
            }

        var daftarLokasi = lokasi.HasValue
            ? new[] { lokasi.Value }
            : new[] { LokasiStasiun.DapurTelur, LokasiStasiun.DapurManis };
        foreach (var l in daftarLokasi)
        {
            D.dekorTerpasang.Remove(DataItemToko.KunciLokasi(item.id, l));
            if (!pasang) continue;
            foreach (var lain in semua)
                if (lain.slot == item.slot) D.dekorTerpasang.Remove(DataItemToko.KunciLokasi(lain.id, l));
            D.dekorTerpasang.Add(DataItemToko.KunciLokasi(item.id, l));
        }
    }

    // Simpanan baru / simpanan lama sebelum ada daftar terpasang: hanya barang gratis awal (Garam & Merica) yang terpasang.
    // Dekorasi yang sudah dibeli masuk "Dekorasi Milikku" dan dipasang sendiri lewat scene AturDekorasi.
    static void SiapkanDekorTerpasang()
    {
        isi.dekorTerpasang.Clear();
        var slotTerisi = new HashSet<string>();
        foreach (var it in DataItemToko.Semua)
        {
            if (it.kategori != KategoriItem.Dekorasi || !it.dimilikiAwal) continue;
            if (!string.IsNullOrEmpty(it.slot) && !slotTerisi.Add(it.slot)) continue;
            isi.dekorTerpasang.Add(it.id);
        }
        isi.versiDekor = VersiDekor;
        Simpan();
    }

    // Posisi dekorasi yang diatur pemain (koordinat lokal "Background" di GamePlay = kanvas 1920x1080, titik tengah 0,0).
    // Tidak ada entri = dekorasi di posisi bawaan scene.
    public static bool AmbilPosisiDekor(string id, out Vector2 posisi)
    {
        int i = D.posisiDekor.FindIndex(e => e.id == id);
        posisi = i < 0 ? Vector2.zero : new Vector2(D.posisiDekor[i].x, D.posisiDekor[i].y);
        return i >= 0;
    }

    // Kali ukuran dekorasi yang diatur pemain (1 = ukuran bawaan).
    public static float AmbilSkalaDekor(string id)
    {
        int i = D.posisiDekor.FindIndex(e => e.id == id);
        return i < 0 || D.posisiDekor[i].s <= 0f ? 1f : D.posisiDekor[i].s;
    }

    // null = kembali ke posisi & ukuran bawaan. Simpan() dipanggil pemanggil sekali setelah semua dekorasi diatur.
    public static void AturPosisiDekor(string id, Vector2? posisi, float skala = 1f)
    {
        D.posisiDekor.RemoveAll(e => e.id == id);
        if (posisi.HasValue) D.posisiDekor.Add(new PosisiDekorEntri { id = id, x = posisi.Value.x, y = posisi.Value.y, s = skala });
    }

    public static void SelesaiAturDekor()
    {
        Simpan();
        DipakaiBerubah?.Invoke();
    }

    // Kiriman Toko: barang Topping/Dekorasi yang dibeli diantar Bang Udin saat hari berikutnya dimulai (HariGim).
    public static bool AdaKiriman => D.kirimanTertunda != null && D.kirimanTertunda.Count > 0;

    public static void TambahKiriman(string id)
    {
        if (D.kirimanTertunda == null) D.kirimanTertunda = new List<string>();
        if (D.kirimanTertunda.Contains(id)) return;
        D.kirimanTertunda.Add(id);
        Simpan();
    }

    // Diambil sekali saat Bang Udin datang; daftar dikosongkan.
    public static List<string> AmbilKiriman()
    {
        var hasil = new List<string>(D.kirimanTertunda ?? new List<string>());
        D.kirimanTertunda?.Clear();
        Simpan();
        return hasil;
    }

    // ===== Topping lagi tren =====
    // Topping yang baru dibeli lebih sering dipesan selama hari ini + LamaTren hari main berikutnya (cerita atau Rush).
    public const int LamaTren = 3;

    public static void MulaiHariMain()
    {
        D.hariDimainkan++;
        D.tren?.RemoveAll(t => t.sampai < D.hariDimainkan);
        Simpan();
    }

    public static void MulaiTren(string id)
    {
        if (D.tren == null) D.tren = new List<TrenEntri>();
        D.tren.RemoveAll(t => t.id == id);
        D.tren.Add(new TrenEntri { id = id, sampai = D.hariDimainkan + LamaTren });
        Simpan();
    }

    public static bool LagiTren(string id) => D.tren != null && D.tren.Exists(t => t.id == id && t.sampai >= D.hariDimainkan);

    public static bool CeritaTerbuka(string id) => D.ceritaTerbuka.Contains(id);

    public static void BukaCerita(string id)
    {
        if (CeritaTerbuka(id)) return;
        D.ceritaTerbuka.Add(id);
        Simpan();
    }

    // Progres & klaim Misi/Pencapaian. Status (Terkunci/Aktif/BisaDiklaim/Diklaim) diturunkan di DataTugas.
    public static int ProgresTugas(string id) => CariTugas(id).progres;
    public static bool TugasDiklaim(string id) => CariTugas(id).diklaim;

    public static void TambahProgresTugas(string id, int jumlah)
    {
        var t = CariTugas(id);
        t.progres = Mathf.Max(0, t.progres + jumlah);
        SimpanTugas(t);
    }

    public static void TandaiTugasDiklaim(string id)
    {
        var t = CariTugas(id);
        t.diklaim = true;
        SimpanTugas(t);
    }

    public static string TanggalHarian => D.tanggalHarian;

    // Tanggal asli baru: progres & klaim misi harian dihapus.
    public static void ResetTugasHarian(IEnumerable<string> ids, string tanggal)
    {
        var hapus = new HashSet<string>(ids);
        D.tugas.RemoveAll(e => hapus.Contains(e.id));
        D.tanggalHarian = tanggal;
        Simpan();
    }

    static TugasEntri CariTugas(string id)
    {
        int i = D.tugas.FindIndex(e => e.id == id);
        return i < 0 ? new TugasEntri { id = id } : D.tugas[i];
    }

    static void SimpanTugas(TugasEntri t)
    {
        int i = D.tugas.FindIndex(e => e.id == t.id);
        if (i < 0) D.tugas.Add(t); else D.tugas[i] = t;
        Simpan();
    }

    public static int LevelAlat(string id)
    {
        int i = D.levelAlat.FindIndex(e => e.id == id);
        return i < 0 ? 1 : D.levelAlat[i].level;
    }

    public static void NaikkanLevelAlat(string id)
    {
        int i = D.levelAlat.FindIndex(e => e.id == id);
        var entri = new LevelAlatEntri { id = id, level = LevelAlat(id) + 1 };
        if (i < 0) D.levelAlat.Add(entri); else D.levelAlat[i] = entri;
        Simpan();
    }

    // Simpan hasil hari (bintang terbaik) dan buka hari berikutnya kalau ini hari terjauh.
    public static void SelesaiHari(int hari, int bintang)
    {
        while (D.bintangHari.Count < hari) D.bintangHari.Add(0);
        D.bintangHari[hari - 1] = Mathf.Max(D.bintangHari[hari - 1], Mathf.Clamp(bintang, 0, 3));
        if (hari >= D.hariTerbuka) D.hariTerbuka = hari + 1;
        hariIni = 0;
        Simpan();
        DataTugas.Catat(SyaratTugas.SelesaiHariCerita);
        if (bintang >= 3) DataTugas.Catat(SyaratTugas.Bintang3);
    }

    // ===== Riwayat pendapatan mode santai =====
    // Dicatat saat hari tutup; main ulang hari yang sama menimpa angkanya. -1 = hari itu belum pernah selesai.
    public static void CatatPendapatanHari(int hari, int pendapatan)
    {
        if (hari < 1) return;
        while (D.pendapatanHari.Count < hari) D.pendapatanHari.Add(-1);
        D.pendapatanHari[hari - 1] = Mathf.Max(0, pendapatan);
        Simpan();
    }

    public static int PendapatanHari(int hari) => hari >= 1 && hari <= D.pendapatanHari.Count ? D.pendapatanHari[hari - 1] : -1;
    public static int JumlahHariTercatat => D.pendapatanHari.Count;
    public static int TotalPendapatan() => D.pendapatanHari.Where(x => x > 0).Sum();

    // ===== Mode Bebas (terbuka setelah cerita tamat) =====
    public static bool BebasTerbuka => D.hariTerbuka > HariCerita;
    public static int HariBebas => D.hariBebas + 1;   // hari yang akan / sedang dimainkan
    public static int RekorBebas => D.rekorBebas;

    // Selesai satu hari Bebas: simpan rekor & beri bonus. true = rekor baru.
    public static bool SelesaiBebas(int pendapatan, int bintang, int bonus)
    {
        Peringkat.Catat(pendapatan);   // sebelum rekor berubah: rekor lama ikut masuk leaderboard
        bool rekor = pendapatan > D.rekorBebas;
        if (rekor) D.rekorBebas = pendapatan;
        D.hariBebas++;
        D.uang += Mathf.Max(0, bonus);
        Simpan();
        UangBerubah?.Invoke();
        if (bintang >= 3) DataTugas.Catat(SyaratTugas.Bintang3);
        return rekor;
    }

    // ===== Mode Rush (progres terpisah dari cerita) =====
    public static int RushTerbuka => Mathf.Max(1, D.rushTerbuka);

    // Rush Hari terjauh yang sudah diselesaikan (0 = belum ada). Syarat buka barang Toko (DataItemToko.rushSyarat).
    public static int RushSelesai => D.bintangRush.Count;

    public static int BintangRush(int hari) => hari >= 1 && hari <= D.bintangRush.Count ? D.bintangRush[hari - 1] : 0;

    // Simpan bintang terbaik hari Rush dan buka hari Rush berikutnya.
    public static void SelesaiRush(int hari, int bintang)
    {
        while (D.bintangRush.Count < hari) D.bintangRush.Add(0);
        D.bintangRush[hari - 1] = Mathf.Max(D.bintangRush[hari - 1], Mathf.Clamp(bintang, 0, 3));
        if (hari >= D.rushTerbuka) D.rushTerbuka = Mathf.Min(hari + 1, HariCerita);
        Simpan();
        DataTugas.Catat(SyaratTugas.SelesaiRush);
        if (bintang >= 3) DataTugas.Catat(SyaratTugas.Bintang3);
    }

    // Panel developer: buka semua hari cerita & Rush (Rush dianggap selesai, bintang tidak diubah).
    public static void DevBukaSemuaHari()
    {
        D.hariTerbuka = Mathf.Max(D.hariTerbuka, HariCerita);
        D.rushTerbuka = HariCerita;
        while (D.bintangRush.Count < HariCerita) D.bintangRush.Add(0);   // semua Rush dianggap selesai -> barang Toko terbuka
        Simpan();
    }

    // Menu editor: anggap cerita sudah tamat. Semua hari Cerita & Rush terbuka (dianggap selesai, bintang tidak diubah),
    // Mode Bebas terbuka, syarat barang tiap hari dimiliki, semua cerita & komik bisa ditonton di HP-ku.
    public static void DevBukaSemua()
    {
        D.hariTerbuka = Mathf.Max(D.hariTerbuka, HariCerita + 1);
        while (D.bintangHari.Count < HariCerita) D.bintangHari.Add(0);
        D.rushTerbuka = HariCerita;
        while (D.bintangRush.Count < HariCerita) D.bintangRush.Add(0);
        for (int h = 1; h <= HariCerita; h++)
        {
            var s = DataSyaratHari.Untuk(h);
            if (s != null) foreach (var b in s.barang) if (b != null && !b.Dimiliki) D.itemDimiliki.Add(b.id);
        }
        hariIni = 0;
        Simpan();
        foreach (var c in DataCerita.Semua) BukaCerita(c.id);
        foreach (var k in Resources.LoadAll<DataKomik>("Komik")) if (!string.IsNullOrEmpty(k.id)) BukaCerita(k.id);
    }

    // Menu editor: Buka Semua + semua barang Toko dimiliki (dekor belum dipasang; pasang lewat Atur Dekorasi).
    public static void DevBukaBeliSemua()
    {
        DevBukaSemua();
        foreach (var it in DataItemToko.Semua) if (!it.Dimiliki) D.itemDimiliki.Add(it.id);
        Simpan();
    }

    // Panel developer: penuhi syarat hari terjauh (Rush dianggap selesai, barang diberikan tanpa bayar & tanpa kiriman).
    public static void DevLengkapiSyarat()
    {
        var s = DataSyaratHari.Untuk(D.hariTerbuka);
        if (s == null) return;
        while (D.bintangRush.Count < s.rushSelesai) D.bintangRush.Add(0);
        D.rushTerbuka = Mathf.Clamp(Mathf.Max(D.rushTerbuka, s.rushSelesai + 1), 1, HariCerita);
        foreach (var b in s.barang) if (b != null && !b.Dimiliki) D.itemDimiliki.Add(b.id);
        hariIni = 0;
        Simpan();
    }

    public static int BintangHari(int hari) => hari >= 1 && hari <= D.bintangHari.Count ? D.bintangHari[hari - 1] : 0;

    public static int TotalBintang() => D.bintangHari.Sum();

    public static void Muat()
    {
        isi = new Isi();
        string json = PlayerPrefs.GetString(KunciSimpan, "");
        if (json != "")
        {
            try { JsonUtility.FromJsonOverwrite(json, isi); }
            catch (ArgumentException e) { Debug.LogWarning($"[DataPemain] Data simpan rusak, mulai dari awal: {e.Message}"); isi = new Isi(); }
        }
        if (json == "") isi.versi = Versi;
        if (isi.versi < Versi) Migrasi();
        if (isi.versiDekor < VersiDekor) SiapkanDekorTerpasang();
        UangBerubah?.Invoke();
    }

    // v1 -> v2: tahap jadi hari terbuka (tahap 1/2/3 = hari 1/4/8, sama dengan tebakan lama di Wajan).
    // Bintang v1 tidak pernah diisi gim, jadi dibuang.
    static void Migrasi()
    {
        if (isi.versi < 2)
        {
            isi.hariTerbuka = new[] { 1, 4, 8 }[Mathf.Clamp(isi.tahap, 1, 3) - 1];
            // event cerita di hari yang sudah terlewati dianggap sudah dilihat, supaya toppingnya tidak terkunci
            foreach (var c in DataCerita.Semua)
                if (c.hari > 0 && c.hari < isi.hariTerbuka && !isi.ceritaTerbuka.Contains(c.id)) isi.ceritaTerbuka.Add(c.id);
        }
        isi.versi = Versi;
        Simpan();
    }

    public static void Simpan()
    {
        PlayerPrefs.SetString(KunciSimpan, JsonUtility.ToJson(D));
        PlayerPrefs.Save();
    }

    public static void HapusSemua()
    {
        PlayerPrefs.DeleteKey(KunciSimpan);
        PlayerPrefs.Save();
        isi = new Isi { versi = Versi };
        hariIni = 0;
        SiapkanDekorTerpasang();   // barang gratis awal (Garam & Merica) terpasang lagi
        UangBerubah?.Invoke();
        DipakaiBerubah?.Invoke();
    }

    public static string Ringkasan() =>
        $"Uang Rp {D.uang:N0}, Versi {D.versi}, Hari {D.hariTerbuka}, Bintang {TotalBintang()}, " +
        $"Item [{string.Join(", ", D.itemDimiliki)}], Alat [{string.Join(", ", D.levelAlat.Select(e => $"{e.id}:{e.level}"))}], " +
        $"Cerita [{string.Join(", ", D.ceritaTerbuka)}], Dipakai [{string.Join(", ", D.dipakai.Select(e => $"{e.slot}:{e.id}"))}], " +
        $"Tugas [{string.Join(", ", D.tugas.Select(e => $"{e.id}:{e.progres}{(e.diklaim ? "✓" : "")}"))}]";
}
