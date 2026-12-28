using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Layar leaderboard Mode Bebas di menu utama. Papan dan tombolnya salinan PanelKredit & TombolKredit di scene,
// jadi gaya dan ukurannya selalu sama. Terbuka sendiri setelah hari Bebas yang masuk 10 besar, untuk mengisi nama.
public class PeringkatUI : MonoBehaviour
{
    static readonly Color Krem = new Color32(0xFF, 0xED, 0xCC, 0xFF), Kuning = new Color32(0xFF, 0xD2, 0x4A, 0xFF),
                          Coklat = new Color32(0x48, 0x20, 0x12, 0xFF);

    readonly TMP_Text[] no = new TMP_Text[Peringkat.Maks], nama = new TMP_Text[Peringkat.Maks], nilai = new TMP_Text[Peringkat.Maks];
    TMP_Text keterangan;
    TMP_InputField isian;

    // Dipanggil di Awake menu: tombolnya harus ada sebelum LogoAwal.Start menyembunyikan HUD untuk intro.
    public static PeringkatUI Pasang(Transform canvas)
    {
        var kredit = canvas.Find("PanelKredit");
        var tombolKredit = canvas.Find("TombolKredit") as RectTransform;
        var tombolKeluar = canvas.Find("TombolKeluar") as RectTransform;
        if (kredit == null || tombolKredit == null || tombolKeluar == null)
        {
            Debug.LogWarning("[PeringkatUI] PanelKredit / TombolKredit / TombolKeluar tidak ada di Canvas, leaderboard tidak dipasang.");
            return null;
        }

        var panel = Instantiate(kredit.gameObject, canvas);
        panel.name = "PanelPeringkat";
        var ui = panel.AddComponent<PeringkatUI>();
        ui.Susun(tombolKredit.GetComponent<Image>().sprite);

        var tombol = Instantiate(tombolKredit, canvas);
        tombol.name = "TombolPeringkat";
        tombol.SetSiblingIndex(tombolKeluar.GetSiblingIndex() + 1);
        tombol.anchoredPosition = 2f * tombolKeluar.anchoredPosition - tombolKredit.anchoredPosition;
        var label = tombol.GetComponentInChildren<TMP_Text>();
        label.text = "Peringkat";
        label.textWrappingMode = TextWrappingModes.NoWrap;   // lebih panjang dari "Kredit": dikecilkan supaya muat satu baris
        label.margin = new Vector4(16f, 0f, 16f, 0f);
        label.fontSizeMax = label.fontSize;
        label.fontSizeMin = 14f;
        label.enableAutoSizing = true;
        Klik(tombol, ui.Buka);
        return ui;
    }

