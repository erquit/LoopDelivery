using System.Collections;
using UnityEngine;

namespace Oakhaven
{
    /// <summary>Route IDs are independent of object names and coordinates.</summary>
    public sealed partial class DeliveryGame
    {
        bool Available(TownPoint point)
        {
            if (Run.Part == DayPart.Closing) return point.id == "Parcel";
            if (point.id == "WallOfShame") return true;
            if (point.id == "Bike") return !Game.player.HasBike && (!Run.Wednesday || Knows(Note.Bicycle));
            if (Run.Wednesday)
                return point.IsExit || point.id is "Counter" or "Rosa" or "Marta" or "Ivo" or "Nico" or
                    "Teo" or "Ada" or "Fountain" or "Fisherman" or "RailGino" or "Gino" or "Simo" or
                    "Elia" or "Marco" or "Vera" or "VeraInside" or "Arthur" or "ArthurInside" or
                    "Console" or "Mechanism" or "Ledger";
            if (point.id == "Board") return !Run.memory.HasBoard && !Run.memory.BoardReturnedToday;
            if (point.id == "Parcel") return !Have(Parcel.Mystery) && Run.Part != DayPart.Workshop;
            if (point.id == "Thermos") return Today.brothers == Brothers.None;
            if (point.id == "Photo") return Today.brothers is Brothers.None or Brothers.Complete;
            if (point.id == "Ledger") return Today.boxes >= Exchange.Tools || Knows(Note.Address);
            return true;
        }

        string Caption(TownPoint point)
        {
            if (!Available(point)) return "";
            if (Run.Part == DayPart.Closing) return "Pick up #0000";
            if (Run.Wednesday) return point.id switch
            {
                "Fountain" => "Sit or roll credits", "Gate" => "Up to Clock Tower Hill",
                "Bike" => "Borrow Gino's bike", "Counter" => "Talk to Beppe",
                "Console" => "Check the graph", _ => point.verb
            };
            return point.id switch
            {
                "Counter" when Today.ShiftComplete => "Clock out",
                "Counter" or "Parcel" when Knows(Note.Address) && !Have(Parcel.Mystery) => "Claim #0000",
                "Board" when Knows(Note.Board) => "Borrow Nico's board",
                "Bike" when Knows(Note.Bicycle) => "Unlock bike",
                "Rosa" when Have(Parcel.Valve) => "Give shutoff valve",
                "Ivo" when Have(Parcel.Maps) => "Give street maps",
                "Marta" when Have(Parcel.Wheel) => "Give date wheel",
                "Nico" when Have(Parcel.Bearings) => "Give bearings",
                "Nico" when Run.memory.HasBoard => "Return the board",
                "Teo" when Today.twins == Errand.Gelato => "Give lemon gelato",
                "Ada" when Today.twins == Errand.Coffee => "Give coffee",
                "Gino" when Have(Parcel.Reel) => "Deliver fishing reel",
                "Gino" when Today.brothers == Brothers.SignedPhoto => "Return the photograph",
                "Simo" when Today.brothers == Brothers.LunchAndPhoto => "Give thermos and photo",
                "Vera" when Today.boxes == Exchange.Tools => "Ask about the ledger",
                "Elia" when Today.boxes == Exchange.Seeds => "Give flower seeds",
                "Marco" when Today.boxes == Exchange.Paint => "Give paint cans",
                "VeraInside" or "Ledger" when Today.boxes == Exchange.Tools => "Give clock tools",
                "Gate" when Today.gateOpen => "Up to Clock Tower Hill",
                "Gate" when Knows(Note.Gate) => "Enter saved gate code",
                "TowerDoor" or "Arthur" when TooLate => "Read the notice",
                "TowerDoor" or "Arthur" when Have(Parcel.Mystery) => "Deliver #0000",
                "Console" when !Today.stabilized => "Flip stabilizer switch",
                _ => point.verb
            };
        }

