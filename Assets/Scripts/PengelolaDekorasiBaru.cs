using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Menyambungkan otomatis 14 item dekorasi & skin baru (dari Assets/Resources/ItemToko/) ke:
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

    // 7 dekorasi tempel/geser baru (koordinat kanvas 1920x1080, pusat 0,0)
    public static readonly SpekDekorProp[] DaftarPropBaru =
    {
        new SpekDekorProp { id = "DekorSpandukWarung",  lokasi = LokasiStasiun.MejaDepan,  posisiBawaan = new Vector2(0f, 332f),     ukuran = new Vector2(760f, 376f), diBelakangPelanggan = true  },
        new SpekDekorProp { id = "DekorBangkuPlastik",  lokasi = LokasiStasiun.MejaDepan,  posisiBawaan = new Vector2(-745f, -210f), ukuran = new Vector2(260f, 265f), diBelakangPelanggan = true  },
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
            TambahTarget(hasil, "SkinDindingMeja", CariImageAnak(wadah, "LatarT1Dalam"));
            TambahTarget(hasil, "SkinMejaDepan", CariImageAnak(wadah, "MejaDepan"));
        }
        else if (lokasi == LokasiStasiun.DapurTelur)
        {
            TambahTarget(hasil, "LatarDapurTelur", CariImageAnak(wadah, "Lantai"));
            TambahTarget(hasil, "SkinKompor", CariImageKompor(wadah));
            var tong = wadah.GetComponentInChildren<TempatSampah>(true);
            if (tong != null) TambahTarget(hasil, "SkinTongSampah", tong.GetComponent<Image>());
        }
        else if (lokasi == LokasiStasiun.DapurManis)
        {
            TambahTarget(hasil, "LatarDapurManis", CariImageAnak(wadah, "background"));
            TambahTarget(hasil, "SkinKompor", CariImageKompor(wadah));
            var tong = wadah.GetComponentInChildren<TongSampahInteraksi>(true);
            if (tong != null) TambahTarget(hasil, "SkinTongSampah", tong.GetComponent<Image>());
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
            TambahTarget(hasil, "SkinDindingMeja", CariImageAnak(pratinjauMeja, "LatarDalam"));
            TambahTarget(hasil, "SkinMejaDepan", CariImageAnak(pratinjauMeja, "MejaDepan"));
        }

        // PratinjauDapurTelur & PratinjauDapurManis di scene AturDekorasi memakai 1 gambar tangkapan layar pada root,
        // jadi untuk pratinjau skin kita buatkan layer overlay non-raycast di posisi objek aslinya.
        if (pratinjauTelur != null)
        {
            TambahOverlayPratinjau(hasil, "LatarDapurTelur", pratinjauTelur, "PreviewSkin_LatarTelur", new Vector2(0f, -40f), new Vector2(1920f, 1280f), true, false);
            TambahOverlayPratinjau(hasil, "SkinKompor", pratinjauTelur, "PreviewSkin_KomporTelur", new Vector2(540f, -150f), new Vector2(390f, 605f), false, true);
        }

        if (pratinjauManis != null)
        {
            TambahOverlayPratinjau(hasil, "LatarDapurManis", pratinjauManis, "PreviewSkin_LatarManis", new Vector2(0f, -40f), new Vector2(1920f, 1280f), true, false);
            TambahOverlayPratinjau(hasil, "SkinKompor", pratinjauManis, "PreviewSkin_KomporManis", new Vector2(530f, -145f), new Vector2(390f, 605f), false, true);
            TambahOverlayPratinjau(hasil, "SkinTongSampah", pratinjauManis, "PreviewSkin_TongKucing", new Vector2(815f, -325f), new Vector2(275f, 380f), false, true);
        }

        return hasil;
    }

    public static void TerapkanSkin(List<PengikatSkinTarget> daftarTarget, ICollection<string> idTerpasangOverride = null)
    {
        if (daftarTarget == null || daftarTarget.Count == 0) return;

        foreach (var t in daftarTarget)
        {
            if (t.target == null) continue;
            Sprite spriteSkinAktif = CariSpriteSkinTerpasang(t.slot, idTerpasangOverride);

            if (t.adalahOverlayPratinjau)
            {
                bool tampil = spriteSkinAktif != null;
                t.target.gameObject.SetActive(tampil);
                if (tampil) t.target.sprite = spriteSkinAktif;
            }
            else
            {
                t.target.sprite = spriteSkinAktif != null ? spriteSkinAktif : t.spriteAsli;
            }
        }
    }

    static Sprite CariSpriteSkinTerpasang(string slot, ICollection<string> overrideSet)
    {
        foreach (var it in DataItemToko.Semua)
        {
            if (it == null || it.slot != slot || it.sprite == null) continue;
            bool aktif = overrideSet != null ? overrideSet.Contains(it.id) : it.Dipakai;
            if (aktif) return it.sprite;
        }
        return null;
    }

    static void TambahTarget(List<PengikatSkinTarget> list, string slot, Image img)
    {
        if (img == null) return;
        list.Add(new PengikatSkinTarget
        {
            slot = slot,
            target = img,
            spriteAsli = img.sprite,
            adalahOverlayPratinjau = false
        });
    }

    static void TambahOverlayPratinjau(
        List<PengikatSkinTarget> list,
        string slot,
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
        if (diPalingBelakang)
        {
            go.transform.SetAsFirstSibling();
            // Biarkan sedikit transparan di area meja/kompor pada screenshot pratinjau agar stasiun tetap terlihat
            img.color = new Color(1f, 1f, 1f, 0.88f);
        }
        go.SetActive(false);
        list.Add(new PengikatSkinTarget
        {
            slot = slot,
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
