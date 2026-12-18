# Loop Delivery · Map-building & implementation handoff

Turn the eight pixel-art concept scenes in `astra_persistent` into playable Unity maps for *Loop Delivery*, our top-down courier mystery in Oakhaven. Treat the concept images as decorative visual references (everything was compressed to fit in a single frame)—flesh out each district to roughly the scale of (or slightly smaller than) the existing District 1 (~71 × 58 tiles) with the same level of visual candy, while giving landmarks logical spacing (for example, the bakery should not sit right next to the post office).

Modify the Unity project directly (`LoopDelivery/Loop Delivery/`, starting from `Main` and adding separate scenes for each district and interior). Use the existing game scene as a **reference only**—reuse and extend the `_Game` scripts with clean, well-documented, easily modifiable code. Unity CLI skills may be used to inspect, build, and verify scenes.

## Look at the actual pictures first

The project root is `LoopDelivery/` and the Unity project is `LoopDelivery/Loop Delivery/`. These references live under `LoopDelivery/astra_persistent/`.

1. Open the concept PNGs in `References/Scenes/` (`square`, `office`, `quay`, `gino`, `quarter`, `atelier`, `hill`, `workshop`). Each PNG has a matching JSON layout in `Scene_Kit/Layouts/`. Read the layers from back to front.
2. Read `Scene_Kit/README.md`. Use `Scene_Kit/Sources.json` to trace sprites, crops and animation frames to their original sheets. For example, the coffee kiosk is `3:Kiosk_Coffee_Cup`. From `Scene_Kit`, run `.\Render-Scenes.ps1 -Verify` to check the original pictures in memory.
3. Use `MASTER_GDD.md`, `Field_Guide.html#walks`, `Idea_Checklist.md` and `Writing.md` for context. The guide’s numbered pins are reading aids. Leave them out of the map.

Prioritize existing local assets first: `asset_packs/` (LimeZu `modernexteriors-win/`, `moderninteriors-win/`, `Modern_Exteriors_RPG_Maker_MV/`), `astra_persistent/Downloads/`, and existing `_Game` assets. Create NPCs using the LimeZu Character Generator in `asset_packs/moderninteriors-win/2_Characters/Character_Generator`. Additional free-to-use web assets (commercial or non-commercial) may be used only when local assets are insufficient; log any new external assets in `Assets/Credits.md`.

## What each place should feel like

| Picture pair | Keep these landmarks and actions |
|---|---|
| `square` + `office` | Fleshed-out town square with the post office, bakery, bookshop, Town Hall, fountain plaza, Teo's coffee kiosk, and Ada's gelato stall spaced logically across the district (not crammed side-by-side as in the single-frame concept; e.g., give the bakery real travel distance from the post office). Keep Nico (skater) beside the fountain and clear skating paths around it. Inside the post office, keep Beppe (postmaster) behind the desk, #0000 on the left, Lost & Found / blue skateboard on the right, and the exit on the south mat. |
| `quay` + `gino` | Put the home of Gino (retired postman) on the west bank with an enterable interior scene. Give Simo (dockworker) a crane and freight yard on the east bank, plus the south-pier fisherman. Keep the marked crate/clipboard visible on the freight dock. Implement the timed drawbridge (`08:15–08:45`). |
| `quarter` + `atelier` | Give the Old Quarter shady cobbles, laundry, flowerbeds, and craft workshops. Place Elia (gardener), Marco (house painter), and Vera's repair shop (Meridian House, with an enterable interior scene and a sun-over-three-waves sign above its striped awning) along a lively, fleshed-out lane. Place the locked green ivy keypad archway leading toward the Clock Tower hill scene. |
| `hill` + `workshop` | Separate ending scene beyond the locked ivy arch. The Clock Tower is separate from Meridian House. Centre the brick tower, put the green observatory dome to one side, and include the enterable interior workshop scene (`workshop`) where Arthur installs the mainspring and the player flips the stabilizer console switch. |

## Fit the pictures to the game

Use the PNGs as visual targets for density and "visual candy", not literal tile-for-tile copies. Rebuild the ground, markings, buildings, props and foreground in separate layers. Keep the 16 px grid, crisp edges, visible roofs and short shadows. Preserve full sprites where the picture cuts off a roof. Give buildings solid bases, allow the courier to pass behind tall objects, and place interaction points on the pavement where the courier stands.

Build **separate Unity scenes per district** (Fountain Square in `Main.unity`, Canal Docks, Old Town, Clock Tower Hill) with logical street/gate transitions between them, plus **4 enterable interior scenes** (`PostOfficeInterior.unity`, Gino's Canal House, Meridian House Atelier, Clock Tower Workshop). Target a per-district exterior scale roughly similar to or slightly smaller than the existing District 1 (~71 × 58 tiles), and tune player movement speeds (walk, skateboard, bike) so the intended timed beats (`07:30` bakery fire, `08:15–08:45` drawbridge, `09:00` Clock Tower) and ~20-minute 4-loop pacing hold cleanly.

JSON coordinates in `Scene_Kit/Layouts/` start at the top left and can be used as a sprite-key reference when looking up LimeZu tiles. Check `Loop Delivery/README.md` and `Loop Delivery/Assets/_Game/` to understand existing scene wiring (`Main.unity`, `PostOfficeInterior.unity`, `TitleScreen.unity`, `Data/Minimap/MainMap.asset`). Regenerate and align the minimap / world map artwork and data for all districts, with a clearer selected destination highlight, an explicit courier (delivery guy) icon, and a directional indicator arrow pointing to the locked/selected destination.

## Verification checklist

Verify each district and interior scene in Unity: clear doors, spawn and return points, solid collision footprints, navigable skating/biking paths, NPC positions and interaction zones, clean scene transitions (with no accidental exit triggers while talking to NPCs), regenerated minimap alignment, and end-to-end pacing across all 4 loops through Wednesday.
