# Prompt Aset HP Pesanan & Kesabaran

Gambar untuk sistem pesanan lewat HP (seperti tablet di Good Pizza Great Pizza, tapi HP):

- **HP di stand** di meja depan: layarnya menampilkan pesanan pelanggan yang sedang dilayani.
- **HP kecil** melayang di kiri bawah saat di dapur (ikut layar saat dapur digeser). Diketuk -> terbuka **kertas dialog**.
- **Struk kecil**: tanda ada pesanan / riwayat; tiap pelanggan satu struk.
- **Kertas dialog**: isinya kalimat pelanggan (mis. "Martabak telurnya dua telur ayam ya, sosisnya yang banyak, potong enam"), bukan daftar pesanan, plus tombol Oke.
- **Kesabaran**: panel gelap + wajah (senang/biasa/cemas/marah) + angka persen, di atas kepala tiap pelanggan.

Cara pakai: satu chat GPT baru. Tempel `00` + unggah gambarnya, lalu 01-05 satu per satu (tanpa unggah). Hasil simpan di `Assets/temp/hp/` dengan nama di bawah; aku yang memotong & memasangnya.

Jangan unggah screenshot game lain ke GPT; cukup gambar di folder `PromptGPT/HpPesanan/`.

## 00 Gaya (tempel sekali di awal)

Unggah: `kasir_default.png`, `toples_kosong.png`, `meja_depan_t1.png`, `ui_hud_rupiah.png`

```
I'm making 2D UI and props for a cozy cooking game about a small Indonesian martabak shop.
Match the attached references exactly: soft hand-painted cartoon style, warm muted colors, gentle shading,
subtle grainy texture, clean dark plum-brown outlines, light from the top-left.
Transparent background (PNG with alpha), no text, no letters, no numbers, no logos, no brand names, no hands, no shadow under objects.
Reply "OK" and wait; each next message describes one asset.
```

## 01_hp_stand_meja

- Ukuran: portrait (1024x1536)
- Unggah: tidak ada (gaya dari 00)
- Simpan sebagai: `Assets/temp/hp/hp_stand.png`

```
Draw ONE modern smartphone standing upright in a desk phone stand holder, seen straight on from the front at eye level,
centered, filling most of the image height. It sits on the shop counter next to the cash register (first attached item), same scale feeling.
- Phone body: rounded cream/peach plastic with a thin dark plum outline, a tiny front camera dot at the top.
- Screen: one completely flat, even light grey-white color (#EEEEF2), no icons, no reflections, no gradient — the game draws the order on it.
- Stand holder: dark grey padded clamps gripping the left and right edges of the phone, and a short sturdy base below it.
No counter, no background.
```

## 02_hp_kecil_dapur

- Ukuran: square (1024x1024)
- Unggah: tidak ada (gaya dari 00)
- Simpan sebagai: `Assets/temp/hp/hp_kecil.png`

```
Draw the SAME smartphone (cream/peach body, dark plum outline) lying flat on a table, seen from directly above,
slightly rotated (about 8 degrees), as a small handy icon the player taps to open the orders.
- Screen: one completely flat, even light grey-white color, no icons, no text.
- A round home button below the screen.
Centered, filling about 70% of the image. No table, no background.
```

## 03_struk_kecil

- Ukuran: square (1024x1024)
- Unggah: tidak ada (gaya dari 00)
- Simpan sebagai: `Assets/temp/hp/struk_kecil.png`

```
Draw ONE small paper order slip hanging straight down, like a note clipped to a rail, seen straight on from the front:
cream paper with a faint warm tint, a dark plum outline, 3 short rows of grey scribble lines (not real text) and a torn wavy bottom edge.
It is a small icon that shows a customer's order is waiting. Centered, filling about 70% of the image height.
```

## 04_kertas_dialog

- Ukuran: landscape (1536x1024)
- Unggah: tidak ada (gaya dari 00)
- Simpan sebagai: `Assets/temp/hp/kertas_dialog.png`

```
Draw ONE large blank paper note used as a dialog box, seen straight on from the front:
- Cream paper with a very soft pink tint near the top edge, a thin dark plum-red outline on the left, right and top.
- The top edge is straight; the bottom edge is torn in a zig-zag of sharp triangles across the whole width.
- Completely empty inside (the game writes the customer's words and an "Oke" button on it), no lines, no stains.
- Wider than tall, filling most of the image, centered.
```

## 05_kesabaran

- Ukuran: landscape (1536x1024)
- Unggah: tidak ada (gaya dari 00)
- Simpan sebagai: `Assets/temp/hp/kesabaran_sheet.png`

```
Create ONE image with 5 separate pieces in a 5 columns x 1 row grid of equal cells, transparent background, no grid lines, no text.
They make a customer patience indicator shown above a customer's head (a face icon next to a percentage number the game writes).
1) a small rounded rectangle panel, dark maroon-brown fill with a slightly lighter border, wider than tall (about 2.4:1), empty inside,
2) a round yellow smiley face, happy (big smile),
3) the same face, neutral (straight mouth),
4) the same face, worried (small frown, light orange tint),
5) the same face, angry (frown, angry eyebrows, red-orange tint, tiny steam puffs).
Faces 2-5 are exactly the same size and position in their cells, simple and readable at small size, with a dark plum outline.
```
