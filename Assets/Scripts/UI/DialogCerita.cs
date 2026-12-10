using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Dialog event cerita di meja depan: tokoh besar dari bawah layar + kotak dialog bawah bergaya cutscene Abah/Pak Kumis
// (tag nama berwarna, teks diketik, panah lanjut); ketuk = lanjut.
// Gim dijeda (timeScale 0) selama dialog. Selesai = cerita terbuka -> barang Toko yang menunggu cerita ini terbuka.
public class DialogCerita : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] Image potret;
    [SerializeField] Image balon;
    [Tooltip("Opsional (gaya balon lama): sprite balon tokoh / pemain. Kosong = sprite kotak tidak diganti.")]
    [SerializeField] Sprite balonTokoh, balonPemain;
    [Tooltip("Balon meletup tiap baris baru (gaya balon lama).")]
    [SerializeField] bool letupTiapBaris;
    [SerializeField] TMP_Text nama, teks;
    [Header("Gaya kotak dialog cutscene")]
    [SerializeField] Image tagNama;
    [SerializeField] Color warnaTagTokoh = new Color(0.27f, 0.42f, 0.62f), warnaTagPemain = new Color(0.78f, 0.47f, 0.16f);
    [SerializeField] RectTransform panahLanjut;
    [SerializeField] float hurufPerDetik = 40f;
    [SerializeField] float framePerDetik = 8f;

    DataCerita cerita;
    string[] baris;
    int indeks;
    float mulai;
    bool pemain;
    Vector2 posPanah;
    bool posPanahDiambil;

    public bool Tampil => gameObject.activeSelf;

    // ulang = diputar dari aplikasi Cerita: tanpa baris "bisa dibeli".
    public void Putar(DataCerita c, bool ulang = false)
    {
        cerita = c;
        var buka = ulang ? new DataItemToko[0] : DataItemToko.Semua.Where(i => i.ceritaSyarat == c).ToArray();
        baris = buka.Length == 0 ? c.dialog
            : c.dialog.Append(KalimatBuka(buka)).ToArray();
        indeks = -1;
        Time.timeScale = 0f;
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        Berikut();
    }

    // Baris terakhir pemain: barang dari tokoh ini dan kapan bisa dibeli (setelah Rush Hari N, atau besok pagi).
    static string KalimatBuka(DataItemToko[] buka)
    {
        string nama = string.Join(" & ", buka.Select(i => i.nama));
        int rush = buka.Max(i => i.rushSyarat);
        return rush > 0
            ? $"> Asyik! {nama} bisa dibeli di Toko setelah aku menyelesaikan Rush Hari {rush}."
            : $"> Asyik! {nama} bisa dibeli di Toko mulai besok pagi.";
    }

    void Berikut()
    {
        indeks++;
        if (indeks >= baris.Length) { Selesai(); return; }
        string b = baris[indeks];
        pemain = b.StartsWith(">");
        teks.text = pemain ? b.Substring(1).TrimStart() : b;
        teks.maxVisibleCharacters = 0;
        nama.text = pemain ? "Kamu" : cerita.tokoh != null ? cerita.tokoh.nama : "";
        potret.color = pemain ? new Color(0.55f, 0.55f, 0.55f) : Color.white;
        var spriteBalon = pemain ? balonPemain : balonTokoh;
        if (spriteBalon != null) balon.sprite = spriteBalon;
        if (tagNama != null) tagNama.color = pemain ? warnaTagPemain : warnaTagTokoh;
        mulai = Time.unscaledTime;
        DataSuara.Putar(Suara.DialogBaris);
    }

    bool Mengetik => teks.maxVisibleCharacters < teks.text.Length;

    void Update()
    {
        float umur = Time.unscaledTime - mulai;
        teks.maxVisibleCharacters = Mathf.Min(teks.text.Length, Mathf.FloorToInt(umur * hurufPerDetik));
        if (letupTiapBaris)
        {
            // balon meletup tiap baris baru (ease-out-back)
            float k = Mathf.Clamp01(umur / 0.18f) - 1f;
            balon.transform.localScale = Vector3.one * (1f + k * k * (2.7f * k + 1.7f) * 0.15f);
        }
        if (panahLanjut != null)
        {
            if (!posPanahDiambil) { posPanah = panahLanjut.anchoredPosition; posPanahDiambil = true; }
            bool tampil = !Mengetik;
            if (panahLanjut.gameObject.activeSelf != tampil) panahLanjut.gameObject.SetActive(tampil);
            if (tampil) panahLanjut.anchoredPosition = posPanah + Vector2.right * 7f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 6f));
        }
        var frame = cerita.potret != null && cerita.potret.Length > 0 ? cerita.potret : cerita.tokoh != null ? cerita.tokoh.tenang : null;
        if (frame == null || frame.Length == 0) return;
        // mulut bergerak hanya saat tokoh yang bicara
        int f = Mengetik && !pemain ? Mathf.FloorToInt(Time.unscaledTime * framePerDetik) % frame.Length : 0;
        potret.sprite = frame[f];
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (Mengetik) teks.maxVisibleCharacters = teks.text.Length;
        else Berikut();
    }

    void Selesai()
    {
        if (!string.IsNullOrEmpty(cerita.id)) DataPemain.BukaCerita(cerita.id);   // kiriman Bang Udin: tanpa id
        Time.timeScale = 1f;
        gameObject.SetActive(false);
    }

    void OnDisable() { if (Time.timeScale == 0f) Time.timeScale = 1f; }
}
