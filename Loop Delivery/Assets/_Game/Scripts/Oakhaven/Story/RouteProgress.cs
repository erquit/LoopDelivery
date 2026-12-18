using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Oakhaven
{
    /// <summary>
    /// Physical items and NPC encounters expire together at dawn. The original courier memory
    /// and clue inventory outlive this object, so observing something early is always useful.
    /// </summary>
    public sealed class Tuesday
    {
        public Errand twins;
        public Brothers brothers;
        public Exchange boxes;
        public bool savedOven, promisedEarlier, ateRoll, delegated, gateOpen, springFitted, stabilized;
        public int deliveries;
        public readonly List<Parcel> signed = new(4);
        public readonly HashSet<string> spoken = new();
        public readonly Dictionary<string,int> resumeAfter = new();
        public bool ShiftComplete => signed.Count == 4;
        public bool Met(string state) => spoken.Contains(state);
    }

    public sealed class RouteProgress
    {
        public readonly TownSession game;
        public readonly TownStory story;
        public readonly CourierMemory memory;
        public readonly ParcelInventory bag;
        public readonly ClueInventory clues;
        public Tuesday Today { get; private set; } = new();
        public DayPart Part { get; set; }
        public bool HelpedTwins { get; set; }
        public bool HelpedBrothers { get; set; }
        public bool SavedLastMorning { get; private set; }
        public bool LastFire { get; private set; }
        public bool FinalRun { get; private set; }
        public bool HasPass { get; set; }
        public bool MapDeliveredEarlier { get; private set; }
        public Parcel[] Cadence { get; private set; } = new[] { Parcel.Valve, Parcel.Maps, Parcel.Wheel, Parcel.Bearings };
        public int Loop => memory.Morning;
        public bool Wednesday => Part == DayPart.Wednesday;
        public bool Tuesday => Part == DayPart.Tuesday;
        public bool Knows(Note key) => clues.IsDiscovered(story.Memory(key).entry);
        public bool Carrying(Parcel item) => bag.Contains(story.Delivery(item).parcel);
        public bool Learn(Note key) => clues.Discover(story.Memory(key).entry);
        public bool Signed(Parcel item) => Today.signed.Contains(item);

        public RouteProgress(TownSession game, TownStory story)
        {
            this.game = game;
            this.story = story;
            memory = game.player.GetComponent<CourierMemory>();
            bag = game.player.GetComponent<ParcelInventory>();
            clues = game.player.GetComponent<ClueInventory>();
        }

        public void StartTuesday()
        {
            LastFire = Tuesday && !Today.savedOven && game.clock.GetCurrentGameTimeInSeconds() >= game.settings.fire * 60;
            SavedLastMorning = Today.savedOven;
            MapDeliveredEarlier |= Signed(Parcel.Maps) && !Today.delegated;
            memory.BeginNewMorning();
            game.player.ResetTransportForMorning();
            bag.ResetInventory();
            Today = new Tuesday { promisedEarlier = Knows(Note.Roll) };
            Part = DayPart.Tuesday;
            FinalRun = Knows(Note.Address);
            game.clock.BeginRoute(game.settings.start,game.settings.gameMinutesPerSecond);
            // Once the address is known the optional valve and the sealed box are sufficient.
            // There are no mandatory repeat errands. Keep the four available at the counter.
            if (FinalRun)
                bag.Add(story.Delivery(Parcel.Valve).parcel);
            else
                bag.AddMorningDispatch(story.shipments.Where(p => p.item != Parcel.Mystery).Select(p => p.parcel));
            Learn(Note.Oven);
        }

        public void TakeRegularMail()
        {
            foreach (var p in story.shipments)
            {
                if (p.item == Parcel.Mystery || Carrying(p.item) || Signed(p.item)) continue;
                if (p.item == Parcel.Reel && Today.brothers != Brothers.None) continue;
                bag.Add(p.parcel);
            }
        }

        public void ClaimParcel()
        {
            if (!Carrying(Parcel.Mystery)) bag.Add(story.Delivery(Parcel.Mystery).parcel);
        }

        public bool Deliver(Parcel item)
        {
            bool regular = item <= Parcel.Bearings;
            if (!bag.HandOver(story.Delivery(item).parcel, regular)) return false;
            Today.deliveries++;
            if (regular)
            {
                Today.signed.Add(item);
                if (Today.ShiftComplete) Cadence = Today.signed.ToArray();
            }
            return true;
        }

        public void StartWednesday()
        {
            SavedLastMorning = Today.savedOven;
            game.player.ResetTransportForMorning();
            memory.PutBoardBack();
            bag.ResetInventory();
            Today = new Tuesday { gateOpen = true, springFitted = true, stabilized = true };
            Part = DayPart.Wednesday;
            game.clock.BeginRoute(game.settings.start,game.settings.gameMinutesPerSecond);
        }
    }
}
