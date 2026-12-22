using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Angka pelanggan & pesanan yang bisa disetel tanpa mengubah kode (GDD: belum ada angka final, uji di Level 1-3).
[CreateAssetMenu(menuName = "Juragan Martabak/Data Pesanan")]
public class DataPesanan : ScriptableObject
{
    [Header("Kedatangan")]
    [Tooltip("Mode Rush: jumlah pelanggan maksimal di meja sekaligus.")]
    [Min(1)] public int maksPelanggan = 2;
    [Tooltip("Mode Rush: pelanggan maksimal di meja untuk Rush Hari awal (sebelum hariRushMaksPenuh).")]
    [Min(1)] public int maksPelangganRushAwal = 2;
    [Tooltip("Mode Rush: mulai Rush Hari ini, pelanggan di meja bisa sampai maksPelanggan.")]
    [Min(1)] public int hariRushMaksPenuh = 5;
    [Tooltip("Mode santai: jumlah pelanggan di meja sekaligus (1 = satu per satu, yang berikut datang setelah yang ini pergi).")]
    [Min(1)] public int maksPelangganSantai = 1;
    [Tooltip("Mode santai: jeda acak (detik) setelah pelanggan sebelumnya pergi sampai pelanggan berikutnya datang.")]
    public Vector2 jedaDatangSantai = new Vector2(3f, 6f);
    [Tooltip("Detik sebelum pelanggan pertama datang.")]
    [Min(0f)] public float jedaPertama = 3f;
    [Tooltip("Tidak dipakai lagi (mode santai kini satu per satu, lihat jedaDatangSantai). Disimpan agar aset lama tetap terbaca.")]
    public Vector2 jedaDatang = new Vector2(12f, 22f);
    [Tooltip("Lama pelanggan mau menunggu (detik).")]
    [Min(10f)] public float kesabaran = 150f;

    [Header("Peluang jenis martabak")]
    [Range(0f, 1f)] public float peluangMartabakManis = 0.5f;   // 0.5 = seimbang 50:50 antara Telur & Manis

    [Header("Isi pesanan martabak telur")]
    [Range(0f, 1f)] public float peluangSpesial = 0.2f;     // 4 telur
    [Range(0f, 1f)] public float peluangTelurBebek = 0.3f;  // kalau telur bebek sudah dimiliki
    [Min(1)] public int maksJenisIsian = 2;
    public int[] pilihanPotong = { 4, 6, 8 };
    [Tooltip("Porsi rekomendasi per bahan, urut JenisBahan: telur ayam, telur bebek, ayam, kornet, sapi, sosis, daun bawang.")]
    public int[] rekomendasi = { 0, 0, 4, 4, 4, 20, 3 };

    [Tooltip("Peluang pesanan memuat topping yang lagi tren (baru dibeli, lihat DataPemain.LamaTren) bila ada.")]
    [Range(0f, 1f)] public float peluangTren = 0.6f;

    [Header("Isi pesanan martabak manis")]
    [Range(1, 3)] public int maksJenisToppingManis = 3;
    [Tooltip("Peluang pelanggan minta martabak manis TIDAK dilipat (terbuka).")]
    [Range(0f, 1f)] public float peluangManisTidakDilipat = 0.3f;
    [Min(0)] public int hargaDasarManis = 24000;
    [Tooltip("Tambahan harga per jenis topping, urut JenisTopping: none, keju, meses, selai stroberi, kacang, selai blueberry, selai matcha, pisang, mentega. Topping mahal = untung lebih besar.")]
    public int[] tambahanToppingManis = { 0, 4000, 4000, 6000, 5000, 6000, 7000, 5000, 0 };

    [Header("Harga & tip")]
    [Min(0)] public int hargaDasar = 25000;
    [Min(0)] public int tambahanSpesial = 8000;
    [Tooltip("Tambahan harga per jenis isian, urut JenisBahan: telur ayam, telur bebek, ayam, kornet, sapi, sosis, daun bawang.")]
    public int[] tambahanIsian = { 0, 0, 7000, 8000, 10000, 6000, 3000 };
    [Tooltip("Telur bebek: tambahan harga per butir (modalnya lebih mahal dari telur ayam).")]
    [Min(0)] public int tambahanTelurBebekPerButir = 2000;
    [Tooltip("Tip penuh kalau dilayani saat kesabaran masih penuh; berkurang sebanding sisa kesabaran.")]
    [Min(0)] public int tipMaks = 5000;

