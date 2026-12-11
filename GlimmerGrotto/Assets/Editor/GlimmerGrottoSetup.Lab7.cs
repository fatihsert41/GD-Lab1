using System.Linq;
using UnityEditor;
using UnityEditorInternal;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// ------------------------------------------------------------------
// Glimmer Grotto - Lab 7 kurulum aracı (Glimmer Grotto, part 6)
// Menü: Glimmer Grotto > 6. Lab 7'yi kur   (önce menüdeki 1-5. adımlar çalışmış olmalı)
//   Part 1: Spikes sprite'ına adil fizik şekli (resmin biraz içinde), diken karosu (MainPalette'te);
//           Hazards tilemap'i (layer Hazards 12, sorting layer Hazards), Tilemap Collider 2D +
//           statik Rigidbody 2D; başlangıcın sağındaki çıkıntıda iki diken; matriste Hazards,
//           Background ve Enemy ile çarpışmaz
//   Part 2: Water tilemap'i layer Hazards'ta, trigger Tilemap Collider 2D + statik Rigidbody 2D
//           (dangerMask ve Rigidbody2D.IsTouchingLayers kodda)
//   Part 3: Fatih'in prefab'ında boş çocuk Gun; star.png (100 PPU, Bilinear); Bullet prefab'ı
//           (sorting layer Player, Order in Layer -1, layer Bullet 13); matriste Bullet yalnızca
//           Ground ve Enemy ile çarpışır
//   Part 4: PlayerMovement'ın Bullet ve Gun alanları prefab'da dolu (OnAttack kodda)
//   Part 5: Bullet prefab'ında Rigidbody 2D (Dynamic, Gravity Scale 0, Continuous), Circle
//           Collider 2D (Radius 0.2) ve Bullet script'i (Bullet Speed 20)
//   Part 6: Enemy tag'i, Gloop (Enemy) bu tag'de (vuruş kodu Bullet.cs'te)
// Birden çok kez çalıştırılabilir; var olanları yeniden kurar.
// ------------------------------------------------------------------
public static partial class GlimmerGrottoSetup
{
    const string SpikesSheet = "Spikes";            // kılavuzdaki spikes
    const string HazardsName = "Hazards";
    const int HazardsLayerIndex = 12;
    const int BulletLayerIndex = 13;
    const string StarSheet = "star";
    const string BulletPrefabPath = "Assets/Prefabs/Bullet.prefab";
    const string EnemyTag = "Enemy";

    // Dikenlerin fizik şekli: adil, cömert değil. Tabanda uçlardan ikişer piksel içeride, tepesi
    // sivri uçların iki-üç piksel altında; tek şekil, iki dikenin arasına inmez.
    // Piksel cinsinden, sprite'ın ortasına göre (32 x 32; dikenler 2-29. sütunlarda, uçları 15-16. satırda).
    static readonly Vector2[] SpikesShape =
    {
        new Vector2(-12f, -16f), new Vector2(-6f, -3f), new Vector2(9f, -3f), new Vector2(12f, -16f),
    };

    // Dikenler: başlangıcın sağındaki alçak çıkıntının (x -13..-9, üstü y = -2) sağ ucunda.
    // Fatih başlangıçtaki suyu zıplayıp çıkıntıya iner; devam etmek için dikenlerin üstünden atlar.
    static readonly int[] SpikeColumns = { -10, -9 };
    const int SpikeRow = -2;

    [MenuItem("Glimmer Grotto/6. Lab 7'yi kur", true)]
    static bool CanSetupLab7() => !EditorApplication.isPlayingOrWillChangePlaymode;  // Play modunda menü gri

