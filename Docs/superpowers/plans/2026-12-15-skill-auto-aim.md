# Chiêu tự nhắm như đòn R — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Chiêu tấn công quay về cùng mục tiêu với R (ưu tiên quái đã chạm chọn) trong tầm của chiêu, chiêu vùng rơi đúng chỗ quái, và tầm với mọi chiêu tấn công ≥ tầm R của class.

**Architecture:** Hai hàm thuần trong `CombatTargeting` (tầm với theo kiểu chiêu; chọn mục tiêu theo thứ tự ưu tiên) và một bước `AimSkill` trong `PlayerCombat.TryCast` chạy trước `RunBehaviour`. Chiêu vùng đọc điểm nhắm `_skillAimPoint`. Số được chỉnh ở cả `ClassKit.cs` (hàm Fill) lẫn 5 file `.asset` đang chạy.

**Tech Stack:** Unity 6000.3, C#, test EditMode tự viết (`Assets/Editor/*Tests.cs`, gọi qua `expr.cs`).

**Spec:** `Docs/superpowers/specs/2026-12-15-skill-auto-aim-design.md`

## Global Constraints
- Không thêm UI, không đổi sát thương / hồi chiêu / VFX / art.
- Chiêu không tấn công (Guard, Stealth, Taunt, IronWall, LeapBack, WindStep, Blink, ManaShield, Bulwark) không tự nhắm.
- Hero không tự chạy khi bấm chiêu.
- Không đổi GUID/.meta; kit đang chạy: `Assets/Art/Rebuild/R2C/ClassKits/ClassKit_Aren_Designed.asset`, `.../ClassKit_Vex.asset`, `Assets/Resources/R2C/ClassKit_{Brom,Lyra,Selene}.asset`. `ClassKit_Aren.asset` không dùng — không sửa.
- Tầm R: `combo.autoTargetRadius` của kit (cận chiến 1,8; Lyra 6; Selene 5,5).

## Review Focus
1. Quái đã chọn ở ngoài tầm chiêu nhưng có quái khác trong tầm → nhắm quái trong tầm (không quay về con ở xa).
2. Không có quái nào → chiêu bắn theo hướng đang nhìn như cũ, không lỗi null.
3. Quái chết giữa lúc chờ (anticipation) của chiêu vùng → chiêu vẫn rơi ở điểm đã nhắm, không lỗi.
4. Chiêu tiện ích (Blink, LeapBack) không bị đổi hướng bởi bước nhắm.
5. Bấm chiêu khi đang tàng hình (Vex Stealth) → nhắm vẫn chạy, không phá luật hủy tàng hình hiện có.

---

### Task 1: Tầm với của chiêu + quy tắc cân bằng

**Files:**
- Modify: `Assets/Scripts/Combat/CombatTargeting.cs`, `Assets/Scripts/Combat/ClassKit.cs`, 5 file kit `.asset` ở trên
- Test: `Assets/Editor/SkillAimTests.cs` (mới, + .meta), thêm `SkillAimTests.Run()` vào `expr.cs`

**Interfaces:**
- Produces: `public static bool IsAttackSkill(SkillBehaviour b)`; `public static float SkillReach(SkillDef d)` (trong `CombatTargeting`).

- [ ] **Step 1: Viết test thất bại** `SkillAimTests.ReachByShape` và `SkillAimTests.LiveKitsReachAtLeastR`:
```csharp
Check(Approx(CombatTargeting.SkillReach(new SkillDef{behaviour=SkillBehaviour.BurstAhead, range=1.1f, radius=1.7f}), 2.8f), "burst = range+radius");
Check(Approx(CombatTargeting.SkillReach(new SkillDef{behaviour=SkillBehaviour.Charge, dashDistance=4f, radius=0.8f}), 4.8f), "dash = distance+radius");
Check(Approx(CombatTargeting.SkillReach(new SkillDef{behaviour=SkillBehaviour.DashStrike, speed=13f, duration=0.15f, radius=1.5f}), 3.45f), "dash w/o distance = speed*duration+radius");
Check(Approx(CombatTargeting.SkillReach(new SkillDef{behaviour=SkillBehaviour.Whirlwind, radius=2.2f}), 2.2f), "around hero = radius");
Check(Approx(CombatTargeting.SkillReach(new SkillDef{behaviour=SkillBehaviour.Quake, radius=1.5f, count=3}), 3.5f), "quake rings grow 1 u");
Check(Approx(CombatTargeting.SkillReach(new SkillDef{behaviour=SkillBehaviour.ArrowRain, radius=2f}), 4f), "arrow rain default range 4");
Check(!CombatTargeting.IsAttackSkill(SkillBehaviour.Blink) && CombatTargeting.IsAttackSkill(SkillBehaviour.PierceBeam), "utility skills excluded");
// LiveKitsReachAtLeastR: load the 5 live kits (AssetDatabase); for slot2,3,4,V,C with IsAttackSkill:
//   Check(SkillReach(def) >= kit.combo.autoTargetRadius - 0.001f, kit.displayName + " " + def.displayName);
```
- [ ] **Step 2: Chạy** `expr.cs` → FAIL (không biên dịch: thiếu `SkillReach`).
- [ ] **Step 3: Cài `IsAttackSkill`, `SkillReach`** theo bảng trong spec ("Cách làm"). ShieldBash = `range + radius`; ShieldCharge/Charge/DashStrike = (`dashDistance` > 0 ? `dashDistance` : `speed*duration`) + `radius`; CrescentStrike/GroundSlam/Whirlwind = `radius`; Quake = `radius + max(0,count-1)`; còn lại = `range` (ArrowRain: 4 nếu `range` ≤ 0).
- [ ] **Step 4: Chạy** → `ReachByShape` PASS; `LiveKitsReachAtLeastR` FAIL liệt kê chiêu vi phạm. Ghi danh sách vào ledger.
- [ ] **Step 5: Chỉnh số** từng chiêu vi phạm lên tối thiểu bằng tầm R (+0,1 cho cận chiến) — sửa cả hàm Fill trong `ClassKit.cs` lẫn giá trị trong `.asset` tương ứng. Đã biết: Vex Whirlwind `radius` 1.6 → 1.9; Lyra ArrowRain `range` 0 → 6. Mỗi thay đổi một dòng `Ruling:` trong ledger.
- [ ] **Step 6: Chạy** → `PASS | PASS | PASS | PASS`.
- [ ] **Step 7: Commit** `"Skill reach per shape; every attack skill reaches at least the class R range."`

