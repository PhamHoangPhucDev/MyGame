# Phase 7B.2 — Final combat UI closure

Stopped here. Phase 7C and Level 5 were not started.

## 1. Git baseline

Branch `reference_rebuild_r2c`. HEAD is still `2f554ad`, with `0cb5172` and `a79eb1b` directly under it. `stash@{0}` was not touched. No commit, push, merge, amend, or reset.

Phase 7A (Camp scene) and Phase 7B (`SkillHotbarUI.cs`) are still uncommitted and were not edited. This pass changes `Assets/Scripts/Combat/DamagePopup.cs` only.

Backup before the edit: `IncomingAssets/backup_before_phase7b2/DamagePopup.cs`.

## 2. Why 10 mobs still overlapped

Reproduced the Phase 7B.1 grid: 4 columns, 0.85 units apart, on 576×1024. Ten numbers, ten names. `SampleOverlap` reported 3 name pairs. Two of those raw rects were:

| Popup | Name | Clip |
|---|---|---|
| 378,770–470,818 | 202,773–382,789 | 4px into the name's right edge |
| 158,520–250,568 | 226,557–406,573 | 24px into the name's lower left |

HUD reserve was y 853–1024 and y 0–133. Neither pair was in that reserve, and none were outside the screen.

The side candidates only reached about two popup-widths from the hit. A name box is about 180px wide, so the number stopped a few pixels inside the box. Every candidate still touched a name, and the scorer kept the smallest overlap. That is the one-to-three pairs Phase 7B.1 recorded as "1" on a slightly different sample.

## 3. Placement before and after

Before: four upward steps, a near side pair, and one spot above a nearby name. No spot sat just outside a measured name edge.

After, still chosen once at spawn:

- The same rings.
- For at most 16 extra slots, a number may sit just above, just left, or just right of a name whose center is within 220×180px of the hit. The offset comes from that name's rect, not from a new constant shove.
- The overlap test includes the 1.18 spawn punch, so the first frame is cleared too.
- Candidates live in a fixed array of 48. No list is allocated per spawn.

`Update` still only rises, clamps, punches, and fades. It does not search, and it does not call `FindObjectsByType`. The search runs in `ChooseNudge` at spawn. `FindObjectsByType` runs there once per spawn, over the labels. The cost is candidates × names, capped at 48 candidates. No LINQ. Pooling is unchanged.

Font 42/54, lifetime 0.72s, combo HUD, and the 3-second HP bar were not changed.

## 4. Overlap results

| Case | Name overlaps | Outside | On HUD |
|---|---|---|---|
| 1 | 0 | 0 | 0 |
| 3 | 0 | 0 | 0 |
| 6 | 0 | 0 | 0 |
| 10, same grid as the failure | 0 | 0 | 0 |
| Four edges, including above the hotbar | 0 | 0 | 0 |
| Landscape 1920×1080, 10 mobs | 0 | 0 | 0 |

Shots: `P7B2_shots/after_6.png`, `after_10.png`, `portrait_hotbar.png`, `landscape_10.png`.

## 5. Input

`simulate_key` for R returned success. A logger on `Keyboard.current` never saw R, Space, or F1 go down. That tool does not reach the game's keyboard device.

A temporary `Keyboard` device, with the state queued at a future input time, did set `rKey.isPressed` (`Temp/p7b2_timed.txt`, frame 4, `pressed=True`). `wasPressedThisFrame` stayed false, and the live `PlayerCombat.Update` did not swing: the goblin in front stayed at 5000 HP and the combo stayed at 0.

| Key | Result |
|---|---|
| R | NOT TESTED as a gameplay press. The device can show the key down. The running Update did not consume a press edge. |
| Space | NOT TESTED. Same tool limit. |
| F1–F5 | NOT TESTED as keys. |

Phase 7B.1's `TryCast` and `ClassCombat.Select` results stay METHOD CALL TESTED. They are not key tests. This pass did not call `Select` and did not change the input code.

