# Prompt Aset Dapur Martabak Telur untuk GPT

> Dibuat otomatis bersama folder `PromptGPT/DapurTelur/` (satu subfolder per prompt berisi gambar referensi + `prompt.txt`).

## Alur masak (rancangan)

1. **Ambil adonan**: ketuk baki; bola adonan berkurang satu dan menjadi kulit. Stok bola = batas martabak telur per hari (**Tahap 1 = 8, Tahap 2 = 10, Tahap 3 = 12**).
2. **Isi**: telur dipecah ke atas kulit, lalu bahan isian (ayam/kornet/sapi/sosis/daun bawang) ditaruh.
3. **Ketuk pengocok**: pengocok berputar + efek pusaran (gerak di Unity), isian berganti bertahap *telur pecah → aduk 1 → aduk 2 → teraduk* (+ *bintik* tiap bahan), lalu kulit otomatis menutup (lipat).
4. **Goreng** 15 dtk (matang 13–17, gosong ≥ 22) → 5. **Potong** (gesek; 4/6/8) → 6. **Saji**. Gagal → tempat sampah.

Animasi putar pengocok, gerak menutup, garis bantu potong, dan bar waktu goreng dibuat di Unity (tanpa gambar baru).

## Yang sudah ada

Meja besar/kecil/stainless, kompor, tempat sampah, lantai (`Assets/Art/Gameplay/DapurTelur/`); bola adonan final (`Assets/temp/dapurTelur/bola_adonan.png`); kulit melebar 8 frame gaya lama (dibuat ulang lewat `01c`); overlay isian ayam/daun bawang/kornet/sapi/sosis; baki bahan + sendok; baki telur ayam/bebek; api, asap, wajan berminyak (`Assets/api/`); kartu pesanan.

## Daftar prompt

Satu prompt = satu gambar, 1024×1024, latar transparan. Hasil disimpan di `Assets/temp/dapurTelur/`.

### `00_gaya_tempel_sekali_di_awal`
Referensi: `topping_telur_ayam_bebek/telur_ayam.png`, `topping_martabak_telur_4_varian_8_frame/ayam/ayam_08.png`, `bola_adonan.png`, `overlay_isian_martabak_telur/overlay_isian_martabak_telur/topping_kornet.png`  
```
I'm making 2D assets for a cozy cooking game about Indonesian martabak telur (stuffed savory pancake).
Match the attached references exactly: soft semi-realistic cartoon food painting, gentle shading,
lavender-grey metal trays with a dark plum outline, warm cream dough, viewed from top-down at a slight angle,
light from the top-left. One object per image, centered, transparent background (PNG with alpha),
no text, no hands, no table or floor under the object.
Reply "OK" and wait; each next message describes one asset.
```

### `01a_baki_adonan_kosong` → `baki_adonan_kosong.png`
Referensi: screenshot baki adonan (ada di folder PromptGPT)  
```
The attached tray of dough balls, but completely EMPTY: exactly the same tray, same size, shape, proportions,
angle, colors and outline, with all dough balls removed so only the clean flat tray bottom is visible.
Tall portrait tray, front view from above.
```

### `01c_kulit_melebar_8_frame` → `kulit_melebar_sheet.png`
Referensi: `bola_adonan.png`, `adonan_martabak_telur_8_frame/adonan_telur_01.png`, `adonan_martabak_telur_8_frame/adonan_telur_04.png`, `adonan_martabak_telur_8_frame/adonan_telur_08.png`  
```
Create a sprite sheet of 8 animation frames in ONE landscape image: a 4 columns x 2 rows grid of equal cells,
transparent background, no grid lines, no numbers, no text.
It shows the attached dough ball (the first attached image) being pressed and stretched into a thin square martabak sheet,
in exactly the same style as that dough ball: same cream color, soft grainy texture, gentle shading and thin dark red-brown outline.
The other attached images only show the order of shapes; do NOT copy their style.
Frame 1 (top-left): the dough ball exactly as attached.
Frames 2-3: pressed flatter into a thick round disc.
Frames 4-5: a wider, thinner round sheet with a slightly wavy edge.
Frames 6-7: the sheet stretching into a rounded square.
Frame 8 (bottom-right): a thin flat square dough sheet with softly rounded corners.
Order left-to-right, top-to-bottom. Every frame centered in its own cell, all frames at the same scale,
the final square fills about 85% of its cell width. Seen from slightly above.
```

