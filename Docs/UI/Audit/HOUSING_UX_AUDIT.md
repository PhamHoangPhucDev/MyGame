# Rà soát UI/UX khu "Nhà ở" (WorldZone.Housing)

Ngày 2026-10-30 · Unity 6000.3.26f1 · scene `GameplayPrototype_Phase4Test` · chỉ rà soát, chưa sửa code.

## Cách kiểm tra

| Cấu hình | Cách chạy | Trạng thái |
|---|---|---|
| Mobile ngang 1920×1080 | Play Mode, Game view index 6, `UiKit.IsMobile` = true trong Editor | VERIFIED (ảnh chụp) |
| Mobile dọc 1080×1920 | Game view index 5 | VERIFIED (ảnh chụp) |
| PC | `UiKit.IsMobile` luôn true trong Editor nên không bật được bố cục PC | NOT_RUN — chỉ soát code |

- Ngôn ngữ: mặc định là EN (`gp.language` chưa có). Mình bật VI tạm qua reflection, không ghi save, để chụp bản tiếng Việt.
- Save: đã sao lưu cả hai key registry trước khi test. Mình tạm chép save cũ vào key mới để có dữ liệu, sau đó khôi phục khớp từng byte (17 key, diff = 0). Không có click thật nào.
- Ruộng (FarmMode), trứng gà, dọn rác và đào ao: save hiện tại chưa có luống, chuồng hay rác nên chưa chạy được các luồng này. Phần đó chỉ soát code (NOT_RUN).
- Console: 0 lỗi, 0 cảnh báo trong cả hai lần Play.

## Bảng ưu tiên (15 mục)

UI = Claude làm · Logic = Cursor làm · Quyết định = cần người dùng chọn.

### A. Chặn / cấu hình
| # | Vấn đề | Mức | Cấu hình | Đề xuất | Ai |
|---|---|---|---|---|---|
| A1 | `productName`/`companyName` đã đổi thành **Egeadstudio/Hearthvale**. PlayerPrefs giờ đọc key registry mới gần như trống, còn save cũ (121 key `gw.v1.*`: 1015 xu, 974 gỗ, thư, kho…) nằm ở `DefaultCompany\My project` và không được đọc. Trong game: xu 0, “CÓ 0G 0Q 0X”. | **Cao** | Tất cả | **Sửa**: thêm bước migrate một lần từ key cũ, hoặc chấp nhận reset. | Logic / quyết định |
| A2 | Màn dọc: `UiKit.IsPortrait => false` (“Portrait 9:16 is retired”) cùng `AspectProfileService` ép bố cục ngang. Thế giới chỉ còn một dải ngang ở giữa, trên/dưới là sương; HUD dọc chồng chéo (xem C1, C2). CLAUDE.md vẫn ghi 9:16 là chính. | **Cao** | Dọc | **Quyết định**: bỏ hẳn dọc (khoá xoay ngang) hoặc bật lại bố cục dọc. | Quyết định → Logic + UI |