        bool Interact(TownPoint p)
        {
            if (Sequencing || BookOpen || !Available(p)) return true;
            if (Run.Part == DayPart.Closing) { Begin(FirstParcel()); return true; }
            if (p.id == "WallOfShame") { Begin(Say("office.wall")); return true; }
            if (Run.Wednesday)
            {
                if (p.IsExit) return false;
                Begin(WednesdayVisit(p.id));
                return true;
            }
            IEnumerator activity = p.id switch
            {
                "Counter" => Counter(),
                "Board" => Board(),
                "Parcel" => ParcelShelf(),
                "Bike" => Bicycle(),
                "Rosa" => Bakery(),
                "Ivo" => Bookshop(),
                "Marta" => TownHall(),
                "Nico" => Skater(),
                "Teo" or "Ada" => Twins(p.id),
                "Fountain" => TalkTwice("fountain","fountain.again"),
                "Thermos" => Say("thermos"),
                "Photo" => Say(Today.brothers == Brothers.Complete ? "photo.old" : "photo"),
                "Gino" => CanalHouse(),
                "Fisherman" or "PierSign" or "BridgeWest" or "BridgeEast" => Timetable(p.id),
                "Simo" => Freight(),
                "Clipboard" => Manifest(),
                "Vera" or "VeraInside" or "Ledger" => Meridian(p.id),
                "Elia" or "Marco" => Trade(p.id),
                "Gate" => IvyGate(),
                "TowerDoor" or "Arthur" or "Notice" => ClockTower(p.id),
                "ArthurInside" or "Mechanism" => Say("arthur.switch"),
                "Console" => Finale(),
                _ => null
            };
            if (activity != null) { Begin(activity); return true; }
            return false;
        }

        // On interruption, use the authored reminder and resume any unread lines.
        // Once the first exchange is complete, the short follow-up takes over.
        string VisitKey(string first,string again)
        {
            if (!Met(first)) return first;
            if (Today.resumeAfter.TryGetValue(first,out int heard))
            {
                var clip = story.Talk(first);
                if (heard < clip.lines.Length && !string.IsNullOrWhiteSpace(clip.returnText)) return first;
            }
            return again;
        }

        IEnumerator TalkTwice(string first,string again) => Say(VisitKey(first,again));

        void Deliver(Parcel parcel)
        {
            if (!Run.Deliver(parcel)) return;
            Signed?.Invoke(parcel);
            if (parcel <= Parcel.Bearings)
            {
                string name = story.Delivery(parcel).recipient;
                hud.Notify($"{name} signed   •   {Today.signed.Count}/4" +
                    (Today.ShiftComplete ? "   •   Return to Beppe when ready" : ""), parcel.ToString());
            }
        }

        IEnumerator Counter()
        {
            if (Knows(Note.Address) && !Have(Parcel.Mystery) && Run.Part != DayPart.Workshop)
            {
                yield return ParcelShelf();
                yield break;
            }
            if (Today.ShiftComplete)
            {
                yield return Say(Met("office.done") ? "office.doneAgain" : "office.done",
                    "End shift at midnight", "Stay out");
                if (!Accepted) yield break;
                Rhythm?.Invoke(Run.Cadence,false);
                yield return new WaitForSecondsRealtime(ReceiptTime);
                yield return Rewind();
                yield break;
            }
            if (Run.FinalRun && !Have(Parcel.Reel) && Today.brothers == Brothers.None && !Have(Parcel.Maps)
                && !Run.Signed(Parcel.Maps))
            {
                yield return Say(Met("office.light") ? "office.lightAgain" : "office.light",
                    "Take extra mail", "Travel light");
                if (Accepted) Run.TakeRegularMail();
                yield break;
            }
            yield return TalkTwice("office.again","office.repeat");
        }

        IEnumerator ParcelShelf()
        {
            if (!Knows(Note.Address)) { yield return TalkTwice("parcel.look","parcel.again"); yield break; }
            yield return Say("parcel.claim","Take #0000");
            if (Accepted)
            {
                Run.ClaimParcel();
                Game.map.SetStopVisible("Parcel",false);
                hud.Notify("Addressed to Arthur Finch   •   Clock Tower Hill", "Mystery");
                Cue?.Invoke("parcel");
            }
        }

        IEnumerator Board()
        {
            if (!Knows(Note.Board)) { yield return TalkTwice("board.unknown","board.hint"); yield break; }
            yield return Say(VisitKey("board.borrow","board.retry"),"Borrow board", "Leave it here");
            if (!Accepted) yield break;
            Run.memory.BorrowBoard();
            Game.player.PrepareBorrowedSkateboard();
            Game.map.SetStopVisible("Board",false);
            hud.Notify("Blue skateboard   •   Press C outside to ride", "Board");
            Cue?.Invoke("board");
        }

        IEnumerator Bicycle()
        {
            if (!Knows(Note.Bicycle)) { yield return TalkTwice("bike.locked","bike.hint"); yield break; }
            // One E press at the bike applies the remembered combination.
            Game.player.UnlockBike();
            Zone.SetProp("GreenBike",false);
            Game.map.SetStopVisible("Bike",false);
            hud.Notify($"{Times.bikeCode:0000}   •   Unlocked! Space to ride or park", "Bike");
            Cue?.Invoke("unlock");
            yield break;
        }

