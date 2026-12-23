using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// ------------------------------------------------------------------
// Glimmer Grotto - Lab 5 kurulum aracı (Glimmer Grotto, part 4)
// Menü: Glimmer Grotto > 4. Lab 5'i kur   (önce Lab 2, 3 ve 4 kurulmuş olmalı)
//   Part 1: Climbing tilemap'i (layer + sorting layer Climbing), merdiven karosu
//           (MainPalette'te), dört noktalı fizik şekli, iki merdiven; Tilemap Collider 2D
//           (Merge) + Composite Collider 2D (Is Trigger, Polygons) + statik Rigidbody 2D
//   Part 2-4: PlayerMovement'ta Climb Speed 5 (kod Assets/Scripts/PlayerMovement.cs'te)
//   Part 5: Main Camera'da Cinemachine Brain; Follow Camera (Orthographic Size 7,
//           Tracking Target Fatih, Position Composer, Dead Zone 0.2 x 0.2, Damping 1)
//   Part 6: Background bölümün sınırına kırpılır, Polygon Collider 2D; Player ve
//           Background layer'ları; Layer Collision Matrix'te Background hiçbir şeyle
//           çarpışmaz; Follow Camera'da Cinemachine Confiner 2D
//   Part 7: State-Driven Camera: Follow Camera -> Run Camera (7), kopyaları Idle (6)
//           ve Ladder (9); talimatlar, Default Blend, CameraBlends
// Birden çok kez çalıştırılabilir; var olanları yeniden kurar.
// ------------------------------------------------------------------
public static partial class GlimmerGrottoSetup
{
    const string LadderSheet = "SPA_Ladder";
    const string ClimbingName = "Climbing";
    const int ClimbingLayerIndex = 7;
    const int PlayerLayerIndex = 8;
    const int BackgroundLayerIndex = 9;
    const string FollowCameraName = "Follow Camera";

    // Kamera boyutları (Orthographic Size = görünüşün yarı yüksekliği, karo cinsinden).
    // Kılavuz küçük bir mağara için 4.5 / 3.5 / 6 veriyor; bizim bölüm 48 x 27 karo, o değerlerle
    // harita görünmüyor. Sıra aynı: dururken en yakın, koşarken orta, merdivende en uzak.
    // En büyüğü 13.5'i geçmemeli: 16:9'da 27 karo yükseklik ve 48 karo genişlik bölümün tamamı.
    const float RunSize = 7f, IdleSize = 6f, LadderSize = 9f;
    const string StateDrivenName = "State-Driven Camera";
    const string BlendsPath = "Assets/Animations/CameraBlends.asset";
    const string AnyCamera = "**ANY CAMERA**";   // From/To listelerinin ilk satırı

    // Merdivenler: sütun (x) ve alttan üste karo satırları (y). Tabanda durur, en üst
    // karo yanındaki platformun üst karosuyla aynı hizada biter (kılavuzdaki ipucu).
    static readonly (int x, int bottom, int top)[] Ladders =
    {
        (-21, -1, 6),   // başlangıcın solu: zeminden soldaki "####" platformuna, 8 karo
        (21, 0, 8),     // sağ taraf: yükseltiden sağ üstteki "####" platformuna, 9 karo
    };

    // Merdiven sprite'ının fizik şekli (32 x 32 piksel; raylar 5-8 ve 23-26. sütunlarda).
    // Noktalar sprite'ın ortasına göre piksel cinsinden: x = 7..25 -> -9..+9, y = 0..32 -> -16..+16.
    // Üst üste karolar boşluksuz tek şekle birleşir.
    static readonly Vector2[] LadderShape =
    {
        new Vector2(-9f, 16f), new Vector2(-9f, -16f), new Vector2(9f, -16f), new Vector2(9f, 16f),
    };

    [MenuItem("Glimmer Grotto/4. Lab 5'i kur", true)]
    static bool CanSetupLab5() => !EditorApplication.isPlayingOrWillChangePlaymode;  // Play modunda menü gri

