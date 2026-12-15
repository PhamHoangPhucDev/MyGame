# P7C.5 — Goblin Horn Tent

Branch `reference_rebuild_r2c`, HEAD `2f554ad`. Stash `stash@{0}` untouched. No commit, push, reset, or merge.

Result: **PASS**. One new tent is in Level 1. TentA and TentB files are unchanged.

## 1. Sources

MP4 was not decoded. The silhouette comes from:

- `GameReference/R1_Rebuild/ref_crops/REF_CAMP_tent.png`
- `Docs/ReferenceRebuild/R0/contact_sheets/sheet_19.png` (C19 0:08.4 and 0:12.9 are on that sheet)
- `Docs/ReferenceRebuild/R0/contact_sheets/sheet_22.png` (C22 0:04.8 and 0:17.7)

Canva is not connected in this session, so the sprite was drawn on the pixel grid from those frames. Subtitles, the TikTok mark, and the skill HUD were not copied.

## 2. TentA and the reference

`TentA.png` is 40×48 with a tight 35×39 sprite. It is a green triangle, a skull on the peak, and two poles. No horns, no side cloth, no door. Colors in the file: `#3A6C44`, `#244A34`, `#243A28`, `#8AB060`, `#704A2C`, `#482E1E`, `#181020`, `#302024`, bone `#E4DCC6` and `#A89C84`.

The reference tent is a tall cloth cone. Pale horns curve out from a small skull. Purple cloth hangs on both sides. The door is a dark opening. In the contact sheets the tent is much taller than the hero and sits at the back of the clearing.

`TentB.png` is the same drawing as TentA, recolored `#703A4A`. It was not overwritten.

## 3. New PNG

`Assets/Art/Environment/Tent_GoblinHorn.png`

Canvas 64×80. Opaque content bounds x=3..59, y=9..79, so 57×71, feet on the bottom row. 2696 opaque pixels. Alpha is only 0 or 255. No stray pixels. No color outside the list below.

Import: PPU 16, pivot (32, 0) bottom-center, Point, mipmaps off, compression off, no generated physics shape. GUID `c75a1000e4d64f2a9c8e1d5b6a700001`.

## 4. Palette

| Use | Hex | Source |
| --- | --- | --- |
| Cloth | `#3A6C44` | TentA |
| Dark cloth / hem | `#244A34` | TentA |
| Highlight ridge | `#8AB060` | TentA |
| Outline | `#243A28` | TentA |
| Wood stakes | `#704A2C`, `#482E1E` | TentA |
| Door | `#181020` | TentA |
| Door edge | `#302024` | TentA |
| Horns and skull | `#E4DCC6`, `#A89C84` | TentA bone |
| Purple cloth | `#5D2F4E` | Dominant purple in REF_CAMP_tent |
| Purple shadow | `#2A162F`, `#4B263F` | Same reference crop |

## 5. Pixel QA

`P7C5_shots/tent_1x.png`, `tent_draft_6x.png`, `compare_tenta.png`.

The new sprite shows both horns, the skull, the door, and the purple sides at gameplay scale. TentA does not. The 6× view is nearest-neighbor. No black backdrop was painted into the PNG.

## 6. Prefab, sorting, collider

No TentA or TentB prefab was overwritten. The camp tents are scene objects under `ForestProps`, with `SpriteSorter` and a small `BoxCollider2D`.

`Tent_GoblinHorn` uses the same pattern:

- Sorting layer Default. `SpriteSorter` sets order from the feet (`4000 - y*100`), same as the other props.
- Collider size `(1.35, 0.45)`, offset `(0, 0.22)`. It covers the foot, not the 5-unit-tall sprite.
- One renderer. No tree script was added.

## 7. Position

TentA’s slot `(-2.20, 3.70)` was tried first. The 4×5 sprite covered the cauldron, the barrel, the bones, and the left tree cut off one horn. That trial was not kept. Shots: `trial_tenta_slot.png`, `trial_beside.png`.

