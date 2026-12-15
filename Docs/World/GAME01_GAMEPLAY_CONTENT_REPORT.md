# GAME01 gameplay content

METHOD_CALL. Not a REAL_INPUT pass. No EXE, no commit. Branch `reference_rebuild_r2c`, HEAD `2f554ad`. Snapshot: `IncomingAssets/backup_before_content`. The chain keys written by the test were removed. EXP and coins returned to 0. Dungeon unlock stayed 5. Level 2 score stayed 832.

## The road

Lark offers one chain. A step must be claimed before the next one starts. Progress and completion stay in `gw.v1.quest.*`.

1. Clear the yard. Kill one goblin group. Reward 5 coins. A goblin kill also drops one quest token.
2. Bring ore. Gather one ore. Reward 5 coins.
3. Harvest a sprout. Plant, wait out the 8 second grow, harvest. The test moved the plot clock back and used the real harvest.
4. Forge a blade. Craft consumes 1 ore and 1 wood.
5. Clear depth 1. The dungeon-clear event counts once the step is active. The 5 dungeon coins still pay only once.
6. Defeat Cyclops. The boss-defeat event completes it. Claim pays 10 coins and 10 EXP, then sets `unlock.wild`. The future sign then says the next region is marked. There is still no new map.

Compile succeeded. `consoleErrors` 0. One hero. The bag shows level, the current step, coins, and the ore, wood, and sprout counts.

## Reused

`WorldContent` rows, `WorldEvents`, `WorldSave`, the training yard, gather nodes, farm plot, smith recipe, dungeon hook, and Cyclops event. No new manager. Hero damage, HP, and cooldowns were not changed. The weapon slot still does not raise damage. LIMITED.

Added rows, not new systems: six chain quests, one loot row, one dungeon payout, one boss payout that records the existing 25 EXP, one region-unlock flag, and a second crop row named Fiber that is data only. The planted crop is still the sprout.

## Still placeholder

NPC, road, nodes, and plots are tinted blocks. Fiber is not plantable yet. The unlocked region has no zone. Keyboard play was not driven.
