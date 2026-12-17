# Nine Design Decisions for the Full Game

Use the [interactive voting page in Field_Guide.html](Field_Guide.html#ideas) to save and export your picks, or mark this printable sheet during a team meeting. Leave a row blank if the team hasn't talked it through yet.

*(Note: These nine questions reflect the revised ~20-minute full-game proposal across **Fountain Square**, **Canal Docks**, **Old Town**, and **Clock Tower**. Earlier individual notes remain archived in [References/Selections.md](References/Selections.md).)*

| District | ID & Proposal | Accept | Later | Reject |
|---|---|:---:|:---:|:---:|
| Fountain Square | **S1** · Show the bakery's outcome right in the window | ☐ | ☐ | ☐ |
| Fountain Square | **S2** · Let Marta surprise your Predict button once | ☐ | ☐ | ☐ |
| Canal Docks | **Q1** · Add a timed drawbridge schedule (`08:15–08:45`) | ☐ | ☐ | ☐ |
| Canal Docks | **Q2** · Deliver Gino's fishing reel & run his favor to earn the bike | ☐ | ☐ | ☐ |
| Canal Docks | **Q3** · Give the south-pier angler canal timing & Old Town gossip | ☐ | ☐ | ☐ |
| Old Town | **O1** · Reveal that Meridian House *sent* Parcel `#0000` | ☐ | ☐ | ☐ |
| Old Town | **O2** · Run a dead-simple 3-way parcel swap (Seeds / Paint / Clock Tools) | ☐ | ☐ | ☐ |
| Old Town | **O3** · Lock the Clock Tower arch behind Vera's 4-digit keypad gate | ☐ | ☐ | ☐ |
| Clock Tower | **T1** · Make the finale a "Perfect Morning" run + tower console switch | ☐ | ☐ | ☐ |

---

## What Each Idea Actually Feels Like (and What It Costs)

### Fountain Square

#### **S1 · Show the bakery's outcome right in the window**
- **What happens:** Walk past Rosa's bakery after `07:30`. If you delivered the shutoff valve in time, golden rolls sit cooling behind the glass; if the oven caught fire, a folded cloth drapes over an empty counter.
- **Why it works:** Players see the mark they left on Oakhaven naturally—no popup notification required.
- **Watch out for:** A tiny cloth prop is easy to miss at pixel scale, so make sure the whole storefront window visibly changes state.
- *Estimate: Low effort · High impact*

#### **S2 · Let Marta surprise your Predict button once**
- **What happens:** On a repeat Tuesday, you use **Predict** (`Enter`) to beat town clerk Marta to her complaint: *"Thirty-seven forms stamped with the wrong day, right?"* Instead of simply agreeing, she slides open a desk drawer: *"Thirty-eight. Found one hiding under my lunch."*
- **Why it works:** Even a memorized conversation can still catch you off guard and make you smile.
- **Watch out for:** Save this trick for *one* memorable joke. If characters constantly contradict Predict, the button stops feeling trustworthy.
- *Estimate: Low effort · Medium impact*

---

### Canal Docks

#### **Q1 · Add a timed drawbridge schedule (`08:15–08:45`)**
- **What happens:** At `08:15`, a warning bell rings and the wooden bridge lifts for 30 in-game minutes to let morning boat traffic pass through the canal.
- **Why it works:** It feels 100% real-world logical and turns **Gino's bicycle** from a generic speed boost into the exact tool that lets you beat the bridge bell during the Clock Tower finale.
- **Watch out for:** Tune the exact window during playtesting so a player on foot gets caught cleanly once (teaching the schedule) while riding Gino's bike clears it with comfortable margin.
- *Estimate: Medium effort · High impact*

#### **Q2 · Deliver Gino's fishing reel & run his favor to earn the bike**
- **What happens:** Beppe sends you to the canal house with a fishing reel for retired postman **Gino**. Grateful, Gino asks you to walk his brother **Simo's** forgotten lunch thermos and an old blank bridge-opening photo across the canal. Simo scribbles `"Still late. Love, your little brother."` on the back and shows you his dock shipping clipboard (`Meridian House · Old Town`). Bring the photo back to Gino and he gives you the permanent **lock combination to his green-basket bicycle** at the post office.
- **Why it works:** Gives you a natural courier reason to visit both banks of Canal Docks and ties your best speed upgrade to a memorable retired postman.
- **Watch out for:** Keep the bike code auto-entered from your notebook once learned so players never have to re-type numbers on later Tuesdays.
- *Estimate: Medium effort · High impact*

#### **Q3 · Give the south-pier angler canal timing & Old Town gossip**
- **What happens:** The fisherman already drawn on the bottom-left pier of `quay.png` warns you about the `08:15–08:45` drawbridge bell and mentions seeing the repair-shop lady from Old Town looking frantic about yesterday's temp mixing up her street.
- **Why it works:** Uses a character already present in the scene art to smoothly link Canal Docks to Old Town with two quick lines of dialogue.
- **Watch out for:** Keep his lines short (2–3 speech bubbles max) so chatting feels breezy rather than wordy.
- *Estimate: Low effort · Medium impact*

---

### Old Town

#### **O1 · Reveal that Meridian House *sent* Parcel `#0000`**
- **What happens:** Once Vera opens Monday's outgoing order book, she drops a two-word twist: *"We sent it."* Because only the top-left corner of `#0000`'s label survived, you were following the return address all along. Yesterday's single outgoing parcel was a replacement mainspring for watchmaker **Arthur Finch** at the **Clock Tower**, needed before `09:00`.
- **Why it works:** A symbol you stared at from minute one flips meaning—and putting small sender stamps in the top-left corner of regular parcels makes the reveal feel 100% fair in hindsight.
- **Watch out for:** Make sure Beppe immediately accepts Arthur Finch's name back at the post office so claiming `#0000` feels frictionless.
- *Estimate: Medium effort · High impact*

#### **O2 · Run a dead-simple 3-way parcel swap (Seeds / Paint / Clock Tools)**
- **What happens:** Because Monday's runaway temp scrambled three deliveries right on Old Town's lane, **Vera** won't trust a brand-new courier with Arthur's gate code until you straighten them out. All three neighbors stand on the same street with unmistakable items: **Elia** (gardener) wants her **Flower Seeds**, **Marco** (house painter) wants his **Paint Cans**, and **Vera** (repair shop) wants her **Clock Tools**.
- **Why it works:** Pure, tactile courier problem-solving that even a distracted player understands in two seconds—and once you earn Vera's gate code, you never have to repeat the swap on future loops.
- **Watch out for:** Give each carried box an unmistakable icon/label (`Seeds`, `Paint`, `Tools`) so players never have to memorize fiddly item names.
- *Estimate: Medium effort · High impact*

#### **O3 · Lock the Clock Tower arch behind Vera's 4-digit keypad gate**
- **What happens:** Instead of an invisible wall, the green ivy arch beside Meridian House holds a real private keypad gate because Arthur Finch hates unannounced visitors. Earning Vera's trust unlocks the **4-digit gate code** permanently in your notebook.
- **Why it works:** Gives Old Town a concrete, logical reward that respects time-loop knowledge—on Loop 4 you auto-punch the code in one press and ride straight through.
- **Watch out for:** Make sure the gate can be inspected early (`Locked — Courier code required`) so curious players know why they can't go up yet.
- *Estimate: Low effort · High impact*

---

### Clock Tower *(Ending)*

#### **T1 · Make the finale a "Perfect Morning" run + tower console switch**
- **What happens:** Put everything together on one crisp final morning: grab `#0000` at `07:00` (optionally still saving Rosa's bakery for a "Golden Tuesday" bonus!), unlock **Gino's bike**, beat the **`08:15`** Canal Docks drawbridge, enter Vera's **4-digit gate code**, and deliver `#0000` to **Arthur Finch** before `09:00`. Step briefly inside `workshop.png` as Arthur installs the spring and lets you flip the stabilizer breaker on the blue console—then wake up on **Wednesday** with visual epilogue callbacks for the people you helped.
- **Why it works:** Turns the ending into a thrilling victory lap that rewards everything you learned across Oakhaven, rather than bolting on an unrelated minigame at the finish line.
- **Watch out for:** Always keep saving Rosa's bakery *optional* on the final loop so players aren't forced to juggle too many deadlines if they just want to reach Wednesday.
- *Estimate: Medium effort · High impact*

---

## Recommended Priority Order *(If We Build in Stages)*

1. **Protect the core chain first (`Q2`, `O1`, `O3`, `T1`):** Gino's favor → Simo's clipboard & bike code → Vera's *"We sent it"* reveal + gate code → Perfect Morning run & Wednesday. Together they form the complete ~20-minute game.
2. **Add `O2` (Old Town 3-way swap) and `Q1` (timed drawbridge) next:** They give Districts 2 and 3 their own gameplay meat and make Gino's bike genuinely shine.
3. **Layer in the low-cost charm (`S1`, `S2`, `Q3`, Wednesday epilogue callbacks):** Each takes minimal engineering time and makes Oakhaven feel warm, alive, and handcrafted.

*Effort and impact labels are rough planning estimates; nothing here is locked into a sprint yet.*
