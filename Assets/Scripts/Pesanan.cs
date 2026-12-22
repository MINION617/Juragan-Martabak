using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum Grade { Sempurna, Bagus, Cukup, Gagal }

public enum JenisMartabak
{
    Telur = 0,
    Manis = 1
}

public enum TakaranTopping
{
    Sedikit = 0,
    Sedang = 1,
    Banyak = 2
}

// Satu pesanan pelanggan (Martabak Telur atau Martabak Manis) beserta dialog & penilaiannya terhadap isi kotak dari dapur.
public class Pesanan
{
    public JenisMartabak jenis;

    // Kriteria Martabak Telur
    public JenisBahan telur;
    public int jumlahTelur;
    public readonly Dictionary<JenisBahan, int> isian = new Dictionary<JenisBahan, int>();   // bahan -> porsi takaran Sedang
    public readonly Dictionary<JenisBahan, TakaranTopping> takaranIsian = new Dictionary<JenisBahan, TakaranTopping>();   // kosong = Sedang
    public int potong;

    // Kriteria Martabak Manis
    public readonly Dictionary<JenisTopping, TakaranTopping> toppingManis = new Dictionary<JenisTopping, TakaranTopping>();
    public bool harusDipotong = true;
    public bool harusDilipat = true;

    public int harga;
    public int bonusTema;    // > 0 = pesanan khusus tema: bonus kalau hasilnya Sempurna / Bagus
    public string kalimat;   // cara pelanggan menyebut pesanannya di balon chat & kertas cek pesanan

    static readonly string[] NamaBahan = { "telur ayam", "telur bebek", "Ayam", "Kornet", "Sapi", "Sosis", "Daun bawang" };
    static readonly string[] IdToko = { "TelurAyam", "TelurBebek", "Ayam", "Kornet", "Daging", null, "DaunBawang" };   // sosis tidak dijual di Toko

    static readonly JenisTopping[] SemuaToppingManis =
    {
        JenisTopping.Keju,
        JenisTopping.Meses,
        JenisTopping.SelaiMerah,
        JenisTopping.Kacang,
        JenisTopping.SelaiBlueberry,
        JenisTopping.SelaiHijau,
        JenisTopping.Pisang
    };

    public static string NamaToppingManis(JenisTopping j) => j switch
    {
        JenisTopping.Keju => "keju",
        JenisTopping.Meses => "meses",
        JenisTopping.SelaiMerah => "selai stroberi",
        JenisTopping.Kacang => "kacang",
        JenisTopping.SelaiBlueberry => "selai blueberry",
        JenisTopping.SelaiHijau => "selai matcha",
        JenisTopping.Pisang => "pisang",
        _ => "topping"
    };

    // Bahan martabak telur boleh muncul di pesanan hanya kalau pemain sudah memilikinya.
    public static bool Tersedia(JenisBahan j)
    {
        return DimilikiToko(IdToko[(int)j]);
    }

    public static bool Tersedia(JenisTopping t) => DimilikiToko(IdTopping(t));

    static bool Tren(JenisBahan j) => IdToko[(int)j] != null && DataPemain.LagiTren(IdToko[(int)j]);
    static bool Tren(JenisTopping t) => IdTopping(t) != null && DataPemain.LagiTren(IdTopping(t));

    // Dengan peluang peluangTren, satu topping yang lagi tren dipindah ke depan daftar acak supaya pasti terpilih.
    static List<T> UtamakanTren<T>(List<T> acak, System.Func<T, bool> tren, DataPesanan d)
    {
        var lagiTren = acak.Where(tren).ToList();
        if (lagiTren.Count == 0 || Random.value >= d.peluangTren) return acak;
        var t = lagiTren[Random.Range(0, lagiTren.Count)];
        acak.Remove(t);
        acak.Insert(0, t);
        return acak;
    }

    // Topping manis dapur -> barang Toko.
    static string IdTopping(JenisTopping t) => t switch
    {
        JenisTopping.Meses => "Cokelat",
        JenisTopping.Keju => "Keju",
        JenisTopping.Kacang => "Kacang",
        JenisTopping.Pisang => "Pisang",
        JenisTopping.SelaiMerah => "SelaiStroberi",
        JenisTopping.SelaiBlueberry => "SelaiBlueberry",
        JenisTopping.SelaiHijau => "SelaiMatcha",
        _ => null
    };

