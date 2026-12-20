using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Batang takaran Sedikit / Sedang / Banyak (batas dari Pesanan).
// Dapur manis: di atas martabak selama topping dipegang, terisi sesuai seberapa penuh permukaan tertutup (dipasang ToppingPrepManager).
// Dapur telur: di atas mangkuk selama isian dipegang, terisi sesuai jumlah porsi isian itu (dipasang MangkukKocok).
public class MeteranTakaran : MonoBehaviour
{
    const float Lebar = 340f, Tinggi = 30f;
    static readonly Color WarnaKosong = new Color(0.55f, 0.55f, 0.55f), WarnaSedikit = new Color(1f, 0.8f, 0.3f),
        WarnaSedang = new Color(0.45f, 0.85f, 0.4f), WarnaBanyak = new Color(0.95f, 0.5f, 0.25f);

    RectTransform akar, isi;
    Image gambarIsi;
    TextMeshProUGUI label;

    void LateUpdate()
    {
        if (!SumberManis(out var sasaran, out float penuh, out string nama) && !SumberTelur(out sasaran, out penuh, out nama))
        { if (akar != null) akar.gameObject.SetActive(false); return; }

        if (akar == null) Bangun(sasaran.GetComponentInParent<Canvas>()?.rootCanvas);
        if (akar == null) return;
        akar.gameObject.SetActive(true);
        akar.SetAsLastSibling();

        // Tepat di atas sisi atas martabak / mangkuk.
        var sudut = new Vector3[4];
        sasaran.GetWorldCorners(sudut);
        Vector3 atasTengah = (sudut[1] + sudut[2]) * 0.5f;
        akar.position = atasTengah + (sudut[1] - sudut[0]) * 0.06f;

        isi.anchorMax = new Vector2(Mathf.Clamp01(penuh), 1f);
        bool kosong = penuh < Pesanan.BatasSedikit;
        var takaran = Pesanan.TakaranDari(penuh);
        gambarIsi.color = kosong ? WarnaKosong : takaran == TakaranTopping.Sedikit ? WarnaSedikit
            : takaran == TakaranTopping.Sedang ? WarnaSedang : WarnaBanyak;
        label.text = char.ToUpper(nama[0]) + nama.Substring(1) + ": " + (kosong ? "belum cukup" : Pesanan.NamaTakaran(takaran));
    }

    static bool SumberManis(out RectTransform sasaran, out float penuh, out string nama)
    {
        sasaran = null; penuh = 0f; nama = null;
        var m = MartabakSurface.MartabakDiMejaKerja;
        var tp = ToppingPrepManager.Instance;
        var jenis = tp != null ? tp.ToppingAktif : JenisTopping.None;
        if (m == null || m.SudahDilipat || jenis == JenisTopping.None || jenis == JenisTopping.Mentega) return false;
        sasaran = (RectTransform)m.transform;
        penuh = m.PenuhTopping(jenis);
        nama = Pesanan.NamaToppingManis(jenis);
        return true;
    }

    MangkukKocok mangkuk;

    bool SumberTelur(out RectTransform sasaran, out float penuh, out string nama)
    {
        sasaran = null; penuh = 0f; nama = null;
        if (mangkuk == null) mangkuk = GetComponent<MangkukKocok>();
        var pegang = PeganganDapur.I;
        var w = pegang != null ? pegang.Bahan : null;
        if (mangkuk == null || w == null || w.Telur || !mangkuk.BisaDiisi) return false;
        // porsi takaran Sedang: dari pesanan yang sedang dibuat, kalau bahan itu tidak dipesan pakai rekomendasi
        var antre = AntreanPelanggan.I;
        var pesanan = antre != null ? antre.PelangganUntukDapur(JenisMartabak.Telur)?.Pesanan : null;
        int sedang = 4;
        if (pesanan != null && pesanan.isian.TryGetValue(w.jenis, out int p)) sedang = p;
        else if (antre != null && antre.Data != null) sedang = antre.Data.rekomendasi[(int)w.jenis];
        sasaran = (RectTransform)mangkuk.transform;
        penuh = Pesanan.PenuhIsian(mangkuk.JumlahBahan(w.jenis), sedang);
        nama = w.Nama;
        return true;
    }

    void Bangun(Canvas kanvas)
    {
        if (kanvas == null) return;
        akar = Kotak("MeteranTakaran", kanvas.transform, new Color(0f, 0f, 0f, 0.55f));
        akar.sizeDelta = new Vector2(Lebar, Tinggi);
        akar.anchorMin = akar.anchorMax = akar.pivot = new Vector2(0.5f, 0f);

        isi = Kotak("Isi", akar, Color.white);
        isi.anchorMin = Vector2.zero; isi.anchorMax = new Vector2(0f, 1f);
        isi.offsetMin = isi.offsetMax = Vector2.zero;
        gambarIsi = isi.GetComponent<Image>();

        // Garis batas zona + nama zona di dalam batang (tidak menutupi martabak).
        float[] batas = { Pesanan.BatasSedikit, Pesanan.BatasSedang, Pesanan.BatasBanyak, 1f };
        string[] nama = { "Sedikit", "Sedang", "Banyak" };
        for (int i = 0; i < 3; i++)
        {
            var garis = Kotak("Batas", akar, Color.white);
            garis.anchorMin = new Vector2(batas[i], 0f); garis.anchorMax = new Vector2(batas[i], 1f);
            garis.sizeDelta = new Vector2(3f, 8f);
            var t = Teks(nama[i], akar, 19f);
            t.rectTransform.anchorMin = new Vector2(batas[i], 0f); t.rectTransform.anchorMax = new Vector2(batas[i + 1], 1f);
            t.rectTransform.offsetMin = t.rectTransform.offsetMax = Vector2.zero;
        }

        label = Teks("", akar, 26f);
        label.rectTransform.anchorMin = new Vector2(0f, 1f); label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = new Vector2(0f, 2f); label.rectTransform.offsetMax = new Vector2(0f, 34f);
        label.fontStyle = FontStyles.Bold;
    }

    static RectTransform Kotak(string nama, Transform induk, Color warna)
    {
        var go = new GameObject(nama, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(induk, false);
        var img = go.GetComponent<Image>();
        img.color = warna;
        img.raycastTarget = false;   // jangan menghalangi taburan
        return (RectTransform)go.transform;
    }

    static TextMeshProUGUI Teks(string isiTeks, Transform induk, float ukuran)
    {
        var go = new GameObject("Teks", typeof(RectTransform));
        go.transform.SetParent(induk, false);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = isiTeks;
        t.fontSize = ukuran;
        t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white;
        t.outlineWidth = 0.2f;
        t.outlineColor = Color.black;
        t.raycastTarget = false;
        return t;
    }

    void OnDestroy() { if (akar != null) Destroy(akar.gameObject); }
}
