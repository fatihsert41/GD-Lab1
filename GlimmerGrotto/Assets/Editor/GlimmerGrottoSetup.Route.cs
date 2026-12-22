using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// ------------------------------------------------------------------
// Glimmer Grotto - Level1'in rotası
// Menü: Glimmer Grotto > Level1 rotasını kur   (önce menüdeki 1-6. adımlar çalışmış olmalı)
//   Level1'in karolarını aşağıdaki haritadan yeniden boyar, Fatih'i başlangıca, Gloop'u
//   orta kata koyar. Kameralar, prefab'lar ve ayarlar değişmez.
//   Rota: alt kat sağa -> merdiven -> orta kat sola -> mantarlar -> üst kat sağa -> bitiş.
// Dikkat: menüdeki 1-6. adımlardan biri sonradan çalıştırılırsa eski harita geri gelir.
// ------------------------------------------------------------------
public static partial class GlimmerGrottoSetup
{
    // '#' kaya, 'w' su, 'H' merdiven, 'M' mantar, '^' diken, 'P' Fatih, 'G' Gloop, '.' boş.
    // 48 x 27 karo: eski haritayla aynı alan, bu yüzden kamera sınırı da aynı kalır.
    // Ölçüler: Fatih yaklaşık 3,9 karo yükseğe ve 6 karo uzağa zıplar; boşluklar en çok 4 karo.
    static readonly string[] RouteMap =
    {
        "################################################",   // y = 18
        "################################################",   // y = 17
        "####.....###................###........##.....##",   // y = 16
        "#.............................................##",   // y = 15
        "#.............................................##",   // y = 14
        "#.............................................##",   // y = 13
        "#....................####.....................##",   // y = 12
        "#....................####.......###...........##",   // y = 11
        "#......#######....###########........###########",   // y = 10
        "#......#######....###########........###########",   // y = 9
        "#.............................................##",   // y = 8
        "#.............................................##",   // y = 7
        "#.............................................##",   // y = 6
        "#.............................................##",   // y = 5
        "#.........^^..............G...................##",   // y = 4
        "###MMM############...############...########H.##",   // y = 3
        "##################...############...########H.##",   // y = 2
        "#..####......##..............###........##..H.##",   // y = 1
        "#...........................................H.##",   // y = 0
        "#...........................................H.##",   // y = -1
        "#...........................................H.##",   // y = -2
        "#..............####.................###.....H.##",   // y = -3
        "#..P...........####....^^.........#####.....H.##",   // y = -4
        "########...##################....###############",   // y = -5
        "########www##################wwww###############",   // y = -6
        "########www##################wwww###############",   // y = -7
        "################################################",   // y = -8
    };

    [MenuItem("Glimmer Grotto/Level1 rotasını kur", true)]
    static bool CanBuildRoute() => !EditorApplication.isPlayingOrWillChangePlaymode;  // Play modunda menü gri

    [MenuItem("Glimmer Grotto/Level1 rotasını kur")]
    public static void BuildRoute()
    {
        if (!EditorUtility.DisplayDialog("Glimmer Grotto",
                "Level1'in karoları yeni rotayla değişecek. Level1'de elle boyadığın karolar silinir.", "Kur", "Vazgeç") ||
            !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        Scene scene = EditorSceneManager.OpenScene(LevelScene, OpenSceneMode.Single);
        string[] names = { "Platforms", "Water", ClimbingName, BouncingName, HazardsName };
        Tilemap[] maps = names.Select(n => Find(scene, n)).Select(g => g != null ? g.GetComponent<Tilemap>() : null).ToArray();
        GameObject player = Find(scene, PlayerName);
        GameObject gloop = Find(scene, EnemyName);

        TileBase rock = AssetDatabase.LoadAssetAtPath<TileBase>(RuleTilePath);
        TileBase waterTop = RouteTile(Terrain + "_29"), waterDeep = RouteTile(Terrain + "_28");
        TileBase ladder = RouteTile(LadderSheet), mushroom = RouteTile(MushroomSheet), spikes = RouteTile(SpikesSheet);
        TileBase[] tiles = { rock, waterTop, waterDeep, ladder, mushroom, spikes };
        if (maps.Any(m => m == null) || tiles.Any(t => t == null) || player == null || gloop == null)
        {
            EditorUtility.DisplayDialog("Glimmer Grotto",
                "Sahnede ya da Assets/Tiles'ta beklenen parçalar eksik. Önce menüdeki 1-6. adımları çalıştır.", "Tamam");
            return;
        }

        foreach (Tilemap map in maps)
        {
            map.ClearAllTiles();
        }
        int height = RouteMap.Length, width = RouteMap[0].Length;
        // Kenardaki karolar EdgePadding kadar dışarı uzar; rule tile sınırda çimen çizmesin.
        for (int row = -EdgePadding; row < height + EdgePadding; row++)
        {
            for (int col = -EdgePadding; col < width + EdgePadding; col++)
            {
                int r = Mathf.Clamp(row, 0, height - 1), c = Mathf.Clamp(col, 0, width - 1);
                var cell = new Vector3Int(LevelLeft + col, LevelBottom + (height - 1 - row), 0);
                switch (RouteMap[r][c])
                {
                    case '#': maps[0].SetTile(cell, rock); break;
                    case 'w': maps[1].SetTile(cell, RouteMap[r - 1][c] == 'w' ? waterDeep : waterTop); break;
                    case 'H': maps[2].SetTile(cell, ladder); break;
                    case 'M': maps[3].SetTile(cell, mushroom); break;
                    case '^': maps[4].SetTile(cell, spikes); break;
                    case 'P': player.transform.position = new Vector3(cell.x + 0.5f, cell.y + 0.5f, 0f); break;
                    case 'G': gloop.transform.position = new Vector3(cell.x + 0.5f, cell.y + 0.485f, 0f); break;
                }
            }
        }
        foreach (Tilemap map in maps)
        {
            map.RefreshAllTiles();
            RebuildTilemapColliders(map.gameObject);   // silinen karo görünmez zemin olarak kalmasın
        }

        MarkAllDirty(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        if (EditorSceneManager.SaveScene(scene))
        {
            EditorUtility.DisplayDialog("Glimmer Grotto",
                "Level1 rotası kuruldu.\n\nAlt katta sağa git, merdivenden çık, orta katta sola git, " +
                "mantarlarda iki kez zıpla, üst katta sağa git.", "Tamam");
        }
    }

    static Tile RouteTile(string name) => AssetDatabase.LoadAssetAtPath<Tile>(TilesFolder + "/" + name + ".asset");
}
