# Lab 7 — Glimmer Grotto, part 6

Tehlikeler, ölümcül su ve yıldız atmak. Proje: [`GlimmerGrotto/`](../../GlimmerGrotto/) (Lab 6'nın devamı).

Menü **Glimmer Grotto → 6. Lab 7'yi kur** (önce 1-5. adımlar çalışmış olmalı). Araç aşama aşama büyür:
her PR kılavuzun bir bölümünü ekler, menü o ana kadar gelen her şeyi kurar. Yeni layer'lar, sorting layer
ve Enemy tag'i
`ProjectSettings` dosyalarında hazır gelir: **Unity kapalıyken** `git pull` yap.

## Aşamalar

| Aşama | Kılavuz | Ne eklendi |
| ----- | ------- | ---------- |
| 1 | Part 1 | Dikenler: adil fizik şekli, Hazards tilemap'i ve layer'ı |
| 2 | Part 2 | Ölümcül dokunuş: `dangerMask`, `body.IsTouchingLayers`, ölümcül su |
| 3 | Part 3 | Gun (boş çocuk), yıldız, Bullet prefab'ı ve layer'ı |
| 4 | Part 4 | Ateş: `OnAttack` ve `Instantiate` |
| 5 | Part 5 | Uçan yıldızlar: yerçekimsiz Dynamic gövde, `Bullet.cs`, `FindAnyObjectByType` |
| 6 | Part 6 | Vuruş: Enemy tag'i, `OnCollisionEnter2D`, `Destroy` |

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
| 6 | **Enemy** tag'i; Gloop (Enemy) bu tag'de | Tags and Layers, Level1 |
| 6 | `OnCollisionEnter2D`: `CompareTag("Enemy")` → Gloop ve yıldız yok; değilse (duvar) `Destroy(gameObject, 1f)` | Bullet.cs |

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
   - **Sol tık** ya da **Enter**: yıldız Fatih'in baktığı yöne uçar. Gloop'u vurursa ikisi de yok olur; duvara saplanırsa bir saniye sonra kaybolur.

## Tamamlama listesi

- [x] Hazards (layer ve sorting layer Hazards) adil fizik şekilli dikenler, Tilemap Collider 2D ve statik Rigidbody 2D taşır
- [x] Water layer Hazards'ta, trigger Tilemap Collider 2D'li; hâlâ sorting layer Water'da çizilir
- [x] `Die` Rigidbody 2D'ye `dangerMask` (Enemy + Hazards) ile sorar: diken, su ve Gloop her yönden öldürür
- [x] Fatih'in prefab'ında Gun; `OnAttack` var, Bullet ve Gun alanları prefab'da dolu
- [x] Bullet prefab'ı (star, layer Bullet, sorting layer Player, Order −1): yerçekimsiz Dynamic Rigidbody 2D, 0.2 yarıçaplı Circle Collider 2D, Bullet script'i
- [x] Matriste Background hiçbir şeyle, Enemy Ground/Player/Enemy/Bullet ile, Bullet yalnızca Ground ve Enemy ile çarpışır
- [x] Yıldızlar Fatih'in baktığı yöne uçar, Gloop'u ilk vuruşta yok eder, duvarda bir saniye kalır
- [ ] Unity'de doğrulama: aracı çalıştır, Play ile dene, sahne, prefab'lar ve ayarları commit et

## Yansıma soruları

**1. Dikenin fizik şekli neden resminden küçük, mantarınki neden büyük?**
İkisi de oyuncunun tarafında. Mantarda oyuncu isabet ister: cömert şekil, kıl payı kaçırmayı sekmeye çevirir. Dikende
oyuncu ıskalamak ister: adil şekil, kıl payı ıskalamayı ıskalama olarak bırakır. Oyuncu bir piksel yüzünden kurtulmayı
affeder, bir piksel yüzünden ölmeyi asla.

**2. `LayerMask.GetMask("Enemy", "Hazards")` ne döndürür, `IsTouchingLayers` onu nasıl kullanır?**
Her layer için bir biti açık tek bir sayı: Enemy 11, Hazards 12 → 2¹¹ + 2¹² = 2048 + 4096 = **6144**. `IsTouchingLayers`
collider'ın değdiği her şeyin layer bitine bakar; maskedeki bitlerden herhangi biri tutarsa true döner.

**3. Yalnızca kapsüle soran Die neden bir tehlikeyi kaçırabilir? `Rigidbody2D.IsTouchingLayers` neye sorar?**
Fatih ayaklarının (düz kutu) üstünde durur. Sivri bir uçta ya da Gloop'un yuvarlak sırtında kutu tepeye değer, kapsülün
yuvarlak altı bir kıl payı yukarıda kalır: tehlikeye ayaklar değer, gövde değmez, Die bir şey görmez.
`Rigidbody2D.IsTouchingLayers` o gövdeye bağlı **bütün** collider'lara, kapsüle ve kutuya, tek seferde sorar.

**4. Su neden trigger da dikenler değil? Katı su ne yapardı?**
Katı su bir buz levhası gibi Fatih'i taşırdı: yüzeye iner, üstünde durur, ölüm tekmesi onu yine yüzeye düşürür ve
kayardı. Trigger hiçbir şeyi itmez, Fatih içine batar; trigger teması yine `IsTouchingLayers` için sayılır. Dikenler
üstüne inilen bir şey, içine düşülen değil: katı kalırlar.

**5. Water tilemap'i layer Hazards'ta ve sorting layer Water'da. İkisi neye karar verir?**
**Layer** neyin neye değdiğine: fizik, matris ve `dangerMask`. **Sorting layer** nerede çizildiğine: su kayanın
arkasında kalır. İkisi birbirinden bağımsız. (Unity'nin kendi **Water** layer'ı, 4 numara, bizim tilemap'le ilgisiz.)

**6. Gun ne işe yarar, neden ayrı bir GameObject değil de Fatih'in çocuğu?**
Yıldızın çıkacağı yeri işaretler: gövdenin ortasından değil, elinden. Çocuk olduğu için Fatih'le birlikte hareket eder
ve döner: `FlipSprite` Fatih'i Scale X = −1 ile aynalayınca Gun da aynalanır ve hep önünde kalır. Ayrı bir nesne olsaydı
her karede konumunu elle taşımak gerekirdi.

**7. `OnAttack`'taki `Instantiate`'in üç argümanı ne demek?**
`Instantiate(bullet, gun.position, transform.rotation)`: **neyi** kopyala (Bullet prefab'ı), **nereye** (Gun'ın dünyadaki
konumu, Fatih'le birlikte taşınmış ve aynalanmış), **nasıl döndürülmüş** (Fatih'in kendi dönüşü, yani hiç; Rotation Z donuk).

**8. Bullet prefab'ı Fatih'i neden serialized bir alanla alamaz? Onu nasıl bulur, neden yalnızca Start'ta?**
Prefab bir varlıktır; hangi sahneye kopyalanacağını bilmez, sahnedeki bir nesneye referans tutamaz. Yıldız, doğduğu an
sahneyi türe göre arar: `FindAnyObjectByType<PlayerMovement>()` (sahnede tek PlayerMovement, Fatih'inki). Arama yavaştır
ve yön ateş edildiği anın yönü olmalı: Update'te okusaydı Fatih dönünce bütün yıldızlar geri dönerdi.

**9. Bullet layer'ı neden yalnızca Ground ve Enemy ile çarpışır? Bullet × Player işaretli olsaydı ne olurdu?**
Ground: yıldızlar duvara saplansın. Enemy: işin amacı. Gerisi gereksiz: merdiven, mantar, diken, su, diğer yıldızlar.
Bullet × Player işaretli olsaydı yıldız Fatih'in kapsülünün hemen yanında doğduğu için daha ilk anda Fatih'e çarpar,
onu iter ya da orada durup kalırdı.

**10. Layer ile tag farkı nedir? Matris hangisini kullanır, Bullet hangisini?**
**Layer** fizik motoru içindir: her nesnenin tam bir layer'ı vardır, projede en fazla 32 tane; matris neyin çarpışacağına
layer'larla karar verir. **Tag** script'ler içindir: bir etiket, `CompareTag` ile okunur. Matris **layer**'ı (Bullet ×
Enemy), Bullet script'i çarpışmadan sonra ne yapacağına karar vermek için **tag**'i (`CompareTag("Enemy")`) kullanır.

## Hocaya gösterme listesi

| Ne istenebilir | Nasıl gösterilir |
| -------------- | ---------------- |
| **Dikenin fizik şekli** | Project → `Assets/Sprites/Spikes` → **Open Sprite Editor → Custom Physics Shape**: iki dikenin üstünde tek, 4 noktalı şekil, resmin biraz içinde. "Mantarınki cömert, dikeninki adil." |
| **Hazards tilemap'i** | Tilemaps → **Hazards**: Layer **Hazards**, Tilemap Renderer Sorting Layer **Hazards**, Tilemap Collider 2D, Rigidbody 2D **Static**. Scene'de başlangıcın sağındaki iki diken. |
| **Matris** | **Project Settings → Physics 2D → Layer Collision Matrix**: Hazards × Background ve Hazards × Enemy boş (Gloop'un sensörü dikene takılıp dönmesin); Bullet satırında yalnızca Ground ve Enemy. |
| **Tehlike maskesi** | `PlayerMovement` → `dangerMask = LayerMask.GetMask("Enemy", "Hazards")`; `Die`: `body.IsTouchingLayers(dangerMask)`. "Rigidbody'ye soruyorum: gövde ve ayaklar birlikte; diken ucuna ayakla inse de ölür." |
| **Ölümcül su** | Tilemaps → **Water**: Layer **Hazards**, Sorting Layer **Water**, Tilemap Collider 2D **Is Trigger**. Play: suya düş, biter. "Trigger: içine batar; katı olsa üstünde kayardı." |
| **Gun** | Fatih'in prefab'ını aç (satırın sağındaki ok): çocuk **Gun**, elinin önünde, renkli elmasla. Play'de sola dön: Gun da aynalanır. |
| **Bullet prefab'ı** | `Assets/Prefabs/Bullet`: Sprite Renderer (star, Sorting Layer **Player**, Order **−1**), Layer **Bullet**, Rigidbody 2D (**Dynamic**, **Gravity Scale 0**, **Continuous**), Circle Collider 2D (**0.2**), Bullet (Speed 20). "Sahnede örneği yok; her atışta kopyalanıyor." |
| **Ateş kodu** | `OnAttack`: `if (!isAlive) return;` + `Instantiate(bullet, gun.position, transform.rotation)`. Fatih'in Inspector'ında Bullet ve Gun alanları dolu. Play'de ateş et: Hierarchy'de `Bullet(Clone)`'lar. |
| **Yön** | `Bullet.cs` → `Start`: `FindAnyObjectByType<PlayerMovement>()`, `xSpeed = localScale.x × bulletSpeed`. Play: sağa ve sola ateş et. "Start'ta bir kez: hem arama yavaş, hem yön atış anına ait." |
| **Vuruş** | Gloop (Enemy) → **Tag = Enemy**. `OnCollisionEnter2D`: `CompareTag("Enemy")` → `Destroy(collision.gameObject)` + `Destroy(gameObject)`; değilse `Destroy(gameObject, 1f)`. Play: Gloop'u vur, ikisi de yok; duvara at, bir saniye kalır. Play'i durdur: Gloop geri gelir (Play sahneyi değiştirmez). |
| **Layer mı tag mı** | "Layer: fizik neyin çarpışacağına karar verir (matris). Tag: kod çarpışmadan sonra ne yapacağına karar verir (CompareTag)." |
