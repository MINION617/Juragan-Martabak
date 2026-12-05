using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
<<<<<<< HEAD
/// Interaksi Pisau di DapurManis (disamakan dengan Pisau + PeganganDapur + AreaPotong di DapurTelur):
/// - Klik Pisau (atau mulai seret Pisau) -> Pisau aktif dipegang mengikuti kursor dan TIDAK langsung terlepas
///   setelah satu kali sayatan.
/// - Selama dipegang, pemain dapat menekan-menyeret-melepas berkali-kali secara beruntun di atas martabak manis
///   untuk membuat garis potongan satu per satu sambil memutar sfxKnifeSlice melalui AudioManager.
/// - Pisau kembali ke tempat asal saat: seluruh 4 garis potongan (8 potong) selesai, pemain menekan klik kanan / Esc,
///   mengklik kembali tempat asal pisau, memilih topping/alat lain, atau berpindah stasiun.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(Image))]
public class PisauController : MonoBehaviour, IPointerDownHandler, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public static PisauController Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic() => Instance = null;
=======
/// Pisau dapur manis, sama dengan dapur telur: ketuk pisau = terpegang & mengikuti kursor (klik kanan / Esc = kembali).
/// Selama dipegang muncul garis bantu di martabak yang sudah dilipat; tekan-seret di martabak: seretan pertama ke atas/bawah
/// = sayatan tegak, ke samping = mendatar, garis pratinjau mengikuti pisau, dilepas = terpotong.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(Image))]
public class PisauController : MonoBehaviour, IPointerClickHandler
{
    public static PisauController Dipegang { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic() => Dipegang = null;
>>>>>>> origin/main

    [Header("Pengaturan Potong")]
    [SerializeField] private float sudutSaatMemotong = -18f;
    [Tooltip("Titik mata pisau (lokal) yang ditaruh tepat di kursor.")]
    [SerializeField] private Vector2 offsetMataPisau = new Vector2(-80f, 0f);
    [Tooltip("Sama dengan dapur telur: sayatan_horizontal & garis_bantu_horizontal (diputar sesuai arah potong).")]
    [SerializeField] private Sprite spriteSayatan;
    [SerializeField] private Sprite spriteGarisBantu;
    [Tooltip("Seretan minimal untuk menentukan arah, relatif lebar martabak (sama dengan dapur telur).")]
    [SerializeField, Range(0.01f, 0.5f)] private float arahMinimal = 0.05f;

    [Header("Audio & Visual Feedback")]
    [SerializeField] private AudioClip suaraPotong;
    [SerializeField, Range(0f, 1f)] private float volumeSuaraPotong = 0.65f;
    [SerializeField, Min(0.05f)] private float durasiKembali = 0.24f;

    private RectTransform rectTransform;
    private Image gambarPisau;
    private CanvasGroup canvasGroup;
    private Canvas rootCanvas;
    private RectTransform rootCanvasRect;
    private Camera canvasCamera;
    private AudioSource audioSource;

    private Transform parentAsal;
    private int siblingAsal;
    private Vector2 anchoredAsal;
    private Vector3 skalaAsal;
    private Quaternion rotasiAsal;

<<<<<<< HEAD
    private GameObject dudukanAsalObj;
    private RectTransform dudukanAsalRect;

    private bool sedangDipegang;
    private bool sedangMenggesekPotong;
    private bool sedangAnimasiKembali;
    private int frameMulaiPegang = -1;
    private Vector2 posisiTekanAwal;
    private float sudutPratinjau;
    private bool adaPratinjau;
    private bool pernahMelintasiMartabak;
    private float efekIris;
    private MartabakSurface martabakPanduanAktif;
    private Coroutine korutinKembali;

    public bool SedangDipegang => sedangDipegang;
=======
    private MartabakSurface martabakBerpanduan;
    private MartabakSurface martabakDisayat;
    private Vector2 awalGesek;
    private int arahTerkunci;   // 0 = belum terbaca, 1 = tegak, 2 = mendatar
>>>>>>> origin/main

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        rectTransform = GetComponent<RectTransform>();
        gambarPisau = GetComponent<Image>();
        if (gambarPisau != null) gambarPisau.raycastTarget = true;

        parentAsal = transform.parent;
        siblingAsal = transform.GetSiblingIndex();
        anchoredAsal = rectTransform.anchoredPosition;
        skalaAsal = rectTransform.localScale;
        rotasiAsal = rectTransform.localRotation;

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

        PerbaruiReferensiCanvas();
        BuatDudukanAsal();
        SiapkanAudioFallbackLokal();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (dudukanAsalObj != null) Destroy(dudukanAsalObj);
    }

