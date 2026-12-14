using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>16x16 map head icons, one per mob kind, in Resources/UI/MapTravel/Heads. Unknown mobs get a "?".</summary>
    public static class MapHeads
    {
        const string Root = "UI/MapTravel/Heads/Head_";
        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static Sprite Get(string mob)
        {
            string key = string.IsNullOrEmpty(mob) ? "Unknown" : mob.Replace(" ", "");
            if (Cache.TryGetValue(key, out var hit) && hit != null) return hit;
            var s = Resources.Load<Sprite>(Root + key);
            if (s == null) s = Resources.Load<Sprite>(Root + "Unknown");
            Cache[key] = s;
            return s;
        }
    }
}
