# Loop Delivery
## Game design document · District 1 prototype
**Proposed v0.2 · 25 November 2026 · Windows / Unity / keyboard · December 6 build**

### 1. The game the player is buying into

You have a summer job delivering parcels in Oakhaven. On your first morning, a baker needs a thermometer, a bookseller needs street maps, and Town Hall is expecting a replacement date wheel. By the time you know your way around, the same morning starts again. The parcels are back on Beppe’s desk. The bookseller introduces himself again. Your notes are still in your pocket.

The pleasure of playing a courier is learning what a visitor would miss. A shop that opens late gives you time to follow a lead. A print arcade connects streets that look far apart. A passing barge briefly exposes an address someone painted over. **A good route lets you do something you care about with the time you saved.** The player chooses the order, reads the street, and gets to see their prediction come true.

In the full game, the mystery leads through the industrial canals, residential alleys, and up to Arthur’s observatory. The player can complete the town’s ordinary manifest and clock out, or reconstruct the address on Parcel #0000 and deliver the Chronos Stabilizer to Arthur before midnight. District 1 should make both ambitions tangible. Earning three signatures feels like a completed shift. Finding the address gives you a reason to work tomorrow.

### 2. What counts as finishing the prototype

| Milestone in play | Player action | Visible payoff |
|---|---|---|
| First successful shift | Deliver all three regular parcels in one morning and return to Beppe. | He stamps the timecard. The player can explore, inspect Locker #0000, or start another morning. |
| First mystery solved | See the old address at the canal during unloading. Inspect Locker #0000 at the Depot. | The courier writes **Meridian House** in the destination field. The recipient and entrance fields remain open leads for later districts. |
| Demo complete | Earn a stamped shift at least once and fill the destination field, in either order. | Beppe’s desk offers a short demo-end card showing the signed manifest and the recovered destination. Continue exploring or replay with the Depot bicycle. |

The proof run fits in two short shifts on foot; a curious player may succeed in one. A missed window still leaves the streets and investigation available. The ten-minute day is an upper bound. A player who has learned what they came for can return to the Depot and retry immediately.

### 3. What the first two mornings feel like

**First shift.** At 07:00, Beppe slides three parcels across the counter. The manifest shows that the Bakery and Bookshop receive deliveries this morning, while Town Hall opens at 11:00. Through the Depot door the player sees a fountain and the Bakery sign. They deliver the thermometer, follow the shopfronts to Ivo’s Bookshop, and hand over the maps. Ivo points out the shutter beside his shop: “Town Hall printers used to come through there. Their door code is still on the dispatch plate, east wall of the hall.”

Town Hall is their last stop, but it is still early. At the fork the player can cross Fountain Square or climb Clock Steps. From the steps they can examine an old canal timetable, then reach Town Hall just as the counter opens. On its east wall the dispatch plate supplies the arcade code. At the bridge, rope marks and a worker stacking empty slings explain what they missed. “Every morning at ten. You can still read the old address when they swing the plate around.” Back at the Depot, the timecard is signed. Tomorrow already has a purpose.

**Next shift.** The player pins Canal Bridge and takes the same first two deliveries. This time they recognize the printer’s sign beside Ivo’s door. One press enters the known code. They emerge beside Town Hall, turn east, and catch the barge unloading. The worker rotates the plate; the player presses E to copy **Meridian House**. On the way back, the Town Hall counter opens. When the player compares their note with the surviving letters on Parcel #0000, the destination fits. The decisive moment is turning toward the water because they know what is about to happen.

These are example routes. A player who sees the boat on their first exploratory trip earns the same discovery. Beppe never enforces a stop order.

### 4. District layout and travel budget

Build the streets using the existing District 1 map. Measure from interaction point to interaction point at walking speed in the greybox, with doors and corners in place. The following values are **design targets in real seconds**, before input hesitation. Longer stretches need readable landmarks and a visible next decision.

