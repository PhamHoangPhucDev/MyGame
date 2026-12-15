# P7C.6A — Camp framing and mob-label safe zone

Branch `reference_rebuild_r2c`, HEAD `2f554ad`. Stash `stash@{0}` untouched. No commit, push, reset, or merge.

Result: **PASS** for the three framing fixes that were measured. Combat items that were not run are marked NOT TESTED.

## 1. Git baseline

HEAD is still `2f554ad`, then `0cb5172`, then `a79eb1b`. The phase-7 files were already uncommitted and were left in place. This phase edits the Level 1 scene flag and `EnemyWorldUI.cs` only.

## 2. Tent framing

`Tent_GoblinHorn` stays at `(-2.15, 5.80)`. The PNG was not edited. Spawn stays `(0.2, -6.2)`. Exit stays `(0.2, 8)`. Camera zoom was not changed.

The portrait follow camera at spawn sits near `(0, -1.4)`, ortho 8. The view top is about y=6.6, so the horn tips are outside that frame. With the hero in camp the camera rises to about y=3.0 and the horns, skull, and door are in frame. That crop is the approach frame, so the camera was not pulled back to show the whole tent from spawn.

Shots: `before_approach.png`, `after_spawn_world.png`, `after_camp_portrait.png`.

## 3. Flag

The flag moved from `(-3.35, 4.15)` to `(-3.15, 6.55)`. Its foot collider is unchanged: offset `(0, 0.12)`, size `(0.20, 0.28)`. `SpriteSorter` is still the shared Y sort. No other prop moved.

At the old spot the flag sorted in front of the tent and covered the left purple cloth. Moving it west put the flag behind the left tree. The kept spot puts the pole and the tattered cloth beside the left horn. The purple panels and the door stay clear. The center lane x=0.2 and the campfire stay clear.

## 4. Label / HUD overlap

Portrait 576×1024. Three mobs were pinned under the top HUD with AI off and kinematic bodies. That was a play-mode measurement, not a spawn change.

| HUD | Before pixels |
| --- | ---: |
| Objective | 2574 |
| Hero HP | 2439 |
| Pause | 1024 |
| Level | 840 |
| Wave | 123 |
| Total pairs | 6 |

After the safe-zone pass, the same three glyph rects had 0 pairs and 0 overlap pixels, and none crossed the screen edge. The natural wave-1 trio in camp also read `pairs=0 px=0`. Landscape with one mob at the top of the frame, and with six mobs, also read 0.

`before_labels_portrait.png`, `after_labels_portrait.png`.

## 5. Safe zone

`EnemyWorldUI` reads the live rects of `WaveLabel`, `LevelLabel`, `Objective`, `PauseBtn`, `HeroHpFrame`, `SkillBar`, `AttackButton`, and `ComboText` when the combo string is not empty. A label that intersects one of those rects is pushed out: down for a top-band widget, up for a bottom-band widget. The shift is capped at 140px and smoothed with the existing nudge lerp. The name stays active. Width uses the glyph length so a name is not clamped on a zero `preferredWidth` and then drawn off the left edge.

`DamagePopup`, `HitComboCounter`, and `SkillHotbarUI` were not edited. A spawned popup reported `namePairs=0`, `hud=0`.

## 6. Portrait and landscape

Portrait test view 576×1024, PPC 144×256, ortho 8. Landscape 1920×1080, ortho 8.44. Both were applied through `AspectProfileService`. One `WorldLabelsCanvas` was present.

## 7. Combat UI

| Check | Result |
| --- | --- |
| Name + level visible | PASS on the measured mobs |
| Name clear of Wave, Objective, HP, Pause | PASS on the cases in the CSV |
| HP bar hide after 3 seconds | NOT TESTED. The reveal timer was not edited |
| Stun / bleed icons | NOT TESTED |
| DamagePopup vs the moved labels | PASS `namePairs=0` on one spawned number |
| Combo counter | NOT TESTED. The combo script was not edited |
| Class kits, R, Space, skills 1–5 | NOT TESTED. Keyboard input was not injected |
| Sandbox, 10 mobs | NOT TESTED |

## 8. Level 1 play

| Check | Result |
| --- | --- |
| Level 1 starts, wave 1/4 | PASS |
| Hero moved to camp by position set | PASS. Keyboard walk NOT TESTED |
| Walk around the tent and the campfire | NOT TESTED as a key path. Colliders were not resized |
| Goblin names | PASS `Goblin Lv.3`, `Goblin Archer Lv.3` |
| Tree canopy | PASS 0.40, 70 trees |
| Portrait and landscape shots | PASS |
| Level 2, 3, 4 start in play mode | PASS smoke only. Wave counters came up. No visual pass and no save |
| Four-wave victory, Game Over, Retry | NOT TESTED |
| Live console after play stop | PASS 0 errors |

## 9. Verdict

**PASS** for flag framing, the approach horn check, and the measured label safe zone. Full combat input and the sandbox crowd were not run.

## 10. Files

- `Assets/Scripts/Enemy/EnemyWorldUI.cs`
- `Assets/Scenes/GameplayPrototype_Phase4Test.unity` (flag position only)
- `Docs/ReferenceRebuild/Phase7/P7C6A_CAMP_HUD_FRAMING_REPORT.md`
- `Docs/ReferenceRebuild/Phase7/P7C6A_OVERLAP_RESULTS.csv`
- `Docs/ReferenceRebuild/Phase7/P7C6A_shots/`

Grass, dirt corners, the tent PNG, tree sprites, and combat numbers were not edited.

## 11. Rollback

Backup: `IncomingAssets/backup_before_phase7c6a/`.

1. Copy `EnemyWorldUI.cs` back over `Assets/Scripts/Enemy/EnemyWorldUI.cs`.
2. Copy the scene backup over `Assets/Scenes/GameplayPrototype_Phase4Test.unity`.

That returns the flag to `(-3.35, 4.15)` and removes the label push. The horn tent stays, because it was already in that backup.

## 12. Limits

The flag cloth sits against the left horn. A west or south move hid the flag behind the left tree, so this is the spot that keeps both the cloth and the tent readable. Keyboard walking, the 3-second HP-bar hide, skills, victory, Game Over, and a 10-mob sandbox were not run.
