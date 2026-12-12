using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Frozen Field rules. Run from the Editor with FrozenFieldTests.Run().</summary>
    public static class FrozenFieldTests
    {
        public static string Run()
        {
            TropicalUnchanged();
            FrozenRow();
            LockTextPerRegion();
            string[] flags = { "explore.secret.frost_t1", "explore.done.frost_test", "title.frost_test" };
            string idolKey = WorldCatalog.SavePrefix + "home.stock.trop_idol";
            string statueKey = WorldCatalog.SavePrefix + "home.stock.frost_statue";
            bool hadStatue = PlayerPrefs.HasKey(statueKey);
            int idol = PlayerPrefs.GetInt(idolKey, 0), statue = PlayerPrefs.GetInt(statueKey, 0);
            try
            {
                ClearFlags(flags);
                CompletionPerRegion();
            }
            finally
            {
                ClearFlags(flags);
                PlayerPrefs.SetInt(idolKey, idol);
                if (hadStatue) PlayerPrefs.SetInt(statueKey, statue); else PlayerPrefs.DeleteKey(statueKey);
                PlayerPrefs.Save();
            }
            return "PASS";
        }

        static void TropicalUnchanged()
        {
            var t = ExploreRegions.ForMap("Tropical");
            Check(t.regionId == "region_tropical" && t.decorId == "trop_idol" && t.title == "TROPIC EXPLORER", "tropical row");
            Check(ExploreRegion.MobTint("Tropical", "Satyr Lv.3", false) == new Color(1f, 0.88f, 0.7f, 1f), "tropical tint kept");
            Check(OutdoorMaps.Find("Tropical").regionId == "region_tropical" && OutdoorMaps.Find("Camp").regionId == "", "map regions");
            Check(ExploreRegions.Sprite("region_tropical", "Trees/Bush_Leaf") != null, "tropical secret art");
            Check(ExploreRegions.Sprite("region_tropical", "Cliff/Cave_Mouth") != null, "shared fallback art");
        }

        static void FrozenRow()
        {
            var f = ExploreRegions.ForRegion("region_frozen");
            Check(f.mapId == "Frozen" && f.decorId == "frost_statue" && f.title == "FROST EXPLORER", "frozen row");
            Check(ExploreRegion.MobTint("Frozen", "Satyr Lv.3", false) == new Color(0.80f, 0.90f, 1f, 1f), "frozen tint");
            Check(ExploreRegion.MobTint("Frozen", "Elite Gobrider Lv.6", false) == new Color(0.86f, 0.94f, 1f, 1f), "rider tint");
            Check(ExploreRegion.MobTint("Frozen", "Satyr Lv.3", true) == Color.white, "boss untinted");
            Check(string.IsNullOrEmpty(ExploreRegions.ForMap("Nowhere").regionId), "unknown map");
        }

        static void LockTextPerRegion()
        {
            bool en = Loc.Current == Lang.EN;
            string trop = en ? "CLEAR GOBLIN CAMP STAGE 5" : Loc.ViAccents ? "CẦN QUA ẢI 5 GOBLIN CAMP" : Loc.Plain("CẦN QUA ẢI 5 GOBLIN CAMP");
            string frost = en ? "DEFEAT THE VINE WARDEN" : Loc.ViAccents ? "CẦN HẠ THẦN GIỮ RỪNG" : Loc.Plain("CẦN HẠ THẦN GIỮ RỪNG");
            Check(ExploreRegion.LockText("region_tropical") == trop, "tropical lock");
            Check(ExploreRegion.LockText("region_frozen") == frost, "frozen lock");
        }

        static void CompletionPerRegion()
        {
            var one = new List<SecretSpec> { new SecretSpec { id = "frost_t1", kind = SecretKind.Bush } };
            ExploreLedger.MarkFound("frost_t1");
            int idol = HomeDecor.Stock("trop_idol");
            Check(ExploreRewards.GrantCompletion("frost_test", one) && !ExploreRewards.GrantCompletion("frost_test", one), "frozen grant once");
            Check(HomeDecor.Stock("trop_idol") == idol, "no jungle idol for frozen");
            Check(WorldFlags.GetText("title.frost_test") == "FROST EXPLORER", "frozen title");
        }

        static void ClearFlags(string[] ids)
        {
            foreach (var id in ids) PlayerPrefs.DeleteKey(WorldCatalog.SavePrefix + "flag." + id);
            PlayerPrefs.Save();
        }

        static void Check(bool ok, string name)
        {
            if (!ok) throw new System.Exception("FrozenFieldTests " + name);
        }
    }
}
