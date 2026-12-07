# Serah Terima — Juragan Martabak (per 5 Des 2026)

Dokumen ini untuk melanjutkan di session baru. Isinya hanya yang sudah benar-benar ada di project.

## Project
- Unity 6000.6.3f1, URP 2D, UGUI (Canvas 1920×1080, ScreenSpaceOverlay), TextMeshPro, Input System baru.
- Font: `Assets/Fonts/Fredoka-Bold SDF.asset`. Bahasa kode & nama objek: Indonesia.
- Acuan desain: `GDD_Juragan_Martabak.docx` & `SPEK_TOKO_HPKU.md` (di Downloads), `MEKANIK_DAPUR_TELUR.md` (root repo).
- Domain reload dimatikan → setiap `static` harus di-reset (pola `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` / `OnDestroy`).
- Git: GitHub `MINION617/Juragan-Martabak`. Branch kerja **`prototype-2`** (commit terakhir user: "prototype desktop dapur telur", "prototype desktop dapur manis", "martabak Manis Desktop 2"). Ada juga `.plastic/`.

## Arah prototype-2
- **Tampilan laptop, 1 layar penuh tanpa geser** (teman yang mencoba kurang cocok dengan geser-geser). Kedua dapur sudah 1 layar.
- **Sistem Hari (SUDAH JADI 6 Des, lihat "Sistem Hari")**: 10 hari cerita, sesudahnya hari berlanjut tanpa batas dengan angka hari 10. Tahap sudah tidak dipakai di kode.
- Teman merasa gameplay masih membosankan → sedang menambah minigame (lihat "Berikutnya").

## Aturan kerja dari user
- Kerjakan hanya langkah yang diminta; tanya bila ambigu atau soal desain; perbaikan mekanis (rename/typo/pindah file) langsung saja.
- Jangan ubah `MartabakMenu.prefab`, `MartabakMenuBuilder.cs`, `GameClock`, atau scene/prefab yang tidak disebut. Jangan memindah stasiun dapur tanpa diminta (user sering menata sendiri di scene).
- Jangan commit kecuali diminta. Jangan hapus folder `Assets/temp` (tempat user menaruh aset dari GPT; pindahkan isinya ke `Assets/Art/...`).
- Setelah tiap langkah: kompilasi bersih, ringkasan file, langkah tes manual.
- Gambar dibuat user lewat GPT dari prompt kita (folder `PromptGPT/<Bagian>/<NN_nama>/prompt.txt` + gambar referensi, dicatat juga di `PROMPT_ASET_*.md`). Chat GPT diawali prompt gaya `00_gaya_tempel_sekali_di_awal`. Jangan unggah screenshot game lain ke GPT; tokoh harus orisinal.
- User minta skill project dipakai (lihat bawah) — muat skill yang relevan sebelum mengerjakan.
- **Hemat token (6 Des: sesi baca handoff saja habis ~450k token mentah, 2/3 untuk daftar tool).** Di awal sesi matikan connector & plugin yang tidak berguna untuk pengembangan gim (`ccd_connectors` untuk connector; ekstensi desktop/plugin minta user mematikan). Yang dipakai: **UnityMCP** + skill gim di `.claude/skills/`. Jangan nyalakan lagi kecuali user menyuruh atau tugasnya memang butuh. Hemat panggilan tool (gabungkan perintah). Figma connector & Claude Docs sudah dimatikan 6 Des.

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
4. **Dapur manis**: **klik teko sekali → teko terbang ke wajan dan menuang sendiri** (seret lama masih bisa; klik saat wajan terisi = diam) → **ratakan adonan** (seret melingkar) → wajan (mentah→setengah→matang→gosong, timer) → **tabur gula saat bersarang** → seret ke talenan → **oles mentega** → topping → **lipat (kalau pesanan minta)** → **potong** → seret ke kotak → meja. (Lihat "Mentega & lipat dapur manis".)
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
- Hari diambil dari `DataPemain.HariIni`; `Wajan.hariUji` > 0 untuk mencoba hari tertentu.
- **Upgrade wajan**: `DataPemain.LevelAlat("WajanTelur")` 1 besi / 2 silver / 3 emas (level alat mulai 1; `Wajan.Tingkat` = level − 1; `levelMaks` 3 — dibetulkan 6 Des, dulu pemain baru langsung silver). Tingkat mengganti sprite wajan (`spriteWajan`) + bingkai bar (`spriteBingkai`: besi pakai bar **kayu**, lalu silver, emas) dan melebarkan zona hijau. Belum ada ikon Toko per tingkat.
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

## Mentega & lipat dapur manis (SUDAH JADI, 5 Des 2026)
- Keputusan user: wajan manis tetap timer; yang ditambah hanya oles mentega + lipat; potong lurus melintang; mentega wajib & dinilai.
- **Mentega** = `JenisTopping.Mentega` (8), alat oles seperti selai (`kotak mentega` di antara talenan & teko, ikon kursor kuas). Tidak dihitung topping; `MartabakSurface.RataMentega` = bagian grid 10×10 di dalam kerak yang kena olesan. ≥85% = pesan "Mentega rata!". Konfigurasi: ukuran 70, jarak 12, warna (1; 0,78; 0,25; 0,35).
- Nilai manis: matang 22%, topping 32%, adonan rata 12%, gula 12%, mentega 11% (`rataMenteganManis`/0,85), potong 11% — satu langkah terlupa = paling bagus "Bagus". Alasan "Lupa oles mentega"/"Mentega kurang rata"/"Adonan tidak diratakan"/"Adonan kurang rata"/"Lupa tabur gula"/"Gula terlalu cepat"/"Gula telat ditabur". **Salah lipat** = total × 0,65 (paling bagus Cukup), alasan "Harusnya dilipat"/"Harusnya tidak dilipat".
- **Lipat jadi bagian pesanan** (keputusan user 5 Des): `Pesanan.harusDilipat`, peluang tidak dilipat = `DataPesanan.peluangManisTidakDilipat` (0,3). Pelanggan bilang mis. "Nggak usah dilipat ya, dibiarkan terbuka aja."; kertas cek: "Dilipat"/"Tidak dilipat (terbuka)". Data lewat `RingkasanMartabakDikemas.sudahDilipat` → `KotakSiap.Martabak.dilipatManis`. Kotak menerima keduanya (penolakan "Lipat dulu" dihapus).
- **Lipat**: gagang oranye berpanah di pinggir atas martabak matang di talenan (tidak tampil saat memegang topping/pisau). Seret ke bawah: paruh pertama **belahan atas (salinan isi + topping) memipih ke garis lipat**, paruh kedua punggung (`ToppingPrepManager.spriteKulitLipat` = `martabak_manis_terlipat.png`, kanvas 514×400 sama dengan martabak, setengah lingkaran di bawah) rebah dari engsel. Lepas < 45% = batal. Masker pakai **rect setengah** (`BelahanBawah`/`BelahanAtas` + `RectMask2D` tanpa padding) — padding RectMask2D tidak ikut skala, dulu membuat isi terpotong. Setelah dilipat isi disembunyikan (hanya kulit lipat yang tampil, gosong = kulit digelapkan) — keluhan user 5 Des "topping keluar-keluar". Tidak bisa ditopping lagi. Sudah dipotong saat terbuka = panah lipat hilang (tidak bisa dilipat).
- **Potong = cara dapur telur** (permintaan user 5 Des): ketuk pisau → pisau dipegang mengikuti kursor (ujung mata pisau di kursor). Terlipat: 3 garis bantu tegak (garis lipat → pinggir) + 1 mendatar → **8 potong**; terbuka: 3 tegak penuh + 1 mendatar di tengah → 8 potong. Tekan-seret di martabak: arah dikunci dari seretan pertama (lebih tegak = tegak), pratinjau garis mengikuti, lepas = terpotong (snap 6% lebar, sayatan dobel ditolak). Esc/klik kanan/pindah layar/pilih topping = pisau kembali. `PisauController` sekarang hanya `IPointerClickHandler`; gesekan dikirim dari `MartabakSurface.OnBeginDrag/OnDrag/OnEndDrag`.
- **Di kotak**: martabak terlipat diskalakan menurut bentuk lipatnya (`KotakPembungkusController.lebarLipatanDalamKotak` 250, tinggi setengah) dan digeser ke tengah alas — dulu tampak kecil (keluhan user 5 Des). Terbuka tetap `ukuranMartabakDalamKotak`.
- Aset: `Art/Gameplay/DapurManis/` (mentega, kuas_mentega, martabak_manis_terlipat; Sprite **Single**), prompt di `PromptGPT/DapurManis/` & `PROMPT_ASET_DAPUR_MANIS.md`.
- Dites di Play lewat MCP (oles, lipat 0,3/0,75/selesai, pisau 3+1 = 8 potong, sayatan dobel, kemas → KotakSiap 8 potong & mentega 1,00, nilai). **Belum dicoba pemain sungguhan**: rasa seret lipat & pisau, ambang 85% perlu disetel. Area klik martabak terlipat masih seluas martabak utuh.

