#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Editor Builder untuk sistem Komik gaya Zenless Zone Zero:
/// 1. Mengatur impor seluruh gambar di Assets/Art/Komik/*.jpg menjadi Sprite (2D and UI) FullRect.
/// 2. Membuat / memperbarui seluruh ScriptableObject DataKomik (Hari 1 s.d. Hari 10) di Assets/Resources/Komik/
///    sesuai naskah CERITA.md dan tata letak 1:1 dari KomikPreview.
/// 3. Menyediakan menu uji putar langsung saat Play Mode.
/// </summary>
public static class KomikZZZBuilder
{
    const string FolderArt = "Assets/Art/Komik";
    const string FolderData = "Assets/Resources/Komik";

    // Warna tag tokoh (1:1 dengan KomikPreview/style.css)
    static readonly Color TagAbah = Hex("#FFD166");
    static readonly Color TextGelap = Hex("#161105");
    static readonly Color TagKumis = Hex("#FF5C5C");
    static readonly Color TagOma = Hex("#64D2FF");
    static readonly Color TagKamu = Hex("#F5B942");
    static readonly Color TagUdin = Hex("#78D672");
    static readonly Color TagSari = Hex("#FF8FB1");
    static readonly Color TagDinda = Hex("#FFE066");
    static readonly Color TagBayu = Hex("#74C0FC");
    static readonly Color TagLaras = Hex("#D08BFF");

    [MenuItem("Juragan Martabak/Komik ZZZ/Bangun Semua Aset Komik (Import Sprite + Data H1-H10)")]
    public static void BangunSemua()
    {
        ImporSemuaSprite();
        PastikanFolder(FolderData);
        PastikanMaterialSepia();

        BangunH00();
        BangunH01();
        BangunH02();
        BangunH03();
        BangunH04();
        BangunH05();
        BangunH06();
        BangunH07();
        BangunH08();
        BangunH09();
        BangunH10();
        BangunPenutup(true);
        BangunPenutup(false);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[KomikZZZ] Selesai! Seluruh sprite di Assets/Art/Komik diimpor sebagai Sprite dan 10 aset DataKomik (H1-H10) dibuat di Assets/Resources/Komik/.");
    }

    // Menu uji cepat saat Play Mode
    [MenuItem("Juragan Martabak/Komik ZZZ/Uji Putar (Play Mode)/Hari 1 - Kios Abah Buka Lagi")]
    static void UjiH01() => UjiPutar(1);
    [MenuItem("Juragan Martabak/Komik ZZZ/Uji Putar (Play Mode)/Hari 2 - Ojek Langganan")]
    static void UjiH02() => UjiPutar(2);
    [MenuItem("Juragan Martabak/Komik ZZZ/Uji Putar (Play Mode)/Hari 3 - Tiga Langganan")]
    static void UjiH03() => UjiPutar(3);
    [MenuItem("Juragan Martabak/Komik ZZZ/Uji Putar (Play Mode)/Hari 4 - Gosip Pasar")]
    static void UjiH04() => UjiPutar(4);
    [MenuItem("Juragan Martabak/Komik ZZZ/Uji Putar (Play Mode)/Hari 5 - Notifikasi")]
    static void UjiH05() => UjiPutar(5);
    [MenuItem("Juragan Martabak/Komik ZZZ/Uji Putar (Play Mode)/Hari 6 - Martabak Dua Sekawan")]
    static void UjiH06() => UjiPutar(6);
    [MenuItem("Juragan Martabak/Komik ZZZ/Uji Putar (Play Mode)/Hari 7 - Pagi di Kandang")]
    static void UjiH07() => UjiPutar(7);
    [MenuItem("Juragan Martabak/Komik ZZZ/Uji Putar (Play Mode)/Hari 8 - Poster Festival")]
    static void UjiH08() => UjiPutar(8);
    [MenuItem("Juragan Martabak/Komik ZZZ/Uji Putar (Play Mode)/Hari 9 - Pengakuan Pak Kumis")]
    static void UjiH09() => UjiPutar(9);
    [MenuItem("Juragan Martabak/Komik ZZZ/Uji Putar (Play Mode)/Hari 10 - Pagi Festival")]
    static void UjiH10() => UjiPutar(10);

