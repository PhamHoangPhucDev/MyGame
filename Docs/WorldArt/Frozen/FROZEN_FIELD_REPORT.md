# Frozen Field — báo cáo hoàn thành

Spec: `Docs/superpowers/specs/2026-12-12-frozen-field-design.md` · Kế hoạch: `Docs/superpowers/plans/2026-12-12-frozen-field.md`
Nhánh: `reference_rebuild_r2c`, commit `1a0b650` → `fd4f13d` (7 commit + báo cáo, chỉ file của Frozen; phần chưa commit của người dùng giữ nguyên, 12 file PetBoard vẫn staged).

## Đã làm
| Phần | Commit | Nội dung |
|---|---|---|
| 1 | 1a0b650 | Bảng vùng `ExploreRegions`: thưởng tìm đủ, màu quái, câu khoá, art bí mật đọc theo vùng thay vì ghi cứng Tropical |
| 2 | a2303ea | Cờ "đã hạ boss vùng" (đặt cả khi túi đầy); Frozen khoá tới khi hạ **Thần Giữ Rừng**, câu báo "CẦN HẠ THẦN GIỮ RỪNG" |
| 3 | d71db24 | Bản mẫu cảnh băng (đã duyệt) |
| 4 | 12bd165 | Bộ art băng 50 sprite (nền tuyết, lối mòn, hồ băng, 5 loại thông, bụi tuyết, vách băng, nhũ băng, thác đóng băng) + `Frozen_Layout.txt`, 6 bãi quái Lv.6–9 nhuộm màu băng |
| 5 | 1ea8c44 | 10 bí mật (đống tuyết, tường băng nứt, hang thác, tán cây), 10 rương; tìm đủ → decor **Tượng Băng** + danh hiệu FROST EXPLORER |
| 6 | e9fed24 | Bản mẫu boss (đã duyệt): **Khổng Lồ Băng / Frost Colossus** |
| 7 | fd4f13d | Boss đủ 15 hàng animation, vòng báo trước + vết nứt băng; giáp **Colossus Mail** (12 thủ / 50 máu, ô giáp) + icon |

## Kiểm tra (lần chạy cuối)
- `FrozenFieldTests.Run()` → **PASS**, `TropicalFieldTests.Run()` → **PASS** (chạy bằng `script eval` trong Editor).
- Camp: dấu vân `d5654bbcc5df52f9 children=2571` không đổi sau mỗi phần.
- Play Mode, Frozen (phím thật qua Game view):
  - map dựng đủ (`missing=0`, 18 quái), quái nhuộm băng, boss không nhuộm;
  - đống tuyết lộ khi đi vào (A), tường băng mở bằng R, hang thác mở bằng W, rương mở bằng E (+3 mảnh trứng);
  - đủ 10/10 → banner, +1 Tượng Băng, danh hiệu; cấp lần hai trả `false`; vào lại vùng rương vẫn mở;
  - boss có thanh máu "Frost Colossus", đòn đập trúng hero; hạ bằng R → giáp +1; vào lại, hạ lần hai → +0;
  - mặc giáp ở thị trấn được (thủ 12). Hàng Thần Giữ Rừng giữ nguyên (180 máu, 7 công, đập 14).
- Khoá: chưa hạ Thần Giữ Rừng → "ĐÃ KHÓA"; hạ rồi (kể cả túi đầy, hoặc save cũ chỉ có bùa) → vào được.
- Console 0 lỗi (một lỗi lạ do công cụ CLI gọi sai tên lệnh, không thuộc game, đã xoá và đếm lại = 0).
- PlayerPrefs khôi phục trong Unity sau mỗi lần thử (`same=200 diff=0`).
- Ảnh: `shots/play_01…06`, `candidate_v1_*.png`, `boss_candidate_v1.png`, `boss_sheet_preview.png`.

## Quyết định đã tự chọn (Ruling)
1. Làm thẳng trên checkout chính (giống Tropical), dùng lại công cụ Prefs/Verify/Fingerprint của Tropical.
2. Khi id vùng lạ, bảng vùng nhận ra vùng theo tiền tố id bí mật (`trop_` / `frost_`), để test Tropical cũ dùng vùng giả vẫn đúng.
3. Test Tropical cũ lấy Frozen làm ví dụ "vùng luôn mở"; Frozen giờ có khoá nên đổi ví dụ sang Volcanic.
4. Bản mẫu cảnh băng tự sửa 2 lượt trước khi gửi (tuyết theo mép tán thông; vệt gió ngắn gần ngang).
5. Boss vẽ trên cùng khung tư thế của Thần Giữ Rừng nên dùng lại danh sách khung hình; bản mẫu làm đậm thân cho tách khỏi nền tuyết.
6. Ảnh chụp boss không bắt được khoảnh khắc vòng báo trước; đòn đập đã trúng hero (máu còn 77%), còn hình vòng có trong roster và được test kiểm.

## Tự review (không subagent, theo CLAUDE.md)
Đã đọc lại diff code của cả nhánh Frozen. Không thấy lỗi cần sửa. Các điểm nhỏ ghi lại, chưa sửa:
- GameObject boss mang tên chung "Goblin" (cách spawn cũ, Thần Giữ Rừng cũng vậy); chỉ ảnh hưởng tên trong Hierarchy, thanh máu hiện đúng tên.
- Máu boss khi spawn được nhân theo cấp như Thần Giữ Rừng (260 → 780 ở Lv.9).
- Mặc đồ bị chặn khi vừa giao tranh xong — luật chung của mọi trang bị, không riêng giáp mới.

## Còn lại / rủi ro
- Chưa chơi trọn vùng bằng tay từ đầu tới cuối; các bước trên chạy bằng phím giả lập trong Play Mode.
- Độ khó boss (780 máu, đập 18) chưa cân bằng với hero cấp thấp; chỉnh trong `R2CFrozenBossSetup.cs` nếu cần.
- Nhánh còn ~470 file chưa commit của người dùng; các commit Frozen chỉ chứa dòng của Frozen.
