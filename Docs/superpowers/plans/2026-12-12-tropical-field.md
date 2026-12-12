# Tropical Field Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline, theo CLAUDE.md — không dùng subagent) to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Biến khung xám `zone_field_tropical` thành vùng khám phá thật: map layout lớn, 10 bí mật, 10 rương ẩn, bộ đếm sưu tầm, boss nhỏ mới và mở khóa sau ải 5 Goblin Camp.

**Architecture:** Tổng quát hóa `CampMap` để dựng bất kỳ map ngoài trời nào từ cặp file `<Id>_Layout.txt` + `<Id>_ArtKit_Manifest.txt` (Camp giữ nguyên). Phần khám phá là code dùng chung trong `Assets/Scripts/World/Explore/`: bộ đọc khóa `secrets`/`chests`/`boss` trong layout (thuần, test được), sổ tiến độ trên `WorldFlags` (thuần, test được) và các component lúc chạy. `WorldNavigator.ShowField` gọi map layout khi bản ghi field có `layoutMap`.

**Tech Stack:** Unity 6000.3.26f1, C#, URP 17.3, Input System mới, PPU 16. Test theo kiểu dự án: lớp tĩnh `Run()` trả `"PASS"` trong `Assets/Editor`, gọi bằng Unity eval (MCP `script_eval` hoặc skill `unity-pipeline`).

**Spec:** `docs/superpowers/specs/2026-12-12-tropical-field-design.md`

## Global Constraints

- Không đổi package, không xóa `.meta`/GUID, không sửa scene hay prefab. World dựng lúc chạy trong `GameplayPrototype_Phase4Test.unity`.
- Khóa ngang 16:9, PPU 16, không AA, UI dùng kit trong game (Panel_Main, ruy băng xanh, nút gỗ, VT323 in hoa).
- Art gốc theo skill `egead-canva-game-art`: **một mẫu trước, người dùng duyệt rồi mới làm đủ bộ**.
- Save: chỉ qua `WorldFlags`/`WorldSave`/`HomeDecor.AddStock`. Không đổi định dạng `gw.v1`. Mọi id của vùng bắt đầu bằng `trop_`.
- Trước mỗi lần test trong Unity: sao lưu PlayerPrefs bằng Unity eval, test xong khôi phục (không dùng reg export).
- Repo có khoảng 470 file chưa commit của người dùng. Không stage, không sửa chúng. Commit chỉ khi người dùng đã cho phép, và luôn dạng `git commit -- <đúng các file của task>`.
- Sửa tối thiểu ở `WorldFoundation.cs`, `WorldContent.cs`, `EnemySpawner.cs`, `CampMap.cs`, vì Cursor có thể sửa song song.
- Báo cáo mỗi task: VERIFIED, FAILED, NOT_RUN hoặc BLOCKED, kèm bằng chứng (log eval hoặc ảnh).

## Review Focus

1. **Vào lại vùng hoặc tải lại save:** bí mật đã tìm vẫn mở, rương vẫn rỗng, bộ đếm không reset, không trả thưởng lần hai. Test `RevisitKeepsProgress` ở Task 3.
2. **Túi đầy khi mở rương:** không đặt cờ, không mất đồ, lần sau mở lại được (`FieldChest` đã xử lý). Test `ChestFullBagNoFlag` ở Task 6.
3. **Camp không được đổi:** sau Task 1, Goblin Forest Camp dựng giống hệt trước. Ảnh `CampMap.Shoot` trước và sau ở Task 1, chạy lại ở Task 9.
4. **Kích hoạt hai lần cùng frame** (đi vào bụi hoặc đánh vách liên tục): `MarkFound` chỉ trả `true` một lần, banner chỉ hiện một lần. Test `MarkFoundOnce` ở Task 3.
5. **Vùng còn khóa:** vào từ trang MORE không được khi chưa qua ải 5, kể cả gọi thẳng `ShowField("zone_field_tropical")`. Test `LockedFieldRefused` ở Task 8.

---

### Task 1: Tổng quát hóa `CampMap` theo map id (Camp không đổi)

