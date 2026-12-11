using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Panel developer untuk menguji: F1 = buka/tutup. Hanya ada di Editor & Development Build (tidak ikut build rilis).
// Dibuat otomatis saat gim mulai (objek "DevPanel" di DontDestroyOnLoad), jadi tidak perlu dipasang di scene.
public class DevPanel : MonoBehaviour
{
    const float Lebar = 430f, Tinggi = 720f;

    static DevPanel I;
    bool tampil;
    Rect kotak = new Rect(20f, 120f, Lebar, Tinggi);
    EventSystem esDimatikan;
    GUIStyle jendela, judul, label, tombol, toggle, bahaya;
    readonly System.Collections.Generic.List<Texture2D> tekstur = new System.Collections.Generic.List<Texture2D>();
    float skala = 1f;
    float konfirmasiResetSampai = -1f;   // klik pertama "Reset" = minta konfirmasi selama beberapa detik

    // Warna tema gim (coklat kayu, karamel, krem kertas). Semua pekat, tanpa transparansi.
    static readonly Color CoklatTua = Hex("3B2316"), CoklatBingkai = Hex("1F120B"), CoklatKepala = Hex("6B3A22"),
        Karamel = Hex("C9874A"), KaramelTerang = Hex("E0A468"), KaramelGelap = Hex("9C6332"),
        HijauNyala = Hex("6E9F45"), HijauNyalaTerang = Hex("86B85A"),
        Krem = Hex("FFF1DC"), TeksTombol = Hex("2B170C"), Emas = Hex("FFCF7A"),
        MerahBata = Hex("B5452F"), MerahBataTerang = Hex("CF5A42");

    static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => I = null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Pasang()
    {
        if (I != null || !Debug.isDebugBuild) return;   // Debug.isDebugBuild: selalu true di Editor, false di build rilis
        var go = new GameObject("DevPanel");
        DontDestroyOnLoad(go);
        I = go.AddComponent<DevPanel>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.f1Key.wasPressedThisFrame) tampil = !tampil;