## Masak dapur manis: ratakan adonan + gula (SUDAH JADI, 5 Des 2026)
- Keluhan user 5 Des: masak manis "plain banget". Dipilih: **ratakan adonan** + **gula saat bersarang** (tutup wajan & kenop api ditolak).
- **Ratakan** (`WajanMasakController`, wajan manis saja): teko menuang sampai genangan (`skalaGenangan` 0,55; `TekoAdonanController` melerp ke `wajan.SkalaGenangan`). Timer masak **menunggu** selama `FaseMeratakan`. Seret melingkar di wajan/adonan (`MartabakSurface` meneruskan seretan ke `wajan.OnBeginDrag/OnDrag/OnEndDrag`): 8 sektor arah, dorongan = jarak gosok × `lajuMeratakan` (0,75) × dekat-pinggir, tetangga ½, tidak melebihi jarak kursor. Genangan membesar (rata-rata sektor) & condong ke sisi yang penuh. Selesai saat semua sektor ≥ 0,9 (≈ 1,9 putaran) atau `batasWaktuMeratakan` 6 dtk → `MartabakSurface.RataAdonan` = rata-rata sektor, sisa genangan mengembang sendiri. Pesan pertama kali: "Seret melingkar di wajan untuk meratakan adonan!".
- **Sarang & gula**: selama setengah matang muncul `jumlahSarang` (38) lubang bulat (`SarangLayer`, sprite `MartabakSurface.SpriteOles()`), dihapus saat gambar matang (sudah berlubang). `ProgresSarang` 0..1 sepanjang setengah matang. **Toples gula** (`TaburGulaController`, objek `DapurWorldContainer/toples gula` di (472, 105) samping kompor, sebelum `Pisau`): ketuk → terbang ke wajan (`offsetTaburDariWajan` (50, 125)), miring 135°, goyang 3× menjatuhkan butir putih yang meleleh → `wajan.TerimaGula()`. Nilai: sarang ≥ `sarangPasGula` 0,6 sampai `toleransiGulaSesudahMatang` 2,5 dtk lewat matang = 1; lebih cepat = 0,3..0,9 ("Gula terlalu cepat"); lebih lambat turun ke 0,4 menjelang gosong ("Gula telat ditabur"); tidak ditabur = 0. Toples berdenyut kuning saat waktunya pas; pesan pertama kali "Sudah bersarang! Tabur gula sekarang". Sebelum bersarang: "Tunggu adonan bersarang dulu".
- Data: `MartabakSurface.RataAdonan/NilaiGula/GulaTerlambat` → `RingkasanMartabakDikemas.rataAdonan/nilaiGula/gulaTerlambat` → `KotakSiap.Martabak.rataAdonanManis/nilaiGulaManis/gulaTerlambatManis`.
- **Bar kematangan manis bergaya dapur telur** (user 5 Des: bar lama jelek): `wajan/BarMatang` 380×49 (y 176) → `Zona` (kuning, inset 8%/22%) {`Hijau`, `Merah`}, `Bingkai` (`bar_goreng_kayu`), `Jalur/Penunjuk` (`sutil`, 38×88). Masih **timer** (bukan minigame tekan): sutil berjalan kiri→kanan sesuai lama memasak, bar berdenyut & sutil bergoyang di zona merah/gosong. Zona diatur `SinkronkanZonaHijau` (hijau = matang..`rasioMulaiPeringatanGosong`, merah = sisanya; posisi bar = 6% tuang + 94% waktu). Field baru `zonaMerahIndikator`, `penunjukBar`; tanpa `penunjukBar` tetap gaya lama (`Isi` berwarna). `Isi`/`ZonaHijau`/Image latar lama dihapus dari scene.
- Aset sementara: toples = `MejaDepan/toples_kosong.png` + anak `IsiGula` (Knob putih). Prompt GPT `PromptGPT/DapurManis/04_toples_gula/` → `toples_gula.png`.
- Dites di Play lewat MCP (tuang → genangan, gosok setengah = condong, 1,9 putaran = rata, sarang muncul, tabur pas/cepat/telat, sarang hilang saat matang, kemas membawa nilai, nilai pesanan). **Belum dicoba pemain**: rasa gosok (laju, 6 dtk), terlihat-tidaknya sarang, letak toples.

