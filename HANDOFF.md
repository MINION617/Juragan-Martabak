# Serah Terima — Juragan Martabak (per 29 Nov 2026)

Dokumen ini untuk melanjutkan di session baru. Isinya hanya yang sudah benar-benar ada di project.

## Project
- Unity 6000.6.3f1, URP 2D, UGUI (Canvas 1920×1080, ScreenSpaceOverlay), TextMeshPro, Input System baru.
- Font: `Assets/Fonts/Fredoka-Bold SDF.asset`. Bahasa kode & nama objek: Indonesia.
- Acuan desain: `GDD_Juragan_Martabak.docx` & `SPEK_TOKO_HPKU.md` (di Downloads), `MEKANIK_DAPUR_TELUR.md` (root repo).
- Domain reload dimatikan → setiap `static` harus di-reset (pola `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` / `OnDestroy`).

## Aturan kerja dari user
- Kerjakan hanya langkah yang diminta; tanya bila ambigu atau soal desain; perbaikan mekanis (rename/typo/pindah file) langsung saja.
- Jangan ubah `MartabakMenu.prefab`, `MartabakMenuBuilder.cs`, `GameClock`, atau scene/prefab yang tidak disebut.
- Jangan commit kecuali diminta. Jangan hapus folder `Assets/temp` (tempat user menaruh aset dari GPT).
- Setelah tiap langkah: kompilasi bersih, ringkasan file, langkah tes manual.
- Gambar dibuat user lewat GPT dari prompt kita (folder `PromptGPT/` + `PROMPT_ASET_*.md`). Jangan unggah screenshot game lain (GPGP) ke GPT; tokoh harus orisinal.

## Struktur scene (penting)
- **`GamePlay.unity`** = meja depan. Canvas (order 0): `Background` (Luar = latar luar lama, LatarT1Dalam, Pelanggan/Slot1-3, MejaDepan + dekorasi + `HpStand` + `KotakMartabak`), `UI` (jam), `HudUang`, `TombolKeDapur` ("Buat Martabak Telur"), `Pesan`, `MartabakMenuRoot`, `PanelHPku`.
  - `HudUang`, `Pesan`, `MartabakMenuRoot` punya Canvas override sorting **order 2**; `PanelHPku` **order 3**.
  - `GameManajer`: GameClock, BackgroundLuarSwitcher, ToppingHeldOnly, **AntreanPelanggan**.
  - Canvas punya **Stasiun** (pindah meja/dapur).
- **`DapurTelur.unity`** = dapur, Canvas sendiri **order 1** berisi `PanelDapur` (komponen `Dapur`, `PeganganDapur`, `HpPesanan`, CanvasGroup): `Geser` (ScrollRect → `Dapur`: MejaBesar/wadah/baki/talenan, Kompor/Wajan1, MejaKecil/AreaPotong+Pisau, MejaWadah/TumpukanKotak, tempat sampah), `TombolKeMeja`, `HpKecil` (kiri bawah), `SlipPesanan` (pojok kiri atas), `KertasPesanan`.
- `Stasiun.Awake` memuat DapurTelur **additive**; dapur hanya disembunyikan (CanvasGroup), jadi wajan & pelanggan tetap jalan. Rujukan antar scene lewat static: `Stasiun.I`, `Dapur.I`, `AntreanPelanggan.I`, `PeganganDapur.I`, `KotakSiap`.
- **Selalu Play dari GamePlay.** DapurTelur dibuka sendiri hanya untuk menyunting (tidak ada EventSystem).
- Build Settings: MainMenu, SampleScene, GamePlay, DapurTelur.

## Alur game yang sudah jalan
1. Pelanggan datang (maks 3, `DataPesanan`), menyebut pesanan di **balon chat** (teks huruf demi huruf, mulut bergerak; ketuk balon → teks penuh, berhenti bicara 1 dtk kemudian). Kesabaran = panel + wajah + persen di atas kepala.
2. Tombol "Buat Martabak Telur" muncul hanya jika ada pesanan yang belum punya kotak → pindah ke dapur.
3. Dapur: ketuk baki (bayar adonan) → kulit → wadah bahan (bayar per porsi, gundukan 8 frame naik; bahan tetap terpegang) → telur pecah 8 frame → pengocok (aduk & lipat otomatis) → botol minyak (aliran + minyak menyebar, bayar) → wajan (martabak 2,5D, gelembung, bar matang) → area potong (pegang pisau, tekan-seret: arah pertama terkunci, garis pratinjau mengikuti, lepas = potong; garis bantu sesuai pesanan) → kotak (menutup 8 frame, tertarik ke atas) → otomatis kembali ke meja.
4. Meja: kotak turun ke tengah meja → ketuk kotak, ketuk pelanggan → `Pesanan.Nilai` → grade + bayar + tip → reaksi di balon → pergi.
5. Slip pesanan (dapur) → kertas membesar berisi kalimat pelanggan yang sedang dibuat. HP meja & HP kecil dapur → membuka HP-ku (sama dengan main menu).

