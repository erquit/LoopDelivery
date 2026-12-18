using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static Oakhaven.EditorTools.RoutePlayChecks;

namespace Oakhaven.EditorTools
{
    /// <summary>
    /// The foot test reaches the final morning via the accelerated discovery route. FullTrip
    /// uses real movement throughout. Reading time is reported separately from travel.
    /// </summary>
    public static partial class StoryPlayChecks
    {
        static StreetAudio sound;
        static MixCapture listener;
        static readonly List<(Sound cue,double time)> played = new();
        static int underWheels;
        static bool photos, soundOnly;
        const string Shots = "Screenshots/Phase4/";

        public static string StartPaced(bool foot=false, float wordsPerMinute=0, bool capture=true, bool audioOnly=false)
        {
            if (running) return Status;
            d = Game.GetComponent<DeliveryGame>();
            if (Run.Part != DayPart.Closing || d.Sequencing || Game.Occupied)
                return "Begin a fresh play session first.";
            Directory.CreateDirectory(RouteAudit.Evidence);
            Directory.CreateDirectory(Shots);
            soundOnly = audioOnly && !foot;
            file = RouteAudit.Evidence + (soundOnly ? "SoundRun" : foot ? "Foot" : wordsPerMinute > 0 ? "Playthrough" : "Keyboard") + ".txt";
            report.Clear();
            visits.Clear();
            visits.Add(Here);
            assertions = wordsRead = underWheels = 0;
            distance = readSeconds = 0;
            running = true;
            shortRoute = foot;
            pictures = false;
            photos = capture && !foot;
            played.Clear();
            readingRate = wordsPerMinute;
            sound = Game.GetComponent<StreetAudio>();
            listener = UnityEngine.Object.FindFirstObjectByType<AudioListener>().gameObject.AddComponent<MixCapture>();
            sound.Played += Observe;
            runStart = Real;
            Record(soundOnly ? "Audio test. Reachable-cell approaches, real input at each stop and for motion samples, clock jumps at scheduled events." :
                foot ? "Final run on foot. Accelerated discovery before the timed start." :
                "Continuous Play Mode. Keyboard movement and interactions. No warps or clock injection.");
            Record($"walk {Times.walk:0.00}, board {Times.skate:0.00}, bike {Times.cycle:0.00} tiles/s. " +
                $"Clock {Times.gameMinutesPerSecond:0.000} min/s. Dialogue " +
                (readingRate>0 ? $"{readingRate:0} wpm + 0.65 s per line." : "advanced immediately."));
            Game.StartCoroutine(Supervise(foot ? OnFoot() : FullTrip()));
            return Status;
        }

        static void Observe(Sound cue,double time)
        {
            played.Add((cue,time));
            if ((cue == Sound.Stone || cue == Sound.Wood) && (Game.player.Cycling || Game.player.Skating))
                underWheels++;
        }

        static void SaveMix(string name) => Trace(listener.Save(Shots + name + ".wav"));

        static IEnumerator Photo(string title)
        {
            if (!photos) yield break;
            yield return null;
            yield return null;
            yield return new WaitForSecondsRealtime(.18f);
            ScreenCapture.CaptureScreenshot(Shots + title + ".png");
            yield return new WaitForSecondsRealtime(.18f);
        }

        static IEnumerator OnFoot()
        {
            yield return KeyPress(Key.E);
            yield return CheckMorning(1,false);
            yield return Travel("OfficeExit","Main");
            yield return Travel("DocksRoad","CanalDocks");
            yield return Travel("OldRoad","OldTown");
            yield return Trade();
            yield return Restart(2,false);
            runStart = Real;
            Trace("Start of unassisted final run on foot, regular mail optional.");
            yield return Visit("Parcel","parcel.claim");
            yield return Street("OfficeExit","Main");
            listener.Begin(8);
            yield return Walk("DocksRoad");
            SaveMix("Stone");
            yield return Street("DocksRoad","CanalDocks");
            yield return Walk("BridgeWest");
            Check(!Game.Zone.raisedBridge.enabled,"Bridge closed too early.");
            int crossing = played.Count;
            listener.Begin(9);
            yield return Walk("BridgeEast");
            yield return new WaitForSecondsRealtime(.25f);
            SaveMix("Crossing");
            Check(played.Skip(crossing).Any(item=>item.cue==Sound.Wood) && played.Any(item=>item.cue==Sound.Stone),"Missing surface contrast.");
            yield return Street("OldRoad","OldTown");
            yield return Street("Gate","ClockTowerHill");
            yield return Walk("TowerDoor");
            Trace($"On foot at the tower with {Times.towerCutoff-Now} minutes remaining.");
            Check(!Game.player.HasBike && !Run.memory.HasBoard,"Unexpected transport.");
            Check(Now<Times.towerCutoff,"Foot route is impossible.");
            yield return TowerAndPass();
            sound.Played -= Observe;
        }

