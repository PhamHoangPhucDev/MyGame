# Phase 7C.3 — Grass tile completion

Stopped here for review. Dirt inner corners, the horned tent, Tree_Forest_C, Level 2–4 ground, Level 5, and Phase 12E were not started. No commit and no push.

Result: **PARTIAL**. The three tiles are imported and painted on the Level 1 camp, and they are in the live tilemap during play. They do not make the ground look more natural. Each variant changes 2–4 interior pixels by 1 or 2 channel steps, which does not read at the game camera.

## 1. Source

`Assets/Art/Tiles/GrassSoft.png` was read pixel by pixel. It is 16×16, every pixel alpha 255. SHA256 prefix `0CA8B6696DCA` before and after this pass. The file was not modified.

The eight brief colors are the common ones. The file also contains `6E9B47`, `6E9C47`, `699743`, `709D49`, `6D9B46`, `6C9946`, `689642`, `6A9844`, `669441`, `6C9945`, `6F9C48`, `699744`, `679541`, and `689643`. New tiles use only colors already in this file. The outer 1-pixel ring is a byte copy of `GrassSoft.png`.

Canva was not used. This session has no pixel-exact 16×16 Canva export. The variants are copies of `GrassSoft.png` with interior pixels edited on the grid. They are not downscaled from a larger image.

| Tile | Interior edit | Color |
|---|---|---|
| GrassSoft_N1 | (6,8), (7,8), (6,9) — three-pixel tuft | `#6B9945` |
| GrassSoft_N2 | (8,4), (9,4) — two pixels | `#709E49` |
| GrassSoft_N3 | (4,10), (5,10), (4,11), (5,11) — 2×2. (5,11) was already this color, so three pixels change | `#6D9B47` |

Coordinates are x right, y down from the top of the PNG. No black outline, no shadow, no extra color.

## 2. Import

Each PNG is Sprite Single, PPU 16, Point, no mipmaps, texture compression 0 on the default and standalone importers. Unity reports 16×16 and the tile sprite linked.

| Asset | GUID |
|---|---|
| GrassSoft_N1.png | `7c3a11b0e4d64f2a9c8e1d5b6a703c11` |
| GrassSoft_N2.png | `7c3a11b0e4d64f2a9c8e1d5b6a703c12` |
| GrassSoft_N3.png | `7c3a11b0e4d64f2a9c8e1d5b6a703c13` |
| GrassSoft_N1Tile.asset | `7c3a11b0e4d64f2a9c8e1d5b6a703c21` |
| GrassSoft_N2Tile.asset | `7c3a11b0e4d64f2a9c8e1d5b6a703c22` |
| GrassSoft_N3Tile.asset | `7c3a11b0e4d64f2a9c8e1d5b6a703c23` |

`GrassSoft.png`, `GrassSoftTile.asset`, GrassDark, and Dirt were not edited.

`Docs/ReferenceRebuild/Phase7/P7C3_shots/tile_grid.png` is a nearest-neighbor enlargement: source, N1, N2, N3, then a 5×5 mix. The shared border does not draw a seam. The three variants also do not separate from the source by eye.

## 3. Camp paint

Only `ForestGrid/Ground` under Camp. Only cells that were `GrassSoftTile`. Dirt, GrassDark, spawn, exit, waves, and colliders were not edited.

| | Cells |
|---|---|
| GrassSoft before | 758 |
| Painted | 90 (11.9%) |
| N1 / N2 / N3 | 15 / 34 / 41 |
| GrassSoft left | 668 |
| GrassDark | 256, unchanged |
| Dirt* | 133, unchanged |

Seeds are `hash % 13 == 0`, with some east neighbors added so the marks clump. Not a checkerboard. N2 and N3 outnumber N1 because the same hash picks both the seed and the variant. Other grounds stayed at zero variant cells: Trail 656/240/103, Abandoned 608/240/151, Outpost 1531/352/232, Stronghold 1635/368/292 (soft / dark / dirt). Those counts were the same after play and Retry.

## 4. Before and after

Same cameras. Portrait 576×1024, ortho 8. Landscape 1920×1080, ortho 8.44. Shots are in `Docs/ReferenceRebuild/Phase7/P7C3_shots/`.

