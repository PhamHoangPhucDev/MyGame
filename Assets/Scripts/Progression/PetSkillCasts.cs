using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Plays one pet skill: damage, control, heal, and a short effect.</summary>
    public static class PetSkillCasts
    {
        public static void Run(PetSkillDef d, PetCompanion body, Health foe, Transform hero)
        {
            int atk = Pets.Attack(d.species, RarityOf(hero), LevelOf());
            float scale = PetSkills.BuffScale(RarityOf(hero));
            var mask = hero != null && hero.TryGetComponent<PlayerCombat>(out var combat) ? combat.EnemyMask : default;
            Vector2 from = body != null ? (Vector2)body.transform.position : hero != null ? (Vector2)hero.position : Vector2.zero;
            switch (d.id)
            {
                case "dog_bark":
                case "fox_illusion":
                    Taunt(from, d.range, d.duration, body != null ? body.transform : hero, mask);
                    Burst(d.id == "dog_bark" ? "Pet_Skill_Bark" : "Pet_Skill_Illusion", from, 4, d.id == "dog_bark" ? 32 : 24, d.id == "dog_bark" ? 24 : 24);
                    break;
                case "cat_combo":
                    if (body != null && foe != null) body.StartCoroutine(Combo(foe, atk, d.magnitude));
                    break;
                case "cat_pounce":
                    Hit(foe, atk, d.magnitude, from);
                    if (foe != null) StatusBleed.Apply(foe, Mathf.Max(1, Mathf.RoundToInt(atk * 0.2f)), 1f, d.duration);
                    Burst("Pet_Skill_Bleed", foe != null ? (Vector2)foe.transform.position : from, 4, 16, 16);
                    break;
                case "fox_fire":
                    if (body != null && foe != null) body.StartCoroutine(Shot(foe, atk, d.magnitude, from, "Pet_Skill_FoxFire", 5, 16, 16));
                    break;
                case "rabbit_stomp":
                    HitArea(from, d.range, atk, d.magnitude, mask, true, d.duration);
                    Burst("Pet_Skill_Stomp", from, 5, 40, 16, 12);
                    break;
                case "rabbit_carrot":
                    Heal(hero, d.magnitude * scale);
                    Burst("Pet_Skill_Heal", hero != null ? (Vector2)hero.position : from, 6, 16, 24);
                    break;
                case "wolf_iceclaw":
                    Hit(foe, atk, d.magnitude, from);
                    if (foe != null) StatusSlow.Apply(foe, 1f - d.magnitude2, d.duration);
                    Burst("Pet_Skill_IceClaw", foe != null ? (Vector2)foe.transform.position : from, 5, 24, 24);
                    break;
                case "dragon_breath":
                    Vector2 aim = foe != null ? ((Vector2)foe.transform.position - from) : Vector2.right;
                    Breath(from, aim, atk, d.magnitude, d.range, mask);
                    break;
                case "dragon_rain":
                    if (body != null && foe != null) body.StartCoroutine(Rain(foe, atk, d.magnitude, mask));
                    break;
                default:
                    if (d.id == "dog_charge" || d.id == "dog_loyal" || d.id == "dog_guard" || d.id == "dragon_ward" || d.id == "cat_ninelives")
                        Burst("Pet_Skill_Shield", hero != null ? (Vector2)hero.position : from, 6, 32, 32);
                    else if (d.id == "wolf_howl" || d.id == "wolf_alpha")
                        Burst("Pet_Skill_Howl", from, 5, 40, 24);
                    else if (d.id == "rabbit_spring")
                        Burst("Pet_Skill_Heal", hero != null ? (Vector2)hero.position : from, 6, 16, 24);
                    break;
            }
        }

        static int RarityOf(Transform hero)
        {
            int i = Pets.IndexOf(Pets.ActiveId);
            return i >= 0 ? Pets.RarityAt(i) : 0;
        }

        static int LevelOf()
        {
            int i = Pets.IndexOf(Pets.ActiveId);
            return i >= 0 ? Pets.LevelAt(i) : 1;
        }

        static void Hit(Health foe, int atk, float mag, Vector2 from)
        {
            if (foe == null || foe.IsDead) return;
            int dmg = Mathf.Max(1, Mathf.RoundToInt(atk * mag));
            Vector2 dir = (Vector2)foe.transform.position - from;
            if (foe.TakeDamage(dmg, foe.transform.position, dir.normalized * 0.2f) && foe.LastDamageApplied > 0)
                DamagePopup.Spawn(foe.transform.position + Vector3.up * 0.4f, foe.LastDamageApplied, new Color(1f, 0.9f, 0.45f));
        }

        static void HitArea(Vector2 at, float radius, int atk, float mag, LayerMask mask, bool stun, float stunFor)
        {
            int dmg = Mathf.Max(1, Mathf.RoundToInt(atk * mag));
            var hits = Physics2D.OverlapCircleAll(at, radius, mask);
            for (int i = 0; i < hits.Length; i++)
            {
                var hp = hits[i].GetComponent<Health>();
                if (hp == null || hp.IsDead) continue;
                if (hp.TakeDamage(dmg, hp.transform.position, Vector2.zero) && hp.LastDamageApplied > 0)
                    DamagePopup.Spawn(hp.transform.position + Vector3.up * 0.4f, hp.LastDamageApplied, new Color(1f, 0.9f, 0.45f));
                if (stun) StatusStun.Apply(hp, stunFor);
            }
        }

        static void Taunt(Vector2 at, float radius, float seconds, Transform pet, LayerMask mask)
        {
            if (pet == null) return;
            var hits = Physics2D.OverlapCircleAll(at, radius, mask);
            for (int i = 0; i < hits.Length; i++)
            {
                var hp = hits[i].GetComponent<Health>();
                if (hp != null) StatusTaunt.Apply(hp, pet, seconds, null);
            }
        }

        static void Heal(Transform hero, float fraction)
        {
            if (hero == null || !hero.TryGetComponent<Health>(out var hp) || hp.IsDead) return;
            int gain = Mathf.Max(1, Mathf.RoundToInt(hp.MaxHp * fraction));
            hp.SetCurrent(Mathf.Min(hp.MaxHp, hp.CurrentHp + gain));
        }

        static void Breath(Vector2 from, Vector2 aim, int atk, float mag, float range, LayerMask mask)
        {
            Vector2 dir = aim.sqrMagnitude > 0.0001f ? aim.normalized : Vector2.right;
            int dmg = Mathf.Max(1, Mathf.RoundToInt(atk * mag));
            var hits = Physics2D.OverlapCircleAll(from, range, mask);
            for (int i = 0; i < hits.Length; i++)
            {
                var hp = hits[i].GetComponent<Health>();
                if (hp == null || hp.IsDead) continue;
                Vector2 to = (Vector2)hp.transform.position - from;
                if (to.magnitude > range || Vector2.Angle(dir, to) > 45f) continue;
                if (hp.TakeDamage(dmg, hp.transform.position, to.normalized * 0.2f) && hp.LastDamageApplied > 0)
                    DamagePopup.Spawn(hp.transform.position + Vector3.up * 0.4f, hp.LastDamageApplied, new Color(1f, 0.55f, 0.2f));
            }
            Burst("Pet_Skill_BreathCone", from, 4, 44, 60);
        }

        static IEnumerator Combo(Health foe, int atk, float mag)
        {
            for (int i = 0; i < 3; i++)
            {
                Hit(foe, atk, mag, foe != null ? (Vector2)foe.transform.position : Vector2.zero);
                if (i == 0 && foe != null) Burst("Pet_Skill_ClawChain", foe.transform.position, 3, 24, 24);
                if (i < 2) yield return new WaitForSeconds(0.2f);
            }
        }

        static IEnumerator Shot(Health foe, int atk, float mag, Vector2 from, string sheet, int frames, int w, int h)
        {
            Vector2 to = foe != null ? (Vector2)foe.transform.position : from + Vector2.right;
            var go = new GameObject(sheet);
            var sr = go.AddComponent<SpriteRenderer>();
            float t = 0f;
            while (t < 0.22f)
            {
                t += Time.deltaTime;
                go.transform.position = Vector2.Lerp(from, to, Mathf.Clamp01(t / 0.22f));
                sr.sprite = Frame(sheet, frames, w, h, (int)(t / 0.08f) % 2);
                sr.sortingOrder = KitVfx.OrderAt(go.transform.position, 60);
                yield return null;
            }
            Hit(foe, atk, mag, to);
            Object.Destroy(go);
        }

        static IEnumerator Rain(Health foe, int atk, float mag, LayerMask mask)
        {
            Vector2 center = foe != null ? (Vector2)foe.transform.position : Vector2.zero;
            for (int i = 0; i < 3; i++)
            {
                Vector2 at = center + Random.insideUnitCircle * 1f;
                HitArea(at, 0.4f, atk, mag, mask, false, 0f);
                Burst("Pet_Skill_FireRain", at, 6, 16, 32, 12);
                yield return new WaitForSeconds(0.15f);
            }
        }

        static void Burst(string sheet, Vector2 at, int frames, int w, int h, int order = 60)
        {
            var go = new GameObject(sheet);
            go.transform.position = at;
            go.AddComponent<PetSkillFx>().Play(sheet, frames, w, h, order);
        }

        static Sprite Frame(string sheet, int frames, int w, int h, int col)
        {
            var tex = Resources.Load<Texture2D>("World/HomeDistrict/Farm/" + sheet);
            if (tex == null) return null;
            return FarmArt.Cell(FarmArt.Grid(sheet, frames, 1, w, h, new Vector2(0.5f, 0.5f)), 0, Mathf.Clamp(col, 0, frames - 1));
        }
    }

    public class PetSkillFx : MonoBehaviour
    {
        string _sheet;
        int _frames, _w, _h;
        float _t;
        SpriteRenderer _sr;

        int _order;

        public void Play(string sheet, int frames, int w, int h, int order = 60)
        {
            _sheet = sheet;
            _frames = frames;
            _w = w;
            _h = h;
            _order = order;
            _sr = GetComponent<SpriteRenderer>();
            Show(0);
        }

        void Update()
        {
            int col = (int)(_t / 0.07f);
            if (col >= _frames) { Destroy(gameObject); return; }
            Show(col);
            _t += Time.deltaTime;
        }

        void Show(int col)
        {
            var tex = Resources.Load<Texture2D>("World/HomeDistrict/Farm/" + _sheet);
            if (tex != null && _sr != null)
                _sr.sprite = FarmArt.Cell(FarmArt.Grid(_sheet, _frames, 1, _w, _h, new Vector2(0.5f, 0.5f)), 0, col);
            if (_sr != null) _sr.sortingOrder = KitVfx.OrderAt(transform.position, _order);
        }
    }
}
