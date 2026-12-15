# Village Hub prop list, grouped by zone

Every size below was measured from the concept sprites in `VH_02_Asset_Groups.png`. Props include their 1 px outline; ground tiles are 16x16 with no outline. All art is PPU 16, point filter, no mipmaps, no compression.

- **Pivot:** bottom-centre (0.5, 0) on every prop, centre on tiles.
- **Anchor:** hub-local position (hub origin is world 0, 80). It matches the current `VillageHubDress` / `WorldNavigator` spots unless the note says otherwise.
- **Collider:** a small foot box only, so the hero can walk close and stay visible. Tall parts never block.
- **Priority:** P1 is needed for the hub to read. P2 adds identity. P3 is dressing.
- **Slot:** the existing `VillageArtSet` field it can fill. If the slot is empty, a new field is needed.

The same data is in `VH_06_Prop_List.csv`.

## 1. Village entrance

| Sprite | Family | Px | Tiles | Anchor | Collider | Pri | Slot | Note |
|---|---|---|---|---|---|---|---|---|
| `VH_EntranceArch` | Landmark | 54x40 | 3.38 x 2.5 | 0, -7.7 | 2 post boxes 0.4x0.3 at the feet | P1 | post (replace EntranceL/R) | Sits on the fence line; canopy fade like trees |
| `VH_Signpost` | Signpost | 20x26 | 1.25 x 1.63 | -2.6, -5.7 | 0.2x0.2 post | P2 |  |  |
| `VH_WelcomeBoard` | Notice board | 20x24 | 1.25 x 1.5 | 3.4, -6.3 | 2 post boxes | P2 |  | Replaces the current "Notice" placeholder art |
| `VH_LampPost` | Signpost | 11x28 | 0.69 x 1.75 | +/-1.6, -4.3 | 0.2x0.2 | P2 |  | Pair; flanks the street |
| `VH_FenceRail` | Fence | 18x14 | 1.13 x 0.88 | y -7.7 and 4.7 rows | edge collider along the row | P1 |  | Tiles every 1 unit |
| `VH_FenceRailV` | Fence | 6x18 | 0.38 x 1.13 | x +/-8.1 columns | edge collider | P1 |  | Side fence |

## 2. Central plaza

| Sprite | Family | Px | Tiles | Anchor | Collider | Pri | Slot | Note |
|---|---|---|---|---|---|---|---|---|
| `VH_Tile_Cobble_A/B/C` | Ground | 16x16 | 1 x 1 | tiles x -3..2, y -1..2 | none | P1 | new cobble[] slot | 3 variants; octagon footprint |
| `VH_Well` | Landmark | 32x34 | 2 x 2.13 | -1.75, 1.0 | ellipse/box 1.6x0.6 at base | P1 | well | Hub landmark |
| `VH_Bench` | Hub prop | 24x12 | 1.5 x 0.75 | -1.0, -0.6 | 1.2x0.3 | P3 |  |  |
| `VH_Planter` | Hub prop | 18x14 | 1.13 x 0.88 | -3.6, 2.4 | 0.9x0.3 | P3 |  |  |

## 3a. Warden post (dungeon board)

| Sprite | Family | Px | Tiles | Anchor | Collider | Pri | Slot | Note |
|---|---|---|---|---|---|---|---|---|
| `VH_WardenBoard` | Notice board | 32x32 | 2 x 2 | -2.4, 3.3 | 2 post boxes | P1 | post (replace DungeonL) | Dungeon board; interaction stays on Warden NPC |
| `VH_Brazier` | Hub prop | 14x20 | 0.88 x 1.25 | -0.9 / 1.6, 3.2 | 0.4x0.2 | P2 | post (replace DungeonR) | Pixel glow only; optional 2-frame flicker |
| `VH_Banner_Warden` | Banner | 14x30 | 0.88 x 1.88 | optional | 0.15x0.15 pole | P3 |  |  |

## 3b. Quest post (Lark)

| Sprite | Family | Px | Tiles | Anchor | Collider | Pri | Slot | Note |
|---|---|---|---|---|---|---|---|---|
| `VH_QuestBoard` | Notice board | 28x28 | 1.75 x 1.75 | -4.6, -3.15 | 2 post boxes | P1 | banner slot neighbour | Lark stands at -3, -3.75 |
| `VH_Banner_Quest` | Banner | 14x30 | 0.88 x 1.88 | -6.2, -3.0 | 0.15x0.15 pole | P1 | banner | Blue = quest |
| `VH_Barrel` | Container | 14x17 | 0.88 x 1.06 | -2.6, -2.75 | 0.6x0.3 | P3 |  |  |

## 4. Shop stall (Mira)

