using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;

// Satu hari di GamePlay: siapkan hari (stok, kotak), putar event cerita hari itu, dan tampilkan Tutup Hari
// setelah warung tutup dan pelanggan terakhir pergi.
public class HariGim : MonoBehaviour
{
    [SerializeField] GameClock jam;
    [SerializeField] TMP_Text teksHari;
    [SerializeField] DialogCerita dialog;
    [SerializeField] PanelTutupHari panelTutup;
    [Tooltip("Untung bersih untuk 3 bintang, indeks 0 = hari 1; lewat ujung memakai angka terakhir. 60% = 2 bintang, ada yang dilayani = 1.")]
    [SerializeField] int[] targetPerHari = { 80000, 90000, 100000, 110000, 120000, 130000, 140000, 150000, 160000, 170000 };
    [SerializeField, Min(0f)] float jedaEvent = 1.5f;
    [Tooltip("Kurir kiriman Toko (Bang Udin): datang di awal hari bila ada topping/dekorasi yang baru dibeli.")]
    [SerializeField] DataPelanggan kurir;
    [Tooltip("Mode Rush: pendapatan (bayaran dikurangi denda) untuk 3 bintang, indeks 0 = hari 1. 60% = 2 bintang, ada yang dilayani = 1.")]
    [SerializeField] int[] targetRushPerHari = { 300000, 330000, 360000, 390000, 420000, 450000, 480000, 510000, 540000, 570000 };

    // Diisi Pelanggan; dikosongkan tiap hari mulai.
    public static int Dilayani, Kabur, Pendapatan;

    int hari, uangAwal;
    bool tutup, paksa;

    public static HariGim I { get; private set; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => I = null;
    void OnDestroy() { if (I == this) I = null; }

    // Panel developer: tutup warung sekarang dan tampilkan ringkasan walau pelanggan masih ada.
    public void PaksaTutup()
    {
        if (tutup) return;
        paksa = true;
        jam.TutupSekarang();
    }

    void Awake()
    {
        I = this;
        hari = DataPemain.HariIni;
        Dilayani = Kabur = Pendapatan = 0;
        uangAwal = DataPemain.Uang;
        BakiAdonan.IsiUlang();
        KotakSiap.Daftar.Clear();
        if (teksHari != null) teksHari.text = (GameModeManager.IsRushMode ? "Rush Hari " : "Hari ") + hari;
    }

    IEnumerator Start()
    {
        if (GameModeManager.IsRushMode || dialog == null) yield break;   // Rush: tanpa event cerita & kiriman
        var ev = DataCerita.Semua.FirstOrDefault(c => c.hari == hari && !DataPemain.CeritaTerbuka(c.id));
        if (ev != null)
        {
            yield return new WaitForSeconds(jedaEvent);
            dialog.Putar(ev);
        }
        yield return AntarKiriman();
    }

    // Bang Udin mengantar barang yang dibeli di Toko, sesudah cutscene/tutorial/event hari ini selesai.
    IEnumerator AntarKiriman()
    {
        if (kurir == null || !DataPemain.AdaKiriman) yield break;
        yield return new WaitForSeconds(jedaEvent);
        while (OpeningCutsceneManager.Berjalan || TutorialAbahManager.AdaTutorial || dialog.Tampil) yield return null;
        yield return new WaitForSeconds(0.6f);
        while (dialog.Tampil) yield return null;
        if (!DataPemain.AdaKiriman) yield break;

        var semua = DataItemToko.Semua;
        var barang = DataPemain.AmbilKiriman().Select(id => semua.FirstOrDefault(i => i.id == id)).Where(i => i != null).ToList();
        if (barang.Count == 0) yield break;
        var topping = barang.Where(i => i.kategori == KategoriItem.Topping).Select(i => i.nama).ToList();
        var dekor = barang.Where(i => i.kategori == KategoriItem.Dekorasi).Select(i => i.nama).ToList();

        var baris = new System.Collections.Generic.List<string> { "Permisi, Juragan! Kiriman dari Toko sudah sampai, nih." };
        if (topping.Count > 0)
            baris.Add($"Ini {Gabung(topping)}. Sudah saya taruh di dapur, tinggal dipakai.");
        if (dekor.Count > 0)
            baris.Add($"Terus ada {Gabung(dekor)}. Pasangnya lewat tombol Dekorasi di Menu Pagi, ya.");
        baris.Add("> Makasih, Bang Udin!");
        baris.Add("Sama-sama! Kalau belanja lagi, saya yang antar. Semoga laris!");

        var kiriman = ScriptableObject.CreateInstance<DataCerita>();
        kiriman.name = "KirimanToko";
        kiriman.id = "";   // tidak masuk daftar Cerita
        kiriman.judul = "Kiriman Toko";
        kiriman.tokoh = kurir;
        kiriman.dialog = baris.ToArray();
        dialog.Putar(kiriman, true);
        while (dialog.Tampil) yield return null;
        Destroy(kiriman);
    }

    static string Gabung(System.Collections.Generic.List<string> nama) =>
        nama.Count == 1 ? nama[0] : string.Join(", ", nama.Take(nama.Count - 1)) + " sama " + nama[nama.Count - 1];

    void Update()
    {
        if (tutup || jam.IsOpen || (dialog != null && dialog.Tampil)) return;
        if (!paksa && AntreanPelanggan.I != null && AntreanPelanggan.I.AdaPelanggan) return;
        tutup = true;
        int untung = DataPemain.Uang - uangAwal;
        if (GameModeManager.IsRushMode)
            panelTutup.TampilRush(hari, Dilayani, Kabur, Pendapatan, untung, Bintang(Pendapatan, targetRushPerHari));
        else
            panelTutup.Tampil(hari, Dilayani, Kabur, Pendapatan, untung, Bintang(untung, targetPerHari));
    }

    int Bintang(int nilai, int[] targetHari)
    {
        int target = targetHari[Mathf.Clamp(hari, 1, targetHari.Length) - 1];
        return nilai >= target ? 3 : nilai >= target * 0.6f ? 2 : Dilayani > 0 ? 1 : 0;
    }
}