    [MenuItem("Glimmer Grotto/6. Lab 7'yi kur")]
    public static void SetupLab7()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(LevelScene) == null ||
            AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath) == null ||
            LayerMask.NameToLayer("Enemy") != EnemyLayerIndex)
        {
            EditorUtility.DisplayDialog("Glimmer Grotto",
                "Önce menüdeki 1-5. adımları sırayla çalıştır (Lab 2-6).", "Tamam");
            return;
        }

        // Part 1.1: diken sprite'ı (32 PPU, Point; Lab 2'de de böyleydi) ve adil fizik şekli
        ImportSheet(new Sheet { file = SpikesSheet, multiple = false });
        Sprite spikesSprite = SetPhysicsShape(SpikesSheet, SpikesShape);
        if (spikesSprite == null)
        {
            EditorUtility.DisplayDialog("Glimmer Grotto", SpritesFolder + "/" + SpikesSheet + ".png bulunamadı.", "Tamam");
            return;
        }
        Tile spikesTile = MakeTile(spikesSprite);   // Assets/Tiles/Spikes.asset
        AddToPalette(spikesTile, new Vector3Int(20, -3, 0));   // mantarın yanına

        // Part 1.2: Hazards layer'ı ve sorting layer'ı (Climbing ile Enemy arasına)
        if (!EnsureLayer(HazardsLayerIndex, HazardsName) || !EnsureSortingLayerBefore(HazardsName, EnemySortingLayer))
        {
            return;
        }
        // Yeni layer her şeyle çarpışır; Background (kamera sınırı), Enemy (Gloop'un sensörü) ve
        // Bullet (yıldızlar) hariç.
        SetLayerCollisions(HazardsLayerIndex, Enumerable.Range(0, 32)
            .Where(i => i != BackgroundLayerIndex && i != EnemyLayerIndex && i != BulletLayerIndex).ToArray());

        // Part 3.3: Bullet layer'ı; yalnızca Ground (duvarlar) ve Enemy (Gloop) ile çarpışır
        if (!EnsureLayer(BulletLayerIndex, "Bullet"))
        {
            return;
        }
        SetLayerCollisions(BulletLayerIndex, GroundLayerIndex, EnemyLayerIndex);

        // Part 3.1: Gun, Fatih'in elinde boş bir çocuk
        EditPlayerPrefab(AddGun);

        // Part 3.2 + 3.4: yıldız ve sahnede örneği olmayan Bullet prefab'ı
        Sprite star = ImportStar();
        if (star == null)
        {
            EditorUtility.DisplayDialog("Glimmer Grotto", SpritesFolder + "/" + StarSheet + ".png bulunamadı.", "Tamam");
            return;
        }
        GameObject bulletPrefab = BuildBulletPrefab(star);

        // Part 4: alanlar prefab'da dolu, sahnedeki örnekte değil
        EditPlayerPrefab(root =>
        {
            var movement = new SerializedObject(root.GetComponent<PlayerMovement>());
            movement.FindProperty("bullet").objectReferenceValue = bulletPrefab;
            movement.FindProperty("gun").objectReferenceValue = root.transform.Find("Gun");
            movement.ApplyModifiedPropertiesWithoutUndo();
        });

        // Part 6.1: Enemy tag'i (layer'la aynı ad, ama başka iş: script'ler için bir etiket)
        if (!InternalEditorUtility.tags.Contains(EnemyTag))
        {
            InternalEditorUtility.AddTag(EnemyTag);
        }

        Scene scene = EditorSceneManager.OpenScene(LevelScene, OpenSceneMode.Single);
        GameObject grid = Find(scene, "Tilemaps");
        GameObject player = Find(scene, PlayerName);
        GameObject water = Find(scene, "Water");
        GameObject gloop = Find(scene, EnemyName);
        if (grid == null || player == null
            || water == null
            )
        {
            EditorUtility.DisplayDialog("Glimmer Grotto",
                "Sahnede beklenen nesneler bulunamadı (Tilemaps, Water, " + PlayerName + "). Önce Lab 2-6'yı kur.", "Tamam");
            return;
        }
        RevertPlayerOverrides(player);   // sahnedeki Fatih prefab'ı izlesin (Gun ve alanlar dahil)

        BuildHazards(scene, grid.transform, spikesTile);   // Part 1
        MakeWaterDeadly(water);   // Part 2.3
        if (gloop != null)
        {
            gloop.tag = EnemyTag;   // Part 6.1
        }
        else
        {
            Debug.LogWarning(EnemyName + " sahnede yok. Önce 5. Lab 6'yı kur'u çalıştır, sonra bunu tekrar.");
        }

        MarkAllDirty(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        bool saved = EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        Selection.activeGameObject = Find(scene, HazardsName);
        if (saved)
        {
            EditorUtility.DisplayDialog("Glimmer Grotto",
                "Lab 7 kuruldu.\n\nPlay'e bas ve Game görünümüne tıkla.\n" +
                "Başlangıcın sağındaki su ve çıkıntıdaki dikenler Gloop gibi öldürür; suyun üstünden zıpla." +
                "\n\nSol tık ya da Enter: Fatih'in elinde bir yıldız belirir." +
                " Yıldız Fatih'in baktığı yöne uçar, duvarda durur." +
                " Gloop'u vurursan ikisi de yok olur; duvardaki yıldız bir saniye sonra kaybolur." +
                "",
                "Tamam");
        }
    }

    // ---------------------------------------------------------------- Part 1

    static void BuildHazards(Scene scene, Transform grid, Tile spikesTile)
    {
        Tilemap hazards = EnsureTilemap(scene, grid, HazardsName, 5);   // sorting layer Hazards
        hazards.gameObject.layer = HazardsLayerIndex;
        hazards.ClearAllTiles();
        foreach (int x in SpikeColumns)
        {
            hazards.SetTile(new Vector3Int(x, SpikeRow, 0), spikesTile);
        }

        // Composite yok: dikenlerin üstünde kimse dikiş yerini fark edecek kadar yürümez
        var tileCollider = GetOrAdd<TilemapCollider2D>(hazards.gameObject);
        tileCollider.compositeOperation = Collider2D.CompositeOperation.None;
        tileCollider.isTrigger = false;   // dikenler katı: üstlerine inilir, içlerine düşülmez
        var body = GetOrAdd<Rigidbody2D>(hazards.gameObject);
        body.bodyType = RigidbodyType2D.Static;   // dikenler düşmesin
        RebuildTilemapColliders(hazards.gameObject);

        // Işık yeni Hazards sorting layer'ını da aydınlatsın
        LightAllSortingLayers(Find(scene, "Global Light 2D"));
    }

    // ---------------------------------------------------------------- Part 2

    // Bütün su ölümcül: layer Hazards (Unity'nin kendi Water layer'ı değil), sorting layer Water kalır.
    static void MakeWaterDeadly(GameObject water)
    {
        water.layer = HazardsLayerIndex;
        var tileCollider = GetOrAdd<TilemapCollider2D>(water);
        tileCollider.compositeOperation = Collider2D.CompositeOperation.None;
        tileCollider.isTrigger = true;   // Fatih içine batar; temas yine sayılır
        var body = GetOrAdd<Rigidbody2D>(water);
        body.bodyType = RigidbodyType2D.Static;
        RebuildTilemapColliders(water);
    }

    // ---------------------------------------------------------------- Part 3

    // Elinin hizasında, biraz önünde. Fatih'in çocuğu: Scale X = -1 olunca o da aynalanır, hep önde kalır.
    static void AddGun(GameObject root)
    {
        Transform gun = root.transform.Find("Gun");
        if (gun == null)
        {
            gun = new GameObject("Gun").transform;
            gun.SetParent(root.transform, false);
        }
        gun.localPosition = new Vector3(0.4f, -0.2f, 0f);
        gun.localRotation = Quaternion.identity;
        gun.localScale = Vector3.one;

        // Scene görünümünde renkli bir elmasla işaretli (boş bir GameObject zor görünür)
        var icon = EditorGUIUtility.IconContent("sv_icon_dot3_pix16_gizmo").image as Texture2D;
        if (icon != null)
        {
            EditorGUIUtility.SetIconForObject(gun.gameObject, icon);
        }
    }

    // star.png piksel sanatı değil: varsayılan 100 PPU (yaklaşık 0,6 birim) ve Bilinear (yumuşak kenar)
    static Sprite ImportStar()
    {
        string path = SpritesFolder + "/" + StarSheet + ".png";
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            return null;
        }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100;
        importer.filterMode = FilterMode.Bilinear;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
    }

    // Sahnede örneği olmayan bir şablon: kod her atışta onu kopyalar.
    static GameObject BuildBulletPrefab(Sprite star)
    {
        var go = new GameObject("Bullet");
        try
        {
            go.layer = BulletLayerIndex;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = star;
            renderer.sortingLayerName = PlayerSortingLayer;   // Fatih'le birlikte, her şeyin önünde
            renderer.sortingOrder = -1;                       // ama onun bir adım arkasında

            // Part 5.1: yerçekimi olmayan Dynamic gövde; fizik onu duvarda durdursun
            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f;                                            // dümdüz uçar
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;  // hızlı: ince duvarı atlamasın
            var circle = go.AddComponent<CircleCollider2D>();
            circle.radius = 0.2f;   // yıldızın göbeği, ışınların ucu değil

            // Part 5.2: Bullet script'i (Bullet Speed 20)
            var bullet = new SerializedObject(go.AddComponent<Bullet>());
            bullet.FindProperty("bulletSpeed").floatValue = 20f;
            bullet.ApplyModifiedPropertiesWithoutUndo();
            return PrefabUtility.SaveAsPrefabAsset(go, BulletPrefabPath);
        }
        finally
        {
            Object.DestroyImmediate(go);   // sahnede örnek kalmasın
        }
    }
}
