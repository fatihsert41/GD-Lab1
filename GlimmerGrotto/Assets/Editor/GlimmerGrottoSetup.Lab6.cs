using System.Linq;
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
// Birden çok kez çalıştırılabilir; var olanları yeniden kurar.
// ------------------------------------------------------------------
public static partial class GlimmerGrottoSetup
{
    const string MushroomSheet = "Mushroom";
    const string BouncingName = "Bouncing";
    const int BouncingLayerIndex = 10;
    const string MaterialsFolder = "Assets/Materials";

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
        });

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

        MarkAllDirty(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        bool saved = EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        Selection.activeGameObject = Find(scene, BouncingName);
        if (saved)
        {
            EditorUtility.DisplayDialog("Glimmer Grotto",
                "Lab 6 kuruldu.\n\nPlay'e bas ve Game görünümüne tıkla.\n" +
                "Sağdaki merdivenin sağındaki çukura düş: mantarlar seni fırlatır, A / D ile çık. " +
                "Bir duvara koş: Fatih yapışmaz, kayar." +
                " Duvara yaslanıp Space'e bas: zıplamaz." +
                "" +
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
    }
}