### `02a_overlay_telur_pecah` → `overlay_telur_pecah.png`
Referensi: `overlay_isian_martabak_telur/overlay_isian_martabak_telur/topping_kornet.png`  
```
An overlay layer to place on top of a flat square sheet of martabak dough: two freshly cracked raw eggs,
bright orange intact yolks and clear glossy egg white spreading irregularly, roughly the same size and placement
as the attached filling overlay. Only the eggs, nothing else, transparent everywhere else.
```

### `02b_pengocok` → `pengocok.png`
```
A balloon whisk (egg beater) lying diagonally (handle bottom-left, wires top-right), shiny stainless steel wires
with a soft lavender reflection, cream handle with a dark plum outline, a tiny drop of yellow egg on the wires.
```

### `02b1_overlay_aduk_awal` → `overlay_aduk_1.png`
Referensi: `overlay_isian_martabak_telur/overlay_isian_martabak_telur/topping_kornet.png`  
```
An overlay with the same size and placement as the attached filling overlay, showing raw eggs being whisked,
early stage: the yolks are just broken and streaking into the whites, yellow and clear areas still separate,
a few curved swirl marks from the whisk. Only the egg, transparent everywhere else.
```

### `02b2_overlay_aduk_tengah` → `overlay_aduk_2.png`
Referensi: `overlay_isian_martabak_telur/overlay_isian_martabak_telur/topping_kornet.png`  
Referensi tambahan: hasil 02b1 (overlay_aduk_1.png)  
```
Exactly the same overlay footprint as the previous whisking image, later stage: the egg is mostly blended into
a yellow-orange mixture with only faint pale streaks left, many curved swirl marks from the whisk going around
in a circle, a little foam. Only the egg, transparent everywhere else.
```

### `02b3_efek_pusaran` → `efek_pusaran.png`
```
A circular motion effect for a cartoon game: three or four thin curved white swoosh lines arranged in a ring
like a whirlpool seen from above, soft semi-transparent edges, a few tiny sparkle dots. Only the lines,
transparent everywhere else, perfectly centered so it can be rotated.
```

### `02c_overlay_isian_teraduk` → `overlay_isian_teraduk.png`
Referensi: `overlay_isian_martabak_telur/overlay_isian_martabak_telur/topping_kornet.png`  
```
An overlay layer with the same size and placement as the attached filling overlay: raw eggs that have been
whisked into an even, glossy yellow-orange egg mixture with soft swirl marks from the whisk, no visible yolks,
no other ingredients. Only the egg mixture, transparent everywhere else.
```

### `02d_bintik_ayam` → `bintik_ayam.png`
Referensi: `overlay_isian_martabak_telur/overlay_isian_martabak_telur/topping_ayam.png`  
```
An overlay with the same footprint as the attached filling: the same shredded chicken but chopped into many small bits,
scattered evenly as if mixed into beaten egg, each bit slightly glossy. Only the chicken bits, transparent everywhere else.
```

### `02e_bintik_kornet` → `bintik_kornet.png`
Referensi: `overlay_isian_martabak_telur/overlay_isian_martabak_telur/topping_kornet.png`  
```
An overlay with the same footprint as the attached filling: the same corned beef but broken into many small pink clumps,
scattered evenly as if mixed into beaten egg. Only the corned beef bits, transparent everywhere else.
```

