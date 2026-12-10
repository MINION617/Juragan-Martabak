using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Balon chat pelanggan: teks muncul huruf demi huruf. Ketuk saat masih berjalan -> seluruh teks langsung tampil,
// pelanggan berhenti bicara 1 detik kemudian. Setelah selesai, balon hilang sendiri (atau diketuk).
// Gaya: kotak krem bergaris coklat tebal, tag nama di kiri atas, ekor ke arah kepala, panah merah saat teks selesai.
public class BalonChat : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] TMP_Text teks;
    [Header("Gaya baru (boleh kosong)")]
    [SerializeField] GameObject tagNama;
    [SerializeField] TMP_Text teksNama;
    [SerializeField] RectTransform ekor;
    [SerializeField] RectTransform panah;
    [Header("Waktu")]
    [SerializeField, Min(1f)] float hurufPerDetik = 28f;
    [SerializeField, Min(0f)] float tampilSetelahSelesai = 3f;
    [SerializeField, Min(0f)] float berhentiSetelahDiketuk = 1f;

    float tampil, berhentiPada, hilangPada, munculPada;
    bool mengetik;
    Vector2 posPanah;
    bool posPanahDisimpan;

    // Mulut pelanggan bergerak selama ini true.
    public bool Berbicara => mengetik || Time.time < berhentiPada;
    public bool Terlihat => gameObject.activeSelf;
    public bool GayaBaru => ekor != null;

    public void Tampilkan(string isi, string nama = null)
    {
        gameObject.SetActive(true);
        teks.text = isi;
        teks.maxVisibleCharacters = 0;
        tampil = 0f;
        mengetik = true;
        berhentiPada = 0f;
        hilangPada = float.MaxValue;
        munculPada = Time.time;
        if (tagNama != null) tagNama.SetActive(!string.IsNullOrEmpty(nama));
        if (teksNama != null && !string.IsNullOrEmpty(nama)) teksNama.text = nama;
        if (panah != null)
        {
            if (!posPanahDisimpan) { posPanah = panah.anchoredPosition; posPanahDisimpan = true; }
            panah.gameObject.SetActive(false);
        }
    }

    // Letak ekor di tepi bawah balon: x = jarak dari jangkar (0 kiri, 0.5 tengah, 1 kanan),
    // cermin = ekor dibalik supaya ujungnya menunjuk ke kanan.
    public void AturEkor(float jangkarX, float x, bool cermin)
    {
        if (ekor == null) return;
        ekor.anchorMin = ekor.anchorMax = new Vector2(jangkarX, 0f);
        ekor.anchoredPosition = new Vector2(x, ekor.anchoredPosition.y);
        var s = ekor.localScale;
        s.x = Mathf.Abs(s.x) * (cermin ? -1f : 1f);
        ekor.localScale = s;
    }

    // Ekor di tepi samping balon, menunjuk sedikit ke bawah ke arah wajah.
    // diKanan = ekor di tepi kanan (balon berada di kiri tokoh).
    public void AturEkorSamping(bool diKanan, float y = 70f)
    {
        if (ekor == null) return;
        ekor.anchorMin = ekor.anchorMax = new Vector2(diKanan ? 1f : 0f, 0f);
        ekor.anchoredPosition = new Vector2(diKanan ? -9f : 9f, y);   // 9 px masuk = menutup garis tepi badan
        ekor.localScale = new Vector3(diKanan ? 1f : -1f, 1f, 1f);
        ekor.localEulerAngles = new Vector3(0f, 0f, diKanan ? 90f : -90f);
    }

    void Update()
    {
        // muncul sedikit memantul (skala dari bawah)
        float k = Mathf.Clamp01((Time.time - munculPada) / 0.22f);
        float pantul = 1f + 0.08f * Mathf.Sin(k * Mathf.PI) * (1f - k);
        transform.localScale = Vector3.one * Mathf.Lerp(0.85f, 1f, 1f - (1f - k) * (1f - k)) * pantul;

        if (mengetik)
        {
            tampil += hurufPerDetik * Time.deltaTime;
            teks.maxVisibleCharacters = Mathf.FloorToInt(tampil);
            if (tampil >= teks.text.Length) Selesai(0f);
        }
        else if (Time.time >= hilangPada) gameObject.SetActive(false);

        if (panah != null && panah.gameObject.activeSelf)
            panah.anchoredPosition = posPanah + Vector2.right * 4f * Mathf.Sin(Time.time * 8f);
    }

    void Selesai(float masihBicara)
    {
        mengetik = false;
        teks.maxVisibleCharacters = int.MaxValue;
        berhentiPada = Time.time + masihBicara;
        hilangPada = Time.time + masihBicara + tampilSetelahSelesai;
        if (panah != null) panah.gameObject.SetActive(true);
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left) return;
        if (mengetik) Selesai(berhentiSetelahDiketuk);
        else gameObject.SetActive(false);
    }
}