### B. Chữ & nội dung
| # | Vấn đề | Mức | Cấu hình | Đề xuất | Ai |
|---|---|---|---|---|---|
| B1 | Lẫn Anh/Việt. Mặc định EN nên thấy “Here: Housing”, “Village Expansion”, “Good dog!”, “Pick up egg”, “Bag full”, “No seeds (Mira sells them)”. Cùng lúc đó có chữ Việt viết cứng: “XAY DUNG”, “MO RONG…”, “DONG”, hộp thư. Ruộng có hai nhãn: “FARM [ESC]” và “NONG TRAI [ESC]”. | **Cao** | Tất cả | **Sửa**: mặc định VI (hoặc hỏi ở lần chạy đầu) và đưa mọi chuỗi cứng qua `Loc.T`. | UI |
| B2 | Không dấu, vì PressStart2P thiếu glyph tiếng Việt (`Loc.ViAccents = false`). | Trung | Tất cả | **Thêm** font pixel có dấu, rồi bật `ViAccents`. | UI/Art |
| B3 | Bảng nhà khó đọc: “Ô CHƯA CÓ / CẦN 3G 2Q 20X / CÓ 974G 970Q 1015X”. G/Q/X là viết tắt khó đoán. Bảng tràn thành 4 dòng, và số xu bị lặp với thanh xu ngay phía trên. | Trung | Tất cả | **Sửa**: hiện icon gỗ/đá/xu kèm “có/cần”, chỉ tô đỏ thứ còn thiếu. **Xoá** dòng “CÓ”. Ẩn bảng khi nhà đã xây. | UI |
| B4 | Có 4 điểm tương tác đặt sát nhau (cách 1,5 ô) trên nền nhà, mang tên kỹ thuật `HousingSlot / BuildingSlot / DecorationSlot / NPCServiceSlot` (Line = `slot_house`…). Người chơi chỉ thấy “E Ô nhà”. Đứng lệch một chút thì đổi sang slot khác. | Trung | Tất cả | **Xoá/gộp** thành một điểm “Nền nhà”, bấm vào thì mở Xây dựng ở tab Công trình. | Logic + UI (nhãn) |

### C. Chồng chéo / bố cục
| # | Vấn đề | Mức | Cấu hình | Đề xuất | Ai |
|---|---|---|---|---|---|
| C1 | Thanh gợi ý (PromptPlate) ở giữa-dưới che cổng “VỀ LÀNG” và lối đi phía nam. Ở màn dọc, thanh này bị joystick và vòng skill đè lên, chữ bị cắt (“Vill… Expansion”). | Trung (ngang) / **Cao** (dọc) | Mobile | **Sửa**: thu hẹp thanh và nâng lên trên vùng ngón cái; ở màn dọc đặt phía trên cụm điều khiển. | UI |
| C2 | Sidebar Xây dựng đè lên joystick và hàng AREN/BUFF. Tab X (Gỡ bỏ) để trống cả bảng lớn, che khoảng ¼ màn. Ở màn dọc, sidebar che gần nửa dải thế giới, còn dòng “XAY DUNG [ESC] / KÉO ĐỂ NHÌN…” đè lên joystick và nút E. | Trung | Mobile ngang + dọc | **Sửa**: ẩn joystick, hàng class và vòng skill khi đang xây; thu gọn sidebar ở tab X; ở màn dọc chuyển sidebar thành khay dưới. | UI |
| C3 | Nút đóng bị trùng. Xây dựng có XONG (sidebar), ĐÓNG (bảng nhà) và nhãn “[ESC]”. Hộp thư có cả ✕ lẫn ĐÓNG. | Thấp | Tất cả | **Xoá**: giữ một nút đóng cho mỗi màn; bảng nhà ẩn khi đang xây. | UI |

### D. Kích thước chạm (mobile, mục tiêu ≥ 44 pt ≈ 120 px trên máy 1080p)
| # | Vấn đề | Mức | Cấu hình | Đề xuất | Ai |
|---|---|---|---|---|---|
| D1 | Số đo thực tế trên màn 1920×1080: tab sidebar **60×54**, XONG **102×42**, nút hoàn tác ~45, XÂY DỰNG **216×54**, AREN/BUFF cao **42**, Recentre **66**, ✕ hộp thư ~36, Túi/Bản đồ 90. Chỉ nút E (114) và nút đánh là đạt. | **Cao** | Mobile | **Sửa**: tab, XONG và XÂY DỰNG ≥ 40 kit px chiều cao (≈120 px); vùng chạm của ✕ ≥ 40 kit px dù hình nhỏ. | UI |
| D2 | Ruộng (theo code): thoát bằng cách chạm vào *nhãn chữ* “FARM [ESC]” (cao 10 kit px), ô hạt 22 kit px, nút GIEO cao 18 kit px, nút đổi hạt “<” “>” nhỏ. | Trung | Mobile | **Sửa**: thêm nút ĐÓNG thật; ô hạt và nút hành động ≥ 40 kit px. | UI |

