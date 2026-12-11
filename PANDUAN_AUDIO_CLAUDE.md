# Panduan Integrasi & Penyatuan Audio — Juragan Martabak (Untuk Claude)

> **Dokumen acuan lengkap untuk Claude Code / Claude Desktop (Unity MCP).** Seluruh aset audio (BGM Santai & Rush, 47 SFX Memasak/Warung, dan 15 rekaman suara karakter ElevenLabs) sudah dimasukkan user ke dalam folder `Assets/Audio/`. Tugas utama Claude adalah **menyatukan ketiga lapisan audio ini** agar berjalan mulus, tidak tumpang tindih, nyaman di telinga, dan mematuhi aturan proyek di `HANDOFF.md`.

---

## 1. Inventaris Lengkap Aset Audio di `Assets/Audio/`

### A. BGM (`Assets/Audio/Bgm/`) — *Dipindah dari `Assets/Art/Bgm/`*
| File | Ukuran | Peran Target | Pengaturan Impor Wajib di Unity |
|---|---:|---|---|
| `Cozy_Café_—_Relaxing_Instrumental_Music_Full_Collection-320.mp3` | 19,7 MB | **BGM Utama — Mode Santai, Cerita & Menu Pagi** | **`Load Type: Streaming` (WAJIB, file besar!)**, `Compression: Vorbis (0.7)`, `3D: 0` |
| `studiokolomna-jazz-upbeat-632668.mp3` | 286 KB | **BGM Mode Rush** (`GameModeManager.IsRushMode == true`) | `Load Type: Compressed In Memory`, `Compression: Vorbis (0.85)`, `3D: 0`, pastikan `loop = true` |
| `sfx_button_click.wav` | 8,4 KB | Klik tombol UI (`AudioManager.PlayButtonClick`) | `Decompress On Load`, `3D: 0` |
| `BGM_Gameplay.mp3` & `bgm_dapur_santai.mp3` | 1,5–2,1 MB | BGM lama (cadangan — jangan dihapus sebelum user meminta) | — |

> **Catatan Nama File:** `Cozy_Café_—_...mp3` mengandung karakter non-ASCII (`é` dan em-dash `—`). Unity Windows biasanya bisa membacanya, tetapi bila terjadi masalah build/impor, sarankan atau ganti nama lewat Unity (agar `.meta` tetap sinkron) menjadi `bgm_santai_cozy_cafe.mp3`.

### B. SFX Memasak & Warung (`Assets/Audio/SFX/`) — *Sudah Tersambung Penuh*
Seluruh **47 file WAV** (Mono 44,1 kHz, `normalize: 0`, `3D: 0`, `preloadAudioData: 1`) sudah masuk ke 4 subfolder dan **sudah terhubung ke 31 slot `Assets/Resources/DataSuara.asset`**:
- `01_Persiapan_Adonan/` (18 WAV) — `AmbilBahan` (3 var), `AmbilKulit`, `BahanMasukMangkuk` (3 var), `TelurPecah`, `GumpalanPecah` (3 var), `AdonanRata`, `Tuang`, `KocokRatakan` (2 var, khusus wajan manis), `KocokTelur` (3 var, rekaman asli user).
- `02_Wajan_Memasak/` (8 WAV) — `Minyak`, `DesisWajan` (*seamless loop* 4,5 dtk), `GorengPas`, `GorengBalik` (2 var), `GorengGosong`, `Matang`, `TaburGula`.
- `03_Topping_Lipat_Potong_Kemas/` (12 WAV) — `OlesMentega`, `TaburTopping` (3 var), `OlesSelai` (2 var), `Lipat` (manis & otomatis telur), `Potong` (3 var), `KotakTutup`, `Buang`.
- `04_Warung_Pelanggan_UI/` (9 WAV) — `PelangganDatang`, `PelangganKabur`, `Bayar`, `PelangganKecewa`, `UangKurang`, `BeliToko`, `DialogBaris` (2 var), `TutupHari`.

