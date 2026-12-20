using System.Collections;
using UnityEngine;

// Intro logo tim (layar hitam + lencana MBG) di menu utama: tampil sekali per gim dibuka, lalu memudar.
public class LogoAwal : MonoBehaviour
{
    static bool sudahTampil;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => sudahTampil = false;

    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] float waktuTampil = 1f;
    [SerializeField] float durasiHilang = 1f;

    IEnumerator Start()
    {
        if (sudahTampil) { gameObject.SetActive(false); yield break; }   // kembali ke menu utama: tanpa intro lagi
        sudahTampil = true;
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;   // tombol menu belum bisa diketuk selama intro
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