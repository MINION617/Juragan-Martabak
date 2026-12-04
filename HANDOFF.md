# Serah Terima — Juragan Martabak (per 4 Des 2026)

Dokumen ini untuk melanjutkan di session baru. Isinya hanya yang sudah benar-benar ada di project.

## Project
- Unity 6000.6.3f1, URP 2D, UGUI (Canvas 1920×1080, ScreenSpaceOverlay), TextMeshPro, Input System baru.
- Font: `Assets/Fonts/Fredoka-Bold SDF.asset`. Bahasa kode & nama objek: Indonesia.
- Acuan desain: `GDD_Juragan_Martabak.docx` & `SPEK_TOKO_HPKU.md` (di Downloads), `MEKANIK_DAPUR_TELUR.md` (root repo).
- Domain reload dimatikan → setiap `static` harus di-reset (pola `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` / `OnDestroy`).
- Git: GitHub `MINION617/Juragan-Martabak`. Branch kerja **`prototype-2`** (commit terakhir user: "prototype desktop dapur telur", "prototype desktop dapur manis", "martabak Manis Desktop 2"). Ada juga `.plastic/`.

## Arah prototype-2
- **Tampilan laptop, 1 layar penuh tanpa geser** (teman yang mencoba kurang cocok dengan geser-geser). Kedua dapur sudah 1 layar.
- **Rencana struktur baru: 10 level = 10 hari cerita, setelah itu pemain boleh terus lanjut hari tanpa batas.** Kode masih memakai sistem lama **3 Tahap × 10 level** (`DataPemain.Tahap`, `LevelPerTahap`, `JumlahTahap`, bintang per level; `DataDapurTelur.stokPerTahap {8,10,12}`; `DataItemToko.tahapSyarat` + harga resep × tahap; `DataTugas.tahapSyarat`, `MisiPerTahap`). Belum dirombak — user memilih **minigame goreng dulu**, rombak ke Hari nanti (tanya dulu, menyentuh simpanan pemain). Belum ada pergantian/penutupan hari.
- Teman merasa gameplay masih membosankan → sedang menambah minigame (lihat "Berikutnya").

## Aturan kerja dari user
- Kerjakan hanya langkah yang diminta; tanya bila ambigu atau soal desain; perbaikan mekanis (rename/typo/pindah file) langsung saja.
- Jangan ubah `MartabakMenu.prefab`, `MartabakMenuBuilder.cs`, `GameClock`, atau scene/prefab yang tidak disebut. Jangan memindah stasiun dapur tanpa diminta (user sering menata sendiri di scene).
- Jangan commit kecuali diminta. Jangan hapus folder `Assets/temp` (tempat user menaruh aset dari GPT; pindahkan isinya ke `Assets/Art/...`).
- Setelah tiap langkah: kompilasi bersih, ringkasan file, langkah tes manual.
- Gambar dibuat user lewat GPT dari prompt kita (folder `PromptGPT/<Bagian>/<NN_nama>/prompt.txt` + gambar referensi, dicatat juga di `PROMPT_ASET_*.md`). Chat GPT diawali prompt gaya `00_gaya_tempel_sekali_di_awal`. Jangan unggah screenshot game lain ke GPT; tokoh harus orisinal.
- User minta skill project dipakai (lihat bawah) — muat skill yang relevan sebelum mengerjakan.

## Skill Claude
- Skill di `.claude/skills/` (dari `gamedev-skills/awesome-gamedev-agent-skills`, Apache-2.0): `unity-csharp-scripting`, `unity-scriptableobjects`, `save-systems`, `game-feel`, `game-ui-ux`, `audio-design`, `game-docs`. Untuk minigame goreng muat `game-feel` (juice balik) + `unity-csharp-scripting`.
- Pasang ulang plugin bila perlu: `claude.cmd plugin install unity@awesome-gamedev-agent-skills` atau `unity@anthropic-plugin-directory`. PowerShell user memblokir `claude.ps1` → pakai `claude.cmd`.

