# Frozen Field Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Thêm Frozen Field — vùng khám phá thứ hai (10 bí mật, 10 rương, mini boss băng rơi giáp), mở khi hạ Thần Giữ Rừng, dựng bằng khung khám phá của Tropical với bộ art băng mới.

**Architecture:** Gom mọi thứ đang ghi cứng "Tropical" vào một bảng vùng (`ExploreRegions`). Frozen là một dòng mới trong bảng đó, cộng `Frozen_Layout.txt`, bộ art `OutdoorMaps/Frozen/` (cùng tên sprite như Tropical/Camp, để `CampMap` và `ExploreSecret` không cần bảng tên riêng) và một boss R2C mới import bằng script editor.

**Tech Stack:** Unity 6000.3.26f1, C#, URP 17.3, Input System 1.20, generator art C# chạy bằng `unity command script run`, layout bằng Node (`make_layout.mjs`).

**Spec:** `Docs/superpowers/specs/2026-12-12-frozen-field-design.md` (khuôn: `Docs/superpowers/specs/2026-12-12-tropical-field-design.md`)

## Global Constraints
- Unity 6000.3.26f1, URP, Input System mới, PPU 16, ngang 16:9. Không đổi package, không xóa `.meta`/GUID, không lưu scene/prefab.
- Art pixel gốc: một mẫu cho người dùng duyệt trước khi vẽ đủ bộ (cảnh băng ở Task 3, boss ở Task 6). Không AA, pivot ổn định.
- Commit chỉ gồm file Frozen. File có thay đổi chưa commit của người dùng thì commit từng phần (bản `.before` + patch qua index tạm), sau đó `git reset -q -- <đường dẫn>` ở index thật. 12 file PetBoard đã stage phải còn 12.
- PlayerPrefs: `Prefs.Restore` + `Verify.Run` (`same=200 diff=0`) sau mỗi lần thử Play Mode, chỉ trong Unity.
- Hồi quy: dấu vân Camp `hash=d5654bbcc5df52f9 children=2571`; `TropicalFieldTests.Run()` → `PASS`.
- Khóa save tiền tố `frost_`; danh hiệu FROST EXPLORER; decor `frost_statue`; giáp `frost_boss_mail` ô `armor`.
- Báo PASS / FAIL / NOT TESTED đúng sự thật, trả lời tiếng Việt.

## Review Focus
1. Người chơi đang dở Tropical: cờ `trop_` cũ vẫn đọc đúng sau khi tổng quát hóa → test `TropicalUnchanged` (Task 1) cộng toàn bộ `TropicalFieldTests`.
2. Hạ Thần Giữ Rừng lúc túi đầy bùa → Frozen vẫn mở → test `FullBagKillStillOpens` (Task 2).
3. Save cũ chỉ có cờ bùa (`explore.bossgear.region_tropical`) → Frozen mở → test `LegacyCharmOpens` (Task 2).
4. Tìm đủ Frozen tặng `frost_statue`, không phải `trop_idol`; Tropical vẫn tặng `trop_idol` → test `CompletionPerRegion` (Task 1).
5. Thiếu sprite trong bộ Frozen làm map có lỗ → Play Mode `CampMap` log `missing=0` (Task 4) và `SecretArtResolves` (Task 5).

---

### Task 1: Bảng vùng — gỡ "Tropical" ghi cứng

**Files:**
- Create: `Assets/Scripts/World/Explore/ExploreRegions.cs`
- Modify: `Assets/Scripts/Level/OutdoorMaps.cs` (gán `regionId`), `Assets/Scripts/World/Explore/ExploreRewards.cs`, `ExploreRegion.cs` (`MobTint`, `LockText`), `ExploreSecret.cs` (đường dẫn art), `Assets/Scripts/World/WorldNavigator.cs:271` và `WorldServices.cs:991` (gọi `LockText(regionId)`; cả hai file có sửa của người dùng → commit từng phần)
- Test: `Assets/Editor/FrozenFieldTests.cs` (mới, `public static string Run()` trả `"PASS"`, cùng khuôn `TropicalFieldTests`)

