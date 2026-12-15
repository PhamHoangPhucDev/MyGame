# Chạm chọn mục tiêu + nút R đổi theo hành động

Ngày 2026-12-15. Trạng thái: chờ duyệt.

## Ý định
Trên điện thoại, người chơi chạm vào NPC (hoặc vật tương tác được) để chọn. Trên đầu mục tiêu hiện mũi tên xanh, hero tự đi tới. Khi tới nơi, nút R lớn (đang là nút đánh) đổi sang icon của việc sẽ làm (nói chuyện, nhặt, mở cửa...). Khi không có mục tiêu thì nút R là nút đánh. Mục đích là gộp hai nút cạnh nhau (R và nút tròn UseButton) thành một nút, và chọn rõ ràng ai/cái gì sẽ được tương tác.

## Mục tiêu
- Chạm (PC: nhấp chuột trái) vào một `WorldInteractable` thì chọn nó; mũi tên xanh nhấp nhô trên đầu.
- Mục tiêu ở xa: hero tự tìm đường tới, né vật cản, ở mọi khu (làng, nhà, map ngoài trời, ải).
- Hero trong tầm (`InRange`) của mục tiêu đã chọn: nút R hiện icon của việc đó; bấm R thì gọi `Interact()` của chính mục tiêu đó.
- Không có mục tiêu: nút R là nút đánh như hiện nay.
- Bỏ nút tròn UseButton.

## Không làm
- Không chọn quái bằng chạm; cách đánh giữ nguyên.
- Chế độ xây nhà và chế độ ruộng (HomeFarm) giữ cách chạm hiện có (chạm = đặt đồ / gieo).
- Phím E trên PC giữ nguyên: tương tác với vật gần nhất. Phím R trên bàn phím vẫn là đánh.

## Điều không được xảy ra
- Bấm R để đánh mà lại mở hội thoại (hoặc ngược lại) khi người chơi không chọn gì.
- Chạm vào nút UI, cần điều khiển hay thanh skill mà bị hiểu là chạm vào thế giới.
- Hero kẹt mãi khi tự đi, hoặc tự đi tiếp khi người chơi đã cầm cần điều khiển.

## Luật bỏ chọn (đã duyệt)
1. Dùng cần điều khiển / WASD khi đang tự đi: dừng đi và bỏ chọn.
2. Đã tới nơi rồi đi xa hơn 2 lần `Radius` của mục tiêu: bỏ chọn, R về nút đánh.
3. Chạm chỗ đất trống: bỏ chọn. Chạm mục tiêu khác: đổi mục tiêu.
4. Bị đánh không bỏ chọn. Đổi khu, mục tiêu bị tắt/xoá, hero chết: bỏ chọn.

## Các cách đã cân nhắc
1. **Lưới tạm quanh đường đi (đã chọn).** Dựng lưới 0.5 đơn vị trong khung bao hero và mục tiêu (nới thêm lề), đánh dấu ô trúng collider rắn bằng `Physics2D.OverlapBox`, dùng lại `AutoWalk.FindPath` và phần đi bộ của `AutoWalk`. Chạy mọi khu, map mới không cần làm gì.
2. Đi thẳng, kẹt thì dừng: đơn giản nhưng kẹt ở làng (giếng, ghế, nhà), đúng nơi có nhiều NPC nhất.
3. Ngoài trời dùng lưới `CampMap`, nơi khác đi thẳng: vẫn kẹt ở làng, và hai khu chạy khác nhau.

## Cách làm đã chốt
- **Chọn mục tiêu:** một lớp mới (vd `TapTarget`) đọc chạm/nhấp chuột không nằm trên UI (`HomeDecor.PointerOverUi` / `MobileTouch.OverUi`), không phải ngón đang cầm cần điều khiển, và là cú chạm (thả tay trong khoảng ngắn, ít di chuyển). Lấy `WorldInteractable` gần điểm chạm nhất trong khoảng nhỏ (NPC có thể không có collider). Tắt khi `BuildMode.IsOpen` hoặc `HomeFarm.Active`.
- **Mũi tên xanh:** sprite pixel gốc của game (không dùng art từ ảnh mẫu), tông xanh, nhấp nhô chậm, đặt trên đỉnh sprite của mục tiêu.
- **Tự đi:** mở rộng `AutoWalk` để nhận lưới bất kỳ (gốc toạ độ + kích thước ô) bên cạnh lưới `CampMap`; giữ nguyên các luật dừng sẵn có (bị đánh, chết, đổi map, người chơi cầm điều khiển, kẹt). Không có đường: báo "KHÔNG CÓ ĐƯỜNG" như hiện nay. Dừng khi vào tầm `InRange` của mục tiêu.
- **Nút R:** `SkillHotbarUI` đổi icon nút R theo cùng bảng icon mà `UseIcon()` đang dùng (nói chuyện, nhặt, thu hoạch, vuốt ve, cửa/cổng/hộp thư/rương, ô xây). Trong chế độ dùng, bấm R không gọi `TryCast(Sword)` mà gọi `Interact()` của mục tiêu đã chọn (đi qua đường `WorldNavigator` như E để vẫn hiện câu trả lời).
- `SpendConfirm` đang chờ và HomeFarm vẫn cần một nút bấm trên điện thoại sau khi bỏ UseButton: nút R nhận luôn hai trường hợp này (icon xác nhận / gieo), bấm R thì đặt cờ `MobileTouch` interact như UseButton đang làm.

## Để người làm tự quyết
- Kích thước lề lưới, khoảng chạm tối đa, ngưỡng "chạm" và "kéo".
- Cách lấy đỉnh sprite cho mũi tên (bounds của SpriteRenderer).
- Kiểm tra rương/bí mật ở map khám phá (`ExploreChest`, `ExploreSecret`) và mê cung ải (`DungeonFenceMaze`) vẫn mở được trên điện thoại sau khi bỏ UseButton; các nơi này đọc `MobileTouch.ConsumeInteract()`.
