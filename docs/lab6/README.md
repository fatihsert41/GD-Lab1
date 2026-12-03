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
| 6 | Part 6 | Dying durumu, dying trigger'ı, ölüm tekmesi |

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
| 6 | Player controller'ında **dying** trigger'ı, **Dying** durumu (`SPA_Player_Bronze_12`), **Any State → Dying** (Has Exit Time kapalı, süre 0, koşul dying) | `Assets/Animations` |
| 6 | `DyingHash`, `deathKick` (10, 20); `Die` trigger'ı kaldırır, yerçekimini geri verir, tekmeyi atar | PlayerMovement |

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
   - Gloop'a değ: tuşlar durur, Fatih **ölüm pozuna** geçer, havaya fırlar, iner ve kayıp gider.

## Tamamlama listesi

- [x] Bouncing (layer Bouncing, sorting layer Platforms) fizik şekilli mantarlar taşır; Tilemap Collider 2D'de Bouncy (1.2); Fatih sekiyor
- [x] Fatih'in kapsülünde ve ayaklarında Slippery (Friction 0): duvarlardan kayar
- [x] Zıplama ve tırmanma ayaklarla: duvardan zıplama yok
- [x] Gloop (Enemy) (layer Enemy, sorting layer Enemy, Kinematic) platformda devriye gezer, uçurumda ve duvarda döner, yürüdüğü yöne bakar
- [x] Matriste Enemy satırı ve sütunu yalnızca Ground, Player ve Enemy; Background yine hiçbir şeyle çarpışmaz
- [x] Gloop Fatih'e değince kontroller durur (Space dahil), Fatih ölüm pozuna geçer ve tekme onu havaya atar
- [ ] Unity'de doğrulama: aracı çalıştır, Play ile dene, sahne, prefab ve ayarları commit et

## Yansıma soruları

