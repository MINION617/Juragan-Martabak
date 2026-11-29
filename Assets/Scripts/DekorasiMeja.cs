using UnityEngine;

// Dekorasi di meja depan: tiap objek tampil hanya bila barang Toko-nya sedang dipakai.
public class DekorasiMeja : MonoBehaviour
{
    [SerializeField] DataItemToko[] item;
    [SerializeField] GameObject[] objek;   // urutan sama dengan item

    void OnEnable() { DataPemain.DipakaiBerubah += Perbarui; Perbarui(); }
    void OnDisable() { DataPemain.DipakaiBerubah -= Perbarui; }

    void Perbarui()
    {
        for (int i = 0; i < item.Length; i++) objek[i].SetActive(item[i].Dipakai);
    }
}
