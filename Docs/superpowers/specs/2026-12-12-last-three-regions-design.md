# Ba vùng cuối: Volcanic, Aquatic, Sky — thiết kế và kế hoạch

Người dùng (2026-12-12): "tự làm hết 3 vùng còn lại luôn đi, làm xong tôi check". Họ giao trọn; mọi lựa chọn dưới đây là của Claude, ghi lại để người dùng đối chiếu.

## Ý định
Hoàn thành chuỗi vùng khám phá. Mỗi vùng theo đúng công thức đã duyệt ở Tropical và Frozen: một map ngoài trời có art riêng, 6 bãi quái, 10 bí mật, 10 rương, thưởng tìm đủ là decor + danh hiệu, và một mini boss rơi một món trang bị hiếm một lần.

## Không làm
- Không đổi Camp, Tropical, Frozen (dấu vân Camp `d5654bbcc5df52f9` phải giữ nguyên; hai bộ test cũ phải PASS).
- Không thêm cơ chế mới (không bay, không bơi). Nước/dung nham/biển mây đều là ô không đi được như nước ở Camp.
- Không lưu scene/prefab, không đổi package.

## Chuỗi mở khoá
| Vùng | Mở khi | Quái (Lv) | Boss | Đồ rơi |
|---|---|---|---|---|
| Volcanic Field | hạ Khổng Lồ Băng | 9–12 | **Titan Dung Nham / Magma Titan** | vũ khí **Magma Maul** (công 10) |
| Aquatic Field | hạ Titan Dung Nham | 12–15 | **Titan San Hô / Coral Titan** | phụ kiện **Tide Pearl** (công 8, máu 40) |
| Sky Field | hạ Titan San Hô | 15–18 | **Titan Bão Tố / Storm Titan** | giáp **Storm Plate** (thủ 16, máu 70) |

Khoá dùng chung một dạng: `unlock = "boss_down:<region>"`, đọc `ExploreLedger.IsBossDown`. Hai khoá cũ giữ nguyên.

## Cách làm (lựa chọn của Claude)
- **Art: đổi màu có chủ đích** từ bộ sẵn có, mỗi vùng một nguồn cây khác nhau để nhìn khác nhau:
  - Volcanic: nền tro đen, lối đá bazan, nước → dung nham cam; cây Camp → cây cháy than lá đỏ hồng; thác → thác dung nham.
  - Aquatic: nền cát sáng, nước xanh ngọc; cọ Tropical → cọ xanh lam san hô; vách đá san hô.
  - Sky: nền cỏ mây nhạt, nước → biển mây trắng; cây Camp → cây hoa hồng tím; vách đá trắng ngà.
  - Đã cân nhắc vẽ tay bộ mới từng vùng (như Frozen): đẹp riêng hơn nhưng gấp ba công; người dùng muốn xong cả ba để kiểm, nên chọn đổi màu.
- **Boss**: dùng khung dáng Khổng Lồ Băng (15 hàng animation, đòn đập có vòng báo trước), đổi bảng màu theo vùng. Chỉ số tăng dần (máu gốc 340 / 420 / 500).
- **Tượng decor** mỗi vùng: tượng pha lê đổi màu (obsidian lõi lửa, ngọc biển, mây vàng).
- **Icon đồ rơi**: đổi màu từ icon sẵn có (kiếm, bùa, giáp).
- **Layout**: mỗi vùng một mạng lối đi khác; bí mật 3 bụi, 3 vách nứt, 2 thác, 2 tán cây; khu sâu nhất có trứng pet và boss.

## Kế hoạch
1. Bảng vùng thêm 3 dòng + khoá `boss_down:` + màu quái theo vùng. Test trước (đỏ → xanh).
2. `Docs/WorldArt/Regions/tools/RegionArt.cs`: bộ art, art bí mật, tượng, cho cả 3 vùng.
3. `Docs/WorldArt/Regions/tools/make_layouts.mjs`: 3 layout.
4. Decor, item, gear, icon, catalog.
5. Boss: sheet + `Assets/Editor/R2CRegionBossSetup.cs` (3 dòng roster).
6. Play Mode từng vùng bằng phím thật; console 0 lỗi; prefs khôi phục; báo cáo `Docs/WorldArt/Regions/LAST_THREE_REGIONS_REPORT.md`.
