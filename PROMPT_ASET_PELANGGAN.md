# Prompt Aset Pelanggan (bisa bicara)

Tujuan: pelanggan orisinal khas Indonesia dengan gaya gambar seperti GPGP (kartun datar, garis marun tebal, warna pastel kalem, hidung bulat, telinga besar), setengah badan karena kaki tertutup meja. Tiap pelanggan satu sheet **12 frame wajah**: tiap suasana (tenang / senang / kesal) punya mulut tutup, sedikit buka, buka lebar, dan kedip. Frame mulut dipakai bergantian saat pelanggan bicara di balon chat.

**Referensi**: prompt `00` mengunggah 6 acuan gaya umum. Tiap pelanggan punya **2 referensi terpilih** dari `referensi/` yang paling mirip jenis orangnya (sudah disalin ke foldernya). GPT diminta meniru gaya & jenis orangnya, tapi membuat tokoh baru. Tokoh parodi orang terkenal (Einstein, Captain Sparrow), tokoh fantasi, dan Alicante (koki saingan GPGP) tidak dipakai; Pak Kumis memakai maskot dari papan toko di latar game kita sendiri.

Cara pakai: satu chat GPT baru. Tempel `00` + unggah 6 gambarnya, lalu 01, 02, dst. satu per satu + unggah gambar di foldernya. Mulai 02, unggah juga hasil 01 (`pelanggan_ibu_pasar_sheet.png`) supaya gaya & tata letak 12 frame seragam. Tidak harus kedua belasnya; mulai dari 3-4 dulu cukup. Hasil simpan di `Assets/temp/pelanggan/pelanggan_<nama>_sheet.png`; aku yang memotong & memasangnya.

Kalau ukuran/posisi tokoh di sel berbeda, minta ulang: "Keep the character exactly the same size and position in all cells, only change the face."

**12 tokoh yang sudah punya sheet 8 frame** (di `Assets/temp/karakter dan tambahan mekanik/`): tidak perlu dibuat ulang. Pakai `prompt_tambahan_4_frame.txt` di folder tokohnya + unggah sheet 8 frame-nya (sudah disalin ke foldernya); hasilnya 4 frame (senang setengah buka, senang kedip, kesal setengah buka, kesal kedip) yang kugabung jadi 12.

## 00 Gaya (tempel sekali di awal)

Unggah: `Character_Profile_Anne.webp`, `Character_Profile_Bruce.webp`, `Character_Profile_Jack_McIntyre.webp`, `Character_Profile_Jasmine.webp`, `Character_Profile_Firefighter.webp`, `Character_Profile_Lulu.webp`

```
I'm making 2D customer characters for a cozy cooking game about a small Indonesian martabak shop.
The attached images are a STYLE REFERENCE ONLY: copy their drawing style exactly (line weight, colors, shading, proportions, face style,
bust framing) and especially HOW faces and hair are drawn (dot eyes, simple brows, big rounded noses, big round ears, chunky soft hair shapes
with a few strand lines). But each new character must have their own face and hairstyle: do not reproduce any referenced person's
face, hairstyle, clothes or identity. Every character I ask for is new and original.
Art style (follow it exactly for every character):
- flat 2D cartoon with simple cel shading: one base color plus one slightly darker shadow tone, a few soft highlights, subtle paper grain,
- uniform medium-thick dark maroon-brown outlines (#5A2A2A) on every shape, rounded friendly shapes,
- slightly muted, warm pastel colors (dusty pink, sage green, mustard, slate blue, terracotta), no neon, no pure black,
- faces: small dot or short line eyes, simple eyebrows, a big rounded nose, large round ears, small expressive mouth, soft blush on cheeks,
- big head (about 40% of the visible height), slightly squat body,
- straight-on front view, bust portrait from the top of the head down to the waist (a shop counter hides everything below),
- transparent background, no text, no logos, no brand names, no shadow under the character.
All characters must be ORIGINAL: do not copy characters from any existing game, movie or real celebrity.
Reply "OK" and wait; each next message describes one customer.
```

## 01_ibu_pasar

- Ukuran: landscape (1536x1024)
- Unggah: `Character_Profile_Anne.webp`, `Character_Profile_Lulu.webp`
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_ibu_pasar_sheet.png`

```
Create ONE landscape image: a sprite sheet of the SAME character 12 times in a 4 columns x 3 rows grid of equal cells,
transparent background, no grid lines, no text.
The character is a cheerful Indonesian market vendor mother in her 40s with a dusty-pink hijab, a sage green long-sleeve blouse and a woven shopping basket strap on her shoulder.
In EVERY cell the character has exactly the same size, pose, clothes and position (centered, top of the head near the top of the cell,
waist at the bottom edge); ONLY the face changes, so the frames can be swapped to animate talking.
Each row is one mood, with the same 4 faces: mouth closed, mouth slightly open, mouth wide open as if speaking a vowel, eyes closed (blink).
Keep the eyebrows of the mood the same in its 4 frames; only the mouth or eyelids change.
Row 1: calm. Row 2: happy (big smile, cheerful eyes). Row 3: annoyed (frown, angry eyebrows).
Order left-to-right, top-to-bottom.
The other attached images are references picked for this character: a soft, warm, motherly woman with a gentle closed-eye smile and a rounded body shape. They show the art style and a similar kind of person; draw a NEW original person, do not copy any referenced face, hair or outfit exactly.
```

### 01_ibu_pasar: tambahan 4 frame (sheet 8 frame sudah ada)

- Unggah: `pelanggan_ibu_pedagang_sprite.png`
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_ibu_pasar_tambahan.png`

