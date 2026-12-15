# Phase 7C.1 — Art approval brief

Design only. No new game PNG was drawn. No live tile, prop, or scene was edited. Phase 7D was not started.

The prompts at the end are text for a later Claude + Canva pass. They were not sent.

## Git

Branch `reference_rebuild_r2c`. HEAD `2f554ad`, with `0cb5172` and `a79eb1b` under it. `stash@{0}` was not touched. No merge, push, reset, clean, or amend.

Still uncommitted from earlier phases: `GameplayPrototype_Phase4Test.unity`, `DamagePopup.cs`, `SkillHotbarUI.cs`, and `Docs/ReferenceRebuild/Phase7/`. This step adds documents only.

## What was actually compared

Contact sheets, not decoded MP4 frames. The MP4 files are still on disk, and this pass did not open them.

| Source | Frames used |
|---|---|
| `sheet_04.png` | C04 0:08.1, 0:11.0, 0:21.3. Wide dirt, jagged grass, trees around a clearing |
| `sheet_06.png` | C06 0:01.7, 0:08.5. Grass field with a dirt edge. Later frames are a map and a boss |
| `sheet_19.png` | C19 0:08.4, 0:12.9. Horned tent, brazier, loose tree groups. TikTok outro ignored |
| `sheet_22.png` | C22 0:04.8, 0:17.7. Day camp, horned tents, braziers, goblins |
| `sheet_24.png` | C24 0:01.1, 0:32.3, 0:34.6. Canopy over the hero. 0:14.5–0:30.1 is the Godot editor and was ignored |
| Crops | `REF_GROUND_grass_dirt.png`, `REF_CAMP_tent.png`, `REF_CAMP_brazier.png`, `REF_TREE_ingame.png` |
| Current | `P7C_shots/before_spawn.png`, `after_spawn.png`, `before_camp.png`, `after_camp.png`, `after_tree.png`, `after_landscape.png` |

This is not a 90–100 percent match.

## 1. Current versus reference

Sampled every second pixel in `after_spawn.png`, skipping the top 70 px and the bottom 190 px: about 58 percent dirt, 27 percent grass, 15 percent other. The portrait view is a dirt column with grass only at the sides.

`after_landscape.png`, sampled every fourth pixel: about 76 percent grass and 17 percent dirt. The left 480 px of that frame had no dirt pixels in the sample. The right side was almost the same. The dirt sits in a vertical band in the middle.

C04 0:08.1 and 0:21.3 show a dirt clearing that is wide and short, with a scalloped grass edge, and grass still fills most of the frame. C22 0:04.8 puts the horned tents and the brazier in the play field, not as a pile cut by the top HUD.

`Tree_Forest_A_0` is 62×55 px. At PPU 16 that is 3.88×3.44 world units. The hero body cell is about 14×21 px, so the canopy is about 4.4 body-widths across and 2.6 body-heights tall. `REF_TREE_ingame.png` and C24 0:01.1 show a rounder canopy that takes more of the frame, with a purple rim this tree does not have. `Tree_Forest_A` and `Tree_Forest_B` read as the same silhouette repeated.

Camp props are already in the scene, clustered from about y 3.1 to 5.5. On the spawn camera (hero at 0.2, -6.2, camera y -1.4, ortho 8) that cluster sits in the top fifth of the 576×1024 frame, under CLEAR WAVES. `TentA` is 35×39 px, about 2.2×2.4 world units, roughly 1.9 hero-heights. The reference tent is a tall horned cloth structure.

`GrassSoft.png` is 16×16 and only these opaque colors, counted from the file:

| Hex | Pixels |
|---|---|
| #6C9A46 | 47 |
| #6E9C48 | 40 |
| #6F9D49 | 39 |
| #6D9B47 | 39 |
| #6F9D48 | 14 |
| #709E49 | 14 |
| #6B9945 | 11 |
| #6D9A46 | 8 |

`Dirt.png` is 252 pixels of #A88E60 and 4 pixels of #947A50. `GrassDark.png` is #60804A.

`DirtM1.png` also paints #B09262, #A4C270, and #92B262. Those greens are not in `GrassSoft`. A new corner must not copy that fringe.

## 2. Grass variants to draw later

Three new files. Do not replace `Assets/Art/Tiles/GrassSoft.png`.

Each tile is 16×16, PPU 16, point filter, no mipmaps, no black outline.

The outer one-pixel ring uses only the eight GrassSoft hex values above, so four copies still meet without a seam. Variation stays inside that ring, at most six pixels that are not the dominant #6E9C48. No new hue. No #A4C270.

| File | Interior change |
|---|---|
| GrassSoft_N1 | A three-pixel tuft of #6B9945 |
| GrassSoft_N2 | Two pixels of #709E49 |
| GrassSoft_N3 | A 2×2 block of #6D9B47 |

Swatch: `P7C1_annotations/palette_swatch.png`.

## 3. Dirt inner corners to draw later

Four new overlays. Do not replace `Dirt.png` or `DirtM0`–`DirtM15`.

16×16, PPU 16. Dirt pixels are only #A88E60 and #947A50. Every other pixel is alpha 0. No grass color painted into the overlay, so the live GrassSoft shows through and the #A4C270 fringe does not spread.

| File | Dirt wedge |
|---|---|
| DirtIC_NE | Top-right corner of the cell |
| DirtIC_SE | Bottom-right |
| DirtIC_SW | Bottom-left |
| DirtIC_NW | Top-left |

