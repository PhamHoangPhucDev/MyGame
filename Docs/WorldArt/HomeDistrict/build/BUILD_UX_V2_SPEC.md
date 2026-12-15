# Build UX v2: xây, đặt decor, đổi đất, gỡ (map "Nhà ở")

Trạng thái: **BẢN NHÁP, chờ chủ dự án duyệt** (2026-10-30). Chưa sửa code.
Style: theo `Docs/UI/Reference/GAME01_UI_VIDEO_REFERENCE.md` và sidebar plum đã duyệt (`BUILD_MODE_HANDOFF.md`). Học **mẫu tương tác** của game xây làng trên mobile kiểu Clash of Clans (thả công trình, nút ✓/✕ trên công trình, chạm để chọn rồi kéo để dời). Không dùng art, layout hay icon của họ.
Mockup: `ux_v2/MOCK_*.png`. Ảnh hiện trạng: `ux_v2/BUILDUX_before_*.png`.
Phần logic Cursor cần làm: `BUILD_UX_V2_CONTRACT.md`.

---

## 0. Hiện trạng và điểm khó dùng (khảo sát 2026-10-30)

Đã có sẵn: sidebar/bottom sheet plum, 4 tab, ghost xanh/đỏ, `YardHand` (kéo 1 ngón để pan khi tay rỗng, nét vẽ đất, nút TICK/HUY/XOAY/LUI/DOI/CAT/XONG), `HomeDecor.TryMove`, hoàn tác 1 nét đất, tăng tốc `Skip`.

| # | Vấn đề | Bằng chứng |
|---|---|---|
| P1 | **Nút TICK đặt đồ tại chỗ nút, không phải chỗ ghost.** `HomeDecor.CursorRaw()` lấy vị trí ngón tay/chuột mới nhất, kể cả khi đang bấm nút UI. Chuột di đến TICK là ghost nhảy theo. | Đọc code (`HomeDecor.CursorRaw`, `YardHand.Confirm`). Chưa tái hiện bằng click thật để tránh hỏng save. |
| P2 | Nút TICK/HUY/DOI/CAT/XONG nằm cố định giữa màn (16:9) hoặc ở 1/4 trên (9:16), xa ghost và xa công trình đang chọn; ở 9:16 đè lên bảng trạng thái nhà. | `before_9x16_pick`, `before_9x16_select`, `before_16x9_pick` |
| P3 | Đặt cần **2 lần xác nhận** (TICK → "XAC NHAN ... TICK"), dù giá đã có trên thẻ. | `SpendConfirm` trong `TryPlace`, `HomeDecor.TryPlace` |
| P4 | Trên cảm ứng ghost đi theo ngón tay nên bị ngón che; không có "thả ghost ở giữa màn rồi kéo". | `CursorRaw` |
| P5 | Không có lý do khi ghost đỏ (dòng gợi ý đỏ nhưng ghi "DANG CAM ... TICK DAT"). Lý do thật (`Fit`, `Check`) bị `YardHand.Status` che. | `RefreshUi` dòng 902 |
| P6 | Thẻ không có thời gian xây, icon gỗ/đá; chữ xuống dòng xấu ("CHUONG / GA / GO / 999/2"). Công trình khoá chỉ ghi chữ đỏ. | `before_9x16_pick` |
| P7 | Công trình đã xây **không chọn được**: không dời, xoay, xem thông tin, tăng tốc riêng. `Skip` chỉ nhắm `_pick`/`_last`. Chỉ decor có DOI/CAT. | `YardHand.Tick` (Selected bỏ qua site) |
| P8 | Không có lưới. Ghost decor chỉ có ô chân, công trình không có ô chân. | ảnh |
| P9 | Không zoom (không pinch, không con lăn). | `CameraFollow` chỉ có pan |
| P10 | Hoàn tác chỉ 1 nét đất; không hoàn tác đặt/dời/cất decor. Không đếm số ô của nét. | `YardHand.Undo` |
| P11 | Phím: E/R/Z/Tab/1–4/ESC; chuột phải vừa pan vừa được ghi "XOA RMB" ở tab Đất (thực tế RMB chỉ pan). Mobile không có nút thoát rõ ngoài ✕ nhỏ. | `TickKeys`, hint dòng 906 |
| P12 | Trang trí 9 trang × 4 thẻ, phải bấm ‹ › nhiều. "CHUONG GA" vừa là công trình vừa là decor. | `before_9x16_decor` |
| P13 | Không có phản hồi khi đặt (bụi chỉ là 1 ô blueprint 0.4 s, không âm thanh/rung, không số tài nguyên bay). | `Puff` |
| P14 | `YardHand` không reset static khi vào Play lại (Selected cũ còn hiện DOI/CAT/XONG). | ảnh `before_16x9_pick` |
| P15 | Không xét safe area (tai thỏ, thanh home) trong build HUD. | `ShowUi` |

