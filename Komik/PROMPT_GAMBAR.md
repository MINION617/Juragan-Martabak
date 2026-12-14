# Prompt gambar komik (ChatGPT)

Naskah lengkap (isi panel + teks balon) ada di `CERITA.md` bagian "Cutscene komik per hari". File ini berisi prompt siap tempel untuk ChatGPT, satu prompt per panel. Versi siap pakai (satu folder per panel berisi `prompt.txt` + gambar referensi) ada di `PromptGPT/Komik/`.

## Cara pakai

1. **Satu chat ChatGPT per hari** (misalnya chat "Komik H06"), supaya gaya tiap hari konsisten dan chat tidak kepanjangan.
2. Di awal chat, **unggah gambar referensi tokoh** yang tertulis di hari itu, lalu tempel **Prompt Gaya** di bawah.
3. Tempel prompt panel satu per satu. Kalau hasilnya melenceng, balas misalnya "wajah Abah harus sama dengan referensi" atau "jangan ada tulisan".
4. Pilih ukuran sesuai kode panel:
   - **L** = melebar 3:2 (1536×1024)
   - **K** = kotak 1:1 (1024×1024)
   - **T** = tegak 2:3 (1024×1536)
5. Simpan dengan nama file yang tertulis (misalnya `H06_4.png`), lalu taruh di folder **`Assets/temp`**. Nanti aku pindahkan dan pasang ke game.

**Jangan minta balon kata atau teks dialog di gambar.** Teks balon ditambahkan di game, jadi gampang diedit. Tiap prompt sudah menyebut area kosong untuk balon. Di game, panel muncul satu per satu di atas **latar hitam**, jadi gambar dibuat penuh tanpa bingkai.

### Gambar referensi tokoh (unggah ke ChatGPT)

| Tokoh | File | Ciri |
|---|---|---|
| Abah | `Assets/Art/Karakter/anime/abah_01.png` | kakek, rambut & kumis abu-abu, peci merah marun, kemeja krem, celemek marun, handuk di bahu |
| Pak Kumis | `Assets/Art/Karakter/anime/pak_kumis_01.png` | paruh baya, kumis hitam tebal melengkung, topi koki putih, baju koki putih, syal merah |
| Mbak Sari | `Assets/Art/Karakter/anime/sari_01.png` | rambut bob hijau zaitun, jepit pisang kuning, kemeja biru muda, celemek hijau berbunga pink |
| Bayu | `Assets/Art/Karakter/anime/bayu_01.png` | remaja, rambut biru muda jabrik, sweter biru tua di atas kemeja kotak-kotak |
| Dinda | `Assets/Art/Karakter/anime/remaja_belanja_01.png` | remaja, rambut cokelat sebahu, bando pita kuning polkadot, hoodie biru |
| Oma Lastri | `Assets/Art/Karakter/anime/oma_lastri_01.png` | nenek, rambut putih disanggul, tudung biru besar bermotif, kebaya biru |
| Laras | `Assets/Art/Karakter/anime/laras_01.png` | rambut ungu panjang berponi, pita hitam, kacamata bulat, blus pink berenda |
| Bang Udin | `Assets/Art/Karakter/Pelanggan/ojek_01.png` | gemuk, wajah bulat, kumis hitam, pipi merah, helm motor biru, jaket ojek |
| Latar kios Pak Kumis | `Assets/Art/Latar/Golden hour at Martabak Pak Kumis-1.png`, `Assets/Art/Latar/Martabak Pak Kumis under night lights-2.png` | kios saingan di seberang jalan |
| Dalam kios Abah | `Assets/Art/Latar/Interior toko Indonesia terbuka tanpa kaca.png` | kios pemain |

---

## Prompt Gaya (tempel sekali di awal tiap chat)

```
I'm making comic panels for a cozy Indonesian street-food game called "Juragan Martabak". Please keep this style for every image in this chat:
- Full-color anime illustration, soft cel shading, clean dark-brown outlines, warm cozy palette, matching the attached character sprites exactly (same faces, hair, clothes, colors).
- Setting: a small Indonesian kampung street with a martabak food kiosk (brick walls, striped awning, wooden counter, iron griddle, glass jars of toppings).
- Each image is ONE comic panel, full-bleed, no panel border, no frame, no black margins.
- NO speech bubbles, NO dialogue text, NO captions, NO sound-effect lettering, NO watermark. Only short text on signs when I ask for it.
- Leave the empty area I mention free of important details so speech bubbles can be added later.
- The player character is never shown face-on: only from behind, the shoulder, or the hands.
Reply only with the image.
```

