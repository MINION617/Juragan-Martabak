using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Tempat menggoreng dengan minigame: penunjuk menyapu bar kuning/hijau/merah, tekan (klik wajan / Spasi) = martabak dibalik.
// Hijau = +1 menuju matang, kuning = 1 tanda gosong, merah = 2 tanda (2 tanda = gosong). Tidak ditekan = tidak gosong sendiri.
[RequireComponent(typeof(Image))]
public class Wajan : MonoBehaviour, IPointerClickHandler
{
    const string IdAlat = "WajanTelur";   // Alat_WajanTelur di Toko: level 0 besi, 1 silver, 2 emas

    [SerializeField] DataDapurTelur data;
    [Tooltip("Isi > 0 untuk mencoba hari tertentu. 0 = ikut permainan.")]
    [SerializeField, Min(0)] int hariUji;

    [Header("Bar goreng")]
    [SerializeField] RectTransform bar;
    [SerializeField] Image bingkai;
    [Tooltip("Anak area zona (anchor 0..1 selebar lubang bar).")]
    [SerializeField] RectTransform zonaHijau, zonaMerahKiri, zonaMerahKanan;
    [SerializeField] RectTransform penunjuk;
    [Tooltip("Satu titik per tekan hijau yang dibutuhkan; anak pertama jadi contoh.")]
    [SerializeField] RectTransform wadahTitik;
    [SerializeField] Color warnaTitikIsi = new Color(0.4f, 0.8f, 0.35f), warnaTitikKosong = new Color(0.25f, 0.2f, 0.25f, 0.5f);

    [Header("Tingkat wajan: besi, silver, emas")]
    [SerializeField] Sprite[] spriteWajan;
    [SerializeField] Sprite[] spriteBingkai;

    [Header("Efek")]
    [SerializeField] Image sutil;
    [SerializeField] Image cipratan;
    [SerializeField] Sprite[] frameCipratan;
    [Tooltip("Asap selama martabak punya tanda gosong.")]
    [SerializeField] GameObject asap;

    [Header("Minyak")]
    [Tooltip("Lapisan minyak di dasar wajan (anak pertama, di bawah martabak).")]
    [SerializeField] Image minyak;
    [SerializeField] Sprite[] frameMinyak;     // menyebar 8 frame
    [SerializeField, Min(0.05f)] float durasiMenyebar = 0.5f;
    [Tooltip("Gelembung minyak di sekeliling martabak selama digoreng.")]
    [SerializeField] GameObject desis;

    // Tutorial Abah: tekan di zona merah dimaafkan (lihat WajanMasakController.ModeTutorial), tutorial diberi tahu untuk reaksi.
    public static event System.Action TekanMerah;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => TekanMerah = null;   // domain reload dimatikan

    public bool Berminyak { get; private set; }
    MartabakTelur Isi => GetComponentInChildren<MartabakTelur>();

    Image img;
    RectTransform rt;
    Vector2 posisiAsal;
    int hijau, target;
    float sapuan, lebarHijau, pusatHijau, waktu, posisi, pop, goyang;
    Coroutine balik;

    int Hari => hariUji > 0 ? hariUji : DataPemain.HariIni;
    int Tingkat => Mathf.Clamp(DataPemain.LevelAlat(IdAlat) - 1, 0, spriteWajan.Length - 1);
    bool Selesai(MartabakTelur m) => m.Masak >= data.batasMatang;

    void Awake()
    {
        img = GetComponent<Image>();
        rt = (RectTransform)transform;
        posisiAsal = rt.anchoredPosition;
    }

    public void TuangMinyak()
    {
        DataSuara.Putar(Suara.Minyak);
        Berminyak = true;
        StartCoroutine(MinyakMenyebar());
    }

    IEnumerator MinyakMenyebar()
    {
        var jeda = new WaitForSeconds(durasiMenyebar / frameMinyak.Length);
        foreach (var f in frameMinyak)
        {
            minyak.sprite = f;
            yield return jeda;
        }
    }

