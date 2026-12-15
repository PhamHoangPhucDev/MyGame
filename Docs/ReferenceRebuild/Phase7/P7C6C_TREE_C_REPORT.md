# P7C.6C — Tree_Forest_C

Result: **PARTIAL**. The new sprite is a real third silhouette and the occlusion split works. It was not kept in Level 1. One 80×72 crown fills the portrait combat frame, so the three trial swaps were discarded and the scene was reloaded from disk.

Canva was not connected. The sprite was drawn on the pixel grid with System.Drawing. No large image was scaled down. No MP4 was opened.

## 1. Baseline / Git

- HEAD `2f554ad`. Stash `stash@{0}` untouched (`r1-pre-sandbox-wip`).
- `0cb5172` and `a79eb1b` were not moved. No reset, clean, merge, amend, commit, or push.
- Backup before any edit: `IncomingAssets/backup_before_phase7c6c/` (scene, Tree_Forest_A prefab, Tree_Forest_B prefab).
- Scene after this phase: `GameplayPrototype_Phase4Test`, not dirty from the trial. 70 trees. The three trial spots are back to Tree_Forest_A at (−4.70, 8.50), Tree_Forest_A at (4.70, 1.20), Tree_Forest_B at (−4.60, −0.60).
- Live console after the play stop: `consoleErrors = 0`. Older GUID and vector3Value lines in the console buffer are from earlier sessions.

## 2. Reference analysis

MP4 was not opened. The comparison uses the contact sheets already in the project (`Docs/ReferenceRebuild/R0/contact_sheets/sheet_04.png`, `sheet_19.png`, `sheet_24.png`) and the live Tree_Forest_A / B sprites.

C04 and C19 show mixed crown sizes around a dirt clearing and a looser group behind the horned tent. C24 shows rounder crowns and the hero readable through a faded crown. A and B are the same tall egg, 62×78 and 54×68, PPU 16. At portrait ortho 8 the egg is about 3.9 units wide. A crown near 5 units wide covers most of the 9-unit-wide portrait view.

## 3. Tree_Forest_C asset

`Assets/Art/GoblinCampPhase4/Tree_Forest_C.png`

- 80×72, PPU 16, pivot bottom center (40, 0), Point, no mipmaps, compression off, alpha only 0 or 255.
- GUID `c76c1000e4d64f2a9c8e1d5b6a700001`.
- Wide lobed crown: main dome, left lobe, right lobe, top cap. Short trunk in the bottom 20 rows, which is the cut `TreeCanopyOcclusion.TrunkPixels(72)` already uses.
- No purple outline and no painted ground ellipse. The prefab keeps the same ContactShadow child A already uses.
- 1× and 6× previews: `P7C6C_shots/tree_c_1x.png`, `tree_c_6x.png`.

## 4. Palette / pixel QA

No new hex. Every opaque pixel is one of Tree_Forest_A’s colors:

| Role | Hex |
| --- | --- |
| Outline | `#3A4651` |
| Deep leaf | `#566C72` |
| Mid | `#70929D` |
| Leaf | `#70A39A` |
| Light | `#7EBD9E` |
| Highlight | `#8FCBAB` |
| Wood / dark / lite | `#9A5A48` / `#6E3D34` / `#BF7A5E` |

Opaque count 2226. Checker was removed. Leaf masses are large clumps, not the speckle of A. The underside is a flat dark shelf. That is the main art gap next to A/B.

## 5. Canopy / trunk

The existing `TreeCanopyOcclusion.Awake` splits the one PNG. Bottom 20 px become the trunk sprite (measured 80×20). The canopy child sits at local y = 1.25. The master sprite is not also rendered.

Measured on the trial instance at (4.70, 1.20):

| Case | Canopy | Trunk |
| --- | --- | --- |
| Hero outside (1.0, 0.4) | 1.00 | 1.00 |
| Hero under the crown (4.70, 3.20) | 0.40 | 1.00 |
| Hero leaves | 1.00 | 1.00 |
| Goblin kinematic inside the crown (4.70, 3.20) | 0.40 | 1.00 |
| Goblin kinematic at the trunk feet (4.70, 1.45) | 0.40 | 1.00 |

The feet case fades on C. The canopy sprite is a full 80 px rectangle, so the overlap box is 5 units wide and the feet-x test treats the trunk column as covered once the mob collider touches that box. This is the same occlusion rule as 7C.6B. It was not rewritten. On A, a mob whose collider sits below the canopy box does not fade the crown. On C the wider rect makes the trunk-feet case fade.

## 6. Prefab / sorting / collider

