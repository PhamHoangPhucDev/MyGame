# Phase 7C.3.1 — Visible grass improvement

Stopped for approval. No new grass was imported. The Level 1 tilemap was not painted again. Dirt, tents, trees, Level 2–4, Level 5, and Phase 12E were not touched. No commit and no push.

Result: **NEEDS APPROVAL**. The colors that already exist in `GrassSoft.png` cannot make a tuft that reads at the portrait camera. A wider palette is required before another paint.

## 1. Why 7C.3 does not show

The live tiles are still the 7C.3 files. Pixel diff against `GrassSoft.png`:

| Tile | Pixels changed | Max channel delta |
|---|---|---|
| GrassSoft_N1 | 3 | 4 |
| GrassSoft_N2 | 2 | 3 |
| GrassSoft_N3 | 3 | 1 |

Those edits sit inside a file whose whole range is R 102–112, G 148–158, B 65–73. Luminance of the darkest pixel `#669441` is 124.0. The lightest `#709E49` is 133.8. The span is 9.7. Ninety camp cells use these tiles. At 576×1024 that span does not read as grass variation.

## 2. What was tested, and not shipped

`GrassSoft.png` was not modified. SHA256 prefix remains `0CA8B6696DCA`.

Two previews, nearest-neighbor, no resample:

- `P7C31_shots/palette_limit_preview.png` — legal colors only.
- `P7C31_shots/proposed_palette_preview.png` — draft only. These colors are not in the project.

The legal sheet puts six tiles at 6×, then a 10×5 field at 4×. Four screen pixels per source pixel is the portrait game size (1024 px / 16 world units). The field is about 20% variant tiles.

What that sheet shows:

- Filling the whole 14×14 interior with the darkest legal color, `#669441`, makes one flat square. It is a stain, not a tuft, and it still disappears in the 4× field.
- Organic clumps of 17–25 pixels, using every darker and lighter hex already in the file, are not visible in that field.
- The same stroke drawn with `#3E6A28`, a color that is **not** in `GrassSoft.png`, is visible on the zoom row. That swatch was not saved as a tile.

The art gate fails here. The 7C.3 PNGs, tile assets, and the 90 painted cells were left as they are. Painting a larger clump of the same colors would repeat the miss.

## 3. Reference

MP4 files were not decoded. Comparison used contact sheets and one crop.

| Source | What the grass does |
|---|---|
| `sheet_04.png` C04 0:08.1 and 0:21.3 | Grass is most of the frame. Lighter and darker flecks read at thumbnail size. |
| `sheet_06.png` C06 0:01.7 and 0:08.5 | The hero walks on grass that is not one flat green. |
| `sheet_19.png` C19 0:08.4 and 0:12.9 | Camp grass around the tent is mottled, not a single tile repeat. |
| `REF_GROUND_grass_dirt.png` | Sampled green pixels span about 91.7 luminance. `GrassSoft.png` spans 9.7. |

This is not a 90–100 percent match. The camp ground is still the flat 7C.3 field.

## 4. Palette to approve

Keep the yellow-green family of `#6C9A46`. Do not import the teal greens from the reference crop. Four new hexes, used only inside the 1-pixel border copied from `GrassSoft.png`:

| Role | Hex | Rough luminance | Use |
|---|---|---|---|
| Dark tuft | `#4C782E` | 98 | N1 blades |
| Soft dark | `#5C8C38` | 115 | N1 edge, N3 dark half |
| Soft light | `#7AAD4C` | 146 | N2 edge, N3 light half |
| Light patch | `#8EBE58` | 163 | N2 body |

`proposed_palette_preview.png` uses those four colors on the same stroke shapes, at 8× and at the 4× game size. The tufts are visible in the field. The repeated diagonal is only this draft. Approved tiles should use shorter strokes that do not all run the same way, still about 20 pixels, with the original border unchanged.

None of these four colors were written into `Assets/Art/Tiles`.

## 5. Level 1

Unchanged this pass. Still 90 / 758 GrassSoft cells (11.9%): N1 15, N2 34, N3 41. GrassDark 256. Dirt 133. Other grounds still have zero N tiles.

## 6. Regression

No play this pass. The scene and the PNG bytes were not edited, so there is no new gameplay result to score. The 7C.3 table still describes the live level. Portrait, landscape, occlusion, names, HP bar, popup, waves, and console were **NOT TESTED** again.

## 7. Files

Created:

- `Docs/ReferenceRebuild/Phase7/P7C31_VISIBLE_GRASS_REPORT.md`
- `Docs/ReferenceRebuild/Phase7/P7C31_shots/palette_limit_preview.png`
- `Docs/ReferenceRebuild/Phase7/P7C31_shots/proposed_palette_preview.png`

Not edited: `GrassSoft.png`, `GrassSoft_N1.png`, `GrassSoft_N2.png`, `GrassSoft_N3.png`, their tiles and `.meta` files, and `GameplayPrototype_Phase4Test.unity`.

## 8. Rollback

Delete the report and the two preview PNGs. That removes this pass. To also remove the invisible 7C.3 paint, restore `IncomingAssets/backup_before_phase7c3/GameplayPrototype_Phase4Test.unity` and delete the six N1/N2/N3 PNG and tile pairs. Do not restore `GrassSoft.png`.
