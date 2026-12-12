using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Tropical Field rules. Run from the Editor with TropicalFieldTests.Run().</summary>
    public static class TropicalFieldTests
    {
        public static string Run()
        {
            OutdoorMapPaths();
            return "PASS";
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
