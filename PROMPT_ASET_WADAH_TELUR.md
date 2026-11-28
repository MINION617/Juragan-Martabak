# Prompt Aset Wadah & Topping Martabak Telur

Tujuan: wadah bahan berupa **bak logam besar yang terisi penuh** (bahan terlihat jelas dari jauh), tanpa sendok. Bahan selain telur: saat diketuk, **animasi 8 frame** gundukan bahan naik dari bak dan baknya tampak **berkurang (ada cekungan)**; gundukan tetap melayang di atas bak (frame 8) sampai bahan lain diketuk, lalu animasinya diputar mundur. Saat telur dijatuhkan ke kulit: **animasi 8 frame telur pecah terbelah dua**. Sosis yang ditaruh di kulit tetap memakai gambar lama (`isian_sosis.png`). Telur: langsung terpegang satu butir; bahan yang dijatuhkan di kulit tampil sebagai **satu porsi tersebar**. Gaya gambar mengikuti aset game ini sendiri (baki adonan, bola adonan, kulit).

Jangan unggah screenshot game lain ke GPT; cukup gambar di folder `PromptGPT/WadahTelur/`.

Cara pakai: satu chat GPT untuk semua. Tempel prompt `00` + unggah gambarnya, 01–03 sudah selesai; lanjut 04 (5 bahan) dan 05 (2 telur), urutannya bebas. Kalau hasil 04 cekungannya berisi potongan mini (seperti terowongan), kirim prompt `06_perbaiki_angkat_<bahan>` di chat yang sama; kalau masih salah, buat ulang dengan prompt 04 (sudah diperketat) di chat baru. Semua hasil simpan di `Assets/temp/dapurTelur/`; aku yang memotong sheet-nya.

## 00 Gaya (tempel sekali di awal)

Unggah: `baki_adonan.png`, `bola_adonan.png`, `kulit_08.png`

```
I'm making 2D assets for a cozy cooking game about Indonesian martabak telur (stuffed savory pancake).
Match the attached references exactly: soft semi-realistic cartoon food painting, gentle shading,
subtle grainy texture, lavender-grey metal trays with a light grey rim and a dark plum outline, warm cream dough,
viewed from top-down at a slight angle, light from the top-left. Transparent background (PNG with alpha),
no text, no labels, no grid lines, no hands, no utensils, no table or floor under the objects.
Reply "OK" and wait; each next message describes one asset sheet.
```

## 01_wadah_8_sheet

- Ukuran: landscape (1536x1024)
- Unggah: `baki_adonan.png`
- Simpan sebagai: `wadah_sheet.png`

```
Create ONE image with 8 ingredient bins in a 4 columns x 2 rows grid of equal cells.
Every bin is the same size, shape and angle: a deep rectangular metal food bin, a little wider than tall,
seen from above with its thin front rim visible at the bottom, made of the same lavender-grey metal with a light grey rim
as the attached tray (first image). Each bin is filled to the brim with ONE ingredient spread as a flat, even heap
that covers the whole opening, so it reads clearly from far away.
Order left-to-right, top-to-bottom:
1) whole raw chicken eggs with brown shells lying side by side,
2) whole raw duck eggs with pale blue-green shells lying side by side,
3) shredded cooked chicken,
4) canned corned beef crumbles,
5) minced raw beef,
6) sliced sausage rounds,
7) chopped green onion rings,
8) the same bin completely empty.
No spoons or tongs in the bins. Every bin centered in its cell with clear empty space around it.
```

## 02_pegang_7_sheet

- Ukuran: landscape (1536x1024)
- Unggah: **wadah_sheet.png (hasil 01)** (unggah paling pertama)
- Simpan sebagai: `pegang_sheet.png`

```
Create ONE image with 7 small items in a 4 columns x 2 rows grid of equal cells; the bottom-right cell stays empty.
Each item is what a cook picks up from the matching bin in the attached bin sheet, shown alone as a small floating clump
seen from above, with exactly the same colors and texture as in that bin:
1) one whole brown chicken egg,
2) one whole pale blue-green duck egg,
3) a small pinch of shredded chicken,
4) a small clump of corned beef crumbles,
5) a small clump of minced beef,
6) one single sausage slice,
7) a small pinch of green onion rings.
All items at the same scale, each centered in its cell and about half the cell width. No hands, no utensils.
```

