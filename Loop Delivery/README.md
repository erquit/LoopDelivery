# Instruction on how to work inside the project

Here are some things to keep note while working on the project:

## _Game Folder

This is the folder where the main game sits, so please update it carefully so that we don't have many conflicts.

## _Sandbox Folder

This is the folder where each one of us gets to have their own playtest environment, where we cannot conflict with each other (considering that you will only work and try stuff inside your own folder)

## Moving a mechanic from sandbox into the game

1. Build and test the mechanic in your sandbox.
2. When it works, move its scripts and prefabs from _Sandbox/You/ into _Game/.
3. Open a pull request, and have someone else look at it.
4. Put the mechanic into the scenes, one person per scene at a time.

## District 1 morning

- Start from `Assets/_Game/Scenes/TitleScreen.unity` or open `Main.unity` directly for iteration. Main loads `PostOfficeInterior.unity` for the spawn and every visit. Edit the room and Beppe there. Keep TitleScreen first, with Main and the interior enabled in the build scene list.
- The delivery window runs from **07:00 to 11:00** with four minutes of unpaused street time. An unfinished route ends with a recap. After signing all four deliveries, report back to Beppe to fast-forward to **23:00** and meet the stranger outside. A finished route can still be signed off after the morning clock stops at 11:00. Notebook clues carry into the next loop.
- Edit the two plaza stalls under **Fountain Plaza Kiosks** in Main. **Kiosk Twins Quest** owns the swap, freshness and notebook reward. Each stall's **Kiosk Twin** component identifies which twin the player is talking to.
- **Bakery Incident** owns Rosa's fire deadline and alternate receipts. **Courier Memory** keeps the morning number, the fire warning, and Nico's board description on the persistent player. Day-specific equipment resets each morning.
- Press **E** to interact or continue dialogue and **Esc** to cancel dialogue. **Enter** selects the extra dialogue option when shown. Predict is available for exchanges you heard and advanced through on an earlier morning. Press **Tab** for the notebook. **Rewind morning** starts a fresh shift after confirmation and keeps your notes.
- Press **Space** to mount or dismount. If you have both rides, Space toggles the one you picked up most recently. Each rewind returns the board to Lost & Found and the bike to its pickup spot.
- Edit each character's emoji badge in `Assets/_Game/Data/Dialogue/Speakers` and conversation lines in `Assets/_Game/Data/Dialogue/District01`. The HUD and expanded map share `Assets/_Game/Sprites/UI/District1Minimap.png`. Keep the artwork aligned with the world bounds in `Assets/_Game/Data/Minimap/MainMap.asset`, which also provides the fallback schematic.

The morning builds toward two discoveries. Talk to Nico by the fountain, then borrow his skateboard from Lost & Found as soon as you know how to identify it. Match Parcel #0000's torn label with Simo's evidence at the canal from **10:00 to 10:35**. The twins' fresh-order exchange provides a hint about the canal appointment. Rosa's replacement shutoff valve can prevent the fire on a later run. On the first morning, Rosa accepts the parcel after the fire.

### Remaining morning work

- Playtest the walk and skateboard routes with first-time players. Measure whether players can find the post office exit, learn about the board, and reach Rosa in time on a replay. Tune the fire deadline and approach zones from those results.
- Test if players can locate Simo and piece together the address from the notebook without a walkthrough. The #0000 thread ends with the Meridian House reveal.

### Visual direction

Use the handheld-era RPGs as a reference for framing and town readability. Keep the existing 16-pixel tile grid and keep sprites crisp at integer scaling. Use a consistent down-and-forward view for original Oakhaven buildings, with visible roofs, clear doorways, compact shadows, and accents that distinguish landmarks. Give each door a clear approach and a short fade into a single-room interior. Use roofs, awnings, and props for depth while keeping the player visible near walls.

Dialogue badges use [Twemoji v15.1.0 graphics](https://github.com/jdecked/twemoji/tree/v15.1.0) by Twitter, Inc. and other contributors under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). The original emoji graphics were arranged into character badges.

## Archived AI-generated picture assets

The following archived dialogue portraits were generated with OpenAI ImageGen and prepared as PNG sprites. The game now uses Twemoji badges.

- [Beppe, postmaster](Assets/_Game/Sprites/Portraits/Beppe.png)
- [Rosa, baker](Assets/_Game/Sprites/Portraits/Rosa.png)
- [Ivo, bookseller](Assets/_Game/Sprites/Portraits/Ivo.png)
- [Marta, Town Hall clerk](Assets/_Game/Sprites/Portraits/Marta.png)
- [Nico, skater](Assets/_Game/Sprites/Portraits/Nico.png)
- [Ada, gelato kiosk](Assets/_Game/Sprites/Portraits/Ada.png)
- [Teo, espresso kiosk](Assets/_Game/Sprites/Portraits/Teo.png)
- [Elia, resident](Assets/_Game/Sprites/Portraits/Elia.png)
- [Simo, canal worker](Assets/_Game/Sprites/Portraits/Simo.png)
- [Courier, player character](Assets/_Game/Sprites/Portraits/Courier.png)

This list records confirmed provenance. Older sandbox artwork with undocumented origins still needs a provenance check.
