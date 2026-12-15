using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>
    /// One hidden passage. Bush, waterfall and canopy open when the hero walks into them; a cracked rock opens to the
    /// attack keys (R / Space), the use key (F) or the touch interact button while the hero stands next to it.
    /// A found secret is rebuilt already open.
    /// </summary>
    public class ExploreSecret : MonoBehaviour
    {
        string R(string rel) => ExploreRegions.Res(ExploreRegions.Resolve(_region != null ? _region.RegionId : "", _spec.id), rel);
        const float WalkInRange = 1.1f;   // from the centre, for covers the hero can walk under
        const float TouchRange = 0.45f;   // from the solid edge: the hero is pushing against the bush
        const float SmashRange = 0.7f;    // from the solid edge: close enough to swing at the rock

        SecretSpec _spec;
        ExploreRegion _region;
        SpriteRenderer _cover;
        SpriteRenderer _hint;
        Collider2D _solid;
        Transform _hero;
        Sprite[] _fall;
        float _clock;

        public bool Revealed { get; private set; }
        public SecretKind Kind => _spec.kind;
        public string ChestId => _spec.chestId;

        public void Init(SecretSpec spec, ExploreRegion region)
        {
            _spec = spec;
            _region = region;
            switch (spec.kind)
            {
                case SecretKind.Bush:
                    _cover = Part("Cover", Art(R("Trees/Bush_Leaf"), new Vector2(0.5f, 0f)), 0);
                    _solid = Solid(new Vector2(2.3f, 1.1f), new Vector2(0f, 0.5f));
                    break;
                case SecretKind.Crack:
                    _cover = Part("Cover", Art(R("Props/Rock_Cracked"), new Vector2(0.5f, 0f)), 0);
                    _solid = Solid(new Vector2(3f, 1.4f), new Vector2(0f, 0.7f));
                    break;
                case SecretKind.Falls:
                    Part("Cave", Art(R("Cliff/Cave_Mouth"), new Vector2(0.5f, 0f)), -1);
                    _fall = Frames(R("Cliff/Waterfall"), 20, new Vector2(0.5f, 0f));
                    _cover = Part("Curtain", _fall != null && _fall.Length > 0 ? _fall[0] : null, 2);
                    if (_cover != null) _cover.transform.localScale = new Vector3(2f, 1f, 1f);
                    break;
                case SecretKind.Canopy:
                    _cover = Part("Cover", Art(R("Trees/Tree_TealDark_Canopy"), new Vector2(0.5f, 0.028f)), 3);
                    break;
            }
            _hint = Part("Hint", Art(R("Props/Sparkle"), new Vector2(0.5f, 0.5f)), 5);
            if (_hint != null) _hint.transform.localPosition = new Vector3(0.6f, 1.6f, 0f);
            if (ExploreLedger.IsFound(spec.id)) Open(true);
        }

        /// <summary>Opens the passage; counts the secret only the first time it is ever found.</summary>
        public void Reveal()
        {
            if (Revealed) return;
            Open(false);
            if (ExploreLedger.MarkFound(_spec.id) && _region != null) _region.NotifyFound();
        }

        void Open(bool instant)
        {
            Revealed = true;
            if (_solid != null) _solid.enabled = false;
            if (_hint != null) _hint.enabled = false;
            if (_cover == null) return;
            switch (_spec.kind)
            {
                case SecretKind.Bush: _cover.color = new Color(1f, 1f, 1f, 0.35f); break;
                case SecretKind.Crack:
                    var rubble = Art(R("Props/Rock_Rubble"), new Vector2(0.5f, 0f));
                    if (rubble != null) _cover.sprite = rubble;
                    else _cover.enabled = false;
                    break;
                case SecretKind.Falls: _cover.color = new Color(1f, 1f, 1f, 0.45f); break;
                case SecretKind.Canopy: _cover.color = new Color(1f, 1f, 1f, 0.3f); break;
            }
        }

        void Update()
        {
            _clock += Time.deltaTime;
            if (_fall != null && _fall.Length > 0 && _cover != null) _cover.sprite = _fall[(int)(_clock * 8f) % _fall.Length];
            if (Revealed) return;
            if (_hint != null) _hint.enabled = Mathf.Repeat(_clock, 1.6f) < 0.5f;
            if (_hero == null)
            {
                var go = GameObject.FindGameObjectWithTag("Player");
                if (go == null) return;
                _hero = go.transform;
            }
            float d = EdgeDistance(_hero.position);
            if (_spec.kind == SecretKind.Crack)
            {
                if (d <= SmashRange)
                {
                    TapTarget.OfferUse("@IC_Harvest");
                    if (SmashPressed()) Reveal();
                }
            }
            else if (d <= (_solid != null ? TouchRange : WalkInRange)) Reveal();
        }

        /// <summary>Distance to the solid edge when there is one, otherwise to the secret centre.</summary>
        float EdgeDistance(Vector2 hero)
        {
            if (_solid == null || !_solid.enabled) return Vector2.Distance(hero, transform.position);
            var b = _solid.bounds;
            return Mathf.Sqrt(b.SqrDistance(new Vector3(hero.x, hero.y, b.center.z)));
        }

        static bool SmashPressed()
        {
            if (MobileTouch.On && MobileTouch.ConsumeInteract()) return true;
            var kb = PlayerChat.Typing ? null : UnityEngine.InputSystem.Keyboard.current;
            return kb != null && (kb.rKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.fKey.wasPressedThisFrame);
        }

        SpriteRenderer Part(string name, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 4000 + order;
            go.AddComponent<SpriteSorter>().baseOrder = order;
            return sr;
        }

        Collider2D Solid(Vector2 size, Vector2 offset)
        {
            var box = gameObject.AddComponent<BoxCollider2D>();
            box.size = size;
            box.offset = offset;
            return box;
        }

        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        static Sprite Art(string res, Vector2 pivot)
        {
            if (Cache.TryGetValue(res, out var s) && s != null) return s;
            var tex = Resources.Load<Texture2D>(res);
            if (tex == null) return null;
            s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot, 16f, 0, SpriteMeshType.FullRect);
            Cache[res] = s;
            return s;
        }

        static Sprite[] Frames(string res, int frameW, Vector2 pivot)
        {
            var tex = Resources.Load<Texture2D>(res);
            if (tex == null || frameW <= 0) return null;
            int n = tex.width / frameW;
            var list = new Sprite[n];
            for (int i = 0; i < n; i++)
                list[i] = Sprite.Create(tex, new Rect(i * frameW, 0, frameW, tex.height), pivot, 16f, 0, SpriteMeshType.FullRect);
            return list;
        }
    }
}
