using UnityEngine;
using UnityEngine.UI;

// Panel dapur di scene DapurManis. Dimuat additive bersama GamePlay (sejajar dengan DapurTelur)
// dan disembunyikan menggunakan CanvasGroup agar proses memasak di wajan & kesabaran pelanggan tetap berjalan sinkron.
[DisallowMultipleComponent]
[RequireComponent(typeof(CanvasGroup))]
public class DapurManis : MonoBehaviour
{
    [Tooltip("Tombol kembali ke meja depan (Stasiun ada di scene GamePlay).")]
    [SerializeField] Button tombolKeMeja;

    [Header("Mode Standalone (Hanya Aktif Bila DapurManis Dibuka Sendiri)")]
    [SerializeField] GameObject kameraStandalone;
    [SerializeField] GameObject eventSystemStandalone;

    public static DapurManis I { get; private set; }
    public bool TampilAktif { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => I = null;

    CanvasGroup grup;

    void Awake()
    {
        I = this;
        grup = GetComponent<CanvasGroup>();
        if (tombolKeMeja != null)
        {
            tombolKeMeja.onClick.AddListener(() =>
            {
                if (Stasiun.I != null) Stasiun.I.KeMeja();
            });
        }
    }

    void OnDestroy()
    {
        if (I == this) I = null;
    }

    void Start()
    {
        bool modeStandalone = Stasiun.I == null;
        if (kameraStandalone != null) kameraStandalone.SetActive(modeStandalone);
        if (eventSystemStandalone != null) eventSystemStandalone.SetActive(modeStandalone);

        Tampilkan(modeStandalone || Stasiun.I.DiDapurManis);
    }

    public void Tampilkan(bool tampil)
    {
        if (grup == null) grup = GetComponent<CanvasGroup>();
        TampilAktif = tampil;
        grup.alpha = tampil ? 1f : 0f;
        grup.blocksRaycasts = tampil;
        grup.interactable = tampil;

        if (!tampil)
        {
            if (ToppingPrepManager.Instance != null)
            {
                ToppingPrepManager.Instance.LepasTopping();
            }
            if (PisauController.Instance != null && PisauController.Instance.SedangDipegang)
            {
                PisauController.Instance.KembalikanPisau(false);
            }
            if (MartabakSurface.MartabakDipegang != null)
            {
                MartabakSurface.MartabakDipegang.BatalPegangKlik();
            }
        }
    }
}
