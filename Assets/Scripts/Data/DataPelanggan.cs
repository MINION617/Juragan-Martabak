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

    // Suara karakter (Assets/Audio/Voice/<id>/). Kosong = pakai SFX generik (PelangganKecewa / PelangganKabur).
    [Header("Suara Ekspresi")]
    [Tooltip("Saat datang / memesan (diputar sesudah lonceng pintu).")]
    public AudioClip[] suaraSapa = new AudioClip[0];
    [Tooltip("Nilai Sempurna / Bagus (diputar sesudah ka-ching kasir).")]
    public AudioClip[] suaraSenang = new AudioClip[0];
    [Tooltip("Nilai Cukup / Gagal.")]
    public AudioClip[] suaraKecewa = new AudioClip[0];
    [Tooltip("Kesabaran < 15% & kabur. Elemen TERAKHIR = kalimat pergi (khusus saat kabur).")]
    public AudioClip[] suaraMarah = new AudioClip[0];

    public static AudioClip Acak(AudioClip[] daftar, int dari = 0, int sampai = -1)
    {
        if (daftar == null || daftar.Length == 0) return null;
        if (sampai < 0 || sampai > daftar.Length) sampai = daftar.Length;
        if (dari >= sampai) return daftar[daftar.Length - 1];
        return daftar[Random.Range(dari, sampai)];
    }

    // Marah saat menunggu: semua kecuali kalimat pergi (elemen terakhir). Kabur: kalimat pergi.
    public AudioClip SuaraMarahMenunggu => suaraMarah != null && suaraMarah.Length > 1 ? Acak(suaraMarah, 0, suaraMarah.Length - 1) : Acak(suaraMarah);
    public AudioClip SuaraPergi => suaraMarah != null && suaraMarah.Length > 0 ? suaraMarah[suaraMarah.Length - 1] : null;

    // Mode cerita: obrolan di balon besar sebelum pelanggan menyebut pesanan (HariGim.Ngobrol).
    [System.Serializable]
    public class Obrolan
    {
        [Tooltip("Obrolan ini baru muncul mulai hari cerita ini. 11 = hanya di Mode Bebas (sesudah tamat).")]
        [Min(1)] public int dariHari = 1;
        [Tooltip("Satu baris = satu balon. Awali dengan \"> \" untuk ucapan pemain.")]
        [TextArea(3, 8)] public string isi;
    }
    public Obrolan[] obrolan = new Obrolan[0];
}
