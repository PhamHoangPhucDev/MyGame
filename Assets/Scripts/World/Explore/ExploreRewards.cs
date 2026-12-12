using System.Collections.Generic;

namespace GameplayPrototype
{
    /// <summary>One-time reward for finding every secret of a region.</summary>
    public static class ExploreRewards
    {
        public const string IdolDecor = "trop_idol";
        public const string Title = "TROPIC EXPLORER";

        /// <summary>Gives the idol decor and the title the first time all secrets are found; false otherwise.</summary>
        public static bool GrantCompletion(string regionId, IList<SecretSpec> secrets)
        {
            if (!ExploreLedger.TryClaimCompletion(regionId, secrets)) return false;
            HomeDecor.AddStock(IdolDecor, 1);
            WorldFlags.SetText("title." + regionId, Title);
            UnityEngine.PlayerPrefs.Save();
            WorldNavigator.Instance?.Flash(Loc.Current == Lang.EN
                ? "ALL SECRETS FOUND!  +JUNGLE IDOL  TITLE: " + Title
                : Accent("ĐÃ TÌM ĐỦ BÍ MẬT!  +TƯỢNG RỪNG  DANH HIỆU: ") + Title);
            return true;
        }

        static string Accent(string vi) => Loc.ViAccents ? vi : Loc.Plain(vi);
    }
}
