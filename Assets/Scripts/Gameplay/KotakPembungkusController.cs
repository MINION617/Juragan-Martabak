using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Mekanik Kotak Pembungkus (Packaging) di sisi kiri meja kerja:
/// Menerima martabak yang di-drag masuk ke dalam kotak, menyesuaikan posisi & skalanya agar pas di alas kotak,
/// memutar animasi penutupan kotak (kotak_sheet_transparan 0..7 hingga tertutup berlogo Juragan Martabak),
/// menyimpan hasil ke KotakSiap & otomatis mengembalikan tampilan ke Meja Depan (kasir),
/// lalu me-reset kotak & meja kerja untuk pesanan berikutnya.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(Image))]
public class KotakPembungkusController : MonoBehaviour
{
    public static KotakPembungkusController Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic() => Instance = null;

    public event Action<RingkasanMartabakDikemas> EventPesananDikemas;

    [Header("Sprite Kotak Terbuka & Animasi Tutup")]
    [SerializeField] private Sprite spriteKotakTerbuka;
    [SerializeField] private Sprite[] framesTutupKotak;

    [Header("Penyesuaian Martabak di Dalam Kotak")]
    [SerializeField] private Vector2 offsetAlasDalamKotak = new Vector2(0f, -64f);
    [SerializeField] private Vector2 ukuranMartabakDalamKotak = new Vector2(215f, 165f);
    [Tooltip("Lebar martabak TERLIPAT di dalam kotak. Lipatan hanya setengah lingkaran, jadi diskalakan menurut bentuk lipatnya supaya tidak tampak kecil.")]
    [SerializeField] private float lebarLipatanDalamKotak = 250f;
    [SerializeField, Min(0.1f)] private float durasiMasukKotak = 0.28f;
    [SerializeField, Min(4f)] private float fpsTutupKotak = 14f;
    [SerializeField, Min(0.2f)] private float jedaTampilKotakTertutup = 0.35f;

    [Header("Event Penyelesaian Pesanan")]
    public UnityEvent<RingkasanMartabakDikemas> onMartabakSelesaiDikemas;

    private RectTransform rectTransform;
    private Image gambarKotak;
    private Camera canvasCamera;
    private Vector2 ukuranKotakAwal;
    private Vector2 posisiKotakAwal;
    private Vector3 skalaKotakAwal;
    private bool sedangMengemas;

    public bool SiapMenerimaMartabak => !sedangMengemas;

    private void Awake()
    {
        Instance = this;
        rectTransform = GetComponent<RectTransform>();
        gambarKotak = GetComponent<Image>();
        if (gambarKotak != null)
        {
            gambarKotak.raycastTarget = true;
            if (spriteKotakTerbuka == null) spriteKotakTerbuka = gambarKotak.sprite;
        }

        ukuranKotakAwal = rectTransform.sizeDelta;
        posisiKotakAwal = rectTransform.anchoredPosition;
        skalaKotakAwal = rectTransform.localScale;

        var c = GetComponentInParent<Canvas>();
        if (c != null)
        {
            var root = c.rootCanvas;
            canvasCamera = root.renderMode == RenderMode.ScreenSpaceOverlay ? null : root.worldCamera;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public bool ApakahDiAtasKotak(Vector2 screenPos)
    {
        if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
        return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, screenPos, canvasCamera);
    }

    public bool KemasMartabak(MartabakSurface martabak)
    {
        if (sedangMengemas || martabak == null) return false;
        if (martabak.Tahap != TahapKematangan.Matang && martabak.Tahap != TahapKematangan.Gosong) return false;

        StartCoroutine(SekuensKemasMartabak(martabak));
        return true;
    }

    private IEnumerator SekuensKemasMartabak(MartabakSurface martabak)
    {
        DataSuara.Putar(Suara.KotakTutup);
        sedangMengemas = true;
        if (ToppingPrepManager.Instance != null)
        {
            ToppingPrepManager.Instance.LepasTopping();
        }

        // Salin data pesanan sebelum dikemas
        var ringkasan = new RingkasanMartabakDikemas
        {
            tahapKematangan = martabak.Tahap,
            jumlahPotongan = martabak.JumlahPotongan,
            sudahDipotong = martabak.SudahDipotong,
            sudahDilipat = martabak.SudahDilipat,
            rataAdonan = martabak.RataAdonan,
            nilaiGula = martabak.NilaiGula,
            gulaTerlambat = martabak.GulaTerlambat,
            tandaGosong = martabak.TandaGosong,
            rataMentega = martabak.RataMentega,
            daftarTopping = new List<DataToppingMartabak>()
        };
        for (int i = 0; i < martabak.DaftarTopping.Count; i++)
        {
            var item = martabak.DaftarTopping[i];
            if (item != null) ringkasan.daftarTopping.Add(new DataToppingMartabak(item.jenis, item.jumlah));
        }

        // 1. Masukkan martabak ke dalam alas Kotak Pembungkus & sesuaikan posisi/skalanya
        martabak.TandaiMasukKotak(rectTransform);
        var martabakRt = martabak.GetComponent<RectTransform>();
        Vector2 posMulai = martabakRt.anchoredPosition;
        Vector3 skalaMulai = martabakRt.localScale;
        // Diperkecil lewat skala (bukan sizeDelta) supaya topping, kerak & garis potong ikut mengecil bersama martabak.
        Vector2 ukuran = martabakRt.rect.size;
        float k = Mathf.Min(ukuranMartabakDalamKotak.x / Mathf.Max(1f, ukuran.x), ukuranMartabakDalamKotak.y / Mathf.Max(1f, ukuran.y));
        Vector2 posAkhir = offsetAlasDalamKotak;
        if (martabak.SudahDilipat)
        {
            // isi lipatan ada di belahan bawah rect (y -h/2..0): skala menurut setengah tinggi lalu digeser ke tengah alas
            k = Mathf.Min(lebarLipatanDalamKotak / Mathf.Max(1f, ukuran.x), ukuranMartabakDalamKotak.y / Mathf.Max(1f, ukuran.y * 0.5f));
            posAkhir += new Vector2(0f, ukuran.y * 0.25f * k);
        }
        Vector3 skalaAkhir = Vector3.one * k;

        float t = 0f;
        while (t < durasiMasukKotak)
        {
            t += Time.deltaTime;
            float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / durasiMasukKotak));
            martabakRt.anchoredPosition = Vector2.Lerp(posMulai, posAkhir, u);
            martabakRt.localScale = Vector3.Lerp(skalaMulai, skalaAkhir, u);
            yield return null;
        }
        martabakRt.anchoredPosition = posAkhir;
        martabakRt.localScale = skalaAkhir;

