using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Satu pelanggan di meja depan: datang & menyebut pesanan di balon chat, menunggu dengan indikator kesabaran di atas kepala,
// menerima kotak (ketuk kotak lalu ketuk pelanggan), dinilai skor kepuasan (%) + ekspresi (senang/netral/marah) + membayar ke saldo utama, lalu pergi.
[RequireComponent(typeof(CanvasGroup))]
public class Pelanggan : MonoBehaviour, IPointerClickHandler
{
    public enum Suasana { Tenang, Senang, Kesal }

    [SerializeField] Image tubuh;
    [SerializeField] BalonChat balon;
    RectTransform titikBalon;   // tempat asli balon di tubuh pelanggan; balonnya sendiri dipindah ke lapisan di atas semua pelanggan
    [Tooltip("Ekor balon menunjuk kepala pelanggan; balon selalu di atas kepala, melebar ke arah luar meja.")]
    [SerializeField] Sprite balonEkorKiri, balonEkorKanan, balonEkorTengah;
    [Tooltip("Balon gaya baru: jarak tepi balon dari tengah pelanggan (ke samping) dan tinggi tengah balon dari kaki.")]
    [SerializeField] float jarakBalonSamping = 185f, tinggiBalonSamping = 330f;
    [Tooltip("Ukuran lencana nilai (BAGUS, dll.) saat menempel di tepi balon.")]
    [SerializeField] float ukuranLencanaDiBalon = 130f;
    [Header("Kesabaran")]
    [SerializeField] Image wajahKesabaran;
    [SerializeField] TMP_Text persenKesabaran;
    [SerializeField] Sprite wajahSenang, wajahBiasa, wajahCemas, wajahMarah;
    [Header("Hasil")]
    [SerializeField] Image lencanaGrade;
    [SerializeField] TMP_Text teksBayar;
    [SerializeField] Sprite gradeSempurna, gradeBagus, gradeCukup, gradeGagal;
    [SerializeField, Min(1f)] float framePerDetik = 9f;
    [Tooltip("Di bawah sisa kesabaran ini wajah diam berganti cemberut (frame kesal).")]
    [SerializeField, Range(0f, 1f)] float batasCemberut = 0.25f;

    public Pesanan Pesanan { get; private set; }
    public DataPelanggan Tokoh { get; private set; }
    public Image Tubuh => tubuh;
    public bool Menunggu { get; private set; }
    public float Datang { get; private set; }   // urutan kedatangan
    public int SkorKepuasanTerakhir { get; private set; }
    // Martabaknya sudah dikemas di dapur (kotak menunggu di meja), jadi pesanan berikutnya pindah ke pelanggan lain.
    public bool SudahDibuatkan { get; set; }
    // Tutorial: kesabaran tidak berkurang (santai, nggak usah buru-buru).
    public bool SabarTanpaBatas { get; set; }

    bool disorot;
    Vector3 skalaAsal = Vector3.one;

    // Disorot = pesanan pelanggan ini yang akan dibuat (membesar sedikit).
    public void Sorot(bool ya) => disorot = ya;

    DataPesanan data;
    float sisa, kedipBerikut, kedipSampai, kaliKesabaran = 1f, kesabaranK = 1f;
    EkspresiPelanggan ekspresi;
    Suasana suasana;
    Action<Pelanggan> setelahPergi;
    bool sudahSuaraMarahTunggu;

    const float JedaSapa = 0.25f, JedaSenang = 0.18f;   // lonceng pintu / ka-ching kasir dulu, baru karakter bicara

    static void Bersuara(AudioClip klip, float tunda = 0f, bool sela = true)
    {
        if (klip != null && AudioManager.Instance != null) AudioManager.Instance.PlayVoice(klip, -1f, tunda, sela);
    }

