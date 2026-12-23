using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// ------------------------------------------------------------------
// Glimmer Grotto - part 7, part 8 ve jam'in kurulumu: dört level
// Menü: Glimmer Grotto > 7. Part 7-8'i kur   (önce menüdeki 1-6. adımlar çalışmış olmalı)
//   Part 7: Interactables layer'ı (14) ve sorting layer'ı, matriste yalnız Player; Coin ve
//           Exit Door prefab'ları, Spinning klibi; Gloop prefab'ı; Fatih'in tag'i Player;
//           Level1, Level2, Level3 ve Scene List
//   Jam:    her level'da kilitli kapı; Gloop'un varyantı olan Öfkeli Gloop
//           Level4: jam'in yeni level'ı; Öfkeli Gloop büyük ve 3 vuruşluk
//   Part 8: GameSession prefab'ı ve her level'da bir örneği; her level'da bir kapı
// Birden çok kez çalıştırılabilir; dört level'ı aşağıdaki haritalardan yeniden boyar.
// Dikkat: menüdeki 1-6. adımlardan biri sonradan çalıştırılırsa Level1'in eski haritası geri gelir.
// ------------------------------------------------------------------
public static partial class GlimmerGrottoSetup
{
    const string InteractablesName = "Interactables";
    const int InteractablesLayerIndex = 14;
    const string CoinSheet = "SPA_Coins";
    const string CoinPrefabPath = "Assets/Prefabs/Coin.prefab";
    const string DoorPrefabPath = "Assets/Prefabs/Exit Door.prefab";
    const string GloopPrefabPath = "Assets/Prefabs/Gloop (Enemy).prefab";
    const string AngryGloopPrefabPath = "Assets/Prefabs/Angry Gloop (Enemy).prefab";
    const float AngryGloopSize = 1.5f;   // Gloop'un kaç katı
    const string SessionPrefabPath = "Assets/Prefabs/GameSession.prefab";
    const string CoinSoundPath = "Assets/Audio/coin_pickup.wav";   // Fatih'in kendi kaydı

    // '#' kaya, 'w' su, 'H' merdiven, 'M' mantar, '^' diken, '<' '>' duvarda, 'v' tavanda diken, 'C' coin,
    // 'P' Fatih, 'G' Gloop, 'K' Öfkeli Gloop, 'D' kapının sol alt karosu, '.' boş.
    // Level1-3 48 x 27 karo, Level4 78 x 35: arka plan ve kamera sınırı haritaya göre ayarlanır.
    // Ölçüler: Fatih yaklaşık 3,9 karo yükseğe ve 6 karo uzağa zıplar; boşluklar en çok 4 karo.

    // Alt kat sağa -> merdiven -> orta kat sola -> mantarlar -> üst kat sağa -> kapı.
    static readonly string[] Level1Map =
    {
        "################################################",   // y = 18
        "################################################",   // y = 17
        "####.....###................###........##.....##",   // y = 16
        "#.............................................##",   // y = 15
        "#..............CC.............................##",   // y = 14
        "#................................C............##",   // y = 13
        "#....................####.............C.......##",   // y = 12
        "#....................####.......###........D..##",   // y = 11
        "#...C..#######....###########........###########",   // y = 10
        "#......#######....###########........###########",   // y = 9
        "#.............................................##",   // y = 8
        "#...C..............C..............C...........##",   // y = 7
        "#.............................................##",   // y = 6
        "#.............................................##",   // y = 5
        "#.........^^..............G...................##",   // y = 4
        "###MMM############...############...########H.##",   // y = 3
        "##################...############...########H.##",   // y = 2
        "#..####......##..............###........##..H.##",   // y = 1
        "#...........................................H.##",   // y = 0
        "#........C.............CC.....CC............H.##",   // y = -1
        "#.......C.C.................................H.##",   // y = -2
        "#..............####.................###.....H.##",   // y = -3
        "#..P...........####....^^.........#####.....H.##",   // y = -4
        "########...##################....###############",   // y = -5
        "########www##################wwww###############",   // y = -6
        "########www##################wwww###############",   // y = -7
        "################################################",   // y = -8
    };

