using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static Oakhaven.EditorTools.RoutePlayChecks;
using static Oakhaven.TownSettings;
using Object = UnityEngine.Object;

namespace Oakhaven.EditorTools
{
    /// <summary>
    /// Accelerated Play Mode checks for the real courier, interactions, quests, time boundaries
    /// and transitions. Approach via reachable grid cells, then use the game's keyboard bindings.
    /// No inventory, flags, conversations, rewards or quest events are injected by this runner.
    /// </summary>
    public static partial class StoryPlayChecks
    {
        static readonly List<string> report = new();
        static readonly HashSet<string> visits = new();
        static string file;
        static int assertions;
        static bool running, shortRoute, pictures;
        static DeliveryGame d;
        static DialogueController Talk => d.Talk;
        static RouteProgress Run => d.Run;
        static TownSettings Times => Game.settings;
        static Tuesday Today => Run.Today;
        static int Now => d.Minute;
        static string Here => Game.Zone.id;
        public static string Status { get; private set; }

        public static string Start(bool early = false, bool capture = true)
        {
            if (running) return Status;
            d = Game.GetComponent<DeliveryGame>();
            if (!d || d.Run.Part != DayPart.Closing || d.Sequencing || Game.Occupied)
                return "Start from closing time after entering Play Mode. " + Snapshot();
            Directory.CreateDirectory(RouteAudit.Evidence);
            Directory.CreateDirectory("Screenshots/Phase3");
            file = RouteAudit.Evidence + (early ? "Early.txt" : "Story.txt");
            report.Clear();
            visits.Clear();
            assertions = 0;
            running = true;
            shortRoute = early;
            pictures = capture;
            Record("Play Mode   /   " + (early ? "Early discoveries, optional errands skipped" : "Four Tuesdays to Wednesday"));
            Record("Accelerated approaches on connected walkable cells. Input System keys for interactions and selections. Clock jumps for boundary checks.");
            Game.StartCoroutine(Supervise(Route()));
            return Status;
        }

        // Surface a failed check to the caller with live context, even when it happened in a nested coroutine.
        static IEnumerator Supervise(IEnumerator steps)
        {
            var stack = new Stack<IEnumerator>();
            stack.Push(steps);
            while (stack.Count > 0)
            {
                object next = null;
                try
                {
                    if (!stack.Peek().MoveNext()) { stack.Pop(); continue; }
                    next = stack.Peek().Current;
                    if (next is IEnumerator iterator) { stack.Push(iterator); continue; }
                }
                catch (Exception ex)
                {
                    Record("FAIL   " + ex.Message + "\n" + Snapshot() + "\n" + Talk.Conversation + "   " + Talk.VisibleText + "\n" + ex.StackTrace);
                    running = false;
                    yield break;
                }
                yield return next;
            }
            running = false;
            Record($"PASS   {assertions} checks, {visits.Count} scenes, {Run.Loop} Tuesdays, Wednesday with staff pass.");
        }

        static void Record(string line)
        {
            Status = line;
            report.Add(line);
            File.WriteAllLines(file,report);
        }

        static void Check(bool success, string reason)
        {
            if (!success) throw new InvalidOperationException(reason);
            assertions++;
        }

        static void Mark(string note) => Record($"{(Run.Wednesday ? "Wed" : "Tue " + Run.Loop)}  {TimeText(Now)}   {Here}   {note}");

        static IEnumerator Until(Func<bool> test, string note, float seconds = 12f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!test() && Time.realtimeSinceStartup < end) yield return null;
            Check(test(), "Timed out waiting for " + note);
        }

        static IEnumerator Capture(string name, float lead = .20f)
        {
            if (!pictures) yield break;
            yield return null;
            yield return null;
            yield return new WaitForSecondsRealtime(lead);
            ScreenCapture.CaptureScreenshot("Screenshots/Phase3/" + name + ".png");
            yield return new WaitForSecondsRealtime(.18f);
        }

        static void Go(string id)
        {
            Status = "Approaching " + id + " in " + Here;
            Near(id);
            Check(Game.Target && Game.Target.id == id, $"Expected {id}, found {Game.Target?.id}.");
        }

        static IEnumerator Use(string id, string first = null)
        {
            Go(id);
            yield return KeyPress(Key.E);
            if (first != null)
            {
                yield return Until(() => Talk.IsOpen,first,3f);
                Check(Talk.Conversation == first,$"Expected {first} on {id}. Found {Talk.Conversation}.");
            }
        }

        static IEnumerator Finish(string stopAt = null)
        {
            float end = Time.realtimeSinceStartup + 24;
            while (Game.Travelling || d.Sequencing)
            {
                if (Time.realtimeSinceStartup > end)
                    throw new TimeoutException("Sequence did not end. Last action " + Status);
                if (Talk.IsOpen)
                {
                    if (Talk.Conversation == stopAt) yield break;
                    yield return KeyPress(Key.E);
                }
                else yield return null;
            }
            yield return null;
            Check(stopAt == null,"Expected a line from " + stopAt);
            Check(!Game.Occupied && !Talk.IsOpen,"Control was not returned to the player.");
        }

