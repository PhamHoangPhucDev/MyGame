using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>Top-right minimap. North-up, 4 UI px per world unit, real map colours.</summary>
    public class MiniMapHud : MonoBehaviour
    {
        struct Pin
        {
            public Vector2 world;
            public string sprite;
            public int order;
            public bool edge;
            public string label;
            public Sprite icon;  // wins over sprite when set (map heads)
            public float size;   // UI px; 0 = 7
        }

        // Pins per label from the last Collect, for tests.
        static readonly Dictionary<string, int> LastCounts = new Dictionary<string, int>();
        public static int CountPins(string label) => LastCounts.TryGetValue(label, out var n) ? n : 0;

        static MiniMapHud _one;
        Canvas _canvas;
        RawImage _tex;
        RectTransform _window;
        Image _hero;
        Text _zone, _track, _clock;
        readonly List<Image> _marks = new List<Image>();
        readonly List<RectTransform> _edges = new List<RectTransform>();
        readonly List<Pin> _pins = new List<Pin>();

        public static void Install()
        {
            if (_one != null) return;
            var canvas = UiKit.Canvas("MiniMap", 210);
            _one = canvas.gameObject.AddComponent<MiniMapHud>();
            _one._canvas = canvas;
            _one.Build(canvas.transform);
        }

        void Build(Transform parent)
        {
            var root = UiKit.Rect(parent, "Map");
            UiKit.Place(root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-8f, -8f), new Vector2(100f, 100f));
            var hit = root.gameObject.AddComponent<Image>();
            hit.color = new Color(0f, 0f, 0f, 0f);
            hit.raycastTarget = true;
            var btn = root.gameObject.AddComponent<Button>();
            btn.targetGraphic = hit;
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => AreaMapPanel.OpenArea());

            var window = UiKit.Rect(root, "Window");
            UiKit.Place(window, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(96f, 96f));
            window.gameObject.AddComponent<RectMask2D>();
            _window = window;
            var rawGo = new GameObject("Terrain", typeof(RectTransform));
            rawGo.transform.SetParent(window, false);
            _tex = rawGo.AddComponent<RawImage>();
            _tex.raycastTarget = false;
            var rt = _tex.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);

            _hero = Mark(window, "UI_Map_Hero");
            var frame = UiKit.Rect(root, "Frame").gameObject.AddComponent<Image>();
            frame.raycastTarget = false;
            var mini = UiKit.Get("UI_Minimap_Frame");
            frame.sprite = mini != null ? mini : UiKit.Get("UI_Map_Frame");
            frame.type = Image.Type.Sliced;
            frame.color = Color.white;
            UiKit.Place(frame, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(100f, 100f));

            _zone = UiKit.Label(root, "Zone", "", 8, new Color32(0x5E, 0xD0, 0xE0, 0xFF), TextAnchor.MiddleCenter);
            UiKit.Place(_zone, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -2f), new Vector2(92f, 10f));
            WorldLabelsCanvas.ApplyPixelOutline(_zone, new Color32(0x14, 0x10, 0x18, 0xFF));
            _clock = UiKit.Label(root, "Clock", "", 8, new Color32(0xF2, 0xD8, 0x4A, 0xFF), TextAnchor.MiddleCenter);
            UiKit.Place(_clock, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, -28f), new Vector2(92f, 12f));
            _clock.gameObject.SetActive(false);
            _track = UiKit.Label(root, "Track", "", 8, new Color32(0xF2, 0xD8, 0x4A, 0xFF), TextAnchor.MiddleRight);
            UiKit.Place(_track, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, -2f), new Vector2(120f, 12f));
        }

        void LateUpdate()
        {
            var chart = PickChart();
            bool show = chart != null && Shown();
            if (_canvas != null) _canvas.enabled = show;
            if (!show) return;
            PaintClock();
            var hero = GameObject.FindGameObjectWithTag("Player");
            if (hero == null) return;
            Vector2 heroPos = hero.transform.position;
            AreaTrack.Arrive(heroPos);
            var view = AreaMapMath.ViewCenter(heroPos, chart.Min, chart.Max);
            float px = UiKit.Px;
            _tex.texture = chart.tex;
            _tex.rectTransform.sizeDelta = new Vector2(chart.pxW, chart.pxH) * px;
            Vector2 shift = (view - chart.origin) * AreaCharts.Ppu;
            _tex.rectTransform.anchoredPosition = new Vector2(-Mathf.Round(shift.x), -Mathf.Round(shift.y)) * px;

            var combat = hero.GetComponent<PlayerCombat>();
            float angle = AreaMapMath.FacingAngle(combat != null ? combat.Facing : Vector2.down);
            _hero.rectTransform.localEulerAngles = new Vector3(0f, 0f, -angle);
            Put(_hero.rectTransform, (heroPos - view) * AreaCharts.Ppu, px);

            Collect(chart, heroPos);
            int mark = 0;
            int edge = 0;
            LastCounts.Clear();
            foreach (var p in _pins) LastCounts[p.label] = (LastCounts.TryGetValue(p.label, out var c) ? c : 0) + 1;
            _pins.Sort((a, b) => a.order.CompareTo(b.order));
            var usedEdge = new List<Vector2>();
            for (int i = 0; i < _pins.Count; i++)
            {
                var pin = _pins[i];
                Vector2 ui = (pin.world - view) * AreaCharts.Ppu;
                bool outside = AreaMapMath.Outside(pin.world, view);
                if (!outside)
                {
                    var img = Take(ref mark);
                    img.sprite = pin.icon != null ? pin.icon : UiKit.Get(pin.sprite);
                    img.enabled = img.sprite != null;
                    img.transform.SetSiblingIndex(mark);
                    Put(img.rectTransform, ui, px, pin.size);
                }
                else if (pin.edge && edge < 4)
                {
                    Vector2 at = AreaMapMath.EdgeUi(pin.world, view);
                    bool crowded = false;
                    for (int e = 0; e < usedEdge.Count; e++)
                        if (Vector2.Distance(usedEdge[e], at) < 12f) crowded = true;
                    if (crowded) continue;
                    usedEdge.Add(at);
                    var plate = TakeEdge(ref edge);
                    plate.gameObject.SetActive(true);
                    plate.anchoredPosition = new Vector2(Mathf.Round(at.x), Mathf.Round(at.y)) * px;
                    var icon = plate.Find("Icon").GetComponent<Image>();
                    icon.sprite = pin.icon != null ? pin.icon : UiKit.Get(pin.sprite);
                    float iconPx = pin.size > 0f ? pin.size - 2f : 7f;
                    plate.sizeDelta = new Vector2(iconPx + 2f, iconPx + 2f) * px;
                    icon.rectTransform.sizeDelta = new Vector2(iconPx, iconPx) * px;
                    var tip = plate.Find("Tip").GetComponent<RectTransform>();
                    float tipAngle = AreaMapMath.FacingAngle(pin.world - heroPos);
                    tip.localEulerAngles = new Vector3(0f, 0f, -tipAngle);
                    tip.anchoredPosition = tip.up * 6f * px;
                }
            }
            for (int i = mark; i < _marks.Count; i++) _marks[i].enabled = false;
            for (int i = edge; i < _edges.Count; i++) _edges[i].gameObject.SetActive(false);
            _hero.transform.SetAsLastSibling();
            if (_zone != null) _zone.text = chart.title;
            if (_track != null) _track.text = TrackLine(heroPos);
        }

        static bool Shown()
        {
            if (AreaMapPanel.IsOpen || WorldMapPanel.IsOpen || WorldAtlasPanel.IsOpen || TravelDialog.IsOpen || DungeonSelectPanel.IsOpen) return false;
            var nav = WorldNavigator.Instance;
            return nav != null && nav.Current != WorldZone.None;
        }

        static AreaChart PickChart()
        {
            if (CampMap.IsOn)
            {
                AreaCharts.UseCamp();
                return AreaCharts.Current;
            }
            var nav = WorldNavigator.Instance;
            if (nav != null && nav.Current == WorldZone.Hub) AreaCharts.UseHub();
            return AreaCharts.Current;
        }

        void Collect(AreaChart chart, Vector2 hero)
        {
            _pins.Clear();
            var bodies = FindObjectsByType<FieldMapBody>(FindObjectsSortMode.None);
            for (int i = 0; i < bodies.Length; i++)
            {
                if (!bodies[i].isActiveAndEnabled || bodies[i].ZoneId != chart.id) continue;
                if (bodies[i].BossTransform != null)
                    _pins.Add(new Pin { world = bodies[i].BossTransform.position, sprite = "UI_Map_Boss", order = 6, edge = true, label = "Boss" });
            }
            var chests = FindObjectsByType<FieldChest>(FindObjectsSortMode.None);
            for (int i = 0; i < chests.Length; i++)
            {
                if (!chests[i].isActiveAndEnabled || chests[i].Status == "EMPTY") continue;
                var p = (Vector2)chests[i].transform.position;
                if (!Inside(chart, p)) continue;
                _pins.Add(new Pin { world = p, sprite = "UI_Map_Chest", order = 2, label = "Chest" });
            }
            var nodes = FindObjectsByType<GatherNode>(FindObjectsSortMode.None);
            for (int i = 0; i < nodes.Length; i++)
            {
                if (!nodes[i].isActiveAndEnabled || nodes[i].Depleted) continue;
                var p = (Vector2)nodes[i].transform.position;
                if (!Inside(chart, p)) continue;
                _pins.Add(new Pin { world = p, sprite = "UI_Map_Resource", order = 1, label = "Resource" });
            }
            var gates = FindObjectsByType<WorldGate>(FindObjectsSortMode.None);
            for (int i = 0; i < gates.Length; i++)
            {
                if (!gates[i].isActiveAndEnabled) continue;
                var p = (Vector2)gates[i].transform.position;
                if (!Inside(chart, p)) continue;
                _pins.Add(new Pin { world = p, sprite = "UI_Map_Exit", order = 3, edge = true, label = "Exit" });
            }
            var camps = FindObjectsByType<CampGate>(FindObjectsSortMode.None);
            for (int i = 0; i < camps.Length; i++)
            {
                if (!camps[i].isActiveAndEnabled) continue;
                _pins.Add(new Pin { world = camps[i].transform.position, sprite = "UI_Map_Exit", order = 3, edge = true, label = "Exit" });
            }
            var talks = FindObjectsByType<WorldInteractable>(FindObjectsSortMode.None);
            for (int i = 0; i < talks.Length; i++)
            {
                if (!talks[i].isActiveAndEnabled || !talks[i].name.StartsWith("npc_")) continue;
                var p = (Vector2)talks[i].transform.position;
                if (!Inside(chart, p)) continue;
                _pins.Add(new Pin { world = p, sprite = "UI_Map_NPC", order = 0, label = "NPC" });
            }
            if (CampMap.IsOn)
                foreach (var g in MapGrounds.For(CampMap.LiveId))
                    _pins.Add(new Pin { world = g.world, sprite = "", icon = MapHeads.Get(g.mob), size = 12f, order = 4, edge = true, label = "Ground" });
            if (AreaTrack.FlagHere(chart.id))
                _pins.Add(new Pin { world = AreaTrack.Flag, sprite = "UI_Map_Flag", order = 5, edge = true, label = "Flag" });
        }

        static bool Inside(AreaChart chart, Vector2 world)
        {
            return world.x >= chart.Min.x && world.x <= chart.Max.x && world.y >= chart.Min.y && world.y <= chart.Max.y;
        }

        string TrackLine(Vector2 hero)
        {
            var chart = AreaCharts.Current;
            if (chart == null) return "";
            if (AreaTrack.FlagHere(chart.id))
            {
                int m = Mathf.RoundToInt(Vector2.Distance(hero, AreaTrack.Flag));
                return Arrow(AreaTrack.Flag - hero) + " " + Loc.T("FLAG") + " " + m + "m";
            }
            if (!AreaTrack.BossTracked) return "";
            for (int i = 0; i < _pins.Count; i++)
            {
                if (_pins[i].sprite != "UI_Map_Boss") continue;
                int m = Mathf.RoundToInt(Vector2.Distance(hero, _pins[i].world));
                return Arrow(_pins[i].world - hero) + " Boss " + m + "m";
            }
            return "";
        }

        static string Arrow(Vector2 d)
        {
            float a = AreaMapMath.FacingAngle(d);
            int step = Mathf.RoundToInt(a / 45f);
            step = (step % 8 + 8) % 8;
            string[] g = { "▲", "↗", "▶", "↘", "▼", "↙", "◀", "↖" };
            return g[step];
        }

        void PaintClock()
        {
            if (_clock == null) return;
            bool on = DungeonRun.Active && LevelFlow.Instance != null;
            _clock.gameObject.SetActive(on);
            if (!on) return;
            var stage = DungeonCatalog.StageAt(DungeonRun.Dungeon, DungeonRun.Stage);
            float t = LevelFlow.Instance.RunTime;
            int s = Mathf.Max(0, Mathf.RoundToInt(t));
            int mark = stage.threeStarSeconds;
            _clock.text = (s / 60).ToString("00") + ":" + (s % 60).ToString("00") + "  ≤ " + (mark / 60).ToString("00") + ":" + (mark % 60).ToString("00");
            _clock.color = t <= mark ? new Color32(0xF2, 0xD8, 0x4A, 0xFF)
                : t <= mark + 30f ? new Color32(0xF2, 0xD8, 0x4A, 0xFF)
                : new Color32(0xE0, 0x48, 0x48, 0xFF);
            if (t > mark && t <= mark + 30f) _clock.color = new Color32(0xF0, 0x8A, 0x3A, 0xFF);
        }

        static void Put(RectTransform rt, Vector2 ui, float px, float size = 0f)
        {
            rt.anchoredPosition = new Vector2(Mathf.Round(ui.x), Mathf.Round(ui.y)) * px;
            float s = size > 0f ? size : 7f;
            rt.sizeDelta = new Vector2(s, s) * px;
        }

        Image Take(ref int n)
        {
            while (_marks.Count <= n) _marks.Add(Mark(_window, "UI_Map_NPC"));
            var img = _marks[n];
            img.enabled = true;
            n++;
            return img;
        }

        RectTransform TakeEdge(ref int n)
        {
            while (_edges.Count <= n)
            {
                var plate = Mark(_window, "UI_Map_EdgePlate").rectTransform;
                plate.sizeDelta = new Vector2(9f, 9f) * UiKit.Px;
                var icon = Mark(plate, "UI_Map_NPC");
                icon.name = "Icon";
                var tip = Mark(plate, "UI_Map_EdgeTip");
                tip.name = "Tip";
                tip.rectTransform.sizeDelta = new Vector2(5f, 3f) * UiKit.Px;
                _edges.Add(plate);
            }
            n++;
            return _edges[n - 1];
        }

        static Image Mark(Transform parent, string sprite)
        {
            var img = new GameObject(sprite, typeof(RectTransform)).AddComponent<Image>();
            img.transform.SetParent(parent, false);
            img.sprite = UiKit.Get(sprite);
            img.raycastTarget = false;
            img.rectTransform.anchorMin = img.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            img.rectTransform.pivot = sprite == "UI_Map_Flag" ? Vector2.zero : new Vector2(0.5f, 0.5f);
            return img;
        }
    }
}