---

## 1. Nguyên tắc

1. **Một ngôn ngữ cử chỉ** cho mọi nền tảng: chạm/nhấp = chọn, kéo = di chuyển thứ đang chọn, kéo nền = pan, pinch/con lăn = zoom.
2. **Hành động nằm cạnh vật thể**: thanh nổi ✓ ✕ ⟲ ngay trên ghost; menu ngữ cảnh ngay dưới công trình đang chọn.
3. **Ghost không dính vào ngón tay**. Ghost có vị trí riêng ("aim"), chỉ đổi khi kéo ghost hoặc rê chuột ngoài UI. Bấm nút UI không làm ghost nhảy.
4. **Một lần xác nhận**: giá hiện trên thẻ và trên nút ✓. Riêng thao tác tốn xu (tăng tốc) và đào ao vẫn có bước xác nhận.
5. Luôn có **lý do** khi không đặt được, sát ghost.

---

## 2. Vào và thoát chế độ xây

| | Mobile 9:16 | Mobile 16:9 | PC |
|---|---|---|---|
| Vào | Nút **XAY** (búa) cột trái, như hiện tại | như 9:16 | phím **B** hoặc nút XAY DUNG trên bảng nhà |
| Thoát | Nút **XONG** (xanh) góc trên phải của thanh trên | như 9:16 | **ESC** (lùi từng bước: huỷ ghost → bỏ chọn → về tab 0 → thoát), **B** thoát ngay |

Khi vào:
- Camera chuyển sang "lỏng" (đã có `LooseFollow`), zoom ra 1 nấc (cần C7).
- Ẩn hotbar, prompt E, cột nút trái trừ XAY (đã có phần hotbar/prompt).
- Hiện **thanh trên** (top bar), plum, cao 20 px tham chiếu, nằm trong safe area:
  - Trái: nhãn **XAY DUNG** (xanh `#7ED67E`).
  - Giữa: tài nguyên `[gỗ] 12  [đá] 4  [xu] 999` (icon `BD_Icon_Wood`, `BD_Icon_Stone`, icon xu hiện có).
  - Phải: **⟲ LUI** (hoàn tác, mờ khi không có gì để lùi) và **XONG**.
  - Ở 16:9 thanh này chỉ rộng phần bên phải sidebar.
- Hiện **lưới** (mục 5).

Khi thoát: lưu (đã có `Flush`), tắt lưới, camera trở lại theo hero, zoom về mức cũ.

---

## 3. Chọn từ thẻ

Bố cục giữ nguyên: sidebar trái (16:9), bottom sheet cuộn ngang (9:16). Thay đổi bên trong thẻ:

```
┌──────────────────┐   thẻ 16:9 (138×44)          thẻ 9:16 (64×96)
│ [hình]  CHUONG GA│                              ┌────────┐
│  36×36  [g]2 [d]0│  ← chip giá: icon + số       │ [hình] │
│         ⏱ 20s    │  ← thời gian xây             │CHUONG GA│ (1 dòng, co chữ)
└──────────────────┘                              │[g]2 [d]0│
                                                  │ ⏱ 20s  │
                                                  └────────┘
```