### E. Phản hồi & người mới
| # | Vấn đề | Mức | Cấu hình | Đề xuất | Ai |
|---|---|---|---|---|---|
| E1 | Chọn NHÀ GỖ thì ghost hiện màu đỏ nhưng không nói lý do (thiếu gỗ/đá hay chỗ bị chặn). Hint ghi “NHÀ GỖ ĐẶT TRÊN MÓNG” trong khi ghost đã nằm trên móng. Nút ✓/✕ nổi chỉ hiện sau khi chạm. | **Cao** | Tất cả | **Thêm** nhãn lý do cạnh ghost (“THIẾU 3 GỖ · 2 ĐÁ”) và làm mờ ✓ kèm lý do. Nếu chưa có API trả lý do thì cần contract. | UI (+ Logic nếu thiếu API lý do) |
| E2 | Phản hồi sau khi tương tác bị mất: `nearest.Line` (“Good dog!”) bị ghi đè ngay khung hình sau bởi “E Vuốt ve” (`WorldNavigator.Update`). Trong ảnh *pet_after* không thấy phản hồi nào. | Trung | Tất cả | **Sửa**: dùng `Flash()` (giữ 4 s) hoặc bong bóng/emote trên con vật. | UI (HUD prompt) |
| E3 | Gợi ý trên mobile ghi “**E** E Vuốt ve”: chữ E bị lặp hai lần và là phím bàn phím, trong khi mobile đã có nút tròn kèm icon. “XAY DUNG **[ESC]**”, “FARM **[ESC]**” cũng hiện trên mobile. | Thấp | Mobile | **Xoá** chip phím và “[ESC]” khi `IsMobile`; giữ trên PC. | UI |
| E4 | Người mới vào khu chỉ thấy tên khu (“Khu mở rộng”), không biết làm gì tiếp. Biển MỞ RỘNG chỉ báo chi phí khi đứng sát, thiếu gỗ thì bị từ chối. | **Cao** | Tất cả | **Thêm** gợi ý theo trạng thái (`ZoneHint` cho Housing): chưa có nhà → “Cần 3 gỗ + 2 đá để xây nhà — bấm XÂY DỰNG”; có nhà → “Mở rộng đất ở biển +”… | UI + Logic nhỏ |

### Mục nhỏ khác (gom sau)
- Tab TRANG TRÍ: thẻ có số lượng ×0 không bị làm mờ và không nói cách kiếm; nhãn lọc “TẤT” mơ hồ, nên ghi “TẤT CẢ”.
- Hộp thư: thư “ĐÃ ĐỌC” vẫn còn quà chưa nhận nhưng không có nhãn “CÓ QUÀ”. Nền không bị làm mờ, nên HUD (joystick, skill) vẫn bấm được sau cửa sổ. Tên “GÁC CỔNG” bị xuống dòng.
- PC (theo code): chip phím E và [ESC] phù hợp. Các mục B1–B4, C3, E1, E2, E4 cũng áp dụng cho PC.

