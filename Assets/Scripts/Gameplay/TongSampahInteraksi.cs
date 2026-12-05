using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Area Tong Sampah (TongSampah):
/// - Muncul juga saat memegang topping; klik = topping dibuang (rugi harga satu taburan).
/// - Saat adonan/martabak pada tahap apa pun di-drop ke atas TongSampah -> menjalankan animasi
///   masuk ke tengah mulut TongSampah sambil mengecil bertahap hingga 0 dan memudar sebelum dihancurkan.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(Image))]
public class TongSampahInteraksi : MonoBehaviour, IPointerClickHandler
{
    public static TongSampahInteraksi Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic() => Instance = null;

    [Header("Referensi Opsional")]
    [SerializeField] private NampanAdonanController nampanAdonan;
    [SerializeField] private TekoAdonanController tekoAdonan;

    [Header("Muncul Saat Martabak Diseret")]
    [Tooltip("Posisi (anchoredPosition) saat muncul. Posisi di scene = posisi tersembunyi (di luar layar).")]
    [SerializeField] private Vector2 posisiMuncul = new Vector2(840f, -330f);
    [SerializeField, Min(100f)] private float kecepatanMuncul = 2500f;

    [Header("Animasi Masuk Mulut Tong Sampah")]
    [SerializeField] private Vector2 offsetMulutTongSampah = new Vector2(0f, 115f);
    [SerializeField, Min(0.15f)] private float durasiAnimasiBuang = 0.48f;

    private RectTransform rectTransform;
    private Canvas rootCanvas;
    private Camera canvasCamera;
    private Vector3 skalaAwalTong;
    private Vector2 posisiSembunyi;

    private void Awake()
    {
        Instance = this;
        rectTransform = GetComponent<RectTransform>();
        skalaAwalTong = rectTransform.localScale;
        posisiSembunyi = rectTransform.anchoredPosition;

        var img = GetComponent<Image>();
        if (img != null) img.raycastTarget = true;

        var c = GetComponentInParent<Canvas>();
        if (c != null)
        {
            rootCanvas = c.rootCanvas;
            canvasCamera = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // Martabak yang sedang diseret atau sedang masuk tong ada di lapisan seret; selama itu tong tampil.
    private void Update()
    {
        var pan = KitchenPanController.Instance;
        var lapisan = pan != null ? pan.DragOverlayLayer : null;
        var tp = ToppingPrepManager.Instance;
        bool muncul = menelan || (tp != null && tp.ToppingAktif != JenisTopping.None) ||
                      (lapisan != null && lapisan.GetComponentInChildren<MartabakSurface>() != null);
        rectTransform.anchoredPosition = Vector2.MoveTowards(rectTransform.anchoredPosition, muncul ? posisiMuncul : posisiSembunyi, kecepatanMuncul * Time.deltaTime);
    }

    public bool ApakahDiAtasTongSampah(Vector2 screenPos)
    {
        if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
        return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, screenPos, canvasCamera);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        var tp = ToppingPrepManager.Instance;
        if (tp == null || tp.ToppingAktif == JenisTopping.None || menelan) return;
        int harga = tp.KonfigurasiAktif.harga;
        if (harga > 0) DataPemain.TambahUang(-harga);
        var salinan = tp.BuangTopping();
        PesanDapur.Tampil(harga > 0 ? $"Topping dibuang (-Rp {HudUang.FormatAngka(harga)})" : "Topping dibuang");
        if (salinan != null) StartCoroutine(TelanTopping(salinan));
    }

    private bool menelan;

    private IEnumerator TelanTopping(RectTransform salinan)
    {
        menelan = true;   // tong tetap tampil selama menelan
        yield return AnimasiTelan(salinan, rectTransform, skalaAwalTong, offsetMulutTongSampah, durasiAnimasiBuang);
        menelan = false;
    }

    /// <summary>
    /// Menjalankan animasi membuang adonan/martabak masuk ke mulut TongSampah sambil mengecil hingga 0.
    /// </summary>
    public void BuangObjekDenganAnimasi(RectTransform objekDibuang, Action onSelesai = null)
    {
        if (objekDibuang == null)
        {
            onSelesai?.Invoke();
            return;
        }

        StartCoroutine(KorutinMasukMulutSampah(objekDibuang, onSelesai));
    }

    private IEnumerator KorutinMasukMulutSampah(RectTransform objek, Action onSelesai)
    {
        Transform layerAtas = (KitchenPanController.Instance != null && KitchenPanController.Instance.DragOverlayLayer != null)
            ? KitchenPanController.Instance.DragOverlayLayer
            : (rootCanvas != null ? rootCanvas.transform : transform.parent);

        objek.SetParent(layerAtas, true);
        objek.SetAsLastSibling();

        yield return AnimasiTelan(objek, rectTransform, skalaAwalTong, offsetMulutTongSampah, durasiAnimasiBuang);
        onSelesai?.Invoke();
    }

    /// <summary>
    /// Animasi tong menelan objek: melengkung ke mulut tong sambil mengecil ke 0, berputar & memudar, tong memantul tipis,
    /// lalu objek dihancurkan. Dipakai bersama tong sampah dapur manis & dapur telur.
    /// </summary>
    public static IEnumerator AnimasiTelan(RectTransform objek, RectTransform tong, Vector3 skalaAwalTong, Vector2 offsetMulut, float durasi)
    {
        DataSuara.Putar(Suara.Buang);
        var cg = objek.GetComponent<CanvasGroup>();
        if (cg == null) cg = objek.gameObject.AddComponent<CanvasGroup>();
        cg.blocksRaycasts = false;
        cg.interactable = false;

        Vector3 posMulai = objek.position;
        Vector3 skalaMulai = objek.localScale;
        Quaternion rotMulai = objek.localRotation;
        float alphaMulai = cg.alpha;

        float t = 0f;
        while (t < durasi)
        {
            if (objek == null) yield break;

            t += Time.deltaTime;
            float u = Mathf.Clamp01(t / durasi);
            float uHalus = Mathf.SmoothStep(0f, 1f, u);

            Vector3 targetMulutWorld = tong.TransformPoint(offsetMulut);
            float skalaDuniaY = Mathf.Abs(tong.lossyScale.y) > 0.0001f ? Mathf.Abs(tong.lossyScale.y) : 1f;
            Vector3 lengkung = Vector3.up * (Mathf.Sin(u * Mathf.PI) * 55f * skalaDuniaY);
            objek.position = Vector3.Lerp(posMulai, targetMulutWorld, uHalus) + lengkung;

            // Mengecil bertahap dari ukuran penuh hingga 0
            objek.localScale = Vector3.Lerp(skalaMulai, Vector3.zero, uHalus * uHalus);
            objek.localRotation = rotMulai * Quaternion.Euler(0f, 0f, uHalus * 115f);
            cg.alpha = Mathf.Lerp(alphaMulai, 0f, Mathf.Pow(u, 1.5f));

            // Efek goyang tipis pada mulut tong sampah saat menelan objek
            float bounceTong = 1f + Mathf.Sin(u * Mathf.PI) * 0.05f;
            tong.localScale = new Vector3(skalaAwalTong.x * bounceTong, skalaAwalTong.y * (2f - bounceTong), skalaAwalTong.z);

            yield return null;
        }

        tong.localScale = skalaAwalTong;
        if (objek != null)
        {
            Destroy(objek.gameObject);
        }
    }
}
