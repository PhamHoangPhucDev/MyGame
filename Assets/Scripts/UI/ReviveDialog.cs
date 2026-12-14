using UnityEngine;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>"BẠN ĐÃ GỤC": when the hero dies on an outdoor map or in a dungeon the fight stands still and the player picks
    /// revive here for kim cương (full HP, 3 s invulnerable) or go home for free. No Esc; after 10 s it goes home by itself.</summary>
    public class ReviveDialog : MonoBehaviour
    {
        static ReviveDialog _one;
        GameObject _root;
        Button _revive;
        Text _reviveLabel, _short, _count;
        float _left, _savedScale = 1f;
        bool _open;

        /// <summary>Deaths here go through the dialog: a live outdoor map or a dungeon run.</summary>
        public static bool Handles => CampMap.IsOn || DungeonRun.Active;
        public static bool IsOpen => _one != null && _one._open;
        public static int Price => ReviveRules.Price(ReviveRules.UsedThisRun);
        public static float SecondsLeft => _one != null && _one._open ? _one._left : 0f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if (_one != null) return;
            var go = new GameObject("ReviveDialog");
            DontDestroyOnLoad(go);
            _one = go.AddComponent<ReviveDialog>();
        }

        static GameObject Hero() => GameObject.FindGameObjectWithTag("Player");

        void Update()
        {
            if (_open)
            {
                _left -= Time.unscaledDeltaTime;
                if (_count != null) _count.text = "TỰ VỀ LÀNG SAU " + Mathf.Max(0, Mathf.CeilToInt(_left)) + "S";
                if (_left <= 0f) GoHome();
                return;
            }
            if (!Handles) return;
            var hero = Hero();
            var hp = hero != null ? hero.GetComponent<Health>() : null;
            if (hp != null && hp.IsDead) Open();
        }

        void Open()
        {
            if (_root == null) Build();
            _open = true;
            _left = ReviveRules.CountdownSeconds;
            _savedScale = Time.timeScale > 0f ? Time.timeScale : 1f;
            Time.timeScale = 0f;
            HitStop.Instance?.SetBlocked(true);
            AutoWalk.Stop();
            _root.SetActive(true);
            Refresh();
        }

        void CloseDialog()
        {
            _open = false;
            if (_root != null) _root.SetActive(false);
            Time.timeScale = _savedScale;
            HitStop.Instance?.SetBlocked(false);
        }

        /// <summary>Pays the price and stands the hero up where they fell. False (dialog stays) when kim cương are short.</summary>
        public static bool ReviveHere()
        {
            if (!IsOpen) return false;
            var hero = Hero();
            var hp = hero != null ? hero.GetComponent<Health>() : null;
            if (hp == null || !Gems.Spend(Price)) { _one.Refresh(); return false; }
            ReviveRules.NoteRevive();
            _one.CloseDialog();
            hp.ReviveFull();
            hp.GrantInvulnerability(ReviveRules.InvulnSeconds);
            return true;
        }

        /// <summary>Free: back to the village beside NPC Map. In a dungeon the run ends as a loss first.</summary>
        public static void GoHome()
        {
            if (!IsOpen) return;
            _one.CloseDialog();
            ReviveRules.ResetRun();
            var hero = Hero();
            var hp = hero != null ? hero.GetComponent<Health>() : null;
            if (hp != null) hp.ReviveFull();
            var nav = WorldNavigator.Instance;
            if (nav == null || hero == null) return;
            if (DungeonRun.Active) nav.ReturnFromDungeon(); // ends the run as a loss: no clear, no stars
            else nav.Show(WorldZone.Hub);
            CampMap.StandBesideNpcMap(hero);
        }

        void Refresh()
        {
            bool afford = Gems.Count >= Price;
            _reviveLabel.text = "HỒI SINH " + Price;
            var img = (Image)_revive.targetGraphic;
            var sprite = UiKit.Get(afford ? "UI_Button_Positive_Normal" : "UI_Button_Secondary_Normal");
            if (sprite != null) img.sprite = sprite;
            img.color = afford ? Color.white : new Color(0.6f, 0.6f, 0.6f, 1f);
            _reviveLabel.color = afford ? new Color32(0xF4, 0xF4, 0xF0, 0xFF) : new Color32(0x8A, 0x90, 0x9C, 0xFF);
            _short.gameObject.SetActive(!afford);
        }

        void Build()
        {
            var canvas = UiKit.Canvas("ReviveCanvas", 490);
            DontDestroyOnLoad(canvas.gameObject);
            _root = canvas.gameObject;
            var dim = UiKit.Rect(canvas.transform, "Dim");
            dim.anchorMin = Vector2.zero;
            dim.anchorMax = Vector2.one;
            dim.offsetMin = dim.offsetMax = Vector2.zero;
            dim.gameObject.AddComponent<Image>().color = new Color(0.12f, 0f, 0f, 0.45f);

            var panel = UiKit.Panel(canvas.transform, "Panel", "UI_Panel_Main", true);
            UiKit.Place(panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300f, 112f));
            UiKit.Ribbon(panel.transform, "BẠN ĐÃ GỤC");
            var line = UiKit.Label(panel.transform, "Line", "HỒI SINH TẠI CHỖ: ĐẦY MÁU, 3 GIÂY BẤT TỬ. HOẶC VỀ LÀNG.", 8, new Color32(0xF4, 0xF4, 0xF0, 0xFF), TextAnchor.MiddleCenter);
            UiKit.Place(line, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -24f), new Vector2(276f, 22f));

            _revive = UiKit.Button(panel.transform, "Revive", "Positive", "HỒI SINH", new Vector2(124f, 26f), () => ReviveHere());
            UiKit.Place(_revive, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-68f, 26f), new Vector2(124f, 26f));
            _reviveLabel = _revive.GetComponentInChildren<Text>();
            var gem = UiKit.Rect(_revive.transform, "Gem").gameObject.AddComponent<Image>();
            gem.raycastTarget = false;
            gem.sprite = Resources.Load<Sprite>("UI/Gems/UI_Icon_Gem");
            UiKit.Place(gem, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-6f, 0f), new Vector2(12f, 12f));
            var home = UiKit.Button(panel.transform, "Home", "Secondary", "VỀ LÀNG", new Vector2(124f, 26f), GoHome);
            UiKit.Place(home, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(68f, 26f), new Vector2(124f, 26f));

            _short = UiKit.Label(panel.transform, "Short", "THIẾU KIM CƯƠNG", 8, new Color32(0xE0, 0x48, 0x48, 0xFF), TextAnchor.MiddleCenter);
            UiKit.Place(_short, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-68f, 54f), new Vector2(124f, 10f));
            _count = UiKit.Label(panel.transform, "Count", "", 8, new Color32(0xC8, 0xC0, 0xA8, 0xFF), TextAnchor.MiddleCenter);
            UiKit.Place(_count, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 8f), new Vector2(200f, 12f));
            _root.SetActive(false);
        }
    }
}
