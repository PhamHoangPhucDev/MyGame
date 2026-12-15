# Icon đầu NPC trên nút R + mũi tên trên quái/boss — thiết kế ngắn

Ngày: 2026-12-15. Tiếp nối `2026-12-15-tap-target-action-button-design.md`.

## Ý định
- Khi chọn NPC và trong tầm, nút R hiện **mặt của chính NPC đó** thay cho bong bóng thoại chung — người chơi biết ngay mình sắp nói chuyện với ai.
- Chạm vào quái/boss cũng hiện mũi tên xanh trên đầu nó, đánh dấu con mình muốn đánh.

## Mục tiêu
1. Icon đầu NPC theo cách **kết hợp** (anh chọn):
   - Mặc định: cắt phần đầu từ sprite đứng yên của NPC ngay trong game, phóng to vừa ô icon R (lọc Point, không làm mờ).
   - Ghi đè: nếu có `Assets/Resources/UI/Interact/Heads/Head_<TênNPC>.png` (chân dung Canva đã duyệt) thì dùng file đó.
   - Mục tiêu "nói chuyện" mà không có sprite nhân vật (bảng tin, biển nhà…) giữ icon `UI_Icon_Talk` như cũ.
2. Chân dung Canva cho 6 NPC làng: Bram, Lark, Mira, Nell, Warden, Map. Mỗi cái đưa anh duyệt; cái không đạt thì bỏ, bản cắt tự động vẫn dùng.
3. Quái/boss (phương án **A** anh chọn):
   - Chạm vào quái → chọn nó, mũi tên xanh trên đầu (đặt theo mép trên sprite, nên boss to vẫn đúng chỗ).
   - Hero **không** tự đi tới. Bấm R đánh **ưu tiên con đã chọn** khi nó trong tầm tự nhắm của đòn; ngoài tầm thì đòn nhắm con gần nhất như cũ, nhưng vẫn giữ lựa chọn.
   - Nút R vẫn là nút đánh (không đổi icon) khi chọn quái.
   - Bỏ chọn khi: quái chết / bị huỷ, chạm đất trống, chọn mục tiêu khác, đổi khu vực.
   - Chọn quái thì bỏ chọn NPC đang có, và ngược lại — chỉ một mũi tên.

## Không làm
- Không đổi khung nút R, không vẽ lại sprite NPC hay quái.
- Không thêm tự đi / tự đánh tới quái (phương án B đã loại).
- Không tạo chân dung cho quái.

## Ràng buộc
- Landscape 16:9, sửa tối thiểu, giữ `.meta`/GUID. Chỉ dùng cơ chế mục tiêu dính sẵn có của combat (`_stickyTarget`) — thêm một hàm công khai nhỏ để khoá mục tiêu.
- Ảnh Canva phải về đúng pixel-art: thu nhỏ về lưới pixel, bảng màu gần sprite NPC, nền trong suốt, PPU 16, lọc Point.

## Các cách đã cân nhắc
1. Chỉ cắt đầu từ sprite — luôn khớp, nhưng mặt ~10 px trông thô.
2. Chỉ chân dung Canva — đẹp hơn, nhưng lệch style và NPC mới không có icon.
3. **Kết hợp (đã chọn)** — không bao giờ trống, chỉ chân dung đã duyệt mới vào game.

## Để người làm tự quyết
- Vùng cắt đầu (tỷ lệ phần trên/giữa sprite) — chỉnh bằng ảnh chụp trong Play Mode cho 6 NPC.
- Cách nhận biết "có sprite nhân vật" ở mục tiêu nói chuyện.
- Ưu tiên khi một cú chạm trúng cả NPC lẫn quái: chọn cái có sprite gần điểm chạm nhất.

## Thay đổi 2026-12-15 (anh yêu cầu giữa lúc làm): chạm chỉ để chọn, bấm R mới chạy
- Chạm NPC hoặc quái **chỉ chọn** (mũi tên), hero đứng yên. Thay cho hành vi cũ "chạm NPC là tự đi".
- Bấm R khi mục tiêu ngoài tầm: hero chạy tới (dùng lưới tạm như cũ). Tới nơi thì tự làm hành động **một lần**: nói chuyện với NPC, hoặc ra một đòn với quái (quyết định của người làm).
- Bấm R khi đã trong tầm: làm hành động ngay.
- Có NPC được chọn: nút R hiện mặt NPC ngay cả khi còn xa (vì R lúc này nghĩa là "đi tới nói chuyện"). Có quái được chọn: R vẫn là icon đánh.
- Phím R trên bàn phím giữ như cũ (đánh tại chỗ); chạy tới chỉ qua nút R trên màn hình (quyết định của người làm).

## Thay đổi 2026-12-15 (lần 2): quái dùng thanh máu thay mũi tên
- NPC: mũi tên cyan 9x6 theo ảnh mẫu, nằm dưới tên (tên nâng lên khi chọn).
- Quái/boss được chọn: **không có mũi tên**; thanh máu của nó hiện liên tục làm dấu chọn. Boss dùng thanh máu HUD trên màn hình giữ nguyên.
