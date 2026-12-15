# GAME01 core loop

METHOD_CALL. Not a REAL_INPUT pass. No EXE, no commit. Branch `reference_rebuild_r2c`, HEAD `2f554ad`. Snapshot: `IncomingAssets/backup_before_coreloop`. Keys written by the test were restored. Dungeon unlock stayed 5. Level 2 score stayed 832.

## Loop

Village → accept both quests → one training goblin dies → EXP +8 and First Blood becomes 1/1, coins not paid yet → ore node and wood node → Bring Ore becomes 1/1, still unpaid → back to the village → claim pays 10 coins once → craft uses 1 ore and 1 wood → the blade is stored in the weapon slot → a dungeon-clear event pays 5 coins the first time and 0 the second → changing zone does not clear EXP, coins, or the quest.

Compile succeeded. `consoleErrors` 0. One hero, one camera, one EventSystem.

The prompt line stacks what happened in the same moment: EXP, quest progress, ore or wood added, coins, claim, craft, equip, level up, dungeon reward.

## Rules

- Level is still `1 + EXP / 50`. Adding the remaining EXP moved level 1 to 2, then the test put the old EXP back.
- Quest coins are paid only when Lark's claim runs, and a second claim is refused.
- Dungeon world coins are once per level. `gp.*` is untouched.
- Boss EXP stays +25 on every Cyclops defeat. That path was not killed in this test.
- The weapon slot saves `training_blade` and does not change hero damage. LIMITED.

## Files

`WorldEvents.cs`, `WorldSave.cs`, `WorldNavigator.cs`, `WorldServices.cs`. No new system. Camera and combat numbers were not changed.

## Still open

Keyboard play was not driven. The Cyclops was not killed in this pass. Nothing blocked the chain above.
