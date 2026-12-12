using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Tropical Field rules. Run from the Editor with TropicalFieldTests.Run().</summary>
    public static class TropicalFieldTests
    {
        public static string Run()
        {
            OutdoorMapPaths();
            ParseExplore();
            return "PASS";
        }

        static void ParseExplore()
        {
            const string json = "{\"size\":[1600,1120],"
                + "\"secrets\":["
                + "{\"id\":\"trop_s01\",\"kind\":\"bush\",\"x\":300,\"y\":220,\"w\":48,\"h\":32,\"chest\":\"trop_c01\"},"
                + "{\"id\":\"trop_s02\",\"kind\":\"Crack\",\"x\":500,\"y\":400,\"w\":32,\"h\":32,\"chest\":\"trop_c02\"},"
                + "{\"id\":\"trop_s03\",\"kind\":\"lava\",\"x\":1,\"y\":1,\"w\":1,\"h\":1,\"chest\":\"\"}],"
                + "\"chests\":["
                + "{\"id\":\"trop_c01\",\"item\":\"pet_egg_shard\",\"amount\":2,\"coins\":0,\"x\":330,\"y\":190},"
                + "{\"id\":\"trop_c02\",\"item\":\"gem_ruby\",\"amount\":1,\"coins\":5,\"x\":520,\"y\":380}],"
                + "\"boss\":{\"mob\":\"Warden\",\"x\":1400,\"y\":300,\"lv\":6,\"gear\":\"trop_warden_charm\"}}";
            var d = ExploreLayout.Parse(json);
            Check(d.secrets.Count == 2 && d.secrets[1].kind == SecretKind.Crack, "secrets");
            Check(d.secrets[0].chestId == "trop_c01" && d.secrets[0].px == new Vector2(300, 220) && d.secrets[0].sizePx == new Vector2(48, 32), "secret fields");
            Check(d.chests.Count == 2 && d.chests[0].itemId == "pet_egg_shard" && d.chests[0].amount == 2 && d.chests[1].coins == 5, "chests");
            Check(d.boss.present && d.boss.mob == "Warden" && d.boss.gearId == "trop_warden_charm" && d.boss.lv == 6 && d.boss.px == new Vector2(1400, 300), "boss");
            Check(!ExploreLayout.Parse("{}").boss.present && ExploreLayout.Parse("").secrets.Count == 0 && ExploreLayout.Parse(null).chests.Count == 0, "empty");
        }

        static void OutdoorMapPaths()
        {
            var camp = OutdoorMaps.Find("Camp");
            Check(camp.layoutRes == "World/OutdoorMaps/Camp_Layout", "camp layout path");
            Check(camp.manifestRes == "World/OutdoorMaps/Camp_ArtKit_Manifest", "camp manifest path");
            Check(camp.artRoot == "World/OutdoorMaps/", "camp art root");
            Check(OutdoorMaps.Find("Tropical").layoutRes == "World/OutdoorMaps/Tropical_Layout", "tropical path");
            Check(string.IsNullOrEmpty(OutdoorMaps.Find("Nope").id), "unknown map");
        }

        static void Check(bool ok, string name)
        {
            if (!ok) throw new System.Exception("TropicalFieldTests " + name);
        }
    }
}