## 6. Runtime damage and the spec

Active class in that measurement was Aren. Runtime behaviours, from the kit on the player in Phase 7B.1, match `Docs/ReferenceRebuild/R2/R2C_OriginalHero/aren_kit/AREN_KIT_TECH_SPEC.md`:

| Slot now | Behaviour | Runtime damage | Spec |
|---|---|---|---|
| 1 | ShieldBash | 24, cone 1.4 after a 2-unit dash | 24, radius 1.4, dash 2, stun 0.6s. The spec table labels this key "2" from the older layout. |
| 2 | Charge | 26, each enemy once | 26, dash 4 |
| 3 | Whirlwind | 20 per wave, 3 waves | 20 × 3, radius 2.2 |
| 4 | Guard | 0 direct damage | reflect only, no attack damage |
| 5 | CrescentStrike | 42 | 42, radius 2.1 |

The keys 1–5 binding is the one in `a79eb1b`. Damage was not changed. The 24 on Shield Bash is the spec value, not a regression.

## 7. FPS, CPU, GC

Editor Play Mode only. This is not a phone measurement.

Ten goblins at 5000 HP, 1 damage each every 0.2s of unscaled time, for 30.0s. `Temp/p7b2_fps.txt`:

- 15738 samples, mean 1.91ms (about 525/s on this editor tick)
- Worst sample 102.14ms
- 3 gen-0 collections
- Mono used size rose by 9.0MB

A later `get_performance_stats` sample during that play: CPU 1.94ms, GPU 0.20ms, 65 draw calls, 25 batches.

The 102ms spike and the 9MB mono growth are the editor-session cost of spawning numbers for 30s, including the three collections. `Update` on the popup does not allocate a list or search the scene.

## 8. Portrait and landscape

Portrait 576×1024 for the 1/3/6/10 grid and the hotbar edge. Landscape 1920×1080, ortho 8.44, ten mobs, 0 overlaps. PPU, zoom, and PNG files were not changed. Portrait was not saved as the default.

## 9. Victory, Game Over, Retry

NOT TESTED this pass. The panels were not opened. Phase 7B.1 still has the shots and the canvas-200 result. This pass did not change `LevelFlow` or `GameProgress`.

## 10. Console

After the last stop, `groundTruth.consoleErrors` was 0 and `compilationFailed` was false. The buffer still holds 1 older error from a previous session.

Stop / play three times on the sandbox: each play reached the sandbox controller, and each stop returned to edit mode.

## 11. Files

Changed: `Assets/Scripts/Combat/DamagePopup.cs`.

Not changed: combat damage, skill behaviour, input mapping, hitstop, knockback, targeting, `LevelFlow`, `GameProgress`, Cyclops, Level 1 art, Level 2–4, `SkillHotbarUI`.

## 12. Results

| Check | Result |
|---|---|
| 1, 3, 6 mobs | PASS, 0 name overlaps |
| 10 mobs | PASS, 0 name overlaps on the same grid that failed before |
| Four edges and hotbar band | PASS |
| Landscape, 10 mobs | PASS |
| R, Space, F1–F5 as gameplay key presses | NOT TESTED |
| Shield Bash 24 versus the spec | PASS as a reading. The spec says 24. No number was changed. |
| Editor frame time, 30s, 10 mobs taking damage | PASS as an editor sample. Mean 1.91ms. Not a device FPS. |
| Victory, Game Over, Retry | NOT TESTED this pass |
| Stop/play ×3 | PASS |
| Console new errors | PASS, 0 |

## 13. What remains

The 10-mob grid no longer has a measured name intersection, including the spawn punch. A tighter clump than this grid, or a fight already pressed into the top HUD band, can still run out of clear pixels. Names are not hidden to make that go away.

R, Space, and F1–F5 still need a key path that the running `PlayerCombat.Update` actually reads. `simulate_key` does not set `Keyboard.current`. A queued device can show the key held, and it does not produce `wasPressedThisFrame` for that Update.
