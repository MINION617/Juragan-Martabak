using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Tempat menggoreng: martabak yang ada di sini terus matang (bar kematangan) sampai diangkat.
[RequireComponent(typeof(Image))]
public class Wajan : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] DataDapurTelur data;
    [SerializeField] RectTransform bar;      // latar bar kematangan
    [SerializeField] Image isiBar;
    [SerializeField] Color warnaMentah = new Color(0.9f, 0.9f, 0.9f);
    [SerializeField] Color warnaKurangMatang = new Color(1f, 0.8f, 0.2f);
    [SerializeField] Color warnaMatang = new Color(0.35f, 0.85f, 0.3f);
    [SerializeField] Color warnaGosong = new Color(0.85f, 0.2f, 0.15f);
    [Header("Minyak")]
    [Tooltip("Lapisan minyak di dasar wajan (anak pertama, di bawah martabak).")]
    [SerializeField] Image minyak;
    [SerializeField] Sprite[] frameMinyak;     // menyebar 8 frame
    [SerializeField, Min(0.05f)] float durasiMenyebar = 0.5f;
    [Tooltip("Gelembung minyak di sekeliling martabak selama digoreng.")]
    [SerializeField] GameObject desis;

    public bool Berminyak { get; private set; }
    MartabakTelur Isi => GetComponentInChildren<MartabakTelur>();

    public void TuangMinyak()
    {
        Berminyak = true;
        StartCoroutine(MinyakMenyebar());
    }

    IEnumerator MinyakMenyebar()
    {
        var jeda = new WaitForSeconds(durasiMenyebar / frameMinyak.Length);
        foreach (var f in frameMinyak)
        {
            minyak.sprite = f;
            yield return jeda;
        }
    }

    public void OnPointerClick(PointerEventData e)
    {
        var p = PeganganDapur.I;
        if (e.button != PointerEventData.InputButton.Left || p == null || p.Martabak == null) return;
        if (Isi != null) { PesanDapur.Tampil("Wajan masih terisi"); return; }
        if (p.Martabak.Masak <= 0f)   // minyak 1x per martabak; yang sudah setengah digoreng boleh ditaruh lagi
        {
            if (!Berminyak) { PesanDapur.Tampil("Tuang minyak dulu"); return; }
            Berminyak = false;
        }
        var m = p.Martabak;
        p.TaruhMartabak(transform);
        m.Masak = m.Masak;   // langsung tampil sisi balik, tanpa menunggu frame berikutnya
        desis.transform.SetAsLastSibling();
        bar.SetAsLastSibling();
    }

    void Update()
    {
        var m = Isi;
        bar.gameObject.SetActive(m != null);
        minyak.gameObject.SetActive(Berminyak || m != null);   // minyak habis terpakai begitu martabak diangkat
        desis.SetActive(m != null);
        if (m == null) return;

        m.Masak += Time.deltaTime / data.durasiGoreng;
        isiBar.rectTransform.anchorMax = new Vector2(Mathf.Min(m.Masak, 1f), 1f);
        switch (m.Kematangan)
        {
            case Kematangan.Mentah: isiBar.color = warnaMentah; break;
            case Kematangan.KurangMatang: isiBar.color = warnaKurangMatang; break;
            case Kematangan.Matang: isiBar.color = warnaMatang; break;
            default: isiBar.color = warnaGosong; break;
        }
    }
}
