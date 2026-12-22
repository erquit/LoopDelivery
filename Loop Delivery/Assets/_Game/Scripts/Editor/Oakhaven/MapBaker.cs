using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace Oakhaven.EditorTools
{
    /// <summary>Builds a map from the live hierarchy. Never restores the original street layout.</summary>
    public static class MapBaker
    {
        private const string Root = "Assets/_Game/Sprites/Oakhaven/";
        private const int Ppu = 16;
        private const int Ink = 0x304d46, Fir = 0x47735c, Leaf = 0x81a66a, Lime = 0xb2c77c,
            Lawn = 0xc4d39a, Wheat = 0xe6b25f, Clay = 0xca5b42, Ivory = 0xfff4ce, Paper = 0xf7e7bd,
            Tan = 0xe4c28a, Umber = 0xa7754e, Sea = 0x92cbd0, Bay = 0x4c909b, Foam = 0xcce3d8, Slate = 0x547480;

        [MenuItem("Tools/Loop Delivery/Refresh map from open scene")]
        private static void RefreshMap()
        {
            var zones = SceneManager.GetActiveScene().GetRootGameObjects()
                .Select(root => root.GetComponent<TownZone>()).Where(zone => zone != null).ToArray();
            if (zones.Length != 1)
            {
                Debug.LogWarning("Open a district or room scene with one TownZone root to refresh its map.");
                return;
            }
            Bake(zones[0]);
            Debug.Log($"Refreshed {zones[0].title} from the active scene. Save the scene to keep your layout.", zones[0].map);
        }

        public static void Bake(TownZone zone)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Exit Play mode before refreshing the map.");
            if (!zone || !zone.map || string.IsNullOrWhiteSpace(zone.id) ||
                zone.id.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || zone.id.Contains('\\'))
                throw new ArgumentException("Expected a zone with a valid district ID and minimap asset.");

            var stops = new List<TownMapStop>();
            Vector2? west = null, east = null;
            foreach (TownPoint point in zone.Points)
            {
                Vector2 position = point.transform.position;
                if (point.id == "BridgeWest") west = position;
                if (point.id == "BridgeEast") east = position;
                if (!point.showOnMap) continue;
                stops.Add(new TownMapStop
                {
                    id = point.id, label = point.label, leadsTo = point.leadsTo,
                    hidden = point.hidden, position = position
                });
            }

            var canvas = new Canvas(zone.bounds);
            canvas.Draw(zone);
            Sprite art = canvas.Save(Root + "Maps/" + zone.id + ".png");
            MinimapDataSO map = zone.map;
            map.worldBounds = zone.bounds;
            map.art = art;
            map.stops = stops.ToArray();
            map.hasBridge = west.HasValue && east.HasValue;
            map.bridgeWest = west.GetValueOrDefault();
            map.bridgeEast = east.GetValueOrDefault();
            EditorUtility.SetDirty(map);
            AssetDatabase.SaveAssetIfDirty(map);
        }

        private sealed class Canvas
        {
            private readonly Dictionary<Texture2D, Color32[]> sources = new();
            private readonly Dictionary<Sprite, Stamp> terrain = new();
            private readonly Dictionary<(Sprite, string), Stamp> icons = new();
            private readonly int width, height;
            private readonly Matrix4x4 projection;
            private readonly Color32[] pixels;

            public Canvas(Rect bounds)
            {
                width = Mathf.RoundToInt(bounds.width * Ppu);
                height = Mathf.RoundToInt(bounds.height * Ppu);
                if (width < 1 || height < 1 || width > 8192 || height > 8192)
                    throw new ArgumentException("Check the zone bounds. Map dimensions must be 1–8192 pixels at 16 PPU.");
                pixels = new Color32[width * height];
                projection = Matrix4x4.Scale(new Vector3(Ppu, Ppu, 1)) * Matrix4x4.Translate(-bounds.min);
            }

            public void Draw(TownZone zone)
            {
                var renderers = zone.GetComponentsInChildren<Renderer>()
                    .Where(r => r.enabled && (r is TilemapRenderer || r is SpriteRenderer))
                    .OrderBy(r => SortingLayer.GetLayerValueFromID(r.sortingLayerID))
                    .ThenBy(r => r.sortingOrder).ThenByDescending(r => r.transform.position.y).ToArray();
                bool room = zone.interior;
                for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    bool seam = room && (y % 16 == 0 || x % 80 == (y / 16 % 2 == 0 ? 24 : 56));
                    pixels[y * width + x] = ColorOf(seam ? 0xecd4a7 : Paper);
                }
                foreach (Renderer renderer in renderers)
                {
                    if (renderer is TilemapRenderer ground) DrawGround(ground.GetComponent<Tilemap>());
                    else DrawPiece((SpriteRenderer)renderer);
                }
            }

            private void DrawGround(Tilemap map)
            {
                Matrix4x4 transform = projection * map.transform.localToWorldMatrix;
                foreach (Vector3Int cell in map.cellBounds.allPositionsWithin)
                {
                    Sprite sprite = map.GetSprite(cell);
                    if (!sprite) continue;
                    if (!terrain.TryGetValue(sprite, out Stamp stamp))
                    {
                        stamp = new Stamp(sprite);
                        stamp.Trace(Source(sprite), true, 0);
                        terrain.Add(sprite, stamp);
                    }
                    Matrix4x4 anchor = Matrix4x4.Translate(map.GetCellCenterLocal(cell));
                    Paint(stamp, transform * anchor * map.GetTransformMatrix(cell));
                }
            }

            private void DrawPiece(SpriteRenderer renderer)
            {
                Sprite sprite = renderer.sprite;
                if (!sprite || renderer.color.a <= 0) return;
                string path = AssetDatabase.GetAssetPath(sprite);
                bool room = path.StartsWith(Root + "Rooms/", StringComparison.Ordinal);
                // A district-wide transparent decal layer has the dimensions of the whole street.
                // Treat only the individual scenery pieces as map symbols.
                if (!room && !path.StartsWith(Root + "Streets/Pieces/", StringComparison.Ordinal) &&
                    path != Root + "Effects/Fountain.png" &&
                    path != Root + "Details/GateClosed.png" && path != Root + "Details/YellowTruck.png") return;

                string name = (room ? sprite.name : renderer.name).ToLowerInvariant();
                if (!icons.TryGetValue((sprite, name), out Stamp icon))
                {
                    icon = new Stamp(sprite);
                    if (!icon.Sketch(name, room, this, sprite)) icon = null;
                    icons.Add((sprite, name), icon);
                }
                if (icon == null) return;
                Vector3 flip = new(renderer.flipX ? -1 : 1, renderer.flipY ? -1 : 1, 1);
                Paint(icon, projection * renderer.transform.localToWorldMatrix * Matrix4x4.Scale(flip));
            }

            // Inverse mapping samples pixel centres, including mirrored and rotated cells.
            private void Paint(Stamp stamp, Matrix4x4 transform)
            {
                Matrix4x4 m = transform * stamp.local;
                float dx = m.m00 * stamp.width, dy = m.m01 * stamp.height;
                float ex = m.m10 * stamp.width, ey = m.m11 * stamp.height;
                int left = Math.Max(0, Mathf.FloorToInt(m.m03 + Math.Min(dx, 0) + Math.Min(dy, 0)));
                int right = Math.Min(width, Mathf.CeilToInt(m.m03 + Math.Max(dx, 0) + Math.Max(dy, 0)));
                int bottom = Math.Max(0, Mathf.FloorToInt(m.m13 + Math.Min(ex, 0) + Math.Min(ey, 0)));
                int top = Math.Min(height, Mathf.CeilToInt(m.m13 + Math.Max(ex, 0) + Math.Max(ey, 0)));
                if (m.determinant == 0) return;
                Matrix4x4 inverse = m.inverse;
                for (int y = bottom; y < top; y++)
                {
                    Vector3 p = inverse.MultiplyPoint3x4(new Vector3(left + .5f, y + .5f));
                    for (int x = left; x < right; x++, p.x += inverse.m00, p.y += inverse.m10)
                    {
                        if (p.x < 0 || p.y < 0 || p.x >= stamp.width || p.y >= stamp.height) continue;
                        Color32 c = stamp.pixels[(int)p.x + (int)p.y * stamp.width];
                        if (c.a != 0) pixels[x + y * width] = c;
                    }
                }
            }

            public Color32[] Source(Sprite sprite)
            {
                Texture2D texture = sprite.texture;
                if (sources.TryGetValue(texture, out var data)) return data;
                if (texture.isReadable) data = texture.GetPixels32();
                else
                {
                    string path = AssetDatabase.GetAssetPath(texture);
                    var copy = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    try
                    {
                        if (!copy.LoadImage(File.ReadAllBytes(path)) || copy.width != texture.width ||
                            copy.height != texture.height)
                            throw new InvalidDataException("Expected full resolution Oakhaven sprite at " + path);
                        data = copy.GetPixels32();
                    }
                    finally { UnityEngine.Object.DestroyImmediate(copy); }
                }
                sources.Add(texture, data);
                return data;
            }

            public Sprite Save(string path)
            {
                // Stable paper grain, independent of dictionary iteration or scene object IDs.
                var random = new System.Random(13);
                for (int i = 0; i < pixels.Length; i++)
                {
                    int n = random.Next(-5, 6);
                    Color32 c = pixels[i];
                    pixels[i] = new Color32((byte)Math.Min(255, c.r + n), (byte)(c.g + n), (byte)(c.b + n), 255);
                }
                var image = new Texture2D(width, height, TextureFormat.RGBA32, false);
                byte[] png;
                try
                {
                    image.SetPixels32(pixels);
                    png = image.EncodeToPNG();
                }
                finally { UnityEngine.Object.DestroyImmediate(image); }

                if (!File.Exists(path) || !File.ReadAllBytes(path).AsSpan().SequenceEqual(png))
                {
                    File.WriteAllBytes(path, png);
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                }
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                if (importer.textureType != TextureImporterType.Sprite ||
                    importer.spriteImportMode != SpriteImportMode.Single || importer.spritePixelsPerUnit != Ppu ||
                    importer.maxTextureSize < Math.Max(width, height))
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePixelsPerUnit = Ppu;
                    importer.maxTextureSize = Math.Max(importer.maxTextureSize, Mathf.NextPowerOfTwo(Math.Max(width, height)));
                    importer.mipmapEnabled = false;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.SaveAndReimport();
                }
                return AssetDatabase.LoadAssetAtPath<Sprite>(path) ?? throw new IOException("Unable to import " + path);
            }
        }

        private static Color32 ColorOf(int rgb) => new((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

        // A stamp uses bottom-left coordinates, matching Sprite.rect and Texture2D.GetPixels32.
        private sealed class Stamp
        {
            public readonly int width, height;
            public readonly Matrix4x4 local;
            public readonly Color32[] pixels;
            private readonly int offset, stride;

            public Stamp(Sprite sprite)
            {
                Rect rect = sprite.rect;
                width = (int)rect.width;
                height = (int)rect.height;
                stride = sprite.texture.width;
                offset = (int)rect.y * stride + (int)rect.x;
                pixels = new Color32[width * height];
                local = Matrix4x4.Scale(Vector3.one / sprite.pixelsPerUnit) * Matrix4x4.Translate(-sprite.pivot);
            }

            private static int Terrain(Color32 c)
            {
                int r = c.r, g = c.g, b = c.b;
                if (g > r + 22 && g > b + 8) return g < 125 ? Leaf : Lawn;
                if (b > r + 42 && b > g - 12 && g > r + 32) return Sea;
                if (b > r + 15 && b > g && g > r) return r < 120 ? 0xb7af97 : 0xe9d7b3;
                if (r < 105 && b < 110 && g < 105) return 0x918579;
                if (r > g + 32) return r > 175 ? Tan : Umber;
                if (r < 170) return 0xb69c76;
                if (r < 200) return 0xe9cea0;
                return g - b >= 15 ? 0xf3daaa : Ivory;
            }

            public void Trace(Color32[] source, bool ground, int fill)
            {
                for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    Color32 c = source[offset + y * stride + x];
                    if (c.a < 141) continue;
                    int i = y * width + x;
                    if (ground)
                    {
                        pixels[i] = ColorOf(Terrain(c));
                        continue;
                    }
                    int light = Math.Min(c.r, Math.Min(c.g, c.b)) + Math.Max(c.r, Math.Max(c.g, c.b));
                    int color = light < 148 ? Ink : light > 377 ? Ivory : light < 230 ? Umber : fill;
                    if (c.g > c.r + 18 && c.g > c.b) color = Leaf;
                    if (c.b > c.r + 25) color = Slate;
                    pixels[i] = ColorOf(color);
                    if (x > 0 && pixels[i - 1].a == 0) pixels[i - 1] = ColorOf(Ink);
                    if (x + 1 < width) pixels[i + 1] = ColorOf(Ink);
                    if (y > 0 && pixels[i - width].a == 0) pixels[i - width] = ColorOf(Ink);
                    if (y + 1 < height) pixels[i + width] = ColorOf(Ink);
                }
            }

            public bool Sketch(string name, bool room, Canvas canvas, Sprite sprite)
            {
                bool Matches(string pattern) => Regex.IsMatch(name, pattern);
                int x = width / 2, y = height / 2;
                if (room)
                {
                    if (Matches("^(floor|light|sunlight|rolls|parcel|board|photo|spring|graphflat|ledger|outgoing|loosetools)$"))
                        return false;
                    if (name == "rug" || name == "mat")
                    {
                        Box(0, 0, width, height, Ink);
                        Box(2, 2, width - 4, height - 4, Tan);
                        Box(4, 4, width - 8, height - 8, name == "rug" ? Fir : Clay);
                        if (name == "rug") Oval(x, y, 15, 11, Leaf);
                    }
                    else if (Matches("fern|palm|fig|plant")) Tree(x, y, Math.Max(x - 2, 5));
                    else
                    {
                        int fill = Matches("clocks|mechanism|console|brass|register|lamps|desk|bench|worktable") ? Wheat :
                            Matches("windows|globe") ? Sea : Matches("sofa|chair|seat|boxes") ? Clay : Tan;
                        Trace(canvas.Source(sprite), false, fill);
                    }
                }
                else if (Matches("^tree |pine"))
                {
                    int r = Math.Min(width, height) * 2 / 5;
                    Tree(x, Math.Min(height - r, r + 9), r);
                }
                else if (Matches("potted|bush|vase|flowers|garden bed"))
                {
                    Oval(x, 9, width * 2 / 5, 8, Fir);
                    for (int i = 0; i < width / 9; i++)
                        Oval(x - width / 3 + i * 7, 9 + i % 4, 2, 2, i % 3 == 0 ? Wheat : Ivory);
                }
                else if (name.Contains("fountain"))
                {
                    Oval(x, y - 7, 32, 29, Ink);
                    Oval(x, y - 7, 30, 27, Ivory);
                    Oval(x, y - 7, 26, 23, Bay);
                    Oval(x, y - 7, 24, 21, Sea);
                    Oval(x, y - 6, 15, 12, Foam);
                    Oval(x, y - 3, 9, 8, Slate);
                    Oval(x, y, 5, 5, Ivory);
                }
                else if (Matches("bench|pergola|tender|skiff|boat|deck|container|crane|truck|crate|gate|wall|stairs|bridge|hedge|fence|steps"))
                {
                    int fill = name.Contains("crane") ? Wheat : name.Contains("container") ? Clay : Tan;
                    Trace(canvas.Source(sprite), false, fill);
                }
                else if (width >= 80 && height >= 88 && !Matches("pigeon|lamp|clothes|van|hoist|shutter|shadow|glow|light"))
                {
                    int color = Matches("bookshop|atelier|gelato|gino|depot") ? Fir :
                        Matches("embassy|espresso|house|villa") ? Umber : Matches("express|tower") ? Ink : Clay;
                    House(color, name.Contains("tower"), Matches("espresso|gelato"), name.Contains("bakery"));
                }
                else return false;
                return true;
            }

            private void Box(int x, int y, int w, int h, int color)
            {
                int left = Math.Max(0, x), right = Math.Min(width, x + w);
                if (left >= right) return;
                for (int row = Math.Max(0, y); row < Math.Min(height, y + h); row++)
                    Array.Fill(pixels, ColorOf(color), row * width + left, right - left);
            }

            private void Oval(int x, int y, int rx, int ry, int color)
            {
                for (int j = -ry; j < ry; j++)
                {
                    float t = (j + .5f) / ry;
                    int r = Mathf.RoundToInt(rx * Mathf.Sqrt(1 - t * t));
                    Box(x - r, y + j, 2 * r, 1, color);
                }
            }

            private void Tree(int x, int y, int r)
            {
                Box(x - 2, 3, 5, y, Ink);
                Oval(x, y - 2, r + 1, r * 4 / 5 + 2, Ink);
                Oval(x, y - 2, r, r * 4 / 5, Fir);
                Oval(x - 1, y + 2, r - 2, r * 4 / 5, Leaf);
                Oval(x - r / 3, y + r / 3, r / 2, r / 3, Lime);
                Oval(x - r / 2, y + r / 2, r / 5, 2, 0xd9df94);
            }

            private void House(int paint, bool tower, bool kiosk, bool bakery)
            {
                int mid = width / 2, top = (kiosk ? height * 2 / 3 : height) - 5, eaves = top * 4 / 9;
                int roof = paint == Clay ? 0xe47850 : paint == Fir ? 0x72a284 : paint == Ink ? Slate : Wheat;
                Box(5, 0, width - 10, eaves, Ink);
                Box(8, 3, width - 16, eaves - 4, Ivory);
                Box(8, 3, width - 16, 8, Tan);
                Box(8, eaves - 10, width - 16, 10, Tan);
                for (int dx = 26; dx < mid - 12; dx += 25)
                for (int y = 15; y < eaves - 22; y += 28)
                for (int side = -1; side <= 1; side += 2)
                {
                    int x = mid + dx * side;
                    Box(x - 6, y, 12, 16, Ink);
                    Box(x - 5, y + 1, 10, 14, Slate);
                    Box(x - 1, y + 1, 2, 14, Foam);
                    Box(x - 5, y + 7, 10, 2, Foam);
                    Box(x - 8, y - 2, 16, 3, Umber);
                }
                int arch = Math.Min(width / 10, 15);
                Oval(mid, 22, arch, arch, Ink);
                Box(mid - arch, 0, arch * 2, 22, Ink);
                Box(mid - arch + 3, 3, arch * 2 - 6, 20, paint);
                Box(mid - 1, 3, 2, 17, Wheat);
                for (int y = eaves; y <= top; y++)
                {
                    int inset = (y - eaves) * (tower ? mid : width / 7) / (top - eaves);
                    Box(inset, y, width - inset * 2, 1, Ink);
                    if (y < top - 2 && y >= eaves + 2)
                        Box(inset + 3, y, width - inset * 2 - 6, 1, (top - y) % 10 < 2 ? paint : roof);
                }
                Box(5, eaves + 3, width - 10, 3, Ivory);
                if (tower)
                {
                    int cy = eaves * 2 / 3;
                    Oval(mid, cy, 25, 25, Ink);
                    Oval(mid, cy, 22, 22, Ivory);
                    Box(mid - 1, cy, 3, 15, Ink);
                    Box(mid, cy - 1, 11, 3, Ink);
                }
                if (kiosk || bakery)
                    for (int i = 0; i < 8; i++)
                        Box(6 + i * (width - 12) / 8, eaves - 12, (width - 12) / 8, 12, i % 2 == 0 ? paint : Ivory);
            }
        }
    }
}
