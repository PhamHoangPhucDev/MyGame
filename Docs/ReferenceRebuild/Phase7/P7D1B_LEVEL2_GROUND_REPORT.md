# P7D.1B — Level 2 grass and dirt

Result: **PARTIAL**.

Grass variants on the Forest Trail: **PASS**. They are painted, visible beside the path in the gameplay camera, and still there after leaving Play.

Dirt corners: **NEEDS COMPATIBILITY**. No DirtJoin or DirtBr was painted. The square corners on the trail are still the baseline DirtM edges. This is not a pass for the dirt section.

C25 0:02.9, C04, and C06 were used as style only, from the existing contact sheets. The MP4s were not opened in this pass. C25 is not a Forest Trail map. No 90–100% claim.

Stopped after 7D.1B. No 7D.2, Level 3, Level 4, Level 5, Phase 12E, or BossWarlordController. No commit or push.

## 1. Git

Branch `reference_rebuild_r2c`. HEAD `2f554ad` (meteor), then `0cb5172` (smoke), then `a79eb1b` (keys 1–5). `stash@{0}` is still `On reference_rebuild_r0: r1-pre-sandbox-wip`. No reset, clean, merge, amend, commit, or push.

Scene backup before this ground edit: `IncomingAssets/backup_before_phase7d1b/GameplayPrototype_Phase4Test.unity`. Hash at copy `D1BA7706A550F39D5E9B3BD745073ADEE5E2E8CFF39D12BEF748808CA3B7BD30`. That copy already has the 7D.1A trees and the unpainted trail ground.

Per-cell rollback: `IncomingAssets/backup_before_phase7d1b/trail_ground_cells.csv` (999 cells, sprite GUID per cell).

Do not restore `backup_before_phase7d1a`. That copy is from before the three path trees.

## 2. Ground before and after

Object: `LevelMaps/Trail/TrailGrid/Ground` in `Assets/Scenes/GameplayPrototype_Phase4Test.unity`.

| | Before | After |
| --- | --- | --- |
| Cells | 999 | 999 |
| GrassSoft | 656 | 592 |
| GrassDark | 240 | 240 |
| Dirt (Dirt + DirtM0–M7) | 103 | 103 |
| GrassSoft_N1 / N2 / N3 | 0 | 36 / 11 / 17 |
| DirtJoin / DirtBr | 0 | 0 |
| Trail DirtCorners | absent | absent |

Spawn (0.20, −7.50), exit (0.30, 8.20), four waves, and Wave 1 (2 goblins + 1 archer) were not edited. No cell changed from grass to dirt or dirt to grass. The dirt band stays about x −4..4.

Camp after the save and after Play: GrassSoft 669, GrassDark 256, Dirt 133, N1 45, N2 19, N3 25. AbandonedCamp 999 with 0 variants. GoblinOutpost 2115 with 0 variants.

## 3. Grass variants

Reused the locked Level 1 tiles. PNGs and tile assets were not edited.

| Tile | Import | GUID |
| --- | --- | --- |
| GrassSoft.png | PPU 16, Point, mipmaps off | `37828955195e12d43b60a060351c8f74` |
| GrassSoft_N1.png | PPU 16, Point, mipmaps off | `7c3a11b0e4d64f2a9c8e1d5b6a703c11` |
| GrassSoft_N2.png | PPU 16, Point, mipmaps off | `7c3a11b0e4d64f2a9c8e1d5b6a703c12` |
| GrassSoft_N3.png | PPU 16, Point, mipmaps off | `7c3a11b0e4d64f2a9c8e1d5b6a703c13` |

64 cells is 9.8% of the original 656 GrassSoft cells (allowed 8–12%). Mix is 36 N1, 11 N2, 17 N3. Only cells whose tile was `GrassSoftTile` were replaced. No Dirt, DirtM, or GrassDark cell was overwritten.

A first pass of 66 cells put many tufts at |x| ≥ 6, outside the portrait corridor, and the spawn frame still read as a flat field. Those 39 far cells were put back to GrassSoft. 27 near cells stayed. 37 new cells were added as short pairs on GrassSoft at |x| 3–5, y −9..8, with at most one painted orthogonal neighbor and no run of three. The saved scene is this second set. The list is `IncomingAssets/backup_before_phase7d1b/trail_grass_paint.csv` and `P7D1B_GROUND_MATRIX.csv`.

The west field around x −8 was left quiet on purpose. `after_03_grass.png` is mostly plain GrassSoft. The tufts show on the path margins in spawn, path, dirt-edge, combat, exit, and landscape.

