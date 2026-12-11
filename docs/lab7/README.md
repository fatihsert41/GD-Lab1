# Lab 7 — Glimmer Grotto, part 6

Tehlikeler, ölümcül su ve yıldız atmak. Proje: [`GlimmerGrotto/`](../../GlimmerGrotto/) (Lab 6'nın devamı).

Menü **Glimmer Grotto → 6. Lab 7'yi kur** (önce 1-5. adımlar çalışmış olmalı). Araç aşama aşama büyür:
her PR kılavuzun bir bölümünü ekler, menü o ana kadar gelen her şeyi kurar. Yeni layer'lar, sorting layer
`ProjectSettings` dosyalarında hazır gelir: **Unity kapalıyken** `git pull` yap.

## Aşamalar

| Aşama | Kılavuz | Ne eklendi |
| ----- | ------- | ---------- |
| 1 | Part 1 | Dikenler: adil fizik şekli, Hazards tilemap'i ve layer'ı |
| 2 | Part 2 | Ölümcül dokunuş: `dangerMask`, `body.IsTouchingLayers`, ölümcül su |
| 3 | Part 3 | Gun (boş çocuk), yıldız, Bullet prefab'ı ve layer'ı |
| 4 | Part 4 | Ateş: `OnAttack` ve `Instantiate` |
| 5 | Part 5 | Uçan yıldızlar: yerçekimsiz Dynamic gövde, `Bullet.cs`, `FindAnyObjectByType` |

## Neler yapıldı

| Part | Ne | Nerede |
| ---- | -- | ------ |
| 1 | `Spikes` sprite'ı (32 PPU, Point); **Custom Physics Shape**: iki dikenin üstünde tek, 4 noktalı şekil, resmin biraz **içinde** (adil) | `Assets/Sprites` |
| 1 | Diken karosu `Assets/Tiles/Spikes.asset`, MainPalette'te mantarın yanında | MainPalette |
| 1 | **Hazards** tilemap'i: layer **Hazards** (User Layer 12), sorting layer **Hazards** (Climbing ile Enemy arası); Tilemap Collider 2D (composite yok), Rigidbody 2D **Static** | Level1 |
| 1 | İki diken: başlangıcın sağındaki alçak çıkıntının sağ ucunda (x −10, −9) | Level1 |
| 1 | Matris: Hazards × Background ve Hazards × Enemy boş | Physics 2D |
| 2 | `dangerMask = LayerMask.GetMask("Enemy", "Hazards")` (2¹¹ + 2¹² = 6144) | PlayerMovement |
| 2 | `Die` artık **Rigidbody 2D**'ye sorar: `body.IsTouchingLayers(dangerMask)`: gövde de ayaklar da sayılır; `bodyCollider` alanı silindi | PlayerMovement |
| 2 | **Water** tilemap'i layer **Hazards**'ta (sorting layer Water kaldı), **trigger** Tilemap Collider 2D, Rigidbody 2D Static: bütün su ölümcül | Level1 |
| 3 | Fatih'in prefab'ında boş çocuk **Gun**: elinin hizasında, biraz önde (0.4, −0.2); Scene'de renkli elmas | prefab |
| 3 | `star.png` (58 × 65, **100 PPU, Bilinear**: piksel sanatı değil) | `Assets/Sprites` |
| 3 | **Bullet** prefab'ı: Sprite Renderer (star, sorting layer **Player**, Order in Layer **−1**), layer **Bullet** (13); sahnede örneği yok | `Assets/Prefabs` |
| 3 | Matris: Bullet yalnızca **Ground** ve **Enemy** ile | Physics 2D |
| 4 | `[SerializeField] GameObject bullet`, `[SerializeField] Transform gun`; `OnAttack`: `Instantiate(bullet, gun.position, transform.rotation)`; yakalanan Fatih ateş etmez | PlayerMovement |
| 4 | Bullet ve Gun alanları **prefab'da** dolu (sahnedeki örnekte değil) | prefab |
| 5 | Bullet prefab'ı: Rigidbody 2D **Dynamic**, **Gravity Scale 0**, **Continuous**; **Circle Collider 2D** Radius **0.2** | `Assets/Prefabs` |
| 5 | `Bullet.cs`: Bullet Speed 20; `Start`'ta bir kez `FindAnyObjectByType<PlayerMovement>()`, `xSpeed = localScale.x × bulletSpeed`; `Update`'te `linearVelocity = (xSpeed, 0)` | `Assets/Scripts` |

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
| 12 | Hazards | Hazards ve Water |
| 13 | Bullet | Bullet prefab'ı (yalnızca Ground ve Enemy ile) |

Sorting layer sırası (arkadan öne): Default, Background, Water, Platforms, Climbing, **Hazards**, Enemy, Player.

## Deneme

1. **Unity kapalıyken** `git pull`, sonra Unity'de projeyi aç, derlemenin bitmesini bekle.
1. Menüden **Glimmer Grotto → 6. Lab 7'yi kur**.
1. **Play**, Game'e tıkla:
   - Başlangıcın hemen sağındaki **su** artık ölümcül: üstünden zıpla. Çıkıntıdaki **dikenlere** yandan değ ya da üstüne in: oyun biter.
   - Gloop'a yandan değ ya da sırtına in: yine biter.
   - **Sol tık** ya da **Enter**: yıldız Fatih'in baktığı yöne uçar, Fatih'in içinden geçer, duvarda durur.

## Tamamlama listesi

- [x] Hazards (layer ve sorting layer Hazards) adil fizik şekilli dikenler, Tilemap Collider 2D ve statik Rigidbody 2D taşır
- [x] Water layer Hazards'ta, trigger Tilemap Collider 2D'li; hâlâ sorting layer Water'da çizilir
- [x] `Die` Rigidbody 2D'ye `dangerMask` (Enemy + Hazards) ile sorar: diken, su ve Gloop her yönden öldürür
- [x] Fatih'in prefab'ında Gun; `OnAttack` var, Bullet ve Gun alanları prefab'da dolu
- [x] Bullet prefab'ı (star, layer Bullet, sorting layer Player, Order −1): yerçekimsiz Dynamic Rigidbody 2D, 0.2 yarıçaplı Circle Collider 2D, Bullet script'i
- [x] Matriste Background hiçbir şeyle, Enemy Ground/Player/Enemy/Bullet ile, Bullet yalnızca Ground ve Enemy ile çarpışır
- [ ] Unity'de doğrulama: aracı çalıştır, Play ile dene, sahne, prefab'lar ve ayarları commit et
