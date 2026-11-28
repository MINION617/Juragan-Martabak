using TMPro;
using UnityEngine;

// Pesan singkat di atas layar, misalnya "Pecahkan telur dulu".
[RequireComponent(typeof(TMP_Text))]
public class PesanDapur : MonoBehaviour
{
    const float Lama = 1.5f, Pudar = 0.3f;
    static PesanDapur aktif;

    TMP_Text teks;
    float sisa;

    void Awake()
    {
        aktif = this;
        teks = GetComponent<TMP_Text>();
        teks.text = "";
    }

    void OnDestroy()
    {
        if (aktif == this) aktif = null;
    }

    public static void Tampil(string pesan)
    {
        if (aktif == null) { Debug.Log("[Dapur] " + pesan); return; }
        aktif.teks.text = pesan;
        aktif.teks.alpha = 1f;
        aktif.sisa = Lama;
    }

    void Update()
    {
        if (sisa <= 0f) return;
        sisa -= Time.unscaledDeltaTime;
        teks.alpha = Mathf.Clamp01(sisa / Pudar);
    }
}
