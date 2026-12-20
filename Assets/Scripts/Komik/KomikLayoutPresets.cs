using UnityEngine;

/// <summary>
/// Koordinat 1:1 untuk animasi dinamis Zenless Zone Zero:
/// Panel 1 selalu mulai FULL 100% (belum terpotong), lalu menyusut & terpotong miring
/// secara halus setiap kali panel 2, 3, atau 4 masuk!
/// Koordinat Unity UI: x (0 kiri -> 1 kanan), y (0 bawah -> 1 atas).
/// </summary>
public static class KomikLayoutPresets
{
    public struct PanelRectPoly
    {
        public Vector2 anchorMin;
        public Vector2 anchorMax;
        public Vector2 tl, tr, br, bl; // sudut poligon ternormalisasi di dalam RectTransform panel
        public Vector2 entryOffset;    // offset animasi masuk (piksel)

        public static PanelRectPoly Full => new PanelRectPoly
        {
            anchorMin = new Vector2(0f, 0f),
            anchorMax = new Vector2(1f, 1f),
            tl = new Vector2(0f, 1f),
            tr = new Vector2(1f, 1f),
            br = new Vector2(1f, 0f),
            bl = new Vector2(0f, 0f),
            entryOffset = Vector2.zero
        };
    }

    public static PanelRectPoly GetTarget(LayoutHalamanKomik layout, int visibleCount, int slotIndex)
    {
        int count = Mathf.Clamp(visibleCount, 1, 4);

        switch (layout)
        {
            case LayoutHalamanKomik.TopWide3:
                return GetTopWide3(count, slotIndex);
            case LayoutHalamanKomik.Flashback3:
                return GetFlashback3(count, slotIndex);
            case LayoutHalamanKomik.BottomWide3:
                return GetBottomWide3(count, slotIndex);
            case LayoutHalamanKomik.Grid4:
                return GetGrid4(count, slotIndex);
            default:
                return PanelRectPoly.Full;
        }
    }

