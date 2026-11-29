using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Martabak yang sudah dikemas di dapur dan menunggu diserahkan di meja depan. Disimpan statis karena dapur & meja depan beda scene.
public static class KotakSiap
{
    public class Martabak
    {
        public Kematangan kematangan;
        public List<JenisBahan> telur, isian;
        public int potongVertikal, potongHorizontal;
    }

    public static readonly List<Martabak> Daftar = new List<Martabak>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => Daftar.Clear();   // domain reload dimatikan

    public static void Tambah(MartabakTelur m) => Daftar.Add(new Martabak
    {
        kematangan = m.Kematangan,
        telur = m.Telur.ToList(),
        isian = m.Isian.ToList(),
        potongVertikal = m.PotongVertikal.Count,
        potongHorizontal = m.PotongHorizontal.Count,
    });
}
