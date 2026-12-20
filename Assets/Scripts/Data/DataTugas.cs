using System.Linq;
using UnityEngine;

public enum JenisTugas { MisiHarian, MisiPerTahap, Pencapaian }
public enum StatusTugas { Terkunci, Aktif, BisaDiklaim, Diklaim }

// Kejadian di gim yang menambah progres tugas (DataTugas.Catat). Urutan jangan diubah: disimpan sebagai angka di aset.
public enum SyaratTugas
{
    Manual,             // tidak dihitung otomatis
    Login,              // buka gim di tanggal baru (sekali per hari)
    LayaniPelanggan,    // pelanggan dilayani dengan nilai Cukup ke atas
    MartabakManis,      // martabak manis diterima pelanggan (Cukup ke atas)
    MartabakTelur,      // martabak telur diterima pelanggan (Cukup ke atas)
    Sempurna,           // nilai Sempurna
    SelesaiHariCerita,  // satu hari mode cerita selesai
    SelesaiRush,        // satu hari Mode Rush selesai
    Bintang3,           // hari selesai dengan 3 bintang (cerita atau Rush)
    Pendapatan,         // rupiah yang diterima dari pelanggan
    BeliToko,           // barang dibeli di Toko
    Tamat               // cerita Hari 10 tamat
}

// Satu Misi atau Pencapaian. Progres & klaim disimpan di DataPemain; status diturunkan dari situ.
// Aset diletakkan di Assets/Resources/Tugas; urutan tampil mengikuti nama aset.
[CreateAssetMenu(menuName = "Juragan Martabak/Data Tugas")]
public class DataTugas : ScriptableObject
{
    public string id;
    public JenisTugas jenis;
    public SyaratTugas syarat;
    public string judul;
    [TextArea] public string deskripsi;
    public int target = 1;
    public int hadiahUang;
    [UnityEngine.Serialization.FormerlySerializedAs("tahapSyarat")]
    public int hariSyarat = 1;   // terkunci sampai hari cerita ini terbuka

    public static DataTugas[] Semua => Resources.LoadAll<DataTugas>("Tugas");

    public int Progres => Mathf.Min(DataPemain.ProgresTugas(id), target);

    public StatusTugas Status
    {
        get
        {
            if (DataPemain.TugasDiklaim(id)) return StatusTugas.Diklaim;
            if (DataPemain.HariTerbuka < hariSyarat) return StatusTugas.Terkunci;
            return Progres >= target ? StatusTugas.BisaDiklaim : StatusTugas.Aktif;
        }
    }

    public bool Klaim()
    {
        if (Status != StatusTugas.BisaDiklaim) return false;
        DataPemain.TandaiTugasDiklaim(id);
        DataPemain.TambahUang(hadiahUang);
        return true;
    }

    // Tambah progres semua tugas aktif bersyarat s. Tugas terkunci belum menghitung (mulai dihitung setelah terbuka).
    public static void Catat(SyaratTugas s, int jumlah = 1)
    {
        CekHarian();
        if (jumlah <= 0) return;
        foreach (var t in Semua)
            if (t.syarat == s && t.Status == StatusTugas.Aktif) DataPemain.TambahProgresTugas(t.id, jumlah);
    }

    // Misi harian diulang tiap tanggal asli berganti; tanggal baru = +1 Login.
    public static void CekHarian()
    {
        string hariIni = System.DateTime.Now.ToString("yyyy-MM-dd");
        if (DataPemain.TanggalHarian == hariIni) return;
        DataPemain.ResetTugasHarian(Semua.Where(t => t.jenis == JenisTugas.MisiHarian).Select(t => t.id), hariIni);
        Catat(SyaratTugas.Login);
    }
}
