# Phase 7B.1 — Combat UI overlap and QA closure

Stopped here. Phase 7C, Level 5, and Phase 12E were not started.

## 1. Git baseline

Branch `reference_rebuild_r2c`. HEAD is still:

```
2f554ad R2C phase 6: aim meteor stars at enemies inside the zone.
0cb5172 R2C phase 6: smoke bomb makes enemies lose the hero.
a79eb1b R2C phase 6: bind the five skill slots to keys 1 through 5.
```

`stash@{0}` was not touched. No commit, push, merge, amend, reset, or clean.

Phase 7A remains the uncommitted Camp edit on `Assets/Scenes/GameplayPrototype_Phase4Test.unity`. Phase 7B combo layout in `SkillHotbarUI.cs` was not changed again. This pass edits only `Assets/Scripts/Combat/DamagePopup.cs`.

Backup of the 7B popup, taken before this edit: `IncomingAssets/backup_before_phase7b1/DamagePopup.cs`.

## 2. Why the numbers covered names

The 7B popup added a fixed world lift of 2.05 and, when that point crossed the top of the screen, shoved the center 84px to the right. The lift is about two tiles. On a portrait fight the names are already near the top, so the number landed on a neighbor. The sideways shove was one constant, so it could not see the other name. The layout box was also 200×64, much wider than the glyph, so the center clamp was not the real text bounds.

`before_6.png` is that behavior: six goblins in the sandbox, six `18`s piled on the names and the sprites.

## 3. Placement before and after

Before: lane from a 4-step stagger, world lift 2.05, then clamp the center and add 84px if it was above the screen.

After, once per spawn, and not again during the 0.72s life:

1. Size the rect to the glyph (`preferredWidth` / `preferredHeight`, plus the 2px outline). Font stays 42, or 54 when damage is 30 or more.
2. Read screen rects of every mob Name, the HP bar when it is visible, and enabled stun/bleed icons.
3. Reserve the top HUD band (objective, wave, combo: 180×screenHeight/1080) and the hotbar band (140×screenHeight/1080).
4. Try centers above the hit, then higher, then to the left and right, then below the body. Also try just above a nearby name.
5. A spot that misses every name beats a spot that touches one. Below the body is used only when above and the sides still hit a name. Other live numbers count as obstacles, so two hits do not pick the same pixel.
6. Clamp the whole rect inside the safe viewport. The chosen screen offset stays fixed while the number rises, so it does not hop lanes. Rising still uses scaled time, so hitstop pauses it.

No new canvas. Names are not moved, hidden, or faded. Damage, cooldowns, and the 3-second HP timer were not changed. The combo counter was not moved and was not given a new font.

## 4. Settings kept from 7B

| Item | Value |
|---|---|
| Damage font | 42, or 54 at damage ≥ 30 |
| Lifetime | 0.72s |
| Rise | 24 px/s at PPU 16, scaled time |
| Outline | 2px black |
| Punch | 1.18 → 1 over 0.1s |
| Combo text | `xN HITS`, font 28–36, HUD y −118 |
| Combo rule | existing `HitComboCounter`, show from 2 hits, reset 1.8s unscaled |
| HP bar | show on real damage, hide after 3s, refresh on the next hit |

On 576×1024 the combo rect sat at y 910–962. `CLEAR WAVES` sat at 1046–1074 and `WAVE 1/4` at 1004–1032. The gap under the wave line is about 42px. The hotbar is inside the bottom reserve. The combo does not cover the objective, the wave line, or the hotbar.

## 5. Overlap counts

Sandbox only. Campaign spawn counts were not edited. Controllers were disabled at runtime so the goblins stayed on the marks. That was not saved.

Same six-goblin cluster, portrait 576×1024:

| Case | Popups | Name labels | Name overlaps | Outside the screen | On the HUD bands |
|---|---|---|---|---|---|
| Before, 6 | 6 | 8 | 15 (200×64 box) | 0 | 0 |
| After, 1 | 1 | 1 | 0 | 0 | 0 |
| After, 3 | 3 | 3 | 0 | 0 | 0 |
| After, 6 | 6 | 6 | 0 | 0 | 0 |
| After, 10 | 10 | 10 | 1 | 0 | 0 |
| After, 4 edges | 4 | 4 | 0 | 0 | 0 |

Edges were the top, the left, the right, and just above the hotbar. The 10-mob grid still has one name intersection. That is not a zero-overlap pass.

Shots: `before_6.png`, `after_6.png`, `after_10.png`, `after_edges.png`.

## 6. Skills 1–5

Aren kit, one goblin placed in range, cooldowns cleared, each `TryCast` alone. Popup count is `DamagePopup.SpawnedCount`.

| Skill | Cast | HP | Popups | Match |
|---|---|---|---|---|
| R path, Sword | true | 5000→4982 (18) | 1 | yes |
| 1 Shield Bash | true | 5000→4976 (24) | 1 | yes, goblin stood at the end of the 2-unit dash |
| 2 Charge | true | 5000→4974 (26) | 1 | yes, one hit along the path |
| 3 Whirl | true | 5000→4960 (40) | 2 | yes for hits landed. The kit fires 3 waves of 20. Knockback carried the goblin out before wave 3, so the third hit never happened. |
| 4 Guard | true | unchanged | 0 | yes, guard damage is 0 |
| 5 Crescent | true | 4960→4918 (42) | 1 | yes |