The kept position is `(-2.15, 5.80)`, on the north edge of the clearing, left of the lane. Right edge of the art is about x=-0.46, so the center lane x=0.2 and the campfire at `(0.45, 3.35)` stay open. TentA at `(-2.20, 3.70)` and TentB at `(2.70, 4.35)` stay active and do not sit on the new sprite. Spawn `(0.2, -6.2)` and exit `(0.2, 8)` were not moved.

The flag at `(-3.35, 4.15)` sorts in front of the lower-left cloth. The door stays visible in the portrait shot.

## 8. Before / after

Unity camera renders, portrait 576×1024 ortho 8, landscape 1920×1080 ortho 8.4375. Zoom was not changed to favor the tent.

- Camp portrait: `camp_before_portrait.png`, `camp_after_portrait.png`, camera `(0, 3.3)`
- Approach: `approach_before.png`, `approach_after.png`, camera `(0, -1.4)`
- Close: `camp_after_close.png`
- Landscape: `camp_before_landscape.png`, `camp_after_landscape.png`

From the spawn camera the horns sit near the top of the frame because the tent is at the back of the camp. The camp camera shows the whole silhouette.

## 9. Comparison

The camp portrait now has a horned green tent with a dark door and purple sides, which is the shape in C19 and C22. TentA remains the small triangle in front of it. No percentage match to the video is claimed.

Hero height in edit mode did not report a sprite bound (renderer bounds were zero). In play the hero stood at `(-0.70, 4.60)`, in front of the door, and was not pushed through the foot collider.

## 10. Regression

| Check | Result |
| --- | --- |
| Level 1 tent present at the saved position | PASS |
| Hero moved spawn → `(0.2, -1.5)` → beside the tent `(-0.70, 4.60)` | PASS as position sets. Keyboard walk NOT TESTED |
| Walk around the campfire | NOT TESTED as a path. The campfire collider was not edited |
| Goblin moved `(0.56, -0.42)` to `(-0.82, 3.76)` during wave 1 | PASS |
| Tree canopy coveredAlpha | PASS 0.40, 70 trees |
| Name + level | PASS `Goblin Lv.3`, `Goblin Archer Lv.3` |
| HP bar hides after 3 seconds | NOT TESTED |
| DamagePopup.Spawn | PASS method call |
| SkillHotbarUI | PASS present |
| F1–F5 and skills 1–5 | NOT TESTED |
| Four waves and Victory | NOT TESTED. Wave 1 of 4 started |
| Game Over / Retry | NOT TESTED |
| Portrait and landscape renders | PASS |
| Level 2–4 | PASS not written. Not started |
| Live console after play stop | PASS 0 errors |

## 11. Verdict

**PASS.** The sprite meets the pixel spec, the camp camera shows a horned tent that TentA does not, and the foot collider leaves the center lane open.

## 12. Files

- Added `Assets/Art/Environment/Tent_GoblinHorn.png` and `.meta`
- `Assets/Scenes/GameplayPrototype_Phase4Test.unity` gains one `ForestProps/Tent_GoblinHorn`
- Shots and this report under `Docs/ReferenceRebuild/Phase7/P7C5_shots/` and `P7C5_GOBLIN_TENT_REPORT.md`

Grass, DirtCorners, Ground, tree sprites, TentA.png, and TentB.png were not edited.

## 13. Rollback

Scene backup from before this object: `IncomingAssets/backup_before_phase7c5/GameplayPrototype_Phase4Test.unity`.

1. Copy that scene back over `Assets/Scenes/GameplayPrototype_Phase4Test.unity`.
2. Delete `Assets/Art/Environment/Tent_GoblinHorn.png` and its `.meta`.

## 14. Limits

The flag still crosses the lower-left cloth. The approach camera clips the horn tips. Full victory, Game Over, real key input, and the 3-second HP-bar hide were not run. The drawing is an original pixel sprite in the camp palette, not a trace of the video frame.
