using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Tulisan efek suara komik (TIN TIN!, KWEK!): meletup keluar dari panel (membesar lalu memantul), bergetar sebentar,
// lalu berdenyut pelan. Memakai waktu tanpa skala karena komik bisa menghentikan Time.timeScale.
public class KomikEfekTulisan : MonoBehaviour
{
    float mulai, miring;
    bool tampil;
    RectTransform gambar, induk;
    Vector2 posisi;

    // Posisi e.posisi dihitung di atas GAMBAR panel (ikut terpotong/bergeser saat halaman terbagi),
    // lalu dijaga tetap di dalam panel. Tulisan anak slot (bukan mask) supaya bisa meletup keluar tepi.
    public static KomikEfekTulisan Buat(RectTransform induk, RectTransform gambar, EfekTulisanKomik e, TMP_FontAsset font, bool instan)
    {
        var go = new GameObject("Efek_" + e.teks, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(induk, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(900f, 360f);
        rt.anchoredPosition = Vector2.zero;

        var tx = go.AddComponent<TextMeshProUGUI>();
        if (font != null) tx.font = font;
        tx.text = e.teks;
        tx.fontSize = e.ukuran;
        tx.fontStyle = FontStyles.Bold;
        tx.alignment = TextAlignmentOptions.Center;
        tx.textWrappingMode = TextWrappingModes.NoWrap;
        tx.raycastTarget = false;
        tx.color = e.warna;
        tx.characterSpacing = 4f;
        tx.lineSpacing = -28f;   // dua baris rapat seperti onomatope komik
        // garis tepi tebal + bayangan supaya terbaca di atas gambar
        var m = tx.fontMaterial;
        m.EnableKeyword("OUTLINE_ON");
        m.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.28f);
        m.SetColor(ShaderUtilities.ID_OutlineColor, new Color(0.12f, 0.06f, 0.03f));
        m.EnableKeyword("UNDERLAY_ON");
        m.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0f, 0f, 0f, 0.55f));
        m.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0.6f);
        m.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.6f);

        var ef = go.AddComponent<KomikEfekTulisan>();
        ef.miring = e.miring;
        ef.gambar = gambar;
        ef.induk = induk;
        ef.posisi = e.posisi;
        ef.mulai = Time.unscaledTime + (instan ? -10f : Mathf.Max(0f, e.jeda));
        rt.localScale = instan ? Vector3.one : Vector3.zero;
        rt.localRotation = Quaternion.Euler(0f, 0f, e.miring);
        return ef;
    }

    void Update()
    {
        float t = Time.unscaledTime - mulai;
        var rt = (RectTransform)transform;
        if (t < 0f) { rt.localScale = Vector3.zero; return; }
        tampil = true;

        // 0–0,35 dtk: meletup 0 -> 1,35 -> 1 (pantulan); lalu berdenyut pelan
        float s;
        if (t < 0.12f) s = Mathf.Lerp(0f, 1.35f, t / 0.12f);
        else if (t < 0.35f) s = 1f + 0.35f * Mathf.Cos((t - 0.12f) / 0.23f * Mathf.PI * 1.5f) * (1f - (t - 0.12f) / 0.23f);
        else s = 1f + 0.03f * Mathf.Sin((t - 0.35f) * 5f);
        rt.localScale = Vector3.one * s;

        // getar sebentar di awal
        float getar = t < 0.45f ? (1f - t / 0.45f) * 7f : 0f;
        rt.localRotation = Quaternion.Euler(0f, 0f, miring + Mathf.Sin(t * 55f) * getar);
        Vector2 goyang = t < 0.45f ? new Vector2(Mathf.Sin(t * 70f), Mathf.Cos(t * 63f)) * getar * 1.5f : Vector2.zero;
        rt.anchoredPosition = TitikDiGambar() + goyang;
    }

    // titik posisi (0..1) di gambar -> koordinat lokal induk, dijepit 12% dari tepi panel
    Vector2 TitikDiGambar()
    {
        if (gambar == null || induk == null) return Vector2.zero;
        var r = gambar.rect;
        Vector3 dunia = gambar.TransformPoint(new Vector3(r.xMin + r.width * posisi.x, r.yMin + r.height * posisi.y, 0f));
        Vector2 lokal = induk.InverseTransformPoint(dunia);
        var ri = induk.rect;
        Vector2 tengah = ri.center;
        lokal.x = Mathf.Clamp(lokal.x, ri.xMin + ri.width * 0.12f, ri.xMax - ri.width * 0.12f);
        lokal.y = Mathf.Clamp(lokal.y, ri.yMin + ri.height * 0.12f, ri.yMax - ri.height * 0.12f);
        return lokal - tengah;
    }

    public bool SudahTampil => tampil;
}

