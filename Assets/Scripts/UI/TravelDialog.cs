using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>NPC Map's travel dialog: the NPC's line on top, one big button per outdoor map below.
    /// Travel is free and lands at the map's gate. A locked map keeps the dialog open and the NPC says why.</summary>
    public class TravelDialog : MonoBehaviour
    {
        public static readonly (string id, string label)[] Places =
        {
            ("Camp", "GOBLIN CAMP"), ("Tropical", "TROPICAL"), ("Frozen", "FROZEN"),
            ("Volcanic", "VOLCANIC"), ("Aquatic", "AQUATIC"), ("Sky", "SKY"),
        };

        public const string Greeting = "CỔNG DỊCH CHUYỂN ĐÃ SẴN SÀNG. CẬU MUỐN ĐI ĐÂU?";
        const string CampLock = "HÃY MỞ GOBLIN CAMP TRƯỚC.";

        static TravelDialog _one;
        Text _line;
        Image _face;
        readonly List<Button> _buttons = new List<Button>();

        public static bool IsOpen => _one != null && _one.gameObject.activeSelf;
        public static string Line => _one != null && _one._line != null ? _one._line.text : "";
        public static int ButtonCount => _one != null ? _one._buttons.Count : 0;

        static string ZoneOf(string id) => "zone_field_" + id.ToLowerInvariant();

        static string RegionOf(string id) => WorldFoundation.FindField(ZoneOf(id)).regionId;

        public static bool Locked(int i)
        {
            if (i < 0 || i >= Places.Length) return true;
            string id = Places[i].id;
            if (id == "Camp") return WorldMapPanel.RegionLocked(1);
            return !WorldFoundation.FieldUnlocked(RegionOf(id));
        }

        static string LockLine(int i) => Places[i].id == "Camp" ? CampLock : ExploreRegion.LockText(RegionOf(Places[i].id)).ToUpperInvariant();

        /// <summary>Sends the hero to a map's gate without the dialog (for later travel items). False when locked.</summary>
        public static bool GoTo(string id)
        {
            int i = System.Array.FindIndex(Places, p => p.id == id);
            var nav = WorldNavigator.Instance;
            if (i < 0 || nav == null || Locked(i)) return false;
            if (id == "Camp") nav.EnterOutdoorCamp();
            else nav.ShowField(ZoneOf(id));
            return true;
        }

        public static bool Go(int i)
        {
            if (i < 0 || i >= Places.Length) return false;
            if (Locked(i))
            {
                if (_one != null && _one._line != null) _one._line.text = LockLine(i);
                return false;
            }
            Close();
            return GoTo(Places[i].id);
        }

        public static void Open()
        {
            if (_one == null)
            {
                var canvas = UiKit.Canvas("TravelDialog", 470);
                _one = canvas.gameObject.AddComponent<TravelDialog>();
                _one.Build(canvas.transform);
            }
            _one.gameObject.SetActive(true);
            _one.Refresh();
        }

        public static void Close()
        {
            if (_one != null) _one.gameObject.SetActive(false);
        }

        void Build(Transform parent)
        {
            var dim = UiKit.Rect(parent, "Dim");
            dim.anchorMin = Vector2.zero;
            dim.anchorMax = Vector2.one;
            dim.offsetMin = dim.offsetMax = Vector2.zero;
            var dimImg = dim.gameObject.AddComponent<Image>();
            dimImg.color = new Color(0f, 0f, 0f, 0.35f);
            dim.gameObject.AddComponent<Button>().onClick.AddListener(Close);

            var panel = UiKit.Panel(parent, "Panel", "UI_Panel_Main", true);
            UiKit.Place(panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 24f), new Vector2(420f, 150f));

            var faceBox = UiKit.Panel(panel.transform, "FaceBox", "UI_Panel_Inset");
            UiKit.Place(faceBox, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12f, -12f), new Vector2(40f, 40f));
            _face = UiKit.Rect(faceBox.transform, "Face").gameObject.AddComponent<Image>();
            _face.preserveAspect = true;
            _face.raycastTarget = false;
            UiKit.Fill(_face, 3f);

            var name = UiKit.Label(panel.transform, "Name", "MAP", 8, new Color32(0xF2, 0xD8, 0x4A, 0xFF), TextAnchor.MiddleLeft);
            UiKit.Place(name, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, -12f), new Vector2(340f, 10f));
            _line = UiKit.Label(panel.transform, "Line", Greeting, 8, new Color32(0xF4, 0xF4, 0xF0, 0xFF), TextAnchor.UpperLeft);
            UiKit.Place(_line, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, -26f), new Vector2(340f, 26f));

            _buttons.Clear();
            for (int i = 0; i < Places.Length; i++)
            {
                int idx = i;
                var btn = UiKit.Button(panel.transform, "Go_" + Places[i].id, "Positive", Places[i].label, new Vector2(122f, 26f), () => Go(idx));
                UiKit.Place(btn, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f + (i % 3) * 130f, -60f - (i / 3) * 32f), new Vector2(122f, 26f));
                var lockIcon = UiKit.Icon(btn.transform, "UI_Icon_Lock", new Vector2(0f, 0.5f), new Vector2(12f, 0f), 12f);
                lockIcon.name = "Lock";
                _buttons.Add(btn);
            }
            var close = UiKit.Button(panel.transform, "Close", "Secondary", "ĐÓNG", new Vector2(70f, 16f), Close);
            UiKit.Place(close, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-12f, 8f), new Vector2(70f, 16f));
            _buttons.Add(close);
        }

        void Refresh()
        {
            _line.text = Greeting;
            var npc = GameObject.Find("npc_map");
            var sr = npc != null ? npc.GetComponent<SpriteRenderer>() : null;
            _face.sprite = sr != null ? sr.sprite : null;
            _face.enabled = _face.sprite != null;
            for (int i = 0; i < Places.Length; i++)
            {
                bool locked = Locked(i);
                var img = (Image)_buttons[i].targetGraphic;
                var sprite = UiKit.Get(locked ? "UI_Button_Secondary_Normal" : "UI_Button_Positive_Normal");
                if (sprite != null) img.sprite = sprite;
                img.color = locked ? new Color(0.6f, 0.6f, 0.6f, 1f) : Color.white;
                var label = _buttons[i].GetComponentInChildren<Text>();
                var lockIcon = _buttons[i].transform.Find("Lock");
                if (lockIcon != null) lockIcon.gameObject.SetActive(locked);
                if (label != null) label.color = locked ? new Color32(0x8A, 0x90, 0x9C, 0xFF) : new Color32(0xF4, 0xF4, 0xF0, 0xFF);
            }
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame) Close();
        }
    }
}
