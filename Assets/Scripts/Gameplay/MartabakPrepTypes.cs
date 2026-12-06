using System;
using System.Collections.Generic;
using UnityEngine;

public enum JenisTopping
{
    None = 0,
    Keju = 1,
    Meses = 2,
    SelaiMerah = 3,
    Kacang = 4,
    SelaiBlueberry = 5,
    SelaiHijau = 6,
    Pisang = 7,
    Mentega = 8   // dioles sebelum topping; dinilai kerataannya, tidak dihitung sebagai topping
}

public enum TipeAdonan
{
    KulitPipih = 0,
    AdonanCairManis = 1
}

public enum TahapKematangan
{
    Mentah = 0,
    SetengahMatang = 1,
    Matang = 2,
    Gosong = 3
}

public enum LokasiMartabak
{
    MejaKerja = 0,
    Wajan = 1,
    DalamKotak = 2,
    SedangDibuang = 3
}

[Serializable]
public class DataToppingMartabak
{
    public JenisTopping jenis;
    public int jumlah;

    public DataToppingMartabak(JenisTopping jenis, int jumlah)
    {
        this.jenis = jenis;
        this.jumlah = jumlah;
    }
}

[Serializable]
public class KonfigurasiTopping
{
    public JenisTopping jenis;
    public Sprite spriteIkonKursor;
    public Sprite spriteTaburan;
    [Min(8f)] public float ukuranTaburan = 64f;
    [Min(2f)] public float jarakMinimalTabur = 10f;
    public bool acakRotasi = true;
    [Tooltip("Selai: dioles jadi lapisan halus berwarna warnaOles (spriteTaburan hanya untuk ikon). Selain itu ditabur.")]
    public bool dioles;
    public Color warnaOles = Color.white;
    [Tooltip("Bayangan tipis di bawah taburan. Cocok untuk potongan besar (irisan pisang); butiran halus jadi kotor.")]
    public bool bayangan;
    [Tooltip("Harga per taburan/titik olesan yang dihitung (uang dipotong saat menabur, seperti bahan dapur telur). Mentega: per martabak, dibayar sekali saat mulai dioles.")]
    [Min(0)] public int harga = 100;
}

[Serializable]
public class RingkasanMartabakDikemas
{
    public TahapKematangan tahapKematangan;
    public int jumlahPotongan;
    public bool sudahDipotong;
    public float rataMentega;
    public bool sudahDilipat;
    public float rataAdonan;
    public float nilaiGula;
    public bool gulaTerlambat;
    public int tandaGosong;
    public List<DataToppingMartabak> daftarTopping = new List<DataToppingMartabak>();
}
