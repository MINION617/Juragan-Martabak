using UnityEngine;

/// <summary>
/// Pengelola musik latar (BGM) & efek suara (SFX) persisten lintas scene dan station.
/// Menggunakan pola Singleton + DontDestroyOnLoad agar musik terus mengalir tanpa mengulang dari awal
/// maupun menumpuk ganda saat scene dimuat ulang.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic() => Instance = null;

    [Header("Komponen & Klip BGM")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioClip bgmGameplay;
    [SerializeField, Range(0f, 1f)] private float volumeDasarBgm = 0.4f;

    [Header("Komponen & Klip SFX")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip sfxButtonClick;

    private AudioSource sfxLoopSource;
    private float skalaLoopSfx = 0.5f;

    public AudioSource BgmSource => bgmSource;
    public AudioSource SfxSource => sfxSource;
    public AudioClip BgmGameplay => bgmGameplay;
    public AudioClip SfxButtonClick => sfxButtonClick;
    public float VolumeDasarBgm => volumeDasarBgm;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            var dupSources = GetComponents<AudioSource>();
            for (int i = 0; i < dupSources.Length; i++)
            {
                if (dupSources[i] != null) dupSources[i].Stop();
            }
            if (bgmSource != null) bgmSource.Stop();

            if (bgmGameplay != null)
            {
                Instance.PastikanBgmBerjalan(bgmGameplay);
            }
            if (sfxButtonClick != null && Instance.sfxButtonClick == null)
            {
                Instance.sfxButtonClick = sfxButtonClick;
            }

            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if (transform.parent != null) transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        SiapkanDanPutarBgm();
        PastikanSumberSfx();
    }

    private void Start()
    {
        if (Instance != this) return;
        SinkronkanVolume();
        if (bgmSource != null && bgmSource.clip != null && !bgmSource.isPlaying)
        {
            bgmSource.Play();
        }
    }

    private void LateUpdate()
    {
        if (Instance != this) return;
        SinkronkanVolume();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void PastikanBgmBerjalan(AudioClip klip)
    {
        if (klip == null) return;
        if (bgmSource == null) bgmSource = GetComponent<AudioSource>();
        if (bgmSource == null) return;

        bgmSource.loop = true;
        SinkronkanVolume();

        if (bgmSource.clip == klip && bgmSource.isPlaying) return;

        bgmSource.clip = klip;
        bgmSource.Play();
    }

    public void PlaySfx(AudioClip klip, float skalaVolume = 1f)
    {
        if (klip == null) return;
        PastikanSumberSfx();
        if (sfxSource == null) return;

        float vol = Mathf.Clamp01(skalaVolume * MartabakMenuUI.SfxVolume);
        sfxSource.PlayOneShot(klip, vol);
    }

    public void PlayButtonClick(AudioClip klipOverride = null, float skalaVolume = 0.85f)
    {
        AudioClip klip = klipOverride != null ? klipOverride : sfxButtonClick;
        if (klip == null) klip = BuatKlipKlikFallback();
        PlaySfx(klip, skalaVolume);
    }

    public void PutarLoopSfx(AudioClip klip, float skalaVolume = 0.5f)
    {
        if (klip == null) { HentikanLoopSfx(); return; }
        PastikanSumberLoopSfx();
        if (sfxLoopSource == null) return;

        skalaLoopSfx = Mathf.Clamp01(skalaVolume);
        if (sfxLoopSource.clip != klip) sfxLoopSource.clip = klip;
        SinkronkanVolume();
        if (!sfxLoopSource.isPlaying) sfxLoopSource.Play();
    }

    public void HentikanLoopSfx()
    {
        if (sfxLoopSource != null && sfxLoopSource.isPlaying) sfxLoopSource.Stop();
    }

    private void SiapkanDanPutarBgm()
    {
        if (bgmSource == null) bgmSource = GetComponent<AudioSource>();
        if (bgmSource == null) return;

        bgmSource.playOnAwake = true;
        bgmSource.loop = true;
        bgmSource.spatialBlend = 0f;
        SinkronkanVolume();

        if (bgmGameplay != null && bgmSource.clip == null)
        {
            bgmSource.clip = bgmGameplay;
        }

        if (bgmSource.clip != null && !bgmSource.isPlaying)
        {
            bgmSource.Play();
        }
    }

    private void PastikanSumberSfx()
    {
        if (sfxSource != null && sfxSource != bgmSource) return;

        var semua = GetComponents<AudioSource>();
        for (int i = 0; i < semua.Length; i++)
        {
            if (semua[i] != null && semua[i] != bgmSource && semua[i] != sfxLoopSource)
            {
                sfxSource = semua[i];
                break;
            }
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }

        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.spatialBlend = 0f;
        sfxSource.volume = MartabakMenuUI.SfxVolume;
    }

    private void PastikanSumberLoopSfx()
    {
        if (sfxLoopSource != null && sfxLoopSource != bgmSource && sfxLoopSource != sfxSource) return;

        sfxLoopSource = gameObject.AddComponent<AudioSource>();
        sfxLoopSource.playOnAwake = false;
        sfxLoopSource.loop = true;
        sfxLoopSource.spatialBlend = 0f;
        sfxLoopSource.volume = Mathf.Clamp01(skalaLoopSfx * MartabakMenuUI.SfxVolume);
    }

    private void SinkronkanVolume()
    {
        if (bgmSource != null)
        {
            float targetBgm = Mathf.Clamp01(volumeDasarBgm * MartabakMenuUI.MusicVolume);
            if (!Mathf.Approximately(bgmSource.volume, targetBgm))
            {
                bgmSource.volume = targetBgm;
            }
        }

        if (sfxSource != null && sfxSource != bgmSource)
        {
            float targetSfx = Mathf.Clamp01(MartabakMenuUI.SfxVolume);
            if (!Mathf.Approximately(sfxSource.volume, targetSfx))
            {
                sfxSource.volume = targetSfx;
            }
        }

        if (sfxLoopSource != null)
        {
            float targetLoop = Time.timeScale <= 0f ? 0f : Mathf.Clamp01(skalaLoopSfx * MartabakMenuUI.SfxVolume);
            if (!Mathf.Approximately(sfxLoopSource.volume, targetLoop))
            {
                sfxLoopSource.volume = targetLoop;
            }
        }
    }

    private AudioClip BuatKlipKlikFallback()
    {
        int sampleRate = 22050;
        int samples = Mathf.RoundToInt(sampleRate * 0.08f);
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = i / (float)sampleRate;
            float env = Mathf.Exp(-t * 45f);
            float freq = 540f + 300f * Mathf.Exp(-t * 55f);
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.8f;
        }
        var clip = AudioClip.Create("ButtonClickSFX_Runtime", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        sfxButtonClick = clip;
        return clip;
    }
}
