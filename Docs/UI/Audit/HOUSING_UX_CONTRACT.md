# Housing UX — logic contract cho Cursor (H1–H3)

Nguồn: `Docs/UI/Audit/HOUSING_UX_AUDIT.md`, mục A1, B4 và E4. Phần UI đã xong (2026-10-30, Claude, chưa commit). Contract này chỉ gồm phần logic.

## H1 — Save cũ không được đọc (A1, ưu tiên cao)
- **Hiện trạng:** `Application.companyName/productName` = `Egeadstudio/Hearthvale`. PlayerPrefs trên Windows Editor/Standalone nằm ở `HKCU\Software\Unity\UnityEditor\Egeadstudio\Hearthvale`, hiện có 17 giá trị. Save cũ gồm 121 key `gw.v1.*` vẫn nằm ở `...\DefaultCompany\My project` và không còn được đọc. Ngoài ra còn key `Hearthvale\Hearthvale` (12 giá trị) từ một lần đổi tên trước đó.
- **Cần làm:** chạy migrate một lần lúc khởi động (trước khi `WorldSave` đọc), chỉ khi key mới chưa có cờ `gw.v1.migrated.company`:
  1. Đọc mọi value `gw.v1.*` ở key cũ.
  2. Với mỗi key, chỉ ghi khi key mới chưa có. Ngoại lệ: các key mà game mới tạo mặc định (`home.area`, `home.fixtures`, `home.stock.*`, `mail.*`, `clock.*`, `hero.hp`, `cd.*`) được ghi đè bằng giá trị cũ.
  3. Đặt cờ, rồi `PlayerPrefs.Save()`.
  4. Không xoá key cũ, để còn đường lùi.
- **Ngoài phạm vi:** Android/iOS dùng sandbox riêng theo package id. Nếu `applicationIdentifier` cũng đổi thì save trên máy thật không chuyển được bằng cách này, cần quyết định riêng.
- **Test:** sao lưu cả hai key từ trong Unity (eval Registry, không dùng `reg export`), chạy migrate, so số xu/gỗ/thư trong HUD, chạy lần 2 phải không thay đổi gì.

## H2 — Gộp 4 điểm tương tác trên nền nhà (B4)
- **Hiện trạng:** `slot_house`, `slot_building`, `slot_decor`, `slot_service` (DisplayName `HousingSlot` / `BuildingSlot` / `DecorationSlot` / `NPCServiceSlot`, Line là id) đặt cách nhau 1,5 ô ở y = 81,5. Người chơi đứng lệch một chút là đổi slot; tên kỹ thuật lộ ra màn hình (VI dịch thành "Ô nhà" nhưng EN vẫn lộ).
- **Cần làm:** chỉ còn **một** `WorldInteractable` cho người chơi, DisplayName `"Foundation"` (VI: "Nền nhà", Claude sẽ thêm bản dịch). Bấm vào thì gọi `BuildMode.Open()` + `BuildMode.SetTab(0)`. Ba slot còn lại vẫn giữ làm điểm neo vị trí cho `BuildMode.Defs[].slot` (ghost và `Taken()` dùng `GameObject.Find(slot)`), nhưng tắt `WorldInteractable` hoặc bỏ khỏi `Nearest`.
- **Giữ nguyên:** tên GameObject `slot_*` (BuildMode tìm theo tên), `Housing.Selected`/save key `gw.v1.flag.housing.selected`.
- **Test:** đứng ở bất kỳ đâu trên nền nhà, prompt luôn là "Nền nhà"; nút E tròn mở Xây dựng ở tab CÔNG TRÌNH; xây NHÀ GỖ vẫn đặt đúng móng.

## H4 — Điểm “Nền nhà” trùm lên luống rau (mới, 2026-10-31)
- **Hiện trạng:**
  - `WorldSites.SlotsOn` đặt `slot_house` (DisplayName “Foundation”, `Radius` mặc định 1.15) ngay trên luống rau trước nhà; luống ở local y ≈ 1, nền nhà ở y ≈ 1.5.
  - `WorldNavigator.Nearest` chọn điểm gần nhất, nên khi đứng ở luống thì gợi ý thường hiện “Nền nhà”.
  - Lúc đó bấm E mở chế độ Xây dựng chứ không phải chế độ ruộng (`FarmEntry`). Ảnh: `Docs/UI/screens_runtime/AUDIT_HOUSING_mk_farm_16x9.png` (trước khi vào chế độ ruộng), mockup `HOUSING_UX_MOCKUP_mobile_4_farm.png` mục 6.
- **Cần làm (chọn 1):**
  - (a) Khi nhà đã xây (`Housing.HasHouse`), thu `Radius` của Nền nhà còn ≈ 0.6 và dời tâm lên cửa nhà.
  - (b) Trong `Nearest`, `FarmEntry` đang bật thắng mọi điểm có `Seekable` khác.
- **Giữ nguyên:** tên `slot_*`, `BuildMode.Defs[].slot`, `Housing.Register`.
- **Test:**
  - đứng ở từng ô luống, gợi ý và icon nút E phải là Gieo/Tưới/Thu hoạch;
  - đứng sát cửa nhà, gợi ý phải là “Nền nhà”.

## H3 — Gợi ý bước tiếp theo cho người mới (phần logic của E4)
- **Cập nhật 2026-10-31 (mockup đã duyệt):** UI sẽ hiện kết quả `HousingNextStep()` thành thẻ “Việc tiếp: …” (nền plum, chữ vàng) ngay dưới bảng tên khu, ở cả mobile và PC. Khi có API, Claude thay `HousingHint()` bằng thẻ này.
  - **Bước cần thêm:** `HarvestReady` (có ô chín, kèm tên cây), `CollectEggs`, `ClaimMail` (thư có quà, đọc `Mailbox.HasGift`).
  - **Thứ tự ưu tiên đề xuất:** `HarvestReady` > `ClaimMail` > `CollectEggs` > `NeedResources` / `BuildHouse` > `HouseBuilding` > `PlantFirstBed` > `ExpandLand` > `None`.
  - **Trả về:** enum, kèm một chuỗi tham số (ví dụ tên cây) để UI dịch.
- **UI đã có:** `WorldNavigator.HousingHint()` ghép gợi ý từ trạng thái hiện có:
  - đang xây → "Nhà đang xây: N%";
  - đã có nhà → "Đến biển + để mở rộng đất…";
  - thiếu gỗ/đá → "Nhà cần 3 gỗ + 2 đá. Kiếm ở Khu tài nguyên.";
  - đủ → "Bấm XÂY DỰNG để xây nhà."
- **Cần logic:** một nguồn "bước tiếp theo" thật, để gợi ý không đoán:
  - `public static string HousingNextStep()` (hoặc enum) trong `Housing`/`WorldSites`, trả về `NeedResources | BuildHouse | HouseBuilding | PlantFirstBed | ExpandLand | CheckMail | None`, dựa trên save (nhà, luống `gw.v1.plot.*`/bed, `home.area`, thư chưa nhận);
  - cờ đã xem từng bước (`gw.v1.flag.tip.housing.<step>`), để mỗi gợi ý chỉ "nhấn mạnh" (banner) một lần, sau đó chỉ hiện ở thanh gợi ý.
- **Claude sẽ làm sau khi có API:** đổi `HousingHint()` sang đọc `HousingNextStep()`, thêm chuỗi VI và banner một lần.
- **Test:** save mới → NeedResources; thêm 3 gỗ + 2 đá → BuildHouse; đặt nhà → HouseBuilding; xong → PlantFirstBed…
