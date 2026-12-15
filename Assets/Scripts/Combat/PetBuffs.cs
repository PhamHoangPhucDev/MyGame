using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Timed pet buffs on the hero. They never write the hero's own single-value buff fields.</summary>
    public class PetBuffs : MonoBehaviour
    {
        struct Run
        {
            public string id;
            public float left, total;
            public int rarity;
            public bool nextHit;
        }

        readonly List<Run> _runs = new List<Run>();
        Health _hp;

        public bool Any => _runs.Count > 0;

        public int Rarity
        {
            get
            {
                int best = 0;
                for (int i = 0; i < _runs.Count; i++)
                    if (_runs[i].rarity > best) best = _runs[i].rarity;
                return best;
            }
        }

        public IReadOnlyList<(string id, float left, float total, int rarity)> Running
        {
            get
            {
                var list = new List<(string, float, float, int)>(_runs.Count);
                for (int i = 0; i < _runs.Count; i++)
                    list.Add((_runs[i].id, _runs[i].left, _runs[i].total, _runs[i].rarity));
                return list;
            }
        }

        public float OutgoingMul => Product(Atk);
        public float DefenseBonusFraction => Sum(Def);
        public float DamageTakenMul => Product(Taken);
        public float MoveMul => Product(Move);
        public float NextHitMul => Next();

        public static PetBuffs Of(GameObject hero)
        {
            if (hero == null) return null;
            var b = hero.GetComponent<PetBuffs>();
            if (b == null) b = hero.AddComponent<PetBuffs>();
            return b;
        }

        public static float OutgoingOf(Component hero)
        {
            if (hero == null || !hero.TryGetComponent<PetBuffs>(out var b)) return 1f;
            return b.OutgoingMul;
        }

        public bool IsRunning(string id)
        {
            for (int i = 0; i < _runs.Count; i++)
                if (_runs[i].id == id) return true;
            return false;
        }

        public void Apply(string id, float seconds, int rarity)
        {
            if (string.IsNullOrEmpty(id) || seconds <= 0f) return;
            _hp = GetComponent<Health>();
            for (int i = 0; i < _runs.Count; i++)
            {
                if (_runs[i].id != id) continue;
                var again = _runs[i];
                again.left = again.total = seconds;
                again.rarity = rarity;
                again.nextHit = true;
                _runs[i] = again;
                Push();
                Grant(id, seconds, rarity);
                return;
            }
            _runs.Add(new Run { id = id, left = seconds, total = seconds, rarity = rarity, nextHit = true });
            Push();
            Grant(id, seconds, rarity);
        }

        public void ConsumeNextHit()
        {
            for (int i = 0; i < _runs.Count; i++)
            {
                if (!UsesNext(_runs[i].id)) continue;
                var r = _runs[i];
                r.nextHit = false;
                _runs[i] = r;
            }
        }

        public void ClearAll()
        {
            _runs.Clear();
            Push();
        }

        public void Tick(float dt)
        {
            if (dt < 0f) dt = 0f;
            _hp = GetComponent<Health>();
            bool spring = false;
            float springScale = 1f;
            for (int i = _runs.Count - 1; i >= 0; i--)
            {
                var r = _runs[i];
                r.left -= dt;
                if (r.id == "cat_ninelives" && _hp != null && !_hp.DodgeArmed && r.total - r.left > 0.05f)
                    r.left = 0f;
                if (r.left <= 0f) _runs.RemoveAt(i);
                else
                {
                    _runs[i] = r;
                    if (r.id == "rabbit_spring") { spring = true; springScale = PetSkills.BuffScale(r.rarity); }
                }
            }
            if (spring && _hp != null && !_hp.IsDead)
            {
                int gain = Mathf.Max(1, Mathf.RoundToInt(_hp.MaxHp * 0.03f * springScale * dt));
                _hp.SetCurrent(Mathf.Min(_hp.MaxHp, _hp.CurrentHp + gain));
            }
            Push();
        }

        void Push()
        {
            if (_hp == null) _hp = GetComponent<Health>();
            if (_hp == null) return;
            _hp.SetPetDamageTaken(DamageTakenMul);
            _hp.PetDefenseBonus = DefenseBonusFraction;
        }

        void Grant(string id, float seconds, int rarity)
        {
            if (_hp == null) return;
            float scale = PetSkills.BuffScale(rarity);
            var d = PetSkills.Find(id);
            if (id == "dog_charge" || id == "dog_guard" || id == "dragon_ward")
            {
                int pet = Mathf.RoundToInt(_hp.MaxHp * d.magnitude * scale);
                if (pet > _hp.ShieldPoints) _hp.SetShield(pet, seconds);
            }
            if (id == "dragon_ward")
            {
                float reflect = d.magnitude2 * scale;
                if (reflect > _hp.ReflectFraction) _hp.SetReflect(reflect, seconds);
            }
            if (id == "cat_ninelives")
            {
                _hp.ArmDodge();
                _hp.GrantInvulnerability(d.magnitude2 * scale);
            }
        }

        float Product(System.Func<Run, float> one)
        {
            float m = 1f;
            for (int i = 0; i < _runs.Count; i++) m *= one(_runs[i]);
            return m;
        }

        float Sum(System.Func<Run, float> one)
        {
            float m = 0f;
            for (int i = 0; i < _runs.Count; i++) m += one(_runs[i]);
            return m;
        }

        static float Atk(Run r)
        {
            float s = PetSkills.BuffScale(r.rarity);
            if (r.id == "fox_blessing") return 1f + 0.20f * s;
            if (r.id == "wolf_howl") return 1f + 0.15f * s;
            if (r.id == "wolf_pack") return 1f + 0.10f * s;
            if (r.id == "wolf_alpha") return 1f + 0.25f * s;
            return 1f;
        }

        static float Def(Run r)
        {
            float s = PetSkills.BuffScale(r.rarity);
            if (r.id == "dog_loyal") return 0.15f * s;
            if (r.id == "wolf_pack") return 0.10f * s;
            return 0f;
        }

        static float Taken(Run r)
        {
            float s = PetSkills.BuffScale(r.rarity);
            if (r.id == "dragon_scale") return 1f - 0.15f * s;
            if (r.id == "dog_guard") return 1f - 0.20f * s;
            return 1f;
        }

        static float Move(Run r)
        {
            float s = PetSkills.BuffScale(r.rarity);
            if (r.id == "cat_agile") return 1f + 0.15f * s;
            if (r.id == "rabbit_hop") return 1f + 0.20f * s;
            return 1f;
        }

        float Next()
        {
            float best = 1f;
            for (int i = 0; i < _runs.Count; i++)
            {
                if (!_runs[i].nextHit || !UsesNext(_runs[i].id)) continue;
                float s = PetSkills.BuffScale(_runs[i].rarity);
                float m = _runs[i].id == "wolf_alpha" ? 1.5f * s : 1f + 0.30f * s;
                if (m > best) best = m;
            }
            return best;
        }

        static bool UsesNext(string id) => id == "fox_trick" || id == "wolf_alpha";
    }
}
