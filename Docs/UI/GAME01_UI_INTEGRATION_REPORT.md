# GAME01 UI kit integration

Status: PLAY checked 2026-10-27, last pass 14:05. Unity compile PASS, 0 errors. 32 of 60 screen rows are VISUAL_PASS and 18 are FUNCTIONAL_PASS; per-row results and screenshot paths are in `GAME01_UI_INTEGRATION_STATUS.csv`. One EventSystem, one camera, one hero. Core UI integration can close.

Last pass (14:00–14:05): re-checked the HUD fixes in both orientations and fixed six more layout problems. See section 7, "Last pass".

This pass fixed three blockers and looked at the live Game view. It did not rebuild the kit.

- Day/night shade is a world sprite under the overlay canvases. The main menu stays bright. In the village at night the world darkens and the HUD stays lit. The shade turns off in a dungeon.
- Opening the bag, a service window, or the dungeon board closes the other main windows. HUD stays up.
- `autoDetectFromScreen` was off on the campaign scene, so a 576×1024 Game view stayed landscape until `ApplyDetected()` was called by hand. It is now on. A manual `Apply()` still locks the choice. Resizing the Game view to 576×1024 switched to Portrait by itself.

OS pointer injection at the Village button did not activate it. The same button's UI click handler did. NPC opens used `Interact()`. No shop, claim, or gather write was made. Save was not reset.

## 1. Sprites configured

148 / 148 kit PNGs in `Assets/Art/UI/Game01` (PPU 100, point filter, no mipmaps, uncompressed, 46 nine-slice borders). World sprites stay at PPU 16.

All 148 sprites and the Press Start 2P font are listed in the runtime catalog `Assets/Resources/UI/UiStyleCatalog.asset`. Builds load it with `Resources.Load`. `AssetDatabase` is used only inside `#if UNITY_EDITOR` as a fallback, and in `Assets/Editor/UiKitImport.cs`.

To rebuild the catalog:
- In Unity: **Game01 → Rebuild UI Style Catalog**. **Game01 → Import UI Kit** also rebuilds it.
- Without Unity: `node Docs/UI/tools/BuildUiCatalog.mjs`.

## 2. Components

Everything is built in code at runtime, the same way as the existing UI. No prefabs were added. The campaign scene only gained `autoDetectFromScreen`.

| Component | File | Role |
|---|---|---|
| `UiStyleCatalog` | `UiStyleCatalog.cs` | ScriptableObject: sprite name → sprite, and the font |
| `UiKit` | `UiKit.cs` | Loads the catalog. Holds the pixel scale `Px` (3 in landscape, 2 in portrait) and the palette. Dresses buttons. |
| `UiPixelFit` | `UiKit.cs` | Keeps 9-slice borders on whole pixels |
| `UiButtonSkin` | `UiKit.cs` | Swaps the button sprite for each state: normal, hover, pressed, selected, disabled |
| `UiLayout` | `UiWidgets.cs` | Separate placement for portrait and landscape, in kit pixels |
| `UiBar` | `UiWidgets.cs` | Bar with frame, fill and optional text |
| `UiItemSlot` | `UiWidgets.cs` | Item slot |
| `UiWindow` | `UiWidgets.cs` | Window with a title ribbon and a close button |
| `UiScalerSync` | `UiWidgets.cs` | Keeps each canvas scaler on the active profile |
| Builders | `UiWidgets.cs` | Canvas, Panel, Label, Button, IconButton, Ribbon, Window, Bar, Slot, Row, Tab, Coins, ConceptTag, ComingSoon |

## 3. Screens wired

15 of the 30 screen designs are WIRED. Each is wired once and serves both portrait and landscape.

| Screen | Wired to |
|---|---|
| Main menu, pause, settings, level complete, game over | `LevelFlowUI` |
| Village HUD, dungeon HUD | `SkillHotbarUI`, `WorldNavigator`, `WorldServices` |
| Boss HUD | `BossHudUI` |
| Dungeon selection, inventory, hero info | `WorldNavigator` |
| Quest journal, shop, crafting, storage | `WorldServices` |

The HUD reads only from systems that already exist:

| HUD element | Source |
|---|---|
| HP | `Health` |
| Level, EXP, coins | `WorldSave` |
| Skill icons | `ClassUiIcons` / `ClassCombat` |
| Cooldowns | `PlayerCombat` |
| Dungeon unlocks, best score, stars | `GameProgress` |
| Quests | `WorldContent` |
| Shop, forge, storage | `WorldServices` |

