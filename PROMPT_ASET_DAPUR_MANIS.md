# Prompt Aset — Dapur Manis (mentega + lipat + gula)

Prompt lengkap & gambar referensi ada di `PromptGPT/DapurManis/<NN_nama>/`. Chat GPT baru diawali `00_gaya_tempel_sekali_di_awal`.
Hasil ditaruh di `Assets/temp/dapurManis/`, lalu dipindah ke `Assets/Art/Gameplay/DapurManis/` (folder ini masuk menu Atur Impor Aset UI).

| No | File hasil | Dipakai untuk |
|----|------------|---------------|
| 01 | `mentega.png` | Wadah mentega di meja (`WadahTopping` jenis Mentega) |
| 02 | `kuas_mentega.png` | Ikon kursor saat mengoles mentega (`spriteIkonKursor`) |
| 03 | `martabak_manis_terlipat.png` | `ToppingPrepManager.spriteKulitLipat` — punggung martabak setelah dilipat; kanvas 514×400 sama dengan `martabak_a_matang.png`, setengah lingkaran di belahan bawah |
| 04 | `toples_gula.png` | Toples gula di samping kompor (`TaburGulaController`, objek `toples gula`); sementara memakai `toples_kosong.png` + isi putih |

Tanpa gambar 03, punggung lipatan memakai belahan atas gambar martabak yang digelapkan (sudah jalan).