## Struktur scene (penting)
- **`GamePlay.unity`** = meja depan. Canvas (order 0): `Background` (Luar, LatarT1Dalam, Pelanggan/Slot1-3, MejaDepan + dekorasi + `HpStand` + `KotakMartabak`), `UI` (jam), `HudUang`, `TombolKeDapur`, `Pesan`, `MartabakMenuRoot`, `PanelHPku`.
  - `HudUang`, `Pesan`, `MartabakMenuRoot` Canvas override sorting **order 2**; `PanelHPku` **order 3**.
  - `GameManajer`: GameClock, BackgroundLuarSwitcher, ToppingHeldOnly, **AntreanPelanggan**. Canvas punya **Stasiun**.
  - Slot pelanggan: x −520/0/520, y −392; prefab `Pelanggan` 440×585.
  - Meja depan (kiri→kanan): Kasir, ToplesKosong, `HpStand` (x 345), slot bumbu (x 590), `ToplesKerupuk` (x 845). `KotakMartabak`: raycast + `alphaHitTestMinimumThreshold` 0,1.
- **`DapurTelur.unity`** (Canvas order 1, CanvasScaler **Match 0 = ikut lebar**) → `PanelDapur` (`Dapur`, `PeganganDapur`, `HpPesanan`, CanvasGroup): `Geser` (ScrollRect, **horizontal mati**) → `Dapur` (1920×1080):
  - `Lantai` = `Art/Gameplay/DapurTelur/latar_dapur_telur.png` (ubin hijau sage + dinding ubin krem), 1920×1280 di y −40 (menutup 16:9 & 16:10).
  - `MejaBesar` (skala 0,85, kiri) = **buat DAN potong**: baki, 7 wadah bentuk L, `Talenan/AreaKulit` (punya komponen **`AreaPotong`**, skalaMartabak 1), `Pengocok` (ketuk = buka layar kocok, berdiri miring 45° di kanan botol minyak (684,97) 210×210, urutan SEBELUM mangkuk supaya tidak pernah menghalangi klik mangkuk), **`MangkukKocok`** (250×250 di (590,−190)) + saudara `AliranAdonan` (nonaktif), `BotolMinyak`, **`Pisau`**.
  - `MejaWadah` (0,62, art-nya di luar layar) → `TumpukanKotak` tampil di kiri atas meja.
  - `Kompor` (0,85, kanan) → `Wajan1`.
  - `TempatSampah1` (0,35, komponen **`TempatSampah`**): tersembunyi di luar layar kanan, meluncur ke (780,−360) hanya saat memegang martabak; ketuk = martabak **ditelan** (`PeganganDapur.LepasMartabak` + animasi bersama `TongSampahInteraksi.AnimasiTelan`, `offsetMulut` (0,185)); tong tetap tampil selama menelan. `TempatSampah2` mati.
  - **`MejaKecil` (meja potong) DIHAPUS.** Overlay: `TombolKeMeja`, `SlipPesanan` (kiri atas), `HpKecil` (kiri bawah), `KertasPesanan`.
- **`DapurManis.unity`** (Canvas order 1, Match 0) → `PanelDapurManis` → `DapurWorldContainer` (semua skala 1, tidak digeser):
  - `background` = latar yang sama (`latar_dapur_telur.png`, 1920×1280, y −40). Meja + 7 wadah topping + `KotakPembungkus` + `Talenan`/`AreaKerjaMartabak` + teko + `Pisau` di kiri; grup `kompor` (wajan **370×333**, sudah diperbesar user) di kanan. Posisi terakhir ditata ulang oleh user.
  - Geser dikunci: `KitchenPanController` `hitungBatasOtomatisDariLantai` false, `batasMinX = batasMaxX = 0`; `NavigasiKameraUI` (tombol panah) nonaktif. Kode geser lama (`KitchenPanController`, `BackgroundPanZone`, `PanNavButtonHold`) masih ada, hanya terkunci.
  - `tempat sampah` (`TongSampahInteraksi`; **5 Des disamakan dengan dapur telur**: gambar `Art/Gameplay/DapurTelur/tempat_sampah.png`, 1083×1092 preserveAspect, skala 0,35, `offsetMulutTongSampah` (0,185); gambar lama `Art/alat masak/tempat_sampah.png` tidak dipakai lagi): sembunyi di (1255,−87), muncul di `posisiMuncul` (840,−330) selama ada `MartabakSurface` di `DragOverlayLayer` (sedang diseret / sedang masuk tong).
