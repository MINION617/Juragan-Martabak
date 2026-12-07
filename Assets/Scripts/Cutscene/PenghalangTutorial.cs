using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Lapisan transparan selayar di atas gim selama tutorial (anti soft-lock): ketukan hanya lolos di area target
// langkah aktif (persegi layar di "lolos"), di tempat lain ditahan dan dilaporkan lewat Diklik.
// Seretan yang sudah berjalan tidak terpengaruh (EventSystem tetap mengirim ke objek yang diseret).
[RequireComponent(typeof(Image))]
public class PenghalangTutorial : MonoBehaviour, ICanvasRaycastFilter, IPointerClickHandler
{
    public readonly List<Rect> lolos = new List<Rect>();
    public bool Aktif { get; set; }
    public event Action<Vector2> Diklik;

    void Awake()
    {
        var img = GetComponent<Image>();
        img.raycastTarget = true;
        var c = img.color; c.a = 0f; img.color = c;
    }

    public bool IsRaycastLocationValid(Vector2 layar, Camera kamera)
    {
        if (!Aktif) return false;
        for (int i = 0; i < lolos.Count; i++) if (lolos[i].Contains(layar)) return false;
        return true;
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.button == PointerEventData.InputButton.Left) Diklik?.Invoke(e.position);
    }
}