    static bool DimilikiToko(string id)
    {
        if (id == null) return true;
        var item = DataItemToko.Semua.FirstOrDefault(i => i.id == id);
        return item == null || item.Dimiliki;
    }

    // Martabak telur baru dipesan pelanggan acak setelah tutorial telur Abah (awal Hari 2) selesai atau dilewati.
    public const string IdTutorialTelur = "tutorial_telur";
    public static bool TelurTerkunci => !GameModeManager.IsRushMode && DataPemain.HariIni <= 2
                                        && !DataPemain.CeritaTerbuka(IdTutorialTelur);

    public static Pesanan Acak(DataPesanan d)
    {
        bool pilihManis = TelurTerkunci || Random.value < d.peluangMartabakManis;
        return pilihManis ? AcakManis(d) : AcakTelur(d);
    }

    public static Pesanan AcakTelur(DataPesanan d)
    {
        var p = new Pesanan
        {
            jenis = JenisMartabak.Telur,
            telur = Tersedia(JenisBahan.TelurBebek) && Random.value < (Tren(JenisBahan.TelurBebek) ? d.peluangTren : d.peluangTelurBebek)
                ? JenisBahan.TelurBebek : JenisBahan.TelurAyam,
            jumlahTelur = Random.value < d.peluangSpesial ? 4 : 2,
            potong = d.pilihanPotong[Random.Range(0, d.pilihanPotong.Length)],
        };
        var calon = UtamakanTren(new[] { JenisBahan.Ayam, JenisBahan.Kornet, JenisBahan.Sapi, JenisBahan.Sosis, JenisBahan.DaunBawang }
            .Where(Tersedia).OrderBy(_ => Random.value).ToList(), Tren, d);
        int k = Random.Range(1, Mathf.Min(RushAwal ? 1 : d.maksJenisIsian, calon.Count) + 1);
        foreach (var j in calon.Take(k)) { p.isian[j] = d.rekomendasi[(int)j]; p.takaranIsian[j] = AcakTakaran(); }
        p.harga = d.HargaTelur(p.telur, p.jumlahTelur, p.isian.Keys);
        p.kalimat = p.BuatKalimatTelur();
        return p;
    }

    // Rush Hari 1-3: pesanan sederhana (1 isian / 1 topping) supaya cepat dibuat.
    static bool RushAwal => GameModeManager.IsRushMode && GameModeManager.HariRush <= 3;

    public static Pesanan AcakManis(DataPesanan d)
    {
        var p = new Pesanan
        {
            jenis = JenisMartabak.Manis,
            harusDipotong = true,
            harusDilipat = Random.value >= d.peluangManisTidakDilipat,
            potong = d.pilihanPotong[Random.Range(0, d.pilihanPotong.Length)],
        };

        int maksTopping = RushAwal ? 1 : Mathf.Clamp(d.maksJenisToppingManis, 1, 3);
        int jumlahJenis = Random.Range(1, maksTopping + 1);
        var pilihan = UtamakanTren(SemuaToppingManis.Where(Tersedia).OrderBy(_ => Random.value).ToList(), Tren, d)
            .Take(jumlahJenis).ToList();

        foreach (var t in pilihan)
        {
            p.toppingManis[t] = AcakTakaran();
        }

        p.harga = d.HargaManis(p.toppingManis.Keys);
        p.kalimat = p.BuatKalimatManis();
        return p;
    }

    // ===== Pesanan khusus tema (Mode Bebas) =====
    public const string TemaMerahPutih = "Merah Putih", TemaPuasa = "Puasa";

    // Topping wajib tiap tema; pesanan hanya muncul kalau semuanya sudah dimiliki.
    static JenisTopping[] ToppingTema(string tema) => tema == TemaMerahPutih
        ? new[] { JenisTopping.SelaiMerah, JenisTopping.Keju }
        : new[] { JenisTopping.Pisang, JenisTopping.Meses };

    static readonly string[] KalimatMerahPutih =
    {
        "Merdeka! Aku mau martabak merah putih: {0}. Biarkan terbuka biar warnanya kelihatan, dipotong {1} ya!",
        "Buat lomba tujuh belasan nih! Martabak merah putih pakai {0}. Jangan dilipat, dipotong {1} ya."
    };

