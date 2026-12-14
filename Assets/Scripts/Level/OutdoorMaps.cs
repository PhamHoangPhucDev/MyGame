namespace GameplayPrototype
{
    /// <summary>Resource paths of one outdoor map built by CampMap from a layout and an art kit manifest.</summary>
    public struct OutdoorMapDef
    {
        public string id;
        public string layoutRes;
        public string manifestRes;
        public string artRoot;
        /// <summary>Exploration region id (WorldFoundation), empty for maps without secrets.</summary>
        public string regionId;
    }

    public static class OutdoorMaps
    {
        const string Root = "World/OutdoorMaps/";
        static readonly string[] Ids = { "Camp", "Tropical", "Frozen", "Volcanic", "Aquatic", "Sky" };

        /// <summary>Paths for a known map id; an unknown id returns an empty def.</summary>
        public static OutdoorMapDef Find(string id)
        {
            // Việc 4: the training cave is Volcanic ground with its own dense layout; no region, so no boss or secrets.
            if (id == "Cave")
                return new OutdoorMapDef { id = id, layoutRes = Root + "Cave_Layout", manifestRes = Root + "Volcanic_ArtKit_Manifest", artRoot = Root, regionId = "" };
            for (int i = 0; i < Ids.Length; i++)
            {
                if (Ids[i] != id) continue;
                return new OutdoorMapDef
                {
                    id = id,
                    layoutRes = Root + id + "_Layout",
                    manifestRes = Root + id + "_ArtKit_Manifest",
                    artRoot = Root,
                    regionId = ExploreRegions.ForMap(id).regionId ?? ""
                };
            }
            return default;
        }
    }
}