**Files:**
- Create: `Assets/Scripts/Level/OutdoorMaps.cs`
- Modify: `Assets/Scripts/Level/CampMap.cs`, gồm các hằng `W/H/NX/NY` (dòng 15–18), `Show` (57), `Build`/`LoadArt` (157–185), các chỗ dùng `W`/`H`
- Test: `Assets/Editor/TropicalFieldTests.cs`

**Interfaces:**
- Produces: `public struct OutdoorMapDef { public string id, layoutRes, manifestRes, artRoot; }` và `public static class OutdoorMaps { public static OutdoorMapDef Find(string id); }`, với `"Camp"` → `World/OutdoorMaps/Camp_Layout`, `World/OutdoorMaps/Camp_ArtKit_Manifest`, artRoot `World/OutdoorMaps/`. `"Tropical"` có cùng mẫu đường dẫn.
- Produces: `public static void CampMap.Show(Transform hero, string mapId)`. `Show(Transform hero)` gọi `Show(hero, "Camp")`. `public static string CampMap.LiveId { get; }` trả id map đang mở.
- Kích thước lấy từ khóa `"size"` của layout (`W`, `H` thành field instance, `NX = W/16`, `NY = H/16`). Thiếu `size` thì dùng 1600×1120.
- `HideOldCamp()` chỉ chạy khi `mapId == "Camp"`.

- [ ] **Step 1:** Sao lưu PlayerPrefs, mở Play Mode, vào Goblin Forest Camp, chụp ảnh nền bằng `CampMap.Shoot` cho các hướng mà hàm hỗ trợ. Lưu vào `Docs/WorldArt/Tropical/baseline_camp/`.
- [ ] **Step 2: Viết test lỗi** trong `TropicalFieldTests.Run()`, kiểu `PetRulesTests` (namespace `GameplayPrototype`, `Check(bool, string)`, trả `"PASS"`):
  ```csharp
  var camp = OutdoorMaps.Find("Camp");
  Check(camp.layoutRes == "World/OutdoorMaps/Camp_Layout", "camp layout path");
  Check(camp.manifestRes == "World/OutdoorMaps/Camp_ArtKit_Manifest", "camp manifest path");
  Check(OutdoorMaps.Find("Tropical").layoutRes == "World/OutdoorMaps/Tropical_Layout", "tropical path");
  Check(string.IsNullOrEmpty(OutdoorMaps.Find("Nope").id), "unknown map");
  ```
- [ ] **Step 3:** Recompile, eval `GameplayPrototype.TropicalFieldTests.Run()`. Kỳ vọng: lỗi biên dịch hoặc FAIL vì chưa có `OutdoorMaps`.
- [ ] **Step 4:** Viết `OutdoorMaps`, tham số hóa `CampMap` như phần Interfaces. Thay các `Resources.Load("World/OutdoorMaps/Camp_…")` bằng `def.layoutRes`/`def.manifestRes`, và artRoot cho đường dẫn ảnh trong manifest.
- [ ] **Step 5:** Eval `Run()` → `PASS`. Console không có lỗi mới.
- [ ] **Step 6:** Play Mode, vào Camp, chụp lại cùng các góc ảnh nền. So từng điểm ảnh với Step 1 (Unity eval `Texture2D.GetPixels32` hoặc so hash). Kỳ vọng: giống hệt. Lệch thì sửa trước khi đi tiếp.
- [ ] **Step 7:** Khôi phục PlayerPrefs. Commit: `git commit -- Assets/Scripts/Level/OutdoorMaps.cs* Assets/Scripts/Level/CampMap.cs Assets/Editor/TropicalFieldTests.cs*` với thông điệp "Load outdoor maps by id so new regions reuse the camp builder."

### Task 2: Bộ đọc dữ liệu khám phá trong layout

