using UnityEngine;

namespace GameplayPrototype
{
    public enum PetSkillSlot { Active1, Active2, Passive1, Passive2 }
    public enum PetSkillKind { Damage, Control, Support, Buff, ThresholdBuff }

    public struct PetSkillDef
    {
        public string id;
        public string species;
        public PetSkillSlot slot;
        public PetSkillKind kind;
        public float baseCooldown;
        public float duration;
        public float magnitude;
        public float magnitude2;
        public float range;
        public float hpThreshold;
    }

    /// <summary>Species skills unlocked by rarity. Numbers are the approved design table.</summary>
    public static class PetSkills
    {
        public static int UnlockTier(PetSkillSlot slot)
        {
            if (slot == PetSkillSlot.Active2) return 3;
            if (slot == PetSkillSlot.Passive1) return 4;
            if (slot == PetSkillSlot.Passive2) return 5;
            return 2;
        }

        public static float BuffScale(int rarity) => rarity >= 5 ? 1.3f : 1f;

        public static float Cooldown(PetSkillDef d, int rarity)
        {
            int steps = Mathf.Max(0, rarity - UnlockTier(d.slot));
            return d.baseCooldown * Mathf.Pow(0.9f, steps);
        }

        public static PetSkillDef Find(string id)
        {
            for (int i = 0; i < Table.Length; i++)
                if (Table[i].id == id) return Table[i];
            return default;
        }

        public static string DisplayName(string id)
        {
            switch (id)
            {
                case "dog_bark": return "Bark";
                case "dog_charge": return "Shield Rush";
                case "dog_loyal": return "Loyalty";
                case "dog_guard": return "Guardian";
                case "cat_combo": return "Claw Flurry";
                case "cat_pounce": return "Pounce";
                case "cat_agile": return "Agility";
                case "cat_ninelives": return "Nine Lives";
                case "fox_fire": return "Fox Fire";
                case "fox_illusion": return "Illusion";
                case "fox_trick": return "Cunning";
                case "fox_blessing": return "Fox Blessing";
                case "rabbit_stomp": return "Ground Stomp";
                case "rabbit_carrot": return "Carrot";
                case "rabbit_hop": return "Hop";
                case "rabbit_spring": return "Spring";
                case "wolf_iceclaw": return "Ice Claw";
                case "wolf_howl": return "Howl";
                case "wolf_pack": return "Pack";
                case "wolf_alpha": return "Alpha";
                case "dragon_breath": return "Fire Breath";
                case "dragon_rain": return "Fire Rain";
                case "dragon_scale": return "Dragon Scale";
                case "dragon_ward": return "Dragon Ward";
                default: return id;
            }
        }

        public static string Tag(PetSkillSlot slot)
        {
            switch (slot)
            {
                case PetSkillSlot.Active1: return "A1";
                case PetSkillSlot.Active2: return "A2";
                case PetSkillSlot.Passive1: return "P1";
                default: return "P2";
            }
        }

        /// <summary>One-line English description for the Pet board. Loc translates it.</summary>
        public static string Describe(string id)
        {
            switch (id)
            {
                case "dog_bark": return "Taunts nearby foes for 3s.";
                case "dog_charge": return "Shields you for 10% HP.";
                case "dog_loyal": return "You get +15% DEF.";
                case "dog_guard": return "Low HP: shield 20%, -20% damage.";
                case "cat_combo": return "3 quick claw hits.";
                case "cat_pounce": return "Leaps on a foe, makes it bleed.";
                case "cat_agile": return "You get +15% move speed.";
                case "cat_ninelives": return "Near death: dodge 1 hit, 1s immortal.";
                case "fox_fire": return "A fireball flies at a foe.";
                case "fox_illusion": return "A fox decoy pulls foes to it.";
                case "fox_trick": return "Your next hit deals +30%.";
                case "fox_blessing": return "You get +20% ATK.";
                case "rabbit_stomp": return "Stuns foes around the pet.";
                case "rabbit_carrot": return "Heals you 8% HP when hurt.";
                case "rabbit_hop": return "You get +20% move speed.";
                case "rabbit_spring": return "Low HP: heals you over time.";
                case "wolf_iceclaw": return "Icy claw that slows the foe.";
                case "wolf_howl": return "You get +15% ATK.";
                case "wolf_pack": return "You get +10% ATK and +10% DEF.";
                case "wolf_alpha": return "+25% ATK, next hit x1.5.";
                case "dragon_breath": return "Fire cone hits many foes.";
                case "dragon_rain": return "3 fireballs fall around a foe.";
                case "dragon_scale": return "You take 15% less damage.";
                case "dragon_ward": return "Shield 15% HP, reflect 20%.";
                default: return "";
            }
        }

