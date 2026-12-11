using System;
using System.Collections;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Kotak dialog bawah untuk cutscene: tag nama + ikon mood, teks diketik huruf demi huruf dengan blip suara,
// panah lanjut memantul, tombol Log (riwayat), Auto (lanjut sendiri) dan Skip.
// Ketuk di mana saja / Spasi / Enter: saat mengetik = tampilkan kalimat penuh, setelah selesai = lanjut.
// Komponen ini dipasang di root cutscene yang punya Image transparan selayar (penangkap ketukan).
public class DialogueUIController : MonoBehaviour, IPointerClickHandler
{
    [Serializable]
    public class GayaTokoh
    {
        public Speaker speaker;
        public Color warnaTag = new Color(0.86f, 0.36f, 0.2f);
        [Tooltip("Nada blip (1 = normal). Lebih rendah = suara lebih berat.")]
        public float nadaBlip = 1f;
    }

    [Header("Kotak dialog")]
    [SerializeField] CanvasGroup panel;
    [SerializeField] RectTransform kotak;
    [SerializeField] Image tagNama;
    [SerializeField] TMP_Text teksNama;
    [SerializeField] Image ikonMood;
    [Tooltip("Ikon mood (!!, ?, dll.) di samping tag nama. Mati = tidak pernah tampil di semua dialog.")]
    [SerializeField] bool tampilkanIkonMood = false;
    [SerializeField] TMP_Text teksDialog;
    [SerializeField] RectTransform panahLanjut;
    [SerializeField] GayaTokoh[] gaya;

    [Header("Tombol")]
    [SerializeField] Button tombolLog;
    [SerializeField] Button tombolAuto;
    [SerializeField] Button tombolSkip;
    [SerializeField] Color warnaAutoAktif = new Color(1f, 0.62f, 0.22f);
    [SerializeField] Color warnaAutoMati = Color.white;

    [Header("Log")]
    [SerializeField] GameObject panelLog;
    [SerializeField] TMP_Text isiLog;
    [SerializeField] ScrollRect gulirLog;
    [SerializeField] Button tombolTutupLog;

    [Header("Ketik & suara")]
    [SerializeField, Min(1f)] float hurufPerDetik = 40f;
    [Tooltip("Jeda tambahan setelah tanda baca . , ! ? (detik).")]
    [SerializeField, Min(0f)] float jedaTandaBaca = 0.12f;
    [SerializeField, Min(1)] int blipTiapHuruf = 2;
    [SerializeField, Range(0f, 1f)] float volumeBlip = 0.45f;
    [Tooltip("Mode Auto: jeda setelah kalimat selesai sebelum lanjut sendiri (ditambah sedikit per huruf).")]
    [SerializeField, Min(0f)] float jedaAuto = 1.2f;

    public bool Auto { get; private set; }
    public bool LogTerbuka => panelLog != null && panelLog.activeSelf;
    public event Action SkipDiminta;

    readonly StringBuilder log = new StringBuilder();
    AudioSource sumberBlip;
    AudioClip blipBawaan;
    bool lanjutDiminta;
    Vector2 posPanah, posPanel;
    bool siap;

    void Awake() => Siapkan();

    // Bisa terpanggil sebelum Awake (urutan Awake antar objek tidak tentu), jadi dibuat aman dipanggil berulang.
    void Siapkan()
    {
        if (siap) return;
        siap = true;
        sumberBlip = gameObject.AddComponent<AudioSource>();
        sumberBlip.playOnAwake = false;
        sumberBlip.spatialBlend = 0f;
        blipBawaan = BuatBlip();
        if (panahLanjut != null) posPanah = panahLanjut.anchoredPosition;
        if (panel != null) posPanel = ((RectTransform)panel.transform).anchoredPosition;
        tombolLog?.onClick.AddListener(BukaLog);
        tombolAuto?.onClick.AddListener(UbahAuto);
        tombolSkip?.onClick.AddListener(() => { Klik(); SkipDiminta?.Invoke(); });
        tombolTutupLog?.onClick.AddListener(TutupLog);
        if (panelLog != null) panelLog.SetActive(false);
        if (ikonMood != null && !tampilkanIkonMood) ikonMood.enabled = false;
        SetPanel(0f);
        PerbaruiAuto();
    }

