using System.Reflection;
using UnityEngine;

namespace GameplayPrototype
{
    public static class PetBuffTests
    {
        public static string Run()
        {
            var go = new GameObject("pet-buff-test");
            try
            {
                go.AddComponent<Rigidbody2D>();
                var health = go.AddComponent<Health>();
                go.AddComponent<PlayerMovement>();
                go.AddComponent<PlayerCombat>();
                var buffs = PetBuffs.Of(go);
                health.SetDamageTakenMultiplier(0.35f);
                buffs.Apply("dragon_scale", 10f, 4);
                Check(Mathf.Abs(health.DamageTakenMultiplier - 0.35f * 0.85f) < 0.001f, "guard+pet");
                health.SetDamageTakenMultiplier(1f);
                Check(Mathf.Abs(health.DamageTakenMultiplier - 0.85f) < 0.001f, "guard off");
                buffs.ClearAll();

                health.Defense = 10;
                buffs.Apply("dog_loyal", 10f, 4);
                Check(Mathf.Abs(health.EffectiveDefense - 11.5f) < 0.001f, "def 10");
                health.Defense = 20;
                Check(Mathf.Abs(health.EffectiveDefense - 23f) < 0.001f, "def 20");
                buffs.ClearAll();
                health.Defense = 10;
                buffs.Apply("dog_loyal", 10f, 5);
                Check(Mathf.Abs(health.PetDefenseBonus - 0.15f * 1.3f) < 0.001f, "supreme");
                buffs.ClearAll();
                health.Defense = 0;

                typeof(Health).GetField("maxHp", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(health, 380);
                health.SetCurrent(380);
                health.SetShield(100, 30f);
                buffs.Apply("dog_charge", 5f, 3);
                Check(health.ShieldPoints == 100, "shield");
                buffs.ClearAll();

                buffs.Apply("fox_trick", 10f, 4);
                buffs.Apply("fox_trick", 10f, 4);
                var running = buffs.Running;
                Check(running.Count == 1 && Mathf.Abs(running[0].left - 10f) < 0.001f, "refresh");
                buffs.Tick(11f);
                Check(!buffs.Any && Mathf.Abs(buffs.OutgoingMul - 1f) < 0.001f && Mathf.Abs(buffs.DamageTakenMul - 1f) < 0.001f, "expire");
                Check(Mathf.Abs(buffs.DefenseBonusFraction) < 0.001f && Mathf.Abs(buffs.MoveMul - 1f) < 0.001f && Mathf.Abs(buffs.NextHitMul - 1f) < 0.001f, "neutral");

                buffs.Apply("dog_loyal", 10f, 4);
                buffs.ClearAll();
                Check(!buffs.Any && Mathf.Abs(health.DamageTakenMultiplier - 1f) < 0.001f, "clear");

                buffs.Apply("fox_trick", 10f, 4);
                Check(Mathf.Abs(buffs.NextHitMul - 1.3f) < 0.001f, "next");
                buffs.ConsumeNextHit();
                Check(Mathf.Abs(buffs.NextHitMul - 1f) < 0.001f, "consumed");
                buffs.ClearAll();
                buffs.Apply("fox_trick", 10f, 4);
                buffs.Tick(10f);
                Check(Mathf.Abs(buffs.NextHitMul - 1f) < 0.001f, "next end");
                return "PASS";
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        static void Check(bool ok, string name)
        {
            if (!ok) throw new System.Exception("PetBuffTests " + name);
        }
    }
}
