using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>EditMode checks for the dungeon job (Việc 4): entries, tickets, scaling. Run: GameplayPrototype.DungeonJobTests.Run()
    /// through script run. Save keys it touches are put back at the end.</summary>
    public static class DungeonJobTests
    {
        static readonly DateTime Day1 = new DateTime(2026, 12, 14, 23, 59, 0);
        static readonly DateTime Day2 = new DateTime(2026, 12, 15, 0, 1, 0);

        static List<string> Keys()
        {
            var keys = new List<string> { WorldCatalog.SavePrefix + "gems", WorldCatalog.SavePrefix + "item." + EntryRules.TicketId };
            foreach (var day in new[] { Day1, Day2, DateTime.Now })
                foreach (var place in new[] { "dg0", "dg1", "dg2", EntryRules.CaveId })
                {
                    keys.Add(EntryRules.UsedKey(place, day));
                    keys.Add(EntryRules.BonusKey(place, day));
                }
            return keys;
        }

        public static string Run()
        {
            var keys = Keys();
            var had = new bool[keys.Count];
            var ints = new int[keys.Count];
            for (int i = 0; i < keys.Count; i++) { had[i] = PlayerPrefs.HasKey(keys[i]); ints[i] = PlayerPrefs.GetInt(keys[i], 0); }
            var clock = EntryRules.Now;
            try
            {
                TicketDefined();
                DailyCounts();
                PlacesSeparate();
                TicketAddsOne();
                BuyTicket();
                DayRollover();
                DropRate();
            }
            catch (Exception e) { return "FAIL " + e.Message; }
            finally
            {
                EntryRules.Now = clock;
                for (int i = 0; i < keys.Count; i++)
                {
                    PlayerPrefs.DeleteKey(keys[i]);
                    if (had[i]) PlayerPrefs.SetInt(keys[i], ints[i]);
                }
                PlayerPrefs.Save();
            }
            return "PASS";
        }

        static void Check(bool ok, string what) { if (!ok) throw new Exception(what); }
        static void SetGems(int n) { Gems.Add(-Gems.Count); Gems.Add(n); }
        static void SetTickets(int n)
        {
            WorldSave.RemoveItem(EntryRules.TicketId, WorldSave.GetQty(EntryRules.TicketId));
            if (n > 0) WorldSave.AddItem(EntryRules.TicketId, n);
        }

        static void Fresh(DateTime day)
        {
            EntryRules.Now = () => day;
            foreach (var place in new[] { "dg0", "dg1", "dg2", EntryRules.CaveId })
            {
                PlayerPrefs.DeleteKey(EntryRules.UsedKey(place, day));
                PlayerPrefs.DeleteKey(EntryRules.BonusKey(place, day));
            }
        }

        static void TicketDefined()
        {
            var t = WorldContent.FindItem(EntryRules.TicketId);
            Check(t.id == EntryRules.TicketId && t.kind == ItemKind.Consumable && t.stack == 99 && t.sell == 0 && t.buy == 0
                  && t.displayName == "Vé phó bản", "ticket item");
        }

        static void DailyCounts()
        {
            Fresh(Day1);
            string dg = EntryRules.Place(0);
            Check(dg == "dg0" && EntryRules.Left(dg) == 3 && EntryRules.Line(dg) == "LƯỢT 3/3", "fresh 3/3: " + EntryRules.Line(dg));
            Check(EntryRules.TrySpend(dg) && EntryRules.TrySpend(dg) && EntryRules.TrySpend(dg), "three spends");
            Check(!EntryRules.TrySpend(dg) && EntryRules.Left(dg) == 0 && EntryRules.Line(dg) == "LƯỢT 0/3", "fourth refused");
            Check(EntryRules.Left(EntryRules.CaveId) == 2 && EntryRules.Line(EntryRules.CaveId) == "LƯỢT 2/2", "cave 2/2");
        }

        static void PlacesSeparate()
        {
            Fresh(Day1);
            EntryRules.TrySpend("dg0");
            Check(EntryRules.Left("dg0") == 2 && EntryRules.Left("dg1") == 3, "places separate");
        }

        static void TicketAddsOne()
        {
            Fresh(Day1);
            for (int i = 0; i < 3; i++) EntryRules.TrySpend("dg0");
            SetTickets(1);
            Check(EntryRules.Tickets == 1 && EntryRules.UseTicket("dg0"), "ticket used");
            Check(EntryRules.Left("dg0") == 1 && EntryRules.Tickets == 0 && EntryRules.Line("dg0") == "LƯỢT 1/3", "ticket +1: " + EntryRules.Line("dg0"));
            Check(!EntryRules.UseTicket("dg0") && EntryRules.Left("dg0") == 1, "no ticket refused");
            Check(EntryRules.TrySpend("dg0") && EntryRules.Left("dg0") == 0, "bonus spent");
        }

        static void BuyTicket()
        {
            SetGems(6); SetTickets(0);
            Check(EntryRules.BuyTicket() && Gems.Count == 1 && EntryRules.Tickets == 1, "buy ticket");
            SetGems(4); SetTickets(0);
            Check(!EntryRules.BuyTicket() && Gems.Count == 4 && EntryRules.Tickets == 0, "buy short");
        }

        static void DayRollover()
        {
            Fresh(Day1);
            for (int i = 0; i < 3; i++) EntryRules.TrySpend("dg0");
            Check(EntryRules.Left("dg0") == 0, "day1 spent");
            Fresh(Day2);
            Check(EntryRules.Left("dg0") == 3, "day2 reset");
        }

        static void DropRate()
        {
            Check(EntryRules.DropRoll(0.049f) && !EntryRules.DropRoll(0.05f), "drop 5%");
        }
    }
}
