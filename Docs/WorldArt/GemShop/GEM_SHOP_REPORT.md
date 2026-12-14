# Việc 3 — Cửa hàng kim cương + Phù dịch chuyển: báo cáo

Thiết kế: `Docs/superpowers/specs/2026-12-14-gem-shop-design.md` · Kế hoạch: `Docs/superpowers/plans/2026-12-14-gem-shop.md`

## Đã làm
- **Cửa hàng kim cương** (`GemShopPanel`): bấm ô kim cương HUD (có dấu "+"). Tab VẬT PHẨM: gói 10 phù giá 3 💎 (đủ 99 → "ĐÃ ĐẦY"), phù VIP 799 💎 (đã mua → "ĐÃ SỞ HỮU"), thiếu tiền → nút xám + "THIẾU KIM CƯƠNG". Tab NẠP: 60/300/980, nút xám "SẮP CÓ", không cộng kim cương. Không mở khi hộp hồi sinh đang mở.
- **Phù** là vật phẩm trong túi (`teleport_scroll` stack 99, `teleport_scroll_vip` stack 1, ô VIP ghi "∞"). Dùng: túi → SỬ DỤNG, hoặc nút phù HUD cạnh nút túi (số phù / "∞", ẩn khi không có).
- **Bảng bay** (dùng lại bảng NPC Map): "QUAY LẠI: <chỗ cũ>", LÀNG, 6 cổng map. Map khóa / chưa có chỗ cũ → xám. Mỗi lần bay trừ 1 phù (VIP không trừ); đóng bảng không mất. Không dùng trong phó bản hay khi hộp hồi sinh mở ("KHÔNG DÙNG ĐƯỢC Ở ĐÂY").
- **Chỗ cũ** lưu trước mỗi lần bay từ làng hoặc map ngoài, tên theo bãi gần nhất ("TROPICAL – BÃI DRYAD"), cổng ("– CỔNG") hoặc "LÀNG".
- **Rơi khi train**: quái thường 0,5%, boss 20%, không rơi trong phó bản; đủ 99 → "TÚI PHÙ ĐÃ ĐẦY" một lần mỗi lượt map. Thông báo nổi kèm icon.
- **Icon** phù thường (ngà/xanh) và VIP (vàng/đỏ tím), 16×16 — đã được duyệt.

## Kiểm tra (có log)
- EditMode `GemShopTests` 11 nhóm: PASS. Revive, Travel, V2/Trop/Frozen/Last, AreaMapRules: PASS. Console 0 lỗi.
- Play: rơi phù (Tropical, Sky, Camp quái thường), bay cổng, quay lại đúng chỗ (d=0.00), đóng không mất, VIP không trừ, từ chối trong phó bản/hồi sinh, chỗ cũ trống/map khóa, nút SỬ DỤNG trong túi, nút HUD (ẩn/số/∞/trên map), mua gói/VIP/thiếu/đầy, NẠP khóa, chạy trọn vòng bằng nút thật: PASS. Save khôi phục "restored 207 / diff=0" sau mỗi lần.
- Ảnh: `Docs/WorldArt/GemShop/shots/`.

## Chưa test / lưu ý
- Boss Camp rơi phù: chưa thử riêng (test không tìm được boss Camp); cùng đoạn mã với Tropical/Sky đã PASS.
- Fps Tropical 11,3–11,9 ms (trước 10,25); tắt phần mới vẫn 11,0–12,8 → nhiễu đo, không thấy chi phí.
- Cửa hàng chỉ mở ở nơi có ô kim cương (làng); trên map ngoài ô này vốn bị ẩn.
- Phù rơi hiện bằng thông báo nổi có icon, không phải số nổi trên đầu hero như kim cương.

## Móc vào file chủ dự án (chưa commit — anh commit)
- `Assets/Scripts/World/WorldNavigator.cs` → `BagItems`: nhánh nút "SỬ DỤNG" cho 2 loại phù (đóng túi, mở bảng bay); ô VIP và dòng SỐ LƯỢNG ghi "∞".