**Files:**
- Create: `Assets/Scripts/World/Explore/ExploreData.cs`
- Test: `Assets/Editor/TropicalFieldTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public enum SecretKind { Bush, Crack, Falls, Canopy }
  public struct SecretSpec { public string id; public SecretKind kind; public Vector2 px; public Vector2 sizePx; public string chestId; }
  public struct ExploreChestSpec { public string id; public string itemId; public int amount; public int coins; public Vector2 px; }
  public struct ExploreBossSpec { public string mob; public Vector2 px; public int lv; public string gearId; public bool present; }
  public sealed class ExploreLayoutData { public List<SecretSpec> secrets; public List<ExploreChestSpec> chests; public ExploreBossSpec boss; }
  public static class ExploreLayout { public static ExploreLayoutData Parse(string json); }
  ```
- Định dạng JSON (pixel, gốc trên-trái, giống Camp):
  ```json
  "secrets": [ { "id": "trop_s01", "kind": "bush", "x": 300, "y": 220, "w": 48, "h": 32, "chest": "trop_c01" } ],
  "chests":  [ { "id": "trop_c01", "item": "pet_egg_shard", "amount": 2, "coins": 0, "x": 330, "y": 190 } ],
  "boss":    { "mob": "<BossLabel>", "x": 1400, "y": 300, "lv": 6, "gear": "trop_warden_charm" }
  ```
  `kind` không phân biệt hoa thường. Kind lạ thì bỏ qua secret đó. Thiếu `boss` thì `present = false`.

- [ ] **Step 1: Viết test lỗi** `ParseExplore`, với một chuỗi JSON nhỏ trong test gồm 2 secret (bush, crack), 2 chest, 1 boss và 1 secret kind `"lava"`:
  ```csharp
  var d = ExploreLayout.Parse(json);
  Check(d.secrets.Count == 2 && d.secrets[1].kind == SecretKind.Crack, "secrets");
  Check(d.secrets[0].chestId == "trop_c01" && d.secrets[0].px == new Vector2(300, 220), "secret fields");
  Check(d.chests.Count == 2 && d.chests[0].itemId == "pet_egg_shard" && d.chests[0].amount == 2, "chests");
  Check(d.boss.present && d.boss.gearId == "trop_warden_charm" && d.boss.lv == 6, "boss");
  Check(!ExploreLayout.Parse("{}").boss.present && ExploreLayout.Parse("").secrets.Count == 0, "empty");
  ```
- [ ] **Step 2:** Eval `Run()` → FAIL (chưa có kiểu).
- [ ] **Step 3:** Viết `ExploreLayout.Parse`. Dùng `JsonUtility` với các lớp bọc `[Serializable]` riêng tư (`{"secrets":[…],"chests":[…],"boss":{…}}`); `JsonUtility` bỏ qua khóa lạ. Không phụ thuộc bộ `Js` riêng của `CampMap`.
- [ ] **Step 4:** Eval → `PASS`.
- [ ] **Step 5:** Commit `ExploreData.cs*` và test: "Read secrets, chests and boss from an outdoor layout."

### Task 3: Sổ tiến độ khám phá

**Files:**
- Create: `Assets/Scripts/World/Explore/ExploreLedger.cs`
- Test: `Assets/Editor/TropicalFieldTests.cs`

**Interfaces:**
- Produces (tĩnh, trên `WorldFlags`):
  ```csharp
  public static class ExploreLedger {
      public static bool IsFound(string secretId);                     // flag "explore.secret.<id>"
      public static bool MarkFound(string secretId);                   // true chỉ lần đầu
      public static int  FoundCount(IList<SecretSpec> secrets);
      public static bool TryClaimCompletion(string regionId, IList<SecretSpec> secrets); // true một lần, khi FoundCount == Count > 0; flag "explore.done.<region>"
      public static bool CompletionClaimed(string regionId);
      public static bool TryClaimBossGear(string regionId);            // true một lần; flag "explore.bossgear.<region>"
  }
  ```

