using System.Linq;
using UnityEngine;

public enum KategoriItem { Topping, Resep, Peralatan, Dekorasi }

// Satu barang di Toko. Topping/resep: harga = hargaDasar; alat & dekorasi naik menurut rumus GDD Bagian 6.
// Semua aset diletakkan di Assets/Resources/ItemToko agar bisa dimuat tanpa disambung manual.
[CreateAssetMenu(menuName = "Juragan Martabak/Data Item Toko")]
public class DataItemToko : ScriptableObject
{
    public string id;
    public string nama;
    public KategoriItem kategori;
    public Sprite sprite;
    public int hargaDasar;
    public int levelMaks = 1;   // hanya dipakai Peralatan
    [UnityEngine.Serialization.FormerlySerializedAs("tahapSyarat")]
    public int hariSyarat;      // terkunci sebelum hari ini
    public DataCerita ceritaSyarat;   // kosong = cukup hariSyarat; terisi = terbuka setelah event cerita itu dilihat
    [Tooltip("> 0 = terbuka setelah Rush Hari ini selesai (menggantikan hariSyarat & ceritaSyarat). 0 = pakai syarat hari/cerita.")]
    public int rushSyarat;
    public bool dimilikiAwal;   // topping gratis sejak awal
    public string slot;         // dekorasi: barang ber-slot sama saling menggantikan (mis. "BumbuMeja"); kosong = tampil begitu dimiliki
    [Tooltip("Dekorasi: dipasang di mana (tab di scene Atur Dekorasi). Barang lain abaikan.")]
    public LokasiStasiun lokasi;   // MejaDepan (bawaan) / DapurTelur / DapurManis
    [Tooltip("Dekorasi tema (mis. \"Merah Putih\"); kosong = dekor biasa. Tampil di tab Tema di Toko.")]
    public string tema;
    [Tooltip("Terisi = Paket Tema: beli sekali dapat semua barang ini. Paketnya sendiri tidak dimiliki/dipasang.")]
    public DataItemToko[] isiPaket;

    public bool Paket => isiPaket != null && isiPaket.Length > 0;
    public bool Latar => slot != null && slot.StartsWith("Latar") && !AdalahSkin;   // latar tema: gambar penuh menggantikan latar asli

    // Tema yang latar dapurnya sedang terpasang; null = tidak ada.
    public static string TemaDapur => Semua.FirstOrDefault(i => i.slot == "LatarDapur" && i.Dipakai)?.tema;

    // Latar tema ini terpasang di meja depan atau dapur.
    public static bool TemaTerpasang(string tema) => Semua.Any(i => i.tema == tema && i.Latar && i.Dipakai);

    const int KenaikanHargaDekorasi = 30000;

    public static DataItemToko[] Semua => Resources.LoadAll<DataItemToko>("ItemToko");

    public int Harga
    {
        get
        {
            if (Paket) return hargaDasar;
            switch (kategori)
            {
                case KategoriItem.Topping:
                case KategoriItem.Resep:     return hargaDasar;
                case KategoriItem.Peralatan: return hargaDasar * (1 + DataPemain.LevelAlat(id));
                default: // Dekorasi (batasi kenaikan beruntun maks 5 tingkat agar item baru tidak melonjak kemahalan)
                    int dimiliki = Semua.Count(i => i.kategori == KategoriItem.Dekorasi && i.Dimiliki && !i.dimilikiAwal);
                    return hargaDasar + KenaikanHargaDekorasi * Mathf.Min(5, dimiliki);
            }
        }
    }

    // Barang ber-rushSyarat terbuka setelah Rush Hari itu selesai; lainnya dikunci hari (+ event cerita bila diisi).
    public bool Terkunci => rushSyarat > 0
        ? DataPemain.RushSelesai < rushSyarat
        : DataPemain.HariTerbuka < hariSyarat || (ceritaSyarat != null && !DataPemain.CeritaTerbuka(ceritaSyarat.id));

    public string TeksSyarat => rushSyarat > 0 ? $"Selesaikan Rush Hari {rushSyarat}" : $"Buka di Hari {hariSyarat}";

    // Urutan di Toko: barang yang lebih cepat terbuka di depan.
    public int UrutanSyarat => rushSyarat > 0 ? rushSyarat + 1 : hariSyarat;

    public bool Dimiliki => dimilikiAwal || DataPemain.PunyaItem(id);

    // Tidak bisa dibeli lagi: peralatan sudah level maks, barang lain sudah dimiliki.
    public bool Habis => Paket ? isiPaket.All(i => i.Dimiliki)
        : kategori == KategoriItem.Peralatan ? DataPemain.LevelAlat(id) >= levelMaks : Dimiliki;

    public bool BisaDipakai => !string.IsNullOrEmpty(slot);

