# Hearthvale — bộ nhớ dự án

## PROJECT OVERVIEW
- Game: **Hearthvale** (`productName`), thư mục Game01. Pixel-art RPG 2.5D. Hãng: Egeadstudio.
- Unity **6000.3.26f1**. URP **17.3.0** (`Assets/Settings/UniversalRP.asset`).
- Input System **1.20.0**; `activeInputHandler: 1` (gói mới, không phải Input Manager cũ).
- Package trong manifest: 2D Animation 13.0.6, Aseprite 3.0.2, Tilemap, uGUI 2.0.0, Timeline 1.8.13, Test Framework 1.6.0.
- Nền tảng đã thấy: Windows trong báo cáo V1; `androidStartInFullscreen: 1`. iOS chưa đối chiếu.
- Màn hình khóa ngang, profile **16:9**. Autorotate dọc tắt; `AspectProfileService.Detect()` luôn Landscape. Pixel Perfect **5.1.1**.

## CURRENT DEVELOPMENT STATUS
Nguồn: `Docs/Release/GAME01_V1_RELEASE_REPORT.md`. Lần này không chơi lại game.
- Level 1–4 trong `Assets/Scenes/GameplayPrototype_Phase4Test.unity`. Level 4 kết thúc chiến dịch. `Level5_GobriderStronghold.asset` còn dữ liệu, báo cáo ghi COMING SOON — chưa xong.
- Báo cáo V1: 5 class, combat, victory, game over, retry, save — PASS bằng method call. Phím WASD, R, Space, skill 1–5, F1–F5 chưa được bấm.
- Script có mặt, chưa đọc thân hàm: `Assets/Scripts/Player/PlayerMovement.cs`; `Assets/Scripts/Combat/PlayerCombat.cs`, `PlayerCombat.R2C.cs`, `ClassCombat.cs`, `ClassKit.cs`, `Health.cs`; `Assets/Scripts/Enemy/EnemyController.cs`, `EnemySpawner.cs`, `R2CMonsters.cs`; `Assets/Scripts/Level/LevelFlow.cs`, `LevelFlowUI.cs`; `Assets/Scripts/UI/SkillHotbarUI.cs`, `BossHudUI.cs`, `MobileTouch.cs`; `Assets/Scripts/FX/KitVfx.cs`; `Assets/Scripts/World/WorldSave.cs`.
- Hero: `Docs/ReferenceRebuild/R2/R2C_OriginalHero/` và `Assets/Art/Rebuild/R2C/` (Aren, Brom, Lyra, Selene, Vex, Monsters). `HANDOFF_INDEX.md` (2026-10-21) cũ hơn các thư mục class này.
- Phase 12E đang tạm dừng theo quy tắc project. Lần này không mở báo cáo phase 12.
- Chưa xác minh: chi tiết AI, số skill từng class, Console hiện tại.

