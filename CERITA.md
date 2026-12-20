# Cerita Juragan Martabak

Dokumen rancangan cerita: alur, tokoh, aturan, dan **semua teks dialog** yang ada di game (11 Des 2026, draf).
Teks dialog di bawah diambil langsung dari aset Unity, jadi isinya sama persis dengan yang muncul di game.

**Cara mengembangkan:** edit bebas di file ini (ubah kalimat, tambah event, tambah obrolan, ganti alur). Setelah itu minta Claude memasukkan perubahannya ke aset game. Tiap bagian mencantumkan file asetnya.

## Premis

Kamu meneruskan kios martabak milik **Abah**. Di seberang jalan berdiri saingan lama, **Martabak Pak Kumis**. Selama 10 hari kamu membesarkan kios, membuka topping dan dekorasi baru, lalu ikut **Festival Kuliner Kampung** di Hari 10. Pelan-pelan terungkap bahwa dulu Abah dan Pak Kumis berjualan bersama ("Martabak Dua Sekawan") dan berpisah karena beda pendapat soal resep.

Sesudah Hari 10, game tetap berjalan (angka hari tetap 10, tidak makin sulit).

## Alur per hari

| Hari | Judul event | Isi | Topping/dekorasi dibuka |
|---|---|---|---|
| 1 | (cutscene pembuka + tutorial) | Pak Kumis pamer "tiga puluh tahun" dari seberang; Abah menyerahkan kios dan mengajari martabak manis | |
| 2 | Kenalan dengan Bang Udin | Tutorial martabak telur; Bang Udin (ojek) jadi kurir kiriman Toko | Ayam, Kacang, Pisang |
| 3 | Tamu dari Seberang | Pak Kumis "cuma lewat", lalu mencicipi "buat penelitian" | |
| 4 | Oleh-oleh Mbak Sari | Mbak Sari membawa selai stroberi dan kornet | Selai Stroberi, Kornet |
| 5 | Viral Sekampung | Video Dinda tentang kiosmu viral; penonton minta blueberry | Selai Blueberry |
| 6 | Cerita Lama Oma Lastri | Rahasia "Martabak Dua Sekawan": Abah + Pak Kumis dulu satu gerobak | |
| 7 | Kiriman dari Desa | Bayu membawa telur bebek dan daging | Telur Bebek, Daging |
| 8 | Undangan Festival | Laras (karang taruna) mengundang ke festival Hari 10; juri muda suka matcha | Selai Matcha |
| 9 | Pengakuan Pak Kumis | Pak Kumis mengaku Abah adalah gurunya | |
| 10 | Festival Kuliner Kampung | Abah datang sebagai pembeli pertama di hari festival | |
| Tamat | Dua Juara / Tahun Depan Lagi | Diputar sekali saat Hari 10 tutup. 2–3 bintang: dua-duanya juara. 0–1 bintang: piala dibawa Pak Kumis. Dua-duanya berakhir damai | |

## Tokoh

| Tokoh | Peran | File |
|---|---|---|
| Abah | Pemilik lama kios, guru (dan pemandu tutorial). Mengingatkan syarat hari | `abah` |
| Pak Kumis | Saingan di seberang; ternyata murid Abah dan bekas rekan "Dua Sekawan" | `pak_kumis` |
| Bang Udin | Ojek pasar, kurir kiriman Toko | `ojek` |
| Oma Lastri | Pelanggan lama yang tahu sejarah kios | `oma_lastri` |
| Mbak Sari | Pedagang pasar, pembawa selai dan kornet | `sari` |
| Bayu | Anak desa, pembawa telur bebek dan daging | `bayu` |
| Dinda | Remaja pembuat konten, bikin kios viral | `remaja_belanja` |
| Laras | Karang taruna, suka mencatat; pengundang festival | `laras` |
| Raka | Gamer | `raka` |
| Nayla | Anak SD/SMP | `nayla` |
| Juna | Musisi | `juna` |
| Putri | Tukang gambar | `putri` |
| Kirana | Kerja jaga malam | `kirana` |
| Salsa | Pelari | `salsa` |
| Dimas | Mahasiswa kimia | `dimas` |

Kepribadian pelanggan biasa masih **tebakan dari gambarnya**, silakan diganti. Pelanggan anime lain (13 tokoh) yang belum punya obrolan akan datang tanpa obrolan.

## Aturan mode

- **Mode cerita:** 1 pelanggan sekaligus. Sebelum memesan, pelanggan mengobrol di kotak dialog bawah (gaya tutorial). Event hari itu = pelanggan pertama.
- **Mode Rush:** 2 pelanggan (Rush Hari 1–4), lalu 3 pelanggan (mulai Rush Hari 5). Tanpa obrolan dan tanpa event.
- **Syarat hari:** hari cerita berikutnya baru bisa dimainkan setelah Rush tertentu selesai dan barang tertentu dibeli (tabel di bawah). Selama syaratnya kurang, MAIN! mengulang hari sebelumnya dan Abah mengingatkan.

## Dialog yang dibuat di kode (bukan aset)

Ada di `Assets/Scripts/HariGim.cs`. `{...}` diisi otomatis.

**Pesan Abah (syarat belum lengkap):**
- **Abah:** Nak, sebelum kita lanjut ke Hari {besok}, masih ada yang perlu disiapin.
- **Abah:** Tamatkan Mode Rush sampai Hari {N} dulu, lewat HP-ku. Pelanggannya datang barengan, jadi latihan biar tanganmu makin cepat.
- **Abah:** Terus beli {barang} di Toko. (+ kapan barang itu terbuka / "Warung kita harus kelihatan makin cantik!" / "Pelanggan udah pada nanyain.")
- **Abah:** Sementara itu, hari ini kita buka warung kayak kemarin dulu. Lumayan buat nambah modal.
- **Kamu:** Siap, Bah!

**Kiriman Toko (awal hari sesudah belanja):**
- **Bang Udin:** Permisi, Juragan! Kiriman dari Toko sudah sampai, nih.
- **Bang Udin:** Ini {topping}. Sudah saya taruh di dapur, tinggal dipakai.
- **Bang Udin:** Terus ada {dekorasi}. Pasangnya lewat tombol Dekorasi di Menu Pagi, ya.
- **Kamu:** Makasih, Bang Udin!
- **Bang Udin:** Sama-sama! Kalau belanja lagi, saya yang antar. Semoga laris!

## Catatan & ide yang belum dikerjakan

- Syarat hari belum tampil di Menu Pagi / HP-ku (pemain baru tahu dari Abah).
- Kartu "Kenalan dengan Bang Udin" masih memakai gambar ojek lama.
- Cerita 1 & Cerita 2 di aplikasi Cerita adalah kartu lama tanpa dialog.

### Topping manis, takaran & harga (masuk game 12 Des, termasuk dialog event)

Keputusan: tidak ada topping baru (cukup 10 hari). Selai merah = **stroberi**, biru = **blueberry**, hijau = **matcha**. Topping dibuka urut dari yang termurah, pisang lebih awal.

Sekarang di game: Keju & Cokelat (meses) 40rb sejak awal, Kacang 50rb (H2), satu barang "Selai" 80rb untuk tiga warna (H4), Pisang selalu tersedia tanpa dijual.

Jadwal (disepakati):

| Hari | Event | Topping manis dibuka | Cara dapat |
|---|---|---|---|
| 2 | Kenalan dengan Bang Udin | Pisang, Kacang | Bang Udin bawa titipan pemasok pasar (bareng Ayam). Beli di Toko; Kacang jadi syarat Hari 3 |
| 4 | Oleh-oleh Mbak Sari | Selai Stroberi | Selai bikinan Mbak Sari (bareng Kornet). Beli di Toko; jadi syarat Hari 5 |
| 5 | Viral Sekampung | Selai Blueberry | Penonton video Dinda request. Beli di Toko kapan saja (opsional) |
| 8 | Undangan Festival | Selai Matcha | Laras: juri muda suka matcha. Beli di Toko kapan saja (opsional) |

Pola tiap topping: event membuka barangnya di Toko → pemain beli → besok paginya Bang Udin antar → pelanggan mulai memesan topping itu.

#### Hitungan ekonomi (usulan, angka dari data game sekarang)

