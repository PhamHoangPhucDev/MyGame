# Phase 7C — Level 1 forest and camp

Stopped here. Level 2–4 were only loaded. Level 5, Phase 12E, and a commit were not started.

## 1. Git baseline

Branch `reference_rebuild_r2c`. HEAD is `2f554ad`. The two commits under it are `0cb5172` and `a79eb1b`. `stash@{0}` was not touched. No reset, clean, amend, merge, or push.

Phase 7A–7B.2 stay uncommitted. This pass does not edit `DamagePopup.cs` or `SkillHotbarUI.cs`.

Backup of the scene before the edit: `IncomingAssets/backup_before_phase7c/GameplayPrototype_Phase4Test.unity`.

## 2. Reference

The 30 source MP4 files are still in the Telegram Desktop download folder named by `GameReference/R1_Rebuild/CLIP_CATALOG.md`. This machine has no ffmpeg, so no new frame was extracted. The comparison uses the existing contact sheets and these crops: `REF_GROUND_grass_dirt.png`, `REF_CAMP_tent.png`, `REF_CAMP_brazier.png`, `REF_TREE_ingame.png`.

| Clip | Timecode | What was used |
|---|---|---|
| C04 | 0:08.1, 0:11.0, 0:21.3 | Wide dirt with a jagged grass edge, trees around it |
| C06 | 0:01.7, 0:08.5 | Hero walking a dirt edge |
| C19 | 0:08.4, 0:12.9 | Tent clearing and tree groups |
| C22 | 0:04.8, 0:17.7 | Day camp: horned tent, brazier, goblins |
| C24 | 0:01.1, 0:32.3, 0:34.6 | Forest play and canopy fade. The Godot editor stretch of C24 was ignored |

## 3. Asset inventory

All of these are PPU 16, point filter, no mipmaps. Tile size is the sprite rect.

| Name | Path | Size | Palette vs live GrassSoft / Dirt | Status |
|---|---|---|---|---|
| GrassSoft | `Assets/Art/Tiles/GrassSoft.png` | 16×16 | The live field | In use on Camp. Keep |
| GrassDark | `Assets/Art/Tiles/GrassDark.png` | 16×16 | Darker border, 256 cells | In use. Left as the square border |
| GrassA, GrassB, GrassC | `Assets/Art/Tiles/` | 16×16 | Lighter yellow-green | NEEDS APPROVAL. Not mixed in |
| GrassSoft_V1, V2 | `Assets/Art/Rebuild/Tiles/` | 16×16 | Desaturated, different green | NEEDS APPROVAL. Not a live-tilemap set |
| Dirt, DirtM0–DirtM15 | `Assets/Art/Tiles/` | 16×16 | The tan dirt already on Camp | In use. This pass only adds cells |
| DirtIC_* | `Assets/Art/Rebuild/Tiles/` | 16×16 | Corner color does not match the live tan | NEEDS APPROVAL. Not placed |
| Tree_Forest_A/B | Camp `ForestProps` | existing prefab sprites | Current trees | In use. Not scaled or moved |
| TentA, TentB | `Assets/Art/Environment/` | 35×39 | Simple green tent, skull on A | Already on Camp. Not the horned reference tent |
| Brazier_Bowl, Barrel, Wooden_Crate_Stack, Bone_Pile, Flag, Cauldron, Stake, Rocks, Bushes | Camp `ForestProps` and `Assets/Art/Environment/` | existing | Already in the Level 1 camp cluster | Already placed. Not moved |

## 4. Usable now

Live `GrassSoft`, `GrassDark`, `Dirt`, `DirtM0`–`DirtM15`, `Flower`, `Pebble`, and the props already parented under Camp `ForestProps`.

## 5. Needs approval

- `GrassA` / `GrassB` / `GrassC` and Rebuild `GrassSoft_V1` / `V2`, because they do not match the live grass color.
- Rebuild `DirtIC_*`, because there is no inner-corner sheet for the live tan dirt.
- A larger tree sprite. The current trees were not scaled.
- A horned tent. `TentA` stays the one already in the scene.

## 6. Before and after

Same scene, hero spawn `(0.2, -6.2)`, portrait 576×1024, ortho 8, PPC 144×256, PPU 16. Camp framing puts the hero at `(0.2, 2.4)`.

Shots in `Docs/ReferenceRebuild/Phase7/P7C_shots/`:

- `before_spawn.png`, `after_spawn.png`
- `before_camp.png`, `after_camp.png`
- `after_tree.png` — canopy alpha 0.40
- `after_landscape.png` — 1920×1080, ortho 8.44

## 7. Grass

Ground grass was not replaced. Camp still has 760 `GrassSoftTile` and 256 `GrassDarkTile`. The soft count fell by 25 only because those cells became dirt. No new grass PNG.

