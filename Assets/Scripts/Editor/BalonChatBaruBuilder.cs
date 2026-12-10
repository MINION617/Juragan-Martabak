#if UNITY_EDITOR
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu "Juragan Martabak/Pasang Balon Chat Baru + Naikkan Pelanggan":
// 1. Atur impor sprite balon2_* (Sprite, 9-slice).
// 2. Pelanggan.prefab: Balon jadi kotak krem bergaris coklat (bayangan, badan, ekor, tag nama, panah lanjut) dan
//    disambungkan ke BalonChat. Teks lama dipakai lagi. Aman dijalankan ulang (anak buatan lama dihapus dulu).
// 3. GamePlay: Slot1-3 pelanggan dinaikkan ke y = SlotY.
public static class BalonChatBaruBuilder
{
    const string PathPrefab = "Assets/Prefabs/Pelanggan.prefab";
    const string PathScene = "Assets/Scenes/GamePlay.unity";
    const string Seni = "Assets/Art/UI/Pesanan/";
    const string Font = "Assets/Fonts/Fredoka-Bold SDF.asset";
    const float SlotY = -332f;   // semula -392
    static readonly Vector2 UkuranBalon = new Vector2(560f, 190f);
    static readonly string[] AnakBuatan = { "Bayangan", "Badan", "Ekor", "TagNama", "Panah" };

    [MenuItem("Juragan Martabak/Pasang Balon Chat Baru + Naikkan Pelanggan")]
    public static void Pasang()
    {
        AturImpor("balon2_badan", 40);
        AturImpor("balon2_tag", 22);
        AturImpor("balon2_ekor", 0);
        AturImpor("balon2_panah", 0);
        if (!PasangDiPrefab()) return;
        NaikkanSlot();
    }

    static void AturImpor(string nama, int tepi)
    {
        string path = Seni + nama + ".png";
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null) { Debug.LogError("[Balon] Gambar tidak ditemukan: " + path); return; }
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spriteBorder = new Vector4(tepi, tepi, tepi, tepi);
        imp.alphaIsTransparency = true;
        imp.mipmapEnabled = false;
        imp.SaveAndReimport();
    }

    static Sprite Sp(string nama) => AssetDatabase.LoadAssetAtPath<Sprite>(Seni + nama + ".png");

    static bool PasangDiPrefab()
    {
        var root = PrefabUtility.LoadPrefabContents(PathPrefab);
        try
        {
            var balon = root.GetComponentInChildren<BalonChat>(true);
            if (balon == null) { Debug.LogError("[Balon] BalonChat tidak ada di " + PathPrefab); return false; }
            var rb = (RectTransform)balon.transform;
            foreach (var n in AnakBuatan) { var x = rb.Find(n); if (x != null) Object.DestroyImmediate(x.gameObject); }

            var so = new SerializedObject(balon);
            var teks = so.FindProperty("teks").objectReferenceValue as TMP_Text;
            if (teks == null) { Debug.LogError("[Balon] Field teks BalonChat kosong."); return false; }

            // akar balon: hanya penangkap klik (transparan), ukuran tetap
            var imgAkar = balon.GetComponent<Image>();
            if (imgAkar == null) imgAkar = balon.gameObject.AddComponent<Image>();
            imgAkar.sprite = null; imgAkar.color = new Color(1f, 1f, 1f, 0f); imgAkar.raycastTarget = true;
            imgAkar.type = Image.Type.Simple; imgAkar.preserveAspect = false;
            rb.sizeDelta = UkuranBalon;

            var bayangan = Stretch("Bayangan", rb);
            bayangan.offsetMin = bayangan.offsetMax = new Vector2(6f, -8f);
            Iris(Gambar(bayangan, Sp("balon2_badan"), new Color(0.23f, 0.12f, 0.07f, 0.35f)));
            Iris(Gambar(Stretch("Badan", rb), Sp("balon2_badan"), Color.white));

            var ekor = Rect("Ekor", rb, new Vector2(0f, 0f), new Vector2(0.5f, 1f), new Vector2(70f, 9f), new Vector2(60f, 50f));
            Gambar(ekor, Sp("balon2_ekor"), Color.white);

            // teks di atas badan & ekor
            var rt = teks.rectTransform;
            rt.SetParent(rb, false);
            rt.SetAsLastSibling();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(30f, 18f); rt.offsetMax = new Vector2(-46f, -26f);
            teks.enableAutoSizing = true; teks.fontSizeMin = 22f; teks.fontSizeMax = 32f;
            teks.horizontalAlignment = HorizontalAlignmentOptions.Center;
            teks.verticalAlignment = VerticalAlignmentOptions.Middle;
            teks.textWrappingMode = TextWrappingModes.Normal;
            teks.raycastTarget = false;

            // tag nama di kiri atas, lebar mengikuti nama
            var tag = Rect("TagNama", rb, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(22f, 0f), new Vector2(160f, 44f));
            Iris(Gambar(tag, Sp("balon2_tag"), Color.white));
            var hl = tag.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.padding = new RectOffset(20, 20, 4, 6);
            hl.childAlignment = TextAnchor.MiddleCenter;
            hl.childControlWidth = hl.childControlHeight = true;
            hl.childForceExpandWidth = hl.childForceExpandHeight = false;
            var fit = tag.gameObject.AddComponent<ContentSizeFitter>();
            fit.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            var nama = Rect("Nama", tag, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(120f, 34f))
                .gameObject.AddComponent<TextMeshProUGUI>();
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Font);
            if (font != null) nama.font = font;
            nama.text = "Pelanggan"; nama.fontSize = 24f; nama.color = Color.white; nama.raycastTarget = false;
            nama.alignment = TextAlignmentOptions.Center; nama.textWrappingMode = TextWrappingModes.NoWrap;

            var panah = Rect("Panah", rb, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(-26f, 26f), new Vector2(26f, 26f));
            Gambar(panah, Sp("balon2_panah"), Color.white).preserveAspect = true;
            panah.gameObject.SetActive(false);

            so.FindProperty("tagNama").objectReferenceValue = tag.gameObject;
            so.FindProperty("teksNama").objectReferenceValue = nama;
            so.FindProperty("ekor").objectReferenceValue = ekor;
            so.FindProperty("panah").objectReferenceValue = panah;
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, PathPrefab);
            Debug.Log("[Balon] Balon chat baru terpasang di " + PathPrefab);
            return true;
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    static void NaikkanSlot()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(PathScene, OpenSceneMode.Single);
        var canvas = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "Canvas");
        var wadah = canvas != null ? canvas.transform.Find("Background/Pelanggan") : null;
        if (wadah == null) { Debug.LogError("[Balon] Canvas/Background/Pelanggan tidak ditemukan."); return; }
        foreach (var n in new[] { "Slot1", "Slot2", "Slot3" })
        {
            var s = wadah.Find(n) as RectTransform;
            if (s == null) { Debug.LogWarning("[Balon] " + n + " tidak ditemukan."); continue; }
            s.anchoredPosition = new Vector2(s.anchoredPosition.x, SlotY);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[Balon] Slot pelanggan dinaikkan ke y {SlotY}.");
    }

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

    static Image Gambar(RectTransform r, Sprite s, Color warna)
    {
        var img = r.gameObject.AddComponent<Image>();
        img.sprite = s; img.color = warna; img.raycastTarget = false;
        return img;
    }

    static Image Iris(Image img) { img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 1f; return img; }
}
#endif
