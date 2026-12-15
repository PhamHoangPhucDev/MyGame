using UnityEditor;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Tests for skill reach and skill auto-aim. Run: SkillAimTests.Run().</summary>
    public static class SkillAimTests
    {
        static readonly string[] LiveKits =
        {
            "Assets/Art/Rebuild/R2C/ClassKits/ClassKit_Aren_Designed.asset",
            "Assets/Art/Rebuild/R2C/ClassKits/ClassKit_Vex.asset",
            "Assets/Resources/R2C/ClassKit_Brom.asset",
            "Assets/Resources/R2C/ClassKit_Lyra.asset",
            "Assets/Resources/R2C/ClassKit_Selene.asset",
        };

        public static string Run()
        {
            ReachByShape();
            LiveKitsReachAtLeastR();
            PickOrder();
            return "PASS";
        }

        static void Check(bool ok, string what)
        {
            if (!ok) throw new System.Exception("SkillAimTests FAIL: " + what);
        }

        static bool Approx(float a, float b) => Mathf.Abs(a - b) < 0.001f;

        static Health Mob(float x)
        {
            var go = new GameObject("TestMob");
            go.transform.position = new Vector3(x, 0f, 0f);
            var h = go.AddComponent<Health>();
            h.Configure(100);
            return h;
        }

        static void PickOrder()
        {
            var chosen = Mob(3f); var sticky = Mob(1f); var nearest = Mob(1.2f); var far = Mob(6f); var dead = new GameObject("DeadMob").AddComponent<Health>(); // never configured: hp 0
            try
            {
                Vector2 hero = Vector2.zero;
                Check(CombatTargeting.PickSkillTarget(chosen, sticky, nearest, hero, 4f) == chosen, "chosen in reach wins");
                Check(CombatTargeting.PickSkillTarget(far, sticky, nearest, hero, 4f) == sticky, "chosen out of reach: sticky");
                Check(CombatTargeting.PickSkillTarget(null, dead, nearest, hero, 4f) == nearest, "dead sticky: nearest");
                Check(CombatTargeting.PickSkillTarget(dead, null, nearest, hero, 4f) == nearest, "dead chosen skipped");
                Check(CombatTargeting.PickSkillTarget(null, null, null, hero, 4f) == null, "nobody: keep facing");
                Check(CombatTargeting.PickSkillTarget(null, far, null, hero, 4f) == null, "sticky out of reach ignored");
            }
            finally
            {
                foreach (var h in new[] { chosen, sticky, nearest, far, dead }) Object.DestroyImmediate(h.gameObject);
            }
        }

        static void ReachByShape()
        {
            Check(Approx(CombatTargeting.SkillReach(new SkillDef { behaviour = SkillBehaviour.BurstAhead, range = 1.1f, radius = 1.7f }), 2.8f), "burst = range+radius");
            Check(Approx(CombatTargeting.SkillReach(new SkillDef { behaviour = SkillBehaviour.ShieldCharge, dashDistance = 2.5f, radius = 0.9f }), 3.4f), "shield charge = distance+radius");
            Check(Approx(CombatTargeting.SkillReach(new SkillDef { behaviour = SkillBehaviour.Charge, speed = 14f, duration = 0.3f, dashDistance = 4f, radius = 0.8f }), 5f), "charge = speed*duration+radius (dashDistance unused)");
            Check(Approx(CombatTargeting.SkillReach(new SkillDef { behaviour = SkillBehaviour.Whirlwind, radius = 2.2f }), 2.2f), "around hero = radius");
            Check(Approx(CombatTargeting.SkillReach(new SkillDef { behaviour = SkillBehaviour.Quake, radius = 1.5f, count = 3 }), 3.5f), "quake rings grow 1 u");
            Check(Approx(CombatTargeting.SkillReach(new SkillDef { behaviour = SkillBehaviour.ArrowRain, radius = 2f }), 4f), "arrow rain default range 4");
            Check(Approx(CombatTargeting.SkillReach(new SkillDef { behaviour = SkillBehaviour.ShieldBash, range = 0.5f, speed = 11f, duration = 0.18f, radius = 1.4f }), 1.98f + 0.35f + 1.4f), "shield bash = dash + 0.35 + cone radius (range unused)");
            Check(Approx(CombatTargeting.SkillReach(new SkillDef { behaviour = SkillBehaviour.CrescentStrike, radius = 2.1f }), 2.65f), "crescent hits 0.55 ahead");
            Check(!CombatTargeting.IsAttackSkill(SkillBehaviour.Blink) && CombatTargeting.IsAttackSkill(SkillBehaviour.PierceBeam), "utility skills excluded");
        }

        static void LiveKitsReachAtLeastR()
        {
            string bad = "";
            foreach (var path in LiveKits)
            {
                var kit = AssetDatabase.LoadAssetAtPath<ClassKit>(path);
                Check(kit != null, "kit loads: " + path);
                foreach (var d in new[] { kit.slot2, kit.slot3, kit.slot4, kit.slotV, kit.slotC })
                {
                    if (d == null || !CombatTargeting.IsAttackSkill(d.behaviour)) continue;
                    float reach = CombatTargeting.SkillReach(d);
                    if (reach < kit.combo.autoTargetRadius - 0.001f)
                        bad += kit.displayName + "/" + d.displayName + " " + reach.ToString("0.00") + "<" + kit.combo.autoTargetRadius + "; ";
                }
            }
            Check(bad == "", "skill reach under R: " + bad);
        }
    }
}
