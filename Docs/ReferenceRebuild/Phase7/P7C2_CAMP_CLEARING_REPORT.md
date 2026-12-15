# Phase 7C.2 — Goblin camp clearing

Stopped here. Phase 7C.3, Level 5, and Phase 12E were not started. No commit and no push.

The result is still not a 90–100 percent match to the clips. The south approach is still a road. The camp cluster is easier to read than the before shot.

## 1. What still differs from the clips

Compared with contact sheets `sheet_04.png`, `sheet_19.png`, and `sheet_22.png`, plus `REF_GROUND_grass_dirt.png`, `REF_CAMP_tent.png`, and `REF_CAMP_brazier.png`. The MP4 files were not decoded.

C04 0:08.1 and 0:21.3 are a wide dirt clearing with a scalloped grass edge. Camp is still a dirt column that widens near the tents. The new edge steps are one or two tiles. Inner corners are still square because `DirtIC` is not approved and was not imported.

C19 0:08.4 and C22 0:04.8 put a horned tent and a brazier in an open camp. This level still uses `TentA` and `TentB`. The brazier is in the clearing, with barrels on either side instead of stacked on it.

## 2. What changed

Scene only: `Assets/Scenes/GameplayPrototype_Phase4Test.unity`, Camp `ForestGrid/Ground` and four `ForestProps` transforms. Colliders moved with those objects. No collider was removed.

Dirt, using live `Dirt` / `DirtM` only. Core cells x = -1, 0, and 1 stay dirt from y = -9 through y = 6.

| Change | Cells |
|---|---|
| Added, then kept | 12 net. Shoulders on the south road and a wider north lip |
| Cut back to GrassSoft | 10, including three one-cell specks that did not touch the main dirt |

Props:

| Object | Before | After |
|---|---|---|
| Flag | (-0.40, 4.25) | (-3.35, 4.15) |
| North tent | (2.45, 5.50) | (2.70, 4.35) |
| East barrel | (1.20, 3.55) | (1.85, 3.15) |
| West barrel | (-0.75, 3.40) | (-1.55, 3.15) |

Campfire stayed at (0.45, 3.35). Hero spawn (0.2, -6.2) and exit (0.2, 8) were not edited. Waves were not edited. Trees were not moved or scaled.

## 3. Before and after

Same cameras. Portrait 576×1024, ortho 8. Landscape 1920×1080, ortho 8.44.

Shots in `Docs/ReferenceRebuild/Phase7/P7C2_shots/`:

| View | Before | After |
|---|---|---|
| Spawn | `before_spawn.png` | `after_spawn.png` |
| Camp | `before_camp.png` | `after_camp.png` |
| Approach | `before_approach.png` | `after_approach.png` |
| Under a tree | `before_tree.png` | `after_tree.png` |
| Landscape | `before_landscape.png` | `after_landscape.png` |

The spawn pair shows the flag off the brazier, the north tent lower in the frame, and barrels left and right of the fire. The dirt edge steps. It does not become the C04 clearing. The difference is visible. It was kept.

`victory.png` is the Level 1 complete panel after four waves.

## 4. Path and colliders

Center samples at x = 0.2 from y = -6.2 to 5.5 hit only the campfire, at y = 3.4 and y = 3.8. Box is still x 0.175–0.725, y 3.335–3.685.

A sample at x = 1.15 beside the fire did not hit the east barrel or the campfire. A sample at x = -0.7 did not hit the west barrel. Goblins were standing in those circles. The hero can pass either side of the fire.

## 5. Combat

No combat script was edited in this pass.

One archer went from 60 to 42. Name stayed `Goblin Archer Lv.3`. The HP bar was on at the hit and off about four seconds later. Names on the other two on-screen goblins stayed. One popup reported `namePairs=0`.

`ClassCombat.Select(0)` through `Select(4)` returned Aren, Brom, Lyra, Selene, Vex. That is a method call, not an F-key press. R and Space were not pressed.

A goblin was 0.56 units from the hero after the hero was placed at (0.2, 0.5). They are reaching the hero. A full path bake was not run.

Canopy alpha under the south-west tree was 0.40 before and after.

## 6. Portrait and landscape

Both pairs above. Zoom was not changed. Portrait was not saved as the default.

## 7. Tests

| Check | Result |
|---|---|
| Hero spawn (0.2, -6.2) | PASS. Config still reads that point |
| Spawn into the camp | PASS for the center lane. Only the campfire intersects x = 0.2 |
| Walk around the campfire | PASS. Side samples missed the barrels and the fire |
| Goblin and archer reach the hero | PASS. One goblin closed to 0.56. Names stayed |
| Tree occlusion 0.40 | PASS |
| Name + level | PASS |
| HP bar about 3 seconds | PASS for that hit |
| Damage popup | PASS for that one spawn. `namePairs=0` |
| Aren and the five kits | PASS as `Select(0..4)`. Keys were not pressed |
| Four Level 1 waves | PASS. State became Victory on wave 4/4 |
| Victory panel | PASS. `victory.png` shows LEVEL COMPLETE |
| Game Over | NOT TESTED. `DebugKillHero` left the hero alive. A direct 9999 was rejected |
| Retry | PASS from the victory panel. State returned to Playing |
| Portrait 576×1024 | PASS |
| Landscape 1920×1080, ortho 8.44 | PASS |
| Level 2, 3, 4 | PASS as a load. Trail, AbandonedCamp, GoblinOutpost. Not edited |
| Console | PASS for new errors. `consoleErrors` 0. The buffer still holds 1 older error |

Stored scores after victory still read unlocked 5, L1 1174/40/3/14.52, L2 832/22/3/21.49, L3 1037/30/3/21.13, L4 953/16/3/7.52.

## 8. Art still missing

Grass variants that match `GrassSoft`, inner-corner overlays that match #A88E60, `Tent_GoblinHorn`, and a third tree canopy. None of those were drawn. The stepped dirt edge stays NEEDS ART.

## 9. Git

Branch `reference_rebuild_r2c`. HEAD `2f554ad`. `0cb5172` and `a79eb1b` are untouched. `stash@{0}` was not touched.

This pass edits the campaign scene only. `DamagePopup.cs` and `SkillHotbarUI.cs` stay dirty from Phase 7B and 7B.2. They were not opened.

## 10. Rollback

Copy `IncomingAssets/backup_before_phase7c2/GameplayPrototype_Phase4Test.unity` over `Assets/Scenes/GameplayPrototype_Phase4Test.unity`.
