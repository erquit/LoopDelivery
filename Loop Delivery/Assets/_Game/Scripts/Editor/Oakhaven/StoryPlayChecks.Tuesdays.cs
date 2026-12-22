using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static Oakhaven.EditorTools.RoutePlayChecks;
using static Oakhaven.TownSettings;

namespace Oakhaven.EditorTools
{
    public static partial class StoryPlayChecks
    {
        static bool Active(string name) =>
            Game.Zone.GetComponentsInChildren<Transform>().Any(t => t.name == name && t.gameObject.activeInHierarchy);

        static IEnumerator At(int minute)
        {
            Check(Now <= minute,"Already past " + TimeText(minute));
            if (Now < minute) Check(Game.clock.TryAdvanceTo((uint)(minute*60),true),"Clock jump failed.");
            yield return null;
            yield return null;
            Check(Now == minute,"Missed exact boundary at " + TimeText(minute));
        }

        static IEnumerator Square()
        {
            yield return Capture("Morning");
            yield return KeyPress(Key.Tab);
            Check(d.BookOpen && !Game.clock.IsClockRunning,"Tab did not open.");
            yield return Capture("Journal");
            yield return KeyPress(Key.RightArrow);
            yield return Capture("Packages");
            yield return KeyPress(Key.RightArrow);
            yield return Capture("Tasks");
            yield return KeyPress(Key.LeftArrow);
            yield return KeyPress(Key.W);
            yield return Capture("WaitPreview");
            yield return KeyPress(Key.Escape);
            Check(d.BookOpen && Now == Times.start && !Game.Paused,"Wait cancellation changed the day.");
            yield return KeyPress(Key.E);
            Check(!d.BookOpen && Game.map.PinnedId == "Rosa","Notebook did not pin Rosa.");
            yield return Travel("OfficeExit","Main");
            Check(Game.map.PinnedId == "Rosa","Destination lost across office threshold.");
            CheckBearing("Rosa");
            yield return Capture("Arrow");
            yield return KeyPress(Key.M);
            Check(Game.map.IsExpanded && !Game.clock.IsClockRunning,"M did not pause the shift.");
            yield return KeyPress(Key.DownArrow);
            yield return KeyPress(Key.Enter);
            string pin = Game.map.PinnedId;
            Check(!string.IsNullOrEmpty(pin),"Enter did not lock map selection.");
            CheckCourier();
            yield return Capture("Map");
            yield return KeyPress(Key.M);
            Check(!Game.map.IsExpanded && Game.clock.IsClockRunning,"M did not return to the street.");
            Mark("Tab wait cancelled, notebook pin retained at door, M + arrow + Enter locked " + pin);
            yield return Chat("Teo","teo.busy");
            yield return Chat("Teo","teo.later");
            Go("Rosa");
            yield return At(Times.fire-1);
            Check(!Active("BakeryLate") && !Run.Knows(Note.Fire),"Bakery caught fire early.");
            yield return At(Times.fire);
            Check(Run.Knows(Note.Fire),"Fire not learned at cutoff.");
            Mark("S1 fire started at the cutoff without the valve");
            yield return Capture("BakeryFire",.08f);
            yield return At(Times.fire+4);
            Check(Active("BakeryLate") && !Active("BakeryGood"),"Late bakery window missing.");
            yield return Capture("BakeryLate");
            yield return Chat("Rosa","rosa.late");
            Check(Run.Signed(Parcel.Valve) && !Today.savedOven,"Late delivery failed.");
            yield return Chat("Rosa","rosa.after");
            yield return Chat("Ivo","ivo");
            yield return Use("Marta","marta");
            Check(!Talk.CanPredictNow,"Marta was predictable before the first conversation.");
            string opening = Talk.VisibleText;
            int m = Now;
            yield return Capture("Marta");
            Check(m == Now && !Game.clock.IsClockRunning,"Dialogue advanced the clock.");
            yield return KeyPress(Key.Escape);
            Check(!Game.Paused && Run.Carrying(Parcel.Wheel) && !Run.Signed(Parcel.Wheel),"Cancel signed the delivery.");
            yield return Use("Marta","marta");
            Check(Talk.VisibleText != opening && Talk.VisibleText == d.story.Talk("marta").returnText,"Did not acknowledge the interrupted delivery.");
            yield return Capture("MartaReturn");
            yield return KeyPress(Key.E);
            Check(Talk.LineIndex == 1 && Talk.VisibleText == d.story.Talk("marta").lines[1].text,"Unread lines were lost.");
            yield return Finish();
            yield return Use("Marta","marta.again");
            Check(Talk.VisibleText != opening,"Marta repeated first contact.");
            yield return Capture("MartaAgain");
            yield return Finish();
            Mark("Marta cancelled, returned with a reminder, continued the unread dialogue and acknowledged delivery");
            yield return Chat("Nico","nico.intro");
            Check(Today.ShiftComplete && Run.Knows(Note.Board),"Dispatch incomplete or Nico's description missing.");
            yield return Chat("Teo","teo.coffee");
            yield return Chat("Teo","teo.wait");
            yield return Chat("Ada","ada.gelato");
            yield return Chat("Teo","teo.finish");
            Check(Today.twins == Errand.Complete && Run.Knows(Note.Twins),"Missing twins' discovery.");
            yield return Chat("Ada","ada.thanks");
            yield return Travel("OfficeDoor","PostOfficeInterior");
            yield return Chat("Board","board.borrow");
            yield return Travel("OfficeExit","Main");
            yield return Drive(Key.C,false);
            yield return Travel("OfficeDoor","PostOfficeInterior");
            yield return Use("Counter","office.done");
            yield return KeyPress(Key.E);
            yield return CheckMorning(2,true);
            Check(Run.MapDeliveredEarlier && Run.Knows(Note.Fire) && Run.Knows(Note.Board) &&
                Run.Knows(Note.Twins) && Run.Knows(Note.Label),"Cross-loop knowledge lost.");
        }

