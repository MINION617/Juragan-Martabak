using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Satu dekorasi di pratinjau "Atur Dekorasi" (Main Menu) yang bisa diseret. Dipasang oleh AturDekorasiUI.
// Posisi = anchoredPosition di dalam pratinjau (kanvas 1920x1080).
// - Klik hanya kena bagian gambar yang tidak transparan, jadi kotak kosong dekorasi besar (spanduk, bendera, lampu)
//   tidak lagi menghalangi dekorasi di belakangnya.
// - Bagian gambar yang terlihat selalu tetap utuh di dalam pratinjau (tidak bisa diseret keluar batas).
// - Roda mouse di atas dekorasi = perbesar / perkecil (Skala, kali ukuran bawaan).
// Masker alfa dibuat kecil lewat GPU, jadi tekstur tidak perlu Read/Write Enabled.
public class DekorGeser : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler, ICanvasRaycastFilter
{
    const float SkalaAngkat = 1.08f, SkalaMin = 0.5f, SkalaMaks = 2f, LangkahSkala = 0.1f;
    const int UkuranMasker = 64;
    const float AmbangAlfa = 0.1f;

    public float Skala { get; private set; } = 1f;

    public Action<DekorGeser> Dilepas;
    RectTransform rt, area;
    Image img;
    Vector2 selisih;
    Vector3 skalaAwal;
    bool diseret;

    class Masker { public bool[] isi; public Rect batasUv; }   // batasUv = kotak bagian terlihat (0..1) dalam sprite
    static readonly Dictionary<Sprite, Masker> cache = new Dictionary<Sprite, Masker>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => cache.Clear();

    public void Siapkan(RectTransform pratinjau)
    {
        rt = (RectTransform)transform;
        area = pratinjau;
        img = GetComponent<Image>();
        skalaAwal = rt.localScale;
    }

    public void AturSkala(float s)
    {
        Skala = Mathf.Clamp(Mathf.Round(s * 100f) / 100f, SkalaMin, SkalaMaks);
        rt.localScale = skalaAwal * Skala;
    }

    public void OnScroll(PointerEventData e)
    {
        if (e.scrollDelta.y == 0f) return;
        AturSkala(Skala + Mathf.Sign(e.scrollDelta.y) * LangkahSkala);
        rt.anchoredPosition = Batasi(rt.anchoredPosition);
        Dilepas?.Invoke(this);
    }

    // Tarik posisi sekarang (mis. dari data simpanan lama) ke dalam batas.
    public void Rapikan()
    {
        if (rt == null || area == null) return;
        rt.anchoredPosition = Batasi(rt.anchoredPosition);
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (!AmbilTitik(e, out var p)) return;
        diseret = true;
        selisih = rt.anchoredPosition - p;
        rt.localScale = skalaAwal * Skala * SkalaAngkat;
    }

    public void OnDrag(PointerEventData e)
    {
        if (diseret && AmbilTitik(e, out var p)) rt.anchoredPosition = Batasi(p + selisih);
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (!diseret) return;
        diseret = false;
        rt.localScale = skalaAwal * Skala;
        rt.anchoredPosition = Batasi(rt.anchoredPosition);
        Dilepas?.Invoke(this);
    }

