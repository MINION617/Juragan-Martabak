#if UNITY_EDITOR
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu pembuat cutscene pembuka:
// - "Generate Opening Dialogue Asset": 12 baris naskah (Pak Kumis & Abah) -> Assets/Data/Cutscene/Opening_Day1.asset.
// - "Pasang Cutscene Pembuka di GamePlay": buka scene GamePlay, bangun tokoh, papan TUTUP/BUKA, kotak dialog,
//   log, layar hitam, sambungkan semua referensi, lalu simpan scene. Aman dijalankan ulang (yang lama dihapus dulu).
public static class CutscenePembukaBuilder
{
    const string PathAset = "Assets/Data/Cutscene/Opening_Day1.asset";
    const string PathScene = "Assets/Scenes/GamePlay.unity";
    const string Seni = "Assets/Art/UI/Cutscene/";
    const string Font = "Assets/Fonts/Fredoka-Bold SDF.asset";
    static readonly Color Coklat = new Color(0.36f, 0.2f, 0.09f);
    static readonly Color WarnaKumis = new Color(0.85f, 0.3f, 0.2f);
    static readonly Color WarnaAbah = new Color(0.36f, 0.56f, 0.25f);

    // ================= Aset dialog =================

    struct B
    {
        public Speaker s; public string trig, mood, teks; public StageAction aksi;
        public RautCutscene raut; public bool pejam; public GerakCutscene gerak;
        public B(Speaker s, string trig, string mood, RautCutscene raut, GerakCutscene gerak, bool pejam, StageAction aksi, string teks)
        { this.s = s; this.trig = trig; this.mood = mood; this.raut = raut; this.gerak = gerak; this.pejam = pejam; this.aksi = aksi; this.teks = teks; }
    }

    static readonly B[] Naskah =
    {
        new B(Speaker.PakKumis, "Surprised", "shock", RautCutscene.Kesal, GerakCutscene.Kaget, false, StageAction.EnterFromRight,
            "Walah! Mataku nggak salah lihat, nih? Kios tua ini akhirnya buka lagi?"),
        new B(Speaker.PakKumis, "Smug_Mustache", "smug", RautCutscene.Senang, GerakCutscene.Angguk, true, StageAction.None,
            "Oh, jadi kamu anak muda yang nerusin kios Abah? Kenalin, aku Pak Kumis dari seberang jalan."),
        new B(Speaker.PakKumis, "Laugh_Proud", "laugh", RautCutscene.Senang, GerakCutscene.Tertawa, false, StageAction.None,
            "Tiga puluh tahun jualan, lidah orang sekampung ini udah hafal sama Martabak Kumis!"),
        new B(Speaker.PakKumis, "Tease_Point", "smug", RautCutscene.Tenang, GerakCutscene.Miring, true, StageAction.None,
            "Jangan kaget ya kalau hari ini yang mampir cuma angin sore. Antrean di seberang lagi panjang soalnya!"),
        new B(Speaker.PakKumis, "Flustered_Leave", "sweat", RautCutscene.Tenang, GerakCutscene.Goyang, false, StageAction.ExitToRight,
            "Eh—iya, iya, sebentar! Cokelat kejunya lagi dibikin! Dah ya, Nak, semoga betah!"),
        new B(Speaker.Abah, "Idle_Curious", "question", RautCutscene.Tenang, GerakCutscene.Miring, false, StageAction.EnterFromLeft,
            "Lho, Nak, kenapa? Kok mukamu kelihatan kaget gitu?"),
        new B(Speaker.Abah, "Sigh_HandOnFace", "sweat", RautCutscene.Tenang, GerakCutscene.Menghela, true, StageAction.None,
            "...Oh, begitu. Baru hari pertama buka, udah langsung disamperin Pak Kumis dari seberang?"),
        new B(Speaker.Abah, "WrySmile", "awkward", RautCutscene.Tenang, GerakCutscene.Geleng, false, StageAction.None,
            "Aduh, apes banget baru buka udah kena pamer tiga puluh tahunnya dia."),
        new B(Speaker.Abah, "Clap_Happy", "happy", RautCutscene.Senang, GerakCutscene.Lompat, false, StageAction.None,
            "Nggak usah panik! Lihat sisi baiknya: itu tandanya kios kita udah mulai kelihatan lagi sama orang seberang!"),
        new B(Speaker.Abah, "Warm_Heart", "warm", RautCutscene.Tenang, GerakCutscene.Angguk, true, StageAction.None,
            "Dengkul Abah sekarang udah nggak kuat berdiri lama depan kompor. Jadi mulai hari ini, kios ini Abah percayakan ke kamu."),
        new B(Speaker.Abah, "FistPump", "determined", RautCutscene.Senang, GerakCutscene.Angguk, false, StageAction.None,
            "Abah tahu kamu cepat belajar, tapi kompor dan loyang besi di kios ini memang agak... jadul dan butuh perasaan."),
        new B(Speaker.Abah, "HandsClasped_Warm", "sparkle", RautCutscene.Senang, GerakCutscene.Lompat, true, StageAction.ExitToLeft,
            "Tenang aja, Abah udah hafal luar kepala semua triknya! Sebelum papan TUTUP-nya kita balik, yuk kita latihan bareng dulu, ya?"),
    };

