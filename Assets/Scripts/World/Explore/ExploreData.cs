using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    public enum SecretKind { Bush, Crack, Falls, Canopy }

    /// <summary>One hidden passage in an outdoor layout. Positions are layout pixels (top-left origin).</summary>
    public struct SecretSpec
    {
        public string id;
        public SecretKind kind;
        public Vector2 px;
        public Vector2 sizePx;
        public string chestId;
    }

    public struct ExploreChestSpec
    {
        public string id;
        public string itemId;
        public int amount;
        public int coins;
        public Vector2 px;
    }

    public struct ExploreBossSpec
    {
        public string mob;
        public Vector2 px;
        public int lv;
        public string gearId;
        public bool present;
    }

    public sealed class ExploreLayoutData
    {
        public List<SecretSpec> secrets = new List<SecretSpec>();
        public List<ExploreChestSpec> chests = new List<ExploreChestSpec>();
        public ExploreBossSpec boss;
    }

    /// <summary>Reads the "secrets", "chests" and "boss" keys of an outdoor layout; other keys are ignored.</summary>
    public static class ExploreLayout
    {
        [Serializable] class RawSecret { public string id; public string kind; public float x, y, w, h; public string chest; }
        [Serializable] class RawChest { public string id; public string item; public int amount; public int coins; public float x, y; }
        [Serializable] class RawBoss { public string mob; public float x, y; public int lv; public string gear; }
        [Serializable] class Raw { public RawSecret[] secrets; public RawChest[] chests; public RawBoss boss; }

        public static ExploreLayoutData Parse(string json)
        {
            var data = new ExploreLayoutData();
            if (string.IsNullOrEmpty(json)) return data;
            Raw raw;
            try { raw = JsonUtility.FromJson<Raw>(json); }
            catch (ArgumentException) { return data; }
            if (raw == null) return data;
            if (raw.secrets != null)
                foreach (var s in raw.secrets)
                {
                    if (s == null || string.IsNullOrEmpty(s.id) || !Enum.TryParse(s.kind, true, out SecretKind kind)) continue;
                    data.secrets.Add(new SecretSpec { id = s.id, kind = kind, px = new Vector2(s.x, s.y), sizePx = new Vector2(s.w, s.h), chestId = s.chest ?? "" });
                }
            if (raw.chests != null)
                foreach (var c in raw.chests)
                {
                    if (c == null || string.IsNullOrEmpty(c.id)) continue;
                    data.chests.Add(new ExploreChestSpec { id = c.id, itemId = c.item ?? "", amount = c.amount, coins = c.coins, px = new Vector2(c.x, c.y) });
                }
            // JsonUtility fills a missing object with defaults, so a boss counts only when it names a mob.
            if (raw.boss != null && !string.IsNullOrEmpty(raw.boss.mob))
                data.boss = new ExploreBossSpec { mob = raw.boss.mob, px = new Vector2(raw.boss.x, raw.boss.y), lv = raw.boss.lv, gearId = raw.boss.gear ?? "", present = true };
            return data;
        }
    }
}