Pegangan dari game:
- Modal awal 50rb. Martabak manis dijual 24rb + 4rb per jenis topping (28–36rb). Modal bahan ±5–6rb (adonan 4rb, mentega 1rb, gula 500, topping 100–200 per tabur), jadi untung ±22–30rb per martabak.
- Target bintang mode cerita (untung sehari): 80rb (H1) naik 10rb per hari sampai 170rb (H10). 2 bintang = 60% target.
- Target bintang Rush (pendapatan): 300rb (Rush 1) naik 30rb per hari sampai 570rb. Rush bayar 3× harga.
- Satu hari (cerita maupun Rush) = 10 menit nyata (`GameClock`, jam game 10.00–21.00).
- Kata user: bikin satu martabak ±1 menit.
- Perkiraan dari situ:
  - **Cerita:** ±7 pesanan sehari (dipotong waktu obrolan/event) × untung ±25rb ≈ **175–200rb**. Target 3 bintang (80–170rb) gampang dicapai.
  - **Rush:** ±9 pesanan, ±75% sukses × harga ±32rb × 3 ≈ **550–650rb** setelah bahan dan denda. Target 3 bintang (300–570rb) juga tercapai.
  - **Satu putaran (cerita + Rush) ≈ 750–850rb.**
- Akibatnya, semua barang Toko (40–120rb) sebenarnya murah, cuma 5–15% satu putaran. Yang menentukan rasa harga topping bukan "mampu beli atau tidak", tapi **berapa hari sampai balik modal**.

Usulan v1 (40–90rb) dinilai user terlalu besar. **Dipakai di game: v2** (aset `Resources/ItemToko/Topping_*`, `DataPesanan.tambahanToppingManis`):

| Topping | Harga beli v2 | Tambahan harga jual per martabak |
|---|---|---|
| Keju, Meses (awal) | sudah punya | +4rb (tetap) |
| Pisang | 30rb | +5rb |
| Kacang (syarat H3) | 40rb | +5rb |
| Selai Stroberi (syarat H5) | 45rb | +6rb |
| Selai Blueberry | 50rb | +6rb |
| Selai Matcha | 60rb | +7rb |

Balik modal (contoh Matcha 60rb, peluang muncul ±14% pesanan di H8): tanpa bonus tren ±4 hari, dengan **topping lagi tren** (2–3 hari setelah dibeli, topping baru muncul di separuh pesanan manis) ±2 hari.

**Topping lagi tren (masuk game 12 Des):** topping (manis maupun isian telur) yang baru dibeli jadi tren selama hari itu + 3 hari main berikutnya (cerita atau Rush). Selama tren, 60% pesanan memuat topping itu. Hasil tes: matcha di pesanan manis naik dari ±29% jadi ±71%. Bang Udin menyebutnya saat mengantar kiriman: "Di pasar … lagi tren, lho. Beberapa hari ini pasti banyak yang pesan!"

#### Takaran topping sedikit/sedang/banyak

Penilaian sekarang (`Pesanan.SkorKepadatanTopping`) menghitung **titik tabur** di martabak (titik sejenis berjarak minimal, jadi menggosok di tempat yang sama tidak menambah):

| Diminta | Nilai penuh kalau | Di luar itu |
|---|---|---|
| Sedikit | 3–16 titik | >16 nilai turun pelan (paling rendah 45%) |
| Sedang | 7–32 titik | <7 atau >32 turun |
| Banyak | 16 titik ke atas, **tanpa batas atas** | <16 turun |

Masalah:
1. **Rentangnya tumpang tindih.** 16 titik dianggap benar untuk sedikit, sedang, *dan* banyak, jadi pemain bisa selalu menabur ±16 tanpa peduli pesanan.
2. **Pemain tidak bisa melihat jumlah titik.** Tidak ada penghitung atau contoh, jadi takarannya terasa asal.
3. Tutorial Hari 1 tidak mengajarkan takaran. Pesanan pelanggan pertama malah menyesuaikan hasil pemain (pakai batas <7 / >32 yang beda dari penilaian).
4. Banyak tanpa batas atas, padahal tiap titik memotong uang.

Martabak telur sudah jelas: pesanan menulis angka porsi ("Ayam x4") dan nilainya dihitung dari selisih porsi. Kalimat pelanggan ("sedikit aja" untuk daun bawang 3, "yang banyak" untuk sosis 20) cuma hiasan.

**Sudah masuk game (12 Des):** rentang berdasarkan luas, meteran takaran, dan baris Abah di tutorial. Ikon ●○○ di pesanan **belum** (font belum dicek), pesanan tetap menulis "Sedikit/Sedang/Banyak". Rincian teknis di HANDOFF.md.

Usulan (yang dikerjakan):
- **Rentang tidak tumpang tindih**, berdasarkan seberapa penuh permukaan: Sedikit = ±seperempat permukaan, Sedang = ±setengah, Banyak = hampir penuh. Lebih dari penuh = kebanyakan. Angka titiknya diukur dulu: berapa titik untuk menutup satu martabak penuh (N). Lalu sedikit 15–35% N, sedang 35–65% N, banyak 65–100% N.
- **Meteran takaran** kecil di dekat wadah topping yang sedang dipegang: bar dengan tiga zona (Sedikit/Sedang/Banyak) yang terisi saat menabur. Pemain langsung tahu posisinya tanpa menghitung.
- **Diajarkan di tutorial Hari 1:** pesanan pelanggan pertama tetap "cokelat sedang", lalu Abah menunjuk meteran: "Sedikit itu tipis seperempat, sedang setengah, banyak sampai penuh. Lihat batangnya ini, Nak."
- Papan/HP pesanan menulis takaran dengan ikon tiga tingkat (●○○ / ●●○ / ●●●), mirip "x4" di martabak telur.

Kalau rentang diubah, modal per porsi di audit bawah ikut berubah (porsi sedang ±50% N, bukan ±20 titik).

#### Audit modal bahan (angka dari game sekarang)

Cara bayar: semua bahan dipotong dari uang saat dipakai. Topping manis dibayar **per titik tabur/oles**, isian telur **per porsi**, telur **per butir**. Takaran manis dari tutorial meses: sedikit <7 titik, sedang 7–32 (±20), banyak >32 (±35).

**Martabak manis**: jual 24rb + 4rb per jenis topping. Modal tetap 5,5rb (adonan 4rb, gula 500, mentega 1rb sekali), jadi untung dasar 18,5rb.

| Topping | Modal per titik | Modal sedang (±20) | Untung bersih sedang | Untung bersih banyak (±35) |
|---|---|---|---|---|
| Meses, Kacang, Selai merah, Selai hijau | 100 | 2rb | +2rb | +0,5rb |
| Selai blueberry | 120 | 2,4rb | +1,6rb | −0,2rb |
| Keju | 150 | 3rb | +1rb | −1,25rb |
| Pisang | 200 | 4rb | **0** | **−3rb** |

**Martabak telur**: jual 25rb + 5rb per jenis isian, +8rb kalau spesial 4 telur. Modal tetap 8rb (kulit 3rb, minyak 1rb, 2 telur ayam 4rb), jadi untung dasar 17rb.

| Bahan | Modal | Porsi biasa | Modal per pesanan | Tambahan jual | Untung bersih |
|---|---|---|---|---|---|
| Daun bawang | 200/porsi | 3 | 0,6rb | +5rb | **+4,4rb** (paling untung) |
| Ayam | 1rb/porsi | 4 | 4rb | +5rb | +1rb |
| Kornet | 1rb/porsi | 4 | 4rb | +5rb | +1rb |
| Sosis (tidak dijual Toko) | 200/porsi | 20 | 4rb | +5rb | +1rb |
| Daging sapi | 1,5rb/porsi | 4 | 6rb | +5rb | **−1rb** |
| Telur bebek (ganti 2 telur ayam) | 3rb/butir | 2 | +2rb | **+0** | **−2rb** |
| Spesial 4 telur ayam | 2rb/butir | +2 | +4rb | +8rb | +4rb |

Masalah yang ketemu:
1. **Telur bebek dan daging bikin rugi.** Keduanya barang paling mahal (120rb, H7), tapi tiap pesanan malah mengurangi untung. Membelinya justru menurunkan penghasilan.
2. **Daun bawang jadi isian paling untung**, padahal cuma pelengkap gratisan dari awal.
3. **Pisang dan keju nyaris tidak untung**. Takaran "banyak" malah rugi.
4. Kornet (80rb) untungnya sama dengan ayam (50rb) dan sosis (gratis).

Perbaikan **yang dipakai di game** (patokan: modal ±45% dari tambahan jual, barang mahal = untung lebih besar). Porsi sedang dihitung ±17 titik (setengah dari perkiraan kapasitas ±35):

| Martabak manis | Modal per titik | Tambahan jual | Untung bersih sedang |
|---|---|---|---|
| Meses | 100 (tetap) | +4rb | +2,3rb |
| Keju | **100** (turun) | +4rb | +2,3rb |
| Pisang | **130** (turun) | **+5rb** | +2,8rb |
| Kacang | **130** | **+5rb** | +2,8rb |
| Selai Stroberi | **160** | **+6rb** | +3,3rb |
| Selai Blueberry | **160** | **+6rb** | +3,3rb |
| Selai Matcha | **180** | **+7rb** | +3,9rb |