```
The attached sprite sheet shows this exact character in 8 frames (row 1: calm closed / slightly open / wide open / blink,
row 2: happy closed / happy open / annoyed closed / annoyed open).
Create ONE landscape image with the SAME character in a 4 columns x 2 rows grid of equal cells, exactly the same cell size, character size,
pose, clothes, colors and position as the attached sheet. Only the TOP row is used; leave the bottom row completely empty (transparent).
Top row, left to right, only the face changes:
1) happy, mouth slightly open (between the attached happy-closed and happy-open frames),
2) happy, eyes closed (blink) with a closed smile,
3) annoyed, mouth slightly open (between the attached annoyed-closed and annoyed-open frames),
4) annoyed, eyes closed (blink) with a closed frown.
Keep the eyebrows of each mood exactly as in the attached sheet. Transparent background, no grid lines, no text.
```

## 02_mahasiswa

- Ukuran: landscape (1536x1024)
- Unggah: `Character_Profile_Christina_Starfield.webp`, `Character_Profile_Lulu.webp` + `pelanggan_ibu_pasar_sheet.png` (hasil 01, dari `Assets/temp/pelanggan/`)
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_mahasiswa_sheet.png`

```
Create ONE landscape image: a sprite sheet of the SAME character 12 times in a 4 columns x 3 rows grid of equal cells,
transparent background, no grid lines, no text.
The character is a sleepy Indonesian university student with messy black hair, round glasses, a mustard hoodie and a backpack strap.
In EVERY cell the character has exactly the same size, pose, clothes and position (centered, top of the head near the top of the cell,
waist at the bottom edge); ONLY the face changes, so the frames can be swapped to animate talking.
Each row is one mood, with the same 4 faces: mouth closed, mouth slightly open, mouth wide open as if speaking a vowel, eyes closed (blink).
Keep the eyebrows of the mood the same in its 4 frames; only the mouth or eyelids change.
Row 1: calm. Row 2: happy (big smile, cheerful eyes). Row 3: annoyed (frown, angry eyebrows).
Order left-to-right, top-to-bottom.
Use exactly the same art style, outline thickness, proportions, colors and 12-frame layout as the attached sheet of the first character (a different person: do not copy their face, hair or clothes).
The other attached images are references picked for this character: a young person with messy curly hair, and a person wearing glasses with a casual jacket. They show the art style and a similar kind of person; draw a NEW original person, do not copy any referenced face, hair or outfit exactly.
```

### 02_mahasiswa: tambahan 4 frame (sheet 8 frame sudah ada)

- Unggah: `pelanggan_mahasiswa_sprite.png`
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_mahasiswa_tambahan.png`

```
The attached sprite sheet shows this exact character in 8 frames (row 1: calm closed / slightly open / wide open / blink,
row 2: happy closed / happy open / annoyed closed / annoyed open).
Create ONE landscape image with the SAME character in a 4 columns x 2 rows grid of equal cells, exactly the same cell size, character size,
pose, clothes, colors and position as the attached sheet. Only the TOP row is used; leave the bottom row completely empty (transparent).
Top row, left to right, only the face changes:
1) happy, mouth slightly open (between the attached happy-closed and happy-open frames),
2) happy, eyes closed (blink) with a closed smile,
3) annoyed, mouth slightly open (between the attached annoyed-closed and annoyed-open frames),
4) annoyed, eyes closed (blink) with a closed frown.
Keep the eyebrows of each mood exactly as in the attached sheet. Transparent background, no grid lines, no text.
```

## 03_bapak_ojek

- Ukuran: landscape (1536x1024)
- Unggah: `Character_Profile_Jamison.webp`, `Character_Profile_Bruce.webp` + `pelanggan_ibu_pasar_sheet.png` (hasil 01, dari `Assets/temp/pelanggan/`)
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_bapak_ojek_sheet.png`

```
Create ONE landscape image: a sprite sheet of the SAME character 12 times in a 4 columns x 3 rows grid of equal cells,
transparent background, no grid lines, no text.
The character is a friendly Indonesian motorbike taxi driver in his 30s with a thin mustache, a plain green riding jacket with no logo and an open-face helmet pushed up on his head.
In EVERY cell the character has exactly the same size, pose, clothes and position (centered, top of the head near the top of the cell,
waist at the bottom edge); ONLY the face changes, so the frames can be swapped to animate talking.
Each row is one mood, with the same 4 faces: mouth closed, mouth slightly open, mouth wide open as if speaking a vowel, eyes closed (blink).
Keep the eyebrows of the mood the same in its 4 frames; only the mouth or eyelids change.
Row 1: calm. Row 2: happy (big smile, cheerful eyes). Row 3: annoyed (frown, angry eyebrows).
Order left-to-right, top-to-bottom.
Use exactly the same art style, outline thickness, proportions, colors and 12-frame layout as the attached sheet of the first character (a different person: do not copy their face, hair or clothes).
The other attached images are references picked for this character: a relaxed working man with a cap and a jacket, and a man with a neat mustache. They show the art style and a similar kind of person; draw a NEW original person, do not copy any referenced face, hair or outfit exactly.
```

### 03_bapak_ojek: tambahan 4 frame (sheet 8 frame sudah ada)

- Unggah: `pelanggan_ojek_sprite.png`
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_bapak_ojek_tambahan.png`

