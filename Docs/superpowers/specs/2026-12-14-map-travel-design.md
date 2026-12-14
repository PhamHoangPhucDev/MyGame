# Bản đồ và đi lại (việc 1/5) — thiết kế

Ngày 2026-12-14. Người duyệt: chủ dự án. Đây là việc 1 trong 5 việc đã chốt:
1 bản đồ và đi lại (tài liệu này) · 2 hồi sinh 2 chế độ · 3 kim cương, shop, Phù dịch chuyển · 4 phó bản (bản đồ trong phó bản, bẫy, độ khó, lượt vào) · 5 bãi train đông quái.

## Vì sao
Bấm bản đồ thế giới hiện chỉ thấy các vùng chiến dịch cũ (mục 2–5 mở bảng phó bản). Năm map lớn mới (Tropical, Frozen, Volcanic, Aquatic, Sky) không có trên bản đồ và chỉ vào được qua menu dịch vụ. Người chơi cần: biết mình đang ở đâu và bãi train nằm đâu, nhìn được toàn thế giới, và đi lại giữa các map theo kiểu game nhập vai quen thuộc (gặp NPC dịch chuyển, chạy bộ ra cổng về làng).

## Mục tiêu
1. **NPC Map trong làng** (`npc_map`, đã có) mở khung thoại chọn nơi đến theo kiểu hình tham khảo: lời NPC ở trên, các nút to có màu ở dưới. Dịch chuyển **miễn phí** tới **cổng** của map chọn.
   - Nơi đến: Goblin Forest Camp, Tropical, Frozen, Volcanic, Aquatic, Sky. 3 nút một hàng, thêm nút Đóng.
   - Map khóa: nút xám có ổ khóa; bấm thì NPC nói điều kiện mở (dùng `ExploreRegion.LockText` / điều kiện của `WorldFoundation.FieldUnlocked`). Goblin Camp khóa theo luật hiện có của nó.
   - Phó bản không nằm ở đây: vẫn qua **Lính canh** (`npc_guard`) như cũ.
2. **Về làng**: ở map, chạy bộ ra cổng vào (`CampGate`, đã có). Về làng thì hero đứng cạnh NPC Map (đề xuất đã duyệt).
3. **Minimap góc trên phải** (`MiniMapHud`): giữ hero, NPC, boss, cổng, rương, tài nguyên như hiện có; thêm icon **đầu con quái mạnh nhất** của mỗi bãi train, đặt ở tâm bãi. Bãi ngoài khung thì dính mép với mũi tên như các ghim mép hiện có.
4. **Bản đồ vùng** (bấm minimap → `AreaMapPanel`, tab Area): bản đồ lớn của map hiện tại + **cột chú thích bên phải**: danh sách bãi (đầu quái + tên + khoảng cấp), boss (sọ), NPC, cổng.
   - Bấm một bãi (trên bản đồ hoặc ở cột) → hero **tự chạy tới** bãi đó. Dừng khi người chơi bấm di chuyển, khi hero bị đánh, khi tới nơi, hoặc khi không tìm được đường (báo ngắn "Không có đường").
5. **Bản đồ thế giới** (tab World, nút bản đồ / phím M): một tranh lục địa, làng ở giữa, Goblin Camp và 5 map lớn quanh làng; map khóa phủ sương.
   - Bấm một map → ô chi tiết: hình thu nhỏ đúng bố cục map thật (từ `CampMap.BakeMinimap`), các bãi với đầu quái + cấp, boss, tài nguyên, điều kiện mở.
   - **Chỉ để xem**: không có nút đi tới.

## Không làm (non-goals)
- Phù dịch chuyển, kim cương, shop (việc 3). Chỉ cần code dịch chuyển tới cổng là một hàm dùng lại được để việc 3 gọi.
- Bản đồ trong phó bản, bẫy (việc 4). Phó bản không xuất hiện trên bản đồ thế giới.
- Hồi sinh (việc 2), mật độ bãi train (việc 5).
- Không sửa bố cục hay bake lại 5 map lớn; không thêm cổng đi bộ giữa các map.

