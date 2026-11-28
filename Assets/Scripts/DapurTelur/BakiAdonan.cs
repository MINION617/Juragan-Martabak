using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Baki berisi bola adonan satu per satu. Ketuk baki -> bola terakhir hilang -> kulit melebar di area kulit.
[RequireComponent(typeof(Image))]
public class BakiAdonan : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] DataDapurTelur data;
    [SerializeField] Sprite spriteBola;
    [SerializeField] MartabakTelur prefabMartabak;
    [SerializeField] RectTransform areaKulit;
    [Tooltip("Bagian dalam baki (0..1 dari gambar) tempat bola disusun: x kiri, y bawah, x kanan, y atas.")]
    [SerializeField] Vector4 bagianDalam = new Vector4(0.12f, 0.11f, 0.88f, 0.88f);

    readonly List<GameObject> bola = new List<GameObject>();

    public int Stok => bola.Count;
    public bool AreaKulitTerisi => areaKulit.childCount > 0;

    void Start()
    {
        // shortcut: stok diisi ulang tiap scene dibuka, belum mengikuti pergantian hari GameClock; sambungkan saat dapur masuk alur harian.
        SusunBola(data.StokHarian(DataPemain.Tahap));
    }

    void SusunBola(int jumlah)
    {
        var rt = (RectTransform)transform;
        var sprite = GetComponent<Image>().sprite;
        // ukuran gambar baki yang benar-benar tergambar (preserveAspect)
        float skala = Mathf.Min(rt.rect.width / sprite.rect.width, rt.rect.height / sprite.rect.height);
        Vector2 ukuranGambar = sprite.rect.size * skala;
        Vector2 kiriBawah = -ukuranGambar * 0.5f + new Vector2(bagianDalam.x * ukuranGambar.x, bagianDalam.y * ukuranGambar.y);
        Vector2 dalam = new Vector2((bagianDalam.z - bagianDalam.x) * ukuranGambar.x, (bagianDalam.w - bagianDalam.y) * ukuranGambar.y);

        const int kolom = 2;
        int baris = Mathf.CeilToInt(jumlah / (float)kolom);
        Vector2 sel = new Vector2(dalam.x / kolom, dalam.y / baris);
        float ukuranBola = Mathf.Min(sel.x * 0.9f, sel.y * 1.3f);   // bola lebih lebar dari tingginya, jadi boleh melebihi tinggi sel

        for (int i = 0; i < jumlah; i++)
        {
            var go = new GameObject("Bola" + (i + 1), typeof(RectTransform), typeof(Image));
            var brt = (RectTransform)go.transform;
            brt.SetParent(transform, false);
            brt.sizeDelta = Vector2.one * ukuranBola;
            // isi dari atas-kiri ke bawah-kanan, jadi bola terakhir ada di bawah
            brt.anchoredPosition = kiriBawah + new Vector2((i % kolom + 0.5f) * sel.x, dalam.y - (i / kolom + 0.5f) * sel.y);
            var img = go.GetComponent<Image>();
            img.sprite = spriteBola;
            img.preserveAspect = true;
            img.raycastTarget = false;
            bola.Add(go);
        }
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left || Stok == 0 || AreaKulitTerisi) return;

        var terakhir = bola[bola.Count - 1];
        bola.RemoveAt(bola.Count - 1);
        Destroy(terakhir);
        Instantiate(prefabMartabak, areaKulit, false);   // prefab membentang penuh; kulit melebar sendiri di MartabakTelur.Start
    }

    // Dipakai langkah berikutnya (pindah ke wajan / tempat sampah). Sementara bisa dipanggil dari menu komponen untuk uji.
    [ContextMenu("Kosongkan Area Kulit")]
    public void KosongkanAreaKulit()
    {
        foreach (Transform t in areaKulit) Destroy(t.gameObject);
    }
}