## Skrip utama
- `Assets/Scripts/`: `Stasiun`, `AntreanPelanggan`, `Pelanggan`, `Pesanan` (acak, kalimat, nilai, grade), `BalonChat`, `HpPesanan` (dapur: HP kecil + slip + kertas), `KotakDiMeja`, `MainMenuCarMotion` (+ menu konteks "Pakai Ukuran & Posisi Sekarang").
- `Assets/Scripts/DapurTelur/`: `Dapur`, `PeganganDapur`, `BakiAdonan` (stok statis antar scene), `WadahBahan`, `MartabakTelur`, `Pengocok`, `BotolMinyak`, `Wajan`, `AreaPotong`, `Pisau`, `KotakMartabak`, `KotakSiap` (data kotak antar scene), `PesanDapur`, `AnimasiSpriteUI`.
- `Assets/Scripts/Data/`: `DataDapurTelur` (durasi, harga bahan, jumlahPotong bawaan), `DataPesanan` (kedatangan, kesabaran, harga jual, tip, rekomendasi porsi), `DataPelanggan` (frame wajah per tokoh).
- Editor: `AturImporAsetUI` (menu **Juragan Martabak/Atur Impor Aset UI** — jalankan setelah menambah sprite; daftar folder di `FolderSprite`).

## Aset & data
- Data: `Assets/Data/DataDapurTelur.asset`, `DataPesanan.asset`, `Data/Pelanggan/*.asset` (12 tokoh).
- Art: `Assets/Art/Gameplay/DapurTelur/{Adonan,Wadah,Isian,Pegang,Alat,Martabak,Kotak,Minyak,Potong}`, `Art/Gameplay/MejaDepan/`, `Art/Latar/latar_dalam_t1.png`, `Art/Karakter/Pelanggan/<kode>_01..08.png`, `Art/UI/Pesanan/` (HP, slip, kertas, kesabaran, balon).
- Prefab: `Assets/Prefabs/Pelanggan.prefab`, `DapurTelur/MartabakTelur.prefab`, UI: `HudUang`, `MartabakMenu`, `PanelHPku`.
- Frame pelanggan (8): 01 tenang tutup, 02 tenang setengah, 03 tenang lebar, 04 kedip, 05 senang tutup, 06 senang buka, 07 kesal tutup, 08 kesal buka.

## Belum dikerjakan / diketahui
- **Frame tambahan pelanggan** (senang/kesal setengah buka + kedip, prompt `prompt_tambahan_4_frame.txt` di `PromptGPT/Pelanggan/<tokoh>/`) belum dibuat user → kalau sudah ada, gabungkan ke `DataPelanggan` (`senang`/`kesal` jadi 3 mulut).
- Lencana grade (`ui_grade_*`) masih bertulisan "+REP" padahal reputasi dihapus.
- Pesanan hanya memakai bahan yang dimiliki di Toko (awal: telur ayam, sosis, daun bawang).
- Kotak di meja tidak terikat ke pelanggan tertentu; hanya satu kotak tampil sekaligus.
- Belum ada: tempat sampah, martabak manis, hasil/target level, penutupan sesi.
- Saldo pemain di simpanan = 0; untuk mencoba tambahkan uang lewat menu DataPemain di editor.
- Angka harga/kesabaran/tip masih tebakan (data, bisa disetel).

## Tips tes lewat Unity MCP
- `execute_code` memakai CodeDom C# 6 (tanpa fungsi lokal, pakai `UnityEngine.Object`, hindari nama variabel bentrok dengan parameter lambda).
- Play mode: panggil `EditorApplication.isPaused = true` di satu panggilan, lalu `EditorApplication.Step()` di panggilan berikutnya (kalau di panggilan yang sama → error PlayerLoop rekursif). 1 Step = 0,02 dtk.
- Klik disimulasikan dengan `ExecuteEvents.Execute(go, PointerEventData, pointerClickHandler)`; seret dengan beginDrag/drag/endDrag.
- Screenshot kamera tidak menangkap canvas overlay; untuk melihat tata letak, ekspor posisi Image lalu render dengan PIL (skrip pratinjau ada di scratchpad session lama, buat ulang bila perlu).
- Kalau tes mengubah uang pemain, kembalikan saldo setelahnya (`DataPemain.TambahUang(-DataPemain.Uang)`).
- Kompilasi kadang tertahan saat jendela Unity tidak fokus → minta user klik jendela Unity.