    // ===== Panel =====

    void SetPanel(float k)
    {
        if (panel == null) return;
        panel.alpha = k;
        panel.blocksRaycasts = k > 0.5f;
        ((RectTransform)panel.transform).anchoredPosition = posPanel + Vector2.down * 60f * (1f - k);
    }

    public IEnumerator Muncul(float lama = 0.25f)
    {
        for (float t = 0f; t < lama; t += Time.unscaledDeltaTime) { SetPanel(Mulus(t / lama)); yield return null; }
        SetPanel(1f);
    }

    public IEnumerator Hilang(float lama = 0.2f)
    {
        if (panel == null || panel.alpha <= 0f) yield break;
        float awal = panel.alpha;
        for (float t = 0f; t < lama; t += Time.unscaledDeltaTime) { SetPanel(awal * (1f - t / lama)); yield return null; }
        SetPanel(0f);
    }

    static float Mulus(float k) { k = Mathf.Clamp01(k); return k * k * (3f - 2f * k); }

    // ===== Baris =====

    // Ketik satu baris lalu tunggu pemain lanjut (atau Auto). bicara(true/false) = mulut tokoh bergerak.
    public IEnumerator Tampilkan(DialogueLine baris, Action<bool> bicara)
    {
        var g = gaya != null ? gaya.FirstOrDefault(x => x.speaker == baris.speaker) : null;
        string nama = string.IsNullOrEmpty(baris.speakerDisplayName) ? baris.speaker.ToString() : baris.speakerDisplayName;
        teksNama.text = nama;
        if (tagNama != null && g != null) tagNama.color = g.warnaTag;
        if (ikonMood != null)
        {
            ikonMood.sprite = baris.moodIcon;
            ikonMood.enabled = tampilkanIkonMood && baris.moodIcon != null;
            if (ikonMood.enabled) StartCoroutine(Letup(ikonMood.rectTransform, 0.3f));
        }
        StartCoroutine(Letup(kotak, 0.18f, 0.04f));
        teksDialog.text = baris.dialogueText;
        teksDialog.maxVisibleCharacters = 0;
        teksDialog.ForceMeshUpdate();
        int total = teksDialog.textInfo.characterCount;
        if (panahLanjut != null) panahLanjut.gameObject.SetActive(false);
        log.Append("<b>").Append(nama).Append("</b>\n").Append(baris.dialogueText).Append("\n\n");

        AudioClip blip = baris.voiceCueSfx != null ? baris.voiceCueSfx : blipBawaan;
        float nada = g != null ? g.nadaBlip : 1f;
        lanjutDiminta = false;

        // mengetik
        bicara?.Invoke(true);
        float kredit = 0f;
        int tampil = 0, sejakBlip = blipTiapHuruf;
        while (tampil < total)
        {
            if (lanjutDiminta) { lanjutDiminta = false; tampil = total; break; }
            if (!LogTerbuka) kredit += Time.unscaledDeltaTime * hurufPerDetik;
            while (kredit >= 1f && tampil < total)
            {
                kredit -= 1f;
                char c = teksDialog.textInfo.characterInfo[tampil].character;
                tampil++;
                if (!char.IsWhiteSpace(c) && ++sejakBlip >= blipTiapHuruf) { sejakBlip = 0; Blip(blip, nada); }
                if (".,!?…".IndexOf(c) >= 0 && tampil < total) { kredit -= jedaTandaBaca * hurufPerDetik; break; }
            }
            teksDialog.maxVisibleCharacters = tampil;
            yield return null;
        }
        teksDialog.maxVisibleCharacters = total;
        bicara?.Invoke(false);

        // tunggu lanjut
        if (panahLanjut != null) panahLanjut.gameObject.SetActive(true);
        float tunggu = 0f, batasAuto = jedaAuto + total * 0.025f;
        while (!lanjutDiminta)
        {
            if (Auto && !LogTerbuka) { tunggu += Time.unscaledDeltaTime; if (tunggu >= batasAuto) break; }
            yield return null;
        }
        lanjutDiminta = false;
        if (panahLanjut != null) panahLanjut.gameObject.SetActive(false);
    }

