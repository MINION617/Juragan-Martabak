# Serah Terima — Juragan Martabak (per 30 Nov 2026)

Dokumen ini untuk melanjutkan di session baru. Isinya hanya yang sudah benar-benar ada di project.

## Project
- Unity 6000.6.3f1, URP 2D, UGUI (Canvas 1920×1080, ScreenSpaceOverlay), TextMeshPro, Input System baru.
- Font: `Assets/Fonts/Fredoka-Bold SDF.asset`. Bahasa kode & nama objek: Indonesia.
- Acuan desain: `GDD_Juragan_Martabak.docx` & `SPEK_TOKO_HPKU.md` (di Downloads), `MEKANIK_DAPUR_TELUR.md` (root repo).
- Domain reload dimatikan → setiap `static` harus di-reset (pola `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` / `OnDestroy`).
- Git: GitHub `MINION617/Juragan-Martabak`. Branch kerja **`prototype-2`** (dibuat dari commit "prototype 1.1", sudah di-push). `main` di GitHub masih di "tambahan" ("prototype 1.1" belum di-push ke main). Ada juga `.plastic/` (Unity Version Control).

## Aturan kerja dari user
- Kerjakan hanya langkah yang diminta; tanya bila ambigu atau soal desain; perbaikan mekanis (rename/typo/pindah file) langsung saja.
- Jangan ubah `MartabakMenu.prefab`, `MartabakMenuBuilder.cs`, `GameClock`, atau scene/prefab yang tidak disebut.
- Jangan commit kecuali diminta. Jangan hapus folder `Assets/temp` (tempat user menaruh aset dari GPT).
- Setelah tiap langkah: kompilasi bersih, ringkasan file, langkah tes manual.
- Gambar dibuat user lewat GPT dari prompt kita (folder `PromptGPT/` + `PROMPT_ASET_*.md`). Jangan unggah screenshot game lain (GPGP) ke GPT; tokoh harus orisinal. Screenshot game lain boleh dipakai user sebagai acuan ukuran/tata letak saja.

## Skill Claude
- Plugin Unity (resmi & awesome-gamedev) sudah dicopot supaya hemat token. Skill yang dipakai ada di `.claude/skills/` project (disalin dari `gamedev-skills/awesome-gamedev-agent-skills`, Apache-2.0, lisensi ikut disalin): `unity-csharp-scripting`, `unity-scriptableobjects`, `save-systems`, `game-feel`, `game-ui-ux`, `audio-design`, `game-docs`. Folder `.claude/` belum di-commit.
- Pasang ulang bila perlu: `claude.cmd plugin install unity@awesome-gamedev-agent-skills` (build-pipeline/build-size) atau `unity@anthropic-plugin-directory` (ui-ugui, sprite atlas, audio mixer, localization).
- PowerShell user memblokir `claude.ps1` → pakai `claude.cmd`.

## Struktur scene (penting)
- **`GamePlay.unity`** = meja depan. Canvas (order 0): `Background` (Luar, LatarT1Dalam, Pelanggan/Slot1-3, MejaDepan + dekorasi + `HpStand` + `KotakMartabak`), `UI` (jam), `HudUang`, `TombolKeDapur`, `Pesan`, `MartabakMenuRoot`, `PanelHPku`.
  - `HudUang`, `Pesan`, `MartabakMenuRoot` punya Canvas override sorting **order 2**; `PanelHPku` **order 3**.
  - `GameManajer`: GameClock, BackgroundLuarSwitcher, ToppingHeldOnly, **AntreanPelanggan**. Canvas punya **Stasiun**.
  - Slot pelanggan: x −520/0/520, y −392; prefab `Pelanggan` 440×585 (1,3× ukuran awal; lebih besar → balon menabrak HUD).
  - `TombolKeDapur` di tengah bawah (anchor bawah, y 4), teks "Buat Martabak Telur/Manis" sesuai pesanan.
  - Meja depan (kiri→kanan): Kasir, ToplesKosong, `HpStand` (x 345), slot bumbu (x 590: `GaramMerica` / `SambalKecap`), `ToplesKerupuk` (x 845). `MejaDepan` punya `DekorasiMeja` (bumbu tampil sesuai barang Toko yang dipakai).
  - `KotakMartabak`: raycast dinyalakan lewat kode + `alphaHitTestMinimumThreshold` 0,1 (tekstur `kotak_tutup_08` Read/Write) supaya area transparan tidak menutupi pelanggan.