- Chip giá: số trắng khi đủ, **đỏ `#E04848`** khi thiếu (chỉ chip thiếu đổi màu, không đổi cả thẻ).
- Khoá cấp: hình xám 50 %, ổ khoá 8×8 ở góc, dòng "CAP 3". Chạm vẫn mở **tooltip** "CAN CAP 3" (không chọn được).
- Đã xây/đang xây: nhãn góc "XONG" (xanh) hoặc thanh tiến độ 2 px vàng `#D8B040` dưới thẻ + "45%".
- Decor: góc phải dưới "x5"; hết hàng → hình xám, "x0".
- Đất: "MIEN PHI" hoặc "[d]1 / O".
- Tab Trang trí: bỏ phân trang 4 thẻ. Danh sách cuộn liền (ScrollRect đã có), thêm **lọc nhanh** 4 chip trên đầu: TAT CA / CAY / RAO / VAT. Phím `[ ]` vẫn đổi trang lọc trên PC.
- PC: rê chuột lên thẻ → tooltip plum: tên, giá, thời gian, mô tả ngắn, phím số.
- Phím số 1–9 chọn thẻ thứ n đang thấy.

Chọn thẻ → **thả ghost**:
- Mobile: ghost xuất hiện ở **ô hợp lệ gần tâm màn hình nhất** (cần C2 `FindSpot`), không phải dưới ngón tay. Bottom sheet thu gọn còn 1 hàng tab (cao 24 px) để thấy sân; chạm tab để mở lại.
- PC: ghost bám con trỏ chuột ngay (như hiện tại), nhưng không nhảy khi chuột vào UI.

---

## 4. Ghost: bám lưới, xanh/đỏ, lý do

- Ghost = sprite công trình/decor 55 % alpha, bám ô 1 đơn vị (đã snap).
- **Ô chân**: lát `BD_BlueprintTile` từng ô; ô hợp lệ xanh `#7ED67E` 55 %, ô bị vướng đỏ `#E04848` 55 % (nếu logic chỉ trả lý do chung thì tô cả chân một màu).
- **Viền** chân 1 px: xanh hoặc đỏ.
- **Chip lý do** khi đỏ: hộp plum nhỏ ngay dưới chân ghost, chữ đỏ, lấy từ `Fit`/`Check`/`HomeLand.Check`: VUONG NHA, VUONG DUONG, VUONG DO KHAC, DON TRUOC, VE DUONG DAT TRUOC, CAN NEN DAT, VUONG NUOC, THIEU GO, THIEU DA, CAN CAP N, VUNG SUONG MU.
- Chip lý do thay hẳn dòng gợi ý đỏ dưới màn. Dòng gợi ý dưới chỉ còn hướng dẫn thao tác (mục 11).

---

## 5. Lưới

- Chỉ hiện khi chế độ xây mở. Ô 1 đơn vị, nét 1 px trắng 10 % alpha, trong phạm vi đất đã mở (`HomeArea`); vùng sương không vẽ lưới.
- Khi đang cầm ghost: các ô quanh ghost (bán kính 4 ô) sáng hơn (20 %), còn lại mờ dần (spotlight).
- Một `SpriteRenderer` tile/`LineRenderer` dưới đồ, trên nền (sorting giữa nền và đồ). Làm phía UI, chỉ đọc `HomeArea`.

---

## 6. Di chuyển ghost

| | Cảm ứng (9:16, 16:9) | PC |
|---|---|---|
| Dời ghost | **Kéo bắt đầu trên ghost** (hoặc trong 1 ô quanh chân): ghost đi theo, **lệch lên trên ngón 1.5 ô** để không bị che | Ghost theo chuột |
| Chạm một ô trống | Ghost nhảy tới ô đó | Nhấp trái = đặt (giữ như cũ) |
| Kéo nền (không trúng ghost) | Pan camera | Kéo chuột phải hoặc giữa = pan; WASD/mũi tên pan khi đang xây |
| Kéo ghost sát mép màn | Camera tự cuộn theo (edge scroll, 6 px/khung trong vùng 24 px) | như cảm ứng |

---

## 7. Thanh nổi ✓ ✕ ⟲ trên ghost

