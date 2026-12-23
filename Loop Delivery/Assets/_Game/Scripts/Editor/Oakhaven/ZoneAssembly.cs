using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static Oakhaven.EditorTools.TownBuilder;

namespace Oakhaven.EditorTools
{
    /// <summary>Translate the 16 px design kit (downward Y) once into Unity space (upward Y).</summary>
    internal sealed partial class ZoneAssembly
    {
#pragma warning disable 0649 // External art manifests are deserialized by JsonUtility.
        [Serializable] class Stamp
        {
            public string name, file, group;
            public int x, y, order, sortY;
            public bool hidden;
        }
        [Serializable] class Box { public int x, y, w, h, owner, shadow; }
        [Serializable] class Anchor { public string name; public int x, y; }
        [Serializable] class Sheet
        {
            public int width, height;
            public Stamp[] layers;
            public Box[] solids, wood;
            public Anchor[] anchors;
        }
#pragma warning restore 0649

        readonly Sheet sheet;
        readonly string room, folder;
        readonly TownZone zone;
        readonly Dictionary<string, Transform> groups = new(), named = new(), sites = new();
        readonly Dictionary<string, TownPoint> points = new();
        readonly List<Transform> props = new(), layers = new();

        public ZoneAssembly(TownMapPage page, string room)
        {
            this.room = room;
            folder = room == null ? "Streets/" : "Rooms/" + room + "/";
            var path = folder + (room == null ? page.id + "/" : "") + "layout.json";
            sheet = JsonUtility.FromJson<Sheet>(File.ReadAllText(Art + path));
            if (room != null) { sheet.width = 24; sheet.height = 16; }
            zone = new GameObject(page.title).AddComponent<TownZone>();
            zone.interior = room != null;
            zone.id = page.id;
            zone.title = page.title;
            zone.map = page.map;
            zone.bounds = new Rect(-sheet.width / 2f, -sheet.height / 2f, sheet.width, sheet.height);
        }

        public TownZone Create()
        {
            if (!zone.interior)
            {
                StreetTiles.Build(zone.transform, zone.id, sheet.width, sheet.height);
                Render(zone.transform, "Street details", ArtLibrary.Sprite("Streets/" + zone.id + "/Decals"), Vector2.zero, -1400);
                zone.scenery = zone.gameObject.AddComponent<StreetLife>();
                zone.scenery.Setup(ArtLibrary.Frames("Effects/Fountain"), ArtLibrary.Frames("Effects/Hours"),
                    ArtLibrary.Frames("Effects/Minutes"), ArtLibrary.Frames("Effects/Fire"),
                    ArtLibrary.Frames("Effects/Smoke"), ArtLibrary.Sprite("Streets/Pieces/10-Boat_1_Right_2"));
            }
            foreach (var stamp in sheet.layers) AddStamp(stamp);
            foreach (var anchor in sheet.anchors)
            {
                var point = Child(Group("Waypoints"), anchor.name, At(anchor.x, anchor.y)).gameObject.AddComponent<TownPoint>();
                point.id = anchor.name;
                points.Add(anchor.name, point);
            }
            PlaceSites();
            AddCollisions();
            zone.furnishings = props.ToArray();
            return zone;
        }

        Vector2 At(float x, float y) => new(zone.bounds.xMin + x / 16f, zone.bounds.yMax - y / 16f);

        static Transform Child(Transform parent, string name, Vector2 position)
        {
            Transform item = new GameObject(name).transform;
            item.SetParent(parent, false);
            item.position = position;
            return item;
        }

        Transform Group(string name)
        {
            if (!groups.TryGetValue(name, out Transform group))
                groups[name] = group = Child(zone.transform, name, Vector2.zero);
            return group;
        }

        static SpriteRenderer Render(Transform parent, string name, Sprite art, Vector2 position, int order)
        {
            var sr = Child(parent, name, position).gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = art;
            sr.sortingOrder = order;
            return sr;
        }

        static void Feet(SpriteRenderer sr, float y, int bias = 0)
        {
            var sorting = sr.gameObject.AddComponent<StreetDepth>();
            sorting.footOffset = y - sr.transform.position.y;
            sorting.bias = bias;
            sorting.Sort();
        }

        void AddStamp(Stamp stamp)
        {
            Sprite art = ArtLibrary.Sprite(folder + Path.ChangeExtension(stamp.file, null));
            Vector2 center = At(stamp.x + art.rect.width / 2, stamp.y + art.rect.height / 2);
            int plane = stamp.order < 0 ? -1000 + stamp.order : 1500 + stamp.order;
            var sr = Render(Group(stamp.group ?? "Furnishings"), stamp.name, art, center, plane);
            if (stamp.order == 0) Feet(sr, At(0, zone.interior ? stamp.y + art.rect.height : stamp.sortY).y);
            layers.Add(sr.transform);
            named.TryAdd(stamp.name, sr.transform);
            if (zone.interior) props.Add(sr.transform);
            if (stamp.hidden || stamp.name is "Rolls" or "GraphFlat" or "Spring") sr.gameObject.SetActive(false);
        }

