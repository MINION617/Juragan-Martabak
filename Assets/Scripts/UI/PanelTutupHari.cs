using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ringkasan akhir hari. Lanjut = simpan bintang, buka hari berikutnya, kembali ke Menu Pagi.
public class PanelTutupHari : MonoBehaviour
{
    [SerializeField] TMP_Text judul, rincian;
    [SerializeField] Image[] bintang;
    [SerializeField] Sprite bintangIsi, bintangKosong;
    [SerializeField] string sceneMenuPagi = "MainMenu";

    [Header("Riwayat pendapatan (mode santai)")]
    [Tooltip("Struk di kanan kartu; disembunyikan di Mode Rush.")]
    [SerializeField] GameObject strukRiwayat;
    [SerializeField] TMP_Text isiRiwayat, totalPendapatan;
    [Tooltip("Baris hari terbanyak di struk; hari yang lebih lama digabung jadi satu baris.")]
    [SerializeField, Min(2)] int barisRiwayatMaks = 7;

    int hari, jumlahBintang, pendapatanBebas, bonusBebas;
    bool rush, bebas;

    // Mode Bebas: bonus 10 rb per bintang, +25 rb kalau pecah rekor pendapatan.
    const int BonusPerBintang = 10000, BonusRekor = 25000;

    public void Tampil(int hari, int dilayani, int kabur, int pendapatan, int untung, int jumlahBintang)
    {
        this.hari = hari;
        this.jumlahBintang = jumlahBintang;
        rush = bebas = false;
        judul.text = $"Hari {hari} Selesai";
        rincian.text = $"Pelanggan dilayani<pos=62%>{dilayani}\nPelanggan kabur<pos=62%>{kabur}\nPendapatan<pos=62%>Rp {HudUang.FormatAngka(pendapatan)}\n" +
                       $"Belanja bahan<pos=62%>Rp {HudUang.FormatAngka(Mathf.Max(0, pendapatan - untung))}\n<b>Untung bersih<pos=62%>{(untung < 0 ? "-" : "")}Rp {HudUang.FormatAngka(Mathf.Abs(untung))}</b>";
        for (int i = 0; i < bintang.Length; i++) bintang[i].sprite = i < jumlahBintang ? bintangIsi : bintangKosong;
        DataPemain.CatatPendapatanHari(hari, pendapatan);   // dicatat sekarang, supaya tidak hilang kalau gim ditutup sebelum lanjut
        TampilRiwayat(hari);
        gameObject.SetActive(true);
        DataSuara.Putar(Suara.TutupHari);
        transform.SetAsLastSibling();
    }

    // Struk: pendapatan tiap hari yang sudah selesai (hari ini ditebalkan) + total semua hari.
    void TampilRiwayat(int hariIni)
    {
        if (strukRiwayat != null) strukRiwayat.SetActive(true);
        if (isiRiwayat == null) return;
        var baris = new System.Collections.Generic.List<string>();
        int n = DataPemain.JumlahHariTercatat;
        int mulai = 1;
        if (n > barisRiwayatMaks)
        {
            // hari-hari lama digabung supaya struk tidak meluber
            mulai = n - barisRiwayatMaks + 2;
            int lama = 0;
            for (int h = 1; h < mulai; h++) lama += Mathf.Max(0, DataPemain.PendapatanHari(h));
            baris.Add($"Hari 1-{mulai - 1}<pos=48%>Rp {HudUang.FormatAngka(lama)}");
        }
        for (int h = mulai; h <= n; h++)
        {
            int x = DataPemain.PendapatanHari(h);
            string teks = $"Hari {h}<pos=48%>{(x < 0 ? "-" : "Rp " + HudUang.FormatAngka(x))}";
            baris.Add(h == hariIni ? $"<b><color=#B5452F>{teks}</color></b>" : teks);
        }
        isiRiwayat.text = string.Join("\n", baris);
        if (totalPendapatan != null) totalPendapatan.text = $"Total<pos=40%>Rp {HudUang.FormatAngka(DataPemain.TotalPendapatan())}";
    }

