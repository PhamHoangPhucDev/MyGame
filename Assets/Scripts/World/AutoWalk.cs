using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameplayPrototype
{
    /// <summary>Walks the hero to a point on the live outdoor map along an A* path over the minimap cells
    /// (1 cell = 1 world unit). The player's own input, a hit, death or a map change stops it.</summary>
    public class AutoWalk : MonoBehaviour
    {
        const float StepReach = 0.3f, GoalReach = 1.5f, StuckTime = 2f, StuckMove = 0.2f, YieldDiff = 0.2f;

        static AutoWalk _one;
        readonly List<Vector2> _points = new List<Vector2>();
        int _next;
        Vector2 _goal, _lastDir, _stuckFrom;
        float _stuckAt;
        string _mapId;
        PlayerMovement _move;
        Health _health;
        bool _hit;
        float _reach = GoalReach;
        bool _local, _keepOnHit;

        /// <summary>Map travel stops when the hero is hit; a walk at a monster (R approach) keeps going.</summary>
        public static bool StopsOnHit(bool hit, bool keepOnHit) => hit && !keepOnHit;
        WorldZone _zone;

        public static bool Active => _one != null && _one.enabled;
        public static string LastStop { get; private set; } = "";

        // ------------------------------------------------------------------ path

        static readonly Vector2Int[] Dirs =
        {
            new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1),
            new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1),
        };

        /// <summary>8-way A* with no corner cutting. A blocked target is swapped for the nearest open cell.
        /// Returns the cells from start to end inclusive, or null when there is no path.</summary>
        public static List<Vector2Int> FindPath(bool[] blocked, int nx, int ny, Vector2Int from, Vector2Int to)
        {
            bool In(Vector2Int c) => c.x >= 0 && c.y >= 0 && c.x < nx && c.y < ny;
            bool Open(Vector2Int c) => In(c) && !blocked[c.y * nx + c.x];
            if (!In(from) || !In(to)) return null;
            if (!Open(to) && !Nearest(blocked, nx, ny, to, out to)) return null;

            int n = nx * ny;
            var g = new float[n];
            var came = new int[n];
            var closed = new bool[n];
            for (int i = 0; i < n; i++) { g[i] = float.MaxValue; came[i] = -1; }
            int start = from.y * nx + from.x, goal = to.y * nx + to.x;
            g[start] = 0f;
            var open = new SortedSet<(float f, int id)>();
            open.Add((H(from, to), start));
            while (open.Count > 0)
            {
                var top = open.Min;
                open.Remove(top);
                int cur = top.id;
                if (closed[cur]) continue;
                closed[cur] = true;
                if (cur == goal) break;
                var c = new Vector2Int(cur % nx, cur / nx);
                for (int d = 0; d < 8; d++)
                {
                    var s = c + Dirs[d];
                    if (!Open(s)) continue;
                    bool diag = Dirs[d].x != 0 && Dirs[d].y != 0;
                    if (diag && (!Open(new Vector2Int(s.x, c.y)) || !Open(new Vector2Int(c.x, s.y)))) continue;
                    int si = s.y * nx + s.x;
                    if (closed[si]) continue;
                    float ng = g[cur] + (diag ? 1.41421356f : 1f);
                    if (ng >= g[si]) continue;
                    g[si] = ng;
                    came[si] = cur;
                    open.Add((ng + H(s, to), si));
                }
            }
            if (!closed[goal]) return null;
            var path = new List<Vector2Int>();
            for (int at = goal; at != -1; at = came[at]) path.Add(new Vector2Int(at % nx, at / nx));
            path.Reverse();
            return path;
        }

        static float H(Vector2Int a, Vector2Int b)
        {
            int dx = Mathf.Abs(a.x - b.x), dy = Mathf.Abs(a.y - b.y);
            return Mathf.Max(dx, dy) + 0.41421356f * Mathf.Min(dx, dy);
        }

        static bool Nearest(bool[] blocked, int nx, int ny, Vector2Int from, out Vector2Int hit)
        {
            var seen = new bool[nx * ny];
            var q = new Queue<Vector2Int>();
            q.Enqueue(from);
            seen[from.y * nx + from.x] = true;
            while (q.Count > 0)
            {
                var c = q.Dequeue();
                if (!blocked[c.y * nx + c.x]) { hit = c; return true; }
                for (int d = 0; d < 8; d++)
                {
                    var s = c + Dirs[d];
                    if (s.x < 0 || s.y < 0 || s.x >= nx || s.y >= ny || seen[s.y * nx + s.x]) continue;
                    seen[s.y * nx + s.x] = true;
                    q.Enqueue(s);
                }
            }
            hit = from;
            return false;
        }

        // ------------------------------------------------------------------ walking

        /// <summary>Starts walking to a world point on the live map. False (and a flash) when there is no path.</summary>
        public static bool Go(Vector2 world)
        {
            Stop();
            var hero = GameObject.FindGameObjectWithTag("Player");
            if (hero == null || !CampMap.IsOn) return false;
            if (!CampMap.TryLiveWalkGrid(out var blocked, out int nx, out int ny)) return false;
            if (!CampMap.WorldToCell(hero.transform.position, out int hx, out int hy)) return false;
            CampMap.WorldToCell(world, out int tx, out int ty);
            tx = Mathf.Clamp(tx, 0, nx - 1);
            ty = Mathf.Clamp(ty, 0, ny - 1);
            var path = FindPath(blocked, nx, ny, new Vector2Int(hx, hy), new Vector2Int(tx, ty));
            if (path == null)
            {
                WorldNavigator.Instance?.Flash("KHÔNG CÓ ĐƯỜNG");
                return false;
            }
            var points = new List<Vector2>();
            for (int i = 1; i < path.Count; i++) points.Add(CampMap.CellToWorld(path[i].x, path[i].y));
            Ensure().Begin(hero, points, world, GoalReach, false);
            AreaTrack.PlaceFlag(CampMap.LiveId, world);
            return true;
        }

        /// <summary>
        /// Walks to a world point anywhere (village, home, maps) along A* over a temporary grid built from solid
        /// colliders; stops once within <paramref name="stopRadius"/> of the goal. False (and a flash) with no path.
        /// </summary>
        public static bool GoLocal(Vector2 goal, float stopRadius, Collider2D[] ignore, bool keepOnHit = false)
        {
            Stop();
            var hero = GameObject.FindGameObjectWithTag("Player");
            if (hero == null) return false;
            Vector2 from = hero.transform.position;
            var grid = LocalWalkGrid.Build(from, goal, LocalWalkGrid.PhysicsBlocker(ignore, 0.5f));
            if (!grid.WorldToCell(from, out var a) || !grid.WorldToCell(goal, out var z)) return false;
            var path = FindPath(grid.blocked, grid.nx, grid.ny, a, z);
            if (path == null)
            {
                WorldNavigator.Instance?.Flash("KHÔNG CÓ ĐƯỜNG");
                return false;
            }
            var points = new List<Vector2>();
            for (int i = 1; i < path.Count; i++) points.Add(grid.CellToWorld(path[i]));
            Ensure().Begin(hero, points, goal, Mathf.Max(0.1f, stopRadius), true);
            _one._keepOnHit = keepOnHit;
            return true;
        }

        static AutoWalk Ensure()
        {
            if (_one == null)
            {
                var go = new GameObject("AutoWalk");
                DontDestroyOnLoad(go);
                _one = go.AddComponent<AutoWalk>();
            }
            return _one;
        }

        public static void Stop()
        {
            if (_one != null && _one.enabled) _one.End();
        }

        void Begin(GameObject hero, List<Vector2> points, Vector2 world, float reach, bool local)
        {
            _move = hero.GetComponent<PlayerMovement>();
            _health = hero.GetComponent<Health>();
            _points.Clear();
            _points.AddRange(points);
            _next = 0;
            _goal = world;
            _reach = reach;
            _local = local;
            _keepOnHit = false;
            _zone = WorldNavigator.Instance != null ? WorldNavigator.Instance.Current : WorldZone.None;
            _mapId = CampMap.LiveId;
            _lastDir = Vector2.zero;
            _stuckFrom = hero.transform.position;
            _stuckAt = Time.time;
            _hit = false;
            if (_health != null) { _health.Damaged += OnHit; _health.ShieldHit += OnShield; _health.Dodged += OnDodge; }
            enabled = true;
        }

        void End()
        {
            enabled = false;
            if (_health != null) { _health.Damaged -= OnHit; _health.ShieldHit -= OnShield; _health.Dodged -= OnDodge; }
            if (_move != null) _move.ClearExternalInput();
            _health = null;
            _move = null;
        }

        void OnHit(Health h, int amount, Vector2 point) => _hit = true;
        void OnShield(Health h, int used) => _hit = true;   // a hit the shield soaked is still a hit
        void OnDodge(Health h) => _hit = true;

        void Update()
        {
            string why = _move == null ? "no hero" : StopsOnHit(_hit, _keepOnHit) ? "hit" : MapChanged() ? "map" : _health != null && _health.IsDead ? "dead" : PlayerTookOver() ? "player" : null;
            if (why != null)
            {
                LastStop = why;
                End();
                return;
            }
            Vector2 at = _move.transform.position;
            if (Vector2.Distance(at, _goal) < _reach) { LastStop = "arrived"; End(); return; }
            while (_next < _points.Count && Vector2.Distance(at, _points[_next]) < StepReach) _next++;
            Vector2 aim = _next < _points.Count ? _points[_next] : _goal;
            _lastDir = (aim - at).normalized;
            _move.SetExternalInput(_lastDir);

            if (Vector2.Distance(at, _stuckFrom) >= StuckMove) { _stuckFrom = at; _stuckAt = Time.time; }
            else if (Time.time - _stuckAt > StuckTime) { LastStop = "stuck at " + at; End(); }
        }

        // The outdoor walk needs the same live map; a local walk needs the same zone (village, home, map).
        bool MapChanged()
        {
            if (!_local) return !CampMap.IsOn || CampMap.LiveId != _mapId;
            var nav = WorldNavigator.Instance;
            return nav == null || nav.Current != _zone || (CampMap.IsOn && CampMap.LiveId != _mapId);
        }

        // A key, or the touch pad writing its own input over ours, hands control back.
        bool PlayerTookOver()
        {
            var kb = Keyboard.current;
            if (kb != null && (kb.wKey.isPressed || kb.aKey.isPressed || kb.sKey.isPressed || kb.dKey.isPressed
                || kb.upArrowKey.isPressed || kb.downArrowKey.isPressed || kb.leftArrowKey.isPressed || kb.rightArrowKey.isPressed))
                return true;
            return _lastDir != Vector2.zero && (_move.MoveInput - _lastDir).magnitude > YieldDiff;
        }

        void OnDisable()
        {
            if (_move != null) End();
        }
    }
}
