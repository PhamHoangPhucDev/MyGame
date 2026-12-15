# P7C.6C.1 — Compact Tree C

Result: **PASS** for one Level 1 tree.

`Tree_Forest_C_Compact` is a shorter lobed crown, 64×56. It replaces the Tree_Forest_A at (4.70, 1.20), on the right edge of the path. Tree count stays 70. The 80×72 Tree_Forest_C is unchanged and is not placed.

Canva was not connected. The sprite was drawn on the 64×56 pixel grid. The 80×72 file was not scaled. No MP4 was opened.

## 1. Git baseline

- HEAD `2f554ad`. Log: `2f554ad`, `0cb5172`, `a79eb1b`.
- `stash@{0}` untouched.
- No reset, clean, merge, amend, commit, or push.
- Backup: `IncomingAssets/backup_before_phase7c6c1/` (scene, Tree_Forest_C.png, Tree_Forest_C.prefab, TreeForestCFoot.cs).
- Live console after the play stop: `consoleErrors = 0`. Older GUID lines in the buffer are from earlier sessions.

## 2. Old C vs compact

Reference reading used the contact sheets, not the MP4s: `sheet_04.png` (C04 0:08.1), `sheet_19.png` (C19 0:08.4), `sheet_24.png` (C24 0:01.1, 0:32.3, 0:34.6). Those frames show round crowns of mixed size, a short trunk, and open ground around the hero. A and B are still one tall egg.

| | A | B | C 80×72 | Compact |
| --- | --- | --- | --- | --- |
| Canvas | 62×78 | 54×68 | 80×72 | 64×56 |
| World size | 3.9×4.9 | 3.4×4.3 | 5.0×4.5 | 4.0×3.5 |
| Shape | tall egg | same egg | wide shelf crown | three round lobes |

The old underside was a flat dark bar. Compact’s dark pixels follow the bottom of each lobe. The trunk is the bottom 16 rows, because `TrunkPixels(56)` is 16, not 20. The center of the first leaf row sits on that trunk (`touch=true`). Side-by-side: `P7C6C1_shots/compare_abc_compact_4x.png`. Native: `compact_1x.png`.

## 3. Palette

No new hex. Opaque 1520. Alpha is only 0 or 255. Bad colors: 0.

`#3A4651` `#566C72` `#70929D` `#70A39A` `#7EBD9E` `#8FCBAB` `#9A5A48` `#6E3D34` `#BF7A5E`

## 4. Canopy, trunk, collider

Prefab `Tree_Forest_C_Compact.prefab` is a copy of A with the sprite swapped. A and B were not edited. `TreeForestCFoot` is not on this prefab.

`TreeCanopyOcclusion` splits the PNG in Awake. Measured trunk slice 64×16, canopy child at local y = 1.00. Children: ContactShadow and Canopy. The master is not drawn a second time.

The foot box comes from the existing width formula: 64/16×0.35 = 1.40, height 16/16×0.55 = 0.55, offset (0, 0.28). Play read: `box(1.40, 0.55)`. A’s runtime box is 1.36×0.83. Compact is not wider in a way that blocks the path, so the extra foot script is not needed and was not added. A/B colliders are unchanged. No canopy-wide collider.

| Case | Canopy | Trunk |
| --- | --- | --- |
| Hero outside (4.70, −1.60) | 1.00 | 1.00 |
| Hero under (4.70, 2.50) | 0.40 | 1.00 |
| Hero leaves | 1.00 | 1.00 |
| Goblin kinematic inside (4.70, 2.60) | 0.40 | 1.00 |
| Goblin moved beside (2.00, 1.30) | 1.00 | 1.00 |

## 5. Before / after

Both frames are Level 1, Wave 1/4, main menu closed, portrait 576×1024, ortho 8.

Decisive pair, same hero (4.70, −1.60) and same camera (1.40, 0.00):

- `before_portrait_tree.png` — Tree_Forest_A egg
- `after_portrait_tree.png` — compact lobes

The archer name sits above the shorter crown. The dirt lane, cauldron, and horn tent are the same. An earlier pair (`before_portrait.png`, `after_portrait.png`) used hero (4.00, 0.50) and camera (0.70, 0.00); the crown was cropped by the right edge, so that pair is not the gate.

Also: `hero_under_compact.png`, `goblin_beside_compact.png`, `camp_portrait.png`, `after_landscape.png`.

`after_landscape.png` was recaptured after the Game Over panel was hidden. The hero had died while standing in the goblins for the under-crown test. That panel is not in the saved shot.

## 6. What was kept

One replacement. Total trees 70.

- Kept: Tree_Forest_A at (4.70, 1.20) → `Tree_Forest_C_Compact`
- Not swapped: A (−4.70, 8.50), B (−4.60, −0.60), and every other tree

A second spot was not added. The first spot already passed, and the hero was dead before another matched pair could be shot.

## 7. Combat and labels

In the matched portrait pair the compact crown does not cover the lane or the archer label. The horn tent and campfire are outside this tree. Landscape shows the same: the lobed crown is on the right grass, the path stays open.

HUD at three mobs, same frame as one popup: `SampleHudOverlap` `on=3 pairs=0 px=0`. `DamagePopup.SampleOverlap` `pops=1 namePairs=0 blockPairs=0 hud=0`.

## 8. Occlusion

Section 4. Trunk stayed at 1.00. Sword and VFX under the crown were **NOT TESTED**.

## 9. Gameplay regression

No edits to combat, AI, HUD, grass, dirt, tent, flag, or hero.

- Level 1 wave start: seen, Wave 1/4.
- Portrait and landscape cameras: seen.
- Walking the full path, victory, and clicking Retry: **NOT TESTED**.
- Game Over panel did appear when the hero died during the stand-under test. Retry was not used.
- HP bar held for 3 seconds, status icons, sandbox 6 and 10: **NOT TESTED**.
- Real R / Space / F1–F5: **NOT TESTED**.
- Level 2–4 were not opened.

## 10. PASS / PARTIAL / FAIL

**PASS** for this one tree.

The portrait frame at the path edge is clearer than the egg it replaced: a third silhouette, a shorter crown, and the mob name stays readable. This is not a claim about the whole forest matching C04/C19/C24.

## 11. Files changed

- `Assets/Art/GoblinCampPhase4/Tree_Forest_C_Compact.png` and `.meta`
- `Assets/Art/GoblinCampPhase4/Prefabs/Tree_Forest_C_Compact.prefab` and `.meta`
- `Assets/Scenes/GameplayPrototype_Phase4Test.unity` (one instance)
- `Docs/ReferenceRebuild/Phase7/P7C6C1_COMPACT_TREE_REPORT.md`
- `Docs/ReferenceRebuild/Phase7/P7C6C1_shots/`
- `IncomingAssets/backup_before_phase7c6c1/`

Not changed: Tree_Forest_A/B, the 80×72 Tree_Forest_C, `TreeForestCFoot.cs`, grass, dirt, tent, flag, DamagePopup, EnemyWorldUI, combat, AI, LevelFlow, hero.

## 12. Rollback

Restore `IncomingAssets/backup_before_phase7c6c1/GameplayPrototype_Phase4Test.unity` over the scene. That removes the one compact instance and leaves 70 A/B trees. Delete `Tree_Forest_C_Compact.png`, its meta, the compact prefab, and its meta if the art should go too. The 80×72 Tree C stays either way.
