using System;
using System.Collections.Generic;
using UnityEngine;

namespace Oakhaven
{
    // Do not reorder serialized cue IDs. New sounds may be appended without touching scene wiring.
    public enum Sound
    {
        Stone, Wood, BoardDrop, Wheels, Bicycle, BicycleBell, Unlock, StepOff,
        DoorIn, DoorOut, Chime, OpenBook, CloseBook, Page, Paper, Ink, Fabric,
        Tap, Predict, Key, Gate, Fire, Warning, BridgeBell, BridgeHinge, BridgeLock,
        Valve, Maps, Wheel, Bearings, Reel, Mystery, SeedPacket, PaintTins, ToolCase,
        Wind, Breaker, Rewind, FirstLight, DayTwo, Tick, Tock, Birds, Fountain,
        Canal, Freight, Gears, Breeze, ClockBell, Thermos, Glass, DistantAir, BargeHorn
    }

    /// <summary>
    /// Single editable mix shared by the eight scenes. All gains are linear and precede the
    /// existing master-volume slider. Levels and variation ranges can be auditioned in Play Mode.
    /// </summary>
    [CreateAssetMenu(menuName = "Loop Delivery/Audio and signature timing")]
    public sealed class TownSoundtrack : ScriptableObject
    {
        [Serializable] public sealed class Recording
        {
            public Sound cue;
            [Range(0,1)] public float gain = .5f;
            [Tooltip("Small symmetric pitch variation. Use zero for clock, melody and parcel signatures.")]
            [Range(0,.15f)] public float variation;
            public AudioClip[] clips;
        }

        [Serializable] public sealed class District
        {
            public string scene;
            public AudioClip music;
            [Range(0f,1f)] public float musicGain = .15f;
            public Sound bed;
            [Range(0f,1f)] public float bedGain = 1;
            [Tooltip("A named TownPoint, so moving a site also moves the acoustic focus. Blank means room tone.")]
            public string point;
            public Sound detail;
            [Range(0,1)] public float detailGain;
            [Min(1)] public float range = 22;
            [Range(0,1)] public float ticking;
        }

        [Header("Levels before master volume")]
        [Range(0,1)] public float music = .83f;
        [Range(0,1)] public float atmosphere = .84f;
        [Range(0,1)] public float movement = .76f;
        [Range(0,1)] public float action = .85f;
        [Range(0,1)] public float signatures = .94f;
        [Header("Travel and mixing")]
        [Min(.05f)] public float crossfade = 1.15f;
        [Range(.2f,2)] public float tilesPerStep = .78f;
        [Range(.1f,1)] public float readingLevel = .59f;
        [Range(0,1)] public float pausedLevel = .22f;
        [Header("Beppe's cadence • seconds after the first beat")]
        [Tooltip("The same four offsets are used at sign-off and on Wednesday. Parcel order comes from the shift card.")]
        public Vector4 beatSeconds = new(0f,.465f,.955f,1.406f);
        [Range(1.95f,3.8f)] public float resolutionSeconds = 2.02f;
        [Header("Locations and sounds")]
        public District[] districts;
        public Recording[] recordings;

        Dictionary<Sound,Recording> index;
        void OnEnable() => index = null;
        void OnValidate() => index = null;
        public Recording Get(Sound id)
        {
            if (index == null)
            {
                index = new Dictionary<Sound,Recording>();
                foreach (var item in recordings) index[item.cue] = item;
            }
            return index[id];
        }
        public District Region(string id) => Array.Find(districts, entry => entry.scene == id);
    }
}