        IEnumerator Bakery()
        {
            if (Have(Parcel.Valve))
            {
                bool onTime = Minute < Times.fire;
                yield return Say(onTime ? "rosa.early" : "rosa.late","Get signature");
                if (!Accepted) yield break;
                Deliver(Parcel.Valve);
                Today.savedOven = onTime;
                Run.Learn(onTime ? Note.Roll : Note.Fire);
                RefreshWorld();
                if (!onTime || !Today.promisedEarlier) yield break;
            }
            else if (!Today.savedOven || !Today.promisedEarlier || Today.ateRoll)
            {
                yield return Say(Today.ateRoll ? "rosa.ate" : Today.savedOven ? "rosa.safe" : "rosa.after");
                yield break;
            }
            yield return Say(Met("rosa.offer") ? "rosa.retry" : "rosa.offer","Ask about the roll","Let it go");
            if (!Accepted) yield break;
            yield return Say("rosa.roll","Take the roll",null);
            Today.ateRoll = true;
            Cue?.Invoke("parcel");
            hud.Notify("The first warm roll. She kept her promise.","Roll");
        }

        IEnumerator Bookshop()
        {
            if (!Have(Parcel.Maps))
            {
                yield return Say(Run.Signed(Parcel.Maps) ? Today.delegated ? "ivo.nico" : "ivo.again" : "ivo.none");
                yield break;
            }
            yield return Say("ivo","Get signature");
            if (!Accepted) yield break;
            Run.Learn(Note.Bookshop);
            Deliver(Parcel.Maps);
        }

        IEnumerator TownHall()
        {
            if (!Have(Parcel.Wheel)) { yield return Say(Run.Signed(Parcel.Wheel) ? "marta.again" : "marta.none"); yield break; }
            yield return Say("marta","Get signature");
            if (Accepted) Deliver(Parcel.Wheel);
        }

        IEnumerator Skater()
        {
            bool introduced = false;
            if (!Knows(Note.Board))
            {
                yield return Say("nico.intro","Note the description");
                if (!Accepted) yield break;
                Run.memory.LearnBoardDescription();
                Run.Learn(Note.Board);
                introduced = true;
                hud.Notify("Borrow Nico's blue board at Lost & Found.","Board");
            }
            if (Have(Parcel.Bearings))
            {
                yield return Say("nico.bearings","Get signature");
                if (!Accepted) yield break;
                Deliver(Parcel.Bearings);
                introduced = true;
            }
            if (Run.memory.HasBoard)
            {
                yield return Say(Met("nico.return") ? "nico.returnAgain" : "nico.return","Return board","Keep riding");
                if (!Accepted) yield break;
                Run.memory.ReturnBoard();
                Game.player.PutAwaySkateboard();
                yield return Say("nico.fixed", cancel:null);
                introduced = true;
            }
            if (Run.memory.BoardReturnedToday && Run.MapDeliveredEarlier && Run.Signed(Parcel.Bearings) && Have(Parcel.Maps))
            {
                yield return Say(Met("nico.offer") ? "nico.offerAgain" : "nico.offer","Hand over maps","Keep them");
                if (!Accepted) yield break;
                Today.delegated = true;
                yield return Say("nico.signed",cancel:null);
                Deliver(Parcel.Maps);
            }
            else if (!introduced)
                yield return Say(Today.delegated ? "nico.sent" : Run.memory.BoardReturnedToday ? "nico.back" : "nico.again");
        }

        IEnumerator Twins(string key)
        {
            bool teo = key == "Teo";
            if (Today.twins == Errand.Complete) yield return Say(teo ? "teo.thanks" : "ada.thanks");
            else if (Today.twins == Errand.None && (!teo || Today.deliveries == 0))
                yield return teo ? TalkTwice("teo.busy","teo.later") : TalkTwice("ada.busy","ada.later");
            else if (Today.twins == Errand.None)
            {
                yield return Say("teo.coffee","Carry the coffee","Maybe later");
                if (Accepted) { Today.twins = Errand.Coffee; Cue?.Invoke("cup"); hud.Notify("Hot coffee for Ada, across the square.","Coffee"); }
            }
            else if (Today.twins == Errand.Coffee && !teo)
            {
                yield return Say("ada.gelato","Take the gelato");
                if (Accepted) { Today.twins = Errand.Gelato; Cue?.Invoke("cup"); hud.Notify("Lemon gelato for Teo.","Gelato"); }
            }
            else if (Today.twins == Errand.Gelato && teo)
            {
                yield return Say("teo.finish","Remember the mark");
                if (!Accepted) yield break;
                Today.twins = Errand.Complete;
                Run.HelpedTwins = true;
                Run.Learn(Note.Twins);
                hud.Notify("The sun mark is on cargo at Canal Docks.","Sun");
            }
            else yield return Say(teo ? "teo.wait" : "ada.wait");
        }
    }
}