Nearest-neighbor strip: `P7D1B_shots/tile_preview_nn.png` (GrassSoft, N1, N2, N3 at 8×, SetPixel blit). Borders match the base tile. The marks are a few interior pixels, the same scale as Level 1.

## 4. Dirt corner audit

Scanned every trail dirt neighbor after the grass paint.

| Class | Count | Action |
| --- | --- | --- |
| Inner corner, grass with two adjacent dirt sides | 15 | NEEDS COMPATIBILITY |
| Inner corner, grass with three dirt sides | 2 | NEEDS COMPATIBILITY |
| Outer corner, dirt with two adjacent grass sides | 13 | left as baseline |
| Straight edge, grass with one dirt side | 38 | left as baseline |
| Straight edge, dirt with one grass side | 33 | left as baseline |

The 17 inner signatures use DirtM0, M1, M2, M4, M6, and M7. The Camp bridges in `P7C41_CORNER_MATRIX.csv` were pixel-tested for other masks (M12, M13, M8, M5, M9 and those exact pairs). Putting a Camp wedge on a trail mask would risk a brown speck or a cut green fringe. No preview was painted onto the trail. No `Trail/TrailGrid/DirtCorners` object. No runtime generator. `R1MapPass` was not run. Dirt.png and DirtM tiles were not overwritten.

`after_04_dirt.png` still shows the square dirt steps. That is the open item.

Seven of the inner-corner grass cells also received a grass variant (the cell itself, not a dirt wedge): (−3,−6) N3, (−4,−5) N1, (−3,0) N1, (2,3) N3, (−2,6) N1, (−3,8) N1, (3,8) N3. That does not fix the corner.

## 5. Assets used

Existing tiles only: `GrassSoftTile`, `GrassSoft_N1Tile`, `GrassSoft_N2Tile`, `GrassSoft_N3Tile`. No new GUID. No new PNG. No palette. No overlay tilemap.

Trees left from 7D.1A, still in the scene after Play:

- `Tree_Forest_A` (−4.20, −6.20)
- `Tree_Forest_B` (4.50, −5.00)
- `Tree_Forest_C_Compact` (4.60, 0.80)

Level 1 stayed: Compact (4.70, 1.20), Tent (−2.20, 3.70) and (2.70, 4.35), Flag (−3.15, 6.55), Campfire (0.45, 3.35), Tent_GoblinHorn (−2.15, 5.80).

## 6. Seam preview

`tile_preview_nn.png` is the four grass tiles, nearest neighbor. N1–N3 change interior pixels and keep the GrassSoft border, which is why they can sit next to GrassSoft, GrassDark, and each other without a new edge color. Gameplay frames show small tufts, not a seam line and not a checkerboard.

Dirt seams were not given a new tile. The baseline DirtM edge is what the dirt shots show.

## 7. Before / after

Same scene, portrait 576×1024, PPC 144×256, PPU 16, ortho 8, except landscape 1920×1080, ortho 8.44. Hero and camera were matched to the 7D.1A fixture. Zoom was not changed to exaggerate the difference.

| View | Before | After |
| --- | --- | --- |
| Spawn portrait | `before_01_spawn.png` | `after_01_spawn.png` |
| Forest path | `before_02_path.png` | `after_02_path.png` |
| Grass field, hero (−8, 1) | `before_03b_grass.png` | `after_03_grass.png` |
| Dirt edge, hero (2.2, −3) | `before_04_dirt.png` | `after_04_dirt.png` |
| Combat | `before_03_combat.png` | `after_05_combat.png` |
| Compact beside ground | `before_07_compact.png` | `after_08_compact.png` |
| Near exit | `before_05_exit.png` | `after_06_exit.png` |
| Landscape at spawn | `before_06_landscape.png` | `after_07_landscape.png` |
| Tile preview | | `tile_preview_nn.png` |

`before_04_sides.png` is the earlier side comparison and is not a new camera. Path and landscape after frames show the tufts along the dirt. The west grass field after frame stays quiet. Dirt corners look the same as before.

## 8. Edited cells

All 64 coordinates are in `P7D1B_GROUND_MATRIX.csv`. Every edited cell was GrassSoft and is now N1, N2, or N3. No dirt cell coordinate changed.

## 9. Path

Center lane x = 0.2, y −7.5 to 8.2, step 0.5, overlap radius 0.3: no Tree, Ground, Dirt, Bush, Rock, or Stump collider. Dirt count stayed 103. No side path, no camp widening, no moved spawn or exit, no extra tree, no horn tent, no campfire move, no collision added for the picture.

## 10. Regression

Play of Level 2 after the save. `StartLevelByNumber(2)`. No combat, AI, ClassKit, LevelFlow, or wave edit. No keyboard injection.

