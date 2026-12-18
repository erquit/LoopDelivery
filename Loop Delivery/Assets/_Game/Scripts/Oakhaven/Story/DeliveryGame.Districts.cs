using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Oakhaven
{
    public sealed partial class DeliveryGame
    {
        IEnumerator Timetable(string point)
        {
            bool angler = point == "Fisherman";
            if (angler) yield return TalkTwice("fisherman","fisherman.again");
            else yield return Closed ? Say("bridge.closed") : TalkTwice("bridge","bridge.again");
            if (!Accepted) yield break;
            Run.Learn(Note.Crossing);
            if (angler) Run.Learn(Note.Gossip);
        }

        IEnumerator CanalHouse()
        {
            switch (Today.brothers)
            {
                case Brothers.None:
                    if (!Have(Parcel.Reel))
                    {
                        yield return TalkTwice("gino.none","gino.noneAgain");
                        break;
                    }
                    yield return Say("gino.reel","Take lunch and photo");
                    if (!Accepted) yield break;
                    Deliver(Parcel.Reel);
                    Today.brothers = Brothers.LunchAndPhoto;
                    Run.Learn(Note.Photo);
                    hud.Notify("Simo works by the yellow truck on the east bank.","Thermos");
                    break;
                case Brothers.LunchAndPhoto:
                    yield return Say("gino.wait");
                    break;
                case Brothers.SignedPhoto:
                    yield return Say("gino.photo","Note the combination");
                    if (!Accepted) yield break;
                    Cue?.Invoke("page");
                    Today.brothers = Brothers.Complete;
                    Run.HelpedBrothers = true;
                    Run.Learn(Note.Bicycle);
                    Run.Learn(Note.Meridian);
                    hud.Notify("Bike code saved. Tab to plan an early start.","Bike");
                    break;
                default:
                    yield return Say("gino.again");
                    break;
            }
        }

        IEnumerator Freight()
        {
            if (Today.brothers == Brothers.None)
                yield return TalkTwice("simo.greet","simo.again");
            else if (Today.brothers == Brothers.LunchAndPhoto)
            {
                yield return Say("simo.sign","Take the signed photo");
                if (!Accepted) yield break;
                Cue?.Invoke("thermos");
                Today.brothers = Brothers.SignedPhoto;
                hud.Notify("Read the clipboard beside Simo's yellow truck.","Photo");
            }
            else if (Today.brothers == Brothers.SignedPhoto)
                yield return Say(Met("clipboard") ? "simo.signed" : "simo.clue");
            else yield return Say("simo.sent");
        }

        IEnumerator Manifest()
        {
            // The address is a genuine discovery even for a player who finds the yard early.
            yield return TalkTwice("clipboard","clipboard.again");
            if (!Accepted) yield break;
            Run.Learn(Note.Meridian);
            Cue?.Invoke("page");
            hud.Notify("Meridian House   •   Old Town, east of the docks.","Sun");
        }

        IEnumerator Meridian(string id)
        {
            if (Knows(Note.Address))
            {
                yield return Say("vera.again");
                yield break;
            }
            if (Today.boxes == Exchange.None)
            {
                yield return Say("vera.swap","Take the seeds","Maybe later");
                if (!Accepted) yield break;
                Today.boxes = Exchange.Seeds;
                Cue?.Invoke("seeds");
                Run.Learn(Note.Meridian);
                hud.Notify("Flower seeds for Elia, in the garden across the lane.","Seeds");
                yield break;
            }
            if (Today.boxes != Exchange.Tools) { yield return Say("vera.wait"); yield break; }
            if (id == "Vera")
            {
                yield return TalkTwice("vera.inside","vera.remind");
                yield break;
            }
            yield return Say("vera.ledger","Record address and code");
            if (!Accepted) yield break;
            Today.boxes = Exchange.Complete;
            Cue?.Invoke("pen");
            foreach (var fact in new[] { Note.Sender, Note.Address, Note.Gate, Note.Deadline })
                Run.Learn(fact);
            Game.map.SetStopVisible("Arthur",true);
            Game.map.SetStopVisible("ArthurInside",true);
            hud.Notify("Arthur Finch   •   Claim #0000 at the depot. Tab to restart.","Keypad");
        }

        IEnumerator Trade(string id)
        {
            bool garden = id == "Elia";
            string person = garden ? "elia" : "marco";
            Exchange wanted = garden ? Exchange.Seeds : Exchange.Paint;
            if (Today.boxes < wanted)
            {
                yield return TalkTwice(person + ".greet", person + ".wait");
                yield break;
            }
            if (Today.boxes > wanted) { yield return Say(person + ".again"); yield break; }
            yield return Say(person + ".swap",garden ? "Take the paint" : "Take the tools");
            if (!Accepted) yield break;
            Today.boxes = garden ? Exchange.Paint : Exchange.Tools;
            Cue?.Invoke(garden ? "paint" : "tools");
            if (!garden) Game.map.SetStopVisible("Ledger",true);
            hud.Notify(garden ? "Paint cans for Marco at the studio." :
                "Clock tools for Vera. Step inside Meridian House.",garden ? "Paint" : "Tools");
        }

        IEnumerator IvyGate()
        {
            if (!Knows(Note.Gate))
            {
                yield return TalkTwice("gate.locked","gate.hint");
                yield break;
            }
            if (!Today.gateOpen)
            {
                Today.gateOpen = true;
                RefreshWorld();
                Cue?.Invoke("keypad");
                hud.Notify(Times.Format("Code {gate}   •   The hill gate is open."), "Keypad");
                yield return new WaitForSecondsRealtime(.32f);
            }
            yield return Through(Zone.Find("Gate"));
        }

        IEnumerator Through(TownPoint door)
        {
            Game.Travel(door.leadsTo, door.arrival);
            while (Game.Travelling) yield return null;
        }

        IEnumerator ClockTower(string id)
        {
            if (Run.Part == DayPart.Workshop)
            {
                if (id == "TowerDoor") yield return Through(Zone.Find("TowerDoor"));
                else yield return Say("arthur.switch");
                yield break;
            }
            if (TooLate)
            {
                Run.Learn(Note.Deadline);
                yield return TalkTwice("tower.late","tower.again");
                hud.Notify("Tab   •   Restart Tuesday with your address and codes.","Clock");
                yield break;
            }
            if (id == "Notice") { yield return Say("tower.hours"); yield break; }
            if (!Have(Parcel.Mystery))
            {
                yield return TalkTwice("arthur.wait","arthur.hint");
                yield break;
            }
            yield return Say("arthur.deliver","Step inside");
            if (!Accepted) yield break;
            Deliver(Parcel.Mystery);
            Run.Part = DayPart.Workshop;
            yield return Through(Zone.Find("TowerDoor"));
            Today.springFitted = true;
            RefreshWorld();
            Cue?.Invoke("spring");
            yield return Say("arthur.spring","Find the blue console",null);
        }

        IEnumerator Finale()
        {
            if (!Today.springFitted || Today.stabilized) yield break;
            Today.stabilized = true;
            RefreshWorld();
            Cue?.Invoke("breaker");
            yield return new WaitForSecondsRealtime(.75f);
            yield return Say("console","Keep receipt",null);
            Game.map.Pin(null);
            Cue?.Invoke("midnight");
            yield return dawn.Wednesday(MatchDesk, () =>
            {
                Run.StartWednesday();
                Game.map.SetStopVisible("Board",false);
                Game.map.SetStopVisible("Parcel",false);
                Game.map.SetStopVisible("Bike",Knows(Note.Bicycle));
                if (Run.HelpedBrothers) Game.map.SetStopVisible("Gino",false);
                Zone.SetProp("Rolls",Run.SavedLastMorning);
                WednesdayVisits.Apply(Zone,Run,ginoFrames,blossoms);
                Cue?.Invoke("wednesday");
            },Times.midnightSeconds);
            yield return Say("wed.midnight",cancel:null);
            yield return dawn.Morning(Times.sunriseSeconds);
            yield return Say("wed.choice","Listen",null,"Predict");
            yield return Say(Result == Choice.Alternative ? "wed.predict" : "wed.normal","Open the envelope",null);
            Rhythm?.Invoke(Run.Cadence,true);
            yield return new WaitForSecondsRealtime(Mathf.Max(0,ReceiptTime - Daybreak.OpeningDuration));
            PassOpen = true;
            yield return dawn.Award(() => Run.HasPass = true);
            PassOpen = false;
            hud.Notify("Day Two   •   Take a walk or visit the fountain.", "Staff");
        }

        IEnumerator WednesdayVisit(string id)
        {
            if (id == "Bike") { yield return Bicycle(); yield break; }
            if (id == "Fountain")
            {
                yield return Say(Met("wed.fountain") ? "wed.fountain.again" : "wed.fountain",
                    "Roll credits","Keep walking","Sit for a moment");
                if (Result == Choice.Continue) yield return Credits();
                else if (Result == Choice.Alternative)
                {
                    Game.player.DismountTransport();
                    yield return Say("sit","Stand up","Keep walking","Roll credits");
                    if (Result == Choice.Alternative) yield return Credits();
                }
                yield break;
            }
            string key = id switch
            {
                "Counter" => "beppe",
                "Teo" or "Ada" when Run.HelpedTwins => "twins",
                "Simo" or "RailGino" when Run.HelpedBrothers => "brothers",
                "VeraInside" => "vera",
                "ArthurInside" => "arthur",
                "Console" or "Mechanism" => "clock",
                _ => id.ToLowerInvariant()
            };
            string first = "wed." + key;
            if (key is "clock" or "ledger") yield return Say(first);
            else yield return TalkTwice(first,first + ".again");
        }

        IEnumerator Credits()
        {
            CreditsOpen = true;
            hud.ShowCredits(Run);
            Game.Consume();
            yield return null;
            while (true)
            {
                if (Keyboard.current != null)
                {
                    if (Keyboard.current.escapeKey.wasPressedThisFrame) break;
                    if (Keyboard.current.eKey.wasPressedThisFrame)
                    {
                        if (ScreenFader.Instance) yield return ScreenFader.Instance.FadeOut(Times.fadeSeconds);
                        if (ScreenFader.Instance) Destroy(ScreenFader.Instance.gameObject);
                        PersistentObject.DestroyAllPersistentObjects();
                        Time.timeScale = 1f;
                        SceneManager.LoadScene("TitleScreen");
                        yield break;
                    }
                }
                yield return null;
            }
            hud.HideCredits();
            CreditsOpen = false;
        }
    }
}
