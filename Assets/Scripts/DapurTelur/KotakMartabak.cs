using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Taruh martabak goreng di kotak -> kotak menutup sendiri (8 frame). Tutupnya turun menutupi martabak lewat RectMask2D "isi".
[RequireComponent(typeof(Image))]
public class KotakMartabak : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] DataDapurTelur data;
    [SerializeField] Sprite spriteTerbuka;
    [SerializeField] Sprite[] frameTutup;   // kotak_tutup_01..08
    [Tooltip("Bagian dalam kotak tempat martabak berada.")]
    [SerializeField] RectMask2D isi;
    [Tooltip("Seberapa jauh tutup menutupi bagian dalam (dari atas, 0..1) di tiap frame.")]
    [SerializeField] float[] tertutupi = { 0f, 0f, 0f, 0f, 0f, 0.37f, 0.77f, 1f };
    [SerializeField, Min(0.1f)] float skalaMartabak = 0.95f;

    Image img;
    bool sibuk, tertutup;

    void Awake() => img = GetComponent<Image>();

    public void OnPointerClick(PointerEventData e)
    {
        var p = PeganganDapur.I;
        if (sibuk || e.button != PointerEventData.InputButton.Left || p == null) return;
        if (tertutup)
        {
            // shortcut: belum ada pesanan di dapur; ketuk kotak tertutup = kotak dianggap terkirim dan diganti kotak baru.
            if (!p.Kosong) return;
            foreach (Transform t in isi.transform) Destroy(t.gameObject);
            img.sprite = spriteTerbuka;
            isi.padding = Vector4.zero;
            tertutup = false;
            return;
        }
        if (p.Martabak == null) return;
        if (p.Martabak.Masak <= 0f) { PesanDapur.Tampil("Goreng dulu"); return; }

        var m = p.Martabak;
        p.TaruhMartabak(isi.transform);
        m.transform.localScale = Vector3.one * skalaMartabak;
        m.BisaDiklik(false);
        StartCoroutine(Tutup());
    }

    IEnumerator Tutup()
    {
        sibuk = true;
        yield return new WaitForSeconds(0.25f);
        float tinggi = isi.rectTransform.rect.height;
        var jeda = new WaitForSeconds(data.durasiTutupKotak / frameTutup.Length);
        for (int i = 0; i < frameTutup.Length; i++)
        {
            img.sprite = frameTutup[i];
            isi.padding = new Vector4(0f, 0f, 0f, tertutupi[i] * tinggi);   // (kiri, bawah, kanan, atas)
            yield return jeda;
        }
        tertutup = true;
        sibuk = false;
    }
}
