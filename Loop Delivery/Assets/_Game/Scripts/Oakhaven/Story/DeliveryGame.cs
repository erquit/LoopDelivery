using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static Oakhaven.TownSettings;

namespace Oakhaven
{
    /// <summary>
    /// The orchestration layer. One interaction owns the modal at a time. Quest handlers only
    /// commit state after a completed line or choice, so cancelling never loses an item.
    /// </summary>
    [RequireComponent(typeof(TownSession)), DefaultExecutionOrder(-10)]
    public sealed partial class DeliveryGame : MonoBehaviour
    {
        public TownStory story;
        public TabMenu ledger;
        public Sprite[] ginoFrames, blossoms;
        public TownSession Game { get; private set; }
        public RouteProgress Run { get; private set; }
        public DialogueController Talk { get; private set; }
        public bool BookOpen { get; private set; }
        public bool Sequencing { get; private set; }
        public bool PassOpen { get; private set; }
        public bool CreditsOpen { get; private set; }
        public int Minute => Run.Part == DayPart.Closing ? 1439 :
            (int)(Game.clock.GetCurrentGameTimeInSeconds() / 60);
        public event Action<string> Cue;
        public event Action<Parcel> Signed;
        public event Action<Parcel[],bool> Rhythm;

        TownSettings Times => Game.settings;
        // The envelope text and the last receipt sound share a single timeline.
        float ReceiptTime => TryGetComponent<StreetAudio>(out var audio) && audio.mix ?
            audio.mix.resolutionSeconds + .075f : 2.095f;
        TownZone Zone => Game.Zone;
        Tuesday Today => Run.Today;
        Choice Result => Talk.Result;
        bool Accepted => Result == Choice.Continue;
        bool Knows(Note key) => Run.Knows(key);
        bool Have(Parcel item) => Run.Carrying(item);
        bool Met(string key) => Today.Met(key);
        bool Fire => Run.Tuesday && Minute >= Times.fire && !Today.savedOven;
        bool Closed => Run.Tuesday && Times.BridgeRaised(Minute);
        bool TooLate => Run.Tuesday && Minute >= Times.towerCutoff;
        bool EndOfDay => Run.Tuesday && Minute >= 1439;
        bool AllowMap => Run != null && Run.Part != DayPart.Closing;
        int previousMinute = -1;
        string lastBank;
        bool bridgeWasUp;
        WorkdayHud hud;
        RouteNotebook book;
        Daybreak dawn;

        void Awake()
        {
            Game = GetComponent<TownSession>();
            Run = new RouteProgress(Game,story);
            Game.Entered += Enter;
            Game.Interaction = Interact;
            Game.Prompt = Caption;
            Game.AllowMap = () => AllowMap;
            Game.MapChanged += OnMap;
        }

        void Start()
        {
            dawn = new Daybreak(Game.canvas, Times);
            hud = new WorkdayHud(Game.canvas,Times);
            book = new RouteNotebook(ledger,Game);
            book.Chosen += NotebookAction;
            Talk = gameObject.AddComponent<DialogueController>();
            Talk.BindRoute(Game, story);
            Game.map.SetStopVisible("Arthur",false);
            Game.map.SetStopVisible("ArthurInside",false);
            Game.map.SetStopVisible("Ledger",false);
            Begin(Opening());
        }

        void OnDestroy()
        {
            if (!Game) return;
            Game.Entered -= Enter;
            Game.MapChanged -= OnMap;
            Game.Interaction = null;
            Game.Prompt = null;
            Game.AllowMap = null;
        }

        void OnMap(bool open)
        {
            Cue?.Invoke(open ? "paper" : "close");
            SetClock();
        }

        void SetClock()
        {
            bool run = Run.Tuesday && !Game.Occupied && !Game.Paused && Zone && !Zone.interior;
            if (Game.clock.IsClockRunning == run) return;
            if (run) Game.clock.StartClock();
            else Game.clock.StopClock(false);
        }

