# Prompt Aset Martabak Telur 2,5D

Tujuan: martabak di wajan dan saat dipotong tampil **2,5D** (permukaan atas + sisi depan yang terlihat tebal), bukan kotak datar. Satu sheet berisi 4 kematangan dengan bentuk & posisi yang persis sama: **mentah, setengah matang, matang, gosong**. Sudut pandang mengikuti wadah bahan (dilihat dari atas, sedikit miring).

Cara pakai: satu chat GPT baru. Tempel prompt `00` + unggah gambarnya, lalu `01` + unggah 5 gambar di foldernya (4 martabak datar lama untuk warna, 1 wadah untuk sudut). Hasil simpan di `Assets/temp/martabak25d/` dengan nama di bawah; aku yang memotong sheet-nya.

Kalau keempatnya tidak sama bentuk/posisinya, minta ulang: "Keep all 4 exactly the same shape, size and position; only change the color."

`02` (garis potong & garis bantu) dikirim **setelah 01 jadi, di chat yang sama**. Mekaniknya seperti Good Pizza Great Pizza: martabak tidak terpotong otomatis; pemain menyeret pisau — dari atas ke bawah = potong **vertikal**, dari samping = potong **horizontal**. Garis putus-putus (garis bantu) menunjukkan letak potongan sesuai pesanan (4 = 1 vertikal + 1 horizontal, 6 = 2 + 1, 8 = 3 + 1); posisinya diatur kode, jadi cukup satu gambar garis per arah.

## 00 Gaya (tempel sekali di awal)

Unggah: `kulit_08.png`, `wadah_telur_ayam.png`, `wajan.png`

```
I'm making 2D assets for a cozy cooking game about Indonesian martabak telur (a thick square savory pancake:
thin dough folded like an envelope around an egg and meat filling, then pan-fried until crispy).
Match the attached references exactly: soft semi-realistic cartoon food painting, gentle shading, subtle grainy texture,
dark plum outlines, viewed from top-down at a slight angle (like the attached metal bin: you see the whole top face
and a thin strip of the front side), light from the top-left. Transparent background (PNG with alpha),
no text, no labels, no grid lines, no hands, no utensils, no plate, no table, no cast shadow.
Reply "OK" and wait; the next message describes the asset sheet.
```

## 01_martabak_25d_4_kematangan

- Ukuran: square (1024x1024)
- Unggah (urut): `1_martabak_telur_lipat_mentah_balik.png`, `2_martabak_telur_kurang_matang_balik.png`, `3_martabak_telur_matang_balik.png`, `4_martabak_telur_gosong_balik.png`, `5_wadah_telur_ayam.png`
- Simpan sebagai: `Assets/temp/martabak25d/martabak_25d_sheet.png`

```
Create ONE square image with 4 versions of the SAME martabak telur in a 2 columns x 2 rows grid of equal cells.
The first 4 attached images are the current flat versions (raw, half-cooked, cooked, burnt): keep their colors and surface details,
but draw each one as a thick 2.5D block, seen from the same slight top-down angle as the attached metal bin (last image):
- the top face is a rounded square, a little wider than tall because of the angle,
- below it the front side of the block is visible as a band about one sixth of the block's width,
  showing the folded dough skin wrapped around the edge, slightly puffy, with rounded corners,
- the top face bulges very slightly in the middle from the filling inside.
All 4 versions have EXACTLY the same shape, size, angle and position in their cells (only the color/surface changes),
centered, filling about 80% of the cell width.
Order left-to-right, top-to-bottom:
1) raw: pale creamy-white dough, soft and slightly glossy-wet, no browning, the side band equally pale,
2) half-cooked: pale yellow with a few light golden patches, edges just starting to turn golden,
3) cooked: evenly golden-brown and crispy with small blisters and darker golden spots, crisp golden edges,
4) burnt: dark brown with black charred patches and dry cracked spots, blackened edges.
No smoke, no oil, no pan, no knife, no cut lines.
```

## 02_garis_potong_dan_garis_bantu

- Ukuran: square (1024x1024)
- Unggah (urut): tidak ada; kirim di chat yang sama setelah hasil 01 jadi (GPT memakai martabak itu sebagai ukuran)
- Simpan sebagai: `Assets/temp/martabak25d/garis_potong_sheet.png`

```
Create ONE square image with 4 separate pieces in a 2 columns x 2 rows grid of equal cells,
transparent background, no grid lines, no numbers, no text.
They are overlays for the 2.5D martabak in the sheet you just made (same scale: the martabak there fills about 80% of a cell).
Do NOT draw the martabak itself, only these marks, each centered in its cell:
1) VERTICAL CUT: the mark a knife leaves after slicing the cooked martabak straight from back to front.
   A thin dark groove running straight down across the whole top face, slightly wider in the middle, with the filling
   just visible inside it (yellow cooked egg, bits of meat and green onion). At its bottom end a small V-shaped notch
   cuts through the front side band, showing the same filling layers. Length = the martabak's full height in that sheet
   (top face plus front band).
2) HORIZONTAL CUT: the same kind of thin groove with filling inside, running straight left to right across the whole
   top face (no notch, the front band is not touched). Length = the width of the top face.
3) VERTICAL GUIDE LINE: a straight row of short rounded white dashes with a thin dark plum outline,
   the same length as the vertical cut.
4) HORIZONTAL GUIDE LINE: the same dashed line, horizontal, the same length as the horizontal cut.
Keep every piece perfectly straight (not tilted) and thin (about 1/40 of the cell width for the cuts and dashes).
```