    // ngobrol = mode cerita: obrolan di balon besar (HariGim.Ngobrol, ev = event cerita hari ini) sebelum menyebut pesanan.
    public void Mulai(Pesanan pesanan, DataPesanan d, DataPelanggan tokoh, Action<Pelanggan> setelahPergi, bool ngobrol = false, DataCerita ev = null)
    {
        Pesanan = pesanan;
        Tokoh = tokoh;
        data = d;
        this.setelahPergi = setelahPergi;
        lencanaGrade.gameObject.SetActive(false);
        teksBayar.gameObject.SetActive(false);
        sisa = d.kesabaran;
        kaliKesabaran = DataItemToko.KaliKesabaran;
        if (GameModeManager.IsRushMode) kaliKesabaran /= Mathf.Max(1f, d.KaliKesabaranRush(GameModeManager.HariRush));   // Rush: mood turun lebih cepat, makin cepat tiap hari
        Datang = Time.time;
        Menunggu = true;
        skalaAsal = transform.localScale;
        DataSuara.Putar(Suara.PelangganDatang);
        sudahSuaraMarahTunggu = false;
        // sapaan tidak memotong karakter lain yang sedang bicara (Rush: pelanggan datang beruntun)
        if (Tokoh != null) Bersuara(DataPelanggan.Acak(Tokoh.suaraSapa), JedaSapa, false);
        kedipBerikut = Time.time + UnityEngine.Random.Range(2f, 5f);
        AturBalon();
        PindahBalonKeLapisanAtas();
        ekspresi = GetComponent<EkspresiPelanggan>();
        if (ekspresi == null) ekspresi = gameObject.AddComponent<EkspresiPelanggan>();
        ekspresi.Datang();
        StartCoroutine(Pudar(0f, 1f));
        if (ngobrol && HariGim.I != null)
        {
            Pesanan = null;   // belum memesan: tombol Buat Martabak & pilih pesanan menunggu obrolan selesai
            StartCoroutine(NgobrolLaluPesan(ev, pesanan));
        }
        else Bicara(pesanan.kalimat, Suasana.Tenang);
    }

    IEnumerator NgobrolLaluPesan(DataCerita ev, Pesanan pesanan)
    {
        yield return new WaitForSeconds(0.6f);   // mendarat dulu
        yield return HariGim.I.Ngobrol(this, ev);
        Pesanan = pesanan;
        Bicara(pesanan.kalimat, Suasana.Tenang);
    }

    // Balon digambar di lapisan sendiri tepat di atas wadah slot pelanggan, supaya teksnya tidak tertutup badan
    // pelanggan sebelah (Rush: 2-3 pelanggan, balon melebar ke samping). Posisi, skala & pudar tetap ikut pelanggan.
    void PindahBalonKeLapisanAtas()
    {
        var wadah = transform.parent != null ? transform.parent.parent : null;
        if (wadah == null || wadah.parent == null) return;
        var lapisan = wadah.parent.Find("LapisanBalon");
        if (lapisan == null)
        {
            var l = new GameObject("LapisanBalon", typeof(RectTransform)).GetComponent<RectTransform>();
            l.SetParent(wadah.parent, false);
            l.anchorMin = Vector2.zero;
            l.anchorMax = Vector2.one;
            l.offsetMin = l.offsetMax = Vector2.zero;
            l.SetSiblingIndex(wadah.GetSiblingIndex() + 1);
            lapisan = l;
        }
        var b = (RectTransform)balon.transform;
        titikBalon = new GameObject("TitikBalon", typeof(RectTransform)).GetComponent<RectTransform>();
        titikBalon.SetParent(b.parent, false);
        titikBalon.anchorMin = b.anchorMin;
        titikBalon.anchorMax = b.anchorMax;
        titikBalon.pivot = b.pivot;
        titikBalon.anchoredPosition = b.anchoredPosition;
        titikBalon.sizeDelta = b.sizeDelta;
        b.SetParent(lapisan, true);
        if (b.GetComponent<CanvasGroup>() == null) b.gameObject.AddComponent<CanvasGroup>();
        IkutiTitikBalon();
    }

    void LateUpdate() => IkutiTitikBalon();