## 03_isian_di_kulit_7_sheet

- Ukuran: landscape (1536x1024)
- Unggah: **wadah_sheet.png (hasil 01)** (unggah paling pertama), `kulit_08.png`
- Simpan sebagai: `isian_kulit_sheet.png`

```
Create ONE image with 7 topping portions in a 4 columns x 2 rows grid of equal cells; the bottom-right cell stays empty.
Each portion is how one serving of an ingredient lies on raw martabak dough right after it is dropped:
flat, loosely scattered, seen from directly above, about one third as wide as the attached square dough sheet.
Do NOT draw the dough itself, only the topping. Same colors and textures as the attached bin sheet.
1) one cracked raw chicken egg: clear glossy egg white with a bright orange-yellow yolk,
2) one cracked raw duck egg: slightly larger, with a deeper orange yolk,
3) shredded chicken,
4) corned beef crumbles,
5) minced raw beef,
6) three or four sausage slices,
7) green onion rings.
All portions at the same scale, each centered in its cell.
```

## 04_angkat_ayam_8_frame

- Ukuran: landscape (1536x1024)
- Unggah: `wadah_sheet.png`, `pegang_sheet.png`
- Simpan sebagai: `angkat_ayam_sheet.png`

```
Create ONE landscape image: a sprite sheet of 8 animation frames in a 4 columns x 2 rows grid of equal cells,
transparent background (not white), no grid lines, no numbers, no text.
It shows the shredded chicken bin from the attached bin sheet (exactly the same bin: size, shape, rim, colors and ingredient texture)
while a heap of shredded chicken rises out of it by itself (no hand, no utensil). The rising part looks like the shredded chicken item in the attached item sheet, only bigger.
In EVERY frame the bin is drawn at exactly the same position and size in the lower half of its cell, leaving empty space above it.
Frame 1 (top-left): the full bin, untouched, exactly as in the bin sheet.
Frames 2-3: the shredded chicken in the middle of the bin bulges up (a raised mound, not a blur) and the heap starts to lift off.
Frames 4-5: the heap rises above the bin rim; a shallow dip appears in the bin where the heap came from, a few loose bits fall back.
Frames 6-7: the heap reaches its hovering height above the bin; the dip in the bin stays.
Frame 8 (bottom-right): the final resting pose, the heap hovering just above the bin rim, the bin still showing the dip.
Order left-to-right, top-to-bottom. The bin never moves between frames; only the heap and the dip change.
RULES FOR THE DIP (very important):
- The dip is just a shallow scooped-out spot: the SAME shredded chicken, the SAME piece size and the SAME texture as the rest of the bin, only sitting a little lower.
- Show it only with soft shading: a darker inner shadow on the far (upper) edge of the dip, slightly lighter on the near (lower) edge, and a few pieces tilted around its rim.
- NEVER fill the dip with tiny miniature pieces, fine grains, dots or rings. No tunnel, no vortex, no deep hole, no bottom of the bin visible.
- The dip is about the same size as the heap's footprint (roughly one third of the bin's width), centered, never larger than half the bin.
RULES FOR THE HEAP:
- From frame 4 onward the heap keeps the same shape, size and pieces; only its height changes. Frames 6, 7 and 8 are identical.
- Heap pieces are the same size as the pieces in the bin.
- Loose bits stay close to the heap and inside the cell.
```

## 04_angkat_daun_bawang_8_frame

- Ukuran: landscape (1536x1024)
- Unggah: `wadah_sheet.png`, `pegang_sheet.png`
- Simpan sebagai: `angkat_daun_bawang_sheet.png`

