# Prompt Aset Minyak Wajan

Tujuan: wajan kelihatan **berminyak** setelah minyak dituang (lapisan minyak menyebar lalu tetap mengilap sampai martabak masuk), **aliran minyak** keluar dari botol saat dituang, dan **minyak mendesis** (gelembung) di sekeliling martabak selama digoreng. Gaya gambar mengikuti wajan, botol minyak, dan kulit di game ini.

Cara pakai: satu chat GPT baru. Tempel prompt `00` + unggah gambarnya, lalu 01–03 satu per satu (unggah gambar di foldernya). Hasil simpan di `Assets/temp/minyak/` dengan nama di bawah; aku yang memotong sheet-nya.

## 00 Gaya (tempel sekali di awal)

Unggah: `wajan.png`, `botol_minyak.png`, `kulit_08.png`

```
I'm making 2D assets for a cozy cooking game about Indonesian martabak telur (stuffed savory pancake).
Match the attached references exactly: soft semi-realistic cartoon painting, gentle shading, subtle grainy texture,
dark plum outlines, a dark cast-iron pan, a clear plastic bottle of golden cooking oil, warm cream dough,
viewed from top-down at a slight angle, light from the top-left. Transparent background (PNG with alpha),
no text, no labels, no grid lines, no hands, no table or floor under the objects.
Reply "OK" and wait; each next message describes one asset sheet.
```

## 01_minyak_di_wajan_8_frame

- Ukuran: landscape (1536x1024)
- Unggah: `wajan.png`
- Simpan sebagai: `Assets/temp/minyak/minyak_wajan_sheet.png`

```
Create ONE landscape image: a sprite sheet of 8 animation frames in a 4 columns x 2 rows grid of equal cells,
transparent background, no grid lines, no numbers, no text.
It shows ONLY a layer of cooking oil spreading over the bottom of the attached pan. Do NOT draw the pan itself.
The oil is seen from the same angle as the pan, so its full shape is an ellipse about 1.4 times wider than tall,
exactly the shape of the pan's inner bottom.
Draw the oil opaque, in light golden yellow with soft white highlight streaks and a few tiny bright sparkles
(the game makes it see-through later). No bubbles, no smoke.
Frame 1 (top-left): a small round pool of oil that just landed, slightly right of center.
Frames 2-4: the pool spreads outward with soft wobbly edges.
Frames 5-7: it reaches the full ellipse, the edges smoothing out.
Frame 8 (bottom-right): a calm, even, glossy oil layer filling the whole ellipse.
Every frame uses the same center and scale; the full ellipse in frame 8 fills almost the whole cell width.
Order left-to-right, top-to-bottom.
```

## 02_aliran_minyak_8_frame

- Ukuran: portrait (1024x1536)
- Unggah: `botol_minyak.png`
- Simpan sebagai: `Assets/temp/minyak/aliran_minyak_sheet.png`

```
Create ONE portrait image: a sprite sheet of 8 animation frames in a 4 columns x 2 rows grid of equal tall cells,
transparent background, no grid lines, no numbers, no text.
It shows ONLY a thin stream of the golden cooking oil from the attached bottle, pouring straight down.
Do NOT draw the bottle, a pan or anything else.
In every cell the stream starts at the same point: the top center of the cell (where the bottle mouth is).
Frame 1 (top-left): the first drop just leaving the top.
Frames 2-3: the stream gets longer, falling down the cell.
Frames 4-6: a full, steady, slightly wavy stream reaching the bottom of the cell, with a small golden splash
and a few droplets at the bottom.
Frame 7: the stream thins and breaks near the top.
Frame 8 (bottom-right): only a few last drops falling near the bottom.
The stream is narrow (about one tenth of the cell width), glossy, with a white highlight line along one side.
Order left-to-right, top-to-bottom.
```

## 03_gelembung_minyak_4_frame

- Ukuran: square (1024x1024)
- Unggah: `martabak_telur_lipat_mentah.png`
- Simpan sebagai: `Assets/temp/minyak/gelembung_minyak_sheet.png`

```
Create ONE square image: a looping sprite sheet of 4 animation frames in a 2 columns x 2 rows grid of equal cells,
transparent background, no grid lines, no numbers, no text.
It shows ONLY hot sizzling oil around a frying martabak: small round oil bubbles, tiny popping droplets and
glossy golden sparkles, arranged in a ring around an EMPTY square area in the middle of each cell.
The empty square is where the attached folded martabak sits; it takes about half of the cell width.
Do NOT draw the martabak, the pan or any smoke.
The 4 frames loop smoothly: bubbles appear, grow and pop in different places in each frame,
while the ring keeps the same size and position.
Bubbles are light golden with white highlights and a thin darker golden outline, small (each about 1/20 of the cell width).
Order left-to-right, top-to-bottom.
```