- [ ] **Step 1: Viết test lỗi** `MarkFoundOnce`, `RevisitKeepsProgress`, `CompletionOnce`, `BossGearOnce`. Mỗi test xóa trước các flag `explore.*` có id test `trop_t*`, rồi xóa lại sau:
  ```csharp
  Check(ExploreLedger.MarkFound("trop_t1") && !ExploreLedger.MarkFound("trop_t1"), "found once");
  Check(ExploreLedger.IsFound("trop_t1"), "revisit keeps");           // đọc lại từ flag, không cache
  Check(ExploreLedger.FoundCount(two) == 1 && !ExploreLedger.TryClaimCompletion("trop_test", two), "not done yet");
  ExploreLedger.MarkFound("trop_t2");
  Check(ExploreLedger.TryClaimCompletion("trop_test", two) && !ExploreLedger.TryClaimCompletion("trop_test", two), "done once");
  Check(ExploreLedger.TryClaimBossGear("trop_test") && !ExploreLedger.TryClaimBossGear("trop_test"), "gear once");
  Check(!ExploreLedger.TryClaimCompletion("trop_empty", new List<SecretSpec>()), "empty list never completes");
  ```
- [ ] **Step 2:** Eval → FAIL.
- [ ] **Step 3:** Viết `ExploreLedger`.
- [ ] **Step 4:** Eval → `PASS`. Kiểm tra PlayerPrefs không còn sót khóa `trop_t*`.
- [ ] **Step 5:** Commit: "Track found secrets and one-time region rewards."

### Task 4: Art kit Tropical, layout đi được và lối vào từ field

**Files:**
- Create: `Assets/Resources/World/OutdoorMaps/Tropical/` (PNG + `.meta`), `Tropical_Layout.txt`, `Tropical_ArtKit_Manifest.txt`, `Docs/WorldArt/Tropical/` (bảng mẫu, ảnh)
- Modify: `Assets/Scripts/World/WorldFoundation.cs` (thêm field `public string layoutMap;` vào `FieldMapRecord`, đặt `layoutMap = "Tropical"` cho dòng `zone_field_tropical`, dòng 212), `Assets/Scripts/World/WorldNavigator.cs` (`Show` khi `zone == Field`)

**Interfaces:**
- Consumes: `CampMap.Show(hero, mapId)`, `CampMap.SpawnFoes(spawner)` (Task 1).
- Produces: khi `FindField(FieldId).layoutMap` khác rỗng, `WorldNavigator.Show(WorldZone.Field)` gọi `FieldWorld.Activate("")`, `CampMap.Show(Hero(), layoutMap)`, `CampMap.SpawnFoes(spawner)`, `Pets.Appear()`, `Flash(map.name)`, theo đúng trình tự nhánh vào Camp hiện có (dòng 205–225). Cổng về làng dùng `"portal"` của layout, giống Camp.

- [ ] **Step 1 (cổng duyệt art):** Làm **một bảng mẫu** gồm nền cỏ rậm nhiệt đới, 2 cây cọ hoặc cây rừng, bụi rậm che lối, vách đá nứt, một đoạn thác nước. Tông màu đặt cạnh ảnh Camp để so. Lưu `Docs/WorldArt/Tropical/candidate_v1.png`, gửi người dùng. **Dừng chờ duyệt.**
- [ ] **Step 2:** Sau khi duyệt, làm đủ bộ art kit theo checklist pixel. Ghi `Tropical_ArtKit_Manifest.txt` cùng cột với `Camp_ArtKit_Manifest.txt` (`file,width,height,frames,frame_w,frame_h,pivot_xy_normalized,note`). Dùng lại `Shared/` khi hợp.
- [ ] **Step 3:** Viết `Tropical_Layout.txt` với `"size": [1600, 1120]`, `portal`, đường chính và nhánh, ao hoặc suối, thác (`waterfallX`), khoảng 6 cụm `mobs` (Dryad, Satyr, Dryad Rider, tạm dùng tên roster hiện có), và các khóa `secrets`/`chests` để trống (`[]`). Ward post của khung xám không còn sinh, vì `FieldWorld` không dựng field có `layoutMap`. Giữ `ward = true` trong bản ghi nhưng không dùng, rồi ghi quyết định này vào báo cáo Task 9 (spec 6.6).
- [ ] **Step 4:** Sửa `FieldMapRecord` và `WorldNavigator` như phần Interfaces.
- [ ] **Step 5 (kiểm tra):** Play Mode: MORE → FIELD → TROPICAL FIELD → ENTER. Kỳ vọng: map mới hiện, hero đứng ở portal, camera bị chặn trong 1600×1120 px, đi hết đường chính không kẹt, quái xuất hiện, cổng về làng dùng được. Các field khác vẫn là khung xám. Chụp 3 ảnh vào `Docs/WorldArt/Tropical/shots/`.
- [ ] **Step 6:** Commit các file art, layout, manifest, `WorldFoundation.cs`, `WorldNavigator.cs`: "Build Tropical Field from its own layout and art kit."

