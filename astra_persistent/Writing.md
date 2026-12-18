# Loop Delivery · Script & Dialogue Draft

**Draft dialogue, Predict lines, and Notebook entries for the ~20-minute full game.**  
*Implementation script for `Loop Delivery`. Cast names: **Beppe**, **Rosa**, **Ivo**, **Marta**, **Nico**, **Teo**, **Ada**, **Gino** (retired postman), **Simo** (dockworker), **Vera** (repairer), **Elia** (gardener), **Marco** (house painter), **Arthur Finch** (watchmaker), and the South-Pier Fisherman.*

## How to read this script

- **Character voices:** Oakhaven should feel warm, observant, and gently witty—like a real neighborhood where everyone has a small routine and an affectionate blind spot. Introduce each character with their name and job when they first speak.
- **Scannable clues:** Keep **bold** reserved for the *single* detail worth remembering in a line (a deadline, a landmark, a code), so players can catch it at a glance.
- **How `Predict` works:** On later Tuesdays, pressing **`Enter`** replaces the familiar setup with a shorter **You · Predict** line. Any new reply or player choice still plays afterward, and **`E`** always lets you hear the full exchange.
- **Repeat-conversation awareness:** When the player speaks to any NPC a second (or subsequent) time within the same loop/state, that NPC must acknowledge that you have already spoken (e.g., a brief contextual follow-up, reminder, or post-delivery remark rather than replaying their first-time greeting).
- **Directions:** Italicized notes in `[brackets]` are implementation cues, not on-screen text.

---

## 1. At the Post Office

*Time pauses indoors so players can read and plan calmly. One casual throwaway line from Beppe explains why Monday's runaway temp left little mix-ups across town—no extra collectible notes needed.*

### Opening hook · Tuesday, 23:59
- **Action:** `E · Pick up #0000`
- **You (courier):** "Who were you meant for?"
- **Notebook:** A sun over three waves in the top-left corner. The last word is **House**.
- *[Fog rolls across the floorboards. Match-cut on your hand hovering over the exact same parcel—suddenly lit by 07:00 morning sun.]*

### First morning · Tuesday, 07:00
- **You (courier):** "Seven? Wait—I was just closing up."
- **Beppe (postmaster):** "First-day jitters, new kid? Take a breath. Monday's temp quit before dinner, so expect a few mix-ups out there."
- **Beppe (postmaster):** "Four parcels for the square—the valve's right on top, bakery on the left **before 07:30**. Oh, and if you head past the canal, there's a fishing reel for old Gino."
- **Notebook:** Rosa (baker) needs the shutoff valve **before 07:30**. Extra stop: fishing reel for **Gino** at Canal Docks.

### Any repeat Tuesday · 07:00
- **You (Predict):** "Four parcels. Valve on top. Bakery on the left."
- **Beppe (postmaster):** "Look at you—been practicing in the mirror? Here you go."

### Inspecting Parcel #0000 (the torn label)
*Notice that the surviving torn corner sits in the top-left—the exact same corner where ordinary parcels carry their sender's stamp.*

- **Parcel label:** `#0000 · … House · [A sun rising over three waves]`
- **You (courier):** "The whole name's ripped off. Just this sun mark in the corner."
- **Beppe (postmaster):** "Been sitting there since yesterday afternoon. Can't send it out until someone figures out whose it is."
- **Notebook:** Who uses a sun over three waves?

### Lost & Found · before meeting Nico
- **Beppe (postmaster):** "The blue skateboard? Monday's temp didn't even write a name on the tag. Bring me the owner's name and a description."
- **Notebook:** Someone out by the fountain might know whose skateboard this is.

### Lost & Found · once you know the description
- **You (courier):** "It's Nico's board. Blue deck, three scratches near the tail, and a crooked sun sticker."
- **Beppe (postmaster):** "That's the one. He left a note saying whoever works the shift can borrow it."
- **Choice:** `Borrow board` · `Leave it here`
- **Notebook** *[if borrowed]:* Borrowed Nico's board for today. Press **C** to ride or hop off.

### Clocking out after four square signatures
*When Beppe stamps your shift card, the four delivery sounds replay as a crisp two-second rhythm in the exact order you delivered them.*

- **Beppe (postmaster):** "Four out of four. Ready to call it a day?"
- **Choice:** `End shift (skip to midnight)` · `Stay out a little longer`

---

## 2. Fountain Square

