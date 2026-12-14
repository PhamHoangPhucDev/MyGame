using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

// Tropical Field v2 art kit, drawn from scratch (no Camp recolour).
// unity command script run --file Docs/WorldArt/Tropical/tools/TropicalKitV2.cs --entry TropicalKitV2.Candidate --args '[1500,1760]'
// Style lock (matches the approved village): clean flat ground with a few deliberate details, no per-pixel noise;
// props carry a 1 px dark coloured outline and 3-4 flat tones lit from the top-left; hue-shifted palette
// (shadows lean teal/blue, highlights lean yellow). Life comes from animated props: surf, butterflies, crabs, glints.
public static class TropicalKitV2
{
    const string Root = "D:/My Doc You/Game01/My project/";
    static readonly Color32 Clear = new Color32(0, 0, 0, 0);
    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);

    // ---------- palette ----------
    static readonly Color32 Gd = C(46, 116, 72), Gm = C(86, 162, 74), Gl = C(124, 190, 82), Gh = C(176, 218, 98);
    static readonly Color32 Hd = C(38, 96, 68), Hm = C(62, 134, 72), Hl = C(90, 160, 78);
    static readonly Color32 Fd = C(30, 74, 60), Fm = C(44, 100, 66), Fl = C(66, 124, 70);
    static readonly Color32 Ld = C(124, 80, 56), Lm = C(170, 118, 76), Ll = C(198, 150, 98), Lh = C(222, 186, 128);
    static readonly Color32 Sd = C(212, 176, 116), Sm = C(236, 210, 148), Sl = C(248, 232, 182), Sh = C(255, 248, 222), Wet = C(196, 158, 106);
    static readonly Color32 Qd = C(50, 160, 180), Qm = C(78, 194, 200), Ql = C(128, 224, 216), Qh = C(222, 250, 242);
    static readonly Color32 Bd = C(28, 88, 142), Bm = C(38, 116, 168), Bl = C(66, 152, 198), Bh = C(156, 216, 238);
    static readonly Color32 OGreen = C(20, 46, 40), OWood = C(52, 30, 26), ORock = C(40, 42, 52), ORed = C(96, 26, 34);
    static readonly Color32 Td = C(94, 58, 40), Tm = C(134, 88, 56), Tl = C(170, 122, 78), Th = C(204, 160, 108);
    static readonly Color32 Pd = C(28, 98, 66), Pm = C(50, 140, 72), Pl = C(94, 182, 78), Ph = C(160, 216, 94);
    static readonly Color32 Kd = C(24, 80, 66), Km = C(38, 114, 76), Kl = C(72, 154, 84), Kh = C(130, 196, 98);
    static readonly Color32 Rd = C(80, 86, 94), Rm = C(118, 124, 126), Rl = C(158, 162, 154), Rh = C(200, 202, 186);
    static readonly Color32 Moss = C(96, 156, 72), MossL = C(142, 192, 86);
    static readonly Color32 Red = C(228, 62, 72), RedD = C(160, 36, 54), Pink = C(246, 132, 164), Yel = C(252, 214, 88), Wht = C(250, 246, 232);
    static readonly Color32 Org = C(244, 146, 62), OrgD = C(196, 92, 40), Blue = C(84, 156, 240), BlueD = C(40, 90, 186), Coco = C(112, 74, 44);
    static readonly Color32 Shade = C(18, 44, 40, 92);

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
            Color32 b = kind == "grass" ? Gm : kind == "dark" ? Hm : kind == "forest" ? Fm : kind == "dirt" ? Lm : kind == "sand" ? Sm : kind == "shallow" ? Qm : Bm;
            for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) img.Set(ox + x, y, b);
            int vv = v;
            int Rx(int k, int lo, int hi) => lo + (int)(H(vv, k, kind.Length * 7 + 1) * (hi - lo));
            switch (kind)
            {
                case "grass":
                    if (v == 2) img.Set(ox + Rx(0, 2, 14), Rx(9, 2, 14), Gd);
                    if (v == 1) for (int k = 0; k < 3; k++) img.Set(ox + Rx(k + 20, 1, 15), Rx(k + 30, 1, 15), Gl);
                    if (v == 3) { int fx = ox + Rx(40, 3, 12), fy = Rx(41, 3, 8); img.Set(fx, fy, Yel); img.Set(fx - 1, fy, Wht); img.Set(fx + 1, fy, Wht); img.Set(fx, fy - 1, Wht); img.Set(fx, fy + 1, Gd); }
                    break;
                case "dark":
                    for (int k = 0; k < 1 + v % 2; k++) Tuft(img, ox + Rx(k, 1, 10), Rx(k + 9, 5, 14), Hd, Hl, Gl);
                    break;
                case "forest":
                    for (int k = 0; k < 3; k++) { int x = ox + Rx(k, 1, 14), y = Rx(k + 9, 1, 14); img.Set(x, y, Fl); img.Set(x + 1, y, Fd); }
                    if (v == 2) { int x = ox + Rx(50, 2, 12), y = Rx(51, 3, 12); img.Set(x, y, OrgD); img.Set(x + 1, y, Org); img.Set(x + 1, y + 1, OrgD); }
                    break;
                case "dirt":
                    for (int k = 0; k < 2 + v % 2; k++) { int x = ox + Rx(k, 1, 13), y = Rx(k + 9, 2, 14); img.Set(x, y, Ll); img.Set(x + 1, y, Lh); img.Set(x, y + 1, Ld); img.Set(x + 1, y + 1, Ld); }
                    if (v == 3) { int x = ox + Rx(60, 2, 9), y = Rx(61, 4, 12); for (int t = 0; t < 4; t++) img.Set(x + t, y + (t > 1 ? 1 : 0), Ld); }
                    break;
                case "sand":
                    for (int k = 0; k < 1 + v % 2; k++) { int x = ox + Rx(k, 1, 10), y = Rx(k + 9, 3, 14); for (int t = 0; t < 5; t++) img.Set(x + t, y - (t == 2 ? 1 : 0), Sl); img.Set(x + 1, y + 1, Sd); img.Set(x + 3, y + 1, Sd); }
                    img.Set(ox + Rx(70, 1, 15), Rx(71, 1, 15), Sh);
                    if (v == 2) img.Set(ox + Rx(72, 2, 14), Rx(73, 2, 14), Sd);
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
    static Img Frond(double ang, double len, int kx, int ky, bool back)
    {
        var img = new Img(80, 72);
        Color32 rib = back ? Pm : Ph, up = back ? Pm : Pl, dn = back ? Pd : Pm;
        double px = kx, py = ky;
        for (int st = 0; st <= len; st++)
        {
            double f = st / len;
            double x = kx + Math.Cos(ang) * st * 1.15, y = ky + Math.Sin(ang) * st * 0.78 + f * f * 12;
            double tx = Math.Cos(ang) * 1.15, ty = Math.Sin(ang) * 0.78 + 2 * f * 12 / len;
            double tl = Math.Sqrt(tx * tx + ty * ty); tx /= tl; ty /= tl;
            int leaf = (int)Math.Round(Math.Sin(Math.PI * Math.Min(1, f * 1.15 + 0.08)) * 5);
            if (st % 2 == 0 && st > 2)
                for (int side = -1; side <= 1; side += 2)
                {
                    double lx = -ty * side * 0.85 + tx * 0.5, ly = tx * side * 0.85 + ty * 0.5 + 0.35;
                    for (int l = 1; l <= leaf; l++) img.Set((int)Math.Round(x + lx * l), (int)Math.Round(y + ly * l), side < 0 ? up : dn);
                }
            Line(img, px, py, x, y, f < 0.75 ? rib : up);
            px = x; py = y;
        }
        return img;
    }

    static void Palm(int seed, int lean, int height, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        int len = height, kx = 40;
        for (int t = 0; t <= len; t++)
        {
            double f = t / (double)len;
            int cx = (int)Math.Round(40 + lean * f * f), y = 70 - t, half = f < 0.25 ? 3 : 2;
            for (int dx = -half; dx <= half; dx++)
            {
                var c = dx <= -half + 1 ? Tl : dx >= half ? Td : Tm;
                if (t % 3 == 0) c = dx <= -half + 1 ? Tm : Td;
                if (dx == -half + 1 && t % 3 == 1) c = Th;
                trunk.Set(cx + dx, y, c);
            }
            if (t == len) kx = cx;
        }
        for (int dx = -5; dx <= 5; dx++) trunk.Set(40 + dx, 71, Math.Abs(dx) > 3 ? Td : Tm);
        Outline(trunk, OWood);
        int ky = 70 - len;
        double[] backs = { -2.55, -1.95, -1.2, -0.6 };
        for (int i = 0; i < backs.Length; i++) canopy.Blit(Frond(backs[i] + (H(seed, i, 7) - 0.5) * 0.2, 20 + H(seed, i, 8) * 6, kx, ky, true), 0, 0);
        double[] fr = { -2.95, 2.6, 0.55, 0.05, 1.6 };
        for (int i = 0; i < fr.Length; i++)
        {
            double a = fr[i] + (H(seed, i, 9) - 0.5) * 0.25;
            double l = i == 4 ? 12 : 22 + H(seed, i, 10) * 8;
            canopy.Blit(Frond(a, l, kx, ky, false), 0, 0);
        }
        Oval(canopy, kx - 1.5, ky + 2.5, 2, 2, (dx, dy, q) => Ball(dx, dy, Coco, Coco, Tl, Th));
        Oval(canopy, kx + 2, ky + 3, 2, 2, (dx, dy, q) => Ball(dx, dy, Coco, Coco, Tm, Tl));
        Outline(canopy, OGreen);
    }

    static void Broadleaf(int seed, int style, out Img trunk, out Img canopy)
    {
        // style 0 jungle tree, 1 banyan fig with aerial roots, 2 frangipani with blossoms
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        int top = style == 1 ? 34 : 38;
        for (int y = top; y < 71; y++)
        {
            int half = (style == 2 ? 2 : 3) + (y > 64 ? (y - 64) / 2 : 0);
            for (int dx = -half; dx <= half; dx++) trunk.Set(40 + dx, y, dx <= -half + 1 ? Tl : dx >= half ? Td : Tm);
        }
        if (style != 2)
            for (int r = 0; r < 2; r++) { int dir = r == 0 ? -1 : 1; for (int t = 0; t < 5; t++) { trunk.Set(40 + dir * (4 + t), 70 - (t < 2 ? 1 : 0), Tm); trunk.Set(40 + dir * (4 + t), 71, Td); } }
        if (style == 2) { Line(trunk, 40, 44, 32, 34, Tm); Line(trunk, 41, 44, 49, 33, Tm); Line(trunk, 39, 45, 31, 35, Tl); }
        Outline(trunk, OWood);

        Color32 d = Kd, m = Km, l = Kl, h = Kh;
        if (style == 2) { d = C(36, 102, 66); m = C(62, 140, 74); l = C(104, 178, 84); h = C(160, 212, 100); }
        int cx = 40, cy = style == 1 ? 24 : 26, rx = style == 1 ? 33 : style == 2 ? 24 : 27, ry = style == 1 ? 17 : style == 2 ? 15 : 19;
        var lobes = new List<(double x, double y, double r)>();
        int n = style == 1 ? 16 : 12;
        for (int k = 0; k < n; k++)
        {
            double a = H(k, seed, 9) * Math.PI * 2, r = 0.25 + 0.75 * Math.Sqrt(H(k, seed, 10));
            lobes.Add((cx + Math.Cos(a) * r * (rx - 9), cy + Math.Sin(a) * r * (ry - 7), 8 + H(k, seed, 11) * 4));
        }
        lobes.Add((cx, cy - 2, 11));
        lobes.Sort((a, b) => a.y.CompareTo(b.y));
        foreach (var (lx, ly, lr) in lobes)
        {
            double llx = lx, lly = ly, llr = lr;
            Oval(canopy, lx, ly, lr, lr * 0.82, (dx, dy, q) =>
            {
                if (q > 0.78 && dy > 0.15) return d;
                var c = Ball(dx, dy, d, m, l, h);
                if (c.Equals(l) && H((int)(llx + dx * llr * 2), (int)(lly + dy * llr * 2), seed) > 0.93) return h;
                return c;
            });
        }
        var notch = new List<int>();
        for (int y = 0; y < 72; y++)
        for (int x = 0; x < 80; x++)
            if (canopy.On(x, y) && (!canopy.On(x, y - 1) || !canopy.On(x - 1, y) || !canopy.On(x + 1, y)) && H(x, y, seed + 5) < 0.22) notch.Add(y * 80 + x);
        foreach (int i in notch) canopy.p[i] = Clear;
        if (style == 1)
            for (int i = 0; i < 8; i += 2)
            {
                int x = cx - 28 + i * 8 + (int)(H(i, seed, 15) * 3), y0 = cy + 8 + (int)(H(i, seed, 17) * 5), len = 4 + (int)(H(i, seed, 16) * 7);
                for (int t = 0; t < len; t++) canopy.Set(x + (t > len / 2 ? 1 : 0), y0 + t, t % 4 == 3 ? Td : Tm);
            }
        if (style == 2)
            for (int k = 0; k < 9; k++)
            {
                int x = cx - 18 + (int)(H(k, seed, 20) * 36), y = cy - 10 + (int)(H(k, seed, 21) * 18);
                if (!canopy.On(x, y)) continue;
                canopy.Set(x, y, Yel); canopy.Set(x - 1, y, Wht); canopy.Set(x + 1, y, Wht); canopy.Set(x, y - 1, Wht); canopy.Set(x, y + 1, Pink);
            }
        if (style == 0)
        {
            int x = cx + 14, y = cy - 9;
            canopy.Set(x, y, Red); canopy.Set(x, y + 1, Red); canopy.Set(x + 1, y + 1, RedD); canopy.Set(x, y + 2, Blue); canopy.Set(x + 1, y + 2, Yel); canopy.Set(x - 1, y, Yel); canopy.Set(x, y + 3, BlueD);
            for (int k = 0; k < 4; k++) { int fx = cx - 16 + k * 9, fy = cy + 2 + (k % 2) * 5; if (canopy.On(fx, fy)) { canopy.Set(fx, fy, Org); canopy.Set(fx + 1, fy, Yel); } }
        }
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
        if (kind == 0)
        {
            double[] ang = { 3.0, 2.55, 2.1, 1.75, 1.4, 1.05, 0.6, 0.15 };
            for (int i = 0; i < ang.Length; i++)
            {
                double a = Math.PI - ang[i], len = 12 + H(i, 3, 4) * 4;
                for (int t = 0; t <= len; t++)
                {
                    double f = t / len, x = 18 + Math.Cos(a) * t * 1.1, y = 24 - Math.Sin(a) * t * 0.95 + f * f * 6;
                    img.Set((int)x, (int)y, f < 0.7 ? Ph : Pl);
                    if (t % 2 == 0 && t > 1) { img.Set((int)x - 1, (int)y + 1, Pm); img.Set((int)x + 1, (int)y + 1, Pd); }
                }
            }
        }
        else if (kind == 1)
        {
            (double x, double y, double r)[] lobes = { (11, 15, 7), (24, 14, 7), (18, 10, 7), (17, 18, 8), (8, 19, 5), (28, 19, 5) };
            foreach (var (x, y, r) in lobes) Oval(img, x, y, r, r * 0.8, (dx, dy, q) => q > 0.75 && dy > 0.2 ? Kd : Ball(dx, dy, Kd, Km, Kl, Kh));
            foreach (var (x, y) in new[] { (10, 11), (22, 9), (16, 16), (27, 15), (7, 18) })
            {
                img.Set(x, y, Yel); img.Set(x - 1, y, Red); img.Set(x + 1, y, Red); img.Set(x, y - 1, Pink); img.Set(x, y + 1, RedD);
                img.Set(x - 1, y - 1, Red); img.Set(x + 1, y + 1, RedD);
            }
        }
        else if (kind == 2)
        {
            double[] ang = { -2.6, -2.0, -1.55, -1.1, -0.5 };
            foreach (double a0 in ang)
            {
                double lx = 18 + Math.Cos(a0) * 9, ly = 21 + Math.Sin(a0) * 9;
                Line(img, 18, 24, lx, ly, Km);
                Oval(img, lx, ly, 6, 4.5, (dx, dy, q) =>
                {
                    double ang2 = Math.Atan2(dy, dx);
                    if (q > 0.35 && Math.Abs(Math.Sin(ang2 * 3)) < 0.12) return Clear;
                    return Ball(dx, dy, Kd, Km, Kl, Kh);
                });
                Line(img, lx - Math.Cos(a0) * 4, ly - Math.Sin(a0) * 3, lx + Math.Cos(a0) * 4, ly + Math.Sin(a0) * 3, Kd);
            }
        }
        else
        {
            for (int i = 0; i < 9; i++)
            {
                int x = 7 + i * 3 + (int)(H(i, 1, 2) * 2), hgt = 12 + (int)(H(i, 2, 2) * 9), lean = i % 3 - 1;
                for (int t = 0; t < hgt; t++) img.Set(x + (t > hgt * 2 / 3 ? lean : 0), 25 - t, t % 5 == 0 ? Pm : Pl);
                if (i % 2 == 0) { int tx = x + lean, ty = 25 - hgt; for (int k = 0; k < 4; k++) { img.Set(tx, ty + k, k == 0 ? Tl : Tm); img.Set(tx + 1, ty + k, Td); } }
            }
            for (int i = 0; i < 5; i++) Line(img, 18, 25, 18 + (i - 2) * 6, 17 + Math.Abs(i - 2) * 2, Pm);
        }
        Outline(img, OGreen);
        return img;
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
        Oval(img, cx - 2, cy - ry * 0.7, rx * 0.55, 2.2, (dx, dy, q) => dy < 0 ? MossL : Moss);
        for (int i = 0; i < img.p.Length; i++) if (cap.p[i].a == 0) img.p[i] = Clear;
        Line(img, cx + 2, cy - 1, cx + 5, cy + 3, Rd);
        Outline(img, ORock);
        foreach (int gx in new[] { 2, w - 7 }) Tuft(img, gx, h - 1, Gd, Gm, Gl);
        return img;
    }

    static Img Menhir()
    {
        var img = new Img(18, 30);
        for (int y = 3; y < 29; y++)
        {
            int half = y < 6 ? 3 + (y - 3) : 6;
            for (int dx = -half; dx < half; dx++)
            {
                var c = dx < -half + 2 ? Rl : dx >= half - 2 ? Rd : Rm;
                if (y < 6 && dx < 0) c = Rh;
                img.Set(9 + dx, y, c);
            }
        }
        var glow = C(120, 236, 180);
        foreach (var (x, y) in new[] { (8, 12), (9, 12), (10, 13), (10, 14), (9, 15), (8, 15), (7, 14), (7, 13), (8, 17), (9, 18), (10, 18) }) img.Set(x, y, glow);
        Oval(img, 7, 7, 3, 2, (dx, dy, q) => dy < 0 ? MossL : Moss);
        Outline(img, ORock);
        Tuft(img, 1, 29, Gd, Gm, Gl); Tuft(img, 12, 29, Gd, Gm, Gl);
        return img;
    }

    static Img Tiki()
    {
        var img = new Img(16, 34);
        for (int y = 2; y < 33; y++)
            for (int dx = -4; dx < 4; dx++) img.Set(8 + dx, y, dx < -2 ? Tl : dx >= 2 ? Td : Tm);
        foreach (int fy in new[] { 5, 18 })
        {
            for (int dx = -4; dx < 4; dx++) img.Set(8 + dx, fy, Td);
            img.Set(6, fy + 2, Wht); img.Set(10, fy + 2, Wht); img.Set(6, fy + 3, OWood); img.Set(10, fy + 3, OWood);
            for (int dx = -3; dx < 3; dx++) { img.Set(8 + dx, fy + 6, OWood); img.Set(8 + dx, fy + 7, dx % 2 == 0 ? Wht : OWood); }
            img.Set(8, fy + 4, Th);
        }
        img.Set(3, 3, Red); img.Set(12, 3, Red); img.Set(2, 2, Yel); img.Set(13, 2, Yel);
        Outline(img, OWood);
        Tuft(img, 0, 33, Gd, Gm, Gl); Tuft(img, 11, 33, Gd, Gm, Gl);
        return img;
    }

    // ---------- flat decor sheet: 12 frames of 16×16, pivot (0.5, 0), baked into the ground ----------
    static Img Flats()
    {
        var img = new Img(256, 16);
        var frames = new List<Img>();
        Color32[] pet = { Wht, Yel, Pink };
        for (int f = 0; f < 3; f++)
        {
            var t = new Img(16, 16);
            foreach (var (x, y) in new[] { (4, 8), (10, 6), (8, 11), (12, 12) })
            {
                t.Set(x, y + 2, Gd); t.Set(x - 1, y + 2, Gd);
                t.Set(x, y, f == 1 ? OrgD : Yel); t.Set(x - 1, y, pet[f]); t.Set(x + 1, y, pet[f]); t.Set(x, y - 1, pet[f]); t.Set(x, y + 1, pet[f]);
            }
            frames.Add(t);
        }
        { var t = new Img(16, 16); foreach (var (x, y) in new[] { (5, 9), (9, 11), (8, 7) }) { t.Set(x, y, Gl); t.Set(x + 1, y, Gl); t.Set(x, y + 1, Gd); t.Set(x + 1, y - 1, Gh); t.Set(x - 1, y, Gl); } frames.Add(t); }
        { var t = new Img(16, 16); foreach (var (x, y) in new[] { (4, 11), (9, 12), (11, 9) }) Oval(t, x, y, 1.6, 1.2, (dx, dy, q) => Ball(dx, dy, Rd, Rm, Rl, Rh)); Outline(t, ORock); frames.Add(t); }
        { var t = new Img(16, 16); Oval(t, 8, 11, 3.5, 2.5, (dx, dy, q) => ((int)((dx + 1) * 4) % 2 == 0) ? Wht : Pink); Outline(t, C(150, 96, 100)); frames.Add(t); }
        { var t = new Img(16, 16); foreach (var (dx, dy) in new[] { (0, 0), (0, -1), (0, -2), (-1, 1), (-2, 2), (1, 1), (2, 2), (-1, -1), (-2, -1), (1, -1), (2, -1), (-3, -1), (3, -1) }) t.Set(8 + dx, 11 + dy, dy < 0 && dx < 1 ? Org : OrgD); Outline(t, C(120, 50, 30)); frames.Add(t); }
        { var t = new Img(16, 16); for (int x = 2; x < 14; x++) { int y = 11 + (x > 9 ? -1 : 0); t.Set(x, y, Th); t.Set(x, y + 1, Tl); } t.Set(5, 10, Tl); Outline(t, OWood); frames.Add(t); }
        { var t = new Img(16, 16); Oval(t, 7, 11, 2.2, 2, (dx, dy, q) => Ball(dx, dy, Coco, Coco, Tm, Tl)); Oval(t, 10, 12, 2, 1.8, (dx, dy, q) => Ball(dx, dy, Coco, Coco, Tm, Tl)); Outline(t, OWood); frames.Add(t); }
        { var t = new Img(16, 16); foreach (var (x, y) in new[] { (4, 9), (10, 12), (12, 7) }) { t.Set(x, y, Wht); t.Set(x + 1, y, Wht); t.Set(x, y + 1, Wht); t.Set(x + 1, y + 1, Yel); t.Set(x - 1, y + 1, Pink); } frames.Add(t); }
        { var t = new Img(16, 16); Oval(t, 8, 10, 5, 3.5, (dx, dy, q) => Math.Abs(Math.Atan2(dy, dx) - 0.4) < 0.25 ? Clear : Ball(dx, dy, Kd, Km, Kl, Kh)); Outline(t, OGreen); frames.Add(t); }
        { var t = new Img(16, 16); Oval(t, 7, 11, 4, 3, (dx, dy, q) => Ball(dx, dy, Kd, Km, Kl, Kh)); Outline(t, OGreen); t.Set(9, 8, Pink); t.Set(10, 8, Wht); t.Set(9, 7, Pink); t.Set(8, 8, Pink); t.Set(9, 9, Yel); frames.Add(t); }
        { var t = new Img(16, 16); for (int s = -1; s <= 1; s += 2) for (int k = 0; k < 6; k++) { t.Set(8 + s * k, 12 - k / 2, Pl); if (k % 2 == 1) t.Set(8 + s * k, 13 - k / 2, Pm); } for (int k = 0; k < 6; k++) t.Set(8, 12 - k, k > 3 ? Ph : Pm); Outline(t, OGreen); frames.Add(t); }
        { var t = new Img(16, 16); foreach (var (x, y, r) in new[] { (6, 10, 2.2), (10, 12, 1.6) }) { Oval(t, x, y, r, r * 0.7, (dx, dy, q) => dy < -0.2 ? (dx < 0 ? Wht : Red) : Red); t.Set(x, y + 1, Wht); t.Set(x, y + 2, Sl); } Outline(t, ORed); frames.Add(t); }
        { var t = new Img(16, 16); Tuft(t, 2, 13, Gd, Gl, Gh); Tuft(t, 7, 12, Gd, Gl, Gh); Tuft(t, 5, 14, Gd, Gm, Gl); frames.Add(t); }
        { var t = new Img(16, 16); Oval(t, 8, 11, 6.5, 3.8, (dx, dy, q) => q > 0.7 && H((int)(dx * 9), (int)(dy * 9), 3) < 0.5 ? Clear : dy < -0.5 ? Ld : Lm); for (int k = 0; k < 3; k++) t.Set(5 + k * 3, 10 + k % 2, Ll); frames.Add(t); }
        for (int i = 0; i < frames.Count; i++) img.Blit(frames[i], i * 16, 0);
        return img;
    }

    // Worn ground under a monster camp: 3 frames of 32×20, irregular trodden earth with a broken grass edge.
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
                else if (H(x, y, f + 41) < 0.06) t.Set(x, y, Ll);
                else if (H(x, y, f + 42) < 0.04) t.Set(x, y, Ld);
            }
            Tuft(t, 3 + f * 4, 9, Gd, Gm, Gl);
            img.Blit(t, f * 32, 0);
        }
        return img;
    }

    // ---------- animated life (frames side by side) ----------
    static Img Butterfly(Color32 a, Color32 b)
    {
        var img = new Img(40, 10);
        int[] open = { 4, 2, 0, 2, 4 }, bob = { 0, -1, -1, 0, 1 };
        for (int f = 0; f < 5; f++)
        {
            int ox = f * 8 + 4, oy = 5 + bob[f], w = open[f];
            for (int s = -1; s <= 1; s += 2)
                for (int k = 1; k <= Math.Max(1, w); k++)
                {
                    img.Set(ox + s * k, oy - 1, k == w ? b : a); img.Set(ox + s * k, oy, a);
                    if (k < w) img.Set(ox + s * k, oy - 2, a);
                    if (k < w - 1) img.Set(ox + s * k, oy + 1, b);
                }
            img.Set(ox, oy - 1, OWood); img.Set(ox, oy, OWood); img.Set(ox, oy + 1, OWood);
        }
        return img;
    }

    static Img Crab()
    {
        var img = new Img(48, 10);
        for (int f = 0; f < 4; f++)
        {
            var t = new Img(12, 10);
            int sx = f % 2 == 0 ? 0 : 1, claw = f < 2 ? 0 : 1;
            Oval(t, 5.5 + sx, 6, 3.5, 2.5, (dx, dy, q) => Ball(dx, dy, RedD, Red, Red, Org));
            t.Set(4 + sx, 3, Wht); t.Set(7 + sx, 3, Wht); t.Set(4 + sx, 2, OWood); t.Set(7 + sx, 2, OWood);
            t.Set(1 + sx, 4 - claw, Red); t.Set(2 + sx, 4 - claw, Red); t.Set(9 + sx, 4 - claw, Red); t.Set(10 + sx, 4 - claw, Red);
            for (int l = 0; l < 3; l++) { t.Set(2 + sx + (l + f) % 2, 7 + l / 2, RedD); t.Set(9 + sx - (l + f) % 2, 7 + l / 2, RedD); }
            Outline(t, ORed);
            img.Blit(t, f * 12, 0);
        }
        return img;
    }

    static Img Foam(bool vertical)
    {
        int fw = vertical ? 8 : 32, fh = vertical ? 32 : 8;
        var img = new Img(fw * 6, fh);
        for (int f = 0; f < 6; f++)
        {
            double reach = Math.Sin(f / 6.0 * Math.PI * 2);
            for (int s = 0; s < 32; s++)
            {
                double off = 3 + reach * 2 + Math.Sin(s * 0.45 + f) * 0.8;
                bool gap = H(s, f, 77) < 0.15;
                int a = (int)Math.Round(off);
                int ff = f;
                void P(int along, int across, Color32 col) { if (vertical) img.Set(ff * fw + across, along, col); else img.Set(ff * fw + along, across, col); }
                P(s, a, gap ? Ql : Qh);
                if (!gap && s % 3 != 0) P(s, a + 1, Ql);
                if (reach < 0 && s % 4 == 1) P(s, a + 3, Ql);
            }
        }
        return img;
    }

    static Img Glint()
    {
        var img = new Img(28, 5);
        int[] size = { 0, 1, 2, 1 };
        for (int f = 0; f < 4; f++)
        {
            int cx = f * 7 + 3, s = size[f];
            if (s == 0) { img.Set(cx, 2, Ql); continue; }
            img.Set(cx, 2, Qh);
            for (int k = 1; k <= s; k++) { img.Set(cx - k, 2, Ql); img.Set(cx + k, 2, Ql); img.Set(cx, 2 - k, Ql); img.Set(cx, 2 + k, Ql); }
        }
        return img;
    }

    // ---------- landmark: ruined temple, 150×110, pivot (0.5, 0) ----------
    static Img Temple()
    {
        var img = new Img(150, 110);
        Color32 Brick(int x, int y)
        {
            int bx = (x + (y / 7 % 2) * 6) % 12, by = y % 7;
            if (by == 6 || bx == 11) return Rd;
            if (by == 0) return Rl;
            return Rm;
        }
        void Block(int x0, int y0, int x1, int y1) { for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) img.Set(x, y, Brick(x, y)); }
        Block(8, 94, 141, 108); Block(20, 82, 129, 93); Block(34, 40, 115, 81); Block(28, 30, 121, 39);
        for (int y = 8; y < 30; y++) { int half = (y - 8) * 2 + 4; for (int x = 75 - half; x <= 75 + half - (y < 20 ? 18 : 0); x++) img.Set(x, y, Brick(x, y)); }
        for (int y = 54; y < 82; y++) for (int x = 62; x < 88; x++) img.Set(x, y, y < 57 || x < 64 ? C(46, 44, 54) : C(26, 26, 34));
        foreach (int cx in new[] { 16, 133 })
        {
            int top = cx < 70 ? 50 : 64;
            for (int y = top; y < 94; y++) for (int dx = -4; dx <= 4; dx++) img.Set(cx + dx, y, dx < -2 ? Rl : dx > 2 ? Rd : Rm);
        }
        for (int y = 100; y < 107; y++) for (int x = 128; x < 140; x++) img.Set(x, y, Brick(x + 3, y));
        Outline(img, ORock);
        foreach (var (x0, y0, x1) in new[] { (28, 30, 70), (90, 30, 121), (20, 82, 60), (100, 82, 129), (8, 94, 40) })
            for (int x = x0; x <= x1; x++) { if (H(x, y0, 3) < 0.7) img.Set(x, y0, MossL); if (H(x, y0, 4) < 0.45) img.Set(x, y0 + 1, Moss); }
        for (int v = 0; v < 8; v++)
        {
            int x = 36 + v * 11 + (int)(H(v, 0, 9) * 4), len = 8 + (int)(H(v, 1, 9) * 24);
            for (int t = 0; t < len; t++) { img.Set(x, 31 + t, Pm); if (t % 4 == 2) { img.Set(x - 1, 31 + t, Pl); img.Set(x + 1, 32 + t, Pd); } }
        }
        foreach (var (x, y) in new[] { (70, 64), (78, 70), (74, 76), (82, 60) }) img.Set(x, y, C(150, 240, 190));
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
        foreach (var n in new[] { "grass", "dark", "forest", "dirt", "sand", "shallow", "deep" }) k.fills[n] = Fill(n);
        k.duals.Add((Dual("dark", Clear, Clear, Clear, Clear, 105), s => s == "Dark" || s == "Forest"));
        k.duals.Add((Dual("forest", Clear, Clear, Clear, Clear, 106), s => s == "Forest"));
        k.duals.Add((Dual("dirt", Ld, Clear, Clear, Clear, 104), s => s == "Dirt"));
        k.duals.Add((Dual("sand", Sd, Clear, Gd, Clear, 101), s => s == "Sand"));
        k.duals.Add((Dual("shallow", Qh, Ql, Wet, Clear, 102, true), s => s == "Shallow" || s == "Water"));
        k.duals.Add((Dual("deep", Bl, Clear, Clear, Clear, 103), s => s == "Deep"));
        Palm(1, 6, 46, out var a, out var b); k.trees["Palm_Tall"] = (a, b);
        Palm(2, -15, 40, out a, out b); k.trees["Palm_Bent"] = (a, b);
        Palm(3, 10, 30, out a, out b); Palm(4, -6, 44, out var a2, out var b2);
        var twinT = a2.Copy(); twinT.Blit(a, 6, 0); var twinC = b2.Copy(); twinC.Blit(b, 6, 0); k.trees["Palm_Twin"] = (twinT, twinC);
        Broadleaf(5, 0, out a, out b); k.trees["Tree_Jungle"] = (a, b);
        Broadleaf(6, 1, out a, out b); k.trees["Tree_Fig"] = (a, b);
        Broadleaf(7, 2, out a, out b); k.trees["Tree_Frangipani"] = (a, b);
        k.shadow = TreeShadow();
        k.props["Bush_Fern"] = Bush(0); k.props["Bush_Hibiscus"] = Bush(1); k.props["Bush_Monstera"] = Bush(2); k.props["Bush_Reeds"] = Bush(3);
        k.props["Rock_Mossy_L"] = Rock(0); k.props["Rock_Mossy_M"] = Rock(1);
        k.props["Menhir"] = Menhir(); k.props["Tiki_Totem"] = Tiki(); k.props["Temple_Ruin"] = Temple();
        k.anim["Butterfly_Orange"] = (Butterfly(Org, Yel), 5, 8);
        k.anim["Butterfly_Blue"] = (Butterfly(Blue, Wht), 5, 8);
        k.anim["Crab"] = (Crab(), 4, 12);
        k.anim["Shore_Foam"] = (Foam(false), 6, 32);
        k.anim["Shore_FoamV"] = (Foam(true), 6, 8);
        k.anim["Water_Glint"] = (Glint(), 4, 7);
        k.flats = Flats();
        k.flatSheets["Flats"] = (k.flats, 16);
        k.flatSheets["Worn"] = (Worn(), 32);
        k.mobs["Dryad"] = MobFrames("Dryad_Dryad_Sheet");
        k.mobs["Satyr"] = MobFrames("Satyr_Satyr_Sheet");
        k.mobs["Dryad Rider"] = MobFrames("DryadRider_DryadRider_Sheet");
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

    static bool Ground(string s) => s.StartsWith("Shore_Foam") || s == "Water_Glint";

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
        if (!GameplayPrototype.CampMap.BakeStats("Tropical", null, out var st)) return "bake refused";
        string text = Resources.Load<TextAsset>("World/OutdoorMaps/Tropical_Layout").text;
        const int sw = 480, sh = 270; // one in-game screen
        var frames = new List<Img>();
        for (int f = 0; f < 8; f++) frames.Add(Scene(k, st, text, wx0, wy0, sw, sh, f));
        string dir = Root + "Docs/WorldArt/Tropical/";
        frames[0].Save(dir + "v2_candidate_scene.png", 3);
        Scene(k, st, text, jx0, jy0, sw, sh, 0).Save(dir + "v2_candidate_jungle.png", 3);
        Gif.Write(dir + "v2_candidate_scene.gif", frames, 2, 14);

        var sheet = new Img(480, 200);
        for (int y = 0; y < sheet.h; y++) for (int x = 0; x < sheet.w; x++) sheet.Set(x, y, C(30, 36, 44));
        int sx = 4;
        foreach (var n in new[] { "grass", "dark", "forest", "dirt", "sand", "shallow", "deep" }) { sheet.Blit(k.fills[n], sx, 4); sx += 68; }
        sx = 4;
        for (int i = 2; i < k.duals.Count; i++) { sheet.Blit(k.duals[i].sheet, sx, 24); sx += 68; }
        sx = 280;
        foreach (var n in new[] { "Palm_Tall", "Palm_Bent" }) { sheet.Blit(k.shadow, sx + 14, 107); sheet.Blit(k.trees[n].t, sx, 46); sheet.Blit(k.trees[n].c, sx, 46); sx += 64; }
        sx = 2;
        foreach (var n in new[] { "Palm_Twin", "Tree_Jungle", "Tree_Fig", "Tree_Frangipani" }) { sheet.Blit(k.shadow, sx + 14, 177); sheet.Blit(k.trees[n].t, sx, 116); sheet.Blit(k.trees[n].c, sx, 116); sx += 78; }
        sx = 316;
        foreach (var n in new[] { "Bush_Fern", "Bush_Hibiscus", "Bush_Monstera", "Bush_Reeds" }) { sheet.Blit(k.props[n], sx, 116); sx += 40; }
        sheet.Blit(k.props["Rock_Mossy_L"], 316, 150); sheet.Blit(k.props["Rock_Mossy_M"], 352, 154);
        sheet.Blit(k.props["Menhir"], 384, 150); sheet.Blit(k.props["Tiki_Totem"], 408, 148);
        sheet.Blit(k.flats, 4, 92, 0, 0, 256, 16);
        int ay = 140;
        foreach (var n in new[] { "Butterfly_Orange", "Butterfly_Blue", "Crab", "Water_Glint" }) { var an = k.anim[n]; sheet.Blit(an.sheet, 430, ay, 0, 0, an.fw, an.sheet.h); ay += 12; }
        sheet.Blit(k.anim["Shore_Foam"].sheet, 316, 184, 0, 0, 96, 8);
        sheet.Save(dir + "v2_candidate_kit.png", 2);
        var temple = new Img(160, 116); for (int y = 0; y < 116; y++) for (int x = 0; x < 160; x++) temple.Set(x, y, Gm);
        temple.Blit(k.props["Temple_Ruin"], 5, 3);
        temple.Save(dir + "v2_candidate_temple.png", 3);
        return dir + "v2_candidate_scene.gif";
    }

    // ---------- cliff, waterfall, cave ----------
    // Cliff_Face: 6 columns of 16×56. Rows 0-5 jungle plateau, 6-8 grass lip, 9-51 sandstone face, 52-55 shadow on grass.
    static readonly Color32 Cs0 = C(110, 82, 66), Cs1 = C(150, 112, 82), Cs2 = C(182, 142, 100), Cs3 = C(210, 176, 128), CsD = C(76, 56, 50);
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
                else if (y == 6) c = Gl;
                else if (y == 7) c = H(gx, y, 4) < 0.5 ? Gm : Gl;
                else if (y == 8) c = H(gx, y, 5) < 0.55 ? Gd : Cs3;
                else if (y < 52)
                {
                    // horizontal strata with offset block joints, light on the upper edge of each band
                    int band = (y - 9) / 9, by = (y - 9) % 9, joint = (x + band * 7 + v * 5) % 16;
                    c = by == 0 ? Cs3 : by == 8 ? CsD : by < 3 ? Cs2 : by > 6 ? Cs0 : Cs1;
                    if (joint == 0 && by > 0 && by < 8) c = CsD;
                    if (joint == 1 && by > 0 && by < 8) c = Cs2;
                    if (y > 44) c = by == 0 ? Cs2 : Cs0;
                }
                else c = y == 52 ? OGreen : y == 53 ? Fd : Gd;
                img.Set(gx, y, c);
            }
            // moss tongues and a crack per variant
            int mx = 2 + (int)(H(v, 1, 6) * 10), ml = 3 + (int)(H(v, 2, 6) * 10);
            for (int t = 0; t < ml; t++) { img.Set(ox + mx, 9 + t, Moss); if (t < ml - 2) img.Set(ox + mx + 1, 9 + t, MossL); }
            int cx = 3 + (int)(H(v, 3, 6) * 10);
            for (int t = 0; t < 8; t++) img.Set(ox + cx + (t / 3) % 2, 24 + (int)(H(v, 4, 6) * 12) + t, CsD);
        }
        return img;
    }

    static Img Vine(int len)
    {
        var img = new Img(3, len);
        for (int y = 0; y < len; y++) { img.Set(1, y, y % 3 == 2 ? Pl : Pm); if (y % 4 == 1) img.Set(y % 8 < 4 ? 0 : 2, y, Pl); }
        img.Set(1, len - 1, Pink);
        return img;
    }

    static Img Waterfall()
    {
        var img = new Img(120, 48);
        for (int f = 0; f < 6; f++)
            for (int y = 0; y < 48; y++)
            for (int x = 0; x < 20; x++)
            {
                int lane = (x * 7 + (y + f * 8) / 3) % 11;
                Color32 c = x == 0 || x == 19 ? Qd : lane < 2 ? Qh : lane < 5 ? Ql : Qm;
                if ((x == 1 || x == 18) && (y + f * 8) % 6 < 2) c = Ql;
                img.Set(f * 20 + x, y, c);
            }
        return img;
    }

    static Img WaterfallFoam()
    {
        var img = new Img(112, 6);
        for (int f = 0; f < 4; f++)
            for (int x = 0; x < 28; x++)
            {
                int h = 2 + (int)Math.Round(1.5 + 1.5 * Math.Sin(x * 0.7 + f * 1.6));
                for (int y = 6 - h; y < 6; y++) img.Set(f * 28 + x, y, y == 6 - h ? Qh : y < 4 ? Wht : Ql);
            }
        return img;
    }

    static Img CaveMouth()
    {
        var img = new Img(40, 36);
        Oval(img, 20, 30, 18, 26, (dx, dy, q) => dy > 0.25 ? Clear : q > 0.72 ? (dx < 0 ? Cs2 : Cs0) : q > 0.55 ? CsD : C(22, 20, 28));
        for (int y = 0; y < 36; y++) for (int x = 0; x < 40; x++) if (y > 32) img.Set(x, y, Clear);
        Outline(img, OWood);
        for (int t = 0; t < 9; t++) { img.Set(9 + t % 2, 6 + t, Pm); img.Set(29 + t % 2, 8 + t, Pl); }
        return img;
    }

    // ---------- small ground pieces ----------
    static Img TallGrass()
    {
        var img = new Img(60, 9);
        for (int f = 0; f < 6; f++)
        {
            bool dark = f >= 3;
            int lean = f % 3 - 1;
            Color32 d = dark ? Hd : Gd, m = dark ? Hm : Gm, l = dark ? Hl : Gl, h = dark ? Gl : Gh;
            int[] bx = { 1, 3, 5, 7, 9 }, bh = { 5, 8, 6, 8, 4 };
            for (int b = 0; b < 5; b++)
                for (int t = 0; t < bh[b]; t++)
                {
                    int x = bx[b] + (t > bh[b] / 2 ? lean : 0) - 1 + f * 10;
                    img.Set(x, 8 - t, t == 0 ? d : t == bh[b] - 1 ? h : t > bh[b] / 2 ? l : m);
                }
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
        P(5, 1, 2, Hd); P(5, 2, 2, Hd);
        P(6, 0, 1, Org); P(6, 1, 1, OrgD);
        P(7, 2, 2, Gh); P(7, 1, 3, Gl);
        P(8, 1, 1, Wht); P(8, 2, 2, Wht); P(8, 2, 3, Gd);
        P(9, 1, 2, Gd); P(9, 2, 1, Gl);
        return img;
    }

    // ---------- portal, sign, chest, bridge ----------
    static Img PortalFrame()
    {
        var img = new Img(44, 46);
        Color32 S(int x, int y) => (y / 5 + x / 7) % 2 == 0 ? Rm : Rl;
        for (int y = 6; y < 46; y++) for (int x = 2; x < 10; x++) img.Set(x, y, x < 4 ? Rl : x > 7 ? Rd : S(x, y));
        for (int y = 6; y < 46; y++) for (int x = 34; x < 42; x++) img.Set(x, y, x < 36 ? Rl : x > 39 ? Rd : S(x, y));
        for (int y = 2; y < 10; y++) for (int x = 0; x < 44; x++) img.Set(x, y, y < 4 ? Rh : y > 7 ? Rd : S(x, y));
        Oval(img, 22, 4, 6, 4, (dx, dy, q) => q < 0.4 ? C(120, 236, 180) : Rl);
        Outline(img, ORock);
        for (int t = 0; t < 22; t++) { img.Set(3 + (t / 4) % 2, 10 + t, Pm); if (t % 4 == 1) img.Set(5, 10 + t, Pl); }
        for (int t = 0; t < 14; t++) { img.Set(40 - (t / 4) % 2, 10 + t, Pm); if (t % 4 == 3) img.Set(38, 10 + t, Pl); }
        foreach (var (x, y) in new[] { (12, 2), (30, 3), (20, 1) }) { img.Set(x, y, Pink); img.Set(x + 1, y, Yel); }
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
                Color32 c = r > 0.9 ? Qd : s > 0.6 ? Qh : s > 0 ? Ql : s > -0.6 ? Qm : C(40, 130, 150);
                img.Set(f * 24 + x, y, c);
            }
        return img;
    }

    static Img Signpost()
    {
        var img = new Img(24, 30);
        for (int y = 8; y < 30; y++) { img.Set(11, y, Tl); img.Set(12, y, Tm); img.Set(13, y, Td); }
        for (int y = 3; y < 12; y++) for (int x = 1; x < 22; x++) img.Set(x + (y > 7 ? 0 : 0), y, y == 3 ? Th : y == 11 ? Td : Tl);
        img.Set(22, 6, Tl); img.Set(22, 7, Tl); img.Set(23, 7, Td); img.Set(22, 8, Tl);
        for (int x = 4; x < 18; x += 3) img.Set(x, 7, Td);
        Outline(img, OWood);
        img.Set(3, 2, Pink); img.Set(4, 2, Yel);
        Tuft(img, 7, 29, Gd, Gm, Gl);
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

    static Img BridgeDeck(bool hor)
    {
        var img = hor ? new Img(16, 19) : new Img(19, 16);
        for (int y = 0; y < img.h; y++)
        for (int x = 0; x < img.w; x++)
        {
            int plank = hor ? x % 8 : y % 8;
            int edge = hor ? y : x, len = hor ? img.h : img.w;
            Color32 c = plank == 0 ? Td : plank == 1 ? Th : plank < 5 ? Tl : Tm;
            if (edge == 0 || edge == len - 1) c = OWood;
            if (edge == len - 2) c = Td;
            img.Set(x, y, c);
        }
        return img;
    }

    static Img BridgeRail()
    {
        var img = new Img(16, 5);
        for (int x = 0; x < 16; x++) { img.Set(x, 0, OWood); img.Set(x, 1, Th); img.Set(x, 2, Tm); }
        for (int y = 1; y < 5; y++) { img.Set(2, y, Tm); img.Set(3, y, Td); }
        img.Set(2, 4, OWood); img.Set(3, 4, OWood);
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
        Oval(img, 18, 13, 12, 4, (dx, dy, q) => dy < 0 ? MossL : Moss);
        for (int i = 0; i < img.p.Length; i++) if (keep.p[i].a == 0) img.p[i] = Clear;
        int[] cr = { 24, 25, 24, 23, 24, 26, 27, 26, 25, 26, 27, 28, 27 };
        for (int t = 0; t < cr.Length; t++) { img.Set(cr[t], 12 + t * 2, C(30, 30, 38)); img.Set(cr[t], 13 + t * 2, C(30, 30, 38)); img.Set(cr[t] + 1, 13 + t * 2, Rd); }
        Outline(img, ORock);
        Tuft(img, 3, 39, Gd, Gm, Gl); Tuft(img, 38, 39, Gd, Gm, Gl);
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

    // ---------- more landmarks (original designs) ----------
    static readonly Color32 Thatch0 = C(150, 108, 54), Thatch1 = C(196, 150, 80), Thatch2 = C(226, 190, 112);
    static Img FishHut()
    {
        var img = new Img(80, 70);
        // stilts
        foreach (int x in new[] { 14, 30, 50, 66 }) for (int y = 44; y < 70; y++) { img.Set(x, y, Tm); img.Set(x + 1, y, Td); }
        // floor and walls
        for (int y = 40; y < 46; y++) for (int x = 8; x < 72; x++) img.Set(x, y, y == 40 ? Th : x % 6 == 0 ? Td : Tl);
        for (int y = 24; y < 40; y++) for (int x = 14; x < 66; x++) img.Set(x, y, x % 5 == 0 ? Tm : Tl);
        for (int y = 28; y < 40; y++) for (int x = 34; x < 46; x++) img.Set(x, y, C(40, 28, 24));
        for (int y = 28; y < 34; y++) for (int x = 20; x < 28; x++) img.Set(x, y, C(40, 28, 24));
        // thatched roof
        for (int y = 2; y < 26; y++)
        {
            int half = 6 + y * 2 - (y > 20 ? (y - 20) : 0);
            for (int x = 40 - half; x < 40 + half; x++)
            {
                int stripe = (x + y * 2) % 6;
                img.Set(x, y, y > 22 ? Thatch0 : stripe == 0 ? Thatch0 : stripe < 3 ? Thatch2 : Thatch1);
            }
        }
        for (int x = 0; x < 80; x++) if (img.On(x, 25) && x % 3 == 0) img.Set(x, 26, Thatch0);
        Outline(img, OWood);
        // nets and a fish drying line
        for (int x = 52; x < 64; x++) for (int y = 30; y < 38; y++) if ((x + y) % 3 == 0) img.Set(x, y, Wht);
        foreach (int x in new[] { 18, 23 }) { img.Set(x, 35, Bl); img.Set(x, 36, Bl); img.Set(x, 37, Bh); }
        return img;
    }

    static Img BoatWreck()
    {
        var img = new Img(64, 30);
        for (int y = 8; y < 26; y++)
        {
            double t = (y - 8) / 18.0;
            int half = (int)(28 - t * t * 16);
            for (int x = 32 - half; x < 32 + half; x++)
            {
                int plank = (y - 8) % 4;
                bool hole = x > 34 && x < 44 && y > 10 && y < 18;
                img.Set(x, y, hole ? C(40, 30, 26) : plank == 0 ? Td : plank == 1 ? Th : Tl);
            }
        }
        // broken mast and torn sail
        for (int y = 0; y < 12; y++) { img.Set(22, y, Tm); img.Set(23, y, Td); }
        for (int y = 1; y < 8; y++) for (int x = 24; x < 24 + (8 - y); x++) img.Set(x, y, (x + y) % 4 == 0 ? Sd : Sl);
        Outline(img, OWood);
        for (int x = 4; x < 60; x += 9) { img.Set(x, 27, Sd); img.Set(x + 1, 27, Sl); }
        foreach (var (x, y) in new[] { (14, 10), (48, 12) }) { img.Set(x, y, Moss); img.Set(x + 1, y, MossL); }
        return img;
    }

    static Img StoneIdol()
    {
        var img = new Img(40, 54);
        for (int y = 46; y < 54; y++) for (int x = 4; x < 36; x++) img.Set(x, y, y == 46 ? Rh : y > 51 ? Rd : Rm);
        // tall carved head: brow ridge, deep eyes, long nose, flat mouth
        for (int y = 4; y < 46; y++)
        {
            int half = y < 8 ? 9 + (y - 4) : 13 - (y > 38 ? (y - 38) / 2 : 0);
            for (int x = 20 - half; x < 20 + half; x++) img.Set(x, y, x < 20 - half + 3 ? Rl : x > 20 + half - 4 ? Rd : Rm);
        }
        for (int x = 9; x < 31; x++) { img.Set(x, 15, Rh); img.Set(x, 16, Rd); }
        foreach (int ex in new[] { 12, 24 }) for (int y = 17; y < 21; y++) for (int x = ex; x < ex + 5; x++) img.Set(x, y, C(28, 30, 38));
        img.Set(14, 18, C(120, 236, 180)); img.Set(26, 18, C(120, 236, 180));
        for (int y = 17; y < 32; y++) { img.Set(19, y, Rl); img.Set(21, y, Rd); }
        for (int x = 13; x < 28; x++) { img.Set(x, 36, Rd); img.Set(x, 37, Rh); }
        Outline(img, ORock);
        for (int t = 0; t < 16; t++) { img.Set(8 + (t / 4) % 2, 22 + t, Pm); if (t % 3 == 0) img.Set(10, 22 + t, Pl); }
        Oval(img, 16, 6, 8, 2.5, (dx, dy, q) => dy < 0 ? MossL : Moss);
        Tuft(img, 1, 53, Gd, Gm, Gl); Tuft(img, 33, 53, Gd, Gm, Gl);
        return img;
    }

    static Img LookoutTower()
    {
        var img = new Img(56, 96);
        // bamboo legs with cross braces
        foreach (int x in new[] { 10, 44 }) for (int y = 30; y < 96; y++) { img.Set(x, y, y % 10 == 0 ? Pd : Ph); img.Set(x + 1, y, Pl); img.Set(x + 2, y, Pm); }
        for (int t = 0; t < 34; t++) { img.Set(12 + t, 40 + t, Tm); img.Set(44 - t, 40 + t, Td); }
        // platform and rail
        for (int y = 26; y < 32; y++) for (int x = 4; x < 52; x++) img.Set(x, y, y == 26 ? Th : x % 5 == 0 ? Td : Tl);
        for (int x = 6; x < 50; x += 6) for (int y = 18; y < 26; y++) img.Set(x, y, Tm);
        for (int x = 4; x < 52; x++) img.Set(x, 18, Th);
        // thatched roof cone
        for (int y = 0; y < 16; y++) { int half = 4 + y * 2; for (int x = 28 - half; x < 28 + half; x++) img.Set(x, y, (x + y) % 5 == 0 ? Thatch0 : y > 13 ? Thatch0 : Thatch1); }
        Outline(img, OWood);
        img.Set(28, 0, Red); img.Set(29, 1, Red);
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
            string file = "Tropical/" + rel + ".png";
            img.Save(ResDir + file, 1);
            rows.Add(file + "," + img.w + "," + img.h + "," + frames + "," + fw + "," + fh + "," + F(px) + "," + F(py) + "," + note);
            assets.Add("Assets/Resources/World/OutdoorMaps/" + file);
        }
        void One(Img img, string rel, double px, double py, string note) => W(img, rel, 1, img.w, img.h, px, py, note);

        foreach (var (n, kind) in new[] { ("Grass", "grass"), ("Dark", "dark"), ("Forest", "forest"), ("Dirt", "dirt"), ("Water", "shallow"), ("Sand", "sand"), ("Shallow", "shallow"), ("Deep", "deep") })
            W(k.fills[kind], "Ground/Fill_" + n, 4, 16, 16, 0, 0, "4 variants, picked per cell");
        W(Dual("dark", Clear, Clear, Clear, Clear, 105, false, "grass"), "Ground/Dual_GrassToDark", 16, 16, 16, 0, 0, "full tiles; index TL+2TR+4BL+8BR");
        W(Dual("forest", Clear, Clear, Clear, Clear, 106), "Ground/Dual_DarkToForest_Overlay", 16, 16, 16, 0, 0, "overlay");
        W(Dual("dirt", Ld, Clear, Clear, Clear, 104), "Ground/Dual_GrassToDirt_Overlay", 16, 16, 16, 0, 0, "overlay");
        W(Dual("shallow", Qh, Ql, Wet, Clear, 107, true), "Ground/Dual_GrassToWater_Overlay", 16, 16, 16, 0, 0, "overlay");
        W(Dual("sand", Sd, Clear, Gd, Clear, 101), "Ground/Dual_GrassToSand_Overlay", 16, 16, 16, 0, 0, "overlay");
        W(Dual("shallow", Qh, Ql, Wet, Clear, 102, true), "Ground/Dual_GrassToShallow_Overlay", 16, 16, 16, 0, 0, "overlay; foam lip + wet sand band");
        W(Dual("deep", Bl, Clear, Clear, Clear, 103), "Ground/Dual_GrassToDeep_Overlay", 16, 16, 16, 0, 0, "overlay");
        W(TallGrass(), "Ground/TallGrass", 6, 10, 9, 0.5, 0, "0-2 light sway, 3-5 dark sway");
        W(Decals(), "Ground/Decals", 10, 4, 4, 0.5, 0, "baked specks");
        W(k.flats, "Ground/Flats", 16, 16, 16, 0.5, 0, "baked flat decor");
        W(k.flatSheets["Worn"].sheet, "Ground/Worn", 3, 32, 20, 0.5, 0, "baked worn earth under camps");

        W(CliffFace(), "Cliff/Cliff_Face", 6, 16, 56, 0, 0, "6 variants; rows 0-5 plateau; 6-8 grass lip; 52-55 shadow cast on grass");
        int[] vl = { 7, 11, 14, 17 };
        for (int i = 0; i < 4; i++) One(Vine(vl[i]), "Cliff/Vine_" + i, 0, 1, "hang from the lip");
        W(Waterfall(), "Cliff/Waterfall", 6, 20, 48, 0.5, 1, "loop 12 fps; tile vertically");
        W(WaterfallFoam(), "Cliff/Waterfall_Foam", 4, 28, 6, 0.5, 0, "loop 10 fps");
        One(CaveMouth(), "Cliff/Cave_Mouth", 0.5, 0, "sits on the cliff base");

        foreach (var t in k.trees)
        {
            One(t.Value.t, "Trees/" + t.Key + "_Trunk", 0.5, 0.028, "trunk; canopy shares the frame");
            One(t.Value.c, "Trees/" + t.Key + "_Canopy", 0.5, 0.028, "sways, fades near the hero");
        }
        One(k.trees["Tree_Jungle"].c, "Trees/Tree_TealDark_Canopy", 0.5, 0.028, "canopy secret cover");
        One(k.shadow, "Trees/Tree_Shadow", 0.5, 0.55, "soft shadow");
        foreach (var n in new[] { "Bush_Fern", "Bush_Hibiscus", "Bush_Monstera", "Bush_Reeds" }) One(k.props[n], "Trees/" + n, 0.5, 0, "sways");
        One(Bush(1), "Trees/Bush_Leaf", 0.5, 0, "bush secret cover");

        foreach (var n in new[] { "Rock_Mossy_L", "Rock_Mossy_M", "Menhir", "Tiki_Totem" }) One(k.props[n], "Props/" + n, 0.5, 0, "");
        One(RockCracked(), "Props/Rock_Cracked", 0.5, 0, "crack secret cover");
        One(RockRubble(), "Props/Rock_Rubble", 0.5, 0, "opened crack");
        One(Sparkle(), "Props/Sparkle", 0.5, 0.5, "secret hint");
        One(PortalFrame(), "Props/Portal_Frame", 0.5, 0, "");
        W(PortalSwirl(), "Props/Portal_Swirl", 6, 24, 30, 0.5, 0.5, "loop 10 fps");
        One(Signpost(), "Props/Signpost", 0.5, 0, "");
        One(Chest(false), "Props/Chest_Closed", 0.5, 0, "");
        One(Chest(true), "Props/Chest_Open", 0.5, 0, "");
        One(BridgeDeck(true), "Props/Bridge_Deck_H", 0, 0, "tile every 16 px");
        One(BridgeRail(), "Props/Bridge_Rail_H", 0, 0, "tile every 16 px");
        One(BridgeDeck(false), "Props/Bridge_Deck_V", 0, 0, "tile every 16 px");
        var px = new Img(1, 1); px.Set(0, 0, Wht); One(px, "Props/Px_White", 0.5, 0.5, "particles");
        var fps = new Dictionary<string, int> { { "Butterfly_Orange", 8 }, { "Butterfly_Blue", 8 }, { "Crab", 5 }, { "Shore_Foam", 6 }, { "Shore_FoamV", 6 }, { "Water_Glint", 5 } };
        foreach (var a in k.anim)
        {
            bool mid = a.Key.StartsWith("Shore_Foam") || a.Key == "Water_Glint";
            W(a.Value.sheet, "Props/" + a.Key, a.Value.frames, a.Value.fw, a.Value.sheet.h, 0.5, mid ? 0.5 : 0, "loop " + fps[a.Key] + " fps");
        }

        One(k.props["Temple_Ruin"], "Landmarks/Temple_Ruin", 0.5, 0, "");
        One(FishHut(), "Landmarks/Fish_Hut", 0.5, 0, "");
        One(BoatWreck(), "Landmarks/Boat_Wreck", 0.5, 0, "");
        One(StoneIdol(), "Landmarks/Stone_Idol", 0.5, 0, "");
        One(LookoutTower(), "Landmarks/Lookout_Tower", 0.5, 0, "");

        File.WriteAllText(ResDir + "Tropical_ArtKit_Manifest.txt", string.Join("\n", rows) + "\n");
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
        UnityEditor.AssetDatabase.ImportAsset("Assets/Resources/World/OutdoorMaps/Tropical_ArtKit_Manifest.txt", UnityEditor.ImportAssetOptions.ForceUpdate);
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
