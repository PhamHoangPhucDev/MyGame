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
        static bool _walking, _arrived, _tookOver;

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
            _walking = _arrived = _tookOver = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (_one != null) return;
            var go = new GameObject("TapTarget");
            DontDestroyOnLoad(go);
            _one = go.AddComponent<TapTarget>();
        }

        public static void Select(WorldInteractable t)
        {
            if (_walking) AutoWalk.Stop();
            _selected = t;
            _walking = _arrived = _tookOver = false;
        }

        public static void Clear()
        {
            if (_walking && AutoWalk.Active) AutoWalk.Stop();
            _selected = null;
            _walking = _arrived = _tookOver = false;
        }

        /// <summary>Drops a target that was destroyed or switched off.</summary>
        public static void Validate()
        {
            if (_selected == null || !_selected.isActiveAndEnabled) { if (!ReferenceEquals(_selected, null)) Clear(); }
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

        /// <param name="alive">The target is still on and the hero is alive.</param>
        public static bool ShouldDrop(bool alive, bool arrived, float dist, float radius, bool playerTookOver)
            => !alive || playerTookOver || (arrived && dist > 2f * radius);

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
            if (InputOff()) { _down = false; return; }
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
                OnTap(_lastPos);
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

        static void OnTap(Vector2 screen)
        {
            var cam = Camera.main;
            var hero = Hero();
            if (cam == null || hero == null) return;
            Vector2 world = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -cam.transform.position.z));
            var all = Object.FindObjectsByType<WorldInteractable>(FindObjectsSortMode.None);
            var t = PickBySprite(world, all) ?? PickAt(world, all);
            if (t == null) { Clear(); return; }
            Select(t);
            if (t.InRange(hero.position)) { _arrived = true; return; }
            _walking = AutoWalk.GoLocal(t.transform.position, t.Radius * 0.8f, t.GetComponentsInChildren<Collider2D>());
        }

        /// <summary>A tap on the drawn body (a head well above the feet) picks that interactable first.</summary>
        static WorldInteractable PickBySprite(Vector2 world, IList<WorldInteractable> all)
        {
            WorldInteractable best = null;
            float bestD = float.MaxValue;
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
            return best;
        }

        static bool TryBounds(WorldInteractable t, out Bounds b)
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

        static void TickWalk()
        {
            if (_selected == null) return;
            var hero = Hero();
            var health = hero != null ? hero.GetComponent<Health>() : null;
            bool alive = hero != null && (health == null || !health.IsDead);
            if (_walking && !AutoWalk.Active)
            {
                _walking = false;
                if (AutoWalk.LastStop == "player") _tookOver = true;
            }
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
            bool on = _selected != null && _arrow.sprite != null;
            _arrow.enabled = on;
            if (!on) return;
            float top = TryBounds(_selected, out var b) ? b.max.y : _selected.transform.position.y + 1.2f;
            float x = TryBounds(_selected, out b) ? b.center.x : _selected.transform.position.x;
            float bob = 0.1f * Mathf.Sin(Time.unscaledTime * Mathf.PI * 2f);
            _arrow.transform.position = new Vector3(x, top + 0.15f + _arrow.bounds.extents.y + bob, 0f);
        }

        static Transform Hero()
        {
            var go = GameObject.FindGameObjectWithTag("Player");
            return go != null ? go.transform : null;
        }
    }
}
