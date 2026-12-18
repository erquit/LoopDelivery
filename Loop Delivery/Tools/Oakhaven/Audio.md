# Oakhaven sound and timing

Play **TitleScreen** or **Main**. The first clock is at 23:59. Look at the torn label with E to trigger the rewind. The clock starts on leaving the post office. Dialogue, interiors, the folded map, the notebook and pause all stop the delivery clock.

## Tune the route

Open [Route.asset](../../Assets/_Game/Data/Oakhaven/Route.asset) in the Inspector before entering Play Mode. One street tile is one Unity unit.

| Setting | Shipped value | Role |
| --- | ---: | --- |
| Walk | 2.85 | Tiles per real second |
| Skate | 4.00 | Blue board, toggled with C |
| Cycle | 5.25 | Green bicycle, toggled with Space |
| Game Minutes Per Second | 1.14 | One real minute outdoors advances the clock by 68.4 game minutes |
| Start | 420 | 07:00 |
| Fire | 450 | The oven is safe if Rosa gets the valve before 07:30 |
| Bridge Up, Bridge Down | 495, 525 | Crossing closes at 08:15 and reopens at 08:45 |
| Tower Cutoff | 540 | Arthur accepts the parcel through 08:59 |
| Wait Minutes | 30 | Tab, W, then E to confirm |
| Fade Seconds | 0.16 | Duration of each side of a normal scene transition |

The same asset holds the gate and bicycle combinations and the timings of the rewind, midnight and sunrise. Keep the time fields in minutes since midnight. Conversation tokens such as `{up}` and `{cutoff}` read those same values. See [Conversations](Conversations.md).

After moving a shop, arrival or door, follow [Layout](Layout.md) first. Use **Tools → Loop Delivery → Measure route times** on saved scenes. [Pacing.txt](../../Screenshots/Verification/Pacing.txt) estimates the travel budget using collision geometry. It excludes cornering, dismounts, route finding and interaction time.

Compare [the final morning on foot](../../Screenshots/Verification/Foot.txt) with [the four-Tuesday route](../../Screenshots/Verification/Playthrough.txt). The walk from the depot reached the tower at 08:45. With the current clock rate, those 15 spare game minutes give the player about 13 real seconds to recover from wrong turns. The bike allows a detour via Rosa. See [the Play Mode report](../../Screenshots/Verification/Phase4.md) for the measured splits and how to repeat the run.

## Change a sound

The [Soundtrack asset](../../Assets/_Game/Data/Oakhaven/Soundtrack.asset) is assigned to **Street Audio** on the shared courier session. All changes to the asset persist, including Inspector edits made in Play Mode.

- **Recordings** contains the playable clips for each cue. Change a clip, gain or pitch range in place. Keep each cue ID unique and give it at least one clip. Stone and wood step through their own recordings. Keep pitch spread at zero for parcel sounds so their signatures stay recognizable.
- **Districts** maps each scene to a music loop, room tone and local detail. A named point anchors the detail. Moving the point also moves the sound. Range uses street tiles. Interiors share their exterior's music at a lower level. Changing districts crossfades between two sources on the existing `MusicPlayer`.
- **Movement** controls steps and rides. The courier accumulates actual distance toward **Tiles Per Step**. Walking into a wall, entering a menu, using the board or riding the bicycle stops footfalls. Interior floors are wood. In the docks, move or resize the boardwalk triggers under **Surfaces** and keep them in **Town Zone → Boardwalks**.
- **Music**, **Atmosphere**, **Movement**, **Action** and **Signatures** are linear group levels before the existing master volume. **Reading Level** and **Paused Level** lower the background while a panel is open. The game uses one listener and the existing Settings volume.
- **Beat Seconds** gives the offsets of Beppe's four sounds in the order earned on the last fully signed shift. A player who solves the address early can finish without a full signature card. That route uses the dispatch order. **Resolution Seconds** sets the fifth sound and the pass opening together. Keep the four values ascending and leave space for the final hit to ring. These offsets are real seconds on the Unity audio clock.

### Material

The four tracks are Fupi's *Loop Town*, MintoDog's *Strange Factory*, jestar's *A Simple Trifle* and Chris Murphy's *Quantum Stone*. Local source notes and credits are in [Downloads/Audio](../../../astra_persistent/Downloads/Audio/README.md) and [Credits](../../../astra_persistent/Assets/Credits.md). The reference performance supplies the isolated valve, maps, stamp and bearings sounds. [BuildAudio.py](BuildAudio.py) uses the local archive, NumPy and SciPy to reproduce these and the original effects, including the Wednesday D6/9 chord. It is an optional authoring tool. Unity reads the imported assets directly.

The new recordings use **Decompress On Load**, including music. This favors playback responsiveness at the cost of startup memory. Keep the project’s audio settings and master slider intact when auditioning. The short WAVs in [Phase4](../../Screenshots/Phase4/) are mono copies of the game listener's mix for review. The in-game sound retains stereo positioning.
