# GAME01 Village — Fidelity Report v2 (full village)

**Status:** the owner approved checkpoint 1 on 2026-10-27 (option B: match the reference style with original GAME01 art). This report covers the three fixes and the full rollout. The new layout is **OWNER_APPROVAL_REQUIRED**, because the footage never shows a village layout (REFERENCE_MISSING).

## Images
| File | Shows |
|---|---|
| `compare/COMPARE_v2_23_0m03s5_vs_Unity_portrait.png` | reference (23) 0:03.5 next to Unity 576×1024, after the fixes |
| `compare/v2_overview.png` | the whole village, top-down (44×37 tiles) |
| `compare/v2_p_apothecary.png`, `v2_p_smithy.png`, `v2_p_square.png` | portrait views in play |
| `compare/checkpoint1_*` | checkpoint 1 shots, kept for history |

## The 3 fixes
| Issue | Before | After |
|---|---|---|
| Cobbles | ~10 px stones, hard grout | ~12 px stones (4×4 per 48 px tile), softer grout `#857A6C`, matching the reference |
| Door | 30 px tall ≈ 1.45 hero heights | 25 px ≈ 1.2 hero heights (reference ≈ 1.3) |
| Shop position | forecourt 2 rows, full roof on screen | forecourt 3 rows, as in the reference; shop 1 tile higher; the roof crops at the top like the reference; door bottom at 30 % of screen height (reference 31 %) |

## Full village (RECONSTRUCTED, original GAME01 designs)
Layout (hub-local, 44×37 tiles; inferred, since the footage has no map):
- **Main street** runs north–south from the spawn (0, −5) to the north exit.
- **West street:** Mira's apothecary (red roof, timber frame), plus the slab corner in the south-west.
- **East street:** Bram's smithy (stone walls, charcoal roof, open forge, anvil).
- **North square:** Lark's guild hall (slate-blue roof, double door; reference (16) has a guild building) and Nell's storehouse (plank walls, barn door, crates). The Map NPC and map board stand in the square.
- **Exits** are signposts at street ends: Training (west), Resource (east), Farm (dirt path west of the square), Boss (north end, with the Warden beside it). The Future Region is a locked barrier on the east dirt path. The Notice board (main menu) is by the spawn.
- 14 trees with shadows on grass; edge colliders around the whole area; the camera follows the hero in both axes.

Every frontage uses the same rule as the reference: building → 3-row slab forecourt with a curb → cobble path to the door → NPC at the door → street.

## Consistent with the reference (VISUAL_MATCH_REVIEW)
Hero-to-building scale, portrait framing, cobble/slab/curb materials, timber-and-plaster style, scalloped shingles, 1 px ink outline, flat top-left shading, tree style.

## v3: NPC art (layout kept; NPCs APPROVED by owner 2026-10-27)
- Six original villagers on Aren's grid: 32×32 cell, chibi build (~12 px body, ~10 px head), 1 px `#1A1C24` outline, feet on the same row as Aren.
  - **Mira:** red hair, green apron.
  - **Bram:** bald, beard, leather apron.
  - **Lark:** blue cloak, satchel strap.
  - **Nell:** grey hair, white apron, keys.
  - **Map:** straw hat, map roll.
  - **Warden:** bronze cap, green tabard, spear.
- 4-frame idle: upper body sinks 1 px on frames 1–2, blink on frame 3. Played by `NpcIdle` at 3 fps with a random start phase.
- Images: `compare/v3_npc_lineup_with_Aren_x6.png`, `v3_npc_mira.png`, `v3_npc_square.png`, `v3_npc_bram.png`.
- Tested: the six NPCs swap to the new sprites with 4 frames each; labels sit above the heads; Nell's storage opens; 0 errors.
- Item 3 below is resolved.

## Still differs / not from the footage
1. Designs are GAME01 originals on purpose (option B).
2. The layout is inferred (REFERENCE_MISSING).
3. ~~NPCs use graybox villagers~~: resolved in v3 (NPC art).
4. The smithy, storehouse and signposts have no reference frame; they are drawn in the locked style (OWNER_APPROVAL_REQUIRED).
5. The day-tint overlay is sized to the camera, so it shows as a rectangle only in the zoomed-out overview, not in play.

## Preserved functionality (tested in Play Mode)
- Mira's shop and Lark's quest panel open from the new spots.
- All 6 interactables (smith, quest, storage, map, Warden, Notice) keep their callbacks.
- Walking into the Training and Farm signposts enters those zones. Returning puts the hero at the village spawn.
- Edge colliders hold the hero inside the village.
- No changes to combat, quests, rewards, saves, the hero, the UI kit or Dungeon L1–4.

## Compile / play
Unity 6000.3.26f1: recompile OK, 0 errors (only old warnings). Played in portrait 576×1024 and landscape 1920×1080.

## Files
- New: `Assets/Scripts/World/NpcIdle.cs` (v3), `Assets/Scripts/World/OriginalVillage.cs` (replaces the checkpoint `OriginalVillageSection.cs`, archived in `backup_2026-10-27/`), `OriginalVillageArt.cs`, `Assets/Resources/World/OriginalVillage/` (37 PNG + asset). Generator: `tools/OvArt.cs` + `tools/OvBuildings.cs` + `tools/OvPeople.cs` (`[Ov]::RunPeople(dir)` for the NPC sheets).
- Edited: `WorldNavigator.cs`, 3 lines: Apply, Extend bounds, and the village hint text.
- Revert: set `OriginalVillage.Enabled = false`, or restore `WorldNavigator.cs` from `backup_2026-10-27/`. `WorldNavigator.cs` and `Assets/Resources/World/` have never been committed, so that backup is the only earlier copy.
- The old village files (`VillageHubDress.cs`, `VillageArtSet*`, VH_00–06) are untouched. Their dressing is removed at runtime only. Nothing is committed.
