using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>
    /// A temporary walk grid around the hero and a goal, for tap-to-walk where no map grid exists (village, home).
    /// Cells are blocked by a predicate on their centre; the hero's own cell is always open.
    /// </summary>
    public struct LocalWalkGrid
    {
        public Vector2 origin;
        public float cell;
        public int nx, ny;
        public bool[] blocked;

        public bool WorldToCell(Vector2 w, out Vector2Int c)
        {
            int x = Mathf.FloorToInt((w.x - origin.x) / cell);
            int y = Mathf.FloorToInt((w.y - origin.y) / cell);
            c = new Vector2Int(x, y);
            return x >= 0 && y >= 0 && x < nx && y < ny;
        }

        public Vector2 CellToWorld(Vector2Int c) => origin + new Vector2((c.x + 0.5f) * cell, (c.y + 0.5f) * cell);

        public static LocalWalkGrid Build(Vector2 from, Vector2 to, System.Func<Vector2, bool> isBlocked, float cell = 0.5f, float margin = 3f)
        {
            var min = Vector2.Min(from, to) - Vector2.one * margin;
            var max = Vector2.Max(from, to) + Vector2.one * margin;
            var g = new LocalWalkGrid
            {
                origin = min,
                cell = cell,
                nx = Mathf.Max(1, Mathf.CeilToInt((max.x - min.x) / cell)),
                ny = Mathf.Max(1, Mathf.CeilToInt((max.y - min.y) / cell)),
            };
            g.blocked = new bool[g.nx * g.ny];
            for (int y = 0; y < g.ny; y++)
                for (int x = 0; x < g.nx; x++)
                    g.blocked[y * g.nx + x] = isBlocked != null && isBlocked(g.CellToWorld(new Vector2Int(x, y)));
            if (g.WorldToCell(from, out var start)) g.blocked[start.y * g.nx + start.x] = false;
            return g;
        }

        static readonly Collider2D[] Hits = new Collider2D[16];

        /// <summary>A cell is blocked by any solid (non-trigger) collider except the hero's and the ignored ones.</summary>
        public static System.Func<Vector2, bool> PhysicsBlocker(Collider2D[] ignore, float cell)
        {
            var size = Vector2.one * cell * 0.8f;
            var filter = new ContactFilter2D { useTriggers = false };
            return w =>
            {
                int n = Physics2D.OverlapBox(w, size, 0f, filter, Hits);
                for (int i = 0; i < n; i++)
                {
                    var c = Hits[i];
                    if (c == null || c.isTrigger || c.CompareTag("Player")) continue;
                    if (ignore != null && System.Array.IndexOf(ignore, c) >= 0) continue;
                    return true;
                }
                return false;
            };
        }
    }
}
