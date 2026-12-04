using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Tempat sampah dapur telur: tersembunyi di luar layar (posisinya di scene), meluncur masuk hanya saat pemain memegang martabak.
// Ketuk saat memegang martabak = martabak ditelan tong (animasi sama dengan tong sampah dapur manis).
[RequireComponent(typeof(Image))]
public class TempatSampah : MonoBehaviour, IPointerClickHandler
{
    [Tooltip("Posisi (anchoredPosition) saat muncul. Posisi di scene = posisi tersembunyi.")]
    [SerializeField] Vector2 posisiMuncul = new Vector2(780f, -360f);
    [SerializeField, Min(100f)] float kecepatan = 2500f;

    [Header("Animasi Masuk Mulut Tong Sampah")]
    [SerializeField] Vector2 offsetMulut = new Vector2(0f, 185f);
    [SerializeField, Min(0.15f)] float durasiBuang = 0.48f;

    RectTransform rt;
    Vector2 posisiSembunyi;
    Vector3 skalaAwal;
    bool menelan;

    void Awake()
    {
        rt = (RectTransform)transform;
        posisiSembunyi = rt.anchoredPosition;
        skalaAwal = rt.localScale;
    }

    void Update()
    {
        var p = PeganganDapur.I;
        bool muncul = menelan || (p != null && p.Martabak != null);
        rt.anchoredPosition = Vector2.MoveTowards(rt.anchoredPosition, muncul ? posisiMuncul : posisiSembunyi, kecepatan * Time.deltaTime);
    }

    public void OnPointerClick(PointerEventData e)
    {
        var p = PeganganDapur.I;
        if (e.button != PointerEventData.InputButton.Left || p == null || p.Martabak == null || menelan) return;
        StartCoroutine(Telan((RectTransform)p.LepasMartabak().transform));
    }

    System.Collections.IEnumerator Telan(RectTransform martabak)
    {
        menelan = true;   // tong tetap tampil selama menelan
        yield return TongSampahInteraksi.AnimasiTelan(martabak, rt, skalaAwal, offsetMulut, durasiBuang);
        menelan = false;
        PesanDapur.Tampil("Martabak dibuang");
    }
}