No mockup numbers are used as live data.

## 4. Visual check

All screens below were seen on the Game view.

How buttons were pressed:
- **Real pointer input.** `simulate_pointer` worked in one Play session, landscape, while the real mouse was off the Game view. Buttons pressed this way: VILLAGE, bag, item slot, HERO tab, close, map → CYCLOPS, dungeon START, skill 2, pause, resume, main menu.
- **UI raycast click.** In later sessions the real mouse sat over the Game view and won every frame. Those presses were sent as raycast + `pointerClickHandler` at the button's screen point. This goes through the real button and its handler, but not through the OS input device.

| Screen | Portrait | Landscape | Result |
|---|---|---|---|
| Main menu | Seen, no tint, no pause | Seen | VISUAL_PASS. FUNCTIONAL_PASS |
| Village HUD | Seen; prompt fits | Seen; prompt above skill row | VISUAL_PASS. FUNCTIONAL_PASS landscape |
| Dungeon HUD | Seen; pause on in run | Seen; skill cast, cooldown 6.0 | VISUAL_PASS. FUNCTIONAL_PASS |
| Boss HUD | Seen | Seen; bound to Cyclops Health 450/450 | VISUAL_PASS. FUNCTIONAL_PASS |
| Inventory, hero | Seen; class emblem | Seen; no gaps; class emblem | VISUAL_PASS. FUNCTIONAL_PASS |
| Pause | Seen | Pause, resume, main menu | VISUAL_PASS. FUNCTIONAL_PASS |
| Settings | Seen; covers menu | Seen; covers menu | VISUAL_PASS. FUNCTIONAL_PASS open/close |
| Dungeon board, level select | Seen; no pause on select | Seen; START → Playing | VISUAL_PASS. FUNCTIONAL_PASS |
| World map | Not opened | Map → CYCLOPS travel | VISUAL_PASS. FUNCTIONAL_PASS landscape |
| Shop, quests, forge | Seen | Seen | VISUAL_PASS. Save-writing buttons not pressed |
| Storage, level complete, game over | Seen (earlier pass) | Not opened | VISUAL_PASS portrait |

LIMITED and CONCEPT rows stay in section 5. Their Visual column stays BLOCKED or NOT_BUILT except the weapon-slot block, which is visible on the hero tab.

## 5. LIMITED and CONCEPT screens

LIMITED (10): only part of the screen has a real system behind it.

| Screen | What exists today |
|---|---|
| Training HUD | Uses the combat HUD |
| Reward popup | Victory panel only |
| Equipment | Weapon slot only; the weapon bonus is not applied |
| NPC dialogue | Prompt plate and service text |
| World map | Zone list |
| Gathering, farming | Prompt plate and result text |
| Training info | Prompt plate and result text |
| Boss entrance | Boss row on the dungeon board |
| Treasure reward | Coins and result text |

CONCEPT (5): no game system exists, so nothing was built. Splash, class selection, skill tree (the bag tab shows COMING SOON), minimap, housing.

## 6. Portrait / landscape

Layouts exist for both profiles, in kit pixels. The canvas reference comes from `AspectProfileService`: 1920×1080 for landscape and 576×1024 for portrait.

**Landscape**
- Hero block top-left: portrait, level badge, HP, EXP.
- Wave ribbon and objective plate top-centre.
- Skills in one row at the bottom centre; attack button bottom-right.
- Joystick hidden.

**Portrait**
- Hero block top-left; wave ribbon, objective plate, combo and boss bar sit lower in the top band so they clear it.
- Skills in an arc around the attack button.
- Kit joystick bottom-left.

Windows have their own portrait sizes (for example 272×420 for services). Portrait and landscape were both seen in Play. Shots are listed in section 7.

## 7. Play check

Unity compile: **PASS**. Console ground truth during Play: **0 errors**.

Landscape 1920×1080:
- Main menu kit panel. Village button opened the hub. Menu, pause, prompt and zone plate were hidden on the menu.
- Village HUD: Aren HP bar, coins 0, zone “Here: Hub”, skill slots, prompt.
- Inventory: quest token qty 6, sprout 3. Hero tab: Aren, level 2, EXP 47/50, HP 400/400.
- Shop replaced the bag. Quest replaced the shop. Map replaced the quest. One window at a time.
- Dungeon board START entered level 1. Wave 1/4. Skill 1 cooldown read 5.0. Pause opened and Resume returned to Playing.
- Boss bar title Cyclops. Arena health 450. Shade alpha 0.05 under the HUD.

