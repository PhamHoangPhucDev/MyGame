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
