# GAME01 Village — Final Report

Rule (owner, 2026-10-27): **option B**. Art is original GAME01, matching the reference videos' style, scale and camera. The reference footage is third-party (@baredevs) and was not traced. Baseline: the approved sample, the layout the owner chose to keep, and the six approved NPCs. Details are in `OriginalVillage/` (REFERENCE_LOCK, FIDELITY_REPORT, ASSET_MANIFEST).

## 1. Village areas done
| Area | Content | Basis |
|---|---|---|
| West street | Mira's apothecary, slab forecourt, wares table, herb crate, barrel, slab corner (SW) | reference (23) 0:02–0:23 — **approved sample** |
| East street | Bram's smithy (stone walls, forge), anvil, crate, barrel | same frontage rule, locked style |
| North square | Lark's guild hall, Nell's storehouse, Map NPC + map board | (16) guild idea; layout **kept by the owner** |
| Main street + exits | cobble street spawn→north; signposts: Training (W), Resource (E), Farm (dirt path W), Boss (N, Warden beside it); Future barrier (E path); Notice (menu) by the spawn | replaces the old 4-arch gate row |
| Nature | grass, 14 trees with shadows and canopy fade | (23) 0:13.6 |
| NPC | Mira, Bram, Lark, Nell, Map, Warden: 4-frame idle on Aren's grid | **owner approved** |

## 2. Areas without video evidence (layout to confirm)
- No clip shows a full village map. The connections between streets, the north square and the exit positions are layout the owner chose to keep, not video content.
- The smithy, storehouse, signposts, notice/map boards and the Future barrier have no direct frame; they are drawn in the locked style.
- The four gameplay exits (Training/Farm/Resource/Boss) keep their existing triggers. Only the positions are new.

## 3. Files changed
- New: `Assets/Scripts/World/OriginalVillage.cs`, `OriginalVillageArt.cs`, `NpcIdle.cs`, `BuildingFade.cs`. `Assets/Resources/World/OriginalVillage/` holds 43 PNG + `OriginalVillageArt.asset`.
- Edited: `Assets/Scripts/World/WorldNavigator.cs`, 3 lines (Apply, Extend bounds, village hint text).
- Generator: `Docs/WorldArt/OriginalVillage/tools/OvArt.cs`, `OvBuildings.cs`, `OvPeople.cs`.
- Not touched: `VillageHubDress.cs`, `VillageArtSet*` and VH_00–06 (the old dressing is only removed at runtime); the UI kit; Dungeon L1–4; saves; combat.
- Revert: set `OriginalVillage.Enabled = false`. Backups are in `OriginalVillage/backup_2026-10-27/`. `WorldNavigator.cs` and `Assets/Resources/World/` have never been committed. Nothing is committed now.

## 4. Game View images
- 9:16: `OriginalVillage/compare/v2_p_apothecary.png`, `v2_p_smithy.png`, `v2_p_square.png`, `v3_npc_mira.png`, `final_behind_shop_fade.png`.
- 16:9: `OriginalVillage/compare/final_landscape_square.png` (full village, north square, in play); `checkpoint1_unity_landscape.png` (checkpoint 1, history).
- Top-down overview: `OriginalVillage/compare/v2_overview.png`. NPC close-ups: `v3_npc_square.png`, `v3_npc_bram.png`.

## 5. Comparison with the reference video
`OriginalVillage/compare/COMPARE_v2_23_0m03s5_vs_Unity_portrait.png` sets (23) 0:03.5 beside Unity 576×1024.
- **VISUAL_MATCH** (side-by-side image exists): apothecary area. Hero-to-building scale, door (≈1.2 vs ≈1.3 hero heights), 3-row forecourt, curb, cobbles ~12 px, the roof cropped at the screen top, and the door bottom at 30 % vs 31 % of screen height.
- **Not compared**: the other areas have no matching reference frame. They follow the same locked spec and were checked against the approved sample only.

## 6. Checks (Unity 6000.3.26f1, Play Mode)
| Check | Result |
|---|---|
| Compile | OK, 0 errors (only old warnings in other files) |
| Ground | real Tilemap: Ground 44×37 cells (28 tile types), 2 curb layers |
| NPC | 6 NPCs, 4 frames each. Shop (Mira), quest (Lark) and storage (Nell) panels open. Smith, Map, Warden and Notice callbacks present |
| Gates | walking in enters **Training, Farm, Resource, Boss**. Returning puts the hero at the village spawn (0, 75) |
| Collision | the village edge holds the hero (west edge stops at x −21.7); buildings and props have foot colliders |
| Occlusion | the building fades when the hero is behind it (screenshot); tree canopies fade (existing component) |
| Camera | portrait and landscape cameras follow the hero inside the village bounds; other zones' bounds unchanged |
| Future barrier | interact → "Locked." (unchanged behaviour) |

## 7. Remaining limits
- The Future barrier was re-tested ("Locked."). The Warden's dungeon board was not re-run in this pass because the tool's safety check failed on that call; its callback is unchanged.
- The hanging signs don't fade with their building.
- The day-tint overlay is camera-sized, so it shows as a rectangle only in zoomed-out overview renders, not in play.
- The village hint text was the only text change. Simulated key presses are unreliable while the editor is unfocused, so walking tests used the movement script's input hook.