## Bước 2 — đã sửa (2026-10-30, chưa commit)
| Mục | Đã làm | File |
|---|---|---|
| B1 | Mặc định VI (`Loc.Current`, `gp.language` không có → VI); nhãn ruộng đổi thành “NONG TRAI” | Loc.cs, HomeFarm.cs |
| B3 | Bảng nhà gồm tên + chip icon gỗ/đá dạng “có/cần”, đỏ khi thiếu; lấy chi phí từ thẻ NHÀ GỖ (3 gỗ, 2 đá; trước đây ghi nhầm 20 xu); bỏ dòng CÓ; khi đã có nhà thì chỉ còn nút XÂY DỰNG | WorldNavigator.cs |
| C1 | Mobile: thanh gợi ý thấp và hẹp (260×30 tại y=6), không còn che cổng; màn cao hơn rộng thì đặt ở y=164, trên joystick và vòng skill | WorldNavigator.cs |
| C2 | Khi mở Xây dựng: ẩn joystick (sửa lỗi `Update` bật lại joystick mỗi khung hình) và hàng AREN/BUFF; tab X thu sidebar còn phần header | SkillHotbarUI.cs, BuildMode.cs |
| C3 | Ẩn bảng nhà khi đang xây (chỉ còn XONG); hộp thư bỏ ✕, giữ ĐÓNG | WorldNavigator.cs, Mailbox.cs |
| D1 | Mobile: XONG 44×20, hoàn tác 22×20, tab 32×26, chip lọc cao 16, XÂY DỰNG 96×26, cộng vùng chạm vô hình (`UiKit.Reach`, raycastPadding) cho XONG, tab, AREN/BUFF, NHẬN/ĐÓNG hộp thư | UiKit.cs, BuildMode.cs, SkillHotbarUI.cs, Mailbox.cs, WorldNavigator.cs |
| E1 | Lý do có số lượng (“THIẾU 3 GỖ 2 ĐÁ”) ở chip, ở hint đỏ và khi bấm ✓; nhà gỗ hiện ✓/✕ + chip ngay khi chọn | BuildMode.cs, BuildUxView.cs |
| E2 | Câu trả lời sau khi tương tác giữ 4 s (`Flash`), không bị ghi đè; bỏ qua các id như `slot_house` | WorldNavigator.cs |
| E3 | Bỏ chữ “E” lặp trong gợi ý (mọi nền tảng); chip phím E và “[ESC]” chỉ còn trên PC; biển MỞ RỘNG bỏ chữ “E” | WorldNavigator.cs, BuildMode.cs, HomeArea.cs |
| E4 | Gợi ý bước tiếp theo theo trạng thái nhà (thiếu đồ / bấm XÂY DỰNG / đang xây N% / mở rộng) | WorldNavigator.cs, Loc.Village.cs |

- **Contract cho Cursor:** `HOUSING_UX_CONTRACT.md` (H1 = A1, H2 = B4, H3 = phần logic của E4).
- **A2 đã chốt (2026-10-30):** bỏ hẳn màn dọc. Player Settings đã khoá sẵn (AutoRotation, chỉ LandscapeLeft/Right; `allowedAutorotateToPortrait*` = 0), nên không phải đổi gì. Không làm khay dưới cho sidebar. Các ảnh 9:16 trong báo cáo này chỉ là ảnh chụp từ Game view của Editor, máy thật không xoay sang dọc.
- **Kiểm tra:** Play Mode 16:9 và 9:16 (mobile), Console 0 lỗi, 0 cảnh báo runtime; save khôi phục khớp (diff 0). PC: NOT_RUN (Editor luôn ở chế độ mobile). Ảnh: `AUDIT_HOUSING_fix_*.png`.

## Bước 3 — sửa thêm (2026-10-30, chưa commit)
| Mục | Đã làm | File |
|---|---|---|
| Biển MỞ RỘNG | Thiếu đồ thì báo “THIẾU 20 GỖ 10 ĐÁ”, không mở hộp xác nhận; câu của biển không còn nối thêm vào sau lý do | HomeArea.cs, WorldNavigator.cs |
| D2 ruộng (mobile) | Có nút ĐÓNG thật (56×22); ô hạt 30 px; nút GIEO 96×26; vùng chạm của “<”/“>” rộng hơn | HomeFarm.cs |
| Tab TRANG TRÍ | Chip đầu đổi thành “TẤT CẢ” (rộng hơn); thẻ ×0 có tên xám và nhãn đỏ “HẾT” | BuildMode.cs |
| Hộp thư | Thư đã đọc mà chưa nhận quà ghi “CÓ QUÀ” (vàng); nền mờ 45 %, chạm ra ngoài thì đóng | Mailbox.cs |
| Code màn dọc | Xoá `UiKit.TallScreen` và phần đặt thanh gợi ý cho màn cao | UiKit.cs, WorldNavigator.cs |

