using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>
    /// The face shown on the R button when it stands for "talk to this NPC".
    /// An approved portrait in Resources/UI/Interact/Heads/Head_&lt;DisplayName&gt; wins;
    /// otherwise the top-centre of the NPC's own sprite frame is cropped (no readable texture needed).
    /// </summary>
    public static class NpcHead
    {
        // Tuned on the village 32px NPC sheets: ~10 empty rows above the hair, a 14x12 head-and-shoulders bust.
        const float WidthShare = 0.4375f;
        const float HeightShare = 0.375f;
        const float TopGapShare = 0.3125f;

        static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => _cache.Clear();

        /// <summary>Top-centre part of a sprite frame, in texture pixels.</summary>
        public static Rect HeadRect(Rect sprite)
        {
            float w = Mathf.Round(sprite.width * WidthShare);
            float h = Mathf.Round(sprite.height * HeightShare);
            float gap = Mathf.Round(sprite.height * TopGapShare);
            return new Rect(sprite.x + Mathf.Round((sprite.width - w) * 0.5f), sprite.y + sprite.height - gap - h, w, h);
        }

        /// <summary>Only character sheets get a cropped face; signs and boards keep the talk icon.</summary>
        public static bool IsCharacter(string textureName)
            => !string.IsNullOrEmpty(textureName) && textureName.IndexOf("Npc", System.StringComparison.OrdinalIgnoreCase) >= 0;

        /// <summary>The face for this talk target, or null when it is not a character.</summary>
        public static Sprite For(WorldInteractable t)
        {
            if (t == null) return null;
            string key = string.IsNullOrEmpty(t.DisplayName) ? t.gameObject.name : t.DisplayName;
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;
            var face = Resources.Load<Sprite>("UI/Interact/Heads/Head_" + key) ?? Crop(t);
            if (face != null) _cache[key] = face;
            return face;
        }

        static Sprite Crop(WorldInteractable t)
        {
            foreach (var sr in t.GetComponentsInChildren<SpriteRenderer>())
            {
                var s = sr.sprite;
                if (!sr.enabled || s == null || s.texture == null || !IsCharacter(s.texture.name)) continue;
                var face = Sprite.Create(s.texture, HeadRect(s.rect), new Vector2(0.5f, 0.5f), s.pixelsPerUnit);
                face.name = "Head_" + t.DisplayName;
                return face;
            }
            return null;
        }
    }
}
