using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Ketuk pengocok -> isian di kulit teraduk lalu kulit terlipat otomatis.
[RequireComponent(typeof(Image))]
public class Pengocok : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] RectTransform areaKulit;
    [SerializeField] Sprite spriteEfek;

    bool sibuk;

    public void OnPointerClick(PointerEventData e)
    {
        if (sibuk || e.button != PointerEventData.InputButton.Left) return;

        var m = areaKulit.GetComponentInChildren<MartabakTelur>();
        if (m == null) { Tolak("Ambil adonan dulu"); return; }
        if (m.Keadaan != MartabakTelur.Status.SiapIsi) return;
        if (m.Telur.Count == 0) { Tolak("Pecahkan telur dulu"); return; }

        PeganganDapur.I.Lepas();   // setelah diaduk tidak bisa diisi lagi
        sibuk = true;
        var img = GetComponent<Image>();
        img.enabled = false;   // pengocok "pindah" ke atas kulit selama diaduk
        m.MulaiAduk(img.sprite, spriteEfek, () => { img.enabled = true; sibuk = false; });
    }

    void Tolak(string pesan)
    {
        PesanDapur.Tampil(pesan);
        StartCoroutine(Goyang());
    }

    IEnumerator Goyang()
    {
        sibuk = true;
        for (float t = 0f; t < 0.3f; t += Time.deltaTime)
        {
            transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 60f) * 8f);
            yield return null;
        }
        transform.localRotation = Quaternion.identity;
        sibuk = false;
    }
}
