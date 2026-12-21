using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Scene "AturDekorasi" (dibuka tombol Dekorasi di Main Menu): pratinjau meja depan toko (gambar yang sama dengan
// GamePlay) + menu "Dekorasi Milikku" di bawah. Ketuk kartu = pasang / lepas dekorasi; seret dekorasi di pratinjau
// untuk memindahkan. Simpan = posisi & daftar terpasang masuk DataPemain lalu kembali ke Main Menu;
// DekorasiMeja di GamePlay memakainya. Dekorasi yang baru dibeli di Toko belum terpasang.
// Kotak "Zona*" menandai HUD GamePlay (jam, uang, tombol dapur) supaya dekorasi tidak diletakkan di bawahnya.
// Tab lokasi (Toko / Dapur Telur / Dapur Manis): tiap lokasi punya pratinjau sendiri; kartu menu hanya menampilkan
// dekorasi lokasi yang sedang dibuka (DataItemToko.lokasi). Dekorasi dapur dipakai DekorasiMeja di scene dapur.
public class AturDekorasiUI : MonoBehaviour
{
    [Serializable]
    public class Entri
    {
        public DataItemToko item;
        public RectTransform objek;   // anak Pratinjau; anchoredPosition = koordinat Background GamePlay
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
    readonly HashSet<string> terpasang = new HashSet<string>();
    readonly List<(Entri e, Button kartu)> kartu = new List<(Entri, Button)>();

    void Start()
    {
        posisiAwal = new Vector2[dekor.Length];
        for (int i = 0; i < dekor.Length; i++)
        {
            var e = dekor[i];
            posisiAwal[i] = e.objek.anchoredPosition;
            if (e.item.Latar) { if (e.item.Dipakai) terpasang.Add(e.item.id); continue; }   // latar tema menutup penuh, tidak diseret
            var g = e.objek.GetComponent<DekorGeser>();
            if (g == null) g = e.objek.gameObject.AddComponent<DekorGeser>();
            g.Siapkan(PratinjauUntuk((int)e.item.lokasi));
            g.Dilepas = _ => DataSuara.Putar(Suara.AmbilBahan);
            e.objek.GetComponent<Image>().raycastTarget = true;   // supaya bisa diseret
            if (DataPemain.AmbilPosisiDekor(e.item.id, out var p)) e.objek.anchoredPosition = p;
            g.AturSkala(DataPemain.AmbilSkalaDekor(e.item.id));
            if (e.item.Dipakai) terpasang.Add(e.item.id);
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
        BuatMenu();
        BukaTab(0);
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
    }

    void BuatMenu()
    {
        templatKartu.gameObject.SetActive(false);
        foreach (var e in dekor)
        {
            if (!e.item.Dimiliki || kartu.Exists(k => k.e.item == e.item)) continue;   // latar dapur: satu barang, dua pratinjau
            var k = Instantiate(templatKartu, isiMenu);
            k.gameObject.SetActive(true);
            k.name = "Kartu_" + e.item.id;
            var ikon = k.transform.Find("Ikon").GetComponent<Image>();
            ikon.sprite = e.item.sprite != null ? e.item.sprite : e.objek.GetComponent<Image>().sprite;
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
        bool pasang = !terpasang.Contains(e.item.id);
        terpasang.Remove(e.item.id);
        if (pasang)
        {
            // Barang ber-slot sama (Garam & Merica / Sambal & Kecap) saling menggantikan.
            if (e.item.BisaDipakai)
                foreach (var lain in dekor)
                    if (lain.item.slot == e.item.slot) terpasang.Remove(lain.item.id);
            terpasang.Add(e.item.id);
        }
        DataSuara.Putar(pasang ? Suara.AmbilBahan : Suara.Buang);
        Perbarui();
    }

    void Perbarui()
    {
        foreach (var e in dekor) e.objek.gameObject.SetActive(terpasang.Contains(e.item.id));
        int adaDiTab = 0;
        foreach (var (e, k) in kartu)
        {
            // latar dapur satu barang untuk kedua dapur: kartunya juga muncul di tab Dapur Manis
            bool diTab = (int)e.item.lokasi == tabAktif || (e.item.Latar && e.item.lokasi == LokasiStasiun.DapurTelur && tabAktif == (int)LokasiStasiun.DapurManis);
            k.gameObject.SetActive(diTab);
            if (diTab) adaDiTab++;
            bool aktif = terpasang.Contains(e.item.id);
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

    // Reset: semua dekorasi dilepas (kembali ke menu Dekorasi Milikku) dan posisinya kembali ke bawaan.
    // Baru berlaku di GamePlay setelah Simpan.
    void AturUlang()
    {
        DataSuara.Putar(Suara.Buang);
        terpasang.Clear();
        for (int i = 0; i < dekor.Length; i++)
        {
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
            Vector2 p = e.objek.anchoredPosition;
            var g = e.objek.GetComponent<DekorGeser>();
            float s = g != null ? g.Skala : 1f;
            bool bawaan = (p - posisiAwal[i]).sqrMagnitude < 1f && Mathf.Approximately(s, 1f);
            DataPemain.AturPosisiDekor(e.item.id, bawaan ? (Vector2?)null : p, s);
            if (e.item.Dimiliki) DataPemain.PasangDekor(e.item, terpasang.Contains(e.item.id), false);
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