**Interfaces:**
- Produces:
  - `public struct ExploreRegionDef { public string mapId, regionId, artRoot, decorId, decorVi, decorEn, title, lockVi, lockEn; }`
  - `ExploreRegions.ForMap(string mapId) → ExploreRegionDef` và `ForRegion(string regionId) → ExploreRegionDef`; id lạ → `default`.
  - `ExploreRegions.Sprite(string regionId, string rel) → Sprite`: nạp `artRoot + rel`, không có thì `"World/OutdoorMaps/Shared/" + rel`.
  - `ExploreRegion.LockText(string regionId) → string` (thay bản không tham số).
- Dòng Tropical: `Tropical / region_tropical / World/OutdoorMaps/Tropical/ / trop_idol / TƯỢNG RỪNG / JUNGLE IDOL / TROPIC EXPLORER / CẦN QUA ẢI 5 GOBLIN CAMP / CLEAR GOBLIN CAMP STAGE 5`.
- Dòng Frozen: `Frozen / region_frozen / World/OutdoorMaps/Frozen/ / frost_statue / TƯỢNG BĂNG / FROST STATUE / FROST EXPLORER / CẦN HẠ THẦN GIỮ RỪNG / DEFEAT THE VINE WARDEN`.
- Màu Frozen (`MobTint("Frozen", mob, false)`): mob bắt đầu bằng `Gobrider` hoặc `Elite Gobrider` → (0.86, 0.94, 1); mọi mob khác → (0.80, 0.90, 1). Boss → trắng.

- [ ] **Step 1: Viết test đỏ** trong `FrozenFieldTests.cs`:
```csharp
static void TropicalUnchanged() {
  var t = ExploreRegions.ForMap("Tropical");
  Check(t.regionId == "region_tropical" && t.decorId == "trop_idol" && t.title == "TROPIC EXPLORER", "tropical row");
  Check(ExploreRegion.MobTint("Tropical", "Satyr Lv.3", false) == new Color(1f, 0.88f, 0.7f, 1f), "tropical tint kept");
  Check(OutdoorMaps.Find("Tropical").regionId == "region_tropical" && OutdoorMaps.Find("Camp").regionId == "", "map regions");
}
static void FrozenRow() {
  var f = ExploreRegions.ForRegion("region_frozen");
  Check(f.mapId == "Frozen" && f.decorId == "frost_statue" && f.title == "FROST EXPLORER", "frozen row");
  Check(ExploreRegion.MobTint("Frozen", "Satyr Lv.3", false) == new Color(0.80f, 0.90f, 1f, 1f), "frozen tint");
  Check(ExploreRegion.MobTint("Frozen", "Elite Gobrider Lv.6", false) == new Color(0.86f, 0.94f, 1f, 1f), "rider tint");
  Check(ExploreRegion.MobTint("Frozen", "Satyr Lv.3", true) == Color.white, "boss untinted");
  Check(string.IsNullOrEmpty(ExploreRegions.ForMap("Nowhere").regionId), "unknown map");
}
static void LockTextPerRegion() { /* Loc.Current = VI, accents on; restore in finally */
  Check(ExploreRegion.LockText("region_tropical") == "CẦN QUA ẢI 5 GOBLIN CAMP", "tropical lock");
  Check(ExploreRegion.LockText("region_frozen") == "CẦN HẠ THẦN GIỮ RỪNG", "frozen lock");
}
static void CompletionPerRegion() { /* fake 1-secret list, save/restore flags + both decor stocks */
  ExploreRewards.GrantCompletion("region_frozen", one);   // one secret already marked found
  Check(HomeDecor.Stock("frost_statue") == before + 1 && HomeDecor.Stock("trop_idol") == idolBefore, "frozen gives statue");
  Check(WorldFlags.GetText("title.region_frozen") == "FROST EXPLORER", "frozen title");
}
```
(Tên hàm đọc stock/text thì dùng đúng API có sẵn mà `TropicalFieldTests.CompletionGrantsOnce` đang dùng.) Thêm `frost_statue` vào `HomeDecor.Defs` ở Task 5, nên ở task này `CompletionPerRegion` chỉ kiểm tra cờ danh hiệu và việc `trop_idol` không tăng; phần kiểm tra stock tượng băng thì thêm ở Task 5.

