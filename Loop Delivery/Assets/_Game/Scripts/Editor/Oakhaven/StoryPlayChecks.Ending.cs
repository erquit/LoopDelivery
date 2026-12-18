using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static Oakhaven.EditorTools.RoutePlayChecks;

namespace Oakhaven.EditorTools
{
    public static partial class StoryPlayChecks
    {
        static IEnumerator LastMorning()
        {
            Check(Run.FinalRun && !Run.Carrying(Parcel.Maps) && Run.Carrying(Parcel.Valve),"Delivery was not optional on the final morning.");
            yield return Chat("Parcel","parcel.claim");
            Check(Run.Carrying(Parcel.Mystery),"Missing clock parcel.");
            yield return Travel("OfficeExit","Main");
            yield return Use("Bike");
            yield return Finish();
            yield return KeyPress(Key.Space);
            Check(Game.player.Cycling,"Could not ride the bike on the last morning.");
            yield return Chat("Rosa","rosa.early");
            Check(Today.savedOven && Today.ateRoll,"Missing promised roll.");
            yield return Travel("DocksRoad","CanalDocks");
            Check(Now < Times.bridgeUp && !Game.Zone.raisedBridge.enabled,"Missed early crossing.");
            yield return Travel("OldRoad","OldTown");
            Go("Gate");
            yield return Capture("Gate");
            yield return Travel("Gate","ClockTowerHill");
            yield return Arrival();
        }

        static IEnumerator Arrival()
        {
            Check(Now < Times.towerCutoff,"Late arrival.");
            yield return Use("TowerDoor","arthur.deliver");
            yield return Finish("arthur.spring");
            Check(Here == "ClockTowerWorkshop" && !Game.player.Cycling && Today.springFitted &&
                !Run.Carrying(Parcel.Mystery) && !Game.clock.IsClockRunning,"Workshop did not take delivery.");
            visits.Add(Here);
            yield return Finish();
            CheckCourier();
            yield return Chat("ArthurInside","arthur.switch");
            Go("Console");
            if (!shortRoute) yield return Capture("Console");
            yield return KeyPress(Key.E);
            yield return Finish("console");
            Check(Today.stabilized && Active("GraphFlat") && !Active("GraphDown"),"Console did not stabilize the graph.");
            Mark("T1 mainspring delivered and fitted, blue switch operated and receipt obtained");
            if (!shortRoute) yield return Capture("Receipt");
            yield return KeyPress(Key.E);
            yield return Until(() => Run.Wednesday,"Wednesday");
            if (!shortRoute) yield return Capture("WednesdayTick",.36f);
            yield return Finish("wed.choice");
            Check(Talk.CanChooseAlternate,"No Beppe choice.");
            yield return KeyPress(shortRoute ? Key.E : Key.Enter);
            yield return Until(() => Talk.IsOpen && Talk.Conversation == (shortRoute ? "wed.normal" : "wed.predict"),"Wednesday reply");
            if (!shortRoute)
            {
                yield return KeyPress(Key.E);
                yield return Capture("Five");
            }
            yield return KeyPress(Key.E);
            yield return Until(() => d.PassOpen && Run.HasPass,"Day Two pass");
            yield return new WaitForSecondsRealtime(.42f);
            if (!shortRoute) yield return Capture("StaffPass");
            yield return KeyPress(Key.E);
            yield return Finish();
            Check(Here == "PostOfficeInterior" && Run.Wednesday && Run.HasPass && !Game.clock.IsClockRunning,"Wednesday did not restore control.");
            Check(Active("Rolls") == !shortRoute,"Incorrect Wednesday bakery callback.");
            Mark("Wednesday   " + (shortRoute ? "ordinary briefing" : "Predict") + "   passed 00:01, staff pass issued, free walk");
        }

        static IEnumerator Epilogue()
        {
            yield return Capture("DayTwo");
            yield return Travel("OfficeExit","Main");
            yield return Chat("Marta","wed.marta");
            yield return Chat("Marta","wed.marta.again");
            Check(Active("Coffee"),"Twins not together.");
            yield return Chat("Teo","wed.twins");
            Go("Ada");
            yield return Capture("Twins");
            yield return Chat("Ada","wed.twins.again");
            yield return Travel("DocksRoad","CanalDocks");
            Check(Game.Zone.Find("RailGino"),"Gino not at the bridge.");
            yield return Chat("Simo","wed.brothers");
            Go("RailGino");
            yield return Capture("Brothers");
            yield return Chat("RailGino","wed.brothers.again");
            yield return Travel("OldRoad","OldTown");
            Check(Active("Blossoms"),"Missing Wednesday flowers.");
            Go("Elia");
            yield return Capture("Garden");
            yield return Travel("Gate","ClockTowerHill");
            yield return Travel("TowerDoor","ClockTowerWorkshop");
            yield return Chat("ArthurInside","wed.arthur");
            yield return Travel("WorkshopExit","ClockTowerHill");
            yield return Travel("HillRoad","OldTown");
            yield return Travel("OldRoadWest","CanalDocks");
            yield return Travel("SquareRoad","Main");
            yield return Use("Fountain","wed.fountain");
            yield return KeyPress(Key.Enter);
            yield return Until(() => Talk.Conversation == "sit","Sitting");
            yield return KeyPress(Key.Enter);
            yield return Until(() => d.CreditsOpen,"credits");
            yield return Capture("Credits");
            yield return KeyPress(Key.Escape);
            yield return Finish();
            Check(!d.CreditsOpen && !Game.Paused && Run.Loop == 4 && visits.Count == 8,"Incorrect epilogue or scene count.");
            Mark("All eight scenes, rolls, coffee, photograph, flowers, sit, credits and free walk checked.");
        }

        static IEnumerator Early()
        {
            yield return Travel("OfficeExit","Main");
            yield return Travel("DocksRoad","CanalDocks");
            yield return Travel("OldRoad","OldTown");
            yield return Trade();
            yield return Travel("OldRoadWest","CanalDocks");
            yield return Travel("SquareRoad","Main");
            yield return Travel("OfficeDoor","PostOfficeInterior");
            yield return Chat("Counter","parcel.claim");
            Check(Run.Carrying(Parcel.Mystery) && Run.Loop == 1,"Early claim failed.");
            yield return KeyPress(Key.Tab);
            yield return KeyPress(Key.W);
            yield return KeyPress(Key.E);
            Check(Now == Times.start + Times.waitMinutes && Run.Knows(Note.Fire),"Wait failed to apply cutoff.");
            yield return Travel("OfficeExit","Main");
            yield return At(1438);
            yield return Until(() => d.Sequencing,"automatic midnight reset");
            yield return CheckMorning(2,false);
            Check(Run.Knows(Note.Address) && !Run.Carrying(Parcel.Mystery) && !Run.Knows(Note.Bicycle),"Wrong early-discovery reset.");
            yield return Chat("Counter","parcel.claim");
            yield return Travel("OfficeExit","Main");
            yield return Travel("DocksRoad","CanalDocks");
            yield return Travel("OldRoad","OldTown");
            yield return Travel("Gate","ClockTowerHill");
            yield return Arrival();
            yield return Travel("OfficeExit","Main");
            Check(!Active("Coffee") && Run.Loop == 2,"Callbacks for skipped errands.");
            yield return Chat("Teo","wed.teo");
            yield return Chat("Teo","wed.teo.again");
            Mark("Early knowledge, automatic reset, no optional errands, E ending and distinct Wednesday dialogue.");
        }
    }
}
