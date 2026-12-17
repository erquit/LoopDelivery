# Scene Kit · How the Eight Concept Maps Were Made

All eight pixel-art concept pictures in [References/Scenes/](../References/Scenes/) are handcrafted 2D compositions built directly from the team's tilesets and free sprites—no AI image generation, no Unity scene changes, and no character sprites baked in. Each picture is defined by a human-editable JSON layout file and rendered sharply at 16 px tile scale using a lightweight Windows PowerShell script.

- **[Layouts/](Layouts/)** — Editable JSON recipes describing every layer of each scene from back to front.
- **[Sources.json](Sources.json)** — Maps 256 short sprite keys to their original PNG paths (for instance, search `3:Kiosk_Coffee_Cup` to locate the coffee stall).
- **[Render-Scenes.ps1](Render-Scenes.ps1)** — Reads `Sources.json` and the layout JSONs to render crisp nearest-neighbor PNGs in Windows PowerShell.
- **[References/Scenes/](../References/Scenes/)** — The eight finished flat PNGs (exteriors are `704 × 400 px`; interiors are `384 × 224 px`; one ground tile is `16 px`).

| District | Exterior Scene | Interior Scene |
|---|---|---|
| **1. Fountain Square** | [square.json](Layouts/square.json) | [office.json](Layouts/office.json) · Post office |
| **2. Canal Docks** | [quay.json](Layouts/quay.json) | [gino.json](Layouts/gino.json) · Gino's canal house |
| **3. Old Town** | [quarter.json](Layouts/quarter.json) | [atelier.json](Layouts/atelier.json) · Meridian House repair shop |
| **Clock Tower** *(Ending)* | [hill.json](Layouts/hill.json) · Tower garden | [workshop.json](Layouts/workshop.json) · Inside the tower |

---

## Try Tweaking a Layout Safely

Open Windows PowerShell inside `Scene_Kit` (assuming the licensed art packs are in their default sibling folders) and run:

```powershell
.\Render-Scenes.ps1 -Scene square
```

This writes a test image to `Preview\square.png` without touching the finished concept art. Want to nudge an object? Open [square.json](Layouts/square.json), find the **Coffee kiosk** layer, change `"offset": [0, 0]` to `"offset": [16, 0]`, save, and re-run the command to see it shift one tile right. You can also add `"hidden": true,` above a layer's `"items"` array to toggle that layer off.

**Quick JSON reference:**
- Origin `(0, 0)` is the top-left corner (`+x` moves right, `+y` moves down). A layer's `offset` shifts all of its items together.
- `sprite` draws a single image; `crop` sets `[left, top, width, height]` in the source PNG; optional `width`/`height` resizes it; `palette` remaps specific hex colors on the fly (that's how the red skateboard sprite became Nico's blue board).
- `tile` repeats a cropped region across a rectangle; `oval` fills curved plaza stone in 4 px strips; `mosaic` maps digit grids to 16 px water tiles; `fill` draws a solid rectangle (8-digit hex codes include alpha opacity in the last two digits).

---

## Previewing Changes Inside the Interactive Guide

To see your edited scene directly inside a test copy of `Field_Guide.html`, run:

```powershell
.\Render-Scenes.ps1 -Scene square -WithGuide
```

Open `Preview\Field_Guide.html`—it swaps in your updated Fountain Square while keeping the other seven scenes and the original guide untouched. Omit `-Scene` (`.\Render-Scenes.ps1 -WithGuide`) to rebuild all eight into the preview guide.

Other useful commands:

```powershell
.\Render-Scenes.ps1                  # Render all 8 scenes into Preview\
.\Render-Scenes.ps1 -Verify          # Re-render in memory and check SHA-256 hashes against References\Scenes\
.\Render-Scenes.ps1 -Scene square -Publish   # Overwrite References\Scenes\square.png (leaves HTML/PDF untouched)
```

---

## Source Art Locations

By default, `Render-Scenes.ps1` looks right next to `astra_persistent` for `Modern_Exteriors_16x16` and `moderninteriors-win`. If your copies live elsewhere on disk, pass their paths explicitly (keeping each pack's internal subfolders intact):

```powershell
.\Render-Scenes.ps1 -Scene office -Exteriors 'D:\Art\Modern_Exteriors_16x16' -Interiors 'D:\Art\moderninteriors-win'
```

The free `CC0`/`CC BY` PNGs live inside [Downloads/Visual/](../Downloads/Visual/). Keep the paid LimeZu sheets and rendered team previews internal, and preserve [Assets/Credits.md](../Assets/Credits.md).
