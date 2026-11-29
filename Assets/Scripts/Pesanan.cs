using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum Grade { Sempurna, Bagus, Cukup, Gagal }

// Satu pesanan martabak telur dan cara menilainya terhadap isi kotak dari dapur.
public class Pesanan
{
    public JenisBahan telur;
    public int jumlahTelur;
    public readonly Dictionary<JenisBahan, int> isian = new Dictionary<JenisBahan, int>();   // bahan -> porsi rekomendasi
    public int potong;
    public int harga;
    public string kalimat;   // cara pelanggan menyebut pesanannya (bukan daftar)

    static readonly string[] NamaBahan = { "telur ayam", "telur bebek", "Ayam", "Kornet", "Sapi", "Sosis", "Daun bawang" };
    static readonly string[] IdToko = { "TelurAyam", "TelurBebek", "Ayam", "Kornet", "Daging", null, "DaunBawang" };   // sosis tidak dijual di Toko

    // Bahan boleh muncul di pesanan hanya kalau pemain sudah memilikinya.
    public static bool Tersedia(JenisBahan j)
    {
        string id = IdToko[(int)j];
        if (id == null) return true;
        var item = DataItemToko.Semua.FirstOrDefault(i => i.id == id);
        return item == null || item.Dimiliki;
    }

    public static Pesanan Acak(DataPesanan d)
    {
        var p = new Pesanan
        {
            telur = Tersedia(JenisBahan.TelurBebek) && Random.value < d.peluangTelurBebek ? JenisBahan.TelurBebek : JenisBahan.TelurAyam,
            jumlahTelur = Random.value < d.peluangSpesial ? 4 : 2,
            potong = d.pilihanPotong[Random.Range(0, d.pilihanPotong.Length)],
        };
        var calon = new[] { JenisBahan.Ayam, JenisBahan.Kornet, JenisBahan.Sapi, JenisBahan.Sosis, JenisBahan.DaunBawang }
            .Where(Tersedia).OrderBy(_ => Random.value).ToList();
        int k = Random.Range(1, Mathf.Min(d.maksJenisIsian, calon.Count) + 1);
        foreach (var j in calon.Take(k)) p.isian[j] = d.rekomendasi[(int)j];
        p.harga = d.hargaDasar + (p.jumlahTelur == 4 ? d.tambahanSpesial : 0) + p.isian.Count * d.tambahanPerIsian;
        p.kalimat = p.BuatKalimat();
        return p;
    }

    static readonly string[] Pembuka = { "Bang, ", "Mas, ", "Permisi, ", "Halo, ", "" };
    static readonly string[] Penutup = { "Makasih!", "Ditunggu ya.", "Jangan lama-lama ya!", "Makasih, Bang." };
    static readonly string[] Angka = { "", "satu", "dua", "tiga", "empat", "lima", "enam", "tujuh", "delapan" };

    static T Pilih<T>(T[] isi) => isi[Random.Range(0, isi.Length)];

    // Porsi disebut dengan kata, bukan angka: rekomendasi banyak = "yang banyak", sedikit = "sedikit aja".
    static string Takaran(int porsi) => porsi >= 10 ? " yang banyak" : porsi <= 3 ? " sedikit aja" : "";

    string BuatKalimat()
    {
        string martabak = jumlahTelur == 4 ? "martabak telur spesial satu ya, empat telur" : "martabak telur satu ya, dua telur";
        string jenis = telur == JenisBahan.TelurBebek ? " bebek" : " ayam";
        var isi = isian.Select(kv => NamaBahan[(int)kv.Key].ToLower() + Takaran(kv.Value)).ToList();
        string kalimatIsi = isi.Count == 0 ? "" : " Isinya " + string.Join(" sama ", isi) + ".";
        string s = $"{Pilih(Pembuka)}{martabak}{jenis}.{kalimatIsi} Dipotong {Angka[potong]} ya. {Pilih(Penutup)}";
        return char.ToUpper(s[0]) + s.Substring(1);
    }

    public static string Reaksi(Grade g) => g switch
    {
        Grade.Sempurna => Pilih(new[] { "Wah, pas banget! Makasih ya!", "Mantap, persis yang aku mau!", "Enak banget kelihatannya!" }),
        Grade.Bagus => Pilih(new[] { "Lumayan enak, makasih!", "Oke, makasih ya." }),
        Grade.Cukup => Pilih(new[] { "Hmm, ya sudahlah.", "Kok agak beda ya..." }),
        _ => Pilih(new[] { "Lho, ini bukan pesananku!", "Yah, kok begini sih..." }),
    };

    public string Teks()
    {
        var baris = new List<string> { "Martabak Telur" + (jumlahTelur == 4 ? " Spesial" : ""), $"{jumlahTelur} {NamaBahan[(int)telur]}" };
        baris.AddRange(isian.Select(kv => $"{NamaBahan[(int)kv.Key]} x{kv.Value}"));
        baris.Add($"Potong {potong}");
        return string.Join("\n", baris);
    }

    // 0..1: telur 25%, isian 35%, kematangan 25%, potongan 15%. alasan = bagian terburuk, untuk ditampilkan.
    public float Nilai(KotakSiap.Martabak m, out string alasan)
    {
        float sTelur = m.telur.Any(t => t != telur) ? 0f : m.telur.Count == jumlahTelur ? 1f : 0.5f;

        var jumlah = m.isian.GroupBy(j => j).ToDictionary(g => g.Key, g => g.Count());
        float sIsian = isian.Count == 0 ? 1f : isian.Average(kv =>
        {
            jumlah.TryGetValue(kv.Key, out int ada);
            return Mathf.Clamp01(1f - Mathf.Abs(ada - kv.Value) / (float)kv.Value);
        });
        sIsian = Mathf.Clamp01(sIsian - 0.5f * jumlah.Keys.Count(j => !isian.ContainsKey(j)));   // bahan yang tidak dipesan

        float sMatang = m.kematangan == Kematangan.Matang ? 1f : m.kematangan == Kematangan.KurangMatang ? 0.5f : 0f;
        int potongan = (m.potongVertikal + 1) * (m.potongHorizontal + 1);
        float sPotong = potongan == potong ? 1f : potongan > 1 ? 0.3f : 0f;

        var bagian = new[]
        {
            (sMatang, m.kematangan == Kematangan.Gosong ? "Gosong" : "Kurang matang"),
            (sTelur, "Telurnya tidak sesuai"),
            (sIsian, "Isiannya tidak sesuai"),
            (sPotong, "Potongannya salah"),
        };
        var terburuk = bagian.OrderBy(b => b.Item1).First();
        alasan = terburuk.Item1 >= 1f ? "" : terburuk.Item2;
        float total = 0.25f * sTelur + 0.35f * sIsian + 0.25f * sMatang + 0.15f * sPotong;
        return sMatang == 0f ? total * 0.5f : total;   // gosong / mentah tidak layak disajikan, apa pun isinya

    }

    public static Grade GradeDari(float nilai) =>
        nilai >= 0.9f ? Grade.Sempurna : nilai >= 0.7f ? Grade.Bagus : nilai >= 0.45f ? Grade.Cukup : Grade.Gagal;

    public static float FaktorBayar(Grade g) =>
        g == Grade.Sempurna ? 1f : g == Grade.Bagus ? 0.85f : g == Grade.Cukup ? 0.6f : 0f;
}
