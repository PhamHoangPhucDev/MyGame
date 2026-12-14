# Outdoor maps v2 — thiết kế

Ngày: 2026-12-14. Nhánh `reference_rebuild_r2c`. Người duyệt: chủ dự án.

## Ý định

Map dã ngoại là nơi **khám phá và cày quái**. Năm map field hiện có là Tropical, Frozen, Volcanic, Aquatic và Sky. Cả năm sinh ra từ cùng một khung và cùng một bộ đồ vật đổi màu, nên nhìn trùng lặp. Map lại chật: cây phủ kín, chỉ còn đường và vài bãi nhỏ. Mục tiêu:

- Mỗi map **rộng gấp 4**.
- Mỗi map **khác hẳn nhau** từ nền đất, bố cục đến đồ trang trí.
- Có **nhiều bãi quái thoáng** và **đồ trang trí phong phú**.

## Mục tiêu

- Năm map field, mỗi map **200×140 ô** (3200×2240 px ở PPU 16, gấp 2 mỗi chiều).
- Mỗi vùng có **bộ ô nền vẽ mới** (fill + chuyển tiếp dual-grid), **đồ trang trí vẽ mới** và **bố cục riêng** theo bản sắc ở dưới.
- **12–15 bãi quái** mỗi map, mỗi bãi 4–6 con trên khoảng đất trống rộng. Các bãi trải ra 5–6 khu nối bằng đường chính và nhánh. Theo quy tắc đã chốt: không dồn quái ở giữa.
- **Ít nhất 50% ô đi được.** Cây và đá làm viền và mọc thành cụm, không phủ kín.
- Mỗi khu có **một điểm nhấn lớn**, cộng đồ trang trí nhỏ rải đều.
- **Boss ở đấu trường riêng**, xa cổng nhất.
- Giữ nguyên hệ khám phá:
  - 10 góc bí mật + 10 rương, giữ đúng các id hiện có để save cũ không lệch.
  - Boss, quà boss, quà hoàn thành và khóa chuỗi vùng.

## Không làm

- **Goblin Forest Camp** giữ nguyên, kể cả hash kiểm tra `d5654bbcc5df52f9 children=2571`. Làng và dungeon cũng không đụng.
- Không vẽ quái mới. Quái vẫn dùng roster hiện có, nhuộm màu theo vùng như bây giờ; ba Titan giữ dáng riêng.
- Không chuyển sang Unity Tilemap. Không tạo hay lưu scene/prefab.
- Không đổi package, Unity, input hay khung 16:9.

## Phản mục tiêu (làm xong mà vẫn coi là hỏng)

- Hai map bất kỳ nhìn như cùng một khung, khác mỗi màu.
- Cây hoặc đồ vật phủ kín, phải lách qua hành lang hẹp mới tới bãi quái.
- Vào map bị khựng rõ rệt, hoặc khung hình tụt vì quá nhiều GameObject.
- Save cũ mất tiến độ bí mật hoặc rương.

## Bản sắc từng vùng

| Vùng | Hình map | Nền mới | Điểm nhấn |
|---|---|---|---|
| Tropical | Bờ biển ở mép nam và đông, cửa sông chia nhánh | Cỏ nhiệt đới, cát bãi biển, nước nông và sâu | Rừng dừa, đền đá đổ nát, chòi đánh cá |
| Frozen | Hồ băng lớn đi được ở giữa, đồng tuyết quanh, vách băng ở rìa | Tuyết, băng trơn (đi được), đá lạnh | Trại bỏ hoang, cột băng, xác voi ma mút |
| Volcanic | Không có vách trên; sông dung nham cắt ngang có cầu đá | Đất tro, đá bazan nứt, dung nham | Miệng núi lửa (đấu trường boss), gai obsidian, lò rèn cổ |
| Aquatic | Quần đảo cát nối bằng cầu gỗ và lối nước nông | Cát ướt, bãi triều, nước nông (đi được), nước sâu | Rạn san hô, xác thuyền, ngọn hải đăng |
| Sky | Các đảo bay nối bằng cầu mây và cầu dây; ngoài đảo là trời | Cỏ mây, đá trắng, mép đảo nhìn xuống trời | Đền gió đổ nát, cột mây, cối xay gió |

## Ràng buộc

- Giữ đúng hợp đồng hiện có:
  - `CampMap.Show(hero, mapId)`, `OutdoorMaps.Find`, `ExploreLayout.Parse`.
  - `ExploreRegion.Install`, `CampMap.TryLiveBounds`, `CampMap.TryLiveMinimap`.
  - Minimap `AreaCharts.PaintOutdoor` đã viết chung theo `nx, ny`.
- Camp đọc đúng file layout cũ và cho ra đúng kết quả cũ. Mọi tính năng mới đều là tùy chọn trong file layout; thiếu thì cư xử như cũ.
- **Ảnh nền ≤ 4096 px mỗi chiều.** 3200×2240 nằm trong giới hạn.
- **Hiệu năng:**
  - Map hiện có khoảng 2560 đồ vật ở 100×70 ô. Phóng ×4 theo cách cũ sẽ ra khoảng 10 000 GameObject, không được làm vậy.
  - Đồ trang trí phẳng (hoa, sỏi, vết nứt, cỏ) **nướng thẳng vào ảnh nền**. Chỉ đồ cao có chiều sâu (cây, đá lớn, điểm nhấn) mới là GameObject.
  - Mục tiêu tối đa **3500 GameObject** mỗi map.
  - Thời gian dựng map trong Editor tối đa **2000 ms**; dòng log `CampMap … ms=` là thước đo.