| Martabak telur | Modal (tetap) | Tambahan jual | Untung bersih |
|---|---|---|---|
| Daun bawang | 0,6rb | **+3rb** | +2,4rb |
| Sosis | 4rb | **+6rb** | +2rb |
| Ayam | 4rb | **+7rb** | +3rb |
| Kornet | 4rb | **+8rb** | +4rb |
| Daging sapi | 6rb | **+10rb** | +4rb |
| Telur bebek | +1rb per butir | **+2rb per butir** (2 butir +4rb, 4 butir +8rb) | +2rb / +4rb |
| Spesial 4 telur | +4rb | +8rb (tetap) | +4rb |

Contoh setelah perbaikan: manis meses + keju sedang 32rb, modal 9,5rb, untung 22,5rb. Telur 2 telur ayam + ayam + daun bawang 35rb, modal 12,6rb, untung 22,4rb (sama dengan sekarang, tapi komposisinya lebih masuk akal). Paling mahal: telur spesial 4 telur bebek + daging + kornet ±59rb.

Kebutuhan di game: tambahan harga jual per jenis isian dan per jenis topping (sekarang satu angka `tambahanPerIsian` dan `tambahanPerToppingManis` di `DataPesanan`), tambahan per butir telur bebek, ubah `harga` per topping di scene `DapurManis`. Jumlah titik pisang (potongan besar) dan selai (dioles) mungkin bukan ±20; cek saat main.

Catatan besar di luar topping: kalau perkiraan 1 menit per martabak benar, ekonomi keseluruhan terlalu longgar (Rush bayar 3× dan target bintang rendah). Perlu dicek setelah playtest: target bintang, pengali Rush, atau harga semua barang Toko.

Kenapa tambahan harga jualnya perlu beda-beda: sekarang semua topping +4rb dan jumlah topping per pesanan acak 1–3 apa pun yang dimiliki. Artinya membeli topping baru **tidak menambah penghasilan sama sekali**, cuma menambah variasi. Dengan tambahan yang naik, topping mahal membuat pesanan lebih mahal (di Rush efeknya ×3), jadi ada alasan nyata untuk membelinya.

Kebutuhan di game: barang Toko Pisang + tiga selai terpisah (ganti `Topping_Selai`), `Pesanan.Tersedia()` dipetakan per selai, tambahan harga per jenis topping (sekarang satu angka `tambahanPerToppingManis` di `DataPesanan`), syarat Hari 5 diganti ke Selai Stroberi, dialog H2/H4/H5/H8 menyebut topping barunya. Angka "satu putaran" belum diuji main; cek ulang setelah playtest.

## Syarat buka hari cerita

Data: `Assets/Resources/SyaratHari.asset`. H1–H2 tanpa syarat.

| Hari | Rush selesai | Barang dibeli |
|---|---|---|
| 3 | Rush Hari 1 | Kacang |
| 4 | Rush Hari 2 | Tanaman Pot |
| 5 | Rush Hari 3 | Selai |
| 6 | Rush Hari 4 | Lampu Hias Gantung |
| 7 | Rush Hari 5 | Kornet |
| 8 | Rush Hari 6 | Telur Bebek |
| 9 | Rush Hari 7 | Papan Menu Kapur |
| 10 | Rush Hari 8 | Daging |

## Dialog event cerita

Baris `Kamu` = ucapan pemain (di aset ditulis dengan awalan `> `). Event bertokoh datang sebagai pelanggan pertama hari itu, lalu tokohnya memesan.

### Kenalan dengan Bang Udin

File `Event_H02` · id `EventH2` · hari - · tokoh **Bang Udin** · membuka: Ayam, Kacang, Pisang

- **Bang Udin:** Wah, martabak telurnya wangi banget! Makasih, Juragan.
- **Bang Udin:** Kenalin, saya Udin. Ojek langganan daerah sini, seharian antar pesanan keliling pasar.
- **Kamu:** Salam kenal, Bang Udin! Mampir lagi, ya.
- **Bang Udin:** Pasti! Oh iya, kalau Juragan belanja di Toko, saya yang antar barangnya ke sini. Mau topping, mau dekorasi, beres!
- **Bang Udin:** Tadi di pasar juga ada titipan pesan dari pemasok langganan Pak Kumis. Kacang sangrai, pisang, sama ayam suwir sekarang bisa dipesan.

### Tamu dari Seberang

File `Event_H03` · id `EventH3` · hari 3 · tokoh **Pak Kumis**

- **Pak Kumis:** Ehem! Jangan salah paham, ya. Aku ke sini bukan mau beli. Cuma... lewat.
- **Kamu:** Selamat datang, Pak Kumis! Mau lihat-lihat dulu?
- **Pak Kumis:** Hmm. Wajan jadul, kompor jadul... persis kayak zaman Abahmu dulu.
- **Pak Kumis:** Kemarin tiga langgananku bilang martabak di sini enak. Tiga! Aku harus buktikan sendiri.
- **Kamu:** Silakan dicoba, Pak. Dijamin nggak nyesel.
- **Pak Kumis:** Ya sudah, karena terlanjur di sini... aku pesan satu. Buat penelitian!

### Oleh-oleh Mbak Sari

File `Event_H04` · id `EventH4` · hari 4 · tokoh **Mbak Sari** · membuka: Kornet, Selai Stroberi

- **Mbak Sari:** Juragan! Martabakmu lagi jadi omongan ibu-ibu sepasar, lho.
- **Kamu:** Wah, makasih, Mbak Sari!
- **Mbak Sari:** Aku bawain selai stroberi bikinan sendiri sama kornet dari warungku. Cobain, deh.
- **Kamu:** Stroberinya masih kelihatan potongannya! Pasti cocok di martabak manis.
- **Mbak Sari:** Kalau cocok, pesan aja lewat Toko. Nanti Bang Udin yang antar. Harga tetangga!

### Viral Sekampung

File `Event_H05` · id `EventH5` · hari 5 · tokoh **Dinda** · membuka: Selai Blueberry

- **Dinda:** Juragaaan! Lihat HP-ku. Video martabakmu yang kuunggah kemarin ditonton sepuluh ribu kali!
- **Kamu:** Sepuluh ribu?! Pantesan dari pagi ada aja yang nanya alamat.
- **Dinda:** Komentarnya lucu-lucu. Katanya ini martabak paling niat sekecamatan.
- **Dinda:** Ada juga yang nanya, "Enakan mana sama Martabak Kumis?" Hehe, makin seru, nih.
- **Kamu:** Biar pembeli yang menilai. Aku fokus bikin yang terbaik aja.
- **Dinda:** Terus banyak yang request martabak selai blueberry. Warnanya ungu, cakep banget buat difoto!
- **Kamu:** Blueberry, ya? Oke, nanti aku cari di Toko.
- **Dinda:** Keren! Nah, sekarang aku beli buat konten berikutnya. Yang cantik, ya!

### Cerita Lama Oma Lastri

File `Event_H06` · id `EventH6` · hari 6 · tokoh **Oma Lastri**

- **Oma Lastri:** Nak, Oma mau cerita sedikit. Dulu, kios ini namanya Martabak Dua Sekawan.
- **Kamu:** Dua Sekawan? Berarti Abah dulu nggak jualan sendirian?
- **Oma Lastri:** Betul. Abahmu dan Pak Kumis dulu satu gerobak. Abah pegang adonan, Pak Kumis pegang wajan.
- **Oma Lastri:** Lalu mereka ribut soal resep. Pak Kumis buka kios sendiri di seberang, dan sejak itu mereka jarang bertegur sapa.
- **Kamu:** Pantas Pak Kumis bilang wajan di sini persis zaman Abah...
- **Oma Lastri:** Oma senang kios ini hidup lagi. Siapa tahu lewat martabakmu mereka bisa akur. Nah, Oma pesan, ya.

### Kiriman dari Desa

File `Event_H07` · id `EventH7` · hari 7 · tokoh **Bayu** · membuka: Daging, Telur Bebek

- **Bayu:** Juragan! Kabar gembira dari desa: bebek-bebek di kandang Bapak lagi rajin bertelur.
- **Kamu:** Telur bebek? Martabak telur bebek makin gurih, tuh!
- **Bayu:** Betul! Sekalian aku bawa daging sapi dari peternak tetangga, segar baru dipotong.
- **Bayu:** Mulai besok bisa dipesan di Toko. Bang Udin udah hafal jalan ke kandang kami.

### Undangan Festival

File `Event_H08` · id `EventH8` · hari 8 · tokoh **Laras** · membuka: Selai Matcha

