using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Gerak & simbol ekspresi pelanggan (di atas frame wajah dari DataPelanggan):
// - napas pelan saat diam, memantul kecil saat bicara, melompat masuk saat datang;
// - reaksi: senang = lompat 2x + kilau (Sempurna = hati), kesal = geleng/goyang + urat marah + uap, netral = angguk;
// - kesabaran menipis: tetes keringat (< batasCemas), lalu urat marah berdenyut + goyang berkala (< batasMarah).
// Simbol dibuat saat jalan sebagai anak Tubuh, jadi ikut bergerak bersama badan.
public class EkspresiPelanggan : MonoBehaviour
{
    public enum Reaksi { Netral, Senang, Puas, Kesal }

    [SerializeField] RectTransform tubuh;
    [Header("Simbol (stiker)")]
    [SerializeField] Sprite kilau;
    [SerializeField] Sprite hati, keringat, marah, uap;
    [SerializeField, Min(10f)] float ukuranSimbol = 92f;
    [Tooltip("Letak simbol dalam kotak Tubuh (0..1). Kepala tokoh kira-kira di x 0.2-0.85, y 0.45-0.95.")]
    [SerializeField] Vector2 posisiPipi = new Vector2(0.86f, 0.70f), posisiDahi = new Vector2(0.80f, 0.88f), posisiAtas = new Vector2(0.18f, 0.86f);
    [Header("Kesabaran")]
    [SerializeField, Range(0f, 1f)] float batasCemas = 0.35f;
    [SerializeField, Range(0f, 1f)] float batasMarah = 0.15f;

    Vector2 posAwal;
    Vector2 lompat;          // geser tambahan (lompat / goyang)
    Vector2 squash = Vector2.one;
    float waktuAcak;
    bool bicara, menunggu = true;
    float kesabaran = 1f, goyangBerikut;
    Image ikonKeringat, ikonMarahTunggu;
    Coroutine gerak;

    void Awake()
    {
        if (tubuh == null) tubuh = transform.Find("Tubuh") as RectTransform;
        posAwal = tubuh.anchoredPosition;
        waktuAcak = Random.Range(0f, 10f);
    }

    public void Bicara(bool ya) => bicara = ya;

    // Dipanggil tiap frame selama menunggu; k = sisa kesabaran 0..1.
    public void Kesabaran(float k)
    {
        kesabaran = k;
        if (!menunggu) return;
        AturMenetap(ref ikonKeringat, keringat, k < batasCemas, posisiPipi, true);
        AturMenetap(ref ikonMarahTunggu, marah, k < batasMarah, posisiDahi);
        if (k < batasMarah && Time.time >= goyangBerikut && gerak == null)
        {
            goyangBerikut = Time.time + Random.Range(1.4f, 2.2f);
            gerak = StartCoroutine(Goyang(0.35f, 7f));
        }
    }

    public void Datang()
    {
        Mainkan(Masuk());
    }

    // Reaksi setelah menerima martabak / kabur. Simbol tunggu dihapus.
    public void Tampilkan(Reaksi r)
    {
        menunggu = false;
        AturMenetap(ref ikonKeringat, null, false, default);
        AturMenetap(ref ikonMarahTunggu, null, false, default);
        switch (r)
        {
            case Reaksi.Puas:
                Mainkan(Lompat(2, 34f));
                StartCoroutine(Simbol(hati, posisiDahi, 1.6f, 1.15f));
                StartCoroutine(Simbol(kilau, posisiAtas, 1.4f, 0.9f, 0.15f));
                break;
            case Reaksi.Senang:
                Mainkan(Lompat(2, 24f));
                StartCoroutine(Simbol(kilau, posisiDahi, 1.4f, 1f));
                break;
            case Reaksi.Kesal:
                Mainkan(Goyang(0.6f, 12f));
                StartCoroutine(Simbol(marah, posisiDahi, 1.6f, 1.05f));
                StartCoroutine(Simbol(uap, posisiAtas, 1.2f, 0.9f, 0.2f, true));
                break;
            default:
                Mainkan(Angguk());
                break;
        }
    }

    void Mainkan(IEnumerator c)
    {
        if (gerak != null) StopCoroutine(gerak);
        lompat = Vector2.zero; squash = Vector2.one;
        gerak = StartCoroutine(Bungkus(c));
    }

    IEnumerator Bungkus(IEnumerator c) { yield return c; gerak = null; }

    void LateUpdate()
    {
        float t = Time.time + waktuAcak;
        // napas: sedikit memanjang/memendek; saat bicara memantul kecil mengikuti mulut
        float napas = bicara ? 0.018f * Mathf.Abs(Mathf.Sin(t * 9f)) : 0.010f * Mathf.Sin(t * 2.2f);
        if (kesabaran < batasCemas && menunggu && !bicara) napas = 0.006f * Mathf.Sin(t * 5f);   // napas cepat saat cemas
        var sk = new Vector2(squash.x * (1f - napas * 0.5f), squash.y * (1f + napas));
        tubuh.localScale = new Vector3(sk.x, sk.y, 1f);
        // jaga kaki tetap di tempat: geser sebesar perubahan tinggi di bawah pivot
        float bawah = tubuh.rect.height * tubuh.pivot.y * (1f - sk.y);
        tubuh.anchoredPosition = posAwal + lompat + Vector2.down * bawah;
    }