    // Yılan gibi aşağı iner, tek yol: üst kat sağa -> merdivenle in -> orta kat sola -> merdivenle in ->
    // alt kat sağa -> kapı. Her katta bir Gloop var; atlanan Gloop için merdivenlerden geri çıkılabilir.
    static readonly string[] Level2Map =
    {
        "################################################",   // y = 18
        "################################################",   // y = 17
        "#####........####............#####.......#######",   // y = 16
        "#.............................................##",   // y = 15
        "#........CC.....C.......C.....................##",   // y = 14
        "#....................C.....C..................##",   // y = 13
        "#..............###.................G..........##",   // y = 12
        "#..P.....^^....###.....###......########......##",   // y = 11
        "####################.........###############H.##",   // y = 10
        "####################wwwwwwwww###############H.##",   // y = 9
        "#....####..........###########.....###......H.##",   // y = 8
        "#........CC................CC.........CC....H<##",   // y = 7
        "#..........................................CH<##",   // y = 6
        "#..................G.............##.........H.##",   // y = 5
        "#........^^...#########..........##...^^....H^##",   // y = 4
        "#.H#######################....##################",   // y = 3
        "#.H#######################wwww##################",   // y = 2
        "#.H.........###..........######........###....##",   // y = 1
        "#>H...........................................##",   // y = 0
        "#>HC....CC..........C................CC.......##",   // y = -1
        "#.H...........................................##",   // y = -2
        "#.H............##............G................##",   // y = -3
        "#^H............##...^^...#########.........D..##",   // y = -4
        "#######....#########################....########",   // y = -5
        "#######wwww#########################wwww########",   // y = -6
        "#######wwww#########################wwww########",   // y = -7
        "################################################",   // y = -8
    };

    // Dışarıdan içeri dönen bir sarmal, tek yol: alt kat sağa -> mantarlar -> merdiven -> üst kat sola ->
    // merdivenle in -> iç oda sağa -> kapı.
    static readonly string[] Level3Map =
    {
        "################################################",   // y = 18
        "################################################",   // y = 17
        "######..........####........####..........######",   // y = 16
        "#...............####......................######",   // y = 15
        "#.......CC.......##..........C................##",   // y = 14
        "#.........................C.....C.............##",   // y = 13
        "#................G............................##",   // y = 12
        "#.......^^...#########......###...............##",   // y = 11
        "#.H######################.........##H.........##",   // y = 10
        "#.H######################wwwwwwwww##H.........##",   // y = 9
        "#.H......###............############H.........##",   // y = 8
        "#>H...............................##H.........##",   // y = 7
        "#>HC...CC................CC.......##H.........##",   // y = 6
        "#.H...............................##H..CC.....##",   // y = 5
        "#.H..............G................##H.........##",   // y = 4
        "#^H....^^...#########..........D..##H.........##",   // y = 3
        "########################....#############..C..##",   // y = 2
        "########################wwww#############.....##",   // y = 1
        "#..####................######.................##",   // y = 0
        "#.......CC...............CC.....CC.........C..##",   // y = -1
        "#.............................................##",   // y = -2
        "#.................G...........................##",   // y = -3
        "#..P..........#########..^^...................##",   // y = -4
        "#######....####################....#######MMM###",   // y = -5
        "#######wwww####################wwww#############",   // y = -6
        "#######wwww####################wwww#############",   // y = -7
        "################################################",   // y = -8
    };