## Posisi martabak di wajan manis (5 Des 2026)
- Overlay `wajan/BibirDepan` (sprite `Art/alat masak/wajan_bibir_depan.png`, potongan bibir depan dari `wajan.png`, stretch penuh, tanpa raycast) menutup tepi bawah martabak. Urutan anak dijaga `WajanMasakController.TaruhBibirDiAtas`: martabak → BibirDepan → AsapPanci → BarMatang. `rasioMartabakDiWajan` (0,783, 0,68), `offsetPosisiMartabak` (-1, 0).
- **Timer wajan manis disingkat** (user 5 Des: "jeda matengnya lama banget"): setengah matang 2,5 / matang 6 / gosong 12 dtk (dulu 3,5 / 9 / 18), dihitung sesudah meratakan. Gula pas ±4,6 dtk. Arah yang disepakati: jangan menambah fitur untuk mengisi jeda; coba main dulu, nanti jeda terisi pesanan lain saat hari ramai.
- **Bahan manis berbayar** (5 Des, disamakan dengan dapur telur `DataPemain.Belanja` + "Uang tidak cukup"): tuang adonan `TekoAdonanController.hargaAdonan` 4.000 (klik/seret ke wajan kosong), tabur gula `TaburGulaController.harga` 500, topping `KonfigurasiTopping.harga` per taburan/titik olesan yang dihitung (Keju 150, Pisang 200, Selai Blueberry 120, lainnya 100), Mentega 1.000 sekali per martabak (`MartabakSurface.menteganDibayar`). Uang kurang → taburan berhenti. Tidak ada uang kembali kalau dibuang.
- Minigame **intip kerak bawah** sempat dibuat lalu **dihapus** atas permintaan user ("gak guna, warna sudah berubah di scene"). Jangan dibuat lagi.

## Toko dibetulkan (6 Des 2026)
- Keputusan user: Dekorasi = sabar + tampil; Panggangan Manis & Papan Pesanan = efek kecil; Resep Spesial disembunyikan; topping manis dipetakan.
- `DataItemToko.KaliKesabaran`: dekorasi berbayar dimiliki +3% (maks 15%) + Papan Pesanan +5%/level di atas 1 → `Pelanggan` mengurangi `sisa` dengan `deltaTime / kaliKesabaran` (dihitung sekali di `Mulai`).
- `DataItemToko.KaliMasakManis`: Panggangan Manis +15%/level di atas 1 → `WajanMasakController` timer masak (gula & gosong ikut lebih cepat).
- Tab Resep disembunyikan di `TokoUI.Buka` (PanelTab pakai layout group, tanpa celah). Aset Resep_Spesial1–3 tetap ada.
- Topping manis: Meses = Cokelat, 3 selai = Selai, Keju, Kacang; Pisang selalu ada. `Pesanan.AcakManis` hanya memilih topping yang dimiliki (awal: Keju, Meses, Pisang). Wadah topping di dapur tidak dikunci.
- Dekorasi 1–5 tampil lewat `MejaDepan/DekorasiMeja`: `DekorTanamanPot`, `DekorLampuGantung`, `DekorPapanKapur`, `DekorBendera` (anak `Background`, sebelum `Pelanggan`), `DekorRadio` (anak `MejaDepan`). Gambar `Art/Gameplay/MejaDepan/Dekorasi/dekor_*.png` (prompt `PromptGPT/Gameplay/06..10_dekor_*`).
- Dites di edit mode (harga & level wajan, topping sebelum/sesudah beli, kali sabar 1,2 & masak 1,3, simpanan dipulihkan). Belum dicoba di Play.

## Sistem Hari (6 Des 2026)
- Keputusan user: hari selalu lanjut (tidak ada gagal/ulang wajib); Menu Pagi = daftar 10 hari + bintang, hari terbuka bisa diulang; lewat H10 angka tetap H10; topping baru terbuka lewat **event cerita** (tokoh datang membawa bahan) di H2/H4/H7, baru bisa dibeli di Toko.
- `DataPemain` **versi 2**: `hariTerbuka`, `bintangHari` (terbaik), `HariIni` (static, dipilih di Menu Pagi; bawaan = hari terbuka), `SelesaiHari(hari, bintang)`, `IndeksHari`, `HariCerita` 10. Migrasi v1: tahap 1/2/3 → hari 1/4/8, event di hari yang terlewati dianggap sudah dilihat; bintang lama dibuang. `Tahap`/`SetBintang` dihapus.
- `HariGim` (GamePlay/GameManajer): Awake = isi ulang stok adonan (`BakiAdonan.IsiUlang`), kosongkan `KotakSiap.Daftar`, tulis "Hari N" di `UI/PanelJam/TxtLevel` (sambungan `GameClock.levelText` dilepas di scene supaya tidak ditimpa "Level 1"); 1,5 dtk kemudian putar event hari itu (sekali). Warung tutup (`GameClock.IsOpen` false) + tidak ada pelanggan → `PanelTutupHari`. Bintang dari untung bersih (uang akhir − awal) vs `targetPerHari` (100rb..250rb, tebakan): ≥100% = 3, ≥60% = 2, ada yang dilayani = 1. Penghitung `HariGim.Dilayani/Kabur/Pendapatan` diisi `Pelanggan`.
- `PanelTutupHari` (Canvas, sorting 4): judul, 3 bintang, rincian, tombol "Ke Menu Pagi" → `SelesaiHari` + muat `MainMenu`.
- `DialogCerita` (Canvas, sorting 4): tokoh besar dari bawah layar (`Potret` 620×827, pivot bawah, x −470; mulut bergerak saat mengetik) + **balon chat besar** `Balon` 1050×355 (`balon_ekor_kiri` untuk tokoh, `balon_polos` untuk pemain, meletup tiap baris) berisi `Nama` & `Teks` — kotak kertas lama dihapus (keluhan user 6 Des: tokoh "masuk meja", balon kekecilan); teks diketik, ketuk = lanjut/percepat; `timeScale` 0 selama dialog; baris diawali `>` = ucapan pemain ("Kamu"); baris terakhir otomatis "Asyik! X & Y bisa dibeli di Toko mulai besok pagi." Selesai = `BukaCerita(id)`.
- `DataCerita` + `hari`, `tokoh`, `dialog[]`. Aset `Resources/Cerita/Event_H2` (Bang Udin/ojek: Kacang & Ayam), `Event_H4` (Bu Ijah: Selai & Kornet), `Event_H7` (Pak Karto/petani: Daging & Telur Bebek). Dialog = **draf Claude**, boleh diganti user. Tampil juga di aplikasi Cerita HP-ku (`Putar` masih hanya log).
- `DataItemToko`: `tahapSyarat` → `hariSyarat` (FormerlySerializedAs) + `ceritaSyarat`; `Terkunci` = hari belum sampai ATAU cerita belum dilihat. Harga topping = `hargaDasar` (sekarang 50rb/80rb/120rb untuk H2/H4/H7). Kartu: "Buka di Hari N". `DataTugas.tahapSyarat` → `hariSyarat` (MisiTahap 1/4/8; tab berlabel "Utama").
- `DataDapurTelur.stokPerHari` {8,8,8,10,10,10,10,12,12,12}; `Wajan.Hari` = `DataPemain.HariIni`.
- Menu Pagi: `TombolMain` → `PanelPilihHari` (`PilihHariUI`: grid 6 kolom, kartu `KartuHari` = Judul, Bintang1-3, Gembok; kartu "Hari N" tambahan sesudah H10) → kartu → `MainMenuManager.MulaiGame`. Bintang `Art/UI/ui_bintang_isi|kosong.png` (dipotong dari lencana Bagus).
- Dites di Play lewat MCP (event H2 → Kacang/Ayam terbuka, tutup hari 2 bintang, Lanjut → MainMenu, daftar hari 1–3 terbuka). Simpanan user dipulihkan (sekarang versi 2, Hari 1). **Belum dicoba pemain**: target uang, teks dialog, letak panel.