### Task 5: Bí mật lúc chạy và bộ đếm HUD

**Files:**
- Create: `Assets/Scripts/World/Explore/ExploreSecret.cs`, `Assets/Scripts/World/Explore/ExploreRegion.cs`, `Assets/Scripts/World/Explore/ExploreHud.cs`
- Modify: `Assets/Scripts/Level/CampMap.cs` (sau `Build`, nếu layout có `secrets` thì gắn `ExploreRegion`), `Tropical_Layout.txt` (điền 10 `secrets`), art dấu hiệu (lá rung, vết nứt, chim, lấp lánh)

**Interfaces:**
- Consumes: `ExploreLayout.Parse`, `ExploreLedger.*`.
- Produces:
  - `public class ExploreRegion : MonoBehaviour { public static ExploreRegion Live; public string RegionId; public ExploreLayoutData Data; public int Found => ExploreLedger.FoundCount(Data.secrets); public int Total => Data.secrets.Count; public event System.Action Changed; public void Install(string regionId, ExploreLayoutData data, Transform root); }`. `RegionId` của Tropical là `"region_tropical"`.
  - `public class ExploreSecret : MonoBehaviour { public void Init(SecretSpec spec, ExploreRegion region); public bool Revealed { get; } public void Reveal(); }`. `Reveal()` tắt collider chặn lối, làm mờ hoặc vỡ sprite che, gọi `ExploreLedger.MarkFound`. Nếu trả `true` thì hiện banner `"BÍ MẬT x/10"` bằng `WorldNavigator.Instance.Flash` và bắn `Changed`.
  - Cách kích hoạt: `Bush`, `Falls`, `Canopy` khi hero vào trigger. `Crack` khi trúng đòn đánh: gắn `Health`, nghe `Died`, máu bằng 1 đòn thường.
  - Lúc `Init`, nếu `IsFound` thì ở trạng thái đã mở ngay, không banner.
  - `ExploreHud`: nhãn `"BÍ MẬT x/10"` góc trên, chỉ hiện khi `ExploreRegion.Live != null`, cập nhật theo `Changed`. Dùng kit UI hiện có (nhãn VT323, khung gỗ như HUD world).
  - `CampMap.Hide()` hủy `ExploreRegion.Live`.

- [ ] **Step 1:** Điền 10 `secrets` vào layout: 3 bush, 3 crack, 2 falls, 2 canopy, rải đều các nhánh. Mỗi secret che lối tới một ô rương `trop_c01`…`trop_c10` (rương thêm ở Task 6).
- [ ] **Step 2:** Viết 3 component theo phần Interfaces, gắn từ `CampMap` khi `ExploreLayout.Parse(layoutText).secrets.Count > 0`.
- [ ] **Step 3 (kiểm tra Play Mode, đã sao lưu PlayerPrefs):** đi vào 1 bush → lối mở, banner "BÍ MẬT 1/10", HUD 1/10. Đánh 1 crack → vỡ, 2/10. Đi qua lại bush đã mở → không banner lần hai. Ra làng rồi vào lại → 2 lối vẫn mở, HUD 2/10. Thử bằng phím (`runtime_simulate_key` WASD/Space) và ghi kết quả thật.
- [ ] **Step 4:** Khôi phục PlayerPrefs. Commit: "Add hidden passages and the secret counter to Tropical Field."