### `02f_bintik_sapi` → `bintik_sapi.png`
Referensi: `overlay_isian_martabak_telur/overlay_isian_martabak_telur/topping_sapi.png`  
```
An overlay with the same footprint as the attached filling: the same minced beef but as many small brown crumbles,
scattered evenly as if mixed into beaten egg. Only the beef crumbles, transparent everywhere else.
```

### `02g_bintik_sosis` → `bintik_sosis.png`
Referensi: `overlay_isian_martabak_telur/overlay_isian_martabak_telur/topping_sosis.png`  
```
An overlay with the same footprint as the attached filling: the same sausage but cut into many small thin slices,
scattered evenly as if mixed into beaten egg. Only the sausage slices, transparent everywhere else.
```

### `02h_bintik_daun_bawang` → `bintik_daun_bawang.png`
Referensi: `overlay_isian_martabak_telur/overlay_isian_martabak_telur/topping_daun_bawang.png`  
```
An overlay with the same footprint as the attached filling: the same green scallion but as many small thin rings,
scattered evenly as if mixed into beaten egg. Only the scallion rings, transparent everywhere else.
```

### `03_martabak_telur_lipat_mentah` → `martabak_telur_lipat_mentah.png`
Referensi tambahan: hasil 01c (kulit_melebar_sheet.png) utuh  
```
A raw martabak telur after folding: the square dough sheet shown in the bottom-right frame of the attached
sprite sheet (same style, color and outline), folded into a thick square parcel,
four sides tucked over the top so the seams cross in the middle, pale cream dough,
a little green scallion and yellow egg peeking out at the seams, slightly puffy. Top-down view.
```

### `03a_opsional_lipat_setengah` → `martabak_telur_lipat_setengah.png`
Referensi tambahan: hasil 01c (kulit_melebar_sheet.png) utuh  
```
The square dough sheet from the bottom-right frame of the attached sprite sheet (same style, color and outline),
covered with a yellow egg filling, halfway through folding:
the left and right sides are already folded over the middle, the top and bottom sides are still flat and open,
filling visible in the top and bottom strips. Same size and angle as the attached dough. Top-down view.
```

### `04_martabak_telur_kurang_matang` → `martabak_telur_kurang_matang.png`
Referensi tambahan: hasil 03 (martabak_telur_lipat_mentah.png)  
```
Exactly the same folded martabak telur parcel as the attached image, same shape, size, seams and angle,
only change how cooked it is: lightly fried, pale golden with a few light brown spots. Small oil sheen. Top-down view.
```

### `05_martabak_telur_matang` → `martabak_telur_matang.png`
Referensi tambahan: hasil 03 (martabak_telur_lipat_mentah.png)  
```
Exactly the same folded martabak telur parcel as the attached image, same shape, size, seams and angle,
only change how cooked it is: perfectly fried, crispy golden brown evenly all over, very appetizing. Small oil sheen. Top-down view.
```

### `06_martabak_telur_gosong` → `martabak_telur_gosong.png`
Referensi tambahan: hasil 03 (martabak_telur_lipat_mentah.png)  
```
Exactly the same folded martabak telur parcel as the attached image, same shape, size, seams and angle,
only change how cooked it is: burnt, dark brown with black scorched patches and edges. Small oil sheen. Top-down view.
```

### `07_talenan` → `talenan.png`
```
A thick square wooden cutting board, warm light wood with a darker rim and a small handle hole,
empty, top-down view at a slight angle, big enough to hold one martabak parcel.
```

### `08_pisau` → `pisau.png`
```
A chef's knife lying diagonally (handle bottom-left, blade tip top-right), shiny silver blade
with a soft lavender reflection, dark wooden handle with two rivets.
```

