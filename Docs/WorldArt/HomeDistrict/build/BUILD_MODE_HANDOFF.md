# Build mode ("XAY DUNG") for the Home map: art + UX hand-off for Cursor

Owner approved the UI candidate on 2026-10-28. The source is the owner's reference clips (27, 28, 16), analysed for **features only**; nothing is copied.
Claude did the art and UX. **Cursor writes all logic**: placement, costs, timers, saving, input and UI code.

Mocks (the 480×270 screen scaled ×2):
- `candidate_build_0.png`: select a building and place the blueprint.
- `candidate_build_1.png`: construction with fast-forward.
- `candidate_build_2.png`: Land brush.

Style follows `Docs/UI/Reference/GAME01_UI_VIDEO_REFERENCE.md` §5–§11.
Generators: `Docs/WorldArt/OriginalVillage/tools/OvBuild.cs` (mocks) and `OvBuild2.cs` (`[Ov]::RunBuild`).

## 1. What the clips show (features to match)

| Clip | Feature |
|---|---|
| 28 (homesteading) | Build sidebar "SELECT" with building cards → a blueprint is placed on a grid (green valid / red invalid) → the house builds over time with **2.0x fast-forward** → brushes for dirt path and farm plots, foliage placement, terrain/decor lists with stock counts, remove tool |
| 27 (housing + farming) | Footprints placed on a grid; then FARMING mode: seed picker above the hero, plant → care → grow → harvest, with produce popping out. Already covered by `farm/FARM_LIVESTOCK_HANDOFF.md` |
| 16 (guild) | Only a camera pan over a large guild hall (no UI or mechanic shown). Suggest later: a village Guild Hall with upgrade tiers. Not part of this hand-off |

## 2. Assets (`Assets/Resources/World/HomeDistrict/Build/`, PPU 16, Point, uncompressed)

