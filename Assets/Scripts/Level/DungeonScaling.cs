using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Dungeon monster level (Việc 4): max(recommended, hero + (stage − 1) + 5 × (dungeon − 1)), dungeon 0 = Trại Goblin.
    /// Hp and damage scale by the outdoor-map multiplier max(0.75, level / 3).</summary>
    public static class DungeonScaling
    {
        public static int Level(int dungeon, int stage, int recommended, int hero)
            => Mathf.Max(recommended, hero + (stage - 1) + 5 * dungeon);

        public static float Mul(int level) => Mathf.Max(0.75f, level / 3f);

        public static bool Active => DungeonRun.Active;

        /// <summary>Level of the running stage for the current hero.</summary>
        public static int Current
            => Level(DungeonRun.Dungeon, DungeonRun.Stage, DungeonCatalog.StageAt(DungeonRun.Dungeon, DungeonRun.Stage).level, WorldSave.Level);
    }
}
