using System.Linq;
using UnityEditor.Animations;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// ------------------------------------------------------------------
// Glimmer Grotto - Lab 6 kurulum aracı (Glimmer Grotto, part 5)
// Menü: Glimmer Grotto > 5. Lab 6'yı kur   (önce menüdeki 1-4. adımlar çalışmış olmalı)
//   Part 1: Mushroom.png (32 PPU, Point) ve fizik şekli, mantar karosu (MainPalette'te);
//           Bouncing tilemap'i (layer Bouncing, sorting layer Platforms), Tilemap Collider 2D
//           (Bouncy) + statik Rigidbody 2D; sağ merdivenin yanında 5 karo derin bir çukur ve
//           dibinde mantarlar; Bouncy (1.2) ve Slippery (sürtünme 0); Slippery Fatih'in kapsülünde
//   Part 2: Fatih'in kapsülü kendisi kadar geniş; ayaklarında daha dar bir Box Collider 2D
//   Part 3: Gloop (Enemy): Sprite Renderer (SPA_Enemy_Right_Red_0, sorting layer Enemy),
//           Kinematic Rigidbody 2D, Capsule Collider 2D, Gloop klibi ve controller'ı
//   Part 4: EnemyMovement (Move Speed 1), kenar sensörü (trigger Box Collider 2D),
//           Enemy layer'ı; matriste Enemy yalnızca Ground, Player ve Enemy ile çarpışır
//   Part 6: dying trigger'ı, Dying durumu (SPA_Player_Bronze_12), Any State -> Dying;
//           Death Kick (10, 20)
// Birden çok kez çalıştırılabilir; var olanları yeniden kurar.
// ------------------------------------------------------------------
public static partial class GlimmerGrottoSetup
{
    const string MushroomSheet = "Mushroom";
    const string BouncingName = "Bouncing";
    const int BouncingLayerIndex = 10;
    const string MaterialsFolder = "Assets/Materials";
    const string EnemySheet = "SPA_Enemy_Right_Red";   // kılavuzdaki enemy_pink: pembe damla
    const string EnemyName = "Gloop (Enemy)";
    const string EnemySortingLayer = "Enemy";
    const string GloopControllerPath = "Assets/Animations/Gloop.controller";
    const int EnemyLayerIndex = 11;

    // Çukur: sağ merdivenin dayandığı zeminin sağında, iki sütun, beş karo derin.
    // Fatih zıplayarak (yaklaşık 3,7 karo) çıkamaz; dipteki mantarlar onu fırlatır.
    static readonly int[] PitColumns = { 22, 23 };
    const int PitTop = -1, PitBottom = -5;   // boşaltılan karo satırları; mantarlar en alttakinde

    // Mantarın fizik şekli: şapkanın üstünü izler, sonra dümdüz sprite'ın tabanına iner.
    // Piksel cinsinden, sprite'ın ortasına göre (32 x 32; şapka 1-30. sütunlarda, tepesi 3. satırda).
    static readonly Vector2[] MushroomShape =
    {
        new Vector2(-15f, -16f), new Vector2(-15f, 5f), new Vector2(-14f, 7f), new Vector2(-13f, 9f),
        new Vector2(-10f, 12f), new Vector2(-7f, 13f), new Vector2(7f, 13f), new Vector2(10f, 12f),
        new Vector2(13f, 9f), new Vector2(14f, 7f), new Vector2(15f, 5f), new Vector2(15f, -16f),
    };

    [MenuItem("Glimmer Grotto/5. Lab 6'yı kur", true)]
    static bool CanSetupLab6() => !EditorApplication.isPlayingOrWillChangePlaymode;  // Play modunda menü gri

