# P7C.7B — Windows player and input

BUILD_SUCCESS: yes. The exe from 7C.7A is still on disk.
PLAYER_LAUNCHED: no.
REAL_INPUT_VERIFIED: no.
FULL_LOOP_VERIFIED: no.
VISUAL_FIDELITY_OPEN: yes.

Result: **BLOCKED_MANUAL_TEST.**

The desktop control helper could not start. Another session already owns the computer-use channel. No key was sent, the exe was not started, and no player screenshot was taken. Unity editor keyboard injection from 7C.7A was not repeated.

## 1. Git

Branch `reference_rebuild_r2c`. HEAD `2f554ad`. `0cb5172` and `a79eb1b` are in the log. `stash@{0}` is unchanged. No reset, clean, merge, amend, commit, or push. The Level 1 scene was not restored and was not edited.

## 2. Build files

`Builds/Level1_Playtest_Windows/` contains `Game01_Level1.exe`, `UnityPlayer.dll`, `Game01_Level1_Data`, and `Game01_Level1_Data/level0`. That `level0` is the single scene passed to the 7C.7A build: `Assets/Scenes/GameplayPrototype_Phase4Test.unity`. Missing sprites were not rechecked inside a running player.

## 3. Why the exe was not started

Seeing the window and sending keys needs the desktop helper. It refused with: another process owns the computer-use pipe. Check the Cursor Computer Use output channel, or close the other session that is using it. This phase did not call `Start-Process` on the exe, because a start with no picture and no way to close a focused window is not a launch proof.

There is no `Player.log` under `%USERPROFILE%\AppData\LocalLow\DefaultCompany\My project`. That folder exists. The standalone registry key `HKCU\Software\DefaultCompany\My project` does not exist yet, so this player build has not written its own save.

## 4. Input diagnosis

This is a test-tool limit, not a proven game bug.

`ClassCombat.Update` and `PlayerCombat` read `Keyboard.current` and `wasPressedThisFrame`. In 7C.7A, a queued F2 and a queued F3 made `isPressed` true while the class stayed Aren. The press edge was applied outside `MonoBehaviour.Update`, so the gameplay code never saw a new press. `ClassCombat.Select()` was not used as a substitute. The editor `simulate_key` path does not feed this keyboard device. No second injection was run.

A real pass needs a focused `Game01_Level1.exe` or a focused Game view, with a physical key or a desktop key that the window actually receives.

## 5. Controls, loop, combat

F1–F5, WASD, R, Space, and skills 1–5: **BLOCKED**. See `P7C7B_INPUT_MATRIX.csv`.

Wave 1 through Victory, damage numbers, combo, death, and Retry: **NOT TESTED**. They were not simulated with victory or retry method calls.

In 7C.7A the hero stood at (0.20, −6.20) and the nearest goblin was about 5.7 units away. Goblin detection defaults to 5.2 (`R2CMonsters.aggro`). Not running to the spawn is consistent with that radius. It is not filed as an AI bug. Chase, melee, and archer shots inside that radius were not tested. AI values were not changed.

## 6. HUD and art

No new overlap was measured. Tree C Compact, the horn tent, dirt corners, grass, the flag, and the label safe zone were not edited. Portrait and landscape inside the player were not captured.

## 7. Save

Company `DefaultCompany`, product `My project`.

Editor prefs backup: `IncomingAssets/backup_before_phase7c7b/editor_prefs.reg`.
The 7C.7A numbers are still the live editor record: unlock 5, L1 1174/40/3/14.52, L2 832/22/3/21.49, L3 1037/30/3/21.13, L4 953/16/3/7.52.
`PlayerPrefs.DeleteAll` was not used. Nothing was written back over the save.

The Windows player, once launched, uses its own registry key, not the editor key. A future playtest should export `HKCU\Software\DefaultCompany\My project` before the first victory.

## 8. Build warnings

None of the three warnings were treated as a play blocker, and none were “fixed.”

| Warning | Kind | Play effect |
| --- | --- | --- |
| No RuntimePipelineConfig | Package pipeline missing | Disables that package in the player. It is not evidence of missing sprites. |
| `OverlapBoxNonAlloc` obsolete in `TreeCanopyOcclusion.cs` | Compile warning | The old call still runs. |
| `EnemyWorldUI.maxNudge` unused | Compile warning | No runtime effect. |

No player frame exists, so a wrong render pipeline was not observed.

## 9. Bugs

No new P0 or P1. `P7C7B_BUGS.csv` records the blocked input and the aggro note.

## 10. Files

No gameplay file changed. Added:

- `Docs/ReferenceRebuild/Phase7/P7C7B_WINDOWS_PLAYTEST_REPORT.md`
- `Docs/ReferenceRebuild/Phase7/P7C7B_INPUT_MATRIX.csv`
- `Docs/ReferenceRebuild/Phase7/P7C7B_BUGS.csv`
- `Docs/ReferenceRebuild/Phase7/P7C7B_MANUAL_TEST_CHECKLIST.md`
- `IncomingAssets/backup_before_phase7c7b/editor_prefs.reg`

`P7C7B_shots/` has no images. A blank shot was not invented.

## 11. Next step

Follow `P7C7B_MANUAL_TEST_CHECKLIST.md` on the exe. Do not start Level 2 from this result.