## PROJECT STRUCTURE
- `Assets/`: Art, Data, Editor, Resources, Scenes, Scripts, Settings. Bỏ qua `EditorTemp`, `Screenshots`, `_Recovery`.
- Script: `Assets/Scripts/{Player,Combat,Enemy,Level,UI,Camera,FX,World,Progression,Audio,Debug}`.
- Camera: `Assets/Scripts/Camera/CameraFollow.cs`, `AspectProfileService.cs`.
- Thêm file có mặt, chưa đọc: `Assets/Scripts/Enemy/EnemyWorldUI.cs`; `Assets/Scripts/Level/LevelExitGate.cs`, `LevelMapController.cs`; `Assets/Scripts/Audio/GameAudio.cs`; `Assets/Scripts/Progression/SkillTree.cs`, `Gear.cs`.
- Popup sát thương: `Assets/Scripts/Combat/DamagePopup.cs`. Nhãn thế giới: `Assets/Scripts/UI/WorldLabelsCanvas.cs`.
- Danh sách scene build: `ProjectSettings/EditorBuildSettings.asset`.
- Fixture, không nằm trong 4 mục Editor build đã đọc: `Assets/Scenes/P7C41_DirtCornerFixture.unity`, `Assets/Scenes/P7D1C_DirtCornerFixture.unity`.
- Scene build bật: `Assets/Scenes/GameplayPrototype_Phase4Test.unity` (scene player V1), `Assets/Scenes/ReferenceCombatSandbox.unity` (Editor; báo cáo V1 không đưa vào player).
- Build tắt: `Assets/Scenes/SampleScene.unity`, `Assets/Scenes/GameplayPrototype.unity`. File `*_backup_*` và `Assets/_Recovery/` không phải scene làm việc.
- Level data: `Assets/Data/Levels/Level1_GoblinForestCamp.asset`, `Level2_ForestTrail.asset`, `Level3_AbandonedCamp.asset`, `Level4_GoblinOutpost.asset`, `Level5_GobriderStronghold.asset`.
- Prefab tìm thấy: 11 file. Môi trường `Assets/Art/GoblinCampPhase4/Prefabs/`. Hero chỉ `Assets/Art/Rebuild/R2C/Aren/Prefabs/Player_Aren.prefab`. Không có `Assets/Prefabs`.
- Input actions: `Assets/Settings/InputSystem_Actions.inputactions`.
- Việc combat/level: mở `PlayerCombat.cs` rồi `LevelFlow.cs`. Việc làng/nhà: mở `Assets/Scripts/World/` (có mặt; mức hoàn thành chưa đọc). Thư viện tra cứu: `.ai-game-team/knowledge/INDEX.md`, chỉ khi task cần.

## DEVELOPMENT RULES
- Giữ gameplay, UI, art và scene đã duyệt. Không thiết kế lại nếu không được yêu cầu.
- Hero đang dùng nằm ở `Assets/Art/Rebuild/R2C/`. Không dựng lại Hero Phase 4 cũ.
- Không xóa `.meta`, GUID hay reference prefab. Không đổi package hay cấu trúc thư mục.
- Giữ landscape 16:9 đúng Player Settings và `AspectProfileService`. Không bật lại 9:16 nếu không được yêu cầu.
- Sửa tối thiểu. Không nhận test hoặc build đã pass nếu không có log của lần chạy đó.

## TOKEN OPTIMIZATION RULES
- Mỗi task tìm đường dẫn trước, chỉ đọc file liên quan. Lúc đầu tối đa 3 file; mở thêm khi có lý do. Mặc định Sonnet khi có.
- Không quét `Library`, `Temp`, `Logs`, `Obj`, `Build`, `.git` hay asset nhị phân lúc khởi động. Không phân tích lại hệ thống ngoài task.
- Không tự gọi nhiều agent. Chỉ dùng skill đúng việc. Console chỉ lấy lỗi liên quan. GitNexus chỉ khi cần phụ thuộc.
- Việc lớn: nêu kế hoạch ngắn trước. Báo cáo tối đa 5–8 dòng và ghi PASS, FAIL hoặc NOT TESTED đúng sự thật.

## Chưa xác minh lần ghi này
- Exe trong báo cáo: `Builds/Game01_V1_Windows/Game01_V1.exe`.
- Hành vi AI, từng clip animation, và Console hiện tại.

## SUPERPOWERS (áp dụng cho MỌI lệnh chat, từ 2026-11-03)
- Mỗi tin nhắn: đọc CLAUDE.md này + kiểm tra skill superpowers phù hợp TRƯỚC khi trả lời hay hành động (kể cả câu hỏi nhỏ). Báo "Đang dùng [skill] để [mục đích]".
- Tính năng/thay đổi hành vi mới → `superpowers:brainstorming` → `superpowers:writing-plans`. Bug/test fail → `superpowers:systematic-debugging`. Viết code → `superpowers:test-driven-development` khi test được.
- Trước khi báo xong/commit → `superpowers:verification-before-completion`. Xong nhánh → `superpowers:finishing-a-development-branch`.
- Xung đột với quy tắc token/agent ở trên: CLAUDE.md thắng. Chạy plan bằng `superpowers:executing-plans` (inline); KHÔNG dùng `subagent-driven-development` / `dispatching-parallel-agents` trừ khi người dùng yêu cầu.
