# Panduan Sistem Audio & Inventaris SFX — Juragan Martabak (Untuk Claude)

> Dokumen referensi resmi penggunaan audio di proyek **Juragan Martabak**. Baca file ini sebelum menambah, mengubah, atau menyambungkan efek suara (SFX) maupun BGM di skrip Unity.

---

## 1. Arsitektur Audio Proyek

Seluruh audio dikelola terpusat oleh **dua skrip** dan **satu aset ScriptableObject**:

| File | Peran |
|---|---|
| `Assets/Scripts/AudioManager.cs` | Singleton `DontDestroyOnLoad` lintas scene. Mengelola 3 `AudioSource`: `bgmSource` (BGM loop), `sfxSource` (one-shot SFX), dan `sfxLoopSource` (SFX loop seperti desis wajan). Volume disinkronkan tiap `LateUpdate` dari `MartabakMenuUI.MusicVolume` & `MartabakMenuUI.SfxVolume`. `sfxLoopSource` otomatis dibisukan saat `Time.timeScale <= 0f` (jeda/dialog). |
| `Assets/Scripts/Data/DataSuara.cs` | Mendefinisikan `enum Suara` (31 kejadian) dan API statis `DataSuara.Putar`, `DataSuara.PutarBerjeda`, serta `DataSuara.AturLoop`. |
| `Assets/Resources/DataSuara.asset` | Aset data yang memetakan setiap `Suara` ke array `AudioClip[] klip` (dipilih acak tiap kali diputar untuk variasi anti-monoton) dan `volume` (`0..1`). Sudah terisi penuh **31 slot (47 klip WAV)**. |

### Aturan Wajib untuk Claude
1. **JANGAN PERNAH mengubah urutan item di `enum Suara`!** Unity menyimpan slot berdasarkan indeks (`0..30`). Jika butuh SFX baru, **selalu tambahkan di paling akhir enum**, lalu perbarui `Assets/Resources/DataSuara.asset`.
2. **Domain Reload dimatikan** di proyek ini — setiap variabel `static` baru di sistem audio wajib di-reset di `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`.
3. **Gunakan `DataSuara.*` untuk semua SFX gameplay/UI**, bukan membuat `AudioSource` baru di tiap GameObject (kecuali kebutuhan khusus seperti cutscene `voiceCueSfx`/`customSfx`).
4. **Jangan ubah `MartabakMenuUI.cs` / `MartabakMenu.prefab`** untuk pengaturan volume — `AudioManager.LateUpdate()` sudah menanganinya (termasuk mencegah `sfxLoopSource` dianggap sebagai BGM oleh `MartabakMenuUI.ApplyVolumes`).
5. **Pengaturan impor audio di `Assets/Audio/SFX/`:** WAV 44,1 kHz 16-bit Mono, `forceToMono: 1`, `normalize: 0` (loudness sudah diseimbangkan manual; jangan aktifkan normalize agar `DesisWajan` & `DialogBaris` tidak melompat keras), `3D: 0`, `preloadAudioData: 1`. `loadType = DecompressOnLoad (0)` untuk SFX pendek, `CompressedInMemory (1)` untuk `sfx_desis_wajan_loop.wav`.

---

## 2. Cara Memakai Audio di Skrip C#

### A. Memutar SFX sekali jalan (One-Shot)
```csharp
DataSuara.Putar(Suara.Potong);
```
Jika slot memiliki lebih dari 1 klip (mis. `Potong`, `AmbilBahan`, `TaburTopping`, `KocokTelur`), `DataSuara.Putar` otomatis memilih satu klip secara acak.

### B. Memutar SFX berulang saat seret / gosok (Anti-Spam)
Gunakan `PutarBerjeda` agar aksi `OnDrag` / `Update` tidak menumpuk suara tiap frame:
```csharp
private float waktuSuaraTerakhir = -10f;

// Di dalam OnDrag / Update:
DataSuara.PutarBerjeda(Suara.TaburTopping, ref waktuSuaraTerakhir, 0.09f);
```