### Task 6: Rương ẩn và thưởng hoàn thành

**Files:**
- Modify: `Assets/Scripts/World/Explore/ExploreRegion.cs` (sinh rương), `Assets/Scripts/World/FieldWorld.cs` (thêm `public void Init(string id, string itemId, int amount, int coins)` overload vào `FieldChest`, dùng chung `Open()`; flag vẫn là `WorldFoundation.FieldChestFlag(id)`), `Assets/Scripts/World/HomeDecor.cs` (dòng `Defs`: `new Def { id = "trop_idol", name = "TUONG RUNG", foot = new Vector2(1.0f, 0.6f) }`), art `trop_idol` theo chỗ các decor hiện có, `Tropical_Layout.txt` (10 `chests`)
- Test: `Assets/Editor/TropicalFieldTests.cs`

**Interfaces:**
- Consumes: `ExploreChestSpec`, `ExploreLedger.TryClaimCompletion`, `HomeDecor.AddStock(string, int)`.
- Produces: `public static class ExploreRewards { public static bool GrantCompletion(string regionId, IList<SecretSpec> secrets); }`. Gọi `TryClaimCompletion`. Nếu `true` thì `HomeDecor.AddStock("trop_idol", 1)`, `WorldFlags.SetText("title." + regionId, "TROPIC EXPLORER")`, hiện banner. `ExploreRegion` gọi hàm này mỗi lần `Changed`.
- Bảng rương (spec 6.3): `trop_c01`–`c04` `pet_egg_shard` ×2, 2, 3, 3. `c05` `gem_ruby` ×1. `c06` `gem_sapphire` ×1. `c07` `gem_emerald` ×1. `c08`, `c09` coins 30 kèm vật liệu sẵn có trong `WorldContent` ×5 (người làm chọn vật liệu đã có, không thêm item). `c10` `pet_egg` ×1, đặt ở nhánh sâu nhất.

- [ ] **Step 1: Viết test lỗi** `ChestFullBagNoFlag` và `CompletionGrantsOnce`:
  ```csharp
  // tạo GameObject + FieldChest.Init("trop_tc", "gem_ruby", 1, 0) khi số ruby trong túi đã ở giới hạn stack
  chest.Open();
  Check(chest.Status == "INVENTORY FULL" && WorldFlags.Get(WorldFoundation.FieldChestFlag("trop_tc")) == 0, "full bag keeps chest");
  // hai secret test đều đã found
  int before = HomeDecor.Stock("trop_idol");
  Check(ExploreRewards.GrantCompletion("trop_test", two) && !ExploreRewards.GrantCompletion("trop_test", two), "grant once");
  Check(HomeDecor.Stock("trop_idol") == before + 1, "idol +1");
  ```
  Test lưu rồi trả lại số lượng ruby và stock decor như cũ.
- [ ] **Step 2:** Eval → FAIL.
- [ ] **Step 3:** Viết overload `FieldChest.Init`, `ExploreRewards`, dòng `HomeDecor.Defs`, sprite `trop_idol` và sinh rương trong `ExploreRegion`.
- [ ] **Step 4:** Eval → `PASS`.
- [ ] **Step 5 (Play Mode):** mở 2 rương, kiểm tra túi và banner. Vào lại vùng → "EMPTY". Bằng eval đặt flag 9 secret rồi tự tìm cái thứ 10 → banner hoàn thành, decor `trop_idol` có trong kho Home, gọi lại không trả thêm.
- [ ] **Step 6:** Khôi phục PlayerPrefs. Commit: "Fill Tropical secrets with rare-loot chests and a completion reward."

### Task 7: Quái đổi màu và boss nhỏ mới