    public void OnPointerClick(PointerEventData e)
    {
        var p = PeganganDapur.I;
        if (e.button != PointerEventData.InputButton.Left || p == null) return;
        if (p.Martabak == null) { Tekan(); return; }   // martabak yang sedang digoreng tidak menerima klik, jadi kliknya sampai ke sini
        if (Isi != null) { PesanDapur.Tampil("Wajan masih terisi"); return; }
        if (p.Martabak.Masak <= 0f)   // minyak 1x per martabak; yang sudah matang boleh ditaruh lagi
        {
            if (!Berminyak) { PesanDapur.Tampil("Tuang minyak dulu"); return; }
            Berminyak = false;
        }
        var m = p.Martabak;
        p.TaruhMartabak(transform);
        m.Masak = m.Masak;   // langsung tampil sisi balik, tanpa menunggu frame berikutnya
        cipratan.transform.SetAsLastSibling();
        desis.transform.SetAsLastSibling();
        asap.transform.SetAsLastSibling();
        sutil.transform.SetAsLastSibling();
        bar.SetAsLastSibling();
        if (!Selesai(m)) MulaiGoreng();
    }

    void MulaiGoreng()
    {
        int hari = Hari;
        hijau = 0;
        target = DataDapurTelur.TargetHijau(data.hijauPerHari, hari);
        sapuan = DataDapurTelur.PerHari(data.sapuanPerHari, hari);
        lebarHijau = DataDapurTelur.LebarHijau(data.lebarHijauPerHari, hari) * data.kaliHijauWajan[Mathf.Min(Tingkat, data.kaliHijauWajan.Length - 1)];
        pusatHijau = 0.5f;
        waktu = 0f;
        AturZona();
        PerbaruiTitik();
    }

    void Tekan()
    {
        var m = Isi;
        if (m == null || Selesai(m) || balik != null) return;

        bool kenaHijau = Mathf.Abs(posisi - pusatHijau) <= lebarHijau / 2f;
        bool kenaMerah = !kenaHijau && (posisi < data.lebarMerah || posisi > 1f - data.lebarMerah);
        bool kenaKuning = !kenaHijau && !kenaMerah;
        if (!kenaHijau && WajanMasakController.ModeTutorial)   // tutorial Abah: kuning/merah tidak jadi gosong
        {
            kenaMerah = kenaKuning = false;
            PesanDapur.Tampil("Sabar... tunggu zona hijau");
            TekanMerah?.Invoke();
        }
        if (kenaHijau) hijau++;
        m.TandaGosong += kenaMerah ? 2 : kenaKuning ? 1 : 0;   // kuning 2x = gosong, merah 1x = langsung gosong
        DataSuara.Putar(kenaHijau ? Suara.GorengPas : kenaMerah || kenaKuning ? Suara.GorengGosong : Suara.GorengBalik);
        if (hijau >= target && m.TandaGosong < 2) DataSuara.Putar(Suara.Matang);

        float masakBaru = m.TandaGosong >= 2 ? 1f : hijau >= target ? data.batasMatang : hijau > 0 ? data.batasKurangMatang : m.Masak;
        if (m.TandaGosong >= 2) PesanDapur.Tampil("Gosong!");
        else if (hijau >= target) PesanDapur.Tampil(m.TandaGosong > 0 ? "Matang, agak gosong" : "Matang!");
        else if (kenaKuning) PesanDapur.Tampil("Awas, hampir gosong!");

        if (kenaHijau) { pusatHijau = Random.Range(data.lebarMerah + lebarHijau / 2f, 1f - data.lebarMerah - lebarHijau / 2f); AturZona(); }
        PerbaruiTitik();
        pop = 1f;
        balik = StartCoroutine(Balik(m, masakBaru));
    }

    void AturZona()
    {
        zonaHijau.anchorMin = new Vector2(pusatHijau - lebarHijau / 2f, 0f);
        zonaHijau.anchorMax = new Vector2(pusatHijau + lebarHijau / 2f, 1f);
        zonaMerahKiri.anchorMax = new Vector2(data.lebarMerah, 1f);
        zonaMerahKanan.anchorMin = new Vector2(1f - data.lebarMerah, 0f);
    }

    void PerbaruiTitik()
    {
        for (int i = wadahTitik.childCount; i < target; i++) Instantiate(wadahTitik.GetChild(0).gameObject, wadahTitik);
        for (int i = 0; i < wadahTitik.childCount; i++)
        {
            var t = wadahTitik.GetChild(i);
            t.gameObject.SetActive(i < target);
            t.GetComponent<Image>().color = i < hijau ? warnaTitikIsi : warnaTitikKosong;
        }
    }

