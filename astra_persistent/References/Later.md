# Earlier "Later" Ideas · Explained in Plain English

This reference file translates the 35 ideas previously marked **Later** during earlier design reviews into concrete, plain-English descriptions of what a player would actually see or do. **Later** simply keeps an option on the table; **Retired** marks endings that were set aside when the team settled on the current story structure.

> **Context shift:** In an earlier draft of the mystery, *two* different buildings each had a "Workbench 2," so players had to cross-reference shipping marks and staff lists to deduce both building and worker. The current proposal in [MASTER_GDD.md](../MASTER_GDD.md) replaces that paperwork puzzle with a sharper, more personal twist: **Meridian House is the repair shop that *sent* Parcel #0000**, and the **Clock Tower** is its true destination.

---

## 1. Investigating the Torn Label

| ID | Plain-English Idea | What the Player Experiences |
|---|---|---|
| **G17** | **Keep the clue readable after the barge leaves** | At `10:00`, the crane hoists a crate whose stencil is visible from the bridge. After `10:35`, a leftover crate or manifest sheet beside the bridge lets late arrivals read the same mark. *(Included as team vote **Q3**.)* |
| **G27** | **Check the staff list without carrying parcels** | From `08:30`, Marta lets you inspect the town staff list even if you didn't bring her parcel, so investigation never feels gated behind routine deliveries. |
| **G18** | **Fill in two missing address fields** | Parcel #0000's label needed both a building and a recipient; you could guess early, then back up your answer with witnessed shipping and staff evidence to claim the box. |
| **G19** | **Stamp matching clues instead of using dropdown menus** | Rather than selecting answers from a UI dropdown, you physically stamped the matching building next to the three-waves mark and stamped the matching worker beside Workbench 2. |
| **X13** | **Line up the torn label visually** | Overlay a sketch of a shipping mark onto #0000's torn corner—when the halves align into one unbroken sun and three waves, you know you found the right building. |
| **G20** | **Keep partial progress when guessing** | If you identified the right building (*Meridian House*) but guessed the wrong worker, the clerk confirmed the correct half so you only had to fix the name. |

---

## 2. How Repeat Mornings Feel

| ID | Plain-English Idea | What the Player Experiences |
|---|---|---|
| **G31** | **Jump ahead in familiar dialogue (`Predict`)** | Press `Enter` to say Beppe's morning briefing yourself (*"Four parcels. The valve's on top."*), getting your satchel immediately—while `E` always lets you listen to the full lines. |
| **G32** | **Let someone surprise your prediction** | You predict Marta stamped 37 wrong forms, and she pulls a 38th out from under her lunch—a warm reminder that people aren't robots. *(Included as team vote **S2**.)* |
| **G34** | **Track your best single-morning shift** | Today's four checkboxes reset each loop, while the previous page quietly records your personal best shift alongside a dedicated page for #0000. |
| **G35** | **Turn each discovery into a clear next action** | After talking to Nico, your notebook immediately notes *"I can describe his skateboard now,"* pointing straight back to Lost & Found. |
| **P28** | **Separate permanent knowledge from daily items** | The skateboard's description stays permanently in your notes, while its status flips cleanly between *At Lost & Found* and *Borrowed today* each loop. |
| **G36** | **Choose whether to keep your map pin on reset** | When manually restarting Tuesday, you can keep your current map marker (e.g., on the bakery) or clear it, with `Esc` canceling the reset cleanly. |
| **G28** | **Offer a gentle hint at night if you're stuck** | If you missed the canal clue, meeting Lina after dark gives you a nudge toward the shop mark—or you can skip straight to restarting Tuesday. |

---

## 3. Visual Clarity & Quality-of-Life Details

