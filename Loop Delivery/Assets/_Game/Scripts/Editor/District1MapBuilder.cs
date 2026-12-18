using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

/// <summary>
/// Builds a district map prefab from its Data/World/District*Layout.txt and places it in the open scene.
/// District 1 (Fountain Square) and District 2 (Canal Docks) sit side by side in Main.unity; each layout's
/// @ORIGIN puts it in the shared world and the camera bounds cover every district in the scene.
/// </summary>
public static class District1MapBuilder
{
    private sealed class District
    {
        public string Label;
        public string LayoutPath;
        public string PrefabPath;
        public string RootName;
    }

    private static readonly District FountainSquare = new()
    {
        Label = "District 1", RootName = "District1",
        LayoutPath = "Assets/_Game/Data/World/District1Layout.txt",
        PrefabPath = "Assets/_Game/Prefabs/World/District1.prefab"
    };
    private static readonly District CanalDocks = new()
    {
        Label = "District 2", RootName = "District2",
        LayoutPath = "Assets/_Game/Data/World/District2Layout.txt",
        PrefabPath = "Assets/_Game/Prefabs/World/District2.prefab"
    };
    private static readonly District OldTown = new()
    {
        Label = "District 3", RootName = "District3",
        LayoutPath = "Assets/_Game/Data/World/District3Layout.txt",
        PrefabPath = "Assets/_Game/Prefabs/World/District3.prefab"
    };
    private static readonly District ClockTower = new()
    {
        Label = "District 4", RootName = "District4",
        LayoutPath = "Assets/_Game/Data/World/District4Layout.txt",
        PrefabPath = "Assets/_Game/Prefabs/World/District4.prefab"
    };
    private static readonly District[] AllDistricts = { FountainSquare, CanalDocks, OldTown, ClockTower };

    // The district being built; the sync and overlay tools always work on District 1.
    private static District current = FountainSquare;
    private static string LayoutPath => current.LayoutPath;
    private static string PrefabPath => current.PrefabPath;
    private static string RootName => current.RootName;
    private static string Label => current.Label;

    private const string TileFolder = "Assets/_Game/Tiles/District1";   // tiles are shared by all districts
    private const string ArtPrefabFolder = "Assets/_Game/Prefabs/Art/FigmaImports";
    private static readonly string[] SpriteSheetFolders =
    {
        "Assets/_Game/Sprites/FigmaImports", "Assets/_Game/Sprites/Props", "Assets/_Game/Sprites/Props/FountainSquare",
        "Assets/_Game/Sprites/Props/CanalDocks", "Assets/_Game/Sprites/Props/OldTown",
        "Assets/_Game/Sprites/Props/ClockTower", "Assets/_Game/Sprites/Tiles"
    };
    private const string TownSheet = "Assets/_Game/Sprites/Tiles/TownGround_16x16.png";
    private const string RoadMarkingSprites = "Assets/_Game/Sprites/Tiles/RoadMarkings";
    private const string CanalSheet = "Assets/_Game/Sprites/Tiles/MuddyCanal_16x16.png";
    private const string BridgeSheet = "Assets/_Game/Sprites/Tiles/CanalBridge_16x16.png";
    private const string MainScenePath = "Assets/_Game/Scenes/Main.unity";
    private const string CourierPrefabName = "Player_Figma_Courier";

    private const int GroundOrder = -30;
    private const int BridgeOrder = -25;
    private const int DecalOrder = -15;
    private const int ArtOrder = 0;
    private const float CameraSize = 8f;

    [MenuItem("Tools/Loop Delivery/Build District 1 Map")]
    public static void BuildAndPlace() => BuildAndPlace(FountainSquare);

    [MenuItem("Tools/Loop Delivery/Build District 2 Map")]
    public static void BuildAndPlaceDistrict2() => BuildAndPlace(CanalDocks);

    [MenuItem("Tools/Loop Delivery/Build District 3 Map")]
    public static void BuildAndPlaceDistrict3() => BuildAndPlace(OldTown);

    [MenuItem("Tools/Loop Delivery/Build District 4 Map")]
    public static void BuildAndPlaceDistrict4() => BuildAndPlace(ClockTower);