## Chống mục tiêu (hỏng dù chạy được)
- Bản đồ thế giới có nút dịch chuyển (phá luật "phải gặp NPC").
- Tự chạy đưa hero vào dung nham / nước sâu / hố trời (trái luật `ClampLanding`).
- UI khác bộ kit trong game (khung gỗ, ruy băng xanh, chữ VT323 in hoa) hoặc dùng lại art của game tham khảo — hình tham khảo chỉ để lấy bố cục.
- Minimap/bản đồ làm tụt khung hình rõ rệt trên map lớn (cơ chế ngủ/ẩn quái phải giữ nguyên).

## Ràng buộc
- Unity 6000.3.26f1, URP, Input System mới; ngang 16:9; không đổi package; không lưu scene/prefab; không xóa .meta/GUID.
- `MiniMapHud.cs`, `AreaMapPanel.cs`, `AreaChart.cs` là file chủ dự án tạo, chưa commit; chủ dự án đã cho sửa trong việc này. `EnemyController.cs`, `PlayerCombat*.cs` có sửa chưa commit của chủ dự án: không đụng.
- `WorldMapPanel.cs`, `WorldNavigator.cs` có sửa chưa commit của chủ dự án: sửa tối thiểu, chỉ commit phần mình.
- Hiện NPC Map mở tab World (`AreaMapPanel.OpenWorld()` trong `WorldServices`, service "map"); việc này đổi nó thành khung thoại dịch chuyển. Menu Fields cũ trong `WorldServices` giữ lại nhưng không còn là đường chính.
- Art: tôi vẽ tranh lục địa, icon đầu cho từng loại quái, khung thoại NPC; mỗi loại gửi **1 bản mẫu** để duyệt trước khi vẽ hết. Hero R2C khóa.

## Cách làm đã chọn
Phương án A (đã duyệt, chỉnh theo góp ý): đi lại qua NPC; bản đồ thế giới chỉ xem; minimap và bản đồ vùng là nơi định hướng và tự chạy. B (cổng đi bộ giữa các map) bỏ vì phải sửa và bake lại 5 map; C (chỉ đổi danh sách) bỏ vì tranh cũ không khớp vùng mới.

## Dữ liệu có sẵn để dựa vào
- Bãi train = các quái cùng tâm leash trong layout map (`CampMap` `Mob {name,x,y,leash,lv,boss}`; test v2 đã nhóm 12–15 bãi mỗi map theo cách này). Tên bãi = tên loại quái mạnh nhất; cấp = min–max lv của bãi.
- Ô cấm đi: `CampMap.LiveBlocked(world)` (map đang mở), `AreaChart.Walkable`.
- Ghim đích: `AreaTrack.PlaceFlag` đã có, dùng làm đích hiển thị khi tự chạy.
- Vào map: `WorldNavigator.ShowField(zoneId)` / `EnterOutdoorCamp()`.

## Để người làm tự quyết
- Thuật toán tìm đường (đề xuất A* trên lưới ô đã bake, chạy một lần khi bấm) và cách lái hero (đẩy hướng vào `PlayerMovement` hay lớp điều khiển riêng) — miễn không sửa phần chủ dự án đang sửa dở.
- Kích thước, vị trí cột chú thích; cuộn khi danh sách dài.
- Lời thoại NPC (tiếng Việt, ngắn).
- Bố cục tranh lục địa (vị trí từng vùng), miễn đúng: làng giữa, 6 vùng quanh, phong cách pixel của game.

## Kiểm tra cần có
- Test: NPC Map liệt kê đúng 6 nơi; map khóa không đi được và có lời điều kiện; map mở đưa hero tới cổng đúng map.
- Test: mỗi map lớn sinh đúng số bãi (12–15) kèm icon đầu và cấp; chú thích khớp bãi.
- Test: tự chạy tới một bãi xa tới được, không bước vào ô cấm; bấm di chuyển hủy tự chạy.
- Test: bản đồ thế giới không có nút dịch chuyển; bấm map hiện chi tiết.
- Play: đi làng → mỗi map → chạy về cổng → về làng; console 0 lỗi; save khôi phục đúng.
