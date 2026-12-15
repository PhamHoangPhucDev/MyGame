# Chiêu tự nhắm như đòn R — thiết kế (bước 1)

Ngày: 2026-12-15. Người dùng duyệt: "Duyệt bước 1, lập kế hoạch".

## Vì sao
Người chơi thấy "tầm đánh thì xa mà tung skill lại gần". Nguyên nhân: R tự quay về quái gần nhất trong `autoTargetRadius` (cận chiến 1,8 ô; Lyra 6; Selene 5,5) và ưu tiên quái đã chạm chọn. Nhưng 11/17 chiêu tấn công chỉ bắn theo `_facing` hoặc nổ quanh chân hero. Quái đứng lệch hướng hoặc ở mép tầm R thì chiêu hụt.

Khảo sát (Diablo Immortal, MOBA mobile, Archero): chiêu mặc định tự nhắm cùng mục tiêu với đòn thường; nhắm tay là tùy chọn bấm giữ (để bước 2).

## Mục tiêu
- Bấm chiêu tấn công → hero quay về mục tiêu trước khi tung, theo thứ tự:
  1. quái đã chạm chọn (`TapTarget.SelectedEnemy`) nếu trong tầm chiêu;
  2. `_stickyTarget` của R nếu trong tầm chiêu;
  3. quái gần nhất trong tầm chiêu;
  4. không có ai → giữ hướng đang nhìn (như hiện nay).
- Chiêu vùng đặt điểm rơi trên mục tiêu khi có: Mưa Tên (đang cố định 4 ô phía trước). Vòng Phù Chú, Đoạt Mệnh, Bước Bóng dùng cùng thứ tự ưu tiên ở trên (hiện bỏ qua quái đã chọn). Mưa Sao Băng giữ "chỗ đông quái nhất", nhưng ưu tiên quái đã chọn nếu trong tầm.
- Cân bằng số theo quy tắc: **tầm với của mỗi chiêu tấn công ≥ tầm R của class đó.**

## Không làm
- Không thêm giao diện (vòng chỉ tầm, bấm giữ để nhắm — đó là bước 2).
- Không đổi sát thương, hồi chiêu, VFX, art.
- Chiêu phòng thủ / di chuyển (Guard, Stealth, Taunt, IronWall, LeapBack, WindStep, Blink, ManaShield, Bulwark) không tự nhắm.
- Hero không tự chạy tới quái khi bấm chiêu (chỉ R làm việc đó).

## Cách làm (đã chọn: hướng 1)
- Một hàm thuần `SkillReach(SkillDef d)` tính tầm với theo kiểu chiêu:
  - nổ phía trước (BurstAhead, ShieldBash): `range + radius`;
  - lướt (DashStrike, Charge, ShieldCharge): quãng lướt (`dashDistance`, hoặc `speed*duration`) + `radius`;
  - quanh người (Whirlwind, GroundSlam, CrescentStrike): `radius`; Quake: `radius + (count-1)`;
  - bắn / vùng xa (ProjectileFan, SlowOrb, PierceBeam, RuneZone, ArrowRain, Execute, ShadowStep, MeteorShower): `range` (Mưa Tên mặc định 4 nếu `range` = 0).
- Một hàm `AimSkill(SkillDef d)` gọi trong `TryCast` ngay trước `RunBehaviour` cho chiêu tấn công: chọn mục tiêu theo thứ tự trên trong `SkillReach`, quay `_facing`, gán `_stickyTarget`, lưu điểm nhắm `_skillAimPoint` cho chiêu vùng.
- Chỉnh số chỗ đang vi phạm quy tắc (cận chiến ≥ 1,8; Lyra ≥ 6; Selene ≥ 5,5). Ví dụ đã thấy: Vex Whirlwind `radius` 1,6 → 1,9; Lyra Mưa Tên tâm cố định 4 → `range` 6 nhắm vào quái. Danh sách đầy đủ do bước kế hoạch kiểm từ `ClassKit.cs` bằng test.

## Để lại cho người làm
- Cách lưu điểm nhắm cho từng chiêu vùng; giữ chữ ký public hiện có.
- Kiểm bằng test EditMode (hàm thuần + kiểm toàn bộ 5 kit theo quy tắc tầm) và chạy thử Play Mode với Aren, Lyra (chiêu hụt trước đây giờ trúng).
