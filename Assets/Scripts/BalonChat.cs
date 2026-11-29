using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Balon chat pelanggan: teks muncul huruf demi huruf. Ketuk saat masih berjalan -> seluruh teks langsung tampil,
// pelanggan berhenti bicara 1 detik kemudian. Setelah selesai, balon hilang sendiri (atau diketuk).
public class BalonChat : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] TMP_Text teks;
    [SerializeField, Min(1f)] float hurufPerDetik = 28f;
    [SerializeField, Min(0f)] float tampilSetelahSelesai = 3f;
    [SerializeField, Min(0f)] float berhentiSetelahDiketuk = 1f;

    float tampil, berhentiPada, hilangPada;
    bool mengetik;

    // Mulut pelanggan bergerak selama ini true.
    public bool Berbicara => mengetik || Time.time < berhentiPada;
    public bool Terlihat => gameObject.activeSelf;

    public void Tampilkan(string isi)
    {
        gameObject.SetActive(true);
        teks.text = isi;
        teks.maxVisibleCharacters = 0;
        tampil = 0f;
        mengetik = true;
        berhentiPada = 0f;
        hilangPada = float.MaxValue;
    }

    void Update()
    {
        if (mengetik)
        {
            tampil += hurufPerDetik * Time.deltaTime;
            teks.maxVisibleCharacters = Mathf.FloorToInt(tampil);
            if (tampil >= teks.text.Length) Selesai(0f);
        }
        else if (Time.time >= hilangPada) gameObject.SetActive(false);
    }

    void Selesai(float masihBicara)
    {
        mengetik = false;
        teks.maxVisibleCharacters = int.MaxValue;
        berhentiPada = Time.time + masihBicara;
        hilangPada = Time.time + masihBicara + tampilSetelahSelesai;
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left) return;
        if (mengetik) Selesai(berhentiSetelahDiketuk);
        else gameObject.SetActive(false);
    }
}
