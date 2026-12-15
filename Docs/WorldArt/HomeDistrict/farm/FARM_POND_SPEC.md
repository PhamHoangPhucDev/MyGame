# Chi tiết 4 — Nông trại, ao, luống rau: spec art + UI (Claude)

Trạng thái: **ĐÃ DUYỆT** (2026-10-30). Logic thuộc Cursor: xem `FARM_POND_CONTRACT.md`.

**Đã làm:**
- Art ao v2: `Assets/Scripts/World/HomePondBake.cs`, gọi từ `HomeDistrict.BuildWater`. Bake mất 10 ms.
- Ẩn pond/garden/coop khỏi TRANG TRÍ (`BuildMode.IsLegacyDecor`).
- Ảnh kiểm tra: `Docs/UI/screens_runtime/FARM_*.png`.

**Chờ Cursor (F2–F6):** cỡ cọ 1/2X2/KÉO, vùng ✓/✕, hoàn tác hoàn đá, đổi nhãn "LAP CO". Phần UI §3 nối sau khi các API đó có.
Phạm vi: khu "Nhà ở" (`WorldZone.Housing`), build mode tab ĐẤT / TRANG TRÍ / CÔNG TRÌNH.

## 0. Hiện trạng và nguyên nhân

| Ảnh | Nội dung |
|---|---|
| `FARM_before_ponds_9x16.png` | Trái: ao trang trí `HD_PondBig` (vẽ tay). Phải: ao đào thử 12 ô bằng code (đã khôi phục save). Bờ răng cưa, mặt nước phẳng, không có gì trang trí. |
| `FARM_POND_v2_compare_x4.png` | So sánh x4: NOW (autotile 16 ô `PD_WaterTiles`), NEW (đề xuất), `HD_PondBig`. |

1. **Phân loại lẫn lộn.** `HomeDecor.Defs` còn `pond` (AO), `garden` (VUON RAU), `coop` (CHUONG GA) từ trước khi có tab ĐẤT (`HomeLand`: DAO AO, LUONG RAU) và công trình `chuong_ga` (`BuildMode.Defs`).
2. **Ao đào xấu.** Bộ tile 4 góc chỉ có 16 ô. Bờ ăn theo lưới 16 px, đường viền răng cưa, không có độ sâu, sen hay cỏ.
3. **Đào khó.**
   - Mỗi ô tốn 1 đá và phải qua một lần `SpendConfirm` (`BuildMode.PaintLand`).
   - Kéo theo từng ô một.
   - Hoàn tác (`YardHand.Undo`) trả lại nước nhưng **không hoàn đá**.

## 1. Phân loại lại (`MOCK_FARM_PC_tabs.png`)

| Tab | Gồm | Thay đổi |
|---|---|---|
| CÔNG TRÌNH | NHA GO, CHUONG GA, KHO THOC, XUONG MOC | Không đổi. CHUỒNG GÀ chỉ còn ở đây. |
| ĐẤT | DUONG DAT, LUONG RAU, DAO AO, LAP CO | Đề xuất đổi "CO" thành "LAP CO" để không nhầm với cỏ trang trí. Thêm hàng chọn cỡ cọ `1 / 2X2 / KEO`. |
| TRANG TRÍ | cây, bụi, rào, hoa, ghế, đèn… | Ẩn thẻ `pond`, `garden`, `coop`. Dữ liệu không bị xoá (xem contract F1). |

Tên giữ dạng không dấu viết hoa vì font PressStart2P không có dấu tiếng Việt. "VUON RAU" bỏ đi, chỉ còn "LUONG RAU".

## 2. Art ao đào v2

**Cách làm: nướng (bake) theo từng pixel, không dùng tile.** Lý do:
- Dùng cùng pipeline với nền cỏ/đất v2 đã duyệt (`HomeDistrict.BakeGround`: làm méo bằng noise rồi bo góc bằng morphology).
- Bờ không bám lưới 16 px và không lặp tile.
- Chất lượng tương đương blob 47 ô nhưng không cần vẽ 47 ô.

**Thuật toán chuẩn:** `tools/gen_pond.cs`, hàm `FarmPond.Mask` / `Render`.
1. Trường marching-squares từ đúng tập đỉnh nước `HomeLand` đang lưu, ngưỡng 0.5. Diện tích khớp collider hiện tại, `HomeLand.Blocks` không đổi.
2. Làm méo bằng noise tần số thấp, tối đa ±4 px (dưới ¼ ô), cộng ±0.75 px chi tiết.
3. Closing r5 rồi opening r6 để bo cả góc lõm lẫn góc lồi.
4. Tô màu bằng palette hiện có:
   - **Bờ xa (phía trên):** mặt đất 3 px `9A6E48 / 7E5A3A / 5E4230`, cùng màu "raised turf" của nền v2. Ngay dưới là dải bóng nước `3E6A84`.
   - **Bờ trái/phải:** 1 px đất `7E5A3A`.
   - **Bờ gần (phía dưới):** viền bọt `8CC0D4` và dải nước nông.
   - **Nước:** độ sâu theo khoảng cách tới bờ (`6AA8BE → 5E9AB4 → 4C86A0 → 427894`), hoà bằng noise và Bayer 4×4. Không có gradient mượt.
   - **Viền cỏ:** dải 1–2 px `507868 / 608878` ôm sát bờ, giống mép cát của nền v2.