- `Stasiun` memuat DapurTelur & DapurManis **additive**; dapur disembunyikan lewat CanvasGroup. Rujukan antar scene lewat static: `Stasiun.I`, `Dapur.I`, `DapurManis.I`, `AntreanPelanggan.I`, `PeganganDapur.I`, `KotakSiap`.
- **Selalu Play dari GamePlay.** Build Settings: MainMenu, GamePlay, DapurTelur, DapurManis, SampleScene.

## Alur game yang sudah jalan
1. Pelanggan datang (maks 3), menyebut pesanan di balon chat; kesabaran = panel + wajah + persen.
2. Tombol ke dapur muncul jika ada pesanan yang belum punya kotak.
3. **Dapur telur**: baki → kulit di talenan → bahan & telur **ke mangkuk** → **gosok gumpalan** → ketuk mangkuk = tuang ke kulit (lipat otomatis) → minyak → wajan (**minigame goreng**, lihat bawah) → **kembali ke talenan yang sama untuk dipotong** (pegang pisau, tekan-seret) → kotak → meja. Martabak mentah boleh ditaruh kembali ke talenan; kulit mentah tidak bisa dipotong.
   - Meja diperkecil lewat `localScale`, jadi `PeganganDapur` menjaga ukuran barang yang dipegang = ukuran di meja (`SkalaDiKanvas`), dan `TaruhMartabak` mereset `localScale` ke 1. Ada `PeganganDapur.BuangMartabak()`.
4. **Dapur manis**: **klik teko sekali → teko terbang ke wajan dan menuang sendiri** (seret lama masih bisa; klik saat wajan terisi = diam) → wajan (mentah→setengah→matang→gosong) → seret ke talenan → topping → potong → seret ke kotak → meja.
   - Ukuran martabak di wajan = `rasioMartabakDiWajan` (0,77; 0,70) × ukuran wajan (`WajanMasakController`), jadi ikut besar wajan. Di talenan masih tetap 340×265.
   - Topping oles/tabur, kerak, potong 8, kotak via `localScale` — sama seperti sebelumnya.
5. Meja: ketuk kotak, ketuk pelanggan → `Pesanan.Nilai` → grade + bayar + tip → reaksi → pergi.
6. HP meja & HP kecil → HP-ku; Toko → Dekorasi (`GaramMerica` gratis, `SambalKecap` Rp 100.000), tersimpan di `DataPemain`.

