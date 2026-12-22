using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Tema kios (Merah Putih, Puasa): tiap bagian = barang Toko sendiri (latar toko, latar dapur, 6 dekor) + Paket Tema.
// Menu ini membuat aset barang di Resources/ItemToko dan memasang objeknya di GamePlay, DapurTelur, DapurManis
// dan AturDekorasi (DekorasiMeja / AturDekorasiUI). Aman dijalankan ulang: objek & barang yang sudah ada diperbarui.
public static class TemaBuilder
{
    const string FolderArt = "Assets/Art/Tema";
    const string FolderItem = "Assets/Resources/ItemToko";
    const int HargaLatar = 120000, HargaDekor = 60000, HargaPaket = 450000, HariBuka = 3;

    class Bagian
    {
        public string id, nama, sprite; public LokasiStasiun lokasi; public string slot;
        public Vector2 pos; public float lebar;   // dekor: posisi & lebar di koordinat scene
    }
    // Dekor Kasir yang berdiri di atas meja: digambar di depan MejaDepan. Sisanya (lantai, dinding, gantung) di belakang meja.
    static readonly HashSet<string> DiAtasMeja = new HashSet<string>
    {
        "Dekor_KucingTidur", "Dekor_Mixer", "Dekor_KalengMentega", "Dekor_ToplesBesar", "Dekor_TumpukanKotak",
        "Tema_MP_BenderaKecil", "Tema_PS_ToplesKue"
    };

    static int UrutanKasir(Transform induk, Pasang p, string batasBelakang)
    {
        var lama = induk.Find("Dekor" + p.item.id);
        if (lama != null) lama.SetAsLastSibling();   // supaya indeks tidak bergeser saat dipindah
        return DiAtasMeja.Contains(p.item.id) ? induk.Find("MejaDepan").GetSiblingIndex() + 1 : induk.Find(batasBelakang).GetSiblingIndex();
    }

    class Tema { public string kode, nama, latarDepan, latarDapur, ikonPaket; public Bagian[] dekor; }

    static readonly Tema[] SemuaTema =
    {
        new Tema
        {
            kode = "MP", nama = "Merah Putih", latarDepan = "tema_merahputih_latar_depan", latarDapur = "tema_merahputih_latar_dapur", ikonPaket = "tema_mp_umbul_umbul",
            dekor = new[]
            {
                D("UmbulUmbul", "Umbul-umbul", "tema_mp_umbul_umbul", LokasiStasiun.MejaDepan, 0, 495, 1000),
                D("Lampu", "Lampu Merah Putih", "tema_mp_lampu", LokasiStasiun.MejaDepan, 0, 400, 900),
                D("KerupukLomba", "Kerupuk Lomba", "tema_mp_kerupuk_lomba", LokasiStasiun.MejaDepan, 430, 300, 320),
                D("BenderaTiang", "Bendera Tiang", "tema_mp_bendera_tiang", LokasiStasiun.MejaDepan, 830, -80, 230),
                D("Taplak", "Taplak Merah Putih", "tema_mp_taplak", LokasiStasiun.DapurTelur, -235, 455, 170),
                D("BenderaKecil", "Toples Bendera", "tema_mp_bendera_kecil", LokasiStasiun.MejaDepan, -370, -435, 120),
            }
        },
        new Tema
        {
            kode = "PS", nama = "Puasa", latarDepan = "tema_puasa_latar_depan", latarDapur = "tema_puasa_latar_dapur", ikonPaket = "tema_ps_lampion",
            dekor = new[]
            {
                D("BulanBintang", "Bulan Bintang", "tema_ps_bulan_bintang", LokasiStasiun.MejaDepan, 0, 455, 700),
                D("Ketupat", "Ketupat Gantung", "tema_ps_ketupat", LokasiStasiun.MejaDepan, -830, 290, 160),
                D("Lampion", "Lampion", "tema_ps_lampion", LokasiStasiun.MejaDepan, 830, 290, 150),
                D("MejaTakjil", "Meja Takjil", "tema_ps_meja_takjil", LokasiStasiun.MejaDepan, -660, -150, 340),
                D("Bedug", "Bedug Kecil", "tema_ps_bedug", LokasiStasiun.DapurTelur, 560, 440, 120),
                D("ToplesKue", "Toples Kue Lebaran", "tema_ps_toples_kue", LokasiStasiun.MejaDepan, -665, -440, 190),
            }
        },
    };