## Sisa pekerjaan yang dibereskan (6 Des 2026, keputusan user)
- **Wadah terkunci**: wadah bahan (dapur telur) & topping (dapur manis) yang barang Toko-nya belum dimiliki → redup (`GembokWadah.Redup`) + gembok kecil (`ui_gembok`, field `spriteGembok` di tiap `WadahBahan`/`WadahTopping`); ketuk = "Belum punya X. Beli di Toko dulu". Dicek sekali di `Start`. `Pesanan.Tersedia(JenisTopping)` sekarang public. Topping manis: gembok di gambar topping, kotak `kotak` ikut redup.
- **Buang martabak**: keputusan user = cukup rugi bahan, uang tidak kembali (sudah begitu; tidak diubah).
- **Pesanan manis 4/6/8 potong** (`DataPesanan.pilihanPotong`, sama dengan telur): kalimat "dipotong empat/enam/delapan", kertas "Potong N", nilai potong = pas 1 / salah jumlah 0,3 / belum 0 ("Potongannya salah"). Garis bantu pisau manis = potong/2 − 1 tegak + 1 mendatar, mengikuti pesanan pelanggan dapur manis (`AntreanPelanggan.PelangganUntukDapur`).
- **SFX berbasis slot**: `enum Suara` (26 kejadian) + `DataSuara` (`Assets/Resources/DataSuara.asset`, tiap slot: `fileDisarankan`, `klip[]` acak, volume) → `DataSuara.Putar(Suara.X)` lewat `AudioManager.PlaySfx`. **Semua slot masih kosong** — user mengisi file (CC0, mis. Kenney/Freesound). Urutan enum jangan diubah (indeks aset). Kait: pelanggan datang/kabur/bayar/kecewa, uang kurang (`DataPemain.Belanja`), ambil bahan/kulit, bahan & telur ke mangkuk, gumpalan pecah, rata, tuang (mangkuk & teko), minyak, goreng pas/balik/gosong/matang, potong (kedua dapur), kotak tutup (kedua dapur), buang (`TongSampahInteraksi.AnimasiTelan`), tabur gula, oles mentega (sekali), lipat, beli Toko, baris dialog, tutup hari.
- **Tab Misi** "Per Tahap" → "Utama" (`PanelHPku.prefab`).
- **Putar ulang Cerita**: `DialogCerita` jadi prefab `Prefabs/UI/DialogCerita.prefab`, terpasang di GamePlay & MainMenu; `CeritaUI.Putar` → `DialogCerita.Putar(c, ulang: true)` (tanpa baris "bisa dibeli"); cerita tanpa dialog (Cerita01/02) masih log.

## Dapur manis seperti dapur telur + jam + pilih pelanggan (6 Des 2026, branch `fixing-setengah-tidur`)
- **Masak manis = minigame tekan** (keputusan user: sama dengan dapur telur, gula tetap). `WajanMasakController`: sesudah meratakan, sutil menyapu bar; klik wajan/martabak atau Spasi (hanya saat dapur manis tampil). Hijau +1, merah = tanda gosong (`MartabakSurface.TandaGosong`), 2 merah = gosong, tidak ditekan = tidak gosong sendiri. Angka per hari di komponen (`hijauPerHari`, `sapuanPerHari`, `lebarHijauPerHari`, `lebarMerah`, sama dengan `DataDapurTelur`). Upgrade Panggangan Manis (`KaliMasakManis`) sekarang **melebarkan zona hijau**. Zona merah kiri disalin dari `Merah` saat Awake; baris titik `Titik` dibuat dari kode di bawah bar. Bar hanya tampil selama minigame. Martabak tidak bisa diangkat selama digoreng.
- Sarang bertambah tiap hijau (`ProgresSarang` = hijau/(target−1)); gula pas saat ≥ `sarangPasGula` sampai `toleransiGulaSesudahMatang` dtk sesudah matang; telat turun ke 0,4 selama (`waktuKeGosong` − `waktuKeMatang` − toleransi). Timer lama hanya dipakai untuk angka itu.
- 1 tanda merah + matang = agak gosong: `RingkasanMartabakDikemas.tandaGosong` → `KotakSiap.Martabak.tandaGosongManis` → `Pesanan.NilaiManis` matang 0,6, alasan "Agak gosong".
- **Pisau manis**: `PisauController` membaca pointer sendiri selama dipegang; seretan boleh mulai di mana saja di area kerja (induk martabak) seperti `AreaPotong`. `MartabakSurface` tidak lagi meneruskan seretan pisau. Pisau tetap dipegang sesudah memotong.
- **Jam** (permintaan user, menggantikan larangan ubah `GameClock`): field `menitNyataPerHari` (10) menggantikan `realSecondsPerGameHour` → 1 jam gim ≈ 54,5 dtk. Angka lama di scene (3) tidak dipakai lagi.
- **Pilih pelanggan**: ketuk pelanggan tanpa kotak dipilih = `AntreanPelanggan.Pilih` → pesanan itu dibuat dulu (pelanggan target disorot membesar bila antre > 1). Kotak yang dikemas menandai pemiliknya (`Pelanggan.SudahDibuatkan`, lewat `KotakSiap` → `CatatKotakDibuat`); kotak yang diserahkan ke orang lain melepas tanda pelanggan bertanda terakhir (`RapikanTanda`). `AreaPotong` memakai `PelangganUntukDapur(Telur)`.
- Belum dites di Play.

## Mode Rush di HP-ku (6 Des 2026, belum dites di Play)
- **MAIN!** sekarang langsung `MainMenuManager.MulaiGame` (mode cerita, hari terjauh). Sambungan tombol di `MainMenu.unity` diganti dari `PilihHariUI.Buka`.
- `PanelPilihHari` + `PilihHariUI` = aplikasi **Mode Rush**: dipasang dari `MainMenuManager.Start` → `PilihHariUI.PasangKeHp()` saat runtime (dipindah ke `LayarHP`, diperkecil agar muat, judul "Mode Rush"; ikon `IkonModeRush` = salinan ikon pertama di `BerandaHP`, gambar bintang). Hierarki scene/prefab tidak diubah. Kembali = beranda HP (`HPkuUI.KembaliKeBeranda`).
- `GameModeManager` (static): `IsRushMode`, `HariRush`, `MulaiRush`, `KeModeNormal` (dipanggil `MainMenuManager.Awake` dan `PanelTutupHari.Lanjut`). `DataPemain.HariIni` = hari Rush saat Rush (kesulitan wajan & stok ikut).
- Progres Rush terpisah: `DataPemain.rushTerbuka`, `bintangRush`, `SelesaiRush` (selesai hari N = buka N+1, maks 10).
- Aturan (angka di `DataPesanan`, bagian Mode Rush): jeda datang 1,5–3 dtk, kesabaran turun 2,25x, Sempurna/Bagus = harga × 3, Cukup = × 0,3, Gagal/gosong/kabur = denda harga × 1 (atau `dendaTetapRush`), saldo minimal 0. Teks `teksBayar` hijau "+Rp … (3x!)" / merah "-Rp …" melayang. Tanpa tip di Rush. Suara memakai slot yang ada (`Bayar`, `PelangganKecewa`, `PelangganKabur`).
- Akhir hari Rush: `PanelTutupHari.TampilRush`, bintang dari pendapatan (bayaran − denda) vs `HariGim.targetRushPerHari` (300rb..570rb, tebakan). Event cerita tidak diputar saat Rush.

