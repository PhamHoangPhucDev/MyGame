# GAME01 world framework

Editor only. No EXE, no zip, no commit. Branch `reference_rebuild_r2c`, HEAD `2f554ad`. Snapshot: `IncomingAssets/backup_before_framework`. Save keys written by the smoke test were put back. Dungeon unlock stayed 5. Level 2 best score stayed 832.

## Already here

Combat, five classes, dungeons 1–4, the village, training, gathering, farm, Cyclops, shop, storage, smith, two quests, bag, and `gw.v1` save. None of those systems were rewritten. Level 5 and Phase 12E stay closed. Cyclops stats were not changed.

## Added

`WorldFoundation` is the data table: region, biome, zone, point of interest, interaction, activity, region boss, transition, hazard, housing slot, skill node, gem, and equipment effect. Existing zones keep their layout in `WorldCatalog`. Five new zones are runtime objects in the same campaign scene: Exploration Field, Treasure Area, Ward Field, Second Ridge, and Village Expansion. The map’s MORE page opens them. Each has a return gate to the village.

One chest opens once and pays 8 coins plus a quest token. The ward post spawns two existing Goblin Lv.3 outside the dungeon wave count. Its coin reward runs only when both die. Water and lava are id volumes with no damage. Housing has four selectable slots. Second Ridge uses the existing `BossArea` and the same Cyclops roster, so no second boss controller was written.

`HeroTravel` can call the movement override already on the hero. It is off unless `Enabled` is set, and it does not listen for a key. Skill, gem, and equipment rows do not change damage.

## Deferred

Co-op, dye, Dryad sprint as a real move, skill-tree UI, gem application, ward completion rewards in a play test, lava damage, house placement, Goblin Chief, the throne boss, and clip C21. C29 is not a gameplay system.

## Smoke

Compile succeeded. `consoleErrors` 0. Play, then VILLAGE.

| Check | Result |
| --- | --- |
| Hero / camera / EventSystem | 1 / 1 / 1 |
| Training, ore and wood, farm, Cyclops | 3 alive, nodes present, 3 plots, boss connected |
| Explore volumes | water and lava ids match |
| Chest | opened |
| Ward | started, 2 alive. Clear reward not run |
| Second ridge | same BossArea connected |
| Housing | `slot_house` selected |
| Roll | refused while off, accepted while on, then turned off |
| Equipment row | `appliedToCombat` false |
| Save | `gp` 5 / 832 unchanged after restore |

Keyboard travel was not injected. This was not a four-dungeon regression.

## Art for Claude

`Docs/World/GAME01_ART_SLOTS.csv` lists stable ids, the visual slot, the expected art kind, PPU 16, and the runtime object to replace. Logic reads ids from `WorldFoundation` and `WorldContent`. Placeholder tints stay in the installers.

## Still open

The ward reward path is coded and was not completed, because no goblin was killed. Hazard volumes do not hurt the hero. Sprint and roll are not bound, so dungeon movement stays as it was. A second boss still has to be a new roster row plus a `BossArea`; this pass only proved a second zone.