```
The attached sprite sheet shows this exact character in 8 frames (row 1: calm closed / slightly open / wide open / blink,
row 2: happy closed / happy open / annoyed closed / annoyed open).
Create ONE landscape image with the SAME character in a 4 columns x 2 rows grid of equal cells, exactly the same cell size, character size,
pose, clothes, colors and position as the attached sheet. Only the TOP row is used; leave the bottom row completely empty (transparent).
Top row, left to right, only the face changes:
1) happy, mouth slightly open (between the attached happy-closed and happy-open frames),
2) happy, eyes closed (blink) with a closed smile,
3) annoyed, mouth slightly open (between the attached annoyed-closed and annoyed-open frames),
4) annoyed, eyes closed (blink) with a closed frown.
Keep the eyebrows of each mood exactly as in the attached sheet. Transparent background, no grid lines, no text.
```

## 04_anak_sd

- Ukuran: landscape (1536x1024)
- Unggah: `Character_Profile_Allie_2.webp`, `Character_Profile_Lacey.webp` + `pelanggan_ibu_pasar_sheet.png` (hasil 01, dari `Assets/temp/pelanggan/`)
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_anak_sd_sheet.png`

```
Create ONE landscape image: a sprite sheet of the SAME character 12 times in a 4 columns x 3 rows grid of equal cells,
transparent background, no grid lines, no text.
The character is a small Indonesian elementary school girl with two braids, a white school shirt with a red tie, proudly holding up a paper money note.
In EVERY cell the character has exactly the same size, pose, clothes and position (centered, top of the head near the top of the cell,
waist at the bottom edge); ONLY the face changes, so the frames can be swapped to animate talking.
Each row is one mood, with the same 4 faces: mouth closed, mouth slightly open, mouth wide open as if speaking a vowel, eyes closed (blink).
Keep the eyebrows of the mood the same in its 4 frames; only the mouth or eyelids change.
Row 1: calm. Row 2: happy (big smile, cheerful eyes). Row 3: annoyed (frown, angry eyebrows).
Order left-to-right, top-to-bottom.
Use exactly the same art style, outline thickness, proportions, colors and 12-frame layout as the attached sheet of the first character (a different person: do not copy their face, hair or clothes).
The other attached images are references picked for this character: a small energetic girl with hands on hips, and a child happily holding up paper money. They show the art style and a similar kind of person; draw a NEW original person, do not copy any referenced face, hair or outfit exactly.
```

### 04_anak_sd: tambahan 4 frame (sheet 8 frame sudah ada)

- Unggah: `pelanggan_anak_sd_sprite.png`
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_anak_sd_tambahan.png`

```
The attached sprite sheet shows this exact character in 8 frames (row 1: calm closed / slightly open / wide open / blink,
row 2: happy closed / happy open / annoyed closed / annoyed open).
Create ONE landscape image with the SAME character in a 4 columns x 2 rows grid of equal cells, exactly the same cell size, character size,
pose, clothes, colors and position as the attached sheet. Only the TOP row is used; leave the bottom row completely empty (transparent).
Top row, left to right, only the face changes:
1) happy, mouth slightly open (between the attached happy-closed and happy-open frames),
2) happy, eyes closed (blink) with a closed smile,
3) annoyed, mouth slightly open (between the attached annoyed-closed and annoyed-open frames),
4) annoyed, eyes closed (blink) with a closed frown.
Keep the eyebrows of each mood exactly as in the attached sheet. Transparent background, no grid lines, no text.
```

## 05_pegawai_kantor

- Ukuran: landscape (1536x1024)
- Unggah: `Character_Profile_Jack_McIntyre.webp`, `Character_Profile_Bruce.webp` + `pelanggan_ibu_pasar_sheet.png` (hasil 01, dari `Assets/temp/pelanggan/`)
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_pegawai_kantor_sheet.png`

```
Create ONE landscape image: a sprite sheet of the SAME character 12 times in a 4 columns x 3 rows grid of equal cells,
transparent background, no grid lines, no text.
The character is a tired young Indonesian office worker with neat side-parted hair, a light blue shirt, a loosened maroon tie and an ID lanyard.
In EVERY cell the character has exactly the same size, pose, clothes and position (centered, top of the head near the top of the cell,
waist at the bottom edge); ONLY the face changes, so the frames can be swapped to animate talking.
Each row is one mood, with the same 4 faces: mouth closed, mouth slightly open, mouth wide open as if speaking a vowel, eyes closed (blink).
Keep the eyebrows of the mood the same in its 4 frames; only the mouth or eyelids change.
Row 1: calm. Row 2: happy (big smile, cheerful eyes). Row 3: annoyed (frown, angry eyebrows).
Order left-to-right, top-to-bottom.
Use exactly the same art style, outline thickness, proportions, colors and 12-frame layout as the attached sheet of the first character (a different person: do not copy their face, hair or clothes).
The other attached images are references picked for this character: tidy office men with collared shirts and ties. They show the art style and a similar kind of person; draw a NEW original person, do not copy any referenced face, hair or outfit exactly.
```

### 05_pegawai_kantor: tambahan 4 frame (sheet 8 frame sudah ada)

- Unggah: `pelanggan_pegawai_kantor_sprite.png`
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_pegawai_kantor_tambahan.png`

```
The attached sprite sheet shows this exact character in 8 frames (row 1: calm closed / slightly open / wide open / blink,
row 2: happy closed / happy open / annoyed closed / annoyed open).
Create ONE landscape image with the SAME character in a 4 columns x 2 rows grid of equal cells, exactly the same cell size, character size,
pose, clothes, colors and position as the attached sheet. Only the TOP row is used; leave the bottom row completely empty (transparent).
Top row, left to right, only the face changes:
1) happy, mouth slightly open (between the attached happy-closed and happy-open frames),
2) happy, eyes closed (blink) with a closed smile,
3) annoyed, mouth slightly open (between the attached annoyed-closed and annoyed-open frames),
4) annoyed, eyes closed (blink) with a closed frown.
Keep the eyebrows of each mood exactly as in the attached sheet. Transparent background, no grid lines, no text.
```

