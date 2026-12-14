# Outdoor maps v2 — báo cáo (2026-12-14)

Spec `Docs/superpowers/specs/2026-12-14-outdoor-maps-v2-design.md` · Kế hoạch `Docs/superpowers/plans/2026-12-14-outdoor-maps-v2.md`.

| Map | Kích thước | Mở | Bãi | Object | Flat (bake) | Bake ms | Ảnh |
|---|---|---|---|---|---|---|---|
| Tropical | 200×140 (3200×2240 px) | 86.3% | 14 | 2726 | 3142 | 773 | `WorldArt/Tropical/v2_*` |
| Frozen | 200×140 | 96.0% | 14 | 3038 | 3499 | 613 | `WorldArt/Frozen/v2_*` |
| Volcanic | 200×140 | 88.8% | 14 | 2658 | 1953 | 828 | `Regions/Volcanic/v2_*` |
| Aquatic | 200×140 | 77.8% | 14 | 1688 | 1265 | 900 | `Regions/Aquatic/v2_*` |
| Sky | 200×140 | 52.5% | 14 | 1341 | 1129 | 948 | `Regions/Sky/v2_*` |

Số lấy từ `CampMap.BakeStats` lần chạy cuối, cả 5 map `missing=0`. Mở = ô đi được; Sky thấp vì là đảo bay giữa trời.

Khung hình trung bình tại cổng, đủ quái, Editor Play: Camp 12.65 ms, Tropical 14.67, Frozen 14.07, Volcanic 14.65, Aquatic 12.79, Sky 8.95.

## Test
- PASS `all.sh` → `V2 PASS | Trop PASS | Frozen PASS | Last PASS` (BorderBoxes, PathDoesNotCrossBlockers, FlatsAreBakedNotSpawned, MapContract strict cả 5 map, NotAClone).
- PASS Play từng map: vào map, giết 3 quái, mở 1 bí mật, thanh máu boss hiện, console 0 lỗi.
- PASS chặn nước sâu / dung nham / trời: bị đẩy về chỗ đi được, blink dừng ở mép; nước nông vẫn lội được.
- PASS Camp smoke: `live=Camp on=True mobs=20 minimapHud=1`.
- PASS save: sau mỗi lần Play `restored 207`, `same=200 diff=0`.

## Chưa test
- Chưa bấm phím thật (WASD, blink, skill); tất cả qua method call.
- Chưa đo trên điện thoại; số ms chỉ là Editor trên máy bàn.
- Chưa chơi tay từ cổng tới boss trên map nào.

## Rủi ro
- Trên cả 5 map lớn: quái cách hero quá 40 ô sẽ ngủ (tắt AI), bị đánh thì thức dậy và thức thêm 8 s; quái ra ngoài camera (+2 ô) bị ẩn (tắt hình, animation, nhãn tên).
- Thanh máu boss hiện ngay khi vào map (hành vi cũ, không đổi).
- Ảnh PNG v1 cũ của Tropical vẫn còn trên đĩa cùng `.meta` (không xoá theo quy tắc GUID), không còn trong manifest.
- Aquatic và Volcanic giữ vách + thác (lệch kế hoạch `cliff:false`) theo yêu cầu "hùng vĩ" của anh.
