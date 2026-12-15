# Equipment UI ↔ Logic contract (task 03)

The equipment UI shows only data that already exists. Everything below needs an API from Cursor before the UI can wire it. This is a proposal: names are placeholders until the source is checked.

## What the UI reads now (verified in source, 2026-10-28)

| Need | Existing source |
|---|---|
| Equipped item per slot | `WorldSave.Equipped(slot)` with slots `weapon`, `armor`, `accessory` |
| Items for each slot | `WorldContent.Items[].equipSlot`. Only `training_blade` (weapon) exists. |
| Bag / storage count | `WorldSave.GetQty(id)`, `WorldSave.StoreQty(id)` |
| Stats applied to combat? | `WorldFoundation.EquipEffects[].appliedToCombat`. It is `false` for `training_blade`. |
| Equip action | `WorldServices.EquipBlade()`, for the training blade only |

## Missing: needed from Cursor

1. **Item data**
   - `basic_armor` (Armor): +10 DEF, +40 Max HP.
   - `basic_charm` (Accessory): +5 Power, +20 Max HP.
   - Real stat effects for `training_blade`: +5 Power.
2. **Read-only view model per slot.** Fields:
   - item id and name
   - location: Equipped, Bag, Storage or None
   - stat lines, as values the game actually applies
   - `canEquip` and `canUnequip`
   - `disabledReason`: `InCombat`, `Lava`, `Dead`, `BagFull`, `NotOwned` or `StoredOnly`
3. **One equip and unequip API for every item.**
   - It returns a result code; the UI shows the text for that code and never writes `WorldSave` itself.
   - It must check ownership, slot and capacity, the OutOfCombat gate (5 s of active play), the Lava gate, and the Max HP clamp on unequip.
   - It must never apply a bonus twice.
4. **Effective stats.** Power, DEF and Max HP after equipment, for the HERO tab.

## UI states that are ready once the API exists

- Slot frame: locked (no item in data), empty, or selected (equipped).
- Location text: `EQUIPPED`, `IN BAG`, `IN STORAGE`, `NOT OWNED`.
- `NO STATS YET` while `appliedToCombat` is false.
- Reason texts:
  - `Leave combat to change gear`
  - `Step off the lava`
  - `Bag is full`
  - `Take it out of storage first`

## Not done on purpose

- No unequip button: there is no unequip API.
- No stat numbers: the stats are not applied in combat yet.
- No mock values.
- The item detail EQUIP button only calls `EquipBlade()`. Before this task it wrote `WorldSave.Equip` directly for other items.
