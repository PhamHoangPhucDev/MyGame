using System.Reflection;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>The Warlord's name shows the stage level inside a dungeon, like every other dungeon monster; outside it keeps Lv.8.</summary>
    public static class BossLevelLabelTests
    {
        public static string Run()
        {
            bool wasActive = DungeonRun.Active;
            int d = DungeonRun.Dungeon, s = DungeonRun.Stage;
            var host = new GameObject("BossLevelLabelTests");
            var spawner = host.AddComponent<EnemySpawner>();
            try
            {
                DungeonRun.Arm(0, 5);
                int lv = DungeonScaling.Current;
                string inside = Label(spawner);
                DungeonRun.Leave();
                string outside = Label(spawner);
                bool ok = inside == "Gobrider Warlord Lv." + lv && outside == BossWarlordController.BossDisplayName;
                return (ok ? "PASS" : "FAIL") + " inside=" + inside + " (want Lv." + lv + ") outside=" + outside;
            }
            finally
            {
                var root = GameObject.Find("Enemies");
                if (root != null) Object.DestroyImmediate(root);
                Object.DestroyImmediate(host);
                if (wasActive) DungeonRun.Arm(d, s); else DungeonRun.Leave();
            }
        }

        static string Label(EnemySpawner spawner)
        {
            var create = typeof(EnemySpawner).GetMethod("CreateBoss", BindingFlags.NonPublic | BindingFlags.Instance);
            var go = (GameObject)create.Invoke(spawner, new object[] { Vector2.zero });
            string name = go.GetComponent<BossWarlordController>().DisplayName;
            Object.DestroyImmediate(go);
            return name;
        }
    }
}
