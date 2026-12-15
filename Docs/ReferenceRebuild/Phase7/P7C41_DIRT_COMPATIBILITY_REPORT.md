# P7C.4.1 — Dirt corner compatibility

Branch `reference_rebuild_r2c`, HEAD `2f554ad`. Stash `stash@{0}` untouched. No commit, push, reset, or merge.

Result: **PASS** for the 14 Camp corners. Ground tiles were not replaced. GrassSoft and DirtM PNGs were not edited.

## 1. Why DirtIC did not connect

Dirt.png interior is `#A88E60` with a few `#947A50` pixels. DirtM0–15 body is `#B09262`. Every DirtM edge that faces grass keeps a fringe of `#A4C270`, `#92B262`, and `#76964E`. Rare body specks `#846C4A` and `#9C7E52` stay inside the dirt.

The 7C.4 wedges were `#A88E60` on the grass cell, on the far side of that fringe. The picture was `[#B09262 body][green fringe][#A88E60 wedge][grass]`. The wedge read as a loose brown speck. Mask rule confirmed in CampLayoutPass: N=1, E=2, S=4, W=8. Corner direction was taken from the live neighbors, not from the NE/SE filename.

Eight of the 14 grass cells have dirt on three cardinals, so one cell needs two corners. One tilemap cell holds one tile.

## 2. The 14 cells

See `P7C41_CORNER_MATRIX.csv`. Six single corners and eight double corners. Thirty dirt cells receive a bridge. Six of those dirt cells are shared by two grass corners, so the bridge PNG contains both spans:

| Dirt cell | Tile |
| --- | --- |
| -3,-1 and -5,2 | DirtBr_M12_W00_S11 |
| -4,-7 | DirtBr_M5_NS11 |
| 3,-6 | DirtBr_M5_NS00 |
| 3,-8 | DirtBr_M7_NS00 |
| -3,-3 | DirtBr_M13_NS11 |

## 3. Design

Non-destructive overlay. Original Dirt.png and DirtM0–15 were not written.

On the dirt neighbor, only the fringe pixels in the wedge’s 5-pixel span are recolored to `#B09262`, walking inward until the first body pixel. The rest of the fringe stays, so the edge does not become a straight dirt bar.

On the grass cell, a 3-step wedge uses `#B09262` on the shared edge and `#947A50` as the inner lip. Double cells use one combined sprite, `DirtJoin_NE_SE` or `DirtJoin_NW_SW`. No second overlay map and no runtime updater.

`DirtIC_NE/SE/SW/NW` from 7C.4 stay in the project and are not painted.

## 4. New assets

26 sprites, each 16×16 RGBA, Point, no mipmaps, PPU 16, compression off, alpha transparency, tile collider None.

- 6 wedges: `DirtJoin_NE`, `SE`, `SW`, `NW`, `NE_SE`, `NW_SW`. Colors only `#B09262` and `#947A50`. 13 opaque pixels per single corner, 26 for a double.
- 18 campaign bridges: `DirtBr_M*`. Color only `#B09262`.
- 2 fixture-only spans, not painted on Camp: `DirtBr_M2_E11`, `DirtBr_M5_N00`. They exist so the single-SW fixture uses the same span the pixel test used.

PNG GUIDs `c41d1000e4d64f2a9c8e1d5b6a700001`–`00001a`. Tile GUIDs `c41d2000…000001`–`00001a`. Unity linked all 26 sprites.

## 5. Six corner tests

Pixel flood from the real DirtM body, 4-connected, before any scene paint:

| Case | Neighbors | Before missed | After missed | Fringe pixels still on the join |
| --- | --- | --- | --- | --- |
| NE | DirtM4 + DirtM12 | 0 (east edge already touched) | 0 | 0 |
| SE | DirtM9 + DirtM1 | 0 | 0 | 0 |
| SW | DirtM5 + DirtM2 | 0 | 0 | 0 |
| NW | DirtM7 + DirtM6 | 13 | 0 | 0 |
| NE+SE | DirtM12 + DirtM8 + DirtM13 | 13 | 0 | 0 |
| NW+SW | DirtM4 + DirtM5 + DirtM2 | 0 | 0 | 0 |

Shots: `before_*.png`, `preview_*.png`, `grid_before_*.png`, `grid_after_*.png`, `unity_before_*.png`, `unity_after_*.png`.

Unity fixture scene `Assets/Scenes/P7C41_DirtCornerFixture.unity` is not in Build Settings. It copies Camp ground and paints the same overlays. At portrait 576×1024 the lip pixel count matched the art exactly: 154 screen pixels for one wedge at ortho 4.5, 308 for two wedges, and +48 screen pixels of lip at gameplay ortho 8.