## 06_nenek

- Ukuran: landscape (1536x1024)
- Unggah: `Character_Profile_Anne.webp`, `Character_Profile_Angelica_B_chamel.webp` + `pelanggan_ibu_pasar_sheet.png` (hasil 01, dari `Assets/temp/pelanggan/`)
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_nenek_sheet.png`

```
Create ONE landscape image: a sprite sheet of the SAME character 12 times in a 4 columns x 3 rows grid of equal cells,
transparent background, no grid lines, no text.
The character is a sweet Indonesian grandmother with grey hair in a bun, round spectacles, a brown batik blouse and a small cream cardigan.
In EVERY cell the character has exactly the same size, pose, clothes and position (centered, top of the head near the top of the cell,
waist at the bottom edge); ONLY the face changes, so the frames can be swapped to animate talking.
Each row is one mood, with the same 4 faces: mouth closed, mouth slightly open, mouth wide open as if speaking a vowel, eyes closed (blink).
Keep the eyebrows of the mood the same in its 4 frames; only the mouth or eyelids change.
Row 1: calm. Row 2: happy (big smile, cheerful eyes). Row 3: annoyed (frown, angry eyebrows).
Order left-to-right, top-to-bottom.
Use exactly the same art style, outline thickness, proportions, colors and 12-frame layout as the attached sheet of the first character (a different person: do not copy their face, hair or clothes).
The other attached images are references picked for this character: a gentle soft woman, and a woman wearing glasses with a neat blouse (make this one clearly elderly: grey hair, soft wrinkles). They show the art style and a similar kind of person; draw a NEW original person, do not copy any referenced face, hair or outfit exactly.
```

### 06_nenek: tambahan 4 frame (sheet 8 frame sudah ada)

- Unggah: `pelanggan_nenek_sprite.png`
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_nenek_tambahan.png`

```
The attached sprite sheet shows this exact character in 8 frames (row 1: calm closed / slightly open / wide open / blink,
row 2: happy closed / happy open / annoyed closed / annoyed open).
Create ONE landscape image with the SAME character in a 4 columns x 2 rows grid of equal cells, exactly the same cell size, character size,
pose, clothes, colors and position as the attached sheet. Only the TOP row is used; leave the bottom row completely empty (transparent).
Top row, left to right, only the face changes:
1) happy, mouth slightly open (between the attached happy-closed and happy-open frames),
2) happy, eyes closed (blink) with a closed smile,
3) annoyed, mouth slightly open (between the attached annoyed-closed and annoyed-open frames),
4) annoyed, eyes closed (blink) with a closed frown.
Keep the eyebrows of each mood exactly as in the attached sheet. Transparent background, no grid lines, no text.
```

## 07_petani

- Ukuran: landscape (1536x1024)
- Unggah: `Character_Profile_Jack_O'Lanter.webp`, `Character_Profile_Veggie_Man.webp` + `pelanggan_ibu_pasar_sheet.png` (hasil 01, dari `Assets/temp/pelanggan/`)
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_petani_sheet.png`

```
Create ONE landscape image: a sprite sheet of the SAME character 12 times in a 4 columns x 3 rows grid of equal cells,
transparent background, no grid lines, no text.
The character is a sun-tanned Indonesian farmer in his 50s with a wide conical bamboo hat (caping), a faded checked shirt and a towel around his neck.
In EVERY cell the character has exactly the same size, pose, clothes and position (centered, top of the head near the top of the cell,
waist at the bottom edge); ONLY the face changes, so the frames can be swapped to animate talking.
Each row is one mood, with the same 4 faces: mouth closed, mouth slightly open, mouth wide open as if speaking a vowel, eyes closed (blink).
Keep the eyebrows of the mood the same in its 4 frames; only the mouth or eyelids change.
Row 1: calm. Row 2: happy (big smile, cheerful eyes). Row 3: annoyed (frown, angry eyebrows).
Order left-to-right, top-to-bottom.
Use exactly the same art style, outline thickness, proportions, colors and 12-frame layout as the attached sheet of the first character (a different person: do not copy their face, hair or clothes).
The other attached images are references picked for this character: a rural farmer with a wide hat and a checked shirt, and an older tanned man. They show the art style and a similar kind of person; draw a NEW original person, do not copy any referenced face, hair or outfit exactly.
```

### 07_petani: tambahan 4 frame (sheet 8 frame sudah ada)

- Unggah: `pelanggan_petani_sprite.png`
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_petani_tambahan.png`

```
The attached sprite sheet shows this exact character in 8 frames (row 1: calm closed / slightly open / wide open / blink,
row 2: happy closed / happy open / annoyed closed / annoyed open).
Create ONE landscape image with the SAME character in a 4 columns x 2 rows grid of equal cells, exactly the same cell size, character size,
pose, clothes, colors and position as the attached sheet. Only the TOP row is used; leave the bottom row completely empty (transparent).
Top row, left to right, only the face changes:
1) happy, mouth slightly open (between the attached happy-closed and happy-open frames),
2) happy, eyes closed (blink) with a closed smile,
3) annoyed, mouth slightly open (between the attached annoyed-closed and annoyed-open frames),
4) annoyed, eyes closed (blink) with a closed frown.
Keep the eyebrows of each mood exactly as in the attached sheet. Transparent background, no grid lines, no text.
```