        static IEnumerator Docks()
        {
            yield return Chat("Board","board.borrow");
            yield return Travel("OfficeExit","Main");
            yield return Chat("Rosa","rosa.early");
            Check(Today.savedOven && Run.Knows(Note.Roll),"Early valve failed.");
            Go("Rosa");
            yield return At(Times.fire);
            Check(Active("BakeryGood") && !Active("BakeryLate"),"Saved window missing.");
            yield return Capture("BakerySaved");
            yield return Chat("Rosa","rosa.safe");
            yield return Use("Marta","marta");
            Check(Talk.CanPredictNow,"Marta did not recognize what was heard on Tuesday 1.");
            yield return KeyPress(Key.Enter);
            Check(Talk.Predicting,"Predict did not start.");
            yield return Capture("MartaPredict");
            yield return KeyPress(Key.E);
            Check(Talk.VisibleText == Times.Format(d.story.Talk("marta").lines[0].predictionReply),"Unexpected Marta reply.");
            yield return Finish();
            Check(Run.Signed(Parcel.Wheel),"Marta did not sign after Predict.");
            yield return Use("Nico","nico.bearings");
            yield return Finish("nico.offer");
            yield return Capture("NicoFavor");
            yield return Finish();
            Check(!Run.memory.HasBoard && Run.memory.BoardReturnedToday && Today.delegated &&
                Run.Signed(Parcel.Maps) && Today.ShiftComplete,"Nico did not deliver the maps.");
            yield return Chat("Ivo","ivo.nico");
            Mark("S1 warm window, normal Marta Predict, Nico returned the board and signed off Ivo's maps");
            yield return Travel("DocksRoad","CanalDocks");
            yield return Travel("GinoDoor","GinoHouseInterior");
            yield return Chat("Gino","gino.reel");
            Check(Today.brothers == Brothers.LunchAndPhoto && !Run.Carrying(Parcel.Reel),"Missing lunch.");
            yield return Chat("Gino","gino.wait");
            yield return Travel("GinoExit","CanalDocks");
            yield return Use("Fisherman","fisherman");
            yield return KeyPress(Key.Escape);
            Check(!Run.Knows(Note.Gossip),"Leaving the pier awarded an unheard clue.");
            yield return Use("Fisherman","fisherman");
            Check(Talk.VisibleText == Times.Format(d.story.Talk("fisherman").returnText),"Missing angler reminder.");
            yield return KeyPress(Key.E);
            Check(Talk.LineIndex == 1 && Talk.VisibleText == d.story.Talk("fisherman").lines[1].text,"Skipped the angler's gossip.");
            yield return Finish();
            Mark("Resumed the angler's directions and heard the Old Town clue after cancelling.");
            yield return Chat("Fisherman","fisherman.again");
            Check(Run.Knows(Note.Crossing) && Run.Knows(Note.Gossip),"Missing gossip or timetable.");
            Go("BridgeWest");
            yield return At(Times.bridgeUp-1);
            Check(!Game.Zone.raisedBridge.enabled,"Bridge blocked before lift.");
            Check(Grid().Path(Game.Zone.Find("Simo")).Length != 0,"No crossing before lift.");
            yield return At(Times.bridgeUp);
            Check(Game.Zone.raisedBridge.enabled,"Bridge still open at lift time.");
            Check(Grid().Path(Game.Zone.Find("Simo")).Length == 0,"Could walk around the raised bridge.");
            Mark("Q1 bridge blocked access to Simo at " + TimeText(Times.bridgeUp));
            yield return Chat("BridgeWest","bridge.closed");
            yield return new WaitForSecondsRealtime(1.25f);
            yield return At((Times.bridgeUp+Times.bridgeDown)/2);
            yield return Capture("Barge");
            yield return At(Times.bridgeDown-1);
            Check(Game.Zone.raisedBridge.enabled,"Bridge down early.");
            yield return At(Times.bridgeDown);
            Check(!Game.Zone.raisedBridge.enabled && Grid().Path(Game.Zone.Find("Simo")).Length > 0,"Bridge failed to reopen.");
            Mark("Q1 bridge reopened on schedule");
            yield return Chat("Simo","simo.sign");
            Check(Today.brothers == Brothers.SignedPhoto,"Missing signature.");
            yield return Chat("Clipboard","clipboard");
            yield return Chat("Simo","simo.signed");
            Check(Run.Knows(Note.Meridian),"Missing shipping discovery.");
            yield return Travel("GinoDoor","GinoHouseInterior");
            yield return Use("Gino","gino.photo");
            yield return KeyPress(Key.E);
            yield return Capture("Code");
            yield return Finish();
            Check(Run.Knows(Note.Bicycle) && Run.HelpedBrothers,"Bicycle code missing.");
            yield return Chat("Gino","gino.again");
            Mark("Q2 fishing reel, lunch, signed photo, shipping clipboard and saved bike combination. Q3 fisherman gossip retained.");
            yield return Restart(3);
        }

