using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Layar kocok: mangkuk diperbesar di tengah layar di atas dapur yang digelapkan. Tahan + gosok di mangkuk besar sampai
// semua gumpalan pecah, lalu layar menutup sendiri dan mangkuk di meja menuang. Ketuk di luar mangkuk / klik kanan / Esc = tutup tanpa menuang.
// Rasa mengocok: pengocok condong & bergetar mengikuti laju gosokan, mangkuk ikut bergoyang, pusaran makin cepat,
// tetesan adonan terciprat, dan tiap gumpalan pecah mangkuk "tertonjok" sedikit.
[RequireComponent(typeof(CanvasGroup))]
public class LayarKocok : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    const string TeksAwal = "Tahan & gosok gumpalannya sampai rata!";

    [SerializeField] RectTransform mangkukBesar;
    [Tooltip("Pengocok berlumur adonan yang ikut kursor (pivot = kepala pengocok).")]
    [SerializeField] RectTransform pengocokGosok;
    [SerializeField] RectTransform efekPusaran;
    [SerializeField] TMP_Text petunjuk;

    [Header("Tetesan adonan")]
    [SerializeField] Sprite spriteTetes;
    [SerializeField] Color warnaTetes = new Color(0.98f, 0.8f, 0.32f);
    [Tooltip("Laju gosokan (lebar mangkuk per detik) yang dianggap mengocok sekuat-kuatnya.")]
    [SerializeField, Min(0.1f)] float lajuPenuh = 2.5f;

    CanvasGroup grup;
    Image gambarMangkuk, gambarPusaran;
    MangkukKocok mangkuk;
    Vector2 posLalu, posMangkukAwal, laju, geserFrame;
    float kecepatan, jarakFrame, pukul, skalaDasar = 1f, sudutPusaran, jedaTetes, waktuSuaraKocok = -10f;
    int sisaLalu;
    bool menggosok, menutup;

    // Sedang tampil (dipakai tutorial: selama mengocok seluruh layar boleh disentuh).
    public bool Terbuka => grup != null && grup.blocksRaycasts;

    void Awake()
    {
        grup = GetComponent<CanvasGroup>();
        gambarMangkuk = mangkukBesar.GetComponent<Image>();
        gambarPusaran = efekPusaran.GetComponent<Image>();
        posMangkukAwal = mangkukBesar.anchoredPosition;
        Tampil(false);
        TampilPengocok(false);
    }

    void Tampil(bool ya)
    {
        grup.alpha = ya ? 1f : 0f;
        grup.blocksRaycasts = ya;
        grup.interactable = ya;
    }

    public void Buka(MangkukKocok m)
    {
        if (mangkuk != null) return;
        mangkuk = m;
        menutup = false;
        sisaLalu = m.SisaGumpalan;
        kecepatan = pukul = 0f;
        petunjuk.text = TeksAwal;
        petunjuk.rectTransform.localScale = Vector3.one;
        var w = m.WadahGumpalan;   // gumpalan dipinjam & diperbesar, jadi tidak perlu disalin
        w.SetParent(mangkukBesar, false);
        w.SetAsFirstSibling();   // di bawah pengocok gosok
        w.anchoredPosition = Vector2.zero;
        w.localScale = Vector3.one * (mangkukBesar.rect.width / m.Lebar);
        StartCoroutine(Muncul());
    }

    IEnumerator Muncul()
    {
        Tampil(true);
        const float lama = 0.22f;
        for (float t = 0f; t < lama; t += Time.deltaTime)
        {
            float k = t / lama;
            grup.alpha = Mathf.Clamp01(k * 2f);
            skalaDasar = Mathf.LerpUnclamped(0.6f, 1f, KeluarLewat(k));
            yield return null;
        }
        grup.alpha = 1f;
        skalaDasar = 1f;
    }

    // ease-out-back: sedikit melewati 1 lalu kembali
    static float KeluarLewat(float k)
    {
        const float c = 1.70158f;
        k -= 1f;
        return 1f + (c + 1f) * k * k * k + c * k * k;
    }

    IEnumerator Tutup(bool tuang)
    {
        menutup = true;
        SelesaiGosok();
        if (tuang)
        {
            // "Rata!" meletup, cipratan melingkar, lalu jeda sebentar supaya mangkuk rata sempat terlihat
            petunjuk.text = "Rata!";
            DataSuara.Putar(Suara.AdonanRata);
            pukul = 1f;
            for (int i = 0; i < 12; i++) Tetes(Vector2.zero, Quaternion.Euler(0f, 0f, i * 30f) * Vector2.right, 1.3f);
            const float letup = 0.25f;
            for (float t = 0f; t < letup; t += Time.deltaTime)
            {
                petunjuk.rectTransform.localScale = Vector3.one * Mathf.LerpUnclamped(1.6f, 1f, KeluarLewat(t / letup));
                yield return null;
            }
            petunjuk.rectTransform.localScale = Vector3.one;
            yield return new WaitForSeconds(0.25f);
        }
        const float lama = 0.15f;
        for (float t = 0f; t < lama; t += Time.deltaTime)
        {
            float k = t / lama;
            grup.alpha = 1f - k;
            skalaDasar = Mathf.Lerp(1f, 0.7f, k);
            yield return null;
        }
        var m = mangkuk;
        var w = m.WadahGumpalan;
        w.SetParent(m.transform, false);
        w.anchoredPosition = Vector2.zero;
        w.localScale = Vector3.one;
        Tampil(false);
        skalaDasar = 1f;
        mangkuk = null;
        if (tuang) m.Tuang();
    }

    public void OnPointerDown(PointerEventData e)
    {
        if (mangkuk == null || menutup || e.button != PointerEventData.InputButton.Left) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(mangkukBesar, e.position, null, out var p);
        if (p.magnitude > mangkukBesar.rect.width * 0.55f) { StartCoroutine(Tutup(false)); return; }
        menggosok = true;
        TampilPengocok(true);
        posLalu = mangkuk.KeLokal(e.position, 0.4f);
        TaruhPengocok(posLalu);
    }

    public void OnDrag(PointerEventData e)
    {
        if (!menggosok) return;
        var pos = mangkuk.KeLokal(e.position, 0.4f);
        geserFrame += pos - posLalu;
        float jarak = (pos - posLalu).magnitude / mangkuk.Lebar;
        jarakFrame += jarak;
        posLalu = pos;
        TaruhPengocok(pos);
        bool rata = mangkuk.Gosok(pos, jarak);
        if (mangkuk.SisaGumpalan < sisaLalu)
        {
            DataSuara.Putar(Suara.GumpalanPecah);
            pukul = 1f;   // gumpalan pecah: mangkuk tertonjok + cipratan dari kepala pengocok
            for (int i = 0; i < 5; i++) Tetes(KepalaPengocok(), Random.insideUnitCircle.normalized, 1f);
        }
        sisaLalu = mangkuk.SisaGumpalan;
        if (rata) StartCoroutine(Tutup(true));
    }

    public void OnPointerUp(PointerEventData e) => SelesaiGosok();

    void SelesaiGosok()
    {
        menggosok = false;
        TampilPengocok(false);
    }

    void TampilPengocok(bool ya)
    {
        pengocokGosok.gameObject.SetActive(ya);
        efekPusaran.gameObject.SetActive(ya);
    }

    void TaruhPengocok(Vector2 pos)
    {
        var dunia = mangkuk.WadahGumpalan.TransformPoint(pos);
        pengocokGosok.position = dunia;
        efekPusaran.position = dunia;
    }

    Vector2 KepalaPengocok() => mangkukBesar.InverseTransformPoint(pengocokGosok.position);

    void Update()
    {
        if (mangkuk == null) return;
        gambarMangkuk.sprite = mangkuk.Gambar;
        float dt = Mathf.Max(Time.deltaTime, 0.0001f);

        // laju gosokan dihaluskan supaya getaran tidak patah-patah
        float halus = 1f - Mathf.Exp(-12f * dt);
        kecepatan = Mathf.Lerp(kecepatan, menggosok ? jarakFrame / dt : 0f, halus);
        laju = Vector2.Lerp(laju, menggosok ? geserFrame / dt / mangkuk.Lebar : Vector2.zero, halus);
        jarakFrame = 0f;
        geserFrame = Vector2.zero;
        float s = Mathf.Clamp01(kecepatan / lajuPenuh);
        float waktu = Time.time;

        // mangkuk: goyang sebanding laju + tonjokan saat gumpalan pecah (meluruh)
        pukul = Mathf.MoveTowards(pukul, 0f, dt * 6f);
        mangkukBesar.anchoredPosition = posMangkukAwal + new Vector2(Mathf.Sin(waktu * 53f) + 0.5f * Mathf.Sin(waktu * 31f), Mathf.Sin(waktu * 47f)) * 6f * s;
        mangkukBesar.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(waktu * 37f) * 2f * s);
        mangkukBesar.localScale = Vector3.one * skalaDasar * (1f + 0.06f * pukul * pukul);

        if (!menggosok) return;

        // pengocok condong ke arah gerak + bergetar cepat, sedikit gepeng saat kencang
        float condong = Mathf.Clamp(-laju.x * 10f, -25f, 25f);
        pengocokGosok.localRotation = Quaternion.Euler(0f, 0f, condong + Mathf.Sin(waktu * 70f) * 7f * s);
        pengocokGosok.localScale = new Vector3(1f + 0.08f * s, 1f - 0.08f * s, 1f);

        // pusaran makin cepat, besar & jelas saat mengocok kencang
        sudutPusaran -= (180f + 900f * s) * dt;
        efekPusaran.localRotation = Quaternion.Euler(0f, 0f, sudutPusaran);
        efekPusaran.localScale = Vector3.one * (0.8f + 0.4f * s);
        var c = gambarPusaran.color;
        c.a = 0.25f + 0.75f * s;
        gambarPusaran.color = c;

        // tetesan adonan terciprat dari kepala pengocok
        if (s < 0.25f) return;
        DataSuara.PutarBerjeda(Suara.KocokTelur, ref waktuSuaraKocok, Mathf.Lerp(0.42f, 0.32f, s));   // klip 0,44 dtk: paling banyak 2 lapis
        jedaTetes -= dt;
        if (jedaTetes > 0f) return;
        jedaTetes = Mathf.Lerp(0.12f, 0.03f, s);
        Tetes(KepalaPengocok(), (Random.insideUnitCircle + laju.normalized * 0.5f).normalized, 0.6f + 0.6f * s);
    }

    void Tetes(Vector2 dari, Vector2 arah, float kuat)
    {
        if (spriteTetes == null) return;
        var go = new GameObject("Tetes", typeof(RectTransform), typeof(Image));
        var t = (RectTransform)go.transform;
        t.SetParent(mangkukBesar, false);
        t.SetSiblingIndex(pengocokGosok.GetSiblingIndex());   // di bawah pengocok
        t.anchoredPosition = dari;
        t.sizeDelta = Vector2.one * Random.Range(14f, 30f);
        var img = go.GetComponent<Image>();
        img.sprite = spriteTetes;
        img.color = warnaTetes;
        img.raycastTarget = false;
        StartCoroutine(Terbang(t, img, arah * Random.Range(250f, 550f) * kuat));
    }

    static IEnumerator Terbang(RectTransform t, Image img, Vector2 kecepatanAwal)
    {
        const float lama = 0.35f;
        var warna = img.color;
        for (float u = 0f; u < lama; u += Time.deltaTime)
        {
            float k = u / lama;
            t.anchoredPosition += kecepatanAwal * (1f - k) * Time.deltaTime;   // melambat
            t.localScale = Vector3.one * Mathf.Lerp(1f, 0.3f, k);
            warna.a = 1f - k * k;
            img.color = warna;
            yield return null;
        }
        Destroy(t.gameObject);
    }
}
