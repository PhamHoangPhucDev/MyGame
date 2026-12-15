# World art phase 1 — village hub

The hub is no longer a flat green rectangle. The same service spots, gates, and callbacks are in place. Training, farm, resource, and boss interiors were not dressed.

## What changed

The hub ground is tiled with the approved `GrassSoft` set. A dirt path runs from the south entrance through the plaza to the north gate row, with side branches to the shop, smith, quest, and storage.

Each stop has a landmark beside the existing interaction point:

| Area | Landmark |
|---|---|
| Entrance | Two posts at the south end of the street |
| Plaza | Stone well |
| Shop (Mira) | Red-striped stall |
| Blacksmith (Bram) | Forge |
| Storage (Nell) | Crates |
| Map | Travel board |
| Quest (Lark) | Blue banner |
| Dungeon entry (Warden) | Posts flanking the north street |
| Training, farm, resource, boss gates | Wooden arches with a colored flag |
| Frame | `Tree_Forest_C` outside the walk area, compact trees at the corners |

Trees use `TreeCanopyOcclusion`. Standing under a compact tree faded its canopy to 0.40. Trunk colliders stay small so the paths stay open.

## Files

- `Assets/Scripts/World/VillageHubDress.cs` — paints the hub at runtime
- `Assets/Scripts/World/VillageArtSet.cs` — sprite slots for later art
- `Assets/Resources/World/VillageArtSet.asset` — grass and tree references
- `Assets/Scripts/World/WorldNavigator.cs` — one call after the hub services are built
- Backup: `IncomingAssets/backup_before_village_art/WorldNavigator.cs`

No scene save. The scene was not dirty. No combat, reward, save, or Phase 12E changes.

## Placeholder, ready to swap

Approved art already used: `GrassSoft_N1`, `GrassSoft_N2`, `GrassSoft_N3`, `Tree_Forest_C`, `Tree_Forest_C_Compact`. PPU 16, point filter, no mipmaps.

Still generated at PPU 16, and empty on `VillageArtSet` so a sprite can replace them without moving gameplay:

- Dirt path
- Villagers
- Stall, forge, crates, travel board, quest banner, well
- Gate arches and entrance posts
- Bushes

`Tent_GoblinHorn` was not used. It is a 4×5 unit goblin tent and would cover the shop path.

## Tests

Play from the main menu into the hub. Console ground truth after the pass: 0 errors.

| Check | Result |
|---|---|
| Landscape 1920×1080 overview | PASS |
| Portrait 576×1024 street, shop, smith, storage, plaza, gates | PASS |
| Bag, shop, quest, map, dungeon board | HANDLER_PASS |
| Farm gate opens the farm zone and the return lands back on the hub | HANDLER_PASS |
| UI readable over the new ground | PASS |
| Save keys | Unchanged (coins 10, exp 346, unlock 5) |

Shots in `Docs/WorldArt/Shots/`:

- `landscape_overview.png`
- `portrait_entrance.png`
- `portrait_plaza.png`
- `portrait_shop.png`
- `portrait_smith.png`
- `portrait_storage.png`
- `portrait_training.png`
- `portrait_farm.png`
- `portrait_resource.png`

Stopped here. Level 1–4 were not touched.
