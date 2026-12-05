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

    // Diisi Pelanggan; dikosongkan tiap hari mulai.
    public static int Dilayani, Kabur, Pendapatan;

    int hari, uangAwal;
    bool tutup;

    void Awake()
    {
        hari = DataPemain.HariIni;
        Dilayani = Kabur = Pendapatan = 0;
        uangAwal = DataPemain.Uang;
        BakiAdonan.IsiUlang();
        KotakSiap.Daftar.Clear();
        if (teksHari != null) teksHari.text = "Hari " + hari;
    }

    IEnumerator Start()
    {
        var ev = DataCerita.Semua.FirstOrDefault(c => c.hari == hari && !DataPemain.CeritaTerbuka(c.id));
        if (ev == null || dialog == null) yield break;
        yield return new WaitForSeconds(jedaEvent);
        dialog.Putar(ev);
    }

    void Update()
    {
        if (tutup || jam.IsOpen || (dialog != null && dialog.Tampil)) return;
        if (AntreanPelanggan.I != null && AntreanPelanggan.I.AdaPelanggan) return;
        tutup = true;
        int untung = DataPemain.Uang - uangAwal;
        panelTutup.Tampil(hari, Dilayani, Kabur, Pendapatan, untung, Bintang(untung));
    }

    int Bintang(int untung)
    {
        int target = targetPerHari[Mathf.Clamp(hari, 1, targetPerHari.Length) - 1];
        return untung >= target ? 3 : untung >= target * 0.6f ? 2 : Dilayani > 0 ? 1 : 0;
    }
}
