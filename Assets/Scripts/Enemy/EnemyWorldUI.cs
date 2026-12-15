using UnityEngine;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>
    /// Always-on enemy name and level on the shared WorldLabelsCanvas.
    /// The HP bar appears only after this mob actually loses HP, then hides again.
    /// Labels stay visible while the mob is alive and on-camera; nearby labels
    /// nudge apart instead of being culled.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class EnemyWorldUI : MonoBehaviour
    {
        [SerializeField] Vector3 worldOffset = new Vector3(0f, 0.95f, 0f);
        [SerializeField] float barWidth = 56f;
        [SerializeField] float barHeight = 6f;
        [SerializeField] float maxNudge = 52f;
        [SerializeField] float showHpAfterHitSeconds = 3f;

        Health _health;
        EnemyController _enemy;
        BossWarlordController _boss;
        bool _alwaysHp;
        bool _screenBoss;
        bool AlwaysHp => !_screenBoss && (_boss != null || _alwaysHp);
        RectTransform _root;
        Text _label;
        Image _barBg;
        Image _barFill;
        Image[] _statusIcons;
        Vector2 _layoutNudge;
        Vector2 _nudgeTarget;
        Vector2 _hudShift;
        float _desiredY;
        float _hpVisibleUntil = -1f;
        static Sprite _white;
        static Transform _hero;
        static readonly System.Collections.Generic.List<EnemyWorldUI> Active = new();
        static readonly System.Collections.Generic.List<Rect> HudRects = new();
        static readonly Vector3[] HudCorners = new Vector3[4];
        static readonly string[] HudNames =
        {
            "WaveLabel", "LevelLabel", "Objective", "PauseBtn", "HeroHpFrame", "SkillBar", "AttackButton", "ComboText",
            // Kit plates behind the wave / objective texts (bigger than the texts themselves).
            "WavePlate", "ObjectivePlate"
        };
        static RectTransform[] _hudWidgets;
        static int _layoutFrame = -1;
        static int _hudFrame = -1;
        static Camera _cam;
        const float NudgeSmooth = 14f;
        const float MaxHudShift = 140f;
        const float HudGap = 6f;

        public int HudOverlapPixels { get; private set; }
        public static int HudOverlapCount { get; private set; }
        public static int UnresolvedHudPixels { get; private set; }

        public static string SampleHudOverlap()
        {
            return "on=" + ActiveOnScreenCount + " pairs=" + HudOverlapCount + " px=" + UnresolvedHudPixels;
        }

        public string LabelText
        {
            get
            {
                if (_boss != null) return _boss.DisplayName;
                if (_enemy != null && !string.IsNullOrEmpty(_enemy.DisplayName))
                    return _enemy.DisplayName;
                return name;
            }
        }

        public Vector2 ScreenAnchor { get; private set; }

        /// <summary>TapTarget picked this monster: its HP bar stays up as the selection mark (no arrow).</summary>
        public bool Marked;

        /// <summary>World HP bar visibility: screen bosses use the top HUD bar; bosses always; others when marked or just hit.</summary>
        public static bool HpBarShown(bool screenBoss, bool always, bool marked, bool recentHit)
            => !screenBoss && (always || marked || recentHit);

        public bool IsOnScreen { get; private set; }
        public RectTransform Root => _root;
        public Vector2 LayoutNudge => _layoutNudge;

        /// <summary>R3D: count on-screen label pairs still overlapping after layout (Name+HP box ≈ 86×34).</summary>
        public static int CountOverlappingPairs(float minX = 104f, float minY = 36f)
        {
            int overlaps = 0;
            for (int i = 0; i < Active.Count; i++)
            {
                var a = Active[i];
                if (a == null || !a.IsOnScreen || a._root == null) continue;
                Vector2 pa = a.ScreenAnchor + a._layoutNudge;
                for (int j = i + 1; j < Active.Count; j++)
                {
                    var b = Active[j];
                    if (b == null || !b.IsOnScreen || b._root == null) continue;
                    Vector2 pb = b.ScreenAnchor + b._layoutNudge;
                    if (Mathf.Abs(pb.x - pa.x) < minX && Mathf.Abs(pb.y - pa.y) < minY)
                        overlaps++;
                }
            }
            return overlaps;
        }

        public static int ActiveOnScreenCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < Active.Count; i++)
                    if (Active[i] != null && Active[i].IsOnScreen) n++;
                return n;
            }
        }

        void Awake()
        {
            _health = GetComponent<Health>();
            _enemy = GetComponent<EnemyController>();
            _boss = GetComponent<BossWarlordController>();
            _alwaysHp = GetComponent<R2CBossMark>() != null;
            WorldLabelsCanvas.Ensure();
            Build();
            _health.Changed += OnChanged;
            _health.Damaged += OnDamaged;
            _health.Died += OnDied;
            Refresh();
            SetLabelText(LabelText);
            ResetHpReveal();
        }

        void Start()
        {
            _screenBoss = GetComponent<CyclopsSlam>() != null;
            if (_screenBoss)
            {
                _alwaysHp = false;
                SetHpBarVisible(false);
                if (_label != null)
                    _label.gameObject.SetActive(false);
                if (_root != null)
                    _root.gameObject.SetActive(false);
                BossHudUI.Ensure().Bind(_health, LabelText);
                return;
            }
            if (GetComponent<R2CBossMark>() != null || _boss != null)
            {
                _alwaysHp = true;
                SetHpBarVisible(true);
            }
        }

        void OnDestroy()
        {
            if (_health != null)
            {
                _health.Changed -= OnChanged;
                _health.Damaged -= OnDamaged;
                _health.Died -= OnDied;
            }
            DestroyRoot();
        }

        void OnEnable()
        {
            _visTop = float.NaN; // re-measure: a reused body may wear another sheet
            if (!Active.Contains(this))
                Active.Add(this);
            // Pool reuse must not keep the previous mob's reveal timer.
            if (_barBg != null)
                ResetHpReveal();
        }

        void OnDisable()
        {
            Active.Remove(this);
            if (_root != null)
                _root.gameObject.SetActive(false);
        }

        void LateUpdate()
        {
            if (_screenBoss)
            {
                if (_root != null && _root.gameObject.activeSelf)
                    _root.gameObject.SetActive(false);
                return;
            }
            if (_root == null || WorldLabelsCanvas.Instance == null || _health == null || _health.IsDead)
                return;
            if (!DungeonFenceMaze.Lit(transform.position))
            {
                if (_root.gameObject.activeSelf)
                    _root.gameObject.SetActive(false);
                return;
            }

            if (_layoutFrame != Time.frameCount)
            {
                _layoutFrame = Time.frameCount;
                ResolveHero();
                LayoutBatch();
            }

            if (_label != null && _label.text != LabelText)
                SetLabelText(LabelText);

            TickHpBar();

            if (!IsOnScreen)
            {
                if (_root.gameObject.activeSelf)
                    _root.gameObject.SetActive(false);
                return;
            }

            if (!_root.gameObject.activeSelf)
                _root.gameObject.SetActive(true);

            // Smooth toward layout target so labels don't jitter when mobs pack/unpack.
            float t = 1f - Mathf.Exp(-NudgeSmooth * Time.unscaledDeltaTime);
            _layoutNudge = Vector2.Lerp(_layoutNudge, _nudgeTarget, t);
            bool portrait = Screen.height > Screen.width;
            Vector2 screen = ScreenAnchor + (portrait ? Vector2.zero : _layoutNudge);
            screen = NudgeOffHero(screen);
            screen = ClampLabel(screen);
            Vector2 clear = PushOutOfHud(screen);
            _hudShift = Vector2.Lerp(_hudShift, clear - screen, t);
            Vector2 placed = screen + _hudShift;
            if (portrait)
                placed.y += _layoutNudge.y;
            placed.x = Mathf.Round(placed.x / 4f) * 4f;
            placed.y = Mathf.Round(placed.y / 4f) * 4f;
            _root.position = placed;
            HudOverlapPixels = MeasureHudOverlap(LabelStackRect(placed));
            if (HudOverlapPixels > 0)
                HudOverlapCount++;
            UnresolvedHudPixels += HudOverlapPixels;
            ApplyAlpha(1f);
            RefreshStatus();
        }

        static void ResolveHero()
        {
            if (_hero == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    _hero = player.transform;
            }
            _cam = Camera.main;
        }

        static void LayoutBatch()
        {
            HudOverlapCount = 0;
            UnresolvedHudPixels = 0;
            for (int i = 0; i < Active.Count; i++)
            {
                var ui = Active[i];
                if (ui == null) continue;
                ui._nudgeTarget = Vector2.zero;
                ui.HudOverlapPixels = 0;
                ui.RefreshAnchor();
            }

            // Stable order: stack by world Y so labels don't swap lanes every frame.
            Active.Sort(static (a, b) =>
            {
                if (a == null && b == null) return 0;
                if (a == null) return 1;
                if (b == null) return -1;
                int byY = a.transform.position.y.CompareTo(b.transform.position.y);
                return byY != 0 ? byY : a.GetInstanceID().CompareTo(b.GetInstanceID());
            });

            bool sandbox = ReferenceSandboxController.IsActive;
            // R3D: keep-out sized to "Goblin Lv.3" + HP bar footprint (~110×40 screen px at 576×1024).
            float minX = sandbox ? 118f : 104f;
            float minY = sandbox ? 42f : 36f;

            // Resolve overlaps into _nudgeTarget (then smooth toward it in LateUpdate).
            for (int pass = 0; pass < 5; pass++)
            {
                for (int i = 0; i < Active.Count; i++)
                {
                    var a = Active[i];
                    if (a == null || !a.IsOnScreen) continue;
                    Vector2 pa = a.ScreenAnchor + a._nudgeTarget;
                    for (int j = i + 1; j < Active.Count; j++)
                    {
                        var b = Active[j];
                        if (b == null || !b.IsOnScreen) continue;
                        Vector2 pb = b.ScreenAnchor + b._nudgeTarget;
                        float dx = pb.x - pa.x;
                        float dy = pb.y - pa.y;
                        if (Mathf.Abs(dx) >= minX || Mathf.Abs(dy) >= minY)
                            continue;

                        // Prefer vertical separation by world-Y order (i above j on screen → push apart).
                        float pushY = (minY - Mathf.Abs(dy)) * 0.55f + 3f;
                        a._nudgeTarget.y -= pushY * 0.5f;
                        b._nudgeTarget.y += pushY * 0.5f;

                        if (Mathf.Abs(dx) < minX * 0.6f)
                        {
                            float pushX = (minX * 0.6f - Mathf.Abs(dx)) * 0.5f;
                            float dirX = a.transform.position.x <= b.transform.position.x ? -1f : 1f;
                            a._nudgeTarget.x += pushX * dirX * 0.5f;
                            b._nudgeTarget.x -= pushX * dirX * 0.5f;
                        }
                    }
                }
            }

            float step = 20f;
            int lane = 0;
            float clusterY = -99999f;
            for (int i = 0; i < Active.Count; i++)
            {
                var ui = Active[i];
                if (ui == null) continue;
                if (!ui.IsOnScreen)
                {
                    ui._nudgeTarget = Vector2.zero;
                    continue;
                }
                if (Mathf.Abs(ui.ScreenAnchor.y - clusterY) > 64f)
                {
                    lane = 0;
                    clusterY = ui.ScreenAnchor.y;
                }
                float y = Mathf.Clamp(-lane * step, -ui.maxNudge, ui.maxNudge);
                ui._nudgeTarget = new Vector2(0f, y);
                lane++;
            }
        }

        /// <summary>Gap (world units) between a monster's visible head and its name block's centre.</summary>
        public const float LabelPad = 0.32f;

        /// <summary>Name block height above the feet: just over the visible head, never below the old floor.</summary>
        public static float LabelHeight(float visibleTop, float scaleY) => Mathf.Max(0.75f, visibleTop * scaleY + LabelPad);

        static readonly System.Collections.Generic.Dictionary<int, float> VisibleTops = new();

        /// <summary>
        /// Height (units, from the sprite pivot) of the highest non-clear pixel row. Monster frames carry
        /// empty rows above the head, so the frame top floats the name. Works on non-readable sheets via a GPU copy.
        /// Returns -1 when nothing can be read.
        /// </summary>
        public static float VisibleTop(Sprite s)
        {
            if (s == null || s.texture == null) return -1f;
            int id = s.GetInstanceID();
            if (VisibleTops.TryGetValue(id, out float cached)) return cached;
            float top = -1f;
            var tex = s.texture;
            var prev = RenderTexture.active;
            RenderTexture rt = null;
            Texture2D read = null;
            try // any failure (tight atlas, oversized sheet) caches -1: the old frame-height formula takes over
            {
                Rect r = s.textureRect;
                int w = Mathf.Max(1, Mathf.RoundToInt(r.width)), h = Mathf.Max(1, Mathf.RoundToInt(r.height));
                rt = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
                Graphics.Blit(tex, rt);
                RenderTexture.active = rt;
                read = new Texture2D(w, h, TextureFormat.RGBA32, false);
                read.ReadPixels(new Rect(r.x, r.y, w, h), 0, 0);
                read.Apply(false);
                var px = read.GetPixels32();
                for (int y = h - 1; y >= 0 && top < 0f; y--)
                    for (int x = 0; x < w; x++)
                        if (px[y * w + x].a > 25) { top = (y + 1 - s.pivot.y) / s.pixelsPerUnit; break; }
            }
            catch (System.Exception) { top = -1f; }
            finally
            {
                RenderTexture.active = prev;
                if (rt != null) RenderTexture.ReleaseTemporary(rt);
                if (read != null) { if (Application.isPlaying) Object.Destroy(read); else Object.DestroyImmediate(read); }
            }
            VisibleTops[id] = top;
            return top;
        }

        float _visTop = float.NaN;

        void RefreshAnchor()
        {
            float heightBoost = 0.95f;
            var sr = GetComponentInChildren<SpriteRenderer>();
            if (_screenBoss && sr != null && sr.sprite != null)
                heightBoost = (sr.bounds.max.y - transform.position.y) + 0.55f;
            else if (sr != null && sr.sprite != null)
            {
                if (float.IsNaN(_visTop)) _visTop = VisibleTop(sr.sprite);
                heightBoost = _visTop > 0f
                    ? LabelHeight(_visTop, sr.transform.lossyScale.y) + (sr.transform.position.y - transform.position.y)
                    : Mathf.Max(0.75f, sr.bounds.size.y * 0.55f + 0.35f);
            }
            if (_boss != null)
                heightBoost += 0.35f;

            Vector3 world = transform.position + new Vector3(worldOffset.x, heightBoost, 0f);
            Vector2 screen = WorldLabelsCanvas.WorldToSnappedScreen(world);
            ScreenAnchor = screen;
            _desiredY = screen.y;

            if (_cam == null)
            {
                IsOnScreen = false;
                return;
            }
            Vector3 vp = _cam.WorldToViewportPoint(transform.position);
            IsOnScreen = vp.z > 0f && vp.x > -0.05f && vp.x < 1.05f && vp.y > -0.08f && vp.y < 1.08f;
        }

        static Vector2 NudgeOffHero(Vector2 screen)
        {
            if (_hero == null || WorldLabelsCanvas.Instance == null)
                return screen;

            Vector2 hero = WorldLabelsCanvas.WorldToSnappedScreen(_hero.position + new Vector3(0f, 0.45f, 0f));
            if (hero.x < -100f)
                return screen;
            if (Mathf.Abs(screen.x - hero.x) < 64f && Mathf.Abs(screen.y - hero.y) < 40f)
            {
                screen.x += screen.x >= hero.x ? 40f : -40f;
                screen.y = Mathf.Max(screen.y, hero.y + 34f);
            }
            return screen;
        }

        float GlyphWidth()
        {
            if (_label == null) return barWidth;
            int chars = string.IsNullOrEmpty(_label.text) ? 8 : _label.text.Length;
            float fromChars = chars * Mathf.Max(8f, _label.fontSize);
            return Mathf.Max(barWidth, _label.preferredWidth, fromChars);
        }

        float LabelScale()
        {
            var canvas = WorldLabelsCanvas.Instance != null ? WorldLabelsCanvas.Instance.Canvas : null;
            return canvas != null ? Mathf.Max(0.01f, canvas.scaleFactor) : 1f;
        }

        Rect LabelStackRect(Vector2 rootCenter)
        {
            float scale = LabelScale();
            float nameH = 16f * scale;
            if (_label != null)
                nameH = Mathf.Max(nameH, _label.preferredHeight * scale, _label.fontSize * scale);
            float nameW = GlyphWidth() * scale;
            float rootTop = rootCenter.y + 17f * scale;
            bool icon = false;
            if (_statusIcons != null)
            {
                for (int i = 0; i < _statusIcons.Length; i++)
                    icon |= _statusIcons[i] != null && _statusIcons[i].enabled;
            }
            float yMax = icon ? rootTop + 50f * scale : rootTop;
            float yMin = rootTop - nameH;
            if (_barBg != null && _barBg.gameObject.activeSelf)
                yMin = Mathf.Min(yMin, rootCenter.y - 17f * scale);
            float half = nameW * 0.5f + 2f;
            return Rect.MinMaxRect(rootCenter.x - half, yMin, rootCenter.x + half, yMax);
        }

        void CollectHudRects()
        {
            if (_hudFrame == Time.frameCount) return;
            _hudFrame = Time.frameCount;
            EnsureHudWidgets();
            HudRects.Clear();
            if (_hudWidgets == null) return;
            for (int i = 0; i < _hudWidgets.Length; i++)
            {
                var rt = _hudWidgets[i];
                if (rt == null || !rt.gameObject.activeInHierarchy) continue;
                if (rt.name == "ComboText")
                {
                    var text = rt.GetComponent<Text>();
                    if (text == null || string.IsNullOrEmpty(text.text)) continue;
                }
                HudRects.Add(WidgetRect(rt, 0f));
            }
        }

        static void EnsureHudWidgets()
        {
            if (_hudWidgets != null)
            {
                bool intact = true;
                for (int i = 0; i < _hudWidgets.Length; i++)
                {
                    if (_hudWidgets[i] == null)
                    {
                        intact = false;
                        break;
                    }
                }
                if (intact) return;
            }

            _hudWidgets = new RectTransform[HudNames.Length];
            var all = Object.FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                for (int n = 0; n < HudNames.Length; n++)
                {
                    if (_hudWidgets[n] == null && all[i].name == HudNames[n])
                        _hudWidgets[n] = all[i];
                }
            }
        }

        static Rect WidgetRect(RectTransform rt, float pad)
        {
            rt.GetWorldCorners(HudCorners);
            float x0 = HudCorners[0].x, y0 = HudCorners[0].y, x1 = x0, y1 = y0;
            for (int i = 1; i < 4; i++)
            {
                x0 = Mathf.Min(x0, HudCorners[i].x);
                y0 = Mathf.Min(y0, HudCorners[i].y);
                x1 = Mathf.Max(x1, HudCorners[i].x);
                y1 = Mathf.Max(y1, HudCorners[i].y);
            }
            return Rect.MinMaxRect(x0 - pad, y0 - pad, x1 + pad, y1 + pad);
        }

        int MeasureHudOverlap(Rect mine)
        {
            CollectHudRects();
            int px = 0;
            for (int i = 0; i < HudRects.Count; i++)
            {
                Rect h = HudRects[i];
                float w = Mathf.Min(mine.xMax, h.xMax) - Mathf.Max(mine.xMin, h.xMin);
                float height = Mathf.Min(mine.yMax, h.yMax) - Mathf.Max(mine.yMin, h.yMin);
                if (w > 0.5f && height > 0.5f)
                    px += Mathf.CeilToInt(w * height);
            }
            return px;
        }

        Vector2 PushOutOfHud(Vector2 screen)
        {
            CollectHudRects();
            Vector2 shift = Vector2.zero;
            for (int pass = 0; pass < 6; pass++)
            {
                Rect mine = LabelStackRect(screen + shift);
                Vector2 step = Vector2.zero;
                for (int i = 0; i < HudRects.Count; i++)
                {
                    Rect hud = HudRects[i];
                    float w = Mathf.Min(mine.xMax, hud.xMax) - Mathf.Max(mine.xMin, hud.xMin);
                    float h = Mathf.Min(mine.yMax, hud.yMax) - Mathf.Max(mine.yMin, hud.yMin);
                    if (w <= 0.5f || h <= 0.5f) continue;
                    hud.xMin -= HudGap;
                    hud.yMin -= HudGap;
                    hud.xMax += HudGap;
                    hud.yMax += HudGap;
                    step += ExitHud(mine, hud);
                    mine = LabelStackRect(screen + shift + step);
                }
                if (step.sqrMagnitude < 0.25f) break;
                shift += step;
            }

            if (shift.magnitude > MaxHudShift)
                shift = shift.normalized * MaxHudShift;
            return ClampLabel(screen + shift);
        }

        Vector2 ExitHud(Rect mine, Rect hud)
        {
            bool topBand = hud.center.y > Screen.height * 0.55f;
            bool bottomBand = hud.center.y < Screen.height * 0.28f;
            if (topBand)
                return new Vector2(0f, hud.yMin - mine.yMax);
            if (bottomBand)
                return new Vector2(0f, hud.yMax - mine.yMin);
            float left = hud.xMin - mine.xMax;
            float right = hud.xMax - mine.xMin;
            float down = hud.yMin - mine.yMax;
            float up = hud.yMax - mine.yMin;
            float vertical = Mathf.Abs(down) <= Mathf.Abs(up) ? down : up;
            float side = Mathf.Abs(left) <= Mathf.Abs(right) ? left : right;
            return Mathf.Abs(side) < Mathf.Abs(vertical) ? new Vector2(side, 0f) : new Vector2(0f, vertical);
        }

        Vector2 ClampLabel(Vector2 screen)
        {
            Rect safe = Screen.safeArea;
            float scale = LabelScale();

            float textW = GlyphWidth();
            float halfW = (textW * 0.5f + 2f) * scale;
            float maxHalf = Mathf.Max(32f, (safe.width - 16f) * 0.5f);
            if (halfW > maxHalf) halfW = maxHalf;
            float nameH = _label != null ? Mathf.Max(16f, _label.preferredHeight) : 16f;
            bool icon = false;
            if (_statusIcons != null)
            {
                for (int i = 0; i < _statusIcons.Length; i++)
                    icon |= _statusIcons[i] != null && _statusIcons[i].enabled;
            }
            float above = (17f + nameH) * scale;
            if (icon)
                above = Mathf.Max(above, (17f + 48f) * scale);
            float below = 19f * scale;
            float margin = 4f;

            float minX = safe.xMin + halfW + margin;
            float maxX = safe.xMax - halfW - margin;
            float minY = safe.yMin + below + margin;
            float maxY = safe.yMax - above - margin;
            if (minX > maxX)
                minX = maxX = (safe.xMin + safe.xMax) * 0.5f;
            if (minY > maxY)
                minY = maxY = (safe.yMin + safe.yMax) * 0.5f;

            screen.x = Mathf.Clamp(screen.x, minX, maxX);
            screen.y = Mathf.Clamp(screen.y, minY, maxY);
            screen.x = Mathf.Round(screen.x / 4f) * 4f;
            screen.y = Mathf.Round(screen.y / 4f) * 4f;
            screen.x = Mathf.Clamp(screen.x, minX, maxX);
            screen.y = Mathf.Clamp(screen.y, minY, maxY);
            return screen;
        }

        void ApplyAlpha(float a)
        {
            if (_label != null)
            {
                var c = _label.color;
                c.a = Mathf.Clamp01(a);
                _label.color = c;
            }
            if (_barBg != null)
            {
                var c = _barBg.color;
                c.a = 0.92f * a;
                _barBg.color = c;
            }
            if (_barFill != null)
            {
                var c = _barFill.color;
                c.a = a;
                _barFill.color = c;
            }
        }

        void Build()
        {
            EnsureWhite();
            var canvas = WorldLabelsCanvas.Instance;
            var go = new GameObject("EnemyLabel");
            go.transform.SetParent(canvas.Root, false);
            _root = go.AddComponent<RectTransform>();
            _root.sizeDelta = new Vector2(140f, 34f);

            var labelGo = new GameObject("Name");
            labelGo.transform.SetParent(_root, false);
            var labelRt = labelGo.AddComponent<RectTransform>();
            labelRt.anchorMin = labelRt.anchorMax = new Vector2(0.5f, 1f);
            labelRt.pivot = new Vector2(0.5f, 1f);
            labelRt.anchoredPosition = Vector2.zero;
            labelRt.sizeDelta = new Vector2(220f, 20f);
            _label = labelGo.AddComponent<Text>();
            _label.font = canvas.PixelFont;
            _label.fontSize = UiKit.Fs(16);
            canvas.PixelFont.RequestCharactersInTexture(
                "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789. ",
                16, FontStyle.Normal);
            _label.alignment = TextAnchor.MiddleCenter;
            _label.color = Color.white;
            _label.horizontalOverflow = HorizontalWrapMode.Overflow;
            _label.verticalOverflow = VerticalWrapMode.Overflow;
            _label.raycastTarget = false;
            WorldLabelsCanvas.ApplyPixelOutline(_label, Color.black);
            // Enemy name in the current language ("Goblin Archer Lv.3" -> "Goblin Cung Thủ Lv.3").
            LocText.Attach(_label);
            _statusIcons = new Image[4];
            for (int i = 0; i < _statusIcons.Length; i++)
                _statusIcons[i] = MakeStatusIcon("Status_" + i, 0f);

            var bgGo = new GameObject("HpBg");
            bgGo.transform.SetParent(_root, false);
            var bgRt = bgGo.AddComponent<RectTransform>();
            bgRt.anchorMin = bgRt.anchorMax = new Vector2(0.5f, 0f);
            bgRt.pivot = new Vector2(0.5f, 0f);
            bgRt.anchoredPosition = new Vector2(0f, 2f);
            bgRt.sizeDelta = new Vector2(barWidth, barHeight);
            _barBg = bgGo.AddComponent<Image>();
            _barBg.sprite = _white;
            _barBg.color = new Color(0.05f, 0.05f, 0.05f, 0.92f);
            _barBg.raycastTarget = false;

            var fillGo = new GameObject("HpFill");
            fillGo.transform.SetParent(bgGo.transform, false);
            var fillRt = fillGo.AddComponent<RectTransform>();
            fillRt.anchorMin = new Vector2(0f, 0f);
            fillRt.anchorMax = new Vector2(0f, 1f);
            fillRt.pivot = new Vector2(0f, 0.5f);
            fillRt.anchoredPosition = Vector2.zero;
            fillRt.sizeDelta = new Vector2(barWidth, 0f);
            _barFill = fillGo.AddComponent<Image>();
            _barFill.sprite = _white;
            _barFill.color = new Color(0.9f, 0.15f, 0.15f, 1f);
            _barFill.raycastTarget = false;
        }

        Image MakeStatusIcon(string iconName, float x)
        {
            var go = new GameObject(iconName);
            go.transform.SetParent(_root, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(x, 2f);
            rt.sizeDelta = new Vector2(48f, 48f);
            var img = go.AddComponent<Image>();
            img.raycastTarget = false;
            img.preserveAspect = true;
            img.enabled = false;
            return img;
        }

        void RefreshStatus()
        {
            if (_statusIcons == null) return;
            var icons = ClassUiIcons.Active;
            var shown = new Sprite[4];
            int n = 0;
            if (icons != null)
            {
                // Control effects first, then bleed.
                if (StatusStun.IsStunned(this) && icons.stun != null) shown[n++] = icons.stun;
                if (StatusTaunt.ForcedTarget(this) != null && icons.taunt != null && n < shown.Length) shown[n++] = icons.taunt;
                if (StatusSlow.Multiplier(this) < 0.99f && icons.slow != null && n < shown.Length) shown[n++] = icons.slow;
                if (StatusBleed.IsBleeding(this) && icons.bleed != null && n < shown.Length) shown[n++] = icons.bleed;
            }
            const float size = 48f;
            const float gap = 2f;
            float total = n > 0 ? n * size + (n - 1) * gap : 0f;
            float start = -total * 0.5f + size * 0.5f;
            for (int i = 0; i < _statusIcons.Length; i++)
            {
                var img = _statusIcons[i];
                if (img == null) continue;
                bool on = i < n;
                img.sprite = on ? shown[i] : null;
                img.enabled = on;
                img.rectTransform.anchoredPosition = new Vector2(start + i * (size + gap), 2f);
                img.rectTransform.sizeDelta = new Vector2(size, size);
            }
        }

        void SetLabelText(string text)
        {
            if (_label != null)
            {
                _label.text = text ?? "";
                bool elite = _label.text.IndexOf("Elite", System.StringComparison.OrdinalIgnoreCase) >= 0;
                _label.color = elite ? new Color(0xE0 / 255f, 0x48 / 255f, 0x48 / 255f, 1f) : Color.white;
            }
        }

        void OnChanged(Health h)
        {
            Refresh();
            // Configure / ReviveFull refill HP without a damage event. Do not treat that as a hit.
            if (AlwaysHp || h == null || h.CurrentHp < h.MaxHp)
                return;
            _hpVisibleUntil = -1f;
            SetHpBarVisible(false);
        }

        void OnDamaged(Health _, int applied, Vector2 __)
        {
            if (applied <= 0)
                return;
            Refresh();
            if (AlwaysHp)
                return;
            _hpVisibleUntil = Time.time + Mathf.Max(0f, showHpAfterHitSeconds);
            SetHpBarVisible(true);
        }

        void ResetHpReveal()
        {
            _hpVisibleUntil = -1f;
            SetHpBarVisible(AlwaysHp);
        }

        void TickHpBar()
        {
            if (AlwaysHp)
            {
                SetHpBarVisible(true);
                return;
            }
            SetHpBarVisible(HpBarShown(_screenBoss, false, Marked, _hpVisibleUntil > Time.time));
        }

        void SetHpBarVisible(bool visible)
        {
            if (_screenBoss)
                visible = false;
            else if (AlwaysHp)
                visible = true;
            if (_barBg == null || _barBg.gameObject.activeSelf == visible)
                return;
            _barBg.gameObject.SetActive(visible);
        }

        void OnDied(Health _)
        {
            _hpVisibleUntil = -1f;
            DestroyRoot();
        }

        void DestroyRoot()
        {
            if (_root != null)
            {
                Destroy(_root.gameObject);
                _root = null;
            }
        }

        void Refresh()
        {
            float n = _health != null ? _health.Normalized : 0f;
            if (_barFill != null)
            {
                var rt = _barFill.rectTransform;
                rt.sizeDelta = new Vector2(barWidth * n, 0f);
            }
            if (AlwaysHp && _barFill != null)
                _barFill.color = new Color(0.95f, 0.35f, 0.12f, 1f);
        }

        static void EnsureWhite()
        {
            if (_white != null) return;
            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            tex.SetPixel(0, 0, Color.white);
            tex.Apply(false, true);
            _white = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }
    }
}
