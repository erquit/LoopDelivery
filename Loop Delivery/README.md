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

- Open `Assets/_Game/Scenes/Main.unity` to play. It loads `PostOfficeInterior.unity` for the spawn and for each visit. Edit the room and Beppe in that scene. Keep `Main` first and the interior enabled in the build scene list.
- Tune the start hour, closing hour and real-time duration on **Global Clock Manager** in Main. **Morning Shift** uses that closing hour for the recap. The player retains Notebook clues across mornings and receives a fresh dispatch each morning.
- Edit the two plaza stalls under **Fountain Plaza Kiosks** in Main. **Kiosk Twins Quest** owns the swap, freshness and notebook reward. Each stall's **Kiosk Twin** component identifies which twin the player is talking to.
- **Bakery Incident** owns Rosa's fire deadline and alternate receipts. **Courier Memory** keeps the morning number, the fire warning, and Nico's board description on the persistent player. Day-specific equipment resets each morning.
- Press **Tab** to open the notebook. **Rewind morning** starts a fresh shift after confirmation and keeps your notes. From the second morning onward, choose **Listen** or **Predict** when speaking with an NPC.
- Edit each character's emoji badge in `Assets/_Game/Data/Dialogue/Speakers`, conversation lines in `Assets/_Game/Data/Dialogue/District01`, and the two map views' shared road and footpath data in `Assets/_Game/Data/Minimap/MainMap.asset`.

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
