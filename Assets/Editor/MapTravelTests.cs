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
            BossPerMap();
            AtlasThumbsBaked();
            StraightPath();
            WallDetour();
            NoCornerCut();
            NoPathReturnsNull();
            PathToBlockedTargetUsesNearestOpen();
            return "PASS";
        }

        static List<Vector2Int> Path(bool[] b, int n, Vector2Int a, Vector2Int z) => AutoWalk.FindPath(b, n, n, a, z);

        static void NoBlocked(List<Vector2Int> p, bool[] b, int n, string name)
        {
            foreach (var c in p) Check(!b[c.y * n + c.x], name + " stepped on blocked " + c);
            for (int i = 1; i < p.Count; i++)
                Check(Mathf.Abs(p[i].x - p[i - 1].x) <= 1 && Mathf.Abs(p[i].y - p[i - 1].y) <= 1, name + " jump " + p[i - 1] + "->" + p[i]);
        }

        static void StraightPath()
        {
            var b = new bool[100];
            var p = Path(b, 10, new Vector2Int(0, 0), new Vector2Int(9, 0));
            Check(p != null && p.Count == 10, "straight count " + (p == null ? -1 : p.Count));
            foreach (var c in p) Check(c.y == 0, "straight row " + c);
        }

        static void WallDetour()
        {
            var b = new bool[100];
            for (int y = 0; y <= 8; y++) b[y * 10 + 5] = true;
            var p = Path(b, 10, new Vector2Int(0, 0), new Vector2Int(9, 0));
            Check(p != null && p[p.Count - 1] == new Vector2Int(9, 0), "detour reaches");
            NoBlocked(p, b, 10, "detour");
            Check(p.Exists(c => c.x == 5 && c.y == 9), "detour goes round the wall end");
        }

        static void NoCornerCut()
        {
            var b = new bool[100];
            b[0 * 10 + 1] = true;
            b[1 * 10 + 0] = true;
            b[1 * 10 + 2] = true;
            var p = Path(b, 10, new Vector2Int(0, 0), new Vector2Int(5, 5));
            Check(p == null, "boxed-in corner must not slip out diagonally");
        }

        static void NoPathReturnsNull()
        {
            var b = new bool[100];
            for (int i = 0; i < 10; i++) { b[3 * 10 + i] = true; }
            Check(Path(b, 10, new Vector2Int(0, 0), new Vector2Int(0, 9)) == null, "walled off target");
        }

        static void PathToBlockedTargetUsesNearestOpen()
        {
            var b = new bool[100];
            b[5 * 10 + 5] = true;
            var p = Path(b, 10, new Vector2Int(0, 5), new Vector2Int(5, 5));
            Check(p != null, "blocked target gets a path");
            var end = p[p.Count - 1];
            Check(!b[end.y * 10 + end.x] && Mathf.Abs(end.x - 5) <= 1 && Mathf.Abs(end.y - 5) <= 1, "ends next to blocked target " + end);
            NoBlocked(p, b, 10, "near");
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

        static void AtlasThumbsBaked()
        {
            foreach (var p in TravelDialog.Places)
            {
                var s = Resources.Load<Sprite>("UI/MapTravel/Atlas/Thumb_" + p.id);
                Check(s != null, "thumb " + p.id);
                bool field = p.id != "Camp";
                Check(!field || (s.texture.width == 200 && s.texture.height == 140), "thumb size " + p.id + " " + s.texture.width + "x" + s.texture.height);
                if (field) Check(Resources.Load<Sprite>("UI/MapTravel/Atlas/Fog_" + p.id) != null, "fog " + p.id);
            }
            Check(Resources.Load<Sprite>("UI/MapTravel/Atlas/Fog_Camp") != null, "fog Camp");
            Check(Resources.Load<Sprite>("UI/MapTravel/Atlas/Atlas_Continent") != null, "continent");
        }

        static void BossPerMap()
        {
            foreach (var kv in Boss)
            {
                Check(MapGrounds.Boss(kv.Key, out var b), "boss found " + kv.Key);
                Check(b.mob == kv.Value && b.count == 1, "boss " + kv.Key + " " + b.mob);
            }
            Check(!MapGrounds.Boss("Nope", out _), "no boss for unknown map");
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
