using System;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Teleport scrolls dropped while training on outdoor maps (Việc 3): mob 0.5 %, boss 20 %, never in a dungeon,
    /// none past 99 — then "TÚI PHÙ ĐÃ ĐẦY" at most once per map visit.</summary>
    public static class ScrollDrops
    {
        /// <summary>Roll source; tests swap it to force a drop.</summary>
        public static Func<float> Roll = () => UnityEngine.Random.value;

        static bool _fullShown;

        public static void ResetRun() => _fullShown = false;

        public static void OnMobKilled(bool boss)
        {
            if (!CampMap.IsOn || DungeonRun.Active) return;
            float roll = Roll();
            int have = ScrollRules.Count;
            if (have >= ScrollRules.Cap)
            {
                if (roll < (boss ? ScrollRules.BossChance : ScrollRules.MobChance) && !_fullShown)
                {
                    _fullShown = true;
                    HudToast.Show("TÚI PHÙ ĐÃ ĐẦY", UiKit.Get(UiKit.ItemIcon(ScrollRules.Id)));
                }
                return;
            }
            if (ScrollRules.DropRoll(boss, roll, have) == 0) return;
            WorldSave.AddItem(ScrollRules.Id, 1);
            HudToast.Show("+1 PHÙ DỊCH CHUYỂN", UiKit.Get(UiKit.ItemIcon(ScrollRules.Id)));
        }
    }
}