### Rosa's Bakery · arriving before 07:30
- **Rosa (baker):** "If you're here for sourdough, you're early. If you've got my shutoff valve, you're a lifesaver."
- **You (courier):** "One shutoff valve, right on time."
- **Rosa (baker):** *[fits it in]* "There. Hear that?"
- **You (courier):** "I don't hear anything."
- **Rosa (baker):** "Exactly. First roll out of the oven is yours."
- **Notebook:** I got the valve to Rosa in time. She promised me the first warm roll.

### Rosa's Bakery · arriving after the fire (07:30 or later)
- **Rosa (baker):** "Everyone's out safe. Watch your shoes near the glass."
- **You (courier):** "I brought your valve."
- **Rosa (baker):** "Oh, love. Five minutes sooner and I could've shut the oven off in time. Pass me the pen—even a rough morning deserves a receipt."
- **Notebook:** Next time, get the shutoff valve to Rosa **before 07:30**.
- **You (Predict):** "Is everyone out? I've got the valve."
- **Rosa (baker)** *[after Predict]:* "All safe, love. Here—I'll sign right here."

### Rosa's Bakery · saving the oven on a later morning
- **Choice:** `Ask about the roll` · `Let it go`
- **You (courier):** "You wouldn't happen to have a warm roll set aside for me?"
- **Rosa (baker):** "Did I promise you one? Hmm—well, I like the sound of it. Take one."

### Ivo's Bookshop · street maps
- **Ivo (bookseller):** "Monday's guy hung my window map upside down. Only the pigeon outside noticed."
- **You (Predict):** "Fresh street maps. North goes at the top this time."
- **Ivo (bookseller)** *[after Predict]:* "Ha! You and that pigeon."

### Town Hall · Marta's date wheel
- **Marta (town clerk):** "Please, just tell me it's Wednesday."
- **You (courier):** "Tuesday."
- **Marta (town clerk):** "Wonderful. There go thirty-seven forms."
- **You (Predict):** "New date wheel. Thirty-seven forms stamped with the wrong day, right?"
- **Marta (town clerk)** *[after Predict]:* "Don't remind me—here, I'll sign right away."
- **Marta (town clerk)** *[talking again after delivery]:* "Back again? Still Tuesday, unfortunately—at least the new date wheel works."

### By the Fountain · Nico & his skateboard
- **Nico (skater):** "Hey—you didn't happen to see a blue skateboard at the post office? Three scratches near the tail."
- **You (courier):** "With a crooked sun sticker?"
- **Nico (skater):** "I put that sticker on straight! It just… migrated. Go ahead and ride it—I left a note at **Lost & Found**."
- **Notebook:** I can borrow Nico's blue skateboard from **Lost & Found**.

