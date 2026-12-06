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
}