| Walkable connection | Target | What the player sees or decides |
|---|---:|---|
| Depot → Bakery / Depot → Fountain Square | 38 s / 26 s | The bakery sign marks the direct first delivery. The fountain orients a player heading east. |
| Bakery → Bookshop / Bakery → Fountain Square | 28 s / 25 s | Ivo’s hanging map sign draws the player north. The square allows a different stop order. |
| Bookshop → Fountain Square → Town Hall | 37 + 30 s | Wide public streets, easy to read and suitable for the bicycle. |
| Bookshop → Clock Steps → Town Hall | 35 + 45 s | The overlook contains the canal timetable. Stairs require walking. |
| Bookshop → print arcade → Town Hall | 24 s | A shutter and printer’s mark identify both ends. The passage opens with the learned code and requires walking. |
| Town Hall → Canal Bridge | 18 s | The east-wall dispatch plate and canal crane share a sightline. The player can see the load before reaching it. |

**Timing check.** Ten real minutes represent 17 game hours. One real second advances the clock by 1 minute 42 seconds. Leaving at 07:00 and walking Depot → Bakery → Bookshop takes 66 seconds. From there, the public route reaches Town Hall around **10:46**, and Clock Steps around **11:08**. The 13 extra seconds on the steps buy a clue while the counter would otherwise be closed. The arcade reaches Town Hall around **09:33**, then Canal Bridge around **10:04**. That trip costs 108 seconds plus any live interaction or steering time. The return walk takes 18 seconds. A player back early can read the dispatch plate or watch the clerk set up.

Prototype unloading runs **10:00–10:35**. The earlier concept ended at 10:20, leaving a practiced walking route only about nine real seconds of margin after reaching the bridge. The longer window gives about 18 seconds of margin. Measure a first-time player’s route before tightening it. If cyclists can reach the boat by another road, count it as a valid solution.

### 5. Parcel, event, and discovery rules

| Stop | Availability | Deliver or inspect | Feedback and state change |
|---|---|---|---|
| Depot dispatch | Any time inside; clock paused | E at Beppe’s desk | Once per shift, take all three named parcels together. The manifest reads 0/3. A second interaction shows shift status. |
| Bakery | 07:00–11:00 | Deliver thermometer | One signature and a short receipt. The baker points north toward Ivo. |
| Bookshop | 07:00–11:00 | Deliver street maps | One signature. Ivo gives the lead about the dispatch plate. The shutter can be examined on either side. |
| Clock Steps | All day | Examine posted timetable | Record the unloading time and bridge location. This is an optional way to learn the schedule. |
| Town Hall counter | 11:00–13:00 | Deliver date wheel | Before opening, show “Counter opens at 11:00.” After closing, show “Back tomorrow at 11:00.” A successful handoff adds the third signature if the other two are complete. |
| Town Hall east wall | All day, independent of the counter | Read dispatch plate | Record arcade code **1842** and both entrances. The map draws the connection. |
| Canal Bridge | 10:00–10:35 | E at the moving plate or its worker | Confirm the old destination. Before unloading, show the moored barge and its time. Afterward, the worker gives the schedule for tomorrow. Either hint can be pinned. |
| Locker #0000 | Any Depot visit | E to compare the label with notebook evidence | With the witnessed address, fill the destination field. Without it, show the surviving fragment “… House” and the empty field. |

**Handoffs.** Use the clock value at the moment E is pressed. Opening times are inclusive; closing times are exclusive. An 11:00 attempt succeeds at Town Hall; a 13:00 attempt is late. A closed counter keeps its parcel in the bag. An already signed delivery gives a brief acknowledgment. A wrong door identifies the building. Only a successful handoff removes the parcel and stamps its manifest row. Players can always see what they delivered earlier that shift.

**Clues.** A lead records where and when to look. Evidence records what the courier personally saw. Reading the timetable qualifies as a lead; seeing the address plate qualifies as evidence. Each fact appears once, regardless of source or repeat visits. No mystery interaction requires a parcel in the bag unless it explicitly takes place during a handoff.

### 6. Movement, interaction, and transport

**Walking.** Use eight-direction movement on WASD and arrow keys. Cap diagonal magnitude at the straight-line speed. Keep immediate start and stop on keyboard release. Begin tuning at the existing 5 Unity units per second. Use colliders that allow a courier to pass a shop corner cleanly. Test all three doors from the side and on a diagonal before placing decorative props near them.

