using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Panel "Pilih Mode" setelah MAIN! (Main Menu): kolom Mode Cerita (lanjut / main ulang hari yang sudah selesai,
// hari terkunci menampilkan syaratnya) dan kolom Mode Rush (hari 1–10). Dibuat saat jalan dari salinan panel
// Pilih Hari (PilihHariUI) supaya gayanya sama; panel aslinya tetap jadi aplikasi Mode Rush di HP-ku.
public class PilihModeUI : MonoBehaviour
{
    const float LebarKolom = 680f, SkalaKartu = 0.56f;
    static readonly Vector2 Sel = new Vector2(124f, 146f);
    static readonly Color WarnaTeks = new Color(0.29f, 0.16f, 0.07f), WarnaBerikutnya = new Color(1f, 0.93f, 0.6f);

    MainMenuManager menu;
    Button templat, contohTombol;
    Sprite bintangIsi, bintangKosong;
    Transform gridCerita, gridRush;
    TMP_Text infoCerita, teksLanjut, infoRush;
    Button tombolLanjut;

    // panelAsli = PanelPilihHari (masih di Canvas, belum dipindah ke HP); tombolContoh = tombol tab Toko (gaya pil).
    public static PilihModeUI Buat(PilihHariUI panelAsli, MainMenuManager menu, Button tombolContoh)
    {
        var go = Instantiate(panelAsli.gameObject, panelAsli.transform.parent);
        go.name = "PanelPilihMode";
        DestroyImmediate(go.GetComponent<PilihHariUI>());
        var ui = go.AddComponent<PilihModeUI>();
        ui.menu = menu;
        ui.bintangIsi = panelAsli.BintangIsi;
        ui.bintangKosong = panelAsli.BintangKosong;
        ui.contohTombol = tombolContoh;
        ui.Susun();
        go.SetActive(false);
        return ui;
    }

    void Susun()
    {
        var t = transform;
        templat = t.Find("Isi/KartuHari").GetComponent<Button>();
        templat.transform.SetParent(t, false);
        templat.gameObject.SetActive(false);
        Destroy(t.Find("Isi").gameObject);
        t.Find("Judul").GetComponent<TMP_Text>().text = "Mau main apa?";

        var kembali = t.Find("TombolKembali").GetComponent<Button>();
        kembali.onClick = new Button.ButtonClickedEvent();
        kembali.onClick.AddListener(() => { DataSuara.Putar(Suara.AmbilBahan); gameObject.SetActive(false); });

        var kiri = Kolom("KolomCerita", -360f, "MODE CERITA");
        var kanan = Kolom("KolomRush", 360f, "MODE RUSH");

        tombolLanjut = Pil(kiri, new Vector2(0f, 195f), new Vector2(420f, 72f), out teksLanjut);
        tombolLanjut.onClick.AddListener(menu.Lanjut);
        gridCerita = Grid(kiri, -15f);
        infoCerita = Teks(kiri, "Info", new Vector2(0f, -250f), new Vector2(LebarKolom - 20f, 120f), 26f);

        infoRush = Teks(kanan, "Sub", new Vector2(0f, 195f), new Vector2(LebarKolom - 20f, 72f), 28f);
        infoRush.text = "Pelanggan datang barengan. Kejar 3 bintang!";
        gridRush = Grid(kanan, -15f);
        Teks(kanan, "Info", new Vector2(0f, -250f), new Vector2(LebarKolom - 20f, 120f), 26f).text =
            "Rush Hari berikutnya terbuka setelah Rush hari sebelumnya selesai.";
    }

    public void Buka()
    {
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
        Kosongkan(gridCerita); Kosongkan(gridRush);

        int terbuka = DataPemain.HariTerbuka, main = DataPemain.HariMain;
        bool tertahan = DataPemain.HariTertahan;
        teksLanjut.text = terbuka > DataPemain.HariCerita ? $"Lanjut Usaha: Hari {main}"
                        : tertahan ? $"Main Hari {main} lagi" : $"Lanjut: Hari {main}";
        string infoAwal = tertahan
            ? $"<b>Hari {terbuka} terkunci.</b> Siapkan dulu:\n{DataSyaratHari.Teks(terbuka)}"
            : "Ketuk hari yang sudah selesai untuk main ulang (tanpa komik). Uangnya tetap dapat!";
        infoCerita.text = infoAwal;

        for (int h = 1; h <= DataPemain.HariCerita; h++)
        {
            int hari = h;
            bool selesai = h < terbuka, berikutnya = h == terbuka && !tertahan;
            var k = Kartu(gridCerita, $"Hari {h}", selesai || berikutnya, selesai ? DataPemain.BintangHari(h) : -1);
            if (berikutnya) k.GetComponent<Image>().color = WarnaBerikutnya;
            if (selesai) k.onClick.AddListener(() => menu.MainUlang(hari));
            else if (berikutnya) k.onClick.AddListener(menu.Lanjut);
            else k.onClick.AddListener(() =>
            {
                DataSuara.Putar(Suara.AmbilBahan);
                infoCerita.text = hari == terbuka
                    ? $"<b>Hari {hari} terkunci.</b> Siapkan dulu:\n{DataSyaratHari.Teks(hari)}"
                    : $"<b>Hari {hari} terkunci.</b> Selesaikan Hari {hari - 1} dulu.";
            });
        }

        int rush = DataPemain.RushTerbuka;
        for (int h = 1; h <= DataPemain.HariCerita; h++)
        {
            int hari = h;
            var k = Kartu(gridRush, $"Hari {h}", h <= rush, h <= rush ? DataPemain.BintangRush(h) : -1);
            if (h <= rush) k.onClick.AddListener(() => menu.MulaiRush(hari));
        }
    }

    // ---------- bagian tampilan ----------

    static void Kosongkan(Transform t) { foreach (Transform a in t) Destroy(a.gameObject); }

    RectTransform Kolom(string nama, float x, string judul)
    {
        var rt = Kotak(nama, transform, new Vector2(x, -40f), new Vector2(LebarKolom, 600f));
        Teks(rt, "Judul", new Vector2(0f, 270f), new Vector2(LebarKolom, 70f), 46f).text = judul;
        return rt;
    }

    static RectTransform Kotak(string nama, Transform induk, Vector2 pos, Vector2 ukuran)
    {
        var rt = new GameObject(nama, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(induk, false);
        rt.anchoredPosition = pos;
        rt.sizeDelta = ukuran;
        return rt;
    }

    TMP_Text Teks(Transform induk, string nama, Vector2 pos, Vector2 ukuran, float besar)
    {
        var contoh = transform.Find("Judul").GetComponent<TMP_Text>();
        var tx = Kotak(nama, induk, pos, ukuran).gameObject.AddComponent<TextMeshProUGUI>();
        tx.font = contoh.font;
        tx.fontSize = besar;
        tx.color = WarnaTeks;
        tx.alignment = TextAlignmentOptions.Center;
        tx.textWrappingMode = TextWrappingModes.Normal;
        tx.raycastTarget = false;
        return tx;
    }

    Transform Grid(Transform induk, float y)
    {
        var rt = Kotak("Hari", induk, new Vector2(0f, y), new Vector2(Sel.x * 5f + 10f * 4f, Sel.y * 2f + 10f));
        var g = rt.gameObject.AddComponent<GridLayoutGroup>();
        g.cellSize = Sel;
        g.spacing = new Vector2(10f, 10f);
        g.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        g.constraintCount = 5;
        g.childAlignment = TextAnchor.MiddleCenter;
        return rt;
    }

    // Kartu hari = salinan KartuHari Pilih Hari, diperkecil di dalam sel grid. bintang -1 = tanpa bintang.
    Button Kartu(Transform grid, string judul, bool terbuka, int bintang)
    {
        var sel = new GameObject("Sel", typeof(RectTransform));
        sel.transform.SetParent(grid, false);
        var k = Instantiate(templat, sel.transform);
        k.gameObject.SetActive(true);
        var rt = (RectTransform)k.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.localScale = Vector3.one * SkalaKartu;
        k.onClick = new Button.ButtonClickedEvent();
        k.interactable = true;
        k.transform.Find("Judul").GetComponent<TMP_Text>().text = judul;
        k.transform.Find("Gembok").gameObject.SetActive(!terbuka);
        for (int i = 0; i < 3; i++)
        {
            var img = k.transform.Find("Bintang" + (i + 1)).GetComponent<Image>();
            img.gameObject.SetActive(bintang >= 0);
            img.sprite = i < bintang ? bintangIsi : bintangKosong;
        }
        return k;   // kartu terkunci tetap bisa diketuk (Cerita: menampilkan syarat)
    }

    Button Pil(Transform induk, Vector2 pos, Vector2 ukuran, out TMP_Text teks)
    {
        var b = Instantiate(contohTombol, induk);
        b.name = "TombolLanjut";
        b.onClick = new Button.ButtonClickedEvent();
        var rt = (RectTransform)b.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = ukuran;
        var le = b.GetComponent<LayoutElement>();
        if (le != null) Destroy(le);
        teks = b.GetComponentInChildren<TMP_Text>();
        teks.fontSize = 36f;
        return b;
    }
}
