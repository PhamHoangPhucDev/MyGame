# Cửa hàng kim cương + Phù dịch chuyển (Việc 3) — thiết kế

Ngày 2026-12-14. Người duyệt hướng: chủ dự án ("Chọn A", "Ổn, viết thiết kế").

## Vì sao
Kim cương đã có (Việc 2) nhưng chưa có chỗ tiêu ngoài hồi sinh. Anh muốn kiểu game hiện nay: cửa hàng kim cương mở từ ô tiền, bán Phù dịch chuyển để bay nhanh tới cổng map hoặc quay về chỗ cũ; nạp tiền thật để sau.

## Mục tiêu
- Cửa hàng kim cương mở bằng cách bấm ô kim cương trên HUD (có dấu "+").
- Tab VẬT PHẨM bán Phù dịch chuyển (gói x10 giá 3 💎) và Phù dịch chuyển VIP (799 💎, dùng mãi); tab NẠP hiện gói nhưng khóa "SẮP CÓ".
- Phù dịch chuyển: nằm trong túi đồ (kho đồ), bấm phù rồi bấm SỬ DỤNG, hoặc bấm nút phù trên HUD, để mở bảng bay; mở bảng chọn LÀNG / 6 cổng map / QUAY LẠI chỗ cũ có tên.

## Không làm (để sau)
- Thanh toán thật (SDK cửa hàng, kiểm hoá đơn).
- Món +1 lượt vào phó bản (Việc 4); gói vàng; vật phẩm kim cương khác.
- Nút SỬ DỤNG cho vật phẩm khác trong túi (bình máu, trứng pet).

## Phản mục tiêu
- Không trừ kim cương hay phù khi hành động không xảy ra (thiếu tiền, đóng bảng, map khóa, đang ở phó bản).
- Nút NẠP không được cộng kim cương.
- Không làm hỏng cửa hàng vàng của Mira, NPC Map, hộp hồi sinh, túi đồ hiện có.

## Cách đã chọn
- **A (đã chọn):** tab NẠP có gói 60 / 300 / 980 kim cương, nút "SẮP CÓ" không bấm được; sau này chỉ cần gắn thanh toán.
- B: nút nạp cộng kim cương ngay để thử — loại vì dễ quên gỡ khi phát hành.

## Hành vi
**Cửa hàng** (bộ UI trong game: Panel_Main, ruy băng xanh, nút gỗ, chữ VT323 hoa):
- Ô kim cương HUD có dấu "+" nhỏ; bấm ô mở cửa hàng ở bất kỳ đâu có HUD. Không mở khi hộp hồi sinh đang mở.
- Tiêu đề "CỬA HÀNG KIM CƯƠNG", số kim cương góc phải, 2 tab: VẬT PHẨM, NẠP. Nút ĐÓNG; Esc đóng.
- VẬT PHẨM: một dòng Phù dịch chuyển — icon, tên "PHÙ DỊCH CHUYỂN", "ĐANG CÓ n", mô tả "BAY TỚI CỔNG MAP HOẶC QUAY LẠI CHỖ CŨ", nút "MUA x10 💎3". Thiếu kim cương: nút xám, "THIẾU KIM CƯƠNG". Mua: trừ 3, +10 phù. Tối đa 99 phù: khi đang có hơn 89 thì nút xám "ĐÃ ĐẦY" (không mua lố, không mất kim cương).
- NẠP: 3 gói 60 / 300 / 980 💎, mỗi gói một nút xám "SẮP CÓ".

**Phù rơi khi train** (thêm theo yêu cầu, "tỷ lệ vừa phải"):
- Quái thường ở map ngoài: 0,5% rơi 1 phù (trung bình ~200 con). Boss map ngoài: 20% rơi 1 phù. Phó bản: không rơi.
- Đủ 99 phù thì không rơi thêm; hiện "TÚI PHÙ ĐÃ ĐẦY" (tối đa một lần mỗi lượt vào map).
- Khi rơi: số nổi kèm icon phù trên đầu hero, như lúc nhận kim cương.

