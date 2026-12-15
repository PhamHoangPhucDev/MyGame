# Build UX v2: contract logic cho Cursor

Đi kèm `BUILD_UX_V2_SPEC.md`. **Chờ chủ dự án duyệt spec** trước khi làm. Claude chỉ làm UI/hiển thị và sẽ gọi đúng các API dưới đây; nếu tên khác, ghi lại ở cuối file này.
Mức ưu tiên: **P0** cần cho bản UI đầu tiên dùng được, **P1** nên có, **P2** sau.

## C1 (P0). Vị trí ghost độc lập con trỏ ("aim")

Lỗi hiện tại: `HomeDecor.CursorRaw()` lấy vị trí chuột/ngón mới nhất, kể cả trên nút UI, nên bấm TICK đặt đồ dưới nút TICK.

```csharp
public static class BuildAim {
    public static bool Active { get; }          // đang cầm ghost / đang dời
    public static Vector2 Local { get; }        // Home-local, đã snap ô
    public static void Set(Vector2 local);      // UI/YardHand gọi khi kéo ghost hoặc chạm ô trống
    public static void Clear();
}
```
- `HomeDecor.Cursor()/CursorRaw()`, `BuildMode.Aim()`, `TryPlace`, `TryMove`, `Paint`, `PaintGhost` dùng `BuildAim.Local` khi `Active`.
- Con trỏ trên UI (`HomeDecor.PointerOverUi`) **không** cập nhật aim.
- PC: rê chuột ngoài UI vẫn cập nhật aim (giữ cảm giác hiện tại).
- Cảm ứng: aim chỉ đổi khi kéo bắt đầu trên ghost (vùng chân + 1 ô) hoặc chạm 1 ô trống. Khi kéo, aim = điểm ngón + (0, 1.5) ô.

## C2 (P0). Hỏi lý do và tìm ô trống

```csharp
public static string BuildMode.WhyAt(int defIndex, Vector2 local);   // "" = đặt được. Gộp level, tiền, Taken, Fit
public static bool BuildMode.FindSpot(int defIndex, Vector2 near, out Vector2 local);
public static bool HomeDecor.FindSpot(string id, Vector2 near, out Vector2 local);  // dùng Check
public static string HomeDecor.CellWhy(string id, Vector2 pos, Vector2Int cell); // P2: lý do theo từng ô chân, "" = ô ổn
public static Rect BuildMode.FootOf(int defIndex, Vector2 local);    // để vẽ ô chân công trình
```

## C3 (P0 chọn/info, P1 dời/xoay/tăng tốc). Công trình đã đặt

```csharp
public static int BuildMode.SiteCount { get; }
public struct SiteView { public string id, name; public Vector2 local; public bool done, flip, free; public float progress; public float secondsLeft; public int skipCoins; }
public static SiteView BuildMode.GetSite(int i);
public static int BuildMode.FindSite(Vector2 local);        // có sẵn
public static bool BuildMode.MoveSite(int i, Vector2 local); // kiểm Fit, giữ tiến độ; nhà gỗ nằm trên móng thì trả Fail
public static bool BuildMode.FlipSite(int i);
public static bool BuildMode.SkipSite(int i, bool confirm = false); // như Skip nhưng theo site
public static bool BuildMode.RemoveSite(int i, bool confirm);       // public hoá; confirm=false chỉ Arm SpendConfirm "GO ...? HOAN ..."
```
- `YardHand.Selected` hiện chỉ chọn decor. Cần thêm `YardHand.SelectedSite` (-1 khi không) để chạm công trình cũng chọn được; `Selected` và `SelectedSite` loại trừ nhau.
- Cất kho công trình: **không** (công trình không có kho). Chỉ GỠ với hoàn tài nguyên theo luật hiện tại (owner quyết tỉ lệ).

## C4 (P1). Event phản hồi

```csharp
public static event System.Action<BuildFx> BuildMode.Fx;
public struct BuildFx { public BuildFxKind kind; public string id; public Vector3 world; public int wood, ore, coins, stock; }
public enum BuildFxKind { Placed, Moved, Flipped, Stored, Removed, Skipped, Denied, LandStroke }
```
Phát sau khi commit thành công (hoặc khi bị từ chối, `Denied` + lý do qua `WorldServices`). UI dùng để phát bụi, số bay, âm thanh, rung.

## C5 (P1). Hoàn tác nhiều cấp

```csharp
public static bool YardHand.CanUndo { get; }
public static int YardHand.UndoDepth { get; }   // tối đa 10
public static void YardHand.Undo();             // có sẵn, mở rộng
public static bool YardHand.CanRedo { get; }    // P2
public static void YardHand.Redo();             // P2
```
Ghi các bước: nét đất, đặt/dời/xoay/cất decor. Hoàn tác đặt decor = trả lại kho. Không hoàn tác thao tác tốn xu (tăng tốc) hoặc gỡ công trình. Stack xoá khi thoát chế độ xây.

## C6 (P1). Bộ đếm nét

```csharp
public static bool YardHand.Stroking { get; }
public static int YardHand.StrokeCells { get; }     // số ô đã đổi trong nét hiện tại
public static int YardHand.StrokeOre { get; }       // chi phí đá của nét (0 nếu miễn phí)
public static IReadOnlyList<Vector2Int> YardHand.StrokeList { get; } // để tô viền vàng
```

## C7 (P1). Zoom camera

