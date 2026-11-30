using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Mengelola NampanAdonan (6 bulatan adonan):
/// - Nampan tetap diam di tempat.
/// - Mengambil adonan (klik atau drag) menuju MejaPersiapan atau langsung ke KomporMartabakTelor (wajan besar)
///   di mana adonan berpindah ke tengah wajan besar dan memipih siap dimasak.
/// </summary>
[DisallowMultipleComponent]
public class NampanAdonanController : MonoBehaviour, IPointerClickHandler
{
    [Header("Referensi Nampan, Meja & Wajan Besar")]
    [SerializeField] private List<SlotAdonanBulat> daftarSlotAdonan = new List<SlotAdonanBulat>();
    [SerializeField] private RectTransform areaKerjaTarget;
    [SerializeField] private WajanMasakController wajanBesarTelor;
    [SerializeField] private Sprite spriteKulitPipih;

    [Header("Animasi Pindah & Pipih")]
    [SerializeField] private Vector2 ukuranKulitDiMeja = new Vector2(330f, 235f);
    [SerializeField, Min(0.05f)] private float durasiPindah = 0.26f;
    [SerializeField, Min(0.05f)] private float durasiMemipih = 0.22f;
    [SerializeField] private bool isiUlangOtomatisSaatHabis = false;

    private MartabakSurface martabakAktifDiMeja;
    private Camera canvasCamera;
    private bool sedangAnimasi;

    public MartabakSurface MartabakAktifDiMeja => martabakAktifDiMeja;

    public int SisaAdonan
    {
        get
        {
            int sisa = 0;
            for (int i = 0; i < daftarSlotAdonan.Count; i++)
            {
                if (daftarSlotAdonan[i] != null && daftarSlotAdonan[i].Tersedia) sisa++;
            }
            return sisa;
        }
    }

    private void Awake()
    {
        if (daftarSlotAdonan.Count == 0 && transform.parent != null)
        {
            daftarSlotAdonan.AddRange(transform.parent.GetComponentsInChildren<SlotAdonanBulat>(true));
        }

        var c = GetComponentInParent<Canvas>();
        if (c != null)
        {
            var root = c.rootCanvas;
            canvasCamera = root.renderMode == RenderMode.ScreenSpaceOverlay ? null : root.worldCamera;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (SisaAdonan == 0)
        {
            IsiUlangNampan();
        }
    }

    public void AmbilSatuAdonanKlik(SlotAdonanBulat slot)
    {
        if (slot == null || !slot.Tersedia || sedangAnimasi) return;

        if (ToppingPrepManager.Instance != null)
        {
            ToppingPrepManager.Instance.LepasTopping();
        }

        Vector3 posMulaiWorld = slot.transform.position;
        Vector2 ukuranMulai = (slot.transform as RectTransform).rect.size;
        Sprite spriteAwal = slot.SpriteAdonan;

        // Jika meja persiapan kosong -> taruh dan pipihkan di meja persiapan (bisa digeser ke wajan besar)
        if (areaKerjaTarget != null && martabakAktifDiMeja == null && MartabakSurface.MartabakDiMejaKerja == null)
        {
            slot.SetSudahDiambil(true);
            StartCoroutine(AnimasiKeMejaPersiapan(posMulaiWorld, ukuranMulai, spriteAwal));
            CekIsiUlangOtomatis();
            return;
        }

        // Jika meja persiapan sedang terisi tetapi wajan besar kosong -> langsung masuk ke wajan besar!
        if (wajanBesarTelor != null && wajanBesarTelor.SedangKosong)
        {
            slot.SetSudahDiambil(true);
            StartCoroutine(AnimasiLangsungKeWajanBesar(posMulaiWorld, ukuranMulai, spriteAwal));
            CekIsiUlangOtomatis();
        }
    }

    public void SelesaikanDragSlotAdonan(SlotAdonanBulat slot, RectTransform visualDrag, Vector2 screenPos)
    {
        if (slot == null || visualDrag == null) return;

        Vector3 posLepasWorld = visualDrag.position;
        Vector2 ukuranMulai = visualDrag.sizeDelta;
        Sprite spriteAwal = slot.SpriteAdonan;

        // 1. Cek dilepas di atas TongSampah -> animasi buang mengecil
        if (TongSampahInteraksi.Instance != null && TongSampahInteraksi.Instance.ApakahDiAtasTongSampah(screenPos))
        {
            slot.SetSudahDiambil(true);
            CekIsiUlangOtomatis();
            TongSampahInteraksi.Instance.BuangObjekDenganAnimasi(visualDrag);
            return;
        }

        // 2. Cek dilepas di atas KomporMartabakTelor (Wajan Besar)
        if (wajanBesarTelor != null && wajanBesarTelor.SedangKosong && wajanBesarTelor.ApakahTitikDiAtasWajan(screenPos))
        {
            Destroy(visualDrag.gameObject);
            slot.SetSudahDiambil(true);
            CekIsiUlangOtomatis();
            StartCoroutine(AnimasiLangsungKeWajanBesar(posLepasWorld, ukuranMulai, spriteAwal));
            return;
        }

        // 3. Cek dilepas di atas MejaPersiapan
        if (areaKerjaTarget != null && martabakAktifDiMeja == null && MartabakSurface.MartabakDiMejaKerja == null &&
            ApakahDiAtasMejaPersiapan(screenPos))
        {
            Destroy(visualDrag.gameObject);
            slot.SetSudahDiambil(true);
            CekIsiUlangOtomatis();
            StartCoroutine(AnimasiKeMejaPersiapan(posLepasWorld, ukuranMulai, spriteAwal));
            return;
        }

        // Tidak valid -> batalkan dan kembalikan ke nampan
        Destroy(visualDrag.gameObject);
    }

    public void LepasReferensiMartabakMeja(MartabakSurface m)
    {
        if (martabakAktifDiMeja == m)
        {
            martabakAktifDiMeja = null;
        }
    }

    public void IsiUlangNampan()
    {
        for (int i = 0; i < daftarSlotAdonan.Count; i++)
        {
            if (daftarSlotAdonan[i] != null)
            {
                daftarSlotAdonan[i].SetSudahDiambil(false);
            }
        }
    }

    public void HapusMartabakDiMeja()
    {
        if (martabakAktifDiMeja != null)
        {
            martabakAktifDiMeja.BuangMartabakIniKeSampah();
            martabakAktifDiMeja = null;
        }
    }

    private IEnumerator AnimasiKeMejaPersiapan(Vector3 posisiAwalWorld, Vector2 ukuranAwal, Sprite spriteBulat)
    {
        sedangAnimasi = true;

        var objekMartabak = new GameObject("AdonanMartabakTelor_Aktif",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(MartabakSurface));
        objekMartabak.transform.SetParent(areaKerjaTarget, false);

        var rt = objekMartabak.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = ukuranAwal;
        rt.position = posisiAwalWorld;

        var surface = objekMartabak.GetComponent<MartabakSurface>();
        surface.Inisialisasi(TipeAdonan.KulitPipih, spriteBulat != null ? spriteBulat : spriteKulitPipih, false, 1f);
        surface.PasangKeMeja(areaKerjaTarget, LokasiMartabak.MejaKerja);
        rt.position = posisiAwalWorld;
        martabakAktifDiMeja = surface;

        Vector2 posisiAwalLokal = rt.anchoredPosition;
        float t = 0f;
        while (t < durasiPindah)
        {
            t += Time.deltaTime;
            float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / durasiPindah));
            rt.anchoredPosition = Vector2.Lerp(posisiAwalLokal, Vector2.zero, u);
            rt.localScale = Vector3.one * (1f + Mathf.Sin(u * Mathf.PI) * 0.14f);
            yield return null;
        }

