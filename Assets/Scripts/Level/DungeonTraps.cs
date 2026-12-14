using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Dungeon traps (Việc 4): spikes, fire vents and arrow slots laid on walkable cells along the spawn → exit way.
    /// Only the hero is hurt (8% of max hp per hit); health invulnerability (revive) blocks it. LevelFlow builds them with the
    /// stage and clears them when the run ends.</summary>
    public static class DungeonTraps
    {
        public struct Trap
        {
            public string kind;   // "spike" | "fire" | "arrow"
            public Vector2 pos;
            public Vector2 dir;   // arrow facing; zero for the others
        }

        public const float DamageShare = 0.08f;
        const float KeepAway = 2.5f, Spacing = 3f;
        static readonly int[] Counts = { 2, 4, 5, 6, 8 };
        static readonly string[] Cycle = { "fire", "spike", "arrow" };

        static readonly List<Trap> _all = new List<Trap>();
        static GameObject _root;

        public static IReadOnlyList<Trap> All => _all;
        public static int Count(int stage) => Counts[Mathf.Clamp(stage, 1, 5) - 1];

        public static string LastHitKind { get; private set; }
        public static GameObject LastHitTarget { get; private set; }
        public static int LastHitAmount { get; private set; }
        public static void ResetLastHit() { LastHitKind = null; LastHitTarget = null; LastHitAmount = 0; }

        public static void Clear()
        {
            _all.Clear();
            if (_root != null) Object.Destroy(_root);
            _root = null;
        }

        public static void Build(LevelConfig cfg)
        {
            Clear();
            if (cfg == null) return;
            Physics2D.SyncTransforms();
            int want = Count(DungeonRun.Stage);
            var spots = Spots(cfg, want);
            _root = new GameObject("DungeonTraps");
            for (int i = 0; i < spots.Count; i++)
            {
                var trap = spots[i];
                trap.kind = Cycle[(i + DungeonRun.Stage) % Cycle.Length];
                if (trap.kind == "arrow") trap.dir = ArrowFacing(cfg, trap.pos);
                _all.Add(trap);
                Spawn(trap);
            }
        }

        /// <summary>True when a hero could stand here: inside the stage bounds and on no solid collider (maze: not a wall tile).</summary>
        public static bool Walkable(LevelConfig cfg, Vector2 p)
        {
            if (p.x < cfg.cameraBoundsMin.x + 1f || p.y < cfg.cameraBoundsMin.y + 1f || p.x > cfg.cameraBoundsMax.x - 1f || p.y > cfg.cameraBoundsMax.y - 1f) return false;
            if (cfg.mapLayoutId == "FenceMaze")
            {
                var t = DungeonFenceMaze.TileAt(p);
                return !DungeonFenceMaze.IsWall(t.x, t.y);
            }
            if (cfg.mapLayoutId == DungeonStageMap.Chasm && Mathf.Abs(p.y - DungeonStageMap.BridgeY) > 0.6f
                && Mathf.Abs(p.x) < DungeonStageMap.BridgeHalf + 1f) return false;
            var hits = Physics2D.OverlapBoxAll(p, new Vector2(0.9f, 0.9f), 0f);
            for (int i = 0; i < hits.Length; i++)
            {
                var c = hits[i];
                if (c.isTrigger || c.attachedRigidbody != null && c.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic) continue;
                return false;
            }
            return true;
        }

        /// <summary>Evenly spaced points on the spawn → exit way, each nudged to the nearest walkable cell.</summary>
        static List<Trap> Spots(LevelConfig cfg, int want)
        {
            var list = new List<Trap>();
            Vector2 a = cfg.heroSpawn, b = cfg.exitPosition;
            // Field and boss stages have their exit in the middle; walk on past it so traps spread over the floor.
            if (Vector2.Distance(a, b) < 14f) b = a + (b - a).normalized * 18f;
            int samples = want * 6;
            for (int k = 1; k < samples && list.Count < want; k++)
            {
                float t = (k + 0.5f * (k % 2)) / samples;
                var p = Vector2.Lerp(a, b, t);
                TryAdd(cfg, list, p);
            }
            // Open fields: not enough room on the way, so ring the middle of the floor.
            var mid = (cfg.heroSpawn + cfg.exitPosition) * 0.5f;
            for (float r = 4f; r <= 12f && list.Count < want; r += 3f)
                for (int i = 0; i < 10 && list.Count < want; i++)
                {
                    float ang = (i + r) * Mathf.PI / 5f;
                    TryAdd(cfg, list, mid + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * r);
                }
            return list;
        }

        static void TryAdd(LevelConfig cfg, List<Trap> list, Vector2 p)
        {
            if (!Nearest(cfg, p, out var q)) return;
            if (Vector2.Distance(q, cfg.heroSpawn) < KeepAway || Vector2.Distance(q, cfg.exitPosition) < KeepAway) return;
            foreach (var o in list) if (Vector2.Distance(o.pos, q) < Spacing) return;
            list.Add(new Trap { pos = q });
        }

        static bool Nearest(LevelConfig cfg, Vector2 p, out Vector2 q)
        {
            for (float r = 0f; r <= 4f; r += 0.5f)
                for (int i = 0; i < (r == 0f ? 1 : 12); i++)
                {
                    float ang = i * Mathf.PI / 6f;
                    var c = p + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * r;
                    c = new Vector2(Mathf.Round(c.x * 2f) / 2f, Mathf.Round(c.y * 2f) / 2f);
                    if (Walkable(cfg, c)) { q = c; return true; }
                }
            q = p;
            return false;
        }

        /// <summary>Across the way: perpendicular to spawn → exit, toward the side with more open floor.</summary>
        static Vector2 ArrowFacing(LevelConfig cfg, Vector2 at)
        {
            var way = (cfg.exitPosition - cfg.heroSpawn).normalized;
            if (way == Vector2.zero) way = Vector2.up;
            var side = new Vector2(-way.y, way.x);
            int open1 = 0, open2 = 0;
            for (int i = 1; i <= 4; i++)
            {
                if (Walkable(cfg, at + side * i)) open1++;
                if (Walkable(cfg, at - side * i)) open2++;
            }
            return open1 >= open2 ? side : -side;
        }

        static Sprite Art(string name) => Resources.Load<Sprite>("World/Dungeon/Traps/" + name);

        static void Spawn(Trap trap)
        {
            var go = new GameObject("Trap_" + trap.kind);
            go.transform.SetParent(_root.transform, false);
            go.transform.position = trap.pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 5;
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            if (trap.kind == "spike")
            {
                sr.sprite = Art("Trap_Spike");
                box.size = new Vector2(0.7f, 0.7f);
                go.AddComponent<TrapSpike>();
            }
            else if (trap.kind == "fire")
            {
                sr.sprite = Art("Trap_Fire_Off");
                box.size = new Vector2(0.85f, 0.85f);
                go.AddComponent<TrapFire>().Init(sr, Art("Trap_Fire_Off"), Art("Trap_Fire_Warn"), Art("Trap_Fire_On"));
            }
            else
            {
                sr.sprite = Art("Trap_ArrowSlot");
                box.enabled = false;
                if (trap.dir.x < -0.5f) sr.flipX = true;
                else if (Mathf.Abs(trap.dir.y) > 0.5f) go.transform.rotation = Quaternion.Euler(0f, 0f, trap.dir.y > 0 ? 90f : -90f);
                go.AddComponent<TrapArrowSlot>().Init(trap.dir, Art("Trap_Arrow"));
            }
        }

        /// <summary>Hurts the hero only, by 8% of max hp. False when the collider is not the hero or the hit is blocked.</summary>
        public static bool HurtHero(Collider2D other, string kind, Vector2 from)
        {
            if (other == null || other.GetComponentInParent<PlayerMovement>() == null) return false;
            var health = other.GetComponentInParent<Health>();
            if (health == null || health.IsDead) return false;
            int amount = Mathf.Max(1, Mathf.RoundToInt(health.MaxHp * DamageShare));
            if (!health.TakeDamage(amount, from, Vector2.zero)) return false;
            LastHitKind = kind;
            LastHitTarget = health.gameObject;
            LastHitAmount = amount;
            return true;
        }
    }

    public class TrapSpike : MonoBehaviour
    {
        float _next;

        void OnTriggerStay2D(Collider2D other)
        {
            if (Time.time < _next) return;
            if (DungeonTraps.HurtHero(other, "spike", transform.position)) _next = Time.time + 1f;
        }
    }

    /// <summary>Off 2 s → warn (red blink) 1 s → on 1 s, repeating. One hit per burst.</summary>
    public class TrapFire : MonoBehaviour
    {
        const float Off = 2f, Warn = 1f, On = 1f;
        SpriteRenderer _sr;
        Sprite _off, _warn, _on;
        float _t;
        bool _hitThisBurst;

        public string Phase => _t < Off ? "off" : _t < Off + Warn ? "warn" : "on";

        public void Init(SpriteRenderer sr, Sprite off, Sprite warn, Sprite on)
        {
            _sr = sr; _off = off; _warn = warn; _on = on;
            _t = Random.Range(0f, Off);
        }

        void Update()
        {
            _t += Time.deltaTime;
            if (_t >= Off + Warn + On) { _t -= Off + Warn + On; _hitThisBurst = false; }
            string p = Phase;
            if (p == "off") _sr.sprite = _off;
            else if (p == "warn") _sr.sprite = Mathf.Repeat(_t * 8f, 2f) < 1f ? _warn : _off;
            else _sr.sprite = _on;
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (Phase != "on" || _hitThisBurst) return;
            if (DungeonTraps.HurtHero(other, "fire", transform.position)) _hitThisBurst = true;
        }
    }

    /// <summary>Fires one arrow every 2.5 s across the way; a faint guide line shows where it flies.</summary>
    public class TrapArrowSlot : MonoBehaviour
    {
        const float Every = 2.5f, Speed = 6f, Range = 7f;
        Vector2 _dir;
        Sprite _arrow;
        float _next;

        public void Init(Vector2 dir, Sprite arrow)
        {
            _dir = dir.normalized;
            _arrow = arrow;
            _next = Time.time + Random.Range(0.5f, Every);
            Guide();
        }

        void Guide()
        {
            var go = new GameObject("Guide");
            go.transform.SetParent(transform.parent, false);
            var tex = Texture2D.whiteTexture;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0f, 0.5f), 4f);
            sr.color = new Color(1f, 0.35f, 0.3f, 0.16f);
            sr.sortingOrder = 4;
            go.transform.position = (Vector2)transform.position + _dir * 0.5f;
            go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(_dir.y, _dir.x) * Mathf.Rad2Deg);
            go.transform.localScale = new Vector3(Range - 0.5f, 0.12f, 1f);
        }

        void Update()
        {
            if (Time.time < _next) return;
            _next = Time.time + Every;
            var go = new GameObject("Arrow");
            go.transform.SetParent(transform.parent, false);
            go.transform.position = (Vector2)transform.position + _dir * 0.5f;
            go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(_dir.y, _dir.x) * Mathf.Rad2Deg);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = _arrow;
            sr.sortingOrder = 30;
            go.AddComponent<TrapArrow>().Init(_dir, Speed, Range);
        }
    }

    public class TrapArrow : MonoBehaviour
    {
        Vector2 _dir;
        float _speed, _left, _travelled;

        public void Init(Vector2 dir, float speed, float range) { _dir = dir; _speed = speed; _left = range; }

        void Update()
        {
            float step = _speed * Time.deltaTime;
            transform.position += (Vector3)(_dir * step);
            _left -= step;
            _travelled += step;
            var hits = Physics2D.OverlapCircleAll(transform.position, 0.25f);
            for (int i = 0; i < hits.Length; i++)
            {
                var c = hits[i];
                if (DungeonTraps.HurtHero(c, "arrow", transform.position)) { Destroy(gameObject); return; }
                if (c.GetComponentInParent<PlayerMovement>() != null) { Destroy(gameObject); return; } // blocked by i-frames
                bool solid = !c.isTrigger && (c.attachedRigidbody == null || c.attachedRigidbody.bodyType != RigidbodyType2D.Dynamic);
                if (solid && _travelled > 0.8f) { Destroy(gameObject); return; }
            }
            if (_left <= 0f) Destroy(gameObject);
        }
    }
}
