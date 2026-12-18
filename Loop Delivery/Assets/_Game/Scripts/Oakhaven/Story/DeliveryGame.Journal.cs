using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Oakhaven.TownSettings;

namespace Oakhaven
{
    /// <summary>
    /// A snapshot of the live route. It is safe to browse or back out of a confirmation.
    /// Only NotebookAction may change time, and only after the second key press.
    /// </summary>
    public sealed partial class DeliveryGame
    {
        string Goal()
        {
            if (Run.Part == DayPart.Closing) return "One parcel left. Look at the torn label.";
            if (Run.Wednesday) return "See the town. Visit the fountain for credits.";
            if (Run.Part == DayPart.Workshop)
                return Zone.id == "ClockTowerWorkshop" ? "Flip the switch on the blue console." : "Go back to the Clock Tower workshop.";
            if (Knows(Note.Address))
            {
                if (TooLate) return "Clock test in progress. Restart in Tab.";
                if (!Have(Parcel.Mystery)) return Run.FinalRun || Zone.id == "PostOfficeInterior" ?
                    "Claim #0000 at the post office." : "Tab to restart, or go back for #0000.";
                if (Zone.id == "Main" && Knows(Note.Bicycle) && !Game.player.HasBike)
                    return "Unlock Gino's green bike by the depot.";
                if (Zone.id == "OldTown") return "Use the code at the ivy gate.";
                if (Zone.id == "CanalDocks" && Closed) return "Bridge up until " + TimeText(Times.bridgeDown) + ". Wait in Tab.";
                return "Get #0000 to Arthur before " + TimeText(Times.towerCutoff) + ".";
            }
            if (Today.boxes == Exchange.Seeds) return "Take the seeds to Elia's garden.";
            if (Today.boxes == Exchange.Paint) return "Bring the paint to Marco's studio.";
            if (Today.boxes == Exchange.Tools) return "Give Vera the tools inside her atelier.";
            if (Zone.id is "OldTown" or "MeridianAtelierInterior") return "Ask Vera at Meridian House about the sun.";
            if (Today.brothers == Brothers.SignedPhoto)
            {
                if (Zone.id == "CanalDocks" && lastBank == "BridgeEast")
                {
                    if (!Knows(Note.Meridian)) return "Read the clipboard by Simo's truck.";
                    if (Closed) return "Bridge up until " + TimeText(Times.bridgeDown) + ". Wait in Tab.";
                }
                return "Take Simo's signed photo back to Gino.";
            }
            if (Today.brothers == Brothers.LunchAndPhoto) return Closed && lastBank != "BridgeEast" ?
                "Bridge up until " + TimeText(Times.bridgeDown) + ". Wait in Tab." : "Take lunch and the photo to Simo's truck.";
            if (Today.brothers == Brothers.Complete)
                return "Bike code saved. Restart in Tab or go east.";
            if (Today.twins == Errand.Coffee) return "Take Teo's coffee to Ada.";
            if (Today.twins == Errand.Gelato) return "Take Ada's lemon gelato to Teo.";
            if (Zone.id is "CanalDocks" or "GinoHouseInterior")
                return Knows(Note.Bicycle) ? "Take the east road to Old Town." : "Deliver the fishing reel to Gino.";
            if (Knows(Note.Bicycle)) return Game.player.HasBike ? "Ride through the docks to Old Town." :
                "Unlock the green bike outside the depot.";
            if (Have(Parcel.Valve) && !Fire && (Run.Loop == 1 || Run.LastFire))
                return "Reach Rosa's bakery before " + TimeText(Times.fire) + ".";
            if (Run.Loop > 1) return "Take Gino's reel to Canal Docks.";
            if (Today.ShiftComplete) return Knows(Note.Twins) ? "Clock out with Beppe or explore further." :
                "Ask Teo about the sun before clocking out.";
            if (Today.deliveries > 0 && !Knows(Note.Twins)) return "Visit Teo's coffee kiosk between stops.";
            // A clue opens the docks immediately. Keep the first shift easy to finish.
            if (Today.deliveries > 0)
            {
                if (Have(Parcel.Bearings)) return "Find Nico by the fountain.";
                if (Have(Parcel.Maps)) return "Take the street maps to Ivo.";
                if (Have(Parcel.Wheel)) return "Find Marta at Town Hall.";
                if (Have(Parcel.Valve)) return "Rosa can still sign for the valve.";
            }
            return "Get four signatures in Fountain Square.";
        }

