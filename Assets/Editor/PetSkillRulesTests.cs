using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    public static class PetSkillRulesTests
    {
        public static string Run()
        {
            Check(PetSkills.For("dog", 0).Length == 0 && PetSkills.For("dog", 1).Length == 0, "low");
            Check(PetSkills.For("dog", 2).Length == 1, "epic");
            Check(PetSkills.For("dog", 3).Length == 2, "legend");
            Check(PetSkills.For("dog", 4).Length == 3, "myth");
            Check(PetSkills.For("dog", 5).Length == 4, "supreme");
            Check(PetSkills.For("dragon", 5)[3].id == "dragon_ward", "ward");
            var bark = PetSkills.For("dog", 2)[0];
            Check(Mathf.Approximately(PetSkills.Cooldown(bark, 2), 12f), "cd2");
            Check(Mathf.Approximately(PetSkills.Cooldown(bark, 5), 12f * 0.729f), "cd5");
            Check(PetSkills.BuffScale(4) == 1f && PetSkills.BuffScale(5) == 1.3f, "scale");
            string[] species = { "dog", "cat", "fox", "rabbit", "wolf", "dragon" };
            var ids = new HashSet<string>();
            for (int i = 0; i < species.Length; i++)
            {
                var list = PetSkills.For(species[i], 5);
                Check(list.Length == 4, species[i]);
                string[] tags = { "A1", "A2", "P1", "P2" };
                for (int k = 0; k < list.Length; k++)
                {
                    Check(ids.Add(list[k].id), list[k].id);
                    Check(PetSkills.Describe(list[k].id).Length > 0, "describe " + list[k].id);
                    Check(PetSkills.Tag(list[k].slot) == tags[k], "tag " + list[k].id);
                }
            }
            Check(ids.Count == 24, "unique");
            Check(PetSkills.For("unknown", 5).Length == 0, "unknown");
            return "PASS";
        }

        static void Check(bool ok, string name)
        {
            if (!ok) throw new System.Exception("PetSkillRulesTests " + name);
        }
    }
}
