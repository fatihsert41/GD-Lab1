# Yol haritası: Lab 1 — Cipher Quest

CENG462 Game Development, Lab 1. Kaynak: `CENG462_LabGuide_CipherQuest.pdf` (39 sayfa).
Motor: **Unity 6.3 LTS (6000.3.25f1)**, şablon **Universal 2D**. Dil: C#.

## Oyun ne?

Oyuncu 1–1000 arası gizli bir kod tutar. **Codebreaker Fatih** (kılavuzdaki “Evren” yerine kendi adın) tahmin eder,
oyuncu **HIGHER / LOWER / CORRECT** düğmeleriyle cevap verir. Üç sahne:

```
StartMenu (0) ──START──▶ CoreGame (1) ──CORRECT──▶ WinScreen (2)
     ▲                                                  │
     └──────────────────── PLAY AGAIN ──────────────────┘
QUIT (StartMenu'de) oyunu kapatır.
```

## Çalışma düzeni

- Unity işi senin Windows bilgisayarında, **D:** diskinde yapılır (kurulum: [SETUP.md](SETUP.md)).
- Her adım: dal (`feat/…`, `docs/…`) → commit → push → PR → birleştir → `git switch main` + `git pull`.
- Her PR sonunda kılavuzdaki **Checkpoint** kutuları sağlanmış olmalı.
- Ben her adımda ne yapacağını ve **neden** öyle yapıldığını anlatırım; sen Unity'de uygularsın, push'larsın, ben PR'ı incelerim.
- Kodlar önce kendin yazmaya çalışarak (Challenge kutuları), sonra kılavuzdaki çözümle karşılaştırılarak yazılır.

## Adımlar

| PR | Kılavuz | Ne yapacağız | Süre |
| -- | ------- | ------------ | ---- |
| 0 | — | Depo kurulumu: yol haritası, kurulum rehberi, `.gitignore` | — |
| — | — | Bilgisayar kurulumu D:'de (Unity Hub, Unity 6.3, VS Code, Git) — PR yok | ~1 saat (indirme) |
| 1 | Part 1 | Unity projesi, Canvas + Canvas Scaler, anchor'lar, görseller | 30 dk |
| 2 | Part 0 + 2 | Tasarım kararları (`DESIGN.md`), TextMesh Pro, font asset, düğme renkleri, üç sahne | 25 dk |
| 3 | Part 3 + 4 | `SceneNavigator.cs`, Scene List, START → CORRECT → PLAY AGAIN döngüsü | 25 dk |
| 4 | Part 5 | CoreGame ekranı (wireframe, Background, GuessText, AttemptText…) | 20 dk |
| 5 | Part 6 + 7 | Konsol kodunu düğmelere çevirme (`Codebreaker.cs`), tahmini ekranda gösterme | 30 dk |
| 6 | Part 8 + 9 | `Random.Range`, tekrar etmeyen tahmin, deneme sayacı, çelişki yakalama | 30 dk |
| 7 | Part 10 | QUIT düğmesi, cila, Player Settings, Windows build (GitHub Release) | 20 dk |
| 8 | Wrap-up | Yansıma sorularının cevapları (`REFLECTION.md`), isteğe bağlı ekstra görevler | — |

### Durum

