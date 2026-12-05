using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Toples gula di dapur manis. Ketuk = toples terbang ke atas wajan, digoyang, gula jatuh ke adonan, lalu kembali.
/// Waktunya dinilai wajan (TerimaGula): pas saat sarang sudah banyak muncul. Toples berdenyut saat waktunya pas.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class TaburGulaController : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private WajanMasakController wajan;
    [SerializeField] private Vector2 offsetTaburDariWajan = new Vector2(50f, 125f);
    [SerializeField] private float sudutTabur = 135f;
    [SerializeField, Min(4)] private int jumlahButir = 34;
    [SerializeField] private Color warnaButir = new Color(1f, 1f, 0.96f, 1f);
    [Tooltip("Harga gula sekali tabur.")]
    [SerializeField, Min(0)] private int harga = 500;

    private RectTransform rectTransform;
    private Graphic gambar;
    private CanvasGroup canvasGroup;
    private Transform parentAsal;
    private int siblingAsal;
    private Vector2 anchoredAsal;
    private Vector3 lokalAsal;
    private Quaternion rotasiAsal;
    private bool sedangMenabur;

    private void Awake()
    {
        rectTransform = (RectTransform)transform;
        gambar = GetComponent<Graphic>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        parentAsal = transform.parent;
        siblingAsal = transform.GetSiblingIndex();
        anchoredAsal = rectTransform.anchoredPosition;
        lokalAsal = rectTransform.localPosition;
        rotasiAsal = rectTransform.localRotation;
        if (wajan == null)
        {
            foreach (var w in FindObjectsByType<WajanMasakController>())
                if (w.TipeWajan == TipeAdonan.AdonanCairManis) wajan = w;
        }
    }

    private void Update()
    {
        if (sedangMenabur || gambar == null) return;
        bool pas = wajan != null && wajan.SarangPasUntukGula;
        float denyut = pas ? 0.5f + 0.5f * Mathf.Sin(Time.time * 7f) : 0f;
        gambar.color = Color.Lerp(Color.white, new Color(1f, 0.93f, 0.6f, 1f), denyut);
        rectTransform.localScale = Vector3.one * (1f + 0.05f * denyut);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || sedangMenabur || wajan == null) return;
        if (wajan.SedangKosong) { PesanDapur.Tampil("Tuang adonan dulu"); return; }
        if (wajan.SudahDitaburGula) { PesanDapur.Tampil("Gulanya sudah ditabur"); return; }
        if (!wajan.BisaDitaburGula) { PesanDapur.Tampil("Tunggu adonan bersarang dulu"); return; }
        if (!DataPemain.Belanja(harga)) { PesanDapur.Tampil("Uang tidak cukup"); return; }
        PisauController.LepasYangDipegang();
        if (ToppingPrepManager.Instance != null) ToppingPrepManager.Instance.LepasTopping();
        StartCoroutine(SekuensTabur());
    }

    private IEnumerator SekuensTabur()
    {
        sedangMenabur = true;
        canvasGroup.blocksRaycasts = false;
        if (gambar != null) gambar.color = Color.white;
        rectTransform.localScale = Vector3.one;

        Transform layerAtas = KitchenPanController.Instance != null && KitchenPanController.Instance.DragOverlayLayer != null
            ? KitchenPanController.Instance.DragOverlayLayer : transform.parent;
        transform.SetParent(layerAtas, true);
        transform.SetAsLastSibling();

        // 1. terbang ke atas wajan sambil memiring
        var wajanRt = wajan.RectWajan;
        Vector3 posAwal = rectTransform.position;
        Quaternion rotAwal = rectTransform.rotation;
        Quaternion rotTabur = wajanRt.rotation * Quaternion.Euler(0f, 0f, sudutTabur);
        for (float t = 0f; t < 0.22f; t += Time.deltaTime)
        {
            float u = Mathf.SmoothStep(0f, 1f, t / 0.22f);
            rectTransform.position = Vector3.Lerp(posAwal, wajanRt.TransformPoint(offsetTaburDariWajan), u);
            rectTransform.rotation = Quaternion.Lerp(rotAwal, rotTabur, u);
            yield return null;
        }

        // 2. digoyang tiga kali, tiap goyangan menjatuhkan butir gula
        var m = wajan.MartabakAktif;
        for (int g = 0; g < 3; g++)
        {
            for (float t = 0f; t < 0.14f; t += Time.deltaTime)
            {
                float goyang = Mathf.Sin(t / 0.14f * Mathf.PI) * 14f;
                rectTransform.position = wajanRt.TransformPoint(offsetTaburDariWajan + new Vector2(0f, goyang));
                yield return null;
            }
            if (m != null) for (int i = 0; i < jumlahButir / 3; i++) StartCoroutine(ButirJatuh(m));
        }
        wajan.TerimaGula();
        yield return new WaitForSeconds(0.1f);

        // 3. kembali ke meja
        Vector3 posLepas = rectTransform.position;
        Quaternion rotLepas = rectTransform.rotation;
        Vector3 posTujuan = parentAsal.TransformPoint(lokalAsal);
        for (float t = 0f; t < 0.25f; t += Time.deltaTime)
        {
            float u = Mathf.SmoothStep(0f, 1f, t / 0.25f);
            rectTransform.position = Vector3.Lerp(posLepas, posTujuan, u);
            rectTransform.rotation = Quaternion.Lerp(rotLepas, parentAsal.rotation * rotasiAsal, u);
            yield return null;
        }
        transform.SetParent(parentAsal, false);
        transform.SetSiblingIndex(siblingAsal);
        rectTransform.anchoredPosition = anchoredAsal;
        rectTransform.localRotation = rotasiAsal;
        canvasGroup.blocksRaycasts = true;
        sedangMenabur = false;
    }

    // Satu butir: jatuh dari mulut toples ke titik acak di adonan, berkilau sebentar lalu meleleh (memudar).
    private IEnumerator ButirJatuh(MartabakSurface m)
    {
        var mrt = (RectTransform)m.transform;
        var img = new GameObject("ButirGula", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).GetComponent<Image>();
        img.raycastTarget = false;
        img.color = warnaButir;
        var rt = img.rectTransform;
        rt.SetParent(mrt, false);
        rt.SetAsLastSibling();
        rt.sizeDelta = Vector2.one * Random.Range(3f, 6f);
        rt.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 90f));

        Vector2 mulut = (Vector2)mrt.InverseTransformPoint(rectTransform.position) + Random.insideUnitCircle * 10f;
        float a = Random.value * Mathf.PI * 2f, d = Mathf.Sqrt(Random.value);
        Vector2 tujuan = new Vector2(Mathf.Cos(a) * d * mrt.rect.width * 0.36f, Mathf.Sin(a) * d * mrt.rect.height * 0.3f);
        float durasi = Random.Range(0.18f, 0.32f);
        for (float t = 0f; t < durasi && rt != null; t += Time.deltaTime)
        {
            float u = t / durasi;
            rt.anchoredPosition = Vector2.Lerp(mulut, tujuan, u) + Vector2.up * (1f - u) * u * 40f;
            yield return null;
        }
        if (rt == null) yield break;
        rt.anchoredPosition = tujuan;

        yield return new WaitForSeconds(Random.Range(0.6f, 1.1f));
        for (float t = 0f; t < 1.2f && img != null; t += Time.deltaTime)
        {
            var c = warnaButir;
            c.a = 1f - t / 1.2f;
            img.color = c;
            yield return null;
        }
        if (img != null) Destroy(img.gameObject);
    }
}
