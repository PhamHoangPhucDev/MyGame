# GAME01 logic completion

METHOD_PASS unless a row says otherwise. Not REAL_INPUT_PASS. No EXE, commit, or save wipe. Branch `reference_rebuild_r2c`. Unity 6000.3.26f1. `consoleErrors` 0.

Save after both passes: unlock 5, coins 15, EXP 370, blade 1, sprout 3, herb 1, token 10, plots empty, Level 1 best 1174, Level 2 best 832, Level 3 best 1037. Quest `q_ore` is active at 0. `q_road_ore` is active with no progress key. `q_road_kill` stays claimed.

## New tests this pass

Shop, storage, craft, sprout harvest, herb gathering, quest claim, five class effects, the Level 3 extra body, hero death during a wave clear, retry, and a second Cyclops visit.

## Real fix

A full stack still took the payment or the materials.

- Buying a potion at the stack cap of 20 spent 5 coins and added nothing.
- Withdrawing a potion into a full bag deleted the stored potion.
- Crafting a second training blade, whose stack cap is 1, consumed 1 ore and 1 wood and added nothing. A second call did it again.

`Buy`, `Withdraw`, and `CraftBlade` now stop when the bag is at the existing stack cap. `AddItem` reports only the amount that actually fit. Retest: a normal buy spends 5 and adds 1. A full bag refuses the buy and the withdraw. One craft with an empty blade slot consumes one ore and one wood. The next craft returns false and leaves the remaining materials.

## Results

| Check | Result |
| --- | --- |
| Buy with coins, buy without coins, sell only what is owned | METHOD_PASS |
| Deposit, withdraw, extra withdraw stays at 0 | METHOD_PASS |
| Full bag buy, withdraw, and craft | METHOD_PASS after the fix |
| Plant sprout, ignore a second use while growing, harvest once, replant | METHOD_PASS |
| Herb node pays once, then the empty node pays nothing | METHOD_PASS |
| Ore quest claim pays 5 once, opens the farm step, second claim refused | METHOD_PASS |
| Aren, Brom, Lyra, Selene, Vex deal damage | METHOD_PASS. Aren sword 18. Brom about 98 and the wall reduced 100 damage to 17. Lyra about 59. Selene about 175 and the shield absorbed 100. Vex about 63. Stealth ended when Execute was cast. A dead target refused Execute and Shadow Step. |
| Level 3 body during the wave change | Not a bug. Wave 3 budgets 6 and keeps 5 alive. After those 5 die the wave stays open and tops up the sixth. Killing that one clears the wave, alive 0, no coins. |
| Hero death as a wave clears | METHOD_PASS. State became Game Over. Level 1 best stayed 1174. |
| Retry | METHOD_PASS. Wave 1, hero alive. |
| Cyclops visit twice | One Cyclops each visit. EXP stayed 370. |
| Keyboard play | NOT_VERIFIED |

Dungeon 2, 3, and 4 victory results from the previous pass still stand. They were not replayed.

## Code files

- `Assets/Scripts/World/WorldServices.cs`
- `Assets/Scripts/World/WorldSave.cs`

Backup: `IncomingAssets/backup_before_stack_guard/`.

## Owner Logic Decision Register

A. Training Blade ownership. Approved. Quest `q_road_craft` ("Forge a blade") is complete when the player owns `training_blade` in the bag, the weapon slot, or storage. Owning it before the quest is accepted, or before the farm step claims into this step, sets progress to 1/1 and does not claim it. Crafting the blade later still sets that same progress once. Moving the blade does not add progress again and does not clear it. Claim remains one time and this quest pays no coins or EXP. Stack cap stays 1. Craft cost stays 1 ore and 1 wood. A second craft while the bag already holds the blade still fails and spends nothing. Other quests were unchanged. No softlock remains for a player who already owns the blade. The quest title still says "Forge a blade"; that copy can be updated later. It was not changed here.

Code: `Assets/Scripts/World/WorldServices.cs`. Backup: `IncomingAssets/backup_before_blade_quest/`.

METHOD_PASS: no blade stays 0/1; bag, weapon slot, and storage each reach 1/1 on accept; craft after accept reaches 1/1 and spends the materials once; deposit and withdraw leave progress at 1; full-bag craft returns false with ore and wood unchanged; claim succeeds once and the second claim fails; coins stayed 15 and EXP stayed 370; unrelated quest keys matched. The 1/1 progress was still present after leaving play mode, then those two test keys were removed. A second play session was not entered. REAL_INPUT_PASS was not run.

## P1–P7 pass (canonical reader set GAME01_3_THU_MUC_TAI_LIEU_VA_LENH_v1)

