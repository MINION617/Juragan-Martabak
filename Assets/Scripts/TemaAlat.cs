using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Tema dapur (Latar Dapur Merah Putih / Puasa terpasang) ikut mewarnai wajan, loyang, mangkuk, baki & wadah bahan.
// Gambar tema di Resources/TemaAlat/<tema tanpa spasi>/, namanya = nama sprite asli yang digantikan.
// Memakai overrideSprite: kode dapur tetap bebas mengganti sprite aslinya (animasi wadah, tingkat wajan).
[DefaultExecutionOrder(100)]
public class TemaAlat : MonoBehaviour
{
    Dictionary<string, Sprite> peta;
    readonly List<Image> target = new List<Image>();
    readonly Dictionary<Sprite, Sprite> pasangan = new Dictionary<Sprite, Sprite>();   // sprite asli -> sprite tema (null = tidak ada)

    void Start()
    {
        string tema = DataItemToko.TemaDapur;
        if (!string.IsNullOrEmpty(tema))
        {
            peta = new Dictionary<string, Sprite>();
            foreach (var s in Resources.LoadAll<Sprite>("TemaAlat/" + tema.Replace(" ", ""))) peta[s.name] = s;
            foreach (var akar in gameObject.scene.GetRootGameObjects())
                foreach (var img in akar.GetComponentsInChildren<Image>(true))
                    if (Cari(img.sprite) != null) target.Add(img);
        }
        enabled = target.Count > 0;
    }

    void LateUpdate()
    {
        foreach (var img in target)
            if (img != null) img.overrideSprite = Cari(img.sprite);   // sama = tidak menggambar ulang
    }

    Sprite Cari(Sprite asli)
    {
        if (asli == null) return null;
        if (!pasangan.TryGetValue(asli, out var s))
        {
            peta.TryGetValue(asli.name, out s);
            pasangan[asli] = s;
        }
        return s;
    }
}
