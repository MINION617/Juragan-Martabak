using UnityEngine;

// Panel dapur di scene DapurTelur. Scene ini dimuat bersama GamePlay (additive) dan hanya disembunyikan, bukan dimatikan,
// supaya martabak di wajan & pelanggan tetap berjalan saat pemain di meja depan.
[RequireComponent(typeof(CanvasGroup))]
public class Dapur : MonoBehaviour
{
    [Tooltip("Tombol kembali ke meja depan (Stasiun ada di scene GamePlay, jadi disambungkan lewat kode).")]
    [SerializeField] UnityEngine.UI.Button tombolKeMeja;

    public static Dapur I { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => I = null;

    CanvasGroup grup;

    void Awake()
    {
        I = this;
        grup = GetComponent<CanvasGroup>();
        if (tombolKeMeja != null) tombolKeMeja.onClick.AddListener(() => { if (Stasiun.I != null) Stasiun.I.KeMeja(); });
    }

    void OnDestroy() { if (I == this) I = null; }

    // Dibuka sendiri tanpa GamePlay (untuk menyunting/menguji dapur) = langsung tampil.
    void Start() => Tampilkan(Stasiun.I == null || Stasiun.I.DiDapurTelur);

    public void Tampilkan(bool tampil)
    {
        if (grup == null) grup = GetComponent<CanvasGroup>();
        grup.alpha = tampil ? 1f : 0f;
        grup.blocksRaycasts = tampil;
        grup.interactable = tampil;
    }
}