- [ ] **Step 2: Chạy test, phải đỏ.** `unity recompile` → lỗi `ExploreRegions` không tồn tại.
- [ ] **Step 3: Cài đặt** `ExploreRegions` và chuyển `OutdoorMaps`, `ExploreRewards` (decor, tên decor trong banner, danh hiệu theo `ForRegion`), `MobTint`, `LockText(regionId)`, và `ExploreSecret` (mọi đường dẫn `Trop + rel` và `Shared/Cliff/...` đi qua `ExploreRegions.Sprite(regionId, rel)`; `ExploreRegion.Install` đã có `RegionId`). Chưa thêm `"Frozen"` vào `OutdoorMaps.Ids` (Task 4).
- [ ] **Step 4: Chạy test, phải xanh.** `return GameplayPrototype.FrozenFieldTests.Run();` → `PASS`; `return GameplayPrototype.TropicalFieldTests.Run();` → `PASS`.
- [ ] **Step 5: Play Mode Tropical**: vào vùng, đi lộ một bụi cây (`s01`) và đập một vách nứt (`s02`). Sprite hiện đúng và bộ đếm tăng. Console 0 lỗi; prefs `same=200`; dấu vân Camp không đổi.
- [ ] **Step 6: Commit** "Read Tropical-specific rewards, tints and art from a region table."

### Task 2: Cờ "đã hạ boss" và khóa Frozen

**Files:**
- Modify: `Assets/Scripts/World/Explore/ExploreLedger.cs`, `ExploreRegion.cs` (`BossDefeated`), `Assets/Scripts/World/WorldFoundation.cs` (dòng `region_frozen`, `FieldUnlocked`)
- Test: `Assets/Editor/FrozenFieldTests.cs`

**Interfaces:**
- Produces: `ExploreLedger.MarkBossDown(string regionId)`, `ExploreLedger.IsBossDown(string regionId) → bool` (cờ `explore.bossdown.<region>` **hoặc** cờ bùa cũ `explore.bossgear.<region>`); `WorldFoundation.UnlockVineWarden = "tropical_boss_down"`.
- `BossDefeated()` gọi `MarkBossDown(RegionId)` trước mọi nhánh return, kể cả khi túi đầy.

- [ ] **Step 1: Test đỏ** (lưu và khôi phục cả hai cờ trong `finally`):
```csharp
static void FrozenLockedUntilWarden() {
  Check(!WorldFoundation.FieldUnlocked("region_frozen"), "locked before warden");
  ExploreLedger.MarkBossDown("region_tropical");
  Check(WorldFoundation.FieldUnlocked("region_frozen"), "open after warden");
}
static void FullBagKillStillOpens() { // charm already in bag at cap 1, ledger clean
  var region = /* ExploreRegion on a temp GameObject with Tropical data, Install-free: set RegionId + Data via Install on temp root */;
  Check(!region.BossDefeated(), "no charm when full");
  Check(ExploreLedger.IsBossDown("region_tropical") && !ExploreLedger.IsBossGearClaimed("region_tropical"), "down but not claimed");
  Check(WorldFoundation.FieldUnlocked("region_frozen"), "full-bag kill opens frozen");
}
static void LegacyCharmOpens() {
  ExploreLedger.TryClaimBossGear("region_tropical");   // only the old flag
  Check(ExploreLedger.IsBossDown("region_tropical") && WorldFoundation.FieldUnlocked("region_frozen"), "legacy charm opens");
}
```
Dựng `ExploreRegion` tạm theo cách `TropicalFieldTests.BossDropsCharmOnce` đang làm, rồi hủy object trong `finally`.
- [ ] **Step 2: Chạy test, phải đỏ** (thiếu `MarkBossDown`).
- [ ] **Step 3: Cài đặt** như Interfaces. `region_frozen` đổi `unlock = UnlockVineWarden`.
- [ ] **Step 4: Cả hai bộ test xanh.**
- [ ] **Step 5: Play Mode:** lúc chưa hạ boss, trang bản đồ Frozen hiện `ĐÃ KHÓA`, `ShowField("zone_field_frozen")` bị chặn và hiện dòng "CẦN HẠ THẦN GIỮ RỪNG". Đặt `MarkBossDown` thì trang hiện ENTER. Lúc này Frozen vẫn là khung xám cũ (Task 4 mới thay). Khôi phục prefs.
- [ ] **Step 6: Commit** "Open Frozen Field once the Vine Warden falls."

