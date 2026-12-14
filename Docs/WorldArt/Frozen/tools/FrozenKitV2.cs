using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

// Frozen Field v2 art kit, drawn from scratch in the style approved for Tropical v2 (no recolour of other maps).
// unity command script run --file Docs/WorldArt/Frozen/tools/FrozenKitV2.cs --entry FrozenKitV2.Candidate --args '[1040,1380,300,1660]'
// Style lock: clean flat snow with a few deliberate details, no per-pixel noise; props carry a 1 px dark coloured
// outline and 3-4 flat tones lit from the top-left; shadows lean blue. Life: snowbirds, hares, ice glints, wind wisps.
public static class FrozenKitV2
{
    const string Root = "D:/My Doc You/Game01/My project/";
    static readonly Color32 Clear = new Color32(0, 0, 0, 0);
    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);

    // ---------- palette (names kept from the Tropical kit so the shared helpers read the same) ----------
    // G* snow, H* shaded snow, F* deep snow under pines, L* trodden frozen path, I* lake ice, Q* icy water, B* open water.
    static readonly Color32 Gd = C(150, 178, 210), Gm = C(222, 234, 246), Gl = C(238, 245, 252), Gh = C(255, 255, 255);
    static readonly Color32 Hd = C(136, 162, 198), Hm = C(202, 218, 238), Hl = C(218, 230, 246);
    static readonly Color32 Fd = C(118, 142, 182), Fm = C(184, 202, 228), Fl = C(202, 216, 238);
    static readonly Color32 Ld = C(150, 150, 172), Lm = C(196, 200, 216), Ll = C(214, 218, 232), Lh = C(234, 238, 246);
    static readonly Color32 Id = C(96, 158, 204), Im = C(158, 210, 236), Il = C(196, 232, 248), Ih = C(238, 252, 255);
    static readonly Color32 Sd = C(212, 176, 116), Sm = C(236, 210, 148), Sl = C(248, 232, 182), Sh = C(255, 248, 222), Wet = C(196, 158, 106);
    static readonly Color32 Qd = C(70, 128, 182), Qm = C(110, 174, 216), Ql = C(170, 220, 242), Qh = C(236, 250, 255);
    static readonly Color32 Bd = C(22, 44, 88), Bm = C(30, 66, 116), Bl = C(52, 100, 152), Bh = C(126, 178, 220);
    static readonly Color32 OGreen = C(16, 34, 46), OWood = C(46, 30, 32), ORock = C(36, 42, 60), ORed = C(90, 24, 40), OIce = C(40, 80, 128);
    static readonly Color32 Td = C(86, 58, 50), Tm = C(122, 88, 68), Tl = C(156, 120, 92), Th = C(190, 158, 124);
    static readonly Color32 Pd = C(22, 62, 68), Pm = C(34, 92, 84), Pl = C(58, 124, 98), Ph = C(98, 158, 114);
    static readonly Color32 Kd = C(28, 60, 86), Km = C(44, 88, 112), Kl = C(72, 124, 142), Kh = C(118, 166, 172);
    static readonly Color32 Rd = C(76, 84, 104), Rm = C(114, 122, 142), Rl = C(154, 162, 180), Rh = C(196, 204, 218);
    static readonly Color32 Moss = C(206, 222, 240), MossL = C(255, 255, 255);
    static readonly Color32 Red = C(220, 52, 70), RedD = C(150, 30, 54), Pink = C(232, 150, 196), Yel = C(250, 214, 110), Wht = C(250, 252, 255);
    static readonly Color32 Org = C(236, 140, 72), OrgD = C(184, 90, 48), Blue = C(92, 150, 236), BlueD = C(44, 84, 176), Coco = C(104, 72, 52);
    static readonly Color32 Vio = C(150, 120, 214), VioD = C(98, 76, 168), Bone = C(232, 226, 206), BoneD = C(176, 166, 146), Grs = C(196, 178, 112), GrsD = C(150, 128, 76);
    static readonly Color32 Shade = C(46, 70, 130, 84);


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

    /// <summary>1 px outline around every opaque island (4-neighbour), drawn in o.</summary>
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

    /// <summary>Flat 4-tone ball shading lit from the top-left.</summary>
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
    static void Tuft(Img img, int x, int y, Color32 d, Color32 m, Color32 l)
    {
        img.Set(x, y, d); img.Set(x + 1, y, d); img.Set(x + 2, y, d); img.Set(x + 3, y, d); img.Set(x + 4, y, d);
        img.Set(x + 1, y - 1, m); img.Set(x + 2, y - 1, m); img.Set(x + 3, y - 1, m);
        img.Set(x + 1, y - 2, l); img.Set(x + 3, y - 2, l); img.Set(x + 2, y - 3, l);
    }

    static Img Fill(string kind)
    {
        var img = new Img(64, 16);
        for (int v = 0; v < 4; v++)
        {
            int ox = v * 16;
            Color32 b = kind == "grass" ? Gm : kind == "dark" ? Hm : kind == "forest" ? Fm : kind == "dirt" ? Lm : kind == "ice" ? Im : kind == "shallow" ? Qm : Bm;
            for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) img.Set(ox + x, y, b);
            int vv = v;
            int Rx(int k, int lo, int hi) => lo + (int)(H(vv, k, kind.Length * 7 + 1) * (hi - lo));
            switch (kind)
            {
                case "grass":
                    if (v == 1) img.Set(ox + Rx(20, 1, 15), Rx(30, 1, 15), Gh);
                    if (v == 3) { int fx = ox + Rx(40, 3, 12), fy = Rx(41, 3, 12); img.Set(fx, fy, Gh); img.Set(fx - 1, fy, Il); img.Set(fx + 1, fy, Il); img.Set(fx, fy - 1, Il); img.Set(fx, fy + 1, Il); }
                    break;
                case "dark":
                    // a soft wind-carved drift: bright crest, blue underside
                    if (v == 1) for (int k = 0; k < 1; k++) { int x = ox + Rx(k, 1, 9), y = Rx(k + 9, 4, 13); for (int t = 0; t < 6; t++) { img.Set(x + t, y - (t > 1 && t < 4 ? 1 : 0), Hl); img.Set(x + t, y + 1 - (t > 1 && t < 4 ? 1 : 0), Hd); } }
                    break;
                case "forest":
                    for (int k = 0; k < 3; k++) { int x = ox + Rx(k, 1, 14), y = Rx(k + 9, 1, 14); img.Set(x, y, Fl); img.Set(x + 1, y, Fd); }
                    if (v == 2) { int x = ox + Rx(50, 2, 12), y = Rx(51, 3, 12); img.Set(x, y, Pm); img.Set(x + 1, y + 1, Pd); img.Set(x + 2, y, Pm); }
                    if (v == 3) { int x = ox + Rx(52, 2, 12), y = Rx(53, 3, 12); img.Set(x, y, Coco); img.Set(x, y + 1, Td); }
                    break;
                case "dirt":
                    // trodden frozen path: packed ruts with a little snow caught in them
                    for (int k = 0; k < 2 + v % 2; k++) { int x = ox + Rx(k, 1, 13), y = Rx(k + 9, 2, 14); img.Set(x, y, Ll); img.Set(x + 1, y, Lh); img.Set(x, y + 1, Ld); img.Set(x + 1, y + 1, Ld); }
                    if (v == 3) { int x = ox + Rx(60, 2, 9), y = Rx(61, 4, 12); for (int t = 0; t < 4; t++) img.Set(x + t, y + (t > 1 ? 1 : 0), Lh); }
                    break;
                case "ice":
                    // clear lake ice: a long hairline crack or a bright scuff, never noise
                    if (v == 0) { int x = ox + Rx(0, 1, 6), y = Rx(1, 3, 12); for (int t = 0; t < 9; t++) img.Set(x + t, y + (t / 3) % 2, Id); img.Set(x + 4, y - 1, Il); }
                    if (v == 1) { int x = ox + Rx(2, 2, 10), y = Rx(3, 2, 12); img.Set(x, y, Ih); img.Set(x + 1, y, Il); img.Set(x + 2, y + 1, Il); img.Set(x + 3, y + 1, Il); }
                    if (v == 2) { int x = ox + Rx(4, 4, 12), y = Rx(5, 4, 12); Line(img, x - 3, y - 2, x, y, Id); Line(img, x, y, x + 3, y - 1, Id); Line(img, x, y, x + 1, y + 3, Id); }
                    break;
                case "shallow":
                    for (int k = 0; k < 2; k++) { int x = ox + Rx(k, 1, 11), y = Rx(k + 9, 2, 14); img.Set(x, y, Ql); img.Set(x + 1, y, Qh); img.Set(x + 2, y, Ql); img.Set(x + 3, y + 1, Qd); img.Set(x + 4, y + 1, Qd); }
                    break;
                default:
                    for (int k = 0; k < 2; k++) { int x = ox + Rx(k, 1, 10), y = Rx(k + 9, 2, 14); img.Set(x, y + 1, Bl); img.Set(x + 1, y, Bl); img.Set(x + 2, y, Bh); img.Set(x + 3, y, Bl); img.Set(x + 4, y + 1, Bl); img.Set(x + 2, y + 2, Bd); img.Set(x + 3, y + 2, Bd); }
                    break;
            }
        }
        return img;
    }


    // ---------- dual-grid overlays: index = TL + 2*TR + 4*BL + 8*BR, 4 tiles per row ----------
    // Clean curved edges (bilinear corners + a wobble that vanishes on the tile border, so tiles always meet).
    // inner1/inner2: rim lines inside side B; outer1/outer2: bands just outside it (Clear = none).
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
                double d = (val - 0.5) / g; // signed distance in px, >0 inside B
                Color32 c = Clear;
                if (d >= 0)
                {
                    c = fill.Get(idx % 4 * 16 + x, y);
                    if (d < 1 && inner1.a > 0) c = lace && H(x + ox, y + oy, seed) < 0.18 ? (inner2.a > 0 ? inner2 : c) : inner1;
                    else if (d < 2 && inner2.a > 0) c = inner2;
                }
                else if (d > -1 && outer1.a > 0) c = outer1;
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
    // style 0 pine, 1 snow-laden pine, 2 blue spruce, 3 dead pine (bare branches)
    static void Pine(int seed, int height, int style, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        int top = 71 - height;
        int tw = style == 3 ? 1 : 2;
        for (int y = top + 4; y < 71; y++)
            for (int dx = -tw; dx <= tw; dx++) trunk.Set(40 + dx, y, dx == -tw ? Tl : dx == tw ? Td : Tm);
        for (int dx = -4; dx <= 4; dx++) trunk.Set(40 + dx, 71, Math.Abs(dx) > 2 ? Td : Tm);
        if (style == 3)
        {
            // dead pine: branches on the canopy layer so they sway, each with a line of snow on top
            for (int b = 0; b < 9; b++)
            {
                int y = top + 6 + b * (height - 14) / 9, dir = b % 2 == 0 ? -1 : 1, len = 4 + (int)((b + 2) * 1.3) + (int)(H(b, seed, 3) * 3);
                for (int t = 1; t <= len; t++)
                {
                    int x = 40 + dir * t, yy = y + t / 3;
                    canopy.Set(x, yy, t > len - 2 ? Td : Tm);
                    if (H(t, b, seed) < 0.7) canopy.Set(x, yy - 1, t % 3 == 0 ? Gl : Gh);
                }
            }
            for (int y = top; y < top + 5; y++) canopy.Set(40, y, Tm);
            canopy.Set(40, top - 1, Gh);
            Outline(trunk, OWood);
            Outline(canopy, OWood);
            return;
        }
        Color32 d = style == 2 ? Kd : Pd, m = style == 2 ? Km : Pm, l = style == 2 ? Kl : Pl, h = style == 2 ? Kh : Ph;
        int tiers = style == 2 ? 5 : 4;
        double wmax = style == 2 ? 24 : style == 1 ? 21 : 19;
        int bottom = 71 - 7;
        var tierImgs = new List<Img>();
        for (int i = tiers - 1; i >= 0; i--)
        {
            double f0 = i / (double)tiers, f1 = (i + 1) / (double)tiers;
            int ty = (int)(top + (bottom - top) * f0 * 0.92), by = (int)(top + (bottom - top) * f1);
            if (i > 0) ty -= 4;
            double w = 5 + (wmax - 5) * f1;
            var t = new Img(80, 72);
            for (int y = ty; y <= by + 2; y++)
            {
                double fy = Math.Max(0, (y - ty) / (double)Math.Max(1, by - ty));
                double hw = 1 + w * Math.Pow(Math.Min(1, fy), 0.8);
                for (int x = (int)(40 - hw); x <= (int)(40 + hw); x++)
                {
                    int dx = x - 40;
                    if (y > by)
                    {
                        // drooping branch tips below the skirt
                        int k = ((x + seed * 3 + i) % 6 + 6) % 6;
                        if (!(k == 0 || (k == 1 && y == by + 1))) continue;
                        if (Math.Abs(dx) < hw * 0.25) continue;
                    }
                    double side = dx / Math.Max(1, hw);
                    Color32 c = side < -0.45 ? l : side < 0.2 ? m : d;
                    if (side < -0.75 && fy < 0.7) c = h;
                    if (y >= by) c = d;
                    t.Set(x, y, c);
                }
            }
            // snow: the top two pixels of each column, on the lit side and middle
            int snowRows = style == 1 ? 3 : 2;
            for (int x = 0; x < 80; x++)
            {
                int first = -1;
                for (int y = 0; y < 72; y++) if (t.On(x, y)) { first = y; break; }
                if (first < 0) continue;
                int dx = x - 40;
                double hwBot = 1 + w;
                if (dx > hwBot * (style == 1 ? 0.85 : 0.45)) continue;
                if (H(x, i, seed + 9) < (style == 1 ? 0.08 : 0.25)) continue;
                for (int s = 0; s < snowRows; s++) t.Set(x, first + s, s == 0 ? Gh : dx < 0 ? Gl : Gm);
            }
            tierImgs.Add(t);
        }
        foreach (var t in tierImgs) canopy.Blit(t, 0, 0);
        canopy.Set(40, top - 1, Gh); canopy.Set(40, top - 2, Gl);
        if (style == 1)
            for (int k = 0; k < 6; k++)
            {
                int x = 40 - 14 + (int)(H(k, seed, 41) * 28), y = top + 8 + (int)(H(k, seed, 42) * (height - 22));
                if (canopy.On(x, y) && canopy.On(x + 2, y)) { canopy.Set(x, y, Gh); canopy.Set(x + 1, y, Gh); canopy.Set(x + 2, y, Gl); canopy.Set(x + 1, y + 1, Gm); }
            }
        Outline(trunk, OWood);
        Outline(canopy, OGreen);
    }

    // Frosted birch: white trunk with dark marks, a light crown of silver-teal leaves and bare twigs.
    static void Birch(int seed, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        Color32 bw = C(236, 238, 240), bm = C(204, 208, 214), bd = C(150, 154, 166), mark = C(52, 48, 56);
        for (int y = 30; y < 71; y++)
            for (int dx = -2; dx <= 2; dx++) trunk.Set(40 + dx, y, dx <= -1 ? bw : dx == 2 ? bd : bm);
        for (int k = 0; k < 9; k++) { int y = 34 + k * 4 + (int)(H(k, seed, 2) * 3); trunk.Set(39 + k % 3, y, mark); trunk.Set(40 + k % 3, y, mark); }
        Line(trunk, 40, 40, 32, 30, bm); Line(trunk, 40, 38, 49, 28, bm); Line(trunk, 39, 41, 31, 31, bw);
        for (int dx = -4; dx <= 4; dx++) trunk.Set(40 + dx, 71, Math.Abs(dx) > 2 ? bd : bm);
        Outline(trunk, C(70, 72, 84));
        Color32 d = C(104, 140, 146), m = C(150, 188, 186), l = C(196, 222, 216), h = C(236, 248, 244);
        var lobes = new List<(double x, double y, double r)>();
        for (int k = 0; k < 9; k++)
        {
            double a = H(k, seed, 9) * Math.PI * 2, r = 0.3 + 0.7 * Math.Sqrt(H(k, seed, 10));
            lobes.Add((40 + Math.Cos(a) * r * 16, 22 + Math.Sin(a) * r * 10, 6 + H(k, seed, 11) * 3));
        }
        lobes.Sort((a, b) => a.y.CompareTo(b.y));
        foreach (var (lx, ly, lr) in lobes) Oval(canopy, lx, ly, lr, lr * 0.8, (dx, dy, q) => q > 0.78 && dy > 0.15 ? d : Ball(dx, dy, d, m, l, h));
        var notch = new List<int>();
        for (int y = 0; y < 72; y++)
        for (int x = 0; x < 80; x++)
            if (canopy.On(x, y) && (!canopy.On(x, y - 1) || !canopy.On(x - 1, y) || !canopy.On(x + 1, y)) && H(x, y, seed + 5) < 0.32) notch.Add(y * 80 + x);
        foreach (int i in notch) canopy.p[i] = Clear;
        for (int k = 0; k < 5; k++) { int x = 26 + k * 7, y = 8 + (int)(H(k, seed, 12) * 6); Line(canopy, x, y, x + (k % 2 == 0 ? -3 : 3), y - 5, bd); }
        Outline(canopy, OGreen);
    }

    static Img TreeShadow()
    {
        var img = new Img(52, 18);
        Oval(img, 26, 9, 24, 8, (dx, dy, q) => Shade);
        return img;
    }

    // ---------- bushes (36×26, pivot 0.5,0) ----------
    static Img Bush(int kind)
    {
        var img = new Img(36, 26);
        Color32 o = OGreen;
        if (kind == 0)
        {
            (double x, double y, double r)[] lobes = { (11, 16, 7), (24, 15, 7), (18, 11, 7), (17, 19, 8), (8, 20, 5), (28, 20, 5) };
            foreach (var (x, y, r) in lobes) Oval(img, x, y, r, r * 0.8, (dx, dy, q) => q > 0.75 && dy > 0.2 ? Pd : Ball(dx, dy, Pd, Pm, Pl, Ph));
            for (int x = 0; x < 36; x++)
            {
                int first = -1;
                for (int y = 0; y < 26; y++) if (img.On(x, y)) { first = y; break; }
                if (first < 0 || x > 28) continue;
                img.Set(x, first, Gh); if (x < 22) img.Set(x, first + 1, Gl);
            }
            foreach (var (x, y) in new[] { (10, 16), (22, 14), (16, 19), (27, 18), (7, 20), (19, 15) }) { img.Set(x, y, Red); img.Set(x + 1, y, RedD); img.Set(x, y - 1, Wht); }
        }
        else if (kind == 1)
        {
            o = OIce;
            for (int i = 0; i < 7; i++)
            {
                double a = Math.PI * (0.12 + i * 0.13), len = 10 + H(i, 3, 4) * 6;
                double x0 = 18, y0 = 25, x1 = 18 + Math.Cos(a) * len * (i < 3 ? -1 : 1) * (i == 3 ? 0 : 1), y1 = 25 - Math.Sin(a) * len - 2;
                if (i >= 3) x1 = 18 + Math.Cos(Math.PI - a) * len;
                Line(img, x0, y0, x1, y1, Kl);
                double mx = (x0 + x1) / 2, my = (y0 + y1) / 2;
                Line(img, mx, my, mx + (x1 > 18 ? 4 : -4), my - 3, Kh);
                img.Set((int)Math.Round(x1), (int)Math.Round(y1), Ih); img.Set((int)Math.Round(x1), (int)Math.Round(y1) - 1, Il);
            }
            Oval(img, 18, 24, 9, 2.5, (dx, dy, q) => dy < 0 ? Gl : Gm);
        }
        else if (kind == 2)
        {
            (double x, double y, double r)[] lobes = { (12, 19, 7), (24, 19, 7), (18, 16, 6), (7, 21, 4), (29, 21, 4) };
            foreach (var (x, y, r) in lobes) Oval(img, x, y, r, r * 0.7, (dx, dy, q) => q > 0.7 && dy > 0.2 ? Pd : Ball(dx, dy, Pd, Pm, Pl, Ph));
            for (int k = 0; k < 16; k++)
            {
                int x = 6 + (int)(H(k, 5, 6) * 25), y = 13 + (int)(H(k, 6, 6) * 8);
                if (!img.On(x, y)) continue;
                img.Set(x, y, k % 3 == 0 ? Pink : Vio); img.Set(x, y + 1, VioD);
            }
            foreach (var (x, y) in new[] { (14, 13), (15, 13), (16, 13), (22, 14), (23, 14) }) img.Set(x, y, Gh);
        }
        else
        {
            o = OWood;
            for (int i = 0; i < 9; i++)
            {
                int x = 7 + i * 3 + (int)(H(i, 1, 2) * 2), hgt = 12 + (int)(H(i, 2, 2) * 9), lean = i % 3 - 1;
                for (int t = 0; t < hgt; t++) img.Set(x + (t > hgt * 2 / 3 ? lean : 0), 25 - t, t % 5 == 0 ? GrsD : Grs);
                int tx = x + lean, ty = 25 - hgt;
                if (i % 2 == 0) { for (int k = 0; k < 4; k++) { img.Set(tx, ty + k, k == 0 ? Th : Tm); img.Set(tx + 1, ty + k, Td); } img.Set(tx, ty - 1, Gh); }
                else img.Set(tx, ty, Gh);
            }
            Oval(img, 18, 24, 10, 2.5, (dx, dy, q) => dy < 0 ? Gl : Gm);
        }
        Outline(img, o);
        return img;
    }

    static void Drift(Img img, int x, int y, int w)
    {
        for (int t = 0; t < w; t++) { int up = t > 0 && t < w - 1 ? 1 : 0; img.Set(x + t, y - up, Gl); img.Set(x + t, y, Gm); }
        img.Set(x + 1, y - 1, Gh);
    }

    static Img Rock(int size)
    {
        int w = size == 0 ? 32 : 24, h = size == 0 ? 22 : 17;
        var img = new Img(w, h);
        double cx = w / 2.0, cy = h - (size == 0 ? 9.5 : 7.5), rx = w / 2.0 - 2, ry = size == 0 ? 8.5 : 6.5;
        Oval(img, cx, cy, rx, ry, (dx, dy, q) =>
        {
            if (dy < -0.35 && dx < 0.5) return dx < -0.2 && dy < -0.55 ? Rh : Rl;
            if (dx > 0.45 || dy > 0.55) return Rd;
            return Rm;
        });
        var cap = img.Copy();
        Oval(img, cx - 1, cy - ry * 0.65, rx * 0.8, 3.2, (dx, dy, q) => dy < -0.2 ? MossL : dy < 0.5 ? Moss : Hd);
        for (int i = 0; i < img.p.Length; i++) if (cap.p[i].a == 0) img.p[i] = Clear;
        Line(img, cx + 2, cy, cx + 5, cy + 3, Rd);
        Outline(img, ORock);
        Drift(img, 1, h - 1, 6); Drift(img, w - 8, h - 1, 6);
        return img;
    }

    static Img IcePillar()
    {
        var img = new Img(18, 36);
        for (int y = 4; y < 34; y++)
        {
            int half = y < 8 ? 2 + (y - 4) : 6;
            for (int dx = -half; dx < half; dx++)
            {
                var c = dx < -half + 2 ? Il : dx >= half - 2 ? Id : Im;
                if (y < 8) c = dx < 0 ? Ih : Il;
                img.Set(9 + dx, y, c);
            }
        }
        for (int y = 10; y < 30; y++) if (y % 7 != 0) img.Set(8, y, Ih);
        foreach (var (x, y) in new[] { (10, 14), (11, 15), (10, 22), (11, 23) }) img.Set(x, y, Il);
        Outline(img, OIce);
        Drift(img, 1, 35, 7); Drift(img, 11, 35, 6);
        return img;
    }

    static Img BoneTotem()
    {
        var img = new Img(18, 36);
        for (int y = 10; y < 35; y++) for (int dx = -1; dx <= 1; dx++) img.Set(9 + dx, y, dx < 0 ? Tl : dx > 0 ? Td : Tm);
        // horned skull
        Oval(img, 9, 8, 5, 4.5, (dx, dy, q) => Ball(dx, dy, BoneD, Bone, Bone, Wht));
        img.Set(7, 8, OWood); img.Set(11, 8, OWood); img.Set(7, 9, OWood); img.Set(11, 9, OWood); img.Set(9, 11, BoneD);
        for (int t = 0; t < 6; t++) { img.Set(4 - t / 2, 6 - t, t > 3 ? BoneD : Bone); img.Set(14 + t / 2, 6 - t, t > 3 ? BoneD : Bone); }
        // hanging teeth on a cord
        for (int x = 6; x <= 12; x++) img.Set(x, 16 + Math.Abs(x - 9) / 2, Td);
        foreach (int x in new[] { 6, 8, 10, 12 }) { img.Set(x, 18 + Math.Abs(x - 9) / 2, Bone); img.Set(x, 19 + Math.Abs(x - 9) / 2, BoneD); }
        img.Set(10, 14, Red); img.Set(10, 15, RedD);
        Outline(img, OWood);
        img.Set(8, 3, Gh); img.Set(9, 3, Gh); img.Set(10, 3, Gl);
        Drift(img, 2, 35, 6); Drift(img, 10, 35, 6);
        return img;
    }

    static Img IceShard()
    {
        var img = new Img(22, 20);
        foreach (var (x, top, w) in new[] { (7, 4, 3), (14, 8, 3), (10, 1, 3) })
            for (int y = top; y < 18; y++)
            {
                int half = Math.Min(w, 1 + (y - top) / 2);
                for (int dx = -half; dx <= half; dx++) img.Set(x + dx, y, dx < 0 ? Il : dx == 0 ? Ih : Id);
            }
        Outline(img, OIce);
        Drift(img, 3, 19, 16);
        return img;
    }

    // ---------- flat decor sheet: 16 frames of 16×16, pivot (0.5, 0), baked into the ground ----------
    // 0-2 frost flowers, 3 moss, 4 pebbles, 5 footprints, 6 icicle bits, 7 bones, 8 pinecone, 9 snow sparkle,
    // 10 ice crack, 11 leaf frozen in ice, 12 green sprig, 13 berries, 14 dry grass, 15 worn spot
    static Img Flats()
    {
        var img = new Img(256, 16);
        var frames = new List<Img>();
        Color32[] pet = { Blue, Wht, Vio }, mid = { Wht, Yel, Pink };
        for (int f = 0; f < 3; f++)
        {
            var t = new Img(16, 16);
            foreach (var (x, y) in new[] { (4, 8), (10, 6), (8, 11), (12, 12) })
            {
                t.Set(x, y + 2, Pd); t.Set(x - 1, y + 2, Pm);
                t.Set(x, y, mid[f]); t.Set(x - 1, y, pet[f]); t.Set(x + 1, y, pet[f]); t.Set(x, y - 1, pet[f]); t.Set(x, y + 1, pet[f]);
            }
            frames.Add(t);
        }
        { var t = new Img(16, 16); foreach (var (x, y) in new[] { (5, 10), (9, 12), (8, 7) }) { t.Set(x, y, Pl); t.Set(x + 1, y, Pm); t.Set(x, y + 1, Pd); t.Set(x + 1, y - 1, Ph); t.Set(x - 1, y, Pl); } frames.Add(t); }
        { var t = new Img(16, 16); foreach (var (x, y) in new[] { (4, 11), (9, 12), (11, 9) }) Oval(t, x, y, 1.6, 1.2, (dx, dy, q) => Ball(dx, dy, Rd, Rm, Rl, Rh)); Outline(t, ORock); frames.Add(t); }
        { var t = new Img(16, 16); foreach (var (x, y) in new[] { (5, 4), (9, 8), (5, 12) }) { t.Set(x, y, Hd); t.Set(x + 1, y, Hd); t.Set(x, y + 1, Fd); t.Set(x + 1, y + 1, Hd); t.Set(x + 4, y + 2, Hd); t.Set(x + 5, y + 2, Hd); t.Set(x + 4, y + 3, Fd); } frames.Add(t); }
        { var t = new Img(16, 16); foreach (var (x, y, l) in new[] { (4, 10, 3), (9, 12, 4), (12, 8, 2) }) for (int k = 0; k < l; k++) { t.Set(x + k, y - k / 2, Ih); t.Set(x + k, y + 1 - k / 2, Id); } Outline(t, OIce); frames.Add(t); }
        { var t = new Img(16, 16); for (int x = 3; x < 13; x++) t.Set(x, 11, Bone); Oval(t, 3, 11, 1.5, 1.5, (dx, dy, q) => Bone); Oval(t, 12, 11, 1.5, 1.5, (dx, dy, q) => Bone); for (int x = 4; x < 12; x++) t.Set(x, 12, BoneD); Outline(t, C(110, 100, 90)); frames.Add(t); }
        { var t = new Img(16, 16); Oval(t, 8, 11, 2.2, 3.2, (dx, dy, q) => ((int)((dy + 1) * 4) % 2 == 0) ? Tm : Td); t.Set(8, 7, Tl); Outline(t, OWood); t.Set(7, 8, Gh); t.Set(8, 8, Gh); frames.Add(t); }
        { var t = new Img(16, 16); foreach (var (x, y) in new[] { (4, 9), (10, 12), (12, 6) }) { t.Set(x, y, Gh); t.Set(x - 1, y, Il); t.Set(x + 1, y, Il); t.Set(x, y - 1, Il); t.Set(x, y + 1, Il); } frames.Add(t); }
        { var t = new Img(16, 16); Line(t, 2, 9, 7, 11, Id); Line(t, 7, 11, 13, 8, Id); Line(t, 7, 11, 8, 14, Id); Line(t, 10, 9, 12, 13, Id); t.Set(6, 10, Ih); t.Set(11, 8, Ih); frames.Add(t); }
        { var t = new Img(16, 16); Oval(t, 8, 10, 3.5, 2.2, (dx, dy, q) => dy < 0 ? Org : OrgD); Line(t, 5, 10, 11, 10, C(160, 80, 40)); for (int k = 0; k < 3; k++) { t.Set(4 + k * 4, 13, Il); t.Set(5 + k * 4, 12, Ih); } frames.Add(t); }
        { var t = new Img(16, 16); Line(t, 8, 14, 8, 7, Td); for (int k = 0; k < 4; k++) { t.Set(7 - k % 2, 12 - k * 2, Pl); t.Set(9 + k % 2, 11 - k * 2, Pm); t.Set(6 - k % 2, 12 - k * 2, Pd); } t.Set(8, 6, Gh); Outline(t, OGreen); frames.Add(t); }
        { var t = new Img(16, 16); Line(t, 4, 13, 11, 8, Td); foreach (var (x, y) in new[] { (6, 10), (9, 8), (11, 10), (8, 11) }) { t.Set(x, y, Red); t.Set(x + 1, y, RedD); t.Set(x, y - 1, Wht); } t.Set(5, 12, Pm); t.Set(10, 7, Pm); Outline(t, ORed); frames.Add(t); }
        { var t = new Img(16, 16); foreach (var (x, y) in new[] { (3, 13), (8, 12), (11, 14) }) { t.Set(x, y, GrsD); t.Set(x + 1, y - 1, Grs); t.Set(x + 1, y - 2, Grs); t.Set(x + 2, y - 3, Grs); t.Set(x - 1, y - 2, Grs); t.Set(x - 1, y - 3, GrsD); t.Set(x + 2, y, GrsD); } frames.Add(t); }
        { var t = new Img(16, 16); Oval(t, 8, 11, 6.5, 3.8, (dx, dy, q) => q > 0.7 && H((int)(dx * 9), (int)(dy * 9), 3) < 0.5 ? Clear : dy < -0.5 ? Ld : Lm); for (int k = 0; k < 3; k++) t.Set(5 + k * 3, 10 + k % 2, Ll); frames.Add(t); }
        for (int i = 0; i < frames.Count; i++) img.Blit(frames[i], i * 16, 0);
        return img;
    }

    // Trampled snow under a monster camp: 3 frames of 32×20, dented blue-grey with a bright rim and footprints.
    static Img Worn()
    {
        var img = new Img(96, 20);
        for (int f = 0; f < 3; f++)
        {
            var t = new Img(32, 20);
            for (int k = 0; k < 4; k++)
            {
                double x = 8 + H(k, f, 31) * 16, y = 8 + H(k, f, 32) * 5, rx = 5 + H(k, f, 33) * 5, ry = 3 + H(k, f, 34) * 2.5;
                Oval(t, x, y, rx, ry, (dx, dy, q) => Hm);
            }
            var edge = t.Copy();
            for (int y = 0; y < 20; y++)
            for (int x = 0; x < 32; x++)
            {
                if (!edge.On(x, y)) continue;
                bool rim = !edge.On(x, y - 1) || !edge.On(x - 1, y) || !edge.On(x + 1, y) || !edge.On(x, y + 1);
                if (rim && H(x, y, f + 40) < 0.35) { t.Set(x, y, Clear); continue; }
                if (!edge.On(x, y - 1)) t.Set(x, y, Hd);
                else if (!edge.On(x, y + 1)) t.Set(x, y, Gh);
                else if (H(x, y, f + 41) < 0.05) t.Set(x, y, Fd);
            }
            for (int k = 0; k < 3; k++) { int x = 6 + k * 8 + f, y = 7 + (k % 2) * 4; if (edge.On(x, y)) { t.Set(x, y, Fd); t.Set(x + 1, y, Fd); } }
            img.Blit(t, f * 32, 0);
        }
        return img;
    }

    // Wind-shaped snow drifts baked into the ground: 3 frames of 32×12, bright crest, blue shadow on the lee side.
    static Img Drifts()
    {
        var img = new Img(96, 12);
        for (int f = 0; f < 3; f++)
        {
            var t = new Img(32, 12);
            double cx = 16 + (f - 1) * 3, rx = 11 + f * 2, ry = 3.2 + f * 0.6;
            Oval(t, cx + 2, 8.5, rx, ry * 0.7, (dx, dy, q) => Hd);
            Oval(t, cx, 7, rx, ry, (dx, dy, q) => dy < -0.45 ? Gh : dx > 0.5 && dy > 0 ? Hl : Gl);
            if (f != 1) Oval(t, cx - rx * 0.55, 8, rx * 0.4, ry * 0.6, (dx, dy, q) => dy < -0.3 ? Gh : Gl);
            img.Blit(t, f * 32, 0);
        }
        return img;
    }

    // ---------- animated life (frames side by side) ----------
    static Img Snowbird()
    {
        var img = new Img(40, 9);
        Color32 back = C(96, 112, 140), belly = C(240, 236, 228), breast = C(214, 96, 70);
        int[] lift = { 0, 0, 2, 0 }, peck = { 0, 1, 0, 0 };
        for (int f = 0; f < 4; f++)
        {
            var t = new Img(10, 9);
            int oy = 3 - lift[f];
            Oval(t, 5, oy + 2.5, 3, 2.3, (dx, dy, q) => dy > 0.2 ? belly : dx < 0.3 ? back : breast);
            int hx = 7 + peck[f], hy = oy + 1 + peck[f] * 2;
            t.Set(hx, hy, back); t.Set(hx + 1, hy, back); t.Set(hx, hy + 1, breast); t.Set(hx + 2, hy + 1, Org); t.Set(hx + 1, hy, OWood);
            t.Set(1, oy + 2, back); t.Set(0, oy + 1, back);
            if (f == 2) { t.Set(4, oy, back); t.Set(5, oy - 1, back); }
            if (lift[f] == 0) { t.Set(4, oy + 5, OWood); t.Set(6, oy + 5, OWood); }
            Outline(t, C(36, 40, 56));
            img.Blit(t, f * 10, 0);
        }
        return img;
    }

    static Img Hare()
    {
        var img = new Img(64, 13);
        int[] lift = { 0, 0, 3, 1 };
        for (int f = 0; f < 4; f++)
        {
            var t = new Img(16, 13);
            int oy = 6 - lift[f];
            Oval(t, 7, oy + 3, 5, 3, (dx, dy, q) => Ball(dx, dy, Hd, Gl, Gh, Gh));
            Oval(t, 12, oy + 1, 2.4, 2.2, (dx, dy, q) => Ball(dx, dy, Hd, Gl, Gh, Gh));
            int ear = f == 1 ? 1 : 0;
            for (int k = 0; k < 4; k++) { t.Set(11 - ear, oy - 1 - k, k < 3 ? Gh : C(40, 40, 52)); t.Set(13, oy - 1 - k + ear, k < 3 ? Gl : C(40, 40, 52)); }
            t.Set(13, oy + 1, C(40, 40, 52)); t.Set(14, oy + 2, Pink);
            t.Set(2, oy + 2, Gh);
            if (lift[f] == 0) { t.Set(5, oy + 6, Hd); t.Set(9, oy + 6, Hd); } else { t.Set(3, oy + 5, Hd); t.Set(11, oy + 5, Hd); }
            Outline(t, C(70, 86, 120));
            img.Blit(t, f * 16, 0);
        }
        return img;
    }

    static Img IceGlint()
    {
        var img = new Img(28, 5);
        int[] size = { 0, 1, 2, 1 };
        for (int f = 0; f < 4; f++)
        {
            int cx = f * 7 + 3, s = size[f];
            if (s == 0) { img.Set(cx, 2, Il); continue; }
            img.Set(cx, 2, Wht);
            for (int k = 1; k <= s; k++) { img.Set(cx - k, 2, Ih); img.Set(cx + k, 2, Ih); img.Set(cx, 2 - k, Ih); img.Set(cx, 2 + k, Ih); }
        }
        return img;
    }

    // A thin curl of blown snow skimming the ground, 6 frames of 24×8.
    static Img WindWisp()
    {
        var img = new Img(144, 8);
        for (int f = 0; f < 6; f++)
        {
            double ph = f / 6.0 * Math.PI * 2;
            for (int s = 0; s < 20; s++)
            {
                double x = 2 + s + f * 0.5, y = 4 + Math.Sin(s * 0.5 + ph) * 1.6 - (s > 14 ? (s - 14) * 0.5 : 0);
                byte a = (byte)(60 + 140 * Math.Sin(Math.PI * s / 20.0));
                img.Set(f * 24 + (int)x, (int)Math.Round(y), C(255, 255, 255, a));
            }
        }
        return img;
    }

    // ---------- landmarks (original designs) ----------
    static readonly Color32 Hide0 = C(120, 86, 62), Hide1 = C(160, 120, 86), Hide2 = C(196, 160, 118);
    static Img AbandonedCamp()
    {
        var img = new Img(150, 90);
        // two torn hide tents
        void Tent(int cx, int baseY, int half, int height, bool torn)
        {
            for (int y = 0; y < height; y++)
            {
                int hw = 1 + half * y / height;
                for (int dx = -hw; dx <= hw; dx++)
                {
                    var c = dx < -hw / 3 ? Hide2 : dx > hw / 3 ? Hide0 : Hide1;
                    if (y % 6 == 5) c = Hide0;
                    if (torn && dx > hw / 4 && dx < hw - 2 && y > height / 2 && y < height - 2) c = C(40, 30, 32);
                    img.Set(cx + dx, baseY - height + y, c);
                }
            }
            for (int y = -4; y < 3; y++) { img.Set(cx - 1, baseY - height + y, Td); img.Set(cx + 1, baseY - height + y + 1, Tm); }
            for (int dx = -half / 2; dx <= half / 3; dx++) { img.Set(cx + dx, baseY - height + 2 + Math.Abs(dx) / 2, Gh); img.Set(cx + dx, baseY - height + 3 + Math.Abs(dx) / 2, Gl); }
        }
        Tent(40, 62, 26, 40, false);
        Tent(100, 70, 22, 34, true);
        // crates
        foreach (var (x, y) in new[] { (66, 66), (76, 70), (124, 80) })
        {
            for (int yy = 0; yy < 10; yy++) for (int xx = 0; xx < 10; xx++) img.Set(x + xx, y + yy, yy == 0 ? Th : xx == 0 || xx == 9 || yy == 9 ? Td : (xx + yy) % 5 == 0 ? Tm : Tl);
            for (int xx = 1; xx < 9; xx++) img.Set(x + xx, y - 1, Gh);
        }
        // cold fire pit with charred logs and a ring of stones
        for (int k = 0; k < 8; k++)
        {
            double a = k / 8.0 * Math.PI * 2;
            Oval(img, 70 + Math.Cos(a) * 10, 82 + Math.Sin(a) * 4, 2.2, 1.6, (dx, dy, q) => Ball(dx, dy, Rd, Rm, Rl, Rh));
        }
        Line(img, 64, 83, 76, 80, C(46, 36, 36)); Line(img, 65, 80, 75, 84, C(60, 46, 42));
        // spears in the snow
        Line(img, 128, 40, 132, 74, Tm); img.Set(127, 38, Rl); img.Set(128, 39, Rh);
        Line(img, 14, 46, 12, 78, Tm); img.Set(14, 44, Rl);
        Outline(img, OWood);
        for (int x = 4; x < 146; x += 3) if (img.On(x, 86) == false && H(x, 1, 3) < 0.5) { img.Set(x, 87, Gl); img.Set(x + 1, 87, Gm); }
        return img;
    }

    static Img MammothBones()
    {
        var img = new Img(110, 64);
        void Arc(double cx, double top, double half, Color32 lit, Color32 dark)
        {
            double px = cx - half, py = 57;
            for (int t = 1; t <= 40; t++)
            {
                double a = Math.PI * t / 40, x = cx - half * Math.Cos(a), y = 57 - (57 - top) * Math.Sin(a);
                Line(img, px, py, x, y, t < 20 ? lit : dark); Line(img, px + 1, py, x + 1, y, dark);
                px = x; py = y;
            }
        }
        // spine along the snow, then the rib cage rising from it (back ribs first, darker)
        for (int r = 0; r < 6; r++) Arc(24 + r * 10, 20 + Math.Abs(r - 2.5) * 4, 7, BoneD, BoneD);
        for (int r = 0; r < 6; r++) Arc(20 + r * 10, 16 + Math.Abs(r - 2.5) * 4, 7, Bone, BoneD);
        for (int x = 12; x < 82; x++) { img.Set(x, 56, Bone); img.Set(x, 57, BoneD); if (x % 4 == 0) img.Set(x, 55, Bone); }
        // big skull: domed crown, deep socket, short trunk bone
        Oval(img, 92, 44, 12, 11, (dx, dy, q) => Ball(dx, dy, BoneD, Bone, Bone, Wht));
        Oval(img, 100, 52, 6, 5, (dx, dy, q) => Ball(dx, dy, BoneD, Bone, Bone, Wht));
        Oval(img, 95, 42, 2.6, 2.2, (dx, dy, q) => C(46, 40, 46));
        for (int x = 86; x < 98; x++) img.Set(x, 35 + Math.Abs(x - 92) / 3, Wht);
        // long curled tusk sweeping forward and up
        double tx = 96, ty = 54;
        for (int t = 1; t <= 30; t++)
        {
            double a = t / 30.0 * Math.PI * 1.15, x = 88 + 16 * Math.Sin(a) * -1 + 8, y = 40 + 16 * Math.Cos(a);
            x = 96 - 18 * Math.Sin(a); y = 56 - 18 + 18 * Math.Cos(a) + 0;
            Line(img, tx, ty, x, y, Wht); Line(img, tx, ty + 1, x, y + 1, Bone); Line(img, tx + 1, ty + 2, x + 1, y + 2, BoneD);
            tx = x; ty = y;
        }
        Outline(img, C(96, 86, 80));
        foreach (int x in new[] { 30, 50, 70 }) { img.Set(x, 18, Gh); img.Set(x + 1, 18, Gh); img.Set(x - 1, 19, Gl); img.Set(x + 2, 19, Gl); }
        for (int x = 6; x < 108; x++) if (H(x, 2, 7) < 0.65) { img.Set(x, 59, Gl); if (H(x, 3, 7) < 0.5) img.Set(x, 60, Gm); }
        return img;
    }

    static Img IceSpire()
    {
        var img = new Img(64, 96);
        foreach (var (x, top, w) in new[] { (32, 4, 9), (18, 34, 6), (46, 26, 7), (26, 50, 5), (40, 46, 5) })
            for (int y = top; y < 90; y++)
            {
                int half = Math.Min(w, 1 + (y - top) / 2);
                for (int dx = -half; dx <= half; dx++)
                {
                    double s = dx / (double)Math.Max(1, half);
                    img.Set(x + dx, y, s < -0.4 ? Il : s < 0.15 ? Im : Id);
                }
                img.Set(x - half / 2, y, Ih);
            }
        foreach (var (x, y) in new[] { (30, 30), (31, 31), (34, 50), (35, 51), (20, 60), (45, 44) }) img.Set(x, y, Wht);
        Outline(img, OIce);
        Oval(img, 32, 91, 26, 4, (dx, dy, q) => dy < 0 ? Gl : Gm);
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
        public Img shadow, flats;
        public Dictionary<string, List<(Img img, int px, int py)>> mobs = new Dictionary<string, List<(Img, int, int)>>();
        public Dictionary<string, (Img sheet, int fw)> flatSheets = new Dictionary<string, (Img, int)>();
    }

    static KitSet Build()
    {
        var k = new KitSet();
        foreach (var n in new[] { "grass", "dark", "forest", "dirt", "ice", "shallow", "deep" }) k.fills[n] = Fill(n);
        k.duals.Add((Dual("dark", Clear, Clear, Clear, Clear, 205, false, "grass"), s => s == "Dark" || s == "Forest"));
        k.duals.Add((Dual("forest", Clear, Clear, Clear, Clear, 206), s => s == "Forest"));
        k.duals.Add((Dual("dirt", Ld, Clear, Gl, Clear, 204), s => s == "Dirt"));
        k.duals.Add((Dual("ice", Id, Il, Gh, Hd, 201), s => s == "Ice"));
        k.duals.Add((Dual("deep", Ih, Bl, Clear, Clear, 203, true), s => s == "Deep"));
        Pine(1, 58, 0, out var a, out var b); k.trees["Pine_Tall"] = (a, b);
        Pine(2, 50, 1, out a, out b); k.trees["Pine_Snowy"] = (a, b);
        Pine(3, 54, 2, out a, out b); k.trees["Spruce_Blue"] = (a, b);
        Pine(4, 50, 3, out a, out b); k.trees["Pine_Dead"] = (a, b);
        Birch(5, out a, out b); k.trees["Birch_Frost"] = (a, b);
        k.shadow = TreeShadow();
        k.props["Bush_Snowberry"] = Bush(0); k.props["Bush_Frost"] = Bush(1); k.props["Bush_Heather"] = Bush(2); k.props["Bush_Reeds"] = Bush(3);
        k.props["Rock_Snow_L"] = Rock(0); k.props["Rock_Snow_M"] = Rock(1);
        k.props["Ice_Pillar"] = IcePillar(); k.props["Bone_Totem"] = BoneTotem(); k.props["Ice_Shard"] = IceShard();
        k.props["Abandoned_Camp"] = AbandonedCamp(); k.props["Mammoth_Bones"] = MammothBones(); k.props["Ice_Spire"] = IceSpire();
        k.anim["Snowbird"] = (Snowbird(), 4, 10);
        k.anim["Hare"] = (Hare(), 4, 16);
        k.anim["Ice_Glint"] = (IceGlint(), 4, 7);
        k.anim["Wind_Wisp"] = (WindWisp(), 6, 24);
        k.flats = Flats();
        k.flatSheets["Flats"] = (k.flats, 16);
        k.flatSheets["Worn"] = (Worn(), 32);
        k.flatSheets["Drift"] = (Drifts(), 32);
        foreach (var (mob, file) in new[] { ("Goblin", "Goblin_Goblin_Sheet"), ("Goblin Archer", "GoblinArcher_GoblinArcher_Sheet"), ("Satyr", "Satyr_Satyr_Sheet"),
            ("Gobrider", "Gobrider_Gobrider_Sheet"), ("Elite Gobrider", "GobriderElite_GobriderElite_Sheet"), ("Warlord", "GobriderWarlord_GobriderWarlord_Sheet") })
        {
            var frames = MobFrames(file);
            // the game tints Frozen monsters cool blue (ExploreRegion.MobTint); match it here
            foreach (var (img, _, _) in frames)
                for (int i = 0; i < img.p.Length; i++) { var c = img.p[i]; img.p[i] = C((int)(c.r * 0.82f), (int)(c.g * 0.92f), c.b, c.a); }
            k.mobs[mob] = frames;
        }
        return k;
    }


    // Existing monster art (read only): idle-down frames cut from the sheet file, pivot from each sprite.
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

    static bool Ground(string s) => s == "Wind_Wisp" || s == "Ice_Glint";

    static Img Scene(KitSet k, GameplayPrototype.CampMap.MapStats st, string text, int wx0, int wy0, int sw, int sh, int frame)
    {
        int cx0 = wx0 / 16, cy0 = wy0 / 16, ncx = sw / 16 + 2, ncy = sh / 16 + 2;
        var scene = new Img(sw, sh);
        string K(int cx, int cy) => cx < 0 || cy < 0 || cx >= st.nx || cy >= st.ny ? "Grass" : st.kinds[cy * st.nx + cx];
        int ox = -(wx0 % 16), oy = -(wy0 % 16);
        for (int j = 0; j < ncy; j++)
        for (int i = 0; i < ncx; i++)
        {
            string kk = K(cx0 + i, cy0 + j).ToLowerInvariant();
            if (kk == "water") kk = "shallow";
            if (!k.fills.TryGetValue(kk, out var f)) f = k.fills["grass"];
            int v = (int)(H(cx0 + i, cy0 + j, 3) * 4) % 4;
            scene.Blit(f, ox + i * 16, oy + j * 16, v * 16, 0, 16, 16);
        }
        // cleanEdges: each mixed dual tile is underpainted with its lowest kind (same order as CampMap.Rank)
        string[] rank = { "Grass", "Dark", "Forest", "Dirt", "Water", "Sand", "Ice", "Shallow", "Deep" };
        int R(string s) { int r = Array.IndexOf(rank, s); return r < 0 ? 0 : r; }
        for (int j = -1; j < ncy; j++)
        for (int i = -1; i < ncx; i++)
        {
            string a = K(cx0 + i, cy0 + j), b = K(cx0 + i + 1, cy0 + j), c = K(cx0 + i, cy0 + j + 1), d = K(cx0 + i + 1, cy0 + j + 1);
            if (a == b && b == c && c == d) continue;
            string low = a;
            foreach (var s in new[] { b, c, d }) if (R(s) < R(low)) low = s;
            string lk = low.ToLowerInvariant(); if (lk == "water") lk = "shallow";
            if (!k.fills.TryGetValue(lk, out var uf)) continue;
            int v = (int)(H(cx0 + i, cy0 + j, 3) * 4) % 4;
            scene.Blit(uf, ox + 8 + i * 16, oy + 8 + j * 16, v * 16, 0, 16, 16);
        }
        foreach (var (sheet, isB) in k.duals)
            for (int j = -1; j < ncy; j++)
            for (int i = -1; i < ncx; i++)
            {
                int m = (isB(K(cx0 + i, cy0 + j)) ? 1 : 0) + (isB(K(cx0 + i + 1, cy0 + j)) ? 2 : 0) + (isB(K(cx0 + i, cy0 + j + 1)) ? 4 : 0) + (isB(K(cx0 + i + 1, cy0 + j + 1)) ? 8 : 0);
                if (m == 0 || m == 15) continue;
                scene.Blit(sheet, ox + 8 + i * 16, oy + 8 + j * 16, m % 4 * 16, m / 4 * 16, 16, 16);
            }
        foreach (Match m in Regex.Matches(text, "\"flat\"\\s*:\\s*\"(\\w+)\"\\s*,\\s*\"f\"\\s*:\\s*(\\d+)\\s*,\\s*\"x\"\\s*:\\s*(\\d+)\\s*,\\s*\"y\"\\s*:\\s*(\\d+)"))
        {
            if (!k.flatSheets.TryGetValue(m.Groups[1].Value, out var fs)) continue;
            int f = int.Parse(m.Groups[2].Value), x = int.Parse(m.Groups[3].Value) - wx0, y = int.Parse(m.Groups[4].Value) - wy0;
            if (x < -32 || y < -32 || x > sw + 32 || y > sh + 32) continue;
            scene.Blit(fs.sheet, x - fs.fw / 2, y - fs.sheet.h, f * fs.fw, 0, fs.fw, fs.sheet.h);
        }
        var items = new List<(int x, int y, string s)>();
        foreach (Match m in Regex.Matches(text, "\"sprite\"\\s*:\\s*\"([^\"]+)\"\\s*,\\s*\"x\"\\s*:\\s*(\\d+)\\s*,\\s*\"y\"\\s*:\\s*(\\d+)"))
        {
            int x = int.Parse(m.Groups[2].Value) - wx0, y = int.Parse(m.Groups[3].Value) - wy0;
            if (x < -80 || y < -10 || x > sw + 80 || y > sh + 120) continue;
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
        if (!GameplayPrototype.CampMap.BakeStats("Frozen", null, out var st)) return "bake refused";
        string text = Resources.Load<TextAsset>("World/OutdoorMaps/Frozen_Layout").text;
        const int sw = 480, sh = 270; // one in-game screen
        var frames = new List<Img>();
        for (int f = 0; f < 8; f++) frames.Add(Scene(k, st, text, wx0, wy0, sw, sh, f));
        string dir = Root + "Docs/WorldArt/Frozen/";
        frames[0].Save(dir + "v2_candidate_scene.png", 3);
        Gif.Write(dir + "v2_candidate_scene.gif", frames, 2, 14);
        Scene(k, st, text, jx0, jy0, sw, sh, 0).Save(dir + "v2_candidate_camp.png", 3);
        Scene(k, st, text, 180, 540, sw, sh, 0).Save(dir + "v2_candidate_pines.png", 3);

        var sheet = new Img(480, 200);
        for (int y = 0; y < sheet.h; y++) for (int x = 0; x < sheet.w; x++) sheet.Set(x, y, C(30, 36, 44));
        int sx = 4;
        foreach (var n in new[] { "grass", "dark", "forest", "dirt", "ice", "deep" }) { sheet.Blit(k.fills[n], sx, 4); sx += 68; }
        sx = 4;
        for (int i = 2; i < k.duals.Count; i++) { sheet.Blit(k.duals[i].sheet, sx, 24); sx += 68; }
        sx = 210;
        foreach (var n in new[] { "Pine_Tall", "Pine_Snowy", "Spruce_Blue" }) { sheet.Blit(k.shadow, sx + 14, 77); sheet.Blit(k.trees[n].t, sx, 16); sheet.Blit(k.trees[n].c, sx, 16); sx += 70; }
        sx = 4;
        foreach (var n in new[] { "Pine_Dead", "Birch_Frost" }) { sheet.Blit(k.shadow, sx + 14, 177); sheet.Blit(k.trees[n].t, sx, 116); sheet.Blit(k.trees[n].c, sx, 116); sx += 78; }
        sx = 170;
        foreach (var n in new[] { "Bush_Snowberry", "Bush_Frost", "Bush_Heather", "Bush_Reeds" }) { sheet.Blit(k.props[n], sx, 120); sx += 40; }
        sheet.Blit(k.props["Rock_Snow_L"], 170, 160); sheet.Blit(k.props["Rock_Snow_M"], 206, 164);
        sheet.Blit(k.props["Ice_Pillar"], 236, 150); sheet.Blit(k.props["Bone_Totem"], 260, 150); sheet.Blit(k.props["Ice_Shard"], 284, 164);
        sheet.Blit(k.flats, 4, 96, 0, 0, 256, 16);
        int ay = 124;
        foreach (var n in new[] { "Snowbird", "Hare", "Ice_Glint", "Wind_Wisp" }) { var an = k.anim[n]; sheet.Blit(an.sheet, 340, ay, 0, 0, an.fw * an.frames, an.sheet.h); ay += 16; }
        sheet.Save(dir + "v2_candidate_kit.png", 2);
        var lm = new Img(340, 104); for (int y = 0; y < lm.h; y++) for (int x = 0; x < lm.w; x++) lm.Set(x, y, Gm);
        lm.Blit(k.props["Abandoned_Camp"], 4, 10); lm.Blit(k.props["Mammoth_Bones"], 160, 36); lm.Blit(k.props["Ice_Spire"], 274, 4);
        lm.Save(dir + "v2_candidate_landmarks.png", 3);
        return dir + "v2_candidate_scene.gif";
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