- Bí mật kiểu `falls` cần vách có thác. Vùng không có vách (Volcanic, Aquatic, Sky) đổi các góc đó sang kiểu khác (`bush`, `crack`, `canopy`), giữ nguyên id.
- Cổng vào ở phía nam. Nhân vật đứng tại `portal` khi vào map.
- Art theo quy trình đã dùng:
  - Vẽ bằng code pixel (như `FrozenArt.cs`, `TitanArt.cs`), đặt ở `Docs/WorldArt/<Vùng>/tools/`.
  - Xuất vào `Assets/Resources/World/OutdoorMaps/<Vùng>/`.
  - Gửi **một ảnh mẫu** cho chủ dự án duyệt trước khi vẽ đủ bộ.
- Commit chỉ file của mình. Giữ nguyên các thay đổi chưa commit của người dùng và 12 file PetBoard đang staged. `AreaChart.cs` là file chưa commit của người dùng: chỉ sửa khi bắt buộc, không commit.

## Các cách đã cân nhắc

1. **Mở rộng bộ dựng `CampMap` hiện có.** Thêm loại ô mới, vách tùy chọn, nướng decal; mỗi vùng có script tạo layout riêng, art vẽ bằng code. Giữ được hệ khám phá, minimap và test; không đụng scene/prefab. Đổi lại, bố cục chỉnh bằng số chứ không kéo-thả. **→ Đã chọn.**
2. **Unity Tilemap.** Dễ sửa tay, nhưng phải dựng lại toàn bộ đường nối của hệ khám phá, tạo scene/prefab mới, và bỏ map hiện có. Rủi ro lớn.
3. **Ảnh vẽ sẵn nguyên khối (Canva/AI).** Va chạm, chỗ đi được và minimap phải khớp tay; pixel khó đồng bộ phong cách. Bị loại.

Mức art đã chọn là **B**: bố cục mới, đồ trang trí mới và ô nền mới. Cỡ đã chọn là **200×140**.

## Phần chủ dự án đã quyết

- Phạm vi gồm năm map field. Camp giữ nguyên (đề xuất của mình, chủ dự án đồng ý cùng phác thảo).
- Mức art B; cỡ 200×140; cách dựng 1.
- **Tropical làm mẫu trước:**
  - Gửi ảnh mẫu bộ ô nền và sơ đồ bố cục để duyệt.
  - Dựng trọn map, chơi thử và duyệt.
  - Rồi mới nhân ra Frozen, Volcanic, Aquatic, Sky, mỗi map một ảnh mẫu.

## Phần để người thi công quyết (ghi lại là quyết định của mình)

- **Mở rộng file layout:** loại ô theo vùng (ví dụ `lava`, `shallow`, `deep`, `ice`, `sand`, `void`) và cách vẽ chúng: ellipse, polyline, đa giác.
- **Khi nào nước, dung nham hay trời chặn đường:** chặn bằng collider viền, giống `EdgeCollider2D` của vách hiện nay. Nước nông và băng đi được.
- **Bãi quái** dùng schema `mobs` hiện có (`home`, `radius`, `patrol`). Giữ dải cấp quái hiện có của từng vùng, cấp tăng dần từ cổng vào trong; mỗi bãi 4–6 con lấy từ roster hiện có.
- **Map khởi động:** quái chỉ sinh và AI chỉ chạy khi nhân vật ở gần, nếu đo thấy cần.
- **Camera và minimap** đã tự theo kích thước map. Phần dự phòng 100×70 cứng trong `UseOutdoorField` đổi sang đọc kích thước thật (file của người dùng, sửa tối thiểu, không commit).

## Kiểm tra

- **Test EditMode:**
  - Kích thước 200×140.
  - ≥50% ô đi được.
  - 12–15 bãi quái, mỗi bãi ≥4 con, các bãi cách nhau đủ xa.
  - Không bí mật, rương hay quái nào nằm trong ô bị chặn.
  - Id bí mật và rương không đổi.
  - ≤3500 GameObject.
  - Thời gian dựng ≤2000 ms.
  - Camp vẫn ra đúng hash cũ.
- **Không trùng lặp:** so lưới loại ô giữa hai map bất kỳ, tỉ lệ ô cùng loại cùng vị trí phải dưới ngưỡng. Ảnh nền mỗi vùng không chung file với vùng khác.
- **Bộ test hiện có:** `TropicalFieldTests`, `FrozenFieldTests`, `LastRegionsTests` được cập nhật theo kích thước mới và vẫn PASS.
- **Play Mode mỗi map:**
  - Vào map, đi tới vài bãi quái, đánh quái, mở một bí mật, gặp boss.
  - Chụp ảnh, kiểm tra Console không có lỗi game.
  - Khôi phục save 200/200.
