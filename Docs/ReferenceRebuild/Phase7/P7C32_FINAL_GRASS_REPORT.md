# Phase 7C.3.2 — Final grass art

Stopped here for review. Dirt inner corners, the horned tent, trees, Level 2–4, Level 5, and Phase 12E were not started. No commit and no push.

Result: **PASS** for the grass step. The three variants are visible at the portrait camera. This is not a 90–100 percent match to the clips. The reference grass is still more mottled than this camp.

## 1. Why the previous tiles failed

7C.3 changed 2–4 pixels by at most 4 channel steps, inside a file whose whole range is about 10 levels. Those tiles did not read in play. 7C.3.1 showed that no larger clump of the existing colors does either. This pass uses the four approved extra colors, only inside the three variant tiles.

## 2. Palette

`GrassSoft.png` was not edited. SHA256 prefix `0CA8B6696DCA`.

Interior marks use only:

| Role | Hex |
|---|---|
| Dark tuft | `#4C782E` |
| Soft dark | `#5C8C38` |
| Soft light | `#7AAD4C` |
| Light patch | `#8EBE58` |

The outer 1-pixel ring is still a copy of `GrassSoft.png`. No black outline, no shadow, no resample.

## 3. The three tiles

Short clumps, not the long matching diagonals from `proposed_palette_preview.png`.

| Tile | Pixels changed | Max channel delta | Shape |
|---|---|---|---|
| GrassSoft_N1 | 12 | 37 | Two separate dark tufts |
| GrassSoft_N2 | 14 | 37 | Two light patches, two pixels of `#8EBE58` |
| GrassSoft_N3 | 13 | 38 | A light corner plus a low dark patch |

Zoom and a 4× strip: `P7C32_shots/tile_preview.png`. At 4× (portrait game size) the tufts read as small grass marks. They do not form one repeated stroke, a plus-sign field, or a square stain. The shared border does not draw a seam in that strip.

## 4. Import

Same GUIDs and `.meta` files as 7C.3. Unity reports Sprite, Point, no mipmaps, 16×16, PPU 16, and each tile still points at its sprite. `GrassSoftTile` was not edited. GrassDark and Dirt PNGs were not edited.

## 5. Camp paint

Only `ForestGrid/Ground`. The old 90-cell scatter was cleared and painted again as small separated clusters: dirt edge, within two cells of a tree, and the side grass where `|x| >= 6`.

| | Cells |
|---|---|
| Grass base | 758 |
| Painted | 89 (11.7%) |
| N1 / N2 / N3 | 45 / 19 / 25 |
| GrassSoft left | 669 |
| GrassDark | 256 |
| Dirt | 133 |

Other grounds stayed at zero variant cells: Trail 656/240/103, Abandoned 608/240/151, Outpost 1531/352/232, Stronghold 1635/368/292 (soft / dark / dirt).

## 6. Before and after

Same cameras. Portrait 576×1024, ortho 8. Landscape 1920×1080, ortho 8.44. Shots are in `P7C32_shots/`.

| Shot | Camera | Hero |
|---|---|---|
| before/after_spawn | (0, −1.40) | (0.2, −6.2) |
| before/after_camp | (0, 3.30) | (0.2, −1.5) |
| before/after_edge | (3.6, −1.40) | edge framing |
| before/after_beside | (2.6, −6.2) | (0.2, −6.2) |
| before/after_landscape | (0, 0.44) | (0.2, −1.0) |

Pixels of the four new colors, counted in the gameplay PNGs:

| Frame | Before | After |
|---|---|---|
| Landscape | 0 | 8168 |
| Camp | 0 | 800 |
| Edge | 0 | 872 |
| Beside the hero | 0 | 624 |
| Spawn | 0 | 464 |

`compare_tuft.png` is a 1:1 crop from the landscape frame, not a zoom. The right half has a dark tuft that the left half does not. The hero and the mobs stay readable. The marks are small on purpose. Spawn shows fewer of them because the center of that frame is the dirt path.

## 7. Reference

MP4 files were not decoded. Contact sheets only.

C04 0:08.1 and 0:21.3, C06 0:01.7 and 0:08.5, and C19 0:08.4 and 0:12.9 still show broader mottling than this camp. The new tufts move the ground off a single repeating tile. They do not reproduce the reference density. Not 90–100 percent.

## 8. Tests

| Check | Result |
|---|---|
| Level 1 spawn framing | PASS. Spawn asset not edited |
| Continuous walk | NOT TESTED |
| Tree canopy | PASS. Alpha 0.40, hero at (−3.60, −5.15), nearest tree 1.00 |
| Goblin | PASS. One closed to 1.15. Label `Goblin Lv.3` |
| HP bar | PASS. On at the hit, hidden later (hide time 186.7, read at 206.5) |
| Damage number | PASS as a method call. `TakeDamage(18)` took 60 to 42, and `DamagePopup.Spawn` ran. Not a key test |
| Class slots | PASS as method calls. Aren, Brom, Lyra, Selene, Vex. F1–F5 keys NOT TESTED |
| Skill HUD | PASS visual (slots 1–4 and R). Keys NOT TESTED. No skill values were edited |
| Four waves and victory | NOT TESTED |
| Game Over / Retry | PASS. State was `GameOver` with hero HP 0 during play, then `Retry()` returned `Playing`. The panel was not captured |
| Portrait and landscape | PASS |
| Level 2–4 ground | PASS on tile counts. Those levels were not entered |
| Console | PASS. `compilationFailed` false, ground-truth errors 0. The buffer still holds 1 older error |

## 9. Files

Edited:

- `Assets/Art/Tiles/GrassSoft_N1.png`
- `Assets/Art/Tiles/GrassSoft_N2.png`
- `Assets/Art/Tiles/GrassSoft_N3.png`
- `Assets/Scenes/GameplayPrototype_Phase4Test.unity`

Created:

- `Docs/ReferenceRebuild/Phase7/P7C32_FINAL_GRASS_REPORT.md`
- `Docs/ReferenceRebuild/Phase7/P7C32_shots/`

Backup, taken before the PNG overwrite: `IncomingAssets/backup_before_phase7c32/` (three PNGs, three tiles, their `.meta` files, and the scene).

## 10. Rollback

Copy `IncomingAssets/backup_before_phase7c32/` back over `Assets/Art/Tiles/` and `Assets/Scenes/GameplayPrototype_Phase4Test.unity`. That restores the 7C.3 tiles and the previous 90-cell paint. Do not restore `GrassSoft.png`.

## 11. Next

Grass can stay locked. The next environment gap is still the dirt inner corners, not another grass pass.
