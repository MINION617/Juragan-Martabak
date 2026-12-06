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
        if (GameModeManager.IsRushMode) yield break;   // Rush: tanpa event cerita
        var ev = DataCerita.Semua.FirstOrDefault(c => c.hari == hari && !DataPemain.CeritaTerbuka(c.id));
        if (ev == null || dialog == null) yield break;
        yield return new WaitForSeconds(jedaEvent);
        dialog.Putar(ev);
    }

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