## 8. Dirt

Added 25 dirt cells on Camp only, then remasked those cells and their dirt neighbors with the existing 4-bit rule (north 1, east 2, south 4, west 8). Mask 0 stays `DirtTile`. Interior dirt went from 67 to 88 cells. `GrassDark` stayed 256.

The south approach is one tile wider on some rows and has a short pad at y=6 under the north side of the camp. It still reads as a road in the after shots. The square steps remain because this tileset has no inner corner.

## 9. Camp props

The cluster was already in the opening portrait: two tents, brazier, barrels, crate, bones, flag, cauldron, stakes. Nothing was added or moved. The reference horned tent and purple drapes are not in this art set.

A collider sample up the center of the path is clear from the spawn through y=2.6. At y=3.4 it hits the existing `Campfire`. That object was already at `(0.45, 3.35)`.

## 10. Trees

No tree was moved or scaled. `TreeCanopyOcclusion` still fades the canopy to alpha 0.40 with the hero under the south-west trunk. Hero and `Goblin Lv.3` stayed visible.

## 11. Combat regression

`DamagePopup.cs` and `SkillHotbarUI.cs` were not edited.

One `Health.TakeDamage(18)` on a camp goblin went from 60 to 42. The name stayed `Goblin Lv.3`. The HP bar was on immediately and off after about four seconds. A popup spawned at the hit had `namePairs=0`. That call is not an R or Space press.

F1–F5 were not pressed. Skills 1–5 were not cast. R and Space were not pressed.

## 12. Portrait and landscape

Portrait 576×1024, ortho 8, for the spawn, camp, and tree shots. Landscape 1920×1080, ortho 8.44, for `after_landscape.png`. Portrait was applied at runtime and was not saved as the default.

## 13. Tests

| Check | Result |
|---|---|
| T1 Spawn not stuck | PASS. Hero at `(0.2, -6.2)`, no collider on that point |
| T2 Walk the dirt | PASS for the center lane. Samples every 0.8 from y -6.2 to 2.6 were clear |
| T3 Through the camp | PARTIAL. The existing campfire collider sits on the center at y 3.4. The dirt around it is open |
| T4 Goblin routes | NOT TESTED as a path bake. New dirt has no collider. Goblins were still in the camp shots |
| T5 Tree colliders on the main lane | PASS. No tree hit the center samples |
| T6 Canopy alpha 0.40 | PASS |
| T7 Hero sorting | PASS in the spawn, camp, and tree shots |
| T8 Seams | PARTIAL. Edges use DirtM. Inner corners are still stepped |
| T9 Name + level | PASS. `Goblin Lv.3` |
| T10 HP bar 3 seconds | PASS. On at the hit, off after about four seconds, name stayed |
| T11 Popup vs props | PASS for that one spawned number. `namePairs=0` |
| T12 F1–F5 | NOT TESTED |
| T13 Skills 1–5 | NOT TESTED this pass |
| T14 Four waves and victory | NOT TESTED. Wave clears advanced 1→2→3→4 into the transition. The exit and the victory panel were not opened |
| T15 Game Over / Retry | NOT TESTED |
| T16 Portrait | PASS |
| T17 Landscape | PASS |
| T18 Level 2, 3, 4 | PASS as a load. Playing on Trail, AbandonedCamp, and GoblinOutpost. Those maps were not edited |
| T19 Console | PASS for new errors. `consoleErrors` 0, `compilationFailed` false. The buffer still holds 1 older error |

Save data before the loads: unlocked 5, L1 1174/40/3/14.52, L2 832/22/3/21.49, L3 1037/30/3/21.13, L4 953/16/3/7.52. Victory was not recorded, so those values were not written again.

## 14. Files

Changed: `Assets/Scenes/GameplayPrototype_Phase4Test.unity` (Camp ground only).

Not changed: combat scripts, input, `LevelFlow`, `GameProgress`, wave counts, Level 2–4 maps, PNG files, PPU, camera zoom.

## 15. Art request

For a later art pass, not made in this step:

- Two or three grass variants that match live `GrassSoft` (the medium green 16×16), not `GrassA` and not Rebuild `GrassSoft_V1`.
- Inner-corner overlays that match the live tan `Dirt`, transparent outside the dirt pixels.
- A larger canopy only if tree scale is approved. Do not redraw the current tree PNG in place.
- A camp tent closer to the horned green-and-purple reference, as a new sprite, if the current `TentA` is to stay untouched.

## 16. Phase 7D

Do not start it until this pass is accepted.

1. Approve or reject the grass-variant and inner-corner request above.
2. If approved art lands in `Assets/Art/Tiles` and matches the live palette, scatter it on Camp only.
3. Leave Level 2–4, Level 5, and Phase 12E untouched until Level 1 is accepted.