    void IkutiTitikBalon()
    {
        if (titikBalon == null || balon == null) return;
        var b = balon.transform;
        b.position = titikBalon.position;
        var induk = b.parent.lossyScale;
        b.localScale = new Vector3(titikBalon.lossyScale.x / induk.x, titikBalon.lossyScale.y / induk.y, 1f);
        var g = GetComponent<CanvasGroup>();
        if (g != null) b.GetComponent<CanvasGroup>().alpha = g.alpha;
    }

    void OnDestroy()
    {
        if (titikBalon != null && balon != null) Destroy(balon.gameObject);   // balon tidak lagi anak pelanggan
    }

    void AturBalon()
    {
        float x = transform.parent is RectTransform slot ? slot.anchoredPosition.x : 0f;
        var r = (RectTransform)balon.transform;
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 1f);
        if (balon.GayaBaru)
        {
            // balon di samping kanan kepala, ekor menunjuk wajah. Pelanggan di slot kanan: balon di kiri
            // (kalau di kanan keluar layar). Diukur dari tepi bawah-tengah tubuh.
            bool diKiri = x > 100f;
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 0f);
            r.pivot = new Vector2(diKiri ? 1f : 0f, 0.5f);
            r.anchoredPosition = new Vector2(diKiri ? -jarakBalonSamping : jarakBalonSamping, tinggiBalonSamping);
            balon.AturEkorSamping(diKiri);
            return;
        }
        var img = balon.GetComponent<Image>();
        if (x < -100f) { img.sprite = balonEkorKanan; r.pivot = new Vector2(1f, 0f); r.anchoredPosition = new Vector2(45f, 90f); }
        else if (x > 100f) { img.sprite = balonEkorKiri; r.pivot = new Vector2(0f, 0f); r.anchoredPosition = new Vector2(-45f, 90f); }
        else { img.sprite = balonEkorTengah; r.pivot = new Vector2(0.5f, 0f); r.anchoredPosition = new Vector2(0f, 90f); }
    }

    // Balon gaya baru: lencana nilai menempel di tepi luar balon (bukan di wajah), ikut muncul & hilang bersama balon.
    void TempelLencanaKeBalon()
    {
        if (!balon.GayaBaru) return;
        var r = lencanaGrade.rectTransform;
        var b = (RectTransform)balon.transform;
        bool keKanan = b.pivot.x < 0.5f;   // balon melebar ke kanan -> lencana di tepi kanan
        r.SetParent(b, false);
        r.anchorMin = r.anchorMax = new Vector2(keKanan ? 1f : 0f, 0.5f);
        r.pivot = new Vector2(0.5f, 0.5f);
        r.sizeDelta = new Vector2(ukuranLencanaDiBalon, ukuranLencanaDiBalon);
        r.anchoredPosition = new Vector2(keKanan ? 40f : -40f, 0f);
        r.localEulerAngles = new Vector3(0f, 0f, keKanan ? -10f : 10f);
        r.SetAsLastSibling();
    }

    public void Bicara(string teks, Suasana s)
    {
        suasana = s;
        // yang sedang bicara digambar paling depan, supaya balonnya tidak tertutup pelanggan sebelahnya
        if (balon.GayaBaru && transform.parent != null) transform.parent.SetAsLastSibling();
        balon.Tampilkan(teks, Tokoh != null ? Tokoh.nama : null);
    }

    void Update()
    {
        PerbaruiWajah();
        if (ekspresi != null) ekspresi.Bicara(balon.Berbicara);
        float skala = disorot && Menunggu ? 1.06f + 0.015f * Mathf.Sin(Time.time * 5f) : 1f;
        transform.localScale = Vector3.Lerp(transform.localScale, skalaAsal * skala, 1f - Mathf.Exp(-12f * Time.deltaTime));
        if (!Menunggu) return;

        if (!SabarTanpaBatas) sisa -= Time.deltaTime / kaliKesabaran;
        float k = Mathf.Clamp01(sisa / data.kesabaran);
        kesabaranK = k;
        ekspresi.Kesabaran(k);
        persenKesabaran.text = Mathf.CeilToInt(k * 100f) + "%";
        wajahKesabaran.sprite = k > 0.6f ? wajahSenang : k > 0.35f ? wajahBiasa : k > 0.15f ? wajahCemas : wajahMarah;
        if (k < 0.15f && sisa > 0f && !sudahSuaraMarahTunggu && Tokoh != null)
        {
            sudahSuaraMarahTunggu = true;   // sekali per pelanggan
            Bersuara(Tokoh.SuaraMarahMenunggu, 0f, false);
        }
        if (sisa <= 0f)
        {
            Menunggu = false;
            Bicara("Kelamaan! Aku pergi aja deh.", Suasana.Kesal);
            ekspresi.Tampilkan(EkspresiPelanggan.Reaksi.Kesal);
            HariGim.Kabur++;
            var pergi = Tokoh != null ? Tokoh.SuaraPergi : null;
            if (pergi != null) Bersuara(pergi);
            else DataSuara.Putar(Suara.PelangganKabur);   // generik hanya bila karakter belum punya suara
            if (GameModeManager.IsRushMode)
            {
                int denda = Denda();
                TampilUang(-denda, "");
                PesanDapur.Tampil($"Pelanggan kabur! Denda Rp {HudUang.FormatAngka(denda)}");
            }
            else PesanDapur.Tampil("Pelanggan pergi, kelamaan menunggu");
            StartCoroutine(Pergi(0.5f));
        }
    }

    // Saat bicara: mulut bergantian sesuai frame suasana (Senang, Tenang/Netral, atau Kesal/Marah).
    // Saat diam: frame pertama suasana + kedip. Menunggu terlalu lama = cemberut; setelah reaksi
    // senang matanya terpejam bahagia, setelah reaksi kesal terpejam "hmph" (bila frame-nya ada).
    void PerbaruiWajah()
    {
        bool cemberut = Menunggu && suasana == Suasana.Tenang && kesabaranK < batasCemberut && Tokoh.kesal.Length > 0;
        var s = cemberut ? Suasana.Kesal : suasana;
        var mulut = s == Suasana.Senang ? Tokoh.senang : s == Suasana.Kesal ? Tokoh.kesal : Tokoh.tenang;
        if (balon.Berbicara)
        {
            int n = Mathf.FloorToInt(Time.time * framePerDetik);
            int siklus = Mathf.Max(1, mulut.Length * 2 - 2);
            int i = n % siklus;
            tubuh.sprite = mulut[i < mulut.Length ? i : siklus - i];
            return;
        }
        var pejam = s == Suasana.Senang ? Tokoh.kedipSenang : s == Suasana.Kesal ? Tokoh.kedipKesal : Tokoh.kedip;
        if (!Menunggu && s != Suasana.Tenang && pejam != null) { tubuh.sprite = pejam; return; }   // ekspresi akhir ditahan
        if (pejam != null)
        {
            if (Time.time >= kedipBerikut) { kedipSampai = Time.time + 0.12f; kedipBerikut = Time.time + UnityEngine.Random.Range(2.5f, 5.5f); }
            if (Time.time < kedipSampai) { tubuh.sprite = pejam; return; }
        }
        tubuh.sprite = mulut[0];
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left || !Menunggu || Pesanan == null) return;
        var kotak = KotakDiMeja.I;
        if (kotak == null || !kotak.Dipilih)
        {
            // tanpa kotak dipilih: ketuk = pilih pesanan pelanggan ini untuk dibuat dulu
            if (AntreanPelanggan.I != null && AntreanPelanggan.I.Pilih(this))
            {
                DataSuara.Putar(Suara.AmbilBahan);
                PesanDapur.Tampil($"Pesanan {Tokoh.nama} dibuat dulu");
            }
            else PesanDapur.Tampil(KotakSiap.Daftar.Count > 0 ? "Ketuk kotak martabak dulu" : "Martabaknya belum dibuat");
            return;
        }
        Terima(kotak.Ambil());
    }

    public void Terima(KotakSiap.Martabak m) => Layani(m, false);

    // Panel developer: pesanan langsung selesai dengan nilai sempurna, tanpa kotak (bayaran & reaksi seperti biasa).
    public void DevSelesaikan()
    {
        if (Menunggu && Pesanan != null) Layani(null, true);
    }

    void Layani(KotakSiap.Martabak m, bool sempurna)
    {
        Menunggu = false;
        string alasan = "";
        float nilai = sempurna ? 1f : Pesanan.Nilai(m, out alasan);
        int skorPersen = Mathf.RoundToInt(Mathf.Clamp01(nilai) * 100f);
        SkorKepuasanTerakhir = skorPersen;

        var grade = Pesanan.GradeDari(nilai);
        if (GameModeManager.IsRushMode && Gosong(m)) grade = Grade.Gagal;   // Rush: gosong selalu dianggap salah
        int bayar;
        HariGim.Dilayani++;
        if (grade != Grade.Gagal)
        {
            DataTugas.Catat(SyaratTugas.LayaniPelanggan);
            DataTugas.Catat(Pesanan.jenis == JenisMartabak.Manis ? SyaratTugas.MartabakManis : SyaratTugas.MartabakTelur);
            if (grade == Grade.Sempurna) DataTugas.Catat(SyaratTugas.Sempurna);
        }
        if (GameModeManager.IsRushMode)
        {
            // Rush: sesuai = harga x kaliBayarRush, kurang sesuai = bayaran rendah, salah/gosong = denda (saldo minimal 0)
            if (grade <= Grade.Bagus) bayar = Mathf.RoundToInt(Pesanan.harga * data.kaliBayarRush);
            else if (grade == Grade.Cukup) bayar = Mathf.RoundToInt(Pesanan.harga * data.kaliBayarRendahRush);
            else bayar = -Denda();
            if (bayar > 0) { DataPemain.TambahUang(bayar); HariGim.Pendapatan += bayar; DataTugas.Catat(SyaratTugas.Pendapatan, bayar); }
            SuaraBayar(grade);
        }
        else
        {
            bayar = Mathf.RoundToInt(Pesanan.harga * Pesanan.FaktorBayar(grade));
            if (grade <= Grade.Bagus) bayar += Mathf.RoundToInt(data.tipMaks * Mathf.Clamp01(sisa / data.kesabaran) / 500f) * 500 + Pesanan.bonusTema;
            if (bayar > 0) DataPemain.TambahUang(bayar);
            SuaraBayar(grade);
            HariGim.Pendapatan += bayar;
            DataTugas.Catat(SyaratTugas.Pendapatan, bayar);
        }

        // Tampilkan skor kepuasan (%) dan ikon ekspresi di atas kepala pelanggan
        if (persenKesabaran != null) persenKesabaran.text = skorPersen + "%";
        if (wajahKesabaran != null)
        {
            wajahKesabaran.sprite = grade <= Grade.Bagus ? wajahSenang
                : grade == Grade.Cukup ? wajahBiasa
                : wajahMarah;
        }

        lencanaGrade.sprite = grade == Grade.Sempurna ? gradeSempurna : grade == Grade.Bagus ? gradeBagus : grade == Grade.Cukup ? gradeCukup : gradeGagal;
        lencanaGrade.gameObject.SetActive(true);
        TempelLencanaKeBalon();
        if (GameModeManager.IsRushMode) TampilUang(bayar, grade <= Grade.Bagus ? $" ({data.kaliBayarRush:0.#}x!)" : $" ({skorPersen}%)");
        else
        {
            teksBayar.text = bayar > 0 ? $"+Rp {HudUang.FormatAngka(bayar)} ({skorPersen}%)" : $"Tidak dibayar ({skorPersen}%)";
            teksBayar.gameObject.SetActive(true);
        }

        // Ekspresi karakter: Senang (Sempurna/Bagus), Tenang/Netral (Cukup), Kesal/Marah (Gagal)
        Suasana raut = grade <= Grade.Bagus ? Suasana.Senang
            : grade == Grade.Cukup ? Suasana.Tenang
            : Suasana.Kesal;
        Bicara(Pesanan.Reaksi(grade), raut);
        ekspresi.Tampilkan(grade == Grade.Sempurna ? EkspresiPelanggan.Reaksi.Puas
            : grade == Grade.Bagus ? EkspresiPelanggan.Reaksi.Senang
            : grade == Grade.Cukup ? EkspresiPelanggan.Reaksi.Netral
            : EkspresiPelanggan.Reaksi.Kesal);

        if (!string.IsNullOrEmpty(alasan)) PesanDapur.Tampil($"{alasan} (Kepuasan {skorPersen}%)");
        else PesanDapur.Tampil($"Pesanan pas! Kepuasan {skorPersen}%");

        StartCoroutine(Pergi(1.2f));
    }

    // Kasir + suara karakter tanpa bertumpuk: Sempurna/Bagus = ka-ching lalu sorak senang;
    // Cukup = ka-ching lalu suara kecewa; Gagal = suara kecewa karakter (SFX PelangganKecewa generik hanya cadangan).
    void SuaraBayar(Grade grade)
    {
        var kecewa = Tokoh != null ? DataPelanggan.Acak(Tokoh.suaraKecewa) : null;
        if (grade == Grade.Gagal)
        {
            if (kecewa != null) Bersuara(kecewa);
            else DataSuara.Putar(Suara.PelangganKecewa);
            return;
        }
        DataSuara.Putar(Suara.Bayar);
        if (grade <= Grade.Bagus) Bersuara(Tokoh != null ? DataPelanggan.Acak(Tokoh.suaraSenang) : null, JedaSenang);
        else Bersuara(kecewa, JedaSenang);
    }

    // ===== Mode Rush =====

    static bool Gosong(KotakSiap.Martabak m) => m != null &&
        (m.jenis == JenisMartabak.Manis ? m.kematanganManis == TahapKematangan.Gosong : m.kematangan == Kematangan.Gosong);

    // Denda dipotong dari saldo (DataPemain menjaga saldo minimal 0); yang benar-benar terpotong dicatat di pendapatan hari.
    int Denda()
    {
        int denda = Mathf.Min(data.DendaRush(Pesanan.harga), DataPemain.Uang);
        if (denda > 0) DataPemain.TambahUang(-denda);
        HariGim.Pendapatan -= denda;
        return denda;
    }

    // Teks melayang di atas pelanggan: hijau "+Rp ... (2x!)", merah "-Rp ...".
    void TampilUang(int jumlah, string akhiran)
    {
        if (teksBayar == null) return;
        teksBayar.text = jumlah > 0 ? $"+Rp {HudUang.FormatAngka(jumlah)}{akhiran}"
                       : jumlah < 0 ? $"-Rp {HudUang.FormatAngka(-jumlah)}"
                       : $"Tidak dibayar{akhiran}";
        teksBayar.color = jumlah > 0 ? new Color(0.2f, 0.75f, 0.25f) : jumlah < 0 ? new Color(0.9f, 0.2f, 0.15f) : Color.white;
        teksBayar.gameObject.SetActive(true);
        StartCoroutine(Melayang(teksBayar.rectTransform));
    }

    IEnumerator Melayang(RectTransform r)
    {
        Vector2 awal = r.anchoredPosition;
        for (float t = 0f; t < 0.8f && r != null; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / 0.8f);
            r.anchoredPosition = awal + Vector2.up * 40f * k;
            r.localScale = Vector3.one * (1f + 0.25f * Mathf.Sin(Mathf.Min(1f, t / 0.25f) * Mathf.PI));
            yield return null;
        }
        if (r != null) { r.anchoredPosition = awal + Vector2.up * 40f; r.localScale = Vector3.one; }
    }

    IEnumerator Pergi(float tunda)
    {
        while (balon.Berbicara) yield return null;
        yield return new WaitForSeconds(tunda);
        yield return Pudar(1f, 0f);
        setelahPergi?.Invoke(this);
        Destroy(gameObject);
    }

    IEnumerator Pudar(float dari, float ke)
    {
        var g = GetComponent<CanvasGroup>();
        for (float t = 0f; t < 0.4f; t += Time.deltaTime)
        {
            g.alpha = Mathf.Lerp(dari, ke, t / 0.4f);
            yield return null;
        }
        g.alpha = ke;
    }
}