    [MenuItem("Tools/Loop Delivery/Build All District Maps")]
    public static void BuildAndPlaceAll()
    {
        foreach (District district in AllDistricts)
            BuildAndPlace(district);
    }

    [MenuItem("Tools/Loop Delivery/Rebuild District 1 Prefab Only")]
    public static void BuildPrefabOnly() => Using(FountainSquare, () => BuildPrefab());

    private static void BuildAndPlace(District district) => Using(district, () =>
    {
        GameObject prefab = BuildPrefab();
        if (prefab != null)
            PlaceInScene(SceneManager.GetActiveScene(), prefab);
    });

    private static void Using(District district, Action action)
    {
        District previous = current;
        current = district;
        try { action(); }
        finally { current = previous; }
    }

    [MenuItem("Tools/Loop Delivery/Useful Scripts/Sync Collisions to District1Layout.txt")]
    public static void SyncCollisionsToLayout()
    {
        if (!File.Exists(LayoutPath))
        {
            Debug.LogError($"{Label} map: layout not found at {LayoutPath}.");
            return;
        }

        GameObject loadedPrefab = null;
        try
        {
            Tilemap collision = FindCollisionTilemap(out loadedPrefab);
            if (collision == null)
            {
                Debug.LogError($"{Label} map: could not find 'Collision' tilemap in open Prefab, active scene, or District1.prefab.");
                return;
            }

            Layout layout = ReadLayout();
            string[] lines = File.ReadAllLines(LayoutPath);
            int gridStart = Array.FindIndex(lines, l => l.Trim() == "GRID");
            if (gridStart < 0)
            {
                Debug.LogError($"{Label} map: GRID section not found in District1Layout.txt.");
                return;
            }

            int added = 0;
            int removed = 0;
            int rowIndex = 0;
            for (int i = gridStart + 1; i < lines.Length && rowIndex < layout.Height; i++)
            {
                if (lines[i].TrimEnd('\r').Length == 0)
                    continue;

                int y = layout.Height - 1 - rowIndex;
                char[] chars = lines[i].TrimEnd('\r').ToCharArray();
                for (int x = 0; x < chars.Length && x < layout.Width; x++)
                {
                    char c = chars[x];
                    if (c is '#' or 'w' or 'b' or 'B')
                        continue;

                    bool hasCollider = collision.HasTile(new Vector3Int(x, y, 0));
                    if (hasCollider && c != 'x')
                    {
                        chars[x] = 'x';
                        added++;
                    }
                    else if (!hasCollider && c == 'x')
                    {
                        chars[x] = GroundUnderSolid(layout, x, y);
                        removed++;
                    }
                }

                lines[i] = new string(chars);
                rowIndex++;
            }

            File.WriteAllLines(LayoutPath, lines);
            AssetDatabase.ImportAsset(LayoutPath);
            Debug.Log($"{Label} map: synced collisions to {LayoutPath} (+{added} solid, -{removed} cleared).");
        }
        finally
        {
            if (loadedPrefab != null)
                PrefabUtility.UnloadPrefabContents(loadedPrefab);
        }
    }

    [MenuItem("Tools/Loop Delivery/Useful Scripts/Toggle Collision Overlay Visibility")]
    public static void ToggleCollisionOverlay()
    {
        Tilemap collision = FindCollisionTilemap(out GameObject loadedPrefab);
        if (loadedPrefab != null)
        {
            PrefabUtility.UnloadPrefabContents(loadedPrefab);
            Debug.LogWarning($"{Label} map: open Main.unity or District1.prefab in Prefab Mode to toggle collision visibility.");
            return;
        }
        if (collision == null)
        {
            Debug.LogWarning($"{Label} map: no 'District1/Collision' tilemap found in the active scene or Prefab Mode.");
            return;
        }

        var renderer = collision.GetComponent<TilemapRenderer>();
        if (renderer == null) return;

        Undo.RecordObject(renderer, "Toggle District 1 Collision Visibility");
        renderer.enabled = !renderer.enabled;
        renderer.sortingOrder = renderer.enabled ? 50 : 0;
        EditorUtility.SetDirty(renderer);
        SceneView.RepaintAll();
        Debug.Log($"District 1 collision overlay: {(renderer.enabled ? "VISIBLE (turn off before playing/saving)" : "HIDDEN")}.");
    }