### `08b_overlay_garis_potong` → `overlay_garis_potong.png`
Referensi tambahan: hasil 05 (martabak_telur_matang.png)  
```
An overlay strip to place on top of the attached fried martabak telur to show a knife cut:
one long straight horizontal slit across the whole width, a thin dark gap in the golden crust
with a sliver of the filling visible inside (yellow egg, brown minced beef, green scallion),
slightly ragged crispy edges, tapering softly at both ends. Only the cut, transparent everywhere else.
Very wide and thin image, the slit runs edge to edge horizontally.
```

### `09_kotak_martabak` → `kotak_martabak.png`
```
An open square cardboard takeaway box for martabak, light brown kraft cardboard with a small red martabak doodle
printed on the lid, lid open upright at the back, the inside lined with brown greaseproof paper, empty, top-down at a slight angle.
```

### `10_opsional_pelengkap_acar` → `pelengkap_acar.png`
```
A small round plastic dish with Indonesian acar: diced cucumber, shallots and a few red and green bird's eye chilies in a light vinegar sauce.
```

### `11_opsional_martabak_telur_potongan` → `martabak_telur_potongan.png`
```
One square piece cut from a crispy golden martabak telur, seen at a slight angle so the cut side shows the thick filling of egg, minced beef and green scallion.
```

### `12_opsional_botol_minyak` → `botol_minyak.png`
```
A clear plastic cooking oil bottle half full of golden oil with a red cap and a plain cream label.
```

### `13_latar_dapur_1_layar` → `latar_dapur_telur.png` (prototype-2)
Referensi: `meja_besar.png`, `kompor.png` (hanya gaya, jangan digambar). Gambar ini **tidak** transparan: landscape 1536×1024, dipasang di Unity 1920×1280 (menutup laptop 16:9 & 16:10). Menggantikan lantai kotak-kotak besar untuk dapur 1 layar.
```
A full-screen background for the kitchen of a small Indonesian martabak street stall, for a cozy 2D cooking game.
Match the painting style, line weight and warm colors of the attached table and stove, but DO NOT draw them:
the background must be EMPTY, the furniture is placed on top later in the game.

Strict top-down view (looking straight down), no perspective, no vanishing point.
Landscape 1536x1024, fills the whole image edge to edge, not transparent.

Floor: small square ceramic tiles (about 30 tiles across the width), muted cool sage-green and soft grey-blue,
slightly worn grout, low contrast, so warm orange wooden tables and lavender metal stoves stand out on it.
Top edge: a thin strip (about 12% of the height) of the back wall seen from above: white kitchen tiles
with a narrow wooden shelf edge, kept plain and quiet.
Soft even light from the top-left, a gentle darker vignette toward the edges and corners.

No furniture, no tables, no stove, no people, no hands, no food, no utensils, no text, no logos,
no shadows of objects, no big patterns or checkerboard. Calm and simple, it is only a backdrop.
```


## Minigame goreng (prototype-2)

Menggoreng = tekan (klik wajan / Spasi) saat sutil-penunjuk berada di zona **hijau** bar; tiap tekan martabak dibalik.
Jumlah tekan hijau naik per hari (3 → 5, tetap setelah hari 10); 1× merah = agak gosong, 2× merah = gosong.
Zona kuning/hijau/merah, teks "Pas!/Gosong!", dan animasi balik dibuat di Unity (balik = martabak dipipihkan lalu ganti sisi,
jadi tidak perlu sheet per tingkat kematangan). Asap gosong memakai `Assets/api/Asap_sheet_4x4` yang diberi warna gelap.
Pakai chat GPT yang sama dengan prompt gaya `00`. Hasil disimpan di `Assets/temp/dapurTelur/`.

