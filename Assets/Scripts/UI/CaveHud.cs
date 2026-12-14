using UnityEngine;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>Training cave HUD (Việc 4): cave ribbon and the time left under the minimap and the VỀ LÀNG button, styled like the dungeon clock plate.
    /// Its Update drives CaveRun.Tick with game time, so a paused game (timeScale 0) stops the clock.</summary>
    public class CaveHud : MonoBehaviour
    {
        static CaveHud _one;
        Text _time;

        public static bool Visible => _one != null && _one.gameObject.activeSelf;
        public static string TimeText => _one != null ? _one._time.text : "";

        public static void Show()
        {
            if (_one == null)
            {
                var canvas = UiKit.Canvas("CaveHud", 205);
                _one = canvas.gameObject.AddComponent<CaveHud>();
                _one.Build(canvas.transform);
            }
            _one.gameObject.SetActive(true);
            _one.Paint();
        }

        public static void Hide()
        {
            if (_one != null) _one.gameObject.SetActive(false);
        }

        void Build(Transform root)
        {
            var ribbon = UiKit.Panel(root, "CaveRibbon", "UI_Header_Ribbon");
            UiKit.Place(ribbon, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-1f, -172f), new Vector2(92f, 18f));
            var name = UiKit.Label(ribbon.transform, "Name", "HANG LUYỆN CÔNG", 8, new Color32(0x5E, 0xD0, 0xE0, 0xFF), TextAnchor.MiddleCenter);
            UiKit.Place(name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 1f), new Vector2(90f, 14f));
            var plate = UiKit.Panel(root, "CaveClock", "UI_NamePlate");
            UiKit.Place(plate, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-9f, -191f), new Vector2(76f, 15f));
            _time = UiKit.Label(plate.transform, "Time", "30:00", 8, Color.white, TextAnchor.MiddleCenter);
            UiKit.Place(_time, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(70f, 13f));
        }

        void Paint()
        {
            if (_time == null) return;
            _time.text = CaveRun.Clock;
            _time.color = CaveRun.Left <= 60f ? new Color32(0xE0, 0x48, 0x48, 0xFF) : (Color32)Color.white;
        }

        void Update()
        {
            if (!ReviveDialog.IsOpen) CaveRun.Tick(Time.deltaTime);
            if (CaveRun.Active) Paint();
        }
    }
}