| Sprite | Family | Px | Tiles | Anchor | Collider | Pri | Slot | Note |
|---|---|---|---|---|---|---|---|---|
| `VH_Stall` | Shop prop | 50x40 | 3.13 x 2.5 | -4.3, -1.05 | counter box 2.6x0.4 | P1 | stall | Coin plaque on the street-facing end |
| `VH_PotionShelf` | Shop prop | 18x24 | 1.13 x 1.5 | -6.7, -0.1 | 0.9x0.3 | P2 |  |  |
| `VH_AppleCrate` | Shop prop | 18x14 | 1.13 x 0.88 | -6.6, -1.0 | 0.9x0.3 | P2 |  |  |
| `VH_HangSign_Shop` | Signpost | 14x16 | 0.88 x 1 | on stall post | none | P3 |  |  |

## 5. Blacksmith corner (Bram)

| Sprite | Family | Px | Tiles | Anchor | Collider | Pri | Slot | Note |
|---|---|---|---|---|---|---|---|---|
| `VH_Forge` | Blacksmith prop | 36x38 | 2.25 x 2.38 | 4.6, -1.05 | box 2.0x0.6 | P1 | forge | Mouth faces south/street |
| `VH_Smoke` | VFX | 12x14 | 0.75 x 0.88 | 5.1, 1.2 | none | P3 |  | 3-frame loop, alpha allowed |
| `VH_Anvil` | Blacksmith prop | 20x14 | 1.25 x 0.88 | 2.4, -0.6 | 0.9x0.3 | P1 |  |  |
| `VH_QuenchBarrel` | Blacksmith prop | 15x17 | 0.94 x 1.06 | 6.6, -1.0 | 0.7x0.3 | P2 |  |  |
| `VH_WeaponRack` | Blacksmith prop | 24x24 | 1.5 x 1.5 | 7.0, 0.3 | 1.2x0.3 | P2 |  |  |
| `VH_CoalPile` | Blacksmith prop | 18x11 | 1.13 x 0.69 | optional | none | P3 |  |  |
| `VH_Grindstone` | Blacksmith prop | 18x16 | 1.13 x 1 | optional | 0.8x0.3 | P3 |  |  |
| `VH_Tile_Ash` | Ground | 16x16 | 1 x 1 | tiles x 3..5, y -2..-1 | none | P2 |  | Smith yard floor |

## 6. Storage / warehouse (Nell)

| Sprite | Family | Px | Tiles | Anchor | Collider | Pri | Slot | Note |
|---|---|---|---|---|---|---|---|---|
| `VH_Warehouse` | Container | 52x44 | 3.25 x 2.75 | 5.4, -3.15 | box 2.8x0.6 (door gap optional) | P1 | crates | Thatch roof, open doors |
| `VH_CrateStack` | Container | 22x26 | 1.38 x 1.63 | 7.3, -3.3 | 1.2x0.4 | P1 | crates |  |
| `VH_Crate` | Container | 16x16 | 1 x 1 | loose | 0.8x0.4 | P2 |  | Matches Environment/Crate.png palette |
| `VH_SackPile` | Container | 26x17 | 1.63 x 1.06 | 7.4, -4.7 | 1.4x0.3 | P2 |  |  |
| `VH_Sack` | Container | 14x15 | 0.88 x 0.94 | loose | 0.6x0.3 | P3 |  |  |
| `VH_LedgerDesk` | Container | 20x15 | 1.25 x 0.94 | optional | 1.0x0.3 | P3 |  |  |
| `VH_Tile_Plank` | Ground | 16x16 | 1 x 1 | tiles x 3..6, y -4 | none | P2 |  | Boardwalk |

## 7. Travel / map board

| Sprite | Family | Px | Tiles | Anchor | Collider | Pri | Slot | Note |
|---|---|---|---|---|---|---|---|---|
| `VH_MapBoard` | Notice board | 28x28 | 1.75 x 1.75 | 1.85, 1.1 | 2 post boxes | P1 | board | Map interaction |
| `VH_Waystone` | Landmark | 18x32 | 1.13 x 2 | 3.3, 1.4 | 0.7x0.3 | P2 |  | Rune can pulse (2 frames) |

## 8. Training gate

| Sprite | Family | Px | Tiles | Anchor | Collider | Pri | Slot | Note |
|---|---|---|---|---|---|---|---|---|
| `VH_Gate_Training` | Gate | 28x36 | 1.75 x 2.25 | -3, 4.6 (now -2.7, 5.4) | 2 post boxes 0.25x0.25 | P1 | arch | Crimson + sword |
| `VH_Dummy` | Training prop | 18x28 | 1.13 x 1.75 | -3.5, 7.4 | 0.4x0.3 | P2 |  | Zone glimpse |
| `VH_Target` | Training prop | 18x24 | 1.13 x 1.5 | -2.6, 8.6 | 0.6x0.2 | P3 |  |  |
| `VH_SandBag` | Training prop | 16x26 | 1 x 1.63 | zone | 0.5x0.3 | P3 |  | Also usable inside Training zone |
| `VH_WeaponRack_Wood` | Training prop | 24x24 | 1.5 x 1.5 | zone | 1.2x0.3 | P3 |  |  |
| `VH_RopeFence` | Fence | 18x12 | 1.13 x 0.75 | zone | edge | P3 |  |  |
| `VH_Tile_Sand` | Ground | 16x16 | 1 x 1 | tiles x -4..-3, y 6..8 | none | P2 |  |  |