### `14a_bingkai_bar_goreng` → `bar_goreng_bingkai.png` (SUDAH JADI → `Art/Gameplay/DapurTelur/Goreng/`)
Referensi: `pengocok.png` (gaya). Landscape 1536×1024, bagian dalam kosong (di Unity dipasang 9-slice).
```
A long horizontal gauge frame for a frying timing meter: an empty rounded capsule (pill shape) border,
like a thick warm wooden rim with a thin inner cream lip and a dark plum outline, matching the outline style of the attached whisk.
The INSIDE of the capsule is completely EMPTY and transparent (the game fills it with colored zones later).
Small decorative touch: a tiny flame icon carved into the left end of the rim and a tiny martabak icon on the right end.
The capsule is very wide and thin: it spans about 90% of the image width and about 14% of the image height, centered.
Flat front view, no perspective. No text, no numbers, no arrow, no colors inside.

Output: landscape (1536x1024), transparent PNG.
```

### `14b_sutil` → `sutil.png`
Referensi: `pisau_koki.png`. Dipakai sebagai penunjuk di bar dan sebagai sutil yang membalik martabak.
```
A flat metal martabak spatula (Indonesian "sutil"): a wide, thin, slightly rounded square stainless steel blade
with a soft lavender reflection and a few tiny holes, attached by a short bent metal neck to a warm wooden handle
with a dark plum outline, in the same painting style as the attached knife.
Standing straight up: handle at the top, blade at the bottom, the flat front edge of the blade is the lowest point
and is centered horizontally (it is used as a pointer).
Clean, no oil, no food on it. Top-down slight angle, light from the top-left.

Output: portrait (1024x1536), transparent PNG.
```

### `14c_martabak_agak_gosong` → `martabak_telur_agak_gosong_balik.png`
Referensi: `martabak_telur_matang_balik.png` (bentuk), `martabak_telur_gosong_balik.png` (arah warna).
```
Exactly the same folded martabak telur parcel as the FIRST attached image: same shape, size, seams, outline and angle,
same canvas size and position. Only change how cooked it is: halfway between the first image (golden, perfectly fried)
and the second image (burnt). Mostly deep golden brown, with a few dark brown patches and slightly blackened corners
and edges, still clearly edible. Small oil sheen. Top-down view.

Output: square (1024x1024), transparent PNG.
```

### `14d_opsional_cipratan_minyak_4_frame` → `cipratan_minyak_4_frame.png` (opsional)
Referensi: `minyak_mendesis_01.png`, `martabak_telur_matang_balik.png`.
```
Create ONE square image: a sprite sheet of 4 animation frames in a 2 columns x 2 rows grid of equal cells,
transparent background, no grid lines, no numbers, no text.
It shows ONLY a quick splash of hot golden cooking oil bursting outward when a martabak lands back in the pan,
in the same style as the attached oil bubbles. The splash is a ring of droplets around an EMPTY square area in the middle
of each cell (where the attached martabak sits, about half of the cell width). Do NOT draw the martabak, the pan or smoke.
Frame 1 (top-left): a tight ring of small droplets just leaving the edges of the empty square.
Frame 2: droplets flying further out, some stretched into short streaks.
Frame 3: droplets at their widest, getting smaller.
Frame 4 (bottom-right): only a few tiny fading droplets and sparkles.
Every frame uses the same center and scale. Order left-to-right, top-to-bottom.

Output: square (1024x1024), transparent PNG.
```

## Upgrade wajan telur: besi → silver → emas (prototype-2)

Bar goreng ikut tingkat wajan. Wajan & bar harus sama bentuk dengan aslinya supaya di Unity cukup ganti sprite.
Urutan buat: 15a, 15b dulu (wajan), lalu 15c–15e (bar; lampirkan wajan hasilnya).
**Status (4 Des 2026): 14a–14d, 15a, 15b, 15d, 15e sudah jadi & terpasang. 15c (bar besi) tidak dipakai — wajan besi memakai bar kayu.**

