using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Aplikasi Cerita: "Cerita 1".."Cerita 10" = komik cutscene tiap hari, lalu penutup (Tamat). Dibangun ulang tiap kali dibuka.
public class CeritaUI : MonoBehaviour
{
    [SerializeField] Transform isi;        // Content dari ScrollRect
    [SerializeField] GameObject templat;   // kartu nonaktif di dalam isi
    [SerializeField] GameObject teksKosong;

    void OnEnable()
    {
        foreach (Transform anak in isi)
            if (anak.gameObject != templat) Destroy(anak.gameObject);

        var semuaKomik = DataKomik.Semua.Where(k => k != null && k.hari > 0 && k.SiapDiputar).ToList();
        // Cerita urut: hari terjauh yang sudah dilihat (komik diputar, event dilihat, atau hari sudah lewat) membuka semua cerita sebelumnya.
        int sampai = DataPemain.HariTerbuka - 1;
        foreach (var k in semuaKomik) if (DataPemain.CeritaTerbuka(k.id)) sampai = Mathf.Max(sampai, k.hari);
        foreach (var c in DataCerita.Semua) if (c.hari > 0 && DataPemain.CeritaTerbuka(c.id)) sampai = Mathf.Max(sampai, c.hari);
        var komikTerbuka = semuaKomik.Where(k => k.hari <= sampai).OrderBy(k => k.hari).ToList();

        var komikProlog = DataKomik.Prolog;
        bool prolog = komikProlog != null && komikProlog.SiapDiputar && (DataPemain.CeritaTerbuka(komikProlog.id) || sampai >= 1);
        if (prolog) BuatKartu(komikProlog.halaman[0].panel[0].gambar, "Prolog", () => KomikCutscenePlayer.Putar(komikProlog, true));
        foreach (var komik in komikTerbuka)
        {
            var k = komik;
            BuatKartu(k.halaman[0].panel[0].gambar, $"Cerita {k.hari}", () => KomikCutscenePlayer.Putar(k, true));
        }

        // Event & kartu lama per hari sudah diganti komik; yang tersisa hanya penutup (id Tamat / TamatRendah).
        var penutup = DataCerita.Semua.Where(c => c.id.StartsWith("Tamat") && DataPemain.CeritaTerbuka(c.id)).OrderBy(c => c.name).ToList();
        foreach (var cerita in penutup)
        {
            var c = cerita;
            var komik = DataKomik.Penutup(c.id);
            if (komik != null) BuatKartu(komik.halaman[0].panel[0].gambar, c.judul, () => KomikCutscenePlayer.Putar(komik, true));
            else BuatKartu(c.thumbnail, c.judul, () => Putar(c));
        }

        teksKosong.SetActive(!prolog && komikTerbuka.Count == 0 && penutup.Count == 0);
    }

    // Kartu = bingkai ui_cerita_thumbnail (tombol play) dengan potongan gambar cutscene di bagian dalamnya yang transparan.
    void BuatKartu(Sprite potongan, string judul, UnityEngine.Events.UnityAction klik)
    {
        var kartu = Instantiate(templat, isi);
        kartu.SetActive(true);
        var teks = kartu.GetComponentInChildren<TMP_Text>();
        teks.text = judul;
        kartu.GetComponent<Button>().onClick.AddListener(klik);
        if (potongan == null) return;

        var bingkai = kartu.GetComponent<Image>();
        // bagian dalam bingkai: piksel 27..453 x 27..243 dari 480x270
        var wadah = Anak("Potongan", kartu.transform, new Vector2(27f / 480f, 27f / 270f), new Vector2(453f / 480f, 243f / 270f));
        wadah.gameObject.AddComponent<RectMask2D>();
        var gambar = Anak("Gambar", wadah, Vector2.zero, Vector2.one).gameObject.AddComponent<Image>();
        gambar.sprite = potongan;
        gambar.raycastTarget = false;
        var pas = gambar.gameObject.AddComponent<AspectRatioFitter>();
        pas.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        pas.aspectRatio = potongan.rect.width / potongan.rect.height;

        var atas = Anak("Bingkai", kartu.transform, Vector2.zero, Vector2.one).gameObject.AddComponent<Image>();
        atas.sprite = bingkai.sprite;
        atas.preserveAspect = bingkai.preserveAspect;
        atas.raycastTarget = false;
        bingkai.color = Color.clear;   // tetap jadi area ketuk tombol
        teks.transform.SetAsLastSibling();
    }

    static RectTransform Anak(string nama, Transform induk, Vector2 min, Vector2 max)
    {
        var rt = new GameObject(nama, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(induk, false);
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return rt;
    }

    void Putar(DataCerita cerita)
    {
        var dialog = FindAnyObjectByType<DialogCerita>(FindObjectsInactive.Include);
        if (dialog != null && cerita.dialog != null && cerita.dialog.Length > 0) dialog.Putar(cerita, true);
        else Debug.Log($"[Cerita] Putar: {cerita.judul}");
    }
}
