# P7D.1C — Level 2 dirt inner corners

Result: **PASS** for the 17 trail inner corners.

The wedges sit on a new `Trail/TrailGrid/DirtCorners` overlay. Ground was not rewritten. The 64 grass variants are still the Ground tiles under those wedges. Level 1 DirtJoin and DirtBr files were not overwritten. Dirt.png and DirtM0–15 were not overwritten.

Outer corners were left as they were. This pass does not turn the trail into a camp clearing.

Stopped after 7D.1C. No 7D.2, Level 3, Level 4, Level 5, Phase 12E, or BossWarlordController. No commit or push.

## 1. Git

Branch `reference_rebuild_r2c`. HEAD `2f554ad`, then `0cb5172`, then `a79eb1b`. `stash@{0}` untouched. No reset, clean, merge, amend, commit, or push.

Scene backup for this phase, taken before any corner paint and after the 7D.1B grass: `IncomingAssets/backup_before_phase7d1c/GameplayPrototype_Phase4Test.unity`. Hash `C160FA2D86AB634D2A3A029A0B0BB50286AE99A5796EA7CBC9A5C913A3B7B1D6`.

Do not restore `backup_before_phase7d1b` or `backup_before_phase7d1a`. Those copies drop the grass variants, and the 7D.1A copy also drops the three path trees.

## 2. The 17 cells

Live neighbors, including diagonals, are in `P7D1C_CORNER_MATRIX.csv`.

15 cells have dirt on two adjacent sides. Two cells, `(2,-5)` and `(2,-3)`, have dirt on the north, west, and south, so each needs NW and SW together. Both use the existing `DirtJoin_NW_SW`. No SE+SW or NE+NW cell appeared, so no new double wedge was required.

Mask bits, confirmed from the PNG edges: N=1, E=2, S=4, W=8 means that side faces grass. M0 is 254 pixels of `#B09262` plus 2 body specks, so every M0 edge already connects to a `#B09262` wedge. M1, M2, M4, M6, and M7 keep a green fringe (`#A4C270`, `#92B262`, `#76964E`) only on the grass-facing sides and at the turn of a dirt side.

Seven corner cells stay grass variants: (−3,−6) N3, (−4,−5) N1, (−3,0) N1, (2,3) N3, (−2,6) N1, (−3,8) N1, (3,8) N3. The wedge PNG is transparent outside its 13 or 26 pixels, so the tuft under the rest of the cell remains.

## 3. What was reused

A bridge is reused only when its opaque pixels are exactly the fringe pixels of that DirtM span, walked inward until the first body pixel, recolored `#B09262`.

Reused wedges: `DirtJoin_NE`, `SE`, `SW`, `NW`, `NW_SW`.

Reused bridges:

| Cell | Tile |
| --- | --- |
| (2,−4) and (2,4) | DirtBr_M6_S00 |
| (2,−2) and (4,0) | DirtBr_M4_S00 |
| (−2,−3) | DirtBr_M1_N11 |
| (−3,1) | DirtBr_M4_S11 |
| (1,3) | DirtBr_M6_E00 |
| (2,8) | DirtBr_M2_E11 |

Eight dirt neighbors needed no bridge because that span was already body. Four of the 17 grass cells therefore have a wedge and no bridge: (−4,−5), (−4,−3), (2,1), and the M0 side of the doubles.

Camp `DirtCorners` stayed at 44 cells.

## 4. New bridges

Nine PNGs, only the spans whose pixel set matched no existing DirtBr. Each is 16×16 RGBA, single sprite, full rect, pivot (8,8), PPU 16, Point, no mipmaps, uncompressed, tile collider None. Opaque pixels are only `#B09262`.

| File | Cells | Pixels |
| --- | --- | --- |
| DirtBr_L2_M2_8_m3xm5 | (−3,−5) | 8 |
| DirtBr_L2_M6_41_1xm5 | (1,−5) | 41, both east spans |
| DirtBr_L2_M4_10_1xm3 | (1,−3) | 10 |
| DirtBr_L2_M6_26_m2x0 | (−2,0) | 26 |
| DirtBr_L2_M2_15_m2x4 | (−2,4) and (−3,3) | 15 |
| DirtBr_L2_M6_29_3x5 | (3,5) | 29, south span only |
| DirtBr_L2_M7_32_m2x7 | (−2,7) | 32 |
| DirtBr_L2_M6_16_m2x8 | (−2,8) | 16 |
| DirtBr_L2_M6_16_m3x7 | (−3,7) | 16 |

The two M6 files with 16 pixels are different edges. The 29-pixel east span is not the 41-pixel both-span file, so the cell that only needs the south end does not lose the north fringe.

Reloaded PNGs matched the intended pixel sets with 0 missing and 0 extra. The first import had cropped five sprites to their opaque islands. They were reimported as Single + Full Rect before the fixture, and every sprite rect is 16×16 with pivot (8,8).

## 5. Pixel test, before the campaign paint

For each of the 17 neighborhoods, a 3×3 color grid was built from the real DirtM, Dirt, and grass PNGs, the bridge pixels were composited, and the wedge was composited. A 4-connected flood from dirt-body pixels reached every wedge pixel. Fringe pixels touching a wedge pixel: 0 on all 17. `missed=0`, `fringeCut=0`.

Unity fixture `Assets/Scenes/P7D1C_DirtCornerFixture.unity` copies each real 5×5 and paints the same overlay. It is not in Build Settings. Close-ups at ortho 2.5:

- `fixture_01_ne_n3.png` — (−3,−6), N3 still visible, NE stair meets the dirt body.
- `fixture_02_double.png` — (2,−5), NW and SW stairs, grass left between them.
- `fixture_03_5x5.png` — the same NE case framed wider.

