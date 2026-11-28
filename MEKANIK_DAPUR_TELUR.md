# Mekanik Dapur Martabak Telur

Rancangan untuk scene `DapurTelur`. Sumber: GDD (alur kulit → isian → lipat → goreng → potong → kemas) + keputusan di chat.

---

## 1. Stasiun (kiri → kanan, disusun user di scene; jangan dipindah)

| Stasiun | Letak di scene | Isi |
|---|---|---|
| Sampah kiri | `TempatSampah2` | buang martabak gagal |
| Buat martabak | `MejaBesar` | baki adonan (kiri), 7 wadah bahan di tepi atas, **talenan = tempat kulit dibuat, diisi, dikocok, dilipat**, botol minyak + pengocok (kanan) |
| Goreng | `Kompor` | 1 wajan |
| Potong | `MejaKecil` | pisau |
| Kemas | `MejaWadah` | kotak terbuka |
| Sampah kanan | `TempatSampah1` | buang martabak gagal |

## 2. Alur satu martabak

```
Baki ──ketuk──▶ KULIT ──isi bahan──▶ BERISI ──ketuk pengocok──▶ (aduk otomatis) ──▶ (lipat otomatis) ──▶ LIPAT
LIPAT ──bawa ke wajan berminyak──▶ GORENG ──ketuk ambil, bawa ke meja kecil──▶ DI AREA POTONG
DI AREA POTONG ──gesek pisau × n──▶ TERPOTONG ──bawa ke kotak──▶ (kotak menutup) ──▶ KOTAK JADI
```
Kapan saja sebelum dikemas: bawa ke tempat sampah → dibuang (stok adonan tetap berkurang).

### 2.1 Baki → kulit
- Stok bola per hari: **Tahap 1 = 8, Tahap 2 = 10, Tahap 3 = 12**. Habis = tidak bisa membuat martabak telur lagi hari itu.
- Ketuk baki → bola paling ujung hilang → kulit muncul di area kulit dan memutar 8 frame `spritesheet_adonan_telur_8_frame` (bola → kulit kotak, ±0,6 dtk).
- Baki ditolak kalau area kulit masih terisi.
- Baki 10/12 bola: satu baki, bola disusun 2 kolom dan diperkecil sesuai jumlah.

### 2.2 Isi bahan (urutan bebas)
- Ketuk wadah → animasi sendok 8 frame (`ayam_01..08` dst.) → bahan **terpegang** mengikuti kursor → ketuk kulit untuk menaruh.
- Telur: ketuk wadah telur → telur terpegang → ketuk kulit → `overlay_telur_pecah` muncul (digeser sedikit tiap butir).
  Jumlah telur: 2 butir; resep "Telur Spesial" 4 butir (telur dobel).
- Isian (ayam/kornet/sapi/sosis): satu kali taruh = tumpukan `topping_*` di kulit. Daun bawang sama.
- Bahan yang sama tidak bisa ditaruh dua kali (ditolak + pesan singkat).
- Sprite terpegang: sosis = `sosis_held.png`. Bahan lain: tumpukan `topping_*` yang diperkecil; telur ayam/bebek = satu butir dipotong dari gambar wadahnya.
- Batal pegang: klik kanan / Esc.

### 2.3 Ketuk pengocok → aduk → lipat (otomatis)
- Syarat: minimal 1 telur. Tanpa telur → pengocok bergoyang + "Pecahkan telur dulu".
- Aduk ±1,5 dtk: pengocok + `efek_putaran_pengocok` di atas kulit; isian berganti `overlay_isian_aduk_awal` → `aduk_lanjut` → `teraduk`; tumpukan bahan diganti `bintik_*` sesuai bahan yang ditaruh.
- Lipat ±0,6 dtk: `martabak_telur_lipat_setengah` → `martabak_telur_lipat_mentah`.
- Setelah dilipat, bahan tidak bisa ditambah lagi.

### 2.4 Goreng
- Ketuk botol minyak → wajan berminyak (1× per martabak). Taruh tanpa minyak → ditolak "Tuang minyak dulu".
- Satu bar kematangan, tanpa balik: taruh → bar berjalan → ketuk untuk mengambil → bawa ke area potong di meja kecil.
- Sprite mengikuti bar: `lipat_mentah` → `kurang_matang_balik` → `matang_balik` → `gosong_balik`.
  Catatan: tiga sprite terakhir adalah sisi mulus (tanpa garis lipatan), jadi saat bar masuk "kurang matang" gambarnya berganti dari sisi lipatan ke sisi mulus. Kalau terasa janggal, perlu sprite matang versi sisi lipatan (prompt baru).
