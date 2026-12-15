# Phase 7A — Video reference fidelity

Level 1 only. Stopped here. Phase 7B, Level 5, and Phase 12E were not started.

## 1. Git baseline

Branch `reference_rebuild_r2c`. Working tree was clean before this pass.

```
2f554ad R2C phase 6: aim meteor stars at enemies inside the zone.
0cb5172 R2C phase 6: smoke bomb makes enemies lose the hero.
a79eb1b R2C phase 6: bind the five skill slots to keys 1 through 5.
```

`stash@{0}` was not touched. No push, merge, amend, or reset.

Backup of the campaign scene, taken before the edit: `IncomingAssets/backup_before_phase7a/GameplayPrototype_Phase4Test.unity`.

After the edit, the only gameplay file changed is `Assets/Scenes/GameplayPrototype_Phase4Test.unity`. An editor-only change to `ProjectSettings/EditorBuildSettings.asset` appeared during play and was restored.

## 2. Video and timecodes

The 30 source MP4 files are not in the git project. They are still the delivery set named in `GameReference/R1_Rebuild/CLIP_CATALOG.md`, under the Telegram Desktop download folder. This pass read the contact sheets already extracted from those files (16 frames per clip). No image from the internet was used. Clip 21 is still undecodable. TikTok text, watermarks, and editor UI were not treated as game UI.

The prompt's topic labels do not match every file. What the frames actually show:

| Clip | Gameplay frames used | What they are |
|---|---|---|
| C04 | 0:08.1, 0:11.0, 0:21.3 | Forest, wide dirt, trees. The clip subject is a revive effect, not a ground tutorial. |
| C06 | 0:01.7, 0:08.5, 0:11.9 | Walk, dirt edge, hero low in the frame. Later frames are a minimap and a boss. |
| C19 | 0:08.4, 0:12.9 | Day and night over a tent clearing and tree groups. |
| C24 | 0:01.1, 0:32.3, 0:34.6 | Gameplay forest and a canopy fade. 0:14.5–0:30.1 is the Godot editor and was ignored. |
| C03 | 0:19.2, 0:40.6, 0:57.7 | Slash, stacked damage numbers, xN HITS. 1:06.2 is an inspector and was ignored. |
| C12 | 0:04.9, 0:12.7 | Goblin group in grass. The clip is a treasure event. |
| C20 | 0:13.7, 0:41.2, 0:57.7 | Night camp, archers, hit counter, chief. Subtitles are not UI. |
| C22 | 0:04.8, 0:17.7, 0:33.8 | Day camp, tents, goblin crowd, Cyclops bar. |
| C11 / C26 | 0:32.4 / 0:03.7 | Existing Cyclops reference only. No new boss. |

## 3. Current 9:16 compared with those frames

Played `Assets/Scenes/GameplayPrototype_Phase4Test.unity`, Level 1 Camp.

The scene's aspect component has auto-detect off and is serialized to landscape. A 576×1024 Game view did not switch by itself. Portrait was applied with the existing profile API for the test. That flag was not saved.

Measured portrait: screen 576×1024, pixel-perfect reference 144×256, PPU 16, orthographic size 8, world view 9×16. Point filter and no mipmaps were already the project setting.

Hero body cell on screen was 2×2 world units. The authored body is about 21 pixels tall inside the 32-pixel cell, so about 8 percent of the portrait height. The older catalog estimate for the reference hero is about 7 percent. Close enough that zoom was not changed.

Hero viewport position at the Level 1 start was about (0.50, 0.43).

Ground before the edit: one `GrassSoftTile` field, a dark grass border, and a dirt ribbon 2–5 tiles wide using `DirtM0`–`DirtM7`. 22 trees. 9 flowers and 12 pebbles. No tilemap colliders.

## 4. Gaps

P0: the dirt ribbon read as a straight tiled column in portrait. That is E1. It was edited.

P1: flat repeating grass (E2), trees that sat outside the portrait frame (E3, partly moved), smaller trees than the reference (E4, not resized), camp props missing from the opening view (E6), damage numbers not at the reference size (E9).

P2: hero sits higher than the reference lower-third (E8). Cyclops was not in the Level 1 test (E11).

This is not a 90–100 percent match.

## 5. What changed on Level 1

Only the Camp map inside `GameplayPrototype_Phase4Test.unity`.

