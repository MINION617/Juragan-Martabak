using UnityEngine;

// Dekorasi di meja depan: tiap objek tampil hanya bila barang Toko-nya sedang dipakai,
// di posisi yang diatur pemain lewat Main Menu > Dekorasi (AturDekorasiUI), atau posisi bawaan scene.
public class DekorasiMeja : MonoBehaviour
{
    [SerializeField] DataItemToko[] item;
    [SerializeField] GameObject[] objek;   // urutan sama dengan item
    [Tooltip("Ruang koordinat posisi tersimpan (= Background, kanvas 1920x1080). Kosong = induk objek ini.")]
    [SerializeField] RectTransform acuan;
    [Tooltip("Abaikan posisi yang diatur pemain (mis. depan kios di Main Menu memakai posisi sendiri).")]
    [SerializeField] bool posisiTetap;

    Vector2[] posisiAwal;

    void Awake()
    {
        if (acuan == null) acuan = transform.parent as RectTransform;
        posisiAwal = new Vector2[objek.Length];
        for (int i = 0; i < objek.Length; i++) posisiAwal[i] = ((RectTransform)objek[i].transform).anchoredPosition;
    }

    void OnEnable() { DataPemain.DipakaiBerubah += Perbarui; Perbarui(); }
    void OnDisable() { DataPemain.DipakaiBerubah -= Perbarui; }

    void Perbarui()
    {
        for (int i = 0; i < item.Length; i++)
        {
            objek[i].SetActive(item[i].Dipakai);
            var rt = (RectTransform)objek[i].transform;
            if (!posisiTetap && acuan != null && DataPemain.AmbilPosisiDekor(item[i].id, out var p))
                rt.position = acuan.TransformPoint(p);   // titik tengah (pivot) dekorasi di koordinat Background
            else
                rt.anchoredPosition = posisiAwal[i];
        }
    }
}
