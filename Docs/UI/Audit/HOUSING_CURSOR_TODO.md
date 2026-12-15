# Khu Nhà ở: việc còn lại cho Cursor (UI + logic)

Cập nhật 2026-10-31. Nguồn:
- Báo cáo rà soát: `HOUSING_UX_AUDIT.md`
- Contract H1–H4: `HOUSING_UX_CONTRACT.md`
- Mockup đã duyệt: `HOUSING_UX_MOCKUP_*.png`

Bố cục chỉ còn 16:9 ngang, gồm mobile và PC. Font là VT323 có dấu: cỡ chữ đi qua `UiKit.Fs()`, chữ đi qua `Loc` / `LocText`.

## Đã xong, không làm lại
- **H1:** chuyển save cũ sang (`CompanySaveMigrate.cs`).
- **H2:** gộp các điểm trên nền thành một điểm "Nền nhà" (`WorldSites.SlotsOn`).
- **H3:** `Housing.HousingNextStep()` và thẻ "Việc tiếp" (`WorldServices.RefreshNextStep`), có bản dịch.
- **UI của Claude:** các mục B1, B3, C1–C3, D1, D2, E1–E4 trong audit; font VT323; các mục trong mockup (ẩn BUFF, chấm hộp thư, mờ skill, ẩn nút E khi xây, chip lật lên, nền gợi ý, icon E ở ruộng, phím [B]).

---

## A. Logic — ưu tiên cao

### A1. "Nền nhà" trùm luống rau (contract H4)
- **Lỗi:** đứng ở luống trước nhà thì gợi ý hiện "Nền nhà", bấm E mở chế độ Xây dựng thay vì vào ruộng.
- **File:** `Assets/Scripts/World/WorldSites.cs` (`SlotsOn`, `slot_house`); `WorldNavigator.Nearest`.
- **Sửa (chọn 1):**
  - (a) Khi `Housing.HasHouse`, đặt `Radius` của Nền nhà ≈ 0.6 và dời tâm lên cửa nhà.
  - (b) Trong `Nearest`, `FarmEntry` đang bật thắng các điểm khác.
- **Xong khi:**
  - đứng ở từng ô luống, gợi ý và icon nút E là Gieo / Tưới / Thu hoạch;
  - đứng sát cửa nhà thì hiện "Nền nhà".

### A2. Ngôn ngữ mặc định bị ghi EN
- **Lỗi:** `Loc` mặc định VI khi chưa có key, nhưng save trong Editor đang có `gp.language = 0` (EN), nên game hiện tiếng Anh. Trong code không có chỗ nào gọi `Loc.Set` (grep), nên nhiều khả năng key được ghi từ màn Cài đặt (`Loc.Toggle`) hoặc từ lúc chuyển save (H1).
- **Sửa:**
  - kiểm tra `CompanySaveMigrate` có chép `gp.language` từ save cũ không. Nếu có, bỏ key này khỏi danh sách chép;
  - màn Cài đặt hiện rõ ngôn ngữ đang chọn.
- **Xong khi:** save mới (không có key) vào game là tiếng Việt; đổi ngôn ngữ ở Cài đặt vẫn được lưu.

### A3. Hoàn tác khi đào ao không trả đá (FARM_POND_CONTRACT F5)
- **File:** `YardHand.Undo`.
- **Xong khi:** đào 3 ô rồi hoàn tác thì nước biến mất và số đá trở về như cũ.
- **Cũng cần soát:** các mục còn mở F2–F4, F6, F9 trong `Docs/WorldArt/HomeDistrict/farm/FARM_POND_CONTRACT.md`, và C1–C10 trong `Docs/WorldArt/HomeDistrict/build/BUILD_UX_V2_CONTRACT.md` (các chỗ `TODO(C1)`, `TODO(C3/C11)`, `TODO(C5)` trong `BuildUxView.cs` / `BuildMode.cs`).

---

## B. UI — Cursor làm luôn