### C. Memutar SFX berulang terus-menerus (Loop, mis. Desis Wajan)
Gunakan `AturLoop` dengan `this` sebagai pemilik. Karena kedua dapur dimuat *additive* bersamaan, **selalu periksa stasiun aktif** agar suara dapur tidak bocor ke meja depan, dan **wajib matikan di `OnDisable` & `OnDestroy`**:
```csharp
void Update()
{
    bool aktif = adaMartabakDiWajan && (Stasiun.I == null || Stasiun.I.DiDapurTelur);
    DataSuara.AturLoop(this, Suara.DesisWajan, aktif);
}

void OnDisable() => DataSuara.AturLoop(this, Suara.DesisWajan, false);
void OnDestroy() => DataSuara.AturLoop(this, Suara.DesisWajan, false);
```

### D. Tombol UI & BGM
```csharp
// Klik tombol UI (memakai Assets/Art/Bgm/sfx_button_click.wav)
AudioManager.Instance?.PlayButtonClick();

// Ganti BGM tanpa mengulang bila klip sudah berjalan
AudioManager.Instance?.PastikanBgmBerjalan(klipBgmBaru);
```

---

## 3. Inventaris Lengkap 31 Slot `DataSuara` (`Assets/Audio/SFX/`)

Semua file berada di `Assets/Audio/SFX/` dan **sudah terhubung ke `Assets/Resources/DataSuara.asset`**.

### Kategori 1 — Persiapan, Adonan & Mengocok (`01_Persiapan_Adonan/`)
| Indeks | Enum `Suara` | File di `Assets/Audio/SFX/01_Persiapan_Adonan/` | Durasi | Vol | Tipe | Dipanggil di Skrip |
|---:|---|---|---:|---:|---|---|
| 5 | `AmbilBahan` | `sfx_ambil_bahan_01.wav` .. `_03.wav` (3 var) | 0,13 dtk | 0,75 | One-shot | `PeganganDapur.cs`, `ToppingPrepManager.cs`, `Pelanggan.cs`, `OpeningCutsceneManager.cs`, `AturDekorasiUI.cs`, `PilihHariUI.cs` |
| 6 | `AmbilKulit` | `sfx_ambil_kulit.wav` | 0,42 dtk | 0,80 | One-shot | `BakiAdonan.cs` (ketuk baki → kulit melebar) |
| 7 | `BahanMasukMangkuk` | `sfx_bahan_masuk_01.wav` .. `_03.wav` (3 var) | 0,17 dtk | 0,80 | One-shot | `MangkukKocok.cs` (bahan non-telur masuk mangkuk) |
| 8 | `TelurPecah` | `sfx_telur_pecah.wav` | 0,52 dtk | 0,85 | One-shot | `MangkukKocok.cs` (telur ayam/bebek pecah ke mangkuk) |
| 9 | `GumpalanPecah` | `sfx_gumpalan_pecah_01.wav` .. `_03.wav` (3 var) | 0,17 dtk | 0,80 | One-shot | `LayarKocok.cs` (tiap gumpalan pecah) |
| 10 | `AdonanRata` | `sfx_adonan_rata.wav` | 0,58 dtk | 0,85 | One-shot | `LayarKocok.cs` ("Rata!" saat selesai mengocok) |
| 11 | `Tuang` | `sfx_tuang.wav` | 0,78 dtk | 0,80 | One-shot | `TekoAdonanController.cs` (dapur manis) & `MangkukKocok.cs` (tuang ke kulit telur) |
| 28 | `KocokRatakan` | `sfx_kocok_ratakan_01.wav`, `_02.wav` (2 var) | 0,30 dtk | 0,65 | Berjeda (0,22 dtk) | `WajanMasakController.cs` (**khusus** meratakan adonan martabak manis di wajan panas) |
| 30 | `KocokTelur` | `sfx_kocok_telur_01.wav` .. `_03.wav` (3 var, rekaman asli user) | 0,44 dtk | 0,75 | Berjeda (0,24–0,40 dtk) | `LayarKocok.cs` (**khusus** mengocok telur di mangkuk dapur telur) |