## Minigame goreng dapur telur (SUDAH JADI, 4 Des 2026)
- `Wajan.cs` (bar waktu lama dihapus): penunjuk **sutil** menyapu bar bolak-balik; zona `[merah | kuning | hijau | kuning | merah]` dibuat di Unity.
- Tekan = **klik wajan atau Spasi** (Spasi hanya saat dapur telur tampil; klik tetap jalan walau sedang memegang bahan/pisau). Hijau = +1 (titik terisi, zona hijau pindah acak), kuning = dibalik saja, merah = `MartabakTelur.TandaGosong` +1.
- Sprite naik per hijau: mentah → kurang matang → matang. Selesai saat hijau cukup → `Masak = batasMatang` (1 tanda merah = **`Kematangan.AgakGosong`**, nilai 0,6 di `Pesanan.Nilai`, alasan "Agak gosong"); 2 merah = `Masak = 1` gosong. Tidak ditekan = tidak gosong sendiri.
- Selama digoreng martabak tidak bisa diklik (klik tembus ke wajan = balik); sesudah selesai klik = angkat. Bar hilang saat selesai.
- Efek: martabak dipipihkan → ganti sprite → memantul (ease-out-back) dengan sutil menyendok, wajan bergoyang kecil, `cipratan_minyak_01..04`, asap gelap (`Assets/api/Asap_sheet_4x4`) selama ada tanda gosong.
- Angka di `DataDapurTelur` (per hari, indeks 0 = hari 1, lewat hari 10 tetap angka terakhir): `hijauPerHari` {3,3,3,4,4,4,4,5,5,5}, `sapuanPerHari` (detik ujung ke ujung) 1,4/1,1/0,9, `lebarHijauPerHari` 0,2/0,18/0,14, `lebarMerah` 0,12, `kaliHijauWajan` {1; 1,25; 1,5}. `durasiGoreng` dihapus.
- **Hari sementara** ditebak dari `DataPemain.Tahap` (1→hari 1, 2→4, 3→8); `Wajan.hariUji` > 0 untuk mencoba hari tertentu.
- **Upgrade wajan**: `DataPemain.LevelAlat("WajanTelur")` 0 besi / 1 silver / 2 emas (`Alat_WajanTelur.levelMaks` diubah 3 → 2). Tingkat mengganti sprite wajan (`spriteWajan`) + bingkai bar (`spriteBingkai`: besi pakai bar **kayu**, lalu silver, emas) dan melebarkan zona hijau. Belum ada ikon Toko per tingkat.
- Scene: `Wajan1/BarMatang` (620×80, y 340) → `Zona` (kuning) {MerahKiri, MerahKanan, Hijau}, `Bingkai`, `Jalur/Penunjuk`, `Titik` (HorizontalLayout, anak pertama = contoh). Anak baru `Wajan1`: `Cipratan`, `Asap`, `Sutil` (nonaktif). Prefab `Prefabs/DapurTelur/MartabakTelur` dapat sprite `agakGosong`.
- Aset: `Art/Gameplay/DapurTelur/Goreng/` (bar_goreng_kayu, bar_goreng_kayu_2 cadangan, bar_goreng_silver, bar_goreng_emas, sutil), `Alat/wajan_silver|emas.png`, `Minyak/cipratan_minyak_01..04.png`, `Martabak/martabak_telur_agak_gosong_balik.png` (disamakan ke kanvas 640). Folder `Goreng` masuk `AturImporAsetUI`. `bar_goreng_besi` (prompt 15c) tidak dibuat — tidak perlu.
- Dites di Play lewat MCP (hijau/merah/agak gosong/gosong, wajan silver). **Belum dites pemain sungguhan**: rasa kecepatan & lebar zona perlu disetel setelah dicoba.

