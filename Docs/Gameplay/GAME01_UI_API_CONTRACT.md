# GAME01 UI API contract (read-only for Claude)

Owner of all logic: Cursor. UI calls these static methods only; UI never writes PlayerPrefs. Namespace `GameplayPrototype`. Status of every row: implemented, METHOD_PASS (see `GAME01_LOGIC_COMPLETION_REPORT.md`).

## Result and reason codes

Every action returns `bool`. On `false`, `Outcome.Last` holds the reason; `GameplayClock.DenyText(reason)` gives the default player text. The action also flashes its own message.

`Deny`: `None, Invalid, InCombat, Lava, Dead, BagFull, InsufficientResources, NotOwned, NotEligible, LegacyUnverified, AlreadyDone, Locked, MaxRank, EffectActive, OutOfRange, Equipped, LimitReached`.

Actions that change gear, skills, class or housing need OutOfCombat: `GameplayClock.CheckOutOfCombat()` returns `None` when allowed. Countdown for a disabled button: `GameplayClock.CombatWaitLeft`, `GameplayClock.LavaWaitLeft` (seconds).

## Actions

| Area | Call | Idempotency |
|---|---|---|
| Shop | `WorldServices.Buy(itemId)`, `Sell(itemId)` | one unit per call |
| Storage | `WorldServices.Deposit(itemId)`, `Withdraw(itemId)` | one unit; equipped item denied `Equipped` |
| Craft | `WorldServices.CraftBlade()`, `WorldServices.CraftArmor()` | denied `LimitReached` if owned anywhere |
| Equip | `Gear.Equip(itemId)`, `Gear.Unequip(slot)` slot = `weapon`/`armor`/`accessory` | re-equip is a no-op |
| Gems | `Gear.InsertGem(equipId, gemId)`, `Gear.RemoveGem(equipId)`, `Gear.ReplaceGem(equipId, gemId)` | item must be in the bag |
| Class | `ClassCombat.Select(slot 0..4)` | same slot is a no-op |
| Skill tree | `SkillTree.Upgrade(classId, tier 1..3)` (active class only), `SkillTree.ResetActive()` | +1 rank per call, cap 3 |
| Farming | `Farming.Use(plot 0..2)` (plant sprout seed first, else fiber; harvest when READY), or `Farming.Plant(i, cropId)` / `Farming.Harvest(i)` | full bag keeps READY |
| Housing | `Housing.Use(slotId)` (select → build → rest), or `Housing.Select/Build/Rest` | one house ever |
| Quests | `WorldServices.AcceptQuest(id)`, `WorldServices.ClaimQuest(id)` | claim once, atomic |

## Read-only state

- Items: `WorldSave.GetQty(id)`, `WorldSave.StoreQty(id)`, `WorldSave.Coins`, `WorldSave.Exp`, `WorldSave.Level`, `WorldContent.Items/Recipes`.
- Gear: `WorldSave.Equipped(slot)`, `Gear.IsEquipped(id)`, `Gear.Socket(equipId)` ("" = empty), `Gear.GemOwned(gemId)`, `Gear.GemTypeLimit` (3), `Gear.TotalPower`, `Gear.TotalDef`, `Gear.BonusMaxHp`. Hero: `Health.CurrentHp/MaxHp/Defense/ShieldPoints`.
- Skills: `SkillTree.Nodes`, `Rank(nodeId)`, `RawRank(nodeId)` (−1 = invalid), `Spent(classId)`, `Budget(classId)`, `TierOpen(classId, tier)`, `ActiveClassId()`.
- Farming: `Farming.State(i)` (`Empty/Growing/Ready`), `Farming.CropAt(i)`, `Farming.SecondsLeft(i)` (active seconds).
- Housing: `Housing.Selected`, `Housing.Built`, `Housing.HasHouse`, costs `WoodCost/OreCost/CoinCost` (3/2/20).
- Rewards: `PendingRewards.Get("charm_l1"|"starter_seed")` → `NotEligible/Pending/Granted/Unverified`.
- Hazards: `HeroHazards.InWater/InLava/LavaContact` on the hero.

## Events

`WorldEvents.ItemGained(item, qty)`, `CoinsChanged(delta)`, `ExpGained(exp, levelUp)`, `DungeonCleared(level)`, `EnemyKilled`, `BossDefeated`; `Gear.Changed` (any stat change); `IconClassChanged` on the hero's `ClassCombat` instance; `GameplayClock.Flushing` (before save). Events fire after the save transaction commits.

## Save

All writes go through `WorldTx` (journal `gw.v1.tx.journal`). Keys owned by logic: `gw.v1.equip.*`, `socket.*`, `skill.*`, `cd.*`, `farm.*`, `ent.*`, `house.built`, `hero.hp`, `clock.active`, `ooc.*`, `flag.housing.selected`. UI must not write them.

## Not built (UI to add)

Craft Armor button, gem panel, skill tree panel, unequip button, house build/rest prompt text. Replace stale texts "Weapon bonus is not applied yet." and "BUILD NOT AVAILABLE".