- **Kiểm tra:** Play Mode 16:9; Console 0 lỗi. 3 cảnh báo biên dịch nằm ở file khác và đã có từ trước.
- **Giao diện ruộng:** dựng tạm bằng một `FarmMode` đã tắt, vì save không có luống. Phần tương tác thật của ruộng: NOT_RUN.
- **Chip “TẤT CẢ”:** sau khi nới rộng chip, mới chỉ biên dịch, chưa chụp lại.
- **Save:** khôi phục khớp, diff 0.
- **Ảnh:** `AUDIT_HOUSING_fix2_*.png`.
- **Còn lại, ngoài phần UI:**
  - H1–H3 cho Cursor;
  - B2 cần font pixel có dấu (art);
  - bố cục PC chưa chạy thử;
  - ruộng, trứng gà, dọn rác, đào ao cần một save có dữ liệu để test.

## Bước 4 — B2 font có dấu (2026-10-30, chưa commit)
- **Font mới:** VT323 (SIL OFL 1.1, tải từ github.com/google/fonts/ofl/vt323, đã được người dùng duyệt). File: `Assets/Resources/Fonts/VT323-Regular.ttf`, giấy phép `Assets/Art/Fonts/VT323-OFL.txt`. Import bằng Hinted Raster để chữ sắc nét.
- **Dùng cho toàn game:** `UiKit.Font` trả về VT323, PressStart2P chỉ còn là font dự phòng. `WorldLabelsCanvas` và `SkillHotbarUI` cũng lấy font qua `UiKit.Font`.
- **Cỡ chữ:** `UiKit.Fs()` nhân ×1.5 (bội số 8 → bội số 12, đúng lưới điểm ảnh của VT323), để chữ hoa cao gần bằng PressStart2P cũ. Áp dụng ở: UiLayout, nút trong scene (đổi một lần), BossHud, SkillHotbar, HomeFarm, LevelFlowUI, EnemyWorldUI, DamagePopup.
- **Bật dấu:** `Loc.ViAccents = true`. Thêm `Loc.Accents.cs`: bảng cụm từ không dấu viết cứng trong code (XAY DUNG, NHA GO, CONG TRINH, hộp thư, tên đồ trang trí…) sang có dấu, cùng mẫu cho câu có số (THIẾU 3 GỖ 2 ĐÁ, ĐANG XÂY 45%, MỞ RỘNG 4 PHÍA…). Bản EN giữ nguyên.
- **Lỗi phát sinh, đã sửa:** chữ số phím/hồi chiêu trên ô skill bị cắt mất vì dòng chữ VT323 cao hơn ô chứa; đã cho phép tràn.
- **Kiểm tra:** Play Mode 16:9 (HUD, Xây dựng, hộp thư), Console 0 lỗi. Không ô chữ nào bị cắt hoặc xuống dòng ngoài ý muốn (quét tự động ở HUD và chế độ Xây dựng). Save khôi phục khớp. Ảnh: `AUDIT_HOUSING_font_*.png`.
- **Chưa xem:** các màn ngoài khu Nhà ở (menu, màn chơi, boss, số sát thương) mới chỉ đổi cỡ chữ theo công thức, chưa chụp từng màn. Câu tiếng Việt viết cứng ở khu khác (không qua `Loc`) vẫn còn không dấu.

## Bước 5 — rà font ở các màn khác (2026-10-30, chưa commit)
| Màn | Kết quả | Sửa |
|---|---|---|
| Menu chính | Có dấu đầy đủ, không chữ nào bị cắt | — |
| Làng | Có dấu; dòng gợi ý dài xuống 2 dòng nhưng vẫn vừa | — |
| Màn chơi (L1) | “ĐỢT 1/4”, “DIỆT HẾT CÁC ĐỢT” đúng; tên quái còn tiếng Anh | Gắn `LocText` cho bảng tên quái, dịch tên giữ “Lv.N” (“Goblin Cung Thủ Lv.3”) |
| Số sát thương | Rõ, không bị cắt | — |
| Tạm dừng / Chiến thắng | Có dấu đầy đủ | — |
| Khu boss | “Cyclops is in the arena” còn tiếng Anh | Đã dịch (“Cyclops đang ở đấu trường”); tiêu đề BossHud cho tràn dọc để dấu không bị cắt |