    // Üç kat, tek yol; duvar her katı ikiye böler. Başlangıç sol altta: sağa -> merdivenle çık ->
    // sola -> mantarlar -> üstten sağa -> merdivenle in -> sola -> merdivenle in -> boss odası -> kapı.
    // İniş merdivenlerinin yanı ve dibi dikenli. Üstteki geniş su ancak tek karoluk basamakla geçilir.
    // Boss'un karşısındaki alçak basamak atış yeri: yıldız oradan boss'un hizasında uçar.
    static readonly string[] Level4Map =
    {
        "##############################################################################",   // y = 26
        "##############################################################################",   // y = 25
        "##################################..........##################################",   // y = 24
        "###############################................###############################",   // y = 23
        "###############################................###############################",   // y = 22
        "####....#####.......####..............................####......######....####",   // y = 21
        "#.vv....#####...................................................######.......#",   // y = 20
        "#........##...........................CC..........................##.........#",   // y = 19
        "#........................................................C...................#",   // y = 18
        "#...........................................CC......C.......C................#",   // y = 17
        "#..C...................CC.....C...................C..........................#",   // y = 16
        "#.............G..........................................#..........G........#",   // y = 15
        "#..C.......#######..........................^^.....###..........########.....#",   // y = 14
        "#......############...####...###...##############.............############H..#",   // y = 13
        "#......############................##############wwwwwwwwwwwww############H..#",   // y = 12
        "#..C......####..........................##......###############...........H.<#",   // y = 11
        "#..........CC.......CC..................##.......CC..................CC...H.<#",   // y = 10
        "#.......................................##...............................CH..#",   // y = 9
        "#...........................G...........##....................G...........H..#",   // y = 8
        "#..........^^...........#########.......##................#########..^^...H^^#",   // y = 7
        "##MMM##############....##############H..##.H#####...##########################",   // y = 6
        "###################wwww##############H..##.H#####www##########################",   // y = 5
        "###################wwww##############H..##.H#####www##########################",   // y = 4
        "#####################################H..##.H##################################",   // y = 3
        "####..............######......####...H..##.H....#####.....####...........#####",   // y = 2
        "#....................................H..##.H.................................#",   // y = 1
        "#...................................CH..##.H.................................#",   // y = 0
        "#..............................CC....H..##>H....................CCC..........#",   // y = -1
        "#........CC...CC.....................H..##>H...CC....C.......................#",   // y = -2
        "#....................................H..##.HC................................#",   // y = -3
        "#......................G.......##....H..##.H.....................K...........#",   // y = -4
        "#...P....^^........#########...##....H..##^H...^^......###..###########...D..#",   // y = -5
        "#############....###################################...#######################",   // y = -6
        "#############wwww###################################www#######################",   // y = -7
        "##############################################################################",   // y = -8
    };

    [MenuItem("Glimmer Grotto/7. Part 7-8'i kur", true)]
    static bool CanSetupLevels() => !EditorApplication.isPlayingOrWillChangePlaymode;  // Play modunda menü gri

    [MenuItem("Glimmer Grotto/7. Part 7-8'i kur")]
    public static void SetupLevels()
    {
        // Ekransız çalışmada (batch mode) soracak kimse yok
        if (!Application.isBatchMode &&
            (!EditorUtility.DisplayDialog("Glimmer Grotto",
                "Level1, Level2, Level3 ve Level4 haritalardan yeniden kurulacak. Bu dört sahnede elle yaptığın değişiklikler silinir.",
                "Kur", "Vazgeç") ||
            !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()))
        {
            return;
        }

        // Part 7, 1.1: layer, sorting layer ve matris
        if (!EnsureLayer(InteractablesLayerIndex, InteractablesName) ||
            !EnsureSortingLayerBefore(InteractablesName, PlayerSortingLayer))
        {
            return;
        }
        SetLayerCollisions(InteractablesLayerIndex, PlayerLayerIndex);
        EditPlayerPrefab(root =>
        {
            root.tag = "Player";   // Part 7, 2.1
            // Kıpırdamayan bir Rigidbody uyur ve OnTriggerStay2D mesajları kesilir. Fatih kilitli
            // kapının önünde beklerken de kapı onu görsün diye hiç uyumaz.
            root.GetComponent<Rigidbody2D>().sleepMode = RigidbodySleepMode2D.NeverSleep;
        });

        // Prefab'lar: level'lar kopyalanmadan önce hazır olmalı (Part 7, 4.1)
        GameObject coin = BuildCoinPrefab();
        GameObject door = BuildDoorPrefab();
        GameObject session = BuildSessionPrefab();

        Scene scene = EditorSceneManager.OpenScene(LevelScene, OpenSceneMode.Single);
        GameObject sceneGloop = Find(scene, EnemyName);
        GameObject gloop = AssetDatabase.LoadAssetAtPath<GameObject>(GloopPrefabPath);
        if (gloop == null && sceneGloop != null)
        {
            gloop = PrefabUtility.SaveAsPrefabAsset(sceneGloop, GloopPrefabPath);
        }
        if (coin == null || door == null || gloop == null || Find(scene, PlayerName) == null)
        {
            EditorUtility.DisplayDialog("Glimmer Grotto",
                "Beklenen parçalar eksik. Önce menüdeki 1-6. adımları çalıştır.", "Tamam");
            return;
        }

        GameObject angryGloop = BuildAngryGloopPrefab(gloop);

        string[][] levels = { Level1Map, Level2Map, Level3Map, Level4Map };
        var list = new EditorBuildSettingsScene[levels.Length];
        for (int i = 0; i < levels.Length; i++)
        {
            string path = ScenesFolder + "/Level" + (i + 1) + ".unity";
            if (i > 0)
            {
                // Part 7, 4.2: Level1'in kopyası (Ctrl + D); sonra kendi karolarını alır
                scene = EditorSceneManager.OpenScene(LevelScene, OpenSceneMode.Single);
                EditorSceneManager.SaveScene(scene, path);
            }
            if (!PaintLevel(scene, levels[i], coin, door, gloop, angryGloop, session))
            {
                return;
            }
            list[i] = new EditorBuildSettingsScene(path, true);   // Part 7, 5.2: sıra = build index
        }
        EditorBuildSettings.scenes = list;
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(LevelScene, OpenSceneMode.Single);

        string sound = AssetDatabase.LoadAssetAtPath<AudioClip>(CoinSoundPath) != null ? "" :
            "\n\nCoin sesi eksik: coin_pickup.wav'ı Assets/Audio'ya koyup bu menüyü tekrar çalıştır.";
        EditorUtility.DisplayDialog("Glimmer Grotto",
            "Kuruldu: dört level, coin'ler, kilitli kapılar ve üç can.\n\nLevel1'de Play'e bas." + sound, "Tamam");
    }