## Minigame kocok di mangkuk (SUDAH JADI, 4 Des 2026)
- `MangkukKocok.cs` (baru). Pegang bahan/telur → klik mangkuk = masuk sebagai **gumpalan** (gambar `spriteIsian`, telur pakai animasi pecah; bayar seperti dulu, batas `telurMaks`). Klik kulit sambil memegang bahan → pesan "Masukkan ke mangkuk kocok".
- **Layar kocok (panel zoom, permintaan user 5 Des: gosok di mangkuk kecil terlalu susah).** Ketuk mangkuk dengan tangan kosong, ATAU ketuk `Pengocok` di meja (bahan yang dipegang otomatis dilepas) → `MangkukKocok.Kocok()` → `PanelDapur/LayarKocok` (`LayarKocok.cs`, CanvasGroup; latar gelap + `MangkukBesar` 700×700 + teks petunjuk; urutan tepat sesudah `Geser`). Wadah `Gumpalan` (jangkar tengah, 250×250) **dipinjam** ke mangkuk besar dengan skala 2,8 lalu dikembalikan — gumpalan tidak disalin. Butuh ≥1 telur.
- Di layar kocok: tahan + gosok → `PengocokGosok` & `EfekPusaran` (sekarang anak `MangkukBesar`) ikut kursor; gumpalan dalam jangkauan (`radiusGosok` 0,18 lebar mangkuk) mengecil & bergoyang, pecah setelah digosok sejauh `DataDapurTelur.gosokPerGumpalan` (3 × lebar mangkuk) → efek `gumpalan_pecah_01..04`. Gambar mangkuk mengikuti persen yang pecah. Ketuk di luar mangkuk / klik kanan / Esc = tutup tanpa menuang (isi tetap).
- **Rasa mengocok (5 Des, user: "animasinya masih kurang"):** semua lewat kode di `LayarKocok.Update` — laju gosokan dihaluskan (`lajuPenuh` 2,5 lebar mangkuk/dtk = paling kencang); pengocok condong ke arah gerak ±25° + getar + gepeng; mangkuk besar goyang (±6 px, ±2°) sebanding laju; pusaran makin cepat/besar/jelas; tetesan adonan (`spriteTetes` = Knob bawaan, warna kuning) terciprat dari kepala pengocok; gumpalan pecah = mangkuk tertonjok (skala +6%) + 5 tetes; rata = teks "Rata!" meletup + 12 tetes melingkar. Gumpalan baru jatuh ke mangkuk kecil dengan letupan skala + mangkuk tertekan.
- **Tabur (5 Des, user: sosis susah diklik berkali-kali):** bahan masuk saat **ditekan** (`OnPointerDown`), bukan saat diklik. `WadahBahan.jedaTabur` > 0 = tahan/seret di mangkuk terus menambah (jeda awal 3× supaya ketuk = 1 biji), mengikuti seretan + geseran acak 6%. `WadahBahan.kekuatanGumpalan` = ketahanan gumpalan. Hanya **sosis** yang diisi — keputusan user 5 Des: "sosis saja dulu" (jedaTabur 0,07 ≈ 14 biji/dtk, kekuatan 0,3); bahan lain tetap satu per ketuk.
- **Begitu rata:** jeda 0,35 dtk → layar menutup → `MangkukKocok.Tuang()` otomatis: mangkuk terbang ke atas kulit, miring 35°, `aliran_adonan_01..04`, lalu `MartabakTelur.TerimaTuangan` (adonan `teraduk` melebar + bintik + lipat). Kalau kulit belum `SiapIsi` muncul pesan dan mangkuk menunggu; ketuk mangkuk = tuang. Tidak ada hukuman "kurang rata".
- `MartabakTelur`: `TerimaBahan`/`MulaiAduk`/sprite `adukAwal`/`adukLanjut` dihapus. `DataDapurTelur.durasiAduk` diganti `gosokPerGumpalan`.
- **Lipatan mengikuti isi (5 Des, user: "beberapa bahan gak natural pas dilipet"):** `lipatSetengah` di prefab sekarang `Martabak/martabak_telur_lipat_setengah_polos.png` (salinan lipat setengah, bintik daun bawang dihapus lewat inpaint; file asli tetap ada). `MartabakTelur.IsiCelah` menaruh ±7 potongan bahan yang sebenarnya di tiap celah kuning (atas y 0,275, bawah y −0,267, x ±0,19 relatif lebar), jumlah per bahan sebanding porsi (min 1). Potongan = `WadahBahan.potongan` (`Isian/potongan_<bahan>_01..03.png`, dipotong otomatis dari `bintik_*`; sosis 1 irisan) × `skalaPotongan` (sosis 0,3). Bahan tabur (sosis) di atas adonan tampil **sebanyak jumlahnya** (maks 14) memakai potongan, bukan `spriteBintik` satu irisan; bahan lain tetap `spriteBintik`.
- Aset: `Art/Gameplay/DapurTelur/Kocok/` (mangkuk_adonan_01..04, aliran_adonan_01..04, gumpalan_pecah_01..04), `Alat/pengocok_berlumur_adonan.png`; folder `Kocok` masuk `AturImporAsetUI`.
- Belum: isi mangkuk tidak bisa dibuang (salah isi → tuang, goreng, buang martabaknya); ide upgrade (mangkuk ke-2 / pengocok lebih besar); tes rasa oleh pemain (angka gosok tebakan).

