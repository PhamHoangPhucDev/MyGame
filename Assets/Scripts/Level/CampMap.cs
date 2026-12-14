using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>
    /// Goblin Forest Camp from Camp_Layout: one baked ground, then y-sorted props.
    /// Pixel origin is the top-left. world = (x / 16, -y / 16).
    /// </summary>
    public class CampMap : MonoBehaviour
    {
        // Map size in pixels comes from the layout's "size"; 1600x1120 is the Goblin Forest Camp default.
        int W = 1600;
        int H = 1120;
        int NX = 100;
        int NY = 70;
        const float Ppu = 16f;
        OutdoorMapDef _def;

        // New kinds are appended so the old byte values keep their meaning.
        enum Kind : byte { Grass, Dark, Forest, Dirt, Water, Plateau, Cliff, Sand, Shallow, Deep, Lava, Ice, Void }

        struct Zone { public Kind kind; public int shape; public Ell e; public List<Vector2> pts; public float w; }
        readonly List<Zone> _zones = new List<Zone>();
        bool _cliff = true;
        bool _border;
        int _flats;
        double _tallGrass = 0.045;
        bool _cleanEdges;
        readonly List<(string name, int f, int x, int y)> _flatList = new List<(string name, int f, int x, int y)>();
        static readonly Kind[] NewKinds = { Kind.Sand, Kind.Ice, Kind.Shallow, Kind.Deep, Kind.Lava, Kind.Void };
        string _json;

        struct Ell { public double x, y, rx, ry; public bool isl; }
        struct Path { public List<Vector2> pts; public float w; }
        struct Bridge { public int x0, x1, y0, y1; public bool hor; }
        struct Art
        {
            public Texture2D tex;
            public Color32[] pix;
            public int w, h, frames, fw, fh;
            public float pivX, pivY, fps;
            public Sprite[] framesSprites;
        }

        static CampMap _live;

        public static bool IsOn => _live != null;

        /// <summary>Home stands the hero just below NPC Map, so the next trip is one step away (gate home and revive home).</summary>
        public static void StandBesideNpcMap(GameObject hero)
        {
            var npc = GameObject.Find("npc_map");
            if (npc == null || hero == null) return;
            Vector2 at = (Vector2)npc.transform.position + new Vector2(0f, -1.2f);
            var rb = hero.GetComponent<Rigidbody2D>();
            if (rb != null) { rb.linearVelocity = Vector2.zero; rb.position = at; }
            hero.transform.position = new Vector3(at.x, at.y, hero.transform.position.z);
        }
        static readonly List<UnityEngine.Object> Owned = new List<UnityEngine.Object>();

        readonly Dictionary<string, Art> _art = new Dictionary<string, Art>();
        readonly List<Ell> _ell = new List<Ell>();
        readonly List<Path> _paths = new List<Path>();
        readonly List<Vector2> _stream = new List<Vector2>();
        readonly List<Ell> _ponds = new List<Ell>();
        readonly List<Bridge> _bridges = new List<Bridge>();
        readonly List<Vector2> _fires = new List<Vector2>();
        int[] _rim;
        int[] _base;
        byte[] _kind;
        Color32[] _buf;
        int _props, _missing, _water, _dirt, _dark, _forest;
        string _missingNames = "";
        Vector2 _portal = new Vector2(760, 1092);
        Vector2 _secret = new Vector2(1452, 262);
        int _fallX = 1296;

        /// <summary>Id of the outdoor map on screen, or empty.</summary>
        public static string LiveId => _live != null ? _live._def.id : "";

        /// <summary>Việc 4: the training cave map; its mobs match the hero level.</summary>
        bool IsCave => _def.id == CaveRun.MapId;
        static int CaveLevel() => Mathf.Max(1, WorldSave.Level);

        /// <summary>World point of the live map's gate (where the hero lands on entry). Zero when no map is up.</summary>
        public static Vector2 LivePortal => _live == null ? Vector2.zero : new Vector2(_live._portal.x / Ppu, -_live._portal.y / Ppu);

        public static void Show(Transform hero) => Show(hero, "Camp");

        public static void Show(Transform hero, string mapId)
        {
            Hide();
            ReviveRules.ResetRun();
            ScrollDrops.ResetRun();
            var def = OutdoorMaps.Find(mapId);
            if (string.IsNullOrEmpty(def.id)) def = OutdoorMaps.Find("Camp");
            var root = new GameObject(def.id == "Camp" ? "CampMap" : def.id + "Map");
            var map = root.AddComponent<CampMap>();
            map._def = def;
            map.Build(true);
            // The cliff face is art only: one edge along its foot keeps the hero on the ground.
            if (map._cliff) root.AddComponent<EdgeCollider2D>().points = CliffPoints(map._base, map.W);
            _live = map;
            if (def.id == "Camp") HideOldCamp();
            if (!string.IsNullOrEmpty(def.regionId))
            {
                var explore = ExploreLayout.Parse(Resources.Load<TextAsset>(def.layoutRes)?.text);
                if (explore.secrets.Count > 0 || explore.boss.present) ExploreRegion.Install(def.regionId, explore, root.transform);
                // The region boss walks the same spawn path as the layout mobs, so it respawns like the Camp chief.
                if (explore.boss.present)
                    map._mobs.Add(new Mob { name = explore.boss.mob, x = explore.boss.px.x, y = explore.boss.px.y, lv = explore.boss.lv, boss = true, leash = 96f });
            }
            var cam = UnityEngine.Object.FindFirstObjectByType<CameraFollow>();
            if (cam != null && TryLiveBounds(out var camMin, out var camMax)) cam.SetBounds(camMin, camMax);
            if (hero != null)
            {
                hero.position = new Vector3(_live._portal.x / Ppu, -_live._portal.y / Ppu, hero.position.z);
                var rb = hero.GetComponent<Rigidbody2D>();
                if (rb != null) rb.linearVelocity = Vector2.zero;
            }
        }

        /// <summary>Camera bounds of the outdoor map on screen; false when none is live.</summary>
        public static bool TryLiveBounds(out Vector2 min, out Vector2 max)
        {
            min = max = Vector2.zero;
            if (_live == null) return false;
            min = new Vector2(0f, -_live.H / Ppu);
            max = new Vector2(_live.W / Ppu, 0f);
            return true;
        }

        /// <summary>World points along the cliff foot (pixel rows in foot), left edge to right edge.</summary>
        public static Vector2[] CliffPoints(int[] foot, int width)
        {
            var pts = new List<Vector2>();
            for (int x = 0; x < width; x += 8) pts.Add(new Vector2(x / Ppu, -foot[x] / Ppu));
            pts.Add(new Vector2(width / Ppu, -foot[width - 1] / Ppu));
            return pts.ToArray();
        }

        public static void Hide()
        {
            if (_live != null)
            {
                if (_live._def.id == CaveRun.MapId) CaveRun.End(false);
                Destroy(_live.gameObject);
                _live = null;
            }
            ClearOwned(false);
        }

        public static string BakeCheck()
        {
            var root = new GameObject("CampMapCheck");
            var map = root.AddComponent<CampMap>();
            map.Build(false);
            string report = map.Report();
            DestroyImmediate(root);
            ClearOwned(true);
            return report;
        }

        /// <summary>Minimap colours of the live map, one per 16 px cell, row 0 at the top; false when none is live.</summary>
        bool[] _walkGrid;

        /// <summary>Cells a walker may not enter: minimap-blocked terrain plus every solid collider the map spawned
        /// (tree trunks, rocks, walls), grown by 0.2 so the hero's body clears them. Cached per live map.</summary>
        public static bool TryLiveWalkGrid(out bool[] blocked, out int nx, out int ny)
        {
            blocked = null;
            nx = ny = 0;
            if (_live == null) return false;
            nx = _live.NX;
            ny = _live.NY;
            if (_live._walkGrid == null)
            {
                _live.MinimapCells(out _, out var terrain);
                var grid = (bool[])terrain.Clone();
                foreach (var col in _live.GetComponentsInChildren<Collider2D>())
                {
                    if (col.isTrigger || !col.enabled || col is EdgeCollider2D) continue; // an edge's box spans the whole cliff
                    if (col.attachedRigidbody != null && col.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic) continue;
                    var b = col.bounds;
                    int x0 = Mathf.FloorToInt(b.min.x - 0.2f), x1 = Mathf.FloorToInt(b.max.x + 0.2f);
                    int y0 = Mathf.FloorToInt(-(b.max.y + 0.2f)), y1 = Mathf.FloorToInt(-(b.min.y - 0.2f));
                    for (int y = Mathf.Max(0, y0); y <= Mathf.Min(ny - 1, y1); y++)
                        for (int x = Mathf.Max(0, x0); x <= Mathf.Min(nx - 1, x1); x++)
                            grid[y * nx + x] = true;
                }
                _live._walkGrid = grid;
            }
            blocked = _live._walkGrid;
            return true;
        }

        public static bool TryLiveMinimap(out Color32[] cells, out bool[] blocked, out int nx, out int ny)
        {
            cells = null;
            blocked = null;
            nx = ny = 0;
            if (_live == null) return false;
            _live.MinimapCells(out cells, out blocked);
            nx = _live.NX;
            ny = _live.NY;
            return true;
        }

        /// <summary>Layout pixels to world units, as SpawnFoes places mobs.</summary>
        public static Vector2 PxToWorld(Vector2 px) => new Vector2(px.x / Ppu, -px.y / Ppu);

        /// <summary>Centre of minimap cell (cx, cy); a cell is 16 px = 1 world unit, rows top-down.</summary>
        public static Vector2 CellToWorld(int cx, int cy) => new Vector2(cx + 0.5f, -(cy + 0.5f));

        /// <summary>World point to the live map's cell; false off the map or with no live map.</summary>
        public static bool WorldToCell(Vector2 w, out int cx, out int cy)
        {
            cx = Mathf.FloorToInt(w.x);
            cy = Mathf.FloorToInt(-w.y);
            return _live != null && cx >= 0 && cy >= 0 && cx < _live.NX && cy < _live.NY;
        }

        /// <summary>Edit-mode check: builds a map off screen and returns its minimap cells. Refused while a map is live.</summary>
        public static bool BakeMinimap(string mapId, out Color32[] cells, out bool[] blocked, out int nx, out int ny)
        {
            cells = null;
            blocked = null;
            nx = ny = 0;
            var def = OutdoorMaps.Find(mapId);
            if (_live != null || string.IsNullOrEmpty(def.id)) return false;
            var root = new GameObject("CampMapMinimap");
            var map = root.AddComponent<CampMap>();
            map._def = def;
            map.Build(false);
            map.MinimapCells(out cells, out blocked);
            nx = map.NX;
            ny = map.NY;
            DestroyImmediate(root);
            ClearOwned(true);
            return true;
        }

        // Each kind takes the mean colour of this map's own fill art; cliff, plateau and water block the flag.
        void MinimapCells(out Color32[] cells, out bool[] blocked)
        {
            var grass = Mean("Fill_Grass", new Color32(0x3E, 0x6B, 0x3A, 255));
            var dark = Mean("Fill_Dark", Shade(grass, 0.8f));
            var forest = Shade(Mean("Fill_Forest", dark), 0.75f);
            var dirt = Mean("Fill_Dirt", new Color32(0xB8, 0x9A, 0x6A, 255));
            // A sand path on sand ground would vanish at 4 px per cell: push it away from the grass.
            if (Math.Abs(Luma(dirt) - Luma(grass)) < 32f) dirt = Shade(dirt, Luma(grass) > 128f ? 0.78f : 1.3f);
            var water = Mean("Fill_Water", new Color32(0x3A, 0x6E, 0x9A, 255));
            var cliff = Shade(Mean("Cliff_Face", dark), 0.7f);
            var plateau = Shade(dark, 0.85f);
            var bridge = new Color32(0x8A, 0x6A, 0x44, 255);
            cells = new Color32[NX * NY];
            blocked = new bool[NX * NY];
            for (int i = 0; i < cells.Length; i++)
            {
                var k = (Kind)_kind[i];
                cells[i] = k == Kind.Grass ? grass
                    : k == Kind.Dark ? dark
                    : k == Kind.Forest ? forest
                    : k == Kind.Dirt ? dirt
                    : k == Kind.Water ? water
                    : k == Kind.Cliff ? cliff
                    : k == Kind.Plateau ? plateau
                    : Mean("Fill_" + k, NewKindFallback(k));
                blocked[i] = k == Kind.Water || k == Kind.Cliff || k == Kind.Plateau || Blocks(k);
            }
            for (int b = 0; b < _bridges.Count; b++)
            {
                var br = _bridges[b];
                for (int cy = Math.Max(0, br.y0 / 16); cy <= Math.Min(NY - 1, br.y1 / 16); cy++)
                for (int cx = Math.Max(0, br.x0 / 16); cx <= Math.Min(NX - 1, br.x1 / 16); cx++)
                {
                    cells[cy * NX + cx] = bridge;
                    blocked[cy * NX + cx] = false;
                }
            }
        }

        static Color32 NewKindFallback(Kind k)
        {
            int rgb = k == Kind.Sand ? 0xE0C890 : k == Kind.Shallow ? 0x5AA8C8 : k == Kind.Deep ? 0x2A5A8A
                : k == Kind.Lava ? 0xC8582A : k == Kind.Ice ? 0xC8E0F0 : 0x1A1A22;
            return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8 & 255), (byte)(rgb & 255), 255);
        }

        public struct MapStats
        {
            public int nx, ny, objects, flats, missing;
            public long ms;
            public string[] kinds;
            public bool[] blocked;
            public List<Rect> blockers;
            public float open;
            public Color32[] ground; // top-down rows, nx*16 wide; only when BakeStats(..., keepGround: true)
        }

        /// <summary>Edit-mode check: builds a map off screen (layoutJson null = its own layout file). Refused while a map is live.</summary>
        public static bool BakeStats(string mapId, string layoutJson, out MapStats stats, bool keepGround = false)
        {
            stats = default;
            var def = OutdoorMaps.Find(mapId);
            if (_live != null || string.IsNullOrEmpty(def.id)) return false;
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var root = new GameObject("CampMapStats");
            var map = root.AddComponent<CampMap>();
            map._def = def;
            map._json = layoutJson;
            map.Build(false);
            stats.ms = clock.ElapsedMilliseconds;
            stats.nx = map.NX;
            stats.ny = map.NY;
            stats.objects = root.GetComponentsInChildren<Transform>(true).Length - 1;
            stats.flats = map._flats;
            if (keepGround)
            {
                stats.ground = new Color32[map._buf.Length];
                int gw = map.NX * 16, gh = map._buf.Length / gw;
                for (int y = 0; y < gh; y++) System.Array.Copy(map._buf, (gh - 1 - y) * gw, stats.ground, y * gw, gw);
            }
            stats.missing = map._missing;
            stats.kinds = new string[map._kind.Length];
            for (int i = 0; i < stats.kinds.Length; i++) stats.kinds[i] = ((Kind)map._kind[i]).ToString();
            map.MinimapCells(out _, out stats.blocked);
            int open = 0;
            for (int i = 0; i < stats.blocked.Length; i++) if (!stats.blocked[i]) open++;
            stats.open = stats.blocked.Length == 0 ? 0f : open / (float)stats.blocked.Length;
            stats.blockers = new List<Rect>();
            var host = root.transform.Find("Blockers");
            if (host != null)
                foreach (var box in host.GetComponents<BoxCollider2D>())
                    stats.blockers.Add(new Rect(box.offset - box.size / 2f, box.size));
            DestroyImmediate(root);
            ClearOwned(true);
            return true;
        }

        Color32 Mean(string name, Color32 fallback)
        {
            if (!_art.TryGetValue(name, out var art) || art.pix == null) return fallback;
            long r = 0, g = 0, b = 0, n = 0;
            for (int i = 0; i < art.pix.Length; i++)
            {
                var c = art.pix[i];
                if (c.a < 128) continue;
                r += c.r;
                g += c.g;
                b += c.b;
                n++;
            }
            return n == 0 ? fallback : new Color32((byte)(r / n), (byte)(g / n), (byte)(b / n), 255);
        }

        static Color32 Shade(Color32 c, float f) => new Color32((byte)Math.Min(255f, c.r * f), (byte)Math.Min(255f, c.g * f), (byte)Math.Min(255f, c.b * f), 255);

        static float Luma(Color32 c) => 0.299f * c.r + 0.587f * c.g + 0.114f * c.b;

        public static string Shoot(string dir)
        {
            System.IO.Directory.CreateDirectory(dir);
            var root = new GameObject("CampShot");
            var map = root.AddComponent<CampMap>();
            map.Build(false);
            string report = map.Report();
            Shot(dir, "01-portal", 47.5f, -68.25f);
            Shot(dir, "02-yard", 47.5f, -36.2f);
            Shot(dir, "03-waterfall", 81f, -36.5f);
            Shot(dir, "04-gather", 20f, -17.8f);
            DestroyImmediate(root);
            ClearOwned(true);
            return report;
        }

        static void Shot(string dir, string name, float x, float y)
        {
            var go = new GameObject("shotcam");
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 8f;
            cam.transform.position = new Vector3(x, y, -10f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.05f, 0.07f, 0.08f, 1f);
            cam.cullingMask = ~0;
            var rt = new RenderTexture(1280, 720, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var img = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            img.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            img.Apply(false);
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir, name + ".png"), img.EncodeToPNG());
            RenderTexture.active = null;
            cam.targetTexture = null;
            DestroyImmediate(img);
            DestroyImmediate(rt);
            DestroyImmediate(go);
        }

        static void ClearOwned(bool immediate)
        {
            for (int i = 0; i < Owned.Count; i++)
            {
                if (Owned[i] == null) continue;
                if (immediate) DestroyImmediate(Owned[i]);
                else Destroy(Owned[i]);
            }
            Owned.Clear();
        }

        string Report()
        {
            double h0 = Hash01(0, 0, 1);
            return "h0=" + h0.ToString("F6", CultureInfo.InvariantCulture)
                + " water=" + _water + " dirt=" + _dirt + " dark=" + _dark + " forest=" + _forest
                + " props=" + _props + " mobs=" + _mobs.Count + " missing=" + _missing
                + (string.IsNullOrEmpty(_missingNames) ? "" : " [" + _missingNames + "]");
        }

        void Build(bool live)
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            if (string.IsNullOrEmpty(_def.id)) _def = OutdoorMaps.Find("Camp");
            string layout = _json ?? Resources.Load<TextAsset>(_def.layoutRes)?.text ?? "";
            ReadSize(layout);
            LoadArt();
            Parse(layout);
            BakeGround();
            BuildBlockers();
            PlaceProps();
            PlaceExtras();
            if (live) Debug.Log("CampMap " + Report() + " ms=" + clock.ElapsedMilliseconds);
        }

        /// <summary>Reads "size": [w, h] (pixels) and allocates the per-column and per-cell tables.</summary>
        void ReadSize(string json)
        {
            var js = new Js(json);
            if (!string.IsNullOrEmpty(json) && js.Seek("size"))
            {
                js.Eat('[');
                int w = (int)js.Num();
                js.Eat(',');
                int h = (int)js.Num();
                if (w >= 16 && h >= 16)
                {
                    W = w;
                    H = h;
                }
            }
            NX = W / 16;
            NY = H / 16;
            _rim = new int[W];
            _base = new int[W];
            _kind = new byte[NX * NY];
        }

        void LoadArt()
        {
            var csv = Resources.Load<TextAsset>(_def.manifestRes);
            if (csv == null) return;
            var lines = csv.text.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0) continue;
                var p = line.Split(',');
                if (p.Length < 8) continue;
                string file = p[0].Trim();
                string name = System.IO.Path.GetFileNameWithoutExtension(file);
                string res = _def.artRoot + file.Replace('\\', '/').Replace(".png", "");
                var tex = Resources.Load<Texture2D>(res);
                if (tex == null)
                {
                    var sprite = Resources.Load<Sprite>(res);
                    if (sprite != null) tex = sprite.texture;
                }
                var art = new Art
                {
                    tex = tex,
                    w = tex != null ? tex.width : 0,
                    h = tex != null ? tex.height : 0,
                    frames = Int(p[3], 1),
                    fw = Int(p[4], 16),
                    fh = Int(p[5], 16),
                    pivX = Float(p[6], 0.5f),
                    pivY = Float(p[7], 0.5f),
                    fps = Fps(line)
                };
                if (tex != null && tex.isReadable)
                {
                    var up = tex.GetPixels32();
                    art.pix = new Color32[up.Length];
                    for (int y = 0; y < art.h; y++)
                        Array.Copy(up, y * art.w, art.pix, (art.h - 1 - y) * art.w, art.w);
                }
                _art[name] = art;
            }
        }

        void Parse(string json)
        {
            if (string.IsNullOrEmpty(json)) return;
            var js = new Js(json);
            if (js.Seek("clears")) ReadEllipses(js, _ell);
            if (js.Seek("patches")) ReadEllipses(js, _ell);
            if (js.Seek("paths")) ReadPaths(js);
            if (js.Seek("stream")) _stream.AddRange(ReadPairs(js));
            if (js.Seek("ponds")) ReadEllipses(js, _ponds);
            if (js.Seek("waterfallX")) _fallX = (int)js.Num();
            if (js.Seek("bridges")) ReadBridges(js);
            if (js.Seek("portal"))
            {
                js.Eat('[');
                float px = js.Num();
                js.Eat(',');
                _portal = new Vector2(px, js.Num());
            }
            js = new Js(json);
            if (js.Seek("secretChest"))
            {
                js.Eat('[');
                float sx = js.Num();
                js.Eat(',');
                _secret = new Vector2(sx, js.Num());
            }
            js = new Js(json);
            if (js.Seek("fires"))
            {
                js.Eat('[');
                while (js.Next() == '{')
                {
                    float x = 0, y = 0;
                    js.Eat('{');
                    while (js.Next() != '}' && js.Next() != '\0')
                    {
                        string key = js.Str();
                        js.Eat(':');
                        if (key == "x") x = js.Num();
                        else if (key == "y") y = js.Num();
                        else js.SkipValue();
                        if (js.Next() == ',') js.Eat(',');
                    }
                    js.Eat('}');
                    _fires.Add(new Vector2(x, y));
                    if (js.Next() == ',') js.Eat(',');
                }
            }
            // v2 keys: each optional; a layout without them renders as before.
            js = new Js(json);
            if (js.Seek("cliff")) _cliff = js.Bool();
            js = new Js(json);
            if (js.Seek("border")) _border = js.Bool();
            js = new Js(json);
            if (js.Seek("tallGrass")) _tallGrass = js.Num();
            js = new Js(json);
            if (js.Seek("cleanEdges")) _cleanEdges = js.Bool();
            js = new Js(json);
            if (js.Seek("zones")) ReadZones(js);
            // "flats": [{"flat":"Decals","f":4,"x":..,"y":..}] are baked into the ground; the key is never "sprite",
            // so the item regex below cannot turn them into GameObjects.
            foreach (Match m in Regex.Matches(json, "\"flat\"\\s*:\\s*\"([^\"]+)\"\\s*,\\s*(?:\"f\"\\s*:\\s*(\\d+)\\s*,\\s*)?\"x\"\\s*:\\s*(-?\\d+)\\s*,\\s*\"y\"\\s*:\\s*(-?\\d+)"))
                _flatList.Add((m.Groups[1].Value, m.Groups[2].Success ? int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) : 0,
                    int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture), int.Parse(m.Groups[4].Value, CultureInfo.InvariantCulture)));
            foreach (Match m in Regex.Matches(json, "\"sprite\"\\s*:\\s*\"([^\"]+)\"\\s*,\\s*\"x\"\\s*:\\s*(-?\\d+)\\s*,\\s*\"y\"\\s*:\\s*(-?\\d+)"))
            {
                _itemNames.Add(m.Groups[1].Value);
                _items.Add(new Vector3(
                    float.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture),
                    float.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture), 0));
            }
            foreach (Match m in Regex.Matches(json, "\"mob\"\\s*:\\s*\"([^\"]+)\"\\s*,\\s*\"sheet\"\\s*:\\s*\"[^\"]+\"\\s*,\\s*\"x\"\\s*:\\s*(-?\\d+)\\s*,\\s*\"y\"\\s*:\\s*(-?\\d+)\\s*,\\s*\"lv\"\\s*:\\s*(\\d+)\\s*,\\s*\"boss\"\\s*:\\s*(true|false)\\s*,\\s*\"home\"\\s*:\\s*\\[[\\s\\S]*?\\]\\s*,\\s*\"radius\"\\s*:\\s*(\\d+)"))
            {
                _mobs.Add(new Mob
                {
                    name = m.Groups[1].Value,
                    x = float.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture),
                    y = float.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture),
                    lv = int.Parse(m.Groups[4].Value, CultureInfo.InvariantCulture),
                    boss = m.Groups[5].Value == "true",
                    leash = float.Parse(m.Groups[6].Value, CultureInfo.InvariantCulture)
                });
            }
        }

        readonly List<Vector3> _items = new List<Vector3>();
        readonly List<string> _itemNames = new List<string>();
        readonly List<Mob> _mobs = new List<Mob>();

        struct Mob
        {
            public string name;
            public float x, y, leash;
            public int lv;
            public bool boss;
        }

        public static int SpawnFoes(EnemySpawner spawner)
        {
            if (_live == null || spawner == null) return 0;
            int n = 0;
            for (int i = 0; i < _live._mobs.Count; i++)
            {
                var m = _live._mobs[i];
                if (m.name.IndexOf("Archer", StringComparison.Ordinal) >= 0)
                    _live.Place("Archer_Platform", m.x, m.y + 30f, -1);
                var pos = new Vector2(m.x / Ppu, -m.y / Ppu);
                if (_live.IsCave) m.lv = CaveLevel();
                var go = spawner.SpawnCampMob(m.name, pos, m.lv, m.boss, m.leash);
                if (go == null) continue;
                _live.HookFoe(go, m);
                n++;
            }
            return n;
        }

        public static void BeginTraining()
        {
            if (_live != null) _live._training = true;
        }

        readonly List<Mob> _return = new List<Mob>();
        readonly List<float> _returnAt = new List<float>();
        bool _training;

        // On the big maps, mobs far from the hero sleep: their AI is switched off until the hero comes back within range.
        const float SleepRange = 40f, SleepTick = 0.5f;
        /// <summary>Units past the camera view inside which a mob on a big map stays drawn.</summary>
        public const float ViewMargin = 2f;
        const float WakeHold = 8f; // a hit keeps a mob awake this long, wherever the hero is
        // Mobs off the camera are hidden: their sprites, animator, sorter, visual and name label are switched off.
        class Foe
        {
            public EnemyController ai;
            public Health health;
            public EnemyVisual visual;
            public float wokeUntil;
            public bool hidden;
            public readonly List<Renderer> offR = new List<Renderer>();
            public readonly List<Behaviour> offB = new List<Behaviour>();
        }
        readonly List<Foe> _foes = new List<Foe>();
        float _sleepAt;
        // The AI drops its hit handler while asleep, so a waking hit is passed on to it here.
        static readonly System.Reflection.MethodInfo AiOnHit =
            typeof(EnemyController).GetMethod("OnDamaged", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

        void HookFoe(GameObject go, Mob mob)
        {
            var health = go.GetComponent<Health>();
            if (health == null) return;
            var ai = go.GetComponent<EnemyController>();
            if (ai != null)
            {
                var foe = new Foe { ai = ai, health = health, visual = go.GetComponent<EnemyVisual>() };
                _foes.Add(foe);
                health.Damaged += (h, amount, point) =>
                {
                    foe.wokeUntil = Time.time + WakeHold;
                    if (foe.ai == null || foe.ai.enabled) return;
                    foe.ai.enabled = true;
                    AiOnHit?.Invoke(foe.ai, new object[] { h, amount, point });
                };
                health.Died += _ =>
                {
                    bool wasHidden = foe.hidden;
                    Show(foe);
                    if (foe.ai != null) foe.ai.enabled = true;
                    if (wasHidden && foe.visual != null) foe.visual.NotifyDeath();
                };
            }
            var tint = ExploreRegion.MobTint(_def.id, mob.name, mob.boss);
            var sr = go.GetComponent<SpriteRenderer>();
            if (sr != null && tint != Color.white) sr.color = tint;
            if (mob.boss && ExploreRegion.Live != null) health.Died += _ => { if (ExploreRegion.Live != null) ExploreRegion.Live.BossDefeated(); };
            bool cave = IsCave;
            if (mob.boss && !cave) health.Died += _ => GemDrops.FieldBoss(UnityEngine.Random.value, UnityEngine.Random.Range(0, 3));
            int exp = (mob.boss ? 25 : 6 + mob.lv * 2) * (cave ? CaveRun.ExpMul : 1);
            health.Died += _ =>
            {
                if (!_training) return;
                WorldSave.AddExp(exp);
                // Việc 4: the training cave gives double exp, no drops, and brings mobs back in 15 s.
                if (!cave) ScrollDrops.OnMobKilled(mob.boss);
                if (mob.boss && !cave) EntryRules.OnFieldBoss();
                _return.Add(mob);
                _returnAt.Add(Time.time + (cave ? CaveRun.Respawn : mob.boss ? 600f : 45f));
            };
        }

        /// <summary>True when a world point of the live map is on blocking ground (deep water, lava, void) off every bridge — the same cells the blocker boxes cover.</summary>
        public static bool LiveBlocked(Vector2 world)
        {
            if (_live == null) return false;
            int cx = Mathf.FloorToInt(world.x), cy = Mathf.FloorToInt(-world.y);
            if (cx < 0 || cy < 0 || cx >= _live.NX || cy >= _live.NY) return false;
            return Blocks((Kind)_live._kind[cy * _live.NX + cx]) && !_live.OnBridge(cx * 16 + 8, cy * 16 + 8);
        }

        /// <summary>Blink landing on the live map: stops on the near bank instead of in lava or deep water.</summary>
        public static Vector2 ClampLanding(Vector2 from, Vector2 to) => _live == null ? to : SafeLanding(from, to, LiveBlocked);

        const float LandBody = 0.45f;

        /// <summary>The farthest point from `from` towards `to` whose way, and one body width past it, stays off blocked ground.</summary>
        public static Vector2 SafeLanding(Vector2 from, Vector2 to, Func<Vector2, bool> blocked)
        {
            Vector2 d = to - from;
            float len = d.magnitude;
            if (blocked == null || len < 0.001f) return to;
            Vector2 dir = d / len;
            for (float t = 0.15f; t <= len + LandBody; t += 0.15f)
                if (blocked(from + dir * t)) return from + dir * Mathf.Clamp(t - LandBody, 0f, len);
            return blocked(to + dir * LandBody) ? from + dir * Mathf.Max(0f, len - LandBody) : to;
        }

        /// <summary>Nearest point to p with a body width and the drawn rim of open ground round it; p itself when it is open.</summary>
        public static bool NearestOpen(Vector2 p, Func<Vector2, bool> blocked, out Vector2 q)
        {
            const float room = 0.8f; // body plus the lava rim drawn into the open cell
            q = p;
            if (blocked == null || !blocked(p)) return true;
            for (float r = 0.25f; r <= 8f; r += 0.25f)
                for (int a = 0; a < 24; a++)
                {
                    float ang = a * Mathf.PI / 12f;
                    var c = p + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * r;
                    if (blocked(c) || blocked(c + Vector2.right * room) || blocked(c + Vector2.left * room)
                        || blocked(c + Vector2.up * room) || blocked(c + Vector2.down * room)) continue;
                    q = c;
                    return true;
                }
            return false;
        }

        // A teleport, knockback or spawn can still drop the hero inside a blocked cell: push it back onto open ground.
        static void KeepOffBlocked(GameObject hero)
        {
            Vector2 p = hero.transform.position;
            if (!LiveBlocked(p) || !NearestOpen(p, LiveBlocked, out var q)) return;
            hero.transform.position = new Vector3(q.x, q.y, hero.transform.position.z);
            var rb = hero.GetComponent<Rigidbody2D>();
            if (rb != null) { rb.position = q; rb.linearVelocity = Vector2.zero; }
        }

        void Update()
        {
            var hero = _live == this ? GameObject.FindGameObjectWithTag("Player") : null;
            if (hero != null) KeepOffBlocked(hero);
            if (hero != null && NX >= 200 && Time.time >= _sleepAt) SleepFarFoes(hero.transform.position);
            if (_live == this && NX >= 200) HideOffCamera();
            if (!_training || _return.Count == 0) return;
            var spawner = LevelFlow.Instance != null ? LevelFlow.Instance.Spawner : null;
            if (hero == null || spawner == null) return;
            var hp = hero.GetComponent<Health>();
            if (hp != null && hp.IsDead && !ReviveDialog.Handles)
            {
                hp.ReviveFull();
                hero.transform.position = new Vector3(_portal.x / Ppu, -_portal.y / Ppu, hero.transform.position.z);
            }
            for (int i = _return.Count - 1; i >= 0; i--)
            {
                if (Time.time < _returnAt[i]) continue;
                var mob = _return[i];
                var pos = new Vector2(mob.x / Ppu, -mob.y / Ppu);
                if (Vector2.Distance(hero.transform.position, pos) < 12f) continue;
                if (IsCave) mob.lv = CaveLevel();
                var go = spawner.SpawnCampMob(mob.name, pos, mob.lv, mob.boss, mob.leash);
                if (go == null) continue;
                HookFoe(go, mob);
                _return.RemoveAt(i);
                _returnAt.RemoveAt(i);
            }
        }

        void SleepFarFoes(Vector2 hero)
        {
            _sleepAt = Time.time + SleepTick;
            for (int i = _foes.Count - 1; i >= 0; i--)
            {
                var foe = _foes[i];
                var ai = foe.ai;
                if (ai == null) { _foes.RemoveAt(i); continue; }
                if (foe.health != null && foe.health.IsDead) continue;
                bool awake = Time.time < foe.wokeUntil || Vector2.Distance(hero, ai.transform.position) <= SleepRange;
                if (ai.enabled == awake) continue;
                ai.enabled = awake;
                if (!awake && ai.TryGetComponent<Rigidbody2D>(out var rb)) rb.linearVelocity = Vector2.zero;
            }
        }

        // Every frame on the big maps: hide mobs past the camera view (plus ViewMargin), show them as they come near it.
        void HideOffCamera()
        {
            var cam = Camera.main;
            if (cam == null) return;
            float hw = cam.orthographicSize * cam.aspect + ViewMargin, hh = cam.orthographicSize + ViewMargin;
            Vector2 c = cam.transform.position;
            for (int i = 0; i < _foes.Count; i++)
            {
                var foe = _foes[i];
                if (foe.ai == null) continue;
                if (foe.health != null && foe.health.IsDead) { Show(foe); continue; }
                Vector2 d = (Vector2)foe.ai.transform.position - c;
                bool inView = Mathf.Abs(d.x) <= hw && Mathf.Abs(d.y) <= hh;
                if (inView == !foe.hidden) continue;
                if (inView) Show(foe); else Hide(foe);
            }
        }

        static void Hide(Foe foe)
        {
            if (foe.hidden) return;
            foe.hidden = true;
            foreach (var r in foe.ai.GetComponentsInChildren<Renderer>())
                if (r.enabled && r.gameObject.name != "Warn") { r.enabled = false; foe.offR.Add(r); } // the AI owns its warn mark
            foreach (var b in foe.ai.GetComponents<Behaviour>())
                if (b.enabled && (b is Animator || b is EnemyVisual || b is SpriteSorter || b is EnemyWorldUI)) { b.enabled = false; foe.offB.Add(b); }
        }

        static void Show(Foe foe)
        {
            if (!foe.hidden) return;
            foe.hidden = false;
            foreach (var r in foe.offR) if (r != null) r.enabled = true;
            foreach (var b in foe.offB) if (b != null) b.enabled = true;
            foe.offR.Clear();
            foe.offB.Clear();
        }

        void BakeGround()
        {
            for (int x = 0; x < W && _cliff; x++)
            {
                _rim[x] = 24 + (int)Math.Floor(Fbm(x / 46.0, 3.3, 1) * 14.0);
                _base[x] = _rim[x] + 46 + (int)Math.Floor(Fbm(x / 21.0, 7.1, 2) * 9.0);
            }
            for (int cy = 0; cy < NY; cy++)
            for (int cx = 0; cx < NX; cx++)
            {
                int px = cx * 16 + 8;
                int py = cy * 16 + 8;
                Kind k;
                if (py < _rim[px]) k = Kind.Plateau;
                else if (py < _base[px]) k = Kind.Cliff;
                else if (Any(cx, cy, WaterAt)) k = Kind.Water;
                else if (Any(cx, cy, DirtAt)) k = Kind.Dirt;
                else
                {
                    double edge = Math.Min(px, Math.Min(W - px, H - py));
                    if (!_cliff) edge = Math.Min(edge, py);
                    double forest = Math.Clamp((120.0 - edge) / 70.0, 0, 1);
                    double wx = (Fbm(px / 38.0, py / 38.0, 41) - 0.5) * 1.5;
                    double wy = (Fbm(px / 38.0 + 9.0, py / 38.0, 42) - 0.5) * 1.5;
                    double n = Fbm(px / 74.0 + wx, py / 74.0 + wy, 13) - forest * 0.3;
                    k = forest > 0.55 ? Kind.Forest : n < 0.42 ? Kind.Dark : Kind.Grass;
                }
                _kind[cy * NX + cx] = (byte)k;
            }
            // Zones paint over the noise base in list order; paths and clears stay on walkable zones only.
            // The road test is the same for every zone that covers a cell, so it is worked out once per cell.
            var onRoad = new sbyte[NX * NY];
            for (int z = 0; z < _zones.Count; z++)
            for (int cy = 0; cy < NY; cy++)
            for (int cx = 0; cx < NX; cx++)
            {
                if (!InZone(_zones[z], cx * 16 + 8, cy * 16 + 8)) continue;
                var k = _zones[z].kind;
                if (!Blocks(k) && k != Kind.Water && k != Kind.Cliff && k != Kind.Plateau)
                {
                    int ci = cy * NX + cx;
                    if (onRoad[ci] == 0) onRoad[ci] = (sbyte)(Any(cx, cy, DirtAt) ? 1 : -1);
                    if (onRoad[ci] > 0) k = Kind.Dirt;
                }
                _kind[cy * NX + cx] = (byte)k;
            }
            for (int i = 0; i < _kind.Length; i++)
            {
                var k = (Kind)_kind[i];
                if (k == Kind.Water) _water++;
                else if (k == Kind.Dirt) _dirt++;
                else if (k == Kind.Dark) _dark++;
                else if (k == Kind.Forest) _forest++;
            }

            _buf = new Color32[W * H];
            var g0 = new Color32(0x2c, 0x4a, 0x47, 255);
            for (int i = 0; i < _buf.Length; i++) _buf[i] = g0;
            for (int cy = 0; cy < NY; cy++)
            for (int cx = 0; cx < NX; cx++)
            {
                string fill = FillName((Kind)_kind[cy * NX + cx]);
                if (fill == null || !_art.TryGetValue(fill, out var sheet)) continue;
                int frame = (int)(Hash01(cx, cy, 3) * Math.Max(1, sheet.frames)) % Math.Max(1, sheet.frames);
                Stamp(cx * 16, cy * 16, sheet, frame);
            }
            for (int i = -1; i < NX; i++)
            for (int j = -1; j < NY; j++)
                StampDual(i, j);
            ScatterDecals();
            StampFlats();
            if (_cliff && _art.TryGetValue("Cliff_Face", out var cliff))
            {
                for (int col = 0; col < NX; col++)
                {
                    int jag = 1 + (int)(Hash01(col, 7, 4) * 3.0);
                    int top = _base[col * 16] - 56 + jag;
                    int variant = (int)(Hash01(col, 3, 4) * 6.0) % 6;
                    Stamp(col * 16, top, cliff, variant);
                }
            }
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(_buf);
            tex.Apply(false, false);
            Owned.Add(tex);
            var sprite = Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0f, 1f), Ppu, 0, SpriteMeshType.FullRect);
            Owned.Add(sprite);
            var ground = new GameObject("Ground");
            ground.transform.SetParent(transform, false);
            var sr = ground.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 0;
        }

        static string FillName(Kind k) =>
            k == Kind.Dirt ? "Fill_Dirt"
            : k == Kind.Water ? "Fill_Water"
            : k == Kind.Forest ? "Fill_Forest"
            : k == Kind.Dark || k == Kind.Plateau ? "Fill_Dark"
            : k == Kind.Grass ? "Fill_Grass"
            : k >= Kind.Sand ? "Fill_" + k : null;

        // Layer order for "cleanEdges": a dual tile is underpainted with its lowest kind.
        static int Rank(Kind k) =>
            k == Kind.Grass ? 0 : k == Kind.Dark || k == Kind.Plateau ? 1 : k == Kind.Forest ? 2 : k == Kind.Dirt ? 3
            : k == Kind.Water ? 4 : k == Kind.Sand ? 5 : k == Kind.Ice ? 6 : k == Kind.Shallow ? 7 : k == Kind.Deep ? 8
            : k == Kind.Lava ? 9 : k == Kind.Void ? 10 : 11;

        void StampDual(int i, int j)
        {
            Kind a = At(i, j), b = At(i + 1, j), c = At(i, j + 1), d = At(i + 1, j + 1);
            if (a == Kind.Cliff || b == Kind.Cliff || c == Kind.Cliff || d == Kind.Cliff) return;
            int dx = 8 + 16 * i, dy = 8 + 16 * j;
            if (_cleanEdges && !(a == b && b == c && c == d))
            {
                // Paint the lowest layer under the whole dual tile first, so the base squares of the
                // higher kinds cannot show through the transparent side of their overlays.
                Kind low = a;
                if (Rank(b) < Rank(low)) low = b;
                if (Rank(c) < Rank(low)) low = c;
                if (Rank(d) < Rank(low)) low = d;
                string fill = FillName(low);
                if (fill != null && _art.TryGetValue(fill, out var under))
                    Stamp(dx, dy, under, (int)(Hash01(i, j, 3) * Math.Max(1, under.frames)) % Math.Max(1, under.frames));
            }
            int dark = Mask(a, b, c, d, k => k == Kind.Dark || k == Kind.Forest || k == Kind.Plateau);
            int forest = Mask(a, b, c, d, k => k == Kind.Forest);
            int dirt = Mask(a, b, c, d, k => k == Kind.Dirt);
            int water = Mask(a, b, c, d, k => k == Kind.Water);
            if (dark > 0 && dark < 15 && _art.TryGetValue("Dual_GrassToDark", out var darkSheet))
                Stamp(dx, dy, darkSheet, dark);
            if (forest > 0 && forest < 15 && _art.TryGetValue("Dual_DarkToForest_Overlay", out var forestSheet))
                Stamp(dx, dy, forestSheet, forest);
            if (dirt > 0 && dirt < 15 && _art.TryGetValue("Dual_GrassToDirt_Overlay", out var dirtSheet))
                Stamp(dx, dy, dirtSheet, dirt);
            if (water > 0 && water < 15 && _art.TryGetValue("Dual_GrassToWater_Overlay", out var waterSheet))
                Stamp(dx, dy, waterSheet, water);
            for (int n = 0; n < NewKinds.Length; n++)
            {
                var kind = NewKinds[n];
                int mask = Mask(a, b, c, d, k => k == kind);
                if (mask > 0 && mask < 15 && _art.TryGetValue("Dual_GrassTo" + kind + "_Overlay", out var sheet))
                    Stamp(dx, dy, sheet, mask);
            }
        }

        void StampFlats()
        {
            for (int i = 0; i < _flatList.Count; i++)
            {
                var (name, f, x, y) = _flatList[i];
                if (!_art.TryGetValue(name, out var art) || art.pix == null)
                {
                    _missing++;
                    if (_missingNames.Length < 80 && !_missingNames.Contains(name))
                        _missingNames += (_missingNames.Length == 0 ? "" : ",") + name;
                    continue;
                }
                int frame = Math.Max(1, art.frames) == 1 ? 0 : f % art.frames;
                Stamp((int)Math.Round(x - art.pivX * art.fw), (int)Math.Round(y - (1f - art.pivY) * art.fh), art, frame);
                _flats++;
            }
        }

        void ScatterDecals()
        {
            _art.TryGetValue("Decals", out var decals);
            for (int cy = 0; cy < NY; cy++)
            for (int cx = 0; cx < NX; cx++)
            {
                Kind k = (Kind)_kind[cy * NX + cx];
                if (k != Kind.Grass && k != Kind.Dark && k != Kind.Forest) continue;
                if (decals.tex != null && Hash01(cx, cy, 21) < 0.22)
                {
                    int frame = (int)(Hash01(cx, cy, 22) * decals.frames) % Math.Max(1, decals.frames);
                    int jx = (int)(Hash01(cx, cy, 23) * 12);
                    int jy = (int)(Hash01(cx, cy, 24) * 12);
                    Stamp(cx * 16 + jx, cy * 16 + jy, decals, frame);
                }
            }
        }

        void PlaceProps()
        {
            int n = Math.Min(_items.Count, _itemNames.Count);
            for (int i = 0; i < n; i++)
                Place(_itemNames[i], _items[i].x, _items[i].y, 0);
        }

        void PlaceExtras()
        {
            if (_def.id == "Camp") Place("Tent_Ruined", _secret.x, _secret.y, -2);
            for (int i = 0; i < _fires.Count; i++)
            {
                Place("FireRing_Big", _fires[i].x, _fires[i].y, -1);
                Place("Fire_Big", _fires[i].x, _fires[i].y, 2);
                Place("Glow_Warm", _fires[i].x, _fires[i].y, 1);
            }
            if (_cliff)
            {
                int top = _rim[Mathf.Clamp(_fallX, 0, W - 1)];
                int bot = _base[Mathf.Clamp(_fallX, 0, W - 1)];
                for (int y = top; y < bot; y += 40)
                    Place("Waterfall", _fallX, y, 1);
                Place("Waterfall_Foam", _fallX, bot, 2);
            }
            for (int i = 0; i < _bridges.Count; i++)
            {
                var b = _bridges[i];
                if (!b.hor)
                {
                    for (int y = b.y0; y < b.y1; y += 16)
                        Place("Bridge_Deck_V", (b.x0 + b.x1) / 2, y, 1);
                    continue;
                }
                for (int x = b.x0; x < b.x1; x += 16)
                {
                    Place("Bridge_Deck_H", x, b.y1, 1);
                    Place("Bridge_Rail_H", x, b.y0, 2);
                }
            }
            for (int col = 1; col < NX && _cliff; col += 3)
            {
                if (Hash01(col, 9, 6) > 0.55) continue;
                int vine = (int)(Hash01(col, 8, 6) * 4) % 4;
                Place("Vine_" + vine, col * 16 + 4, _rim[col * 16], 3);
            }
            PlaceGrass();
            var dust = SpriteNamed("Px_White");
            if (dust != null) gameObject.AddComponent<CampDust>().Init(dust);
        }

        void PlaceGrass()
        {
            if (!_art.TryGetValue("TallGrass", out var art) || art.tex == null) return;
            var light = new[] { Frame(ref art, 0), Frame(ref art, 1), Frame(ref art, 2) };
            var dark = new[] { Frame(ref art, 3), Frame(ref art, 4), Frame(ref art, 5) };
            _art["TallGrass"] = art;
            for (int cy = 0; cy < NY; cy++)
            for (int cx = 0; cx < NX; cx++)
            {
                Kind k = (Kind)_kind[cy * NX + cx];
                if (k != Kind.Grass && k != Kind.Dark) continue;
                if (Hash01(cx, cy, 25) > _tallGrass) continue;
                float px = cx * 16 + 6;
                float py = cy * 16 + 8;
                var go = new GameObject("TallGrass");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(px / Ppu, -py / Ppu, 0f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = k == Kind.Grass ? light[0] : dark[0];
                var sorter = go.AddComponent<SpriteSorter>();
                sorter.baseOrder = 1;
                go.AddComponent<CampGrass>().Init(k == Kind.Grass ? light : dark, px, py);
                _props++;
            }
        }

        Sprite SpriteNamed(string name)
        {
            if (!_art.TryGetValue(name, out var art) || art.tex == null) return null;
            var sprite = Frame(ref art, 0);
            _art[name] = art;
            return sprite;
        }

        void Place(string name, float x, float y, int order)
        {
            if (name == "Stone_Full") name = "Wood_Full";
            else if (name == "Herb_Full") name = "Hide_Full";
            else if (name == "Stone_Depleted") name = "Wood_Depleted";
            else if (name == "Herb_Depleted") name = "Hide_Depleted";
            if (_art.ContainsKey(name + "_Trunk"))
            {
                Spawn(name + "_Trunk", x, y, 0, true, 7f, 4f);
                Spawn(name + "_Canopy", x, y, 2, false, 0, 0);
                Spawn("Tree_Shadow", x, y, -6, false, 0, 0);
                return;
            }
            bool bush = name.StartsWith("Bush");
            Spawn(name, x, y, order, bush, bush ? 9f : 0f, bush ? 4f : 0f);
            if (name == "Portal_Frame")
                Spawn("Portal_Swirl", x, y - 22f, 3, false, 0, 0);
        }

        void Spawn(string name, float x, float y, int order, bool body, float rx, float ry)
        {
            if (!_art.TryGetValue(name, out var art) || art.tex == null || !art.tex.isReadable)
            {
                _missing++;
                if (_missingNames.Length < 80 && !_missingNames.Contains(name))
                    _missingNames += (_missingNames.Length == 0 ? "" : ",") + name;
                return;
            }
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(x / Ppu, -y / Ppu, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Frame(ref art, 0);
            sr.sortingOrder = 4000 + order;
            var sorter = go.AddComponent<SpriteSorter>();
            sorter.baseOrder = order;
            if (name.EndsWith("_Canopy"))
                go.AddComponent<CampSway>().Init(0.55f, true, x, y);
            else if (name.StartsWith("Bush"))
                go.AddComponent<CampSway>().Init(0.35f, false, x, y);
            else if (name == "Flag_Tattered" && art.pix != null)
                go.AddComponent<CampFlag>().Init(art.pix, art.w, art.h, art.pivX, art.pivY);
            else if (art.frames > 1)
                go.AddComponent<CampFrames>().Init(Frames(ref art), art.fps);
            else if (name == "Glow_Warm")
                go.AddComponent<CampFlicker>();
            if (name == "Portal_Frame")
                go.AddComponent<CampGate>();
            if (name == "Fire_Big")
            {
                var spark = SpriteNamed("Px_White");
                if (spark != null) go.AddComponent<CampFireFx>().Init(spark);
            }
            if (name == "Chest_Closed")
                go.AddComponent<CampUse>().AsChest(SpriteNamed("Chest_Open"));
            if (name == "Wood_Full" || name == "Hide_Full")
                go.AddComponent<CampUse>().AsNode(SpriteNamed(name.Replace("_Full", "_Depleted")), name == "Wood_Full" ? "wood" : "hide");
            if (body && rx > 0f)
            {
                var box = go.AddComponent<BoxCollider2D>();
                box.size = new Vector2(rx * 2f / Ppu, ry * 2f / Ppu);
            }
            _art[name] = art;
            _props++;
        }

        Sprite Frame(ref Art art, int frame)
        {
            if (art.framesSprites == null || art.framesSprites.Length != Math.Max(1, art.frames))
                art.framesSprites = new Sprite[Math.Max(1, art.frames)];
            if (art.framesSprites[frame] != null) return art.framesSprites[frame];
            int cols = Math.Max(1, art.w / Math.Max(1, art.fw));
            int col = frame % cols;
            int row = frame / cols;
            int px = col * art.fw;
            int py = art.h - (row + 1) * art.fh;
            var sprite = Sprite.Create(art.tex, new Rect(px, py, art.fw, art.fh), new Vector2(art.pivX, art.pivY), Ppu, 0, SpriteMeshType.FullRect);
            Owned.Add(sprite);
            art.framesSprites[frame] = sprite;
            return sprite;
        }

        Sprite[] Frames(ref Art art)
        {
            int n = Math.Max(1, art.frames);
            var all = new Sprite[n];
            for (int i = 0; i < n; i++) all[i] = Frame(ref art, i);
            return all;
        }

        void Stamp(int dx, int dy, Art art, int frame)
        {
            if (art.pix == null || art.fw <= 0 || art.fh <= 0) return;
            int cols = Math.Max(1, art.w / art.fw);
            int col = frame % cols;
            int row = frame / cols;
            int sx = col * art.fw;
            int sy = row * art.fh;
            for (int y = 0; y < art.fh; y++)
            {
                int dy0 = dy + y;
                if ((uint)dy0 >= H) continue;
                int src = (sy + y) * art.w + sx;
                int dst = (H - 1 - dy0) * W;
                for (int x = 0; x < art.fw; x++)
                {
                    int dx0 = dx + x;
                    if ((uint)dx0 >= W) continue;
                    var c = art.pix[src + x];
                    if (c.a < 8) continue;
                    _buf[dst + dx0] = c;
                }
            }
        }

        Kind At(int cx, int cy)
        {
            if (cy < 0) return _cliff ? Kind.Plateau : At(cx, 0);
            if (cx < 0 || cx >= NX || cy >= NY) return Kind.Grass;
            return (Kind)_kind[cy * NX + cx];
        }

        static int Mask(Kind a, Kind b, Kind c, Kind d, Func<Kind, bool> isB)
        {
            return (isB(a) ? 1 : 0) + (isB(b) ? 2 : 0) + (isB(c) ? 4 : 0) + (isB(d) ? 8 : 0);
        }

        bool Any(int cx, int cy, Func<int, int, bool> pred)
        {
            for (int oy = 2; oy <= 14; oy += 6)
            for (int ox = 2; ox <= 14; ox += 6)
                if (pred(cx * 16 + ox, cy * 16 + oy)) return true;
            return false;
        }

        bool WaterAt(int x, int y) => WaterF(x, y) > 0;
        bool DirtAt(int x, int y) => DirtF(x, y) > 0;

        double DirtF(double x, double y)
        {
            double m = 1e9;
            for (int i = 0; i < _ell.Count; i++)
            {
                var e = _ell[i];
                double d = EllipseDist(x, y, e);
                if (d < 0 && e.isl && Math.Sqrt((x - e.x) * (x - e.x) + ((y - e.y) * 1.4) * ((y - e.y) * 1.4)) > 58)
                {
                    double n = Fbm(x / 24.0, y / 24.0, 17);
                    if (n > 0.6) d = Math.Max(d, (n - 0.6) * 160);
                }
                if (d < m) m = d;
            }
            for (int i = 0; i < _paths.Count; i++)
            {
                if (m < -4) break;
                double d = Poly(x, y, _paths[i].pts) - _paths[i].w;
                if (d < m) m = d;
            }
            return -m + (Fbm(x / 8.0, y / 8.0, 5) - 0.5) * 9.0;
        }

        double WaterF(double x, double y)
        {
            double v = -1e9;
            if (_stream.Count > 1) v = -(Poly(x, y, _stream) - 6 - Fbm(x / 14.0, y / 14.0, 9) * 4);
            for (int i = 0; i < _ponds.Count; i++)
                v = Math.Max(v, -EllipseDist(x, y, _ponds[i]) + (Fbm(x / 10.0, y / 10.0, 8) - 0.5) * 7);
            return v;
        }

        static double EllipseDist(double x, double y, Ell e)
        {
            double dx = (x - e.x) / e.rx;
            double dy = (y - e.y) / e.ry;
            return (Math.Sqrt(dx * dx + dy * dy) - 1.0) * Math.Min(e.rx, e.ry);
        }

        static double Poly(double x, double y, List<Vector2> pts)
        {
            double m = 1e9;
            for (int i = 0; i < pts.Count - 1; i++)
            {
                double d = Seg(x, y, pts[i].x, pts[i].y, pts[i + 1].x, pts[i + 1].y);
                if (d < m) m = d;
            }
            return m;
        }

        static double Seg(double px, double py, double ax, double ay, double bx, double by)
        {
            double dx = bx - ax, dy = by - ay;
            double l = dx * dx + dy * dy;
            double t = l > 0 ? ((px - ax) * dx + (py - ay) * dy) / l : 0;
            t = Math.Clamp(t, 0, 1);
            double qx = ax + dx * t - px, qy = ay + dy * t - py;
            return Math.Sqrt(qx * qx + qy * qy);
        }

        static double Hash01(int x, int y, int s)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393) ^ (uint)(y * 668265263) ^ (uint)((s + 7) * 0x5bd1e995);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return h / 4294967296.0;
            }
        }

        static double Vn(double x, double y, int s)
        {
            int xi = (int)Math.Floor(x);
            int yi = (int)Math.Floor(y);
            double xf = x - xi, yf = y - yi;
            double u = xf * xf * (3 - 2 * xf);
            double v = yf * yf * (3 - 2 * yf);
            double a = Hash01(xi, yi, s);
            double b = Hash01(xi + 1, yi, s);
            double c = Hash01(xi, yi + 1, s);
            double d = Hash01(xi + 1, yi + 1, s);
            return a + (b - a) * u + (c - a) * v + (a - b - c + d) * u * v;
        }

        static double Fbm(double x, double y, int s)
        {
            return Vn(x, y, s) * 0.55 + Vn(x * 2.03, y * 2.03, s + 11) * 0.28 + Vn(x * 4.1, y * 4.1, s + 23) * 0.17;
        }

        void ReadEllipses(Js js, List<Ell> dst)
        {
            js.Eat('[');
            while (js.Next() == '{')
            {
                var e = new Ell();
                js.Eat('{');
                while (js.Next() != '}' && js.Next() != '\0')
                {
                    string key = js.Str();
                    js.Eat(':');
                    if (key == "x") e.x = js.Num();
                    else if (key == "y") e.y = js.Num();
                    else if (key == "rx") e.rx = js.Num();
                    else if (key == "ry") e.ry = js.Num();
                    else if (key == "isl") e.isl = js.Bool();
                    else js.SkipValue();
                    if (js.Next() == ',') js.Eat(',');
                }
                js.Eat('}');
                dst.Add(e);
                if (js.Next() == ',') js.Eat(',');
            }
            js.Eat(']');
        }

        void ReadPaths(Js js)
        {
            js.Eat('[');
            while (js.Next() == '{')
            {
                var path = new Path { pts = new List<Vector2>() };
                js.Eat('{');
                while (js.Next() != '}' && js.Next() != '\0')
                {
                    string key = js.Str();
                    js.Eat(':');
                    if (key == "p") path.pts = ReadPairs(js);
                    else if (key == "w") path.w = js.Num();
                    else js.SkipValue();
                    if (js.Next() == ',') js.Eat(',');
                }
                js.Eat('}');
                _paths.Add(path);
                if (js.Next() == ',') js.Eat(',');
            }
            js.Eat(']');
        }

        void ReadBridges(Js js)
        {
            js.Eat('[');
            while (js.Next() == '{')
            {
                var b = new Bridge();
                js.Eat('{');
                while (js.Next() != '}' && js.Next() != '\0')
                {
                    string key = js.Str();
                    js.Eat(':');
                    if (key == "x0") b.x0 = (int)js.Num();
                    else if (key == "x1") b.x1 = (int)js.Num();
                    else if (key == "y0") b.y0 = (int)js.Num();
                    else if (key == "y1") b.y1 = (int)js.Num();
                    else if (key == "hor") b.hor = js.Bool();
                    else js.SkipValue();
                    if (js.Next() == ',') js.Eat(',');
                }
                js.Eat('}');
                _bridges.Add(b);
                if (js.Next() == ',') js.Eat(',');
            }
            js.Eat(']');
        }

        /// <summary>"zones": [{"kind":"lava","ell":[x,y,rx,ry]} | {"kind":..,"poly":[[x,y],..]} | {"kind":..,"path":[[x,y],..],"w":48}].</summary>
        void ReadZones(Js js)
        {
            js.Eat('[');
            while (js.Next() == '{')
            {
                var z = new Zone { shape = -1 };
                bool known = false;
                js.Eat('{');
                while (js.Next() != '}' && js.Next() != '\0')
                {
                    string key = js.Str();
                    js.Eat(':');
                    if (key == "kind")
                    {
                        string name = js.Str();
                        foreach (Kind k in Enum.GetValues(typeof(Kind)))
                            if (string.Equals(k.ToString(), name, StringComparison.OrdinalIgnoreCase)) { z.kind = k; known = true; }
                    }
                    else if (key == "ell")
                    {
                        js.Eat('[');
                        z.e.x = js.Num(); js.Eat(',');
                        z.e.y = js.Num(); js.Eat(',');
                        z.e.rx = js.Num(); js.Eat(',');
                        z.e.ry = js.Num();
                        js.Eat(']');
                        z.shape = 0;
                    }
                    else if (key == "poly") { z.pts = ReadPairs(js); z.shape = 1; }
                    else if (key == "path") { z.pts = ReadPairs(js); z.shape = 2; }
                    else if (key == "w") z.w = js.Num();
                    else js.SkipValue();
                    if (js.Next() == ',') js.Eat(',');
                }
                js.Eat('}');
                if (known && z.shape >= 0) _zones.Add(z);
                if (js.Next() == ',') js.Eat(',');
            }
            js.Eat(']');
        }

        bool InZone(Zone z, double x, double y)
        {
            if (z.shape == 0) return EllipseDist(x, y, z.e) < 0;
            if (z.shape == 2) return z.pts.Count > 1 && Poly(x, y, z.pts) <= z.w / 2;
            bool inside = false;
            var p = z.pts;
            for (int i = 0, j = p.Count - 1; i < p.Count; j = i++)
                if ((p[i].y > y) != (p[j].y > y) && x < (p[j].x - p[i].x) * (y - p[i].y) / (p[j].y - p[i].y) + p[i].x)
                    inside = !inside;
            return inside;
        }

        static bool Blocks(Kind k) => k == Kind.Deep || k == Kind.Lava || k == Kind.Void;

        bool OnBridge(int px, int py)
        {
            for (int i = 0; i < _bridges.Count; i++)
            {
                var b = _bridges[i];
                if (px >= b.x0 && px <= b.x1 && py >= b.y0 && py <= b.y1) return true;
            }
            return false;
        }

        /// <summary>One box per horizontal run of blocking cells (deep, lava, void), plus the map frame when "border" is on.</summary>
        void BuildBlockers()
        {
            GameObject host = null;
            BoxCollider2D Box(float x, float y, float w, float h)
            {
                if (host == null)
                {
                    host = new GameObject("Blockers");
                    host.transform.SetParent(transform, false);
                }
                var box = host.AddComponent<BoxCollider2D>();
                box.offset = new Vector2(x + w / 2f, y + h / 2f);
                box.size = new Vector2(w, h);
                return box;
            }
            for (int cy = 0; cy < NY; cy++)
            {
                int run = -1;
                for (int cx = 0; cx <= NX; cx++)
                {
                    bool b = cx < NX && Blocks((Kind)_kind[cy * NX + cx]) && !OnBridge(cx * 16 + 8, cy * 16 + 8);
                    if (b && run < 0) run = cx;
                    if (!b && run >= 0)
                    {
                        Box(run, -(cy + 1), cx - run, 1f);
                        run = -1;
                    }
                }
            }
            if (!_border) return;
            Box(-1f, -NY, 1f, NY);
            Box(NX, -NY, 1f, NY);
            Box(-1f, 0f, NX + 2f, 1f);
            Box(-1f, -NY - 1f, NX + 2f, 1f);
        }

        static List<Vector2> ReadPairs(Js js)
        {
            var list = new List<Vector2>();
            if (js.Next() != '[') return list;
            js.Eat('[');
            if (js.Next() != '[')
            {
                return list;
            }
            while (js.Next() == '[')
            {
                js.Eat('[');
                float x = js.Num();
                js.Eat(',');
                float y = js.Num();
                js.Eat(']');
                list.Add(new Vector2(x, y));
                if (js.Next() == ',') js.Eat(',');
            }
            js.Eat(']');
            return list;
        }

        static void HideOldCamp()
        {
            var maps = GameObject.Find("LevelMaps");
            if (maps != null)
            {
                var camp = maps.transform.Find("Camp");
                if (camp != null) camp.gameObject.SetActive(false);
            }
            var grid = GameObject.Find("ForestGrid");
            if (grid != null) grid.SetActive(false);
            var props = GameObject.Find("ForestProps");
            if (props != null) props.SetActive(false);
        }

        static int Int(string s, int fallback) => int.TryParse(s, out int v) ? v : fallback;
        static float Float(string s, float fallback) => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out float v) ? v : fallback;
        static float Fps(string line)
        {
            var m = Regex.Match(line, "(\\d+)\\s*fps");
            return m.Success ? float.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) : 8f;
        }

        sealed class Js
        {
            readonly string s;
            int i;
            public Js(string s) { this.s = s; }
            public void Skip() { while (i < s.Length && char.IsWhiteSpace(s[i])) i++; }
            public char Next() { Skip(); return i < s.Length ? s[i] : '\0'; }
            public void Eat(char c) { Skip(); if (i < s.Length && s[i] == c) i++; }
            public bool Seek(string key)
            {
                int k = s.IndexOf("\"" + key + "\"", i, StringComparison.Ordinal);
                if (k < 0) return false;
                i = k + key.Length + 2;
                Skip();
                if (i < s.Length && s[i] == ':') i++;
                return true;
            }
            public float Num()
            {
                Skip();
                int a = i;
                if (i < s.Length && s[i] == '-') i++;
                while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.')) i++;
                return float.Parse(s.Substring(a, i - a), CultureInfo.InvariantCulture);
            }
            public string Str()
            {
                Skip();
                if (i >= s.Length || s[i] != '"') return "";
                int a = ++i;
                while (i < s.Length && s[i] != '"') i++;
                string r = s.Substring(a, i - a);
                if (i < s.Length) i++;
                return r;
            }
            public bool Bool()
            {
                Skip();
                if (i < s.Length && s[i] == 't') { i += 4; return true; }
                i += 5;
                return false;
            }
            public void SkipValue()
            {
                char c = Next();
                if (c == '"') { Str(); return; }
                if (c == 't' || c == 'f') { Bool(); return; }
                if (c == '-' || char.IsDigit(c)) { Num(); return; }
                if (c == '[')
                {
                    Eat('[');
                    while (Next() != ']' && Next() != '\0') { SkipValue(); if (Next() == ',') Eat(','); }
                    Eat(']');
                    return;
                }
                if (c == '{')
                {
                    Eat('{');
                    while (Next() != '}' && Next() != '\0') { Str(); Eat(':'); SkipValue(); if (Next() == ',') Eat(','); }
                    Eat('}');
                }
            }
        }
    }

    public class CampSway : MonoBehaviour
    {
        float _amp, _px, _py, _alpha = 1f;
        bool _fade;
        Vector3 _feet;
        SpriteRenderer _sr;
        Transform _hero;

        public void Init(float ampPx, bool fade, float px, float py)
        {
            _amp = ampPx;
            _fade = fade;
            _px = px;
            _py = py;
            _feet = transform.position;
            _sr = GetComponent<SpriteRenderer>();
        }

        void LateUpdate()
        {
            float t = Time.time;
            float s = Mathf.Sin(t * 1.7f - _px * 0.022f - _py * 0.008f) + 0.6f * Mathf.Sin(t * 0.6f - _px * 0.006f);
            transform.position = _feet + new Vector3(s / 1.6f * _amp / 16f, 0f, 0f);
            if (!_fade || _sr == null) return;
            if (_hero == null)
            {
                var go = GameObject.FindGameObjectWithTag("Player");
                if (go != null) _hero = go.transform;
            }
            if (_hero == null) return;
            float dx = Mathf.Abs(_hero.position.x - _feet.x) * 16f;
            float above = (_hero.position.y - _feet.y) * 16f;
            bool hide = dx < 30f && above > 4f && above < 64f;
            _alpha = Mathf.MoveTowards(_alpha, hide ? 0.42f : 1f, Time.deltaTime * (0.58f / 0.12f));
            var c = _sr.color;
            c.a = _alpha;
            _sr.color = c;
        }
    }

    public class CampFrames : MonoBehaviour
    {
        Sprite[] _frames;
        float _fps;
        SpriteRenderer _sr;
        int _i = -1;

        public void Init(Sprite[] frames, float fps)
        {
            _frames = frames;
            _fps = fps <= 0f ? 8f : fps;
            _sr = GetComponent<SpriteRenderer>();
        }

        void Update()
        {
            if (_frames == null || _frames.Length == 0 || _sr == null) return;
            int i = (int)(Time.time * _fps) % _frames.Length;
            if (i == _i) return;
            _i = i;
            _sr.sprite = _frames[i];
        }
    }

    public class CampFlicker : MonoBehaviour
    {
        SpriteRenderer _sr;

        void Awake() => _sr = GetComponent<SpriteRenderer>();

        void Update()
        {
            if (_sr == null) return;
            float a = Mathf.Lerp(0.85f, 1f, (Mathf.Sin(Time.time * 6f) + 1f) * 0.5f);
            _sr.color = new Color(1f, 0.85f, 0.55f, a);
        }
    }

    public class CampFlag : MonoBehaviour
    {
        Color32[] _src;
        Color32[] _dst;
        Texture2D _tex;
        int _w, _h;
        SpriteRenderer _sr;

        Sprite _sprite;

        public void Init(Color32[] yDown, int w, int h, float pivX, float pivY)
        {
            _src = yDown;
            _w = w;
            _h = h;
            _dst = new Color32[w * h];
            _tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            _tex.filterMode = FilterMode.Point;
            _tex.wrapMode = TextureWrapMode.Clamp;
            _sr = GetComponent<SpriteRenderer>();
            _sprite = Sprite.Create(_tex, new Rect(0, 0, w, h), new Vector2(pivX, pivY), 16f, 0, SpriteMeshType.FullRect);
            _sr.sprite = _sprite;
        }

        void OnDestroy()
        {
            if (_sprite != null) Destroy(_sprite);
            if (_tex != null) Destroy(_tex);
        }

        void LateUpdate()
        {
            if (_src == null || _tex == null) return;
            float t = Time.time;
            for (int x = 0; x < _w; x++)
            {
                int shift = x < 4 ? 0 : Mathf.RoundToInt(Mathf.Sin(t * 4.2f - x * 0.45f) * 1.3f);
                for (int y = 0; y < _h; y++)
                {
                    int sy = y + shift;
                    Color32 c = (uint)sy < (uint)_h ? _src[sy * _w + x] : new Color32(0, 0, 0, 0);
                    _dst[x + (_h - 1 - y) * _w] = c;
                }
            }
            _tex.SetPixels32(_dst);
            _tex.Apply(false);
        }
    }

    public class CampGrass : MonoBehaviour
    {
        Sprite[] _frames;
        SpriteRenderer _sr;
        float _px, _py;
        Transform _hero;

        public void Init(Sprite[] frames, float px, float py)
        {
            _frames = frames;
            _px = px;
            _py = py;
            _sr = GetComponent<SpriteRenderer>();
        }

        void Update()
        {
            if (_frames == null || _frames.Length == 0 || _sr == null) return;
            if (_hero == null)
            {
                var go = GameObject.FindGameObjectWithTag("Player");
                if (go != null) _hero = go.transform;
            }
            int i = 0;
            bool bend = false;
            if (_hero != null)
            {
                float dx = (_hero.position.x - transform.position.x) * 16f;
                float dy = (_hero.position.y - transform.position.y) * 16f;
                bend = dx * dx + dy * dy < 81f;
                if (bend) transform.localScale = new Vector3(dx < 0f ? -1f : 1f, 1f, 1f);
            }
            if (!bend)
            {
                float phase = Mathf.Sin(Time.time * 2.2f - _px * 0.045f - _py * 0.01f);
                i = Mathf.Clamp(Mathf.RoundToInt((phase + 1f) * 0.5f * (_frames.Length - 1)), 0, _frames.Length - 1);
            }
            else i = _frames.Length - 1;
            _sr.sprite = _frames[i];
        }
    }

    public class CampUse : MonoBehaviour
    {
        Sprite _next;
        Sprite _full;
        SpriteRenderer _sr;
        string _item;
        float _wait;
        bool _chest;
        bool _used;

        public void AsChest(Sprite open)
        {
            _chest = true;
            _next = open;
            _sr = GetComponent<SpriteRenderer>();
        }

        public void AsNode(Sprite depleted, string itemId)
        {
            _next = depleted;
            _item = itemId;
            _sr = GetComponent<SpriteRenderer>();
            _full = _sr != null ? _sr.sprite : null;
        }

        void Update()
        {
            if (_sr == null) _sr = GetComponent<SpriteRenderer>();
            if (_wait > 0f)
            {
                _wait -= Time.deltaTime;
                if (_wait <= 0f && _full != null) _sr.sprite = _full;
                return;
            }
            if (_used || _next == null || _sr == null) return;
            var hero = GameObject.FindGameObjectWithTag("Player");
            if (hero == null) return;
            if (Vector2.Distance(hero.transform.position, transform.position) > 1.1f) return;
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb == null || (!kb.fKey.wasPressedThisFrame && !kb.spaceKey.wasPressedThisFrame)) return;
            _sr.sprite = _next;
            if (!string.IsNullOrEmpty(_item)) WorldSave.AddItem(_item, 1);
            if (_chest)
            {
                WorldSave.AddExp(15);
                _used = true;
            }
            else _wait = 90f;
        }
    }

    public class CampFireFx : MonoBehaviour
    {
        struct Bit { public Transform t; public SpriteRenderer sr; public float life; public float vy; }
        Bit[] _bits;
        float _emit;

        public void Init(Sprite dot)
        {
            _bits = new Bit[8];
            for (int i = 0; i < _bits.Length; i++)
            {
                var go = new GameObject("spark");
                go.transform.SetParent(transform, false);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = dot;
                sr.sortingOrder = 4060;
                go.SetActive(false);
                _bits[i].t = go.transform;
                _bits[i].sr = sr;
            }
        }

        void Update()
        {
            if (_bits == null) return;
            _emit -= Time.deltaTime;
            for (int i = 0; i < _bits.Length; i++)
            {
                if (_bits[i].life <= 0f)
                {
                    if (_emit > 0f) continue;
                    _emit = 0.12f;
                    _bits[i].life = 0.7f;
                    _bits[i].vy = UnityEngine.Random.Range(0.7f, 1.4f);
                    _bits[i].t.localPosition = new Vector3(UnityEngine.Random.Range(-0.15f, 0.15f), 0.1f, 0f);
                    _bits[i].t.gameObject.SetActive(true);
                }
                _bits[i].life -= Time.deltaTime;
                var p = _bits[i].t.localPosition;
                p.y += _bits[i].vy * Time.deltaTime;
                p.x += Mathf.Sin(Time.time * 8f + i) * 0.15f * Time.deltaTime;
                _bits[i].t.localPosition = p;
                var c = _bits[i].sr.color;
                c.r = 1f; c.g = 0.75f; c.b = 0.35f; c.a = Mathf.Clamp01(_bits[i].life / 0.7f);
                _bits[i].sr.color = c;
                if (_bits[i].life <= 0f) _bits[i].t.gameObject.SetActive(false);
            }
        }
    }

    public class CampDust : MonoBehaviour
    {
        struct Bit { public Transform t; public float speed; }
        Bit[] _bits;

        public void Init(Sprite dot)
        {
            _bits = new Bit[10];
            for (int i = 0; i < _bits.Length; i++)
            {
                var go = new GameObject("dust");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(UnityEngine.Random.Range(4f, 96f), UnityEngine.Random.Range(-66f, -4f), 0f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = dot;
                sr.color = new Color(0.96f, 0.95f, 0.82f, 0.45f);
                sr.sortingOrder = 4020;
                _bits[i].t = go.transform;
                _bits[i].speed = UnityEngine.Random.Range(0.35f, 0.8f);
            }
        }

        void Update()
        {
            if (_bits == null) return;
            for (int i = 0; i < _bits.Length; i++)
            {
                var p = _bits[i].t.position;
                p.x += _bits[i].speed * Time.deltaTime;
                p.y += _bits[i].speed * 0.25f * Time.deltaTime;
                if (p.x > 100f) p.x = 0f;
                if (p.y > 0f) p.y = -70f;
                _bits[i].t.position = p;
            }
        }
    }

    public class CampGate : MonoBehaviour
    {
        bool _left;

        void Update()
        {
            var hero = GameObject.FindGameObjectWithTag("Player");
            if (hero == null) return;
            float d = Vector2.Distance(hero.transform.position, transform.position);
            if (!_left)
            {
                if (d > 0.85f) _left = true;
                return;
            }
            if (d > 0.85f) return;
            var nav = WorldNavigator.Instance;
            if (nav == null) return;
            nav.Show(WorldZone.Hub);
            CampMap.StandBesideNpcMap(hero);
        }
    }
}