    // Dekor biasa (bukan tema): gambar di Art/Dekorasi, dibeli satuan, bisa digeser di Atur Dekorasi.
    const string FolderDekor = "Assets/Art/Dekorasi";
    static readonly (Bagian b, int harga, int hari)[] DekorBiasa =
    {
        (D("MejaMakanSaus", "Meja Makan (Saus)", "area_makan_kiri", LokasiStasiun.MejaDepan, -560, -140, 440), 80000, 2),
        (D("MejaMakanBunga", "Meja Makan (Bunga)", "area_makan_kanan", LokasiStasiun.MejaDepan, 560, -140, 440), 80000, 2),
        (D("KucingTidur", "Kucing Tidur", "dekor_kucing_tidur", LokasiStasiun.MejaDepan, 690, -440, 250), 80000, 4),
        (D("KipasAngin", "Kipas Angin Dinding", "dekor_kipas_angin", LokasiStasiun.MejaDepan, -840, 250, 170), 60000, 2),
        (D("Kalender", "Kalender", "dekor_kalender", LokasiStasiun.MejaDepan, 840, 210, 150), 40000, 2),
        (D("LampuBohlam", "Lampu Bohlam", "dekor_lampu_bohlam", LokasiStasiun.MejaDepan, 0, 290, 620), 60000, 3),
        (D("PapanNama", "Papan Nama Juragan", "palang_mahkota", LokasiStasiun.MejaDepan, 430, 170, 260), 100000, 5),
        (D("Logo", "Stiker Logo Juragan", "logo_mahkota", LokasiStasiun.MejaDepan, -620, 160, 230), 60000, 5),
        (D("RakPiring", "Rak Piring", "dekor_rak_piring", LokasiStasiun.DapurTelur, 470, 350, 200), 60000, 4),
        (D("GantunganCabai", "Gantungan Cabai", "dekor_gantungan_cabai", LokasiStasiun.DapurTelur, 900, 350, 70), 40000, 3),
        (D("ToplesBesar", "Toples Meses & Keju", "dekor_toples_besar", LokasiStasiun.MejaDepan, 450, -425, 200), 60000, 2),
        (D("Mixer", "Mixer Jadul", "dekor_mixer_jadul", LokasiStasiun.MejaDepan, -235, -385, 190), 80000, 3),
        (D("PapanResep", "Papan Resep", "dekor_papan_resep", LokasiStasiun.MejaDepan, 840, -10, 110), 60000, 2),
        (D("KalengMentega", "Kaleng Mentega", "dekor_kaleng_mentega", LokasiStasiun.MejaDepan, -500, -445, 130), 40000, 2),
        (D("TumpukanKotak", "Tumpukan Kotak", "kotak_mahkota_tengah", LokasiStasiun.MejaDepan, 215, -400, 170), 60000, 4),
        (D("LampuMartabak", "Lampu Martabak", "dekor_lampu_martabak", LokasiStasiun.MejaDepan, 480, 420, 90), 80000, 5),
    };

