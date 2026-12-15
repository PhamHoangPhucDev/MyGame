# Training UI → logic contract (for Cursor)

Owner of logic: Cursor. Owner of UI: Claude. UI phase A needs **none** of these; phase B waits for them.
Rule: no balance change. Names below are suggestions; keep public contracts stable.

| ID | Need | Suggested API | Used by |
|---|---|---|---|
| T1 | Find the dummy without a name search | `WorldServices.Dummy` (or `TrainingGround.Dummy`) → `Health` | Damage Test panel |
| T2 | Damage source per hit | `CombatEvents.DamageDealt(Health target, int amount, string skillId, KitSlot slot, bool crit)` raised by PlayerCombat/ClassCombat hit paths | Per-skill table, crit count |
| T3 | Dummy presets | `TrainingDummy.SetPreset(id)` with presets e.g. `basic` 200 HP, `tank` 2000 HP + armor, `boss` 10000 HP; read `Preset`, `MaxHp` | Dummy picker |
| T4 | Peaceful testing | `TrainingGround.SetPeaceful(bool)` → stops spawning and despawns current goblins (no EXP/loot), restores on off / zone exit | "YEN TINH" toggle |
| T5 | Class availability | `ClassCombat.HasKit(int slot)`, `ClassCombat.SlotName(int slot)` (read only) | Class chips (grey out empty kit) |
| T6 | Cooldown reset (training only) | `PlayerCombat.ResetCooldowns()` allowed only in `WorldZone.Training` | "HOI CHIEU" button |
| T7 | Optional meter in logic | `DamageMeter` (start/stop/reset, total, dps, hits, max) if logic prefers to own the math; UI phase A does a UI-side sum of `Health.Damaged` | Damage Test panel |

Save: none of these should write `gw.v1.*` keys (training state is session-only), except T3 if the last preset should persist.
