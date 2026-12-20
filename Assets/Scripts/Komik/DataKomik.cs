using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum LayoutHalamanKomik
{
    TopWide3,
    Flashback3,
    BottomWide3,
    Grid4
}

public enum EfekPanelKomik
{
    None,
    ZoomPunch,
    Shake
}

public enum TipeBalonKomik
{
    Dialog,
    Pemain,
    Narasi
}

public enum ArahEkorBalon
{
    None,
    BottomLeft,
    BottomRight,
    Left,
    Right
}

[Serializable]
public class PanelKomikData
{
    public Sprite gambar;
    [Tooltip("Titik fokus crop gambar (0..1, default 0.5, 0.5).")]
    public Vector2 fokus = new Vector2(0.5f, 0.5f);
    public EfekPanelKomik efek = EfekPanelKomik.None;
    public bool mulaiSepia;
    [Tooltip("Opsional: cap pojok kiri atas (mis. KILAS BALIK · MARTABAK DUA SEKAWAN).")]
    public string capKilasBalik;
    [Tooltip("Tulisan efek suara (TIN TIN!, KWEK!) yang meletup keluar saat panel muncul, plus bunyinya.")]
    public List<EfekTulisanKomik> efekTulisan = new List<EfekTulisanKomik>();
}

public enum BunyiKomik { None, Klakson, Ting, Kwek, Krincing, Desis, Deg, Lari, Klontang, Motor, Tok, Jangkrik, Tepuk, Taraa }

[Serializable]
public class EfekTulisanKomik
{
    public string teks = "TIN TIN!";
    [Tooltip("Posisi di atas gambar panel (0..1, kiri bawah = 0,0).")]
    public Vector2 posisi = new Vector2(0.5f, 0.5f);
    [Tooltip("Kemiringan (derajat).")]
    public float miring;
    public float ukuran = 96f;
    public Color warna = new Color(1f, 0.86f, 0.2f);
    public BunyiKomik bunyi;
    [Tooltip("Opsional: file suara asli (mengganti bunyi buatan).")]
    public AudioClip clip;
    [Tooltip("Jeda sebelum muncul (detik), untuk beberapa tulisan berurutan.")]
    public float jeda;
}

[Serializable]
public class HalamanKomikData
{
    public LayoutHalamanKomik layout = LayoutHalamanKomik.TopWide3;
    public List<PanelKomikData> panel = new List<PanelKomikData>();
}

[Serializable]
public class BalonKomikData
{
    public TipeBalonKomik tipe = TipeBalonKomik.Dialog;
    public string pembicara;
    public Color warnaTag = Color.white;
    public Color warnaTeksTag = new Color(0.05f, 0.05f, 0.07f, 1f);
    [TextArea(2, 4)] public string teks;
    public ArahEkorBalon ekor = ArahEkorBalon.None;

    [Header("Posisi di dalam slot panel (0..1)")]
    public Vector2 anchor = new Vector2(0.06f, 0.88f);
    public Vector2 pivot = new Vector2(0f, 1f);
    public float lebarMaks = 520f;
}

[Serializable]
public class LangkahKomikData
{
    public int halaman;
    [Tooltip("Indeks panel yang baru dibuka pada langkah ini (-1 jika tetap di panel aktif).")]
    public int bukaPanel = -1;
    [Tooltip("Indeks panel yang sedang aktif disorot (jika bukaPanel >= 0, otomatis memakai bukaPanel).")]
    public int panelAktif;
    public bool sfxImpact;
    [Tooltip("Indeks panel yang memudar dari sepia kembali berwarna (-1 = tidak ada).")]
    public int pulihkanWarnaPanel = -1;
    public bool bersihkanBalonPanel;
    public bool adaBalon = true;
    public BalonKomikData balon = new BalonKomikData();
}

/// <summary>
/// Satu bab komik cutscene bergaya Zenless Zone Zero.
/// Disimpan di Assets/Resources/Komik/ agar mudah dimuat otomatis di awal hari maupun dari aplikasi Cerita HP-ku.
/// </summary>
[CreateAssetMenu(menuName = "Juragan Martabak/Data Komik ZZZ")]
public class DataKomik : ScriptableObject
{
    public string id;
    public string tagHari = "HARI 01";
    public string judul = "Kios Abah Buka Lagi";
    [Tooltip("Hari cerita saat komik ini diputar otomatis (0 = tidak diputar otomatis di awal hari, mis. Tamat).")]
    public int hari;
    [Tooltip("Khusus Hari 1: jika true, komik 2 halaman ini menggantikan dialog Opening_Day1 lama agar tidak dobel.")]
    public bool gantikanOpeningHari1;
    [Tooltip("Jika true, bab inti menggantikan dialog meja event hari itu (mis. Hari 6 & Hari 9).")]
    public bool adalahBabInti;
    [Tooltip("Opsional: BGM khusus saat komik diputar (kosong = BGM gameplay tetap jalan).")]
    public AudioClip bgmKhusus;

    public List<HalamanKomikData> halaman = new List<HalamanKomikData>();
    public List<LangkahKomikData> langkah = new List<LangkahKomikData>();

    public const string IdProlog = "komik_h00";
    public static DataKomik Prolog => UntukId(IdProlog);
    // Komik penutup untuk DataCerita "Tamat" / "TamatRendah".
    public static string IdPenutup(string idCerita) => "komik_" + idCerita.ToLowerInvariant();
    public static DataKomik Penutup(string idCerita)
    {
        var k = UntukId(IdPenutup(idCerita));
        return k != null && k.SiapDiputar ? k : null;
    }

    public static DataKomik[] Semua => Resources.LoadAll<DataKomik>("Komik");

    public static DataKomik UntukHari(int nomorHari)
    {
        if (nomorHari <= 0) return null;
        return Semua.FirstOrDefault(k => k != null && k.hari == nomorHari && k.halaman.Count > 0 && k.langkah.Count > 0);
    }

    public static DataKomik UntukId(string cariId)
    {
        if (string.IsNullOrEmpty(cariId)) return null;
        return Semua.FirstOrDefault(k => k != null && string.Equals(k.id, cariId, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Cek apakah minimal panel pertama di halaman 1 sudah terisi sprite (siap diputar).</summary>
    public bool SiapDiputar =>
        halaman != null && halaman.Count > 0 &&
        halaman[0].panel != null && halaman[0].panel.Count > 0 &&
        halaman[0].panel[0].gambar != null &&
        langkah != null && langkah.Count > 0;
}