### Kategori 2 — Wajan & Memasak / Menggoreng (`02_Wajan_Memasak/`)
| Indeks | Enum `Suara` | File di `Assets/Audio/SFX/02_Wajan_Memasak/` | Durasi | Vol | Tipe | Dipanggil di Skrip |
|---:|---|---|---:|---:|---|---|
| 12 | `Minyak` | `sfx_minyak.wav` | 0,68 dtk | 0,80 | One-shot | `Wajan.cs` (`TuangMinyak`) |
| 13 | `GorengPas` | `sfx_goreng_pas.wav` | 0,36 dtk | 0,85 | One-shot | `Wajan.cs` & `WajanMasakController.cs` (tekan zona hijau) |
| 14 | `GorengBalik` | `sfx_goreng_balik_01.wav`, `_02.wav` (2 var) | 0,32 dtk | 0,80 | One-shot | `Wajan.cs` & `WajanMasakController.cs` (tekan zona kuning) |
| 15 | `GorengGosong` | `sfx_goreng_gosong.wav` | 0,44 dtk | 0,85 | One-shot | `Wajan.cs` & `WajanMasakController.cs` (tekan zona merah) |
| 16 | `Matang` | `sfx_matang.wav` | 0,75 dtk | 0,85 | One-shot | `Wajan.cs` & `WajanMasakController.cs` (target hijau terpenuhi) |
| 20 | `TaburGula` | `sfx_tabur_gula.wav` | 0,60 dtk | 0,75 | One-shot | `WajanMasakController.cs` (`TerimaGula`) |
| 29 | `DesisWajan` | `sfx_desis_wajan_loop.wav` (seamless loop) | 4,50 dtk | 0,42 | Loop (`AturLoop`) | `Wajan.cs` & `WajanMasakController.cs` (aktif hanya selama martabak di wajan & dapur sedang tampil) |

### Kategori 3 — Topping Manis, Lipat, Potong, Kemas & Buang (`03_Topping_Lipat_Potong_Kemas/`)
| Indeks | Enum `Suara` | File di `Assets/Audio/SFX/03_Topping_Lipat_Potong_Kemas/` | Durasi | Vol | Tipe | Dipanggil di Skrip |
|---:|---|---|---:|---:|---|---|
| 17 | `Potong` | `sfx_potong_01.wav` .. `_03.wav` (3 var) | 0,22 dtk | 0,85 | One-shot | `AreaPotong.cs` (telur) & `MartabakSurface.cs` (manis) |
| 18 | `KotakTutup` | `sfx_kotak_tutup.wav` | 0,56 dtk | 0,80 | One-shot | `KotakMartabak.cs` (telur) & `KotakPembungkusController.cs` (manis) |
| 19 | `Buang` | `sfx_buang.wav` | 0,46 dtk | 0,80 | One-shot | `TongSampahInteraksi.cs` (`AnimasiTelan`, dipakai kedua dapur) & `AturDekorasiUI.cs` |
| 21 | `OlesMentega` | `sfx_oles_mentega.wav` | 0,46 dtk | 0,75 | One-shot | `MartabakSurface.cs` (pertama kali oles mentega per martabak) |
| 22 | `Lipat` | `sfx_lipat.wav` | 0,38 dtk | 0,80 | One-shot | `MartabakSurface.cs` (lipat manis) & `MartabakTelur.cs` (lipat otomatis telur) |
| 26 | `TaburTopping` | `sfx_tabur_topping_01.wav` .. `_03.wav` (3 var) | 0,14 dtk | 0,70 | Berjeda (0,09 dtk) | `MartabakSurface.cs` (tabur meses/keju/kacang/pisang) |
| 27 | `OlesSelai` | `sfx_oles_selai_01.wav`, `_02.wav` (2 var) | 0,30 dtk | 0,70 | Berjeda (0,22 dtk) | `MartabakSurface.cs` (oles selai cokelat/stroberi/blueberry) |