Untuk kilas balik (H06 halaman 2, H09 panel 4, Tamat panel 4), tambahkan di akhir prompt: `Flashback: warm sepia tones, slightly faded film grain, soft vignette.`

---

## Hari 1: Kios Abah Buka Lagi
Referensi: abah, pak_kumis, latar kios Pak Kumis.

**H01_1.png · L**
```
Wide shot, early morning. An old, dusty Indonesian martabak kiosk with its metal rolling shutter closed, faded sign board, cobwebs in the corners, dry leaves on the step. Quiet street, soft pale morning light. Empty sky area at the top for a caption.
```

**H01_2.png · K**
```
Medium shot. Abah (old man from the reference: grey hair and mustache, maroon peci, cream shirt, maroon apron, towel on shoulder) sits on a plastic stool in front of the closed kiosk, smiling warmly and holding out a ring of old keys toward the viewer. The player's hand reaches in from the bottom-left to take the keys. Empty space at the top-right for a speech bubble.
```

**H01_3.png · K**
```
Across the street: Pak Kumis (reference: thick black curled mustache, white chef hat and jacket, red neckerchief) stands in front of his busy martabak shop with a long line of customers. He twirls his mustache and side-eyes toward the viewer with a smug, suspicious look. Empty space at the top-left for a speech bubble.
```

## Hari 2: Ojek Langganan
Referensi: ojek (Bang Udin), dalam kios Abah.

**H02_1.png · L**
```
Wide shot, midday, bright sun. An Indonesian ojek motorbike skids to a stop in front of the martabak kiosk, a little dust cloud behind the wheel. The rider is Bang Udin (reference: chubby, round face, black mustache, rosy cheeks, blue helmet, ojek jacket), grinning. Empty sky area at the top.
```

**H02_2.png · K**
```
Close-up of Bang Udin, helmet still on, eyes closed, sniffing the air happily toward the kiosk, faint wavy steam lines of delicious smell drifting in from the right. Empty space at the top-left for a speech bubble.
```

**H02_3.png · K**
```
Over-the-shoulder view from behind the player at the kiosk counter: the player's hands hold a big iron griddle with a sizzling martabak telur (egg and leek omelette-style pancake), oil bubbling. Across the counter, Bang Udin watches with sparkling eyes. Empty space at the top for a caption.
```

## Hari 3: Tiga Langganan
Referensi: pak_kumis, latar kios Pak Kumis.

**H03_1.png · L**
```
Inside Pak Kumis's martabak shop. Three regular customers (ordinary Indonesian villagers: a middle-aged man in a batik shirt, a woman in a hijab, an old man with a cap) chat cheerfully and point out the window toward the kiosk across the street. Pak Kumis stands behind his counter in the background, frozen mid-stir. Empty space at the top-left for a speech bubble.
```

**H03_2.png · K**
```
Dramatic close-up of Pak Kumis, shocked: eyes wide, mustache trembling, a big sweat drop on his forehead, comedic anime shock lines in the background. Empty space at the top for a speech bubble.
```

**H03_3.png · K**
```
Pak Kumis crosses the street pretending to be casual: hands clasped behind his back, chin up, whistling, but eyes sneakily side-glancing toward the martabak kiosk. Comedic pose. Empty space at the top-right for a speech bubble.
```

## Hari 4: Gosip Pasar
Referensi: sari.

**H04_1.png · L**
```
Wide shot of a busy Indonesian traditional morning market. Mbak Sari (reference: olive-green bob hair, yellow banana hair clip, light-blue shirt, green apron with a pink flower) stirs a big pot of homemade strawberry jam at her small stall; rows of red jam jars and cans of corned beef on the shelf. Warm morning light. Empty sky area at the top.
```

**H04_2.png · K**
```
Two cheerful Indonesian ladies with shopping baskets gossip in front of Mbak Sari's stall, one excitedly talking with a hand by her mouth. Mbak Sari in the background turns her head toward them with a curious smile. Empty space at the top-left for a speech bubble.
```

**H04_3.png · K**
```
Mbak Sari walks happily down the street carrying a woven basket full of red strawberry jam jars and a few cans of corned beef, determined smile. Empty space at the top-right for a speech bubble.
```

## Hari 5: Notifikasi
Referensi: remaja_belanja (Dinda).

