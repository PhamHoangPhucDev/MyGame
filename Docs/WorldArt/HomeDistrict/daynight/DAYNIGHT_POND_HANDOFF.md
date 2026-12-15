# Day/night, tree shadows and pond life (Home map): art + UX hand-off for Cursor

Owner approved the candidate on 2026-10-28 (`candidate_daynight_x2.png`).
The feature reference is clip 19 (time-of-day tint, soft tree shadows, fireflies), analysed for features only.
Claude did the art. **Cursor writes the logic.**
Generators: `Docs/WorldArt/OriginalVillage/tools/OvNight.cs` and `OvNight2.cs` (`[Ov]::RunDayNight`).

## 1. Assets (`Assets/Resources/World/HomeDistrict/DayNight/`, PPU 16, Point, uncompressed, Read/Write on)

The sheets are **not sliced yet**; slice them by the grid below.

| File | Grid (cell) | Pivot | Use |
|---|---|---|---|
| `DN_TreeShadow_ForestC.png`, `_Leaf.png`, `_Teal.png` | 1×5 (208×64) | **custom (0.5, 0.3125)** = foot at px (104, 44) of each cell | rows: 0 Morning, 1 Noon, 2 Afternoon, 3 Evening, 4 Night. One sheet per tree sprite: `Tree_Forest_C`, `OV_Tree_Leaf`, `OV_Tree_Teal` |
| `DN_Glow_Lamp.png` | 28×28 | centre | warm glow over the slot lanterns / street lamps / gate posts at the lamp head |
| `DN_Glow_Window.png` | 32×32 | centre | warm spill in front of the house door / lower windows |
| `DN_Glow_Firefly.png` | 10×10 | centre | halo under each firefly |
| `DN_House_NightWindows.png` | 128×104 | bottom-centre | lit windows overlay, same canvas as `HD_BigHouse` (same position, sorting +1) |
| `DN_Firefly.png` | 4×1 (8×8) | centre | blink loop |
| `DN_Butterfly.png` | 4×2 (8×8) | centre | row 0 white, row 1 orange; flap loop |
| `DN_Fish.png` | 4×1 (16×8) | centre | fish shadow under the water, faces right (flipX for left) |
| `DN_Ripple.png` | 4×1 (16×8) | centre | one-shot ring (grow + fade) |
| `DN_Sparkle.png` | 3×1 (8×8) | centre | water glint, ping-pong |
| `DN_Frog.png` | 5×1 (16×12) | centre | cols 0–1 idle on the lily pad (throat), cols 2–4 jump (crouch, air, land + splash) |

## 2. Time of day (uses the existing clock)

`WorldServices.Update` already keeps `t = (clock mod DayLengthSeconds) / DayLengthSeconds` and calls `ShadeWorld(night)` with night = t > 0.65. Keep that clock; replace the on/off shade with these keys and blend linearly between them:

| Key | t | Tint (global light colour) | Strength | Shadow row | Lights | Life |
|---|---|---|---|---|---|---|
| Morning | 0.00 | `#FFE8C8` | 0.18 | 0 | off | butterflies |
| Noon | 0.20 | `#FFFFFF` | 0.00 | 1 | off | butterflies, fish |
| Afternoon | 0.40 | `#FFF4E0` | 0.08 | 2 | off | butterflies, fish |
| Evening | 0.55 | `#F0A868` | 0.35 | 3 | lamps on at t ≥ 0.58 | — |
| Night | 0.65–0.92 | `#5A6AA8` | 0.55 | 4 | lamps + windows on | fireflies, frog croak |
| Dawn | 0.92–1.00 | blend Night → Morning | | 4 → 0 | lamps off at 0.96 | |

- The strength k means `colour = c*(1-k) + c*tint*k`. With URP 2D, set the Global Light 2D colour and intensity to that result. Without it, a full-screen multiply quad under the UI gives the same look.
- The UI is **not** tinted.
- Rain (the existing flag) at night: lower firefly count to 0 and add ripples on the pond at random.

## 3. Tree shadows

