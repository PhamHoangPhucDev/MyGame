# Phase 7C.4 — Dirt inner corners

Stopped for review. The four overlays are imported. They are not painted on the camp. Grass stays as locked in 7C.3.2. No tent, no new tree, no Level 2–4 edit, no Phase 12E. No commit and no push.

Result: **PARTIAL**. The overlays do not join the live dirt edge, so painting them would add a dirt speck on the grass side of the green fringe.

## 1. What the dirt files actually are

`Dirt.png` is 16×16, opaque. 252 pixels `#A88E60`, 4 pixels `#947A50`. SHA256 prefix `C44ABB737EBD`. Not edited.

`DirtM1` and `DirtM2` are a different set: body `#B09262`, fringe `#A4C270` and `#92B262`, plus a little `#76964E`. The mask bit is set when that side’s neighbor is not dirt: N=1, E=2, S=4, W=8. Mask 0 is `DirtTile`. The fringe sits on the grass-facing side of the edge tile.

`GrassSoft.png` was not edited. Prefix `0CA8B6696DCA`.

A gameplay frame of the current edge (`P7C32` after_edge, sampled) contains `#A88E60`, `#B09262`, and `#92B262`. The fringe is on screen.

## 2. The four new files

Each file is 16×16 RGBA, 24 opaque pixels, the rest alpha 0. Opaque colors are only `#A88E60` and `#947A50`. No `#A4C270`, no `#92B262`, no black outline. The shape is three steps of two pixels, not a straight diagonal. NE, SE, SW, and NW are rotations of that step. SW is the bottom-left of the PNG.

| File | GUID | Tile GUID |
|---|---|---|
| DirtIC_NE.png | `c4d1c0e1a2b34f5d8e9a0b1c2d3e4f01` | `…4f11` |
| DirtIC_SE.png | `…4f02` | `…4f12` |
| DirtIC_SW.png | `…4f03` | `…4f13` |
| DirtIC_NW.png | `…4f04` | `…4f14` |

Unity: Point, no mipmaps, alpha is transparency, 16×16, PPU 16, collider None, sprite linked. `Dirt.png`, every `DirtM`, and the grass tiles were not edited. The old files under `Assets/Art/Rebuild/Tiles/DirtIC_*` were not used and not changed.

## 3. Why they were not painted

An inner corner is a grass cell whose diagonal dirt neighbor has both adjacent sides dirt. The overlay would have to sit on that grass cell, because a dirt-colored overlay on an already-dirt cell does not change the picture.

Those grass cells share an edge with a `DirtM` tile. That edge is the green fringe. `P7C4_shots/fringe_test.png` puts `DirtM1` under `GrassSoft`, then the same pair with `DirtIC_SW` on the grass. The brown step stops at the fringe. It does not meet the dirt body. In the camp that would read as a loose dirt mark, not a softer corner.

Camp `ForestGrid/Ground` has 14 grass cells that meet this test. Eight of them need two corners on the same cell (NE+SE, or NW+SW). One tilemap cell can hold only one of the four overlays, so those eight are out of reach even if the fringe is ignored.

| Cell | Needs | Kind |
|---|---|---|
| (−3, 6) | SE | single |
| (3, −9) | NW | single |
| (−4, −1) | NE | single |
| (−4, −8) | NE | single |
| (5, −2) | NW | single |
| (−6, 2) | NE | single |
| (−3, −2), (−3, −4), (−4, −6), (−5, 1), (−5, 4) | NE and SE | two corners |
| (3, −5), (3, −7), (4, 1) | NW and SW | two corners |

No `DirtCorners` tilemap was added. Ground counts are unchanged: Camp dirt 133, GrassDark 256, grass variants 45 / 19 / 25. Other maps were not touched.

## 4. Reference and the live frame

MP4s were not decoded. Contact sheets `sheet_04.png` (C04 0:08.1, 0:21.3) and `sheet_06.png` (C06 0:01.7, 0:08.5) still show a softer dirt edge than this camp.

`P7C4_shots/camp_steps.png` is the current north lip, portrait 576×1024, ortho 8, hero (0.2, 2.4), camera (0, 5.6). The steps are still square. There is no after frame, because the overlays were not placed.

## 5. Tests

| Check | Result |
|---|---|
| Four PNG imports | PASS |
| Scene paint | Not done |
| Grass lock, spawn, exit, colliders, props, trees | Unchanged. Not retested in play |
| Portrait frame of the north steps | PASS as a record of the current corner |
| Landscape, waves, victory, Game Over, occlusion, HUD | NOT TESTED this pass |
| Console after import | PASS. `compilationFailed` false, ground-truth errors 0 |

## 6. Files

Created:

- `Assets/Art/Tiles/DirtIC_NE.png`, `DirtIC_SE.png`, `DirtIC_SW.png`, `DirtIC_NW.png`, and their `.meta`
- `Assets/Art/Tiles/DirtIC_NETile.asset`, `DirtIC_SETile.asset`, `DirtIC_SWTile.asset`, `DirtIC_NWTile.asset`, and their `.meta`
- `Docs/ReferenceRebuild/Phase7/P7C4_DIRT_CORNERS_REPORT.md`
- `Docs/ReferenceRebuild/Phase7/P7C4_shots/fringe_test.png`
- `Docs/ReferenceRebuild/Phase7/P7C4_shots/camp_steps.png`

Not edited: the campaign scene, `Dirt.png`, `DirtM0`–`DirtM15`, `GrassSoft.png`, `GrassSoft_N1`–`N3`.

## 7. Rollback

Delete the eight new PNG/tile pairs and their `.meta` files, plus this report and `P7C4_shots`. Nothing in the scene has to be restored.

## 8. What has to be approved before another paint

A dirt-edge tile whose grass-facing side is `#A88E60` / `#947A50`, with no green fringe, or an overlay that is allowed to cover that fringe. The four single corners also cannot fill a cell that needs both NE and SE, or both NW and SW. That needs a combined tile, which was not made here.
