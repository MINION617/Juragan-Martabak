using UnityEngine;
using UnityEngine.Serialization;

// Angka-angka dapur martabak telur yang bisa disetel tanpa mengubah kode.
[CreateAssetMenu(menuName = "Juragan Martabak/Data Dapur Telur")]
public class DataDapurTelur : ScriptableObject
{
    [Tooltip("Jumlah bola adonan per hari, indeks 0 = Tahap 1.")]
    public int[] stokPerTahap = { 8, 10, 12 };

    [Min(0.05f)] public float durasiKulit = 0.6f;
    [FormerlySerializedAs("durasiSendok")]
    [Tooltip("Lama gundukan bahan naik dari wadah (dan turun lagi).")]
    [Min(0.05f)] public float durasiAngkat = 0.4f;
    [Tooltip("Lama animasi telur pecah di atas kulit.")]
    [Min(0.05f)] public float durasiPecah = 0.6f;
    [Min(0.1f)] public float durasiAduk = 1.5f;
    [Min(0.1f)] public float durasiLipat = 0.6f;

    [Tooltip("Detik dari mentah sampai mulai gosong.")]
    [Min(1f)] public float durasiGoreng = 10f;
    [Range(0f, 1f)] public float batasKurangMatang = 0.4f;
    [Range(0f, 1f)] public float batasMatang = 0.7f;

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

    public int StokHarian(int tahap) => stokPerTahap[Mathf.Clamp(tahap, 1, stokPerTahap.Length) - 1];
}
