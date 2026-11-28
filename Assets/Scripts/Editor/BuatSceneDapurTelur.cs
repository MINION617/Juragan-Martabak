using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Membuat scene dapur martabak telur: lantai + (kiri ke kanan) meja besar, kompor, meja kecil.
// Posisi dihitung dari kanvas asli 1679x937 (skala 1.1, jarak antar benda 50) agar tinggi relatifnya tetap.
public static class BuatSceneDapurTelur
{
    const string Folder = "Assets/Art/Gameplay/DapurTelur/";
    const string PathScene = "Assets/Scenes/DapurTelur.unity";

    [MenuItem("Juragan Martabak/Buat Scene Dapur Telur")]
    static void Buat()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(PathScene) != null)
        {
            Debug.LogWarning($"[DapurTelur] {PathScene} sudah ada, tidak ditimpa.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        foreach (var nama in new[] { "lantai_dapur", "meja_besar", "kompor", "meja_kecil" }) AturImpor(nama);

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var kamera = new GameObject("Main Camera", typeof(Camera)).GetComponent<Camera>();
        kamera.tag = "MainCamera";
        kamera.orthographic = true;
        kamera.orthographicSize = 5.4f;
        kamera.clearFlags = CameraClearFlags.SolidColor;
        kamera.transform.position = new Vector3(0f, 0f, -10f);

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        var canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Lantai 3200x792 dibuat setinggi layar; sisi kiri/kanan terpotong agar kotak-kotaknya tidak gepeng.
        Gambar(canvas.transform, "Lantai", "lantai_dapur", Vector2.zero, new Vector2(1080f * 3200f / 792f, 1080f));
        Gambar(canvas.transform, "MejaBesar", "meja_besar", new Vector2(-428.95f, -12.1f), new Vector2(965.8f, 625.9f));
        Gambar(canvas.transform, "Kompor", "kompor", new Vector2(282.15f, -119.9f), new Vector2(356.4f, 575.3f));
        Gambar(canvas.transform, "MejaKecil", "meja_kecil", new Vector2(711.1f, -12.1f), new Vector2(401.5f, 625.9f));

        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), PathScene);
        Debug.Log($"[DapurTelur] Scene dibuat: {PathScene}");
    }

    static void Gambar(Transform induk, string nama, string sprite, Vector2 posisi, Vector2 ukuran)
    {
        var go = new GameObject(nama, typeof(RectTransform), typeof(Image));
        var rt = (RectTransform)go.transform;
        rt.SetParent(induk, false);
        rt.anchoredPosition = posisi;
        rt.sizeDelta = ukuran;
        var img = go.GetComponent<Image>();
        img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Folder + sprite + ".png");
        img.raycastTarget = false;
        if (img.sprite == null) Debug.LogError($"[DapurTelur] Sprite tidak ditemukan: {Folder}{sprite}.png");
    }

    static void AturImpor(string nama)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(Folder + nama + ".png");
        if (imp == null) return;
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.mipmapEnabled = false;
        imp.alphaIsTransparency = true;
        imp.maxTextureSize = 4096;   // lantai lebarnya 3200 px; 2048 akan membuatnya buram
        imp.SaveAndReimport();
    }
}
