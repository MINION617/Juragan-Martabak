using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Dialog event cerita & obrolan pelanggan di meja depan, memakai kotak dialog yang sama dengan tutorial
// (DialogueUIController "Layar": kotak bawah, tag nama, panah lanjut, Log/Auto/Skip, suara ketik).
// Tanpa pelanggan: tokoh besar dari bawah layar di belakang kotak. Pelanggan di meja yang bicara (obrolan sebelum pesan):
// tanpa tokoh besar, mulut pelanggan itu yang bergerak. Baris diawali ">" = ucapan pemain ("Kamu").
// Gim dijeda (timeScale 0) selama dialog. Selesai/Skip = cerita terbuka -> barang Toko yang menunggu cerita ini terbuka.
public class DialogCerita : MonoBehaviour
{
    [SerializeField] UnityEngine.UI.Image potret;
    [SerializeField] DialogueUIController layar;
    [SerializeField] float framePerDetik = 8f;

    DataCerita cerita;
    Pelanggan meja;
    bool bicara;
    Coroutine jalan;
    DataItemToko[] buka = new DataItemToko[0];
    RectTransform kartu;

    public bool Tampil => gameObject.activeSelf;

    // ulang = diputar dari aplikasi Cerita: tanpa baris "bisa dibeli". diMeja = pelanggan di meja yang bicara.
    public void Putar(DataCerita c, bool ulang = false, Pelanggan diMeja = null)
    {
        cerita = c;
        meja = diMeja;
        bicara = false;
        potret.gameObject.SetActive(meja == null);
        potret.color = Color.white;
        buka = ulang ? new DataItemToko[0] : DataItemToko.Semua.Where(i => i.ceritaSyarat == c).ToArray();
        var baris = buka.Length == 0 ? c.dialog : c.dialog.Append(KalimatBuka(buka)).ToArray();
        Time.timeScale = 0f;
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        layar.Bersihkan();
        layar.SkipDiminta -= Selesai;
        layar.SkipDiminta += Selesai;
        if (jalan != null) StopCoroutine(jalan);
        jalan = StartCoroutine(Jalankan(baris));
    }

    // Baris terakhir pemain: barang dari tokoh ini dan kapan bisa dibeli (setelah Rush Hari N, atau besok pagi).
    static string KalimatBuka(DataItemToko[] buka)
    {
        string nama = string.Join(" & ", buka.Select(i => i.nama));
        int rush = buka.Max(i => i.rushSyarat);
        return rush > 0
            ? $"> Asyik! {nama} bisa dibeli di Toko setelah aku menyelesaikan Rush Hari {rush}."
            : $"> Asyik! {nama} bisa dibeli di Toko mulai besok pagi.";
    }

    IEnumerator Jalankan(string[] baris)
    {
        yield return layar.Muncul();
        string namaTokoh = cerita.tokoh != null ? cerita.tokoh.nama : "";
        for (int i = 0; i < baris.Length; i++)
        {
            string b = baris[i];
            bool pemain = b.StartsWith(">");
            if (buka.Length > 0 && i == baris.Length - 1) TampilKartu();   // baris "Asyik! … bisa dibeli"
            potret.color = pemain ? new Color(0.55f, 0.55f, 0.55f) : Color.white;
            var l = new DialogueLine
            {
                speaker = pemain ? Speaker.Pemain : namaTokoh == "Abah" ? Speaker.Abah : namaTokoh == "Pak Kumis" ? Speaker.PakKumis : Speaker.Pelanggan,
                speakerDisplayName = pemain ? "Kamu" : namaTokoh,
                dialogueText = pemain ? b.Substring(1).TrimStart() : b
            };
            DataSuara.Putar(Suara.DialogBaris);
            yield return layar.Tampilkan(l, ya => bicara = ya && !pemain);
        }
        TutupKartu();
        yield return layar.Hilang();
        jalan = null;
        Selesai();
    }

    // LateUpdate: menimpa wajah yang diatur Pelanggan.Update saat pelanggan di meja yang bicara.
    void LateUpdate()
    {
        var frame = meja != null ? meja.Tokoh.tenang
            : cerita.potret != null && cerita.potret.Length > 0 ? cerita.potret : cerita.tokoh != null ? cerita.tokoh.tenang : null;
        if (frame == null || frame.Length == 0) return;
        int f = bicara ? Mathf.FloorToInt(Time.unscaledTime * framePerDetik) % frame.Length : 0;
        (meja != null ? meja.Tubuh : potret).sprite = frame[f];
    }

