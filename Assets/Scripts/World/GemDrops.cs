using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Where kim cương come from for now: an outdoor-map boss drops 1-3 one time in ten; a dungeon's stage-5 boss gives 5 on the first clear only.</summary>
    public static class GemDrops
    {
        public const float FieldBossChance = 0.10f;
        public const int DungeonFirstClearGems = 5;
        static readonly Color Teal = new Color32(0x8A, 0xF0, 0xF0, 0xFF);

        /// <summary>roll in [0,1), pick 0..2. Below the chance: 1 + pick gems, else none.</summary>
        public static int FieldBossRoll(float roll, int pick) => roll < FieldBossChance ? 1 + Mathf.Clamp(pick, 0, 2) : 0;

        public static int FieldBoss(float roll, int pick)
        {
            int n = FieldBossRoll(roll, pick);
            Give(n);
            return n;
        }

        public static int DungeonClearReward(int stage, bool alreadyCleared) => stage == 5 && !alreadyCleared ? DungeonFirstClearGems : 0;

        public static void Give(int n)
        {
            if (n <= 0) return;
            Gems.Add(n);
            if (!Application.isPlaying) return;
            var hero = GameObject.FindGameObjectWithTag("Player");
            if (hero != null) DamagePopup.Spawn(hero.transform.position + new Vector3(0f, 1.4f, 0f), n, Teal);
        }
    }
}