**Phù dịch chuyển VIP** (thêm theo yêu cầu, kiểu A "dùng mãi"):
- Dòng thứ hai trong VẬT PHẨM: icon VIP (bản vàng của icon phù), "PHÙ DỊCH CHUYỂN VIP", mô tả "BAY KHÔNG GIỚI HẠN, DÙNG MÃI", giá 💎799, nút MUA. Thiếu kim cương: xám "THIẾU KIM CƯƠNG". Đã mua: nút xám "ĐÃ SỞ HỮU".
- Mua một lần, lưu cờ trong save (`gw.v1.scroll.vip`); nằm trong túi đồ như một ô riêng "PHÙ DỊCH CHUYỂN VIP" số lượng "∞", có nút SỬ DỤNG.
- Khi có VIP: mọi lần bay (LÀNG, cổng, QUAY LẠI) không trừ phù thường. Bảng bay giống hệt phù thường. Phù thường vẫn mua được và vẫn nằm trong túi.
- Các luật khác giữ như phù thường (không dùng trong phó bản / khi hộp hồi sinh mở; map khóa xám).

**Phù dịch chuyển** (`teleport_scroll`, ItemKind.Consumable, stack 99, không bán cho Mira):
- Dùng từ túi đồ: mở túi, bấm ô phù, bấm SỬ DỤNG.
- Nút phù trên HUD (theo yêu cầu): nút nhỏ cạnh minimap, hiện khi có ≥1 phù thường hoặc có VIP; kèm số phù thường, hoặc "∞" khi có VIP. Có VIP thì nút dùng icon VIP. Bấm nút = mở cùng bảng bay. 0 phù và không VIP: ẩn.
- Dùng → bảng cùng kiểu hộp NPC Map: dòng trên "QUAY LẠI: <NƠI>" rồi LÀNG + 6 cổng map (Camp, Tropical, Frozen, Volcanic, Aquatic, Sky). Map khóa: xám + lý do (như NPC Map). Nút ĐÓNG.
- Chọn một đích → trừ 1 phù → bay. LÀNG: đứng cạnh NPC Map. Cổng map: như NPC Map (tới cổng). QUAY LẠI: về đúng map và toạ độ đã lưu.
- Chỗ cũ = nơi hero đứng ngay trước lần bay bằng phù gần nhất, chỉ lưu khi đang ở làng hoặc map ngoài. Tên: map + bãi train gần nhất trong 12 ô ("TROPICAL – BÃI DRYAD"), gần cổng (≤6 ô) thì "TROPICAL – CỔNG", trong làng "LÀNG". Lưu trong save. Chưa có chỗ cũ: dòng xám "QUAY LẠI: CHƯA CÓ". Map của chỗ cũ bị khóa lại: xám.
- Không dùng được trong phó bản hoặc khi hộp hồi sinh mở: báo "KHÔNG DÙNG ĐƯỢC Ở ĐÂY", không trừ phù.
- Đóng bảng không bay: không mất phù.

## Ràng buộc
- Unity 6000.3.26f1, URP, Input System mới; landscape 16:9. Không đổi package, GUID, .meta, scene, prefab.
- Không sửa `PlayerMovement.cs`, `EnemyController.cs`, `PlayerCombat*.cs`. Móc vào file chủ dự án chưa commit giữ nhỏ, liệt kê cho anh tự commit.
- Icon phù thường và icon phù VIP khác màu rõ ràng (theo yêu cầu): phù thường giấy ngà ấn xanh, VIP giấy vàng ấn đỏ tím. Vẽ cả 2 mẫu đặt cạnh nhau, chờ duyệt.
- Test: EditMode cho mua/giá/lưu chỗ cũ/đặt tên; Play cho cửa hàng, dùng phù, quay lại; sao lưu/khôi phục save trong Unity.

## Để người làm quyết
- Dùng lại `TravelDialog` (thêm chế độ phù) hay bảng riêng cùng kiểu.
- Vị trí chính xác dấu "+" trên ô kim cương, nút phù HUD và nút SỬ DỤNG trong túi.
