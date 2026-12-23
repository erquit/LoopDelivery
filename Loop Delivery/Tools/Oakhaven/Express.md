# Express courier

**REDRAW** marks the generated animation passes awaiting a hand pass. Search for
`l:REDRAW` in Unity or look for the amber labels along the right edge of
[`ExpressCourier.png`](../../Assets/_Game/Sprites/ExpressCourier.png).
The labels sit outside all sprite rectangles. [ExpressIdle.png](ExpressIdle.png)
holds the approved front and back designs.

![Walk, skate and bicycle loops in four directions](Express.gif)

## Replacing frames

Paint over the existing 36 × 36 cells and keep the PNG dimensions and its
`.meta` file. Each group runs down, right, up, left from top to bottom.
The first column holds the idle pose. Columns 2–9 play at 12 fps.

| Rows | Motion | Details to preserve |
| --- | --- | --- |
| 1–4 | Walk | Hold the foot line at the bottom of the cell. |
| 5–8 | Skate | Keep the forward foot planted. The last two frames repeat three extra times for the coast. |
| 9–12 | Bike | Keep the pedals opposite each other and the tires on the ground. |

The sheet imports at 20 pixels per unit to offset the player prefab's 1.25
scale. This matches the town cast at 16 pixels per world unit without
changing the collider. The rider and vehicle share one sprite.

Clear each amber label when that group is finished. Remove the Unity label
when all three are final. For a fresh prototype, run
`python Tools/Oakhaven/BuildExpress.py` from the Unity project with Pillow
installed. **This overwrites hand edits to the sheet.**

## Art sources

- The side deck adapts the basic 32 × 16 deck from
  [Animated Pixel Skateboard Decks/Wheels by sovietshnuckums](https://sovietshnuckums.itch.io/dex).
  The generator uses a blue and gold pixel pattern with animated wheels.
  The end view uses the project's `DistrictMorning/Nico Board Vertical.png`.
- The side bicycle uses the parked frame in `FigmaImports/Courier_SpriteSheet.png`
  and the green paint scheme from `BuildDetails.ps1`. The basket, end views,
  side courier and rider poses are generated for this sheet.