The six earlier Owner questions are closed by the Owner answers: fiber gives the new item `fiber`; all 4 Village slots are housing; dungeon first-clear 5 coins stays; Aren uses the designed kit; Brom T3 = Quake, Lyra T2 = Tên Quạt and T3 = Tên Xuyên Rừng, Selene T3 = Mưa Sao Băng; Bulwark is Guard; starter seed ×1; farming counts active time.

Code: new `Assets/Scripts/Progression/` (`WorldTx`, `GameplayClock`, `Gear`, `SkillTree`, `Farming`, `PendingRewards`, `Housing`, `HeroHazards`, `ProgressionMigration`) plus small edits in `Health`, `PlayerMovement`, `PlayerCombat` (+`.R2C`), `ClassCombat`, `LevelFlow`, `WorldSave`, `WorldContent`, `WorldServices`, `WorldSites`, `WorldActivities`, `WorldNavigator`, `WorldFoundation`. Backups: `IncomingAssets/backup_before_p1_p7/`. Recompile clean, no runtime error in the Play session.

QA: Play mode in `GameplayPrototype_Phase4Test`, 176 save keys snapshotted first and restored after (49 restored, 31 test keys deleted; coins 15, EXP 370, blade equipped, sprout 3 confirmed).

- P1 foundation, METHOD_PASS: clock stops in menu, Game Over and at timeScale 0; OutOfCombat blocks at 4.9 s and opens at 5.1 s, same for Lava exit; journal replay is idempotent and a broken journal is kept as `.bad`; class switch blocked in combat, never heals (100/600) and clamps (500 → 320/320); Aren cooldown kept across Brom/Vex and ran 1 s (4 → 3); HP 222/480 restored in a new Play session.
- P2 equipment, METHOD_PASS: second craft denied; armor +10 DEF +40 HP, charm +5 Power +20 HP, no heal on equip, clamp on unequip; hit 100 vs DEF 10 = 91; Power 10 → 110, with node 3% → 113; equipped item cannot be deposited.
- P3 farming and hazards: farming METHOD_PASS (no seed denied, sprout 8 s, fiber 12 s gives fiber, full bag keeps plot READY, paused growth frozen). Lava METHOD_PASS on live frames (QA volume spawned at the hero): 7 ticks = 140 HP in 6.9 s, ignores DEF and the 0.5 damage multiplier, shield absorbs. Water REAL_INPUT_PASS: held D, speed 4.5 → 3.375.
- P4 gems, METHOD_PASS: ruby limit 3 counts bag + sockets; replace denied when the old gem has no room; replace/remove work; stored equipment cannot be edited; emerald +20 HP only when the item is equipped.
- P5 skill tree, METHOD_PASS: all 15 nodes resolve to the Owner-chosen skills; T2 before T1 and T3 below Lv10 Locked; rank cap 3; per-class budget Level−1; reset denied in combat and refunds all; invalid rank counts as 3 spent with 0 effect.
- P6 housing and rewards, METHOD_PASS: select, out of range, missing ore, in combat all denied; build once (3 wood, 2 ore, 20 coins), second build denied, rest sets HP to max. Charm granted once on migration; starter seed pending while bag full then granted ×1; `q_road_ore` claim is one transaction (+5 coins once, opens `q_road_farm`, grants seed).
- P7 regression, METHOD_PASS: Level 1 Game Over, Retry (480/480, DEF kept), 3 waves to Victory, no second payout.
- NOT_EXECUTED: F2 by simulated key (Editor took the key; `Select` passes by method); dash speed inside water; skill damage on a live enemy; Level 2–4 runs; interact key E.

## Risks for the Owner

1. Class Max HP multiplier now also applies inside dungeons (from GL-006).
2. `UNVERIFIED` charm/seed never upgrades, even after a fresh Level 1 clear. A `PENDING` charm stays pending while the player still owns one.
3. Starter seed trigger = `q_road_farm` becomes active (spec does not name the step).
4. Live save: first real Play will migrate `dungeon.1 = 1` to charm PENDING, so the player receives a Basic Charm.
5. Village death keeps the existing instant revive; cooldowns tick on unscaled time during pause (unchanged behavior).
6. No quest has a reward item, so the claim bag-full branch is untested by data.
7. Stale UI text for Claude: "Weapon bonus is not applied yet.", "BUILD NOT AVAILABLE". No UI yet for armor craft, gems, skill tree, unequip.

UI contract for Claude: `Docs/Gameplay/GAME01_UI_API_CONTRACT.md`.

Level 5, Phase 12E, co-op, and dye stay paused.