## Skrip utama
- `Assets/Scripts/`: `Stasiun`, `AntreanPelanggan`, `Pelanggan`, `Pesanan`, `BalonChat`, `HpPesanan`, `KotakDiMeja`, `DekorasiMeja`, `DapurManis`, `AudioManager`, `MainMenuCarMotion`.
- `Assets/Scripts/DapurTelur/`: `Dapur` (tanpa kode geser), `PeganganDapur`, `BakiAdonan`, `WadahBahan`, `MartabakTelur`, `MangkukKocok` (baru), **`LayarKocok`** (baru), `Pengocok` (ketuk = buka layar kocok), `BotolMinyak`, `Wajan`, `AreaPotong` (tanpa oper-seret ke ScrollRect), `Pisau`, `KotakMartabak`, `KotakSiap`, `PesanDapur`, `AnimasiSpriteUI`, **`TempatSampah`** (baru).
- `Assets/Scripts/Gameplay/` (dapur manis): `MartabakSurface`, `MartabakPrepTypes`, `ToppingPrepManager`, `WadahTopping`, `WajanMasakController` (rasio ukuran martabak), `PisauController`, `KotakPembungkusController`, `TekoAdonanController` (klik = tuang), `KitchenPanController` (terkunci), `TongSampahInteraksi` (muncul saat diseret), dll.
- `Assets/Scripts/Data/`: `DataDapurTelur`, `DataPesanan`, `DataPelanggan`, `DataItemToko`, `DataPemain` (JSON di PlayerPrefs, belum ada nomor versi).
- Editor: `AturImporAsetUI` (menu **Juragan Martabak/Atur Impor Aset UI**).

## Aset & data
- Data: `Assets/Data/DataDapurTelur.asset`, `DataPesanan.asset`, `Data/Pelanggan/*.asset` (12 tokoh), `Resources/ItemToko/*.asset`.
- Art: `Art/Gameplay/DapurTelur/...` (+ `latar_dapur_telur.png`; `lantai_dapur.png` lama tidak dipakai lagi tapi belum dihapus), `Art/Gameplay/MejaDepan/`, `Art/Makanan/martabak_a_*`, `Sprites/Toppings/Sweet/`, `Art/Karakter/Pelanggan/`, `Art/UI/Pesanan/`, `Art/Bgm/`.

## Belum dikerjakan / diketahui
- Rombak Tahap → Hari + pergantian/penutupan hari + lanjut hari tanpa batas.
- Buang martabak (kedua dapur) belum ada konsekuensi; bahan yang dipegang tidak memunculkan tempat sampah (batal = klik kanan/Esc).
- Daftar SFX per kejadian — disetujui, belum dikerjakan.
- `DataPemain` belum punya nomor versi/migrasi (penting sebelum rombak ke Hari).
- Pesanan manis belum punya jumlah potong sendiri. Lencana grade masih "+REP". Kotak di meja tidak terikat ke pelanggan tertentu.
- `HpPesanan.cs` memakai `FindFirstObjectByType` (warning CS0618, ganti `FindAnyObjectByType`).
- Angka harga/kesabaran/tip/takaran masih tebakan.

## Tips tes lewat Unity MCP
- `execute_code` CodeDom C# 6 (tanpa fungsi lokal; namespace lengkap). **Jangan pakai `action: replay` dengan indeks tebakan** — pernah tak sengaja menjalankan Play.
- Play: `isPaused = true` di satu panggilan, lalu `EditorApplication.Step()` (1 Step = 0,02 dtk) di panggilan berikutnya. `Step()` berkali-kali dalam satu panggilan juga jalan, tapi memunculkan error "PlayerLoop internal function has been called recursively" — itu efek cara tes, bukan bug game.
- Jendela Unity tidak fokus: `Screen` 640×480, raycast EventSystem tidak bisa dites → klik pakai `ExecuteEvents.Execute`, metode privat lewat reflection. Menaruh martabak uji: `Instantiate(prefabMartabak)` dari `BakiAdonan` (jangan klik baki — memotong uang), set `Keadaan` lewat reflection.
- Scene yang tidak terbuka bisa diedit dengan `EditorSceneManager.OpenScene(..., Additive)` → ubah → `SaveScene` → `CloseScene`. Cek dulu `isDirty`: menyimpan scene ikut menyimpan perubahan user yang belum disimpan.
- **Pratinjau canvas**: ekspor tiap Image aktif (`nama|path sprite|rect sprite|preserveAspect|4 sudut koordinat canvas`) ke `images.txt`, lalu `python -I .claude/render_kanvas.py <folder images.txt> <root project> <nama.jpg>` (PIL, affine).
- Kalau tes mengubah uang pemain, kembalikan saldo (simpanan user, jangan `HapusSemua`).
