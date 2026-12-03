# Lab 5 — Glimmer Grotto, part 4

Merdivenler, tırmanma, Cinemachine ve duruma göre değişen kamera. Proje: [`GlimmerGrotto/`](../../GlimmerGrotto/) (Lab 4'ün devamı).

Menü **Glimmer Grotto → 4. Lab 5'i kur** (önce 1, 2 ve 3. adımlar çalışmış olmalı). Araç aşama aşama büyür:
her PR kılavuzun bir ya da birkaç bölümünü ekler, menü o ana kadar gelen her şeyi kurar.

## Aşamalar

| Aşama | Kılavuz | Ne eklendi |
| ----- | ------- | ---------- |
| 1 | Part 1 | Climbing tilemap'i, merdiven karosu ve fizik şekli, trigger collider |

## Neler yapıldı

| Part | Ne | Nerede |
| ---- | -- | ------ |
| 1 | **Climbing** tilemap'i (Tilemaps'in çocuğu): layer **Climbing** (User Layer 7), sorting layer **Climbing** (Platforms ile Player arası) | Level1 |
| 1 | Merdiven karosu `Assets/Tiles/SPA_Ladder.asset`, MainPalette'te; iki merdiven (başlangıcın solu 8 karo, sağ taraf 9 karo) | Level1, MainPalette |
| 1 | `SPA_Ladder` sprite'ında 4 noktalı **Custom Physics Shape**: raylardan biraz içeride, tepeden tabana | `Assets/Sprites` |
| 1 | Tilemap Collider 2D (**Merge**), Composite Collider 2D (**Is Trigger**, **Polygons**), Rigidbody 2D **Static** | Climbing |

Kılavuzdaki `ladder` sprite'ı bu paketteki **SPA_Ladder**'dır.

### Katmanlar

| User Layer | Ad | Kim | Ne için |
| ---------- | -- | --- | ------- |
| 6 | Ground | Platforms | zıplama kontrolü (Lab 4) |
| 7 | Climbing | Climbing tilemap'i | tırmanma kontrolü |

Sorting layer sırası (arkadan öne): Default, Background, Water, Platforms, **Climbing**, Player.

## Deneme

1. `git pull`, Unity'de projeyi aç, derlemenin bitmesini bekle (Console'da kırmızı hata olmamalı).
1. Menüden **Glimmer Grotto → 4. Lab 5'i kur**.
1. **Play**, Game'e tıkla:
   - Fatih'in hemen **solundaki merdivene** yürü: önünden geçer, merdivene takılmaz.

## Tamamlama listesi

- [x] Climbing tilemap'i Climbing layer'ında ve sorting layer'ında; merdiven sprite'ının 4 noktalı fizik şekli; Tilemap Collider 2D (Merge), Composite Collider 2D (Is Trigger, Polygons), statik Rigidbody 2D
- [ ] W ve S ile tırmanma (aşama 2)
- [ ] Unity'de doğrulama: aracı çalıştır, Play ile dene, sahne, prefab ve ayarları commit et