```
Create ONE landscape image: a sprite sheet of 8 animation frames in a 4 columns x 2 rows grid of equal cells,
transparent background (not white), no grid lines, no numbers, no text.
It shows the green onion bin from the attached bin sheet (exactly the same bin: size, shape, rim, colors and ingredient texture)
while a heap of green onion rings rises out of it by itself (no hand, no utensil). The rising part looks like the green onion item in the attached item sheet, only bigger.
In EVERY frame the bin is drawn at exactly the same position and size in the lower half of its cell, leaving empty space above it.
Frame 1 (top-left): the full bin, untouched, exactly as in the bin sheet.
Frames 2-3: the green onion in the middle of the bin bulges up (a raised mound, not a blur) and the heap starts to lift off.
Frames 4-5: the heap rises above the bin rim; a shallow dip appears in the bin where the heap came from, a few loose bits fall back.
Frames 6-7: the heap reaches its hovering height above the bin; the dip in the bin stays.
Frame 8 (bottom-right): the final resting pose, the heap hovering just above the bin rim, the bin still showing the dip.
Order left-to-right, top-to-bottom. The bin never moves between frames; only the heap and the dip change.
RULES FOR THE DIP (very important):
- The dip is just a shallow scooped-out spot: the SAME green onion, the SAME piece size and the SAME texture as the rest of the bin, only sitting a little lower.
- Show it only with soft shading: a darker inner shadow on the far (upper) edge of the dip, slightly lighter on the near (lower) edge, and a few pieces tilted around its rim.
- NEVER fill the dip with tiny miniature pieces, fine grains, dots or rings. No tunnel, no vortex, no deep hole, no bottom of the bin visible.
- The dip is about the same size as the heap's footprint (roughly one third of the bin's width), centered, never larger than half the bin.
RULES FOR THE HEAP:
- From frame 4 onward the heap keeps the same shape, size and pieces; only its height changes. Frames 6, 7 and 8 are identical.
- Heap pieces are the same size as the pieces in the bin.
- Loose bits stay close to the heap and inside the cell.
```

## 04_angkat_kornet_8_frame

- Ukuran: landscape (1536x1024)
- Unggah: `wadah_sheet.png`, `pegang_sheet.png`
- Simpan sebagai: `angkat_kornet_sheet.png`

```
Create ONE landscape image: a sprite sheet of 8 animation frames in a 4 columns x 2 rows grid of equal cells,
transparent background (not white), no grid lines, no numbers, no text.
It shows the corned beef bin from the attached bin sheet (exactly the same bin: size, shape, rim, colors and ingredient texture)
while a heap of corned beef crumbles rises out of it by itself (no hand, no utensil). The rising part looks like the corned beef item in the attached item sheet, only bigger.
In EVERY frame the bin is drawn at exactly the same position and size in the lower half of its cell, leaving empty space above it.
Frame 1 (top-left): the full bin, untouched, exactly as in the bin sheet.
Frames 2-3: the corned beef in the middle of the bin bulges up (a raised mound, not a blur) and the heap starts to lift off.
Frames 4-5: the heap rises above the bin rim; a shallow dip appears in the bin where the heap came from, a few loose bits fall back.
Frames 6-7: the heap reaches its hovering height above the bin; the dip in the bin stays.
Frame 8 (bottom-right): the final resting pose, the heap hovering just above the bin rim, the bin still showing the dip.
Order left-to-right, top-to-bottom. The bin never moves between frames; only the heap and the dip change.
RULES FOR THE DIP (very important):
- The dip is just a shallow scooped-out spot: the SAME corned beef, the SAME piece size and the SAME texture as the rest of the bin, only sitting a little lower.
- Show it only with soft shading: a darker inner shadow on the far (upper) edge of the dip, slightly lighter on the near (lower) edge, and a few pieces tilted around its rim.
- NEVER fill the dip with tiny miniature pieces, fine grains, dots or rings. No tunnel, no vortex, no deep hole, no bottom of the bin visible.
- The dip is about the same size as the heap's footprint (roughly one third of the bin's width), centered, never larger than half the bin.
RULES FOR THE HEAP:
- From frame 4 onward the heap keeps the same shape, size and pieces; only its height changes. Frames 6, 7 and 8 are identical.
- Heap pieces are the same size as the pieces in the bin.
- Loose bits stay close to the heap and inside the cell.
```

## 04_angkat_sapi_8_frame

- Ukuran: landscape (1536x1024)
- Unggah: `wadah_sheet.png`, `pegang_sheet.png`
- Simpan sebagai: `angkat_sapi_sheet.png`

