# Map & Travel (việc 1/5) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** NPC Map dịch chuyển miễn phí tới cổng 6 map, chạy bộ ra cổng về cạnh NPC Map, minimap/bản đồ vùng hiện bãi train (đầu quái + chú thích, bấm là tự chạy), bản đồ thế giới mới chỉ để xem.

**Architecture:** Dữ liệu bãi đọc từ layout map (`MapGrounds`). Tìm đường A* trên lưới ô 1×1 của map đang mở (`AutoWalk`), lái hero qua `PlayerMovement.SetExternalInput`. UI mới nằm trong file mới (`TravelDialog`, `WorldAtlasPanel`, `MapHeads`); file chủ dự án đang sửa dở chỉ nhận các móc một dòng.

**Tech Stack:** Unity 6000.3.26f1, C#, uGUI, Input System 1.20; test chạy bằng `unity command script run`.

**Spec:** `Docs/superpowers/specs/2026-12-14-map-travel-design.md`

## Global Constraints

- Ngang 16:9; không đổi package/Unity/input/render; không lưu scene/prefab; không xóa .meta/GUID; Hero R2C khóa.
- File chủ dự án đang sửa dở hoặc chưa commit: `MiniMapHud.cs`, `AreaMapPanel.cs`, `AreaChart.cs`, `WorldMapPanel.cs`, `WorldNavigator.cs`, `WorldServices.cs`, `PlayerMovement.cs`, `UiStyleCatalog.asset`. Ruling: chỉ thêm móc ngắn vào các file này, **không commit chúng**; commit chỉ file mới của tôi + `CampMap.cs` + test, bằng `git commit -- <paths>`. Báo cuối việc danh sách móc để chủ dự án tự commit. Giữ nguyên 12 file PetBoard đang staged.
- Không sửa `PlayerMovement.cs`, `EnemyController.cs`, `PlayerCombat*.cs`.
- Art mới để trong `Assets/Resources/UI/MapTravel/` và nạp bằng `Resources.Load<Sprite>` (không đụng catalog). Mỗi loại art gửi **1 bản mẫu** chờ duyệt trước khi làm hết.
- Hero không bao giờ đứng trên dung nham / nước sâu / hố trời; tự chạy chỉ đi ô không bị chặn.
- Giữ cơ chế ngủ/ẩn quái trên map lớn.
- Chữ trên UI: tiếng Việt, in hoa kiểu VT323 như kit; khoảng cấp dùng gạch nối ASCII: `Lv 5-8`.
- Trước Play Mode: recompile tới `up_to_date`. Sau mỗi lần Play: `Prefs.Restore` in "restored 207", `Verify.Run` in "same=200 diff=0" (trong `.superpowers/sdd/2026-12-12-tropical-field/`).
- Test cũ phải xanh: `bash .superpowers/sdd/2026-12-14-outdoor-maps-v2/all.sh` → "V2 PASS | Trop PASS | Frozen PASS | Last PASS"; và `AreaMapRulesTests` của chủ dự án.

## Review Focus

1. Tự chạy khi hero chết, hoặc khi đổi map giữa đường (ra cổng, dịch chuyển) → phải dừng và trả input (`ClearExternalInput`), không để hero bị "kẹt" input. Test: Task 4 `WalkStopsOnDeathAndMapChange`.
2. Đang tự chạy mà người chơi dùng nút cảm ứng / phím → người chơi thắng ngay. Test: Task 4 `WalkYieldsToPlayer`.
3. Mở bản đồ thế giới khi đang đứng trong một map (BakeMinimap bị từ chối khi có map live) → hình thu nhỏ vẫn hiện. Test: Task 8 `AtlasThumbsLoadWhileLive`.
4. Bấm map khóa nhiều lần / save chưa mở gì → không dịch chuyển, chỉ lời NPC. Test: Task 6 `LockedStaysPut`.
5. Mục tiêu bãi nằm trên ô bị chặn, hoặc không có đường → đi tới ô mở gần nhất / báo "KHÔNG CÓ ĐƯỜNG", không đứng im lặng. Test: Task 4 `PathToBlockedTargetUsesNearestOpen`, `NoPathReturnsNull`.

