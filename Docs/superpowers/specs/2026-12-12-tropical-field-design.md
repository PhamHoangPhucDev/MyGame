# Tropical Field — vùng khám phá đầu tiên (design)

Ngày: 2026-12-12 · Nhánh: `reference_rebuild_r2c` · Người làm: Claude tự làm trọn (art + Unity + kiểm tra), chạy từ checkout chính.

## 1. Ý định và lý do

Sau khi đánh xong dungeon Goblin Camp, người chơi cần lý do để quay lại game. Người dùng chọn hướng "làm game sâu hơn" bằng **khám phá vùng đất mới**, với trọng tâm là **bí mật và rương ẩn**: người chơi muốn lục từng ngóc ngách, chứ không chỉ chạy đường chính rồi đánh quái.

Tropical Field là vùng đầu tiên được làm trọn vẹn, và là **khuôn mẫu** cho Volcanic, Frozen, Aquatic, Sky. Làm vùng thứ hai trở đi phải gần như chỉ còn là việc art và file layout.

## 2. Mục tiêu / không làm / thất bại

**Mục tiêu**
- Một map ngoài trời lớn (cỡ Goblin Forest Camp, khoảng 100×70 ô), có đường chính, nhánh rẽ và khoảng 6 bãi quái rải theo đường (theo quy tắc training map).
- 10 bí mật kiểu "nhìn kỹ thì thấy". Mỗi bí mật dẫn tới một rương ẩn hoặc một khu ẩn.
- Rương ẩn cho **đồ hiếm**. Có **bộ đếm sưu tầm** "BÍ MẬT x/10", tìm đủ 10/10 nhận phần thưởng hoàn thành.
- Quái dùng lại Dryad, Satyr, Dryad Rider đổi màu nhiệt đới, cộng **một boss nhỏ mới** canh khu bí mật lớn nhất. Hạ boss nhận **trang bị riêng của vùng**.
- Mở khóa sau khi qua ải 5 dungeon Goblin Camp. Vào từ trang MORE của bản đồ, có cổng về làng.
- Mọi tiến độ (bí mật đã tìm, rương đã mở, boss đã hạ, phần thưởng hoàn thành) đều lưu và không trả thưởng hai lần.

**Không làm lần này**
- 4 vùng còn lại, sát thương lava/nước, câu chuyện hay lời thoại, câu đố khó, co-op.
- Không sửa luật combat, class, dungeon Goblin Camp hay map Camp.

**Coi là thất bại dù code chạy**
- Bí mật quá lộ (như rương nằm giữa đường) hoặc quá khó (không có dấu hiệu nào).
- Nhận lại thưởng khi vào lại vùng, hoặc mất tiến độ sau khi lưu và tải lại.
- Map Goblin Forest Camp bị đổi hình hay hành vi sau khi tổng quát hóa bộ đọc layout.
- Thiết kế xong nhưng không vào game. Cuối mỗi đợt phải báo rõ cái gì đã vào Unity, cái gì chưa.

## 3. Ràng buộc

- Unity 6000.3.26f1, URP 17.3, Input System mới, Pixel Perfect, PPU 16, khóa ngang 16:9.
- Không đổi package, không xóa `.meta`/GUID, không đụng scene hay prefab nếu không cần. World chạy trong scene chiến dịch `GameplayPrototype_Phase4Test.unity` và dựng lúc chạy.
- Art pixel gốc theo skill `egead-canva-game-art`: cho xem một mẫu trước, duyệt xong mới làm đủ bộ. Không AA, đúng bảng màu, pivot ổn định. UI mới dùng lại kit trong game (Panel_Main, ruy băng xanh, nút gỗ, VT323 in hoa).
- Repo đang có khoảng 470 file chưa commit, việc dở của người dùng. Không đụng vào chúng. Commit của Tropical Field chỉ gồm file của Tropical Field.
- Cursor có thể sửa song song `WorldFoundation.cs` và `WorldContent.cs`, nên sửa tối thiểu ở các file này.

## 4. Các cách đã cân nhắc

