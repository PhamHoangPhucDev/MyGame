using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>EditMode checks for the gem shop and teleport scrolls (Việc 3). Run: GameplayPrototype.GemShopTests.Run()
    /// through script run. Save keys it touches are put back at the end.</summary>
    public static class GemShopTests
    {
        static readonly string[] Keys =
        {
            WorldCatalog.SavePrefix + "gems",
            WorldCatalog.SavePrefix + "item.teleport_scroll",
            WorldCatalog.SavePrefix + "item.teleport_scroll_vip",
            WorldCatalog.SavePrefix + "scroll.back.map",
            WorldCatalog.SavePrefix + "scroll.back.x",
            WorldCatalog.SavePrefix + "scroll.back.y",
            WorldCatalog.SavePrefix + "scroll.back.name",
        };

        public static string Run()
        {
            var had = new bool[Keys.Length];
            var ints = new int[Keys.Length];
            var floats = new float[Keys.Length];
            var strs = new string[Keys.Length];
            for (int i = 0; i < Keys.Length; i++)
            {
                had[i] = PlayerPrefs.HasKey(Keys[i]);
                ints[i] = PlayerPrefs.GetInt(Keys[i], 0);
                floats[i] = PlayerPrefs.GetFloat(Keys[i], 0f);
                strs[i] = PlayerPrefs.GetString(Keys[i], "");
            }
            try
            {
                ItemsDefined();
                PackBuys();
                PackShort();
                PackCap();
                VipBuysOnce();
                VipUseFree();
                ChargeNormal();
                DropRates();
                PlaceNames();
                BackRoundTrip();
                ScrollIconsLoad();
            }
            finally
            {
                for (int i = 0; i < Keys.Length; i++)
                {
                    PlayerPrefs.DeleteKey(Keys[i]);
                    if (!had[i]) continue;
                    if (Keys[i].EndsWith(".x") || Keys[i].EndsWith(".y")) PlayerPrefs.SetFloat(Keys[i], floats[i]);
                    else if (Keys[i].EndsWith(".map") || Keys[i].EndsWith(".name")) PlayerPrefs.SetString(Keys[i], strs[i]);
                    else PlayerPrefs.SetInt(Keys[i], ints[i]);
                }
                PlayerPrefs.Save();
            }
            return "PASS";
        }

        static void SetGems(int n) { Gems.Add(-Gems.Count); Gems.Add(n); }

        static void SetScrolls(int n, bool vip)
        {
            WorldSave.RemoveItem(ScrollRules.Id, WorldSave.GetQty(ScrollRules.Id));
            WorldSave.RemoveItem(ScrollRules.VipId, WorldSave.GetQty(ScrollRules.VipId));
            if (n > 0) WorldSave.AddItem(ScrollRules.Id, n);
            if (vip) WorldSave.AddItem(ScrollRules.VipId, 1);
        }

        static void ItemsDefined()
        {
            var a = WorldContent.FindItem(ScrollRules.Id);
            var b = WorldContent.FindItem(ScrollRules.VipId);
            Check(a.id == ScrollRules.Id && a.stack == 99 && a.buy == 0 && a.sell == 0 && a.kind == ItemKind.Consumable, "scroll item");
            Check(b.id == ScrollRules.VipId && b.stack == 1 && b.buy == 0 && b.sell == 0 && b.kind == ItemKind.Consumable, "vip item");
        }

        static void PackBuys()
        {
            SetGems(5); SetScrolls(0, false);
            Check(ScrollRules.BuyPack(), "pack buys");
            Check(Gems.Count == 2 && ScrollRules.Count == 10, "pack takes 3 gives 10: " + Gems.Count + "/" + ScrollRules.Count);
        }

        static void PackShort()
        {
            SetGems(2); SetScrolls(0, false);
            Check(!ScrollRules.CanBuyPack() && !ScrollRules.BuyPack(), "pack short refused");
            Check(Gems.Count == 2 && ScrollRules.Count == 0, "pack short keeps");
        }

        static void PackCap()
        {
            SetGems(9); SetScrolls(90, false);
            Check(!ScrollRules.CanBuyPack() && !ScrollRules.BuyPack(), "pack at 90 refused");
            Check(Gems.Count == 9 && ScrollRules.Count == 90, "pack at 90 keeps");
            SetScrolls(89, false);
            Check(ScrollRules.BuyPack() && ScrollRules.Count == 99 && Gems.Count == 6, "pack at 89 -> 99");
        }

        static void VipBuysOnce()
        {
            SetGems(800); SetScrolls(0, false);
            Check(!ScrollRules.HasVip && ScrollRules.CanBuyVip(), "vip can buy");
            Check(ScrollRules.BuyVip() && Gems.Count == 1 && ScrollRules.HasVip, "vip bought");
            SetGems(800);
            Check(!ScrollRules.CanBuyVip() && !ScrollRules.BuyVip() && Gems.Count == 800, "vip only once");
            SetGems(798); SetScrolls(0, false);
            Check(!ScrollRules.BuyVip() && Gems.Count == 798 && !ScrollRules.HasVip, "vip short");
        }

        static void VipUseFree()
        {
            SetScrolls(5, true);
            Check(ScrollRules.CanUse() && ScrollRules.Charge() && ScrollRules.Count == 5, "vip charge keeps scrolls");
        }

        static void ChargeNormal()
        {
            SetScrolls(2, false);
            Check(ScrollRules.Charge() && ScrollRules.Count == 1, "charge takes one");
            SetScrolls(0, false);
            Check(!ScrollRules.CanUse() && !ScrollRules.Charge(), "charge empty refused");
        }

        static void DropRates()
        {
            Check(ScrollRules.DropRoll(false, 0.004f, 0) == 1, "mob drop");
            Check(ScrollRules.DropRoll(false, 0.005f, 0) == 0, "mob no drop");
            Check(ScrollRules.DropRoll(true, 0.19f, 0) == 1, "boss drop");
            Check(ScrollRules.DropRoll(true, 0.2f, 0) == 0, "boss no drop");
            Check(ScrollRules.DropRoll(true, 0f, 99) == 0, "full no drop");
        }

        static void PlaceNames()
        {
            var grounds = new List<MapGround> { new MapGround { world = new Vector2(20f, 0f), mob = "Dryad" } };
            Vector2 gate = Vector2.zero;
            Check(ScrollRules.PlaceName("Tropical", new Vector2(3f, 0f), gate, grounds) == "TROPICAL – CỔNG", "gate name");
            Check(ScrollRules.PlaceName("Tropical", new Vector2(25f, 0f), gate, grounds) == "TROPICAL – BÃI DRYAD", "ground name");
            Check(ScrollRules.PlaceName("Tropical", new Vector2(60f, 0f), gate, grounds) == "TROPICAL", "map name");
            Check(ScrollRules.PlaceName("", new Vector2(60f, 0f), gate, grounds) == "LÀNG", "village name");
        }

        static void BackRoundTrip()
        {
            ScrollRules.SaveBack("zone_field_tropical", new Vector2(12.5f, -3f), "TROPICAL – BÃI DRYAD");
            Check(ScrollRules.HasBack && ScrollRules.BackMap == "zone_field_tropical" && ScrollRules.BackPos == new Vector2(12.5f, -3f)
                  && ScrollRules.BackName == "TROPICAL – BÃI DRYAD", "back round trip");
            ScrollRules.SaveBack("", new Vector2(1f, 2f), "LÀNG");
            Check(ScrollRules.HasBack && ScrollRules.BackMap == "" && ScrollRules.BackName == "LÀNG", "back village");
        }

        static void ScrollIconsLoad()
        {
            string[] ids = { ScrollRules.Id, ScrollRules.VipId };
            string[] want = { "UI_Item_TeleportScroll", "UI_Item_TeleportScrollVip" };
            for (int i = 0; i < 2; i++)
            {
                var s = UiKit.Get(UiKit.ItemIcon(ids[i]));
                Check(UiKit.ItemIcon(ids[i]) == want[i] && s != null && s.name == want[i]
                      && s.rect.width == 16f && s.rect.height == 16f, "icon " + ids[i]);
            }
        }

        static void Check(bool ok, string name)
        {
            if (!ok) throw new System.Exception("GemShopTests " + name);
        }
    }
}