`simulate_key` for R and for Space returned success and the goblin stayed at 5000 HP, so the press did not reach `PlayerCombat`. Both keys call `TryBufferSwordTap` in code. The injected key is NOT TESTED. The sword row above is the shared method.

`ClassCombat.Select(0..4)` returned Aren, Brom, Lyra, Selene, Vex, then Select(0) restored Aren. Injected F1–F5 were not sent, because the same key tool did not reach gameplay.

## 7. Victory, Game Over, Retry

Level 1 on `GameplayPrototype_Phase4Test`. Portrait 576×1024.

- Lethal `TakeDamage` on the hero: HP 400→0, state `GameOver`. Panel active, canvas sorting 200. Popups are on canvas 55. `game_over.png` shows GAME OVER, RETRY, and BACK TO MENU with no number on the buttons. A mob remains in the uncovered top margin.
- `LevelFlow.Retry()` returned `Playing`.
- The four waves were cleared through the spawner and `LevelFlow`, then the run reached `Victory`. Panel canvas 200. No mob label was active. `victory.png` shows LEVEL COMPLETE, NEXT LEVEL, REPLAY LEVEL, and MAIN MENU with no number on them.
- Cyclops is not in Level 1. In the sandbox the world label root was inactive, the text was `Cyclops` with no `Lv.`, and `BossHudUI` was present. Boss code was not edited.

## 8. Save and load

Snapshot before the run, `Temp/p7b1_prefs_before.txt`:

`unlocked=5`, L1 score 1174 / combo 40 / stars 3 / time 14.52, L2 832/22/3/21.49, L3 1037/30/3/21.13, L4 953/16/3/7.52, music 0.56, sfx 1.00, mute 0.

After Game Over and Victory the same string matched. The victory panel showed score 987, which did not replace the stored 1174. `GameProgress.ResetAllProgress` was not called. Nothing had to be restored.

## 9. Portrait and landscape

Portrait tests and the victory shots used 576×1024. PPC and PPU were not changed. Portrait was not saved as the default.

Landscape: 1920×1080, ortho 8.44. Opening three enemies, three numbers, `namePairs=0`, none outside the screen, none on the HUD bands. Shot: `landscape.png`. Camera zoom, PPU, PNG files, and pixel-perfect settings were not changed.

## 10. FPS and console

One `get_performance_stats` sample while play was frozen on the landscape frame: CPU 2.00ms, GPU 0.20ms, 117 draw calls, 15 batches. That is not a crowded-combat average. Ten popups were created in one call with no new console error.

After the last stop, `groundTruth.consoleErrors` was 0 and `compilationFailed` was false. The console buffer still holds 1 older error from a previous test session.

Stop / play three times: one landscape play reached `Playing`, then two further plays reached `MainMenu`. Three stops returned to edit mode.

## 11. Files

Changed: `Assets/Scripts/Combat/DamagePopup.cs` only.

Not changed: `PlayerCombat`, `PlayerCombat.R2C`, kits, `Health` rules, enemy AI, wave pacing, `LevelFlow`, `GameProgress`, Cyclops, smoke, meteor, Vex, hitstop, knockback, SFX, `SkillHotbarUI`, `EnemyWorldUI`, `WorldLabelsCanvas`.

## 12. Results

| Check | Result |
|---|---|
| 1 mob | PASS, 0 name overlaps |
| 3 mobs | PASS, 0 |
| 6 mobs | PASS, 0 name overlaps on the glyph rects |
| 10 mobs | FAIL for zero overlap, 1 name pair remains |
| Screen edges | PASS, 0 outside, 0 on the HUD bands |
| Skills 1–5 | PASS, popup count matched landed hits |
| R and Space injected keys | NOT TESTED, the key tool did not change HP |
| F1–F5 class ids | PASS via `Select`. Injected keys NOT TESTED |
| HP bar 3s | PASS, true at 0.45s and 2.00s, false at 3.60s, name stayed |
| Stun and bleed icons | PASS on the campaign goblin, both sprites, name stayed |
| Game Over, Retry, Victory | PASS, panels on canvas 200, shots clear of numbers |
| Save | PASS, prefs matched the snapshot |
| Portrait HUD | PASS |
| Landscape opening | PASS, 0 name overlaps on the three opening mobs |
| Stop/play ×3 | PASS |
| Console | PASS for new errors, 0 |
| Combat FPS under a 10-mob fight | NOT TESTED as an average. One frozen frame was 2.0ms CPU |

## 13. Remaining risk

A 10-mob clump can still put one number on a name. The numbers stack above the group, so a fight already touching the top HUD has less free space and will overlap before it will cover the hotbar. A new pixel font and a world-space combo were not made. Both still need approval, and they were out of scope for this pass.