- [x] **PR 0** — Depo kurulumu ve yol haritası
- [x] **Kurulum** — D:'de Unity Hub + Unity 6000.3.25f1 (`D:\UnityCache`) + VS Code + Git, depo `D:\Dev\GameDev\GD-Lab1`
- [x] **Part 1** (PR #2): `StartMenu`, Canvas Scaler 1920×1080, StartButton right-middle, CodebreakerFatih left-bottom
- [x] **Part 2** (PR #4): TMP yazılar, Color Tint renkleri, `CoreGame` ve `WinScreen` (font adımı atlandı)
- [x] **Part 3–4** (PR #5): Scene List 0/1/2, `SceneNavigator`, tam döngü
- [x] **Part 5–10** (`claude/kind-feynman-q8ym9h`): `Codebreaker.cs` son hali, `SceneNavigator.QuitGame`, kurulum aracı `Assets/Editor/CipherQuestSetup.cs` (CoreGame arayüzü, Gameplay + referanslar, On Click bağlantıları, QUIT, IntroText/WinText, kamera rengi, Player Settings, build)
- [ ] **Unity'de doğrulama:** menü **Cipher Quest → 1. Sahneleri kur**, Play ile tam tur, [Tablo 7 testleri](REFLECTION.md#test-planı-tablo-7), **2. Windows build al**, sahneleri commit
- [x] **Wrap-up:** [REFLECTION.md](REFLECTION.md) (tamamlama listesi, test planı, 7 sorunun cevabı)

## Sonraki lab'lar

- [x] **Lab 2 — Glimmer Grotto, part 1:** `GlimmerGrotto/` projesi, menü **Glimmer Grotto → 1. Lab 2'yi kur**, [docs/lab2/README.md](lab2/README.md)
- [x] **Lab 3 — Glimmer Grotto, part 2:** menü **Glimmer Grotto → 2. Lab 3'ü kur**, [docs/lab3/README.md](lab3/README.md)
- [x] **Lab 4 — Glimmer Grotto, part 3:** `PlayerMovement` (Player Input, koşma, yön çevirme, zıplama, Ground katmanı), menü **Glimmer Grotto → 3. Lab 4'ü kur**, [docs/lab4/README.md](lab4/README.md)
- [x] **Lab 5 — Glimmer Grotto, part 4:** merdivenler (`ClimbLadder`), Cinemachine, Confiner 2D, State-Driven Camera, menü **Glimmer Grotto → 4. Lab 5'i kur**, [docs/lab5/README.md](lab5/README.md)
- [x] **Lab 6 — Glimmer Grotto, part 5:** fizik malzemeleri (Bouncy, Slippery), ayak collider'ı, Gloop ve devriye (`EnemyMovement`), yakalanma ve ölüm tekmesi, menü **Glimmer Grotto → 5. Lab 6'yı kur**, [docs/lab6/README.md](lab6/README.md)
- [x] **Lab 7 — Glimmer Grotto, part 6:** dikenler ve ölümcül su (`dangerMask`), Gun ve Bullet prefab'ı, `OnAttack`, uçan yıldızlar (`Bullet.cs`), Enemy tag'i ile vuruş, menü **Glimmer Grotto → 6. Lab 7'yi kur**, [docs/lab7/README.md](lab7/README.md)
- [x] **Lecture 01 — Activity 1–2:** `FirstScene/` projesi (slayttaki örnek karakter, PrintToConsole), [docs/lecture01/README.md](lecture01/README.md)

## Part 7, Part 8 ve Jam (teslim: 24 Aralık 2026, 17:00)

Kaynak: `CENG462_LabGuide_GlimmerGrotto_Part7.pdf`, `Part8.pdf` ve `Glimmer Grotto Jam.pdf`.
Part 7-8 kurulumu: menü **Glimmer Grotto → 7. Part 7-8'i kur** (üç level'ı haritalardan yeniden boyar).

**Part 7: coin'ler ve level'lar** (22 Aralık)

- [x] 1. Dönen coin (prefab, `Interactables` layer'ı, animasyon)
- [x] 2. Coin toplama (`CoinPickup.cs`)
- [ ] 3. Coin sesi (kod hazır; `coin_pickup.wav` ders sayfasından `Assets/Audio`'ya konacak, sonra menü tekrar çalıştırılacak)
- [x] 4. Üç level (`Level1`, `Level2`, `Level3`)
- [x] 5. Çıkış kapısı (`LevelExit.cs`, Scene List)

**Part 8: oyunun hafızası** (22-23 Aralık)

- [x] 6. Kapıda 1 saniye bekleme (coroutine), her level'a kapı, son level'dan başa dönüş
- [x] 7. `GameSession`: level değişince silinmeyen nesne
- [x] 8. 3 can ve ölünce yeniden başlama

**Jam** (23-24 Aralık)

- [x] 9. Kartlar: Deck A 1 "Locked door" (Level2 ve Level3'ün kapısı), Deck B 3 "A second enemy" (Öfkeli Gloop)
- [ ] 10. Sıfırdan yeni level (en az 3 oda, önce kâğıtta çizim)
- [x] 11. Tema "The Cave Remembers": `GameSession` toplanan coin'leri hatırlar, yerlerinde soluk bir iz kalır
- [ ] 12. Baştan sona test, `README.pdf`, `Devlog.pdf`, zip ve teslim

Her çalışma gününde en az bir commit ve Devlog için bir Unity ekran görüntüsü alınır. Sunum ve sözlü: 25 Aralık 2026.

## Bu labda öğrenilecek kavramlar

| Kavram | Nerede | Kısaca |
| ------ | ------ | ------ |
| Canvas, Canvas Scaler | Part 1 | UI'nın çizildiği yüzey; ekran boyutu değişince ölçeklenir |
| Anchor / pivot | Part 1 | Öğenin ekranın hangi köşesine “yapıştığı” |
| TextMesh Pro, font asset | Part 2 | Keskin metin; font dosyasından üretilen doku atlası |
| Affordance (Color Tint) | Part 2 | Düğmenin “tıklanabilirim” geri bildirimi |
| Scene, build index | Part 3 | Her ekran ayrı sahne; Scene List'teki sırası = index |
| `SceneManager`, `public` metot, On Click () | Part 3–4 | Koddan sahne yükleme; düğmeden metot çağırma |
| `[SerializeField]`, kapsülleme | Part 6 | Private alanı Inspector'da göstermek |
| Settings vs. state | Part 6 | Tasarımcı ayarı ile oyun sırasında değişen değeri ayırmak |
| `TextMeshProUGUI` referansı | Part 7 | Script'ten ekrandaki yazıyı değiştirmek |
| `Random.Range(int,int)` | Part 8 | Alt sınır dahil, üst sınır **hariç** |
| DRY | Part 8 | Aynı hesabı tek yerde tutmak |
| Savunmacı programlama | Part 9 | `min > max` çelişkisini yakalamak, `Mathf.Min/Max` |
| Koşullu derleme | Part 10 | `#if UNITY_EDITOR` |
| Standalone build | Part 10 | Unity olmadan çalışan .exe |