```
        ┌───┐ ┌───┐ ┌───┐
        │ ✓ │ │ ⟲ │ │ ✕ │      ô 22×22 tham chiếu (≥ 44 pt thật trên mobile)
        └───┘ └───┘ └───┘
        [g]2 [d]0               ← giá ngay dưới ✓ (đỏ nếu thiếu)
          ╔══ghost══╗
```

- Neo **trên đỉnh sprite ghost** (world→screen mỗi khung), giữ trong safe area; nếu sát mép trên thì lật xuống dưới chân.
- **✓ Đặt**: nền xanh `#3E7A3E` viền `#7ED67E`; khi ghost đỏ → xám, bấm thì rung nhẹ + nháy chip lý do.
- **⟲ Xoay**: lật trái/phải (logic hiện có là `flip`). Ẩn với công trình không hỗ trợ lật (nhà gỗ).
- **✕ Huỷ**: nền plum, viền `#B89AA0`.
- Chế độ "đặt liên tục" cho decor/rào: sau ✓, nếu còn hàng thì ghost vẫn còn và nhảy sang ô kế bên theo hướng vừa đặt (giống kéo hàng rào). Hết hàng → thoát ghost.
- **PC**: dưới mỗi nút có keycap nhỏ: ✓ `E`/`Enter`/LMB, ⟲ `R`, ✕ `Esc`/RMB-nhấp (nhấp không kéo).
- Đào ao: ✓ đổi thành "✓ [d]1" và đó chính là bước xác nhận (không còn popup "XAC NHAN DAO").

---

## 8. Chạm công trình/decor đã đặt: chọn + menu ngữ cảnh

- Chạm/nhấp vào vật (khi tay rỗng, tab Công trình hoặc Trang trí) → vật được **chọn**: viền vàng `#F2D84A` 1 px quanh sprite (outline bằng 4 bản sao lệch 1 px), nhún lên 1 px, tiếng "chọn".
- **Thẻ tên** ngay trên vật: tên + trạng thái ("CHUONG GA  XONG", "KHO THOC  45%  0:12").
- **Menu ngữ cảnh**: hàng nút tròn-vuông 22×22 ngay dưới chân vật, ẩn nút không áp dụng:

| Nút | Công trình | Decor | Ghi chú |
|---|---|---|---|
| ✥ DỜI | ✓ (cần C3) | ✓ (`TryMove` có sẵn) | Vào ghost "dời": ✓ đặt chỗ mới, ✕ trả về chỗ cũ |
| ⟲ XOAY | ✓ (cần C3) | ✓ (flip) | Xoay tại chỗ, không cần ✓ |
| ⇩ CẤT | — | ✓ (`RemoveIndex`) | Về kho, +1 "xN" bay vào tab Trang trí |
| ✖ GỠ | ✓ (`RemoveFound`) | — | Hộp xác nhận: "GO CHUONG GA? HOAN [g]2 [d]0" |
| ⓘ THÔNG TIN | ✓ | ✓ | Thẻ info nhỏ: tên, cấp, thời gian còn, điểm đẹp (decor) |
| » TĂNG TỐC | khi đang xây | — | "» 8 XU", bước xác nhận vẫn còn (tốn xu); cần C3 `SkipSite(i)` |

- **Kéo thẳng vật đang chọn** = dời luôn (không cần bấm DỜI trước), như mẫu game xây làng mobile.
- Chạm chỗ trống hoặc ESC = bỏ chọn.
- PC: nhấp trái chọn; phím tắt khi đang chọn: `M` dời, `R` xoay, `Delete` cất/gỡ, `I` thông tin, `F` tăng tốc. Chuột phải nhấp (không kéo) = bỏ chọn.
- Tab **GỠ (✕)** giữ lại cho gỡ nhanh hàng loạt: chạm vật → vật đỏ + nút ✖ nổi; chạm ✖ mới gỡ (thay cho "thả tay trên đồ" hiện tại dễ gỡ nhầm, đây là nguyên nhân sự cố mất nhà trước đây).

---

## 9. Vẽ đất kiểu kéo nét + hoàn tác