They are not wired. The live Camp mask is still the 4-bit edge set. Placing them needs a later approved pass. The yellow cell in `P7C1_annotations/dirt_corner_diagram.png` marks that slot. The diagram is not a tile.

## 4. Tent to draw later

New file `Tent_GoblinHorn.png`. Do not overwrite `TentA.png` or `TentB.png`.

Canvas 64×80. Drawn content about 56×72. Pivot bottom-center. PPU 16. Content size in the world is about 3.5×4.5, about 3.4 hero-heights, so it can stand next to the 21 px body without covering the lane by itself.

Read from the reference crop: tall green cloth, pale horns, a skull, a dark door. Camp colors already in `TentA`: #3A6C44, #244A34, #704A2C, #181020. Bone and a muted purple cloth may be added inside this new sprite only.

Transparent background. No black rectangle. Point filter.

It is not placed in the scene.

## 5. Tree proposal

Do not scale `Tree_Forest_A` or `Tree_Forest_B`. A scale would grow the trunk collider and the occlusion volume together.

A third canopy is optional and only as a new sprite, `Tree_Forest_C.png`, canvas 80×72, PPU 16, pivot bottom-center. The trunk collider stays the current trunk. `TreeCanopyOcclusion` stays at alpha 0.40 and should keep driving the canopy renderer only.

If that sprite is rejected, the level keeps the two current trees. No code change either way until approval.

## 6. English prompts

Do not run these until the project owner accepts the files and the delivery folder.

```
Create a NEW 16x16 PNG named GrassSoft_N1.png. Do not open or overwrite Assets/Art/Tiles/GrassSoft.png.
Pixel art, point sampled, no anti-aliasing, no black outline, no drop shadow.
Use only these colors: #6C9A46 #6E9C48 #6F9D49 #6D9B47 #6F9D48 #709E49 #6B9945 #6D9A46.
The outer 1-pixel ring must be mixable with a field of #6E9C48. Inside the ring, change at most six pixels, as a short tuft of #6B9945.
PPU will be 16. Transparent pixels are not required; the tile is opaque.
```

```
Create GrassSoft_N2.png and GrassSoft_N3.png with the same rules and the same eight colors.
N2: two pixels of #709E49 inside the ring.
N3: a 2x2 block of #6D9B47 inside the ring.
Do not overwrite GrassSoft.png, GrassSoft_N1.png, or any file under Assets/Art/Tiles.
```

```
Create four NEW 16x16 PNGs: DirtIC_NE.png, DirtIC_SE.png, DirtIC_SW.png, DirtIC_NW.png.
Do not overwrite Assets/Art/Tiles/Dirt.png or DirtM0.png through DirtM15.png.
Each file is an overlay. Dirt pixels use only #A88E60 and #947A50. Every pixel outside the dirt wedge is alpha 0.
NE is the top-right wedge, SE bottom-right, SW bottom-left, NW top-left.
Do not paint #A4C270, #92B262, or any other green. No black outline.
```

```
Create a NEW sprite Tent_GoblinHorn.png on a 64x80 canvas. Do not overwrite TentA.png or TentB.png.
Transparent background. Pixel art, no anti-aliasing.
Draw a goblin camp tent about 56 pixels wide and 72 pixels tall, feet on the bottom row, centered.
Tall green cloth using #3A6C44 and #244A34, wood #704A2C, dark door #181020, pale horns and a small skull.
PPU will be 16. Leave the file outside Assets until it is approved.
```

```
Create a NEW canopy sprite Tree_Forest_C.png on an 80x72 canvas. Do not overwrite Tree_Forest_A.png or Tree_Forest_B.png.
Transparent background. Pixel art. A rounder canopy than a 62x55 tree, trunk at the bottom center, no purple editor outline.
Do not include a collider and do not scale an existing tree. PPU will be 16.
```

## 7. Files that must not change

- `Assets/Art/Tiles/GrassSoft.png`, `GrassDark.png`, `Dirt.png`, `DirtM0.png`–`DirtM15.png`
- `Assets/Art/Environment/TentA.png`, `TentB.png`
- `Assets/Art/GoblinCampPhase4/Tree_Forest_A.png`, `Tree_Forest_B.png`
- `Assets/Art/Rebuild/Tiles/GrassSoft_V1.png`, `GrassSoft_V2.png`, and every `DirtIC_*.png` already there
- `Assets/Scripts/Combat/DamagePopup.cs`, `Assets/Scripts/UI/SkillHotbarUI.cs`
- `Assets/Scenes/GameplayPrototype_Phase4Test.unity` until a later approved layout pass
- Level 1–4 wave counts, exit `(0.2, 8)`, hero spawn `(0.2, -6.2)`
- `Player_Aren` prefab `Assets/Art/Rebuild/R2C/Aren/Prefabs/Player_Aren.prefab`

## 8. Decisions for the project owner

1. Approve GrassSoft_N1–N3 in the review folder, or reject grass variation.
2. Approve the four transparent DirtIC overlays, or keep the stepped corners.
3. Approve Tent_GoblinHorn as a new sprite, or keep TentA and TentB.
4. Approve Tree_Forest_C as a new canopy, or keep the two current trees unscaled.
5. Approve the layout notes in `P7C1_LAYOUT_PROPOSAL.md` before any scene edit.

Until those five are answered, do not place art and do not start Phase 7D.
