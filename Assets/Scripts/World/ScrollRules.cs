using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Teleport scroll rules (Việc 3): buying from the gem shop, the 99 cap, the forever VIP scroll,
    /// charging a flight, training drop rolls, and the named "last spot" a scroll can fly back to.
    /// Scrolls are bag items; owning the VIP scroll = one teleport_scroll_vip in the bag.</summary>
    public static class ScrollRules
    {
        public const string Id = "teleport_scroll";
        public const string VipId = "teleport_scroll_vip";
        public const int PackSize = 10, PackPrice = 3, VipPrice = 799, Cap = 99;
        public const float MobChance = 0.005f, BossChance = 0.20f;
        public const float GateRadius = 6f, GroundRadius = 12f;

        static string BackKey(string part) => WorldCatalog.SavePrefix + "scroll.back." + part;

        public static int Count => WorldSave.GetQty(Id);
        public static bool HasVip => WorldSave.GetQty(VipId) > 0;

        public static bool CanBuyPack() => Count + PackSize <= Cap && Gems.Count >= PackPrice;

        public static bool BuyPack()
        {
            if (Count + PackSize > Cap || !Gems.Spend(PackPrice)) return false;
            WorldSave.AddItem(Id, PackSize);
            return true;
        }

        public static bool CanBuyVip() => !HasVip && Gems.Count >= VipPrice;

        public static bool BuyVip()
        {
            if (HasVip || !Gems.Spend(VipPrice)) return false;
            WorldSave.AddItem(VipId, 1);
            return true;
        }

        public static bool CanUse() => HasVip || Count > 0;

        /// <summary>Pays for one flight. The VIP scroll flies free; otherwise one normal scroll goes.</summary>
        public static bool Charge()
        {
            if (HasVip) return true;
            return WorldSave.RemoveItem(Id, 1);
        }

        /// <summary>1 when a kill drops a scroll: roll under the chance and the bag not full.</summary>
        public static int DropRoll(bool boss, float roll, int have)
        {
            if (have >= Cap) return 0;
            return roll < (boss ? BossChance : MobChance) ? 1 : 0;
        }

        /// <summary>"LÀNG" for the village; "&lt;MAP&gt; – CỔNG" near the gate; "&lt;MAP&gt; – BÃI &lt;MOB&gt;" near a ground; else "&lt;MAP&gt;".</summary>
        public static string PlaceName(string mapName, Vector2 pos, Vector2 gate, IList<MapGround> grounds)
        {
            if (string.IsNullOrEmpty(mapName)) return "LÀNG";
            string map = mapName.ToUpperInvariant();
            if (Vector2.Distance(pos, gate) <= GateRadius) return map + " – CỔNG";
            float best = GroundRadius;
            string mob = null;
            if (grounds != null)
                for (int i = 0; i < grounds.Count; i++)
                {
                    float d = Vector2.Distance(pos, grounds[i].world);
                    if (d <= best) { best = d; mob = grounds[i].mob; }
                }
            return string.IsNullOrEmpty(mob) ? map : map + " – BÃI " + mob.ToUpperInvariant();
        }

        /// <summary>Remembers where the hero stood before a scroll flight. mapId "" = the village.</summary>
        public static void SaveBack(string mapId, Vector2 pos, string name)
        {
            PlayerPrefs.SetString(BackKey("map"), mapId ?? "");
            PlayerPrefs.SetFloat(BackKey("x"), pos.x);
            PlayerPrefs.SetFloat(BackKey("y"), pos.y);
            PlayerPrefs.SetString(BackKey("name"), name ?? "");
            PlayerPrefs.Save();
        }

        public static bool HasBack => PlayerPrefs.HasKey(BackKey("map"));
        public static string BackMap => PlayerPrefs.GetString(BackKey("map"), "");
        public static Vector2 BackPos => new Vector2(PlayerPrefs.GetFloat(BackKey("x"), 0f), PlayerPrefs.GetFloat(BackKey("y"), 0f));
        public static string BackName => PlayerPrefs.GetString(BackKey("name"), "");
    }
}
