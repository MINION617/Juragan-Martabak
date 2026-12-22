using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Pengelola ambience jalanan depan kedai (dipasang otomatis satu per scene bersama MainMenuCarMotion):
/// - Motor matic / ojek sesekali melintas di sela mobil dengan stereo panning kiri <-> kanan.
/// - Peluang kecil (~14%) klakson sapaan ramah ("tin-tin!") saat motor lewat di depan kedai.
/// - Loop jangkrik malam otomatis menyala lembut saat jam gim memasuki malam (>= 18.00).
/// - Otomatis teredam ke ~28% + low-pass filter saat pemain masuk ke Dapur Telur / Dapur Manis.
/// </summary>
public sealed class AmbienceJalanan : MonoBehaviour
{
    static readonly Dictionary<string, AmbienceJalanan> perScene = new Dictionary<string, AmbienceJalanan>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => perScene.Clear();

    [SerializeField, Range(0f, 1f)] float volumeMotor = 0.28f;
    [SerializeField, Range(0f, 1f)] float volumeKlakson = 0.22f;
    [SerializeField, Range(0f, 1f)] float volumeJangkrik = 0.24f;
    [SerializeField] Vector2 jedaMotorDetik = new Vector2(8.5f, 15.5f);
    [SerializeField, Range(0f, 0.5f)] float peluangKlakson = 0.14f;
    [SerializeField] float jamMalamMulai = 18f;

    AudioClip[] klipMotor;
    AudioClip[] klipKlakson;
    AudioClip klipJangkrik;

    AudioSource motorSource;
    AudioSource klaksonSource;
    AudioSource jangkrikSource;
    AudioLowPassFilter lowPass;

    GameClock jamGim;
    MainMenuCarMotion mobil;

    float hitungMundurMotor;
    bool motorSedangLewat;
    float waktuMotor, durasiMotor;
    int arahMotor = 1;
    bool akanKlakson, sudahKlakson;
    float fadeJangkrik;

    public static void PastikanAda(Scene scene)
    {
        if (!scene.IsValid()) return;
        string kunci = string.IsNullOrEmpty(scene.path) ? scene.name : scene.path;
        if (perScene.TryGetValue(kunci, out var ada) && ada != null) return;

        var go = new GameObject("AmbienceJalanan");
        SceneManager.MoveGameObjectToScene(go, scene);
        var komp = go.AddComponent<AmbienceJalanan>();
        perScene[kunci] = komp;
    }

    public static bool BolehBunyiJalanan(Scene scene)
    {
        if (KomikCutscenePlayer.Berjalan || OpeningCutsceneManager.Berjalan) return false;
        // Di GamePlay: saat gim dijeda / dialog cerita (timeScale == 0), hentikan suara kendaraan lewat.
        if (scene.name == "GamePlay" && Time.timeScale <= 0.001f) return false;
        return true;
    }

    public static float HitungFaktorVolumeJalanan(bool diDapur)
    {
        float sfx = Mathf.Clamp01(MartabakMenuUI.SfxVolume);
        float kurva = sfx * sfx;
        float redamDapur = diDapur ? 0.28f : 1f;
        float duckVoice = (AudioManager.Instance != null && AudioManager.Instance.VoiceBerbunyi) ? 0.45f : 1f;
        return kurva * redamDapur * duckVoice;
    }

    void Awake()
    {
        klipMotor = MuatDaftar("UpdateKedai/Audio/sfx_motor_lewat_01", "UpdateKedai/Audio/sfx_motor_lewat_02");
        klipKlakson = MuatDaftar("UpdateKedai/Audio/sfx_klakson_ramah_01", "UpdateKedai/Audio/sfx_klakson_ramah_02");
        klipJangkrik = Resources.Load<AudioClip>("UpdateKedai/Audio/sfx_jangkrik_malam_loop");

        motorSource = BuatSumber(false);
        klaksonSource = BuatSumber(false);
        jangkrikSource = BuatSumber(true);
        if (klipJangkrik != null) jangkrikSource.clip = klipJangkrik;

        lowPass = gameObject.AddComponent<AudioLowPassFilter>();
        lowPass.cutoffFrequency = 18000f;

        hitungMundurMotor = Random.Range(4.5f, 9f);
    }

    void Start()
    {
        jamGim = FindAnyObjectByType<GameClock>();
        mobil = FindAnyObjectByType<MainMenuCarMotion>();
    }

    void OnDestroy()
    {
        if (gameObject.scene.IsValid())
        {
            string kunci = string.IsNullOrEmpty(gameObject.scene.path) ? gameObject.scene.name : gameObject.scene.path;
            perScene.Remove(kunci);
        }
    }