        void AddCollisions()
        {
            int n = 0;
            foreach (var b in sheet.solids)
            {
                var position = At(b.x + b.w * .5f, b.y + b.h * .5f);
                var size = new Vector2(b.w, b.h) / 16;
                Transform parent = b.owner > 0 ? layers[b.owner - 1] : null;
                if (!parent && zone.interior) parent = RoomFootprint(n);
                if (!parent && zone.id == "OldTown" && n >= 4 &&
                    Mathf.Abs(position.x - points["Gate"].Position.x) < 4 &&
                    position.y > points["Gate"].Position.y && position.y < points["Gate"].Position.y + 6)
                    parent = sites["Arch"];
                if (!parent && zone.id == "CanalDocks" &&
                    Mathf.Abs(position.x - points["Truck"].Position.x) < .25f &&
                    Mathf.Abs(position.y - points["Truck"].Position.y - 1f) < .25f)
                    parent = sites["Freight"];
                if (!parent) parent = Group("Boundaries");
                var collider = Child(parent, $"Footprint {n++:000}", position).gameObject.AddComponent<BoxCollider2D>();
                collider.size = size;
                if (b.shadow == 0) continue;
                bool building = b.shadow == 2;
                var shade = Render(parent, "Shadow", Shape(building), position, -1350);
                shade.color = building ? new Color32(32,25,54,51) : new Color32(44,36,76,56);
                Vector2 dimensions = b.shadow switch
                {
                    2 => size + new Vector2(.5f,.28f),
                    3 => new Vector2(2.4f,.85f),
                    _ => new Vector2(size.x + .3f,size.y * .68f + .15f)
                };
                shade.transform.localScale = new Vector3(dimensions.x, dimensions.y, 1);
                shade.transform.position = building ? position + new Vector2(.45f,-.32f)
                    : new Vector2(position.x + .18f, position.y - size.y / 2f + dimensions.y * .27f);
            }

            var wood = new List<BoxCollider2D>();
            foreach (var b in sheet.wood ?? Array.Empty<Box>())
            {
                Transform holder = b.w == 256 && zone.id == "CanalDocks" ? sites["Drawbridge"] : Group("Surfaces");
                var plank = Child(holder, "Wooden planks", At(b.x + b.w / 2f, b.y + b.h / 2f))
                    .gameObject.AddComponent<BoxCollider2D>();
                plank.size = new Vector2(b.w, b.h) / 16;
                plank.isTrigger = true;
                wood.Add(plank);
            }
            zone.boardwalks = wood.ToArray();
        }

        // Match hand-painted furniture with its collision boxes so both move together.
        Transform RoomFootprint(int index)
        {
            if (index < 7) return null;
            string[] keys = room switch
            {
                "Office" => new[] { "Desk","Desk","Desk","LeftStand","RightStand","FernLeft","Mailbags","ReadingTable","Seat","FernRight" },
                "Gino" => new[] { "TackleAndStove","Breakfast","Sofa","CoffeeTable","EasyChair","Books","FishingCase" },
                "Atelier" => new[] { "PartsAndParcels","PartsAndParcels","Worktable","Lamps","RepairBench","Fern","Drawings","Outgoing","LooseTools" },
                _ => new[] { "Mechanism","Mechanism","FigLeft","Globe","WestLog","EastLog","FigRight","Station","Console","Console",
                    "WestColumn","EastColumn","Register","WestPlant","EastPlant" }
            };
            return index - 7 < keys.Length ? named[keys[index - 7]] : null;
        }

        static Sprite Shape(bool rectangle)
        {
            string file = Data + (rectangle ? "Block" : "Oval") + ".asset";
            if (File.Exists(file)) return AssetDatabase.LoadAllAssetsAtPath(file).OfType<Sprite>().Single();
            const int n = 32;
            var texture = new Texture2D(n,n,TextureFormat.RGBA32,false)
            { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + .5f) / n - .5f, dy = (y + .5f) / n - .5f;
                texture.SetPixel(x, y, rectangle || dx*dx + dy*dy < .25f ? Color.white : Color.clear);
            }
            texture.Apply();
            AssetDatabase.CreateAsset(texture, file);
            var sprite = Sprite.Create(texture, new Rect(0,0,n,n), new Vector2(.5f,.5f), n, 0, SpriteMeshType.FullRect);
            sprite.name = Path.GetFileNameWithoutExtension(file);
            AssetDatabase.AddObjectToAsset(sprite, texture);
            EditorUtility.SetDirty(texture);
            AssetDatabase.SaveAssetIfDirty(texture);
            return sprite;
        }
    }
}