### `15a_wajan_silver` → `wajan_silver.png`
Referensi (lampirkan): wajan.png -> wajan besi yang sekarang (tingkat 1). Bentuk, sudut, pegangan & ukuran HARUS sama persis,
supaya di Unity cukup ganti sprite tanpa menata ulang.
Urutan upgrade wajan telur: besi (sudah ada) -> silver -> emas.
```
Redraw the attached martabak frying pan with EXACTLY the same shape, angle, size, rim thickness, two side handles and position on the canvas.
Change only the material: polished brushed stainless steel / silver. Cool light-grey metal with soft lavender-blue reflections,
a few gentle highlight streaks on the rim and handles, and a slightly lighter, clean flat cooking surface with a faint circular brushed pattern.
Keep the same thin dark plum-brown outline and the same soft hand-painted cozy shading as the reference.
It must still read as a sturdy cooking pan, not a mirror. No food, no oil, no text, no sparkles outside the pan.

Output: same canvas proportion as the reference, pan centered, transparent PNG background.
```

### `15b_wajan_emas` → `wajan_emas.png`
Referensi (lampirkan): wajan.png -> bentuk, sudut, pegangan & ukuran HARUS sama persis (cukup ganti sprite di Unity).
Kalau wajan_silver.png sudah jadi, lampirkan juga sebagai acuan tingkat kilau.
Urutan upgrade wajan telur: besi (sudah ada) -> silver -> emas (tingkat tertinggi).
```
Redraw the attached martabak frying pan with EXACTLY the same shape, angle, size, rim thickness, two side handles and position on the canvas.
Change only the material: a premium golden pan. Warm honey-gold metal rim and handles with soft cream highlights,
and a cooking surface in a darker brushed bronze-gold so it still looks usable for frying.
Add a small elegant touch: a thin engraved line running around the rim and a tiny star stamped on one handle.
Keep the same thin dark plum-brown outline and the same soft hand-painted cozy shading as the reference.
Rich but not blinding: no lens flares, no sparkles outside the pan. No food, no oil, no text.

Output: same canvas proportion as the reference, pan centered, transparent PNG background.
```

### `15c_bar_goreng_besi` → `bar_goreng_besi.png`
Referensi (lampirkan): bar_goreng_bingkai.png -> bentuk bar kayu yang sudah jadi (ukuran & ikon HARUS sama persis),
wajan.png -> acuan bahan & warna besi.
Bar goreng ikut tingkat wajan: wajan besi -> bar besi, silver -> bar silver, emas -> bar emas.
Zona warna kuning/hijau/merah tetap dibuat di Unity, jadi bagian dalam bar harus KOSONG.
```
Redraw the attached wooden gauge frame with EXACTLY the same capsule shape, proportions, rim thickness, icon positions and canvas placement.
Change only the material to match the attached cast-iron frying pan: a dark charcoal-grey cast iron rim with soft blue-grey highlights,
a thin inner lip in lighter grey, and the same dark plum outline.
The flame icon on the left and the martabak icon on the right are embossed into the iron in a slightly lighter grey.
The INSIDE of the capsule stays completely EMPTY and transparent. No text, no numbers, no arrow, no colors inside.

Output: landscape (1536x1024), transparent PNG.
```

### `15d_bar_goreng_silver` → `bar_goreng_silver.png`
Referensi (lampirkan): bar_goreng_bingkai.png -> bentuk bar (ukuran & ikon HARUS sama persis),
wajan_silver.png -> buat dulu prompt 15a, lalu lampirkan hasilnya sebagai acuan bahan & warna.
Bar goreng ikut tingkat wajan. Bagian dalam bar harus KOSONG (zona warna dibuat di Unity).
```
Redraw the attached wooden gauge frame with EXACTLY the same capsule shape, proportions, rim thickness, icon positions and canvas placement.
Change only the material to match the attached silver frying pan: polished brushed stainless steel / silver: cool light-grey metal with soft lavender-blue reflections and a few highlight streaks.
Keep the thin inner lip and the same dark plum outline.
The flame icon on the left and the martabak icon on the right are engraved into the silver in a slightly darker grey.
The INSIDE of the capsule stays completely EMPTY and transparent. No text, no numbers, no arrow, no colors inside, no sparkles outside the frame.

Output: landscape (1536x1024), transparent PNG.
```