        yield return new WaitForSeconds(0.10f);

        // 2. Jalankan animasi penutupan kotak (menggunakan frame kotak_sheet_transparan 0..7 jika tersedia)
        if (framesTutupKotak != null && framesTutupKotak.Length > 0)
        {
            gambarKotak.preserveAspect = true;
            float durasiPerFrame = 1f / Mathf.Max(1f, fpsTutupKotak);
            for (int i = 0; i < framesTutupKotak.Length; i++)
            {
                if (framesTutupKotak[i] != null)
                {
                    gambarKotak.sprite = framesTutupKotak[i];
                }
                if (i >= framesTutupKotak.Length / 2 && martabak != null && martabak.gameObject.activeSelf)
                {
                    martabak.gameObject.SetActive(false);
                }
                yield return new WaitForSeconds(durasiPerFrame);
            }
        }
        else if (martabak != null)
        {
            martabak.gameObject.SetActive(false);
        }

        if (martabak != null)
        {
            Destroy(martabak.gameObject);
        }

        // Efek pop kecil saat kotak tertutup rapat
        t = 0f;
        while (t < 0.14f)
        {
            t += Time.deltaTime;
            float s = 1f + Mathf.Sin((t / 0.14f) * Mathf.PI) * 0.08f;
            rectTransform.localScale = skalaKotakAwal * s;
            yield return null;
        }
        rectTransform.localScale = skalaKotakAwal;

        // 3. Simpan kotak siap ke meja depan & panggil event penyelesaian pesanan
        KotakSiap.TambahManis(ringkasan);
        onMartabakSelesaiDikemas?.Invoke(ringkasan);
        EventPesananDikemas?.Invoke(ringkasan);

        yield return new WaitForSeconds(jedaTampilKotakTertutup);

        // 4. Animasi kotak terangkat ke atas keluar layar lalu pindah otomatis ke Meja Depan (kasir)
        var cg = GetComponent<CanvasGroup>();
        if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();

        t = 0f;
        float durasiAntar = 0.40f;
        Vector2 akhirAtas = posisiKotakAwal + Vector2.up * 1200f;
        while (t < durasiAntar)
        {
            t += Time.deltaTime;
            float u = Mathf.Clamp01(t / durasiAntar);
            rectTransform.anchoredPosition = Vector2.LerpUnclamped(posisiKotakAwal, akhirAtas, u * u);
            yield return null;
        }

        if (Stasiun.I != null)
        {
            Stasiun.I.KeMeja();
        }

        // Reset kotak terbuka baru di tempat semula untuk pesanan berikutnya
        rectTransform.anchoredPosition = posisiKotakAwal;
        gambarKotak.preserveAspect = false;
        if (spriteKotakTerbuka != null) gambarKotak.sprite = spriteKotakTerbuka;
        rectTransform.sizeDelta = ukuranKotakAwal;
        rectTransform.localScale = skalaKotakAwal;
        cg.alpha = 1f;
        sedangMengemas = false;
    }
}
