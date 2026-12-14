# Daftar suara komik (untuk dicarikan)

Tiap komik hari punya **satu backsound** yang diputar selama komik, lalu memudar saat masuk gameplay. Beberapa panel punya **efek suara (SFX)** sekali bunyi saat panel itu muncul.

**Format:** `.ogg` atau `.mp3` untuk backsound, `.wav` atau `.ogg` untuk SFX. Backsound sebaiknya bisa diulang (loop) tanpa jeda, panjang 1–2 menit cukup. Pastikan lisensinya boleh dipakai di game (misalnya Pixabay, atau CC0/CC-BY dengan mencatat kreditnya).

**Taruh di** `Assets/temp` dengan nama file seperti di tabel, nanti aku pindahkan ke `Assets/Audio`.

## Backsound per komik

Satu backsound boleh dipakai di beberapa hari. Kolom "Bisa sama dengan" menunjukkan yang boleh berbagi.

| Komik | Nama file | Suasana yang dicari | Bisa sama dengan |
|---|---|---|---|
| H01 Kios Abah Buka Lagi | `bgm_komik_pagi.ogg` | pagi tenang, sedikit sepi lalu hangat; gitar akustik/ukulele pelan | H07 |
| H02 Ojek Langganan | `bgm_komik_ceria.ogg` | siang ceria, ringan, lucu | H04, H05 |
| H03 Tiga Langganan | `bgm_komik_kocak.ogg` | komedi, mengendap-endap (pizzicato, bassoon), lucu jahil | – |
| H04 Gosip Pasar | `bgm_komik_ceria.ogg` | ramai pasar, ceria | H02 |
| H05 Notifikasi | `bgm_komik_ceria.ogg` | ceria, modern, sedikit pop | H02 |
| H06 Martabak Dua Sekawan | `bgm_komik_kenangan.ogg` | nostalgia, haru, piano/gitar pelan, agak sendu | H09 |
| H07 Pagi di Kandang | `bgm_komik_pagi.ogg` | pedesaan pagi, segar | H01 |
| H08 Poster Festival | `bgm_komik_semangat.ogg` | semangat, persiapan, sedikit berdebar | – |
| H09 Pengakuan | `bgm_komik_kenangan.ogg` | sendu, senja, haru | H06 |
| H10 Pagi Festival | `bgm_komik_festival.ogg` | meriah, perayaan, nuansa Indonesia (gamelan ringan/angklung/kendang) kalau ada | Tamat |
| Tamat | `bgm_komik_tamat.ogg` | malam festival, hangat, haru-bahagia, penutup | – |

Minimal **7 backsound** (pagi, ceria, kocak, kenangan, semangat, festival, tamat).

## Efek suara (SFX) per panel

| Panel | Nama file | Bunyi |
|---|---|---|
| H01_1 | `sfx_komik_angin.wav` | angin sepi, daun kering |
| H01_2 | `sfx_komik_kunci.wav` | gemerincing kunci |
| H02_1 | `sfx_komik_klakson.wav` | klakson motor "tin tin" + rem |
| H02_3 | `sfx_komik_desis.wav` | minyak mendesis di wajan (boleh pakai yang sudah ada di `Audio/SFX/02_Wajan_Memasak`) |
| H03_2 | `sfx_komik_kaget.wav` | efek kaget lucu (stinger) |
| H04_1 | `sfx_komik_pasar.wav` | keramaian pasar |
| H05_2 | `sfx_komik_notif.wav` | notifikasi HP beruntun |
| H05_3 | `sfx_komik_lari.wav` | langkah lari |
| H06_4 | `sfx_komik_kilas.wav` | efek masuk kilas balik (whoosh lembut/chime) |
| H06_5 | `sfx_komik_tumpah.wav` | mangkuk jatuh/adonan tumpah |
| H07_1 | `sfx_komik_bebek.wav` | bebek "kwek" |
| H07_3 | `sfx_komik_motor.wav` | motor melaju |
| H08_1 | `sfx_komik_tempel.wav` | menempel kertas/paku payung |
| H09_1 | `sfx_komik_jangkrik.wav` | suasana senja, jangkrik |
| H09_4 | `sfx_komik_kilas.wav` | sama dengan H06_4 |
| H10_1 | `sfx_komik_ramai.wav` | keramaian festival |
| TAMAT_1 | `sfx_komik_tepuk.wav` | tepuk tangan penonton |
| TAMAT_2a/2b | `sfx_komik_juara.wav` | fanfare juara singkat |

Satu lagi untuk ganti halaman: `sfx_komik_halaman.wav` (kertas dibalik halus).

**Total: 18 file SFX.** H06_4 dan H09_4 memakai file yang sama (`sfx_komik_kilas.wav`), dan H02_3 boleh memakai suara desis yang sudah ada.
