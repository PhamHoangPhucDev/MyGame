# Việc 4 — Phó bản: báo cáo (2026-12-14)

Spec: `Docs/superpowers/specs/2026-12-14-dungeon-design.md` · Plan: `Docs/superpowers/plans/2026-12-14-dungeon.md`
Commits: 6b6cd67 (lượt + vé), caf2a78 (độ khó), d9b9c64 (art bẫy + vé), 616366c (bẫy), bafea25 (bản đồ ải, bỏ vệt mũi tên), d7031ab (lượt trong game, vé ở shop, vé rơi), 12fea21 (Hang Luyện Công).

## Đã làm
- **Lượt vào/ngày**: mỗi phó bản 3 lượt, Hang Luyện Công 2 lượt; reset theo ngày. Bảng Gác cổng ghi "LƯỢT n/3"; hết lượt thì nút xám "HẾT LƯỢT", có vé thì hiện "DÙNG VÉ (+1)".
- **Vé phó bản**: mua 5 💎 ở Cửa hàng kim cương (tối đa 99); boss ngoài map rơi 5% ("+1 VÉ PHÓ BẢN"). Vé dùng được cho phó bản lẫn hang.
- **Chơi trong 1 lượt**: đi tiếp ải sau không tốn lượt; chơi lại một ải tốn 1 lượt (hết lượt thì về làng).
- **Độ khó tăng dần**: cấp quái = max(đề nghị, cấp hero + (ải−1) + 5×phó bản); máu và sát thương nhân theo cấp (cả boss). Nhãn "Lv.N".
- **Bẫy**: gai, lỗ lửa (tắt / nháy đỏ 1 s / phun), khe bắn tên; ải 1–5 có 2/4/5/6/8 bẫy; chỉ hại hero (8% máu), tôn trọng thời gian bất tử. Không có vệt báo hướng tên.
- **Bản đồ ải**: chạm minimap mở bản đồ cả ải (không sương, không chú thích, không hiện bẫy).
- **Hang Luyện Công**: nền Volcanic, quái gấp đôi, không boss; quái cùng cấp hero, exp ×2, hồi quái 15 s, không rơi đồ; 30 phút/lượt (dừng khi pause/hồi sinh); hết giờ về làng cạnh Gác cổng; không dùng phù dịch chuyển; không có trên bản đồ thế giới.

## Test (có log trong lần chạy này)
- EditMode `DungeonJobTests.Run()` → **Dungeon PASS** (lượt, vé, đổi ngày, tỉ lệ rơi, công thức độ khó, icon, đồng hồ hang, layout hang 136 = 2×68 quái, không boss).
- Play (Editor, chơi bằng code): ScaledStage, TrapCounts s1–s5, TrapHits, TrapsCleared, MapNoFog, MiniNoTraps, MapOpens, EntriesShown, NoEntryNoStart, TicketButton, NextStageFree, ReplayNoEntry, ShopTicket, TicketDrop, CaveEnter, CaveExp, CaveNoDrops, CaveNoScroll, CavePause, CaveTimeout, CaveLeaveEarly, CaveBoard, CaveNotOnWorldMap, CaveRespawn, CaveFreshSession → **PASS**.
- FullLoop (nút thật): bảng → ải 1 (3/3→2/3) → chạm minimap mở/đóng bản đồ → dính gai → qua ải → "Next" sang ải 2 không tốn lượt → về làng → hết lượt "HẾT LƯỢT" → mua vé qua nút kim cương → "DÙNG VÉ (+1)" → vào ải → hang → hết giờ về cạnh Gác cổng → **PASS**.
- Bộ cũ: Shop, Revive, Travel, V2/Trop/Frozen/Last, AreaMapRules, gem-shop FullLoop → **PASS**. Console 0 lỗi. Save khôi phục: restored 207, diff=0.
- FPS hang 10.9 ms/khung so với Tropical 10.5–11.0 ms (cùng phiên Editor).

## Chưa test (NOT TESTED)
- Chơi tay bằng phím/chạm thật; bản build Windows/Android.
- Đổi ngày thật lúc đang trong ải (chỉ test bằng đồng hồ giả trong EditMode).
- Hang chạy đủ 30 phút thật (test tua bằng `Tick`).

## Móc vào file của anh (CHƯA commit — anh commit cùng thay đổi của anh)
- `Assets/Scripts/UI/DungeonSelectPanel.cs`: nhãn "LƯỢT n/3", nút "DÙNG VÉ (+1)", trừ lượt khi vào; nút "HANG LUYỆN CÔNG" + "LƯỢT n/2".
- `Assets/Scripts/UI/DungeonHud.cs`: bỏ sương trên minimap ải, ẩn bẫy, chạm minimap mở bản đồ ải.
- `Assets/Scripts/World/WorldNavigator.cs`: một dòng `EnterCave()` (vào hang).
Code đã commit không gọi các móc này, nên HEAD vẫn biên dịch khi thiếu chúng.

## Ảnh
`shots/board_entries.png`, `shots/board_ticket.png`, `shots/shop_ticket.png`, `shots/map_s2_big.png`, `shots/traps_s5_on.png`, `shots/cave.png`, `shots/board_cave.png`.
