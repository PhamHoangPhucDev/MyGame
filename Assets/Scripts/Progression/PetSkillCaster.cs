using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    public struct PetCastContext
    {
        public string species;
        public int rarity;
        public bool inCombat;
        public bool engaging;
        public float targetDistance;
        public float heroHpFraction;
    }

    /// <summary>Decides when the active pet casts. Cooldowns are not saved.</summary>
    public static class PetSkillCaster
    {
        static readonly Dictionary<string, float> _cd = new Dictionary<string, float>();
        static float _gap = 0.5f;
        static GameObject _hero;

        public static event System.Action<PetSkillDef> Cast;

        public static void Bind(GameObject hero) => _hero = hero;

        public static float Remaining(string id) => _cd.TryGetValue(id, out float t) ? Mathf.Max(0f, t) : 0f;

        public static void Reset()
        {
            _cd.Clear();
            _gap = 0.5f;
            if (_hero != null && _hero.TryGetComponent<PetBuffs>(out var buffs)) buffs.ClearAll();
        }

        public static void Tick(float dt, PetCastContext ctx)
        {
            if (dt < 0f) dt = 0f;
            const float step = 0.05f;
            float left = dt;
            do
            {
                float slice = left > step ? step : left;
                left -= slice;
                Advance(slice, ctx);
            } while (left > 0.0001f);
        }

        static void Advance(float dt, PetCastContext ctx)
        {
            _gap += dt;
            if (_hero != null && _hero.TryGetComponent<PetBuffs>(out var buffs)) buffs.Tick(dt);
            var keys = new List<string>(_cd.Keys);
            for (int i = 0; i < keys.Count; i++)
            {
                float t = _cd[keys[i]] - dt;
                if (t <= 0f) _cd.Remove(keys[i]);
                else _cd[keys[i]] = t;
            }
            if (_gap < 0.5f) return;
            var skills = PetSkills.For(ctx.species, ctx.rarity);
            int best = -1;
            int bestRank = 99;
            for (int i = 0; i < skills.Length; i++)
            {
                if (Remaining(skills[i].id) > 0f || !Ready(skills[i], ctx)) continue;
                int rank = Rank(skills[i].slot);
                if (rank < bestRank) { bestRank = rank; best = i; }
            }
            if (best < 0) return;
            var skill = skills[best];
            _cd[skill.id] = PetSkills.Cooldown(skill, ctx.rarity);
            _gap = 0f;
            if (_hero != null && skill.duration > 0f && skill.kind != PetSkillKind.Damage && skill.kind != PetSkillKind.Control)
                PetBuffs.Of(_hero).Apply(skill.id, skill.duration, ctx.rarity);
            Cast?.Invoke(skill);
        }

        static int Rank(PetSkillSlot slot)
        {
            if (slot == PetSkillSlot.Passive2) return 0;
            if (slot == PetSkillSlot.Active2) return 1;
            if (slot == PetSkillSlot.Active1) return 2;
            return 3;
        }

        static bool Ready(PetSkillDef d, PetCastContext ctx)
        {
            bool running = _hero != null && _hero.TryGetComponent<PetBuffs>(out var buffs) && buffs.IsRunning(d.id);
            if (d.kind == PetSkillKind.Damage || d.kind == PetSkillKind.Control)
                return ctx.engaging && ctx.targetDistance <= d.range;
            if (d.kind == PetSkillKind.Support)
                return ctx.inCombat && (d.hpThreshold <= 0f || ctx.heroHpFraction < d.hpThreshold);
            if (d.kind == PetSkillKind.Buff)
                return ctx.inCombat && !running;
            return ctx.heroHpFraction < d.hpThreshold && !running;
        }
    }
}
