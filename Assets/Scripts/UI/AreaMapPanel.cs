using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>Two-tab map. This area is the whole current chart. World opens the existing world map.</summary>
    public class AreaMapPanel : MonoBehaviour, IPointerClickHandler
    {
        static AreaMapPanel _one;
        static GameObject _tabs;
        static bool _areaOn;
        RawImage _tex;
        RectTransform _mapRt;
        Image _hero;
        Text _title, _legend, _track;
        int _scale = 1;

        public static bool IsOpen => _areaOn || (_tabs != null && _tabs.activeSelf);

        // ---- legend of grounds, boss and gate (live outdoor maps); a row or head click walks there
        struct Spot { public Vector2 world; public Sprite icon; public string text; }
        readonly List<Spot> _spots = new List<Spot>();
        public static int LegendCount => _one != null ? _one._spots.Count : 0;
        public static void ClickLegend(int i) { if (_one != null) _one.WalkTo(i); }

        RectTransform _list, _content, _heads;
        Text _listTitle;
        string _spotsFor;
        float _spotsAt;

        void WalkTo(int i)
        {
            if (i < 0 || i >= _spots.Count) return;
            var at = _spots[i].world;
            CloseAll();
            AutoWalk.Go(at);
        }

        void BuildLegend(RectTransform root)
        {
            _listTitle = UiKit.Label(root, "GroundsTitle", "BÃI TRAIN", 8, new Color32(0xF2, 0xD8, 0x4A, 0xFF), TextAnchor.MiddleLeft);
            UiKit.Place(_listTitle, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-8f, -28f), new Vector2(134f, 12f));
            _list = UiKit.Rect(root, "GroundsList");
            UiKit.Place(_list, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-8f, -42f), new Vector2(134f, 210f));
            _list.gameObject.AddComponent<Image>().color = new Color32(0x22, 0x22, 0x2C, 0xFF);
            _list.gameObject.AddComponent<RectMask2D>();
            _content = UiKit.Rect(_list, "Content");
            _content.anchorMin = new Vector2(0f, 1f);
            _content.anchorMax = new Vector2(1f, 1f);
            _content.pivot = new Vector2(0.5f, 1f);
            _content.anchoredPosition = Vector2.zero;
            var scroll = _list.gameObject.AddComponent<ScrollRect>();
            scroll.content = _content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 12f;
            _heads = UiKit.Rect(_tex.rectTransform, "Heads");
            _heads.anchorMin = Vector2.zero;
            _heads.anchorMax = Vector2.one;
            _heads.offsetMin = _heads.offsetMax = Vector2.zero;
        }

        void CollectSpots()
        {
            _spots.Clear();
            string map = CampMap.LiveId;
            foreach (var g in MapGrounds.For(map))
                _spots.Add(new Spot { world = g.world, icon = MapHeads.Get(g.mob), text = MapGrounds.Label(g).ToUpperInvariant() });
            if (MapGrounds.Boss(map, out var b))
                _spots.Add(new Spot { world = b.world, icon = UiKit.Get("UI_Map_Boss"), text = "BOSS " + b.mob.ToUpperInvariant() });
            var gate = FindFirstObjectByType<CampGate>();
            if (gate != null)
                _spots.Add(new Spot { world = gate.transform.position, icon = UiKit.Get("UI_Map_Exit"), text = "CỔNG VỀ LÀNG" });
        }

        void LayLegend(AreaChart chart)
        {
            for (int i = _content.childCount - 1; i >= 0; i--) Destroy(_content.GetChild(i).gameObject);
            for (int i = _heads.childCount - 1; i >= 0; i--) Destroy(_heads.GetChild(i).gameObject);
            const float RowH = 13f;
            float px = UiKit.Px;
            for (int i = 0; i < _spots.Count; i++)
            {
                int idx = i;
                var row = UiKit.Rect(_content, "Row" + i);
                row.anchorMin = new Vector2(0f, 1f);
                row.anchorMax = new Vector2(1f, 1f);
                row.pivot = new Vector2(0.5f, 1f);
                row.anchoredPosition = new Vector2(0f, -i * RowH) * px;
                row.sizeDelta = new Vector2(0f, RowH * px);
                var hit = row.gameObject.AddComponent<Image>();
                hit.color = (i & 1) == 0 ? new Color32(0x2C, 0x2C, 0x38, 0xFF) : new Color32(0x26, 0x26, 0x30, 0xFF);
                var btn = row.gameObject.AddComponent<Button>();
                btn.targetGraphic = hit;
                btn.onClick.AddListener(() => WalkTo(idx));
                var icon = new GameObject("Icon", typeof(RectTransform)).AddComponent<Image>();
                icon.transform.SetParent(row, false);
                icon.sprite = _spots[i].icon;
                icon.raycastTarget = false;
                icon.rectTransform.anchorMin = icon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                icon.rectTransform.pivot = new Vector2(0f, 0.5f);
                icon.rectTransform.anchoredPosition = new Vector2(1f, 0f) * px;
                icon.rectTransform.sizeDelta = new Vector2(12f, 12f) * px;
                var label = UiKit.Label(row, "Text", _spots[i].text, 8, new Color32(0xF4, 0xF4, 0xF0, 0xFF), TextAnchor.MiddleLeft);
                label.raycastTarget = false;
                var lr = label.rectTransform;
                lr.anchorMin = Vector2.zero;
                lr.anchorMax = Vector2.one;
                lr.offsetMin = new Vector2(15f, 0f) * px;
                lr.offsetMax = Vector2.zero;

                var head = new GameObject("Head" + i, typeof(RectTransform)).AddComponent<Image>();
                head.transform.SetParent(_heads, false);
                head.sprite = _spots[i].icon;
                head.rectTransform.anchorMin = head.rectTransform.anchorMax = Vector2.zero;
                head.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                Vector2 at = (_spots[i].world - chart.Min) * _scale;
                head.rectTransform.anchoredPosition = new Vector2(Mathf.Round(at.x), Mathf.Round(at.y)) * px;
                head.rectTransform.sizeDelta = new Vector2(12f, 12f) * px;
                var hb = head.gameObject.AddComponent<Button>();
                hb.targetGraphic = head;
                hb.transition = Selectable.Transition.None;
                hb.onClick.AddListener(() => WalkTo(idx));
            }
            _content.sizeDelta = new Vector2(0f, _spots.Count * RowH * px);
            _hero.transform.SetAsLastSibling();
        }

        void RefreshLegend(AreaChart chart)
        {
            bool on = CampMap.IsOn;
            _listTitle.gameObject.SetActive(on);
            _list.gameObject.SetActive(on);
            _heads.gameObject.SetActive(on);
            if (_legend != null) _legend.gameObject.SetActive(!on);
            if (_track != null) _track.gameObject.SetActive(!on);
            if (!on) { _spotsFor = null; return; }
            // The gate spawns with the map; rebuild once it is there, then only on a map change.
            bool gateLate = !_spots.Exists(s => s.text == "CỔNG VỀ LÀNG") && Time.unscaledTime - _spotsAt > 1f && FindFirstObjectByType<CampGate>() != null;
            if (_spotsFor == CampMap.LiveId && !gateLate) return;
            CollectSpots();
            LayLegend(chart);
            _spotsFor = CampMap.LiveId;
            _spotsAt = Time.unscaledTime;
        }

        public static void OnMapKey()
        {
            if (_areaOn) CloseAll();
            else OpenArea();
        }

        public static void OpenArea()
        {
            WorldMapPanel.Close();
            WorldAtlasPanel.Close();
            var panel = Ensure();
            _areaOn = true;
            panel.gameObject.SetActive(true);
            if (_tabs != null) _tabs.SetActive(false);
            panel.Refresh();
        }

        public static void OpenWorld()
        {
            _areaOn = false;
            if (_one != null) _one.gameObject.SetActive(false);
            WorldAtlasPanel.Open(); // map travel: the new look-only world atlas
            ShowTabs();
        }

        public static void SwitchTab()
        {
            if (_areaOn) OpenWorld();
            else if (WorldMapPanel.IsOpen || WorldAtlasPanel.IsOpen) OpenArea();
        }

        public static void CloseAll()
        {
            _areaOn = false;
            if (_one != null) _one.gameObject.SetActive(false);
            if (_tabs != null) _tabs.SetActive(false);
            WorldMapPanel.Close();
            WorldAtlasPanel.Close();
        }

        static AreaMapPanel Ensure()
        {
            if (_one != null) return _one;
            var canvas = UiKit.Canvas("AreaMap", 455);
            _one = canvas.gameObject.AddComponent<AreaMapPanel>();
            _one.Build(canvas.transform);
            return _one;
        }

        void Build(Transform parent)
        {
            var root = UiKit.Rect(parent, "Panel");
            UiKit.Place(root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560f, 312f));
            var bg = root.gameObject.AddComponent<Image>();
            bg.color = new Color32(0x1A, 0x1A, 0x22, 0xFF);
            var outline = root.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color32(0x8A, 0x90, 0x9C, 0xFF);
            outline.effectDistance = new Vector2(1f, -1f);

            Tab(root, Loc.T("THIS AREA"), new Vector2(8f, -8f), true, OpenArea);
            Tab(root, Loc.T("WORLD"), new Vector2(96f, -8f), false, OpenWorld);
            _title = UiKit.Label(root, "Title", "", 8, new Color32(0x5E, 0xD0, 0xE0, 0xFF), TextAnchor.MiddleCenter);
            UiKit.Place(_title, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-40f, -8f), new Vector2(220f, 14f));

            var well = UiKit.Rect(root, "Well");
            UiKit.Place(well, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(8f, -28f), new Vector2(400f, 250f));
            well.gameObject.AddComponent<Image>().color = new Color32(0x1A, 0x1A, 0x22, 0xFF);
            var raw = new GameObject("Terrain", typeof(RectTransform));
            raw.transform.SetParent(well, false);
            _tex = raw.AddComponent<RawImage>();
            _tex.raycastTarget = true;
            _mapRt = _tex.rectTransform;
            _mapRt.anchorMin = _mapRt.anchorMax = new Vector2(0.5f, 0.5f);
            _mapRt.pivot = new Vector2(0.5f, 0.5f);
            var click = raw.AddComponent<AreaMapClick>();
            click.panel = this;
            _hero = new GameObject("Hero", typeof(RectTransform)).AddComponent<Image>();
            _hero.transform.SetParent(raw.transform, false);
            _hero.sprite = UiKit.Get("UI_Map_Hero");
            _hero.raycastTarget = false;
            _hero.rectTransform.anchorMin = _hero.rectTransform.anchorMax = new Vector2(0f, 0f);
            _hero.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            _hero.rectTransform.sizeDelta = new Vector2(7f, 7f) * UiKit.Px;

            _legend = UiKit.Label(root, "Legend", "", 8, new Color32(0xF4, 0xF4, 0xF0, 0xFF), TextAnchor.UpperLeft);
            UiKit.Place(_legend, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-8f, -28f), new Vector2(134f, 140f));
            _track = UiKit.Label(root, "Track", "", 8, new Color32(0xF2, 0xD8, 0x4A, 0xFF), TextAnchor.UpperLeft);
            UiKit.Place(_track, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-8f, -170f), new Vector2(134f, 36f));
            var boss = UiKit.Button(root, "TrackBoss", "Positive", Loc.T("TRACK BOSS"), new Vector2(126f, 18f), () => { AreaTrack.TrackBoss(); Refresh(); });
            if (boss != null) UiKit.Place(boss, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-8f, 36f), new Vector2(126f, 18f));
            var clear = UiKit.Button(root, "Clear", "Secondary", Loc.T("CLEAR MARK"), new Vector2(126f, 18f), () => { AreaTrack.ClearFlag(); Refresh(); });
            if (clear != null) UiKit.Place(clear, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-8f, 14f), new Vector2(126f, 18f));
            var hint = UiKit.Label(root, "Hint", Loc.T("Click the map to plant a flag"), 8, new Color32(0x8A, 0x90, 0x9C, 0xFF), TextAnchor.MiddleLeft);
            UiKit.Place(hint, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(8f, 6f), new Vector2(390f, 12f));
            BuildLegend(root);
        }

        static void ShowTabs()
        {
            if (_tabs == null)
            {
                var canvas = UiKit.Canvas("AreaTabs", 460);
                _tabs = canvas.gameObject;
                var root = UiKit.Rect(canvas.transform, "Tabs");
                UiKit.Place(root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -4f), new Vector2(180f, 18f));
                Tab(root, Loc.T("THIS AREA"), new Vector2(0f, 0f), false, OpenArea);
                Tab(root, Loc.T("WORLD"), new Vector2(88f, 0f), true, OpenWorld);
            }
            _tabs.SetActive(true);
        }

        static void Tab(Transform parent, string label, Vector2 pos, bool on, UnityEngine.Events.UnityAction act)
        {
            var btn = UiKit.Button(parent, label, on ? "Primary" : "Secondary", label, new Vector2(84f, 16f), act);
            if (btn != null) UiKit.Place(btn, new Vector2(0f, 1f), new Vector2(0f, 1f), pos, new Vector2(84f, 16f));
        }

        void LateUpdate()
        {
            if (_areaOn) Refresh();
        }

        public void Refresh()
        {
            var chart = AreaCharts.Current;
            if (CampMap.IsOn) { AreaCharts.UseCamp(); chart = AreaCharts.Current; }
            if (chart == null || chart.tex == null)
            {
                if (_title != null) _title.text = "";
                return;
            }
            float worldW = chart.half.x * 2f;
            float worldH = chart.half.y * 2f;
            _scale = Mathf.Max(1, Mathf.FloorToInt(Mathf.Min(400f / worldW, 250f / worldH)));
            _tex.texture = chart.tex;
            _mapRt.sizeDelta = new Vector2(worldW, worldH) * _scale * UiKit.Px;
            if (_title != null) _title.text = chart.title;
            RefreshLegend(chart);
            var hero = GameObject.FindGameObjectWithTag("Player");
            if (hero != null && _hero != null)
            {
                Vector2 p = hero.transform.position;
                float x = (p.x - chart.Min.x) * _scale;
                float y = (p.y - chart.Min.y) * _scale;
                _hero.rectTransform.anchoredPosition = new Vector2(Mathf.Round(x), Mathf.Round(y)) * UiKit.Px;
                var combat = hero.GetComponent<PlayerCombat>();
                _hero.rectTransform.localEulerAngles = new Vector3(0f, 0f, -AreaMapMath.FacingAngle(combat != null ? combat.Facing : Vector2.down));
            }
            int chests = Count<FieldChest>(chart, c => c.Status != "EMPTY");
            int nodes = Count<GatherNode>(chart, n => !n.Depleted);
            if (_legend != null)
                _legend.text = Loc.T("LEGEND") + "\n" + Loc.T("CHEST") + " x" + chests + "\n" + Loc.T("RESOURCE") + " x" + nodes;
            if (_track != null)
                _track.text = Loc.T("TRACKING") + "\n" + (AreaTrack.FlagHere(chart.id) ? Loc.T("FLAG") : AreaTrack.BossTracked ? "Boss" : "-");
        }

        static int Count<T>(AreaChart chart, System.Func<T, bool> ok) where T : Behaviour
        {
            int n = 0;
            var all = FindObjectsByType<T>(FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                if (!all[i].isActiveAndEnabled || !ok(all[i])) continue;
                Vector2 p = all[i].transform.position;
                if (p.x < chart.Min.x || p.x > chart.Max.x || p.y < chart.Min.y || p.y > chart.Max.y) continue;
                n++;
            }
            return n;
        }

        public void OnPointerClick(PointerEventData eventData) => Plant(eventData);

        public void Plant(PointerEventData eventData)
        {
            var chart = AreaCharts.Current;
            if (chart == null || _mapRt == null) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_mapRt, eventData.position, null, out var local)) return;
            float uiX = local.x / UiKit.Px + _mapRt.sizeDelta.x / UiKit.Px * 0.5f;
            float uiY = local.y / UiKit.Px + _mapRt.sizeDelta.y / UiKit.Px * 0.5f;
            var world = new Vector2(chart.Min.x + uiX / _scale, chart.Min.y + uiY / _scale);
            AreaTrack.PlaceFlag(chart.id, AreaCharts.NearestWalkable(chart, world));
            Refresh();
        }
    }

    public class AreaMapClick : MonoBehaviour, IPointerClickHandler
    {
        public AreaMapPanel panel;
        public void OnPointerClick(PointerEventData eventData) { if (panel != null) panel.Plant(eventData); }
    }
}
