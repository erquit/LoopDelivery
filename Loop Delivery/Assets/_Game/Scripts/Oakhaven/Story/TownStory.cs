using System;
using System.Collections.Generic;
using UnityEngine;

namespace Oakhaven
{
    // Keep the numeric order of the four dispatches stable for the stamped rhythm.
    public enum Parcel { Valve, Maps, Wheel, Bearings, Reel, Mystery }
    public enum Note
    {
        Label, Oven, Fire, Roll, Bookshop, Board, Twins, Crossing, Gossip,
        Photo, Meridian, Bicycle, Sender, Address, Gate, Deadline
    }
    public enum Errand { None, Coffee, Gelato, Complete }
    public enum Brothers { None, LunchAndPhoto, SignedPhoto, Complete }
    public enum Exchange { None, Seeds, Paint, Tools, Complete }
    public enum DayPart { Closing, Tuesday, Workshop, Wednesday }
    public enum Choice { Cancel, Continue, Alternative }

    [CreateAssetMenu(menuName = "Loop Delivery/Story and dispatches")]
    public sealed class TownStory : ScriptableObject
    {
        [Serializable] public class Shipment
        {
            public Parcel item;
            public string target;
            public string recipient;
            public ParcelDataSO parcel;
        }
        [Serializable] public class Fact
        {
            public Note id;
            public string icon, target;
            public NotebookEntryDataSO entry;
        }
        [Serializable] public class SceneText
        {
            public string key;
            public DialogueDataSO dialogue;
        }

        public DialogueSpeakerSO courier;
        public Shipment[] shipments;
        public Fact[] memories;
        public SceneText[] conversations;
        Dictionary<string,DialogueDataSO> catalog;

        void OnEnable() => catalog = null;
        void OnValidate() => catalog = null;

        public DialogueDataSO Talk(string key)
        {
            if (catalog == null)
            {
                catalog = new Dictionary<string, DialogueDataSO>(StringComparer.Ordinal);
                foreach (var scene in conversations) catalog.Add(scene.key, scene.dialogue);
            }
            if (!catalog.TryGetValue(key, out var data) || !data)
                throw new InvalidOperationException("Missing conversation " + key);
            return data;
        }

        public Shipment Delivery(Parcel parcel) => Array.Find(shipments, t => t.item == parcel);
        public Fact Memory(Note note) => Array.Find(memories, t => t.id == note);
    }
}
