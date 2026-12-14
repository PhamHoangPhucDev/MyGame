using UnityEngine;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>Teleport scroll quick button on the HUD (Việc 3), left of the bag button on the taps canvas so it also
    /// shows on outdoor maps. Normal scroll icon + count, or the VIP icon + "∞". Hidden with no scroll. Tap = ScrollUse.TryOpen.</summary>
    public class ScrollHud : MonoBehaviour
    {
        const float Tick = 0.25f;
        static ScrollHud _one;
        Button _button;
        Image _icon;
        Text _count;
        float _next;

        public static bool Visible => _one != null && _one._button != null && _one._button.gameObject.activeSelf;
        public static string Label => _one != null ? _one._count.text : "";
        public static string IconName => _one != null && _one._icon.sprite != null ? _one._icon.sprite.name : "";

        public static void Build(Transform taps, bool touch)
        {
            var btn = UiKit.IconButton(taps, "ScrollButton", ScrollRules.Id, () => ScrollUse.TryOpen());
            UiKit.Place(btn, new Vector2(1f, 1f), new Vector2(1f, 1f), touch ? new Vector2(-180f, -8f) : new Vector2(-164f, -8f), touch ? new Vector2(30f, 30f) : new Vector2(22f, 22f));
            // IconButton's own icon looks the sprite up by name; drive ours directly so it can swap to the VIP one.
            foreach (var img in btn.GetComponentsInChildren<Image>(true))
                if (img.gameObject != btn.gameObject) img.gameObject.SetActive(false);
            var icon = UiKit.Rect(btn.transform, "ScrollIcon").gameObject.AddComponent<Image>();
            icon.raycastTarget = false;
            icon.preserveAspect = true;
            UiKit.Place(icon, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, touch ? new Vector2(20f, 20f) : new Vector2(16f, 16f));
            var count = UiKit.Label(btn.transform, "Count", "", 8, new Color32(0xF4, 0xF4, 0xF0, 0xFF), TextAnchor.LowerRight);
            count.raycastTarget = false;
            UiKit.Fill(count, 1f);
            var host = new GameObject("ScrollHudTick");
            host.transform.SetParent(taps, false);
            _one = host.AddComponent<ScrollHud>();
            _one._button = btn;
            _one._icon = icon;
            _one._count = count;
            _one.Refresh();
        }

        void Refresh()
        {
            bool vip = ScrollRules.HasVip;
            int n = ScrollRules.Count;
            bool show = vip || n > 0;
            if (_button.gameObject.activeSelf != show) _button.gameObject.SetActive(show);
            if (!show) return;
            _icon.sprite = UiKit.Get(UiKit.ItemIcon(vip ? ScrollRules.VipId : ScrollRules.Id));
            _count.text = vip ? "∞" : n.ToString();
        }

        void Update()
        {
            if (Time.unscaledTime < _next) return;
            _next = Time.unscaledTime + Tick;
            Refresh();
        }
    }
}
