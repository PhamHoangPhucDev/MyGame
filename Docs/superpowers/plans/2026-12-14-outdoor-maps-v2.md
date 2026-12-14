# Outdoor Maps v2 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Turn Tropical, Frozen, Volcanic, Aquatic and Sky into 200×140-tile maps, each with its own ground tiles, decor and layout, 12–15 open mob grounds and rich decoration. Camp stays byte-identical.

**Architecture:**
- **Engine:** extend `CampMap` with optional layout keys: `cliff`, `border`, `zones`, `flats`, vertical `bridges`. Add new cell kinds (Sand, Shallow, Deep, Lava, Ice, Void). Merged box colliders block Deep/Lava/Void. A layout file that leaves out every new key renders exactly as today.
- **Per region:** a pixel-art generator (C#, run with `unity command script run`) and a layout script (Node) produce the art kit and `<Region>_Layout.txt`.
- **Order:** Tropical first, with an approval stop before the full art set. The other four maps follow the same recipe.

**Tech Stack:**
- Unity 6000.3.26f1, URP 2D, PPU 16. C# in `Assets/Scripts/Level/CampMap.cs`.
- EditMode checks run through `unity command script run`.
- Node for the layout scripts.
- Pixel art drawn in C# generators, following the pattern of `Docs/WorldArt/Frozen/tools/FrozenArt.cs`.

**Spec:** `Docs/superpowers/specs/2026-12-14-outdoor-maps-v2-design.md`

## Global Constraints

- **Map size:** each v2 map is `"size": [3200, 2240]` (200×140 cells of 16 px). The ground texture must stay ≤ 4096 px per side.
- **Camp is unchanged.** `Fingerprint.Camp` must still report `hash=d5654bbcc5df52f9 children=2571`. Every new behaviour hangs on a layout key that `Camp_Layout.txt` does not have.
- **Content per map:**
  - ≥ 50% of cells walkable.
  - 12–15 mob grounds, each with 4–6 mobs from the existing roster.
  - Keep each region's current mob level band, rising from the portal inwards.
  - The boss sits in its own arena, farthest from the portal.
- **Exploration content:** keep 10 secrets + 10 chests per map, with the same ids (`trop_`, `frost_`, `volc_`, `aqua_`, `sky_` + `s01..s10` / `c01..c10`). Keep the boss and the boss gear id unchanged.
- **Secrets on maps without a cliff:** maps with `"cliff": false` cannot hold `falls` secrets. Those two secrets become `bush`, `crack` or `canopy`, with the same ids.
- **Limits per map:** ≤ 3500 GameObjects under the map root; editor bake ≤ 2000 ms (`MapStats.ms`).
- **Own art per region:** every manifest row of a v2 map starts with `<Region>/`. No `Shared/` rows and no other region's files.
- **Scope limits:**
  - No new monsters.
  - No Tilemap, no scene or prefab saves.
  - No package, Unity, input or 16:9 changes.
  - Never delete a `.meta` or GUID.
- **Art approval:** show **one** candidate image per region and wait for the owner's approval before drawing the full set.
- **Commit and save rules:**
  - Commit only paths this plan creates or changes: `git add -- $P && git commit -- $P`.
  - Keep the 12 staged PetBoard files staged.
  - `Assets/Scripts/World/AreaChart.cs` is the owner's uncommitted file: do not edit it unless a task says so, and never commit it.
  - Back up and restore PlayerPrefs only inside Unity: after every Play Mode session, run `Prefs.Restore` and expect `restored 200`, then `Verify.Run` and expect `same=200 diff=0`. Both helpers are in `.superpowers/sdd/2026-12-12-tropical-field/`.
- **Reports:** answer and report in Vietnamese, and mark every check PASS, FAIL or NOT TESTED truthfully.

## Review Focus

1. **Hero walks off the map edge** on a no-cliff map: an invisible wall should stop them. Pinned by Task 1, `BorderBoxes`.
2. **A path drawn across lava or deep water** must stay blocked unless a bridge covers it. Pinned by Task 1, `PathDoesNotCrossBlockers`.
3. **A layout `flats` entry spawning a GameObject** through the `"sprite"` item regex would blow the object budget. Pinned by Task 2, `FlatsAreBakedNotSpawned`.
4. **A secret, chest, mob or the portal placed on a blocked cell** would be unreachable. Pinned by Task 3, `MapContract` → `NothingOnBlocked`.
5. **An old save with found secrets** must still show the same secrets as found, because the ids are unchanged. Pinned by Task 3, `MapContract` → `SameIds`.

---

### Task 1: Engine — no-cliff maps, new cell kinds, zones, blockers, border

**Files:**
- Modify: `Assets/Scripts/Level/CampMap.cs`. Affected areas:
  - `enum Kind` (line 23).
  - `Show` (line 64).
  - `Build`, `Parse`, `BakeGround`.
  - `PlaceExtras`: the waterfall and vine loops.
  - `ReadBridges`.
- Create: `Assets/Editor/OutdoorMapsV2Tests.cs`.

**Interfaces:**
- Produces, in `CampMap`:
  - `public struct MapStats { public int nx, ny, objects, flats, missing; public long ms; public string[] kinds; public bool[] blocked; public List<Rect> blockers; public float open; }`
    - `kinds[i]` is the kind name of cell `i`, with row 0 at the top.
    - `blocked` comes from `MinimapCells`.
    - `blockers` are the world-space rects of the blocking colliders.
    - `objects` counts every descendant transform of the map root.
    - `open` is the fraction of unblocked cells.
  - `public static bool BakeStats(string mapId, string layoutJson, out MapStats stats)`
    - `layoutJson == null` means read the map's own layout file.
    - Returns false while a map is live, like `BakeMinimap`.
    - Builds off screen with `Build(false)`, fills `stats`, then destroys the map with `ClearOwned(true)`.
  - `enum Kind` gains, appended after `Cliff` so old byte values keep their meaning: `Sand, Shallow, Deep, Lava, Ice, Void`. Kind names are the enum names.
- **Layout keys.** Each one is read with a fresh `new Js(json)`, because the existing `Seek` chain is order-dependent:
  - `"cliff": false`: `_rim[x] = _base[x] = 0`. No Plateau or Cliff cells, no `Cliff_Face` stamp, no waterfall, no vines, and no `EdgeCollider2D` in `Show`. Missing or `true` behaves as today.
  - `"border": true`: four `BoxCollider2D`s, 1 cell thick, just outside the map rect, on the `Blockers` child.
  - `"zones": [ {"kind":"sand","ell":[x,y,rx,ry]} | {"kind":"deep","poly":[[x,y],...]} | {"kind":"shallow","path":[[x,y],...],"w":48} ]`
    - Pixel units.
    - Applied after the noise base, in list order. A cell takes the zone kind when its centre is inside the shape.
    - Kind strings are the lower-case enum names; an unknown kind is ignored.
  - **Paths and clears over zones:** after the zones, dirt from paths and clears is applied again, but only on cells whose kind is Grass, Dark, Forest, Sand, Ice or Shallow. Deep, Lava and Void stay blocked unless a bridge covers them.
  - `"bridges"` entries with `"hor": false` also spawn: `Bridge_Deck_V` every 16 px down the bridge rect, `x = (x0 + x1) / 2`.
- **Blockers:**
  - One child GameObject named `Blockers` holds one `BoxCollider2D` per horizontal run of blocked cells in each row.
  - Blocked kinds are Deep, Lava and Void.
  - Cells inside a bridge rect are not blocked.
  - The child exists only when at least one blocked cell exists or `border` is true. Camp gets none.
- **`AreaChart.cs` stays untouched.** The spec's line about the 100×70 fallback in `UseOutdoorField` needs no change: that fallback runs only when no map is live, and a live map always takes the `PaintOutdoor(nx, ny)` path. Record this as `Ruling:` in the ledger.
- **Minimap:** `MinimapCells` handles the new kinds:
  - Colour: `Mean("Fill_<Kind>", fallback)`.
  - Blocked: Water, Cliff, Plateau, Deep, Lava and Void.

- [ ] **Step 1: Write the failing tests** in `OutdoorMapsV2Tests` (namespace `GameplayPrototype`, `public static string Run()`; each check throws `"OutdoorMapsV2Tests <name>"`):

```csharp
// layouts are 20×14 cells
const string Bare = "{\"size\":[320,224],\"cliff\":false}";
CampUnchanged();              // Fingerprint.Camp logic via reflection (copy .superpowers/.../Fingerprint.cs): hash d5654bbcc5df52f9, children 2571
NoCliffWhenOff();             // BakeStats("Volcanic", Bare): no "Plateau"/"Cliff" in kinds; no child named "Waterfall"/"Vine_*"
ZonesPaint();                 // + zones lava ell [160,112,40,30], deep poly [[0,0],[64,0],[64,64],[0,64]], shallow path [[0,200],[320,200]] w 32
                              //   kinds[cell(10,7)]=="Lava"; kinds[cell(1,1)]=="Deep"; kinds[cell(5,12)]=="Shallow"
PathDoesNotCrossBlockers();   // lava ell + path [[0,112],[320,112]] w 32: cell(10,7)=="Lava", cell(2,7)=="Dirt"
BlockersCoverBlockedCells();  // every Lava/Deep/Void cell centre (cx+0.5, -cy-0.5) inside some stats.blockers rect; no rect contains a Grass/Dirt cell centre
BridgeOpensBlocker();         // lava ell + bridge {x0:120,x1:200,y0:104,y1:120,hor:true}: cell(10,7) centre in no blocker rect
BorderBoxes();                // Bare + "border":true: 4 rects, union covers the strip just outside each edge
MinimapKnowsNewKinds();       // lava cell blocked[], sand cell !blocked[]
```
Cell helper: `int Cell(int cx, int cy) => cy * 20 + cx`.

- [ ] **Step 2: Run them and watch them fail.**

  Run:
  ```
  unity command script recompile
  ```
  Then poll `recompile_status` until it reports `completed`.

  Expected: compile error `'CampMap' does not contain a definition for 'BakeStats'`.

- [ ] **Step 3: Implement** the interfaces above in `CampMap.cs`.
  - **Zone hit test:**
    - `ell`: reuse `EllipseDist`.
    - `path`: reuse `Poly(x, y, pts) <= w / 2`.
    - `poly`: even-odd point-in-polygon.
  - **Blocker rects:** in world units, `x = cx`, `y = -(cy + 1)`, `w = run length`, `h = 1`. Box offsets are relative to the `Blockers` child at the origin.

- [ ] **Step 4: Run the tests and the old suites.**

  Run each with `unity command script run --file .superpowers/sdd/outdoor-v2/T.cs --entry T.<Name> --timeout 300`:
  - `T.V2` → `OutdoorMapsV2Tests.Run()`
  - `T.Trop` → `TropicalFieldTests.Run()`
  - `T.Frozen` → `FrozenFieldTests.Run()`
  - `T.Last` → `LastRegionsTests.Run()`

  `T.cs` is a scratch file that wraps each `Run()`.

  Expected: all four return `PASS`.

- [ ] **Step 5: Commit** `CampMap.cs` and `OutdoorMapsV2Tests.cs` with the message "Let outdoor layouts drop the cliff and paint blocking zones."

### Task 2: Engine — baked flats and transitions for the new kinds

**Files:**
- Modify: `Assets/Scripts/Level/CampMap.cs`: `Parse`, `BakeGround`, `StampDual`.
- Test: `Assets/Editor/OutdoorMapsV2Tests.cs`.

**Interfaces:**
- Consumes: `BakeStats` and `MapStats` from Task 1.
- Produces:
  - **Layout key `"flats": [{"flat":"Shell_0","x":812,"y":640}]`.**
    - The key is `flat`, never `sprite`, so the items regex at `CampMap.cs:414` cannot match it.
    - Each entry is stamped into `_buf` after `ScatterDecals`, with pivot taken from the art manifest.
    - No GameObject. `MapStats.flats` counts the stamped entries; a missing sprite adds to `missing`.
  - **`StampDual`:** for each new kind K present in the 2×2 corner set, stamp `Dual_GrassTo<K>_Overlay` when that art exists.
    - Order: Sand, Ice, Shallow, Deep, Lava, Void.
    - The mask is computed like `water`.
    - Base fills come from `Fill_<K>`.
  - **Art manifest contract for later tasks:** `Fill_<K>.png` is 64×16 (4 variants of 16×16). `Dual_GrassTo<K>_Overlay.png` is 64×64 in the same 16-tile dual-grid order as `Dual_GrassToWater_Overlay`.

- [ ] **Step 1: Add the failing test** `FlatsAreBakedNotSpawned`.
  - Build `Bare` with and without `"flats":[{"flat":"Rock_Rubble","x":160,"y":112}]`, with mapId `"Volcanic"`, whose kit has `Props/Rock_Rubble`.
  - Assert `objects` is equal for both, and `flats == 1`.
  - New-kind transitions get no separate test: Task 5's `missing == 0` and `OwnArt` prove each map's fills and overlays load.

- [ ] **Step 2: Run and watch them fail.** Run `T.V2`. Expected: FAIL `OutdoorMapsV2Tests FlatsAreBakedNotSpawned` (flats = 0).

- [ ] **Step 3: Implement** `flats` parsing (a regex on `"flat"`) and stamping, plus the `StampDual` loop.

- [ ] **Step 4: Run `T.V2`, `T.Trop`, `T.Frozen` and `T.Last`.** Expected: all `PASS`, and `CampUnchanged` still passes.

- [ ] **Step 5: Commit** with the message "Bake flat decor into the outdoor ground and blend the new kinds."

### Task 3: Tropical layout v2 and the per-map contract

**Files:**
- Create: `Docs/WorldArt/OutdoorV2/tools/layout_lib.mjs`.
- Create: `Docs/WorldArt/OutdoorV2/tools/tropical.mjs`.
- Overwrite: `Assets/Resources/World/OutdoorMaps/Tropical_Layout.txt`.
- Modify: `Assets/Editor/OutdoorMapsV2Tests.cs`.

**Interfaces:**
- Consumes: layout keys from Tasks 1 and 2.
- Produces `layout_lib.mjs` exports, reused by Tasks 6–9:
  - `hash(x, y, seed)`.
  - `scatter({ cells, density(x, y), sprites, seed })` → `{ items, flats }`. Trees and big rocks go to `items`; small decor goes to `flats`.
  - `grounds(list)` → `mobs`. `list` entries are `[homeX, homeY, [[mob, lv], ...]]`; mobs are placed on a ring of radius 60–90 px around home, with `radius` 160.
  - `validate(layout)`: throws if anything violates the contract below.
  - `write(region, layout)`: writes `Assets/Resources/World/OutdoorMaps/<Region>_Layout.txt`, deterministic, ending with `"notes": "Generated by Docs/WorldArt/OutdoorV2/tools/<file>"`.
- Produces `OutdoorMapsV2Tests.MapContract(string mapId, string prefix)`, which asserts:
  - **Size:** `nx == 200 && ny == 140`.
  - **Open ground:** `open >= 0.5f`.
  - **Grounds:** count the distinct non-boss `"home"` values in the layout text: 12–15 of them. Each home has ≥ 4 mobs, and any two homes are ≥ 240 px apart.
  - **`NothingOnBlocked`:** no secret, chest, mob or portal sits on a cell with `blocked[cell] == true`.
  - **`SameIds`:** the secret ids are exactly `prefix + "s01".."s10"` and the chest ids `prefix + "c01".."c10"`, each secret pointing at its own chest.
  - **Boss:** `ExploreLayout.Parse(text).boss` mob and gear are equal to the values the old layout had. Hard-code them per map in the test, read from the old layout before overwriting it.
  - **`BossFarthest`:** the distance from the boss to the portal is greater than the distance from every ground home to the portal.
  - **`LevelsRise`:** the mob level at the home nearest the portal is ≤ the mob level at the home farthest from it.
  - **Limits:** `objects <= 3500 && ms <= 2000 && missing == 0`.
  - **`OwnArt`:** every non-header manifest row starts with `<mapId>/`.
  - **`NotAClone`:** for every other map already in `Done`, the share of cells with the same kind name at the same index is < 0.6.
- `Run()` keeps `static readonly string[] Done = { "Tropical" };`. Each later map task appends its id.

**Tropical shape (from the spec):**
- Cliff on the north (`"cliff": true`) with the waterfall feeding a river.
- The river delta splits south-east into `shallow` arms with `deep` channels.
- Sea along the south and east edges: a `deep` band with a `sand` beach strip.
- Palm groves; a ruined stone temple; a fishing hut.
- Boss arena at the north-east.
- The portal is at the south, on the beach road.
- Keep the two `falls` secrets at the waterfall.

- [ ] **Step 1: Add the failing test.** Call `MapContract("Tropical", "trop_")` from `Run()`. Before overwriting, record the old Tropical boss mob and gear from `git show HEAD:Assets/Resources/World/OutdoorMaps/Tropical_Layout.txt`.
- [ ] **Step 2: Run `T.V2`.** Expected: FAIL `MapContract size Tropical`.
- [ ] **Step 3: Write `layout_lib.mjs` and `tropical.mjs`, then run `node Docs/WorldArt/OutdoorV2/tools/tropical.mjs`.**
  - Use the art names that Task 5 will draw. Until then, the bake reports them as `missing`. That is expected in this task.
  - Assert everything in `MapContract` except `missing == 0` and `OwnArt`, and record that as a `Ruling:` until Task 5.
- [ ] **Step 4: Run `T.V2`, `T.Trop`, `T.Frozen` and `T.Last`.** Expected: `PASS`. `TropicalFieldTests` must still pass; it parses a fixed inline JSON, not the asset.
- [ ] **Step 5: Commit** the two `.mjs` files, the layout and the test with the message "Lay out Tropical Field v2 at 200×140."

### Task 4: Tropical candidate image — STOP for approval

**Files:**
- Create: `Docs/WorldArt/Tropical/tools/TropicalKitV2.cs`: the generator, following the `FrozenArt.cs` drawing helpers and palette discipline.
- Create: `Docs/WorldArt/Tropical/v2_candidate.png`.

**Interfaces:**
- `TropicalKitV2.Candidate()` writes one PNG:
  - **Left half:** 4× scaled swatches of `Fill_Grass`, `Fill_Sand`, `Fill_Shallow`, `Fill_Deep` and `Fill_Dirt`, plus the `Dual_GrassToSand_Overlay` and `Dual_GrassToShallow_Overlay` sheets.
  - Two trees (palm and broadleaf), three small flats, and the temple landmark.
  - **Right half:** a 640×360 crop of the baked Tropical v2 ground at the portal, rendered through `CampMap.Shot`, using these candidate tiles.

- [ ] **Step 1: Run** `unity command script run --file Docs/WorldArt/Tropical/tools/TropicalKitV2.cs --entry TropicalKitV2.Candidate --timeout 300`. Expected: the PNG exists.
- [ ] **Step 2: Send it** with SendUserFile and a one-line caption. **Stop. Do not start Task 5 until the owner approves.** Record the approval or the requested changes in the ledger; on changes, redo Step 1.

### Task 5: Tropical full kit, import, play test

**Files:**
- Modify: `Docs/WorldArt/Tropical/tools/TropicalKitV2.cs`, adding the entry `TropicalKitV2.Kit()`.
- Create or replace: `Assets/Resources/World/OutdoorMaps/Tropical/{Ground,Props,Trees,Landmarks}/*.png`. Keep the existing `.meta` for any file name that already exists; let Unity create `.meta` for new ones.
- Overwrite: `Assets/Resources/World/OutdoorMaps/Tropical_ArtKit_Manifest.txt`. Every row starts with `Tropical/`, and `Shared/` rows become Tropical-drawn files of the same name.
- Modify: `Assets/Editor/OutdoorMapsV2Tests.cs`, to remove the Task 3 rulings.

**Interfaces:**
- **What `Kit()` draws:**
  - Every name the Tropical layout references.
  - Every name `CampMap` asks for: `Fill_*` for all kinds present, `Dual_*` overlays, `Cliff_Face`, `Waterfall`, `Waterfall_Foam`, `Vine_0..3`, `Portal_Frame`, `Portal_Swirl`, `Signpost`, `Tree_Shadow`, `Px_White`, `TallGrass`, `Decals`, `Chest_Closed`, `Chest_Open`, `Bridge_Deck_H`, `Bridge_Deck_V`, `Bridge_Rail_H`.
  - The secret covers used by `ExploreSecret`: check `ExploreRegions.Res` for the names.
- `Kit()` sets the importer like `TropicalArt.cs:432`: readable, point filter, no compression, PPU 16.

- [ ] **Step 1: Make the test strict:** `missing == 0` and `OwnArt`. Run `T.V2`. Expected: FAIL on `missing` or `OwnArt`.
- [ ] **Step 2: Run** `TropicalKitV2.Kit` through `script run`, then `unity command script recompile`, or wait for the import.
- [ ] **Step 3: Run `T.V2`, `T.Trop`, `T.Frozen` and `T.Last`.** Expected: all `PASS`, and `CampUnchanged` passes.
- [ ] **Step 4: Play Mode check.**
  - Enter Tropical through `WorldNavigator.EnterOutdoorMap("Tropical", WorldZone.Field, "zone_field_tropical", "Tropical Field")`, by reflection, with no save changes.
  - Walk to three grounds and kill one mob.
  - Reveal one secret.
  - Teleport near the boss and check its bar.
  - Capture 4 shots into `Docs/WorldArt/Tropical/shots/v2_*.png`: portal, grounds, temple, boss.
  - Expect `console get --level error` to show no game error.
  - Stop Play Mode, then run `Prefs.Restore` → `restored 200` and `Verify.Run` → `same=200 diff=0`.
  - Record the `CampMap … ms=` log line.
- [ ] **Step 5: Commit** the generator, the art with its `.meta` files, the manifest, the shots and the test with the message "Draw Tropical Field v2 with its own ground and decor." Send the shots to the owner and wait for the "duyệt" before Task 6.

### Tasks 6–9: Frozen, Volcanic, Aquatic, Sky

Each map repeats Tasks 3 → 4 (stop for approval) → 5 with its own files:
- `Docs/WorldArt/OutdoorV2/tools/<region>.mjs`.
- `Docs/WorldArt/<Region>/tools/<Region>KitV2.cs`. Frozen lives in `Docs/WorldArt/Frozen/tools/`; Volcanic, Aquatic and Sky in `Docs/WorldArt/Regions/<Region>/tools/`.
- Append the map to `Done`, and add `MapContract("<Region>", "<prefix>")`.

| Task | Map | prefix | cliff | Shape (from the spec) | `falls` secrets |
|---|---|---|---|---|---|
| 6 | Frozen | `frost_` | true (ice cliff north) | Big walkable `ice` lake in the middle; snowfields; ice-cliff edges; abandoned camp, ice pillars, mammoth bones | kept |
| 7 | Volcanic | `volc_` | false, `border` true | `lava` rivers crossing west–east with stone bridges (H and V); ash plains; obsidian spikes; old forge; caldera boss arena | → `crack` |
| 8 | Aquatic | `aqua_` | false, `border` true | Sand islands in `deep` sea, joined by `shallow` fords and wooden bridges; coral reefs; shipwreck; lighthouse | → `bush` |
| 9 | Sky | `sky_` | false, `border` true | Floating islands in `void`, joined by cloud and rope bridges; ruined wind shrine; cloud pillars; windmill | → `canopy` |

Each task's tests:
- `MapContract` for the new map, including `NotAClone` against every earlier map.
- The full suite: `T.V2`, `T.Trop`, `T.Frozen`, `T.Last`.

Update `LastRegionsTests` and `FrozenFieldTests` where a check pins the old layout:
- Already known: `LastRegionsTests.MinimapsDrawTerrain` asserts `nx == 100 && ny == 70` and "water below the cliff" for each map.
- Change it to `nx == 200 && ny == 140`, and look for the first blocked cell below row 20 of any blocked kind.
- Record each changed assertion as `Ruling:`.

### Task 10: Mob load check (conditional)

**Files:**
- Possibly modify: `Assets/Scripts/Level/CampMap.cs` (`Update`, `SpawnFoes`).

- [ ] **Step 1: Measure.**
  - In Play Mode, sample the mean `Time.unscaledDeltaTime` over 300 frames, standing at the portal of Camp, then of each v2 map, with all mobs spawned.
  - Use a scratch `script run` coroutine that awaits `Wait.Until`.
  - Write the numbers to the ledger.
- [ ] **Step 2:** if every v2 map is within 1.5× Camp's mean and under 16.7 ms, write `Task 10: Ruling: no sleep needed — <numbers>` and skip to Task 11.
- [ ] **Step 3:** otherwise apply the mob sleep:
  - **Test first:** add `FarMobsSleep` to `OutdoorMapsV2Tests` (Play Mode check through `script run`). A mob more than 40 units from the hero has its `EnemyController` disabled; within 40 units, enabled.
  - **Implement in `CampMap.Update`:** run the check every 0.5 s, only for maps with `"border": true` or `"cliff": false`.
  - Measure again; Step 2's numbers must now pass.
  - **Commit** with the message "Sleep far mobs on the big outdoor maps."

### Task 11: Reports and wrap-up

**Files:**
- Modify: `Docs/WorldArt/Regions/LAST_THREE_REGIONS_REPORT.md`; add a section "Outdoor maps v2".
- Create: `Docs/WorldArt/OutdoorV2/OUTDOOR_MAPS_V2_REPORT.md`, at most 40 lines. Per map: size, open %, grounds, objects, bake ms, shots. Then tests with PASS/FAIL, what was not tested, and the risks.

- [ ] **Step 1: Run the full suite one last time.** Then do the Camp Play Mode smoke test: enter Camp, check that the minimap and mobs appear, stop Play Mode, and restore the prefs.
- [ ] **Step 2: Self-review the whole branch.** CLAUDE.md forbids subagents unless the owner asks, so the review is done in this session. Write `Final review: self-review (no subagent tool)` to the ledger.
- [ ] **Step 3: Commit** the reports. Do not push.