// Bunyi efek komik yang dibuat dari kode (tanpa file). Bisa diganti file asli lewat EfekTulisanKomik.clip.
public static class BunyiKomikProsedural
{
    const int SR = 22050;
    static readonly Dictionary<BunyiKomik, AudioClip> cache = new Dictionary<BunyiKomik, AudioClip>();

    public static AudioClip Ambil(BunyiKomik b)
    {
        if (b == BunyiKomik.None) return null;
        if (cache.TryGetValue(b, out var c) && c != null) return c;
        float[] d = Buat(b);
        c = AudioClip.Create("Komik_" + b, d.Length, 1, SR, false);
        c.SetData(d, 0);
        cache[b] = c;
        return c;
    }

    static float[] Buat(BunyiKomik b)
    {
        var r = new System.Random((int)b * 977);
        float Acak() => (float)r.NextDouble() * 2f - 1f;
        switch (b)
        {
            case BunyiKomik.Klakson:   // "tin tin": dua bunyi klakson motor
            {
                var d = Kosong(0.5f);
                foreach (float awal in new[] { 0f, 0.22f })
                    Isi(d, awal, 0.15f, (t, i) => (Kotak(415f * t) * 0.5f + Kotak(520f * t) * 0.5f) * Env(t, 0.15f, 0.01f, 0.03f) * 0.32f);
                return d;
            }
            case BunyiKomik.Ting:      // notifikasi HP: dua denting
            {
                var d = Kosong(0.9f);
                foreach (float awal in new[] { 0f, 0.2f })
                    Isi(d, awal, 0.6f, (t, i) => (Sin(1760f * t) + 0.4f * Sin(2640f * t) + 0.2f * Sin(3520f * t)) * Mathf.Exp(-t * 7f) * 0.3f);
                return d;
            }
            case BunyiKomik.Kwek:      // bebek: dua "kwek" sengau
            {
                var d = Kosong(0.55f);
                foreach (float awal in new[] { 0f, 0.26f })
                {
                    float fase = 0f;
                    Isi(d, awal, 0.16f, (t, i) =>
                    {
                        fase += Mathf.Lerp(620f, 380f, t / 0.16f) / SR;
                        float gergaji = 2f * (fase - Mathf.Floor(fase)) - 1f;
                        return gergaji * (0.6f + 0.4f * Sin(1150f * t)) * Env(t, 0.16f, 0.01f, 0.05f) * 0.32f;
                    });
                }
                return d;
            }
            case BunyiKomik.Krincing:  // gemerincing kunci: denting logam acak
            {
                var d = Kosong(0.6f);
                for (int k = 0; k < 9; k++)
                {
                    float f = 3000f + (float)r.NextDouble() * 3500f, awal = (float)r.NextDouble() * 0.35f;
                    Isi(d, awal, 0.2f, (t, i) => Sin(f * t) * Mathf.Exp(-t * 25f) * 0.14f);
                }
                return d;
            }
            case BunyiKomik.Desis:     // minyak mendesis: derau tinggi
            {
                var d = Kosong(1.0f);
                float lalu = 0f;
                Isi(d, 0f, 1.0f, (t, i) => { float n = Acak(); float h = n - lalu; lalu = n; return h * Env(t, 1.0f, 0.05f, 0.5f) * 0.22f; });
                return d;
            }
            case BunyiKomik.Deg:       // kaget: degup rendah dua kali
            {
                var d = Kosong(0.7f);
                foreach (var (awal, kuat) in new[] { (0f, 1f), (0.28f, 0.6f) })
                    Isi(d, awal, 0.3f, (t, i) => Sin(Mathf.Lerp(80f, 45f, t / 0.3f) * t) * Mathf.Exp(-t * 11f) * 0.6f * kuat);
                return d;
            }
            case BunyiKomik.Lari:      // langkah lari: empat hentakan
            {
                var d = Kosong(0.7f);
                for (int k = 0; k < 4; k++)
                {
                    float lp = 0f;
                    Isi(d, k * 0.15f, 0.09f, (t, i) => { lp += (Acak() - lp) * 0.15f; return (lp * 2f + Sin(110f * t) * 0.5f) * Mathf.Exp(-t * 40f) * 0.4f; });
                }
                return d;
            }
            case BunyiKomik.Klontang:  // mangkuk logam jatuh: dentang tak harmonis dua kali
            {
                var d = Kosong(1.0f);
                foreach (var (awal, kuat) in new[] { (0f, 1f), (0.18f, 0.5f) })
                    Isi(d, awal, 0.8f, (t, i) => (Sin(523f * t) + 0.7f * Sin(1187f * t) + 0.5f * Sin(1873f * t) + 0.35f * Sin(2611f * t))
                                                * Mathf.Exp(-t * 6f) * 0.16f * kuat);
                return d;
            }
            case BunyiKomik.Motor:     // motor melaju: dengung rendah naik lalu menjauh
            {
                var d = Kosong(1.1f);
                float fase = 0f;
                Isi(d, 0f, 1.1f, (t, i) =>
                {
                    fase += (Mathf.Lerp(48f, 72f, t / 1.1f) + 4f * Sin(9f * t)) / SR;
                    float gergaji = 2f * (fase - Mathf.Floor(fase)) - 1f;
                    return (gergaji * 0.8f + Acak() * 0.15f) * Env(t, 1.1f, 0.15f, 0.5f) * 0.3f;
                });
                return d;
            }
            case BunyiKomik.Tok:       // ketuk kayu / paku payung dua kali
            {
                var d = Kosong(0.45f);
                foreach (float awal in new[] { 0f, 0.18f })
                    Isi(d, awal, 0.12f, (t, i) => (Sin(880f * t) * 0.8f + Acak() * Mathf.Exp(-t * 120f)) * Mathf.Exp(-t * 35f) * 0.4f);
                return d;
            }
            case BunyiKomik.Jangkrik:  // jangkrik: tiga kelompok cericit
            {
                var d = Kosong(1.4f);
                for (int g = 0; g < 3; g++)
                    for (int k = 0; k < 4; k++)
                        Isi(d, g * 0.45f + k * 0.045f, 0.035f, (t, i) => Sin(4700f * t) * Mathf.Sin(t / 0.035f * Mathf.PI) * 0.12f);
                return d;
            }
            case BunyiKomik.Tepuk:     // tepuk tangan penonton: banyak letupan derau acak
            {
                var d = Kosong(1.6f);
                for (int k = 0; k < 60; k++)
                {
                    float awal = (float)r.NextDouble() * 1.3f, kuat = 0.4f + (float)r.NextDouble() * 0.6f;
                    float lalu = 0f;
                    Isi(d, awal, 0.05f, (t, i) => { float n = Acak(); float h = n - lalu * 0.5f; lalu = n; return h * Mathf.Exp(-t * 70f) * 0.09f * kuat; });
                }
                Pudar(d, 0.4f);
                return d;
            }
            case BunyiKomik.Taraa:     // fanfare juara: ta-ta-ta-taaa
            {
                var d = Kosong(1.3f);
                float[] nada = { 523f, 659f, 784f, 1047f };
                float[] awal = { 0f, 0.13f, 0.26f, 0.42f };
                float[] lama = { 0.12f, 0.12f, 0.14f, 0.8f };
                for (int k = 0; k < 4; k++)
                {
                    float f = nada[k], l = lama[k];
                    Isi(d, awal[k], l, (t, i) => (Kotak(f * t) * 0.35f + Sin(f * t) * 0.4f + Sin(2f * f * t) * 0.15f)
                                                 * Env(t, l, 0.01f, k == 3 ? 0.4f : 0.03f) * 0.28f);
                }
                return d;
            }
        }
        return Kosong(0.05f);
    }

    static float[] Kosong(float detik) => new float[Mathf.CeilToInt(detik * SR)];
    static float Sin(float x) => Mathf.Sin(2f * Mathf.PI * x);
    static float Kotak(float x) => Mathf.Sign(Mathf.Sin(2f * Mathf.PI * x));

    // amplop: naik selama 'naik', turun selama 'turun' di akhir
    static float Env(float t, float lama, float naik, float turun) =>
        Mathf.Clamp01(t / Mathf.Max(0.001f, naik)) * Mathf.Clamp01((lama - t) / Mathf.Max(0.001f, turun));

    static void Isi(float[] d, float awal, float lama, System.Func<float, int, float> f)
    {
        int a = Mathf.RoundToInt(awal * SR), n = Mathf.RoundToInt(lama * SR);
        for (int i = 0; i < n && a + i < d.Length; i++) d[a + i] = Mathf.Clamp(d[a + i] + f((float)i / SR, i), -1f, 1f);
    }

    static void Pudar(float[] d, float detik)
    {
        int n = Mathf.Min(d.Length, Mathf.RoundToInt(detik * SR));
        for (int i = 0; i < n; i++) d[d.Length - 1 - i] *= (float)i / n;
    }
}
