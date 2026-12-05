using UnityEngine;

// Angka pelanggan & pesanan yang bisa disetel tanpa mengubah kode (GDD: belum ada angka final, uji di Level 1-3).
[CreateAssetMenu(menuName = "Juragan Martabak/Data Pesanan")]
public class DataPesanan : ScriptableObject
{
    [Header("Kedatangan")]
    [Min(1)] public int maksPelanggan = 3;
    [Tooltip("Detik sebelum pelanggan pertama datang.")]
    [Min(0f)] public float jedaPertama = 3f;
    [Tooltip("Jeda acak antar pelanggan (detik): min, maks.")]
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

    [Header("Isi pesanan martabak manis")]
    [Range(1, 3)] public int maksJenisToppingManis = 3;
    [Tooltip("Peluang pelanggan minta martabak manis TIDAK dilipat (terbuka).")]
    [Range(0f, 1f)] public float peluangManisTidakDilipat = 0.3f;
    [Min(0)] public int hargaDasarManis = 24000;
    [Min(0)] public int tambahanPerToppingManis = 4000;

    [Header("Harga & tip")]
    [Min(0)] public int hargaDasar = 25000;
    [Min(0)] public int tambahanSpesial = 8000;
    [Min(0)] public int tambahanPerIsian = 5000;
    [Tooltip("Tip penuh kalau dilayani saat kesabaran masih penuh; berkurang sebanding sisa kesabaran.")]
    [Min(0)] public int tipMaks = 5000;
}
