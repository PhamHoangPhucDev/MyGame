# P7D.1A — Level 2 trees and path

Result: **PASS** for this tree pass. C25 is a style reference only, not a Forest Trail layout. No 90–100% claim.

## 1. Git

Branch `reference_rebuild_r2c`. HEAD `2f554ad`, then `0cb5172`, then `a79eb1b`. `stash@{0}` untouched. No reset, clean, merge, amend, commit, or push.

Backup: `IncomingAssets/backup_before_phase7d1a/GameplayPrototype_Phase4Test.unity`.

## 2. Where the trail comes from

`CreateRuntimeLevel2` in `LevelFlow.cs` only builds the level config: title, spawn (0.20, −7.50), exit (0.30, 8.20), four waves, Wave 1 = 2 goblins and 1 archer. It does not spawn trees.

The trees are scene objects under `LevelMaps/Trail/TrailProps`. Trail starts inactive and is switched on by `LevelMapController`. Editing those objects and saving the scene is what Level 2 loads. Nothing rebuilds them in Play.

The six small path trees were scene objects, sprite TreeA/TreeB/TreeC, scale 1, `SpriteSorter` only. No box and no `TreeCanopyOcclusion`.

The eight outer trees were already prefab instances of `Tree_Forest_A` and `Tree_Forest_B`, with a foot box and canopy script. They stay where they were.

## 3. Inventory

Path, before: TreeA ×2, TreeB ×2, TreeC ×2, plus bush, rock, and stump.

Path, after: one `Tree_Forest_A`, one `Tree_Forest_B`, one `Tree_Forest_C_Compact`, and the three small trees that were not replaced (TreeC, TreeB, TreeC).

Outer eight trees: not moved. Ground cell count stays 999. Camp, AbandonedCamp, and GoblinOutpost sprite counts were the same after the save. Scene was not dirty after leaving Play.

## 4. What moved

| Before | After | Position |
| --- | --- | --- |
| TreeA, no collider | `Tree_Forest_A` | (−4.20, −6.20) |
| TreeB, no collider | `Tree_Forest_B` | (4.50, −5.00) |
| TreeA, no collider | `Tree_Forest_C_Compact` | (4.60, 0.80) |

Scale stayed 1. No PNG, no shared-prefab edit, no 80×72 Tree C, no horn tent, no ground repaint, no exit edit.

## 5. Prefab, sorting, collider

GUID A `8f9a94f7dbe70de46ab25cbc0dc2971a`, B `3c8f71fac4a82f14680090b13a817034`, Compact `54e01de7041bc764d8f4f999a441f034`.

Each instance has `SpriteSorter`, `TreeCanopyOcclusion`, a canopy child, and a solid foot box. Runtime boxes, not the whole crown:

- A: 1.36×0.83, offset (0, 0.42)
- B: 1.18×0.69, offset (0, 0.35)
- Compact: 1.40×0.55, offset (0, 0.28)

None of those boxes is a trigger.

## 6. Occlusion

On the new A: hero away 1.00, hero under 0.40, hero away again 1.00. Trunk stayed 1.00.

On the compact: away 1.00, under 0.40, away 1.00. Trunk 1.00.

A goblin held under the A crown, off the foot box, also set the canopy to 0.40. The name stayed readable. That hold was play mode only. The controller was turned back off by stopping Play. It was not saved.

## 7. Before / After

Same portrait 576×1024, ortho 8, PPC 144×256, and the same hero points. Landscape 1920×1080, ortho 8.44, camera (0.20, −3.56) at the spawn.

Shots: `Docs/ReferenceRebuild/Phase7/P7D1A_shots/`.

`before_01` through `before_06` are the old trees. `after_01` spawn, `after_02` path, `after_03` combat, `after_04` hero under the crown, `after_05` mob under the crown, `after_06` exit, `after_07` landscape, `after_08_compare` the two new south trees. None of the after environment shots is the main menu or Game Over.

## 8. What changed on screen

The south portrait now has two full crowns beside the dirt, and the mid path has the shorter lobed compact next to an old small tree. The path center stays open. This matches the Level 1 tree language and the round crowns in C25. It is not a traced Level 2 map.

## 9. Path

Overlap circles of radius 0.3 along x=0.2 from y −7.5 to 8.2 hit a goblin, not a tree. The spawn overlap was the hero hurtbox. The exit overlap was the gate trigger. Spawn and the exit marker were not given a new trunk.

## 10. Enemies

METHOD_CALL `StartLevelByNumber(2)`. Wave 1/4, three scouts. Goblins closed on the hero. The archer fired. Hero HP fell from 400 to 140 across the shot tour. That is enemy damage, not a key press.

Hero hitting an enemy: NOT TESTED. No keyboard injection. No change to AI, damage, or waves.

## 11. Aspects

Portrait and landscape both showed L2, Wave 1/4, and the new trees. Camera zoom was not edited.

## 12. Gate

PASS for the three-tree swap. Level 1, 3, and 4 were not edited. `groundTruth.consoleErrors` was 0 after Play. Older GUID lines in the console buffer are from earlier sessions.

## 13. Files

Changed: `Assets/Scenes/GameplayPrototype_Phase4Test.unity`.

Added: this report, the matrix, the shots, and the backup scene. Prefabs and scripts were not edited.

## 14. Rollback

Copy `IncomingAssets/backup_before_phase7d1a/GameplayPrototype_Phase4Test.unity` back over the campaign scene.

## 15. Still open

Three small path trees still have no foot box and no canopy fade: (−4.80, −1.50), (−4.40, 3.50), (4.20, 5.50). Bush, rock, and stump are still unblocked sprites on the grass. Grass variation and the exit marker were not part of this pass. A and B are still the same oval in two greens. The compact is the second silhouette. No dedicated Forest Trail clip, so this is not a fidelity score.