    static readonly string[] KalimatPuasa =
    {
        "Buat buka puasa sekeluarga nih! Martabak manis {0}. Dilipat, terus dipotong {1} biar kebagian semua.",
        "Pesan takjil spesial dong, martabak manis {0}. Dilipat dan dipotong {1} ya, sebentar lagi buka."
    };

    // null = tidak ada pesanan khusus kali ini (bukan Mode Bebas, tema tidak terpasang, atau tidak kena peluang).
    public static Pesanan AcakTema(DataPesanan d, float jam)
    {
        if (!GameModeManager.IsBebasMode) return null;
        var tema = new[] { TemaMerahPutih, TemaPuasa }
            .Where(t => DataItemToko.TemaTerpasang(t) && ToppingTema(t).All(Tersedia)).ToArray();
        if (tema.Length == 0) return null;
        string pilih = Pilih(tema);
        bool puasa = pilih == TemaPuasa;
        if (Random.value >= (puasa && jam >= 17f && jam < 18f ? d.peluangJelangBuka : d.peluangPesananTema)) return null;

        var p = new Pesanan
        {
            jenis = JenisMartabak.Manis,
            harusDilipat = puasa,
            potong = puasa ? 8 : d.pilihanPotong[Random.Range(0, d.pilihanPotong.Length)],
            bonusTema = d.bonusPesananTema,
        };
        foreach (var t in ToppingTema(pilih)) p.toppingManis[t] = AcakTakaran();
        p.harga = d.HargaManis(p.toppingManis.Keys);
        var isi = GabungDaftarKata(p.toppingManis.Select(kv => NamaToppingManis(kv.Key) + KeteranganTakaranManis(kv.Value)).ToList());
        p.kalimat = string.Format(Pilih(puasa ? KalimatPuasa : KalimatMerahPutih), isi, Angka[p.potong]);
        return p;
    }

    static readonly string[] Pembuka = { "Bang, ", "Mas, ", "Kak, ", "Permisi, ", "Halo, ", "" };
    static readonly string[] Penutup = { "Makasih!", "Ditunggu ya.", "Jangan lama-lama ya!", "Makasih, Bang." };
    static readonly string[] Angka = { "", "satu", "dua", "tiga", "empat", "lima", "enam", "tujuh", "delapan" };

    static readonly string[] PesanManisAwal =
    {
        "pesan martabak manis satu ya",
        "mau martabak manis satu dong",
        "beli martabak manis satu ya",
        "bikinin martabak manis satu dong"
    };

    static readonly string[] KalimatMatangDanPotong =
    {
        "Masaknya sampai matang pas jangan gosong, terus dipotong {0} ya.",
        "Panggang yang matang empuk jangan sampai gosong, sama dipotong {0} ya.",
        "Tolong masak matang pas nggak gosong dan jangan lupa dipotong {0}.",
        "Yang matang merata jangan gosong ya, terus dipotong {0} sekalian."
    };

    static readonly string[] KalimatTidakDilipat =
    {
        "Nggak usah dilipat ya, dibiarkan terbuka aja.",
        "Jangan dilipat ya, yang terbuka aja.",
        "Biarin terbuka, nggak usah dilipat."
    };

    static T Pilih<T>(T[] isi) => isi[Random.Range(0, isi.Length)];

    static TakaranTopping AcakTakaran()
    {
        float r = Random.value;
        return r < 0.30f ? TakaranTopping.Sedikit : r < 0.62f ? TakaranTopping.Sedang : TakaranTopping.Banyak;
    }

    public TakaranTopping TakaranIsian(JenisBahan j) => takaranIsian.TryGetValue(j, out var t) ? t : TakaranTopping.Sedang;

    // Isian telur memakai zona yang sama dengan topping manis: porsi takaran Sedang ada di tengah zona Sedang.
    public static float PenuhIsian(int jumlah, int porsiSedang) => porsiSedang <= 0 ? 0f : jumlah / (2f * porsiSedang);

    static string KeteranganTakaranManis(TakaranTopping t) => t switch
    {
        TakaranTopping.Banyak => Pilih(new[] { " yang banyak", " melimpah" }),
        TakaranTopping.Sedikit => Pilih(new[] { " sedikit aja", " tipis-tipis aja" }),
        _ => Pilih(new[] { "", " secukupnya" })
    };

