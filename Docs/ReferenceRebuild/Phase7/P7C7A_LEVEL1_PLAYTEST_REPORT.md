# P7C.7A — Level 1 playtest

Result: **BLOCKED — MANUAL INPUT QA REQUIRED.**

Level 1 can be started and Wave 1/4 is on screen. The four-wave victory, Game Over/Retry, and real keyboard control were not completed. Visual fidelity to the clips stays **OPEN**. This is not a playable pass and not an art pass.

No gameplay file was edited. PlayerPrefs were read before and after: unlock 5, L1 1174/40/3/14.52, L2 832/22/3/21.49, L3 1037/30/3/21.13, L4 953/16/3/7.52. Unchanged.

## 1. Git baseline

- Branch `reference_rebuild_r2c`. HEAD `2f554ad`. Also present: `0cb5172`, `a79eb1b`.
- `stash@{0}` untouched. No reset, clean, merge, amend, commit, or push.
- Scene backup: `IncomingAssets/backup_before_phase7c7a/`. Prefs copy: `playerprefs_snapshot.txt` in that folder.
- Scene was not restored from git. It is not dirty. Compact tree is still the one saved in 7C.6C.1.

## 2. What actually ran

Editor play of `GameplayPrototype_Phase4Test`. `PlayFromMenu(false)` is the PLAY button’s method, not a mouse click. Portrait 576×1024 and landscape 1920×1080 were set. Shots: `P7C7A_shots/wave1_spawn.png`, `wave1_landscape.png`.

Desktop keyboard injection was unavailable, so no key was sent into a focused Game view or a Windows player.

## 3. Method

| Code | Meaning |
| --- | --- |
| REAL_KEY | A key reached a focused Game view or the Windows player. Not done. |
| INPUT_SYSTEM_QUEUE | `Keyboard.current` state was queued from the editor. The press edge did not land in `ClassCombat.Update`. |
| METHOD_CALL | A function was called directly. Not input evidence. |
| POSITION_SET | The hero transform was moved. Not a walk. |
| OBSERVE | Read live wave, HP, and labels. |

## 4. Keyboard

`ClassCombat.Update` and `PlayerCombat` read `Keyboard.current`. Queuing F2, and later F3 from `onBeforeUpdate`, made `isPressed` true and left the class on Aren slot 0. The press edge never selected Brom or Lyra. F1, F4, F5, R, Space, keys 1–5, and WASD were not sent.

INPUT is **not** PASS. Manual play is required. `PlayerCombat` was not changed.

## 5. Combat

Not tested. Hero stayed 400/400. Three wave-1 goblins stayed near 60 HP and drifted a few tenths of a unit over about 24 seconds of game time. They did not reach the hero. No damage number, combo, death, or sword VFX was produced. No balance values were changed.

## 6. Four-wave victory

**NOT TESTED.** After the menu method, the HUD showed Wave 1/4 and `WaveCount` is 4. Waves 2, 3, 4 and the victory screen were not reached.

## 7. Game Over / Retry

**NOT TESTED.** The hero did not die from gameplay. `DebugKillHero` was not used. Retry was not clicked.

## 8. Save

PASS for “QA did not write the save.” The snapshot matches the post-play read. A victory or retry was not allowed to record a run.

## 9. Tree and environment

Edit-mode checks: 70 trees, one `Tree_Forest_C_Compact` at (4.70, 1.20), `Player_Aren` at (0.20, −6.20), active flag at (−3.15, 6.55), `Tent_GoblinHorn` at (−2.15, 5.80), `DirtCorners` active. A `LevelExitGate` sits at (0.30, 8.20), near the stated exit (0.2, 8). It was not walked to.

Position-set only: hero at (4.70, 2.50) set compact canopy to 0.40 and the trunk stayed 1.00. Returning the hero to spawn set the canopy back to 1.00. Walking around the trunk, campfire, and tent was **NOT TESTED**. Grass tiles were not recounted; they were not edited.

## 10. HUD

Three on-screen names: `SampleHudOverlap` `on=3 pairs=0 px=0`. Six-mob and ten-mob sandbox were **NOT TESTED**. HP bar timing and status icons were **NOT TESTED** because no real hit landed. The spawn shot shows two names close together in the upper right; the sampler did not count an overlap.

## 11. Portrait and landscape

Both views rendered Wave 1 with the HUD. That only proves the aspect switch. It does not prove play.

## 12. Windows build

Succeeded. Not launched. Do not treat this as a playtest.

- `Builds/Level1_Playtest_Windows/Game01_Level1.exe`
- StandaloneWindows64, Development, scene `GameplayPrototype_Phase4Test.unity` only
- 0 errors, 3 warnings, about 86 seconds, about 189 MB
- Warnings: no RuntimePipelineConfig, obsolete `OverlapBoxNonAlloc` in `TreeCanopyOcclusion.cs`, unused `EnemyWorldUI.maxNudge`
- The folder is untracked. Do not commit it.
- Computer control could not start the exe. 9:16 and 16:9 inside the player are **NOT TESTED**.

## 13. Console

Live `consoleErrors = 0` after the play stop. The buffer’s older GUID and vector3Value lines are from earlier sessions.

## 14. Video fidelity

See `P7C7A_VIDEO_DIFF.csv`. Contact sheets only. No MP4. No percent score.

The dirt lane is still one column. 69 trees are still the A/B egg. Combat numbers in the clips were not reproduced.

## 15. Bugs

No new P0 or P1 was proven.

- P2 note, not filed as a defect: queued keyboard state does not select a class. That is the editor harness missing `wasPressedThisFrame`, until a focused player shows the same miss.
- Build warnings above are existing compile/pipeline notes. Not changed in this QA pass.

## 16. Gate

**BLOCKED — MANUAL INPUT QA REQUIRED.**

VISUAL FIDELITY remains OPEN.

## 17. Files

No gameplay script or scene edit. Added:

- `Docs/ReferenceRebuild/Phase7/P7C7A_LEVEL1_PLAYTEST_REPORT.md`
- `Docs/ReferenceRebuild/Phase7/P7C7A_TEST_MATRIX.csv`
- `Docs/ReferenceRebuild/Phase7/P7C7A_VIDEO_DIFF.csv`
- `Docs/ReferenceRebuild/Phase7/P7C7A_shots/`
- `IncomingAssets/backup_before_phase7c7a/`
- `Builds/Level1_Playtest_Windows/` (untracked, do not commit)

## 18. Rollback

Nothing in the scene needs a rollback. Delete `Builds/Level1_Playtest_Windows/` if the player is not wanted. The prefs snapshot is only a record; the live prefs were not changed.

## 19. Manual checklist

On the exe, or in a focused Game view:

1. Click PLAY. Confirm Wave 1/4.
2. F1–F5 change Aren, Brom, Lyra, Selene, Vex.
3. WASD moves. R and Space hit. Keys 1–5 cast the active class.
4. Clear waves 2, 3, and 4. Reach Victory. Confirm the save did not need to be the owner’s only copy.
5. Die from enemy hits. Game Over. Retry. One hero, wave reset, no duplicate HUD.
6. Walk under the compact tree and back out. Confirm alpha 0.40 then 1, trunk stays solid, sword still visible.
7. Portrait and landscape in the player.