## Riwayat pendapatan di akhir hari santai (6 Des 2026, belum dites di Play)
- Keputusan user: riwayat pendapatan tiap hari + total semua hari. `DataPemain.pendapatanHari` (indeks 0 = hari 1, -1 = belum selesai; main ulang menimpa), `CatatPendapatanHari` dipanggil di `PanelTutupHari.Tampil` (sebelum Lanjut), `TotalPendapatan()` = jumlah semua hari.
- GamePlay `PanelTutupHari`: `Kartu` 1500×800; bintang, `Rincian`, `TombolLanjut` digeser ke kolom kiri (x −340). Baru: `StrukRiwayat` (Image `Art/UI/Pesanan/struk_riwayat.png`, 440×625 di (370, −20)) → `JudulRiwayat`, `IsiRiwayat` (TMP, maks 7 baris; hari lama digabung "Hari 1-N"), `IkonRupiah` (`ui_ikon_rupiah`), `TotalPendapatan`. Disembunyikan di Mode Rush.
- `struk_riwayat.png` = salinan `struk_kecil.png` dengan garis abu dihapus (skrip PIL), impor sama.
- `IkonModeRush` (prefab PanelHPku/BerandaHP, nonaktif; dinyalakan `PilihHariUI` di MainMenu). Grid beranda 4 kolom, jarak 40.

## Panel developer F1 (6 Des 2026, belum dites di Play)
- `DevPanel.cs` (IMGUI, dibuat otomatis `AfterSceneLoad` di DontDestroyOnLoad, hanya bila `Debug.isDebugBuild` = Editor/Development Build). F1 buka/tutup, jendela bisa diseret; EventSystem dimatikan selama kursor di atas panel supaya klik tidak tembus.
- Isi: info scene/mode/hari/jam/uang; uang tanpa batas (`DataPemain.UangTakTerbatas`: `BisaBayar` selalu true, `Belanja` tidak memotong, tidak disimpan), +10rb/+100rb/+1jt/jadi 0; akhiri hari (`HariGim.PaksaTutup` → `GameClock.TutupSekarang`, ringkasan muncul walau pelanggan masih ada); maju 1 jam (`GameClock.MajuJam`); pelanggan datang (`AntreanPelanggan.DatangkanSekarang`); timeScale 0,5–8x; buka semua hari cerita & Rush (`DataPemain.DevBukaSemuaHari`); ke Menu Pagi.

## Skrip utama
- `Assets/Scripts/`: `Stasiun`, `AntreanPelanggan`, `Pelanggan`, `Pesanan`, `BalonChat`, `HpPesanan`, `KotakDiMeja`, `DekorasiMeja`, `DapurManis`, `AudioManager`, `MainMenuCarMotion`.
- `Assets/Scripts/DapurTelur/`: `Dapur` (tanpa kode geser), `PeganganDapur`, `BakiAdonan`, `WadahBahan`, `MartabakTelur`, `MangkukKocok` (baru), **`LayarKocok`** (baru), `Pengocok` (ketuk = buka layar kocok), `BotolMinyak`, `Wajan`, `AreaPotong` (tanpa oper-seret ke ScrollRect), `Pisau`, `KotakMartabak`, `KotakSiap`, `PesanDapur`, `AnimasiSpriteUI`, **`TempatSampah`** (baru).
- `Assets/Scripts/Gameplay/` (dapur manis): `MartabakSurface`, `MartabakPrepTypes`, `ToppingPrepManager`, `WadahTopping`, `WajanMasakController` (rasio ukuran martabak), `PisauController`, `KotakPembungkusController`, `TekoAdonanController` (klik = tuang, jadi genangan), **`TaburGulaController`** (baru, toples gula), `KitchenPanController` (terkunci), `TongSampahInteraksi` (muncul saat diseret), dll.
- `Assets/Scripts/Data/`: `DataDapurTelur`, `DataPesanan`, `DataPelanggan`, `DataItemToko`, `DataPemain` (JSON di PlayerPrefs, versi 2 + migrasi).
- Editor: `AturImporAsetUI` (menu **Juragan Martabak/Atur Impor Aset UI**).

## Aset & data
- Data: `Assets/Data/DataDapurTelur.asset`, `DataPesanan.asset`, `Data/Pelanggan/*.asset` (13 tokoh anime aktif + 12 lama nonaktif), `Resources/ItemToko/*.asset`.
- Art: `Art/Gameplay/DapurTelur/...` (+ `latar_dapur_telur.png`; `lantai_dapur.png` lama tidak dipakai lagi tapi belum dihapus), `Art/Gameplay/MejaDepan/`, `Art/Makanan/martabak_a_*`, `Sprites/Toppings/Sweet/`, `Art/Karakter/Pelanggan/`, `Art/UI/Pesanan/`, `Art/Bgm/`.

## Sisa kedua (6 Des 2026, keputusan user)
- **Kotak di meja depan**: `KotakDiMeja` sekarang membuat satu Image per isi `KotakSiap.Daftar`, berjajar (jarak 320) dengan label "Telur"/"Manis" (font di-serialize). Ketuk kotak = pilih, ketuk pelanggan = `KotakDiMeja.I.Ambil()`. Image objek aslinya hanya cetakan. Ketukan pakai `KotakMejaKlik` (dibuat dari kode, satu file dengan KotakDiMeja).
- **Buang bahan dipegang**: tong dapur telur (`TempatSampah`, field `data` = DataDapurTelur) dan dapur manis (`TongSampahInteraksi`) juga muncul saat memegang bahan/topping; ketuk = bahan ditelan tong dan **harga satu bahan/taburan dipotong** (rugi bahan). Klik kanan/Esc tetap batal gratis.
- **Potret tokoh event**: `DataCerita.potret` (frame mulut tutup/sedikit/lebar), kosong = sprite tenang pelanggan. Prompt GPT di `PromptGPT/Event/01..03` (hasil ke `Assets/temp/event/`), belum ada gambarnya.
- **Angka** (hitungan: 1 hari = 11 jam × 45 dtk ≈ 8 mnt; pesanan ±60–80 dtk → pemula ±5, mahir ±9 pesanan; untung bersih ±17–20 rb per pesanan):
  - Modal awal simpanan baru Rp 50.000 (sebelumnya Rp 0 → pemain baru tidak bisa beli adonan).
  - Target untung 3 bintang H1–H10: 80/90/100/110/120/130/140/150/160/170 rb (2 bintang = 60%). Di scene GamePlay juga.
  - Jeda pelanggan 20–35 dtk (dari 12–22; ±15 pelanggan/hari, tetap ada yang kabur).
  - Toko: topping H2 50 rb, H4 80 rb, H7 120 rb; alat dasar Panggangan 60 rb, Wajan 60 rb, Papan 40 rb (harga = dasar × (level+1)); dekorasi 60 rb + 30 rb per dekorasi yang sudah dibeli.
  - Kesabaran 150 dtk, tip maks 5 rb, takaran: tidak diubah.

