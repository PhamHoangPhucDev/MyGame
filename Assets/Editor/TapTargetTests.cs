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
            return "PASS";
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