### Task 3: Bản mẫu cảnh băng (cổng duyệt)

**Files:**
- Create: `Docs/WorldArt/Frozen/tools/FrozenArt.cs` (cùng khuôn `TropicalArt.cs`: lớp `Img`, `Save`, `Ink`, `Oval`), entry `public static string Candidate()`
- Create: `Docs/WorldArt/Frozen/candidate_v1.png` (phóng to ×4)

- [ ] **Step 1:** Vẽ một ô cảnh khoảng 160×110 px gồm: nền tuyết và lối giẫm, mép hồ băng, 2 cỡ thông phủ tuyết (thân + tán), một đá băng, một đoạn vách băng có mép tuyết, một đống tuyết, và một mảng tường băng nứt.
- [ ] **Step 2:** Chạy `unity command script run --file Docs/WorldArt/Frozen/tools/FrozenArt.cs --entry FrozenArt.Candidate`; mở ảnh tự kiểm tra: không AA, bảng màu nhất quán, đọc rõ ở cỡ gốc.
- [ ] **Step 3: DỪNG — gửi ảnh cho người dùng duyệt.** Chỉ sang Task 4 khi người dùng duyệt. Có góp ý thì sửa và gửi lại.
- [ ] **Step 4: Commit** generator và ảnh mẫu: "Sketch the Frozen Field art candidate."

### Task 4: Bộ art đủ, layout và map đi được

**Files:**
- Modify: `Docs/WorldArt/Frozen/tools/FrozenArt.cs` (entry `Kit()` ghi PNG + `Frozen_ArtKit_Manifest.txt`; importer chép từ file Tropical tương ứng)
- Create: `Assets/Resources/World/OutdoorMaps/Frozen/**` (Ground: `Fill_Grass` = tuyết, `Fill_Dark`, `Fill_Forest`, `Fill_Dirt` = lối giẫm, `Fill_Water` = băng, `Fill_Pave`, các `Dual_*` + `_Overlay`, `TallGrass`, `Decals`, `Deco_0..8`; Trees: đủ các tên `Tree_*_Canopy/Trunk`, `Tree_Shadow`, `Bush_*`, `Stump`; Cliff: `Cliff_Face`, `Vine_0..3` (băng rủ), `Waterfall`, `Waterfall_Foam`). Danh sách tên lấy đúng theo `Tropical_ArtKit_Manifest.txt`, mục nào Tropical lấy từ `Shared/` thì Frozen cũng lấy từ `Shared/`, trừ nhóm Cliff vẽ lại.
- Create: `Docs/WorldArt/Frozen/tools/make_layout.mjs` → `Assets/Resources/World/OutdoorMaps/Frozen_Layout.txt` (size 1600×1120, 6 bãi quái Lv.6–9 từ roster: `Satyr`, `Goblin`, `Goblin Archer`, `Gobrider Lv.5`, `Elite Gobrider Lv.6`, `Warlord Lv.7`; chưa có `boss`)
- Modify: `Assets/Scripts/Level/OutdoorMaps.cs` (`Ids` thêm `"Frozen"`), `Assets/Scripts/World/WorldFoundation.cs` (`zone_field_frozen` thêm `layoutMap = "Frozen"`)
- Test: `FrozenFieldTests.cs`

- [ ] **Step 1: Test đỏ:**
```csharp
static void FrozenMapPaths() {
  var d = OutdoorMaps.Find("Frozen");
  Check(d.regionId == "region_frozen" && Resources.Load<TextAsset>(d.layoutRes) != null, "frozen layout loads");
  Check(WorldFoundation.FindField("zone_field_frozen").layoutMap == "Frozen", "field points at layout");
}
```
- [ ] **Step 2:** Chạy, phải đỏ.
- [ ] **Step 3:** Chạy `Kit()` và `node make_layout.mjs`. Sau mỗi lần sinh layout, `ImportAsset(..., ForceUpdate | ForceSynchronousImport)`. Sửa `OutdoorMaps` và `WorldFoundation`.
- [ ] **Step 4:** Test xanh, Tropical PASS.
- [ ] **Step 5: Play Mode:** `MarkBossDown`, vào Frozen. Console có `CampMap ... missing=0`, quái có màu băng, đi hết đường chính lẫn nhánh, vách chặn ở chân, camera bám hero. Chụp `Docs/WorldArt/Frozen/shots/play_01..`. Dấu vân Camp không đổi, prefs `same=200`.
- [ ] **Step 6: Commit** "Build Frozen Field from its own layout and ice art kit."

