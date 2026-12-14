using System;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Kim cương: the rare currency (top-up later, rare boss drops). Saved with the world save prefix, never below 0.</summary>
    public static class Gems
    {
        static string Key => WorldCatalog.SavePrefix + "gems";
        static string StarterKey => WorldCatalog.SavePrefix + "gems.starter";
        public const int Starter = 20;

        public static event Action<int> Changed;

        public static int Count => PlayerPrefs.GetInt(Key, 0);

        public static void Add(int n)
        {
            if (n == 0) return;
            PlayerPrefs.SetInt(Key, Mathf.Max(0, Count + n));
            PlayerPrefs.Save();
            Changed?.Invoke(n);
        }

        public static bool Spend(int n)
        {
            if (n < 0 || Count < n) return false;
            Add(-n);
            return true;
        }

        /// <summary>One-time welcome gift so revive-in-place can be tried at once. True the first time only.</summary>
        public static bool GrantStarterOnce()
        {
            if (PlayerPrefs.GetInt(StarterKey, 0) == 1) return false;
            PlayerPrefs.SetInt(StarterKey, 1);
            Add(Starter);
            return true;
        }
    }
}