- **Laras:** Permisi, Juragan. Kali ini aku datang sebagai sekretaris karang taruna. Ini undangan resmi, mohon dibaca.
- **Laras:** Dua hari lagi ada Festival Kuliner Kampung. Ada lomba martabak terenak, jurinya warga sendiri.
- **Kamu:** Lomba martabak? Martabak Kumis ikut juga?
- **Laras:** Ikut. Pak Kumis juara lima tahun berturut-turut. Katanya tahun ini dia mau pensiun dengan gelar keenam.
- **Laras:** Tapi menurut catatanku, nama kios ini paling sering disebut warga bulan ini. Peluangmu besar.
- **Kamu:** Oke, aku ikut! Abah pasti senang dengarnya.
- **Laras:** Satu catatan lagi: juri tahun ini banyak anak muda. Mereka lagi suka rasa matcha.
- **Kamu:** Selai matcha... boleh juga buat senjata rahasia!
- **Laras:** Sudah kucatat. Sambil menunggu, aku pesan satu, ya. Riset juri, hehe.

### Pengakuan Pak Kumis

File `Event_H09` · id `EventH9` · hari 9 · tokoh **Pak Kumis**

- **Pak Kumis:** Nak... kudengar kamu ikut festival besok.
- **Kamu:** Iya, Pak. Semoga bisa jadi lawan yang seimbang.
- **Pak Kumis:** Hmph. Asal kamu tahu, yang dulu mengajariku bikin adonan itu... Abahmu.
- **Pak Kumis:** Aku yang keras kepala, ingin resep sendiri. Tiga puluh tahun jualan, tiap hari aku masih kepikiran kios ini.
- **Pak Kumis:** Besok tunjukkan semua yang Abahmu ajarkan. Aku juga nggak akan setengah-setengah.
- **Kamu:** Siap, Pak. Sampai ketemu di festival!
- **Pak Kumis:** Satu lagi... aku pesan satu. Kali ini bukan buat penelitian. Aku memang kangen rasanya.

### Festival Kuliner Kampung

File `Event_H10` · id `EventH10` · hari 10 · tokoh **Abah**

- **Abah:** Nak! Hari ini Abah datang bukan sebagai guru, tapi sebagai pembeli pertamamu di hari festival.
- **Abah:** Juri festival itu warga yang mampir hari ini. Layani mereka sebaik-baiknya, ya.
- **Kamu:** Siap, Bah! Kemarin Pak Kumis cerita, katanya Abah yang dulu mengajari dia bikin adonan.
- **Abah:** ...Si Kumis cerita begitu? Hehe. Dulu kami sama-sama keras kepala. Nanti malam Abah yang menyapa dia duluan.
- **Abah:** Kamu sudah bikin kios ini hidup lagi. Mulai hari ini, kamu benar-benar Juragan Martabak.
- **Kamu:** Makasih, Bah. Semua ini berkat Abah.
- **Abah:** Nah, sekarang Abah pesan satu. Bikin yang paling enak, ya, Juragan!

### Tamat: Dua Juara

File `Event_Tamat` · id `Tamat` · hari - · tokoh **Abah**

- **Abah:** Nak! Panitia barusan mengumumkan hasil festival.
- **Abah:** Martabak Kumis juara rasa, kios kita juara favorit warga. Dua-duanya juara!
- **Kamu:** Hore! Terus, Abah jadi ngobrol sama Pak Kumis?
- **Abah:** Jadi, dong. Tadi kami salaman di panggung. Katanya besok dia mau mampir, penasaran sama martabak telur bebekmu.
- **Abah:** Kios ini sudah hidup lagi, Nak. Abah bangga sama kamu.
- **Abah:** Besok kios tetap buka seperti biasa. Pelanggan setia kita pasti datang lagi.
- **Kamu:** Siap, Bah! Juragan Martabak buka terus!

### Tamat: Tahun Depan Lagi

File `Event_TamatRendah` · id `TamatRendah` · hari - · tokoh **Abah**

- **Abah:** Nak! Panitia barusan mengumumkan hasil festival.
- **Abah:** Tahun ini piala masih dibawa pulang Martabak Kumis. Juri bilang antrean di sini tadi agak keteteran.
- **Kamu:** Yah... maaf, Bah. Aku kurang cepat hari ini.
- **Abah:** Eh, jangan murung! Sepuluh hari lalu kios ini masih gelap. Sekarang namanya disebut-sebut juri.
- **Abah:** Tadi Si Kumis juga menyalami Abah di panggung. Katanya, "Tahun depan, anakmu pasti jadi lawan berat."
- **Abah:** Kita sudah menang yang lebih penting, Nak: kios ini hidup lagi, dan Abah punya teman lama kembali.
- **Kamu:** Tahun depan kita rebut pialanya, Bah!
- **Abah:** Nah, itu baru Juragan Martabak! Besok kios tetap buka. Latihan terus, ya.

## Obrolan pelanggan (mode cerita, sebelum pesan)

Satu obrolan dipilih tiap kedatangan: yang belum didengar, `dariHari` paling baru dulu. Data: `DataPelanggan.obrolan` di `Assets/Data/Pelanggan/<file>.asset`.

### Bayu (`bayu`)

**Mulai Hari 1**

- **Bayu:** Permisi, Juragan. Bayu, dari desa sebelah. Lagi antar telur ke pasar.
- **Kamu:** Wah, jauh juga. Istirahat dulu di sini.

**Mulai Hari 3**

- **Bayu:** Bebek-bebek di kandang Bapak lagi rajin. Kalau nanti butuh telur, bilang aku.
- **Kamu:** Wah, aku catat, ya, Bayu.

**Mulai Hari 7**

- **Bayu:** Telur bebeknya sudah sampai, kan? Kata Bang Udin, kiosmu yang paling cepat bayar.
- **Kamu:** Sudah, segar semua. Makasih, Bayu!

**Mulai Hari 8**

- **Bayu:** Bapakku mau datang ke festival. Katanya mau lihat martabak yang pakai telur bebek kami.
- **Kamu:** Wah, aku harus bikin yang paling bagus!

**Mulai Hari 10**

- **Bayu:** Satu kampungku ikut ke festival. Semua pakai baju yang sama, kayak suporter bola!
- **Kamu:** Hahaha, makasih dukungannya!

### Dimas (`dimas`)

**Mulai Hari 1**

- **Dimas:** Selamat sore. Dimas, mahasiswa kimia. Aku tertarik dengan reaksi Maillard pada kerak martabakmu.
- **Kamu:** Reaksi... apa?
- **Dimas:** Intinya, keraknya cokelat dan wangi. Itu sains!

**Mulai Hari 2**

- **Dimas:** Rasio adonan dan telurnya pas sekali. Kamu menimbang, atau pakai perasaan?
- **Kamu:** Perasaan, warisan Abah.

**Mulai Hari 5**

- **Dimas:** Aku hitung, antreanmu naik tiga kali lipat sejak video viral. Grafiknya cantik.
- **Kamu:** Kamu sampai bikin grafik?

**Mulai Hari 8**

- **Dimas:** Untuk festival, aku sarankan suhu wajan stabil. Jangan sampai ada tanda gosong.
- **Kamu:** Siap, Profesor Dimas.

**Mulai Hari 9**

- **Dimas:** Aku tidak bisa memprediksi pemenangnya. Datanya terlalu seimbang. Seru!
- **Kamu:** Berarti tinggal usaha, ya.

### Dinda (`remaja_belanja`)

**Mulai Hari 1**

- **Dinda:** Halo, Juragan! Aku Dinda. Baru pulang belanja, eh, kecium wangi martabak.
- **Kamu:** Mampir dulu, Dinda. Mumpung masih hangat.

**Mulai Hari 1**

- **Dinda:** Kios ini dulu tutup lama, ya? Aku sering lewat, tapi baru sekarang lampunya nyala.
- **Kamu:** Iya, aku yang nerusin kios Abah.
- **Dinda:** Asyik, jalan pulangku jadi ada tempat jajan!

**Mulai Hari 3**

- **Dinda:** Juragan, tadi aku lihat Pak Kumis ngintip-ngintip dari seberang. Kayaknya penasaran, tuh!
- **Kamu:** Biarin aja. Siapa tahu nanti dia mampir.

**Mulai Hari 6**

- **Dinda:** Videoku masih rame, lho. Ada yang datang dari kampung sebelah cuma buat nyoba martabakmu.
- **Kamu:** Wah, jangan lupa kasih tahu mereka jalannya, ya!

**Mulai Hari 8**

- **Dinda:** Festival nanti aku mau siaran langsung dari depan kiosmu. Siap-siap terkenal, Juragan!
- **Kamu:** Aduh, jadi gugup. Tapi oke, aku siap!