| Cách | Mô tả | Đánh đổi | Kết quả |
|---|---|---|---|
| A | Mở rộng `FieldWorld.cs`: dựng map lúc chạy từ dữ liệu trong code | Ít file mới, nhưng bố cục nằm trong C#, khó chỉnh, mở rộng ra 4 vùng sẽ rối | Không chọn |
| **B** | **File layout JSON + bộ art, giống `Camp_Layout.txt` / `CampMap.cs`. Logic khám phá viết thành component dùng chung** | Vùng đầu tốn công tổng quát hóa bộ đọc layout. Từ vùng sau chỉ cần thêm layout và art | **Người dùng chọn** |
| C | Scene riêng vẽ bằng Tilemap trong Editor | Chỉnh trực quan nhất, nhưng lệch kiến trúc world dựng lúc chạy, đụng scene/prefab | Loại |

## 5. Những gì người dùng đã quyết

- Hướng: khám phá vùng mới. Trọng tâm: bí mật và rương ẩn.
- Phần thưởng: đồ hiếm cộng sưu tầm (bộ đếm và thưởng hoàn thành).
- Làm hẳn một vùng trước: **Tropical Field**.
- Quái: dùng lại và đổi màu, cộng **một boss nhỏ mới**.
- Claude tự làm trọn. Cách dựng: **B**.
- Đã duyệt phần mô tả: mở khóa sau Goblin Camp, map lớn khoảng 3–4 lần khung xám, khoảng 8–10 bí mật nhìn kỹ thì thấy, bộ đếm trên HUD/bản đồ, boss ở khu bí mật lớn nhất, ngoài phạm vi như mục 2.

## 6. Thiết kế

### 6.1 Bộ đọc layout chung
- Tổng quát hóa `CampMap` (`Assets/Scripts/Level/CampMap.cs`) để nhận một **map id**, gồm đường dẫn layout, manifest art và kích thước lấy từ `"size"` trong layout, thay vì hằng số `W=1600, H=1120` và đường dẫn Camp cứng.
- Gọi kiểu cũ `CampMap.Show(hero)` phải giữ nguyên hành vi Camp. Thêm cách gọi theo map id cho Tropical.
- File mới: `Assets/Resources/World/OutdoorMaps/Tropical_Layout.txt` và `Tropical_ArtKit_Manifest.txt`, art trong `OutdoorMaps/Tropical/`, dùng lại `Shared/` khi hợp.
- Layout có thêm các khóa mới cho khám phá: `secrets`, `chests`, `boss`. Bộ đọc của Camp bỏ qua các khóa nó không biết, vì `Js.SkipValue` đã có sẵn.

### 6.2 Bí mật
- 10 bí mật, mỗi cái có `id` ổn định (ví dụ `trop_s01`), một kiểu và một vùng kích hoạt.
- Các kiểu: **bụi rậm che lối** (đi vào thì mờ đi, lộ lối), **vách nứt hoặc gốc cây mục** (đánh vào thì vỡ, lộ lối), **sau thác nước** (đi xuyên qua), **lối khuất sau tán cây hoặc vách đá** (dùng lại `TreeCanopyOcclusion` hoặc `BuildingFade` cho hiệu ứng che và mờ).
- Mỗi bí mật có một **dấu hiệu nhìn thấy được**: lá rung, vết nứt, chim bay ra, ánh lấp lánh. Không câu đố, không phím mới. Chỉ dùng đi bộ, đánh thường và tương tác như hiện có, để chơi được cả bàn phím lẫn cảm ứng.
- "Tìm thấy" một bí mật là lúc lối ẩn được mở lần đầu. Lúc đó đặt cờ `WorldFlags` và hiện banner "BÍ MẬT x/10". Khi vào lại vùng, lối đã mở vẫn mở.

### 6.3 Rương ẩn và phần thưởng
- Dùng lại `FieldChest`, vì nó đã có cờ mở một lần, xử lý túi đầy và hoàn tác. Thêm bản ghi rương cho Tropical.
- **Bảng thưởng (Claude đề xuất, sẽ cân lại khi chơi thử):** 10 rương, mỗi bí mật một rương:
  - 4 rương mảnh trứng pet (`pet_egg_shard`, 2–3 mảnh),
  - 3 rương ngọc (`gem_ruby`, `gem_sapphire`, `gem_emerald`, mỗi loại 1),
  - 2 rương xu nhiều kèm vật liệu,
  - 1 rương trong khu sâu nhất chứa một `pet_egg`.
  - Mọi số lượng phải tôn trọng giới hạn hiện có (ví dụ tối đa 3 ngọc mỗi loại).
