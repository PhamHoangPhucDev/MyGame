using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>Whole-stage dungeon map (Việc 4), opened by tapping the dungeon minimap. No fog: walls, floor, the hero,
    /// monsters, the boss, chests and the exit gate, no legend (user: the dungeon map needs no notes); traps are not drawn.
    /// Exists only during a dungeon run; the game keeps running while it is open.</summary>
    public class DungeonMapPanel : MonoBehaviour
    {
        /// <summary>Traps stay off the minimap and this map so they keep their surprise (user, Việc 4). Kept as a switch.</summary>
        public static bool ShowTraps = false;

        const float AreaW = 376f, AreaH = 176f;
        static readonly Color32 Wall = new Color32(0x24, 0x2A, 0x24, 0xFF);
        static readonly Color32 Outside = new Color32(0x0E, 0x10, 0x14, 0xFF);
        static readonly Color32 White = new Color32(0xF4, 0xF4, 0xF0, 0xFF);

        static DungeonMapPanel _one;
        RectTransform _area;
        RawImage _map;
        Texture2D _tex;
        LevelConfig _cfg;
        Vector2 _min;
        float _scale;
        readonly List<Image> _marks = new List<Image>();

        public static bool IsOpen => _one != null && _one.gameObject.activeSelf;

        public static Sprite TrapIcon(string kind)
        {
            string n = kind == "fire" ? "Trap_Fire_Warn" : kind == "arrow" ? "Trap_ArrowSlot" : "Trap_Spike";
            return Resources.Load<Sprite>("World/Dungeon/Traps/" + n);
        }

        public static void Open()
        {
            if (!DungeonRun.Active || LevelFlow.Instance == null || ReviveDialog.IsOpen) return;
            var cfg = LevelFlow.Instance.ActiveLevel;
            if (cfg == null) return;
            if (_one == null)
            {
                var canvas = UiKit.Canvas("DungeonMap", 470);
                _one = canvas.gameObject.AddComponent<DungeonMapPanel>();
                _one.Build(canvas.transform);
            }
            _one.gameObject.SetActive(true);
            _one.Show(cfg);
        }

        public static void Close()
        {
            if (_one != null) _one.gameObject.SetActive(false);
        }

        void Build(Transform parent)
        {
            var dim = UiKit.Rect(parent, "Dim");
            dim.anchorMin = Vector2.zero;
            dim.anchorMax = Vector2.one;
            dim.offsetMin = dim.offsetMax = Vector2.zero;
            dim.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.35f);
            dim.gameObject.AddComponent<Button>().onClick.AddListener(Close);

            var panel = UiKit.Panel(parent, "Panel", "UI_Panel_Main", true);
            UiKit.Place(panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -6f), new Vector2(400f, 228f));
            UiKit.Ribbon(panel.transform, "BẢN ĐỒ ẢI");

            _area = UiKit.Rect(panel.transform, "Area");
            UiKit.Place(_area, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12f, -26f), new Vector2(AreaW, AreaH));
            _map = new GameObject("Whole", typeof(RectTransform)).AddComponent<RawImage>();
            _map.transform.SetParent(_area, false);
            _map.raycastTarget = false;

            var close = UiKit.Button(panel.transform, "MapClose", "Secondary", "ĐÓNG", new Vector2(70f, 16f), Close);
            UiKit.Place(close, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-12f, 8f), new Vector2(70f, 16f));
        }

        void Show(LevelConfig cfg)
        {
            _cfg = cfg;
            Paint();
            Update();
        }

        static Color32 Floor(int stage)
        {
            switch (stage)
            {
                case 1: return new Color32(0xB4, 0x5E, 0x32, 0xFF);
                case 2: return new Color32(0x6A, 0x56, 0x42, 0xFF);
                case 3: return new Color32(0x5A, 0x7A, 0x3A, 0xFF);
                case 4: return new Color32(0x6C, 0x66, 0x5C, 0xFF);
                default: return new Color32(0x5C, 0x46, 0x6A, 0xFF);
            }
        }

        bool Blocked(Vector2 p)
        {
            if (_cfg.mapLayoutId == "FenceMaze")
            {
                var t = DungeonFenceMaze.TileAt(p);
                return DungeonFenceMaze.IsWall(t.x, t.y);
            }
            var hits = Physics2D.OverlapPointAll(p);
            for (int i = 0; i < hits.Length; i++)
            {
                var c = hits[i];
                if (c.isTrigger || c.attachedRigidbody != null && c.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic) continue;
                return true;
            }
            return false;
        }

        /// <summary>One pixel per world unit over the camera bounds, scaled up to fit the area.</summary>
        void Paint()
        {
            _min = new Vector2(Mathf.Floor(_cfg.cameraBoundsMin.x), Mathf.Floor(_cfg.cameraBoundsMin.y));
            int w = Mathf.Clamp(Mathf.CeilToInt(_cfg.cameraBoundsMax.x - _min.x) + 1, 1, 256);
            int h = Mathf.Clamp(Mathf.CeilToInt(_cfg.cameraBoundsMax.y - _min.y) + 1, 1, 256);
            if (_tex == null || _tex.width != w || _tex.height != h)
            {
                _tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
                _map.texture = _tex;
            }
            Physics2D.SyncTransforms();
            var floor = Floor(DungeonRun.Stage);
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    var p = _min + new Vector2(x, y);
                    bool chasm = _cfg.mapLayoutId == DungeonStageMap.Chasm && Mathf.Abs(p.x) < DungeonStageMap.BridgeHalf + 1f
                                 && Mathf.Abs(p.y - DungeonStageMap.BridgeY) > 1f;
                    Color32 c = chasm ? Outside : Blocked(p) ? Wall : floor;
                    if (((x + y) & 1) == 0 && c.Equals(floor)) c = Color32.Lerp(c, Wall, 0.12f);
                    px[y * w + x] = c;
                }
            _tex.SetPixels32(px);
            _tex.Apply(false);
            _scale = Mathf.Floor(Mathf.Min(AreaW / w, AreaH / h) * 2f) / 2f;
            if (_scale <= 0f) _scale = Mathf.Min(AreaW / w, AreaH / h);
            UiKit.Place(_map, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(w * _scale, h * _scale));
        }

        Vector2 ToUi(Vector2 world)
        {
            var size = new Vector2(_tex.width, _tex.height) * _scale;
            return (world - _min) * _scale - size * 0.5f + new Vector2(_scale, _scale) * 0.5f;
        }

        void Mark(ref int n, Vector2 world, Sprite sprite, float size)
        {
            if (sprite == null) return;
            while (_marks.Count <= n)
            {
                var img = UiKit.Rect(_area, "Mark").gameObject.AddComponent<Image>();
                img.raycastTarget = false;
                img.preserveAspect = true;
                _marks.Add(img);
            }
            var m = _marks[n++];
            m.enabled = true;
            m.sprite = sprite;
            UiKit.Place(m, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), ToUi(world), new Vector2(size, size));
        }

        void Update()
        {
            if (!DungeonRun.Active || _cfg == null) { Close(); return; }
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) { Close(); return; }
            int n = 0;
            if (ShowTraps)
                foreach (var t in DungeonTraps.All) Mark(ref n, t.pos, TrapIcon(t.kind), 9f);
            if (ShowTraps && _cfg.mapLayoutId == "FenceMaze")
                foreach (var old in FindObjectsByType<DungeonSpike>(FindObjectsSortMode.None))
                    Mark(ref n, old.transform.position, TrapIcon("spike"), 9f);
            if (_cfg.mapLayoutId == "FenceMaze")
                foreach (var chest in FindObjectsByType<DungeonMazeChest>(FindObjectsSortMode.None))
                    if (!chest.Used) Mark(ref n, chest.transform.position, UiKit.Get("UI_Minimap_Marker_Chest"), 9f);
            if (_cfg.objectiveType == LevelObjectiveType.ClearWavesThenReachExit)
                Mark(ref n, _cfg.exitPosition, UiKit.Get("UI_Minimap_Marker_Gate"), 10f);
            var spawner = LevelFlow.Instance != null ? LevelFlow.Instance.Spawner : null;
            if (spawner != null && spawner.EnemyRoot != null)
                foreach (Transform e in spawner.EnemyRoot)
                {
                    if (!e.gameObject.activeInHierarchy) continue;
                    var hp = e.GetComponent<Health>();
                    if (hp != null && hp.IsDead) continue;
                    bool boss = e.GetComponent<BossWarlordController>() != null || e.GetComponent<R2CBossMark>() != null;
                    Mark(ref n, e.position, UiKit.Get(boss ? "UI_Minimap_Marker_Boss" : "UI_Minimap_Marker_Enemy"), boss ? 10f : 7f);
                }
            var hero = GameObject.FindGameObjectWithTag("Player");
            if (hero != null) Mark(ref n, hero.transform.position, UiKit.Get("UI_Minimap_Marker_Player"), 10f);
            for (int i = n; i < _marks.Count; i++) _marks[i].enabled = false;
        }
    }
}
