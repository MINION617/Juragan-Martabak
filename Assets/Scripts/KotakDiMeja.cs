using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Kotak martabak dari dapur di tengah meja depan: turun dari atas lalu mendarat. Ketuk untuk memilih, lalu ketuk pelanggan.
[RequireComponent(typeof(Image))]
public class KotakDiMeja : MonoBehaviour, IPointerClickHandler
{
    [SerializeField, Min(0.05f)] float durasiTurun = 0.45f;
    [SerializeField] Color warnaDipilih = new Color(1f, 0.92f, 0.6f);

    public static KotakDiMeja I { get; private set; }
    public bool Dipilih { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => I = null;

    Image img;
    RectTransform rt;
    Vector2 posisiMeja;

    void Awake()
    {
        I = this;
        img = GetComponent<Image>();
        rt = (RectTransform)transform;
        posisiMeja = rt.anchoredPosition;
        img.enabled = false;
        img.raycastTarget = true;
        img.alphaHitTestMinimumThreshold = 0.1f;   // area transparan kotak tidak menghalangi ketukan ke pelanggan di belakangnya (tekstur harus Read/Write)
    }

    void OnDestroy() { if (I == this) I = null; }

    // shortcut: hanya satu kotak yang tampil walau KotakSiap berisi lebih; kotak berikutnya turun setelah yang ini diserahkan.
    void Update()
    {
        bool ada = KotakSiap.Daftar.Count > 0;
        if (ada && !img.enabled) StartCoroutine(Turun());
        else if (!ada && img.enabled) { img.enabled = false; Pilih(false); }
    }

    IEnumerator Turun()
    {
        img.enabled = true;
        Vector2 awal = posisiMeja + Vector2.up * 900f;
        rt.anchoredPosition = awal;
        yield return null;   // frame setelah pindah tampilan bisa panjang, jangan dihitung
        for (float t = 0f; t < durasiTurun; t += Mathf.Min(Time.deltaTime, 0.05f))
        {
            float k = t / durasiTurun;
            rt.anchoredPosition = Vector2.LerpUnclamped(awal, posisiMeja, 1f - (1f - k) * (1f - k) * (1f - k));   // melambat saat mendarat
            yield return null;
        }
        rt.anchoredPosition = posisiMeja;
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.button == PointerEventData.InputButton.Left && img.enabled) Pilih(!Dipilih);
    }

    public void Pilih(bool pilih)
    {
        Dipilih = pilih;
        img.color = pilih ? warnaDipilih : Color.white;
        rt.localScale = Vector3.one * (pilih ? 1.06f : 1f);
    }
}