    // Tidak bisa terpasang bersama: slot sama, atau latar tema melawan skin yang menggambar permukaan yang sama.
    public bool Bentrok(DataItemToko lain) => BisaDipakai && (lain.slot == slot || TemaMenutup(slot, lain.slot) || TemaMenutup(lain.slot, slot));

    static bool TemaMenutup(string slotTema, string slotSkin) =>
        slotTema == "LatarDapur" ? slotSkin == "LatarDapurTelur" || slotSkin == "LatarDapurManis"
                                 : slotTema == "LatarDepan" && slotSkin == "SkinDindingMeja";

    // True bila slot ini punya barang bawaan sejak awal (mis. BumbuMeja -> Garam & Merica), sehingga salah satu selalu dipakai.
    // False untuk slot skin/spanduk opsional yang boleh dilepas kembali ke tampilan bawaan warung.
    public bool SlotWajibTerisi => !string.IsNullOrEmpty(slot) && Semua.Any(i => i.slot == slot && i.dimilikiAwal);

    public bool AdalahSkin =>
        slot == "SkinDindingMeja" || slot == "SkinMejaDepan" ||
        slot == "LatarDapurTelur" || slot == "LatarDapurManis" ||
        slot == "SkinKompor" || slot == "SkinTongSampah";

    // Skin kompor & tong sampah dipilih terpisah untuk tiap dapur (sekali beli bisa dipakai di Dapur Telur, Dapur Manis, atau keduanya).
    public bool SkinPerDapur => slot == "SkinKompor" || slot == "SkinTongSampah";

    // Kunci status terpasang per dapur di DataPemain (mis. "SkinKomporEmas@DapurTelur").
    public static string KunciLokasi(string id, LokasiStasiun lokasi) => id + "@" + lokasi;

    // Terpasang di dapur tertentu. Simpanan lama (id polos) = terpasang di kedua dapur.
    public bool DipakaiDi(LokasiStasiun lokasi) => !SkinPerDapur
        ? Dipakai
        : Dimiliki && (DataPemain.DekorTerpasang(KunciLokasi(id, lokasi)) || DataPemain.DekorTerpasang(id));

    // Dekorasi tampil di toko hanya bila dimiliki DAN dipasang (scene AturDekorasi / tombol Pakai). Beli = belum terpasang.
    // Skin per dapur dihitung dipakai bila terpasang di salah satu dapur.
    public bool Dipakai => Dimiliki && (kategori != KategoriItem.Dekorasi || (SkinPerDapur
        ? DipakaiDi(LokasiStasiun.DapurTelur) || DipakaiDi(LokasiStasiun.DapurManis)
        : DataPemain.DekorTerpasang(id)));

    // Dekorasi berbayar yang terpasang +3% kesabaran per barang (maks 15%), Papan Pesanan +5% per level di atas 1.
    public static float KaliKesabaran =>
        1f + Mathf.Min(0.15f, 0.03f * Semua.Count(i => i.kategori == KategoriItem.Dekorasi && i.Dipakai && !i.dimilikiAwal))
           + 0.05f * (DataPemain.LevelAlat("PapanPesanan") - 1);

    // Panggangan Manis: wajan manis memasak 15% lebih cepat per level di atas 1.
    public static float KaliMasakManis => 1f + 0.15f * (DataPemain.LevelAlat("PangganganManis") - 1);

    public void Pakai()
    {
        if (!BisaDipakai || !Dimiliki) return;
        // Untuk skin/dekorasi opsional tanpa item bawaan wajib, klik ulang saat sedang dipakai = lepas kembali ke tampilan asli.
        bool pasangBaru = SlotWajibTerisi ? true : !Dipakai;
        DataPemain.PasangDekor(this, pasangBaru);
    }

    public bool Beli()
    {
        int harga = Harga;
        if (Terkunci || Habis || !DataPemain.BisaBayar(harga)) return false;
        if (Paket)
        {
            foreach (var i in isiPaket)
                if (!i.Dimiliki) { DataPemain.BeriItem(i.id); DataPemain.TambahKiriman(i.id); }
            DataPemain.Belanja(harga);
            DataSuara.Putar(Suara.BeliToko);
            DataTugas.Catat(SyaratTugas.BeliToko);
            return true;
        }
        if (kategori == KategoriItem.Peralatan) DataPemain.NaikkanLevelAlat(id);
        else DataPemain.BeriItem(id);
        if (kategori == KategoriItem.Topping || kategori == KategoriItem.Dekorasi) DataPemain.TambahKiriman(id);   // diantar Bang Udin
        if (kategori == KategoriItem.Topping) DataPemain.MulaiTren(id);
        // Bayar setelah barang diberikan: UangBerubah memicu kartu lain menghitung ulang harga (mis. dekorasi berikutnya).
        DataPemain.Belanja(harga);
        DataSuara.Putar(Suara.BeliToko);
        DataTugas.Catat(SyaratTugas.BeliToko);
        return true;
    }
}
