# Loop Delivery · Oakhaven Full-Game Proposal

**Start here:** Open **[Field_Guide.html](Field_Guide.html)** in any web browser for the interactive visual guide, or grab **[Loop_Delivery_Team_Guide.pdf](output/pdf/Loop_Delivery_Team_Guide.pdf)** for a quick six-page summary built for phones.

Both files are completely self-contained and bundled together in **[output/Loop_Delivery_Team.zip](output/Loop_Delivery_Team.zip)** so they are easy to share inside the team. *(Please keep them internal: they contain full-story spoilers and concept art assembled from the team's licensed LimeZu tilesets.)*

---

## What is this folder?

Our existing prototype of *Loop Delivery* gives players a working Tuesday morning in Oakhaven's town square, stopping before mystery parcel **#0000** can be solved or delivered.

This folder specifies a complete, grounded **~20-minute game** across three separate exterior districts plus a dedicated Clock Tower ending scene (and four enterable interior scenes), using our licensed LimeZu packs, local vetted free assets, and free web assets if needed.

At **23:59**, you lift an undeliverable parcel (**#0000**) whose label is torn diagonally so only the top-left corner survives: a **sun over three waves** and the word **`… House`**. Midnight fog snaps you back to **07:00** on the same Tuesday, with your own sketch of that torn label already sitting in your notebook. Each district builds naturally toward one crisp final morning run:

| Place | What You Do | How It Moves `#0000` Forward |
|---|---|---|
| **1. Fountain Square** | Deliver 4 shift parcels, borrow Nico's skateboard, and carry coffee & gelato for the twins (no 60s timer). | The twins spot `#0000`'s sun mark and point you to cargo boxes down at **Canal Docks**. |
| **2. Canal Docks** | Deliver a fishing reel to retired postman **Gino**, run his thermos + photo favor across the timed drawbridge to **Simo**, and earn **Gino's bicycle**. | Simo's shipping clipboard links the mark to **`Meridian House · Old Town`**, and Gino hints it's in the return-address corner. |
| **3. Old Town** | Untangle a dead-simple **3-way box swap** (*Flower Seeds, Paint Cans, Clock Tools*) left by Monday's runaway temp courier. | Repairer **Vera** reveals **Meridian House *sent* `#0000`** to Arthur Finch—and gives you his **4-digit Clock Tower gate code**. |
| **Clock Tower** *(Ending)* | Pull off the **"Perfect Morning" Run** using Gino's bike, beating the drawbridge, unlocking the ivy gate, and arriving before `09:00`. | Hand `#0000` to Arthur Finch, flip the stabilizer switch inside the tower, and finally wake up on **Wednesday**. |

---

## Inside the Interactive Guide (`Field_Guide.html`)

Everything in the HTML guide works 100% offline—all eight pixel-art concept scenes, five audio mixes, custom fonts, and notebook sketches are embedded directly inside the file (only external creator links open online):

- **Districts:** Eight illustrated concept maps (four exteriors and four interiors). Click numbered pins for concise mechanic notes, switch between streets and rooms, zoom into details, and play each area's 9-second audio mix.
- **Notebook:** Simple visual breakdown of what resets every morning vs. what stays saved permanently, plus a quick Predict (`Enter`) preview and town schedule summary.
- **Assets:** Searchable catalog of **222 vetted resources** (125 already downloaded locally in this folder).
- **Saved assets:** Bookmarks assets locally in your browser with one-click Markdown export or copy-to-clipboard. *(Tip: Some browsers clear local storage for `file://` pages when closed—export before moving or sharing your list.)*

---

## Detailed Reference Files

- **[MASTER_GDD.md](MASTER_GDD.md)** — Complete ~20-minute design proposal: 4-loop pacing, torn-label chain, district walkthroughs, systems, and scope priorities.
- **[Writing.md](Writing.md)** — Draft script for every scene, including Predict shortcuts, alternate outcomes, and notebook entries.
- **[Idea_Checklist.md](Idea_Checklist.md)** — Printable summary of the nine team decisions with pros, trade-offs, and recommended priorities.
- **[Research/Creative_References.md](Research/Creative_References.md)** — Creative inspirations behind the mechanics, plus notes on how this proposal evolved from earlier drafts.
- **[Scene_Kit/README.md](Scene_Kit/README.md)** — How the eight pixel-art concept maps were assembled, including editable JSON layouts and a PowerShell renderer to tweak them. Finished art lives in [References/Scenes/](References/Scenes/) and audio mixes in [References/Audio/](References/Audio/).
- **Assets & licensing:** [Asset_Catalog.csv](Assets/Asset_Catalog.csv) · [Asset_Catalog.md](Assets/Asset_Catalog.md) · [Credits.md](Assets/Credits.md) · [Downloads/README.md](Downloads/README.md).

## Private Archive (Not Included in the Team Share ZIP)

- **[References/Selections.md](References/Selections.md)** tracks how earlier individual preferences mapped into earlier revisions.
- **[References/Later.md](References/Later.md)** explains 35 earlier "Later" ideas in plain language.
- **[References/Previous_research.zip](References/Previous_research.zip)** archives older research notes that predate the current structure.

---

*ASTRA design collection · December 2026 · Full-game implementation spec (concept art is decorative; district layouts are fleshed out in separate Unity scenes and timings tuned to match).*