    static string GabungDaftarKata(List<string> item)
    {
        if (item == null || item.Count == 0) return "";
        if (item.Count == 1) return item[0];
        if (item.Count == 2) return item[0] + " sama " + item[1];
        return string.Join(", ", item.Take(item.Count - 1)) + ", sama " + item[item.Count - 1];
    }

    string BuatKalimatTelur()
    {
        string martabak = jumlahTelur == 4 ? "martabak telur spesial satu ya, empat telur" : "martabak telur satu ya, dua telur";
        string jenisTelur = telur == JenisBahan.TelurBebek ? " bebek" : " ayam";
        var isi = isian.Select(kv => NamaBahan[(int)kv.Key].ToLower() + KeteranganTakaranManis(TakaranIsian(kv.Key))).ToList();
        string kalimatIsi = isi.Count == 0 ? "" : " Isinya " + string.Join(" sama ", isi) + ".";
        string s = $"{Pilih(Pembuka)}{martabak}{jenisTelur}.{kalimatIsi} Dipotong {Angka[potong]} ya. {Pilih(Penutup)}";
        return char.ToUpper(s[0]) + s.Substring(1);
    }

    string BuatKalimatManis()
    {
        var daftar = toppingManis
            .Select(kv => NamaToppingManis(kv.Key) + KeteranganTakaranManis(kv.Value))
            .ToList();
        string gabungTopping = GabungDaftarKata(daftar);
        string awalanTopping = Pilih(new[] { "Toppingnya pakai ", "Dikasih topping ", "Isinya pakai " });
        string lipat = harusDilipat ? "" : " " + Pilih(KalimatTidakDilipat);
        string s = $"{Pilih(Pembuka)}{Pilih(PesanManisAwal)}. {awalanTopping}{gabungTopping}.{lipat} {string.Format(Pilih(KalimatMatangDanPotong), Angka[potong])} {Pilih(Penutup)}";
        return char.ToUpper(s[0]) + s.Substring(1);
    }

    public static string Reaksi(Grade g) => g switch
    {
        Grade.Sempurna => Pilih(new[] { "Wah, pas banget! Makasih ya!", "Mantap, persis yang aku mau!", "Enak banget kelihatannya!" }),
        Grade.Bagus => Pilih(new[] { "Lumayan enak, makasih!", "Oke, sesuai pesananku. Makasih ya!" }),
        Grade.Cukup => Pilih(new[] { "Hmm, agak kurang pas sih, tapi ya sudahlah.", "Kok agak beda ya, tapi masih bisa dimakan." }),
        _ => Pilih(new[] { "Lho, ini bukan yang kupesan!", "Yah, kok hasilnya begini sih..." }),
    };

    public string Teks()
    {
        if (jenis == JenisMartabak.Manis)
        {
            var barisManis = new List<string> { "Martabak Manis (Matang)" };
            foreach (var kv in toppingManis)
            {
                string ket = NamaTakaran(kv.Value);
                string nama = NamaToppingManis(kv.Key);
                nama = char.ToUpper(nama[0]) + nama.Substring(1);
                barisManis.Add($"{nama} ({ket})");
            }
            barisManis.Add(harusDilipat ? "Dilipat" : "Tidak dilipat (terbuka)");
            if (harusDipotong) barisManis.Add($"Potong {potong}");
            return string.Join("\n", barisManis);
        }

        var baris = new List<string> { "Martabak Telur" + (jumlahTelur == 4 ? " Spesial" : ""), $"{jumlahTelur} {NamaBahan[(int)telur]}" };
        baris.AddRange(isian.Select(kv => $"{NamaBahan[(int)kv.Key]} ({NamaTakaran(TakaranIsian(kv.Key))})"));
        baris.Add($"Potong {potong}");
        return string.Join("\n", baris);
    }

    public float Nilai(KotakSiap.Martabak m, out string alasan)
    {
        if (m == null)
        {
            alasan = "Kotak kosong";
            return 0f;
        }

        if (m.jenis != jenis)
        {
            alasan = jenis == JenisMartabak.Manis
                ? "Salah jenis! Pelanggan pesan Martabak Manis"
                : "Salah jenis! Pelanggan pesan Martabak Telur";
            return 0f;
        }

        return jenis == JenisMartabak.Manis ? NilaiManis(m, out alasan) : NilaiTelur(m, out alasan);
    }

