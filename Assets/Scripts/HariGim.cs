using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;

// Satu hari di GamePlay: siapkan hari (stok, kotak), putar event cerita hari itu, dan tampilkan Tutup Hari
// setelah warung tutup dan pelanggan terakhir pergi.
public class HariGim : MonoBehaviour
{
    [SerializeField] GameClock jam;
    [SerializeField] TMP_Text teksHari;
    [SerializeField] DialogCerita dialog;
    [SerializeField] PanelTutupHari panelTutup;
    [Tooltip("Untung bersih untuk 3 bintang, indeks 0 = hari 1; lewat ujung memakai angka terakhir. 60% = 2 bintang, ada yang dilayani = 1.")]
    [SerializeField] int[] targetPerHari = { 100000, 110000, 125000, 140000, 155000, 170000, 185000, 195000, 210000, 220000 };
    [SerializeField, Min(0f)] float jedaEvent = 1.5f;
    [Tooltip("Kurir kiriman Toko (Bang Udin): datang di awal hari bila ada topping/dekorasi yang baru dibeli.")]
    [SerializeField] DataPelanggan kurir;
    [Tooltip("Pengingat syarat hari berikutnya (Abah): bicara di awal hari yang diulang karena syaratnya belum lengkap.")]
    [SerializeField] DataPelanggan pemandu;
    [Tooltip("Mode Rush: pendapatan (bayaran dikurangi denda) untuk 3 bintang, indeks 0 = hari 1. 60% = 2 bintang, ada yang dilayani = 1.")]
    [SerializeField] int[] targetRushPerHari = { 370000, 390000, 410000, 430000, 450000, 470000, 490000, 510000, 530000, 550000 };
    [Tooltip("Mode Bebas: untung bersih untuk 3 bintang. 60% = 2 bintang.")]
    [SerializeField] int targetBebas = 250000;

    // Diisi Pelanggan; dikosongkan tiap hari mulai.
    public static int Dilayani, Kabur, Pendapatan;

    int hari, uangAwal;
    bool tutup, paksa, dimodali;