        void Update()
        {
            if (Game.Paused || Game.Travelling || Sequencing) return;
            if (BookOpen) { book.Tick(); return; }
            if (Game.map.IsExpanded) return;
            SetClock();
            if (EndOfDay) { Begin(Rewind()); return; }
            if (Zone.raisedBridge)
            {
                var x = Game.player.transform.position.x;
                if (x <= Zone.Find("BridgeWest").Position.x + .55f) lastBank = "BridgeWest";
                if (x >= Zone.Find("BridgeEast").Position.x - .55f) lastBank = "BridgeEast";
            }
            if (previousMinute != Minute) RefreshWorld();
            if (AllowMap && Game.InputReady && Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
                OpenNotebook();
        }

        void LateUpdate()
        {
            if (hud == null) return;
            hud.Visible(!Game.Occupied && !Game.Paused);
            if (!Game.Occupied && !Game.Paused)
                hud.Draw(Run,Minute,Goal(),Closed,Fire);
        }

        void Begin(IEnumerator action)
        {
            if (Sequencing) return;
            Sequencing = true;
            Game.SetModal(true);
            SetClock();
            StartCoroutine(Perform(action));
        }

        IEnumerator Perform(IEnumerator action)
        {
            yield return action;
            Sequencing = false;
            Game.SetModal(false);
            if (!Game.Travelling) RefreshWorld();
            SetClock();
        }

        IEnumerator Say(string key, string action = "Continue", string cancel = "Back", string alternative = null)
        {
            var script = story.Talk(key);
            int resume = Today.resumeAfter.TryGetValue(key,out int heard) ? heard : Met(key) ? script.lines.Length : 0;
            Talk.BeginStreet(script,action,cancel,alternative,resume);
            Cue?.Invoke("talk");
            while (Talk.IsOpen) yield return null;
            // Tag what actually played, including a declined offer, not just the resident's name.
            Today.spoken.Add(key);
            if (Result == Choice.Cancel) Today.resumeAfter[key] = Talk.LineIndex + 1;
            else Today.resumeAfter.Remove(key);
            Game.Consume();
        }

        IEnumerator Opening()
        {
            var fader = ScreenFader.Instance;
            if (fader) yield return fader.FadeOut(0);
            yield return MatchDesk();
            dawn.Night(true);
            if (fader) yield return fader.FadeIn(Times.fadeSeconds);
        }

        IEnumerator MatchDesk()
        {
            yield return Game.MatchCut("PostOfficeInterior","Arrival");
            // Frame the torn label exactly the same way at 23:59 and at dawn.
            Game.Relocate(Zone.Find("Parcel").Position + new Vector2(1.05f,-.78f));
        }

        IEnumerator FirstParcel()
        {
            yield return Say("opening","Sketch the seal",null);
            Run.Learn(Note.Label);
            yield return Rewind();
        }

        IEnumerator ResetAtDawn()
        {
            Run.StartTuesday();
            Game.map.Pin(null);
            Game.map.SetStopVisible("Board",true);
            Game.map.SetStopVisible("Bike",true);
            Game.map.SetStopVisible("Parcel",true);
            Game.map.SetStopVisible("Ledger",Knows(Note.Address));
            previousMinute = -1;
            bridgeWasUp = false;
            yield return MatchDesk();
        }

        IEnumerator Rewind()
        {
            Game.clock.StopClock(false);
            Cue?.Invoke("rewind");
            yield return dawn.Rewind(ResetAtDawn,Times.rewindSeconds);
            Cue?.Invoke("dawn");
            string key = Run.Loop == 1 ? "wake.first" : Run.FinalRun ? "wake.tower" :
                Knows(Note.Bicycle) || Knows(Note.Meridian) ? "wake.vera" :
                Run.LastFire ? "wake.fire" : Run.SavedLastMorning ? "wake.roll" :
                Knows(Note.Twins) ? "wake.docks" : "wake.loop";
            if (Run.Loop == 2 && key != "wake.loop") yield return Say("wake.loop",cancel:null);
            yield return Say(key,cancel:null);
            yield return Say("briefing","Take today's mail",null);
            if (Run.FinalRun) hud.Notify("Arthur's address survived. Pick up #0000 here.", "Mystery");
            else if (Run.Loop == 1) hud.Notify("WASD or arrows to move    •    E to interact", "Letter");
            else hud.Notify("You remember. Check Tab for your notes.", "Sun");
        }

        void Enter(TownZone zone)
        {
            zone.Available = Available;
            if (zone.raisedBridge)
                lastBank = Game.player.transform.position.x < zone.Find("Bridge").Position.x ? "BridgeWest" : "BridgeEast";
            if (Run.Wednesday) WednesdayVisits.Apply(zone, Run, ginoFrames, blossoms);
            RefreshWorld();
        }

        void RefreshWorld()
        {
            if (!Zone) return;
            int now = Minute;
            if (Run.Tuesday && previousMinute >= 0)
            {
                if (previousMinute < Times.fire && Fire)
                {
                    Run.memory.LearnBakeryFire();
                    Run.Learn(Note.Fire);
                    Cue?.Invoke("oven");
                    hud?.Notify("Smoke at the bakery. Rosa can still sign.", "Valve");
                }
                if (previousMinute < Times.towerCutoff && TooLate && Knows(Note.Address))
                {
                    Cue?.Invoke("hour");
                    hud?.Notify("The clock test has begun. Tab lets you restart.", "Clock");
                }
            }
            if (Run.Tuesday && Closed != bridgeWasUp && Zone.raisedBridge)
            {
                Run.Learn(Note.Crossing);
                Cue?.Invoke("bell");
                hud?.Notify(Closed ? $"Drawbridge up until {TimeText(Times.bridgeDown)}. Tab to wait." :
                    "The crossing is open again.", "Clock");
            }
            bridgeWasUp = Closed;
            previousMinute = now;
            if (Zone.raisedBridge)
            {
                var blocker = Zone.raisedBridge;
                Vector2 local = blocker.transform.InverseTransformPoint(Game.player.transform.position);
                if (Closed && Mathf.Abs(local.x) < blocker.size.x * .5f + .44f && Mathf.Abs(local.y) < blocker.size.y * .5f)
                    Game.Relocate(Zone.Find(lastBank).Position);
                blocker.enabled = Closed;
            }
            if (Zone.scenery)
                Zone.scenery.Refresh(now,Today.savedOven,Closed,Today.gateOpen,Run.Wednesday,
                    Run.HelpedTwins,Run.HelpedBrothers,Run.Wednesday || Today.boxes >= Exchange.Paint,Times);
            Zone.SetProp("GreenBike",!Game.player.HasBike && (!Run.Wednesday || Knows(Note.Bicycle)));
            if (!Run.Wednesday)
            {
                Zone.SetProp("Board",!Run.memory.HasBoard && !Run.memory.BoardReturnedToday);
                Zone.SetProp("Parcel",!Have(Parcel.Mystery) && Run.Part != DayPart.Workshop);
                Zone.SetProp("Lunch flask",Today.brothers == Brothers.None);
                Zone.SetProp("Photo",Today.brothers is Brothers.None or Brothers.Complete);
            }
            Zone.SetProp("Spring",Today.springFitted);
            Zone.SetProp("GraphFlat",Today.stabilized);
            Zone.SetProp("GraphDown",!Today.stabilized);
        }
    }
}
