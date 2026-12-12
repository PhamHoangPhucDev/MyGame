using System.Collections.Generic;

namespace GameplayPrototype
{
    /// <summary>One-time reward for finding every secret of a region.</summary>
    public static class ExploreRewards
    {
        // Tropical values, kept for callers written before the region table (ExploreRegions).
        public const string IdolDecor = "trop_idol";
        public const string Title = "TROPIC EXPLORER";

        /// <summary>Gives the idol decor and the title the first time all secrets are found; false otherwise.</summary>
        public static bool GrantCompletion(string regionId, IList<SecretSpec> secrets)
        {
            if (!ExploreLedger.TryClaimCompletion(regionId, secrets)) return false;
            var def = ExploreRegions.Resolve(regionId, secrets != null && secrets.Count > 0 ? secrets[0].id : "");
            if (!string.IsNullOrEmpty(def.decorId)) HomeDecor.AddStock(def.decorId, 1);
            WorldFlags.SetText("title." + regionId, def.title ?? "");
            UnityEngine.PlayerPrefs.Save();
            WorldNavigator.Instance?.Flash(Loc.Current == Lang.EN
                ? "ALL SECRETS FOUND!  +" + def.decorEn + "  TITLE: " + def.title
                : Accent("ĐÃ TÌM ĐỦ BÍ MẬT!  +" + def.decorVi + "  DANH HIỆU: ") + def.title);
            return true;
        }

        static string Accent(string vi) => Loc.ViAccents ? vi : Loc.Plain(vi);
    }
}