### Kategori 4 — Pelanggan, Kasir, Toko, Dialog & Tutup Hari (`04_Warung_Pelanggan_UI/`)
| Indeks | Enum `Suara` | File di `Assets/Audio/SFX/04_Warung_Pelanggan_UI/` | Durasi | Vol | Tipe | Dipanggil di Skrip |
|---:|---|---|---:|---:|---|---|
| 0 | `PelangganDatang` | `sfx_pelanggan_datang.wav` | 0,82 dtk | 0,80 | One-shot | `Pelanggan.cs` (pelanggan masuk antrean) |
| 1 | `PelangganKabur` | `sfx_pelanggan_kabur.wav` | 0,64 dtk | 0,80 | One-shot | `Pelanggan.cs` (kesabaran habis) |
| 2 | `Bayar` | `sfx_bayar.wav` | 0,74 dtk | 0,85 | One-shot | `Pelanggan.cs` (pesanan diterima & dibayar) |
| 3 | `PelangganKecewa` | `sfx_pelanggan_kecewa.wav` | 0,44 dtk | 0,80 | One-shot | `Pelanggan.cs` (grade Gagal) |
| 4 | `UangKurang` | `sfx_uang_kurang.wav` | 0,25 dtk | 0,75 | One-shot | `DataPemain.cs` (`Belanja` saat saldo kurang) |
| 23 | `BeliToko` | `sfx_beli_toko.wav` | 0,50 dtk | 0,80 | One-shot | `DataItemToko.cs` (beli item Toko) & `AturDekorasiUI.cs` (simpan dekorasi) |
| 24 | `DialogBaris` | `sfx_dialog_01.wav`, `_02.wav` (2 var) | 0,16 dtk | 0,45 | One-shot | `DialogCerita.cs` (1× setiap balon dialog cerita baru meletup) |
| 25 | `TutupHari` | `sfx_tutup_hari.wav` | 1,60 dtk | 0,85 | One-shot | `PanelTutupHari.cs` (ringkasan tutup hari santai & Rush) |

---

## 4. Aset Audio Bawaan & Temuan Penting untuk Claude

### A. Aset di `Assets/Art/Bgm/`
- `Assets/Art/Bgm/BGM_Gameplay.mp3` — BGM utama saat ini (nada dasar **C Mayor**, marimba/celesta ceria; semua chime/jingle SFX di `Assets/Audio/SFX/` juga disetel di C Mayor agar harmonis).
- `Assets/Art/Bgm/bgm_dapur_santai.mp3` — BGM santai cadangan.
- `Assets/Art/Bgm/sfx_button_click.wav` — SFX klik tombol UI (dipakai `AudioManager.PlayButtonClick`).

### B. Temuan & Hal yang Perlu Disesuaikan Claude di Unity
1. **⚠ Duplikasi suara potong di Dapur Manis (`PisauController.cs`):**
   - `MartabakSurface.cs:685` sudah memanggil `DataSuara.Putar(Suara.Potong)` saat `Potong(...)` berhasil.
   - Namun `PisauController.cs:233` **masih memanggil `MainkanSuaraPotong()`** (memutar `SliceSFX_Runtime` buatan kode di `AudioSource` lokal yang tidak mengikuti slider SFX).
   - **Tindakan untuk Claude:** Hapus pemanggilan `MainkanSuaraPotong()` di `PisauController.cs` (dan `SiapkanAudioPotong()` / `AudioSource` lokal jika tidak dipakai lagi) supaya hanya `Suara.Potong` (`sfx_potong_01..03.wav`) yang berbunyi bersih dan seragam di kedua dapur.