    // 0..1 Martabak Telur: telur 25%, isian 35%, kematangan 25%, potongan 15%.
    float NilaiTelur(KotakSiap.Martabak m, out string alasan)
    {
        float sTelur = m.telur.Any(t => t != telur) ? 0f : m.telur.Count == jumlahTelur ? 1f : 0.5f;

        var jumlah = m.isian.GroupBy(j => j).ToDictionary(g => g.Key, g => g.Count());
        float sIsian = isian.Count == 0 ? 1f : isian.Average(kv =>
        {
            jumlah.TryGetValue(kv.Key, out int ada);
            return SkorKepadatanTopping(PenuhIsian(ada, kv.Value), TakaranIsian(kv.Key), out _);
        });
        sIsian = Mathf.Clamp01(sIsian - 0.5f * jumlah.Keys.Count(j => !isian.ContainsKey(j)));

        float sMatang = m.kematangan == Kematangan.Matang ? 1f : m.kematangan == Kematangan.AgakGosong ? 0.6f
            : m.kematangan == Kematangan.KurangMatang ? 0.5f : 0f;
        int potongan = (m.potongVertikal + 1) * (m.potongHorizontal + 1);
        float sPotong = potongan == potong ? 1f : potongan > 1 ? 0.3f : 0f;

        var bagian = new[]
        {
            (sMatang, m.kematangan == Kematangan.Gosong ? "Gosong" : m.kematangan == Kematangan.AgakGosong ? "Agak gosong" : "Kurang matang"),
            (sTelur, "Telurnya tidak sesuai"),
            (sIsian, "Isiannya tidak sesuai"),
            (sPotong, "Potongannya salah"),
        };
        var terburuk = bagian.OrderBy(b => b.Item1).First();
        alasan = terburuk.Item1 >= 1f ? "" : terburuk.Item2;
        float total = 0.25f * sTelur + 0.35f * sIsian + 0.25f * sMatang + 0.15f * sPotong;
        return sMatang == 0f ? total * 0.5f : total;
    }

    // 0..1 Martabak Manis: kematangan 22%, topping 32%, adonan rata 12%, gula 12%, mentega 11%, dipotong 11%
    // (satu langkah terlupa = paling bagus Bagus);
    // salah lipat = nilai x0,65 (paling bagus Cukup).
    float NilaiManis(KotakSiap.Martabak m, out string alasan)
    {
        // sama dengan martabak telur: matang dengan 1 tanda merah = agak gosong (0,6)
        bool agakGosong = m.kematanganManis == TahapKematangan.Matang && m.tandaGosongManis > 0;
        float sMatang = m.kematanganManis == TahapKematangan.Matang ? (agakGosong ? 0.6f : 1f)
            : m.kematanganManis == TahapKematangan.SetengahMatang ? 0.4f : 0f;

        var petaTopping = new Dictionary<JenisTopping, float>();
        if (m.toppingManis != null)
        {
            for (int i = 0; i < m.toppingManis.Count; i++)
            {
                var item = m.toppingManis[i];
                if (item != null && item.jenis != JenisTopping.None && item.jumlah > 0)
                {
                    petaTopping[item.jenis] = item.Penuh;
                }
            }
        }

        string alasanTopping = "Topping tidak sesuai";
        float sTopping = 1f;
        if (toppingManis.Count > 0)
        {
            float jumlahSkor = 0f;
            foreach (var kv in toppingManis)
            {
                petaTopping.TryGetValue(kv.Key, out float ada);
                float skorItem = SkorKepadatanTopping(ada, kv.Value, out string ketItem);
                if (skorItem < 0.99f && alasanTopping == "Topping tidak sesuai" && ketItem != "")
                {
                    alasanTopping = ketItem;
                }
                jumlahSkor += skorItem;
            }
            sTopping = jumlahSkor / toppingManis.Count;
        }

        int salahJenis = petaTopping.Keys.Count(j => !toppingManis.ContainsKey(j));
        if (salahJenis > 0)
        {
            sTopping = Mathf.Clamp01(sTopping - 0.45f * salahJenis);
            alasanTopping = "Ada topping yang tidak dipesan";
        }

        // sama dengan martabak telur: jumlah pas = 1, salah jumlah = 0,3, belum dipotong = 0
        int potonganManis = m.sudahDipotongManis ? m.jumlahPotonganManis : 1;
        float sPotong = !harusDipotong || potonganManis == potong ? 1f : potonganManis > 1 ? 0.3f : 0f;
        float sMentega = Mathf.Clamp01(m.rataMenteganManis / 0.85f);   // 85% tertutup sudah dianggap rata

        string pesanMatang = m.kematanganManis == TahapKematangan.Gosong ? "Martabaknya gosong!"
            : agakGosong ? "Agak gosong"
            : "Martabak belum matang";

        var bagian = new[]
        {
            (sMatang, pesanMatang),
            (sTopping, alasanTopping),
            (sPotong, potonganManis > 1 ? "Potongannya salah" : "Martabak belum dipotong"),
            (sMentega, m.rataMenteganManis < 0.05f ? "Lupa oles mentega" : "Mentega kurang rata"),
            (m.rataAdonanManis, m.rataAdonanManis < 0.05f ? "Adonan tidak diratakan" : "Adonan kurang rata"),
            (m.nilaiGulaManis, m.nilaiGulaManis < 0.05f ? "Lupa tabur gula" : m.gulaTerlambatManis ? "Gula telat ditabur" : "Gula terlalu cepat"),
        };
        bool lipatCocok = m.dilipatManis == harusDilipat;
        var terburuk = bagian.OrderBy(b => b.Item1).First();
        alasan = !lipatCocok ? (harusDilipat ? "Harusnya dilipat" : "Harusnya tidak dilipat")
               : terburuk.Item1 >= 0.98f ? "" : terburuk.Item2;

        float total = 0.22f * sMatang + 0.32f * sTopping + 0.12f * m.rataAdonanManis + 0.12f * m.nilaiGulaManis
                    + 0.11f * sMentega + 0.11f * sPotong;
        if (!lipatCocok) total *= 0.65f;
        return sMatang == 0f ? total * 0.45f : total;   // martabak gosong/mentah tidak layak dapat nilai tinggi
    }