### `15e_bar_goreng_emas` → `bar_goreng_emas.png`
Referensi (lampirkan): bar_goreng_bingkai.png -> bentuk bar (ukuran & ikon HARUS sama persis),
wajan_emas.png -> buat dulu prompt 15b, lalu lampirkan hasilnya sebagai acuan bahan & warna.
Bar goreng ikut tingkat wajan. Bagian dalam bar harus KOSONG (zona warna dibuat di Unity).
```
Redraw the attached wooden gauge frame with EXACTLY the same capsule shape, proportions, rim thickness, icon positions and canvas placement.
Change only the material to match the attached emas frying pan: warm honey-gold metal with soft cream highlights and a thin engraved line running along the middle of the rim.
Keep the thin inner lip and the same dark plum outline.
The flame icon on the left and the martabak icon on the right are embossed in a deeper bronze-gold.
The INSIDE of the capsule stays completely EMPTY and transparent. No text, no numbers, no arrow, no colors inside, no sparkles outside the frame.

Output: landscape (1536x1024), transparent PNG.
```

## Minigame kocok: hancurkan gumpalan di mangkuk (prototype-2)

Bahan & telur masuk **mangkuk kocok** → gosok gumpalan sampai pecah → ketuk mangkuk = tuang ke kulit → lipat. Gumpalan = gambar isian yang sudah ada (`isian_*.png`, telur `telur_pecah_*_08`). Pengocok, pusaran, `overlay_isian_teraduk` & bintik (hasil tuangan di kulit) dipakai ulang. Baru: 16a efek pecah, 17a mangkuk 4 tahap, 17b aliran tuang (+16b opsional).

### `16a_efek_gumpalan_pecah_4_frame` → `efek_gumpalan_pecah_4_frame.png`
Referensi (lampirkan): overlay_isian_teraduk.png -> warna & tekstur adonan telur,
isian_ayam.png -> contoh gumpalan isian yang dipecah, cipratan_minyak_01.png -> gaya & tata letak frame percikan.
Dipakai di minigame kocok: tiap gumpalan isian di dalam mangkuk kocok digosok pengocok sampai pecah; efek ini diputar sekali saat gumpalan pecah.
Satu efek untuk semua isian (warnanya adonan telur, bukan warna isian).
```
Create ONE square image: a sprite sheet of 4 animation frames in a 2 columns x 2 rows grid of equal cells,
transparent background, no grid lines, no numbers, no text.
It shows ONLY a small cartoon burst of beaten egg batter when a clump of filling gets broken apart by a whisk,
in the same color and texture as the attached egg batter and the same drawing style as the attached oil splash.
Each burst is centered in its cell and spreads to about 70% of the cell width at its widest.
Frame 1 (top-left): a tight round puff of glossy yellow-orange batter with a few tiny bits popping out of the center.
Frame 2: the puff opens into a small splat ring with short droplets and tiny crumbs flying outward.
Frame 3: droplets and crumbs at their widest, thinner and smaller.
Frame 4 (bottom-right): only a few tiny fading droplets and two or three small sparkle dots.
Do NOT draw the whisk, the bowl, the pan or any filling clump itself.
Every frame uses the same center and scale. Order left-to-right, top-to-bottom.

Output: square (1024x1024), transparent PNG.
```

