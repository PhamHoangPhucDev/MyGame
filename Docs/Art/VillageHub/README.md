# GAME01 Village Hub art pack (concept)

Art direction for the village hub environment. This pack does not cover UI, logos or splash art. The sheets are concept and spec only. They were drawn at native PPU 16 so the sprites can be cut and cleaned up for Unity, but no Unity file was touched.

## Files

| File | What it is |
|---|---|
| `VH_00_Hub_Native_1x.png` | The full hub layout at 1:1 game pixels (480x320 = 30x20 tiles). Use it to trace in a Tilemap. |
| `VH_01_Layout_Concept.png` | Hub layout at 3x, with walk bounds, area badges 1–10, the spawn point and layout rules. |
| `VH_02_Asset_Groups.png` | The 12 asset families at 4x, each with the locked R2C Aren sprite for scale. |
| `VH_03_Colour_Material.png` | Material ramps with hex values, one colour per zone or service, 6x material samples, a greyscale value check and pixel rules. |
| `VH_04_Framing_9x16.png` | Portrait framing: arrival, shop side, smith side and gate row, with the mobile HUD overlaid. |
| `VH_05_Framing_16x9.png` | Landscape framing: arrival and gate row, with the desktop HUD overlaid. |
| `VH_06_Prop_List.md` / `.csv` | 67 sprites grouped by zone, with pixel size, pivot, hub anchor, collider, priority and `VillageArtSet` slot. |
| `tools/` | Node scripts that drew everything. Run `node sheets.js` and `node props.js` from `tools/` to rebuild. They have no npm dependencies. |

## Sources it matches

- Ground: `Assets/Art/Tiles/GrassSoft*.png` and `DirtM0.png`, reused as they are.
- Trees: `Assets/Art/GoblinCampPhase4/Tree_Forest_C.png` and `_Compact.png`, reused at their current `VillageHubDress` positions.
- Prop palette: wood, outline and stone come from `Assets/Art/Environment/Crate.png`, `Barrel.png` and `Rock.png`. The outline is `#2A2028`.
- Scale: frame 0 of `Docs/ReferenceRebuild/R2/R2C_OriginalHero/idle/Aren_IdleDown_v1.png`. The hero is about 14x21 px, which is 1.3 tiles tall.
- Layout: `WorldCatalog.Hub` bounds (x -8..8, y -7..8, hub-local), service spots from `VillageHubDress.cs` and gate spots from `WorldNavigator.cs`.

## Area identities

Each stop gets one hue, one emblem and one silhouette that reads from either camera.

| # | Area | Silhouette | Hue + emblem |
|---|---|---|---|
| 1 | Entrance | Thatched arch with a hanging plank and lanterns | Village green, leaf |
| 2 | Central plaza | Cobble octagon with a red-roof well | Stone grey |
| 3 | Warden + quest post | Iron-bound dungeon board with twin braziers. Lark has a thatched quest board and a blue banner | Amber shield. Blue scroll |
| 4 | Shop stall | Red and cream striped awning | Red, gold coin |
| 5 | Blacksmith | Stone forge with a glowing mouth and chimney smoke | Iron and ember, anvil |
| 6 | Storage | Thatched plank warehouse with open doors | Wood and straw, crate |
| 7 | Travel / map | Parchment map board and a rune waystone | Sky blue, compass |
| 8 | Training gate | Arch, with a sand yard and dummy behind it | Crimson, sword |
| 9 | Resource gate | Arch, with stone ground and an ore cart behind it | Teal, pickaxe |
| 10 | Farm gate | Arch, with tilled rows and a scarecrow behind it | Gold, wheat |
| – | Boss gate (locked) | Boarded and chained arch | Purple, skull |

## Findings for the Unity rollout (for Cursor)

1. **The camera barely moves in landscape.** `CameraFollow.ClampToBounds` centres the camera whenever the bounds are smaller than the view. The hub is 16x15 tiles and a landscape view is about 30x17 tiles, so the hub reads as one composed screen. Portrait (about 9x16 tiles) pans only left and right, between x -3.5 and 3.5. Both framing sheets assume this.
2. **Snap the gates to x -3, -1, 1 and 3.** They are at ±0.9 and ±2.7 today. Two-tile spacing lets a 26 px arch plus a fence post tile cleanly.
3. **Keep the entrance arch at y -7.7 and 38 px tall.** At y -7 it would cover the hero's spawn at y -5.
4. **Move the Warden board off the street.** The current `DungeonL` and `DungeonR` posts sit at x ±1.25, which pinches the x -1..1 street. The concept puts the board at x -2.4 and braziers at x -0.9 and 1.6. The Warden NPC stays at (0, 3.2).
5. **The "Future" locked marker at (0, 7.3)** now sits between the farm and resource glimpses. Drop it, or let the locked boss arch (L) do that job.
6. **New `VillageArtSet` slots are needed** for cobble tiles, quest board, warden board, waystone, warehouse, the 4 gate variants and a lamp. The current slots cover only grass, tree, dirt, stall, forge, crates, board, arch, post, banner and well. The prop list maps each sprite to a slot.

## Production rules

- PPU 16, point filter, no mipmaps, no compression. Bottom-centre pivot on props, centre pivot on tiles.
- Props have a 1 px `#2A2028` outline. Ground tiles have none.
- Light comes from the top-left. Use at most 4 shades per material, picked only from `VH_03`.
- Fence modules must be cut to exactly 16 px wide for tiling. The concept sprites are 18 px because of the outline.
- Use `Environment/Shadow.png` under props. Never bake a shadow into a sprite.
- Only these sprites can stand taller than 2 tiles: the entrance arch, well, forge, warehouse and trees. They sit off the walk lanes and use the existing `TreeCanopyOcclusion` fade.
- Optional animation (P3): forge smoke (3 frames), brazier and lantern flicker (2 frames), waystone rune pulse (2 frames).

## Suggested order

1. P1 tiles and landmarks: cobble, fences, entrance arch, well, stall, forge, warehouse, quest board, warden board, map board and the 4 gates.
2. P2 identity props: banners, signposts, lamps, anvil, shelf, zone-glimpse props and ground tiles.
3. P3 dressing and animation.

## Open issues

- **Hero on cobbles.** The value check in `VH_03` shows Aren's grey armour is close in value to the plaza cobbles. Before production, either warm the cobbles by one step (towards `D3`) or keep the plaza small, as drawn, so the hero is mostly on dirt.
- **Camera size is estimated.** The ortho size comes from the Phase 1 screenshots (landscape about 8.5, portrait about 8). Confirm it in-engine before final framing.

## Status

This is concept art and needs approval before production. The sprites are clean pixel art, but they are concepts. Cut each approved one from the generator at 1x, or redraw it, then check it against the R2C hero in-engine before importing.