        int WaitUntil => Mathf.Min(1439, Minute + Times.waitMinutes);
        string WaitPreview()
        {
            var events = new List<string>();
            bool Crosses(int time) => Minute < time && WaitUntil >= time;
            if (Crosses(Times.fire) && !Today.savedOven) events.Add("Rosa's oven will catch fire.");
            if (Crosses(Times.bridgeUp)) events.Add("The drawbridge lifts.");
            if (Crosses(Times.bridgeDown)) events.Add("The drawbridge comes down.");
            if (Crosses(Times.towerCutoff)) events.Add("The Clock Tower closes.");
            if (WaitUntil == 1439) events.Add("Tuesday will restart.");
            if (events.Count == 0) events.Add("No scheduled changes.");
            return $"{TimeText(Minute)}   →   {TimeText(WaitUntil)}\n" + string.Join(" ",events);
        }

        void OpenNotebook()
        {
            BookOpen = true;
            Game.SetModal(true);
            SetClock();
            Cue?.Invoke("paper");
            var facts = story.memories.Where(f => Knows(f.id)).Reverse().Select(f => new NotebookEntry
            {
                title = Times.Format(f.entry.entryTitle),
                text = Times.Format(f.entry.entryDescription),
                icon = f.icon, pin = AvailablePin(f.target), fact = f.entry
            }).ToArray();
            book.Show(new NotebookSheet
            {
                date = (Run.Wednesday ? "Wednesday" : $"Tuesday {Run.Loop}") + "   /   " + TimeText(Minute),
                location = Zone.title, headline = Goal(),
                hint = Run.Wednesday ? "You made it to Wednesday. There is no deadline today." :
                    Run.Part == DayPart.Workshop ? "The spring is fitted. The console is ready." :
                    "Time pauses indoors, on the map and while reading. Select an entry to lock its destination on the map.",
                canWait = Run.Tuesday && Minute < 1439,
                canRestart = Run.Tuesday,
                waitPreview = WaitPreview(),
                restartPreview = $"Tuesday {TimeText(Minute)}   →   Tuesday {TimeText(Times.start)}\n" +
                    "Return to the depot. Today's signatures, favors and borrowed rides reset. Your notes and codes stay.",
                today = DailyEntries().ToArray(),
                memories = facts
            });
        }

        string AvailablePin(string id)
        {
            if (id == "Bike" && (Game.player.HasBike || Run.Wednesday && !Knows(Note.Bicycle))) return null;
            if (id == "Board" && (Run.memory.HasBoard || Run.memory.BoardReturnedToday || Run.Wednesday)) return null;
            if (id == "Parcel" && (Have(Parcel.Mystery) || Run.Part == DayPart.Workshop || Run.Wednesday))
                return Run.Wednesday ? null : "TowerDoor";
            return id;
        }

        void NotebookAction(string action)
        {
            book.Hide();
            BookOpen = false;
            Game.SetModal(false);
            Cue?.Invoke("close");
            switch (action)
            {
                case "restart": Begin(Rewind()); return;
                case "wait":
                    Game.clock.TryAdvanceTo((uint)(WaitUntil * 60),true);
                    RefreshWorld();
                    if (EndOfDay) { Begin(Rewind()); return; }
                    break;
                case "map": Game.OpenMap(); break;
                default:
                    if (action.StartsWith("pin:"))
                    {
                        string id = action.Substring(4);
                        Game.map.Pin(id);
                        if (Game.map.PinnedId == id) hud.Notify("Destination locked. Follow the arrow.","Letter");
                    }
                    break;
            }
            SetClock();
        }
    }
}
