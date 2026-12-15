using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameplayPrototype
{
    /// <summary>
    /// Owned pets. Farm eggs and the yard dog stay on their own keys.
    /// One hatch transaction writes the egg count and the new pet together.
    /// Save row per pet: id,species,follow,owner,rarity,level,xp. Missing columns load as Common, level 1, xp 0.
    /// </summary>
    public static class Pets
    {
        public const string EggId = "mystery_pet_egg";
        public const string ShardId = "pet_egg_shard";
        public const string IntroQuest = "q_pet_intro";
        /// <summary>One local hero save, so every pet belongs to this owner.</summary>
        public const string LocalOwner = "player";

        const string ListKey = WorldCatalog.SavePrefix + "pet.list";
        const string ActiveKey = WorldCatalog.SavePrefix + "pet.active";
        const string NextKey = WorldCatalog.SavePrefix + "pet.next";

        static readonly string[] Pool = { "dog", "cat", "fox", "rabbit", "wolf", "dragon" };
        static readonly string[] Names = { "Dog", "Cat", "Fox", "Rabbit", "Wolf", "Baby Dragon" };
        static readonly string[] Sheets =
        {
            "Pet_Dog", "Pet_Cat", "Pet_Fox", "Pet_Rabbit", "Pet_Wolf", "Pet_BabyDragon"
        };
        static readonly Vector2 FeetPivot = new Vector2(0.5f, 0f);
        static readonly Vector2 MidPivot = new Vector2(0.5f, 0.5f);

        // Tuning. 1 tile = 1 world unit (16 px), same grid as HomeAnimals / HomeLand.
        const float Heel = 0.6f, HeelStart = 0.9f, HeelStop = 0.35f, HeelKeep = 0.5f, WarpDist = 12f, ReturnDist = 6f;
        const float FollowMul = 1.15f, CatchMul = 1.6f, Accel = 25f, Decel = 35f, EngageReach = 4f, BiteReach = 0.45f;
        const float BodyRadius = 0.2f, AnimIdle = 0.12f, XpShare = 0.5f, XpSaveEvery = 2f;
        const int MaxLevel = 20, ShardCost = 10, EggCap = 99;
        static readonly int[] BaseAtk = { 4, 3, 4, 2, 5, 6 };
        static readonly float[] RarityMul = { 1f, 1.3f, 1.7f, 2.2f, 2.8f, 3.6f };
        static readonly float[] AtkEvery = { 1.1f, 0.8f, 1f, 0.7f, 1.2f, 1.5f };
        static readonly float[] Detours = { 0f, 35f, -35f, 70f, -70f, 105f, -105f };

        enum Act { Follow, Engage, Return }

        struct Pet
        {
            public string id, species, owner;
            public bool follow;
            public int rarity, level, xp;
        }

        static readonly List<Pet> _pets = new();
        static bool _loaded, _lock, _catch, _stepping, _haveHeel, _xpDirty;
        static int _detourSign = 1;
        static float _xpAt;
        static Vector2 _vel, _heldHeel;
        static Transform _heroTf, _housingTf;
        static WorldZone _zoneCached = (WorldZone)(-1);
        static Act _act;
        static Health _foe;
        static float _swing;
        static PetCompanion _body;
        static readonly Dictionary<string, Sprite[,]> _sheets = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            _pets.Clear();
            _loaded = _lock = _catch = _stepping = _haveHeel = _xpDirty = false;
            _detourSign = 1;
            _xpAt = 0f;
            _vel = _heldHeel = Vector2.zero;
            _heroTf = _housingTf = null;
            _zoneCached = (WorldZone)(-1);
            _act = Act.Follow;
            _foe = null;
            _swing = 0f;
            _body = null;
            _sheets.Clear();
        }

        public static int Count { get { Load(); return _pets.Count; } }
        public static string ActiveId { get { Load(); return PlayerPrefs.GetString(ActiveKey, ""); } }
        public static bool HatchBusy => _lock;

        public static string SpeciesName(string species)
        {
            int i = System.Array.IndexOf(Pool, species);
            return i < 0 ? "Unknown" : Names[i];
        }

        public static bool Known(string species) => System.Array.IndexOf(Pool, species) >= 0;

        public static string IdAt(int i) { Load(); return (uint)i < (uint)_pets.Count ? _pets[i].id : ""; }
        public static string SpeciesAt(int i) { Load(); return (uint)i < (uint)_pets.Count ? _pets[i].species : ""; }
        public static bool FollowAt(int i) { Load(); return (uint)i < (uint)_pets.Count && _pets[i].follow; }
        public static int RarityAt(int i) { Load(); return (uint)i < (uint)_pets.Count ? _pets[i].rarity : 0; }
        public static int LevelAt(int i) { Load(); return (uint)i < (uint)_pets.Count ? _pets[i].level : 1; }
        public static int XpAt(int i) { Load(); return (uint)i < (uint)_pets.Count ? _pets[i].xp : 0; }
        public static int XpNeedAt(int i) { int level = LevelAt(i); return level >= MaxLevel ? 0 : XpNeed(level); }
        public static int AtkAt(int i)
        {
            Load();
            if ((uint)i >= (uint)_pets.Count) return 1;
            return Attack(_pets[i].species, _pets[i].rarity, _pets[i].level);
        }

        public static float IntervalAt(int i)
        {
            int n = System.Array.IndexOf(Pool, SpeciesAt(i));
            return n < 0 ? 1f : AtkEvery[n];
        }

        public static string RarityName(int rarity)
        {
            switch (Mathf.Clamp(rarity, 0, 5))
            {
                case 1: return "Rare";
                case 2: return "Epic";
                case 3: return "Legendary";
                case 4: return "Mythic";
                case 5: return "Supreme";
                default: return "Common";
            }
        }

        public static string StyleAt(int i)
        {
            string s = SpeciesAt(i);
            if (s == "dragon") return "Breath";
            if (s == "cat" || s == "fox") return "Claw";
            if (s == "rabbit") return "Stomp";
            return "Bite";
        }

        public static int XpNeed(int level) => 20 + 10 * Mathf.Max(1, level);

        /// <summary>0–999. Common 60, Rare 30, Epic 6, Legendary 2.5, Mythic 1, Supreme 0.5.</summary>
        public static int RarityFromRoll(int roll0to999)
        {
            if (roll0to999 < 600) return 0;
            if (roll0to999 < 900) return 1;
            if (roll0to999 < 960) return 2;
            if (roll0to999 < 985) return 3;
            return roll0to999 < 995 ? 4 : 5;
        }

        /// <summary>Adds XP and carries the overflow into later levels. Level 20 keeps no extra XP.</summary>
        public static bool ApplyXp(ref int level, ref int xp, int gain)
        {
            if (gain <= 0) return false;
            if (level < 1) level = 1;
            if (level >= MaxLevel) { xp = 0; return false; }
            xp += gain;
            bool up = false;
            while (level < MaxLevel && xp >= XpNeed(level))
            {
                xp -= XpNeed(level);
                level++;
                up = true;
            }
            if (level >= MaxLevel) xp = 0;
            return up;
        }

        public static int Attack(string species, int rarity, int level)
        {
            int s = System.Array.IndexOf(Pool, species);
            if (s < 0) s = 0;
            int r = Mathf.Clamp(rarity, 0, 5);
            int lv = Mathf.Clamp(level < 1 ? 1 : level, 1, MaxLevel);
            int atk = Mathf.RoundToInt(BaseAtk[s] * RarityMul[r] * (1f + 0.08f * (lv - 1)));
            return Mathf.Max(1, atk);
        }

        /// <summary>Extra damage from rarity, in percent. Common is 0.</summary>
        public static int RarityBonusPercent(int rarity)
        {
            int r = Mathf.Clamp(rarity, 0, RarityMul.Length - 1);
            return Mathf.RoundToInt((RarityMul[r] - 1f) * 100f);
        }

        public static Color TierColor(int rarity)
        {
            switch (Mathf.Clamp(rarity, 0, 5))
            {
                case 5: return new Color(1f, 0.961f, 0.749f);
                case 4: return new Color(0.902f, 0.349f, 0.420f);
                case 3: return new Color(0.949f, 0.722f, 0.278f);
                case 2: return new Color(0.788f, 0.604f, 0.949f);
                case 1: return new Color(0.369f, 0.816f, 0.878f);
                default: return new Color(0.682f, 0.714f, 0.784f);
            }
        }

        public const float SparkEvery = 0.35f, SparkLife = 0.30f, MoteEvery = 0.40f, MoteLife = 0.60f;
        public const int SparkMax = 3, MoteMax = 4;

        /// <summary>0 at the dim end of the pulse, 1 at the bright end. Epic stays at 1.</summary>
        public static float AuraPulse(int rarity, float time)
        {
            float period = rarity == 3 ? 1.6f : rarity == 4 ? 0.9f : rarity == 5 ? 1.2f : 0f;
            if (period <= 0f) return 1f;
            return Mathf.SmoothStep(0f, 1f, Mathf.PingPong(time / period * 2f, 1f));
        }

        /// <summary>Rim tint for this moment. Common and Rare have no rim.</summary>
        public static bool AuraTint(int rarity, float pulse01, out Color color)
        {
            color = TierColor(rarity);
            if (rarity < 2) return false;
            float lo = 1f, hi = 1f;
            Color peak = color;
            if (rarity == 3) { lo = 0.55f; hi = 1f; }
            else if (rarity == 4) { lo = 0.5f; hi = 1f; peak = new Color(1f, 112f / 255f, 128f / 255f); }
            else if (rarity == 5) { lo = 0.75f; hi = 1f; peak = Color.white; }
            color = Color.Lerp(color, peak, pulse01);
            color.a = Mathf.Lerp(lo, hi, pulse01);
            return true;
        }

        /// <summary>World units from the feet to 2 px above the 20 px walk cell.</summary>
        public static float NameLift(float scale) => (22f / 16f) * scale;

        public static void ReadProgress(string[] columns, out int rarity, out int level, out int xp)
        {
            rarity = columns != null && columns.Length > 4 && int.TryParse(columns[4], out int r) ? Mathf.Clamp(r, 0, 5) : 0;
            level = columns != null && columns.Length > 5 && int.TryParse(columns[5], out int lv) ? Mathf.Clamp(lv, 1, MaxLevel) : 1;
            xp = columns != null && columns.Length > 6 && int.TryParse(columns[6], out int x) ? Mathf.Max(0, x) : 0;
            if (level >= MaxLevel) xp = 0;
        }

        public static string SacrificeBlock(bool missing, bool active, int rarity, bool busy, bool combat)
        {
            if (busy) return "Hatch in progress";
            if (missing) return "No pet";
            if (active) return "Recall first";
            if (rarity != 0) return "Only Common";
            if (combat) return "In combat";
            return "";
        }

        public static string CombinePlan(int shards, int eggs, out int shardsAfter, out int eggsAfter)
        {
            shardsAfter = shards;
            eggsAfter = eggs;
            if (shards < ShardCost) return "Need 10 shards";
            if (eggs >= EggCap) return "Egg bag full";
            shardsAfter = shards - ShardCost;
            eggsAfter = eggs + 1;
            return "";
        }
        public static string OwnerAt(int i) { Load(); return (uint)i < (uint)_pets.Count ? _pets[i].owner : ""; }
        public static int IndexOf(string id) { Load(); return Index(id); }
        public static bool IsActive(string id) => !string.IsNullOrEmpty(id) && id == ActiveId;

        /// <summary>Species sheet, sliced like the farm dog: 6 x 3 cells of 24 x 20, feet pivot.</summary>
        public static Sprite[,] FramesFor(string species)
        {
            int i = System.Array.IndexOf(Pool, species);
            if (i < 0) return FarmArt.Dog;
            if (_sheets.TryGetValue(Sheets[i], out var cached) && cached != null) return cached;
            var grid = FarmArt.Grid(Sheets[i], 6, 3, 24, 20, FeetPivot);
            if (grid == null) return FarmArt.Dog;
            _sheets[Sheets[i]] = grid;
            return grid;
        }

        /// <summary>Attack sheet: 4 x 3 cells of 32 x 24, feet at the bottom center. Damage lands on column 2.</summary>
        public static Sprite[,] AttackFrames(string species)
        {
            string file = species == "dragon" ? "Pet_BabyDragon_Attack" : "Pet_" + Cap(species) + "_Attack";
            return FarmArt.Grid(file, 4, 3, 32, 24, FeetPivot);
        }

        static string Cap(string species)
        {
            if (string.IsNullOrEmpty(species)) return "Dog";
            return char.ToUpperInvariant(species[0]) + species.Substring(1);
        }

        public static Sprite[,] Frames => FramesFor("dog");

        public static Sprite Portrait(string species)
        {
            int i = System.Array.IndexOf(Pool, species);
            if (i < 0) return FarmArt.Cell(FarmArt.Dog, 0, 4);
            var face = FarmArt.Cell(FarmArt.Grid(Sheets[i] + "_Portrait", 1, 1, 24, 24, MidPivot), 0, 0);
            return face != null ? face : FarmArt.Cell(FramesFor(species), 0, 4);
        }

        /// <summary>Hatch sheet, one row of 7 cells, 48 x 64, feet pivot. 0 idle … 6 open.</summary>
        public static Sprite EggFrame(int index)
        {
            var grid = FarmArt.Grid("Pet_Egg_Hatch_Sheet", 7, 1, 48, 64, FeetPivot);
            return FarmArt.Cell(grid, 0, index);
        }

        public static string CanHatch()
        {
            if (_lock) return "Hatch in progress";
            if (Pool.Length == 0) return "No pet species";
            var nav = WorldNavigator.Instance;
            if (nav == null || nav.Current == WorldZone.None) return "Not here";
            var hero = GameObject.FindGameObjectWithTag("Player");
            var health = hero != null ? hero.GetComponent<Health>() : null;
            if (health == null || health.IsDead) return "Hero is down";
            var gate = GameplayClock.CheckOutOfCombat();
            if (gate != Deny.None) return GameplayClock.DenyText(gate);
            if (WorldSave.GetQty(EggId) < 1) return "No egg";
            return "";
        }

        /// <summary>Consumes one egg and adds one pet in one journaled write. Memory changes only after the commit.</summary>
        public static bool Hatch(out string petId, out string species)
        {
            petId = species = "";
            string why = CanHatch();
            if (why.Length > 0) return WorldServices.Fail(why);
            _lock = true;
            bool done = false;
            try
            {
                Load();
                int eggs = WorldSave.GetQty(EggId);
                if (eggs < 1) return WorldServices.Fail("No egg");
                species = Pool[Random.Range(0, Pool.Length)];
                int rarity = RarityFromRoll(Random.Range(0, 1000));
                int n = Mathf.Max(1, PlayerPrefs.GetInt(NextKey, 1));
                while (Index("p" + n) >= 0) n++;
                petId = "p" + n;
                var row = new Pet { id = petId, species = species, owner = LocalOwner, follow = true, rarity = rarity, level = 1, xp = 0 };
                _pets.Add(row);
                string list = Encode();
                _pets.RemoveAt(_pets.Count - 1);
                bool summon = string.IsNullOrEmpty(ActiveId) && SafeSpot(out _);
                var tx = WorldTx.Begin()
                    .SetInt(WorldSave.KeyItem(EggId), eggs - 1)
                    .SetString(ListKey, list)
                    .SetInt(NextKey, n + 1);
                if (summon) tx.SetString(ActiveKey, petId);
                tx.Commit();
                _pets.Add(row);
                done = true;
                if (summon) Appear();
                return WorldServices.Ok("Hatched " + SpeciesName(species));
            }
            finally
            {
                if (!done) _loaded = false;
                _lock = false;
            }
        }

        /// <summary>Makes this pet the one companion. A different active pet is replaced on the same body.</summary>
        public static bool Summon(string id)
        {
            Load();
            int i = Index(id);
            if (i < 0) return WorldServices.Fail("No pet");
            if (!Known(_pets[i].species)) return WorldServices.Fail("Unknown species");
            if (IsActive(id)) return WorldServices.Ok("Already with you");
            if (!WithHero(out bool dungeon)) return WorldServices.Fail("Not here");
            if (!SafeSpot(out _) && !dungeon) return WorldServices.Fail("No safe spot");
            var p = _pets[i];
            p.follow = true;
            _pets[i] = p;
            WorldTx.Begin().SetString(ActiveKey, id).SetString(ListKey, Encode()).Commit();
            PetSkillCaster.Reset();
            Appear();
            return WorldServices.Ok("Summoned " + SpeciesName(p.species));
        }

        public static bool Recall()
        {
            Load();
            if (string.IsNullOrEmpty(ActiveId)) return WorldServices.Fail("No active pet");
            WorldTx.Begin().SetString(ActiveKey, "").Commit();
            PetSkillCaster.Reset();
            if (_body != null) _body.gameObject.SetActive(false);
            return WorldServices.Ok("Recalled");
        }

        public static bool SetFollow(string id, bool follow)
        {
            Load();
            int i = Index(id);
            if (i < 0) return false;
            var p = _pets[i];
            p.follow = follow;
            _pets[i] = p;
            WorldTx.Begin().SetString(ListKey, Encode()).Commit();
            _catch = false;
            return true;
        }

        /// <summary>Active pet walks after the hero.</summary>
        public static bool Follow()
        {
            string id = ActiveId;
            int i = Index(id);
            if (i < 0) return WorldServices.Fail("No active pet");
            if (_pets[i].follow) return WorldServices.Ok("Already following");
            SetFollow(id, true);
            return WorldServices.Ok("Following");
        }

        /// <summary>Active pet holds its current spot.</summary>
        public static bool Stay()
        {
            string id = ActiveId;
            int i = Index(id);
            if (i < 0) return WorldServices.Fail("No active pet");
            if (!_pets[i].follow) return WorldServices.Ok("Already staying");
            SetFollow(id, false);
            return WorldServices.Ok("Staying");
        }

        /// <summary>A staying pet runs back to the hero. Same body, no new instance; not a recall.</summary>
        public static bool Call()
        {
            string id = ActiveId;
            int i = Index(id);
            if (i < 0) return WorldServices.Fail("No active pet");
            if (_pets[i].follow) return WorldServices.Fail("Already following");
            SetFollow(id, true);
            _catch = true;
            return WorldServices.Ok("Coming");
        }

        /// <summary>Places the one pet body beside the hero (zone change, summon, load). Never makes a second body.</summary>
        public static void Appear()
        {
            Load();
            _heroTf = null;
            _zoneCached = (WorldZone)(-1);
            _haveHeel = false;
            _vel = Vector2.zero;
            _act = Act.Follow;
            _foe = null;
            BindWorld();
            string id = ActiveId;
            int i = Index(id);
            bool withHero = WithHero(out bool dungeon);
            if (i < 0 || !Known(_pets[i].species) || !withHero || !PlaceSpot(dungeon, out Vector2 spot))
            {
                if (_body != null) _body.gameObject.SetActive(false);
                return;
            }
            if (_body == null)
            {
                var go = new GameObject("PetCompanion");
                _body = go.AddComponent<PetCompanion>();
            }
            _body.gameObject.SetActive(true);
            _body.Show(_pets[i].species, spot);
            _catch = false;
            HookCasts();
            if (_heroTf != null)
            {
                PetSkillCaster.Bind(_heroTf.gameObject);
                if (_heroTf.GetComponent<HeroAura>() == null) _heroTf.gameObject.AddComponent<HeroAura>();
                WatchHero(_heroTf);
            }
        }

        static bool _castHook;
        static Health _heroHp;

        static void HookCasts()
        {
            if (_castHook) return;
            _castHook = true;
            PetSkillCaster.Cast += OnPetCast;
        }

        static void OnPetCast(PetSkillDef d) => PetSkillCasts.Run(d, _body, _foe, _heroTf);

        static void WatchHero(Transform hero)
        {
            var hp = hero.GetComponent<Health>();
            if (hp == _heroHp) return;
            if (_heroHp != null) _heroHp.Died -= OnHeroDied;
            _heroHp = hp;
            if (_heroHp != null) _heroHp.Died += OnHeroDied;
        }

        static void OnHeroDied(Health hp) => PetSkillCaster.Reset();

        static void CastSkills(int i, float dt)
        {
            var hp = _heroTf != null ? _heroTf.GetComponent<Health>() : null;
            var ctx = new PetCastContext
            {
                species = _pets[i].species,
                rarity = _pets[i].rarity,
                inCombat = GameplayClock.CheckOutOfCombat() == Deny.InCombat,
                engaging = _act == Act.Engage && _foe != null && !_foe.IsDead,
                targetDistance = _foe != null && _body != null ? Vector2.Distance(_body.transform.position, _foe.transform.position) : 99f,
                heroHpFraction = hp != null ? hp.Normalized : 1f
            };
            if (_heroTf != null) PetSkillCaster.Bind(_heroTf.gameObject);
            PetSkillCaster.Tick(dt, ctx);
        }

        public static void Tick(float dt)
        {
            FlushXp(false);
            if (_body == null || !_body.gameObject.activeSelf) return;
            BindWorld();
            if (_heroTf == null) return;
            int i = Index(ActiveId);
            if (i < 0) { _body.gameObject.SetActive(false); return; }
            CastSkills(i, dt);
            Vector2 hero = _heroTf.position;
            Vector2 here = _body.transform.position;
            if (!_pets[i].follow)
            {
                _act = Act.Follow;
                _foe = null;
                _vel = Vector2.zero;
                _stepping = false;
                _body.Animate(Vector2.zero, 0f, HeroSpeed(), Vector2.zero);
                return;
            }

            Vector2 rawHeel = HeelPoint(hero);
            Vector2 heel = HoldHeel(rawHeel);
            if (Vector2.Distance(here, hero) > WarpDist && SafeSpot(rawHeel, out Vector2 warp))
            {
                _body.transform.position = warp;
                _vel = Vector2.zero;
                _heldHeel = warp;
                _haveHeel = true;
                here = warp;
            }

            Think(hero, here);
            Vector2 goal = _act == Act.Engage && _foe != null ? (Vector2)_foe.transform.position : heel;
            float speed = (_act == Act.Follow && !_catch) ? HeroSpeed() * FollowMul : HeroSpeed() * CatchMul;
            float gap = Vector2.Distance(here, goal);
            bool melee = _pets[i].species != "dragon";
            bool inRange = _act == Act.Engage && _foe != null && gap <= RangeOf(_pets[i].species);
            bool onTarget = _act == Act.Engage && _foe != null && gap <= (melee ? BiteReach : RangeOf(_pets[i].species));
            bool go;
            if (_act == Act.Engage) go = !onTarget;
            else
            {
                if (!_stepping && gap > HeelStart) _stepping = true;
                else if (_stepping && gap < HeelStop) _stepping = false;
                go = _stepping;
                if (_act == Act.Return && gap < HeelStop) { _act = Act.Follow; _catch = false; _stepping = false; go = false; }
            }

            Vector2 look = _act == Act.Engage && _foe != null ? (Vector2)_foe.transform.position - here : Vector2.zero;
            if (inRange || (_body != null && _body.Attacking)) Strike(i, look, dt);
            Move(_body.transform.position, goal, speed, dt, go, look);
        }

        static void Think(Vector2 hero, Vector2 here)
        {
            bool home = _zoneCached == WorldZone.Housing;
            bool combat = GameplayClock.CheckOutOfCombat() == Deny.InCombat;
            var health = _heroTf != null ? _heroTf.GetComponent<Health>() : null;
            bool dead = health != null && health.IsDead;
            bool far = Vector2.Distance(here, hero) > ReturnDist;
            if (_act == Act.Engage && (dead || home || !combat || far || _foe == null || _foe.IsDead))
            {
                if (!dead && !home && combat && !far)
                {
                    var next = PickFoe(hero);
                    if (next != null) { _foe = next; return; }
                }
                _foe = null;
                _act = Act.Return;
            }
            if (_act == Act.Follow && _catch) _act = Act.Return;
            if (_act != Act.Engage && !home && !dead && combat && !far)
            {
                var foe = PickFoe(hero);
                if (foe != null) { _foe = foe; _act = Act.Engage; }
            }
        }

        static Health PickFoe(Vector2 hero)
        {
            if (_heroTf == null) return null;
            var combat = _heroTf.GetComponent<PlayerCombat>();
            if (combat == null) return null;
            return CombatTargeting.LockedOrNearest(combat.StickyTarget, hero, EngageReach, combat.EnemyMask);
        }

        static void Strike(int i, Vector2 look, float dt)
        {
            if (_foe == null || _body == null || _foe.IsDead) return;
            int s = System.Array.IndexOf(Pool, _pets[i].species);
            if (s < 0) s = 0;
            Vector2 foeAt = _foe.transform.position;
            Vector2 dir = foeAt - (Vector2)_body.transform.position;
            if (dir.sqrMagnitude < 0.0001f) dir = look.sqrMagnitude > 0.0001f ? look : Vector2.right;
            if (_body.Attacking)
            {
                if (_pets[i].species != "dragon") StepOnto(foeAt, dt);
                _body.Aim(foeAt);
                if (_body.AdvanceAttack(dt) == 2)
                {
                    int dmg = Attack(_pets[i].species, _pets[i].rarity, _pets[i].level);
                    Vector2 hitDir = (foeAt - (Vector2)_body.transform.position);
                    if (hitDir.sqrMagnitude < 0.0001f) hitDir = dir;
                    if (_foe.TakeDamage(dmg, foeAt, hitDir.normalized * 0.5f) && _foe.LastDamageApplied > 0)
                        DamagePopup.Spawn((Vector3)foeAt + Vector3.up * 0.4f, _foe.LastDamageApplied, new Color(1f, 0.9f, 0.45f));
                }
                if (!_body.Attacking) _swing = AtkEvery[s];
                return;
            }
            _swing -= dt;
            if (_swing > 0f) return;
            _body.Aim(foeAt);
            _body.BeginAttack(dir);
        }

        /// <summary>Melee pets close onto the body before the bite, so the swing does not stop short.</summary>
        static void StepOnto(Vector2 foeAt, float dt)
        {
            Vector2 here = _body.transform.position;
            Vector2 to = foeAt - here;
            float dist = to.magnitude;
            if (dist <= BiteReach) return;
            float step = Mathf.Min(dist - BiteReach, HeroSpeed() * CatchMul * dt);
            if (step <= 0f) return;
            if (TryStep(here, to / dist, step, out Vector2 next))
                _body.transform.position = next;
        }

        static void Move(Vector2 here, Vector2 goal, float speed, float dt, bool go, Vector2 look)
        {
            Vector2 desired = Vector2.zero;
            if (go)
            {
                Vector2 to = goal - here;
                if (to.sqrMagnitude > 0.0001f) desired = to.normalized * speed;
            }
            float rate = desired.sqrMagnitude + 0.0001f >= _vel.sqrMagnitude ? Accel : Decel;
            _vel = Vector2.MoveTowards(_vel, desired, rate * dt);
            float heroSpeed = HeroSpeed();
            if (_vel.sqrMagnitude > 0.0001f && TryStep(here, _vel.normalized, _vel.magnitude * dt, out Vector2 next))
            {
                _body.transform.position = next;
                _body.Animate(next - here, _vel.magnitude, heroSpeed, look);
            }
            else
            {
                if (!go) _vel = Vector2.zero;
                _body.Animate(Vector2.zero, 0f, heroSpeed, look);
            }
        }

        public static void OnEnemyKilled(int exp)
        {
            if (exp <= 0) return;
            Load();
            int i = Index(ActiveId);
            if (i < 0) return;
            var p = _pets[i];
            if (p.level >= MaxLevel) return;
            int gain = Mathf.FloorToInt(exp * XpShare);
            if (gain <= 0) return;
            bool up = ApplyXp(ref p.level, ref p.xp, gain);
            _pets[i] = p;
            _xpDirty = true;
            if (up) FlushXp(true);
        }

        static void FlushXp(bool force)
        {
            if (!_xpDirty) return;
            if (!force && Time.unscaledTime < _xpAt + XpSaveEvery) return;
            Load();
            WorldTx.Begin().SetString(ListKey, Encode()).Commit();
            _xpDirty = false;
            _xpAt = Time.unscaledTime;
        }

        public static string CanSacrifice(string id)
        {
            Load();
            int i = Index(id);
            bool combat = GameplayClock.CheckOutOfCombat() == Deny.InCombat;
            return SacrificeBlock(i < 0, i >= 0 && IsActive(id), i >= 0 ? _pets[i].rarity : 0, _lock, combat);
        }

        public static bool Sacrifice(string id)
        {
            string why = CanSacrifice(id);
            if (why.Length > 0) return WorldServices.Fail(why);
            _lock = true;
            bool done = false;
            try
            {
                Load();
                int i = Index(id);
                if (i < 0) return WorldServices.Fail("No pet");
                var row = _pets[i];
                _pets.RemoveAt(i);
                string list = Encode();
                _pets.Insert(i, row);
                int shards = WorldSave.GetQty(ShardId) + 1;
                WorldTx.Begin().SetString(ListKey, list).SetInt(WorldSave.KeyItem(ShardId), shards).Commit();
                _pets.RemoveAt(i);
                done = true;
                return WorldServices.Ok("Sacrificed");
            }
            finally
            {
                if (!done) _loaded = false;
                _lock = false;
            }
        }

        public static string CanCombine()
        {
            if (_lock) return "Hatch in progress";
            return CombinePlan(WorldSave.GetQty(ShardId), WorldSave.GetQty(EggId), out _, out _);
        }

        public static bool Combine()
        {
            if (_lock) return WorldServices.Fail("Hatch in progress");
            _lock = true;
            try
            {
                string why = CombinePlan(WorldSave.GetQty(ShardId), WorldSave.GetQty(EggId), out int shards, out int eggs);
                if (why.Length > 0) return WorldServices.Fail(why);
                WorldTx.Begin()
                    .SetInt(WorldSave.KeyItem(ShardId), shards)
                    .SetInt(WorldSave.KeyItem(EggId), eggs)
                    .Commit();
                return WorldServices.Ok("Combined");
            }
            finally
            {
                _lock = false;
            }
        }

        /// <summary>Straight step, else the nearest detour angle that stays legal. Keeps the last detour side to avoid jitter.</summary>
        static bool TryStep(Vector2 from, Vector2 dir, float len, out Vector2 next)
        {
            for (int k = 0; k < Detours.Length; k++)
            {
                float a = Detours[k] * _detourSign;
                next = from + Rotate(dir, a) * len;
                if (!Legal(next)) continue;
                if (a != 0f) _detourSign = a > 0f ? 1 : -1;
                return true;
            }
            next = from;
            return false;
        }

        static Vector2 Rotate(Vector2 v, float deg)
        {
            float r = deg * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
            return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
        }

        static int Index(string id)
        {
            if (string.IsNullOrEmpty(id)) return -1;
            for (int i = 0; i < _pets.Count; i++)
                if (_pets[i].id == id) return i;
            return -1;
        }

        static void Load()
        {
            if (_loaded) return;
            _loaded = true;
            _pets.Clear();
            var seen = new HashSet<string>();
            string raw = PlayerPrefs.GetString(ListKey, "");
            if (!string.IsNullOrEmpty(raw))
            {
                string[] rows = raw.Split(';');
                for (int i = 0; i < rows.Length; i++)
                {
                    if (rows[i].Length == 0) continue;
                    string[] c = rows[i].Split(',');
                    if (c.Length < 2 || c[0].Length == 0 || !seen.Add(c[0])) continue;
                    ReadProgress(c, out int rarity, out int level, out int xp);
                    _pets.Add(new Pet
                    {
                        id = c[0],
                        species = c[1],
                        follow = c.Length < 3 || c[2] != "0",
                        owner = c.Length >= 4 && c[3].Length > 0 ? c[3] : LocalOwner,
                        rarity = rarity,
                        level = level,
                        xp = xp
                    });
                }
            }
            string active = PlayerPrefs.GetString(ActiveKey, "");
            if (active.Length > 0 && Index(active) < 0)
                PlayerPrefs.SetString(ActiveKey, "");
        }

        static string Encode()
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < _pets.Count; i++)
            {
                if (i > 0) sb.Append(';');
                sb.Append(_pets[i].id).Append(',').Append(_pets[i].species).Append(',').Append(_pets[i].follow ? "1" : "0")
                  .Append(',').Append(string.IsNullOrEmpty(_pets[i].owner) ? LocalOwner : _pets[i].owner)
                  .Append(',').Append(_pets[i].rarity).Append(',').Append(_pets[i].level).Append(',').Append(_pets[i].xp);
            }
            return sb.ToString();
        }

        /// <summary>World zones, or a dungeon run. The main menu also uses zone None, so it stays out.</summary>
        static bool WithHero(out bool dungeon)
        {
            dungeon = false;
            var flow = LevelFlow.Instance;
            if (flow != null)
            {
                var state = flow.State;
                dungeon = state == LevelState.Preparing || state == LevelState.Playing || state == LevelState.WaveTransition
                    || state == LevelState.Paused || state == LevelState.Victory || state == LevelState.GameOver;
            }
            var nav = WorldNavigator.Instance;
            return dungeon || (nav != null && nav.Current != WorldZone.None);
        }

        static bool PlaceSpot(bool dungeon, out Vector2 spot)
        {
            if (SafeSpot(out spot)) return true;
            if (!dungeon || _heroTf == null) return false;
            spot = _heroTf.position;
            return true;
        }

        static void BindWorld()
        {
            var nav = WorldNavigator.Instance;
            var zone = nav != null ? nav.Current : WorldZone.None;
            if (_heroTf == null)
            {
                var hero = GameObject.FindGameObjectWithTag("Player");
                if (hero != null) _heroTf = hero.transform;
            }
            if (zone == _zoneCached) return;
            _zoneCached = zone;
            var housing = GameObject.Find("zone_housing");
            _housingTf = housing != null ? housing.transform : null;
            _haveHeel = false;
        }

        static float HeroSpeed()
        {
            var move = _heroTf != null ? _heroTf.GetComponent<PlayerMovement>() : null;
            if (move == null) return 4.5f;
            return Mathf.Max(0.1f, move.MoveSpeed * move.SpeedMultiplier);
        }

        static float RangeOf(string species) => species == "dragon" ? 2.5f : 0.9f;

        static Vector2 HeelPoint(Vector2 hero)
        {
            Vector2 facing = Vector2.down;
            var visual = _heroTf != null ? _heroTf.GetComponent<PlayerVisual>() : null;
            if (visual != null) facing = visual.Facing;
            if (facing.sqrMagnitude < 0.0001f) facing = Vector2.down;
            return hero - facing.normalized * Heel;
        }

        static Vector2 HoldHeel(Vector2 raw)
        {
            if (_haveHeel && (raw - _heldHeel).sqrMagnitude < HeelKeep * HeelKeep) return _heldHeel;
            if (!SafeSpot(raw, out Vector2 safe)) return raw;
            _heldHeel = safe;
            _haveHeel = true;
            return safe;
        }

        static bool SafeSpot(out Vector2 world)
        {
            BindWorld();
            Vector2 hero = _heroTf != null ? (Vector2)_heroTf.position : Vector2.zero;
            return SafeSpot(HeelPoint(hero), out world);
        }

        static bool SafeSpot(Vector2 want, out Vector2 world)
        {
            world = want;
            if (Legal(want)) return true;
            for (int r = 1; r <= 8; r++)
            {
                float dist = r * 0.35f;
                for (int a = 0; a < 8; a++)
                {
                    float rad = a * (Mathf.PI * 2f / 8f);
                    Vector2 q = want + new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * dist;
                    if (!Legal(q)) continue;
                    world = q;
                    return true;
                }
            }
            return false;
        }

        /// <summary>No solid collider, no Water/Lava volume, and inside the housing walls when that zone is up.</summary>
        static bool Legal(Vector2 world)
        {
            var hazards = HazardVolume.Active;
            for (int i = 0; i < hazards.Count; i++)
                if (hazards[i] != null && hazards[i].Contains(world)) return false;
            if (HomeAnimals.Blocked(world, BodyRadius, false)) return false;
            if (_housingTf == null || !_housingTf.gameObject.activeInHierarchy) return true;
            Vector2 local = _housingTf.InverseTransformPoint(world);
            const float pad = 0.75f;
            if (!HomeAnimals.InWalls(local)) return false;
            if (HomeAnimals.InGarden(local, 0.2f) || HomeAnimals.InHouse(local) || HomeAnimals.InCoop(local)) return false;
            if (HomeAnimals.InPond(local, pad) || HomeLand.InWater(local)) return false;
            if (HomeLand.InWater(local + new Vector2(pad, 0.15f)) || HomeLand.InWater(local + new Vector2(-pad, 0.15f))) return false;
            return true;
        }

        /// <summary>Species sheets are already colored, so the body stays untinted.</summary>
        public static Color Tint(string species) => Color.white;
    }

    /// <summary>One pet body. Sheet rows: 0 down, 1 up, 2 side; cols 0-3 walk, 4-5 sit. Dragon walk is flight.</summary>
    public class PetCompanion : MonoBehaviour
    {
        const float SitFps = 4f, SitAfter = 1.5f;
        SpriteRenderer _sr, _shadow;
        string _species;
        Sprite[,] _frames;
        int _row = 2;
        bool _left;
        float _walk, _idle, _faceLock;
        float _atkT = -1f;
        int _atkMark;
        Vector2 _atkDir, _fxGoal;
        SpriteRenderer _fx;
        int _fxRow;
        float _fxT;
        bool _fxOn;
        SpriteRenderer _rim;
        Sprite[,] _auraWalk, _auraAtk;
        bool _auraReady;
        int _col;
        Text _name;
        int _nameLv = -1;
        string _nameSpecies;
        Transform _bits;
        readonly Bit[] _motes = new Bit[4];
        float _spawn;

        sealed class Bit
        {
            public SpriteRenderer sr;
            public float age, life, step;
            public int frames;
            public Vector2 from, to;
            public bool on;
        }

        public void Show(string species, Vector2 world)
        {
            if (_sr == null) _sr = gameObject.AddComponent<SpriteRenderer>();
            if (GetComponent<SpriteSorter>() == null) gameObject.AddComponent<SpriteSorter>();
            _species = species;
            _frames = Pets.FramesFor(species);
            var s = Pets.Portrait(species);
            _sr.sprite = s != null ? s : ProceduralSprites.Pixel;
            _sr.color = Color.white;
            transform.localScale = s != null ? new Vector3(0.8f, 0.8f, 1f) : new Vector3(0.45f, 0.45f, 1f);
            transform.position = world;
            gameObject.name = "Pet_" + species;
            _row = 2;
            _idle = 1f;
            _atkT = -1f;
            _fxOn = false;
            if (_fx != null) _fx.enabled = false;
            EnsureShadow();
            _auraWalk = _auraAtk = null;
            _auraReady = false;
            _nameLv = -1;
            _nameSpecies = null;
            _spawn = 0f;
            ClearBits();
        }

        void EnsureShadow()
        {
            if (_species != "dragon")
            {
                if (_shadow != null) _shadow.enabled = false;
                return;
            }
            if (_shadow == null)
            {
                var go = new GameObject("GroundShadow");
                go.transform.SetParent(transform, false);
                go.transform.localPosition = new Vector3(0f, 0.06f, 0f);
                _shadow = go.AddComponent<SpriteRenderer>();
                _shadow.sprite = FarmArt.Cell(FarmArt.Grid("Pet_GroundShadow", 1, 1, 12, 5, new Vector2(0.5f, 0.5f)), 0, 0);
                _shadow.color = Color.white;
            }
            _shadow.enabled = true;
        }

        public bool Attacking => _atkT >= 0f;

        public void Aim(Vector2 world) { _fxGoal = world; }

        public void BeginAttack(Vector2 dir)
        {
            _atkDir = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
            _atkT = 0f;
            _atkMark = 0;
            bool side = Mathf.Abs(_atkDir.y) <= Mathf.Abs(_atkDir.x) * 1.4f;
            if (side) _left = _atkDir.x < 0f;
            _row = side ? 2 : (_atkDir.y > 0f ? 1 : 0);
            PaintAttack(0);
        }

        /// <summary>2 = the hit frame (apply damage once). 1 = the clip finished.</summary>
        public int AdvanceAttack(float dt)
        {
            if (_atkT < 0f) return 0;
            _atkT += dt;
            int col = _atkT < 0.10f ? 0 : _atkT < 0.18f ? 1 : _atkT < 0.28f ? 2 : _atkT < 0.40f ? 3 : -1;
            if (col < 0)
            {
                _atkT = -1f;
                return 1;
            }
            PaintAttack(col);
            int hit = 0;
            if (col >= 2 && _atkMark < 2)
            {
                _atkMark = 2;
                hit = 2;
                StartFx(_species == "dragon" ? -1 : 0);
            }
            if (col >= 3 && _species == "wolf" && _atkMark < 3)
            {
                _atkMark = 3;
                StartFx(2);
            }
            return hit;
        }

        void PaintAttack(int col)
        {
            var s = FarmArt.Cell(Pets.AttackFrames(_species), _row, col);
            if (s != null && _sr != null) _sr.sprite = s;
            if (_sr != null) _sr.flipX = _row == 2 && _left;
            _col = col;
            if (_shadow != null) _shadow.enabled = _species == "dragon";
        }

        void StartFx(int row)
        {
            if (row == 0 && _species != "dog" && _species != "wolf")
                row = _species == "rabbit" ? 3 : 1;
            _fxRow = row;
            _fxT = 0f;
            _fxOn = true;
            if (_fx == null)
            {
                var go = new GameObject("PetHitFx");
                go.transform.SetParent(transform, false);
                _fx = go.AddComponent<SpriteRenderer>();
            }
            _fx.enabled = true;
            float s = Mathf.Abs(transform.localScale.x);
            if (s > 0.01f) _fx.transform.localScale = new Vector3(1f / s, 1f / s, 1f);
            TickFx(0f);
        }

        void TickFx(float dt)
        {
            if (!_fxOn || _fx == null) return;
            _fxT += dt;
            if (_fxRow < 0)
            {
                float u = Mathf.Clamp01(_fxT / 0.22f);
                Vector2 mouth = (Vector2)transform.position + new Vector2(_left ? -0.4f : 0.4f, 0.5f);
                _fx.transform.position = Vector2.Lerp(mouth, _fxGoal, u);
                int cell = u < 1f ? (int)(_fxT / 0.08f) % 2 : 2 + Mathf.Min(2, (int)((_fxT - 0.22f) / 0.07f));
                _fx.sprite = FarmArt.Cell(FarmArt.Grid("Pet_Dragon_Fire_Sheet", 5, 1, 24, 24, new Vector2(0.5f, 0.5f)), 0, cell);
                _fx.flipX = _left;
                if (_fxT >= 0.43f) _fxOn = _fx.enabled = false;
                PlaceFx();
                return;
            }
            int frame = (int)(_fxT / 0.06f);
            if (frame > 2) { _fxOn = _fx.enabled = false; return; }
            _fx.sprite = FarmArt.Cell(FarmArt.Grid("Pet_Hit_FX_Sheet", 3, 4, 16, 16, new Vector2(0.5f, 0.5f)), _fxRow, frame);
            _fx.flipX = false;
            _fx.transform.position = _fxRow == 3 ? transform.position : (Vector3)_fxGoal;
            PlaceFx();
        }

        void PlaceFx()
        {
            if (_fx == null) return;
            if (_sr != null) _fx.sortingLayerID = _sr.sortingLayerID;
            _fx.sortingOrder = KitVfx.OrderAt(_fx.transform.position, 60);
        }

        public void Animate(Vector2 moved, float speed, float heroSpeed, Vector2 look)
        {
            TickFx(Time.deltaTime);
            if (_atkT >= 0f) return;
            var frames = _frames;
            if (_sr == null || frames == null) return;
            Vector2 face = moved.sqrMagnitude > 1e-8f ? moved : look;
            bool walking = moved.sqrMagnitude > 1e-8f;
            if (walking) _idle = 0f;
            else _idle += Time.deltaTime;
            bool showWalk = walking || _idle < 0.12f;
            int col;
            if (showWalk && face.sqrMagnitude > 1e-8f)
            {
                bool side = Mathf.Abs(face.y) <= Mathf.Abs(face.x) * 1.4f;
                if (side) _left = face.x < 0f;
                if (Time.time >= _faceLock)
                {
                    int row = side ? 2 : (face.y > 0f ? 1 : 0);
                    bool axis = (row == 2) != (_row == 2);
                    if (axis) _faceLock = Time.time + 0.15f;
                    _row = row;
                }
                float fps = heroSpeed > 0.01f ? 8f * speed / heroSpeed : 8f;
                if (walking) _walk += Time.deltaTime * Mathf.Clamp(fps, 6f, 12f);
                col = (int)_walk % 4;
            }
            else
            {
                if (_idle >= SitAfter) { _row = 0; col = 4 + (int)(_idle * SitFps) % 2; }
                else col = 0;
            }
            var s = FarmArt.Cell(frames, _row, col);
            if (s != null) _sr.sprite = s;
            _sr.flipX = _row == 2 && _left;
            _col = col;
            if (_shadow != null) _shadow.enabled = _species == "dragon" && col < 4;
        }

        void LateUpdate()
        {
            if (_shadow != null && _sr != null) _shadow.sortingOrder = _sr.sortingOrder - 4;
            Pets.Tick(Time.deltaTime);
            Dress(Time.deltaTime);
        }

        void OnDisable()
        {
            if (_rim != null) _rim.enabled = false;
            if (_name != null) _name.gameObject.SetActive(false);
            ClearBits();
        }

        void OnDestroy()
        {
            if (_name != null) Destroy(_name.gameObject);
            if (_bits != null) Destroy(_bits.gameObject);
        }

        static string AuraFile(string species, bool attack)
        {
            string who = species == "dragon" ? "BabyDragon" : char.ToUpperInvariant(species[0]) + species.Substring(1);
            return "Pet_" + who + (attack ? "_Attack_Aura" : "_Aura");
        }

        void Dress(float dt)
        {
            int idx = Pets.IndexOf(Pets.ActiveId);
            int rarity = idx >= 0 ? Pets.RarityAt(idx) : 0;
            int level = idx >= 0 ? Pets.LevelAt(idx) : 1;
            bool attack = _atkT >= 0f;
            if (!_auraReady && _species != null)
            {
                _auraReady = true;
                _auraWalk = FarmArt.Grid(AuraFile(_species, false), 6, 3, 26, 22, new Vector2(0.5f, 1f / 22f));
                _auraAtk = FarmArt.Grid(AuraFile(_species, true), 4, 3, 34, 26, new Vector2(0.5f, 1f / 26f));
            }
            if (_rim == null && _sr != null)
            {
                var go = new GameObject("Aura");
                go.transform.SetParent(transform, false);
                _rim = go.AddComponent<SpriteRenderer>();
            }
            float pulse = Pets.AuraPulse(rarity, Time.time);
            Color tint = Color.clear;
            bool show = _sr != null && _sr.enabled && Pets.AuraTint(rarity, pulse, out tint);
            var cell = FarmArt.Cell(attack ? _auraAtk : _auraWalk, _row, _col);
            if (_rim != null)
            {
                _rim.enabled = show && cell != null;
                if (_rim.enabled)
                {
                    _rim.sprite = cell;
                    _rim.flipX = _sr.flipX;
                    _rim.color = tint;
                    _rim.sortingOrder = _sr.sortingOrder - 1;
                }
            }
            DressName(level, rarity);
            DressBits(dt, rarity, show);
        }

        void DressName(int level, int rarity)
        {
            var canvas = WorldLabelsCanvas.Ensure();
            if (_name == null)
            {
                var go = new GameObject("PetName");
                go.transform.SetParent(canvas.Root, false);
                _name = go.AddComponent<Text>();
                _name.font = canvas.PixelFont;
                _name.fontSize = UiKit.Fs(16);
                _name.alignment = TextAnchor.MiddleCenter;
                _name.horizontalOverflow = HorizontalWrapMode.Overflow;
                _name.verticalOverflow = VerticalWrapMode.Overflow;
                _name.raycastTarget = false;
                var rt = _name.rectTransform;
                rt.pivot = new Vector2(0.5f, 0f);
                rt.sizeDelta = new Vector2(220f, 24f);
                WorldLabelsCanvas.ApplyPixelOutline(_name, new Color(14f / 255f, 15f / 255f, 18f / 255f));
                LocText.Attach(_name);
            }
            _name.fontSize = UiKit.Fs(16);
            if (level != _nameLv || _nameSpecies != _species)
            {
                _nameLv = level;
                _nameSpecies = _species;
                _name.text = Pets.SpeciesName(_species) + " Lv." + level;
            }
            _name.color = Pets.TierColor(rarity);
            var cam = Camera.main;
            Vector3 world = transform.position + new Vector3(0f, Pets.NameLift(transform.localScale.y), 0f);
            if (cam == null)
            {
                _name.gameObject.SetActive(false);
                return;
            }
            Vector3 sp = cam.WorldToScreenPoint(world);
            bool on = sp.z > 0f;
            _name.gameObject.SetActive(on);
            if (on) _name.rectTransform.position = new Vector3(sp.x, sp.y, 0f);
        }

        void DressBits(float dt, int rarity, bool show)
        {
            bool myth = rarity == 4 && show;
            bool supreme = rarity == 5 && show;
            if (!myth && !supreme)
            {
                ClearBits();
                return;
            }
            int max = myth ? Pets.SparkMax : Pets.MoteMax;
            float every = myth ? Pets.SparkEvery : Pets.MoteEvery;
            int alive = 0;
            for (int i = 0; i < _motes.Length; i++) if (_motes[i] != null && _motes[i].on) alive++;
            _spawn -= dt;
            if (_spawn <= 0f && alive < max)
            {
                _spawn = every;
                SpawnBit(myth);
            }
            float scale = transform.localScale.y / 16f;
            int order = _sr != null ? _sr.sortingOrder + 1 : 0;
            for (int i = 0; i < _motes.Length; i++)
            {
                var bit = _motes[i];
                if (bit == null || !bit.on) continue;
                bit.age += dt;
                if (bit.age >= bit.life)
                {
                    bit.on = false;
                    bit.sr.enabled = false;
                    continue;
                }
                float u = bit.age / bit.life;
                bit.sr.transform.position = Vector2.Lerp(bit.from, bit.to, u);
                int frame = Mathf.Min(bit.frames - 1, (int)(bit.age / bit.step));
                var sheet = myth
                    ? FarmArt.Grid("Pet_Aura_Spark_Sheet", 5, 1, 8, 8, new Vector2(0.5f, 0.5f))
                    : FarmArt.Grid("Pet_Aura_Mote_Sheet", 6, 1, 7, 7, new Vector2(0.5f, 0.5f));
                bit.sr.sprite = FarmArt.Cell(sheet, 0, frame);
                bit.sr.color = Color.white;
                bit.sr.sortingOrder = order;
            }
        }

        void SpawnBit(bool myth)
        {
            int slot = -1;
            for (int i = 0; i < (myth ? Pets.SparkMax : Pets.MoteMax); i++)
                if (_motes[i] == null || !_motes[i].on) { slot = i; break; }
            if (slot < 0) return;
            if (_bits == null) _bits = new GameObject("PetBits").transform;
            if (_motes[slot] == null)
            {
                var go = new GameObject(myth ? "Spark" : "Mote");
                go.transform.SetParent(_bits, false);
                _motes[slot] = new Bit { sr = go.AddComponent<SpriteRenderer>() };
            }
            var bit = _motes[slot];
            float px = transform.localScale.y / 16f;
            Vector2 feet = transform.position;
            Vector2 centre = feet + new Vector2(0f, 10f * px);
            Vector2 at = myth
                ? centre + new Vector2(UnityEngine.Random.Range(-8f, 8f), UnityEngine.Random.Range(-8f, 8f)) * px
                : feet + new Vector2(UnityEngine.Random.Range(-8f, 8f), UnityEngine.Random.Range(0f, 10f)) * px;
            float drift = myth ? UnityEngine.Random.Range(-2f, 2f) : 0f;
            float rise = myth ? 6f : 10f;
            bit.from = at;
            bit.to = at + new Vector2(drift, rise) * px;
            bit.age = 0f;
            bit.life = myth ? Pets.SparkLife : Pets.MoteLife;
            bit.step = myth ? 0.06f : 0.1f;
            bit.frames = myth ? 5 : 6;
            bit.on = true;
            bit.sr.enabled = true;
        }

        void ClearBits()
        {
            _spawn = 0f;
            for (int i = 0; i < _motes.Length; i++)
            {
                if (_motes[i] == null) continue;
                _motes[i].on = false;
                if (_motes[i].sr != null) _motes[i].sr.enabled = false;
            }
        }
    }

    /// <summary>Landscape pet button, hatch confirm / animation / result, and the 3-column collection.</summary>
    public class PetHud : MonoBehaviour
    {
        // Idle, then (TiltL, Idle, TiltR, Idle) x2, Crack1, one wobble, Crack2, Burst. Open is held after.
        static readonly int[] HatchFrame = { 0, 1, 0, 2, 0, 1, 0, 2, 0, 3, 1, 0, 2, 0, 4, 5 };
        static readonly float[] HatchDur = { 0.08f, 0.08f, 0.08f, 0.08f, 0.08f, 0.08f, 0.08f, 0.08f, 0.08f, 0.4f, 0.08f, 0.08f, 0.08f, 0.08f, 0.4f, 0.15f };
        static PetHud _one;
        Canvas _canvas;
        Button _paw;
        RectTransform _bookRoot, _askRoot, _sacRoot, _hatchRoot, _board, _fxRoot;
        UiWindow _ask, _hatch;
        string _sel = "", _newId = "", _newSpecies = "", _sacId = "";
        bool _busy, _revealed;
        float _hatchStart;
        Image _preview, _egg, _fx, _fxPet;
        float _anim, _fxT;
        int _fxKind;
        System.Action _fxDone;
        // Skills block: tapped skill, the pet it belongs to, the hint line and live cooldown labels.
        string _skillHint = "", _hintFor = "";
        Text _hint;
        readonly List<SkillRowView> _skillRows = new List<SkillRowView>();
        float _skillTick;

        class SkillRowView
        {
            public string id;
            public Text live;
            public string shown;
            public Image bg;
        }

        public static void Ensure()
        {
            if (_one != null) return;
            var go = new GameObject("PetHud");
            _one = go.AddComponent<PetHud>();
        }

        public static void SetShown(bool on)
        {
            if (_one == null) return;
            if (_one._paw != null) _one._paw.gameObject.SetActive(on);
            if (!on) _one.CloseBook();
        }

        void Awake()
        {
            _canvas = UiKit.Canvas("PetCanvas", 35);
            transform.SetParent(_canvas.transform, false);
            _paw = UiKit.Button(_canvas.transform, "PetButton", "Secondary", "PET", new Vector2(28f, 16f), OpenBook);
            UiKit.Place(_paw, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(8f, -52f), new Vector2(28f, 16f));
            UiKit.Reach(_paw);
        }

        void Update()
        {
            _anim += Time.unscaledDeltaTime;
            TickFx();
            Lift();
            if (_preview != null && _preview.isActiveAndEnabled) AnimatePreview();
            TickSkills();
            if (_hatchRoot == null || !_hatchRoot.gameObject.activeSelf || _revealed || _egg == null) return;
            float elapsed = Time.unscaledTime - _hatchStart;
            int frame = 6;
            float at = 0f;
            for (int i = 0; i < HatchDur.Length; i++)
            {
                if (elapsed < at + HatchDur[i]) { frame = HatchFrame[i]; break; }
                at += HatchDur[i];
            }
            var egg = Pets.EggFrame(frame);
            if (egg != null) _egg.sprite = egg;
            if (frame == 6) Reveal();
        }

        /// <summary>The pet button stays under the HUD. An open board or modal rises above chat (300).</summary>
        void Lift()
        {
            if (_canvas == null) return;
            bool open = Shown(_bookRoot) || Shown(_askRoot) || Shown(_sacRoot) || Shown(_hatchRoot) || Shown(_fxRoot);
            int order = open ? 320 : 35;
            if (_canvas.sortingOrder != order) _canvas.sortingOrder = order;
        }

        static bool Shown(RectTransform rt) => rt != null && rt.gameObject.activeSelf;

        void AnimatePreview()
        {
            int i = Pets.IndexOf(_sel);
            if (i < 0) return;
            string species = Pets.SpeciesAt(i);
            bool walking = Pets.IsActive(_sel) && Pets.FollowAt(i);
            int row = walking ? 2 : 0;
            int col = walking ? (int)(_anim * 8f) % 4 : 4 + (int)(_anim * 4f) % 2;
            var s = FarmArt.Cell(Pets.FramesFor(species), row, col);
            if (s != null) _preview.sprite = s;
        }

        // ---------- modal helpers ----------

        RectTransform Modal(string name, string title, Vector2 size, out UiWindow win, System.Action onClose)
        {
            var root = UiKit.Rect(_canvas.transform, name);
            UiKit.Fill(root);
            UiKit.Dim(root);
            win = UiKit.Window(root, name + "Win", title, size, onClose);
            return root;
        }

        static Text Line(Transform parent, string text, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Color color, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var t = UiKit.Label(parent, "Line", text, 8, color, align, false);
            UiKit.Place(t, anchor, pivot, pos, size);
            return t;
        }

        // ---------- collection ----------

        public static void PlayCombine(System.Action after)
        {
            Ensure();
            if (Pets.CanCombine().Length > 0) { after?.Invoke(); return; }
            _one.StartFx(2, "", () => { Pets.Combine(); after?.Invoke(); });
        }

        void OpenBook() => ShowBook(Pets.ActiveId);

        void CloseBook()
        {
            if (_bookRoot != null) _bookRoot.gameObject.SetActive(false);
            _preview = null;
        }

        void ShowBook(string select)
        {
            if (_bookRoot == null)
            {
                _bookRoot = UiKit.Rect(_canvas.transform, "PetBook");
                UiKit.Fill(_bookRoot);
                UiKit.Dim(_bookRoot);
                var panel = Slice(_bookRoot, "Board", "UI_PetBoard_Panel", UiKit.Center, UiKit.Center, Vector2.zero, new Vector2(440f, 300f), true);
                _board = panel.rectTransform;
            }
            _bookRoot.gameObject.SetActive(true);
            _bookRoot.SetAsLastSibling();
            _sel = select;
            if (Pets.IndexOf(_sel) < 0) _sel = Pets.Count > 0 ? (Pets.IndexOf(Pets.ActiveId) >= 0 ? Pets.ActiveId : Pets.IdAt(0)) : "";
            Refresh();
        }

        void Refresh()
        {
            if (_board == null) return;
            float keepY = 0f;
            var oldRows = _board.Find("Rows");
            if (oldRows != null)
            {
                var oldContent = oldRows.Find("Content") as RectTransform;
                if (oldContent != null) keepY = oldContent.anchoredPosition.y;
            }
            for (int c = _board.childCount - 1; c >= 0; c--) Destroy(_board.GetChild(c).gameObject);
            _preview = null;
            _skillRows.Clear();
            _hint = null;
            if (_hintFor != _sel) { _skillHint = ""; _hintFor = _sel; }
            var board = _board;
            Line(board, "PETS", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(8f, -2f), new Vector2(70f, 16f), Gold);
            Line(board, "Pick a pet, then Summon", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(78f, -2f), new Vector2(240f, 16f), Cyan);
            var close = Plain(board, "Close", "UI_PetBoard_Close", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(416f, -4f), new Vector2(14f, 14f));
            close.raycastTarget = true;
            var xb = close.gameObject.AddComponent<Button>();
            xb.targetGraphic = close;
            xb.onClick.AddListener(CloseBook);

            Line(board, "COLLECTION  " + Pets.Count, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(8f, -26f), new Vector2(120f, 14f), Gold);
            var rows = RowScroll(board, keepY);
            if (Pets.Count == 0)
                Line(rows, "No pets yet.", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -8f), new Vector2(120f, 14f), Mute, TextAnchor.MiddleCenter);
            for (int i = 0; i < Pets.Count; i++) PetRow(rows, i);

            int shards = WorldSave.GetQty(Pets.ShardId);
            Line(board, "EGG SHARDS", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(8f, -248f), new Vector2(90f, 12f), Cyan);
            Plain(board, "Shard", "UI_PetEggShard_32", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(8f, -262f), new Vector2(22f, 22f));
            Line(board, shards + " / 10", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(34f, -262f), new Vector2(60f, 12f), Gold);
            Bar(board, 34f, -276f, 50f, Mathf.Clamp01(shards / 10f));
            string combineWhy = Pets.CanCombine();
            var combine = Btn(board, "Combine", "UI_PetBoard_Button", "COMBINE", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(88f, -268f), new Vector2(48f, 18f), combineWhy.Length == 0 ? Green : Off, () => PlayCombine(Refresh));
            combine.interactable = combineWhy.Length == 0;

            int sel = Pets.IndexOf(_sel);
            bool has = sel >= 0;
            if (has)
            {
                string species = Pets.SpeciesAt(sel);
                int rarity = Pets.RarityAt(sel);
                string frameName = RarityFrame(rarity);
                var frame = Slice(board, "Frame", frameName, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(198f, -32f), new Vector2(72f, 72f), false);
                var face = Plain(frame.transform, "Face", "", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(60f, 60f));
                face.sprite = Pets.Portrait(species);
                face.preserveAspect = true;
                string badge = RarityBadge(rarity);
            var badgeImg = Plain(frame.transform, "Badge", badge, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(BadgeW, 12f));
            BadgeText(badgeImg.transform, rarity);
                bool on = Pets.IsActive(_sel);
                Line(board, Pets.SpeciesName(species).ToUpperInvariant(), new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(234f, -108f), new Vector2(160f, 12f), Gold, TextAnchor.MiddleCenter);
                Line(board, on ? "WITH YOU" : "RESTING", new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(234f, -120f), new Vector2(160f, 12f), on ? Green : Mute, TextAnchor.MiddleCenter);
                int need = Pets.XpNeedAt(sel);
                int xp = Pets.XpAt(sel);
                Line(board, "Lv." + Pets.LevelAt(sel), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(160f, -132f), new Vector2(40f, 12f), Cyan);
                Line(board, need == 0 ? "MAX" : xp + " / " + need + " XP", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(300f, -132f), new Vector2(80f, 12f), Cyan, TextAnchor.MiddleRight);
                Bar(board, 160f, -145f, 140f, need == 0 ? 1f : (float)xp / need);
                Line(board, "ATK " + Pets.AtkAt(sel), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(160f, -152f), new Vector2(40f, 12f), Cyan);
                Line(board, "Extra damage +" + Pets.RarityBonusPercent(rarity) + "%", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(200f, -152f), new Vector2(124f, 12f), RarityColor(rarity));
                Line(board, "SPEED " + Pets.IntervalAt(sel).ToString("0.0") + "s", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(160f, -164f), new Vector2(72f, 12f), Cyan);
                Line(board, "STYLE " + Pets.StyleAt(sel), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(232f, -164f), new Vector2(92f, 12f), Cyan);
                Skills(board, species, rarity, on);
            }
            else Line(board, "Hatch a Mystery Pet Egg from your BAG.", new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(234f, -120f), new Vector2(160f, 40f), Mute, TextAnchor.MiddleCenter);

            bool active = has && Pets.IsActive(_sel);
            bool follow = has && Pets.FollowAt(sel);
            string id = _sel;
            Line(board, "COMMAND", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(332f, -28f), new Vector2(96f, 14f), Gold);
            var summon = Btn(board, "Summon", "UI_PetBoard_Button_Summon", "SUMMON", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(328f, -46f), new Vector2(106f, 28f), has && !active ? Green : Off, () => { Pets.Summon(id); Refresh(); });
            summon.interactable = has && !active;
            Line(board, "The pet comes to you.", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(328f, -76f), new Vector2(106f, 20f), Mute);
            Small(board, "RECALL", active, 0, 0, () => Pets.Recall());
            Small(board, "FOLLOW", active && !follow, 1, 0, () => Pets.Follow());
            Small(board, "STAY", active && follow, 0, 1, () => Pets.Stay());
            Small(board, "CALL", active && !follow, 1, 1, () => Pets.Call());
            string block = has ? Pets.CanSacrifice(id) : "No pet";
            var sac = Btn(board, "Sacrifice", "UI_PetBoard_Button_Danger", "SACRIFICE", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(336f, -268f), new Vector2(90f, 15f), block.Length == 0 ? Red : Off, () => ConfirmSacrifice(id));
            sac.interactable = has && block.Length == 0;
            if (block.Length > 0)
                Line(board, block, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(328f, -284f), new Vector2(106f, 12f), Mute);
        }

        void ConfirmSacrifice(string id)
        {
            _sacId = id;
            if (_sacRoot != null) Destroy(_sacRoot.gameObject);
            _sacRoot = UiKit.Rect(_canvas.transform, "SacrificeAsk");
            UiKit.Fill(_sacRoot);
            UiKit.Dim(_sacRoot);
            var box = Slice(_sacRoot, "Box", "UI_PetBoard_Modal", UiKit.Center, UiKit.Center, Vector2.zero, new Vector2(200f, 118f), true);
            int sel = Pets.IndexOf(id);
            int have = WorldSave.GetQty(Pets.ShardId);
            string who = sel >= 0 ? Pets.SpeciesName(Pets.SpeciesAt(sel)) : "Pet";
            Line(box.transform, "SACRIFICE?", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -8f), new Vector2(180f, 14f), Gold, TextAnchor.MiddleCenter);
            Line(box.transform, who + "  ->  +1 Egg Shard", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -28f), new Vector2(180f, 14f), Cyan, TextAnchor.MiddleCenter);
            Line(box.transform, have + " -> " + (have + 1) + " / 10", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -44f), new Vector2(180f, 14f), Gold, TextAnchor.MiddleCenter);
            Btn(box.transform, "Next", "UI_PetBoard_Button_Danger", "NEXT", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 28f), new Vector2(90f, 16f), Red, HoldStep);
            Btn(box.transform, "Back", "UI_PetBoard_Button", "BACK", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 8f), new Vector2(70f, 16f), Cyan, () => { if (_sacRoot != null) _sacRoot.gameObject.SetActive(false); });
            _sacRoot.SetAsLastSibling();
        }

        void HoldStep()
        {
            if (_sacRoot != null) Destroy(_sacRoot.gameObject);
            _sacRoot = UiKit.Rect(_canvas.transform, "SacrificeHold");
            UiKit.Fill(_sacRoot);
            UiKit.Dim(_sacRoot);
            var box = Slice(_sacRoot, "Box", "UI_PetBoard_Modal", UiKit.Center, UiKit.Center, Vector2.zero, new Vector2(200f, 118f), true);
            Line(box.transform, "HOLD TO SACRIFICE", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -16f), new Vector2(180f, 16f), Red, TextAnchor.MiddleCenter);
            var hold = Slice(box.transform, "Hold", "UI_PetBoard_Button_Danger_Normal", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 36f), new Vector2(140f, 18f), true);
            var fill = Plain(hold.transform, "Fill", "UI_PetBoard_HoldFill", new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero, new Vector2(0f, 0f));
            var layout = fill.GetComponent<UiLayout>();
            if (layout != null) layout.enabled = false;
            fill.rectTransform.anchorMin = Vector2.zero;
            fill.rectTransform.anchorMax = new Vector2(0f, 1f);
            fill.rectTransform.offsetMin = Vector2.zero;
            fill.rectTransform.offsetMax = Vector2.zero;
            var press = hold.gameObject.AddComponent<PetHold>();
            press.Fill = fill.rectTransform;
            string id = _sacId;
            int sel = Pets.IndexOf(id);
            press.Done = () =>
            {
                if (_sacRoot != null) _sacRoot.gameObject.SetActive(false);
                string species = sel >= 0 ? Pets.SpeciesAt(sel) : "";
                StartFx(1, species, () =>
                {
                    Pets.Sacrifice(id);
                    if (Pets.IndexOf(id) < 0) _sel = Pets.ActiveId;
                    if (_bookRoot != null && _bookRoot.gameObject.activeSelf) Refresh();
                });
            };
            Btn(box.transform, "Back", "UI_PetBoard_Button", "BACK", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 8f), new Vector2(70f, 16f), Cyan, () => { if (_sacRoot != null) _sacRoot.gameObject.SetActive(false); });
            _sacRoot.SetAsLastSibling();
        }

        void Small(Transform parent, string label, bool ok, int col, int row, System.Func<bool> run)
        {
            var b = Btn(parent, label, "UI_PetBoard_Button", label, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(328f + col * 54f, -100f - row * 22f), new Vector2(52f, 19f), ok ? Cyan : Off, () => { run(); Refresh(); });
            b.interactable = ok;
        }

        // ---------- skills (middle column) ----------

        void Skills(Transform board, string species, int rarity, bool on)
        {
            var list = PetSkills.For(species, 5);
            int shown = 0;
            for (int i = 0; i < list.Length; i++)
            {
                if (rarity < PetSkills.UnlockTier(list[i].slot)) continue;
                if (shown == 0)
                    Line(board, "SKILLS", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(154f, -178f), new Vector2(80f, 12f), Gold);
                SkillRow(board, list[i], shown, rarity, on);
                shown++;
            }
            if (shown == 0) return;
            _hint = Line(board, "", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(150f, -192f - shown * 20f), new Vector2(172f, 24f), Cyan, TextAnchor.UpperLeft);
            _hint.name = "SkillHint";
            ShowHint();
        }

        void SkillRow(Transform board, PetSkillDef def, int i, int rarity, bool on)
        {
            string id = def.id;
            var bg = Slice(board, "Skill_" + id, id == _skillHint ? "UI_PetBoard_Row_Selected" : "UI_PetBoard_Row_Normal", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(154f, -192f - i * 20f), new Vector2(162f, 18f), true);
            var btn = bg.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            btn.onClick.AddListener(() => PickSkill(id));
            bool active = def.slot == PetSkillSlot.Active1 || def.slot == PetSkillSlot.Active2;
            Line(bg.transform, PetSkills.Tag(def.slot), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(4f, 0f), new Vector2(16f, 12f), active ? Gold : Cyan);
            Line(bg.transform, PetSkills.DisplayName(id), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(22f, 0f), new Vector2(64f, 12f), Cyan);
            var row = new SkillRowView { id = id, bg = bg };
            string cd = "CD " + Mathf.RoundToInt(PetSkills.Cooldown(def, rarity)) + "s";
            Line(bg.transform, cd, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-3f, 0f), new Vector2(30f, 12f), Mute, TextAnchor.MiddleRight);
            if (on)
            {
                row.shown = LiveText(id);
                row.live = Line(bg.transform, row.shown, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-35f, 0f), new Vector2(40f, 12f), row.shown == "READY" ? Green : Cyan, TextAnchor.MiddleRight);
            }
            _skillRows.Add(row);
        }

        static string LiveText(string id)
        {
            float left = PetSkillCaster.Remaining(id);
            return left <= 0f ? "READY" : Mathf.CeilToInt(left) + "s";
        }

        /// <summary>Tapping a row only swaps row highlights and the hint line; the board is not rebuilt.</summary>
        void PickSkill(string id)
        {
            _skillHint = id;
            _hintFor = _sel;
            for (int i = 0; i < _skillRows.Count; i++)
                if (_skillRows[i].bg != null)
                    UiKit.Put(_skillRows[i].bg, _skillRows[i].id == id ? "UI_PetBoard_Row_Selected" : "UI_PetBoard_Row_Normal", true);
            ShowHint();
        }

        void ShowHint()
        {
            if (_hint == null) return;
            int sel = Pets.IndexOf(_sel);
            var def = PetSkills.Find(_skillHint);
            if (sel < 0 || string.IsNullOrEmpty(def.id))
            {
                _hint.text = "Tap a skill to read it.";
                _hint.color = Mute;
                return;
            }
            bool open = Pets.RarityAt(sel) >= PetSkills.UnlockTier(def.slot);
            if (!open)
            {
                _hint.text = "Tap a skill to read it.";
                _hint.color = Mute;
                return;
            }
            _hint.text = PetSkills.Describe(def.id);
            _hint.color = Cyan;
        }

        /// <summary>Every 0.25 s while the board is open, refresh READY / seconds left. Text is set only when it changes, so LocText re-translates once.</summary>
        void TickSkills()
        {
            if (!Shown(_bookRoot) || _skillRows.Count == 0) return;
            _skillTick += Time.unscaledDeltaTime;
            if (_skillTick < 0.25f) return;
            _skillTick = 0f;
            for (int i = 0; i < _skillRows.Count; i++)
            {
                var row = _skillRows[i];
                if (row.live == null) continue;
                string s = LiveText(row.id);
                if (s == row.shown) continue;
                row.shown = s;
                row.live.text = s;
                row.live.color = s == "READY" ? Green : Cyan;
            }
        }

        void PetRow(RectTransform content, int i)
        {
            string id = Pets.IdAt(i);
            string species = Pets.SpeciesAt(i);
            bool on = Pets.IsActive(id);
            var bg = Slice(content, "Pet_" + id, id == _sel ? "UI_PetBoard_Row_Selected" : "UI_PetBoard_Row_Normal", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -i * 30f), new Vector2(134f, 28f), true);
            var btn = bg.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            btn.onClick.AddListener(() => { _sel = id; Refresh(); });
            var icon = Plain(bg.transform, "Icon", "", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(2f, 0f), new Vector2(22f, 22f));
            icon.sprite = Pets.Portrait(species);
            icon.preserveAspect = true;
            Line(bg.transform, Pets.SpeciesName(species), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -1f), new Vector2(70f, 12f), Gold);
            Line(bg.transform, Pets.RarityName(Pets.RarityAt(i)), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(28f, 1f), new Vector2(70f, 12f), RarityColor(Pets.RarityAt(i)));
            if (on) Plain(bg.transform, "Dot", "UI_PetBoard_ActiveDot", new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-28f, 0f), new Vector2(5f, 5f));
            Line(bg.transform, "Lv." + Pets.LevelAt(i), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-4f, 0f), new Vector2(28f, 12f), Cyan, TextAnchor.MiddleRight);
        }

        static RectTransform RowScroll(Transform board, float keepY)
        {
            var view = UiKit.Rect(board, "Rows");
            UiKit.Place(view, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(6f, -42f), new Vector2(134f, 198f));
            view.gameObject.AddComponent<RectMask2D>();
            var hit = view.gameObject.AddComponent<Image>();
            hit.color = Color.clear;
            var content = UiKit.Rect(view, "Content");
            float h = Mathf.Max(198f, Pets.Count * 30f);
            UiKit.Place(content, new Vector2(0f, 1f), new Vector2(0f, 1f), Vector2.zero, new Vector2(134f, h));
            var scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.content = content;
            scroll.viewport = view;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 24f;
            float maxY = Mathf.Max(0f, content.sizeDelta.y - view.sizeDelta.y);
            content.anchoredPosition = new Vector2(0f, Mathf.Clamp(keepY, 0f, maxY));
            return content;
        }

        void Bar(Transform parent, float x, float y, float w, float ratio)
        {
            var track = Plain(parent, "Track", "UI_PetBoard_XP_Track", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, y), new Vector2(w, 5f));
            var fill = Plain(track.transform, "Fill", "UI_PetBoard_XP_Fill", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(w * Mathf.Clamp01(ratio), 5f));
            fill.rectTransform.anchoredPosition = new Vector2(0f, 0f);
        }

        void StartFx(int kind, string species, System.Action done)
        {
            if (_fxKind != 0) return;
            _fxKind = kind;
            _fxT = 0f;
            _fxDone = done;
            if (_fxRoot == null)
            {
                _fxRoot = UiKit.Rect(_canvas.transform, "PetFx");
                UiKit.Fill(_fxRoot);
                UiKit.Dim(_fxRoot);
                _fxPet = Plain(_fxRoot, "Pet", "", UiKit.Center, UiKit.Center, new Vector2(0f, -20f), new Vector2(48f, 48f));
                _fx = Plain(_fxRoot, "Sheet", "", UiKit.Center, UiKit.Center, Vector2.zero, new Vector2(64f, 64f));
            }
            _fxRoot.gameObject.SetActive(true);
            _fxRoot.SetAsLastSibling();
            bool sacrifice = kind == 1;
            _fx.rectTransform.sizeDelta = sacrifice ? new Vector2(48f, 48f) : new Vector2(64f, 64f);
            _fxPet.enabled = sacrifice && species.Length > 0;
            _fxPet.sprite = sacrifice ? Pets.Portrait(species) : null;
            _fxPet.color = Color.white;
            TickFx();
        }

        void TickFx()
        {
            if (_fxKind == 0 || _fx == null) return;
            _fxT += Time.unscaledDeltaTime;
            bool sacrifice = _fxKind == 1;
            float[] dur = sacrifice ? SacDur : CombDur;
            int frame = dur.Length - 1;
            bool ended = true;
            float at = 0f;
            for (int i = 0; i < dur.Length; i++)
            {
                if (_fxT < at + dur[i]) { frame = i; ended = false; break; }
                at += dur[i];
            }
            var grid = sacrifice
                ? FarmArt.Grid("Pet_Sacrifice_FX_Sheet", 6, 1, 48, 48, new Vector2(0.5f, 0f))
                : FarmArt.Grid("Pet_Shard_Combine_Sheet", 8, 1, 64, 64, new Vector2(0.5f, 0.5f));
            var s = FarmArt.Cell(grid, 0, frame);
            if (s != null) _fx.sprite = s;
            if (sacrifice && _fxPet != null && _fxPet.enabled)
            {
                float a = frame == 0 ? 1f : frame == 1 ? 0.6f : frame == 2 ? 0.25f : 0f;
                var c = _fxPet.color;
                c.a = a;
                _fxPet.color = c;
            }
            if (!ended) return;
            var done = _fxDone;
            _fxKind = 0;
            _fxDone = null;
            _fxRoot.gameObject.SetActive(false);
            done?.Invoke();
        }

        static readonly float[] SacDur = { 0.10f, 0.10f, 0.12f, 0.15f, 0.10f, 0.40f };
        static readonly float[] CombDur = { 0.08f, 0.08f, 0.08f, 0.08f, 0.08f, 0.12f, 0.15f, 0.40f };
        static readonly Color Gold = new Color(0.949f, 0.847f, 0.290f);
        static readonly Color Cyan = new Color(0.557f, 0.784f, 0.941f);
        static readonly Color Green = new Color(0.494f, 0.839f, 0.494f);
        static readonly Color Red = new Color(0.878f, 0.282f, 0.282f);
        static readonly Color Mute = new Color(0.541f, 0.573f, 0.639f);
        static readonly Color Off = new Color(0.208f, 0.227f, 0.271f);
        // Fits the longest Vietnamese tier name ("Truyền thuyết", about 42 px at 8 px) with padding.
        const float BadgeW = 52f;
        static string RarityFrame(int rarity) => TierSprite("UI_PetBoard_PortraitFrame_", rarity);
        static string RarityBadge(int rarity) => TierSprite("UI_PetBoard_Badge_", rarity);

        /// <summary>Sprite for this tier; falls back to Epic when the tier sprite is not in the catalog yet.</summary>
        static string TierSprite(string prefix, int rarity)
        {
            string name = prefix + Pets.RarityName(rarity);
            return UiKit.Get(name) != null ? name : prefix + "Epic";
        }

        /// <summary>Tier name on one line. Size stays 8 px, the size the 52 px badge was measured for.</summary>
        static void BadgeText(Transform badge, int rarity)
        {
            var t = Line(badge, Pets.RarityName(rarity), UiKit.Center, UiKit.Center, Vector2.zero, new Vector2(BadgeW, 12f), RarityColor(rarity), TextAnchor.MiddleCenter);
            var layout = t.GetComponent<UiLayout>();
            if (layout != null) layout.fontPx = 0;
            t.fontSize = Mathf.RoundToInt(8f * UiKit.Px);
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
        }
        static Color RarityColor(int rarity) => Pets.TierColor(rarity);

        static Image Slice(Transform parent, string name, string sprite, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, bool block)
        {
            var img = UiKit.Rect(parent, name).gameObject.AddComponent<Image>();
            img.raycastTarget = block;
            UiKit.Put(img, sprite, true);
            UiKit.Place(img, anchor, pivot, pos, size);
            return img;
        }

        static Image Plain(Transform parent, string name, string sprite, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var img = UiKit.Rect(parent, name).gameObject.AddComponent<Image>();
            img.raycastTarget = false;
            if (sprite.Length > 0) UiKit.Put(img, sprite, false);
            UiKit.Place(img, anchor, pivot, pos, size);
            return img;
        }

        static Button Btn(Transform parent, string name, string prefix, string text, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Color label, UnityEngine.Events.UnityAction click)
        {
            var img = Slice(parent, name, prefix + "_Normal", anchor, pivot, pos, size, true);
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            b.transition = Selectable.Transition.SpriteSwap;
            var st = b.spriteState;
            st.highlightedSprite = UiKit.Get(prefix + "_Hover");
            st.pressedSprite = UiKit.Get(prefix + "_Pressed");
            st.disabledSprite = UiKit.Get(prefix + "_Disabled");
            b.spriteState = st;
            if (click != null) b.onClick.AddListener(click);
            var t = UiKit.Label(img.transform, "Label", text, 8, label, TextAnchor.MiddleCenter, false);
            UiKit.Fill(t);
            return b;
        }

        // ---------- hatch ----------

        public static void ConfirmHatch()
        {
            Ensure();
            if (_one._busy) return;
            string why = Pets.CanHatch();
            if (why.Length > 0) { WorldNavigator.Instance?.Flash(why); return; }
            _one.Ask();
        }

        void Ask()
        {
            if (_askRoot == null)
            {
                _askRoot = Modal("HatchAsk", "HATCH PET EGG?", new Vector2(240f, 120f), out _ask, () => _askRoot.gameObject.SetActive(false));
                Line(_ask.body, "Hatch one Mystery Pet Egg\nto meet a new companion.", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -6f), new Vector2(210f, 28f), Pal.TextW, TextAnchor.MiddleCenter);
                var yes = UiKit.Button(_ask.body, "Hatch", "Primary", "HATCH", new Vector2(80f, 18f), DoHatch);
                UiKit.Place(yes, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(10f, 6f), new Vector2(80f, 18f));
                var no = UiKit.Button(_ask.body, "Cancel", "Secondary", "CANCEL", new Vector2(80f, 18f), () => _askRoot.gameObject.SetActive(false));
                UiKit.Place(no, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-10f, 6f), new Vector2(80f, 18f));
            }
            _askRoot.gameObject.SetActive(true);
            _ask.Show(true);
            _askRoot.SetAsLastSibling();
        }

        void DoHatch()
        {
            if (_busy) return; // double click or a second confirm: one transaction only
            if (_askRoot != null) _askRoot.gameObject.SetActive(false);
            _busy = true;
            if (!Pets.Hatch(out string id, out string species)) { _busy = false; return; }
            WorldNavigator.Instance?.CloseBag();
            _newId = id;
            _newSpecies = species;
            _revealed = false;
            _hatchStart = Time.unscaledTime;
            if (_hatchRoot == null) _hatchRoot = Modal("HatchResult", "HATCHING...", new Vector2(260f, 200f), out _hatch, EndHatch);
            _hatchRoot.gameObject.SetActive(true);
            _hatch.Show(true);
            _hatchRoot.SetAsLastSibling();
            _hatch.SetTitle("HATCHING...");
            _hatch.Clear();
            _egg = UiKit.Rect(_hatch.body, "Egg").gameObject.AddComponent<Image>();
            _egg.raycastTarget = false;
            _egg.preserveAspect = true;
            _egg.sprite = Pets.EggFrame(0) ?? UiKit.Get(UiKit.ItemIcon(Pets.EggId));
            _egg.rectTransform.localRotation = Quaternion.identity;
            UiKit.Place(_egg, new Vector2(0.5f, 1f), new Vector2(0.5f, 0f), new Vector2(0f, -78f), new Vector2(48f, 64f));
            var skip = UiKit.Button(_hatch.body, "Skip", "Secondary", "SKIP", new Vector2(64f, 18f), Reveal);
            UiKit.Place(skip, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 4f), new Vector2(64f, 18f));
        }

        /// <summary>Shows the result. Visual only: the pet was saved before the animation started.</summary>
        void Reveal()
        {
            if (_revealed || _hatch == null) return;
            _revealed = true;
            var open = Pets.EggFrame(6);
            if (_egg != null && open != null) _egg.sprite = open;
            var skip = _hatch.body.Find("Skip");
            if (skip != null) Destroy(skip.gameObject);
            _hatch.SetTitle("NEW COMPANION");
            var img = UiKit.Rect(_hatch.body, "Pet").gameObject.AddComponent<Image>();
            img.raycastTarget = false;
            img.preserveAspect = true;
            img.sprite = Pets.Portrait(_newSpecies);
            img.color = Pets.Tint(_newSpecies);
            UiKit.Place(img, new Vector2(0.5f, 1f), new Vector2(0.5f, 0f), new Vector2(0f, -30f), new Vector2(24f, 24f));
            Line(_hatch.body, Pets.SpeciesName(_newSpecies).ToUpperInvariant(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -92f), new Vector2(220f, 12f), Pal.GoldL, TextAnchor.MiddleCenter);
            int rarity = Pets.RarityAt(Pets.IndexOf(_newId));
            string badge = RarityBadge(rarity);
            var mark = Plain(_hatch.body, "Rarity", badge, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -106f), new Vector2(BadgeW, 12f));
            BadgeText(mark.transform, rarity);
            bool on = Pets.IsActive(_newId);
            Line(_hatch.body, on ? "OWNED - NOW WITH YOU" : "OWNED - RESTING IN COLLECTION", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -122f), new Vector2(230f, 12f), on ? Pal.GreenL : Pal.TextW, TextAnchor.MiddleCenter);
            var view = UiKit.Button(_hatch.body, "View", "Primary", "VIEW COLLECTION", new Vector2(130f, 18f), () =>
            {
                string id = _newId;
                EndHatch();
                ShowBook(id);
            });
            UiKit.Place(view, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 4f), new Vector2(130f, 18f));
        }

        void EndHatch()
        {
            _revealed = true;
            _egg = null;
            if (_hatchRoot != null) _hatchRoot.gameObject.SetActive(false);
            _busy = false;
        }
    }

    /// <summary>Fills a bar while the pointer stays down. Fires once after one second.</summary>
    public class PetHold : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public RectTransform Fill;
        public System.Action Done;
        float _t;
        bool _down;

        public void OnPointerDown(PointerEventData eventData)
        {
            _down = true;
            _t = 0f;
            Set(0f);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _down = false;
            _t = 0f;
            Set(0f);
        }

        void Update()
        {
            if (!_down) return;
            _t += Time.unscaledDeltaTime;
            Set(Mathf.Clamp01(_t));
            if (_t < 1f) return;
            _down = false;
            Done?.Invoke();
        }

        void Set(float u)
        {
            if (Fill == null) return;
            Fill.anchorMax = new Vector2(u, 1f);
        }
    }
}
