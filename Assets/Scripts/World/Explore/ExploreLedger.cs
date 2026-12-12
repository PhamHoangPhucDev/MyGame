using System.Collections.Generic;

namespace GameplayPrototype
{
    /// <summary>Saved exploration progress. Every value lives in WorldFlags, so a revisit or reload reads it back.</summary>
    public static class ExploreLedger
    {
        static string SecretFlag(string secretId) => "explore.secret." + secretId;
        static string DoneFlag(string regionId) => "explore.done." + regionId;
        static string GearFlag(string regionId) => "explore.bossgear." + regionId;
        static string DownFlag(string regionId) => "explore.bossdown." + regionId;

        public static bool IsFound(string secretId) => WorldFlags.Get(SecretFlag(secretId)) == 1;

        /// <summary>True only the first time a secret is found.</summary>
        public static bool MarkFound(string secretId)
        {
            if (string.IsNullOrEmpty(secretId) || IsFound(secretId)) return false;
            WorldFlags.Set(SecretFlag(secretId), 1);
            return true;
        }

        public static int FoundCount(IList<SecretSpec> secrets)
        {
            int n = 0;
            if (secrets == null) return 0;
            for (int i = 0; i < secrets.Count; i++)
                if (IsFound(secrets[i].id)) n++;
            return n;
        }

        public static bool CompletionClaimed(string regionId) => WorldFlags.Get(DoneFlag(regionId)) == 1;

        /// <summary>True once, when every secret of a non-empty list is found.</summary>
        public static bool TryClaimCompletion(string regionId, IList<SecretSpec> secrets)
        {
            if (secrets == null || secrets.Count == 0 || CompletionClaimed(regionId)) return false;
            if (FoundCount(secrets) < secrets.Count) return false;
            WorldFlags.Set(DoneFlag(regionId), 1);
            return true;
        }

        /// <summary>Records that the region boss fell, whether or not its gear fit in the bag.</summary>
        public static void MarkBossDown(string regionId) => WorldFlags.Set(DownFlag(regionId), 1);

        /// <summary>The boss fell at least once; saves from before the down flag count the claimed gear.</summary>
        public static bool IsBossDown(string regionId) => WorldFlags.Get(DownFlag(regionId)) == 1 || IsBossGearClaimed(regionId);

        /// <summary>True only on the first boss kill of a region.</summary>
        public static bool IsBossGearClaimed(string regionId) => WorldFlags.Get(GearFlag(regionId)) == 1;

        public static bool TryClaimBossGear(string regionId)
        {
            if (WorldFlags.Get(GearFlag(regionId)) == 1) return false;
            WorldFlags.Set(GearFlag(regionId), 1);
            return true;
        }
    }
}
