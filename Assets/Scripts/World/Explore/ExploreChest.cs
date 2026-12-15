using UnityEngine;
using UnityEngine.InputSystem;

namespace GameplayPrototype
{
    /// <summary>
    /// Opens a hidden FieldChest on an outdoor map. The world interact prompt only searches WorldRoot, so the chest
    /// reads the use key (the player's binding), Space or the touch interact button itself, like the Camp props do.
    /// </summary>
    public class ExploreChest : MonoBehaviour
    {
        const float Range = 1.1f;
        const string Art = "World/OutdoorMaps/Shared/Props/";

        FieldChest _chest;
        ExploreRegion _region;
        SpriteRenderer _sr;
        Transform _hero;
        bool _near;

        public string Id { get; private set; }

        public void Init(ExploreChestSpec spec, ExploreRegion region)
        {
            Id = spec.id;
            _region = region;
            _chest = gameObject.AddComponent<FieldChest>();
            _chest.Init(spec.id, spec.itemId, spec.amount, spec.coins);
            var talk = GetComponent<WorldInteractable>();
            if (talk != null) talk.Seekable = false;
            _sr = gameObject.AddComponent<SpriteRenderer>();
            _sr.sortingOrder = 4000;
            gameObject.AddComponent<SpriteSorter>();
            Show(_chest.Status == "EMPTY");
        }

        public bool Opened => _chest != null && (_chest.Status == "OPENED" || _chest.Status == "EMPTY");

        /// <summary>Same result as pressing the use key next to the chest.</summary>
        public void Use()
        {
            bool was = Opened;
            _chest.Open();
            Show(Opened);
            if (!was && Opened && _region != null) _region.ChestOpened(Id);
        }

        void Show(bool open)
        {
            var tex = Resources.Load<Texture2D>(Art + (open ? "Chest_Open" : "Chest_Closed"));
            if (tex == null) return;
            _sr.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0f), 16f, 0, SpriteMeshType.FullRect);
        }

        void Update()
        {
            if (_hero == null)
            {
                var go = GameObject.FindGameObjectWithTag("Player");
                if (go == null) return;
                _hero = go.transform;
            }
            bool near = Vector2.Distance(_hero.position, transform.position) <= Range;
            if (near && !_near && !Opened) WorldNavigator.Instance?.Flash(Hint());
            _near = near;
            if (near && !Opened) TapTarget.OfferUse("@IC_Door");
            if (near && UsePressed()) Use();
        }

        static string Hint()
        {
            string key = UiKit.IsMobile ? "" : WorldSave.InteractBinding.ToUpperInvariant() + ": ";
            if (Loc.Current == Lang.EN) return key + "OPEN CHEST";
            return key + (Loc.ViAccents ? "MỞ RƯƠNG" : Loc.Plain("MỞ RƯƠNG"));
        }

        static bool UsePressed()
        {
            if (MobileTouch.On && MobileTouch.ConsumeInteract()) return true;
            var kb = PlayerChat.Typing ? null : Keyboard.current;
            if (kb == null) return false;
            if (kb.spaceKey.wasPressedThisFrame) return true;
            string key = WorldSave.InteractBinding;
            if (key == "f") return kb.fKey.wasPressedThisFrame;
            if (key == "g") return kb.gKey.wasPressedThisFrame;
            return kb.eKey.wasPressedThisFrame;
        }
    }
}
