# P7C.6B — Tree visual fidelity

Branch `reference_rebuild_r2c`, HEAD `2f554ad`. Stash `stash@{0}` untouched. No commit, push, reset, or merge.

Result: **PARTIAL / NEEDS ART**. No tree was moved. `Tree_Forest_A` and `Tree_Forest_B` are one silhouette in two greens, so a shuffle does not add a new crown.

## 1. Git baseline

HEAD is `2f554ad`, then `0cb5172`, then `a79eb1b`. The scene file was already dirty from earlier Phase 7 work. This phase did not save a new scene edit. After play mode the scene was not dirty.

## 2. References

MP4 files were not decoded. Frames come from the contact sheets:

- `Docs/ReferenceRebuild/R0/contact_sheets/sheet_04.png` — C04 0:08.1 and 0:21.3
- `Docs/ReferenceRebuild/R0/contact_sheets/sheet_19.png` — C19 0:08.4 and 0:12.9
- `Docs/ReferenceRebuild/R0/contact_sheets/sheet_24.png` — C24 0:01.1, 0:32.3, and 0:34.6

No web stand-in was used. Subtitles and the TikTok mark were ignored. The sheets show several canopy sizes and rounder crowns. The camp uses one oval.

## 3. Inventory

Level 1 scene, edit mode:

- 70 trees. 35 `Tree_Forest_A`, 35 `Tree_Forest_B`. No other tree sprite.
- Each has `TreeCanopyOcclusion`, `SpriteSorter`, and a trunk `BoxCollider2D` about 0.50–0.55 by 0.40.
- Sorting layer Default. Y sort is the shared `SpriteSorter`.
- PPU 16. `Tree_Forest_A` sprite width is 62. Canvases were not scaled.
- `coveredAlpha` stays 0.40. The script fades the child `Canopy` only. The trunk renderer stays at alpha 1.

A and B were compared as images. Both are the same stacked oval and brown trunk. B is a lighter green. That is a recolor, not a second silhouette.

## 4. Before / after

No position was kept, so there is no after layout. The shots are the current camp:

- `P7C6B_shots/spawn_portrait.png`
- `P7C6B_shots/camp_portrait.png`
- `P7C6B_shots/path_portrait.png`
- `P7C6B_shots/hero_under_tree.png`
- `P7C6B_shots/goblin_under_tree.png`
- `P7C6B_shots/landscape_camp.png`
- `P7C6B_shots/landscape_forest.png`

Portrait 576×1024, ortho 8. Landscape 1920×1080, ortho 8.44. The clearing, the horn tent door, and the campfire stay readable. The repeated crown is the visible gap.

## 5. Positions

None. A small cluster move was considered for the right-hand column near x=4.7. Those trees are already the same stamp, so sliding them would not change the silhouette and could close the lane. The left trees already sit at different depths around the tent. Landscape empty grass is outside the portrait frame. Pulling trees out to fill it would empty the portrait. That move was not made.

## 6. Occlusion

Method: position set, then read the canopy `SpriteRenderer` alpha.

| Case | Alpha |
| --- | --- |
| Hero at `(-4.30, 2.50)`, on the trunk of the tree at `(-4.30, 2.40)` | Canopy 0.40. Trunk stayed 1. |
| Hero moved to the lane `(0.20, 2.40)` | That canopy returned to 1.00 |
| Archer left at the same trunk feet | Canopy stayed 1.00. The enemy test looks for a collider inside the canopy bounds, and the trunk-feet collider sits below that box |
| Archer moved to `(-4.30, 4.00)`, body inside the crown | Canopy 0.40 |

Attack, sword, and VFX under the crown were not run. No second occlusion script was added.

## 7. Sorting and colliders

Trunk boxes stay about half a unit wide. They were not resized. The center lane x=0.2 was not given a new tree. Door and campfire were not covered by a moved tree, because nothing moved.

## 8. Labels

`EnemyWorldUI` was not edited. Three mobs pinned under the portrait top HUD, same spots as 7C.6A: `pairs=0 px=0`. A live damage number on that group: `pops=1 namePairs=0 hud=0`. Six-mob and ten-mob sandbox were not opened. HP-bar hide and stun/bleed icons were not run.

## 9. Level 1

| ID | Result |
| --- | --- |
| T1 Level 1 wave 1 | PASS, method call |
| T2 Spawn to camp | PASS as position sets. Keyboard NOT TESTED |
| T3 Around the campfire | NOT TESTED |
| T4 Around the horn tent | NOT TESTED as a path. The tent was not moved |
| T5 Goblin approach | NOT TESTED. AI was turned off for the pinned shots |
| T6 Occlusion 0.40 | PASS for the hero, and for an archer whose body is inside the crown |
| T7 Attack under the crown | NOT TESTED |
| T8 Names | PASS `Goblin Lv.3`, `Goblin Archer Lv.3` |
| T9 HP bar 3 seconds | NOT TESTED |
| T10 Popup vs label | PASS one spawned number, `namePairs=0` |
| T11 Status icons | NOT TESTED |
| T12–T16 Kits, keys, skills, victory, Game Over | NOT TESTED |
| T17 Portrait | PASS shots |
| T18 Landscape | PASS shots |
| T19 Level 2–4 load | NOT TESTED. Starting those levels was not run |
| T20 Console | PASS. Live console after play stop had 0 errors |

## 10. Aspects

Portrait shows a framed clearing and repeated side crowns. Landscape shows the same crowns with a wide grass field on both sides. Filling that field with the current trees would thin the portrait, so it was left empty.

## 11. Verdict

**PARTIAL / NEEDS ART.** The camp is readable. The missing piece is a third canopy, not another shuffle.

## 12. Missing asset

`Tree_Forest_C` is not in the project. Do not import it until the art is approved. Do not overwrite A or B.

Proposed spec: new PNG, canvas 80×72, PPU 16, pivot bottom-center, point filter, no mipmaps. Rounder crown than the 62 px oval. Trunk at the bottom. Palette stays with the current greens and brown trunk. No purple editor outline. Canopy renderer stays separate from the trunk collider so `TreeCanopyOcclusion` can fade only the crown at alpha 0.40.

English prompt for a later art pass:

```
Create a NEW canopy sprite Tree_Forest_C.png on an 80x72 canvas. Do not overwrite Tree_Forest_A.png or Tree_Forest_B.png.
Transparent background. Pixel art. A rounder canopy than the existing 62px oval, with a short brown trunk at the bottom center.
Use the same green and brown family as the current forest trees. No purple outline, no drop shadow, no blur, no anti-alias.
PPU 16, pivot bottom-center, point filter.
```

## 13. Files

No scene, prefab, or PNG change. Added:

- `Docs/ReferenceRebuild/Phase7/P7C6B_TREE_VISUAL_REPORT.md`
- `Docs/ReferenceRebuild/Phase7/P7C6B_VISUAL_DIFF.csv`
- `Docs/ReferenceRebuild/Phase7/P7C6B_shots/`

A copy of the scene and the two tree prefabs was stored at `IncomingAssets/backup_before_phase7c6b/` before play mode. It matches the scene that was already on disk.

## 14. Rollback

Nothing to revert in the scene. Deleting the `P7C6B` docs and the backup folder removes this phase's output.

## 15. Next step

Approve or reject `Tree_Forest_C` before any new tree PNG is imported. Do not start a Level 2–4 visual pass, Level 5, or Phase 12E from this result.