- Chọn bút (DUONG DAT / LUONG RAU / CO): kéo 1 ngón (hoặc giữ chuột trái) để vẽ; ô đã tô trong nét hiện **viền vàng** cho đến khi thả.
- **Bộ đếm nét** ngay cạnh ngón/chuột: "+7 DUONG DAT" (cần C6). Ô bị chặn trong nét: nháy đỏ 0.2 s và chip lý do đầu tiên.
- Thả tay = xong nét (đã có). Thanh trên: **⟲ LUI** sáng lên; nhiều cấp hoàn tác cần C5 (hiện chỉ 1 nét).
- Đào ao: chạm từng ô; ghost ô + ✓ "[d]1".
- Kéo nền trong tab Đất khi đã chọn bút = vẽ, nên pan dùng **2 ngón** (đã có) hoặc chuột phải/giữa.
- PC: `Ctrl+Z` hoặc `Z` hoàn tác, `Ctrl+Y` làm lại (nếu C5 có redo).

---

## 10. Pan / zoom

| | Cảm ứng | PC |
|---|---|---|
| Pan | 1 ngón kéo nền (tay rỗng) — đã có; 2 ngón kéo — đã có | Chuột phải/giữa kéo — có (phải); WASD/mũi tên |
| Zoom | Pinch 2 ngón (cùng lúc với pan) | Con lăn |
| Mức | 3 nấc mềm: 0.75× – 1× – 1.5× kích thước ortho hiện tại, kẹp theo biên khu | như cảm ứng |

- Pixel art: zoom chọn mức sao cho PPU vẫn nguyên (pixel-perfect nếu dùng PixelPerfectCamera; nếu không thì để mượt rồi snap về nấc gần nhất khi thả).
- Nút **⌖** nhỏ góc dưới phải (trên bottom sheet ở 9:16): đưa camera về hero.
- Toàn bộ cần C7 (camera controller là logic).

---

## 11. Dòng gợi ý (dưới màn, trên sheet ở 9:16)

Chỉ hướng dẫn, theo nền tảng (đọc `MobileTouch.On` / có chuột):

| Trạng thái | Cảm ứng | PC |
|---|---|---|
| Tay rỗng | KEO DE NHIN · CHAM DO DE CHON | NHAP DE CHON · CHUOT PHAI KEO · LAN ZOOM |
| Cầm ghost | KEO DO DE DOI CHO | NHAP / E DAT · R XOAY · ESC HUY |
| Đang chọn | KEO DE DOI · CHAM TRONG DE BO | M DOI · R XOAY · DEL GO · ESC BO |
| Bút đất | KEO MOT NET · 2 NGON DE NHIN | GIU CHUOT TRAI VE · Z LUI |

---

## 12. Phản hồi

| Sự kiện | Hình | Âm thanh / rung |
|---|---|---|
| Ghost sang ô mới | ghost nhích 1 px rồi về | tick rất nhỏ (nếu `GameAudio` có Sfx phù hợp), không rung |
| ✓ thành công | bụi `WL_Puff` 3 khung ở 4 góc chân, sprite "nảy" (scale 1.1→1 trong 0.15 s), **"-2 [g]"** đỏ nhạt bay lên 12 px rồi mờ 1 s (giống `HomeClearFx`) | Sfx đặt + `Handheld.Vibrate` ngắn (mobile, có cài đặt tắt) |
| ✓ khi đỏ | nút ✓ lắc ngang 2 px, chip lý do nháy | Sfx lỗi |
| Cất decor | vật thu nhỏ bay vào tab Trang trí, "+1" trên thẻ | Sfx nhặt |
| Gỡ công trình | bụi lớn, "+2 [g] +0 [d]" xanh bay lên | Sfx |
| Xây xong | đã có (`BuildSiteFx`, `HomeHouseBuildFx`) | — |

Cần event `Placed/Moved/Stored/Removed` (C4) để phát đúng chỗ và đúng số.

---

## 13. Safe area và vùng nút mobile