    // ===== Gerak =====

    IEnumerator Masuk()
    {
        // turun dari atas lalu mendarat dengan squash
        for (float t = 0f; t < 0.28f; t += Time.deltaTime)
        {
            float k = t / 0.28f;
            lompat = Vector2.up * 70f * (1f - k * k);
            squash = new Vector2(0.94f, 1.07f);
            yield return null;
        }
        yield return Pantul(0.22f, 0.12f);
    }

    IEnumerator Lompat(int kali, float tinggi)
    {
        for (int i = 0; i < kali; i++)
        {
            yield return Pantul(0.08f, 0.06f);   // ancang-ancang
            for (float t = 0f; t < 0.3f; t += Time.deltaTime)
            {
                float k = t / 0.3f;
                lompat = Vector2.up * tinggi * 4f * k * (1f - k);
                squash = new Vector2(0.95f, 1.06f);
                yield return null;
            }
            lompat = Vector2.zero;
            yield return Pantul(0.14f, 0.08f);
        }
    }

    // squash saat mendarat lalu kembali normal
    IEnumerator Pantul(float lama, float kuat)
    {
        for (float t = 0f; t < lama; t += Time.deltaTime)
        {
            float k = Mathf.Sin(t / lama * Mathf.PI);
            squash = new Vector2(1f + kuat * k, 1f - kuat * k);
            lompat = Vector2.zero;
            yield return null;
        }
        squash = Vector2.one;
    }

    IEnumerator Goyang(float lama, float kuat)
    {
        for (float t = 0f; t < lama; t += Time.deltaTime)
        {
            float redam = 1f - t / lama;
            lompat = Vector2.right * Mathf.Sin(t * 55f) * kuat * redam;
            yield return null;
        }
        lompat = Vector2.zero;
        gerak = null;
    }

    IEnumerator Angguk()
    {
        yield return Pantul(0.18f, 0.05f);
        yield return Pantul(0.18f, 0.04f);
    }

    // ===== Simbol =====

    Image BuatSimbol(Sprite s, Vector2 posisi, float skala)
    {
        var go = new GameObject("Simbol_" + s.name, typeof(RectTransform), typeof(Image));
        var r = (RectTransform)go.transform;
        r.SetParent(tubuh, false);
        r.anchorMin = r.anchorMax = posisi;
        r.sizeDelta = Vector2.one * ukuranSimbol * skala;
        var img = go.GetComponent<Image>();
        img.sprite = s;
        img.raycastTarget = false;
        img.preserveAspect = true;
        return img;
    }

    // Muncul membal, mengambang sebentar, lalu pudar. naik = melayang ke atas (uap).
    IEnumerator Simbol(Sprite s, Vector2 posisi, float lama, float skala, float tunda = 0f, bool naik = false)
    {
        if (s == null) yield break;
        if (tunda > 0f) yield return new WaitForSeconds(tunda);
        var img = BuatSimbol(s, posisi, skala);
        var r = img.rectTransform;
        for (float t = 0f; t < lama && img != null; t += Time.deltaTime)
        {
            float pop = KeluarMembal(Mathf.Clamp01(t / 0.25f));
            float sisa = lama - t;
            r.localScale = Vector3.one * pop * (1f + 0.06f * Mathf.Sin(t * 10f));
            r.anchoredPosition = naik ? Vector2.up * 60f * (t / lama) : Vector2.up * 5f * Mathf.Sin(t * 6f);
            img.color = new Color(1f, 1f, 1f, Mathf.Clamp01(sisa / 0.3f));
            yield return null;
        }
        if (img != null) Destroy(img.gameObject);
    }

    // ease-out-back: lewat sedikit dari 1 lalu kembali (efek "pop")
    static float KeluarMembal(float k)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(k - 1f, 3f) + c1 * Mathf.Pow(k - 1f, 2f);
    }

    // Simbol yang menetap selama kondisi berlaku (keringat / marah saat menunggu): muncul membal lalu berdenyut.
    void AturMenetap(ref Image ikon, Sprite s, bool tampil, Vector2 posisi, bool meluncur = false)
    {
        if (tampil && s != null)
        {
            if (ikon == null) { ikon = BuatSimbol(s, posisi, 0.85f); ikon.rectTransform.localScale = Vector3.zero; }
            var r = ikon.rectTransform;
            float t = Time.time + waktuAcak;
            float target = 1f + 0.08f * Mathf.Sin(t * 7f);
            r.localScale = Vector3.one * Mathf.MoveTowards(r.localScale.x, target, Time.deltaTime * 6f);
            if (meluncur) r.anchoredPosition = Vector2.down * 10f * Mathf.Repeat(t * 0.8f, 1f);   // tetes keringat meluncur pelan
        }
        else if (ikon != null) { Destroy(ikon.gameObject); ikon = null; }
    }
}
