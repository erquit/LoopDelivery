# Asset Shortlist & Guide

[Browse & filter in Field_Guide.html](../Field_Guide.html#catalog) · [Full spreadsheet (CSV)](Asset_Catalog.csv) · [Credits for concept art & audio](Credits.md)

This collection catalogs **222 vetted resources** (125 with local reference copies already downloaded in this folder): 31 environment packs (including the skateboard sprite), 10 character sources, 9 UI kits, 7 fonts, 19 VFX/shader options, 31 music tracks, 97 sound effects, and 18 tools.

Treat this list as a curated menu to compare—just because an asset appears in the catalog doesn't mean it has been imported into the Unity project.

---

## Where to Start (The Highest-Value Picks)

If you want to build the look and feel of the concept scenes quickly without spending anything extra (**€0 budget**), start here:

| Visual or Audio Need | Recommended Picks | Where to Look |
|---|---|---|
| **Consistent town foundation** | **EN01** *Modern Exteriors* & **EN02** *Modern Interiors* | Already owned by the team. Built on a 16 px ground grid; [Scene_Kit/README.md](../Scene_Kit/README.md) maps exact source sheets and pixel offsets. |
| **Readable Fountain Square landmarks** | Coffee-cup & gelato kiosks, post office, bread loaf, blue skateboard | Search `3:Kiosk_Coffee_Cup`, `22:Building_1`, `EN25`, and `EN31` in [Sources.json](../Scene_Kit/Sources.json). |
| **Lively canal water** | **EN05** ripples, floating branch & drifting tire | [Downloads/Visual/EN05/](../Downloads/Visual/EN05/). Keep animated water details clear of the crate stencil so text stays readable. |
| **Warm Old Town & repair shop** | Striped awning, ivy arch, laundry lines, order book & tools | [quarter.json](../Scene_Kit/Layouts/quarter.json) and [atelier.json](../Scene_Kit/Layouts/atelier.json) use the team's owned packs. |
| **Clock Tower finale vista** | Brick clock tower, **EN03** observatory dome, **EN04** clockwork parts, **EN18–19** parallax skies | Anchor on `13:Clock_Tower_2` in the center with the green dome tucked to the left ([hill.png](../References/Scenes/hill.png)). |
| **Crisp, legible Notebook UI** | **FT01** *Atkinson Hyperlegible* (body) & **FT02** *Jersey 10* (display headings) | [Downloads/README.md#fonts](../Downloads/README.md#fonts) |
| **District mood & tactile SFX** | **MU01, MU08, MU04, MU03** plus short CC0 sound effects | Listen to the [five 9-second audio mixes](Credits.md#five-short-audio-mixes). |

**Total extra spend: €0.** The single biggest visual upgrade comes simply from making fuller use of the LimeZu packs the team already owns. *(If you ever want a separate, 100% free greybox/prototype set, Kenney's `EN14–EN16` packs work cleanly at a consistent scale, though with a different art style.)*

---

## How to Read the Catalog

Every entry in [Asset_Catalog.csv](Asset_Catalog.csv) lists the creator and attribution rule, price when checked, license, source and preview URLs, local path (if downloaded), and any open licensing notes:
- Filter by **CC0** when you want zero-friction public-domain reuse.
- Check the **Status** column before adopting an item: anything marked **Hold** should stay out of the build until its license or compatibility question is resolved.
- Remember that a **tool's** license can differ from the license on files exported by that tool.

[Visual asset notes](../Downloads/Visual/README.md) · [Audio recordings](../Downloads/Audio/README.md) · [UI, fonts & VFX](../Downloads/README.md)
