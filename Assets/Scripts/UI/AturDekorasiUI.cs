using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Scene "AturDekorasi" (dibuka tombol Dekorasi di Main Menu): pratinjau meja depan toko & kedua dapur
// + menu "Dekorasi Milikku" di bawah. Ketuk kartu = pasang / lepas dekorasi atau skin; seret dekorasi biasa di pratinjau
// untuk memindahkan (skin dinding/lantai/meja/kompor/tong terkunci presisi 1:1 dan tidak bisa diseret miring).
public class AturDekorasiUI : MonoBehaviour
{
    [Serializable]
    public class Entri
    {
        public DataItemToko item;
        public RectTransform objek;   // anak Pratinjau; null untuk item Skin yang mengganti sprite latar/alat

        // Skin kompor/tong sampah punya 1 entri per dapur (kartu muncul di tab Dapur Telur & Dapur Manis).
        [NonSerialized] public bool perDapur;
        [NonSerialized] public LokasiStasiun lokasiPakai;
        public LokasiStasiun Lokasi => perDapur ? lokasiPakai : item.lokasi;
        public string Kunci => perDapur ? DataItemToko.KunciLokasi(item.id, lokasiPakai) : item.id;
        public bool DipakaiSekarang => perDapur ? item.DipakaiDi(lokasiPakai) : item.Dipakai;
    }

    [SerializeField] RectTransform pratinjau;

    [Header("Tab lokasi (urutan = LokasiStasiun: MejaDepan, DapurTelur, DapurManis)")]
    [Tooltip("Pratinjau tiap lokasi. Elemen 0 kosong = pakai 'pratinjau'.")]
    [SerializeField] RectTransform[] pratinjauLokasi;
    [SerializeField] Button[] tombolTab;
    [SerializeField] Color warnaTabAktif = Color.white, warnaTabPasif = new Color(0.72f, 0.66f, 0.6f);
    [SerializeField] string[] judulMenuLokasi = { "Dekorasi Toko", "Dekorasi Dapur Telur", "Dekorasi Dapur Manis" };
    [SerializeField] TMP_Text judulMenu;
    [SerializeField] Entri[] dekor;
    [SerializeField] Button tombolSimpan, tombolAturUlang, tombolKembali;
    [SerializeField] TMP_Text petunjuk;

    [Header("Menu dekorasi milikku")]
    [SerializeField] Transform isiMenu;           // baris kartu (HorizontalLayoutGroup)
    [Tooltip("Kartu nonaktif di dalam isiMenu: anak Image \"Ikon\", TMP_Text \"Nama\" dan \"Status\".")]
    [SerializeField] Button templatKartu;
    [SerializeField] TMP_Text teksKosong;
    [SerializeField] Color warnaTerpasang = new Color(0.43f, 0.62f, 0.27f), warnaDisimpan = new Color(0.55f, 0.42f, 0.33f);
    [SerializeField, Range(0f, 1f)] float alfaKartuDisimpan = 0.6f;

    [SerializeField] string sceneKembali = "MainMenu";
    [Tooltip("Opsional: transisi kamera saat masuk/keluar scene. Kosong = langsung pindah.")]
    [SerializeField] TransisiDekorasi transisi;

    Vector2[] posisiAwal;
    int tabAktif;
    List<PengelolaDekorasiBaru.PengikatSkinTarget> targetSkinPratinjau;
    readonly HashSet<string> terpasang = new HashSet<string>();
    readonly List<(Entri e, Button kartu)> kartu = new List<(Entri, Button)>();
    ScrollRect gulirMenu;

