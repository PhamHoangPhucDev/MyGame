# Phase 7B — Combat visual readability

Damage numbers and the combo counter only. Stopped here. Level 5 and Phase 12E were not started. Level 2–4 ground was not changed.

## 1. Git baseline

Branch `reference_rebuild_r2c`. The three protected commits are still HEAD:

```
2f554ad R2C phase 6: aim meteor stars at enemies inside the zone.
0cb5172 R2C phase 6: smoke bomb makes enemies lose the hero.
a79eb1b R2C phase 6: bind the five skill slots to keys 1 through 5.
```

`stash@{0}` (`On reference_rebuild_r0: r1-pre-sandbox-wip`) was not touched. No commit, push, merge, amend, or reset.

Phase 7A is still uncommitted on `Assets/Scenes/GameplayPrototype_Phase4Test.unity` (522-line Camp edit). That scene was not saved from play mode.

Script backup, taken before the 7B edit: `IncomingAssets/backup_before_phase7b/DamagePopup.cs` and `SkillHotbarUI.cs`.

Files changed for 7B:

- `Assets/Scripts/Combat/DamagePopup.cs` — size, lifetime, lift, punch, screen clamp.
- `Assets/Scripts/UI/SkillHotbarUI.cs` — combo text size and position only.

`HitComboCounter.cs`, `Health.cs`, `PlayerCombat.cs`, `PlayerCombat.R2C.cs`, `EnemyWorldUI.cs`, `WorldLabelsCanvas.cs`, `BossWarlordController`, `LevelFlow`, and `GameProgress` were not modified. Damage, cooldown, radius, hitstop, knockback, and ApplyDamage timing were not modified.

## 2. Video and timecodes

The original MP4s were not decoded again in this pass. They are still outside the git project, under the Telegram Desktop download folder named in `GameReference/R1_Rebuild/CLIP_CATALOG.md`. Comparison used the contact sheets already extracted for Phase 7A and `GameReference/R1_Rebuild/ref_crops/REF_DAMAGE_COMBO.png`.

| Clip | Timecode | What was used |
|---|---|---|
| C03 | 0:40.6, 0:57.7 | Stacked white damage numbers and `xN HITS`. Slash at 0:19.2 was not a UI change. |
| C20 | 0:13.7, 0:41.2, 0:57.7 | Camp combat, archer, hit counter, crowd. Subtitles ignored. |
| C22 | 0:17.7, 0:33.8 | Camp crowd. Cyclops bar was checked only. Boss code was not edited. |

`REF_DAMAGE_COMBO.png` shows several very large white `58` glyphs stacked above the name and HP bar, and a smaller white `x19 HITS` beside the mob. TikTok chrome, watermarks, and the Godot editor were not treated as game UI.

## 3. Current versus reference

The game already had one pooled `DamagePopup` and one `HitComboCounter`. Both were reused. No second popup system and no second combo counter were added.

| Item | Reference | Before 7B | After 7B |
|---|---|---|---|
| Damage glyph | Huge stacked white numbers above the name | Font 24, or 32 when damage ≥ 30. Lifetime 0.55s. Lift about 1.05. | Font 42, or 54 when damage ≥ 30. Lifetime 0.72s. Lift 2.05. Black outline 2px. Short scale punch. |
| Combo | `xN HITS` beside the mob, smaller than the damage numbers | Existing HUD text, font 16–22, anchored at y −56. Shown from 2 hits. Timeout 1.8s unscaled. | Same HUD text. Font 28–36. Anchored at y −118, under the objective. Count rule and 1.8s timeout unchanged. |
| Placement | Numbers sit on the target. Combo sits beside the target. | Numbers could land on the hotbar or on the name. | Mid-screen sword number sat at screen y 656 with the name at y 620. A mob already at the top of the camera still has no room above its name. |

The Unity dynamic font is not the chunky pixel face in the reference crop. A new damage font is **NEEDS APPROVAL**. Moving `xN HITS` from the HUD to a world label beside the mob is also **NEEDS APPROVAL**. That would be a layout change of a working counter, and it can cover names in a crowd.

## 4. Damage popup

Flow, unchanged: a successful `Health.TakeDamage` is the only thing that spawns a popup and calls `HitComboCounter.RegisterHit`. Sword, cone, and charge each do that once per enemy that actually lost HP. Charge uses a set so one enemy is hit once along the dash. Bleed ticks are their own small popups, not a second copy of the skill hit.

Measured Aren sword, two hits, 576×1024:

- `Temp/p7b_t1.txt`: HP 60→24, cast true, hits 0→2, two popups, text `18`, font 42, name still `Goblin Archer Lv.3`, combo UI `x2 HITS`.
- `Temp/p7b_x2.txt`: HP 5000→4964, hits 2, two popup texts `18 18`, UI `x2 HITS` at font 28.

That is one popup per applied 18, not a doubled number.

Screen clamp in `UpdateScreenPos`: y is kept from 150 to `Screen.height - 40`, so a low mob does not drop the number onto the hotbar. If the unclamped point is above that top line, x is shifted by 84 so the number sits beside the name instead of on it. A fight already pressed against the top of the camera can still cover a neighbor name. See the landscape shot.

## 5. Combo counter

`HitComboCounter` already existed. `comboResetTime` is still 1.8 seconds of unscaled time. `RegisterHit` and `ComboChanged` were not edited. The UI still hides the counter at 1 hit and shows `xN HITS` from 2 hits. The 0.14s punch is unchanged.