2. **Perilaku Volume di `AudioManager.cs`:**
   - `sfxSource.volume` disetel ke `MartabakMenuUI.SfxVolume`, dan `PlaySfx` juga mengalikan `skalaVolume * MartabakMenuUI.SfxVolume` di `PlayOneShot` → menghasilkan kurva volume kuadratik (`slider²`), yang cocok dengan rekomendasi skill `.claude/skills/audio-design`.
   - `sfxLoopSource.volume` disetel `Time.timeScale <= 0f ? 0f : skalaLoopSfx * MartabakMenuUI.SfxVolume` di `LateUpdate()`, sehingga otomatis membisukan `DesisWajan` saat Pause atau Dialog Cerita, dan tidak tertimpa `MartabakMenuUI.ApplyVolumes()`.
3. **Audio Cutscene & Tutorial (`DialogueUIController.cs`):**
   - Cutscene pembuka & tutorial Abah memakai `sumberBlip` sendiri per huruf (`BuatBlip()` sintetis) dan field opsional `voiceCueSfx` / `customSfx` per baris di `DialogueSequence`. Jangan tertukar dengan `Suara.DialogBaris` yang dipakai khusus oleh `DialogCerita.cs` (1× per balon dialog event cerita).
4. **Parameter Timing yang Paling Sering Perlu Disetel Saat Playtest:**
   - `LayarKocok.cs:229` — jeda `Suara.KocokTelur`: saat ini `Mathf.Lerp(0.40f, 0.24f, s)` (klip berdurasi `0,44 dtk`). Jika terlalu rapat/tumpang tindih saat menggosok cepat, naikkan batas bawah ke `0.30f–0.34f`.
   - `WajanMasakController.cs:496` — jeda `Suara.KocokRatakan`: saat ini `0.22f` (klip berdurasi `0,30 dtk`).
   - `MartabakSurface.cs:830,835` — jeda `Suara.OlesSelai` (`0.22f`) & `Suara.TaburTopping` (`0.09f`).
   - `DataSuara.asset` — volume `DesisWajan` (`0.42`) & `DialogBaris` (`0.45`) adalah titik awal; setel lewat Inspector `DataSuara.asset` agar tidak menutupi BGM atau *ding* zona hijau.

---

## 5. Checklist Kerja untuk Claude (Saat Menyesuaikan Audio di Unity)

Gunakan skill `.claude/skills/audio-design` + `.claude/skills/unity-csharp-scripting` + Unity MCP:
1. **Verifikasi impor & kompilasi:** Pastikan Unity sudah mengimpor 47 WAV di `Assets/Audio/SFX/`, Console kompilasi bersih, dan ke-31 slot di `Assets/Resources/DataSuara.asset` semuanya terisi `AudioClip` non-null (tidak ada `Missing`).
2. **Bersihkan duplikasi `PisauController.cs`:** Matikan/hapus suara potong runtime lama agar Dapur Manis hanya memakai `Suara.Potong`.
3. **Tes di Play Mode (dari `GamePlay.unity`):**
   - Uji seluruh alur **Dapur Telur** & **Dapur Manis** (cek tidak ada suara putus, kliping, atau spam).
   - Uji `DesisWajan`: nyala hanya saat ada martabak di wajan & dapur sedang terbuka; mati saat pindah ke Meja Depan, saat martabak diangkat/dibuang, dan saat Pause (`timeScale = 0`).
   - Uji slider **Musik** & **Efek Suara** di menu Pengaturan.
4. **Integrasi BGM Baru (bila user sudah menyediakan file):**
   - Tambahkan `[SerializeField] private AudioClip bgmRush;` di `AudioManager.cs` dan pilih `bgmRush` vs `bgmGameplay` otomatis berdasarkan `GameModeManager.IsRushMode` saat masuk `GamePlay` / kembali ke `MainMenu`.
5. **Pembersihan akhir (hanya jika diminta user):** Folder `SFX_Package_Review/` dan `SFX_Package_Review.zip` di root repo (di luar `Assets/`) adalah paket tinjauan sementara dan aman dihapus setelah dites di Unity.
