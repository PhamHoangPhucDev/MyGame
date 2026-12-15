# GAME01 Village — Reference Lock

Owner decision 2026-10-27: **option B**. The reference clips are third-party footage (every frame carries the @baredevs TikTok watermark; the game's hero is "Eva"). GAME01 matches their **style, scale, materials and camera**, using **original GAME01 art**. Their buildings, signs and layout are not traced or copied.

Board: [VILLAGE_REFERENCE_BOARD.png](VILLAGE_REFERENCE_BOARD.png). Source: `video_2026-10-19_14-36-38 (N).mp4` from the zip. Upload "(23)" = catalog C23, checked by length (36.8 s in both).

## Village footage found

| Clip | Time | Shows | Use |
|---|---|---|---|
| (23) | 0:02–0:12 | Shop frontage behind a slab forecourt, NPC at door, `[E] Interact`, cobble street | **main reference** |
| (23) | 0:12–0:23 | Diagonal cobble street with slab borders, tree on grass, a second shop, speech bubble | street shape, curbs |
| (23) | 0:23+ | Aseprite editor | not used |
| (16) | 0:00–0:11 | Guild building, slate roofs, banners (camera pan, no street) | later: architecture |
| (27), (28) | whole | Homestead houses on grass, dirt paths (housing feature) | later: houses |
| (18) | 0:13.6 | Stone-paved training yard | material only |
| (7), (9) | start | Cobble + herringbone brick training floor | material only |

Not in any clip: a full village map, the link between streets, where the town meets the wilds, the smithy, storage, quest giver or the four zone exits.

## A. Directly visible (confirmed)

- **Camera:** top-down ¾, orthographic, follows the hero. The hero sits near screen centre (~53 % of height), and the world scrolls in both axes.
- **Scale:** 1 video px ≈ ¼ GAME01 px. The ref hero is ~15×24 art px; Aren is 14×21. The portrait view equals 144×256 GAME01 px, which is the same framing as the reference.
- **Shop frontage** (in hero units): wall ~8 hero widths wide; door ~1.8 hero widths wide and ~1.3 hero heights tall; timber frame with white plaster; red-orange shingle roof with a gable facing the camera; sign hung high on the facade.
- **Forecourt:** grey square slabs, **1 slab = 16 px**, 2–3 slabs deep in front of the shop. Raised edge drawn as a light curb line (~3 px: light, mid, dark). A path to the door runs through the forecourt, and wares tables stand either side.
- **Street:** organic cobblestones ~10–13 px, light warm grey, dark grout, lit top-left. Street edges turn at 45° with a stair-step curb.
- **Vegetation:** mid teal-green grass; round-canopy teal tree with a brown trunk and a dark ellipse shadow.
- **Pixel style:** 1 px dark outline on buildings and props, flat 3–4 tone shading, no gradients, no AA, light from top-left.

## B. Partly visible: reconstructed, flagged

- The roof top and back: cropped in the clip (the sign hides the gable). GAME01 draws a full gable with ridge and chimney.
- What lies beyond the frame edges, and how the streets connect.
- The section's extra 3 rows south (y −11…−8 local) only exist so the camera can scroll vertically.

## C. Not shown: needs owner approval

- The whole village layout, the gates to Training/Farm/Resource/Boss, and the other service buildings.
- NPC character art (Mira is still the graybox villager sprite).

## Locked specs for production

| Item | Spec |
|---|---|
| World | PPU 16, Point filter, no mipmaps, uncompressed, FullRect; 1 tile = 16 px |
| Ground | cobble 32×32 seamless (placed as 16×16 quarters), slab 16×16, curb overlays 16×16, diagonal split tiles |
| Buildings | pivot bottom-centre at the plinth; ~112 px wide for a shop; 1 px ink outline `#2A1C1E` |
| Palette | cobble `#B3A893/#CBC2AE/#9C917F/#7A6F62`, slab `#96969A/#A8A8AC/#6C6C73`, curb `#C6C6CA/#A9A9AF/#5C5C64`, plaster `#E6DEE2`, timber `#5C3A2A`, roof `#B4483A/#CC604A/#84302A` |
| Sorting | ground −9000, curbs −8900, shadows −8800, props and buildings via `SpriteSorter` (Y-sorted) |
| Camera | Village bounds must be taller and wider than one screen so the camera follows (the old hub locked it) |

Approved changes after checkpoint 1 (2026-10-27):
- Cobble tile is 48 px with ~12 px stones.
- Forecourts are 3 slabs deep.
- Single door is 25 px tall (≈1.2 hero heights).

Rule for every frontage: building → 3-row slab forecourt with a curb on the street side → 1-tile cobble path to the door, curbed both sides → NPC at the door → street.

Regenerate the art (PowerShell):

```powershell
$T="Docs\WorldArt\OriginalVillage\tools"; Add-Type -Path "$T\OvArt.cs","$T\OvBuildings.cs" -ReferencedAssemblies System.Drawing; [Ov]::Run("Assets\Resources\World\OriginalVillage")
```

Then re-apply the import settings (PPU 16, Point, no mipmaps, uncompressed, FullRect). Tiles get a centre pivot; buildings and props get bottom-centre.