## Belum dikerjakan / diketahui
- Gambar tokoh event belum ada (prompt siap). File SFX belum ada (slot kosong).
- Angka di atas hasil hitungan kasar, belum diuji main dengan jam 45 dtk/jam (scene masih 3 dtk/jam untuk tes).

## Tips tes lewat Unity MCP
- `execute_code` CodeDom C# 6 (tanpa fungsi lokal; namespace lengkap). **Jangan pakai `action: replay` dengan indeks tebakan** — pernah tak sengaja menjalankan Play.
- Play: `isPaused = true` di satu panggilan, lalu `EditorApplication.Step()` (1 Step = 0,02 dtk) di panggilan berikutnya. `Step()` berkali-kali dalam satu panggilan juga jalan, tapi memunculkan error "PlayerLoop internal function has been called recursively" — itu efek cara tes, bukan bug game.
- Jendela Unity tidak fokus: `Screen` 640×480, raycast EventSystem tidak bisa dites → klik pakai `ExecuteEvents.Execute`, metode privat lewat reflection. Menaruh martabak uji: `Instantiate(prefabMartabak)` dari `BakiAdonan` (jangan klik baki — memotong uang), set `Keadaan` lewat reflection.
- Scene yang tidak terbuka bisa diedit dengan `EditorSceneManager.OpenScene(..., Additive)` → ubah → `SaveScene` → `CloseScene`. Cek dulu `isDirty`: menyimpan scene ikut menyimpan perubahan user yang belum disimpan.
- **Pratinjau canvas**: ekspor tiap Image aktif (`nama|path sprite|rect sprite|preserveAspect|4 sudut koordinat canvas`) ke `images.txt`, lalu `python -I .claude/render_kanvas.py <folder images.txt> <root project> <nama.jpg>` (PIL, affine).
- Kalau tes mengubah uang pemain, kembalikan saldo (simpanan user, jangan `HapusSemua`).

## Toko: barang terbuka lewat Mode Rush
- `DataItemToko.rushSyarat` (> 0) menggantikan syarat hari: barang terbuka setelah Rush Hari N selesai (`DataPemain.RushSelesai` = jumlah hari Rush yang punya bintang). Teks kartu: "Selesaikan Rush Hari N" (`TeksSyarat`, TMP auto-size 18–28).
- Ayam & Kacang = Rush 1, Kornet & Selai = Rush 3, Daging & Telur Bebek = Rush 6 (atur di `Assets/Resources/ItemToko/Topping_*.asset`).
- Setelah terbuka, tombol Beli aktif hanya kalau uang cukup. Urutan kartu memakai `UrutanSyarat`.
- Kalimat cerita di `DialogCerita.KalimatBuka` menyebut hari Rush yang diperlukan.
- Uji cepat: F1 → "Buka semua hari + barang Toko".
- Panel dev juga punya "Reset semua data" (klik 2× dalam 3 detik): `DataPemain.HapusSemua()` lalu kembali ke MainMenu.

## Atur Dekorasi (scene sendiri)
- Main Menu: `Canvas/TombolDekorasi` (+ logo `IkonDekorasi`, sprite `Art/MainMenu/ui_tombol_dekorasi.png` & `ui_ikon_dekorasi.png`) → `MainMenuManager.BukaDekorasi` → scene `Assets/Scenes/AturDekorasi.unity` (terdaftar di Build Settings).
- Scene AturDekorasi: Main Camera, Global Light 2D, EventSystem, `Canvas/PanelAturDekorasi` (komponen `AturDekorasiUI`).
  - `Pratinjau` (skala 0.64, RectMask2D) = salinan Background GamePlay + 7 dekorasi + `Zona*` penanda HUD GamePlay (posisi zona diperkirakan dari tangkapan layar).
  - `MenuDekorasi` (sprite `Art/UI/Dekorasi/ui_menu_dekorasi.png`) = "Dekorasi Milikku": `IsiMenu` (HorizontalLayoutGroup) berisi kartu dari `TemplatKartu` (nonaktif; anak Ikon/Nama/Status) untuk tiap dekorasi yang dimiliki. Ketuk kartu = pasang/lepas; barang ber-slot (Garam/Sambal) saling menggantikan.
  - Seret dekorasi terpasang (`DekorGeser`) untuk memindahkan. Simpan (posisi + daftar terpasang, lalu ke MainMenu) / Atur Ulang (reset: semua dekorasi dilepas ke menu + posisi bawaan; berlaku setelah Simpan) / Kembali (tanpa simpan).
- Data: `DataPemain.dekorTerpasang` (beli di Toko = belum terpasang) dan `posisiDekor` (posisi lokal Background GamePlay; tanpa entri = posisi bawaan). Simpanan baru / lama (`versiDekor` < `VersiDekor`): hanya barang gratis awal (Garam & Merica) yang terpasang; dekorasi yang sudah dibeli masuk menu. `DataItemToko.Dipakai` dekorasi = dimiliki && terpasang; tombol Pakai di Toko (barang ber-slot) = `PasangDekor`. Bonus kesabaran dekorasi hanya dari dekorasi berbayar yang terpasang.
- `DekorasiMeja` (GamePlay) menampilkan dekorasi terpasang di posisi tersimpan lewat `acuan` (kosong = induk MejaDepan = Background).
- Kalau posisi bawaan dekorasi di GamePlay diubah, samakan juga salinannya di Pratinjau (posisi bawaan untuk Atur Ulang diambil dari Pratinjau).
- Transisi kamera (`Scripts/UI/TransisiDekorasi.cs`, komponen di `PanelAturDekorasi`, ditautkan ke `AturDekorasiUI.transisi`): masuk scene = pratinjau mulai penuh layar (skala 1.1) lalu meluncur mundur sambil berayun ke posisi editor (0.9 dtk, smootherstep), bingkai muncul menjelang akhir, judul/petunjuk/tombol/menu meluncur dari tepi layar terdekat berurutan. Simpan/Kembali = kebalikannya + layar meredup lalu pindah scene. Tirai transparan memblokir input selama transisi. Semua angka bisa diatur di Inspector.

