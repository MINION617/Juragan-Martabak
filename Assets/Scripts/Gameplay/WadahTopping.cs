using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Wadah topping statis di meja persiapan. Tetap diam di tempat saat diklik,
/// dan mengaktifkan/melepas pilihan topping di ToppingPrepManager.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class WadahTopping : MonoBehaviour, IPointerClickHandler
{
    [Header("Identitas Topping")]
    [SerializeField] private JenisTopping jenis = JenisTopping.Keju;

    [Header("Visual Feedback Saat Dipilih")]
    [SerializeField] private Image targetHighlight;
    [SerializeField] private Color warnaNormal = Color.white;
    [SerializeField] private Color warnaTerpilih = new Color(1f, 0.94f, 0.65f, 1f);
    [SerializeField] private Transform targetSkalaVisual;
    [SerializeField] private Sprite spriteGembok;
    private bool terkunci;
    [SerializeField, Min(1f)] private float skalaTerpilih = 1.08f;

    private Vector3 skalaAwal = Vector3.one;
    private bool terpilih;

    public JenisTopping Jenis => jenis;
    public bool Terpilih => terpilih;

    private void Awake()
    {
        if (targetHighlight == null) targetHighlight = GetComponent<Image>();
        if (targetSkalaVisual == null) targetSkalaVisual = transform;
        skalaAwal = targetSkalaVisual.localScale;

        var img = GetComponent<Image>();
        if (img != null) img.raycastTarget = true;
    }

    private void OnEnable()
    {
        if (ToppingPrepManager.Instance != null)
        {
            ToppingPrepManager.Instance.DaftarkanWadah(this);
        }
    }

    private void Start()
    {
        terkunci = !Pesanan.Tersedia(jenis);
        if (terkunci)
        {
            warnaNormal = GembokWadah.Redup;   // SetTerpilih(false) mengembalikan kotak ke warna ini
            if (targetHighlight != null) targetHighlight.color = warnaNormal;
            var img = GetComponent<Image>();   // gembok di gambar topping (di atas kotaknya)
            GembokWadah.Pasang(img != null ? img : targetHighlight, spriteGembok);
        }
        if (ToppingPrepManager.Instance != null)
        {
            ToppingPrepManager.Instance.DaftarkanWadah(this);
        }
    }

    private void OnDisable()
    {
        if (ToppingPrepManager.Instance != null)
        {
            ToppingPrepManager.Instance.HapusPendaftaranWadah(this);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (ToppingPrepManager.Instance == null) return;
        if (terkunci) { GembokWadah.PesanBelumPunya(Pesanan.NamaToppingManis(jenis)); return; }

        ToppingPrepManager.Instance.ToggleTopping(this);
    }

    public void SetTerpilih(bool aktif)
    {
        terpilih = aktif;
        if (targetHighlight != null)
        {
            targetHighlight.color = aktif ? warnaTerpilih : warnaNormal;
        }

        if (targetSkalaVisual != null)
        {
            targetSkalaVisual.localScale = aktif ? skalaAwal * skalaTerpilih : skalaAwal;
        }
    }
}
