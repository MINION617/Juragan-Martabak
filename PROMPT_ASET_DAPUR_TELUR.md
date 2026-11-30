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