    static void UjiPutar(int hari)
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("[KomikZZZ] Masuk Play Mode dulu untuk menguji pemutar komik.");
            return;
        }
        var data = DataKomik.UntukHari(hari);
        if (data == null || !data.SiapDiputar)
        {
            Debug.LogWarning($"[KomikZZZ] DataKomik Hari {hari} belum siap. Jalankan 'Bangun Semua Aset Komik' dulu.");
            return;
        }
        KomikCutscenePlayer.Putar(data, true);
    }

    public static void ImporSemuaSprite()
    {
        if (!Directory.Exists(FolderArt))
        {
            Debug.LogWarning($"[KomikZZZ] Folder {FolderArt} belum ada.");
            return;
        }

        string[] files = Directory.GetFiles(FolderArt, "*.jpg");
        int diubah = 0;
        foreach (string f in files)
        {
            string assetPath = f.Replace("\\", "/");
            var imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp == null) continue;

            bool perlu = imp.textureType != TextureImporterType.Sprite
                      || imp.spriteImportMode != SpriteImportMode.Single
                      || imp.mipmapEnabled
                      || imp.maxTextureSize < 2048;
            if (perlu)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.mipmapEnabled = false;
                imp.maxTextureSize = 2048;
                imp.textureCompression = TextureImporterCompression.CompressedHQ;
                var settings = new TextureImporterSettings();
                imp.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                imp.SetTextureSettings(settings);
                imp.SaveAndReimport();
                diubah++;
            }
        }
        Debug.Log($"[KomikZZZ] Sprite dicek: {files.Length}, diperbarui: {diubah}.");
    }

    // =========================================================================
    // DEFINISI DATA KOMIK HARI 1 - HARI 10 (1:1 DENGAN CERITA.md & KomikPreview)
    // =========================================================================
    // Prolog (hari 0): diputar sekali saat MAIN! pertama (MainMenuManager), juga kartu "Prolog" di aplikasi Cerita.
    [MenuItem("Juragan Martabak/Komik ZZZ/Bangun Prolog Saja")]
    public static void BangunProlog()
    {
        ImporSemuaSprite();
        BangunH00();
        AssetDatabase.SaveAssets();
    }

    // Penutup (hari 0 = tidak diputar di awal hari): HariGim memutarnya di akhir Hari 10, versi menang/kalah dari bintang.
    [MenuItem("Juragan Martabak/Komik ZZZ/Bangun Tamat Saja")]
    public static void BangunTamat()
    {
        ImporSemuaSprite();
        BangunPenutup(true);
        BangunPenutup(false);
        AssetDatabase.SaveAssets();
    }

    static void BangunPenutup(bool menang)
    {
        var tagMC = Hex("#C9A0FF");
        var d = menang
            ? MuatAtauBuat("Komik_Tamat", DataKomik.IdPenutup("Tamat"), "TAMAT", "Dua Juara", 0)
            : MuatAtauBuat("Komik_TamatRendah", DataKomik.IdPenutup("TamatRendah"), "TAMAT", "Tahun Depan Lagi", 0);
        d.adalahBabInti = true;
        d.halaman = new List<HalamanKomikData>
        {
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.TopWide3,
                panel = new List<PanelKomikData>
                {
                    Panel("tamat_p1", 0.5f, 0.55f),
                    Panel(menang ? "tamat_p2a" : "tamat_p2b", 0.5f, 0.55f, EfekPanelKomik.ZoomPunch),
                    Panel("tamat_p3", 0.5f, 0.60f)
                }
            },
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.BottomWide3,
                panel = new List<PanelKomikData>
                {
                    Panel("tamat_p4", 0.5f, 0.55f),
                    Panel("tamat_p5", 0.5f, 0.60f),
                    Panel("tamat_p6", 0.5f, 0.55f)
                }
            }
        };
        var kiriAtas = new Vector2(0.05f, 0.92f); var pivotKiri = new Vector2(0f, 1f);
        var kananAtas = new Vector2(0.95f, 0.92f); var pivotKanan = new Vector2(1f, 1f);
        d.langkah = new List<LangkahKomikData>
        {
            Narasi(0, 0, "Malam Festival Kuliner Kampung. Saatnya pengumuman.", kiriAtas, pivotKiri),
            DialogTetap(0, 0, "Pak RT", tagMC, TextGelap, "Hasil Lomba Martabak Terenak tahun ini...", ArahEkorBalon.BottomRight, kananAtas, pivotKanan, 420f),
            menang
                ? Dialog(0, 1, "Pak RT", tagMC, TextGelap, "Juara rasa: Martabak Kumis! Juara favorit warga: Kios Abah!", ArahEkorBalon.BottomLeft, kiriAtas, pivotKiri, impact: true, lebar: 440f)
                : Dialog(0, 1, "Pak RT", tagMC, TextGelap, "Juara: Martabak Kumis, keenam kalinya!", ArahEkorBalon.BottomLeft, kiriAtas, pivotKiri, impact: true, lebar: 420f),
            Dialog(0, 2, "Pak Kumis", TagKumis, Color.white, "...Lama nggak ketemu, Bang.", ArahEkorBalon.BottomLeft, kananAtas, pivotKanan, lebar: 360f),
            DialogTetap(0, 2, "Abah", TagAbah, TextGelap, "Adonanmu masih keras kepala kayak orangnya.", ArahEkorBalon.BottomRight, kiriAtas, pivotKiri, 380f),

            menang
                ? Dialog(1, 0, "Pak Kumis", TagKumis, Color.white, "Besok aku mampir. Penasaran sama martabak telur bebek anakmu.", ArahEkorBalon.BottomRight, kiriAtas, pivotKiri, lebar: 440f)
                : Dialog(1, 0, "Pak Kumis", TagKumis, Color.white, "Tahun depan, anakmu pasti jadi lawan berat.", ArahEkorBalon.BottomRight, kiriAtas, pivotKiri, lebar: 420f),
            menang
                ? Dialog(1, 1, "Dinda", TagDinda, TextGelap, "Live! Dua juara sekaligus!", ArahEkorBalon.BottomLeft, kiriAtas, pivotKiri, lebar: 380f)
                : Dialog(1, 1, "Dinda", TagDinda, TextGelap, "Tahun depan kami dukung lagi, Kios Abah!", ArahEkorBalon.BottomLeft, kiriAtas, pivotKiri, lebar: 400f),
            Dialog(1, 2, "Abah", TagAbah, TextGelap, "Kios ini sudah hidup lagi, Nak. Abah bangga sama kamu.", ArahEkorBalon.BottomLeft, kiriAtas, pivotKiri, lebar: 460f),
            PemainTetap(1, 2, "Juragan Martabak buka terus!", ArahEkorBalon.BottomRight, kananAtas, pivotKanan, 380f),
            new LangkahKomikData
            {
                halaman = 1, bukaPanel = -1, panelAktif = 2, adaBalon = true,
                balon = new BalonKomikData { tipe = TipeBalonKomik.Narasi, teks = "Terima kasih sudah bermain.", anchor = new Vector2(0.5f, 0.06f), pivot = new Vector2(0.5f, 0f), lebarMaks = 420f }
            }
        };
        Simpan(d);
    }

    static void BangunH00()
    {
        var d = MuatAtauBuat("Komik_H00", DataKomik.IdProlog, "PROLOG", "Lampu yang Padam", 0);
        d.halaman = new List<HalamanKomikData>
        {
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.Grid4,
                panel = new List<PanelKomikData>
                {
                    Panel("h00_p1", 0.5f, 0.55f),
                    Panel("h00_p2", 0.5f, 0.80f),
                    Panel("h00_p3", 0.5f, 0.45f, EfekPanelKomik.ZoomPunch),
                    Panel("h00_p4", 0.4f, 0.55f)
                }
            }
        };
        d.langkah = new List<LangkahKomikData>
        {
            Narasi(0, 0, "Malam itu, kios Abah kembali sunyi.", new Vector2(0.05f, 0.90f), new Vector2(0f, 1f)),
            Dialog(0, 1, "Abah", TagAbah, TextGelap, "Wajan ini sudah menemani Abah bertahun-tahun...", ArahEkorBalon.BottomLeft, new Vector2(0.95f, 0.90f), new Vector2(1f, 1f), lebar: 420f),
            Dialog(0, 2, "Abah", TagAbah, TextGelap, "Tapi sekarang, dengkul Abah tak kuat berdiri lama lagi.", ArahEkorBalon.BottomLeft, new Vector2(0.95f, 0.90f), new Vector2(1f, 1f), impact: true, lebar: 420f),
            Dialog(0, 3, "Abah", TagAbah, TextGelap, "Nak... besok kamu yang buka, ya? Abah ingin lihat lampunya menyala lagi.", ArahEkorBalon.BottomLeft, new Vector2(0.95f, 0.90f), new Vector2(1f, 1f), lebar: 440f)
        };
        Simpan(d);
    }

    static void BangunH01()
    {
        var d = MuatAtauBuat("Komik_H01", "komik_h01", "HARI 01", "Kios Abah Buka Lagi", 1);
        d.gantikanOpeningHari1 = true;
        d.adalahBabInti = false;

        d.halaman = new List<HalamanKomikData>
        {
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.TopWide3,
                panel = new List<PanelKomikData>
                {
                    Panel("h01_p1", 0.5f, 0.48f),
                    Panel("h01_p2", 0.5f, 0.66f),
                    Panel("h01_p3", 0.5f, 0.64f, EfekPanelKomik.ZoomPunch)
                }
            },
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.Flashback3,
                panel = new List<PanelKomikData>
                {
                    Panel("h01_p4", 0.5f, 0.66f),
                    Panel("h01_p5", 0.5f, 0.68f, EfekPanelKomik.Shake),
                    Panel("h01_p6", 0.5f, 0.68f)
                }
            }
        };

        d.langkah = new List<LangkahKomikData>
        {
            Narasi(0, 0, "Sudah lama kios martabak Abah tutup.", new Vector2(0.04f, 0.90f), new Vector2(0f, 1f)),
            Dialog(0, 1, "Abah", TagAbah, TextGelap, "Kuncinya Abah titip, ya, Nak.", ArahEkorBalon.BottomLeft, new Vector2(0.92f, 0.86f), new Vector2(1f, 1f)),
            Dialog(0, 2, "Pak Kumis", TagKumis, Color.white, "Hoo... kios itu buka lagi?", ArahEkorBalon.Right, new Vector2(0.08f, 0.86f), new Vector2(0f, 1f), impact: true),

            Dialog(1, 0, "Pak Kumis", TagKumis, Color.white, "Walah! Mataku nggak salah lihat, nih? Kios tua ini akhirnya buka lagi?", ArahEkorBalon.Right, new Vector2(0.05f, 0.88f), new Vector2(0f, 1f), lebar: 540f),
            DialogTetap(1, 0, "Pak Kumis", TagKumis, Color.white, "Tiga puluh tahun jualan, lidah orang sekampung ini udah hafal sama Martabak Kumis!", ArahEkorBalon.Right, new Vector2(0.10f, 0.14f), new Vector2(0f, 0f), lebar: 560f),
            Dialog(1, 1, "Pak Kumis", TagKumis, Color.white, "Eh—iya, iya, sebentar! Cokelat kejunya lagi dibikin! Dah ya, Nak, semoga betah!", ArahEkorBalon.Left, new Vector2(0.94f, 0.86f), new Vector2(1f, 1f), impact: true, lebar: 460f),
            Dialog(1, 2, "Abah", TagAbah, TextGelap, "Nggak usah panik! Itu tandanya kios kita udah mulai kelihatan lagi sama orang seberang! Yuk latihan bareng!", ArahEkorBalon.Right, new Vector2(0.06f, 0.88f), new Vector2(0f, 1f), lebar: 470f),
            PemainTetap(1, 2, "Siap, Bah! Ayo kita hidupkan lagi kios ini!", ArahEkorBalon.BottomLeft, new Vector2(0.10f, 0.10f), new Vector2(0f, 0f), lebar: 430f)
        };
        Simpan(d);
    }

    static void BangunH02()
    {
        var d = MuatAtauBuat("Komik_H02", "komik_h02", "HARI 02", "Ojek Langganan", 2);
        d.halaman = new List<HalamanKomikData>
        {
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.TopWide3,
                panel = new List<PanelKomikData>
                {
                    Panel("h02_p1", 0.5f, 0.42f),
                    Panel("h02_p2", 0.5f, 0.65f),
                    Panel("h02_p3", 0.5f, 0.65f)
                }
            }
        };
        d.langkah = new List<LangkahKomikData>
        {
            Narasi(0, 0, "Siang di depan kios. Motor ojek mengerem tepat di pinggir jalan...", new Vector2(0.04f, 0.90f), new Vector2(0f, 1f), impact: true),
            Dialog(0, 1, "Bang Udin", TagUdin, TextGelap, "Hmm! Wangi telur dadar dari mana ini?", ArahEkorBalon.Left, new Vector2(0.92f, 0.84f), new Vector2(1f, 1f)),
            Narasi(0, 2, "Hari ini: martabak telur pertama.", new Vector2(0.08f, 0.88f), new Vector2(0f, 1f))
        };
        Simpan(d);
    }

    static void BangunH03()
    {
        var d = MuatAtauBuat("Komik_H03", "komik_h03", "HARI 03", "Tiga Langganan", 3);
        d.halaman = new List<HalamanKomikData>
        {
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.TopWide3,
                panel = new List<PanelKomikData>
                {
                    Panel("h03_p1", 0.5f, 0.62f),
                    Panel("h03_p2", 0.5f, 0.65f, EfekPanelKomik.Shake),
                    Panel("h03_p3", 0.5f, 0.58f)
                }
            }
        };
        d.langkah = new List<LangkahKomikData>
        {
            Dialog(0, 0, "Pelanggan", TagOma, TextGelap, "Kios seberang enak, lho, Pak!", ArahEkorBalon.BottomLeft, new Vector2(0.08f, 0.90f), new Vector2(0f, 1f)),
            Dialog(0, 1, "Pak Kumis", TagKumis, Color.white, "Tiga?! Tiga langgananku?!", ArahEkorBalon.BottomRight, new Vector2(0.06f, 0.86f), new Vector2(0f, 1f), impact: true),
            Dialog(0, 2, "Pak Kumis", TagKumis, Color.white, "Cuma lewat. Cuma... lewat.", ArahEkorBalon.BottomLeft, new Vector2(0.92f, 0.86f), new Vector2(1f, 1f))
        };
        Simpan(d);
    }

    static void BangunH04()
    {
        var d = MuatAtauBuat("Komik_H04", "komik_h04", "HARI 04", "Gosip Pasar", 4);
        d.halaman = new List<HalamanKomikData>
        {
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.TopWide3,
                panel = new List<PanelKomikData>
                {
                    Panel("h04_p1", 0.5f, 0.58f),
                    Panel("h04_p2", 0.5f, 0.64f),
                    Panel("h04_p3", 0.5f, 0.68f)
                }
            }
        };
        d.langkah = new List<LangkahKomikData>
        {
            Narasi(0, 0, "Pagi ramai di pasar. Mbak Sari mengaduk panci selai stroberi buatannya.", new Vector2(0.04f, 0.90f), new Vector2(0f, 1f)),
            Dialog(0, 1, "Ibu Pasar", TagOma, TextGelap, "Martabak kios Abah sekarang enak banget!", ArahEkorBalon.BottomLeft, new Vector2(0.06f, 0.88f), new Vector2(0f, 1f)),
            Dialog(0, 2, "Mbak Sari", TagSari, TextGelap, "Harus dicobain, nih!", ArahEkorBalon.Left, new Vector2(0.92f, 0.86f), new Vector2(1f, 1f))
        };
        Simpan(d);
    }

    static void BangunH05()
    {
        var d = MuatAtauBuat("Komik_H05", "komik_h05", "HARI 05", "Notifikasi", 5);
        d.halaman = new List<HalamanKomikData>
        {
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.BottomWide3,
                panel = new List<PanelKomikData>
                {
                    Panel("h05_p1", 0.5f, 0.58f),
                    Panel("h05_p2", 0.5f, 0.62f, EfekPanelKomik.ZoomPunch),
                    Panel("h05_p3", 0.5f, 0.48f)
                }
            }
        };
        d.langkah = new List<LangkahKomikData>
        {
            Dialog(0, 0, "Dinda", TagDinda, TextGelap, "Upload!", ArahEkorBalon.BottomRight, new Vector2(0.08f, 0.88f), new Vector2(0f, 1f)),
            Narasi(0, 1, "Keesokan paginya... 10rb ditonton dan notifikasi tak berhenti masuk!", new Vector2(0.08f, 0.88f), new Vector2(0f, 1f), impact: true),
            Dialog(0, 2, "Dinda", TagDinda, TextGelap, "Juragaaan!", ArahEkorBalon.BottomRight, new Vector2(0.82f, 0.88f), new Vector2(1f, 1f))
        };
        Simpan(d);
    }

    static void BangunH06()
    {
        var d = MuatAtauBuat("Komik_H06", "komik_h06", "HARI 06", "Martabak Dua Sekawan", 6);
        d.adalahBabInti = true;
        d.halaman = new List<HalamanKomikData>
        {
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.TopWide3,
                panel = new List<PanelKomikData>
                {
                    Panel("h06_p1", 0.5f, 0.60f),
                    Panel("h06_p2", 0.5f, 0.50f),
                    Panel("h06_p3", 0.5f, 0.70f)
                }
            },
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.Flashback3,
                panel = new List<PanelKomikData>
                {
                    Panel("h06_p4", 0.5f, 0.56f, EfekPanelKomik.None, false, "KILAS BALIK · MARTABAK DUA SEKAWAN"),
                    Panel("h06_p5", 0.5f, 0.62f, EfekPanelKomik.Shake),
                    Panel("h06_p6", 0.5f, 0.62f, EfekPanelKomik.None, true)
                }
            }
        };
        d.langkah = new List<LangkahKomikData>
        {
            Dialog(0, 0, "Oma Lastri", TagOma, TextGelap, "Nak, Oma mau cerita sedikit. Dulu, kios ini namanya Martabak Dua Sekawan.", ArahEkorBalon.BottomLeft, new Vector2(0.05f, 0.90f), new Vector2(0f, 1f), lebar: 540f),
            Pemain(0, 1, "Dua Sekawan? Berarti Abah dulu nggak jualan sendirian?", ArahEkorBalon.BottomRight, new Vector2(0.06f, 0.10f), new Vector2(0f, 0f)),
            Dialog(0, 2, "Oma Lastri", TagOma, TextGelap, "Betul. Abahmu dan Pak Kumis dulu satu gerobak.", ArahEkorBalon.Left, new Vector2(0.94f, 0.86f), new Vector2(1f, 1f)),

            Narasi(1, 0, "Abah pegang adonan, Pak Kumis pegang wajan.", new Vector2(0.96f, 0.90f), new Vector2(1f, 1f)),
            Dialog(1, 1, "Pak Kumis Muda", TagKumis, Color.white, "Resepnya harus diubah!", ArahEkorBalon.BottomRight, new Vector2(0.94f, 0.88f), new Vector2(1f, 1f), impact: true),
            DialogTetap(1, 1, "Abah Muda", TagAbah, TextGelap, "Jangan sembarangan!", ArahEkorBalon.BottomLeft, new Vector2(0.06f, 0.88f), new Vector2(0f, 1f)),
            Narasi(1, 2, "Sejak itu mereka jarang bertegur sapa.", new Vector2(0.94f, 0.88f), new Vector2(1f, 1f)),

            new LangkahKomikData
            {
                halaman = 1, bukaPanel = -1, panelAktif = 2, pulihkanWarnaPanel = 2, bersihkanBalonPanel = true, adaBalon = true,
                balon = new BalonKomikData
                {
                    tipe = TipeBalonKomik.Pemain, pembicara = "Kamu", warnaTag = TagKamu, warnaTeksTag = TextGelap,
                    teks = "Pantas Pak Kumis bilang wajan di sini persis zaman Abah...",
                    ekor = ArahEkorBalon.BottomRight, anchor = new Vector2(0.94f, 0.88f), pivot = new Vector2(1f, 1f), lebarMaks = 460f
                }
            },
            new LangkahKomikData
            {
                halaman = 1, bukaPanel = -1, panelAktif = 2, pulihkanWarnaPanel = 2, adaBalon = true,
                balon = new BalonKomikData
                {
                    tipe = TipeBalonKomik.Dialog, pembicara = "Oma Lastri", warnaTag = TagOma, warnaTeksTag = TextGelap,
                    teks = "Oma senang kios ini hidup lagi. Siapa tahu lewat martabakmu mereka bisa akur. Nah, Oma pesan, ya.",
                    ekor = ArahEkorBalon.BottomLeft, anchor = new Vector2(0.94f, 0.10f), pivot = new Vector2(1f, 0f), lebarMaks = 500f
                }
            }
        };
        Simpan(d);
    }

    static void BangunH07()
    {
        var d = MuatAtauBuat("Komik_H07", "komik_h07", "HARI 07", "Pagi di Kandang", 7);
        d.halaman = new List<HalamanKomikData>
        {
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.TopWide3,
                panel = new List<PanelKomikData>
                {
                    Panel("h07_p1", 0.5f, 0.54f),
                    Panel("h07_p2", 0.5f, 0.58f),
                    Panel("h07_p3", 0.5f, 0.62f)
                }
            }
        };
        d.langkah = new List<LangkahKomikData>
        {
            Narasi(0, 0, "Pagi berkabut di kandang bebek desa sebelah...", new Vector2(0.04f, 0.90f), new Vector2(0f, 1f), impact: true),
            Narasi(0, 1, "Keranjang telur bebek segar dan daging sapi dinaikkan ke motor Bang Udin.", new Vector2(0.06f, 0.88f), new Vector2(0f, 1f)),
            Dialog(0, 2, "Bayu", TagBayu, TextGelap, "Juragan pasti senang!", ArahEkorBalon.BottomLeft, new Vector2(0.08f, 0.86f), new Vector2(0f, 1f))
        };
        Simpan(d);
    }

    static void BangunH08()
    {
        var d = MuatAtauBuat("Komik_H08", "komik_h08", "HARI 08", "Poster Festival", 8);
        d.halaman = new List<HalamanKomikData>
        {
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.TopWide3,
                panel = new List<PanelKomikData>
                {
                    Panel("h08_p1", 0.5f, 0.62f),
                    Panel("h08_p2", 0.5f, 0.50f),
                    Panel("h08_p3", 0.5f, 0.66f)
                }
            }
        };
        d.langkah = new List<LangkahKomikData>
        {
            Narasi(0, 0, "Balai karang taruna mulai sibuk mempersiapkan Festival Kuliner Kampung.", new Vector2(0.96f, 0.90f), new Vector2(1f, 1f)),
            Narasi(0, 1, "Lomba Martabak Terenak — Juara bertahan 5x: Martabak Kumis.", new Vector2(0.06f, 0.10f), new Vector2(0f, 0f)),
            Dialog(0, 2, "Laras", TagLaras, TextGelap, "Kios ini harus ikut.", ArahEkorBalon.Left, new Vector2(0.94f, 0.86f), new Vector2(1f, 1f))
        };
        Simpan(d);
    }

    static void BangunH09()
    {
        var d = MuatAtauBuat("Komik_H09", "komik_h09", "HARI 09", "Pengakuan Pak Kumis", 9);
        d.adalahBabInti = true;
        // Catatan: h09_p2..h09_p6 akan otomatis terisi begitu file jpg-nya ditambahkan ke Assets/Art/Komik/ dan Builder dijalankan ulang.
        d.halaman = new List<HalamanKomikData>
        {
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.TopWide3,
                panel = new List<PanelKomikData>
                {
                    Panel("h09_p1", 0.5f, 0.55f),
                    Panel("h09_p2", 0.5f, 0.50f, fallback: "h09_p1"),
                    Panel("h09_p3", 0.5f, 0.50f, EfekPanelKomik.ZoomPunch, fallback: "h09_p1")
                }
            },
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.Flashback3,
                panel = new List<PanelKomikData>
                {
                    Panel("h09_p4", 0.5f, 0.50f, EfekPanelKomik.None, true, "KILAS BALIK · 30 TAHUN LALU", fallback: "h06_p4"),
                    Panel("h09_p5", 0.5f, 0.50f, fallback: "h09_p1"),
                    Panel("h09_p6", 0.5f, 0.50f, fallback: "h09_p1")
                }
            }
        };
        d.langkah = new List<LangkahKomikData>
        {
            Narasi(0, 0, "Senja sepi, kios hampir tutup. Pak Kumis berdiri lama menatap dari seberang...", new Vector2(0.04f, 0.90f), new Vector2(0f, 1f)),
            Dialog(0, 1, "Pak Kumis", TagKumis, Color.white, "Nak... kudengar kamu ikut festival besok.", ArahEkorBalon.Left, new Vector2(0.92f, 0.86f), new Vector2(1f, 1f)),
            PemainTetap(0, 1, "Iya, Pak. Semoga bisa jadi lawan yang seimbang.", ArahEkorBalon.BottomRight, new Vector2(0.92f, 0.10f), new Vector2(1f, 0f)),
            Dialog(0, 2, "Pak Kumis", TagKumis, Color.white, "Hmph. Asal kamu tahu, yang dulu mengajariku bikin adonan itu... Abahmu.", ArahEkorBalon.Right, new Vector2(0.08f, 0.84f), new Vector2(0f, 1f), impact: true),

            Dialog(1, 0, "Pak Kumis", TagKumis, Color.white, "Aku yang keras kepala, ingin resep sendiri. Tiga puluh tahun jualan, tiap hari aku masih kepikiran kios ini.", ArahEkorBalon.Left, new Vector2(0.95f, 0.86f), new Vector2(1f, 1f), lebar: 560f),
            Dialog(1, 1, "Pak Kumis", TagKumis, Color.white, "Besok tunjukkan semua yang Abahmu ajarkan. Aku juga nggak akan setengah-setengah.", ArahEkorBalon.Left, new Vector2(0.94f, 0.88f), new Vector2(1f, 1f)),
            PemainTetap(1, 1, "Siap, Pak. Sampai ketemu di festival!", ArahEkorBalon.BottomRight, new Vector2(0.92f, 0.10f), new Vector2(1f, 0f)),
            Dialog(1, 2, "Pak Kumis", TagKumis, Color.white, "Satu lagi... aku pesan satu. Kali ini bukan buat penelitian. Aku memang kangen rasanya.", ArahEkorBalon.Right, new Vector2(0.08f, 0.84f), new Vector2(0f, 1f))
        };
        Simpan(d);
    }

    static void BangunH10()
    {
        var d = MuatAtauBuat("Komik_H10", "komik_h10", "HARI 10", "Pagi Festival", 10);
        d.halaman = new List<HalamanKomikData>
        {
            new HalamanKomikData
            {
                layout = LayoutHalamanKomik.Grid4,
                panel = new List<PanelKomikData>
                {
                    Panel("h10_p1", 0.5f, 0.58f),
                    Panel("h10_p2", 0.5f, 0.60f),
                    Panel("h10_p3", 0.5f, 0.65f),
                    Panel("h10_p4", 0.5f, 0.75f, EfekPanelKomik.ZoomPunch)
                }
            }
        };
        d.langkah = new List<LangkahKomikData>
        {
            Narasi(0, 0, "Pagi Festival Kuliner Kampung! Umbul-umbul berkibar dan warga mulai berdatangan.", new Vector2(0.05f, 0.90f), new Vector2(0f, 1f)),
            Narasi(0, 1, "Bendera hias terpasang — Kios Abah siap menyambut hari besar.", new Vector2(0.95f, 0.90f), new Vector2(1f, 1f)),
            Narasi(0, 2, "Di seberang jalan, Pak Kumis mengikat celemeknya dengan serius.", new Vector2(0.94f, 0.88f), new Vector2(1f, 1f), impact: true),
            Dialog(0, 3, "Abah", TagAbah, TextGelap, "Nak!", ArahEkorBalon.Left, new Vector2(0.92f, 0.84f), new Vector2(1f, 1f))
        };
        Simpan(d);
    }

    // =========================================================================
    // HELPERS BUILDER
    // =========================================================================
    static DataKomik MuatAtauBuat(string namaAset, string id, string tag, string judul, int hari)
    {
        string path = $"{FolderData}/{namaAset}.asset";
        var d = AssetDatabase.LoadAssetAtPath<DataKomik>(path);
        if (d == null)
        {
            d = ScriptableObject.CreateInstance<DataKomik>();
            AssetDatabase.CreateAsset(d, path);
        }
        d.id = id;
        d.tagHari = tag;
        d.judul = judul;
        d.hari = hari;
        return d;
    }

    static void Simpan(DataKomik d)
    {
        TerapkanEfekTulisan(d);
        EditorUtility.SetDirty(d);
    }

    // ===== Tulisan efek suara (onomatope) per gambar panel =====
    // Posisi 0..1 di atas GAMBAR panel (kiri bawah = 0,0), jadi tetap di dekat bendanya walau panel terpotong. Bunyi asli bisa dipasang nanti lewat EfekTulisanKomik.clip (lihat Komik/DAFTAR_SUARA.md).
    static readonly Color EfKuning = new Color(1f, 0.86f, 0.2f), EfMerah = new Color(1f, 0.42f, 0.28f),
                          EfPutih = new Color(1f, 0.97f, 0.88f), EfBiru = new Color(0.55f, 0.9f, 1f), EfHijau = new Color(0.6f, 0.95f, 0.45f);

    static EfekTulisanKomik Ef(string teks, float x, float y, float miring, BunyiKomik bunyi, Color warna, float ukuran = 96f, float jeda = 0f) =>
        new EfekTulisanKomik { teks = teks, posisi = new Vector2(x, y), miring = miring, bunyi = bunyi, warna = warna, ukuran = ukuran, jeda = jeda };

    static Dictionary<string, EfekTulisanKomik[]> DaftarEfekTulisan() => new Dictionary<string, EfekTulisanKomik[]>
    {
        ["h01_p2"]    = new[] { Ef("KRINCING!", 0.66f, 0.62f, -8f, BunyiKomik.Krincing, EfKuning, 84f) },
        ["h02_p1"]    = new[] { Ef("TIN!\nTIN!", 0.60f, 0.42f, 8f, BunyiKomik.Klakson, EfKuning, 92f) },
        ["h02_p2"]    = new[] { Ef("CESSS...", 0.70f, 0.60f, -6f, BunyiKomik.Desis, EfPutih, 88f) },
        ["h03_p2"]    = new[] { Ef("DEG!", 0.20f, 0.76f, -12f, BunyiKomik.Deg, EfMerah, 130f) },
        ["h05_p2"]    = new[] { Ef("TING!", 0.82f, 0.66f, 10f, BunyiKomik.Ting, EfBiru, 90f),
                                Ef("TING!", 0.70f, 0.80f, -6f, BunyiKomik.None, EfBiru, 72f, 0.2f) },
        ["h05_p3"]    = new[] { Ef("TAP TAP\nTAP!", 0.70f, 0.48f, -5f, BunyiKomik.Lari, EfKuning, 76f) },
        ["h06_p5"]    = new[] { Ef("KLONTANG!", 0.32f, 0.30f, -10f, BunyiKomik.Klontang, EfKuning, 100f) },
        ["h07_p1"]    = new[] { Ef("KWEK!\nKWEK!", 0.42f, 0.70f, -8f, BunyiKomik.Kwek, EfPutih, 88f) },
        ["h07_p3"]    = new[] { Ef("BRMMM!", 0.26f, 0.42f, 6f, BunyiKomik.Motor, EfKuning, 104f) },
        ["h08_p1"]    = new[] { Ef("TOK!\nTOK!", 0.26f, 0.74f, -8f, BunyiKomik.Tok, EfKuning, 84f) },
        ["h09_p1"]    = new[] { Ef("krik...\nkrik...", 0.30f, 0.26f, -4f, BunyiKomik.Jangkrik, EfHijau, 64f) },
        ["tamat_p1"]  = new[] { Ef("PROK PROK\nPROK!", 0.50f, 0.36f, -4f, BunyiKomik.Tepuk, EfKuning, 84f) },
        ["tamat_p2a"] = new[] { Ef("TARAAA!", 0.50f, 0.42f, -5f, BunyiKomik.Taraa, EfKuning, 120f) },
        ["tamat_p2b"] = new[] { Ef("TARAAA!", 0.34f, 0.16f, -5f, BunyiKomik.Taraa, EfKuning, 120f) },
    };

    static void TerapkanEfekTulisan(DataKomik d)
    {
        var daftar = DaftarEfekTulisan();
        var sudah = new HashSet<string>();   // gambar yang dipakai ulang di beberapa panel: efek hanya di panel pertama
        foreach (var hal in d.halaman)
            foreach (var p in hal.panel)
                if (p != null)
                    p.efekTulisan = p.gambar != null && sudah.Add(p.gambar.name) && daftar.TryGetValue(p.gambar.name, out var ef)
                        ? new List<EfekTulisanKomik>(ef) : new List<EfekTulisanKomik>();
    }

    [MenuItem("Juragan Martabak/Komik ZZZ/Pasang Tulisan Efek Suara")]
    static void PasangEfekTulisanSemua()
    {
        foreach (var d in DataKomik.Semua) { TerapkanEfekTulisan(d); EditorUtility.SetDirty(d); }
        AssetDatabase.SaveAssets();
        Debug.Log("[Komik] Tulisan efek suara dipasang di semua komik.");
    }

    static PanelKomikData Panel(string namaFile, float fx, float fy, EfekPanelKomik efek = EfekPanelKomik.None,
        bool sepia = false, string stamp = "", string fallback = null)
    {
        var sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{FolderArt}/{namaFile}.jpg");
        if (sp == null && !string.IsNullOrEmpty(fallback))
            sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{FolderArt}/{fallback}.jpg");
        return new PanelKomikData
        {
            gambar = sp,
            fokus = new Vector2(fx, fy),
            efek = efek,
            mulaiSepia = sepia,
            capKilasBalik = stamp
        };
    }

    static LangkahKomikData Narasi(int hal, int panel, string teks, Vector2 anchor, Vector2 pivot, bool impact = false, float lebar = 500f) =>
        new LangkahKomikData
        {
            halaman = hal, bukaPanel = panel, panelAktif = panel, sfxImpact = impact, adaBalon = true,
            balon = new BalonKomikData
            {
                tipe = TipeBalonKomik.Narasi, teks = teks, anchor = anchor, pivot = pivot, lebarMaks = lebar
            }
        };

    static LangkahKomikData Dialog(int hal, int panel, string nama, Color tag, Color teksTag, string teks,
        ArahEkorBalon ekor, Vector2 anchor, Vector2 pivot, bool impact = false, float lebar = 460f) =>
        new LangkahKomikData
        {
            halaman = hal, bukaPanel = panel, panelAktif = panel, sfxImpact = impact, adaBalon = true,
            balon = new BalonKomikData
            {
                tipe = TipeBalonKomik.Dialog, pembicara = nama, warnaTag = tag, warnaTeksTag = teksTag,
                teks = teks, ekor = ekor, anchor = anchor, pivot = pivot, lebarMaks = lebar
            }
        };

    static LangkahKomikData DialogTetap(int hal, int panel, string nama, Color tag, Color teksTag, string teks,
        ArahEkorBalon ekor, Vector2 anchor, Vector2 pivot, float lebar = 460f) =>
        new LangkahKomikData
        {
            halaman = hal, bukaPanel = -1, panelAktif = panel, adaBalon = true,
            balon = new BalonKomikData
            {
                tipe = TipeBalonKomik.Dialog, pembicara = nama, warnaTag = tag, warnaTeksTag = teksTag,
                teks = teks, ekor = ekor, anchor = anchor, pivot = pivot, lebarMaks = lebar
            }
        };

    static LangkahKomikData Pemain(int hal, int panel, string teks, ArahEkorBalon ekor, Vector2 anchor, Vector2 pivot, float lebar = 460f) =>
        new LangkahKomikData
        {
            halaman = hal, bukaPanel = panel, panelAktif = panel, adaBalon = true,
            balon = new BalonKomikData
            {
                tipe = TipeBalonKomik.Pemain, pembicara = "Kamu", warnaTag = TagKamu, warnaTeksTag = TextGelap,
                teks = teks, ekor = ekor, anchor = anchor, pivot = pivot, lebarMaks = lebar
            }
        };

    static LangkahKomikData PemainTetap(int hal, int panel, string teks, ArahEkorBalon ekor, Vector2 anchor, Vector2 pivot, float lebar = 460f) =>
        new LangkahKomikData
        {
            halaman = hal, bukaPanel = -1, panelAktif = panel, adaBalon = true,
            balon = new BalonKomikData
            {
                tipe = TipeBalonKomik.Pemain, pembicara = "Kamu", warnaTag = TagKamu, warnaTeksTag = TextGelap,
                teks = teks, ekor = ekor, anchor = anchor, pivot = pivot, lebarMaks = lebar
            }
        };

    static void PastikanMaterialSepia()
    {
        string matPath = $"{FolderData}/KomikSepiaBase.mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(matPath) != null) return;
        var sh = Shader.Find("UI/KomikPanelSepia");
        if (sh == null) return;
        var mat = new Material(sh);
        AssetDatabase.CreateAsset(mat, matPath);
    }

    static void PastikanFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string name = Path.GetFileName(path);
        PastikanFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }

    static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out var c);
        return c;
    }
}
#endif
