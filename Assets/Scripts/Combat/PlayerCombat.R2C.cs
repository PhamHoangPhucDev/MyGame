using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    public partial class PlayerCombat
    {
        void FireKitArrow(ComboStep step, int damage)
        {
            ApplyChosen();
            var poses = _kit != null && _kit.combo != null ? _kit.combo.projectilePoses : null;
            var hits = _kit != null && _kit.combo != null ? _kit.combo.projectileHit : null;
            Vector2 hint = _slashFacing.sqrMagnitude > 0.01f ? _slashFacing : _facing;
            var target = CombatTargeting.LockedOrNearest(_stickyTarget, transform.position, AutoTargetRadius, enemyMask);
            _stickyTarget = target;
            Vector2 dir = hint;
            Vector2 spawn = ArrowSpawn(dir);
            if (target != null)
            {
                float speed = step.projectileSpeed;
                Vector2 aim = CombatTargeting.LeadPoint(target, spawn, CombatTargeting.BodyPoint(target), speed);
                dir = CombatTargeting.ShotDirection(spawn, aim, hint);
                spawn = ArrowSpawn(dir);
                aim = CombatTargeting.LeadPoint(target, spawn, CombatTargeting.BodyPoint(target), speed);
                dir = CombatTargeting.ShotDirection(spawn, aim, dir);
            }
            bool burst = step.explodeRadius > 0.05f;
            int explodeDamage = burst ? damage : 0;
            var impact = burst ? null : HitRow(hits, step.arrowRow > 0 ? 1 : 0);
            var boom = burst && _kit.combo != null ? _kit.combo.finisherVfx : null;
            var sparkle = _kit.combo != null ? _kit.combo.sparkle : null;
            var trail = _kit.combo != null ? _kit.combo.projectileTrail : null;
            KitProjectile.Fire(spawn, dir, poses,
                step.projectileSpeed, step.projectileRange, explodeDamage > 0 ? 0 : damage, _pendingKnockback,
                0, 0.5f, 0f, enemyMask, new Color(0.78f, 0.45f, 0.95f), impact, step.pierce, step.explodeRadius, boom, step.arrowRow, explodeDamage,
                () => ApplyKitHitFeedback(), sparkle, trail);
        }

        /// <summary>Lyra releases from the bow tip. Other classes keep the old offset.</summary>
        Vector2 ArrowSpawn(Vector2 dir)
        {
            Vector2 d = dir.sqrMagnitude > 0.01f ? dir.normalized : Vector2.down;
            if (_kit != null && _kit.classId == "selene")
            {
                if (Mathf.Abs(d.x) > Mathf.Abs(d.y))
                    return (Vector2)transform.position + new Vector2(d.x > 0f ? 0.8125f : -0.8125f, 1f);
                if (d.y > 0f)
                    return (Vector2)transform.position + new Vector2(0.6875f, 1.1875f);
                return (Vector2)transform.position + new Vector2(0.6875f, -0.0625f);
            }
            if (_kit == null || _kit.classId != "lyra")
                return (Vector2)transform.position + Vector2.up * 0.4f + d * 0.2f;
            if (Mathf.Abs(d.x) > Mathf.Abs(d.y))
                return (Vector2)transform.position + new Vector2(d.x > 0f ? 0.875f : -0.875f, 0.5625f);
            if (d.y > 0f)
                return (Vector2)transform.position + new Vector2(0f, 1.75f);
            return (Vector2)transform.position + new Vector2(0.125f, -0.0625f);
        }

        static Sprite[] HitRow(Sprite[] sheet, int row)
        {
            if (sheet == null || sheet.Length < 8) return sheet;
            var a = new Sprite[4];
            int start = row * 4;
            for (int i = 0; i < 4; i++)
                a[i] = start + i < sheet.Length ? sheet[start + i] : sheet[0];
            return a;
        }

        void BeginGroundSlam(SkillDef d)
        {
            if (!_slashPending) _pendingStep = -1;
            _visual?.PlaySlashSwing(_facing, false, 0.42f);
            StartCoroutine(After(d.anticipation, () =>
            {
                KitVfx.Play(d.vfxFrames, transform.position, d.vfxFps > 1f ? d.vfxFps : 14f, false, -30);
                ApplyAreaDamage(transform.position, d.radius, Out(d.damage, d), d.knockback, d.popupColor);
                StunInRadius(transform.position, d.radius, d.stunDuration);
            }));
        }

        void BeginShieldCharge(SkillDef d)
        {
            if (!_slashPending) _pendingStep = -1;
            Vector2 dir = _facing.sqrMagnitude > 0.01f ? _facing.normalized : Vector2.right;
            float dur = d.duration > 0.05f ? d.duration : 0.28f;
            GetComponent<PlayerMovement>()?.OverrideVelocity(dir * (d.dashDistance / dur), dur);
            StartCoroutine(ChargeHits(d, dir, dur));
        }

        IEnumerator ChargeHits(SkillDef d, Vector2 dir, float dur)
        {
            var hit = new HashSet<Health>();
            float t = 0f;
            while (t < dur)
            {
                KitVfx.Play(d.vfxFrames, transform.position, d.vfxFps > 1f ? d.vfxFps : 12f, false, -15);
                var list = new List<Health>();
                CombatTargeting.OverlapEnemies((Vector2)transform.position + dir * 0.4f, d.radius, list, enemyMask);
                foreach (var h in list)
                {
                    if (!hit.Add(h)) continue;
                    Vector2 side = new Vector2(-dir.y, dir.x);
                    float sign = Mathf.Sign(Vector2.Dot((Vector2)h.transform.position - (Vector2)transform.position, side));
                    if (Mathf.Abs(sign) < 0.01f) sign = 1f;
                    h.TakeDamage(Out(d.damage, d), h.transform.position, side * sign * d.knockback);
                    if (h.LastDamageApplied > 0)
                        DamagePopup.Spawn(h.transform.position + Vector3.up * 0.4f, h.LastDamageApplied, d.popupColor);
                }
                t += 0.08f;
                yield return new WaitForSeconds(0.08f);
            }
            if (hit.Count > 0) ApplyKitHitFeedback();
        }

        void BeginTaunt(SkillDef d)
        {
            if (!_slashPending) _pendingStep = -1;
            _visual?.PlaySlashSwing(_facing, false, 0.3f);
            KitVfx.Play(d.vfxFrames, transform.position + Vector3.up * 0.2f, d.vfxFps > 1f ? d.vfxFps : 12f, false, 40);
            var list = new List<Health>();
            CombatTargeting.OverlapEnemies(transform.position, d.radius, list, enemyMask);
            foreach (var h in list)
                StatusTaunt.Apply(h, transform, d.duration, d.projectilePoses);
            GetComponent<Health>()?.SetExtraDamageTaken(d.multiplier > 0f ? d.multiplier : 0.8f);
            StartCoroutine(After(d.duration, () => GetComponent<Health>()?.SetExtraDamageTaken(1f)));
            if (d.shakeAmp > 0f) _cameraFollow?.Shake(d.shakeAmp, d.shakeDur);
        }

        void BeginIronWall(SkillDef d)
        {
            var move = GetComponent<PlayerMovement>();
            move?.SetMovementLocked(true);
            GetComponent<Health>()?.SetDamageTakenMultiplier(d.multiplier);
            StartCoroutine(IronWallRoutine(d, move));
        }

        IEnumerator IronWallRoutine(SkillDef d, PlayerMovement move)
        {
            _ironWallUntil = Time.time + DurationOf(d, d.duration);
            var frames = d.vfxFrames;
            int half = frames != null ? frames.Length / 2 : 0;
            Sprite[] back = half > 0 ? Slice(frames, 0, half) : frames;
            Sprite[] front = half > 0 ? Slice(frames, half, half) : null;
            var rear = KitVfx.PlayAttached(back, transform, Vector3.zero, 8f, false, -8, true);
            var fore = front != null ? KitVfx.PlayAttached(front, transform, Vector3.zero, 8f, false, 30, true) : null;
            yield return new WaitForSeconds(DurationOf(d, d.duration));
            _ironWallUntil = 0f;
            if (rear != null) Destroy(rear.gameObject);
            if (fore != null) Destroy(fore.gameObject);
            move?.SetMovementLocked(false);
            if (_stealthTimer <= 0f) GetComponent<Health>()?.SetDamageTakenMultiplier(1f);
        }

        void BeginQuake(SkillDef d)
        {
            if (!_slashPending) _pendingStep = -1;
            StartCoroutine(QuakeRoutine(d));
        }

        IEnumerator QuakeRoutine(SkillDef d)
        {
            int waves = Mathf.Max(1, d.count);
            for (int i = 0; i < waves; i++)
            {
                _visual?.PlaySlashSwing(_facing, false, 0.3f);
                float radius = d.radius + i * 1f;
                if (d.vfxFrames != null && d.vfxFrames.Length >= 2)
                {
                    int row = Mathf.Min(i, d.vfxFrames.Length / 2 - 1);
                    KitVfx.Play(new[] { d.vfxFrames[row * 2], d.vfxFrames[row * 2 + 1] }, transform.position, 8f, false, -30);
                }
                ApplyAreaDamage(transform.position, radius, Out(d.damage, d), d.knockback, d.popupColor);
                if (i < waves - 1) yield return new WaitForSeconds(d.interval);
            }
        }

        void BeginLeapBack(SkillDef d)
        {
            Vector2 dir = _facing.sqrMagnitude > 0.01f ? _facing.normalized : Vector2.down;
            Vector2 from = transform.position;
            GetComponent<PlayerMovement>()?.OverrideVelocity(-dir * (3f / 0.22f), 0.22f);
            KitVfx.Play(d.vfxFrames, from, 16f, false, 20);
            var zone = new GameObject("VineSnare");
            zone.transform.position = from;
            var slow = zone.AddComponent<R2CSlowZone>();
            slow.Configure(d.radius > 0.1f ? d.radius : 1.5f, 0.5f, d.duration > 0.1f ? d.duration : 2f, enemyMask);
            if (d.projectilePoses != null && d.projectilePoses.Length > 0)
                KitVfx.PlayAttached(d.projectilePoses, zone.transform, Vector3.zero, 5f, false, -25, true);
        }

        void BeginArrowRain(SkillDef d)
        {
            Vector2 dir = _facing.sqrMagnitude > 0.01f ? _facing.normalized : Vector2.down;
            Vector2 center = _skillAimPoint ?? (Vector2)transform.position + dir * 4f;
            StartCoroutine(RainRoutine(d, center));
        }

        IEnumerator RainRoutine(SkillDef d, Vector2 center)
        {
            if (d.vfxFrames != null && d.vfxFrames.Length > 0)
                KitVfx.PlayAttached(d.vfxFrames, NewAnchor(center), Vector3.zero, 6f, false, -20, true);
            int waves = Mathf.Max(1, d.count);
            for (int i = 0; i < waves; i++)
            {
                ApplyAreaDamage(center, d.radius, Out(d.damage, d), d.knockback, d.popupColor);
                if (d.projectilePoses != null && d.projectilePoses.Length > 0)
                {
                    int drops = 3;
                    for (int k = 0; k < drops; k++)
                    {
                        Vector2 at = center + Random.insideUnitCircle * d.radius;
                        KitVfx.Play(d.projectilePoses, at, 10f, false, 30);
                    }
                }
                if (i < waves - 1) yield return new WaitForSeconds(d.interval > 0.01f ? d.interval : 0.2f);
            }
        }

        void BeginWindStep(SkillDef d)
        {
            var move = GetComponent<PlayerMovement>();
            StatusHaste.Apply(move, 1.4f, d.duration > 0.1f ? d.duration : 3f);
            var health = GetComponent<Health>();
            health?.ArmDodge();
            if (d.vfxFrames != null && d.vfxFrames.Length > 0)
                KitVfx.PlayAttached(d.vfxFrames, transform, Vector3.zero, d.vfxFps > 1f ? d.vfxFps : 12f, false, -5, true);
            if (health != null)
            {
                Sprite[] puff = d.projectilePoses;
                health.Dodged += OnDodge;
                void OnDodge(Health h)
                {
                    h.Dodged -= OnDodge;
                    if (puff != null && puff.Length > 0)
                        KitVfx.Play(puff, transform.position, 16f, false, 40);
                }
            }
        }

        void BeginPierceBeam(SkillDef d)
        {
            if (!_slashPending) _pendingStep = -1;
            _visual?.PlaySlashSwing(_facing, false, 0.4f);
            Vector2 dir = _facing.sqrMagnitude > 0.01f ? _facing.normalized : Vector2.right;
            var hit = new HashSet<Health>();
            var list = new List<Health>();
            for (float dist = 0.4f; dist <= 9f; dist += 0.45f)
            {
                CombatTargeting.OverlapEnemies((Vector2)transform.position + dir * dist, 0.25f, list, enemyMask);
                foreach (var h in list)
                {
                    if (!hit.Add(h)) continue;
                    h.TakeDamage(Out(d.damage, d), h.transform.position, dir * d.knockback);
                    if (h.LastDamageApplied > 0)
                        DamagePopup.Spawn(h.transform.position + Vector3.up * 0.4f, h.LastDamageApplied, d.popupColor);
                }
            }
            if (d.vfxFrames != null && d.vfxFrames.Length >= 18)
                TileBeam(d.vfxFrames, dir);
            else if (d.vfxFrames != null && d.vfxFrames.Length > 0)
                KitVfx.Play(d.vfxFrames, (Vector2)transform.position + dir * 4.5f + Vector2.up * 0.4f, 20f, dir.x < 0f, 35);
            if (hit.Count > 0) ApplyKitHitFeedback();
            else if (d.shakeAmp > 0f) _cameraFollow?.Shake(d.shakeAmp, d.shakeDur);
        }

        void BeginSlowOrb(SkillDef d)
        {
            Vector2 facing = _facing.sqrMagnitude > 0.01f ? _facing.normalized : Vector2.right;
            Vector2 spawn = ArrowSpawn(facing);
            Vector2 dir = facing;
            float reach = Mathf.Max(AutoTargetRadius, d.range > 0.1f ? d.range : AutoTargetRadius);
            var target = CombatTargeting.LockedOrNearest(_stickyTarget, transform.position, reach, enemyMask);
            if (target != null)
            {
                float speed = d.speed > 0.05f ? d.speed : 5f;
                Vector2 chest = CombatTargeting.LeadPoint(target, spawn, CombatTargeting.BodyPoint(target), speed);
                dir = CombatTargeting.ShotDirection(spawn, chest, facing);
                spawn = ArrowSpawn(dir);
                chest = CombatTargeting.LeadPoint(target, spawn, CombatTargeting.BodyPoint(target), speed);
                dir = CombatTargeting.ShotDirection(spawn, chest, dir);
            }
            var sparkle = _kit != null && _kit.combo != null ? _kit.combo.sparkle : null;
            KitProjectile.Fire(spawn, dir, d.projectilePoses,
                d.speed, d.range, 0, d.knockback, 0, 0.5f, 0f, enemyMask, d.popupColor, null, 1, d.radius, d.vfxFrames, 2, Out(d.damage, d),
                () => ApplyKitHitFeedback(), sparkle);
            _visual?.PlaySlashSwing(facing, false, 0.35f);
        }

        void BeginBlink(SkillDef d)
        {
            Vector2 dir = _facing.sqrMagnitude > 0.01f ? _facing.normalized : Vector2.right;
            float dist = d.dashDistance > 0.1f ? d.dashDistance : 3.5f;
            Vector2 from = transform.position;
            float travel = StopAtFog(from, dir, dist);
            Vector2 to = from + dir * travel;
            to = CampMap.ClampLanding(from, to);
            if (d.vfxFrames != null && d.vfxFrames.Length >= 4)
            {
                KitVfx.Play(d.vfxFrames, from, 20f, false, 30);
                KitVfx.Play(new[] { d.vfxFrames[1], d.vfxFrames[2], d.vfxFrames[3] }, to, 20f, false, 30);
            }
            else if (d.vfxFrames != null && d.vfxFrames.Length > 0)
                KitVfx.Play(d.vfxFrames, from, 20f, false, 30);
            transform.position = to;
            GetComponent<Rigidbody2D>().position = to;
            if (d.vfxFrames == null || d.vfxFrames.Length < 4)
            {
                if (d.projectilePoses != null && d.projectilePoses.Length > 0)
                    KitVfx.Play(d.projectilePoses, to, 20f, false, 30);
                else if (d.vfxFrames != null)
                    KitVfx.Play(d.vfxFrames, to, 20f, false, 30);
            }
            GetComponent<Health>()?.GrantInvulnerability(0.1f);
        }

        /// <summary>Blink may cross the yard, but not land in unopened fog.</summary>
        static float StopAtFog(Vector2 from, Vector2 dir, float travel)
        {
            var district = GameObject.Find("HomeDistrict");
            if (district == null) return travel;
            Vector2 local = district.transform.InverseTransformPoint(from);
            if (local.x < -18f || local.x >= 18f || local.y < -16f || local.y >= 18f) return travel;
            const float body = 0.45f;
            float safe = travel;
            for (float d = 0.15f; d <= travel; d += 0.15f)
            {
                Vector2 p = district.transform.InverseTransformPoint(from + dir * d);
                if (!HomeArea.Open(p)) { safe = Mathf.Max(0f, d - body); break; }
            }
            return safe;
        }

        void BeginRuneZone(SkillDef d)
        {
            var target = SkillTargetOr(d.range > 0.1f ? d.range : 5.5f);
            Vector2 dir = _facing.sqrMagnitude > 0.01f ? _facing.normalized : Vector2.down;
            Vector2 center = target != null ? (Vector2)target.transform.position : (Vector2)transform.position + dir * 3f;
            if (d.vfxFrames != null && d.vfxFrames.Length > 0)
                KitVfx.PlayAttached(d.vfxFrames, NewAnchor(center), Vector3.zero, 10f, false, -22, true);
            var zone = new GameObject("RuneZone");
            zone.transform.position = center;
            zone.AddComponent<R2CSlowZone>().Configure(d.radius, 0.6f, d.duration, enemyMask);
            StartCoroutine(TickZone(d, center));
        }

        IEnumerator TickZone(SkillDef d, Vector2 center)
        {
            int ticks = Mathf.Max(1, d.count);
            for (int i = 0; i < ticks; i++)
            {
                ApplyAreaDamage(center, d.radius, Out(d.damage, d), 0.2f, d.popupColor);
                if (i < ticks - 1) yield return new WaitForSeconds(d.interval > 0.01f ? d.interval : 0.5f);
            }
        }

        void BeginManaShield(SkillDef d)
        {
            var health = GetComponent<Health>();
            if (health == null) return;
            int absorb = d.damage > 0 ? d.damage : 40;
            float bonus = SkillTree.Percent(_kit, SkillTree.SlotOf(_kit, d), NodeEffect.Absorption);
            absorb = Mathf.RoundToInt(absorb * (1f + bonus / 100f));
            health.SetShield(absorb, d.duration > 0.1f ? d.duration : 4f);
            var frames = d.vfxFrames;
            if (frames == null || frames.Length < 6) return;
            KitVfx.Play(new[] { frames[0] }, transform.position + Vector3.up * 0.4f, 12f, false, 25);
            var bubble = KitVfx.PlayAttached(new[] { frames[1], frames[2] }, transform, Vector3.up * 0.4f, 1f / 0.15f, false, 25, true);
            void Stop()
            {
                health.ShieldHit -= Flash;
                health.ShieldBroke -= Break;
            }
            void Flash(Health h, int used)
            {
                KitVfx.Play(new[] { frames[3] }, transform.position + Vector3.up * 0.4f, 1f / 0.06f, false, 30);
            }
            void Break(Health h)
            {
                Stop();
                if (bubble != null) Destroy(bubble.gameObject);
                KitVfx.Play(new[] { frames[4], frames[5] }, transform.position + Vector3.up * 0.4f, 1f / 0.06f, false, 30);
            }
            health.ShieldHit += Flash;
            health.ShieldBroke += Break;
            StartCoroutine(After(d.duration > 0.1f ? d.duration : 4f, () =>
            {
                if (health.ShieldPoints <= 0) return;
                Stop();
                if (bubble != null) Destroy(bubble.gameObject);
            }));
        }

        void BeginMeteor(SkillDef d)
        {
            float zone = d.radius > 0.1f ? d.radius : 3f;
            Vector2 center;
            if (_skillAimPoint.HasValue && _skillTarget != null && _skillTarget == TapTarget.SelectedEnemy)
                center = _skillAimPoint.Value; // the tapped monster beats the densest spot
            else if (!TryDensestEnemyPoint(8f, zone, out center))
            {
                Vector2 dir = _facing.sqrMagnitude > 0.01f ? _facing.normalized : Vector2.down;
                center = (Vector2)transform.position + dir * 4f;
            }
            StartCoroutine(MeteorRoutine(d, center, zone));
        }

        /// <summary>Enemy who has the most neighbours inside the zone, among enemies in search range.</summary>
        bool TryDensestEnemyPoint(float searchRange, float zoneRadius, out Vector2 point)
        {
            point = Vector2.zero;
            var pool = new List<Health>();
            CombatTargeting.OverlapEnemies(transform.position, searchRange, pool, enemyMask);
            Health best = null;
            int bestCount = 0;
            float bestDist = float.MaxValue;
            for (int i = 0; i < pool.Count; i++)
            {
                var h = pool[i];
                if (h == null) continue;
                int n = 0;
                for (int j = 0; j < pool.Count; j++)
                {
                    if (pool[j] == null) continue;
                    if (Vector2.Distance(h.transform.position, pool[j].transform.position) <= zoneRadius)
                        n++;
                }
                float dist = Vector2.Distance(transform.position, h.transform.position);
                if (n > bestCount || (n == bestCount && dist < bestDist))
                {
                    best = h;
                    bestCount = n;
                    bestDist = dist;
                }
            }
            if (best == null) return false;
            point = best.transform.position;
            return true;
        }

        IEnumerator MeteorRoutine(SkillDef d, Vector2 center, float zoneRadius)
        {
            if (d.vfxFrames != null && d.vfxFrames.Length > 0)
                KitVfx.PlayAttached(d.vfxFrames, NewAnchor(center), Vector3.zero, 6f, false, -20, true);
            int stars = Mathf.Max(1, d.count);
            var struck = new List<Health>();
            for (int i = 0; i < stars; i++)
            {
                Vector2 at = StarPoint(center, zoneRadius, struck);
                if (d.projectilePoses != null && d.projectilePoses.Length > 0)
                    KitVfx.Play(d.projectilePoses, at, 12f, false, 40);
                ApplyAreaDamage(at, 1f, Out(d.damage, d), d.knockback, d.popupColor);
                if (d.hitstop > 0f && HitStop.Instance != null) HitStop.Instance.Trigger(d.hitstop);
                if (d.shakeAmp > 0f) _cameraFollow?.Shake(d.shakeAmp, d.shakeDur);
                if (i == 0) KitVfx.ScreenTint(new Color(0.45f, 0.2f, 0.7f, 0.08f), 0.1f);
                if (i < stars - 1) yield return new WaitForSeconds(d.interval > 0.01f ? d.interval : 0.3f);
            }
        }

        Vector2 StarPoint(Vector2 center, float zoneRadius, List<Health> struck)
        {
            var pool = new List<Health>();
            CombatTargeting.OverlapEnemies(center, zoneRadius, pool, enemyMask);
            Health pick = null;
            var fresh = new List<Health>();
            for (int i = 0; i < pool.Count; i++)
                if (pool[i] != null && !struck.Contains(pool[i]))
                    fresh.Add(pool[i]);
            if (fresh.Count > 0)
                pick = fresh[Random.Range(0, fresh.Count)];
            else if (pool.Count > 0)
                pick = pool[Random.Range(0, pool.Count)];
            if (pick == null)
                return center + Random.insideUnitCircle * zoneRadius;
            if (!struck.Contains(pick))
                struck.Add(pick);
            Vector2 offset = Random.insideUnitCircle * 0.3f;
            return (Vector2)pick.transform.position + offset;
        }

        void TileBeam(Sprite[] frames, Vector2 dir)
        {
            bool vertical = Mathf.Abs(dir.y) > Mathf.Abs(dir.x);
            int row = vertical ? 9 : 0;
            bool flipX = !vertical && dir.x < 0f;
            bool flipY = vertical && dir.y > 0f;
            Vector2 origin = ArrowSpawn(dir);
            PlaceBeam(frames, row, origin, flipX, flipY);
            for (float d = 2f; d < 9f; d += 2f)
                PlaceBeam(frames, row + 3, origin + dir * d, flipX, flipY);
            PlaceBeam(frames, row + 6, origin + dir * 9f, flipX, flipY);
        }

        void PlaceBeam(Sprite[] frames, int start, Vector2 at, bool flipX, bool flipY)
        {
            if (start + 2 >= frames.Length) return;
            var host = new GameObject("BeamBit");
            host.transform.position = at;
            Object.Destroy(host, 0.35f);
            var v = KitVfx.PlayAttached(new[] { frames[start], frames[start + 1], frames[start + 2] }, host.transform, Vector3.zero, 20f, flipX, 45, true);
            if (v == null || !flipY) return;
            var sr = v.GetComponent<SpriteRenderer>();
            if (sr != null) sr.flipY = true;
        }

        void StunInRadius(Vector2 center, float radius, float seconds)
        {
            var list = new List<Health>();
            CombatTargeting.OverlapEnemies(center, radius, list, enemyMask);
            foreach (var h in list)
                StatusStun.Apply(h, seconds);
        }

        IEnumerator After(float seconds, System.Action then)
        {
            if (seconds > 0f) yield return new WaitForSeconds(seconds);
            then?.Invoke();
        }

        static Sprite[] Slice(Sprite[] all, int start, int count)
        {
            var a = new Sprite[count];
            for (int i = 0; i < count; i++)
                a[i] = start + i < all.Length ? all[start + i] : null;
            return a;
        }

        static Transform NewAnchor(Vector2 pos)
        {
            var go = new GameObject("R2CAnchor");
            go.transform.position = pos;
            Object.Destroy(go, 4f);
            return go.transform;
        }
    }
}