    void Selesai()
    {
        if (!Tampil) return;
        if (jalan != null) { StopCoroutine(jalan); jalan = null; }
        TutupKartu();
        if (!string.IsNullOrEmpty(cerita.id)) DataPemain.BukaCerita(cerita.id);   // kiriman Bang Udin / obrolan: tanpa id
        Time.timeScale = 1f;
        meja = null;
        bicara = false;
        gameObject.SetActive(false);
    }

    void OnDisable() { if (Time.timeScale == 0f) Time.timeScale = 1f; }

    // ===== Kartu barang: "Baru di Toko!" + gambar & nama barang yang dibuka event ini, dibangun dari kode =====
    const float LebarIkon = 180f;

    void TampilKartu()
    {
        TutupKartu();
        kartu = Kotak("KartuBarang", transform, new Color(0.55f, 0.33f, 0.18f));   // bingkai cokelat
        kartu.anchorMin = kartu.anchorMax = new Vector2(0.5f, 0.62f);
        kartu.sizeDelta = new Vector2(Mathf.Max(460f, buka.Length * (LebarIkon + 30f) + 60f), 380f);
        Atur(Kotak("Isi", kartu, new Color(1f, 0.97f, 0.88f)), Vector2.zero, Vector2.one, new Vector2(7f, 7f), new Vector2(-7f, -7f));

        var judul = Teks("Baru di Toko!", kartu, 46f, new Color(0.55f, 0.25f, 0.1f));
        judul.fontStyle = FontStyles.Bold;
        Atur(judul.rectTransform, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, -70f), new Vector2(0f, -12f));

        float awal = -(buka.Length - 1) * (LebarIkon + 30f) * 0.5f;
        for (int i = 0; i < buka.Length; i++)
        {
            float x = awal + i * (LebarIkon + 30f);
            var ikon = new GameObject("Ikon", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
            ikon.SetParent(kartu, false);
            ikon.anchorMin = ikon.anchorMax = new Vector2(0.5f, 0.5f);
            ikon.anchoredPosition = new Vector2(x, 5f);
            ikon.sizeDelta = new Vector2(LebarIkon, LebarIkon * 0.8f);
            var img = ikon.GetComponent<Image>();
            img.sprite = buka[i].sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            var nama = Teks(buka[i].nama, kartu, 30f, new Color(0.3f, 0.2f, 0.12f));
            nama.rectTransform.anchorMin = nama.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            nama.rectTransform.anchoredPosition = new Vector2(x, -100f);
            nama.rectTransform.sizeDelta = new Vector2(LebarIkon + 20f, 40f);
        }

        int rush = buka.Max(b => b.rushSyarat);
        var ket = Teks(rush > 0 ? $"Bisa dibeli setelah Rush Hari {rush}" : "Bisa dibeli mulai besok pagi", kartu, 26f, new Color(0.45f, 0.35f, 0.25f));
        Atur(ket.rectTransform, Vector2.zero, new Vector2(1f, 0f), new Vector2(0f, 14f), new Vector2(0f, 54f));
        StartCoroutine(Letup(kartu));
    }

    void TutupKartu()
    {
        if (kartu != null) Destroy(kartu.gameObject);
        kartu = null;
    }

    // Membesar dengan sedikit pantulan; pakai waktu tanpa skala karena gim dijeda selama dialog.
    static IEnumerator Letup(RectTransform rt)
    {
        for (float t = 0f; t < 0.3f && rt != null; t += Time.unscaledDeltaTime)
        {
            float u = t / 0.3f;
            rt.localScale = Vector3.one * (u < 0.7f ? Mathf.Lerp(0.3f, 1.08f, u / 0.7f) : Mathf.Lerp(1.08f, 1f, (u - 0.7f) / 0.3f));
            yield return null;
        }
        if (rt != null) rt.localScale = Vector3.one;
    }

    static RectTransform Kotak(string nama, Transform induk, Color warna)
    {
        var rt = new GameObject(nama, typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
        rt.SetParent(induk, false);
        var img = rt.GetComponent<Image>();
        img.color = warna;
        img.raycastTarget = false;
        return rt;
    }

    static TextMeshProUGUI Teks(string isi, Transform induk, float ukuran, Color warna)
    {
        var t = new GameObject("Teks", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        t.transform.SetParent(induk, false);
        t.text = isi;
        t.fontSize = ukuran;
        t.color = warna;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        return t;
    }

    static void Atur(RectTransform rt, Vector2 min, Vector2 max, Vector2 offMin, Vector2 offMax)
    {
        rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = offMin; rt.offsetMax = offMax;
    }
}