### Juna (`juna`)

**Mulai Hari 1**

- **Juna:** Juragan, aku Juna. Habis manggung di kafe sebelah, perut sudah konser duluan.
- **Kamu:** Hahaha, yuk, kita tenangkan dengan martabak.

**Mulai Hari 2**

- **Juna:** Suara adonan di wajan itu ada ritmenya, lho. Tsss... tsss... Aku pengin rekam buat lagu.
- **Kamu:** Boleh, asal jangan sampai gosong gara-gara ngerekam.

**Mulai Hari 5**

- **Juna:** Musik di video Dinda itu aku yang bikin. Lumayan, ikut viral sedikit!
- **Kamu:** Kolaborasi yang mantap!

**Mulai Hari 8**

- **Juna:** Panitia minta aku main musik di festival. Nanti aku bikin lagu tentang martabak.
- **Kamu:** Judulnya apa?
- **Juna:** Rahasia. Pokoknya ada kata 'kerak'-nya.

**Mulai Hari 10**

- **Juna:** Lagunya sudah jadi! Habis ini aku tampil. Doakan, ya, Juragan.
- **Kamu:** Semangat, Juna! Nanti aku dengar dari sini.

### Kirana (`kirana`)

**Mulai Hari 1**

- **Kirana:** Hai. Kirana. Aku cuma lewat, tapi baunya nggak bisa diabaikan.
- **Kamu:** Itu jebakan paling ampuh di kios ini.

**Mulai Hari 2**

- **Kirana:** Aku kerja jaga malam. Martabak itu sarapan versi aku, hehe.
- **Kamu:** Pagi buat kamu, sore buat aku. Pas!

**Mulai Hari 5**

- **Kirana:** Pas antre tadi, orang di belakangku bilang dia datang dari kota gara-gara video viral itu.
- **Kamu:** Serius? Jauh juga, ya.

**Mulai Hari 7**

- **Kirana:** Bayu itu teman SMA-ku. Bebeknya galak-galak, tapi telurnya juara.
- **Kamu:** Pantas martabak telur bebeknya gurih banget.

**Mulai Hari 10**

- **Kirana:** Hari ini aku izin dari kerja. Nggak mau ketinggalan festival.
- **Kamu:** Wah, demi festival! Terima kasih, Kirana.

### Laras (`laras`)

**Mulai Hari 1**

- **Laras:** Selamat sore. Laras. Aku mencatat semua kedai baru di kampung ini. Kiosmu nomor tiga puluh tujuh.
- **Kamu:** Rajin sekali, Laras.

**Mulai Hari 2**

- **Laras:** Catatanku: pelayanan cepat, senyum ramah. Rasa... masih kuteliti.
- **Kamu:** Semoga nilainya bagus, ya.

**Mulai Hari 5**

- **Laras:** Sejak video viral, data kunjungan kios ini naik drastis. Menarik.
- **Kamu:** Kamu sama Dimas sepertinya bakal cocok.

**Mulai Hari 8**

- **Laras:** Undangan festival sudah kamu terima, kan? Jangan lupa datang lebih pagi.
- **Kamu:** Sudah, Laras. Terima kasih!

**Mulai Hari 10**

- **Laras:** Juri sudah mulai berkeliling. Tetap tenang, layani seperti biasa.
- **Kamu:** Oke. Tarik napas... siap!

### Mbak Sari (`sari`)

**Mulai Hari 1**

- **Mbak Sari:** Sore, Juragan. Aku Sari, yang punya warung kelontong di ujung gang.
- **Kamu:** Salam kenal, Mbak Sari! Butuh apa-apa, aku belanja di warungmu, deh.
- **Mbak Sari:** Nah, gitu dong. Sesama pedagang harus saling bantu.

**Mulai Hari 2**

- **Mbak Sari:** Tadi Bang Udin cerita, katanya dia sekarang jadi kurir kios ini. Rajin, ya, anak itu.
- **Kamu:** Iya, Mbak. Belanjaan Toko diantar dia semua.

**Mulai Hari 5**

- **Mbak Sari:** Ibu-ibu arisan pada nanya, martabak yang viral itu yang mana. Aku bilang, ya yang ini!
- **Kamu:** Makasih udah promosiin, Mbak!

**Mulai Hari 6**

- **Mbak Sari:** Oma Lastri sudah cerita soal Dua Sekawan? Dulu aku masih kecil, tapi aku ingat antreannya panjang sekali.
- **Kamu:** Semoga kios ini bisa ramai kayak dulu lagi, Mbak.

**Mulai Hari 9**

- **Mbak Sari:** Kata orang, Pak Kumis tadi pagi bersihin wajannya sampai mengilap. Serius dia buat festival!
- **Kamu:** Aku juga nggak mau kalah serius!

### Nayla (`nayla`)

**Mulai Hari 1**

- **Nayla:** Permisi! Aku Nayla. Pulang sekolah, uang jajanku masih ada, hehe.
- **Kamu:** Pas banget. Mau yang manis atau yang gurih?

**Mulai Hari 1**

- **Nayla:** Mama bilang jangan kebanyakan makan manis. Tapi martabak kan beda, ya, Juragan?
- **Kamu:** Hehe, sesekali boleh lah. Jangan bilang Mama, ya.

**Mulai Hari 4**

- **Nayla:** Selai buahnya enak banget kemarin! Mbak Sari bikin sendiri, lho.
- **Kamu:** Nanti aku sampaikan pujianmu ke Mbak Sari.

**Mulai Hari 5**

- **Nayla:** Teman sekelasku semua sudah lihat video Kak Dinda. Sekarang aku yang paling sering ke sini!
- **Kamu:** Pelanggan setia nomor satu!

**Mulai Hari 10**

- **Nayla:** Hari ini festival! Aku bawa bendera kecil buat dukung kios ini. Semangat, Juragan!
- **Kamu:** Makasih, Nayla. Jadi makin semangat!

### Oma Lastri (`oma_lastri`)

**Mulai Hari 1**

- **Oma Lastri:** Oma senang sekali lampu kios ini menyala lagi, Nak.
- **Kamu:** Oma sering ke sini dulu, ya?
- **Oma Lastri:** Hampir tiap sore. Abahmu selalu kasih kerak paling renyah buat Oma.

**Mulai Hari 2**

- **Oma Lastri:** Abahmu sehat, Nak? Sampaikan salam Oma. Bilang, Oma masih ingat utang martabaknya, hihi.
- **Kamu:** Nanti aku sampaikan, Oma.

**Mulai Hari 4**

- **Oma Lastri:** Gerakan tanganmu waktu meratakan adonan mirip sekali sama Abahmu dulu.
- **Kamu:** Abah yang ngajarin, Oma.

**Mulai Hari 7**

- **Oma Lastri:** Si Kumis tadi menyapa Oma di pasar. Katanya kiosmu 'lumayan'. Itu pujian besar dari dia, Nak.
- **Kamu:** Hehe, aku anggap pujian, deh.

**Mulai Hari 9**

- **Oma Lastri:** Besok festival. Oma sudah pesan kursi paling depan.
- **Kamu:** Kursi Oma aku jagain, deh.

### Putri (`putri`)

**Mulai Hari 1**

- **Putri:** Halo! Aku Putri. Aku suka gambar, dan bentuk martabak di papan itu lucu banget.
- **Kamu:** Makasih! Nanti gambarin kios ini, ya.

**Mulai Hari 3**

- **Putri:** Aku bikin sketsa kiosmu dari seberang jalan. Pak Kumis lihat, terus pura-pura nggak lihat, hihi.
- **Kamu:** Hahaha, dia memang begitu.

**Mulai Hari 4**

- **Putri:** Kiosmu makin cantik. Kalau tambah dekorasi lagi, aku mau gambar ulang!
- **Kamu:** Siap, aku cari dekorasi baru di Toko.

**Mulai Hari 6**

- **Putri:** Kata Oma Lastri, dulu ada papan nama 'Dua Sekawan'. Aku mau coba gambar ulang dari ceritanya.
- **Kamu:** Wah, aku pengin lihat hasilnya!

**Mulai Hari 9**

- **Putri:** Ini poster festival buatanku. Ada gambar dua wajan yang saling bersulang.
- **Kamu:** Cocok banget sama ceritanya, Putri.

### Raka (`raka`)

**Mulai Hari 1**

- **Raka:** Yo, Juragan! Raka. Baru selesai main sama teman, lapar banget.
- **Kamu:** Main game sampai sore, ya?
- **Raka:** Hehe, ketahuan. Pokoknya butuh asupan martabak!

**Mulai Hari 1**

- **Raka:** Bikin martabak tuh kayak main game ritme, ya. Tekan pas di zona hijau!
- **Kamu:** Persis! Telat dikit langsung gosong.