**H05_1.png · K**
```
Night, cozy teenage bedroom lit by a desk lamp and phone glow. Dinda (reference: brown shoulder-length hair, yellow polka-dot bow headband, blue hoodie) lies on her stomach on the bed, tapping the upload button on her phone, which shows a video of a delicious martabak. Excited face. Empty space at the top for a speech bubble.
```

**H05_2.png · K**
```
Morning, bedhead. Dinda sits up in bed, jaw dropped, staring at her phone which explodes with notifications: floating hearts, comment icons, and a big view counter. Comedic shocked expression. Empty space at the top-left. Phone screen text may read "10K".
```

**H05_3.png · L**
```
Dinda runs excitedly down the kampung street toward the martabak kiosk, waving her phone high in the air, hair and hoodie flying, motion lines. Bright morning. Empty space at the top for a speech bubble.
```

## Hari 6: Martabak Dua Sekawan
Referensi: oma_lastri, abah, pak_kumis, dalam kios Abah. Halaman 2 (panel 4–6) pakai tambahan prompt kilas balik.

**H06_1.png · L**
```
Late afternoon, warm orange light inside the martabak kiosk. Oma Lastri (reference: elderly woman, white hair in a bun, big patterned blue headwrap, blue kebaya) stands at the counter, gazing tenderly at an old framed photo hanging on the kiosk wall. Nostalgic, quiet mood. Empty space at the top for a speech bubble.
```

**H06_2.png · K**
```
Close-up of an old faded photograph in a wooden frame: two young Indonesian men smiling side by side in front of a street food cart with a hand-painted sign reading "Martabak Dua Sekawan". One young man (a young Abah: black hair, maroon peci) holds dough, the other (a young Pak Kumis: thin black mustache, headband) holds a griddle. Photo slightly yellowed with worn corners. Empty space at the bottom for a speech bubble.
```

**H06_3.png · K**
```
Oma Lastri nods gently with a hand on her chest, kind nostalgic smile, eyes slightly closed. Warm afternoon light. Empty space at the top-right for a speech bubble.
```

**H06_4.png · L**
```
Flashback, 30 years ago. A busy night street with a martabak cart signed "Martabak Dua Sekawan", a long line of happy customers. Young Abah (black hair, maroon peci, about 25 years old) kneads dough; young Pak Kumis (about 20, thin black mustache, headband, no chef hat) flips martabak on the griddle. Both laughing together. Empty space at the top for a caption. Flashback: warm sepia tones, slightly faded film grain, soft vignette.
```

**H06_5.png · K**
```
Flashback. Young Abah and young Pak Kumis argue angrily face to face beside the cart, a bowl of dough knocked over and spilling. Tense, dramatic angle. Empty space at the top for two speech bubbles. Flashback: warm sepia tones, slightly faded film grain, soft vignette.
```

**H06_6.png · K**
```
Flashback. Young Pak Kumis walks away down the street carrying his griddle, seen from behind. Young Abah stands alone next to the cart, watching him go, sad. Long shadows, lonely mood. Empty space at the bottom for a caption. Flashback: warm sepia tones, slightly faded film grain, soft vignette.
```

## Hari 7: Pagi di Kandang
Referensi: bayu, ojek (Bang Udin).

**H07_1.png · L**
```
Early morning in an Indonesian village, light mist, rice fields in the background. Bayu (reference: teen boy, spiky light-blue hair, dark navy sweater over plaid shirt) collects duck eggs into a basket at a bamboo duck pen while a few white ducks chase him playfully. Fresh, cheerful mood. Empty space at the top.
```

**H07_2.png · K**
```
Bayu and his father (a friendly village farmer in a straw hat) load a basket of duck eggs and a wrapped bundle of fresh beef onto Bang Udin's ojek motorbike. Bang Udin (blue helmet, mustache) gives a thumbs up.
```

**H07_3.png · K**
```
Bayu rides on the back of Bang Udin's motorbike along a village road toward town, holding the egg basket carefully, big smile, wind in his hair. Empty space at the top-right for a speech bubble.
```

## Hari 8: Poster Festival
Referensi: laras.

**H08_1.png · L**
```
Inside a kampung youth community hall (karang taruna). Laras (reference: long purple hair with bangs, black bow, round glasses, pink frilly blouse) pins a colorful festival poster on the notice board while other teenagers carry festival banners and bunting in the background. Empty space at the top.
```

**H08_2.png · K**
```
Close-up of a colorful hand-made festival poster on a cork board. Large title "FESTIVAL KULINER KAMPUNG", subtitle "Lomba Martabak Terenak", and a small trophy illustration with "Juara Bertahan: Martabak Kumis 5x". Cheerful, readable lettering.
```