- Build HUD dùng một `SafeAreaFrame` (RectTransform kẹp theo `Screen.safeArea`, giống `SkillHotbarUI`). Thanh trên, sheet, sidebar, nút XONG nằm trong khung này.
- Nút chạm tối thiểu **44 pt** (≈ 22 px tham chiếu với scaler hiện tại), cách nhau ≥ 4 px.
- 9:16: vùng ngón cái = 40 % dưới màn → bottom sheet + dòng gợi ý; thanh trên chỉ chứa thao tác ít dùng (XONG, LUI).
- 16:9 mobile: sidebar trái cách mép trái thêm phần notch; nút ⌖ góc dưới phải tránh vùng home indicator.
- Thanh nổi/menu ngữ cảnh luôn kẹp trong safe area, trừ vùng sidebar/sheet (không bao giờ nằm dưới sheet).

---

## 14. Cấu hình

Mockup trong `ux_v2/` (vẽ đè UI mới lên ảnh Play Mode thật; generator `ux_v2/gen_mock.cs`):

| File | Nội dung |
|---|---|
| `MOCK_9x16_place.png` | 9:16: cầm ghost chuồng gà, ô chân xanh, ngón tay kéo dưới ghost 1.5 ô, thanh ✓[gỗ 2] ⟲ ✕, sheet thu gọn + thẻ đang cầm, thanh trên, vùng tai thỏ/home bar |
| `MOCK_9x16_select.png` | 9:16: chọn công trình đang xây (viền vàng, thẻ tên 60 % 0:08), menu DỜI/XOAY/GỠ/INFO/»8 xu kẹp trong màn, sheet mở với thẻ v2 (giá, thời gian, tiến độ, khoá cấp) |
| `MOCK_16x9_land.png` | 16:9 mobile: vẽ đường đất 1 nét (ô viền vàng), bộ đếm "+6 DUONG DAT", ô bị chặn đỏ + lý do, LUI sáng, nút ⌖ |
| `MOCK_PC_place.png` | PC: ghost đỏ một phần (ô từng ô), chip lý do, ✓ xám, keycap E/R/ESC, phím số trên thẻ |
| `MOCK_PC_select.png` | PC: chọn decor (ghế), menu có keycap M/R/DEL/I (ẩn dòng gợi ý dưới), lọc decor TAT/CAY/RAO/VAT, tooltip khi rê thẻ |

- **9:16 mobile**: bottom sheet thu gọn khi cầm ghost; thanh nổi trên ghost; menu ngữ cảnh dưới vật (lật lên trên/kẹp ngang khi chạm mép).
- **16:9 mobile**: sidebar trái giữ nguyên; thanh trên nằm bên phải sidebar.
- **PC**: như 16:9 + keycap trên nút, tooltip thẻ, con trỏ, gợi ý phím.

---

## 15. Phân việc

**Claude (UI/art, làm sau khi duyệt, chỉ file UI/hiển thị):**
- Build HUD: thanh trên, safe area, thẻ mới (chip giá, thời gian, khoá, tiến độ), lọc decor, tooltip PC, thu gọn sheet.
- Lưới, ô chân từng ô, viền, chip lý do, thanh nổi ✓⟲✕ neo theo ghost, menu ngữ cảnh + thẻ tên + thẻ info, outline chọn.
- Bộ đếm nét (hiển thị), nút LUI (hiển thị), dòng gợi ý theo nền tảng.
- Phản hồi: bụi, nảy, số bay, rung, gọi `GameAudio.Play`.
- Icon mới nếu thiếu: dời, cất, thông tin, tăng tốc, đồng hồ, ổ khoá, ⌖ (8×8 / 12×12, vẽ bằng `egead-canva-game-art` hoặc generator pixel sẵn có).
- Nút nào chờ API: hiện xám + `// TODO(C#)` ghi rõ chỗ nối.

**Cursor (logic, theo `BUILD_UX_V2_CONTRACT.md`):** C1 aim độc lập con trỏ, C2 hỏi lý do/tìm ô trống, C3 thao tác công trình đã đặt, C4 event phản hồi, C5 hoàn tác nhiều cấp, C6 bộ đếm nét, C7 zoom, C8 reset static `YardHand`, C9 bỏ bước xác nhận thứ 2, C10 phím tắt mới.

**Không đổi:** luật đặt, giá, save format, art công trình, hoạt cảnh xây, sương, nền, `HomeClearFx`.
