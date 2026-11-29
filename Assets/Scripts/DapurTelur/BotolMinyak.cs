using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Ketuk botol -> botol terbang ke wajan, menuang, lalu kembali. Wajan jadi berminyak.
[RequireComponent(typeof(Image))]
public class BotolMinyak : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] DataDapurTelur data;
    [SerializeField] Wajan wajan;
    [SerializeField] Vector2 posisiTuang = new Vector2(110f, 170f);   // relatif terhadap wajan
    [Header("Aliran minyak")]
    [Tooltip("Image aliran (pivot di atas-tengah), anak wajan; disembunyikan saat tidak menuang.")]
    [SerializeField] Image aliran;
    [SerializeField] Sprite[] frameAliran;     // 8 frame: tetes pertama .. tetes terakhir
    [SerializeField, Min(0.1f)] float durasiAliran = 0.8f;
    [Tooltip("Mulut botol, relatif terhadap tengah botol (belum diputar).")]
    [SerializeField] Vector2 mulutBotol = new Vector2(0f, 84f);

    bool sibuk;

    public void OnPointerClick(PointerEventData e)
    {
        if (sibuk || e.button != PointerEventData.InputButton.Left) return;
        if (wajan.Berminyak) { PesanDapur.Tampil("Minyak sudah dituang"); return; }
        if (!DataPemain.Belanja(data.hargaMinyak)) { PesanDapur.Tampil("Uang tidak cukup"); return; }
        StartCoroutine(Tuang());
    }

    IEnumerator Tuang()
    {
        sibuk = true;
        var induk = transform.parent;
        int urutan = transform.GetSiblingIndex();
        Vector3 awal = transform.position;
        // pindah ke paling atas kanvas supaya tidak tertutup kompor
        transform.SetParent(GetComponentInParent<Canvas>().rootCanvas.transform, true);
        transform.SetAsLastSibling();

        Vector3 tujuan = wajan.transform.TransformPoint(posisiTuang);
        yield return Gerak(awal, tujuan, 0f, 0f, 0.3f);
        yield return Gerak(tujuan, tujuan, 0f, 110f, 0.25f);
        yield return Alirkan();
        yield return Gerak(tujuan, tujuan, 110f, 0f, 0.2f);
        yield return Gerak(tujuan, awal, 0f, 0f, 0.3f);

        transform.SetParent(induk, true);
        transform.SetSiblingIndex(urutan);
        transform.position = awal;
        sibuk = false;
    }

    // Aliran jatuh tegak dari mulut botol sampai dasar wajan; minyak mulai menyebar saat aliran menyentuh wajan (frame 4).
    IEnumerator Alirkan()
    {
        var rt = aliran.rectTransform;
        var wajanRt = (RectTransform)wajan.transform;
        Vector3 mulut = transform.TransformPoint(mulutBotol);
        Vector2 mulutLokal = wajanRt.InverseTransformPoint(mulut);
        float tinggi = Mathf.Max(20f, mulutLokal.y);   // dasar wajan = tengah wajan
        rt.SetAsLastSibling();
        rt.anchoredPosition = mulutLokal;
        rt.sizeDelta = new Vector2(tinggi / 3f, tinggi);   // gambar aliran 1:3
        aliran.gameObject.SetActive(true);
        var jeda = new WaitForSeconds(durasiAliran / frameAliran.Length);
        for (int i = 0; i < frameAliran.Length; i++)
        {
            aliran.sprite = frameAliran[i];
            if (i == 3) wajan.TuangMinyak();
            yield return jeda;
        }
        aliran.gameObject.SetActive(false);
    }

    IEnumerator Gerak(Vector3 dari, Vector3 ke, float sudutDari, float sudutKe, float durasi)
    {
        for (float t = 0f; t < durasi; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / durasi);
            transform.position = Vector3.Lerp(dari, ke, k);
            transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(sudutDari, sudutKe, k));
            yield return null;
        }
        transform.position = ke;
        transform.localRotation = Quaternion.Euler(0f, 0f, sudutKe);
    }
}
