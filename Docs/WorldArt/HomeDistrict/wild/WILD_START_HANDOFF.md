# Home map "wild start": clear → camp → build → expand, plus beauty score. Art + UX hand-off for Cursor

Owner approved the candidate on 2026-10-28:
- `candidate_wild_world.png`: world, clearing, expansion panel, quest tracker, beauty badge.
- `candidate_wild_beauty.png`: the beauty panel.
- `candidate_wild_sprites_x4.png`: the new sprites.

**Goal:** the Home map starts as an overgrown lot. The player clears it for resources, camps, builds and expands land chunk by chunk, and designs the layout freely.
Claude did the art and UX. **Cursor writes all logic.**
Generators: `Docs/WorldArt/OriginalVillage/tools/OvWild.cs` (mocks) and `OvWild2.cs` (`[Ov]::RunWild`).

## 1. Assets (`Assets/Resources/World/HomeDistrict/Wild/`, PPU 16, Point, uncompressed)

| File | Size | Pivot | Use |
|---|---|---|---|
| `WL_Weed_0.png`, `WL_Weed_1.png` | 16×16 | bottom-centre | weed clumps (1 = with seed heads). Clear → fibre |
| `WL_ThornBush.png` | 36×26 | bottom-centre | dry thorn bush. Clear → fibre ×2, small collider |
| `WL_Stump.png` | 16×14 | bottom-centre | stump. Clear → wood ×2, collider |
| `WL_Log.png` | 32×14 | bottom-centre | rotten log. Clear → wood ×3, collider |
| `WL_SmallRocks.png` | 24×18 | bottom-centre | small rocks. Clear → stone ×1 |
| `WL_BigRock.png` | 26×18 | bottom-centre | big rock. Clear → stone ×3 (needs a pickaxe level later, optional), collider |
| `WL_Puff.png` | 3×1 (16×16) | centre | dust puff when something is cleared, 12 fps one-shot |
| `WL_Tent.png` | 48×40 | bottom-centre | starter shelter (rest point until the house exists), collider at the foot |
| `WL_Campfire.png` | 2×1 (16×20) | bottom-centre | flicker 6 fps. Pair it with `DayNight/DN_Glow_Lamp` at night |
| `WL_Stake.png` | 8×20 | bottom-centre | border stake with a red ribbon, every 2–2.5 units along a locked edge |
| `WL_PriceSign.png` | 28×26 | bottom-centre | expansion sign, one per lockable side, just outside the rope. Interactable |
| `WL_Fog.png` / `WL_FogEdge.png` | 16×16 | centre | overlay tiles for locked chunks (solid inside, dithered on the one-tile edge). Sorting above the ground and props, below the UI |

Rope between the stakes: a 1 px line in `#C8B48A`, drawn 10 px above the ground (LineRenderer or a sprite).

Reuse:
- `Small(…)` art already in the village (`OV_Rocks`, `OV_Stump`) for variety.
- `BD_Icon_Wood` / `BD_Icon_Stone` for costs.
- `FM_Items` icons for rewards.
- `RewardBanner` for "+N".

## 2. Land layout

- **Chunks:** the Home map becomes a 3×3 grid of chunks, each about 10×10.5 units, centred on the current zone. Start: only the centre chunk (local x −5..5, y −4.5..6) is open; the gate road from the south is always open.
- **Open chunk:** the normal ground, the clearables, and everything the player built.
- **Locked chunk:** the same ground + overgrowth under the fog tiles. It cannot be entered (walls or colliders on the open border).
- Camera bounds = the union of the open chunks, plus a 1-unit margin.
- **Start content:**
  - Centre chunk: about 30 weeds, 3 thorn bushes, 4 stumps, 1 log, 2 small + 2 big rocks.
  - A small cleared dirt patch with `WL_Tent` at (−0.6, 2.6) and `WL_Campfire` at (1.6, 1.0).
  - The mailbox at (1.6, −2.4), the gate posts and the "VE LANG" sign.
  - Seed the clutter in fixed spots (hash) so every new save looks the same.
- **Migration:** a save that already has `Housing.HasHouse` or any `build.sites` skips the wild start. Open all chunks that its existing objects use.
- Everything from the current approved Home map becomes **placeable content**, unlocked over time: pond, garden plots, coop, fences, flower rows, planters, bench, lamps, trees.
- The only fixed pieces are the gate, the sign and the mailbox.

## 3. Clearing (UX)