## 08_damkar

- Ukuran: landscape (1536x1024)
- Unggah: `Character_Profile_Firefighter.webp`, `Character_Profile_Jamison.webp` + `pelanggan_ibu_pasar_sheet.png` (hasil 01, dari `Assets/temp/pelanggan/`)
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_damkar_sheet.png`

```
Create ONE landscape image: a sprite sheet of the SAME character 12 times in a 4 columns x 3 rows grid of equal cells,
transparent background, no grid lines, no text.
The character is a strong Indonesian firefighter with a short beard, an orange fire-resistant jacket with reflective stripes and a red helmet.
In EVERY cell the character has exactly the same size, pose, clothes and position (centered, top of the head near the top of the cell,
waist at the bottom edge); ONLY the face changes, so the frames can be swapped to animate talking.
Each row is one mood, with the same 4 faces: mouth closed, mouth slightly open, mouth wide open as if speaking a vowel, eyes closed (blink).
Keep the eyebrows of the mood the same in its 4 frames; only the mouth or eyelids change.
Row 1: calm. Row 2: happy (big smile, cheerful eyes). Row 3: annoyed (frown, angry eyebrows).
Order left-to-right, top-to-bottom.
Use exactly the same art style, outline thickness, proportions, colors and 12-frame layout as the attached sheet of the first character (a different person: do not copy their face, hair or clothes).
The other attached images are references picked for this character: a firefighter in an orange striped jacket, and a broad bearded man. They show the art style and a similar kind of person; draw a NEW original person, do not copy any referenced face, hair or outfit exactly.
```

### 08_damkar: tambahan 4 frame (sheet 8 frame sudah ada)

- Unggah: `pelanggan_damkar_sprite.png`
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_damkar_tambahan.png`

```
The attached sprite sheet shows this exact character in 8 frames (row 1: calm closed / slightly open / wide open / blink,
row 2: happy closed / happy open / annoyed closed / annoyed open).
Create ONE landscape image with the SAME character in a 4 columns x 2 rows grid of equal cells, exactly the same cell size, character size,
pose, clothes, colors and position as the attached sheet. Only the TOP row is used; leave the bottom row completely empty (transparent).
Top row, left to right, only the face changes:
1) happy, mouth slightly open (between the attached happy-closed and happy-open frames),
2) happy, eyes closed (blink) with a closed smile,
3) annoyed, mouth slightly open (between the attached annoyed-closed and annoyed-open frames),
4) annoyed, eyes closed (blink) with a closed frown.
Keep the eyebrows of each mood exactly as in the attached sheet. Transparent background, no grid lines, no text.
```

## 09_satpam

- Ukuran: landscape (1536x1024)
- Unggah: `Character_Profile_Bruce.webp`, `Character_Profile_Jack_McIntyre.webp` + `pelanggan_ibu_pasar_sheet.png` (hasil 01, dari `Assets/temp/pelanggan/`)
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_satpam_sheet.png`

```
Create ONE landscape image: a sprite sheet of the SAME character 12 times in a 4 columns x 3 rows grid of equal cells,
transparent background, no grid lines, no text.
The character is a stern but kind Indonesian security guard with a thick mustache, a light blue uniform shirt with a plain badge and a black cap.
In EVERY cell the character has exactly the same size, pose, clothes and position (centered, top of the head near the top of the cell,
waist at the bottom edge); ONLY the face changes, so the frames can be swapped to animate talking.
Each row is one mood, with the same 4 faces: mouth closed, mouth slightly open, mouth wide open as if speaking a vowel, eyes closed (blink).
Keep the eyebrows of the mood the same in its 4 frames; only the mouth or eyelids change.
Row 1: calm. Row 2: happy (big smile, cheerful eyes). Row 3: annoyed (frown, angry eyebrows).
Order left-to-right, top-to-bottom.
Use exactly the same art style, outline thickness, proportions, colors and 12-frame layout as the attached sheet of the first character (a different person: do not copy their face, hair or clothes).
The other attached images are references picked for this character: a mustached man with a serious face, and a man in a neat uniform-like outfit. They show the art style and a similar kind of person; draw a NEW original person, do not copy any referenced face, hair or outfit exactly.
```

### 09_satpam: tambahan 4 frame (sheet 8 frame sudah ada)

- Unggah: `pelanggan_satpam_sprite.png`
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_satpam_tambahan.png`

```
The attached sprite sheet shows this exact character in 8 frames (row 1: calm closed / slightly open / wide open / blink,
row 2: happy closed / happy open / annoyed closed / annoyed open).
Create ONE landscape image with the SAME character in a 4 columns x 2 rows grid of equal cells, exactly the same cell size, character size,
pose, clothes, colors and position as the attached sheet. Only the TOP row is used; leave the bottom row completely empty (transparent).
Top row, left to right, only the face changes:
1) happy, mouth slightly open (between the attached happy-closed and happy-open frames),
2) happy, eyes closed (blink) with a closed smile,
3) annoyed, mouth slightly open (between the attached annoyed-closed and annoyed-open frames),
4) annoyed, eyes closed (blink) with a closed frown.
Keep the eyebrows of each mood exactly as in the attached sheet. Transparent background, no grid lines, no text.
```

## 10_pak_rt