### C. Suara Karakter ElevenLabs (`Assets/Audio/suara karakter/`) — *Perlu Dipotong & Disambungkan*
Ada **15 file MP3** (`380–545 KB` per file) yang masing-masing merupakan **1 file kompilasi panjang (~20–35 detik)** hasil 1× Generate ElevenLabs berisi **4 kelompok ekspresi berurutan** dipisahkan jeda hening (`...`):
**Urutan isi di dalam tiap MP3:** `(1) Sapa/Pesan` → `(2) Senang` → `(3) Kecewa` → `(4) Marah` *(tiap ekspresi terdiri dari 2 kata singkat + 2 kalimat pendek).*

| File di `Assets/Audio/suara karakter/` | Aset Target (`Assets/Data/Pelanggan/`) | Catatan Khusus |
|---|---|---|
| `abah.mp3` | `abah.asset` | Juga untuk `Tutorial_Abah.asset` & `Opening_Day1.asset` |
| `pak kumis.mp3` | `pak_kumis.asset` | Aktor cutscene `Opening_Day1.asset` |
| `oma lastri.mp3` | `oma_lastri.asset` | Pelanggan + tamu pertama tutorial |
| `Nayla.mp3` & `Nayla Jepanese.mp3` | `nayla.asset` | Ada 2 versi (Indonesia & Jepang) — **konfirmasi ke user** mau pakai yang mana (bawaan: `Nayla.mp3` agar seragam Indonesia) |
| `Dinda.mp3` | `remaja_belanja.asset` | Nama file aset = `remaja_belanja.asset` |
| `mbak sari.mp3` | `sari.asset` | Nama file aset = `sari.asset` |
| `kirana.mp3`, `putri.mp3`, `salsa.mp3`, `laras.mp3` | `<nama>.asset` | Pelanggan wanita aktif |
| `juna.mp3`, `dimas.mp3`, `raka.mp3`, `bayu.mp3` | `<nama>.asset` | Pelanggan pria aktif |

---

## 2. Arsitektur Target agar Semua Suara Menyatu (4 Jalur di `AudioManager`)

Kembangkan `Assets/Scripts/AudioManager.cs` (Singleton `DontDestroyOnLoad`) menjadi **4 `AudioSource` terpisah** agar tiap lapisan audio tidak saling bertabrakan:

| `AudioSource` | Fungsi | Mengikuti Slider | Perilaku Khusus |
|---|---|---|---|
| `bgmSource` | BGM Santai (`bgmGameplay`) / BGM Rush (`bgmRush`) | `MusicVolume` | Crossfade/fade halus (`0,45 dtk`) saat ganti mode; **turun sementara (ducking)** saat `voiceSource` sedang berbunyi |
| `sfxSource` | One-shot SFX (`DataSuara.Putar` & `PlayButtonClick`) | `SfxVolume` | Kurva kuadratik (`slider²`), tanpa mengubah `pitch` global selama `PlayOneShot` |
| `sfxLoopSource` | Loop dapur (`Suara.DesisWajan`) | `SfxVolume` | Otomatis `volume = 0` saat `Time.timeScale <= 0f` (Pause/Dialog); hanya aktif saat berada di dapur |
| `voiceSource` *(BARU)* | Reaksi suara karakter (`PlayVoice`) | `SfxVolume` | **Monofonik (1 suara dalam 1 waktu)** agar dua pelanggan tidak bicara bertumpuk; memicu **BGM ducking** otomatis |