    // ---------------------------------------------------------------- prefab'lar

    static GameObject BuildCoinPrefab()
    {
        var sprites = LoadSprites(CoinSheet);
        if (sprites.Count < 12)
        {
            return null;
        }
        AnimationClip spinning = MakeLoopingClip("Spinning", i => sprites[CoinSheet + "_" + i],
            Enumerable.Range(0, 12).ToArray());
        const string controllerPath = "Assets/Animations/Coin.controller";
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if (controller == null)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            controller.layers[0].stateMachine.AddState("Spinning");
        }
        controller.layers[0].stateMachine.states[0].state.motion = spinning;
        EditorUtility.SetDirty(controller);

        return SavePrefab("Coin", CoinPrefabPath, go =>
        {
            AddInteractable(go, sprites[CoinSheet + "_0"]);
            var circle = go.AddComponent<CircleCollider2D>();
            circle.isTrigger = true;
            circle.radius = 0.3f;   // coin'den biraz büyük: oyuncudan yana
            go.AddComponent<Animator>().runtimeAnimatorController = controller;
            var pickup = new SerializedObject(go.AddComponent<CoinPickup>());
            pickup.FindProperty("coinPickupSFX").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<AudioClip>(CoinSoundPath);
            pickup.ApplyModifiedPropertiesWithoutUndo();
        });
    }

    static GameObject BuildDoorPrefab()
    {
        Sprite doorway = LoadSprites("doorway-white").Values.FirstOrDefault();
        if (doorway == null)
        {
            return null;
        }
        return SavePrefab("Exit Door", DoorPrefabPath, go =>
        {
            AddInteractable(go, doorway).color = new Color32(0xF2, 0xA5, 0x41, 0xFF);   // sıcak kehribar
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(1f, 1.6f);       // çerçeve değil, açıklık
            box.offset = new Vector2(0f, -0.2f);
            go.AddComponent<LevelExit>();
        });
    }

    static GameObject BuildSessionPrefab() =>
        SavePrefab("GameSession", SessionPrefabPath, go => go.AddComponent<GameSession>());

    // Gloop'un örneği prefab olarak kaydedilince Prefab Variant olur: yalnız farkları tutar.
    static GameObject BuildAngryGloopPrefab(GameObject gloop)
    {
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(AngryGloopPrefabPath);
        if (existing != null && existing.GetComponent<EnemyHealth>() != null)
        {
            return existing;   // Inspector'da değiştirdiğin sayılar kalır
        }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(gloop);
        try
        {
            go.transform.localScale = new Vector3(AngryGloopSize, AngryGloopSize, 1f);
            go.AddComponent<EnemyHealth>();   // 3 yıldızla yenilir
            go.name = "Angry Gloop (Enemy)";
            go.GetComponent<SpriteRenderer>().color = new Color32(0x8C, 0x8C, 0xFF, 0xFF);   // mor
            var movement = new SerializedObject(go.GetComponent<EnemyMovement>());
            movement.FindProperty("moveSpeed").floatValue = 1.5f;   // Gloop: 1
            movement.ApplyModifiedPropertiesWithoutUndo();
            go.AddComponent<EnemyCharge>();
            return PrefabUtility.SaveAsPrefabAsset(go, AngryGloopPrefabPath);
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
    }

    static SpriteRenderer AddInteractable(GameObject go, Sprite sprite)
    {
        go.layer = InteractablesLayerIndex;
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingLayerName = InteractablesName;
        return renderer;
    }

    // Var olan prefab'a dokunmaz: Inspector'da değiştirdiğin sayılar kalır. Tek istisna coin sesi.
    static GameObject SavePrefab(string name, string path, System.Action<GameObject> build)
    {
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(CoinSoundPath);
            if (path == CoinPrefabPath && clip != null)
            {
                var pickup = new SerializedObject(existing.GetComponent<CoinPickup>());
                pickup.FindProperty("coinPickupSFX").objectReferenceValue = clip;
                pickup.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SavePrefabAsset(existing);
            }
            return existing;
        }
        var go = new GameObject(name);
        try
        {
            build(go);
            return PrefabUtility.SaveAsPrefabAsset(go, path);
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
    }

    // ---------------------------------------------------------------- bir level

    static bool PaintLevel(Scene scene, string[] level, GameObject coin, GameObject door, GameObject gloop,
        GameObject angryGloop, GameObject session)
    {
        string[] names = { "Platforms", "Water", ClimbingName, BouncingName, HazardsName };
        Tilemap[] maps = names.Select(n => Find(scene, n)).Select(g => g != null ? g.GetComponent<Tilemap>() : null).ToArray();
        GameObject player = Find(scene, PlayerName);

        TileBase rock = AssetDatabase.LoadAssetAtPath<TileBase>(RuleTilePath);
        TileBase waterTop = LevelTile(Terrain + "_29"), waterDeep = LevelTile(Terrain + "_28");
        TileBase ladder = LevelTile(LadderSheet), mushroom = LevelTile(MushroomSheet), spikes = LevelTile(SpikesSheet);
        TileBase[] tiles = { rock, waterTop, waterDeep, ladder, mushroom, spikes };
        if (maps.Any(m => m == null) || tiles.Any(t => t == null))
        {
            EditorUtility.DisplayDialog("Glimmer Grotto",
                "Sahnede ya da Assets/Tiles'ta beklenen parçalar eksik. Önce menüdeki 1-6. adımları çalıştır.", "Tamam");
            return false;
        }

        foreach (Tilemap map in maps)
        {
            map.ClearAllTiles();
        }
        // Eski örnekler gider, yenileri prefab'lardan gelir
        foreach (GameObject old in scene.GetRootGameObjects()
            .Where(g => g.name == "Coins" || g.name == "Enemies" || g.name == EnemyName ||
                        g.name == door.name || g.name == session.name).ToArray())
        {
            Object.DestroyImmediate(old);
        }
        Transform coins = NewRoot(scene, "Coins"), enemies = NewRoot(scene, "Enemies");
        Place(session, scene, null, Vector3.zero);   // en üst düzeyde: DontDestroyOnLoad bunu ister

        int height = level.Length, width = level[0].Length;
        // Kenardaki karolar EdgePadding kadar dışarı uzar; rule tile sınırda çimen çizmesin.
        for (int row = -EdgePadding; row < height + EdgePadding; row++)
        {
            for (int col = -EdgePadding; col < width + EdgePadding; col++)
            {
                int r = Mathf.Clamp(row, 0, height - 1), c = Mathf.Clamp(col, 0, width - 1);
                var cell = new Vector3Int(LevelLeft + col, LevelBottom + (height - 1 - row), 0);
                Vector3 centre = cell + new Vector3(0.5f, 0.5f, 0f);
                switch (level[r][c])
                {
                    case '#': maps[0].SetTile(cell, rock); break;
                    case 'w': maps[1].SetTile(cell, level[r - 1][c] == 'w' ? waterDeep : waterTop); break;
                    case 'H': maps[2].SetTile(cell, ladder); break;
                    case 'M': maps[3].SetTile(cell, mushroom); break;
                    case '^': maps[4].SetTile(cell, spikes); break;
                    case '<': SetTurned(maps[4], cell, spikes, 90f); break;
                    case 'v': SetTurned(maps[4], cell, spikes, 180f); break;
                    case '>': SetTurned(maps[4], cell, spikes, 270f); break;
                    case 'C': Place(coin, scene, coins, centre); break;
                    case 'P': player.transform.position = centre; break;
                    case 'G': Place(gloop, scene, enemies, centre + new Vector3(0f, -0.015f, 0f)); break;
                    case 'K': Place(angryGloop, scene, enemies,   // ayakları yerde: 0,485 birim aşağıda
                        centre + new Vector3(0f, -0.5f + 0.485f * angryGloop.transform.localScale.y, 0f)); break;
                    case 'D':   // 2 x 2 karo
                        var exit = new SerializedObject(
                            Place(door, scene, null, cell + new Vector3(1f, 1f, 0f)).GetComponent<LevelExit>());
                        exit.FindProperty("needsGloopsGone").boolValue = true;   // her kapı kilitli
                        exit.ApplyModifiedPropertiesWithoutUndo();
                        break;
                }
            }
        }
        foreach (Tilemap map in maps)
        {
            map.RefreshAllTiles();
            RebuildTilemapColliders(map.gameObject);   // silinen karo görünmez zemin olarak kalmasın
        }

        FitBackground(Find(scene, "Background"), width, height);
        LightAllSortingLayers(Find(scene, "Global Light 2D"));   // yeni sorting layer da aydınlansın
        MarkAllDirty(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        return EditorSceneManager.SaveScene(scene);
    }

    // Yukarı bakan karoyu saat yönünün tersine döndürerek koyar.
    static void SetTurned(Tilemap map, Vector3Int cell, TileBase tile, float degrees)
    {
        map.SetTile(cell, tile);
        map.SetTransformMatrix(cell, Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, degrees)));
    }

    // Arka plan haritayı tam kaplar; kamera sınırı (Part 5) da onun dört köşesidir.
    static void FitBackground(GameObject background, int width, int height)
    {
        var map = background.GetComponent<Tilemap>();
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var cell = new Vector3Int(LevelLeft + x, LevelBottom + y, 0);
                if (map.GetTile(cell) == null)   // Level1'den gelen 48 x 27 karo, sırayla tekrar
                {
                    map.SetTile(cell, map.GetTile(new Vector3Int(LevelLeft + x % 48, LevelBottom + y % 27, 0)));
                }
            }
        }
        TrimTilemap(map, new RectInt(LevelLeft, LevelBottom, width, height));

        float right = LevelLeft + width, top = LevelBottom + height;
        background.GetComponent<PolygonCollider2D>().SetPath(0, new[]
        {
            new Vector2(LevelLeft, LevelBottom), new Vector2(LevelLeft, top),
            new Vector2(right, top), new Vector2(right, LevelBottom),
        });
    }

    static Transform NewRoot(Scene scene, string name)
    {
        var go = new GameObject(name);
        SceneManager.MoveGameObjectToScene(go, scene);
        return go.transform;
    }

    static GameObject Place(GameObject prefab, Scene scene, Transform parent, Vector3 position)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        go.transform.SetParent(parent);
        go.transform.position = position;
        return go;
    }

    static Tile LevelTile(string name) => AssetDatabase.LoadAssetAtPath<Tile>(TilesFolder + "/" + name + ".asset");
}
