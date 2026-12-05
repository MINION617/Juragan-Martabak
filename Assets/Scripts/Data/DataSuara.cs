using System;
using UnityEngine;

// Daftar SFX per kejadian. Urutan JANGAN diubah (dipakai sebagai indeks di aset); tambah di akhir saja.
public enum Suara
{
    PelangganDatang, PelangganKabur, Bayar, PelangganKecewa, UangKurang,
    AmbilBahan, AmbilKulit, BahanMasukMangkuk, TelurPecah, GumpalanPecah, AdonanRata, Tuang, Minyak,
    GorengPas, GorengBalik, GorengGosong, Matang, Potong, KotakTutup, Buang,
    TaburGula, OlesMentega, Lipat, BeliToko, DialogBaris, TutupHari
}

// Klip per Suara. Aset: Assets/Resources/DataSuara.asset; slot kosong = diam. Beberapa klip = dipilih acak (variasi).
[CreateAssetMenu(menuName = "Juragan Martabak/Data Suara")]
public class DataSuara : ScriptableObject
{
    [Serializable]
    public class Slot
    {
        [HideInInspector] public string nama;   // label di Inspector
        public string fileDisarankan;
        public AudioClip[] klip = new AudioClip[0];
        [Range(0f, 1f)] public float volume = 0.8f;
    }

    public Slot[] slot = new Slot[0];

    static DataSuara muat;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => muat = null;

    public static void Putar(Suara s)
    {
        if (muat == null) muat = Resources.Load<DataSuara>("DataSuara");
        if (muat == null || AudioManager.Instance == null || (int)s >= muat.slot.Length) return;
        var x = muat.slot[(int)s];
        if (x.klip.Length == 0) return;
        AudioManager.Instance.PlaySfx(x.klip[UnityEngine.Random.Range(0, x.klip.Length)], x.volume);
    }

    void OnValidate()
    {
        var nama = Enum.GetNames(typeof(Suara));
        if (slot.Length != nama.Length) Array.Resize(ref slot, nama.Length);
        for (int i = 0; i < slot.Length; i++) { if (slot[i] == null) slot[i] = new Slot(); slot[i].nama = nama[i]; }
    }
}
