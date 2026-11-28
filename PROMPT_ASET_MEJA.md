# Prompt Aset Meja Depan (GamePlay) untuk GPT

Meja depan di GamePlay sekarang terpisah-pisah: `MejaDepan` (meja kosong) dengan anak `Kasir`, `ToplesKosong`, `GaramMerica`, `ToplesKopi`.
Tablet sudah dibuang dan akan diganti HP. Semua file di `Assets/Art/Gameplay/MejaDepan/`.

## Cara pakai

1. Chat baru di ChatGPT, unggah referensi yang disebut di tiap bagian.
2. Kirim satu prompt per gambar. Hasil: PNG transparan **1024×1024**.
3. Simpan dengan nama file di tabel, taruh di `Assets/temp`. Nanti dipindah, diperkecil, dan dipasang di posisi yang pas.

---

## 1. HP di meja (pengganti tablet) — wajib

| Nama file | Posisi di meja |
|---|---|
| `hp_meja.png` | tempat tablet lama (ujung kanan meja) |

**Unggah referensi:**
- `Assets/Art/Gameplay/MejaDepan/kasir_default.png` (gaya gambar & sudut pandang barang di meja)
- `Assets/Art/Gameplay/MejaDepan/toples_kopi.png` (gaya gambar)
- `Assets/Art/MainMenu/ui_ikon_hpku.png` (desain HP-ku yang harus diikuti)

```
Cute cartoon game prop, same style, outline and lighting as the attached cash register and coffee jar:
a smartphone standing upright on a small foldable stand, seen from the front with a very slight top-down angle,
like it is placed on a shop counter. Design the phone like the attached "HP-ku" icon:
cream body, soft pink inner rim, thick dark maroon outline, rounded corners, a round pink home button on the side,
the screen shows a light mint background with three rounded app squares (purple, blue, orange).
Small soft shadow under the stand only. Transparent background, no text.
```

---

## 2. Skin kasir — opsional (untuk diganti-ganti)

Bentuk, ukuran, dan sudut pandangnya harus **sama persis** dengan kasir yang sekarang, supaya bisa ditukar tanpa geser posisi. Yang berubah hanya warna/motif.

**Unggah referensi:** `Assets/Art/Gameplay/MejaDepan/kasir_default.png`

**Prompt dasar** (ganti bagian `<TEMA>`):
```
Redraw the attached cartoon cash register with exactly the same shape, size, proportions, camera angle and outline thickness,
only change its colors and surface details to: <TEMA>.
Keep the small display on top, the key pad and the drawer. Transparent background, no text.
```

| Nama file | `<TEMA>` |
|---|---|
| `kasir_pink.png` | pastel pink body with cream keys and a mint display |
| `kasir_kayu.png` | retro wooden cash register, warm brown wood grain with brass keys |
| `kasir_hijau.png` | soft sage green body with cream keys, small leaf sticker on the drawer |
| `kasir_emas.png` | shiny gold and cream deluxe register with a little star on the drawer |

---

## 3. Meja depan (skin meja) — opsional

Meja yang sekarang (`meja_depan_kosong.png`) sudah bisa dipakai. Bagian ini untuk variasi meja yang bisa diganti-ganti.
Ukuran GPT: pilih **landscape 1536×1024**. Mejanya cukup berupa **potongan memanjang** (permukaan atas + muka depan);
nanti aku potong, lebarkan ke 1920, dan sejajarkan permukaannya dengan meja sekarang supaya kasir & toples tetap pas di atasnya.

**Unggah referensi:**
- `Assets/Art/Gameplay/MejaDepan/meja_depan_kosong.png` (bentuk, sudut pandang & proporsi meja)
- `Assets/Art/Gameplay/MejaDepan/kasir_default.png` (gaya gambar)

**Prompt dasar** (ganti bagian `<TEMA>`):
```
Cute cartoon game background prop, same style, outline and lighting as the attached references:
a long empty shop counter seen straight from the front, filling the full width of the image edge to edge,
placed in the lower third of the image. It has a flat top surface (a thin band seen slightly from above)
and a tall front panel below it, exactly like the attached counter. Nothing on top of the counter.
Style of the counter: <TEMA>.
Everything above the counter is fully transparent. Transparent background, no text, no people.
```

| Nama file | `<TEMA>` |
|---|---|
| `meja_kayu_gelap.png` | `dark walnut wood with vertical planks and a lighter wooden top` |
| `meja_ubin.png` | `white and teal ceramic tile front panel with a cream wooden top, classic Indonesian warung look` |
| `meja_pastel.png` | `pastel mint painted wood front panel with a cream top and a thin pink trim line` |
| `meja_marmer.png` | `white marble top with a warm brown wooden front panel with vertical planks` |

---

## 4. Dekorasi meja — belum perlu aset baru

Ikon dekorasi Toko (`Assets/Art/UI/Toko/Barang/ikon_dekorasi_*.png`) sudah bergaya sama dan bisa langsung dipakai sebagai dekorasi yang muncul di meja/warung setelah dibeli.
Yang perlu diputuskan dulu: di mana tiap dekorasi tampil di GamePlay.
