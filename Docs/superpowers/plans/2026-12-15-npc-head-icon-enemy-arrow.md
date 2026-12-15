# NPC Head Icon + Monster Tap Arrow Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** R shows the selected NPC's own face when it stands for "talk". Tapping a monster or boss puts the blue arrow on it, and R attacks that monster first.

**Architecture:**
- `TapTarget` gains a second, exclusive selection: `SelectedEnemy` (a `Health`). The existing arrow code paints over whichever selection is set.
- `PlayerCombat` prefers that enemy when the attack aims, if it is within the attack's auto-target radius. The pure rule lives in `CombatTargeting`.
- A new static `NpcHead` builds the face sprite. It uses an approved portrait from Resources when one exists. Otherwise it crops the top of the NPC's own sprite with `Sprite.Create` on a sub-rect (the texture does not need to be readable).
- `SkillHotbarUI.TickRButton` uses that sprite in place of `UI_Icon_Talk`.

**Tech Stack:** Unity 6000.3, C#, uGUI, Input System, Physics2D. Single Assembly-CSharp (no asmdefs). Editor tests are static `Run()` classes run through eval.

**Spec:** `Docs/superpowers/specs/2026-12-15-npc-head-icon-enemy-arrow-design.md`

## Global Constraints
- Landscape 16:9. Minimal diffs. Keep `.meta`/GUIDs. No package changes. Do not redraw NPC or monster sprites, and do not change the R frame.
- Monsters: the hero does **not** walk to them. R keeps its attack icon. Only one arrow shows at a time.
- Drop the monster selection when it dies or is destroyed or disabled, on an empty-ground tap, when another target is picked, or on a zone change.
- The preferred monster is used only within the attack's auto-target radius. Outside it, aiming falls back to the nearest enemy and the selection is kept.
- Canva portraits: pixel-snapped, transparent background, PPU 16, Point filter. Each one is approved by the user before it enters `Assets/Resources/UI/Interact/Heads/Head_<DisplayName>.png`.
- Talk targets with no character sprite keep `UI_Icon_Talk`.

## Review Focus
1. One tap lands on an NPC and a monster at once: the closer sprite centre wins, and only one arrow shows. Test: `TapPrefersCloser` in Task 2.
2. A selected monster dies mid-fight: the arrow disappears the same frame and R aims normally. Test: `DeadEnemyClears` in Task 2.
3. In campaign levels (`WorldZone.None`), tapping a boss must still select it. NPC picking stays off there. Test: `EnemyTapAllowedOutsideWorld` in Task 2.
4. The preferred monster moves out of the auto-target radius: attacks hit the nearest enemy, and the arrow stays. Test: `PreferChosenOnlyInRadius` in Task 1.
5. An NPC sprite with transparent padding gives a blank or mis-cropped face. Checked by eye on six Play Mode shots in Task 4; no unit test.

---

### Task 1: Combat prefers the chosen monster

**Files:**
- Modify: `Assets/Scripts/Combat/CombatTargeting.cs` (new pure rule)
- Modify: `Assets/Scripts/Combat/PlayerCombat.cs` (`AimSlash`, line ~595)
- Modify: `Assets/Scripts/Combat/PlayerCombat.R2C.cs` (`FireKitArrow`, line ~9)
- Create: `Assets/Editor/HeadArrowTests.cs` (+ `.meta`, `public static string Run()` returning `"PASS"`)

**Interfaces:**
- Produces: `public static bool CombatTargeting.PreferChosen(bool chosenAlive, float chosenDist, float radius)`
- Consumes (from Task 2; write a temporary `public static Health SelectedEnemy => null;` in `TapTarget` if Task 2 is not done yet): `TapTarget.SelectedEnemy`

- [ ] **Step 1: Write the failing test** `PreferChosenOnlyInRadius`:
  ```csharp
  Check(CombatTargeting.PreferChosen(true, 1.0f, 1.8f), "alive, in radius: prefer");
  Check(!CombatTargeting.PreferChosen(true, 2.5f, 1.8f), "out of radius: no");
  Check(!CombatTargeting.PreferChosen(false, 0.5f, 1.8f), "dead: no");
  ```
