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

    int hari, jumlahBintang;

    public void Tampil(int hari, int dilayani, int kabur, int pendapatan, int untung, int jumlahBintang)
    {
        this.hari = hari;
        this.jumlahBintang = jumlahBintang;
        judul.text = $"Hari {hari} Selesai";
        rincian.text = $"Pelanggan dilayani<pos=62%>{dilayani}\nPelanggan kabur<pos=62%>{kabur}\nPendapatan<pos=62%>Rp {HudUang.FormatAngka(pendapatan)}\n" +
                       $"Belanja bahan<pos=62%>Rp {HudUang.FormatAngka(Mathf.Max(0, pendapatan - untung))}\n<b>Untung bersih<pos=62%>{(untung < 0 ? "-" : "")}Rp {HudUang.FormatAngka(Mathf.Abs(untung))}</b>";
        for (int i = 0; i < bintang.Length; i++) bintang[i].sprite = i < jumlahBintang ? bintangIsi : bintangKosong;
        gameObject.SetActive(true);
        DataSuara.Putar(Suara.TutupHari);
        transform.SetAsLastSibling();
    }

    public void Lanjut()
    {
        DataPemain.SelesaiHari(hari, jumlahBintang);
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneMenuPagi);
    }
}