        static IEnumerator Trade()
        {
            yield return Chat("Gate","gate.locked");
            Check(!Today.gateOpen && Here == "OldTown","Gate bypassed.");
            yield return Chat("Vera","vera.swap");
            Check(Today.boxes == Exchange.Seeds,"No seeds from Vera.");
            yield return Chat("Vera","vera.wait");
            yield return Chat("Elia","elia.swap");
            Check(Today.boxes == Exchange.Paint,"No paint from Elia.");
            yield return Chat("Elia","elia.again");
            yield return Chat("Marco","marco.swap");
            Check(Today.boxes == Exchange.Tools,"No tools from Marco.");
            yield return Chat("Vera","vera.inside");
            yield return Travel("MeridianDoor","MeridianAtelierInterior");
            yield return Use("Ledger","vera.ledger");
            yield return KeyPress(Key.E);
            yield return KeyPress(Key.E);
            if (!shortRoute) yield return Capture("Sender");
            yield return Finish();
            Check(Today.boxes == Exchange.Complete && Run.Knows(Note.Gate) && Run.Knows(Note.Address) &&
                Run.Knows(Note.Sender) && Run.Knows(Note.Deadline),"Wrong address, gate or closing-time discovery.");
            yield return Chat("VeraInside","vera.again");
            Mark("O1 sender and recipient recorded. O2 seeds → paint → tools. O3 code and cutoff learned.");
            if (!shortRoute)
            {
                yield return KeyPress(Key.Tab);
                yield return KeyPress(Key.LeftArrow);
                yield return Capture("Reminders");
                yield return KeyPress(Key.Tab);
            }
            yield return Travel("AtelierExit","OldTown");
        }

        static IEnumerator Quarter()
        {
            yield return Travel("OfficeExit","Main");
            yield return Use("Bike");
            yield return Finish();
            Check(Game.player.HasBike,"E did not unlock the bike.");
            yield return Drive(Key.Space,true);
            yield return Travel("DocksRoad","CanalDocks");
            yield return Travel("OldRoad","OldTown");
            yield return Trade();
            yield return Travel("Gate","ClockTowerHill");
            Check(Today.gateOpen,"Code did not open the gate.");
            yield return Chat("Arthur","arthur.wait");
            Go("TowerDoor");
            yield return At(Times.towerCutoff-1);
            Check(Game.Target.id == "TowerDoor" && Game.Prompt(Game.Target) != "Read the notice","Early lockout.");
            yield return At(Times.towerCutoff);
            Check(Game.Prompt(Game.Target) == "Read the notice","Late test notice missing.");
            Mark("09:00 lockout");
            yield return Use("TowerDoor","tower.late");
            yield return Capture("Late");
            yield return Finish();
            Check(Here == "ClockTowerHill" && Run.Tuesday,"Entered the workshop too late.");
            yield return Chat("Arthur","tower.again");
            yield return Restart(4);
        }
    }
}
