using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public sealed class MainMenuCarMotion : MonoBehaviour
{
    [Header("Empat frame dari sprite sheet mobil")]
    // Roda bergerak berurutan: kiri atas, kanan atas, kiri bawah, kanan bawah.
    [SerializeField] Sprite[] frames = new Sprite[4];
    [SerializeField, Min(0.1f)] float framesPerSecond = 8f;

    [Header("Perjalanan di jalan Main Menu & GamePlay")]
    [SerializeField, Min(1f)] float speed = 350f;
    [SerializeField, Min(0f)] float passDelay = 5f;
    [SerializeField] float roadBottomY = 35f;
    [SerializeField] Vector2 carSize = new Vector2(808f, 490f);
    [SerializeField, Min(0f)] float leftOutsideMargin = 40f;
    [SerializeField, Min(0f)] float rightOutsideMargin = 40f;
    [SerializeField] bool startsMovingRight = true;
    [SerializeField] bool flipX;

    [Header("Suara Mobil Lewat (Otomatis dari Resources bila kosong)")]
    [SerializeField] AudioClip[] klipMobilLewat;
    [SerializeField, Range(0f, 1f)] float volumeMobil = 0.34f;

    /// <summary>Ditahan sementara selama kamera intro MainMenu masih di langit.</summary>
    public bool DitahanIntro { get; set; }

    /// <summary>True selama mobil sedang melintas di jalan layar.</summary>
    public bool SedangMelintas => !waitingForPass && !DitahanIntro;

    Image carImage;
    RectTransform carRect;
    RectTransform canvasRect;
    AudioSource passSource;
    AudioLowPassFilter lowPass;
    int direction;
    bool waitingForPass;
    bool hasCompletedPass;
    float waitRemaining;
    float animationTime;

    void Awake()
    {
        carImage = GetComponent<Image>();
        carRect = GetComponent<RectTransform>();
        canvasRect = GetComponentInParent<Canvas>()?.rootCanvas.GetComponent<RectTransform>();
        carImage.raycastTarget = false;

        SiapkanAudioMobil();
        AmbienceJalanan.PastikanAda(gameObject.scene);
    }

    void SiapkanAudioMobil()
    {
        if (klipMobilLewat == null || klipMobilLewat.Length == 0)
        {
            var k1 = Resources.Load<AudioClip>("UpdateKedai/Audio/sfx_mobil_lewat_01");
            var k2 = Resources.Load<AudioClip>("UpdateKedai/Audio/sfx_mobil_lewat_02");
            if (k1 != null && k2 != null) klipMobilLewat = new[] { k1, k2 };
            else if (k1 != null) klipMobilLewat = new[] { k1 };
        }

        passSource = GetComponent<AudioSource>();
        if (passSource == null) passSource = gameObject.AddComponent<AudioSource>();
        passSource.playOnAwake = false;
        passSource.loop = false;
        passSource.spatialBlend = 0f;

        lowPass = GetComponent<AudioLowPassFilter>();
        if (lowPass == null) lowPass = gameObject.AddComponent<AudioLowPassFilter>();
        lowPass.cutoffFrequency = 18000f;
    }

    void OnEnable()
    {
        if (!carRect) carRect = GetComponent<RectTransform>();
        if (!carImage) carImage = GetComponent<Image>();
        if (!canvasRect) canvasRect = GetComponentInParent<Canvas>()?.rootCanvas.GetComponent<RectTransform>();
        direction = startsMovingRight ? 1 : -1;
        waitingForPass = true;
        hasCompletedPass = false;
        waitRemaining = passDelay;
        animationTime = 0f;
        ApplySizeAndDirection();
        SetHorizontalPosition(direction > 0 ? LeftLimit() : RightLimit());
        ShowFrame(0);
    }

    void Update()
    {
        if (frames == null || frames.Length == 0 || !canvasRect) return;

        if (DitahanIntro)
        {
            SetHorizontalPosition(direction > 0 ? LeftLimit() : RightLimit());
            if (passSource != null && passSource.isPlaying) passSource.Stop();
            return;
        }

        animationTime += Time.unscaledDeltaTime;
        ShowFrame(Mathf.FloorToInt(animationTime * framesPerSecond) % frames.Length);

        if (waitingForPass)
        {
            waitRemaining -= Time.unscaledDeltaTime;
            if (waitRemaining > 0f) return;
            if (hasCompletedPass)
            {
                direction = -direction;
                ApplySizeAndDirection();
            }
            SetHorizontalPosition(direction > 0 ? LeftLimit() : RightLimit());
            waitingForPass = false;
            MulaiSuaraMelintas();
        }

        float x = carRect.anchoredPosition.x + direction * speed * Time.unscaledDeltaTime;
        float limit = direction > 0 ? RightLimit() : LeftLimit();
        if ((direction > 0 && x >= limit) || (direction < 0 && x <= limit))
        {
            x = limit;
            waitingForPass = true;
            hasCompletedPass = true;
            waitRemaining = passDelay;
        }
        SetHorizontalPosition(x);
        PerbaruiAudioPosisi(x);
    }

    void MulaiSuaraMelintas()
    {
        if (passSource == null || klipMobilLewat == null || klipMobilLewat.Length == 0) return;
        if (!AmbienceJalanan.BolehBunyiJalanan(gameObject.scene)) return;

        var klip = klipMobilLewat[Random.Range(0, klipMobilLewat.Length)];
        if (klip == null) return;

        passSource.Stop();
        passSource.clip = klip;
        passSource.pitch = Random.Range(0.94f, 1.06f);
        PerbaruiAudioPosisi(carRect.anchoredPosition.x);
        passSource.Play();
    }

    void PerbaruiAudioPosisi(float x)
    {
        if (passSource == null || !passSource.isPlaying || canvasRect == null) return;

        if (!AmbienceJalanan.BolehBunyiJalanan(gameObject.scene))
        {
            passSource.volume = 0f;
            return;
        }

        float setengahBentang = Mathf.Max(200f, RightLimit());
        float norm = Mathf.Clamp(x / setengahBentang, -1f, 1f); // -1 kiri luar .. 0 tengah .. +1 kanan luar
        passSource.panStereo = Mathf.Clamp(norm * 0.78f, -0.8f, 0.8f);

        // Kurva jarak: pelan saat baru masuk tepi layar, puncak di tengah depan kedai, lalu meluruh saat menjauh
        float kedekatan = Mathf.Cos(norm * Mathf.PI * 0.5f);
        kedekatan = Mathf.Pow(Mathf.Clamp01(kedekatan), 0.75f);

        bool diDapur = Stasiun.I != null && Stasiun.I.DiDapur;
        if (lowPass != null)
            lowPass.cutoffFrequency = Mathf.MoveTowards(lowPass.cutoffFrequency, diDapur ? 640f : 18000f, Time.unscaledDeltaTime * 28000f);

        float gainMaster = AmbienceJalanan.HitungFaktorVolumeJalanan(diDapur);
        passSource.volume = Mathf.Clamp01(volumeMobil * kedekatan * gainMaster);
    }

    void ApplySizeAndDirection()
    {
        carRect.sizeDelta = new Vector2(Mathf.Max(1f, carSize.x), Mathf.Max(1f, carSize.y));
        carRect.anchoredPosition = new Vector2(carRect.anchoredPosition.x, roadBottomY);
        flipX = direction < 0;
        carRect.localScale = new Vector3(flipX ? -1f : 1f, 1f, 1f);
    }

    float LeftLimit() => -canvasRect.rect.width * .5f - carRect.rect.width * .5f - leftOutsideMargin;
    float RightLimit() => canvasRect.rect.width * .5f + carRect.rect.width * .5f + rightOutsideMargin;

    void SetHorizontalPosition(float x)
    {
        carRect.anchoredPosition = new Vector2(x, roadBottomY);
    }

    void ShowFrame(int index)
    {
        if (frames == null || frames.Length == 0) return;
        carImage.sprite = frames[index];
    }

    [ContextMenu("Pakai Ukuran & Posisi Sekarang")]
    void PakaiRectSekarang()
    {
        var r = GetComponent<RectTransform>();
        carSize = r.sizeDelta;
        roadBottomY = r.anchoredPosition.y;
    }

    void OnValidate()
    {
        speed = Mathf.Max(1f, speed);
        framesPerSecond = Mathf.Max(.1f, framesPerSecond);
        passDelay = Mathf.Max(0f, passDelay);
        carSize.x = Mathf.Max(1f, carSize.x);
        carSize.y = Mathf.Max(1f, carSize.y);
        leftOutsideMargin = Mathf.Max(0f, leftOutsideMargin);
        rightOutsideMargin = Mathf.Max(0f, rightOutsideMargin);
    }
}
