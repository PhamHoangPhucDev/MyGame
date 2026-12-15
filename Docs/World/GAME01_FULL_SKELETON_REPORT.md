# GAME01 full skeleton

Editor only. No EXE, no zip, no commit. Branch `reference_rebuild_r2c`, HEAD `2f554ad`. One snapshot: `IncomingAssets/backup_before_skeleton`. Existing `gp.*` and `gw.v1.*` values were restored after the smoke test. Dungeon unlock stayed 5. Level 2 best score stayed 832.

## Result

PLAY → VILLAGE → Training, Resource, Farm, Boss, and the dungeon board all open in the existing campaign scene. Shop, craft, storage, and two quests ran through their methods. Real keyboard play was not driven.

## Already in the project

Combat, the five class kits, the Aren hero, `WorldNavigator`, `WorldSave`, `GameProgress`, dungeons 1–4, the training yard, ore/wood nodes, three farm plots, and the Cyclops arena. Level 5 and Phase 12E stay unbuilt. Cyclops HP and skill numbers were not changed.

## Added this pass

- `WorldContent` holds items, NPCs, two training groups, two quests, one recipe, the herb node, and the day length.
- `WorldEvents` connects gather, kill, dungeon clear, and boss defeat to quests and the dungeon coin hook.
- `WorldServices` places Mira (shop), Bram (smith), Lark (quests), Nell (storage), the map post, and a locked Future gate. It also runs the clock tint and the corner zone label.
- The bag now shows level, EXP to next, coins, and the weapon slot. Equipping the training blade stores the id only. It does not change hero damage.
- Training alternates Goblin and Goblin Archer groups (cap 3, 8 EXP, 6s respawn). A dummy with a hurtbox shows the last hit and revives. It is not registered with the wave spawner.
- Resource field has a third Herb node on the same gather component.
- Clearing a dungeon raises `WorldEvents` after `RecordRun` and grants 5 coins. Score, stars, and wave balance are unchanged.

## Stub or limited

| Piece | State |
| --- | --- |
| Future region | Locked sign and a map row. No new map. |
| Quest goals Harvest, Clear Dungeon, Defeat Boss | Types exist. The two playable quests are Bring Ore and First Blood. |
| Day / night / weather | 120s cycle, Day/Night and Clear/Rain text, full-screen tint. No shader or particles. |
| World map / minimap | Button list plus a "Here: zone" label. No drawn map and no pathfinding. |
| Training dummy hits | Hurtbox and Health are on the dummy. A real swing was not injected. |
| Equipment | Slot save only. |
| Level 5, Boss Warlord, skill tree, co-op, lava/water, ward events, dye, roll/sprint, house building | Future modules. Not invented here. |

## Scene

One scene: `Assets/Scenes/GameplayPrototype_Phase4Test.unity`. Zones are runtime objects under `WorldRoot` (Hub, Training, Resource, Farm, Boss). The scene file was not saved from play.

```
LevelFlow  → dungeon 1–4, gp.*
WorldNavigator → zones, bag, dungeon board
WorldServices → shop, smith, quests, storage, map, clock
WorldSave (gw.v1.*) ← WorldContent
WorldEvents ← training, gather, farm, boss, dungeon clear
```

## Main files

- `Assets/Scripts/World/WorldContent.cs`
- `Assets/Scripts/World/WorldEvents.cs`
- `Assets/Scripts/World/WorldServices.cs`
- `Assets/Scripts/World/WorldSave.cs` (coins, storage, equipment, quests, stack cap)
- `Assets/Scripts/World/WorldActivities.cs` (two train groups, boss event)
- `Assets/Scripts/World/WorldNavigator.cs` (install services, bag lines, zone label)
- `Assets/Scripts/Level/LevelFlow.cs` (one dungeon-clear event after `RecordRun`)

## Smoke test

Editor play, method and UI state. Not a keyboard pass. Not a player EXE.

| Check | Result |
| --- | --- |
| Compile | PASS, `consoleErrors` 0 |
| Village from menu | PASS, current zone Hub |
| Hero / camera / EventSystem / navigator | 1 / 1 / 1 / 1 |
| Training | 3 alive, archer roster used, dummy present |
| Resource | ore, wood, herb |
| Farm | 3 plots |
| Boss | Cyclops spawned once |
| Dungeon board | START 1 clickable, then closed |
| Sell 3 ore, buy 1 potion | PASS |
| Craft blade and equip | PASS |
| Deposit and withdraw ore | PASS (needs ore in the bag) |
| Bring Ore and First Blood | both reached done |
| Dungeon coin listener | +5, then keys restored |
| `gp` unlock / L2 score | 5 / 832 before and after |

## Still open

No compile errors and no data-loss bug found. The dummy was not hit with a real attack. Keyboard travel between gates was not injected. Placeholder blocks are ready for later art on `WorldVisual` and the service panel. Add a dungeon, crop, recipe, or boss by adding a row in `WorldContent` and reusing the current flow.
