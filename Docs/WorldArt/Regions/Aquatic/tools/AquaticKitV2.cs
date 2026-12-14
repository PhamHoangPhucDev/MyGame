using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

// Aquatic Field v2 art kit, drawn from scratch in the style approved for Tropical v2 (no recolour of other maps).
// unity command script run --file Docs/WorldArt/Regions/Aquatic/tools/AquaticKitV2.cs --entry AquaticKitV2.Candidate --args '[700,140,520,1660]'
// Style lock: clean flat ground with a few deliberate details, no per-pixel noise; props carry a 1 px dark coloured
// outline and 3-4 flat tones lit from the top-left. Turquoise shallows with a foam lip on the beach side, deep blue sea.
// Life: butterflies, hermit crabs, gulls, leaping fish, water glints.
public static class AquaticKitV2
{
    const string Root = "D:/My Doc You/Game01/My project/";
    static readonly Color32 Clear = new Color32(0, 0, 0, 0);
    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);

    // ---------- palette ----------
    // G* salt meadow, D* meadow shade, F* grove floor, L* sandy trail, S* white beach, I* wet tidal sand, Q* shallows, B* deep sea.
    static readonly Color32 Gd = C(52, 112, 74), Gm = C(86, 152, 88), Gl = C(120, 180, 98), Gh = C(172, 210, 122);
    static readonly Color32 Dd = C(46, 100, 70), Dm = C(74, 136, 82), Dl = C(96, 158, 92);
    static readonly Color32 Fd = C(38, 86, 62), Fm = C(58, 114, 72), Fl = C(80, 138, 82);
    static readonly Color32 Ld = C(198, 172, 122), Lm = C(228, 208, 160), Ll = C(238, 222, 182), Lh = C(248, 236, 206);
    static readonly Color32 Sd = C(212, 188, 136), Sm = C(240, 224, 176), Sl = C(250, 238, 200), Sh = C(255, 250, 226);
    static readonly Color32 Id = C(170, 146, 102), Im = C(198, 174, 126), Il = C(214, 194, 148), Ih = C(232, 216, 176);
    static readonly Color32 Qd = C(36, 160, 178), Qm = C(70, 198, 204), Ql = C(126, 224, 222), Qh = C(208, 248, 242);
    static readonly Color32 Bd = C(18, 60, 118), Bm = C(30, 90, 154), Bl = C(52, 124, 184), Bh = C(122, 186, 226);
    static readonly Color32 OGreen = C(20, 44, 38), OWood = C(50, 32, 24), ORock = C(30, 38, 52), OSea = C(16, 44, 80), OCoral = C(96, 26, 44);
    static readonly Color32 Td = C(92, 62, 44), Tm = C(128, 90, 60), Tl = C(162, 120, 80), Th = C(196, 156, 108);
    static readonly Color32 Wd = C(126, 114, 100), Wm = C(166, 154, 136), Wl = C(200, 190, 170), Wh = C(228, 220, 202);
    static readonly Color32 Pd = C(26, 72, 64), Pm = C(40, 100, 80), Pl = C(64, 130, 94), Ph = C(106, 166, 112);
    static readonly Color32 Kd = C(56, 104, 54), Km = C(88, 140, 64), Kl = C(130, 172, 76), Kh = C(178, 206, 106);
    static readonly Color32 Md = C(30, 86, 56), Mm = C(48, 118, 66), Ml = C(78, 148, 78), Mh = C(122, 180, 96);
    static readonly Color32 Rd = C(70, 80, 98), Rm = C(100, 112, 128), Rl = C(136, 148, 160), Rh = C(178, 188, 196);
    static readonly Color32 CoD = C(190, 64, 90), CoM = C(236, 108, 118), CoL = C(255, 160, 148), CoH = C(255, 210, 190);
    static readonly Color32 PuD = C(110, 64, 150), PuM = C(156, 102, 196), PuL = C(196, 150, 226);
    static readonly Color32 Red = C(222, 64, 62), RedD = C(150, 34, 40), Yel = C(252, 214, 104), YelD = C(206, 160, 60), Wht = C(252, 252, 246);
    static readonly Color32 Org = C(240, 146, 72), OrgD = C(190, 96, 50), Pink = C(246, 150, 186), Lav = C(186, 160, 236);
    static readonly Color32 Shade = C(10, 34, 44, 92);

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
                : kind == "ice" ? Im : kind == "shallow" ? Qm : Bm;
            for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) img.Set(ox + x, y, b);
            int vv = v;
            int Rx(int k, int lo, int hi) => lo + (int)(H(vv, k, kind.Length * 7 + 5) * (hi - lo));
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
                    if (v % 2 == 1) { int x = ox + Rx(1, 1, 13), y = Rx(9, 2, 14); img.Set(x, y, Ll); img.Set(x + 1, y, Lh); img.Set(x, y + 1, Ld); }
                    break;
                case "sand":
                    // white beach: a lit grain pair or one tiny pink shell
                    if (v == 1) { int x = ox + Rx(1, 2, 13), y = Rx(2, 3, 13); img.Set(x, y, Sh); img.Set(x + 1, y + 1, Sd); }
                    if (v == 3) { int x = ox + Rx(3, 2, 13), y = Rx(4, 3, 13); img.Set(x, y, Pink); img.Set(x + 1, y, Sh); }
                    break;
                case "ice":
                    // wet tidal sand: one soft ripple, light crest over a darker trough; a crab hole on another variant
                    if (v == 1) { int x = ox + Rx(1, 1, 9), y = Rx(9, 4, 13); for (int t = 0; t < 6; t++) { int up = t > 1 && t < 4 ? 1 : 0; img.Set(x + t, y - up, Il); img.Set(x + t, y + 1 - up, Id); } }
                    if (v == 3) { int x = ox + Rx(2, 2, 14), y = Rx(3, 2, 14); img.Set(x, y, Id); img.Set(x + 1, y, Ih); }
                    break;
                case "shallow":
                    // lagoon: a short light caustic line, or one sparkle
                    if (v == 1) { int x = ox + Rx(1, 2, 10), y = Rx(2, 4, 12); img.Set(x, y, Ql); img.Set(x + 1, y - 1, Ql); img.Set(x + 2, y - 1, Ql); img.Set(x + 3, y, Ql); }
                    if (v == 3) img.Set(ox + Rx(3, 2, 14), Rx(4, 2, 14), Qh);
                    break;
                default:
                    // deep sea: a slow swell line, or one glint
                    if (v == 1) { int x = ox + Rx(1, 1, 10), y = Rx(2, 4, 12); for (int t = 0; t < 5; t++) img.Set(x + t, y - (t > 0 && t < 4 ? 1 : 0), Bl); }
                    if (v == 3) img.Set(ox + Rx(3, 2, 14), Rx(4, 2, 14), Bh);
                    break;
            }
        }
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
    // Sea pine: a leaning trunk under a flat umbrella crown of needle clouds, wind-shaped by the sea.
    static void SeaPine(int seed, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        int lean = seed % 2 == 0 ? 1 : -1, topX = 40 + lean * 7, topY = 26;
        for (int y = 71; y >= topY; y--)
        {
            double t = (71 - y) / (double)(71 - topY);
            int cx = 40 + (int)Math.Round(lean * 7 * Math.Pow(t, 1.4));
            for (int dx = -2; dx <= 2; dx++) trunk.Set(cx + dx, y, dx == -2 ? Tl : dx == 2 ? Td : (y % 5 == 0 ? Td : Tm));
        }
        Line(trunk, topX, 34, topX - lean * 12, 26, Tm); Line(trunk, topX, 32, topX + lean * 10, 24, Tm);
        for (int dx = -5; dx <= 5; dx++) trunk.Set(40 + dx, 71, Math.Abs(dx) > 3 ? Td : Tm);
        Outline(trunk, OWood);
        // three flat needle clouds, wide and low; light along the top, dark along the underside
        var pads = new[] { (topX - lean * 13.0, 24.0, 15.0, 6.5), (topX + lean * 10.0, 21.0, 14.0, 6.0), (topX + 0.0, 15.0, 13.0, 6.0), (topX - lean * 2.0, 25.0, 12.0, 5.0) };
        foreach (var (x, y, rx, ry) in pads)
            Oval(canopy, x, y, rx, ry, (dx, dy, q) =>
            {
                if (dy > 0.45) return Pd;
                if (dy < -0.55) return dx < 0.2 ? Ph : Pl;
                return dx * 0.5 + dy < -0.2 ? Pl : Pm;
            });
        // needle tufts along the rim
        var rim = new List<(int, int)>();
        for (int y = 1; y < 71; y++) for (int x = 1; x < 79; x++) if (canopy.On(x, y) && !canopy.On(x, y + 1) && H(x, y, seed + 4) < 0.35) rim.Add((x, y));
        foreach (var (x, y) in rim) canopy.Set(x, y + 1, Pd);
        for (int k = 0; k < 5; k++) { int x = topX - 14 + (int)(H(k, seed, 7) * 28), y = 12 + (int)(H(k, seed, 8) * 12); if (canopy.On(x, y)) canopy.Set(x, y, Ph); }
        Outline(canopy, OGreen);
    }

    // Pandanus: a slim trunk on stilt roots, a crown of long strap leaves and an orange fruit.
    static void Pandanus(int seed, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        int lean = seed % 2 == 0 ? 1 : -1, crownX = 40, crownY = 28;
        for (int y = 62; y >= crownY; y--)
        {
            double t = (62 - y) / (double)(62 - crownY);
            int cx = 40 + (int)Math.Round(Math.Sin(t * 1.4) * 4 * lean);
            for (int dx = -1; dx <= 1; dx++) trunk.Set(cx + dx, y, dx == -1 ? Tl : dx == 1 ? Td : (y % 4 == 0 ? Td : Tm));
            crownX = cx;
        }
        // stilt roots fanning into the sand
        foreach (var (x1, y1) in new[] { (31.0, 71.0), (36.0, 71.0), (44.0, 71.0), (49.0, 71.0), (40.0, 71.0) })
        { Line(trunk, 40, 58, x1, y1, Tm); Line(trunk, 40 + (x1 < 40 ? -1 : 1) * 0.5, 59, x1 + (x1 < 40 ? 1 : -1), y1, Td); }
        Outline(trunk, OWood);
        var order = new List<double>();
        for (int f = 0; f < 15; f++) order.Add(f / 15.0 * Math.PI * 2 + H(f, seed, 3) * 0.3);
        order.Sort((p, q) => Math.Sin(p).CompareTo(Math.Sin(q)));
        foreach (double a in order)
        {
            double len = 14 + H((int)(a * 100), seed, 4) * 6, dirx = Math.Cos(a), diry = Math.Sin(a) * 0.5 - 0.35;
            double px = crownX, py = crownY;
            for (int s = 1; s <= len; s++)
            {
                double x = crownX + dirx * s, y = crownY + diry * s + s * s * 0.045;
                Line(canopy, px, py, x, y, s < len * 0.5 ? Km : Kl);
                Line(canopy, px, py + 1, x, y + 1, Kd);
                if (s > 3 && s % 3 == 0) canopy.Set((int)x, (int)y - 1, Kh);
                px = x; py = y;
            }
        }
        Oval(canopy, crownX + 2 * lean, crownY + 4, 3.5, 4, (dx, dy, q) => Ball(dx, dy, OrgD, Org, Yel, C(255, 236, 160)));
        for (int k = 0; k < 4; k++) canopy.Set(crownX + 2 * lean - 2 + k, crownY + 2 + (k % 2) * 3, OrgD);
        Outline(canopy, OGreen);
    }

    // Mangrove: arching roots stepping out of the water, a short trunk and a dense bright crown.
    static void Mangrove(int seed, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        for (int y = 40; y < 60; y++) for (int dx = -2; dx <= 2; dx++) trunk.Set(40 + dx, y, dx <= -1 ? Tl : dx == 2 ? Td : Tm);
        for (int r = 0; r < 6; r++)
        {
            double fx = -18 + r * 7.2 + H(r, seed, 2) * 2;
            for (int s = 0; s <= 20; s++)
            {
                double t = s / 20.0;
                double x = 40 + fx * t, y = 54 + (71 - 54) * t - Math.Sin(t * Math.PI) * 6;
                trunk.Set((int)Math.Round(x), (int)Math.Round(y), t < 0.5 ? Tm : Td);
                trunk.Set((int)Math.Round(x), (int)Math.Round(y) - 1, Tl);
            }
        }
        Outline(trunk, OWood);
        var lobes = new List<(double x, double y, double r)>();
        for (int k = 0; k < 12; k++)
        {
            double a = H(k, seed, 9) * Math.PI * 2, r = 0.25 + 0.75 * Math.Sqrt(H(k, seed, 10));
            lobes.Add((40 + Math.Cos(a) * r * 19, 28 + Math.Sin(a) * r * 11, 7 + H(k, seed, 11) * 3));
        }
        lobes.Sort((a, b) => a.y.CompareTo(b.y));
        foreach (var (lx, ly, lr) in lobes) Oval(canopy, lx, ly, lr, lr * 0.8, (dx, dy, q) => q > 0.78 && dy > 0.15 ? Md : Ball(dx, dy, Md, Mm, Ml, Mh));
        var notch = new List<int>();
        for (int y = 0; y < 72; y++)
        for (int x = 0; x < 80; x++)
            if (canopy.On(x, y) && (!canopy.On(x, y - 1) || !canopy.On(x - 1, y) || !canopy.On(x + 1, y)) && H(x, y, seed + 5) < 0.3) notch.Add(y * 80 + x);
        foreach (int i in notch) canopy.p[i] = Clear;
        for (int k = 0; k < 4; k++) { int x = 30 + (int)(H(k, seed, 21) * 20), y = 24 + (int)(H(k, seed, 22) * 10); if (canopy.On(x, y)) { canopy.Set(x, y, Wht); canopy.Set(x + 1, y, Yel); } }
        Outline(canopy, OGreen);
    }

    static Img TreeShadow()
    {
        var img = new Img(52, 18);
        Oval(img, 26, 9, 24, 8, (dx, dy, q) => Shade);
        return img;
    }

    // ---------- bushes (36×26, pivot 0.5,0) ----------
    // 0 sea grape (round leaves, purple grape clusters), 1 hibiscus (red flowers), 2 dune grass
    static Img Bush(int kind)
    {
        var img = new Img(36, 26);
        Color32 o = OGreen;
        if (kind == 0)
        {
            (double x, double y, double r)[] lobes = { (11, 16, 6), (24, 15, 6), (18, 11, 6), (17, 19, 7), (8, 20, 5), (28, 20, 5), (21, 17, 5) };
            foreach (var (x, y, r) in lobes) Oval(img, x, y, r, r * 0.85, (dx, dy, q) => q > 0.7 && dy > 0.2 ? Md : Ball(dx, dy, Md, Mm, Ml, Mh));
            foreach (var (x, y) in new[] { (12, 17), (23, 18), (17, 13) }) { img.Set(x, y, PuM); img.Set(x + 1, y, PuL); img.Set(x, y + 1, PuD); img.Set(x + 1, y + 1, PuM); img.Set(x, y + 2, PuD); }
            foreach (var (x, y) in new[] { (9, 13), (20, 9), (27, 14) }) img.Set(x, y, Mh);
        }
        else if (kind == 1)
        {
            (double x, double y, double r)[] lobes = { (11, 16, 7), (24, 15, 7), (18, 11, 7), (17, 19, 8), (8, 20, 5), (28, 20, 5) };
            foreach (var (x, y, r) in lobes) Oval(img, x, y, r, r * 0.8, (dx, dy, q) => q > 0.75 && dy > 0.2 ? Fd : Ball(dx, dy, Fd, Fm, Fl, Gl));
            foreach (var (x, y) in new[] { (10, 14), (22, 12), (16, 18), (27, 17), (7, 19), (19, 9) })
            {
                img.Set(x, y, Red); img.Set(x + 1, y, Red); img.Set(x - 1, y, RedD); img.Set(x, y - 1, Red); img.Set(x, y + 1, RedD); img.Set(x, y, Yel);
            }
        }
        else
        {
            for (int i = 0; i < 11; i++)
            {
                double a = Math.PI * (0.12 + i * 0.076), len = 12 + H(i, 5, 6) * 8;
                double dx = -Math.Cos(a), dy = Math.Sin(a);
                for (int s = 0; s <= len; s++)
                {
                    double x = 18 + dx * s + (s > len * 0.6 ? s * 0.08 : 0), y = 24 - dy * s;
                    img.Set((int)x, (int)y, s > len - 3 ? Gh : i % 2 == 0 ? Gl : Gm);
                }
                if (i % 3 == 1) { img.Set((int)(18 + dx * len), (int)(24 - dy * len) - 1, Wh); img.Set((int)(18 + dx * len), (int)(24 - dy * len) - 2, Wl); }
            }
            Oval(img, 18, 24, 8, 2, (dx, dy, q) => dy < 0 ? Sl : Sd);
        }
        Outline(img, o);
        return img;
    }

    /// <summary>A little white sand heaped round the foot of a prop.</summary>
    static void SandFoot(Img img, int x, int y, int w)
    {
        for (int t = 0; t < w; t++) { int up = t > 0 && t < w - 1 ? 1 : 0; img.Set(x + t, y - up, Sl); img.Set(x + t, y, Sm); }
        img.Set(x + 1, y - 1, Sh);
    }

    // Sea rock: rounded blue-grey stone with barnacles and a wet dark foot.
    static Img SeaRock(int size)
    {
        int w = size == 0 ? 32 : 24, h = size == 0 ? 22 : 17;
        var img = new Img(w, h);
        double cx = w / 2.0, cy = h - (size == 0 ? 9.5 : 7.5), rx = w / 2.0 - 2, ry = size == 0 ? 8.5 : 6.5;
        Oval(img, cx, cy, rx, ry, (dx, dy, q) =>
        {
            if (dy > 0.55) return Rd;
            if (dy < -0.35 && dx < 0.5) return dx < -0.2 && dy < -0.55 ? Rh : Rl;
            if (dx > 0.45) return Rd;
            return Rm;
        });
        for (int k = 0; k < (size == 0 ? 7 : 4); k++)
        {
            int x = (int)(cx - rx * 0.6 + H(k, size, 3) * rx * 1.2), y = (int)(cy + ry * 0.1 + H(k, size, 4) * ry * 0.5);
            img.Set(x, y, Wh); img.Set(x + 1, y, Wl);
        }
        Line(img, cx - rx * 0.4, cy - ry * 0.4, cx + 1, cy - ry * 0.4, Rh);
        img.Set((int)(cx + rx * 0.3), (int)(cy - ry * 0.2), Ml); img.Set((int)(cx + rx * 0.3) + 1, (int)(cy - ry * 0.2), Mm);
        Outline(img, ORock);
        return img;
    }

    static Img Driftwood()
    {
        var img = new Img(40, 14);
        for (int x = 4; x < 34; x++)
        {
            int y = 7 + (int)Math.Round(Math.Sin(x * 0.18) * 1.2);
            img.Set(x, y - 2, Wh); img.Set(x, y - 1, Wl); img.Set(x, y, Wm); img.Set(x, y + 1, Wm); img.Set(x, y + 2, Wd);
            if (x % 7 == 3) img.Set(x, y, Wd);
        }
        Line(img, 26, 5, 31, 1, Wm); Line(img, 27, 5, 32, 1, Wd); Line(img, 8, 9, 3, 12, Wm);
        Oval(img, 34, 7, 2.5, 3, (dx, dy, q) => q < 0.4 ? Wd : Wl);
        Outline(img, OWood);
        SandFoot(img, 2, 13, 36);
        return img;
    }

    // Coral spire: a branching pink coral stood on the dry headland, bleached tips.
    static Img CoralSpire()
    {
        var img = new Img(26, 30);
        void Branch(double x, double y, double ang, double len, int depth)
        {
            double x1 = x + Math.Cos(ang) * len, y1 = y - Math.Sin(ang) * len;
            for (int w = -1; w <= 1; w++) Line(img, x + w * 0.6, y, x1 + w * 0.4, y1, w < 0 ? CoL : w > 0 ? CoD : CoM);
            if (depth == 0) { img.Set((int)x1, (int)y1, CoH); return; }
            Branch(x1, y1, ang + 0.45, len * 0.7, depth - 1);
            Branch(x1, y1, ang - 0.4, len * 0.65, depth - 1);
        }
        Branch(13, 28, Math.PI / 2, 9, 2);
        Outline(img, OCoral);
        SandFoot(img, 5, 29, 16);
        return img;
    }

    // ---------- flat decor sheet: 16 frames of 16×16, pivot (0.5, 0), baked into the ground ----------
    // 0-2 flower patches (white, yellow, pink), 3 clover, 4 pebbles, 5 shells, 6 starfish, 7 seaweed, 8 twig,
    // 9 ripple, 10 sand dollar, 11 coral tuft, 12 little blue flower, 13 grass blades, 14 morning glory, 15 worn spot
    static Img Flats()
    {
        var img = new Img(256, 16);
        void P(int f, int x, int y, Color32 c) => img.Set(f * 16 + x, y, c);
        void Flower(int f, int x, int y, Color32 petal, Color32 core) { P(f, x, y, core); P(f, x - 1, y, petal); P(f, x + 1, y, petal); P(f, x, y - 1, petal); P(f, x, y + 1, Gd); }
        Flower(0, 5, 10, Wht, Yel); Flower(0, 10, 12, Wht, Yel); Flower(0, 8, 7, Wht, Yel);
        Flower(1, 5, 11, Yel, Org); Flower(1, 11, 9, Yel, Org); Flower(1, 8, 13, Yel, Org);
        Flower(2, 6, 9, Pink, Wht); Flower(2, 10, 12, Pink, Wht); Flower(2, 4, 13, Pink, Wht);
        foreach (var (x, y) in new[] { (6, 11), (9, 10), (8, 12) }) { P(3, x, y, Gl); P(3, x + 1, y, Gh); P(3, x, y + 1, Gd); }
        foreach (var (x, y) in new[] { (5, 12), (9, 11), (11, 13) }) { P(4, x, y, Lh); P(4, x + 1, y, Ll); P(4, x, y + 1, Ld); P(4, x + 1, y + 1, Ld); }
        P(5, 5, 11, Wht); P(5, 6, 11, Pink); P(5, 5, 12, CoL); P(5, 6, 12, Pink); P(5, 10, 13, Wh); P(5, 11, 13, Wl); P(5, 10, 14, Sd);
        foreach (var (x, y) in new[] { (8, 9), (8, 10), (8, 11), (6, 11), (7, 11), (9, 11), (10, 11), (7, 12), (6, 13), (9, 12), (10, 13) }) P(6, x, y, Org);
        P(6, 8, 11, Yel); P(6, 8, 9, Yel);
        foreach (var (x, y, c) in new[] { (6, 12, C(110, 96, 52)), (7, 12, C(132, 116, 60)), (8, 11, C(132, 116, 60)), (9, 12, C(96, 84, 46)), (10, 12, C(132, 116, 60)), (7, 13, C(96, 84, 46)), (8, 12, C(156, 140, 74)), (11, 13, C(110, 96, 52)), (9, 11, C(156, 140, 74)) }) P(7, x, y, c);
        for (int t = 0; t < 8; t++) P(8, 4 + t, 12 - t / 4, t % 3 == 0 ? Wd : Wm);
        for (int t = 0; t < 8; t++) { int up = t > 2 && t < 6 ? 1 : 0; P(9, 4 + t, 11 - up, Il); P(9, 4 + t, 12 - up, Id); }
        foreach (var (x, y) in new[] { (7, 11), (8, 11), (9, 11), (7, 12), (8, 12), (9, 12), (8, 10), (8, 13), (6, 12), (10, 12) }) P(10, x, y, Ih);
        P(10, 8, 12, Id); P(10, 8, 11, Wht);
        foreach (var (x, y, c) in new[] { (7, 12, CoM), (8, 11, CoM), (8, 10, CoL), (9, 12, CoD), (10, 11, CoM), (10, 10, CoH), (6, 11, CoM), (6, 10, CoL), (8, 12, CoD) }) P(11, x, y, c);
        P(11, 4, 12, PuM); P(11, 4, 11, PuL); P(11, 12, 13, Yel);
        Flower(12, 6, 11, Lav, Wht); Flower(12, 10, 10, Lav, Wht);
        foreach (int x in new[] { 5, 7, 9, 11 }) { P(13, x, 12, Gd); P(13, x, 11, Gl); P(13, x + (x % 4 == 1 ? 1 : 0), 10, Gh); }
        Line(img, 14 * 16 + 3, 12, 14 * 16 + 12, 11, Mm); Flower(14, 6, 11, Lav, Wht); Flower(14, 11, 10, Lav, Wht); P(14, 9, 12, Ml);
        foreach (var (x, y) in new[] { (5, 11), (6, 11), (7, 11), (8, 12), (9, 12), (10, 12), (6, 12), (7, 12) }) P(15, x, y, Ld);
        return img;
    }

    // Trodden ground under the camps: soft sandy earth patches (3 frames of 32×20).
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

    // Wet-sand ripples (3 frames of 32×12): parallel crests left by the tide.
    static Img Ripples()
    {
        var img = new Img(96, 12);
        for (int f = 0; f < 3; f++)
            for (int r = 0; r < 3; r++)
            {
                int y = 3 + r * 3, x0 = 3 + (int)(H(r, f, 3) * 6), len = 14 + (int)(H(r, f, 4) * 10);
                for (int t = 0; t < len; t++)
                {
                    int up = (int)Math.Round(Math.Sin((t + r * 3 + f) * 0.6));
                    img.Set(f * 32 + x0 + t, y + up, Il);
                    img.Set(f * 32 + x0 + t, y + up + 1, Id);
                }
            }
        return img;
    }

    // Coral reefs seen through the shallows (4 frames of 32×16): branching coral, a brain coral, sea fans and a starfish.
    static Img Coral()
    {
        var img = new Img(128, 16);
        void Branchy(int ox, int x, int y, Color32 d, Color32 m, Color32 l, int seed)
        {
            for (int b = -2; b <= 2; b++)
            {
                double ang = Math.PI / 2 + b * 0.38 + (H(b, seed, 3) - 0.5) * 0.2, len = 4 + H(b, seed, 4) * 3;
                double x1 = x + Math.Cos(ang) * len, y1 = y - Math.Sin(ang) * len * 0.8;
                Line(img, ox + x, y, ox + x1, y1, b < 0 ? l : m);
                img.Set(ox + (int)Math.Round(x1), (int)Math.Round(y1), l);
            }
            img.Set(ox + x - 1, y, d); img.Set(ox + x, y, d); img.Set(ox + x + 1, y, d);
        }
        for (int f = 0; f < 4; f++)
        {
            int ox = f * 32;
            if (f == 0) { Branchy(ox, 10, 13, CoD, CoM, CoL, 1); Branchy(ox, 20, 14, PuD, PuM, PuL, 2); }
            if (f == 1) { Oval(img, ox + 14, 11, 4.5, 3, (dx, dy, q) => (int)((dx + 2) * 3 + dy * 2) % 2 == 0 ? YelD : Ball(dx, dy, YelD, Yel, C(255, 236, 160), C(255, 246, 200))); Branchy(ox, 22, 14, CoD, CoM, CoL, 3); }
            if (f == 2) { Branchy(ox, 8, 14, PuD, PuM, PuL, 4); Branchy(ox, 16, 13, CoD, CoM, CoH, 5); Branchy(ox, 24, 14, CoD, CoM, CoL, 6); }
            if (f == 3)
            {
                Oval(img, ox + 12, 12, 5, 3, (dx, dy, q) => dy < 0 ? Rl : Rm);
                Branchy(ox, 21, 14, PuD, PuM, PuL, 7);
                foreach (var (x, y) in new[] { (11, 9), (10, 10), (12, 10), (11, 11), (9, 11), (13, 11) }) img.Set(ox + x, y, Org);
                img.Set(ox + 11, 10, Yel);
            }
            img.Set(ox + 6 + f * 4, 4, Qh); img.Set(ox + 26 - f * 2, 6, Qh);
        }
        return img;
    }

    // ---------- animated life (frames side by side) ----------
    static Img Butterfly()
    {
        var img = new Img(40, 10);
        int[] wing = { 3, 2, 1, 2 };
        for (int f = 0; f < 4; f++)
        {
            int ox = f * 10, w = wing[f], bob = f % 2;
            img.Set(ox + 5, 4 + bob, OWood); img.Set(ox + 5, 5 + bob, OWood);
            for (int t = 1; t <= w; t++)
            {
                img.Set(ox + 5 - t, 3 + bob, Lav); img.Set(ox + 5 + t, 3 + bob, Lav);
                img.Set(ox + 5 - t, 4 + bob, t == w ? PuD : Lav); img.Set(ox + 5 + t, 4 + bob, t == w ? PuD : Lav);
            }
            if (w > 1) { img.Set(ox + 4, 5 + bob, Wht); img.Set(ox + 6, 5 + bob, Wht); }
        }
        return img;
    }

    // Hermit crab: a spiral shell on legs, scuttling (4 frames of 14×10).
    static Img HermitCrab()
    {
        var img = new Img(56, 10);
        for (int f = 0; f < 4; f++)
        {
            int ox = f * 14 + (f < 2 ? f : 3 - f);
            Oval(img, ox + 7, 5, 4, 3.5, (dx, dy, q) => q < 0.25 ? CoD : Ball(dx, dy, OrgD, Org, Yel, C(255, 236, 170)));
            img.Set(ox + 6, 4, OrgD); img.Set(ox + 7, 3, OrgD);
            img.Set(ox + 3, 7, Red); img.Set(ox + 2, 7, Red); img.Set(ox + 2, 6, RedD);
            int leg = f % 2;
            img.Set(ox + 4, 9, RedD); img.Set(ox + 6 + leg, 9, RedD); img.Set(ox + 9 - leg, 9, RedD);
            img.Set(ox + 3, 6, OWood); img.Set(ox + 2, 5, Wht);
        }
        return img;
    }

    // Gull standing on the beach, head turning, one frame with wings up (4 frames of 16×12).
    static Img Seagull()
    {
        var img = new Img(64, 12);
        for (int f = 0; f < 4; f++)
        {
            int ox = f * 16;
            Oval(img, ox + 8, 7, 4, 2.6, (dx, dy, q) => dy < 0 ? Wht : C(222, 228, 232));
            for (int x = ox + 7; x < ox + 12; x++) img.Set(x, 6, C(150, 160, 172));
            img.Set(ox + 12, 7, C(60, 66, 76)); img.Set(ox + 13, 7, C(60, 66, 76));
            int hx = f == 1 ? ox + 3 : ox + 4;
            img.Set(hx, 4, Wht); img.Set(hx + 1, 4, Wht); img.Set(hx, 5, Wht); img.Set(hx + 1, 5, Wht);
            img.Set(f == 1 ? hx - 1 : hx - 1, 5, Yel); img.Set(hx, 4, OWood);
            img.Set(ox + 7, 10, Org); img.Set(ox + 9, 10, Org); img.Set(ox + 7, 9, Org); img.Set(ox + 9, 9, Org);
            if (f == 3) { Line(img, ox + 8, 6, ox + 4, 1, C(150, 160, 172)); Line(img, ox + 9, 6, ox + 13, 1, C(150, 160, 172)); img.Set(ox + 4, 1, OWood); img.Set(ox + 13, 1, OWood); }
        }
        return img;
    }

    // A fish leaping out of the deep sea and diving back with a splash ring (6 frames of 18×14).
    static Img FishJump()
    {
        var img = new Img(108, 14);
        for (int f = 0; f < 6; f++)
        {
            int ox = f * 18;
            if (f == 0 || f == 5) { Oval(img, ox + 9, 11, 6, 2, (dx, dy, q) => q > 0.55 ? Bh : Clear); continue; }
            int y = f == 1 ? 8 : f == 2 ? 4 : f == 3 ? 4 : 8, x = ox + 4 + f * 2;
            Oval(img, x, y, 3.5, 1.6, (dx, dy, q) => dy < 0 ? Bh : C(220, 236, 244));
            img.Set(x - 4, y - 1, Bl); img.Set(x - 4, y + 1, Bl); img.Set(x + 2, y - 1, Bd);
            Oval(img, ox + 9, 11, 6, 2, (dx, dy, q) => q > 0.6 && f < 3 ? Bh : Clear);
            if (f == 4) { img.Set(x - 2, y + 3, Wht); img.Set(x + 1, y + 3, Wht); }
        }
        return img;
    }

    // Sun glint on the water (4 frames of 12×5).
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
    // Shipwreck: a two-masted hull beached on its side, broken ribs, a torn sail and spilled crates.
    static Img Shipwreck()
    {
        var img = new Img(140, 80);
        // hull: a long curved belly tilted onto the sand
        for (int x = 10; x < 128; x++)
        {
            double t = (x - 10) / 118.0;
            int top = 44 - (int)(Math.Sin(t * Math.PI) * 6) + (int)(t * 6), bot = 70 - (int)(Math.Pow(Math.Abs(t - 0.45) * 2, 2) * 14);
            for (int y = top; y <= bot; y++)
            {
                Color32 c = y == top ? Th : (y - top) % 6 == 5 ? Td : y > bot - 3 ? Td : Tm;
                if (x > 84 && x < 104 && y > top + 6 && y < bot - 4) c = (x + y) % 4 == 0 ? Td : C(40, 26, 20); // the broken side
                img.Set(x, y, c);
            }
        }
        foreach (int x in new[] { 88, 94, 100 }) for (int y = 48; y < 64; y++) img.Set(x, y, Tl);
        // bow and stern
        for (int t = 0; t < 10; t++) { img.Set(10 - t / 2, 44 - t, Tm); img.Set(11 - t / 2, 44 - t, Td); }
        for (int y = 32; y < 46; y++) for (int x = 118; x < 130; x++) img.Set(x, y, y == 32 ? Th : x == 118 ? Tl : Tm);
        // masts, one snapped, a torn sail
        for (int y = 6; y < 46; y++) { img.Set(52 + (46 - y) / 8, y, Tl); img.Set(53 + (46 - y) / 8, y, Td); }
        for (int y = 26; y < 44; y++) { img.Set(82, y, Tl); img.Set(83, y, Td); }
        for (int y = 10; y < 30; y++) for (int x = 56; x < 74 - (y - 10) / 3; x++) if (!(x > 64 && y > 22 && (x + y) % 3 == 0)) img.Set(x + (y - 10) / 8, y, y < 12 ? Wh : (x + y) % 9 == 0 ? Wm : Wl);
        Line(img, 52, 8, 76, 10, Td);
        Outline(img, OWood);
        // crates, a barrel and a coil of rope in the sand
        foreach (var (x, y) in new[] { (26, 64), (36, 68) }) { for (int yy = y; yy < y + 9; yy++) for (int xx = x; xx < x + 9; xx++) img.Set(xx, yy, yy == y ? Th : xx == x || yy == y + 8 ? Td : Tl); Line(img, x, y, x + 8, y + 8, Td); }
        Oval(img, 116, 70, 5, 6, (dx, dy, q) => Math.Abs(dy) > 0.5 && Math.Abs(dy) < 0.7 ? YelD : Ball(dx, dy, Td, Tm, Tl, Th));
        Oval(img, 60, 74, 6, 2.5, (dx, dy, q) => q > 0.4 ? Wl : Clear);
        Outline(img, OWood);
        for (int x = 4; x < 136; x++) if (H(x, 1, 5) < 0.7) { img.Set(x, 78, Sl); img.Set(x, 79, Sm); }
        foreach (var (x, y) in new[] { (30, 50), (110, 52), (70, 66) }) { img.Set(x, y, Ml); img.Set(x + 1, y, Mm); }
        return img;
    }

    // Lighthouse: a white and red striped stone tower with a glowing lantern room on a rock base.
    static Img Lighthouse()
    {
        var img = new Img(64, 120);
        for (int y = 26; y < 104; y++)
        {
            double t = (y - 26) / 78.0;
            int half = (int)(9 + t * 7);
            for (int dx = -half; dx <= half; dx++)
            {
                double s = dx / (double)half;
                bool stripe = ((y - 26) / 13) % 2 == 1;
                Color32 lit = stripe ? C(232, 88, 80) : Wht, mid = stripe ? Red : C(226, 230, 232), dark = stripe ? RedD : C(170, 178, 188);
                img.Set(32 + dx, y, s < -0.4 ? lit : s < 0.45 ? mid : dark);
            }
        }
        foreach (int y in new[] { 46, 72 }) for (int dx = -3; dx <= 3; dx++) for (int yy = y; yy < y + 6; yy++) img.Set(32 + dx, yy, Math.Abs(dx) == 3 ? C(40, 46, 60) : C(90, 150, 200));
        for (int dx = -2; dx <= 2; dx++) for (int y = 92; y < 104; y++) img.Set(32 + dx, y, y == 92 ? Th : Td);
        // gallery, lantern room, roof
        for (int x = 18; x < 47; x++) { img.Set(x, 24, C(40, 46, 60)); img.Set(x, 25, C(70, 78, 92)); }
        for (int x = 19; x < 46; x += 3) for (int y = 19; y < 24; y++) img.Set(x, y, C(40, 46, 60));
        for (int y = 10; y < 24; y++) for (int x = 24; x < 41; x++) img.Set(x, y, x == 24 || x == 40 ? C(40, 46, 60) : y < 14 ? C(255, 246, 180) : Yel);
        Oval(img, 32, 16, 4, 4, (dx, dy, q) => q < 0.4 ? Wht : C(255, 236, 140));
        for (int y = 2; y < 10; y++) { int half = 1 + (y - 2) * 9 / 8; for (int dx = -half; dx <= half; dx++) img.Set(32 + dx, y, dx < 0 ? C(230, 90, 82) : RedD); }
        img.Set(32, 1, C(40, 46, 60)); img.Set(32, 0, C(40, 46, 60));
        Outline(img, ORock);
        // rock base with surf
        Oval(img, 32, 108, 28, 9, (dx, dy, q) => dy < -0.3 ? Rl : Ball(dx, dy, Rd, Rm, Rl, Rh));
        Outline(img, ORock);
        for (int x = 4; x < 60; x++) if (H(x, 2, 7) < 0.7) img.Set(x, 116, Wht);
        // the beam: a soft yellow wedge
        for (int t = 0; t < 14; t++) for (int dy = -t / 4; dy <= t / 4; dy++) img.Set(41 + t, 16 + dy, C(255, 240, 160, 110));
        return img;
    }

    // Tide shrine: a round stone basin with a shell-crowned arch and a blue pearl glowing in it.
    static Img TideShrine()
    {
        var img = new Img(80, 72);
        Oval(img, 40, 62, 34, 8, (dx, dy, q) => q > 0.75 ? Rd : dy < 0 ? Rl : Rm);
        Oval(img, 40, 60, 26, 5, (dx, dy, q) => q > 0.7 ? Rd : dy < 0 ? Ql : Qm);
        foreach (int cx in new[] { 18, 62 }) for (int y = 18; y < 60; y++) for (int dx = -4; dx <= 4; dx++) img.Set(cx + dx, y, dx < -2 ? Rl : dx > 2 ? Rd : y % 8 == 0 ? Rd : Rm);
        for (int x = 14; x < 67; x++) { int y = 18 - (int)(Math.Sin((x - 14) / 52.0 * Math.PI) * 10); for (int t = 0; t < 6; t++) img.Set(x, y + t, t == 0 ? Rh : t == 5 ? Rd : Rm); }
        // the shell crown on the arch
        for (int k = -4; k <= 4; k++) Line(img, 40, 12, 40 + k * 2.2, 2 + Math.Abs(k) * 0.6, k % 2 == 0 ? CoL : CoM);
        Oval(img, 40, 12, 4, 2.5, (dx, dy, q) => CoD);
        Oval(img, 40, 44, 6, 6, (dx, dy, q) => q < 0.3 ? Wht : q < 0.6 ? Qh : Ql);
        for (int y = 50; y < 60; y++) img.Set(40, y, Rd);
        Outline(img, ORock);
        foreach (var (x, y) in new[] { (16, 30), (64, 40), (20, 50), (60, 24) }) { img.Set(x, y, Ml); img.Set(x + 1, y, Mm); img.Set(x, y + 1, Md); }
        for (int x = 4; x < 76; x++) if (H(x, 1, 6) < 0.6) { img.Set(x, 70, Sl); img.Set(x, 71, Sm); }
        return img;
    }

    // Whale bones: a great bleached rib cage and skull half sunk in the beach.
    static Img WhaleBones()
    {
        var img = new Img(120, 60);
        Color32 b = C(236, 230, 214), bd = C(176, 168, 150);
        Func<double, double, double, Color32> bone = (dx, dy, q) => dy < -0.3 ? Wht : dy > 0.4 ? bd : b;
        // the spine, a row of knobbly vertebrae along the sand
        for (int x = 18; x < 98; x += 3) Oval(img, x, 50 - Math.Sin((x - 18) / 80.0 * Math.PI) * 3, 2.2, 2, bone);
        // ribs: tapered curved bones arching up and back
        for (int k = 0; k < 6; k++)
        {
            double x0 = 30 + k * 11, h = 22 + Math.Sin((k + 0.5) / 6.0 * Math.PI) * 14;
            for (int s = 0; s <= 30; s++)
            {
                double t = s / 30.0, x = x0 - Math.Sin(t * Math.PI * 0.9) * 8 + t * 4, y = 49 - h * Math.Sin(t * Math.PI * 0.55);
                double r = 2.0 - t * 1.1;
                Oval(img, x, y, r, r, bone);
            }
        }
        // the skull with an eye socket, and a lower jaw lying in front
        Oval(img, 106, 44, 13, 8, (dx, dy, q) => Ball(dx, dy, bd, b, Wht, Wht));
        Oval(img, 103, 42, 2.6, 2.2, (dx, dy, q) => C(70, 64, 60));
        for (int x = 94; x < 118; x++) { img.Set(x, 51, b); img.Set(x, 52, bd); }
        Outline(img, C(110, 100, 86));
        for (int x = 4; x < 116; x++) if (H(x, 3, 5) < 0.7) { img.Set(x, 57, Sl); img.Set(x, 58, Sm); }
        foreach (var (x, y) in new[] { (40, 54), (70, 55), (98, 56) }) { img.Set(x, y, Mm); img.Set(x + 1, y - 1, Ml); }
        return img;
    }

    // Coral arch: a natural arch of knobbly coral rising from a rocky reef, encrusted with polyps and sea fans.
    static Img CoralArch()
    {
        var img = new Img(76, 60);
        // the reef rocks at both feet
        foreach (var (x, y, r) in new[] { (12.0, 54.0, 9.0), (64.0, 54.0, 9.0), (22.0, 56.0, 6.0), (54.0, 56.0, 6.0) })
            Oval(img, x, y, r, r * 0.55, (dx, dy, q) => Ball(dx, dy, Rd, Rm, Rl, Rh));
        // the arch: a lumpy band whose thickness wanders, built from many overlapping knobs
        for (int s = 0; s <= 120; s++)
        {
            double t = s / 120.0, x = 12 + t * 52, y = 52 - Math.Sin(t * Math.PI) * 42;
            double r = 5.2 - Math.Sin(t * Math.PI) * 1.6 + (H(s, 1, 7) - 0.5) * 2.2;
            Oval(img, x, y, r, r, (dx, dy, q) => Ball(dx, dy, CoD, CoM, CoL, CoH));
        }
        // knobs and holes along the band
        for (int k = 0; k < 16; k++)
        {
            double t = 0.04 + k * 0.058, x = 12 + t * 52, y = 52 - Math.Sin(t * Math.PI) * 42;
            double nx = -Math.Cos(t * Math.PI) * 0.2, side = k % 2 == 0 ? -1 : 1;
            if (k % 3 == 0) Oval(img, x + side * 4, y - 3 + nx, 2.4, 2.2, (dx, dy, q) => Ball(dx, dy, CoD, CoM, CoL, CoH));
            if (k % 4 == 1) { img.Set((int)x, (int)y, C(120, 36, 56)); img.Set((int)x + 1, (int)y, CoD); }
        }
        // sea fans and polyps growing on top
        foreach (var (t, c1, c2) in new[] { (0.18, PuM, PuL), (0.42, Yel, C(255, 236, 160)), (0.62, PuM, PuL), (0.84, Org, Yel) })
        {
            double x = 12 + t * 52, y = 52 - Math.Sin(t * Math.PI) * 42 - 4;
            for (int b = -2; b <= 2; b++) { Line(img, x, y, x + b * 1.6, y - 5 + Math.Abs(b) * 0.8, c1); img.Set((int)Math.Round(x + b * 1.6), (int)Math.Round(y - 5 + Math.Abs(b) * 0.8), c2); }
        }
        Outline(img, OCoral);
        foreach (var (x, y) in new[] { (8, 44), (66, 40), (24, 22), (50, 18) }) { img.Set(x, y, Wht); }
        return img;
    }

    // ---------- wooden boardwalk ----------
    static Img BridgeDeckWood(bool horizontal)
    {
        var img = horizontal ? new Img(16, 24) : new Img(32, 16);
        if (horizontal)
        {
            for (int y = 0; y < 20; y++) for (int x = 0; x < 16; x++) img.Set(x, y, y == 0 ? Th : y == 19 ? Td : x % 8 == 7 ? Td : x % 8 == 0 ? Tl : Tm);
            for (int y = 20; y < 24; y++) { img.Set(2, y, Td); img.Set(3, y, Tm); img.Set(12, y, Td); img.Set(13, y, Tm); }
        }
        else
        {
            for (int y = 0; y < 16; y++) for (int x = 2; x < 30; x++) img.Set(x, y, x == 2 ? Tl : x == 29 ? Td : y % 8 == 7 ? Td : y % 8 == 0 ? Th : Tm);
            for (int y = 0; y < 16; y++) { img.Set(0, y, y % 8 < 2 ? Tl : Td); img.Set(1, y, Tm); img.Set(30, y, Tm); img.Set(31, y, Td); }
        }
        return img;
    }

    static Img BridgeRailWood()
    {
        var img = new Img(16, 8);
        for (int x = 0; x < 16; x++) { img.Set(x, 1, Th); img.Set(x, 2, Tm); }
        for (int y = 1; y < 8; y++) { img.Set(1, y, Tl); img.Set(2, y, Td); }
        img.Set(1, 0, Th);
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

    static readonly string[] FillKinds = { "grass", "dark", "forest", "dirt", "sand", "ice", "shallow", "deep" };

    static KitSet Build()
    {
        var k = new KitSet();
        foreach (var n in FillKinds) k.fills[n] = Fill(n);
        k.duals.Add((Dual("dark", Clear, Clear, Clear, Clear, 405, false, "grass"), s => s == "Dark" || s == "Forest" || s == "Plateau"));
        k.duals.Add((Dual("forest", Clear, Clear, Clear, Clear, 406), s => s == "Forest"));
        k.duals.Add((Dual("dirt", Ld, Clear, Clear, Clear, 404), s => s == "Dirt"));
        k.duals.Add((Dual("sand", Sd, Clear, Clear, Clear, 402), s => s == "Sand"));
        k.duals.Add((Dual("ice", Id, Clear, Clear, Clear, 403), s => s == "Ice"));
        // shallows: a light rim inside the water, foam and a wet band on the beach side (the deep overlay hides them at the drop-off)
        k.duals.Add((Dual("shallow", Ql, Clear, Wht, Il, 407, true), s => s == "Shallow"));
        k.duals.Add((Dual("deep", Bl, Clear, Qd, Clear, 408), s => s == "Deep"));
        SeaPine(1, out var a, out var b); k.trees["Tree_Seapine"] = (a, b);
        Pandanus(2, out a, out b); k.trees["Tree_Pandanus"] = (a, b);
        Mangrove(3, out a, out b); k.trees["Tree_Mangrove"] = (a, b);
        k.shadow = TreeShadow();
        k.props["Bush_Seagrape"] = Bush(0); k.props["Bush_Hibiscus"] = Bush(1); k.props["Bush_Beachgrass"] = Bush(2);
        k.props["Rock_Sea_L"] = SeaRock(0); k.props["Rock_Sea_M"] = SeaRock(1);
        k.props["Driftwood"] = Driftwood(); k.props["Coral_Spire"] = CoralSpire();
        k.props["Shipwreck"] = Shipwreck(); k.props["Lighthouse"] = Lighthouse(); k.props["Tide_Shrine"] = TideShrine();
        k.props["Whale_Bones"] = WhaleBones(); k.props["Coral_Arch"] = CoralArch();
        k.props["Portal_Frame"] = PortalFrame(); k.props["Signpost"] = Signpost();
        k.anim["Butterfly"] = (Butterfly(), 4, 10);
        k.anim["Crab"] = (HermitCrab(), 4, 14);
        k.anim["Seagull"] = (Seagull(), 4, 16);
        k.anim["Fish_Jump"] = (FishJump(), 6, 18);
        k.anim["Water_Glint"] = (WaterGlint(), 4, 12);
        k.flats = Flats();
        k.flatSheets["Flats"] = (k.flats, 16);
        k.flatSheets["Worn"] = (Worn(), 32);
        k.flatSheets["Ripple"] = (Ripples(), 32);
        k.flatSheets["Coral"] = (Coral(), 32);
        k.deckH = BridgeDeckWood(true); k.deckV = BridgeDeckWood(false); k.rail = BridgeRailWood();
        k.cliff = CliffFace(); k.fall = Waterfall(); k.foam = WaterfallFoam();
        foreach (var (mob, file) in new[] { ("Goblin", "Goblin_Goblin_Sheet"), ("Goblin Archer", "GoblinArcher_GoblinArcher_Sheet"), ("Satyr", "Satyr_Satyr_Sheet"),
            ("Gobrider", "Gobrider_Gobrider_Sheet"), ("Elite Gobrider", "GobriderElite_GobriderElite_Sheet"), ("Warlord", "GobriderWarlord_GobriderWarlord_Sheet"),
            ("Dryad", "Dryad_Dryad_Sheet"), ("Dryad Rider", "DryadRider_DryadRider_Sheet") })
        {
            var frames = MobFrames(file);
            // the game tints Aquatic monsters sea-cool (ExploreRegion.MobTint); match it here
            bool rider = mob == "Gobrider" || mob == "Elite Gobrider";
            float tr = rider ? 0.78f : 0.68f, tg = rider ? 0.96f : 0.92f, tb = rider ? 0.96f : 0.94f;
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
    static bool Ground(string s) => s == "Water_Glint" || s == "Fish_Jump";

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
        if (!GameplayPrototype.CampMap.BakeStats("Aquatic", null, out var st)) return "bake refused";
        string text = Resources.Load<TextAsset>("World/OutdoorMaps/Aquatic_Layout").text;
        const int sw = 480, sh = 270;
        var frames = new List<Img>();
        for (int f = 0; f < 8; f++) frames.Add(Scene(k, st, text, wx0, wy0, sw, sh, f));
        string dir = Root + "Docs/WorldArt/Regions/Aquatic/";
        frames[0].Save(dir + "v2_candidate_scene.png", 3);
        Gif.Write(dir + "v2_candidate_scene.gif", frames, 2, 14);
        Scene(k, st, text, jx0, jy0, sw, sh, 0).Save(dir + "v2_candidate_shore.png", 3);
        Scene(k, st, text, 2560, 320, sw, sh, 0).Save(dir + "v2_candidate_headland.png", 3);
        Scene(k, st, text, 1640, 220, sw, sh, 0).Save(dir + "v2_candidate_boardwalk.png", 3);

        var sheet = new Img(600, 200);
        for (int y = 0; y < sheet.h; y++) for (int x = 0; x < sheet.w; x++) sheet.Set(x, y, C(24, 34, 44));
        int sx = 4;
        foreach (var n in FillKinds) { sheet.Blit(k.fills[n], sx, 4); sx += 68; }
        sx = 4;
        for (int i = 2; i < k.duals.Count; i++) { sheet.Blit(k.duals[i].sheet, sx, 24); sx += 68; }
        sx = 350;
        foreach (var n in new[] { "Tree_Seapine", "Tree_Pandanus", "Tree_Mangrove" }) { sheet.Blit(k.shadow, sx + 14, 77); sheet.Blit(k.trees[n].t, sx, 16); sheet.Blit(k.trees[n].c, sx, 16); sx += 80; }
        sx = 4;
        foreach (var n in new[] { "Bush_Seagrape", "Bush_Hibiscus", "Bush_Beachgrass" }) { sheet.Blit(k.props[n], sx, 120); sx += 40; }
        sheet.Blit(k.props["Rock_Sea_L"], 124, 124); sheet.Blit(k.props["Rock_Sea_M"], 160, 129); sheet.Blit(k.props["Driftwood"], 190, 132); sheet.Blit(k.props["Coral_Spire"], 236, 116);
        sheet.Blit(k.deckV, 270, 150); sheet.Blit(k.deckV, 270, 166); sheet.Blit(k.deckH, 310, 158); sheet.Blit(k.deckH, 326, 158); sheet.Blit(k.rail, 310, 152); sheet.Blit(k.rail, 326, 152);
        sheet.Blit(k.flats, 4, 96, 0, 0, 256, 16);
        int ay = 112;
        foreach (var n in new[] { "Butterfly", "Crab", "Seagull", "Fish_Jump", "Water_Glint" }) { var an = k.anim[n]; sheet.Blit(an.sheet, 400, ay, 0, 0, Math.Min(150, an.fw * an.frames), an.sheet.h); ay += an.sheet.h + 3; }
        sheet.Blit(k.flatSheets["Worn"].sheet, 4, 160); sheet.Blit(k.flatSheets["Ripple"].sheet, 104, 164); sheet.Blit(k.flatSheets["Coral"].sheet, 4, 182);
        sheet.Blit(k.cliff, 200, 140, 0, 0, 64, 56); sheet.Blit(k.fall, 140, 182 - 48 + 16, 0, 0, 20, 48);
        sheet.Save(dir + "v2_candidate_kit.png", 2);
        var lm = new Img(600, 140); for (int y = 0; y < lm.h; y++) for (int x = 0; x < lm.w; x++) lm.Set(x, y, y < 100 ? Sm : Qm);
        lm.Blit(k.props["Shipwreck"], 4, 56); lm.Blit(k.props["Lighthouse"], 150, 16); lm.Blit(k.props["Tide_Shrine"], 222, 64); lm.Blit(k.props["Whale_Bones"], 308, 76); lm.Blit(k.props["Coral_Arch"], 436, 80); lm.Blit(k.props["Portal_Frame"], 520, 90);
        lm.Save(dir + "v2_candidate_landmarks.png", 3);
        return dir + "v2_candidate_scene.gif";
    }

    // ---------- sea cliff, waterfall, cave ----------
    // Cliff_Face: 6 columns of 16×56. Rows 0-5 meadow plateau, 6-8 grassy lip, 9-51 layered sandstone, 52-55 shadow on the ground.
    static Img CliffFace()
    {
        var img = new Img(96, 56);
        Color32 s0 = C(196, 160, 112), s1 = C(214, 182, 132), s2 = C(170, 132, 92), s3 = C(140, 104, 76), s4 = C(232, 206, 158);
        for (int v = 0; v < 6; v++)
        {
            int ox = v * 16;
            for (int y = 0; y < 56; y++)
            for (int x = 0; x < 16; x++)
            {
                int gx = ox + x;
                Color32 c;
                if (y < 6) c = H(gx, y, 3) < 0.08 ? Dl : Dm;
                else if (y == 6) c = Gl;
                else if (y == 7) c = H(gx, y, 4) < 0.45 ? Gm : Gd;
                else if (y == 8) c = OGreen;
                else if (y < 52)
                {
                    // layered sandstone: soft horizontal strata, a lit band at each top, darker towards the foot
                    int band = (y - 9 + (int)(Math.Sin((gx + v * 5) * 0.35) * 1.5)) / 7, by = (y - 9) % 7;
                    c = band % 3 == 0 ? s1 : band % 3 == 1 ? s0 : s2;
                    if (by == 0) c = s4;
                    if (by == 6) c = s3;
                    if (y > 44) c = by == 0 ? s0 : s3;
                }
                else c = C(10, 40, 50, y == 52 ? 150 : y == 53 ? 110 : y == 54 ? 70 : 36);
                img.Set(gx, y, c);
            }
            // a crack or a fern per variant
            int cx = 3 + (int)(H(v, 3, 6) * 10);
            for (int t = 0; t < 8; t++) img.Set(ox + cx + (t / 3) % 2, 22 + (int)(H(v, 4, 6) * 14) + t, s3);
            if (v % 2 == 1) { int fx = 3 + (int)(H(v, 7, 6) * 10), fy = 16 + (int)(H(v, 8, 6) * 18); img.Set(ox + fx, fy, Gl); img.Set(ox + fx + 1, fy - 1, Gm); img.Set(ox + fx - 1, fy - 1, Gm); img.Set(ox + fx, fy + 1, Gd); }
        }
        return img;
    }

    // Vines hanging from the lip, with small white flowers.
    static Img Vine(int len)
    {
        var img = new Img(3, len);
        for (int y = 0; y < len; y++)
        {
            img.Set(1, y, y % 4 == 3 ? Gd : Gm);
            if (y % 5 == 2) img.Set(y % 2 == 0 ? 0 : 2, y, Gl);
        }
        img.Set(1, len - 1, Wht);
        return img;
    }

    // Waterfall: a bright column of falling water, white streaks running down (6 frames of 20×48).
    static Img Waterfall()
    {
        var img = new Img(120, 48);
        for (int f = 0; f < 6; f++)
            for (int y = 0; y < 48; y++)
            for (int x = 0; x < 20; x++)
            {
                int lane = (x * 5 + 3) % 7;
                Color32 c = x == 0 || x == 19 ? Qd : x == 1 || x == 18 ? Qm : lane < 2 ? Qh : Ql;
                int run = (y - f * 8 + 96 + x * 3 % 11) % 48;
                if (run < 7 && x > 2 && x < 17 && (x % 4 == 1 || x % 4 == 2)) c = Wht;
                img.Set(f * 20 + x, y, c);
            }
        return img;
    }

    // Foam where the waterfall lands (4 frames of 28×6).
    static Img WaterfallFoam()
    {
        var img = new Img(112, 6);
        for (int f = 0; f < 4; f++)
            for (int x = 0; x < 28; x++)
            {
                int h = 2 + (int)Math.Round(1.5 + 1.5 * Math.Sin(x * 0.7 + f * 1.6));
                for (int y = 6 - h; y < 6; y++) img.Set(f * 28 + x, y, y == 6 - h ? Wht : C(220, 246, 246, 220));
            }
        return img;
    }

    static Img CaveMouth()
    {
        var img = new Img(40, 36);
        Color32 s0 = C(196, 160, 112), s3 = C(140, 104, 76);
        Oval(img, 20, 30, 18, 26, (dx, dy, q) => dy > 0.25 ? Clear : q > 0.72 ? (dx < 0 ? s0 : s3) : q > 0.55 ? OWood : C(26, 34, 44));
        for (int y = 0; y < 36; y++) for (int x = 0; x < 40; x++) if (y > 32) img.Set(x, y, Clear);
        Outline(img, OWood);
        for (int i = 0; i < 6; i++) { int x = 9 + i * 4, len = 2 + (int)(H(i, 2, 9) * 5); for (int t = 0; t < len; t++) img.Set(x, 6 + Math.Abs(i - 3) + t, t == len - 1 ? Gl : Gm); }
        return img;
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

    // ---------- portal, sign, chest ----------
    static Img PortalFrame()
    {
        var img = new Img(44, 46);
        Color32 S(int x, int y) => (y / 5 + x / 7) % 2 == 0 ? Rm : Rl;
        for (int y = 6; y < 46; y++) for (int x = 2; x < 10; x++) img.Set(x, y, x < 4 ? Rl : x > 7 ? Rd : S(x, y));
        for (int y = 6; y < 46; y++) for (int x = 34; x < 42; x++) img.Set(x, y, x < 36 ? Rl : x > 39 ? Rd : S(x, y));
        for (int y = 2; y < 10; y++) for (int x = 0; x < 44; x++) img.Set(x, y, y < 4 ? Rh : y > 7 ? Rd : S(x, y));
        // a big scallop shell crowns the gate, barnacles and coral up the posts
        for (int k = -5; k <= 5; k++) Line(img, 22, 8, 22 + k * 1.6, 0 + Math.Abs(k) * 0.5, k % 2 == 0 ? CoH : CoL);
        foreach (var (x, y) in new[] { (5, 18), (6, 30), (37, 24), (38, 38), (4, 40) }) { img.Set(x, y, Wh); img.Set(x + 1, y, Wl); }
        foreach (var (x, y) in new[] { (8, 36), (35, 16) }) { img.Set(x, y, CoM); img.Set(x, y - 1, CoL); img.Set(x + 1, y - 1, CoM); }
        Outline(img, ORock);
        return img;
    }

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
            string file = "Aquatic/" + rel + ".png";
            img.Save(ResDir + file, 1);
            rows.Add(file + "," + img.w + "," + img.h + "," + frames + "," + fw + "," + fh + "," + F(px) + "," + F(py) + "," + note);
            assets.Add("Assets/Resources/World/OutdoorMaps/" + file);
        }
        void One(Img img, string rel, double px, double py, string note) => W(img, rel, 1, img.w, img.h, px, py, note);

        foreach (var (n, kind) in new[] { ("Grass", "grass"), ("Dark", "dark"), ("Forest", "forest"), ("Dirt", "dirt"), ("Sand", "sand"), ("Ice", "ice"), ("Shallow", "shallow"), ("Deep", "deep") })
            W(k.fills[kind], "Ground/Fill_" + n, 4, 16, 16, 0, 0, "4 variants, picked per cell");
        W(k.duals[0].sheet, "Ground/Dual_GrassToDark", 16, 16, 16, 0, 0, "full tiles; index TL+2TR+4BL+8BR");
        W(k.duals[1].sheet, "Ground/Dual_DarkToForest_Overlay", 16, 16, 16, 0, 0, "overlay");
        W(k.duals[2].sheet, "Ground/Dual_GrassToDirt_Overlay", 16, 16, 16, 0, 0, "overlay");
        W(k.duals[3].sheet, "Ground/Dual_GrassToSand_Overlay", 16, 16, 16, 0, 0, "overlay; beach");
        W(k.duals[4].sheet, "Ground/Dual_GrassToIce_Overlay", 16, 16, 16, 0, 0, "overlay; wet tidal sand");
        W(k.duals[5].sheet, "Ground/Dual_GrassToShallow_Overlay", 16, 16, 16, 0, 0, "overlay; foam lip + wet band on the beach side");
        W(k.duals[6].sheet, "Ground/Dual_GrassToDeep_Overlay", 16, 16, 16, 0, 0, "overlay; drop-off");
        W(TallGrass(), "Ground/TallGrass", 6, 10, 9, 0.5, 0, "salt meadow grass; 0-2 light sway, 3-5 dark sway");
        W(Decals(), "Ground/Decals", 10, 4, 4, 0.5, 0, "baked specks");
        W(k.flats, "Ground/Flats", 16, 16, 16, 0.5, 0, "baked flat decor");
        W(k.flatSheets["Worn"].sheet, "Ground/Worn", 3, 32, 20, 0.5, 0, "baked trodden earth under camps");
        W(k.flatSheets["Ripple"].sheet, "Ground/Ripple", 3, 32, 12, 0.5, 0, "baked wet-sand ripples");
        W(k.flatSheets["Coral"].sheet, "Ground/Coral", 4, 32, 16, 0.5, 0, "baked coral reefs in the shallows");

        W(k.cliff, "Cliff/Cliff_Face", 6, 16, 56, 0, 0, "6 variants; rows 0-5 plateau; 6-8 lip; 52-55 shadow cast on the ground");
        int[] vl = { 7, 11, 14, 17 };
        for (int i = 0; i < 4; i++) One(Vine(vl[i]), "Cliff/Vine_" + i, 0, 1, "hang from the lip");
        W(k.fall, "Cliff/Waterfall", 6, 20, 48, 0.5, 1, "loop 12 fps; tile vertically");
        W(k.foam, "Cliff/Waterfall_Foam", 4, 28, 6, 0.5, 0, "loop 10 fps");
        One(CaveMouth(), "Cliff/Cave_Mouth", 0.5, 0, "sits on the cliff base");

        foreach (var t in k.trees)
        {
            One(t.Value.t, "Trees/" + t.Key + "_Trunk", 0.5, 0.028, "trunk; canopy shares the frame");
            One(t.Value.c, "Trees/" + t.Key + "_Canopy", 0.5, 0.028, "sways, fades near the hero");
        }
        One(k.trees["Tree_Mangrove"].c, "Trees/Tree_TealDark_Canopy", 0.5, 0.028, "canopy secret cover");
        One(k.shadow, "Trees/Tree_Shadow", 0.5, 0.55, "soft shadow");
        foreach (var n in new[] { "Bush_Seagrape", "Bush_Hibiscus", "Bush_Beachgrass" }) One(k.props[n], "Trees/" + n, 0.5, 0, "sways");
        One(Bush(0), "Trees/Bush_Leaf", 0.5, 0, "bush secret cover");

        foreach (var n in new[] { "Rock_Sea_L", "Rock_Sea_M", "Driftwood", "Coral_Spire" }) One(k.props[n], "Props/" + n, 0.5, 0, "");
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
        var fps = new Dictionary<string, int> { { "Butterfly", 8 }, { "Crab", 5 }, { "Seagull", 3 }, { "Fish_Jump", 6 }, { "Water_Glint", 5 } };
        foreach (var a in k.anim)
            W(a.Value.sheet, "Props/" + a.Key, a.Value.frames, a.Value.fw, a.Value.sheet.h, 0.5, Ground(a.Key) ? 0.5 : 0, "loop " + fps[a.Key] + " fps");

        foreach (var n in new[] { "Shipwreck", "Lighthouse", "Tide_Shrine", "Whale_Bones", "Coral_Arch" }) One(k.props[n], "Landmarks/" + n, 0.5, 0, "");

        File.WriteAllText(ResDir + "Aquatic_ArtKit_Manifest.txt", string.Join("\n", rows) + "\n");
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
        UnityEditor.AssetDatabase.ImportAsset("Assets/Resources/World/OutdoorMaps/Aquatic_ArtKit_Manifest.txt", UnityEditor.ImportAssetOptions.ForceUpdate);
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
