using UnityEngine;

// Satu cut scene yang bisa diputar ulang dari aplikasi Cerita di HP-ku.
// Aset diletakkan di Assets/Resources/Cerita; urutan tampil mengikuti nama aset.
[CreateAssetMenu(menuName = "Juragan Martabak/Data Cerita")]
public class DataCerita : ScriptableObject
{
    public string id;
    public string judul;
    public Sprite thumbnail;

    [Header("Event di GamePlay (hari 0 = bukan event)")]
    [Tooltip("Hari event ini muncul sekali di meja depan. Barang Toko yang ceritaSyarat-nya cerita ini terbuka sesudahnya.")]
    public int hari;
    public DataPelanggan tokoh;
    [Tooltip("Gambar khusus tokoh membawa bahan (frame mulut: tutup, sedikit buka, lebar). Kosong = sprite tenang pelanggan biasa.")]
    public Sprite[] potret;
    [Tooltip("Satu baris = satu balon. Awali dengan \"> \" untuk ucapan pemain (Juragan).")]
    [TextArea(2, 4)] public string[] dialog;

    public static DataCerita[] Semua => Resources.LoadAll<DataCerita>("Cerita");
}