    [Header("Pesanan khusus tema (Mode Bebas, latar tema terpasang)")]
    [Range(0f, 1f)] public float peluangPesananTema = 0.25f;
    [Tooltip("Tema Puasa: peluang pesanan buka puasa pada jam menjelang buka (17.00-18.00).")]
    [Range(0f, 1f)] public float peluangJelangBuka = 0.6f;
    [Tooltip("Bonus kalau pesanan khusus tema dinilai Sempurna / Bagus.")]
    [Min(0)] public int bonusPesananTema = 15000;

    [Header("Mode Rush (dipilih dari HP-ku)")]
    [Tooltip("Jeda acak antar pelanggan di Rush Hari 10 (detik): min, maks. Dihitung sejak ada slot kosong.")]
    public Vector2 jedaDatangRush = new Vector2(12f, 18f);
    [Tooltip("Jeda acak antar pelanggan di Rush Hari 1 (detik). Hari 2-9 bergeser pelan dari sini ke jedaDatangRush.")]
    public Vector2 jedaDatangRushAwal = new Vector2(20f, 30f);
    [Tooltip("Kesabaran turun sekian kali lebih cepat di Rush Hari 10.")]
    [Min(1f)] public float kaliKesabaranRush = 1.25f;   // 150 / 1,25 = 120 detik
    [Tooltip("Kesabaran turun sekian kali lebih cepat di Rush Hari 1. Hari 2-9 bergeser pelan ke kaliKesabaranRush.")]
    [Min(1f)] public float kaliKesabaranRushAwal = 1.07f;   // 140 detik
    [Tooltip("Pesanan sesuai (Sempurna/Bagus): bayaran = harga x angka ini.")]
    [Min(0f)] public float kaliBayarRush = 3f;
    [Tooltip("Pesanan kurang sesuai (Cukup, tidak gosong): bayaran = harga x angka ini.")]
    [Min(0f)] public float kaliBayarRendahRush = 0.3f;
    [Tooltip("Pesanan salah / gosong / pelanggan kabur: saldo dikurangi harga x angka ini (saldo tidak bisa minus).")]
    [Min(0f)] public float kaliDendaRush = 1f;
    [Tooltip("Bila > 0, denda memakai angka tetap ini, bukan harga x kaliDendaRush.")]
    [Min(0)] public int dendaTetapRush = 0;

    static int Ambil(int[] a, int i) => a != null && i >= 0 && i < a.Length ? a[i] : 0;

    public int HargaManis(IEnumerable<JenisTopping> topping) =>
        hargaDasarManis + topping.Sum(t => Ambil(tambahanToppingManis, (int)t));

    public int HargaTelur(JenisBahan telur, int jumlahTelur, IEnumerable<JenisBahan> isian) =>
        hargaDasar + (jumlahTelur == 4 ? tambahanSpesial : 0)
        + (telur == JenisBahan.TelurBebek ? jumlahTelur * tambahanTelurBebekPerButir : 0)
        + isian.Sum(j => Ambil(tambahanIsian, (int)j));

    // Rush makin sulit tiap hari: Hari 1 = nilai Awal, Hari 10 ke atas = nilai penuh.
    static float TahapRush(int hari) => Mathf.Clamp01((hari - 1) / 9f);
    public Vector2 JedaRush(int hari) => Vector2.Lerp(jedaDatangRushAwal, jedaDatangRush, TahapRush(hari));
    public float KaliKesabaranRush(int hari) => Mathf.Lerp(kaliKesabaranRushAwal, kaliKesabaranRush, TahapRush(hari));

    public int DendaRush(int harga) => dendaTetapRush > 0 ? dendaTetapRush : Mathf.RoundToInt(harga * kaliDendaRush);
}
