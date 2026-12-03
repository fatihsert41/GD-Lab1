# Lab 5 — Glimmer Grotto, part 4

Merdivenler, tırmanma, Cinemachine ve duruma göre değişen kamera. Proje: [`GlimmerGrotto/`](../../GlimmerGrotto/) (Lab 4'ün devamı).

Menü **Glimmer Grotto → 4. Lab 5'i kur** (önce 1, 2 ve 3. adımlar çalışmış olmalı). Araç aşama aşama büyür:
her PR kılavuzun bir ya da birkaç bölümünü ekler, menü o ana kadar gelen her şeyi kurar.
Cinemachine 3.1 paketi `Packages/manifest.json`'a eklendi; proje açılınca Unity onu kendisi indirir
(Package Manager'da **Install**'a basmakla aynı sonuç).

## Aşamalar

| Aşama | Kılavuz | Ne eklendi |
| ----- | ------- | ---------- |
| 1 | Part 1 | Climbing tilemap'i, merdiven karosu ve fizik şekli, trigger collider |
| 2 | Part 2–4 | `ClimbLadder`, merdivende yerçekimi yok, tırmanma animasyonu |
| 3 | Part 5 | Cinemachine, Follow Camera |
| 4 | Part 6 | Kamera bölümün içinde: Polygon Collider 2D, Confiner 2D, Player ve Background layer'ları |

## Neler yapıldı

| Part | Ne | Nerede |
| ---- | -- | ------ |
| 1 | **Climbing** tilemap'i (Tilemaps'in çocuğu): layer **Climbing** (User Layer 7), sorting layer **Climbing** (Platforms ile Player arası) | Level1 |
| 1 | Merdiven karosu `Assets/Tiles/SPA_Ladder.asset`, MainPalette'te; iki merdiven (başlangıcın solu 8 karo, sağ taraf 9 karo) | Level1, MainPalette |
| 1 | `SPA_Ladder` sprite'ında 4 noktalı **Custom Physics Shape**: raylardan biraz içeride, tepeden tabana | `Assets/Sprites` |
| 1 | Tilemap Collider 2D (**Merge**), Composite Collider 2D (**Is Trigger**, **Polygons**), Rigidbody 2D **Static** | Climbing |
| 2 | `ClimbLadder()`: merdivendeyken y hızı = `moveInput.y × climbSpeed`, x'e dokunmaz; Climb Speed **5** | PlayerMovement |
| 3 | `gravityScaleAtStart` (Start'ta Inspector'dan okunur); merdivende yerçekimi 0, çıkınca geri | PlayerMovement |
| 4 | `IsClimbingHash`, `IsMovingVertically()`: tırmanma animasyonu yalnızca W/S basılıyken | PlayerMovement |
| 5 | Cinemachine 3; Main Camera'da **Cinemachine Brain** | manifest, Level1 |
| 5 | **Follow Camera**: Orthographic Size **4.5**, Tracking Target Fatih, Position Composer (Screen Position 0, 0; **Dead Zone** 0.2 × 0.2; Damping 1, 1, 1) | Level1 |
| 6 | Background bölümün sınırına (48 × 27 karo) kırpıldı, **Polygon Collider 2D**; layer **Background** (9); Fatih layer **Player** (8) | Level1, prefab |
| 6 | Layer Collision Matrix: **Background satırı ve sütunu boş**, gerisi işaretli | Physics 2D |
| 6 | Follow Camera'da **Cinemachine Confiner 2D**, Bounding Shape 2D = Background | Level1 |

Kılavuzdaki `ladder` sprite'ı bu paketteki **SPA_Ladder**'dır.

### Katmanlar

| User Layer | Ad | Kim | Ne için |
| ---------- | -- | --- | ------- |
| 6 | Ground | Platforms | zıplama kontrolü (Lab 4) |
| 7 | Climbing | Climbing tilemap'i | tırmanma kontrolü |
| 8 | Player | Fatih | matriste Fatih'in neyle çarpıştığını tek yerde görmek |
| 9 | Background | Background tilemap'i | kamera sınırı; hiçbir şeyle çarpışmaz |

Sorting layer sırası (arkadan öne): Default, Background, Water, Platforms, **Climbing**, Player.

## Deneme

1. `git pull`, Unity'de projeyi aç, derlemenin bitmesini bekle (Console'da kırmızı hata olmamalı).
   Cinemachine ilk açılışta indirilir.
1. Menüden **Glimmer Grotto → 4. Lab 5'i kur**.
1. Game görünümünün üstündeki en-boy listesinden **16:9** seç.
1. **Play**, Game'e tıkla:
   - Fatih'in hemen **solundaki merdivene** yürü: önünden geçer, merdivene takılmaz.
   - **W** ile tırman, **S** ile in. A/D merdivende de çalışır.
   - Yarı yolda bırak: Fatih olduğu yerde kalır (Inspector'da Gravity Scale 0). Merdivenden çıkınca tekrar 8 olur.
   - Tırmanırken Climbing animasyonu, merdivende dururken Idling oynar.
   - Kamera Fatih'i yumuşakça izler; küçük adımlarda kıpırdamaz (Dead Zone).
   - Bölümün kenarına koş: kamera duvarda durur, dışarıdaki boşluğu göstermez.

**Save During Play** bir Editor ayarıdır, depoya girmez: kamerayı Play'de ayarlayıp değerleri saklamak için
herhangi bir Cinemachine Camera'da kutusunu bir kez işaretle.

## Tamamlama listesi

- [x] Climbing tilemap'i Climbing layer'ında ve sorting layer'ında; merdiven sprite'ının 4 noktalı fizik şekli; Tilemap Collider 2D (Merge), Composite Collider 2D (Is Trigger, Polygons), statik Rigidbody 2D
- [x] W ve S Climb Speed 5 ile tırmandırır; merdivende A ve D çalışır; başka yerde W ve S bir şey yapmaz
- [x] Merdivende durduğu yerde kalır; çıkınca Inspector'daki yerçekimi geri gelir
- [x] Climbing yalnızca merdivende W ya da S basılıyken oynar
- [x] Cinemachine 3 kurulu, Main Camera'da Cinemachine Brain
- [x] Kamera, Background layer'ındaki ve hiçbir şeyle çarpışmayan Polygon Collider 2D'nin içinde kalır; Fatih Player layer'ında
- [ ] Unity'de doğrulama: aracı çalıştır, Play ile dene, sahne, prefab ve ayarları commit et