**Mulai Hari 4**

- **Raka:** Juragan, kalau ada topping baru, kabarin aku. Aku pengin coba semua kombinasi.
- **Kamu:** Siap, kolektor topping!

**Mulai Hari 7**

- **Raka:** Martabak telur bebek? Wah, itu kayak item langka. Harus dapet!
- **Kamu:** Stoknya terbatas, jadi cepetan pesan.

**Mulai Hari 8**

- **Raka:** Aku daftar jadi juri festival. Tenang, aku jujur, kok. Tapi kalau martabaknya enak, ya, nilainya tinggi.
- **Kamu:** Adil banget. Aku suka.

### Salsa (`salsa`)

**Mulai Hari 1**

- **Salsa:** Hah... hah... Salsa! Habis lari sore. Butuh energi!
- **Kamu:** Duduk dulu, Salsa. Atur napas.

**Mulai Hari 1**

- **Salsa:** Kata pelatihku, habis olahraga harus makan yang bergizi. Martabak telur kan ada telurnya. Bergizi, dong!
- **Kamu:** Logika yang... boleh juga.

**Mulai Hari 4**

- **Salsa:** Kornet! Protein! Pelatihku pasti setuju.
- **Kamu:** Asal larinya tetap rajin, ya.

**Mulai Hari 8**

- **Salsa:** Festival nanti ada lomba lari karung juga. Aku ikut dua-duanya: lari sama makan martabak!
- **Kamu:** Jangan kebalik urutannya, ya.

**Mulai Hari 10**

- **Salsa:** Aku menang lari karung! Hadiahnya kupakai buat beli martabakmu.
- **Kamu:** Selamat, juara! Ini traktiran spesial.

## Cutscene komik per hari (keputusan 13 Des, naskah draf)

Tiap hari cerita dibuka dengan **komik pendek**, dari Hari 1 sampai tamat. Gambar panelnya belum ada, jadi bagian ini sekaligus brief untuk yang menggambar. Sistem komik di Unity dibuat setelah gambar (atau gaya gambarnya) siap.

### Aturan umum

- **Kapan diputar:** di awal hari cerita, sebelum kios buka. Mode Rush tanpa komik. Komik bisa diputar ulang lewat aplikasi Cerita di HP.
- **Cara main:** tiap ketukan memunculkan panel berikutnya (geser/letup kecil); halaman penuh lalu bergeser ke halaman berikutnya. Tombol Log, Auto, Skip seperti dialog sekarang.
- **Dua jenis hari:**
  - **Pembuka** (H1–H5, H7, H8, H10): komik 1 halaman memperlihatkan apa yang terjadi sebelum tokoh datang. Dialog meja event tetap seperti sekarang (termasuk kartu barang).
  - **Inti** (H6, H9, Tamat): komiknya yang membawa cerita. Baris dialog event dipindah ke balon komik, lalu tokohnya tinggal memesan di meja tanpa dialog panjang.
- **Teks balon ditulis di game, bukan digambar.** Pelukis menyisakan ruang kosong di area balon (ditandai di tiap panel). Efek bunyi (TIN TIN!, KWEK!) boleh digambar.
- **Pemain ("Kamu") tidak pernah terlihat wajahnya:** digambar dari belakang, bahu, atau tangan saja. Balon pemain berekor ke tepi panel.
- **Gaya (keputusan 13 Des):** berwarna, mengikuti sprite anime yang sekarang; kilas balik sepia. Panel muncul satu per satu di atas **latar hitam**. Tiap komik punya backsound sendiri (dicarikan teman).
- **Gambar dibuat lewat ChatGPT:** prompt per panel ada di `Komik/PROMPT_GAMBAR.md`, daftar backsound & SFX di `Komik/DAFTAR_SUARA.md`. Hasilnya ditaruh di `Assets/temp`.

**Ukuran panel** (mengikuti ukuran yang bisa dibuat ChatGPT; di game panel diskalakan dan disusun di atas latar hitam):

| Kode | Rasio | Ukuran gambar | Dipakai untuk |
|---|---|---|---|
| L (lebar) | 3:2 | 1536 × 1024 | suasana, latar luas |
| K (kotak) | 1:1 | 1024 × 1024 | tokoh, aksi |
| T (tegak) | 2:3 | 1024 × 1536 | tokoh penuh, momen dramatis |

### Hari 1: Kios Abah Buka Lagi (pembuka, 3 panel)

Diputar sebelum cutscene `Opening_Day1` yang sekarang, lalu langsung bersambung ke Pak Kumis datang.

1. **L:** Pagi. Kios tua berdebu, rolling door tertutup, papan nama pudar, sarang laba-laba. Narasi: *"Sudah lama kios martabak Abah tutup."*
2. **K:** Abah duduk di kursi plastik, menyodorkan serenteng kunci ke tangan pemain. **Abah:** "Kuncinya Abah titip, ya, Nak." (ruang balon kanan atas)
3. **K:** Dari seberang jalan, Pak Kumis berdiri di depan kiosnya yang antreannya panjang, memelintir kumis sambil melirik. **Pak Kumis:** "Hoo... kios itu buka lagi?" (ruang balon kiri atas)

### Hari 2: Ojek Langganan (pembuka, 3 panel)

1. **L:** Siang, jalan depan kios. Motor ojek Bang Udin mengerem di depan kios. Efek bunyi digambar: *TIN TIN!*
2. **K:** Bang Udin turun, helm masih di kepala, hidung mengendus ke arah kompor. **Bang Udin:** "Hmm! Wangi telur dadar dari mana ini?"
3. **K:** Pemain (dari belakang) mengangkat wajan, minyak berdesis. Bang Udin di belakang konter, mata berbinar. Narasi: *"Hari ini: martabak telur pertama."*

### Hari 3: Tiga Langganan (pembuka, 3 panel)

1. **L:** Kios Martabak Kumis dari dalam. Tiga pelanggan langganan mengobrol sambil menunjuk ke seberang. **Pelanggan:** "Kios seberang enak, lho, Pak!"
2. **K:** Close-up Pak Kumis, kumis bergetar, keringat dingin. **Pak Kumis:** "Tiga?! Tiga langgananku?!"
3. **K:** Pak Kumis menyeberang jalan pura-pura santai, tangan di belakang, bersiul, melirik ke kios. **Pak Kumis:** "Cuma lewat. Cuma... lewat."

### Hari 4: Gosip Pasar (pembuka, 3 panel)

1. **L:** Pasar pagi yang ramai. Mbak Sari di warungnya mengaduk panci selai stroberi, toples-toples merah berjajar.
2. **K:** Dua ibu-ibu belanja ngerumpi di depan warung. **Ibu:** "Martabak kios Abah sekarang enak banget!" Mbak Sari menoleh, tersenyum.
3. **K:** Mbak Sari berjalan ke kios menenteng keranjang berisi toples selai merah dan kaleng kornet. **Mbak Sari:** "Harus dicobain, nih!"

### Hari 5: Notifikasi (pembuka, 3 panel)

1. **K:** Malam, kamar Dinda. Dinda tengkurap di kasur, jempol menekan tombol unggah video martabak. **Dinda:** "Upload!"
2. **K:** Pagi. Layar HP penuh notifikasi, angka **10rb ditonton**, hati dan komentar beterbangan. Dinda melongo, rambut berantakan. (gambar layar HP dipakai lagi di dialog meja)
3. **L:** Dinda berlari di jalan menuju kios sambil mengacungkan HP. **Dinda:** "Juragaaan!"

### Hari 6: Martabak Dua Sekawan (inti, 2 halaman, 6 panel)

Menggantikan dialog meja `Event_H06`: balon di bawah memakai baris yang sama.

Halaman 1 (3 panel):
1. **L:** Sore, cahaya oranye. Oma Lastri di depan konter, menatap sebuah **foto lama** di dinding kios. **Oma Lastri:** "Nak, Oma mau cerita sedikit. Dulu, kios ini namanya Martabak Dua Sekawan."
2. **K:** Close-up foto pudar: dua pemuda tersenyum di depan gerobak bertuliskan **"Martabak Dua Sekawan"**. **Kamu:** "Dua Sekawan? Berarti Abah dulu nggak jualan sendirian?"
3. **K:** Oma mengangguk, tangan di dada. **Oma Lastri:** "Betul. Abahmu dan Pak Kumis dulu satu gerobak."

