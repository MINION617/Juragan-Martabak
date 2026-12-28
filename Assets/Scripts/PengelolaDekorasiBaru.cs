using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Menyambungkan otomatis 13 item dekorasi & skin baru (dari Assets/Resources/ItemToko/) ke:
/// - Scene gameplay (GamePlay / MejaDepan, DapurTelur, DapurManis) lewat DekorasiMeja.
/// - Scene AturDekorasi (pratinjau 3 tab + kartu Dekorasi Milikku + seret untuk dekorasi biasa, terkunci 1:1 untuk skin).
/// Tanpa perlu mengedit YAML keempat scene secara manual.
/// </summary>
public static class PengelolaDekorasiBaru
{
    public struct SpekDekorProp
    {
        public string id;
        public LokasiStasiun lokasi;
        public Vector2 posisiBawaan;
        public Vector2 ukuran;
        public bool diBelakangPelanggan;
    }

    // 6 dekorasi tempel/geser baru (koordinat kanvas 1920x1080, pusat 0,0)
    public static readonly SpekDekorProp[] DaftarPropBaru =
    {
        new SpekDekorProp { id = "DekorSpandukWarung",  lokasi = LokasiStasiun.MejaDepan,  posisiBawaan = new Vector2(0f, 332f),     ukuran = new Vector2(760f, 376f), diBelakangPelanggan = true  },
        new SpekDekorProp { id = "DekorSampahTisuMeja", lokasi = LokasiStasiun.MejaDepan,  posisiBawaan = new Vector2(-430f, -228f), ukuran = new Vector2(195f, 145f), diBelakangPelanggan = false },
        new SpekDekorProp { id = "DekorKipasMeja",      lokasi = LokasiStasiun.MejaDepan,  posisiBawaan = new Vector2(720f, -198f),  ukuran = new Vector2(185f, 250f), diBelakangPelanggan = false },
        new SpekDekorProp { id = "DekorKalenderSerbet", lokasi = LokasiStasiun.DapurTelur, posisiBawaan = new Vector2(220f, 405f),   ukuran = new Vector2(195f, 166f), diBelakangPelanggan = false },
        new SpekDekorProp { id = "DekorAcarCabai",      lokasi = LokasiStasiun.DapurTelur, posisiBawaan = new Vector2(-45f, 235f),   ukuran = new Vector2(175f, 165f), diBelakangPelanggan = false },
        new SpekDekorProp { id = "DekorKalengSusuMentega", lokasi = LokasiStasiun.DapurManis, posisiBawaan = new Vector2(-45f, 248f), ukuran = new Vector2(175f, 184f), diBelakangPelanggan = false },
    };

    // 7 item skin permukaan/alat baru (mengganti sprite objek target, tidak digeser)
    public static readonly string[] DaftarIdSkinBaru =
    {
        "SkinDindingSage",
        "SkinDindingKrem",
        "SkinMejaModern",
        "SkinLatarAsinBata",
        "SkinKomporEmas",
        "SkinLatarManisPastel",
        "SkinTongKucing"
    };

    public class PengikatSkinTarget
    {
        public string slot;
        public Image target;
        public Sprite spriteAsli;
        public bool adalahOverlayPratinjau;
        public GameObject sembunyikanSaatSkin;
        public LokasiStasiun lokasi;             // dapur pemilik target (skin kompor/tong dipilih per dapur)
        public bool aspekAsli;                   // preserveAspect bawaan Image target   // mis. kompor bawaan di pratinjau, disembunyikan saat skin dipasang
    }

    public static DataItemToko CariItem(string id)
    {
        foreach (var it in DataItemToko.Semua)
            if (it != null && it.id == id) return it;
        return null;
    }

