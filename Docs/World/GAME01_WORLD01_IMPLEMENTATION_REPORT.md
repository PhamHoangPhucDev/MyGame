# GAME01 WORLD-01

Result: the village skeleton runs in the editor. The loop below is **METHOD_CALL**, not a keyboard play. The Windows player was built and **not launched**.

## Reused

One hero, one camera, one EventSystem. `Player_Aren`, `PlayerCombat`, `ClassCombat`, dungeon waves, and `GameProgress` (`gp.*`) were not retuned. Training uses `EnemySpawner.SpawnGoblin`. The boss area uses `SpawnR2C` on the existing Cyclops roster entry, with the roster's own HP and damage. Dungeon maps still switch through `LevelMapController`.

## New

`Assets/Scripts/World/`

- `WorldCatalog` holds zone layout, training cap, gather uses, crop time, and boss EXP.
- `WorldSave` uses only `gw.v1.*`. It does not write `gp.*`.
- `WorldNavigator` shows one zone at a time and moves the existing hero.
- Training, ore, wood, three farm plots, and the Cyclops arena are activities on those zones.
- Interact binding defaults to E and can be replaced with F or G in `gw.v1.interact`.

The village is built at runtime inside the campaign scene. Level 1–4 tilemaps were not edited. The scene file stayed clean.

## Flow

Main Menu **VILLAGE** opens the hub. **LEVEL SELECT** and **CONTINUE** still start the dungeon campaign.

Warden opens Level 1–4 from the existing unlocks. Leaving a dungeon, including GAME COMPLETE, can return to the village. GAME COMPLETE still ends only the four-level chain.

Each activity has a Village gate. Escape, or the Menu post, returns to the main menu.

## Tests

| Step | Method | Result |
| --- | --- | --- |
| Menu to hub, 1 hero, 1 camera, maps hidden | METHOD_CALL | PASS |
| Warden to Level 1 wave 1/4, then back | METHOD_CALL | PASS |
| Menu stays hidden after the return | METHOD_CALL | PASS |
| Training 3 goblins, 8 EXP each | METHOD_CALL | PASS |
| Respawn fills the cap again after 6.4s | METHOD_CALL | PASS |
| Ore 2, node empty, then ready again; wood 1 | METHOD_CALL | PASS |
| Plant, harvest sprout, plot empty | METHOD_CALL | PASS |
| Plot and ore still present on the next Play | OBSERVE | PASS, then test keys deleted |
| Cyclops spawned from the roster and died | METHOD_CALL | PASS |
| `gp` unlock 5 and Level 2 832/21.49 | OBSERVE | unchanged |
| WASD, E, mouse, F1–F5 | REAL_INPUT | NOT TESTED |
| Editor game view | OBSERVE | stayed 1920×1080. Portrait profile switches; the 576×1024 frame was not resized here |
| Console | OBSERVE | 0 errors |

Shot: `Docs/World/hub_village.png`.

## Build

`Builds/Game01_WorldSkeleton_Windows/Game01_World.exe`

Succeeded, 0 errors, about 120 MB. Scene argument was only `GameplayPrototype_Phase4Test.unity`. Not launched.

Warnings already known: missing RuntimePipelineConfig, obsolete canopy overlap, unused label field.

## Waiting on art

NPC, gates, nodes, plots, and the arena are tinted placeholders with separate visuals. No new pixel art.

Not built from the clip catalog: town shop, weather, day and night, quests, minimap, training dummy, creature gathering. C21 was never decoded. See `GAME01_REFERENCE_FEATURE_MATRIX.csv`.

## Files

Changed: `LevelFlow.cs`, `LevelFlowUI.cs`, `LevelMapController.cs`.

Added: `Assets/Scripts/World/*.cs`, this report, the matrix, the shot.

Backup: `IncomingAssets/backup_before_world01/`.

No commit and no push. Level 5 and Phase 12E were not opened.
