# P7C.7C — Đối chiếu video Windows Player

Level 1 đã có bằng chứng chơi thật trên Windows Development Build. Đây không còn là BLOCKED toàn bộ.

Release QA chưa PASS. Các mục còn thiếu nằm ở cuối.

WINDOWS_PLAYER_VISUAL_PASS: có.
COMBAT_VISUAL_PASS: có.
VICTORY_VISIBLE_PASS: có, theo đối chiếu khung hình của chủ dự án.
GAME_OVER_VISIBLE_PASS: có, cùng nguồn.
RETRY_VISIBLE_PASS: có về việc trở lại gameplay. Số Hero, Enemy và HUD sau Retry chưa đếm.
EXACT_KEY_INPUT_PENDING: F1–F5 đã có log. WASD, R, Space và skill 1–5 chưa có log từng phím.
SAVE_PENDING: registry player đã ghi màn 1. Chưa mở lại EXE để xem menu. Thời gian tốt nhất chưa đọc được.
PORTRAIT_PLAYER_PENDING: có. Player tự chọn landscape.
VISUAL_FIDELITY_OPEN: có. Không chấm 90–100%.

Không sửa combat, art, scene, save. Không Level 2, Level 5, Phase 12E, commit hay push.

## 1. Git

Nhánh `reference_rebuild_r2c`. HEAD `2f554ad`. `0cb5172` và `a79eb1b` còn trong lịch sử. `stash@{0}` không đổi. Không reset, clean, amend, merge, push. Không restore scene.

## 2. Nguồn

Báo cáo 7C.7A và 7C.7B giữ nguyên.

Chủ dự án: `GAME01_P7C7B_VIDEO_EVIDENCE_REVIEW.md`.

Video còn trên máy, đúng tên trong báo cáo đó:

- `20261023-0719-03.9259845.mp4`, 129 667 803 byte, 14:21.
- `20261023-0721-44.7421367.mp4`, 63 702 140 byte, 14:28.

Phase này không tách frame từ mp4. LEVEL COMPLETE và GAME OVER lấy từ bảng thời gian của chủ dự án. Ảnh menu và Wave 3/4 được xem trực tiếp: `Screenshot 2026-10-23 141745.png`, `Screenshot 2026-10-23 142135.png`.

`Player.log` của build, ghi lúc 14:28, trỏ tới `Builds/Level1_Playtest_Windows/Game01_Level1_Data`. Không có exception gameplay. Sáu dòng Curl là kết nối analytics. Một cảnh báo ComputeBuffer lúc thoát là log development build, không phải lỗi chơi.

## 3. Những gì video và log chứng minh

Menu GOBLIN CAMP, PLAY, LEVEL SELECT, CONTINUE, SETTINGS, EXIT, nhãn Development Build.

Settings rồi vào gameplay.

Hero rời spawn và đánh trong camp. Damage number và Combo xN HITS có trong video. Ảnh 14:21 còn thấy WAVE 3/4, tên Goblin Lv.3, hotbar và nút R.

Video 1 khoảng 45 giây có Wave 3. Khoảng 78–84 giây có WAVE CLEAR, LEVEL COMPLETE, NEXT LEVEL, REPLAY LEVEL, MAIN MENU. Sau đó có replay và sprite cùng hotbar đổi.

Video 2 có GAME OVER, RETRY, rồi gameplay trở lại. Có thêm một vòng Game Over rồi Retry.

`ClassCombat.Update` trong log gọi đúng dòng phím:

| Dòng | Phím | Class |
| --- | --- | --- |
| 74 | F1 | Aren |
| 75 | F2 | Brom |
| 76 | F3 | Lyra |
| 77 | F4 | Selene |
| 78 | F5 | Vex |

Aren lúc mở game là `Start`, không tính là bấm F1. F1 vẫn có một lần từ `Update`. Cả năm phím đều tới gameplay. Lần tiêm phím trong Editor ở 7C.7A không được dùng lại.

## 4. Những gì chưa chứng minh

Video không có lớp hiện phím. Log không ghi WASD, R, Space hay phím 1–5. Đòn đánh và di chuyển là có thật. Phím nào gây ra chúng thì chưa tách được. Cooldown từng skill chưa đo.

Retry nhìn thấy màn chơi. Chưa đếm một Hero, Wave 1, HP đầy, một HUD, và không sót Enemy.

Portrait 576×1024 chưa chạy trên Player. Log mở đầu: `Applied Landscape (auto 1920x1009) PPC 480x270 world 30.00x16.88`. Cửa sổ player khoảng 1902×991. Không chỉnh camera.

## 5. Save

Hai hồ sơ tách nhau. Không dùng `DeleteAll`.

Editor, `HKCU\Software\Unity\UnityEditor\DefaultCompany\My project`, vẫn là unlock 5, L1 1174 / 40 / 3. Thời gian L1 trong bản backup 7C.7B giải mã thành 14.52 giây. Khớp snapshot 7C.7A. Player không ghi đè hồ sơ này.

Player, `HKCU\Software\DefaultCompany\My project`, sau khi process đã thoát: unlock 2, điểm L1 843, combo 21, sao 3. Không có khóa L2–L4. Hồ sơ này bắt đầu từ unlock mặc định 1. Thắng màn 1 thì `UnlockLevel` mở màn kế, tức 2. Các số nguyên này đọc được. DWORD thời gian player không cùng kiểu 8 byte với Editor, nên không quy ra số giây.

Chưa mở lại EXE để xem CONTINUE hoặc Level Select. Vì vậy save chưa đóng.

## 6. Khác hình so với clip

Không có asset mới. Mức dưới là độ lệch hình, không phải lỗi crash.

| Mức | Điểm | So với |
| --- | --- | --- |
| HIGH | Đường đất vẫn là một dải dọc, hai bên là cỏ phẳng | C04, C06: bãi đất rộng hơn |
| HIGH | Hầu hết cây cùng một silhouette tròn. Compact chỉ một cây | C04, C19, C24 |
| MEDIUM | Camp có lều sừng, cờ, vạc, thùng, giá. Chưa dày như đám đạo cụ clip | C19, C22 |
| MEDIUM | Cỡ Hero và Goblin chưa đo lại trên khung Player | C24. Lần 7A thấy gần nhau và không đổi zoom |
| MEDIUM | WAVE, tên quái và combo đọc được ở landscape. Trong camp các tên xếp sát nhau. Chưa đo pixel với HUD | C03, C20, C22 |
| LOW | Có số damage, combo và một vệt skill. Chưa khớp từng frame VFX | C03, C20 |
| LOW | LEVEL COMPLETE và GAME OVER dùng được. Chưa so kiểu chữ với clip | C03, C20 |

Không có mục CRITICAL. Vòng chơi nhìn thấy vẫn chạy.

## 7. Kết luận

Level 1 playable trên Windows Player: menu, chiến đấu, bốn dấu wave tới Level Complete, Game Over, Retry, và F1–F5.

Chưa nghiệm thu release. Còn đúng phím đánh, save khi mở lại EXE, và một lượt 9:16. Checklist nằm trong `P7C7C_NEXT_PRIORITY.md`.
