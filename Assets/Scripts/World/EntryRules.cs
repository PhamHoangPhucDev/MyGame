using System;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Daily entries (Việc 4): each dungeon 3 a day, the Training Cave 2 a day, reset at local midnight.
    /// A dungeon ticket (bag item, 5 gems in the gem shop, 5% from outdoor bosses) adds one entry today to the chosen place.</summary>
    public static class EntryRules
    {
        public const string TicketId = "dungeon_ticket";
        public const string CaveId = "cave";
        public const int TicketPrice = 5, DungeonDaily = 3, CaveDaily = 2;
        public const float TicketChance = 0.05f;

        /// <summary>Clock seam for tests; the game uses the device's local time.</summary>
        public static Func<DateTime> Now = () => DateTime.Now;

        public static string Place(int dungeon) => "dg" + dungeon;

        static string Day(DateTime t) => t.ToString("yyyyMMdd");
        public static string UsedKey(string place, DateTime day) => WorldCatalog.SavePrefix + "entries." + place + "." + Day(day);
        public static string BonusKey(string place, DateTime day) => WorldCatalog.SavePrefix + "entries.bonus." + place + "." + Day(day);

        public static int Daily(string place) => place == CaveId ? CaveDaily : DungeonDaily;
        static int Used(string place) => PlayerPrefs.GetInt(UsedKey(place, Now()), 0);
        static int Bonus(string place) => PlayerPrefs.GetInt(BonusKey(place, Now()), 0);

        public static int Left(string place) => Mathf.Max(0, Daily(place) + Bonus(place) - Used(place));
        public static string Line(string place) => "LƯỢT " + Left(place) + "/" + Daily(place);

        /// <summary>Takes one entry; false and no change when none is left.</summary>
        public static bool TrySpend(string place)
        {
            if (Left(place) <= 0) return false;
            PlayerPrefs.SetInt(UsedKey(place, Now()), Used(place) + 1);
            PlayerPrefs.Save();
            return true;
        }

        public static int Tickets => WorldSave.GetQty(TicketId);

        /// <summary>One ticket gives one more entry today to this place.</summary>
        public static bool UseTicket(string place)
        {
            if (Tickets <= 0) return false;
            WorldSave.RemoveItem(TicketId, 1);
            PlayerPrefs.SetInt(BonusKey(place, Now()), Bonus(place) + 1);
            PlayerPrefs.Save();
            return true;
        }

        public static bool CanBuyTicket() => Gems.Count >= TicketPrice && Tickets < 99;

        public static bool BuyTicket()
        {
            if (Tickets >= 99 || !Gems.Spend(TicketPrice)) return false;
            WorldSave.AddItem(TicketId, 1);
            return true;
        }

        public static bool DropRoll(float roll) => roll < TicketChance;

        /// <summary>Roll seam for tests.</summary>
        public static Func<float> Roll = () => UnityEngine.Random.value;

        /// <summary>An outdoor-map boss died while training: 5% for one ticket (not in dungeons or the cave).</summary>
        public static void OnFieldBoss()
        {
            if (!CampMap.IsOn || DungeonRun.Active || CampMap.LiveId == "Cave") return;
            if (Tickets >= 99 || !DropRoll(Roll())) return;
            WorldSave.AddItem(TicketId, 1);
            HudToast.Show("+1 VÉ PHÓ BẢN", UiKit.Get(UiKit.ItemIcon(TicketId)));
        }
    }
}