5. Trang trí, đặt theo hash cố định nên mỗi lần rebuild không đổi chỗ:
   - Lá sen 7×5, khoảng 1/6 số ô có nước sâu; một nửa có hoa hồng hoặc trắng.
   - Cụm cỏ lác 3–5 lá trên bờ xa và hai bên, tối đa 1 cụm mỗi đoạn 20 px; lá cao có bông nâu.
   - Đá 6×4 nửa chìm ở bờ gần, tối đa 1 viên mỗi đoạn 24 px.
6. **Lấp lánh động:** 4 khung (dài 2 → 4 có điểm sáng → 3 → tắt), lệch pha theo hash, chỉ nằm trên nước sâu. Lưới thưa 23×15 px. Xem `FARM_POND_v2_glint_frames_x3.png`.

**Port vào Unity (Claude làm sau khi duyệt), chỉ trong `HomeDistrict.BuildWater`:**
- Thay các GameObject "Water" theo tile bằng **một** sprite `DugPondBaked`.
  - Texture tạo khi `Rebuild`, cùng kích thước nền (`WideU × Size` ô, 16 px/ô).
  - Sorting `GroundOrder + 40`, Point filter, không mipmap.
- Lấp lánh: một texture 4 khung hoặc một component nhỏ `DugPondFx` đổi khung mỗi 0.18 s, không cấp phát bộ nhớ mỗi frame.
- Collider `PondEdge` giữ nguyên như hiện tại.
- `PD_WaterTiles.png` giữ lại làm dự phòng, không xoá.
- Mục tiêu hiệu năng: bake dưới 15 ms một lần cho khu 34×18. Chỉ bake khi có nước.

## 3. Thao tác đào mới (`MOCK_FARM_9x16_drag.png`, `MOCK_FARM_9x16_done.png`, `MOCK_FARM_16x9_land.png`)

Giữ nguyên ngôn ngữ của Build UX v2: nút nổi ✓/✕, ghost xanh/đỏ, kéo-thả, nút LUI trên thanh trên.

**Cỡ cọ.** Có 3 nút `1`, `2X2`, `KEO`, áp dụng cho mọi cọ của tab ĐẤT. Mặc định cho DAO AO là KEO; các cọ khác mặc định là 1.

**KEO (vùng chữ nhật).**
1. Một ngón kéo để vẽ khung; hai ngón vẫn để nhìn và zoom như cũ.
2. Khi đang kéo:
   - Khung nét đứt màu cyan.
   - Ô hợp lệ có viền xanh nhạt, kèm **xem trước đúng hình ao** (art v2, alpha 0.72).
   - Ô bị chặn tô đỏ, kèm chip lý do (VUONG CAY, SUONG MU…). Ô bị chặn thì bỏ qua, không làm hỏng cả vùng.
3. Thả tay thì vùng **chờ xác nhận**: chưa trừ đá, chưa ghi save.
   - Thanh nổi phía trên khung: `[✓ đá N] [✕]`, kèm chip "N O".
   - Thiếu đá: nút ✓ chuyển xám, số tô đỏ, chip "THIEU DA".
4. ✓ đào cả vùng trong **một** giao dịch. ✕, ESC hoặc chạm ra ngoài thì huỷ.
5. Sau khi đào:
   - Toast "DA DAO N O  -N DA".
   - Nút LUI nhấp nháy viền vàng một lần.
   - Một lần LUI trả lại cả vùng và **hoàn đủ đá**.

**2X2.** Như cọ thường nhưng mỗi bước tô 2×2 ô quanh con trỏ. Chip trên đầu cộng dồn "+N O  -N DA". Một nét kéo bằng một lần hoàn tác. Không hỏi xác nhận từng ô: chỉ xác nhận một lần ở ô đầu của nét, khi tốn đá.

**Phím PC.** Kéo chuột để vẽ vùng; ENTER = ✓, ESC = ✕, CTRL+Z = LUI, `[` / `]` đổi cỡ cọ.

**Vị trí và an toàn hiển thị:**
- Thanh ✓/✕ nằm trên khung. Nếu chạm thanh trên hoặc tai thỏ thì lật xuống dưới khung (quy tắc C-float của Build UX v2).
- Chip nằm trong khung an toàn.
- Màn 9:16: khay dưới thu gọn còn 50 ref px (thẻ đang chọn và hàng cỡ cọ).

## 4. Kiểm tra sau khi làm (bước 3)

- Play Mode ở 9:16 (1080×1920 dọc), 16:9 (1920×1080) và PC; Console 0 lỗi.
- Chụp `Docs/UI/screens_runtime/FARM_*.png`: tab TRANG TRÍ đã lọc, ao v2 ở các hình dạng, vùng kéo ở 3 trạng thái (hợp lệ, có ô bị chặn, thiếu đá), kết quả và LUI.
- Sao lưu `gw.v1.*` bằng Unity eval trước khi có click thật; khôi phục và đối chiếu sau khi xong.

## Tệp

- Generator: `tools/gen_pond.cs` (art), `tools/gen_farm_mock.cs` (mockup). Nền chụp sạch: `tools/bg/`.
- Chạy (PowerShell, gốc project): `Add-Type -Path "Docs\WorldArt\HomeDistrict\farm\tools\gen_pond.cs","Docs\WorldArt\HomeDistrict\farm\tools\gen_farm_mock.cs" -ReferencedAssemblies System.Drawing; [FarmPond]::Run((pwd).Path); [FarmMock]::Run((pwd).Path)`