- Each tree gets one shadow `SpriteRenderer` child at its foot (the pivot is set so the foot matches). Sorting: ground order −8990 (above the baked ground and flowers, under everything Y-sorted).
- Shadows replace the round `OV_Shadow_TreeV3` blob used now. Keep the blob only for trees without a sheet.
- Switch rows at each key boundary with a 0.5 s alpha crossfade (two renderers, or fade out, swap, fade in). Do not slide pixels.
- Apply in the Home map (`HomeDistrict.Tree`). The same sheets also work for the village trees (`OriginalVillage.Tree`): same sprites, same pivot.
- House and coop shadows are not part of this pass. A simple dark offset rectangle can stand in, or ask Claude for sheets.

## 4. Lights (evening and night)

- `DN_Glow_Lamp` on:
  - the 4 slot lanterns (local x −2.2/−0.7/0.8/2.3, y 1.2 + 0.75 = the lamp head),
  - the 2 gate posts (±1.1, −6.4 + 1.6),
  - every `OV_LampV3` (head = foot + 2.1).
- Glows use an additive (or "Sprite-Lit-Default + light") material, order above the props, alpha fades in over 1 s.
- House: show `DN_House_NightWindows` (only when the house is built) and two `DN_Glow_Window` at local (−1.9, 4.1) and (1.9, 4.1).
- Flicker: lamp glow scale 1.0 ↔ 1.05, random 0.3–0.6 s.

## 5. Ambient life

| Thing | When | Where (Home local) | Motion |
|---|---|---|---|
| Butterflies | morning → afternoon, not in rain | 2–3 over flower rows / planters (x −3.5..3.5, y −1.5..0.5) and the garden | wander in small loops (radius 1–1.5), flap 10 fps, sit on a flower for 1–2 s |
| Fireflies | night | 6–10 over the grass near the pond and the trees (avoid the yard) | slow drift 0.2 u/s, blink 6 fps with random offset, halo `DN_Glow_Firefly` |
| Fish | day | 2 inside the pond ellipse (−4.7, −3.9) radii 2.2×1.1 | swim straight 2–4 s, turn (flipX), 6 fps; sorting just above `HD_PondBig` (−8958) |
| Ripples | random every 3–6 s; under each swimming duck; rain | on the pond | one-shot 8 fps then destroy |
| Sparkle | day, 2–3 spots | on open water | ping-pong 4 fps, random delay |
| Frog | any time, on the lily pad at about (−3.1, −4.6) | idle (cols 0–1, 3 fps); every 8–15 s it jumps to another pad (cols 2–4) and spawns a ripple where it lands | at night: emote `FM_Emotes` note above it now and then (croak) |

The dog, chickens and ducks are unchanged (see `farm/FARM_LIVESTOCK_HANDOFF.md`). At night they sit or sleep (`FM_Emotes` zz).

## 6. Not done by Claude

- The tint blend, shadow switching, light toggles and all ambient spawning/movement.
- Slicing the sheets, and the village roll-out.

Claude changed no gameplay code in this step.

## 7. Building shadows (approved 2026-10-28)

`Assets/Resources/World/HomeDistrict/DayNight/DN_BldgShadow_<Name>.png`, one sheet per building, **1×5 rows** (Morning, Noon, Afternoon, Evening, Night), same timing and crossfade as the tree shadows (section 3). Slice with **pivot (0.5, y)** so the building's foot lands on its position:

| Sheet | Cell (px) | Pivot y (from bottom) | For sprite |
|---|---|---|---|
| `DN_BldgShadow_Tent` | 96×44 | 0.364 | `Wild/WL_Tent` |
| `DN_BldgShadow_Cottage` | 160×60 | 0.267 | `HD_Cottage` |
| `DN_BldgShadow_BigHouse` | 256×76 | 0.211 | `HD_BigHouse` (and `BD_Scaffold` while building) |
| `DN_BldgShadow_Barn` | 192×68 | 0.235 | `HD_Barn` |
| `DN_BldgShadow_Workshop` | 192×64 | 0.250 | `HD_Workshop` |
| `DN_BldgShadow_Coop` | 80×42 | 0.381 | `HD_Coop` |

Sorting −8990 (same layer as the tree shadows). Hide the shadow while a building is only a foundation.
Generator: `tools/OvBldg.cs` (`BuildingShadow`) and `OvBldg2.cs` (`[Ov]::RunBuildingsArt`).
