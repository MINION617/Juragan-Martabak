using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Panel Toko: tab kategori di kiri, deretan kartu barang yang di-scroll horizontal.
// Tab Dekorasi punya baris filter di atas kartu: Kasir / Dapur Telur / Dapur Manis / Tema (dibuat saat jalan dari tombol tab).
public class TokoUI : MonoBehaviour
{
    [SerializeField] Transform isi;                 // Content dari ScrollRect
    [SerializeField] ScrollRect scroll;
    [SerializeField] KartuItemToko prefabKartu;
    [SerializeField] Image[] tab;                   // urutan sama dengan KategoriItem
    [SerializeField] Sprite tabNormal, tabAktif;

    static readonly string[] NamaFilter = { "Kasir", "Dapur Telur", "Dapur Manis", "Tema" };
    const int FilterTema = 3;
    const float TinggiFilter = 80f;

    RectTransform barisFilter;
    Image[] filter;
    int filterAktif;
    float atasScroll;

    public void Buka()
    {
        gameObject.SetActive(true);
        tab[(int)KategoriItem.Resep].gameObject.SetActive(false);   // resep spesial belum dirancang
        PilihTab(0);
    }

    public void Tutup() => gameObject.SetActive(false);

    // int (bukan KategoriItem) agar bisa dipasang langsung di Button.onClick.
    public void PilihTab(int kategori)
    {
        for (int i = 0; i < tab.Length; i++) tab[i].sprite = i == kategori ? tabAktif : tabNormal;

        bool dekor = kategori == (int)KategoriItem.Dekorasi;
        SiapkanFilter();
        barisFilter.gameObject.SetActive(dekor);
        var rs = (RectTransform)scroll.transform;
        rs.offsetMax = new Vector2(rs.offsetMax.x, dekor ? atasScroll - TinggiFilter : atasScroll);

        var barang = DataItemToko.Semua.Where(d => (int)d.kategori == kategori);
        if (dekor && filterAktif == FilterTema)   // per tema: paket dulu, lalu bagian-bagiannya
            Isi(barang.Where(d => !string.IsNullOrEmpty(d.tema)).OrderBy(d => d.tema).ThenBy(d => d.Paket ? 0 : 1).ThenBy(d => d.name));
        else
        {
            if (dekor) barang = barang.Where(d => string.IsNullOrEmpty(d.tema) && (int)d.lokasi == filterAktif);
            Isi(barang.OrderBy(d => d.UrutanSyarat).ThenBy(d => d.name));
        }
    }

    void Isi(System.Collections.Generic.IEnumerable<DataItemToko> barang)
    {
        foreach (Transform anak in isi) Destroy(anak.gameObject);
        foreach (var item in barang) Instantiate(prefabKartu, isi).Isi(item);
        scroll.horizontalNormalizedPosition = 0f;
    }

    void PilihFilter(int f)
    {
        filterAktif = f;
        for (int i = 0; i < filter.Length; i++) filter[i].sprite = i == f ? tabAktif : tabNormal;
        PilihTab((int)KategoriItem.Dekorasi);
    }

    // Tombol filter = salinan tombol tab Dekorasi (gambar & huruf sama), diperkecil, di atas deretan kartu.
    void SiapkanFilter()
    {
        if (barisFilter != null) return;
        var rs = (RectTransform)scroll.transform;
        atasScroll = rs.offsetMax.y;

        barisFilter = new GameObject("FilterDekorasi", typeof(RectTransform)).GetComponent<RectTransform>();
        barisFilter.SetParent(rs.parent, false);
        barisFilter.anchorMin = new Vector2(rs.anchorMin.x, 1f);
        barisFilter.anchorMax = new Vector2(rs.anchorMax.x, 1f);
        barisFilter.pivot = new Vector2(0.5f, 1f);
        barisFilter.offsetMin = new Vector2(rs.offsetMin.x, atasScroll - TinggiFilter + 8f);
        barisFilter.offsetMax = new Vector2(rs.offsetMax.x, atasScroll);
        var lg = barisFilter.gameObject.AddComponent<HorizontalLayoutGroup>();
        lg.spacing = 14f;
        lg.childAlignment = TextAnchor.MiddleLeft;
        lg.childControlWidth = lg.childControlHeight = true;
        lg.childForceExpandWidth = lg.childForceExpandHeight = false;

        var contoh = tab[(int)KategoriItem.Dekorasi].gameObject;
        filter = new Image[NamaFilter.Length];
        for (int i = 0; i < NamaFilter.Length; i++)
        {
            var go = Instantiate(contoh, barisFilter);
            go.name = "Filter" + NamaFilter[i].Replace(" ", "");
            var le = go.GetComponent<LayoutElement>();
            if (le == null) le = go.AddComponent<LayoutElement>();
            le.preferredWidth = 250f;
            le.preferredHeight = TinggiFilter - 8f;
            var teks = go.GetComponentInChildren<TMP_Text>();
            teks.text = NamaFilter[i];
            teks.fontSize = 30f;
            var b = go.GetComponent<Button>();
            b.onClick = new Button.ButtonClickedEvent();   // buang panggilan PilihTab bawaan salinan
            int f = i;
            b.onClick.AddListener(() => PilihFilter(f));
            filter[i] = go.GetComponent<Image>();
            filter[i].sprite = i == filterAktif ? tabAktif : tabNormal;
        }
    }
}