    // =========================================================================
    // A. TOP-WIDE 3 (L, K, K) — H1 Hal 1, H2, H3, H4, H6 Hal 1, H7, H8
    // =========================================================================
    static PanelRectPoly GetTopWide3(int count, int slot)
    {
        if (count <= 1)
        {
            if (slot == 0) return PanelRectPoly.Full;
            if (slot == 1) return new PanelRectPoly
            {
                anchorMin = new Vector2(0f, 0f), anchorMax = new Vector2(1f, 0.50f),
                tl = new Vector2(0f, 0.91f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
                entryOffset = new Vector2(0f, -72f)
            };
            return new PanelRectPoly
            {
                anchorMin = new Vector2(0.475f, 0f), anchorMax = new Vector2(1f, 0.50f),
                tl = new Vector2(0.085f, 0.98f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
                entryOffset = new Vector2(90f, 0f)
            };
        }

        if (count == 2)
        {
            if (slot == 0) return new PanelRectPoly
            {
                anchorMin = new Vector2(0f, 0.49f), anchorMax = new Vector2(1f, 1f),
                tl = new Vector2(0f, 1f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0.09f), bl = new Vector2(0f, 0f)
            };
            if (slot == 1) return new PanelRectPoly
            {
                anchorMin = new Vector2(0f, 0f), anchorMax = new Vector2(1f, 0.50f),
                tl = new Vector2(0f, 0.91f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
                entryOffset = new Vector2(0f, -72f)
            };
            return new PanelRectPoly
            {
                anchorMin = new Vector2(0.475f, 0f), anchorMax = new Vector2(1f, 0.50f),
                tl = new Vector2(0.085f, 0.98f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
                entryOffset = new Vector2(90f, 0f)
            };
        }

        // count >= 3
        if (slot == 0) return new PanelRectPoly
        {
            anchorMin = new Vector2(0f, 0.49f), anchorMax = new Vector2(1f, 1f),
            tl = new Vector2(0f, 1f), tr = new Vector2(1f, 1f),
            br = new Vector2(1f, 0.09f), bl = new Vector2(0f, 0f)
        };
        if (slot == 1) return new PanelRectPoly
        {
            anchorMin = new Vector2(0f, 0f), anchorMax = new Vector2(0.525f, 0.50f),
            tl = new Vector2(0f, 0.91f), tr = new Vector2(1f, 0.98f),
            br = new Vector2(0.915f, 0f), bl = new Vector2(0f, 0f)
        };
        return new PanelRectPoly
        {
            anchorMin = new Vector2(0.475f, 0f), anchorMax = new Vector2(1f, 0.50f),
            tl = new Vector2(0.085f, 0.98f), tr = new Vector2(1f, 1f),
            br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
            entryOffset = new Vector2(90f, 0f)
        };
    }

    // =========================================================================
    // B. FLASHBACK 3 (kemiringan terbalik) — H1 Hal 2, H6 Hal 2, H9 Hal 2
    // =========================================================================
    static PanelRectPoly GetFlashback3(int count, int slot)
    {
        if (count <= 1)
        {
            if (slot == 0) return PanelRectPoly.Full;
            if (slot == 1) return new PanelRectPoly
            {
                anchorMin = new Vector2(0f, 0f), anchorMax = new Vector2(1f, 0.51f),
                tl = new Vector2(0f, 1f), tr = new Vector2(1f, 0.91f),
                br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
                entryOffset = new Vector2(0f, -72f)
            };
            return new PanelRectPoly
            {
                anchorMin = new Vector2(0.475f, 0f), anchorMax = new Vector2(1f, 0.51f),
                tl = new Vector2(0f, 0.94f), tr = new Vector2(1f, 0.90f),
                br = new Vector2(1f, 0f), bl = new Vector2(0.08f, 0f),
                entryOffset = new Vector2(90f, 0f)
            };
        }

        if (count == 2)
        {
            if (slot == 0) return new PanelRectPoly
            {
                anchorMin = new Vector2(0f, 0.50f), anchorMax = new Vector2(1f, 1f),
                tl = new Vector2(0f, 1f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0f), bl = new Vector2(0f, 0.09f)
            };
            if (slot == 1) return new PanelRectPoly
            {
                anchorMin = new Vector2(0f, 0f), anchorMax = new Vector2(1f, 0.51f),
                tl = new Vector2(0f, 1f), tr = new Vector2(1f, 0.91f),
                br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
                entryOffset = new Vector2(0f, -72f)
            };
            return new PanelRectPoly
            {
                anchorMin = new Vector2(0.475f, 0f), anchorMax = new Vector2(1f, 0.51f),
                tl = new Vector2(0f, 0.94f), tr = new Vector2(1f, 0.90f),
                br = new Vector2(1f, 0f), bl = new Vector2(0.08f, 0f),
                entryOffset = new Vector2(90f, 0f)
            };
        }

        // count >= 3
        if (slot == 0) return new PanelRectPoly
        {
            anchorMin = new Vector2(0f, 0.50f), anchorMax = new Vector2(1f, 1f),
            tl = new Vector2(0f, 1f), tr = new Vector2(1f, 1f),
            br = new Vector2(1f, 0f), bl = new Vector2(0f, 0.09f)
        };
        if (slot == 1) return new PanelRectPoly
        {
            anchorMin = new Vector2(0f, 0f), anchorMax = new Vector2(0.525f, 0.51f),
            tl = new Vector2(0f, 1f), tr = new Vector2(0.92f, 0.94f),
            br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f)
        };
        return new PanelRectPoly
        {
            anchorMin = new Vector2(0.475f, 0f), anchorMax = new Vector2(1f, 0.51f),
            tl = new Vector2(0f, 0.94f), tr = new Vector2(1f, 0.90f),
            br = new Vector2(1f, 0f), bl = new Vector2(0.08f, 0f),
            entryOffset = new Vector2(90f, 0f)
        };
    }

    // =========================================================================
    // C. BOTTOM-WIDE 3 (K, K, L) — Hari 5 Notifikasi!
    //    1: Full -> 2: Vertical ZZZ Split -> 3: Top 2 + Wide Bottom!
    // =========================================================================
    static PanelRectPoly GetBottomWide3(int count, int slot)
    {
        if (count <= 1)
        {
            if (slot == 0) return PanelRectPoly.Full;
            if (slot == 1) return new PanelRectPoly
            {
                anchorMin = new Vector2(0.475f, 0f), anchorMax = new Vector2(1f, 1f),
                tl = new Vector2(0.08f, 1f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
                entryOffset = new Vector2(96f, 0f)
            };
            return new PanelRectPoly
            {
                anchorMin = new Vector2(0f, 0f), anchorMax = new Vector2(1f, 0.51f),
                tl = new Vector2(0f, 0.92f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
                entryOffset = new Vector2(0f, -84f)
            };
        }

        if (count == 2)
        {
            if (slot == 0) return new PanelRectPoly
            {
                anchorMin = new Vector2(0f, 0f), anchorMax = new Vector2(0.525f, 1f),
                tl = new Vector2(0f, 1f), tr = new Vector2(1f, 1f),
                br = new Vector2(0.92f, 0f), bl = new Vector2(0f, 0f)
            };
            if (slot == 1) return new PanelRectPoly
            {
                anchorMin = new Vector2(0.475f, 0f), anchorMax = new Vector2(1f, 1f),
                tl = new Vector2(0.08f, 1f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
                entryOffset = new Vector2(96f, 0f)
            };
            return new PanelRectPoly
            {
                anchorMin = new Vector2(0f, 0f), anchorMax = new Vector2(1f, 0.51f),
                tl = new Vector2(0f, 0.92f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
                entryOffset = new Vector2(0f, -84f)
            };
        }

        // count >= 3
        if (slot == 0) return new PanelRectPoly
        {
            anchorMin = new Vector2(0f, 0.50f), anchorMax = new Vector2(0.525f, 1f),
            tl = new Vector2(0f, 1f), tr = new Vector2(1f, 1f),
            br = new Vector2(0.92f, 0.04f), bl = new Vector2(0f, 0f)
        };
        if (slot == 1) return new PanelRectPoly
        {
            anchorMin = new Vector2(0.475f, 0.50f), anchorMax = new Vector2(1f, 1f),
            tl = new Vector2(0.08f, 1f), tr = new Vector2(1f, 1f),
            br = new Vector2(1f, 0.09f), bl = new Vector2(0f, 0.04f)
        };
        return new PanelRectPoly
        {
            anchorMin = new Vector2(0f, 0f), anchorMax = new Vector2(1f, 0.51f),
            tl = new Vector2(0f, 0.92f), tr = new Vector2(1f, 1f),
            br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
            entryOffset = new Vector2(0f, -84f)
        };
    }

    // =========================================================================
    // D. GRID 4 (K, K, K, K) — Hari 10 Pagi Festival!
    //    1: Full -> 2: Left+Right -> 3: Top2+BottomFull -> 4: Slanted 2x2!
    // =========================================================================
    static PanelRectPoly GetGrid4(int count, int slot)
    {
        if (count <= 1)
        {
            if (slot == 0) return PanelRectPoly.Full;
            if (slot == 1) return new PanelRectPoly
            {
                anchorMin = new Vector2(0.48f, 0f), anchorMax = new Vector2(1f, 1f),
                tl = new Vector2(0.07f, 1f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
                entryOffset = new Vector2(90f, 0f)
            };
            if (slot == 2) return new PanelRectPoly
            {
                anchorMin = new Vector2(0f, 0f), anchorMax = new Vector2(1f, 0.505f),
                tl = new Vector2(0f, 0.94f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
                entryOffset = new Vector2(0f, -75f)
            };
            return new PanelRectPoly
            {
                anchorMin = new Vector2(0.48f, 0f), anchorMax = new Vector2(1f, 0.505f),
                tl = new Vector2(0f, 0.97f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0f), bl = new Vector2(0.07f, 0f),
                entryOffset = new Vector2(90f, 0f)
            };
        }

        if (count == 2)
        {
            if (slot == 0) return new PanelRectPoly
            {
                anchorMin = new Vector2(0f, 0f), anchorMax = new Vector2(0.52f, 1f),
                tl = new Vector2(0f, 1f), tr = new Vector2(1f, 1f),
                br = new Vector2(0.93f, 0f), bl = new Vector2(0f, 0f)
            };
            return new PanelRectPoly
            {
                anchorMin = new Vector2(0.48f, 0f), anchorMax = new Vector2(1f, 1f),
                tl = new Vector2(0.07f, 1f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
                entryOffset = new Vector2(90f, 0f)
            };
        }

        if (count == 3)
        {
            if (slot == 0) return new PanelRectPoly
            {
                anchorMin = new Vector2(0f, 0.495f), anchorMax = new Vector2(0.52f, 1f),
                tl = new Vector2(0f, 1f), tr = new Vector2(1f, 1f),
                br = new Vector2(0.93f, 0.04f), bl = new Vector2(0f, 0f)
            };
            if (slot == 1) return new PanelRectPoly
            {
                anchorMin = new Vector2(0.48f, 0.495f), anchorMax = new Vector2(1f, 1f),
                tl = new Vector2(0.07f, 1f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0.07f), bl = new Vector2(0f, 0.04f)
            };
            return new PanelRectPoly
            {
                anchorMin = new Vector2(0f, 0f), anchorMax = new Vector2(1f, 0.505f),
                tl = new Vector2(0f, 0.94f), tr = new Vector2(1f, 1f),
                br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f),
                entryOffset = new Vector2(0f, -75f)
            };
        }

        // count >= 4
        if (slot == 0) return new PanelRectPoly
        {
            anchorMin = new Vector2(0f, 0.495f), anchorMax = new Vector2(0.52f, 1f),
            tl = new Vector2(0f, 1f), tr = new Vector2(1f, 1f),
            br = new Vector2(0.93f, 0.04f), bl = new Vector2(0f, 0f)
        };
        if (slot == 1) return new PanelRectPoly
        {
            anchorMin = new Vector2(0.48f, 0.495f), anchorMax = new Vector2(1f, 1f),
            tl = new Vector2(0.07f, 1f), tr = new Vector2(1f, 1f),
            br = new Vector2(1f, 0.07f), bl = new Vector2(0f, 0.04f)
        };
        if (slot == 2) return new PanelRectPoly
        {
            anchorMin = new Vector2(0f, 0f), anchorMax = new Vector2(0.52f, 0.505f),
            tl = new Vector2(0f, 0.94f), tr = new Vector2(0.93f, 0.97f),
            br = new Vector2(1f, 0f), bl = new Vector2(0f, 0f)
        };
        return new PanelRectPoly
        {
            anchorMin = new Vector2(0.48f, 0f), anchorMax = new Vector2(1f, 0.505f),
            tl = new Vector2(0f, 0.97f), tr = new Vector2(1f, 1f),
            br = new Vector2(1f, 0f), bl = new Vector2(0.07f, 0f),
            entryOffset = new Vector2(90f, 0f)
        };
    }
}