Portrait 576×1024, switched by the Game view resize, not by a manual Apply:
- Village HUD, joystick, skill arc. Clock read Night Rain while the panels stayed bright.
- Mira’s shop with live ore, wood, sprout, herb and potion.
- Dungeon HUD. Shade off. Pause button on. Joystick on.

Shots, moved out of Assets:
- `Docs/UI/Verification/landscape_menu.png`
- `Docs/UI/Verification/landscape_village.png`
- `Docs/UI/Verification/landscape_inventory.png`
- `Docs/UI/Verification/landscape_shop.png`
- `Docs/UI/Verification/landscape_dungeon.png`
- `Docs/UI/Verification/landscape_boss.png`
- `Docs/UI/Verification/portrait_village.png`
- `Docs/UI/Verification/portrait_shop.png`
- `Docs/UI/Verification/portrait_dungeon.png`
- `Docs/UI/Verification/portrait_dungeon_labels.png`
- `Docs/UI/Verification/portrait_gameover.png`
- `Docs/UI/Verification/portrait_victory.png`
- `Docs/UI/Verification/portrait_settings.png`
- `Docs/UI/Verification/portrait_inventory.png`
- `Docs/UI/Verification/portrait_inventory_hero.png`
- `Docs/UI/Verification/portrait_crafting.png`
- `Docs/UI/Verification/portrait_storage.png`
- `Docs/UI/Verification/portrait_boss.png`

Final pass, portrait 576×1024, same play session. Save keys were read before and after: unlock 5, level 1 best 1174, level 2 best 832, exp 97, coins 0. No buy, sell, craft, equip, deposit, withdraw, or claim.

- Enemy names: `Goblin Lv.3` and `Goblin Archer Lv.3` are separate readable lines. Shot: `portrait_dungeon_labels.png`.
- Game over appeared because the hero died in that dungeon. `RecordRun` is not called on death. The panel shows Wave, Kills, Best Combo, Time, Village, Retry, Back to Menu. Shot: `portrait_gameover.png`.
- Victory was opened with `ShowVictory` and a score of 0. It did not record a clear. Title, one gold star, stats, and the four buttons fit. Shot: `portrait_victory.png`.
- Settings opened from its button handler and closed from the Close handler. Sliders were not moved. Music 0.56, SFX 1, mute off. Shot: `portrait_settings.png`.
- Inventory opened from the bag button. Items match the live bag (ore 1, wood 1, sprout 3, herb 1, quest token 6). Hero tab: Aren, level 2, EXP 47/50, HP 400/400. Shots: `portrait_inventory.png`, `portrait_inventory_hero.png`.
- Bram's forge and Nell's storage opened through `OpenService`. One window at a time. The bag was closed. Craft and store buttons were not used. Shots: `portrait_crafting.png`, `portrait_storage.png`.
- Boss bar title Cyclops, storage closed, no second window. Shot: `portrait_boss.png`.

Traveling to another zone now closes the bag, the dungeon board, and the service window. Checked by opening storage and then entering the boss zone: the storage title was gone and the boss bar was up.

The portrait joystick sits on the lower corner of the forge and storage windows. CRAFT, EQUIP, STORE, and TAKE stayed readable, so that was left as is.

### Last pass (14:00–14:05)

Earlier fixes, verified in Play this pass:

| Fix | Landscape | Portrait |
|---|---|---|
| No pause button and no night tint on the main menu | Seen | Seen |
| Village prompt plate above the skill row | Seen | n/a |
| Opening the shop closes the bag | Bag inactive after shop opened | Same |
| HERO tab shows the class emblem | Seen | Seen |
| The selected skill slot swaps its frame to `UI_SkillSlot_Selected`; icon still shown | Checked in data: frame swapped, icon on, no cover overlay | n/a |
| Quest progress bar visible | Seen | Seen |

New problems found and fixed this pass, then re-checked:

