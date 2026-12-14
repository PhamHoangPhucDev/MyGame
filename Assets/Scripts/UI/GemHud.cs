using UnityEngine;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>Kim cương plate under the gold plate on the world HUD: same 72x16 plate as UiKit.Coins, gem icon, teal digits.</summary>
    public class GemHud : MonoBehaviour
    {
        public static Text Value { get; private set; }

        public static void Build(Transform hud, bool touch)
        {
            var plate = UiKit.Panel(hud, "Gems", "UI_Panel_HUD");
            UiKit.Place(plate, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-112f, touch ? -60f : -52f), new Vector2(72f, 16f));
            var icon = UiKit.Rect(plate.transform, "Icon_Gem").gameObject.AddComponent<Image>();
            icon.raycastTarget = false;
            icon.preserveAspect = true;
            icon.sprite = Resources.Load<Sprite>("UI/Gems/UI_Icon_Gem");
            UiKit.Place(icon, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(9f, 0f), new Vector2(16f, 16f));
            var t = UiKit.Label(plate.transform, "Value", "0", 8, new Color32(0x8A, 0xF0, 0xF0, 0xFF), TextAnchor.MiddleRight);
            UiKit.Fill(t).Both(UiLayout.Spec.Stretch(Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(-9f, 0f), new Vector2(-18f, 0f)));
            Value = t;
            // Gem shop (Việc 3): the whole plate is a button, marked by a small "+" at its right end.
            var plus = UiKit.Label(plate.transform, "Plus", "+", 8, new Color32(0x9C, 0xE0, 0x5A, 0xFF), TextAnchor.MiddleCenter);
            UiKit.Place(plus, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-3f, 0f), new Vector2(8f, 12f));
            plus.raycastTarget = false;
            plate.raycastTarget = true;
            var tap = plate.gameObject.AddComponent<Button>();
            tap.transition = Selectable.Transition.None;
            tap.onClick.AddListener(GemShopPanel.Open);
            plate.gameObject.AddComponent<GemHud>();
            Gems.GrantStarterOnce();
            Refresh(0);
            // Teleport scroll quick button (Việc 3) sits with the bag/map taps, which stay up on outdoor maps.
            var taps = GameObject.Find("WorldHudTaps");
            if (taps != null) ScrollHud.Build(taps.transform, touch);
        }

        void OnEnable() => Gems.Changed += Refresh;
        void OnDisable() => Gems.Changed -= Refresh;

        static void Refresh(int _)
        {
            if (Value != null) Value.text = Gems.Count.ToString();
        }
    }
}