```csharp
public float CameraFollow.Zoom { get; set; }       // 1 = hiện tại; kẹp 0.75..1.5; giữ trong bounds
public void CameraFollow.ZoomAt(float factor, Vector2 screenPivot);
```
- `YardHand.Tick`: pinch 2 ngón (khoảng cách đổi) và `Mouse.scroll`. Không zoom khi con trỏ trên UI (cuộn danh sách thẻ).
- Thoát chế độ xây: trả Zoom về 1 (cùng chỗ `ClearPan`).
- Pan bàn phím WASD/mũi tên khi `BuildMode.IsOpen` (hero không đi lúc này, hoặc ghi rõ nếu muốn hero vẫn đi).

## C8 (P0). Reset static `YardHand`

Thêm `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` gọi `Reset()` + `_bar = null`. Đã thấy `Selected` cũ còn khi vào Play lần sau (Enter Play Mode Options không reload domain).

## C9 (P0). Một lần xác nhận khi đặt

Bỏ `SpendConfirm` trong `BuildMode.TryPlace` (công trình) và `HomeDecor.TryPlace` (decor): ✓ trên ghost đã hiện giá. Giữ xác nhận cho: tăng tốc (xu), đào ao (UI hiện "✓ [d]1" là bước xác nhận, có thể bỏ popup), gỡ công trình.

## C10 (P1). Phím tắt PC

| Phím | Việc |
|---|---|
| B | vào/thoát (có) |
| E, Enter, Space | ✓ |
| R | xoay ghost / vật đang chọn |
| Esc | lùi 1 bước (có) |
| M | dời vật đang chọn |
| Delete, Backspace | cất (decor) / gỡ (công trình, có xác nhận) |
| I | thông tin |
| F | tăng tốc |
| Z / Ctrl+Z, Ctrl+Y | hoàn tác / làm lại |
| Tab, Shift+Tab | đổi tab |
| 1–9 | thẻ thứ n (hiện 1–4) |
| WASD / mũi tên | pan khi đang xây |
| Chuột phải nhấp (không kéo) | huỷ ghost / bỏ chọn; chuột phải kéo = pan (có) |

Sửa hint "XOA RMB" ở tab Đất (RMB không xoá) — phần chữ này Claude sửa.

## C11 (P0). Chạm chọn trong tab Công trình

`YardHand.Tick` nhánh `Watch`: chạm công trình → `SelectedSite`; kéo bắt đầu trên vật đang chọn → vào dời (aim = vật), không pan.
Tab GỠ: chạm chỉ **đánh dấu** vật (`YardHand.RemoveAim`), xoá thật khi gọi `YardHand.ConfirmRemove()` từ nút ✖ (thay "thả tay trên đồ để cất", nguyên nhân sự cố mất nhà).

---

## Ghi chú nối (Claude, 2026-10-30, UI đã làm)

Spec đã được duyệt. File UI: `Assets/Scripts/UI/BuildUxView.cs` (mới), phần UI của `BuildMode.cs` (`ShowUi`, `MakeCard`, `ShowCard`, `RefreshUi`, `WatchSites`), màu tô chọn trong `HomeDecor.Paint/SetHover`. Icon: `Resources/World/HomeDistrict/Build/Ux/BD_Ux_*.png`. Luật đặt, giá, save: không đổi (chỉ tách `BuildMode.FootSize(def)` từ `Fit`, cùng giá trị).

Claude đọc các giá trị sau (internal, chỉ để hiển thị): `BuildMode.GhostWhy`, `GhostShown`, `GhostBounds`, `GhostLocal`, `GhostFoot`, `SheetCollapsed`, `Driver.Panel`, event `BuildMode.SiteFx`. Cursor có thể thay chúng bằng API của contract, nhưng giữ cho đến khi Claude nối lại.

| Chỗ chờ | File / hàm | Khi có API thì |
|---|---|---|
| C1 | `BuildUxView.OnTick` (TODO(C1)) | ✓ vẫn gọi `YardHand.Confirm()`; khi có `BuildAim`, con trỏ trên nút sẽ không còn kéo ghost theo |
| C2 | `BuildUxView.PaintFoot` (TODO(C2)) | đổi sang tô từng ô với `CellWhy` / `FootOf`; bỏ `BuildMode.FootSize` khỏi UI |
| C3 / C11 | `BuildUxView.PaintMenu` (TODO(C3/C11)) | thêm menu công trình: DỜI `MoveSite`, XOAY `FlipSite`, GỠ `RemoveSite(i,false)`, INFO `GetSite`, » `SkipSite` |
| C4 | `BuildMode.WatchSites`, `BuildUxView.WatchPieces` | thay việc so sánh danh sách bằng event `BuildMode.Fx` (vị trí và số chính xác, có cả dời/xoay) |
| C5 | nút LUI trong header (`_undoBtn`, TODO(C5)) | xám khi `!YardHand.CanUndo`; hiện ở mọi tab |
| C6 | chưa hiển thị | chip "+N DUONG DAT" cạnh con trỏ + viền vàng ô trong nét |
| C7 | nút ⌖ đã dùng `CameraFollow.ClearPan()` | thêm zoom pinch/con lăn (không có nút UI riêng) |
| C9 | ✓ hiện tại cần bấm 2 lần (lần 2 = xác nhận `SpendConfirm`) | bỏ bước 2 thì ✓ đặt ngay |
| C10 | keycap trên menu chọn chưa hiện | hiện M / R / DEL / I khi có phím |

Thanh TICK/HUY/DOI cũ của `YardHand.EnsureBar` vẫn được tạo nhưng bị ẩn bằng `CanvasGroup` (alpha 0, không nhận click). Cursor có thể xoá `EnsureBar` khi tiện.

Thay đổi so với mockup: bỏ thanh trên (top bar) vì đè lên HUD vùng (thẻ hero, bảng "O: Nha o", xu, bảng nhà). Nút **XONG** và **LUI** nằm ở header sidebar/sheet; tài nguyên vẫn xem trên chip giá của thẻ và HUD xu.
