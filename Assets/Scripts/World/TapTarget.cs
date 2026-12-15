using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace GameplayPrototype
{
    /// <summary>
    /// Tap (or left-click) a world interactable to select it: a blue arrow bobs over it and the hero walks there
    /// (AutoWalk.GoLocal). While the hero is in reach the R button turns into its action (SkillHotbarUI).
    /// Drop rules: taking over the walk, walking away past 2x radius, tapping empty ground, zone change, death.
    /// </summary>
    public class TapTarget : MonoBehaviour
    {
        const float TapSeconds = 0.35f, TapPixels = 18f, PickDistance = 0.9f;

        static TapTarget _one;
        static WorldInteractable _selected;
        static bool _walking, _arrived, _tookOver, _act;
        static int _chases;
        const int MaxChases = 3;

        /// <summary>The monster moved off while the hero walked (archers step back): walk again, a few times.</summary>
        public static bool ChaseAgain(bool inReach, int chases) => !inReach && chases < MaxChases;

        bool _down, _downOverUi;
        float _downAt;
        Vector2 _downPos, _lastPos;
        SpriteRenderer _arrow;

        public static WorldInteractable Selected => _selected;

        static Health _enemy;

        /// <summary>The monster or boss the player tapped; the arrow marks it and R hits it first.</summary>
        public static Health SelectedEnemy => _enemy;

        static int _offerFrame = -10;
        static string _offerIcon;

        /// <summary>
        /// Called every frame by things the hero uses by standing next to them without a world target
        /// (explore chests, cracked rocks, maze chests): the R button turns into this action meanwhile.
        /// </summary>
        public static void OfferUse(string icon)
        {
            _offerFrame = Time.frameCount;
            _offerIcon = icon;
        }

        /// <summary>The icon offered this frame or the last one; null when nothing offers.</summary>
        public static string Offered => Time.frameCount - _offerFrame <= 1 ? _offerIcon : null;

        public static bool InReach
        {
            get
            {
                if (_selected == null) return false;
                var hero = Hero();
                return hero != null && _selected.InRange(hero.position);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            _one = null;
            _selected = null;
            _enemy = null;
            _offerFrame = -10;
            _liftedLabel = null;
            _markedUi = null;
            _offerIcon = null;
            _walking = _arrived = _tookOver = _act = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (_one != null) return;
            var go = new GameObject("TapTarget");
            DontDestroyOnLoad(go);
            _one = go.AddComponent<TapTarget>();
        }

        /// <summary>How far the selected target's name rises; the arrow sits in the name's old spot.</summary>
        public const float NameLift = 0.6f;

        static Transform _liftedLabel;
        static float _labelY;
        static EnemyWorldUI _markedUi;

        /// <summary>The arrow marks NPCs only; a selected monster shows its HP bar instead.</summary>
        public static bool ArrowShown(bool npcSelected, bool enemySelected) => npcSelected;

        static void Unlift()
        {
            if (_liftedLabel != null) _liftedLabel.localPosition = new Vector3(_liftedLabel.localPosition.x, _labelY, _liftedLabel.localPosition.z);
            if (_markedUi != null) _markedUi.Marked = false;
            _liftedLabel = null;
            _markedUi = null;
        }

        static void Lift(Component target)
        {
            Unlift();
            if (target == null) return;
            var label = target.transform.Find("Label");
            if (label != null)
            {
                _liftedLabel = label;
                _labelY = label.localPosition.y;
                label.localPosition = new Vector3(label.localPosition.x, _labelY + NameLift, label.localPosition.z);
                return;
            }
            var ui = target.GetComponentInParent<EnemyWorldUI>();
            if (ui == null) ui = target.GetComponentInChildren<EnemyWorldUI>();
            // A monster gets no arrow: its HP bar stays up as the mark.
            if (ui != null) { ui.Marked = true; _markedUi = ui; }
        }

        /// <summary>The name's unlifted spot (arrow goes here), or false when the target has no name.</summary>
        static bool NameSpot(out Vector3 spot)
        {
            spot = default;
            if (_liftedLabel != null) { spot = _liftedLabel.position - new Vector3(0f, NameLift, 0f); return true; }
            return false;
        }

        public static void Select(WorldInteractable t)
        {
            if (_walking) AutoWalk.Stop();
            _selected = t;
            _enemy = null;
            _walking = _arrived = _tookOver = _act = false;
            Lift(t);
        }

        /// <summary>Marks a monster or boss; any NPC selection (and its walk) is dropped.</summary>
        public static void SelectEnemy(Health h)
        {
            if (_walking && AutoWalk.Active) AutoWalk.Stop();
            _selected = null;
            _enemy = h;
            _walking = _arrived = _tookOver = _act = false;
            Lift(h);
        }

        public static void Clear()
        {
            if (_walking && AutoWalk.Active) AutoWalk.Stop();
            _selected = null;
            _enemy = null;
            _walking = _arrived = _tookOver = _act = false;
            Unlift();
        }

        /// <summary>Drops a target that was destroyed, switched off, or (a monster) killed.</summary>
        public static void Validate()
        {
            if (_selected == null || !_selected.isActiveAndEnabled) { if (!ReferenceEquals(_selected, null)) Clear(); }
            if (!ReferenceEquals(_enemy, null) && (_enemy == null || !_enemy.isActiveAndEnabled || _enemy.IsDead))
            {
                if (_walking && AutoWalk.Active) AutoWalk.Stop();
                _walking = _act = false;
                _enemy = null;
                Unlift();
            }
        }

        // ------------------------------------------------------------------ pure rules

        public static bool IsTap(float heldSeconds, float movedPx) => heldSeconds <= TapSeconds && movedPx <= TapPixels;

        public static bool AcceptTap(bool overUi, float heldSeconds, float movedPx) => !overUi && IsTap(heldSeconds, movedPx);

        /// <summary>Nearest active, seekable interactable within <paramref name="maxDist"/>; monsters never count.</summary>
        public static WorldInteractable PickAt(Vector2 world, IList<WorldInteractable> all, float maxDist = PickDistance)
        {
            WorldInteractable best = null;
            float bestD = maxDist * maxDist;
            for (int i = 0; i < all.Count; i++)
            {
                var t = all[i];
                if (t == null || !t.isActiveAndEnabled || !t.Seekable || t.GetComponentInParent<EnemyController>() != null) continue;
                float d = ((Vector2)t.transform.position - world).sqrMagnitude;
                if (d <= bestD) { bestD = d; best = t; }
            }
            return best;
        }

        /// <summary>Monster under a tap: its drawn body (+0.2) contains the point; nearest body centre wins.</summary>
        public static Health PickEnemy(Vector2 world, IList<EnemyController> all, out float dist)
        {
            EnemyController best = null;
            dist = float.MaxValue;
            for (int i = 0; i < all.Count; i++)
            {
                var e = all[i];
                if (e == null || !e.isActiveAndEnabled || !TryBounds(e, out var b)) continue;
                b.Expand(0.2f);
                if (!b.Contains(new Vector3(world.x, world.y, b.center.z))) continue;
                float d = Vector2.Distance(b.center, world);
                if (d < dist) { dist = d; best = e; }
            }
            if (best == null) return null;
            var h = best.GetComponent<Health>();
            return h != null ? h : best.GetComponentInParent<Health>();
        }

        /// <summary>One tap on both an NPC and a monster: the closer drawn body wins.</summary>
        public static bool EnemyWins(float npcDist, float enemyDist) => enemyDist < npcDist;

        /// <summary>Monster taps work everywhere gameplay runs (campaign levels too), except these.</summary>
        public static bool EnemyInputOff(bool buildOpen, bool farm, bool typing, bool paused) => buildOpen || farm || typing || paused;

        /// <param name="alive">The target is still on and the hero is alive.</param>
        public static bool ShouldDrop(bool alive, bool arrived, float dist, float radius, bool playerTookOver)
            => !alive || dist > FarDrop || (arrived && dist > 2f * radius);  // a stick take-over only cancels the walk

        /// <summary>Past this many units from the hero any selection drops, reached or not.</summary>
        public const float FarDrop = 14f;

        public static bool EnemyTooFar(float dist) => dist > FarDrop;

        /// <summary>A monster walked into reach while R's walk was still heading for where it stood.</summary>
        public static bool CutWalkShort(bool walking, bool act, bool enemySelected, bool enemyInReach)
            => walking && act && enemySelected && enemyInReach;

        /// <summary>R attacked directly: drop the pending walk so it does not swing again on arrival.</summary>
        public static void CancelWalk()
        {
            if (!_walking) return;
            if (AutoWalk.Active) AutoWalk.Stop();
            _walking = _act = false;
        }

        // ------------------------------------------------------------------ frame

        void Update()
        {
            Validate();
            ReadTap();
            TickWalk();
            PaintArrow();
        }

        static bool InputOff()
        {
            var nav = WorldNavigator.Instance;
            return nav == null || nav.Current == WorldZone.None || BuildMode.IsOpen || HomeFarm.Active || PlayerChat.Typing;
        }

        void ReadTap()
        {
            bool npcOff = InputOff();
            if (npcOff && EnemyInputOff(BuildMode.IsOpen, HomeFarm.Active, PlayerChat.Typing, Time.timeScale == 0f)) { _down = false; return; }
            bool held;
            Vector2 pos;
            int id = -1;
            if (MobileTouch.TryFinger(out pos, out bool began, out held, out id))
            {
                if (began) StartPress(pos, MobileTouch.OverUi(id));
            }
            else if (Mouse.current != null && (Mouse.current.leftButton.isPressed || Mouse.current.leftButton.wasReleasedThisFrame))
            {
                pos = Mouse.current.position.ReadValue();
                held = Mouse.current.leftButton.isPressed;
                if (Mouse.current.leftButton.wasPressedThisFrame)
                    StartPress(pos, EventSystem.current != null && EventSystem.current.IsPointerOverGameObject());
            }
            else held = false;

            if (_down && held) { _lastPos = pos; return; }
            if (!_down || held) return;
            _down = false;
            if (AcceptTap(TapOverUi(_downOverUi, UiAt(_downPos)), Time.unscaledTime - _downAt, (_lastPos - _downPos).magnitude))
                OnTap(_lastPos, npcOff);
        }

        /// <summary>A tap counts as on the UI when either end of it lands on a raycast UI element.</summary>
        public static bool TapOverUi(bool atPress, bool atRelease) => atPress || atRelease;

        static readonly System.Collections.Generic.List<RaycastResult> _uiHits = new System.Collections.Generic.List<RaycastResult>();

        /// <summary>
        /// Raycasts the UI at a screen point. Unlike IsPointerOverGameObject this does not depend on
        /// the UI module having already handled a finger that touched down this frame.
        /// </summary>
        static bool UiAt(Vector2 screen)
        {
            var es = EventSystem.current;
            if (es == null) return false;
            var data = new PointerEventData(es) { position = screen };
            _uiHits.Clear();
            es.RaycastAll(data, _uiHits);
            bool hit = _uiHits.Count > 0;
            _uiHits.Clear();
            return hit;
        }

        void StartPress(Vector2 pos, bool overUi)
        {
            _down = true;
            _downOverUi = overUi;
            _downAt = Time.unscaledTime;
            _downPos = _lastPos = pos;
        }

        static void OnTap(Vector2 screen, bool npcOff = false)
        {
            var cam = Camera.main;
            var hero = Hero();
            if (cam == null || hero == null) return;
            Vector2 world = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -cam.transform.position.z));
            WorldInteractable t = null;
            float npcDist = float.MaxValue;
            if (!npcOff)
            {
                var all = Object.FindObjectsByType<WorldInteractable>(FindObjectsSortMode.None);
                t = PickBySprite(world, all, out npcDist);
                if (t == null)
                {
                    t = PickAt(world, all);
                    if (t != null) npcDist = Vector2.Distance(t.transform.position, world);
                }
            }
            var enemy = PickEnemy(world, Object.FindObjectsByType<EnemyController>(FindObjectsSortMode.None), out float enemyDist);
            if (enemy != null && EnemyWins(npcDist, enemyDist)) { SelectEnemy(enemy); return; }
            if (t == null) { Clear(); return; }
            Select(t);
            // Tap only selects; the R button walks there (Approach).
            if (t.InRange(hero.position)) _arrived = true;
        }

        /// <summary>A tap on the drawn body (a head well above the feet) picks that interactable first.</summary>
        static WorldInteractable PickBySprite(Vector2 world, IList<WorldInteractable> all, out float dist)
        {
            WorldInteractable best = null;
            float bestD = float.MaxValue;
            dist = float.MaxValue;
            for (int i = 0; i < all.Count; i++)
            {
                var t = all[i];
                if (t == null || !t.isActiveAndEnabled || !t.Seekable || t.GetComponentInParent<EnemyController>() != null) continue;
                if (!TryBounds(t, out var b)) continue;
                b.Expand(0.2f);
                if (!b.Contains(new Vector3(world.x, world.y, b.center.z))) continue;
                float d = ((Vector2)b.center - world).sqrMagnitude;
                if (d < bestD) { bestD = d; best = t; }
            }
            if (best != null) dist = Mathf.Sqrt(bestD);
            return best;
        }

        static bool TryBounds(Component t, out Bounds b)
        {
            b = default;
            bool any = false;
            foreach (var sr in t.GetComponentsInChildren<SpriteRenderer>())
            {
                if (!sr.enabled || sr.sprite == null || sr == _one?._arrow) continue;
                if (!any) { b = sr.bounds; any = true; } else b.Encapsulate(sr.bounds);
            }
            if (!any)
            {
                var parentSr = t.GetComponentInParent<SpriteRenderer>();
                if (parentSr != null && parentSr.sprite != null) { b = parentSr.bounds; any = true; }
            }
            return any;
        }

        /// <summary>The selected monster is close enough for the attack to aim at it.</summary>
        public static bool EnemyInReach
        {
            get
            {
                var hero = Hero();
                if (_enemy == null || hero == null) return false;
                var combat = hero.GetComponent<PlayerCombat>();
                float reach = combat != null ? combat.AimReach : 1.8f;
                float d = Mathf.Min(Vector2.Distance(hero.position, CombatTargeting.BodyPoint(_enemy)), Vector2.Distance(hero.position, _enemy.transform.position));
                return d <= reach;
            }
        }

        /// <summary>R pressed with a far selection: walk there, then act once on arrival. True when a walk started.</summary>
        public static bool Approach()
        {
            var hero = Hero();
            if (hero == null) return false;
            if (_selected != null)
            {
                if (_selected.InRange(hero.position)) return false;
                _walking = AutoWalk.GoLocal(_selected.transform.position, _selected.Radius * 0.8f, _selected.GetComponentsInChildren<Collider2D>());
            }
            else if (_enemy != null)
            {
                var combat = hero.GetComponent<PlayerCombat>();
                float reach = combat != null ? combat.AimReach : 1.8f;
                _walking = AutoWalk.GoLocal(_enemy.transform.position, reach * 0.8f, _enemy.GetComponentsInChildren<Collider2D>(), true);
            }
            else return false;
            _act = _walking;
            _chases = 0;
            _tookOver = false;
            return _walking;
        }

        /// <summary>The walk R started reached its goal: talk to the NPC, or swing once at the monster.</summary>
        static void ActOnArrive(Transform hero)
        {
            if (_selected != null) { MobileTouch.SetInteractHeld(true); MobileTouch.SetInteractHeld(false); return; }
            if (_enemy == null || hero == null) return;
            if (ChaseAgain(EnemyInReach, _chases)) { int next = _chases + 1; Approach(); _chases = next; return; }
            hero.GetComponent<PlayerCombat>()?.TryCast(SkillId.Sword);
        }

        static void TickWalk()
        {
            var hero = Hero();
            if (CutWalkShort(_walking, _act, _enemy != null, EnemyInReach))
            {
                _walking = _act = false;
                if (AutoWalk.Active) AutoWalk.Stop();
                ActOnArrive(hero);
            }
            if (_enemy != null && hero != null && TryBounds(_enemy, out var eb) && EnemyTooFar(Vector2.Distance(hero.position, eb.center))) Clear();
            if (_walking && !AutoWalk.Active)
            {
                _walking = false;
                string stop = AutoWalk.LastStop;
                bool act = _act;
                _act = false;
                if (act && stop == "arrived") ActOnArrive(hero);
                // (ActOnArrive may start a chase walk, which sets _act again)
                if (stop == "player") _tookOver = true;
            }
            if (_selected == null) return;
            var health = hero != null ? hero.GetComponent<Health>() : null;
            bool alive = hero != null && (health == null || !health.IsDead);
            float dist = hero != null ? Vector2.Distance(hero.position, _selected.transform.position) : 0f;
            if (hero != null && _selected.InRange(hero.position)) _arrived = true;
            if (ShouldDrop(alive, _arrived, dist, _selected.Radius, _tookOver)) Clear();
        }

        void PaintArrow()
        {
            if (_arrow == null)
            {
                var go = new GameObject("TapTargetArrow");
                go.transform.SetParent(transform, false);
                _arrow = go.AddComponent<SpriteRenderer>();
                _arrow.sprite = Resources.Load<Sprite>("UI/Interact/IC_TargetArrow");
                _arrow.sortingOrder = 5000;
            }
            Component target = _selected;
            bool on = ArrowShown(_selected != null, _enemy != null) && _arrow.sprite != null;
            _arrow.enabled = on;
            if (!on) return;
            // Like the reference: a still arrow under the name, which was lifted to make room.
            if (NameSpot(out var spot)) { _arrow.transform.position = new Vector3(spot.x, spot.y, 0f); return; }
            bool hasB = TryBounds(target, out var b);
            float top = hasB ? b.max.y : target.transform.position.y + 1.2f;
            float x = hasB ? b.center.x : target.transform.position.x;
            _arrow.transform.position = new Vector3(x, top + 0.1f + _arrow.bounds.extents.y, 0f);
        }

        static Transform Hero()
        {
            var go = GameObject.FindGameObjectWithTag("Player");
            return go != null ? go.transform : null;
        }
    }
}
