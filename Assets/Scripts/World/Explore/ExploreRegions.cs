using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>What makes one exploration region its own: map, art root, completion reward and lock line.</summary>
    public struct ExploreRegionDef
    {
        public string mapId, regionId, prefix, artRoot, decorId, decorVi, decorEn, title, lockVi, lockEn;
    }

    /// <summary>The exploration regions. A new region is one row here plus its layout and art.</summary>
    public static class ExploreRegions
    {
        public const string SharedArt = "World/OutdoorMaps/Shared/";

        static readonly ExploreRegionDef[] Rows =
        {
            new ExploreRegionDef
            {
                mapId = "Tropical", regionId = "region_tropical", prefix = "trop_", artRoot = "World/OutdoorMaps/Tropical/",
                decorId = "trop_idol", decorVi = "TƯỢNG RỪNG", decorEn = "JUNGLE IDOL", title = "TROPIC EXPLORER",
                lockVi = "CẦN QUA ẢI 5 GOBLIN CAMP", lockEn = "CLEAR GOBLIN CAMP STAGE 5"
            },
            new ExploreRegionDef
            {
                mapId = "Frozen", regionId = "region_frozen", prefix = "frost_", artRoot = "World/OutdoorMaps/Frozen/",
                decorId = "frost_statue", decorVi = "TƯỢNG BĂNG", decorEn = "FROST STATUE", title = "FROST EXPLORER",
                lockVi = "CẦN HẠ THẦN GIỮ RỪNG", lockEn = "DEFEAT THE VINE WARDEN"
            }
        };

        public static ExploreRegionDef ForMap(string mapId)
        {
            foreach (var r in Rows) if (r.mapId == mapId) return r;
            return default;
        }

        public static ExploreRegionDef ForRegion(string regionId)
        {
            foreach (var r in Rows) if (r.regionId == regionId) return r;
            return default;
        }

        /// <summary>The region row by id; failing that, the row whose key prefix the secret id carries.</summary>
        public static ExploreRegionDef Resolve(string regionId, string secretId)
        {
            var r = ForRegion(regionId);
            if (!string.IsNullOrEmpty(r.regionId) || string.IsNullOrEmpty(secretId)) return r;
            foreach (var row in Rows) if (secretId.StartsWith(row.prefix, System.StringComparison.Ordinal)) return row;
            return default;
        }

        /// <summary>Resources path of a region sprite (rel like "Trees/Bush_Leaf"), falling back to the shared kit.</summary>
        public static string Res(ExploreRegionDef def, string rel)
        {
            if (!string.IsNullOrEmpty(def.artRoot) && Resources.Load<Texture2D>(def.artRoot + rel) != null) return def.artRoot + rel;
            return SharedArt + rel;
        }

        public static Sprite Sprite(string regionId, string rel)
        {
            var tex = Resources.Load<Texture2D>(Res(ForRegion(regionId), rel));
            return tex == null ? null : UnityEngine.Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0f), 16f);
        }

        public static string Accent(string vi) => Loc.ViAccents ? vi : Loc.Plain(vi);
    }
}