        public static PetSkillDef[] For(string species, int rarity)
        {
            int n = 0;
            for (int i = 0; i < Table.Length; i++)
                if (Table[i].species == species && rarity >= UnlockTier(Table[i].slot)) n++;
            var list = new PetSkillDef[n];
            int w = 0;
            for (int i = 0; i < Table.Length; i++)
                if (Table[i].species == species && rarity >= UnlockTier(Table[i].slot))
                    list[w++] = Table[i];
            return list;
        }

        static PetSkillDef S(string id, string species, PetSkillSlot slot, PetSkillKind kind, float cd, float dur, float mag, float mag2, float range, float hp)
        {
            return new PetSkillDef
            {
                id = id, species = species, slot = slot, kind = kind,
                baseCooldown = cd, duration = dur, magnitude = mag, magnitude2 = mag2, range = range, hpThreshold = hp
            };
        }

        static readonly PetSkillDef[] Table =
        {
            S("dog_bark", "dog", PetSkillSlot.Active1, PetSkillKind.Control, 12f, 3f, 0f, 0f, 2.5f, 0f),
            S("dog_charge", "dog", PetSkillSlot.Active2, PetSkillKind.Support, 16f, 5f, 0.10f, 0f, 0f, 0f),
            S("dog_loyal", "dog", PetSkillSlot.Passive1, PetSkillKind.Buff, 24f, 10f, 0.15f, 0f, 0f, 0f),
            S("dog_guard", "dog", PetSkillSlot.Passive2, PetSkillKind.ThresholdBuff, 45f, 6f, 0.20f, 0.20f, 0f, 0.40f),

            S("cat_combo", "cat", PetSkillSlot.Active1, PetSkillKind.Damage, 8f, 0.6f, 0.60f, 3f, 0.9f, 0f),
            S("cat_pounce", "cat", PetSkillSlot.Active2, PetSkillKind.Damage, 14f, 3f, 2f, 0f, 4f, 0f),
            S("cat_agile", "cat", PetSkillSlot.Passive1, PetSkillKind.Buff, 20f, 8f, 0.15f, 0f, 0f, 0f),
            S("cat_ninelives", "cat", PetSkillSlot.Passive2, PetSkillKind.ThresholdBuff, 60f, 10f, 1f, 1f, 0f, 0.25f),

            S("fox_fire", "fox", PetSkillSlot.Active1, PetSkillKind.Damage, 9f, 0f, 1.5f, 0f, 4f, 0f),
            S("fox_illusion", "fox", PetSkillSlot.Active2, PetSkillKind.Control, 16f, 3f, 0f, 0f, 2.5f, 0f),
            S("fox_trick", "fox", PetSkillSlot.Passive1, PetSkillKind.Buff, 15f, 10f, 0.30f, 0f, 0f, 0f),
            S("fox_blessing", "fox", PetSkillSlot.Passive2, PetSkillKind.Buff, 30f, 10f, 0.20f, 0f, 0f, 0f),

            S("rabbit_stomp", "rabbit", PetSkillSlot.Active1, PetSkillKind.Damage, 10f, 1f, 1f, 0f, 1.5f, 0f),
            S("rabbit_carrot", "rabbit", PetSkillSlot.Active2, PetSkillKind.Support, 15f, 0f, 0.08f, 0f, 0f, 0.70f),
            S("rabbit_hop", "rabbit", PetSkillSlot.Passive1, PetSkillKind.Buff, 18f, 6f, 0.20f, 0f, 0f, 0f),
            S("rabbit_spring", "rabbit", PetSkillSlot.Passive2, PetSkillKind.ThresholdBuff, 40f, 6f, 0.03f, 0f, 0f, 0.40f),

            S("wolf_iceclaw", "wolf", PetSkillSlot.Active1, PetSkillKind.Damage, 9f, 2f, 1.5f, 0.40f, 0.9f, 0f),
            S("wolf_howl", "wolf", PetSkillSlot.Active2, PetSkillKind.Support, 20f, 8f, 0.15f, 0f, 0f, 0f),
            S("wolf_pack", "wolf", PetSkillSlot.Passive1, PetSkillKind.Buff, 25f, 10f, 0.10f, 0.10f, 0f, 0f),
            S("wolf_alpha", "wolf", PetSkillSlot.Passive2, PetSkillKind.Buff, 35f, 8f, 0.25f, 1.5f, 0f, 0f),

            S("dragon_breath", "dragon", PetSkillSlot.Active1, PetSkillKind.Damage, 10f, 0f, 1.2f, 90f, 2.5f, 0f),
            S("dragon_rain", "dragon", PetSkillSlot.Active2, PetSkillKind.Damage, 18f, 0f, 1.5f, 1f, 2.5f, 0f),
            S("dragon_scale", "dragon", PetSkillSlot.Passive1, PetSkillKind.Buff, 25f, 10f, 0.15f, 0f, 0f, 0f),
            S("dragon_ward", "dragon", PetSkillSlot.Passive2, PetSkillKind.Buff, 40f, 8f, 0.15f, 0.20f, 0f, 0f),
        };
    }
}
