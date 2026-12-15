# GAME01 playable graybox

Editor only. No EXE, no commit. Branch `reference_rebuild_r2c`, HEAD `2f554ad`. Snapshot: `IncomingAssets/backup_before_graybox`. Dungeon unlock stayed 5. Level 2 score stayed 832. The ore and farm keys used by the smoke test were restored.

REAL_INPUT NOT TESTED. The hero was moved by code onto each point. WASD was not pressed.

## What you can play

Play, then VILLAGE. The hub is one street. Spawn is at the south end. Shop, smith, quest, and storage stand on the sides. The map post and the Warden are on the street. Four gates sit on the north road: Training, Farm, Resource, Boss. A locked Future sign is past them. A dirt-colored path marks the street. Colors live in `WorldGraybox`, not in the shop or quest rules.

Standing on a person or a gate and pressing E uses the interaction that was already there. Walking onto a gate also enters. The return gate in each activity is 3.6 units south of the spawn, so entering a zone does not send you straight back.

| Loop | Result |
| --- | --- |
| Compile, one hero, one camera | PASS, `consoleErrors` 0 |
| Village points in range: Warden, Mira, Bram, Lark, Nell, four gates | PASS |
| Warden opens START 1 | PASS |
| Shop, smith, quest, storage panels | PASS |
| Training | 3 enemies alive |
| Resource | Mining while standing on the node added ore |
| Farm | Standing on plot 0 planted |
| Boss | Cyclops spawned |
| Return to village | PASS |
| Save `gp` | unchanged |

Camera zoom and combat numbers were not changed. The street fits the existing portrait view: gates are 1.8 apart and their talk circles do not overlap.

## Still placeholder

Every body, road, gate, node, and plot is a tinted block. No new sprite was drawn. Later art replaces the object named in `Docs/World/GAME01_ART_SLOTS.csv`.

## Not a blocker

Keyboard play was not driven, so this is not a REAL_INPUT pass. The training dummy was not hit. Ward clear, lava damage, sprint, and Level 5 were left as they were.
