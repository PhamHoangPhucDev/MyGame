# Frozen Field — vùng khám phá thứ hai (design)

Ngày: 2026-12-12 · Nhánh: `reference_rebuild_r2c` · Người làm: Claude tự làm trọn (art + Unity + kiểm tra), chạy từ checkout chính.
Khuôn mẫu: `Docs/superpowers/specs/2026-12-12-tropical-field-design.md` và báo cáo `Docs/WorldArt/Tropical/TROPICAL_FIELD_REPORT.md`. Mục nào không nói khác thì làm như Tropical.

## 1. Ý định và lý do

Cùng mục tiêu với Tropical: làm game sâu hơn bằng **khám phá vùng đất mới**, trọng tâm là bí mật, rương ẩn, đồ hiếm và đồ sưu tầm. Frozen là vùng thứ hai và nối tiếp Tropical: **hạ Thần Giữ Rừng thì mở Frozen**, tạo thành một chuỗi khám phá. Người chơi phải thấy rõ đã sang một vùng khác hẳn (băng tuyết), chứ không phải "Tropical phủ tuyết".

Đây cũng là lần đầu khuôn Tropical được dùng lại. Những chỗ trong code đang ghi cứng "Tropical" phải được tổng quát hóa để vùng thứ ba không cần sửa lại lần nữa.

## 2. Mục tiêu / không làm / thất bại

**Mục tiêu**
- Một map ngoài trời cùng cỡ Tropical (1600×1120 px). Đi từ cửa vào phía dưới lên dải núi băng phía trên, khoảng 6 bãi quái rải theo đường chính và các nhánh.
- 10 bí mật, 10 rương ẩn, bộ đếm "BÍ MẬT x/10" (HUD và trang bản đồ), thưởng tìm đủ: một decor **tượng băng** đặt được ở Home và danh hiệu **FROST EXPLORER**.
- Một mini boss băng mới, có đòn đập báo trước. Hạ lần đầu rơi một món trang bị hiếm của vùng.
- Quái thường dùng lại roster có sẵn, **nhuộm màu băng**, mạnh khoảng Lv.6–9.
- Khóa đến khi hạ Thần Giữ Rừng lần đầu.

**Không làm lần này**
- Volcanic, Aquatic, Sky. Quái thường vẽ mới. Sát thương lạnh, trơn trượt hay cơ chế di chuyển mới. Câu chuyện, lời thoại, câu đố.
- Không đổi Tropical, Camp, combat, class hay dungeon (ngoài phần tổng quát hóa không đổi hành vi).

**Coi là thất bại dù code chạy**
- Map nhìn như Tropical đổi màu.
- Tropical hoặc Camp đổi hình hay hành vi sau khi tổng quát hóa (dấu vân Camp phải giữ `d5654bbcc5df52f9` / 2571; test Tropical phải PASS).
- Frozen mở trước khi hạ Thần Giữ Rừng, hoặc vẫn khóa sau khi đã hạ (kể cả lần hạ lúc túi đầy).
- Nhận thưởng hai lần, hoặc mất tiến độ sau khi lưu và tải lại.

## 3. Ràng buộc
Như Tropical mục 3: Unity 6000.3.26f1, URP, Input System mới, PPU 16, ngang 16:9. Không đổi package hay `.meta`/GUID, không lưu scene/prefab. Art pixel gốc: cho xem một mẫu, duyệt xong mới làm đủ bộ. Commit chỉ gồm file của Frozen. File có thay đổi chưa commit của người dùng thì commit từng phần (bản `.before` + patch), và 12 file PetBoard đã stage phải giữ nguyên. PlayerPrefs sao lưu và khôi phục bên trong Unity.

## 4. Các cách đã cân nhắc

Phần code chỉ có một cách hợp lý: dùng lại khung khám phá của Tropical (layout + `CampMap` + `ExploreRegion`). Lựa chọn nằm ở bộ art:

