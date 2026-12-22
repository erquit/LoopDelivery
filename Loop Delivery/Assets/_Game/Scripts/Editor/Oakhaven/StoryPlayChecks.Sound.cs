using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static Oakhaven.EditorTools.RoutePlayChecks;

namespace Oakhaven.EditorTools
{
    public static partial class StoryPlayChecks
    {
        static IEnumerator TowerAndPass()
        {
            Check(Now < Times.towerCutoff,"Arrived at the workshop after closing.");
            yield return Visit("TowerDoor","arthur.deliver","ClockTowerWorkshop");
            Check(Today.springFitted && !Game.player.Cycling,"Missing spring or indoor bicycle.");
            yield return Walk("Console");
            yield return Photo("Workshop");
            yield return KeyPress(Key.E);
            yield return Read("console");
            yield return ReadLine();
            Check(Today.stabilized,"Missing stabilization.");
            listener.Begin(5);
            yield return KeyPress(Key.E);
            yield return Until(()=>Run.Wednesday,"Wednesday");
            yield return Photo("Midnight");
            yield return Read("wed.choice");
            SaveMix(shortRoute ? "FirstLightEarly" : "FirstLight");
            yield return ReadLine();
            yield return KeyPress(shortRoute ? Key.E : Key.Enter);
            yield return Until(()=>Talk.IsOpen && Talk.Conversation == (shortRoute?"wed.normal":"wed.predict"),"Beppe's reply");
            if (!shortRoute)
            {
                yield return ReadLine();
                yield return KeyPress(Key.E);
            }
            yield return ReadLine();
            listener.Begin(8);
            yield return KeyPress(Key.E);
            yield return Until(()=>d.PassOpen && Run.HasPass,"Staff pass");
            double opened = AudioSettings.dspTime;
            double fifth = played.Last(item=>item.cue==Sound.DayTwo).time;
            Trace($"Pass opened {(opened-fifth)*1000:0} ms from the fifth sound.");
            Check(Math.Abs(fifth-opened)<.24,"Envelope and chord out of sync.");
            yield return new WaitForSecondsRealtime(.42f);
            yield return Photo("Pass");
            yield return new WaitForSecondsRealtime(3.75f);
            SaveMix(shortRoute ? "DayTwoEarly" : "DayTwo");
            yield return KeyPress(Key.E);
            yield return Read();
            Check(Run.HasPass && Run.Wednesday && !Game.clock.IsClockRunning,"Wednesday did not restore control.");
            Check(Active("Rolls")==!shortRoute,"Incorrect Wednesday bakery callback.");
            Trace("Wednesday free walk unlocked.");
        }

        static IEnumerator WednesdayWalk()
        {
            yield return Street("OfficeExit","Main");
            Check(Active("GreenBike"),"Wednesday bicycle has no sprite.");
            yield return Visit("Bike");
            Check(!Active("GreenBike") && Game.player.HasBike,"Bike prop still present after unlocking.");
            yield return Ride(true);
            yield return Visit("Marta","wed.marta");
            yield return Visit("Teo","wed.twins");
            yield return Photo("Twins");
            yield return Visit("Ada","wed.twins.again");
            yield return Street("DocksRoad","CanalDocks");
            yield return Visit("Simo","wed.brothers");
            yield return Photo("Brothers");
            yield return Visit("RailGino","wed.brothers.again");
            yield return Street("OldRoad","OldTown");
            yield return Visit("Elia","wed.elia");
            yield return Photo("Garden");
            yield return Street("Gate","ClockTowerHill");
            yield return Street("TowerDoor","ClockTowerWorkshop");
            yield return Visit("ArthurInside","wed.arthur");
            yield return Street("WorkshopExit","ClockTowerHill");
            yield return Ride(true);
            yield return Street("HillRoad","OldTown");
            yield return Street("OldRoadWest","CanalDocks");
            yield return Street("SquareRoad","Main");
            yield return Walk("Fountain");
            yield return Photo("Fountain");
            yield return KeyPress(Key.E);
            yield return Until(()=>Talk.IsOpen,"fountain prompt");
            yield return ReadLine();
            yield return KeyPress(Key.Enter);
            yield return Until(()=>Talk.Conversation=="sit","sit");
            yield return ReadLine();
            yield return KeyPress(Key.Enter);
            yield return Until(()=>d.CreditsOpen,"credits");
            yield return Photo("Credits");
            Trace("Fountain credits.");
            yield return KeyPress(Key.Escape);
            yield return Read();
        }

        static void CheckMix()
        {
            Sound[] sequence = {Sound.Bearings,Sound.Maps,Sound.Wheel,Sound.Valve};
            int fifth = played.FindLastIndex(item=>item.cue==Sound.DayTwo);
            Check(fifth>=4 && played.Count(item=>item.cue==Sound.DayTwo)==1,"Chord did not resolve exactly once.");
            var ending = played.Skip(fifth-4).Take(5).ToArray();
            Check(sequence.SequenceEqual(ending.Take(4).Select(item=>item.cue)),"Wednesday order differs from deliveries.");
            int signoffs = 0;
            for (int index=0; index+3<played.Count; index++)
            {
                if (!played.Skip(index).Take(4).Select(item=>item.cue).SequenceEqual(sequence)) continue;
                for (int beat=0; beat<4; beat++)
                    Check(Math.Abs(played[index+beat].time-played[index].time-sound.mix.beatSeconds[beat])<.002,"Incorrect DSP spacing.");
                signoffs++;
            }
            Check(signoffs==2,"Missing Tuesday or Wednesday rhythm.");
            Check(Math.Abs(ending[4].time-ending[0].time-sound.mix.resolutionSeconds)<.002,"Incorrect chord spacing.");
            var cues = new[] {Sound.Stone,Sound.Wood,Sound.Wheels,Sound.Bicycle,Sound.BicycleBell,Sound.Unlock,
                Sound.Valve,Sound.Wheel,Sound.Maps,Sound.Bearings,Sound.Reel,Sound.Mystery,Sound.Tick,Sound.Tock,
                Sound.SeedPacket,Sound.PaintTins,Sound.ToolCase,Sound.Canal,Sound.Birds,Sound.Gears,Sound.Breeze,
                Sound.Gate,Sound.Breaker,Sound.FirstLight,Sound.DayTwo};
            foreach (var cue in cues) Check(played.Any(item=>item.cue==cue),"Missing runtime cue " + cue);
            if (soundOnly) Check(played.Any(item=>item.cue == Sound.BargeHorn),"Barge horn missing.");
            Trace("No stone or wood footsteps while mounted. Tuesday and Wednesday both replayed bearings, maps, wheel, valve.");
            string summary = string.Join("\n", played.GroupBy(item=>item.cue).OrderBy(group=>group.Key).Select(group=>$"{group.Key,-18} {group.Count(),5}"));
            File.WriteAllText(RouteAudit.Evidence + "Audio.txt",
                "Play Mode • " + SoundSetup.Inspect() + "\n" +
                "Single listener. " + underWheels + " footsteps while riding.\n" +
                "Two receipt rhythms. Final scheduled offsets in seconds\n" +
                string.Join("\n", ending.Select(item=>$"{item.cue,-16} {item.time-ending[0].time:0.000}")) +
                "\n\nRecorded game audio, mono files in Screenshots/Phase4\n" +
                string.Join("\n", report.Where(line=>line.Contains(".wav") || line.Contains("fifth sound"))) +
                "\n\nCues fired (including scheduled notes)\n" + summary + "\nPASS   Audio events and DSP scheduling\n");
        }
    }
}