**Files:**
- Create: art boss trong `Assets/Art/Rebuild/R2C/Monsters/` (sheet + `.meta`), `Assets/Editor/R2CTropicalBossSetup.cs` (menu `Game01/R2C/Tropical Boss Import`, theo mẫu `R2CPhase5CyclopsSetup.cs`: tạo animator controller, thêm `R2CMonsterDef` vào `Resources/R2C/R2CMonsterRoster`)
- Modify: `Assets/Scripts/Enemy/EnemySpawner.cs` `SpawnCampMob` (dòng 328–360), `Assets/Scripts/World/WorldContent.cs` (dòng item mới), `Assets/Scripts/Progression/Gear.cs` (dòng `Equipment` mới), `Assets/Scripts/World/Explore/ExploreRegion.cs` (sinh boss), `Tropical_Layout.txt` (`boss`, palette quái)
- Test: `Assets/Editor/TropicalFieldTests.cs`

**Interfaces:**
- Consumes: `ExploreBossSpec`, `ExploreLedger.TryClaimBossGear`.
- Produces:
  - Item `new ItemDef { id = "trop_warden_charm", displayName = "Warden Charm", kind = ItemKind.Equipment, stack = 1, equipSlot = "accessory" }` và `new GearStat { id = "trop_warden_charm", power = 6, maxHp = 30 }`. Mạnh hơn `basic_charm` (5/20) một chút, đúng spec "trong khoảng món hiện có".
  - `SpawnCampMob`: khi `boss == true` **và** roster có def đúng `mob` (không phải họ Goblin), dùng def đó với `hp`/`damage` của def nhân `Mathf.Max(1f, level / 3f)`, label là `def.label`, gắn `R2CBossMark` và cấu hình telegraph/slam như Cyclops nếu def có. Mọi trường hợp khác giữ nguyên nhánh `"Goblin Chief"` hiện tại, để Camp không đổi.
  - Boss sinh từ `ExploreRegion` (không qua `BossArea`, vì `BossArea` hiện chỉ tìm prefix Cyclops, xem `WorldActivities.cs:188`). Đây là chỗ lệch nhỏ so với spec 6.4, đã ghi lại. Khi `Health.Died`: nếu `ExploreLedger.TryClaimBossGear(RegionId)` thì `WorldSave.AddItem("trop_warden_charm", 1)` và `RewardBanner.Show`. Vào lại vùng thì boss xuất hiện lại.
  - Quái thường: palette nhiệt đới bằng `SpriteRenderer.color` hoặc material swap trên quái spawn từ map `"Tropical"`. Không sửa sheet gốc.

- [ ] **Step 1 (cổng duyệt art):** vẽ **một khung mẫu** boss (idle, hướng xuống) kèm 1 khung đòn có báo trước, cạnh Dryad và Cyclops để so cỡ. Lưu `Docs/WorldArt/Tropical/boss_candidate_v1.png`, gửi người dùng, **dừng chờ duyệt** cả hình lẫn tên boss.
- [ ] **Step 2: Viết test lỗi** `BossGearRow`:
  ```csharp
  Check(Gear.SlotOf("trop_warden_charm") == "accessory", "gear slot");
  var g = System.Array.Find(Gear.Equipment, e => e.id == "trop_warden_charm");
  Check(g.power == 6 && g.maxHp == 30, "gear stats");
  ```
- [ ] **Step 3:** Eval → FAIL. Thêm 2 dòng item và gear. Eval → `PASS`.
- [ ] **Step 4:** Làm đủ sheet boss (idle/walk/attack/hurt/death, 4 hướng như quái R2C), viết `R2CTropicalBossSetup`, chạy menu import, kiểm tra roster có def mới.
- [ ] **Step 5:** Sửa `SpawnCampMob`, sinh boss trong `ExploreRegion`, áp palette quái thường.
- [ ] **Step 6 (Play Mode):** vào Camp → Goblin Chief vẫn như cũ. Vào Tropical → quái đổi màu, boss có thanh máu và đòn báo trước. Hạ boss → nhận Warden Charm một lần, trang bị được. Ra vào lại → boss xuất hiện lại, hạ lần hai không trả charm.
- [ ] **Step 7:** Khôi phục PlayerPrefs. Commit: "Add the Tropical boss, its charm and tropical mob tints."

### Task 8: Mở khóa sau ải 5 Goblin Camp và số bí mật trên bản đồ