## Files

- Create `Assets/Scripts/Level/MapGrounds.cs` — bãi train từ layout (thuần dữ liệu).
- Create `Assets/Scripts/UI/MapHeads.cs` — nạp icon đầu quái theo tên quái.
- Create `Assets/Scripts/World/AutoWalk.cs` — A* thuần + lái hero.
- Create `Assets/Scripts/UI/TravelDialog.cs` — khung thoại NPC Map.
- Create `Assets/Scripts/UI/WorldAtlasPanel.cs` — bản đồ thế giới mới.
- Create `Assets/Editor/MapTravelTests.cs` — `Run()` (EditMode) + các hàm Play.
- Create `Assets/Editor/MapTravelBake.cs` — bake 6 ảnh thu nhỏ vào Resources.
- Modify `Assets/Scripts/Level/CampMap.cs` — `CellToWorld/WorldToCell`, `CampGate` về cạnh NPC Map.
- Hook (không commit): `MiniMapHud.cs` (ghim bãi), `AreaMapPanel.cs` (chú thích + mở atlas), `WorldServices.cs` (service "map" → TravelDialog), `WorldNavigator.cs` (phím E không còn Travel).
- Workspace test: `.superpowers/sdd/2026-12-14-map-travel/T.cs` (`T.Edit()`, `T.Play_<name>()`), `all.sh` in "Travel PASS".

---

### Task 1: Bãi train từ layout

**Files:** Create `Assets/Scripts/Level/MapGrounds.cs`; Modify `CampMap.cs` (2 hàm tĩnh); Create `Assets/Editor/MapTravelTests.cs`, workspace `T.cs`, `all.sh`.

**Interfaces — Produces:**
- `public struct MapGround { public Vector2 world; public string mob; public int minLv, maxLv, count; }`
- `public static class MapGrounds { public static List<MapGround> For(string mapId); public static string Label(MapGround g); }` — `For` đọc `OutdoorMaps.Find(mapId).layoutRes`, nhóm quái không phải boss theo `home` (regex giống `OutdoorMapsV2Tests` dòng ~74, có thêm nhóm tên mob); `mob` = tên quái có lv cao nhất của bãi (hòa thì lấy tên xuất hiện trước); `world` = `CampMap.PxToWorld(home)`. Map không có layout → danh sách rỗng. Kết quả cache theo mapId.
- `Label(g)` = `"{mob} Lv {minLv}-{maxLv}"`, hoặc `"{mob} Lv {minLv}"` khi bằng nhau.
- `CampMap.PxToWorld(Vector2 px) => new Vector2(px.x / Ppu, -px.y / Ppu)` (khớp `SpawnFoes`).
- `CampMap.CellToWorld(int cx, int cy)` = tâm ô (ô 16 px = 1 đơn vị): `(cx + 0.5f, -(cy + 0.5f))`; `CampMap.WorldToCell(Vector2 w, out int cx, out int cy)` ngược lại, trả false khi ngoài `NX×NY` của map live.

- [ ] **Step 1: Test** `GroundsPerMap()` trong `MapTravelTests`: với mỗi map `Tropical, Frozen, Volcanic, Aquatic, Sky`: `For(map).Count` trong 12..15; mỗi bãi `count` 4..6, `minLv <= maxLv`, `mob` không rỗng và không phải boss của map; `Label` khớp regex `^.+ Lv \d+(-\d+)?$`. `For("Nope").Count == 0`. Thêm `CellRoundTrip()`: `WorldToCell(CellToWorld(7,9))` cho (7,9) (dùng một map live trong Play test ở Task 4; EditMode chỉ thử `PxToWorld(new(32,48)) == (2,-3)`).
- [ ] **Step 2:** Chạy `unity command script run --file .superpowers/sdd/2026-12-14-map-travel/T.cs --entry T.Edit` → FAIL (thiếu `MapGrounds`).
- [ ] **Step 3:** Viết `MapGrounds` và 3 hàm `CampMap`.
- [ ] **Step 4:** Chạy lại → "PASS". Chạy `all.sh` cũ → PASS.
- [ ] **Step 5:** Commit `MapGrounds.cs(.meta)`, `CampMap.cs`, `MapTravelTests.cs(.meta)`.

