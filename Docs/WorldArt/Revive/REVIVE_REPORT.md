# Hồi sinh hai lựa chọn + kim cương — báo cáo (Việc 2)

Thiết kế: `Docs/superpowers/specs/2026-12-14-revive-design.md`. Kế hoạch: `Docs/superpowers/plans/2026-12-14-revive.md`.

## Đã làm
| Phần | Kết quả | File |
|---|---|---|
| Ví kim cương | Lưu `gw.v1.gems`, không âm; quà 20 viên một lần (`gw.v1.gems.starter`) | `Assets/Scripts/World/Gems.cs` |
| Giá hồi sinh | 5 → 10 → 20 → 40 (tối đa), reset khi vào map, vào phó bản, về làng | `Assets/Scripts/World/ReviveRules.cs` |
| Ô HUD | Ô kim cương dưới ô vàng, icon đã duyệt 16×16 | `Assets/Scripts/UI/GemHud.cs`, `Assets/Resources/UI/Gems/UI_Icon_Gem.png` |
| Hộp hồi sinh | "BẠN ĐÃ GỤC"; trận đứng yên; HỒI SINH (đầy máu, 3 s bất tử) / VỀ LÀNG (miễn phí, cạnh NPC Map); thiếu tiền nút xám + "THIẾU KIM CƯƠNG"; tự về làng sau 10 s; không đóng bằng Esc | `Assets/Scripts/UI/ReviveDialog.cs` |
| Phó bản | Chết hỏi trước, không hiện Game Over; hồi sinh thì đánh tiếp; về làng thì bỏ lượt (không ghi qua ải, không sao) | `Assets/Scripts/Level/LevelFlow.cs` |
| Kim cương rơi | Boss map ngoài 10% rơi 1–3; boss ải 5 phó bản thắng lần đầu +5; hiện số nổi xanh ngọc trên đầu hero | `Assets/Scripts/World/GemDrops.cs`, `CampMap.cs`, `LevelFlow.cs` |
| NPC | Bỏ "Lính canh"; phó bản vào qua Gác cổng | `WorldContent.cs`, `OriginalVillage.cs` (về đúng bản đã commit) |

Công cụ vẽ icon: `Docs/WorldArt/Revive/tools/GemIcon.cs`; xem trước: `Docs/WorldArt/Revive/preview/`.

## Test (đã chạy, có log lần này)
- `ReviveTests.Run` (EditMode): PASS — giá, ví không âm, thiếu tiền, trừ tiền, quà một lần, reset lượt, icon, tỉ lệ rơi, thưởng ải 5, không còn npc_guard.
- Play: ô HUD 7→10; hồi sinh tại chỗ ở Tropical, Sky, Camp, Volcanic (dừng trận, đầy máu, không dời chỗ, trừ 5, bất tử 3 s, lần 2 giá 10); thiếu tiền hộp vẫn mở; chết hai lần chỉ một hộp, trừ một lần; về làng (Hub, cạnh NPC Map 1.2, timeScale 1, giá về 5); hết 10 s tự về; phó bản (không Game Over, hồi sinh đánh tiếp, về làng bỏ lượt, không ghi qua ải); boss Tropical/Sky rơi kim cương; Gác cổng mở bảng phó bản.
- Bộ cũ: Travel PASS; `V2 PASS | Trop PASS | Frozen PASS | Last PASS`; AreaMapRulesTests ok.
- Khung hình Tropical 10.25 ms (trước 9.96) — trong giới hạn 1 ms.
- Console 0 lỗi. Save khôi phục 207 khóa, diff=0; khóa kim cương do test tạo đã bị xoá (quà 20 viên của anh còn nguyên).

## Chưa test
- Thưởng 5 kim cương khi thắng ải 5 lần đầu: chỉ test hàm tính và dòng móc, chưa thắng ải 5 trong Play.
- Chưa bấm bằng chuột/cảm ứng thật (test gọi hàm trực tiếp); chưa đo trên điện thoại.

## Móc trong file chủ dự án — anh tự xem và commit
- `Assets/Scripts/World/WorldNavigator.cs`: một dòng `GemHud.Build(...)` sau ô vàng; khối "hero chết → về làng" thêm điều kiện `!ReviveDialog.Handles`.

## Ghi chú
- Popup khi nhận kim cương là số nổi xanh ngọc (không có chữ "KIM CƯƠNG"), ô HUD cũng cập nhật.
- Chết trong làng / khu khác vẫn như cũ.
