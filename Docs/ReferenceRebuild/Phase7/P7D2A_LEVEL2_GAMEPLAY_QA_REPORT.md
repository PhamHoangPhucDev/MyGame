# P7D.2A — Level 2 gameplay and exit

Result: **PARTIAL**.

The Level 2 state machine completed four waves, opened the exit only after the last wave, accepted the gate trigger, and `NextLevel()` entered Level 3. Game Over from real hits and `Retry()` both behaved. That evidence is editor method and position checks, not a keyboard playthrough. The new Windows player was built and not launched.

No art, combat, wave, or label code was changed. No commit or push. Stopped after 7D.2A.

## 1. Git and save

Branch `reference_rebuild_r2c`. HEAD `2f554ad`, then `0cb5172`, then `a79eb1b`. `stash@{0}` untouched. Scene was not restored from git.

Backup before the runs: `IncomingAssets/backup_before_phase7d2a/GameplayPrototype_Phase4Test.unity` hash `A6CB777384941A4FCC59792456FB35FE34AAF8E04FE9EE90CF48E22C71B7B46A`. Editor prefs and the Windows player hive were exported beside it. Nothing was deleted.

Editor prefs before and after the victory: unlock 5, L1 1174/40/3/14.52, L2 832/22/3/21.49, L3 1037/30/3/21.13, L4 953/16/3/7.52. The method-call clear scored 585 in 109.82s with stars 3. `RecordRun` only replaces a better score, combo, stars, or a faster time, so it correctly wrote nothing. Unlock was already 5, so `UnlockLevel(3)` also wrote nothing. Level 3 being unlocked is not evidence that this run saved.

## 2. Exit contract, from the code

`CreateRuntimeLevel2` uses `ClearWavesThenReachExit`, spawn (0.20, −7.50), exit (0.30, 8.20), next level 3, four waves.

`SetupExitGate` configures the gate on the Trail as locked. Wave 1 does not open it. There is no open animation. `SetUnlocked` only swaps the sprite color: locked `(0.35, 0.35, 0.40, 0.85)`, open `(0.45, 0.90, 0.55, 0.95)`.

Clearing a wave sets `WaveTransition` and waits that wave's `transitionDelay` (1.60 to 1.85s). Those delays were not shortened. After wave 4's delay, `OnAllWavesCleared` sets the exit open and the objective to `REACH THE EXIT`. Victory is not granted there.

`LevelExitGate.OnTriggerEnter2D` ignores the hero while locked. When open, a collider tagged Player calls `NotifyExitReached`, and that calls `TriggerVictory`. Victory is after the gate, not before it. `TriggerVictory` then calls `RecordRun` and `UnlockLevel(next)`.

`NextLevel()` starts level 3 without checking the lock again. `StartLevelByNumber` does check the lock. The victory button uses `NextLevel`.

## 3. What the runs showed

Wave 1 started locked, one hero, spawn (0.20, −7.50). Rosters matched the config on each wave. The gate stayed locked while wave 4 was still fighting. It turned green only after that transition. Placing the hero on the open gate overlapped `LevelExitGate` and the state became Victory on FOREST TRAIL. `NextLevel()` loaded ABANDONED CAMP, wave 1/4, spawn (0.20, −8.20), Trail inactive, one hero at full HP.

A separate contact death on wave 1 reached HP 0 and Game Over with one overlay. `Retry()` restored wave 1, full HP, the spawn, and a locked gate. A second real death happened when wave 4 spawned on top of the hero during the first attempt. That run did not open the exit. The completed four-wave run parked the hero and killed mobs with `Health.TakeDamage`. That is `METHOD_CALL`, not a player clear.

The first damage pass after one Retry reported 8 controllers against a budget of 3. Waves 2, 3, and 4 then matched 4, 4, and 5, with no leftovers. Noted, not treated as a stuck wave.

## 4. Combat and HUD

Goblins and the archer were present and the hero lost HP from their hits, including a popup text `4`. No `R2CBolt` object was caught on screen, so the projectile itself is not confirmed. R, Space, and skills 1–5 were not pressed. Combo was not measured. Enemy HP in the clear was reduced by the test method.

Wave 1 labels: three on screen, overlapping pairs 0, unresolved HUD pixels 0. Names read Goblin Lv.3 and Goblin Archer Lv.3. `EnemyWorldUI` was not edited.

Portrait 576×1024 ortho 8 and landscape 1920×1080 ortho 8.44 were both captured on Level 2.

## 5. Regression

After leaving Play the scene was not dirty. Trail 999, variants 36/11/17, DirtCorners 35, the three trees unmoved. Camp variants 45/19/25. Level 3 and 4 grounds unchanged. Level 1 started as GOBLIN FOREST CAMP wave 1/4. Live console errors 0. Canopy alpha was not remeasured this pass.

## 6. Windows player

New Development build, not the 7C.7A exe:

`Builds/Level2_Playtest_Windows/Game01_Level2.exe`

Succeeded, 0 errors, about 198 MB with data. Startup scene is the campaign scene. The sandbox scene was included because it is already enabled in Build Settings. The dirt-corner fixture was not. The nine `DirtBr_L2` textures are in the player. One warning: no `RuntimePipelineConfig`, so Pipeline is disabled in the player. That warning is old. The exe was not launched.

## 7. Manual checklist

Launch `Game01_Level2.exe` yourself. Do not treat this build result as a played session.

1. Main menu to Level 2, or Level 1 victory then NEXT LEVEL.
2. Wave 1 shows 2 goblins and 1 archer. Confirm an arrow leaves the archer and can hit the hero.
3. Press R or Space and skills 1–5. Confirm damage numbers and the combo.
4. Clear all four waves by playing. Confirm the gate stays dark until the last wave ends, then turns green.
5. Walk into the gate. Confirm the victory panel, then NEXT LEVEL opens Abandoned Camp.
6. Die on Level 2, press RETRY, and confirm one hero at full HP on wave 1.
7. Reopen the game and confirm the Level 2 bests did not get worse.

## 8. Verdict

**PARTIAL.** The exit rules and the four-wave transition are proven in the editor. Player input, the arrow sprite, skills, combo, and a launched exe are still open. No P0 or P1. No environment or combat change.

## 9. Files

- `Docs/ReferenceRebuild/Phase7/P7D2A_LEVEL2_GAMEPLAY_QA_REPORT.md`
- `Docs/ReferenceRebuild/Phase7/P7D2A_TEST_MATRIX.csv`
- `Docs/ReferenceRebuild/Phase7/P7D2A_BUG_LIST.csv`
- `Docs/ReferenceRebuild/Phase7/P7D2A_shots/`
- `Builds/Level2_Playtest_Windows/` — do not commit
- `IncomingAssets/backup_before_phase7d2a/`

Gameplay scripts, Ground, DirtCorners, trees, and grass were not edited.
