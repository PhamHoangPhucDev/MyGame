using System;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>
    /// Secrets of one outdoor map. Lives under the map root, so leaving the map removes it.
    /// </summary>
    public class ExploreRegion : MonoBehaviour
    {
        public static ExploreRegion Live { get; private set; }

        public string RegionId { get; private set; }
        public ExploreLayoutData Data { get; private set; }
        public int Found => ExploreLedger.FoundCount(Data != null ? Data.secrets : null);
        public int Total => Data != null ? Data.secrets.Count : 0;
        public event Action Changed;

        public static ExploreRegion Install(string regionId, ExploreLayoutData data, Transform root)
        {
            var go = new GameObject("Explore");
            go.transform.SetParent(root, false);
            var region = go.AddComponent<ExploreRegion>();
            region.RegionId = regionId;
            region.Data = data ?? new ExploreLayoutData();
            Live = region;
            for (int i = 0; i < region.Data.secrets.Count; i++)
            {
                var spec = region.Data.secrets[i];
                var s = new GameObject("Secret_" + spec.id);
                s.transform.SetParent(go.transform, false);
                s.transform.position = ToWorld(spec.px);
                s.AddComponent<ExploreSecret>().Init(spec, region);
            }
            for (int i = 0; i < region.Data.chests.Count; i++)
            {
                var spec = region.Data.chests[i];
                var c = new GameObject(spec.id);
                c.transform.SetParent(go.transform, false);
                c.transform.position = ToWorld(spec.px);
                c.AddComponent<ExploreChest>().Init(spec, region);
            }
            ExploreRewards.GrantCompletion(regionId, region.Data.secrets);
            if (Application.isPlaying) ExploreHud.Ensure();
            return region;
        }

        /// <summary>Layout pixels (top-left origin, y down) to world units at PPU 16.</summary>
        public static Vector3 ToWorld(Vector2 px) => new Vector3(px.x / 16f, -px.y / 16f, 0f);

        internal void NotifyFound()
        {
            WorldNavigator.Instance?.Flash(CounterText(Found, Total));
            Changed?.Invoke();
            ExploreRewards.GrantCompletion(RegionId, Data.secrets);
        }

        /// <summary>A chest behind a secret also counts as finding that secret, however the hero got there.</summary>
        internal void ChestOpened(string chestId)
        {
            foreach (var s in GetComponentsInChildren<ExploreSecret>())
                if (s.ChestId == chestId) s.Reveal();
        }

        /// <summary>"BÍ MẬT 3/10" in Vietnamese (plain letters when accents are off), "SECRETS 3/10" in English.</summary>
        public static string CounterText(int found, int total)
        {
            string word = Loc.Current == Lang.EN ? "SECRETS" : Loc.ViAccents ? "BÍ MẬT" : Loc.Plain("BÍ MẬT");
            return word + " " + found + "/" + total;
        }

        /// <summary>Gives the boss gear the first time the region boss falls; false when already given or the bag has no room.</summary>
        public bool BossDefeated()
        {
            var boss = Data.boss;
            if (!boss.present) return false;
            ExploreLedger.MarkBossDown(RegionId);
            if (string.IsNullOrEmpty(boss.gearId)) return false;
            if (ExploreLedger.IsBossGearClaimed(RegionId)) return false;
            int cap = WorldContent.StackLimit(boss.gearId);
            if (cap <= 0 || WorldSave.GetQty(boss.gearId) >= cap)
            {
                WorldNavigator.Instance?.Flash("INVENTORY FULL");
                return false;
            }
            if (!ExploreLedger.TryClaimBossGear(RegionId)) return false;
            WorldSave.AddItem(boss.gearId, 1);
            if (Application.isPlaying) RewardBanner.Show(boss.gearId, 1);
            return true;
        }

        /// <summary>Region palette for reused mobs (Tropical greens, Frozen ice); bosses and other maps keep their own colours.</summary>
        public static Color MobTint(string mapId, string mob, bool boss)
        {
            if (boss || string.IsNullOrEmpty(mob)) return Color.white;
            if (mapId == "Frozen")
                return mob.StartsWith("Gobrider", StringComparison.Ordinal) || mob.StartsWith("Elite Gobrider", StringComparison.Ordinal)
                    ? new Color(0.86f, 0.94f, 1f, 1f) : new Color(0.80f, 0.90f, 1f, 1f);
            bool rider = mob.StartsWith("Gobrider", StringComparison.Ordinal) || mob.StartsWith("Elite Gobrider", StringComparison.Ordinal);
            if (mapId == "Volcanic") return rider ? new Color(1f, 0.82f, 0.74f, 1f) : new Color(1f, 0.74f, 0.62f, 1f);
            if (mapId == "Aquatic") return rider ? new Color(0.78f, 0.96f, 0.96f, 1f) : new Color(0.68f, 0.92f, 0.94f, 1f);
            if (mapId == "Sky") return rider ? new Color(1f, 0.94f, 0.82f, 1f) : new Color(1f, 0.9f, 0.96f, 1f);
            if (mapId != "Tropical") return Color.white;
            if (mob.StartsWith("Dryad Rider", StringComparison.Ordinal)) return new Color(0.86f, 1f, 0.78f, 1f);
            if (mob.StartsWith("Dryad", StringComparison.Ordinal)) return new Color(0.74f, 1f, 0.86f, 1f);
            if (mob.StartsWith("Satyr", StringComparison.Ordinal)) return new Color(1f, 0.88f, 0.7f, 1f);
            return Color.white;
        }

        /// <summary>Why a locked exploration field refuses entry.</summary>
        public static string LockText(string regionId)
        {
            var def = ExploreRegions.ForRegion(regionId);
            if (string.IsNullOrEmpty(def.regionId)) return Loc.Current == Lang.EN ? "LOCKED" : ExploreRegions.Accent("ĐÃ KHÓA");
            return Loc.Current == Lang.EN ? def.lockEn : ExploreRegions.Accent(def.lockVi);
        }

        /// <summary>"BÍ MẬT x/10" for an outdoor map that has secrets, empty otherwise.</summary>
        public static string CounterFor(string mapId)
        {
            var def = OutdoorMaps.Find(mapId);
            if (string.IsNullOrEmpty(def.regionId)) return "";
            var data = ExploreLayout.Parse(Resources.Load<TextAsset>(def.layoutRes)?.text);
            return data.secrets.Count == 0 ? "" : CounterText(ExploreLedger.FoundCount(data.secrets), data.secrets.Count);
        }

        void OnDestroy()
        {
            if (Live == this) Live = null;
        }
    }
}
