using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Pengelola musik latar (BGM), efek suara (SFX) & suara karakter (voice) persisten lintas scene dan station.
/// Empat jalur terpisah: bgmSource (+B untuk loop crossfade Rush), sfxSource (one-shot), sfxLoopSource (desis wajan),
/// voiceSource (monofonik; BGM otomatis turun/ducking saat karakter bicara). Slider menu dipetakan kuadratik (slider²).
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
    [Tooltip("BGM mode Santai (cerita) & menu: cozy.")]
    [SerializeField] private AudioClip bgmGameplay;
    [Tooltip("BGM mode Rush: jazz upbeat. Kosong = pakai bgmGameplay.")]
    [SerializeField] private AudioClip bgmRush;
    [SerializeField, Range(0f, 1f)] private float volumeDasarBgm = 0.35f;
    [Tooltip("Lama fade keluar & masuk saat BGM berganti (Santai <-> Rush), detik, tak terpengaruh jeda gim.")]
    [SerializeField, Range(0f, 2f)] private float fadeGantiBgm = 0.45f;

    [Header("Suara Karakter & Ducking BGM")]
    [SerializeField, Range(0f, 1f)] private float volumeVoice = 0.92f;
    [Tooltip("Faktor BGM saat karakter bicara (0.45 = turun ke 45%).")]
    [SerializeField, Range(0f, 1f)] private float faktorDuck = 0.45f;
    [SerializeField, Range(0.01f, 1f)] private float duckTurun = 0.08f;
    [SerializeField, Range(0.01f, 2f)] private float duckNaik = 0.35f;

    [Header("Loop Mulus BGM Rush")]
    [Tooltip("Lama crossfade saat lagu Rush kembali ke awal (detik). Lagu jazz cuma ±9 detik, jadi singkat saja.")]
    [SerializeField, Range(0.05f, 2f)] private float crossfadeLoopRush = 0.35f;
    [Tooltip("Ambang amplitudo untuk membuang hening di awal/akhir klip (padding encoder mp3).")]
    [SerializeField, Range(0f, 0.1f)] private float ambangSunyiLoop = 0.004f;
    [Tooltip("Potong tambahan dari ujung akhir lagu (detik), bila ekornya fade-out.")]
    [SerializeField, Range(0f, 2f)] private float potongAkhirRush = 0f;

    [Header("Komponen & Klip SFX")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip sfxButtonClick;

    private AudioSource sfxLoopSource;
    private AudioSource voiceSource;
    private float skalaVoice = 1f;
    private float duckSaatIni = 1f;          // 1 = normal, faktorDuck = sedang ducking
    private float faktorTransisi = 1f;       // fade ganti BGM
    private AudioClip targetBgm;
    private Coroutine fadeBgm;
    private Coroutine voiceTertunda;

    // Crossfade loop: dua sumber bergantian memutar klip yang sama, dijadwalkan pada jam DSP.
    private AudioSource bgmSourceB;
    private bool modeSilang;
    private AudioSource silangAktif, silangBerikut;
    private int silangMulaiSampel, silangAkhirSampel;
    private double silangTitikBerikut;      // dspTime saat sumber berikut mulai (awal crossfade)
    private double silangFadeMulai = -1;    // dspTime awal crossfade yang sedang berjalan
    private bool silangTerjadwal;
    private readonly System.Collections.Generic.Dictionary<AudioClip, Vector2Int> titikLoopCache =
        new System.Collections.Generic.Dictionary<AudioClip, Vector2Int>();
    private float skalaLoopSfx = 0.5f;

    public AudioSource BgmSource => bgmSource;
    public AudioSource SfxSource => sfxSource;
    public AudioClip BgmGameplay => bgmGameplay;
    public AudioClip BgmRush => bgmRush;
    /// <summary>BGM sesuai mode saat ini: jazz untuk Rush, cozy untuk Santai/menu.</summary>
    public AudioClip BgmSesuaiMode => GameModeManager.IsRushMode && bgmRush != null ? bgmRush : bgmGameplay;
    public AudioClip SfxButtonClick => sfxButtonClick;
    public float VolumeDasarBgm => volumeDasarBgm;
    public bool VoiceBerbunyi => voiceSource != null && voiceSource.isPlaying;

    // Slider 0..1 -> gain: dikuadratkan agar perubahan terasa merata di sepanjang slider (0 = senyap).
    private static float Kurva(float slider) { slider = Mathf.Clamp01(slider); return slider * slider; }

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

            if (bgmRush != null && Instance.bgmRush == null) Instance.bgmRush = bgmRush;
            AudioClip klipMode = Instance.BgmSesuaiMode != null ? Instance.BgmSesuaiMode : BgmSesuaiMode;
            if (klipMode != null)
            {
                Instance.PastikanBgmBerjalan(klipMode);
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
        SceneManager.sceneLoaded += SaatSceneDimuat;

        SiapkanDanPutarBgm();
        PastikanSumberSfx();
    }

    private void Start()
    {
        if (Instance != this) return;
        SinkronkanVolume();
        if (!modeSilang && bgmSource != null && bgmSource.clip != null && !bgmSource.isPlaying)
        {
            bgmSource.Play();
        }
    }

    private void LateUpdate()
    {
        if (Instance != this) return;
        if (modeSilang) PerbaruiSilang();
        // Ducking: cepat turun saat karakter bicara, pelan kembali (unscaled: tetap jalan saat dialog/jeda).
        float targetDuck = VoiceBerbunyi ? faktorDuck : 1f;
        float laju = (1f - faktorDuck) / Mathf.Max(0.01f, targetDuck < duckSaatIni ? duckTurun : duckNaik);
        duckSaatIni = Mathf.MoveTowards(duckSaatIni, targetDuck, laju * Time.unscaledDeltaTime);
        SinkronkanVolume();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= SaatSceneDimuat;
            Instance = null;
        }
    }

    // Dipanggil setelah semua Awake scene baru selesai: mode (Rush/Santai) sudah pasti terset.
    private void SaatSceneDimuat(Scene _, LoadSceneMode __)
    {
        if (Instance == this) PastikanBgmBerjalan(BgmSesuaiMode);
    }

    // Klip BGM yang sedang terdengar (null = diam).
    private AudioClip BgmTerdengar =>
        modeSilang ? (silangAktif != null && silangAktif.isPlaying ? silangAktif.clip : null)
        : bgmSource != null && bgmSource.isPlaying ? bgmSource.clip : null;

    /// <summary>Pastikan klip ini yang mengalun. Bila BGM lain sedang terdengar: fade keluar lalu fade masuk.</summary>
    public void PastikanBgmBerjalan(AudioClip klip)
    {
        if (klip == null) return;
        if (bgmSource == null) bgmSource = GetComponent<AudioSource>();
        if (bgmSource == null) return;

        if (fadeBgm != null && targetBgm == klip) return;   // sudah dalam perjalanan ke klip ini
        AudioClip sekarang = BgmTerdengar;
        if (sekarang == klip && fadeBgm == null) { GantiBgmLangsung(klip); return; }
        targetBgm = klip;
        if (fadeBgm != null) StopCoroutine(fadeBgm);
        if (sekarang == null || fadeGantiBgm <= 0f || !isActiveAndEnabled)
        {
            fadeBgm = null;
            GantiBgmLangsung(klip);
            if (isActiveAndEnabled && fadeGantiBgm > 0f) fadeBgm = StartCoroutine(FadeMasuk());
            return;
        }
        fadeBgm = StartCoroutine(FadeGanti(klip));
    }

    private System.Collections.IEnumerator FadeGanti(AudioClip klip)
    {
        while (faktorTransisi > 0f)
        {
            faktorTransisi = Mathf.MoveTowards(faktorTransisi, 0f, Time.unscaledDeltaTime / fadeGantiBgm);
            yield return null;
        }
        GantiBgmLangsung(klip);
        yield return FadeMasuk();
    }

    private System.Collections.IEnumerator FadeMasuk()
    {
        if (fadeBgm == null) faktorTransisi = 0f;   // dipanggil langsung (BGM pertama): mulai dari senyap
        while (faktorTransisi < 1f)
        {
            faktorTransisi = Mathf.MoveTowards(faktorTransisi, 1f, Time.unscaledDeltaTime / Mathf.Max(0.01f, fadeGantiBgm));
            yield return null;
        }
        fadeBgm = null;
        targetBgm = null;
    }

    private void GantiBgmLangsung(AudioClip klip)
    {
        if (klip == null || bgmSource == null) return;

        bool pakaiSilang = klip == bgmRush && BisaDiSilang(klip);
        if (pakaiSilang)
        {
            if (modeSilang && silangAktif != null && silangAktif.clip == klip && silangAktif.isPlaying) return;
            MulaiSilang(klip);
            return;
        }

        if (modeSilang) HentikanSilang();
        bgmSource.loop = true;
        SinkronkanVolume();

        if (bgmSource.clip == klip && bgmSource.isPlaying) return;

        bgmSource.clip = klip;
        bgmSource.Play();
    }

    // ---------- Crossfade loop (BGM Rush) ----------

    private bool BisaDiSilang(AudioClip klip)
    {
        return klip != null && klip.loadType == AudioClipLoadType.DecompressOnLoad && klip.length > crossfadeLoopRush * 4f;
    }

    // Cari sampel pertama & terakhir yang tidak hening (buang padding mp3), di-cache per klip.
    private Vector2Int TitikLoop(AudioClip klip)
    {
        if (titikLoopCache.TryGetValue(klip, out var hasil)) return hasil;

        int total = klip.samples, ch = Mathf.Max(1, klip.channels);
        int mulai = 0, akhir = total;
        if (klip.loadState != AudioDataLoadState.Loaded) klip.LoadAudioData();
        var data = new float[total * ch];
        if (klip.GetData(data, 0))
        {
            int i = 0;
            while (i < data.Length && Mathf.Abs(data[i]) < ambangSunyiLoop) i++;
            mulai = Mathf.Clamp(i / ch, 0, total - 1);
            int j = data.Length - 1;
            while (j > i && Mathf.Abs(data[j]) < ambangSunyiLoop) j--;
            akhir = Mathf.Clamp(j / ch + 1, mulai + 1, total);
        }
        akhir = Mathf.Max(mulai + 1, akhir - Mathf.RoundToInt(potongAkhirRush * klip.frequency));
        hasil = new Vector2Int(mulai, akhir);
        titikLoopCache[klip] = hasil;
        return hasil;
    }

    private AudioSource SiapkanSumberB()
    {
        if (bgmSourceB != null) return bgmSourceB;
        bgmSourceB = gameObject.AddComponent<AudioSource>();
        bgmSourceB.playOnAwake = false;
        bgmSourceB.loop = false;
        bgmSourceB.spatialBlend = 0f;
        bgmSourceB.priority = bgmSource.priority;
        bgmSourceB.outputAudioMixerGroup = bgmSource.outputAudioMixerGroup;
        return bgmSourceB;
    }

    private void MulaiSilang(AudioClip klip)
    {
        var titik = TitikLoop(klip);
        silangMulaiSampel = titik.x;
        silangAkhirSampel = titik.y;

        SiapkanSumberB();
        bgmSource.Stop();
        bgmSourceB.Stop();
        foreach (var s in new[] { bgmSource, bgmSourceB })
        {
            s.clip = klip;
            s.loop = false;
        }

        modeSilang = true;
        silangAktif = bgmSource;
        silangBerikut = bgmSourceB;
        silangFadeMulai = -1;
        silangTerjadwal = false;

        double mulai = AudioSettings.dspTime + 0.05;
        silangAktif.timeSamples = silangMulaiSampel;
        silangAktif.PlayScheduled(mulai);
        silangTitikBerikut = mulai + PanjangSegmen();
        SinkronkanVolume();
    }

    // Lama dari awal satu putaran sampai putaran berikut mulai (= panjang efektif - crossfade).
    private double PanjangSegmen()
    {
        double panjang = (silangAkhirSampel - silangMulaiSampel) / (double)silangAktif.clip.frequency;
        return System.Math.Max(0.5, panjang - crossfadeLoopRush);
    }

    private void PerbaruiSilang()
    {
        if (silangAktif == null || silangBerikut == null || silangAktif.clip == null) { HentikanSilang(); return; }
        double kini = AudioSettings.dspTime;

        // Jadwalkan putaran berikut ±1 detik sebelumnya agar presisi sampel.
        if (!silangTerjadwal && kini >= silangTitikBerikut - 1.0)
        {
            silangBerikut.Stop();
            silangBerikut.timeSamples = silangMulaiSampel;
            silangBerikut.volume = 0f;
            silangBerikut.PlayScheduled(silangTitikBerikut);
            silangAktif.SetScheduledEndTime(silangTitikBerikut + crossfadeLoopRush + 0.02);
            silangTerjadwal = true;
        }

        // Crossfade selesai: tukar peran sumber.
        if (silangTerjadwal && kini >= silangTitikBerikut + crossfadeLoopRush)
        {
            var lama = silangAktif;
            silangAktif = silangBerikut;
            silangBerikut = lama;
            silangFadeMulai = -1;
            silangTerjadwal = false;
            silangTitikBerikut += PanjangSegmen();
        }
        else if (silangTerjadwal && kini >= silangTitikBerikut)
        {
            silangFadeMulai = silangTitikBerikut;
        }

        // Kalau sumber aktif berhenti tak terduga (mis. hitch panjang), mulai ulang bersih.
        if (!silangAktif.isPlaying && !silangTerjadwal && kini > silangTitikBerikut - PanjangSegmen() + 0.2)
        {
            MulaiSilang(silangAktif.clip);
        }
    }

    private void HentikanSilang()
    {
        modeSilang = false;
        silangTerjadwal = false;
        silangFadeMulai = -1;
        if (bgmSourceB != null) { bgmSourceB.Stop(); bgmSourceB.clip = null; }
        if (bgmSource != null) { bgmSource.Stop(); bgmSource.loop = true; }
        silangAktif = silangBerikut = null;
    }

    public void PlaySfx(AudioClip klip, float skalaVolume = 1f)
    {
        if (klip == null) return;
        PastikanSumberSfx();
        if (sfxSource == null) return;

        // Slider SFX sudah ada di sfxSource.volume (kuadratik); di sini hanya volume per-slot.
        sfxSource.PlayOneShot(klip, Mathf.Clamp01(skalaVolume));
    }

    /// <summary>
    /// Suara karakter, monofonik (satu karakter bicara dalam satu waktu) + BGM otomatis turun.
    /// tunda: jeda (detik, unscaled) supaya tidak menumpuk dengan SFX (lonceng pintu / kasir).
    /// sela: false = dilewati bila karakter lain masih bicara (mis. sapaan); true = memotong suara lama (reaksi).
    /// </summary>
    public void PlayVoice(AudioClip klip, float skalaVolume = -1f, float tunda = 0f, bool sela = true)
    {
        if (klip == null) return;
        if (skalaVolume < 0f) skalaVolume = volumeVoice;
        if (voiceTertunda != null) { StopCoroutine(voiceTertunda); voiceTertunda = null; }
        if (tunda > 0f && isActiveAndEnabled) { voiceTertunda = StartCoroutine(VoiceSetelah(klip, skalaVolume, tunda, sela)); return; }
        PutarVoiceSekarang(klip, skalaVolume, sela);
    }

    private System.Collections.IEnumerator VoiceSetelah(AudioClip klip, float skala, float tunda, bool sela)
    {
        yield return new WaitForSecondsRealtime(tunda);
        voiceTertunda = null;
        PutarVoiceSekarang(klip, skala, sela);
    }

    private void PutarVoiceSekarang(AudioClip klip, float skala, bool sela)
    {
        PastikanSumberVoice();
        if (!sela && voiceSource.isPlaying) return;
        voiceSource.Stop();
        voiceSource.clip = klip;
        skalaVoice = Mathf.Clamp01(skala);
        SinkronkanVolume();
        voiceSource.Play();
    }

    public void HentikanVoice()
    {
        if (voiceTertunda != null) { StopCoroutine(voiceTertunda); voiceTertunda = null; }
        if (voiceSource != null) voiceSource.Stop();
    }

    private void PastikanSumberVoice()
    {
        if (voiceSource != null) return;
        voiceSource = gameObject.AddComponent<AudioSource>();
        voiceSource.playOnAwake = false;
        voiceSource.loop = false;
        voiceSource.spatialBlend = 0f;
        voiceSource.priority = 64;   // di atas SFX biasa
        if (sfxSource != null) voiceSource.outputAudioMixerGroup = sfxSource.outputAudioMixerGroup;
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

        AudioClip klipMode = BgmSesuaiMode;
        if (klipMode != null && klipMode == bgmRush && BisaDiSilang(klipMode))
        {
            PastikanBgmBerjalan(klipMode);
            return;
        }
        if (klipMode != null && bgmSource.clip != klipMode)
        {
            bgmSource.Stop();
            bgmSource.clip = klipMode;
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
            if (semua[i] != null && semua[i] != bgmSource && semua[i] != bgmSourceB && semua[i] != sfxLoopSource && semua[i] != voiceSource)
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
        sfxSource.volume = Kurva(MartabakMenuUI.SfxVolume);
    }

    private void PastikanSumberLoopSfx()
    {
        if (sfxLoopSource != null && sfxLoopSource != bgmSource && sfxLoopSource != bgmSourceB && sfxLoopSource != sfxSource && sfxLoopSource != voiceSource) return;

        sfxLoopSource = gameObject.AddComponent<AudioSource>();
        sfxLoopSource.playOnAwake = false;
        sfxLoopSource.loop = true;
        sfxLoopSource.spatialBlend = 0f;
        sfxLoopSource.volume = Mathf.Clamp01(skalaLoopSfx * Kurva(MartabakMenuUI.SfxVolume));
    }

    private void SinkronkanVolume()
    {
        if (modeSilang && silangAktif != null && silangBerikut != null)
        {
            float dasar = Mathf.Clamp01(volumeDasarBgm * Kurva(MartabakMenuUI.MusicVolume) * duckSaatIni * faktorTransisi);
            float x = 0f;
            if (silangFadeMulai >= 0)
                x = Mathf.Clamp01((float)((AudioSettings.dspTime - silangFadeMulai) / crossfadeLoopRush));
            // equal-power: total energi tetap saat dua sumber bertumpuk
            silangAktif.volume = dasar * Mathf.Cos(x * Mathf.PI * 0.5f);
            silangBerikut.volume = silangFadeMulai >= 0 ? dasar * Mathf.Sin(x * Mathf.PI * 0.5f) : 0f;
        }
        else if (bgmSource != null)
        {
            float targetBgm = Mathf.Clamp01(volumeDasarBgm * Kurva(MartabakMenuUI.MusicVolume) * duckSaatIni * faktorTransisi);
            if (!Mathf.Approximately(bgmSource.volume, targetBgm))
            {
                bgmSource.volume = targetBgm;
            }
        }

        if (sfxSource != null && sfxSource != bgmSource)
        {
            float targetSfx = Kurva(MartabakMenuUI.SfxVolume);
            if (!Mathf.Approximately(sfxSource.volume, targetSfx))
            {
                sfxSource.volume = targetSfx;
            }
        }

        if (sfxLoopSource != null)
        {
            float targetLoop = Time.timeScale <= 0f ? 0f : Mathf.Clamp01(skalaLoopSfx * Kurva(MartabakMenuUI.SfxVolume));
            if (!Mathf.Approximately(sfxLoopSource.volume, targetLoop))
            {
                sfxLoopSource.volume = targetLoop;
            }
        }

        if (voiceSource != null)
            voiceSource.volume = Mathf.Clamp01(skalaVoice * Kurva(MartabakMenuUI.SfxVolume));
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
