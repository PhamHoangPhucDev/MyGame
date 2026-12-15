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
            return "PASS";
        }

        static void Check(bool ok, string what)
        {
            if (!ok) throw new System.Exception("SkillAimTests FAIL: " + what);
        }

        static bool Approx(float a, float b) => Mathf.Abs(a - b) < 0.001f;

        static void ReachByShape()
        {
            Check(Approx(CombatTargeting.SkillReach(new SkillDef { behaviour = SkillBehaviour.BurstAhead, range = 1.1f, radius = 1.7f }), 2.8f), "burst = range+radius");
            Check(Approx(CombatTargeting.SkillReach(new SkillDef { behaviour = SkillBehaviour.ShieldCharge, dashDistance = 2.5f, radius = 0.9f }), 3.4f), "shield charge = distance+radius");
            Check(Approx(CombatTargeting.SkillReach(new SkillDef { behaviour = SkillBehaviour.Charge, speed = 14f, duration = 0.3f, dashDistance = 4f, radius = 0.8f }), 5f), "charge = speed*duration+radius (dashDistance unused)");
            Check(Approx(CombatTargeting.SkillReach(new SkillDef { behaviour = SkillBehaviour.Whirlwind, radius = 2.2f }), 2.2f), "around hero = radius");
            Check(Approx(CombatTargeting.SkillReach(new SkillDef { behaviour = SkillBehaviour.Quake, radius = 1.5f, count = 3 }), 3.5f), "quake rings grow 1 u");
            Check(Approx(CombatTargeting.SkillReach(new SkillDef { behaviour = SkillBehaviour.ArrowRain, radius = 2f }), 4f), "arrow rain default range 4");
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
