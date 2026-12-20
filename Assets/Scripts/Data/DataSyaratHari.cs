using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Syarat membuka hari cerita berikutnya: Rush Hari tertentu sudah selesai + barang Toko tertentu sudah dibeli.
// Hari tanpa entri cukup menamatkan hari sebelumnya. Satu aset: Assets/Resources/SyaratHari.asset (bebas diedit di Inspector).
// Selama syarat belum lengkap, MAIN! memutar ulang hari terakhir (cari uang) dan Abah mengingatkan apa yang kurang (HariGim).
[CreateAssetMenu(menuName = "Juragan Martabak/Syarat Hari")]
public class DataSyaratHari : ScriptableObject
{
    [Serializable]
    public class Syarat
    {
        [Min(2)] public int hari;
        [Tooltip("Rush Hari ini (dan semua sebelumnya) harus sudah selesai. 0 = tanpa syarat Rush.")]
        [Min(0)] public int rushSelesai;
        [Tooltip("Barang Toko yang harus sudah dibeli (topping atau dekorasi).")]
        public DataItemToko[] barang = new DataItemToko[0];
    }

    public List<Syarat> daftar = new List<Syarat>();

    static DataSyaratHari muat;
    static DataSyaratHari I => muat != null ? muat : muat = Resources.Load<DataSyaratHari>("SyaratHari");

    public static Syarat Untuk(int hari) => I == null ? null : I.daftar.FirstOrDefault(s => s.hari == hari);

    public static bool RushKurang(Syarat s) => s != null && DataPemain.RushSelesai < s.rushSelesai;

    public static IEnumerable<DataItemToko> BarangKurang(Syarat s) =>
        s == null ? Enumerable.Empty<DataItemToko>() : s.barang.Where(b => b != null && !b.Dimiliki);

    // Daftar syarat hari untuk ditampilkan (menu Pilih Mode): tiap baris diawali Sudah / Belum.
    public static string Teks(int hari)
    {
        var s = Untuk(hari);
        if (s == null) return "";
        const string sudah = "<color=#3E8E41>Sudah</color>", belum = "<color=#C0392B>Belum</color>";
        var baris = new List<string>();
        if (s.rushSelesai > 0)
            baris.Add($"{(RushKurang(s) ? belum : sudah)}  Selesaikan Rush Hari {s.rushSelesai}");
        foreach (var b in s.barang)
            if (b != null)
                baris.Add($"{(b.Dimiliki ? sudah : belum)}  Beli {b.nama} di Toko" + (!b.Dimiliki && b.Terkunci ? $" ({b.TeksSyarat})" : ""));
        return string.Join("\n", baris);
    }

    public static bool Terpenuhi(int hari)
    {
        var s = Untuk(hari);
        return !RushKurang(s) && !BarangKurang(s).Any();
    }
}
