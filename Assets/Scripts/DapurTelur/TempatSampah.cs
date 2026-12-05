using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Tempat sampah dapur telur: tersembunyi di luar layar (posisinya di scene), meluncur masuk saat pemain memegang martabak atau bahan.
// Ketuk = yang dipegang ditelan tong (animasi sama dengan tong sampah dapur manis). Bahan yang dibuang tetap dibayar (rugi bahan).
[RequireComponent(typeof(Image))]
public class TempatSampah : MonoBehaviour, IPointerClickHandler
{
    [Tooltip("Posisi (anchoredPosition) saat muncul. Posisi di scene = posisi tersembunyi.")]
    [SerializeField] Vector2 posisiMuncul = new Vector2(780f, -360f);
    [SerializeField, Min(100f)] float kecepatan = 2500f;

    [Header("Animasi Masuk Mulut Tong Sampah")]
    [SerializeField] Vector2 offsetMulut = new Vector2(0f, 185f);
    [SerializeField, Min(0.15f)] float durasiBuang = 0.48f;
    [SerializeField] DataDapurTelur data;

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
        bool muncul = menelan || (p != null && (p.Martabak != null || p.Bahan != null));
        rt.anchoredPosition = Vector2.MoveTowards(rt.anchoredPosition, muncul ? posisiMuncul : posisiSembunyi, kecepatan * Time.deltaTime);
    }

    public void OnPointerClick(PointerEventData e)
    {
        var p = PeganganDapur.I;
        if (e.button != PointerEventData.InputButton.Left || p == null || menelan) return;
        if (p.Martabak != null) { StartCoroutine(Telan((RectTransform)p.LepasMartabak().transform, "Martabak dibuang")); return; }
        if (p.Bahan == null) return;
        int harga = data != null ? data.HargaBahan(p.Bahan.jenis) : 0;
        if (harga > 0) DataPemain.TambahUang(-harga);
        StartCoroutine(Telan(p.BuangBahan(), harga > 0 ? $"Bahan dibuang (-Rp {HudUang.FormatAngka(harga)})" : "Bahan dibuang"));
    }

    System.Collections.IEnumerator Telan(RectTransform objek, string pesan)
    {
        menelan = true;   // tong tetap tampil selama menelan
        yield return TongSampahInteraksi.AnimasiTelan(objek, rt, skalaAwal, offsetMulut, durasiBuang);
        menelan = false;
        PesanDapur.Tampil(pesan);
    }
}
