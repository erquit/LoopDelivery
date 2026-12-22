# Loop Delivery · The Morning That Wouldn't End

**Full-Game Design Specification · Oakhaven Express Team Guide**  
*December 2026 · Target runtime: ~20 minutes · Contains full-story spoilers · Implementation spec for `Loop Delivery`*

> **Note on folder name:** `astra_persistent` (ASTRA) is simply the working name of this design package. The game itself is still ***Loop Delivery***, set in the seaside canal town of **Oakhaven**.

---

## 1. The Pitch in Plain English

It's your very first morning as a summer courier in **Oakhaven**—hired in a hurry because Monday's temp courier panicked and quit before dinner. At **07:00**, postmaster **Beppe** slides a satchel of everyday parcels across the counter and sends you into a sunlit town square. You notice one odd box sitting back on the left shelf: **Parcel #0000**, its address label ripped diagonally across the middle so the recipient's name is completely gone. All that survives in the top-left corner is a small **sun over three waves** and the torn word **`… House`**.

Then midnight hits. A wall of fog rolls down from the hill, swallows the street, and snaps you right back to **07:00 on the same Tuesday**.

Nobody remembers meeting you, helping you, or teasing you. Your satchel is back where it started. **Only your pocket notebook remembers.**

*Loop Delivery* is a cozy, ~20-minute top-down pixel-art mystery about **turning familiarity into mastery**. Every Tuesday loop teaches you something real about Oakhaven—a deadline, a bridge schedule, a lock combination, a neighbor's mix-up—until you can stitch everything together into one crisp "Perfect Morning" run that breaks the loop and wakes up **Wednesday**.

---

## 2. What Already Exists vs. What This Proposal Adds