    public static HariGim I { get; private set; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() { I = null; sudahNgobrol.Clear(); }
    void OnDestroy() { if (I == this) I = null; }

    // Panel developer: tutup warung sekarang dan tampilkan ringkasan walau pelanggan masih ada.
    public void PaksaTutup()
    {
        if (tutup) return;
        paksa = true;
        jam.TutupSekarang();
    }

    void Awake()
    {
        I = this;
        hari = DataPemain.HariIni;
        Dilayani = Kabur = Pendapatan = 0;
        dimodali = DataPemain.TambahModal();   // sebelum uangAwal, jadi tidak dihitung untung
        uangAwal = DataPemain.Uang;
        DataPemain.MulaiHariMain();
        BakiAdonan.IsiUlang();
        KotakSiap.Daftar.Clear();
        if (teksHari != null) teksHari.text = GameModeManager.IsBebasMode ? "Bebas " + DataPemain.HariBebas
                                          : (GameModeManager.IsRushMode ? "Rush Hari " : "Hari ") + hari;
        if (teksHari != null && !teksHari.enableAutoSizing)
        {
            // "Rush Hari 10" lebih panjang dari kotak jam: huruf mengecil sendiri, satu baris
            teksHari.fontSizeMax = teksHari.fontSize;
            teksHari.fontSizeMin = teksHari.fontSize * 0.6f;
            teksHari.textWrappingMode = TextWrappingModes.NoWrap;
            teksHari.enableAutoSizing = true;
        }
    }

    IEnumerator Start()
    {
        if (dimodali && (GameModeManager.IsRushMode || dialog == null || pemandu == null))
            PesanDapur.Tampil($"Uangmu menipis. Abah tambah modal jadi Rp {HudUang.FormatAngka(DataPemain.ModalAwal)}");
        if (GameModeManager.IsRushMode || dialog == null) yield break;   // Rush: tanpa event cerita & kiriman
        if (GameModeManager.IsBebasMode) { yield return PesanModal(); yield return AntarKiriman(); yield break; }   // Bebas: tanpa komik & event, kiriman tetap

        // Putar komik pembuka / inti hari ini (gaya Zenless Zone Zero) sekali per save sebelum kios mulai ramai
        var komik = DataKomik.UntukHari(hari);
        if (komik != null && komik.SiapDiputar && !DataPemain.CeritaTerbuka(komik.id))
        {
            KomikCutscenePlayer.Putar(komik);
            while (KomikCutscenePlayer.Berjalan) yield return null;
            // Jika bab inti (mis. H6 / H9), tandai event meja hari itu agar tidak mengulang dialog panjang yang sama
            if (komik.adalahBabInti)
            {
                var evInti = DataCerita.Semua.FirstOrDefault(c => c.hari == hari && c.tokoh != null);
                if (evInti != null && !string.IsNullOrEmpty(evInti.id))
                    DataPemain.BukaCerita(evInti.id);
            }
        }

        // event bertokoh datang sebagai pelanggan pertama hari itu (AntreanPelanggan.EventHariIni -> Ngobrol)
        var ev = DataCerita.Semua.FirstOrDefault(c => c.hari == hari && c.tokoh == null && !DataPemain.CeritaTerbuka(c.id));
        if (ev != null)
        {
            yield return new WaitForSeconds(jedaEvent);
            dialog.Putar(ev);
        }
        yield return PesanModal();
        yield return AntarKiriman();
        yield return IngatkanSyarat();
    }

    IEnumerator PesanModal()
    {
        if (!dimodali || pemandu == null) yield break;
        yield return PutarBaris(pemandu, "Modal dari Abah", new System.Collections.Generic.List<string>
        {
            "Nak, uangmu tinggal sedikit, ya? Buat beli bahan aja nggak cukup.",
            $"Ini Abah tambahin modal, jadi pas Rp {HudUang.FormatAngka(DataPemain.ModalAwal)}. Dipakai belanja bahan dulu, jangan buat yang lain.",
            "> Makasih, Bah! Aku lebih hati-hati."
        });
    }

    // Hari ini diulang karena syarat hari berikutnya (DataSyaratHari) belum lengkap: Abah menyebut yang masih kurang.
    IEnumerator IngatkanSyarat()
    {
        if (pemandu == null || !DataPemain.HariTertahan || hari != DataPemain.HariMain) yield break;
        int besok = DataPemain.HariTerbuka;
        var s = DataSyaratHari.Untuk(besok);
        var baris = new System.Collections.Generic.List<string> { $"Nak, sebelum kita lanjut ke Hari {besok}, masih ada yang perlu disiapin." };
        if (DataSyaratHari.RushKurang(s))
            baris.Add($"Tamatkan Mode Rush sampai Hari {s.rushSelesai} dulu, lewat HP-ku. Pelanggannya datang barengan, jadi latihan biar tanganmu makin cepat.");
        foreach (var b in DataSyaratHari.BarangKurang(s))
            baris.Add(b.Terkunci
                ? $"Terus beli {b.nama} di Toko. Barangnya baru kebuka {(b.rushSyarat > 0 ? $"setelah kamu menyelesaikan Rush Hari {b.rushSyarat}" : $"mulai Hari {b.hariSyarat}")}."
                : $"Terus beli {b.nama} di Toko. {(b.kategori == KategoriItem.Dekorasi ? "Warung kita harus kelihatan makin cantik!" : "Pelanggan udah pada nanyain.")}");
        baris.Add("Sementara itu, hari ini kita buka warung kayak kemarin dulu. Lumayan buat nambah modal.");
        baris.Add("> Siap, Bah!");
        yield return PutarBaris(pemandu, "Pesan Abah", baris);
    }

    // obrolan yang sudah didengar selama gim berjalan (tidak disimpan): hari yang diulang tidak mengulang obrolan yang sama
    static readonly System.Collections.Generic.HashSet<DataPelanggan.Obrolan> sudahNgobrol = new System.Collections.Generic.HashSet<DataPelanggan.Obrolan>();

    // Mode cerita: pelanggan mengobrol dulu di balon besar sebelum menyebut pesanan.
    // ev = event cerita hari ini (tokohnya pelanggan ini), selain itu obrolan tokoh yang belum didengar (yang terbaru dulu).
    public IEnumerator Ngobrol(Pelanggan p, DataCerita ev)
    {
        if (ev != null)
        {
            while (OpeningCutsceneManager.Berjalan || KomikCutscenePlayer.Berjalan || TutorialAbahManager.AdaTutorial || dialog.Tampil) yield return null;
            dialog.Putar(ev, false, p);
            while (dialog.Tampil) yield return null;
            yield break;
        }
        var t = p.Tokoh;
        // Mode Bebas (sesudah tamat): hanya obrolan sesudah festival (dariHari lewat hari cerita terakhir)
        bool bebas = GameModeManager.IsBebasMode;
        var bisa = t.obrolan.Where(o => (bebas ? o.dariHari > DataPemain.HariCerita : o.dariHari <= hari)
                                        && !string.IsNullOrWhiteSpace(o.isi)).ToList();
        if (bisa.Count == 0) yield break;
        var baru = bisa.Where(o => !sudahNgobrol.Contains(o)).ToList();
        var pilih = baru.Count > 0 ? baru.OrderByDescending(o => o.dariHari).ThenBy(_ => Random.value).First()
                                   : bisa[Random.Range(0, bisa.Count)];
        sudahNgobrol.Add(pilih);
        var baris = pilih.isi.Split('\n').Select(b => b.Trim()).Where(b => b.Length > 0).ToList();
        yield return PutarBaris(t, t.nama, baris, p);
    }

    // Dialog sekali jalan (tidak masuk daftar Cerita), menunggu cutscene/tutorial/dialog lain selesai dulu.
    IEnumerator PutarBaris(DataPelanggan tokoh, string judul, System.Collections.Generic.List<string> baris, Pelanggan diMeja = null)
    {
        while (OpeningCutsceneManager.Berjalan || KomikCutscenePlayer.Berjalan || TutorialAbahManager.AdaTutorial || dialog.Tampil) yield return null;
        var c = ScriptableObject.CreateInstance<DataCerita>();
        c.name = judul;
        c.id = "";
        c.judul = judul;
        c.tokoh = tokoh;
        c.dialog = baris.ToArray();
        dialog.Putar(c, true, diMeja);
        while (dialog.Tampil) yield return null;
        Destroy(c);
    }

    // Bang Udin mengantar barang yang dibeli di Toko, sesudah cutscene/tutorial/event hari ini selesai.
    IEnumerator AntarKiriman()
    {
        if (kurir == null || !DataPemain.AdaKiriman) yield break;
        yield return new WaitForSeconds(jedaEvent);
        while (OpeningCutsceneManager.Berjalan || KomikCutscenePlayer.Berjalan || TutorialAbahManager.AdaTutorial || dialog.Tampil) yield return null;
        yield return new WaitForSeconds(0.6f);
        while (dialog.Tampil) yield return null;
        if (!DataPemain.AdaKiriman) yield break;

        var semua = DataItemToko.Semua;
        var barang = DataPemain.AmbilKiriman().Select(id => semua.FirstOrDefault(i => i.id == id)).Where(i => i != null).ToList();
        if (barang.Count == 0) yield break;
        var topping = barang.Where(i => i.kategori == KategoriItem.Topping).Select(i => i.nama).ToList();
        var dekor = barang.Where(i => i.kategori == KategoriItem.Dekorasi).Select(i => i.nama).ToList();

        var baris = new System.Collections.Generic.List<string> { "Permisi, Juragan! Kiriman dari Toko sudah sampai, nih." };
        if (topping.Count > 0)
        {
            baris.Add($"Ini {Gabung(topping)}. Sudah saya taruh di dapur, tinggal dipakai.");
            baris.Add($"Di pasar {Gabung(topping)} lagi tren, lho. Beberapa hari ini pasti banyak yang pesan!");
        }
        if (dekor.Count > 0)
            baris.Add($"Terus ada {Gabung(dekor)}. Pasangnya lewat tombol Dekorasi di Menu Pagi, ya.");
        baris.Add("> Makasih, Bang Udin!");
        baris.Add("Sama-sama! Kalau belanja lagi, saya yang antar. Semoga laris!");

        yield return PutarBaris(kurir, "Kiriman Toko", baris);
    }

    static string Gabung(System.Collections.Generic.List<string> nama) =>
        nama.Count == 1 ? nama[0] : string.Join(", ", nama.Take(nama.Count - 1)) + " sama " + nama[nama.Count - 1];

    void Update()
    {
        if (tutup || jam.IsOpen || (dialog != null && dialog.Tampil) || KomikCutscenePlayer.Berjalan) return;
        if (!paksa && AntreanPelanggan.I != null && AntreanPelanggan.I.AdaPelanggan) return;
        int untung = DataPemain.Uang - uangAwal;
        // akhir Hari 10 cerita: penutup (Abah, hasil festival) lalu ringkasan seperti biasa.
        // Bintang <= 1 = penutup kalah ("TamatRendah"). Sekali saja: lewat Hari 10 angka harinya tetap 10.
        if (dialog != null && !GameModeManager.IsRushMode && !GameModeManager.IsBebasMode && hari == DataPemain.HariCerita
            && !DataPemain.CeritaTerbuka("Tamat") && !DataPemain.CeritaTerbuka("TamatRendah"))
        {
            string id = Bintang(untung, targetPerHari) >= 2 ? "Tamat" : "TamatRendah";
            var tamat = DataCerita.Semua.FirstOrDefault(c => c.id == id);
            DataTugas.Catat(SyaratTugas.Tamat);
            var komik = DataKomik.Penutup(id);
            if (komik != null) { DataPemain.BukaCerita(id); KomikCutscenePlayer.Putar(komik, false); return; }
            if (tamat != null) { dialog.Putar(tamat); return; }
        }
        tutup = true;
        if (GameModeManager.IsBebasMode)
            panelTutup.TampilBebas(DataPemain.HariBebas, Dilayani, Kabur, Pendapatan, untung, BintangDari(untung, targetBebas));
        else if (GameModeManager.IsRushMode)
            panelTutup.TampilRush(hari, Dilayani, Kabur, Pendapatan, untung, Bintang(Pendapatan, targetRushPerHari));
        else
            panelTutup.Tampil(hari, Dilayani, Kabur, Pendapatan, untung, Bintang(untung, targetPerHari));
    }

    int Bintang(int nilai, int[] targetHari) => BintangDari(nilai, targetHari[Mathf.Clamp(hari, 1, targetHari.Length) - 1]);

    int BintangDari(int nilai, int target)
    {
        return nilai >= target ? 3 : nilai >= target * 0.6f ? 2 : Dilayani > 0 ? 1 : 0;
    }
}