    /// <summary>Membuat objek UI untuk dekorasi prop baru di salah satu stasiun gameplay dan mengembalikan pasangan tambahan.</summary>
    public static void BangunPropUntukStasiun(
        LokasiStasiun lokasi,
        RectTransform wadahInduk,
        out List<DataItemToko> itemTambahan,
        out List<GameObject> objekTambahan)
    {
        itemTambahan = new List<DataItemToko>();
        objekTambahan = new List<GameObject>();
        if (wadahInduk == null) return;

        Transform batasPelanggan = wadahInduk.Find("Pelanggan");
        Transform batasMeja = wadahInduk.Find("MejaDepan");

        foreach (var spek in DaftarPropBaru)
        {
            if (spek.lokasi != lokasi) continue;
            var data = CariItem(spek.id);
            if (data == null || data.sprite == null) continue;

            var go = BuatGambarDekor("Dekor_" + spek.id, wadahInduk, data.sprite, spek.posisiBawaan, spek.ukuran, false);
            if (lokasi == LokasiStasiun.MejaDepan)
            {
                if (spek.diBelakangPelanggan && batasPelanggan != null)
                    go.transform.SetSiblingIndex(batasPelanggan.GetSiblingIndex());
                else if (!spek.diBelakangPelanggan && batasMeja != null)
                    go.transform.SetSiblingIndex(Mathf.Min(wadahInduk.childCount - 1, batasMeja.GetSiblingIndex() + 1));
            }

            itemTambahan.Add(data);
            objekTambahan.Add(go);
        }
    }

    /// <summary>Mengumpulkan target Image yang spritenya diganti oleh Skin di scene gameplay (GamePlay, DapurTelur, DapurManis).</summary>
    public static List<PengikatSkinTarget> KumpulkanTargetSkinGameplay(LokasiStasiun lokasi, RectTransform wadah)
    {
        var hasil = new List<PengikatSkinTarget>();
        if (wadah == null) return hasil;

        if (lokasi == LokasiStasiun.MejaDepan)
        {
            TambahTarget(hasil, "SkinDindingMeja", CariImageAnak(wadah, "LatarT1Dalam"), lokasi);
            TambahTarget(hasil, "SkinMejaDepan", CariImageAnak(wadah, "MejaDepan"), lokasi);
        }
        else if (lokasi == LokasiStasiun.DapurTelur)
        {
            TambahTarget(hasil, "LatarDapurTelur", CariImageAnak(wadah, "Lantai"), lokasi);
            TambahTarget(hasil, "SkinKompor", CariImageKompor(wadah), lokasi);
            var tong = wadah.GetComponentInChildren<TempatSampah>(true);
            if (tong != null) TambahTarget(hasil, "SkinTongSampah", tong.GetComponent<Image>(), lokasi);
        }
        else if (lokasi == LokasiStasiun.DapurManis)
        {
            TambahTarget(hasil, "LatarDapurManis", CariImageAnak(wadah, "background"), lokasi);
            TambahTarget(hasil, "SkinKompor", CariImageKompor(wadah), lokasi);
            var tong = wadah.GetComponentInChildren<TongSampahInteraksi>(true);
            if (tong != null) TambahTarget(hasil, "SkinTongSampah", tong.GetComponent<Image>(), lokasi);
        }
        return hasil;
    }

    /// <summary>Mengumpulkan target Image untuk pratinjau live Skin di scene AturDekorasi (ketiga tab lokasi).</summary>
    public static List<PengikatSkinTarget> SiapkanTargetSkinPratinjau(
        RectTransform pratinjauMeja,
        RectTransform pratinjauTelur,
        RectTransform pratinjauManis)
    {
        var hasil = new List<PengikatSkinTarget>();

        if (pratinjauMeja != null)
        {
            TambahTarget(hasil, "SkinDindingMeja", CariImageAnak(pratinjauMeja, "LatarDalam"), LokasiStasiun.MejaDepan);
            TambahTarget(hasil, "SkinMejaDepan", CariImageAnak(pratinjauMeja, "MejaDepan"), LokasiStasiun.MejaDepan);
        }

        // Pratinjau dapur disusun berlapis seperti di gameplay (latar -> peralatan -> kompor -> wajan & penanda HUD),
        // jadi skin latar hanya mengganti latar dan skin kompor menggantikan kompor bawaan di posisi aslinya,
        // tanpa menimpa peralatan atau wajan. Lapisan = render scene dapur (Resources/UpdateKedai/Art/pratinjau_*).
        if (pratinjauTelur != null)
        {
            SusunPratinjauDapur(hasil, pratinjauTelur, "telur", "LatarDapurTelur", LokasiStasiun.DapurTelur,
                new Vector2(655f, -150f), new Vector2(529.59f, 675.61f));
            TambahOverlayPratinjau(hasil, "SkinTongSampah", LokasiStasiun.DapurTelur, pratinjauTelur, "PreviewSkin_TongSampah", new Vector2(815f, -325f), new Vector2(275f, 380f), false, true);
        }

        if (pratinjauManis != null)
        {
            SusunPratinjauDapur(hasil, pratinjauManis, "manis", "LatarDapurManis", LokasiStasiun.DapurManis,
                new Vector2(742f, -77f), new Vector2(428.86f, 534.22f));
            TambahOverlayPratinjau(hasil, "SkinTongSampah", LokasiStasiun.DapurManis, pratinjauManis, "PreviewSkin_TongSampah", new Vector2(815f, -325f), new Vector2(275f, 380f), false, true);
        }

        return hasil;
    }