    private void OnDestroy()
    {
        if (Dipegang == this) Dipegang = null;
    }

    private void Update()
    {
<<<<<<< HEAD
        if (sedangDipegang)
        {
            PerbaruiSaatDipegang();
            return;
        }

        if (sedangAnimasiKembali) return;

        // Highlight halus pada pisau jika ada martabak siap potong di Area Kerja Tengah Meja
=======
>>>>>>> origin/main
        var m = MartabakSurface.MartabakDiMejaKerja;
        if (Dipegang == this)
        {
            if (BatalDitekan() || (DapurManis.I != null && !DapurManis.I.TampilAktif))
            {
                Kembalikan();
                return;
            }
            IkutiKursor();
            // garis bantu ikut muncul/hilang bila martabak di talenan berganti atau baru selesai dilipat
            var target = m != null && m.BisaDipotong ? m : null;
            if (target != martabakBerpanduan)
            {
                if (martabakBerpanduan != null) martabakBerpanduan.TampilkanPanduanPotong(false);
                if (target != null) target.TampilkanPanduanPotong(true, spriteGarisBantu);
                martabakBerpanduan = target;
            }
            return;
        }

        // Beri highlight halus pada pisau jika ada martabak siap potong di talenan
        if (gambarPisau == null) return;
        if (m != null && m.BisaDipotong)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 4.5f);
            gambarPisau.color = Color.Lerp(Color.white, new Color(1f, 0.96f, 0.72f, 1f), pulse);
        }
        else
        {
            gambarPisau.color = Color.white;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
<<<<<<< HEAD
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (MartabakSurface.MartabakDipegang != null) return;

        if (ToppingPrepManager.Instance != null)
        {
            ToppingPrepManager.Instance.LepasTopping();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (eventData.dragging || sedangDipegang || sedangAnimasiKembali) return;
        if (MartabakSurface.MartabakDipegang != null) return;

        PegangPisau();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (sedangAnimasiKembali || MartabakSurface.MartabakDipegang != null) return;

        if (!sedangDipegang)
        {
            PegangPisau();
        }

        MulaiGesekPotong(eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!sedangDipegang || !sedangMenggesekPotong || eventData.button != PointerEventData.InputButton.Left) return;

        IkutiKursorPisau(eventData.position);
        if (Vector2.Distance(eventData.position, posisiTekanAwal) >= 4f)
        {
            PerbaruiPratinjauPotong();
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!sedangDipegang || !sedangMenggesekPotong || eventData.button != PointerEventData.InputButton.Left) return;
        SelesaikanGesekPotong(eventData.position);
    }

    // ==================== PEGAS & KONTROL PISAU AKTIF (SEPERTI DAPUR TELUR) ====================

    public void PegangPisau()
    {
        if (sedangDipegang) return;
        if (MartabakSurface.MartabakDipegang != null) return;

        if (ToppingPrepManager.Instance != null)
        {
            ToppingPrepManager.Instance.LepasTopping();
        }

        if (korutinKembali != null)
        {
            StopCoroutine(korutinKembali);
            korutinKembali = null;
            sedangAnimasiKembali = false;
        }

        PerbaruiReferensiCanvas();
        sedangDipegang = true;
        sedangMenggesekPotong = false;
        adaPratinjau = false;
        pernahMelintasiMartabak = false;
        efekIris = 0f;
        frameMulaiPegang = Time.frameCount;

        if (dudukanAsalObj != null)
        {
            dudukanAsalObj.SetActive(true);
        }

=======
        if (eventData.button != PointerEventData.InputButton.Left || Dipegang != null) return;
        Pegang();
    }

    private void Pegang()
    {
        if (ToppingPrepManager.Instance != null) ToppingPrepManager.Instance.LepasTopping();
        StopAllCoroutines();
        Dipegang = this;
        martabakBerpanduan = null;
>>>>>>> origin/main
        if (gambarPisau != null) gambarPisau.color = Color.white;

        Transform layerAtas = (KitchenPanController.Instance != null && KitchenPanController.Instance.DragOverlayLayer != null)
            ? KitchenPanController.Instance.DragOverlayLayer
            : (rootCanvas != null ? rootCanvas.transform : transform.parent);
        transform.SetParent(layerAtas, true);
        transform.SetAsLastSibling();
        rectTransform.localScale = skalaAsal * 1.08f;
        rectTransform.localRotation = Quaternion.Euler(0f, 0f, sudutSaatMemotong);
<<<<<<< HEAD
        canvasGroup.blocksRaycasts = false;   // klik & gesekan tembus ke martabak di bawahnya (identik Pisau.cs DapurTelur)

        IkutiKursorPisau(BacaPosisiPointer());
        SinkronkanPanduanMartabak();
    }

    public void KembalikanPisau(bool denganAnimasi = true)
    {
        if (!sedangDipegang && !sedangAnimasiKembali) return;

        sedangDipegang = false;
        if (sedangMenggesekPotong)
        {
            sedangMenggesekPotong = false;
            KitchenPanController.SedangMenyeretItem = false;
        }
        adaPratinjau = false;
        pernahMelintasiMartabak = false;
        efekIris = 0f;

        if (dudukanAsalObj != null)
        {
            dudukanAsalObj.SetActive(false);
        }

        BersihkanPanduanMartabak();

        if (korutinKembali != null)
        {
            StopCoroutine(korutinKembali);
            korutinKembali = null;
        }

        if (denganAnimasi && gameObject.activeInHierarchy)
        {
            korutinKembali = StartCoroutine(AnimasiKembaliKeMejaPotong());
        }
        else
        {
            PasangKembaliKeTempatAsal();
        }
    }

    private void PerbaruiSaatDipegang()
    {
        if (DapurManis.I != null && !DapurManis.I.TampilAktif)
        {
            KembalikanPisau(false);
            return;
        }

        Vector2 pointer = BacaPosisiPointer();
        IkutiKursorPisau(pointer);
        SinkronkanPanduanMartabak();

        if (BacaInputBatal())
        {
            KembalikanPisau(true);
            return;
        }

        if (sedangMenggesekPotong)
        {
            if (BacaTahanKiri())
            {
                if (Vector2.Distance(pointer, posisiTekanAwal) >= 4f)
                {
                    PerbaruiPratinjauPotong();
                }
            }
            else
            {
                SelesaikanGesekPotong(pointer);
            }
            return;
        }

        if (Time.frameCount <= frameMulaiPegang) return;

        if (BacaTekanKiriBaru())
        {
            if (ApakahKlikElemenInteraktifLain(pointer))
            {
                return;
            }
            MulaiGesekPotong(pointer);
        }
    }

    private void MulaiGesekPotong(Vector2 screenPos)
    {
        sedangMenggesekPotong = true;
        KitchenPanController.SedangMenyeretItem = true;
        posisiTekanAwal = screenPos;
        adaPratinjau = false;
        pernahMelintasiMartabak = false;
    }

    private void SelesaikanGesekPotong(Vector2 screenPos)
    {
        sedangMenggesekPotong = false;
        KitchenPanController.SedangMenyeretItem = false;

        bool cukupGerak = Vector2.Distance(screenPos, posisiTekanAwal) >= 6f;
        if (cukupGerak)
        {
            PerbaruiPratinjauPotong();
        }

        var m = MartabakSurface.MartabakDiMejaKerja;
        if (cukupGerak && adaPratinjau && m != null && m.BisaDipotong)
        {
            bool terpotong = m.PotongDiSudut(sudutPratinjau, spriteSayatan);
            m.TampilkanPratinjauPotong(false, 0f, null);
            adaPratinjau = false;
            pernahMelintasiMartabak = false;

            if (terpotong)
            {
                efekIris = 1f;
                MainkanSuaraPotong();

                // Jika seluruh 4 garis (8 potongan) sudah selesai, otomatis kembalikan pisau ke tempat asal
                if (!m.BisaDipotong)
                {
                    BersihkanPanduanMartabak();
                    KembalikanPisau(true);
                }
            }
            return;
        }

        if (m != null)
        {
            m.TampilkanPratinjauPotong(false, 0f, null);
        }
        adaPratinjau = false;
        pernahMelintasiMartabak = false;
    }

    private void IkutiKursorPisau(Vector2 screenPos)
    {
        if (rootCanvasRect == null) PerbaruiReferensiCanvas();
        if (rootCanvasRect == null) return;

        if (efekIris > 0f)
        {
            efekIris = Mathf.Max(0f, efekIris - Time.deltaTime * 8.5f);
        }

        float ayunSudut = Mathf.Sin(efekIris * Mathf.PI) * -9f;
        rectTransform.localRotation = Quaternion.Euler(0f, 0f, sudutSaatMemotong + ayunSudut);

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rootCanvasRect, screenPos, canvasCamera, out Vector2 lokal))
        {
            Vector2 turunIris = new Vector2(0f, -10f * Mathf.Sin(efekIris * Mathf.PI));
            Vector3 targetWorld = rootCanvasRect.TransformPoint(lokal + turunIris);
            Vector3 selisihMata = rectTransform.TransformPoint(offsetMataPisau) - rectTransform.position;
            rectTransform.position = targetWorld - selisihMata;
            transform.SetAsLastSibling();
        }
    }

    private void SinkronkanPanduanMartabak()
    {
        var m = MartabakSurface.MartabakDiMejaKerja;
        bool layak = m != null && m.BisaDipotong;

        if (martabakPanduanAktif != null && (martabakPanduanAktif != m || !layak))
        {
            martabakPanduanAktif.TampilkanPanduanPotong(false);
            martabakPanduanAktif = null;
        }

        if (layak && martabakPanduanAktif != m)
        {
            martabakPanduanAktif = m;
            martabakPanduanAktif.TampilkanPanduanPotong(true, spriteGarisBantu);
        }
    }

    private void BersihkanPanduanMartabak()
    {
        if (martabakPanduanAktif != null)
        {
            martabakPanduanAktif.TampilkanPanduanPotong(false);
            martabakPanduanAktif = null;
        }

        var m = MartabakSurface.MartabakDiMejaKerja;
        if (m != null)
        {
            m.TampilkanPanduanPotong(false);
        }
=======
        canvasGroup.blocksRaycasts = false;   // klik & gesekan tembus ke martabak di bawahnya
        IkutiKursor();
    }

    public static void LepasYangDipegang()
    {
        if (Dipegang != null) Dipegang.Kembalikan();
    }

    private void Kembalikan()
    {
        if (martabakBerpanduan != null) martabakBerpanduan.TampilkanPanduanPotong(false);
        if (martabakDisayat != null) martabakDisayat.TampilkanPratinjauPotong(false, false, 0f, null);
        martabakBerpanduan = martabakDisayat = null;
        Dipegang = null;
        canvasGroup.blocksRaycasts = true;
        StartCoroutine(AnimasiKembaliKeMejaPotong());
>>>>>>> origin/main
    }

    private void IkutiKursor()
    {
<<<<<<< HEAD
        var martabak = MartabakSurface.MartabakDiMejaKerja;
        if (martabak == null)
        {
            adaPratinjau = false;
            return;
        }
        if (!martabak.BisaDipotong)
        {
            adaPratinjau = false;
            martabak.TampilkanPratinjauPotong(false, 0f, null);
            return;
        }
=======
        if (rootCanvasRect == null) return;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(rootCanvasRect, PosisiPointer(), canvasCamera, out Vector3 dunia))
            rectTransform.position = dunia - rectTransform.TransformVector(offsetMataPisau);
    }