    public void Lanjut()
    {
        if (LogTerbuka || panel == null || panel.alpha < 0.5f) return;
        lanjutDiminta = true;
    }

    public void OnPointerClick(PointerEventData e) => Lanjut();

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)
            {
                if (LogTerbuka) TutupLog(); else Lanjut();
            }
            if (kb.escapeKey.wasPressedThisFrame && LogTerbuka) TutupLog();
        }
        if (panahLanjut != null && panahLanjut.gameObject.activeSelf)
            panahLanjut.anchoredPosition = posPanah + Vector2.right * 7f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 6f));
    }

    // ===== Tombol =====

    void UbahAuto()
    {
        Klik();
        Auto = !Auto;
        PerbaruiAuto();
    }

    void PerbaruiAuto()
    {
        if (tombolAuto != null && tombolAuto.targetGraphic != null)
            tombolAuto.targetGraphic.color = Auto ? warnaAutoAktif : warnaAutoMati;
    }

    void BukaLog()
    {
        if (panelLog == null) return;
        Klik();
        if (isiLog != null) isiLog.text = log.Length > 0 ? log.ToString().TrimEnd() : "(belum ada percakapan)";
        panelLog.SetActive(true);
        if (gulirLog != null)
        {
            Canvas.ForceUpdateCanvases();
            gulirLog.verticalNormalizedPosition = 0f;   // langsung ke baris terbaru
        }
    }

    void TutupLog()
    {
        if (panelLog == null) return;
        Klik();
        panelLog.SetActive(false);
    }

    public void Bersihkan()
    {
        Siapkan();
        log.Clear();
        teksDialog.text = teksNama.text = "";   // jangan tampilkan kalimat percakapan sebelumnya saat kotak muncul
        if (panahLanjut != null) panahLanjut.gameObject.SetActive(false);
        if (panelLog != null) panelLog.SetActive(false);
        SetPanel(0f);
    }

    static void Klik() { if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick(); }

    // ===== Suara =====

    void Blip(AudioClip klip, float nada)
    {
        if (klip == null) return;
        sumberBlip.pitch = nada * UnityEngine.Random.Range(0.94f, 1.06f);
        sumberBlip.PlayOneShot(klip, volumeBlip * MartabakMenuUI.SfxVolume);
    }

    // Blip bawaan: nada pendek lembut (tanpa file audio).
    static AudioClip BuatBlip()
    {
        const int rate = 44100;
        int n = Mathf.RoundToInt(rate * 0.055f);
        var data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / rate;
            float env = Mathf.Min(1f, i / (rate * 0.004f)) * Mathf.Exp(-t * 55f);
            data[i] = env * 0.6f * (Mathf.Sin(2f * Mathf.PI * 560f * t) + 0.35f * Mathf.Sin(2f * Mathf.PI * 1120f * t));
        }
        var klip = AudioClip.Create("BlipDialog", n, 1, rate, false);
        klip.SetData(data, 0);
        return klip;
    }

    static float KeluarMembal(float k)
    {
        k = Mathf.Clamp01(k);
        const float c1 = 1.70158f, c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(k - 1f, 3f) + c1 * Mathf.Pow(k - 1f, 2f);
    }

    // letupan kecil (ikon mood / kotak saat baris baru)
    IEnumerator Letup(RectTransform r, float lama, float kuat = 1f)
    {
        if (r == null) yield break;
        for (float t = 0f; t < lama; t += Time.unscaledDeltaTime)
        {
            float e = KeluarMembal(t / lama);
            r.localScale = Vector3.one * (kuat >= 1f ? e : 1f - kuat + kuat * e);
            yield return null;
        }
        r.localScale = Vector3.one;
    }
}