    // Ringkasan Mode Rush: bintang dari pendapatan bersih denda; selesai = buka hari Rush berikutnya di HP-ku.
    public void TampilRush(int hari, int dilayani, int kabur, int pendapatan, int untung, int jumlahBintang)
    {
        this.hari = hari;
        this.jumlahBintang = jumlahBintang;
        rush = true;
        bebas = false;
        if (strukRiwayat != null) strukRiwayat.SetActive(false);   // riwayat hanya untuk mode santai
        judul.text = $"Rush Hari {hari} Selesai";
        string Rp(int x) => $"{(x < 0 ? "-" : "")}Rp {HudUang.FormatAngka(Mathf.Abs(x))}";
        string buka = hari < DataPemain.HariCerita && hari >= DataPemain.RushTerbuka ? $"\n<color=#2E8B3A>Rush Hari {hari + 1} terbuka!</color>" : "";
        rincian.text = $"Pelanggan dilayani<pos=62%>{dilayani}\nPelanggan kabur<pos=62%>{kabur}\n<b>Pendapatan Rush<pos=62%>{Rp(pendapatan)}</b>\n" +
                       $"Perubahan saldo<pos=62%>{Rp(untung)}{buka}";
        for (int i = 0; i < bintang.Length; i++) bintang[i].sprite = i < jumlahBintang ? bintangIsi : bintangKosong;
        gameObject.SetActive(true);
        DataSuara.Putar(Suara.TutupHari);
        transform.SetAsLastSibling();
    }

    // Ringkasan Mode Bebas: bintang dari untung bersih, rekor pendapatan per hari, bonus uang.
    public void TampilBebas(int hari, int dilayani, int kabur, int pendapatan, int untung, int jumlahBintang)
    {
        this.hari = hari;
        this.jumlahBintang = jumlahBintang;
        rush = false;
        bebas = true;
        pendapatanBebas = pendapatan;
        bool rekor = pendapatan > DataPemain.RekorBebas;
        bonusBebas = jumlahBintang * BonusPerBintang + (rekor ? BonusRekor : 0);
        if (strukRiwayat != null) strukRiwayat.SetActive(false);
        judul.text = $"Bebas Hari {hari} Selesai";
        string Rp(int x) => $"{(x < 0 ? "-" : "")}Rp {HudUang.FormatAngka(Mathf.Abs(x))}";
        string teksRekor = rekor ? "<color=#2E8B3A>REKOR BARU!</color>" : $"Rekor<pos=62%>{Rp(DataPemain.RekorBebas)}";
        rincian.text = $"Pelanggan dilayani<pos=62%>{dilayani}\nPelanggan kabur<pos=62%>{kabur}\nPendapatan<pos=62%>{Rp(pendapatan)}\n" +
                       $"<b>Untung bersih<pos=62%>{Rp(untung)}</b>\n{teksRekor}\nBonus<pos=62%>+{Rp(bonusBebas)}";
        for (int i = 0; i < bintang.Length; i++) bintang[i].sprite = i < jumlahBintang ? bintangIsi : bintangKosong;
        gameObject.SetActive(true);
        DataSuara.Putar(Suara.TutupHari);
        transform.SetAsLastSibling();
    }

    public void Lanjut()
    {
        if (bebas)
        {
            DataPemain.SelesaiBebas(pendapatanBebas, jumlahBintang, bonusBebas);
            GameModeManager.KeModeNormal();
        }
        else if (rush)
        {
            DataPemain.SelesaiRush(hari, jumlahBintang);   // progres cerita tidak berubah
            GameModeManager.KeModeNormal();
        }
        else DataPemain.SelesaiHari(hari, jumlahBintang);
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneMenuPagi);
    }
}
