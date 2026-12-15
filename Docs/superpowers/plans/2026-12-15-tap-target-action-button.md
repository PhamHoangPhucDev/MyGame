# Chạm chọn mục tiêu + nút R đổi theo hành động: kế hoạch thực hiện

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Chạm vào một `WorldInteractable` để chọn (mũi tên xanh trên đầu, hero tự đi tới bằng A* trên lưới tạm); khi trong tầm, nút R đổi sang icon hành động và bấm R thì tương tác; không có mục tiêu thì R là nút đánh; bỏ UseButton.

**Architecture:** `LocalWalkGrid` (thuần, dựng lưới chặn quanh hero và đích) cấp lưới cho `AutoWalk` đã mở rộng để đi theo lưới bất kỳ. `TapTarget` (MonoBehaviour tự khởi động) giữ mục tiêu đã chọn, đọc chạm, áp luật bỏ chọn, điều khiển mũi tên. `SkillHotbarUI` hỏi `TapTarget` + `SpendConfirm` + `HomeFarm` để chọn chế độ nút R; `WorldNavigator` ưu tiên mục tiêu đã chọn khi có lệnh tương tác từ cảm ứng.

**Tech Stack:** Unity 6000.3.26f1, C#, Input System 1.20 (`Touchscreen`, `Mouse`), uGUI, Physics2D. Test kiểu project: lớp tĩnh trong `Assets/Editor/*Tests.cs`, `Run()` trả `"PASS"`, chạy bằng `unity command --project-path <proj> eval_file` (gọi `GameplayPrototype.<X>Tests.Run()`).

**Spec:** `Docs/superpowers/specs/2026-12-15-tap-target-action-button-design.md`

## Global Constraints
- Không đổi package, Unity, render pipeline, scene, prefab, GUID/.meta có sẵn. UI dựng bằng code như hiện tại.
- Landscape 16:9 duy nhất.
- Phím E (vật gần nhất) và phím R trên bàn phím (đánh) giữ nguyên.
- Tắt chạm chọn khi `BuildMode.IsOpen` hoặc `HomeFarm.Active`. Không chọn quái.
- Luật bỏ chọn: (1) cần điều khiển/WASD khi đang tự đi → dừng + bỏ chọn; (2) đã tới rồi đi xa > 2 × `Radius` → bỏ chọn; (3) chạm đất trống → bỏ chọn, chạm mục tiêu khác → đổi; (4) bị đánh không bỏ chọn; đổi khu / mục tiêu tắt hoặc bị xoá / hero chết → bỏ chọn.
- Không có đường: `Flash("KHÔNG CÓ ĐƯỜNG")` như `AutoWalk.Go`.
- Mũi tên: sprite pixel gốc của game, tông xanh, không dùng art từ ảnh mẫu.
- Báo kết quả tiếng Việt; ghi PASS/FAIL/NOT TESTED đúng sự thật.

## Review Focus
- Chạm lên nút UI / cần điều khiển / thanh skill: không được chọn hay bỏ chọn gì (test `TapOverUiIgnored` ở Task 2).
- Ngón kéo (vuốt camera, kéo cần) không phải cú chạm: không chọn (test `DragIsNotTap` ở Task 2).
- Mục tiêu bị Destroy hoặc tắt khi đang chọn/đang đi: bỏ chọn, không lỗi null (test `DestroyedTargetClears` ở Task 2).
- Đích nằm trong collider của chính NPC (ô đích bị chặn): vẫn có đường tới ô mở gần nhất (test `GoalInsideTargetCollider` ở Task 1).
- Bấm R lúc mục tiêu đã chọn nhưng chưa vào tầm: R vẫn là nút đánh, không tương tác từ xa (test `ModeAttackUntilInRange` ở Task 3).

---

### Task 1: Lưới tạm và AutoWalk đi theo lưới bất kỳ

**Files:**
- Create: `Assets/Scripts/World/LocalWalkGrid.cs`
- Modify: `Assets/Scripts/World/AutoWalk.cs` (`Go`, `Begin`, `Update`)
- Test: `Assets/Editor/TapTargetTests.cs` (tạo mới; Task 2, 3 thêm vào)

