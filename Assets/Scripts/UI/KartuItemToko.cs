using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Satu kartu barang di Toko: nama, ikon, harga, tombol Beli (atau Pakai untuk dekorasi ber-slot), dan keadaan terkunci / dimiliki / level alat.
public class KartuItemToko : MonoBehaviour
{
    [SerializeField] Image latar, ikon;
    [SerializeField] Sprite kartuNormal, kartuTerkunci;
    [SerializeField] TMP_Text nama, harga, teksLabel, teksSyarat;
    [SerializeField] GameObject barisHarga, label, gembok;
    [SerializeField] Button tombolBeli;
    [SerializeField] Sprite beliAktif, beliMati;
    [SerializeField] Transform barisLevel;
    [SerializeField] Image templatPip;
    [SerializeField] Sprite pipIsi, pipKosong;

    DataItemToko item;
    Image[] pip = new Image[0];
    TMP_Text teksTombol;

    public void Isi(DataItemToko data)
    {
        item = data;
        nama.text = item.nama;
        // barang syarat hari cerita berikutnya (DataSyaratHari) yang belum dibeli: diberi tanda di bawah nama
        int besok = DataPemain.HariTerbuka;
        if (!item.Dimiliki && DataSyaratHari.BarangKurang(DataSyaratHari.Untuk(besok)).Contains(item))
            nama.text += $"\n<size=70%><color=#C0392B>Syarat Hari {besok}!</color></size>";
        ikon.sprite = item.sprite;
        teksSyarat.text = item.TeksSyarat;

        bool alat = item.kategori == KategoriItem.Peralatan;
        teksLabel.text = alat ? "Maks" : "Dimiliki";
        barisLevel.gameObject.SetActive(alat);
        if (alat)
            pip = Enumerable.Range(0, item.levelMaks).Select(_ => Instantiate(templatPip, barisLevel)).ToArray();
        foreach (var p in pip) p.gameObject.SetActive(true);

        teksTombol = tombolBeli.GetComponentInChildren<TMP_Text>(true);
        // Beli memicu UangBerubah, Pakai memicu DipakaiBerubah -> Perbarui
        tombolBeli.onClick.AddListener(() => { if (item.Habis) item.Pakai(); else item.Beli(); });
        Perbarui();
    }

    void OnEnable() { DataPemain.UangBerubah += Perbarui; DataPemain.DipakaiBerubah += Perbarui; Perbarui(); }
    void OnDisable() { DataPemain.UangBerubah -= Perbarui; DataPemain.DipakaiBerubah -= Perbarui; }

    void Perbarui()
    {
        if (item == null) return;
        bool terkunci = item.Terkunci, habis = item.Habis, bisaBeli = !terkunci && !habis;
        bool bisaPakai = habis && !terkunci && item.BisaDipakai;

        latar.sprite = terkunci ? kartuTerkunci : kartuNormal;
        ikon.color = terkunci ? new Color(1f, 1f, 1f, 0.45f) : Color.white;
        gembok.SetActive(terkunci);
        label.SetActive(habis && !terkunci && !bisaPakai);
        barisHarga.SetActive(bisaBeli);
        tombolBeli.gameObject.SetActive(bisaBeli || bisaPakai);

        if (bisaPakai)
        {
            bool dipakai = item.Dipakai;
            if (dipakai && !item.SlotWajibTerisi)
            {
                teksTombol.text = "Lepas";
                tombolBeli.interactable = true;
                tombolBeli.image.sprite = beliAktif;
            }
            else
            {
                teksTombol.text = dipakai ? "Dipakai" : "Pakai";
                tombolBeli.interactable = !dipakai;
                tombolBeli.image.sprite = dipakai ? beliMati : beliAktif;
            }
            return;
        }
        teksTombol.text = "Beli";

        int h = item.Harga;
        harga.text = HudUang.FormatAngka(h);
        bool cukup = DataPemain.BisaBayar(h);
        tombolBeli.interactable = cukup;
        tombolBeli.image.sprite = cukup ? beliAktif : beliMati;

        int level = DataPemain.LevelAlat(item.id);
        for (int i = 0; i < pip.Length; i++) pip[i].sprite = i < level ? pipIsi : pipKosong;
    }
}
