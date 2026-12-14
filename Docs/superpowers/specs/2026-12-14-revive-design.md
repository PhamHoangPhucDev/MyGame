# Hồi sinh hai lựa chọn + kim cương tối thiểu (Việc 2) — thiết kế

Ngày 2026-12-14. Người duyệt hướng: chủ dự án ("Chọn A", "Ổn, viết thiết kế").

## Vì sao
Chết ở map ngoài hiện sống lại ngay ở cổng, chết ở phó bản thì thua luôn. Anh muốn kiểu game hiện nay: chết thì chọn trả kim cương để đứng dậy tại chỗ, hoặc về làng. Kim cương là tiền hiếm (nạp hoặc boss rơi), vàng là tiền thường.

## Mục tiêu
- Hộp hồi sinh khi hero chết ở **map ngoài** (CampMap đang chạy: Camp, Tropical, Frozen, Volcanic, Aquatic, Sky) và trong **phó bản** (`DungeonRun.Active`).
- Ví kim cương tối thiểu: lưu trong save, hiện trên HUD cạnh vàng, có nguồn rơi.
- Bỏ NPC thừa "Lính canh" (`npc_guard`); phó bản vào qua Gác cổng (Warden).

## Không làm (để việc sau)
- Cửa hàng, nạp kim cương, Phù dịch chuyển (Việc 3).
- Giới hạn lượt vào phó bản, bẫy, quái theo cấp (Việc 4).
- Chết trong làng / khu khác: giữ cách cũ (về làng, đầy máu).

## Phản mục tiêu
- Không để màn hình kẹt khi người chơi bỏ máy.
- Không cho mua mạng vô hạn để đánh boss.
- Không trừ kim cương khi chưa đủ, không cho số âm.
- Không làm mất save; không đổi UI/art đã duyệt ngoài hộp mới và ô kim cương.

## Cách đã chọn
- **A (đã chọn):** làm luôn ví kim cương tối thiểu trong Việc 2 để hồi sinh tại chỗ dùng được ngay; Việc 3 chỉ thêm cửa hàng.
- B: hộp hồi sinh với nút kim cương khóa "SẮP CÓ", kim cương làm ở Việc 3 — gọn hơn nhưng không thử được hồi sinh tại chỗ.

## Hành vi
**Hộp hồi sinh** (bộ UI trong game: Panel_Main, ruy băng xanh, nút gỗ, chữ VT323 hoa):
- Tiêu đề "BẠN ĐÃ GỤC". Dòng: "HỒI SINH TẠI CHỖ: ĐẦY MÁU, 3 GIÂY BẤT TỬ. HOẶC VỀ LÀNG."
- Nút **HỒI SINH 💎N** và nút **VỀ LÀNG**. Dòng đếm "TỰ VỀ LÀNG SAU 10S".
- Khi hộp mở: trận đứng yên (quái không đánh, hero không bị đánh thêm). Cách làm đứng yên do người làm chọn.
- **Hồi sinh tại chỗ:** trừ N kim cương, hero đầy máu tại chỗ chết, bất tử 3 giây, đóng hộp, trận chạy tiếp. Phó bản: lượt chơi tiếp tục, không reset.
- **Giá N:** 5, nhân đôi mỗi lần hồi sinh tại chỗ trong cùng một lượt (5 → 10 → 20 → 40, tối đa 40). Lượt = một lần vào map ngoài hoặc một lần vào phó bản; reset khi đổi map, về làng hay vào phó bản mới.
- **Thiếu kim cương:** nút xám, chữ "THIẾU KIM CƯƠNG", bấm không làm gì.
- **Về làng / hết 10 giây:** miễn phí, không phạt; hero đầy máu, đứng dưới NPC Map (như cổng về làng ở Việc 1). Trong phó bản: kết thúc lượt như thua (không ghi sao, không tính qua ải), rồi về làng.
- Esc / nút đóng: không có — phải chọn một trong hai (hoặc chờ hết giờ).

**Kim cương:**
- Lưu trong PlayerPrefs bằng tiền tố save hiện có (`WorldCatalog.SavePrefix + "gems"`), không âm.
- HUD: ô kim cương cạnh ô vàng (`WorldNavigator` HUD), cập nhật khi đổi số.
- Nguồn: boss map ngoài chết → 10% rơi 1–3 kim cương; boss phó bản (ải 5) thắng **lần đầu** → 5 kim cương; tặng một lần 20 kim cương khởi đầu (cờ riêng trong save, chỉ một lần).
- Có popup/nhãn nhỏ khi nhận kim cương (dùng kiểu nhãn nổi sẵn có).

**NPC:** bỏ `npc_guard` trong `WorldContent.Npcs` và `OriginalVillage` (hai dòng chưa commit của chủ dự án). Sửa dòng "Lính canh (`npc_guard`)" trong `2026-12-14-map-travel-design.md` thành Gác cổng.

## Ràng buộc
- Unity 6000.3.26f1, URP, Input System mới; landscape 16:9. Không đổi package, GUID, .meta, scene, prefab.
- Không sửa `PlayerMovement.cs`, `EnemyController.cs`, `PlayerCombat*.cs`. Móc vào file chủ dự án chưa commit thì giữ nhỏ và liệt kê để anh tự commit.
- Test: EditMode cho ví/giá; Play cho hộp hồi sinh ở map ngoài và phó bản; sao lưu/khôi phục save trong Unity.

## Để người làm quyết
- Cách làm trận đứng yên khi hộp mở; vị trí chính xác hộp; icon kim cương (vẽ 1 mẫu, chờ duyệt).
- Chỗ móc vào luồng chết hiện có: `CampMap.Update` (hồi sinh ở cổng), `WorldNavigator.Update` (về làng), `LevelFlow.OnHeroDied` (Game Over phó bản).
