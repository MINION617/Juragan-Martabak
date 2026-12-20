using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Aplikasi "Mode Rush" di HP-ku: daftar Hari 1–10 Rush dengan bintang terbaik dan gembok (progres terpisah dari cerita).
// Panel ini (dulu "Pilih Hari" yang muncul saat MAIN!) dipindah ke layar HP oleh MainMenuManager.Start; ikonnya
// "IkonModeRush" ada di prefab PanelHPku (BerandaHP). Ketuk kartu terbuka = mulai Rush hari itu (MainMenuManager.MulaiRush).
public class PilihHariUI : MonoBehaviour
{
    [SerializeField] Transform isi;
    [SerializeField] Button templat;          // kartu nonaktif di dalam isi: anak TMP_Text "Judul", Image "Bintang1..3", "Gembok"
    [SerializeField] Sprite bintangIsi, bintangKosong;
    [SerializeField] MainMenuManager menu;

    [Header("Aplikasi di HP-ku")]
    [SerializeField] string judulAplikasi = "Mode Rush";
    [Tooltip("Ukuran panel asli (latar ungu). Panel diperkecil supaya muat di layar HP.")]
    [SerializeField] Vector2 ukuranPanel = new Vector2(1560f, 820f);
    [Tooltip("Tinggi kepala layar HP (jam) yang tidak ditutup aplikasi, sama dengan aplikasi lain.")]
    [SerializeField, Min(0f)] float tinggiKepalaHp = 96f;

    HPkuUI hp;
    bool terpasang;

    public Sprite BintangIsi => bintangIsi;
    public Sprite BintangKosong => bintangKosong;

    // Dipanggil MainMenuManager.Start (panel ini nonaktif saat scene dibuka, jadi Start-nya sendiri tidak jalan).
    public void PasangKeHp()
    {
        if (terpasang) return;
        terpasang = true;
        hp = FindAnyObjectByType<HPkuUI>(FindObjectsInactive.Include);
        if (hp == null || hp.Layar == null) return;   // tanpa HP: panel tetap seperti dulu
        PasangDiHp();
        PasangIkon();
        gameObject.SetActive(false);
    }

    void PasangDiHp()
    {
        var rt = (RectTransform)transform;
        var layar = hp.Layar;
        rt.SetParent(layar, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = ukuranPanel;
        rt.anchoredPosition = new Vector2(0f, -tinggiKepalaHp * 0.5f);
        Vector2 muat = layar.rect.size - new Vector2(0f, tinggiKepalaHp);
        float skala = Mathf.Min(muat.x / ukuranPanel.x, muat.y / ukuranPanel.y);
        rt.localScale = Vector3.one * Mathf.Min(1f, skala);

        foreach (var t in GetComponentsInChildren<TMP_Text>(true))
            if (t.text.Trim() == "Pilih Hari") t.text = judulAplikasi;
    }

    // Ikon "IkonModeRush" (gambar bintang + Label) ada di prefab PanelHPku, nonaktif supaya tidak tampil di HP GamePlay.
    // Di MainMenu dinyalakan dan klik = buka aplikasi ini.
    void PasangIkon()
    {
        var ikon = hp.Beranda.transform.Find("IkonModeRush");
        if (ikon == null) { Debug.LogWarning("[PilihHariUI] IkonModeRush tidak ada di BerandaHP (prefab PanelHPku)."); return; }
        ikon.gameObject.SetActive(true);
        var tombol = ikon.GetComponent<Button>();
        tombol.onClick.RemoveAllListeners();
        tombol.onClick.AddListener(() => { DataSuara.Putar(Suara.AmbilBahan); Buka(); });
    }

    public void Buka()
    {
        foreach (Transform anak in isi)
            if (anak != templat.transform) Destroy(anak.gameObject);

        int terbuka = DataPemain.RushTerbuka;
        for (int h = 1; h <= DataPemain.HariCerita; h++) Buat(h, $"Hari {h}", h <= terbuka);

        if (hp != null) hp.BukaAplikasi(gameObject);
        else gameObject.SetActive(true);
    }

    // Tombol kembali di panel: ke beranda HP-ku.
    public void Tutup()
    {
        if (hp != null) hp.KembaliKeBeranda();
        else gameObject.SetActive(false);
    }

    void Buat(int hari, string judul, bool terbuka)
    {
        var k = Instantiate(templat, isi);
        k.gameObject.SetActive(true);
        k.transform.Find("Judul").GetComponent<TMP_Text>().text = judul;
        k.transform.Find("Gembok").gameObject.SetActive(!terbuka);
        int b = DataPemain.BintangRush(hari);
        for (int i = 0; i < 3; i++)
        {
            var img = k.transform.Find("Bintang" + (i + 1)).GetComponent<Image>();
            img.gameObject.SetActive(terbuka);
            img.sprite = i < b ? bintangIsi : bintangKosong;
        }
        k.interactable = terbuka;
        k.onClick.AddListener(() => menu.MulaiRush(hari));   // MulaiRush memutar sfxButtonClick lalu memuat GamePlay
    }
}
