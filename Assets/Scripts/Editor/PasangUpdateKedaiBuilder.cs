using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Memastikan seluruh aset gambar & audio baru di Assets/Resources/UpdateKedai/ serta DataItemToko baru
/// selalu terimpor sebagai Sprite Single FullRect / Audio 2D Mono dan tersambung bersih begitu Unity me-refresh aset.
/// </summary>
[InitializeOnLoad]
public static class PasangUpdateKedaiBuilder
{
    const string KunciEditor = "JuraganMartabak_UpdateKedai_Synced_v1";

    static PasangUpdateKedaiBuilder()
    {
        EditorApplication.delayCall += SinkronkanOtomatisSekali;
    }

    static void SinkronkanOtomatisSekali()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        // Cek apakah salah satu sprite baru belum terbaca sebagai Sprite
        var cek = Resources.Load<Sprite>("UpdateKedai/Art/latar_menu_dan_langit");
        if (cek != null && SessionState.GetBool(KunciEditor, false)) return;
        SessionState.SetBool(KunciEditor, true);
        SinkronkanAsetUpdate();
    }

    [MenuItem("Juragan Martabak/Sinkronkan Aset Update (Intro, Audio & Dekorasi)")]
    public static void SinkronkanAsetUpdate()
    {
        int ubahSprite = 0, ubahAudio = 0, ubahToko = 0;

        // 1) Pastikan semua PNG di UpdateKedai/Art bertipe Sprite (2D and UI), Single, FullRect
        string[] guidsTex = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/UpdateKedai/Art" });
        foreach (string g in guidsTex)
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            var imp = AssetImporter.GetAtPath(p) as TextureImporter;
            if (imp == null) continue;

            int ukuranMaks = p.Contains("latar_menu_dan_langit") ? 4096 : 2048;
            bool perlu = imp.textureType != TextureImporterType.Sprite
                         || imp.spriteImportMode != SpriteImportMode.Single
                         || imp.maxTextureSize != ukuranMaks;

            var st = new TextureImporterSettings();
            imp.ReadTextureSettings(st);
            if (st.spriteMeshType != SpriteMeshType.FullRect) perlu = true;

            if (perlu)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.mipmapEnabled = false;
                imp.alphaIsTransparency = true;
                imp.maxTextureSize = ukuranMaks;
                st.spriteMeshType = SpriteMeshType.FullRect;
                imp.SetTextureSettings(st);
                imp.SaveAndReimport();
                ubahSprite++;
            }
        }

        // 2) Pastikan semua WAV di UpdateKedai/Audio bertipe 2D Mono Preload
        string[] guidsAud = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Resources/UpdateKedai/Audio" });
        foreach (string g in guidsAud)
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            var imp = AssetImporter.GetAtPath(p) as AudioImporter;
            if (imp == null) continue;
            if (!imp.forceToMono)
            {
                imp.forceToMono = true;
                imp.SaveAndReimport();
                ubahAudio++;
            }
        }

        // 3) Pastikan ke-14 DataItemToko baru menautkan Sprite dengan benar
        var peta = new (string asset, string sprite)[]
        {
            ("Dekorasi_SkinDindingSage",     "skin_dinding_meja_sage"),
            ("Dekorasi_SkinDindingKrem",     "skin_dinding_meja_krem"),
            ("Dekorasi_SkinMejaModern",      "skin_meja_depan_modern"),
            ("Dekorasi_SpandukWarung",       "dekor_spanduk_warung"),
            ("Dekorasi_BangkuPlastik",       "dekor_bangku_plastik"),
            ("Dekorasi_SampahTisuMeja",      "dekor_sampah_tisu_meja"),
            ("Dekorasi_KipasMeja",           "dekor_kipas_meja"),
            ("Dekorasi_SkinLatarAsinBata",   "skin_latar_dapur_asin_bata"),
            ("Dekorasi_SkinKomporEmas",      "skin_kompor_stainless_emas"),
            ("Dekorasi_AcarCabai",           "dekor_acar_cabai"),
            ("Dekorasi_KalenderSerbet",      "dekor_kalender_serbet"),
            ("Dekorasi_SkinLatarManisPastel","skin_latar_dapur_manis_pastel"),
            ("Dekorasi_SkinTongKucing",      "skin_tong_sampah_kucing"),
            ("Dekorasi_KalengSusuMentega",   "dekor_kaleng_susu_mentega"),
        };

        foreach (var (namaAset, namaSprite) in peta)
        {
            string pathToko = $"Assets/Resources/ItemToko/{namaAset}.asset";
            string pathSpr = $"Assets/Resources/UpdateKedai/Art/{namaSprite}.png";
            if (!File.Exists(pathToko) || !File.Exists(pathSpr)) continue;

            var item = AssetDatabase.LoadAssetAtPath<DataItemToko>(pathToko);
            var spr = AssetDatabase.LoadAssetAtPath<Sprite>(pathSpr);
            if (item != null && spr != null && item.sprite != spr)
            {
                item.sprite = spr;
                EditorUtility.SetDirty(item);
                ubahToko++;
            }
        }

        if (ubahToko > 0) AssetDatabase.SaveAssets();
        if (ubahSprite > 0 || ubahAudio > 0 || ubahToko > 0)
            Debug.Log($"[UpdateKedai] Sinkronisasi selesai (sprite: {ubahSprite}, audio: {ubahAudio}, item Toko: {ubahToko}).");
    }
}