```
Create ONE landscape image: a sprite sheet of 8 animation frames in a 4 columns x 2 rows grid of equal cells,
transparent background (not white), no grid lines, no numbers, no text.
It shows the minced beef bin from the attached bin sheet (exactly the same bin: size, shape, rim, colors and ingredient texture)
while a heap of minced beef rises out of it by itself (no hand, no utensil). The rising part looks like the minced beef item in the attached item sheet, only bigger.
In EVERY frame the bin is drawn at exactly the same position and size in the lower half of its cell, leaving empty space above it.
Frame 1 (top-left): the full bin, untouched, exactly as in the bin sheet.
Frames 2-3: the minced beef in the middle of the bin bulges up (a raised mound, not a blur) and the heap starts to lift off.
Frames 4-5: the heap rises above the bin rim; a shallow dip appears in the bin where the heap came from, a few loose bits fall back.
Frames 6-7: the heap reaches its hovering height above the bin; the dip in the bin stays.
Frame 8 (bottom-right): the final resting pose, the heap hovering just above the bin rim, the bin still showing the dip.
Order left-to-right, top-to-bottom. The bin never moves between frames; only the heap and the dip change.
RULES FOR THE DIP (very important):
- The dip is just a shallow scooped-out spot: the SAME minced beef, the SAME piece size and the SAME texture as the rest of the bin, only sitting a little lower.
- Show it only with soft shading: a darker inner shadow on the far (upper) edge of the dip, slightly lighter on the near (lower) edge, and a few pieces tilted around its rim.
- NEVER fill the dip with tiny miniature pieces, fine grains, dots or rings. No tunnel, no vortex, no deep hole, no bottom of the bin visible.
- The dip is about the same size as the heap's footprint (roughly one third of the bin's width), centered, never larger than half the bin.
RULES FOR THE HEAP:
- From frame 4 onward the heap keeps the same shape, size and pieces; only its height changes. Frames 6, 7 and 8 are identical.
- Heap pieces are the same size as the pieces in the bin.
- Loose bits stay close to the heap and inside the cell.
```

## 04_angkat_sosis_8_frame

- Ukuran: landscape (1536x1024)
- Unggah: `wadah_sheet.png`, `pegang_sheet.png`
- Simpan sebagai: `angkat_sosis_sheet.png`

```
Create ONE landscape image: a sprite sheet of 8 animation frames in a 4 columns x 2 rows grid of equal cells,
transparent background (not white), no grid lines, no numbers, no text.
It shows the sausage bin from the attached bin sheet (exactly the same bin: size, shape, rim, colors and ingredient texture)
while a small pile of sausage slices rises out of it by itself (no hand, no utensil). The rising part looks like the sausage item in the attached item sheet, only bigger.
In EVERY frame the bin is drawn at exactly the same position and size in the lower half of its cell, leaving empty space above it.
Frame 1 (top-left): the full bin, untouched, exactly as in the bin sheet.
Frames 2-3: the sausage slices in the middle of the bin bulges up (a raised mound, not a blur) and the heap starts to lift off.
Frames 4-5: the heap rises above the bin rim; a shallow dip appears in the bin where the heap came from, a few loose bits fall back.
Frames 6-7: the heap reaches its hovering height above the bin; the dip in the bin stays.
Frame 8 (bottom-right): the final resting pose, the heap hovering just above the bin rim, the bin still showing the dip.
Order left-to-right, top-to-bottom. The bin never moves between frames; only the heap and the dip change.
RULES FOR THE DIP (very important):
- The dip is just a shallow scooped-out spot: the SAME sausage slices, the SAME piece size and the SAME texture as the rest of the bin, only sitting a little lower.
- Show it only with soft shading: a darker inner shadow on the far (upper) edge of the dip, slightly lighter on the near (lower) edge, and a few pieces tilted around its rim.
- NEVER fill the dip with tiny miniature pieces, fine grains, dots or rings. No tunnel, no vortex, no deep hole, no bottom of the bin visible.
- The dip is about the same size as the heap's footprint (roughly one third of the bin's width), centered, never larger than half the bin.
RULES FOR THE HEAP:
- From frame 4 onward the heap keeps the same shape, size and pieces; only its height changes. Frames 6, 7 and 8 are identical.
- Heap pieces are the same size as the pieces in the bin.
- Loose bits stay close to the heap and inside the cell.
```

## 05_telur_pecah_ayam_8_frame

