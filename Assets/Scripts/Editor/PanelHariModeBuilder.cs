using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menyusun panel pilih hari Mode Cerita / Mode Rush dan intro logo MBG di scene MainMenu dari aset
// Art/UI/PilihHari (lihat Panduan.txt di sana: semua angka posisi diambil dari panduan itu, kanvas 1254×627,
// diukur dari kiri atas). Aman dijalankan ulang: panel lama diganti.
public static class PanelHariModeBuilder
{
    const string D = "Assets/Art/UI/PilihHari/";
    const float W = 1254f, H = 627f;
    static readonly Color Coklat = new Color32(0x48, 0x20, 0x12, 0xFF);
    static TMP_FontAsset fredoka, lilita;

    [MenuItem("Juragan Martabak/Menu Utama/Bangun Panel Pilih Hari + Intro")]
    public static void Bangun()
    {
        var canvas = GameObject.Find("Canvas");
        if (canvas == null || canvas.scene.name != "MainMenu") { Debug.LogWarning("Buka scene MainMenu dulu."); return; }
        fredoka = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/Fredoka-Bold SDF.asset");
        lilita = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/LilitaOne-Regular SDF.asset");
        var c = canvas.transform;
        foreach (var n in new[] { "PanelModeCerita", "PanelModeRush", "IntroMBG", "PanelPilihMode" })
        {
            var lama = c.Find(n);
            if (lama != null) Object.DestroyImmediate(lama.gameObject);
        }
        BangunCerita(c);
        BangunRush(c);
        BangunIntro(c);
        EditorSceneManager.MarkSceneDirty(canvas.scene);
        EditorSceneManager.SaveScene(canvas.scene);
    }

