using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>Kim cương shop (Việc 3), opened from the gem plate on the HUD. Tab VẬT PHẨM sells the teleport scroll pack
    /// (x10 for 3), the forever VIP scroll (799) and the dungeon ticket (5, Việc 4). Tab NẠP lists 60 / 300 / 980 packs behind a grey "SẮP CÓ" that never adds gems.
    /// All buying goes through ScrollRules; this panel only shows state.</summary>
    public class GemShopPanel : MonoBehaviour
    {
        public const string Title = "CỬA HÀNG KIM CƯƠNG";
        public static readonly int[] TopUpPacks = { 60, 300, 980 };

        static readonly Color32 White = new Color32(0xF4, 0xF4, 0xF0, 0xFF);
        static readonly Color32 Gold = new Color32(0xF2, 0xD8, 0x4A, 0xFF);
        static readonly Color32 Grey = new Color32(0x8A, 0x90, 0x9C, 0xFF);
        static readonly Color32 Red = new Color32(0xE0, 0x48, 0x48, 0xFF);
        static readonly Color32 Teal = new Color32(0x8A, 0xF0, 0xF0, 0xFF);

        static GemShopPanel _one;
        RectTransform _panel, _body, _tabs;
        Text _gems;
        int _tab;

        public static bool IsOpen => _one != null && _one.gameObject.activeSelf;
        public static int Tab => _one != null ? _one._tab : 0;

        public static void Open()
        {
            if (ReviveDialog.IsOpen) return;
            if (_one == null)
            {
                var canvas = UiKit.Canvas("GemShop", 475);
                _one = canvas.gameObject.AddComponent<GemShopPanel>();
                _one.Build(canvas.transform);
            }
            _one.gameObject.SetActive(true);
            _one._tab = 0;
            _one.Refresh();
        }

        public static void Close()
        {
            if (_one != null) _one.gameObject.SetActive(false);
        }

        public static void SetTab(int tab)
        {
            if (_one == null) return;
            _one._tab = Mathf.Clamp(tab, 0, 1);
            _one.Refresh();
        }

        void OnEnable() => Gems.Changed += OnGems;
        void OnDisable() => Gems.Changed -= OnGems;
        void OnGems(int _) { if (IsOpen) Refresh(); }

        void Build(Transform parent)
        {
            var dim = UiKit.Rect(parent, "Dim");
            dim.anchorMin = Vector2.zero;
            dim.anchorMax = Vector2.one;
            dim.offsetMin = dim.offsetMax = Vector2.zero;
            dim.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.35f);
            dim.gameObject.AddComponent<Button>().onClick.AddListener(Close);

            var panel = UiKit.Panel(parent, "Panel", "UI_Panel_Main", true);
            UiKit.Place(panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -6f), new Vector2(360f, 256f));
            _panel = panel.rectTransform;
            UiKit.Ribbon(panel.transform, Title);

            var gem = UiKit.Rect(panel.transform, "GemIcon").gameObject.AddComponent<Image>();
            gem.raycastTarget = false;
            gem.sprite = Resources.Load<Sprite>("UI/Gems/UI_Icon_Gem");
            UiKit.Place(gem, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-54f, -14f), new Vector2(12f, 12f));
            _gems = UiKit.Label(panel.transform, "GemCount", "0", 8, Teal, TextAnchor.MiddleRight);
            UiKit.Place(_gems, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-12f, -14f), new Vector2(40f, 12f));

            _tabs = UiKit.Rect(panel.transform, "Tabs");
            UiKit.Place(_tabs, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12f, -12f), new Vector2(200f, 16f));
            _body = UiKit.Rect(panel.transform, "Body");
            UiKit.Place(_body, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12f, -32f), new Vector2(336f, 196f));

            var close = UiKit.Button(panel.transform, "Close", "Secondary", "ĐÓNG", new Vector2(70f, 16f), Close);
            UiKit.Place(close, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-12f, 8f), new Vector2(70f, 16f));
        }

        void Clear(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--) Destroy(t.GetChild(i).gameObject);
            // Destroy is end-of-frame: detach now so name lookups see only the new rows.
            for (int i = t.childCount - 1; i >= 0; i--) t.GetChild(i).SetParent(null, false);
        }

        void Refresh()
        {
            _gems.text = Gems.Count.ToString();
            Clear(_tabs);
            Clear(_body);
            string[] names = { "VẬT PHẨM", "NẠP" };
            float x = 0f;
            for (int i = 0; i < names.Length; i++)
            {
                int k = i;
                var tab = UiKit.Tab(_tabs, names[i], i == _tab, () => SetTab(k));
                float w = Loc.MaxLength(names[i]) * 8f + 14f;
                UiKit.Place(tab, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, 0f), new Vector2(w, 16f));
                x += w + 2f;
            }
            if (_tab == 0) Items();
            else TopUp();
        }

        void Items()
        {
            bool full = ScrollRules.Count + ScrollRules.PackSize > ScrollRules.Cap;
            bool shortPack = Gems.Count < ScrollRules.PackPrice;
            Row(0, "Pack", ScrollRules.Id, "PHÙ DỊCH CHUYỂN", "ĐANG CÓ " + ScrollRules.Count, "BAY TỚI CỔNG MAP HOẶC QUAY LẠI CHỖ CŨ",
                ScrollRules.PackPrice, full ? "ĐÃ ĐẦY" : "MUA x10", !full && !shortPack, !full && shortPack ? "THIẾU KIM CƯƠNG" : "",
                () => { if (ScrollRules.BuyPack()) Refresh(); });
            bool owned = ScrollRules.HasVip;
            bool shortVip = Gems.Count < ScrollRules.VipPrice;
            Row(1, "Vip", ScrollRules.VipId, "PHÙ DỊCH CHUYỂN VIP", owned ? "ĐÃ SỞ HỮU" : "CHƯA CÓ", "BAY KHÔNG GIỚI HẠN, DÙNG MÃI",
                ScrollRules.VipPrice, owned ? "ĐÃ SỞ HỮU" : "MUA", !owned && !shortVip, !owned && shortVip ? "THIẾU KIM CƯƠNG" : "",
                () => { if (ScrollRules.BuyVip()) Refresh(); });
            // Việc 4: dungeon ticket, +1 entry for a dungeon or the training cave.
            bool fullTicket = EntryRules.Tickets >= 99;
            bool shortTicket = Gems.Count < EntryRules.TicketPrice;
            Row(2, "Ticket", EntryRules.TicketId, "VÉ PHÓ BẢN", "ĐANG CÓ " + EntryRules.Tickets, "+1 LƯỢT VÀO PHÓ BẢN HOẶC HANG",
                EntryRules.TicketPrice, fullTicket ? "ĐÃ ĐẦY" : "MUA", !fullTicket && !shortTicket, !fullTicket && shortTicket ? "THIẾU KIM CƯƠNG" : "",
                () => { if (EntryRules.BuyTicket()) Refresh(); });
        }

        void Row(int r, string key, string itemId, string name, string have, string desc, int price, string buyLabel, bool canBuy, string warn, UnityEngine.Events.UnityAction buy)
        {
            var row = UiKit.Panel(_body, "Row_" + key, "UI_Panel_Inset");
            UiKit.Place(row, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -r * 60f), new Vector2(336f, 54f));
            var box = UiKit.Panel(row.transform, "IconBox", "UI_Equip_Slot_Selected");
            UiKit.Place(box, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(8f, 0f), new Vector2(30f, 30f));
            var icon = UiKit.Rect(box.transform, "Icon").gameObject.AddComponent<Image>();
            icon.raycastTarget = false;
            icon.preserveAspect = true;
            icon.sprite = UiKit.Get(UiKit.ItemIcon(itemId));
            UiKit.Place(icon, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(20f, 20f));
            Line(row.transform, "Name_" + key, name, Gold, new Vector2(46f, -6f), 180f);
            Line(row.transform, "Have_" + key, have, White, new Vector2(46f, -20f), 180f);
            Line(row.transform, "Desc_" + key, desc, Grey, new Vector2(46f, -34f), 196f);

            var gem = UiKit.Rect(row.transform, "PriceGem").gameObject.AddComponent<Image>();
            gem.raycastTarget = false;
            gem.sprite = Resources.Load<Sprite>("UI/Gems/UI_Icon_Gem");
            UiKit.Place(gem, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-62f, -6f), new Vector2(10f, 10f));
            var p = UiKit.Label(row.transform, "Price_" + key, price.ToString(), 8, Teal, TextAnchor.MiddleLeft);
            UiKit.Place(p, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-14f, -6f), new Vector2(46f, 10f));

            var btn = UiKit.Button(row.transform, "Buy" + key, "Positive", buyLabel, new Vector2(84f, 18f), buy);
            UiKit.Place(btn, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-8f, -18f), new Vector2(84f, 18f));
            Style(btn, canBuy);
            if (warn.Length > 0)
            {
                var w = UiKit.Label(row.transform, "Warn_" + key, warn, 8, Red, TextAnchor.MiddleRight);
                UiKit.Place(w, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-8f, -40f), new Vector2(120f, 10f));
            }
        }

        void TopUp()
        {
            for (int i = 0; i < TopUpPacks.Length; i++)
            {
                var row = UiKit.Panel(_body, "Pack_" + i, "UI_Panel_Inset");
                UiKit.Place(row, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -i * 40f), new Vector2(336f, 34f));
                var gem = UiKit.Rect(row.transform, "Gem").gameObject.AddComponent<Image>();
                gem.raycastTarget = false;
                gem.sprite = Resources.Load<Sprite>("UI/Gems/UI_Icon_Gem");
                UiKit.Place(gem, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(16f, 16f));
                Line(row.transform, "Amount_" + i, TopUpPacks[i] + " KIM CƯƠNG", Teal, new Vector2(34f, -12f), 160f);
                var btn = UiKit.Button(row.transform, "TopUp_" + i, "Secondary", "SẮP CÓ", new Vector2(84f, 18f), null);
                UiKit.Place(btn, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-8f, 0f), new Vector2(84f, 18f));
                Style(btn, false);
            }
        }

        static void Line(Transform parent, string name, string text, Color color, Vector2 pos, float w)
        {
            var t = UiKit.Label(parent, name, text, 8, color, TextAnchor.MiddleLeft);
            UiKit.Place(t, new Vector2(0f, 1f), new Vector2(0f, 1f), pos, new Vector2(w, 10f));
        }

        static void Style(Button b, bool on)
        {
            b.interactable = on;
            var img = (Image)b.targetGraphic;
            var sprite = UiKit.Get(on ? "UI_Button_Positive_Normal" : "UI_Button_Secondary_Normal");
            if (sprite != null) img.sprite = sprite;
            img.color = on ? Color.white : new Color(0.6f, 0.6f, 0.6f, 1f);
            var label = b.GetComponentInChildren<Text>();
            if (label != null) label.color = on ? (Color)White : (Color)Grey;
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame) Close();
        }
    }
}
