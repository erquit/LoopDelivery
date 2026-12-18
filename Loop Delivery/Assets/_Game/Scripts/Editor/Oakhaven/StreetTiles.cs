using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Oakhaven.EditorTools
{
    /// <summary>Converts a district's pixel art into editable ground cells. Collision is authored separately.</summary>
    public static class StreetTiles
    {
        private const int Size = 16;
        private const int Pitch = Size + 2; // Duplicated edge texels guard against sampling a neighbour.
        private const int Columns = 32;
        private const int Capacity = Columns * Columns;
        private const string Root = "Assets/_Game/Tiles/Oakhaven";
        private const string TilePrefix = "Ground_";

        public static void Build(Transform parent, string zone, int width, int height)
        {
            if (!parent) return;
            if (string.IsNullOrWhiteSpace(zone) || zone == "." || zone == ".." ||
                zone.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                zone.Contains("/") || zone.Contains("\\"))
                throw new ArgumentException("Expected a single district name.", nameof(zone));
            if (width <= 0 || height <= 0)
                throw new ArgumentException("Ground dimensions must be positive.");

            string imagePath = $"Assets/_Game/Sprites/Oakhaven/Streets/{zone}/Ground.png";
            string assetPath = $"{Root}/{zone}.asset";
            Color32[] pixels = ReadGround(imagePath, checked(width * Size), checked(height * Size));
            var existing = new Dictionary<string, Tile>(StringComparer.Ordinal);
            int nextPage = 0;
            if (File.Exists(assetPath))
            {
                foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(assetPath))
                {
                    if (obj is Texture2D) nextPage++;
                    if (obj is Tile tile && tile.name.StartsWith(TilePrefix, StringComparison.Ordinal))
                        existing.Add(tile.name, tile);
                }
                if (nextPage == 0 || existing.Count == 0)
                    throw new InvalidDataException($"Cannot reuse ground palette at {assetPath}.");
            }

            // Unity returns the bottom row first, the same order used by SetTilesBlock.
            // Use content keys rather than map indices so moving a tile keeps its local file ID.
            var keys = new string[checked(width * height)];
            var missing = new List<int>();
            var rgba = new byte[Size * Size * 4];
            using (var hash = SHA256.Create())
            {
                for (int i = 0; i < keys.Length; i++)
                {
                    int start = PixelOffset(i, width);
                    int n = 0;
                    for (int y = 0; y < Size; y++)
                    {
                        for (int x = 0; x < Size; x++)
                        {
                            Color32 p = pixels[start + y * width * Size + x];
                            rgba[n++] = p.r;
                            rgba[n++] = p.g;
                            rgba[n++] = p.b;
                            rgba[n++] = p.a;
                        }
                    }
                    string key = TilePrefix + BitConverter.ToString(hash.ComputeHash(rgba)).Replace("-", "");
                    keys[i] = key;
                    if (existing.ContainsKey(key)) continue;
                    existing.Add(key, null);
                    missing.Add(i);
                }
            }

            // Append only. Old palette entries may still be painted in other scenes.
            if (missing.Count > 0)
            {
                EnsureFolder(Root);
                for (int first = 0; first < missing.Count; first += Capacity)
                {
                    int count = Math.Min(Capacity, missing.Count - first);
                    var rects = new Rect[count];
                    var page = new Texture2D(Math.Min(count, Columns) * Pitch,
                        ((count + Columns - 1) / Columns) * Pitch, TextureFormat.RGBA32, false)
                    {
                        name = zone + "_Ground_" + nextPage.ToString("D3"),
                        filterMode = FilterMode.Point,
                        wrapMode = TextureWrapMode.Clamp,
                        anisoLevel = 0
                    };
                    var atlas = new Color32[page.width * page.height];
                    for (int slot = 0; slot < count; slot++)
                    {
                        int left = (slot % Columns) * Pitch;
                        int bottom = (slot / Columns) * Pitch;
                        int start = PixelOffset(missing[first + slot], width);
                        for (int y = 0; y < Pitch; y++)
                        {
                            int row = start + Mathf.Clamp(y - 1, 0, Size - 1) * width * Size;
                            for (int x = 0; x < Pitch; x++)
                                atlas[(bottom + y) * page.width + left + x] =
                                    pixels[row + Mathf.Clamp(x - 1, 0, Size - 1)];
                        }
                        rects[slot] = new Rect(left + 1, bottom + 1, Size, Size);
                    }
                    page.SetPixels32(atlas);
                    page.Apply(false, false);
                    if (nextPage == 0) AssetDatabase.CreateAsset(page, assetPath);
                    else AssetDatabase.AddObjectToAsset(page, assetPath);
                    nextPage++;
                    for (int slot = 0; slot < count; slot++)
                    {
                        string key = keys[missing[first + slot]];
                        var sprite = Sprite.Create(page, rects[slot], new Vector2(.5f, .5f),
                            Size, 0, SpriteMeshType.FullRect);
                        sprite.name = "Sprite_" + key;
                        AssetDatabase.AddObjectToAsset(sprite, assetPath);
                        var tile = ScriptableObject.CreateInstance<Tile>();
                        tile.name = key;
                        tile.sprite = sprite;
                        tile.colliderType = Tile.ColliderType.None;
                        AssetDatabase.AddObjectToAsset(tile, assetPath);
                        existing[key] = tile;
                    }
                    EditorUtility.SetDirty(page);
                    AssetDatabase.SaveAssetIfDirty(page);
                }
            }

            var cells = new TileBase[keys.Length];
            for (int i = 0; i < keys.Length; i++) cells[i] = existing[keys[i]];
            var grid = GetChild<Grid>(parent, "Street Grid");
            grid.transform.localPosition = new Vector3(-width * .5f, -height * .5f, 0);
            grid.cellSize = Vector3.one;
            grid.cellGap = Vector3.zero;
            var ground = GetChild<Tilemap>(grid.transform, "Ground");
            var renderer = ground.GetComponent<TilemapRenderer>();
            if (!renderer) renderer = ground.gameObject.AddComponent<TilemapRenderer>();
            renderer.sortingOrder = -1500;
            renderer.mode = TilemapRenderer.Mode.Chunk;
            ground.ClearAllTiles();
            ground.SetTilesBlock(new BoundsInt(0, 0, 0, width, height, 1), cells);
            ground.CompressBounds();
        }

        private static int PixelOffset(int cell, int width)
        {
            return (cell / width) * Size * width * Size + (cell % width) * Size;
        }

        private static Color32[] ReadGround(string path, int width, int height)
        {
            var image = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                if (!ImageConversion.LoadImage(image, File.ReadAllBytes(path)) ||
                    image.width != width || image.height != height)
                    throw new InvalidDataException($"Expected a {width} x {height} PNG at {path}.");
                return image.GetPixels32();
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(image);
            }
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int slash = path.LastIndexOf('/');
            string parent = path.Substring(0, slash);
            EnsureFolder(parent);
            if (string.IsNullOrEmpty(AssetDatabase.CreateFolder(parent, path.Substring(slash + 1))))
                throw new IOException("Unable to create " + path);
        }

        private static T GetChild<T>(Transform parent, string name) where T : Component
        {
            var child = parent.Find(name);
            if (!child)
            {
                child = new GameObject(name).transform;
                child.SetParent(parent, false);
            }
            var component = child.GetComponent<T>();
            return component ? component : child.gameObject.AddComponent<T>();
        }
    }
}