- Ukuran: landscape (1536x1024)
- Unggah: `pegang_sheet.png`, `isian_kulit_sheet.png`
- Simpan sebagai: `telur_pecah_ayam_sheet.png`

```
Create ONE landscape image: a sprite sheet of 8 animation frames in a 4 columns x 2 rows grid of equal cells,
transparent background, no grid lines, no numbers, no text.
Seen from above, it shows one whole brown chicken egg cracking open in the air and its raw contents dropping onto a flat surface.
Do NOT draw the surface, a bowl or any hands. The egg stays centered at the same spot and the same scale in every cell.
Frame 1 (top-left): the whole egg, exactly like the first item in the attached item sheet.
Frame 2: a thin zigzag crack line appears across the middle of the shell.
Frame 3: the crack opens a little wider and a drop of egg white peeks out.
Frame 4: the shell splits into two halves that start pulling apart left and right; yolk and egg white begin to slide out between them.
Frame 5: the two shell halves are further apart and tipped open; the yolk and white fall out.
Frame 6: the yolk and white land and spread flat; the two empty shell halves are still above, to the left and right.
Frame 7: the empty shell halves move further out and get smaller and fainter.
Frame 8 (bottom-right): no shells, only the raw cracked egg lying flat, exactly like the first item in the attached portion sheet.
Order left-to-right, top-to-bottom.
```

## 05_telur_pecah_bebek_8_frame

- Ukuran: landscape (1536x1024)
- Unggah: `pegang_sheet.png`, `isian_kulit_sheet.png`
- Simpan sebagai: `telur_pecah_bebek_sheet.png`

```
Create ONE landscape image: a sprite sheet of 8 animation frames in a 4 columns x 2 rows grid of equal cells,
transparent background, no grid lines, no numbers, no text.
Seen from above, it shows one whole pale blue-green duck egg cracking open in the air and its raw contents dropping onto a flat surface.
Do NOT draw the surface, a bowl or any hands. The egg stays centered at the same spot and the same scale in every cell.
Frame 1 (top-left): the whole egg, exactly like the second item in the attached item sheet.
Frame 2: a thin zigzag crack line appears across the middle of the shell.
Frame 3: the crack opens a little wider and a drop of egg white peeks out.
Frame 4: the shell splits into two halves that start pulling apart left and right; yolk and egg white begin to slide out between them.
Frame 5: the two shell halves are further apart and tipped open; the yolk and white fall out.
Frame 6: the yolk and white land and spread flat; the two empty shell halves are still above, to the left and right.
Frame 7: the empty shell halves move further out and get smaller and fainter.
Frame 8 (bottom-right): no shells, only the raw cracked egg lying flat, exactly like the second item in the attached portion sheet.
Order left-to-right, top-to-bottom.
```

## 06_perbaiki_angkat_ayam

- Ukuran: landscape (1536x1024)
- Unggah: **sheet angkat_ayam yang salah (atau kirim di chat yang sama)** (unggah paling pertama)
- Simpan sebagai: `angkat_ayam_sheet.png`

```
Edit the shredded chicken sprite sheet you just made. Keep the layout, the bin, the frame order and the heap exactly as they are; fix only these mistakes:
1. The dip in the bin is wrong: it is filled with tiny miniature pieces, which looks like a tunnel. Redraw the dip with the SAME shredded chicken strands, the SAME piece size and texture as the rest of the bin, only a little lower, shown with soft shading (darker inner shadow on the upper edge, lighter on the lower edge, a few tilted pieces around the rim). No tiny pieces, no grains, no hole.
2. Make the dip smaller: about the size of the heap's footprint (roughly one third of the bin's width), centered.
3. Frames 6, 7 and 8 must be identical. The heap keeps the same shape from frame 4 onward; only its height changes.
4. The dip must not look like fine straw or hay; use the same thick chicken strands as the rest of the bin.
5. Transparent background (not white).
```

## 06_perbaiki_angkat_daun_bawang

- Ukuran: landscape (1536x1024)
- Unggah: **sheet angkat_daun_bawang yang salah (atau kirim di chat yang sama)** (unggah paling pertama)
- Simpan sebagai: `angkat_daun_bawang_sheet.png`