- Ukuran: landscape (1536x1024)
- Unggah: `Character_Profile_Veggie_Man.webp`, `Character_Profile_Che_Monterey.webp` + `pelanggan_ibu_pasar_sheet.png` (hasil 01, dari `Assets/temp/pelanggan/`)
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_pak_rt_sheet.png`

```
Create ONE landscape image: a sprite sheet of the SAME character 12 times in a 4 columns x 3 rows grid of equal cells,
transparent background, no grid lines, no text.
The character is a respected Indonesian neighborhood head in his 50s wearing a black peci cap, a brown batik shirt and a sarong over his shoulder.
In EVERY cell the character has exactly the same size, pose, clothes and position (centered, top of the head near the top of the cell,
waist at the bottom edge); ONLY the face changes, so the frames can be swapped to animate talking.
Each row is one mood, with the same 4 faces: mouth closed, mouth slightly open, mouth wide open as if speaking a vowel, eyes closed (blink).
Keep the eyebrows of the mood the same in its 4 frames; only the mouth or eyelids change.
Row 1: calm. Row 2: happy (big smile, cheerful eyes). Row 3: annoyed (frown, angry eyebrows).
Order left-to-right, top-to-bottom.
Use exactly the same art style, outline thickness, proportions, colors and 12-frame layout as the attached sheet of the first character (a different person: do not copy their face, hair or clothes).
The other attached images are references picked for this character: an older man with a mustache, and a man in a loose patterned shirt (use a batik pattern instead). They show the art style and a similar kind of person; draw a NEW original person, do not copy any referenced face, hair or outfit exactly.
```

### 10_pak_rt: tambahan 4 frame (sheet 8 frame sudah ada)

- Unggah: `pelanggan_pak_rt_sprite.png`
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_pak_rt_tambahan.png`

```
The attached sprite sheet shows this exact character in 8 frames (row 1: calm closed / slightly open / wide open / blink,
row 2: happy closed / happy open / annoyed closed / annoyed open).
Create ONE landscape image with the SAME character in a 4 columns x 2 rows grid of equal cells, exactly the same cell size, character size,
pose, clothes, colors and position as the attached sheet. Only the TOP row is used; leave the bottom row completely empty (transparent).
Top row, left to right, only the face changes:
1) happy, mouth slightly open (between the attached happy-closed and happy-open frames),
2) happy, eyes closed (blink) with a closed smile,
3) annoyed, mouth slightly open (between the attached annoyed-closed and annoyed-open frames),
4) annoyed, eyes closed (blink) with a closed frown.
Keep the eyebrows of each mood exactly as in the attached sheet. Transparent background, no grid lines, no text.
```

## 11_musisi_jalanan

- Ukuran: landscape (1536x1024)
- Unggah: `Character_Profile_Brodie_Utah.webp`, `Character_Profile_Jade_Wheaten.webp` + `pelanggan_ibu_pasar_sheet.png` (hasil 01, dari `Assets/temp/pelanggan/`)
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_musisi_jalanan_sheet.png`

```
Create ONE landscape image: a sprite sheet of the SAME character 12 times in a 4 columns x 3 rows grid of equal cells,
transparent background, no grid lines, no text.
The character is a cheerful Indonesian street musician with long wavy hair tied back, a faded striped t-shirt and a small ukulele held in front of the chest.
In EVERY cell the character has exactly the same size, pose, clothes and position (centered, top of the head near the top of the cell,
waist at the bottom edge); ONLY the face changes, so the frames can be swapped to animate talking.
Each row is one mood, with the same 4 faces: mouth closed, mouth slightly open, mouth wide open as if speaking a vowel, eyes closed (blink).
Keep the eyebrows of the mood the same in its 4 frames; only the mouth or eyelids change.
Row 1: calm. Row 2: happy (big smile, cheerful eyes). Row 3: annoyed (frown, angry eyebrows).
Order left-to-right, top-to-bottom.
Use exactly the same art style, outline thickness, proportions, colors and 12-frame layout as the attached sheet of the first character (a different person: do not copy their face, hair or clothes).
The other attached images are references picked for this character: a man with long wavy hair, and a person holding a music instrument item. They show the art style and a similar kind of person; draw a NEW original person, do not copy any referenced face, hair or outfit exactly.
```

### 11_musisi_jalanan: tambahan 4 frame (sheet 8 frame sudah ada)

- Unggah: `pelanggan_musisi_jalanan_sprite.png`
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_musisi_jalanan_tambahan.png`

```
The attached sprite sheet shows this exact character in 8 frames (row 1: calm closed / slightly open / wide open / blink,
row 2: happy closed / happy open / annoyed closed / annoyed open).
Create ONE landscape image with the SAME character in a 4 columns x 2 rows grid of equal cells, exactly the same cell size, character size,
pose, clothes, colors and position as the attached sheet. Only the TOP row is used; leave the bottom row completely empty (transparent).
Top row, left to right, only the face changes:
1) happy, mouth slightly open (between the attached happy-closed and happy-open frames),
2) happy, eyes closed (blink) with a closed smile,
3) annoyed, mouth slightly open (between the attached annoyed-closed and annoyed-open frames),
4) annoyed, eyes closed (blink) with a closed frown.
Keep the eyebrows of each mood exactly as in the attached sheet. Transparent background, no grid lines, no text.
```

## 12_pak_kumis

