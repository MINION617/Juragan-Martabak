using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// Panggung cutscene: tokoh (Pak Kumis, Abah) masuk/keluar dari sisi layar, berdiri di tengah di balik meja,
// berganti raut wajah (frame DataPelanggan), mulut bergerak saat bicara, dan bergerak sesuai pose tiap baris.
// Bila slot punya Animator, trigger baris juga dikirim ke Animator. Semua memakai waktu tak berskala
// (gim dijeda selama cutscene).
public class CutsceneStageController : MonoBehaviour
{
    [Serializable]
    public class Aktor
    {
        public Speaker speaker;
        [Tooltip("Posisi saat ini = posisi berdiri di tengah. Pivot bawah.")]
        public RectTransform root;
        [Tooltip("Gambar tokoh (anak root, pivot bawah).")]
        public Image tubuh;
        public DataPelanggan data;
        [Tooltip("Opsional: bila diisi, animationTrigger tiap baris dikirim ke Animator ini.")]
        public Animator animator;

        [NonSerialized] public Vector2 posTengah;
        [NonSerialized] public RautCutscene raut;
        [NonSerialized] public bool bicara, pejam;
        [NonSerialized] public Vector2 geser;
        [NonSerialized] public float putar;
        [NonSerialized] public Vector2 skala = Vector2.one;
        [NonSerialized] public Coroutine gerak;
        [NonSerialized] public float acak;
    }

    [SerializeField] Aktor[] aktor;
    [SerializeField] float jarakMasuk = 1350f;
    [SerializeField, Min(0.05f)] float lamaMasuk = 0.55f;
    [SerializeField, Min(0.05f)] float lamaKeluar = 0.38f;
    [SerializeField] float framePerDetik = 9f;

    static readonly int[] urutanMulut = { 0, 1, 2, 1 };

    bool siap;

    void Awake() => Siapkan();

    void Siapkan()
    {
        if (siap) return;
        siap = true;
        foreach (var a in aktor)
        {
            a.posTengah = a.root.anchoredPosition;
            a.acak = UnityEngine.Random.Range(0f, 10f);
            a.root.gameObject.SetActive(false);
        }
    }

    Aktor Cari(Speaker s) => aktor.FirstOrDefault(a => a.speaker == s);

    public bool Tampil(Speaker s) { var a = Cari(s); return a != null && a.root.gameObject.activeSelf; }

    public IEnumerator Jalankan(StageAction aksi, Speaker s)
    {
        switch (aksi)
        {
            case StageAction.EnterFromRight: return Masuk(s, true);
            case StageAction.EnterFromLeft: return Masuk(s, false);
            case StageAction.ExitToRight: return Keluar(s, true);
            case StageAction.ExitToLeft: return Keluar(s, false);
            default: return null;
        }
    }

    public IEnumerator Masuk(Speaker s, bool dariKanan)
    {
        var a = Cari(s);
        if (a == null) yield break;
        a.raut = RautCutscene.Tenang; a.bicara = a.pejam = false;
        a.geser = Vector2.zero; a.putar = 0f; a.skala = Vector2.one;
        a.root.gameObject.SetActive(true);
        Vector2 awal = a.posTengah + Vector2.right * (dariKanan ? jarakMasuk : -jarakMasuk);
        for (float t = 0f; t < lamaMasuk; t += Time.unscaledDeltaTime)
        {
            float k = t / lamaMasuk;
            a.root.anchoredPosition = Vector2.LerpUnclamped(awal, a.posTengah, KeluarMembal(k));
            // langkah kecil: badan naik-turun selama berjalan masuk
            a.geser = Vector2.up * Mathf.Abs(Mathf.Sin(k * Mathf.PI * 3f)) * 18f * (1f - k);
            yield return null;
        }
        a.root.anchoredPosition = a.posTengah;
        a.geser = Vector2.zero;
        yield return Pantul(a, 0.2f, 0.06f);
    }

    public IEnumerator Keluar(Speaker s, bool keKanan)
    {
        var a = Cari(s);
        if (a == null || !a.root.gameObject.activeSelf) yield break;
        a.bicara = false;
        Vector2 akhir = a.posTengah + Vector2.right * (keKanan ? jarakMasuk : -jarakMasuk);
        for (float t = 0f; t < lamaKeluar; t += Time.unscaledDeltaTime)
        {
            float k = t / lamaKeluar;
            a.root.anchoredPosition = Vector2.LerpUnclamped(a.posTengah, akhir, k * k * k);
            a.geser = Vector2.up * Mathf.Abs(Mathf.Sin(k * Mathf.PI * 3f)) * 14f;
            yield return null;
        }
        a.root.gameObject.SetActive(false);
        a.root.anchoredPosition = a.posTengah;
    }

    // Tempat berdiri baru (posisi tengah + skala) tanpa animasi; dipakai tutorial (Abah besar / mini di pojok).
    public void AturPosisi(Speaker s, Vector2 pos, float skala)
    {
        Siapkan();
        var a = Cari(s);
        if (a == null) return;
        a.posTengah = pos;
        a.root.anchoredPosition = pos;
        a.root.localScale = new Vector3(skala, skala, 1f);
    }