**Interfaces:**
- Produces:
  - `public struct LocalWalkGrid { public Vector2 origin; public float cell; public int nx, ny; public bool[] blocked; public bool WorldToCell(Vector2 w, out Vector2Int c); public Vector2 CellToWorld(Vector2Int c); }`
  - `public static LocalWalkGrid LocalWalkGrid.Build(Vector2 from, Vector2 to, System.Func<Vector2, bool> isBlocked, float cell = 0.5f, float margin = 3f)`: khung bao `from`/`to` nới `margin`, ô `i` bị chặn khi `isBlocked(tâm ô)`; ô chứa `from` luôn mở.
  - `public static System.Func<Vector2, bool> LocalWalkGrid.PhysicsBlocker(Collider2D[] ignore, float cell)`: `Physics2D.OverlapBox` kích thước `cell*0.8`, chỉ tính collider không phải trigger, bỏ qua `ignore` và collider gắn tag `Player`.
  - `public static bool AutoWalk.GoLocal(Vector2 goal, float stopRadius, Collider2D[] ignore)`: dựng lưới bằng hai hàm trên, A* bằng `FindPath`, đi tới khi cách `goal` ≤ `stopRadius`. Không có đường: `Flash("KHÔNG CÓ ĐƯỜNG")`, trả false.
  - `AutoWalk.Active`, `AutoWalk.LastStop`, `AutoWalk.Stop()` giữ nguyên ý nghĩa; `LastStop == "player"` khi người chơi giành điều khiển.

- [ ] **Step 1: Viết test thất bại trong `TapTargetTests`**: `GridOpenFieldPath` (không chặn → có đường, ô đầu = ô của `from`, ô cuối = ô của `to`); `GridWallDetour` (`isBlocked` chặn dải x∈[1,1.5], y∈[-2,2] giữa (0,0) và (3,0) → đường không đi qua ô chặn, có đi vòng); `GoalInsideTargetCollider` (đích nằm trong ô bị chặn → `FindPath` vẫn trả đường tới ô mở kề đích); `StartCellAlwaysOpen` (`isBlocked` luôn true → ô chứa `from` vẫn mở); `CellRoundTrip` (`CellToWorld(WorldToCell(p))` cách `p` ≤ `cell*0.71`). `Run()` gọi lần lượt, trả `"PASS"`.
- [ ] **Step 2: Chạy, xác nhận lỗi biên dịch** (`LocalWalkGrid` chưa có): `unity command --project-path "<proj>" recompile` → báo lỗi CS0246.
- [ ] **Step 3: Viết `LocalWalkGrid`** theo Interfaces.
- [ ] **Step 4: Mở rộng `AutoWalk`**: `Begin` nhận `List<Vector2>` điểm thế giới; cờ `_local` để `Update` bỏ kiểm `CampMap.IsOn/LiveId` khi `_local`, thay bằng `WorldNavigator.Instance.Current` không đổi so với lúc bắt đầu; `_goal`/`GoalReach` dùng `stopRadius` khi `_local`. `Go` cũ giữ hành vi và `AreaTrack.PlaceFlag`; `GoLocal` không đặt cờ map.
- [ ] **Step 5: Chạy test**: `eval_file` với `return GameplayPrototype.TapTargetTests.Run();` → `PASS`; `GameplayPrototype.MapTravelTests.Run()` → `PASS` (A* cũ không đổi).
- [ ] **Step 6: Commit** `git add Assets/Scripts/World/LocalWalkGrid.cs* Assets/Scripts/World/AutoWalk.cs Assets/Editor/TapTargetTests.cs*` — "Local walk grid and AutoWalk.GoLocal for tap-to-walk."

### Task 2: TapTarget: chọn, tự đi, bỏ chọn, mũi tên xanh