### Task 5: Bí mật, rương và thưởng tìm đủ

**Files:**
- Modify: `make_layout.mjs` (10 `secrets` `frost_s01..s10`: 3 bush, 3 crack, 2 falls, 2 canopy; 10 `chests` `frost_c01..c10`), `FrozenArt.cs` (`SecretsArt()`: `Props/Rock_Cracked` = tường băng nứt, `Props/Rock_Rubble`, sparkle nếu Tropical có bản riêng; `StatueArt()`: `Assets/Resources/World/HomeDistrict/Garden/DC_FrostStatue.png`, importer chép từ `DC_TropIdol`)
- Modify: `HomeDecor.cs` (dòng `frost_statue` "TUONG BANG", foot 1.0×0.6, beauty 4), `HomeDistrict.cs` (case `frost_statue` → `G("DC_FrostStatue")`, spawn như `trop_idol`) — cả hai file có thể có sửa của người dùng → commit từng phần
- Test: `FrozenFieldTests.cs`

Loot rương (thứ tự c01..c10): `pet_egg_shard` 3, 3, 4; `gem_ruby` 2; `gem_sapphire` 2; `gem_emerald` 1; xu 70 + `herb` 5; xu 80 + `ore` 5; `mystery_pet_egg` 1; `mystery_pet_egg` 1 (c10 ở khu sâu nhất).

- [ ] **Step 1: Test đỏ:**
```csharp
static void ParseFrozen() {
  var d = ExploreLayout.Parse(Resources.Load<TextAsset>(OutdoorMaps.Find("Frozen").layoutRes).text);
  Check(d.secrets.Count == 10 && d.chests.Count == 10, "10 + 10");
  for (int i = 0; i < 10; i++) Check(d.secrets[i].id.StartsWith("frost_s") && d.chests[i].id.StartsWith("frost_c"), "frost ids");
}
static void SecretArtResolves() {
  foreach (var rel in new[] { "Trees/Bush_Leaf", "Props/Rock_Cracked", "Props/Rock_Rubble", "Trees/Tree_TealDark_Canopy", "Cliff/Waterfall", "Cliff/Cave_Mouth" })
    Check(ExploreRegions.Sprite("region_frozen", rel) != null, "frozen art " + rel);
}
static void StatueDecorExists() { Check(HomeDecor.IndexOf("frost_statue") >= 0, "statue def"); }
```
Đồng thời bổ sung kiểm tra stock `frost_statue` vào `CompletionPerRegion`.
- [ ] **Step 2:** Chạy, phải đỏ.
- [ ] **Step 3:** Sinh art, sinh layout, import, sửa decor.
- [ ] **Step 4:** Cả hai bộ test xanh.
- [ ] **Step 5: Play Mode** (phím thật, focus GameView + `QueueStateEvent`):
  - đi vào một đống tuyết, đập một tường băng bằng R, chạm một hang thác từ chân vách;
  - mở một rương bằng E;
  - đánh dấu 9 bí mật bằng cờ rồi tìm bí mật thứ 10 → banner hiện, `frost_statue` +1, cấp lại lần nữa thì trả false;
  - vào lại vùng: rương đã mở vẫn mở.
  - Console 0 lỗi, khôi phục prefs.
- [ ] **Step 6: Commit** "Fill Frozen secrets with rare-loot chests and the frost statue."

### Task 6: Bản mẫu boss băng (cổng duyệt)

**Files:** `Docs/WorldArt/Frozen/tools/FrozenArt.cs` (entry `BossCandidate()`; dùng lại hệ thống `Pose` của Warden làm khuôn, dáng và bảng màu băng mới), `Docs/WorldArt/Frozen/boss_candidate_v1.png`

