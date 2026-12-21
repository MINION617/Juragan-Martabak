using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Panel pilih hari dari papan mode menu utama: Mode Cerita (papan gabus, kartu foto) atau Mode Rush (papan kapur,
// tombol bulat). Susunannya ada di scene MainMenu (Canvas/PanelModeCerita, Canvas/PanelModeRush, dibangun lewat
// menu Juragan Martabak > Menu Utama > Bangun Panel Pilih Hari); di sini hanya isi tiap hari dan aksi ketuk.
public class PanelHariModeUI : MonoBehaviour
{
    static readonly Color Coklat = new Color32(0x48, 0x20, 0x12, 0xFF), Krem = new Color32(0xFF, 0xED, 0xCC, 0xFF);

    [SerializeField] bool cerita;
    [Header("Mode Cerita (per hari, indeks 0 = Hari 1)")]
    [SerializeField] Sprite[] kartuAktif = new Sprite[10];
    [SerializeField] Sprite[] kartuSelesai = new Sprite[10];
    [SerializeField] Sprite[] foto = new Sprite[10];
    [SerializeField] Sprite kartuTerkunci;
    [Header("Mode Rush (selesai: indeks = jumlah bintang)")]
    [SerializeField] Sprite tombolAktif;
    [SerializeField] Sprite tombolTerkunci;
    [SerializeField] Sprite[] tombolSelesai = new Sprite[4];

    MainMenuManager menu;
    Transform papan;
    int pilih;

    public bool Cerita => cerita;

    public void Buka(MainMenuManager m)
    {
        menu = m;
        papan = transform.Find("Papan");
        Klik(papan.Find("Kembali"), () => { DataSuara.Putar(Suara.AmbilBahan); gameObject.SetActive(false); });
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
        Penuhi();
        if (cerita) { pilih = Mathf.Min(DataPemain.HariTerbuka, DataPemain.HariCerita); IsiCerita(); }
        else IsiRush();
    }

    // Papan 1254×627 (2:1) memenuhi layar tanpa sisa: diperbesar sampai menutup, sisi yang lebih panjang terpotong
    // sedikit. Tombol kembali digeser supaya tetap di pojok kiri atas yang kelihatan.
    void Penuhi()
    {
        var layar = ((RectTransform)transform).rect.size;
        var ukuran = ((RectTransform)papan).sizeDelta;
        float s = Mathf.Max(layar.x / ukuran.x, layar.y / ukuran.y);
        papan.localScale = Vector3.one * s;
        var kembali = (RectTransform)papan.Find("Kembali");
        kembali.anchoredPosition = new Vector2((ukuran.x - layar.x / s) / 2f + 20f, -((ukuran.y - layar.y / s) / 2f + 16f));
    }

    void IsiRush()
    {
        int terbuka = DataPemain.RushTerbuka, selesai = DataPemain.RushSelesai;
        for (int h = 1; h <= DataPemain.HariCerita; h++)
        {
            int hari = h;
            var t = papan.Find("Hari/Hari" + h);
            bool sudah = h <= selesai, buka = h <= terbuka, aktif = buka && !sudah;
            t.GetComponent<Image>().sprite = sudah ? tombolSelesai[Mathf.Clamp(DataPemain.BintangRush(h), 0, 3)]
                                           : aktif ? tombolAktif : tombolTerkunci;
            var no = t.Find("Nomor").GetComponent<TMP_Text>();
            no.text = h.ToString();
            no.color = buka ? Coklat : Krem;
            // letak angka pada gambar 400×400 (diukur dari atas): aktif di atas martabak Y 26–120, lainnya Y 74–198
            float a = aktif ? 26f : 74f, b = aktif ? 120f : 198f;
            no.rectTransform.anchorMin = new Vector2(0.1f, 1f - b / 400f);
            no.rectTransform.anchorMax = new Vector2(0.9f, 1f - a / 400f);
            t.Find("Sorot").gameObject.SetActive(aktif);
            Klik(t, () => { if (buka) menu.MulaiRush(hari); else DataSuara.Putar(Suara.AmbilBahan); });
        }
    }

    void IsiCerita()
    {
        int terbuka = DataPemain.HariTerbuka;
        bool tertahan = DataPemain.HariTertahan;
        for (int h = 1; h <= DataPemain.HariCerita; h++)
        {
            int hari = h;
            var t = papan.Find("Hari/Hari" + h);
            bool sudah = h < terbuka, buka = sudah || h == terbuka && !tertahan;
            t.GetComponent<Image>().sprite = sudah ? kartuSelesai[h - 1] : buka ? kartuAktif[h - 1] : kartuTerkunci;
            t.Find("Centang").gameObject.SetActive(sudah);
            t.Find("Sorot").gameObject.SetActive(h == pilih);
            var no = t.Find("Nomor").GetComponent<TMP_Text>();
            no.text = h.ToString();
            // pusat angka pada kartu 448×576: (224,485), atau (180,485) bila ada centang di (311,485)
            no.rectTransform.anchorMin = no.rectTransform.anchorMax = new Vector2((sudah ? 180f : 224f) / 448f, 1f - 485f / 576f);
            Klik(t, () => { DataSuara.Putar(Suara.AmbilBahan); pilih = hari; IsiCerita(); });
        }

        int p = pilih;
        bool kunci = p >= terbuka && !(p == terbuka && !tertahan);
        var bingkai = papan.Find("Bingkai");
        bingkai.Find("Foto/Gambar").GetComponent<Image>().sprite = foto[p - 1];
        bingkai.Find("Caption").GetComponent<TMP_Text>().text = $"Hari {p}";
        var syarat = bingkai.Find("Syarat");
        syarat.gameObject.SetActive(kunci);
        if (kunci)
        {
            var st = syarat.GetComponentInChildren<TMP_Text>();
            st.enableAutoSizing = true;
            st.fontSizeMin = 16f;
            st.fontSizeMax = 24f;
            st.text = p == terbuka
                ? $"<b>Hari {p} terkunci.</b>\nSiapkan dulu:\n{DataSyaratHari.Teks(p)}"
                : $"<b>Hari {p} terkunci.</b>\nSelesaikan Hari {p - 1} dulu.";
        }

        string teks;
        UnityAction aksi;
        if (p < terbuka) { teks = $"Main Ulang Hari {p}"; aksi = () => menu.MainUlang(p); }
        else if (!kunci) { teks = $"Lanjut Hari {p}"; aksi = menu.Lanjut; }
        else if (p == terbuka) { teks = $"Ulang Hari {DataPemain.HariMain}"; aksi = menu.Lanjut; }   // syarat belum lengkap
        else { teks = "Terkunci"; aksi = null; }
        var lanjut = papan.Find("Lanjut");
        lanjut.GetComponentInChildren<TMP_Text>().text = teks;
        lanjut.GetComponent<Button>().interactable = aksi != null;
        Klik(lanjut, aksi);
    }

    static void Klik(Transform t, UnityAction aksi)
    {
        var b = t.GetComponent<Button>();
        b.onClick.RemoveAllListeners();
        if (aksi != null) b.onClick.AddListener(aksi);
    }
}