    void Start()
    {
        TambahkanDekorDanSkinBaru();
        targetSkinPratinjau = PengelolaDekorasiBaru.SiapkanTargetSkinPratinjau(
            PratinjauUntuk(0),
            PratinjauUntuk(1),
            PratinjauUntuk(2));

        posisiAwal = new Vector2[dekor.Length];
        for (int i = 0; i < dekor.Length; i++)
        {
            var e = dekor[i];
            if (e == null || e.item == null) continue;

            if (e.objek != null)
            {
                posisiAwal[i] = e.objek.anchoredPosition;
                if (!e.item.AdalahSkin && !e.item.Latar)   // skin & latar tema menutup penuh, tidak diseret
                {
                    var g = e.objek.GetComponent<DekorGeser>();
                    if (g == null) g = e.objek.gameObject.AddComponent<DekorGeser>();
                    g.Siapkan(PratinjauUntuk((int)e.item.lokasi));
                    g.Dilepas = _ => DataSuara.Putar(Suara.AmbilBahan);
                    var img = e.objek.GetComponent<Image>();
                    if (img != null) img.raycastTarget = true;   // supaya bisa diseret
                    g.AturSkala(DataPemain.AmbilSkalaDekor(e.item.id));
                    if (DataPemain.AmbilPosisiDekor(e.item.id, out var p))
                    {
                        e.objek.anchoredPosition = p;
                        g.Rapikan();   // posisi simpanan lama yang terlanjur keluar batas ditarik masuk
                    }
                }
            }

            if (e.DipakaiSekarang) terpasang.Add(e.Kunci);
        }

        tombolSimpan.onClick.AddListener(Simpan);
        tombolAturUlang.onClick.AddListener(AturUlang);
        tombolKembali.onClick.AddListener(Kembali);
        if (tombolTab != null)
            for (int i = 0; i < tombolTab.Length; i++)
            {
                if (tombolTab[i] == null) continue;
                int t = i;
                tombolTab[i].onClick.AddListener(() => { if (t != tabAktif) DataSuara.Putar(Suara.AmbilBahan); BukaTab(t); });
            }
        SiapkanGulirMenu();
        BuatMenu();
        BukaTab(0);
    }

    void TambahkanDekorDanSkinBaru()
    {
        var daftar = new List<Entri>(dekor ?? new Entri[0]);
        var sudahAda = new HashSet<string>();
        foreach (var d in daftar)
            if (d != null && d.item != null) sudahAda.Add(d.item.id);

        // 1) Tambah 6 dekorasi prop baru yang bisa digeser di pratinjau
        foreach (var spek in PengelolaDekorasiBaru.DaftarPropBaru)
        {
            if (sudahAda.Contains(spek.id)) continue;
            var data = PengelolaDekorasiBaru.CariItem(spek.id);
            if (data == null || data.sprite == null) continue;

            var wadah = PratinjauUntuk((int)spek.lokasi);
            if (wadah == null) continue;

            var go = PengelolaDekorasiBaru.BuatGambarDekor("Pratinjau_" + spek.id, wadah, data.sprite, spek.posisiBawaan, spek.ukuran, true);
            // Di pratinjau MejaDepan, pastikan berada di bawah penanda Zona* HUD
            Transform zonaPertama = wadah.Find("ZonaJam") ?? wadah.Find("ZonaUang");
            if (spek.lokasi == LokasiStasiun.MejaDepan)
            {
                Transform meja = wadah.Find("MejaDepan");
                if (spek.diBelakangPelanggan && meja != null)
                    go.transform.SetSiblingIndex(meja.GetSiblingIndex());
                else if (zonaPertama != null)
                    go.transform.SetSiblingIndex(zonaPertama.GetSiblingIndex());
            }

            daftar.Add(new Entri { item = data, objek = go.GetComponent<RectTransform>() });
            sudahAda.Add(spek.id);
        }

        // 2) Tambah 7 item Skin permukaan/alat baru (tanpa objek geser)
        foreach (string idSkin in PengelolaDekorasiBaru.DaftarIdSkinBaru)
        {
            if (sudahAda.Contains(idSkin)) continue;
            var data = PengelolaDekorasiBaru.CariItem(idSkin);
            if (data == null) continue;
            daftar.Add(new Entri { item = data, objek = null });
            sudahAda.Add(idSkin);
        }

        // 3) Skin kompor & tong sampah dipilih per dapur: pecah jadi 1 entri untuk tiap dapur.
        var hasilPecah = new List<Entri>();
        foreach (var e in daftar)
        {
            if (e != null && e.item != null && e.objek == null && e.item.SkinPerDapur)
            {
                hasilPecah.Add(new Entri { item = e.item, perDapur = true, lokasiPakai = LokasiStasiun.DapurTelur });
                hasilPecah.Add(new Entri { item = e.item, perDapur = true, lokasiPakai = LokasiStasiun.DapurManis });
            }
            else hasilPecah.Add(e);
        }
        daftar = hasilPecah;

        dekor = daftar.ToArray();
    }

    RectTransform PratinjauUntuk(int lokasi)
    {
        if (pratinjauLokasi != null && lokasi > 0 && lokasi < pratinjauLokasi.Length && pratinjauLokasi[lokasi] != null)
            return pratinjauLokasi[lokasi];
        return pratinjau;
    }