        rt.anchoredPosition = Vector2.zero;
        if (spriteKulitPipih != null)
        {
            surface.Inisialisasi(TipeAdonan.KulitPipih, spriteKulitPipih, false, 1f);
        }

        t = 0f;
        while (t < durasiMemipih)
        {
            t += Time.deltaTime;
            float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / durasiMemipih));
            rt.sizeDelta = Vector2.Lerp(ukuranAwal, ukuranKulitDiMeja, u);
            float sx = 1f + Mathf.Sin(u * Mathf.PI) * 0.12f;
            float sy = 1f - Mathf.Sin(u * Mathf.PI) * 0.08f;
            rt.localScale = new Vector3(sx, sy, 1f);
            yield return null;
        }

        rt.sizeDelta = ukuranKulitDiMeja;
        rt.localScale = Vector3.one;
        surface.SetSiapDiberiTopping(true);
        sedangAnimasi = false;
    }

    private IEnumerator AnimasiLangsungKeWajanBesar(Vector3 posisiAwalWorld, Vector2 ukuranAwal, Sprite spriteBulat)
    {
        sedangAnimasi = true;

        var objekMartabak = new GameObject("MartabakTelor_Aktif",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(MartabakSurface));
        objekMartabak.transform.SetParent(wajanBesarTelor.RectWajan, false);

        var rt = objekMartabak.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = ukuranAwal;
        rt.position = posisiAwalWorld;

        var surface = objekMartabak.GetComponent<MartabakSurface>();
        surface.Inisialisasi(TipeAdonan.KulitPipih, spriteBulat != null ? spriteBulat : spriteKulitPipih, false, 1f);

        Vector2 posAwalLokal = rt.anchoredPosition;
        Vector2 posTarget = wajanBesarTelor.OffsetPosisiMartabak;
        float t = 0f;
        while (t < durasiPindah)
        {
            t += Time.deltaTime;
            float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / durasiPindah));
            rt.anchoredPosition = Vector2.Lerp(posAwalLokal, posTarget, u);
            yield return null;
        }

        if (spriteKulitPipih != null)
        {
            surface.Inisialisasi(TipeAdonan.KulitPipih, spriteKulitPipih, false, 1f);
        }

        Vector2 sizeTarget = wajanBesarTelor.UkuranMartabakDiWajan;
        t = 0f;
        while (t < durasiMemipih)
        {
            t += Time.deltaTime;
            float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / durasiMemipih));
            rt.sizeDelta = Vector2.Lerp(ukuranAwal, sizeTarget, u);
            float sx = 1f + Mathf.Sin(u * Mathf.PI) * 0.14f;
            float sy = 1f - Mathf.Sin(u * Mathf.PI) * 0.10f;
            rt.localScale = new Vector3(sx, sy, 1f);
            yield return null;
        }

        wajanBesarTelor.MulaiProsesMemasak(surface);
        sedangAnimasi = false;
    }

    private bool ApakahDiAtasMejaPersiapan(Vector2 screenPos)
    {
        if (areaKerjaTarget != null &&
            RectTransformUtility.RectangleContainsScreenPoint(areaKerjaTarget, screenPos, canvasCamera))
        {
            return true;
        }

        var mejaGo = GameObject.Find("meja");
        if (mejaGo != null)
        {
            var mejaRt = mejaGo.GetComponent<RectTransform>();
            if (mejaRt != null && RectTransformUtility.RectangleContainsScreenPoint(mejaRt, screenPos, canvasCamera))
            {
                return true;
            }
        }
        return false;
    }

    private void CekIsiUlangOtomatis()
    {
        if (isiUlangOtomatisSaatHabis && SisaAdonan == 0)
        {
            IsiUlangNampan();
        }
    }
}
