using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    public static class PetCasterTests
    {
        public static string Run()
        {
            var go = new GameObject("pet-caster-test");
            go.AddComponent<Health>();
            var casts = new List<string>();
            System.Action<PetSkillDef> on = d => casts.Add(d.id);
            PetSkillCaster.Cast += on;
            try
            {
                PetSkillCaster.Bind(go);
                PetSkillCaster.Reset();
                var idle = Ctx("dog", 1, true, true, 1f, 1f);
                RunFor(20f, idle);
                Check(casts.Count == 0, "rare");

                PetSkillCaster.Reset();
                casts.Clear();
                RunFor(12.6f, Ctx("dog", 2, true, true, 1f, 1f));
                Check(Count(casts, "dog_bark") == 2, "bark " + Count(casts, "dog_bark"));

                PetSkillCaster.Reset();
                casts.Clear();
                RunFor(0.6f, Ctx("dog", 4, true, false, 9f, 1f));
                Check(casts.Count > 0 && casts[0] == "dog_charge", "charge first");
                Check(Count(casts, "dog_loyal") == 1, "loyal once");
                int loyal = Count(casts, "dog_loyal");
                RunFor(8f, Ctx("dog", 4, true, false, 9f, 1f));
                Check(Count(casts, "dog_loyal") == loyal, "loyal held");
                RunFor(20f, Ctx("dog", 4, true, false, 9f, 1f));
                Check(Count(casts, "dog_loyal") >= 2, "loyal again");

                PetSkillCaster.Reset();
                casts.Clear();
                RunFor(1f, Ctx("dog", 5, true, false, 9f, 0.5f));
                Check(Count(casts, "dog_guard") == 0, "guard high");
                casts.Clear();
                RunFor(5f, Ctx("dog", 5, true, false, 9f, 0.39f));
                Check(Count(casts, "dog_guard") == 1, "guard once");
                RunFor(45f, Ctx("dog", 5, true, false, 9f, 0.39f));
                Check(Count(casts, "dog_guard") == 2, "guard cd");

                PetSkillCaster.Reset();
                casts.Clear();
                PetSkillCaster.Tick(0.05f, Ctx("dog", 3, true, true, 1f, 1f));
                int first = casts.Count;
                PetSkillCaster.Tick(0.2f, Ctx("dog", 3, true, true, 1f, 1f));
                Check(casts.Count == first, "gap");
                PetSkillCaster.Tick(0.5f, Ctx("dog", 3, true, true, 1f, 1f));
                Check(casts.Count == first + 1, "second");

                PetSkillCaster.Reset();
                Check(PetSkillCaster.Remaining("dog_bark") == 0f && PetSkillCaster.Remaining("dog_loyal") == 0f, "reset");

                PetSkillCaster.Reset();
                casts.Clear();
                PetSkillCaster.Tick(0.05f, Ctx("dog", 2, true, true, 1f, 1f));
                Check(casts.Count == 1, "bark start");
                RunFor(12f, Ctx("dog", 2, false, false, 9f, 1f));
                Check(Mathf.Abs(PetSkillCaster.Remaining("dog_bark")) < 0.001f, "cd out");
                return "PASS";
            }
            finally
            {
                PetSkillCaster.Cast -= on;
                PetSkillCaster.Bind(null);
                PetSkillCaster.Reset();
                Object.DestroyImmediate(go);
            }
        }

        static PetCastContext Ctx(string species, int rarity, bool combat, bool engaging, float dist, float hp)
        {
            return new PetCastContext
            {
                species = species, rarity = rarity, inCombat = combat,
                engaging = engaging, targetDistance = dist, heroHpFraction = hp
            };
        }

        static void RunFor(float seconds, PetCastContext ctx)
        {
            float t = 0f;
            while (t < seconds - 0.0001f)
            {
                float step = Mathf.Min(0.1f, seconds - t);
                PetSkillCaster.Tick(step, ctx);
                t += step;
            }
        }

        static int Count(List<string> ids, string id)
        {
            int n = 0;
            for (int i = 0; i < ids.Count; i++) if (ids[i] == id) n++;
            return n;
        }

        static void Check(bool ok, string name)
        {
            if (!ok) throw new System.Exception("PetCasterTests " + name);
        }
    }
}