    public static void TerapkanSkin(List<PengikatSkinTarget> daftarTarget, ICollection<string> idTerpasangOverride = null)
    {
        if (daftarTarget == null || daftarTarget.Count == 0) return;

        foreach (var t in daftarTarget)
        {
            if (t.target == null) continue;
            Sprite spriteSkinAktif = CariSpriteSkinTerpasang(t.slot, t.lokasi, idTerpasangOverride);

            if (t.adalahOverlayPratinjau)
            {
                bool tampil = spriteSkinAktif != null;
                t.target.gameObject.SetActive(tampil);
                if (tampil) t.target.sprite = spriteSkinAktif;
                if (t.sembunyikanSaatSkin != null) t.sembunyikanSaatSkin.SetActive(!tampil);
            }
            else
            {
                t.target.sprite = spriteSkinAktif != null ? spriteSkinAktif : t.spriteAsli;
                // Skin permukaan (meja depan) rasionya beda dari meja asli: rentangkan penuh ke area meja supaya
                // sampai ujung kiri-kanan, bukan mengecil dengan celah kosong di kedua sisi.
                t.target.preserveAspect = spriteSkinAktif != null && RegangPenuh(t.slot) ? false : t.aspekAsli;
            }
        }
    }

    static bool RegangPenuh(string slot) => slot == "SkinMejaDepan";

    // overrideSet berisi id (atau kunci id@Lokasi untuk skin per dapur) yang sedang dipilih di scene AturDekorasi.
    static Sprite CariSpriteSkinTerpasang(string slot, LokasiStasiun lokasi, ICollection<string> overrideSet)
    {
        foreach (var it in DataItemToko.Semua)
        {
            if (it == null || it.slot != slot || it.sprite == null) continue;
            string kunci = it.SkinPerDapur ? DataItemToko.KunciLokasi(it.id, lokasi) : it.id;
            bool aktif = overrideSet != null ? overrideSet.Contains(kunci) : it.DipakaiDi(lokasi);
            if (aktif) return it.sprite;
        }
        return null;
    }

    static void TambahTarget(List<PengikatSkinTarget> list, string slot, Image img, LokasiStasiun lokasi)
    {
        if (img == null) return;
        list.Add(new PengikatSkinTarget
        {
            slot = slot,
            lokasi = lokasi,
            target = img,
            spriteAsli = img.sprite,
            aspekAsli = img.preserveAspect,
            adalahOverlayPratinjau = false
        });
    }

