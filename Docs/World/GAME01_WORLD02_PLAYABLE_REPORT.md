# GAME01 WORLD-02

Result: **PARTIAL**. The village can be clicked into, and the interactions reject a far target and accept a close one. Real keyboard and mouse play was not done, and the new exe was not launched.

## What a player can do

Main Menu **VILLAGE** enters the hub with the existing hero. WASD is the movement already on that hero. E is the interact key. I and the BAG button open ore, wood, sprout, and EXP.

Warden opens START 1–4. The board now has a raycaster and draws above the dungeon HUD, so those buttons can be clicked. Locked levels stay disabled. VILLAGE on the dungeon result returns to the hub. GAME COMPLETE still ends only the four-level chain.

Training spawns 3 goblins. Gathering only succeeds inside the node radius. Farm plots keep a planted crop when you leave and come back, and the crop is not ready on the same frame. The Cyclops arena has one boss, including after leaving and entering again.

## Fixes

- Dungeon list could be seen but not clicked. It now receives UI clicks.
- There was no bag. I and BAG show the existing world save.
- A node or plot could be collected without standing on it. Distance is now required.
- Cleared enemies are turned off immediately, so a re-entered arena does not keep the previous boss.

No combat numbers, ground art, or new sprites were changed. `gp.*` was not rewritten. The QA ore and plot keys were deleted afterward. Unlock is still 5. Level 2 is still 832/21.49.

## Input

**REAL_INPUT NOT TESTED.** WASD, E, R, Space, skills, and mouse clicks were not sent. Editor key injection was not tried again. Training kills and the Cyclops fight are not a player pass.

Checklist: `Builds/Game01_WORLD02_Playable_Windows/README_PLAY.md`.

## Build

`Builds/Game01_WORLD02_Playable_Windows/Game01_WORLD02.exe`

Succeeded, 0 errors, about 120 MB. Only the campaign scene was passed in. Not launched. This is not the WORLD-01 exe.

## Still placeholder

NPC, gates, nodes, and plots are tinted blocks. Shop, weather, quests, and extra crops were not added.

## Files

`WorldNavigator.cs`, `WorldActivities.cs`, `WorldWidgets.cs`, `EnemySpawner.cs`.

Backup: `IncomingAssets/backup_before_world02/`.

No commit and no push. Stopped after WORLD-02.
