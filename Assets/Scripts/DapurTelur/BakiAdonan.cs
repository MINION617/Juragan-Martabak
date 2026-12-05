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

    // Sisa bola disimpan di luar scene karena dapur ditinggal ke meja depan lalu dibuka lagi.
    // shortcut: stok penuh lagi hanya saat game dijalankan ulang, belum mengikuti pergantian hari GameClock; sambungkan saat dapur masuk alur harian.
    static int sisa = -1;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => sisa = -1;   // domain reload dimatikan

    // Hari baru: stok adonan penuh lagi.
    public static void IsiUlang() => sisa = -1;

    public int Stok => bola.Count;
    public bool AreaKulitTerisi => areaKulit.childCount > 0;

    void Start()
    {
        int harian = data.StokHarian(DataPemain.HariIni);
        if (sisa < 0) sisa = harian;
        SusunBola(harian, sisa);
    }

    // Susunan selalu untuk stok penuh supaya ukuran & letak bola tidak berubah; yang sudah diambil tidak dibuat.
    void SusunBola(int jumlah, int ada)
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

        for (int i = 0; i < ada; i++)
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
        if (!DataPemain.Belanja(data.hargaAdonan)) { PesanDapur.Tampil("Uang tidak cukup"); return; }

        var terakhir = bola[bola.Count - 1];
        bola.RemoveAt(bola.Count - 1);
        sisa = bola.Count;
        Destroy(terakhir);
        Instantiate(prefabMartabak, areaKulit, false);
        DataSuara.Putar(Suara.AmbilKulit);   // prefab membentang penuh; kulit melebar sendiri di MartabakTelur.Start
    }

    // Dipakai langkah berikutnya (pindah ke wajan / tempat sampah). Sementara bisa dipanggil dari menu komponen untuk uji.
    [ContextMenu("Kosongkan Area Kulit")]
    public void KosongkanAreaKulit()
    {
        foreach (Transform t in areaKulit) Destroy(t.gameObject);
    }
}
