using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace Oakhaven.EditorTools
{
    public static class ArtLibrary
    {
        private const string SpriteRoot = "Assets/_Game/Sprites/Oakhaven/";
        private const string FontRoot = "Assets/_Game/UI/Fonts/Oakhaven/";
        private const string BodyName = "AtkinsonHyperlegible-Regular";
        private const string HeadingName = "Jersey10-Regular";
        private const int PixelsPerUnit = 16;
        private const string Punctuation = "\u00A0\u2011\u2013\u2014\u2018\u2019\u201C\u201D\u2022\u2026";
        private const string Symbols = "\u2190\u2191\u2192\u2193\u25A1";

        public static TMP_FontAsset Body => Load<TMP_FontAsset>(FontRoot + BodyName + " SDF.asset");
        public static TMP_FontAsset Heading => Load<TMP_FontAsset>(FontRoot + HeadingName + " SDF.asset");

        public static void Import()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            var factories = new SpriteDataProviderFactories();
            factories.Init();
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (string file in Directory.EnumerateFiles(SpriteRoot, "*.png", SearchOption.AllDirectories))
                {
                    string path = file.Replace('\\', '/');
                    if (!(AssetImporter.GetAtPath(path) is TextureImporter importer))
                        throw new InvalidDataException($"Missing texture importer for {path}.");

                    if (ConfigureTexture(importer, factories, path.Substring(SpriteRoot.Length)))
                        importer.SaveAndReimport();
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            ImportFonts();
        }

        public static Sprite Sprite(string id) => Load<Sprite>(SpritePath(id));

        public static Sprite[] Frames(string id)
        {
            string path = SpritePath(id);
            Sheet sheet = SheetFor(path.Substring(SpriteRoot.Length));
            if (sheet == null)
                throw new ArgumentException($"{id} does not identify an Oakhaven sprite sheet.", nameof(id));

            Sprite[] frames = AssetDatabase.LoadAllAssetRepresentationsAtPath(path).OfType<Sprite>()
                .OrderByDescending(sprite => sprite.rect.y).ThenBy(sprite => sprite.rect.x).ToArray();
            if (frames.Length != sheet.Count)
                throw new InvalidDataException($"Expected {sheet.Count} frames in {path}, found {frames.Length}.");

            return frames;
        }

        private static string SpritePath(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || id.Contains('\\') || id.Contains(':') ||
                id.Split('/').Any(part => part.Length == 0 || part == "." || part == ".."))
                throw new ArgumentException("Use an Oakhaven sprite path relative to the sprite folder.", nameof(id));

            return SpriteRoot + id + ".png";
        }

        private static T Load<T>(string path) where T : UnityEngine.Object
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (!asset)
                throw new FileNotFoundException($"Missing {typeof(T).Name} at {path}.", path);
            return asset;
        }

        private static bool ConfigureTexture(TextureImporter importer, SpriteDataProviderFactories factories,
            string relativePath)
        {
            Sheet sheet = SheetFor(relativePath);
            SpriteImportMode mode = sheet == null ? SpriteImportMode.Single : SpriteImportMode.Multiple;
            FilterMode filter = relativePath.StartsWith("Maps/", StringComparison.Ordinal)
                ? FilterMode.Bilinear : FilterMode.Point;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);

            bool changed = importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != mode ||
                importer.spritePixelsPerUnit != PixelsPerUnit || importer.filterMode != filter ||
                importer.mipmapEnabled || importer.npotScale != TextureImporterNPOTScale.None ||
                importer.textureCompression != TextureImporterCompression.Uncompressed || importer.crunchedCompression ||
                settings.spriteMeshType != SpriteMeshType.FullRect ||
                settings.spriteAlignment != (int)SpriteAlignment.Center || settings.spritePivot != new Vector2(.5f, .5f);

            if (changed)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = mode;
                importer.spritePixelsPerUnit = PixelsPerUnit;
                importer.filterMode = filter;
                importer.mipmapEnabled = false;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.crunchedCompression = false;
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteAlignment = (int)SpriteAlignment.Center;
                settings.spritePivot = new Vector2(.5f, .5f);
                importer.SetTextureSettings(settings);
            }

            importer.GetSourceTextureWidthAndHeight(out int width, out int height);
            int minimumSize = Mathf.NextPowerOfTwo(Mathf.Max(width, height));
            if (importer.maxTextureSize < minimumSize)
            {
                importer.maxTextureSize = minimumSize;
                changed = true;
            }

            if (sheet != null && SliceSheet(importer, factories, sheet, width, height))
                changed = true;

            return changed;
        }

        private static bool SliceSheet(TextureImporter importer, SpriteDataProviderFactories factories, Sheet sheet,
            int width, int height)
        {
            if (width != sheet.Width * sheet.Columns || height != sheet.Height * sheet.Rows)
                throw new InvalidDataException($"Unexpected sheet size {width}x{height} for {importer.assetPath}.");

            ISpriteEditorDataProvider provider = factories.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            SpriteRect[] existing = provider.GetSpriteRects();
            var updated = new SpriteRect[sheet.Count];
            string name = Path.GetFileNameWithoutExtension(importer.assetPath);
            var pivot = new Vector2(.5f, sheet.Alignment == SpriteAlignment.BottomCenter ? 0f : .5f);
            bool changed = existing.Length != updated.Length;
            for (int index = 0; index < updated.Length; index++)
            {
                string frameName = $"{name}_{index:D2}";
                var rect = new Rect(index % sheet.Columns * sheet.Width,
                    height - (index / sheet.Columns + 1) * sheet.Height, sheet.Width, sheet.Height);
                SpriteRect current = Array.Find(existing, sprite => sprite.name == frameName);
                if (current == null || current.rect != rect || current.pivot != pivot || current.alignment != sheet.Alignment)
                    changed = true;

                updated[index] = new SpriteRect
                {
                    name = frameName,
                    rect = rect,
                    pivot = pivot,
                    alignment = sheet.Alignment,
                    spriteID = current?.spriteID ?? GUID.Generate()
                };
            }

            if (!changed)
                return false;

            provider.SetSpriteRects(updated);
            var names = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            names.SetNameFileIdPairs(updated.Select(sprite => new SpriteNameFileIdPair(sprite.name, sprite.spriteID)));
            provider.Apply();
            return true;
        }

        private static readonly Sheet CastSheet = new Sheet(16, 32, 6, 9, SpriteAlignment.BottomCenter);
        private static readonly Sheet FountainSheet = new Sheet(64, 80, 6, 1);
        private static readonly Sheet ClockSheet = new Sheet(64, 48, 12, 1);
        private static readonly Sheet ParticleSheet = new Sheet(16, 16, 4, 2);

        private static Sheet SheetFor(string relativePath)
        {
            if (relativePath.StartsWith("Cast/", StringComparison.Ordinal))
                return CastSheet;

            switch (relativePath)
            {
                case "Effects/Fountain.png": return FountainSheet;
                case "Effects/Hours.png":
                case "Effects/Minutes.png": return ClockSheet;
                case "Effects/Fire.png":
                case "Effects/Smoke.png": return ParticleSheet;
                default: return null;
            }
        }

        private sealed class Sheet
        {
            public readonly int Width;
            public readonly int Height;
            public readonly int Columns;
            public readonly int Rows;
            public readonly SpriteAlignment Alignment;
            public int Count => Columns * Rows;

            public Sheet(int width, int height, int columns, int rows, SpriteAlignment alignment = SpriteAlignment.Center)
            {
                Width = width;
                Height = height;
                Columns = columns;
                Rows = rows;
                Alignment = alignment;
            }
        }

        private static void ImportFonts()
        {
            string english = new string(Enumerable.Range(32, 95).Select(code => (char)code).ToArray()) + Punctuation;
            string latin = new string(Enumerable.Range(161, 95).Select(code => (char)code).ToArray());
            TMP_FontAsset symbols = BakeFont("Oakhaven Symbols", "Assets/TextMesh Pro/Fonts/LiberationSans.ttf",
                Symbols, 256, null);
            TMP_FontAsset body = BakeFont(BodyName + " SDF", FontRoot + BodyName + ".ttf",
                english + latin, 1024, symbols);
            BakeFont(HeadingName + " SDF", FontRoot + HeadingName + ".ttf", english, 1024, body);
        }

        private static TMP_FontAsset BakeFont(string name, string sourcePath, string characters, int atlasSize,
            TMP_FontAsset fallback)
        {
            string path = FontRoot + name + ".asset";
            TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (existing)
                return existing;

            TMP_FontAsset font = TMP_FontAsset.CreateFontAsset(Load<Font>(sourcePath), 54, 6, GlyphRenderMode.SDFAA,
                atlasSize, atlasSize, AtlasPopulationMode.Dynamic, false);
            if (!font)
                throw new InvalidDataException($"Unable to bake {sourcePath}.");

            // Bake before saving so TMP never queues a persistent dynamic atlas update.
            font.name = name;
            if (!font.TryAddCharacters(characters, out string missing, true))
                throw new InvalidDataException($"Could not bake characters '{missing}' from {sourcePath}.");

            font.atlasPopulationMode = AtlasPopulationMode.Static;
            if (fallback)
                font.fallbackFontAssetTable = new List<TMP_FontAsset> { fallback };
            font.atlasTexture.Apply(false);
            AssetDatabase.CreateAsset(font, path);
            AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
            AssetDatabase.AddObjectToAsset(font.material, font);
            EditorUtility.SetDirty(font);
            AssetDatabase.SaveAssetIfDirty(font);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            return Load<TMP_FontAsset>(path);
        }
    }
}
