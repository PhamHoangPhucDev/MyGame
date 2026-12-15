using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Tests for the NPC head icon on R and the tap arrow on monsters. Run: HeadArrowTests.Run().</summary>
    public static class HeadArrowTests
    {
        public static string Run()
        {
            PreferChosenOnlyInRadius();
            PickEnemyBySprite();
            SelectionsAreExclusive();
            DeadEnemyClears();
            TapPrefersCloser();
            EnemyTapAllowedOutsideWorld();
            PressRules();
            HeadRectTopCentre();
            CharacterNames();
            CropMakesSprite();
            ApproachSurvivesHitsAndChases();
            NameLiftsWhileSelected();
            MonsterGetsHpBarNotArrow();
            LabelSitsOnVisibleTop();
            ReviewFixes();
            return "PASS";
        }

        static void Check(bool ok, string what)
        {
            if (!ok) throw new System.Exception("HeadArrowTests FAIL: " + what);
        }

        static Sprite Square(int px, string name)
        {
            var tex = new Texture2D(px, px) { name = name, filterMode = FilterMode.Point };
            return Sprite.Create(tex, new Rect(0, 0, px, px), new Vector2(0.5f, 0f), 16f);
        }

        static GameObject MakeEnemy(Vector2 pos)
        {
            var go = new GameObject("TestEnemy");
            go.transform.position = pos;
            go.AddComponent<SpriteRenderer>().sprite = Square(16, "TestEnemy");
            go.AddComponent<EnemyController>();
            return go;
        }

        static void PickEnemyBySprite()
        {
            var a = MakeEnemy(new Vector2(0f, 0f));
            var b = MakeEnemy(new Vector2(3f, 0f));
            try
            {
                var all = new List<EnemyController> { a.GetComponent<EnemyController>(), b.GetComponent<EnemyController>() };
                var hit = TapTarget.PickEnemy(new Vector2(0.1f, 0.3f), all, out float d);
                Check(hit == all[0].GetComponent<Health>() && d < 0.5f, "tap on the first enemy's body picks it");
                Check(TapTarget.PickEnemy(new Vector2(10f, 10f), all, out _) == null, "tap far away picks nothing");
            }
            finally { Object.DestroyImmediate(a); Object.DestroyImmediate(b); }
        }

        static void SelectionsAreExclusive()
        {
            var npcGo = new GameObject("TestNpc");
            var enemy = MakeEnemy(new Vector2(5f, 0f));
            try
            {
                var npc = npcGo.AddComponent<WorldInteractable>();
                var h = enemy.GetComponent<Health>();
                TapTarget.Select(npc);
                TapTarget.SelectEnemy(h);
                Check(TapTarget.Selected == null && TapTarget.SelectedEnemy == h, "picking a monster drops the NPC");
                TapTarget.Select(npc);
                Check(TapTarget.SelectedEnemy == null, "picking an NPC drops the monster");
                TapTarget.SelectEnemy(h);
                TapTarget.Clear();
                Check(TapTarget.Selected == null && TapTarget.SelectedEnemy == null, "clear drops both");
            }
            finally { TapTarget.Clear(); Object.DestroyImmediate(npcGo); Object.DestroyImmediate(enemy); }
        }

        static void DeadEnemyClears()
        {
            var enemy = MakeEnemy(Vector2.zero);
            TapTarget.SelectEnemy(enemy.GetComponent<Health>());
            Object.DestroyImmediate(enemy);
            TapTarget.Validate();
            Check(TapTarget.SelectedEnemy == null && ReferenceEquals(TapTarget.SelectedEnemy, null), "destroyed monster clears the selection");
        }

        static void TapPrefersCloser()
        {
            Check(TapTarget.EnemyWins(1f, 0.5f), "monster closer: monster");
            Check(!TapTarget.EnemyWins(0.4f, 0.5f), "NPC closer: NPC");
            Check(TapTarget.EnemyWins(float.MaxValue, 0.5f), "no NPC: monster");
        }

        static void EnemyTapAllowedOutsideWorld()
        {
            Check(!TapTarget.EnemyInputOff(false, false, false, false), "plain play: monster taps on");
            Check(TapTarget.EnemyInputOff(true, false, false, false), "build mode: off");
            Check(TapTarget.EnemyInputOff(false, false, false, true), "paused: off");
        }

        static void PressRules()
        {
            Check(SkillHotbarUI.PressFor(true, true, false, false, false) == SkillHotbarUI.RPress.Approach, "NPC far: walk there");
            Check(SkillHotbarUI.PressFor(true, true, true, false, false) == SkillHotbarUI.RPress.Interact, "NPC in reach: talk");
            Check(SkillHotbarUI.PressFor(true, false, false, false, false) == SkillHotbarUI.RPress.Interact, "confirm/farm/offer: use");
            Check(SkillHotbarUI.PressFor(false, false, false, true, false) == SkillHotbarUI.RPress.Approach, "monster far: walk there");
            Check(SkillHotbarUI.PressFor(false, false, false, true, true) == SkillHotbarUI.RPress.Attack, "monster in reach: attack");
            Check(SkillHotbarUI.PressFor(false, false, false, false, false) == SkillHotbarUI.RPress.Attack, "nothing: attack");
        }

        static void HeadRectTopCentre()
            => Check(NpcHead.HeadRect(new Rect(32, 0, 32, 32)) == new Rect(41, 10, 14, 12), "head sits under the empty top rows of the 32px frame");

        static void CharacterNames()
        {
            Check(NpcHead.IsCharacter("OV_Npc_Bram"), "NPC texture counts");
            Check(!NpcHead.IsCharacter("OV_Sign_Smithy"), "sign does not");
        }

        static void CropMakesSprite()
        {
            var go = new GameObject("TestNpc");
            try
            {
                var t = go.AddComponent<WorldInteractable>();
                t.DisplayName = "TestNpcHead";
                var body = new GameObject("Body");
                body.transform.SetParent(go.transform, false);
                body.AddComponent<SpriteRenderer>().sprite = Square(32, "OV_Npc_Test");
                var head = NpcHead.For(t);
                Check(head != null && head.rect == new Rect(9, 10, 14, 12), "cropped face from the NPC sprite");
                Check(ReferenceEquals(NpcHead.For(t), head), "face is cached");
            }
            finally { Object.DestroyImmediate(go); }
        }

        static void ApproachSurvivesHitsAndChases()
        {
            Check(AutoWalk.StopsOnHit(true, false), "map walk: a hit stops it");
            Check(!AutoWalk.StopsOnHit(true, true), "walking at a monster: hits do not stop it");
            Check(!AutoWalk.StopsOnHit(false, false), "no hit: keeps walking");
            Check(TapTarget.ChaseAgain(false, 0), "monster stepped back: chase");
            Check(!TapTarget.ChaseAgain(true, 0), "in reach: swing, no chase");
            Check(!TapTarget.ChaseAgain(false, 3), "gave up after 3 chases");
        }

        static void NameLiftsWhileSelected()
        {
            var npcGo = new GameObject("TestNpc");
            var label = new GameObject("Label").transform;
            label.SetParent(npcGo.transform, false);
            label.localPosition = new Vector3(0f, 1.1f, 0f);
            var enemy = MakeEnemy(new Vector2(5f, 0f));
            var ui = enemy.AddComponent<EnemyWorldUI>();
            try
            {
                var npc = npcGo.AddComponent<WorldInteractable>();
                TapTarget.Select(npc);
                Check(Mathf.Approximately(label.localPosition.y, 1.1f + TapTarget.NameLift), "selected NPC: name lifted for the arrow");
                TapTarget.SelectEnemy(enemy.GetComponent<Health>());
                Check(Mathf.Approximately(label.localPosition.y, 1.1f), "NPC dropped: name back in place");
                Check(ui.Marked, "selected monster: its HP bar is marked to show");
                TapTarget.Clear();
                Check(!ui.Marked, "cleared: HP bar back to normal");
            }
            finally { TapTarget.Clear(); Object.DestroyImmediate(npcGo); Object.DestroyImmediate(enemy); }
        }

        static void MonsterGetsHpBarNotArrow()
        {
            Check(TapTarget.ArrowShown(true, false), "NPC: arrow");
            Check(!TapTarget.ArrowShown(false, true), "monster: no arrow");
            Check(EnemyWorldUI.HpBarShown(false, false, true, false), "marked monster: HP bar shows");
            Check(!EnemyWorldUI.HpBarShown(false, false, false, false), "unmarked, not hit: hidden");
            Check(EnemyWorldUI.HpBarShown(false, false, false, true), "just hit: shows");
            Check(!EnemyWorldUI.HpBarShown(true, false, true, true), "screen boss keeps its top HUD bar instead");
        }

        static void LabelSitsOnVisibleTop()
        {
            // 32x32 frame, art only in the bottom 20 rows, pivot at the feet: visible top = 20/16 u.
            var tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            var px = new Color32[32 * 32];
            for (int y = 0; y < 20; y++) for (int x = 8; x < 24; x++) px[y * 32 + x] = new Color32(200, 50, 50, 255);
            tex.SetPixels32(px); tex.Apply(false, true); // not readable, like the monster sheets
            var s = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0f), 16f);
            try
            {
                Check(Mathf.Abs(EnemyWorldUI.VisibleTop(s) - 1.25f) < 0.01f, "visible top from the art, not the frame");
                Check(Mathf.Approximately(EnemyWorldUI.LabelHeight(1.25f, 1f), 1.25f + EnemyWorldUI.LabelPad), "label just above the head");
                Check(Mathf.Approximately(EnemyWorldUI.LabelHeight(0.1f, 1f), 0.75f), "tiny mob keeps the old floor");
            }
            finally { Object.DestroyImmediate(s); Object.DestroyImmediate(tex); }
        }

        static void ReviewFixes()
        {
            Check(TapTarget.ShouldDrop(true, false, TapTarget.FarDrop + 1f, 1f, true), "walked far off: old selection drops");
            Check(!TapTarget.ShouldDrop(true, false, 5f, 1f, true), "nearby, never reached: selection stays");
            Check(TapTarget.EnemyTooFar(TapTarget.FarDrop + 1f) && !TapTarget.EnemyTooFar(3f), "far monster selection drops");
            Check(SkillHotbarUI.PressFor(true, true, false, false, false, true) == SkillHotbarUI.RPress.Interact, "chest at hand beats a far NPC");
            Check(SkillHotbarUI.PressFor(true, true, false, false, false, false) == SkillHotbarUI.RPress.Approach, "far NPC alone: walk to it");
            Check(TapTarget.CutWalkShort(true, true, true, true), "monster came into reach mid-walk: swing now");
            Check(!TapTarget.CutWalkShort(true, false, true, true) && !TapTarget.CutWalkShort(true, true, true, false), "otherwise keep walking");
        }

        static void PreferChosenOnlyInRadius()
        {
            Check(CombatTargeting.PreferChosen(true, 1.0f, 1.8f), "alive, in radius: prefer");
            Check(!CombatTargeting.PreferChosen(true, 2.5f, 1.8f), "out of radius: no");
            Check(!CombatTargeting.PreferChosen(false, 0.5f, 1.8f), "dead: no");
        }
    }
}