| Cách | Mô tả | Đánh đổi | Kết quả |
|---|---|---|---|
| A | Đổi bảng màu bộ art Tropical sang băng | Nhanh nhất (~1/3 công vẽ), nhưng vẫn là dáng cọ và tán rộng, nên nhìn ra Tropical phủ tuyết | Không chọn |
| **B** | **Vẽ bộ art băng mới (nền tuyết, thông phủ tuyết, đá băng, tường và thác băng). Đồ không mang dấu vùng (rương, cửa hang, lấp lánh) dùng chung từ `Shared/`** | Tốn công vẽ hơn, nhưng là vùng mới thật | **Người dùng chọn** |
| C | Lai: nền và cây vẽ mới, phần còn lại đổi màu từ Tropical | Ở giữa về công sức, nhưng hai kiểu art dễ lệch nhau | Không chọn |

## 5. Những gì người dùng đã quyết
- Vùng tiếp theo: **Frozen Field**.
- Mở khóa: **hạ Thần Giữ Rừng** (boss Tropical).
- Quái thường: **dùng lại quái có sẵn, nhuộm màu băng**.
- Bộ art: **cách B**, vẽ bộ mới.
- Giữ công thức của Tropical: 10 bí mật, 10 rương, mini boss rơi đồ hiếm, thưởng tìm đủ là decor + danh hiệu (Claude đề xuất, người dùng không phản đối).

## 6. Thiết kế

### 6.1 Tổng quát hóa phần đang ghi cứng "Tropical"
Mỗi chỗ dưới đây chuyển thành dữ liệu theo vùng. Cách làm do người làm chọn, miễn Tropical giữ nguyên hành vi:
- `OutdoorMaps` (`Ids` và cách gán `regionId`): thêm `Frozen` → `region_frozen`.
- `ExploreRegion.MobTint`: bảng màu theo map. Frozen nhuộm xanh băng; boss không nhuộm.
- `ExploreRewards`: decor và danh hiệu thưởng tìm đủ lấy theo vùng (Tropical: `trop_idol` / TROPIC EXPLORER; Frozen: `frost_statue` / FROST EXPLORER).
- `ExploreRegion.LockText`: câu khóa theo điều kiện của vùng.
- `WorldFoundation.FieldUnlocked`: thêm điều kiện mới cho Frozen (6.6).

### 6.2 Map và bộ art
- File mới: `Assets/Resources/World/OutdoorMaps/Frozen_Layout.txt` và manifest art, art trong `OutdoorMaps/Frozen/`. Sinh bằng công cụ giống `Docs/WorldArt/Tropical/tools/` (đặt ở `Docs/WorldArt/Frozen/tools/`).
- Vẽ mới: nền tuyết và băng (mặt đất, lối đi giẫm tuyết, hồ đóng băng thay nước), dải vách băng phía trên, thông phủ tuyết (vài cỡ, có tán che), bụi và cỏ dưới tuyết, đá băng, đống tuyết, tường băng nứt + mảnh vỡ, thác băng.
- Bản mẫu đầu tiên cho người dùng duyệt: một ô cảnh nhỏ gồm nền, thông, đá, vách băng. Duyệt xong mới vẽ đủ bộ.
- `FieldMapRecord` của `zone_field_frozen` thêm `layoutMap = "Frozen"`. Bãi Satyr, điểm thu thập herb và rương `chest_field_frozen` (cho `quest_token`) của khung xám cũ sẽ không còn chạy. Đã tra: `quest_token` còn có từ loot goblin, `act_chest` và `WorldSites`, nên bỏ rương này không làm mất nguồn nào (Tropical cũng đã bỏ rương cũ như vậy).

### 6.3 Bí mật
- 10 bí mật, id `frost_s01`…`frost_s10`, dùng lại 4 kiểu của `ExploreSecret` với art băng:
  - đống tuyết thay bụi cây: đi vào thì lộ lối;
  - tường băng nứt thay vách đá nứt: đứng sát và bấm R/Space/F hoặc chạm để đập;
  - hang sau thác băng thay màn thác: phải chạm được từ chân vách, vì vách giờ có đường chặn;
  - tán thông phủ tuyết thay tán cây.
- Mỗi bí mật có dấu hiệu lấp lánh như Tropical. Không phím mới.

