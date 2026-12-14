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
                ScaleFormula();
                RecLevels();
                TicketIconLoads();
                CaveClock();
                CaveLayoutDense();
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

        static void ScaleFormula()
        {
            Check(DungeonScaling.Level(0, 1, 3, 18) == 18 && DungeonScaling.Level(0, 5, 14, 18) == 22, "camp levels");
            Check(DungeonScaling.Level(1, 1, 17, 18) == 23, "marsh 1");
            Check(DungeonScaling.Level(2, 5, 42, 18) == 42 && DungeonScaling.Level(2, 5, 42, 40) == 54, "pass 5");
            Check(DungeonScaling.Level(0, 1, 3, 1) == 3, "low hero gets rec");
            Check(DungeonScaling.Mul(3) == 1f && DungeonScaling.Mul(1) == 0.75f && DungeonScaling.Mul(18) == 6f, "mul");
        }

        static void RecLevels()
        {
            var want = new[] { new[] { 3, 5, 8, 11, 14 }, new[] { 17, 19, 22, 25, 28 }, new[] { 31, 33, 36, 39, 42 } };
            for (int d = 0; d < 3; d++)
                for (int s = 1; s <= 5; s++)
                    Check(DungeonCatalog.StageAt(d, s).level == want[d][s - 1], "rec level d" + d + " s" + s + " = " + DungeonCatalog.StageAt(d, s).level);
        }

        static void CaveClock()
        {
            Check(CaveRun.Seconds == 1800f, "cave 30 min");
            Check(CaveRun.ClockOf(1800f) == "30:00", "clock 1800 = " + CaveRun.ClockOf(1800f));
            Check(CaveRun.ClockOf(61f) == "01:01", "clock 61 = " + CaveRun.ClockOf(61f));
            Check(CaveRun.ClockOf(0.4f) == "00:01", "clock rounds up = " + CaveRun.ClockOf(0.4f));
            Check(EntryRules.Daily(EntryRules.CaveId) == 2, "cave 2 a day");
        }

        static void CaveLayoutDense()
        {
            string volc = Resources.Load<TextAsset>("World/OutdoorMaps/Volcanic_Layout")?.text ?? "";
            string cave = Resources.Load<TextAsset>("World/OutdoorMaps/Cave_Layout")?.text ?? "";
            const string entry = "\"mob\"\\s*:\\s*\"[^\"]+\",\\s*\"sheet\"";
            int a = System.Text.RegularExpressions.Regex.Matches(volc, entry).Count;
            int b = System.Text.RegularExpressions.Regex.Matches(cave, entry).Count;
            Check(a > 0 && b == 2 * a, "cave mobs " + b + " want " + (2 * a));
            Check(!cave.Contains("\"boss\": true") && !cave.Contains("\"boss\": {"), "cave has no boss");
            Check(System.Text.RegularExpressions.Regex.Matches(cave, "\"mob\"").Count == b, "cave: only mob entries");
            Check(OutdoorMaps.Find("Cave").layoutRes == "World/OutdoorMaps/Cave_Layout", "cave layout");
            Check(OutdoorMaps.Find("Cave").manifestRes == "World/OutdoorMaps/Volcanic_ArtKit_Manifest", "cave art = volcanic");
        }

        static void TicketIconLoads()
        {
            var s = UiKit.Get(UiKit.ItemIcon(EntryRules.TicketId));
            Check(s != null && s.name == "UI_Item_DungeonTicket", "ticket icon: " + (s != null ? s.name : "null"));
            foreach (var n in new[] { "Trap_Fire_Off", "Trap_Fire_Warn", "Trap_Fire_On", "Trap_ArrowSlot", "Trap_Arrow", "Trap_Spike" })
                Check(Resources.Load<Sprite>("World/Dungeon/Traps/" + n) != null, "trap sprite " + n);
        }

        static void DropRate()
        {
            Check(EntryRules.DropRoll(0.049f) && !EntryRules.DropRoll(0.05f), "drop 5%");
        }
    }
}