    // ---------- Mode Cerita ----------
    static void BangunCerita(Transform canvas)
    {
        var papan = Panel(canvas, "PanelModeCerita", "Cerita/latar-papan-gabus", out var ui);
        Gambar(papan, "Judul", "Cerita/judul-cerita", (W - 622.5f) / 2f, 1f, 622.5f, 138f);
        var hari = Kotak(papan, "Hari", 0f, 0f, W, H);
        var kunci = Sp("Cerita/Kartu-Siap-Pakai/terkunci");
        for (int i = 0; i < 10; i++)
        {
            var k = Gambar(hari, "Hari" + (i + 1), kunci, 532f + 128f * (i % 5), 142f + 164f * (i / 5), 128f, 164f);
            k.gameObject.AddComponent<Button>();
            Gambar(k, "Sorot", Sp("Cerita/sorot-hijau"), 98f, -12f, 30f, 34f).GetComponent<Image>().raycastTarget = false;
            var no = Teks(k, "Nomor", (i + 1).ToString(), fredoka, 32f, Coklat);
            Titik(no.rectTransform, 224f / 448f, 1f - 485f / 576f, new Vector2(56f, 36f));
            var cek = Gambar(k, "Centang", Sp("Umum/centang"), 0f, 0f, 24f, 24f);
            Titik(cek, 311f / 448f, 1f - 485f / 576f, new Vector2(24f, 24f));
            cek.GetComponent<Image>().raycastTarget = false;
        }

        // bingkai foto besar (850×920 diperkecil jadi lebar 405), miring sedikit berlawanan jarum jam
        float s = 405f / 850f;
        var bingkai = Kotak(papan, "Bingkai", 120f, 145f, 405f, 438f);
        bingkai.localEulerAngles = new Vector3(0f, 0f, 3f);
        var fotoRt = Kotak(bingkai, "Foto", 81f * s, 112f * s, 706f * s, 632f * s);
        fotoRt.gameObject.AddComponent<RectMask2D>();
        var gbr = Kotak(fotoRt, "Gambar", 0f, 0f, 0f, 0f);
        gbr.anchorMin = gbr.anchorMax = gbr.pivot = new Vector2(0.5f, 0.5f);
        var fotoImg = gbr.gameObject.AddComponent<Image>();
        fotoImg.sprite = Sp("Cerita/Foto/hari-01");
        fotoImg.raycastTarget = false;
        var arf = gbr.gameObject.AddComponent<AspectRatioFitter>();   // potong terpusat, tetap proporsional
        arf.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        arf.aspectRatio = 1f;
        Gambar(bingkai, "Rangka", Sp("Cerita/bingkai-utama"), 0f, 0f, 405f, 438f).GetComponent<Image>().raycastTarget = false;
        var syarat = Kotak(bingkai, "Syarat", 81f * s, 112f * s, 706f * s, 632f * s);
        syarat.gameObject.AddComponent<Image>().color = new Color(1f, 0.95f, 0.84f, 0.96f);
        var st = Teks(syarat, "Teks", "", fredoka, 24f, Coklat);
        Isi(st.rectTransform, 14f);
        st.textWrappingMode = TextWrappingModes.Normal;
        st.alignment = TextAlignmentOptions.MidlineLeft;
        syarat.gameObject.SetActive(false);
        var cap = Teks(bingkai, "Caption", "Hari 1", fredoka, 44f, Coklat);
        Titik(cap.rectTransform, 0.5f, 1f - 800f / 920f, new Vector2(260f, 56f));

        var lanjut = Gambar(papan, "Lanjut", Sp("Cerita/lanjut"), 612f, 479f, 465f, 109f);
        lanjut.gameObject.AddComponent<Button>();
        var lt = Teks(lanjut, "Teks", "Lanjut Hari 1", fredoka, 46f, new Color(1f, 0.98f, 0.9f));
        Isi(lt.rectTransform, 18f);

        var so = new SerializedObject(ui);
        so.FindProperty("cerita").boolValue = true;
        for (int i = 0; i < 10; i++)
        {
            string n = (i + 1).ToString("00");
            so.FindProperty("kartuAktif").GetArrayElementAtIndex(i).objectReferenceValue = Sp($"Cerita/Kartu-Siap-Pakai/{n}-aktif");
            so.FindProperty("kartuSelesai").GetArrayElementAtIndex(i).objectReferenceValue = Sp($"Cerita/Kartu-Siap-Pakai/{n}-selesai");
            so.FindProperty("foto").GetArrayElementAtIndex(i).objectReferenceValue = Sp($"Cerita/Foto/hari-{n}");
        }
        so.FindProperty("kartuTerkunci").objectReferenceValue = kunci;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------- Mode Rush ----------
    static void BangunRush(Transform canvas)
    {
        var papan = Panel(canvas, "PanelModeRush", "Rush/latar-papan-kapur", out var ui);
        Gambar(papan, "Judul", "Rush/judul-rush", (W - 532.4f) / 2f, 79f - 59f, 532.4f, 118f);
        var hari = Kotak(papan, "Hari", 0f, 0f, W, H);
        var kunci = Sp("Rush/Tombol-Siap-Pakai/terkunci");
        for (int i = 0; i < 10; i++)
        {
            var k = Gambar(hari, "Hari" + (i + 1), kunci, 197f + 173f * (i % 5), 196f + 170f * (i / 5), 169f, 169f);
            k.gameObject.AddComponent<Button>();
            Gambar(k, "Sorot", Sp("Rush/sorot-kuning"), 132f, -14f, 40f, 46f).GetComponent<Image>().raycastTarget = false;
            var no = Teks(k, "Nomor", (i + 1).ToString(), lilita, 70f, Coklat);
            Isi(no.rectTransform, 0f);
            no.rectTransform.anchorMin = new Vector2(0.1f, 1f - 198f / 400f);
            no.rectTransform.anchorMax = new Vector2(0.9f, 1f - 74f / 400f);
        }
        var so = new SerializedObject(ui);
        so.FindProperty("tombolAktif").objectReferenceValue = Sp("Rush/Tombol-Siap-Pakai/aktif");
        so.FindProperty("tombolTerkunci").objectReferenceValue = kunci;
        for (int b = 0; b < 4; b++)
            so.FindProperty("tombolSelesai").GetArrayElementAtIndex(b).objectReferenceValue = Sp($"Rush/Tombol-Siap-Pakai/selesai-{b}");
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------- Intro logo MBG: layar hitam + lencana, memudar (LogoAwal) ----------
    static void BangunIntro(Transform canvas)
    {
        // judul Juragan Martabak memudar tiap menu dibuka (sesudah intro di awal gim)
        var judul = canvas.Find("Logo");
        if (judul != null)
        {
            var cg = judul.GetComponent<CanvasGroup>();
            if (cg == null) cg = judul.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 1f;
            var la = judul.GetComponent<LogoAwal>();
            if (la == null) la = judul.gameObject.AddComponent<LogoAwal>();
            var sj = new SerializedObject(la);
            sj.FindProperty("canvasGroup").objectReferenceValue = cg;
            sj.FindProperty("waktuTampil").floatValue = 4f;
            sj.FindProperty("durasiHilang").floatValue = 3f;
            sj.FindProperty("sekaliPerBuka").boolValue = false;
            sj.ApplyModifiedPropertiesWithoutUndo();
        }
        var intro = new GameObject("IntroMBG", typeof(RectTransform), typeof(Image), typeof(CanvasGroup), typeof(LogoAwal)).GetComponent<RectTransform>();
        intro.SetParent(canvas, false);
        Isi(intro, 0f);
        intro.GetComponent<Image>().color = Color.black;
        var so = new SerializedObject(intro.GetComponent<LogoAwal>());
        so.FindProperty("canvasGroup").objectReferenceValue = intro.GetComponent<CanvasGroup>();
        so.FindProperty("waktuTampil").floatValue = 1.5f;
        so.FindProperty("durasiHilang").floatValue = 0.8f;
        so.ApplyModifiedPropertiesWithoutUndo();
        var lencana = new GameObject("Lencana", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
        lencana.SetParent(intro, false);
        lencana.sizeDelta = new Vector2(560f, 560f);
        var img = lencana.GetComponent<Image>();
        img.sprite = Sp("../Logo/MBG-Lencana");
        img.preserveAspect = true;
        img.raycastTarget = false;
        intro.SetAsLastSibling();
    }

    // ---------- bantuan ----------

    // Panel layar penuh (latar gelap menahan ketukan) berisi "Papan" 1254×627 yang diskalakan memenuhi layar.
    static RectTransform Panel(Transform canvas, string nama, string latar, out PanelHariModeUI ui)
    {
        var rt = new GameObject(nama, typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
        rt.SetParent(canvas, false);
        Isi(rt, 0f);
        rt.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);
        ui = rt.gameObject.AddComponent<PanelHariModeUI>();
        var papan = new GameObject("Papan", typeof(RectTransform)).GetComponent<RectTransform>();
        papan.SetParent(rt, false);
        papan.sizeDelta = new Vector2(W, H);
        papan.localScale = Vector3.one * (1080f / H);   // tampilan editor 16:9; saat jalan PanelHariModeUI.Penuhi menyesuaikan layar
        Gambar(papan, "Latar", latar, 0f, 0f, W, H);
        var kembali = Gambar(papan, "Kembali", "Umum/kembali", 90f, 16f, 103f, 103f * 292f / 368f);
        kembali.gameObject.AddComponent<Button>();
        rt.gameObject.SetActive(false);
        return papan;
    }

    // Kotak dengan pojok kiri atas di (x,y) dalam induknya (sumbu Y ke bawah, seperti di Panduan.txt).
    static RectTransform Kotak(Transform induk, string nama, float x, float y, float w, float h)
    {
        var rt = new GameObject(nama, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(induk, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    static RectTransform Gambar(Transform induk, string nama, string sprite, float x, float y, float w, float h)
        => Gambar(induk, nama, Sp(sprite), x, y, w, h);

    static RectTransform Gambar(Transform induk, string nama, Sprite sp, float x, float y, float w, float h)
    {
        var rt = Kotak(induk, nama, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sp;
        img.preserveAspect = true;
        return rt;
    }

    static TextMeshProUGUI Teks(Transform induk, string nama, string isi, TMP_FontAsset font, float besar, Color warna)
    {
        var tx = new GameObject(nama, typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        tx.rectTransform.SetParent(induk, false);
        tx.font = font;
        tx.text = isi;
        tx.color = warna;
        tx.enableAutoSizing = true;
        tx.fontSizeMin = 10f;
        tx.fontSizeMax = besar;
        tx.alignment = TextAlignmentOptions.Center;
        tx.textWrappingMode = TextWrappingModes.NoWrap;
        tx.raycastTarget = false;
        return tx;
    }

    static void Isi(RectTransform rt, float tepi)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(tepi, tepi);
        rt.offsetMax = new Vector2(-tepi, -tepi);
    }

    static void Titik(RectTransform rt, float x, float y, Vector2 ukuran)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(x, y);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = ukuran;
    }

    static Sprite Sp(string nama)
    {
        string p = System.IO.Path.GetFullPath(D + nama + ".png").Replace('\\', '/');
        p = p.Substring(p.IndexOf("Assets/"));
        var ti = AssetImporter.GetAtPath(p) as TextureImporter;
        if (ti == null) { Debug.LogWarning("Gambar tidak ada: " + p); return null; }
        if (ti.textureType != TextureImporterType.Sprite || ti.spriteImportMode != SpriteImportMode.Single || ti.mipmapEnabled)
        {
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(p);
    }
}
