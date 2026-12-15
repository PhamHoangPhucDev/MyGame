# 09 Cross-UI QA (2026-10-28) and 10 Art brief

## 09 QA results

- **Unity:** 6000.3.26f1, Play Mode.
- **Order tested:** portrait 576×1024 first, then landscape 1920×1080.
- **Skill used:** `unity-focused-qa`.

| Check | Result | Type |
|---|---|---|
| Compile, console errors | 0 errors | VERIFIED |
| One EventSystem, one enabled camera, one Player | 1 / 1 / 1 | VERIFIED |
| Menu → Village (VILLAGE button) | PASS | REAL_INPUT_PASS |
| Map → Farm / Housing travel | PASS | REAL_INPUT_PASS |
| Shop open | PASS | HANDLER_PASS (`OpenService`); the E key was not simulated |
| Bag button while shop open → shop closes | PASS | REAL_INPUT_PASS |
| Dungeon board open | PASS | HANDLER_PASS |
| START → Playing | PASS | REAL_INPUT_PASS |
| Skill 3 click → cooldown `7.0`, key label hidden | PASS | REAL_INPUT_PASS |
| HP bar matches `Health` (400/400 → ratio 1.00) | PASS | VERIFIED |
| Pause → RESTART → Playing, wave 1 | PASS | REAL_INPUT_PASS |
| Save unchanged before vs after | coins 15, exp 370, blade 1, equipped blade, best L1 1174 | VERIFIED |
| Victory, Game Over, Retry from Game Over | NOT_RUN | Victory writes progress; Game Over needs the hero to die |

**Screenshots** in `Docs/UI/screens_runtime/`:
- Task 03, equipment: `P15_equipment_task03`, `L17_equipment_task03`
- Task 04, farming: `P26_farming_task04`, `L26_farming_task04`
- Task 07, housing: `P30_housing_task07`, `L30_housing_task07`
- Task 09, QA: `P_QA09_bag_over_shop`, `P_QA09_pause`, `L_QA09_dungeon_after_restart`

**Minor issues found.**
- Enemy name labels overlap each other when enemies stand close together.
- Enemy name labels can touch the objective plate edge in landscape.
- The portrait prompt plate sits over the middle of the play area.

## 10 Art brief only (no assets made)

Missing UI art, to be made only after the Owner approves each item:

| Item | Size (UI px) | Use |
|---|---|---|
| Skill tree node frame: locked / available / ranked | 24×24, 9-slice off | Task 05 |
| Rank pip: empty / filled | 4×4 | Task 05 |
| Gem icons: Ruby, Sapphire, Emerald, empty socket | 16×16 | Task 06 |
| Seed icons: Sprout Seed, Fiber Seed; Fiber item | 16×16 | Task 04 |
| Housing slot icons: empty / selected / built | 16×16 | Task 07 |
| Armor and Charm item icons | 16×16 | Task 03 |

**Rules for these assets.**
- Same import rules as the kit: PPU 100, point filtering, no mipmaps.
- Use the existing kit palette and the Press Start 2P font.
- Add each new sprite to `UiStyleCatalog` with the Game01 → Rebuild UI Style Catalog menu.
- Follow the video style reference in `Docs/UI/Reference/` where it applies.
