# Training Field (Bãi tập) — UI proposal (2026-10-30)

Status: **WAITING FOR APPROVAL**. No Unity code changed yet.
Style: `Docs/UI/Reference/GAME01_UI_VIDEO_REFERENCE.md` (Damage Test panel V09 / frame 14, slate `#1C1F26` + border `#4A5260`, plum `#4A3140` + border `#B89AA0`, gold `#F2D84A` DPS, green `#7ED67E` PLAY/LIVE). Font PressStart2P, kit px (landscape 640×360 Px 3, portrait 288×512 Px 2).

## What exists today (survey)

| Item | Where | Notes |
|---|---|---|
| Zone `WorldZone.Training` ("Training Field" / "Bãi tập") | `WorldNavigator.cs:330`, `WorldCatalog.Training` | Graybox ground + road, gate "Back" → Village. Hub signpost "ToTraining". |
| Monster loop | `TrainingGround` (`WorldActivities.cs`) | 3 alive (goblin + goblin archer), respawn 6 s, +8 EXP per kill, loot. Exposes `Alive`, `ExpGained`, `ArcherReady`. |
| Training dummy | `WorldServices.BuildDummy` | GameObject `TrainingDummy`, `Health` 200 HP, `Hurtbox`, label shows last hit, revives on death (`ReviveFull`). |
| Class switch | `ClassCombat.Select(slot)` | F1–F5 (Aren, Brom, Lyra, Selene, Vex). Has out-of-combat gate + toast. |
| Current UI | prompt plate `ZoneHint()` | Only "Training. EXP 370 Lv 8". No zone status plate, no DPS, no exit button (only walking to the gate). |

Current captures: `current/TRAINING_NOW_9x16.png`, `current/TRAINING_NOW_16x9.png`.
Issues seen: nameplates of goblins and the dummy overlap; goblins attack the hero while hitting the dummy.

## Proposed UI — phase A (existing logic only)

| # | Element | Data / action (existing API) |
|---|---|---|
| 1 | **Zone status plate** (reuses `_zoneStatusPlate` in `RefreshZoneStatus`) — `QUAI 3/3  HOI 6S`, `EXP PHIEN +24`, `LV 8` + EXP strip | `Training.Alive`, `WorldCatalog.TrainingGround.maxAlive/respawnSeconds`, `Training.ExpGained`, `WorldSave.Exp/Level`, `WorldCatalog.ExpPerLevel` |
| 2 | **Damage Test panel** — LIVE, big DPS, DMG, TIME, HITS, MAX, dummy HP bar, RESET / PAUSE / PLAY, ✕ | Subscribes to the dummy's `Health.Damaged` (UI-side sum, no gameplay change). RESET = `Health.ReviveFull()` + clear meter. PAUSE/PLAY only freeze the meter. Auto-opens when the hero comes within ~3 units of the dummy; ✕ hides it. |
| 3 | **Class chips** A B L S V (active = gold outline) | `ClassCombat.Select(i)`; active from `ClassCombat.ActiveSlot`. Select's own gate/toast stays. PC shows F1–F5 hints. |
| 4 | **VE LANG** button (plum) | `WorldNavigator.Show(WorldZone.Hub)` (same as the gate). |
| 5 | **x49 HITS** counter near the dummy | Same hit count as the panel; fades 2 s after the last hit. |

Per layout:
- **PC 16:9** (`TRAINING_MOCK_PC_16x9.png`): panel right-middle 196×111, key hints `F9` reset, `F10` show/hide (R is the basic attack, so not reused); class strip left with F1–F5.
- **Mobile 16:9** (`TRAINING_MOCK_MOBILE_16x9.png`): same places, tap targets ≥ 20 kit px, no key hints, joystick untouched.
- **Mobile 9:16** (`TRAINING_MOCK_MOBILE_9x16.png`): panel docked bottom 276×110 above joystick/hotbar (the prompt plate hides while the panel is open; the dummy has no interact line); class chips vertical on the right; VE LANG under the coins.

## As built (2026-10-30, `Assets/Scripts/UI/TrainingHud.cs`)
Approved: phase A, panel auto-opens near the dummy, PC keys F9/F10.
Changed from the mockup after Play Mode checks, because the panel covered the hero/dummy:
- 16:9: panel moved to the left column (under a horizontal A–V class row with F1–F5 under each chip).
- 9:16: panel is an 82 px strip above the joystick/hotbar; LIVE + DPS share the header, the title and key hints are hidden.
- The hit counter is clamped to the screen edge. LocText shows PLAY as CHOI, LV as CAP and HITS as DON.
Captures: `Docs/UI/screens_runtime/TRAINING_PC_16x9.png`, `TRAINING_MOBILE_9x16.png`. Mobile 16:9 uses the PC layout without key hints (not checked on a device).

## Phase B (needs logic — see `TRAINING_UI_CONTRACT.md`)
Per-skill damage table, crit count, dummy type/difficulty picker, "peaceful" toggle (stop goblin spawns while testing), cooldown reset button.

## Open questions for approval
1. Phase A as mocked?  2. Auto-open the panel near the dummy, or only via a button?  3. PC keys `F9`/`F10` OK?