- `lipat_mentah_balik` tidak dipakai.
- Batas bar (dapat disetel): mentah < 40% ≤ kurang matang < 70% ≤ matang < 100% ≤ gosong.
- Jumlah wajan = 1 + level `WajanTelur` (maks 3).

### 2.5 Potong
- Seperti Good Pizza Great Pizza: martabak **tidak terpotong otomatis**. Di area potong (meja kecil) muncul garis bantu putus-putus sesuai jumlah potongan pesanan. Ketuk pisau → pisau terpegang → gesek (tekan-seret-lepas) di atas martabak.
- **Tekan, arahkan, lepas**: tekan lalu seret; seretan pertama ke atas/bawah mengunci potong **vertikal**, ke samping mengunci **horizontal**. Sesudah itu garis pratinjau **mengikuti pisau** ke mana pun digeser. Saat dilepas, martabak langsung terpotong sepanjang balok di posisi garis itu; dilepas di luar martabak = batal. Tidak dipaksa ke garis bantu, jadi pemain yang harus pas (dinilai saat penyerahan).
- Martabak di wajan & area potong memakai gambar **2,5D** (4 kematangan). Sayatan vertikal punya takik di sisi depan; sayatan horizontal hanya di permukaan atas. Prompt: `PROMPT_ASET_MARTABAK_25D.md`.
- 4 potong = 1 tegak + 1 datar; 6 = 2 tegak + 1 datar; 8 = 3 tegak + 1 datar.
- Jumlah potongan diambil dari pesanan; sebelum ada sistem pesanan di dapur ini, default 4.
- Martabak bisa dibawa ke kotak walau potongan belum lengkap (jumlah potongan dinilai saat penyerahan).

### 2.6 Kemas
- Bawa martabak ke `kotak_martabak_terbuka` → martabak mengecil masuk → `spritesheet_kotak_martabak_tutup_8_frame` diputar → kotak jadi.
- Kotak jadi disimpan di rak siap saji (posisi menyusul). Penyerahan ke pelanggan GamePlay = tahap terpisah.

## 3. Data yang dicatat per martabak (untuk penilaian)
jenis telur + jumlah, daftar isian, daun bawang ya/tidak, kematangan akhir, jumlah potongan, sudah dikemas.

## 4. Kontrol
- **Ketuk ambil → ketuk taruh** (sama dengan topping di GamePlay). Saat memegang, latar dapur tetap bisa digeser untuk pindah stasiun.
- Target yang sah disorot saat memegang; taruh di tempat salah → barang kembali ke asal.

## 5. Angka yang disetel di satu aset data (`DataDapurTelur`)
stok per tahap, jumlah telur normal/spesial, durasi animasi kulit/aduk/lipat/kotak, durasi goreng, batas kematangan, potongan default.

## 6. Rencana kerja (satu langkah per permintaan)
1. Impor aset dari `temp` ke `Assets/Art/Gameplay/DapurTelur/…`, potong 2 sprite sheet, taruh stasiun di scene.
2. Baki + kulit (stok, animasi melebar).
3. Pegang bahan + isi + pengocok (aduk & lipat otomatis).
4. Minyak + goreng + kematangan.
5. Area potong (meja kecil) + pisau + sayatan.
6. Kotak + tempat sampah.
7. Sambung ke pesanan & penilaian GamePlay.

## 7. Catatan aset
- `spritesheet_adonan_telur_8_frame.png` 2560×1280 = 4×2 sel 640 px (pengganti `adonan_telur_01..08` lama).
- `spritesheet_kotak_martabak_tutup_8_frame.png` 3584×1792 = 4×2 sel 896 px.
- `daun_bawang_03.png` punya piksel nyasar di luar wadah (batas gambar beda dari frame lain); dibersihkan saat impor.
- `Raw square martabak telur parcel.png` mirip `martabak_telur_lipat_mentah_balik.png`; tidak dipakai kecuali diminta.
