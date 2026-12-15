using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Checks for tap-to-select, tap-to-walk and the context R button.
    /// Run: GameplayPrototype.TapTargetTests.Run() through eval.</summary>
    public static class TapTargetTests
    {
        public static string Run()
        {
            GridOpenFieldPath();
            GridWallDetour();
            GoalInsideTargetCollider();
            StartCellAlwaysOpen();
            CellRoundTrip();
            TapThresholds();
            DragIsNotTap();
            PickNearestSeekable();
            DropRules();
            DestroyedTargetClears();
            TapOverUiIgnored();
            ModeAttackByDefault();
            ModeUseWhenSelectedFar();
            ModeUseInRange();
            ModeUseForConfirmAndFarm();
            ActionIconTalk();
            ModeUseForExternal();
            HidingControlsReleasesR();
            TapOverUiAtRelease();
            return "PASS";
        }

        // ------------------------------------------------------------------ Task 3: R button mode

        static void ModeAttackByDefault()
            => Check(SkillHotbarUI.ModeFor(false, false, false, false) == SkillHotbarUI.RMode.Attack, "nothing selected: attack");

        static void ModeUseWhenSelectedFar()
            => Check(SkillHotbarUI.ModeFor(false, false, true, false) == SkillHotbarUI.RMode.Use, "selected but far: R means go and use");

        static void ModeUseInRange()
            => Check(SkillHotbarUI.ModeFor(false, false, true, true) == SkillHotbarUI.RMode.Use, "selected and in reach: use");

        static void ModeUseForConfirmAndFarm()
        {
            Check(SkillHotbarUI.ModeFor(true, false, false, false) == SkillHotbarUI.RMode.Use, "pending spend confirm: use");
            Check(SkillHotbarUI.ModeFor(false, true, false, false) == SkillHotbarUI.RMode.Use, "farm mode: use");
        }

        static void HidingControlsReleasesR()
        {
            var go = new GameObject("BarTest");
            try
            {
                var bar = go.AddComponent<SkillHotbarUI>();
                typeof(SkillHotbarUI).GetField("_rHeld", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(bar, true);
                MobileTouch.SetInteractHeld(true);
                bar.SetSkillsVisible(false);
                Check(!MobileTouch.InteractHeld, "hiding the controls mid-press releases the R hold");
                Check(!(bool)typeof(SkillHotbarUI).GetField("_rHeld", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(bar), "R not held after hide");
            }
            finally { MobileTouch.SetInteractHeld(false); MobileTouch.ConsumeInteract(); Object.DestroyImmediate(go); }
        }

        static void TapOverUiAtRelease()
        {
            Check(!TapTarget.TapOverUi(false, false), "ground both ends: not UI");
            Check(TapTarget.TapOverUi(true, false), "UI at press: UI");
            Check(TapTarget.TapOverUi(false, true), "UI found only at release (press frame not yet raycast): UI");
        }

        static void ModeUseForExternal()
        {
            Check(SkillHotbarUI.ModeFor(false, false, false, false, true) == SkillHotbarUI.RMode.Use, "a chest offering use: use");
            TapTarget.OfferUse("@IC_Door");
            Check(TapTarget.Offered == "@IC_Door", "offer is readable the same frame");
        }

        static void ActionIconTalk()
        {
            var t = Make("Lark", Vector2.zero);
            try { Check(SkillHotbarUI.ActionIcon(t) == "UI_Icon_Talk", "a plain NPC talks, got " + SkillHotbarUI.ActionIcon(t)); }
            finally { Object.DestroyImmediate(t.gameObject); }
        }

        // ------------------------------------------------------------------ Task 2: tap target

        static void TapThresholds()
        {
            Check(TapTarget.IsTap(0.2f, 5f), "short still press is a tap");
            Check(!TapTarget.IsTap(0.5f, 5f), "long press is not a tap");
        }

        static void DragIsNotTap() => Check(!TapTarget.IsTap(0.2f, 40f), "a drag is not a tap");

        static WorldInteractable Make(string name, Vector2 at, bool seekable = true)
        {
            var go = new GameObject(name);
            go.transform.position = at;
            var wi = go.AddComponent<WorldInteractable>();
            wi.DisplayName = name;
            wi.Seekable = seekable;
            return wi;
        }

        static void PickNearestSeekable()
        {
            var near = Make("near", new Vector2(0.3f, 0f));
            var far = Make("far", new Vector2(0.6f, 0f));
            var hidden = Make("hidden", new Vector2(0.1f, 0f), false);
            var away = Make("away", new Vector2(5f, 0f));
            try
            {
                var all = new List<WorldInteractable> { far, hidden, near, away };
                Check(TapTarget.PickAt(Vector2.zero, all) == near, "nearest seekable wins");
                Check(TapTarget.PickAt(new Vector2(3f, 0f), all) == null, "nothing within 0.9");
            }
            finally
            {
                Object.DestroyImmediate(near.gameObject);
                Object.DestroyImmediate(far.gameObject);
                Object.DestroyImmediate(hidden.gameObject);
                Object.DestroyImmediate(away.gameObject);
            }
        }

        static void DropRules()
        {
            Check(TapTarget.ShouldDrop(false, false, 0f, 1.15f, false), "gone target drops");
            Check(TapTarget.ShouldDrop(true, true, 2.4f, 1.15f, false), "walked away past 2x radius drops");
            Check(!TapTarget.ShouldDrop(true, true, 2.2f, 1.15f, false), "inside 2x radius keeps");
            Check(!TapTarget.ShouldDrop(true, false, 5f, 1.15f, true), "stick takes over the walk: selection stays");
            Check(!TapTarget.ShouldDrop(true, false, 5f, 1.15f, false), "still walking keeps");
        }

        static void DestroyedTargetClears()
        {
            var t = Make("doomed", Vector2.zero);
            TapTarget.Select(t);
            Check(TapTarget.Selected == t, "selected");
            Object.DestroyImmediate(t.gameObject);
            TapTarget.Validate();
            Check(TapTarget.Selected == null, "destroyed target cleared");
        }

        static void TapOverUiIgnored()
        {
            var t = Make("keep", Vector2.zero);
            try
            {
                TapTarget.Select(t);
                Check(!TapTarget.AcceptTap(true, 0.1f, 2f), "tap over UI is ignored");
                Check(TapTarget.Selected == t, "selection unchanged by a UI tap");
                Check(TapTarget.AcceptTap(false, 0.1f, 2f), "world tap is accepted");
            }
            finally
            {
                TapTarget.Clear();
                Object.DestroyImmediate(t.gameObject);
            }
        }

        // ------------------------------------------------------------------ Task 1: local walk grid

        static List<Vector2Int> PathOn(LocalWalkGrid g, Vector2 from, Vector2 to)
        {
            Check(g.WorldToCell(from, out var a), "from inside grid");
            Check(g.WorldToCell(to, out var z), "to inside grid");
            return AutoWalk.FindPath(g.blocked, g.nx, g.ny, a, z);
        }

        static void GridOpenFieldPath()
        {
            var from = new Vector2(0f, 0f);
            var to = new Vector2(4f, 2f);
            var g = LocalWalkGrid.Build(from, to, _ => false);
            var p = PathOn(g, from, to);
            Check(p != null && p.Count > 1, "open field has a path");
            g.WorldToCell(from, out var a);
            g.WorldToCell(to, out var z);
            Check(p[0] == a, "path starts at the hero cell");
            Check(p[p.Count - 1] == z, "path ends at the goal cell");
        }

        static void GridWallDetour()
        {
            var from = new Vector2(0f, 0f);
            var to = new Vector2(3f, 0f);
            System.Func<Vector2, bool> wall = w => w.x >= 1f && w.x <= 1.5f && w.y >= -2f && w.y <= 2f;
            var g = LocalWalkGrid.Build(from, to, wall);
            var p = PathOn(g, from, to);
            Check(p != null, "wall has a way round");
            bool detour = false;
            foreach (var c in p)
            {
                Check(!g.blocked[c.y * g.nx + c.x], "path steps on the wall at " + c);
                if (Mathf.Abs(g.CellToWorld(c).y) > 2f) detour = true;
            }
            Check(detour, "path goes round the wall end");
        }

        static void GoalInsideTargetCollider()
        {
            var from = new Vector2(0f, 0f);
            var to = new Vector2(3f, 0f);
            System.Func<Vector2, bool> npc = w => Vector2.Distance(w, to) < 0.6f;
            var g = LocalWalkGrid.Build(from, to, npc);
            var p = PathOn(g, from, to);
            Check(p != null && p.Count > 1, "blocked goal still gets a path");
            var end = g.CellToWorld(p[p.Count - 1]);
            Check(!g.blocked[p[p.Count - 1].y * g.nx + p[p.Count - 1].x], "path ends on an open cell");
            Check(Vector2.Distance(end, to) < 1.2f, "path ends next to the goal, at " + end);
        }

        static void StartCellAlwaysOpen()
        {
            var from = new Vector2(0.2f, 0.3f);
            var g = LocalWalkGrid.Build(from, new Vector2(2f, 0f), _ => true);
            Check(g.WorldToCell(from, out var a), "hero inside grid");
            Check(!g.blocked[a.y * g.nx + a.x], "hero cell stays open");
        }

        static void CellRoundTrip()
        {
            var g = LocalWalkGrid.Build(new Vector2(-3f, 1f), new Vector2(5f, 4f), _ => false);
            var pts = new[] { new Vector2(-3f, 1f), new Vector2(0.37f, 2.91f), new Vector2(5f, 4f) };
            foreach (var p in pts)
            {
                Check(g.WorldToCell(p, out var c), "inside " + p);
                Check(Vector2.Distance(g.CellToWorld(c), p) <= g.cell * 0.71f, "round trip " + p);
            }
        }

        static void Check(bool ok, string what)
        {
            if (!ok) throw new System.Exception("TapTargetTests FAIL: " + what);
        }
    }
}