### `16b_opsional_pengocok_berlumur_adonan` → `pengocok_berlumur_adonan.png`
OPSIONAL (bisa dilewati): gambar pengocok yang dipegang selama menggosok gumpalan. Tanpa ini dipakai pengocok.png biasa.
Referensi (lampirkan): pengocok.png -> bentuk, sudut & ukuran HARUS sama persis (cukup ganti sprite di Unity),
overlay_isian_teraduk.png -> warna adonan telur.
```
Redraw the attached wire whisk with EXACTLY the same shape, angle, size, handle and position on the canvas.
Change only this: the lower half of the wire loops is coated with glossy beaten egg batter in the color of the attached batter,
with one small drip hanging from the tip and a few tiny green scallion and meat flecks stuck to the wires.
The handle stays clean. Keep the same outline and soft cozy shading as the reference.
No bowl, no hand, no text, no extra splashes outside the whisk.

Output: same canvas proportion as the reference, transparent PNG.
```

### `17a_mangkuk_adonan_4_tahap` → `mangkuk_adonan_4_tahap.png`
Referensi (lampirkan): wadah_ayam_01.png -> bahan stainless & sudut pandang dari atas (sama dengan wadah bahan di meja),
overlay_isian_teraduk.png -> warna adonan telur teraduk, pengocok.png -> gaya garis.
Mangkuk kocok di meja besar: bahan & telur dimasukkan ke sini, gumpalan digosok pengocok, lalu dituang ke kulit.
Gumpalan isian TIDAK digambar (dipasang terpisah di Unity di atas mangkuk). Di Unity gambar mangkuk diganti sesuai tahap,
jadi mangkuk di keempat frame HARUS sama persis bentuk, ukuran & posisinya — hanya isinya yang berubah.
```
Create ONE square image: a sprite sheet of 4 frames in a 2 columns x 2 rows grid of equal cells,
transparent background, no grid lines, no numbers, no text.
Each cell shows the SAME round stainless steel mixing bowl seen from directly above (top-down, like the attached steel container),
a wide shallow bowl with a thick rolled rim, soft lavender-grey metal reflections and the same outline style as the attached whisk.
The bowl is perfectly centered and fills about 80% of each cell. The bowl must be IDENTICAL in all four cells; only the contents change:
Frame 1 (top-left): empty clean bowl.
Frame 2 (top-right): freshly cracked eggs just poured in: clear glossy egg white with two or three unbroken orange yolks, not mixed.
Frame 3 (bottom-left): half mixed: yolks broken, swirls of yellow and translucent white, a few streaks.
Frame 4 (bottom-right): fully beaten smooth batter in the color of the attached mixture, a soft swirl on the surface and small foam bubbles near the rim.
The liquid fills the inner bowl to about two thirds, sitting inside the rim. No whisk, no filling chunks, no spoon, no hands.

Output: square (1024x1024), transparent PNG.
```

### `17b_aliran_adonan_tuang_4_frame` → `aliran_adonan_tuang_4_frame.png`
Referensi (lampirkan): minyak_menuang_04.png -> gaya & arah aliran tuang yang sudah ada (aliran minyak),
overlay_isian_teraduk.png -> warna & tekstur adonan telur.
Dipakai saat mangkuk dimiringkan (diputar lewat kode) di atas kulit: aliran adonan jatuh dari bibir mangkuk ke kulit.
Mangkuk & kulit TIDAK digambar.
```
Create ONE square image: a sprite sheet of 4 animation frames in a 2 columns x 2 rows grid of equal cells,
transparent background, no grid lines, no numbers, no text.
It shows ONLY a thick stream of beaten egg batter pouring straight down, in the color of the attached batter
and the same drawing style as the attached oil stream. The stream starts at the top center of each cell and falls downward.
Frame 1 (top-left): a short thick blob just leaving the top, about one third of the cell height.
Frame 2: a full stream reaching the bottom of the cell, slightly wavy, with a few tiny green scallion flecks inside.
Frame 3: full stream, a little thinner, a small round splash puddle forming at the bottom.
Frame 4 (bottom-right): the stream thinning and breaking into a few last drops above a wider splash at the bottom.
Every frame uses the same center line and scale. Order left-to-right, top-to-bottom.

Output: square (1024x1024), transparent PNG.
```
