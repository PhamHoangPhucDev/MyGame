using UnityEngine;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>One short line near the top-middle of the screen for 2 s (unscaled), with an optional icon.
    /// A new message replaces the one showing. Used by teleport scroll drops and refusals (Việc 3).</summary>
    public class HudToast : MonoBehaviour
    {
        public const float Seconds = 2f;
        static HudToast _inst;
        static int _shown;
        Text _text;
        Image _icon;
        RectTransform _box;
        float _until;

        /// <summary>How many toasts were shown since start (for tests).</summary>
        public static int ShownCount => _shown;
        public static string LastText { get; private set; } = "";
        public static bool Visible => _inst != null && _inst._box.gameObject.activeSelf;

        public static void Show(string text, Sprite icon = null)
        {
            if (_inst == null) Build();
            _shown++;
            LastText = text;
            _inst._text.text = text;
            _inst._icon.sprite = icon;
            _inst._icon.enabled = icon != null;
            float w = Mathf.Max(80f, text.Length * 6f + (icon != null ? 28f : 16f));
            _inst._box.sizeDelta = new Vector2(w, 20f);
            _inst._text.rectTransform.offsetMin = new Vector2(icon != null ? 22f : 6f, 0f);
            _inst._box.gameObject.SetActive(true);
            _inst._until = Time.unscaledTime + Seconds;
        }

        static void Build()
        {
            var canvas = UiKit.Canvas("ToastCanvas", 480);
            DontDestroyOnLoad(canvas.gameObject);
            _inst = canvas.gameObject.AddComponent<HudToast>();
            var box = UiKit.Panel(canvas.transform, "Toast", "UI_Panel_Inset");
            box.raycastTarget = false;
            UiKit.Place(box, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -88f), new Vector2(120f, 20f));
            _inst._box = box.rectTransform;
            _inst._icon = UiKit.Rect(box.transform, "Icon").gameObject.AddComponent<Image>();
            _inst._icon.raycastTarget = false;
            UiKit.Place(_inst._icon, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(4f, 0f), new Vector2(14f, 14f));
            _inst._text = UiKit.Label(box.transform, "Text", "", 8, new Color32(0xF4, 0xF4, 0xF0, 0xFF), TextAnchor.MiddleCenter);
            _inst._text.raycastTarget = false;
            UiKit.Fill(_inst._text);
            box.gameObject.SetActive(false);
        }

        void Update()
        {
            if (_box.gameObject.activeSelf && Time.unscaledTime >= _until) _box.gameObject.SetActive(false);
        }
    }
}
