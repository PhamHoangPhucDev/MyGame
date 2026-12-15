# UI TODO for Claude — Build mode (Home)

Logic is finished and tested by Cursor. The items below are **UI / art only**; do not change gameplay code paths.
All UI is built in code in `Assets/Scripts/World/BuildMode.cs` (`ShowUi`, `RefreshUi`) and `Mailbox.cs` (`Render`).

## 1. Tabs (BuildMode.ShowUi)
- There are now 4 tabs, indices fixed by logic: 0 CONG TRINH (`BD_Tab_Buildings`), 1 TRANG TRI (`BD_Tab_Decor`), 2 GO BO (`BD_Tab_Remove`), 3 DAT (`BD_Tab_Land`).
- Spec wants the visual order CONG TRINH / DAT / TRANG TRI / X. Only reorder **positions**; keep the `SetTab(n)` index for each icon.
- Current placement is temporary: landscape x = 28 + i·17, portrait x = 92 + i·18, y −3, 16×16. Needs a selected-tab style (it currently only dims the others to 45% alpha).

## 2. Cards
- Cards are text-only buttons ("Primary" kind). Spec wants a picture and plum styling.
  - Tab 0: building sprite. Tab 1: `HomeDistrict.PieceSprite(def)` + stock badge "xN" (now in the second text line).
  - Tab 3 (DAT): 4 brushes in this order: DUONG DAT, LUONG RAU, DAO AO, CO. They need icons. The second line shows the cost ("DA have/1 MOI O" for DAO AO, "MIEN PHI" for the rest).
- The selected card is marked by a "> " prefix; replace this with a highlight frame.
- Cost tooltip / red cost when not affordable (the red colour is already set by logic).

## 3. Terrain feedback (tab DAT)
- The cell ghost uses `FM_UiTiles` column 1 (green) / column 2 (red) at 80% alpha. Optional nicer cursor art.
- The spec mentions a stroke counter "-N DUONG DAT". Logic does not count strokes yet; if you want it shown, ask Cursor for a `BuildMode` counter property.
- Hint text (top centre): "VE E / LMB   XOA RMB   HUY ESC" or the red reason (VUONG NUOC, THIEU DA, DA CO NUOC, VUONG DO KHAC, NGOAI KHU DAT...).

## 4. Layout bugs (known, both aspects)
- The hint label (y −18) and the "XAY DUNG [ESC]" mode label overlap the zone HUD ("O: Nha o / Ngay ...") at the top centre in **both** 16:9 and 9:16.
- Portrait: the card panel needs a bottom-sheet with scroll; the hint overlaps the HUD.
- The reward banner (`RewardBanner`) appears **behind** the mailbox window (`Mailbox.Render`); it needs a higher sort order or to wait until the window closes.

## 5. Water tiles art check
- Dug pond tiles are sliced from `Garden/PD_WaterTiles` as a 4×4 grid of 16 px cells, tile = mask (row = mask/4 from the top, column = mask%4). Mask bits: 1 top-left, 2 top-right, 4 bottom-right, 8 bottom-left. Please confirm the sheet follows this order; the in-game result looked correct.

## Status 2026-10-29 (Claude, UI only)
- 1 Tabs: DONE. Visual order CONG TRINH / DAT / TRANG TRI / X; `SetTab(n)` indices unchanged. Selected tab: gold border + lighter plum fill.
- 2 Cards: DONE. Plum flat cards with a picture (building sprite, `HomeDistrict.PieceSprite`, brush swatches `BD_Swatch_Path` / `BD_Swatch_Plot` / `HD_PondBig` / `BD_Swatch_Grass`), "xN" stock badge, gold frame for the selection instead of "> ". Red cost colour kept from logic.
- 3 Stroke counter: NOT DONE, needs a `BuildMode` counter property from Cursor. Ghost cursor art unchanged.
- 4 Layout: DONE. Mode label, hint, banner, speed and skip moved to the bottom centre (16:9) or above the sheet (9:16). Portrait uses a full-width bottom sheet with a horizontal ScrollRect; every rect re-lays itself when the aspect changes. `RewardBanner` canvas raised 230 → 270 (above mailbox 245 and windows 260).
- 5 Water tiles: CHECKED. Sampled each corner of all 16 cells of `PD_WaterTiles`; water corners match the mask bits (1 TL, 2 TR, 4 BR, 8 BL) in every cell.
- Screens: `Docs/UI/screens_runtime/BUILD_L_tab0.png`, `BUILD_P_tab0.png`.

## 6. Clearing (logic is in, art feedback is not)

`HomeClear` spawns `Clutter_<id>` with prompt name DON (the existing "E  DON" plate already shows). While the player holds E on the nearest one, `HomeClear.Target` is that object and `HomeClear.Progress` runs 0..1 (weeds 0.3 s, everything else 0.6 s).

- Gold hold bar above the object: 24×3, track `#2A2A2A`, fill `#D8B040`, visible only while `Target` is set. Read `Progress`.
- On finish, logic already grants the item and shows `RewardBanner` the first time each type is cleared. Still missing, every clear: dust `WL_Puff` (3×1, 16 px, 12 fps, one shot) and a "+N [icon]" that rises 12 px and fades over 1 s. `WL_Puff.png` is imported as one sprite and is not readable, so it needs slicing before the frames can play.
- Mobile: while the E button is held, call `HomeClear.RequestHold()` each frame. The bar uses the same `Progress`.