- [ ] **Step 2: Run.** Add `+ " | " + GameplayPrototype.HeadArrowTests.Run()` to `expr.cs`, then run `run.sh` and the eval. Expected: CS0117 `PreferChosen` missing.
- [ ] **Step 3: Implement.**
  - `PreferChosen` returns `chosenAlive && chosenDist <= radius`.
  - Add a private `void ApplyChosen()` to `PlayerCombat`. It reads `TapTarget.SelectedEnemy`, measures its distance with the same `min(body, feet)` rule as `LockedOrNearest` (use `BodyPoint` if it is accessible, otherwise the feet), and sets `_stickyTarget` to the enemy when `PreferChosen` holds.
  - Call `ApplyChosen()` first in both `AimSlash()` and `FireKitArrow()`.
- [ ] **Step 4: Run.** Expected: `PASS | PASS | PASS`.
- [ ] **Step 5: Commit** "R attacks the tapped monster first while it is in reach."

### Task 2: Tap a monster or boss to select it

**Files:**
- Modify: `Assets/Scripts/World/TapTarget.cs`
- Modify: `Assets/Editor/HeadArrowTests.cs`

**Interfaces:**
- Produces:
  - `public static Health SelectedEnemy { get; }`
  - `public static void SelectEnemy(Health h)`
  - `public static Health PickEnemy(Vector2 world, IList<EnemyController> all, out float dist)`
  - `public static bool EnemyInputOff(bool buildOpen, bool farm, bool typing, bool paused)`
- Consumes: the existing `Select`, `Clear`, `Validate`, `TryBounds`, `PaintArrow` and `OnTap`.

- [ ] **Step 1: Write the failing tests.** Build test enemies from `new GameObject` + `EnemyController` + `Health` + `SpriteRenderer`, using a 16×16 `Sprite.Create` texture at PPU 16. Destroy them in `finally`.
  - `PickEnemyBySprite`: two enemies at (0,0) and (3,0).
    - `PickEnemy((0.1f,0.3f))` returns the first, with dist < 0.5.
    - `PickEnemy((10,10))` returns null.
  - `SelectionsAreExclusive`:
    - `Select(npc)` then `SelectEnemy(h)`: `Selected == null` and `SelectedEnemy == h`.
    - `Select(npc)` again: `SelectedEnemy == null`.
    - `Clear()`: both null.
  - `DeadEnemyClears`: `SelectEnemy(h)`, `Object.DestroyImmediate(h.gameObject)`, then `Validate()` leaves `SelectedEnemy == null`. Dead-by-HP uses the same branch (`IsDead`).
  - `TapPrefersCloser`: test the pure helper `public static bool EnemyWins(float npcDist, float enemyDist)`.
    - `EnemyWins(1f, 0.5f)` is true.
    - `EnemyWins(0.4f, 0.5f)` is false.
    - `EnemyWins(float.MaxValue, 0.5f)` is true.
  - `EnemyTapAllowedOutsideWorld`:
    - `!EnemyInputOff(false, false, false, false)`
    - `EnemyInputOff(true, false, false, false)`
    - `EnemyInputOff(false, false, false, true)`