Halaman 2 (3 panel, sepia):
4. **L:** Kilas balik. Gerobak Dua Sekawan, antrean ramai. **Abah muda** menguleni adonan, **Pak Kumis muda** (kumis masih tipis) memegang wajan, keduanya tertawa. Narasi: *"Abah pegang adonan, Pak Kumis pegang wajan."*
5. **K:** Mereka bertengkar, adonan tumpah dari mangkuk. **Pak Kumis muda:** "Resepnya harus diubah!" **Abah muda:** "Jangan sembarangan!"
6. **K:** Pak Kumis muda pergi membawa wajannya, terlihat dari punggung. Abah muda menatap sendirian di samping gerobak. Narasi Oma: *"Sejak itu mereka jarang bertegur sapa."*

Penutup (balon di atas panel 6 yang memudar kembali berwarna): **Kamu:** "Pantas Pak Kumis bilang wajan di sini persis zaman Abah..." **Oma Lastri:** "Oma senang kios ini hidup lagi. Siapa tahu lewat martabakmu mereka bisa akur. Nah, Oma pesan, ya."

### Hari 7: Pagi di Kandang (pembuka, 3 panel)

1. **L:** Pagi di desa, kabut tipis, kandang bebek. Bayu memungut telur ke keranjang, bebek mengejar. Efek bunyi: *KWEK!*
2. **K:** Bayu dan bapaknya menaikkan keranjang telur dan bungkusan daging ke motor Bang Udin.
3. **K:** Bayu membonceng Bang Udin melaju di jalan desa. **Bayu:** "Juragan pasti senang!"

### Hari 8: Poster Festival (pembuka, 3 panel)

1. **L:** Balai karang taruna. Laras menempel poster di papan pengumuman, pemuda lain membawa umbul-umbul.
2. **K:** Close-up poster: **"Festival Kuliner Kampung · Lomba Martabak Terenak · Juara bertahan: Martabak Kumis (5×)"**. (gambar poster dipakai lagi di dialog meja sebagai undangan)
3. **K:** Laras membuka buku catatan; nama kios ditandai paling banyak. Ia tersenyum, menyelipkan undangan ke map. **Laras:** "Kios ini harus ikut."

### Hari 9: Pengakuan (inti, 2 halaman, 6 panel)

Menggantikan dialog meja `Event_H09`.

Halaman 1 (3 panel):
1. **L:** Senja, jalan sepi, kios hampir tutup. Pak Kumis berdiri di seberang, lama menatap kios. Tidak ada balon.
2. **K:** Pak Kumis menyeberang pelan, bayangannya panjang. **Pak Kumis:** "Nak... kudengar kamu ikut festival besok." **Kamu:** "Iya, Pak. Semoga bisa jadi lawan yang seimbang."
3. **K:** Close-up Pak Kumis menunduk, mata tertutup topi. **Pak Kumis:** "Hmph. Asal kamu tahu, yang dulu mengajariku bikin adonan itu... Abahmu."

Halaman 2 (3 panel):
4. **K (sepia):** Kilas balik kecil: Abah muda menuntun tangan Kumis muda mengaduk adonan. **Pak Kumis:** "Aku yang keras kepala, ingin resep sendiri. Tiga puluh tahun jualan, tiap hari aku masih kepikiran kios ini."
5. **K:** Pak Kumis menatap lurus ke pemain, senyum tipis pertama kali. **Pak Kumis:** "Besok tunjukkan semua yang Abahmu ajarkan. Aku juga nggak akan setengah-setengah." **Kamu:** "Siap, Pak. Sampai ketemu di festival!"
6. **L:** Pak Kumis bersandar di konter, menoleh ke samping, malu-malu. **Pak Kumis:** "Satu lagi... aku pesan satu. Kali ini bukan buat penelitian. Aku memang kangen rasanya."

### Hari 10: Pagi Festival (pembuka, 4 panel)

1. **K:** Pagi. Jalan kampung dihias umbul-umbul dan bendera, panggung di ujung jalan, warga berdatangan.
2. **K:** Pemain (dari belakang) memasang bendera hias di atap kios.
3. **K:** Di seberang, Pak Kumis mengikat celemek, wajah serius, wajan mengilap.
4. **K:** Abah datang bertongkat, tersenyum lebar ke arah pemain. **Abah:** "Nak!" (lalu dialog meja `Event_H10` berlanjut)

### Tamat (inti, 2 halaman × 3 panel; dua versi)

Menggantikan dialog `Event_Tamat` / `Event_TamatRendah`. Panel 2 dan balon panel 4–5 beda per versi; gambar lain sama. Disusun ulang 20 Des 2026 supaya cocok dengan pemutar komik (tiap halaman 3 panel: 1 lebar 3:2 + 2 kotak 1:1). Prompt: `PromptGPT/Komik/TAMAT_*`. **Sudah jadi** (20 Des 2026): `Komik_Tamat` / `Komik_TamatRendah`, gambar `Art/Komik/tamat_p*.jpg`; panel 5 & balon Dinda dipakai.

Halaman 1 (TopWide3: lebar di atas, 2 kotak di bawah):
1. **L:** Malam festival, jalan kampung yang sama dengan H10, panggung kecil berlampu di ujung jalan. Pak RT (MC) membuka amplop, warga (Raka, Nayla, Salsa) bertepuk tangan dari belakang. **MC:** "Hasil Lomba Martabak Terenak tahun ini..."
2. **K, versi Dua Juara:** Dua piala di meja panggung ("Juara Rasa", "Favorit Warga"). **MC:** "Juara rasa: Martabak Kumis! Juara favorit warga: Kios Abah!" **Versi Tahun Depan Lagi:** Pak Kumis mengangkat satu piala, melirik ke arah penonton dengan hormat. **MC:** "Juara: Martabak Kumis, keenam kalinya!"
3. **K:** Abah (bertongkat) dan Pak Kumis berhadapan di panggung, tertawa lepas. **Pak Kumis:** "...Lama nggak ketemu, Bang." **Abah:** "Adonanmu masih keras kepala kayak orangnya."

Halaman 2 (BottomWide3: 2 kotak di atas, lebar di bawah):
4. **K:** Close-up dua tangan tua bersalaman, dengan bayangan sepia dua tangan muda di depan gerobak Dua Sekawan. **Dua Juara: Pak Kumis:** "Besok aku mampir. Penasaran sama martabak telur bebek anakmu." **Tahun Depan: Pak Kumis:** "Tahun depan, anakmu pasti jadi lawan berat."
5. **K (baru, DRAF):** Warga bersorak: Dinda merekam dengan HP, Oma Lastri bertepuk tangan, Laras melambaikan bendera kecil, Bayu mengangkat tangan, Bang Udin bersiul. **Dua Juara: Dinda:** "Live! Dua juara sekaligus!" **Tahun Depan: Dinda:** "Tahun depan kami dukung lagi, Kios Abah!"
6. **L:** Larut malam, kios Abah buka (rolling door terangkat, lampu menyala, bendera hias masih terpasang). Abah merangkul pundak pemain (dari belakang). **Abah:** "Kios ini sudah hidup lagi, Nak. Abah bangga sama kamu." **Kamu:** "Juragan Martabak buka terus!" Lalu layar memudar: *"Terima kasih sudah bermain."*

### Ringkasan gambar yang perlu dibuat

- **Panel:** 43 gambar (H1–H5, H7, H8: 3 per hari; H10: 4; H6, H9: 6; Tamat: 6 + 1 versi piala). Banyak latar dipakai ulang: kios siang/sore/senja/malam, seberang jalan, pasar, desa, balai karang taruna, panggung festival.
- **Tokoh baru:** Abah muda, Pak Kumis muda, MC festival, bapak Bayu, ibu-ibu pasar, tiga langganan Pak Kumis (boleh pakai sprite pelanggan yang ada).
- **Properti:** foto lama Dua Sekawan, gerobak Dua Sekawan, layar HP Dinda, poster festival, piala.
- **Suara:** klakson motor, bebek, notifikasi HP, keramaian, tepuk tangan; BGM sendu (H6, H9) dan meriah (H10, Tamat), opsional.

Kartu barang ("Baru di Toko!") tetap muncul di dialog meja H2, H4, H5, H7, H8. **Sudah masuk game (12 Des):** kartu krem berbingkai cokelat berisi gambar + nama barang dan "Bisa dibeli setelah Rush Hari N", meletup saat baris "Asyik! … bisa dibeli" lalu hilang di akhir dialog; tidak muncul saat diputar ulang dari aplikasi Cerita.

## Lampiran: cutscene & tutorial (dibuat teman, `Assets/Data/Cutscene`)

### Opening_Day1