- Near a clearable (1 unit): prompt **DON E** (gold). Hold E 0.6 s (weeds 0.3 s) with the gold bar (24×3, track `#2A2A2A`, fill `#D8B040`) above it.
- **On done:** play `WL_Puff`, remove the object, then
  - add the resources and float "+N [icon]" above the spot (rises 12 px, fades over 1 s),
  - show the top banner only for the first clear of each type.
- Cleared cells become buildable. Weeds can regrow on untouched open grass slowly: 1 per in-game day, max 6. Weeds never regrow on cells the player has painted (path, plot).
- Mobile: tap the object, or the E button while near.

## 4. Expansion (UX)

- Each locked neighbour of an open chunk shows a `WL_PriceSign` on the shared edge.
- Near it: prompt **MO RONG E**, and the panel next to the sign:
  - slate `#1C1F26`, border `#4A5260`;
  - title "MO RONG DAT" and the side name in cyan ("PHIA DONG / TAY / BAC / NAM");
  - cost lines with icons: "GO have/need", "DA have/need" (green when enough, red when not);
  - button **MO RONG E** (grey until affordable, then green).
- **On expand:**
  - The fog over that chunk fades out over 1 s and the stakes and the sign are removed.
  - The camera bounds grow and the banner "DAT MOI: PHIA DONG" shows.
  - New price signs appear on the new chunk's locked neighbours.
- **Suggested costs:**
  - 1st chunk: 20 wood + 10 stone.
  - Each next chunk ×1.6, rounded.
  - Corner chunks also need a level gate (level 3).

## 5. Beauty score

- **Badge** top-right under the coins: "DIEM DEP N/next" with a thin gold bar (track `#1A1A22`). Tapping it, or key P, opens the panel.
- **Panel** (`candidate_wild_beauty.png`):
  - Title "DIEM DEP NHA O", "HIEN TAI N" in gold, and a 220×4 progress bar.
  - 4 tier rows: the reached tiers have a gold border and white text; the rest are grey.
  - Footer in cyan: what gives points.
- **Score** (suggested, recompute when something is placed or removed):
  - flower +1, tree +2, path cell +0.25 (cap +30), building +5, decor +1;
  - each uncleared clutter object −0.5 (so clearing raises the score);
  - clamp at 0.
- **Tiers** (suggested):
  - 10: rest heals +10 %.
  - 25: villagers visit (one NPC walks in by day).
  - 50: a weekly gift letter in the mailbox.
  - 100: unlocks a special house blueprint.
- Reaching a tier shows the banner "DIEM DEP 25: DAN LANG GHE THAM" (green).

## 6. Onboarding quests (through the mailbox, see `farm/FARM_LIVESTOCK_HANDOFF.md` §7)

Tracker top-left under the HP: "NHIEM VU" (gold) and up to 2 lines (white, green when done). The chain (suggested):

1. **DON 5 GOC CAY** (clear 5 stumps or logs) → reward 5 wood.
2. **DUNG LEU** (rest at the tent once) → unlocks the build mode.
3. **XAY NHA GO** (finish the house) → the tent becomes optional decor (keep or remove).
4. **MO RONG DAT** (open the first chunk) → unlocks the pond and garden plots in the build list.
5. **DIEM DEP 10** → a gift letter (seeds).

## 7. Free layout (needed for "user designs the map")

- `HomeDistrict.Apply` must build from **saved data**: the list of placed objects `{defId, x, y, flip}`, the painted land cells, the open chunks and the remaining clutter ids. Fixed positions are only a fallback.
- Build mode step 2 (free grid placement) from `build/BUILD_MODE_HANDOFF.md` becomes required.
- The four fixed Housing slots can stay as the house anchor only, or be dropped once free placement works. Keep `Housing.BuiltKey` for compatibility.
- Placing rules: inside the open chunks, not on a clutter object (clear it first), not on the gate road, no overlap with colliders.

## 8. Text (no diacritics)

DON · MO RONG DAT · PHIA DONG / TAY / BAC / NAM · MO RONG · DAT MOI · DIEM DEP · HIEN TAI · NHIEM VU · DON 5 GOC CAY · DUNG LEU · XAY NHA GO · NGHI HOI THEM 10% HP · DAN LANG GHE THAM · THU QUA MOI TUAN · MO KHUON NHA DAC BIET · XONG

## 9. Not done by Claude

- Every system above: chunks, fog and walls, clearing and regrowth, costs, the beauty calculation, quests, save migration, and the data-driven `HomeDistrict`.
- Input and the UI code.

Claude changed no gameplay code in this step.

## 10. Player-made pond, saplings, extra decor (approved 2026-10-28, `pond/candidate_pond_decor_x2.png`)