**E interaction.** Show one prompt naming the action and target, such as “E · Deliver thermometer” or “E · Read dispatch plate.” At an overlap, prefer an eligible handoff, then the closest target ahead of the player. Keep the visible prompt and the actual target identical. Dialogue captures E until dismissed. Holding E must never accept a parcel, dismiss its receipt, and activate the next interaction in one press.

**Bicycle.** The rack is visible from the first departure. For a self-contained District 1 build, Beppe gives the rack combination when the destination on Locker #0000 is filled. This keeps the walking puzzle playable and gives the player a new tool to try immediately afterward. Start road speed at 8 units per second, or 1.6× walking. A/B time it against the prefab’s current 10 units per second. Use the same direct steering as walking. The prototype needs a readable speed change and reliable stops at doors.

- E operates the rack lock. Space mounts when beside the unlocked bicycle and dismounts while riding. Dismount leaves the bike beside the player; it can be collected there later. The map shows its parked position. At morning reset it returns to the Depot rack.
- Put a pair of bollards at the arcade and a clear first step at Clock Steps. Approaching either on the bike shows “Foot passage · Space to park.” Leave enough room to turn or dismount. Deliveries on an ordinary street work from the saddle.
- The choice should be apparent at Ivo’s. Ride the public road and have a bike waiting at Town Hall, or park at the shop and reach the canal sooner on foot. Test the whole outing, including the return.
- For beta, give the GDD’s 1.3× skateboard a specific trip it serves. A portable board that can be carried through foot passages would reward journeys with repeated changes of surface. Prototype it after the walking and cycling routes both play well.

### 7. HUD and notebook

| Surface | Information | Player action |
|---|---|---|
| Street HUD | Clock and phase, signed parcels out of three, one nearby action prompt, small orientation map with the pinned location | Move and interact. Give every time-sensitive cue a text or shape cue alongside color. |
| Manifest · Tab | Each item, recipient, delivery window, and current state: carried, delivered or missed | Pin one destination. The signed row remains visible after the parcel leaves inventory. |
| Map · M | Player, named landmarks, selected pin, parked bicycle, and the arcade once discovered | Pin a known landmark or event. A dashed arcade with a lock symbol means “code known; shutter closed this morning.” |
| Clues · notebook tab | Compact notes grouped by place. Each shows the observation, its source, and relevant time. Confirmed address evidence is visually distinct from a schedule lead. | Pin “Canal Bridge · unloading 10:00–10:35.” On acquisition show one short “Copied to notebook” notification. |
| Receipt / reset | Recipient, signed item and count after a handoff; newly retained facts and this shift’s signatures at reset | One press dismisses. Return focus to the street or Depot deterministically. |

Tab opens the manifest and M opens the map directly. While the notebook is open, M switches to the map; M again on the map closes it. Tab or Esc closes the notebook. Support arrows and Enter for selection. Pinning marks a place; the player still chooses the streets. The notebook pauses the clock so the player can read and compare routes.

### 8. Clock, repeat mornings, and saving

The clock starts at **07:00** when the player first leaves the Depot. Keep the GDD phases at 11:00, 13:00, 18:30, and 20:00. Depot interiors, dialogue, keypads, notebook and pause menu suspend time. The clock runs outdoors only after every open modal has closed. Closing a notebook inside the Depot leaves the clock at the same instant. Reading a receipt suspends time; a street sign or small HUD prompt alone does not.

At midnight, show the violet fog, summarize retained discoveries, and wake at the Depot. Inside the Depot after an outing, Beppe also offers **Start another morning**. Explain that current parcels and signatures reset; let the player confirm or go back. This uses the same reset as midnight.

| Retain across mornings and application restarts | Rebuild each morning |
|---|---|
| Learned codes, schedule leads, address evidence, filled locker field, completed-shift stamp, loop count, discovered map connections | Courier at Depot at 07:00, three parcels ready for dispatch, empty daily manifest, unsent deliveries, closed shutters, parked locked bicycle, NPC and barge schedules |
| Save immediately after a new fact, locker field or shift stamp. Continue begins at the Depot with the saved notebook. | Clear active pin and temporary receipt. A known code opens its lock with one E press. Resetting twice cannot duplicate parcels or award discoveries twice. |

### 9. Unity implementation order and ownership

