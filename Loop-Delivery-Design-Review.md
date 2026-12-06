# Loop Delivery design review and idea book

**Team working document · 1 December 2026 (revised 3 December 2026) · District 1 scope**

Oakhaven has a ten-minute day, a courier with daily parcels, and a town that forgets everything at midnight. The most promising part of that premise is the second trip past a familiar doorway. Yesterday you arrived five seconds too late, got detoured around a spilled cart blocking the street, and didn't know whose skateboard was sitting in Lost & Found. Today you claim the board at `07:00` before returning it later, stop the street accident before it happens, save the morning bake, and pick up a retired resident's abandoned bicycle guilt-free. Build District 1 around that cascade of mastery.

**Scope of this review:** Everything below focuses exclusively on **District 1 (Central Town & Depot)** so the team can present and polish one complete, self-contained district before designing later districts. For December 6, build the core morning/midday shift, the `Walk -> Lost & Found Skateboard -> Grandpa's Abandoned Bicycle` loop progression, at least one preventable street disaster, the Parcel #0000 `Meridian House` reveal, and enough afternoon/evening pacing that District 1 stays engaging across the clock.

## 1. Where the base game could lose the player

These are design risks inferred from the two GDDs. A short playtest can tell us which ones actually matter.

| What the player might experience | Why it could happen | Change worth trying |
|---|---|---|
| “I just follow the next address.” | A fixed manifest gives a destination, but little reason to choose one street over another. | Put two people worth seeing on the long road and a timed discovery at the end of the short one. Let the player pin a personal appointment alongside the job. |
| “I got here early, so now I stand still.” | Opening hours can punish efficient travel. | Give the closed Town Hall counter a view of the dispatch plate and the unloading crane. Add a bench offering an explicit jump to the next scheduled hour for players who choose to wait. |
| “The game wants me to replay its tutorial.” | Every reset restores the same parcels and introductions. | Start subsequent mornings with the bag ready on the desk and let the courier interrupt NPCs by finishing their sentences before they can repeat their speech. Keep full intro dialogue available optionally. |
| “I got faster, so every route got easier.” | A universal speed boost preserves the same best road. | Give the Skateboard (`1.3×`) portability through stairs and indoor passages, while the Bicycle (`1.6×`) dominates wide paved roads and cargo capacity but must be parked outside. |
| “I collected a clue. I have no idea why.” | A clue counter measures acquisition while hiding the deduction. | Give Parcel #0000 a damaged address and a recognizable mark. At the locker, let the player choose the sketch that completes the label. |
| “I missed ten seconds. My whole run is ruined.” | A single fleeting event can feel arbitrary, especially on a first visit. | Show preparations, the event, and its aftermath. A late arrival gets tomorrow's appointment. A failed bonus leaves the main shift completable. Allow early restart at the Depot. |
| “There is one correct route and the designer knows it.” | A rigid sequence turns optimization into guessing. | Track the shift stamp, vehicle access, prevented accidents, and address discovery independently. Accept an early bridge discovery, reversed deliveries, and an investigation-only loop. |
| “Everything finishes by 13:00, leaving half the day empty.” | Morning/midday parcels wrap up in under four real minutes while midnight is at 10 minutes. | Add a second wave of afternoon/dusk tasks, timed evening events, and a Bench Skip / Early Clock-Out option (or tune the prototype loop clock to 5–6 minutes). |

## 2. The District 1 three-loop arc

**Opening image.** Beppe is using the undeliverable Parcel #0000 to level his ledger. Beside his counter sits the Depot's **Lost & Found Crate** with a colorful skateboard poking out—but Beppe refuses to hand it over unless someone names the owner and exact sticker design. Elsewhere in town (`[TBD location]`), an old bicycle leans against a fence, tagged `"Somebody's bike — better not take it without permission."` Before stepping outside, the player inspects Parcel #0000 (`... House` + a sun above three waves). The street clock starts at departure (`07:00`).

**Loop 1 — On foot (`1.0×`), learning the town's problems.**
- **Missed by seconds (`08:00`):** Walking straight to the Bakery (`38 s`) arrives right as smoke billows from the chimney at **`08:00` (`~35 s` after `07:00`)**. The Baker still accepts the thermometer late, coughing that the **Back-Alley Gate** stays shut while they clean the oven.
- **Blocked street (`09:00`):** Crossing **Fountain Lane**, a heavy produce/supply cart tips off a curb and spills across the road—clogging the fast street for the rest of the day and forcing a slow detour. The flustered handler mutters: *"I forgot to put the wooden brake chock under the wheel before 09:00!"*
- **The Lost & Found clue:** Near **Clock Steps**, a skater complains that their board is sitting in the **Depot Lost & Found**, describing its exact deck colors and sticker so you can bring it back to them if you pass by.

