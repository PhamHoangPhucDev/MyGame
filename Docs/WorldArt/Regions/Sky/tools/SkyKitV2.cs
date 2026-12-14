using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

// Sky Field v2 art kit, drawn from scratch in the style approved for Tropical v2 (no recolour of other maps).
// unity command script run --file Docs/WorldArt/Regions/Sky/tools/SkyKitV2.cs --entry SkyKitV2.Candidate --args '[1120,960,60,1640]'
// Style lock: clean flat ground with a few deliberate details, no per-pixel noise; props carry a 1 px dark coloured
// outline and 3-4 flat tones lit from the top-left. Mint highland meadows on floating islands whose earthen sides drop
// into open sky; walkable cloud banks, old marble paving, a blue tarn. Life: butterflies, swallows, wind wisps, drifting clouds.
public static class SkyKitV2
{
    const string Root = "D:/My Doc You/Game01/My project/";
    static readonly Color32 Clear = new Color32(0, 0, 0, 0);
    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);

    // ---------- palette ----------
    // G* highland meadow, D* shade, F* grove floor, L* flagstone path, S* cloud bank, I* marble, Q* tarn, B* deep tarn, V* open sky, E* island earth.
    static readonly Color32 Gd = C(58, 120, 96), Gm = C(96, 166, 110), Gl = C(138, 196, 122), Gh = C(190, 224, 146);
    static readonly Color32 Dd = C(52, 108, 92), Dm = C(80, 146, 104), Dl = C(104, 168, 114);
    static readonly Color32 Fd = C(44, 92, 84), Fm = C(64, 122, 96), Fl = C(88, 146, 106);
    static readonly Color32 Ld = C(146, 142, 162), Lm = C(182, 178, 196), Ll = C(206, 204, 218), Lh = C(228, 226, 238);
    static readonly Color32 Sd = C(192, 208, 236), Sm = C(230, 238, 252), Sl = C(243, 247, 255), Sh = C(255, 255, 255);
    static readonly Color32 Id = C(172, 166, 188), Im = C(214, 210, 226), Il = C(230, 228, 240), Ih = C(246, 244, 252);
    static readonly Color32 Qd = C(50, 138, 190), Qm = C(86, 178, 222), Ql = C(140, 212, 242), Qh = C(214, 242, 252);
    static readonly Color32 Bd = C(30, 70, 140), Bm = C(44, 100, 176), Bl = C(70, 132, 206), Bh = C(140, 190, 238);
    static readonly Color32 Vd = C(98, 150, 214), Vm = C(126, 178, 234), Vl = C(162, 204, 244), Vh = C(216, 236, 252);
    static readonly Color32 Ed = C(74, 60, 72), Em = C(108, 88, 94), El = C(146, 122, 118), Eh = C(178, 156, 140);
    static readonly Color32 OGreen = C(22, 46, 48), OWood = C(54, 36, 30), ORock = C(40, 42, 66), OSky = C(40, 70, 124), OCoral = C(110, 40, 80);
    static readonly Color32 Td = C(104, 72, 52), Tm = C(140, 100, 68), Tl = C(176, 134, 90), Th = C(208, 170, 120);
    static readonly Color32 Wd = C(138, 116, 84), Wm = C(178, 154, 112), Wl = C(212, 190, 148), Wh = C(236, 220, 182);
    static readonly Color32 Pd = C(30, 78, 82), Pm = C(44, 108, 98), Pl = C(70, 140, 114), Ph = C(118, 178, 134);
    static readonly Color32 Kd = C(116, 136, 60), Km = C(166, 180, 80), Kl = C(210, 212, 112), Kh = C(242, 236, 164);
    static readonly Color32 Md = C(44, 100, 70), Mm = C(70, 136, 84), Ml = C(104, 166, 98), Mh = C(150, 198, 120);
    static readonly Color32 Rd = C(96, 100, 128), Rm = C(132, 138, 164), Rl = C(170, 176, 198), Rh = C(214, 218, 232);
    static readonly Color32 CoD = C(194, 94, 150), CoM = C(236, 140, 186), CoL = C(250, 186, 216), CoH = C(255, 228, 240);
    static readonly Color32 Xd = C(64, 112, 196), Xm = C(106, 166, 236), Xl = C(170, 214, 250), Xh = C(242, 250, 255);
    static readonly Color32 PuD = C(106, 76, 160), PuM = C(150, 116, 206), PuL = C(194, 166, 236);
    static readonly Color32 Red = C(222, 64, 62), RedD = C(150, 34, 40), Yel = C(252, 214, 104), YelD = C(206, 160, 60), Wht = C(252, 252, 248);
    static readonly Color32 Org = C(240, 146, 72), OrgD = C(190, 96, 50), Pink = C(246, 160, 196), Lav = C(186, 166, 238);
    static readonly Color32 Brz = C(176, 120, 60), BrzD = C(120, 76, 40), BrzL = C(222, 176, 96);
    static readonly Color32 Shade = C(20, 40, 70, 84);

    static double H(int x, int y, int s)
    {
        unchecked
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + s * 2147483647);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xffffff) / (double)0x1000000;
        }
    }

    sealed class Img
    {
        public readonly int w, h;
        public readonly Color32[] p;
        public Img(int w, int h) { this.w = w; this.h = h; p = new Color32[w * h]; }
        public void Set(int x, int y, Color32 c) { if ((uint)x < w && (uint)y < h) p[y * w + x] = c; }
        public Color32 Get(int x, int y) => (uint)x < w && (uint)y < h ? p[y * w + x] : Clear;
        public bool On(int x, int y) => Get(x, y).a > 0;
        public void Blit(Img src, int ox, int oy, int sx = 0, int sy = 0, int sw = -1, int sh = -1)
        {
            if (sw < 0) sw = src.w;
            if (sh < 0) sh = src.h;
            for (int y = 0; y < sh; y++)
            for (int x = 0; x < sw; x++)
            {
                var c = src.p[(sy + y) * src.w + sx + x];
                if (c.a == 0) continue;
                if (c.a == 255) { Set(ox + x, oy + y, c); continue; }
                var d = Get(ox + x, oy + y);
                float a = c.a / 255f;
                Set(ox + x, oy + y, C((int)(d.r + (c.r - d.r) * a), (int)(d.g + (c.g - d.g) * a), (int)(d.b + (c.b - d.b) * a), Math.Max(d.a, c.a)));
            }
        }
        public Img Copy() { var o = new Img(w, h); Array.Copy(p, o.p, p.Length); return o; }
        public void Save(string path, int scale)
        {
            var t = new Texture2D(w * scale, h * scale, TextureFormat.RGBA32, false);
            var o = new Color32[w * h * scale * scale];
            for (int y = 0; y < h * scale; y++)
            for (int x = 0; x < w * scale; x++)
                o[(h * scale - 1 - y) * w * scale + x] = p[(y / scale) * w + x / scale];
            t.SetPixels32(o);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, t.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(t);
        }
    }

    static void Outline(Img img, Color32 o)
    {
        var add = new List<int>();
        for (int y = 0; y < img.h; y++)
        for (int x = 0; x < img.w; x++)
            if (!img.On(x, y) && (img.On(x - 1, y) || img.On(x + 1, y) || img.On(x, y - 1) || img.On(x, y + 1))) add.Add(y * img.w + x);
        foreach (int i in add) img.p[i] = o;
    }

    static void Oval(Img img, double cx, double cy, double rx, double ry, Func<double, double, double, Color32> paint)
    {
        for (int y = (int)Math.Floor(cy - ry); y <= (int)Math.Ceiling(cy + ry); y++)
        for (int x = (int)Math.Floor(cx - rx); x <= (int)Math.Ceiling(cx + rx); x++)
        {
            double dx = (x + 0.5 - cx) / rx, dy = (y + 0.5 - cy) / ry, q = dx * dx + dy * dy;
            if (q > 1) continue;
            var c = paint(dx, dy, q);
            if (c.a > 0) img.Set(x, y, c);
        }
    }

    static Color32 Ball(double dx, double dy, Color32 d, Color32 m, Color32 l, Color32 h)
    {
        double s = dx * 0.6 + dy * 0.8;
        return s < -0.55 ? h : s < -0.1 ? l : s < 0.5 ? m : d;
    }

    static void Line(Img img, double x0, double y0, double x1, double y1, Color32 c)
    {
        int n = (int)Math.Ceiling(Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)));
        for (int i = 0; i <= n; i++)
        {
            double t = n == 0 ? 0 : i / (double)n;
            img.Set((int)Math.Round(x0 + (x1 - x0) * t), (int)Math.Round(y0 + (y1 - y0) * t), c);
        }
    }

    // ---------- ground: 4 variants of 16×16 per kind, plain base + placed details ----------
    static Img Fill(string kind)
    {
        var img = new Img(64, 16);
        for (int v = 0; v < 4; v++)
        {
            int ox = v * 16;
            Color32 b = kind == "grass" ? Gm : kind == "dark" ? Dm : kind == "forest" ? Fm : kind == "dirt" ? Lm : kind == "sand" ? Sm
                : kind == "ice" ? Im : kind == "shallow" ? Qm : kind == "deep" ? Bm : Vm;
            for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) img.Set(ox + x, y, b);
            int vv = v;
            int Rx(int k, int lo, int hi) => lo + (int)(H(vv, k, kind.Length * 7 + 9) * (hi - lo));
            switch (kind)
            {
                case "grass":
                    if (v == 3) { int x = ox + Rx(40, 2, 13), y = Rx(41, 3, 13); img.Set(x, y, Gh); img.Set(x, y + 1, Gl); }
                    break;
                case "dark":
                    if (v == 2) img.Set(ox + Rx(22, 2, 13), Rx(32, 3, 13), Dl);
                    break;
                case "forest":
                    for (int k = 0; k < 2; k++) { int x = ox + Rx(k, 1, 14), y = Rx(k + 9, 1, 14); img.Set(x, y, Fl); img.Set(x + 1, y, Fd); }
                    break;
                case "dirt":
                    // flagstones: one seam on a variant, a lit chip on another
                    if (v == 1) { int x = ox + Rx(1, 2, 10), y = Rx(9, 3, 13); for (int t = 0; t < 5; t++) img.Set(x + t, y, Ld); img.Set(x + 5, y + 1, Ld); }
                    if (v == 3) { int x = ox + Rx(2, 2, 13), y = Rx(3, 2, 13); img.Set(x, y, Lh); img.Set(x + 1, y, Ll); img.Set(x, y + 1, Ld); }
                    break;
                case "sand":
                    // cloud bank: a soft puff, white crest over a blue-grey belly
                    if (v == 1 || v == 3) { int x = ox + Rx(v, 1, 8), y = Rx(v + 4, 4, 12); for (int t = 0; t < 7; t++) { int up = t > 1 && t < 5 ? 1 : 0; img.Set(x + t, y - up, Sh); img.Set(x + t, y + 1 - up, Sd); } }
                    break;
                case "ice":
                    // marble: a faint vein, or a hairline seam
                    if (v == 3) { int x = ox + Rx(2, 2, 14), y = Rx(3, 2, 14); img.Set(x, y, Ih); img.Set(x + 1, y, Il); }
                    break;
                case "shallow":
                    if (v == 1) { int x = ox + Rx(1, 2, 10), y = Rx(2, 4, 12); img.Set(x, y, Ql); img.Set(x + 1, y - 1, Ql); img.Set(x + 2, y - 1, Ql); img.Set(x + 3, y, Ql); }
                    if (v == 3) img.Set(ox + Rx(3, 2, 14), Rx(4, 2, 14), Qh);
                    break;
                case "deep":
                    if (v == 1) { int x = ox + Rx(1, 1, 10), y = Rx(2, 4, 12); for (int t = 0; t < 5; t++) img.Set(x + t, y - (t > 0 && t < 4 ? 1 : 0), Bl); }
                    if (v == 3) img.Set(ox + Rx(3, 2, 14), Rx(4, 2, 14), Bh);
                    break;
                default:
                    // open sky: a thin wisp of high cloud, or one bright speck
                    break;
            }
        }
        return img;
    }

    /// <summary>The island rim over open sky: sky inside the void half, and right under any land the earthen side of the
    /// island hangs down (lit lip, strata, roots), so the islands read as floating. A dark grass lip sits on the land side.</summary>
    static Img VoidDual()
    {
        var fill = Fill("void");
        var img = new Img(64, 64);
        double Val(int idx, double u, double v)
        {
            double tl = idx & 1, tr = (idx >> 1) & 1, bl = (idx >> 2) & 1, br = (idx >> 3) & 1;
            double val = tl * (1 - u) * (1 - v) + tr * u * (1 - v) + bl * (1 - u) * v + br * u * v;
            return val + 0.09 * Math.Sin(Math.PI * u) * Math.Sin(Math.PI * v) * Math.Sin(u * 9 + v * 5 + 409 + idx);
        }
        for (int idx = 1; idx < 15; idx++)
        {
            int ox = idx % 4 * 16, oy = idx / 4 * 16;
            for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                double u = (x + 0.5) / 16.0, v = (y + 0.5) / 16.0;
                bool sky = Val(idx, u, v) >= 0.5;
                Color32 c = Clear;
                if (sky)
                {
                    c = fill.Get(idx % 4 * 16 + x, y);
                    // how far below the land edge is this pixel?
                    int depth = 0;
                    for (int t = 1; t <= 11; t++) { double vv = (y + 0.5 - t) / 16.0; if (vv < 0) break; if (Val(idx, u, vv) < 0.5) { depth = t; break; } }
                    if (depth > 0)
                    {
                        int band = (depth + (int)(H(ox + x, 0, 5) * 2)) % 4;
                        c = depth == 1 ? Eh : depth == 2 ? El : depth < 9 ? (band == 0 ? Ed : Em) : depth == 9 ? Ed : C(74, 60, 72, 150);
                        if (depth > 3 && depth < 9 && H(ox + x, oy + y, 11) < 0.05) c = Gm; // a hanging root of grass
                        if (depth == 3 && H(ox + x, oy, 12) < 0.12) c = El;
                    }
                    else if (Val(idx, u, v) < 0.56) c = Vl; // a pale halo where the sky meets the side of the rim
                }
                else
                {
                    // land side: a dark lip one pixel in from the edge
                    double vb = (y + 1.5) / 16.0;
                    if (vb < 1 && Val(idx, u, vb) >= 0.5) c = Gd;
                }
                img.Set(ox + x, oy + y, c);
            }
        }
        for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) img.Set(48 + x, 48 + y, fill.Get(x, y));
        return img;
    }

    // ---------- dual-grid overlays: index = TL + 2*TR + 4*BL + 8*BR, 4 tiles per row ----------
    static Img Dual(string fillKind, Color32 inner1, Color32 inner2, Color32 outer1, Color32 outer2, int seed, bool lace = false, string under = null)
    {
        var fill = Fill(fillKind);
        var below = under == null ? null : Fill(under);
        var img = new Img(64, 64);
        const double px = 1 / 16.0;
        for (int idx = 1; idx < 15; idx++)
        {
            int ox = idx % 4 * 16, oy = idx / 4 * 16;
            double tl = idx & 1, tr = (idx >> 1) & 1, bl = (idx >> 2) & 1, br = (idx >> 3) & 1;
            for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                double u = (x + 0.5) / 16.0, v = (y + 0.5) / 16.0;
                double val = tl * (1 - u) * (1 - v) + tr * u * (1 - v) + bl * (1 - u) * v + br * u * v;
                val += 0.09 * Math.Sin(Math.PI * u) * Math.Sin(Math.PI * v) * Math.Sin(u * 9 + v * 5 + seed + idx);
                double gu = (tr - tl) * (1 - v) + (br - bl) * v, gv = (bl - tl) * (1 - u) + (br - tr) * u;
                double g = Math.Max(0.35, Math.Sqrt(gu * gu + gv * gv)) * px;
                double d = (val - 0.5) / g;
                Color32 c = Clear;
                if (d >= 0)
                {
                    c = fill.Get(idx % 4 * 16 + x, y);
                    if (d < 1 && inner1.a > 0) c = inner1;
                    else if (d < 2 && inner2.a > 0) c = inner2;
                }
                else if (d > -1 && outer1.a > 0) c = lace && H(x + ox, y + oy, seed) < 0.22 ? (outer2.a > 0 ? outer2 : outer1) : outer1;
                else if (d > -2 && outer2.a > 0) c = outer2;
                if (c.a == 0 && below != null) c = below.Get(idx % 4 * 16 + x, y);
                img.Set(ox + x, oy + y, c);
            }
        }
        for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) img.Set(48 + x, 48 + y, fill.Get(x, y));
        if (below != null) for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) img.Set(x, y, below.Get(x, y));
        return img;
    }

    // ---------- trees: trunk and canopy share an 80×72 frame, pivot (0.5, 0.028) ----------
    // Silver birch: a slender white trunk with dark marks, forked, under an airy crown of small gold-green leaf clusters.
    static void SilverBirch(int seed, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        int lean = seed % 2 == 0 ? 1 : -1, topX = 40;
        for (int y = 71; y >= 24; y--)
        {
            double t = (71 - y) / 47.0;
            int cx = 40 + (int)Math.Round(Math.Sin(t * 2.2) * 2.5 * lean);
            Color32 bark = H(cx, y / 3, seed) < 0.22 ? C(60, 58, 66) : Wht;
            trunk.Set(cx - 1, y, bark.r < 100 ? bark : Wht); trunk.Set(cx, y, bark.r < 100 ? bark : C(230, 230, 236)); trunk.Set(cx + 1, y, C(178, 176, 190));
            topX = cx;
        }
        Line(trunk, topX, 40, topX - 10 * lean, 26, C(220, 220, 228)); Line(trunk, topX, 36, topX + 9 * lean, 22, C(220, 220, 228));
        for (int dx = -3; dx <= 3; dx++) trunk.Set(40 + dx, 71, Math.Abs(dx) > 2 ? C(178, 176, 190) : Wht);
        Outline(trunk, C(70, 68, 80));
        // many small leaf clusters, loosely packed so sky shows through
        var lobes = new List<(double x, double y, double r)>();
        for (int k = 0; k < 30; k++)
        {
            double a = H(k, seed, 9) * Math.PI * 2, r = Math.Sqrt(H(k, seed, 10));
            lobes.Add((topX + Math.Cos(a) * r * 15, 24 + Math.Sin(a) * r * 12, 4.8 + H(k, seed, 11) * 2.6));
        }
        lobes.Sort((p, q) => p.y.CompareTo(q.y));
        foreach (var (lx, ly, lr) in lobes) Oval(canopy, lx, ly, lr, lr * 0.85, (dx, dy, q) => Ball(dx, dy, Kd, Km, Kl, Kh));
        for (int k = 0; k < 7; k++) { int x = topX - 16 + (int)(H(k, seed, 21) * 32), y = 10 + (int)(H(k, seed, 22) * 22); if (canopy.On(x, y)) canopy.Set(x, y, Kh); }
        Outline(canopy, C(70, 76, 40));
    }

    // Wind pine: a trunk bent hard by the wind, flat needle tiers stepping up and away to one side.
    static void WindPine(int seed, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        int lean = seed % 2 == 0 ? 1 : -1;
        var spine = new List<(int x, int y)>();
        for (int y = 71; y >= 18; y--)
        {
            double t = (71 - y) / 53.0;
            int cx = 40 + (int)Math.Round(lean * (Math.Sin(t * 2.6) * 6 + t * 10));
            spine.Add((cx, y));
            for (int dx = -2; dx <= 2; dx++) trunk.Set(cx + dx, y, dx == -2 ? Tl : dx == 2 ? Td : (y % 6 == 0 ? Td : Tm));
        }
        for (int dx = -5; dx <= 5; dx++) trunk.Set(40 + dx, 71, Math.Abs(dx) > 3 ? Td : Tm);
        Outline(trunk, OWood);
        // four tiers, each a wide flat cloud of needles pushed downwind
        for (int tier = 0; tier < 4; tier++)
        {
            var (sx, sy) = spine[Math.Min(spine.Count - 1, 18 + tier * 11)];
            double cx = sx + lean * (5 + tier * 2), cy = sy - 1, rx = 15 - tier * 2.2, ry = 4.6 - tier * 0.4;
            Line(trunk, sx, sy + 1, cx - lean * 4, cy + 2, Tm);
            // each tier is a ragged clump of three needle pads, not one plate
            for (int p = 0; p < 3; p++)
            {
                double px = cx + (p - 1) * rx * 0.55 + (H(tier, p, seed) - 0.5) * 3, py = cy + (p == 1 ? -1.5 : 0.5) + (H(p, tier, seed) - 0.5) * 2;
                double prx = rx * (p == 1 ? 0.62 : 0.5), pry = ry * (p == 1 ? 1.15 : 0.95);
                Oval(canopy, px, py, prx, pry, (dx, dy, q) =>
                {
                    if (dy > 0.4) return Pd;
                    if (dy < -0.45) return dx < 0.3 ? Ph : Pl;
                    return Pm;
                });
            }
        }
        var rim = new List<(int, int)>();
        for (int y = 1; y < 71; y++) for (int x = 1; x < 79; x++) if (canopy.On(x, y) && !canopy.On(x, y + 1) && H(x, y, seed + 4) < 0.4) rim.Add((x, y));
        foreach (var (x, y) in rim) canopy.Set(x, y + 1, Pd);
        var nick = new List<int>();
        for (int y = 1; y < 71; y++) for (int x = 1; x < 79; x++) if (canopy.On(x, y) && !canopy.On(x, y - 1) && H(x, y, seed + 6) < 0.3) nick.Add(y * 80 + x);
        foreach (int i in nick) canopy.p[i] = Clear;
        Outline(canopy, OGreen);
    }

    // Blossom tree: a dark crooked trunk under a round crown of pink blossom, light clusters on top, petals drifting.
    static void Blossom(int seed, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        for (int y = 71; y >= 34; y--)
        {
            int cx = 40 + (int)Math.Round(Math.Sin((71 - y) * 0.12 + seed) * 2);
            for (int dx = -2; dx <= 2; dx++) trunk.Set(cx + dx, y, dx == -2 ? C(120, 84, 80) : dx == 2 ? C(64, 40, 44) : C(92, 60, 60));
        }
        Line(trunk, 40, 44, 28, 32, C(92, 60, 60)); Line(trunk, 40, 42, 53, 30, C(92, 60, 60)); Line(trunk, 41, 40, 44, 26, C(92, 60, 60));
        for (int dx = -5; dx <= 5; dx++) trunk.Set(40 + dx, 71, Math.Abs(dx) > 3 ? C(64, 40, 44) : C(92, 60, 60));
        Outline(trunk, C(44, 26, 30));
        var lobes = new List<(double x, double y, double r)>();
        for (int k = 0; k < 14; k++)
        {
            double a = H(k, seed, 9) * Math.PI * 2, r = 0.2 + 0.8 * Math.Sqrt(H(k, seed, 10));
            lobes.Add((40 + Math.Cos(a) * r * 20, 27 + Math.Sin(a) * r * 12, 6.5 + H(k, seed, 11) * 3));
        }
        lobes.Sort((p, q) => p.y.CompareTo(q.y));
        foreach (var (lx, ly, lr) in lobes) Oval(canopy, lx, ly, lr, lr * 0.8, (dx, dy, q) => q > 0.78 && dy > 0.15 ? CoD : Ball(dx, dy, CoD, CoM, CoL, CoH));
        var notch = new List<int>();
        for (int y = 0; y < 72; y++)
        for (int x = 0; x < 80; x++)
            if (canopy.On(x, y) && (!canopy.On(x, y - 1) || !canopy.On(x - 1, y) || !canopy.On(x + 1, y)) && H(x, y, seed + 5) < 0.3) notch.Add(y * 80 + x);
        foreach (int i in notch) canopy.p[i] = Clear;
        for (int k = 0; k < 6; k++) { int x = 26 + (int)(H(k, seed, 21) * 28), y = 18 + (int)(H(k, seed, 22) * 14); if (canopy.On(x, y)) { canopy.Set(x, y, Wht); canopy.Set(x + 1, y + 1, CoH); } }
        Outline(canopy, OCoral);
        // a few petals falling below the crown
        foreach (var (x, y) in new[] { (22, 44), (58, 48), (30, 54), (52, 40) }) { canopy.Set(x, y, CoL); canopy.Set(x + 1, y, CoM); }
    }

    static Img TreeShadow()
    {
        var img = new Img(52, 18);
        Oval(img, 26, 9, 24, 8, (dx, dy, q) => Shade);
        return img;
    }

    // ---------- bushes (36×26, pivot 0.5,0) ----------
    // 0 lavender (purple spikes over grey-green tufts), 1 cloudberry (round bush, white flowers, orange berries), 2 feather grass
    static Img Bush(int kind)
    {
        var img = new Img(36, 26);
        if (kind == 0)
        {
            (double x, double y, double r)[] lobes = { (11, 19, 6), (24, 19, 6), (18, 17, 7), (17, 21, 7), (7, 22, 4), (29, 22, 4) };
            foreach (var (x, y, r) in lobes) Oval(img, x, y, r, r * 0.6, (dx, dy, q) => dy > 0.2 ? Md : dy < -0.4 ? Ml : Mm);
            for (int i = 0; i < 11; i++)
            {
                int x = 6 + i * 2 + (int)(H(i, 1, 3) * 2), top = 4 + (int)(H(i, 2, 3) * 7);
                for (int y = top; y < 16; y++) img.Set(x, y, y < top + 5 ? (y % 2 == 0 ? PuL : PuM) : Ml);
                img.Set(x, top, PuL);
            }
        }
        else if (kind == 1)
        {
            (double x, double y, double r)[] lobes = { (11, 16, 6.5), (24, 15, 6.5), (18, 11, 6.5), (17, 19, 7.5), (8, 20, 5), (28, 20, 5) };
            foreach (var (x, y, r) in lobes) Oval(img, x, y, r, r * 0.85, (dx, dy, q) => q > 0.72 && dy > 0.2 ? Fd : Ball(dx, dy, Fd, Fm, Fl, Gl));
            foreach (var (x, y) in new[] { (11, 14), (22, 12), (16, 19), (27, 18), (8, 19) }) { img.Set(x, y, Org); img.Set(x + 1, y, Yel); img.Set(x, y + 1, OrgD); }
            foreach (var (x, y) in new[] { (17, 9), (25, 15), (13, 20) }) { img.Set(x, y, Wht); img.Set(x - 1, y, Wht); img.Set(x + 1, y, Wht); img.Set(x, y - 1, Wht); img.Set(x, y, Yel); }
        }
        else
        {
            for (int i = 0; i < 9; i++)
            {
                double a = Math.PI * (0.18 + i * 0.08), len = 13 + H(i, 5, 6) * 7;
                double dx = -Math.Cos(a), dy = Math.Sin(a);
                for (int s = 0; s <= len; s++)
                {
                    double x = 18 + dx * s + (s > len * 0.5 ? s * 0.1 : 0), y = 24 - dy * s;
                    img.Set((int)x, (int)y, s > len - 5 ? (s % 2 == 0 ? Wht : C(222, 220, 210)) : i % 2 == 0 ? Gl : Gm);
                    if (s > len - 5) img.Set((int)x + 1, (int)y, C(200, 196, 186));
                }
            }
        }
        Outline(img, OGreen);
        return img;
    }

    /// <summary>A little grass tuft round the foot of a prop.</summary>
    static void SandFoot(Img img, int x, int y, int w)
    {
        for (int t = 0; t < w; t++) { int up = t > 0 && t < w - 1 && t % 3 != 0 ? 1 : 0; img.Set(x + t, y - up, Gl); img.Set(x + t, y, Gm); }
        img.Set(x + 1, y - 2, Gh);
    }

    // Sky rock: pale stone with a blue crystal vein and a mossy cap.
    static Img SkyRock(int size)
    {
        int w = size == 0 ? 32 : 24, h = size == 0 ? 24 : 18;
        var img = new Img(w, h);
        double cx = w / 2.0, cy = h - (size == 0 ? 9.5 : 7.5), rx = w / 2.0 - 2, ry = size == 0 ? 9 : 7;
        Oval(img, cx, cy, rx, ry, (dx, dy, q) =>
        {
            if (dy > 0.55 || dx > 0.5) return Rd;
            if (dy < -0.35 && dx < 0.5) return dx < -0.2 && dy < -0.55 ? Rh : Rl;
            return Rm;
        });
        var keep = img.Copy();
        Oval(img, cx - 2, cy - ry * 0.75, rx * 0.6, ry * 0.32, (dx, dy, q) => dy < 0 ? Ml : Mm);
        for (int i = 0; i < img.p.Length; i++) if (keep.p[i].a == 0) img.p[i] = Clear;
        for (int t = 0; t < (size == 0 ? 9 : 6); t++) { int x = (int)(cx - 2 + t * 0.7), y = (int)(cy - 1 + t * 0.6); img.Set(x, y, t % 3 == 0 ? Xh : Xm); img.Set(x + 1, y, Xd); }
        Outline(img, ORock);
        return img;
    }

    // Crystal shard: a cluster of blue crystals pushing out of the meadow.
    static Img CrystalShard()
    {
        var img = new Img(24, 30);
        void Prism(double x, double baseY, double h, double w, double tilt)
        {
            for (int s = 0; s <= h; s++)
            {
                double t = s / h, half = t > 0.75 ? w * (1 - t) / 0.25 : w;
                double cx = x + tilt * s;
                for (int dx = (int)-Math.Round(half); dx <= (int)Math.Round(half); dx++)
                    img.Set((int)Math.Round(cx + dx), (int)(baseY - s), dx < 0 ? (s % 7 == 2 ? Xh : Xl) : dx == 0 ? Xm : Xd);
            }
        }
        Prism(12, 27, 22, 3, 0.05); Prism(7, 27, 13, 2.2, -0.2); Prism(17, 27, 15, 2.4, 0.18);
        Outline(img, OSky);
        SandFoot(img, 3, 29, 18);
        return img;
    }

    // Broken column: a fluted marble stump with its fallen drum beside it.
    static Img ColumnBroken()
    {
        var img = new Img(30, 34);
        for (int y = 6; y < 30; y++) for (int x = 6; x < 16; x++) img.Set(x, y, x == 6 ? Ih : x == 15 ? Id : (x - 6) % 3 == 1 ? Im : Il);
        for (int x = 4; x < 18; x++) { img.Set(x, 30, Id); img.Set(x, 31, C(150, 144, 166)); img.Set(x, 29, Im); }
        // jagged broken top
        for (int x = 6; x < 16; x++) { int cut = 6 + (int)(H(x, 2, 5) * 4); for (int y = 6; y < cut; y++) img.Set(x, y, Clear); img.Set(x, cut, Ih); }
        // the fallen drum lying on its side
        Oval(img, 22, 28, 6, 4, (dx, dy, q) => q < 0.35 ? Im : dy < -0.2 ? Ih : dx > 0.3 ? Id : Il);
        Oval(img, 26, 28, 2.4, 4, (dx, dy, q) => q < 0.5 ? Id : Im);
        foreach (var (x, y) in new[] { (7, 18), (9, 24), (14, 14) }) { img.Set(x, y, Ml); img.Set(x + 1, y, Mm); }
        Outline(img, ORock);
        SandFoot(img, 2, 33, 26);
        return img;
    }

    // ---------- flat decor sheet: 16 frames of 16×16, pivot (0.5, 0), baked into the ground ----------
    // 0-2 flower patches (white, yellow, lilac), 3 clover, 4 pebbles, 5 feather, 6 crystal chip, 7 moss, 8 twig,
    // 9 marble crack, 10 star flower, 11 cloud puff, 12 little blue flower, 13 grass blades, 14 lavender sprig, 15 worn spot
    static Img Flats()
    {
        var img = new Img(256, 16);
        void P(int f, int x, int y, Color32 c) => img.Set(f * 16 + x, y, c);
        void Flower(int f, int x, int y, Color32 petal, Color32 core) { P(f, x, y, core); P(f, x - 1, y, petal); P(f, x + 1, y, petal); P(f, x, y - 1, petal); P(f, x, y + 1, Gd); }
        Flower(0, 5, 10, Wht, Yel); Flower(0, 10, 12, Wht, Yel); Flower(0, 8, 7, Wht, Yel);
        Flower(1, 5, 11, Yel, Org); Flower(1, 11, 9, Yel, Org); Flower(1, 8, 13, Yel, Org);
        Flower(2, 6, 9, PuL, Wht); Flower(2, 10, 12, PuL, Wht); Flower(2, 4, 13, PuL, Wht);
        foreach (var (x, y) in new[] { (6, 11), (9, 10), (8, 12) }) { P(3, x, y, Gl); P(3, x + 1, y, Gh); P(3, x, y + 1, Gd); }
        foreach (var (x, y) in new[] { (5, 12), (9, 11), (11, 13) }) { P(4, x, y, Rh); P(4, x + 1, y, Rl); P(4, x, y + 1, Rd); P(4, x + 1, y + 1, Rm); }
        for (int t = 0; t < 8; t++) { P(5, 4 + t, 12 - t / 3, t == 0 ? C(160, 160, 170) : Wht); if (t > 1 && t < 7) P(5, 4 + t, 13 - t / 3, C(214, 216, 226)); }
        P(6, 7, 11, Xl); P(6, 8, 11, Xm); P(6, 7, 12, Xm); P(6, 8, 12, Xd); P(6, 7, 10, Xh);
        foreach (var (x, y) in new[] { (5, 12), (6, 11), (7, 12), (8, 12), (9, 11), (10, 12), (7, 13), (8, 13) }) P(7, x, y, x % 2 == 0 ? Ml : Mm);
        for (int t = 0; t < 8; t++) P(8, 4 + t, 12 - t / 4, t % 3 == 0 ? Td : Tm);
        for (int t = 0; t < 8; t++) P(9, 4 + t, 11 + (t + 1) / 3 - (t > 5 ? 1 : 0), Id);
        Flower(10, 8, 11, Wht, Yel); P(10, 7, 10, Wht); P(10, 9, 10, Wht); P(10, 7, 12, Wht); P(10, 9, 12, Wht);
        for (int t = 0; t < 8; t++) { int up = t > 1 && t < 6 ? 1 : 0; P(11, 4 + t, 11 - up, Sh); P(11, 4 + t, 12 - up, Sl); P(11, 4 + t, 13, Sd); }
        Flower(12, 6, 11, C(140, 186, 246), Wht); Flower(12, 10, 10, C(140, 186, 246), Wht);
        foreach (int x in new[] { 5, 7, 9, 11 }) { P(13, x, 12, Gd); P(13, x, 11, Gl); P(13, x + (x % 4 == 1 ? 1 : 0), 10, Gh); }
        for (int t = 0; t < 5; t++) { P(14, 7, 13 - t, t < 2 ? Ml : t % 2 == 0 ? PuL : PuM); P(14, 10, 13 - t, t < 2 ? Ml : t % 2 == 0 ? PuM : PuL); }
        foreach (var (x, y) in new[] { (5, 11), (6, 11), (7, 11), (8, 12), (9, 12), (10, 12), (6, 12), (7, 12) }) P(15, x, y, Ld);
        return img;
    }

    // Trodden ground under the camps: worn flagstone dust (3 frames of 32×20).
    static Img Worn()
    {
        var img = new Img(96, 20);
        for (int f = 0; f < 3; f++)
        {
            var t = new Img(32, 20);
            for (int k = 0; k < 3; k++)
            {
                double x = 10 + k * 6 + H(k, f, 3) * 4, y = 10 + H(k, f, 4) * 4, rx = 6 + H(k, f, 5) * 4, ry = 3 + H(k, f, 6) * 2;
                Oval(t, x, y, rx, ry, (dx, dy, q) => Lm);
            }
            var edge = t.Copy();
            for (int y = 0; y < 20; y++)
            for (int x = 0; x < 32; x++)
            {
                if (!edge.On(x, y)) continue;
                if (!edge.On(x, y - 1)) t.Set(x, y, Ld);
                else if (!edge.On(x, y + 1)) t.Set(x, y, Ll);
            }
            for (int k = 0; k < 2; k++) { int x = 8 + (int)(H(k, f, 8) * 16), y = 9 + (int)(H(k, f, 9) * 4); if (t.On(x, y)) { t.Set(x, y, Ld); t.Set(x + 1, y, Ld); } }
            img.Blit(t, f * 32, 0);
        }
        return img;
    }

    // The earthen side of a floating island, hung under its south rim (4 frames of 16×34, baked): a lit lip, layered
    // earth and stone tapering into the sky, with roots and grass trailing down. Frames tile side by side along a rim.
    static Img Rim()
    {
        var img = new Img(64, 34);
        for (int f = 0; f < 4; f++)
            for (int x = 0; x < 16; x++)
            {
                int gx = f * 16 + x;
                int len = 18 + (int)(Math.Sin(gx * 0.39) * 5 + Math.Sin(gx * 1.3 + f) * 3 + H(gx, 1, 7) * 3);
                for (int y = 0; y < len && y < 34; y++)
                {
                    int band = (y + (int)(Math.Sin(gx * 0.5) * 1.5)) / 5;
                    Color32 c = y < 2 ? Eh : y < 4 ? El : band % 3 == 0 ? Em : band % 3 == 1 ? Ed : C(92, 76, 84);
                    if (y > len - 3) c = Ed;
                    if (y > 5 && H(gx, y / 4, 13) < 0.06) c = El; // a pale stone in the earth
                    img.Set(gx, y, c);
                }
                if (H(gx, 2, 17) < 0.16) { int rl = 4 + (int)(H(gx, 3, 17) * 8); for (int t = 0; t < rl && len + t < 34; t++) img.Set(gx, len + t, t % 3 == 2 ? Gl : Gm); }
                else if (H(gx, 4, 17) < 0.12) { for (int t = 0; t < 4 && len + t < 34; t++) img.Set(gx, len + t, Ed); }
            }
        return img;
    }

    // The wind rose inlaid in the Tempest Court floor (1 frame of 128×72, baked): two rings, an eight-point star, a gem.
    static Img Rose()
    {
        var img = new Img(128, 72);
        double cx = 64, cy = 36;
        for (int t = 0; t < 720; t++)
        {
            double a = t / 720.0 * Math.PI * 2;
            img.Set((int)Math.Round(cx + Math.Cos(a) * 60), (int)Math.Round(cy + Math.Sin(a) * 33), Id);
            img.Set((int)Math.Round(cx + Math.Cos(a) * 57), (int)Math.Round(cy + Math.Sin(a) * 31), Ih);
            img.Set((int)Math.Round(cx + Math.Cos(a) * 40), (int)Math.Round(cy + Math.Sin(a) * 22), Id);
        }
        for (int p = 0; p < 8; p++)
        {
            double a = p / 8.0 * Math.PI * 2, len = p % 2 == 0 ? 54 : 34, side = 0.18;
            double tx = cx + Math.Cos(a) * len, ty = cy + Math.Sin(a) * len * 0.55;
            double lx = cx + Math.Cos(a - side * 2) * 9, ly = cy + Math.Sin(a - side * 2) * 9 * 0.55;
            double rx = cx + Math.Cos(a + side * 2) * 9, ry = cy + Math.Sin(a + side * 2) * 9 * 0.55;
            for (int s = 0; s <= 40; s++)
            {
                double t = s / 40.0;
                Line(img, lx + (tx - lx) * t, ly + (ty - ly) * t, cx, cy, p % 2 == 0 ? Xl : Il);
            }
            Line(img, lx, ly, tx, ty, Xm); Line(img, rx, ry, tx, ty, Xd);
            for (int s = 0; s <= 40; s++) { double t = s / 40.0; Line(img, rx + (tx - rx) * t, ry + (ty - ry) * t, cx, cy, p % 2 == 0 ? Xm : Id); }
        }
        Oval(img, cx, cy, 5, 3.5, (dx, dy, q) => q < 0.3 ? Xh : q < 0.7 ? Xl : Xd);
        return img;
    }

    // Fallen blossom petals (3 frames of 24×12).
    static Img Petals()
    {
        var img = new Img(72, 12);
        for (int f = 0; f < 3; f++)
            for (int k = 0; k < 7; k++)
            {
                int x = f * 24 + 2 + (int)(H(k, f, 3) * 19), y = 2 + (int)(H(k, f, 4) * 8);
                img.Set(x, y, k % 3 == 0 ? CoH : CoL); img.Set(x + 1, y, CoM);
            }
        return img;
    }

    // Marble paving slabs set into the court floors (3 frames of 32×20): seams, a crack, a worn star inlay.
    static Img Marble()
    {
        var img = new Img(96, 20);
        for (int f = 0; f < 3; f++)
        {
            int ox = f * 32;
            for (int x = 2; x < 30; x++) { img.Set(ox + x, 4, Id); img.Set(ox + x, 15, Id); img.Set(ox + x, 5, Ih); }
            for (int y = 4; y < 16; y++) { img.Set(ox + 2 + f * 3, y, Id); img.Set(ox + 18 - f * 2, y, Id); img.Set(ox + 19 - f * 2, y, Ih); }
            if (f == 0) for (int t = 0; t < 7; t++) img.Set(ox + 8 + t, 7 + t / 2 + (t % 3 == 0 ? 1 : 0), Id);
            if (f == 1) { foreach (var (x, y) in new[] { (24, 9), (24, 10), (24, 11), (22, 10), (23, 10), (25, 10), (26, 10) }) img.Set(ox + x, y, Xm); img.Set(ox + 24, 10, Xh); }
            if (f == 2) { img.Set(ox + 10, 9, Ml); img.Set(ox + 11, 9, Mm); img.Set(ox + 26, 12, Ml); }
        }
        return img;
    }

    // ---------- animated life (frames side by side) ----------
    static Img Butterfly()
    {
        var img = new Img(40, 10);
        int[] wing = { 3, 2, 1, 2 };
        Color32 w1 = C(150, 200, 250), w2 = C(70, 110, 190);
        for (int f = 0; f < 4; f++)
        {
            int ox = f * 10, w = wing[f], bob = f % 2;
            img.Set(ox + 5, 4 + bob, OWood); img.Set(ox + 5, 5 + bob, OWood);
            for (int t = 1; t <= w; t++)
            {
                img.Set(ox + 5 - t, 3 + bob, w1); img.Set(ox + 5 + t, 3 + bob, w1);
                img.Set(ox + 5 - t, 4 + bob, t == w ? w2 : w1); img.Set(ox + 5 + t, 4 + bob, t == w ? w2 : w1);
            }
            if (w > 1) { img.Set(ox + 4, 5 + bob, Wht); img.Set(ox + 6, 5 + bob, Wht); }
        }
        return img;
    }

    // A small cloud drifting below the islands (6 frames of 48×20): it slides and its puffs breathe.
    static Img CloudDrift()
    {
        var img = new Img(288, 20);
        for (int f = 0; f < 6; f++)
        {
            int ox = f * 48;
            double shift = Math.Sin(f / 6.0 * Math.PI * 2) * 1.5;
            (double x, double y, double r)[] puffs = { (14, 12, 7), (24, 9, 9), (34, 12, 7), (20, 14, 6), (30, 14, 6) };
            for (int i = 0; i < puffs.Length; i++)
            {
                var (x, y, r) = puffs[i];
                double rr = r + Math.Sin(f / 6.0 * Math.PI * 2 + i) * 0.6;
                Oval(img, ox + x + shift, y, rr, rr * 0.7, (dx, dy, q) => dy > 0.35 ? Sd : dy < -0.3 && dx < 0.3 ? Sh : Sl);
            }
        }
        return img;
    }

    // Wind wisp: a curl of bright air that loops and fades (4 frames of 18×10).
    static Img WindWisp()
    {
        var img = new Img(72, 10);
        for (int f = 0; f < 4; f++)
        {
            int ox = f * 18, len = 6 + f * 3;
            for (int t = 0; t < len && t < 16; t++)
            {
                double a = t * 0.55, x = 2 + t, y = 5 + Math.Sin(a + f) * 2.2;
                img.Set(ox + (int)x, (int)Math.Round(y), t > len - 4 ? Wht : C(230, 244, 255, 190));
            }
            if (f == 3) { img.Set(ox + 15, 2, Wht); img.Set(ox + 16, 3, Wht); }
        }
        return img;
    }

    // Swallow standing on the meadow, hopping and flicking its tail (4 frames of 14×10).
    static Img Swallow()
    {
        var img = new Img(56, 10);
        Color32 back = C(40, 52, 110), backL = C(70, 90, 160), belly = C(246, 240, 232), throat = C(210, 90, 70);
        for (int f = 0; f < 4; f++)
        {
            int ox = f * 14, hop = f == 2 ? -1 : 0;
            Oval(img, ox + 7, 6 + hop, 3.5, 2.2, (dx, dy, q) => dy > 0.2 ? belly : dx < -0.2 ? backL : back);
            img.Set(ox + 3, 5 + hop, back); img.Set(ox + 3, 4 + hop, back); img.Set(ox + 2, 5 + hop, Org);
            img.Set(ox + 3, 6 + hop, throat); img.Set(ox + 4, 4 + hop, Wht);
            int tail = f == 1 ? -1 : 0;
            img.Set(ox + 11, 6 + hop + tail, back); img.Set(ox + 12, 5 + hop + tail, back); img.Set(ox + 12, 7 + hop + tail, back); img.Set(ox + 13, 4 + hop + tail, back); img.Set(ox + 13, 8 + hop + tail, back);
            img.Set(ox + 6, 9, C(60, 50, 50)); img.Set(ox + 8, 9, C(60, 50, 50));
        }
        return img;
    }

    // Sun glint on the tarn (4 frames of 12×5).
    static Img WaterGlint()
    {
        var img = new Img(48, 5);
        int[] len = { 2, 5, 8, 4 };
        for (int f = 0; f < 4; f++)
        {
            int l = len[f], x0 = f * 12 + 6 - l / 2;
            for (int t = 0; t < l; t++) img.Set(x0 + t, 2, t == l / 2 ? Wht : Qh);
            if (l > 3) { img.Set(x0 + 1, 3, Qh); img.Set(x0 + l - 2, 1, Qh); }
        }
        return img;
    }

    // ---------- landmarks (original designs) ----------
    // Wind shrine: a ruined round marble temple, one column fallen, a cracked dome, a blue wind orb hovering inside.
    static Img WindShrine()
    {
        var img = new Img(104, 96);
        // stepped platform
        Oval(img, 52, 84, 48, 10, (dx, dy, q) => q > 0.8 ? Id : dy < 0 ? Ih : Im);
        Oval(img, 52, 80, 40, 8, (dx, dy, q) => q > 0.8 ? Id : dy < 0 ? Ih : Il);
        // columns (the third is broken off)
        foreach (var (x, top) in new[] { (22, 26), (40, 30), (64, 52), (82, 26) })
        {
            for (int y = top; y < 80; y++) for (int dx = -3; dx <= 3; dx++) img.Set(x + dx, y, dx == -3 ? Ih : dx == 3 ? Id : (dx + 3) % 2 == 0 ? Im : Il);
            for (int dx = -4; dx <= 4; dx++) { img.Set(x + dx, top, Ih); img.Set(x + dx, 79, Id); }
            if (top > 40) for (int dx = -3; dx <= 3; dx++) img.Set(x + dx, top - (int)(H(dx, 3, 5) * 3), Ih);
        }
        // the dome on its ring beam, a bite missing on the right
        for (int x = 16; x < 89; x++) { img.Set(x, 22, Id); img.Set(x, 23, Im); img.Set(x, 24, Ih); img.Set(x, 25, Id); }
        Oval(img, 52, 22, 34, 16, (dx, dy, q) => dy > 0 ? Clear : dx > 0.45 && dy > -0.55 ? Clear : Ball(dx, dy, Id, Im, Il, Ih));
        for (int x = 70; x < 86; x++) img.Set(x, 22 - (int)(H(x, 1, 7) * 4), Clear);
        // the wind orb with its swirl and two banners
        Oval(img, 52, 56, 7, 7, (dx, dy, q) => q < 0.25 ? Wht : q < 0.6 ? Xl : Xm);
        for (int t = 0; t < 18; t++) { double a = t * 0.5; img.Set(52 + (int)(Math.Cos(a) * (9 + t * 0.15)), 56 + (int)(Math.Sin(a) * (5 + t * 0.1)), C(220, 240, 255)); }
        foreach (int x in new[] { 22, 82 }) for (int y = 30; y < 46; y++) for (int w = 0; w < 5 - (y - 30) / 5; w++) img.Set(x + 4 + w + (int)(Math.Sin(y * 0.4) * 1), y, y % 5 == 0 ? Yel : C(70, 120, 200));
        // fallen column drum on the steps
        Oval(img, 74, 86, 7, 3.5, (dx, dy, q) => q < 0.3 ? Im : dy < 0 ? Ih : Id);
        Outline(img, ORock);
        foreach (var (x, y) in new[] { (20, 70), (84, 60), (40, 76), (60, 82) }) { img.Set(x, y, Ml); img.Set(x + 1, y, Mm); img.Set(x, y + 1, Md); }
        return img;
    }

    // Windmill: a tapering pale stone tower, a wooden cap, four canvas sails, a little door and window.
    static Img Windmill()
    {
        var img = new Img(80, 120);
        for (int y = 40; y < 112; y++)
        {
            int half = 9 + (y - 40) * 7 / 72;
            for (int dx = -half; dx <= half; dx++)
            {
                double s = dx / (double)half;
                Color32 c = s < -0.45 ? Ih : s < 0.45 ? Il : Id;
                if ((y + (dx + 40) / 6 * 3) % 9 == 0) c = Id;
                img.Set(40 + dx, y, c);
            }
        }
        for (int y = 98; y < 112; y++) for (int dx = -3; dx <= 3; dx++) img.Set(40 + dx, y, y == 98 ? Th : Math.Abs(dx) == 3 ? Td : Tm);
        for (int y = 66; y < 72; y++) for (int dx = -2; dx <= 2; dx++) img.Set(40 + dx, y, Math.Abs(dx) == 2 ? Td : C(90, 140, 210));
        // cap
        for (int y = 28; y < 42; y++) { int half = 4 + (y - 28) * 8 / 14; for (int dx = -half; dx <= half; dx++) img.Set(40 + dx, y, dx < -half / 2 ? Th : dx > half / 2 ? Td : Tm); }
        // sails: four latticed blades on a hub
        void Blade(double ang)
        {
            double ca = Math.Cos(ang), sa = Math.Sin(ang);
            for (int s = 3; s < 34; s++)
            {
                double x = 40 + ca * s, y = 36 + sa * s;
                img.Set((int)Math.Round(x), (int)Math.Round(y), Td);
                if (s > 8)
                    for (int w = 1; w <= 5; w++)
                    {
                        double px = x - sa * w, py = y + ca * w;
                        img.Set((int)Math.Round(px), (int)Math.Round(py), (s + w) % 4 == 0 ? Wd : w == 5 ? Wm : Wh);
                    }
            }
        }
        foreach (double a in new[] { -0.6, 0.97, 2.54, 4.11 }) Blade(a);
        Oval(img, 40, 36, 2.5, 2.5, (dx, dy, q) => Td);
        Outline(img, ORock);
        for (int x = 20; x < 60; x++) if (H(x, 2, 5) < 0.7) { img.Set(x, 113, Gl); img.Set(x, 114, Gm); }
        return img;
    }

    // Cloud pillars: two tall weathered stone pillars bound by a ring of cloud, a lintel stone fallen at their feet.
    static Img CloudPillars()
    {
        var img = new Img(76, 104);
        foreach (var (x, top) in new[] { (20, 6), (56, 14) })
        {
            for (int y = top; y < 96; y++) for (int dx = -5; dx <= 5; dx++) img.Set(x + dx, y, dx < -3 ? Rh : dx > 3 ? Rd : (y / 10) % 2 == 0 ? Rl : Rm);
            for (int dx = -6; dx <= 6; dx++) { img.Set(x + dx, top, Rh); img.Set(x + dx, top + 1, Rl); img.Set(x + dx, 95, Rd); }
            for (int y = top + 8; y < 90; y += 13) img.Set(x - 1 + (y % 3), y, Rd);
            foreach (var (vx, vy) in new[] { (x - 4, top + 20), (x + 3, top + 46), (x - 2, top + 64) }) for (int t = 0; t < 8; t++) img.Set(vx + (t % 3 == 0 ? 1 : 0), vy + t, t % 2 == 0 ? Ml : Mm);
        }
        Outline(img, ORock);
        // the cloud ring wrapped round both pillars
        (double x, double y, double r)[] puffs = { (10, 52, 7), (20, 48, 8), (30, 52, 7), (40, 49, 8), (50, 52, 7), (60, 48, 8), (68, 53, 6), (28, 56, 6), (48, 56, 6) };
        foreach (var (x, y, r) in puffs) Oval(img, x, y, r, r * 0.65, (dx, dy, q) => dy > 0.35 ? Sd : dy < -0.3 && dx < 0.3 ? Sh : Sl);
        // fallen lintel
        for (int y = 92; y < 100; y++) for (int x = 26; x < 60; x++) img.Set(x, y, y == 92 ? Rh : y == 99 ? Rd : x % 11 == 0 ? Rm : Rl);
        Outline(img, ORock);
        return img;
    }

    // Sky bell: a great bronze bell hung in a timber frame on a stone plinth.
    static Img SkyBell()
    {
        var img = new Img(76, 92);
        for (int y = 80; y < 90; y++) for (int x = 6; x < 70; x++) img.Set(x, y, y == 80 ? Rh : y == 89 ? Rd : Rl);
        foreach (int x in new[] { 12, 62 }) for (int y = 10; y < 80; y++) for (int dx = -3; dx <= 3; dx++) img.Set(x + dx, y, dx < -1 ? Tl : dx > 1 ? Td : Tm);
        for (int y = 8; y < 16; y++) for (int x = 4; x < 72; x++) img.Set(x, y, y == 8 ? Th : y == 15 ? Td : Tm);
        Line(img, 12, 30, 26, 16, Tm); Line(img, 62, 30, 48, 16, Tm);
        // bell
        for (int y = 22; y < 66; y++)
        {
            double t = (y - 22) / 44.0;
            int half = (int)(8 + t * t * 16 + (y > 60 ? 2 : 0));
            for (int dx = -half; dx <= half; dx++) { double s = dx / (double)half; img.Set(38 + dx, y, s < -0.5 ? BrzL : s < 0.4 ? Brz : BrzD); }
        }
        for (int dx = -26; dx <= 26; dx++) { img.Set(38 + dx, 64, BrzD); img.Set(38 + dx, 65, BrzD); }
        for (int dx = -14; dx <= 14; dx++) img.Set(38 + dx, 44, BrzL);
        for (int y = 16; y < 22; y++) { img.Set(37, y, OWood); img.Set(38, y, OWood); }
        Oval(img, 38, 68, 3, 3, (dx, dy, q) => BrzD);
        foreach (var (x, y) in new[] { (30, 34), (44, 52), (28, 56) }) { img.Set(x, y, C(90, 170, 140)); img.Set(x + 1, y, C(70, 140, 120)); }
        Outline(img, OWood);
        return img;
    }

    // Star dial: a bronze armillary on a marble plinth, used to read the winds.
    static Img StarDial()
    {
        var img = new Img(56, 56);
        for (int y = 34; y < 52; y++) for (int x = 20; x < 36; x++) img.Set(x, y, x == 20 ? Ih : x == 35 ? Id : Il);
        for (int x = 16; x < 40; x++) { img.Set(x, 52, Id); img.Set(x, 33, Ih); img.Set(x, 34, Im); }
        for (int t = 0; t < 72; t++)
        {
            double a = t / 72.0 * Math.PI * 2;
            img.Set(28 + (int)Math.Round(Math.Cos(a) * 15), 18 + (int)Math.Round(Math.Sin(a) * 15), t < 36 ? BrzL : Brz);
            img.Set(28 + (int)Math.Round(Math.Cos(a) * 15), 18 + (int)Math.Round(Math.Sin(a) * 5), BrzD);
            img.Set(28 + (int)Math.Round(Math.Cos(a) * 5), 18 + (int)Math.Round(Math.Sin(a) * 15), Brz);
        }
        Line(img, 18, 30, 38, 6, BrzD);
        Oval(img, 28, 18, 3, 3, (dx, dy, q) => q < 0.4 ? Wht : Xm);
        for (int y = 30; y < 34; y++) { img.Set(27, y, BrzD); img.Set(28, y, Brz); }
        Outline(img, ORock);
        SandFoot(img, 12, 55, 32);
        return img;
    }

    // ---------- rope bridge ----------
    static Img BridgeDeckRope(bool horizontal)
    {
        var img = horizontal ? new Img(16, 24) : new Img(32, 16);
        if (horizontal)
        {
            // boards run across the span with gaps, hung from two ropes
            for (int x = 0; x < 16; x++)
            {
                bool gap = x % 4 == 3;
                for (int y = 2; y < 20; y++) if (!gap) img.Set(x, y, y == 2 ? Th : y == 19 ? Td : x % 4 == 0 ? Tl : Tm);
                img.Set(x, 1, Wm); img.Set(x, 20, Wm); img.Set(x, 21, Wd);
            }
            for (int y = 21; y < 24; y++) img.Set(7, y, Wd);
        }
        else
        {
            for (int y = 0; y < 16; y++)
            {
                bool gap = y % 4 == 3;
                for (int x = 3; x < 29; x++) if (!gap) img.Set(x, y, x == 3 ? Tl : x == 28 ? Td : y % 4 == 0 ? Th : Tm);
                img.Set(1, y, Wm); img.Set(2, y, Wd); img.Set(29, y, Wm); img.Set(30, y, Wd);
                if (y % 8 == 0) { img.Set(0, y, Wl); img.Set(31, y, Wl); }
            }
        }
        return img;
    }

    static Img BridgeRailRope()
    {
        var img = new Img(16, 8);
        for (int x = 0; x < 16; x++) { int sag = (int)Math.Round(Math.Sin(x / 16.0 * Math.PI) * 1.5); img.Set(x, 1 + sag, Wl); img.Set(x, 2 + sag, Wd); }
        for (int y = 0; y < 8; y++) { img.Set(1, y, Tl); img.Set(2, y, Td); }
        img.Set(1, 0, Th);
        return img;
    }

    // ---------- portal ----------
    static Img PortalFrame()
    {
        var img = new Img(44, 46);
        for (int y = 6; y < 46; y++) for (int x = 2; x < 10; x++) img.Set(x, y, x < 4 ? Ih : x > 7 ? Id : (y / 6) % 2 == 0 ? Im : Il);
        for (int y = 6; y < 46; y++) for (int x = 34; x < 42; x++) img.Set(x, y, x < 36 ? Ih : x > 39 ? Id : (y / 6) % 2 == 0 ? Im : Il);
        for (int y = 3; y < 10; y++) for (int x = 0; x < 44; x++) img.Set(x, y, y < 5 ? Ih : y > 8 ? Id : Il);
        // a pair of stone wings spread over the lintel, a blue gem between them
        for (int s = 0; s < 14; s++) { int len = 8 - s / 2; for (int t = 0; t < len; t++) { img.Set(21 - s, 3 - t / 3 - (s > 6 ? 1 : 0), t == 0 ? Ih : Il); img.Set(22 + s, 3 - t / 3 - (s > 6 ? 1 : 0), t == 0 ? Ih : Il); } }
        Oval(img, 22, 5, 2.5, 2.5, (dx, dy, q) => q < 0.4 ? Xh : Xm);
        foreach (var (x, y) in new[] { (5, 20), (37, 28), (4, 38) }) { img.Set(x, y, Ml); img.Set(x + 1, y, Mm); }
        Outline(img, ORock);
        return img;
    }

    // ---------- candidate: kit sheet + animated scene from the real layout ----------
    sealed class KitSet
    {
        public Dictionary<string, Img> fills = new Dictionary<string, Img>();
        public List<(Img sheet, Func<string, bool> isB)> duals = new List<(Img, Func<string, bool>)>();
        public Dictionary<string, (Img t, Img c)> trees = new Dictionary<string, (Img, Img)>();
        public Dictionary<string, Img> props = new Dictionary<string, Img>();
        public Dictionary<string, (Img sheet, int frames, int fw)> anim = new Dictionary<string, (Img, int, int)>();
        public Img shadow, flats, deckH, deckV, rail, cliff, fall, foam;
        public Dictionary<string, List<(Img img, int px, int py)>> mobs = new Dictionary<string, List<(Img, int, int)>>();
        public Dictionary<string, (Img sheet, int fw)> flatSheets = new Dictionary<string, (Img, int)>();
    }

    static readonly string[] FillKinds = { "grass", "dark", "forest", "dirt", "sand", "ice", "shallow", "deep", "void" };

    static KitSet Build()
    {
        var k = new KitSet();
        foreach (var n in FillKinds) k.fills[n] = Fill(n);
        k.duals.Add((Dual("dark", Clear, Clear, Clear, Clear, 405, false, "grass"), s => s == "Dark" || s == "Forest" || s == "Plateau"));
        k.duals.Add((Dual("forest", Clear, Clear, Clear, Clear, 406), s => s == "Forest"));
        k.duals.Add((Dual("dirt", Ld, Clear, Clear, Clear, 404), s => s == "Dirt"));
        // cloud banks: a bright crest inside the edge and a soft blue shadow cast on the meadow
        k.duals.Add((Dual("sand", Sh, Clear, C(60, 110, 120, 70), Clear, 402, true), s => s == "Sand"));
        k.duals.Add((Dual("ice", Id, Ih, Clear, Clear, 403), s => s == "Ice"));
        k.duals.Add((Dual("shallow", Ql, Clear, Md, Clear, 407), s => s == "Shallow"));
        k.duals.Add((Dual("deep", Bl, Clear, Qd, Clear, 408), s => s == "Deep"));
        k.duals.Add((VoidDual(), s => s == "Void"));
        SilverBirch(1, out var a, out var b); k.trees["Tree_Silverbirch"] = (a, b);
        WindPine(2, out a, out b); k.trees["Tree_Windpine"] = (a, b);
        Blossom(3, out a, out b); k.trees["Tree_Blossom"] = (a, b);
        k.shadow = TreeShadow();
        k.props["Bush_Lavender"] = Bush(0); k.props["Bush_Cloudberry"] = Bush(1); k.props["Bush_Feathergrass"] = Bush(2);
        k.props["Rock_Sky_L"] = SkyRock(0); k.props["Rock_Sky_M"] = SkyRock(1);
        k.props["Crystal_Shard"] = CrystalShard(); k.props["Column_Broken"] = ColumnBroken();
        k.props["Wind_Shrine"] = WindShrine(); k.props["Windmill"] = Windmill(); k.props["Cloud_Pillars"] = CloudPillars();
        k.props["Sky_Bell"] = SkyBell(); k.props["Star_Dial"] = StarDial();
        k.props["Portal_Frame"] = PortalFrame(); k.props["Signpost"] = Signpost();
        k.anim["Butterfly"] = (Butterfly(), 4, 10);
        k.anim["Cloud_Drift"] = (CloudDrift(), 6, 48);
        k.anim["Wind_Wisp"] = (WindWisp(), 4, 18);
        k.anim["Swallow"] = (Swallow(), 4, 14);
        k.anim["Water_Glint"] = (WaterGlint(), 4, 12);
        k.flats = Flats();
        k.flatSheets["Flats"] = (k.flats, 16);
        k.flatSheets["Worn"] = (Worn(), 32);
        k.flatSheets["Petals"] = (Petals(), 24);
        k.flatSheets["Marble"] = (Marble(), 32);
        k.flatSheets["Rim"] = (Rim(), 16);
        k.flatSheets["Rose"] = (Rose(), 128);
        k.deckH = BridgeDeckRope(true); k.deckV = BridgeDeckRope(false); k.rail = BridgeRailRope();
        k.cliff = new Img(96, 56); k.fall = new Img(120, 48); k.foam = new Img(112, 6);
        foreach (var (mob, file) in new[] { ("Goblin", "Goblin_Goblin_Sheet"), ("Goblin Archer", "GoblinArcher_GoblinArcher_Sheet"), ("Satyr", "Satyr_Satyr_Sheet"),
            ("Gobrider", "Gobrider_Gobrider_Sheet"), ("Elite Gobrider", "GobriderElite_GobriderElite_Sheet"), ("Warlord", "GobriderWarlord_GobriderWarlord_Sheet"),
            ("Dryad", "Dryad_Dryad_Sheet"), ("Dryad Rider", "DryadRider_DryadRider_Sheet") })
        {
            var frames = MobFrames(file);
            // the game tints Sky monsters a warm dawn white (ExploreRegion.MobTint); match it here
            bool rider = mob == "Gobrider" || mob == "Elite Gobrider";
            float tr = 1f, tg = rider ? 0.94f : 0.9f, tb = rider ? 0.82f : 0.96f;
            foreach (var (img, _, _) in frames)
                for (int i = 0; i < img.p.Length; i++) { var c = img.p[i]; img.p[i] = C((int)(c.r * tr), (int)(c.g * tg), (int)(c.b * tb), c.a); }
            k.mobs[mob] = frames;
        }
        return k;
    }

    static List<(Img img, int px, int py)> MobFrames(string file)
    {
        string path = "Assets/Art/Rebuild/R2C/Monsters/" + file + ".png";
        var list = new List<(string name, Img img, int px, int py)>();
        var tex = new Texture2D(2, 2);
        if (!ImageConversion.LoadImage(tex, File.ReadAllBytes(Root + path))) return new List<(Img, int, int)>();
        var pix = tex.GetPixels32();
        foreach (var o in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (!(o is Sprite sp) || !sp.name.Contains("_Idle_Down_")) continue;
            var r = sp.rect;
            int w = (int)r.width, h = (int)r.height;
            var img = new Img(w, h);
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) img.Set(x, h - 1 - y, pix[((int)r.y + y) * tex.width + (int)r.x + x]);
            list.Add((sp.name, img, (int)sp.pivot.x, h - (int)sp.pivot.y));
        }
        UnityEngine.Object.DestroyImmediate(tex);
        list.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
        var o2 = new List<(Img, int, int)>();
        foreach (var e in list) o2.Add((e.img, e.px, e.py));
        return o2;
    }

    // Water life sits centred on its point; land life stands on it.
    static bool Ground(string s) => s == "Water_Glint" || s == "Cloud_Drift" || s == "Wind_Wisp";

    static Img Scene(KitSet k, GameplayPrototype.CampMap.MapStats st, string text, int wx0, int wy0, int sw, int sh, int frame)
    {
        int cx0 = wx0 / 16, cy0 = wy0 / 16, ncx = sw / 16 + 2, ncy = sh / 16 + 2;
        var scene = new Img(sw, sh);
        string K(int cx, int cy) => cx < 0 || cy < 0 || cx >= st.nx || cy >= st.ny ? "Grass" : st.kinds[cy * st.nx + cx];
        string Fk(string s) { if (s == "Plateau") return "dark"; var l = s.ToLowerInvariant(); return k.fills.ContainsKey(l) ? l : "grass"; }
        int ox = -(wx0 % 16), oy = -(wy0 % 16);
        for (int j = 0; j < ncy; j++)
        for (int i = 0; i < ncx; i++)
        {
            int v = (int)(H(cx0 + i, cy0 + j, 3) * 4) % 4;
            scene.Blit(k.fills[Fk(K(cx0 + i, cy0 + j))], ox + i * 16, oy + j * 16, v * 16, 0, 16, 16);
        }
        string[] rank = { "Grass", "Dark", "Forest", "Dirt", "Water", "Sand", "Ice", "Shallow", "Deep", "Lava", "Void" };
        int R(string s) { int r = Array.IndexOf(rank, s); return s == "Plateau" ? 1 : r < 0 ? 0 : r; }
        for (int j = -1; j < ncy; j++)
        for (int i = -1; i < ncx; i++)
        {
            string a = K(cx0 + i, cy0 + j), b = K(cx0 + i + 1, cy0 + j), c = K(cx0 + i, cy0 + j + 1), d = K(cx0 + i + 1, cy0 + j + 1);
            if (a == b && b == c && c == d) continue;
            if (a == "Cliff" || b == "Cliff" || c == "Cliff" || d == "Cliff") continue;
            string low = a;
            foreach (var s in new[] { b, c, d }) if (R(s) < R(low)) low = s;
            int v = (int)(H(cx0 + i, cy0 + j, 3) * 4) % 4;
            scene.Blit(k.fills[Fk(low)], ox + 8 + i * 16, oy + 8 + j * 16, v * 16, 0, 16, 16);
        }
        foreach (var (sheet, isB) in k.duals)
            for (int j = -1; j < ncy; j++)
            for (int i = -1; i < ncx; i++)
            {
                string a = K(cx0 + i, cy0 + j), b = K(cx0 + i + 1, cy0 + j), c = K(cx0 + i, cy0 + j + 1), d = K(cx0 + i + 1, cy0 + j + 1);
                if (a == "Cliff" || b == "Cliff" || c == "Cliff" || d == "Cliff") continue;
                int m = (isB(a) ? 1 : 0) + (isB(b) ? 2 : 0) + (isB(c) ? 4 : 0) + (isB(d) ? 8 : 0);
                if (m == 0 || m == 15) continue;
                scene.Blit(sheet, ox + 8 + i * 16, oy + 8 + j * 16, m % 4 * 16, m / 4 * 16, 16, 16);
            }
        // the cliff, approximated per 16 px column: the face hangs from the first cliff cell, the waterfall runs down it
        int fallX = 0;
        var fm = Regex.Match(text, "\"waterfallX\"\\s*:\\s*(\\d+)");
        if (fm.Success) fallX = int.Parse(fm.Groups[1].Value);
        for (int i = -1; i < ncx; i++)
        {
            int cx = cx0 + i, top = -1, bot = -1;
            for (int cy = 0; cy < Math.Min(st.ny, 12); cy++) if (K(cx, cy) == "Cliff") { if (top < 0) top = cy; bot = cy; }
            if (top < 0) continue;
            int y0 = top * 16 - 8 - wy0, x = cx * 16 - wx0, col = ((cx % 6) + 6) % 6;
            int faceH = (bot + 1) * 16 - top * 16 + 8;
            scene.Blit(k.cliff, x, y0, col * 16, 0, 16, 9);
            for (int y = 9; y < faceH - 4; y++) scene.Blit(k.cliff, x, y0 + y, col * 16, 9 + (y - 9) % 43, 16, 1);
            scene.Blit(k.cliff, x, y0 + faceH - 4, col * 16, 52, 16, 4);
        }
        if (fallX > 0 && fallX - wx0 > -30 && fallX - wx0 < sw + 30)
        {
            int top = -1, bot = -1, cxF = fallX / 16;
            for (int cy = 0; cy < Math.Min(st.ny, 12); cy++) if (K(cxF, cy) == "Cliff") { if (top < 0) top = cy; bot = cy; }
            if (top >= 0)
            {
                int y0 = top * 16 - wy0, y1 = (bot + 1) * 16 + 4 - wy0, f = frame % 6;
                for (int y = y0; y < y1; y += 48) scene.Blit(k.fall, fallX - wx0 - 10, y, f * 20, 0, 20, Math.Min(48, y1 - y));
                scene.Blit(k.foam, fallX - wx0 - 14, y1 - 4, (frame % 4) * 28, 0, 28, 6);
            }
        }
        foreach (Match m in Regex.Matches(text, "\"flat\"\\s*:\\s*\"(\\w+)\"\\s*,\\s*\"f\"\\s*:\\s*(\\d+)\\s*,\\s*\"x\"\\s*:\\s*(\\d+)\\s*,\\s*\"y\"\\s*:\\s*(\\d+)"))
        {
            if (!k.flatSheets.TryGetValue(m.Groups[1].Value, out var fs)) continue;
            int f = int.Parse(m.Groups[2].Value), x = int.Parse(m.Groups[3].Value) - wx0, y = int.Parse(m.Groups[4].Value) - wy0;
            if (x < -32 || y < -32 || x > sw + 32 || y > sh + 32) continue;
            int frames = fs.sheet.w / fs.fw;
            scene.Blit(fs.sheet, x - fs.fw / 2, y - fs.sheet.h, f % frames * fs.fw, 0, fs.fw, fs.sheet.h);
        }
        var items = new List<(int x, int y, string s)>();
        foreach (Match m in Regex.Matches(text, "\"sprite\"\\s*:\\s*\"([^\"]+)\"\\s*,\\s*\"x\"\\s*:\\s*(\\d+)\\s*,\\s*\"y\"\\s*:\\s*(\\d+)"))
        {
            int x = int.Parse(m.Groups[2].Value) - wx0, y = int.Parse(m.Groups[3].Value) - wy0;
            if (x < -80 || y < -10 || x > sw + 80 || y > sh + 130) continue;
            items.Add((x, y, m.Groups[1].Value));
        }
        foreach (Match m in Regex.Matches(text, "\"mob\"\\s*:\\s*\"([^\"]+)\"\\s*,\\s*\"sheet\"\\s*:\\s*\"[^\"]*\"\\s*,\\s*\"x\"\\s*:\\s*(-?\\d+)\\s*,\\s*\"y\"\\s*:\\s*(-?\\d+)"))
        {
            int x = int.Parse(m.Groups[2].Value) - wx0, y = int.Parse(m.Groups[3].Value) - wy0;
            if (x < -40 || y < -10 || x > sw + 40 || y > sh + 60) continue;
            items.Add((x, y, "mob:" + m.Groups[1].Value));
        }
        foreach (var (x, y, s) in items)
            if (Ground(s) && k.anim.TryGetValue(s, out var an))
            {
                int fr = (frame + (int)(H(x, y, 5) * an.frames)) % an.frames;
                scene.Blit(an.sheet, x - an.fw / 2, y - an.sheet.h / 2, fr * an.fw, 0, an.fw, an.sheet.h);
            }
        foreach (Match m in Regex.Matches(text, "\"x0\"\\s*:\\s*(\\d+)\\s*,\\s*\"x1\"\\s*:\\s*(\\d+)\\s*,\\s*\"y0\"\\s*:\\s*(\\d+)\\s*,\\s*\"y1\"\\s*:\\s*(\\d+)\\s*,\\s*\"hor\"\\s*:\\s*(true|false)"))
        {
            int x0 = int.Parse(m.Groups[1].Value) - wx0, x1 = int.Parse(m.Groups[2].Value) - wx0, y0 = int.Parse(m.Groups[3].Value) - wy0, y1 = int.Parse(m.Groups[4].Value) - wy0;
            if (m.Groups[5].Value == "false")
                for (int y = y0; y < y1; y += 16) scene.Blit(k.deckV, (x0 + x1) / 2 - k.deckV.w / 2, y - k.deckV.h);
            else
                for (int x = x0; x < x1; x += 16) { scene.Blit(k.deckH, x, y1 - k.deckH.h); scene.Blit(k.rail, x, y0 - k.rail.h); }
        }
        items.Sort((a, b) => a.y.CompareTo(b.y));
        foreach (var (x, y, s) in items)
        {
            double phase = x * 0.022 + y * 0.008;
            int sway = (int)Math.Round(Math.Sin(frame / 8.0 * Math.PI * 2 - phase));
            if (k.trees.TryGetValue(s, out var tr))
            {
                scene.Blit(k.shadow, x - 26, y - 9);
                scene.Blit(tr.t, x - 40, y - 70);
                scene.Blit(tr.c, x - 40 + sway, y - 70);
            }
            else if (k.props.TryGetValue(s, out var p)) scene.Blit(p, x - p.w / 2 + (s.StartsWith("Bush") ? sway : 0), y - p.h);
            else if (s.StartsWith("mob:") && k.mobs.TryGetValue(s.Substring(4), out var mf) && mf.Count > 0)
            {
                var (mi, mpx, mpy) = mf[(frame / 2 + (int)(H(x, y, 9) * mf.Count)) % mf.Count];
                var ms = new Img(20, 6); Oval(ms, 10, 3, 10, 3, (dx, dy, q) => Shade); scene.Blit(ms, x - 10, y - 4);
                scene.Blit(mi, x - mpx, y - mpy);
            }
            else if (!Ground(s) && k.anim.TryGetValue(s, out var an))
            {
                int fr = (frame + (int)(H(x, y, 5) * an.frames)) % an.frames;
                scene.Blit(an.sheet, x - an.fw / 2, y - an.sheet.h, fr * an.fw, 0, an.fw, an.sheet.h);
            }
        }
        return scene;
    }

    public static string Candidate(int wx0, int wy0, int jx0, int jy0)
    {
        var k = Build();
        if (!GameplayPrototype.CampMap.BakeStats("Sky", null, out var st)) return "bake refused";
        string text = Resources.Load<TextAsset>("World/OutdoorMaps/Sky_Layout").text;
        const int sw = 480, sh = 270;
        var frames = new List<Img>();
        for (int f = 0; f < 8; f++) frames.Add(Scene(k, st, text, wx0, wy0, sw, sh, f));
        string dir = Root + "Docs/WorldArt/Regions/Sky/";
        frames[0].Save(dir + "v2_candidate_scene.png", 3);
        Gif.Write(dir + "v2_candidate_scene.gif", frames, 2, 14);
        Scene(k, st, text, jx0, jy0, sw, sh, 0).Save(dir + "v2_candidate_camp.png", 3);
        Scene(k, st, text, 2600, 300, sw, sh, 0).Save(dir + "v2_candidate_court.png", 3);
        Scene(k, st, text, 1880, 220, sw, sh, 0).Save(dir + "v2_candidate_bridge.png", 3);

        var sheet = new Img(640, 210);
        for (int y = 0; y < sheet.h; y++) for (int x = 0; x < sheet.w; x++) sheet.Set(x, y, C(24, 34, 52));
        int sx = 4;
        foreach (var n in FillKinds) { sheet.Blit(k.fills[n], sx, 4); sx += 68; }
        sx = 4;
        for (int i = 2; i < k.duals.Count; i++) { sheet.Blit(k.duals[i].sheet, sx, 24); sx += 68; }
        sx = 420;
        foreach (var n in new[] { "Tree_Silverbirch", "Tree_Windpine", "Tree_Blossom" }) { sheet.Blit(k.shadow, sx + 14, 155); sheet.Blit(k.trees[n].t, sx, 94); sheet.Blit(k.trees[n].c, sx, 94); sx += 72; }
        sx = 4;
        foreach (var n in new[] { "Bush_Lavender", "Bush_Cloudberry", "Bush_Feathergrass" }) { sheet.Blit(k.props[n], sx, 122); sx += 40; }
        sheet.Blit(k.props["Rock_Sky_L"], 124, 124); sheet.Blit(k.props["Rock_Sky_M"], 160, 130); sheet.Blit(k.props["Crystal_Shard"], 190, 118); sheet.Blit(k.props["Column_Broken"], 218, 114);
        sheet.Blit(k.deckV, 260, 150); sheet.Blit(k.deckV, 260, 166); sheet.Blit(k.deckH, 300, 158); sheet.Blit(k.deckH, 316, 158); sheet.Blit(k.rail, 300, 152); sheet.Blit(k.rail, 316, 152);
        sheet.Blit(k.flats, 4, 98, 0, 0, 256, 16);
        int ay = 92;
        foreach (var n in new[] { "Butterfly", "Swallow", "Wind_Wisp", "Water_Glint", "Cloud_Drift" }) { var an = k.anim[n]; sheet.Blit(an.sheet, 268, ay, 0, 0, Math.Min(150, an.fw * an.frames), an.sheet.h); ay += an.sheet.h + 3; }
        sheet.Blit(k.flatSheets["Worn"].sheet, 4, 164); sheet.Blit(k.flatSheets["Petals"].sheet, 104, 168); sheet.Blit(k.flatSheets["Marble"].sheet, 4, 186);
        sheet.Save(dir + "v2_candidate_kit.png", 2);
        var lm = new Img(620, 150); for (int y = 0; y < lm.h; y++) for (int x = 0; x < lm.w; x++) lm.Set(x, y, y < 112 ? Vm : Gm);
        lm.Blit(k.props["Wind_Shrine"], 4, 50); lm.Blit(k.props["Windmill"], 112, 26); lm.Blit(k.props["Cloud_Pillars"], 196, 42); lm.Blit(k.props["Sky_Bell"], 280, 54);
        lm.Blit(k.props["Star_Dial"], 364, 90); lm.Blit(k.props["Portal_Frame"], 430, 100); lm.Blit(RockCracked(), 490, 106);
        lm.Save(dir + "v2_candidate_landmarks.png", 3);
        return dir + "v2_candidate_scene.gif";
    }

    static Img TallGrass()
    {
        var img = new Img(60, 9);
        for (int f = 0; f < 6; f++)
        {
            bool dark = f >= 3;
            int lean = f % 3 - 1;
            Color32 d = dark ? Dd : Gd, m = dark ? Dm : Gm, l = dark ? Dl : Gl, h = dark ? Gl : Gh;
            int[] bx = { 1, 3, 5, 7, 9 }, bh = { 5, 8, 6, 8, 4 };
            for (int b = 0; b < 5; b++)
                for (int t = 0; t < bh[b]; t++)
                {
                    int x = bx[b] + (t > bh[b] / 2 ? lean : 0) - 1 + f * 10;
                    img.Set(x, 8 - t, t == 0 ? d : t == bh[b] - 1 ? h : t > bh[b] / 2 ? l : m);
                }
            if (f % 3 == 1) img.Set(f * 10 + 6, 0, Wht);
        }
        return img;
    }

    static Img Decals()
    {
        var img = new Img(40, 4);
        void P(int f, int x, int y, Color32 c) => img.Set(f * 4 + x, y, c);
        P(0, 1, 1, Wht); P(0, 1, 2, Gd);
        P(1, 2, 1, Yel); P(1, 2, 2, Gd);
        P(2, 1, 2, Rl); P(2, 2, 2, Rm); P(2, 1, 3, Rd);
        P(3, 0, 2, Gl); P(3, 1, 1, Gh); P(3, 2, 2, Gl);
        P(4, 1, 1, Pink); P(4, 1, 2, Gd);
        P(5, 1, 2, Dd); P(5, 2, 2, Dd);
        P(6, 0, 1, Lav); P(6, 1, 1, PuD);
        P(7, 2, 2, Gh); P(7, 1, 3, Gl);
        P(8, 1, 1, Sl); P(8, 2, 2, Sd);
        P(9, 1, 2, Gd); P(9, 2, 1, Gl);
        return img;
    }

    // ---------- portal swirl, sign, chest ----------
    static Img PortalSwirl()
    {
        var img = new Img(144, 30);
        for (int f = 0; f < 6; f++)
            for (int y = 0; y < 30; y++)
            for (int x = 0; x < 24; x++)
            {
                double dx = (x - 11.5) / 12, dy = (y - 14.5) / 15, r = Math.Sqrt(dx * dx + dy * dy);
                if (r > 1) continue;
                double a = Math.Atan2(dy, dx) + r * 5 - f * Math.PI / 3;
                double s = Math.Sin(a * 2);
                Color32 c = r > 0.9 ? Qd : s > 0.6 ? Qh : s > 0 ? Ql : s > -0.6 ? Qm : Bm;
                img.Set(f * 24 + x, y, c);
            }
        return img;
    }

    static Img Signpost()
    {
        var img = new Img(24, 30);
        for (int y = 8; y < 30; y++) { img.Set(11, y, Wl); img.Set(12, y, Wm); img.Set(13, y, Wd); }
        for (int y = 3; y < 12; y++) for (int x = 1; x < 22; x++) img.Set(x, y, y == 3 ? Wh : y == 11 ? Wd : Wl);
        img.Set(22, 6, Wl); img.Set(22, 7, Wl); img.Set(23, 7, Wd); img.Set(22, 8, Wl);
        for (int x = 4; x < 18; x += 3) img.Set(x, 7, Wd);
        Outline(img, OWood);
        img.Set(3, 2, CoM); img.Set(4, 2, Wht);
        SandFoot(img, 7, 29, 10);
        return img;
    }

    static Img Chest(bool open)
    {
        var img = new Img(16, 14);
        for (int y = 5; y < 14; y++) for (int x = 1; x < 15; x++) img.Set(x, y, y == 5 ? Th : y == 13 ? Td : x == 1 || x == 14 ? Td : Tl);
        for (int y = 5; y < 14; y++) { img.Set(4, y, Yel); img.Set(11, y, Yel); }
        if (open)
        {
            for (int x = 2; x < 14; x++) { img.Set(x, 5, C(40, 26, 22)); img.Set(x, 6, C(40, 26, 22)); }
            for (int y = 0; y < 4; y++) for (int x = 1; x < 15; x++) img.Set(x, y, y == 0 ? Th : Tm);
            img.Set(7, 5, Yel); img.Set(9, 5, Wht);
        }
        else
        {
            for (int y = 1; y < 6; y++) for (int x = 1; x < 15; x++) img.Set(x, y, y == 1 ? Th : y == 5 ? Td : Tm);
            for (int y = 1; y < 6; y++) { img.Set(4, y, Yel); img.Set(11, y, Yel); }
            img.Set(7, 6, Yel); img.Set(8, 6, Yel); img.Set(7, 7, YelD); img.Set(8, 7, YelD);
        }
        Outline(img, OWood);
        return img;
    }

    // ---------- secret covers ----------
    static Img RockCracked()
    {
        var img = new Img(48, 40);
        Oval(img, 24, 24, 22, 15, (dx, dy, q) =>
        {
            if (dy < -0.4 && dx < 0.4) return dx < -0.25 && dy < -0.6 ? Rh : Rl;
            if (dx > 0.45 || dy > 0.5) return Rd;
            return Rm;
        });
        var keep = img.Copy();
        Oval(img, 18, 13, 12, 4, (dx, dy, q) => dy < 0 ? Ml : Mm);
        for (int i = 0; i < img.p.Length; i++) if (keep.p[i].a == 0) img.p[i] = Clear;
        int[] cr = { 24, 25, 24, 23, 24, 26, 27, 26, 25, 26, 27, 28, 27 };
        for (int t = 0; t < cr.Length; t++) { img.Set(cr[t], 12 + t * 2, C(30, 34, 44)); img.Set(cr[t], 13 + t * 2, C(30, 34, 44)); img.Set(cr[t] + 1, 13 + t * 2, Rd); }
        foreach (var (x, y) in new[] { (12, 30), (16, 33), (34, 31), (38, 28) }) { img.Set(x, y, Wh); img.Set(x + 1, y, Wl); }
        Outline(img, ORock);
        SandFoot(img, 1, 39, 8); SandFoot(img, 38, 39, 8);
        return img;
    }

    static Img RockRubble()
    {
        var img = new Img(48, 18);
        foreach (var (x, y, r) in new[] { (8, 13, 5.0), (19, 14, 4.0), (30, 12, 5.5), (40, 14, 4.0), (24, 9, 3.0) })
            Oval(img, x, y, r, r * 0.7, (dx, dy, q) => Ball(dx, dy, Rd, Rm, Rl, Rh));
        Outline(img, ORock);
        return img;
    }

    static Img Sparkle()
    {
        var img = new Img(7, 7);
        img.Set(3, 3, Wht);
        for (int k = 1; k <= 3; k++) { var c = k == 1 ? Yel : C(252, 214, 88, 180); img.Set(3 - k, 3, c); img.Set(3 + k, 3, c); img.Set(3, 3 - k, c); img.Set(3, 3 + k, c); }
        img.Set(2, 2, Yel); img.Set(4, 4, Yel); img.Set(2, 4, Yel); img.Set(4, 2, Yel);
        return img;
    }

    // ---------- export ----------
    const string ResDir = Root + "Assets/Resources/World/OutdoorMaps/";
    const string Twin = "Assets/Resources/World/OutdoorMaps/Tropical/Trees/Tree_Leaf_Canopy.png";

    public static string Kit()
    {
        var k = Build();
        var rows = new List<string> { "file,width,height,frames,frame_w,frame_h,pivot_xy_normalized,note" };
        var assets = new List<string>();
        string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
        void W(Img img, string rel, int frames, int fw, int fh, double px, double py, string note)
        {
            string file = "Sky/" + rel + ".png";
            img.Save(ResDir + file, 1);
            rows.Add(file + "," + img.w + "," + img.h + "," + frames + "," + fw + "," + fh + "," + F(px) + "," + F(py) + "," + note);
            assets.Add("Assets/Resources/World/OutdoorMaps/" + file);
        }
        void One(Img img, string rel, double px, double py, string note) => W(img, rel, 1, img.w, img.h, px, py, note);

        foreach (var (n, kind) in new[] { ("Grass", "grass"), ("Dark", "dark"), ("Forest", "forest"), ("Dirt", "dirt"), ("Sand", "sand"), ("Ice", "ice"), ("Shallow", "shallow"), ("Deep", "deep"), ("Void", "void") })
            W(k.fills[kind], "Ground/Fill_" + n, 4, 16, 16, 0, 0, "4 variants, picked per cell");
        W(k.duals[0].sheet, "Ground/Dual_GrassToDark", 16, 16, 16, 0, 0, "full tiles; index TL+2TR+4BL+8BR");
        W(k.duals[1].sheet, "Ground/Dual_DarkToForest_Overlay", 16, 16, 16, 0, 0, "overlay");
        W(k.duals[2].sheet, "Ground/Dual_GrassToDirt_Overlay", 16, 16, 16, 0, 0, "overlay");
        W(k.duals[3].sheet, "Ground/Dual_GrassToSand_Overlay", 16, 16, 16, 0, 0, "overlay; cloud bank");
        W(k.duals[4].sheet, "Ground/Dual_GrassToIce_Overlay", 16, 16, 16, 0, 0, "overlay; marble paving");
        W(k.duals[5].sheet, "Ground/Dual_GrassToShallow_Overlay", 16, 16, 16, 0, 0, "overlay; tarn with a mossy bank");
        W(k.duals[6].sheet, "Ground/Dual_GrassToDeep_Overlay", 16, 16, 16, 0, 0, "overlay; deep tarn");
        W(k.duals[7].sheet, "Ground/Dual_GrassToVoid_Overlay", 16, 16, 16, 0, 0, "overlay; open sky with the island's earthen side under the rim");
        W(TallGrass(), "Ground/TallGrass", 6, 10, 9, 0.5, 0, "highland grass; 0-2 light sway, 3-5 dark sway");
        W(Decals(), "Ground/Decals", 10, 4, 4, 0.5, 0, "baked specks");
        W(k.flats, "Ground/Flats", 16, 16, 16, 0.5, 0, "baked flat decor");
        W(k.flatSheets["Worn"].sheet, "Ground/Worn", 3, 32, 20, 0.5, 0, "baked worn flagstone under camps");
        W(k.flatSheets["Petals"].sheet, "Ground/Petals", 3, 24, 12, 0.5, 0, "baked fallen blossom");
        W(k.flatSheets["Marble"].sheet, "Ground/Marble", 3, 32, 20, 0.5, 0, "baked marble slabs on the paving");
        W(k.flatSheets["Rim"].sheet, "Ground/Rim", 4, 16, 34, 0.5, 0, "baked island side under each south rim");
        W(k.flatSheets["Rose"].sheet, "Ground/Rose", 1, 128, 72, 0.5, 0, "baked wind rose in the Tempest Court");


        foreach (var t in k.trees)
        {
            One(t.Value.t, "Trees/" + t.Key + "_Trunk", 0.5, 0.028, "trunk; canopy shares the frame");
            One(t.Value.c, "Trees/" + t.Key + "_Canopy", 0.5, 0.028, "sways, fades near the hero");
        }
        One(k.trees["Tree_Blossom"].c, "Trees/Tree_TealDark_Canopy", 0.5, 0.028, "canopy secret cover");
        One(k.shadow, "Trees/Tree_Shadow", 0.5, 0.55, "soft shadow");
        foreach (var n in new[] { "Bush_Lavender", "Bush_Cloudberry", "Bush_Feathergrass" }) One(k.props[n], "Trees/" + n, 0.5, 0, "sways");
        One(Bush(1), "Trees/Bush_Leaf", 0.5, 0, "bush secret cover");

        foreach (var n in new[] { "Rock_Sky_L", "Rock_Sky_M", "Crystal_Shard", "Column_Broken" }) One(k.props[n], "Props/" + n, 0.5, 0, "");
        One(RockCracked(), "Props/Rock_Cracked", 0.5, 0, "crack secret cover");
        One(RockRubble(), "Props/Rock_Rubble", 0.5, 0, "opened crack");
        One(Sparkle(), "Props/Sparkle", 0.5, 0.5, "secret hint");
        One(k.props["Portal_Frame"], "Props/Portal_Frame", 0.5, 0, "");
        W(PortalSwirl(), "Props/Portal_Swirl", 6, 24, 30, 0.5, 0.5, "loop 10 fps");
        One(k.props["Signpost"], "Props/Signpost", 0.5, 0, "");
        One(Chest(false), "Props/Chest_Closed", 0.5, 0, "");
        One(Chest(true), "Props/Chest_Open", 0.5, 0, "");
        One(k.deckH, "Props/Bridge_Deck_H", 0, 0, "wooden boardwalk; tile every 16 px");
        One(k.rail, "Props/Bridge_Rail_H", 0, 0, "tile every 16 px");
        One(k.deckV, "Props/Bridge_Deck_V", 0.5, 0, "wooden boardwalk; tile every 16 px, centred");
        var px = new Img(1, 1); px.Set(0, 0, Wht); One(px, "Props/Px_White", 0.5, 0.5, "particles");
        var fps = new Dictionary<string, int> { { "Butterfly", 8 }, { "Swallow", 3 }, { "Wind_Wisp", 6 }, { "Cloud_Drift", 2 }, { "Water_Glint", 5 } };
        foreach (var a in k.anim)
            W(a.Value.sheet, "Props/" + a.Key, a.Value.frames, a.Value.fw, a.Value.sheet.h, 0.5, Ground(a.Key) ? 0.5 : 0, "loop " + fps[a.Key] + " fps");

        foreach (var n in new[] { "Wind_Shrine", "Windmill", "Cloud_Pillars", "Sky_Bell", "Star_Dial" }) One(k.props[n], "Landmarks/" + n, 0.5, 0, "");

        File.WriteAllText(ResDir + "Sky_ArtKit_Manifest.txt", string.Join("\n", rows) + "\n");
        UnityEditor.AssetDatabase.Refresh(UnityEditor.ImportAssetOptions.ForceSynchronousImport);
        var src = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(Twin);
        if (src == null) throw new Exception("twin importer missing");
        var s = new UnityEditor.TextureImporterSettings();
        src.ReadTextureSettings(s);
        var plat = src.GetDefaultPlatformTextureSettings();
        foreach (var asset in assets)
        {
            var dst = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(asset);
            if (dst == null) throw new Exception("importer missing " + asset);
            dst.SetTextureSettings(s);
            dst.SetPlatformTextureSettings(plat);
            dst.SaveAndReimport();
        }
        UnityEditor.AssetDatabase.ImportAsset("Assets/Resources/World/OutdoorMaps/Sky_ArtKit_Manifest.txt", UnityEditor.ImportAssetOptions.ForceUpdate);
        return "kit " + (rows.Count - 1) + " files";
    }

    // ---------- minimal GIF89a writer (global palette ≤ 256, LZW) ----------
    static class Gif
    {
        public static void Write(string path, List<Img> frames, int scale, int delayCs)
        {
            var pal = new List<Color32>();
            var index = new Dictionary<int, int>();
            int shift = 0;
            while (true)
            {
                pal.Clear(); index.Clear();
                bool ok = true;
                foreach (var f in frames)
                {
                    foreach (var c in f.p)
                    {
                        int key = Key(c, shift);
                        if (index.ContainsKey(key)) continue;
                        if (pal.Count == 256) { ok = false; break; }
                        index[key] = pal.Count;
                        pal.Add(c);
                    }
                    if (!ok) break;
                }
                if (ok) break;
                shift++;
            }
            int w = frames[0].w * scale, h = frames[0].h * scale;
            using (var s = new FileStream(path, FileMode.Create))
            using (var o = new BinaryWriter(s))
            {
                o.Write(new[] { (byte)'G', (byte)'I', (byte)'F', (byte)'8', (byte)'9', (byte)'a' });
                o.Write((ushort)w); o.Write((ushort)h);
                o.Write((byte)0xF7); o.Write((byte)0); o.Write((byte)0);
                for (int i = 0; i < 256; i++) { var c = i < pal.Count ? pal[i] : Clear; o.Write(c.r); o.Write(c.g); o.Write(c.b); }
                o.Write(new byte[] { 0x21, 0xFF, 0x0B }); o.Write(System.Text.Encoding.ASCII.GetBytes("NETSCAPE2.0")); o.Write(new byte[] { 3, 1, 0, 0, 0 });
                foreach (var f in frames)
                {
                    o.Write(new byte[] { 0x21, 0xF9, 4, 0 }); o.Write((ushort)delayCs); o.Write(new byte[] { 0, 0 });
                    o.Write((byte)0x2C); o.Write((ushort)0); o.Write((ushort)0); o.Write((ushort)w); o.Write((ushort)h); o.Write((byte)0);
                    var idx = new byte[w * h];
                    for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) idx[y * w + x] = (byte)index[Key(f.p[(y / scale) * f.w + x / scale], shift)];
                    Lzw(o, idx);
                }
                o.Write((byte)0x3B);
            }
        }

        static int Key(Color32 c, int shift) => ((c.r >> shift) << 16) | ((c.g >> shift) << 8) | (c.b >> shift);

        static void Lzw(BinaryWriter o, byte[] data)
        {
            const int minCode = 8;
            o.Write((byte)minCode);
            var block = new List<byte>();
            int bitBuf = 0, bitCount = 0;
            void Emit(int code, int size)
            {
                bitBuf |= code << bitCount; bitCount += size;
                while (bitCount >= 8) { block.Add((byte)(bitBuf & 0xFF)); bitBuf >>= 8; bitCount -= 8; }
            }
            int clear = 1 << minCode, eoi = clear + 1;
            var dict = new Dictionary<int, int>();
            int next = eoi + 1, size2 = minCode + 1;
            Emit(clear, size2);
            int prefix = data[0];
            for (int i = 1; i < data.Length; i++)
            {
                int k = data[i], key = (prefix << 8) | k;
                if (dict.TryGetValue(key, out int code)) { prefix = code; continue; }
                Emit(prefix, size2);
                if (next < 4096) { dict[key] = next++; if (next > (1 << size2) && size2 < 12) size2++; }
                else { Emit(clear, size2); dict.Clear(); next = eoi + 1; size2 = minCode + 1; }
                prefix = k;
            }
            Emit(prefix, size2);
            Emit(eoi, size2);
            if (bitCount > 0) block.Add((byte)(bitBuf & 0xFF));
            for (int i = 0; i < block.Count; i += 255)
            {
                int n = Math.Min(255, block.Count - i);
                o.Write((byte)n);
                for (int j = 0; j < n; j++) o.Write(block[i + j]);
            }
            o.Write((byte)0);
        }
    }
}