### Task 2: Icon đầu quái (art, có cổng duyệt)

**Files:** Create `Assets/Resources/UI/MapTravel/Heads/Head_<Mob>.png` (9 con: Goblin, Goblin Archer, Gobrider, Elite Gobrider, Warlord, Satyr, Dryad, Dryad Rider, Pixie; tên file bỏ dấu cách, vd `Head_GoblinArcher.png`), `Head_Unknown.png`; Create `Assets/Scripts/UI/MapHeads.cs`; script vẽ trong `Docs/WorldArt/MapTravel/tools/`.

**Interfaces — Produces:** `public static class MapHeads { public static Sprite Get(string mob); }` — trả đầu của quái, quái lạ → `Head_Unknown`; không bao giờ null khi file Unknown có mặt.

- [ ] **Step 1:** Vẽ **chỉ Goblin**: 12×12 px, viền tối 1 px `#141018`, nhìn thẳng, màu lấy từ sprite R2C Monsters của Goblin, nền trong suốt, không khử răng cưa. Gửi bản phóng ×8 cho chủ dự án. **Dừng chờ duyệt.**
- [ ] **Step 2:** Sau khi duyệt: vẽ 8 con còn lại + Unknown cùng quy cách. Import: Point filter, không nén, PPU 16.
- [ ] **Step 3: Test** `HeadsExist()`: mỗi tên quái non-boss gặp trong `MapGrounds.For` của 6 map (thêm "Camp") có `MapHeads.Get(mob) != null` và tên sprite không phải `Head_Unknown`; `Get("Xyz")` → `Head_Unknown`. Chạy → FAIL trước khi có `MapHeads`, PASS sau.
- [ ] **Step 4:** Commit PNG + meta + `MapHeads.cs` + tool vẽ.

### Task 3: Ghim bãi trên minimap

**Files:** Hook `MiniMapHud.cs` (`Collect` + một hàm đếm cho test).

**Interfaces:** Consumes `MapGrounds.For(CampMap.LiveId)`, `MapHeads.Get`. Produces `public static int MiniMapHud.CountPins(string label)` (số ghim có `label` đó ở lần `Collect` gần nhất).

- [ ] **Step 1: Play test** `MinimapShowsGrounds()`: vào Tropical (gọi riêng tư `EnterOutdoorMap` bằng reflection như `Wake.cs`), chờ 2 frame, `CountPins("Ground") == MapGrounds.For("Tropical").Count`. Chạy → FAIL (0).
- [ ] **Step 2:** Trong `Collect`, khi `CampMap.IsOn`: thêm mỗi bãi một `Pin { world, label="Ground", order=4, edge=true }`; ghim cần sprite động nên thêm trường `Sprite icon` vào `Pin` (ưu tiên icon, nếu null mới `UiKit.Get(sprite)`); đầu quái = `MapHeads.Get(g.mob)`. Kích thước đầu 12×12 UI px.
- [ ] **Step 3:** Chạy → PASS; ảnh chụp minimap ở Tropical để soát mắt. Restore Prefs + Verify.
- [ ] **Step 4:** Không commit (file của chủ dự án); ghi vào ledger "hook MiniMapHud".

### Task 4: Tự chạy (A* + lái hero)

**Files:** Create `Assets/Scripts/World/AutoWalk.cs`.

