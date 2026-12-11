using UnityEngine;

// Satu tokoh pelanggan: frame wajah untuk tiap suasana. Mulut diurutkan tutup -> setengah -> lebar (2 atau 3 frame).
[CreateAssetMenu(menuName = "Juragan Martabak/Data Pelanggan")]
public class DataPelanggan : ScriptableObject
{
    public string nama;
    public Sprite[] tenang;   // tutup, setengah buka, buka lebar
    public Sprite kedip;
    public Sprite[] senang;   // tutup, buka (setengah buka bila ada)
    public Sprite[] kesal;
    [Tooltip("Opsional: mata terpejam senang (tertawa / puas). Kosong = tidak dipakai.")]
    public Sprite kedipSenang;
    [Tooltip("Opsional: mata terpejam kesal (\"hmph\"). Kosong = tidak dipakai.")]
    public Sprite kedipKesal;

    // Mode cerita: obrolan di balon besar sebelum pelanggan menyebut pesanan (HariGim.Ngobrol).
    [System.Serializable]
    public class Obrolan
    {
        [Tooltip("Obrolan ini baru muncul mulai hari cerita ini.")]
        [Min(1)] public int dariHari = 1;
        [Tooltip("Satu baris = satu balon. Awali dengan \"> \" untuk ucapan pemain.")]
        [TextArea(3, 8)] public string isi;
    }
    public Obrolan[] obrolan = new Obrolan[0];
}