        static IEnumerator Chat(string id, string first)
        {
            yield return Use(id,first);
            yield return Finish();
            Mark("E   " + id + "   " + first);
        }

        static IEnumerator Travel(string id,string destination)
        {
            string from = Here;
            yield return Use(id);
            yield return Finish();
            Check(Here == destination,"Failed to go from " + from + " to " + destination);
            Check(Object.FindObjectsByType<PlayerController>(FindObjectsSortMode.None).Length == 1 &&
                Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length == 1 && Camera.allCamerasCount == 1,
                "Duplicate player, camera or event system.");
            Check(Game.clock.IsClockRunning == (!Game.Zone.interior && Run.Tuesday),"Clock running in the wrong location.");
            visits.Add(Here);
            CheckCourier();
            Mark("E   " + from + " / " + id + " → " + destination);
        }

        static IEnumerator Restart(int loop,bool predict = true)
        {
            yield return KeyPress(Key.Tab);
            Check(d.BookOpen && !Game.clock.IsClockRunning, "Tab did not pause time.");
            yield return KeyPress(Key.R);
            if (!shortRoute && loop == 3) yield return Capture("Restart");
            yield return KeyPress(Key.E);
            yield return CheckMorning(loop,predict);
        }

        static IEnumerator CheckMorning(int loop,bool predict)
        {
            yield return Finish("briefing");
            Check(!Game.clock.IsClockRunning && Run.Loop == loop && Now == Times.start && Here == "PostOfficeInterior",
                "Not back at the counter at the start of loop " + loop);
            Check(Today.signed.Count == 0 && !Game.player.HasBike && !Run.memory.HasBoard &&
                Today.boxes == Exchange.None && Today.brothers == Brothers.None && Today.twins == Errand.None,
                "Something physical survived a rewind.");
            Check(Talk.CanPredictNow == (loop > 1),"Incorrect Predict eligibility for briefing.");
            if (predict)
            {
                int count = Talk.PredictionsUsed;
                yield return KeyPress(Key.Enter);
                Check(Talk.Predicting && Talk.VisibleText == Times.Format(d.story.Talk("briefing").lines[0].predictionText),
                    "Courier's paraphrase missing.");
                if (loop == 2) yield return Capture("Predict");
                yield return KeyPress(Key.E);
                Check(Talk.Predicting && Talk.PredictionsUsed == count+1,"Predict reply missing.");
            }
            yield return Finish();
            Mark("Dawn, physical state reset, label remembered" + (predict ? ", Predict + new reply" : ", normal briefing"));
        }

        static IEnumerator Drive(Key key,bool bike)
        {
            bool Riding() => bike ? Game.player.Cycling : Game.player.Skating;
            Check(!Riding(),"Already riding at start of test.");
            yield return KeyPress(key);
            Check(Riding(),key + " failed to mount.");
            var initial = Game.player.transform.position;
            var keyboard = Keyboard.current;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.S));
            yield return new WaitForSecondsRealtime(.32f);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            yield return null;
            yield return null;
            float moved = Vector2.Distance(initial,Game.player.transform.position);
            Check(moved > .2f,key + " failed to move the courier.");
            yield return Capture(bike ? "Bicycle" : "Skateboard");
            yield return KeyPress(key);
            Check(!Riding(),key + " failed to park.");
            Mark($"{key} mount, move {moved:0.00} tiles, park");
        }

        static IEnumerator Route()
        {
            visits.Add(Here);
            if (Game.Target?.id != "Parcel") Go("Parcel");
            Check(Here == "PostOfficeInterior" && Now == 1439 && Game.Target?.id == "Parcel","Wrong opening hook.");
            Mark("Torn parcel targeted. Map unavailable before dawn.");
            if (!shortRoute) yield return Capture("Hook");
            yield return KeyPress(Key.E);
            Check(Talk.Conversation == "opening","Could not read label.");
            yield return KeyPress(Key.E);
            if (!shortRoute) yield return Capture("TornLabel");
            yield return KeyPress(Key.E);
            if (!shortRoute) yield return Capture("Fog",.47f);
            yield return CheckMorning(1,false);
            Check(Run.Knows(Note.Label) && Run.Carrying(Parcel.Valve) && Run.Carrying(Parcel.Reel),"Missing first dispatch.");
            if (shortRoute)
            {
                yield return Early();
                yield break;
            }
            yield return Square();
            yield return Docks();
            yield return Quarter();
            yield return LastMorning();
            yield return Epilogue();
        }
    }
}