    [MenuItem("Glimmer Grotto/5. Lab 6'yı kur")]
    public static void SetupLab6()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(LevelScene) == null ||
            AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath) == null ||
            LayerMask.NameToLayer("Background") != BackgroundLayerIndex)
        {
            EditorUtility.DisplayDialog("Glimmer Grotto",
                "Önce menüdeki 1, 2, 3 ve 4. adımları sırayla çalıştır (Lab 2-5).", "Tamam");
            return;
        }

        // Part 1.1: mantar sprite'ı (diğer sprite'larla aynı ayarlar) ve fizik şekli
        ImportSheet(new Sheet { file = MushroomSheet, multiple = false });
        Sprite mushroomSprite = SetPhysicsShape(MushroomSheet, MushroomShape);
        if (mushroomSprite == null)
        {
            EditorUtility.DisplayDialog("Glimmer Grotto", SpritesFolder + "/" + MushroomSheet + ".png bulunamadı.", "Tamam");
            return;
        }
        Tile mushroomTile = MakeTile(mushroomSprite);   // Assets/Tiles/Mushroom.asset
        AddToPalette(mushroomTile, new Vector3Int(19, -3, 0));   // merdivenin yanına

        // Part 1.2: Bouncing layer'ı; Background yine hiçbir şeyle çarpışmasın
        if (!EnsureLayer(BouncingLayerIndex, BouncingName))
        {
            return;
        }
        IgnoreAllCollisions(BackgroundLayerIndex);

        // Part 1.3 + 1.4: iki fizik malzemesi
        EnsureFolder(MaterialsFolder);
        PhysicsMaterial2D bouncy = MakeMaterial("Bouncy", 0.4f, 1.2f);    // her sekişte biraz daha yükseğe
        PhysicsMaterial2D slippery = MakeMaterial("Slippery", 0f, 0f);   // duvara yapışmaz
        EditPlayerPrefab(root =>
        {
            var capsule = root.GetComponent<CapsuleCollider2D>();
            capsule.sharedMaterial = slippery;

            // Part 2.1: gövde Fatih kadar geniş (22 piksel), ayaklar her yandan 2 piksel daha dar
            capsule.size = new Vector2(0.6875f, 0.875f);
            capsule.offset = new Vector2(-0.03125f, -0.0625f);   // taban y = -0.5
            var feet = GetOrAdd<BoxCollider2D>(root);
            feet.isTrigger = false;
            feet.size = new Vector2(0.5625f, 0.09375f);          // 18 x 3 piksel
            feet.offset = new Vector2(-0.03125f, -0.453125f);    // alt kenarı kapsülün tabanıyla aynı hizada
            feet.sharedMaterial = slippery;

            // Part 6.3: son hız
            var movement = new SerializedObject(root.GetComponent<PlayerMovement>());
            movement.FindProperty("deathKick").vector2Value = new Vector2(10f, 20f);
            movement.ApplyModifiedPropertiesWithoutUndo();
        });

        // Part 3.1: Enemy sorting layer'ı Climbing ile Player arasına
        if (!EnsureSortingLayerBefore(EnemySortingLayer, PlayerSortingLayer))
        {
            return;
        }
        var enemySprites = LoadSprites(EnemySheet);
        if (enemySprites.Count < 6)
        {
            EditorUtility.DisplayDialog("Glimmer Grotto",
                EnemySheet + " kesilmemiş. Önce Glimmer Grotto > 1. Lab 2'yi kur'u çalıştır.", "Tamam");
            return;
        }
        System.Func<int, Sprite> enemyFrame = i => enemySprites[EnemySheet + "_" + i];
        AnimatorController gloopController = MakeGloopController(enemyFrame);   // Part 3.2

        // Part 4.3: Enemy layer'ı; yalnızca Ground (sensör), Player (gövde) ve Enemy ile çarpışır
        if (!EnsureLayer(EnemyLayerIndex, "Enemy"))
        {
            return;
        }
        SetLayerCollisions(EnemyLayerIndex, GroundLayerIndex, PlayerLayerIndex, EnemyLayerIndex);

        // Part 6.1: Dying durumu
        AddDyingState();

        Scene scene = EditorSceneManager.OpenScene(LevelScene, OpenSceneMode.Single);
        GameObject grid = Find(scene, "Tilemaps");
        GameObject platforms = Find(scene, "Platforms");
        GameObject player = Find(scene, PlayerName);
        if (grid == null || platforms == null || player == null)
        {
            EditorUtility.DisplayDialog("Glimmer Grotto",
                "Tilemaps, Platforms ya da " + PlayerName + " bulunamadı. Önce Lab 2-5'i kur.", "Tamam");
            return;
        }
        RevertPlayerOverrides(player);   // sahnedeki Fatih prefab'ı izlesin

        BuildBouncing(scene, grid.transform, platforms.GetComponent<Tilemap>(), mushroomTile, bouncy);   // Part 1
        GameObject gloop = BuildGloop(scene, enemyFrame(0), gloopController);   // Part 3
        AddPatrol(gloop);   // Part 4

        MarkAllDirty(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        bool saved = EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        Selection.activeGameObject = gloop;
        if (saved)
        {
            EditorUtility.DisplayDialog("Glimmer Grotto",
                "Lab 6 kuruldu.\n\nPlay'e bas ve Game görünümüne tıkla.\n" +
                "Sağdaki merdivenin sağındaki çukura düş: mantarlar seni fırlatır, A / D ile çık. " +
                "Bir duvara koş: Fatih yapışmaz, kayar." +
                " Duvara yaslanıp Space'e bas: zıplamaz." +
                "\n\nGloop soldaki merdivenin çıktığı platformda" +
                " devriye gezer, kenarlarda döner." +
                " Ona değersen kontroller durur." +
                " Fatih ölüm pozuna geçer ve havaya fırlar." +
                "",
                "Tamam");
        }
    }

    // ---------------------------------------------------------------- Part 1

    static PhysicsMaterial2D MakeMaterial(string name, float friction, float bounciness)
    {
        string path = MaterialsFolder + "/" + name + ".physicsMaterial2D";
        var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
        bool isNew = material == null;
        if (isNew)
        {
            material = new PhysicsMaterial2D(name);
        }
        material.friction = friction;
        material.bounciness = bounciness;   // Friction Combine Mean, Bounce Combine Maximum: varsayılan
        if (isNew)
        {
            AssetDatabase.CreateAsset(material, path);
        }
        else
        {
            EditorUtility.SetDirty(material);
        }
        return material;
    }

    static void BuildBouncing(Scene scene, Transform grid, Tilemap platforms, Tile mushroomTile, PhysicsMaterial2D bouncy)
    {
        // Çukuru kaz: Platforms'tan karoları sil (rule tile kenarları kendisi düzeltir)
        foreach (int x in PitColumns)
        {
            for (int y = PitBottom; y <= PitTop; y++)
            {
                platforms.SetTile(new Vector3Int(x, y, 0), null);
            }
        }
        platforms.RefreshAllTiles();
        RebuildTilemapColliders(platforms.gameObject);   // silinen kaya görünmez zemin olarak kalmasın

        // Kendi tilemap'i: kendi malzemesi ve kendi layer'ı; çizimde kayayla aynı sorting layer
        Tilemap bouncing = EnsureTilemap(scene, grid, BouncingName, 4, "Platforms");
        bouncing.gameObject.layer = BouncingLayerIndex;
        bouncing.ClearAllTiles();
        foreach (int x in PitColumns)
        {
            bouncing.SetTile(new Vector3Int(x, PitBottom, 0), mushroomTile);
        }

        // Composite yok: her mantarın şekli zaten tek parça
        var tileCollider = GetOrAdd<TilemapCollider2D>(bouncing.gameObject);
        tileCollider.compositeOperation = Collider2D.CompositeOperation.None;
        tileCollider.sharedMaterial = bouncy;
        var body = GetOrAdd<Rigidbody2D>(bouncing.gameObject);
        body.bodyType = RigidbodyType2D.Static;   // mantarlar düşmesin
        RebuildTilemapColliders(bouncing.gameObject);
    }

    // ---------------------------------------------------------------- Part 3

    // Tek klip, tek durum, geçiş yok
    static AnimatorController MakeGloopController(System.Func<int, Sprite> frame)
    {
        AnimationClip clip = MakeLoopingClip("Gloop", frame, 0, 1, 2, 3, 4, 5);   // Loop Time açık
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(GloopControllerPath) != null)
        {
            AssetDatabase.DeleteAsset(GloopControllerPath);
        }
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(GloopControllerPath);
        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState state = machine.AddState("Gloop", new Vector3(300, 0, 0));
        state.motion = clip;
        machine.defaultState = state;   // Entry -> Gloop (turuncu)
        EditorUtility.SetDirty(controller);
        return controller;
    }

    static GameObject BuildGloop(Scene scene, Sprite firstFrame, AnimatorController controller)
    {
        foreach (GameObject old in scene.GetRootGameObjects().Where(g => g.name == EnemyName).ToArray())
        {
            Object.DestroyImmediate(old);
        }
        var gloop = new GameObject(EnemyName);
        SceneManager.MoveGameObjectToScene(gloop, scene);
        // Soldaki merdivenin çıktığı platformun ortası. Damla karenin tabanından 1 piksel yukarıda
        // bitiyor; platformun üstü y = 7, öyleyse merkez 7 + 0,5 - 1/32.
        gloop.transform.position = new Vector3(-18f, 7.485f, 0f);

        var renderer = gloop.AddComponent<SpriteRenderer>();
        renderer.sprite = firstFrame;
        renderer.sortingLayerName = EnemySortingLayer;   // kayanın ve merdivenin önünde, Fatih'in arkasında
        LightAllSortingLayers(Find(scene, "Global Light 2D"));

        var body = gloop.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;   // yalnızca kod hareket ettirir

        // Gövde: damla 24 x 20 piksel, karenin altında
        var capsule = gloop.AddComponent<CapsuleCollider2D>();
        capsule.direction = CapsuleDirection2D.Horizontal;
        capsule.size = new Vector2(0.75f, 0.625f);
        capsule.offset = new Vector2(0.03125f, -0.15625f);

        gloop.AddComponent<Animator>().runtimeAnimatorController = controller;
        return gloop;
    }

    // ---------------------------------------------------------------- Part 4

    static void AddPatrol(GameObject gloop)
    {
        gloop.layer = EnemyLayerIndex;

        // Kenar sensörü: ön kenarda ince dik bir şerit; ortadan aşağı, zeminin içine uzanır
        var sensor = gloop.AddComponent<BoxCollider2D>();
        sensor.isTrigger = true;   // kapsülde değil, kutuda
        sensor.size = new Vector2(0.125f, 0.85f);
        sensor.offset = new Vector2(0.4f, -0.425f);

        var movement = new SerializedObject(gloop.AddComponent<EnemyMovement>());
        movement.FindProperty("moveSpeed").floatValue = 1f;
        movement.ApplyModifiedPropertiesWithoutUndo();
    }

    // Layer Collision Matrix: bu layer yalnızca verilen layer'larla çarpışır (satır ve sütun)
    static void SetLayerCollisions(int layer, params int[] allowed)
    {
        var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/Physics2DSettings.asset")[0]);
        SerializedProperty matrix = settings.FindProperty("m_LayerCollisionMatrix");
        SerializedProperty own = matrix.GetArrayElementAtIndex(layer);
        for (int i = 0; i < matrix.arraySize; i++)
        {
            bool on = allowed.Contains(i);
            SerializedProperty row = matrix.GetArrayElementAtIndex(i);
            row.uintValue = on ? row.uintValue | (1u << layer) : row.uintValue & ~(1u << layer);
            own.uintValue = on ? own.uintValue | (1u << i) : own.uintValue & ~(1u << i);
        }
        settings.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------------------------------------------------------------- Part 6

    // Player controller'ına dying trigger'ı ve Any State -> Dying geçişi
    static void AddDyingState()
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        var sprites = LoadSprites(PlayerSheet);
        if (controller == null || !sprites.ContainsKey(PlayerSheet + "_12"))
        {
            Debug.LogWarning("Player controller ya da " + PlayerSheet + "_12 bulunamadı. Önce Lab 3'ü kur.");
            return;
        }
        // Sırtüstü, bacaklar havada: kılavuzdaki player_purple_12
        AnimationClip dying = MakeLoopingClip("Dying", i => sprites[PlayerSheet + "_" + i], 12);

        if (!controller.parameters.Any(p => p.name == "dying"))
        {
            controller.AddParameter("dying", AnimatorControllerParameterType.Trigger);   // daire, kutu değil
        }
        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState state = machine.states.Select(s => s.state).FirstOrDefault(s => s.name == "Dying");
        if (state == null)
        {
            state = machine.AddState("Dying", new Vector3(560, 230, 0));
        }
        state.motion = dying;

        foreach (AnimatorStateTransition old in machine.anyStateTransitions.Where(t => t.destinationState == state).ToArray())
        {
            machine.RemoveAnyStateTransition(old);
        }
        AnimatorStateTransition toDying = machine.AddAnyStateTransition(state);
        toDying.hasExitTime = false;          // Any State'ten gelenler zaten böyle başlar
        toDying.hasFixedDuration = true;
        toDying.duration = 0f;                // karışma yok
        toDying.AddCondition(AnimatorConditionMode.If, 0f, "dying");
        EditorUtility.SetDirty(controller);
    }
}
