using System;
using System.Collections.Generic;
using UnityEngine;

// Langkah interaktif tutorial bersama Abah: martabak manis (lanjutan cutscene pembuka Hari 1)
// dan martabak telur (awal Hari 2).
// Disesuaikan dengan dapur manis sekarang: kompor tidak punya tombol (cukup dijelaskan), adonan diratakan,
// minigame tekan zona hijau, gula ditabur saat bersarang, topping cokelat saja.
public enum LangkahTutorial
{
    None,               // hanya penjelasan, tanpa aksi pemain
    TuangAdonan,        // klik teko adonan -> adonan masuk wajan
    RatakanAdonan,      // seret melingkar di wajan
    MasakSampaiSarang,  // tekan wajan / Spasi di zona hijau sampai sarang muncul
    TaburGula,          // klik toples gula
    MasakSampaiMatang,  // tekan hijau lagi sampai matang
    AngkatKeTalenan,    // seret martabak dari wajan ke talenan
    OlesMentega,        // pilih mentega, oles martabak
    TaburCokelat,       // pilih meses cokelat, tabur
    Lipat,              // seret gagang lipat ke bawah
    Potong,             // pegang pisau, potong 8
    Kemas,              // seret martabak ke kotak pembungkus
    KembaliKeMeja,      // tombol Ke Meja
    BalikPapan,         // klik papan TUTUP -> BUKA, lalu pelanggan pertama datang
    SerahkanKotak,      // ketuk kotak di meja lalu ketuk pelanggan

    // ----- Tutorial martabak telur (Hari 2). Ditambah di akhir supaya angka langkah lama tetap. -----
    AmbilKulit,             // ketuk baki -> kulit melebar di talenan
    MasukkanTelur,          // telur ayam ke mangkuk (minimal telurMinimal butir)
    MasukkanIsian,          // isian contoh (daun bawang) ke mangkuk
    KocokAdonan,            // ketuk mangkuk, gosok sampai rata -> tertuang & terlipat sendiri
    TuangMinyak,            // ketuk botol minyak
    TaruhDiWajan,           // ketuk martabak, ketuk wajan
    GorengTelur,            // tekan zona hijau sampai matang
    AngkatTelurKeTalenan,   // ketuk martabak di wajan, ketuk talenan
    PotongTelur,            // pegang pisau, minimal 1 sayatan tegak + 1 mendatar
    KemasTelur              // ketuk martabak, ketuk kotak (kotak dibawa sendiri ke meja depan)
}

[Serializable]
public class BeatTutorial
{
    [Tooltip("Label bebas untuk Inspector (mis. \"Tahap 2: Tuang adonan\").")]
    public string catatan;
    [Tooltip("Baris penjelasan Abah (mode penjelasan: Abah besar + kotak dialog). {tamu} = nama pelanggan pertama.")]
    public List<DialogueLine> lines = new List<DialogueLine>();
    [Tooltip("Aksi pemain sesudah baris-baris di atas (mode mini-guide: Abah ke pojok, target disorot, yang lain dikunci).")]
    public LangkahTutorial langkah;
    [Tooltip("Petunjuk singkat di balon kecil Abah selama aksi.")]
    [TextArea(1, 3)] public string petunjuk;
}

[CreateAssetMenu(menuName = "Juragan Martabak/Tutorial Sequence")]
public class TutorialSequence : ScriptableObject
{
    [Tooltip("Ditandai selesai lewat DataPemain.BukaCerita(id), jadi hanya sekali per save.")]
    public string tutorialId = "tutorial_abah";
    public List<BeatTutorial> beats = new List<BeatTutorial>();

    [Header("Dialog reaksi (safety net, tampil di balon kecil)")]
    [Tooltip("Menekan wajan saat sutil di zona merah (selama tutorial tidak menambah tanda gosong).")]
    public DialogueLine reaksiTerlaluCepat;
    [Tooltip("Mengetuk topping sebelum mentega dioles.")]
    public DialogueLine reaksiMenteganDulu;
    [Tooltip("Martabak dibuang ke tong sampah: tutorial mundur ke tuang adonan.")]
    public DialogueLine reaksiDibuang;
    [Tooltip("Mengetuk tempat yang sedang dikunci.")]
    public DialogueLine reaksiSalahTempat;
}
