using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Satu pelanggan di meja depan: datang & menyebut pesanan di balon chat, menunggu dengan indikator kesabaran di atas kepala,
// menerima kotak (ketuk kotak lalu ketuk pelanggan), dinilai & membayar, lalu pergi. Kesabaran habis = pergi tanpa membayar.
[RequireComponent(typeof(CanvasGroup))]
public class Pelanggan : MonoBehaviour, IPointerClickHandler
{
    public enum Suasana { Tenang, Senang, Kesal }

    [SerializeField] Image tubuh;
    [SerializeField] BalonChat balon;
    [Tooltip("Ekor balon menunjuk kepala pelanggan; balon selalu di atas kepala, melebar ke arah luar meja.")]
    [SerializeField] Sprite balonEkorKiri, balonEkorKanan, balonEkorTengah;
    [Header("Kesabaran")]
    [SerializeField] Image wajahKesabaran;
    [SerializeField] TMP_Text persenKesabaran;
    [SerializeField] Sprite wajahSenang, wajahBiasa, wajahCemas, wajahMarah;
    [Header("Hasil")]
    [SerializeField] Image lencanaGrade;
    [SerializeField] TMP_Text teksBayar;
    [SerializeField] Sprite gradeSempurna, gradeBagus, gradeCukup, gradeGagal;
    [SerializeField, Min(1f)] float framePerDetik = 9f;

    public Pesanan Pesanan { get; private set; }
    public DataPelanggan Tokoh { get; private set; }
    public bool Menunggu { get; private set; }
    public float Datang { get; private set; }   // urutan kedatangan

    DataPesanan data;
    float sisa, kedipBerikut, kedipSampai;
    Suasana suasana;
    Action<Pelanggan> setelahPergi;

    public void Mulai(Pesanan pesanan, DataPesanan d, DataPelanggan tokoh, Action<Pelanggan> setelahPergi)
    {
        Pesanan = pesanan;
        Tokoh = tokoh;
        data = d;
        this.setelahPergi = setelahPergi;
        lencanaGrade.gameObject.SetActive(false);
        teksBayar.gameObject.SetActive(false);
        sisa = d.kesabaran;
        Datang = Time.time;
        Menunggu = true;
        kedipBerikut = Time.time + UnityEngine.Random.Range(2f, 5f);
        AturBalon();
        StartCoroutine(Pudar(0f, 1f));
        Bicara(pesanan.kalimat, Suasana.Tenang);
    }

    // Balon di atas kepala, melebar ke arah luar meja supaya 3 balon tidak saling menimpa wajah pelanggan lain:
    // pelanggan kiri = balon ke kiri (ekor kanan-bawah di atas kepalanya), kanan = sebaliknya, tengah = ekor tengah.
    void AturBalon()
    {
        float x = transform.parent is RectTransform slot ? slot.anchoredPosition.x : 0f;
        var r = (RectTransform)balon.transform;
        var img = balon.GetComponent<Image>();
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 1f);
        if (x < -100f) { img.sprite = balonEkorKanan; r.pivot = new Vector2(1f, 0f); r.anchoredPosition = new Vector2(45f, 90f); }
        else if (x > 100f) { img.sprite = balonEkorKiri; r.pivot = new Vector2(0f, 0f); r.anchoredPosition = new Vector2(-45f, 90f); }
        else { img.sprite = balonEkorTengah; r.pivot = new Vector2(0.5f, 0f); r.anchoredPosition = new Vector2(0f, 90f); }
    }

    public void Bicara(string teks, Suasana s)
    {
        suasana = s;
        balon.Tampilkan(teks);
    }

    void Update()
    {
        PerbaruiWajah();
        if (!Menunggu) return;

        sisa -= Time.deltaTime;
        float k = Mathf.Clamp01(sisa / data.kesabaran);
        persenKesabaran.text = Mathf.CeilToInt(k * 100f) + "%";
        wajahKesabaran.sprite = k > 0.6f ? wajahSenang : k > 0.35f ? wajahBiasa : k > 0.15f ? wajahCemas : wajahMarah;
        if (sisa <= 0f)
        {
            Menunggu = false;
            Bicara("Kelamaan! Aku pergi aja deh.", Suasana.Kesal);
            PesanDapur.Tampil("Pelanggan pergi, kelamaan menunggu");
            StartCoroutine(Pergi(0.5f));
        }
    }

    // Saat bicara: mulut bergantian sesuai frame suasana. Saat diam: mulut tertutup, sesekali berkedip (hanya suasana tenang).
    void PerbaruiWajah()
    {
        var mulut = suasana == Suasana.Senang ? Tokoh.senang : suasana == Suasana.Kesal ? Tokoh.kesal : Tokoh.tenang;
        if (balon.Berbicara)
        {
            int n = Mathf.FloorToInt(Time.time * framePerDetik);
            // tutup -> setengah -> lebar -> setengah ... (bolak-balik supaya halus)
            int siklus = Mathf.Max(1, mulut.Length * 2 - 2);
            int i = n % siklus;
            tubuh.sprite = mulut[i < mulut.Length ? i : siklus - i];
            return;
        }
        if (suasana == Suasana.Tenang && Tokoh.kedip != null)
        {
            if (Time.time >= kedipBerikut) { kedipSampai = Time.time + 0.12f; kedipBerikut = Time.time + UnityEngine.Random.Range(2.5f, 5.5f); }
            if (Time.time < kedipSampai) { tubuh.sprite = Tokoh.kedip; return; }
        }
        tubuh.sprite = mulut[0];
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left || !Menunggu) return;
        var kotak = KotakDiMeja.I;
        if (kotak == null || !kotak.Dipilih)
        {
            PesanDapur.Tampil(KotakSiap.Daftar.Count > 0 ? "Ketuk kotak martabak dulu" : "Martabaknya belum dibuat");
            return;
        }
        Terima(KotakSiap.Daftar[0]);
        KotakSiap.Daftar.RemoveAt(0);
        kotak.Pilih(false);
    }

    void Terima(KotakSiap.Martabak m)
    {
        Menunggu = false;
        float nilai = Pesanan.Nilai(m, out string alasan);
        var grade = Pesanan.GradeDari(nilai);
        int bayar = Mathf.RoundToInt(Pesanan.harga * Pesanan.FaktorBayar(grade));
        if (grade <= Grade.Bagus) bayar += Mathf.RoundToInt(data.tipMaks * Mathf.Clamp01(sisa / data.kesabaran) / 500f) * 500;   // tip dibulatkan ke Rp 500
        if (bayar > 0) DataPemain.TambahUang(bayar);

        lencanaGrade.sprite = grade == Grade.Sempurna ? gradeSempurna : grade == Grade.Bagus ? gradeBagus : grade == Grade.Cukup ? gradeCukup : gradeGagal;
        lencanaGrade.gameObject.SetActive(true);
        teksBayar.text = bayar > 0 ? "+Rp " + HudUang.FormatAngka(bayar) : "Tidak dibayar";
        teksBayar.gameObject.SetActive(true);
        Bicara(Pesanan.Reaksi(grade), grade <= Grade.Bagus ? Suasana.Senang : Suasana.Kesal);
        if (alasan != "") PesanDapur.Tampil(alasan);
        StartCoroutine(Pergi(1.2f));
    }

    // Pergi setelah selesai bicara (balon diketuk mempercepat), lalu memudar.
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
