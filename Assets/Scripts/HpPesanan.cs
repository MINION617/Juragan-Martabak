using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Kontrol di dapur (scene DapurTelur), tetap di layar walau dapur digeser:
// - HP kecil (kiri bawah) membuka HP-ku, sama seperti HP di meja depan.
// - Slip pesanan (pojok kiri atas) membuka kertas yang membesar berisi apa yang diminta pelanggan yang sedang dibuatkan.
public class HpPesanan : MonoBehaviour
{
    [SerializeField] Button hpKecil;
    [SerializeField] Button slip;
    [SerializeField] RectTransform kertas;
    [SerializeField] TMP_Text isiKertas;
    [SerializeField] Button tombolOke;
    [SerializeField, Min(0.05f)] float durasiMembesar = 0.2f;

    Vector2 posisiKertas;

    void Awake()
    {
        posisiKertas = kertas.anchoredPosition;
        hpKecil.onClick.AddListener(BukaHp);
        slip.onClick.AddListener(() => StartCoroutine(BukaKertas()));
        tombolOke.onClick.AddListener(() => kertas.gameObject.SetActive(false));
        kertas.gameObject.SetActive(false);
    }

    // HP-ku ada di scene GamePlay (dimuat bersama), jadi dicari saat diketuk.
    static void BukaHp()
    {
        var hp = FindFirstObjectByType<HPkuUI>(FindObjectsInactive.Include);
        if (hp != null) hp.Buka();
    }

    void Update()
    {
        if (!kertas.gameObject.activeSelf) return;
        var p = AntreanPelanggan.I != null ? AntreanPelanggan.I.PelangganDibuat : null;
        isiKertas.text = p != null ? $"<b>{p.Tokoh.nama}</b>\n{p.Pesanan.kalimat}" : "Belum ada pesanan.";
    }

    // Kertas tumbuh dari slip ke tengah layar.
    IEnumerator BukaKertas()
    {
        kertas.gameObject.SetActive(true);
        Vector2 dari = kertas.parent.InverseTransformPoint(slip.transform.position);
        for (float t = 0f; t < durasiMembesar; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / durasiMembesar);
            kertas.anchoredPosition = Vector2.Lerp(dari, posisiKertas, k);
            kertas.localScale = Vector3.one * Mathf.Lerp(0.1f, 1f, k);
            yield return null;
        }
        kertas.anchoredPosition = posisiKertas;
        kertas.localScale = Vector3.one;
    }
}