## 9. Resource gathering gate

| Sprite | Family | Px | Tiles | Anchor | Collider | Pri | Slot | Note |
|---|---|---|---|---|---|---|---|---|
| `VH_Gate_Resource` | Gate | 28x36 | 1.75 x 2.25 | 1, 4.6 (now 0.9, 5.4) | 2 post boxes | P1 | arch | Teal + pickaxe |
| `VH_OreCart` | Resource prop | 28x20 | 1.75 x 1.25 | 0.9, 7.0 | 1.4x0.4 | P2 |  |  |
| `VH_OreRock` | Resource prop | 22x17 | 1.38 x 1.06 | 1.4, 8.6 | 1.0x0.4 | P2 |  | Also the Resource-zone node look |
| `VH_LogPile` | Resource prop | 26x17 | 1.63 x 1.06 | 0.5, 9.2 | 1.3x0.4 | P3 |  |  |
| `VH_AxeStump` | Resource prop | 18x16 | 1.13 x 1 | zone | 0.8x0.4 | P3 |  |  |
| `VH_Tile_Stone` | Ground | 16x16 | 1 x 1 | tiles x 0..1, y 6..8 | none | P2 |  |  |

## 10. Farm gate

| Sprite | Family | Px | Tiles | Anchor | Collider | Pri | Slot | Note |
|---|---|---|---|---|---|---|---|---|
| `VH_Gate_Farm` | Gate | 28x36 | 1.75 x 2.25 | -1, 4.6 (now -0.9, 5.4) | 2 post boxes | P1 | arch | Gold + wheat |
| `VH_Scarecrow` | Farm prop | 20x32 | 1.25 x 2 | -1.5, 8.6 | 0.3x0.2 | P2 |  |  |
| `VH_HayBale` | Farm prop | 18x14 | 1.13 x 0.88 | -0.5, 8.3 | 0.9x0.4 | P2 |  |  |
| `VH_Wheat` | Farm prop | 14x17 | 0.88 x 1.06 | -0.6, 7.0 | none | P2 |  | Farm plot growth stage art can reuse |
| `VH_Pumpkin` | Farm prop | 13x11 | 0.81 x 0.69 | -1.6, 6.4 | none | P3 |  |  |
| `VH_Trough` | Farm prop | 24x13 | 1.5 x 0.81 | zone | 1.2x0.3 | P3 |  |  |
| `VH_Rake` | Farm prop | 14x24 | 0.88 x 1.5 | zone | none | P3 |  |  |
| `VH_Picket` | Fence | 18x14 | 1.13 x 0.88 | zone | edge | P3 |  |  |
| `VH_FieldGate` | Fence | 22x14 | 1.38 x 0.88 | zone | edge | P3 |  |  |
| `VH_Tile_Tilled` | Ground | 16x16 | 1 x 1 | tiles x -2..-1, y 6..8 | none | P2 |  |  |

## Locked boss gate (bonus)

| Sprite | Family | Px | Tiles | Anchor | Collider | Pri | Slot | Note |
|---|---|---|---|---|---|---|---|---|
| `VH_Gate_Locked` | Gate | 28x36 | 1.75 x 2.25 | 3, 4.6 (now 2.7, 5.4) | 2 post boxes + bar | P2 | arch | Swap to an open purple arch on unlock |
| `VH_Crystal` | Resource prop | 16x18 | 1 x 1.13 | 2.6, 7.4 / 3.5, 8.4 | 0.5x0.3 | P3 |  |  |
| `VH_Tile_DarkGround` | Ground | 16x16 | 1 x 1 | tiles x 2..3, y 6..8 | none | P3 |  |  |

## Shared across the hub

| Sprite | Family | Px | Tiles | Anchor | Collider | Pri | Slot | Note |
|---|---|---|---|---|---|---|---|---|
| `VH_Banner_Village` | Banner | 14x30 | 0.88 x 1.88 | any | pole | P3 |  |  |
| `VH_Bush` | Hub prop | 22x16 | 1.38 x 1 | fence edges | none | P2 |  | Matches Environment/Bush palette |
| `VH_Tile_PathEdge` | Ground | 16x16 | 1 x 1 | auto | none | P2 | dirt | Use existing DirtM/DirtJoin autotile; only add a 1px D0 rim |
| `VH_Tile_Flowers` | Ground | 16x16 | 1 x 1 | decor | none | P3 | grass[] | Overlay variant of GrassSoft |

## Totals

67 sprites: 17 P1, 25 P2, 25 P3. 9 of them are 16x16 ground tiles.
