using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum JenisBahan { TelurAyam, TelurBebek, Ayam, Kornet, Sapi, Sosis, DaunBawang }

// Ketuk wadah -> bahan terpegang dan mengikuti kursor. Wadah selain telur juga memutar gundukan naik,
// dan gundukan tetap di atas sampai wadah lain diketuk (lalu diputar mundur).
[RequireComponent(typeof(Image))]
public class WadahBahan : MonoBehaviour, IPointerClickHandler
{
    static readonly string[] NamaBahan = { "Telur ayam", "Telur bebek", "Ayam", "Kornet", "Daging sapi", "Sosis", "Daun bawang" };
    static WadahBahan terangkat;

    public JenisBahan jenis;
    [SerializeField] DataDapurTelur data;
    [SerializeField] Sprite spriteGembok;
    [Tooltip("8 frame gundukan naik; frame 1 = wadah penuh. Kosong untuk telur.")]
    [SerializeField] Sprite[] frameAngkat;
    [Tooltip("Gambar yang tertinggal di kulit tiap kali ditaruh.")] public Sprite spriteIsian;
    [Tooltip("Ukuran gambar isian dibanding kulit (1 = sebesar kulit).")]
    [Range(0.05f, 1f)] public float skalaIsian = 1f;
    [Tooltip("Animasi saat dijatuhkan ke kulit (telur pecah), frame terakhir sama dengan Sprite Isian. Boleh kosong.")]
    public Sprite[] frameMasuk;
    [Tooltip("Gambar setelah diaduk. Kosong untuk telur.")] public Sprite spriteBintik;
    public Sprite spritePegang;
    public float ukuranPegang = 110f;
    [Tooltip("Detik antar taburan saat klik ditahan/diseret di mangkuk (0 = satu per klik). Untuk bahan kecil yang banyak, mis. sosis.")]
    [Min(0f)] public float jedaTabur;
    [Tooltip("Ketahanan gumpalannya di mangkuk (1 = normal). Bahan tabur kecil dibuat rapuh supaya cepat rata.")]
    [Range(0.1f, 1f)] public float kekuatanGumpalan = 1f;
    [Tooltip("Potongan satuan bahan (kanvas = ukuran asli di kanvas 640): mengisi celah kuning lipatan; bahan tabur juga ditabur sebanyak jumlahnya di atas adonan.")]
    public Sprite[] potongan;
    [Tooltip("Pengali ukuran potongan (1 = ukuran aslinya di kanvas 640).")]
    [Range(0.1f, 2f)] public float skalaPotongan = 1f;

    Image img;
    Coroutine jalan;
    int frameKini;

    public bool Telur => jenis == JenisBahan.TelurAyam || jenis == JenisBahan.TelurBebek;
    public string Nama => NamaBahan[(int)jenis];

    bool terkunci;

    void Awake() => img = GetComponent<Image>();

    // Barang Toko dibeli hanya di Menu Pagi, jadi cukup dicek sekali saat dapur dimuat.
    void Start()
    {
        terkunci = !Pesanan.Tersedia(jenis);
        if (terkunci) GembokWadah.Pasang(img, spriteGembok);
    }

    void OnDestroy()
    {
        if (terangkat == this) terangkat = null;
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left || PeganganDapur.I.Martabak != null || PeganganDapur.I.Pisau != null) return;
        if (terkunci) { GembokWadah.PesanBelumPunya(Nama); return; }
        if (terangkat != this)
        {
            if (terangkat != null) terangkat.Putar(false);
            terangkat = null;
            if (frameAngkat.Length > 0)
            {
                terangkat = this;
                Putar(true);
            }
        }
        PeganganDapur.I.Pegang(this);
    }

    void Putar(bool naik)
    {
        if (jalan != null) StopCoroutine(jalan);
        jalan = StartCoroutine(Animasi(naik));
    }

    // Mulai dari frame yang sedang tampil, jadi bisa dibalik di tengah jalan.
    IEnumerator Animasi(bool naik)
    {
        var jeda = new WaitForSeconds(data.durasiAngkat / frameAngkat.Length);
        int akhir = naik ? frameAngkat.Length - 1 : 0;
        while (frameKini != akhir)
        {
            frameKini += naik ? 1 : -1;
            img.sprite = frameAngkat[frameKini];
            yield return jeda;
        }
        jalan = null;
    }
}
