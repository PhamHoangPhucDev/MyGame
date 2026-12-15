# Dungeon logic review — levels 1–4

COMPILE_PASS. Unity was not in Play before the check. No code was changed. No village, UI, map, camera, or combat numbers were edited. Save keys the test wrote were put back: coins 15, level 2 one-time flag removed, unlock 5, best scores unchanged.

This is METHOD_PASS. Not REAL_INPUT_PASS. Kills, skills, the exit, and Retry were called in code. Keyboard and touch were not used.

## 1. Levels

| Level | Result | What was seen |
|---|---|---|
| 1 Goblin Forest Camp | METHOD_PASS | 4 waves, budgets 3 / 5 / 5 / 8. Clear-waves victory. |
| 2 Forest Trail | METHOD_PASS | 4 waves, then `REACH THE EXIT`. Victory only after the exit call. |
| 3 Abandoned Camp | METHOD_PASS smoke | Wave 1 spawned 2 Satyr + 1 Dryad. One hit landed. Full clear NOT_VERIFIED. |
| 4 Goblin Outpost | METHOD_PASS smoke | Wave 1 spawned 4 Elite Gobrider. One hit landed. Warlord and Cyclops waves NOT_VERIFIED. |

None are BLOCKED.

## 2. Warden → dungeon

METHOD_PASS. Warden opened the board. Levels 1–4 showed the real best scores (1174, 832, 1037, 953) and START. Level 5 stayed COMING SOON. START on level 1 entered wave 1. One hero, one camera, one EventSystem. Dungeon board, bag, and shop were closed.

## 3. Waves

METHOD_PASS. A cleared wave moved to the next once. No second wave was spawned on top. Wave 4 of level 1 topped up from 6 to the budget of 8, then cleared. Kill count went 3, 8, 13, 21.

## 4. Combat and skills

METHOD_PASS for the live hero. Enemies chased. `TakeDamage(10)` moved a goblin from 60 to 50. Death stuck.

`TryCast` accepted Sword, FireDash, MultiSlash, MawBite, Bone, and Mace, then blocked Sword until the 0.35s cooldown. The other four class kits were NOT_VERIFIED. No damage, radius, or cooldown value was changed.

## 5. Victory, defeat, retry

METHOD_PASS.

- Level 1 victory opened the victory panel. Best score stayed 1174 because the test score was not higher.
- Level 2 did not count a win when the waves ended. `NotifyExitReached` after the exit opened did.
- Hero death opened Game Over. Coins, EXP, and best score did not change.
- Retry started wave 1 again: 0 kills, HP 400/400, 3 enemies, Game Over hidden.

## 6. Reward, quest, save

METHOD_PASS for the coin rule. Level 1 was already claimed, so victory added 0 coins. Level 2 paid +5 once (15 → 20) and set `gw.v1.flag.dungeon.2`. A second clear event left coins at 20. Both were restored.

`q_road_dungeon` is not active in this save, so quest progress was NOT_VERIFIED. EXP stayed 370. `gp.*` and `gw.v1.*` stayed separate. Return to the hub did not clear them.

## 7. Logic bugs fixed

None. The loop did not stick, double-spawn, double-pay, or pay on defeat.

## 8. Code files changed

None.

## 9. For Claude — art / UI

No art or UI bug blocked this loop. Not changed: village layout, dungeon tilemaps, HUD, camera.

## 10. Still not verified

- Real keyboard or touch play.
- Walking onto the level 2 exit trigger. The exit was confirmed by `NotifyExitReached`.
- Level 3 waves 2–4 and level 4 Warlord / Cyclops.
- Quest credit while `q_road_dungeon` is accepted.
- The other four class kits.

Nothing here stopped a dungeon from ending.