| ID | Plain-English Idea | What the Player Experiences |
|---|---|---|
| **P01** | **Show clearly when the clock is paused** | Step inside the post office at `10:14` and the HUD reads `10:14 · Paused` so players immediately trust they can read safely indoors. |
| **P02** | **Preview the exact time before skipping ahead** | A time-skip button displays its destination upfront (e.g., *"Skip to 07:43"* or *"End morning at 11:00"*) so players never jump past an appointment by accident. |
| **P04** | **Explain why the map can't be pinned indoors** | Inside the post office, entries note *"Open the map outside"* so the address stays readable without confusing why pinning is disabled indoors. |
| **P06** | **Bold only the one clue that matters** | Highlighting just the key detail—such as **before 07:30**—lets players scan dialogue and notebook entries effortlessly. |
| **P10** | **Show the parcel physically changing hands** | During a handoff, the parcel tag shifts from your satchel to the recipient and a stamp lands on the receipt so the exchange feels tactile. |
| **P11** | **Point map markers cleanly to doorways** | Place the marker tip right on the interaction threshold so it never hides the sidewalk or door beneath it. |
| **P16** | **Make Simo recognizable at a glance** | Give Simo a rolled manifest and reflective cuffs so you spot the dockworker by the canal before his name label even appears. |
| **P17** | **Show the bakery's outcome right in the window** | Fresh rolls cool behind the glass if you saved the oven; a folded cloth drapes over an empty counter if you missed `07:30`. *(Included as team vote **S1**.)* |
| **P18** | **Give the skateboard visible details & a chalk outline** | Inspecting the board reveals the three scratches by the tail, and borrowing it leaves a playful chalk outline on its Lost & Found shelf. |
| **P19** | **Close up the square at night** | At `23:00`, kiosk shutters are pulled down and coffee steam is gone—instantly signaling that Oakhaven has gone to sleep. |
| **P20** | **Keep text boxes out of the way of props** | Fade shop signs when the player walks behind them, and position dialogue boxes so they never cover the crate or landmark someone is pointing at. |
| **P25** | **Combine stacked delivery popups into one line** | Merge multiple rewards into a single clean toast (e.g., *"Parcel delivered · Staff list open from 08:30"*) while quietly logging the details in the Notebook. |

---

## 4. Two Experimental Mechanics (Explored, Not Required)

| ID | Plain-English Idea | What the Player Experiences |
|---|---|---|
| **X10** | **Team up with a "paper echo" of yourself** | Record yourself carrying coffee across the square, then watch a paper-cutout copy repeat your trip while you haul gelato the opposite way. |
| **X11** | **Rotate Ivo's upside-down window map** | Spin the map right-side up until its fountain and canal align with Oakhaven, revealing a side entrance pointed out by the pigeon. |

---

## 5. Feeling the Loop Finally End

| ID | Plain-English Idea | What the Player Experiences |
|---|---|---|
| **N11** | **Show the missing spring clicking into place** | Peek inside the tower clockwork to see an empty gap—the spring from #0000 fits that exact spot, and the gears resume ticking. *(Folded into **T1**.)* |
| **N12** | **Honor earlier loops in a soft pencil note** | On the final summary page, today's deliveries appear in crisp ink, while a gentle pencil note under *I Remember* adds *"I saved the bakery once."* |
| **N14** | **Turn the Restart button into "Turn the page"** | In the finale, the exact button you used all game to restart Tuesday transforms into *"Turn the page"*—stepping forward into Wednesday morning. |
| **P24** | **Let Wednesday's sound break the habit** | At midnight, instead of the familiar rewind swoop, hold a beat of silence before the first bright chord of Wednesday's music enters at `00:01`. |

---

## 6. Retired Endings *(Replaced by the Meridian House Sender Twist)*

| ID | Earlier Idea | What It Used to Be |
|---|---|---|
| **G21** | Identify the commuter by his ticket | Two buildings both had a Workbench 2; matching three waves on a commuter's ferry ticket told you which building he worked in. |
| **G26** | Move the hill's paperwork desk to the docks | A dockside clerk window replaced the hilltop receiving office so you could check tickets, staff lists, and schedules in one spot. |
| **G29** | Have the night stranger hint toward the docks | If you hit a closed door on the hill, the stranger asked *"Where was he before work?"* to steer you toward the commuter at the quay. |
| **G30** | End the story once the address is deduced | Credits rolled right after identifying *Meridian House*—before you ever got to deliver #0000 or see Wednesday dawn. |
