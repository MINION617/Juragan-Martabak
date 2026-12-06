using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Martabak (Telur maupun Manis) yang sudah dikemas di dapur dan menunggu diserahkan di meja depan.
// Disimpan statis karena dapur & meja depan beda scene.
public static class KotakSiap
{
    public class Martabak
    {
        public JenisMartabak jenis;

        // Data Martabak Telur
        public Kematangan kematangan;
        public List<JenisBahan> telur, isian;
        public int potongVertikal, potongHorizontal;

        // Data Martabak Manis
        public TahapKematangan kematanganManis;
        public bool sudahDipotongManis;
        public int jumlahPotonganManis;
        public float rataMenteganManis;
        public bool dilipatManis;
        public float rataAdonanManis = 1f;
        public float nilaiGulaManis = 1f;
        public bool gulaTerlambatManis;
        public int tandaGosongManis;
        public List<DataToppingMartabak> toppingManis;
    }

    public static readonly List<Martabak> Daftar = new List<Martabak>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => Daftar.Clear();   // domain reload dimatikan

    // Kotak baru menjadi milik pelanggan yang sedang dibuatkan (lihat AntreanPelanggan.CatatKotakDibuat).
    static void CatatPemilik(JenisMartabak jenis)
    {
        if (AntreanPelanggan.I != null) AntreanPelanggan.I.CatatKotakDibuat(jenis);
    }

    public static void Tambah(MartabakTelur m)
    {
        CatatPemilik(JenisMartabak.Telur);
        TambahTelur(m);
    }

    static void TambahTelur(MartabakTelur m) => Daftar.Add(new Martabak
    {
        jenis = JenisMartabak.Telur,
        kematangan = m.Kematangan,
        telur = m.Telur.ToList(),
        isian = m.Isian.ToList(),
        potongVertikal = m.PotongVertikal.Count,
        potongHorizontal = m.PotongHorizontal.Count,
    });

    public static void TambahManis(RingkasanMartabakDikemas r)
    {
        if (r == null) return;
        CatatPemilik(JenisMartabak.Manis);
        var salinanTopping = new List<DataToppingMartabak>();
        if (r.daftarTopping != null)
        {
            for (int i = 0; i < r.daftarTopping.Count; i++)
            {
                var t = r.daftarTopping[i];
                if (t != null) salinanTopping.Add(new DataToppingMartabak(t.jenis, t.jumlah));
            }
        }

        Daftar.Add(new Martabak
        {
            jenis = JenisMartabak.Manis,
            kematanganManis = r.tahapKematangan,
            sudahDipotongManis = r.sudahDipotong,
            jumlahPotonganManis = r.jumlahPotongan,
            rataMenteganManis = r.rataMentega,
            dilipatManis = r.sudahDilipat,
            rataAdonanManis = r.rataAdonan,
            nilaiGulaManis = r.nilaiGula,
            gulaTerlambatManis = r.gulaTerlambat,
            tandaGosongManis = r.tandaGosong,
            toppingManis = salinanTopping,
        });
    }
}
