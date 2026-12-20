using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Aplikasi Cerita: daftar cut scene yang sudah terbuka, dibangun ulang tiap kali aplikasi dibuka.
public class CeritaUI : MonoBehaviour
{
    [SerializeField] Transform isi;        // Content dari ScrollRect
    [SerializeField] GameObject templat;   // kartu nonaktif di dalam isi
    [SerializeField] GameObject teksKosong;

    void OnEnable()
    {
        foreach (Transform anak in isi)
            if (anak.gameObject != templat) Destroy(anak.gameObject);

        var terbuka = DataCerita.Semua.Where(c => DataPemain.CeritaTerbuka(c.id)).OrderBy(c => c.name).ToList();
        var hariSudahDiKartu = new System.Collections.Generic.HashSet<int>();
        foreach (var cerita in terbuka)
        {
            if (cerita.hari > 0) hariSudahDiKartu.Add(cerita.hari);
            var kartu = Instantiate(templat, isi);
            kartu.SetActive(true);
            kartu.GetComponent<Image>().sprite = cerita.thumbnail;
            kartu.GetComponentInChildren<TMP_Text>().text = cerita.judul;
            kartu.GetComponent<Button>().onClick.AddListener(() => Putar(cerita));
        }

        // Tampilkan juga komik ZZZ yang sudah terbuka (mis. Hari 1) jika belum punya kartu DataCerita
        var komikTerbuka = DataKomik.Semua
            .Where(k => k != null && k.SiapDiputar && DataPemain.CeritaTerbuka(k.id) && (k.hari <= 0 || !hariSudahDiKartu.Contains(k.hari)))
            .OrderBy(k => k.hari)
            .ToList();
        foreach (var komik in komikTerbuka)
        {
            var kartu = Instantiate(templat, isi);
            kartu.SetActive(true);
            kartu.GetComponent<Image>().sprite = komik.halaman[0].panel[0].gambar;
            kartu.GetComponentInChildren<TMP_Text>().text = $"{komik.tagHari}: {komik.judul}";
            var k = komik;
            kartu.GetComponent<Button>().onClick.AddListener(() => KomikCutscenePlayer.Putar(k, true));
        }

        teksKosong.SetActive(terbuka.Count == 0 && komikTerbuka.Count == 0);
    }

    // Event cerita diputar ulang: bila ada Komik ZZZ untuk hari itu, putar komiknya dulu; selain itu pakai DialogCerita.
    void Putar(DataCerita cerita)
    {
        if (cerita.hari > 0)
        {
            var komik = DataKomik.UntukHari(cerita.hari);
            if (komik != null && komik.SiapDiputar)
            {
                KomikCutscenePlayer.Putar(komik, true);
                return;
            }
        }
        var dialog = FindAnyObjectByType<DialogCerita>(FindObjectsInactive.Include);
        if (dialog != null && cerita.dialog != null && cerita.dialog.Length > 0) dialog.Putar(cerita, true);
        else Debug.Log($"[Cerita] Putar: {cerita.judul}");
    }
}
