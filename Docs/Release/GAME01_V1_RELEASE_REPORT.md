# Game01 V1 release

Result: **SHIPPABLE**. Input on the exe is **PLAYER_MANUAL_QA_REQUIRED**. This is not a REAL INPUT PASS. The player was built and not launched.

## 1. Scope

Levels 1–4, the five current classes, current combat, victory, game over, retry, and save. Level 4 now ends the trip. No Level 5 content, no new art, no combat-number changes.

Changed: `LevelFlow.cs`, `LevelFlowUI.cs`, and `Assets/Data/Levels/Level4_GoblinOutpost.asset` (`nextLevelNumber` 5 → 0). Editor debug clear/kill methods compile only in the editor. Scene was not saved and is not dirty. HEAD remains `2f554ad`. No commit or push.

## 2. Level matrix

Method is METHOD_CALL for kills and POSITION_SET for the exit. Transition delays were the real ones.

| Level | Start | Waves | Combat clear | Victory | Next | Retry | Save | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 Camp | Playing, 1 hero | 4/4 | TakeDamage | LEVEL COMPLETE | Level 2 | not this run | record did not beat score | PASS method |
| 2 Trail | from Next | 4/4, exit locked until the end | TakeDamage, 16 kills | LEVEL COMPLETE | Level 3 | Game Over then Retry, wave 1, HP 400, 1 hero | time restored | PASS method |
| 3 Abandoned Camp | from Next | 4/4, no exit | TakeDamage, 20 kills | LEVEL COMPLETE | Level 4 | not this run | time restored | PASS method |
| 4 Outpost | from Next | 3/3, exit after the last wave | TakeDamage, 8 kills | GAME COMPLETE | hidden | not this run | time restored | PASS method |

Shot: `Docs/Release/v1_game_complete.png`.

## 3. Fixes

P1: Level 4 sent the player to Level 5. It now finishes the campaign. The victory panel is the existing one, titled GAME COMPLETE, with LEVEL SELECT and MAIN MENU, and no NEXT LEVEL.

P1: CONTINUE and the level list could still start Level 5 because unlock is already 5. Both stop at level 4. `StartLevelByNumber(5)` stayed on the current level in the test.

The Retry “8 controllers” note is not a duplicate wave. On this run the same frame saw 6 controllers while the spawner alive count was 3. The next frame was 3 controllers, wave 1/4. No spawner change.

## 4. Loop

Menu start of Level 1, victory, Next, Level 2 exit, Next, Level 3, Next, Level 4 exit, GAME COMPLETE. Confirmed in one editor play. Keyboard menu clicks were not done.

## 5. Save

Editor prefs before the run: unlock 5, L1 1174/40/3/14.52, L2 832/22/3/21.49, L3 1037/30/3/21.13, L4 953/16/3/7.52. The fast method clear wrote shorter times, then the test put the original numbers back. After leaving Play they match. The Windows player hive was not written. Backup: `IncomingAssets/backup_before_v1/`.

## 6. Windows build

`Builds/Game01_V1_Windows/Game01_V1.exe`

Succeeded, 0 errors, about 120 MB before the burst-debug folder was removed. Only `GameplayPrototype_Phase4Test.unity` is in the player. Sandbox and fixtures are absent. Not a Development build. Live editor console errors after the test: 0.

## 7. Paths

- `Builds/Game01_V1_Windows/Game01_V1.exe`
- `Builds/Game01_V1_Windows.zip`
- `Builds/Game01_V1_Windows/README_PLAY.md`
- `Builds/Game01_V1_Windows/RELEASE_NOTES.md`
- `Builds/Game01_V1_Windows/KNOWN_ISSUES.md`
- `Docs/Release/GAME01_V1_RELEASE_REPORT.md`

## 8. Input

**PLAYER_MANUAL_QA_REQUIRED.** WASD, R, Space, skills 1–5, and F1–F5 were not pressed. Do not treat the method clear as a played session. The short checklist is in `README_PLAY.md`.

## 9. Remaining

No P0. No open P1 in the editor loop. Remaining is the unlaunched exe, unread projectile, and unpressed skill keys. Level 5 data is still in the project and labeled COMING SOON.

## 10. Conclusion

**SHIPPABLE** as a four-level Windows handoff, with manual play still required before calling the controls passed.