- **Kiểm tra:** quét tự động mọi ô chữ đang hiện, không ô nào bị cắt hoặc xuống dòng ngoài ý muốn. Console 0 lỗi. Save khôi phục khớp.
- **Ảnh:** `FONT_*.png`.
- **Chưa xem:** màn chơi L2–L5, thanh máu boss Warlord, các cửa sổ dịch vụ trong làng (cửa hàng, kho, nhiệm vụ). Bảng tên quái vẫn đè lên nhau khi quái đứng sát nhau (lỗi có từ trước, không do font).

## Bước 6 — rà font ở cửa sổ làng và màn L2–L5 (2026-10-30, chưa commit)
| Màn | Kết quả | Sửa |
|---|---|---|
| Cửa hàng Mira, Lò rèn Bram, Nhiệm vụ, Bản đồ | Có dấu đầy đủ, không chữ nào bị cắt | — |
| Kho Nell | Danh sách tràn xuống dưới viền cửa sổ; dòng “Tối đa 99 mỗi loại.” đè lên một hàng (lỗi có từ trước) | Danh sách chuyển vào khung cuộn có cắt mép như cửa hàng, chừa 14 px ở đáy cho dòng ghi chú |
| Túi đồ (cả số lượng trong ô ở kho, cửa hàng, hộp thư) | Số “999” rộng hơn ô 45 px, tràn sang ô bên cạnh | Số lượng trong ô dùng cỡ 6 (27 px) thay cho 8 |
| L2, L3, L4, L5 | Tên đợt, mục tiêu, tên quái đều có dấu | — |
| Boss Warlord | Tên boss dịch đúng (“Thủ Lĩnh Gobrider Lv.8”) | — |

- **Màn bị khoá:** L2–L5 được mở thẳng bằng `StartLevel` để chụp; tiến trình đã khôi phục cùng save (diff 0).
- **Kiểm tra:** Console 0 lỗi.
- **Ảnh:** `FONT_shop/smith/quest/storage/map/bag/L2–L5_16x9.png`.
- **Giữ nguyên:**
  - tên riêng (Mira, Bram, Dryad, Goblin, Gobrider) và chữ “Menu” trên bảng tin;
  - dòng gợi ý ở làng (“E: nói chuyện. I: mở túi.”) vẫn nhắc phím bàn phím trên mobile, đây là việc nội dung riêng.
- **Thanh máu boss Warlord:** chưa chụp trực tiếp, vì boss chỉ ra ở trận 3; mới kiểm tra bản dịch tên qua `Loc`.

## Mockup tổng thể (2026-10-31, chờ duyệt, chưa sửa code)
- **File:** `HOUSING_UX_MOCKUP_mobile_1_home / 2_build / 3_pond / 4_farm.png` và `HOUSING_UX_MOCKUP_pc_1_home / 2_build / 3_farm.png`.
- **Cách làm:** mỗi ảnh = ảnh chụp game thật 1920×1080, chỉnh theo đề xuất, kèm số ghi chú và bảng chú giải (THÊM / SỬA / XOÁ / ĐÃ SỬA / GIỮ, “CURSOR” = việc logic). Script và ảnh nguồn nằm ở `mockup_src/` (chạy: Add-Type + `[HousingMock]::Run(src, out, projectRoot)`).
- **Không có bản dọc 9:16:** màn dọc đã bỏ (CLAUDE.md).
- **Bản PC:** ghép từ ảnh mobile, vì Editor luôn bật bố cục mobile; không phải ảnh chụp PC thật.
- **Đề xuất mới (chưa làm):**
  - thẻ “Việc tiếp” (cần API H3);
  - ẩn nút BUFF;
  - chấm đỏ trên hộp thư;
  - làm mờ vòng skill ở khu nhà;
  - ẩn nút E tròn trong chế độ Xây dựng / Đất;
  - chip lý do lật lên trên khi đồ ở gần mép dưới;
  - nền cho dòng gợi ý chế độ xây;
  - chế độ ruộng: icon E theo việc, ẩn skill;
  - PC: hàng phím 1–5 + R, phím tắt [E] [B] [ESC] [Q]/[R], “GIEO [E]” nổi trên ô.
