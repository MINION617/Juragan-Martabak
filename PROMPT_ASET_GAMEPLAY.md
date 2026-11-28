# Prompt Aset Scene GamePlay (meja depan)

Tujuan: layar meja depan terasa **lega seperti Good Pizza Great Pizza**: kamera di dalam toko di belakang meja, dinding belakang jauh dengan jendela besar + pintu kaca, lantai kotak-kotak yang terlihat dalam (tempat pelanggan masuk & berdiri), meja rendah di bawah. Sekarang jalanan mengisi seluruh layar tepat di belakang meja, jadi tidak ada ruang.

Lapisan dipisah, urutan dari belakang: **latar luar** (siang/sore/malam) -> **latar dalam** (kaca jendela & pintu = magenta #FF00FF, aku yang membuatnya transparan) -> pelanggan (nanti) -> **meja depan** -> **dekorasi** & kotak martabak.

Cara pakai: satu chat GPT baru. Tempel `00` + unggah gambarnya, lalu 01-05 berurutan (unggah gambar di tiap foldernya). `03` dikirim setelah `02` di chat yang sama. Hasil simpan di `Assets/temp/gameplay/` dengan nama di bawah; aku yang memotong, membuang magenta, dan menyusunnya di scene.

Hasil GPT 1536x1024 (3:2), layar game 16:9, jadi bagian atas & bawah bisa terpotong sedikit; prompt sudah meminta isi penting di tengah.

Jangan unggah screenshot game lain ke GPT; cukup gambar di folder `PromptGPT/Gameplay/`.

## 00 Gaya (tempel sekali di awal)

Unggah: `Interior toko Indonesia terbuka tanpa kaca.png`, `meja_depan_kosong.png`, `kasir_default.png`, `Maskot koki Pak Kumis yang galak.png`

```
I'm making 2D assets for a cozy cooking game about a small Indonesian martabak shop.
The main screen is the shop's front counter seen by the shop owner from behind the counter, looking toward the street.
Match the attached references exactly: soft hand-painted cartoon style, warm muted colors, gentle shading,
subtle grainy texture, clean dark-brown outlines, light from the top-left. Straight-on, eye-level view (front view, not top-down).
No text, no logos, no signs with letters, no people, no characters.
Reply "OK" and wait; each next message describes one layer. The layers are stacked in the game, so every layer must
use the same camera, the same horizon height and the same proportions.
```

## 01_latar_dalam

- Ukuran: landscape (1536x1024)
- Unggah: `Interior toko Indonesia terbuka tanpa kaca.png`
- Simpan sebagai: `Assets/temp/gameplay/latar_dalam_t1.png`

```
Draw the INSIDE of the small martabak shop (the room the customers walk into), as ONE full-screen landscape image.
The camera is behind the counter, so the room feels spacious and deep:
- the BACK WALL is far away and takes the middle of the image: a wide shop window (about half of the image width)
  and a glass entrance door to the right of it, both with wooden frames; the wall is warm cream plaster with a wooden skirting,
- the window glass and the door glass areas are filled with ONE flat solid color #FF00FF (pure magenta), no reflections,
  no gradient, so I can cut them out and show the street behind,
- left and right SIDE WALLS in warm red brick, seen in perspective, going toward the camera,
- a wooden ceiling with 2-3 simple hanging lamps and a string of small triangle bunting flags in red, orange and cream,
- a pink-and-cream checkered tile FLOOR that fills the lower part, clearly visible between the back wall and the bottom
  of the image (this is where customers walk in and stand), at least one fifth of the image height,
- the bottom 22% of the image is covered later by the counter, so keep it plain floor, nothing important there.
Keep everything important inside the middle horizontal band (the top and bottom 80 px may be cropped to 16:9).
No counter, no furniture in the middle of the floor, no people.
```

## 02_latar_luar_siang

- Ukuran: landscape (1536x1024)
- Unggah: `Maskot koki Pak Kumis yang galak.png`
- Simpan sebagai: `Assets/temp/gameplay/latar_luar_t1_siang.png`

```
Draw the STREET OUTSIDE the shop, seen straight on through the shop window, as ONE full-screen landscape image
(it will be shown behind the window and door of the previous layer, so it must fill the whole image).
Keep the same place as the attached picture: across a quiet street there is the rival martabak shop with its striped awning
and the neighboring buildings, plants and a sidewalk. Draw it a little farther away and wider, so the whole shop front
fits in the middle of the image with neighbors on both sides; the sidewalk in front of our shop is at the bottom.
Daytime: bright soft sunlight, light blue sky.
Remove all text from the signs (keep blank sign boards), no people, no cars.
```

## 03_latar_luar_sore_malam

- Ukuran: landscape (1536x1024)
- Unggah: `Golden hour at Martabak Pak Kumis-1.png`, `Martabak Pak Kumis under night lights-2.png`
- Simpan sebagai: `Assets/temp/gameplay/latar_luar_t1_sore.png` + `Assets/temp/gameplay/latar_luar_t1_malam.png`

```
Make two versions of the street image you just made, EXACTLY the same drawing and composition, only the lighting changes:
1) evening / golden hour: warm orange sunlight, long soft shadows, peach sky (like the first attached picture),
2) night: dark blue sky, warm glowing shop windows and street lamps (like the second attached picture).
Send them as two separate images, one after the other.
```

## 04_meja_depan

- Ukuran: landscape (1536x1024)
- Unggah: `meja_depan_kosong.png`, `kotak_tutup_08.png`
- Simpan sebagai: `Assets/temp/gameplay/meja_depan_t1.png`

```
Draw ONLY the shop's front COUNTER, seen from behind by the shop owner, as ONE landscape image with a transparent background
(everything above the counter is transparent).
- The counter spans the full width of the image and covers only the bottom 22% of the image height.
- Its top surface is a wooden countertop seen slightly from above, deep enough to place items on it (a closed martabak box
  like the attached one must fit on it), with a light rim on the front edge.
- Below the top is the counter's back side (the side facing the owner) in warm wood planks, simple and calm.
- Keep the middle third of the countertop completely empty: the martabak box will be placed there.
No objects on the counter, no people.
```

## 05_dekorasi_meja

- Ukuran: landscape (1536x1024)
- Unggah: `kasir_default.png`, `garam_merica.png`, `toples_kosong.png`, `toples_kopi.png`
- Simpan sebagai: `Assets/temp/gameplay/dekorasi_meja_t1_sheet.png`

```
Create ONE image with 8 separate counter decorations in a 4 columns x 2 rows grid of equal cells,
transparent background, no grid lines, no text, each item centered in its cell, all at the same scale
(as they would stand next to each other on the counter, seen straight on from the front at eye level).
Match the attached items exactly in style; items 1-3 are redrawn versions of them.
1) a small old cash register (like the first attached item),
2) a salt and pepper shaker pair (like the second attached item),
3) an empty glass tip jar (like the third attached item),
4) a bottle of red chili sauce and a bottle of dark sweet soy sauce side by side,
5) a tall glass jar of crispy crackers (kerupuk),
6) a small tissue box,
7) a small potted green plant,
8) a small stand-up order board with a blank paper sheet (no writing).
Every item stands on its own bottom edge, with no shadow under it.
```
