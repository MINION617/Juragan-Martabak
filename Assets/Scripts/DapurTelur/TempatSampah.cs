using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Tempat sampah dapur telur: tersembunyi di luar layar (posisinya di scene), meluncur masuk hanya saat pemain memegang martabak.
// Ketuk saat memegang martabak = martabak dibuang.
[RequireComponent(typeof(Image))]
public class TempatSampah : MonoBehaviour, IPointerClickHandler
{
    [Tooltip("Posisi (anchoredPosition) saat muncul. Posisi di scene = posisi tersembunyi.")]
    [SerializeField] Vector2 posisiMuncul = new Vector2(780f, -360f);
    [SerializeField, Min(100f)] float kecepatan = 2500f;

    RectTransform rt;
    Vector2 posisiSembunyi;

    void Awake()
    {
        rt = (RectTransform)transform;
        posisiSembunyi = rt.anchoredPosition;
    }

    void Update()
    {
        var p = PeganganDapur.I;
        var tujuan = p != null && p.Martabak != null ? posisiMuncul : posisiSembunyi;
        rt.anchoredPosition = Vector2.MoveTowards(rt.anchoredPosition, tujuan, kecepatan * Time.deltaTime);
    }

    public void OnPointerClick(PointerEventData e)
    {
        var p = PeganganDapur.I;
        if (e.button != PointerEventData.InputButton.Left || p == null || p.Martabak == null) return;
        p.BuangMartabak();
        PesanDapur.Tampil("Martabak dibuang");
    }
}
