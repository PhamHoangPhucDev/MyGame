using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>World map, look only: one continent with the village in the middle and the six outdoor maps round it.
    /// Locked maps sit under mist. Picking a map shows its real layout in small, its grounds, boss and what unlocks it.
    /// There is no travel button: travel is NPC Map's job.</summary>
    public class WorldAtlasPanel : MonoBehaviour, IPointerClickHandler
    {
        const string Art = "UI/MapTravel/Atlas/";
        const float MapW = 408f, MapH = 308f;

        // Same order and centres as the approved continent art (Docs/WorldArt/MapTravel/tools/Atlas.cs), y down.
        static readonly string[] Ids = { "Village", "Camp", "Tropical", "Frozen", "Volcanic", "Aquatic", "Sky" };
        static readonly string[] Names = { "LÀNG", "GOBLIN CAMP", "TROPICAL", "FROZEN", "VOLCANIC", "AQUATIC", "SKY" };
        static readonly Vector2[] Centre =
        {
            new Vector2(204, 160), new Vector2(112, 128), new Vector2(104, 226), new Vector2(196, 58),
            new Vector2(304, 150), new Vector2(232, 252), new Vector2(330, 52),
        };

        static WorldAtlasPanel _one;
        RectTransform _map, _thumbHost;
        Image _thumb;
        readonly List<Image> _fog = new List<Image>();
        readonly List<Image> _locks = new List<Image>();
        readonly List<Text> _pins = new List<Text>();
        Text _name, _state, _body;
        int _sel;

        public static bool IsOpen => _one != null && _one.gameObject.activeSelf;
        public static bool HasTravelButton => false;
        public static string DetailText => _one != null && _one._body != null ? _one._name.text + "\n" + _one._state.text + "\n" + _one._body.text : "";
        public static Sprite ThumbShown => _one != null && _one._thumb != null && _one._thumb.enabled ? _one._thumb.sprite : null;

        public static void Open()
        {
            if (_one == null)
            {
                var canvas = UiKit.Canvas("WorldAtlas", 455);
                _one = canvas.gameObject.AddComponent<WorldAtlasPanel>();
                _one.Build(canvas.transform);
            }
            _one.gameObject.SetActive(true);
            _one.Apply();
            _one.Pick(_one.HereIndex());
        }

        public static void Close()
        {
            if (_one != null) _one.gameObject.SetActive(false);
        }

        public static void Select(string id)
        {
            if (_one == null) return;
            int i = System.Array.IndexOf(Ids, id);
            if (i >= 0) _one.Pick(i);
        }

        static bool Locked(int i)
        {
            if (i <= 0) return false;
            return TravelDialog.Locked(i - 1);
        }

        int HereIndex()
        {
            if (!CampMap.IsOn) return 0;
            int i = System.Array.IndexOf(Ids, CampMap.LiveId);
            return i < 0 ? 0 : i;
        }

        void Build(Transform parent)
        {
            var dim = UiKit.Rect(parent, "Dim");
            dim.anchorMin = Vector2.zero;
            dim.anchorMax = Vector2.one;
            dim.offsetMin = dim.offsetMax = Vector2.zero;
            dim.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);

            var panel = UiKit.Panel(parent, "Panel", "UI_Panel_Main", true);
            UiKit.Place(panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -8f), new Vector2(628f, 336f));
            var title = UiKit.Label(panel.transform, "Title", "BẢN ĐỒ THẾ GIỚI", 8, new Color32(0xF2, 0xD8, 0x4A, 0xFF), TextAnchor.MiddleLeft);
            UiKit.Place(title, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12f, -8f), new Vector2(200f, 12f));
            var close = UiKit.Button(panel.transform, "Close", "Secondary", "ĐÓNG", new Vector2(60f, 14f), () => AreaMapPanel.CloseAll());
            UiKit.Place(close, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-10f, -6f), new Vector2(60f, 14f));

            var mapImg = UiKit.Rect(panel.transform, "Map").gameObject.AddComponent<Image>();
            mapImg.sprite = Resources.Load<Sprite>(Art + "Atlas_Continent");
            mapImg.raycastTarget = true;
            UiKit.Place(mapImg, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(10f, -22f), new Vector2(MapW, MapH));
            _map = mapImg.rectTransform;
            mapImg.gameObject.AddComponent<AtlasClick>().panel = this;

            for (int i = 0; i < Ids.Length; i++)
            {
                var fog = new GameObject("Fog_" + Ids[i], typeof(RectTransform)).AddComponent<Image>();
                fog.transform.SetParent(_map, false);
                fog.sprite = i == 0 ? null : Resources.Load<Sprite>(Art + "Fog_" + Ids[i]);
                fog.raycastTarget = false;
                var fr = fog.rectTransform;
                fr.anchorMin = Vector2.zero;
                fr.anchorMax = Vector2.one;
                fr.offsetMin = fr.offsetMax = Vector2.zero;
                fog.enabled = false;
                _fog.Add(fog);
            }
            for (int i = 0; i < Ids.Length; i++)
            {
                var at = new Vector2(Centre[i].x, -Centre[i].y);
                var pin = UiKit.Label(_map, "Pin_" + Ids[i], Names[i], 8, new Color32(0xF4, 0xF4, 0xF0, 0xFF), TextAnchor.MiddleCenter);
                UiKit.Place(pin, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), at, new Vector2(90f, 12f));
                WorldLabelsCanvas.ApplyPixelOutline(pin, new Color32(0x14, 0x10, 0x18, 0xFF));
                _pins.Add(pin);
                var lk = UiKit.Icon(_map, "UI_Icon_Lock", new Vector2(0f, 1f), at + new Vector2(0f, 12f), 12f);
                _locks.Add(lk);
            }

            var side = UiKit.Panel(panel.transform, "Side", "UI_Panel_Inset");
            UiKit.Place(side, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-10f, -22f), new Vector2(194f, 308f));
            _name = UiKit.Label(side.transform, "Name", "", 8, new Color32(0xF2, 0xD8, 0x4A, 0xFF), TextAnchor.MiddleLeft);
            UiKit.Place(_name, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(7f, -6f), new Vector2(180f, 12f));
            _thumbHost = UiKit.Rect(side.transform, "ThumbHost");
            UiKit.Place(_thumbHost, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(7f, -20f), new Vector2(180f, 126f));
            _thumb = _thumbHost.gameObject.AddComponent<Image>();
            _thumb.raycastTarget = false;
            _state = UiKit.Label(side.transform, "State", "", 8, new Color32(0x7E, 0xD6, 0x7E, 0xFF), TextAnchor.UpperLeft);
            UiKit.Place(_state, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(7f, -150f), new Vector2(180f, 22f));
            _body = UiKit.Label(side.transform, "Body", "", 8, new Color32(0xF4, 0xF4, 0xF0, 0xFF), TextAnchor.UpperLeft);
            UiKit.Place(_body, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(7f, -174f), new Vector2(180f, 130f));
        }

        void Apply()
        {
            for (int i = 0; i < Ids.Length; i++)
            {
                bool locked = Locked(i);
                _fog[i].enabled = locked && _fog[i].sprite != null;
                _locks[i].gameObject.SetActive(locked);
                _pins[i].color = locked ? new Color32(0x8A, 0x90, 0x9C, 0xFF) : new Color32(0xF4, 0xF4, 0xF0, 0xFF);
            }
        }

        public void OnPointerClick(PointerEventData e) => ClickAt(e);

        public void ClickAt(PointerEventData e)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_map, e.position, e.pressEventCamera, out var local)) return;
            var px = new Vector2(local.x / UiKit.Px + MapW * _map.pivot.x, MapH * (1f - _map.pivot.y) - local.y / UiKit.Px);
            int best = 0;
            float bd = float.MaxValue;
            for (int i = 0; i < Centre.Length; i++)
            {
                float d = Vector2.Distance(px, Centre[i]);
                if (d < bd) { bd = d; best = i; }
            }
            Pick(best);
        }

        void Pick(int i)
        {
            _sel = i;
            for (int k = 0; k < _pins.Count; k++)
                if (!Locked(k)) _pins[k].color = k == i ? new Color32(0xF2, 0xD8, 0x4A, 0xFF) : new Color32(0xF4, 0xF4, 0xF0, 0xFF);
            _name.text = Names[i];
            for (int c = _thumbHost.childCount - 1; c >= 0; c--) Destroy(_thumbHost.GetChild(c).gameObject);
            var sb = new StringBuilder();
            if (i == 0)
            {
                _thumb.enabled = false;
                _state.text = "AN TOÀN";
                _state.color = new Color32(0x7E, 0xD6, 0x7E, 0xFF);
                sb.Append("CỬA HÀNG, THỢ RÈN, NHÀ.\nGẶP NPC BẢN ĐỒ ĐỂ ĐI CÁC MAP.");
                _body.text = sb.ToString();
                return;
            }
            string id = Ids[i];
            var thumb = Resources.Load<Sprite>(Art + "Thumb_" + id);
            _thumb.sprite = thumb;
            _thumb.enabled = thumb != null;
            bool locked = Locked(i);
            _thumb.color = locked ? new Color(0.55f, 0.55f, 0.6f, 1f) : Color.white;
            var grounds = MapGrounds.For(id);
            float tw = thumb != null ? thumb.texture.width : 200f, th = thumb != null ? thumb.texture.height : 140f;
            Vector2 Ui(Vector2 world) => new Vector2(world.x / tw * 180f, (1f + world.y / th) * 126f);
            foreach (var g in grounds) Mark(MapHeads.Get(g.mob), Ui(g.world), 9f);
            bool hasBoss = MapGrounds.Boss(id, out var boss);
            if (hasBoss) Mark(UiKit.Get("UI_Map_Boss"), Ui(boss.world), 9f);

            if (locked)
            {
                _state.text = id == "Camp" ? "HÃY MỞ GOBLIN CAMP TRƯỚC." : ExploreRegion.LockText(WorldFoundation.FindField("zone_field_" + id.ToLowerInvariant()).regionId).ToUpperInvariant();
                _state.color = new Color32(0xE0, 0x48, 0x48, 0xFF);
            }
            else
            {
                _state.text = "ĐÃ MỞ — GẶP NPC BẢN ĐỒ ĐỂ ĐI";
                _state.color = new Color32(0x7E, 0xD6, 0x7E, 0xFF);
            }
            sb.Append("BÃI TRAIN:\n");
            foreach (var line in Grouped(grounds)) sb.Append(" ").Append(line).Append('\n');
            if (hasBoss) sb.Append("BOSS: ").Append(boss.mob).Append('\n');
            sb.Append("TÀI NGUYÊN: ").Append(Resources_(id));
            _body.text = sb.ToString();
        }

        // One line per mob kind: "Dryad Lv 4-6 x7" (x = how many grounds).
        public static List<string> Grouped(List<MapGround> grounds)
        {
            var order = new List<string>();
            var agg = new Dictionary<string, (int min, int max, int n)>();
            foreach (var g in grounds)
            {
                if (!agg.TryGetValue(g.mob, out var a)) { order.Add(g.mob); a = (g.minLv, g.maxLv, 0); }
                agg[g.mob] = (Mathf.Min(a.min, g.minLv), Mathf.Max(a.max, g.maxLv), a.n + 1);
            }
            var lines = new List<string>();
            foreach (var m in order)
            {
                var a = agg[m];
                lines.Add(MapGrounds.Label(new MapGround { mob = m, minLv = a.min, maxLv = a.max }) + " x" + a.n);
            }
            return lines;
        }

        static string Resources_(string id)
        {
            if (id == "Camp") return "Wood, Hide";
            string zone = "zone_field_" + id.ToLowerInvariant();
            var list = new List<string>();
            foreach (var n in WorldFoundation.FieldNodes) { string r = n.displayName.Replace(" Node", ""); if (n.zoneId == zone && !list.Contains(r)) list.Add(r); }
            return list.Count == 0 ? "-" : string.Join(", ", list);
        }

        void Mark(Sprite s, Vector2 at, float size)
        {
            if (s == null) return;
            var img = new GameObject("Mark", typeof(RectTransform)).AddComponent<Image>();
            img.transform.SetParent(_thumbHost, false);
            img.sprite = s;
            img.raycastTarget = false;
            var r = img.rectTransform;
            r.anchorMin = r.anchorMax = Vector2.zero;
            r.pivot = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = new Vector2(Mathf.Round(at.x), Mathf.Round(at.y)) * UiKit.Px;
            r.sizeDelta = new Vector2(size, size) * UiKit.Px;
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame) AreaMapPanel.CloseAll();
        }
    }

    public class AtlasClick : MonoBehaviour, IPointerClickHandler
    {
        public WorldAtlasPanel panel;
        public void OnPointerClick(PointerEventData e) { if (panel != null) panel.ClickAt(e); }
    }
}