    void Susun(Sprite kotak)
    {
        var papan = transform.Find("Papan");
        var judul = papan.Find("Judul").GetComponent<TMP_Text>();
        for (int i = papan.childCount - 1; i >= 0; i--)
        {
            var anak = papan.GetChild(i);
            if (anak != judul.transform && anak.name != "Kembali") DestroyImmediate(anak.gameObject);
        }
        judul.text = "Peringkat Mode Bebas";
        Klik(papan.Find("Kembali"), Tutup);

        for (int i = 0; i < Peringkat.Maks; i++)
        {
            float y = -148f - i * 34f;
            no[i] = Teks(judul, "No" + (i + 1), -250f, y, 60f, TextAlignmentOptions.Right);
            nama[i] = Teks(judul, "Nama" + (i + 1), -35f, y, 340f, TextAlignmentOptions.Left);
            nilai[i] = Teks(judul, "Nilai" + (i + 1), 150f, y, 280f, TextAlignmentOptions.Right);
        }
        keterangan = Teks(judul, "Keterangan", 0f, -506f, 800f, TextAlignmentOptions.Center);

        var rt = new GameObject("IsianNama", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
        Letak(rt, papan, 140f, -506f, 380f, 50f);
        rt.GetComponent<Image>().sprite = kotak;
        var area = new GameObject("Area", typeof(RectTransform), typeof(RectMask2D)).GetComponent<RectTransform>();
        area.SetParent(rt, false);
        area.anchorMin = Vector2.zero;
        area.anchorMax = Vector2.one;
        area.offsetMin = new Vector2(24f, 4f);
        area.offsetMax = new Vector2(-24f, -4f);
        var teks = Teks(judul, "Teks", 0f, 0f, 0f, TextAlignmentOptions.Center);
        teks.enableAutoSizing = false;
        teks.fontSize = 26f;
        teks.color = Coklat;
        var trt = teks.rectTransform;
        trt.SetParent(area, false);
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;

        isian = rt.gameObject.AddComponent<TMP_InputField>();
        isian.textViewport = area;
        isian.textComponent = teks;
        isian.fontAsset = teks.font;
        isian.pointSize = 26f;
        isian.richText = false;
        isian.characterLimit = Peringkat.PanjangNama;
        isian.customCaretColor = true;
        isian.caretColor = Coklat;
        isian.caretWidth = 3;
        // hanya huruf yang pasti ada di font gim
        isian.onValidateInput = (_, _, c) => c < 128 && (char.IsLetterOrDigit(c) || c == ' ') ? c : '\0';
        isian.onValueChanged.AddListener(s => { Peringkat.NamaiBaru(s); Isi(); });
    }

    public void Buka()
    {
        DataSuara.Putar(Suara.AmbilBahan);
        bool namai = Peringkat.Baru >= 0;
        isian.gameObject.SetActive(namai);
        if (namai) isian.SetTextWithoutNotify(Peringkat.Semua[Peringkat.Baru].nama);
        keterangan.rectTransform.anchoredPosition = new Vector2(namai ? -160f : 0f, keterangan.rectTransform.anchoredPosition.y);
        keterangan.rectTransform.sizeDelta = new Vector2(namai ? 200f : 800f, keterangan.rectTransform.sizeDelta.y);
        keterangan.text = namai ? "Tulis namamu:"
                        : Peringkat.Semua.Count > 0 ? "Pendapatan terbanyak dalam satu hari"
                        : DataPemain.BebasTerbuka ? "Belum ada. Mainkan Mode Bebas dulu!" : "Belum ada. Tamatkan Cerita untuk membuka Mode Bebas!";
        Isi();
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
        if (namai) isian.ActivateInputField();
    }

    void Tutup()
    {
        DataSuara.Putar(Suara.AmbilBahan);
        Peringkat.SelesaiNamai();
        gameObject.SetActive(false);
    }

    void Isi()
    {
        var semua = Peringkat.Semua;
        for (int i = 0; i < Peringkat.Maks; i++)
        {
            bool ada = i < semua.Count;
            no[i].text = $"{i + 1}.";
            nama[i].text = ada ? semua[i].nama : "-";
            nilai[i].text = ada ? $"Rp {HudUang.FormatAngka(semua[i].pendapatan)}" : "-";
            no[i].color = nama[i].color = nilai[i].color = i == Peringkat.Baru ? Kuning : Krem;
        }
    }

    static TMP_Text Teks(TMP_Text contoh, string nama, float x, float y, float lebar, TextAlignmentOptions rata)
    {
        var t = Instantiate(contoh, contoh.transform.parent);
        t.name = nama;
        t.text = "";
        t.color = Krem;
        t.richText = false;
        t.alignment = rata;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.enableAutoSizing = true;
        t.fontSizeMin = 14f;
        t.fontSizeMax = 26f;
        Letak(t.rectTransform, contoh.transform.parent, x, y, lebar, 34f);
        return t;
    }

    // Jangkar tengah-atas papan, titik pusat di tengah.
    static void Letak(RectTransform rt, Transform induk, float x, float y, float w, float h)
    {
        rt.SetParent(induk, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);
    }

    static void Klik(Transform t, UnityEngine.Events.UnityAction aksi)
    {
        var b = t.GetComponent<Button>();
        b.onClick = new Button.ButtonClickedEvent();   // buang juga aksi Kredit yang tersimpan di scene
        b.onClick.AddListener(aksi);
    }
}