    // Bergeser halus ke tempat berdiri baru (mis. mengecil ke pojok saat pemain berinteraksi).
    public IEnumerator Pindah(Speaker s, Vector2 pos, float skala, float lama)
    {
        Siapkan();
        var a = Cari(s);
        if (a == null) yield break;
        if (!a.root.gameObject.activeSelf) { AturPosisi(s, pos, skala); yield break; }
        Vector2 p0 = a.root.anchoredPosition;
        float s0 = a.root.localScale.x;
        a.posTengah = pos;
        for (float t = 0f; t < lama; t += Time.unscaledDeltaTime)
        {
            float k = t / lama; k = k * k * (3f - 2f * k);
            a.root.anchoredPosition = Vector2.Lerp(p0, pos, k);
            float sk = Mathf.Lerp(s0, skala, k);
            a.root.localScale = new Vector3(sk, sk, 1f);
            yield return null;
        }
        a.root.anchoredPosition = pos;
        a.root.localScale = new Vector3(skala, skala, 1f);
    }

    public void SembunyikanSemua()
    {
        Siapkan();
        StopAllCoroutines();
        foreach (var a in aktor) { a.gerak = null; a.root.gameObject.SetActive(false); a.root.anchoredPosition = a.posTengah; }
    }

    // Dipanggil di awal tiap baris: raut, pejam, gerak, trigger Animator.
    public void Pose(DialogueLine baris)
    {
        var a = Cari(baris.speaker);
        if (a == null) return;
        a.raut = baris.raut;
        a.pejam = false;
        if (a.animator != null && !string.IsNullOrEmpty(baris.animationTrigger)
            && a.animator.parameters.Any(p => p.type == AnimatorControllerParameterType.Trigger && p.name == baris.animationTrigger))
            a.animator.SetTrigger(baris.animationTrigger);
        if (a.gerak != null) StopCoroutine(a.gerak);
        a.geser = Vector2.zero; a.putar = 0f; a.skala = Vector2.one;
        var g = Gerak(a, baris.gerak);
        a.gerak = g != null ? StartCoroutine(Bungkus(a, g)) : null;
    }

    public void Bicara(Speaker s, bool ya) { var a = Cari(s); if (a != null) a.bicara = ya; }

    // Setelah teks selesai diketik.
    public void SelesaiBicara(DialogueLine baris)
    {
        var a = Cari(baris.speaker);
        if (a == null) return;
        a.bicara = false;
        a.pejam = baris.pejamSetelahBicara;
    }

    IEnumerator Bungkus(Aktor a, IEnumerator c) { yield return c; a.gerak = null; }

    void LateUpdate()
    {
        float t = Time.unscaledTime;
        foreach (var a in aktor)
        {
            if (!a.root.gameObject.activeSelf || a.tubuh == null) continue;
            a.tubuh.sprite = PilihFrame(a, t);
            // napas pelan (pivot bawah, jadi kaki tetap di tempat); saat bicara memantul kecil
            float napas = a.bicara ? 0.016f * Mathf.Abs(Mathf.Sin(t * 9f)) : 0.009f * Mathf.Sin((t + a.acak) * 2.2f);
            var r = a.tubuh.rectTransform;
            r.localScale = new Vector3(a.skala.x * (1f - napas * 0.5f), a.skala.y * (1f + napas), 1f);
            r.anchoredPosition = a.geser;
            r.localRotation = Quaternion.Euler(0f, 0f, a.putar);
        }
    }

    Sprite PilihFrame(Aktor a, float t)
    {
        var d = a.data;
        if (d == null) return a.tubuh.sprite;
        var set = a.raut == RautCutscene.Senang && d.senang != null && d.senang.Length > 0 ? d.senang
                : a.raut == RautCutscene.Kesal && d.kesal != null && d.kesal.Length > 0 ? d.kesal
                : d.tenang;
        if (set == null || set.Length == 0) return a.tubuh.sprite;
        if (a.bicara)
        {
            int i = urutanMulut[Mathf.FloorToInt(t * framePerDetik) % urutanMulut.Length];
            return set[Mathf.Min(i, set.Length - 1)];
        }
        if (a.pejam)
        {
            var p = a.raut == RautCutscene.Senang ? d.kedipSenang : a.raut == RautCutscene.Kesal ? d.kedipKesal : null;
            if (p == null) p = d.kedip;
            if (p != null) return p;
        }
        return set[0];
    }

    // ===== Gerak prosedural =====

    IEnumerator Gerak(Aktor a, GerakCutscene g)
    {
        switch (g)
        {
            case GerakCutscene.Kaget: return Kaget(a);
            case GerakCutscene.Condong: return Condong(a, 1.06f, 0.9f);
            case GerakCutscene.Lompat: return Lompat(a, 2, 26f);
            case GerakCutscene.Tertawa: return Tertawa(a);
            case GerakCutscene.Goyang: return Goyang(a, 0.7f, 16f);
            case GerakCutscene.Angguk: return Angguk(a);
            case GerakCutscene.Miring: return Miring(a, 5f, 1.4f);
            case GerakCutscene.Geleng: return Geleng(a);
            case GerakCutscene.Menghela: return Menghela(a);
            default: return null;
        }
    }

