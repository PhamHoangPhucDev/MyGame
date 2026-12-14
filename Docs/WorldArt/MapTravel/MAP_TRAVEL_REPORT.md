# Bản đồ và đi lại — báo cáo (Việc 1)

Thiết kế: `Docs/superpowers/specs/2026-12-14-map-travel-design.md`. Kế hoạch: `Docs/superpowers/plans/2026-12-14-map-travel.md`.

## Đã làm
| Phần | Kết quả | File |
|---|---|---|
| Bãi train mỗi map | Đọc từ layout, nhóm theo "home", lấy quái mạnh nhất | `Assets/Scripts/Level/MapGrounds.cs` |
| Đầu quái 16×16 | 8 loại + Unknown, cắt từ khung Idle_Down của quái | `Assets/Resources/UI/MapTravel/Heads/`, `Assets/Scripts/UI/MapHeads.cs` |
| Minimap | Ghim đầu quái mỗi bãi, boss, cổng, NPC | `MiniMapHud.cs` (móc) |
| Bản đồ vùng | Cột "BÃI TRAIN" bên phải; bấm dòng hoặc đầu quái → tự chạy tới | `AreaMapPanel.cs` (móc) |
| Tự chạy | A* 8 hướng, né vật cản; dừng khi bị đánh, khi bấm phím/cần, khi kẹt hoặc đổi map | `Assets/Scripts/World/AutoWalk.cs` |
| NPC Map | Hộp thoại nút to, 6 map; map khóa ghi lý do; miễn phí, đưa tới cổng map | `Assets/Scripts/UI/TravelDialog.cs`, `WorldServices.cs` (móc) |
| Về làng | Chạy ra cổng map → về đứng ngay dưới NPC Map | `Assets/Scripts/Level/CampMap.cs` |
| Bản đồ thế giới | Lục địa (làng giữa + 6 vùng), sương trên map khóa, bấm vùng xem ảnh thu nhỏ, bãi, boss, tài nguyên; chỉ xem, không có nút đi | `Assets/Scripts/UI/WorldAtlasPanel.cs`, `Assets/Resources/UI/MapTravel/Atlas/`, `Assets/Editor/MapTravelBake.cs` |

Công cụ vẽ: `Docs/WorldArt/MapTravel/tools/` (Heads.cs, Atlas.cs). Ảnh xem trước: `Docs/WorldArt/MapTravel/preview/`.

## Test (đã chạy, có log lần này)
- `MapTravelTests.Run` (EditMode): PASS — bãi mỗi map, đổi tọa độ, đầu quái, boss, 5 test đường đi, ảnh atlas.
- Play: Travel (mở hộp thoại, map khóa giữ nguyên, tới cổng d=0.0) PASS; Legend Tropical 16/16 + bấm là chạy PASS; GateHome Tropical/Camp/Sky d=1.2 PASS; Minimap Sky 14/14 PASS; Atlas (mở từ tab THẾ GIỚI, ảnh thu nhỏ khi đang trong map, không có nút đi, chi tiết đủ bãi + boss, ẩn minimap, đóng) PASS; Walk ở 6 map PASS (Task 4).
- Bộ cũ: `V2 PASS | Trop PASS | Frozen PASS | Last PASS`; AreaMapRulesTests `terrain=ok facing=ok edge=E flag=ok clamp=ok kit=ok`.
- Khung hình (Editor Play, tại cổng): Tropical 9.96 ms (trước 14.67), Sky 7.08 ms (trước 8.95) — không tệ hơn.
- Console: 0 lỗi game (2 dòng lỗi "editor status" là của công cụ dòng lệnh, đã xoá).

## Chưa test
- Chưa bấm tay bằng chuột/cảm ứng thật; test Play gọi hàm trực tiếp.
- Chưa đo trên điện thoại.
- Save thật của anh còn khóa mọi map ngoài; test tạm mở Tropical rồi khôi phục save (207 key, diff=0).

## Móc trong file chủ dự án — anh tự xem và commit
- `Assets/Scripts/UI/MiniMapHud.cs`: Pin có `icon`, `size`; `CountPins`/`LastCounts`; ghim bãi train khi `CampMap.IsOn`; ẩn khi WorldAtlasPanel hoặc TravelDialog mở.
- `Assets/Scripts/UI/AreaMapPanel.cs`: cột BÃI TRAIN (`BuildLegend`, `CollectSpots`, `LayLegend`, `RefreshLegend`, `ClickLegend`, `WalkTo`); `OpenWorld` mở WorldAtlasPanel; `OpenArea`/`CloseAll` đóng atlas; đổi tab nhận atlas.
- `Assets/Scripts/World/WorldServices.cs`: dịch vụ "map" → `TravelDialog.Open()`.

## Ghi nhận ngoài phạm vi
- Trong làng, chữ "Lính canh" hiện cạnh một ô vuông xanh nhỏ thay vì hình NPC (có từ trước).
- Bảng bản đồ thế giới cũ (`WorldMapPanel`) không còn được mở; chưa xoá.