## Pelanggan Dinda (gaya anime)
- Sheet asli: `Assets/temp/pelanggan/pelanggan_remaja_belanja_sheet.png` (Dreamina AI, transparan; prompt `13_remaja_belanja` di PROMPT_ASET_PELANGGAN.md). Watermark "AI" & garis tepi putih sisa penghapus latar dibuang.
- Baris 1–2 di sheet hanya sampai dada, jadi semua 12 frame = kepala sel masing-masing (diselaraskan otomatis) + badan acuan dari baris 3 kolom 1, disambung di leher (y 318 sel). Frame 384x512 seperti pelanggan lain.
- `Art/Karakter/Pelanggan/remaja_belanja_01..12.png`; `Data/Pelanggan/remaja_belanja.asset` (nama "Dinda"): tenang 01–03, kedip 04, senang 05–07, kesal 09–11, kedipSenang 08, kedipKesal 12.
- **Sementara hanya Dinda yang datang**: `AntreanPelanggan.tokoh` (GamePlay) berisi Dinda saja. 12 pelanggan lama dinonaktifkan (asetnya tetap ada di `Data/Pelanggan/`); untuk memakainya lagi tambahkan kembali ke daftar `tokoh` di Inspector AntreanPelanggan. Guid lama: 8e3b5985493f3dd4095b2c72301d5fd5, d0343bd570bf836429ac1ea6c11cae4a, 2019e589e29cf6648b624ecd748d7ee5, 2d948bb848e78fd44ab1cd0ee439818d, d78f67c5832b27a4095a9848ff603670, fcdc4710816132545bb155c719a4a275, 93986d9bcacf2eb4585708ebd1841e66, 8b165dac92696a44e881e92a7c5ce9ff, 11488b9d61229544a9b14fd040d16d54, e623d6aadfd89d546b30a1aeb6a1453b, 62bfcf4ec39cce4418bf23cde97742fe, 01f38fb4816a1cf41a20039a4adaab9f.

## Pelanggan anime (13 tokoh)
- Frame di `Art/Karakter/anime/<id>_01..12.png` (384x512, transparan), data di `Data/Pelanggan/<id>.asset`, sheet asli di `temp/pelanggan/pelanggan_<id>_sheet.png`.
- Tokoh: Dinda (`remaja_belanja`), Mbak Sari (`sari`), Raka (`raka`), Nayla (`nayla`), Juna (`juna`), Putri (`putri`), Kirana (`kirana`), Oma Lastri (`oma_lastri`), Salsa (`salsa`), Dimas (`dimas`), Bayu (`bayu`), Laras (`laras`), Abah (`abah`, bapak berpeci + celemek). Semua terdaftar di `AntreanPelanggan.tokoh`; 12 pelanggan lama tetap nonaktif.
- Urutan frame sama untuk semua sheet 4x3: baris 1 tenang (tutup, setengah, lebar, pejam=kedip), baris 2 senang (... pejam=kedipSenang), baris 3 kesal (... pejam=kedipKesal).
- Dinda diganti ke sheet baru (`pelanggan_remaja_belanja_sheet_v2.png`, gaya dada-ke-atas seperti tokoh lain); nama file & guid frame tetap. Sheet lama masih ada di `temp/pelanggan/`.
- Dimas juga diganti ke sheet baru (`pelanggan_dimas_sheet_v2.png`); nama file & guid frame tetap.
- Putri juga diganti ke sheet baru (`pelanggan_putri_sheet_v2.png`); nama file & guid frame tetap.
- Pemotongan (skrip Python di luar proyek): sel dipotong di celah kosong / tepi bawah dada bila tokoh bersentuhan, bintik & potongan tokoh tetangga dibuang, kepala tiap sel diselaraskan otomatis (geser + skala) ke sel 1 supaya kepala tidak melompat saat ganti ekspresi; dasar dada di dasar frame (tertutup meja).

## Ekspresi pelanggan
- `Scripts/EkspresiPelanggan.cs` (komponen di root prefab `Pelanggan`, dipanggil dari `Pelanggan.cs`) menggerakkan `Tubuh` & memunculkan stiker simbol (anak Tubuh, dibuat saat jalan):
  - datang: turun dari atas lalu mendarat (squash); diam: napas pelan; bicara: memantul kecil mengikuti mulut.
  - kesabaran < 35%: tetes keringat + napas cepat; < 25%: wajah diam jadi cemberut (frame kesal); < 15%: urat marah berdenyut + goyang tiap ±2 detik.
  - reaksi: Sempurna = lompat 2x + hati + kilau; Bagus = lompat 2x + kilau; Cukup = angguk; Gagal/kabur = goyang + urat marah + uap.
  - setelah bicara reaksi, wajah ditahan di `kedipSenang` (mata terpejam bahagia) / `kedipKesal` ("hmph") bila frame-nya ada di DataPelanggan.
- Stiker orisinal (digambar ulang, bukan dari video contoh): `Art/UI/Emote/emote_hati|kilau|keringat|marah|uap.png`. Posisi (`posisiPipi/Dahi/Atas`, 0..1 dalam kotak Tubuh) & batas kesabaran bisa diatur di Inspector.
- Belum dites di Play Mode (Unity MCP tidak tersambung).

## Cutscene pembuka Hari 1 (7 Des 2026, belum dites di Play)
- Naskah: `Juragan_Martabak_Opening_Script.pdf` dari user (12 baris, Pak Kumis lalu Abah). Data: `Assets/Data/Cutscene/Opening_Day1.asset` (`DialogueSequence`), dibuat menu **Juragan Martabak > Generate Opening Dialogue Asset**.
- SUDAH TERPASANG di GamePlay.unity & `Opening_Day1.asset` sudah ada (ditulis langsung ke YAML, 7 Des 2026). Menu berikut hanya untuk membangun ulang. HUD yang disembunyikan dicari otomatis saat runtime (anak Canvas kecuali `kecualiHud`).
- Bangun ulang: menu **Juragan Martabak > Pasang Cutscene Pembuka di GamePlay** (membuka GamePlay, membangun semua objek & menyambungkan referensi, menyimpan scene; aman diulang). Membuat:
  - `Background/AktorCutscene` (`CutsceneStageController`): `Aktor_PakKumis` & `Aktor_Abah` di tengah, di belakang `MejaDepan`; frame dari `Data/Pelanggan/pak_kumis.asset` & `abah.asset`.
  - `Background/PapanTutup`: papan gantung TUTUP/BUKA (teks TMP). Di luar cutscene mengikuti jam: BUKA saat warung buka, TUTUP setelah tutup.
  - `Canvas/CutscenePembuka` (`OpeningCutsceneManager`) > `Layar` (`DialogueUIController`, penangkap ketukan, kotak dialog, tombol Log/Auto/Skip, `PanelLog`) + `LayarHitam`.