- **Thưởng hoàn thành 10/10 (Claude đề xuất):** một món trang trí nhà riêng của vùng (tượng hoặc cây nhiệt đới đặt được ở Home) kèm một danh hiệu ghi trong save. Đây là phần sưu tầm, không thêm sức mạnh. Nhận một lần qua `PendingRewards` hoặc banner. Món trang trí thêm một dòng vào bảng `HomeDecor.Defs` (đã có sẵn kiểu cây/bụi 1×0.6), cần thêm 1 sprite.

### 6.4 Boss nhỏ mới
- Một quái mới: sprite, bộ animation idle/walk/attack/hurt/death và 1–2 đòn có báo trước, theo kiểu telegraph đã có ở dungeon ải 5.
- Thêm vào roster như các quái R2C khác, thêm một `RegionBossRecord` mới, dùng `BossArea` hiện có cho vùng boss.
- Đứng trong khu bí mật lớn nhất. Hạ lần đầu nhận **trang bị riêng của vùng**, một món mới trong `Gear` theo cùng khuôn blade/armor/charm, chỉ số nằm trong khoảng các món đã có. Vào lại vùng thì boss xuất hiện lại theo luật `reentry` hiện có, nhưng không trả trang bị lần hai.
- Hình dáng boss: Claude vẽ một mẫu cho người dùng duyệt trước khi làm đủ bộ.

### 6.5 Quái thường
- Khoảng 6 bãi quái dọc đường và nhánh: Dryad, Satyr, Dryad Rider đổi màu nhiệt đới (palette swap lúc nạp hoặc sheet tô lại). Cấp tương đương hoặc cao hơn chút so với dungeon Goblin Camp.
- Dùng `EnemySpawner` như `CampMap.SpawnFoes`.

### 6.6 Mở khóa, vào và ra
- `region_tropical` hiện đang `unlock = "always"`. Đổi thành mở khi `DungeonProgress.StageCleared(<chỉ số dungeon Goblin Camp trong DungeonCatalog>, 5)`, khóa save `dg.cleared.<n>` (người làm tra chỉ số đúng trong `DungeonCatalog.cs`, không đoán). Lúc còn khóa, bản đồ hiện biển khóa kèm dòng điều kiện.
- Vào từ trang MORE (`WorldNavigator.ShowField`). Thay khung xám `zone_field_tropical` bằng map layout mới. Có cổng về làng như các vùng khác.
- Ward post cũ của khung xám Tropical: chuyển thành một bãi quái trong layout mới hoặc bỏ. Đây là quyết định của Claude, ghi lại trong báo cáo.

### 6.7 UI
- Bộ đếm "BÍ MẬT x/10" trên HUD khi ở trong vùng, kèm số đó trên trang bản đồ. Dùng kit UI trong game, không thiết kế lại UI hiện có.

### 6.8 Lưu game
- Mọi cờ đi qua `WorldFlags` hoặc `WorldSave` hiện có, khóa có tiền tố `trop_`. Không đổi định dạng save `gw.v1`.
- Trước khi test, sao lưu và khôi phục PlayerPrefs bên trong Unity (không dùng reg export).

## 7. Kiểm tra (Claude tự làm)
- EditMode test cho phần logic: đọc layout Tropical, bí mật đặt cờ một lần, bộ đếm, rương không trả hai lần, thưởng hoàn thành một lần, mở khóa theo ải 5, boss không trả trang bị hai lần.
- Hồi quy: Goblin Forest Camp dựng y như trước, so ảnh trước và sau (`CampMap.Shoot`).
- Play Mode: vào vùng, đi tìm vài bí mật, mở rương, lưu, tải lại, vào lại vùng. Chụp màn hình làm bằng chứng. Ghi PASS, FAIL hoặc NOT TESTED đúng sự thật, kể cả phím bàn phím.

## 8. Để người làm tự quyết
- Cách tổng quát hóa `CampMap` cụ thể (tham số hóa hay tách lớp đọc layout), miễn Camp không đổi.
- Vị trí cụ thể từng bí mật và bãi quái trên layout.
- Palette đổi màu quái, chỉ số boss và trang bị trong khoảng các món hiện có, chi tiết hiệu ứng lộ lối.
- Chia đợt: (1) bộ đọc layout + map trống đi được, (2) bí mật + rương + bộ đếm, (3) quái + boss, (4) mở khóa + UI + thưởng hoàn thành. Hết mỗi đợt báo cái gì đã vào game.
