# Editing Oakhaven

Start with the saved Unity scenes in `Assets/_Game/Scenes`. Play the complete game from **TitleScreen** or **Main**. Each street or room has one root with a **Town Zone** component. The extra objects in Main belong to the shared gameplay session.

If the depot appears on top of the street in Scene view, open **Main** on its own. Rooms and streets share coordinates. Play Mode hides any other open zones and reuses a room if it was already loaded.

## Move a building and keep its connections

1. Open a district in Edit Mode. Choose **Tools → Loop Delivery → Layout and travel**.
2. Search for a place or person, for example **Rosa**. Use **Frame** to find it in the Scene view.
3. Choose **Landmark** to move the site, or **Point** to move one interaction or arrival. Drag the handle in the Scene view. One tile is one Unity unit, with 16 pixels per unit. Use **1/16 tile** snapping for pixel placement or **1 tile** for blocks. Undo works with Ctrl+Z.
4. Save the scene. Click **Validate layout** and **Refresh map**. Both the HUD and M use this updated map.
5. Choose **Tools → Loop Delivery → Check all routes** to check every arrival and interaction against the courier's footprint. The report goes to `Screenshots/Verification/Layout.txt`.

You can also move **Landmarks → Site · Bakery** directly in the Hierarchy. Rosa, the oven window, wall collider and shadow move together. Trees and individual props own their shadows and footprints. Free-standing street furniture and potted plants stay where you placed them. Shift nearby items separately if you need more room.

## Paint or extend a street

Select **Street Grid → Ground** in an exterior. Use Unity's Tile Palette picker to sample an existing cell, then paint with the brush. The tile assets live in `Assets/_Game/Tiles/Oakhaven`. Decorative speckles, painted road lines and water glints use the separate **Street details** layer. Move or replace it when changing the shape of the road. Ground tiles are walkable. Edit walls using the Box Collider 2D handles on the corresponding **Footprint** children. **Boundaries** contains the edge and water walls. **Surfaces** contains triggers that select the wooden footstep sound.

For a new extent, adjust the **Town Zone → Bounds** rectangle, paint the new ground and move the edge colliders. Refresh the map to update its image, coordinates and projection. The camera reads the same rectangle.

## Doors and routes

- The orange handle is an exit. Its **Leads To** field is a Build Settings scene name. **Arrival** is the ID of the corresponding marker in that scene. Keep arrival mats a little away from the door and free of collision.
- Blue handles mark positions such as return mats. Green handles are local interactions. Change **Radius**, **Label** and **Verb** on the Town Point component. Story logic uses the stable **Id**. Renaming a GameObject does not rename its ID.
- **Show On Map** determines whether a stop is selectable. Visible stop IDs must be unique across the game. Keep exits on the map so cross-district routes can find the connecting door.
- The **Drawbridge** landmark includes its deck, crossing blocker, wooden surface, and two map approaches. If shifting the river, adjust the water boundaries and quays to match.
- Tune walking, board and bicycle speeds, story deadlines and fade duration in `Assets/_Game/Data/Oakhaven/Route.asset`. Minute values are measured from midnight.

## Source art and recovery

The `Tools/Oakhaven` scripts turn the local asset packs into sprite pieces and first-pass design manifests. The stored scenes are self-contained after import. A map refresh only reads the current scene and updates the minimap data and PNG. Running `TownBuilder.Import` explicitly replaces a whole scene from its starting manifest and would overwrite later placement edits. Keep that operation for a deliberate source-art rebuild.

To preview the source art on Windows, run `.\Tools\Oakhaven\World\BuildWorld.ps1 -District Main -Preview` from the Unity project folder. This writes the image and layout to `Library/Oakhaven` and leaves `Assets` untouched. Omit `-District Main` to preview all four exteriors. The script can use Unity Hub's bundled compiler when the .NET SDK is absent.