    void Update()
    {
        bool boleh = BolehBunyiJalanan(gameObject.scene) && (mobil == null || !mobil.DitahanIntro);
        bool diDapur = Stasiun.I != null && Stasiun.I.DiDapur;
        float faktor = boleh ? HitungFaktorVolumeJalanan(diDapur) : 0f;

        if (lowPass != null)
            lowPass.cutoffFrequency = Mathf.MoveTowards(lowPass.cutoffFrequency, diDapur ? 650f : 18000f, Time.unscaledDeltaTime * 28000f);

        PerbaruiMotorDanKlakson(boleh, faktor);
        PerbaruiJangkrikMalam(boleh, faktor);
    }

    void PerbaruiMotorDanKlakson(bool boleh, float faktor)
    {
        if (!boleh)
        {
            if (motorSource.isPlaying) motorSource.volume = 0f;
            if (klaksonSource.isPlaying) klaksonSource.volume = 0f;
            return;
        }

        if (!motorSedangLewat)
        {
            // Hindari motor lewat persis bertumpuk di puncak mobil lewat agar jalanan terasa alami
            float lajuHitung = (mobil != null && mobil.SedangMelintas) ? 0.35f : 1f;
            hitungMundurMotor -= Time.unscaledDeltaTime * lajuHitung;
            if (hitungMundurMotor <= 0f && klipMotor.Length > 0)
            {
                var klip = klipMotor[Random.Range(0, klipMotor.Length)];
                arahMotor = Random.value < 0.5f ? 1 : -1;
                waktuMotor = 0f;
                durasiMotor = Mathf.Max(1.5f, klip.length);
                motorSedangLewat = true;
                akanKlakson = klipKlakson.Length > 0 && Random.value < peluangKlakson;
                sudahKlakson = false;

                motorSource.clip = klip;
                motorSource.pitch = Random.Range(0.95f, 1.07f);
                motorSource.panStereo = arahMotor > 0 ? -0.8f : 0.8f;
                motorSource.volume = 0f;
                motorSource.Play();
            }
            return;
        }

        waktuMotor += Time.unscaledDeltaTime;
        float u = Mathf.Clamp01(waktuMotor / durasiMotor);
        float pan = Mathf.Lerp(arahMotor > 0 ? -0.8f : 0.8f, arahMotor > 0 ? 0.8f : -0.8f, u);
        motorSource.panStereo = pan;
        motorSource.volume = Mathf.Clamp01(volumeMotor * faktor);

        if (akanKlakson && !sudahKlakson && u >= 0.42f)
        {
            sudahKlakson = true;
            var kl = klipKlakson[Random.Range(0, klipKlakson.Length)];
            klaksonSource.panStereo = pan * 0.6f;
            klaksonSource.pitch = Random.Range(0.97f, 1.04f);
            klaksonSource.volume = Mathf.Clamp01(volumeKlakson * faktor);
            klaksonSource.PlayOneShot(kl);
        }

        if (u >= 1f || !motorSource.isPlaying)
        {
            motorSedangLewat = false;
            hitungMundurMotor = Random.Range(jedaMotorDetik.x, jedaMotorDetik.y);
        }
    }

    void PerbaruiJangkrikMalam(bool boleh, float faktor)
    {
        if (klipJangkrik == null) return;

        bool malam = jamGim != null && jamGim.GameHour >= jamMalamMulai;
        float target = (boleh && malam) ? 1f : 0f;
        fadeJangkrik = Mathf.MoveTowards(fadeJangkrik, target, Time.unscaledDeltaTime * 0.65f);

        if (fadeJangkrik > 0.005f)
        {
            if (!jangkrikSource.isPlaying) jangkrikSource.Play();
            jangkrikSource.volume = Mathf.Clamp01(volumeJangkrik * fadeJangkrik * faktor);
        }
        else if (jangkrikSource.isPlaying)
        {
            jangkrikSource.Stop();
        }
    }

    AudioSource BuatSumber(bool loop)
    {
        var s = gameObject.AddComponent<AudioSource>();
        s.playOnAwake = false;
        s.loop = loop;
        s.spatialBlend = 0f;
        return s;
    }

    static AudioClip[] MuatDaftar(params string[] paths)
    {
        var list = new List<AudioClip>();
        foreach (string p in paths)
        {
            var c = Resources.Load<AudioClip>(p);
            if (c != null) list.Add(c);
        }
        return list.ToArray();
    }
}