- **Pak Kumis:** Walah! Mataku nggak salah lihat, nih? Kios tua ini akhirnya buka lagi?
- **Pak Kumis:** Oh, jadi kamu anak muda yang nerusin kios Abah? Kenalin, aku Pak Kumis dari seberang jalan.
- **Pak Kumis:** Tiga puluh tahun jualan, lidah orang sekampung ini udah hafal sama Martabak Kumis!
- **Pak Kumis:** Jangan kaget ya kalau hari ini yang mampir cuma angin sore. Antrean di seberang lagi panjang soalnya!
- **Pak Kumis:** Eh—iya, iya, sebentar! Cokelat kejunya lagi dibikin! Dah ya, Nak, semoga betah!
- **Abah:** Lho, Nak, kenapa? Kok mukamu kelihatan kaget gitu?
- **Abah:** ...Oh, begitu. Baru hari pertama buka, udah langsung disamperin Pak Kumis dari seberang?
- **Abah:** Aduh, apes banget baru buka udah kena pamer tiga puluh tahunnya dia.
- **Abah:** Nggak usah panik! Lihat sisi baiknya: itu tandanya kios kita udah mulai kelihatan lagi sama orang seberang!
- **Abah:** Dengkul Abah sekarang udah nggak kuat berdiri lama depan kompor. Jadi mulai hari ini, kios ini Abah percayakan ke kamu.
- **Abah:** Abah tahu kamu cepat belajar, tapi kompor dan loyang besi di kios ini memang agak... jadul dan butuh perasaan.
- **Abah:** Tenang aja, Abah udah hafal luar kepala semua triknya! Sebelum papan TUTUP-nya kita balik, yuk kita latihan bareng dulu, ya?

### Tutorial_Abah

- **Abah:** Nah, ini dia medan tempur kita! Sederhana, tapi semua yang kamu butuhin udah siap di meja.
- **Abah:** Kompor sama wajannya udah Abah nyalain dari tadi, apinya sedang. Jangan terlalu besar ya, martabak enak itu butuh panas yang sabar.
- **Abah:** Wajannya udah hangat! Sekarang klik teko adonan, biar adonannya dituang ke dalam wajan.
- **Abah:** Wih, dengar desisnya? Itu tandanya suhu wajannya udah klop banget!
- **Abah:** Adonannya masih numpuk di tengah. Seret melingkar di atas wajan sampai adonannya rata ke pinggir, ya.
- **Abah:** Sekarang perhatikan bar di atas wajan. Sutilnya jalan bolak-balik, klik wajan atau tekan Spasi pas sutilnya di zona hijau.
- **Abah:** Tiap kena hijau, lubang-lubang sarangnya makin banyak. Tenang, hari ini Abah jagain biar nggak gosong!
- **Abah:** Lihat, sarangnya udah muncul! Ini saat paling pas buat tabur gula. Klik toples gulanya, ya.
- **Abah:** Pinter! Gulanya meleleh masuk ke lubang sarang. Satu kali lagi kena hijau, martabaknya matang.
- **Abah:** Warnanya udah keemasan, wangi matangnya keluar! Sekarang seret martabaknya dari wajan ke talenan.
- **Abah:** Mantap! Pinggirannya garing, tengahnya lembut bersarang. Bakat alami nih kayaknya!
- **Abah:** Mumpung masih panas, rahasia wanginya ada di sini! Klik mentega, terus oleskan ke seluruh martabak biar meresap ke semua pori-porinya.
- **Abah:** Harum banget, kan? Sekarang kita bikin menu klasik paling laris: martabak cokelat! Klik meses cokelat, terus taburin di atas martabak.
- **Abah:** Aduh, Abah yang lihat aja langsung ngiler... Nanti kalau uang udah kumpul, kita bisa beli kacang, selai, sampai isian martabak telur yang lebih spesial!
- **Abah:** Langkah terakhir di dapur! Pertama, lipat dulu martabaknya: seret panah oranye di atasnya ke bawah.
- **Abah:** Sip! Sekarang ambil pisau, terus potong mengikuti garis bantu sampai jadi 8 potong.
- **Abah:** Rapi banget! Terakhir, seret martabaknya ke kotak pembungkus biar siap disajikan.
- **Abah:** Wah... sempurna! Resmi deh, kamu udah lulus bikin martabak pertama!
- **Abah:** Yuk, kita balik ke depan. Klik tombol kembali di pojok kiri atas.
- **Abah:** Sekarang waktunya yang paling ditunggu! Coba klik papan TUTUP di depan buat balik jadi BUKA!
- **Abah:** Eh, lihat tuh! Langsung ada pelanggan lama Abah yang mampir, {tamu}! Lihat pesanan di balon atas kepalanya, ya.
- **Abah:** Pas banget, martabak buatanmu sesuai sama pesanannya! Klik kotak martabak di meja, terus klik {tamu} buat nyerahin. Santai aja, nggak usah buru-buru!
- **Abah:** Luar biasa! Pelanggan pertamamu pulang bawa senyum. Nanti di akhir hari, uangnya bisa kamu pakai buat beli topping baru, upgrade alat, atau dandanin kios ini.
- **Abah:** Abah mau duduk santai sambil nyeruput teh di belakang dulu, ya. Semangat, Juragan baru!

### Tutorial_Telur

- **Abah:** Pagi, Juragan! Kemarin martabak manismu laris, Abah bangga banget. Hari ini kita naik level!
- **Abah:** Pelanggan di sini juga doyan martabak telur. Yuk, Abah ajarin di dapur telur. Resep dasarnya: dua telur ayam, isi daun bawang.
- **Abah:** Pertama, ambil kulitnya. Klik baki adonan, nanti kulitnya dibentangkan sendiri di talenan.
- **Abah:** Sambil kulitnya melebar, kita siapin isinya. Klik telur ayam, terus klik mangkuk kocok dua kali. Dua butir aja dulu.
- **Abah:** Sip! Sekarang daun bawangnya. Klik daun bawang, terus klik mangkuk. Wanginya bakal keluar pas digoreng nanti.
- **Abah:** Saatnya dikocok! Klik mangkuk atau pengocoknya, terus gosok-gosok adonannya sampai rata. Nanti adonannya dituang ke kulit dan dilipat sendiri.
- **Abah:** Cakep, lipatannya rapi! Sebelum goreng, wajannya dikasih minyak dulu. Klik botol minyak.
- **Abah:** Minyaknya udah panas. Klik martabaknya, terus klik wajan buat menaruhnya.
- **Abah:** Perhatikan bar di atas wajan. Penunjuknya jalan bolak-balik. Klik wajan atau tekan Spasi pas penunjuknya di zona hijau, tiap kena hijau martabaknya dibalik.
- **Abah:** Hati-hati sama zona merah di pinggir, itu bikin gosong. Tapi hari ini Abah jagain, jadi santai aja.
- **Abah:** Harumnya! Udah kecokelatan, berarti matang. Klik martabaknya, terus klik talenan.
- **Abah:** Sekarang potong. Klik pisau, terus seret di atas martabak mengikuti garis bantu: sekali tegak, sekali mendatar, jadi empat potong.
- **Abah:** Rapi! Terakhir, klik martabaknya terus klik kotak. Kotaknya nanti langsung dibawa ke meja depan.
- **Abah:** Martabak telur pertamamu jadi! Sekarang buka warungnya. Klik papan TUTUP biar jadi BUKA!
- **Abah:** Eh, itu {tamu}, ojek langganan daerah sini! Kayaknya lagi istirahat antar pesanan. Lihat pesanannya di balon chat, ya.
- **Abah:** Pas banget sama yang barusan kamu bikin! Klik kotak martabak di meja, terus klik {tamu} buat nyerahin.
- **Abah:** Nah, dengar sendiri kan? Kalau belanja di Toko, {tamu} yang antar barangnya ke sini.
- **Abah:** Caranya gampang. Pagi-pagi di Menu Pagi, buka HP-ku, terus pilih aplikasi Toko.
- **Abah:** Di Toko ada tab Topping, Peralatan, sama Dekorasi. Pilih barangnya, klik Beli. Barang yang masih digembok kebuka setelah hari tertentu.
- **Abah:** Topping sama dekorasi yang kamu beli diantar {tamu} pas warung mau buka. Toppingnya langsung bisa dipakai di dapur.
- **Abah:** Kalau dekorasi, harus dipasang dulu. Di Menu Pagi klik tombol Dekorasi, nanti kelihatan meja depan kita.
- **Abah:** Ketuk kartu di Dekorasi Milikku buat masang atau melepas, terus seret dekorasinya ke tempat yang kamu suka.
- **Abah:** Kalau sudah pas, klik Simpan. Besoknya warung kita langsung tampil lebih cantik!
- **Abah:** Mantap! Sekarang kamu udah bisa dua-duanya, manis dan telur. Mulai sekarang pelanggan bakal pesan dua-duanya, ya.
- **Abah:** Kalau isian lain kayak kornet atau sosis udah kebeli, tinggal masukin ke mangkuk juga. Semangat, Juragan!
