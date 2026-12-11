# Prompt Siap Pakai untuk Claude — Integrasi & Penyetelan Audio Juragan Martabak

Gunakan prompt di bawah ini saat membuka sesi Claude (Claude Code / Claude Desktop dengan Unity MCP). Cukup salin-tempel prompt yang sesuai kebutuhanmu.

---

## Prompt 1 — Verifikasi, Rapikan & Sesuaikan Semua SFX di Unity (Mulai dari Sini)

```text
Baca dulu HANDOFF.md dan PANDUAN_AUDIO_CLAUDE.md, lalu muat skill `.claude/skills/audio-design/SKILL.md` dan `.claude/skills/unity-csharp-scripting/SKILL.md`.

Seluruh 47 file SFX (31 slot DataSuara) sudah dimasukkan ke `Assets/Audio/SFX/` dan disambungkan ke `Assets/Resources/DataSuara.asset`. Tolong bantu kerjakan langkah penyesuaian audio berikut di proyek Unity (jangan ubah tata letak scene/prefab yang dilarang di HANDOFF.md):

1. Refresh Unity lewat Unity MCP, cek Console sampai kompilasi bersih tanpa error/warning baru, dan verifikasi ke-31 slot di `Assets/Resources/DataSuara.asset` semuanya terisi AudioClip valid (tidak ada slot kosong atau Missing).
2. Perbaiki duplikasi suara potong di `Assets/Scripts/Gameplay/PisauController.cs`: hapus/matikan pemanggilan suara runtime lama (`MainkanSuaraPotong` / `SliceSFX_Runtime`) agar Dapur Manis hanya memutar `DataSuara.Putar(Suara.Potong)` dari `MartabakSurface.cs` seperti Dapur Telur.
3. Cek seluruh pemicu suara di kedua dapur (`Wajan.cs`, `WajanMasakController.cs`, `LayarKocok.cs`, `MartabakSurface.cs`, `MartabakTelur.cs`) dan `AudioManager.cs`:
   - Pastikan `DesisWajan` hanya bunyi saat martabak aktif di wajan & dapur sedang terbuka, serta langsung berhenti saat pindah ke Meja Depan, martabak diangkat/dibuang, atau game dijeda (`Time.timeScale == 0`).
   - Pastikan jeda `PutarBerjeda` pada `KocokTelur`, `KocokRatakan`, `TaburTopping`, dan `OlesSelai` terasa natural dan tidak tumpang tindih berlebihan.
4. Uji di Play Mode (mulai dari `GamePlay.unity`) atau cek referensi scene untuk memastikan `AudioManager` aktif tanpa duplikat, lalu berikan ringkasan file yang diubah + daftar penyesuaian volume/jeda bila ada yang perlu disetel.
```

---

## Prompt 2 — Pasang BGM Baru (Mode Santai & Mode Rush)

*Gunakan prompt ini setelah kamu menaruh file BGM barumu ke `Assets/Audio/BGM/` atau `Assets/Art/Bgm/`.*

```text
Baca PANDUAN_AUDIO_CLAUDE.md dan `Assets/Scripts/AudioManager.cs` serta `Assets/Scripts/GameModeManager.cs`.

Saya sudah menambahkan file BGM baru di [TULIS PATH FILE BGM SANTAI & BGM RUSH DI SINI]. Tolong bantu:
1. Atur Import Settings kedua file BGM di Unity (`Load Type: Streaming` atau `Compressed In Memory`, `Compression: Vorbis`, `3D: 0`).
2. Tambahkan dukungan `bgmRush` di `AudioManager.cs` (tanpa merusak pola Singleton + `DontDestroyOnLoad` dan slider volume di `MartabakMenuUI`) agar:
   - Mode Cerita / Santai & Menu Pagi memutar BGM Santai.
   - Mode Rush (`GameModeManager.IsRushMode == true`) otomatis berpindah ke BGM Rush, lalu kembali ke BGM Santai saat selesai/kembali ke MainMenu.
3. Pasang referensi klip BGM Santai & BGM Rush pada objek `AudioManager` di scene terkait, pastikan kompilasi bersih, dan beri langkah tes manual.
```

---

## Prompt 3 — Penyetelan Cepat Setelah Playtest (Template)

*Gunakan prompt ini kalau setelah kamu main di Unity ada suara yang kurang pas volume, jeda, atau momen pemicunya.*

```text
Baca PANDUAN_AUDIO_CLAUDE.md. Setelah saya coba main di Unity, tolong sesuaikan beberapa detail audio ini (jangan ubah urutan `enum Suara` di `DataSuara.cs`):

- Volume terlalu keras / pelan: [mis. DesisWajan turunkan ke 0.30, Matang naikkan ke 0.95]
- Jeda seret kurang pas: [mis. KocokTelur jedanya dilonggarkan jadi 0.32–0.45 dtk]
- Momen suara yang ingin ditambah/diubah: [mis. tambahkan Suara.AmbilBahan saat klik tombol X]

Setelah selesai, pastikan kompilasi bersih dan beri ringkasan perubahannya.
```