- [ ] **Step 2: Run.** Expected: CS0117 for the missing members.
- [ ] **Step 3: Implement.**
  - `SelectEnemy` stops any NPC walk and clears `_selected`. `Select` clears `_enemy`. `Clear` clears both.
  - `Validate` also drops `_enemy` when it is destroyed, inactive, or `IsDead`.
  - `ResetStatics` resets `_enemy`, plus the deferred `_offerFrame = -10; _offerIcon = null`.
  - `TryBounds` takes `Component`.
  - `ReadTap` gating:
    - When `WorldNavigator` is null or `None`, only enemy taps are allowed.
    - `paused` means `Time.timeScale == 0`.
    - Build mode, farm and chat typing still block all taps.
  - `OnTap`:
    - Compute both picks. The NPC distance is the sprite-centre squared distance from `PickBySprite`, or `PickAt`'s distance; use `float.MaxValue` when there is none or NPC picking is off.
    - The enemy pick comes from `FindObjectsByType<EnemyController>`. Read it once per tap, not per frame.
    - If `EnemyWins`, call `SelectEnemy(enemy.GetComponent<Health>() ?? enemy.GetComponentInParent<Health>())`. If nothing is picked, call `Clear()`.
  - `PaintArrow` paints over `(Component)_selected ?? _enemy`.
  - The enemy arrow does not touch `TickWalk`.
- [ ] **Step 4: Run.** Expected: `PASS | PASS | PASS`.
- [ ] **Step 5: Commit** "Tap a monster or boss to mark it with the arrow."

### Task 2b: Tap only selects; R walks to the target, then acts once

**Files:** Modify `Assets/Scripts/World/TapTarget.cs`, `Assets/Scripts/UI/SkillHotbarUI.cs`, `Assets/Scripts/Combat/PlayerCombat.cs` (expose reach), `Assets/Editor/TapTargetTests.cs`, `Assets/Editor/HeadArrowTests.cs`.

**Interfaces:**
- Produces: `public enum SkillHotbarUI.RPress { Attack, Interact, Approach }`; `public static RPress SkillHotbarUI.PressFor(bool useMode, bool npcSelected, bool npcInReach, bool enemySelected, bool enemyInReach)`; `public static bool TapTarget.Approach()` (walk to the current selection; true when a walk started); `public float PlayerCombat.AimReach` (= AutoTargetRadius); `public static bool TapTarget.EnemyInReach`.
- Changes: `ModeFor` returns Use whenever an NPC is selected (in reach or not); `OnTap` selects only (no `GoLocal`).

- [ ] **Step 1: Failing tests.** `PressRules` (HeadArrowTests): `PressFor(true,true,false,false,false)==Approach`; `PressFor(true,true,true,false,false)==Interact`; `PressFor(true,false,false,false,false)==Interact` (confirm/farm/offer); `PressFor(false,false,false,true,false)==Approach`; `PressFor(false,false,false,true,true)==Attack`; `PressFor(false,false,false,false,false)==Attack`. Update `TapTargetTests.ModeAttackUntilInRange` → `ModeUseWhenSelectedFar`: `ModeFor(false,false,true,false)==Use`.
- [ ] **Step 2: Run.** Expected: CS0117 `PressFor` / `RPress`.
- [ ] **Step 3: Implement.** `RDown` switches on `PressFor`: Interact → existing hold path; Approach → `TapTarget.Approach()`; Attack → sword. `Approach` uses `GoLocal(npc, Radius*0.8, its colliders)` or `GoLocal(enemy, AimReach*0.8, its colliders)` and sets `_actOnArrive`. On arrival (`TickWalk`): NPC → `MobileTouch.SetInteractHeld(true); SetInteractHeld(false);` (one press, consumed by WorldNavigator); enemy → `combat.TryCast(SkillId.Sword)` once. A joystick take-over cancels the walk and the pending act but keeps the selection. `RIcon` shows `ActionIcon(Selected)` whenever an NPC is selected.
- [ ] **Step 4: Run.** Expected: all PASS.
- [ ] **Step 5: Commit** "Tap only selects; R walks to the target and acts on arrival."

### Task 3: NPC face on the R button

**Files:**
- Create: `Assets/Scripts/UI/NpcHead.cs` (+ `.meta`)
- Modify: `Assets/Scripts/UI/SkillHotbarUI.cs` (`TickRButton`)
- Modify: `Assets/Editor/HeadArrowTests.cs`