## Status 2026-10-29, section 6 (Claude, UI only)
- New file `Assets/Scripts/UI/HomeClearFx.cs` (self-boots, no scene/prefab edits). `HomeClear` logic untouched.
- Hold bar: DONE. 24×3 kit px, track `#2A2A2A`, fill `#D8B040` in whole-pixel steps, 2 world px above the sprite top, shown only while `HomeClear.Target` is set. Overlay canvas order 25 (under the prompt plate 30).
- Finish hook: listens to `WorldEvents.ItemGained`; `HomeClear.Finish` raises it while `Target` is still the cleared object and `Progress` is 1, so item/amount are matched against `HomeClear.Item/Amount(Kind)`. Contract for Cursor: keep raising `ItemGained` before `Target` is cleared in `Finish` (or add a `Cleared` event and tell Claude).
- Dust + "+N [icon]": DONE. `WL_Puff.png` sliced into `WL_Puff_0..2` (16 px, same GUID, PPU 16, Point, uncompressed, still not readable); one-shot 12 fps world sprite over the cleared object. "+N [item icon]" gold 8 px, rises 12 kit px and fades over 1 s.
- Mobile hold: DONE. The existing prompt keycap `WorldPrompt/PromptPlate/Key` gets a nested canvas + raycaster and `ClearHoldRelay` (calls `RequestHold()` each frame while pressed). Look unchanged. A tap on it does not run `Interact()` (no mobile interact exists yet; logic, not in scope).
- Checked in Play Mode at 1920×1080 and 576×1024: bar, puff frame and "+N" seen, objects clean up, Console 0 errors / 0 warnings. Pointer press sent through `ExecuteEvents` (editor unfocused ignores simulated input), not a real touch.
- Screens: `Docs/UI/screens_runtime/CLEAR_hold_16x9.png`, `CLEAR_done_16x9.png`, `CLEAR_hold_9x16.png`, `CLEAR_done_9x16.png`.

## 7. Wooden house build animation (Claude, display only, 2026-10-30)
- Art: `Assets/Resources/World/HomeDistrict/Build/BD_HouseFrame_0..3` (128x104, same canvas/pivot as HD_BigHouse: sill -> posts -> beams+rafters -> half roof), `BD_Hammer_Sheet` (4x16px), `BD_Saw_Sheet` (4x24px), `BD_Dust_Sheet` (6x24px). Point, uncompressed, PPU 16. Generator: `build/house_anim/gen.js`.
- Code: `Assets/Scripts/World/HomeHouseBuildFx.cs` (new), spawned by `HomeDistrictView.Bind`; while `BuildMode.HouseBuildProgress` is true it replaces the old scaffold/foundation. Stage cuts 0.2/0.45/0.7. Animation runs 2x when the hero is within 2.2 of `slot_house` (same rule as BuildMode). Big dust burst when building flips to done and `Housing.HasHouse`.
- No logic hook needed. Optional for Cursor: a `BuildMode.SiteFinished(id)` event would let the burst also play when the scene is rebuilt in the same frame the site completes (today it is inferred from the progress flag).

## 8. Build animation for every building, now and later (Claude, display only, 2026-10-30)
- `Assets/Scripts/World/BuildSiteFx.cs` (new): any site under construction except nha_go. Built from the finished sprite: faint blueprint of the whole building, built part rising in 4 steps (8/38/66/88 % height, cuts at 25/50/75 % progress), tiled scaffold (`Build/BD_Pole`, `Build/BD_Plank`) sized to the building, hammers on the top plank, saw at the side, dust; dust burst when done; 2x when the hero is near (`BuildMode.Near`).
- Hook: 3 lines in `BuildMode.PaintSites` (display branch only) call `BuildSiteFx.Paint(...)`; when it returns false the old finished-building code runs unchanged.
- New buildings need nothing. For hand-drawn frames add `Resources/World/HomeDistrict/Build/BD_{id}_Frame_0..3` (same canvas/pivot as the finished sprite).
- Contract for Cursor: keep `PaintSites` calling `BuildSiteFx.Paint` for every non-house site each paint; a new Def only needs `sprite` (finished art) to be right. kho_thoc / xuong_moc still use the HD_Foundation placeholder as finished art.

## 9. Build UX v2 (Claude, 2026-10-30): CHO DUYET
- Spec: `BUILD_UX_V2_SPEC.md`, mockup `ux_v2/MOCK_*.png`, anh hien trang `ux_v2/BUILDUX_before_*.png`.
- Logic can Cursor lam: `BUILD_UX_V2_CONTRACT.md` (C1 aim doc lap con tro la loi quan trong: TICK hien dat do tai cho nut TICK; C8 reset static YardHand).
- Chua sua code.
- 2026-10-30: DA DUYET va DA LAM phan UI. Chi tiet noi API: `BUILD_UX_V2_CONTRACT.md` muc "Ghi chu noi". Anh: `Docs/UI/screens_runtime/BUILDUX_*.png`.
