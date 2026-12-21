using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Transisi "kamera" scene Atur Dekorasi: saat masuk, pratinjau toko mulai memenuhi layar (seperti sedang berdiri di
// meja kasir) lalu meluncur mundur sambil berayun ke posisi editor; bingkai ikut, judul/menu/tombol meluncur masuk
// dari tepi layar terdekat. Saat keluar (Simpan / Kembali) urutannya dibalik, lalu layar meredup sebelum pindah scene.
// Selama transisi semua input diblokir oleh tirai transparan.
public class TransisiDekorasi : MonoBehaviour
{
    [SerializeField] RectTransform pratinjau;
    [SerializeField] RectTransform bingkai;
    [Tooltip("Judul, petunjuk, menu, tombol: meluncur masuk/keluar dari tepi layar terdekat, berurutan.")]
    [SerializeField] RectTransform[] elemen;

    [Header("Kamera")]
    [Tooltip("Skala & posisi pratinjau di awal masuk (1 = memenuhi layar, seperti tampilan GamePlay).")]
    [SerializeField] float skalaAwal = 1.1f;
    [SerializeField] Vector2 posisiAwal = new Vector2(0f, 40f);
    [Tooltip("Ayunan ke samping di tengah perjalanan, supaya terasa seperti kamera berputar, bukan sekadar zoom.")]
    [SerializeField] Vector2 ayunan = new Vector2(-140f, -20f);
    [SerializeField, Min(0.05f)] float lamaKamera = 0.9f;

    [Header("UI")]
    [SerializeField, Min(0.05f)] float lamaElemen = 0.35f;
    [SerializeField, Min(0f)] float jedaElemen = 0.05f;
    [SerializeField] float jarakLuncur = 260f;

    [Header("Tirai")]
    [SerializeField] Color warnaTirai = new Color(0.16f, 0.09f, 0.05f, 1f);
    [SerializeField, Min(0.01f)] float lamaTirai = 0.22f;

    float skalaAkhir;
    Vector2 posisiAkhir, posBingkai;
    Vector2[] posElemen;
    CanvasGroup[] cgElemen;
    Image tirai;
    bool keluar;

    public bool Berjalan { get; private set; }

    void Awake()
    {
        skalaAkhir = pratinjau.localScale.x;
        posisiAkhir = pratinjau.anchoredPosition;
        if (bingkai != null) posBingkai = bingkai.anchoredPosition;
        posElemen = new Vector2[elemen.Length];
        cgElemen = new CanvasGroup[elemen.Length];
        for (int i = 0; i < elemen.Length; i++)
        {
            posElemen[i] = elemen[i].anchoredPosition;
            cgElemen[i] = elemen[i].GetComponent<CanvasGroup>();
            if (cgElemen[i] == null) cgElemen[i] = elemen[i].gameObject.AddComponent<CanvasGroup>();
        }
        BuatTirai();
        // keadaan awal langsung dipasang di Awake supaya frame pertama tidak sempat memperlihatkan tata letak akhir
        AturKamera(0f);
        for (int i = 0; i < elemen.Length; i++) AturElemen(i, 0f);
        tirai.color = warnaTirai;
        tirai.raycastTarget = true;
        Berjalan = true;
    }

    void Start() => StartCoroutine(Masuk());

    // Dipanggil AturDekorasiUI sebelum pindah scene.
    public void Keluar(Action selesai)
    {
        if (keluar) return;
        keluar = true;
        StopAllCoroutines();
        StartCoroutine(JalanKeluar(selesai));
    }

    void BuatTirai()
    {
        var go = new GameObject("TiraiTransisi", typeof(RectTransform), typeof(Image));
        var r = (RectTransform)go.transform;
        r.SetParent(transform, false);
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
        r.SetAsLastSibling();
        tirai = go.GetComponent<Image>();
    }

    IEnumerator Masuk()
    {
        float total = lamaKamera + 0.45f * lamaKamera + jedaElemen * elemen.Length + lamaElemen;
        for (float t = 0f; t < total; t += Time.unscaledDeltaTime)
        {
            AturKamera(t / lamaKamera);
            tirai.color = WarnaTirai(1f - t / lamaTirai);
            for (int i = 0; i < elemen.Length; i++)
                AturElemen(i, (t - 0.45f * lamaKamera - jedaElemen * i) / lamaElemen);
            yield return null;
        }
        AturKamera(1f);
        for (int i = 0; i < elemen.Length; i++) AturElemen(i, 1f);
        tirai.color = WarnaTirai(0f);
        tirai.raycastTarget = false;
        Berjalan = false;
    }

    IEnumerator JalanKeluar(Action selesai)
    {
        Berjalan = true;
        tirai.raycastTarget = true;
        float lamaUi = jedaElemen * elemen.Length + lamaElemen;
        float lamaPulang = lamaKamera * 0.75f;
        float total = lamaUi * 0.6f + lamaPulang;
        for (float t = 0f; t < total; t += Time.unscaledDeltaTime)
        {
            for (int i = 0; i < elemen.Length; i++)
                AturElemen(i, 1f - (t - jedaElemen * (elemen.Length - 1 - i)) / lamaElemen, true);
            AturKamera(1f - Mathf.Clamp01((t - lamaUi * 0.6f) / lamaPulang));
            tirai.color = WarnaTirai((t - (total - lamaTirai)) / lamaTirai);
            yield return null;
        }
        AturKamera(0f);
        tirai.color = WarnaTirai(1f);
        selesai?.Invoke();
    }

    Color WarnaTirai(float a) => new Color(warnaTirai.r, warnaTirai.g, warnaTirai.b, warnaTirai.a * Mathf.Clamp01(a));

    // k 0 = tampilan "kasir" penuh layar, 1 = posisi editor. Jalur melengkung (ayunan) dengan ease in-out.
    void AturKamera(float k)
    {
        k = Mathf.Clamp01(k);
        float e = k * k * k * (k * (6f * k - 15f) + 10f);   // smootherstep
        float s = Mathf.Lerp(skalaAwal, skalaAkhir, e);
        Vector2 p = Vector2.Lerp(posisiAwal, posisiAkhir, e) + ayunan * Mathf.Sin(e * Mathf.PI);
        pratinjau.localScale = new Vector3(s, s, 1f);
        pratinjau.anchoredPosition = p;
        if (bingkai != null)
        {
            // bingkai menempel pada pratinjau, muncul menjelang akhir
            float sb = s / skalaAkhir;
            bingkai.localScale = new Vector3(sb, sb, 1f);
            bingkai.anchoredPosition = p + (posBingkai - posisiAkhir) * sb;
            var cg = bingkai.GetComponent<CanvasGroup>();
            if (cg == null) cg = bingkai.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = Mathf.Clamp01((k - 0.55f) / 0.45f);
        }
    }

    // k 0 = di luar layar (transparan), 1 = di tempatnya. Arah luncur = tepi layar terdekat dari posisi elemen.
    // pergi = saat keluar: meluncur keluar makin cepat tanpa membal (membal terbalik terlihat tersentak masuk dulu).
    void AturElemen(int i, float k, bool pergi = false)
    {
        k = Mathf.Clamp01(k);
        Vector2 p = posElemen[i];
        Vector2 arah = Mathf.Abs(p.x) / 960f > Mathf.Abs(p.y) / 540f
            ? new Vector2(Mathf.Sign(p.x), 0f) : new Vector2(0f, Mathf.Sign(p.y == 0f ? 1f : p.y));
        float e = pergi ? 1f - (1f - k) * (1f - k) : KeluarMembal(k);
        elemen[i].anchoredPosition = p + arah * jarakLuncur * (1f - e);
        cgElemen[i].alpha = Mathf.Clamp01(k * 2f);
    }

    static float KeluarMembal(float k)
    {
        const float c1 = 1.3f, c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(k - 1f, 3f) + c1 * Mathf.Pow(k - 1f, 2f);
    }
}
