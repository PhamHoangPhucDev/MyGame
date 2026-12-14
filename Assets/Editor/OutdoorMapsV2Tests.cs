using System.Collections.Generic;
using System.Linq;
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
            LandingStopsBeforeLava();
            BorderBoxes();
            MinimapKnowsNewKinds();
            FlatsAreBakedNotSpawned();
            TallGrassRate();
            CleanEdgesRoundCorners();
            var baked = new Dictionary<string, CampMap.MapStats>();
            foreach (var d in Done) MapContract(d.map, d.prefix, d.strictArt, baked);
            return "PASS";
        }

        // Maps already rebuilt as v2. strictArt turns on missing == 0 and own-art once the map's kit is drawn.
        static readonly (string map, string prefix, bool strictArt)[] Done =
        {
            ("Tropical", "trop_", true),
            ("Frozen", "frost_", true),
            ("Volcanic", "volc_", true),
            ("Aquatic", "aqua_", true),
            ("Sky", "sky_", true),
        };

        // The boss and its gear stay as they were before v2.
        static readonly Dictionary<string, (string mob, string gear)> Boss = new Dictionary<string, (string, string)>
        {
            { "Tropical", ("Vine Warden", "trop_warden_charm") },
            { "Frozen", ("Frost Colossus", "frost_boss_mail") },
            { "Volcanic", ("Magma Titan", "volc_boss_blade") },
            { "Aquatic", ("Coral Titan", "aqua_boss_pearl") },
            { "Sky", ("Storm Titan", "sky_boss_plate") },
        };

        static void MapContract(string map, string prefix, bool strictArt, Dictionary<string, CampMap.MapStats> baked)
        {
            Check(CampMap.BakeStats(map, null, out var s), "bake " + map);
            Check(s.nx == 200 && s.ny == 140, "size " + map + " " + s.nx + "x" + s.ny);
            Check(s.open >= 0.5f, "open ground " + map + " " + s.open);
            Check(s.objects <= 3500, "objects " + map + " " + s.objects);
            Check(s.ms <= 2000, "bake ms " + map + " " + s.ms);
            if (strictArt) Check(s.missing == 0, "missing art " + map + " " + s.missing);

            string text = Resources.Load<TextAsset>(OutdoorMaps.Find(map).layoutRes).text;
            int Cell(Vector2 px) => Mathf.Clamp((int)(px.y / 16f), 0, s.ny - 1) * s.nx + Mathf.Clamp((int)(px.x / 16f), 0, s.nx - 1);
            bool OnBlocked(Vector2 px) => s.blocked[Cell(px)];

            var pm = System.Text.RegularExpressions.Regex.Match(text, "\"portal\"\\s*:\\s*\\[\\s*(\\d+)\\s*,\\s*(\\d+)");
            var portal = new Vector2(float.Parse(pm.Groups[1].Value), float.Parse(pm.Groups[2].Value));
            Check(!OnBlocked(portal), "portal open " + map);

            var homes = new Dictionary<Vector2, List<int>>();
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(text,
                "\"mob\"\\s*:\\s*\"[^\"]+\"\\s*,\\s*\"sheet\"\\s*:\\s*\"[^\"]+\"\\s*,\\s*\"x\"\\s*:\\s*(-?\\d+)\\s*,\\s*\"y\"\\s*:\\s*(-?\\d+)\\s*,\\s*\"lv\"\\s*:\\s*(\\d+)\\s*,\\s*\"boss\"\\s*:\\s*(true|false)\\s*,\\s*\"home\"\\s*:\\s*\\[\\s*(-?\\d+)\\s*,\\s*(-?\\d+)"))
            {
                var at = new Vector2(float.Parse(m.Groups[1].Value), float.Parse(m.Groups[2].Value));
                Check(!OnBlocked(at), "mob open " + map + " " + at);
                if (m.Groups[4].Value == "true") continue;
                var home = new Vector2(float.Parse(m.Groups[5].Value), float.Parse(m.Groups[6].Value));
                if (!homes.TryGetValue(home, out var lv)) homes[home] = lv = new List<int>();
                lv.Add(int.Parse(m.Groups[3].Value));
            }
            Check(homes.Count >= 12 && homes.Count <= 15, "grounds " + map + " " + homes.Count);
            var keys = new List<Vector2>(homes.Keys);
            for (int i = 0; i < keys.Count; i++)
            {
                Check(homes[keys[i]].Count >= 4 && homes[keys[i]].Count <= 6, "mobs per ground " + map + " " + keys[i] + " " + homes[keys[i]].Count);
                for (int j = i + 1; j < keys.Count; j++)
                    Check(Vector2.Distance(keys[i], keys[j]) >= 240f, "grounds apart " + map + " " + keys[i] + " " + keys[j]);
            }

            var d = ExploreLayout.Parse(text);
            Check(d.secrets.Count == 10 && d.chests.Count == 10, "10 + 10 " + map);
            for (int i = 0; i < 10; i++)
            {
                string n = (i + 1).ToString("00");
                Check(d.secrets[i].id == prefix + "s" + n && d.secrets[i].chestId == prefix + "c" + n && d.chests[i].id == prefix + "c" + n, "same ids " + map + " " + n);
                Check(!OnBlocked(d.secrets[i].px) && !OnBlocked(d.chests[i].px), "secret/chest open " + map + " " + n);
            }
            Check(d.boss.present && d.boss.mob == Boss[map].mob && d.boss.gearId == Boss[map].gear, "boss kept " + map);
            Check(!OnBlocked(d.boss.px), "boss open " + map);
            float far = 0f, near = float.MaxValue;
            Vector2 farHome = default, nearHome = default;
            foreach (var h in keys)
            {
                float dist = Vector2.Distance(h, portal);
                if (dist > far) { far = dist; farHome = h; }
                if (dist < near) { near = dist; nearHome = h; }
            }
            Check(Vector2.Distance(d.boss.px, portal) > far, "boss farthest " + map);
            Check(homes[nearHome].Max() <= homes[farHome].Min(), "levels rise " + map);

            if (strictArt)
            {
                var rows = Resources.Load<TextAsset>(OutdoorMaps.Find(map).manifestRes).text.Split('\n');
                for (int i = 1; i < rows.Length; i++)
                    if (rows[i].Trim().Length > 0) Check(rows[i].StartsWith(map + "/"), "own art " + map + " " + rows[i].Split(',')[0]);
            }
            foreach (var other in baked)
            {
                int same = 0;
                for (int i = 0; i < s.kinds.Length; i++) if (s.kinds[i] == other.Value.kinds[i]) same++;
                Check(same < 0.6f * s.kinds.Length, "not a clone " + map + " vs " + other.Key + " " + same);
            }
            baked[map] = s;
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

        // A blink must not land the hero in lava or deep water, and a hero found inside one is pushed to open ground.
        static void LandingStopsBeforeLava()
        {
            var s = Bake(With(Bare, "\"zones\":[" + Lava + "]"));
            System.Func<Vector2, bool> lava = p => Covered(s, p);
            var from = new Vector2(4f, -7f);
            var end = CampMap.SafeLanding(from, new Vector2(10f, -7f), lava);
            Check(!lava(end) && !lava(end + Vector2.right * 0.3f) && end.x > from.x + 1f, "blink stops on the bank " + end);
            var open = new Vector2(2f, -7f);
            Check(CampMap.SafeLanding(from, open, lava) == open, "open blink untouched");
            Check(CampMap.NearestOpen(new Vector2(10f, -7f), lava, out var q) && !lava(q) && Vector2.Distance(q, new Vector2(10f, -7f)) < 4f, "stuck hero pushed out " + q);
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

        static void TallGrassRate()
        {
            var s0 = Bake(Bare);
            var s1 = Bake(With(Bare, "\"tallGrass\":0"));
            Check(s1.objects < s0.objects, "tallGrass 0 spawns none " + s1.objects + "/" + s0.objects);
        }

        static void CleanEdgesRoundCorners()
        {
            // one dirt cell (10,7) in grass; its top-left corner pixel shows whether the base square leaks
            const string dirt = "\"terrain\":{\"patches\":[{\"x\":168,\"y\":120,\"rx\":6,\"ry\":6}]},\"zones\":[{\"kind\":\"grass\",\"ell\":[168,120,90,70]}]";
            var hard = BakeGround(With(Bare, dirt));
            var soft = BakeGround(With(Bare, dirt + ",\"cleanEdges\":true"));
            Check(hard.kinds[Cell(10, 7)] == "Dirt" && hard.kinds[Cell(9, 7)] != "Dirt", "patch makes one dirt cell");
            Color32 dirtMean = Mean(hard, 165, 117, 6), grassMean = Mean(hard, 128, 96, 8);
            bool Grassy(CampMap.MapStats s) => Dist(s.ground[113 * 320 + 161], grassMean) < Dist(s.ground[113 * 320 + 161], dirtMean);
            Check(!Grassy(hard), "without cleanEdges the dirt cell stays square");
            Check(Grassy(soft), "cleanEdges rounds the dirt cell corner off");
        }

        // ---- helpers ----

        static CampMap.MapStats Bake(string json)
        {
            Check(CampMap.BakeStats(Kit, json, out var s), "bake refused (map live?)");
            return s;
        }

        static CampMap.MapStats BakeGround(string json)
        {
            Check(CampMap.BakeStats(Kit, json, out var s, true) && s.ground != null, "bake with ground refused");
            return s;
        }

        static Color32 Mean(CampMap.MapStats s, int x0, int y0, int n)
        {
            long r = 0, g = 0, b = 0;
            for (int y = y0; y < y0 + n; y++) for (int x = x0; x < x0 + n; x++) { var c = s.ground[y * s.nx * 16 + x]; r += c.r; g += c.g; b += c.b; }
            int k = n * n;
            return new Color32((byte)(r / k), (byte)(g / k), (byte)(b / k), 255);
        }

        static int Dist(Color32 a, Color32 b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);

        static string With(string json, string keys) => json.Substring(0, json.Length - 1) + "," + keys + "}";

        static int Cell(int cx, int cy) => cy * 20 + cx;

        static Vector2 Centre(int cell) => new Vector2(cell % 20 + 0.5f, -(cell / 20) - 0.5f);

        static bool Covered(CampMap.MapStats s, Vector2 p)
        {
            for (int i = 0; i < s.blockers.Count; i++)
                if (s.blockers[i].Contains(p)) return true;
            return false;
        }

        /// <summary>Play Mode, on a live map: on a big (200-cell) map every living mob (but `except`) more than 40 units from the hero
        /// has its EnemyController off and every one within 40 has it on; on Camp all stay on. Mobs within 2 units of the
        /// 40-unit line are skipped (they may have walked across it since the last 0.5 s check).</summary>
        public static string FarMobsSleep(EnemyController except = null)
        {
            var hero = GameObject.FindGameObjectWithTag("Player");
            Check(Application.isPlaying && CampMap.IsOn && hero != null, "FarMobsSleep needs a live map");
            bool big = CampMap.LiveId != "Camp";
            int far = 0, near = 0;
            foreach (var e in Object.FindObjectsByType<EnemyController>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (e == except) continue; // woken by a test hit: it stays awake for CampMap.WakeHold
                var hp = e.GetComponent<Health>();
                if (hp != null && hp.IsDead) continue;
                float d = Vector2.Distance(hero.transform.position, e.transform.position);
                if (Mathf.Abs(d - 40f) < 2f) continue;
                if (d > 40f) { far++; Check(e.enabled == !big, "FarMobsSleep far mob " + e.name + " d=" + d.ToString("0") + " enabled=" + e.enabled); }
                else { near++; Check(e.enabled, "FarMobsSleep near mob " + e.name + " d=" + d.ToString("0") + " asleep"); }
            }
            return CampMap.LiveId + " far=" + far + " near=" + near;
        }

        /// <summary>Play Mode: hits one sleeping mob for 1 HP; its AI must be on at once. Returns it for StaysAwake.</summary>
        public static EnemyController HitWakesSleeper()
        {
            Check(Application.isPlaying && CampMap.IsOn, "HitWakesSleeper needs a live map");
            foreach (var e in Object.FindObjectsByType<EnemyController>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                var hp = e.GetComponent<Health>();
                if (e.enabled || hp == null || hp.IsDead) continue;
                hp.TakeDamage(1, e.transform.position, Vector2.zero);
                Check(e.enabled, "HitWakesSleeper " + e.name + " still asleep after a hit");
                return e;
            }
            Check(false, "HitWakesSleeper found no sleeping mob");
            return null;
        }

        /// <summary>A mob woken by a hit is not put back to sleep by the next checks, even far from the hero.</summary>
        public static string StaysAwake(EnemyController e)
        {
            Check(e != null && e.enabled, "StaysAwake " + (e != null ? e.name : "null") + " fell asleep again");
            return e.name + " awake";
        }

        /// <summary>Play Mode: on a big map, a living mob well outside the camera view has its sprite hidden and one inside
        /// the view has it shown; on Camp every mob stays shown. Mobs within 1 unit of the hide line are skipped.</summary>
        public static string MobsHideOffCamera()
        {
            var cam = Camera.main;
            Check(Application.isPlaying && CampMap.IsOn && cam != null, "MobsHideOffCamera needs a live map");
            bool big = CampMap.LiveId != "Camp";
            float hh = cam.orthographicSize, hw = hh * cam.aspect;
            Vector2 c = cam.transform.position;
            int hidden = 0, shown = 0;
            foreach (var e in Object.FindObjectsByType<EnemyController>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                var hp = e.GetComponent<Health>();
                var sr = e.GetComponent<SpriteRenderer>();
                if (sr == null || (hp != null && hp.IsDead)) continue;
                Vector2 d = (Vector2)e.transform.position - c;
                float outX = Mathf.Abs(d.x) - (hw + CampMap.ViewMargin), outY = Mathf.Abs(d.y) - (hh + CampMap.ViewMargin);
                float edge = Mathf.Max(outX, outY);
                if (Mathf.Abs(edge) < 1f) continue;
                if (edge > 0f) { hidden++; Check(sr.enabled == !big, "MobsHideOffCamera off-view " + e.name + " shown=" + sr.enabled); }
                else { shown++; Check(sr.enabled, "MobsHideOffCamera in-view " + e.name + " hidden"); }
            }
            return CampMap.LiveId + " hidden=" + hidden + " shown=" + shown;
        }

        static void Check(bool ok, string name)
        {
            if (!ok) throw new System.Exception("OutdoorMapsV2Tests " + name);
        }
    }
}