### B1. Gợi ý ở làng ghi phím bàn phím trên mobile
- **Hiện tại:** "Biển chỉ đường dẫn ra ngoài. E: nói chuyện. I: mở túi." xuất hiện cả trên điện thoại.
- **File:** `WorldNavigator.ZoneHint()` (nhánh Hub).
- **Sửa:** khi `UiKit.IsMobile`, dùng câu không nhắc phím, ví dụ "Biển chỉ đường dẫn ra ngoài. Chạm nút tròn để nói chuyện." (thêm bản dịch vào `Loc.Village.cs`).
- **Xong khi:** mobile không còn chữ "E:" hay "I:"; PC giữ nguyên câu cũ.

### B2. Bảng tên quái đè lên nhau
- **File:** `Assets/Scripts/Enemy/EnemyWorldUI.cs` (phần keep-out / nudge; trường `maxNudge` đang không được dùng).
- **Sửa:** quái đứng sát nhau thì đẩy bảng tên lệch theo chiều dọc, hoặc chỉ hiện tên quái gần người chơi nhất. Thanh máu luôn hiện.
- **Xong khi:** ở L1 đợt 1 (3 goblin đứng sát), không có chữ nào đè lên nhau.

### B3. Phím trên thanh hạt ở PC
- **File:** `HomeFarm.cs` (`KeyButton`).
- **Hiện tại:** trên PC, "Q" / "R" chỉ là chữ vàng.
- **Sửa:** dùng ô phím `UI_KeyCap` giống thanh gợi ý (xem mockup `pc_3_farm`).
- **Xong khi:** PC thấy ô phím [Q] và [R] hai bên thanh hạt.

### B4. Thẻ "Việc tiếp" theo mockup
- **File:** `WorldServices.cs` (`_nextStepPlate`).
- **Soát lại:** nền plum, viền 1 px, chữ vàng, nằm ngay dưới bảng "Ở: Nhà ở", không đè nút XÂY DỰNG hay túi/bản đồ. Cỡ chữ đi qua `UiKit.Fs`.
- **Xong khi:** khớp mockup `mobile_1_home` mục 3, có dấu tiếng Việt, cập nhật ngay khi trạng thái đổi (chín cây, nhận quà…).

---

## C. Kiểm tra còn thiếu

### C1. Bố cục PC chưa chạy được trong Editor
- **Lý do:** `UiKit.IsMobile` trả `true` khi ở Editor.
- **Thêm:** công tắc test, ví dụ `UiKit.ForceDesktop` (static, chỉ dùng trong Editor) để giả lập PC.
- **Kiểm theo mockup `pc_1/2/3`:**
  - hàng skill 1–5 + R ở giữa đáy, không có joystick và nút E tròn;
  - ô phím [B] trên nút XÂY DỰNG;
  - thanh gợi ý có ô phím [E];
  - chế độ xây có gợi ý "NHẤP / E ĐẶT  R XOAY  ESC HỦY" và phím dưới thanh nổi;
  - ruộng có "NÔNG TRẠI [ESC]", chữ "THU HOẠCH E" nổi trên ô, phím Q/R.

### C2. Thanh máu boss Warlord (L5, trận 3)
- **Hiện tại:** mới kiểm tra bản dịch tên ("Thủ Lĩnh Gobrider Lv.8"), chưa chụp màn.
- **Kiểm:** tên có dấu, không bị cắt (tiêu đề BossHud đã cho tràn dọc).

### C3. Trứng gà, dọn rác, tưới cây
- **Hiện tại:** chưa chạy thử với save có dữ liệu.
- **Kiểm:** icon nút E (IC_Pickup / IC_Harvest / IC_Water), thanh giữ để dọn rác (`HomeClearFx`), phản hồi "Túi đầy".

---

## Quy tắc khi test
- **Sao lưu save trước khi bấm thật:** đọc key `HKCU\Software\Unity\UnityEditor\Egeadstudio\Hearthvale` bằng Unity eval (`Microsoft.Win32.Registry`), rồi khôi phục và so khớp sau khi test. Không dùng `reg export`.
- **Không sửa script khi đang ở Play Mode.**
- **Game view nhóm Android:** index 6 = 1920×1080. Index 5 (dọc) không còn dùng.
- **Ảnh chụp:** lưu tạm vào `Assets/UiShots`, sau đó chuyển sang `Docs/UI/screens_runtime/` rồi xoá cả thư mục lẫn file `.meta`.
- **Console:** phải 0 lỗi. Báo kết quả theo VERIFIED / FAILED / NOT_RUN.