Assets: `Assets/Resources/World/HomeDistrict/Garden/` (PPU 16, Point, uncompressed). Generator: `tools/OvPond.cs` + `OvPond2.cs` (`[Ov]::RunPond`).

### Pond (dig tool in build mode, tab DAT: "DAO AO")

- **`PD_WaterTiles.png`**: 64×64, a **4×4 grid of 16×16 tiles**, Read/Write on, not sliced yet.
  - The cell index is the **corner mask**: bit 1 top-left, 2 top-right, 4 bottom-right, 8 bottom-left (1 = water at that corner).
  - Row = mask / 4, column = mask % 4.
  - Tiles are transparent outside the water, so they sit on the baked grass.
- **Data:** store water as a set of **vertices** (grid points). Each tile cell looks at its 4 corner vertices to get its mask. This is standard marching squares, which gives rounded shores with no extra rules.
  - Painting a cell with the dig brush sets its 4 corner vertices to water.
  - Erasing (the CO grass brush) clears the vertices that no water cell still uses.
  - Mask 0 = no tile; mask 15 = open water with a glint.
- **Collision:** block walking on mask-15 cells and on cells with 3 water corners. Ducks and fish use the same vertex set instead of the fixed pond ellipse.
- **Reuse for dressing on the water:** lily pads and the frog (`DayNight/DN_Frog`), fish (`DN_Fish`), ripples (`DN_Ripple`), reeds from `HD_PondBig` (or a small reed decor later).
- **Cost suggestion:** 1 stone per cell (stone lip). Stock is unlimited, gated by unlocking the pond (quest 4).
- The fixed `HD_PondBig` can stay as the default pond of migrated saves. New wild-start saves have no pond until the player digs one.

### Saplings (tab TRANG TRI → CAY NON; also given by quests and gifts)

| File | Size | Pivot | Stage |
|---|---|---|---|
| `SP_Leaf_0.png` / `SP_Teal_0.png` | 16×16 | bottom-centre | 0 sprout (just planted) |
| `SP_Leaf_1.png` / `SP_Teal_1.png` | 24×32 | bottom-centre | 1 sapling |
| `SP_Leaf_2.png` / `SP_Teal_2.png` | 48×48 | bottom-centre | 2 young tree |
| `OriginalVillage/OV_Tree_Leaf` / `OV_Tree_Teal` | 80×72 | bottom-centre | 3 grown: give it the normal tree components and the shadow sheet |

- Growth: one stage per in-game day (or 3 waterings, like the crops). Stages 0–1 have no collider; stage 2 has a small foot box; stage 3 gets the full tree setup.
- Beauty: +1 at stage 0–2, +2 when grown.

### Extra decor (tab TRANG TRI; movable, stored, flippable)

| File | Size | Pivot | Collider | Beauty |
|---|---|---|---|---|
| `DC_Slab.png` (stepping slab) | 16×16 | centre, ground order −8990 | none | +0.25 (counts as path) |
| `DC_GardenGate.png` | 32×24 | bottom-centre | posts only (two 0.3×0.3 boxes), walk through the middle | +2 |
| `DC_Swing.png` | 32×40 | bottom-centre | 2.0×0.3 at the foot | +3 |
| `DC_HangLantern.png` | 16×36 | bottom-centre | 0.3×0.3 | +2; lit at night with `DN_Glow_Lamp` at the lantern (head = foot + 1.6) |
| `DC_WhiteFence.png` | 32×20 | bottom-centre | 2.0×0.3 | +1 |
| `DC_PottedPlant.png` | 16×20 | bottom-centre | none | +1 |
| `DC_StoneBridge.png` | 48×24 | centre, order above water | none; makes the water cells under it walkable | +3 |
| `DC_Statue.png` | 16×28 | bottom-centre | 0.6×0.3 | +4 |
| `DC_FlowerShelf.png` | 32×24 | bottom-centre | 2.0×0.3 | +2 |
| `DC_FlowerCarpet.png` | 32×16 | centre, ground order −8990 | none | +2 |

Unlocks (suggested):
- Shop (Mira): potted plant, flower carpet.
- Quests and mail gifts: lantern, swing, statue.
- Workshop crafting (after XUONG MOC): gate, white fence, flower shelf, stone bridge.
- Card names (no diacritics): DA LAT · CONG VUON · XICH DU · DEN LONG · HANG RAO TRANG · CHAU CAY · CAU DA · TUONG · KE HOA · THAM HOA · CAY NON · DAO AO.