    private static Tilemap FindCollisionTilemap(out GameObject loadedPrefab)
    {
        loadedPrefab = null;

        PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
        if (stage != null && stage.assetPath == PrefabPath && stage.prefabContentsRoot != null)
        {
            Transform t = stage.prefabContentsRoot.transform.Find("Collision");
            if (t != null && t.TryGetComponent(out Tilemap stageMap))
                return stageMap;
        }

        Scene activeScene = SceneManager.GetActiveScene();
        if (activeScene.IsValid())
        {
            foreach (GameObject root in activeScene.GetRootGameObjects())
            {
                Transform candidate = root.name == RootName ? root.transform : root.transform.Find(RootName);
                if (candidate == null) continue;
                Transform t = candidate.Find("Collision");
                if (t != null && t.TryGetComponent(out Tilemap sceneMap))
                    return sceneMap;
            }
        }

        if (File.Exists(PrefabPath))
        {
            loadedPrefab = PrefabUtility.LoadPrefabContents(PrefabPath);
            Transform t = loadedPrefab.transform.Find("Collision");
            if (t != null && t.TryGetComponent(out Tilemap prefabMap))
                return prefabMap;
        }

        return null;
    }

    /// <summary>Batch-mode entry: rebuilds every district prefab and places them in Main.unity.</summary>
    public static void BuildForMainScene()
    {
        Scene scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
        foreach (District district in AllDistricts)
            Using(district, () =>
            {
                GameObject prefab = BuildPrefab();
                if (prefab == null)
                    throw new Exception($"{Label} prefab was not built.");
                PlaceInScene(scene, prefab);
            });
        EditorSceneManager.SaveScene(scene);
    }

    // ------------------------------------------------------------------ layout

    private sealed class Layout
    {
        public int Width;
        public int Height;
        public char[,] Cells;
        public Vector2 Origin;
        public readonly List<(string name, Vector2 cell, float scale)> Prefabs = new();
        public readonly List<(string sheet, string sprite, Vector2 cell, float scale, bool decal, int order)> Sprites = new();
        public readonly List<(string name, Vector2Int cell)> Markers = new();
        public readonly List<(string name, RectInt rect)> Zones = new();

        public char At(int x, int y) =>
            x < 0 || y < 0 || x >= Width || y >= Height ? '\0' : Cells[x, y];
    }

    private static Layout ReadLayout()
    {
        string[] lines = File.ReadAllLines(LayoutPath);
        var layout = new Layout();
        var rows = new List<string>();
        bool inGrid = false;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].TrimEnd('\r');
            if (inGrid)
            {
                if (line.Length > 0)
                    rows.Add(line);
                continue;
            }

            string trimmed = line.Trim();
            if (trimmed.Length == 0 || trimmed.StartsWith("#"))
                continue;
            if (trimmed == "GRID")
            {
                inGrid = true;
                continue;
            }

