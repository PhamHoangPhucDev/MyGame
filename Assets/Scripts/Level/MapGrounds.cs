using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>One training ground: the mobs that share a leash home in a map layout.</summary>
    public struct MapGround
    {
        public Vector2 world;
        public string mob;
        public int minLv, maxLv, count;
    }

    /// <summary>Training grounds read from an outdoor map's layout. Bosses are left out.</summary>
    public static class MapGrounds
    {
        static readonly Regex MobRx = new Regex(
            "\"mob\"\\s*:\\s*\"([^\"]+)\"\\s*,\\s*\"sheet\"\\s*:\\s*\"[^\"]+\"\\s*,\\s*\"x\"\\s*:\\s*(-?\\d+)\\s*,\\s*\"y\"\\s*:\\s*(-?\\d+)\\s*,\\s*\"lv\"\\s*:\\s*(\\d+)\\s*,\\s*\"boss\"\\s*:\\s*(true|false)\\s*,\\s*\"home\"\\s*:\\s*\\[\\s*(-?\\d+)\\s*,\\s*(-?\\d+)");

        static readonly Dictionary<string, List<MapGround>> Cache = new Dictionary<string, List<MapGround>>();

        public static List<MapGround> For(string mapId)
        {
            if (string.IsNullOrEmpty(mapId)) return new List<MapGround>();
            if (Cache.TryGetValue(mapId, out var hit)) return hit;
            var list = new List<MapGround>();
            var def = OutdoorMaps.Find(mapId);
            string text = !string.IsNullOrEmpty(def.layoutRes) ? Resources.Load<TextAsset>(def.layoutRes)?.text : null;
            if (!string.IsNullOrEmpty(text))
            {
                var order = new List<Vector2>();
                var byHome = new Dictionary<Vector2, (string mob, int top, int min, int max, int n)>();
                foreach (Match m in MobRx.Matches(text))
                {
                    if (m.Groups[5].Value == "true") continue;
                    string mob = m.Groups[1].Value;
                    int lv = int.Parse(m.Groups[4].Value, CultureInfo.InvariantCulture);
                    var home = new Vector2(float.Parse(m.Groups[6].Value, CultureInfo.InvariantCulture), float.Parse(m.Groups[7].Value, CultureInfo.InvariantCulture));
                    if (!byHome.TryGetValue(home, out var g))
                    {
                        order.Add(home);
                        g = (mob, lv, lv, lv, 0);
                    }
                    if (lv > g.top) { g.mob = mob; g.top = lv; }
                    g.min = Mathf.Min(g.min, lv);
                    g.max = Mathf.Max(g.max, lv);
                    g.n++;
                    byHome[home] = g;
                }
                foreach (var home in order)
                {
                    var g = byHome[home];
                    list.Add(new MapGround { world = CampMap.PxToWorld(home), mob = g.mob, minLv = g.min, maxLv = g.max, count = g.n });
                }
            }
            Cache[mapId] = list;
            return list;
        }

        /// <summary>The map's region boss from the layout's "boss" key; false when the map has none.</summary>
        public static bool Boss(string mapId, out MapGround boss)
        {
            boss = default;
            if (string.IsNullOrEmpty(mapId)) return false;
            var def = OutdoorMaps.Find(mapId);
            string text = !string.IsNullOrEmpty(def.layoutRes) ? Resources.Load<TextAsset>(def.layoutRes)?.text : null;
            if (string.IsNullOrEmpty(text)) return false;
            var data = ExploreLayout.Parse(text);
            if (data == null) return false;
            var b = data.boss;
            if (!b.present || string.IsNullOrEmpty(b.mob)) return false;
            boss = new MapGround { world = CampMap.PxToWorld(b.px), mob = b.mob, minLv = b.lv, maxLv = b.lv, count = 1 };
            return true;
        }

        public static string Label(MapGround g) => g.minLv == g.maxLv ? g.mob + " Lv " + g.minLv : g.mob + " Lv " + g.minLv + "-" + g.maxLv;
    }
}
