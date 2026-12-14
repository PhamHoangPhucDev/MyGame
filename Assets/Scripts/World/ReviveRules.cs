using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Revive-in-place price: 5 gems, doubled per revive in the same run (one outdoor map visit or one dungeon run), capped at 40.</summary>
    public static class ReviveRules
    {
        public const float InvulnSeconds = 3f;
        public const float CountdownSeconds = 10f;
        const int Base = 5, Cap = 40;

        public static int UsedThisRun { get; private set; }

        public static int Price(int usedThisRun) => Mathf.Min(Cap, Base << Mathf.Clamp(usedThisRun, 0, 4));

        public static void NoteRevive() => UsedThisRun++;

        public static void ResetRun() => UsedThisRun = 0;
    }
}
