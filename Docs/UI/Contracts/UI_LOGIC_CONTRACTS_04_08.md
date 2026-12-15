# UI ↔ Logic contracts, tasks 04–08

## Update 2026-10-28: logic delivered, UI wired

Cursor's `Assets/Scripts/Progression/` logic is now wired into the UI. The UI calls only these APIs and reads `WorldServices.LastResult` and the `GameplayClock` deny text.

| Task | UI now | Logic API used |
|---|---|---|
| 03 Equipment | Item detail: EQUIP / UNEQUIP, stats, socket. HERO tab: 3 slots with stats and gem, plus BONUS totals | `Gear.Equip`, `Unequip`, `IsEquipped`, `Socket`, `TotalPower` / `TotalDef` / `BonusMaxHp` |
| 04 Farming | Farm plate: seed counts, crop per plot, EMPTY / seconds left / READY | `Farming.State`, `CropAt`, `Crop`, `SecondsLeft` |
| 05 Skill Tree | SKILLS tab: class, points, 3 tiers, rank stars, + per tier, free RESET | `SkillTree.ActiveClassId`, `Budget`, `Find`, `TierOpen`, `Rank`, `Upgrade`, `ResetActive` |
| 06 Gems | Shop: 3 gems with stats and owned/cap. Item detail: insert / replace / remove | `Gear.Gems`, `GemOwned`, `GemTypeLimit`, `InsertGem`, `ReplaceGem`, `RemoveGem` |
| 07 Housing | Housing plate: slot, cost, stock; BUILD / REST button | `Housing.Selected`, `Built`, `HasHouse`, `IsSlot`, `Build`, `Rest`, costs |
| 08 Shop / Forge / Rewards | Shop in two columns with seeds and gems. Forge with Blade and Armor recipes. HERO tab shows the reward states | `Buy`, `Gear.Craft`, `Gear.OwnedCopies`, `PendingRewards.Get` |

The disabled states use the same gate as logic: `GameplayClock.CheckOutOfCombat`, via `WorldServices.UiGate()`. The bag re-draws when the gate changes.

**Item icons.** Seeds, fiber, armor, charm and the gems use stand-in kit sprites until the task 10 icons are approved.

## Hazards (Water / Lava). Status: no new UI needed

**Logic.** `HeroHazards` exposes `InWater` and `InLava`.
- Water slows the hero (`WaterMultiplier` 0.75).
- Lava does 20 damage per tick and sets `GameplayClock.SetLava`.

**What the UI already shows.**
- Any lava block shows through the existing gate: `GameplayClock.DenyText(Deny.Lava)`, "Too close to lava (Ns)".
- That gate covers EQUIP, gems, skill rank and reset, BUILD and REST.
- Lava damage shows on the existing HP bar and damage popups.

**Not added, per the spec.** No new hazard VFX or icon. If the Owner wants a status icon, read `InWater` / `InLava` from `HeroHazards` and use the existing buff row in `SkillHotbarUI`.

## QA with save writes (2026-10-28, Owner approved; save backed up and restored)

Real clicks (REAL_INPUT) were used where a UI button exists. Logic calls (HANDLER) were used where play needs walking or the E key.

| Check | Result |
|---|---|
| Buy seed and Ruby | REAL_INPUT_PASS: coins 15 → 14 → 4 |
| Gem cap 3/3 | REAL_INPUT_PASS: BUY is disabled |
| Insert gem | REAL_INPUT_PASS: PWR 5 → 8, applied once |
| Replace gem | REAL_INPUT_PASS: Sapphire in, Ruby back to the bag |
| Remove gem with a full bag | REAL_INPUT_PASS: refused, nothing lost, BAG FULL shown in the window |
| Craft Armor | REAL_INPUT_PASS: 2 ore + 2 wood used, button shows OWNED |
| Equip Armor | REAL_INPUT_PASS: DEF 15, Max HP 440, current HP unchanged |
| Charm in storage | HANDLER_PASS (Deposit): HERO shows IN STORAGE; Equip refused with "Not in bag" |
| Plant Sprout and Fiber | HANDLER_PASS: plate counts 8s / 12s |
| Pause (timeScale 0) | Clock frozen for 3 s |
| Harvest | HANDLER_PASS: sprout +1, fiber +1 (not herb) |
| Harvest with a full bag | HANDLER_PASS: refused, crop stays READY |
| Housing select | HANDLER_PASS |
| BUILD | REAL_INPUT_PASS: 3W 2O 20C taken |
| REST | Locked while in combat. REAL_INPUT_PASS after the 5 s wait: HP 313 → 440 |
| Skill ranks per class | HANDLER_PASS: Aren rank kept; Brom has its own 7 points; upgrading Aren while Brom is active is refused |
| Game Over → RETRY | REAL_INPUT_PASS |
| Victory → MAIN MENU | REAL_INPUT_PASS |
| Keyboard (I key, E key) | BLOCKED: the simulated keys did not reach the game. Needs a manual check. |