    // posKompor/ukuranKompor = RectTransform Image kompor di scene dapur (sudah dikali skala), dalam koordinat 1920x1080.
    static void SusunPratinjauDapur(List<PengikatSkinTarget> list, RectTransform induk, string nama, string slotLatar,
        LokasiStasiun lokasi, Vector2 posKompor, Vector2 ukuranKompor)
    {
        Vector2 penuh = new Vector2(1920f, 1080f);
        string dasar = "UpdateKedai/Art/pratinjau_{0}_dapur_" + nama;
        var lapisLatar = Resources.Load<Sprite>(string.Format(dasar, "latar"));
        var lapisBawah = Resources.Load<Sprite>(string.Format(dasar, "bawah"));
        var lapisKompor = Resources.Load<Sprite>(string.Format(dasar, "kompor"));
        var lapisAtas = Resources.Load<Sprite>(string.Format(dasar, "atas"));
        if (lapisLatar == null || lapisBawah == null || lapisKompor == null || lapisAtas == null)
        {
            Debug.LogWarning("Lapisan pratinjau dapur " + nama + " tidak lengkap; skin dapur tidak dipratinjau.");
            return;
        }

        // Urutan dibuat dari atas ke bawah, masing-masing ditaruh di indeks 0 (di bawah dekorasi dinding).
        BuatGambarDekor("Lapis_Atas", induk, lapisAtas, Vector2.zero, penuh, false).transform.SetAsFirstSibling();

        var skinKompor = BuatGambarDekor("PreviewSkin_Kompor", induk, null, posKompor, ukuranKompor, false);
        skinKompor.GetComponent<Image>().preserveAspect = false;   // sama seperti Image kompor di gameplay
        skinKompor.transform.SetAsFirstSibling();
        skinKompor.SetActive(false);

        var komporBawaan = BuatGambarDekor("Lapis_KomporBawaan", induk, lapisKompor, Vector2.zero, penuh, false);
        komporBawaan.transform.SetAsFirstSibling();

        BuatGambarDekor("Lapis_Peralatan", induk, lapisBawah, Vector2.zero, penuh, false).transform.SetAsFirstSibling();

        var skinLatar = BuatGambarDekor("PreviewSkin_Latar", induk, null, new Vector2(0f, -40f), new Vector2(1920f, 1280f), false);
        skinLatar.GetComponent<Image>().preserveAspect = false;
        skinLatar.transform.SetAsFirstSibling();
        skinLatar.SetActive(false);

        // Latar tema di scene ini foto dapur utuh (kompor lama ikut tergambar): pakai gambar latarnya saja, di bawah peralatan & kompor.
        foreach (var it in DataItemToko.Semua)
        {
            if (it.slot != "LatarDapur" || it.sprite == null || !(induk.Find("Latar" + it.id) is RectTransform tema)) continue;
            tema.anchorMin = tema.anchorMax = new Vector2(0.5f, 0.5f);
            tema.anchoredPosition = new Vector2(0f, -40f);
            tema.sizeDelta = new Vector2(1920f, 1280f);
            tema.GetComponent<Image>().sprite = it.sprite;
            tema.SetAsFirstSibling();
        }

        BuatGambarDekor("Lapis_LatarBawaan", induk, lapisLatar, Vector2.zero, penuh, false).transform.SetAsFirstSibling();

        list.Add(new PengikatSkinTarget { slot = slotLatar, lokasi = lokasi, target = skinLatar.GetComponent<Image>(), adalahOverlayPratinjau = true });
        list.Add(new PengikatSkinTarget
        {
            slot = "SkinKompor",
            lokasi = lokasi,
            target = skinKompor.GetComponent<Image>(),
            adalahOverlayPratinjau = true,
            sembunyikanSaatSkin = komporBawaan
        });
    }

    static void TambahOverlayPratinjau(
        List<PengikatSkinTarget> list,
        string slot,
        LokasiStasiun lokasi,
        RectTransform induk,
        string nama,
        Vector2 pos,
        Vector2 ukuran,
        bool diPalingBelakang,
        bool jagaAspek)
    {
        var go = BuatGambarDekor(nama, induk, null, pos, ukuran, false);
        var img = go.GetComponent<Image>();
        img.preserveAspect = jagaAspek;
        if (diPalingBelakang) go.transform.SetAsFirstSibling();
        go.SetActive(false);
        list.Add(new PengikatSkinTarget
        {
            slot = slot,
            lokasi = lokasi,
            target = img,
            spriteAsli = null,
            adalahOverlayPratinjau = true
        });
    }

    public static GameObject BuatGambarDekor(
        string nama,
        RectTransform induk,
        Sprite sprite,
        Vector2 posisi,
        Vector2 ukuran,
        bool raycast)
    {
        var go = new GameObject(nama, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(induk, false);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posisi;
        rt.sizeDelta = ukuran;

        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = raycast;
        return go;
    }

    static Image CariImageAnak(Transform induk, string nama)
    {
        var tr = induk.Find(nama);
        if (tr != null && tr.TryGetComponent<Image>(out var langsung)) return langsung;
        foreach (var img in induk.GetComponentsInChildren<Image>(true))
            if (img.gameObject.name == nama) return img;
        return null;
    }

    static Image CariImageKompor(Transform induk)
    {
        foreach (var img in induk.GetComponentsInChildren<Image>(true))
        {
            if (img.sprite != null && img.sprite.name.ToLowerInvariant().Contains("kompor"))
                return img;
        }
        return CariImageAnak(induk, "Kompor") ?? CariImageAnak(induk, "kompor");
    }
}