    static float Mulus(float k) { k = Mathf.Clamp01(k); return k * k * (3f - 2f * k); }

    IEnumerator Kaget(Aktor a)
    {
        yield return Lompat(a, 1, 30f);
        yield return Condong(a, 1.07f, 0.7f);
    }

    // maju mendekat ke kamera (membesar), ditahan, lalu kembali
    IEnumerator Condong(Aktor a, float besar, float tahan)
    {
        for (float t = 0f; t < 0.22f; t += Time.unscaledDeltaTime)
        { float e = Mulus(t / 0.22f); a.skala = Vector2.one * Mathf.Lerp(1f, besar, e); a.geser = Vector2.down * 12f * e; yield return null; }
        for (float t = 0f; t < tahan; t += Time.unscaledDeltaTime) yield return null;
        for (float t = 0f; t < 0.35f; t += Time.unscaledDeltaTime)
        { float e = Mulus(t / 0.35f); a.skala = Vector2.one * Mathf.Lerp(besar, 1f, e); a.geser = Vector2.down * 12f * (1f - e); yield return null; }
        a.skala = Vector2.one; a.geser = Vector2.zero;
    }

    IEnumerator Lompat(Aktor a, int kali, float tinggi)
    {
        for (int i = 0; i < kali; i++)
        {
            yield return Pantul(a, 0.08f, 0.06f);
            for (float t = 0f; t < 0.3f; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.3f;
                a.geser = Vector2.up * tinggi * 4f * k * (1f - k);
                a.skala = new Vector2(0.96f, 1.05f);
                yield return null;
            }
            a.geser = Vector2.zero;
            yield return Pantul(a, 0.14f, 0.07f);
        }
    }

    IEnumerator Tertawa(Aktor a)
    {
        for (int i = 0; i < 6; i++)
            for (float t = 0f; t < 0.14f; t += Time.unscaledDeltaTime)
            {
                float k = Mathf.Sin(t / 0.14f * Mathf.PI);
                a.geser = Vector2.up * 9f * k;
                a.skala = new Vector2(1f + 0.02f * k, 1f - 0.02f * k);
                yield return null;
            }
        a.geser = Vector2.zero; a.skala = Vector2.one;
    }

    IEnumerator Goyang(Aktor a, float lama, float kuat)
    {
        for (float t = 0f; t < lama; t += Time.unscaledDeltaTime)
        {
            float redam = 1f - t / lama;
            a.geser = Vector2.right * Mathf.Sin(t * 50f) * kuat * redam;
            yield return null;
        }
        a.geser = Vector2.zero;
    }

    IEnumerator Angguk(Aktor a)
    {
        yield return Pantul(a, 0.2f, 0.05f);
        yield return Pantul(a, 0.2f, 0.04f);
    }

    IEnumerator Miring(Aktor a, float sudut, float tahan)
    {
        for (float t = 0f; t < 0.3f; t += Time.unscaledDeltaTime) { a.putar = sudut * Mulus(t / 0.3f); yield return null; }
        for (float t = 0f; t < tahan; t += Time.unscaledDeltaTime) yield return null;
        for (float t = 0f; t < 0.4f; t += Time.unscaledDeltaTime) { a.putar = sudut * (1f - Mulus(t / 0.4f)); yield return null; }
        a.putar = 0f;
    }

    IEnumerator Geleng(Aktor a)
    {
        for (float t = 0f; t < 0.9f; t += Time.unscaledDeltaTime)
        {
            a.putar = Mathf.Sin(t * 16f) * 3f * (1f - t / 0.9f);
            yield return null;
        }
        a.putar = 0f;
    }

    // menghela napas: badan merosot pelan lalu tegak lagi
    IEnumerator Menghela(Aktor a)
    {
        for (float t = 0f; t < 0.5f; t += Time.unscaledDeltaTime)
        { float e = Mulus(t / 0.5f); a.geser = Vector2.down * 16f * e; a.skala = new Vector2(1f + 0.015f * e, 1f - 0.03f * e); yield return null; }
        for (float t = 0f; t < 0.6f; t += Time.unscaledDeltaTime) yield return null;
        for (float t = 0f; t < 0.6f; t += Time.unscaledDeltaTime)
        { float e = 1f - Mulus(t / 0.6f); a.geser = Vector2.down * 16f * e; a.skala = new Vector2(1f + 0.015f * e, 1f - 0.03f * e); yield return null; }
        a.geser = Vector2.zero; a.skala = Vector2.one;
    }

    IEnumerator Pantul(Aktor a, float lama, float kuat)
    {
        for (float t = 0f; t < lama; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.Sin(t / lama * Mathf.PI);
            a.skala = new Vector2(1f + kuat * k, 1f - kuat * k);
            yield return null;
        }
        a.skala = Vector2.one;
    }

    static float KeluarMembal(float k)
    {
        k = Mathf.Clamp01(k);
        const float c1 = 1.2f, c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(k - 1f, 3f) + c1 * Mathf.Pow(k - 1f, 2f);
    }
}
