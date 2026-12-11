# Lab 7 — Glimmer Grotto, part 6

Tehlikeler, ölümcül su ve yıldız atmak. Proje: [`GlimmerGrotto/`](../../GlimmerGrotto/) (Lab 6'nın devamı).

Menü **Glimmer Grotto → 6. Lab 7'yi kur** (önce 1-5. adımlar çalışmış olmalı). Araç aşama aşama büyür:
her PR kılavuzun bir bölümünü ekler, menü o ana kadar gelen her şeyi kurar. Yeni layer'lar, sorting layer
`ProjectSettings` dosyalarında hazır gelir: **Unity kapalıyken** `git pull` yap.

## Aşamalar

| Aşama | Kılavuz | Ne eklendi |
| ----- | ------- | ---------- |
| 1 | Part 1 | Dikenler: adil fizik şekli, Hazards tilemap'i ve layer'ı |

## Neler yapıldı

| Part | Ne | Nerede |
| ---- | -- | ------ |
| 1 | `Spikes` sprite'ı (32 PPU, Point); **Custom Physics Shape**: iki dikenin üstünde tek, 4 noktalı şekil, resmin biraz **içinde** (adil) | `Assets/Sprites` |
| 1 | Diken karosu `Assets/Tiles/Spikes.asset`, MainPalette'te mantarın yanında | MainPalette |
| 1 | **Hazards** tilemap'i: layer **Hazards** (User Layer 12), sorting layer **Hazards** (Climbing ile Enemy arası); Tilemap Collider 2D (composite yok), Rigidbody 2D **Static** | Level1 |
| 1 | İki diken: başlangıcın sağındaki alçak çıkıntının sağ ucunda (x −10, −9) | Level1 |
| 1 | Matris: Hazards × Background ve Hazards × Enemy boş | Physics 2D |

Kılavuzdaki **spikes** bu paketteki `Spikes.png`'dir. **star.png** derste dağıtılan bir dosya; bu depodaki, kılavuzdaki
ölçülere göre (58 × 65, yumuşak kenarlı sarı yıldız) çizilmiş bir yer tutucudur. Hocanın dosyası varsa aynı adla
`Assets/Sprites/star.png`'nin üstüne koy; `.meta` dosyası aynı kaldığı için prefab onu kullanmaya devam eder.

### Katmanlar ve sıralar

| User Layer | Ad | Kim |
| ---------- | -- | --- |
| 6 | Ground | Platforms |
| 7 | Climbing | Climbing tilemap'i |
| 8 | Player | Fatih |
| 9 | Background | Background (hiçbir şeyle çarpışmaz) |
| 10 | Bouncing | Bouncing |
| 11 | Enemy | Gloop |
| 12 | Hazards | Hazards |

Sorting layer sırası (arkadan öne): Default, Background, Water, Platforms, Climbing, **Hazards**, Enemy, Player.

## Deneme

1. **Unity kapalıyken** `git pull`, sonra Unity'de projeyi aç, derlemenin bitmesini bekle.
1. Menüden **Glimmer Grotto → 6. Lab 7'yi kur**.
1. **Play**, Game'e tıkla:
   - Başlangıcın sağındaki çıkıntıda iki diken: Fatih üstlerinde zarar görmeden durur (sonraki aşamada ölümcül).

## Tamamlama listesi

- [x] Hazards (layer ve sorting layer Hazards) adil fizik şekilli dikenler, Tilemap Collider 2D ve statik Rigidbody 2D taşır
- [ ] Unity'de doğrulama: aracı çalıştır, Play ile dene, sahne, prefab'lar ve ayarları commit et
