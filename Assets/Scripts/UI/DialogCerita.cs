using System.Collections;
using System.Linq;
using UnityEngine;

// Dialog event cerita & obrolan pelanggan di meja depan, memakai kotak dialog yang sama dengan tutorial
// (DialogueUIController "Layar": kotak bawah, tag nama, panah lanjut, Log/Auto/Skip, suara ketik).
// Tanpa pelanggan: tokoh besar dari bawah layar di belakang kotak. Pelanggan di meja yang bicara (obrolan sebelum pesan):
// tanpa tokoh besar, mulut pelanggan itu yang bergerak. Baris diawali ">" = ucapan pemain ("Kamu").
// Gim dijeda (timeScale 0) selama dialog. Selesai/Skip = cerita terbuka -> barang Toko yang menunggu cerita ini terbuka.
public class DialogCerita : MonoBehaviour
{
    [SerializeField] UnityEngine.UI.Image potret;
    [SerializeField] DialogueUIController layar;
    [SerializeField] float framePerDetik = 8f;

    DataCerita cerita;
    Pelanggan meja;
    bool bicara;
    Coroutine jalan;

    public bool Tampil => gameObject.activeSelf;

    // ulang = diputar dari aplikasi Cerita: tanpa baris "bisa dibeli". diMeja = pelanggan di meja yang bicara.
    public void Putar(DataCerita c, bool ulang = false, Pelanggan diMeja = null)
    {
        cerita = c;
        meja = diMeja;
        bicara = false;
        potret.gameObject.SetActive(meja == null);
        potret.color = Color.white;
        var buka = ulang ? new DataItemToko[0] : DataItemToko.Semua.Where(i => i.ceritaSyarat == c).ToArray();
        var baris = buka.Length == 0 ? c.dialog : c.dialog.Append(KalimatBuka(buka)).ToArray();
        Time.timeScale = 0f;
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        layar.Bersihkan();
        layar.SkipDiminta -= Selesai;
        layar.SkipDiminta += Selesai;
        if (jalan != null) StopCoroutine(jalan);
        jalan = StartCoroutine(Jalankan(baris));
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

    IEnumerator Jalankan(string[] baris)
    {
        yield return layar.Muncul();
        string namaTokoh = cerita.tokoh != null ? cerita.tokoh.nama : "";
        foreach (var b in baris)
        {
            bool pemain = b.StartsWith(">");
            potret.color = pemain ? new Color(0.55f, 0.55f, 0.55f) : Color.white;
            var l = new DialogueLine
            {
                speaker = pemain ? Speaker.Pemain : namaTokoh == "Abah" ? Speaker.Abah : namaTokoh == "Pak Kumis" ? Speaker.PakKumis : Speaker.Pelanggan,
                speakerDisplayName = pemain ? "Kamu" : namaTokoh,
                dialogueText = pemain ? b.Substring(1).TrimStart() : b
            };
            DataSuara.Putar(Suara.DialogBaris);
            yield return layar.Tampilkan(l, ya => bicara = ya && !pemain);
        }
        yield return layar.Hilang();
        jalan = null;
        Selesai();
    }

    // LateUpdate: menimpa wajah yang diatur Pelanggan.Update saat pelanggan di meja yang bicara.
    void LateUpdate()
    {
        var frame = meja != null ? meja.Tokoh.tenang
            : cerita.potret != null && cerita.potret.Length > 0 ? cerita.potret : cerita.tokoh != null ? cerita.tokoh.tenang : null;
        if (frame == null || frame.Length == 0) return;
        int f = bicara ? Mathf.FloorToInt(Time.unscaledTime * framePerDetik) % frame.Length : 0;
        (meja != null ? meja.Tubuh : potret).sprite = frame[f];
    }

    void Selesai()
    {
        if (!Tampil) return;
        if (jalan != null) { StopCoroutine(jalan); jalan = null; }
        if (!string.IsNullOrEmpty(cerita.id)) DataPemain.BukaCerita(cerita.id);   // kiriman Bang Udin / obrolan: tanpa id
        Time.timeScale = 1f;
        meja = null;
        bicara = false;
        gameObject.SetActive(false);
    }

    void OnDisable() { if (Time.timeScale == 0f) Time.timeScale = 1f; }
}
