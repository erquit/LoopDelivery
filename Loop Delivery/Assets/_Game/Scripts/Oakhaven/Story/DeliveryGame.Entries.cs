using System.Collections.Generic;
using static Oakhaven.TownSettings;

namespace Oakhaven
{
    public sealed partial class DeliveryGame
    {
        IEnumerable<NotebookEntry> DailyEntries()
        {
            NotebookEntry Entry(string icon,string title,string body,string stop,string stamp = "",bool done = false) =>
                new() { icon = icon, title = title, text = body, pin = AvailablePin(stop), stamp = stamp, done = done,
                    number = icon == "Mystery" ? "#0000" : icon is "Valve" or "Maps" or "Wheel" or "Bearings" or "Reel" ?
                    $"#{story.Delivery(System.Enum.Parse<Parcel>(icon)).parcel.parcelID:00}" : null };

            if (Run.Wednesday)
            {
                yield return Entry("Staff","Day Two","Permanent staff. A whole new morning to explore. Sit by the fountain when you're ready.","Fountain","STAMPED",true);
                yield return Entry("Mystery","#0000 · Arthur Finch","Mainspring installed. The workshop clock has finally moved on.","TowerDoor","SIGNED",true);
                if (Run.SavedLastMorning) yield return Entry("Roll","A warm roll","Rosa left fresh rolls on Beppe's counter.","Counter","PROMISE",true);
                if (Run.HelpedTwins) yield return Entry("Coffee","A coffee break","Teo and Ada are together in the square.","Teo","VISIT");
                if (Run.HelpedBrothers) yield return Entry("Photo","Same place, years later","The brothers are back at the bridge.","Simo","VISIT");
                yield return Entry("Seeds","In bloom","Look in on Elia's garden in Old Town.","Elia","VISIT");
                yield break;
            }
            if (Knows(Note.Address))
            {
                bool fitted = Run.Part == DayPart.Workshop;
                bool taken = Have(Parcel.Mystery);
                yield return Entry("Mystery","#0000 · Arthur Finch",
                    fitted ? "Find the stabilizer on the workshop console." :
                    taken ? "Clock Tower Hill. Deliver before " + TimeText(Times.towerCutoff) + "." :
                        "Collect the sealed parcel at the post office. Speak to Beppe or check the shelf.",
                    fitted ? "Console" : taken ? "Arthur" : "Parcel", fitted ? "SIGNED" : taken ? "IN BAG" : "COLLECT",fitted);
            }
            switch (Today.boxes)
            {
                case Exchange.Seeds:
                    yield return Entry("Seeds","Flower seeds","Elia is waiting for these at the garden.","Elia","BOX 1 / 3"); break;
                case Exchange.Paint:
                    yield return Entry("Paint","Paint cans","Take Elia's box to Marco at his studio.","Marco","BOX 2 / 3"); break;
                case Exchange.Tools:
                    yield return Entry("Tools","Clock tools","Bring these inside Meridian House. Vera will open the dispatch ledger.","Ledger","BOX 3 / 3"); break;
                case Exchange.Complete:
                    yield return Entry("Tools","Back in the right hands","All three boxes delivered. Vera checked the outgoing ledger.","Ledger","DONE",true); break;
            }
            switch (Today.brothers)
            {
                case Brothers.LunchAndPhoto:
                    yield return Entry("Thermos","Lunch and a photo","Simo is by the yellow truck across the canal. Ask him to sign the bridge photo.","Simo","IN BAG"); break;
                case Brothers.SignedPhoto:
                    yield return Entry("Photo","Signed photograph","Check the clipboard by the truck. Take the photograph back to Gino.","Gino","IN BAG"); break;
                case Brothers.Complete:
                    yield return Entry("Photo","Opening day","Gino has his brother's note. The bike code is in I Remember.","Gino","DONE",true); break;
            }
            switch (Today.twins)
            {
                case Errand.Coffee:
                    yield return Entry("Coffee","Coffee for Ada","Take the cup to the gelato stand.","Ada","IN BAG"); break;
                case Errand.Gelato:
                    yield return Entry("Gelato","Lemon gelato","Teo is at the coffee kiosk.","Teo","IN BAG"); break;
                case Errand.Complete:
                    yield return Entry("Gelato","The twins","Teo recognized the sun on the torn label.","Teo","DONE",true); break;
            }
            if (Today.ShiftComplete)
                yield return Entry("Check","Four signatures","Go back to Beppe to end the shift or keep exploring.","Counter","COMPLETE",true);
            foreach (var dispatch in story.shipments)
            {
                var item = dispatch.item;
                if (item == Parcel.Mystery) continue;
                bool signed = Run.Signed(item) || item == Parcel.Reel && Today.brothers != Brothers.None;
                if (!signed && !Have(item)) continue;
                string detail = item switch
                {
                    Parcel.Valve when Today.savedOven => "Oven safe. The bakery window is full of warm bread.",
                    Parcel.Valve when Fire => "Smoke in the window. Everyone is safe. Rosa can still sign.",
                    Parcel.Valve => "Rosa's bakery is northwest of the fountain. Get there before " + TimeText(Times.fire) + ".",
                    Parcel.Maps when Today.delegated => "Nico took the maps to Ivo for me.",
                    Parcel.Maps => "Ivo's bookshop is southwest of the fountain, near the flower market.",
                    Parcel.Wheel => "Marta's desk at Town Hall, Fountain Square.",
                    Parcel.Bearings => "Nico is by the fountain in the square.",
                    _ => "Gino's house on the west bank at Canal Docks."
                };
                yield return Entry(item.ToString(),dispatch.parcel.description + " · " + dispatch.recipient,
                    detail,dispatch.target, signed ? "SIGNED" : "IN BAG",signed);
            }
            if (Knows(Note.Board))
                yield return Entry("Board","Nico's skateboard",Run.memory.HasBoard ?
                    "C to ride or step off outdoors. Return it to Nico if you like." :
                    Run.memory.BoardReturnedToday ? "Nico has his board again." : "Borrow it at the depot's Lost & Found.",
                    Run.memory.HasBoard ? "Nico" : "Board", Run.memory.HasBoard ? "BORROWED" :
                    Run.memory.BoardReturnedToday ? "RETURNED" : "AT DEPOT", Run.memory.BoardReturnedToday);
            if (Knows(Note.Bicycle))
                yield return Entry("Bike","Green bicycle",Game.player.HasBike ?
                    "Press Space to ride or park outdoors." : "Unlock it just outside the post office. The code is saved.",
                    "Bike",Game.player.HasBike ? "BORROWED" : "AT DEPOT");
        }
    }
}