- Ukuran: landscape (1536x1024)
- Unggah: `pak_kumis_maskot.png`, `Character_Profile_Bruce.webp` + `pelanggan_ibu_pasar_sheet.png` (hasil 01, dari `Assets/temp/pelanggan/`)
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_pak_kumis_sheet.png`

```
Create ONE landscape image: a sprite sheet of the SAME character 12 times in a 4 columns x 3 rows grid of equal cells,
transparent background, no grid lines, no text.
The character is the rival martabak seller "Pak Kumis": a grumpy chubby Indonesian chef in his 50s with a huge curled black mustache, bushy eyebrows, a white chef hat and a white chef coat (he secretly buys martabak from the player).
In EVERY cell the character has exactly the same size, pose, clothes and position (centered, top of the head near the top of the cell,
waist at the bottom edge); ONLY the face changes, so the frames can be swapped to animate talking.
Each row is one mood, with the same 4 faces: mouth closed, mouth slightly open, mouth wide open as if speaking a vowel, eyes closed (blink).
Keep the eyebrows of the mood the same in its 4 frames; only the mouth or eyelids change.
Row 1: calm. Row 2: happy (big smile, cheerful eyes). Row 3: annoyed (frown, angry eyebrows).
Order left-to-right, top-to-bottom.
Use exactly the same art style, outline thickness, proportions, colors and 12-frame layout as the attached sheet of the first character (a different person: do not copy their face, hair or clothes).
The attached mascot image is OUR OWN character Pak Kumis from this game: match his face exactly (huge curled black mustache, angry bushy brows, round face, chef hat). The other attached person only shows the art style and a mustached body; do not copy that person.
```

### 12_pak_kumis: tambahan 4 frame (sheet 8 frame sudah ada)

- Unggah: `pelanggan_pak_kumis_sprite.png`
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_pak_kumis_tambahan.png`

```
The attached sprite sheet shows this exact character in 8 frames (row 1: calm closed / slightly open / wide open / blink,
row 2: happy closed / happy open / annoyed closed / annoyed open).
Create ONE landscape image with the SAME character in a 4 columns x 2 rows grid of equal cells, exactly the same cell size, character size,
pose, clothes, colors and position as the attached sheet. Only the TOP row is used; leave the bottom row completely empty (transparent).
Top row, left to right, only the face changes:
1) happy, mouth slightly open (between the attached happy-closed and happy-open frames),
2) happy, eyes closed (blink) with a closed smile,
3) annoyed, mouth slightly open (between the attached annoyed-closed and annoyed-open frames),
4) annoyed, eyes closed (blink) with a closed frown.
Keep the eyebrows of each mood exactly as in the attached sheet. Transparent background, no grid lines, no text.
```

## 13_remaja_belanja (gaya anime, pelanggan spesial)

Beda dari pelanggan lain: digambar **gaya anime** (permintaan user), jadi **jangan** dipakai di chat GPT yang sudah ditempeli prompt `00` gaya kartun. Buka chat GPT **baru**, tempel prompt di bawah saja.

