# Lab 6 — Glimmer Grotto, part 5

Fizik malzemeleri, devriye gezen bir düşman ve yakalanma. Proje: [`GlimmerGrotto/`](../../GlimmerGrotto/) (Lab 5'in devamı).

Menü **Glimmer Grotto → 5. Lab 6'yı kur** (önce 1-4. adımlar çalışmış olmalı). Araç aşama aşama büyür:
her PR kılavuzun bir bölümünü ekler, menü o ana kadar gelen her şeyi kurar.

## Aşamalar

| Aşama | Kılavuz | Ne eklendi |
| ----- | ------- | ---------- |
| 1 | Part 1 | Mantar, Bouncing tilemap'i, çukur, Bouncy ve Slippery malzemeleri |
| 2 | Part 2 | Ayaklar: ikinci collider; zıplama ve tırmanma ayaklara sorar |
| 3 | Part 3 | Gloop: boş bir GameObject'ten düşman, animasyonu |
| 4 | Part 4 | `EnemyMovement`, kenar sensörü, Enemy layer'ı |
| 5 | Part 5 | `isAlive` ve `Die`: yakalanınca kontroller durur |

## Neler yapıldı

| Part | Ne | Nerede |
| ---- | -- | ------ |
| 1 | `Mushroom.png` (Pixels Per Unit 32, Point); **Custom Physics Shape** şapkanın üstünü izler, sonra dümdüz tabana iner | `Assets/Sprites` |
| 1 | Mantar karosu `Assets/Tiles/Mushroom.asset`, MainPalette'te merdivenin yanında | MainPalette |
| 1 | **Bouncing** tilemap'i: layer **Bouncing** (User Layer 10), sorting layer **Platforms**; Tilemap Collider 2D (Material **Bouncy**, composite yok), Rigidbody 2D **Static** | Level1 |
| 1 | Çukur: sağdaki merdivenin sağında 2 karo geniş, 5 karo derin (Fatih zıplayarak çıkamaz); dibinde iki mantar | Level1 |
| 1 | **Bouncy** (Friction 0.4, Bounciness **1.2**), **Slippery** (Friction **0**, Bounciness 0); combine modları varsayılan | `Assets/Materials` |
| 1 | Slippery Fatih'in Capsule Collider 2D'sinde; matriste Background–Bouncing kutusu boş | prefab, Physics 2D |
| 2 | Kapsül Fatih kadar geniş (22 piksel = 0.6875); ayaklarda **Box Collider 2D** (18 × 3 piksel, alt kenarı kapsülün tabanıyla aynı hizada), Material Slippery | prefab |
| 2 | `feetCollider`: `OnJump` ve `ClimbLadder` artık ayaklara sorar; duvara yaslanınca zıplanmaz | PlayerMovement |
| 3 | **Gloop (Enemy)**: Sprite Renderer (`SPA_Enemy_Right_Red_0`, sorting layer **Enemy**), Rigidbody 2D **Kinematic**, yatay Capsule Collider 2D gövdesinde, Animator | Level1 |
| 3 | `Gloop` klibi (kare 0–5, Loop Time) ve tek durumlu `Gloop` controller'ı | `Assets/Animations` |
| 3 | Sorting layer **Enemy**, Climbing ile Player arasında | Tags and Layers |
| 4 | `EnemyMovement`: Kinematic gövdeyi `linearVelocity` ile yürütür, `OnTriggerExit2D`'de döner, `FlipFacing` ile aynalanır; Move Speed **1** | `Assets/Scripts`, Gloop |
| 4 | Kenar sensörü: ön kenarda ince dik **trigger Box Collider 2D**, ortadan zeminin içine | Gloop |
| 4 | Layer **Enemy** (User Layer 11); matriste Enemy satırı ve sütunu yalnızca **Ground, Player, Enemy** | Physics 2D |
| 5 | `isAlive`, `enemyMask`, `Die()`: gövde Enemy'ye değince `isAlive = false`; `Update`, `OnMove`, `OnJump` en başta `if (!isAlive) return;` | PlayerMovement |

Kılavuzdaki adlar bu pakette şöyle: **enemy_pink** = `SPA_Enemy_Right_Red` (6 karelik pembe damla),
**player_purple_12** = `SPA_Player_Bronze_12` (sırtüstü, bacaklar havada), **mushroom.png** = `Mushroom.png`.

### Katmanlar

| User Layer | Ad | Kim |
| ---------- | -- | --- |
| 6 | Ground | Platforms |
| 7 | Climbing | Climbing tilemap'i |
| 8 | Player | Fatih |
| 9 | Background | Background tilemap'i (hiçbir şeyle çarpışmaz) |
| 10 | Bouncing | Bouncing tilemap'i |
| 11 | Enemy | Gloop (yalnızca Ground, Player ve Enemy ile) |

Sorting layer sırası (arkadan öne): Default, Background, Water, Platforms, Climbing, **Enemy**, Player.

## Deneme

1. `git pull`, Unity'de projeyi aç, derlemenin bitmesini bekle (Console'da kırmızı hata olmamalı).
1. Menüden **Glimmer Grotto → 5. Lab 6'yı kur**.
1. **Play**, Game'e tıkla:
   - Sağdaki merdivenin sağındaki **çukura** düş: mantarlar Fatih'i her seferinde biraz daha yükseğe atar; A/D ile çıkar.
   - Bir duvara koşup tuşu basılı tut: Fatih yapışmaz, **kayar**.
   - Duvara yaslanıp **Space**'e bas: zıplamaz. Zeminde zıplar, merdivenler eskisi gibi çalışır.
   - Soldaki merdivenle platforma çık: **Gloop** platformda devriye gezer, kenarlarda döner, hep yürüdüğü yöne bakar.
   - Gloop'a değ: o andan sonra hiçbir tuş çalışmaz (Space dahil).

## Tamamlama listesi

- [x] Bouncing (layer Bouncing, sorting layer Platforms) fizik şekilli mantarlar taşır; Tilemap Collider 2D'de Bouncy (1.2); Fatih sekiyor
- [x] Fatih'in kapsülünde ve ayaklarında Slippery (Friction 0): duvarlardan kayar
- [x] Zıplama ve tırmanma ayaklarla: duvardan zıplama yok
- [x] Gloop (Enemy) (layer Enemy, sorting layer Enemy, Kinematic) platformda devriye gezer, uçurumda ve duvarda döner, yürüdüğü yöne bakar
- [x] Matriste Enemy satırı ve sütunu yalnızca Ground, Player ve Enemy; Background yine hiçbir şeyle çarpışmaz
- [x] Gloop Fatih'e değince kontroller durur (Space dahil)
- [ ] Unity'de doğrulama: aracı çalıştır, Play ile dene, sahne, prefab ve ayarları commit et
