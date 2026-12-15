# P7D.1 — Level 2 Forest Trail environment

Result: **PARTIAL / NEEDS REFERENCE.**

Không sửa tile, prop, cây, hay script. Ảnh trong `P7D1_shots/` là baseline, không phải After. Không chấm 90–100%.

## 1. Git

Nhánh `reference_rebuild_r2c`. HEAD `2f554ad`. `0cb5172` và `a79eb1b` còn trong lịch sử. `stash@{0}` không đổi. Không reset, clean, merge, amend, commit, push. Không restore scene.

Backup: `IncomingAssets/backup_before_phase7d1/`. Hash scene trước và sau giống nhau, nên Level 1, 3 và 4 không bị ghi.

## 2. Level 2 hiện tại

`CreateRuntimeLevel2`: FOREST TRAIL, layout Trail, spawn (0.20, −7.50), exit (0.30, 8.20) kích thước 1.8×1.4, mục tiêu clear wave rồi tới cổng, 4 wave. Wave 1 là Trail Scouts: 2 goblin, 1 archer.

TrailGrid Ground: 999 ô. Cỏ mềm 656, cỏ tối 240. Không có GrassSoft_N1/N2/N3. Đất 103 ô, từ y −9 tới y 9, bề ngang khoảng x −3 tới x 3, có vài chỗ lệch tới x −4 hoặc x 4. Không có DirtJoin hay DirtBr.

Details: 4 hoa, 10 sỏi.

Hai mươi prop. Sáu cây, ba bụi, hai đá, một gốc cây nằm sát đường dùng sprite TreeA/TreeB/TreeC, Bush, Rock, Stump. Chúng không có BoxCollider và không có TreeCanopyOcclusion. Tám Tree_Forest_A/B đã duyệt nằm ở |x| khoảng 10–15, có hộp chân. Portrait rộng khoảng 9 ô nên các cây đã duyệt nằm ngoài lối chơi.

Tường: West/East tại x ±18.5, South y −12.5, North y 14.5. Lối giữa không bị tường chặn.

Cổng là trigger. Lúc chơi, scale 1.80×1.40, collider local 1×1, khóa đến khi hết wave. Ảnh gần exit không có mốc cổng đọc được.

Camp lúc Level 2 tắt. AbandonedCamp và GoblinOutpost tắt. Không dùng lều sừng.

## 3. Clip

`CLIP_CATALOG.md` không có clip nào mang tên Forest Trail hay Level 2. Máy không có ffmpeg. Chỉ xem contact sheet.

| Khung | Thấy gì | Dùng cho Level 2 |
| --- | --- | --- |
| C25 0:02.9, `sheet_25.png` | Mép đất ngang, cỏ, cây tròn, hero chém. Phần sau là menu skill | Mặt đất chung. Không phải sơ đồ một màn trail |
| C12 0:12.7, `sheet_12.png` | Khoảng rừng, nhà tròn, Dryad. Không phải goblin trên đường | Không phải Trail Scouts |
| C22, C19, C20 | Trại goblin, lều, đêm | Không lấy làm Level 2 |

Không có khung goblin/archer trên một đường rừng riêng. Vì vậy không vẽ lại đường và không tuyên bố giống video.

## 4. Khác biệt lớn

Đường Level 2 là một dải dọc hơi gãy, không phải bãi đất rộng của C25. Cỏ một màu, không có biến thể N1–N3 của Level 1. Cây trên lối là sprite nhỏ lặp. Cây A/B đúng art nằm ngoài khung portrait. Cổng chưa đọc được bằng mắt.

## 5. Đã chỉnh

Không tile, không prop, không PNG, không scale.

## 6. Before / After

Không có After.

| Ảnh | Nội dung |
| --- | --- |
| `01_spawn_portrait.png` | Spawn, L2, Wave 1/4, đường và cây nhỏ |
| `02_path_portrait.png` | Giữa đường, goblin áp sát, cung bắn |
| `03_combat_portrait.png` | Cùng khung với 02 |
| `04_occlusion_portrait.png` | Hero dưới Tree_Forest ở (−14.50, −8.00). Canopy đo 0.40, thân 1.00 |
| `05_exit_portrait.png` | Phía bắc đường. Có số damage 4. Không thấy mốc cổng |
| `06_landscape.png` | Toàn cảnh 1920×1080. Hero đã chết vì bị scout đánh trong lúc đặt camera, nên có bảng Game Over |

Portrait lúc chụp: 576×1024, PPC 144×256, PPU 16, ortho 8. Landscape ortho 8.44. Zoom không bị sửa.

## 7. Visual fidelity

Mở. Contact sheet không đủ để chấm một màn trail. Không có phần trăm.

## 8. Collider và lối

Tường biên không cắt đường x −4..4. Cây nhỏ trên đường không có collider, hero đi xuyên sprite. Cây A/B ngoài rìa có hộp chân. Ba scout của wave 1 đuổi và đánh trúng hero: HP 400 xuống 136. Không đổi AI.

## 9. Gameplay QA

| Việc | Cách | Kết quả |
| --- | --- | --- |
| Level 1 mở | METHOD_CALL PlayFromMenu | Camp, spawn (0.20, −6.20), Wave 1/4 |
| Sang Level 2 | METHOD_CALL NextLevel, đúng hàm nút NEXT LEVEL | FOREST TRAIL, Trail bật, Camp tắt, spawn (0.20, −7.50), Wave 1 Trail Scouts |
| Nút NEXT LEVEL bằng chuột | REAL_INPUT | NOT TESTED |
| Ba scout | OBSERVE | Đuổi, tên Lv.3, cung, HP hero giảm |
| DamagePopup | OBSERVE trên ảnh exit | Số 4. Không đo overlap |
| Occlusion | POSITION_SET dưới cây rìa, rồi Retry để chụp lại sau Game Over | Canopy 0.40, thân 1.00 |
| Cây trên đường | OBSERVE | Không có script tán |
| Save | OBSERVE | Editor vẫn unlock 5, L1 1174/40/3/14.52 |
| Console | OBSERVE | groundTruth consoleErrors 0. Lỗi GUID cũ trong buffer không phải của lượt này |
| Phím | REAL_INPUT | NOT TESTED. Không tiêm phím |

## 10. Gate

PARTIAL / NEEDS REFERENCE. Level 2 chạy được từ NextLevel. Bố cục chưa được sửa vì không có khung trail riêng.

## 11. Files

Thêm báo cáo, CSV, ảnh, và backup scene. Scene campaign không đổi.

## 12. Rollback

Không có chỉnh để hoàn tác. Xóa `IncomingAssets/backup_before_phase7d1/` nếu không cần bản sao.

## 13. Tiếp theo

Chưa làm 7D.2. Trước khi sơn Trail cần một trong hai: khung reference đúng đường rừng, hoặc chủ dự án cho phép dùng ngôn ngữ đất/cây của C25 mà không gọi đó là khớp một màn. Việc art có thể cần sau đó: biến thể cỏ trên Trail, góc đất đã có của Level 1 nếu đường được nới, và thay sprite TreeA/B/C trên lối bằng cây đã duyệt mà không scale hàng loạt. Không đặt lều sừng.