```
Edit the green onion sprite sheet you just made. Keep the layout, the bin, the frame order and the heap exactly as they are; fix only these mistakes:
1. The dip in the bin is wrong: it is filled with tiny miniature pieces, which looks like a tunnel. Redraw the dip with the SAME green onion rings, the SAME piece size and texture as the rest of the bin, only a little lower, shown with soft shading (darker inner shadow on the upper edge, lighter on the lower edge, a few tilted pieces around the rim). No tiny pieces, no grains, no hole.
2. Make the dip smaller: about the size of the heap's footprint (roughly one third of the bin's width), centered.
3. Frames 6, 7 and 8 must be identical. The heap keeps the same shape from frame 4 onward; only its height changes.
4. Remove the spiral of shrinking rings; the dip shows full-size rings lying lower. Remove the tiny floating rings in frames 4 and 5.
5. Transparent background (not white).
```

## 06_perbaiki_angkat_kornet

- Ukuran: landscape (1536x1024)
- Unggah: **sheet angkat_kornet yang salah (atau kirim di chat yang sama)** (unggah paling pertama)
- Simpan sebagai: `angkat_kornet_sheet.png`

```
Edit the corned beef sprite sheet you just made. Keep the layout, the bin, the frame order and the heap exactly as they are; fix only these mistakes:
1. The dip in the bin is wrong: it is filled with tiny miniature pieces, which looks like a tunnel. Redraw the dip with the SAME corned beef crumbles, the SAME piece size and texture as the rest of the bin, only a little lower, shown with soft shading (darker inner shadow on the upper edge, lighter on the lower edge, a few tilted pieces around the rim). No tiny pieces, no grains, no hole.
2. Make the dip smaller: about the size of the heap's footprint (roughly one third of the bin's width), centered.
3. Frames 6, 7 and 8 must be identical. The heap keeps the same shape from frame 4 onward; only its height changes.
4. Frame 2: draw the bulge as a raised mound of the same crumbles, not a blurry smudge.
5. Transparent background (not white).
```

## 06_perbaiki_angkat_sapi

- Ukuran: landscape (1536x1024)
- Unggah: **sheet angkat_sapi yang salah (atau kirim di chat yang sama)** (unggah paling pertama)
- Simpan sebagai: `angkat_sapi_sheet.png`

```
Edit the minced beef sprite sheet you just made. Keep the layout, the bin, the frame order and the heap exactly as they are; fix only these mistakes:
1. The dip in the bin is wrong: it is filled with tiny miniature pieces, which looks like a tunnel. Redraw the dip with the SAME minced beef, the SAME piece size and texture as the rest of the bin, only a little lower, shown with soft shading (darker inner shadow on the upper edge, lighter on the lower edge, a few tilted pieces around the rim). No tiny pieces, no grains, no hole.
2. Make the dip smaller: about the size of the heap's footprint (roughly one third of the bin's width), centered.
3. Frames 6, 7 and 8 must be identical. The heap keeps the same shape from frame 4 onward; only its height changes.
4. Frame 2: draw the bulge as a raised mound of the same minced beef, not a blurry smudge.
5. Transparent background (not white).
```

## 06_perbaiki_angkat_sosis

- Ukuran: landscape (1536x1024)
- Unggah: **sheet angkat_sosis yang salah (atau kirim di chat yang sama)** (unggah paling pertama)
- Simpan sebagai: `angkat_sosis_sheet.png`

```
Edit the sausage sprite sheet you just made. Keep the layout, the bin, the frame order and the heap exactly as they are; fix only these mistakes:
1. The dip in the bin is wrong: it is filled with tiny miniature pieces, which looks like a tunnel. Redraw the dip with the SAME sausage slices, the SAME piece size and texture as the rest of the bin, only a little lower, shown with soft shading (darker inner shadow on the upper edge, lighter on the lower edge, a few tilted pieces around the rim). No tiny pieces, no grains, no hole.
2. Make the dip smaller: about the size of the heap's footprint (roughly one third of the bin's width), centered.
3. Frames 6, 7 and 8 must be identical. The heap keeps the same shape from frame 4 onward; only its height changes.
4. Remove the ring of small tilted slices inside the dip; the dip shows a few full-size slices lying lower and slightly tilted.
5. Transparent background (not white).
```