        static IEnumerator Rebrief(int number)
        {
            yield return Read("briefing");
            Check(Run.Loop == number && Now == Times.start && !Game.player.HasBike && !Run.memory.HasBoard,"Incorrect rewind.");
            Check(Talk.CanPredictNow,"Predict unavailable.");
            yield return KeyPress(Key.Enter);
            yield return Read();
            Trace("New briefing predicted. Dawn reset.");
        }

        static IEnumerator NextShift(int number)
        {
            yield return KeyPress(Key.Tab);
            yield return KeyPress(Key.R);
            if (readingRate>0) yield return new WaitForSecondsRealtime(3);
            yield return KeyPress(Key.E);
            yield return Rebrief(number);
        }

        static IEnumerator Ride(bool bike)
        {
            yield return KeyPress(bike ? Key.Space : Key.C);
            Check(bike ? Game.player.Cycling : Game.player.Skating,"Ride unavailable.");
        }

        static IEnumerator SampleMotion(float seconds)
        {
            Steer(Vector2Int.down);
            yield return new WaitForSecondsRealtime(seconds);
            Steer(Vector2Int.zero);
            yield return null;
            yield return null;
        }

        static IEnumerator FullTrip()
        {
            yield return Photo("Hook");
            yield return Visit("Parcel","opening");
            Check(Run.Loop==1,"First morning missing.");
            yield return Photo("PostOffice");
            if (soundOnly) yield return SampleMotion(.8f);
            yield return KeyPress(Key.Tab);
            yield return KeyPress(Key.RightArrow);
            yield return Photo("Today");
            if (readingRate>0) yield return new WaitForSecondsRealtime(5);
            yield return KeyPress(Key.E);
            Check(Game.map.PinnedId=="Rosa","Rosa not locked.");
            yield return Street("OfficeExit","Main");
            CheckBearing("Rosa");
            yield return Photo("Arrow");
            yield return KeyPress(Key.M);
            CheckCourier();
            yield return Photo("Map");
            if (readingRate>0) yield return new WaitForSecondsRealtime(5);
            yield return KeyPress(Key.M);
            CheckBearing("Rosa");
            if (soundOnly) yield return SampleMotion(.85f);
            yield return Visit("Nico","nico.intro");
            if (readingRate > 0)
            {
                yield return Street("OfficeDoor","PostOfficeInterior");
                yield return Visit("Board","board.borrow");
                yield return Street("OfficeExit","Main");
                yield return Ride(false);
            }
            yield return Walk("Ivo");
            yield return Photo("Square");
            yield return Visit("Ivo","ivo");
            yield return Visit("Teo","teo.coffee");
            yield return Visit("Ada","ada.gelato");
            yield return Visit("Teo","teo.finish");
            yield return Visit("Marta","marta");
            yield return Visit("Marta","marta.again");
            if (soundOnly) yield return At(Times.fire);
            yield return Visit("Rosa","rosa.late");
            Check(Today.ShiftComplete && Run.HelpedTwins && Run.Knows(Note.Fire),"Missing signatures or twin clue.");
            yield return Street("OfficeDoor","PostOfficeInterior");
            yield return Walk("Counter");
            yield return KeyPress(Key.E);
            yield return Until(()=>Talk.IsOpen,"sign-off");
            yield return ReadLine();
            listener.Begin(3);
            yield return KeyPress(Key.E);
            yield return Rebrief(2);
            SaveMix("SignOff");
            yield return Visit("Board","board.borrow");
            yield return Street("OfficeExit","Main");
            listener.Begin(7);
            yield return Ride(false);
            if (soundOnly) yield return SampleMotion(.72f);
            yield return Walk("Rosa");
            SaveMix(soundOnly ? "BoardStart" : "Board");
            yield return Visit("Rosa","rosa.early");
            Check(Today.savedOven,"Missed bakery window.");
            yield return Street("DocksRoad","CanalDocks");
            if (readingRate > 0) yield return Visit("Thermos","thermos");
            yield return Street("GinoDoor","GinoHouseInterior");
            if (readingRate > 0) yield return Visit("Photo","photo");
            yield return Walk("Gino");
            yield return Photo("CanalHouse");
            yield return Visit("Gino","gino.reel");
            yield return Street("GinoExit","CanalDocks");
            yield return Visit("Fisherman","fisherman");
            yield return Walk("BridgeWest");
            yield return Photo("Docks");
            if (soundOnly)
            {
                listener.Begin(4);
                yield return At(Times.bridgeUp);
                yield return new WaitForSecondsRealtime(2.6f);
                SaveMix("Barge");
            }
            if (Game.Zone.raisedBridge.enabled) yield return CrossWhenOpen();
            else if (readingRate > 0) yield return Visit("BridgeWest","bridge");
            yield return Visit("Simo","simo.sign");
            yield return Visit("Clipboard","clipboard");
            yield return Street("GinoDoor","GinoHouseInterior");
            yield return Visit("Gino","gino.photo");
            Check(Run.Knows(Note.Bicycle),"Missing bicycle code.");
            yield return NextShift(3);
            yield return Street("OfficeExit","Main");
            yield return Visit("Bike");
            listener.Begin(7);
            yield return Ride(true);
            if (soundOnly) yield return SampleMotion(.75f);
            yield return Street("DocksRoad","CanalDocks");
            SaveMix(soundOnly ? "BikeStart" : "Bicycle");
            yield return Street("OldRoad","OldTown");
            if (readingRate > 0) yield return Visit("Gate","gate.locked");
            yield return Visit("Vera","vera.swap");
            yield return Walk("Elia");
            yield return Photo("OldTown");
            yield return Visit("Elia","elia.swap");
            yield return Visit("Marco","marco.swap");
            if (readingRate > 0) yield return Visit("Vera","vera.inside");
            yield return Street("MeridianDoor","MeridianAtelierInterior");
            yield return Walk("Ledger");
            yield return Photo("Atelier");
            yield return Visit("Ledger","vera.ledger");
            Check(Run.Knows(Note.Address) && Run.Knows(Note.Gate),"Missing gate code.");
            yield return KeyPress(Key.Tab);
            yield return KeyPress(Key.LeftArrow);
            yield return Photo("Memories");
            if (readingRate>0) yield return new WaitForSecondsRealtime(5);
            yield return KeyPress(Key.Tab);
            if (readingRate > 0)
            {
                // Check the address first. At this point the courier has a code but no parcel.
                yield return Visit("VeraInside","vera.again");
                yield return Street("AtelierExit","OldTown");
                yield return Street("Gate","ClockTowerHill");
                yield return Walk("TowerDoor");
                string answer = Now >= Times.towerCutoff ? "tower.late" : "arthur.wait";
                yield return Visit("TowerDoor",answer);
                Trace("Visited the tower before collecting the parcel. " + answer);
            }
            yield return NextShift(4);
            yield return Visit("Parcel","parcel.claim");
            yield return Street("OfficeExit","Main");
            yield return Visit("Bike");
            yield return Ride(true);
            yield return Visit("Rosa","rosa.early");
            Check(Today.savedOven && Today.ateRoll,"Missing roll.");
            yield return Street("DocksRoad","CanalDocks");
            yield return Walk("BridgeEast");
            Check(Now < Times.bridgeUp,"Missed the first crossing.");
            yield return Street("OldRoad","OldTown");
            yield return Street("Gate","ClockTowerHill");
            yield return Walk("TowerDoor");
            if (!soundOnly) Trace($"By bicycle via Rosa with {Times.towerCutoff-Now} minutes remaining.");
            yield return Photo("Hill");
            yield return TowerAndPass();
            yield return WednesdayWalk();
            if (!soundOnly) Trace($"Travel {distance:0.0} tiles. Dialogue {wordsRead} words. Modeled reading {readSeconds:0.0} s. Wall time {Real-runStart:0.0} s.");
            Check(underWheels==0,"A footstep played while riding.");
            CheckMix();
            sound.Played -= Observe;
        }
    }
}
