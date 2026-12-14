using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Training cave (Việc 4): one entry (2 a day, tickets add more) buys 30 minutes on the cave map.
    /// The clock ticks with game time from CaveHud, so pause and the revive dialog stop it. Time out: back to the village
    /// beside the Warden. Leaving early ends the run; the entry is not given back.</summary>
    public static class CaveRun
    {
        public const string MapId = "Cave";
        public const float Seconds = 1800f;
        public const int ExpMul = 2;
        public const float Respawn = 15f;
        public const string TimeoutText = "HẾT GIỜ LUYỆN CÔNG";

        public static bool Active { get; private set; }
        public static float Left { get; private set; }

        public static string Clock => ClockOf(Left);

        // Enter Play Mode keeps statics (no domain reload): a run left open by the last session must not carry over.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Active = false;
            Left = 0f;
        }

        /// <summary>"mm:ss", seconds rounded up so the last second still reads 00:01.</summary>
        public static string ClockOf(float seconds)
        {
            int t = Mathf.CeilToInt(Mathf.Max(0f, seconds));
            return (t / 60).ToString("00") + ":" + (t % 60).ToString("00");
        }

        /// <summary>Spends one cave entry and starts the clock; false (nothing spent) when none is left or a run is on.</summary>
        public static bool Start()
        {
            if (Active || DungeonRun.Active) return false;
            if (!EntryRules.TrySpend(EntryRules.CaveId)) return false;
            Active = true;
            Left = Seconds;
            CaveHud.Show();
            return true;
        }

        public static void Tick(float dt)
        {
            if (!Active || dt <= 0f) return;
            Left -= dt;
            if (Left <= 0f) End(true);
        }

        public static void End(bool timeout)
        {
            if (!Active) return;
            Active = false;
            Left = 0f;
            CaveHud.Hide();
            if (!timeout) return;
            HudToast.Show(TimeoutText);
            var nav = WorldNavigator.Instance;
            if (nav != null) nav.Show(WorldZone.Hub);
            BesideWarden();
        }

        /// <summary>Puts the hero just below the Warden (the dungeon board NPC) in the village.</summary>
        static void BesideWarden()
        {
            var hero = GameObject.FindGameObjectWithTag("Player");
            var warden = GameObject.Find("Warden");
            if (hero == null || warden == null) return;
            Vector2 at = (Vector2)warden.transform.position + new Vector2(0f, -1.2f);
            hero.transform.position = new Vector3(at.x, at.y, hero.transform.position.z);
            var rb = hero.GetComponent<Rigidbody2D>();
            if (rb != null) { rb.position = at; rb.linearVelocity = Vector2.zero; }
        }
    }
}
