# Tropical Field — báo cáo hoàn thành

Spec: `Docs/superpowers/specs/2026-12-12-tropical-field-design.md` · Kế hoạch: `Docs/superpowers/plans/2026-12-12-tropical-field.md`
Nhánh: `reference_rebuild_r2c`, commit `191fdbf` → `6b30f52` (8 commit, chỉ file Tropical; phần chưa commit của người dùng giữ nguyên).

## Đã làm
| Phần | Commit | Nội dung |
|---|---|---|
| 1 | 191fdbf | `OutdoorMaps` + `CampMap.Show(hero, mapId)`: map ngoài trời đọc theo id, Camp không đổi |
| 2 | 574a8e0 | `ExploreLayout.Parse`: đọc `secrets`, `chests`, `boss` từ layout |
| 3 | 6c969e2 | `ExploreLedger`: flag bí mật, thưởng hoàn thành, đồ boss — mỗi thứ một lần |
| 4 | 1ee88b6 | Bộ art nhiệt đới + `Tropical_Layout.txt` (sinh bằng `tools/make_layout.mjs`), 6 bãi quái |
| 5 | afce2a6 | 10 bí mật (bụi, vách nứt, màn thác, tán cây) + bảng "BÍ MẬT x/10" |
| 6 | 3414aca | 10 rương ẩn, thưởng tìm đủ: decor **Tượng Rừng** + danh hiệu TROPIC EXPLORER |
| 7 | 52da286 | Boss **Thần Giữ Rừng / Vine Warden** (đòn đập có vòng báo trước), bùa **Warden Charm** (6 công / 30 máu), quái đổi màu |
| 8 | 6b30f52 | Khoá vùng tới khi qua ải 5 Goblin Camp; trang bản đồ hiện "ĐÃ KHÓA" hoặc "BÍ MẬT x/10" |

## Kiểm tra (lần chạy cuối)
- `TropicalFieldTests.Run()` → **PASS** (chạy bằng `script eval` trong Editor).
- Play Mode, Camp: Goblin Chief không đổi (×2,2, 180 máu, không có đòn đập). Dấu vân map Camp `d5654bbcc5df52f9` không đổi qua mọi phần.
- Play Mode, Tropical: bí mật mở bằng đi vào hoặc phím R thật. Rương mở bằng phím E thật. Tìm đủ 10/10 thì tặng tượng một lần. Boss có thanh máu và vòng báo trước, lần hạ đầu rơi bùa, vào lại thì boss hồi sinh, lần hạ hai không rơi nữa. Bùa trang bị được ở thị trấn.
- Khoá: ở 4 ải không vào được, ở 5 ải vào được. Console 0 lỗi.
- PlayerPrefs sao lưu và khôi phục trong Unity sau mỗi lần thử (`same=200 diff=0`).
- Ảnh chụp: `shots/play_03…10`.

## Quyết định đã tự chọn (Ruling)
1. Kiểm tra hồi quy Camp dùng dấu vân (hash nền + số object) thay cho so ảnh, vì ảnh chụp không ổn định (lệch 22% điểm ảnh).
2. Lối ra khỏi Tropical là đi theo bản đồ, giống Camp (spec ghi "cổng về làng").
3. Bí mật mở theo khoảng cách tới mép collider, không tính từ tâm.
4. Vách nứt mở bằng R/Space/F khi đứng sát, vì đòn đánh chỉ trúng `EnemyController`.
5. Rừng đi lách qua được giữa các thân cây (giống Camp). Mở rương cũng tính bí mật đứng trước nó.
6. Rương c10 cho `mystery_pet_egg` (id thật). Rương c08/c09 cho thảo dược/quặng ×5 + 30 xu: nếu túi đã đủ 99 thì báo "túi đầy".
7. Rương ngoài trời tự bắt phím, vì khung gợi ý tương tác chỉ quét `WorldRoot`.
8. Boss dùng cơ chế đập sẵn có `CyclopsSlam` (bán kính 2,6, sát thương 14), không có dạng nổi giận.
9. Boss sinh chung đường với quái của layout (có EXP, hồi sinh sau 10 phút). Đầy ô bùa thì không đánh dấu đã nhận.
10. Màu quái chỉnh qua `SpriteRenderer.color`. Bùa tạm dùng icon nhẫn của Basic Charm.
11. Trang bản đồ khi khoá hiện nút "ĐÃ KHÓA", bấm vào thì hiện câu yêu cầu đầy đủ (nút quá hẹp cho cả câu).
12. Vùng không có trong danh sách luôn bị khoá.

## Còn lại / rủi ro
- MiniMap (phần chưa commit của người dùng) vẫn ghi tên "Trại rừng goblin" khi ở Tropical.
- Hero đi lên được dải vách đá phía trên (Camp cũng vậy: vách chưa có collider).
- Bùa Warden Charm chưa có icon riêng.
- Đòn đập của boss mới được thử bằng Play Mode tự động và ảnh chụp, chưa có người chơi tay.
- Mỗi lần sinh lại `Tropical_Layout.txt` phải nhập lại bằng `ImportAsset(ForceUpdate)`.
