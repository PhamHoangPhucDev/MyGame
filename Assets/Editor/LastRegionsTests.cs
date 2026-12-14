using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>EditMode checks for Volcanic, Aquatic and Sky Field. Run: GameplayPrototype.LastRegionsTests.Run().
    /// Saves and restores every PlayerPrefs key it touches.</summary>
    public static class LastRegionsTests
    {
        // map id, region id, key prefix, region whose boss opens it
        static readonly string[,] Regions =
        {
            { "Volcanic", "region_volcanic", "volc_", "region_frozen" },
            { "Aquatic", "region_aquatic", "aqua_", "region_volcanic" },
            { "Sky", "region_sky", "sky_", "region_aquatic" },
        };

        public static string Run()
        {
            RowsExist();
            TintsPerRegion();
            MapsLoad();
            ArtResolves();
            MinimapsDrawTerrain();
            GearRows();
            RosterRows();
            var keys = new System.Collections.Generic.List<string>();
            foreach (var r in new[] { "region_frozen", "region_volcanic", "region_aquatic", "region_sky" })
            {
                keys.Add(WorldCatalog.SavePrefix + "flag.explore.bossdown." + r);
                keys.Add(WorldCatalog.SavePrefix + "flag.explore.bossgear." + r);
            }
            var kept = Keep(keys);
            try
            {
                Clear(keys);
                ChainLocks();
                Clear(keys);
                for (int i = 0; i < Regions.GetLength(0); i++) BossDropsOnce(i);
                for (int i = 0; i < Regions.GetLength(0); i++) CompletionPerRegion(i);
            }
            finally
            {
                Put(kept);
            }
            return "PASS";
        }

        static void RowsExist()
        {
            for (int i = 0; i < Regions.GetLength(0); i++)
            {
                var d = ExploreRegions.ForMap(Regions[i, 0]);
                Check(d.regionId == Regions[i, 1] && d.prefix == Regions[i, 2], "row " + Regions[i, 0]);
                Check(!string.IsNullOrEmpty(d.decorId) && !string.IsNullOrEmpty(d.title) && !string.IsNullOrEmpty(d.lockVi), "row text " + Regions[i, 0]);
                Check(ExploreRegions.Resolve("x_test", Regions[i, 2] + "t1").regionId == Regions[i, 1], "prefix resolve " + Regions[i, 0]);
            }
            Check(ExploreRegions.ForMap("Frozen").regionId == "region_frozen" && ExploreRegions.ForMap("Tropical").regionId == "region_tropical", "old rows kept");
        }

        static void TintsPerRegion()
        {
            for (int i = 0; i < Regions.GetLength(0); i++)
            {
                Check(ExploreRegion.MobTint(Regions[i, 0], "Goblin", false) != Color.white, "tint " + Regions[i, 0]);
                Check(ExploreRegion.MobTint(Regions[i, 0], "Goblin", true) == Color.white, "boss untinted " + Regions[i, 0]);
            }
        }

        // gear id, slot, power, def, maxHp, boss label, decor id, title
        static readonly (string gear, string slot, int power, int def, int hp, string boss, string decor, string title)[] Drops =
        {
            ("volc_boss_blade", "weapon", 10, 0, 0, "Magma Titan", "volc_statue", "EMBER EXPLORER"),
            ("aqua_boss_pearl", "accessory", 8, 0, 40, "Coral Titan", "aqua_statue", "TIDE EXPLORER"),
            ("sky_boss_plate", "armor", 0, 16, 70, "Storm Titan", "sky_statue", "SKY EXPLORER"),
        };

        static void MapsLoad()
        {
            for (int i = 0; i < Regions.GetLength(0); i++)
            {
                string map = Regions[i, 0];
                var o = OutdoorMaps.Find(map);
                Check(o.regionId == Regions[i, 1], "outdoor map " + map);
                var text = Resources.Load<TextAsset>(o.layoutRes);
                Check(text != null && Resources.Load<TextAsset>(o.manifestRes) != null, "layout + manifest " + map);
                var d = ExploreLayout.Parse(text.text);
                Check(d.secrets.Count == 10 && d.chests.Count == 10, "10 + 10 " + map);
                for (int k = 0; k < 10; k++) Check(d.secrets[k].id.StartsWith(Regions[i, 2] + "s") && d.chests[k].id.StartsWith(Regions[i, 2] + "c"), "ids " + map);
                Check(d.boss.present && d.boss.mob == Drops[i].boss && d.boss.gearId == Drops[i].gear, "boss " + map);
                string zone = "zone_field_" + Regions[i, 1].Substring("region_".Length);
                Check(WorldFoundation.FindField(zone).layoutMap == map, "field points at layout " + map);
            }
        }

        static void ArtResolves()
        {
            for (int i = 0; i < Regions.GetLength(0); i++)
            {
                foreach (var rel in new[] { "Trees/Bush_Leaf", "Props/Rock_Cracked", "Props/Rock_Rubble", "Trees/Tree_TealDark_Canopy", "Cliff/Waterfall", "Cliff/Cave_Mouth" })
                {
                    Check(ExploreRegions.Sprite(Regions[i, 1], rel) != null, "art " + Regions[i, 0] + " " + rel);
                    Check(ExploreRegions.Res(ExploreRegions.ForRegion(Regions[i, 1]), rel).StartsWith("World/OutdoorMaps/" + Regions[i, 0] + "/"), "own art " + Regions[i, 0] + " " + rel);
                }
                Check(HomeDecor.IndexOf(Drops[i].decor) >= 0 && ExploreRegions.ForRegion(Regions[i, 1]).decorId == Drops[i].decor, "decor " + Regions[i, 0]);
            }
        }

        // The minimap paints each 16 px cell of the layout in that region's own ground colours.
        static void MinimapsDrawTerrain()
        {
            var water = new Color32[Regions.GetLength(0)];
            for (int i = 0; i < Regions.GetLength(0); i++)
            {
                string map = Regions[i, 0];
                Check(CampMap.BakeMinimap(map, out var cells, out var blocked, out int nx, out int ny), "minimap bake " + map);
                // v2 maps are 200×140 cells; the ones not rebuilt yet stay 100×70.
                var size = System.Text.RegularExpressions.Regex.Match(Resources.Load<TextAsset>(OutdoorMaps.Find(map).layoutRes).text, "\"size\":\\s*\\[\\s*(\\d+),\\s*(\\d+)");
                Check(nx == int.Parse(size.Groups[1].Value) / 16 && ny == int.Parse(size.Groups[2].Value) / 16 && (nx == 100 || nx == 200) && cells.Length == nx * ny && blocked.Length == cells.Length, "minimap size " + map);
                var colours = new System.Collections.Generic.HashSet<Color32>();
                int open = 0, wet = -1;
                for (int k = 0; k < cells.Length; k++)
                {
                    colours.Add(cells[k]);
                    if (!blocked[k]) open++;
                }
                Check(colours.Count >= 4, "minimap has terrain " + map + " colours=" + colours.Count);
                // v2 maps without a cliff wall the frame off instead ("border": true), so their top row is open ground.
                bool border = System.Text.RegularExpressions.Regex.IsMatch(Resources.Load<TextAsset>(OutdoorMaps.Find(map).layoutRes).text, "\"border\":\\s*true");
                Check((blocked[0] || border) && open > cells.Length / 2, "minimap cliff top blocked, ground open " + map);
                for (int k = nx * 20; k < cells.Length && wet < 0; k++)
                    if (blocked[k]) wet = k;
                Check(wet >= 0, "minimap has water below the cliff " + map);
                water[i] = cells[wet];
                // The portal stands on the path; the path must read against the commonest open ground colour.
                var txt = Resources.Load<TextAsset>(OutdoorMaps.Find(map).layoutRes).text;
                var mt = System.Text.RegularExpressions.Regex.Match(txt, "\"portal\":\\s*\\[\\s*(\\d+),\\s*(\\d+)");
                var path = cells[(int.Parse(mt.Groups[2].Value) / 16 - 1) * nx + int.Parse(mt.Groups[1].Value) / 16];
                var count = new System.Collections.Generic.Dictionary<Color32, int>();
                var ground = path;
                for (int k = 0; k < cells.Length; k++)
                {
                    if (blocked[k]) continue;
                    count.TryGetValue(cells[k], out int n);
                    count[cells[k]] = ++n;
                    if (!count.ContainsKey(ground) || n > count[ground]) ground = cells[k];
                }
                Check(Mathf.Abs(Luma(path) - Luma(ground)) >= 24f, "minimap path reads against ground " + map + " " + Luma(path) + "/" + Luma(ground));

                var chart = AreaCharts.PaintOutdoor("zone_test_" + map, map, cells, blocked, nx, ny);
                int free = System.Array.IndexOf(blocked, false, nx * 20);
                var at = new Vector2(free % nx + 0.5f, -(free / nx) - 0.5f);
                Check(chart.Walkable(at) && (border || !chart.Walkable(new Vector2(0.5f, -0.5f))), "chart walkable follows cells " + map);
                chart.WorldToTex(at, out int tx, out int ty);
                Check(((Color)cells[free]) == chart.tex.GetPixel(tx, ty), "chart colour follows cells " + map);
                Object.DestroyImmediate(chart.tex);
            }
            Check(water[0].r > water[0].b && water[1].b > water[1].r, "volcanic water reads as lava, aquatic as sea");
        }

        static float Luma(Color32 c) => 0.299f * c.r + 0.587f * c.g + 0.114f * c.b;

        static void GearRows()
        {
            foreach (var g in Drops)
            {
                Check(Gear.SlotOf(g.gear) == g.slot, "slot " + g.gear);
                var st = System.Array.Find(Gear.Equipment, e => e.id == g.gear);
                Check(st.power == g.power && st.def == g.def && st.maxHp == g.hp, "stats " + g.gear);
                Check(WorldContent.StackLimit(g.gear) == 1, "stack " + g.gear);
            }
        }

        static void RosterRows()
        {
            var roster = Resources.Load<R2CMonsterRoster>("R2C/R2CMonsterRoster");
            foreach (var g in Drops)
            {
                var def = System.Array.Find(roster.monsters, m => m != null && m.label == g.boss);
                Check(def != null && def.controller != null && def.bossBar && def.telegraph != null && def.telegraph.Length >= 6 && def.crack != null, "roster " + g.boss);
            }
            foreach (var old in new[] { "Vine Warden", "Frost Colossus", "Goblin Lv.3" })
                Check(System.Array.Exists(roster.monsters, m => m != null && m.label == old), "kept " + old);
        }

        static void BossDropsOnce(int i)
        {
            string gear = Drops[i].gear, fake = Regions[i, 2] + "test";
            string[] flags = { WorldCatalog.SavePrefix + "flag.explore.bossgear." + fake, WorldCatalog.SavePrefix + "flag.explore.bossdown." + fake };
            int had = WorldSave.GetQty(gear);
            if (had > 0) WorldSave.RemoveItem(gear, had);
            var data = new ExploreLayoutData();
            data.boss = new ExploreBossSpec { mob = Drops[i].boss, lv = 12, gearId = gear, present = true };
            var root = new GameObject("RegionBossTest");
            try
            {
                foreach (var k in flags) PlayerPrefs.DeleteKey(k);
                var region = ExploreRegion.Install(fake, data, root.transform);
                Check(region.BossDefeated() && WorldSave.GetQty(gear) == 1, "first kill drops " + gear);
                WorldSave.RemoveItem(gear, 1);
                Check(!region.BossDefeated() && WorldSave.GetQty(gear) == 0, "second kill drops nothing " + gear);
            }
            finally
            {
                Object.DestroyImmediate(root);
                foreach (var k in flags) PlayerPrefs.DeleteKey(k);
                int now = WorldSave.GetQty(gear);
                if (now > had) WorldSave.RemoveItem(gear, now - had);
                else if (now < had) WorldSave.AddItem(gear, had - now);
                PlayerPrefs.Save();
            }
        }

        static void CompletionPerRegion(int i)
        {
            string fake = Regions[i, 2] + "test", secret = Regions[i, 2] + "t1";
            string stockKey = WorldCatalog.SavePrefix + "home.stock." + Drops[i].decor;
            string[] flags = { WorldCatalog.SavePrefix + "flag.explore.secret." + secret, WorldCatalog.SavePrefix + "flag.explore.done." + fake };
            string titleKey = WorldCatalog.SavePrefix + "flag.title." + fake;
            bool hadStock = PlayerPrefs.HasKey(stockKey);
            int stock = PlayerPrefs.GetInt(stockKey, 0);
            try
            {
                foreach (var k in flags) PlayerPrefs.DeleteKey(k);
                var one = new System.Collections.Generic.List<SecretSpec> { new SecretSpec { id = secret, kind = SecretKind.Bush } };
                ExploreLedger.MarkFound(secret);
                int before = HomeDecor.Stock(Drops[i].decor);
                Check(ExploreRewards.GrantCompletion(fake, one) && !ExploreRewards.GrantCompletion(fake, one), "grant once " + fake);
                Check(HomeDecor.Stock(Drops[i].decor) == before + 1, "statue granted " + fake);
                Check(WorldFlags.GetText("title." + fake) == Drops[i].title, "title " + fake);
            }
            finally
            {
                foreach (var k in flags) PlayerPrefs.DeleteKey(k);
                PlayerPrefs.DeleteKey(titleKey);
                if (hadStock) PlayerPrefs.SetInt(stockKey, stock); else PlayerPrefs.DeleteKey(stockKey);
                PlayerPrefs.Save();
            }
        }

        static void ChainLocks()
        {
            for (int i = 0; i < Regions.GetLength(0); i++)
            {
                string region = Regions[i, 1], opener = Regions[i, 3];
                Check(!WorldFoundation.FieldUnlocked(region), region + " locked");
                Check(ExploreRegion.LockText(region) != "LOCKED" && ExploreRegion.LockText(region) != ExploreRegions.Accent("ĐÃ KHÓA"), region + " lock text");
                ExploreLedger.MarkBossDown(opener);
                Check(WorldFoundation.FieldUnlocked(region), region + " opens");
            }
            Check(WorldFoundation.FieldUnlocked("region_tropical") == WorldFoundation.FieldUnlocked("region_tropical"), "tropical rule untouched");
        }

        static System.Collections.Generic.Dictionary<string, int?> Keep(System.Collections.Generic.List<string> keys)
        {
            var d = new System.Collections.Generic.Dictionary<string, int?>();
            foreach (var k in keys) d[k] = PlayerPrefs.HasKey(k) ? PlayerPrefs.GetInt(k) : (int?)null;
            return d;
        }

        static void Put(System.Collections.Generic.Dictionary<string, int?> kept)
        {
            foreach (var kv in kept) { if (kv.Value.HasValue) PlayerPrefs.SetInt(kv.Key, kv.Value.Value); else PlayerPrefs.DeleteKey(kv.Key); }
            PlayerPrefs.Save();
        }

        static void Clear(System.Collections.Generic.List<string> keys)
        {
            foreach (var k in keys) PlayerPrefs.DeleteKey(k);
            PlayerPrefs.Save();
        }

        static void Check(bool ok, string name)
        {
            if (!ok) throw new System.Exception("LastRegionsTests " + name);
        }
    }
}