### Aturan Wajib (Jangan Dilanggar)
1. **JANGAN PERNAH mengubah urutan `enum Suara`** di `DataSuara.cs` (indeks `0..30` terikat ke `DataSuara.asset`). Jika menambah enum baru, selalu taruh di paling akhir.
2. **Domain Reload dimatikan** → semua `static` baru wajib di-reset di `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`.
3. **Jangan ubah `MartabakMenuUI.cs` / `MartabakMenu.prefab`** — `AudioManager.LateUpdate()` selalu menyinkronkan volume keempat `AudioSource` sehingga aman dari `MartabakMenuUI.ApplyVolumes()`.
4. **Jangan ubah tata letak scene/UI** yang dilarang di `HANDOFF.md`.

---

## 3. Rencana Eksekusi Bertahap untuk Claude

### Tahap 1 — Pemotongan (*Slicing*) 15 File Suara Karakter
> **PENTING:** Jangan langsung menautkan file `.mp3` mentah berdurasi 30 detik ke `DataPelanggan`! File harus dipotong dulu per kalimat/reaksi.
1. Buat skrip pemotong (Python/Node/MediaFoundation) untuk mendeteksi jeda hening di tiap file `Assets/Audio/suara karakter/*.mp3`, memotong tiap klip reaksi (`0,3–2,5 dtk`), memangkas hening awal/akhir, menormalisasi puncak ke `-1,5 dB`, dan mengekspor sebagai **WAV 44,1 kHz 16-bit Mono** ke folder rapi: `Assets/Audio/Voice/<id_aset>/<id>_sapa_01..wav`, `_senang_01..wav`, `_kecewa_01..wav`, `_marah_01..wav`.
2. Petakan hasil potongan ke 4 kelompok ekspresi berdasarkan urutan naskah (`Sapa` → `Senang` → `Kecewa` → `Marah`). Jika jumlah segmen suatu file tidak pas kelipatan 4, laporkan ke user atau audit durasi segmennya sebelum memetakan.
3. Atur impor WAV hasil potongan: `Load Type: Decompress On Load`, `Force To Mono: 1`, `Normalize: 0`, `3D: 0`.
4. Pindahkan atau biarkan MP3 mentah di `Assets/Audio/suara karakter/` tidak terhubung ke build (atau tanyakan user apakah ingin dipindah ke `Assets/temp/voice_raw/` agar tidak ikut membengkakkan ukuran build!).

### Tahap 2 — Skrip Suara Karakter (`DataPelanggan.cs`, `Pelanggan.cs`, `AudioManager.cs`)
Tambahkan 4 array publik di `DataPelanggan.cs` (jangan hapus field lama):

```csharp
[Header("Suara Ekspresi")]
public AudioClip[] suaraSapa;
public AudioClip[] suaraSenang;
public AudioClip[] suaraKecewa;
public AudioClip[] suaraMarah;
```

1. **`AudioManager.cs`:**
   - Tambah `AudioSource voiceSource` + `public void PlayVoice(AudioClip klip, float skalaVolume = 0.92f)` (hentikan klip lama bila sedang main, putar klip baru).
   - Tambah **BGM Ducking halus** di `SinkronkanVolume()`/`LateUpdate()`: saat `voiceSource != null && voiceSource.isPlaying`, tween faktor ducking menuju `0.45f` dalam `0.08 dtk`; setelah selesai, kembalikan ke `1.0f` dalam `0.35 dtk` (memakai `Time.unscaledDeltaTime` agar tetap mulus saat cutscene/dialog `timeScale == 0`).
   - Tambah `[SerializeField] private AudioClip bgmRush;` dan metode `AturModeBgm(bool rush)` dengan fade halus `0.45 dtk` agar Mode Santai memakai `Cozy_Café` dan Mode Rush (`GameModeManager.IsRushMode`) memakai `studiokolomna-jazz-upbeat-632668`.
