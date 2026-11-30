using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Panel dapur di scene DapurTelur. Scene ini dimuat bersama GamePlay (additive) dan hanya disembunyikan, bukan dimatikan,
// supaya martabak di wajan & pelanggan tetap berjalan saat pemain di meja depan.
[RequireComponent(typeof(CanvasGroup))]
public class Dapur : MonoBehaviour
{
    [Tooltip("Tombol kembali ke meja depan (Stasiun ada di scene GamePlay, jadi disambungkan lewat kode).")]
    [SerializeField] UnityEngine.UI.Button tombolKeMeja;
    [Tooltip("Kecepatan geser dapur dengan A/D atau panah kiri/kanan (px per detik), sama dengan dapur manis.")]
    [SerializeField, Min(100f)] float kecepatanKeyboard = 1500f;

    public static Dapur I { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => I = null;

    CanvasGroup grup;
    ScrollRect geser;

    void Awake()
    {
        I = this;
        grup = GetComponent<CanvasGroup>();
        geser = GetComponentInChildren<ScrollRect>(true);
        if (tombolKeMeja != null) tombolKeMeja.onClick.AddListener(() => { if (Stasiun.I != null) Stasiun.I.KeMeja(); });
    }

    void OnDestroy() { if (I == this) I = null; }

    // Dibuka sendiri tanpa GamePlay (untuk menyunting/menguji dapur) = langsung tampil.
    void Start() => Tampilkan(Stasiun.I == null || Stasiun.I.DiDapurTelur);

    void Update()
    {
        var k = Keyboard.current;
        if (k == null || geser == null || !grup.interactable) return;
        float arah = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1f : 0f) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1f : 0f);
        float sisa = geser.content.rect.width - geser.viewport.rect.width;
        if (arah == 0f || sisa <= 0f) return;
        geser.velocity = Vector2.zero;
        geser.horizontalNormalizedPosition = Mathf.Clamp01(geser.horizontalNormalizedPosition + arah * kecepatanKeyboard * Time.deltaTime / sisa);
    }

    public void Tampilkan(bool tampil)
    {
        if (grup == null) grup = GetComponent<CanvasGroup>();
        grup.alpha = tampil ? 1f : 0f;
        grup.blocksRaycasts = tampil;
        grup.interactable = tampil;
    }
}
