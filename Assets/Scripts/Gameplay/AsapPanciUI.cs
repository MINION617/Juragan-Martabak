using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Menampilkan animasi asap panci (menggunakan clip/controller asap panci dari Assets/api/)
/// di atas wajan UI selama proses memasak berlangsung dan tetap mengepul tipis saat martabak baru diangkat.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(CanvasRenderer), typeof(Image))]
public class AsapPanciUI : MonoBehaviour
{
    public enum ModeAsap
    {
        Mati = 0,
        MemasakRingan = 1,
        MemasakPenuh = 2,
        Gosong = 3,
        SisaPanasTipis = 4
    }

    [Header("Sumber Animasi Asap")]
    [SerializeField] private Animator animatorAsap;
    [SerializeField] private SpriteRenderer jembatanSpriteRenderer;
    [SerializeField] private Sprite[] fallbackFramesAsap;
    [SerializeField, Min(1f)] private float fpsFallback = 12f;

    [Header("Pengaturan Visual")]
    [SerializeField] private float durasiSisaAsapTipis = 4f;
    [SerializeField] private Color warnaAsapNormal = new Color(1f, 1f, 1f, 1f);
    [SerializeField] private Color warnaAsapGosong = new Color(0.48f, 0.43f, 0.40f, 1f);

    private Image imageUI;
    private CanvasGroup canvasGroup;
    private ModeAsap modeSekarang = ModeAsap.Mati;
    private float targetAlpha;
    private float kecepatanAnim = 1f;
    private float sisaWaktuTipis;
    private float timerFrameFallback;

    private void Awake()
    {
        imageUI = GetComponent<Image>();
        imageUI.raycastTarget = false;
        imageUI.preserveAspect = true;

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
        canvasGroup.alpha = 0f;

        if (animatorAsap == null) animatorAsap = GetComponent<Animator>();
        if (jembatanSpriteRenderer == null) jembatanSpriteRenderer = GetComponent<SpriteRenderer>();
        if (jembatanSpriteRenderer != null)
        {
            // Matikan render di world agar hanya tampil rapi pada UI Image Canvas,
            // tetapi tetap menerima keyframe sprite dari Animator clip 'asap panci anim'.
            jembatanSpriteRenderer.enabled = false;
        }
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        if (modeSekarang == ModeAsap.SisaPanasTipis)
        {
            sisaWaktuTipis -= dt;
            if (sisaWaktuTipis <= 0f)
            {
                SetMode(ModeAsap.Mati);
            }
            else
            {
                float rasio = Mathf.Clamp01(sisaWaktuTipis / Mathf.Max(0.1f, durasiSisaAsapTipis));
                targetAlpha = 0.36f * rasio;
            }
        }

        canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, targetAlpha, dt * 1.6f);

        if (animatorAsap != null)
        {
            animatorAsap.speed = canvasGroup.alpha > 0.01f ? kecepatanAnim : 0f;
        }
    }

    private void LateUpdate()
    {
        if (canvasGroup.alpha <= 0.005f) return;

        // Sinkronkan frame dari Animator clip 'asap panci anim' (SpriteRenderer) ke UI Image
        if (jembatanSpriteRenderer != null && jembatanSpriteRenderer.sprite != null)
        {
            imageUI.sprite = jembatanSpriteRenderer.sprite;
        }
        else if (fallbackFramesAsap != null && fallbackFramesAsap.Length > 0)
        {
            timerFrameFallback += Time.deltaTime * fpsFallback * kecepatanAnim;
            int idx = Mathf.FloorToInt(timerFrameFallback) % fallbackFramesAsap.Length;
            if (fallbackFramesAsap[idx] != null)
            {
                imageUI.sprite = fallbackFramesAsap[idx];
            }
        }
    }

    public void SetMode(ModeAsap mode)
    {
        modeSekarang = mode;
        switch (mode)
        {
            case ModeAsap.Mati:
                targetAlpha = 0f;
                kecepatanAnim = 0.8f;
                break;

            case ModeAsap.MemasakRingan:
                targetAlpha = 0.58f;
                kecepatanAnim = 1f;
                imageUI.color = warnaAsapNormal;
                break;

            case ModeAsap.MemasakPenuh:
                targetAlpha = 0.86f;
                kecepatanAnim = 1.18f;
                imageUI.color = warnaAsapNormal;
                break;

            case ModeAsap.Gosong:
                targetAlpha = 0.96f;
                kecepatanAnim = 1.38f;
                imageUI.color = warnaAsapGosong;
                break;

            case ModeAsap.SisaPanasTipis:
                sisaWaktuTipis = durasiSisaAsapTipis;
                targetAlpha = 0.36f;
                kecepatanAnim = 0.9f;
                imageUI.color = warnaAsapNormal;
                break;
        }
    }
}