**Interfaces — Produces:**
- `public static List<Vector2Int> AutoWalk.FindPath(bool[] blocked, int nx, int ny, Vector2Int from, Vector2Int to)` — 8 hướng, **không cắt góc** (đi chéo chỉ khi cả hai ô cạnh mở), chi phí 1 / 1.414, heuristic octile; `to` bị chặn → thay bằng ô mở gần nhất (BFS); không đường → `null`. `blocked` theo hàng từ trên xuống (`y*nx + x`), như `CampMap.TryLiveMinimap`.
- `public static bool AutoWalk.Go(Vector2 world)` — chỉ khi `CampMap.IsOn`; lấy lưới từ `TryLiveMinimap`, gọi `FindPath`, không có đường → `WorldNavigator.Instance?.Flash("KHÔNG CÓ ĐƯỜNG")`, trả false. Có đường → đặt `AreaTrack.PlaceFlag(CampMap.LiveId, world)` và chạy.
- `public static void AutoWalk.Stop()`; `public static bool AutoWalk.Active`.
- Lái: mỗi `Update` đặt `SetExternalInput(hướng tới điểm kế)`; tới điểm khi < 0.3; tới đích khi < 1.5 → Stop. Stop luôn gọi `ClearExternalInput`.
- Dừng khi: phím WASD/mũi tên (`Keyboard.current`), `MoveInput` khác hướng mình vừa đặt quá 0.2 (nút cảm ứng ghi đè), hero `Health.Damaged`, hero chết, `CampMap.LiveId` đổi hoặc `!IsOn`, không tiến được 0.2 đơn vị trong 2 s.

- [ ] **Step 1: EditMode tests** `StraightPath` (lưới 10×10 trống, (0,0)→(9,0): 10 ô, mọi ô y=0), `WallDetour` (tường x=5, y=0..8: đường đi qua y=9, không ô nào bị chặn), `NoCornerCut` (hai ô chặn chéo (1,0),(0,1): không có bước (0,0)→(1,1)), `NoPathReturnsNull` (đích bị vây kín), `PathToBlockedTargetUsesNearestOpen` (đích là ô chặn đơn lẻ: đường kết thúc ở ô kề, không bị chặn). Chạy → FAIL.
- [ ] **Step 2:** Viết `FindPath` → 5 test PASS.
- [ ] **Step 3: Play tests** trên Tropical: `WalkReachesFarGround` (đích = bãi xa hero nhất có đường; timeScale 4, tối đa 60 s thật; tới trong 1.5; lấy mẫu vị trí mỗi frame: không mẫu nào `CampMap.LiveBlocked`); `WalkYieldsToPlayer` (đang chạy, gọi `SetExternalInput(Vector2.left)` giả nút cảm ứng → frame sau `Active == false`); `WalkStopsOnDeathAndMapChange` (a: gây `Health` damage lên hero → Active false và `MoveInput == 0` khi không bấm; b: Go rồi vào Frozen → Active false); `CellRoundTrip` của Task 1. Chạy → FAIL, viết phần lái → PASS.
- [ ] **Step 4:** Restore Prefs + Verify; `all.sh` cũ PASS. Commit `AutoWalk.cs(.meta)`, `MapTravelTests.cs`.

### Task 5: Chú thích bản đồ vùng + bấm để chạy

**Files:** Hook `AreaMapPanel.cs`.

**Interfaces:** Consumes `MapGrounds`, `MapHeads`, `AutoWalk.Go`. Produces `public static int AreaMapPanel.LegendCount` và `public static void AreaMapPanel.ClickLegend(int i)` (cho test).

- [ ] **Step 1: Play test** `LegendListsGroundsAndWalks()`: ở Tropical, `OpenArea()`; `LegendCount == grounds + 1` (boss) `+ 1` (cổng); `ClickLegend(0)` → `AutoWalk.Active` và `!AreaMapPanel.IsOpen`. FAIL.
- [ ] **Step 2:** Cột bên phải của bản đồ vùng (khi `CampMap.IsOn`): tiêu đề "BÃI TRAIN", mỗi dòng đầu quái + `Label`, sau đó dòng BOSS (sọ `UI_Map_Boss` + tên boss), dòng CỔNG (`UI_Map_Exit`). Dài quá thì cuộn (`ScrollRect`). Dòng bãi/boss/cổng bấm được → đóng bảng, `AutoWalk.Go(world)`. Đầu quái cũng vẽ trên bản đồ lớn tại tâm bãi; bấm đầu quái = bấm dòng. Bấm chỗ khác giữ hành vi cắm cờ cũ.
- [ ] **Step 3:** PASS; chụp ảnh bảng để soát (khung gỗ, chữ in hoa). Restore + Verify. Không commit; ghi ledger.

