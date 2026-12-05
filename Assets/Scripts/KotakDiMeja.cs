using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Kotak-kotak martabak dari dapur berjajar di meja depan: tiap kotak di KotakSiap.Daftar tampil sendiri, turun dari atas lalu mendarat.
// Ketuk satu kotak untuk memilih, lalu ketuk pelanggan. Image di objek ini hanya cetakan (tidak tampil).
[RequireComponent(typeof(Image))]
public class KotakDiMeja : MonoBehaviour
{
    [SerializeField, Min(0.05f)] float durasiTurun = 0.45f;
    [SerializeField] Color warnaDipilih = new Color(1f, 0.92f, 0.6f);
    [SerializeField] float jarak = 320f;            // lebar badan kotak di sprite ±300 px
    [SerializeField] float kecepatanGeser = 2000f;
    [SerializeField] TMP_FontAsset font;

    public static KotakDiMeja I { get; private set; }
    public bool Dipilih => dipilih >= 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => I = null;

    class Kotak { public RectTransform rt; public Image img; public TextMeshProUGUI label; public float t; }

    readonly List<Kotak> kotak = new List<Kotak>();
    int dipilih = -1;
    Image cetakan;
    Vector2 posisiMeja;

    void Awake()
    {
        I = this;
        cetakan = GetComponent<Image>();
        posisiMeja = ((RectTransform)transform).anchoredPosition;
        cetakan.enabled = false;
        cetakan.raycastTarget = false;
    }

    void OnDestroy() { if (I == this) I = null; }

    void Update()
    {
        int n = KotakSiap.Daftar.Count;
        while (kotak.Count < n) kotak.Add(Buat());
        while (kotak.Count > n) Hapus(kotak.Count - 1);   // daftar dikosongkan dari luar (awal hari)

        float dt = Mathf.Min(Time.deltaTime, 0.05f);   // frame setelah pindah tampilan bisa panjang
        for (int i = 0; i < n; i++)
        {
            var k = kotak[i];
            Vector2 tujuan = posisiMeja + Vector2.right * ((i - (n - 1) * 0.5f) * jarak);
            if (k.t == 0f) k.rt.anchoredPosition = tujuan;   // baru muncul: langsung di kolomnya
            k.t += dt;
            float s = 1f - Mathf.Clamp01(k.t / durasiTurun);
            float x = Mathf.MoveTowards(k.rt.anchoredPosition.x, tujuan.x, kecepatanGeser * dt);
            k.rt.anchoredPosition = new Vector2(x, tujuan.y + 900f * s * s * s);   // melambat saat mendarat
            k.label.text = KotakSiap.Daftar[i].jenis == JenisMartabak.Manis ? "Manis" : "Telur";
        }
    }

    Kotak Buat()
    {
        var src = (RectTransform)transform;
        var go = new GameObject("Kotak", typeof(RectTransform), typeof(Image), typeof(KotakMejaKlik));
        var rt = (RectTransform)go.transform;
        rt.SetParent(src.parent, false);
        rt.SetSiblingIndex(src.GetSiblingIndex() + 1);
        rt.anchorMin = src.anchorMin; rt.anchorMax = src.anchorMax; rt.pivot = src.pivot;
        rt.sizeDelta = src.sizeDelta;
        var img = go.GetComponent<Image>();
        img.sprite = cetakan.sprite;
        img.preserveAspect = cetakan.preserveAspect;
        img.alphaHitTestMinimumThreshold = 0.1f;   // area transparan tidak menghalangi ketukan ke pelanggan (tekstur harus Read/Write)
        var k = new Kotak { rt = rt, img = img };
        go.GetComponent<KotakMejaKlik>().klik = () => Pilih(kotak.IndexOf(k));

        var lgo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        var lrt = (RectTransform)lgo.transform;
        lrt.SetParent(rt, false);
        lrt.anchoredPosition = new Vector2(0f, 75f);   // tepat di atas tutup kotak
        lrt.sizeDelta = new Vector2(300f, 60f);
        k.label = lgo.GetComponent<TextMeshProUGUI>();
        if (font != null) k.label.font = font;
        k.label.fontSize = 44f;
        k.label.alignment = TextAlignmentOptions.Center;
        k.label.raycastTarget = false;
        k.label.outlineWidth = 0.25f;
        k.label.outlineColor = new Color32(70, 35, 10, 255);
        return k;
    }

    void Hapus(int i)
    {
        Destroy(kotak[i].rt.gameObject);
        kotak.RemoveAt(i);
        if (dipilih == i) dipilih = -1; else if (dipilih > i) dipilih--;
    }

    void Pilih(int i)
    {
        dipilih = dipilih == i ? -1 : i;
        for (int j = 0; j < kotak.Count; j++)
        {
            bool p = j == dipilih;
            kotak[j].img.color = p ? warnaDipilih : Color.white;
            kotak[j].rt.localScale = Vector3.one * (p ? 1.06f : 1f);
        }
    }

    // Serahkan kotak terpilih: keluar dari KotakSiap dan dari meja.
    public KotakSiap.Martabak Ambil()
    {
        if (dipilih < 0 || dipilih >= KotakSiap.Daftar.Count) return null;
        var m = KotakSiap.Daftar[dipilih];
        KotakSiap.Daftar.RemoveAt(dipilih);
        Hapus(dipilih);
        return m;
    }
}

// Penerima ketukan untuk satu kotak di meja (dibuat dari kode oleh KotakDiMeja).
public class KotakMejaKlik : MonoBehaviour, IPointerClickHandler
{
    public System.Action klik;
    public void OnPointerClick(PointerEventData e) { if (e.button == PointerEventData.InputButton.Left) klik?.Invoke(); }
}
