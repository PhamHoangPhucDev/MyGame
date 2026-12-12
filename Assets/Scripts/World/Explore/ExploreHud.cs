using UnityEngine;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>"BÍ MẬT x/10" plate at the top of the screen while an exploration map is open.</summary>
    public class ExploreHud : MonoBehaviour
    {
        static ExploreHud _one;
        GameObject _plate;
        Text _label;
        ExploreRegion _bound;

        public static void Ensure()
        {
            if (_one != null) return;
            var canvas = UiKit.Canvas("ExploreHud", 205);
            _one = canvas.gameObject.AddComponent<ExploreHud>();
            var plate = UiKit.Panel(canvas.transform, "Secrets", "UI_Panel_HUD");
            UiKit.Place(plate, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(150f, 18f));
            _one._plate = plate.gameObject;
            _one._label = UiKit.Label(plate.transform, "Text", "", 8, Pal.TextW, TextAnchor.MiddleCenter);
            _one._label.horizontalOverflow = HorizontalWrapMode.Overflow;
            var rt = _one._label.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            _one._plate.SetActive(false);
        }

        void Update()
        {
            var live = ExploreRegion.Live;
            if (live != _bound)
            {
                if (_bound != null) _bound.Changed -= Refresh;
                _bound = live;
                if (_bound != null) _bound.Changed += Refresh;
                Refresh();
            }
        }

        void Refresh()
        {
            bool on = _bound != null && _bound.Total > 0;
            if (_plate.activeSelf != on) _plate.SetActive(on);
            if (on) _label.text = ExploreRegion.CounterText(_bound.Found, _bound.Total);
        }
    }
}