**H08_3.png · K**
```
Laras looks at her notebook with a satisfied smile; the page has a list with one name circled many times. She is about to slip an invitation envelope into her folder. Empty space at the top-right for a speech bubble.
```

## Hari 9: Pengakuan
Referensi: pak_kumis, abah, latar kios Pak Kumis.

**H09_1.png · L**
```
Dusk, deep orange and purple sky, quiet empty street. Pak Kumis stands alone in front of his closed shop across the street, staring at the martabak kiosk for a long time. Long shadows, melancholic mood. No empty area needed.
```

**H09_2.png · K**
```
Pak Kumis slowly crosses the street toward the viewer at dusk, his long shadow stretching behind him, calm and serious expression. Empty space at the top for two speech bubbles.
```

**H09_3.png · K**
```
Close-up of Pak Kumis looking down, eyes hidden by the shadow of his chef hat, mustache drooping, emotional and quiet. Dim warm light. Empty space at the top-left for a speech bubble.
```

**H09_4.png · K**
```
Flashback. Young Abah (black hair, maroon peci) gently guides the hands of young Pak Kumis (thin mustache, headband) as they mix martabak dough together in a big bowl, both focused and smiling. Empty space at the top for a speech bubble. Flashback: warm sepia tones, slightly faded film grain, soft vignette.
```

**H09_5.png · K**
```
Pak Kumis looks straight at the viewer with a small, sincere smile for the first time, determined eyes. Dusk light on his face. Empty space at the top for two speech bubbles.
```

**H09_6.png · L**
```
Pak Kumis leans on the kiosk counter, turning his face to the side, a little embarrassed, faint blush, rubbing the back of his neck. Warm lamp light of the kiosk at dusk. Empty space at the top-left for a speech bubble.
```

## Hari 10: Pagi Festival
Referensi: abah, pak_kumis.

**H10_1.png · K**
```
Morning. A kampung street decorated for a festival: colorful bunting, red-and-white flags, paper umbrellas, a small stage at the end of the street, villagers arriving happily. Bright festive mood.
```

**H10_2.png · K**
```
From behind, the player stands on a small stool hanging a decorative flag on the martabak kiosk's awning. Bright festival morning, bunting overhead.
```

**H10_3.png · K**
```
Across the street, Pak Kumis ties his apron firmly with a serious, focused face, his shiny griddle ready on the counter. Competitive mood.
```

**H10_4.png · K**
```
Abah walks toward the viewer with a wooden cane, beaming with a big proud smile, festival bunting behind him. Empty space at the top-right for a speech bubble.
```

## Tamat: Dua Juara / Tahun Depan Lagi
Referensi: abah, pak_kumis. Panel 2 ada dua versi; buat keduanya.

**TAMAT_1.png · T**
```
Night. A kampung festival stage with string lights and colorful bunting. A cheerful MC in a batik shirt opens an envelope at the microphone; a crowd of villagers claps in the foreground (seen from behind). Empty space at the top for a speech bubble.
```

**TAMAT_2a.png · T** (versi Dua Juara)
```
Night, festival stage. Two golden trophies shine side by side on a table under the spotlight, confetti falling. Joyful mood. Empty space at the top for a speech bubble.
```

**TAMAT_2b.png · T** (versi Tahun Depan Lagi)
```
Night, festival stage. Pak Kumis raises one golden trophy under the spotlight, confetti falling, but he glances sideways toward the crowd with a respectful look. Empty space at the top for a speech bubble.
```

**TAMAT_3.png · K**
```
Night, on the festival stage. Abah and Pak Kumis stand face to face, a bit awkward at first, then both laughing heartily. String lights behind them. Empty space at the top for two speech bubbles.
```

**TAMAT_4.png · K**
```
Close-up of two old hands shaking firmly (Abah's sleeve cream, Pak Kumis's sleeve white chef jacket). Behind them, a faint ghostly sepia overlay of two young hands shaking in front of the "Martabak Dua Sekawan" cart. Touching mood. Empty space at the top for a speech bubble.
```

**TAMAT_5.png · L**
```
Night. The martabak kiosk glowing warmly with its lamps on, festival bunting still hanging. Abah puts an arm around the shoulder of the player (seen from behind), both looking at the kiosk. Peaceful, happy ending mood. Empty sky area at the top for a speech bubble and the closing caption.
```

---

**Total: 43 gambar** (42 panel + 1 versi piala).