The current project already has basic movement, a bicycle toggle, facing-based interaction, boss dispatch, inventory delivery, a clock, and notebook tabs. The first integration job is to connect those pieces through one real handoff in Main.

| Order | Implementation | Acceptance in the shared build |
|---|---|---|
| 1 · One Bakery run | **Xiangyu + Bogdan.** Reuse PlayerInteractor, BossNPC, BuildingDoor and ParcelInventory. Have the door return an interaction outcome and update a daily manifest that can retain signed rows. Drive the prompt and receipt from that same outcome and target. | A fresh player picks up exactly three parcels, finds the Bakery, presses E once, and sees 1/3 on both HUD and manifest. |
| 2 · Three stops and the clock | **Andrii, Bogdan, Gabriele + Xiangyu.** Give counters time windows and result text. Centralize pause ownership. The HUD consumes the same clock and delivery status as the doors. | The clerk refuses at 10:59, accepts at 11:00, closes at 13:00. Reading in the Depot cannot restart the clock. |
| 3 · Two mornings on foot | **Elif + Gabriele** build and sign the roads, plate, timetable, and bridge event. **Xiangyu + Andrii** wire world discoveries to the notebook, keypad and map. **Bogdan** wires reset, locker and timecard. | Finish all three on foot. Retry, use the remembered code, witness the plate, fill the locker field, and reach the demo-end card. Exit and relaunch after learning the code; it still works. |
| 4 · Transport | **Xiangyu + Elif.** Replace the unconditional bike toggle with rack, proximity and passage rules. Add visible bike parking and a map marker. | Space at spawn leaves the player on foot. An unlocked bike can be parked, retrieved, and used for a different route. Both reset paths return it to its rack. |
| 5 · Submission | **Whole team.** Produce a Windows build from the shared scene. Assign one person to integrate scene changes at a time. | A fresh player completes the two-loop experience with keyboard only. A returning player can continue with their notebook. The evidence and delivery paths also work in reverse order. |

**Implementation details for Xiangyu.** PlayerController and PlayerInteractor are the starting points. Add arrow-key movement and direct M-to-map input alongside the existing bindings. Keep input focus in the active modal. In TabMenu, bind tab listeners once and release only the menu’s own pause when closing. Replace NotebookTabPage’s automatic first test discovery with discoveries emitted by actual interactions. The existing GameManager discovery set is a useful runtime cache; store stable clue IDs for disk persistence. Let the daily manifest keep all three parcel IDs and their outcomes so PackagesTabPage can display completed deliveries.

### 10. Playtest and scope decisions

Give a fresh player the Windows build and say, **“You’re the courier. Take your shift and see what you can find out about the undeliverable parcel.”** Let them choose their order. Record their first route, which door or landmark caused hesitation, the in-game time they reached the bridge, and what they chose on the next morning.

| Watch for | Decision after the test |
|---|---|
| They press E repeatedly at the correct door. | Fix the approach area, target selection, or visible prompt before changing timing. |
| They stand outside Town Hall with a closed counter and no plan. | Put the timetable or dispatch plate in their sightline and give the clerk a visible opening cue. |
| They learn the code but take the same street next morning. | Check whether they know where the arcade exits and why being early matters. Ask what they expected to gain. |
| They choose the arcade, head straight to the bridge, and still miss the plate. | Measure steering and sign-reading time on the actual level. Widen the viewing window or shorten the final approach. |
| They finish one shift and say “Tomorrow I’ll go through Ivo’s and catch that boat.” | The design has communicated a plan. Hand the controls back and see whether they can carry it out. |

**December 6 priority.** Protect the walking route, the learned shortcut, the bridge payoff, the notebook, and a dependable reset. If time is tight, use a worker flipping a two-frame sign for the barge and a static street map with moving markers. Finish the bike once the walking run passes. The later districts, skateboard, and two full-game endings belong to the following milestones.

**Basis.** This proposal uses the repository’s v0.1 GDD and README, the local dev implementation, the Oakhaven District 1 route study, and the interface field guide. The bridge schedule, prototype bike unlock, hint placement, and demo-end conditions are proposed design decisions. Route times are paper estimates to replace with measured values in Unity.