>>>>>>> origin/main

    // ==================== GESEKAN (dipanggil MartabakSurface) ====================

<<<<<<< HEAD
        Rect r = martabakRt.rect;
        float rxToleransi = Mathf.Max(20f, r.width * 0.78f);
        float ryToleransi = Mathf.Max(20f, r.height * 0.78f);
        bool masihDekatTalenan = (lokal.x * lokal.x) / (rxToleransi * rxToleransi) + (lokal.y * lokal.y) / (ryToleransi * ryToleransi) <= 1f;

        if (diAtas)
        {
            pernahMelintasiMartabak = true;
        }

        if (!diAtas && !(pernahMelintasiMartabak && masihDekatTalenan))
        {
            adaPratinjau = false;
            martabak.TampilkanPratinjauPotong(false, 0f, null);
            return;
        }

        if (!martabak.DekatPusatPotong(lokal) || !adaPratinjau)
        {
            sudutPratinjau = martabak.SnapSudutPotong(martabak.SudutPotongDariTitik(lokal));
        }
        adaPratinjau = true;
        martabak.TampilkanPratinjauPotong(true, sudutPratinjau, spriteSayatan);
=======
    public void MulaiGesek(MartabakSurface m, Vector2 layarTekan)
    {
        martabakDisayat = m;
        awalGesek = layarTekan;
        arahTerkunci = 0;
    }

    public void Gesek(Vector2 layar)
    {
        if (martabakDisayat == null) return;
        if (Arahkan(martabakDisayat, layar, out bool vertikal, out float posisi))
            martabakDisayat.TampilkanPratinjauPotong(true, vertikal, posisi, spriteSayatan);
        else
            martabakDisayat.TampilkanPratinjauPotong(false, false, 0f, null);
    }

    // Dilepas: langsung terpotong di posisi garis terakhir (lepas di luar martabak = batal).
    public void AkhiriGesek(Vector2 layar)
    {
        var m = martabakDisayat;
        martabakDisayat = null;
        if (m == null) return;
        m.TampilkanPratinjauPotong(false, false, 0f, null);
        if (Arahkan(m, layar, out bool vertikal, out float posisi) && m.Potong(vertikal, posisi, spriteSayatan)) MainkanSuaraPotong();
    }

    // Arah dikunci dari seretan pertama (lebih tegak = tegak, lebih mendatar = mendatar); sesudah itu garis mengikuti pisau.
    private bool Arahkan(MartabakSurface m, Vector2 layar, out bool vertikal, out float posisi)
    {
        var mrt = (RectTransform)m.transform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(mrt, awalGesek, canvasCamera, out Vector2 a);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(mrt, layar, canvasCamera, out Vector2 b);
        if (arahTerkunci == 0 && (b - a).magnitude / Mathf.Max(1f, mrt.rect.width) >= arahMinimal)
            arahTerkunci = Mathf.Abs(b.y - a.y) > Mathf.Abs(b.x - a.x) ? 1 : 2;
        vertikal = arahTerkunci == 1;
        posisi = 0f;
        return arahTerkunci != 0 && m.PosisiPotong(vertikal, b, out posisi);
    }

    private static Vector2 PosisiPointer()
    {
#if ENABLE_INPUT_SYSTEM
        if (Pointer.current != null) return Pointer.current.position.ReadValue();
        if (Mouse.current != null) return Mouse.current.position.ReadValue();
        return Vector2.zero;
#else
        return Input.mousePosition;
#endif
    }

    private static bool BatalDitekan()
    {
#if ENABLE_INPUT_SYSTEM
        return (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            || (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1);
#endif
>>>>>>> origin/main
    }

    private void BuatDudukanAsal()
    {
        if (parentAsal == null) return;

        dudukanAsalObj = new GameObject("DudukanAsalPisau_Runtime", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        dudukanAsalObj.transform.SetParent(parentAsal, false);
        dudukanAsalObj.transform.SetSiblingIndex(siblingAsal);

        dudukanAsalRect = dudukanAsalObj.GetComponent<RectTransform>();
        dudukanAsalRect.anchorMin = rectTransform.anchorMin;
        dudukanAsalRect.anchorMax = rectTransform.anchorMax;
        dudukanAsalRect.pivot = rectTransform.pivot;
        dudukanAsalRect.anchoredPosition = anchoredAsal;
        // Area klik sedikit lebih lega dari bilah pisau tipis agar mudah diklik untuk menaruh kembali pisau
        dudukanAsalRect.sizeDelta = new Vector2(Mathf.Max(180f, rectTransform.sizeDelta.x), Mathf.Max(84f, rectTransform.sizeDelta.y * 2f));
        dudukanAsalRect.localRotation = rotasiAsal;
        dudukanAsalRect.localScale = skalaAsal;

        var img = dudukanAsalObj.GetComponent<Image>();
        img.color = new Color(1f, 1f, 1f, 0f);
        img.raycastTarget = true;

        var btn = dudukanAsalObj.GetComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.onClick.AddListener(() => KembalikanPisau(true));

        dudukanAsalObj.SetActive(false);
    }

    private bool ApakahKlikElemenInteraktifLain(Vector2 screenPos)
    {
        if (EventSystem.current == null) return false;

        var data = new PointerEventData(EventSystem.current) { position = screenPos };
        var hasil = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, hasil);

        for (int i = 0; i < hasil.Count; i++)
        {
            var go = hasil[i].gameObject;
            if (go == null) continue;
            if (dudukanAsalObj != null && go == dudukanAsalObj) return true;

            // Jika klik mengenai MartabakSurface atau AreaKerjaMartabak lebih dulu -> ini adalah aksi memotong!
            if (go.GetComponentInParent<MartabakSurface>() != null) return false;
            if (go.name == "AreaKerjaMartabak" || go.name == "Talenan" || go.name == "meja") return false;

            if (go.GetComponentInParent<WadahTopping>() != null) return true;
            if (go.GetComponentInParent<TekoAdonanController>() != null) return true;
            if (go.GetComponentInParent<TongSampahInteraksi>() != null) return true;
            if (go.GetComponentInParent<WajanMasakController>() != null) return true;
            if (go.GetComponentInParent<KotakPembungkusController>() != null) return true;
            if (go.GetComponentInParent<Button>() != null) return true;
        }
        return false;
    }

    private IEnumerator AnimasiKembaliKeMejaPotong()
    {
        sedangAnimasiKembali = true;
        canvasGroup.blocksRaycasts = false;

        Vector3 posMulai = rectTransform.position;
        Quaternion rotMulai = rectTransform.localRotation;
        Vector3 skalaMulai = rectTransform.localScale;

        float t = 0f;
        while (t < durasiKembali)
        {
            t += Time.deltaTime;
            float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / durasiKembali));
            Vector3 posTarget = HitungPosisiWorldAsal();
            rectTransform.position = Vector3.Lerp(posMulai, posTarget, u);
            rectTransform.localRotation = Quaternion.Lerp(rotMulai, rotasiAsal, u);
            rectTransform.localScale = Vector3.Lerp(skalaMulai, skalaAsal, u);
            yield return null;
        }

        PasangKembaliKeTempatAsal();
        sedangAnimasiKembali = false;
        korutinKembali = null;
    }

    private void PasangKembaliKeTempatAsal()
    {
        if (parentAsal != null)
        {
            transform.SetParent(parentAsal, false);
            int maksIdx = Mathf.Max(0, parentAsal.childCount - 1);
            transform.SetSiblingIndex(Mathf.Min(siblingAsal, maksIdx));
        }

        rectTransform.anchoredPosition = anchoredAsal;
        rectTransform.localRotation = rotasiAsal;
        rectTransform.localScale = skalaAsal;
        if (canvasGroup != null) canvasGroup.blocksRaycasts = true;
    }

    private Vector3 HitungPosisiWorldAsal()
    {
        if (parentAsal is RectTransform parentRt)
        {
            var pSblm = transform.parent;
            var posSblm = rectTransform.position;
            transform.SetParent(parentRt, false);
            rectTransform.anchoredPosition = anchoredAsal;
            Vector3 hasil = rectTransform.position;
            transform.SetParent(pSblm, true);
            rectTransform.position = posSblm;
            return hasil;
        }
        return parentAsal != null ? parentAsal.TransformPoint(anchoredAsal) : (Vector3)anchoredAsal;
    }

    private void PerbaruiReferensiCanvas()
    {
        var c = GetComponentInParent<Canvas>();
        if (c != null)
        {
            rootCanvas = c.rootCanvas;
            rootCanvasRect = rootCanvas.transform as RectTransform;
            canvasCamera = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;
        }
    }

    private void SiapkanAudioFallbackLokal()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        if (suaraPotong == null)
        {
            int sampleRate = 22050;
            int samples = Mathf.RoundToInt(sampleRate * 0.095f);
            float[] data = new float[samples];
            var rng = new System.Random(42);
            for (int i = 0; i < samples; i++)
            {
                float progress = (float)i / samples;
                float env = Mathf.Exp(-progress * 18f);
                float crisp = ((float)rng.NextDouble() * 2f - 1f) * 0.55f;
                float thud = Mathf.Sin(2f * Mathf.PI * 145f * (i / (float)sampleRate)) * 0.45f;
                data[i] = (crisp + thud) * env;
            }
            suaraPotong = AudioClip.Create("SliceSFX_Runtime", samples, 1, sampleRate, false);
            suaraPotong.SetData(data, 0);
        }
    }

    private void MainkanSuaraPotong()
    {
        // Utamakan memutar sfxKnifeSlice melalui AudioManager lintas stasiun
        if (AudioManager.Instance != null)
        {
            AudioClip klipOverride = AudioManager.Instance.SfxKnifeSlice != null ? null : suaraPotong;
            AudioManager.Instance.PlayKnifeSlice(klipOverride, volumeSuaraPotong);
            return;
        }

        if (audioSource != null && suaraPotong != null)
        {
            audioSource.pitch = Random.Range(0.94f, 1.08f);
            audioSource.PlayOneShot(suaraPotong, volumeSuaraPotong * MartabakMenuUI.SfxVolume);
        }
    }

    private static Vector2 BacaPosisiPointer()
    {
#if ENABLE_INPUT_SYSTEM
        if (Pointer.current != null) return Pointer.current.position.ReadValue();
        if (Mouse.current != null) return Mouse.current.position.ReadValue();
        return new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
#else
        return Input.mousePosition;
#endif
    }

    private static bool BacaTekanKiriBaru()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }

    private static bool BacaTahanKiri()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.isPressed;
#else
        return Input.GetMouseButton(0);
#endif
    }

    private static bool BacaInputBatal()
    {
#if ENABLE_INPUT_SYSTEM
        bool esc = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool kanan = Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
        return esc || kanan;
#else
        return Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1);
#endif
    }
}
