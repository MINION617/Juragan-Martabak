using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Menu Pagi: daftar Hari 1–10 (+ kartu "Hari N" sesudah cerita selesai) dengan bintang terbaik.
// Hari yang sudah dibuka bisa dimainkan ulang; ketuk = pilih hari lalu mulai.
public class PilihHariUI : MonoBehaviour
{
    [SerializeField] Transform isi;
    [SerializeField] Button templat;          // kartu nonaktif di dalam isi: anak TMP_Text "Judul", Image "Bintang1..3", "Gembok"
    [SerializeField] Sprite bintangIsi, bintangKosong;
    [SerializeField] MainMenuManager menu;

    public void Buka()
    {
        foreach (Transform anak in isi)
            if (anak != templat.transform) Destroy(anak.gameObject);

        int terbuka = DataPemain.HariTerbuka;
        for (int h = 1; h <= DataPemain.HariCerita; h++) Buat(h, $"Hari {h}", h <= terbuka);
        if (terbuka > DataPemain.HariCerita) Buat(terbuka, $"Hari {terbuka}", true);
        gameObject.SetActive(true);
    }

    public void Tutup() => gameObject.SetActive(false);

    void Buat(int hari, string judul, bool terbuka)
    {
        var k = Instantiate(templat, isi);
        k.gameObject.SetActive(true);
        k.transform.Find("Judul").GetComponent<TMP_Text>().text = judul;
        k.transform.Find("Gembok").gameObject.SetActive(!terbuka);
        int b = DataPemain.BintangHari(hari);
        for (int i = 0; i < 3; i++)
        {
            var img = k.transform.Find("Bintang" + (i + 1)).GetComponent<Image>();
            img.gameObject.SetActive(terbuka);
            img.sprite = i < b ? bintangIsi : bintangKosong;
        }
        k.interactable = terbuka;
        k.onClick.AddListener(() => { DataPemain.HariIni = hari; menu.MulaiGame(); });
    }
}
