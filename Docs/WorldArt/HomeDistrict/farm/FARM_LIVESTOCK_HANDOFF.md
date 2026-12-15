# Home farm, livestock, dog and decor-move: art + UX hand-off for Cursor

Owner approved the art/UX candidate on 2026-10-28. Claude did the art and UX (this file). **Cursor writes all logic**: movement, farming state, items, save, input and UI code.
Scope is the Housing zone ("Nha", `WorldZone.Housing`, origin world (-120, 80)). Its dressing is built by `Assets/Scripts/World/HomeDistrict.cs`. All coordinates below are zone-local units (1 unit = 16 px).

## 1. Assets (all in `Assets/Resources/World/HomeDistrict/Farm/`)

Import: Sprite, PPU 16, Point, uncompressed, no mipmaps, Read/Write on. The sheets are **not sliced yet**: slice with the grids below and use pivot Bottom-Centre for animals and Center for tiles and icons.

| File | Grid (cell px) | Layout |
|---|---|---|
| `FM_Chicken_White.png`, `FM_Chicken_Brown.png` | 6×3 (16×16) | rows: 0 down, 1 up, 2 side. Cols 0–3 walk, 4–5 peck |
| `FM_Duck_White.png`, `FM_Duck_Mallard.png` | 6×3 (16×16) | rows: 0 down, 1 up, 2 side. Cols 0–3 walk, 4–5 swim. Swim frames are cut at the waterline and have a ripple ring |
| `FM_Dog.png` | 6×3 (24×20) | rows: 0 down, 1 up, 2 side. Cols 0–3 walk, 4–5 sit (tail wag) |
| `FM_Crops.png` | 4×5 (16×16) | rows: carrot, cabbage, tomato, pumpkin, corn. Cols: stage 0 seeds, 1 sprout, 2 growing, 3 ripe. These are transparent overlays drawn over a soil tile |
| `FM_Soil.png` | 2×1 (16×16) | col 0 dry tilled soil, col 1 watered |
| `FM_Items.png` | 8×1 (16×16) | carrot, cabbage, tomato, pumpkin, corn, egg, duck_egg, feather (inventory icons; the egg also works as the ground pickup) |
| `FM_Emotes.png` | 4×1 (8×8) | heart, note, zz, "!" (shown above an animal's head) |
| `FM_UiTiles.png` | 3×1 (16×16) | dashed gold tile cursor, valid ghost (green), invalid ghost (red) |

Side frames face **right**; for left, set `flipX`.
Timing: walk 8 fps, peck/swim/sit 4 fps, emote shows for 1.2 s and rises 4 px.

Review images are in `Docs/WorldArt/HomeDistrict/farm/`: `sheets_board_x4.png`, `ui_farm_mode.png`, `ui_decor_mode.png`.
Generator: `Docs/WorldArt/OriginalVillage/tools/OvFarm.cs` + `OvFarm2.cs` (`[Ov]::RunFarm`).

## 2. Animals (behaviour the art is drawn for)

Zone walls: x −7.5..7.5, y −7..8.
Blocked areas (colliders already exist): house foot when built (0, 3.1) 6.8×0.8, coop (6.5, −0.6) 2×0.5, pond capsule centre (−4.7, −3.9) size 5.4×2.8, and the tree trunks.

| Animal | Count (suggested) | Roams | States → frames |
|---|---|---|---|
| Chicken | 2 (white, brown) | grass around the coop and the yard: rect x 1..7, y −2..3. Keep out of the garden ellipse and the pond | idle (side, col 0), walk, peck (stops 1–2 s). Every N minutes it lays an egg near the coop → prompt **NHAT TRUNG E** → item `egg` |
| Duck | 3 (2 white, 1 mallard) | **pond**: ellipse centre (−4.7, −3.9), radii 2.4×1.3, swim frames. **Shore**: ring 0.3–1.2 outside the pond rim, walk frames. Switch between them by crossing the rim. Ducks ignore the pond collider (own layer) | swim drift, walk on shore, rest. Lays `duck_egg` on the shore. `feather` is a rare drop |
| Dog | 1 | the whole map except the pond and the garden. Follows the hero when the hero is within 3 units | walk, sit (when the hero is still), emote heart on **VUOT VE E** (pet), note when it greets, zz after 20 s idle |

Sorting: use the existing `SpriteSorter` (Y-sort), feet at the pivot. Ducks in the water need a sorting order above the pond sprite (`HD_PondBig` is at −8960) and below the bridge (`HD_Bridge` at −8950): put swimming ducks at −8955.

## 3. Farming (the vegetable garden)

- Garden soil is baked into the ground: ellipse centre (4.9, −4.1), radii 2.9×2.2.
- **Plot grid: 4×4 cells, centres x = 3.4, 4.4, 5.4, 6.4 and y = −5.6, −4.6, −3.6, −2.6** (16 plots).
- Remove the static `HD_CropsBig` sprite when the farm system is on, and move `HD_Scarecrow` from (4.9, −3.0) to (7.3, −3.6) so it stays out of the grid. Both are in `HomeDistrict.cs`.
- Each plot draws `FM_Soil` (dry or watered) + `FM_Crops[kind, stage]`.

States: empty → seeded (stage 0) → sprout (1) → growing (2) → ripe (3) → harvested (back to empty). A stage only advances when the plot was watered. Watered soil turns back to dry when the stage advances.

| Item id | Seed name (UI) | Stages need | Yield |
|---|---|---|---|
| carrot | HAT CA ROT | 3 waterings | 2–3 |
| cabbage | HAT BAP CAI | 3 | 1–2 |
| tomato | HAT CA CHUA | 4 | 3–4 |
| pumpkin | HAT BI NGO | 5 | 1 |
| corn | HAT NGO | 4 | 2 |

The numbers are suggestions for design; balance is up to the owner.

## 4. UX flows (match `ui_farm_mode.png` / `ui_decor_mode.png` and `Docs/UI/Reference/GAME01_UI_VIDEO_REFERENCE.md` §5–§11)

**Farming mode**
1. The hero enters the garden ellipse → prompt **NONG TRAI E**.
2. E → the mode label **NONG TRAI [ESC]** shows at top-centre (green `#7ED67E`). The normal hint box hides.
3. The tile cursor (`FM_UiTiles` col 0) snaps to the plot in front of the hero. On mobile, tapping a plot moves the cursor there.
4. The action hint sits just above the cursor (gold `#F2D84A`). It follows the plot state:
   - empty → **GIEO E**
   - seeded or growing and not watered → **TUOI E**
   - ripe → **THU HOACH E** (hold 0.6 s with the gold progress bar `#D8B040` on `#2A2A2A`, 24×3 px above the plot)
5. The seed picker sits at bottom-centre: **Q ◂ [4 slots] ▸ R**. The selected slot has a gold border. Counts are white, bottom-right. The selected seed's name shows above in cyan (`#8EC8F0`), e.g. "HAT BAP CAI x3".
6. Harvest reward: banner at top-centre "+3 [icon] CA ROT" (gold number, white name). It fades in, holds 2 s and fades out. No modal popups.
7. ESC leaves the mode.

**Animals**
- Prompts come up when the hero is within 1 unit, through the existing `WorldInteractable` prompt: NHAT TRUNG E (egg on the ground), VUOT VE E (dog).
- Rewards use the same top banner.

**Decor-move mode** (player can move dressing freely)
1. The house menu gets a **TRANG TRI** button. Mobile: the same button.
2. The label **TRANG TRI [ESC]** shows at top-centre.
3. A left sidebar opens: plum `#4A3140`, border `#B89AA0`, title "CHON ✕". Cards (`#6A4048`) show a picture, the name and the stored count ("x2"). The selected card has a gold border.
4. Pick a card, or press E near a placed item to lift it. A ghost of the sprite (75 % alpha) follows the cursor, or the tile in front of the hero, snapped to a 0.5-unit grid. `FM_UiTiles` sits under it: green when the spot is valid, red with "KHONG DAT DUOC" when not.
5. The spot is invalid when:
   - it is outside x −7.5..7.5 / y −7..8,
   - it overlaps a collider, the pond, the house foot or the garden grid,
   - it sits on the stepping-stone path,
   - it is closer than 0.6 to a build slot or the return gate.
6. Keys while holding an item: **DAT E** (place), **XOAY R** (flipX), **CAT Q** (put back in storage).
7. Movable dressing: `OV_Bench`, `OV_LampV3`, `OV_Planter_A/B`, `HD_FlowerRow_*`, `OV_Fence`, `OV_Bush_*`, `OV_Rocks`, `OV_Hay`, `HD_LowFence`, `HD_Scarecrow` (mailbox is fixed, see section 7).
8. Fixed (not movable): house or foundation, the slot posts, the gate posts, pond, bridge, garden, coop, trees.
9. Save each item as `{id, x, y, flip}` in a list. `HomeDistrict.Apply` should then place from the saved list instead of its default positions, falling back to the defaults when nothing is saved.

## 5. Text (no diacritics, like the current HUD font)

NONG TRAI · TRANG TRI · GIEO · TUOI · THU HOACH · NHAT TRUNG · VUOT VE · CHON · DAT · XOAY · CAT · KHONG DAT DUOC · HAT CA ROT / HAT BAP CAI / HAT CA CHUA / HAT BI NGO / HAT NGO · CA ROT / BAP CAI / CA CHUA / BI NGO / NGO / TRUNG GA / TRUNG VIT / LONG GA

## 6. Not done by Claude (Cursor's part)

- Animal movement and AI.
- Farm state, timers and save.
- Item registration in the bag.
- The decor-move system and its save.
- UI code and input bindings (keyboard + mobile).
- Slicing the sheets.
- Tests.

Claude changed no gameplay code in this step.

## 7. Mailbox (approved 2026-10-28) — art/UX by Claude, logic by Cursor

**Assets** (`Assets/Resources/World/HomeDistrict/`, PPU 16, Point):

| File | Size | Pivot | Use |
|---|---|---|---|
| `HD_Mailbox_Closed.png` | 12×24 | bottom-centre | no new mail (flag down) |
| `HD_Mailbox_NewMail.png` | 12×24 | bottom-centre | new mail: red flag up, letter peeking |
| `HD_Icon_Letter.png` | 16×16 | centre | inbox row icon for a letter / quest |
| `HD_Icon_Gift.png` | 16×16 | centre | inbox row icon for a gift |
| `FM_Emotes.png` col 3 ("!") | 8×8 | centre | bobs 2 px above the mailbox while there is unread mail |

**In the scene:**
- `HomeDistrict.Apply` creates a GameObject named **`Mailbox`** at local (4.3, 1.1) (by the coop trail) with the Closed sprite and a `SpriteSorter`.
- Cursor adds the `WorldInteractable` (radius 1.0, prompt **DOC THU E**) and swaps the sprite: NewMail while any letter is unread, Closed otherwise.
- The mailbox is **fixed**: remove `HD_Mailbox` from the movable list in section 4.

**Window "HOP THU"** (mock `candidate_ui_mailbox.png`; style follows the UI reference §7):
- Panel: slate `#1C1F26`, border `#4A5260`, 1 px.
  - Title "HOP THU" + "X" (close), then a 1 px divider.
  - Size about 340×190 px at the 480×270 reference scale. In portrait, the same panel is centred and the inbox list stacks above the body.
- **Left: inbox list.**
  - One row per letter: icon (letter or gift), sender name, then "MOI" (cyan `#8EC8F0`) or "DA DOC" (grey `#8A92A0`).
  - The selected row has a gold border `#F2D84A`. The newest letter is at the top.
- **Right: letter body.**
  - "TU: <SENDER> - <PLACE>" in cyan, then the body lines in white (no diacritics, uppercase like the HUD).
  - An optional quest line "NHIEM VU: ..." in gold.
  - Then "THUONG:" with reward slots (dark slot `#20202A`, bevel `#5A5E6A`, count bottom-right) and "+N XU" in gold.
- **Buttons:**
  - **NHAN** (claim): green border and green text; disabled (grey) until the quest is complete or when the letter has no reward.
  - **DONG** (close).
- **On claim:**
  - Items go to the bag and the coins are added.
  - Show the top-centre banner "+5 [icon] HAT CA ROT" (one banner per reward, 2 s each).
  - The row becomes "DA DOC" and the reward slots are emptied.

**Logic for Cursor (suggested data):**
- Letter record: `{ id, senderId, senderName, place, bodyLines[], questId?, rewards[{itemId, qty}], coins, read, claimed, arrivedDay }`.
- **Sources:**
  - **(a) Day start:** one letter per in-game day from a villager pool (Mira, Bram, Lark, Nell, the Warden). Gifts are seeds or a few items.
  - **(b) Quest letters:** villagers' small requests, for example "harvest 5 carrots" or "bring 3 eggs". These use the farm and livestock items from sections 1–3, and NHAN unlocks once done.
  - **(c) Story or event letters:** pushed by other systems.
- Keep at most 10 letters; the oldest claimed ones are removed first.
- Save the list with the world save.
- Flag state = `any(!read)`. Opening a letter sets `read`. Claiming sets `claimed`.

**Gate sign:** `HD_GateSign.png` (44×40, bottom-centre) hangs between the two gate posts at local (0, −6.4). The old "Lang" nameplate of the `Back` gate is hidden. The gate trigger and its prompt are unchanged.

## 8. Status (QA 2026-10-28)

Farm and eggs PASS in Play Mode. The **mailbox (section 7) is not implemented yet**: there is no interactable, no window and no data. See `../QA_2026-10-28_HOME_MAP.md` (bug 2).
