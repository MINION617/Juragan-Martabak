using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Kontrol di dapur (baik DapurTelur maupun DapurManis), tetap di layar walau dapur digeser:
// - HP kecil (kiri bawah, opsional) membuka HP-ku, sama seperti HP di meja depan.
// - Slip / tombol cek pesanan di sebelah tombol Meja Depan membuka panel popup kertas pesanan
//   berisi nama pelanggan, teks lengkap pesanan aktif yang sedang dibuat, dan tombol Oke.
public class HpPesanan : MonoBehaviour
{
    [SerializeField] Button hpKecil;
    [SerializeField] Button slip;
    [SerializeField] RectTransform kertas;
    [SerializeField] TMP_Text isiKertas;
    [SerializeField] Button tombolOke;
    [SerializeField] bool dapurMartabakManis;
    [SerializeField, Min(0.05f)] float durasiMembesar = 0.2f;

    Vector2 posisiKertas;
    Coroutine korutinAnimasi;

    void Awake()
    {
        if (!dapurMartabakManis && GetComponent<DapurManis>() != null)
        {
            dapurMartabakManis = true;
        }

        if (kertas != null)
        {
            posisiKertas = kertas.anchoredPosition;
            kertas.gameObject.SetActive(false);
        }

        if (hpKecil != null) hpKecil.onClick.AddListener(BukaHp);
        if (slip != null) slip.onClick.AddListener(ToggleAtauBukaKertas);
        if (tombolOke != null) tombolOke.onClick.AddListener(TutupKertas);
    }

    static void BukaHp()
    {
        var hp = FindFirstObjectByType<HPkuUI>(FindObjectsInactive.Include);
        if (hp != null) hp.Buka();
    }

    public void ToggleAtauBukaKertas()
    {
        if (kertas == null) return;
        if (ToppingPrepManager.Instance != null) ToppingPrepManager.Instance.LepasTopping();

        if (kertas.gameObject.activeSelf)
        {
            TutupKertas();
            return;
        }

        PerbaruiTeksPesanan();
        if (korutinAnimasi != null) StopCoroutine(korutinAnimasi);
        korutinAnimasi = StartCoroutine(BukaKertas());
    }

    public void TutupKertas()
    {
        if (korutinAnimasi != null)
        {
            StopCoroutine(korutinAnimasi);
            korutinAnimasi = null;
        }
        if (kertas != null) kertas.gameObject.SetActive(false);
    }

    void Update()
    {
        if (kertas == null || !kertas.gameObject.activeSelf) return;
        PerbaruiTeksPesanan();
    }

    void PerbaruiTeksPesanan()
    {
        if (isiKertas == null) return;

        Pelanggan p = null;
        if (AntreanPelanggan.I != null)
        {
            var jenisDapur = dapurMartabakManis ? JenisMartabak.Manis : JenisMartabak.Telur;
            p = AntreanPelanggan.I.PelangganUntukDapur(jenisDapur);
        }

        if (p != null && p.Tokoh != null && p.Pesanan != null)
        {
            isiKertas.text = $"<b>{p.Tokoh.nama}</b>\n{p.Pesanan.kalimat}";
        }
        else
        {
            isiKertas.text = "Belum ada pesanan.";
        }
    }

    IEnumerator BukaKertas()
    {
        kertas.SetAsLastSibling();
        kertas.gameObject.SetActive(true);
        Vector2 dari = (slip != null && kertas.parent != null)
            ? (Vector2)kertas.parent.InverseTransformPoint(slip.transform.position)
            : posisiKertas;

        for (float t = 0f; t < durasiMembesar; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / durasiMembesar);
            kertas.anchoredPosition = Vector2.Lerp(dari, posisiKertas, k);
            kertas.localScale = Vector3.one * Mathf.Lerp(0.1f, 1f, k);
            yield return null;
        }
        kertas.anchoredPosition = posisiKertas;
        kertas.localScale = Vector3.one;
        korutinAnimasi = null;
    }
}