- Ukuran: landscape (1536x1024)
- Unggah: **tidak ada**. Jangan unggah gambar contoh anime dari game lain, supaya GPT tidak menyalin tokohnya; deskripsi di prompt sudah cukup.
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_remaja_belanja_sheet.png`
- Kalau ukuran/posisi tokoh di sel berbeda, minta ulang: "Keep the character exactly the same size and position in all cells, only change the face."

```
Create ONE landscape image: a sprite sheet of the SAME character 12 times in a 4 columns x 3 rows grid of equal cells,
transparent background, no grid lines, no text.
Art style: polished modern anime / visual-novel illustration: clean thin dark-brown line art, soft cel shading with gentle gradients,
glossy hair highlights, big expressive eyes with shiny highlights, rosy blush, warm bright colors, a soft pastel glow. Not chibi:
natural teen proportions, head about 30% of the visible height.
The character is an ORIGINAL cheerful Indonesian teenage girl (about 16) who just came back from shopping and stops by a martabak stall:
shoulder-length dark brown hair with soft auburn highlights and a side-swept fringe, a mustard-yellow polka-dot bandana headband tied
in a small bow on top, warm tan skin, an oversized sage-green T-shirt with a small cute martabak doodle on the chest, a thin denim
jacket tied around her shoulders, and two brown paper shopping bags hanging from her left shoulder by their rope handles.
Do not copy any existing game, anime or celebrity character; she is a new original person.
Straight-on front view, bust portrait from the top of the head down to the waist (a shop counter hides everything below), hands not
visible or resting low at the bottom edge.
In EVERY cell the character has exactly the same size, pose, clothes and position (centered, top of the head near the top of the cell,
waist at the bottom edge); ONLY the face changes, so the frames can be swapped to animate talking.
Each row is one mood, with the same 4 faces: mouth closed, mouth slightly open, mouth wide open as if speaking a vowel, eyes closed (blink).
Keep the eyebrows of the mood the same in its 4 frames; only the mouth or eyelids change.
Row 1: calm (soft friendly smile). Row 2: happy (big open-mouthed grin, sparkling eyes). Row 3: annoyed (pouting frown, angry eyebrows).
Order left-to-right, top-to-bottom. No background, no text, no logos, no brand names, no shadow under the character.
```

## 14_mbak_pita (gaya anime glossy "ilustrasi AI", pelanggan spesial)

Gaya mengkilap khas gambar AI anime (rambut & kulit berkilau, mata besar detail, cahaya lembut). Tokoh orisinal: perempuan dewasa (±20 tahun, mahasiswi), berpakaian sopan sehari-hari. Chat GPT **baru**, tanpa prompt `00`, tanpa unggah gambar contoh.

- Ukuran: landscape (1536x1024)
- Simpan sebagai: `Assets/temp/pelanggan/pelanggan_mbak_pita_sheet.png`

```
Create ONE landscape image: a sprite sheet of the SAME character 12 times in a 4 columns x 3 rows grid of equal cells,
transparent background, no grid lines, no text.
Art style: glossy high-detail anime illustration: very smooth soft gradients, strong glossy specular highlights on the hair, soft skin
shading with a subtle shine, large detailed eyes with layered irises and multiple catchlights, long eyelashes, light peach blush,
soft warm rim light, clean thin line art. Semi-realistic adult proportions (not chibi, not childlike).
The character is an ORIGINAL friendly Indonesian university student, a young adult woman about 20 years old: long wavy ash-blonde hair
with straight-cut bangs, light blue eyes, a large dark-red ribbon bow with thin gold trim on the back of her head, a modest cream knit
cardigan buttoned over a dark-red high-collar blouse, a small tote bag strap on one shoulder. Fully and modestly dressed.
Do not copy any existing game, anime or celebrity character; she is a new original person.
Straight-on front view, bust portrait from the top of the head down to the waist (a shop counter hides everything below), hands not visible.
In EVERY cell the character has exactly the same size, pose, clothes and position (centered, top of the head near the top of the cell,
waist at the bottom edge); ONLY the face changes, so the frames can be swapped to animate talking.
Each row is one mood, with the same 4 faces: mouth closed, mouth slightly open, mouth wide open as if speaking a vowel, eyes closed (blink).
Keep the eyebrows of the mood the same in its 4 frames; only the mouth or eyelids change.
Row 1: calm (gentle closed-mouth smile). Row 2: happy (bright open smile). Row 3: annoyed (pout, frowning eyebrows).
Order left-to-right, top-to-bottom. No background, no text, no watermark, no logos, no shadow under the character.
```

### 14_mbak_pita: versi Stable Diffusion (alternatif tanpa GPT)

Buat **satu** gambar dasar dulu (bukan sheet), lalu frame wajah lain dibuat dengan **inpainting** hanya di area mulut / mata, supaya badan & rambut identik di semua frame.

- Positive: `masterpiece, best quality, 1girl, solo, adult woman, 20 years old, upper body, front view, looking at viewer, long wavy ash blonde hair, blunt bangs, light blue eyes, dark red hair ribbon with gold trim, cream knit cardigan, dark red high collar blouse, tote bag strap, gentle smile, glossy hair, shiny skin, detailed eyes, soft lighting, rim light, simple white background`
- Negative: `nsfw, cleavage, bare shoulders, child, loli, lowres, bad anatomy, bad hands, extra fingers, text, watermark, signature, logo, cropped head`
- Inpaint per frame (denoise ±0.5, masker hanya mulut/mata): `mouth slightly open` / `open mouth, talking` / `closed eyes` / `grin, happy` / `pout, frown, angry eyebrows`.
- Latar putih dihapus jadi transparan (mis. rembg / remove.bg) sebelum disimpan.

## Templat pelanggan anime (untuk tokoh berikutnya, gaya seperti Dinda)

Salin prompt di bawah, ganti **hanya** bagian `[DESKRIPSI TOKOH]`. Dibanding prompt 13, ada tambahan dari pengalaman sheet Dinda:
- Dreamina memotong baris 1–2 di dada dan baris 3 sampai pinggang, jadi kini ditegaskan semua sel sampai pinggang dengan ukuran sama.
- Minta latar transparan langsung (lebih bersih daripada latar putih). Watermark & garis tepi putih tetap kubersihkan saat memotong.
- Satu tokoh per chat baru, tanpa unggah gambar dari game/AI lain.
- Simpan sebagai `Assets/temp/pelanggan/pelanggan_<nama>_sheet.png`, lalu bilang ke aku; aku yang memotong & memasang.

```
Create ONE landscape image (1536x1024 or 1792x1344): a character expression sheet of the SAME character 12 times in a 4 columns x 3 rows
grid of EQUAL cells, transparent background, no grid lines, no text, no watermark.
Art style: polished modern anime / visual-novel illustration: clean thin dark-brown line art, soft cel shading with gentle gradients,
glossy hair highlights, big expressive eyes with shiny highlights, rosy blush, warm bright colors. Not chibi: natural proportions,
head about 30% of the visible height.
The character is an ORIGINAL [DESKRIPSI TOKOH: umur, pekerjaan/peran, rambut, wajah, warna kulit, pakaian, 1 benda khas].
Do not copy any existing game, anime or celebrity character; this is a new original person. Fully and modestly dressed.
Straight-on front view, bust portrait from the top of the head down to the WAIST in EVERY cell (all 12 cells show exactly the same
amount of body, down to the waist; a shop counter hides everything below), hands not visible.
Leave a small empty margin above the head in every cell; nothing may overlap into the neighbouring cell.
In EVERY cell the character has exactly the same size, pose, clothes and position; ONLY the face changes, so the frames can be swapped
to animate talking.
Each row is one mood, with the same 4 faces: mouth closed, mouth slightly open, mouth wide open as if speaking a vowel, eyes closed (blink).
Keep the eyebrows of the mood the same in its 4 frames; only the mouth or eyelids change.
Row 1: calm (soft friendly smile). Row 2: happy (big open smile, sparkling eyes). Row 3: annoyed (frown, angry eyebrows).
Order left-to-right, top-to-bottom. No background, no shadow under the character.
```

Contoh isi `[DESKRIPSI TOKOH]`:
- `friendly Indonesian street-food delivery courier in his 20s, short spiky black hair, light brown skin, an orange cap worn backwards, a plain teal jacket with no logo, a small delivery bag strap on one shoulder`
- `gentle Indonesian grandmother in her 70s, grey hair in a low bun, warm brown skin, round glasses, a batik-patterned blouse in soft green, a small woven handbag`
