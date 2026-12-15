using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    public enum AreaKind { Ground, Trees, Road, Water, Lava, Bridge, Rock, Building, Void, Sky }

    public class AreaChart
    {
        public string id;
        public string title;
        public Vector2 origin;
        public Vector2 half;
        public int pxW, pxH;
        public Texture2D tex;
        public Color32 ground;
        /// <summary>Per texture pixel; when set it decides walkability instead of the colour.</summary>
        public bool[] blockMask;

        public Vector2 Min => origin - half;
        public Vector2 Max => origin + half;

        public bool WorldToTex(Vector2 world, out int x, out int y)
        {
            x = Mathf.FloorToInt((world.x - Min.x) * AreaCharts.Ppu);
            y = Mathf.FloorToInt((world.y - Min.y) * AreaCharts.Ppu);
            return x >= 0 && y >= 0 && x < pxW && y < pxH;
        }

        public bool Walkable(Vector2 world)
        {
            if (tex == null || !WorldToTex(world, out int x, out int y)) return false;
            if (blockMask != null) return !blockMask[y * pxW + x];
            var c = tex.GetPixel(x, y);
            return !AreaCharts.Blocked(c);
        }
    }

    public static class AreaMapMath
    {
        public const float WindowWorld = 24f;

        public static float FacingAngle(Vector2 facing)
        {
            if (facing.sqrMagnitude < 0.0001f) facing = Vector2.down;
            float deg = Mathf.Atan2(facing.x, facing.y) * Mathf.Rad2Deg;
            return Mathf.Round(deg / 45f) * 45f;
        }

        public static Vector2 ViewCenter(Vector2 hero, Vector2 mapMin, Vector2 mapMax)
        {
            float half = WindowWorld * 0.5f;
            float spanX = mapMax.x - mapMin.x;
            float spanY = mapMax.y - mapMin.y;
            float x = spanX <= WindowWorld ? (mapMin.x + mapMax.x) * 0.5f : Mathf.Clamp(hero.x, mapMin.x + half, mapMax.x - half);
            float y = spanY <= WindowWorld ? (mapMin.y + mapMax.y) * 0.5f : Mathf.Clamp(hero.y, mapMin.y + half, mapMax.y - half);
            return new Vector2(x, y);
        }

        public static bool Outside(Vector2 target, Vector2 viewCenter)
        {
            Vector2 d = target - viewCenter;
            float half = WindowWorld * 0.5f;
            return Mathf.Abs(d.x) > half || Mathf.Abs(d.y) > half;
        }

        /// <summary>Plate centre in UI px from the window centre. Half-rect keeps a 9px plate inside the 96 window.</summary>
        public static Vector2 EdgeUi(Vector2 target, Vector2 viewCenter)
        {
            Vector2 d = (target - viewCenter) * AreaCharts.Ppu;
            if (d.sqrMagnitude < 0.01f) d = Vector2.up;
            float hx = 43.5f, hy = 43.5f;
            float tx = Mathf.Abs(d.x) < 0.001f ? 999f : hx / Mathf.Abs(d.x);
            float ty = Mathf.Abs(d.y) < 0.001f ? 999f : hy / Mathf.Abs(d.y);
            return d * Mathf.Min(tx, ty);
        }

        public static string EdgeSide(Vector2 edgeUi)
        {
            if (Mathf.Abs(edgeUi.x) > Mathf.Abs(edgeUi.y)) return edgeUi.x > 0f ? "E" : "W";
            return edgeUi.y > 0f ? "N" : "S";
        }
    }

    public static class AreaTrack
    {
        public static bool HasFlag { get; private set; }
        public static Vector2 Flag { get; private set; }
        public static string MapId { get; private set; }
        public static bool BossTracked { get; private set; }

        public static void PlaceFlag(string mapId, Vector2 world)
        {
            HasFlag = true;
            Flag = world;
            MapId = mapId;
            BossTracked = false;
        }

        public static void ClearFlag() => HasFlag = false;

        public static void TrackBoss()
        {
            BossTracked = true;
            HasFlag = false;
        }

        public static void ClearBoss() => BossTracked = false;

        public static void OnMapChanged()
        {
            HasFlag = false;
            BossTracked = false;
            MapId = "";
        }

        public static bool FlagHere(string mapId) => HasFlag && MapId == mapId;

        public static void Arrive(Vector2 hero)
        {
            if (HasFlag && Vector2.Distance(hero, Flag) <= 1.5f) ClearFlag();
        }
    }

    public static class AreaCharts
    {
        public const int Ppu = 4;
        static readonly Dictionary<string, AreaChart> All = new Dictionary<string, AreaChart>();
        public static AreaChart Current { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            All.Clear();
            Current = null;
            AreaTrack.OnMapChanged();
        }

        public static void SetCurrent(string id)
        {
            All.TryGetValue(id, out var next);
            if (Current != null && next != null && Current.id != next.id) AreaTrack.OnMapChanged();
            if (next == null && Current != null) AreaTrack.OnMapChanged();
            Current = next;
        }

        public static void ClearCurrent()
        {
            if (Current != null) AreaTrack.OnMapChanged();
            Current = null;
        }

        public static AreaChart BakeField(FieldMapRecord map)
        {
            bool sky = map.biomeId == "biome_sky";
            var chart = Start(map.zoneId, map.name, map.origin, map.boundsHalf, GroundTint(map.biomeId), sky);
            if (sky)
            {
                FillSky(chart);
            }
            else
            {
                Stamp(chart, AreaKind.Road, new Vector2(0f, -1f), new Vector2(2.6f, 22f));
                Stamp(chart, AreaKind.Road, new Vector2(0f, 0f), new Vector2(26f, 2.4f));
                Stamp(chart, AreaKind.Rock, new Vector2(-14f, -6f), new Vector2(3.2f, 2.6f));
                Stamp(chart, AreaKind.Rock, new Vector2(14f, 6f), new Vector2(3.2f, 2.6f));
                Stamp(chart, AreaKind.Rock, new Vector2(-5f, 6f), new Vector2(2.4f, 2.2f));
                Stamp(chart, AreaKind.Rock, new Vector2(5f, -6f), new Vector2(2.4f, 2.2f));
                Stamp(chart, AreaKind.Rock, new Vector2(-17.4f, 0f), new Vector2(1.2f, 28f));
                Stamp(chart, AreaKind.Rock, new Vector2(17.4f, 0f), new Vector2(1.2f, 28f));
                Stamp(chart, AreaKind.Rock, new Vector2(0f, 13.4f), new Vector2(36f, 1.2f));
                Stamp(chart, AreaKind.Rock, new Vector2(0f, -13.4f), new Vector2(36f, 1.2f));
            }
            if (!string.IsNullOrEmpty(map.hazardBiome))
            {
                var kind = map.hazardBiome == "biome_lava" ? AreaKind.Lava : AreaKind.Water;
                Stamp(chart, kind, map.hazardCenter, map.hazardHalf * 2f);
            }
            Finish(chart);
            return chart;
        }

        public static void UseHub()
        {
            const string id = "zone_hub";
            if (!All.ContainsKey(id))
            {
                var hub = WorldCatalog.Hub;
                var half = (hub.boundsMax - hub.boundsMin) * 0.5f;
                var origin = (hub.boundsMax + hub.boundsMin) * 0.5f;
                var chart = Start(id, "Village", origin, half, C(0x3E6B3A), false);
                Stamp(chart, AreaKind.Road, Vector2.zero, new Vector2(2.4f, half.y * 2f));
                Stamp(chart, AreaKind.Road, Vector2.zero, new Vector2(half.x * 2f, 2.4f));
                Finish(chart);
            }
            SetCurrent(id);
        }

        public static void UseCamp()
        {
            // Layout fields (Tropical, ...) share CampMap; they get their own chart and title.
            string live = CampMap.LiveId;
            if (!string.IsNullOrEmpty(live) && live != "Camp")
            {
                UseOutdoorField(live);
                return;
            }
            const string id = "zone_camp";
            if (!All.ContainsKey(id))
            {
                var chart = Start(id, "Goblin Forest Camp", new Vector2(50f, -35f), new Vector2(50f, 35f), C(0x3E6B3A), false);
                Stamp(chart, AreaKind.Road, new Vector2(0f, -20f), new Vector2(6f, 40f));
                Finish(chart);
            }
            SetCurrent(id);
        }

        static void UseOutdoorField(string mapId)
        {
            string id = "zone_outdoor_" + mapId;
            if (!All.ContainsKey(id))
            {
                var nav = WorldNavigator.Instance;
                var field = WorldFoundation.FindField(nav != null ? nav.FieldId : "");
                var region = WorldFoundation.FindFieldRegion(field.regionId);
                string title = string.IsNullOrEmpty(field.name) ? mapId : field.name;
                AreaChart chart;
                if (CampMap.TryLiveMinimap(out var cells, out var blocked, out int nx, out int ny))
                    chart = PaintOutdoor(id, title, cells, blocked, nx, ny);
                else
                    chart = Start(id, title, new Vector2(50f, -35f), new Vector2(50f, 35f), GroundTint(region.biomeId), false);
                Finish(chart);
            }
            SetCurrent(id);
        }

        /// <summary>Chart of a layout map from its cells (row 0 at the top, one world unit each, map top-left at 0,0).</summary>
        public static AreaChart PaintOutdoor(string id, string title, Color32[] cells, bool[] blocked, int nx, int ny)
        {
            var half = new Vector2(nx, ny) * 0.5f;
            var chart = Start(id, title, new Vector2(half.x, -half.y), half, cells[0], false);
            var pix = new Color32[chart.pxW * chart.pxH];
            chart.blockMask = new bool[pix.Length];
            for (int y = 0; y < chart.pxH; y++)
            {
                int cy = ny - 1 - y / Ppu;
                for (int x = 0; x < chart.pxW; x++)
                {
                    int cell = cy * nx + x / Ppu;
                    pix[y * chart.pxW + x] = cells[cell];
                    chart.blockMask[y * chart.pxW + x] = blocked[cell];
                }
            }
            chart.tex.SetPixels32(pix);
            chart.tex.filterMode = FilterMode.Point;
            chart.tex.Apply(false, false);
            return chart;
        }

        public static Color32 GroundTint(string biome)
        {
            if (biome == "biome_lava") return C(0x5C2E22);
            if (biome == "biome_frozen") return C(0x8AA0AE);
            if (biome == "biome_tropical") return C(0x3E6B3A);
            if (biome == "biome_water") return C(0x1E4A62);
            if (biome == "biome_sky") return C(0x2A3A44);
            return C(0x3E6B3A);
        }

        public static bool Blocked(Color c)
        {
            var rock = (Color)C(0x5A4A48);
            var water = (Color)C(0x3A6E9A);
            var lava = (Color)C(0xC8582A);
            var Void = (Color)C(0x1A1A22);
            var trees = (Color)C(0x24452A);
            var building = (Color)C(0x6E5A50);
            return Near(c, rock) || Near(c, water) || Near(c, lava) || Near(c, Void) || Near(c, trees) || Near(c, building);
        }

        static bool Near(Color a, Color b) => Mathf.Abs(a.r - b.r) < 0.02f && Mathf.Abs(a.g - b.g) < 0.02f && Mathf.Abs(a.b - b.b) < 0.02f;

        static AreaChart Start(string id, string title, Vector2 origin, Vector2 half, Color32 ground, bool sky)
        {
            int w = Mathf.Max(1, Mathf.RoundToInt(half.x * 2f * Ppu));
            int h = Mathf.Max(1, Mathf.RoundToInt(half.y * 2f * Ppu));
            var chart = new AreaChart { id = id, title = title, origin = origin, half = half, pxW = w, pxH = h, ground = ground };
            chart.tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var fill = sky ? C(0x2A3A44) : ground;
            var pix = new Color32[w * h];
            for (int i = 0; i < pix.Length; i++) pix[i] = fill;
            chart.tex.SetPixels32(pix);
            return chart;
        }

        static void Stamp(AreaChart chart, AreaKind kind, Vector2 local, Vector2 size)
        {
            var color = KindColor(kind);
            Vector2 min = local - size * 0.5f;
            Vector2 max = local + size * 0.5f;
            int x0 = Mathf.FloorToInt((min.x + chart.half.x) * Ppu);
            int y0 = Mathf.FloorToInt((min.y + chart.half.y) * Ppu);
            int x1 = Mathf.CeilToInt((max.x + chart.half.x) * Ppu);
            int y1 = Mathf.CeilToInt((max.y + chart.half.y) * Ppu);
            var pix = chart.tex.GetPixels32();
            for (int y = y0; y < y1; y++)
            {
                if (y < 0 || y >= chart.pxH) continue;
                for (int x = x0; x < x1; x++)
                {
                    if (x < 0 || x >= chart.pxW) continue;
                    pix[y * chart.pxW + x] = color;
                }
            }
            chart.tex.SetPixels32(pix);
        }

        static void FillSky(AreaChart chart)
        {
            var open = C(0x8AAABB);
            var blocked = C(0x1A1A22);
            var pix = chart.tex.GetPixels32();
            for (int y = 0; y < chart.pxH; y++)
            {
                for (int x = 0; x < chart.pxW; x++)
                {
                    float lx = (x + 0.5f) / Ppu - chart.half.x;
                    float ly = (y + 0.5f) / Ppu - chart.half.y;
                    pix[y * chart.pxW + x] = SkyOpen(new Vector2(lx, ly)) ? open : blocked;
                }
            }
            chart.tex.SetPixels32(pix);
        }

        static bool SkyOpen(Vector2 local)
        {
            Vector4[] walk =
            {
                new Vector4(-6f, -13f, 6f, -7f),
                new Vector4(-1.2f, -7f, 1.2f, -1.5f),
                new Vector4(-16f, -4f, -6f, 3f),
                new Vector4(6f, -4f, 16f, 3f),
                new Vector4(-6f, -1.5f, 6f, 1.5f),
                new Vector4(-1.2f, 1.5f, 1.2f, 6f),
                new Vector4(-7f, 6f, 7f, 13f)
            };
            for (int i = 0; i < walk.Length; i++)
            {
                var r = walk[i];
                if (local.x >= r.x && local.x <= r.z && local.y >= r.y && local.y <= r.w) return true;
            }
            return false;
        }

        static void Finish(AreaChart chart)
        {
            chart.tex.filterMode = FilterMode.Point;
            chart.tex.wrapMode = TextureWrapMode.Clamp;
            chart.tex.Apply(false, false);
            if (All.TryGetValue(chart.id, out var old) && old.tex != null && old.tex != chart.tex)
                Object.DestroyImmediate(old.tex);
            All[chart.id] = chart;
        }

        static Color32 KindColor(AreaKind kind)
        {
            if (kind == AreaKind.Road || kind == AreaKind.Bridge) return C(kind == AreaKind.Bridge ? 0x8A6A44 : 0xB89A6A);
            if (kind == AreaKind.Water) return C(0x3A6E9A);
            if (kind == AreaKind.Lava) return C(0xC8582A);
            if (kind == AreaKind.Trees) return C(0x24452A);
            if (kind == AreaKind.Building) return C(0x6E5A50);
            if (kind == AreaKind.Void) return C(0x1A1A22);
            return C(0x5A4A48);
        }

        public static Color32 C(int rgb) => new Color32((byte)((rgb >> 16) & 255), (byte)((rgb >> 8) & 255), (byte)(rgb & 255), 255);

        public static Vector2 NearestWalkable(AreaChart chart, Vector2 world)
        {
            if (chart == null) return world;
            if (chart.Walkable(world)) return world;
            for (int r = 1; r <= 8; r++)
            {
                for (int y = -r; y <= r; y++)
                {
                    for (int x = -r; x <= r; x++)
                    {
                        if (Mathf.Abs(x) != r && Mathf.Abs(y) != r) continue;
                        var p = world + new Vector2(x, y);
                        if (chart.Walkable(p)) return p;
                    }
                }
            }
            return world;
        }
    }
}
