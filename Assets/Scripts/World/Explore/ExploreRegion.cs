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

        void OnDestroy()
        {
            if (Live == this) Live = null;
        }
    }
}