        // Klik di atas panel tidak boleh tembus ke UI gim di bawahnya.
        bool diAtasPanel = tampil && Mouse.current != null && KotakLayar().Contains(LayarKeGui(Mouse.current.position.ReadValue()));
        if (diAtasPanel && esDimatikan == null && EventSystem.current != null)
        {
            esDimatikan = EventSystem.current;
            esDimatikan.enabled = false;
        }
        else if (!diAtasPanel && esDimatikan != null)
        {
            esDimatikan.enabled = true;
            esDimatikan = null;
        }
    }

    void OnDisable()
    {
        if (esDimatikan != null) esDimatikan.enabled = true;
        esDimatikan = null;
    }

    void OnDestroy()
    {
        foreach (var t in tekstur) if (t != null) Destroy(t);
        tekstur.Clear();
    }

    // Tekstur kecil berbingkai untuk latar gaya (9-slice lewat GUIStyle.border); kepala = pita warna di atas (jendela).
    Texture2D Tekstur(Color isi, Color bingkai, int tebal = 2, Color? kepala = null, int tinggiKepala = 0)
    {
        const int n = 64;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Point };
        var px = new Color[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                bool tepi = x < tebal || y < tebal || x >= n - tebal || y >= n - tebal;
                bool atas = kepala.HasValue && y >= n - tinggiKepala;   // baris tekstur dari bawah
                px[y * n + x] = tepi ? bingkai : atas ? kepala.Value : isi;
            }
        t.SetPixels(px);
        t.Apply();
        tekstur.Add(t);
        return t;
    }

    static void Warna(GUIStyle _, Texture2D bg, Color teks, GUIStyleState s)
    {
        s.background = bg;
        s.textColor = teks;
    }

    // Koordinat GUI (asal kiri atas, sudah diskalakan) dari posisi layar Input System (asal kiri bawah).
    Vector2 LayarKeGui(Vector2 p) => new Vector2(p.x, Screen.height - p.y) / skala;
    Rect KotakLayar() => kotak;

    void OnGUI()
    {
        if (!tampil) return;
        skala = Mathf.Max(0.5f, Screen.height / 1080f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(skala, skala, 1f));
        SiapkanGaya();
        GUI.depth = -1000;
        kotak = GUI.Window(917, kotak, Isi, "Panel Developer  (F1 tutup)", jendela);
    }

    void SiapkanGaya()
    {
        if (jendela != null && jendela.normal.background != null) return;

        // Jendela: latar coklat tua pekat, pita kepala coklat untuk judul (dipakai saat fokus maupun tidak)
        const int kepala = 30;
        var bgJendela = Tekstur(CoklatTua, CoklatBingkai, 3, CoklatKepala, kepala - 3);
        jendela = new GUIStyle(GUI.skin.window)
        {
            fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperCenter,
            border = new RectOffset(4, 4, kepala, 4), padding = new RectOffset(14, 14, kepala + 10, 12),
            contentOffset = new Vector2(0f, -(kepala + 10) + 5f),   // judul ditarik naik ke pita kepala
        };
        Warna(jendela, bgJendela, Krem, jendela.normal);
        Warna(jendela, bgJendela, Krem, jendela.onNormal);
        Warna(jendela, bgJendela, Krem, jendela.focused);
        Warna(jendela, bgJendela, Krem, jendela.onFocused);

        judul = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, margin = new RectOffset(0, 0, 6, 2) };
        judul.normal.textColor = Emas;
        label = new GUIStyle(GUI.skin.label) { fontSize = 16, richText = true };
        label.normal.textColor = Krem;

        // Tombol karamel: lebih terang saat kursor di atas, lebih gelap saat ditekan
        tombol = new GUIStyle(GUI.skin.button)
        {
            fontSize = 16, fontStyle = FontStyle.Bold, fixedHeight = 34,
            border = new RectOffset(3, 3, 3, 3), margin = new RectOffset(3, 3, 3, 3),
        };
        Warna(tombol, Tekstur(Karamel, CoklatBingkai), TeksTombol, tombol.normal);
        Warna(tombol, Tekstur(KaramelTerang, CoklatBingkai), TeksTombol, tombol.hover);
        Warna(tombol, Tekstur(KaramelGelap, CoklatBingkai), Krem, tombol.active);

        // Tombol bahaya (konfirmasi reset): merah bata
        bahaya = new GUIStyle(tombol);
        Warna(bahaya, Tekstur(MerahBata, CoklatBingkai), Krem, bahaya.normal);
        Warna(bahaya, Tekstur(MerahBataTerang, CoklatBingkai), Krem, bahaya.hover);
        Warna(bahaya, Tekstur(KaramelGelap, CoklatBingkai), Krem, bahaya.active);

        // Saklar = tombol; menyala = hijau
        toggle = new GUIStyle(tombol) { alignment = TextAnchor.MiddleCenter };
        Warna(toggle, Tekstur(HijauNyala, CoklatBingkai), Krem, toggle.onNormal);
        Warna(toggle, Tekstur(HijauNyalaTerang, CoklatBingkai), Krem, toggle.onHover);
        Warna(toggle, Tekstur(KaramelGelap, CoklatBingkai), Krem, toggle.onActive);
    }

    void Isi(int id)
    {
        var hari = HariGim.I;
        var jam = FindAnyObjectByType<GameClock>();
        string mode = GameModeManager.IsRushMode ? $"<color=#ff8a65>Rush Hari {GameModeManager.HariRush}</color>" : "Santai";

        GUILayout.Label($"Scene: <b>{SceneManager.GetActiveScene().name}</b>   Mode: <b>{mode}</b>", label);
        GUILayout.Label($"Hari: <b>{DataPemain.HariIni}</b> (terbuka {DataPemain.HariTerbuka}{(DataPemain.HariTertahan ? ", syarat belum lengkap" : "")}, Rush {DataPemain.RushTerbuka})" +
                        (jam != null ? $"   Jam: <b>{jam.GameHour:0.0}</b>{(jam.IsOpen ? "" : " (tutup)")}" : ""), label);
        GUILayout.Label($"Uang: <b>Rp {HudUang.FormatAngka(DataPemain.Uang)}</b>   timeScale: <b>{Time.timeScale:0.##}x</b>", label);

        GUILayout.Space(8);
        GUILayout.Label("Uang", judul);
        DataPemain.UangTakTerbatas = GUILayout.Toggle(DataPemain.UangTakTerbatas,
            DataPemain.UangTakTerbatas ? "Uang tanpa batas: NYALA" : "Uang tanpa batas: MATI", toggle);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("+10 rb", tombol)) DataPemain.TambahUang(10000);
        if (GUILayout.Button("+100 rb", tombol)) DataPemain.TambahUang(100000);
        if (GUILayout.Button("+1 jt", tombol)) DataPemain.TambahUang(1000000);
        if (GUILayout.Button("Jadi 0", tombol)) DataPemain.TambahUang(-DataPemain.Uang);
        GUILayout.EndHorizontal();

        GUILayout.Space(8);
        GUILayout.Label("Hari (di GamePlay)", judul);
        GUI.enabled = hari != null;
        if (GUILayout.Button("Akhiri hari sekarang", tombol)) hari.PaksaTutup();
        GUILayout.BeginHorizontal();
        GUI.enabled = jam != null && jam.IsOpen;
        if (GUILayout.Button("Maju 1 jam", tombol)) jam.MajuJam(1f);
        GUI.enabled = AntreanPelanggan.I != null;
        if (GUILayout.Button("Pelanggan datang", tombol)) AntreanPelanggan.I.DatangkanSekarang();
        GUILayout.EndHorizontal();

        // Pesanan pelanggan langsung selesai (nilai Sempurna, dibayar seperti biasa) tanpa membuat martabak.
        var antre = AntreanPelanggan.I;
        var menunggu = antre != null ? antre.Antre.ToList() : new System.Collections.Generic.List<Pelanggan>();
        var sasaran = antre != null && antre.Dipilih != null && antre.Dipilih.Menunggu ? antre.Dipilih : menunggu.FirstOrDefault();
        GUILayout.BeginHorizontal();
        GUI.enabled = sasaran != null;
        if (GUILayout.Button(sasaran != null ? $"Selesaikan {sasaran.Tokoh?.nama ?? "pesanan"}" : "Selesaikan pesanan", tombol))
            sasaran.DevSelesaikan();
        GUI.enabled = menunggu.Count > 0;
        if (GUILayout.Button($"Selesaikan semua ({menunggu.Count})", tombol))
            foreach (var p in menunggu) p.DevSelesaikan();
        GUILayout.EndHorizontal();
        GUI.enabled = true;

        GUILayout.Space(8);
        GUILayout.Label("Kecepatan waktu", judul);
        GUILayout.BeginHorizontal();
        foreach (float k in new[] { 0.5f, 1f, 2f, 4f, 8f })
            if (GUILayout.Button(k + "x", tombol)) Time.timeScale = k;
        GUILayout.EndHorizontal();

        GUILayout.Space(8);
        GUILayout.Label("Progres", judul);
        if (GUILayout.Button("Buka semua hari + barang Toko", tombol))
        {
            DataPemain.DevBukaSemuaHari();
            var rush = FindAnyObjectByType<PilihHariUI>();   // kalau aplikasi Mode Rush sedang terbuka, segarkan kartunya
            if (rush != null) rush.Buka();
        }
        if (DataPemain.HariTertahan && GUILayout.Button($"Lengkapi syarat Hari {DataPemain.HariTerbuka} (Rush + barang)", tombol))
            DataPemain.DevLengkapiSyarat();
        if (GUILayout.Button("Ke Menu Pagi", tombol))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }

        // Reset = hapus seluruh simpanan (uang, hari, bintang, Rush, barang, cerita) lalu kembali ke Menu Pagi.
        bool minta = Time.realtimeSinceStartup < konfirmasiResetSampai;
        if (GUILayout.Button(minta ? "Yakin? Klik lagi untuk RESET" : "Reset semua data", minta ? bahaya : tombol))
        {
            if (!minta) konfirmasiResetSampai = Time.realtimeSinceStartup + 3f;
            else
            {
                konfirmasiResetSampai = -1f;
                DataPemain.UangTakTerbatas = false;
                DataPemain.HapusSemua();
                GameModeManager.KeModeNormal();
                Time.timeScale = 1f;
                SceneManager.LoadScene("MainMenu");
            }
        }

        GUI.DragWindow(new Rect(0, 0, Lebar, 24));
    }
}