    void BukaTab(int t)
    {
        tabAktif = t;
        int jumlahTab = Mathf.Max(1, pratinjauLokasi != null ? pratinjauLokasi.Length : 1);
        for (int i = 0; i < jumlahTab; i++)
        {
            var p = PratinjauUntuk(i);
            if (p != null) p.gameObject.SetActive(false);
        }
        PratinjauUntuk(t).gameObject.SetActive(true);
        if (tombolTab != null)
            for (int i = 0; i < tombolTab.Length; i++)
                if (tombolTab[i] != null)
                {
                    tombolTab[i].image.color = i == t ? warnaTabAktif : warnaTabPasif;
                    tombolTab[i].transform.localScale = Vector3.one * (i == t ? 1.06f : 1f);
                }
        if (judulMenu != null && judulMenuLokasi != null && t < judulMenuLokasi.Length) judulMenu.text = judulMenuLokasi[t];
        Perbarui();
        if (gulirMenu != null)
        {
            Canvas.ForceUpdateCanvases();
            gulirMenu.StopMovement();
            gulirMenu.horizontalNormalizedPosition = 0f;
        }
    }

    // Baris kartu dibungkus viewport ber-mask + ScrollRect horizontal: kartu yang tidak muat tidak lagi keluar panel,
    // dan bisa digulir dengan seret atau roda mouse. Bila kartu sedikit, tetap rata tengah seperti semula.
    void SiapkanGulirMenu()
    {
        var isi = isiMenu as RectTransform;
        if (isi == null || isi.parent == null || isi.GetComponentInParent<ScrollRect>() != null) return;

        var vp = new GameObject("ViewportMenu", typeof(RectTransform), typeof(RectMask2D), typeof(Image));
        var rtVp = vp.GetComponent<RectTransform>();
        rtVp.SetParent(isi.parent, false);
        rtVp.SetSiblingIndex(isi.GetSiblingIndex());
        rtVp.anchorMin = isi.anchorMin; rtVp.anchorMax = isi.anchorMax; rtVp.pivot = isi.pivot;
        rtVp.anchoredPosition = isi.anchoredPosition; rtVp.sizeDelta = isi.sizeDelta;
        var latarVp = vp.GetComponent<Image>();
        latarVp.color = new Color(1f, 1f, 1f, 0f);   // tak terlihat, hanya penangkap seret di sela kartu
        latarVp.raycastTarget = true;

        float lebar = isi.rect.width;
        isi.SetParent(rtVp, false);
        isi.anchorMin = isi.anchorMax = new Vector2(0f, 0.5f);
        isi.pivot = new Vector2(0f, 0.5f);
        isi.anchoredPosition = Vector2.zero;
        isi.sizeDelta = new Vector2(lebar, rtVp.rect.height);

        var le = isi.GetComponent<LayoutElement>();
        if (le == null) le = isi.gameObject.AddComponent<LayoutElement>();
        le.minWidth = lebar;   // kartu sedikit = tetap di tengah
        var csf = isi.GetComponent<ContentSizeFitter>();
        if (csf == null) csf = isi.gameObject.AddComponent<ContentSizeFitter>();
        csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        csf.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

        gulirMenu = vp.AddComponent<ScrollRect>();
        gulirMenu.viewport = rtVp;
        gulirMenu.content = isi;
        gulirMenu.horizontal = true;
        gulirMenu.vertical = false;
        gulirMenu.movementType = ScrollRect.MovementType.Elastic;
        gulirMenu.elasticity = 0.1f;
        gulirMenu.inertia = true;
        gulirMenu.decelerationRate = 0.135f;
        gulirMenu.scrollSensitivity = 40f;
    }

    void BuatMenu()
    {
        templatKartu.gameObject.SetActive(false);
        foreach (var e in dekor)
        {
            if (e == null || e.item == null || !e.item.Dimiliki || kartu.Exists(k => k.e.Kunci == e.Kunci)) continue;   // latar dapur: satu barang, dua pratinjau
            var k = Instantiate(templatKartu, isiMenu);
            k.gameObject.SetActive(true);
            k.name = "Kartu_" + e.item.id;
            var ikon = k.transform.Find("Ikon").GetComponent<Image>();
            ikon.sprite = e.item.sprite != null
                ? e.item.sprite
                : (e.objek != null ? e.objek.GetComponent<Image>().sprite : null);
            ikon.preserveAspect = true;
            k.transform.Find("Nama").GetComponent<TMP_Text>().text = e.item.nama;
            var entri = e;
            k.onClick.AddListener(() => Ganti(entri));
            kartu.Add((e, k));
        }
        if (teksKosong != null) teksKosong.gameObject.SetActive(kartu.Count == 0);
    }

