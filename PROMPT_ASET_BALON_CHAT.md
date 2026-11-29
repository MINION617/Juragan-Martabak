# Prompt Aset Balon Chat Pelanggan

Balon tempat pelanggan bicara (teks muncul huruf demi huruf). Bentuk: kotak krem bersudut bulat, garis tepi marun tipis, ekor kecil di bawah. Empat versi dalam satu sheet: ekor kiri-bawah, kanan-bawah, tengah-bawah, dan tanpa ekor (dipakai sesuai posisi pelanggan; badannya sama persis supaya bisa ditukar).

Cara pakai: chat GPT baru (atau lanjutkan chat gaya pelanggan). Tempel prompt + unggah 2 gambar di foldernya: `ui_kertas_dialog.png` (warna kertas) dan `pelanggan_ibu_pedagang_sprite.png` (garis tepi). Jangan unggah screenshot game lain. Hasil simpan sebagai `Assets/temp/balon/balon_chat_sheet.png`; aku yang memotong & memasangnya.

Kalau ukuran badan balon di 4 sel berbeda, minta ulang: "Keep all 4 bubble bodies exactly the same size and position, only change the tail."

## 01_balon_chat

- Ukuran: landscape (1536x1024)
- Unggah: `ui_kertas_dialog.png`, `pelanggan_ibu_pedagang_sprite.png`
- Simpan sebagai: `Assets/temp/balon/balon_chat_sheet.png`

```
I'm making UI for a cozy 2D cooking game about a small Indonesian martabak shop.
Match the attached images exactly in style: warm cream paper color like the attached note, the same thin dark maroon-brown outline
as the attached customer character, flat colors with a very soft paper grain, no gradient, no shadow, no text.

Create ONE landscape image with 4 separate speech bubbles in a 2 columns x 2 rows grid of equal cells, transparent background,
no grid lines, no text, no letters. They are the bubble a customer talks in while standing behind the shop counter.
Every bubble has the SAME body: a wide rounded rectangle (about 3.5 times wider than tall), soft cream fill (#FBF0DC),
a uniform thin dark maroon-brown outline, generously rounded corners, completely empty inside (the game writes the text).
The bodies are exactly the same size and position in their cells; only the small tail changes:
1) tail at the bottom-left corner, a small pointed triangle curving down and slightly left (toward a speaker on the left),
2) tail at the bottom-right corner, pointing down and slightly right (speaker on the right),
3) tail at the bottom center, pointing straight down (speaker below),
4) no tail at all, only the rounded rectangle body.
The tail is part of the same shape: one continuous outline, no line between the tail and the body.
Leave a little empty margin around each bubble inside its cell.

Output: landscape (1536x1024), transparent PNG.
```