No campaign cell was painted until those floods were 0.

## 6. Scene

`LevelMaps/Trail/TrailGrid/DirtCorners`. Sorting layer Ground, order 1. Ground stays 0. Details stays 2. No collider. No runtime updater. 35 overlay cells: 17 wedges + 18 bridges. No outer corner was painted. Camp DirtCorners was not edited.

The seven variant Ground cells were not changed to GrassSoft.

## 7. Counts after save and after leaving Play

| Map | Cells | GrassSoft | GrassDark | Dirt | N1/N2/N3 |
| --- | --- | --- | --- | --- | --- |
| Trail | 999 | 592 | 240 | 103 | 36/11/17 |
| Camp | 1147 | 669 | 256 | 133 | 45/19/25 |
| AbandonedCamp | 999 | 608 | 240 | 151 | 0 |
| GoblinOutpost | 2115 | 1531 | 352 | 232 | 0 |

Trail overlay 35. Camp overlay 44. Scene dirty false. Spawn (0.20, −7.50), exit (0.30, 8.20), four waves unchanged.

Trees: Forest A (−4.20, −6.20), Forest B (4.50, −5.00), Compact (4.60, 0.80).

## 8. Before / after

Same Level 2 play, portrait 576×1024 ortho 8, landscape 1920×1080 ortho 8.44. Shots are in `P7D1C_shots/`.

| View | Before | After |
| --- | --- | --- |
| Spawn | before_01_spawn | after_01_spawn |
| Path | before_02_path | after_02_path |
| Dirt edge, hero (2.2, −3) | before_03_dirt | after_03_dirt |
| Combat, hero (0.2, 2.2) | before_04_combat | after_04_combat |
| Exit, hero (0.2, 6.2) | before_05_exit | after_05_exit |
| Variant corner, hero (−2.2, −5.5) | before_06_variant | after_06_variant |
| Landscape at spawn | before_07_landscape | after_07_landscape |

The dirt-edge pair is the gameplay comparison. Before, the inner steps are square. After, those bays are the three-step stairs. Grass tufts along the path are still there. The hero drifted a short distance under the south tree between the two dirt frames because the scouts were fighting. The fixture frames hold the camera still.

No brown speck off the body. The fringe outside the 5-pixel span is still on the DirtM tile. No green line remains on the span that the wedge touches.

## 9. Regression

`StartLevelByNumber(2)`. No combat, AI, ClassKit, LevelFlow, or wave edit. No keyboard injection.

| Test | Method | Result |
| --- | --- | --- |
| Level 2 starts, Wave 1/4 | OBSERVE | Playing, spawn (0.20, −7.50) |
| Hero placed along the lane | POSITION_SET | Path, dirt, combat, exit, variant positions accepted |
| Center lane | OBSERVE | Overlap radius 0.3 from y −7.5 to 8.2 hit no Tree, Ground, Dirt, or Corner collider |
| Trees A/B/Compact | OBSERVE | Positions above |
| Canopy | OBSERVE | Compact canopy 0.40, trunk 1.00 |
| Goblins close | OBSERVE | Three active, including one `R2CMonsterShot`, moved onto the path |
| Archer projectile | NOT_TESTED | Archer object was active. No arrow frame was isolated |
| Name + Lv | OBSERVE | Goblin Lv.3 and Goblin Archer Lv.3 in the dirt frames |
| HP bar | OBSERVE | Names are the readable part of that HUD |
| DamagePopup | OBSERVE | Popup text `4` after HP fell 400 → 116 → 72 |
| Portrait / landscape | OBSERVE | 576×1024 ortho 8, and 1920×1080 ortho 8.44 |
| Level 1 / 3 / 4 | OBSERVE | Counts above. Camp overlay still 44 |
| Overlay after stop | OBSERVE | 35 cells, scene not dirty |
| Console | OBSERVE | `groundTruth.consoleErrors` 0. Buffer still has the old 01:42 GUID lines |

## 10. Verdict

**PASS.** All 17 inner corners connect through a tested span. Ground and the 64 variants are unchanged. The stairs are visible at the gameplay camera and in the fixture. Outer corners stay open on purpose.

## 11. Files

- `Assets/Scenes/GameplayPrototype_Phase4Test.unity` — Trail DirtCorners only
- `Assets/Scenes/P7D1C_DirtCornerFixture.unity` — not in the build
- `Assets/Art/Tiles/DirtBr_L2_*.png` and matching `*Tile.asset` — nine bridges
- `Docs/ReferenceRebuild/Phase7/P7D1C_DIRT_COMPATIBILITY_REPORT.md`
- `Docs/ReferenceRebuild/Phase7/P7D1C_CORNER_MATRIX.csv`
- `Docs/ReferenceRebuild/Phase7/P7D1C_shots/`
- `IncomingAssets/backup_before_phase7d1c/`

Not edited: Dirt.png, DirtM, existing DirtJoin, existing DirtBr, grass PNGs, Camp, Level 3, Level 4, combat scripts.

## 12. Rollback

Copy `IncomingAssets/backup_before_phase7d1c/GameplayPrototype_Phase4Test.unity` back over the campaign scene. That removes DirtCorners and keeps the 64 grass variants and the three trees. Delete `Assets/Art/Tiles/DirtBr_L2_*` and `Assets/Scenes/P7D1C_DirtCornerFixture.unity` if the new bridges should go too.

## 13. Still open

- 13 outer dirt corners and the straight edges were not part of this pass.
- An arrow frame and a hero key press were not captured.
- Phase 7D.2 is not started.
