# Chi tiết 4 — Contract logic cho Cursor (nông trại / ao / luống rau)

Trạng thái: **ĐỀ XUẤT, chờ người dùng duyệt**. Art và UI: `FARM_POND_SPEC.md`. Mockup: `MOCK_FARM_*.png`.
Claude không sửa logic, giá hay save. Cursor không sửa art hoặc layout UI ngoài những hook nêu dưới đây.
Định dạng save **giữ nguyên**: `gw.v1.home.land`, `gw.v1.home.water`, `gw.v1.home.layout`, `gw.v1.home.stock.*`.

## F1. Đồ cũ `pond` / `garden` / `coop` trong TRANG TRÍ (an toàn save)

Các hệ đang phụ thuộc vào những piece này:
- `HomeLayout.Has("pond")`: vịt, câu cá đêm (`DayNight`), `HomeLife`, `HomeAnimals`.
- `Has("garden")`: `HomeFarm.Spawn`.
- `Has("coop")`: `HomeAnimals`.

Quy tắc:
1. **Không xoá** entry trong layout, không xoá key stock, không đổi `HomeDecor.Defs` (index đang dùng cho mảng stock của undo).
2. **ĐÃ LÀM (Claude, 2026-10-30):** danh sách thẻ TRANG TRÍ (`BuildMode` tab 1, `_decorList`) luôn bỏ qua `pond`, `garden`, `coop` (`BuildMode.IsLegacyDecor`).
3. Đổi so với bản đề xuất: thẻ ẩn **cả khi `Stock > 0`**.
   - Lý do: save thật đang có tồn kho pond 5 / garden 5 / coop 6, nên quy tắc cũ "hiện khi còn kho" vẫn để lộ đúng lỗi người dùng phàn nàn.
   - Key stock **giữ nguyên**. **Cursor quyết định sau:** quy đổi tồn kho này (ví dụ hoàn gỗ/đá, hoặc thành ô `HomeLand`) hay cứ để nguyên.
4. Piece cũ đã đặt vẫn chọn được, dời được, cất được như trước. Không tự migrate sang `chuong_ga` hay ô `HomeLand` trong đợt này.
5. Phần lọc thẻ (2–3) là UI, Claude làm trong `BuildMode.ShowUi` nếu người dùng duyệt. Cursor chỉ cần xác nhận không có chỗ nào khác đọc `_decorList`.

## F2. Đào / tô theo vùng (API mới trong `HomeLand`)

```csharp
public struct AreaPlan { public List<Vector2Int> ok; public List<Vector2Int> blocked; public List<string> why; public int ore; }
public static AreaPlan PlanArea(Brush brush, RectInt cells);          // chỉ đọc; why[i] dùng cùng chuỗi với Check()
public static bool PaintArea(Brush brush, IList<Vector2Int> cells, out int oreSpent);
```

- `PlanArea` dùng chung luật với `Check` từng ô nhưng **không** kiểm tra tiền theo từng ô. `ore = ok.Count * DigOre` (chỉ cọ Dig, cọ khác bằng 0).
- `PaintArea` là nguyên tử: một `WorldTx`, ghi land và water một lần, trừ đá một lần.
  - Thiếu đá thì trả về `false` và không đổi gì.
  - Ô nào hết hợp lệ giữa lúc plan và lúc paint thì bỏ qua và không tính tiền.
- Trần vùng: tối đa **8×8 = 64 ô** mỗi lần (hằng số `AreaCap`). Vượt trần thì UI kẹp khung lại.
- Cọ Grass bọc vùng nước: giữ luật hiện tại, không hoàn đá. Đá chỉ được hoàn qua F5.

## F3. Cỡ cọ

- `BuildMode.LandSize { One, Two, Rect }`, mỗi cọ nhớ riêng (không lưu save, chỉ trong phiên). Mặc định Dig = Rect, các cọ khác = One.
- `Two`: mỗi bước nét lấy các ô `floor(cursor - 0.5) + {(0,0),(1,0),(0,1),(1,1)}`, sau đó đi theo luồng `YardHand.PaintStroke` như cũ (nhiều ô mỗi bước).
- Hook cho UI: `BuildMode.SetLandSize(LandSize)` và getter `LandSizeOf(LandPick)`.

## F4. Luồng kéo vùng (`LandSize.Rect`) trong `YardHand`

