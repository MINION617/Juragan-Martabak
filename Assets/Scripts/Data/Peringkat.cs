using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Leaderboard Mode Bebas: 10 pendapatan harian terbanyak di komputer ini. Simpanannya terpisah dari DataPemain,
// jadi peringkat tetap ada walau permainan diulang dari awal oleh pemain lain.
public static class Peringkat
{
    [Serializable] public class Baris { public string nama; public int pendapatan; }
    [Serializable] class Isi { public string namaTerakhir = NamaBawaan; public List<Baris> baris = new List<Baris>(); }

    public const int Maks = 10, PanjangNama = 12;
    const string Kunci = "JuraganMartabak_Peringkat", NamaBawaan = "Juragan";

    // Baris hasil hari yang baru selesai (menunggu diberi nama), -1 = tidak ada.
    public static int Baru { get; private set; } = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => Baru = -1;   // domain reload dimatikan

    public static IReadOnlyList<Baris> Semua => Muat().baris;

    static Isi Muat()
    {
        var isi = new Isi();
        try { JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString(Kunci, "{}"), isi); }
        catch (ArgumentException e) { Debug.LogWarning($"[Peringkat] Data rusak, mulai dari kosong: {e.Message}"); isi = new Isi(); }
        // rekor dari simpanan sebelum ada leaderboard ikut tampil
        if (!PlayerPrefs.HasKey(Kunci) && DataPemain.RekorBebas > 0)
            isi.baris.Add(new Baris { nama = NamaBawaan, pendapatan = DataPemain.RekorBebas });
        return isi;
    }

    static void Simpan(Isi isi)
    {
        PlayerPrefs.SetString(Kunci, JsonUtility.ToJson(isi));
        PlayerPrefs.Save();
    }

    // Nilai sama = yang lebih dulu tetap di atas.
    public static void Catat(int pendapatan)
    {
        Baru = -1;
        if (pendapatan <= 0) return;
        var isi = Muat();
        int i = isi.baris.Count(b => b.pendapatan >= pendapatan);
        if (i >= Maks) return;
        isi.baris.Insert(i, new Baris { nama = isi.namaTerakhir, pendapatan = pendapatan });
        if (isi.baris.Count > Maks) isi.baris.RemoveRange(Maks, isi.baris.Count - Maks);
        Baru = i;
        Simpan(isi);
    }

    public static void NamaiBaru(string nama)
    {
        var isi = Muat();
        if (Baru < 0 || Baru >= isi.baris.Count) return;
        nama = nama.Trim();
        isi.baris[Baru].nama = isi.namaTerakhir = nama == "" ? NamaBawaan : nama;
        Simpan(isi);
    }

    public static void SelesaiNamai() => Baru = -1;
}