- [ ] **Step 1:** Vẽ 3 hướng Idle + 1 khung Attack, cỡ ô 64 px. Đề xuất tên tiếng Việt / tiếng Anh.
- [ ] **Step 2: DỪNG — gửi cho người dùng duyệt** hình và tên. Có góp ý thì sửa, gửi lại.
- [ ] **Step 3: Commit** "Sketch the Frozen boss candidate."

### Task 7: Boss đủ bộ, giáp và icon

**Files:**
- Modify: `FrozenArt.cs` (`BossSheet()` → `Assets/Art/Rebuild/R2C/Monsters/<BossFolder>/<BossFolder>_Sheet.png`, telegraph 6×128, crack 96×48; `MailIcon()` → `Assets/Art/UI/Game01/Icons/Items/UI_Item_FrostMail.png`)
- Create: `Assets/Editor/R2CFrozenBossSetup.cs` (sao từ `R2CTropicalBossSetup.cs`; `Label` = tên tiếng Anh đã duyệt; hp 260, dmg 10, speed 1.2, aggro 6, meleeRange 2.6, cooldown 2.6, slamDamage 18, slamRadius 2.8)
- Modify: `Assets/Resources/R2C/R2CMonsterRoster.asset` (thêm 1 dòng qua script), `WorldContent.cs` (`frost_boss_mail`, displayName = "<Tên> Mail", Equipment, stack 1, equipSlot `armor`), `Gear.cs` (`def = 12, maxHp = 50`), `UiWidgets.cs` (icon `UI_Item_FrostMail`), `UiStyleCatalog.asset` (qua `UiKitImport.RebuildCatalog`; chỉ commit 2 dòng của mình), `make_layout.mjs` (`boss: {mob: <Label>, x/y trong khu bí mật lớn nhất, lv: 9, gear: "frost_boss_mail"}`)
- Test: `FrozenFieldTests.cs`

- [ ] **Step 1: Test đỏ:**
```csharp
static void FrozenBossRow() {
  var d = ExploreLayout.Parse(Resources.Load<TextAsset>(OutdoorMaps.Find("Frozen").layoutRes).text);
  Check(d.boss.present && d.boss.gearId == "frost_boss_mail", "boss in layout");
  Check(/* roster has d.boss.mob with controller and telegraph.Length >= 6 */, "boss roster row");
  Check(WorldContent.SlotOf("frost_boss_mail") == "armor" && Gear.Find("frost_boss_mail").def == 12, "mail stats");
}
static void FrozenBossDropsOnce() { /* same shape as TropicalFieldTests.BossDropsCharmOnce, region_frozen; restore mail qty + flags */ }
```
(Tên hàm tra slot và chỉ số thì dùng đúng API mà `TropicalFieldTests.BossGearRow` đang dùng.)
- [ ] **Step 2:** Chạy, phải đỏ.
- [ ] **Step 3:** Sinh sheet và icon, chạy `R2CFrozenBossSetup.Run()`, sửa item, gear, icon và catalog, sinh lại layout và import.
- [ ] **Step 4:** Cả hai bộ test xanh.
- [ ] **Step 5: Play Mode:**
  - boss có thanh máu và vòng báo trước (chụp ảnh);
  - hạ boss tự nhiên → giáp = 1; vào lại vùng → boss quay lại, hạ lần hai không rơi thêm;
  - mặc giáp ở thị trấn được;
  - Goblin Chief ở Camp và Thần Giữ Rừng không đổi.
  - Console 0 lỗi, khôi phục prefs.
- [ ] **Step 6: Commit** "Add the Frozen boss, its mail and the ice icon."

### Task 8: Kiểm tra cuối và báo cáo

**Files:** Create `Docs/WorldArt/Frozen/FROZEN_FIELD_REPORT.md` (cùng khuôn `TROPICAL_FIELD_REPORT.md`)

- [ ] **Step 1:** Chạy cả hai bộ test, đo dấu vân Camp, khôi phục prefs, đếm lỗi console. Ghi lại từng kết quả.
- [ ] **Step 2:** Tự review toàn nhánh (không subagent theo CLAUDE.md). Ghi vào ledger "Final review: self-review (no subagent tool)".
- [ ] **Step 3:** Viết báo cáo: bảng commit, kiểm tra, mọi dòng `Ruling:` trong ledger, rủi ro còn lại.
- [ ] **Step 4: Commit** "Report the finished Frozen Field."