### Task 6: NPC Map — khung thoại dịch chuyển (art có cổng duyệt)

**Files:** Create `Assets/Scripts/UI/TravelDialog.cs`; hook `WorldServices.cs` (service "map" → `TravelDialog.Open()` thay `AreaMapPanel.OpenWorld()`).

**Interfaces — Produces:**
- `public static class TravelDialog { public static bool IsOpen; public static void Open(); public static void Close(); public static string Line; public static bool Go(int i); }`
- `public static readonly (string id, string label)[] TravelDialog.Places` = `("Camp","GOBLIN CAMP"), ("Tropical","TROPICAL"), ("Frozen","FROZEN"), ("Volcanic","VOLCANIC"), ("Aquatic","AQUATIC"), ("Sky","SKY")`.
- `public static bool TravelDialog.Locked(int i)` — Camp: `WorldMapPanel.RegionLocked(1)`; field: `!WorldFoundation.FieldUnlocked(regionId)` (tìm record có `layoutMap == id`).
- `public static bool TravelDialog.GoTo(string id)` — dịch chuyển không qua UI (để việc 3 dùng): Camp → `EnterOutdoorCamp()`; field → `ShowField(zoneId)`. Trả false nếu khóa.
- `Go(i)`: khóa → `Line = ExploreRegion.LockText(regionId)` (Camp: "HÃY MỞ GOBLIN CAMP TRƯỚC."), không đi, giữ khung mở; mở → `Close()` rồi `GoTo`. Lời mặc định: "CỔNG DỊCH CHUYỂN ĐÃ SẴN SÀNG. CẬU MUỐN ĐI ĐÂU?"
- Bố cục theo hình tham khảo: khung thoại ngang (kit `Panel_Main`), mặt NPC bên trái + lời; bên dưới 6 nút gỗ to 3×2 (map mở: xanh; khóa: xám + ổ khóa), nút ĐÓNG. Phím Esc đóng.

- [ ] **Step 1: Play tests** `NpcMapOpensTravel` (gọi `OnInteract` của NPC tên GameObject `npc_map` → `TravelDialog.IsOpen`; `Places.Length == 6` đúng thứ tự trên; có đúng 6 nút nơi đến + 1 nút ĐÓNG), `LockedStaysPut` (ép khóa Frozen bằng save hiện tại hoặc bỏ qua nếu đã mở và kiểm Sky; `Go` hai lần → false, `CampMap.IsOn == false`, `Line` chứa lời khóa), `TravelLandsAtGate` (vào map mở đầu tiên: `CampMap.LiveId == id`, hero cách điểm portal của layout ≤ 3 đơn vị). FAIL.
- [ ] **Step 2:** Viết `TravelDialog` + hook. Chụp ảnh khung thoại = **bản mẫu**, gửi chủ dự án. **Dừng chờ duyệt**; sửa theo góp ý.
- [ ] **Step 3:** PASS; Restore + Verify. Commit `TravelDialog.cs(.meta)` + test.

### Task 7: Về làng đứng cạnh NPC Map

**Files:** Modify `CampMap.cs` (`CampGate.Update`).

- [ ] **Step 1: Play test** `GateReturnsBesideMapNpc`: vào Tropical, đặt hero lên `CampGate` (sau khi đã rời > 0.85), chờ tới khi `nav.Current == Hub`; khoảng cách hero tới GameObject `npc_map` ≤ 2.5. FAIL.
- [ ] **Step 2:** Sau `nav.Show(WorldZone.Hub)`, tìm `npc_map`; đặt hero ở `npc + (0,-1.2)` (rigidbody `position` + transform), camera bám theo như `PlaceHero`. Không thấy NPC → giữ spawn cũ.
- [ ] **Step 3:** PASS; Restore + Verify; `all.sh` cũ PASS. Commit `CampMap.cs` + test.