**Files:**
- Modify: `Assets/Scripts/World/WorldFoundation.cs` (dòng `region_tropical` 203 → `unlock = "goblin_camp_clear"`; thêm `public static bool FieldUnlocked(string regionId)`), `Assets/Scripts/World/WorldNavigator.cs` (`ShowField` từ chối khi khóa), `Assets/Scripts/World/WorldServices.cs` (`ShowRegion`/`ShowFieldEnter` dòng 961–995)
- Test: `Assets/Editor/TropicalFieldTests.cs`

**Interfaces:**
- Produces: `WorldFoundation.FieldUnlocked(regionId)`: `"always"` → true. `"goblin_camp_clear"` → `DungeonProgress.StageCleared(<chỉ số Goblin Camp>, 5)`. Chỉ số tra trong `DungeonCatalog.cs`, khai báo thành `public const int GoblinCampDungeon` trong `WorldFoundation`, không viết số trần.
- `ShowField(zoneId)`: nếu region của field bị khóa thì `Flash("CẦN QUA ẢI 5 GOBLIN CAMP")` và không đổi vùng.
- `ShowFieldEnter`: khi khóa, nút ENTER thành dòng `"KHOÁ · QUA ẢI 5 GOBLIN CAMP"`. Khi mở và map có layout, hiện thêm `"BÍ MẬT x/10"`, đếm bằng `ExploreLedger.FoundCount` trên dữ liệu parse từ layout.

- [ ] **Step 1: Viết test lỗi** `LockedFieldRefused`, lưu rồi trả lại `dg.cleared.<n>`:
  ```csharp
  DungeonProgress.SetCleared(WorldFoundation.GoblinCampDungeon, 4);
  Check(!WorldFoundation.FieldUnlocked("region_tropical"), "locked at 4");
  Check(WorldFoundation.FieldUnlocked("region_frozen"), "others always");
  DungeonProgress.SetCleared(WorldFoundation.GoblinCampDungeon, 5);
  Check(WorldFoundation.FieldUnlocked("region_tropical"), "open at 5");
  ```
- [ ] **Step 2:** Eval → FAIL. Viết `FieldUnlocked`, chặn trong `ShowField`, sửa 2 trang bản đồ. Eval → `PASS`.
- [ ] **Step 3 (Play Mode):** ở mức 4 ải, trang Tropical hiện dòng khóa, gọi thẳng `ShowField("zone_field_tropical")` bằng eval cũng không vào được. Ở mức 5 ải, ENTER hiện kèm "BÍ MẬT x/10". Chụp ảnh cả hai.
- [ ] **Step 4:** Khôi phục PlayerPrefs. Commit: "Open Tropical Field after Goblin Camp stage 5 and show secret progress on the map."

### Task 9: Kiểm tra toàn vùng và báo cáo

**Files:**
- Create: `Docs/WorldArt/Tropical/TROPICAL_FIELD_REPORT.md`

- [ ] **Step 1:** Eval `TropicalFieldTests.Run()` → `PASS`. Chạy lại `PetRulesTests.Run()` và các test đã có liên quan tới gear/dungeon trong `Assets/Editor` → ghi kết quả thật.
- [ ] **Step 2:** Ảnh Camp so với ảnh nền ở Task 1 → giống hệt.
- [ ] **Step 3:** Chơi trọn từ save đã sao lưu: mở khóa → vào → tìm đủ 10 bí mật → mở 10 rương → hạ boss → thưởng hoàn thành → lưu, thoát Play, vào lại → mọi thứ giữ nguyên. Thử bằng phím thật nếu chạy được, không thì ghi NOT_RUN.
- [ ] **Step 4:** Viết báo cáo tối đa khoảng 8 dòng: cái gì đã vào Unity, cái gì chưa, VERIFIED/FAILED/NOT_RUN/BLOCKED kèm bằng chứng. Khôi phục PlayerPrefs.
- [ ] **Step 5:** Commit báo cáo. Chuyển sang `superpowers:verification-before-completion` rồi `superpowers:finishing-a-development-branch`.
