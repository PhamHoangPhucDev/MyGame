# Phase 7C.1 — Level 1 layout proposal

Nothing in this file has been applied. The scene, colliders, spawn, and exit are unchanged.

Marks are on copies of the Phase 7C shots:

- `P7C1_annotations/layout_portrait.png`
- `P7C1_annotations/layout_landscape.png`
- `P7C1_annotations/label_band_before_camp.png`

## Locked points

| Point | World | This step |
|---|---|---|
| Hero spawn | (0.2, -6.2) | Keep |
| Exit | (0.2, 8), size 1.6×1.2 | Keep |
| Level asset | `Assets/Data/Levels/Level1_GoblinForestCamp.asset` | Not edited. `spawnZones` is empty. Goblins are spawned by the wave list, not by painted points |
| Maps | Camp, Trail, AbandonedCamp, GoblinOutpost | Only Camp is discussed. The others were not moved |

Portrait camera used for the marks: camera (0, -1.4), ortho 8, view about x -4.5 to 4.5 and y -9.4 to 6.6. That is the spawn framing in `after_spawn.png`.

## What the frames show

The yellow line on `layout_portrait.png` is the lane x=0.2 from the spawn up to about y=2. It is a long straight dirt column. In the spawn shot that column is about 58 percent of the sampled play area.

The blue box is the future clearing, about x -3.2 to 4.2 and y 1 to 6. It is already the widest dirt on the map. It still has square steps. It should become the camp floor only after the inner-corner overlays exist. Do not paint it now.

The red box is the current prop cluster. Those objects stay where they are until a placement pass is approved.

On `layout_landscape.png` the blue side boxes are the empty grass. A sample of the left 480 px found no dirt. Those flanks are outside the portrait view. Filling them is a later decision, and not with a scaled tree.

## Props now, and the only suggested nudge

Current Camp `ForestProps` near the play field:

| Object | Position now | Suggested later | Why |
|---|---|---|---|
| Tent (TentA) | (-2.20, 3.70) | keep | Already left of the lane |
| Tent (TentB) | (2.45, 5.50) | keep | North edge of the clearing. Moving it south would sit it on the lane |
| Cauldron | (-1.50, 3.95) | keep | Beside the left tent |
| Flag | (-0.40, 4.25) | (-1.80, 4.80) if approved | It stacks on the brazier under the top HUD. The nudge stays off x=0.2 |
| Bones | (-2.55, 4.55) and (1.50, 5.20) | keep | No collider on these two |
| Barrel | (1.20, 3.55) and (-0.75, 3.40) | keep | Side of the clearing |
| Crate | (3.40, 4.15) | keep | East edge |
| Campfire | (0.45, 3.35) | keep | See collider below |
| Stake | (-2.70, 3.10) and (1.90, 5.00) | keep | |
| Trees | 14 near the path, plus far TreeA/TreeB past |x| 12 | keep | Not scaled |

The flag nudge is the only prop move on the list. It is not done.

## Campfire collider

Scene object `Campfire` at (0.45, 3.35). `BoxCollider2D` enabled, not a trigger. Offset (0, 0.16), size 0.55×0.35.

World box: x 0.175 to 0.725, y 3.335 to 3.685.

The lane sample at x=0.2, y=3.4 hits this box. That is a prop the hero walks around, not a sealed wall. At the same y the dirt runs from about x=-5 to x=5. A bypass at x less than or equal to 0.05, or x greater than or equal to 0.85, misses the box and stays on dirt.

Do not delete the collider. Do not shrink it in this step.

Tree colliders were not on that center sample from y -6.2 to 2.6. No new collider is proposed.

## Repeated shapes and empty ground

`GrassSoft` is one tile, so the side grass is a flat field. The three variants in the art brief are the fix, after approval, scattered in small groups rather than a checker.

`Tree_Forest_A` and `Tree_Forest_B` share one canopy shape. A third sprite is proposed. Until it exists, do not scale the current trees to fake a new silhouette.

Landscape emptiness is real and is mostly outside the portrait frame. Do not drag the path trees outward to fill it. That would empty the portrait.

## Labels and framing

Measured on the 576×1024 shots. White pixels, rows with more than 12 of them.

`before_camp.png`: CLEAR WAVES sits at about y 9–19. WAVE 1/4 and a mob name share y 45–63. The row y=55 has 106 near-white pixels. A second name sits at y 129–139. The red bar on `label_band_before_camp.png` is that y 45–63 band. The archer name is also cut by the top of the frame (`Goblin Archer Lv.`).

`after_spawn.png`: the wave line is about y 51–63. The next name block is y 181–191, about 118 px below the wave line. That framing does not put the name on the wave text. The camp props are still cropped by the top edge.

`after_landscape.png`: the objective is a small top-center label. The side grass is the large empty region. Names sit next to goblins in the dirt band.

Do not hide names. Do not change the 3 second HP bar. Do not edit `DamagePopup.cs` or `SkillHotbarUI.cs`. A later UI pass can reserve the top 64 px of the portrait view so a name is pushed below WAVE, after this art gate is accepted.

## Read-only baseline

Checked without a scene save and without play mode.

| Check | Result |
|---|---|
| Aren prefab | `Player_Aren.prefab` guid `8e48e32bf488b6241a97ffb626b09e7e` is still referenced by the campaign scene |
| Level 1–4 | Same scene. Camp, Trail, AbandonedCamp, GoblinOutpost |
| F1–F5 | `ClassCombat` still calls `Select(0)` through `Select(4)` on F1–F5 |
| R and Space | `PlayerCombat` still sends both to `TryBufferSwordTap` |
| Canopy alpha | `TreeCanopyOcclusion.coveredAlpha` is 0.4 on the camp component |
| Filter and PPU | Tile metas are `filterMode: 0` and `spritePixelsToUnits: 16` |
| Portrait | Profile test view 576×1024, PPC 144×256, PPU 16 |
| Landscape | Profile test view 1920×1080, PPC 480×270, PPU 16 |

No gameplay script was edited.