### 6.4 Rương ẩn và thưởng
- 10 rương `frost_c01`…`frost_c10`, mỗi bí mật một rương. Mở rương cũng tính bí mật đứng trước nó.
- **Bảng thưởng (Claude đề xuất, quý hơn Tropical một bậc):**
  - 3 rương mảnh trứng pet (3–4 mảnh);
  - 3 rương ngọc (mỗi loại ruby/sapphire/emerald 1–2, không vượt giới hạn 3);
  - 2 rương xu nhiều (60–80) kèm vật liệu;
  - 2 rương `mystery_pet_egg`, một trong số đó nằm ở khu sâu nhất.
- Tìm đủ 10/10 → `frost_statue` (thêm một dòng `HomeDecor` + 1 sprite + case trong `HomeDistrict`, như `trop_idol`) và `title.region_frozen` = FROST EXPLORER, mỗi thứ một lần.

### 6.5 Mini boss
- Một quái băng mới: sheet 64px, Down/Up/Side (Side quay trái), Idle/Walk/Attack/Hurt/Death, vòng báo trước 6 khung + vết nứt, chạy bằng `CyclopsSlam` như Thần Giữ Rừng. Import bằng một script editor giống `R2CTropicalBossSetup.cs`, thêm 1 dòng roster.
- Mạnh hơn Thần Giữ Rừng (Lv.8–9). Đứng trong khu bí mật lớn nhất.
- Hạ lần đầu rơi một món trang bị mới của vùng, chỉ số cao hơn Warden Charm nhưng trong khoảng các món đã có. Game hiện có 3 ô `weapon`, `armor`, `accessory`. Chọn **`armor`** (Claude quyết) để không cạnh tranh với Warden Charm và không dính vũ khí riêng từng class. Món này cần icon 16×16 riêng.
- Tên và hình: Claude vẽ bản mẫu cho người dùng duyệt trước khi làm đủ bộ.

### 6.6 Mở khóa
- Thêm một cờ **"đã hạ boss vùng"**, đặt ngay khi boss Tropical chết, kể cả khi túi đầy và chưa nhận được bùa. Hiện tại chỉ có cờ "đã nhận bùa", mà cờ này không được đặt khi túi đầy, nên không dùng được làm điều kiện mở.
- Người chơi đã hạ Thần Giữ Rừng trước bản này chỉ có cờ "đã nhận bùa". Cờ đó cũng phải được tính là đã hạ, để họ không bị khóa lại.
- `region_frozen` đổi `unlock` từ `"always"` sang điều kiện này. Lúc khóa: trang bản đồ hiện ĐÃ KHÓA, vào bị chặn kèm dòng "CẦN HẠ THẦN GIỮ RỪNG" (bản tiếng Anh: "DEFEAT THE VINE WARDEN").

### 6.7 UI và lưu game
- Dùng lại `ExploreHud`, trang bản đồ của Tropical, và phần sửa tên minimap (nằm trong file chưa commit của người dùng, đã chạy chung cho mọi map layout).
- Mọi cờ qua `WorldFlags` / `ExploreLedger`, khóa tiền tố `frost_`. Không đổi định dạng save.

## 7. Kiểm tra (Claude tự làm)
- EditMode: đọc layout Frozen (10 bí mật, 10 rương, boss), bảng màu theo map, thưởng theo vùng, điều kiện mở Frozen (chưa hạ → khóa; hạ lúc túi đầy → mở; chỉ có cờ bùa cũ → mở), cùng các test Tropical cũ vẫn PASS.
- Hồi quy: dấu vân Camp không đổi. Tropical giữ được bí mật, thưởng, boss và khóa.
- Play Mode: vào Frozen, tìm vài bí mật bằng phím thật, mở rương, hạ boss, kiểm tra camera và đường chặn vách. Chụp ảnh, console 0 lỗi, PlayerPrefs khôi phục 200/200. Ghi PASS, FAIL hoặc NOT TESTED đúng sự thật.

## 8. Để người làm tự quyết
- Cách tổng quát hóa ở 6.1.
- Vị trí bí mật và bãi quái. Màu nhuộm cụ thể. Chỉ số boss và món rơi trong khoảng nêu trên.
- Chia đợt: (1) tổng quát hóa + art mẫu + map đi được, (2) bí mật, rương, thưởng, (3) quái + boss, (4) mở khóa + báo cáo. Hết mỗi đợt báo cái gì đã vào game.
