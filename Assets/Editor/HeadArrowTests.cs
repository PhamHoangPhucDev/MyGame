using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Tests for the NPC head icon on R and the tap arrow on monsters. Run: HeadArrowTests.Run().</summary>
    public static class HeadArrowTests
    {
        public static string Run()
        {
            PreferChosenOnlyInRadius();
            return "PASS";
        }

        static void Check(bool ok, string what)
        {
            if (!ok) throw new System.Exception("HeadArrowTests FAIL: " + what);
        }

        static void PreferChosenOnlyInRadius()
        {
            Check(CombatTargeting.PreferChosen(true, 1.0f, 1.8f), "alive, in radius: prefer");
            Check(!CombatTargeting.PreferChosen(true, 2.5f, 1.8f), "out of radius: no");
            Check(!CombatTargeting.PreferChosen(false, 0.5f, 1.8f), "dead: no");
        }
    }
}
