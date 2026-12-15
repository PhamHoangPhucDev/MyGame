using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>Up to four pet buff icons under the hero, beside the existing status row.</summary>
    public static class PetBuffSlots
    {
        struct Slot
        {
            public GameObject root;
            public Image frame, icon, shade, paw;
            public Text time;
        }

        static Slot[] _slots;
        static RectTransform _cast;
        static Text _castText;
        static float _castT = -1f;
        static bool _heard;

        public static void Tick(RectTransform parent)
        {
            if (parent == null) return;
            Ensure(parent);
            Hear();
            var hero = GameObject.FindGameObjectWithTag("Player");
            PetBuffs buffs = hero != null ? hero.GetComponent<PetBuffs>() : null;
            IReadOnlyList<(string id, float left, float total, int rarity)> running = buffs != null ? buffs.Running : null;
            int shown = 0;
            if (running != null)
            {
                for (int i = 0; i < running.Count && shown < _slots.Length; i++)
                {
                    if (UiKit.Get("UI_PetBuff_" + running[i].id) == null && running[i].id != "dog_charge") continue;
                    Draw(_slots[shown], running[i]);
                    shown++;
                }
            }
            for (int i = shown; i < _slots.Length; i++) _slots[i].root.SetActive(false);
            if (_castT >= 0f)
            {
                _castT += Time.deltaTime;
                float u = Mathf.Clamp01(_castT / 1.2f);
                var pet = Object.FindFirstObjectByType<PetCompanion>();
                var cam = Camera.main;
                if (pet != null && cam != null)
                {
                    Vector3 sp = cam.WorldToScreenPoint(pet.transform.position + Vector3.up * (Pets.NameLift(pet.transform.localScale.y) + 0.45f));
                    if (sp.z > 0f)
                    {
                        sp.y += 6f * u;
                        _cast.position = sp;
                    }
                }
                var c = _castText.color;
                c.a = 1f - u;
                _castText.color = c;
                _cast.gameObject.SetActive(u < 1f);
                if (u >= 1f) _castT = -1f;
            }
        }

        static void Hear()
        {
            if (_heard) return;
            _heard = true;
            PetSkillCaster.Cast += OnCast;
        }

        static void OnCast(PetSkillDef d)
        {
            if (_cast == null) return;
            _castText.text = PetSkills.DisplayName(d.id);
            int i = Pets.IndexOf(Pets.ActiveId);
            _castText.color = Pets.TierColor(i >= 0 ? Pets.RarityAt(i) : 0);
            _castT = 0f;
            _cast.gameObject.SetActive(true);
        }

        static void Draw(Slot s, (string id, float left, float total, int rarity) row)
        {
            s.root.SetActive(true);
            string tier = row.rarity >= 5 ? "Supreme" : row.rarity >= 4 ? "Mythic" : row.rarity >= 3 ? "Legendary" : "Epic";
            var frame = UiKit.Get("UI_PetBuff_Frame_" + tier);
            if (frame != null) s.frame.sprite = frame;
            var icon = UiKit.Get("UI_PetBuff_" + row.id);
            s.icon.enabled = icon != null;
            if (icon != null) s.icon.sprite = icon;
            s.shade.fillAmount = row.total > 0f ? Mathf.Clamp01(row.left / row.total) : 0f;
            s.time.text = Mathf.CeilToInt(row.left).ToString();
            bool blink = row.left <= 3f && Mathf.Repeat(Time.unscaledTime * 2f, 1f) > 0.5f;
            s.root.SetActive(!blink || true);
            var c = s.icon.color;
            c.a = blink ? 0.35f : 1f;
            s.icon.color = c;
        }

        static void Ensure(RectTransform parent)
        {
            if (_slots != null && _slots[0].root != null && _slots[0].root.transform.parent == parent && _cast != null) return;
            if (_slots != null)
            {
                for (int i = 0; i < _slots.Length; i++)
                    if (_slots[i].root != null) Object.Destroy(_slots[i].root);
            }
            if (_cast != null) Object.Destroy(_cast.gameObject);
            _cast = null;
            _castText = null;
            _castT = -1f;
            _slots = new Slot[4];
            for (int i = 0; i < 4; i++)
            {
                var root = new GameObject("PetBuff_" + i, typeof(RectTransform));
                root.transform.SetParent(parent, false);
                var rt = (RectTransform)root.transform;
                UiKit.Place(rt, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(6f + i * 18f, -66f), new Vector2(16f, 16f));
            var frame = Make(root.transform, "Frame");
            var icon = Make(root.transform, "Icon");
            var shade = Make(root.transform, "Shade");
                shade.color = new Color(0f, 0f, 0f, 0.55f);
                shade.type = Image.Type.Filled;
                shade.fillMethod = Image.FillMethod.Radial360;
                shade.fillOrigin = (int)Image.Origin360.Top;
                shade.fillClockwise = false;
                var paw = Make(root.transform, "Paw");
                var pawSprite = UiKit.Get("UI_PetBuff_Paw");
                if (pawSprite != null) paw.sprite = pawSprite;
                UiKit.Place(paw.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), Vector2.zero, new Vector2(5f, 5f));
                var textGo = new GameObject("Time", typeof(RectTransform));
                textGo.transform.SetParent(root.transform, false);
                var time = textGo.AddComponent<Text>();
                time.font = UiKit.Font;
                time.fontSize = 8;
                time.alignment = TextAnchor.LowerRight;
                time.color = Color.white;
                time.raycastTarget = false;
                UiKit.Place(time.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(16f, 8f));
                root.SetActive(false);
                _slots[i] = new Slot { root = root, frame = frame, icon = icon, shade = shade, paw = paw, time = time };
            }
            var castGo = new GameObject("PetCast", typeof(RectTransform));
            castGo.transform.SetParent(parent, false);
            _cast = (RectTransform)castGo.transform;
            _castText = castGo.AddComponent<Text>();
            _castText.font = UiKit.Font;
            _castText.fontSize = UiKit.Fs(16);
            _castText.alignment = TextAnchor.MiddleCenter;
            _castText.horizontalOverflow = HorizontalWrapMode.Overflow;
            _castText.raycastTarget = false;
            WorldLabelsCanvas.ApplyPixelOutline(_castText, new Color(14f / 255f, 15f / 255f, 18f / 255f));
            LocText.Attach(_castText);
            UiKit.Place(_cast, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(220f, 24f));
            castGo.SetActive(false);
        }

        static Image Make(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return img;
        }
    }
}