**Loop 2 — Skateboard (`1.3×`), preventing disasters & earning the Bike.**
- **Borrowing before returning (`07:00`):** Back in the Depot, you interrupt Beppe mid-sentence, recite the skater's exact board description, and **claim the Skateboard from Lost & Found at `07:00`**. Now you can use its `1.3×` speed to make all your morning deliveries faster *before* handing it back to the skater later in the day!
- **Save the Bakery (`~07:49`):** At `1.3×` speed (`~29 s`), you beat the `08:00` burnout, opening the **Bakery Back-Alley Shortcut**.
- **Prevent the `09:00` accident:** Skate past Fountain Lane **before `09:00`** and kick the brake chock under the cart. The spill never happens—keeping the fastest east–west road open all day!
- **Deliver to Grandpa:** Because your shortcuts and clear roads save precious morning minutes (or unlock Grandpa's morning/midday delivery route cleanly), you deliver **Grandpa's parcel**. During the handoff, Grandpa sighs that he doesn't feel safe riding anymore and left his **Bicycle abandoned at `[TBD location]`**—telling you to take it freely whenever you need it!

**Loop 3+ — Bicycle (`1.6×`), mastering the full day.**
- At `07:00`, grab the Lost & Found Skateboard, skate straight over to `[TBD location]`, and hop onto **Grandpa's Bicycle (`1.6×`)** guilt-free! (Trying to take it on Loop 1 before Grandpa gives permission still refuses to let the courier steal.)
- Now you command both vehicles: blast down open roads on the Bicycle (`1.6×`), park outside **Print Arcade (`1842`)** or **Clock Steps**, catch the `10:00–10:35` **Canal Bridge** unloading plate (`Meridian House`), match it on Locker #0000, and tackle Afternoon, Dusk, and Night events before midnight fog hits.

**Demo completion.** Earning a stamped shift plus identifying `Meridian House` on Locker #0000 unlocks a short completion scene at Beppe's desk (noting that the recipient still reads `"Unknown"` for future districts). Players can clock out right away or keep exploring District 1 through Dusk and Midnight.

### District 1 streets and timing

| Connection | Walk (`1.0×`) | Skate (`1.3×`) | Bike (`1.6×`) | What makes it readable or worth taking |
|---|---:|---:|---:|---|
| Depot yard → Bakery | 38 s | **29 s** | **24 s** | Striped awning visible from Depot. `08:00` oven burnout (`35 s`) sits right between Walk and Skate! |
| Bakery → Bookshop (Main / Alley) | 28 s / *15 s* | 22 s / ***12 s*** | 18 s / *(walk)* | Saving the Bakery before `08:00` unbolts the narrow Back-Alley Shortcut directly toward Ivo's. |
| Fountain Lane (`09:00` Cart Incident) | 20 s *(+25 s detour)* | **15 s** | **12 s** | Chocking the wheel before `09:00` keeps the straight lane open; letting it spill forces a slow detour. |
| Bookshop → Fountain Square → Town Hall | 37 s + 30 s | 28 s + 23 s | **23 s + 19 s** | Espresso cart on west side, gelato stand on east side. Wide turns suit the Bicycle. |
| Bookshop → Clock Steps → Town Hall | 35 s + 45 s | **27 s + 35 s** | *(stairs)* | Overlook holds the canal timetable and the Skater. Skateboard tucks under your arm up stairs. |
| Bookshop → Print Arcade → Town Hall | 24 s | **18 s** | *(indoor)* | Printer's hands mark both ends. Requires code `1842`. Foot & Skateboard only; bikes must park outside. |
| Town Hall → Canal Bridge | 18 s | 14 s | **11 s** | East-wall dispatch plate and canal crane share a sightline. Whole near railing is a valid view zone. |

These are District 1's **paper timings** (`17 game hours / 600 s` = `102 game seconds per real second`) to verify in Unity against real corners and door pauses. Notice how the `08:00` Bakery cutoff (`35.3 s` after `07:00`) naturally guarantees Loop 1 players see the smoke on foot (`38 s+`) while Loop 2 players beat it cleanly on the Skateboard (`~29 s`).

## 3. Loop progression and vehicle upgrades (Walk → Skateboard → Bicycle)

In a time-loop game, the town resets at midnight while the player grows smarter and faster (*Outer Wilds*, *Majora's Mask*, *Minit*). Whenever midnight arrives—or when you clock a new morning at Beppe's desk—show a clear two-column **Morning Reset Summary**:

- **What resets at 07:00:** The town clock rewinds, Beppe puts today's parcels back on the desk, the Skateboard returns to Lost & Found, Grandpa's bike sits back at `[TBD location]`, and the `09:00` cart still needs chocking.
- **What stays with you:** Everything in your **Courier Notebook** (clues, schedule windows, disaster causes, pinned targets), learned **4-digit keypad codes**, the **Lost & Found claim description**, and **Grandpa's permission** to take his abandoned bike.

### Why the player upgrades across loops (and why neither vehicle is stealing)

Instead of arbitrary RPG unlocks or making the courier steal property, District 1 uses **social knowledge** to unlock **three clear mobility tiers across Loops 1–3**, where each tier solves real spatial bottlenecks:

| Vehicle | Speed | How knowledge unlocks it in District 1 | Pros | Cons |
|---|---|---|---|---|
| **On Foot** | `1.0×` (`5 u/s`) | Available from Loop 1 (`07:00`). | Fits everywhere (stairs, Print Arcade, narrow mud cuts), instant stop, zero setup time. | Too slow (`38 s`) to beat the `08:00` Bakery burnout (`35 s`) or cross town before morning windows close. |
| **Lost & Found Skateboard** | `1.3×` (`6.5 u/s`) | On Loop 1, talk to the **Skater** who lost it so you learn the owner & sticker details. On Loop 2 at `07:00`, claim it from Beppe's **Lost & Found** to "return it later"—and use it for your faster deliveries in the meantime! | **Available right at `07:00`** (beats `08:00` Bakery burnout in `~29 s`), **auto-tucks under your arm** on **Clock Steps** and inside the **Print Arcade**, zero parking delay. | Slower than the Bicycle on long open avenues; cannot carry heavy/bulky afternoon crates. |
| **Grandpa's Abandoned Bicycle** | `1.6×` (`8 u/s`) | Using the Skateboard & clear roads, deliver **Grandpa's parcel**. He tells you he no longer feels safe riding and left his bicycle abandoned at **`[TBD location]`**—free for you to take on this loop and every future loop without stealing. | Fastest way across **Fountain Square**, main roads, and the **Canal Bridge**; curb handoffs without dismounting; carries bulky afternoon cargo in its front basket. | **Blocked from stairs (`Clock Steps`) and indoor alleys (`Print Arcade`).** Must be parked outside (`Space`) and retrieved, and takes a quick detour to `[TBD location]` on each morning's pickup. |

> **Why force Skateboard → Bicycle?** On Loop 1 (`1.0×`), you miss the `08:00` Bakery save and get detoured by the `09:00` cart spill, making it too slow to reach Grandpa's delivery window cleanly while still covering your morning stops. Learning the **Lost & Found Skateboard** details on Loop 1 lets you blitz Loop 2 from `07:00`—saving the Bakery, chocking the `09:00` cart, and reaching Grandpa to unlock his **Bicycle** for Loop 3+! Once you have both, **Skateboard = agile mixed-shortcut tool**, while **Bicycle = open-road & afternoon cargo tool**. *(If we ever want a Tier 3 upgrade later in District 1 or beyond: a Depot Dynamo Lamp / Cargo Saddlebag for the Bike.)*

## 4. Foreknowledge dialogue interrupts (fast & funny Loop 2+ conversations)

Repeating full NPC introductions every time the clock resets kills momentum. Inspired by *Twelve Minutes* and *The Forgotten City*, track a persistent `HasMetBefore` flag per resident alongside current-loop state.

- **Loop 1:** Residents introduce themselves, explain their problem, and give their normal clue or receipt.
- **Loop 2+:** The moment an NPC starts their usual speech, show an optional **`[Interrupt · Cut to the chase]`** button (or `E` prompt tag). Picking it lets the courier finish the NPC's sentence, claim lost property, warn them about an accident, or recite town trivia before they finish saying hello:

> **Beppe:** *"Welcome to your first morning at Oakhaven Ex—"*  
> **Courier:** *"Thermometer to Bakery, maps to Ivo, wheel to Town Hall after eleven. Oh, and that blue board with the sun sticker in Lost & Found belongs to [Skater]—I'm dropping it off to them after my morning run."*  
> **Beppe:** *"...Did you read my clipboard and my Lost & Found log through the window?!"*
>
> **Cart Handler (`08:45`):** *"Whoa, thanks for kicking that wheel chock in! Wait—how'd you know the curb slopes right there?"*  
> **Courier:** *"Trust me, you do NOT want to pick up sixty turnips at nine o'clock."*
>
> **Ivo:** *"Ah, a fresh courier! Have you seen the new Oakhaven street—"*  
> **Courier:** *"You took out the fountain that hasn't been there since Tuesday, and the Print Arcade code is `1842` on Town Hall's east wall. Sign here."*  
> **Ivo:** *"...Who taught you that?!"*
>
> **Grandpa:** *"Careful on those stairs, kid—used to take my bike down there till my knees gave out—"*  
> **Courier:** *"And you left it unlocked over at `[TBD location]`, you don't mind if I put it to work, thanks Grandpa!"*  
> **Grandpa:** *"...Wait, did I already tell you that?"*

Keep the full original dialogue tucked behind an optional `"Tell me again"` choice so players can still re-read hints anytime, while repeated mornings feel brisk, reactive, and genuinely funny.

## 5. District 1 quests and full-day encounters (`07:00–00:00`)

District 1 should not run out of things to do at `13:00`. Every quest below lives inside District 1 and gives players clear reasons to explore Morning, Midday, Afternoon, Dusk, and Night.

### Morning & Midday Quests (`07:00–13:00`)

#### 1. The Baker's Burned Batch — why Loop 1 hurts and Loop 2 feels amazing
- **Loop 1 (`On Foot · 1.0×`):** The Bakery's faulty oven overheats at **`08:00`** (`35.3 s` after leaving the Depot at `07:00`). Walking takes `38 s+`, so you arrive right as smoke billows from the chimney and the oven bell rings. The Baker still signs for the thermometer late so your shift isn't soft-locked, but shuts the **Back-Alley Gate** while airing out the shop.
- **Loop 2 (`Lost & Found Skateboard · 1.3×`):** Claim the Skateboard at `07:00` and reach the Bakery in **`~29 s` (`07:49`)**—saving the morning batch! The grateful Baker unbolts the **Bakery Back-Alley Shortcut** (cutting `13 s` off the trip to Ivo's Bookshop).

#### 2. The Lost & Found Skateboard — borrow it fast, return it later
- **Loop 1 discovery:** At `07:00` inside the Depot, a skateboard sticks out of the **Lost & Found Crate**, but Beppe won't release it unless you know the owner and board details. Later on Loop 1, near **Clock Steps / Fountain Square**, you talk to the **Skater** (`08:30–16:00`), who groans that they forgot their **blue deck with three scratch marks and a sun sticker** at the Depot Lost & Found and asks you to grab it when you can.
- **Loop 2+ payoff:** At `07:00`, use a **Foreknowledge Interrupt** on Beppe to claim the Skateboard right off the bat! You get to ride it at `1.3×` speed across your entire morning shift to finish deliveries faster—and when you finally swing past the Skater later in the day to return it, they're thrilled you put it to good use (and let you keep borrowing it during shifts!).

#### 3. Preventable Disaster: The `09:00` Market Cart Spill (*The Sexy Brutale* / *Last Day of June*)
- **The problem on Loop 1:** Every morning at **`09:00`**, an overloaded handcart parked on the slight slope above **Fountain Lane** rolls forward and crashes—spilling crates across the street from `09:00` until closing. It clogs District 1's fastest east–west road, forcing slow detours around the square or up Clock Steps.
- **The observation:** Investigating the spill (or talking to the handler beside the mess) reveals the cause: *"Left the brake chock sitting on the crate instead of under the wheel—rolls off by nine every time."*
- **Loop 2+ intervention:** Roll past Fountain Lane **before `09:00`** (easy once you have the Skateboard!) and press `E` to jam the **wooden brake chock** under the wheel. The cart stays upright, the accident never happens, and **Fountain Lane stays completely clear for your Bicycle and afternoon runs**!
- *(Beta expansion idea: add a second preventable incident in the afternoon—e.g. latching a loose awning cable at `14:00` before `14:30` wind gusts knock a lamppost across the Canal approach!)*

#### 4. Grandpa's Abandoned Bicycle — earn the `1.6×` upgrade guilt-free
- **The block on Loop 1:** Tucked at **`[TBD location]`** (e.g., beside the Old Boathouse alcove or behind the Depot/Bakery garden fence) sits a sturdy road bicycle. Trying to ride it early prints: *"Somebody's bicycle. Better not steal it."*
- **The unlock (`Grandpa's Delivery`):** Deliver **Grandpa's parcel** (placed in a morning/midday window that is awkward on foot around the `09:00` blockade, but comfortable once you have the Skateboard and clear streets!). During the handoff, Grandpa chats fondly about his courier days before admitting: *"My knees aren't steady anymore—I don't feel safe riding my old bike, so I left it abandoned over at `[TBD location]`. Feel free to take it if it still rolls!"*
- **Loop 3+ payoff:** Now your Notebook logs **Grandpa's permission + `[TBD location]`**. On every future loop, you can hop onto the **Bicycle (`1.6×`)** cleanly without worrying about stealing!

#### 5. The Kiosk Twins — perishable dash across Fountain Square (`07:00–11:30`)
- **The setup:** **Teo** runs the **Espresso Cart** on the west side of Fountain Square; his sister **Ada** runs the **Lemon Gelato Stand** on the east side. Neither can leave an unattended register.
- **Gameplay (*Easy Delivery Co.* / *Paperboy* perishable run):** After your first parcel handoff, starting at Teo's hands you a **hot espresso** for Ada; starting at Ada's hands you a **cold lemon gelato** for Teo—with a **60-second real-time freshness bar** (`~100` game minutes). Pick a clean, mud-free line across the square before it cools or melts (retryable anytime that morning).
- **Payoff:** Ada watches the `10:00` canal crane from her booth and recognizes the **sun-and-waves mark** on Parcel #0000; Teo sketches it on a napkin for your Notebook—giving an alternate clue lead to the Canal Bridge.

> **Ada:** *"Lemon gelato for Teo. Keep it out of the sun, and don't let him pretend he wasn't staring across the square."*  
> **Teo:** *"Tell her the espresso was life-saving."*  
> **Courier:** *"You haven't taken a sip yet."*  
> **Teo:** *"She can still see me from over there."*

### Afternoon, Dusk & Night Content (`13:00–00:00` in District 1)

#### 6. Wave 2: The Afternoon Rush (`13:00–18:30`)
- **Why stay past midday?** Returning to the Depot after `13:00` (or checking the Afternoon Clipboard) triggers **Wave 2: three urgent Afternoon District 1 deliveries** built for Grandpa's Bicycle (`1.6×`) and clear roads:
  1. **Watch Repair Shop Mainspring (`13:30–16:30`):** Fragile parcel (*Death Stranding* style: bumping walls on the bike shakes it; keeping Fountain Lane accident-free gives you a smooth straight road!).
  2. **Canal Lockhouse Freight Permit (`14:00–17:30`):** Crosses past the Canal Bridge during the afternoon dock shift.
  3. **Heavy Print-Paper Crate (`14:30–18:00`, Bulky cargo):** Slows walking by `-20%` unless loaded onto the **Bicycle's front basket**, making Loop 3's bike unlock pay off immediately!

#### 7. The Dusk Photo (`18:30` at Fountain Square)
- **Setup (*The Forgotten City* schedule overlap):** A retired courier sets up a tripod at Fountain Square at **18:30** trying to photograph Ada and Teo together.
- **Gameplay:** If you delivered Town Hall's date wheel before `13:00` and finished the twins' morning espresso/gelato swap, ask the **off-duty Town Hall clerk after `18:00`** to mind both stalls for ten minutes. Return at `18:30` to watch Ada and Teo sprint into frame as the camera flashes—saving a permanent photo inside your Courier Notebook.

#### 8. After-Hours District 1 Mystery (`20:00–00:00` Night Phase)
- **Why explore District 1 at night?** Once streetlights turn on at `20:00`, two night-only discoveries turn the quiet evening streets into an atmospheric climax:
  1. **Night Mail Drop-Boxes (`20:30–22:45`):** Quiet streets let the `1.6×` Bicycle sweep three red postboxes across District 1 for an **Overtime Express Bonus** before shutters seal completely.
  2. **The Illuminated Archive / Canal Signal (`21:00–23:15`):** At night, Town Hall's east archive window glows and the **Canal Bridge watchman's radio** picks up static from the distant hillside beacon—revealing that **Meridian House** wasn't demolished, its street records were sealed the exact week Arthur stopped sending mail. At `23:30`, *The Final Hour* track and creeping purple mist turn the final 30 in-game minutes into a sprint back to Beppe's Depot before `00:00` swallows the town.

### District 1 micro-encounters (easy to toggle in as time permits)

| Encounter | Time window | How it changes District 1 gameplay |
|---|---|---|
| **Early Flour Trail** | `07:00–07:30` | Flour footprints lead to the Bakery side hatch before the main awning opens—only reachable in time on the **Skateboard** or **Bicycle**, rewarding fast starts. |
| **Noon Brass Parade** | `12:00–12:45` | A marching band blocks Fountain Square's wide road, forcing Bicycle riders to park (`Space`) and use **Clock Steps** or the **Print Arcade**. |
| **Afternoon Drizzle** | `15:00–16:30` | Light rain chases pedestrians under awnings, turning the shortcut path beside the canal muddy (`Muddy Boots`: `-30%` walk speed for `10 s`) while opening a dry covered passage behind the Arcade. |
| **Bench Waiting ("Pass Time")** | Any time | Marked benches (e.g., outside Town Hall or Watch Repair Shop) let you jump forward cleanly to the next discovered hour (`10:00`, `11:00`, `13:00`, `18:30`, `20:00`), previewing any delivery windows that will expire while you wait. |

## 6. District 1 cast, buildings, and core mechanics

### Characters and landmarks in District 1

Keep every NPC grounded and practical (*Easy Delivery Co.*, *Untitled Goose Game*), with loop humor driven by player foreknowledge:

| Resident / Building | Schedule & gameplay role | Flavor / Mystery detail |
|---|---|---|
| **Beppe (Depot & Lost & Found)** | Always inside (`07:00–00:00`, clock paused). Issues Morning & Afternoon waves, guards the **Lost & Found Crate** until you name the Skater's board, and unlocks Locker #0000 when `Meridian House` is proven. | Rocks his ledger on Parcel #0000. On Loop 2+, stares in disbelief as you recite his shift list *and* claim the exact Lost & Found board before he finishes speaking. |
| **Baker (Bakery)** | `07:00–11:00`. Oven burns at **`08:00`** unless you arrive early (`Skate`/`Bike`), which opens the **Back-Alley Shortcut**. | *"Right now my two oven settings are 'raw dough' and 'wave a towel at the smoke alarm.'"* |
| **Market Cart Handler (Fountain Lane)** | Sets up `08:30–09:00`. Cart spills at **`09:00`** unless you chock the wheel beforehand, blocking the fast lane all day. | On Loop 1, blames forgetting the chock; on Loop 2+, is hilariously bewildered when you fix it before anything goes wrong. |
| **The Skater (Clock Steps / Plaza)** | `08:30–16:00`. On Loop 1, tells you the color and sun sticker on their lost skateboard in Depot Lost & Found; happily takes it back later in the day after you used it to work faster! | *"Wait—you borrowed my lost board all morning to crush your deliveries before bringing it back? Honestly, respect. Use it anytime."* |
| **Grandpa (Quiet Porch / Bench)** | Morning/Midday delivery window. Once you hand over his parcel, tells you he gave up riding and left his **Bicycle abandoned at `[TBD location]`**. | Unlocks the Bicycle ethically (`"not stealing!"`) and rewards clear routes + morning speed. |
| **Ivo (Bookshop & Print Arcade)** | `07:00–11:00`. Takes street maps; guards the **Print Arcade** shortcut (`1842`) and tracks old neighborhood records. | Keeps maps where **Meridian House** was quietly crossed out; tries to ignore that every map update keeps listing Tuesday's edits. |
| **Ada & Teo (Fountain Square)** | `07:00–18:30`. Perishable espresso/gelato swap gives the canal crane lead; reunite at `18:30` for **The Dusk Photo**. | When you accept one twin's order, the other twin silently sets an empty cup or cone out on their counter across the plaza. |
| **Town Hall Clerk (Town Hall)** | `11:00–13:00` for the replacement date wheel; off-duty near the square after `18:00` (helps with the Dusk Photo). | East wall displays the `1842` dispatch plate all day so early visitors still leave with something useful. |
| **Dock Worker (Canal Bridge)** | `09:45` prep, **`10:00–10:35`** swinging `Meridian House` plate, `10:35+` aftermath + posted schedule; Night Watch radio at `21:00+`. | Leaves wet rope marks and chalked `10:00–10:35` hours beside the railing so late players know exactly when to return next loop. |
| **Watch Repair Shop** | Open `13:00–19:00` (Afternoon target). Front window clocks count down to the next major District 1 event; storefront bench lets you **Pass Time**. | Gives District 1 an afternoon landmark that feels mechanically alive even outside its delivery window. |

### Core mechanics to prioritize and tune

| Mechanic | Inspiration | Smallest test in Unity | Pass signal |
|---|---|---|---|
| **1. Preventable Street Disasters** | *The Sexy Brutale* & *Last Day of June* | Spawn the `09:00` Fountain Lane cart spill via `GlobalClockManager.SubscribeToGameTime`; let a pre-`09:00` `E` chock interaction cancel the blockade for that loop. | Players hit the blockade on Loop 1, note the time/cause, and proudly prevent it on Loop 2+. |
| **2. Knowledge-Gated Vehicle Ownership** | *Outer Wilds* & *The Forgotten City* | Gate Lost & Found Skateboard behind learning its description from the Skater, and gate Grandpa's abandoned Bike at `[TBD location]` behind his permission dialogue (refuse "stealing" early). | Players feel clever borrowing the lost board at `07:00` and earning the bike ethically from Grandpa. |
| **3. Foreknowledge Interrupts** | *Twelve Minutes* & *The Forgotten City* | Track `HasHeardIntro` per NPC; show `[Interrupt · Cut to the chase]` on Loop 2+ to finish NPC speeches and skip straight to actions/handoffs humorously. | Testers laugh on Morning 2 and leave the Depot in under 5 seconds. |
| **4. Rumor-Graph Notebook + Map Pin** | *Outer Wilds* & *Majora's Mask* | Wire District 1 clues into `NotebookTabPage` (`leadsTo` graph), separate **Leads** (`10:00` timetable, `09:00` cart) from **Evidence** (`Meridian House`), and allow pinning **1** spot onto `MinimapController`. | Players track unfinished leads visually and navigate using the HUD pin. |
| **5. Bench Skip & Early Clock-Out** | *Majora's Mask* & *Outer Wilds* | Wire `GlobalClockManager.TryAdvanceTo` to 1–2 benches (`10:00`, `11:00`, `13:00`, `18:30`, `20:00`) and allow `Start New Morning` at Beppe's desk. | No tester sits idle staring at the clock waiting for an opening hour. |
| **6. Skate vs. Bike Surface Rules & Cargo** | *A Short Hike*, *Easy Delivery Co.* & *Death Stranding* | Walk (`5 u/s`) everywhere; Skate (`6.5 u/s`) auto-stashes at stairs/arcade; Bike (`8 u/s`) parks (`Space`) at bollards and carries bulky/fragile Afternoon parcels cleanly. | Players choose Skateboard for Clock Steps/Arcade loops and Bike for wide Afternoon roads. |

## 7. Pacing the full 10-minute day in District 1

To make sure the `07:00–00:00` loop feels full without needing Districts 2–4, spread District 1's objectives cleanly across the five clock phases:

| Phase | In-game hours | Real duration (10-min loop) | What happens in District 1 |
|---|---|---|---|
| **Morning** | `07:00–11:00` | `2m 21s` | Claim Lost & Found Skateboard (`07:00` Loop 2+), Wave 1 parcels (Bakery, Bookshop, Grandpa), **`08:00` Bakery burnout**, **`09:00` Market Cart Spill** (preventable!), Kiosk Twins swap, **`10:00–10:35` Canal Bridge `Meridian House` reveal**. |
| **Midday** | `11:00–13:00` | `1m 10s` | **Town Hall** accepts Date Wheel (`11:00–13:00`), **Noon Brass Parade** (`12:00–12:45`) blocks Fountain Square road, return Skateboard to Skater if swinging by Clock Steps. |
| **Afternoon** | `13:00–18:30` | `3m 14s` | **Wave 2 Afternoon Dispatch** at Beppe's desk (Watchmaker fragile part, Lockhouse permit, Bulky print crate for Grandpa's Bike!), **Afternoon Drizzle** (`15:00–16:30`). |
| **Dusk** | `18:30–20:00` | `0m 53s` | **The Dusk Photo (`18:30`)** at Fountain Square, daytime shops pull shutters at `19:00`, hilltop violet beacon begins pulsing north of town. |
| **Night** | `20:00–00:00` | `2m 22s` | **Night Postboxes (`20:30–22:45`)**, **Town Hall Archive / Canal Radio mystery clue (`21:00–23:15`)**, `23:30` violet fog creeps inward → sprint to Depot or reset at `00:00`. |

**How District 1 wraps up (Demo Ending):** Completing a stamped shift and confirming **`Meridian House`** on Locker #0000 triggers a satisfying end-of-demo scene at Beppe's desk. Beppe moves Parcel #0000 onto the outgoing shelf with `"Recipient: Unknown (See Future Districts)"`—giving players the choice to **Clock Out** with a shift summary or **Keep Playing** to prevent the `09:00` crash, unlock Grandpa's Bicycle, and tackle Afternoon/Night routes.

## 8. Production plan for a five-person Unity team

Keep everyone building modularly against `Assets/_Game/Scenes/Main.unity` and shared prefabs (see [CODEBASE-GUIDE.md](file:///c:/Users/minef/Downloads/loop/CODEBASE-GUIDE.md)). Separate **current-morning state** from **persistent loop state** in one clear data contract inside `GameManager`:

- **Current-morning state (cleared at 07:00):** `shiftWave` (Morning vs. Afternoon), `bakerySavedToday`, `bakeryAlleyOpen`, `cartChockedToday`, `cartSpilledToday`, `skateboardClaimedToday`, `skateboardReturnedToday`, `arcadeOpenToday`, `parkedBikePosition`, active `ParcelInventory` items, and delivered-today flags.
- **Persistent state (kept across loops):** `discoveredClues` (`ClueInventory`), `knownKeypadCodes` (`1842`), `knowsLostSkateDetails`, `knowsGrandpaBikeLocation`, `npcsMetBefore` (for Foreknowledge Interrupts), `decodedParcelDestination` (`Meridian House`), and `loopCounter`.

| Team member & focus | Dec 6 Prototype priority | Verification check |
|---|---|---|
| **Bogdan · Depot & Progression** | Morning + Afternoon parcel dispatch via `BossNPC`, clean 07:00 reset, Lost & Found Skateboard claim check, and Locker #0000 `Meridian House` match. | Reset restores parcels/cart/doors while preserving Notebook clues, `npcsMetBefore`, skate knowledge, and Grandpa's permission. |
| **Andrii · Clock & World Systems** | Fix `GlobalClockManager` pause ownership (Depot, Dialogue, Notebook, Keypads), `08:00` Bakery & `09:00` Cart Spill timed triggers, `TryAdvanceTo` Bench Skip, and `00:00` fog reset. | Opening any UI inside the Depot never starts street time; preventing the `09:00` cart spill cleanly suppresses the road blockade trigger. |
| **Elif · Map & Art** | Wire Figma art sheets into `Main.unity`, lay out the 3-way Bookshop fork (Road / Clock Steps / Print Arcade), Bakery Back-Alley gate, Fountain Lane cart spot, `[TBD location]` bike corner, and Canal Bridge sightline. | Players visually read wide roads, stairs, alley gate, cart choke-point, and parked bike corner without opening the map. |
| **Gabriele · Characters & Events** | Implement Bakery `08:00` burn/save, `09:00` Cart Spill states, Skater + Grandpa dialogue trees, Canal Bridge (`09:45 / 10:00–10:35 / 10:35+`), and Loop 2+ Foreknowledge Interrupt lines. | Returning Skate to Skater, talking to Grandpa, and interrupting Beppe on Loop 2 all flow cleanly without dead ends. |
| **Xiangyu · Movement, Transport & UI** | Fix diagonal normalization & arrow keys in `PlayerController`, fix `TabMenu` listener duplication, wire `NotebookTabPage` clues/pins, and implement Skate (auto-stash) vs. Bike (permission gate + park/retrieve) rules. | Loop 2 claims Skate at `07:00` and auto-stashes on stairs; Loop 3 unlocks Grandpa's Bike at `[TBD location]` and tracks it on minimap. |

**Suggested Dec 6 issue order:** Core stability first ([reset #4](https://github.com/erquit/LoopDelivery/issues/4), [Depot #13](https://github.com/erquit/LoopDelivery/issues/13), [pause #2](https://github.com/erquit/LoopDelivery/issues/2)), transport & locks ([locks #12](https://github.com/erquit/LoopDelivery/issues/12), [transport #7](https://github.com/erquit/LoopDelivery/issues/7)), schedules & bridge evidence ([schedules #17](https://github.com/erquit/LoopDelivery/issues/17), [events #19](https://github.com/erquit/LoopDelivery/issues/19), [evidence #14](https://github.com/erquit/LoopDelivery/issues/14)), and polish ([HUD #10](https://github.com/erquit/LoopDelivery/issues/10), [dialogue #16](https://github.com/erquit/LoopDelivery/issues/16), [ending conditions #15](https://github.com/erquit/LoopDelivery/issues/15)).

**Scope cut line if December 6 gets tight (3-day sprint reality check):**
1. **Must ship Dec 6:** District 1 streets, Morning Wave deliveries, **`08:00` Bakery burn/save**, **`09:00` Cart Spill prevention**, clean reset, Foreknowledge Interrupts, Print Arcade (`1842`), Canal Bridge (`10:00–10:35`) + Locker #0000, **Lost & Found Skateboard → Grandpa's Abandoned Bike (`[TBD location]`)**, and Bench Skip / Early Clock-Out (or tuned `5–6 min` prototype loop duration).
2. **Low-cost afternoon stretch (data-only reuse):** Add 2–3 Afternoon `ParcelDataSO` drops using existing buildings (`13:00–19:00`) + simple Night fog warning (`23:30`).
3. **Move to Beta (Jan 10):** Kiosk Twins perishable bar, Noon Parade crowd AI, Afternoon Drizzle, Dusk Photo, Cargo Fragile/Bulky mechanics, Watch Repair Shop countdown props, and disk JSON saves ([issue #22](https://github.com/erquit/LoopDelivery/issues/22)).

## 9. Ten-minute playtest protocol

Hand a fresh tester the Windows build with one prompt: **"Beppe has a shift for you, plus one mysterious parcel nobody can deliver. Play at least two mornings and see what you figure out."** Stay silent during Loop 1—do not hint at the `08:00` Bakery timer, `09:00` Cart Spill, the Lost & Found Skateboard clue, Grandpa's bike, or Canal Bridge.

Record four things per player:
1. Did they hit the `08:00` Bakery smoke and the `09:00` Cart Spill on Loop 1, and understand how to beat both next time?
2. Did they talk to the Skater and realize they could claim the Skateboard from Lost & Found at `07:00` on Morning 2?
3. Did they react positively to interrupting Beppe / returning the board / getting Grandpa's permission for the abandoned bike?
4. **Before they leave the Depot on Morning 2**, ask: *"What are you doing differently today, and why?"*

| What you observe | What to fix first |
|---|---|
| They reach the Bakery *before* `08:00` on Loop 1 on foot. | Tighten the burnout cutoff (e.g., `07:50`) or lengthen the Bakery path slightly so Loop 1 reliably creates the "missed by seconds" hook. |
| They ignore the `09:00` spilled cart or think it's just scenery. | Add a clear road-block visual + grumpy handler line: *"Should've chocked the wheel at 08:50—now nobody's getting a cart past here today!"* |
| They don't realize they can claim the Skateboard *before* returning it. | Have the Skater explicitly say *"Beppe's got it in the Depot Lost & Found—tell him it's mine and grab it for me whenever you're at the Depot!"* |
| They walk past `[TBD location]` on Loop 1 and feel annoyed the bike refuses to move. | Make the prompt funny and unmistakable (`"Grandpa's old bike? Better not take someone else's ride without asking"`), pointing curiosity straight toward Grandpa's delivery. |
| They get bored after `13:00` waiting for midnight. | Expose Bench `Pass Time`, tune the Dec 6 demo loop to `5–6 min`, or activate Afternoon Wave 2 drops. |

**Prototype validation goal (5 testers):** Aim for at least **4/5** completing a shift and discovering at least one preventable morning event unaided, and at least **3/5** stating an explicit Morning 2 plan (claiming the Skateboard or stopping the cart) before stepping outside.

## Design references and departures

- **From `GameDesignDocument.md` v0.1:** Oakhaven's 10-minute repeating day (`07:00–00:00`), 5 lighting/schedule phases, knowledge-gated 4-digit keypads (1-second auto-input once known), Walk / Skateboard (`1.3×`) / Bicycle (`1.6×`) tiers, Muddy Canal Path debuff, Parcel #0000 mystery hook, and District 1's cozy-surface / dark-mystery tone. *(Districts 2–4 are intentionally deferred out of this District 1 document.)*
- **From `Loop-Delivery-Prototype-GDD.md` v0.2:** District 1 manifest (Bakery thermometer, Bookshop maps, Town Hall date wheel), Beppe & Ivo, Print Arcade (`1842`), Canal Bridge (`10:00–10:35`), `Meridian House` fragment, paper travel timings, and Notebook/Minimap layout.
- **Adapted from external games:**
  - *The Sexy Brutale* & *Last Day of June*: Early morning interventions that keep streets open and alter the map (`08:00` Bakery rescue + `09:00` Market Cart Spill prevention).
  - *Outer Wilds* & *Minit*: Knowledge-only progression (claiming a lost skateboard by knowing its description, unlocking an abandoned bicycle via permission rather than stealing) and Rumor-Graph clue threads.
  - *The Legend of Zelda: Majora's Mask*: Timeline-driven town schedules and explicit Bench Waiting (`TryAdvanceTo`) so early arrivals never stall.
  - *Twelve Minutes* & *The Forgotten City*: Funny Loop 2+ Foreknowledge Dialogue Interrupts and evening schedule overlaps (Dusk Photo).
  - *Easy Delivery Co.*, *Death Stranding*, *A Short Hike* & *Pikmin*: Perishable/Fragile/Bulky afternoon cargo constraints, distinct Skateboard vs. Bicycle terrain roles, and District 1 route multitasking.
- **Open team decisions for December 6:**
  1. **Grandpa's Bicycle `[TBD location]`:** Pick a spot reachable in `~10–15 s` from the Depot/Bakery alley on Loop 3+ (e.g., Old Boathouse alcove or behind the Bakery Garden fence) so it feels rewarding to pick up once unlocked.
  2. **Demo loop duration:** Keep `10 minutes` with Wave 2 afternoon parcels + Bench Skip, or temporarily tune `GlobalClockManager.realLoopTimeInMinutes` to `5–6 minutes` for the Dec 6 peer evaluation build so testers naturally reach Dusk and Midnight.
  3. **Persistence scope:** Keep loop memory in `DontDestroyOnLoad` for Dec 6 stability and add disk JSON saves ([issue #22](https://github.com/erquit/LoopDelivery/issues/22)) right after submission.