    void Ganti(Entri e)
    {
        bool pasang = !terpasang.Contains(e.Kunci);
        terpasang.Remove(e.Kunci);
        if (pasang)
        {
            // Barang ber-slot sama (mis. BumbuMeja, SkinDindingMeja, SkinMejaDepan, LatarDapur*, SkinKompor, SkinTongSampah) saling menggantikan.
            // Skin per dapur hanya menggantikan pilihan di dapur yang sama.
            if (e.item.BisaDipakai)
                foreach (var lain in dekor)
                    if (lain != null && lain.item != null && lain.item.slot == e.item.slot && (!e.perDapur || lain.Lokasi == e.Lokasi))
                        terpasang.Remove(lain.Kunci);
            terpasang.Add(e.Kunci);
        }
        DataSuara.Putar(pasang ? Suara.AmbilBahan : Suara.Buang);
        Perbarui();
    }

    void Perbarui()
    {
        foreach (var e in dekor)
            if (e != null && e.item != null && e.objek != null)
                e.objek.gameObject.SetActive(terpasang.Contains(e.Kunci));

        PengelolaDekorasiBaru.TerapkanSkin(targetSkinPratinjau, terpasang);

        int adaDiTab = 0;
        foreach (var (e, k) in kartu)
        {
            // latar dapur satu barang untuk kedua dapur: kartunya juga muncul di tab Dapur Manis
            bool diTab = (int)e.Lokasi == tabAktif || (e.item.Latar && e.item.lokasi == LokasiStasiun.DapurTelur && tabAktif == (int)LokasiStasiun.DapurManis);
            k.gameObject.SetActive(diTab);
            if (diTab) adaDiTab++;
            bool aktif = terpasang.Contains(e.Kunci);
            var status = k.transform.Find("Status").GetComponent<TMP_Text>();
            status.text = aktif ? "Terpasang" : "Ketuk untuk pasang";
            status.color = aktif ? warnaTerpasang : warnaDisimpan;
            var cg = k.GetComponent<CanvasGroup>();
            if (cg == null) cg = k.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = aktif ? 1f : alfaKartuDisimpan;
        }
        if (teksKosong != null) teksKosong.gameObject.SetActive(adaDiTab == 0);
        if (petunjuk != null)
            petunjuk.text = adaDiTab == 0
                ? "Belum punya dekorasi untuk tempat ini. Beli dulu di Toko."
                : "Ketuk kartu untuk pasang / lepas. Seret dekorasi untuk memindahkan, putar roda mouse di atasnya untuk perbesar / perkecil.";
    }

    void AturUlang()
    {
        DataSuara.Putar(Suara.Buang);
        terpasang.Clear();
        for (int i = 0; i < dekor.Length; i++)
        {
            if (dekor[i] == null || dekor[i].objek == null) continue;
            dekor[i].objek.anchoredPosition = posisiAwal[i];
            var g = dekor[i].objek.GetComponent<DekorGeser>();
            if (g != null) g.AturSkala(1f);
        }
        Perbarui();
    }

    void Simpan()
    {
        if (transisi != null && transisi.Berjalan) return;
        for (int i = 0; i < dekor.Length; i++)
        {
            var e = dekor[i];
            if (e == null || e.item == null) continue;
            if (e.objek != null && !e.item.AdalahSkin && !e.item.Latar)
            {
                Vector2 p = e.objek.anchoredPosition;
                var g = e.objek.GetComponent<DekorGeser>();
                float s = g != null ? g.Skala : 1f;
                bool bawaan = (p - posisiAwal[i]).sqrMagnitude < 1f && Mathf.Approximately(s, 1f);
                DataPemain.AturPosisiDekor(e.item.id, bawaan ? (Vector2?)null : p, s);
            }
            if (e.item.Dimiliki)
                DataPemain.PasangDekor(e.item, terpasang.Contains(e.Kunci), false, e.perDapur ? e.lokasiPakai : (LokasiStasiun?)null);
        }
        DataPemain.SelesaiAturDekor();
        DataSuara.Putar(Suara.BeliToko);
        Pindah();
    }

    void Kembali()
    {
        if (transisi != null && transisi.Berjalan) return;
        DataSuara.Putar(Suara.AmbilBahan);
        Pindah();
    }

    void Pindah()
    {
        if (transisi != null) transisi.Keluar(() => SceneManager.LoadScene(sceneKembali));
        else SceneManager.LoadScene(sceneKembali);
    }
}