### Delivering Nico's bearings (and optional map favor)
- **Nico (skater):** "New bearings! Funny—I still had a whole skateboard attached when I ordered these."
- **You (Predict):** "Got your bearings. And I know exactly where your board is."
- **Nico (skater)** *[if you arrived riding it]:* "Beautiful. Now I can finally fix that squeaky wheel."
- **Nico (skater)** *[if you returned the board and already delivered Ivo's maps on an earlier Tuesday]:* "I'm skating past the bookshop anyway. Want me to drop off those maps for you?"
- **Choice:** `Hand over the maps` · `Keep them`
- **Nico (skater)** *[returning]:* "Got Ivo's signature. And a deeply judgmental stare from a pigeon."

### The Twins' Coffee & Gelato Exchange *(no 60-second timer, no foam-swan mechanic)*
- **Teo (barista):** "Mind running this hot coffee over to my sister Ada? Neither of us can leave our stall during the morning rush."
- **Ada (gelato seller):** "Oh, bless him—and bless you! Take this **lemon gelato** back to my brother. He always swears he doesn't want any."
- **Teo (barista):** "I told her I didn't want any. …Wait, did she give you a spoon?"
- **After both orders (whichever twin you finish with):** "Looking for that little sun mark in your notebook? I see it stamped on cargo boxes down at **Canal Docks**."
- **Talking to Teo or Ada again after finishing:** "Still checking out that sun mark? Try the cargo boxes down at **Canal Docks**—and thanks again for the run!"
- **Notebook:** Check the cargo boxes down at **Canal Docks** for `#0000`'s sun-and-waves mark.

---

## 3. Canal Docks

*A working canal split by a timed wooden drawbridge—home to retired postman Gino, his brother Simo at the freight dock, and a chatty fisherman on the south pier.*

### On the South Pier · the Canal Angler
- **Fisherman:** "Mind the bell, kid—the drawbridge lifts from **08:15 to 08:45** for the morning barge."
- **Fisherman:** "Usually the repair-shop lady from **Old Town** hurries over here every morning with a box. Today she looked frantic—said yesterday's courier mixed up her whole street."
- **Notebook:** Canal Docks drawbridge lifts **08:15–08:45**. Something got mixed up over in **Old Town**.

### Inside Gino's Canal House · delivering the fishing reel
- **You (courier):** "Package for Gino—looks like a new fishing reel."
- **Gino (retired postman):** "Hah! Right on time. I walked your exact route for thirty years before my knees gave out."
- **Gino (retired postman):** "Say, while you're heading across the bridge—my brother **Simo** works the freight dock on the far bank. He forgot his lunch thermos on my porch again."
- **Gino (retired postman):** "And take this old photo of us from the day the bridge opened. Flip it over—it's blank! Simo always scribbled something rude on the back of photos. Tell him to finish it."
- **Notebook:** Bring **Simo's thermos** and Gino's **bridge photo** across the Canal Docks bridge.

### Across the Bridge · Simo's Freight Dock
- **Simo (dockworker):** "My thermos! You're a lifesaver, kid. Wait—did Gino send that old bridge photo too? Give me that pen."
- **Written on the back:** `"Still late. Love, your little brother."`
- **Simo (dockworker):** "He'll know who it's from. Oh—you asking about that sun-and-waves mark on your torn parcel? Here, peek at my shipping clipboard."
- **Dock Shipping Clipboard:** `[Sun over three waves] — **Meridian House · Old Town**`
- **Notebook:** `#0000`'s sun mark belongs to **Meridian House** in **Old Town**.

### Back Inside Gino's House · earning the bicycle + postman's hint
- **Gino (retired postman):** "'Little brother.' The man is fifty-six."
- **Gino (retired postman):** "Look, I can't ride anymore, so I donated my old green-basket bike to the post office last week. Here—I'll write down the **lock combination**. Use it whenever you need speed."
- **Gino (retired postman):** *[glancing at your notebook sketch of `#0000`]* "Hold on—that sun mark sits in the top-left corner, right? Funny place for a destination, kid. Go ask **Meridian House** in **Old Town**—they'll set you straight."
- **Notebook:** I have the lock combination for **Gino's bicycle** outside the post office (`Space` to ride or park). Next stop: **Meridian House** in **Old Town**.

---

## 4. Old Town

*Quiet cobblestone lanes, flowerbeds, and craft workshops—where straightening out one dead-simple 3-box mix-up earns Vera's trust, reveals the twist, and unlocks the Clock Tower gate.*

### At Meridian House · Vera is fed up with Oakhaven Express
- **Vera (repairer):** "Another Oakhaven Express courier? Listen—yesterday's temp scrambled three deliveries right on this lane before he quit. I'm stuck with someone's **flower seeds**, and my **clock tools** are missing!"
- **Vera (repairer):** "Sort out this street's three boxes first so I know I can actually trust you—*then* I'll check my ledger for your torn parcel."
- **Notebook:** Fix Old Town's 3-box swap: **Vera** needs **Clock Tools**, **Elia** (gardener) needs **Flower Seeds**, **Marco** (painter) needs **Paint Cans**.

### Across the Lane · Elia (Gardener)
- **Elia (gardener):** "Oh, thank goodness! Yesterday's courier dropped off heavy **paint cans** instead of my **flower seeds**!"
- **Action:** `E · Swap for Flower Seeds`
- **Elia (gardener)** *[once given her Flower Seeds]:* "My marigolds! You're miles better than yesterday's fellow."

### Next Door · Marco (House Painter)
- **Marco (painter):** "Tell me you brought my **paint cans**—all I got yesterday was a heavy box of **clock tools**!"
- **Action:** `E · Swap for Paint Cans`
- **Marco (painter)** *[once given his Paint Cans]:* "Finally! Back to painting before the light goes."

### Back at Meridian House · THE TWIST + Locked Gate Code
- **You (courier):** "Your clock tools—and everyone else has the right box now. Mind checking this torn label?"
- **Vera (repairer):** "Okay, I take it back—you actually know what you're doing. Let's see… wait a second. That's our wrapping paper. We didn't order `#0000`—we **sent** it!"
- **Vera (repairer):** *[flips open Monday's outgoing book]* "Only one outgoing box left my counter Monday afternoon: a replacement **mainspring** for **Arthur Finch**, the watchmaker up at the **Clock Tower**."
- **Vera (repairer):** "He hates visitors, so the green ivy arch next door is locked behind a keypad. Here's his **4-digit gate code**—and hurry, he locks down the tower for his daily clock test at **09:00** sharp."
- **You (courier):** "So I was reading the return address the whole time."
- **Notebook:** Sent *by* Meridian House. Recipient: **Arthur Finch · Clock Tower** (deliver **before 09:00**). Saved **4-digit ivy gate code**!

### Claiming `#0000` Back at the Post Office
- **You (courier):** "Found the recipient—Arthur Finch at the Clock Tower. Meridian House checked Monday's outgoing book."
- **Beppe (postmaster):** "Clock Tower, eh? Give me a second to write his name on it. All yours, kid."
- **Notebook:** Carry `#0000` across Canal Docks (beat the **08:15** drawbridge on Gino's bike!), unlock Old Town's **ivy gate**, and reach the Clock Tower **before 09:00**.

---

## 5. Snappy Midnight Reset

*Keep resets quick and punchy—fog swallows the street at `23:59` and wakes you straight back at `07:00`.*

### 23:59 · fog rolls in
- **You (courier):** "I can't even see the end of the street… wait, I know this part."

### 07:00 · first repeat morning (dynamic wake-up line)
- **You (courier):** "Seven o'clock? That's my handwriting—and I haven't even stepped outside yet."
- *[After the bakery fire]* **You (courier):** "The valve! If I run straight to Rosa's first, I can stop the fire."
- *[After saving the bakery]* **You (courier):** "Wait—if Tuesday started over, does Rosa still owe me a roll?"
- *[If you know Arthur's address & gate code]* **You (courier):** "Meridian House sent it. Grab `#0000`, hop on Gino's bike, beat the drawbridge—and get to the Clock Tower before nine."

### Manual restart from the Notebook
- **Prompt:** `Restart Tuesday at 07:00? Your notes, sketches, and codes stay. Parcels and rides reset.`
- **Controls:** `Esc · Stay here` · `E · Restart Tuesday`

---

## 6. Clock Tower & Wednesday Morning

### Arriving at the Clock Tower at 09:00 or later
- **Porch Notice:** `Clock test in progress — Next collection: Wednesday.`
- **You (courier):** "Wednesday? There *hasn't been* a Wednesday."
- **Notebook:** Restart Tuesday at `07:00`, grab `#0000`, take **Gino's bike** to beat the **08:15** drawbridge, and arrive **before 09:00**.

### Delivering `#0000` before 09:00
- **Action:** `E · Deliver #0000 to Arthur Finch`
- **Arthur Finch (watchmaker):** "There you are! Thank goodness—come inside for just a second."

### Brief playable beat inside the tower (`workshop.png`)
- **Arthur Finch (watchmaker):** *[fits the spring into the central clock]* "This tiny mainspring is the only thing that keeps the tower clock from winding itself backwards at midnight."
- **You (courier):** "So *that's* what's been resetting Tuesday."
- **Arthur Finch (watchmaker):** "See that downward curve on the blue console? Flip the **stabilizer switch** for me—you earned it."
- **Action:** `E · Flip stabilizer switch`
- *[The blue graph levels out cleanly. The giant wall clock settles into a steady forward tick.]*
- **Signed receipt:** `Received · #0000 · Arthur Finch, watchmaker`

### Wednesday, 00:01 *(match-cut to the opening shot)*
*A quiet heartbeat where the rewind sound used to play—no fog—then the first bright chord of Wednesday enters.*

- **You (courier):** "Wednesday. It's actually Wednesday."

### Wednesday, 07:00 · inside the post office
- **You (Predict):** "Four parcels. The valve's on top."
- **Beppe (postmaster)** *[after Predict]:* "Five, partner. This one's for you."
- **Beppe (postmaster)** *[if you press E instead]:* "Four for the town—and one for you, partner."
- *[Your four-delivery rhythm plays, resolving on a brand-new fifth chord.]*
- **Inside the envelope (Staff Pass):** `Oakhaven Express · **Day Two**`

### Epilogue · One last stroll through Oakhaven
- *[If you saved Rosa's bakery on your final Tuesday]* Warm rolls are waiting on the post office counter.
- *[If you helped both twins]* Teo and Ada are sharing a break together at one stall—two cups, one counter.
- *[If you helped Gino & Simo]* Both brothers are leaning on the Canal Docks bridge railing together off-shift.
- *[Outside the bookshop & Old Town]* Ivo's window map is finally upright (the pigeon tilts its head sideways), and bright flowers bloom outside Elia's gate.
- **Final choice:** `Roll credits` · `Sit by the fountain a moment`

---

[Back to the Master Design Proposal](MASTER_GDD.md) · [Open the Interactive Field Guide](Field_Guide.html#walks)
