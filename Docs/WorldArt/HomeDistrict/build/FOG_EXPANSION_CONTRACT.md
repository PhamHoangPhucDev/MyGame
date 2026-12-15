# Fog / expansion contract (Home map)

Owner split: **Cursor** owns expansion logic (`Assets/Scripts/World/HomeArea.cs`). **Claude** owns the fog look
(`Assets/Scripts/World/HomeFogView.cs`, art in `Assets/Resources/World/HomeDistrict/Fog/`).
`HomeFogView` only reads state. It never opens chunks, spends wood or ore, or writes the save.

## What the view reads today (already in HomeArea)

| Need | API in use |
|---|---|
| Zone list | 9 chunks, index `col + row*3`, centre `4` (starts open) |
| Zone rect (Home-local units) | cols x `[-15,-5) [-5,5) [5,15)`, rows y `[-15,-4.5) [-4.5,6) [6,16.5)`; gate strip x `[-1.5,1.5]`, y `[-7.5,-4.5)` always open; outside the 3x3 is never open |
| `IsUnlocked(zone)` | `(HomeArea.Mask & (1 << zone)) != 0`; per point `HomeArea.OpenAt(local, mask)` |
| Unlock price | `HomeArea.Price(openedBeyondCentre, out wood, out ore)` (20 wood / 10 ore x 1.6^n) |
| Refusals (`TryExpand`) | `KHONG DOI`, `DA MO`, `CHUA KE` (not next to open land), `CAN CAP 3` (corner chunks), `THIEU GO`, `THIEU DA` |
| Visible fog area | x `-17..17`, y `-8..10` (same as the baked ground) |

## Asks for Cursor (small, optional)

1. **Event**: add `public static event System.Action<int> Expanded;` to `HomeArea`, raised in `TryExpand` after the
   mask is saved. Until then the view polls `HomeArea.Mask` every frame (cheap) and starts the dissolve when a bit
   turns on. Hook point: `HomeFogView.Update` (`mask != _shown`).
2. **Per-cell fog**: `HomeArea.Spawn` still creates `WL_Fog` / `WL_FogEdge` cells. The view hides their
   SpriteRenderers (colliders, `Bound` walls and `Expand_` signs untouched). Cursor may drop that sprite loop when
   convenient; nothing breaks either way.
3. Keep `HomeArea.OpenAt(Vector2, int mask)` public and pure (no save access); the view uses it per pixel.

## Behaviour of the view

- Locked chunks: one CPU-baked texture (12 fps). Translucent mist (alpha at most ~75%, so grass and trees show
  through) from two billowing noise layers plus fast horizontal streaks, all drifting. Soft ~44 px edge that breathes
  in and out with the mist. Sorting order 2800 (mist), 2801 (wisps).
- Chunk opens: ~3.2 s, the mist pulls back from the side touching open land with a wavy, softly lit front (the edge
  stays soft all the way); 8-22 small clouds (FG_Wisp_0..3) lift and break apart.
- Mask shrinks (save reload): redraw at once, no animation. Mask = all 9: no fog.
- Test without saving: `HomeFogView.PreviewMask = 1 << 4;` then `HomeFogView.PreviewMask = (1 << 4) | (1 << 5);`
  and finally `HomeFogView.PreviewMask = -1;`.