### Task 2: Chọn mục tiêu cho chiêu và quay hướng

**Files:**
- Modify: `Assets/Scripts/Combat/CombatTargeting.cs`, `Assets/Scripts/Combat/PlayerCombat.cs` (`TryCast`, thêm `AimSkill`), `Assets/Scripts/Combat/PlayerCombat.R2C.cs`
- Test: `Assets/Editor/SkillAimTests.cs`

**Interfaces:**
- Consumes: `SkillReach`, `IsAttackSkill` (Task 1); `TapTarget.SelectedEnemy`.
- Produces: `public static Health PickSkillTarget(Health chosen, Health sticky, Health nearest, Vector2 hero, float reach)`; field `Vector2? _skillAimPoint` trong `PlayerCombat` (null = không có mục tiêu).

- [ ] **Step 1: Viết test thất bại** `SkillAimTests.PickOrder` (tạo Health giả bằng GameObject, như `HeadArrowTests.MakeEnemy`):
```csharp
// chosen at 3, sticky at 1, nearest at 1, reach 4 → chosen
// chosen at 6 (out), sticky at 2, reach 4 → sticky
// chosen null, sticky dead, nearest at 2 → nearest
// all null → null
// chosen dead → skipped
```
- [ ] **Step 2: Chạy** → FAIL (thiếu `PickSkillTarget`).
- [ ] **Step 3: Cài `PickSkillTarget`** (đo khoảng cách tới `transform.position`, bỏ qua null/IsDead/ngoài `reach`). Thêm `void AimSkill(SkillDef d)` trong `PlayerCombat`: nếu `!IsAttackSkill(d.behaviour)` → `_skillAimPoint = null; return;` ngược lại lấy `nearest = CombatTargeting.FindNearestEnemy(pos, reach, enemyMask)`, gọi `PickSkillTarget(TapTarget.SelectedEnemy, _stickyTarget, nearest, pos, SkillReach(d))`; có mục tiêu → quay `_facing`, gán `_stickyTarget`, `_skillAimPoint = target.transform.position`. Gọi `AimSkill(def)` trong `TryCast` ngay trước `RunBehaviour(def)`.
- [ ] **Step 4: Chiêu vùng đọc điểm nhắm:** `BeginArrowRain` tâm = `_skillAimPoint ?? pos + dir*SkillReach(d)`; `BeginRuneZone`, `PerformExecute`, `PerformShadowStep` dùng mục tiêu từ `PickSkillTarget` thay cho `FindNearestEnemy` riêng; `BeginMeteor` dùng `_skillAimPoint` nếu quái đã chọn trong tầm, còn lại giữ `TryDensestEnemyPoint`. Không đổi chữ ký public.
- [ ] **Step 5: Chạy** → `PASS | PASS | PASS | PASS`; console 0 lỗi biên dịch.
- [ ] **Step 6: Commit** `"Attack skills aim like R: chosen monster, then sticky, then nearest in skill reach; zone skills land on the target."`

### Task 3: Chạy thử trong Play Mode

- [ ] **Step 1:** Backup PlayerPrefs (Backup.cs). Vào Play, Training, class Aren: đặt goblin lệch 90° so với hướng nhìn, cách 2 ô; tung Flame Burst bằng eval `TryCast(slot2)` → máu goblin giảm. Ghi máu trước/sau.
- [ ] **Step 2:** Đổi Lyra (`ClassCombat` đổi class như các test trước), chạm chọn goblin cách 5 ô, tung Mưa Tên → tâm vùng cách goblin < 0,5 ô, máu giảm.
- [ ] **Step 3:** Không có quái trong tầm: tung Flame Burst → không lỗi, `_facing` không đổi.
- [ ] **Step 4:** `console_status` 0 lỗi; chụp 1 ảnh vào `Docs/WorldArt/Village/shots/skill_aim.png`; dừng Play, Restore.cs, so prefs.
- [ ] **Step 5: Commit** ảnh + ghi kết quả vào ledger.