### Task 8: Bản đồ thế giới (atlas, art có cổng duyệt)

**Files:** Create `Assets/Editor/MapTravelBake.cs`, `Assets/Resources/UI/MapTravel/Atlas/Thumb_<Map>.png` (6), `Atlas_Continent.png`, `Fog_<Map>.png` (6); Create `Assets/Scripts/UI/WorldAtlasPanel.cs`; hook `AreaMapPanel.cs` (tab World và `OpenWorld` mở `WorldAtlasPanel`), `MiniMapHud.Shown` (ẩn khi atlas mở), `WorldNavigator.cs` (phím E khi atlas mở: không làm gì).

**Interfaces — Produces:**
- `public static string MapTravelBake.Thumbs()` (Editor) — với 6 map gọi `CampMap.BakeMinimap`, ghi PNG 200×140 (1 px/ô) vào `Atlas/`; trả "thumbs 6".
- `WorldAtlasPanel { static bool IsOpen; static void Open(); static void Close(); static void Select(string id); static string DetailText; static bool HasTravelButton => false; }`
- Vùng: Village ở giữa, `Places` của TravelDialog quanh; khóa → ảnh sương phủ vùng, ghim ổ khóa. Chọn → ô chi tiết bên phải: ảnh thu nhỏ (thêm đầu quái tại tâm bãi, sọ tại boss), tên map, danh sách `Label` các bãi, boss, tài nguyên (`FieldNodeRecord.displayName` của zone), dòng mở khóa (khóa: lời khóa; mở: "ĐÃ MỞ — GẶP NPC MAP ĐỂ ĐI"). Village: "AN TOÀN — CỬA HÀNG, NHÀ".

- [ ] **Step 1:** Vẽ `Atlas_Continent.png` (khung 408×308 như tranh cũ, pixel-art, 7 vùng mang màu biome: rừng Camp, nhiệt đới, băng, núi lửa, biển, mây; làng ở giữa) — **bản mẫu, dừng chờ duyệt**. Sau duyệt: 6 ảnh sương khớp từng vùng.
- [ ] **Step 2: Tests** EditMode `AtlasThumbsBaked` (6 file có mặt, 200×140). Play `AtlasThumbsLoadWhileLive` (đang ở Tropical, `Open()`, `Select("Sky")` → ảnh thu nhỏ khác null), `AtlasHasNoTravel` (`HasTravelButton == false`; không Button nào tên chứa "Travel" dưới panel), `AtlasDetailLists` (`DetailText` của Tropical chứa đủ `Label` của mọi bãi và tên boss). FAIL.
- [ ] **Step 3:** Chạy `MapTravelBake.Thumbs()`; viết `WorldAtlasPanel` + hook. PASS. Chụp ảnh atlas gửi chủ dự án.
- [ ] **Step 4:** Restore + Verify. Commit file mới + PNG/meta + test.

### Task 9: Chơi thử trọn vòng + báo cáo

- [ ] **Step 1:** Play: làng → NPC Map → mỗi map mở được → mở minimap/bản đồ vùng → bấm một bãi, tự chạy tới → chạy ra cổng → về cạnh NPC Map. Mở atlas trong làng và trong map. Console 0 lỗi. Đo ms bằng `Fps.cs` ở Tropical/Sky (không tệ hơn số ở `OUTDOOR_MAPS_V2_REPORT.md` quá 1 ms).
- [ ] **Step 2:** `T.All` (Travel) PASS, `all.sh` cũ PASS, `AreaMapRulesTests` PASS; Restore 207 + Verify diff=0.
- [ ] **Step 3:** Viết `Docs/WorldArt/MapTravel/MAP_TRAVEL_REPORT.md` (đã làm, test, chưa test, danh sách móc trong file chủ dự án cần tự commit). Commit báo cáo.
