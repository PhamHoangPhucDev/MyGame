using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>EditMode checks for the v2 outdoor maps and the CampMap features they use.
    /// Run: GameplayPrototype.OutdoorMapsV2Tests.Run() (through script run; it bakes whole maps).</summary>
    public static class OutdoorMapsV2Tests
    {
        // 20×14 cells, no cliff; the Volcanic kit supplies the art.
        const string Kit = "Volcanic";
        const string Bare = "{\"size\":[320,224],\"cliff\":false}";
        const string Lava = "{\"kind\":\"lava\",\"ell\":[160,112,40,30]}";

        public static string Run()
        {
            CampUnchanged();
            NoCliffWhenOff();
            ZonesPaint();
            PathDoesNotCrossBlockers();
            BlockersCoverBlockedCells();
            BridgeOpensBlocker();
            BorderBoxes();
            MinimapKnowsNewKinds();
            FlatsAreBakedNotSpawned();
            return "PASS";
        }

        static void CampUnchanged()
        {
            var t = typeof(CampMap);
            var go = new GameObject("fp");
            var map = go.AddComponent<CampMap>();
            t.GetMethod("Build", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(map, new object[] { false });
            var buf = (Color32[])t.GetField("_buf", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(map);
            ulong h = 1469598103934665603UL;
            foreach (var c in buf) { h ^= (ulong)(c.r | c.g << 8 | c.b << 16 | c.a << 24); h *= 1099511628211UL; }
            int kids = go.transform.childCount;
            Object.DestroyImmediate(go);
            t.GetMethod("ClearOwned", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { true });
            Check(h.ToString("x") == "d5654bbcc5df52f9" && kids == 2571, "camp unchanged hash=" + h.ToString("x") + " children=" + kids);
        }

        static void NoCliffWhenOff()
        {
            var s = Bake(Bare);
            Check(System.Array.IndexOf(s.kinds, "Plateau") < 0 && System.Array.IndexOf(s.kinds, "Cliff") < 0, "no cliff cells");
            Check(s.nx == 20 && s.ny == 14 && s.kinds.Length == 280, "small size");
        }

        static void ZonesPaint()
        {
            var s = Bake(With(Bare, "\"zones\":[" + Lava + ",{\"kind\":\"deep\",\"poly\":[[0,0],[64,0],[64,64],[0,64]]},{\"kind\":\"shallow\",\"path\":[[0,200],[320,200]],\"w\":32}]"));
            Check(s.kinds[Cell(10, 7)] == "Lava", "lava ell " + s.kinds[Cell(10, 7)]);
            Check(s.kinds[Cell(1, 1)] == "Deep", "deep poly " + s.kinds[Cell(1, 1)]);
            Check(s.kinds[Cell(5, 12)] == "Shallow", "shallow path " + s.kinds[Cell(5, 12)]);
        }

        static void PathDoesNotCrossBlockers()
        {
            var s = Bake(With(Bare, "\"zones\":[" + Lava + "],\"paths\":[{\"p\":[[0,112],[320,112]],\"w\":32}]"));
            Check(s.kinds[Cell(10, 7)] == "Lava" && s.kinds[Cell(2, 7)] == "Dirt", "path over lava " + s.kinds[Cell(10, 7)] + "/" + s.kinds[Cell(2, 7)]);
        }

        static void BlockersCoverBlockedCells()
        {
            var s = Bake(With(Bare, "\"zones\":[" + Lava + ",{\"kind\":\"void\",\"ell\":[280,40,40,30]}]"));
            int blocked = 0;
            for (int i = 0; i < s.kinds.Length; i++)
            {
                var at = Centre(i);
                bool block = s.kinds[i] == "Lava" || s.kinds[i] == "Deep" || s.kinds[i] == "Void";
                if (block)
                {
                    blocked++;
                    Check(Covered(s, at), "blocked cell covered " + i + " " + s.kinds[i]);
                }
                else if (s.kinds[i] == "Grass" || s.kinds[i] == "Dirt")
                {
                    Check(!Covered(s, at), "open cell free " + i + " " + s.kinds[i]);
                }
            }
            Check(blocked > 0, "some cells blocked");
        }

        static void BridgeOpensBlocker()
        {
            var s = Bake(With(Bare, "\"zones\":[" + Lava + "],\"bridges\":[{\"x0\":120,\"x1\":200,\"y0\":104,\"y1\":120,\"hor\":true}]"));
            Check(s.kinds[Cell(10, 7)] == "Lava" && !Covered(s, Centre(Cell(10, 7))), "bridge opens lava");
            Check(Covered(s, Centre(Cell(10, 5))), "lava off the bridge still blocks");
        }

        static void BorderBoxes()
        {
            var s = Bake(With(Bare, "\"border\":true"));
            Check(s.blockers.Count == 4, "four border boxes " + s.blockers.Count);
            Check(Covered(s, new Vector2(-0.5f, -7f)) && Covered(s, new Vector2(20.5f, -7f))
                && Covered(s, new Vector2(10f, 0.5f)) && Covered(s, new Vector2(10f, -14.5f)), "border on all sides");
            Check(!Covered(s, new Vector2(10f, -7f)), "border leaves the inside open");
            Check(Bake(Bare).blockers.Count == 0, "no border unless asked");
        }

        static void MinimapKnowsNewKinds()
        {
            var s = Bake(With(Bare, "\"zones\":[" + Lava + ",{\"kind\":\"sand\",\"ell\":[60,170,30,20]}]"));
            Check(s.kinds[Cell(3, 10)] == "Sand" && !s.blocked[Cell(3, 10)], "sand open");
            Check(s.blocked[Cell(10, 7)], "lava blocked on the minimap");
        }

        static void FlatsAreBakedNotSpawned()
        {
            var s0 = Bake(Bare);
            var s1 = Bake(With(Bare, "\"flats\":[{\"flat\":\"Decals\",\"f\":4,\"x\":160,\"y\":112}]"));
            Check(s1.flats == 1 && s1.objects == s0.objects && s1.missing == s0.missing, "flat baked, no object flats=" + s1.flats + " objects=" + s1.objects + "/" + s0.objects);
            var s2 = Bake(With(Bare, "\"flats\":[{\"flat\":\"NoSuchArt\",\"x\":160,\"y\":112}]"));
            Check(s2.flats == 0 && s2.missing == s0.missing + 1, "missing flat counted");
        }

        // ---- helpers ----

        static CampMap.MapStats Bake(string json)
        {
            Check(CampMap.BakeStats(Kit, json, out var s), "bake refused (map live?)");
            return s;
        }

        static string With(string json, string keys) => json.Substring(0, json.Length - 1) + "," + keys + "}";

        static int Cell(int cx, int cy) => cy * 20 + cx;

        static Vector2 Centre(int cell) => new Vector2(cell % 20 + 0.5f, -(cell / 20) - 0.5f);

        static bool Covered(CampMap.MapStats s, Vector2 p)
        {
            for (int i = 0; i < s.blockers.Count; i++)
                if (s.blockers[i].Contains(p)) return true;
            return false;
        }

        static void Check(bool ok, string name)
        {
            if (!ok) throw new System.Exception("OutdoorMapsV2Tests " + name);
        }
    }
}