### What we already have (the presented prototype)
The [current build on itch.io](https://polimi-game-collective.itch.io/loop-delivery) proves the core morning loop inside Oakhaven's town center:

- **07:00 dispatch:** Postmaster **Beppe** hands you four parcels at once, and you choose your own route. Time pauses indoors so you can read and plan in peace.
- **The 07:30 bakery deadline:** Delivering a shutoff valve early saves **Rosa's** bakery from an oven fire. Arrive late and everyone still gets out safely while Rosa signs your receipt—teaching you to prioritize it next loop.
- **The twins' errand:** After making any delivery, barista **Teo** and gelato seller **Ada** offer a coffee-and-gelato back-and-forth (currently on a 60-second timer) that gives you a lead toward the docks.
- **Working loop tools:** You already have the skateboard (borrowed once you learn its description), a bicycle near the office, a persistent **Notebook**, and a **Predict** button (`Enter`) to jump ahead in familiar conversations. Right now, the story stops before Parcel #0000 can be solved or delivered.

### What this proposal adds (a complete ~20-minute game)
Working within the team's agreed scope—**three full districts plus one dedicated ending space**, with **Meridian House** and the **Clock Tower** as two separate buildings—this proposal gives each place a grounded, logical role in a 4-loop story:

| Place | Everyday Feel | Core Gameplay Beat | How It Moves `#0000` Forward |
|---|---|---|---|
| **1. Fountain Square** | Sunlit town center | Deliver 4 parcels, borrow the skateboard, carry coffee & gelato for the twins (no 60s timer). | The twins recognize `#0000`'s sun-and-waves mark from cargo boxes down at **Canal Docks**. |
| **2. Canal Docks** | Working canal & bridge | Deliver a fishing reel to retired postman **Gino**, run his thermos + photo favor across the timed drawbridge to **Simo**, and earn **Gino's bicycle**. | Simo's shipping clipboard links the sun mark to **`Meridian House · Old Town`**, and Gino hints it's in the return-address corner. |
| **3. Old Town** | Quiet lanes & craft shops | Fix a dead-simple **3-way parcel swap** (*Flower Seeds, Paint Cans, Clock Tools*) left by Monday's temp courier. | Repairer **Vera** drops the twist—**Meridian House *sent* `#0000`** to Arthur Finch—and gives you his **4-digit Clock Tower gate code**. |
| **Clock Tower** *(Ending)* | Quiet hilltop garden | Pull off the **"Perfect Morning" Run** using Gino's bike, beating the drawbridge, unlocking the ivy gate, and arriving before `09:00`. | Step inside briefly as Arthur installs the spring, flip the stabilizer switch on the console, and wake up on **Wednesday**. |

*(Scene architecture: each of the three districts and the Clock Tower hilltop is built as its own separate Unity scene with logical transitions, plus four enterable interior scenes—Post Office, Gino's Canal House, Meridian House Atelier, and Clock Tower Workshop. Each exterior district is fleshed out to roughly the scale of—or slightly smaller than—the prototype's District 1 (~71 × 58 tiles), with the concept images serving as decorative visual-density references rather than cramped literal layouts.)*

---

## 3. The 20-Minute Pacing Arc (4 Crisp Loops)

The game is paced for roughly **four Tuesday loops of 4–5 minutes each**, plus a warm Wednesday morning epilogue:

| Loop | Runtime | Focus | Player Story |
|---|---|---|---|
| **Loop 1** | `0–5 min` | **Fountain Square** | Learn the town, probably miss Rosa's `07:30` bakery fire, meet Ivo/Marta/Nico, borrow the skateboard, help the twins to learn about **Canal Docks**, hit midnight fog and discover your notebook survived. |
| **Loop 2** | `5–11 min` | **Canal Docks** | Save Rosa's bakery right away, deliver **Gino's** fishing reel, learn the **drawbridge** schedule, carry Simo's lunch thermos & old photo across the water, check Simo's **dock clipboard** (`Meridian House · Old Town`), and earn **Gino's bicycle lock code**. |
| **Loop 3** | `11–16 min` | **Old Town** | Hop on **Gino's bike** at `07:00`, zip to **Old Town**, untangle the 3-way box swap (*Seeds / Paint / Clock Tools*) for **Elia, Marco, and Vera**, uncover the **"We sent it"** twist, and save **Arthur's address + 4-digit gate code** (realizing it's already past `09:00`). |
| **Loop 4** | `16–20 min` | **Clock Tower → Wednesday** | Claim `#0000` at `07:00` (optionally saving Rosa's bakery on the way out!), hop on **Gino's bike**, beat the **drawbridge**, punch in Vera's **gate code**, deliver `#0000` before `09:00`, stabilize the tower clock, and enjoy **Wednesday morning**. |

---

## 4. How the Torn Label (`#0000`) Connects Everything

```mermaid
flowchart TD
    Start["Post Office (23:59 -> 07:00)<br/>Parcel #0000 sits on shelf with torn label<br/>Top-left corner survives: Sun over 3 waves + '... House'"]
    Twins["District 1: Fountain Square<br/>Help Teo & Ada -> 'We see that sun on boxes at Canal Docks'"]
    Docks["District 2: Canal Docks<br/>Deliver Gino's reel -> Bring thermos & photo to Simo<br/>Simo's dock clipboard: 'Meridian House · Old Town'<br/>Gino gives Bike Code + return-address hint"]
    OldTown["District 3: Old Town<br/>Fix 3-way swap (Seeds / Paint / Clock Tools) for Elia, Marco & Vera"]
    Twist["THE TWIST: 'We sent it.'<br/>Meridian House was the sender, not the recipient!<br/>Recipient: Arthur Finch · Clock Tower (before 09:00)<br/>Vera gives 4-digit Ivy Gate Code"]
    Run["Final Morning Run (07:00 - 09:00)<br/>Claim #0000 -> Unlock Gino's Bike -> Beat Drawbridge -> Unlock Ivy Gate"]
    Tower["Clock Tower -> Wednesday<br/>Deliver spring -> Flip stabilizer breaker -> 'Five, partner. Day Two.'"]

    Start --> Twins --> Docks --> OldTown --> Twist --> Run --> Tower
    Start -. "Curious explorer spots Meridian House early" .-> OldTown
```

> **Why the twist feels fair:** Give every ordinary parcel in your satchel a small **sender's stamp in the top-left corner** (a wheat sheaf for the bakery's supplier, a fountain pen for the map printer, etc.). Because Parcel `#0000`'s label is torn diagonally across the middle, *only* that top-left corner survived—so players naturally assume `… House` is the destination until Vera opens Monday's outgoing ledger. Sharp-eyed players who notice the pattern—or wander straight into Old Town early—can even suspect the truth ahead of time.

> **One-line unifying comedy thread (zero extra reading):** Beppe mentions casually at `07:00` that *"Monday's temp quit before dinner, so expect a few mix-ups out there."* No collectible sticky notes, no extra text boxes—yet suddenly Ivo's upside-down map, Nico's unlabeled skateboard in Lost & Found, Old Town's three swapped boxes, and `#0000`'s torn label shoved onto a back shelf all connect into one effortless running gag.

---

## 5. Opening Hook & District Walkthroughs

Each district has a pair of handcrafted pixel-art concept scenes (exterior and interior) you can explore with clickable pins and audio mixes in [Field_Guide.html](Field_Guide.html#walks).

### Opening Hook · One Impossible Moment
1. **Tuesday, 23:59.** Closing up alone in the quiet post office, you press **`E`** to lift **Parcel #0000** off the left shelf and inspect its torn corner (`… House` + sun over three waves).
2. **Midnight hits.** Fog rolls across the floorboards. Match-cut on your hand hovering over the exact same box.
3. **Tuesday, 07:00.** Morning light fills the office. `#0000` is right back on the shelf—**yet your sketch of its torn label is already waiting inside your notebook.**

Across the counter, Beppe hands over your satchel: *"Four today, new kid—and Monday's temp quit before dinner, so expect a few mix-ups out there. Valve's right on top."*

---

### District 1 · Fountain Square — *Carry a message*
*Concept art: [square.png](References/Scenes/square.png) · [office.png](References/Scenes/office.png)*

**The space:** A fleshed-out town hub built around the central fountain plaza, with the post office, **Rosa's bakery**, **Ivo's bookshop**, **Town Hall**, **Teo's** coffee kiosk, and **Ada's** gelato kiosk positioned with logical travel distance between landmarks (the concept PNG compresses everything into one frame—in-game, e.g., Rosa's bakery should not sit right next to the post office). Clear paths around the fountain make walking, skating, and biking comfortable.

**Your four regular shift parcels:**

| # | Parcel | Recipient | What pays off across loops |
|---|---|---|---|
| **01** | Shutoff valve | **Rosa** *(baker)* | Arrive **before 07:30** to stop the oven fire; later, fresh rolls cool in the window (instead of a cloth over an empty tray) and she promises you the first warm roll—which you can cheekily ask about on another morning. |
| **02** | Street maps | **Ivo** *(bookseller)* | Monday's temp hung his window map upside down ("only the pigeon noticed"). Ivo also casually points curious couriers toward the older shops across the canal. |
| **03** | Date wheel | **Marta** *(town clerk)* | Wishing it were already Wednesday, she stamped 37 forms with the wrong day. Use **Predict** on a later Tuesday to zip right through her routine. |
| **04** | Skateboard bearings | **Nico** *(skater)* | Missing his blue skateboard by the fountain. Talk to him—with or without the bearings—to learn the description (*blue deck, three scratches, crooked sun sticker*) and borrow it from Lost & Found that same morning. |

**The Twins' Errand (Drop the 60-second timer — no foam-swan mechanic):**  
After your first delivery, **Teo** asks you to carry a hot coffee across the square to his twin sister **Ada**, because neither can leave their counter. Drop the prototype's stressful 60-second countdown (and do **not** implement any foam-swan / bumpy-cobbles spill mechanic): simply carry Teo's hot coffee to Ada and bring Ada's **lemon gelato** back to Teo. Whichever twin you finish with spots `#0000`'s sun mark in your notebook and points you to **Canal Docks**.

---

### District 2 · Canal Docks — *Cross the canal & earn the bike*
*Concept art: [quay.png](References/Scenes/quay.png) · [gino.png](References/Scenes/gino.png)*

**The space:** Weathered timber, slate-blue canal water, a straight wooden drawbridge linking a cozy canal-side home (west bank, laundry flapping in the breeze) to a working freight dock with a yellow truck and loading crane (east bank), plus a relaxed fisherman sitting on the south pier. Footsteps audibly shift from pavement to hollow wooden planks as you cross.

**A real reason to knock on Gino's door:**  
Beppe has an extra parcel addressed to **Gino** at the canal house—a **new fishing reel** *(matching the fishing rods and tackle box inside `gino.png`)*. Delivering it introduces you to Oakhaven's retired postman, who walked your exact route for thirty years before his knees gave out.

**Gino's side quest (your excuse to meet Simo):**  
Delighted with his fishing reel, Gino asks for a quick courier favor across the bridge where his younger brother **Simo** works the freight dock:
1. Bring Simo his **forgotten lunch thermos** (left on Gino's porch before shift).
2. Ask Simo to sign the back of an **old bridge-opening photo** (*"He always scribbled something rude on the back of photos—this one's still blank."*).

**Canal rhythm & dock clues:**
- **Timed Drawbridge (`08:15–08:45`):** Real canals open for boat traffic! The bridge bell rings and the deck lifts briefly for the morning cargo barge—splitting the docks for 30 in-game minutes. Getting caught once teaches you the exact schedule and makes **Gino's bicycle** feel genuinely valuable later.
- **The South-Pier Fisherman:** Chat with the angler already sitting on the bottom-left pier in `quay.png`. He tells you the exact minute the bridge bell rings and drops a casual breadcrumb toward District 3 (*"Usually the repair-shop lady from Old Town drops a crate here every morning—today she looked frantic about some mix-up."*).
- **Simo's Freight Dock:** Grateful for his hot thermos, Simo grabs your pen, writes **`"Still late. Love, your little brother."`** on the photo, and lets you look at his **dock shipping clipboard** next to the yellow truck. Right beside `#0000`'s sun-over-three-waves stamp sits the full name: **`Meridian House · Old Town`**.

**Gino's double reward:**  
Carry the inscribed photo back to Gino. He laughs (*"Little brother—he's fifty-six"*), writes down the **lock combination to his green-basket bicycle** (which he donated to the post office last week, so the code works on every future Tuesday!), and glances at your `#0000` sketch with a veteran postman's eye: *"Top-left corner with red twine? Funny place for a destination, kid. Go ask **Meridian House** in **Old Town**."*

---

### District 3 · Old Town — *Untangle the mix-up & unlock the gate*
*Concept art: [quarter.png](References/Scenes/quarter.png) · [atelier.png](References/Scenes/atelier.png)*

**The space:** Quiet cobblestone lanes, fluttering laundry lines, bright flowerbeds, and small craft workshops. Right in the middle sits **Meridian House** (clock and curio repairs) under a red-and-cream striped awning. Just beside it, a **green ivy archway** holds a locked iron gate leading uphill to the **Clock Tower**.

**The Setup:** Yesterday's runaway temp mixed up three packages right on this street before quitting. **Vera**, the repairer at Meridian House, is swamped and fed up with Oakhaven Express—she refuses to hand a brand-new courier **Arthur Finch's private hilltop gate code** until you straighten out the three swapped boxes right outside her door.

**The Dead-Simple 3-Way Parcel Swap (Zero Overthinking):**  
All three neighbors stand on the same street, and every item is immediately obvious at a glance even for a distracted player:

| Neighbor | Role on the Lane | Got by Mistake | Actually Ordered |
|---|---|---|---|
| **Vera** | Clock Repair Shop *(Meridian House)* | **Flower Seeds** *(light rattling packet)* | **Clock Tools** *(heavy metal toolbox)* |
| **Elia** | Gardener *(flowerbed house across the lane)* | **Paint Cans** *(paint-splattered box)* | **Flower Seeds** *(light rattling packet)* |
| **Marco** | House Painter *(studio next door)* | **Clock Tools** *(heavy metal toolbox)* | **Paint Cans** *(paint-splattered box)* |

**The Big Reveal + Locked Hilltop Gate:**  
Hand Vera her **Clock Tools** and she finally relaxes, flipping open Monday's outgoing ledger to check what else the temp ruined—and freezes:

> *"Wait a second… Monday afternoon. Only one outgoing box left my counter: a replacement **mainspring** for **Arthur Finch** up at the **Clock Tower**. That sun mark on `#0000` is our return stamp—**we sent it**, and Arthur never got it."*

Because Arthur Finch hates unannounced visitors, the green ivy arch leads to a **locked private keypad gate**. Now that you proved you're reliable, Vera writes two permanent facts into your notebook:
1. **True Recipient:** `Arthur Finch · Clock Tower` (so Beppe can address and release `#0000`).
2. **Gate Code & Cutoff:** The **4-digit keypad code** for the ivy gate, plus Arthur's **`09:00`** clock-test deadline. *(Once saved in your notebook, you never need to redo the 3-way swap on future loops!)*

---

### Ending · Clock Tower — *The "Perfect Morning" Run*
*Concept art: [hill.png](References/Scenes/hill.png) · [workshop.png](References/Scenes/workshop.png)*

No gimmicky minigame—the finale is a crisp, rewarding **courier victory lap** that brings together everything you learned across Oakhaven:

1. **07:00 — Post Office:** Use **Predict** to zip past Beppe's morning speech, give him Arthur Finch's name, and claim the addressed `#0000`. *(You can take it solo without redoing your four regular deliveries.)*
2. **Optional "Golden Tuesday" Flex (`07:10`):** Save Rosa's bakery on your way out if you want! Never required to finish the game, so nobody gets stuck—but pulling off both on the final Tuesday earns a warm bonus on Wednesday.
3. **07:20 — Unlock Gino's Bike:** Pop open the bike lock outside the post office with Gino's saved code.
4. **07:45 — Beat the Canal Docks Drawbridge:** Race across the wooden bridge before the **`08:15`** barge horn lifts the deck. *(Trying the final run on foot without Gino's bike gets you caught by the raised bridge right around `08:15`—making Gino's bicycle feel genuinely essential and earned!)*
5. **08:25 — Old Town → Locked Ivy Gate:** Breeze past Meridian House, punch Vera's saved **4-digit code** into the ivy gate keypad (auto-entered in one press), and ride up into the quiet hilltop garden (`hill.png`, with its brick Clock Tower and green observatory dome).
6. **Before `09:00` — Deliver `#0000` & Stabilize the Clock:**
   - If you arrive at `09:00` or later, a porch notice has flipped to **`Next collection: Wednesday`** (*"There hasn't been a Wednesday."*), motivating one clean rewind to `07:00`.
   - Arrive before `09:00` and hand `#0000` straight to **Arthur Finch**. Step inside the clock chamber (`workshop.png`) for a brief, satisfying beat: Arthur snaps the replacement mainspring into the central clockwork (the original *Chronos Stabilizer*, shown as a crisp clock part) and asks you to **flip the stabilizer breaker** on the blue diagnostic console as the downward drift curve levels out.
7. **Wednesday Arrives:**
   - Snappy cut to the opening post office shot: `Tuesday 23:59` pauses a heartbeat where the rewind sound used to play—no fog!—and ticks cleanly to **`Wednesday 00:01`**.
   - **Wednesday, 07:00:** You instinctively hit **Predict** (*"Four parcels. The valve's on top."*), and for the first time all game, Beppe breaks your streak: **"Five, partner. This one's for you."** *(Works warmly with `E` too: "Four for the town—and one for you, partner.")*
   - The four-parcel signature rhythm plays—resolving on a brand-new **fifth chord** as you open your official Oakhaven Express staff pass: **`Day Two`**.

**Wednesday Epilogue Callbacks (Visual Payoffs for Optional Kindnesses):**  
Before rolling credits, you can choose to sit by the fountain or take one calm look around Oakhaven:
- **Saved Rosa's bakery** on your final Tuesday → warm golden rolls waiting on the post office counter.
- **Helped both twins** → Teo and Ada sharing a break together at one counter (two cups, one stall).
- **Helped Gino & Simo** → both brothers leaning on the Canal Docks bridge railing together off-shift.
- **Fixed Old Town's mix-up** → bright flowers blooming outside Elia's gate, and Ivo's window map finally right-side up while the pigeon tilts its head sideways.

---

## 6. Core Systems & Controls

### One Unified Notebook (`Tab`): *Today* vs. *I Remember*
| Left Page · **Today** *(resets at 07:00)* | Right Page · **I Remember** *(permanent across loops)* |
|---|---|
| Parcels in satchel & today's signatures | Names, schedules, promises, and the `07:30` bakery cutoff |
| Borrowed rides in use & active favors | `#0000` torn-label sketch, sender, recipient & `09:00` cutoff |
| Bakery window state & Old Town's swapped boxes | Skateboard description, Gino's **bike lock code**, Vera's **4-digit gate code** |

Whenever a note unlocks a new action, surface **one clear prompt** right beside the person or object (`E · Give valve`, `E · Unlock bike`, `E · Enter gate code`). Never force players to re-type codes or repeat old dialogue just to prove they remember.

### Predict (`Enter`), Repeat Dialogue Awareness & Rides (`C` / `Space`)
- **Predict (`Enter`):** Skip familiar morning lines while still hearing every new reaction or player choice (`E` always plays the full conversation normally). Predict stays consistently reliable (Marta's `S2` surprise is excluded).
- **Repeat-Conversation Awareness:** Whenever you speak to an NPC again after already talking to them (or after finishing their beat in the current loop), they must recognize that you have already spoken—delivering a short contextual reminder or follow-up instead of replaying their first-contact greeting.
- **Blue Skateboard (`C`):** Borrowed early in Loop 1 once you learn its description from Nico. After delivering Ivo's maps yourself on an earlier loop, returning Nico's board + bearings lets him skate today's maps over to Ivo for you (trading your ride for a favor).
- **Green Bicycle (`Space`):** Earned through Gino & Simo's canal story and built for longer district stretches—especially beating the `08:15` drawbridge during the Clock Tower finale.

### Minimap, Wayfinding & Navigation (`M`)
- **Regenerated Minimap:** Regenerate and align the minimap / expanded map (`M`) to match the new multi-district layouts.
- **Explicit Courier Icon:** Show a clear, explicit icon for the delivery guy (player) on the minimap.
- **Clear Destination Selection & Directional Arrow:** Make the selected/locked destination stand out clearly on the minimap, and display a directional arrow pointing toward the destination whenever the player locks/selects it.

### Clock, Controls, Character Art & Audio
- **Clock & Pacing:** Runs smoothly outdoors and pauses completely indoors, during dialogue, and inside the Notebook (`Tab` also includes a confirmed *"Restart Tuesday at 07:00"* button, plus clear previews before any time skip). Tune walk, skateboard, and bicycle speeds (and/or clock rate) to fit the fleshed-out districts so the timed beats (`07:30` bakery fire, `08:15–08:45` drawbridge, `09:00` Clock Tower) preserve the intended ~20-minute pacing. Midnight reset stays snappy (`23:59` fog → `07:00` wake-up, no sluggish night walk).
- **Controls:** `WASD` / Arrows move · `Esc` Cancel (left) · `Enter` Predict / Optional action (middle) · `E` Continue / Interact (right) · `Tab` Notebook · `M` Map · `C` Skateboard · `Space` Bicycle.
- **NPC Character Art:** Build NPCs using the LimeZu Character Generator in `asset_packs/moderninteriors-win/2_Characters/Character_Generator`.
- **Audio Storytelling:** Full sound design—ambient district mixes, footsteps that shift from stone to hollow wood on the canal bridge and mute while riding, plus distinct tactile sounds for each regular delivery (valve clank, folded maps, date stamp, skate bearings), replayed in your exact delivery order when Beppe signs you out, resolving on a new fifth chord on Wednesday.

---

## 7. Scope & Priority Guide *(If Time Gets Tight)*

1. **Must-keep spine:** The `23:59 → 07:00` torn-label hook, **Gino's delivery + Simo's dock clipboard + bike lock code**, Old Town's **3-way swap + *"We sent it"* twist + 4-digit gate code**, and the **Perfect Morning run to Clock Tower + Wednesday morning**.
2. **High-impact, low-cost polish:** Changing the bakery window after `07:30` (`S1`), the south-pier fisherman's gossip (`Q3`), repeat-conversation NPC awareness, minimap wayfinding arrow + courier icon, and the Wednesday visual epilogue callbacks. *(Excluded: `S2` Marta Predict surprise and the twins' foam-swan / bumpy-cobbles mechanic.)*
3. **Tune during playtesting:** The exact drawbridge lift window (`08:15–08:45`) and district road lengths so the Clock Tower run feels tight on foot, breezy on Gino's bike, and comfortable within a 20-minute full playthrough.

---

### Where to Go Next
- **[Field_Guide.html](Field_Guide.html)** — Interactive browser guide with all 8 pixel-art concept maps, clickable pins, Notebook preview, audio mixes, 9 team votes, and the 222-entry asset catalog.
- **[Writing.md](Writing.md)** — Full draft dialogue, Predict lines, and Notebook entries.
- **[Idea_Checklist.md](Idea_Checklist.md)** — Printable checklist of the 9 team decisions with effort, impact, and priorities.
- **[Research/Creative_References.md](Research/Creative_References.md)** — Creative inspirations and design evolution notes.
- **[Assets/Credits.md](Assets/Credits.md)** — Full art, audio, and font credits (€0 extra spend).
