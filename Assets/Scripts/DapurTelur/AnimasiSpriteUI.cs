using UnityEngine;
using UnityEngine.UI;

// Memutar deretan sprite terus-menerus di sebuah Image (mis. api kompor).
[RequireComponent(typeof(Image))]
public class AnimasiSpriteUI : MonoBehaviour
{
    [SerializeField] Sprite[] frame;
    [SerializeField, Min(1f)] float fps = 12f;

    Image img;

    void Awake() => img = GetComponent<Image>();

    void Update()
    {
        if (frame.Length > 0) img.sprite = frame[(int)(Time.time * fps) % frame.Length];
    }
}