- **Lỗi logic mới thấy (Cursor):** đứng ở luống rau mà gợi ý hiện “Nền nhà”, vì điểm Nền nhà (H2) trùm lên ruộng.

## Bước 7 — làm các mục UI trong mockup đã duyệt (2026-10-31, chưa commit)
| Mục | Đã làm | File |
|---|---|---|
| Ẩn BUFF | Nút test BUFF tắt mặc định (`SkillHotbarUI.ShowTestBuff = false`) | SkillHotbarUI.cs |
| Mờ skill ở khu nhà | Vòng skill và nút đánh mờ 45 % khi ở Housing; vẫn chạm được | SkillHotbarUI.cs |
| Ẩn nút E khi xây | Lỗi cũ: `TickMobileActions` bật lại cụm nút E mỗi khung hình dù đang xây. Giờ cụm này tôn trọng lệnh ẩn | SkillHotbarUI.cs |
| Ruộng | Đang ở chế độ ruộng thì ẩn vòng skill và nút đánh; nút E hiện icon theo ô (`IC_Sow` / `IC_Water` / `IC_Harvest`) | SkillHotbarUI.cs |
| Chip lý do lật lên | Khi chip rơi vào 90 kit px cuối màn (chỗ dòng gợi ý), nó nhảy lên trên thanh ✓/✕ | BuildUxView.cs |
| Nền gợi ý | Tấm plum có viền 1 px sau dòng “XÂY DỰNG” + gợi ý, rộng theo chữ | BuildMode.cs |
| Chấm hộp thư | Chấm đỏ “!” vẽ bằng pixel (9×9) thay cho emote cũ khó thấy; hiện cả khi thư đã đọc nhưng còn quà (`Mailbox.HasGift`) | Mailbox.cs |
| Phím tắt PC | Ô phím [B] trên nút XÂY DỰNG (chỉ PC). [E], [ESC], [Q]/[R] đã có sẵn trong gợi ý và thanh nổi | WorldNavigator.cs |

- **Contract cho Cursor:** `HOUSING_UX_CONTRACT.md`
  - H4 (mới): Nền nhà trùm lên luống rau;
  - H3: cập nhật thẻ “Việc tiếp” cùng các bước mới.
- **Chưa làm:** thẻ “Việc tiếp” trên HUD và hàng phím 1–5 cho PC. Thẻ cần API H3; hàng phím PC đã có trong code (bản landscape PC xếp skill thành hàng) nhưng chưa chạy thử được vì Editor luôn ở chế độ mobile.
- **Kiểm tra:** Play Mode 16:9 mobile — khu nhà, Xây dựng (cả đồ ở thấp), ruộng. Console 0 lỗi. Save khôi phục khớp (diff 0).
- **Ảnh:** `AUDIT_HOUSING_mk_*.png`.

## Ảnh (Docs/UI/screens_runtime/)
`AUDIT_HOUSING_hud_16x9.png` (EN) · `hud_16x9_vi.png` · `hud_9x16.png` · `expand_16x9.png` · `slot_16x9.png` · `progress_16x9.png` · `pet_16x9.png` · `pet_after_16x9.png` · `build_16x9.png` · `build_pick_16x9.png` · `build_land_16x9.png` · `build_decor_16x9.png` · `build_remove_16x9.png` · `build_9x16.png` · `mail_16x9.png` · `mail_9x16.png` (tất cả có tiền tố `AUDIT_HOUSING_`).
