# Home ground + farm plots (approved candidate 9, 2026-10-29): what Claude applied, and what Cursor does next

Reference: the owner's screenshot (green grass, sand clearing, farm plots on the sand) and `candidate9_field_x3.png`.

## 1. Applied by Claude (`Assets/Scripts/World/HomeDistrict.cs`, `BakeGround`)

The baked Home ground now uses the approved style. Data and gameplay are unchanged.

- **Grass:** the existing `OV_Grass` texture.
- **Sand:**
  - Covers the procedural yard, trails and garden, plus every painted `HomeLand.Path` cell and plot cell.
  - Concave corners are rounded (disc closing, r = 4 px).
  - Flat `OV_Dirt` with rare pebbles.
- **Grass edge** (on the grass side, no outline line):
  - 1 px `#507868` against the sand, then a broken 2nd px `#608878`.
  - Sparse blade strokes (about 1 column/row in 3, 3–8 px long, perpendicular to the edge, tips `#68A080`).
- **Raised turf** (light from the top-left):
  - Sand right under grass: a 2 px earth face (`#9A6E48`, `#7E5A3A`), then a 2 px shadow (80 % / 90 %).
  - Sand right of grass: a 1 px shadow (84 %).
  - Grass right under sand: a 1 px light line `#86BE96`.
- **Painted plot cells** (`HomeLand.Plot`, class 4): merged into one tilled plot per connected area, drawn in the bake.
  - Corners rounded (disc opening, r = 3 px).
  - Rim: outline `#5A3016`, then `#7A461E`.
  - Soil mounds every 12 px, counted from the top: lit top `#A86E3A`, body `#966030` with crumbs, foot `#80502A`, furrow `#643612`.
- Bake cost measured in the Editor: about 85 ms, once when the zone is built.
- Backup of the previous file: `Docs/WorldArt/OriginalVillage/backup_2026-10-28_town/HomeDistrict_before_field.cs.txt`.

## 2. New art (`Assets/Resources/World/HomeDistrict/Farm/`, PPU 16, Point, 9-slice border 5 px)

| File | Size | Use |
|---|---|---|
| `FD_FarmPlot.png` | 48×48 | tilled plot, dry. Draw as **Sliced** to any size (multiples of 16 work best: mounds stay 12 px apart) |
| `FD_FarmPlot_Watered.png` | 48×48 | same, watered (darker). Swap while a plot is watered |

Crops (`FM_Crops`) sit on the mound tops, so a 16 px plot cell holds one crop.

## 3. For Cursor

1. **Farm plots need expanded land first** (owner rule):
   - The "LUONG RAU" brush in build mode (`BuildMode` / `HomeLand`) may only paint a plot on a cell that is already **sand** (a painted path, the yard, or a chunk opened by expansion).
   - Painting a plot on grass is invalid (red ghost, message "CAN MO RONG DAT").
   - In the wild-start flow (`wild/WILD_START_HANDOFF.md`), the garden area is grass until its chunk is opened and cleared.
2. **Replace the 16 fixed `FarmPlotView` soil tiles** (`HomeFarm`, the garden grid) with the new look:
   - Either one `SpriteRenderer` with `FD_FarmPlot` in **Sliced** mode covering the 4×4 grid (64×64 px, at local 4.9, −4.1),
   - or convert those cells to `HomeLand.Plot` so the bake draws them.
   - Keep the per-cell crop overlays.
   - Use `FD_FarmPlot_Watered` (or tint the cell) while it is watered, instead of the `FM_Soil` watered tile.
3. Re-bake after each land stroke (already the case) so new sand and plots pick up the rounded corners and raised edges.

Generator: `Docs/WorldArt/OriginalVillage/tools/OvField.cs`, `OvField2.cs` (`PreviewField2`), `OvField3.cs` (`[Ov]::RunField`).