- **`DapurTelur.unity`** = dapur telur, Canvas sendiri **order 1** berisi `PanelDapur` (komponen `Dapur`, `PeganganDapur`, `HpPesanan`, CanvasGroup): `Geser` (ScrollRect → `Dapur`: MejaBesar/wadah/baki/Talenan, Kompor/Wajan1, MejaKecil/**Talenan**(820, paling belakang)+AreaPotong+Pisau, MejaWadah/TumpukanKotak, tempat sampah), `TombolKeMeja`, `HpKecil`, `SlipPesanan`, `KertasPesanan`. Tidak ada Camera (pesan "No cameras rendering" saat Play sendiri = normal).
- **`DapurManis.unity`** = dapur manis (Canvas order 1, `PanelDapurManis`: `DapurManis`, `HpPesanan`, ToppingPrepManager, KitchenPanController). `DapurWorldContainer`: background, meja, `KotakPembungkus`, **`Talenan`**(600, raycast mati) tepat di belakang `AreaKerjaMartabak` (230,−88), kompor/`wajan` (`WajanMasakController`), 7 wadah topping (`WadahTopping`), tempat sampah, teko adonan, `Pisau` (`PisauController`).
- `Stasiun` memuat DapurTelur & DapurManis **additive**; dapur hanya disembunyikan (CanvasGroup). `Stasiun.KeDapur()` memilih dapur dari pesanan pelanggan aktif. Rujukan antar scene lewat static: `Stasiun.I`, `Dapur.I`, `DapurManis.I`, `AntreanPelanggan.I`, `PeganganDapur.I`, `KotakSiap`.
- **Selalu Play dari GamePlay.** Build Settings: MainMenu, GamePlay, DapurTelur, DapurManis, SampleScene.

## Alur game yang sudah jalan
1. Pelanggan datang (maks 3, `DataPesanan`, peluang martabak manis `peluangMartabakManis`), menyebut pesanan di balon chat. Kesabaran = panel + wajah + persen.
2. Tombol ke dapur muncul hanya jika ada pesanan yang belum punya kotak.
3. **Dapur telur**: baki → kulit → bahan → telur → pengocok → minyak → wajan → area potong (pegang pisau, tekan-seret, garis bantu + pratinjau, lepas = potong) → kotak → kembali ke meja. Geser dapur: seret, atau **A/D / panah** (`Dapur.Update`, 1500 px/dtk seperti dapur manis).
4. **Dapur manis**: tuang adonan → wajan (mentah→setengah→matang→gosong) → seret ke talenan → topping → potong → seret ke kotak → kembali ke meja.
   - **Topping** (`MartabakSurface` + konfigurasi di `ToppingPrepManager`): selai merah/blueberry/hijau **dioles** (dab lingkaran berwarna `warnaOles`, alpha 0,82, kilap sesekali, di lapisan `OlesLayer` di bawah taburan); keju/meses/kacang **ditabur** (sprite `*_Sprinkle`), pisang pakai `Pisang_Slice.png` + bayangan (`bayangan` per konfigurasi, hanya pisang). Jarak minimum titik sejenis 26 px (tidak menggunung); jumlah titik = takaran untuk `Pesanan` (Sedikit ≤16, Banyak ≥16; satu sisi martabak ≈ 17–20).
   - **Menyatu dengan martabak**: `ToppingLayer` dipipihkan (skala y 0,8), cincin kerak `martabak_a_{matang,gosong}_kerak.png` (`Art/Makanan`) digambar di atas topping (`KerakLayer`; sprite dipasang di `WajanMasakController.spriteKerakMatang/Gosong`).
   - **Potong**: saat pisau diseret muncul 4 garis bantu diameter (8 potong) + garis pratinjau yang berputar mengelilingi pusat mengikuti mata pisau (snap ke garis bantu ≤12°); pisau dilepas di atas martabak = terpotong. Sprite sayatan/garis bantu sama dengan dapur telur (`PisauController.spriteSayatan/spriteGarisBantu`).
   - **Kotak**: martabak diperkecil lewat `localScale` (bukan sizeDelta) supaya topping/kerak/garis potong ikut mengecil.
5. Meja: kotak turun → ketuk kotak, ketuk pelanggan → `Pesanan.Nilai` → grade + bayar + tip → reaksi → pergi.
6. HP meja & HP kecil dapur → HP-ku. **Toko → Dekorasi**: barang ber-`slot` (mis. `BumbuMeja`) punya tombol Pakai/Dipakai; `GaramMerica` gratis (`dimilikiAwal`) & terpakai sejak awal, `SambalKecap` dibeli Rp 100.000. Yang dipakai tersimpan di `DataPemain` (`dipakai`, event `DipakaiBerubah`).

## Skrip utama
- `Assets/Scripts/`: `Stasiun`, `AntreanPelanggan`, `Pelanggan`, `Pesanan` (telur & manis), `BalonChat`, `HpPesanan`, `KotakDiMeja`, `DekorasiMeja`, `DapurManis`, `AudioManager` (BGM + SFX, singleton DontDestroyOnLoad, belum pakai AudioMixer), `MainMenuCarMotion`.
- `Assets/Scripts/DapurTelur/`: `Dapur`, `PeganganDapur`, `BakiAdonan`, `WadahBahan`, `MartabakTelur`, `Pengocok`, `BotolMinyak`, `Wajan`, `AreaPotong`, `Pisau`, `KotakMartabak`, `KotakSiap` (telur & manis), `PesanDapur`, `AnimasiSpriteUI`.
- `Assets/Scripts/Gameplay/` (dapur manis): `MartabakSurface` (topping, kerak, potong), `MartabakPrepTypes` (`KonfigurasiTopping`: `dioles`, `warnaOles`, `bayangan`), `ToppingPrepManager`, `WadahTopping`, `WajanMasakController`, `PisauController`, `KotakPembungkusController`, `NampanAdonanController`, `TekoAdonanController`, `KitchenPanController`, `TongSampahInteraksi`, dll.
- `Assets/Scripts/Data/`: `DataDapurTelur`, `DataPesanan`, `DataPelanggan`, `DataItemToko` (+ `slot`, `Dipakai`, `Pakai()`), `DataPemain` (JSON di PlayerPrefs, belum ada nomor versi).
- Editor: `AturImporAsetUI` (menu **Juragan Martabak/Atur Impor Aset UI**).

## Aset & data
- Data: `Assets/Data/DataDapurTelur.asset`, `DataPesanan.asset`, `Data/Pelanggan/*.asset` (12 tokoh), `Resources/ItemToko/*.asset` (termasuk `Dekorasi_GaramMerica`, `Dekorasi_SambalKecap`).
- Art: `Art/Gameplay/DapurTelur/...` (`Potong/` berisi sayatan & garis bantu), `Art/Gameplay/MejaDepan/`, `Art/Makanan/martabak_a_*` (+ `_kerak`), `Sprites/Toppings/Sweet/` (`*_Held`, `*_Sprinkle`, `Jam_Spread`, `Pisang_Slice`), `Art/Karakter/Pelanggan/`, `Art/UI/Pesanan/`, `Art/Bgm/` (2 BGM + `sfx_button_click`).
- Frame pelanggan (8): 01 tenang tutup, 02 tenang setengah, 03 tenang lebar, 04 kedip, 05 senang tutup, 06 senang buka, 07 kesal tutup, 08 kesal buka.

## Belum dikerjakan / diketahui
- **Daftar SFX per kejadian** (pelanggan datang, balon mengetik, telur pecah, minyak mendesis, pisau, kotak menutup, uang masuk, pelanggan pergi, dll.) — user setuju dibuat, belum dikerjakan.
- `DataPemain` belum punya nomor versi/migrasi (lihat skill `save-systems`).
- Pesanan manis belum punya jumlah potong sendiri (garis bantu selalu 4 = 8 potong).
- Frame tambahan pelanggan (senang/kesal setengah + kedip) belum dibuat user.
- Lencana grade (`ui_grade_*`) masih bertulisan "+REP".
- Kotak di meja tidak terikat ke pelanggan tertentu; hanya satu kotak tampil sekaligus.
- Belum ada: hasil/target level, penutupan sesi.
- `HpPesanan.cs:32` memakai `FindFirstObjectByType` (usang di Unity 6.4+, ganti `FindAnyObjectByType`).
- Angka harga/kesabaran/tip/takaran topping masih tebakan.

## Tips tes lewat Unity MCP
- `execute_code` memakai CodeDom C# 6 (tanpa fungsi lokal, pakai `UnityEngine.Object`, tulis namespace lengkap mis. `UnityEngine.EventSystems.PointerEventData`).
- Play mode: `EditorApplication.isPaused = true` di satu panggilan, lalu `EditorApplication.Step()` (boleh berulang dalam loop) di panggilan berikutnya. 1 Step = 0,02 dtk. Saat di-pause, `Time.deltaTime` = 0 sampai satu Step dijalankan.
- Saat jendela Unity tidak fokus: game tidak berjalan sendiri, `Screen` terbaca 640×480 (raycast EventSystem tidak bisa dites), dan Input System mereset keyboard tiap frame → untuk tes tombol: `QueueStateEvent` + `InputSystem.Update()` lalu panggil `Update` komponen lewat reflection.
- Klik disimulasikan dengan `ExecuteEvents.Execute`; metode privat (mis. `CobaTaburMelimpahDiTitik`, `PerbaruiPratinjauPotong`) bisa dipanggil lewat reflection.
- Screenshot kamera tidak menangkap canvas overlay: ekspor 3 sudut tiap Image (koordinat canvas, ikut rotasi/skala) lalu render dengan PIL (affine). Skrip render ada di scratchpad session lama; buat ulang bila perlu.
- Kalau tes mengubah uang pemain, kembalikan saldo (terakhir terlihat Rp 87.800 & SambalKecap sedang dipakai — simpanan user, jangan `HapusSemua`).
- Scene yang terbuka sering sudah "dirty" setelah keluar Play; menyimpan scene ikut menyimpan perubahan user yang belum disimpan.
