using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

// Volcanic Field v2 art kit, drawn from scratch in the style approved for Tropical v2 (no recolour of other maps).
// unity command script run --file Docs/WorldArt/Regions/Volcanic/tools/VolcanicKitV2.cs --entry VolcanicKitV2.Candidate --args '[772,644,1010,1115]'
// Style lock: clean flat warm basalt ground with a few deliberate details, no per-pixel noise; props carry a 1 px dark
// coloured outline and 3-4 flat tones lit from the top-left. Lava glows with a bright rim and a dark cooled crust outside.
// Life: ember moths, lava bubbles and glints, rising embers, salamanders, smoke.
public static class VolcanicKitV2
{
    const string Root = "D:/My Doc You/Game01/My project/";
    static readonly Color32 Clear = new Color32(0, 0, 0, 0);
    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);

    // ---------- palette ----------
    // G* fertile volcanic meadow, D* meadow shade, H* ash plain, F* grove floor, L* cinder road, S* red cinder field, V* lava.
    static readonly Color32 Gd = C(60, 88, 48), Gm = C(92, 126, 62), Gl = C(116, 150, 74), Gh = C(152, 180, 92);
    static readonly Color32 Dd = C(52, 78, 46), Dm = C(80, 112, 58), Dl = C(100, 134, 68);
    static readonly Color32 Hd = C(98, 86, 84), Hm = C(124, 110, 104), Hl = C(146, 132, 122), Hh = C(172, 158, 146);
    static readonly Color32 Fd = C(40, 60, 40), Fm = C(62, 90, 52), Fl = C(80, 110, 60);
    static readonly Color32 Ld = C(118, 72, 52), Lm = C(160, 106, 72), Ll = C(180, 126, 88), Lh = C(204, 152, 110);
    static readonly Color32 Sd = C(80, 36, 34), Sm = C(116, 52, 44), Sl = C(146, 72, 54), Sh = C(178, 102, 70);
    static readonly Color32 Vd = C(176, 38, 20), Vm = C(228, 86, 28), Vl = C(250, 152, 44), Vh = C(255, 226, 118);
    static readonly Color32 Crust = C(50, 30, 30), CrustL = C(86, 50, 42);
    static readonly Color32 OGreen = C(26, 22, 26), OWood = C(36, 22, 20), ORock = C(22, 18, 26), OEmber = C(84, 22, 14);
    static readonly Color32 Td = C(56, 38, 36), Tm = C(86, 60, 50), Tl = C(114, 82, 64), Th = C(144, 108, 84);
    static readonly Color32 Cd = C(26, 22, 26), Cm = C(46, 40, 44), Cl = C(72, 64, 66), Ch = C(100, 90, 88);
    static readonly Color32 Pd = C(36, 54, 48), Pm = C(54, 80, 64), Pl = C(82, 108, 82), Ph = C(118, 140, 102);
    static readonly Color32 Ed = C(132, 30, 24), Em = C(198, 64, 34), El = C(236, 116, 46), Eh = C(252, 182, 84);
    static readonly Color32 Kd = C(72, 38, 52), Km = C(116, 56, 64), Kl = C(164, 86, 74), Kh = C(214, 134, 92);
    static readonly Color32 Rd = C(42, 38, 46), Rm = C(66, 62, 70), Rl = C(94, 90, 98), Rh = C(128, 124, 130);
    static readonly Color32 Od = C(18, 14, 28), Om = C(36, 28, 52), Ol = C(70, 54, 102), Oh = C(156, 136, 206);
    static readonly Color32 Moss = C(112, 132, 66), MossD = C(76, 94, 48);
    static readonly Color32 Red = C(220, 52, 50), RedD = C(150, 30, 34), Yel = C(250, 214, 110), Wht = C(252, 248, 236);
    static readonly Color32 Org = C(236, 140, 72), OrgD = C(184, 90, 48), Bone = C(226, 214, 192), BoneD = C(168, 154, 134);
    static readonly Color32 Grs = C(188, 158, 98), GrsD = C(140, 110, 64), Sulf = C(234, 216, 92), SulfD = C(178, 152, 52);
    static readonly Color32 Shade = C(24, 10, 16, 96);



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
            Color32 b = kind == "grass" ? Gm : kind == "dark" ? Dm : kind == "ice" ? Hm : kind == "forest" ? Fm : kind == "dirt" ? Lm : kind == "sand" ? Sm : Vm;
            for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) img.Set(ox + x, y, b);
            int vv = v;
            int Rx(int k, int lo, int hi) => lo + (int)(H(vv, k, kind.Length * 7 + 3) * (hi - lo));
            switch (kind)
            {
                case "grass":
                    // meadow: one grass tuft or a bright blade, never noise
                    if (v == 3) { int x = ox + Rx(40, 2, 13), y = Rx(41, 3, 13); img.Set(x, y, Gh); img.Set(x, y + 1, Gl); }
                    break;
                case "dark":
                    if (v == 2) { int x = ox + Rx(22, 2, 13), y = Rx(32, 3, 13); img.Set(x, y, Dl); }
                    break;
                case "ice":
                    // ash plain: one soft wind ripple, light crest over a grey lee
                    if (v == 1) { int x = ox + Rx(1, 1, 9), y = Rx(9, 4, 13); for (int t = 0; t < 6; t++) { int up = t > 1 && t < 4 ? 1 : 0; img.Set(x + t, y - up, Hl); img.Set(x + t, y + 1 - up, Hd); } }
                    if (v == 3) img.Set(ox + Rx(2, 2, 14), Rx(3, 2, 14), Hd);
                    break;
                case "forest":
                    for (int k = 0; k < 3; k++) { int x = ox + Rx(k, 1, 14), y = Rx(k + 9, 1, 14); img.Set(x, y, Fl); img.Set(x + 1, y, Fd); }
                    if (v == 2) { int x = ox + Rx(50, 2, 12), y = Rx(51, 3, 12); img.Set(x, y, Vl); img.Set(x + 1, y, OrgD); }
                    break;
                case "dirt":
                    // cinder road: packed ruts with a few dark grits
                    for (int k = 0; k < v % 2; k++) { int x = ox + Rx(k, 1, 13), y = Rx(k + 9, 2, 14); img.Set(x, y, Ll); img.Set(x + 1, y, Lh); img.Set(x, y + 1, Ld); img.Set(x + 1, y + 1, Ld); }
                    if (v == 3) { int x = ox + Rx(60, 2, 12), y = Rx(61, 3, 12); img.Set(x, y, Sd); }
                    break;
                case "sand":
                    // red cinder field: little clusters of dark and lit grains
                    if (v % 2 == 0) { int x = ox + Rx(0, 1, 13), y = Rx(9, 2, 14); img.Set(x, y, Sl); img.Set(x + 1, y, Sh); img.Set(x, y + 1, Sd); img.Set(x + 2, y + 1, Sd); }
                    if (v == 3) { int x = ox + Rx(70, 3, 12), y = Rx(71, 3, 12); img.Set(x, y, Vl); img.Set(x + 1, y, OrgD); }
                    break;
                default:
                    // lava: one drifting crust plate or one bright vein per tile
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
    // Ash pine: tiered conifer in smoky green, the tier tops dusted with pale ash.
    static void AshPine(int seed, int height, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        int top = 71 - height;
        for (int y = top + 4; y < 71; y++) for (int dx = -2; dx <= 2; dx++) trunk.Set(40 + dx, y, dx == -2 ? Tl : dx == 2 ? Td : Tm);
        for (int dx = -4; dx <= 4; dx++) trunk.Set(40 + dx, 71, Math.Abs(dx) > 2 ? Td : Tm);
        const int tiers = 4;
        const double wmax = 20;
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
                        int k = ((x + seed * 3 + i) % 6 + 6) % 6;
                        if (!(k == 0 || (k == 1 && y == by + 1))) continue;
                        if (Math.Abs(dx) < hw * 0.25) continue;
                    }
                    double side = dx / Math.Max(1, hw);
                    Color32 c = side < -0.45 ? Pl : side < 0.2 ? Pm : Pd;
                    if (side < -0.75 && fy < 0.7) c = Ph;
                    if (y >= by) c = Pd;
                    t.Set(x, y, c);
                }
            }
            // ash dust: one pixel on top of each lit-side column
            for (int x = 0; x < 80; x++)
            {
                int first = -1;
                for (int y = 0; y < 72; y++) if (t.On(x, y)) { first = y; break; }
                if (first < 0 || x - 40 > (1 + w) * 0.3 || H(x, i, seed + 9) < 0.35) continue;
                t.Set(x, first, x < 40 ? Hh : Hl);
            }
            tierImgs.Add(t);
        }
        foreach (var t in tierImgs) canopy.Blit(t, 0, 0);
        canopy.Set(40, top - 1, Hl);
        Outline(trunk, OWood);
        Outline(canopy, OGreen);
    }

    // Charred tree: a burnt black trunk with glowing cracks; bare forked branches sway on the canopy layer.
    static void Charred(int seed, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        int top = 22;
        for (int y = top; y < 71; y++)
        {
            int half = y > 64 ? 3 : 2;
            for (int dx = -half; dx <= half; dx++) trunk.Set(40 + dx, y, dx <= -half + 1 ? Cl : dx == half ? Cd : Cm);
        }
        for (int dx = -5; dx <= 5; dx++) { trunk.Set(40 + dx, 71, Math.Abs(dx) > 3 ? Cd : Cm); trunk.Set(40 + dx, 70, Math.Abs(dx) > 4 ? Clear : Cm); }
        // ember cracks: short vertical veins glowing through the bark
        foreach (var (x, y0, len) in new[] { (39, 40, 6), (41, 52, 5), (40, 61, 4) })
            for (int t = 0; t < len; t++) { trunk.Set(x + (t % 3 == 2 ? 1 : 0), y0 + t, t == len / 2 ? Vh : Vl); }
        Outline(trunk, OWood);
        for (int b = 0; b < 6; b++)
        {
            int y = top + 2 + b * 6, dir = b % 2 == 0 ? -1 : 1, len = 8 + (int)(H(b, seed, 3) * 6) - b / 2;
            double x = 40, yy = y;
            for (int t = 1; t <= len; t++)
            {
                x += dir; yy -= t < len / 2 ? 0.7 : 0.25;
                canopy.Set((int)x, (int)yy, t > len - 3 ? Cm : Cl);
                if (t == len / 2) { Line(canopy, x, yy, x + dir * 3, yy - 4, Cm); }
            }
            if (H(b, seed, 8) < 0.5) canopy.Set((int)x + dir, (int)yy, Vl);
        }
        Line(canopy, 40, top, 40, top - 6, Cl); Line(canopy, 40, top - 4, 44, top - 9, Cm);
        Outline(canopy, OWood);
    }

    // Fireleaf: a broad crown of red-orange leaves on a dark trunk, the fantasy tree of the warm ash country.
    static void Fireleaf(int seed, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        for (int y = 32; y < 71; y++) for (int dx = -2; dx <= 2; dx++) trunk.Set(40 + dx, y, dx <= -1 ? Tl : dx == 2 ? Td : Tm);
        Line(trunk, 40, 42, 31, 32, Tm); Line(trunk, 40, 40, 50, 30, Tm); Line(trunk, 39, 43, 30, 33, Tl);
        for (int dx = -5; dx <= 5; dx++) trunk.Set(40 + dx, 71, Math.Abs(dx) > 3 ? Td : Tm);
        Outline(trunk, OWood);
        var lobes = new List<(double x, double y, double r)>();
        for (int k = 0; k < 11; k++)
        {
            double a = H(k, seed, 9) * Math.PI * 2, r = 0.25 + 0.75 * Math.Sqrt(H(k, seed, 10));
            lobes.Add((40 + Math.Cos(a) * r * 18, 22 + Math.Sin(a) * r * 11, 7 + H(k, seed, 11) * 3));
        }
        lobes.Sort((a, b) => a.y.CompareTo(b.y));
        foreach (var (lx, ly, lr) in lobes) Oval(canopy, lx, ly, lr, lr * 0.8, (dx, dy, q) => q > 0.78 && dy > 0.15 ? Ed : Ball(dx, dy, Ed, Em, El, Eh));
        var notch = new List<int>();
        for (int y = 0; y < 72; y++)
        for (int x = 0; x < 80; x++)
            if (canopy.On(x, y) && (!canopy.On(x, y - 1) || !canopy.On(x - 1, y) || !canopy.On(x + 1, y)) && H(x, y, seed + 5) < 0.3) notch.Add(y * 80 + x);
        foreach (int i in notch) canopy.p[i] = Clear;
        // a few glowing seed lanterns hanging in the crown
        for (int k = 0; k < 4; k++)
        {
            int x = 30 + (int)(H(k, seed, 21) * 20), y = 22 + (int)(H(k, seed, 22) * 10);
            if (!canopy.On(x, y)) continue;
            canopy.Set(x, y, Vh); canopy.Set(x, y + 1, Vl); canopy.Set(x, y - 1, Td);
        }
        Outline(canopy, OEmber);
    }

    // Ember palm: a scaly curved trunk under a crown of drooping maroon fronds with glowing tips.
    static void EmberPalm(int seed, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        int crownX = 0, crownY = 26;
        for (int y = 71; y >= crownY; y--)
        {
            double t = (71 - y) / (double)(71 - crownY);
            int cx = 40 + (int)Math.Round(Math.Sin(t * 1.6) * 5);
            for (int dx = -2; dx <= 2; dx++)
            {
                Color32 c = dx == -2 ? Tl : dx == 2 ? Td : Tm;
                if ((y + dx) % 4 == 0) c = Td;
                trunk.Set(cx + dx, y, c);
            }
            crownX = cx;
        }
        Outline(trunk, OWood);
        // star crown seen from above at 3/4: back fronds first, front fronds drooping over the trunk top
        var order = new List<double>();
        for (int f = 0; f < 13; f++) order.Add(f / 13.0 * Math.PI * 2 + 0.2);
        order.Sort((p, q) => Math.Sin(p).CompareTo(Math.Sin(q)));
        foreach (double a in order)
        {
            double len = 17 + H((int)(a * 100), seed, 3) * 5, dirx = Math.Cos(a), diry = Math.Sin(a) * 0.45;
            double px = crownX, py = crownY;
            for (int s = 1; s <= len; s++)
            {
                double x = crownX + dirx * s, y = crownY + diry * s + s * s * 0.03;
                Line(canopy, px, py, x, y, Km);
                Line(canopy, px, py + 1, x, y + 1, Kd);
                if (s % 2 == 0 && s > 2)
                {
                    double nx = -diry, ny = Math.Abs(dirx) * 0.5 + 0.5;
                    Line(canopy, x, y + 1, x + nx * 3, y + 1 + ny * 3, s < len * 0.6 ? Kl : Km);
                    Line(canopy, x, y, x - nx * 2, y - ny, Kh);
                }
                px = x; py = y;
            }
            canopy.Set((int)px, (int)py + 1, Eh); canopy.Set((int)px, (int)py + 2, Vl);
        }
        Oval(canopy, crownX, crownY + 1, 3.2, 2.4, (dx, dy, q) => Ball(dx, dy, Ed, Em, Vl, Vh));
        Outline(canopy, OEmber);
    }

    static Img TreeShadow()
    {
        var img = new Img(52, 18);
        Oval(img, 26, 9, 24, 8, (dx, dy, q) => Shade);
        return img;
    }

    // ---------- bushes (36×26, pivot 0.5,0) ----------
    // 0 ember bush (glowing berries), 1 thorn bush, 2 ash fern
    static Img Bush(int kind)
    {
        var img = new Img(36, 26);
        Color32 o = OEmber;
        if (kind == 0)
        {
            Color32 d = C(76, 34, 34), m = C(112, 48, 42), l = C(148, 66, 50), h = C(184, 94, 62);
            (double x, double y, double r)[] lobes = { (11, 16, 7), (24, 15, 7), (18, 11, 7), (17, 19, 8), (8, 20, 5), (28, 20, 5) };
            foreach (var (x, y, r) in lobes) Oval(img, x, y, r, r * 0.8, (dx, dy, q) => q > 0.75 && dy > 0.2 ? d : Ball(dx, dy, d, m, l, h));
            foreach (var (x, y) in new[] { (10, 16), (22, 13), (16, 19), (27, 18), (7, 20), (19, 15), (13, 11) }) { img.Set(x, y, Vh); img.Set(x + 1, y, Vl); img.Set(x, y + 1, OrgD); }
        }
        else if (kind == 1)
        {
            o = OWood;
            Oval(img, 18, 24, 10, 2.5, (dx, dy, q) => dy < 0 ? Hl : Hm);
            for (int i = 0; i < 7; i++)
            {
                double a = Math.PI * (0.15 + i * 0.117), len = 11 + H(i, 3, 4) * 7;
                double x1 = 18 - Math.Cos(a) * len, y1 = 24 - Math.Sin(a) * len;
                Line(img, 18, 24, x1, y1, Cl);
                double mx = (18 + x1) / 2, my = (24 + y1) / 2;
                Line(img, mx, my, mx + (x1 > 18 ? 4 : -4), my - 3, Cm);
                img.Set((int)Math.Round(x1), (int)Math.Round(y1), Red);
                img.Set((int)Math.Round(mx + (x1 > 18 ? 4 : -4)), (int)Math.Round(my - 3), RedD);
            }
        }
        else
        {
            o = OGreen;
            for (int i = 0; i < 9; i++)
            {
                double a = Math.PI * (0.1 + i * 0.1), len = 10 + H(i, 5, 6) * 5;
                double dx = -Math.Cos(a), dy = Math.Sin(a);
                for (int s = 0; s <= len; s++)
                {
                    double x = 18 + dx * s, y = 24 - dy * s + s * s * 0.03;
                    img.Set((int)x, (int)y, s > len - 2 ? Ph : Pm);
                    if (s % 2 == 1 && s > 2) { img.Set((int)x, (int)y + 1, Pd); img.Set((int)(x + (dx < 0 ? -1 : 1)), (int)y, Pl); }
                }
                img.Set((int)(18 + dx * len), (int)(24 - dy * len + len * len * 0.03) - 1, Hh);
            }
            Oval(img, 18, 24, 7, 2, (dx, dy, q) => Pd);
        }
        Outline(img, o);
        return img;
    }

    /// <summary>A little pale ash heaped round the foot of a prop.</summary>
    static void AshFoot(Img img, int x, int y, int w)
    {
        for (int t = 0; t < w; t++) { int up = t > 0 && t < w - 1 ? 1 : 0; img.Set(x + t, y - up, Hl); img.Set(x + t, y, Hm); }
        img.Set(x + 1, y - 1, Hh);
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
        // flat basalt facets: a vertical joint and the lit top plane
        Line(img, cx + 2, cy - ry * 0.3, cx + 2, cy + ry * 0.8, Rd);
        Line(img, cx - rx * 0.5, cy - ry * 0.35, cx + 2, cy - ry * 0.35, Rh);
        if (size == 0) { Line(img, cx - 5, cy + 2, cx - 2, cy + 5, Vl); img.Set((int)cx - 4, (int)cy + 3, Vh); }
        Outline(img, ORock);
        AshFoot(img, 1, h - 1, 6); AshFoot(img, w - 8, h - 1, 5);
        return img;
    }

    static Img ObsidianShard()
    {
        var img = new Img(22, 20);
        foreach (var (x, top, w) in new[] { (7, 5, 3), (15, 8, 3), (11, 1, 3) })
            for (int y = top; y < 18; y++)
            {
                int half = Math.Min(w, 1 + (y - top) / 2);
                for (int dx = -half; dx <= half; dx++) img.Set(x + dx, y, dx < 0 ? Ol : dx == 0 ? Oh : Om);
            }
        Outline(img, Od);
        AshFoot(img, 3, 19, 16);
        return img;
    }

    static Img ObsidianSpike()
    {
        var img = new Img(18, 36);
        for (int y = 2; y < 34; y++)
        {
            int half = Math.Min(6, 1 + (y - 2) / 4);
            for (int dx = -half; dx <= half; dx++)
            {
                double s = dx / (double)Math.Max(1, half);
                img.Set(9 + dx, y, s < -0.45 ? Ol : s < 0.2 ? Om : Od);
            }
            img.Set(9 - half / 2, y, y % 9 == 4 ? Oh : Ol);
        }
        foreach (var (x, y) in new[] { (11, 26), (12, 27), (11, 28), (6, 30) }) img.Set(x, y, Vl);
        img.Set(12, 27, Vh);
        Outline(img, ORock);
        AshFoot(img, 1, 35, 7); AshFoot(img, 11, 35, 6);
        return img;
    }

    static Img BasaltPillar()
    {
        var img = new Img(18, 36);
        void Column(int x0, int w, int top)
        {
            for (int y = top; y < 34; y++)
            for (int x = x0; x < x0 + w; x++)
                img.Set(x, y, x == x0 ? Rl : x == x0 + w - 1 ? Rd : (y - top) % 9 == 8 ? Rd : Rm);
            for (int x = x0; x < x0 + w; x++) { img.Set(x, top, Rh); img.Set(x, top + 1, x < x0 + w / 2 ? Rh : Rl); }
        }
        Column(2, 7, 10); Column(8, 8, 4);
        img.Set(11, 20, Moss); img.Set(12, 20, MossD); img.Set(4, 25, Moss);
        Outline(img, ORock);
        AshFoot(img, 1, 35, 7); AshFoot(img, 10, 35, 7);
        return img;
    }

    // ---------- flat decor sheet: 16 frames of 16×16, pivot (0.5, 0), baked into the ground ----------
    // 0-2 fire flowers, 3 moss, 4 pebbles, 5 ember crack, 6 ash pile, 7 bones, 8 sulfur, 9 ember sparkle,
    // 10 cooled lava swirl, 11 branching glow crack, 12 hardy sprig, 13 fire mushrooms, 14 dry grass, 15 worn spot
    static Img Flats()
    {
        var img = new Img(256, 16);
        var frames = new List<Img>();
        Color32[] pet = { Red, Org, Yel }, mid = { Yel, Wht, Org };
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
        { var t = new Img(16, 16); foreach (var (x, y) in new[] { (5, 10), (9, 12), (8, 7) }) { t.Set(x, y, Moss); t.Set(x + 1, y, MossD); t.Set(x, y + 1, MossD); t.Set(x + 1, y - 1, C(150, 170, 90)); t.Set(x - 1, y, Moss); } frames.Add(t); }
        { var t = new Img(16, 16); foreach (var (x, y) in new[] { (4, 11), (9, 12), (11, 9) }) Oval(t, x, y, 1.6, 1.2, (dx, dy, q) => Ball(dx, dy, Rd, Rm, Rl, Rh)); Outline(t, ORock); frames.Add(t); }
        { var t = new Img(16, 16); Line(t, 3, 11, 7, 9, OrgD); Line(t, 7, 9, 12, 11, OrgD); Line(t, 4, 10, 7, 8, Vl); Line(t, 7, 8, 11, 10, Vl); t.Set(7, 8, Vh); t.Set(8, 9, Vh); frames.Add(t); }
        { var t = new Img(16, 16); foreach (var (x, y, r) in new[] { (6, 11, 3.5), (11, 12, 2.5) }) Oval(t, x, y, r, r * 0.55, (dx, dy, q) => dy < -0.3 ? Hh : dx > 0.4 ? Hd : Hl); frames.Add(t); }
        { var t = new Img(16, 16); for (int x = 3; x < 13; x++) t.Set(x, 11, Bone); Oval(t, 3, 11, 1.5, 1.5, (dx, dy, q) => Bone); Oval(t, 12, 11, 1.5, 1.5, (dx, dy, q) => Bone); for (int x = 4; x < 12; x++) t.Set(x, 12, BoneD); Outline(t, C(70, 56, 50)); frames.Add(t); }
        { var t = new Img(16, 16); foreach (var (x, y) in new[] { (5, 11), (9, 9), (11, 12) }) { t.Set(x, y, Sulf); t.Set(x, y - 1, Wht); t.Set(x - 1, y, SulfD); t.Set(x + 1, y, Sulf); t.Set(x, y + 1, SulfD); } frames.Add(t); }
        { var t = new Img(16, 16); foreach (var (x, y) in new[] { (4, 9), (10, 12), (12, 6) }) { t.Set(x, y, Vh); t.Set(x - 1, y, Vl); t.Set(x + 1, y, Vl); t.Set(x, y - 1, Vl); t.Set(x, y + 1, OrgD); } frames.Add(t); }
        { var t = new Img(16, 16); for (int s = 0; s < 22; s++) { double a = s * 0.55, r = 1 + s * 0.22; t.Set((int)Math.Round(8 + Math.Cos(a) * r * 1.3), (int)Math.Round(11 + Math.Sin(a) * r * 0.6), s % 4 == 0 ? CrustL : Crust); } frames.Add(t); }
        { var t = new Img(16, 16); Line(t, 2, 9, 7, 11, OrgD); Line(t, 7, 11, 13, 8, OrgD); Line(t, 7, 11, 8, 14, OrgD); t.Set(4, 10, Vl); t.Set(7, 11, Vh); t.Set(10, 10, Vl); t.Set(8, 13, Vl); frames.Add(t); }
        { var t = new Img(16, 16); Line(t, 8, 14, 8, 7, Td); for (int k = 0; k < 4; k++) { t.Set(7 - k % 2, 12 - k * 2, Pl); t.Set(9 + k % 2, 11 - k * 2, Pm); t.Set(6 - k % 2, 12 - k * 2, Pd); } Outline(t, OGreen); frames.Add(t); }
        { var t = new Img(16, 16); foreach (var (x, y) in new[] { (5, 12), (10, 13), (8, 9) }) { t.Set(x, y, Bone); t.Set(x, y - 1, BoneD); Oval(t, x, y - 2.5, 2.4, 1.5, (dx, dy, q) => dy < 0 ? Red : RedD); t.Set(x - 1, y - 3, Yel); } Outline(t, OEmber); frames.Add(t); }
        { var t = new Img(16, 16); foreach (var (x, y) in new[] { (3, 13), (8, 12), (11, 14) }) { t.Set(x, y, GrsD); t.Set(x + 1, y - 1, Grs); t.Set(x + 1, y - 2, Grs); t.Set(x + 2, y - 3, Grs); t.Set(x - 1, y - 2, Grs); t.Set(x - 1, y - 3, GrsD); t.Set(x + 2, y, GrsD); } frames.Add(t); }
        { var t = new Img(16, 16); Oval(t, 8, 11, 6.5, 3.8, (dx, dy, q) => q > 0.7 && H((int)(dx * 9), (int)(dy * 9), 3) < 0.5 ? Clear : dy < -0.5 ? Fd : Fm); for (int k = 0; k < 3; k++) t.Set(5 + k * 3, 10 + k % 2, Fl); frames.Add(t); }
        for (int i = 0; i < frames.Count; i++) img.Blit(frames[i], i * 16, 0);
        return img;
    }

    // Trampled ash under a monster camp: 3 frames of 32×20, grey dents with a light rim and footprints.
    static Img Worn()
    {
        var img = new Img(96, 20);
        for (int f = 0; f < 3; f++)
        {
            var t = new Img(32, 20);
            for (int k = 0; k < 4; k++)
            {
                double x = 8 + H(k, f, 31) * 16, y = 8 + H(k, f, 32) * 5, rx = 5 + H(k, f, 33) * 5, ry = 3 + H(k, f, 34) * 2.5;
                Oval(t, x, y, rx, ry, (dx, dy, q) => Lm);
            }
            var edge = t.Copy();
            for (int y = 0; y < 20; y++)
            for (int x = 0; x < 32; x++)
            {
                if (!edge.On(x, y)) continue;
                bool rim = !edge.On(x, y - 1) || !edge.On(x - 1, y) || !edge.On(x + 1, y) || !edge.On(x, y + 1);
                if (rim && H(x, y, f + 40) < 0.35) { t.Set(x, y, Clear); continue; }
                if (!edge.On(x, y - 1)) t.Set(x, y, Ld);
                else if (!edge.On(x, y + 1)) t.Set(x, y, Ll);
            }
            for (int k = 0; k < 3; k++) { int x = 6 + k * 8 + f, y = 7 + (k % 2) * 4; if (edge.On(x, y)) { t.Set(x, y, Ld); t.Set(x + 1, y, Ld); } }
            img.Blit(t, f * 32, 0);
        }
        return img;
    }

    // Pale ash blown into soft drifts: 3 frames of 32×12.
    static Img AshDrifts()
    {
        var img = new Img(96, 12);
        for (int f = 0; f < 3; f++)
        {
            var t = new Img(32, 12);
            double cx = 16 + (f - 1) * 3, rx = 10 + f * 2, ry = 3 + f * 0.6;
            Oval(t, cx + 2, 8.5, rx, ry * 0.7, (dx, dy, q) => Hd);
            Oval(t, cx, 7, rx, ry, (dx, dy, q) => dy < -0.45 ? Hh : dx > 0.5 && dy > 0 ? Hm : Hl);
            if (f != 1) Oval(t, cx - rx * 0.55, 8, rx * 0.4, ry * 0.6, (dx, dy, q) => dy < -0.3 ? Hh : Hl);
            img.Blit(t, f * 32, 0);
        }
        return img;
    }

    // Scorched ground along the lava banks: 3 frames of 32×12, black burn with a few live embers.
    static Img Scorch()
    {
        var img = new Img(96, 12);
        for (int f = 0; f < 3; f++)
        {
            var t = new Img(32, 12);
            for (int k = 0; k < 3; k++) Oval(t, 9 + H(k, f, 61) * 14, 6 + H(k, f, 62) * 2, 4 + H(k, f, 63) * 5, 2 + H(k, f, 64) * 1.5, (dx, dy, q) => q > 0.6 ? C(74, 50, 42) : C(48, 32, 30));
            var e = t.Copy();
            for (int y = 0; y < 12; y++) for (int x = 0; x < 32; x++)
                if (e.On(x, y) && (!e.On(x - 1, y) || !e.On(x + 1, y)) && H(x, y, f + 65) < 0.4) t.Set(x, y, Clear);
            if (f == 1) { int x = 10 + (int)(H(1, f, 66) * 12), y = 6; if (e.On(x, y)) t.Set(x, y, Vl); }
            img.Blit(t, f * 32, 0);
        }
        return img;
    }

    // Detail baked onto the lava at random spots (no tile grid): 0 a cooled crust raft, 1 a bright swirl, 2 two small plates,
    // 3 a dark flow streak, 4 a bright flow streak. 32×12.
    static Img LavaCrust()
    {
        var img = new Img(160, 12);
        for (int t = 0; t < 26; t++) { int y = 6 + (int)Math.Round(Math.Sin(t * 0.3) * 2); img.Set(96 + 3 + t, y, Vd); if (t > 4 && t < 20) img.Set(96 + 3 + t, y + 1, Vd); }
        for (int t = 0; t < 22; t++) { int y = 5 + (int)Math.Round(Math.Sin(t * 0.35 + 1) * 2); img.Set(128 + 5 + t, y, t > 6 && t < 15 ? Vh : Vl); }
        var a = new Img(32, 12);
        Oval(a, 15, 6, 9, 3.6, (dx, dy, q) => q > 0.7 ? CrustL : dx < -0.3 && dy < -0.2 ? CrustL : Crust);
        Line(a, 9, 6, 14, 5, Vd); Line(a, 14, 5, 19, 7, Vd); a.Set(14, 5, Vl);
        img.Blit(a, 0, 0);
        for (int s = 0; s < 26; s++) { double t = s * 0.42, r = 1 + s * 0.3; int x = 32 + (int)Math.Round(16 + Math.Cos(t) * r * 1.4), y = (int)Math.Round(6 + Math.Sin(t) * r * 0.5); img.Set(x, y, s % 5 == 0 ? Vh : Vl); }
        var c = new Img(32, 12);
        Oval(c, 15, 6, 7, 2.6, (dx, dy, q) => q > 0.65 ? CrustL : Crust);
        Oval(c, 20, 7, 4, 2, (dx, dy, q) => q > 0.6 ? CrustL : Crust);
        Line(c, 11, 6, 17, 6, Vd); c.Set(14, 6, Vl);
        img.Blit(c, 64, 0);
        return img;
    }

    // ---------- animated life (frames side by side) ----------
    static Img EmberMoth()
    {
        var img = new Img(40, 9);
        int[] lift = { 0, 1, 2, 1 }, wing = { 0, 1, 2, 1 };
        for (int f = 0; f < 4; f++)
        {
            var t = new Img(10, 9);
            int oy = 4 - lift[f];
            t.Set(5, oy, Cd); t.Set(5, oy + 1, Cm); t.Set(5, oy + 2, Cd);
            int w = wing[f];
            for (int s = 1; s <= 3; s++)
            {
                int dy = w == 0 ? -s / 2 : w == 1 ? 0 : s / 2;
                t.Set(5 - s, oy + dy, s == 3 ? Vh : Vl); t.Set(5 + s, oy + dy, s == 3 ? Vh : Vl);
                if (s < 3) { t.Set(5 - s, oy + dy + 1, Em); t.Set(5 + s, oy + dy + 1, Em); }
            }
            Outline(t, OEmber);
            img.Blit(t, f * 10, 0);
        }
        return img;
    }

    // A lava bubble swells and pops: 6 frames of 16×10, pivot centre (ground layer).
    static Img LavaBubble()
    {
        var img = new Img(96, 10);
        double[] r = { 1.4, 2.4, 3.3, 3.8, 0, 0 };
        for (int f = 0; f < 6; f++)
        {
            var t = new Img(16, 10);
            if (r[f] > 0)
            {
                Oval(t, 8, 6, r[f], r[f] * 0.75, (dx, dy, q) => dx < -0.2 && dy < -0.2 ? Vh : q > 0.6 ? Vd : Vl);
                t.Set(7, (int)(6 - r[f] * 0.5), Wht);
            }
            else if (f == 4)
            {
                foreach (var (x, y) in new[] { (3, 4), (13, 4), (5, 2), (11, 2), (8, 1) }) t.Set(x, y, Vh);
                Oval(t, 8, 6, 4, 1.6, (dx, dy, q) => q > 0.5 ? Vh : Clear);
            }
            else Oval(t, 8, 6, 5, 1.8, (dx, dy, q) => q > 0.6 ? Vl : Clear);
            img.Blit(t, f * 16, 0);
        }
        return img;
    }

    static Img LavaGlint()
    {
        var img = new Img(36, 5);
        int[] size = { 0, 1, 3, 2 };
        for (int f = 0; f < 4; f++)
        {
            int cx = f * 9 + 4, s = size[f];
            if (s == 0) { img.Set(cx, 2, Vl); continue; }
            for (int k = -s; k <= s; k++) img.Set(cx + k, 2, Math.Abs(k) < s ? Vh : Vl);
            img.Set(cx, 2, Wht);
            if (s > 1) { img.Set(cx, 1, Vh); img.Set(cx - 1, 3, Vl); }
        }
        return img;
    }

    // Embers drifting up off the banks: 6 frames of 12×24, pivot bottom.
    static Img EmberFloat()
    {
        var img = new Img(72, 24);
        (double x, int off, double sway)[] em = { (3, 0, 1.2), (8, 9, 1.6), (6, 16, 1) };
        for (int f = 0; f < 6; f++)
            foreach (var (x, off, sway) in em)
            {
                int y = 23 - ((f * 4 + off) % 24);
                double fade = y / 23.0;
                int xx = (int)Math.Round(x + Math.Sin((f + off) * 0.9) * sway);
                img.Set(f * 12 + xx, y, C(255, (int)(150 + 90 * fade), (int)(40 + 70 * fade), (int)(90 + 165 * fade)));
                if (fade > 0.55) img.Set(f * 12 + xx, y + 1, C(230, 90, 30, (int)(160 * fade)));
            }
        return img;
    }

    static Img Salamander()
    {
        var img = new Img(64, 9);
        for (int f = 0; f < 4; f++)
        {
            var t = new Img(16, 9);
            int step = f % 2;
            Oval(t, 8, 5, 4.5, 1.8, (dx, dy, q) => dy < -0.2 ? El : dy > 0.4 ? Ed : Em);
            Oval(t, 13, 4.5, 2.2, 1.6, (dx, dy, q) => dy < -0.2 ? El : Em);
            for (int k = 0; k < 4; k++) t.Set(3 - k, 5 + (int)Math.Round(Math.Sin(k * 0.9 + f * 1.4)), k < 2 ? Em : Ed);
            t.Set(6, 4, Yel); t.Set(9, 4, Yel); t.Set(14, 4, Cd);
            t.Set(6 + step, 7, Ed); t.Set(10 - step, 7, Ed); t.Set(6 - step, 3, Ed); t.Set(10 + step, 3, Ed);
            Outline(t, OEmber);
            img.Blit(t, f * 16, 0);
        }
        return img;
    }

    // Smoke curling up from a vent or the forge chimney: 6 frames of 24×32, pivot bottom.
    static Img SmokePuff()
    {
        var img = new Img(144, 32);
        for (int f = 0; f < 6; f++)
            for (int p = 0; p < 3; p++)
            {
                double life = ((f + p * 2) % 6) / 6.0;
                double cy = 28 - life * 24, cx = 12 + Math.Sin(life * 4 + p) * 3, r = 2.5 + life * 4.5;
                int a = (int)(150 * (1 - life));
                var t = new Img(24, 32);
                Oval(t, cx, cy, r, r * 0.8, (dx, dy, q) => dx < -0.2 && dy < -0.2 ? C(170, 160, 156, a) : C(110, 100, 100, a));
                img.Blit(t, f * 24, 0);
            }
        return img;
    }

    // ---------- landmarks (original designs) ----------
    static void Masonry(Img img, int x0, int y0, int w, int h, int seed)
    {
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            int row = y / 5, off = row % 2 == 0 ? 0 : 4, bx = (x + off) % 9;
            Color32 c = y % 5 == 4 || bx == 8 ? Rd : H((x + off) / 9, row, seed) < 0.3 ? Rl : Rm;
            if (x == 0) c = Rl;
            if (x == w - 1) c = Rd;
            img.Set(x0 + x, y0 + y, c);
        }
    }

    static Img OldForge()
    {
        var img = new Img(150, 96);
        // stone house with a slate roof
        Masonry(img, 30, 40, 90, 46, 1);
        for (int y = 0; y < 22; y++)
        {
            int inset = 22 - y;
            for (int x = 24 + inset; x < 126 - inset; x++) img.Set(x, 18 + y, y == 0 ? Cl : (x + y) % 6 == 0 ? Cd : y % 4 == 3 ? Cd : Cm);
        }
        for (int x = 24; x < 126; x++) { img.Set(x, 40, Cd); img.Set(x, 41, Rd); }
        // chimney with a glowing mouth
        Masonry(img, 96, 2, 14, 30, 2);
        for (int x = 96; x < 110; x++) { img.Set(x, 2, Rh); img.Set(x, 3, Vl); }
        img.Set(102, 3, Vh); img.Set(103, 3, Vh);
        // hearth arch, burning
        for (int y = 56; y < 86; y++)
        for (int x = 52; x < 82; x++)
        {
            double dx = (x - 66.5) / 15, dy = (y - 70) / 14;
            if (y < 70 && dx * dx + dy * dy > 1) continue;
            double heat = (y - 56) / 30.0;
            img.Set(x, y, heat > 0.75 ? (H(x, y, 4) < 0.5 ? Vh : Vl) : heat > 0.5 ? Vm : heat > 0.3 ? Vd : C(40, 18, 16));
        }
        for (int x = 54; x < 80; x += 5) { img.Set(x, 84, Cd); img.Set(x + 1, 84, Cd); img.Set(x + 2, 83, Cm); }
        // anvil on a stump, quench barrel, ore heap
        for (int y = 76; y < 88; y++) for (int x = 126; x < 136; x++) img.Set(x, y, x == 126 ? Tl : x == 135 ? Td : Tm);
        for (int x = 122; x < 142; x++) { img.Set(x, 70, Ch); img.Set(x, 71, Cl); }
        for (int y = 72; y < 76; y++) for (int x = 127; x < 137; x++) img.Set(x, y, Cm);
        for (int x = 118; x < 124; x++) { img.Set(x, 70, Cl); img.Set(x + 1, 71, Cm); }
        for (int y = 72; y < 88; y++) for (int x = 6; x < 20; x++) img.Set(x, y, y % 5 == 0 ? Td : x == 6 ? Th : x == 19 ? Td : Tl);
        for (int x = 7; x < 19; x++) img.Set(x, 72, C(60, 70, 90));
        foreach (var (x, y, r) in new[] { (24, 86, 4.0), (31, 87, 3.0), (27, 82, 3.0) }) Oval(img, x, y, r, r * 0.7, (dx, dy, q) => Ball(dx, dy, Sd, Sm, Sl, Sh));
        img.Set(27, 81, Sulf);
        Outline(img, ORock);
        for (int x = 4; x < 146; x += 3) if (!img.On(x, 90) && H(x, 1, 3) < 0.5) { img.Set(x, 90, Hl); img.Set(x + 1, 90, Hm); }
        return img;
    }

    static Img FallenGolem()
    {
        var img = new Img(124, 64);
        // blocky stone parts with a lit top face and a dark right face
        void Box(int x0, int y0, int w, int h)
        {
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if ((x == 0 || x == w - 1) && (y == 0 || y == h - 1)) continue;
                Color32 c = y < 3 ? (x < w * 0.6 ? Rh : Rl) : x >= w - 3 ? Rd : y > h - 3 ? Rd : Rm;
                img.Set(x0 + x, y0 + y, c);
            }
        }
        Box(4, 40, 22, 14);            // legs, folded
        Box(22, 30, 44, 24);           // torso on its side
        Box(62, 34, 10, 12);           // neck joint
        Box(70, 26, 26, 24);           // head
        Box(40, 14, 16, 18);           // upper arm raised
        Box(98, 44, 20, 12);           // broken-off fist
        for (int k = 0; k < 4; k++) { Box(99 + k * 5, 40, 4, 6); }
        // the face: a heavy brow, two dimming eyes, a cracked jaw
        for (int x = 73; x < 93; x++) img.Set(x, 33, Rd);
        foreach (int ex in new[] { 77, 87 }) { img.Set(ex, 36, Vh); img.Set(ex + 1, 36, Vl); img.Set(ex, 37, Vl); img.Set(ex + 1, 37, OrgD); }
        for (int x = 76; x < 91; x++) img.Set(x, 43, Rd);
        Line(img, 83, 43, 85, 48, Rd);
        // the chest rune still glows, cracks run out of it
        Oval(img, 42, 42, 4, 3, (dx, dy, q) => q < 0.35 ? Vh : q < 0.8 ? Vl : OrgD);
        Line(img, 46, 42, 54, 38, Vl); Line(img, 38, 44, 30, 49, Vl); Line(img, 42, 45, 44, 52, OrgD);
        // moss and a fern on its back
        foreach (var (x, y) in new[] { (26, 30), (27, 30), (28, 30), (33, 30), (34, 30), (44, 14), (45, 14), (74, 26), (75, 26), (76, 26), (8, 40), (9, 40) }) { img.Set(x, y, Moss); img.Set(x, y + 1, MossD); }
        Line(img, 58, 30, 61, 24, Pm); Line(img, 59, 30, 64, 26, Pl); Line(img, 57, 30, 56, 25, Pm);
        Outline(img, ORock);
        for (int x = 2; x < 122; x++) if (H(x, 2, 7) < 0.6) { img.Set(x, 58, Hl); if (H(x, 3, 7) < 0.5) img.Set(x, 59, Hm); }
        return img;
    }

    static Img AshShrine()
    {
        var img = new Img(72, 80);
        // three stepped plinths
        for (int s = 0; s < 3; s++)
        {
            int w = 64 - s * 14, y0 = 70 - s * 7, x0 = 36 - w / 2;
            Masonry(img, x0, y0, w, 7, 10 + s);
            for (int x = x0; x < x0 + w; x++) img.Set(x, y0, Rh);
        }
        // two pillars and a lintel
        Masonry(img, 16, 24, 8, 32, 20); Masonry(img, 48, 24, 8, 32, 21);
        Masonry(img, 12, 18, 48, 7, 22);
        for (int x = 12; x < 60; x++) img.Set(x, 18, Rh);
        // brazier with a standing flame
        for (int y = 46; y < 56; y++) for (int x = 33; x < 39; x++) img.Set(x, y, x == 33 ? Cl : x == 38 ? Cd : Cm);
        Oval(img, 36, 45, 8, 3, (dx, dy, q) => dy < 0 ? Cl : Cm);
        for (int y = 26; y < 44; y++)
        {
            double t = (y - 26) / 18.0;
            int half = (int)Math.Round(1 + t * 5 * (1 - t * 0.35));
            for (int dx = -half; dx <= half; dx++) img.Set(36 + dx + (y < 32 ? (y % 3 == 0 ? 1 : 0) : 0), y, Math.Abs(dx) < half * 0.4 ? Vh : Math.Abs(dx) < half * 0.8 ? Vl : Vm);
        }
        // carved rune on the lintel
        for (int x = 30; x < 42; x++) img.Set(x, 21, OrgD);
        img.Set(36, 20, Vl); img.Set(36, 22, Vl); img.Set(32, 22, Vl); img.Set(40, 20, Vl);
        Outline(img, ORock);
        for (int x = 2; x < 70; x++) if (!img.On(x, 77) && H(x, 4, 9) < 0.5) img.Set(x, 77, Hl);
        return img;
    }

    // The ancient emberwood: a giant fireleaf, roots flaring over the ground, a crown hung with glowing lanterns.
    static Img AncientEmberwood()
    {
        var img = new Img(176, 156);
        // roots and trunk
        for (int y = 86; y < 150; y++)
        {
            double t = (y - 86) / 64.0;
            int half = (int)(11 + Math.Pow(t, 3) * 22);
            for (int dx = -half; dx <= half; dx++)
            {
                double s = dx / (double)half;
                Color32 c = s < -0.55 ? Tl : s < 0.3 ? Tm : Td;
                if (t > 0.8 && Math.Abs(Math.Sin(dx * 0.55)) < 0.3) c = Td;
                img.Set(88 + dx, y, c);
            }
        }
        for (int k = 0; k < 5; k++) Line(img, 82 + k * 3, 96, 80 + k * 4, 140, Td);
        // three great limbs
        foreach (var (x1, y1) in new[] { (48.0, 52.0), (130.0, 48.0), (92.0, 34.0) })
            for (int w = -4; w <= 4; w++) Line(img, 88 + w, 92, x1 + w * 0.6, y1, w < -1 ? Tl : w > 2 ? Td : Tm);
        // the crown: big lobes of red-orange leaves, back to front
        var lobes = new List<(double x, double y, double r)>();
        for (int k = 0; k < 26; k++)
        {
            double a = H(k, 7, 19) * Math.PI * 2, r = 0.2 + 0.8 * Math.Sqrt(H(k, 8, 19));
            lobes.Add((88 + Math.Cos(a) * r * 66, 50 + Math.Sin(a) * r * 34, 13 + H(k, 9, 19) * 6));
        }
        lobes.Sort((a, b) => a.y.CompareTo(b.y));
        foreach (var (lx, ly, lr) in lobes) Oval(img, lx, ly, lr, lr * 0.8, (dx, dy, q) => q > 0.8 && dy > 0.15 ? Ed : Ball(dx, dy, Ed, Em, El, Eh));
        var notch = new List<int>();
        for (int y = 0; y < img.h; y++)
        for (int x = 0; x < img.w; x++)
            if (img.On(x, y) && y < 92 && (!img.On(x, y - 1) || !img.On(x - 1, y) || !img.On(x + 1, y)) && H(x, y, 23) < 0.3) notch.Add(y * img.w + x);
        foreach (int i in notch) img.p[i] = Clear;
        // glowing seed lanterns on short cords
        for (int k = 0; k < 14; k++)
        {
            int x = 34 + (int)(H(k, 1, 29) * 108), y = 40 + (int)(H(k, 2, 29) * 46);
            if (!img.On(x, y - 3)) continue;
            img.Set(x, y - 2, Td); img.Set(x, y - 1, Td);
            Oval(img, x, y + 1, 1.8, 2.2, (dx, dy, q) => q < 0.35 ? Wht : dy < 0 ? Vh : Vl);
        }
        Outline(img, OEmber);
        // fallen leaves round the roots
        var sh = new Img(176, 156); Oval(sh, 88, 148, 70, 9, (dx, dy, q) => Shade);
        for (int i = 0; i < img.p.Length; i++) if (img.p[i].a == 0) img.p[i] = sh.p[i];
        for (int k = 0; k < 40; k++)
        {
            double a = H(k, 3, 31) * Math.PI * 2, r = 30 + H(k, 4, 31) * 46;
            int x = 88 + (int)(Math.Cos(a) * r), y = 146 + (int)(Math.Sin(a) * r * 0.16);
            if (img.On(x, y)) continue;
            img.Set(x, y, k % 3 == 0 ? Eh : k % 3 == 1 ? El : Em);
        }
        return img;
    }

    static Img SmokeVent()
    {
        var img = new Img(64, 48);
        for (int y = 10; y < 44; y++)
        {
            double t = (y - 10) / 34.0;
            int half = (int)(7 + t * 22);
            for (int dx = -half; dx <= half; dx++)
            {
                double s = dx / (double)half;
                img.Set(32 + dx, y, s < -0.5 ? Rl : s < 0.25 ? Rm : Rd);
            }
        }
        Oval(img, 32, 11, 8, 3, (dx, dy, q) => q < 0.45 ? Vh : q < 0.8 ? Vl : Vd);
        Line(img, 28, 14, 24, 26, Vl); Line(img, 24, 26, 26, 34, OrgD); Line(img, 37, 15, 41, 24, Vl); img.Set(25, 22, Vh);
        foreach (var (x, y) in new[] { (14, 40), (15, 40), (48, 38), (49, 38) }) { img.Set(x, y, Moss); img.Set(x, y + 1, MossD); }
        Outline(img, ORock);
        AshFoot(img, 2, 46, 12); AshFoot(img, 48, 46, 12);
        return img;
    }

    static Img BridgeDeckStone(bool hor)
    {
        // stone slabs: H is 16×24 (pivot 0,0 at the deck's bottom row), V is 32×16 (pivot 0.5,0)
        var img = hor ? new Img(16, 24) : new Img(32, 16);
        for (int y = 0; y < img.h; y++)
        for (int x = 0; x < img.w; x++)
        {
            int slab = hor ? x % 8 : y % 8, edge = hor ? y : x, len = hor ? img.h : img.w;
            Color32 c = slab == 0 ? Rd : slab == 1 ? Rh : slab < 5 ? Rl : Rm;
            if (edge <= 1 || edge >= len - 2) c = edge == 0 || edge == len - 1 ? ORock : Cm;
            img.Set(x, y, c);
        }
        if (!hor) for (int y = 0; y < 16; y += 8) { img.Set(1, y + 3, Rl); img.Set(30, y + 3, Rd); }
        return img;
    }

    static Img BridgeRailStone()
    {
        var img = new Img(16, 6);
        for (int x = 0; x < 16; x++) { img.Set(x, 0, ORock); img.Set(x, 1, Rh); img.Set(x, 2, Rl); img.Set(x, 3, Rd); }
        for (int y = 2; y < 6; y++) { img.Set(1, y, Rl); img.Set(2, y, Rd); }
        img.Set(1, 5, ORock); img.Set(2, 5, ORock);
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
        public Img shadow, flats, deckH, deckV, rail;
        public Dictionary<string, List<(Img img, int px, int py)>> mobs = new Dictionary<string, List<(Img, int, int)>>();
        public Dictionary<string, (Img sheet, int fw)> flatSheets = new Dictionary<string, (Img, int)>();
    }

    static KitSet Build()
    {
        var k = new KitSet();
        foreach (var n in new[] { "grass", "dark", "forest", "dirt", "sand", "ice", "lava" }) k.fills[n] = Fill(n);
        k.duals.Add((Dual("dark", Clear, Clear, Clear, Clear, 305, false, "grass"), s => s == "Dark" || s == "Forest"));
        k.duals.Add((Dual("forest", Clear, Clear, Clear, Clear, 306), s => s == "Forest"));
        k.duals.Add((Dual("dirt", Ld, Clear, Gd, Clear, 304), s => s == "Dirt"));
        k.duals.Add((Dual("sand", Sd, Clear, Clear, Clear, 302), s => s == "Sand"));
        k.duals.Add((Dual("ice", Hd, Clear, Clear, Clear, 303), s => s == "Ice"));
        k.duals.Add((Dual("lava", Vh, Vl, Crust, CrustL, 301), s => s == "Lava"));
        AshPine(1, 56, out var a, out var b); k.trees["Tree_Ashpine"] = (a, b);
        Charred(2, out a, out b); k.trees["Tree_Charred"] = (a, b);
        Fireleaf(3, out a, out b); k.trees["Tree_Fireleaf"] = (a, b);
        EmberPalm(4, out a, out b); k.trees["Tree_Emberpalm"] = (a, b);
        k.shadow = TreeShadow();
        k.props["Bush_Ember"] = Bush(0); k.props["Bush_Thorn"] = Bush(1); k.props["Bush_Ashfern"] = Bush(2);
        k.props["Rock_Basalt_L"] = Rock(0); k.props["Rock_Basalt_M"] = Rock(1);
        k.props["Obsidian_Shard"] = ObsidianShard(); k.props["Obsidian_Spike"] = ObsidianSpike(); k.props["Basalt_Pillar"] = BasaltPillar();
        k.props["Old_Forge"] = OldForge(); k.props["Fallen_Golem"] = FallenGolem(); k.props["Ash_Shrine"] = AshShrine();
        k.props["Ancient_Emberwood"] = AncientEmberwood(); k.props["Smoke_Vent"] = SmokeVent();
        k.anim["Ember_Moth"] = (EmberMoth(), 4, 10);
        k.anim["Lava_Bubble"] = (LavaBubble(), 6, 16);
        k.anim["Lava_Glint"] = (LavaGlint(), 4, 9);
        k.anim["Ember_Float"] = (EmberFloat(), 6, 12);
        k.anim["Salamander"] = (Salamander(), 4, 16);
        k.anim["Smoke_Puff"] = (SmokePuff(), 6, 24);
        k.flats = Flats();
        k.flatSheets["Flats"] = (k.flats, 16);
        k.flatSheets["Worn"] = (Worn(), 32);
        k.flatSheets["Ash"] = (AshDrifts(), 32);
        k.flatSheets["Scorch"] = (Scorch(), 32);
        k.flatSheets["Crust"] = (LavaCrust(), 32);
        k.deckH = BridgeDeckStone(true); k.deckV = BridgeDeckStone(false); k.rail = BridgeRailStone();
        foreach (var (mob, file) in new[] { ("Goblin", "Goblin_Goblin_Sheet"), ("Goblin Archer", "GoblinArcher_GoblinArcher_Sheet"), ("Satyr", "Satyr_Satyr_Sheet"),
            ("Gobrider", "Gobrider_Gobrider_Sheet"), ("Elite Gobrider", "GobriderElite_GobriderElite_Sheet"), ("Warlord", "GobriderWarlord_GobriderWarlord_Sheet"),
            ("Dryad", "Dryad_Dryad_Sheet"), ("Dryad Rider", "DryadRider_DryadRider_Sheet") })
        {
            var frames = MobFrames(file);
            // the game tints Volcanic monsters warm (ExploreRegion.MobTint); match it here
            bool rider = mob == "Gobrider" || mob == "Elite Gobrider";
            float tg = rider ? 0.82f : 0.74f, tb = rider ? 0.74f : 0.62f;
            foreach (var (img, _, _) in frames)
                for (int i = 0; i < img.p.Length; i++) { var c = img.p[i]; img.p[i] = C(c.r, (int)(c.g * tg), (int)(c.b * tb), c.a); }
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

    static bool Ground(string s) => s == "Lava_Bubble" || s == "Lava_Glint";

    static Img Scene(KitSet k, GameplayPrototype.CampMap.MapStats st, string text, int wx0, int wy0, int sw, int sh, int frame)
    {
        int cx0 = wx0 / 16, cy0 = wy0 / 16, ncx = sw / 16 + 2, ncy = sh / 16 + 2;
        var scene = new Img(sw, sh);
        string K(int cx, int cy) => cx < 0 || cy < 0 || cx >= st.nx || cy >= st.ny ? "Grass" : st.kinds[cy * st.nx + cx];
        string Fk(string s) { var l = s.ToLowerInvariant(); return k.fills.ContainsKey(l) ? l : "grass"; }
        int ox = -(wx0 % 16), oy = -(wy0 % 16);
        for (int j = 0; j < ncy; j++)
        for (int i = 0; i < ncx; i++)
        {
            int v = (int)(H(cx0 + i, cy0 + j, 3) * 4) % 4;
            scene.Blit(k.fills[Fk(K(cx0 + i, cy0 + j))], ox + i * 16, oy + j * 16, v * 16, 0, 16, 16);
        }
        // cleanEdges: each mixed dual tile is underpainted with its lowest kind (same order as CampMap.Rank)
        string[] rank = { "Grass", "Dark", "Forest", "Dirt", "Water", "Sand", "Ice", "Shallow", "Deep", "Lava", "Void" };
        int R(string s) { int r = Array.IndexOf(rank, s); return r < 0 ? 0 : r; }
        for (int j = -1; j < ncy; j++)
        for (int i = -1; i < ncx; i++)
        {
            string a = K(cx0 + i, cy0 + j), b = K(cx0 + i + 1, cy0 + j), c = K(cx0 + i, cy0 + j + 1), d = K(cx0 + i + 1, cy0 + j + 1);
            if (a == b && b == c && c == d) continue;
            string low = a;
            foreach (var s in new[] { b, c, d }) if (R(s) < R(low)) low = s;
            int v = (int)(H(cx0 + i, cy0 + j, 3) * 4) % 4;
            scene.Blit(k.fills[Fk(low)], ox + 8 + i * 16, oy + 8 + j * 16, v * 16, 0, 16, 16);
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
        // bridges, placed as CampMap places them: V decks every 16 px at the centre column, H decks on y1 with a rail on y0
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
        if (!GameplayPrototype.CampMap.BakeStats("Volcanic", null, out var st)) return "bake refused";
        string text = Resources.Load<TextAsset>("World/OutdoorMaps/Volcanic_Layout").text;
        const int sw = 480, sh = 270; // one in-game screen
        var frames = new List<Img>();
        for (int f = 0; f < 8; f++) frames.Add(Scene(k, st, text, wx0, wy0, sw, sh, f));
        string dir = Root + "Docs/WorldArt/Regions/Volcanic/";
        frames[0].Save(dir + "v2_candidate_scene.png", 3);
        Gif.Write(dir + "v2_candidate_scene.gif", frames, 2, 14);
        Scene(k, st, text, jx0, jy0, sw, sh, 0).Save(dir + "v2_candidate_camp.png", 3);
        Scene(k, st, text, 2560, 200, sw, sh, 0).Save(dir + "v2_candidate_summit.png", 3);

        var sheet = new Img(560, 200);
        for (int y = 0; y < sheet.h; y++) for (int x = 0; x < sheet.w; x++) sheet.Set(x, y, C(30, 26, 30));
        int sx = 4;
        foreach (var n in new[] { "grass", "dark", "forest", "dirt", "sand", "ice", "lava" }) { sheet.Blit(k.fills[n], sx, 4); sx += 68; }
        sx = 4;
        for (int i = 2; i < k.duals.Count; i++) { sheet.Blit(k.duals[i].sheet, sx, 24); sx += 68; }
        sx = 290;
        foreach (var n in new[] { "Tree_Ashpine", "Tree_Fireleaf", "Tree_Emberpalm" }) { sheet.Blit(k.shadow, sx + 14, 77); sheet.Blit(k.trees[n].t, sx, 16); sheet.Blit(k.trees[n].c, sx, 16); sx += 80; }
        sheet.Blit(k.shadow, 18, 177); sheet.Blit(k.trees["Tree_Charred"].t, 4, 116); sheet.Blit(k.trees["Tree_Charred"].c, 4, 116);
        sx = 92;
        foreach (var n in new[] { "Bush_Ember", "Bush_Thorn", "Bush_Ashfern" }) { sheet.Blit(k.props[n], sx, 120); sx += 40; }
        sheet.Blit(k.props["Rock_Basalt_L"], 92, 160); sheet.Blit(k.props["Rock_Basalt_M"], 128, 164);
        sheet.Blit(k.props["Obsidian_Spike"], 160, 150); sheet.Blit(k.props["Basalt_Pillar"], 184, 150); sheet.Blit(k.props["Obsidian_Shard"], 208, 164);
        sheet.Blit(k.deckV, 240, 150); sheet.Blit(k.deckV, 240, 166); sheet.Blit(k.deckH, 280, 160); sheet.Blit(k.deckH, 296, 160); sheet.Blit(k.rail, 280, 154); sheet.Blit(k.rail, 296, 154);
        sheet.Blit(k.flats, 4, 96, 0, 0, 256, 16);
        int ay = 112;
        foreach (var n in new[] { "Ember_Moth", "Lava_Bubble", "Lava_Glint", "Salamander", "Ember_Float", "Smoke_Puff" }) { var an = k.anim[n]; sheet.Blit(an.sheet, 400, ay, 0, 0, Math.Min(148, an.fw * an.frames), an.sheet.h); ay += an.sheet.h + 2; }
        sheet.Blit(k.flatSheets["Worn"].sheet, 4, 76); sheet.Blit(k.flatSheets["Ash"].sheet, 104, 80); sheet.Blit(k.flatSheets["Scorch"].sheet, 4, 182);
        sheet.Save(dir + "v2_candidate_kit.png", 2);
        var lm = new Img(560, 170); for (int y = 0; y < lm.h; y++) for (int x = 0; x < lm.w; x++) lm.Set(x, y, Gm);
        lm.Blit(k.props["Ancient_Emberwood"], 4, 8); lm.Blit(k.props["Old_Forge"], 186, 72); lm.Blit(k.props["Fallen_Golem"], 340, 104); lm.Blit(k.props["Ash_Shrine"], 476, 86); lm.Blit(k.props["Smoke_Vent"], 400, 40);
        lm.Save(dir + "v2_candidate_landmarks.png", 3);
        return dir + "v2_candidate_scene.gif";
    }

    // ---------- basalt cliff, lavafall, cave ----------
    // Cliff_Face: 6 columns of 16×56. Rows 0-5 ash plateau, 6-8 dark lip, 9-51 basalt columns, 52-55 soft shadow on the ground.
    static Img CliffFace()
    {
        var img = new Img(96, 56);
        for (int v = 0; v < 6; v++)
        {
            int ox = v * 16;
            for (int y = 0; y < 56; y++)
            for (int x = 0; x < 16; x++)
            {
                int gx = ox + x;
                Color32 c;
                if (y < 6) c = H(gx, y, 3) < 0.08 ? Hl : Hm;
                else if (y == 6) c = Rh;
                else if (y == 7) c = H(gx, y, 4) < 0.3 ? Moss : Rl;
                else if (y == 8) c = ORock;
                else if (y < 52)
                {
                    // hexagonal basalt columns: each 4 px wide, lit left edge, dark seam, staggered joints
                    int col = (gx + 1) / 4, cx = (gx + 1) % 4, joint = (y - 9 + col * 7) % 14;
                    c = cx == 0 ? Rl : cx == 3 ? Rd : Rm;
                    if (joint == 0) c = ORock;
                    else if (joint == 1) c = cx == 3 ? Rm : Rh;
                    if (y > 44) c = cx == 0 ? Rm : Rd;
                }
                else c = C(20, 10, 16, y == 52 ? 170 : y == 53 ? 120 : y == 54 ? 80 : 40);
                img.Set(gx, y, c);
            }
            // one glowing seam per variant, some variants a fern in a crack
            int sx = 2 + (int)(H(v, 1, 6) * 12), sy = 14 + (int)(H(v, 5, 6) * 20);
            for (int t = 0; t < 7; t++) img.Set(ox + sx + (t / 3) % 2, sy + t, t == 3 ? Vh : Vl);
            if (v % 3 == 1) { int fx = 3 + (int)(H(v, 7, 6) * 10), fy = 30 + (int)(H(v, 8, 6) * 10); img.Set(ox + fx, fy, Pl); img.Set(ox + fx + 1, fy - 1, Pm); img.Set(ox + fx - 1, fy - 1, Pm); }
        }
        return img;
    }

    // Ember vines hanging from the lip (same names as the engine's vines): dark tendrils with glowing flowers.
    static Img EmberVine(int len)
    {
        var img = new Img(3, len);
        for (int y = 0; y < len; y++)
        {
            img.Set(1, y, y % 4 == 3 ? Pd : Pm);
            if (y % 5 == 2) img.Set(y % 2 == 0 ? 0 : 2, y, Pl);
        }
        img.Set(1, len - 1, Vh);
        if (len > 9) img.Set(0, len / 2, Vl);
        return img;
    }

    // Lavafall: molten rock pouring down the cliff, bright streaks running down (6 frames of 20×48).
    static Img Lavafall()
    {
        var img = new Img(120, 48);
        for (int f = 0; f < 6; f++)
            for (int y = 0; y < 48; y++)
            for (int x = 0; x < 20; x++)
            {
                int lane = (x * 5 + 3) % 7;
                Color32 c = x == 0 || x == 19 ? Crust : x == 1 || x == 18 ? Vd : lane < 2 ? Vl : Vm;
                int run = (y - f * 8 + 96 + x * 3 % 11) % 48;
                if (run < 6 && x > 2 && x < 17 && (x % 4 == 1 || x % 4 == 2)) c = run < 2 ? Wht : Vh;
                img.Set(f * 20 + x, y, c);
            }
        return img;
    }

    // Splash and spatter where the lavafall lands (4 frames of 28×6).
    static Img LavaSplash()
    {
        var img = new Img(112, 6);
        for (int f = 0; f < 4; f++)
            for (int x = 0; x < 28; x++)
            {
                int h = 2 + (int)Math.Round(1.5 + 1.5 * Math.Sin(x * 0.8 + f * 1.6));
                for (int y = 6 - h; y < 6; y++) img.Set(f * 28 + x, y, y == 6 - h ? Vh : Vl);
                if ((x + f * 3) % 7 == 0) img.Set(f * 28 + x, Math.Max(0, 6 - h - 2), Vh);
            }
        return img;
    }

    static Img CaveMouth()
    {
        var img = new Img(40, 36);
        Oval(img, 20, 30, 18, 26, (dx, dy, q) => dy > 0.25 ? Clear : q > 0.72 ? (dx < 0 ? Rl : Rd) : q > 0.55 ? ORock : dy > 0 ? C(70, 24, 16) : C(22, 14, 20));
        for (int y = 0; y < 36; y++) for (int x = 0; x < 40; x++) if (y > 32) img.Set(x, y, Clear);
        Outline(img, ORock);
        for (int x = 12; x < 28; x += 3) { img.Set(x, 31, Vl); img.Set(x + 1, 31, OrgD); }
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
            if (f % 3 == 1) img.Set(f * 10 + 6, 0, Org);
        }
        return img;
    }

    static Img Decals()
    {
        var img = new Img(40, 4);
        void P(int f, int x, int y, Color32 c) => img.Set(f * 4 + x, y, c);
        P(0, 1, 1, Gh); P(0, 1, 2, Gd);
        P(1, 2, 1, Yel); P(1, 2, 2, Gd);
        P(2, 1, 2, Rl); P(2, 2, 2, Rm); P(2, 1, 3, Rd);
        P(3, 0, 2, Gl); P(3, 1, 1, Gh); P(3, 2, 2, Gl);
        P(4, 1, 1, Red); P(4, 1, 2, Gd);
        P(5, 1, 2, Dd); P(5, 2, 2, Dd);
        P(6, 0, 1, Org); P(6, 1, 1, OrgD);
        P(7, 2, 2, Gh); P(7, 1, 3, Gl);
        P(8, 1, 1, Vl); P(8, 2, 2, OrgD);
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
        Oval(img, 22, 4, 6, 4, (dx, dy, q) => q < 0.4 ? Vh : Vl);
        foreach (var (x, y0) in new[] { (5, 16), (37, 24), (6, 34) }) for (int t = 0; t < 6; t++) img.Set(x + (t / 3) % 2, y0 + t, t == 2 ? Vh : Vl);
        Outline(img, ORock);
        for (int x = 1; x < 43; x += 5) { img.Set(x, 1, Moss); img.Set(x + 1, 1, MossD); }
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
                Color32 c = r > 0.9 ? Vd : s > 0.6 ? Vh : s > 0 ? Vl : s > -0.6 ? Vm : C(150, 40, 30);
                img.Set(f * 24 + x, y, c);
            }
        return img;
    }

    static Img Signpost()
    {
        var img = new Img(24, 30);
        for (int y = 8; y < 30; y++) { img.Set(11, y, Tl); img.Set(12, y, Tm); img.Set(13, y, Td); }
        for (int y = 3; y < 12; y++) for (int x = 1; x < 22; x++) img.Set(x, y, y == 3 ? Th : y == 11 ? Td : Tl);
        img.Set(22, 6, Tl); img.Set(22, 7, Tl); img.Set(23, 7, Td); img.Set(22, 8, Tl);
        for (int x = 4; x < 18; x += 3) img.Set(x, 7, Td);
        Outline(img, OWood);
        img.Set(3, 2, Red); img.Set(4, 2, Yel);
        AshFoot(img, 7, 29, 10);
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
            img.Set(7, 6, Yel); img.Set(8, 6, Yel); img.Set(7, 7, OrgD); img.Set(8, 7, OrgD);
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
        Oval(img, 18, 13, 12, 4, (dx, dy, q) => dy < 0 ? C(150, 170, 90) : Moss);
        for (int i = 0; i < img.p.Length; i++) if (keep.p[i].a == 0) img.p[i] = Clear;
        int[] cr = { 24, 25, 24, 23, 24, 26, 27, 26, 25, 26, 27, 28, 27 };
        for (int t = 0; t < cr.Length; t++) { img.Set(cr[t], 12 + t * 2, Cd); img.Set(cr[t], 13 + t * 2, Cd); img.Set(cr[t] + 1, 13 + t * 2, Rd); }
        Outline(img, ORock);
        AshFoot(img, 1, 39, 8); AshFoot(img, 38, 39, 8);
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
            string file = "Volcanic/" + rel + ".png";
            img.Save(ResDir + file, 1);
            rows.Add(file + "," + img.w + "," + img.h + "," + frames + "," + fw + "," + fh + "," + F(px) + "," + F(py) + "," + note);
            assets.Add("Assets/Resources/World/OutdoorMaps/" + file);
        }
        void One(Img img, string rel, double px, double py, string note) => W(img, rel, 1, img.w, img.h, px, py, note);

        foreach (var (n, kind) in new[] { ("Grass", "grass"), ("Dark", "dark"), ("Forest", "forest"), ("Dirt", "dirt"), ("Sand", "sand"), ("Ice", "ice"), ("Lava", "lava") })
            W(k.fills[kind], "Ground/Fill_" + n, 4, 16, 16, 0, 0, "4 variants, picked per cell");
        W(k.duals[0].sheet, "Ground/Dual_GrassToDark", 16, 16, 16, 0, 0, "full tiles; index TL+2TR+4BL+8BR");
        W(k.duals[1].sheet, "Ground/Dual_DarkToForest_Overlay", 16, 16, 16, 0, 0, "overlay");
        W(k.duals[2].sheet, "Ground/Dual_GrassToDirt_Overlay", 16, 16, 16, 0, 0, "overlay");
        W(k.duals[3].sheet, "Ground/Dual_GrassToSand_Overlay", 16, 16, 16, 0, 0, "overlay; cinder field");
        W(k.duals[4].sheet, "Ground/Dual_GrassToIce_Overlay", 16, 16, 16, 0, 0, "overlay; ash plain");
        W(k.duals[5].sheet, "Ground/Dual_GrassToLava_Overlay", 16, 16, 16, 0, 0, "overlay; glowing rim + cooled crust");
        W(TallGrass(), "Ground/TallGrass", 6, 10, 9, 0.5, 0, "meadow grass; 0-2 light sway, 3-5 dark sway");
        W(Decals(), "Ground/Decals", 10, 4, 4, 0.5, 0, "baked specks");
        W(k.flats, "Ground/Flats", 16, 16, 16, 0.5, 0, "baked flat decor");
        W(k.flatSheets["Worn"].sheet, "Ground/Worn", 3, 32, 20, 0.5, 0, "baked trodden earth under camps");
        W(k.flatSheets["Ash"].sheet, "Ground/Ash", 3, 32, 12, 0.5, 0, "baked ash drifts");
        W(k.flatSheets["Scorch"].sheet, "Ground/Scorch", 3, 32, 12, 0.5, 0, "baked scorch");
        W(k.flatSheets["Crust"].sheet, "Ground/Crust", 5, 32, 12, 0.5, 0, "baked lava crust, swirls and flow streaks");

        W(CliffFace(), "Cliff/Cliff_Face", 6, 16, 56, 0, 0, "6 variants; rows 0-5 plateau; 6-8 lip; 52-55 shadow cast on the ground");
        int[] vl = { 7, 11, 14, 17 };
        for (int i = 0; i < 4; i++) One(EmberVine(vl[i]), "Cliff/Vine_" + i, 0, 1, "ember vine hanging from the lip");
        W(Lavafall(), "Cliff/Waterfall", 6, 20, 48, 0.5, 1, "loop 8 fps; lavafall; tile vertically");
        W(LavaSplash(), "Cliff/Waterfall_Foam", 4, 28, 6, 0.5, 0, "loop 8 fps; lava splash");
        One(CaveMouth(), "Cliff/Cave_Mouth", 0.5, 0, "sits on the cliff base");

        foreach (var t in k.trees)
        {
            One(t.Value.t, "Trees/" + t.Key + "_Trunk", 0.5, 0.028, "trunk; canopy shares the frame");
            One(t.Value.c, "Trees/" + t.Key + "_Canopy", 0.5, 0.028, "sways, fades near the hero");
        }
        One(k.trees["Tree_Fireleaf"].c, "Trees/Tree_TealDark_Canopy", 0.5, 0.028, "canopy secret cover");
        One(k.shadow, "Trees/Tree_Shadow", 0.5, 0.55, "soft shadow");
        foreach (var n in new[] { "Bush_Ember", "Bush_Thorn", "Bush_Ashfern" }) One(k.props[n], "Trees/" + n, 0.5, 0, "sways");
        One(Bush(0), "Trees/Bush_Leaf", 0.5, 0, "bush secret cover");

        foreach (var n in new[] { "Rock_Basalt_L", "Rock_Basalt_M", "Obsidian_Shard", "Obsidian_Spike", "Basalt_Pillar" }) One(k.props[n], "Props/" + n, 0.5, 0, "");
        One(RockCracked(), "Props/Rock_Cracked", 0.5, 0, "crack secret cover");
        One(RockRubble(), "Props/Rock_Rubble", 0.5, 0, "opened crack");
        One(Sparkle(), "Props/Sparkle", 0.5, 0.5, "secret hint");
        One(PortalFrame(), "Props/Portal_Frame", 0.5, 0, "");
        W(PortalSwirl(), "Props/Portal_Swirl", 6, 24, 30, 0.5, 0.5, "loop 10 fps");
        One(Signpost(), "Props/Signpost", 0.5, 0, "");
        One(Chest(false), "Props/Chest_Closed", 0.5, 0, "");
        One(Chest(true), "Props/Chest_Open", 0.5, 0, "");
        One(k.deckH, "Props/Bridge_Deck_H", 0, 0, "stone causeway; tile every 16 px");
        One(k.rail, "Props/Bridge_Rail_H", 0, 0, "tile every 16 px");
        One(k.deckV, "Props/Bridge_Deck_V", 0.5, 0, "stone causeway; tile every 16 px, centred");
        var px = new Img(1, 1); px.Set(0, 0, Wht); One(px, "Props/Px_White", 0.5, 0.5, "particles");
        var fps = new Dictionary<string, int> { { "Ember_Moth", 6 }, { "Lava_Bubble", 6 }, { "Lava_Glint", 5 }, { "Ember_Float", 6 }, { "Salamander", 4 }, { "Smoke_Puff", 5 } };
        foreach (var a in k.anim)
        {
            bool mid = Ground(a.Key);
            W(a.Value.sheet, "Props/" + a.Key, a.Value.frames, a.Value.fw, a.Value.sheet.h, 0.5, mid ? 0.5 : 0, "loop " + fps[a.Key] + " fps");
        }

        foreach (var n in new[] { "Ancient_Emberwood", "Old_Forge", "Fallen_Golem", "Ash_Shrine", "Smoke_Vent" }) One(k.props[n], "Landmarks/" + n, 0.5, 0, "");

        File.WriteAllText(ResDir + "Volcanic_ArtKit_Manifest.txt", string.Join("\n", rows) + "\n");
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
        UnityEditor.AssetDatabase.ImportAsset("Assets/Resources/World/OutdoorMaps/Volcanic_ArtKit_Manifest.txt", UnityEditor.ImportAssetOptions.ForceUpdate);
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