`Assets/Art/GoblinCampPhase4/Prefabs/Tree_Forest_C.prefab` is a copy of A. A and B prefabs and PNGs were not edited.

`TreeCanopyOcclusion` sizes the foot box from the full texture width. On C that would be 1.75 × 0.69, wider than A’s runtime box (1.36 × 0.83). `Assets/Scripts/World/TreeForestCFoot.cs` runs only on this prefab, after the split, and sets the box back to A’s runtime trunk: size (1.356, 0.825), offset (0, 0.42). Play measurement on all three trial instances was `box(1.36, 0.83)`. Sorting stays on `SpriteSorter`. No canopy-wide collider.

## 7. Instances tried, then removed

Three existing trees were replaced in the open scene, not saved:

- A (−4.70, 8.50), behind the horn tent
- A (4.70, 1.20), right of the path
- B (−4.60, −0.60), left of the path

After the portrait review the scene was reloaded from disk. `dirty=false`, Tree C count 0, tree count 70. The three originals above are back.

## 8. Before / after

Before frames were taken before the swap, but the main menu was still up, so PLAY / LEVEL SELECT cover the center. After frames were taken after `PlayFromMenu(false)`, Wave 1/4, menu hidden.

The useful comparison is `after_spawn_portrait.png` and `artgate_path_tree.png` against `tree_c_6x.png` and the live A/B eggs. The lobed crown is clearly wider and flatter than A. In the 576×1024 view that one crown covers the upper half of the frame, including mob names (Goblin Lv.3, Goblin Archer Lv.3). The dirt lane stays visible to the left. The hero under the faded crown is readable in `after_hero_under_tree.png`. Landscape camp still shows the horn tent door; the tree at y = 8.50 is cropped by the top of the frame.

That is not a better gameplay picture. The clearing and the mob labels lose more than the silhouette variety gains.

## 9. Tree occlusion

T1–T4 and the in-crown mob case passed on the trial tree (section 5). Trunk alpha stayed 1. Sword, VFX, and a real attack under the crown were **NOT TESTED** (no real key injection). Name labels stayed readable on top of the faded crown in the portrait shot. Damage popup vs name is in section 10. Sorting was the existing SpriteSorter; no change.

## 10. HUD regression

No edit to `EnemyWorldUI` or `DamagePopup`.

- Three on-screen mobs: `SampleHudOverlap` = `on=3 pairs=0 px=0`.
- Same frame: `DamagePopup.Spawn` then `SampleOverlap` = `pops=1 labels=3 namePairs=0 blockPairs=0 outside=0 hud=0`.
- Sandbox 6 and 10, HP bar held for 3 seconds, and status icons: **NOT TESTED**.

## 11. Level QA

Level 1 did start from the menu (Wave 1/4, hero spawn (0.2, −6.2), portrait 576×1024 ortho 8, landscape 1920×1080 ortho 8.44). Walking the whole path, the campfire loop, tent loop, approach AI, full waves, victory, and game over/retry were **NOT TESTED**. Level 2–4 were not opened. No new console errors.

## 12. PASS / PARTIAL / FAIL

**PARTIAL.**

The asset is a distinct silhouette in the A/B palette, and the canopy fade works. It does not pass the frame test: at the approved 80×72 size, one tree covers the portrait combat view. The scene was put back.

## 13. Files changed

Kept for review, not placed in the level:

- `Assets/Art/GoblinCampPhase4/Tree_Forest_C.png` and `.meta`
- `Assets/Art/GoblinCampPhase4/Prefabs/Tree_Forest_C.prefab` and `.meta`
- `Assets/Scripts/World/TreeForestCFoot.cs` and `.meta`
- `Docs/ReferenceRebuild/Phase7/P7C6C_TREE_C_REPORT.md`
- `Docs/ReferenceRebuild/Phase7/P7C6C_shots/`
- `IncomingAssets/backup_before_phase7c6c/`

Not changed: Grass, dirt corners, Tent_GoblinHorn, the flag, combat, EnemyWorldUI, DamagePopup, hero, Level 2–4, Tree_Forest_A/B.

## 14. Rollback

The level scene does not need a rollback. To drop the unused art as well, delete the PNG, its meta, the C prefab, its meta, and `TreeForestCFoot.cs`.

## 15. Remaining gap vs the clips

C04 / C19 / C24 still want several crown sizes in one view, with the hero small under a round crown. A and B are still one egg. C is a wider third shape, but 5 units wide is too much for the 9:16 camera. Next art pass should keep the lobed outline and the same nine colors, and shrink the canvas to about 64×56 so the crown stays near A’s width. Do not place that smaller sprite until it is checked in the portrait gameplay camera first.