- Skrip: `Scripts/Cutscene/DialogueSequence.cs` (+ `DialogueLine`, enum `Speaker`, `StageAction`, `RautCutscene`, `GerakCutscene`), `CutsceneStageController.cs`, `DialogueUIController.cs`, `OpeningCutsceneManager.cs`; builder `Scripts/Editor/CutscenePembukaBuilder.cs`.
- Diputar sekali per save saat Hari 1 (bukan Rush), ditandai `DataPemain.BukaCerita("opening_day1")`; F1 > Reset untuk melihat lagi (atau matikan `hanyaSekali`). Gim dijeda (timeScale 0) selama cutscene, HUD disembunyikan lewat CanvasGroup.
- Pose: proyek 2D tanpa Animator, jadi tiap baris memakai `raut` (Tenang/Senang/Kesal = baris sheet), `pejamSetelahBicara` (frame kedip; Pak Kumis = kedip sebelah mata) dan `gerak` prosedural. Bila slot tokoh diberi Animator, `animationTrigger` juga dikirim.
- Blip suara dibuat otomatis (nada Pak Kumis lebih rendah); `voiceCueSfx`/`customSfx` per baris & `bgmCutscene` opsional (belum ada klipnya).
- `OnCutsceneCompleted` (UnityEvent) tersambung ke `TutorialAbahManager.Mulai` (lihat bagian tutorial). Akhir cutscene papan dibalik jadi BUKA, kecuali tutorial menahannya (`OpeningCutsceneManager.TahanPapan`).
- Seni UI orisinal (PIL): `Art/UI/Cutscene/cs_*.png` (kotak/tag/tombol 9-slice) & `mood_*.png` (10 ikon mood).
- Pak Kumis: `Data/Pelanggan/pak_kumis.asset` (guid lama 01f38fb4..., salah satu dari 12 pelanggan lama) isinya diganti ke frame anime `pak_kumis_01..12`; frame lamanya tidak dihapus. Tidak masuk daftar pelanggan `AntreanPelanggan.tokoh`.

## Tutorial "Martabak Pertama Bersama Abah" (7 Des 2026, belum dites di Play)
- Naskah: `Juragan_Martabak_Tutorial_Script.pdf` dari user. Keputusan user: **ikuti dapur sekarang** (tidak ada tombol kompor; tahap kompor jadi penjelasan saja; tetap ada ratakan adonan, minigame tekan zona hijau, tabur gula) dan **topping cokelat saja** (baris susu kental manis dihapus; baris "beli keju, kacang" diganti "kacang, selai" karena keju & cokelat sudah dimiliki dari awal).
- Data: `Assets/Data/Cutscene/Tutorial_Abah.asset` (`TutorialSequence`: beat = baris penjelasan Abah + `langkah` interaktif + teks `petunjuk`; plus 4 dialog reaksi). `{tamu}` diganti nama pelanggan pertama. Bebas diedit di Inspector.
- Objek: kanvas akar baru `TutorialAbah` di GamePlay.unity (Screen Space Overlay, sorting order 6, di atas dapur & semua HUD), ditulis langsung ke YAML: `Redup`, `Penghalang` (`PenghalangTutorial`), `Sorotan/Sorot` + `Panah`, `Panggung/Aktor_Abah` (`CutsceneStageController` sendiri), `Petunjuk` (balon kecil), `Layar` (`DialogueUIController` kedua: Log/Auto/Skip).
- Skrip baru: `Scripts/Cutscene/TutorialSequence.cs` (+ enum `LangkahTutorial`, `BeatTutorial`), `TutorialAbahManager.cs`, `PenghalangTutorial.cs`. Seni orisinal: `Art/UI/Cutscene/tut_sorot.png` (cincin 9-slice) & `tut_panah.png`.
- Alur: setelah cutscene (atau langsung bila cutscene sudah pernah ditonton) -> pindah ke Dapur Manis -> tuang adonan -> ratakan -> tekan hijau sampai bersarang -> tabur gula -> tekan hijau sampai matang -> angkat ke talenan -> oles mentega -> tabur meses cokelat -> lipat -> potong 8 -> kemas -> kembali ke meja -> klik papan TUTUP (berputar jadi BUKA, jam mulai jalan) -> 1 detik kemudian Oma Lastri datang -> serahkan kotak -> Abah pamit -> `OnTutorialCompleted`, ditandai `DataPemain.BukaCerita("tutorial_abah")`.
- Mode penjelasan: Abah besar di kanan + kotak dialog, layar diredupkan, target disorot. Mode interaksi: Abah mengecil ke pojok kanan bawah + balon petunjuk, target berkedip + panah; selain target dikunci `PenghalangTutorial` (`ICanvasRaycastFilter`), ketukan di tempat terkunci = reaksi Abah. Langkah selesai dibaca dari state dapur (bukan event), jadi melipat/memotong lebih dulu tidak bikin macet; martabak dibuang = mundur ke tuang adonan.
- Aturan santai selama tutorial (flag statis, dilepas saat selesai/Skip): `GameClock.Ditahan` (jam berhenti sampai papan dibalik), `AntreanPelanggan.Ditahan` (pelanggan acak tidak datang), `WajanMasakController.ModeTutorial` (tekan merah tidak menambah gosong, memicu reaksi "sabar dulu, Nak"; batas waktu meratakan x4), `WajanMasakController.InputDitahan` (klik/Spasi tidak menekan wajan saat dialog tampil), `Pelanggan.SabarTanpaBatas` untuk tamu pertama.
- Tamu pertama: `AntreanPelanggan.DatangkanKhusus(tokoh, pesanan)`; pesanannya dibuat dari kotak yang baru dikemas (takaran meses, lipat, jumlah potong mengikuti martabaknya), jadi selalu cocok. Ganti tokohnya di field `tamuPertama`.
- Skip di kotak dialog = tutorial langsung selesai (papan dibuka, jam & pelanggan jalan). F1 > Reset untuk mengulang. Posisi Abah/balon (`posPenjelasan`, `posMini`, `skalaMini`) dan syarat langkah (`menteganMinimal`, `mesesMinimal`, `potonganMinimal`) bisa disetel di Inspector `TutorialAbah`.
- Catatan: menu "Pasang Cutscene Pembuka di GamePlay" membangun ulang `CutscenePembuka`; sambungan `OnCutsceneCompleted` -> `Mulai` bisa hilang, tapi tutorial tetap mulai sendiri (`mulaiOtomatis`).

## Mode santai: pelanggan satu per satu (7 Des 2026, belum dites di Play)
- `AntreanPelanggan`: di mode santai maksimal `DataPesanan.maksPelangganSantai` (bawaan 1) pelanggan di meja, berdiri di slot tengah. Jeda `jedaDatangSantai` (bawaan 3-6 detik) baru dihitung setelah meja kosong, jadi pelanggan tidak menumpuk.
- Mode Rush tidak berubah (`maksPelanggan` 3, `jedaDatangRush`). `jedaDatang` lama tidak dipakai lagi.
