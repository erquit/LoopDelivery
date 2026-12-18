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
    /// <summary>First-time setup. Rebuilding the streets never overwrites the mix.</summary>
    public static class SoundSetup
    {
        internal const string Path = Data + "Soundtrack.asset";
        const string Library = "Assets/_Game/Audio/Oakhaven";

        public static string Install()
        {
            CheckClean();
            var host = UnityEngine.Object.FindFirstObjectByType<TownSession>();
            if (!host || host.gameObject.scene.name != "Main")
                throw new InvalidOperationException("Open the saved Main scene first.");
            var mix = Asset<TownSoundtrack>(Path);
            if (mix.recordings == null || mix.recordings.Length == 0) Populate(mix);
            Attach(host);
            var scene = host.gameObject.scene;
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Unable to save Main.");
            return $"{mix.districts.Length} soundscapes, {mix.recordings.Length} cues. {Inspect()}";
        }

        internal static void Attach(TownSession host)
        {
            var mix = AssetDatabase.LoadAssetAtPath<TownSoundtrack>(Path);
            if (!mix) return;
            if (!host.TryGetComponent<StreetAudio>(out var stage))
                stage = host.gameObject.AddComponent<StreetAudio>();
            stage.mix = mix;
            EditorUtility.SetDirty(stage);
        }

        public static string Inspect()
        {
            var mix = AssetDatabase.LoadAssetAtPath<TownSoundtrack>(Path);
            foreach (Sound sound in Enum.GetValues(typeof(Sound)))
            {
                var recording = mix.Get(sound);
                if (recording.clips.Length == 0 || recording.clips.Any(c=>!c) || recording.gain <= 0)
                    throw new InvalidDataException("Missing recording for " + sound);
            }
            if (mix.districts.Select(location => location.scene).Distinct().Count() != 8)
                throw new InvalidDataException("Missing district");
            var clips = mix.recordings.SelectMany(r=>r.clips).Concat(mix.districts.Select(d=>d.music)).Distinct().ToArray();
            if (clips.Any(c => !c || c.loadType != AudioClipLoadType.DecompressOnLoad))
                throw new InvalidDataException("Expected each clip to be loaded and decompressed.");
            return $"{clips.Length} unique clips, all DecompressOnLoad at {AudioSettings.outputSampleRate} Hz output.";
        }

        static void Populate(TownSoundtrack mix)
        {
            var clips = AssetDatabase.FindAssets("t:AudioClip",new[] {Library}).Select(g =>
                AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(g))).ToDictionary(c=>c.name);
            var sounds = new List<TownSoundtrack.Recording>();
            void Put(Sound id,float gain,float variation,params string[] names)
            {
                sounds.Add(new TownSoundtrack.Recording { cue=id, gain=gain, variation=variation,
                    clips=names.Select(name=>clips[name]).ToArray() });
            }
            Put(Sound.Stone,.31f,.062f,"footstep_concrete_001","footstep_concrete_002","footstep_concrete_004");
            Put(Sound.Wood,.36f,.042f,"footstep_wood_001","footstep_wood_003");
            Put(Sound.BoardDrop,.32f,.03f,"impactPlank_medium_001");
            Put(Sound.Wheels,.19f,0,"Urethane");
            Put(Sound.Bicycle,.26f,0,"bicycle_spokes-1");
            Put(Sound.BicycleBell,.42f,0,"rotating_bicycle_bell-1");
            Put(Sound.Unlock,.76f,0,"sfx100v2_lock_open_01");
            Put(Sound.StepOff,.21f,.04f,"sfx100v2_wood_hit_01");
            Put(Sound.DoorIn,.24f,.025f,"doorOpen_1");
            Put(Sound.DoorOut,.25f,.025f,"doorClose_2");
            Put(Sound.Chime,.32f,0,"bell_ding2");
            Put(Sound.OpenBook,.19f,.01f,"bookPlace2");
            Put(Sound.CloseBook,.18f,.01f,"bookClose");
            Put(Sound.Page,.82f,.02f,"bookFlip2");
            Put(Sound.Paper,.52f,.03f,"bookFlip1");
            Put(Sound.Ink,.54f,0,"typewriter1");
            Put(Sound.Fabric,.40f,.05f,"cloth2");
            Put(Sound.Tap,.08f,.055f,"tick_001","tick_002");
            Put(Sound.Predict,.29f,0,"pluck_001");
            Put(Sound.Key,.17f,0,"toggle_001");
            Put(Sound.Gate,.33f,0,"metalLatch");
            Put(Sound.Fire,.57f,0,"fire-1_0");
            Put(Sound.Warning,.35f,0,"impactTin_medium_002");
            Put(Sound.BridgeBell,.58f,0,"impactBell_heavy_001");
            Put(Sound.BridgeHinge,.61f,0,"creak2");
            Put(Sound.BridgeLock,.36f,0,"impactMetal_heavy_001");
            Put(Sound.Valve,.71f,0,"Valve");
            Put(Sound.Maps,.53f,0,"Maps");
            Put(Sound.Wheel,.57f,0,"Wheel");
            Put(Sound.Bearings,.78f,0,"Bearings");
            Put(Sound.Reel,.81f,0,"metalClick");
            Put(Sound.Mystery,.36f,0,"dropLeather");
            Put(Sound.SeedPacket,.6f,0,"SeedPacket");
            Put(Sound.PaintTins,.53f,0,"PaintTins");
            Put(Sound.ToolCase,.62f,0,"ToolCase");
            Put(Sound.Wind,.96f,0,"multiwind2");
            Put(Sound.Breaker,.49f,0,"switch_005");
            Put(Sound.Rewind,.56f,0,"Rewind");
            Put(Sound.FirstLight,.44f,0,"FirstLight");
            Put(Sound.DayTwo,.60f,0,"DayTwo");
            Put(Sound.Tick,.54f,0,"ticking clock - tick1");
            Put(Sound.Tock,.62f,0,"ticking clock - tick2");
            Put(Sound.Birds,.26f,0,"birds-isaiah658_0");
            Put(Sound.Fountain,.42f,0,"loop_water_02");
            Put(Sound.Canal,.25f,0,"sfx100v2_loop_water_01");
            Put(Sound.Freight,.155f,0,"sfx100v2_loop_machine_01");
            Put(Sound.Gears,.18f,0,"sfx100v2_loop_machine_03");
            Put(Sound.Breeze,.078f,0,"HillBreeze");
            Put(Sound.ClockBell,.67f,0,"bell_ding2");
            Put(Sound.Thermos,.51f,0,"singlewind2");
            Put(Sound.Glass,.24f,.055f,"glass_002");
            Put(Sound.DistantAir,.095f,0,"sfx100v2_air_01");
            Put(Sound.BargeHorn,.30f,0,"BargeHorn");
            mix.recordings = sounds.OrderBy(s => s.cue).ToArray();

            TownSoundtrack.District Area(string scene,string track,float gain, Sound bed,float level, string point,
                                          Sound detail,float volume,float range=22,float tick=0)
                => new() { scene=scene, music=clips[track], musicGain=gain, bed=bed, bedGain=level, point=point,
                    detail=detail, detailGain=volume, range=range, ticking=tick };
            const string hub = "loopcity_0", quay = "strange_factory_bpm100_0";
            const string old = "ASimpleTrifle_0", hill = "quantum-stone";
            mix.districts = new[]
            {
                Area("Main",hub,.145f,Sound.Birds,1,"Fountain",Sound.Fountain,1,18),
                Area("PostOfficeInterior",hub,.077f,Sound.DistantAir,.46f,"Counter",Sound.Birds,.21f,13,.44f),
                Area("CanalDocks",quay,.105f,Sound.Canal,1,"Bridge",Sound.Freight,1,28),
                Area("GinoHouseInterior",quay,.045f,Sound.Canal,.54f,"GinoExit",Sound.DistantAir,.42f,13,.27f),
                Area("OldTown",old,.22f,Sound.Breeze,.86f,"Elia",Sound.Birds,1,29),
                Area("MeridianAtelierInterior",old,.128f,Sound.DistantAir,.35f,"Ledger",Sound.Gears,.4f,11,.66f),
                Area("ClockTowerHill",hill,.38f,Sound.Breeze,1,"TowerDoor",Sound.Gears,1,36,.94f),
                Area("ClockTowerWorkshop",hill,.205f,Sound.Gears,1,"Mechanism",Sound.Freight,.67f,15,1),
            };
            EditorUtility.SetDirty(mix);
            AssetDatabase.SaveAssetIfDirty(mix);
        }
    }
}
