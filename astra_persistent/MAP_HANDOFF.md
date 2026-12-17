# Loop Delivery · Map-building handoff

Help me turn eight pixel-art pictures into editable maps for *Loop Delivery*, our top-down courier mystery in Oakhaven. Start with **Fountain Square and the post office**. I want to recognise the square as soon as I step outside and skate around the fountain without catching on a bench.

Write in plain English. Save your first pass in `astra_persistent/Map_Drafts/`. Leave the originals and Unity project untouched. Do not use Unity CLI. If I later ask for Unity implementation, follow the project’s sandbox workflow and preserve existing gameplay and local changes.

## Look at the actual pictures first

The project root is `C:\Users\minef\Downloads\loop`. The Unity project is `Loop Delivery/`. These references live under `astra_persistent/`.

1. Open `square.png` and `office.png` in `References/Scenes/`. Each PNG has a matching JSON layout in `Scene_Kit/Layouts/`. Read the layers from back to front.
2. Read `Scene_Kit/README.md`. Use `Scene_Kit/Sources.json` to trace sprites, crops and animation frames to their original sheets. For example, the coffee kiosk is `3:Kiosk_Coffee_Cup`. From `Scene_Kit`, run `.\Render-Scenes.ps1 -Verify` to check the original pictures in memory.
3. Use `MASTER_GDD.md` sections 4–6, `Field_Guide.html#walks` and `Writing.md` for context. The guide’s numbered pins are reading aids. Leave them out of the map.

The team owns `Modern_Exteriors_16x16/` and `moderninteriors-win/` beside `astra_persistent/`. Free extras live in `astra_persistent/Downloads/Visual/`. Keep art private, retain `Assets/Credits.md` and spend €0.

If you lack workspace access, ask for the two starting PNGs, their JSON layouts and the relevant design notes. You can plan the layout from those without the paid sheets.

## What each place should feel like

| Picture pair | Keep these landmarks and actions |
|---|---|
| `square` + `office` | On the north side, place the bakery left, post office centre and bookshop right. Face the door towards the fountain. Teo (barista) serves coffee in the west. Ada (gelato seller) serves gelato in the east. Give the twins a smooth crossing and a visibly bumpier alternative. Keep Nico (skater) beside the fountain and the south crossings clear. Inside, keep Beppe (postmaster) behind the desk, #0000 on the left, the blue board on the right and the exit on the south mat. |
| `quay` + `gino` | Put the home of Gino (retired postman) on the west bank. Give Simo (dockworker) a crane and freight yard on the east. Keep the marked crate visible from shore. Leave space for a turning bridge. A fixed crossing with a short pier works while that decision is open. |
| `quarter` + `atelier` | Give the Old Quarter shady cobbles and laundry. Put Elia (neighbour) across from Vera (repairer). Her shop, Meridian House, sent #0000. Show a sun over three waves above its striped awning. Let players find it before seeing the barge. Put the green arch beside it. |
| `hill` + `workshop` | Beyond the arch is the **ending only**. The Clock Tower is separate from Meridian House. Centre the brick tower, put the dome to one side and align the basket, window and brass strip. The workshop is a brief cutaway. There are three full districts. |

## Fit the pictures to the game

Use the PNGs as visual targets. Rebuild the ground, markings, buildings, props and foreground in separate layers. Keep the 16 px grid, crisp edges, visible roofs and short shadows. Preserve full sprites where the picture cuts off a roof. Give buildings solid bases, allow the courier to pass behind tall objects, and place interaction points on the pavement where the courier stands.

The exterior pictures show **44 × 25 tiles** and rooms **24 × 14**. The existing district spans **71 × 58**. As a first draft, place the square’s lower-left corner at district cell **(12, 21)**. The south road then lines up with row 23, but the right crossing covers columns 42–45 beside the T-junction at **(46, 23)**. Check the turning lane, painted lines and crossings. Keep Town Hall, the canal, bike rack and streets beyond the frame accessible.

JSON coordinates start at the top left. For a sprite at pixel `(x, y)`, include its layer offset and use its drawn width and height. Its bottom centre in local tiles is `((x + width/2)/16, (canvasHeight - y - height)/16)`. The fountain’s 64 × 80 frame at (320, 146) gives **(22, 10.875)**. This is an art anchor. Choose the collision footprint and interaction tile separately.

Read `Loop Delivery/README.md`. Under `Loop Delivery/Assets/_Game/`, check `Data/World/District1Layout.txt`, `Scripts/Editor/District1MapBuilder.cs`, `Prefabs/World/District1.prefab`, `Scenes/Main.unity` and `Scenes/PostOfficeInterior.unity`. The builder can overwrite prefab edits. Grid cells start at the bottom left, the world origin is currently (-35, -29), and markers sit at cell centres. Keep `Data/Minimap/MainMap.asset` and `Sprites/UI/District1Minimap.png` aligned with any approved street changes.

## First thing to show me

Make one annotated, tile-scale plan per space. Mark doors, spawn and return points, solid areas, clear paths, NPC positions and interaction tiles. Include the view from the office exit and a short table of sprite keys and proposed grid positions. Flag new additions and conflicts with existing buildings or triggers.

Check that the bakery is visible, the twins are reachable from both sides, the courier can circle the fountain on wheels, and talking to Beppe cannot accidentally trigger the exit. Check the post office round trip and minimap alignment. Tell me what you verified from the layout and what still needs a playthrough. Keep new quests, character art and changes to the clock out of this map pass.