    [MenuItem("Glimmer Grotto/4. Lab 5'i kur")]
    public static void SetupLab5()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(LevelScene) == null || prefab == null ||
            prefab.GetComponent<PlayerMovement>() == null)
        {
            EditorUtility.DisplayDialog("Glimmer Grotto",
                "Önce menüdeki 1, 2 ve 3. adımları sırayla çalıştır (Lab 2, 3 ve 4).", "Tamam");
            return;
        }

        // Part 1.1: Climbing layer'ı (kod için) ve sorting layer'ı (çizim için)
        if (!EnsureLayer(GroundLayerIndex, GroundLayer) || !EnsureLayer(ClimbingLayerIndex, ClimbingName))
        {
            return;
        }
        if (!EnsureSortingLayerBefore(ClimbingName, PlayerSortingLayer))   // Platforms ile Player arasına
        {
            return;
        }

        // Part 1.2 + 1.3: merdiven karosu ve fizik şekli
        Sprite ladderSprite = SetPhysicsShape(LadderSheet, LadderShape);
        if (ladderSprite == null)
        {
            EditorUtility.DisplayDialog("Glimmer Grotto", SpritesFolder + "/" + LadderSheet + ".png bulunamadı.", "Tamam");
            return;
        }
        Tile ladderTile = MakeTile(ladderSprite);   // Assets/Tiles/SPA_Ladder.asset
        AddToPalette(ladderTile, new Vector3Int(18, -3, 0));

        // Part 2: Climb Speed 5
        EditPlayerPrefab(root =>
        {
            var movement = new SerializedObject(root.GetComponent<PlayerMovement>());
            movement.FindProperty("climbSpeed").floatValue = 5f;
            movement.ApplyModifiedPropertiesWithoutUndo();
        });

        // Part 6.3: Player ve Background layer'ları; Background satırı ve sütunu boş
        if (!EnsureLayer(PlayerLayerIndex, "Player") || !EnsureLayer(BackgroundLayerIndex, "Background"))
        {
            return;
        }
        IgnoreAllCollisions(BackgroundLayerIndex);
        EditPlayerPrefab(root => root.layer = PlayerLayerIndex);

        Scene scene = EditorSceneManager.OpenScene(LevelScene, OpenSceneMode.Single);
        GameObject grid = Find(scene, "Tilemaps");
        GameObject player = Find(scene, PlayerName);
        GameObject mainCamera = Find(scene, "Main Camera");
        GameObject backgroundObject = Find(scene, "Background");
        var needed = new List<GameObject> { grid, player };
        needed.Add(mainCamera);
        needed.Add(backgroundObject);
        if (needed.Any(go => go == null))
        {
            EditorUtility.DisplayDialog("Glimmer Grotto",
                "Sahnede beklenen nesneler bulunamadı (Tilemaps, " + PlayerName + ", Main Camera, Background). " +
                "Önce Lab 2, 3 ve 4'ü kur.", "Tamam");
            return;
        }
        RevertPlayerOverrides(player);   // sahnedeki Fatih prefab'ı izlesin

        BuildLadders(scene, grid.transform, ladderTile);   // Part 1
        CinemachineCamera follow = BuildFollowCamera(scene, mainCamera, player.transform);   // Part 5
        PolygonCollider2D bounds = BuildCameraBounds(backgroundObject);   // Part 6
        GetOrAdd<CinemachineConfiner2D>(follow.gameObject).BoundingShape2D = bounds;   // Add Extension
        GameObject stateDriven = BuildStateDrivenCamera(scene, follow, player);   // Part 7

        MarkAllDirty(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        bool saved = EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        Selection.activeGameObject = stateDriven;
        if (saved)
        {
            EditorUtility.DisplayDialog("Glimmer Grotto",
                "Lab 5 kuruldu.\n\nPlay'e bas ve Game görünümüne tıkla. Fatih'in hemen solunda bir merdiven var." +
                " W / S ile tırman; yarı yolda bırakınca olduğu yerde kalır." +
                "\n\nKamera Fatih'i izler." +
                " Dururken yaklaşır, koşarken ve merdivende uzaklaşır." +
                " Game görünümünün en-boy oranını 16:9 yap." +
                "",
                "Tamam");
        }
    }

    // ---------------------------------------------------------------- Part 1

    static void BuildLadders(Scene scene, Transform grid, Tile ladderTile)
    {
        Tilemap climbing = EnsureTilemap(scene, grid, ClimbingName, 3);   // sorting layer Climbing
        climbing.gameObject.layer = ClimbingLayerIndex;
        climbing.ClearAllTiles();
        foreach (var ladder in Ladders)
        {
            for (int y = ladder.bottom; y <= ladder.top; y++)
            {
                climbing.SetTile(new Vector3Int(ladder.x, y, 0), ladderTile);
            }
        }

        // Part 1.4: tek bir trigger
        var tileCollider = GetOrAdd<TilemapCollider2D>(climbing.gameObject);
        var composite = GetOrAdd<CompositeCollider2D>(climbing.gameObject);   // Rigidbody 2D'yi de ekler
        var body = GetOrAdd<Rigidbody2D>(climbing.gameObject);
        body.bodyType = RigidbodyType2D.Static;                               // merdiven düşmesin
        tileCollider.compositeOperation = Collider2D.CompositeOperation.Merge;   // her merdiven tek şekil
        composite.isTrigger = true;                                           // içinden geçilir, temas yine sayılır
        composite.geometryType = CompositeCollider2D.GeometryType.Polygons;   // içi dolu: ortada da sayılır
        RebuildTilemapColliders(climbing.gameObject);

        // Işık yeni Climbing sorting layer'ını da aydınlatsın (yoksa merdiven siyah görünür)
        LightAllSortingLayers(Find(scene, "Global Light 2D"));
    }

    // Tilemap Collider 2D karo değişikliklerini normalde karenin sonunda işler; araç ise sahneyi aynı
    // karede kaydeder. Şekilleri şimdi üretmezsek sahneye eski şekil yazılır: silinen kaya görünmez
    // bir zemin olarak kalır, yeni merdiven ya da mantar çarpışmaz.
    [MenuItem("Glimmer Grotto/Çarpışmaları yenile", true)]
    static bool CanRebuildColliders() => !EditorApplication.isPlayingOrWillChangePlaymode;

    // Görünmeyen bir karo hâlâ çarpışıyorsa (ya da görünen çarpışmıyorsa): açık sahnedeki bütün
    // tilemap collider'larını yeniden kurar ve sahneyi kaydeder.
    [MenuItem("Glimmer Grotto/Çarpışmaları yenile")]
    public static void RebuildAllTilemapColliders()
    {
        Scene scene = SceneManager.GetActiveScene();
        int count = 0;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (TilemapCollider2D tileCollider in root.GetComponentsInChildren<TilemapCollider2D>(true))
            {
                tileCollider.GetComponent<Tilemap>().RefreshAllTiles();
                RebuildTilemapColliders(tileCollider.gameObject);
                count++;
            }
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("Glimmer Grotto", count + " tilemap'in çarpışma şekli yeniden kuruldu ve sahne kaydedildi.", "Tamam");
    }

    // Kapatıp açmak bileşenin şekillerini sıfırdan kurdurur (Inspector'da kutuyu kaldırıp işaretlemekle aynı);
    // daha önce kaydedilmiş eski bir şekil de böylece silinir.
    static void RebuildTilemapColliders(GameObject tilemapObject)
    {
        var tileCollider = tilemapObject.GetComponent<TilemapCollider2D>();
        if (tileCollider != null)
        {
            tileCollider.enabled = false;
            tileCollider.enabled = true;
            tileCollider.ProcessTilemapChanges();
        }
        var composite = tilemapObject.GetComponent<CompositeCollider2D>();
        if (composite != null)
        {
            composite.enabled = false;
            composite.enabled = true;
            composite.GenerateGeometry();
            EditorUtility.SetDirty(composite);
        }
    }

    // Sprite Editor > Custom Physics Shape ile aynı: tek sprite'a elle çizilmiş bir şekil.
    static Sprite SetPhysicsShape(string file, Vector2[] points)
    {
        string path = SpritesFolder + "/" + file + ".png";
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            return null;
        }
        var factory = new SpriteDataProviderFactories();
        factory.Init();
        ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(importer);
        provider.InitSpriteEditorDataProvider();

        var outlines = provider.GetDataProvider<ISpritePhysicsOutlineDataProvider>();
        foreach (SpriteRect rect in provider.GetSpriteRects())
        {
            outlines.SetOutlines(rect.spriteID, new List<Vector2[]> { points });
        }
        provider.Apply();
        importer.SaveAndReimport();
        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
    }

    static void AddToPalette(TileBase tile, Vector3Int cell)
    {
        GameObject palette = AssetDatabase.LoadAssetAtPath<GameObject>(PalettePath);
        Tilemap map = palette != null ? palette.GetComponentInChildren<Tilemap>() : null;
        if (map == null)
        {
            Debug.LogWarning("MainPalette bulunamadı; karoyu palete elle sürükle.");
            return;
        }
        map.SetTile(cell, tile);
        EditorUtility.SetDirty(map);
        PrefabUtility.SavePrefabAsset(palette);
        if (!AssetDatabase.LoadAllAssetsAtPath(PalettePath).OfType<GridPalette>().Any())
        {
            // Tile Palette penceresi paleti bu ayar nesnesinden tanır
            var settings = ScriptableObject.CreateInstance<GridPalette>();
            settings.name = "Palette Settings";
            settings.cellSizing = GridPalette.CellSizing.Automatic;
            AssetDatabase.AddObjectToAsset(settings, palette);
        }
    }

    // ---------------------------------------------------------------- Part 5

    static CinemachineCamera BuildFollowCamera(Scene scene, GameObject mainCamera, Transform target)
    {
        // Main Camera'yı artık Cinemachine Brain yönetir
        var brain = GetOrAdd<CinemachineBrain>(mainCamera);
        brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 2f);

        // Eski kurulumu sil, yeniden kur
        var old = new List<string> { FollowCameraName, "CinemachineCamera" };
        old.Add(StateDrivenName);   // Part 7 onu da yeniden kurar
        foreach (GameObject go in scene.GetRootGameObjects().Where(g => old.Contains(g.name)).ToArray())
        {
            Object.DestroyImmediate(go);
        }

        var cameraObject = new GameObject(FollowCameraName);
        SceneManager.MoveGameObjectToScene(cameraObject, scene);
        cameraObject.transform.position = target.position + new Vector3(0f, 0f, -10f);

        var camera = cameraObject.AddComponent<CinemachineCamera>();
        LensSettings lens = LensSettings.Default;
        lens.OrthographicSize = RunSize;   // görünüşün yarı yüksekliği: 14 karo
        camera.Lens = lens;
        camera.Target.TrackingTarget = target;

        var composer = cameraObject.AddComponent<CinemachinePositionComposer>();   // Position Control
        composer.CameraDistance = 10f;
        composer.Damping = Vector3.one;
        ScreenComposerSettings composition = ScreenComposerSettings.Default;   // Screen Position (0, 0)
        composition.DeadZone.Enabled = true;
        composition.DeadZone.Size = new Vector2(0.2f, 0.2f);
        composer.Composition = composition;
        return camera;
    }

    // ---------------------------------------------------------------- Part 6

    // Arka plan bölümün sınırıdır; kamera onun dışını göstermez.
    static PolygonCollider2D BuildCameraBounds(GameObject backgroundObject)
    {
        int width = LevelMap.Max(row => row.Length);
        int height = LevelMap.Length;
        TrimTilemap(backgroundObject.GetComponent<Tilemap>(), new RectInt(LevelLeft, LevelBottom, width, height));
        backgroundObject.layer = BackgroundLayerIndex;

        var bounds = GetOrAdd<PolygonCollider2D>(backgroundObject);
        float left = LevelLeft, right = LevelLeft + width, bottom = LevelBottom, top = LevelBottom + height;
        bounds.pathCount = 1;
        bounds.SetPath(0, new[]   // dört köşe; beşinci nokta alt kenarda kalabilir
        {
            new Vector2(left, top), new Vector2(left, bottom), new Vector2(0f, bottom),
            new Vector2(right, bottom), new Vector2(right, top),
        });
        return bounds;
    }

    static void TrimTilemap(Tilemap map, RectInt keep)
    {
        map.CompressBounds();
        BoundsInt b = map.cellBounds;
        for (int x = b.xMin; x < b.xMax; x++)
        {
            for (int y = b.yMin; y < b.yMax; y++)
            {
                if (!keep.Contains(new Vector2Int(x, y)))
                {
                    map.SetTile(new Vector3Int(x, y, 0), null);
                }
            }
        }
        map.CompressBounds();
    }

    // Layer Collision Matrix: bu layer'ın satırı ve sütunu tamamen boş
    static void IgnoreAllCollisions(int layer)
    {
        var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/Physics2DSettings.asset")[0]);
        SerializedProperty matrix = settings.FindProperty("m_LayerCollisionMatrix");
        for (int i = 0; i < matrix.arraySize; i++)
        {
            SerializedProperty row = matrix.GetArrayElementAtIndex(i);
            row.uintValue = i == layer ? 0u : row.uintValue & ~(1u << layer);
        }
        settings.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------------------------------------------------------------- Part 7

    // Kılavuzdaki gibi: Follow Camera State-Driven Camera'nın çocuğu olur, adı Run Camera olur,
    // Ctrl + D ile kopyalanır (Idle Camera, Ladder Camera). Kopyalar her şeyi taşır, confiner dahil.
    static GameObject BuildStateDrivenCamera(Scene scene, CinemachineCamera follow, GameObject player)
    {
        var root = new GameObject(StateDrivenName);
        SceneManager.MoveGameObjectToScene(root, scene);
        root.transform.SetSiblingIndex(0);   // kameralar listenin en üstünde
        var stateDriven = root.AddComponent<CinemachineStateDrivenCamera>();

        follow.transform.SetParent(root.transform, true);
        follow.name = "Run Camera";
        CinemachineCamera run = follow;
        CinemachineCamera idle = Duplicate(run, "Idle Camera", IdleSize);       // biraz daha yakın
        CinemachineCamera ladder = Duplicate(idle, "Ladder Camera", LadderSize);  // merdivenin nereye gittiği görünsün

        stateDriven.AnimatedTarget = player.GetComponent<Animator>();
        stateDriven.LayerIndex = 0;   // Base Layer
        stateDriven.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 2f);
        stateDriven.CustomBlends = MakeCameraBlends();
        stateDriven.Instructions = new[]
        {
            Instruction("Running", run, 0f),
            Instruction("Idling", idle, 1f),       // bir saniye durunca yaklaşır
            Instruction("Climbing", ladder, 0f),   // merdivende beklemeden uzaklaşır
        };
        return root;
    }

    static CinemachineCamera Duplicate(CinemachineCamera source, string name, float size)
    {
        CinemachineCamera copy = Object.Instantiate(source, source.transform.parent);
        copy.name = name;
        LensSettings lens = copy.Lens;
        lens.OrthographicSize = size;
        copy.Lens = lens;
        return copy;
    }

    // State seçimi Cinemachine'in editöründeki gibi: "Base Layer.Durum" adının hash'i
    static CinemachineStateDrivenCamera.Instruction Instruction(string state, CinemachineCamera camera, float wait)
    {
        return new CinemachineStateDrivenCamera.Instruction
        {
            FullHash = Animator.StringToHash("Base Layer." + state),
            Camera = camera,
            ActivateAfter = wait,
            MinDuration = 0f,
        };
    }

    static CinemachineBlenderSettings MakeCameraBlends()
    {
        var blends = AssetDatabase.LoadAssetAtPath<CinemachineBlenderSettings>(BlendsPath);
        bool isNew = blends == null;
        if (isNew)
        {
            blends = ScriptableObject.CreateInstance<CinemachineBlenderSettings>();
        }
        const CinemachineBlendDefinition.Styles Ease = CinemachineBlendDefinition.Styles.EaseInOut;
        blends.CustomBlends = new[]
        {
            Blend("Run Camera", "Idle Camera", Ease, 3f),   // durunca yavaşça yaklaş
            Blend("Idle Camera", "Run Camera", Ease, 1f),   // koşunca hızla uzaklaş
            Blend(AnyCamera, "Ladder Camera", Ease, 1f),
            Blend("Ladder Camera", AnyCamera, Ease, 3f),
        };
        if (isNew)
        {
            AssetDatabase.CreateAsset(blends, BlendsPath);
        }
        else
        {
            EditorUtility.SetDirty(blends);
        }
        return blends;
    }

    static CinemachineBlenderSettings.CustomBlend Blend(string from, string to,
        CinemachineBlendDefinition.Styles style, float seconds)
    {
        return new CinemachineBlenderSettings.CustomBlend
        {
            From = from,
            To = to,
            Blend = new CinemachineBlendDefinition(style, seconds),
        };
    }

    // ---------------------------------------------------------------- yardımcılar

    // Prefab'ın içini açar, değiştirir, kaydeder (Overrides > Apply All ile aynı sonuç).
    static void EditPlayerPrefab(System.Action<GameObject> edit)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
        try
        {
            edit(root);
            PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    // Sahnedeki örnekte prefab'dan farklı kalmış ayarları geri alır (konum hariç).
    static void RevertPlayerOverrides(GameObject player)
    {
        if (!PrefabUtility.IsPartOfPrefabInstance(player))
        {
            return;
        }
        var so = new SerializedObject(player);
        PrefabUtility.RevertPropertyOverride(so.FindProperty("m_Layer"), InteractionMode.AutomatedAction);
        foreach (Component component in player.GetComponents<Component>())
        {
            if (!(component is Transform) && PrefabUtility.IsPartOfPrefabInstance(component))
            {
                PrefabUtility.RevertObjectOverride(component, InteractionMode.AutomatedAction);
            }
        }
    }

    // Sorting layer'ı listede "before" katmanının hemen önüne ekler (yani onun arkasında çizilir).
    // Not: Unity açıkken eklenen sorting layer bazen ancak editör yeniden açılınca listede görünür.
    // Bu yüzden gereken katmanlar ProjectSettings/TagManager.asset'te hazır gelir; bu yalnızca yedek yol.
    static bool EnsureSortingLayerBefore(string name, string before)
    {
        if (SortingLayer.layers.Any(l => l.name == name))
        {
            return true;
        }
        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tagManager.FindProperty("m_SortingLayers");
        bool written = false;
        for (int i = 0; i < layers.arraySize; i++)
        {
            written |= layers.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == name;
        }
        if (!written)
        {
            int index = layers.arraySize;
            for (int i = 0; i < layers.arraySize; i++)
            {
                if (layers.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == before)
                {
                    index = i;
                    break;
                }
            }
            layers.InsertArrayElementAtIndex(index);   // "before" bir aşağı kayar
            SerializedProperty layer = layers.GetArrayElementAtIndex(index);
            layer.FindPropertyRelative("name").stringValue = name;
            layer.FindPropertyRelative("uniqueID").longValue = (uint)StableId(name);   // benzersiz, sıfır olmayan kimlik
            tagManager.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }
        if (SortingLayer.layers.Any(l => l.name == name))
        {
            return true;
        }
        // Ayarlara yazıldı ama Unity listeyi henüz yenilemedi: o adla çizilen nesne görünmez kalırdı.
        EditorUtility.DisplayDialog("Glimmer Grotto",
            "'" + name + "' sorting layer'ı ayarlara yazıldı ama Unity listeyi henüz yenilemedi.\n\n" +
            "Unity'yi kapatıp yeniden aç, sonra bu menüyü tekrar çalıştır.", "Tamam");
        return false;
    }

    // Addan türeyen sabit bir sayı (FNV-1a): her bilgisayarda aynı kimlik
    static int StableId(string name)
    {
        uint hash = 2166136261u;
        foreach (char c in name)
        {
            hash = (hash ^ c) * 16777619u;
        }
        return (int)(hash | 1u);
    }
}