A miss does not add a hit. `Temp/p7b_rest.txt`: sword cast returned true after the goblin was moved away, `hitsAfterMiss=0`.

The counter uses unscaled time, so it expires about 1.8s of real time even when `timeScale` is 0. The portrait and landscape stills were taken with the hotbar component disabled only for the capture, so the text could not fade before the screenshot. That disable was not saved.

## 6. Portrait and landscape

Portrait comparison standard, applied at runtime only: 576×1024, PPC 144×256, PPU 16. It was not serialized. `AspectProfileService` still has auto-detect off and the saved profile is Landscape.

Landscape regression: Game view 1920×1080, `AspectProfileService.Apply(Landscape)`, measured ortho 8.44. Camera zoom and sprite import were not changed. The editor Game view was left at 1920×1080 after the test.

Shots:

- `P7B_shots/01_portrait_number.png` — white `18` above `Goblin Lv.3`. The name is readable. The hero is not covered. The hotbar and R stay at the bottom.
- `P7B_shots/02_portrait_combo.png` — same frame with `x2 HITS` under `CLEAR WAVES` / `WAVE 1/4`, clear of the hotbar.
- `P7B_shots/03_landscape.png` — `x2 HITS` and the five skill buttons plus R are on screen. The `18` is fully on screen and sits in the top name cluster.

## 7. Labels, HP, and remaining overlap

Normal mobs still show Name + Level. The HP bar still appears on real damage and hides after 3 seconds, refreshed by the next hit. `Temp/p7b_bar.txt`: bar true at 0.45s and 2.0s, false at 3.6s, name still `Goblin Lv.3`.

Stun and bleed icons stay on the label root. `Temp/p7b_status.txt`: `icons=2 Status_Stun,Status_Bleed`, label `Goblin Lv.3`.

Cyclops world `Lv.` and `BossWarlordController` were not edited.

Remaining overlap: Level 1's opening goblins stand at the top of the portrait and landscape cameras. There is no empty band above those names, so a large number shares that band. Level 2 was started with 6 enemies. One second later three labels were at distinct screen positions `(1080,1043)`, `(892,936)`, `(1032,552)` on 1920×1080. A held frame of six labels at once was not captured. Names were not hidden to reduce overlap.

Victory and Game Over were not played. Their canvas sorting order is 200. World labels are 55 and the combat HUD is 100, so a full-screen dim on the level canvas draws above popups and names. That is code order, not a played panel.

## 8. Tests

| ID | Result | Evidence |
|---|---|---|
| T1 | PASS | Sword, two hits, popup text `18`, font 42, HP 60→24. `Temp/p7b_t1.txt`. |
| T2 | PASS | `PlayerCombat` line 286: R and Space both call `TryBufferSwordTap`. Space was not injected as a separate key. |
| T3 | NOT A CLEAN PASS | Key 1 cast true with 0 damage: the bash cone is at the end of the dash, and the goblin was left at the start. A later combined cast on 5000 HP ended at 4934 with 3 live popups. Skills 2–5 were not isolated one at a time. |
| T4 | PASS | Two sword hits, texts `18 18`, HP 5000→4964. `Temp/p7b_x2.txt`. |
| T5 | PASS | Same swing: `hits=2`, UI `x2 HITS`. |
| T6 | PASS | Cast true, goblin moved away, `hitsAfterMiss=0`. |
| T7 | NOT TESTED | No held frame of 6 mobs. L1 opening has 3. L2 started with 6, then 3 distinct labels remained. |
| T8 | PASS | Bar true at 0.45s and 2.0s, false at 3.6s, name unchanged. |
| T9 | PASS | Stun and bleed sprites on the label root, name unchanged. |
| T10 | PARTIAL | `Select` returned aren, brom, lyra, selene, vex. Per-class hotbar frames were not captured. Kits were not changed. |
| T11 | PASS | Play view 576×1024. Shots 01 and 02. |
| T12 | PASS | Play view 1920×1080, ortho 8.44. Shot 03. Top-edge name overlap remains. |
| T13 | NOT TESTED | Victory, Game Over, and Retry were not opened. No PlayerPrefs write. |
| T14 | PARTIAL | Level 1 entered `Playing` with the opening goblins. Waves were not cleared. |
| T15 | PASS | L2 `Playing` enemies 6, L3 enemies 9, L4 enemies 13, player present. Smoke load only. |
| T16 | PASS | Three play entries reached a live `LevelFlow` (`Playing`, then `MainMenu`, then `MainMenu`) and three stops returned to edit mode. |
| T17 | PARTIAL | After the last stop, `groundTruth.consoleErrors` was 0 and `compilationFailed` was false. The console buffer still holds 1 older error from a test callback that used a destroyed goblin. FPS was not sampled. |
| T18 | NOT TESTED | Save and Load were not called. `GameProgress` was not modified. |

## 9. Risks and Phase 7C

Do not start Phase 7C from this note. These are the open items:

- **NEEDS APPROVAL** — a pixel font for damage numbers and `xN HITS`, if the reference glyph has to match `REF_DAMAGE_COMBO.png`.
- **NEEDS APPROVAL** — moving the combo counter from the top HUD to beside the mob. The count rules must stay.
- Top-of-camera fights still put the number in the name band. Hiding names is not the fix.
- T3, T7, T13, and T18 still need a played pass before they can be marked PASS.
- Vex is unchanged: Shadow Step ×2 applies to the next R only, and Execute stays 35, or 105 below 30% HP. Those were not re-measured in this pass.
- Phase 7A Camp dirt, tree nudge, and flowers stay as they are. They were not rolled out to Level 2–4.
