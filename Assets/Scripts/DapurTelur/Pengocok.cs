using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Pengocok di meja: ketuk = buka layar kocok mangkuk (sama seperti mengetuk mangkuk, tapi bahan yang dipegang dilepas dulu).
[RequireComponent(typeof(Image))]
public class Pengocok : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] MangkukKocok mangkuk;

    bool sibuk;
    float sudutAwal;

    void Awake() => sudutAwal = transform.localEulerAngles.z;   // pengocok diletakkan miring di meja

    public void OnPointerClick(PointerEventData e)
    {
        if (sibuk || e.button != PointerEventData.InputButton.Left) return;
        StartCoroutine(Goyang());
        mangkuk.Kocok();
    }

    IEnumerator Goyang()
    {
        sibuk = true;
        for (float t = 0f; t < 0.3f; t += Time.deltaTime)
        {
            transform.localRotation = Quaternion.Euler(0f, 0f, sudutAwal + Mathf.Sin(t * 60f) * 8f);
            yield return null;
        }
        transform.localRotation = Quaternion.Euler(0f, 0f, sudutAwal);
        sibuk = false;
    }
}
