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
        var baris = new List<string>();
        if (s.rushSelesai > 0)
            baris.Add(Butir(!RushKurang(s), $"Rush Hari {s.rushSelesai}"));
        foreach (var b in s.barang)
            if (b != null)
                baris.Add(Butir(b.Dimiliki, $"Beli {b.nama}")
                          + (!b.Dimiliki && b.Terkunci ? $"\n<size=80%>   {b.TeksSyarat}</size>" : ""));
        return string.Join("\n", baris);
    }

    // satu butir syarat; spasi tak-putus supaya "Rush Hari 1" / nama barang tidak terpotong ke baris baru
    static string Butir(bool sudah, string isi)
    {
        string warna = sudah ? "#3E8E41" : "#C0392B";
        return $"<color={warna}>\u2022</color> {isi.Replace(' ', '\u00A0')} <color={warna}>({(sudah ? "sudah" : "belum")})</color>";
    }

    public static bool Terpenuhi(int hari)
    {
        var s = Untuk(hari);
        return !RushKurang(s) && !BarangKurang(s).Any();
    }
}
