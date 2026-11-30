using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Interaksi Pisau di MejaPotongDanKemasan:
/// Aktif untuk memotong ketika ada martabak Matang atau Gosong di AreaKerjaMartabak.
/// Selama pisau dipegang (diseret) muncul garis bantu diameter di martabak, dan garis pratinjau berputar mengelilingi
/// pusat mengikuti mata pisau. Pisau dilepas di atas martabak = langsung terpotong di garis itu (seperti dapur telur).
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(Image))]
public class PisauController : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Pengaturan Potong")]
    [SerializeField] private float sudutSaatMemotong = -18f;
    [SerializeField] private Vector2 offsetMataPisau = new Vector2(-80f, 0f);
    [Tooltip("Sama dengan dapur telur: sayatan_horizontal & garis_bantu_horizontal (diputar sesuai sudut potong).")]
    [SerializeField] private Sprite spriteSayatan;
    [SerializeField] private Sprite spriteGarisBantu;

    [Header("Audio & Visual Feedback")]
    [SerializeField] private AudioClip suaraPotong;
    [SerializeField, Range(0f, 1f)] private float volumeSuaraPotong = 0.65f;
    [SerializeField, Min(0.05f)] private float durasiKembali = 0.24f;

    private RectTransform rectTransform;
    private Image gambarPisau;
    private CanvasGroup canvasGroup;
    private Canvas rootCanvas;
    private RectTransform rootCanvasRect;
    private Camera canvasCamera;
    private AudioSource audioSource;

    private Transform parentAsal;
    private int siblingAsal;
    private Vector2 anchoredAsal;
    private Vector3 skalaAsal;
    private Quaternion rotasiAsal;

    private bool sedangDiseret;
    private Vector2 offsetDrag;
    private float sudutPratinjau;
    private bool adaPratinjau;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        gambarPisau = GetComponent<Image>();
        if (gambarPisau != null) gambarPisau.raycastTarget = true;

        parentAsal = transform.parent;
        siblingAsal = transform.GetSiblingIndex();
        anchoredAsal = rectTransform.anchoredPosition;
        skalaAsal = rectTransform.localScale;
        rotasiAsal = rectTransform.localRotation;

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

        var c = GetComponentInParent<Canvas>();
        if (c != null)
        {
            rootCanvas = c.rootCanvas;
            rootCanvasRect = rootCanvas.transform as RectTransform;
            canvasCamera = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;
        }

        SiapkanAudioPotong();
    }

    private void Update()
    {
        if (sedangDiseret) return;

        // Beri highlight halus pada pisau jika ada martabak siap potong di Area Kerja Tengah Meja
        var m = MartabakSurface.MartabakDiMejaKerja;
        bool aktifSiapPotong = m != null && m.BisaDipotong;
        if (gambarPisau != null)
        {
            if (aktifSiapPotong)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 4.5f);
                gambarPisau.color = Color.Lerp(Color.white, new Color(1f, 0.96f, 0.72f, 1f), pulse);
            }
            else
            {
                gambarPisau.color = Color.white;
            }
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (ToppingPrepManager.Instance != null)
        {
            ToppingPrepManager.Instance.LepasTopping();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        sedangDiseret = true;
        adaPratinjau = false;
        KitchenPanController.SedangMenyeretItem = true;

        var m = MartabakSurface.MartabakDiMejaKerja;
        if (m != null && m.BisaDipotong) m.TampilkanPanduanPotong(true, spriteGarisBantu);

        if (gambarPisau != null) gambarPisau.color = Color.white;

        Transform layerAtas = (KitchenPanController.Instance != null && KitchenPanController.Instance.DragOverlayLayer != null)
            ? KitchenPanController.Instance.DragOverlayLayer
            : (rootCanvas != null ? rootCanvas.transform : transform.parent);

        transform.SetParent(layerAtas, true);
        transform.SetAsLastSibling();
        rectTransform.localScale = skalaAsal * 1.08f;
        rectTransform.localRotation = Quaternion.Euler(0f, 0f, sudutSaatMemotong);
        canvasGroup.blocksRaycasts = false;

        if (rootCanvasRect != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rootCanvasRect, eventData.position, canvasCamera, out Vector2 pointerLokal))
        {
            Vector3 posLokal = rootCanvasRect.InverseTransformPoint(rectTransform.position);
            offsetDrag = new Vector2(posLokal.x, posLokal.y) - pointerLokal;
        }
        else
        {
            offsetDrag = Vector2.zero;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!sedangDiseret || eventData.button != PointerEventData.InputButton.Left) return;
        if (rootCanvasRect == null) return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rootCanvasRect, eventData.position, canvasCamera, out Vector2 pointerLokal))
        {
            rectTransform.position = rootCanvasRect.TransformPoint(pointerLokal + offsetDrag);
        }

        PerbaruiPratinjauPotong();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!sedangDiseret || eventData.button != PointerEventData.InputButton.Left) return;

        sedangDiseret = false;
        KitchenPanController.SedangMenyeretItem = false;
        canvasGroup.blocksRaycasts = true;

        // dilepas di atas martabak = langsung terpotong di garis pratinjau
        PerbaruiPratinjauPotong();
        var m = MartabakSurface.MartabakDiMejaKerja;
        if (m != null)
        {
            if (adaPratinjau && m.PotongDiSudut(sudutPratinjau, spriteSayatan)) MainkanSuaraPotong();
            m.TampilkanPanduanPotong(false);
        }
        adaPratinjau = false;

        StartCoroutine(AnimasiKembaliKeMejaPotong());
    }

    // Sudut garis = arah dari pusat martabak ke mata pisau. Dekat pusat sudutnya tidak stabil, jadi sudut terakhir dipakai.
    private void PerbaruiPratinjauPotong()
    {
        var martabak = MartabakSurface.MartabakDiMejaKerja;
        if (martabak == null) { adaPratinjau = false; return; }
        if (!martabak.BisaDipotong)
        {
            adaPratinjau = false;
            martabak.TampilkanPratinjauPotong(false, 0f, null);
            return;
        }

        var martabakRt = martabak.GetComponent<RectTransform>();
        Vector2 mataPisauScreen = RectTransformUtility.WorldToScreenPoint(canvasCamera, rectTransform.TransformPoint(offsetMataPisau));
        bool diAtas = RectTransformUtility.RectangleContainsScreenPoint(martabakRt, mataPisauScreen, canvasCamera);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(martabakRt, mataPisauScreen, canvasCamera, out Vector2 lokal);

        if (!diAtas)
        {
            adaPratinjau = false;
            martabak.TampilkanPratinjauPotong(false, 0f, null);
            return;
        }
        if (!martabak.DekatPusatPotong(lokal) || !adaPratinjau)
        {
            sudutPratinjau = martabak.SnapSudutPotong(martabak.SudutPotongDariTitik(lokal));
        }
        adaPratinjau = true;
        martabak.TampilkanPratinjauPotong(true, sudutPratinjau, spriteSayatan);
    }

    private IEnumerator AnimasiKembaliKeMejaPotong()
    {
        Vector3 posMulai = rectTransform.position;
        Quaternion rotMulai = rectTransform.localRotation;
        Vector3 skalaMulai = rectTransform.localScale;

        float t = 0f;
        while (t < durasiKembali)
        {
            t += Time.deltaTime;
            float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / durasiKembali));
            Vector3 posTarget = HitungPosisiWorldAsal();
            rectTransform.position = Vector3.Lerp(posMulai, posTarget, u);
            rectTransform.localRotation = Quaternion.Lerp(rotMulai, rotasiAsal, u);
            rectTransform.localScale = Vector3.Lerp(skalaMulai, skalaAsal, u);
            yield return null;
        }

        if (parentAsal != null)
        {
            transform.SetParent(parentAsal, false);
            transform.SetSiblingIndex(siblingAsal);
        }

        rectTransform.anchoredPosition = anchoredAsal;
        rectTransform.localRotation = rotasiAsal;
        rectTransform.localScale = skalaAsal;
    }

    private Vector3 HitungPosisiWorldAsal()
    {
        if (parentAsal is RectTransform parentRt)
        {
            var pSblm = transform.parent;
            var posSblm = rectTransform.position;
            transform.SetParent(parentRt, false);
            rectTransform.anchoredPosition = anchoredAsal;
            Vector3 hasil = rectTransform.position;
            transform.SetParent(pSblm, true);
            rectTransform.position = posSblm;
            return hasil;
        }
        return parentAsal != null ? parentAsal.TransformPoint(anchoredAsal) : (Vector3)anchoredAsal;
    }

    private void SiapkanAudioPotong()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        // Jika belum ada aset suara potong eksternal, sintesis suara iris pisau singkat agar selalu ada feedback audio
        if (suaraPotong == null)
        {
            int sampleRate = 22050;
            int samples = Mathf.RoundToInt(sampleRate * 0.095f);
            float[] data = new float[samples];
            System.Random rng = new System.Random(42);
            for (int i = 0; i < samples; i++)
            {
                float progress = (float)i / samples;
                float env = Mathf.Exp(-progress * 18f);
                float crisp = ((float)rng.NextDouble() * 2f - 1f) * 0.55f;
                float thud = Mathf.Sin(2f * Mathf.PI * 145f * (i / (float)sampleRate)) * 0.45f;
                data[i] = (crisp + thud) * env;
            }
            suaraPotong = AudioClip.Create("SliceSFX_Runtime", samples, 1, sampleRate, false);
            suaraPotong.SetData(data, 0);
        }
    }

    private void MainkanSuaraPotong()
    {
        if (audioSource != null && suaraPotong != null)
        {
            audioSource.pitch = Random.Range(0.94f, 1.08f);
            audioSource.PlayOneShot(suaraPotong, volumeSuaraPotong);
        }
    }
}
