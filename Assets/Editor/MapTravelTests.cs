using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Checks for the map and travel work (grounds, heads, walk paths, travel, atlas).
    /// Run: GameplayPrototype.MapTravelTests.Run() through script run. Play checks are separate methods.</summary>
    public static class MapTravelTests
    {
        static readonly Dictionary<string, string> Boss = new Dictionary<string, string>
        {
            { "Tropical", "Vine Warden" }, { "Frozen", "Frost Colossus" }, { "Volcanic", "Magma Titan" },
            { "Aquatic", "Coral Titan" }, { "Sky", "Storm Titan" },
        };

        public static string Run()
        {
            GroundsPerMap();
            PxToWorld();
            HeadsExist();
            return "PASS";
        }

        static void GroundsPerMap()
        {
            foreach (var kv in Boss)
            {
                var list = MapGrounds.For(kv.Key);
                Check(list.Count >= 12 && list.Count <= 15, "grounds " + kv.Key + " " + list.Count);
                foreach (var g in list)
                {
                    Check(g.count >= 4 && g.count <= 6, "count " + kv.Key + " " + g.count);
                    Check(g.minLv <= g.maxLv, "lv " + kv.Key + " " + g.minLv + ">" + g.maxLv);
                    Check(!string.IsNullOrEmpty(g.mob) && g.mob != kv.Value, "mob " + kv.Key + " " + g.mob);
                    string label = MapGrounds.Label(g);
                    Check(Regex.IsMatch(label, @"^.+ Lv \d+(-\d+)?$"), "label " + label);
                    Check(label.StartsWith(g.mob + " Lv " + g.minLv), "label start " + label);
                }
            }
            Check(MapGrounds.For("Nope").Count == 0, "unknown map has no grounds");
            var one = new MapGround { mob = "Goblin", minLv = 3, maxLv = 3, count = 4 };
            Check(MapGrounds.Label(one) == "Goblin Lv 3", "single level label " + MapGrounds.Label(one));
            one.maxLv = 5;
            Check(MapGrounds.Label(one) == "Goblin Lv 3-5", "range label " + MapGrounds.Label(one));
        }

        static void PxToWorld()
        {
            Check(CampMap.PxToWorld(new Vector2(32f, 48f)) == new Vector2(2f, -3f), "px to world " + CampMap.PxToWorld(new Vector2(32f, 48f)));
            Check(CampMap.CellToWorld(7, 9) == new Vector2(7.5f, -9.5f), "cell to world " + CampMap.CellToWorld(7, 9));
        }

        static void HeadsExist()
        {
            foreach (var map in new[] { "Camp", "Tropical", "Frozen", "Volcanic", "Aquatic", "Sky" })
                foreach (var g in MapGrounds.For(map))
                {
                    if (g.mob == "Pixie") continue;
                    var s = MapHeads.Get(g.mob);
                    Check(s != null && s.name != "Head_Unknown", "head " + map + " " + g.mob);
                }
            var u = MapHeads.Get("Xyz");
            Check(u != null && u.name == "Head_Unknown", "unknown head");
        }

        static void Check(bool ok, string name)
        {
            if (!ok) throw new System.Exception("MapTravelTests " + name);
        }
    }
}