| Test | Method | Result |
| --- | --- | --- |
| T1 Level 2 starts | OBSERVE | Playing, title trail, wave shown |
| T2 Wave 1/4 | OBSERVE | WAVE 1/4 on screen |
| T3 Spawn | OBSERVE | First frame hero at spawn, camera (0.20, −4.00), ortho 8 |
| T4 999 cells | OBSERVE | 999 after leaving Play |
| T5 Trees A/B/Compact | OBSERVE | The three positions above, still present after stop |
| T6 Hero can be placed up the lane | POSITION_SET | Path, combat, and exit positions accepted. Not a walked REAL_INPUT |
| T7 Center lane | OBSERVE | 0 new ground or tree hits |
| T8 Goblins close | OBSERVE | Three active. Positions reached about (−0.8, 0.1), (3.1, 2.7), (−1.2, 5.5) |
| T9 Archer shoots | NOT_TESTED | One enemy has `R2CMonsterShot`. No arrow frame was captured |
| T10 Hero takes damage | OBSERVE | HP 400 → 292 → 248 while standing among the scouts |
| T11 Name + Lv | OBSERVE | "Goblin Archer Lv.3" and "Goblin Lv.3" in the path frame |
| T12 HP bar | OBSERVE | `EnemyWorldUI` on all three. Names are the readable part of that HUD |
| T13 DamagePopup | OBSERVE | After the HP drop the popup object held text `4`. It was not on screen at the poll |
| T14 Canopy 0.40 | OBSERVE | Compact canopy 0.40 with the hero under it. Trunk stayed 1.00 |
| T15 Portrait | OBSERVE | 576×1024, ortho 8 |
| T16 Landscape | OBSERVE | 1920×1080, ortho 8.44, camera (0.20, −3.56) |
| T17 Level 1 | OBSERVE | Camp counts and the tent, flag, horn tent, campfire, and Compact positions unchanged |
| T18 Level 3/4 | OBSERVE | No variants added. Totals unchanged |
| T19 Console | OBSERVE | `groundTruth.consoleErrors` 0 after stop. The buffer still holds the old 01:42 GUID lines. Those are not new |

Hero attack was not tested. No keys were sent.

## 11. Portrait and landscape

Portrait shots use ortho 8 at 576×1024. Landscape uses ortho 8.44 at 1920×1080, taken at spawn while the hero was alive (HP 292 at capture, not a Game Over frame). `Apply` was followed by `CameraFollow.SetBounds` with the Level 2 bounds. Ortho was not forced.

## 12. Verdict

Grass: **PASS**. 64 real cells, visible on the path in portrait and landscape, no new seam, still present after reload, Level 1/3/4 grass counts unchanged.

Dirt: **NEEDS COMPATIBILITY**. 17 inner corners do not match the Camp-proven bridges. They were not forced.

Phase: **PARTIAL**. The path, trees, and grass variant pass are in. The dirt corners are the open art/compatibility item.

## 13. Files

Changed by this phase:

- `Assets/Scenes/GameplayPrototype_Phase4Test.unity` — Trail Ground grass cells only. Scene saved, dirty false after Play.
- `Docs/ReferenceRebuild/Phase7/P7D1B_LEVEL2_GROUND_REPORT.md`
- `Docs/ReferenceRebuild/Phase7/P7D1B_GROUND_MATRIX.csv`
- `Docs/ReferenceRebuild/Phase7/P7D1B_shots/`
- `IncomingAssets/backup_before_phase7d1b/trail_grass_paint.csv` — final 64-cell list

Not edited: GrassSoft and N1–N3 PNGs, tile assets, Dirt.png, DirtM, DirtJoin, DirtBr, combat scripts, EnemyWorldUI, SkillHotbarUI, LevelFlow, tree prefabs, Camp, AbandonedCamp, GoblinOutpost.

Shots were moved out of `Assets/Docs`. The imported metas for this shot folder were deleted one by one.

## 14. Rollback

Restore `IncomingAssets/backup_before_phase7d1b/GameplayPrototype_Phase4Test.unity`, or set each cell in `trail_ground_cells.csv` back to its GUID. Either one returns the unpainted trail and keeps the 7D.1A trees. Do not use the 7D.1A backup if the trees should stay.

## 15. Still open

- Trail inner corners need bridges drawn for DirtM0/M1/M2/M4/M6/M7 neighborhoods, or a compatibility pass that proves an existing wedge. Until then they stay square.
- West grass field is intentionally quiet. More side-forest tufts would be a density choice, not a missing bug.
- Archer projectile and hero attack were not captured with real input.
- Phase 7D.2 is not started.