    bool AmbilTitik(PointerEventData e, out Vector2 p) =>
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out p);

    // Bagian gambar yang terlihat tetap utuh di dalam pratinjau.
    // Dekorasi beranchor di tengah pratinjau, jadi anchoredPosition = titik pivot relatif ke tengah pratinjau.
    Vector2 Batasi(Vector2 p)
    {
        Rect tampak = RectTerlihat();   // dalam koordinat lokal dekorasi (relatif pivot)
        Vector2 s = new Vector2(Mathf.Abs(skalaAwal.x), Mathf.Abs(skalaAwal.y)) * Skala;
        Vector2 kiriBawah = Vector2.Scale(tampak.min, s), kananAtas = Vector2.Scale(tampak.max, s);
        Rect a = area.rect;
        Vector2 pusat = a.center;

        float minX = a.xMin - pusat.x - kiriBawah.x, maxX = a.xMax - pusat.x - kananAtas.x;
        float minY = a.yMin - pusat.y - kiriBawah.y, maxY = a.yMax - pusat.y - kananAtas.y;
        // Gambar lebih besar dari pratinjau: kunci di tengah sumbu itu.
        if (minX > maxX) minX = maxX = (minX + maxX) * 0.5f;
        if (minY > maxY) minY = maxY = (minY + maxY) * 0.5f;
        return new Vector2(Mathf.Clamp(p.x, minX, maxX), Mathf.Clamp(p.y, minY, maxY));
    }

    // Kotak gambar yang benar-benar tergambar (memperhitungkan preserveAspect & padding transparan).
    Rect RectTerlihat()
    {
        Rect gambar = RectGambar();
        var m = AmbilMasker();
        if (m == null) return gambar;
        return Rect.MinMaxRect(
            gambar.x + m.batasUv.xMin * gambar.width, gambar.y + m.batasUv.yMin * gambar.height,
            gambar.x + m.batasUv.xMax * gambar.width, gambar.y + m.batasUv.yMax * gambar.height);
    }

    Rect RectGambar()
    {
        Rect r = rt.rect;
        if (img == null || img.sprite == null || !img.preserveAspect || img.type != Image.Type.Simple) return r;
        Vector2 ukSprite = img.sprite.rect.size;
        if (ukSprite.x <= 0f || ukSprite.y <= 0f) return r;
        float aspekSprite = ukSprite.x / ukSprite.y, aspekRect = r.width / r.height;
        if (aspekSprite > aspekRect)
        {
            float h = r.width / aspekSprite;
            return new Rect(r.x, r.y + (r.height - h) * rt.pivot.y, r.width, h);
        }
        float w = r.height * aspekSprite;
        return new Rect(r.x + (r.width - w) * rt.pivot.x, r.y, w, r.height);
    }

    // Klik di bagian transparan diteruskan ke objek di belakangnya.
    public bool IsRaycastLocationValid(Vector2 sp, Camera cam)
    {
        if (diseret) return true;
        if (rt == null) rt = (RectTransform)transform;
        if (img == null) img = GetComponent<Image>();
        var m = AmbilMasker();
        if (m == null) return true;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, sp, cam, out var lokal)) return true;
        Rect g = RectGambar();
        float u = (lokal.x - g.x) / g.width, v = (lokal.y - g.y) / g.height;
        if (u < 0f || u > 1f || v < 0f || v > 1f) return false;
        int x = Mathf.Clamp((int)(u * UkuranMasker), 0, UkuranMasker - 1);
        int y = Mathf.Clamp((int)(v * UkuranMasker), 0, UkuranMasker - 1);
        // Toleransi 1 sel di sekitarnya supaya garis tipis (tali lampu/bendera) tetap mudah dipegang.
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                int xx = x + dx, yy = y + dy;
                if (xx < 0 || yy < 0 || xx >= UkuranMasker || yy >= UkuranMasker) continue;
                if (m.isi[yy * UkuranMasker + xx]) return true;
            }
        return false;
    }

    Masker AmbilMasker()
    {
        if (img == null || img.sprite == null) return null;
        var sprite = img.sprite;
        if (cache.TryGetValue(sprite, out var m)) return m;
        m = BuatMasker(sprite);
        cache[sprite] = m;
        return m;
    }

    static Masker BuatMasker(Sprite sprite)
    {
        var tex = sprite.texture;
        if (tex == null) return null;
        RenderTexture rtLama = RenderTexture.active, kecil = null;
        Texture2D baca = null;
        try
        {
            Rect tr = sprite.textureRect;
            var skala = new Vector2(tr.width / tex.width, tr.height / tex.height);
            var geser = new Vector2(tr.x / tex.width, tr.y / tex.height);
            kecil = RenderTexture.GetTemporary(UkuranMasker, UkuranMasker, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            Graphics.Blit(tex, kecil, skala, geser);
            RenderTexture.active = kecil;
            baca = new Texture2D(UkuranMasker, UkuranMasker, TextureFormat.RGBA32, false, true);
            baca.ReadPixels(new Rect(0, 0, UkuranMasker, UkuranMasker), 0, 0, false);
            baca.Apply(false);
            var px = baca.GetPixels32();

            var m = new Masker { isi = new bool[px.Length] };
            int minX = UkuranMasker, minY = UkuranMasker, maxX = -1, maxY = -1;
            byte ambang = (byte)(AmbangAlfa * 255f);
            for (int y = 0; y < UkuranMasker; y++)
                for (int x = 0; x < UkuranMasker; x++)
                {
                    if (px[y * UkuranMasker + x].a <= ambang) continue;
                    m.isi[y * UkuranMasker + x] = true;
                    if (x < minX) minX = x; if (x > maxX) maxX = x;
                    if (y < minY) minY = y; if (y > maxY) maxY = y;
                }
            if (maxX < 0) return null;   // gambar kosong / gagal dibaca: pakai kotak penuh
            m.batasUv = Rect.MinMaxRect(minX / (float)UkuranMasker, minY / (float)UkuranMasker,
                                        (maxX + 1) / (float)UkuranMasker, (maxY + 1) / (float)UkuranMasker);
            return m;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("DekorGeser: masker alfa gagal untuk " + sprite.name + ": " + ex.Message);
            return null;
        }
        finally
        {
            RenderTexture.active = rtLama;
            if (kecil != null) RenderTexture.ReleaseTemporary(kecil);
            if (baca != null) Destroy(baca);
        }
    }
}
