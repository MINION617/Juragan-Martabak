using System.Collections;
using UnityEngine;

// Tampil sebentar lalu memudar. Intro logo tim (sekaliPerBuka): sekali per gim dibuka & menahan ketukan.
// Judul Juragan Martabak: memudar tiap menu utama dibuka.
public class LogoAwal : MonoBehaviour
{
    static bool sudahTampil;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => sudahTampil = false;

    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] float waktuTampil = 1f;
    [SerializeField] float durasiHilang = 1f;
    [SerializeField] bool sekaliPerBuka = true;

    IEnumerator Start()
    {
        if (sekaliPerBuka)
        {
            if (sudahTampil) { gameObject.SetActive(false); yield break; }   // kembali ke menu utama: tanpa intro lagi
            sudahTampil = true;
        }
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = sekaliPerBuka;   // intro: tombol menu belum bisa diketuk
        canvasGroup.interactable = false;

        yield return new WaitForSecondsRealtime(waktuTampil);

        float waktu = 0f;

        while (waktu < durasiHilang)
        {
            waktu += Time.unscaledDeltaTime;
            canvasGroup.alpha = 1f -
                Mathf.Clamp01(waktu / durasiHilang);

            yield return null;
        }

        canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }
}