| Problem | Fix | File |
|---|---|---|
| Items with qty 0 left empty gaps in the bag grid | Bag lists only held items | `WorldNavigator.cs` |
| Portrait prompt text (3–4 lines) spilled out of the plate | Portrait plate is 248×48 | `WorldNavigator.cs` |
| Village quest rows: CLAIM touched the title | Button at the row edge; progress text moves left of it | `WorldServices.cs` |
| Main-menu EXIT showed under the Settings panel | Settings panel starts at 3% screen height | `LevelFlowUI.cs` |
| Pause button showed on Level Select | Pause shows only in a run (Playing, WaveTransition, Paused). It is set when the button is created, because the canvas is rebuilt when Level Select opens | `LevelFlowUI.cs` |

Save data was not touched:
- No BUY, SELL, CRAFT, EQUIP, ACCEPT, CLAIM, STORE or TAKE was pressed, and no level was finished.
- The save had changed between sessions (level 7, 15 coins, quests accepted) before this pass started.

Screenshots for this pass are in `Docs/UI/screens_runtime/`:
- Landscape: `L01_main_menu`, `L02_village_hud`, `L03_dungeon_hud`, `L03b_dungeon_cooldown`, `L03c_skill_selected`, `L04_boss_hud`, `L05_inventory`, `L07_dungeon_select`, `L07b_level_select`, `L08_world_map`, `L11_pause`, `L12_settings`, `L18_hero_info`, `L19_quests`, `L19_quests_before_fix`, `L20_shop`, `L21_forge`.
- Portrait: `P02_main_menu`, `P04_village_hud`, `P05_pause`, `P06_settings`, `P07_dungeon_hud`, `P09_boss_hud`, `P10_dungeon_select`, `P10b_level_select`, `P14_inventory`, `P16_hero_info`, `P17_quests`, `P19_shop`.

`Assets/UiShots` was removed after the move.

## 8. Files changed this pass

- `WorldServices.cs`: world-space day/night shade. Opening a service window closes the bag and the dungeon board.
- `WorldNavigator.cs`: leaving the world, and traveling to any zone, closes the bag, the dungeon board, and the service window.
- `EnemyWorldUI.cs`: portrait name labels use a 16px font, a wider rect, and stacked lanes so two names no longer share one baseline.
- `Assets/Resources/Fonts/PressStart2P-Regular.ttf.meta`: font rendering mode Hinted Raster.
- `GameplayPrototype_Phase4Test.unity`: `autoDetectFromScreen` 0 → 1.
- This report and the status CSV.

Last pass:
- `SkillHotbarUI.cs`:
  - Combat HUD shows in world zones.
  - Kit Selected frame swap.
  - Round attack glow.
  - Joystick only in portrait.
- `LevelFlowUI.cs`:
  - Pause button only in a run, including after a canvas rebuild.
  - Settings panel covers the menu.
- `WorldNavigator.cs`:
  - Prompt plate placement: landscape y 42, portrait 248×48.
  - Bag lists only held items.
  - Class emblem on the HERO tab.
  - `CloseBag()`.
- `WorldServices.cs`:
  - Quest compact rows: button at the edge, progress text beside it.
  - Quest progress bar is 10 px.
  - Zone plate hidden off-world.
- Screenshots in `Docs/UI/screens_runtime/`.

Scene was not saved from Play. It is not dirty. HEAD remains `3658b6b`. No build, commit or push.

## 9. Remaining

Core UI integration can close.

Pointer input:
- Real pointer input worked in one landscape session, for the presses listed in section 4.
- Later sessions used UI raycast clicks, because the user's real mouse over the Game view overrode the simulated pointer.
- Crafting and storage used `OpenService`.
- Victory and game over were shown by `LevelFlowUI` and were not clicked through.

Not checked:
- Training HUD, the landscape copies of victory, game over and storage, and the portrait world map.
- The LIMITED prompt-only screens: gathering, farming, training info, boss entrance, treasure.

Seen but outside UI scope: in portrait the village camera shows the world cut off at mid-screen (camera bounds). That is a world/camera follow-up, not a UI one.

Still LIMITED, by design: equipment does not change damage, and training, reward, dialogue, map, gathering, farming, training info, boss entrance, and treasure have no full panel. Still CONCEPT: splash, class select, skill tree, minimap, housing.

Not shot again: portrait main menu, portrait pause, and the landscape copies of settings, victory, game over, crafting, and storage. Those landscape copies use the same panels. No NullReference and no stacked windows remained after the zone-travel close. Console ground truth stayed at 0 errors.
