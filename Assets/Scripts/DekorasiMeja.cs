using System.Collections.Generic;
using UnityEngine;

// Dekorasi & skin di meja depan maupun kedua dapur: tiap objek tampil hanya bila barang Toko-nya sedang dipakai,
// di posisi yang diatur pemain lewat Main Menu > Dekorasi (AturDekorasiUI), atau posisi bawaan scene.
// Juga otomatis memasang dekorasi baru & skin permukaan/alat (dinding, lantai, meja depan, kompor, tong sampah).
public class DekorasiMeja : MonoBehaviour
{
    [SerializeField] DataItemToko[] item;
    [SerializeField] GameObject[] objek;   // urutan sama dengan item
    [Tooltip("Ruang koordinat posisi tersimpan (= Background, kanvas 1920x1080). Kosong = induk objek ini.")]
    [SerializeField] RectTransform acuan;
    [Tooltip("Abaikan posisi yang diatur pemain (mis. depan kios di Main Menu memakai posisi sendiri).")]
    [SerializeField] bool posisiTetap;

    Vector2[] posisiAwal;
    Vector3[] skalaAwal;
    List<PengelolaDekorasiBaru.PengikatSkinTarget> targetSkin;

    void Awake()
    {
        if (acuan == null) acuan = transform.parent as RectTransform;

        LokasiStasiun lokasi = TentukanLokasiScene();
        if (!posisiTetap)   // depan kios di Main Menu bukan stasiun: tanpa prop & skin tambahan
        {
            PengelolaDekorasiBaru.BangunPropUntukStasiun(lokasi, acuan, out var itemBaru, out var objekBaru);
            var gabunganItem = new List<DataItemToko>(item ?? new DataItemToko[0]);
            var gabunganObjek = new List<GameObject>(objek ?? new GameObject[0]);
            gabunganItem.AddRange(itemBaru);
            gabunganObjek.AddRange(objekBaru);
            item = gabunganItem.ToArray();
            objek = gabunganObjek.ToArray();
        }

        posisiAwal = new Vector2[objek.Length];
        skalaAwal = new Vector3[objek.Length];
        for (int i = 0; i < objek.Length; i++)
        {
            posisiAwal[i] = ((RectTransform)objek[i].transform).anchoredPosition;
            skalaAwal[i] = objek[i].transform.localScale;
        }

        if (lokasi != LokasiStasiun.MejaDepan) gameObject.AddComponent<TemaAlat>();   // wajan & wadah ikut tema
        if (!posisiTetap) targetSkin = PengelolaDekorasiBaru.KumpulkanTargetSkinGameplay(lokasi, acuan);
    }

    LokasiStasiun TentukanLokasiScene()
    {
        string namaScene = gameObject.scene.name;
        if (namaScene == "DapurTelur") return LokasiStasiun.DapurTelur;
        if (namaScene == "DapurManis") return LokasiStasiun.DapurManis;
        return LokasiStasiun.MejaDepan;
    }

    void OnEnable() { DataPemain.DipakaiBerubah += Perbarui; Perbarui(); }
    void OnDisable() { DataPemain.DipakaiBerubah -= Perbarui; }

    void Perbarui()
    {
        int n = Mathf.Min(item != null ? item.Length : 0, objek != null ? objek.Length : 0);
        for (int i = 0; i < n; i++)
        {
            if (item[i] == null || objek[i] == null) continue;
            objek[i].SetActive(item[i].Dipakai);
            var rt = (RectTransform)objek[i].transform;
            if (!posisiTetap && acuan != null && DataPemain.AmbilPosisiDekor(item[i].id, out var p))
            {
                rt.position = acuan.TransformPoint(p);   // titik tengah (pivot) dekorasi di koordinat Background
                rt.localScale = skalaAwal[i] * DataPemain.AmbilSkalaDekor(item[i].id);
            }
            else
            {
                rt.anchoredPosition = posisiAwal[i];
                rt.localScale = skalaAwal[i];
            }
        }

        PengelolaDekorasiBaru.TerapkanSkin(targetSkin);
    }
}