    // Takaran = seberapa penuh permukaan martabak tertutup topping itu (0..1, lihat MartabakSurface.KapasitasTopping).
    // Rentang tidak tumpang tindih: sedikit ±seperempat, sedang ±setengah, banyak hampir penuh.
    public const float BatasSedikit = 0.15f, BatasSedang = 0.35f, BatasBanyak = 0.65f;

    public static TakaranTopping TakaranDari(float penuh) =>
        penuh < BatasSedang ? TakaranTopping.Sedikit : penuh < BatasBanyak ? TakaranTopping.Sedang : TakaranTopping.Banyak;

    public static string NamaTakaran(TakaranTopping t) =>
        t == TakaranTopping.Banyak ? "Banyak" : t == TakaranTopping.Sedikit ? "Sedikit" : "Sedang";

    static float SkorKepadatanTopping(float penuh, TakaranTopping target, out string keterangan)
    {
        if (penuh <= 0f)
        {
            keterangan = "Topping pesanan belum lengkap";
            return 0f;
        }

        float bawah = target == TakaranTopping.Sedikit ? BatasSedikit : target == TakaranTopping.Sedang ? BatasSedang : BatasBanyak;
        float atas = target == TakaranTopping.Sedikit ? BatasSedang : target == TakaranTopping.Sedang ? BatasBanyak : float.MaxValue;
        keterangan = "";
        if (penuh >= bawah && penuh < atas) return 1f;
        // Di luar zona paling tinggi 0,6 (bobot topping 32% -> total maks ±0,87), jadi salah takaran tidak bisa Sempurna.
        if (penuh < bawah)
        {
            keterangan = target == TakaranTopping.Banyak ? "Topping kurang banyak" : "Topping terlalu sedikit";
            return Mathf.Lerp(0.2f, 0.6f, penuh / bawah);
        }
        keterangan = target == TakaranTopping.Sedikit ? "Topping terlalu banyak (diminta sedikit)" : "Topping kebanyakan";
        return Mathf.Clamp(0.6f - 0.4f * (penuh - atas) / atas, 0.2f, 0.6f);
    }

    public static Grade GradeDari(float nilai) =>
        nilai >= 0.9f ? Grade.Sempurna : nilai >= 0.7f ? Grade.Bagus : nilai >= 0.45f ? Grade.Cukup : Grade.Gagal;

    public static float FaktorBayar(Grade g) =>
        g == Grade.Sempurna ? 1f : g == Grade.Bagus ? 0.85f : g == Grade.Cukup ? 0.6f : 0f;
}
