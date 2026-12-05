using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Taruh martabak goreng di kotak -> kotak menutup sendiri (8 frame; tutupnya turun menutupi martabak lewat RectMask2D "isi")
// -> kotak tertarik ke atas keluar layar -> layar pindah ke meja depan, tempat kotaknya diserahkan ke pelanggan.
[RequireComponent(typeof(Image))]
public class KotakMartabak : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] DataDapurTelur data;
    [SerializeField] Sprite[] frameTutup;   // kotak_tutup_01..08
    [Tooltip("Bagian dalam kotak tempat martabak berada.")]
    [SerializeField] RectMask2D isi;
    [Tooltip("Seberapa jauh tutup menutupi bagian dalam (dari atas, 0..1) di tiap frame.")]
    [SerializeField] float[] tertutupi = { 0f, 0f, 0f, 0f, 0f, 0.37f, 0.77f, 1f };
    [SerializeField, Min(0.1f)] float skalaMartabak = 0.95f;
    [SerializeField] Sprite spriteTerbuka;

    Image img;
    bool sibuk;

    void Awake() => img = GetComponent<Image>();

    public void OnPointerClick(PointerEventData e)
    {
        var p = PeganganDapur.I;
        if (sibuk || e.button != PointerEventData.InputButton.Left || p == null || p.Martabak == null) return;
        if (p.Martabak.Masak <= 0f) { PesanDapur.Tampil("Goreng dulu"); return; }

        var m = p.Martabak;
        p.TaruhMartabak(isi.transform);
        m.transform.localScale = Vector3.one * skalaMartabak;
        m.BisaDiklik(false);
        StartCoroutine(TutupLaluAntar(m));
    }

    IEnumerator TutupLaluAntar(MartabakTelur m)
    {
        DataSuara.Putar(Suara.KotakTutup);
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
        KotakSiap.Tambah(m);
        yield return new WaitForSeconds(0.3f);

        // tertarik ke atas sampai keluar layar (dipercepat)
        var rt = (RectTransform)transform;
        Vector2 awal = rt.anchoredPosition, akhir = awal + Vector2.up * 1500f;
        for (float t = 0f; t < 0.5f; t += Time.deltaTime)
        {
            float k = t / 0.5f;
            rt.anchoredPosition = Vector2.LerpUnclamped(awal, akhir, k * k);
            yield return null;
        }
        if (Stasiun.I != null) Stasiun.I.KeMeja();   // null bila dapur dibuka sendiri untuk diuji

        // kotak kosong baru siap di tempat semula untuk martabak berikutnya
        foreach (Transform t in isi.transform) Destroy(t.gameObject);
        isi.padding = Vector4.zero;
        img.sprite = spriteTerbuka;
        rt.anchoredPosition = awal;
        sibuk = false;
    }
}