    [MenuItem("Juragan Martabak/Tema/Bangun Dekor Tambahan (barang + scene)")]
    public static void BangunDekorTambahan()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { FolderDekor }))
        {
            var imp = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
            if (imp.textureType == TextureImporterType.Sprite && imp.spriteImportMode == SpriteImportMode.Single && !imp.mipmapEnabled) continue;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.maxTextureSize = 1024;
            imp.SaveAndReimport();
        }
        var barang = new List<Pasang>();
        foreach (var (b, harga, hari) in DekorBiasa)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{FolderDekor}/{b.sprite}.png");
            var it = Item("Dekor_" + b.id, b.nama, sp, b.lokasi, "", "", harga);
            it.hariSyarat = hari;
            barang.Add(new Pasang { item = it, sprite = sp, lokasi = b.lokasi, pos = b.pos, lebar = b.lebar });
        }
        PasangGamePlay(barang);
        PasangDapur("Assets/Scenes/DapurTelur.unity", LokasiStasiun.DapurTelur, barang);
        PasangDapur("Assets/Scenes/DapurManis.unity", LokasiStasiun.DapurManis, barang);
        PasangAturDekorasi(barang);
        AssetDatabase.SaveAssets();
        Debug.Log($"[Dekor] Selesai: {barang.Count} dekor tambahan dipasang.");
    }

    static Bagian D(string id, string nama, string sprite, LokasiStasiun lokasi, float x, float y, float lebar) =>
        new Bagian { id = id, nama = nama, sprite = sprite, lokasi = lokasi, pos = new Vector2(x, y), lebar = lebar };

    [MenuItem("Juragan Martabak/Tema/Bangun Tema (barang + scene)")]
    public static void Bangun()
    {
        ImporSprite();
        var barang = BuatBarang();
        PasangGamePlay(barang);
        PasangDapur("Assets/Scenes/DapurTelur.unity", LokasiStasiun.DapurTelur, barang);
        PasangDapur("Assets/Scenes/DapurManis.unity", LokasiStasiun.DapurManis, barang);
        PasangAturDekorasi(barang);
        PasangMainMenu();
        AssetDatabase.SaveAssets();
        Debug.Log($"[Tema] Selesai: {barang.Count} barang tema dipasang.");
    }

    // ---------- aset ----------

    static void ImporSprite()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { FolderArt }))
        {
            var imp = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
            if (imp.textureType == TextureImporterType.Sprite && !imp.mipmapEnabled) continue;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.maxTextureSize = 2048;
            imp.SaveAndReimport();
        }
    }

    static Sprite Sp(string nama) => AssetDatabase.LoadAssetAtPath<Sprite>($"{FolderArt}/{nama}.png");

    // Info pemasangan per barang: sprite di scene, lokasi, posisi/lebar (latar: lebar 0).
    class Pasang { public DataItemToko item; public Sprite sprite; public LokasiStasiun lokasi; public Vector2 pos; public float lebar; public string kodeTema; }

    static List<Pasang> BuatBarang()
    {
        var hasil = new List<Pasang>();
        foreach (var t in SemuaTema)
        {
            var isi = new List<DataItemToko>();
            var latarDepan = Item($"Tema_{t.kode}_LatarDepan", $"Latar Toko {t.nama}", Sp(t.latarDepan), LokasiStasiun.MejaDepan, "LatarDepan", t.nama, HargaLatar);
            var latarDapur = Item($"Tema_{t.kode}_LatarDapur", $"Latar Dapur {t.nama}", Sp(t.latarDapur), LokasiStasiun.DapurTelur, "LatarDapur", t.nama, HargaLatar);
            isi.Add(latarDepan); isi.Add(latarDapur);
            hasil.Add(new Pasang { item = latarDepan, sprite = Sp(t.latarDepan), lokasi = LokasiStasiun.MejaDepan, kodeTema = t.kode });
            hasil.Add(new Pasang { item = latarDapur, sprite = Sp(t.latarDapur), lokasi = LokasiStasiun.DapurTelur, kodeTema = t.kode });
            foreach (var b in t.dekor)
            {
                var it = Item($"Tema_{t.kode}_{b.id}", b.nama, Sp(b.sprite), b.lokasi, "", t.nama, HargaDekor);
                isi.Add(it);
                hasil.Add(new Pasang { item = it, sprite = Sp(b.sprite), lokasi = b.lokasi, pos = b.pos, lebar = b.lebar, kodeTema = t.kode });
            }
            var paket = Item($"Tema_{t.kode}_Paket", $"Paket {t.nama}", Sp(t.ikonPaket), LokasiStasiun.MejaDepan, "", t.nama, HargaPaket);
            paket.isiPaket = isi.ToArray();
            EditorUtility.SetDirty(paket);
        }
        return hasil;
    }

    static DataItemToko Item(string id, string nama, Sprite sprite, LokasiStasiun lokasi, string slot, string tema, int harga)
    {
        string path = $"{FolderItem}/{id}.asset";
        var it = AssetDatabase.LoadAssetAtPath<DataItemToko>(path);
        if (it == null) { it = ScriptableObject.CreateInstance<DataItemToko>(); AssetDatabase.CreateAsset(it, path); }
        it.id = id; it.nama = nama; it.kategori = KategoriItem.Dekorasi; it.sprite = sprite;
        it.hargaDasar = harga; it.hariSyarat = HariBuka; it.lokasi = lokasi; it.slot = slot; it.tema = tema;
        it.isiPaket = null;
        EditorUtility.SetDirty(it);
        return it;
    }

    // ---------- scene ----------

    static readonly HashSet<string> sudahTerbuka = new HashSet<string>();

    static UnityEngine.SceneManagement.Scene Buka(string path)
    {
        var s = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path);
        if (s.isLoaded) { sudahTerbuka.Add(path); return s; }
        return EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
    }

    static void Tutup(UnityEngine.SceneManagement.Scene s)
    {
        EditorSceneManager.SaveScene(s);
        if (!sudahTerbuka.Remove(s.path)) EditorSceneManager.CloseScene(s, true);   // scene yang dibuka pengguna tetap terbuka
    }

    // Depan kios di Main Menu: dekor gantung/berdiri yang sedang terpasang ikut tampil, ukuran & posisi sendiri.
    static readonly (string id, string sprite, float x, float y, float lebar)[] Fasad =
    {
        ("Dekorasi_5", "Assets/Art/Gameplay/MejaDepan/Dekorasi/dekor_bendera.png", -260, 30, 420),          // Bendera Hias
        ("Tema_MP_UmbulUmbul", "tema_mp_umbul_umbul", 0, 40, 1000),
        ("Tema_MP_Lampu", "tema_mp_lampu", 0, -10, 900),
        ("Tema_MP_KerupukLomba", "tema_mp_kerupuk_lomba", 330, -60, 220),
        ("Tema_MP_BenderaTiang", "tema_mp_bendera_tiang", 600, -200, 150),
        ("Tema_PS_BulanBintang", "tema_ps_bulan_bintang", 0, 30, 650),
        ("Tema_PS_Ketupat", "tema_ps_ketupat", -500, 10, 100),
        ("Tema_PS_Lampion", "tema_ps_lampion", 520, -60, 100),
        ("Tema_PS_MejaTakjil", "tema_ps_meja_takjil", 380, -290, 240),
    };

    static void PasangMainMenu()
    {
        var s = Buka("Assets/Scenes/MainMenu.unity");
        var bg = Cari(s, "Canvas/Background");
        var latar = bg.Find("LatarT1Dalam");
        var wadah = bg.Find("DekorasiFasad") as RectTransform;
        if (wadah == null)
        {
            wadah = new GameObject("DekorasiFasad", typeof(RectTransform)).GetComponent<RectTransform>();
            wadah.SetParent(bg, false);
        }
        wadah.anchorMin = wadah.anchorMax = new Vector2(0.5f, 0.5f);
        wadah.sizeDelta = new Vector2(1920f, 1080f);
        wadah.anchoredPosition = Vector2.zero;
        wadah.SetSiblingIndex(latar.GetSiblingIndex() + 1);
        var dm = wadah.GetComponent<DekorasiMeja>();
        if (dm == null) dm = wadah.gameObject.AddComponent<DekorasiMeja>();
        var so = new SerializedObject(dm);
        so.FindProperty("posisiTetap").boolValue = true;
        so.ApplyModifiedPropertiesWithoutUndo();

        foreach (var f in Fasad)
        {
            var item = AssetDatabase.LoadAssetAtPath<DataItemToko>($"{FolderItem}/{f.id}.asset");
            if (item == null) { Debug.LogWarning($"[Tema] {f.id} tidak ada"); continue; }
            var sprite = f.sprite.StartsWith("Assets/") ? AssetDatabase.LoadAssetAtPath<Sprite>(f.sprite) : Sp(f.sprite);
            var p = new Pasang { item = item, sprite = sprite, pos = new Vector2(f.x, f.y), lebar = f.lebar };
            Daftar(dm, item, ObjekDekor(wadah, p, wadah.childCount).gameObject);
        }
        Tutup(s);
    }

    static Transform Cari(UnityEngine.SceneManagement.Scene s, string jalur)
    {
        foreach (var root in s.GetRootGameObjects())
        {
            if (root.name == jalur) return root.transform;
            if (jalur.StartsWith(root.name + "/"))
            {
                var t = root.transform.Find(jalur.Substring(root.name.Length + 1));
                if (t != null) return t;
            }
        }
        throw new System.Exception($"[Tema] {jalur} tidak ada di {s.path}");
    }

    // Objek dekor: Image preserveAspect di posisi/lebar tertentu (tinggi mengikuti gambar).
    static RectTransform ObjekDekor(Transform induk, Pasang p, int urutan)
    {
        var rt = ObjekImage(induk, "Dekor" + p.item.id, p.sprite);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(p.lebar, p.lebar * p.sprite.rect.height / p.sprite.rect.width);
        rt.anchoredPosition = p.pos;
        rt.SetSiblingIndex(Mathf.Min(urutan, induk.childCount - 1));
        rt.gameObject.SetActive(false);
        return rt;
    }

    // Latar tema: salinan rect latar asli, tepat di atasnya.
    static RectTransform ObjekLatar(Transform asli, Pasang p, Sprite sprite)
    {
        var rt = ObjekImage(asli.parent, "Latar" + p.item.id, sprite);
        var a = (RectTransform)asli;
        rt.anchorMin = a.anchorMin; rt.anchorMax = a.anchorMax; rt.pivot = a.pivot;
        rt.sizeDelta = a.sizeDelta; rt.anchoredPosition = a.anchoredPosition; rt.localScale = a.localScale;
        rt.SetSiblingIndex(a.GetSiblingIndex() + 1);
        rt.gameObject.SetActive(false);
        return rt;
    }

    static RectTransform ObjekImage(Transform induk, string nama, Sprite sprite)
    {
        var t = induk.Find(nama);
        var go = t != null ? t.gameObject : new GameObject(nama, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(induk, false);
        go.layer = induk.gameObject.layer;
        var img = go.GetComponent<Image>();
        img.sprite = sprite; img.preserveAspect = true; img.raycastTarget = false;
        return (RectTransform)go.transform;
    }

    // Tambah (atau perbarui) pasangan item/objek di DekorasiMeja.
    static void Daftar(DekorasiMeja dm, DataItemToko item, GameObject objek)
    {
        var so = new SerializedObject(dm);
        var pi = so.FindProperty("item"); var po = so.FindProperty("objek");
        int i = 0;
        for (; i < pi.arraySize; i++) if (pi.GetArrayElementAtIndex(i).objectReferenceValue == item) break;
        if (i == pi.arraySize) { pi.arraySize++; po.arraySize = pi.arraySize; }
        pi.GetArrayElementAtIndex(i).objectReferenceValue = item;
        po.GetArrayElementAtIndex(i).objectReferenceValue = objek;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void PasangGamePlay(List<Pasang> barang)
    {
        var s = Buka("Assets/Scenes/GamePlay.unity");
        var bg = Cari(s, "Canvas/Background");
        var latarAsli = bg.Find("LatarT1Dalam");
        var dm = bg.GetComponentInChildren<DekorasiMeja>(true);
        foreach (var p in barang.Where(b => b.lokasi == LokasiStasiun.MejaDepan))
        {
            var obj = p.item.Latar ? ObjekLatar(latarAsli, p, p.sprite) : ObjekDekor(bg, p, UrutanKasir(bg, p, "Pelanggan"));
            Daftar(dm, p.item, obj.gameObject);
        }
        Tutup(s);
    }

    static void PasangDapur(string path, LokasiStasiun lokasi, List<Pasang> barang)
    {
        var s = Buka(path);
        var dm = s.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<DekorasiMeja>(true)).First();
        var latarAsli = s.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Image>(true))
                         .First(i => i.sprite != null && i.sprite.name == "latar_dapur_telur").transform;
        foreach (var p in barang)
        {
            RectTransform obj;
            if (p.item.Latar && p.item.slot == "LatarDapur") obj = ObjekLatar(latarAsli, p, p.sprite);   // kedua dapur
            else if (!p.item.Latar && p.lokasi == lokasi) obj = ObjekDekor(dm.transform, p, dm.transform.childCount);
            else continue;
            Daftar(dm, p.item, obj.gameObject);
        }
        Tutup(s);
    }

    static void PasangAturDekorasi(List<Pasang> barang)
    {
        var s = Buka("Assets/Scenes/AturDekorasi.unity");
        var ui = s.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<AturDekorasiUI>(true)).First();
        var so = new SerializedObject(ui);
        var depan = (Transform)so.FindProperty("pratinjau").objectReferenceValue;
        var lok = so.FindProperty("pratinjauLokasi");
        var dapur = new Dictionary<LokasiStasiun, Transform>
        {
            { LokasiStasiun.DapurTelur, (Transform)lok.GetArrayElementAtIndex(1).objectReferenceValue },
            { LokasiStasiun.DapurManis, (Transform)lok.GetArrayElementAtIndex(2).objectReferenceValue },
        };
        var arr = so.FindProperty("dekor");

        void Entri(DataItemToko item, RectTransform objek)
        {
            int i = 0;
            for (; i < arr.arraySize; i++)
                if (arr.GetArrayElementAtIndex(i).FindPropertyRelative("objek").objectReferenceValue == objek) break;
            if (i == arr.arraySize) arr.arraySize++;
            var e = arr.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("item").objectReferenceValue = item;
            e.FindPropertyRelative("objek").objectReferenceValue = objek;
        }

        foreach (var p in barang)
        {
            if (p.item.slot == "LatarDepan")
                Entri(p.item, ObjekLatar(depan.Find("LatarDalam"), p, p.sprite));
            else if (p.item.slot == "LatarDapur")
            {
                string kode = p.kodeTema == "MP" ? "merahputih" : "puasa";
                foreach (var kv in dapur)
                {
                    string nama = kv.Key == LokasiStasiun.DapurTelur ? "pratinjau_dapur_telur" : "pratinjau_dapur_manis";
                    // pratinjau dapur = tangkapan layar; latar tema = tangkapan layar yang latarnya sudah diganti, menutup penuh
                    var rt = ObjekImage(kv.Value, "Latar" + p.item.id, Sp($"{nama}_{kode}"));
                    rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
                    rt.GetComponent<Image>().preserveAspect = false;
                    rt.SetSiblingIndex(0);
                    rt.gameObject.SetActive(false);
                    Entri(p.item, rt);
                }
            }
            else if (p.lokasi == LokasiStasiun.MejaDepan)
                Entri(p.item, ObjekDekor(depan, p, UrutanKasir(depan, p, "MejaDepan")));
            else
                Entri(p.item, ObjekDekor(dapur[p.lokasi], p, dapur[p.lokasi].childCount));
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        Tutup(s);
    }
}