| Shot | Camera | Hero |
|---|---|---|
| before/after_spawn | (0, −1.40) | (0.2, −6.2) |
| before/after_approach | (0, 3.30) | (0.2, −1.5) |
| before/after_edge | (3.6, −1.40) | spawn framing, camera shifted to the east grass edge |
| before/after_landscape | (0, 0.44) | (0.2, −1.0) |

Compared with contact sheets `sheet_04.png`, `sheet_06.png`, and `sheet_19.png`. The MP4 files were not decoded. C04 and C19 show broken grass color in larger patches. These three tiles do not produce that. A channel step of 1–2 on two to four pixels is below what the camp camera shows. This is not a 90–100 percent match, and it is not a visible ground improvement.

## 5. Tests

| Check | Result |
|---|---|
| Level 1 spawn framing | PASS. Hero held at (0.2, −6.2). Spawn asset not edited. |
| Continuous hero walk | NOT TESTED |
| Tree occlusion | PASS. Nearest canopy alpha 0.40 with the hero at (−3.60, −5.15) |
| Goblin present and named | PASS. One goblin closed to 1.14. Label stayed `Goblin Lv.3` |
| Full goblin AI audit | NOT TESTED |
| HP bar | PASS. On at the hit (`HpBg` active, hide time = now + 3s). Hidden on the later read (now 156.1, hide time 144.9) |
| Damage number | PASS as a method call. `Health.TakeDamage(18)` took a goblin from 60 to 42, and `DamagePopup.Spawn` left one popup. Not a sword-key test |
| Skill HUD | PASS visual on the portrait shots (slots 1–4 and R). Keys NOT TESTED |
| Class slots | PASS as method calls. `ClassCombat.Select(0..4)` returned Aren, Brom, Lyra, Selene, Vex |
| Level 1 four waves and victory | NOT TESTED this pass. Wave data was not edited |
| Game Over / Retry | PASS via `LevelFlow.DebugKillHero`. HP 320 → 0, state `GameOver`, `Retry()` returned `Playing`. A normal combat death was NOT TESTED |
| Portrait 576×1024 | PASS |
| Landscape 1920×1080 | PASS |
| Level 2–4 ground | PASS on tile counts (zero variant cells, dirt and dark unchanged). Those levels were not entered |
| Console | PASS. `compilationFailed` false, ground-truth console errors 0. The buffer still holds 1 older error |

## 6. Art still open

The approved tuft size is too small for this camera. A later brief needs a larger mark, still inside the `GrassSoft.png` palette, before another paint. Do not add colors that are not in the source file.

Not in this pass: Dirt inner corners, Goblin horn tent, Tree_Forest_C.

## 7. Files

Created:

- `Assets/Art/Tiles/GrassSoft_N1.png` and `.meta`
- `Assets/Art/Tiles/GrassSoft_N2.png` and `.meta`
- `Assets/Art/Tiles/GrassSoft_N3.png` and `.meta`
- `Assets/Art/Tiles/GrassSoft_N1Tile.asset` and `.meta`
- `Assets/Art/Tiles/GrassSoft_N2Tile.asset` and `.meta`
- `Assets/Art/Tiles/GrassSoft_N3Tile.asset` and `.meta`
- `Docs/ReferenceRebuild/Phase7/P7C3_GRASS_COMPLETION_REPORT.md`
- `Docs/ReferenceRebuild/Phase7/P7C3_shots/` (tile grid and eight before/after shots)

Edited: `Assets/Scenes/GameplayPrototype_Phase4Test.unity` (Camp grass cells only).

Backup, taken before the paint: `IncomingAssets/backup_before_phase7c3/` (scene, `GrassSoft.png`, `GrassSoftTile.asset`).

## 8. Rollback

Restore `IncomingAssets/backup_before_phase7c3/GameplayPrototype_Phase4Test.unity` over the scene. Delete the six new PNG/tile pairs and their `.meta` files. Leave `GrassSoft.png` as it is. Do not restore it from the backup unless a later diff shows it changed. Current prefix is `0CA8B6696DCA`.