            string[] p = trimmed.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            try
            {
                switch (p[0])
                {
                    case "@ORIGIN":
                        layout.Origin = new Vector2(F(p[1]), F(p[2]));
                        break;
                    case "@PREFAB":
                        layout.Prefabs.Add((p[1], Point(p, 2), p.Length > 4 ? F(p[4]) : 1f));
                        break;
                    case "@SPRITE":
                    case "@DECAL":
                        layout.Sprites.Add((p[1], p[2], Point(p, 3), p.Length > 5 ? F(p[5]) : 1f, p[0] == "@DECAL",
                            p.Length > 6 ? I(p[6]) : 0));
                        break;
                    case "@MARKER":
                        // marker names may contain spaces: the last two fields are the cell
                        layout.Markers.Add((string.Join(" ", p.Skip(1).Take(p.Length - 3)), Cell(p, p.Length - 2)));
                        break;
                    case "@ZONE":
                        layout.Zones.Add((p[1], new RectInt(I(p[2]), I(p[3]), I(p[4]), I(p[5]))));
                        break;
                    default:
                        Debug.LogWarning($"District1Layout line {i + 1}: unknown command '{p[0]}'.");
                        break;
                }
            }
            catch (Exception e) when (e is IndexOutOfRangeException or FormatException)
            {
                Debug.LogError($"District1Layout line {i + 1}: could not read '{trimmed}'.");
            }
        }

        layout.Height = rows.Count;
        layout.Width = rows.Count == 0 ? 0 : rows.Max(r => r.Length);
        layout.Cells = new char[layout.Width, layout.Height];
        for (int row = 0; row < rows.Count; row++)
        {
            int y = layout.Height - 1 - row;
            for (int x = 0; x < layout.Width; x++)
                layout.Cells[x, y] = x < rows[row].Length ? rows[row][x] : '.';
        }
        return layout;

        static int I(string s) => int.Parse(s, CultureInfo.InvariantCulture);
        static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);
        static Vector2Int Cell(string[] p, int i) => new(I(p[i]), I(p[i + 1]));
        static Vector2 Point(string[] p, int i) => new(F(p[i]), F(p[i + 1]));
    }

    // ------------------------------------------------------------------ tiles

    private sealed class TileSet
    {
        private readonly Dictionary<string, Sprite> _sprites = new();
        private readonly Dictionary<string, Tile> _tiles = new();

        public TileSet(params string[] sheets)
        {
            foreach (string sheet in sheets)
                foreach (Sprite s in AssetDatabase.LoadAllAssetsAtPath(sheet).OfType<Sprite>())
                    _sprites[s.name] = s;
        }

        public Tile Get(string spriteName, Tile.ColliderType collider = Tile.ColliderType.None)
        {
            if (_tiles.TryGetValue(spriteName, out Tile tile))
                return tile;
            if (!_sprites.TryGetValue(spriteName, out Sprite sprite))
            {
                Debug.LogError($"{Label} map: sprite '{spriteName}' not found.");
                return null;
            }

            string path = $"{TileFolder}/{spriteName}.asset";
            tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<Tile>();
                AssetDatabase.CreateAsset(tile, path);
            }
            tile.sprite = sprite;
            tile.colliderType = collider;
            EditorUtility.SetDirty(tile);
            _tiles[spriteName] = tile;
            return tile;
        }
    }

    private static bool IsWater(char c) => c is 'w' or 'B';
    private static bool IsCanal(char c) => c is 'w' or 'B' or 'm' or 'M' or 'b';

    /// <summary>Neighbour for canal edges; the map border and hedges count as more of the same.</summary>
    private static char CanalNeighbour(Layout l, int x, int y, char self)
    {
        char c = l.At(x, y);
        return c is '\0' or '#' ? self : c;
    }

    private static string GroundSprite(Layout l, int x, int y)
    {
        char c = l.At(x, y);
        if (c == 'x')
            c = GroundUnderSolid(l, x, y);

        // The canal edge sprites _0.._6 are animation frames of one piece; use the first frame everywhere.
        const int vertical = 0;
        const int horizontal = 0;

        switch (c)
        {
            case '_': return "Town_Pavement";
            case 'P': return "Town_Plaza";
            case '=': return "Town_Asphalt";
            case '-': return "Town_Asphalt_DashH";
            case '|': return "Town_Asphalt_DashV";
            case '+': return "Town_Road_Cross";
            case '>': return "Town_Road_T_East";
            case 'v': return "Town_Road_T_South";
            case 'L': return "Town_Road_Turn_NE";
            case 'J': return "Town_Road_Turn_NW";
            case 'p': return "Town_Plaza_DashH";
            case '#': return "Town_Hedge";
            case 'w':
            case 'B':
                if (!IsWater(CanalNeighbour(l, x - 1, y, c))) return $"MuddyCanal_V_Shore_L_{vertical}";
                if (!IsWater(CanalNeighbour(l, x + 1, y, c))) return $"MuddyCanal_V_Shore_R_{vertical}";
                if (!IsWater(CanalNeighbour(l, x, y + 1, c))) return $"MuddyCanal_H_Shore_T_{horizontal}";
                if (!IsWater(CanalNeighbour(l, x, y - 1, c))) return $"MuddyCanal_H_Shore_B_{horizontal}";
                return "MuddyCanal_Water";
            case 'm':
            case 'M':
            case 'b':
                if (!IsCanal(CanalNeighbour(l, x - 1, y, c))) return $"MuddyCanal_V_GrassEdge_L_{vertical}";
                if (!IsCanal(CanalNeighbour(l, x + 1, y, c))) return $"MuddyCanal_V_GrassEdge_R_{vertical}";
                if (!IsCanal(CanalNeighbour(l, x, y + 1, c))) return $"MuddyCanal_H_GrassEdge_T_{horizontal}";
                if (!IsCanal(CanalNeighbour(l, x, y - 1, c))) return $"MuddyCanal_H_GrassEdge_B_{horizontal}";
                return "MuddyCanal_Mud";
            default:
                return ((x * 73856093) ^ (y * 19349663)) % 4 == 0 ? "MuddyCanal_Grass_B" : "MuddyCanal_Grass_A";
        }
    }

    /// <summary>
    /// What lies under a solid 'x' cell: the ground found both below and above it if they agree, otherwise the
    /// ground most often found first when looking below, above, left and right. Ties go to pavement, then
    /// grass, so a building edge beside a road does not turn to asphalt.
    /// </summary>
    private static char GroundUnderSolid(Layout l, int x, int y)
    {
        var votes = new Dictionary<char, int>();
        var found = new char[4];
        Vector2Int[] dirs = { Vector2Int.down, Vector2Int.up, Vector2Int.left, Vector2Int.right };
        for (int i = 0; i < dirs.Length; i++)
        {
            for (Vector2Int p = new Vector2Int(x, y) + dirs[i]; l.At(p.x, p.y) != '\0'; p += dirs[i])
            {
                char c = l.At(p.x, p.y);
                if (c == 'x')
                    continue;
                c = c switch
                {
                    '#' => '_',
                    '-' or '|' or '+' or '>' or 'v' or 'L' or 'J' => '=',
                    'p' => 'P',
                    _ => c
                };
                found[i] = c;
                votes[c] = votes.TryGetValue(c, out int n) ? n + 1 : 1;
                break;
            }
        }
        // a solid row lying across a road or path (a fence, a barrier) keeps the ground running under it
        if (found[0] != '\0' && found[0] == found[1])
            return found[0];
        char best = '_';
        int bestVotes = 0;
        foreach (char c in new[] { '_', '.' }.Concat(votes.Keys))
        {
            if (votes.TryGetValue(c, out int n) && n > bestVotes)
            {
                best = c;
                bestVotes = n;
            }
        }
        return best;
    }

    // ------------------------------------------------------------------ bridges

    private enum BridgeRow { None, RailBack, Deck, RailFront, Edge }

    private sealed class BridgeCell
    {
        public BridgeRow Row;
        public string Sprite;
    }

    private static Dictionary<Vector2Int, BridgeCell> LayOutBridges(Layout l)
    {
        var result = new Dictionary<Vector2Int, BridgeCell>();
        var seen = new HashSet<Vector2Int>();

        for (int y = 0; y < l.Height; y++)
        for (int x = 0; x < l.Width; x++)
        {
            var start = new Vector2Int(x, y);
            if (l.At(x, y) is not ('b' or 'B') || !seen.Add(start))
                continue;

            // flood fill one bridge and take its bounding box
            var stack = new Stack<Vector2Int>();
            stack.Push(start);
            var min = start;
            var max = start;
            while (stack.Count > 0)
            {
                Vector2Int p = stack.Pop();
                min = Vector2Int.Min(min, p);
                max = Vector2Int.Max(max, p);
                foreach (Vector2Int d in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                {
                    Vector2Int n = p + d;
                    if (l.At(n.x, n.y) is 'b' or 'B' && seen.Add(n))
                        stack.Push(n);
                }
            }

            int midColumn = (min.x + max.x) / 2;
            for (int by = min.y; by <= max.y; by++)
            for (int bx = min.x; bx <= max.x; bx++)
            {
                BridgeRow row = by == max.y ? BridgeRow.RailBack
                    : by == min.y ? BridgeRow.Edge
                    : by == min.y + 1 ? BridgeRow.RailFront
                    : BridgeRow.Deck;
                string column = bx == min.x ? "L" : bx == max.x ? "R" : (bx - min.x) % 2 == 1 ? "A" : "B";
                bool water = IsWater(l.At(bx, by));

                string sprite = row switch
                {
                    BridgeRow.RailBack => $"Bridge_RailBack_{column}",
                    BridgeRow.RailFront => $"Bridge_RailFront_{column}",
                    BridgeRow.Deck => $"Bridge_Deck_{column}",
                    // Edge tiles are transparent below the planks, so the canal shows through.
                    // Posts stand in the water next to each shore and in the middle.
                    _ when water && (!IsWater(l.At(bx - 1, by)) || !IsWater(l.At(bx + 1, by)) || bx == midColumn)
                        => $"Bridge_Edge_Post_{(column == "B" ? "B" : "A")}",
                    _ => $"Bridge_Edge_{column}",
                };
                result[new Vector2Int(bx, by)] = new BridgeCell { Row = row, Sprite = sprite };
            }
        }
        return result;
    }

    private static bool IsSolid(Layout l, int x, int y, Dictionary<Vector2Int, BridgeCell> bridges)
    {
        char c = l.At(x, y);
        if (c is '#' or 'x' or 'w')
            return true;
        if (bridges.TryGetValue(new Vector2Int(x, y), out BridgeCell b))
            return b.Row is BridgeRow.RailBack or BridgeRow.RailFront || (b.Row == BridgeRow.Edge && IsWater(c));
        return false;
    }

    // ------------------------------------------------------------------ prefab

    private static GameObject BuildPrefab()
    {
        if (!File.Exists(LayoutPath))
        {
            Debug.LogError($"{Label} map: layout not found at {LayoutPath}.");
            return null;
        }

        Layout layout = ReadLayout();
        EnsureFolder(TileFolder);
        EnsureFolder(Path.GetDirectoryName(PrefabPath)!.Replace('\\', '/'));

        var roadSprites = AssetDatabase.FindAssets("t:Texture2D", new[] { RoadMarkingSprites })
            .Select(AssetDatabase.GUIDToAssetPath);
        var tiles = new TileSet(new[] { TownSheet, CanalSheet, BridgeSheet }.Concat(roadSprites).ToArray());
        Dictionary<Vector2Int, BridgeCell> bridges = LayOutBridges(layout);

        var root = new GameObject(RootName);
        root.transform.position = layout.Origin;
        root.AddComponent<Grid>();

        Tilemap ground = CreateTilemap(root, "Ground", GroundOrder);
        Tilemap bridge = CreateTilemap(root, "Bridges", BridgeOrder);
        Tilemap collision = CreateTilemap(root, "Collision", 0);
        collision.GetComponent<TilemapRenderer>().enabled = false;
        var body = collision.gameObject.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Static;
        var tilemapCollider = collision.gameObject.AddComponent<TilemapCollider2D>();
        tilemapCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
        collision.gameObject.AddComponent<CompositeCollider2D>().geometryType = CompositeCollider2D.GeometryType.Polygons;
        Tile solid = tiles.Get("Town_Collision", Tile.ColliderType.Grid);

        for (int y = 0; y < layout.Height; y++)
        for (int x = 0; x < layout.Width; x++)
        {
            var cell = new Vector3Int(x, y, 0);
            ground.SetTile(cell, tiles.Get(GroundSprite(layout, x, y)));
            if (bridges.TryGetValue(new Vector2Int(x, y), out BridgeCell b))
                bridge.SetTile(cell, tiles.Get(b.Sprite));
            if (IsSolid(layout, x, y, bridges))
                collision.SetTile(cell, solid);
        }

        Transform buildings = Child(root, "Buildings");
        foreach ((string name, Vector2 cell, float scale) in layout.Prefabs)
        {
            var art = AssetDatabase.LoadAssetAtPath<GameObject>($"{ArtPrefabFolder}/{name}.prefab");
            if (art == null)
            {
                Debug.LogError($"{Label} map: prefab '{name}' not found in {ArtPrefabFolder}.");
                continue;
            }
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(art, buildings);
            PlaceBottomLeft(instance, cell, scale);
        }

        Transform props = Child(root, "Props");
        var sheets = new Dictionary<string, Dictionary<string, Sprite>>();
        foreach ((string sheet, string spriteName, Vector2 cell, float scale, bool decal, int order) in layout.Sprites)
        {
            if (!sheets.TryGetValue(sheet, out Dictionary<string, Sprite> sprites))
            {
                sprites = SpriteSheetFolders
                    .SelectMany(folder => AssetDatabase.LoadAllAssetsAtPath($"{folder}/{sheet}.png"))
                    .OfType<Sprite>()
                    .GroupBy(s => s.name)
                    .ToDictionary(g => g.Key, g => g.First());
                sheets[sheet] = sprites;
            }
            if (!sprites.TryGetValue(spriteName, out Sprite sprite))
            {
                Debug.LogError($"{Label} map: sprite '{spriteName}' not found in {sheet}.");
                continue;
            }
            var go = new GameObject(spriteName);
            go.transform.SetParent(props, false);
            go.AddComponent<SpriteRenderer>().sprite = sprite;
            PlaceBottomLeft(go, cell, scale);
            // decals lie flat under everything; a positive order puts facade details (awnings, hanging
            // flowers) over the building they hang on, which would otherwise draw in front of them
            go.GetComponent<SpriteRenderer>().sortingOrder = (decal ? DecalOrder : ArtOrder) + order;
        }

        Transform markers = Child(root, "Markers");
        foreach ((string name, Vector2Int cell) in layout.Markers)
        {
            var go = new GameObject(name);
            go.transform.SetParent(markers, false);
            go.transform.localPosition = new Vector3(cell.x + 0.5f, cell.y + 0.5f, 0f);
        }

        Transform zones = Child(root, "Zones");
        foreach ((string name, RectInt rect) in layout.Zones)
        {
            var go = new GameObject(name);
            go.transform.SetParent(zones, false);
            go.transform.localPosition = new Vector3(rect.center.x, rect.center.y, 0f);
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(rect.width, rect.height);
            if (name.StartsWith("CameraLook"))
                go.AddComponent<CameraLookZone>();
        }

        AssetDatabase.SaveAssets();
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);
        Debug.Log($"{Label} map: built {layout.Width}x{layout.Height} cells into {PrefabPath}.");
        return prefab;
    }

    private static Tilemap CreateTilemap(GameObject root, string name, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root.transform, false);
        var map = go.AddComponent<Tilemap>();
        go.AddComponent<TilemapRenderer>().sortingOrder = order;
        return map;
    }

    private static Transform Child(GameObject root, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root.transform, false);
        return go.transform;
    }

    /// <summary>Scales the object, then puts its sprite's bottom-left corner on the cell's bottom-left corner.</summary>
    private static void PlaceBottomLeft(GameObject go, Vector2 cell, float scale)
    {
        go.transform.localScale = new Vector3(scale, scale, 1f);
        var renderer = go.GetComponentInChildren<SpriteRenderer>();
        Vector3 offset = Vector3.zero;
        if (renderer != null && renderer.sprite != null)
        {
            renderer.sortingOrder = ArtOrder;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            Bounds b = renderer.sprite.bounds;
            offset = (-b.min + (go.transform.position - renderer.transform.position)) * scale;
        }
        go.transform.localPosition = new Vector3(cell.x + offset.x, cell.y + offset.y, 0f);
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;
        string parent = Path.GetDirectoryName(path)!.Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    // ------------------------------------------------------------------ scene

    private static void PlaceInScene(Scene scene, GameObject prefab)
    {
        GameObject[] roots = scene.GetRootGameObjects();
        GameObject map = roots.FirstOrDefault(go => PrefabUtility.GetCorrespondingObjectFromSource(go) == prefab);
        if (map == null)
        {
            map = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            Undo.RegisterCreatedObjectUndo(map, $"Place {Label}");
        }

        // Move scene objects that share a marker's name onto that marker.
        Transform markers = map.transform.Find("Markers");
        // (never another district's own markers, which share names like "Player")
        var candidates = roots.Where(r => r != map && AllDistricts.All(d => d.RootName != r.name))
            .SelectMany(r => r.GetComponentsInChildren<Transform>(true))
            .ToList();
        Transform player = null;
        foreach (Transform marker in markers)
        {
            Transform target = candidates.FirstOrDefault(t => t.name == marker.name);
            if (target == null)
                continue;
            Undo.RecordObject(target, $"Move to {Label} marker");
            target.position = new Vector3(marker.position.x, marker.position.y, target.position.z);
            if (marker.name == "Player")
                player = target;
        }

        // No player in the scene (e.g. a sandbox): drop in the Figma courier at the spawn marker.
        Transform spawn = markers.Find("Player");
        if (player == null && spawn != null)
        {
            player = candidates.FirstOrDefault(t => t.name == CourierPrefabName);
            if (player == null)
            {
                var courier = AssetDatabase.LoadAssetAtPath<GameObject>($"{ArtPrefabFolder}/{CourierPrefabName}.prefab");
                if (courier != null)
                {
                    var instance = (GameObject)PrefabUtility.InstantiatePrefab(courier, scene);
                    Undo.RegisterCreatedObjectUndo(instance, "Add courier");
                    player = instance.transform;
                }
            }
            if (player != null)
            {
                Undo.RecordObject(player, $"Move to {Label} marker");
                player.position = new Vector3(spawn.position.x, spawn.position.y, player.position.z);
            }
        }

        Camera camera = roots.SelectMany(r => r.GetComponentsInChildren<Camera>(true))
            .FirstOrDefault(c => c.CompareTag("MainCamera"));
        CameraFollow2D existingFollow = camera != null ? camera.GetComponent<CameraFollow2D>() : null;
        if (camera != null && player == null && existingFollow != null)
        {
            // A district without a spawn (District 2): keep the camera's target, grow its bounds.
            Undo.RecordObject(existingFollow, $"Set up {Label} camera");
            var target = new SerializedObject(existingFollow).FindProperty("target").objectReferenceValue as Transform;
            existingFollow.Configure(target, AllMapBounds(scene));
            EditorUtility.SetDirty(existingFollow);
        }
        else if (camera != null && player != null)
        {
            Undo.RecordObject(camera, $"Set up {Label} camera");
            camera.orthographicSize = CameraSize;
            var follow = camera.GetComponent<CameraFollow2D>();
            if (follow == null)
                follow = Undo.AddComponent<CameraFollow2D>(camera.gameObject);
            Undo.RecordObject(follow, $"Set up {Label} camera");
            follow.Configure(player, AllMapBounds(scene));
            Undo.RecordObject(camera.transform, $"Set up {Label} camera");
            camera.transform.position = new Vector3(player.position.x, player.position.y, camera.transform.position.z);
            EditorUtility.SetDirty(follow);
        }

        EditorSceneManager.MarkSceneDirty(scene);
    }

    /// <summary>The rectangle around every district map placed in the scene.</summary>
    private static Rect AllMapBounds(Scene scene)
    {
        Rect? all = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (AllDistricts.All(d => d.RootName != root.name) || root.transform.Find("Ground") == null)
                continue;
            Rect r = MapBounds(root);
            all = all == null ? r : Rect.MinMaxRect(Mathf.Min(all.Value.xMin, r.xMin), Mathf.Min(all.Value.yMin, r.yMin),
                Mathf.Max(all.Value.xMax, r.xMax), Mathf.Max(all.Value.yMax, r.yMax));
        }
        return all ?? Rect.zero;
    }

    private static Rect MapBounds(GameObject map)
    {
        var ground = map.transform.Find("Ground").GetComponent<Tilemap>();
        ground.CompressBounds();
        BoundsInt cells = ground.cellBounds;
        Vector3 min = ground.CellToWorld(cells.min);
        Vector3 max = ground.CellToWorld(cells.max);
        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }
}