| File | Size | Pivot | Use |
|---|---|---|---|
| `BD_Scaffold.png` | 128×104 | bottom-centre | construction stage, same footprint as `HD_BigHouse` (feet at the plot) |
| `BD_BlueprintTile.png` | 16×16 | centre | footprint cells under the ghost (tile it over the building's foot rows) |
| `BD_Chevrons.png` | 28×16 | centre | ">>" fast-forward mark next to "2.0x TOC DO" |
| `BD_Tab_Buildings/Land/Decor/Remove.png` | 16×16 | centre | sidebar tab icons (Remove = red X tool) |
| `BD_Icon_Wood.png`, `BD_Icon_Stone.png` | 16×16 | centre | cost lines (GO = wood, DA = stone/ore) |
| `BD_Swatch_Path/Plot/Grass.png` | 16×16 | centre | Land-tab card pictures |

Reuse:
- `FM_UiTiles.png` col 1/2: green/red ghost cell for brushes and decor.
- `HD_BigHouse`, `HD_Coop`, `HD_Foundation`: card pictures.
- `OV_Tree_*`, `OV_Flower_*`, `OV_Bush_*`: decor cards.

## 3. Screens and flow

**Enter / leave:**
- Button **XAY DUNG** on the house status plate (top-right, under the coins), or key B.
- Label **XAY DUNG [ESC]** at top-centre (green `#7ED67E`). The prompt/hint box and the hotbar hide while the mode is on.
- ESC leaves the mode, or cancels the current ghost first.

**Sidebar (left):**
- Plum `#4A3140`, border `#B89AA0`, title "CHON ✕", about 118×214 px at the reference scale.
- 3 tabs + Remove: **CONG TRINH** (buildings), **DAT** (land), **TRANG TRI** (decor), and the X tool.
- Selected tab: lighter fill `#6A4048` and white text. Others: grey text `#8A92A0`.
- Cards `#6A4048`: picture (fit 36×30), name (white), cost line, time or stock line.
  - Selected card: gold border `#F2D84A`.
  - Affordable cost: cyan `#8EC8F0`. Not enough: red `#E04848`.
  - Locked card: red "CAN CAP N" and not selectable.
- Portrait 9:16: the sidebar becomes a bottom sheet (same cards in a horizontal scroll row, 3 visible) so the yard stays visible.

**Placing a building (screen 1):**
- The ghost = building sprite at 45 % alpha + `BD_BlueprintTile` over the foot area, snapped to the 16 px grid.
- Border: green when valid, red when invalid.
- Invalid when:
  - it overlaps colliders, the pond or the garden,
  - it is outside the zone,
  - resources are missing,
  - the building is locked.
- **Step 1 (fits the current logic):** the ghost snaps to the 4 existing build slots. The house uses the house slot; coop, barn and workshop use the other slots.
- **Step 2 (later):** free grid placement as in clip 28.
- Cost tooltip next to the cursor: slate `#1C1F26` + border `#4A5260`. Name, then "GO have/need" and "DA have/need" (green when enough, red when not), and "THIEU <RES>" when short.
- Keys: **DAT E** (place), **XOAY R** (flip), **HUY ESC** (cancel).
- Placing takes the resources and starts construction.

**Construction (screen 2):**
- At the plot: `HD_Foundation` (0–30 %), then `BD_Scaffold` (30–99 %), then the finished building with a short dust puff.
- Above the site:
  - "DANG XAY <NAME>" (white).
  - A progress bar with no frame: track `#1A1A22`, fill `#D8B040`, 96×4 px.
  - "NN% m:ss" in gold.
- Button **XONG NGAY N XU** (gold border): pay coins to finish now.
- Fast-forward while the hero stands near the site (or rests at home): `BD_Chevrons` + "2.0x TOC DO" at top-centre under the mode label. Time runs ×2.
- When finished: top-centre banner "HOAN THANH: <NAME>" (green), 2 s, then fade.

**Land brush (screen 3, tab DAT):**
- Cards: DUONG DAT (path), LUONG RAU (farm plot, links to the farm grid), CO (grass, the eraser for path/plot), plus trees and flowers with stock counts ("x2", "x7").
- Brush 1×1 cell. LMB/drag paints, RMB erases. Mobile: tap/drag paints; the X tab switches to erase.
- Each cell shows the green/red ghost (`FM_UiTiles`). Red = blocked (pond, house foot, slot, gate, stepping stones, colliders).
- A small cyan counter near the cursor shows the stock used in this stroke ("-3 DUONG DAT").
- Hint under the brush: **VE LMB  XOA RMB** (gold).
- Painted path and plot cells should be drawn into the baked ground. `HomeDistrict.BakeGround` classes: 0 grass, 1 soil, 3 stone. A painted path = class 1 (sand), and a painted plot = a new class for tilled soil using `FM_Soil` col 0. Re-bake the ground texture after each stroke, or keep a small overlay tilemap.

**Remove tool (X tab):**
- Hovering a placed item tints it red (`#E04848` at 40 %).
- E/tap returns it to stock. Buildings ask first, using the top banner plus a second press: "BAM E LAN NUA DE THAO".

## 4. Data (suggested)

- `BuildDef`: `{ id, nameVi, sprite, scaffold, foot (w,h in cells), costWood, costStone, seconds, unlockLevel, slotKinds[] }`.
  Starting set: NHA GO (house), CHUONG GA (coop), KHO THOC (barn, stores farm produce), XUONG MOC (workshop, level 3).
- `Placed`: `{ defId, cell (x,y), flip, state: Building|Done, startTime, seconds }`. Saved with the world save.
- `Land cells`: a set of `{x, y, kind: path|plot}` that overrides the baked ground classes. Stock comes from the bag (decor) or is unlimited (path/grass).
- Fast-forward is visual and timer only: progress uses game time × speed while the condition holds.

## 5. Text (no diacritics, like the HUD)

XAY DUNG · CHON · CONG TRINH · DAT · TRANG TRI · DAT E · XOAY R · HUY ESC · THIEU GO / THIEU DA · CAN CAP N · DANG XAY · XONG NGAY N XU · 2.0x TOC DO · HOAN THANH · VE LMB · XOA RMB · NHA GO · CHUONG GA · KHO THOC · XUONG MOC · DUONG DAT · LUONG RAU · CO · BAM E LAN NUA DE THAO

## 6. Not done by Claude

- Every system above: placement, validation, costs, timers, fast-forward, coins skip, land painting and re-bake, removal, save.
- Input bindings, the portrait bottom sheet, and the UI code.

Claude changed no gameplay code in this step.

## 7. Open bug (QA 2026-10-28)

"XONG NGAY" fails silently right after placing, because `TryPlace()` clears `_pick` and `Skip()` needs it. Repro and fix ideas: `../QA_2026-10-28_HOME_MAP.md` (bug 1).

## 8. Building art + house tiers (approved 2026-10-28, `buildings/candidate_buildings_x2.png`)

New sprites (`Assets/Resources/World/HomeDistrict/`, PPU 16, Point, pivot bottom-centre):

| File | Size | Use |
|---|---|---|
| `HD_Barn.png` | 96×88 | **KHO THOC**: replace the `HD_Foundation` placeholder in `BuildMode.Defs` (`kho_thoc`). Foot collider about 5.4×0.8 |
| `HD_Workshop.png` | 96×80 | **XUONG MOC**: replace the placeholder (`xuong_moc`). Foot collider about 5.4×0.8 |
| `HD_Cottage.png` | 80×72 | house **tier 2** (NHA NHO) |

House tiers (suggested; the upgrade happens on the same spot, with the same foundation → scaffold → done flow and the progress bar):

| Tier | Sprite | Name | Cost (suggested) | Unlock / effect |
|---|---|---|---|---|
| 1 | `Wild/WL_Tent.png` | LEU | free (start) | rest point, heals 50 % |
| 2 | `HD_Cottage.png` | NHA NHO | 10 wood + 4 stone, 40 s | rest heals 100 %, unlocks KHO THOC |
| 3 | `HD_BigHouse.png` | NHA GO (2 tang) | 20 wood + 10 stone + 30 coins, 60 s | night windows (`DN_House_NightWindows`), unlocks XUONG MOC, beauty +10 |

UI:
- Interacting with the house shows the card "NANG CAP NHA" (same style as the build cards): the next tier's picture, its cost lines and **NANG CAP E**.
- Locked until the previous tier is done. The top banner "NHA DA NANG CAP: NHA NHO" shows when it finishes.
- Keep `Housing.BuiltKey` set from tier 2 up, so rest and the existing checks keep working.
- Store the tier in a separate key: `gw.v1.house.tier` = 1/2/3.
