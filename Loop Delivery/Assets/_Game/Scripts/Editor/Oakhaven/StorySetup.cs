using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static Oakhaven.EditorTools.TownBuilder;

namespace Oakhaven.EditorTools
{
    /// <summary>
    /// Imports editable ScriptableObjects from the writing sheet. Runtime never reads a file.
    /// Regeneration is explicit so hand-edited conversations survive scene and map updates.
    /// </summary>
    public static class StorySetup
    {
        const string Root = Data + "Story/";

        [MenuItem("Tools/Loop Delivery/Center dialogue portraits")]
        public static void CenterPortraits()
        {
            CheckClean();
            foreach (string guid in AssetDatabase.FindAssets("t:DialogueSpeakerSO", new[] { Root + "Cast" }))
            {
                var speaker = AssetDatabase.LoadAssetAtPath<DialogueSpeakerSO>(AssetDatabase.GUIDToAssetPath(guid));
                var offset = PortraitOffset(speaker.portrait);
                if (offset == speaker.portraitOffset) continue;
                speaker.portraitOffset = offset;
                EditorUtility.SetDirty(speaker);
                AssetDatabase.SaveAssetIfDirty(speaker);
            }
        }

        // Measure the PNG once in the editor. Runtime sprite sheets can stay non-readable.
        static Vector2 PortraitOffset(Sprite sprite)
        {
            if (!sprite) return Vector2.zero;
            var image = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                string path = AssetDatabase.GetAssetPath(sprite);
                if (!image.LoadImage(File.ReadAllBytes(path)))
                    throw new InvalidDataException("Cannot read portrait " + path);
                Rect frame = sprite.rect;
                Vector2 min = frame.max, max = frame.min;
                for (int y = (int)frame.yMin; y < frame.yMax; y++)
                for (int x = (int)frame.xMin; x < frame.xMax; x++)
                {
                    if (image.GetPixel(x, y).a == 0) continue;
                    min = Vector2.Min(min, new Vector2(x, y));
                    max = Vector2.Max(max, new Vector2(x + 1, y + 1));
                }
                return frame.center - (min + max) * .5f;
            }
            finally { UnityEngine.Object.DestroyImmediate(image); }
        }

        public static string Install()
        {
            CheckClean();
            var host = UnityEngine.Object.FindFirstObjectByType<TownSession>();
            if (!host || host.gameObject.scene.name != "Main")
                throw new InvalidOperationException("Open the saved Main scene first.");
            Attach(host);
            var scene = host.gameObject.scene;
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Unable to save Main.");
            return $"Installed the courier route in {scene.path} with {host.GetComponent<DeliveryGame>().story.conversations.Length} conversations.";
        }

