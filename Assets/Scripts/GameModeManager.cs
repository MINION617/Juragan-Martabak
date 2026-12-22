using UnityEngine;

// Mode permainan yang sedang berjalan, bertahan antar scene (MainMenu -> GamePlay -> MainMenu).
// Mode Rush dipilih dari aplikasi "Mode Rush" di HP-ku; tombol MAIN! selalu mode cerita/harian biasa.
// Mode Rush: pelanggan datang terus dengan cepat, kesabaran turun lebih cepat, bayaran 2x / rendah / denda.
public static class GameModeManager
{
    public static bool IsRushMode { get; private set; }

    // Hari Rush yang sedang dimainkan (1..10). Progres & bintangnya terpisah dari mode cerita (DataPemain.RushTerbuka).
    public static int HariRush { get; private set; }

    // Mode Bebas (terbuka setelah Tamat): satu hari campuran, pagi santai seperti cerita, sore-malam ramai seperti Rush.
    public static bool IsBebasMode { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() { IsRushMode = false; HariRush = 0; IsBebasMode = false; }   // domain reload dimatikan

    public static void MulaiRush(int hari)
    {
        IsRushMode = true;
        IsBebasMode = false;
        HariRush = Mathf.Max(1, hari);
    }

    public static void MulaiBebas()
    {
        IsRushMode = false;
        HariRush = 0;
        IsBebasMode = true;
    }

    public static void KeModeNormal()
    {
        IsRushMode = false;
        HariRush = 0;
        IsBebasMode = false;
    }
}