1. Nhấn xuống (tab ĐẤT, đã chọn cọ, Rect): ghi `AreaStart = cell`.
2. Kéo: cập nhật `AreaEnd`. UI đọc `YardHand.PendingArea` (`RectInt`) và `YardHand.PendingPlan` (`AreaPlan`) để vẽ ghost.
3. Thả tay: chuyển sang `Mode.AreaPending`. Lúc này chưa đổi save.
4. Xác nhận và huỷ:
   - `YardHand.ConfirmArea()`: gọi `PaintArea`, đẩy **một** bước undo (F5), rồi rebuild.
   - `YardHand.CancelArea()`: bỏ vùng.
   - ESC, chạm ra ngoài, đổi tab hoặc đổi cọ đều coi là huỷ.
5. Hai ngón tay hoặc pan camera: không bắt đầu vùng (giữ luật cử chỉ hiện tại).
6. Phím PC: ENTER → `ConfirmArea`, ESC → `CancelArea`, `[` / `]` → đổi `LandSize`.

## F5. Hoàn tác phải hoàn đá (bug hiện tại)

- `YardHand.Step` thêm `int ore`, là số đá đã trừ trong bước đó (nét Dig, vùng Dig).
- `Undo()`, nhánh `step.land`: sau `HomeLand.WriteSave(a, b)`, cộng lại `ore` vào `WorldSave` trong **cùng** transaction. Hiện tại water được trả về nhưng đá mất luôn.
- Một nét, hoặc một vùng đã xác nhận, là một bước undo.

## F6. Bỏ xác nhận theo từng ô

- `BuildMode.PaintLand` / `SpendConfirm("dig")`: không hỏi lại cho từng ô.
  - Rect: nút ✓ chính là bước xác nhận.
  - One / Two: chỉ hỏi một lần ở ô đầu tiên của mỗi nét. Các ô sau trong cùng nét đào luôn, cho tới khi hết đá; hết đá thì dừng nét và báo "THIEU DA".

## F7. Hook chỉ đọc cho phần art ao

- `HomeLand.WaterVerts` trả `IReadOnlyCollection<Vector2Int>`, dùng để Claude bake ao thật.
- `HomeLand.VertsWith(IEnumerable<Vector2Int> extraCells)` trả `HashSet` **bản sao** có thêm các đỉnh của ô dự kiến, dùng cho bản xem trước khi kéo. Không đụng `_verts`.

## F9. Lỗ hổng: đào được dưới công trình (phát hiện khi test, 2026-10-30)

- `HomeLand.Check` chỉ kiểm tra piece trong `HomeLayout` (cộng `FixedBlock` và `HomeClear`), không kiểm tra site của `BuildMode`.
- Vì vậy vẫn đào được nước dưới công trình `chuong_ga`. Ảnh: `Docs/UI/screens_runtime/FARM_pond_v2_9x16.png`, chuồng gà đứng trên mặt ao thử.
- Cần thêm: ô chồng lên vùng chân của bất kỳ site `BuildMode` nào (đang xây hoặc đã xong) thì trả về "VUONG DO KHAC".

## F8. Test Cursor cần thêm (EditMode)

- `PlanArea`: đếm đúng ô hợp lệ và ô bị chặn; khi có ô bị chặn thì phần còn lại vẫn hợp lệ.
- `PaintArea` nguyên tử: thiếu đá thì save và đá không đổi; đủ đá thì trừ đúng `ok.Count`.
- Undo sau vùng Dig: water về như cũ **và** đá được hoàn đủ.
- Lọc TRANG TRÍ: có `pond` trong layout và stock 0 thì không hiện thẻ, `Has("pond")` vẫn true. Stock 1 thì thẻ hiện, nhãn "CU".
- Save cũ (land, water, layout có pond/garden/coop) load không lỗi, không mất piece.

## Claude làm sau khi duyệt (không đụng logic)

- `HomeDistrict.BuildWater`: bake ao v2 cùng các sprite lấp lánh, dùng F7.
- `BuildUxView` / `BuildMode.ShowUi`:
  - Hàng cỡ cọ, ghost vùng kèm xem trước, chip tổng đá, thanh ✓/✕, toast sau khi đào, viền nhấp nháy nút LUI.
  - Lọc thẻ TRANG TRÍ (F1.2–3).
  - Đổi nhãn "CO" thành "LAP CO". Chuỗi này nằm trong `HomeLand.BrushNames[3]` (file của Cursor), nên Cursor đổi; enum `Brush.Grass` giữ nguyên.
- Các phần UI phụ thuộc F2–F6 chỉ nối khi Cursor đã merge xong những API đó. Trước lúc đó UI ẩn hàng cỡ cọ.
