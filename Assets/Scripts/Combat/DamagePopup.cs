using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>
    /// Pooled Overlay damage numbers. Rises and fades without Instantiate/Destroy per hit.
    /// The lane is chosen once, from the glyph bounds, so a crowd does not cover names.
    /// </summary>
    public class DamagePopup : MonoBehaviour
    {
        [SerializeField] float lifetime = 0.72f;
        [SerializeField] float riseSpeed = 24f;

        Text _text;
        RectTransform _rt;
        float _age;
        Color _color;
        Vector3 _worldPos;
        Vector2 _nudge;
        Vector2 _halfScreen;
        bool _active;

        static readonly Stack<DamagePopup> Pool = new();
        static readonly List<DamagePopup> Live = new();
        static readonly List<Rect> NameRects = new();
        static readonly List<Rect> BlockRects = new();
        static readonly List<Rect> PopupRects = new();
        static readonly List<Rect> HudRects = new();
        static readonly Vector2[] Cand = new Vector2[48];
        static readonly Vector3[] Corners = new Vector3[4];
        static Transform _poolRoot;
        static int _stagger;

        public static int SpawnedCount { get; private set; }

        public static DamagePopup Spawn(Vector3 worldPos, int damage, Color color)
        {
            var canvas = WorldLabelsCanvas.Ensure();
            if (canvas == null || canvas.Root == null)
                throw new System.InvalidOperationException("WorldLabelsCanvas has no root for DamagePopup.");
            SpawnedCount++;
            var popup = GetFromPool(canvas);
            popup.Activate(canvas, worldPos, damage, color);
            return popup;
        }

        /// <summary>
        /// Screen-space overlap of the live numbers against mob names, HP bars, status icons, and the HUD bands.
        /// </summary>
        public static string SampleOverlap()
        {
            CollectBlocks(null);
            int pops = 0, namePairs = 0, blockPairs = 0, outside = 0, hud = 0;
            for (int i = 0; i < Live.Count; i++)
            {
                var p = Live[i];
                if (p == null || !p._active) continue;
                pops++;
                Rect r = p.CurrentRect();
                if (r.xMin < -0.5f || r.yMin < -0.5f || r.xMax > Screen.width + 0.5f || r.yMax > Screen.height + 0.5f)
                    outside++;
                if (OverlapArea(r, HudRects) > 0f) hud++;
                namePairs += HitCount(r, NameRects);
                blockPairs += HitCount(r, BlockRects);
            }
            return "pops=" + pops
                + " labels=" + NameRects.Count
                + " namePairs=" + namePairs
                + " blockPairs=" + blockPairs
                + " outside=" + outside
                + " hud=" + hud;
        }

        static DamagePopup GetFromPool(WorldLabelsCanvas canvas)
        {
            while (Pool.Count > 0)
            {
                var p = Pool.Pop();
                if (p != null) return p;
            }

            EnsurePoolRoot();
            var go = new GameObject("DamagePopup");
            go.transform.SetParent(canvas.Root, false);
            var popup = go.AddComponent<DamagePopup>();
            popup.Build(canvas);
            return popup;
        }

        static void EnsurePoolRoot()
        {
            if (_poolRoot != null) return;
            var go = new GameObject("DamagePopupPool");
            Object.DontDestroyOnLoad(go);
            _poolRoot = go.transform;
        }

        void Build(WorldLabelsCanvas canvas)
        {
            _rt = gameObject.GetComponent<RectTransform>();
            if (_rt == null) _rt = gameObject.AddComponent<RectTransform>();
            _rt.sizeDelta = new Vector2(48f, 48f);
            _rt.pivot = new Vector2(0.5f, 0.5f);

            _text = gameObject.GetComponent<Text>();
            if (_text == null) _text = gameObject.AddComponent<Text>();
            _text.font = canvas != null ? canvas.PixelFont : null;
            _text.fontSize = UiKit.Fs(42);
            _text.alignment = TextAnchor.MiddleCenter;
            _text.horizontalOverflow = HorizontalWrapMode.Overflow;
            _text.verticalOverflow = VerticalWrapMode.Overflow;
            _text.raycastTarget = false;
            WorldLabelsCanvas.ApplyPixelOutline(_text, Color.black);
            var outline = _text.GetComponent<Outline>();
            if (outline != null) outline.effectDistance = new Vector2(2f, -2f);
        }

        void Activate(WorldLabelsCanvas canvas, Vector3 worldPos, int damage, Color color)
        {
            if (_text == null) Build(canvas);
            _worldPos = worldPos;
            _age = 0f;
            _color = color;
            _color.a = 1f;
            _text.text = damage.ToString();
            _text.color = _color;
            _text.fontSize = UiKit.Fs(damage >= 30 ? 54 : 42);
            _active = true;
            gameObject.SetActive(true);
            transform.SetParent(canvas.Root, false);
            _rt.localScale = Vector3.one;
            FitGlyph();
            Live.Remove(this);
            _nudge = ChooseNudge();
            Live.Add(this);
            UpdateScreenPos();
        }

        void FitGlyph()
        {
            float w = _text.preferredWidth;
            float h = _text.preferredHeight;
            if (w < 1f) w = Mathf.Max(1, _text.text.Length) * _text.fontSize * 0.62f;
            if (h < 1f) h = _text.fontSize;
            _rt.sizeDelta = new Vector2(w + 8f, h + 6f);
            float scale = _rt.lossyScale.x;
            if (scale < 0.01f) scale = Screen.height / 1080f;
            _halfScreen = new Vector2(_rt.sizeDelta.x * scale * 0.5f, _rt.sizeDelta.y * scale * 0.5f);
        }

        Vector2 ChooseNudge()
        {
            Vector2 anchor = WorldLabelsCanvas.WorldToSnappedScreen(_worldPos);
            if (anchor.x < -1000f)
                anchor = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            CollectBlocks(this);

            float hx = _halfScreen.x;
            float hy = _halfScreen.y;
            int count = FillCandidates(anchor, hx, hy);

            int lane = _stagger++ % Mathf.Max(1, count);
            Vector2 best = anchor + Cand[0];
            long bestScore = long.MaxValue;
            float bestDist = float.MaxValue;
            var pad = _halfScreen * 0.18f + new Vector2(4f, 4f);
            for (int i = 0; i < count; i++)
            {
                Vector2 center = anchor + Cand[(i + lane) % count];
                ClampCenter(ref center);
                Rect rect = RectFromCenter(center, _halfScreen + pad);
                float nameArea = OverlapArea(rect, NameRects);
                bool below = center.y < anchor.y - 8f;
                long band = nameArea > 0.5f ? 3L : (below ? 2L : 0L);
                long score = band * 1000000000L
                    + (long)nameArea * 1000L
                    + (long)OverlapArea(rect, BlockRects)
                    + (long)OverlapArea(rect, HudRects)
                    + (long)OverlapArea(rect, PopupRects);
                float dist = (center - anchor).sqrMagnitude;
                if (score < bestScore || (score == bestScore && dist < bestDist))
                {
                    bestScore = score;
                    bestDist = dist;
                    best = center;
                }
            }
            return best - anchor;
        }

        /// <summary>
        /// Fixed rings, plus at most 16 spots parked just outside a nearby name's measured edges.
        /// No per-spawn list. The spots are offsets from the hit, not a constant screen shove.
        /// </summary>
        static int FillCandidates(Vector2 anchor, float hx, float hy)
        {
            int n = 0;
            for (int step = 0; step < 4; step++)
            {
                float y = hy + 22f + step * (hy * 2f + 8f);
                n = AddCand(n, new Vector2(0f, y));
                n = AddCand(n, new Vector2(-(hx + 10f), y));
                n = AddCand(n, new Vector2(hx + 10f, y));
            }
            n = AddCand(n, new Vector2(-(hx + 16f), 0f));
            n = AddCand(n, new Vector2(hx + 16f, 0f));
            n = AddCand(n, new Vector2(-(hx * 2f + 14f), hy));
            n = AddCand(n, new Vector2(hx * 2f + 14f, hy));
            n = AddCand(n, new Vector2(0f, -(hy + 20f)));
            n = AddCand(n, new Vector2(-(hx + 10f), -(hy + 12f)));
            n = AddCand(n, new Vector2(hx + 10f, -(hy + 12f)));

            int extras = 0;
            for (int i = 0; i < NameRects.Count && extras < 16; i++)
            {
                Rect name = NameRects[i];
                if (Mathf.Abs(name.center.x - anchor.x) > 220f || Mathf.Abs(name.center.y - anchor.y) > 180f)
                    continue;
                n = AddCand(n, new Vector2(name.center.x - anchor.x, name.yMax + hy + 8f - anchor.y));
                n = AddCand(n, new Vector2(name.xMin - hx - 8f - anchor.x, name.center.y - anchor.y));
                n = AddCand(n, new Vector2(name.xMax + hx + 8f - anchor.x, name.center.y - anchor.y));
                extras += 3;
            }
            return Mathf.Max(1, n);
        }

        static int AddCand(int n, Vector2 offset)
        {
            if (n < Cand.Length) Cand[n++] = offset;
            return n;
        }

        void Update()
        {
            if (!_active) return;
            // Rise in world space so it tracks correctly, timed with scaled delta (pauses in hitstop).
            _age += Time.deltaTime;
            _worldPos += Vector3.up * (riseSpeed / 64f * Time.deltaTime);
            UpdateScreenPos();
            float punch = _age < 0.1f ? Mathf.Lerp(1.18f, 1f, _age / 0.1f) : 1f;
            _rt.localScale = new Vector3(punch, punch, 1f);

            if (_age > 0.46f)
            {
                float a = 1f - Mathf.InverseLerp(0.46f, lifetime, _age);
                _color.a = a;
                _text.color = _color;
            }

            if (_age >= lifetime)
                Release();
        }

        void UpdateScreenPos()
        {
            Vector2 screen = WorldLabelsCanvas.WorldToSnappedScreen(_worldPos);
            if (screen.x < -1000f)
                screen = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            screen += _nudge;
            ClampCenter(ref screen);
            _rt.position = screen;
        }

        void ClampCenter(ref Vector2 center)
        {
            float top = TopReserve();
            float bot = BottomReserve();
            float minX = _halfScreen.x + 4f;
            float maxX = Screen.width - _halfScreen.x - 4f;
            float minY = bot + _halfScreen.y;
            float maxY = Screen.height - top - _halfScreen.y;
            center.x = maxX < minX ? Screen.width * 0.5f : Mathf.Clamp(center.x, minX, maxX);
            center.y = maxY < minY ? (bot + Screen.height - top) * 0.5f : Mathf.Clamp(center.y, minY, maxY);
        }

        Rect CurrentRect()
        {
            float scale = _rt != null ? Mathf.Max(1f, _rt.localScale.x) : 1f;
            return RectFromCenter(_rt.position, _halfScreen * scale);
        }

        static float TopReserve() => 180f * Screen.height / 1080f;

        static float BottomReserve() => 140f * Screen.height / 1080f;

        static Rect RectFromCenter(Vector2 center, Vector2 half)
        {
            return Rect.MinMaxRect(center.x - half.x, center.y - half.y, center.x + half.x, center.y + half.y);
        }

        static void CollectBlocks(DamagePopup self)
        {
            NameRects.Clear();
            BlockRects.Clear();
            PopupRects.Clear();
            HudRects.Clear();
            float top = TopReserve();
            float bot = BottomReserve();
            HudRects.Add(new Rect(0f, Screen.height - top, Screen.width, top));
            HudRects.Add(new Rect(0f, 0f, Screen.width, bot));

            var labels = Object.FindObjectsByType<EnemyWorldUI>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            for (int i = 0; i < labels.Length; i++)
            {
                var root = labels[i].Root;
                if (root == null || !root.gameObject.activeInHierarchy) continue;
                var nameTr = root.Find("Name");
                var nameText = nameTr != null ? nameTr.GetComponent<Text>() : null;
                if (nameText != null)
                {
                    Rect name = GlyphRect(nameText);
                    NameRects.Add(name);
                    BlockRects.Add(name);
                }
                var hp = root.Find("HpBg") as RectTransform;
                if (hp != null && hp.gameObject.activeInHierarchy)
                    BlockRects.Add(CornerRect(hp, 2f));
                for (int c = 0; c < root.childCount; c++)
                {
                    var child = root.GetChild(c);
                    if (!child.name.StartsWith("Status_")) continue;
                    var image = child.GetComponent<Image>();
                    if (image == null || !image.enabled) continue;
                    BlockRects.Add(CornerRect(image.rectTransform, 1f));
                }
            }

            for (int i = Live.Count - 1; i >= 0; i--)
            {
                var p = Live[i];
                if (p == null)
                {
                    Live.RemoveAt(i);
                    continue;
                }
                if (p == self || !p._active) continue;
                PopupRects.Add(p.CurrentRect());
            }
        }

        static Rect GlyphRect(Text text)
        {
            Rect rect = CornerRect(text.rectTransform, 4f);
            float scale = text.rectTransform.lossyScale.x;
            float pref = text.preferredWidth * scale;
            if (pref > rect.width)
            {
                float mid = rect.center.x;
                float half = pref * 0.5f + 4f;
                rect.xMin = mid - half;
                rect.xMax = mid + half;
            }
            float minH = text.fontSize * Mathf.Max(0.01f, scale) + 8f;
            if (rect.height < minH)
                rect.yMin = rect.yMax - minH;
            return rect;
        }

        static Rect CornerRect(RectTransform rt, float pad)
        {
            rt.GetWorldCorners(Corners);
            float x0 = Corners[0].x, y0 = Corners[0].y, x1 = Corners[0].x, y1 = Corners[0].y;
            for (int i = 1; i < 4; i++)
            {
                x0 = Mathf.Min(x0, Corners[i].x);
                y0 = Mathf.Min(y0, Corners[i].y);
                x1 = Mathf.Max(x1, Corners[i].x);
                y1 = Mathf.Max(y1, Corners[i].y);
            }
            return Rect.MinMaxRect(x0 - pad, y0 - pad, x1 + pad, y1 + pad);
        }

        static float OverlapArea(Rect rect, List<Rect> blocks)
        {
            float area = 0f;
            for (int i = 0; i < blocks.Count; i++)
            {
                Rect b = blocks[i];
                float w = Mathf.Min(rect.xMax, b.xMax) - Mathf.Max(rect.xMin, b.xMin);
                float h = Mathf.Min(rect.yMax, b.yMax) - Mathf.Max(rect.yMin, b.yMin);
                if (w > 0f && h > 0f) area += w * h;
            }
            return area;
        }

        static int HitCount(Rect rect, List<Rect> blocks)
        {
            int n = 0;
            for (int i = 0; i < blocks.Count; i++)
                if (rect.Overlaps(blocks[i])) n++;
            return n;
        }

        void Release()
        {
            _active = false;
            Live.Remove(this);
            if (_rt != null) _rt.localScale = Vector3.one;
            gameObject.SetActive(false);
            if (_poolRoot != null)
                transform.SetParent(_poolRoot, false);
            Pool.Push(this);
        }
    }
}