**1. Friction ve Bounciness neyi anlatır? Slippery (Friction 0) malzemesiz kayayla buluşunca ne olur, neden?**
**Friction** yüzeyin kaymaya direncidir (0 buz). **Bounciness** çarpma hızının ne kadarının sekme olarak geri döndüğüdür
(0 hiç, 1 tamamı, 1'in üstü enerji ekler). Malzemesi olmayan kaya varsayılan 0.4 sürtünmeyi kullanır; Friction Combine
**Mean** iki değerin geometrik ortalamasını alır: √(0 × 0.4) = 0. Temasta sürtünme olmaz, Fatih kayar.

**2. Slippery neden duvarlara değil de Fatih'e konuyor?**
Fatih'teki malzeme onun bütün temaslarına uygulanır, Mean sayesinde tek taraftaki 0 yeter. Duvarlar ve zeminler tek bir
collider'dır (Platforms): Slippery orada olsaydı bütün mağara buz olurdu, sonradan eklenecek her Dynamic nesne için de.

**3. Fatih neden iki collider'a ihtiyaç duyuyor? Ayaklar gövde kadar genişse ne bozulur, çok darsa ne?**
Gövde çarpılan şeydir, ayaklar üstünde durulan şey. Duvar da Ground katmanında olduğu için tek kapsül duvara yaslanınca
"yerdeyim" der. Ayaklar gövde kadar genişse duvara gövdeyle birlikte değer ve duvardan zıplama geri gelir. Çok darsa
platform kenarında Fatih kapsülün yuvarlak kenarıyla köşede dururken ayaklar boşlukta kalır ve zıplayamaz.

**4. Kinematic gövde Dynamic'in yapmadığı neyi yapar, tersi? Gloop için neden Kinematic doğru?**
**Kinematic** yalnızca kodun verdiği hızla gider: yerçekimi çekmez, çarpışmalar itmez; Dynamic gövdeleri sonsuz ağırmış
gibi iter, Static ve Kinematic gövdelerin içinden geçer. **Dynamic**'i fizik motoru hareket ettirir: yerçekimi ve
çarpışmalar. Devriye gezen düşman script'in gönderdiği yere gitmeli ve hiçbir şey onu yolundan çıkarmamalı; düşmemeli de.

**5. Kenar sensörü Gloop'u uçurumda ve duvarda nasıl döndürür? Platformların Outlines geometrisinin bununla ilgisi ne?**
Sensör, zeminin içine uzanan bir trigger'dır ve platform collider'ının **çizgisini** keserken temas vardır. Uçurumda köşeyi
geçince hiçbir çizgiye değmez, temas biter, `OnTriggerExit2D` gelir, Gloop döner. Duvarda Kinematic gövde kayanın içine
girer; sensör tamamen kayanın içine geçince yine hiçbir çizgi kesmez (Outlines içi boştur) ve temas biter. Polygons
olsaydı kayanın içi dolu sayılır, duvarda temas bitmezdi.

**6. Gloop neden kendi layer'ını istiyor? Enemy–Ground ya da Enemy–Player kutusu boş olsaydı ne bozulurdu?**
`OnTriggerExit2D` herhangi bir trigger teması bitince gelir. Default'ta merdivene, mantara değip ayrılmak Gloop'u
platformun ortasında döndürürdü. **Enemy–Ground** boşsa sensör zemine hiç değmez, temas hiç bitmez, Gloop kenardan yürüyüp
gider. **Enemy–Player** boşsa gövdeler birbirine değmez: `Die` hiç tetiklenmez, ikisi birbirinin içinden geçer.

**7. Bool ile Trigger parametresi farkı nedir? Dying'e geçiş neden Any State'ten başlıyor?**
**Bool** kod değiştirene kadar kalır; bir süre içinde bulunulan durumlar için (koşmak). **Trigger** bir olaydır: kod kaldırır,
onu kullanan geçiş tüketir, kendiliğinden sıfırlanır (listede kutu değil daire). **Any State** hangi durum oynuyorsa oradan
geçebilir: tek ok Idling, Running, Climbing ve ileride eklenecek her durumu kapsar.

**8. PlayerMovement'ın hangi metotları `if (!isAlive) return;` ile başlıyor, her biri neden ister?**
- **Update:** yakalanınca Run, FlipSprite, ClimbLadder ve Die artık çalışmaz; Die'ın tek kez çalışması trigger'ın tek kez
  kalkmasını sağlar.
- **OnMove:** Update'ten değil doğrudan Player Input'tan çağrılır; yakalanan Fatih girdi almaz (kural kodda görünür,
  ileride OnMove'a ses gibi bir şey eklenirse de doğru kalır).
- **OnJump:** yine doğrudan çağrılır; yakalanan Fatih'in ayakları zemindeyse kaybettikten sonra zıplardı.

## Hocaya gösterme listesi

| Ne istenebilir | Nasıl gösterilir |
| -------------- | ---------------- |
| **Mantarın ayarları** | Project → `Assets/Sprites/Mushroom`: Pixels Per Unit **32**, Filter Mode **Point**. **Open Sprite Editor → Custom Physics Shape**: şapkanın üstünü izleyip dümdüz tabana inen şekil. "Oyuncu mantarı bir piksel yüzünden kaçırmasın diye cömert." |
| **Bouncing tilemap'i** | Tilemaps → **Bouncing**: Layer **Bouncing**, Tilemap Renderer Sorting Layer **Platforms**, Tilemap Collider 2D Material **Bouncy**, Rigidbody 2D **Static**. "Composite yok: her mantarın şekli tek parça." |
| **Fizik malzemeleri** | `Assets/Materials` → **Bouncy**: Friction 0.4, Bounciness 1.2; **Slippery**: Friction 0. Friction Combine **Mean**, Bounce Combine **Maximum**. |
| **Sekme** | Play: çukura düş, her sekişte biraz daha yükseğe. "Bounciness 1'in üstü enerji ekler; A/D ile mantardan çıkmak gerekir." |
| **Duvardan kayma** | Play: duvara koşup tuşu basılı tut, Fatih kayar. Fatih → Capsule Collider 2D → Material **Slippery**. "Mean: tek taraftaki 0 yeter." |
| **Ayaklar** | Fatih'i seç (ya da prefab'ı aç): Capsule Collider 2D (gövde, geniş) + **Box Collider 2D** (ayaklar, daha dar, altı kapsülle aynı hizada). Scene'de iki yeşil şekil. Kodda `feetCollider` `OnJump` ve `ClimbLadder`'da. Play: duvara yaslan, Space → zıplamaz. |
| **Gloop'un bileşenleri** | **Gloop (Enemy)**: Sprite Renderer (Sorting Layer **Enemy**), Rigidbody 2D **Kinematic**, Capsule Collider 2D (gövde), Box Collider 2D (**Is Trigger**, sensör), Animator (**Gloop** controller), EnemyMovement (Move Speed 1). Layer **Enemy**. |
| **Kinematic neden** | "Yalnızca kod hareket ettirir: yerçekimi çekmez, çarpışma itmez. Fatih'i iter ama Fatih onu itemez." |
| **Gloop animasyonu** | Animator penceresinde Gloop controller: tek turuncu durum **Gloop**, Entry'den ok. Klip kare 0–5, Loop Time açık. |
| **Devriye kodu** | `EnemyMovement`: `Update`'te `linearVelocity = (moveSpeed, 0)`; `OnTriggerExit2D`'de `moveSpeed = -moveSpeed` ve `FlipFacing()` (Scale X = işaret). "Aynalayınca sensör de öne geçer." |
| **Sensörün mantığı** | Gloop seçiliyken Scene'de ön kenardaki ince kutu zeminin üst çizgisini kesiyor. "Kenarı geçince ya da duvarın içine girince hiçbir çizgiye değmiyor (Outlines içi boş), temas bitiyor, dönüyor." |
| **Enemy layer'ı** | **Project Settings → Physics 2D → Layer Collision Matrix**: Enemy satırında yalnızca **Ground** (sensör), **Player** (gövde), **Enemy** işaretli; Background satırı ve sütunu boş. |
| **Yakalanma kodu** | `PlayerMovement`: `isAlive`, `Die()` gövdeyle (`bodyCollider.IsTouchingLayers(enemyMask)`); `Update`, `OnMove`, `OnJump` başında `if (!isAlive) return;`. "OnMove ve OnJump'ı Player Input doğrudan çağırıyor, o yüzden ikisinin de kendi kontrolü var." |
| **Dying durumu** | Animator (Fatih seçili): Parameters'ta **dying** (daire = Trigger); **Any State → Dying** oku: Has Exit Time kapalı, Transition Duration 0, Condition **dying**. Dying klibi `SPA_Player_Bronze_12`. |
| **Ölüm tekmesi** | Fatih → PlayerMovement → **Death Kick (10, 20)**. Play'de Gloop'a soldan değ: ölüm pozu, havaya ve sağa fırlar, iner, sürtünmesiz kayar. "Die yerçekimini geri veriyor: merdivende yakalansa da düşsün." |
| **Kamera ölünce** | "Dying için talimat yok; State-Driven Camera o an canlı olan kamerada kalır." |
