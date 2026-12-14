# Volcanic, Aquatic, Sky Field — báo cáo hoàn thành

Thiết kế + kế hoạch: `Docs/superpowers/specs/2026-12-12-last-three-regions-design.md` (người dùng giao trọn: "tự làm hết 3 vùng còn lại luôn đi, làm xong tôi check").
Nhánh `reference_rebuild_r2c`, commit `77daa5c` → `82c4ad3` + báo cáo. Chỉ file của 3 vùng; phần chưa commit của người dùng giữ nguyên, 12 file PetBoard vẫn staged.

## Đã làm
| Commit | Nội dung |
|---|---|
| 77daa5c | Thiết kế + kế hoạch |
| 9b509d2 | 3 dòng bảng vùng, khoá nối tiếp `boss_down:<vùng>`, màu quái theo vùng, test `LastRegionsTests` |
| 82c4ad3 | Art 3 vùng, 3 layout, decor, đồ rơi, icon, 3 Titan, roster |

| Vùng | Mở khi | Quái | Boss (máu khi spawn) | Đồ rơi | Tìm đủ 10 bí mật |
|---|---|---|---|---|---|
| Volcanic Field | hạ Khổng Lồ Băng | Lv.9–12 | Titan Dung Nham / Magma Titan (1360) | Magma Blade — công 10 | Tượng Dung Nham + EMBER EXPLORER |
| Aquatic Field | hạ Titan Dung Nham | Lv.12–15 | Titan San Hô / Coral Titan (2100) | Tide Pearl — công 8, máu 40 | Tượng San Hô + TIDE EXPLORER |
| Sky Field | hạ Titan San Hô | Lv.15–18 | Titan Bão Tố / Storm Titan (3000) | Storm Plate — thủ 16, máu 70 | Tượng Mây + SKY EXPLORER |

Mỗi vùng: map 1600×1120 có mạng lối đi riêng, 6 bãi quái, 10 bí mật (3 bụi, 3 vách nứt, 2 thác, 2 tán cây), 10 rương (thưởng tăng dần, 2 trứng pet mỗi vùng), boss canh khu sâu nhất.

## Kiểm tra (lần chạy cuối)
- `LastRegionsTests.Run()` → **PASS**: bảng vùng, màu quái, chuỗi khoá, map + layout 10/10 + boss, art riêng từng vùng, decor, chỉ số đồ, roster (giữ Vine Warden, Frost Colossus, Goblin), boss rơi đồ một lần, thưởng tìm đủ một lần.
- `FrozenFieldTests.Run()` → **PASS**, `TropicalFieldTests.Run()` → **PASS**.
- Play Mode, cả 3 vùng, phím thật qua Game view:
  - Volcanic khoá trước khi hạ Khổng Lồ Băng, mở sau đó;
  - map dựng đủ (`missing=0`, 18 quái) ở cả 3;
  - bụi s01 mở khi đi vào, vách nứt s02 mở bằng R, rương c01 mở bằng E (+4 / +5 / +6 mảnh trứng);
  - boss có thanh máu đúng tên; hạ bằng R → đồ +1; vào lại, hạ lần hai → +0;
  - mặc cả 3 món ở thị trấn được (sau khi hết trạng thái giao tranh).
- Console 0 lỗi của game (lỗi duy nhất xuất hiện là của công cụ CLI gọi sai tên lệnh, không thuộc game).
- PlayerPrefs khôi phục trong Unity (`same=200 diff=0`). Dấu vân Camp `d5654bbcc5df52f9 children=2571` không đổi.
- Ảnh: `shots/*_01_entry.png`, `shots/*_02_boss.png`, `volcanic_preview.png`, `aquatic_preview.png`, `sky_preview.png`.

## Quyết định đã tự chọn (Ruling)
1. Thứ tự Volcanic → Aquatic → Sky, mỗi vùng mở khi hạ boss vùng trước; khoá dạng chung `boss_down:<vùng>`.
2. Art bằng cách **đổi màu có chủ đích** bộ đã duyệt (Camp, Tropical, vách chung), mỗi vùng một bảng màu 4 bậc cho nền, lối, nước, đá, lá, vỏ cây, vách. Nước thành dung nham (Volcanic), biển xanh (Aquatic), biển mây (Sky). Aquatic lấy cọ của Tropical; Volcanic và Sky lấy cây Camp.
3. Boss: khung dáng Khổng Lồ Băng, đổi bảng màu theo vùng (không vẽ dáng mới) — cả họ "Titan" chung dáng.
4. Tượng decor đổi màu từ Tượng Băng; icon đồ đổi màu từ kiếm tập, bùa Warden, giáp Colossus.
5. Test Tropical cũ "các vùng khác luôn mở" không còn đúng (mọi vùng khám phá đều có khoá) → đổi thành "vùng không tồn tại thì khoá".
6. Cửa bí mật cho phép nằm ở mép bãi trống (không chỉ trên lối đi).

## Còn lại / rủi ro
- **Thanh máu boss hiện ngay khi vào map**, không chờ tới gần — cách cũ của game (Tropical, Frozen cũng vậy). Chưa đổi.
- **Bản đồ nhỏ** của field giờ vẽ đúng địa hình layout: đường, hồ dung nham/nước/mây, vách đá, viền rừng, màu lấy từ ảnh nền của từng vùng; cờ chỉ cắm được trên ô đi được (`CampMap.TryLiveMinimap`, `AreaCharts.PaintOutdoor`; ảnh `shots/minimap_*.png`). Phần nối trong `AreaChart.cs` nằm trong file chưa commit của người dùng.
- Ba Titan đã có dáng riêng (commit `e6ea24f`, `tools/TitanArt.cs`): Dung Nham gù có miệng núi lửa, San Hô mai rùa có gạc san hô, Bão Tố giáp trắng có cánh mây lơ lửng. Vẫn chung khung chuyển động với Khổng Lồ Băng.
- Độ khó chưa cân: boss 1360 / 2100 / 3000 máu, đập 22 / 26 / 30. Chỉnh trong `R2CRegionBossSetup.cs`.
- Chưa chơi tay trọn vẹn; các bước trên chạy bằng phím giả lập trong Play Mode.

## Outdoor maps v2 (2026-12-14)
- Cả 5 map khám phá (Tropical, Frozen, Volcanic, Aquatic, Sky) dựng lại ở 200×140 ô với bộ art riêng, 14 bãi quái mỗi map, cấp quái tăng dần theo khoảng cách từ cổng. Volcanic, Aquatic và Sky ở bản v2 không còn là bộ đổi màu nói ở mục Ruling 2 phía trên.
- Chi tiết số liệu, test và rủi ro: `Docs/WorldArt/OutdoorV2/OUTDOOR_MAPS_V2_REPORT.md`.