**Files:**
- Create: `Assets/Scripts/World/TapTarget.cs`
- Create: `Assets/Resources/UI/Interact/IC_TargetArrow.png` (+ .meta: Point, không nén, PPU 16, pivot dưới giữa), sprite pixel ~9×8 px xanh (#3FA9F5 viền #1B4F8A), vẽ bằng code/PS script trong `Docs/UI/tools/` như các icon trước
- Modify: `Assets/Scripts/World/WorldNavigator.cs` (nhánh `touchUse`, xoá chọn khi `Show(zone)`)
- Test: `Assets/Editor/TapTargetTests.cs`

**Interfaces:**
- Consumes: `AutoWalk.GoLocal`, `AutoWalk.Active`, `AutoWalk.LastStop`, `AutoWalk.Stop()` (Task 1).
- Produces:
  - `public class TapTarget : MonoBehaviour` tự khởi động bằng `[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]`, reset static ở `SubsystemRegistration`.
  - `public static WorldInteractable Selected { get; }`, `public static bool InReach` (đã chọn và `Selected.InRange(hero)`), `public static void Select(WorldInteractable t)`, `public static void Clear()`.
  - Hàm thuần để test: `public static bool IsTap(float heldSeconds, float movedPx)` (≤ 0.35 s và ≤ 18 px); `public static WorldInteractable PickAt(Vector2 world, IList<WorldInteractable> all, float maxDist = 0.9f)` (gần nhất có `isActiveAndEnabled && Seekable`, bỏ thứ có `EnemyController` ở cha); `public static bool ShouldDrop(bool alive, bool arrived, float dist, float radius, bool playerTookOver)` (`alive` = mục tiêu còn bật và hero còn sống; true khi `!alive`, hoặc `playerTookOver` lúc đang đi, hoặc `arrived && dist > 2*radius`).
- Hành vi: chạm (thả tay) không trên UI (`MobileTouch.OverUi` / `HomeDecor.PointerOverUi`), là `IsTap`, không lúc `BuildMode.IsOpen || HomeFarm.Active || ô chat của PlayerChat đang mở (dùng cờ mở sẵn có, public hoá nếu cần) → `PickAt(điểm chạm)`: có → `Select` + `GoLocal(t.transform.position, t.Radius*0.8f, collider của t)` nếu chưa `InRange`; không → `Clear()`. PC: chuột trái nhấp, cùng luật. Mỗi frame: `ShouldDrop` → `Clear()`; mũi tên đặt tại đỉnh `SpriteRenderer.bounds` của mục tiêu + 0.15, nhấp nhô ±0.1 chu kỳ 1 s, sorting trên NPC.
- `WorldNavigator`: khi `touchUse` và `TapTarget.InReach` → tương tác `TapTarget.Selected` (cùng khối hiện câu trả lời như `nearest`); `Show(zone)` gọi `TapTarget.Clear()`.

- [ ] **Step 1: Viết test thất bại**: `TapThresholds` (`IsTap(0.2f,5f)` true; `IsTap(0.5f,5f)` false); `DragIsNotTap` (`IsTap(0.2f,40f)` false); `PickNearestSeekable` (hai đối tượng cách 0.3 và 0.6 → chọn cái 0.3; cái `Seekable=false` bị bỏ; ngoài 0.9 → null); `DropRules` (`ShouldDrop(false,…)` true; `ShouldDrop(true,true,2.4f,1.15f,false)` true; `ShouldDrop(true,true,2.2f,1.15f,false)` false; `ShouldDrop(true,false,5f,1.15f,true)` true; `ShouldDrop(true,false,5f,1.15f,false)` false); `DestroyedTargetClears` (tạo GameObject có `WorldInteractable`, `Select`, `DestroyImmediate`, gọi tick tĩnh `TapTarget.Validate()` → `Selected == null`); `TapOverUiIgnored` (`TapTarget.AcceptTap(overUi:true, …)` trả false và không đổi `Selected`).
- [ ] **Step 2: Recompile → lỗi thiếu `TapTarget`.**
- [ ] **Step 3: Vẽ và import `IC_TargetArrow.png`** (Point, không nén, PPU 16).
- [ ] **Step 4: Viết `TapTarget`** theo Interfaces; thêm `public static void Validate()` và `internal static bool AcceptTap(bool overUi, float heldSeconds, float movedPx)` dùng cho test.
- [ ] **Step 5: Sửa `WorldNavigator`** như trên.
- [ ] **Step 6: Chạy `TapTargetTests.Run()` → PASS; recompile 0 lỗi.**
- [ ] **Step 7: Commit** — "Tap a world interactable to select it: blue arrow, walk there, drop rules."

### Task 3: Nút R đổi theo hành động, bỏ UseButton

**Files:**
- Modify: `Assets/Scripts/UI/SkillHotbarUI.cs` (`WireAttackHold`, `BuildUseButton`, `UseIcon`, `TickUseButton`, `TickMobileActions`, slot R)
- Test: `Assets/Editor/TapTargetTests.cs`

**Interfaces:**
- Consumes: `TapTarget.Selected`, `TapTarget.InReach` (Task 2); `SpendConfirm.Pending`, `HomeFarm.Active`, `FarmMode.InteractIcon` (có sẵn).
- Produces: `public enum RMode { Attack, Use }`; `public static RMode ModeFor(bool confirmPending, bool farmActive, bool hasTarget, bool inReach)` (Use khi `confirmPending || farmActive || (hasTarget && inReach)`); `static string ActionIcon(WorldInteractable t)` = phần phân loại theo component của `UseIcon()` hiện nay, nhận mục tiêu làm tham số.
- Hành vi: chế độ Use → icon R = `UI_Icon_Confirm` / icon ruộng / `ActionIcon(Selected)`, nhãn phím ẩn; PointerDown ở chế độ Use → `MobileTouch.SetInteractHeld(true)` (không `TryCast`, không `SetSwordHeld`), PointerUp/Exit → `SetInteractHeld(false)`; chế độ Attack → hành vi cũ. Đổi chế độ khi đang giữ R → nhả `SetSwordHeld(false)` và `SetInteractHeld(false)` trước. Xoá `BuildUseButton` và mọi tham chiếu `_useGo`. Áp dụng cả PC lẫn điện thoại.

- [ ] **Step 1: Viết test thất bại**: `ModeAttackByDefault` (`ModeFor(false,false,false,false)==Attack`); `ModeAttackUntilInRange` (`ModeFor(false,false,true,false)==Attack`); `ModeUseInRange` (`ModeFor(false,false,true,true)==Use`); `ModeUseForConfirmAndFarm` (hai trường hợp → Use); `ActionIconTalk` (GameObject chỉ có `WorldInteractable` tên "Lark" → `"UI_Icon_Talk"`).
- [ ] **Step 2: Recompile → lỗi thiếu `ModeFor`.**
- [ ] **Step 3: Sửa `SkillHotbarUI`** theo Interfaces.
- [ ] **Step 4: Chạy `TapTargetTests.Run()` → PASS; recompile 0 lỗi.**
- [ ] **Step 5: Commit** — "R button turns into the selected target's action; drop the separate use button."

### Task 4: Kiểm tra trong Play Mode và các nơi đọc tương tác cảm ứng

**Files:**
- Modify (chỉ khi kiểm tra cho thấy hỏng): `Assets/Scripts/World/Explore/ExploreChest.cs`, `ExploreSecret.cs`, `Assets/Scripts/Level/DungeonFenceMaze.cs`
- Shots: `Docs/WorldArt/Village/shots/tap_*.png` (ngoài `Assets/`)

- [ ] **Step 1: Sao lưu PlayerPrefs qua Unity eval** (dump registry ra file ngoài project), giống lần test xây nhà.
- [ ] **Step 2: Vào Play, ở làng**: gọi `TapTarget.Select(<NPC Lark>)` từ xa → `AutoWalk.Active` true, tới nơi `TapTarget.InReach` true, R ở chế độ Use với `UI_Icon_Talk`; chụp `tap_talk.png`. Đi xa > 2×Radius → R về Attack. `Clear()` → mũi tên ẩn.
- [ ] **Step 3: Rương khám phá / bí mật / mê cung ải**: đọc cách các lớp này lấy mục tiêu; nếu cần `ConsumeInteract` từ nút mà nay không còn hiện (vì không phải `WorldInteractable`), cho chúng vào `ModeFor` qua một cờ `TapTarget.ExternalUse` (bool tĩnh do lớp đó bật khi hero trong tầm) và thêm test `ModeUseForExternal`. Ghi kết quả từng nơi.
- [ ] **Step 4: Console 0 lỗi từ game; dừng Play; so và khôi phục PlayerPrefs ngoài `unity.*`.**
- [ ] **Step 5: Commit ảnh + sửa (nếu có)** — "Tap target play checks and shots."
