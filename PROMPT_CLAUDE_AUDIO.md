# Prompt Siap Pakai untuk Claude — Penyatuan Penuh Audio (BGM + SFX + 14 Suara Karakter)

Gunakan prompt di bawah ini saat membuka sesi Claude (Claude Code / Claude Desktop dengan Unity MCP). Seluruh detail teknis dan daftar file sudah tertulis di `PANDUAN_AUDIO_CLAUDE.md`.

---

## Prompt Utama (All-in-One) — Satukan BGM Baru, 47 SFX & 14 Suara Karakter

```text
Baca dulu HANDOFF.md dan PANDUAN_AUDIO_CLAUDE.md, lalu muat skill `.claude/skills/audio-design/SKILL.md` dan `.claude/skills/unity-csharp-scripting/SKILL.md`.

Saya sudah memasukkan seluruh aset audio baru ke Unity:
- BGM Santai & BGM Rush di `Assets/Audio/Bgm/` (`Cozy_Café_—_Relaxing_Instrumental_Music_Full_Collection-320.mp3` dan `studiokolomna-jazz-upbeat-632668.mp3`)
- 47 SFX (31 slot) di `Assets/Audio/SFX/` (terhubung ke `Assets/Resources/DataSuara.asset`)
- 15 file MP3 suara karakter ElevenLabs di `Assets/Audio/suara karakter/` (masing-masing masih 1 file utuh berisi 4 ekspresi berurutan: Sapa -> Senang -> Kecewa -> Marah)

Tolong bantu menyatukan seluruh sistem audio gim ini agar harmonis, tidak tumpang tindih, dan nyaman didengar (ikuti seluruh aturan HANDOFF.md — jangan ubah urutan `enum Suara` dan jangan ubah tata letak scene/prefab yang dilarang):

1. Potong (slice) 15 file MP3 di `Assets/Audio/suara karakter/` berdasarkan jeda hening menjadi file WAV 44,1 kHz Mono bersih di `Assets/Audio/Voice/<id>/` (kelompokkan per ekspresi: `sapa`, `senang`, `kecewa`, `marah`; normalisasi `-1,5 dB`). Khusus Nayla ada `Nayla.mp3` dan `Nayla Jepanese.mp3` — pakai `Nayla.mp3` dulu (atau tanyakan saya jika ragu). Laporkan jika ada file yang jumlah potongannya kurang pas.
2. Kembangkan `AudioManager.cs`:
   - Tambah `bgmRush` + pergantian fade halus otomatis antara BGM Santai (`Cozy_Café`, setel Import `Load Type: Streaming`!) dan BGM Rush (`studiokolomna-jazz-upbeat-632668`) berdasarkan `GameModeManager.IsRushMode` di MainMenu & GamePlay.
   - Tambah `voiceSource` monofonik (`PlayVoice`) + BGM ducking otomatis yang halus (~45% saat karakter berbicara, kembali normal dalam 0,35 dtk pakai `unscaledDeltaTime`).
3. Tambah array `suaraSapa`, `suaraSenang`, `suaraKecewa`, `suaraMarah` di `DataPelanggan.cs`, hubungkan klip hasil potongan ke ke-14 aset di `Assets/Data/Pelanggan/`, lalu sambungkan di `Pelanggan.cs` dengan timing anti-bentrok (jeda singkat setelah lonceng pintu / ka-ching kasir, jangan tumpuk SFX `PelangganKecewa`/`PelangganKabur` generik jika karakter punya suara sendiri, dan putar `suaraMarah` sekali saat kesabaran < 15% serta saat kabur).
4. Bersihkan bug duplikasi suara potong di `PisauController.cs:233` (`MainkanSuaraPotong` / `SliceSFX_Runtime`) agar Dapur Manis hanya memakai `DataSuara.Putar(Suara.Potong)`.
5. Refresh Unity lewat Unity MCP, cek Console kompilasi bersih, verifikasi seluruh 31 slot `DataSuara.asset` + 14 `DataPelanggan` + `AudioManager`, setel keseimbangan volume awal (Voice > SFX utama > SFX seret > DesisWajan > BGM), lalu beri ringkasan hasil & langkah tes manual.
```

---

## Alternatif — Jika Ingin Dikerjakan 2 Sesi (Hemat Konteks)

### Sesi A — Khusus Potong & Pasang 14 Suara Karakter
```text
Baca HANDOFF.md dan PANDUAN_AUDIO_CLAUDE.md bagian 1C, 2, dan Tahap 1–2. Muat skill `audio-design` dan `unity-csharp-scripting`.
Tolong fokus dulu memotong 15 file MP3 di `Assets/Audio/suara karakter/` jadi WAV bersih di `Assets/Audio/Voice/<id>/` (Sapa, Senang, Kecewa, Marah), tambahkan `voiceSource` + BGM ducking di `AudioManager.cs`, tambahkan slot suara di `DataPelanggan.cs`, sambungkan ke 14 aset pelanggan + `Pelanggan.cs` tanpa bentrok dengan SFX lonceng/kasir/kecewa, lalu pastikan kompilasi Unity bersih.
```

### Sesi B — Khusus BGM Santai/Rush, Perbaikan `PisauController` & Balancing Mix Akhir
```text
Baca HANDOFF.md dan PANDUAN_AUDIO_CLAUDE.md bagian 1A, 1B, dan Tahap 2–3. Muat skill `audio-design`.
Tolong: (1) setel Import Settings `Cozy_Café` (`Load Type: Streaming`) & `studiokolomna-jazz-upbeat-632668` lalu hubungkan ganti BGM otomatis Santai vs Rush di `AudioManager.cs`; (2) hapus suara potong ganda lama di `PisauController.cs`; (3) verifikasi semua 31 slot `DataSuara.asset`, `DesisWajan` saat pindah stasiun/pause, dan rapikan keseimbangan volume BGM vs SFX vs Voice; (4) cek kompilasi bersih & beri langkah tes manual.
```
