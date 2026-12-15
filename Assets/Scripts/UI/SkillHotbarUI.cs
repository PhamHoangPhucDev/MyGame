using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>
    /// Landscape HUD (16:9): HP top-left, combo top-center, skills bottom-center row, R Attack bottom-right.
    /// </summary>
    public class SkillHotbarUI : MonoBehaviour
    {
        [SerializeField] PlayerCombat combat;
        [SerializeField] HitComboCounter combo;

        struct Slot
        {
            public SkillId id;
            public string key;
            public Image frame;
            public Image icon;
            public Image select;
            public Image readyGlow;
            public Image cooldownOverlay;
            public Text cooldownText;
            public Text keyText;
            public Color iconColor;
            public bool isPrimary;
            public RectTransform root;
            public Sprite fallbackIcon;
            public Vector2 fallbackSize;
        }

        Slot[] _slots;
        Text _comboText;
        RectTransform _comboRt;
        float _comboPop;
        float _comboEmphasis;
        Image _hpFill;
        RectTransform _hpFillRt;
        Image _hpTrail;
        RectTransform _hpTrailRt;
        RectTransform _hpRoot;
        Image[] _buffs;
        ClassCombat _classes;
        float _hpWidth = 280f;
        const float HpBarHeight = 12f;
        float _hpShown = 1f;      // red fill, snaps to current HP
        float _hpTrailValue = 1f; // pale bar that drains after a short delay
        float _hpTrailDelay;
        float _hpShake;
        Health _playerHealth;
        bool[] _wasReady;
        float[] _readyFlash;
        float _comboFade;
        const float ReadyFlashTime = 0.22f;
        const float ComboFadeTime = 0.35f;
        RectTransform _attackPunchRt;
        float _attackPunch;
        static Sprite _uiSprite;

        public void Bind(PlayerCombat playerCombat, Health playerHealth, HitComboCounter hitCombo)
        {
            combat = playerCombat;
            _playerHealth = playerHealth;
            combo = hitCombo;
        }

        void Start()
        {
            if (combat == null)
                combat = FindFirstObjectByType<PlayerCombat>();
            if (combo == null)
                combo = FindFirstObjectByType<HitComboCounter>();
            if (_playerHealth == null && combat != null)
                _playerHealth = combat.GetComponent<Health>();

            BuildUi();
            if (combat != null)
            {
                combat.SelectedChanged += OnSelected;
                combat.CooldownsChanged += RefreshCooldowns;
                combat.KitChanged += OnKitChanged;
                OnSelected(combat.SelectedSkill);
            }
            _classes = FindFirstObjectByType<ClassCombat>();
            if (_classes != null)
                _classes.IconClassChanged += ApplyClassIcons;
            ApplyClassIcons();
            RefreshBuffs();
            if (combo != null)
                combo.ComboChanged += OnCombo;
            if (_playerHealth != null)
                _playerHealth.Changed += _ => RefreshHp();

            RefreshCooldowns();
            RefreshHp();
        }

        void OnDestroy()
        {
            if (combat != null)
            {
                combat.SelectedChanged -= OnSelected;
                combat.CooldownsChanged -= RefreshCooldowns;
                combat.KitChanged -= OnKitChanged;
            }
            if (combo != null)
                combo.ComboChanged -= OnCombo;
            if (_classes != null)
                _classes.IconClassChanged -= ApplyClassIcons;
        }

        void Update()
        {
            SyncCombatCanvasVisibility();
            // Joystick only on the portrait (mobile) profile, as AspectProfileService intends.
            bool stick = UiKit.IsMobile && !_controlsHidden;
            if (_stickGo != null && _stickGo.activeSelf != stick) _stickGo.SetActive(stick);
            TickMobileActions();
            TickRButton();
            TickZoneControls();
            RefreshCooldowns();
            TickSlotGlows();
            TickHpBar();
            SnapIcons();
            RefreshHero();
            TickComboFade();
            RefreshBuffs();
            ApplySafeArea();
            if (_attackPunch > 0f && _attackPunchRt != null)
            {
                _attackPunch -= Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(_attackPunch / 0.12f);
                _attackPunchRt.localScale = Vector3.one * (1f - 0.08f * t);
            }
            else if (_attackPunchRt != null)
                _attackPunchRt.localScale = Vector3.one;

            if (_comboRt == null) return;
            if (_comboPop > 0f)
            {
                _comboPop -= Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(_comboPop / 0.14f);
                float punch = 1f + 0.18f * t + (_comboEmphasis * 0.12f * t);
                _comboRt.localScale = new Vector3(punch, punch, 1f);
            }
            else
                _comboRt.localScale = Vector3.one;
        }

        RectTransform _safeRoot;
        GameObject _combatCanvasGo;

        void SyncCombatCanvasVisibility()
        {
            if (_combatCanvasGo == null)
            {
                var t = transform.Find("CombatCanvas");
                if (t != null) _combatCanvasGo = t.gameObject;
            }
            if (_combatCanvasGo == null) return;
            // Sandbox disables LevelFlow but leaves it on MainMenu, which hid the hotbar.
            // The world zones (village, training, farm, boss area) keep LevelFlow on MainMenu but still need the hero HUD.
            bool inWorld = WorldNavigator.Instance != null && WorldNavigator.Instance.Current != WorldZone.None;
            bool show = ReferenceSandboxController.IsActive || inWorld ||
                        LevelFlow.Instance == null ||
                        (LevelFlow.Instance.State != LevelState.MainMenu &&
                         LevelFlow.Instance.State != LevelState.Loading);
            if (_combatCanvasGo.activeSelf != show)
                _combatCanvasGo.SetActive(show);
        }

        void ApplySafeArea()
        {
            if (_safeRoot == null) return;
            Rect safe = Screen.safeArea;
            float w = Mathf.Max(1f, Screen.width);
            float h = Mathf.Max(1f, Screen.height);
            _safeRoot.anchorMin = new Vector2(safe.xMin / w, safe.yMin / h);
            _safeRoot.anchorMax = new Vector2(safe.xMax / w, safe.yMax / h);
            _safeRoot.offsetMin = Vector2.zero;
            _safeRoot.offsetMax = Vector2.zero;
        }

        void BuildUi()
        {
            EnsureSprite();
            EnsureEventSystem();

            // Only clear prior combat HUD — never wipe LevelFlow / other Systems children.
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var child = transform.GetChild(i);
                if (child.name == "CombatCanvas" || child.name.StartsWith("CombatCanvas"))
                    Destroy(child.gameObject);
            }

            var canvasGo = new GameObject("CombatCanvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;
            UiKit.FitScaler(canvasGo);
            canvasGo.AddComponent<GraphicRaycaster>();

            var safeGo = new GameObject("SafeArea");
            safeGo.transform.SetParent(canvasGo.transform, false);
            _safeRoot = safeGo.AddComponent<RectTransform>();
            ApplySafeArea();

            // TOP-LEFT — hero block: portrait, level badge, HP bar, EXP bar.
            BuildHeroBlock();

            _buffs = new Image[8];
            for (int i = 0; i < _buffs.Length; i++)
            {
                var b = CreateImage(_safeRoot, "Buff_" + i, new Vector2(0f, 1f), new Vector2(0f, 1f),
                    Vector2.zero, new Vector2(48f, 48f), Color.white);
                b.preserveAspect = true;
                b.raycastTarget = false;
                b.enabled = false;
                UiKit.Place(b, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(6f + i * 18f, -48f), new Vector2(16f, 16f));
                _buffs[i] = b;
            }

            // TOP-CENTER — combo, under the wave ribbon and objective plate.
            var comboGo = new GameObject("ComboText");
            comboGo.transform.SetParent(_safeRoot, false);
            _comboRt = comboGo.AddComponent<RectTransform>();
            comboGo.AddComponent<UiLayout>()
                .Landscape(UiLayout.Spec.At(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(160f, 18f)))
                .Portrait(UiLayout.Spec.At(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -86f), new Vector2(160f, 18f)));
            _comboText = comboGo.AddComponent<Text>();
            _comboText.font = ResolveUiFont();
            _comboText.fontSize = UiKit.Fs(24);
            _comboText.alignment = TextAnchor.MiddleCenter;
            _comboText.color = Color.white;
            _comboText.horizontalOverflow = HorizontalWrapMode.Overflow;
            _comboText.raycastTarget = false;
            WorldLabelsCanvas.ApplyPixelOutline(_comboText, Color.black);
            LocText.Attach(_comboText);
            var comboOutline = _comboText.GetComponent<Outline>();
            if (comboOutline != null) comboOutline.effectDistance = new Vector2(2f, -2f);
            _comboText.text = "";

            // BOTTOM-LEFT — joystick (AspectProfileService shows it only on the portrait profile).
            var stick = CreateImage(_safeRoot, "JoystickPad", Vector2.zero, Vector2.zero,
                Vector2.zero, new Vector2(140f, 140f), new Color(1f, 1f, 1f, 0.12f));
            stick.raycastTarget = true;
            var stickKnob = CreateImage(stick.transform, "JoystickKnob", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(56f, 56f), new Color(1f, 1f, 1f, 0.45f));
            stickKnob.raycastTarget = false;
            if (UiKit.Put(stick, "UI_Joystick_Base", false)) stick.color = new Color(1f, 1f, 1f, 0.85f);
            if (UiKit.Put(stickKnob, "UI_Joystick_Knob", false)) stickKnob.color = Color.white;
            UiKit.Place(stick, Vector2.zero, Vector2.zero, new Vector2(10f, 10f), new Vector2(48f, 48f))
                .Portrait(UiLayout.Spec.At(Vector2.zero, Vector2.zero, new Vector2(10f, 22f), new Vector2(88f, 88f)));
            UiKit.Place(stickKnob, UiKit.Center, UiKit.Center, Vector2.zero, new Vector2(20f, 20f))
                .Portrait(UiLayout.Spec.At(UiKit.Center, UiKit.Center, Vector2.zero, new Vector2(40f, 40f)));
            // Touch devices use thumb-sized controls in landscape too (PC keeps the compact mouse layout).
            if (Touch)
            {
                stick.GetComponent<UiLayout>().Landscape(UiLayout.Spec.At(Vector2.zero, Vector2.zero, new Vector2(18f, 18f), new Vector2(96f, 96f)));
                stickKnob.GetComponent<UiLayout>().Landscape(UiLayout.Spec.At(UiKit.Center, UiKit.Center, Vector2.zero, new Vector2(38f, 38f)));
            }
            stick.gameObject.AddComponent<TouchMovePad>().Bind(stickKnob.rectTransform);
            _stickGo = stick.gameObject;
            _stickGo.SetActive(UiKit.IsMobile);

            // Skills: landscape = one row at the bottom centre (1..5); portrait = arc around the attack button.
            var bar = new GameObject("SkillBar");
            _skillBar = bar;
            bar.transform.SetParent(_safeRoot, false);
            bar.AddComponent<RectTransform>();
            bar.AddComponent<UiLayout>()
                .Landscape(UiLayout.Spec.At(new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 8f), new Vector2(150f, 28f)))
                .Portrait(UiLayout.Spec.At(new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-6f, 8f), new Vector2(124f, 124f)));
            if (Touch) bar.GetComponent<UiLayout>().Landscape(UiLayout.Spec.At(new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-6f, 8f), new Vector2(124f, 124f)));

            var skillDefs = new (SkillId id, string key, string icon)[]
            {
                (SkillId.FireDash, "1", "flame"),
                (SkillId.MultiSlash, "2", "slash"),
                (SkillId.MawBite, "3", "jaws"),
                (SkillId.Bone, "4", "bone"),
                (SkillId.Mace, "5", "mace"),
            };

            // BOTTOM-RIGHT — large R Attack (hold supported).
            var attackRoot = new GameObject("AttackButton");
            _attackGo = attackRoot;
            attackRoot.transform.SetParent(_safeRoot, false);
            var attackRt = attackRoot.AddComponent<RectTransform>();
            attackRoot.AddComponent<UiLayout>()
                .Landscape(UiLayout.Spec.At(new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-10f, 10f), new Vector2(40f, 40f)))
                .Portrait(UiLayout.Spec.At(new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-14f, 20f), new Vector2(64f, 64f)));
            if (Touch) attackRoot.GetComponent<UiLayout>().Landscape(UiLayout.Spec.At(new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-14f, 20f), new Vector2(64f, 64f)));
            _attackPunchRt = attackRt;

            _slots = new Slot[skillDefs.Length + 1];
            const float slotSize = 68f;
            for (int i = 0; i < skillDefs.Length; i++)
            {
                _slots[i] = BuildSlot(bar.transform, skillDefs[i].id, skillDefs[i].key, UiPixelArt.Icon(skillDefs[i].icon),
                    Vector2.zero, slotSize, false);
                // Arc centre = attack button centre, in SkillBar space (bottom-right anchor).
                float a = (185f - 27f * i) * Mathf.Deg2Rad;
                var arc = new Vector2(-28f + 72f * Mathf.Cos(a), 30f + 72f * Mathf.Sin(a));
                _slots[i].root.gameObject.AddComponent<UiLayout>()
                    .Landscape(UiLayout.Spec.At(UiKit.Center, UiKit.Center, new Vector2(-60f + i * 30f, 0f), new Vector2(26f, 26f)))
                    .Portrait(UiLayout.Spec.At(new Vector2(1f, 0f), UiKit.Center, arc, new Vector2(34f, 34f)));
                if (Touch)
                {
                    // Touch arc: centre = attack centre (-46, 52) from the corner = (-40, 44) in SkillBar space;
                    // r 78, 30 deg steps from 195 to 75 deg keeps 36 px orbs at least 4 px apart.
                    float t = (195f - 30f * i) * Mathf.Deg2Rad;
                    var orbPos = new Vector2(-40f + 78f * Mathf.Cos(t), 44f + 78f * Mathf.Sin(t));
                    var orbSpec = UiLayout.Spec.At(new Vector2(1f, 0f), UiKit.Center, orbPos, new Vector2(36f, 36f));
                    _slots[i].root.GetComponent<UiLayout>().Landscape(orbSpec).Portrait(orbSpec);
                }
            }

            _slots[skillDefs.Length] = BuildSlot(attackRoot.transform, SkillId.Sword, "R", UiPixelArt.Icon("sword"),
                Vector2.zero, 112f, true);
            SetRel(_slots[skillDefs.Length].root, UiKit.Center, Vector2.one);
            WireAttackHold(_slots[skillDefs.Length]);
            BuildMobileActions();
        }

        GameObject _stickGo, _skillBar, _attackGo, _mobile;
        /// <summary>Touch device (or the editor): thumb-sized controls in both orientations.</summary>
        static bool Touch => UiKit.IsMobile;
        static Sprite Orb(string name) => Resources.Load<Sprite>("UI/Interact/" + name);
        Button _buildBtn, _eraseBtn;

        void BuildMobileActions()
        {
            _mobile = new GameObject("MobileActions");
            _mobile.transform.SetParent(_safeRoot, false);
            // Fill the safe area so corner anchors on the buttons mean the screen corners.
            UiKit.Fill(_mobile.AddComponent<RectTransform>());
            // Empty anchor where the old round use button sat; PlayerChat docks its chat button here.
            var dock = UiKit.Rect(_mobile.transform, "ChatDock");
            UiKit.Place(dock, new Vector2(1f, 0f), new Vector2(1f, 0f), Touch ? new Vector2(-146f, 12f) : new Vector2(-56f, 12f), Touch ? new Vector2(38f, 38f) : new Vector2(30f, 30f))
                .Portrait(UiLayout.Spec.At(new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-146f, 12f), new Vector2(38f, 38f)));
            // No floating XAY button: build mode opens from the XAY DUNG button on the housing plate.
            _eraseBtn = MakeAction("EraseButton", "XOA", MobileActionButton.Kind.Erase, new Vector2(-120f, 114f), new Vector2(48f, 32f));
            _mobile.SetActive(UiKit.IsMobile);
        }

        Button MakeAction(string name, string label, MobileActionButton.Kind kind, Vector2 pos, Vector2 size)
        {
            var button = UiKit.Button(_mobile.transform, name, kind == MobileActionButton.Kind.Build ? "Primary" : "Secondary", label, size, null);
            button.gameObject.AddComponent<MobileActionButton>().kind = kind;
            button.GetComponent<UiLayout>()
                .Landscape(UiLayout.Spec.At(new Vector2(1f, 0f), new Vector2(1f, 0f), pos, size))
                .Portrait(UiLayout.Spec.At(new Vector2(1f, 0f), new Vector2(1f, 0f), pos, size));
            return button;
        }

        public enum RMode { Attack, Use }

        /// <summary>The R button acts (talk, pick up, confirm, sow...) instead of attacking only when one of these holds.</summary>
        /// <summary>An NPC selected anywhere turns R into "go and use" (tap only selects; R walks there).</summary>
        public static RMode ModeFor(bool confirmPending, bool farmActive, bool hasTarget, bool inReach, bool offered = false)
            => confirmPending || farmActive || offered || hasTarget ? RMode.Use : RMode.Attack;

        public enum RPress { Attack, Interact, Approach }

        /// <summary>What one R press does: use now, walk to the selection first, or swing.</summary>
        public static RPress PressFor(bool useMode, bool npcSelected, bool npcInReach, bool enemySelected, bool enemyInReach, bool offered = false)
        {
            // A chest or rock at hand beats walking to a far selection.
            if (useMode) return npcSelected && !npcInReach && !offered ? RPress.Approach : RPress.Interact;
            return enemySelected && !enemyInReach ? RPress.Approach : RPress.Attack;
        }

        /// <summary>Icon for what interacting with <paramref name="t"/> does. UI-only guess from its components.</summary>
        public static string ActionIcon(WorldInteractable t)
        {
            if (t == null) return null;
            var go = t.gameObject;
            string name = (t.DisplayName ?? "").ToUpperInvariant();
            if (go.GetComponentInParent<FarmAnimal>() != null || name == "PET") return "@IC_Pet";
            if (go.GetComponent<FarmEgg>() != null || name.StartsWith("PICK UP")) return "@IC_Pickup";
            if (go.GetComponent<GatherNode>() != null || go.GetComponent<FarmPlot>() != null || go.GetComponent<HomeClearable>() != null) return "@IC_Harvest";
            if (go.name == "FarmEntry" || go.GetComponentInParent<FarmMode>() != null)
                return string.IsNullOrEmpty(FarmMode.InteractIcon) ? "@IC_Sow" : FarmMode.InteractIcon;
            if (go.GetComponent<MailboxView>() != null || go.GetComponent<TreasureChest>() != null || go.GetComponent<HomeExpandSign>() != null
                || go.GetComponent<WorldGate>() != null || go.name == "Back" || go.name.StartsWith("To")) return "@IC_Door";
            if (name.EndsWith("SLOT")) return "UI_Icon_Housing";
            return "UI_Icon_Talk";
        }

        /// <summary>Icon for the R button in its action mode; null while it attacks.</summary>
        static string RIcon()
        {
            bool pending = SpendConfirm.Pending, farm = HomeFarm.Active;
            string offered = TapTarget.Offered;
            bool inReach = TapTarget.InReach;
            if (ModeFor(pending, farm, TapTarget.Selected != null, inReach, offered != null) == RMode.Attack) return null;
            if (pending) return "UI_Icon_Confirm";
            // Farm mode owns E (sow / water / harvest on the aimed cell).
            if (farm) return string.IsNullOrEmpty(FarmMode.InteractIcon) ? "@IC_Sow" : FarmMode.InteractIcon;
            return TapTarget.Selected != null && (inReach || offered == null) ? ActionIcon(TapTarget.Selected) : offered;
        }

        bool _rUse, _rHeld;
        string _rIconName;

        Slot AttackSlot => _slots[_slots.Length - 1];

        /// <summary>Swaps the R button between attack and the selected target's action.</summary>
        void TickRButton()
        {
            if (_slots == null || _controlsHidden) return;
            // Clearing Home clutter needs the interact press held every frame (as the old use button did).
            if (_rHeld) HomeClear.RequestHold();
            string icon = RIcon();
            bool use = icon != null;
            if (use != _rUse)
            {
                // Release whatever the old mode was holding before the button changes meaning.
                combat?.SetSwordHeld(false);
                MobileTouch.SetInteractHeld(false);
                _rHeld = false;
                _rUse = use;
                _rIconName = null;
                if (!use) { AttackSlot.icon.preserveAspect = false; ApplyClassIcons(); }
            }
            if (!use) return;
            // Talking to a character: show that NPC's own face instead of the generic bubble.
            Sprite face = icon == "UI_Icon_Talk" ? NpcHead.For(TapTarget.Selected) : null;
            string key = face != null ? "head:" + face.name : icon;
            if (key == _rIconName) return;
            _rIconName = key;
            var s = AttackSlot;
            var sprite = face != null ? face : icon[0] == '@' ? Resources.Load<Sprite>("UI/Interact/" + icon.Substring(1)) : UiKit.Get(icon);
            s.icon.preserveAspect = face != null;
            if (sprite != null) s.icon.sprite = sprite;
        }

        void RDown()
        {
            switch (PressFor(_rUse, TapTarget.Selected != null, TapTarget.InReach, TapTarget.SelectedEnemy != null, TapTarget.EnemyInReach, TapTarget.Offered != null))
            {
                case RPress.Interact: _rHeld = true; MobileTouch.SetInteractHeld(true); return;
                case RPress.Approach: TapTarget.Approach(); return;
            }
            TapTarget.CancelWalk();
            combat?.SetSwordHeld(true);
            combat?.TryCast(SkillId.Sword);
        }

        void RUp()
        {
            if (_rHeld) { _rHeld = false; MobileTouch.SetInteractHeld(false); }
            combat?.SetSwordHeld(false);
        }

        void TickMobileActions()
        {
            if (_mobile == null) return;
            // Build mode hides the whole touch cluster (E included); keep it hidden instead of re-enabling it every frame.
            bool mobile = UiKit.IsMobile && !_controlsHidden;
            if (_mobile.activeSelf != mobile) _mobile.SetActive(mobile);
            if (!mobile) return;
            bool housing = WorldNavigator.Instance != null && WorldNavigator.Instance.Current == WorldZone.Housing;
            if (_buildBtn != null && _buildBtn.gameObject.activeSelf != housing) _buildBtn.gameObject.SetActive(housing);
            bool erase = false;
            if (_eraseBtn != null && _eraseBtn.gameObject.activeSelf != erase) _eraseBtn.gameObject.SetActive(erase);
        }

        bool _controlsHidden;

        /// <summary>BUFF button (TestFreshBoot.Fill) on the hero plate.</summary>
        public static bool ShowTestBuff = true;

        public void SetSkillsVisible(bool show)
        {
            _controlsHidden = !show;
            // A hidden button never gets its PointerUp (build mode opens from an R press): let go now.
            if (!show) RUp();
            if (_skillBar != null) _skillBar.SetActive(show);
            if (_attackGo != null) _attackGo.SetActive(show);
            if (_stickGo != null) _stickGo.SetActive(show && UiKit.IsMobile);
            if (_mobile != null) _mobile.SetActive(show && UiKit.IsMobile);
            // The class / buff row sits where full-screen tools (build sidebar) open; it hides with the combat controls.
            if (_classBtn != null) _classBtn.gameObject.SetActive(show);
            if (_buffBtn != null) _buffBtn.gameObject.SetActive(show && ShowTestBuff);
        }

        CanvasGroup _skillFade, _attackFade;

        /// <summary>
        /// Housing and farm hide combat skills; the joystick and the E button stay.
        /// </summary>
        void TickZoneControls()
        {
            if (_controlsHidden) return;
            var nav = WorldNavigator.Instance;
            bool housing = nav != null && nav.Current == WorldZone.Housing;
            bool show = !HomeFarm.Active && !housing;
            if (_skillBar != null && _skillBar.activeSelf != show) _skillBar.SetActive(show);
            if (_attackGo != null && _attackGo.activeSelf != show) _attackGo.SetActive(show);
            float alpha = 1f;
            Fade(_skillBar, ref _skillFade, alpha);
            Fade(_attackGo, ref _attackFade, alpha);
            bool buff = ShowTestBuff;
            if (_buffBtn != null && _buffBtn.gameObject.activeSelf != buff) _buffBtn.gameObject.SetActive(buff);
        }

        static void Fade(GameObject go, ref CanvasGroup group, float alpha)
        {
            if (go == null) return;
            if (group == null)
            {
                group = go.GetComponent<CanvasGroup>();
                if (group == null) group = go.AddComponent<CanvasGroup>();
            }
            if (!Mathf.Approximately(group.alpha, alpha)) group.alpha = alpha;
        }
        Button _buffBtn;
        UiBar _expBar;
        Text _lvText;
        Text _classText;
        Button _classBtn;
        Image _heroEmblem;
        int _lvShown = -1;
        int _expShown = -1;

        /// <summary>Kit hero block. The plate keeps the HeroHpFrame name so enemy labels still avoid it.</summary>
        void BuildHeroBlock()
        {
            var plate = UiKit.Panel(_safeRoot, "HeroHpFrame", "UI_Panel_HUD");
            UiKit.Place(plate, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(6f, -6f), new Vector2(128f, 38f));
            var shake = UiKit.Rect(plate.transform, "Shake");
            UiKit.Fill(shake);
            _hpRoot = shake;

            var frame = UiKit.Panel(shake, "Portrait", "UI_PortraitFrame");
            UiKit.Place(frame, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(4f, -4f), new Vector2(30f, 30f));
            var back = UiKit.Panel(frame.transform, "Back", "UI_PortraitBack");
            back.transform.SetAsFirstSibling();
            UiKit.Place(back, UiKit.Center, UiKit.Center, Vector2.zero, new Vector2(26f, 26f));
            _heroEmblem = UiKit.Icon(frame.transform, "UI_Icon_Attack", UiKit.Center, Vector2.zero, 20f);
            _heroEmblem.preserveAspect = true;
            var badge = UiKit.Panel(frame.transform, "Level", "UI_LevelBadge");
            UiKit.Place(badge, new Vector2(1f, 0f), UiKit.Center, new Vector2(-1f, 1f), new Vector2(14f, 14f));
            _lvText = UiKit.Label(badge.transform, "Lv", "", 8, Pal.GoldL, TextAnchor.MiddleCenter);
            UiKit.Fill(_lvText);

            _classText = UiKit.Label(shake, "Class", "HERO", 8, Pal.GoldL, TextAnchor.MiddleLeft);
            LocText.Attach(_classText);
            UiKit.Place(_classText, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(38f, -3f), new Vector2(86f, 10f));
            _classBtn = UiKit.Button(plate.transform, "ClassCycle", "Secondary", "CLASS", new Vector2(52f, 14f), CycleClass);
            UiKit.Place(_classBtn, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(38f, -16f), new Vector2(52f, 14f));
            var buff = UiKit.Button(plate.transform, "TestBuff", "Primary", "BUFF", new Vector2(40f, 14f), () => TestFreshBoot.Fill());
            UiKit.Place(buff, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(94f, -16f), new Vector2(40f, 14f));
            _buffBtn = buff;
            // Taller tap area (down only would be ideal; symmetric is enough, nothing sits right above).
            UiKit.Reach(_classBtn, 52f, 26f);
            UiKit.Reach(buff, 40f, 26f);

            var hpFrame = UiKit.Panel(shake, "HpBar", "UI_Bar_Frame");
            UiKit.Place(hpFrame, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(38f, -14f), new Vector2(86f, 12f));
            var well = CreateImage(hpFrame.transform, "Well", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
                new Color(0.16f, 0.06f, 0.07f, 1f));
            UiKit.Fill(well, 3f);
            _hpTrail = CreateImage(well.transform, "HeroHpTrail", Vector2.zero, new Vector2(0f, 1f),
                Vector2.zero, new Vector2(_hpWidth, 0f), new Color(1f, 0.86f, 0.62f, 1f));
            _hpTrail.rectTransform.pivot = new Vector2(0f, 0.5f);
            _hpTrailRt = _hpTrail.rectTransform;
            _hpFill = CreateImage(well.transform, "HeroHpFill", Vector2.zero, new Vector2(0f, 1f),
                Vector2.zero, new Vector2(_hpWidth, 0f), new Color(0.85f, 0.12f, 0.12f, 1f));
            _hpFill.rectTransform.pivot = new Vector2(0f, 0.5f);
            _hpFillRt = _hpFill.rectTransform;
            if (UiKit.Put(_hpFill, "UI_Bar_Fill_HP", false)) _hpFill.color = Color.white;

            _expBar = UiKit.Bar(shake, "Exp", "EXP", 86f, true, false);
            UiKit.Place(_expBar, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(38f, -29f), new Vector2(86f, 6f));
        }

        /// <summary>Level and EXP from the world save (shared by village and dungeon).</summary>
        void RefreshHero()
        {
            if (_lvText == null) return;
            int lv = WorldSave.Level;
            if (lv != _lvShown)
            {
                _lvShown = lv;
                _lvText.text = lv.ToString();
            }
            int exp = WorldSave.Exp;
            if (exp != _expShown && _expBar != null)
            {
                _expShown = exp;
                int step = Mathf.Max(1, WorldCatalog.ExpPerLevel);
                _expBar.Set(exp % step, step, false);
            }
        }

        Canvas _hudCanvas;

        /// <summary>
        /// Skill icons at a whole-number scale of their source pixels (e.g. 32 px -> 64 on screen),
        /// so every art pixel is the same size. Re-checked each frame; only writes when the size changes.
        /// </summary>
        void SnapIcons()
        {
            if (_slots == null) return;
            if (_hudCanvas == null && _safeRoot != null) _hudCanvas = _safeRoot.GetComponentInParent<Canvas>();
            float sf = _hudCanvas != null ? Mathf.Max(0.01f, _hudCanvas.scaleFactor) : 1f;
            for (int i = 0; i < _slots.Length; i++)
            {
                var img = _slots[i].icon;
                if (img == null || img.sprite == null || _slots[i].root == null) continue;
                float slotPx = _slots[i].root.rect.width * sf;
                if (slotPx < 1f) continue;
                Vector2 native = img.sprite.rect.size;
                float fit = slotPx * (_slots[i].isPrimary ? 0.86f : 0.9f);
                int n = Mathf.Max(1, Mathf.FloorToInt(fit / Mathf.Max(1f, native.x)));
                Vector2 size = native * n / sf;
                var rt = img.rectTransform;
                // Icons inside a round mask (touch orbs) sit dead centre; square slots keep the raised centre.
                var centre = rt.parent == _slots[i].root ? new Vector2(0.5f, 0.55f) : new Vector2(0.5f, 0.5f);
                if (rt.anchorMin != rt.anchorMax || rt.anchorMin != centre)
                {
                    rt.anchorMin = rt.anchorMax = centre;
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.anchoredPosition = Vector2.zero;
                }
                if ((rt.sizeDelta - size).sqrMagnitude > 0.0001f) rt.sizeDelta = size;
            }
        }

        /// <summary>Turns fixed-size slot children into fractions of the slot, so the slot can resize per profile.</summary>
        static void MakeRelative(RectTransform frame, float slotSize)
        {
            for (int i = 0; i < frame.childCount; i++)
            {
                var rt = frame.GetChild(i) as RectTransform;
                if (rt == null || rt.anchorMin != rt.anchorMax) continue;
                Vector2 center = rt.anchorMin + (rt.anchoredPosition + Vector2.Scale(new Vector2(0.5f, 0.5f) - rt.pivot, rt.sizeDelta)) / slotSize;
                SetRel(rt, center, rt.sizeDelta / slotSize);
            }
        }

        static void SetRel(RectTransform rt, Vector2 center, Vector2 size)
        {
            rt.anchorMin = center - size * 0.5f;
            rt.anchorMax = center + size * 0.5f;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.zero;
        }

        Slot BuildSlot(Transform parent, SkillId id, string key, Sprite iconSprite, Vector2 pos, float slotSize, bool primary)
        {
            var frame = CreateImage(parent, $"Slot_{key}", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                pos, new Vector2(slotSize, slotSize), Color.white);
            frame.sprite = UiPixelArt.Frame;
            frame.raycastTarget = true;
            bool orb = Touch && !primary && Orb("UI_SkillOrb_Default") != null;
            if (orb) frame.sprite = Orb("UI_SkillOrb_Default");
            else UiKit.Put(frame, primary ? "UI_AttackButton_Normal" : "UI_SkillSlot_Default", false);

            var glow = CreateImage(frame.transform, "ReadyGlow", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(slotSize + 8f, slotSize + 8f), new Color(0.55f, 0.9f, 1f, 0.35f));
            glow.enabled = false;
            glow.raycastTarget = false;
            // Skills: square kit outline flash. Attack: round soft glow to match the round button.
            if (orb) { glow.sprite = Orb("UI_SkillOrb_Ready"); glow.color = new Color(1f, 1f, 1f, 0.9f); }
            else if (!primary && UiKit.Put(glow, "UI_SkillSlot_ReadyFlash", false)) glow.color = new Color(1f, 1f, 1f, 0.8f);
            else if (primary && UiKit.Put(glow, "UI_Mask_Circle32", false)) glow.color = new Color(0.55f, 0.9f, 1f, 0.25f);

            var icon = CreateImage(frame.transform, "Icon", new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.55f),
                Vector2.zero, new Vector2(slotSize * 0.72f, slotSize * 0.72f), Color.white);
            icon.sprite = iconSprite;
            icon.preserveAspect = true;
            icon.raycastTarget = false;

            var select = CreateImage(frame.transform, "Select", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(slotSize, slotSize), Color.white);
            select.sprite = UiPixelArt.Select;
            select.enabled = false;
            select.raycastTarget = false;

            var cd = CreateImage(frame.transform, "Cooldown", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(slotSize - 10f, slotSize - 10f), new Color(0f, 0f, 0f, 0.65f));
            cd.type = Image.Type.Filled;
            cd.fillMethod = Image.FillMethod.Radial360;
            cd.fillOrigin = (int)Image.Origin360.Top;
            cd.fillClockwise = false;
            cd.fillAmount = 0f;
            cd.raycastTarget = false;
            if (orb && UiKit.Put(cd, "UI_Mask_Circle32", false))
            {
                cd.type = Image.Type.Filled;
                cd.fillMethod = Image.FillMethod.Radial360;
                cd.color = new Color(0f, 0f, 0f, 0.62f);
            }
            else if (UiKit.Put(cd, "UI_SkillSlot_CooldownFill", false))
            {
                cd.type = Image.Type.Filled;
                cd.fillMethod = Image.FillMethod.Radial360;
                cd.color = Color.white;
            }

            var cdTextGo = new GameObject("CdText");
            cdTextGo.transform.SetParent(frame.transform, false);
            var cdRt = cdTextGo.AddComponent<RectTransform>();
            cdRt.anchorMin = cdRt.anchorMax = new Vector2(0.5f, 0.5f);
            cdRt.sizeDelta = new Vector2(slotSize, slotSize);
            var cdText = cdTextGo.AddComponent<Text>();
            cdText.font = ResolveUiFont();
            cdText.fontSize = UiKit.Fs(primary ? 20 : 16);
            cdText.alignment = TextAnchor.MiddleCenter;
            cdText.verticalOverflow = VerticalWrapMode.Overflow;
            cdText.horizontalOverflow = HorizontalWrapMode.Overflow;
            cdText.color = Color.white;
            cdText.text = "";
            cdText.raycastTarget = false;
            WorldLabelsCanvas.ApplyPixelOutline(cdText, Color.black);
            var cdFont = cdTextGo.AddComponent<UiLayout>();
            cdFont.fontPx = 8;
            cdFont.Apply(true);

            var keyGo = new GameObject("Key");
            keyGo.transform.SetParent(frame.transform, false);
            var keyRt = keyGo.AddComponent<RectTransform>();
            keyRt.anchorMin = new Vector2(0.5f, 0f);
            keyRt.anchorMax = new Vector2(0.5f, 0f);
            keyRt.pivot = new Vector2(0.5f, 0f);
            keyRt.anchoredPosition = new Vector2(0f, 2f);
            keyRt.sizeDelta = new Vector2(slotSize, 22f);
            var keyText = keyGo.AddComponent<Text>();
            keyText.font = ResolveUiFont();
            keyText.fontSize = UiKit.Fs(primary ? 18 : 15);
            keyText.alignment = TextAnchor.LowerCenter;
            // VT323's line box is taller than the 22-unit rect; overflow instead of dropping the digit.
            keyText.verticalOverflow = VerticalWrapMode.Overflow;
            keyText.horizontalOverflow = HorizontalWrapMode.Overflow;
            keyText.color = Color.white;
            keyText.text = key;
            keyText.raycastTarget = false;
            WorldLabelsCanvas.ApplyPixelOutline(keyText, Color.black);
            var keyFont = keyGo.AddComponent<UiLayout>();
            keyFont.fontPx = 8;
            keyFont.Apply(true);
            MakeRelative(frame.rectTransform, slotSize);
            if (orb || (Touch && primary))
            {
                // Round crop: the 32 px kit icons carry a square border; a 26/36 circle hides it inside the orb.
                var maskImg = CreateImage(frame.transform, "IconMask", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    Vector2.zero, Vector2.one, Color.white);
                UiKit.Put(maskImg, "UI_Mask_Circle32", false);
                maskImg.raycastTarget = false;
                maskImg.gameObject.AddComponent<Mask>().showMaskGraphic = false;
                SetRel(maskImg.rectTransform, new Vector2(0.5f, 0.5f), Vector2.one * (primary ? 0.72f : 26f / 36f));
                maskImg.transform.SetSiblingIndex(icon.transform.GetSiblingIndex());
                icon.transform.SetParent(maskImg.transform, false);
            }

            if (!primary)
            {
                var button = frame.gameObject.AddComponent<Button>();
                button.targetGraphic = frame;
                var captured = id;
                button.onClick.AddListener(() => combat?.TryCast(captured));
            }

            return new Slot
            {
                id = id,
                key = key,
                frame = frame,
                icon = icon,
                select = select,
                readyGlow = glow,
                cooldownOverlay = cd,
                cooldownText = cdText,
                keyText = keyText,
                iconColor = Color.white,
                isPrimary = primary,
                root = frame.rectTransform,
                fallbackIcon = iconSprite,
                fallbackSize = icon.rectTransform.sizeDelta
            };
        }

        void WireAttackHold(Slot slot)
        {
            var trigger = slot.frame.gameObject.AddComponent<EventTrigger>();
            var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            down.callback.AddListener(_ =>
            {
                _attackPunch = 0.12f;
                UiKit.Put(slot.frame, "UI_AttackButton_Pressed", false);
                RDown();
            });
            var up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            up.callback.AddListener(_ =>
            {
                RUp();
                UiKit.Put(slot.frame, "UI_AttackButton_Normal", false);
            });
            var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            exit.callback.AddListener(_ =>
            {
                RUp();
                UiKit.Put(slot.frame, "UI_AttackButton_Normal", false);
            });
            trigger.triggers.Add(down);
            trigger.triggers.Add(up);
            trigger.triggers.Add(exit);
        }

        static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            // Input System package replaces StandaloneInputModule when present.
            var inputModType = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputModType != null)
                go.AddComponent(inputModType);
            else
                go.AddComponent<StandaloneInputModule>();
        }

        void OnSelected(SkillId id)
        {
            if (_slots == null) return;
            // The kit "Selected" sprite is a whole slot, so it replaces the frame instead of covering the icon.
            bool kit = UiKit.Get("UI_SkillSlot_Selected") != null;
            for (int i = 0; i < _slots.Length; i++)
            {
                bool on = _slots[i].id == id;
                if (!kit)
                {
                    _slots[i].select.enabled = on;
                    continue;
                }
                _slots[i].select.enabled = false;
                if (_slots[i].isPrimary) continue;
                if (Touch && Orb("UI_SkillOrb_Default") != null)
                    _slots[i].frame.sprite = Orb(on ? "UI_SkillOrb_Selected" : "UI_SkillOrb_Default");
                else
                    UiKit.Put(_slots[i].frame, on ? "UI_SkillSlot_Selected" : "UI_SkillSlot_Default", false);
            }
        }

        void OnCombo(int hits)
        {
            if (_comboText == null) return;
            if (hits < 2)
            {
                // Keep the last count on screen and fade it instead of popping out.
                _comboPop = 0f;
                _comboEmphasis = 0f;
                _comboFade = string.IsNullOrEmpty(_comboText.text) ? 0f : ComboFadeTime;
                return;
            }
            _comboFade = 0f;
            _comboText.text = $"x{hits} HITS";
            _comboPop = 0.14f;
            if (hits >= 20)
            {
                _comboEmphasis = 1.35f;
                _comboText.fontSize = UiKit.Fs(40);
                _comboText.color = new Color(1f, 0.92f, 0.55f, 1f);
            }
            else if (hits >= 10)
            {
                _comboEmphasis = 1f;
                _comboText.fontSize = UiKit.Fs(32);
                _comboText.color = new Color(0.85f, 0.95f, 1f, 1f);
            }
            else if (hits >= 5)
            {
                _comboEmphasis = 0.55f;
                _comboText.fontSize = UiKit.Fs(32);
                _comboText.color = Color.white;
            }
            else
            {
                _comboEmphasis = 0.2f;
                _comboText.fontSize = UiKit.Fs(24);
                _comboText.color = Color.white;
            }
        }

        void TickComboFade()
        {
            if (_comboText == null || _comboFade <= 0f) return;
            _comboFade -= Time.unscaledDeltaTime;
            var c = _comboText.color;
            if (_comboFade <= 0f)
            {
                _comboText.text = "";
                c.a = 1f;
            }
            else
                c.a = _comboFade / ComboFadeTime;
            _comboText.color = c;
        }

        void CycleClass()
        {
            if (_classes == null) _classes = FindFirstObjectByType<ClassCombat>();
            if (_classes == null) return;
            int slot = _classes.ActiveSlot;
            bool dungeon = LevelFlow.Instance != null && LevelFlow.Instance.ActiveLevel != null;
            _classes.Select(slot < 0 ? 0 : (slot + 1) % 5, dungeon);
        }

        void OnKitChanged(ClassKit _)
        {
            ApplyClassIcons();
            RefreshCooldowns();
            RefreshBuffs();
        }

        void ApplyClassIcons()
        {
            if (_slots == null) return;
            var icons = ClassUiIcons.Active;
            if (_classes == null)
                _classes = FindFirstObjectByType<ClassCombat>();
            string classId = _classes != null ? _classes.IconClassId : null;
            if (string.IsNullOrEmpty(classId) && _classes != null && _classes.Active != null)
                classId = _classes.Active.classId;
            for (int i = 0; i < _slots.Length; i++)
            {
                Sprite sprite = icons != null && classId != null ? icons.Skill(classId, _slots[i].id) : null;
                if (sprite != null)
                {
                    float f = _slots[i].isPrimary ? 96f / 112f : 64f / 68f;
                    _slots[i].icon.sprite = sprite;
                    // Leave the painted icon frame outside the cooldown disc.
                    SetRel(_slots[i].cooldownOverlay.rectTransform, UiKit.Center, new Vector2(f * 0.62f, f * 0.62f));
                }
                else if (_slots[i].fallbackIcon != null)
                {
                    _slots[i].icon.sprite = _slots[i].fallbackIcon;
                    float cd = _slots[i].isPrimary ? 102f / 112f : 58f / 68f;
                    SetRel(_slots[i].cooldownOverlay.rectTransform, UiKit.Center, new Vector2(cd, cd));
                }
            }
            if (_classText != null)
                _classText.text = string.IsNullOrEmpty(classId) ? "HERO" : classId.ToUpperInvariant();
            if (_classBtn != null)
            {
                var label = _classBtn.GetComponentInChildren<Text>();
                if (label != null) label.text = string.IsNullOrEmpty(classId) ? "CLASS" : classId.ToUpperInvariant();
            }
            if (_heroEmblem != null)
            {
                Sprite emblem = icons != null && classId != null ? icons.Skill(classId, SkillId.Sword) : null;
                if (emblem != null) _heroEmblem.sprite = emblem;
                else UiKit.Put(_heroEmblem, "UI_Icon_Attack", false);
            }
        }

        void RefreshBuffs()
        {
            if (_buffs == null) return;
            PetBuffSlots.Tick(_safeRoot);
            var icons = ClassUiIcons.Active;
            bool show = icons != null && combat != null;
            var health = combat.GetComponent<Health>();
            var move = combat.GetComponent<PlayerMovement>();
            Sprite guard = show && health != null && (combat.IsGuarding || health.BuffReducesDamage || health.BaseDamageTaken < 0.99f) ? icons.damageReduction : null;
            Sprite hide = show && combat.IsStealthed ? icons.stealth : null;
            Sprite power = show && combat.NextHitMultiplier > 1.01f ? icons.empowered : null;
            Sprite haste = show && move != null && move.HasteMultiplier > 1.01f ? icons.haste : null;
            Sprite dodge = show && health != null && health.DodgeArmed ? icons.dodgeReady : null;
            Sprite absorb = show && health != null && health.ShieldPoints > 0 ? icons.absorb : null;
            Sprite reflect = show && health != null && health.Reflecting ? icons.reflect : null;
            SetBuff(0, guard);
            SetBuff(1, hide);
            SetBuff(2, power);
            SetBuff(3, haste);
            SetBuff(4, dodge);
            SetBuff(5, absorb);
            SetBuff(6, reflect);
        }

        void SetBuff(int i, Sprite sprite)
        {
            var img = _buffs[i];
            img.sprite = sprite;
            img.enabled = sprite != null;
        }

        void RefreshCooldowns()
        {
            if (_slots == null || combat == null) return;
            if (_wasReady == null || _wasReady.Length != _slots.Length)
            {
                _wasReady = new bool[_slots.Length];
                _readyFlash = new float[_slots.Length];
                for (int i = 0; i < _wasReady.Length; i++) _wasReady[i] = true;
            }
            for (int i = 0; i < _slots.Length; i++)
            {
                float n = combat.GetCooldownNormalized(_slots[i].id);
                float rem = combat.GetCooldownRemaining(_slots[i].id);
                bool ready = rem <= 0.01f;
                _slots[i].cooldownOverlay.fillAmount = n;
                _slots[i].cooldownText.text = rem > 0.05f ? rem.ToString("0.0") : "";
                // Key label and cooldown number share the slot; show one at a time.
                // The R key label hides while the button stands for an action (keyboard R still attacks).
                if (_slots[i].keyText != null) _slots[i].keyText.enabled = rem <= 0.05f && !(_rUse && _slots[i].isPrimary);
                if (_slots[i].icon != null)
                    _slots[i].icon.color = ready ? Color.white : new Color(0.75f, 0.75f, 0.75f, 1f);

                // Skills (not the 0.35s R spam) flash and tick once when they come off cooldown.
                if (ready && !_wasReady[i] && !_slots[i].isPrimary)
                {
                    _readyFlash[i] = ReadyFlashTime;
                    GameAudio.Play(Sfx.UiReady);
                }
                _wasReady[i] = ready;
            }
        }

        // Once per frame from Update (RefreshCooldowns also runs from events, several times a frame).
        void TickSlotGlows()
        {
            if (_slots == null || _wasReady == null) return;
            for (int i = 0; i < _slots.Length; i++)
                UpdateSlotGlow(i, _wasReady[i]);
        }

        void UpdateSlotGlow(int i, bool ready)
        {
            var glow = _slots[i].readyGlow;
            if (glow == null) return;
            if (_slots[i].isPrimary)
            {
                glow.enabled = ready;
                return;
            }
            if (_readyFlash[i] <= 0f)
            {
                glow.enabled = false;
                _slots[i].root.localScale = Vector3.one;
                return;
            }
            _readyFlash[i] -= Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(_readyFlash[i] / ReadyFlashTime);
            glow.enabled = true;
            glow.color = new Color(1f, 1f, 1f, 0.75f * t);
            _slots[i].root.localScale = Vector3.one * (1f + 0.12f * t);
        }

        void RefreshHp()
        {
            if (_hpFillRt == null || _playerHealth == null) return;
            float n = _playerHealth.Normalized;
            if (n < _hpShown - 0.0001f)
            {
                _hpTrailDelay = 0.35f; // hold the lost chunk visible before it drains
                _hpShake = 0.18f;
            }
            else if (n > _hpTrailValue)
                _hpTrailValue = n; // heals snap the trail up too
            _hpShown = n;
            _hpFillRt.sizeDelta = new Vector2(_hpWidth * n, 0f);
        }

        void TickHpBar()
        {
            if (_hpTrailRt == null) return;
            float dt = Time.unscaledDeltaTime;
            var well = _hpTrailRt.parent as RectTransform;
            if (well != null && well.rect.width > 1f) _hpWidth = well.rect.width;
            if (_hpFillRt != null) _hpFillRt.sizeDelta = new Vector2(_hpWidth * _hpShown, 0f);
            if (_hpTrailDelay > 0f)
                _hpTrailDelay -= dt;
            else if (_hpTrailValue > _hpShown)
                _hpTrailValue = Mathf.MoveTowards(_hpTrailValue, _hpShown, 0.6f * dt);
            _hpTrailRt.sizeDelta = new Vector2(_hpWidth * _hpTrailValue, 0f);

            // Low HP: fill pulses toward a brighter red.
            if (_hpFill != null)
            {
                // Kit fill is tinted white; the low-HP pulse still shows on top of it.
                bool kitFill = _hpFill.sprite != null && _hpFill.sprite.name == "UI_Bar_Fill_HP";
                if (kitFill)
                {
                    float p = _hpShown > 0f && _hpShown < 0.3f ? 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 10f) : 0f;
                    _hpFill.color = Color.Lerp(Color.white, new Color(1f, 0.7f, 0.65f, 1f), p);
                }
                else
                {
                    var baseRed = new Color(0.85f, 0.12f, 0.12f, 1f);
                    if (_hpShown > 0f && _hpShown < 0.3f)
                    {
                        float p = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 10f);
                        _hpFill.color = Color.Lerp(baseRed, new Color(1f, 0.45f, 0.35f, 1f), p);
                    }
                    else
                        _hpFill.color = baseRed;
                }
            }

            if (_hpRoot != null)
            {
                float x = 0f;
                if (_hpShake > 0f)
                {
                    _hpShake -= dt;
                    x = (Mathf.Repeat(_hpShake * 40f, 1f) < 0.5f ? -2f : 2f); // 2px pixel jitter
                }
                _hpRoot.anchoredPosition = new Vector2(x, 0f);
            }
        }

        static Image CreateImage(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 anchoredPos, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = _uiSprite;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetUiStatics()
        {
            _uiSprite = null;
        }

        static void EnsureSprite()
        {
            if (_uiSprite != null) return;
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            var px = new Color[16];
            for (int i = 0; i < 16; i++) px[i] = Color.white;
            tex.SetPixels(px);
            tex.Apply(false, true);
            _uiSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        }

        static Font ResolveUiFont()
        {
            var pixel = UiKit.Font;
            if (pixel != null) return pixel;
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null) return font;
            return Font.CreateDynamicFontFromOSFont(new[] { "Press Start 2P", "Consolas", "Courier New" }, 16);
        }
    }

    static class UiPixelArt
    {
        static Sprite _frame;
        static Sprite _select;
        static readonly System.Collections.Generic.Dictionary<string, Sprite> Icons = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            _frame = null;
            _select = null;
            Icons.Clear();
        }

        public static Sprite Frame => Live(_frame) ? _frame : _frame = Sheet(32, FrameRows);
        public static Sprite Select => Live(_select) ? _select : _select = Sheet(32, SelectRows);

        public static Sprite Icon(string name)
        {
            if (Icons.TryGetValue(name, out var cached) && Live(cached))
                return cached;
            var sprite = Sheet(16, Rows(name));
            Icons[name] = sprite;
            return sprite;
        }

        static bool Live(Sprite sprite) => sprite != null;

        static string[] Rows(string name)
        {
            switch (name)
            {
                case "flame": return Flame;
                case "slash": return Slash;
                case "jaws": return Jaws;
                case "sword": return Sword;
                case "bone": return Bone;
                default: return Mace;
            }
        }

        static Sprite Sheet(int size, string[] rows)
        {
            var px = new Color32[size * size];
            for (int row = 0; row < size; row++)
            for (int x = 0; x < size; x++)
                px[(size - 1 - row) * size + x] = Ink(rows[row][x]);
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 16f);
        }

        static Color32 Ink(char c)
        {
            switch (c)
            {
                case '.': return new Color32(0, 0, 0, 0);
                case '#': return new Color32(42, 26, 22, 255);
                case '+': return new Color32(92, 58, 40, 255);
                case 'F': return new Color32(92, 28, 36, 255);
                case 'Y': return new Color32(242, 210, 64, 255);
                case 'O': return new Color32(232, 112, 36, 255);
                case 'o': return new Color32(255, 196, 64, 255);
                case 'R': return new Color32(196, 42, 42, 255);
                case 'W': return new Color32(244, 240, 230, 255);
                case 'S': return new Color32(186, 198, 214, 255);
                case 'G': return new Color32(196, 154, 64, 255);
                case 'B': return new Color32(232, 220, 196, 255);
                case 'D': return new Color32(72, 64, 78, 255);
                case 'd': return new Color32(48, 42, 52, 255);
                default: return new Color32(0, 0, 0, 0);
            }
        }

        static readonly string[] FrameRows =
        {
            "################################",
            "##++++++++++++++++++++++++++++##",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "#+FFFFFFFFFFFFFFFFFFFFFFFFFFFF+#",
            "##++++++++++++++++++++++++++++##",
            "################################",
        };

        static readonly string[] SelectRows =
        {
            "YYYYYYYYYYYYYYYYYYYYYYYYYYYYYYYY",
            "Y..............................Y",
            "Y.YYYYYYYYYYYYYYYYYYYYYYYYYYYY.Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.Y............................Y",
            "Y.YYYYYYYYYYYYYYYYYYYYYYYYYYYY.Y",
            "Y..............................Y",
            "YYYYYYYYYYYYYYYYYYYYYYYYYYYYYYYY",
            "YYYYYYYYYYYYYYYYYYYYYYYYYYYYYYYY",
        };

        static readonly string[] Flame =
        {
            "................",
            ".......oo.......",
            "......oOOo......",
            ".....oOOOOo.....",
            ".....oORROo.....",
            "....oORRRROo....",
            "...oOORRRROOo...",
            "...oORRRRRROo...",
            "..oOORRRRRROOo..",
            "..oORRRRRRRROo..",
            "..oORRRRRRRROo..",
            "...oRRRRRRROo...",
            "...oORRRRROo....",
            "....oORROo......",
            ".....oOo........",
            "................",
        };

        static readonly string[] Slash =
        {
            "................",
            "..........RR....",
            ".........RR.....",
            "....RR..RR......",
            "...RR..RR.......",
            "..RR..RR........",
            ".RR..RR.........",
            "RR..RR..........",
            "...RR...........",
            "..RR............",
            ".RR.............",
            "RR..............",
            "................",
            "................",
            "................",
            "................",
        };

        static readonly string[] Jaws =
        {
            "................",
            "..DDDD....DDDD..",
            ".DWWWD....DWWWD.",
            ".DWWWD....DWWWD.",
            ".DWWWD....DWWWD.",
            "..DDDDDDDDDDDD..",
            "....WW.WW.WW....",
            "....DDDDDDDD....",
            "....D......D....",
            "...DW.WW.WWD....",
            "...DWWWWWWWD....",
            "....DDDDDDDD....",
            "................",
            "................",
            "................",
            "................",
        };

        static readonly string[] Sword =
        {
            "................",
            ".......SS.......",
            "......SSSS......",
            "......SSSS......",
            "......SSSS......",
            "......SSSS......",
            "......SSSS......",
            "......SSSS......",
            "......SSSS......",
            ".....SGGGS......",
            "....GGGGGGGG....",
            "......dddd......",
            "......dddd......",
            "......dddd......",
            "................",
            "................",
        };

        static readonly string[] Bone =
        {
            "................",
            "................",
            "....WWW.........",
            "...WWWWW........",
            "...WW.WW........",
            "....WWW.........",
            ".....BBBBBB.....",
            ".....BBBBBB.....",
            ".........WWW....",
            "........WW.WW...",
            "........WWWWW...",
            ".........WWW....",
            "................",
            "................",
            "................",
            "................",
        };

        static readonly string[] Mace =
        {
            "................",
            ".....dddddd.....",
            "....dDDDDDDd....",
            "...dDWDWDWDDd...",
            "...dDDDDDDDDd...",
            "...dDWDWDWDDd...",
            "....dDDDDDDd....",
            ".....dddddd.....",
            ".......dd.......",
            ".......dd.......",
            ".......dd.......",
            "......dddd......",
            "................",
            "................",
            "................",
            "................",
        };
    }
}