    // Dipipihkan lalu dipantulkan dengan sutil; gambar sisi baru dipasang saat pipih penuh.
    IEnumerator Balik(MartabakTelur m, float masakBaru)
    {
        const float turun = 0.1f, naik = 0.16f;
        var r = (RectTransform)m.transform;
        var rs = sutil.rectTransform;
        float lompat = r.rect.height * 0.25f;
        Vector2 sutilAwal = new Vector2(r.rect.width * 0.55f, -r.rect.height * 0.3f);
        sutil.gameObject.SetActive(true);

        for (float t = 0f; t < turun; t += Time.deltaTime)
        {
            float k = t / turun;
            r.localScale = new Vector3(1f + 0.1f * k, 1f - k, 1f);
            r.anchoredPosition = Vector2.up * lompat * Mathf.Sin(k * Mathf.PI * 0.5f);
            rs.anchoredPosition = Vector2.Lerp(sutilAwal, new Vector2(r.rect.width * 0.3f, lompat * 0.5f), k);
            yield return null;
        }
        m.Masak = masakBaru;
        for (float t = 0f; t < naik; t += Time.deltaTime)
        {
            float k = t / naik;
            r.localScale = new Vector3(1f, KeluarMemantul(k), 1f);
            r.anchoredPosition = Vector2.up * lompat * (1f - k * k);
            rs.anchoredPosition = Vector2.Lerp(new Vector2(r.rect.width * 0.3f, lompat * 0.5f), sutilAwal, k);
            yield return null;
        }
        r.localScale = Vector3.one;
        r.anchoredPosition = Vector2.zero;
        sutil.gameObject.SetActive(false);
        goyang = 1f;
        balik = null;

        cipratan.rectTransform.sizeDelta = r.rect.size;   // lubang di tengah gambar cipratan = ukuran balok martabak
        cipratan.gameObject.SetActive(true);
        var jeda = new WaitForSeconds(0.05f);
        foreach (var f in frameCipratan)
        {
            cipratan.sprite = f;
            yield return jeda;
        }
        cipratan.gameObject.SetActive(false);
    }

    static float KeluarMemantul(float k)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        float x = k - 1f;
        return 1f + c3 * x * x * x + c1 * x * x;
    }

    void OnDisable() => DataSuara.AturLoop(this, Suara.DesisWajan, false);
    void OnDestroy() => DataSuara.AturLoop(this, Suara.DesisWajan, false);

    void Update()
    {
        int tingkat = Tingkat;
        img.sprite = spriteWajan[tingkat];
        bingkai.sprite = spriteBingkai[Mathf.Min(tingkat, spriteBingkai.Length - 1)];

        if (goyang > 0f)
        {
            goyang = Mathf.Max(0f, goyang - Time.deltaTime * 5f);
            float s = goyang * goyang * 6f;
            rt.anchoredPosition = posisiAsal + new Vector2(Mathf.Sin(Time.time * 47f), Mathf.Sin(Time.time * 61f)) * s;
        }

        var m = Isi;
        bool main = m != null && !Selesai(m);
        bar.gameObject.SetActive(main);
        minyak.gameObject.SetActive(Berminyak || m != null);   // minyak habis terpakai begitu martabak diangkat
        desis.SetActive(m != null);
        asap.SetActive(m != null && m.TandaGosong > 0);
        DataSuara.AturLoop(this, Suara.DesisWajan, m != null && (Stasiun.I == null || Stasiun.I.DiDapurTelur));
        if (m == null) return;
        m.BisaDiklik(!main && balik == null);   // selama digoreng, klik = balik; sesudah selesai, klik = angkat
        if (!main) return;

        waktu += Time.deltaTime;
        posisi = Mathf.PingPong(waktu / sapuan, 1f);
        penunjuk.anchorMin = new Vector2(posisi, penunjuk.anchorMin.y);
        penunjuk.anchorMax = new Vector2(posisi, penunjuk.anchorMax.y);
        pop = Mathf.Max(0f, pop - Time.deltaTime * 6f);
        penunjuk.localScale = Vector3.one * (1f + 0.3f * pop);

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && (Stasiun.I == null || Stasiun.I.DiDapurTelur)) Tekan();
    }
}