**Interfaces:**
- Produces:
  - `public static Rect NpcHead.HeadRect(Rect sprite)`: width `round(w*0.5)` centred, height `round(h*0.45)` from the top. Tuning in Task 4 may change these two constants together with the test.
  - `public static bool NpcHead.IsCharacter(string textureName)`: true when the name contains "Npc", case-insensitive.
  - `public static Sprite NpcHead.For(WorldInteractable t)`: cached by `DisplayName`. Resources `UI/Interact/Heads/Head_<DisplayName>` wins. Otherwise crop the first enabled child `SpriteRenderer` whose texture `IsCharacter`. Otherwise return null.
- Consumes: `SkillHotbarUI.ActionIcon`, `TapTarget.Selected`, `TapTarget.InReach`.

- [ ] **Step 1: Write the failing tests.**
  - `HeadRectTopCentre`: `HeadRect(new Rect(32,0,32,32)) == new Rect(40,18,16,14)`.
  - `CharacterNames`: `IsCharacter("OV_Npc_Bram")` is true, `IsCharacter("OV_Sign_Smithy")` is false.
  - `CropMakesSprite`:
    - Set up a WorldInteractable named "TestNpc" with a child SpriteRenderer. Its sprite comes from a 32×32 texture named "OV_Npc_Test".
    - `For(t)` is not null and `For(t).rect == new Rect(8,18,16,14)`.
    - A second call returns the same instance.
- [ ] **Step 2: Run.** Expected: CS0103 `NpcHead` missing.
- [ ] **Step 3: Implement** `NpcHead`, using `Sprite.Create(tex, HeadRect(sprite.rect), new Vector2(0.5f,0.5f), sprite.pixelsPerUnit)`.
  - In `TickRButton`, compute the key: when `icon == "UI_Icon_Talk"` and `TapTarget.InReach`, the key is `"head:" + DisplayName`.
  - When the key changes, set the AttackSlot icon to `NpcHead.For(sel)` (fall back to `UiKit.Get(icon)`) with `preserveAspect = true`.
  - Restore `preserveAspect = false` on any other icon, and when returning to attack.
- [ ] **Step 4: Run.** Expected: `PASS | PASS | PASS`.
- [ ] **Step 5: Commit** "R shows the selected NPC's own face for talk."

### Task 4: Canva portraits and Play check

**Files:**
- Create: `Assets/Resources/UI/Interact/Heads/Head_{Bram,Lark,Mira,Nell,Warden,Map}.png` (+ `.meta` copied from `IC_TargetArrow.png.meta` with a new GUID). Only approved ones.
- Create: `Docs/UI/tools/PixelSnapPortrait.ps1` (downscale to 24×24 nearest, quantize to the NPC sprite palette, alpha threshold 128)
- Create: `Docs/WorldArt/Village/shots/head_<Name>.png`, `enemy_arrow.png`

- [ ] **Step 1:** Back up PlayerPrefs through eval. Enter Play and go to the village Hub. For each of the 6 NPCs: select it, teleport the hero into reach, and capture the R button. Tune the `HeadRect` constants until each face is centred; if they change, update `HeadRectTopCentre`.
- [ ] **Step 2:** Use the `egead-canva-game-art` skill to make the 6 portraits from each `OV_Npc_*.png` as reference. Snap each with `PixelSnapPortrait.ps1` and show it to the user. **Stop for approval.** Copy in only the approved ones.
- [ ] **Step 3:** Recompile and run the tests. Expected: `PASS | PASS | PASS`. In Play:
  - An approved portrait shows on R.
  - A non-approved NPC shows the cropped face.
  - The notice board shows the talk icon.
- [ ] **Step 4:** Training zone. Tap a monster:
  - The arrow appears and the hero does not move.
  - Press R in reach: `combat.StickyTarget == SelectedEnemy`.
  - Kill it: the arrow is gone.
  - Capture `enemy_arrow.png`.
  - Console must show 0 game errors. Stop Play, then restore the `gw.*` keys.
- [ ] **Step 5: Commit** "NPC portraits (approved) and play shots."
