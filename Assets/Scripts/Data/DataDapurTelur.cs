using UnityEngine;
using UnityEngine.Serialization;

// Angka-angka dapur martabak telur yang bisa disetel tanpa mengubah kode.
[CreateAssetMenu(menuName = "Juragan Martabak/Data Dapur Telur")]
public class DataDapurTelur : ScriptableObject
{
    [Tooltip("Jumlah bola adonan per hari, indeks 0 = hari 1; lewat ujung memakai angka terakhir.")]
    public int[] stokPerHari = { 8, 8, 8, 10, 10, 10, 10, 12, 12, 12 };

    [Min(0.05f)] public float durasiKulit = 0.6f;
    [FormerlySerializedAs("durasiSendok")]
    [Tooltip("Lama gundukan bahan naik dari wadah (dan turun lagi).")]
    [Min(0.05f)] public float durasiAngkat = 0.4f;
    [Tooltip("Lama animasi telur pecah di atas kulit.")]
    [Min(0.05f)] public float durasiPecah = 0.6f;
    [Tooltip("Panjang gosokan (kali lebar mangkuk) untuk memecah satu gumpalan di mangkuk kocok.")]
    [Min(0.1f)] public float gosokPerGumpalan = 3f;
    [Min(0.1f)] public float durasiLipat = 0.6f;

    [Range(0f, 1f)] public float batasKurangMatang = 0.4f;
    [Range(0f, 1f)] public float batasMatang = 0.7f;

    [Header("Minigame goreng (indeks 0 = hari 1; sesudah hari terakhir tetap memakai angka terakhir)")]
    [Tooltip("Jumlah tekan di zona hijau sampai matang.")]
    public int[] hijauPerHari = { 3, 3, 3, 4, 4, 4, 4, 5, 5, 5 };

    // Mode Rush: goreng lebih singkat supaya pelanggan yang datang barengan masih terkejar.
    public const int HijauRush = 2;
    public const float KaliLebarHijauRush = 1.25f;
    public static int TargetHijau(int[] perHari, int hari) =>
        GameModeManager.IsRushMode ? Mathf.Min(HijauRush, PerHari(perHari, hari)) : PerHari(perHari, hari);
    public static float LebarHijau(float[] perHari, int hari) =>
        PerHari(perHari, hari) * (GameModeManager.IsRushMode ? KaliLebarHijauRush : 1f);
    [Tooltip("Detik penunjuk menyapu bar dari ujung ke ujung.")]
    public float[] sapuanPerHari = { 1.4f, 1.4f, 1.4f, 1.1f, 1.1f, 1.1f, 1.1f, 0.9f, 0.9f, 0.9f };
    [Tooltip("Lebar zona hijau, relatif lebar bar.")]
    public float[] lebarHijauPerHari = { 0.2f, 0.2f, 0.2f, 0.18f, 0.18f, 0.18f, 0.18f, 0.14f, 0.14f, 0.14f };
    [Tooltip("Pengali lebar zona hijau per tingkat wajan: besi, silver, emas.")]
    public float[] kaliHijauWajan = { 1f, 1.25f, 1.5f };
    [Tooltip("Lebar zona merah di tiap ujung bar.")]
    [Range(0f, 0.3f)] public float lebarMerah = 0.12f;

    public static T PerHari<T>(T[] daftar, int hari) => daftar[Mathf.Clamp(hari, 1, daftar.Length) - 1];

    [Tooltip("Jumlah potongan sementara sebelum ada pesanan (4, 6, atau 8).")]
    [Range(4, 8)] public int jumlahPotong = 4;
    [Min(0.1f)] public float durasiTutupKotak = 0.6f;

    [Header("Harga (dibayar tiap kali diambil)")]
    [Min(0)] public int hargaAdonan = 3000;
    [Min(0)] public int hargaMinyak = 1000;
    [Tooltip("Per porsi yang ditaruh di kulit, urut JenisBahan: telur ayam, telur bebek, ayam, kornet, sapi, sosis (per biji), daun bawang.")]
    public int[] hargaBahan = { 2000, 3000, 1000, 1000, 1500, 200, 200 };
    public int HargaBahan(JenisBahan j) => hargaBahan[(int)j];

    [Tooltip("Batas telur di satu kulit (resep biasa 2, Telur Spesial 4).")]
    [Min(1)] public int telurMaks = 4;

    // Rush: selalu stok hari terakhir (12), karena pemain cepat bisa menghabiskan 8 tanpa ada yang gosong.
    public int StokHarian(int hari) => stokPerHari[(GameModeManager.IsRushMode ? stokPerHari.Length : Mathf.Clamp(hari, 1, stokPerHari.Length)) - 1];
}
