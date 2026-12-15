using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GameplayPrototype
{
    public enum WorldZone
    {
        None = 0,
        Hub = 1,
        Training = 2,
        Resource = 3,
        Farm = 4,
        Boss = 5,
        Explore = 6,
        Treasure = 7,
        Ward = 8,
        BossExtra = 9,
        Housing = 10
    }

    /// <summary>
    /// Moves the existing hero between world zones. Does not spawn a second player or camera.
    /// </summary>
    public class WorldNavigator : MonoBehaviour
    {
        public static WorldNavigator Instance { get; private set; }

        public WorldZone Current { get; private set; } = WorldZone.None;
        public TrainingGround Training { get; private set; }
        public GatherNode Mine { get; private set; }
        public GatherNode Wood { get; private set; }
        public FarmPlot[] Plots { get; private set; }
        public BossArea Boss { get; private set; }

        GameObject _root;
        GameObject _hub;
        GameObject _training;
        GameObject _resource;
        GameObject _farm;
        GameObject _boss;
        GameObject _board;
        GameObject _bagPanel;
        Text _bagText;
        Text _prompt;
        Text _boardBody;
        bool _built;
        string _note = "";
        float _noteUntil;
        float _noteFrame;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            Build();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        AspectProfileId _seenAspect;
        bool _seenAspectSet;

        void Update()
        {
            if (Current != WorldZone.None)
            {
                var aspect = AspectProfileService.Instance;
                if (aspect != null && (!_seenAspectSet || aspect.ActiveId != _seenAspect))
                {
                    _seenAspectSet = true;
                    _seenAspect = aspect.ActiveId;
                    var follow = Camera.main != null ? Camera.main.GetComponent<CameraFollow>() : null;
                    var layout = Layout(Current);
                    follow?.SetBounds(layout.boundsMin, layout.boundsMax);
                }
            }
            if (Current == WorldZone.None) return;
            var hero = Hero();
            if (hero != null)
            {
                var health = hero.GetComponent<Health>();
                if (health != null && health.IsDead)
                {
                    health.ReviveFull();
                    Show(WorldZone.Hub);
                    SetPrompt("You fell. Back in the village.");
                    return;
                }
            }
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                if (_board != null && _board.activeSelf) _board.SetActive(false);
                else ReturnToMenu();
                return;
            }
            if (kb != null && kb.iKey.wasPressedThisFrame)
                ToggleBag();
            var nearest = Nearest(hero);
            if (_prompt != null && (_board == null || !_board.activeSelf))
            {
                if (Time.unscaledTime < _noteUntil && !string.IsNullOrEmpty(_note))
                    _prompt.text = _note;
                else
                    _prompt.text = nearest == null
                        ? ZoneHint()
                        : InteractName() + "  " + nearest.DisplayName;
            }
            if (_promptKey != null)
            {
                _promptKey.transform.parent.gameObject.SetActive(nearest != null);
                _promptKey.text = InteractName();
            }
            if (_coinText != null) _coinText.text = WorldSave.Coins.ToString();
            if (nearest != null && InteractPressed(kb))
            {
                nearest.Interact();
                if (_prompt != null) _prompt.text = string.IsNullOrEmpty(nearest.Line) ? nearest.DisplayName : nearest.Line;
            }
        }

        public void Flash(string line)
        {
            if (string.IsNullOrEmpty(line)) return;
            if (Mathf.Abs(Time.unscaledTime - _noteFrame) < 0.05f && !string.IsNullOrEmpty(_note))
                _note = _note + "  |  " + line;
            else
                _note = line;
            _noteFrame = Time.unscaledTime;
            _noteUntil = Time.unscaledTime + 4f;
            if (_prompt != null && (_board == null || !_board.activeSelf))
                _prompt.text = _note;
        }

        public void CloseDungeonBoard()
        {
            if (_board != null) _board.SetActive(false);
        }

        public void EnterFromMenu()
        {
            LevelFlow.Instance?.ReleaseToWorld();
            Show(WorldZone.Hub);
        }

        public void ReturnFromDungeon()
        {
            LevelFlow.Instance?.ReleaseToWorld();
            Show(WorldZone.Hub);
        }

        public void ReturnToMenu()
        {
            Show(WorldZone.None);
            LevelFlow.Instance?.EnterMainMenu();
        }

        public void NotifyDungeonEntered()
        {
            if (_board != null) _board.SetActive(false);
            Show(WorldZone.None);
        }

        public void Show(WorldZone zone)
        {
            Build();
            Current = zone;
            // Zone travel dismisses village windows so the map, bag, and services cannot cover the destination.
            CloseBag();
            CloseDungeonBoard();
            WorldServices.Instance?.HidePanel();
            var flow = LevelFlow.Instance;
            if (flow != null && flow.Spawner != null && zone != WorldZone.None)
            {
                flow.Spawner.ResetSession();
                flow.Spawner.SetSpawningEnabled(false);
            }
            if (_hub != null) _hub.SetActive(zone == WorldZone.Hub);
            if (_training != null) _training.SetActive(zone == WorldZone.Training);
            if (_resource != null) _resource.SetActive(zone == WorldZone.Resource);
            if (_farm != null) _farm.SetActive(zone == WorldZone.Farm);
            if (_boss != null) _boss.SetActive(zone == WorldZone.Boss);
            WorldSites.Activate(zone);
            if (_root != null) _root.SetActive(zone != WorldZone.None);
            if (_worldHud != null) _worldHud.SetActive(zone != WorldZone.None);
            if (_prompt != null && _prompt.transform.parent != null) _prompt.transform.parent.gameObject.SetActive(zone != WorldZone.None);
            if (zone == WorldZone.None && _bagPanel != null) _bagPanel.SetActive(false);
            if (zone == WorldZone.None)
            {
                if (_board != null) _board.SetActive(false);
                WorldServices.Instance?.HidePanel();
                WorldServices.NotifyZone(zone);
                return;
            }

            ZoneLayout layout = Layout(zone);
            PlaceHero(layout.spawn);
            var cam = Camera.main != null ? Camera.main.GetComponent<CameraFollow>() : null;
            cam?.SetBounds(layout.boundsMin, layout.boundsMax);
            if (zone == WorldZone.Resource)
            {
                Mine?.Refresh();
                Wood?.Refresh();
            }
            if (zone == WorldZone.Farm && Plots != null)
            {
                for (int i = 0; i < Plots.Length; i++) Plots[i]?.Refresh();
            }
            SetPrompt(ZoneHint());
            WorldServices.NotifyZone(zone);
        }

        public void OpenDungeonBoard()
        {
            Build();
            WorldServices.Instance?.HidePanel();
            CloseBag();
            if (_boardWin == null) return;
            _board.SetActive(true);
            _boardWin.Clear();
            var body = _boardWin.body;
            var flow = LevelFlow.Instance;
            for (int level = 1; level <= LevelFlow.CampaignLevelCount + 1; level++)
            {
                var cfg = flow != null ? flow.GetLevelConfig(level) : null;
                bool campaign = level <= LevelFlow.CampaignLevelCount;
                if (!campaign && cfg == null) break;
                string title = cfg != null ? cfg.levelTitle : ("LEVEL " + level);
                bool open = campaign && GameProgress.IsLevelUnlocked(level);
                var row = UiKit.Rect(body, "Dungeon" + level);
                row.gameObject.AddComponent<UiLayout>()
                    .Portrait(UiLayout.Spec.Stretch(new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -(level - 1) * 60f), new Vector2(0f, 56f)))
                    .Landscape(UiLayout.Spec.Stretch(new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -(level - 1) * 44f), new Vector2(0f, 40f)));
                UiKit.Fill(UiKit.Row(row, "Bg", open ? "" : "Disabled", Vector2.zero));
                UiKit.Icon(row, !open ? "UI_Icon_Lock" : level == LevelFlow.CampaignLevelCount ? "UI_Icon_Boss" : "UI_Icon_Dungeon", new Vector2(0f, 0.5f), new Vector2(14f, 0f));
                Line(row, level + ". " + title, new Vector2(28f, -6f), open ? Pal.GoldL : Pal.TextMute);
                if (!campaign)
                {
                    Line(row, "COMING SOON", new Vector2(28f, -20f), Pal.TextMute);
                    continue;
                }
                if (!open)
                {
                    Line(row, "LOCKED", new Vector2(28f, -20f), Pal.TextMute);
                    continue;
                }
                int stars = GameProgress.GetBestStars(level);
                Line(row, "BEST " + GameProgress.GetBestScore(level), new Vector2(28f, -20f), Pal.TextW);
                for (int k = 0; k < 3; k++)
                    UiKit.Icon(row, k < stars ? "UI_Icon_Star" : "UI_Icon_StarEmpty", new Vector2(0f, 1f), new Vector2(124f + k * 16f, -24f));
                int captured = level;
                var start = UiKit.Button(row, "Start", "Primary", "START", new Vector2(56f, 18f), () =>
                {
                    if (!GameProgress.IsLevelUnlocked(captured)) return;
                    EnterDungeon(captured);
                });
                Corner(start, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-6f, 0f));
            }
            var note = Line(body, "WARDEN  Unlocks follow the dungeon save.", Vector2.zero, Pal.TextMute);
            UiKit.Place(note, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 2f), new Vector2(260f, 10f));
        }

        public void EnterDungeon(int level)
        {
            if (_board != null) _board.SetActive(false);
            var flow = LevelFlow.Instance;
            if (flow == null) return;
            flow.StartLevelByNumber(level);
        }

        void Build()
        {
            if (_built) return;
            _built = true;
            _root = new GameObject("WorldRoot");

            _hub = Zone("Hub", WorldCatalog.Hub.origin, new Color(0.22f, 0.38f, 0.24f, 1f));
            Road(_hub.transform, new Vector2(0f, 0.2f), new Vector2(1.7f, 12.6f));
            Road(_hub.transform, new Vector2(0f, 5.4f), new Vector2(7.2f, 1.15f));
            var warden = Prop(_hub.transform, "Warden", WorldCatalog.Hub.origin + new Vector2(0f, 3.2f),
                "Warden", new Color(0.85f, 0.72f, 0.35f, 1f), new Vector2(0.8f, 1.3f));
            var talk = warden.GetComponent<WorldInteractable>();
            talk.DisplayName = "Warden";
            talk.Line = "Four depths are open from here.";
            talk.OnInteract = OpenDungeonBoard;
            Gate(_hub.transform, "ToTraining", WorldCatalog.Hub.origin + new Vector2(-2.7f, 5.4f), "Training", () => Show(WorldZone.Training));
            Gate(_hub.transform, "ToFarm", WorldCatalog.Hub.origin + new Vector2(-0.9f, 5.4f), "Farm", () => Show(WorldZone.Farm));
            Gate(_hub.transform, "ToResource", WorldCatalog.Hub.origin + new Vector2(0.9f, 5.4f), "Resource", () => Show(WorldZone.Resource));
            Gate(_hub.transform, "ToBoss", WorldCatalog.Hub.origin + new Vector2(2.7f, 5.4f), "Boss", () => Show(WorldZone.Boss));
            var board = Prop(_hub.transform, "Notice", WorldCatalog.Hub.origin + new Vector2(3.4f, -6.3f),
                "Menu", new Color(0.55f, 0.45f, 0.3f, 1f), new Vector2(0.9f, 1.1f));
            var menuTalk = board.GetComponent<WorldInteractable>();
            menuTalk.DisplayName = "Notice";
            menuTalk.Line = "Return to the main menu.";
            menuTalk.OnInteract = ReturnToMenu;

            _training = Zone("Training", WorldCatalog.Training.origin, new Color(0.28f, 0.24f, 0.18f, 1f));
            Road(_training.transform, new Vector2(0f, -1.6f), new Vector2(1.5f, 8f));
            Training = _training.AddComponent<TrainingGround>();
            Gate(_training.transform, "Back", WorldCatalog.Training.origin + new Vector2(0f, -5.8f), "Village", () => Show(WorldZone.Hub));

            _resource = Zone("Resource", WorldCatalog.Resource.origin, new Color(0.2f, 0.24f, 0.22f, 1f));
            Road(_resource.transform, new Vector2(0f, -1.6f), new Vector2(1.5f, 8f));
            var mine = Marker(_resource.transform, "Mine", WorldCatalog.Resource.origin + new Vector2(-1.6f, 1.4f));
            Mine = mine.AddComponent<GatherNode>();
            Mine.Init(WorldCatalog.Mine);
            var wood = Marker(_resource.transform, "Wood", WorldCatalog.Resource.origin + new Vector2(1.6f, 1.4f));
            Wood = wood.AddComponent<GatherNode>();
            Wood.Init(WorldCatalog.Wood);
            Gate(_resource.transform, "Back", WorldCatalog.Resource.origin + new Vector2(0f, -5.8f), "Village", () => Show(WorldZone.Hub));

            _farm = Zone("Farm", WorldCatalog.Farm.origin, new Color(0.24f, 0.32f, 0.18f, 1f));
            Road(_farm.transform, new Vector2(0f, -1.6f), new Vector2(1.5f, 8f));
            Plots = new FarmPlot[3];
            for (int i = 0; i < 3; i++)
            {
                var plot = Marker(_farm.transform, "Plot" + i, WorldCatalog.Farm.origin + new Vector2(-2f + i * 2f, 1.2f));
                Plots[i] = plot.AddComponent<FarmPlot>();
                Plots[i].Init(i);
            }
            Gate(_farm.transform, "Back", WorldCatalog.Farm.origin + new Vector2(0f, -5.8f), "Village", () => Show(WorldZone.Hub));

            _boss = Zone("Boss", WorldCatalog.Boss.origin, new Color(0.32f, 0.16f, 0.16f, 1f));
            Road(_boss.transform, new Vector2(0f, -1.6f), new Vector2(1.5f, 8f));
            Boss = _boss.AddComponent<BossArea>();
            Gate(_boss.transform, "Back", WorldCatalog.Boss.origin + new Vector2(0f, -5.8f), "Village", () => Show(WorldZone.Hub));

            var spawner = LevelFlow.Instance != null ? LevelFlow.Instance.Spawner : null;
            if (spawner == null) spawner = FindFirstObjectByType<EnemySpawner>();
            Training.Bind(spawner);
            Boss.Bind(spawner);
            WorldServices.Install(this, _hub.transform, _training.transform, _resource.transform);
            VillageHubDress.Apply(_hub.transform);
            WorldSites.Install(this, _root.transform, spawner);

            BuildBoard();
            _hub.SetActive(false);
            _training.SetActive(false);
            _resource.SetActive(false);
            _farm.SetActive(false);
            _boss.SetActive(false);
            _root.SetActive(false);
        }

        GameObject Zone(string name, Vector2 origin, Color ground)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root.transform, false);
            go.transform.position = origin;
            var floor = new GameObject("Ground");
            floor.transform.SetParent(go.transform, false);
            floor.transform.localPosition = Vector3.zero;
            var visual = floor.AddComponent<WorldVisual>();
            visual.Build("", ground, new Vector2(14f, 16f));
            var sr = floor.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = -8;
            return go;
        }

        static void Road(Transform parent, Vector2 local, Vector2 size)
        {
            var go = new GameObject("Road");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = local;
            go.AddComponent<WorldVisual>().Build("", WorldGraybox.Road, size);
            var sr = go.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = -7;
        }

        static GameObject Marker(Transform parent, string name, Vector2 world)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = world;
            return go;
        }

        GameObject Prop(Transform parent, string name, Vector2 world, string label, Color color, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = world;
            go.AddComponent<WorldVisual>().Build(label, color, size);
            var talk = go.AddComponent<WorldInteractable>();
            talk.DisplayName = label;
            return go;
        }

        void Gate(Transform parent, string name, Vector2 world, string label, System.Action enter)
        {
            var go = Prop(parent, name, world, label, WorldGraybox.Gate, new Vector2(0.9f, 0.7f));
            var talk = go.GetComponent<WorldInteractable>();
            talk.DisplayName = label;
            talk.Radius = 0.8f;
            talk.Line = "Enter " + label + ".";
            talk.OnInteract = () => enter();
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = Vector2.one;
            var gate = go.AddComponent<WorldGate>();
            gate.OnEnter = () => enter();
        }

        UiWindow _boardWin;
        UiWindow _bagWin;
        GameObject _worldHud;
        Text _coinText;
        Text _promptKey;
        int _bagTab;
        string _bagSel = "";

        void BuildBoard()
        {
            var canvas = UiKit.Canvas("WorldWindows", 260);
            // Dungeon selection (P10 / L07).
            _boardWin = UiKit.Window(canvas.transform, "DungeonBoard", "DUNGEONS", new Vector2(440f, 300f));
            _boardWin.GetComponent<UiLayout>().Portrait(UiLayout.Spec.At(UiKit.Center, UiKit.Center, new Vector2(0f, 6f), new Vector2(272f, 420f)));
            _board = _boardWin.gameObject;
            _board.SetActive(false);

            // Bag / hero / skills (P14-P16, P22 / L05, L17, L18, L23).
            _bagWin = UiKit.Window(canvas.transform, "BagPanel", "BAG", new Vector2(440f, 300f));
            _bagWin.GetComponent<UiLayout>().Portrait(UiLayout.Spec.At(UiKit.Center, UiKit.Center, new Vector2(0f, 6f), new Vector2(272f, 440f)));
            _bagPanel = _bagWin.gameObject;
            _bagPanel.SetActive(false);

            // Interaction / NPC line plate, bottom centre (P18 / L06 base).
            var promptCanvas = UiKit.Canvas("WorldPrompt", 30);
            promptCanvas.GetComponent<GraphicRaycaster>().enabled = false;
            var plate = UiKit.Panel(promptCanvas.transform, "PromptPlate", "UI_NPC_DialoguePanel");
            // Landscape: above the skill row (bottom 8..36 px).
            UiKit.Place(plate, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 42f), new Vector2(300f, 30f))
                .Portrait(UiLayout.Spec.At(new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(248f, 48f)));
            var key = UiKit.Panel(plate.transform, "Key", "UI_KeyCap");
            UiKit.Place(key, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(11f, 11f));
            _promptKey = UiKit.Label(key.transform, "K", "E", 8, Pal.GoldL, TextAnchor.MiddleCenter, false);
            UiKit.Fill(_promptKey);
            _prompt = UiKit.Label(plate.transform, "Prompt", "", 8, Pal.TextW, TextAnchor.MiddleLeft);
            _prompt.GetComponent<UiLayout>().Both(UiLayout.Spec.Stretch(Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(8f, 0f), new Vector2(-40f, -8f)));
            plate.gameObject.SetActive(Current != WorldZone.None);

            // Village HUD buttons: bag, map, coins (top-right, left of pause).
            var hud = UiKit.Canvas("WorldHud", 220);
            _worldHud = hud.gameObject;
            var bag = UiKit.IconButton(hud.transform, "BagButton", "UI_Icon_Inventory", ToggleBag);
            UiKit.Place(bag, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-62f, -8f), new Vector2(22f, 22f));
            var map = UiKit.IconButton(hud.transform, "MapButton", "UI_Icon_WorldMap", () => WorldServices.Instance?.OpenService("map"));
            UiKit.Place(map, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-36f, -8f), new Vector2(22f, 22f));
            _coinText = UiKit.Coins(hud.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-10f, -34f));
            _worldHud.SetActive(false);
        }

        public void ToggleBag()
        {
            if (_bagPanel == null) return;
            bool show = !_bagPanel.activeSelf;
            if (show)
            {
                // One window at a time: the service and board windows sit on other canvases.
                WorldServices.Instance?.HidePanel();
                if (_board != null) _board.SetActive(false);
            }
            _bagPanel.SetActive(show);
            if (show) RefreshBag();
        }

        public void CloseBag()
        {
            if (_bagPanel != null) _bagPanel.SetActive(false);
        }

        void RefreshBag()
        {
            if (_bagWin == null) return;
            _bagWin.SetTitle(_bagTab == 1 ? "HERO" : _bagTab == 2 ? "SKILLS" : "BAG");
            _bagWin.Clear();
            var body = _bagWin.body;
            string[] tabs = { "ITEMS", "HERO", "SKILLS" };
            float tx = 0f;
            for (int i = 0; i < tabs.Length; i++)
            {
                int captured = i;
                var tab = UiKit.Tab(body, tabs[i], i == _bagTab, () => { _bagTab = captured; RefreshBag(); });
                float w = tabs[i].Length * 8f + 14f;
                UiKit.Place(tab, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(tx, 0f), new Vector2(w, 16f));
                tx += w + 2f;
            }
            if (_bagTab == 1) BagHero(body);
            else if (_bagTab == 2)
            {
                // Skill tree concept (P22 / L23): node rows exist as data only.
                UiKit.ConceptTag(body, "COMING SOON", new Vector2(0.5f, 1f), new Vector2(0f, -36f));
                Note(body, "Skill nodes exist as data only. Unlocks are not designed yet.", -50f, Pal.TextMute);
            }
            else BagItems(body);
        }

        void BagItems(RectTransform body)
        {
            var grid = UiKit.Rect(body, "Grid");
            grid.gameObject.AddComponent<UiLayout>()
                .Portrait(UiLayout.Spec.At(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(240f, 96f)))
                .Landscape(UiLayout.Spec.At(new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -18f), new Vector2(240f, 96f)));
            var inset = UiKit.Panel(grid, "Inset", "UI_Panel_Inset");
            UiKit.Fill(inset);
            int n = 0;
            ItemDef selected = default;
            for (int i = 0; i < WorldContent.Items.Length; i++)
            {
                var item = WorldContent.Items[i];
                if (item.kind == ItemKind.Currency) continue;
                int qty = WorldSave.GetQty(item.id);
                // Items you do not hold leave no gap in the grid.
                if (qty <= 0)
                {
                    if (_bagSel == item.id) _bagSel = "";
                    continue;
                }
                if (string.IsNullOrEmpty(_bagSel)) _bagSel = item.id;
                bool sel = item.id == _bagSel;
                if (sel) selected = item;
                string id = item.id;
                var slot = UiKit.Slot(grid, "Slot_" + id, () => { _bagSel = id; RefreshBag(); });
                slot.Set(qty > 0 ? UiKit.ItemIcon(id) : null, qty, sel ? "Selected" : "");
                UiKit.Place(slot, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(4f + (n % 10) * 23f, -4f - (n / 10) * 23f), new Vector2(22f, 22f));
                n++;
            }
            for (; n < 40; n++)
            {
                var slot = UiKit.Slot(grid, "Empty" + n);
                slot.Set(null, 0, n >= 25 ? "Disabled" : "");
                UiKit.Place(slot, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(4f + (n % 10) * 23f, -4f - (n / 10) * 23f), new Vector2(22f, 22f));
            }
            var coins = UiKit.Coins(body, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(0f, 0f));
            coins.text = WorldSave.Coins.ToString();

            var detail = UiKit.Panel(body, "Detail", "UI_Panel_Parchment");
            detail.gameObject.AddComponent<UiLayout>()
                .Portrait(UiLayout.Spec.Stretch(new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 0f), new Vector2(0f, 150f)))
                .Landscape(UiLayout.Spec.Stretch(new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(250f, -10f), new Vector2(166f, -20f)));
            if (string.IsNullOrEmpty(selected.id))
            {
                Note(detail.transform, "Empty bag. Gather, farm or buy items.", -12f, Pal.TextDark);
                return;
            }
            int have = WorldSave.GetQty(selected.id);
            var big = UiKit.Panel(detail.transform, "Frame", "UI_Equip_Slot_Selected");
            UiKit.Place(big, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(8f, -8f), new Vector2(26f, 26f));
            UiKit.Icon(big.transform, UiKit.ItemIcon(selected.id), UiKit.Center, Vector2.zero);
            Line(detail.transform, selected.displayName.ToUpperInvariant(), new Vector2(40f, -10f), Pal.TextDark);
            Line(detail.transform, KindName(selected.kind), new Vector2(40f, -22f), Pal.WoodM);
            Line(detail.transform, "QTY  " + have, new Vector2(8f, -42f), Pal.TextDark);
            Line(detail.transform, selected.sell > 0 ? "SELL " + selected.sell + " COINS" : selected.buy > 0 ? "BUY " + selected.buy + " COINS" : "NOT FOR SALE", new Vector2(8f, -54f), Pal.TextDark);
            if (selected.kind == ItemKind.Equipment)
            {
                bool on = WorldSave.Equipped(selected.equipSlot) == selected.id;
                var equip = UiKit.Button(detail.transform, "Equip", "Primary", on ? "EQUIPPED" : "EQUIP", new Vector2(100f, 20f), () =>
                {
                    if (selected.id == "training_blade") WorldServices.EquipBlade();
                    else WorldSave.Equip(selected.equipSlot, selected.id);
                    RefreshBag();
                }, "UI_Icon_Equipment");
                equip.interactable = have > 0 && !on;
                Corner(equip, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 8f));
                Note(detail.transform, "Weapon bonus is not applied yet.", -68f, Pal.PurpleD);
            }
        }

        void BagHero(RectTransform body)
        {
            var hero = Hero();
            var health = hero != null ? hero.GetComponent<Health>() : null;
            var cls = hero != null ? hero.GetComponent<ClassCombat>() : null;
            string className = cls != null && !string.IsNullOrEmpty(cls.IconClassId) ? cls.IconClassId.ToUpperInvariant() : "AREN";
            var frame = UiKit.Panel(body, "Portrait", "UI_PortraitFrame");
            UiKit.Place(frame, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -20f), new Vector2(38f, 38f));
            var back = UiKit.Panel(frame.transform, "Back", "UI_PortraitBack");
            back.transform.SetAsFirstSibling();
            UiKit.Place(back, UiKit.Center, UiKit.Center, Vector2.zero, new Vector2(32f, 32f));
            // Class emblem: the class's own basic-attack icon, same as the HUD hero block.
            var icons = ClassUiIcons.Active;
            string classId = cls != null ? cls.IconClassId : null;
            var emblem = UiKit.Icon(frame.transform, "UI_Icon_Attack", UiKit.Center, Vector2.zero, 26f);
            emblem.preserveAspect = true;
            Sprite classIcon = icons != null && !string.IsNullOrEmpty(classId) ? icons.Skill(classId, SkillId.Sword) : null;
            if (classIcon != null) emblem.sprite = classIcon;
            var badge = UiKit.Panel(frame.transform, "Level", "UI_LevelBadge");
            UiKit.Place(badge, new Vector2(1f, 0f), UiKit.Center, new Vector2(-2f, 2f), new Vector2(16f, 16f));
            var lv = UiKit.Label(badge.transform, "Lv", WorldSave.Level.ToString(), 8, Pal.GoldL, TextAnchor.MiddleCenter);
            UiKit.Fill(lv);
            Line(body, className, new Vector2(46f, -24f), Pal.GoldL);
            Line(body, "LEVEL " + WorldSave.Level, new Vector2(46f, -38f), Pal.TextBlue);
            int step = Mathf.Max(1, WorldCatalog.ExpPerLevel);
            var exp = UiKit.Bar(body, "Exp", "EXP", 150f, true, false);
            UiKit.Place(exp, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(46f, -52f), new Vector2(150f, 6f));
            exp.Set(WorldSave.Exp % step, step, false);
            Line(body, "EXP " + (WorldSave.Exp % step) + "/" + step + "  NEXT " + WorldSave.ExpToNext, new Vector2(46f, -62f), Pal.TextMute);
            var hp = UiKit.Bar(body, "Hp", "HP", 200f);
            UiKit.Place(hp, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -82f), new Vector2(200f, 12f));
            hp.Set(health != null ? health.CurrentHp : 0, health != null ? health.MaxHp : 1);
            Line(body, "COINS  " + WorldSave.Coins, new Vector2(0f, -102f), Pal.GoldL);

            // Equipment (P15 / L17): weapon slot is live, the rest are concept.
            Line(body, "EQUIPMENT", new Vector2(0f, -122f), Pal.GoldL);
            string[] slots = { "weapon", "head", "body", "off", "feet", "trinket" };
            string[] ghosts = { "UI_Equip_Weapon_Ghost", "UI_Equip_Helmet_Ghost", "UI_Equip_Armor_Ghost", "UI_Equip_Shield_Ghost", "UI_Equip_Boots_Ghost", "UI_Equip_Ring_Ghost" };
            for (int i = 0; i < slots.Length; i++)
            {
                bool live = i == 0;
                string equipped = live ? WorldSave.Equipped("weapon") : "";
                var s = UiKit.Panel(body, "Equip_" + slots[i], live ? (string.IsNullOrEmpty(equipped) ? "UI_Equip_Slot" : "UI_Equip_Slot_Selected") : "UI_Equip_Slot_Locked");
                UiKit.Place(s, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(i * 30f, -136f), new Vector2(26f, 26f));
                UiKit.Icon(s.transform, string.IsNullOrEmpty(equipped) ? ghosts[i] : UiKit.ItemIcon(equipped), UiKit.Center, Vector2.zero);
            }
            UiKit.ConceptTag(body, "ONLY WEAPON SLOT IS LIVE", new Vector2(0f, 1f), new Vector2(100f, -172f));
        }

        static string KindName(ItemKind kind)
        {
            switch (kind)
            {
                case ItemKind.Resource: return "RESOURCE";
                case ItemKind.Consumable: return "CONSUMABLE";
                case ItemKind.Equipment: return "EQUIPMENT";
                case ItemKind.Quest: return "QUEST ITEM";
                default: return kind.ToString().ToUpperInvariant();
            }
        }

        static Text Line(Transform parent, string text, Vector2 posPx, Color color)
        {
            var t = UiKit.Label(parent, "Text", text, 8, color, TextAnchor.MiddleLeft, color != Pal.TextDark && color != Pal.WoodM);
            UiKit.Place(t, new Vector2(0f, 1f), new Vector2(0f, 1f), posPx, new Vector2(200f, 10f));
            return t;
        }

        static void Note(Transform parent, string text, float topPx, Color color)
        {
            var t = UiKit.Label(parent, "Note", text, 8, color, TextAnchor.UpperLeft, false);
            UiKit.Place(t, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(8f, topPx), new Vector2(150f, 22f));
        }

        static void Corner(Component c, Vector2 anchor, Vector2 pivot, Vector2 posPx)
        {
            var layout = c.GetComponent<UiLayout>();
            layout.Both(UiLayout.Spec.At(anchor, pivot, posPx, layout.landscape.size));
        }

        static Text NewText(Transform parent, string name, Vector2 anchor, Vector2 size, int font)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.sizeDelta = size;
            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.fontSize = font;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            return text;
        }

        static Button NewButton(Transform parent, string name, Vector2 anchor, string label, UnityEngine.Events.UnityAction click)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.sizeDelta = new Vector2(220f, 40f);
            var image = go.AddComponent<Image>();
            image.color = new Color(0.45f, 0.16f, 0.16f, 1f);
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(click);
            UiKit.Dress(button, "Primary");
            var text = NewText(go.transform, "Label", new Vector2(0.5f, 0.5f), new Vector2(200f, 36f), 16);
            text.text = label;
            return button;
        }

        WorldInteractable Nearest(Transform hero)
        {
            if (hero == null || _root == null || !_root.activeSelf) return null;
            WorldInteractable best = null;
            float bestD = float.MaxValue;
            var all = _root.GetComponentsInChildren<WorldInteractable>(false);
            for (int i = 0; i < all.Length; i++)
            {
                if (!all[i].isActiveAndEnabled || !all[i].InRange(hero.position)) continue;
                float d = ((Vector2)all[i].transform.position - (Vector2)hero.position).sqrMagnitude;
                if (d < bestD)
                {
                    bestD = d;
                    best = all[i];
                }
            }
            return best;
        }

        static Transform Hero()
        {
            var go = GameObject.FindGameObjectWithTag("Player");
            return go != null ? go.transform : null;
        }

        static void PlaceHero(Vector2 spawn)
        {
            var hero = Hero();
            if (hero == null) return;
            var rb = hero.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.position = spawn;
            }
            else hero.position = spawn;
        }

        static ZoneLayout Layout(WorldZone zone)
        {
            if (WorldFoundation.TryLayout(zone, out var extra)) return extra;
            if (zone == WorldZone.Training) return WorldCatalog.Training;
            if (zone == WorldZone.Resource) return WorldCatalog.Resource;
            if (zone == WorldZone.Farm) return WorldCatalog.Farm;
            if (zone == WorldZone.Boss) return WorldCatalog.Boss;
            return WorldCatalog.Hub;
        }

        string ZoneHint()
        {
            string site = WorldSites.Hint(Current);
            if (!string.IsNullOrEmpty(site)) return site;
            if (Current == WorldZone.Hub) return "Village street. Gates are north. E talks. I opens the bag.";
            if (Current == WorldZone.Training) return "Training. EXP " + WorldSave.Exp + "  Lv " + WorldSave.Level;
            if (Current == WorldZone.Resource) return "Ore " + WorldSave.GetQty("ore") + "   Wood " + WorldSave.GetQty("wood");
            if (Current == WorldZone.Farm) return "Sprouts " + WorldSave.GetQty(WorldCatalog.TestCrop.itemId);
            if (Current == WorldZone.Boss) return Boss != null ? Boss.Status : "Boss ridge";
            return "";
        }

        static string InteractName()
        {
            string key = WorldSave.InteractBinding;
            if (string.IsNullOrEmpty(key)) return "E";
            return key.ToUpperInvariant();
        }

        static bool InteractPressed(Keyboard kb)
        {
            if (kb == null) return false;
            string key = WorldSave.InteractBinding;
            if (key == "f") return kb.fKey.wasPressedThisFrame;
            if (key == "g") return kb.gKey.wasPressedThisFrame;
            return kb.eKey.wasPressedThisFrame;
        }

        void SetPrompt(string text)
        {
            if (_prompt != null) _prompt.text = text;
        }
    }
}