No cliff tile sits on an overlay cell. Details order stays 2, above the overlay at order 1. `FlowerTile` covers grass cell `(4,1)` and bridge cell `(-4,4)`. Those flowers were not moved.

## 6. Scene integration

Camp `ForestGrid/DirtCorners`, sorting layer Ground, order 1 (above Ground 0, below Details 2). No collider. Hero sprite is Default order 4640, so the overlay does not cover the hero. Ground signature was identical before and after the paint. 44 overlay cells: 14 wedges + 30 bridges. No DirtJoin or DirtBr tile was written onto Ground, Cliffs, Details, or the Trail, Abandoned, Outpost, or Stronghold grids.

## 7. Gameplay before / after

Camera renders of the campaign scene, not the fixture:

- Camp clearing 9:16, ortho 8, `(0, 3.3)` — `camp_before_clearing.png`, `camp_after_clearing.png`
- South path 9:16, ortho 8, `(0, -6.2)` — `camp_before_south.png`, `camp_after_south.png`
- Dirt-edge close-up, ortho 4, `(-3.4, -3.2)` — `camp_before_edge.png`, `camp_after_edge.png`
- Landscape 16:9, 1920×1080, ortho 8.4375, `(0, 0.44)` — `camp_before_landscape.png`, `camp_after_landscape.png`

The close-up changes the square grass bays into short dirt stairs that meet the dirt body. The south path’s lower corners round the same way. The wide center of the clearing stays a dirt road; those cells were not corner cells. Grass N1/N2/N3 and the trees are still there. C04 and C06 were not decoded from MP4.

## 8. Seams

- No detached dirt speck: every wedge pixel flood-fills back to a DirtM body pixel.
- No green pixel remains on the shared edge inside the 5-pixel span.
- The unbridged part of each DirtM edge keeps its original fringe.
- The stair is three steps, with the `#947A50` lip on the grass side.
- GrassSoft.png hash prefix `0CA8B6696DCA` and Dirt.png `C44ABB737EBD` are unchanged.

## 9. Regression

| Check | Result |
| --- | --- |
| Portrait 576×1024 and landscape 1920×1080 renders | PASS |
| PPU 16, Point, no mip | PASS |
| Hero moved along the path to `(0.2, 2.4)` and held beside the campfire at `(1.29, 3.35)` | PASS as a position set. Keyboard walk NOT TESTED |
| Goblin moved `(2.51, 3.02)` to `(3.63, 3.78)` during wave 1 | PASS |
| TreeCanopyOcclusion coveredAlpha | PASS 0.40 |
| Name + level | PASS `Goblin Lv.3`, `Goblin Archer Lv.3` |
| HP bar hide after 3 seconds | NOT TESTED. Serialized `showHpAfterHitSeconds` is 3 |
| DamagePopup.Spawn | PASS (method). SpawnedCount rose 23 to 38, including live hits |
| SkillHotbarUI present | PASS. Overlay HUD was not captured in these camera renders |
| Level 1 wave 1 of 4 started | PASS. Four-wave victory NOT TESTED |
| Game Over / Retry | NOT TESTED |
| Level 2–4 ground | PASS not written. Levels were not started |
| Live console | PASS 0 errors, 0 warnings after play stop. Earlier invalid-GUID lines are from the first 30-character meta write; GUIDs were corrected to 32 characters before the fixture and the tiles load |

## 10. Git diff

Locked PNGs `Dirt.png`, `DirtM0.png`, `GrassSoft.png`, `GrassSoft_N1.png` have no diff. The campaign scene already carried uncommitted Phase 7A–7C.3.2 work; this pass adds `DirtCorners` on top of that. New untracked files are the DirtBr/DirtJoin sprites and tiles, the fixture scene, and this report.

## 11. Verdict

**PASS.** The 14 corners connect through the fringe at the gameplay camera. Stop here.

## 12. Rollback

Backup of the scene from before this paint: `IncomingAssets/backup_before_phase7c41/GameplayPrototype_Phase4Test.unity`.

1. Copy that scene file back over `Assets/Scenes/GameplayPrototype_Phase4Test.unity`.
2. Delete `Assets/Art/Tiles/DirtBr_*` and `Assets/Art/Tiles/DirtJoin_*` (png, meta, tile).
3. Delete `Assets/Scenes/P7C41_DirtCornerFixture.unity` and its meta.
4. Do not restore GrassSoft, Dirt, or DirtM. Do not touch `stash@{0}`.