2. **`Pelanggan.cs`:** Sambungkan suara karakter tanpa menabrak SFX lain:
   - **Datang / pesan (`Mulai` / `NgobrolLaluPesan`):** putar acak `Tokoh.suaraSapa` dengan jeda kecil `~0,25 dtk` sesudah `Suara.PelangganDatang` (lonceng pintu dulu, baru pelanggan menyapa!).
   - **Grade Sempurna / Bagus (`Layani`):** putar acak `Tokoh.suaraSenang` dengan jeda `~0,18 dtk` sesudah `Suara.Bayar` (*ka-ching* kasir dulu, lalu pelanggan bersorak senang!).
   - **Grade Cukup / Gagal (`Layani`):** putar acak `Tokoh.suaraKecewa`. **Anti-bentrok:** jika `Tokoh.suaraKecewa` terisi, **jangan** putar `Suara.PelangganKecewa` generik di saat yang sama (pakai `PelangganKecewa` hanya sebagai fallback bila karakter belum punya suara).
   - **Kesabaran `< 15%` (sekali per pelanggan!):** simpan flag `bool sudahSuaraMarahTunggu;` (di-reset di `Mulai`), putar `Tokoh.suaraMarah` sekali saat `k < 0.15f` (ketika ikon urat marah muncul).
   - **Kabur (`sisa <= 0f`):** putar `Tokoh.suaraMarah` (dan kecilkan atau jadikan `Suara.PelangganKabur` fallback saja agar tidak tabrakan).
3. **Cutscene (`Opening_Day1.asset` & `Tutorial_Abah.asset`):** Opsional pasangkan klip pendek terpilih `abah` & `pak_kumis` ke `voiceCueSfx` di baris-baris ekspresif (tidak perlu setiap baris agar tidak melelahkan).

### Tahap 3 — Perbaikan Bug & Penyetelan Mix Menyeluruh
1. **Hapus duplikasi suara potong di `Assets/Scripts/Gameplay/PisauController.cs`:**
   - `MartabakSurface.cs:685` sudah memanggil `DataSuara.Putar(Suara.Potong)`.
   - Hapus pemanggilan `MainkanSuaraPotong()` di `PisauController.cs:233` (dan `SiapkanAudioPotong()` / `SliceSFX_Runtime`) agar Dapur Manis tidak memutar dua suara pisau bersamaan.
2. **Hierarki Volume Ideal (Target Balancing):**
   - **Suara Karakter (`Voice`):** `0,90 – 0,95` *(paling jelas, depan)*
   - **SFX Penting (`Matang`, `Bayar`, `Potong`, `GorengPas`, `TelurPecah`):** `0,80 – 0,85`
   - **SFX Interaksi Seret (`KocokTelur`, `KocokRatakan`, `TaburTopping`, `OlesSelai`):** `0,65 – 0,75`
   - **Loop Dapur (`DesisWajan`):** `0,35 – 0,42` *(latar hangat, jangan menutupi BGM/ding)*
   - **BGM (`volumeDasarBgm`):** `0,32 – 0,38` *(turun ke `~0,16` otomatis saat karakter berbicara)*
3. **Cek jeda `PutarBerjeda` saat Playtest:**
   - `LayarKocok.cs:229` (`Suara.KocokTelur`): `Mathf.Lerp(0.40f, 0.24f, s)` — bila terlalu rapat, ubah ke `Mathf.Lerp(0.42f, 0.30f, s)`.
   - `WajanMasakController.cs:496` (`Suara.KocokRatakan`): `0.22f`.
   - `MartabakSurface.cs:830,835` (`OlesSelai` `0.22f`, `TaburTopping` `0.09f`).
4. **Verifikasi akhir lewat Unity MCP:**
   - Cek Console kompilasi bersih tanpa error/warning.
   - Cek `DataSuara.asset` (31 slot terisi lengkap, 0 Missing) dan seluruh 14 `DataPelanggan` terisi klip hasil potongan.
   - Uji `AudioManager` di `MainMenu.unity` & `GamePlay.unity` (BGM Santai di MainMenu/Cerita → pindah ke BGM Rush saat Mode Rush → ducking saat pelanggan bicara → `DesisWajan` mati saat pindah ke meja depan / Pause).