- Added 32 dirt cells so the path is a wider bend from about y 5 to y -9, still using `Assets/Art/Tiles` dirt tiles. 67 edge cells were remasked with the existing 4-bit `DirtM` rule. Grass cells were not removed outside that bend. The dark border was left alone.
- Added 14 flower and pebble cells on open grass, using the tiles already on the Details map.
- Moved 14 trees whose x was between 5.5 and 8.2 one step inward by 1.6 units, so the canopy enters the portrait frame. Trunk colliders moved with those objects. The center of the path was left clear.
- No PNG, no script, no LevelFlow, no GameProgress, no combat numbers, no other level map.

## 6. Before / after

Shots: `Docs/ReferenceRebuild/Phase7/P7A_shots/`.

| Shot | Before | After |
|---|---|---|
| Forest / path | `01_hero_forest.png` — narrow tan column, almost no trees | `01b_after_forest.png` — wider jagged path, trees on both sides |
| Under a tree | `03_under_tree.png` | `03b_after_tree.png` — canopy alpha measured 0.40, hero and "Goblin Lv.3" still visible |
| One goblin | `04_combat_one.png` | `04b_after_hit.png` — sword hit, HP 60 to 42 |
| Landscape | not captured before the edit | `07_landscape.png` — 1920×1080, PPC 480×270 |

Rollback: copy the backup scene over `Assets/Scenes/GameplayPrototype_Phase4Test.unity`.

## 7. Still different

- The path is still a road. Reference dirt in C04 is a broad clearing.
- Grass is still one repeating tile. `GrassA`/`GrassB` in the live folder are a lighter set and were not mixed in. `GrassSoft_V1`/`V2` exist only under `Assets/Art/Rebuild/Tiles`, a different folder, and were not cross-wired.
- Inner-corner dirt tiles are not in `Assets/Art/Tiles`, so some diagonal joins stay stepped.
- Trees are still the current sprites. They were not scaled.
- Tents, braziers, and the dense prop layer from C22 are not in the Level 1 opening.
- Damage numbers and xN HITS were not restyled.
- Portrait is not the saved default. Auto-detect is off.

## 8. Art for Claude and Canva

- Grass variation tiles that match the live `GrassSoft` color, in `Assets/Art/Tiles`.
- Inner-corner dirt overlays for that same dirt color, if the Rebuild `DirtIC` set is not approved for this tileset.
- Larger camp props only if a later pass is allowed to place them. Do not redraw existing approved PNGs.

## 9. Tests

| Check | Result |
|---|---|
| Level 1 portrait 576×1024, PPC 144×256, PPU 16 | PASS |
| Level 1 after the Camp edit, path and trees in frame | PASS |
| Canopy fade under the hero, alpha 0.40, hero not hidden | PASS |
| Name + level visible | PASS. Goblin Lv.3 and Goblin Archer Lv.3 |
| Sword damage on one goblin | PASS. 60 to 42 |
| R and skills 1–5 on Aren | PASS. Each `TryCast` returned true on Level 4. Space uses the same sword path and was not pressed as its own key. |
| F1–F5 | PASS. aren, brom, lyra, selene, vex |
| Load Level 2, Level 3, Level 4 | PASS. State Playing. Level 4 opening had Elite Gobriders. |
| Landscape 1920×1080, PPC 480×270 | PASS. After Level 1 applied its own camera bounds, the view stayed inside the ground. |
| Console | PASS for errors. `compilationFailed` false, 0 console errors, 1 warning. The warning was not investigated. |
| HP bar 3 second rule | NOT TESTED as a timed hide. The code shows the bar for 3 seconds after damage. The still did not clearly show the bar. |
| xN HITS, multi-goblin crowd, Cyclops fight | NOT TESTED. Cyclops was not in Level 1 or the Level 4 opening. |
| Victory, Game Over, Retry, Save/Load | NOT TESTED. Save data was not written. |
| Levels 2–4 ground art | NOT TESTED beyond load. They were not edited. |

## 10. Files

- Changed: `Assets/Scenes/GameplayPrototype_Phase4Test.unity`
- Added: this report, `P7A_DIFFERENCE_MATRIX.csv`, and `P7A_shots/`
- Backup: `IncomingAssets/backup_before_phase7a/`
- Not committed.

## 11. Phase 7B, not started

1. Approve or reject a grass-variant set that matches live `GrassSoft`, then scatter it on Camp only.
2. Approve inner-corner dirt tiles, then remask Camp corners.
3. Decide whether tents and braziers already in the project may be placed on Level 1 without moving spawns.
4. Separate visual pass for damage-number size and the hit counter. No combat-number changes.
5. Only after Level 1 is accepted, repeat the same ground pass on Level 2. Do not batch all levels.
6. Leave Level 5, Phase 12E, and `BossWarlordController` paused.
