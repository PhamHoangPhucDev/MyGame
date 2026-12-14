using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>EditMode checks for the revive work (Việc 2). Run: GameplayPrototype.ReviveTests.Run() through script run.
    /// Save keys it touches are put back at the end.</summary>
    public static class ReviveTests
    {
        static readonly string[] Keys = { WorldCatalog.SavePrefix + "gems", WorldCatalog.SavePrefix + "gems.starter" };

        public static string Run()
        {
            var had = new bool[Keys.Length];
            var was = new int[Keys.Length];
            for (int i = 0; i < Keys.Length; i++) { had[i] = PlayerPrefs.HasKey(Keys[i]); was[i] = PlayerPrefs.GetInt(Keys[i], 0); }
            try
            {
                PriceDoubles();
                GemsNeverNegative();
                SpendFailsWhenShort();
                SpendTakes();
                StarterOnlyOnce();
                ResetRunResetsPrice();
                GemIconExists();
            }
            finally
            {
                for (int i = 0; i < Keys.Length; i++)
                {
                    if (had[i]) PlayerPrefs.SetInt(Keys[i], was[i]);
                    else PlayerPrefs.DeleteKey(Keys[i]);
                }
                PlayerPrefs.Save();
                ReviveRules.ResetRun();
            }
            return "PASS";
        }

        static void SetGems(int n)
        {
            Gems.Add(-Gems.Count);
            Gems.Add(n);
        }

        static void PriceDoubles()
        {
            int[] want = { 5, 10, 20, 40, 40, 40 };
            for (int i = 0; i < want.Length; i++) Check(ReviveRules.Price(i) == want[i], "price " + i + "=" + ReviveRules.Price(i));
        }

        static void GemsNeverNegative()
        {
            SetGems(3);
            Gems.Add(-999);
            Check(Gems.Count == 0, "never negative " + Gems.Count);
        }

        static void SpendFailsWhenShort()
        {
            SetGems(4);
            Check(!Gems.Spend(5), "spend short returns false");
            Check(Gems.Count == 4, "spend short keeps " + Gems.Count);
        }

        static void SpendTakes()
        {
            SetGems(12);
            Check(Gems.Spend(5), "spend ok");
            Check(Gems.Count == 7, "spend takes " + Gems.Count);
        }

        static void StarterOnlyOnce()
        {
            PlayerPrefs.DeleteKey(Keys[1]);
            SetGems(0);
            Check(Gems.GrantStarterOnce(), "starter first");
            Check(Gems.Count == 20, "starter gives 20 " + Gems.Count);
            Check(!Gems.GrantStarterOnce(), "starter second");
            Check(Gems.Count == 20, "starter once " + Gems.Count);
        }

        static void ResetRunResetsPrice()
        {
            ReviveRules.ResetRun();
            ReviveRules.NoteRevive();
            ReviveRules.NoteRevive();
            Check(ReviveRules.UsedThisRun == 2 && ReviveRules.Price(ReviveRules.UsedThisRun) == 20, "two revives -> 20");
            ReviveRules.ResetRun();
            Check(ReviveRules.Price(ReviveRules.UsedThisRun) == 5, "reset -> 5");
        }

        static void GemIconExists()
        {
            var s = Resources.Load<Sprite>("UI/Gems/UI_Icon_Gem");
            Check(s != null, "gem icon");
            Check(s.texture.width == 16 && s.texture.height == 16, "gem icon 16x16");
        }

        static void Check(bool ok, string name)
        {
            if (!ok) throw new System.Exception("ReviveTests " + name);
        }
    }
}