        internal static void Attach(TownSession host)
        {
            var story = AssetDatabase.LoadAssetAtPath<TownStory>(Data + "Story.asset");
            if (!story) throw new InvalidOperationException("Create the conversation library before installing the route.");
            var delivery = host.GetComponent<DeliveryGame>();
            if (!delivery) delivery = host.gameObject.AddComponent<DeliveryGame>();
            delivery.story = story;
            if (!delivery.ledger)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/TabMenu/NotebookCanvas.prefab");
                var ledger = (GameObject)PrefabUtility.InstantiatePrefab(prefab,host.gameObject.scene);
                // Reuse every visual and the existing tab selector, with a single keyboard owner.
                var input = ledger.GetComponent<UnityEngine.InputSystem.PlayerInput>();
                input.enabled = false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(input);
                delivery.ledger = ledger.GetComponent<TabMenu>();
            }
            delivery.ginoFrames = ArtLibrary.Frames("Cast/Gino");
            delivery.blossoms = new[] { 3, 4, 5 }.Select(i => ArtLibrary.Sprite("Streets/Pieces/3-Flower_Bush_" + i)).ToArray();
            EditorUtility.SetDirty(delivery);
        }

        // The text files are the original writing sheets. This migration only fills missing
        // reminders. The window and the game always share the individual dialogue assets.
        public static int SeedReminders()
        {
            var library = AssetDatabase.LoadAssetAtPath<TownStory>(Data + "Story.asset");
            int changed = 0;
            foreach (var row in File.ReadLines("Tools/Oakhaven/Returns.tsv").Skip(1))
            {
                if (string.IsNullOrWhiteSpace(row)) continue;
                var cells = row.Split('\t');
                var clip = library.Talk(cells[0]);
                if (!string.IsNullOrEmpty(clip.returnText)) continue;
                clip.returnText = cells[1];
                EditorUtility.SetDirty(clip);
                AssetDatabase.SaveAssetIfDirty(clip);
                changed++;
            }
            return changed;
        }

        public static string LoadScript()
        {
            foreach (string dir in new[] { "Story","Story/Lines","Story/Addresses","Story/Notes","Story/Cast" })
            {
                string path = Data + dir;
                if (!AssetDatabase.IsValidFolder(path))
                    AssetDatabase.CreateFolder(path.Substring(0,path.LastIndexOf('/')),Path.GetFileName(path));
            }

            var library = Asset<TownStory>(Data + "Story.asset");
            var cast = new Dictionary<string, DialogueSpeakerSO>();
            DialogueSpeakerSO Speaker(string name)
            {
                if (cast.TryGetValue(name, out var profile)) return profile;
                profile = Asset<DialogueSpeakerSO>(Root + "Cast/" + name + ".asset");
                profile.displayName = name;
                string file = "Cast/" + name;
                if (File.Exists(Art + file + ".png")) profile.portrait = ArtLibrary.Frames(file)[0];
                else if (name == "You") profile.portrait = ArtLibrary.Sprite("Icons/Courier");
                else if (name == "Wall of Shame") profile.portrait = ArtLibrary.Sprite("Rooms/Office/MondayCourier");
                else profile.portrait = ArtLibrary.Sprite("Icons/" + (name switch
                {
                    "Torn label" => "Mystery", "Bridge photo" or "Back of photo" => "Photo",
                    "Bike tag" => "Bike", "Lunch thermos" => "Thermos", "Shipping clipboard" => "Sun",
                    "Signed receipt" => "Check", _ => "Letter"
                }));
                profile.portraitOffset = PortraitOffset(profile.portrait);
                EditorUtility.SetDirty(profile);
                cast.Add(name, profile);
                return profile;
            }

            library.courier = Speaker("You");
            var script = File.ReadAllLines("Tools/Oakhaven/Story.tsv").Skip(1)
                .Where(row => !string.IsNullOrWhiteSpace(row)).Select(row => row.Split('\t')).ToArray();
            var scenes = new List<TownStory.SceneText>();
            foreach (var group in script.GroupBy(row => row[0]))
            {
                var clip = Asset<DialogueDataSO>(Root + "Lines/" + group.Key + ".asset");
                clip.lines = group.Select(row => new DialogueDataSO.Line
                {
                    speakerProfile = Speaker(row[1]),
                    text = row[2],
                    predictionText = row.ElementAtOrDefault(3),
                    predictionReply = row.ElementAtOrDefault(4),
                    predictionSkipLines = int.TryParse(row.ElementAtOrDefault(5), out var count) ? count : 0
                }).ToArray();
                for (int i = 0; i < clip.lines.Length; i++)
                    if (i + clip.lines[i].predictionSkipLines >= clip.lines.Length)
                        throw new InvalidDataException("Predict would skip beyond " + group.Key);
                clip.defaultSpeaker = clip.lines[0].speakerProfile;
                EditorUtility.SetDirty(clip);
                scenes.Add(new TownStory.SceneText { key = group.Key, dialogue = clip });
            }

            library.conversations = scenes.ToArray();
            library.shipments = new[]
            {
                Dispatch(Parcel.Valve,"Bakery","Rosa","Oven shutoff valve"),
                Dispatch(Parcel.Maps,"Bookshop","Ivo","Street maps"),
                Dispatch(Parcel.Wheel,"TownHall","Marta","Date wheel"),
                Dispatch(Parcel.Bearings,"Nico","Nico","Skateboard bearings"),
                Dispatch(Parcel.Reel,"Canal house","Gino","Fishing reel"),
                Dispatch(Parcel.Mystery,"Clock tower","Arthur","Parcel #0000")
            };

            library.memories = new[]
            {
                Fact(Note.Label,"Mystery","Parcel","One torn corner","… House. A sun over three waves survives at the top left. Whose mark is that?"),
                Fact(Note.Oven,"Valve","Rosa","Rosa's oven","Get the shutoff valve to Rosa before {fire}. A late delivery still gets her signature."),
                Fact(Note.Fire,"Clock","Rosa","The bakery fire","At {fire} the oven catches fire without the valve. Head left from the depot."),
                Fact(Note.Roll,"Roll","Rosa","The first roll","She promised me the first warm roll. If I save the oven again, I could ask."),
                Fact(Note.Bookshop,"Maps","Ivo","North goes up","Ivo's map is upside down. He knows the old workshops across the canal."),
                Fact(Note.Board,"Board","Board","Nico's board","Blue deck, three scratches, crooked sun. Borrow it at Lost & Found. C to ride."),
                Fact(Note.Twins,"Gelato","DocksRoad","The twins recognized it","That same little sun is on cargo boxes at Canal Docks. Take the northwest road."),
                Fact(Note.Crossing,"Clock","Bridge","Morning barge","The drawbridge lifts at {up} and closes again at {down}. Cross early."),
                Fact(Note.Gossip,"Seeds","Vera","Pier gossip","Monday's courier mixed up the deliveries in Old Town. The repairer is still looking for her box."),
                Fact(Note.Photo,"Photo","Simo","Opening day","Two brothers, one photograph. Simo works beside the yellow freight truck."),
                Fact(Note.Meridian,"Sun","MeridianDoor","Meridian House","The same sun and waves appear on the shipping clipboard. Try Old Town."),
                Fact(Note.Bicycle,"Bike","Bike","Gino's bike  ·  {bike}","Use the saved code outside the post office each morning. Space to ride or park."),
                Fact(Note.Sender,"Sun","Ledger","The return address","Meridian House sent #0000. Every ordinary parcel has a sender stamp in that corner."),
                Fact(Note.Address,"Mystery","Parcel","Arthur Finch · Clock Tower","Monday's courier tore Arthur's address off #0000. Pick up his replacement mainspring from Beppe at the depot."),
                Fact(Note.Gate,"Keypad","Gate","Ivy gate  ·  {gate}","The green arch east of Meridian House leads uphill. Press E to enter the saved code."),
                Fact(Note.Deadline,"Clock","TowerDoor","Clock test at {cutoff}","Deliver to Arthur before {cutoff}. After that, the next collection is Wednesday.")
            };
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();
            SeedReminders();
            return $"{script.Length} lines in {scenes.Count} conversations, {cast.Count} speakers and objects, " +
                $"{library.memories.Length} discoveries and {library.shipments.Length} parcels";
        }

        static TownStory.Fact Fact(Note id, string icon, string target, string title, string body)
        {
            var entry = Asset<NotebookEntryDataSO>(Root + "Notes/" + id + ".asset");
            entry.entryID = 200 + (int)id;
            entry.entryTitle = title;
            entry.entryDescription = body;
            EditorUtility.SetDirty(entry);
            return new TownStory.Fact { id = id, target = target, icon = icon, entry = entry };
        }

        static TownStory.Shipment Dispatch(Parcel item, string location, string who, string name)
        {
            var package = item <= Parcel.Bearings
                ? AssetDatabase.LoadAssetAtPath<ParcelDataSO>("Assets/_Game/Data/Parcels/PackageTo" + location + ".asset")
                : Asset<ParcelDataSO>(Root + "Addresses/" + item + ".asset");
            if (!package.destination)
            {
                var place = Asset<BuildingDataSO>(Root + "Addresses/" + location + ".asset");
                place.displayName = location;
                EditorUtility.SetDirty(place);
                package.destination = place;
            }
            package.parcelID = item == Parcel.Mystery ? 0 : (int)item + 1;
            package.description = name;
            EditorUtility.SetDirty(package);
            return new TownStory.Shipment
            {
                item = item, target = who, recipient = who == "Arthur" ? "Arthur Finch" : who, parcel = package
            };
        }
    }
}