**UI fixes made during this QA.**
- Gem button labels.
- Refused-action reason shown inside the bag window.
- Forge stats line overflow.
- Victory title fits the portrait panel.
- Wave and objective plates and the banner hidden on Game Over and Victory.

The sections below are the original contract, kept for reference.

**Date:** 2026-10-28.

**Rule:** the UI reads a view model and sends intents. Cursor owns every rule, every save write and every clock. Names below are placeholders; Cursor confirms them against the source.

## 04 Farming. Status: WIRED (read-only), LIMITED

**Wired now.**
- A zone plate in the Farm zone shows the crop name and each of the 3 plots as EMPTY, GROWING or READY.
- Data comes from `WorldNavigator.Plots[i].Planted` and `.Ready`, plus `WorldCatalog.TestCrop`.

**Where the logic differs from the spec** (for Cursor to fix):

| Area | Logic today | Spec |
|---|---|---|
| Ready check | `FarmPlot.Ready` uses `WorldSave.UnixNow()` (real time) | Gameplay clock |
| Crops | Only `TestCrop` (Sprout) can be planted | Sprout and Fiber |
| Fiber output | `fiber` gives `herb` in `WorldContent.Crops` | Fiber, not Herb |
| Seeds | No seeds; planting is free | Sprout Seed 1 coin, Fiber Seed 2 coins |
| Full bag | Harvest calls `AddItem` with no capacity check | Full bag must not lose a READY crop or take the product |

**Needed per plot.**
- View model: state, crop id and name, and `remainingActiveSeconds` from logic.
- Plant: `canPlant` and `disabledReason`.
- Harvest: `canHarvest`, and a result when the bag is full.
- Intents: Plant(plot, seedId) and Harvest(plot), each returning a result code.

## 05 Skill Tree. Status: CONCEPT (no logic)

No skill tree logic exists. The bag SKILLS tab stays COMING SOON.

**Needed from Cursor.** A view model per active class:
- 3 tiers, each with a rank from 0 to 3 and the rank cap.
- Unlock rules: T1 at Lv2; T2 at Lv5 plus T1 rank 1; T3 at Lv10 plus T2 rank 1.
- `availablePoints = max(0, Level - 1)`, tracked per class.
- Reset is free and allowed only out of combat.
- Intents: RankUp(node) and Reset(), each returning a result code.
- Node ids come from the SV-001 mapping, never from key labels.

**Wireframe (576×1024).**
- Header: class name and points.
- 3 tier rows, each with a node icon, rank pips 0–3 and a lock reason.
- RESET button at the bottom, disabled during combat or on lava.

## 06 Gems. Status: CONCEPT (no logic)

Only `WorldFoundation.Gems` exists, holding a placeholder `gem_blank`.

**Needed from Cursor.**
- Gem data:

  | Gem | Bonus | Price |
  |---|---|---|
  | Ruby | +3 Power | 10 coins |
  | Sapphire | +5 DEF | 10 coins |
  | Emerald | +20 Max HP | 15 coins |

- Ownership cap: 3 of each type, counting socketed, storage and bag.
- One socket per equipment instance. A gem is active only while that item is equipped.
- Intents: Buy, Insert, Remove and Replace, each returning a result code. The UI never takes coins or gems itself.
- Reason codes: `InCombat`, `BagFull`, `CapReached` and `InStorage` (withdraw the item first).

**Wireframe.**
- Mira's shop gets a GEMS section with an owned/cap count per gem.
- The equipment detail screen shows the item's socket.

## 07 Housing. Status: WIRED (read-only), LIMITED

**Wired now.** A zone plate in the Housing zone shows the selected slot, from `WorldFlags.GetText(HousingFlag)`, and `BUILD NOT AVAILABLE`.

**Gaps.**
- `VillageSlots` has only one `HousingSlot` (`slot_house`); the spec has 4.
- There is no build, no "built" state and no rest.

**Needed from Cursor.**
- View model: the 4 slots, each with selected and built flags kept separate.
- Cost: 3 Wood, 2 Ore and 20 coins, with `canBuild` and a reason.
- Rest: `canRest` and a reason (`InCombat`, `Lava`, `Dead`).
- Intents: Select(slot), Build(slot) and Rest(), each returning a result code.
- Only one Basic House. An old save must not build it automatically, and loading must not rest automatically.

## 08 Shop / Quest / Reward. Status: existing windows kept

**Kept as is.**
- Mira's shop, Bram's forge, Lark's quests and Nell's storage all exist.
- Opening one window closes the others. Checked with real input: opening the bag closed the shop.
- Lark's CLAIM stays a manual button.

**Needed from Cursor before the UI changes.**
- Seed and gem stock for Mira.
- A second forge recipe: `basic_armor`.
- Pending one-time rewards (Charm, starter seed), each in one of four states: NOT_ELIGIBLE, PENDING, GRANTED or UNVERIFIED. The UI shows the state and never decides First Clear.
- Full-bag result codes for buy, craft and claim.
