using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ringkasan akhir hari. Lanjut = simpan bintang, buka hari berikutnya, kembali ke Menu Pagi.
public class PanelTutupHari : MonoBehaviour
{
    // Bagian yang sama di buku (Mode Cerita) dan papan (Mode Rush & Bebas).
    [System.Serializable]
    class Halaman
    {
        public GameObject akar;
        public TMP_Text judul, dilayani, kabur, pendapatan, untung;
        public Image[] bintang;
        [Tooltip("Posisi Y tombol lanjut untuk halaman ini.")]
        public float yTombol;
    }

    [SerializeField] Halaman buku, papan;
    [SerializeField] RectTransform tombolLanjut;
    [SerializeField] Sprite bintangIsi, bintangKosong;
    [SerializeField] string sceneMenuPagi = "MainMenu";

    [Header("Buku: belanja & riwayat pendapatan")]
    [SerializeField] TMP_Text belanja;
    [Tooltip("Satu baris per hari; kalau harinya lebih banyak, hari-hari lama digabung jadi satu baris.")]
    [SerializeField] TMP_Text[] namaHari, nilaiHari;
    [SerializeField] GameObject[] pemisahHari;
    [SerializeField] RectTransform sorotHari;
    [SerializeField] TMP_Text totalOmzet;

    [Header("Papan: Rush & Bebas")]
    [SerializeField] TMP_Text labelPendapatan;
    [SerializeField] TMP_Text labelUntung, teksPita;
    [SerializeField] GameObject pita, gembok;
    [Tooltip("Konfeti dan kilau, hanya untuk 3 bintang.")]
    [SerializeField] GameObject[] pesta;
    [Tooltip("Hanya kalau saldo / untung tidak minus.")]
    [SerializeField] GameObject[] aksenHijau;

    static readonly Color Untung = new Color32(0x27, 0x51, 0x11, 255), Rugi = new Color32(0xB0, 0x2A, 0x1E, 255);

    int hari, jumlahBintang, pendapatanBebas, bonusBebas;
    bool rush, bebas;

    // Mode Bebas: bonus 10 rb per bintang, +25 rb kalau pecah rekor pendapatan.
    const int BonusPerBintang = 10000, BonusRekor = 25000;

    static string Rp(int x) => $"{(x < 0 ? "-" : "")}Rp {HudUang.FormatAngka(Mathf.Abs(x))}";

    void Buka(Halaman h, string judul, int dilayani, int kabur, int pendapatan)
    {
        buku.akar.SetActive(h == buku);
        papan.akar.SetActive(h == papan);
        h.judul.text = judul;
        h.dilayani.text = $"{dilayani} dilayani";
        h.kabur.text = $"{kabur} kabur";
        h.pendapatan.text = Rp(pendapatan);
        for (int i = 0; i < h.bintang.Length; i++) h.bintang[i].sprite = i < jumlahBintang ? bintangIsi : bintangKosong;
        tombolLanjut.anchoredPosition = new Vector2(0f, h.yTombol);
        gameObject.SetActive(true);
        DataSuara.Putar(Suara.TutupHari);
        transform.SetAsLastSibling();
    }

    public void Tampil(int hari, int dilayani, int kabur, int pendapatan, int untung, int jumlahBintang)
    {
        this.hari = hari;
        this.jumlahBintang = jumlahBintang;
        rush = bebas = false;
        belanja.text = Rp(-Mathf.Max(0, pendapatan - untung));
        buku.untung.text = Rp(untung);
        buku.untung.color = untung < 0 ? Rugi : Untung;
        DataPemain.CatatPendapatanHari(hari, pendapatan);   // dicatat sekarang, supaya tidak hilang kalau gim ditutup sebelum lanjut
        TampilRiwayat(hari);
        Buka(buku, $"Hari {hari} Selesai", dilayani, kabur, pendapatan);
    }

    // Halaman kanan buku: pendapatan tiap hari yang sudah selesai (hari ini disorot) + total semua hari.
    void TampilRiwayat(int hariIni)
    {
        int n = DataPemain.JumlahHariTercatat, muat = namaHari.Length;
        int gabung = n > muat ? n - muat + 1 : 0;   // hari 1..gabung jadi satu baris
        int jumlah = Mathf.Min(n, muat), sorot = -1;
        for (int i = 0; i < muat; i++)
        {
            bool ada = i < jumlah;
            namaHari[i].gameObject.SetActive(ada);
            nilaiHari[i].gameObject.SetActive(ada);
            if (!ada) continue;
            if (gabung > 0 && i == 0)
            {
                int lama = 0;
                for (int h = 1; h <= gabung; h++) lama += Mathf.Max(0, DataPemain.PendapatanHari(h));
                namaHari[0].text = $"Hari 1-{gabung}";
                nilaiHari[0].text = Rp(lama);
                if (hariIni <= gabung) sorot = 0;
                continue;
            }
            int ke = gabung > 0 ? gabung + i : i + 1, x = DataPemain.PendapatanHari(ke);
            namaHari[i].text = $"Hari {ke}";
            nilaiHari[i].text = x < 0 ? "-" : Rp(x);
            if (ke == hariIni) sorot = i;
        }
        for (int i = 0; i < pemisahHari.Length; i++) pemisahHari[i].SetActive(i < jumlah - 1 && i != sorot && i + 1 != sorot);
        sorotHari.gameObject.SetActive(sorot >= 0);
        if (sorot >= 0) sorotHari.anchoredPosition = new Vector2(sorotHari.anchoredPosition.x, namaHari[sorot].rectTransform.anchoredPosition.y);
        totalOmzet.text = Rp(DataPemain.TotalPendapatan());
    }

    void IsiPapan(string labelMasuk, string labelHasil, string hasil, bool minus, string isiPita, bool adaGembok)
    {
        labelPendapatan.text = labelMasuk;
        labelUntung.text = labelHasil;
        papan.untung.text = hasil;
        labelUntung.color = papan.untung.color = minus ? Rugi : Untung;
        foreach (var a in aksenHijau) a.SetActive(!minus);
        foreach (var p in pesta) p.SetActive(jumlahBintang >= 3);
        pita.SetActive(isiPita != null);
        gembok.SetActive(adaGembok);
        teksPita.text = isiPita;
        teksPita.rectTransform.anchoredPosition = new Vector2(adaGembok ? 31f : 0f, teksPita.rectTransform.anchoredPosition.y);
    }

    // Ringkasan Mode Rush: bintang dari pendapatan bersih denda; selesai = buka hari Rush berikutnya di HP-ku.
    public void TampilRush(int hari, int dilayani, int kabur, int pendapatan, int untung, int jumlahBintang)
    {
        this.hari = hari;
        this.jumlahBintang = jumlahBintang;
        rush = true;
        bebas = false;
        bool buka = hari < DataPemain.HariCerita && hari >= DataPemain.RushTerbuka;
        IsiPapan("Pendapatan Rush", untung < 0 ? "Saldo berkurang" : "Saldo bertambah", (untung < 0 ? "" : "+") + Rp(untung), untung < 0,
                 buka ? $"Rush Hari {hari + 1} terbuka!" : null, buka);
        Buka(papan, $"Rush Hari {hari} Selesai", dilayani, kabur, pendapatan);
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
        IsiPapan("Pendapatan", "Untung bersih", Rp(untung), untung < 0,
                 (rekor ? "REKOR BARU!" : $"Rekor {Rp(DataPemain.RekorBebas)}") + $"   Bonus +{Rp(bonusBebas)}", false);
        Buka(papan, $"Bebas Hari {hari} Selesai", dilayani, kabur, pendapatan);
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