    [MenuItem("Juragan Martabak/Generate Opening Dialogue Asset")]
    public static DialogueSequence BuatAset()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Data/Cutscene")) AssetDatabase.CreateFolder("Assets/Data", "Cutscene");
        var seq = AssetDatabase.LoadAssetAtPath<DialogueSequence>(PathAset);
        bool baru = seq == null;
        if (baru) seq = ScriptableObject.CreateInstance<DialogueSequence>();
        seq.sequenceId = "opening_day1";
        seq.fadeToGameplayOnEnd = true;
        seq.lines = Naskah.Select(b => new DialogueLine
        {
            speaker = b.s,
            speakerDisplayName = b.s == Speaker.PakKumis ? "Pak Kumis" : "Abah",
            animationTrigger = b.trig,
            moodIcon = string.IsNullOrEmpty(b.mood) ? null : AssetDatabase.LoadAssetAtPath<Sprite>(Seni + "mood_" + b.mood + ".png"),   // null = tanpa ikon
            dialogueText = b.teks,
            stageAction = b.aksi,
            raut = b.raut,
            pejamSetelahBicara = b.pejam,
            gerak = b.gerak,
        }).ToList();
        if (baru) AssetDatabase.CreateAsset(seq, PathAset);
        EditorUtility.SetDirty(seq);
        AssetDatabase.SaveAssets();
        Debug.Log($"[Cutscene] {PathAset}: {seq.lines.Count} baris.");
        return seq;
    }

    // ================= Scene =================

    [MenuItem("Juragan Martabak/Pasang Cutscene Pembuka di GamePlay")]
    public static void Pasang()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var seq = BuatAset();
        var scene = EditorSceneManager.OpenScene(PathScene, OpenSceneMode.Single);
        var canvas = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "Canvas");
        if (canvas == null) { Debug.LogError("[Cutscene] Canvas tidak ditemukan di GamePlay."); return; }
        var bg = canvas.transform.Find("Background");
        var wadahPelanggan = bg != null ? bg.Find("Pelanggan") : null;
        if (bg == null || wadahPelanggan == null) { Debug.LogError("[Cutscene] Canvas/Background/Pelanggan tidak ditemukan."); return; }

        // bersihkan pemasangan lama
        foreach (var n in new[] { "AktorCutscene", "PapanTutup" }) { var x = bg.Find(n); if (x != null) Object.DestroyImmediate(x.gameObject); }
        { var x = canvas.transform.Find("CutscenePembuka"); if (x != null) Object.DestroyImmediate(x.gameObject); }

        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Font);

        // --- tokoh: di dalam Background, tepat sesudah wadah Pelanggan (di belakang meja depan) ---
        var panggung = Stretch("AktorCutscene", bg);
        panggung.SetSiblingIndex(wadahPelanggan.GetSiblingIndex() + 1);
        var stage = panggung.gameObject.AddComponent<CutsceneStageController>();
        var kumis = BuatAktor("Aktor_PakKumis", panggung, "Assets/Data/Pelanggan/pak_kumis.asset");
        var abah = BuatAktor("Aktor_Abah", panggung, "Assets/Data/Pelanggan/abah.asset");
        {
            var so = new SerializedObject(stage);
            var arr = so.FindProperty("aktor");
            arr.arraySize = 2;
            IsiAktor(arr.GetArrayElementAtIndex(0), Speaker.PakKumis, kumis);
            IsiAktor(arr.GetArrayElementAtIndex(1), Speaker.Abah, abah);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // --- papan TUTUP/BUKA menggantung di bukaan kios (kiri atas) ---
        var papan = Rect("PapanTutup", bg, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(-575f, 560f), new Vector2(272f, 196f));
        var lat = bg.Find("LatarT1Dalam");
        papan.SetSiblingIndex(lat != null ? lat.GetSiblingIndex() + 1 : panggung.GetSiblingIndex());
        Gambar(papan, Sp("cs_papan"), Color.white, false);
        var teksPapan = Teks("Teks", papan, "TUTUP", 56, WarnaKumis, font);
        Isi(teksPapan.rectTransform, new Vector2(14f, 14f), new Vector2(-14f, -80f));
        teksPapan.alignment = TextAlignmentOptions.Center;
        teksPapan.characterSpacing = 6f;

        // --- lapisan cutscene di atas semua UI ---
        var root = Stretch("CutscenePembuka", canvas.transform);
        root.SetAsLastSibling();
        var man = root.gameObject.AddComponent<OpeningCutsceneManager>();

        var layar = Stretch("Layar", root);
        var tangkap = Gambar(layar, null, new Color(0f, 0f, 0f, 0f), true);
        var ui = layar.gameObject.AddComponent<DialogueUIController>();

        // kotak dialog bawah
        var dialog = Rect("Dialog", layar, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 34f), new Vector2(1500f, 262f));
        var cg = dialog.gameObject.AddComponent<CanvasGroup>();
        var kotak = Stretch("Kotak", dialog);
        Iris(Gambar(kotak, Sp("cs_kotak_dialog"), Color.white, false));
        var teks = Teks("Teks", kotak, "", 38, Coklat, font);
        Isi(teks.rectTransform, new Vector2(64f, 62f), new Vector2(-96f, -64f));
        teks.alignment = TextAlignmentOptions.TopLeft;
        teks.lineSpacing = 6f;
        teks.textWrappingMode = TextWrappingModes.Normal;

        var tag = Rect("TagNama", dialog, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(48f, 0f), new Vector2(300f, 76f));
        var imgTag = Iris(Gambar(tag, Sp("cs_tag_nama"), WarnaKumis, false));
        var nama = Teks("Nama", tag, "Pak Kumis", 36, Color.white, font);
        Isi(nama.rectTransform, new Vector2(16f, 4f), new Vector2(-16f, -4f));
        nama.alignment = TextAlignmentOptions.Center;
        nama.outlineWidth = 0.18f; nama.outlineColor = new Color32(70, 38, 16, 255);
        var ikon = Rect("IkonMood", tag, new Vector2(1f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(84f, 84f));
        var imgIkon = Gambar(ikon, Sp("mood_shock"), Color.white, false);
        imgIkon.preserveAspect = true;

        var panah = Rect("PanahLanjut", dialog, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(-58f, 70f), new Vector2(46f, 46f));
        Gambar(panah, Sp("cs_panah"), Color.white, false).preserveAspect = true;

        var tLog = Tombol("TombolLog", dialog, "Log", new Vector2(-470f, 0f), font);
        var tAuto = Tombol("TombolAuto", dialog, "Auto", new Vector2(-330f, 0f), font);
        var tSkip = Tombol("TombolSkip", dialog, "Skip", new Vector2(-190f, 0f), font);

        // popup log
        var log = Stretch("PanelLog", layar);
        Gambar(log, null, new Color(0f, 0f, 0f, 0.55f), true);
        var kartu = Rect("Kartu", log, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1240f, 800f));
        Iris(Gambar(kartu, Sp("cs_kotak_dialog"), Color.white, true));
        var judul = Teks("Judul", kartu, "Riwayat Percakapan", 44, Coklat, font);
        var rj = judul.rectTransform; rj.anchorMin = new Vector2(0f, 1f); rj.anchorMax = new Vector2(1f, 1f); rj.pivot = new Vector2(0.5f, 1f);
        rj.anchoredPosition = new Vector2(0f, -34f); rj.sizeDelta = new Vector2(-120f, 64f);
        judul.alignment = TextAlignmentOptions.Center;
        var view = Rect("Viewport", kartu, Vector2.zero, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Isi(view, new Vector2(64f, 120f), new Vector2(-64f, -112f));
        view.gameObject.AddComponent<RectMask2D>();
        Gambar(view, null, new Color(1f, 1f, 1f, 0f), true);   // area gulir bisa diseret
        var isi = Rect("Isi", view, new Vector2(0f, 1f), new Vector2(0.5f, 1f), Vector2.zero, Vector2.zero);
        isi.anchorMax = new Vector2(1f, 1f); isi.sizeDelta = Vector2.zero;
        var teksLog = isi.gameObject.AddComponent<TextMeshProUGUI>();
        teksLog.font = font; teksLog.fontSize = 32; teksLog.color = Coklat; teksLog.raycastTarget = false;
        teksLog.alignment = TextAlignmentOptions.TopLeft; teksLog.textWrappingMode = TextWrappingModes.Normal;
        teksLog.lineSpacing = 4f;
        var fit = isi.gameObject.AddComponent<ContentSizeFitter>();
        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var gulir = kartu.gameObject.AddComponent<ScrollRect>();
        gulir.content = isi; gulir.viewport = view; gulir.horizontal = false; gulir.vertical = true;
        gulir.movementType = ScrollRect.MovementType.Clamped; gulir.scrollSensitivity = 40f;
        var tTutup = Tombol("TombolTutup", kartu, "Tutup", Vector2.zero, font);
        var rt = (RectTransform)tTutup.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f); rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = new Vector2(0f, 64f);
        rt.sizeDelta = new Vector2(200f, 64f);
        log.gameObject.SetActive(false);

        // layar hitam (paling atas)
        var hitam = Stretch("LayarHitam", root);
        Gambar(hitam, null, Color.black, false);
        hitam.SetAsLastSibling();

        // --- sambungkan DialogueUIController ---
        {
            var so = new SerializedObject(ui);
            Obj(so, "panel", cg); Obj(so, "kotak", kotak); Obj(so, "tagNama", imgTag); Obj(so, "teksNama", nama);
            Obj(so, "ikonMood", imgIkon); Obj(so, "teksDialog", teks); Obj(so, "panahLanjut", panah);
            Obj(so, "tombolLog", tLog); Obj(so, "tombolAuto", tAuto); Obj(so, "tombolSkip", tSkip);
            Obj(so, "panelLog", log.gameObject); Obj(so, "isiLog", teksLog); Obj(so, "gulirLog", gulir); Obj(so, "tombolTutupLog", tTutup);
            var g = so.FindProperty("gaya");
            g.arraySize = 2;
            IsiGaya(g.GetArrayElementAtIndex(0), Speaker.PakKumis, WarnaKumis, 0.82f);
            IsiGaya(g.GetArrayElementAtIndex(1), Speaker.Abah, WarnaAbah, 1.0f);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // --- sambungkan OpeningCutsceneManager ---
        {
            var so = new SerializedObject(man);
            Obj(so, "sequence", seq); Obj(so, "stage", stage); Obj(so, "ui", ui); Obj(so, "layar", layar.gameObject);
            Obj(so, "layarHitam", hitam.GetComponent<Image>());
            Obj(so, "papan", papan); Obj(so, "teksPapan", teksPapan);
            Obj(so, "jam", Object.FindAnyObjectByType<GameClock>(FindObjectsInactive.Include));
            // HUD = anak Canvas yang aktif selain latar, cutscene, dialog cerita & panel tutup hari
            var lewati = new[] { "Background", "CutscenePembuka", "DialogCerita", "PanelTutupHari" };
            var hud = canvas.transform.Cast<Transform>().Where(c => c.gameObject.activeSelf && !lewati.Contains(c.name)).ToArray();
            var p = so.FindProperty("hudDisembunyikan");
            p.arraySize = hud.Length;
            for (int i = 0; i < hud.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = hud[i].gameObject;
            so.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log("[Cutscene] HUD disembunyikan: " + string.Join(", ", hud.Select(h => h.name)));
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = root.gameObject;
        Debug.Log("[Cutscene] Cutscene pembuka terpasang di GamePlay. Main Hari 1 dengan save baru (F1 > Reset) untuk melihatnya.");
    }

    // ================= Bantuan =================

    static RectTransform BuatAktor(string nama, Transform induk, string pathData)
    {
        // berdiri di tengah, kaki di balik meja depan (seperti pelanggan, sedikit lebih besar)
        var r = Rect(nama, induk, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), new Vector2(0f, -450f), new Vector2(600f, 800f));
        var tubuh = Stretch("Tubuh", r);
        tubuh.pivot = new Vector2(0.5f, 0f);
        var data = AssetDatabase.LoadAssetAtPath<DataPelanggan>(pathData);
        var img = Gambar(tubuh, data != null && data.tenang != null && data.tenang.Length > 0 ? data.tenang[0] : null, Color.white, false);
        img.preserveAspect = true;
        if (data == null) Debug.LogWarning("[Cutscene] Data tokoh tidak ditemukan: " + pathData);
        r.gameObject.SetActive(false);
        return r;
    }

    static void IsiAktor(SerializedProperty el, Speaker s, RectTransform r)
    {
        el.FindPropertyRelative("speaker").enumValueIndex = (int)s;
        el.FindPropertyRelative("root").objectReferenceValue = r;
        el.FindPropertyRelative("tubuh").objectReferenceValue = r.Find("Tubuh").GetComponent<Image>();
        string path = s == Speaker.PakKumis ? "Assets/Data/Pelanggan/pak_kumis.asset" : "Assets/Data/Pelanggan/abah.asset";
        el.FindPropertyRelative("data").objectReferenceValue = AssetDatabase.LoadAssetAtPath<DataPelanggan>(path);
    }

    static void IsiGaya(SerializedProperty el, Speaker s, Color warna, float nada)
    {
        el.FindPropertyRelative("speaker").enumValueIndex = (int)s;
        el.FindPropertyRelative("warnaTag").colorValue = warna;
        el.FindPropertyRelative("nadaBlip").floatValue = nada;
    }

    static void Obj(SerializedObject so, string nama, Object nilai)
    {
        var p = so.FindProperty(nama);
        if (p == null) { Debug.LogError("[Cutscene] Field tidak ada: " + nama); return; }
        p.objectReferenceValue = nilai;
    }

    static Sprite Sp(string nama) => AssetDatabase.LoadAssetAtPath<Sprite>(Seni + nama + ".png");

    static RectTransform Rect(string nama, Transform induk, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 ukuran)
    {
        var go = new GameObject(nama, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(induk, false);
        var r = (RectTransform)go.transform;
        r.anchorMin = r.anchorMax = anchor;
        r.pivot = pivot;
        r.anchoredPosition = pos;
        r.sizeDelta = ukuran;
        return r;
    }

    static RectTransform Stretch(string nama, Transform induk)
    {
        var r = Rect(nama, induk, Vector2.zero, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
        return r;
    }

    // tarik penuh ke induk dengan jarak tepi (min = kiri-bawah, max = kanan-atas, negatif = ke dalam)
    static void Isi(RectTransform r, Vector2 min, Vector2 max)
    {
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.pivot = new Vector2(0.5f, 0.5f);
        r.offsetMin = min; r.offsetMax = max;
    }

    static Image Gambar(RectTransform r, Sprite s, Color warna, bool raycast)
    {
        var img = r.gameObject.AddComponent<Image>();
        img.sprite = s;
        img.color = warna;
        img.raycastTarget = raycast;
        return img;
    }

    static Image Iris(Image img) { img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 1f; return img; }

    static TextMeshProUGUI Teks(string nama, Transform induk, string isi, float ukuran, Color warna, TMP_FontAsset font)
    {
        var r = Rect(nama, induk, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200f, 50f));
        var t = r.gameObject.AddComponent<TextMeshProUGUI>();
        if (font != null) t.font = font;
        t.text = isi;
        t.fontSize = ukuran;
        t.color = warna;
        t.raycastTarget = false;
        return t;
    }

    static Button Tombol(string nama, Transform induk, string label, Vector2 pos, TMP_FontAsset font)
    {
        var r = Rect(nama, induk, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), pos, new Vector2(126f, 54f));
        var img = Iris(Gambar(r, Sp("cs_tombol"), Color.white, true));
        var b = r.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        var t = Teks("Label", r, label, 28, Coklat, font);
        Isi(t.rectTransform, Vector2.zero, Vector2.zero);
        t.alignment = TextAlignmentOptions.Center;
        return b;
    }
}
#endif
