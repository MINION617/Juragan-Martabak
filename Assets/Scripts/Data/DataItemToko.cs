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
    public bool Latar => slot != null && slot.StartsWith("Latar");   // latar tema: gambar penuh menggantikan latar asli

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
                default: // Dekorasi
                    int dimiliki = Semua.Count(i => i.kategori == KategoriItem.Dekorasi && i.Dimiliki && !i.dimilikiAwal);
                    return hargaDasar + KenaikanHargaDekorasi * dimiliki;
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

    // Dekorasi tampil di toko hanya bila dimiliki DAN dipasang (scene AturDekorasi / tombol Pakai). Beli = belum terpasang.
    public bool Dipakai => Dimiliki && (kategori != KategoriItem.Dekorasi || DataPemain.DekorTerpasang(id));

    // Dekorasi berbayar yang terpasang +3% kesabaran per barang (maks 15%), Papan Pesanan +5% per level di atas 1.
    public static float KaliKesabaran =>
        1f + Mathf.Min(0.15f, 0.03f * Semua.Count(i => i.kategori == KategoriItem.Dekorasi && i.Dipakai && !i.dimilikiAwal))
           + 0.05f * (DataPemain.LevelAlat("PapanPesanan") - 1);

    // Panggangan Manis: wajan manis memasak 15% lebih cepat per level di atas 1.
    public static float KaliMasakManis => 1f + 0.15f * (DataPemain.LevelAlat("PangganganManis") - 1);

    public void Pakai()
    {
        if (BisaDipakai && Dimiliki) DataPemain.PasangDekor(this, true);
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
