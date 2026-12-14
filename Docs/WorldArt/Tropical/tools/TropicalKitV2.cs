using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

// Tropical Field v2 art kit: new ground, transitions, trees, decor and landmarks drawn from scratch (no Camp recolour).
// unity command script run --file Docs/WorldArt/Tropical/tools/TropicalKitV2.cs --entry TropicalKitV2.Candidate
// Rules: hash-noise pixels, no anti-aliasing, soft dithered clusters, warm lush greens, turquoise water.
public static class TropicalKitV2
{
    const string Root = "D:/My Doc You/Game01/My project/";
    static readonly Color32 Clear = new Color32(0, 0, 0, 0);
    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);

    // ---------- palette ----------
    static readonly Color32 G0 = C(54, 112, 60), G1 = C(78, 142, 68), G2 = C(104, 166, 78), G3 = C(146, 194, 92), GB = C(170, 212, 104);
    static readonly Color32 D0 = C(40, 92, 56), D1 = C(54, 112, 62), D2 = C(70, 132, 70);
    static readonly Color32 F0 = C(26, 66, 50), F1 = C(36, 82, 56), F2 = C(50, 100, 62), FL = C(120, 92, 52);
    static readonly Color32 L0 = C(132, 86, 56), L1 = C(160, 108, 70), L2 = C(186, 134, 88), L3 = C(210, 162, 112);
    static readonly Color32 S0 = C(198, 166, 112), S1 = C(222, 194, 138), S2 = C(236, 214, 160), S3 = C(248, 234, 188), SW = C(184, 156, 108);
    static readonly Color32 Q0 = C(64, 172, 182), Q1 = C(90, 196, 198), Q2 = C(128, 218, 212), Q3 = C(196, 242, 232), Foam = C(236, 250, 244);
    static readonly Color32 B0 = C(22, 88, 140), B1 = C(30, 108, 160), B2 = C(46, 132, 180), B3 = C(96, 176, 212);
    static readonly Color32 T0 = C(88, 58, 40), T1 = C(118, 82, 54), T2 = C(150, 108, 70), T3 = C(178, 136, 92);
    static readonly Color32 P0 = C(30, 96, 60), P1 = C(48, 126, 68), P2 = C(76, 158, 78), P3 = C(124, 192, 90);
    static readonly Color32 K0 = C(24, 74, 58), K1 = C(36, 98, 70), K2 = C(56, 126, 82), K3 = C(96, 162, 96);
    static readonly Color32 R0 = C(70, 74, 72), R1 = C(98, 104, 98), R2 = C(130, 134, 122), R3 = C(164, 166, 148), M0 = C(70, 128, 66), M1 = C(104, 160, 80);
    static readonly Color32 W0 = C(92, 62, 44), W1 = C(126, 88, 58), W2 = C(160, 118, 76), W3 = C(196, 154, 104);
    static readonly Color32 Pink = C(236, 108, 132), Yel = C(250, 210, 92), Wht = C(244, 240, 226), Org = C(240, 144, 70), Coco = C(104, 72, 46);
    static readonly Color32 Shade = C(16, 40, 30, 96);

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
        public void Blit(Img src, int ox, int oy, int sx = 0, int sy = 0, int sw = -1, int sh = -1)
        {
            if (sw < 0) sw = src.w;
            if (sh < 0) sh = src.h;
            for (int y = 0; y < sh; y++)
            for (int x = 0; x < sw; x++)
            {
                var c = src.p[(sy + y) * src.w + sx + x];
                if (c.a == 0) continue;
                if (c.a == 255) Set(ox + x, oy + y, c);
                else
                {
                    var d = Get(ox + x, oy + y);
                    float a = c.a / 255f;
                    Set(ox + x, oy + y, C((int)(d.r + (c.r - d.r) * a), (int)(d.g + (c.g - d.g) * a), (int)(d.b + (c.b - d.b) * a), Math.Max(d.a, c.a)));
                }
            }
        }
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

    static void Oval(Img img, int cx, int cy, int rx, int ry, Func<int, int, double, Color32> paint)
    {
        for (int y = -ry; y <= ry; y++)
        for (int x = -rx; x <= rx; x++)
        {
            double q = (x * x) / (double)(rx * rx) + (y * y) / (double)(ry * ry);
            if (q > 1) continue;
            var c = paint(x, y, q);
            if (c.a > 0) img.Set(cx + x, cy + y, c);
        }
    }

    static void Box(Img img, int x0, int y0, int x1, int y1, Func<int, int, Color32> paint)
    {
        for (int y = y0; y <= y1; y++)
        for (int x = x0; x <= x1; x++)
        {
            var c = paint(x, y);
            if (c.a > 0) img.Set(x, y, c);
        }
    }

    // ---------- ground fills (16×16, seamless; v = variant) ----------
    static Color32 Grass(int x, int y, int v)
    {
        double n = H(x, y, 11 + v), m = H(x / 3, y / 2, 12 + v);
        if (n > 0.975) return GB;
        if (n > 0.93) return G3;
        if (m > 0.72 && n > 0.5) return G2;
        if (m < 0.18) return G0;
        // short blade strokes: a lighter pixel over a darker one
        if (H(x, y / 2, 13 + v) > 0.94) return y % 2 == 0 ? G2 : G0;
        return G1;
    }

    static Color32 Dark(int x, int y, int v)
    {
        double n = H(x, y, 21 + v), m = H(x / 2, y / 3, 22 + v);
        if (n > 0.95) return D2;
        if (m < 0.3) return D0;
        return D1;
    }

    static Color32 Forest(int x, int y, int v)
    {
        double n = H(x, y, 31 + v), m = H(x / 3, y / 3, 32 + v);
        if (n > 0.965) return FL;
        if (n > 0.9) return F2;
        if (m < 0.35) return F0;
        return F1;
    }

    static Color32 Dirt(int x, int y, int v)
    {
        double n = H(x, y, 41 + v), m = H(x / 2, y / 2, 42 + v);
        if (n > 0.97) return L3;
        if (n < 0.04) return L0;
        if (m > 0.75) return L2;
        if (m < 0.2) return L0;
        return L1;
    }

    static Color32 Sand(int x, int y, int v)
    {
        double n = H(x, y, 51 + v), m = H(x / 3, y / 2, 52 + v);
        if (n > 0.985) return Wht;
        if (n > 0.95) return S3;
        if (n < 0.05) return S0;
        if (m > 0.7) return S2;
        return S1;
    }

    static Color32 Shallow(int x, int y, int v)
    {
        double n = H(x, y, 61 + v);
        int ripple = (x + v * 5 + (int)(H(y, 0, 62) * 6)) % 16;
        if (y % 5 == 1 && ripple < 4) return Q3;
        if (y % 5 == 2 && ripple < 3) return Q2;
        if (n > 0.93) return Q2;
        if (H(x / 3, y / 3, 63 + v) < 0.3) return Q0;
        return Q1;
    }

    static Color32 Deep(int x, int y, int v)
    {
        double n = H(x, y, 71 + v);
        int crest = (x * 2 + y * 3 + v * 7) % 23;
        if (y % 6 == 3 && crest < 3) return B3;
        if (y % 6 == 4 && crest < 5) return B2;
        if (n > 0.95) return B2;
        if (H(x / 4, y / 3, 72 + v) < 0.35) return B0;
        return B1;
    }

    static Img Fill(Func<int, int, int, Color32> f)
    {
        var img = new Img(64, 16);
        for (int v = 0; v < 4; v++)
        for (int y = 0; y < 16; y++)
        for (int x = 0; x < 16; x++)
            img.Set(v * 16 + x, y, f(x, y, v));
        return img;
    }

    // ---------- dual-grid overlays: index = TL + 2*TR + 4*BL + 8*BR (1 = side B), 4 tiles per row ----------
    static Img Dual(Func<int, int, int, Color32> fill, Color32 rim, Color32 rim2, int seed, bool overlay, Func<int, int, int, Color32> under = null)
    {
        var img = new Img(64, 64);
        for (int idx = 0; idx < 16; idx++)
        {
            int ox = idx % 4 * 16, oy = idx / 4 * 16;
            double tl = idx & 1, tr = (idx >> 1) & 1, bl = (idx >> 2) & 1, br = (idx >> 3) & 1;
            for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                double u = (x + 0.5) / 16.0, v = (y + 0.5) / 16.0;
                double val = tl * (1 - u) * (1 - v) + tr * u * (1 - v) + bl * (1 - u) * v + br * u * v;
                val += (H(x + ox, y + oy, seed) - 0.5) * 0.22 + (H((x + ox) / 3, (y + oy) / 3, seed + 1) - 0.5) * 0.18;
                Color32 c;
                if (val > 0.56) c = fill(x, y, idx % 4);
                else if (val > 0.5) c = rim;
                else if (val > 0.45 && rim2.a > 0) c = rim2;
                else c = overlay ? Clear : under(x, y, idx % 4);
                img.Set(ox + x, oy + y, c);
            }
        }
        return img;
    }

    // ---------- trees: trunk and canopy share an 80×72 frame, pivot (0.5, 0.028) ----------
    static void Palm(int seed, int lean, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        int len = 44 + seed % 3 * 5, kx = 40, ky = 70 - len;
        for (int t = 0; t <= len; t++)
        {
            double f = t / (double)len;
            int cx = (int)Math.Round(40 + lean * f * f), y = 70 - t, half = f < 0.3 ? 3 : 2;
            for (int dx = -half; dx <= half; dx++)
            {
                var c = dx == -half ? T0 : dx == half ? T3 : T1;
                if (t % 4 == 0) c = dx == half ? T2 : T0;
                trunk.Set(cx + dx, y, c);
            }
            if (t < 2) { trunk.Set(cx - half - 1, y, T0); trunk.Set(cx + half + 1, y, T0); }
            if (t == len) kx = cx;
        }
        double[] ang = { -3.05, -2.6, -2.1, -1.55, -1.05, -0.5, 0.05, 0.5 };
        for (int i = 0; i < ang.Length; i++)
        {
            double a = ang[i] + (H(i, seed, 7) - 0.5) * 0.25, ln = 20 + H(i, seed, 8) * 9;
            for (int st = 0; st <= ln; st++)
            {
                double f = st / ln;
                double x = kx + Math.Cos(a) * st * 1.2, y = ky + Math.Sin(a) * st * 0.75 + f * f * 14;
                int leaf = (int)Math.Round(Math.Sin(Math.PI * Math.Min(1, f * 1.25 + 0.1)) * 4 + 1);
                for (int l = -leaf; l <= leaf; l++)
                {
                    if (Math.Abs(l) == leaf && st % 2 == 0) continue;
                    var c = l < -leaf / 2 ? P3 : l > leaf / 2 ? P0 : P1;
                    canopy.Set((int)x, (int)y + l / 2 + (l > 0 ? 1 : 0), c);
                }
                canopy.Set((int)x, (int)y, st < ln * 0.7 ? P2 : P1);
            }
        }
        foreach (var (dx, dy) in new[] { (-2, 2), (1, 2), (-1, 3), (0, 1) }) canopy.Set(kx + dx, ky + dy, Coco);
    }

    static void Broadleaf(int seed, bool fig, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        int top = fig ? 30 : 34;
        for (int y = top; y < 71; y++)
        {
            int half = 4 + (y > 62 ? (y - 62) : 0);
            for (int dx = -half; dx <= half; dx++)
            {
                var c = dx <= -half + 1 ? T0 : dx >= half - 1 ? T2 : (H(dx, y, seed) > 0.8 ? T0 : T1);
                trunk.Set(40 + dx, y, c);
            }
        }
        // buttress roots
        for (int r = 0; r < 4; r++)
        {
            int dir = r % 2 == 0 ? -1 : 1, len = 6 + r * 2;
            for (int t = 0; t < len; t++) { trunk.Set(40 + dir * (4 + t), 70 - t / 3 - (r > 1 ? 1 : 0), t > len - 3 ? T0 : T1); }
        }
        int cx = 40, cy = fig ? 26 : 24, rx = fig ? 34 : 28, ry = fig ? 18 : 21;
        for (int k = 0; k < 26; k++)
        {
            double a = H(k, seed, 9) * Math.PI * 2, r = Math.Sqrt(H(k, seed, 10));
            int bx = cx + (int)(Math.Cos(a) * r * (rx - 9)), by = cy + (int)(Math.Sin(a) * r * (ry - 7));
            int brx = 8 + (int)(H(k, seed, 11) * 5), bry = 6 + (int)(H(k, seed, 12) * 4);
            Oval(canopy, bx, by, brx, bry, (x, y, q) =>
            {
                if (q > 0.8) return K0;
                if (y < -bry / 3 && q < 0.5) return H(bx + x, by + y, 13) > 0.7 ? K3 : K2;
                return H(bx + x, by + y, 14) > 0.85 ? K2 : K1;
            });
        }
        if (fig)
        {
            // hanging aerial roots under the canopy
            for (int i = 0; i < 7; i++)
            {
                int x = cx - 26 + i * 9 + (int)(H(i, seed, 15) * 4), len = 8 + (int)(H(i, seed, 16) * 12);
                for (int t = 0; t < len; t++) canopy.Set(x, cy + 12 + t, t % 3 == 0 ? T0 : T1);
            }
        }
        else
        {
            foreach (var (dx, dy) in new[] { (-14, -6), (9, -10), (16, 4), (-6, 8) })
            { canopy.Set(cx + dx, cy + dy, Org); canopy.Set(cx + dx + 1, cy + dy, Yel); }
        }
    }

    static Img TreeShadow()
    {
        var img = new Img(52, 18);
        Oval(img, 26, 9, 24, 8, (x, y, q) => q > 0.85 && H(x, y, 3) > 0.5 ? Clear : Shade);
        return img;
    }

    static Img Bush(int seed, int kind)
    {
        var img = new Img(36, 26);
        if (kind == 0)
        {
            // fern: fronds fanning out from the base
            for (int f = 0; f < 9; f++)
            {
                double a = Math.PI * (0.1 + 0.8 * f / 8.0);
                for (int t = 0; t < 15; t++)
                {
                    int x = 18 + (int)(Math.Cos(a) * t * 1.15), y = 24 - (int)(Math.Sin(a) * t * 1.1) + t * t / 40;
                    img.Set(x, y, t > 11 ? P3 : P1);
                    if (t % 2 == 0) { img.Set(x - 1, y - 1, P2); img.Set(x + 1, y - 1, P0); }
                }
            }
            return img;
        }
        for (int k = 0; k < 18; k++)
        {
            double a = H(k, seed, 9) * Math.PI, r = Math.Sqrt(H(k, seed, 10));
            int cx = 18 + (int)(Math.Cos(a) * r * 11) * (k % 2 == 0 ? 1 : -1), cy = 17 - (int)(Math.Sin(a) * r * 8);
            Oval(img, cx, cy, 5, 4, (x, y, q) => q > 0.75 ? K0 : y < -1 ? K2 : K1);
        }
        if (kind == 1)
            foreach (var (x, y) in new[] { (10, 10), (24, 9), (17, 16), (28, 17), (7, 18) })
            { img.Set(x, y, Yel); img.Set(x - 1, y, Pink); img.Set(x + 1, y, Pink); img.Set(x, y - 1, Pink); img.Set(x, y + 1, Pink); }
        return img;
    }

    static Img Rock(int size)
    {
        int w = size == 0 ? 30 : 22, h = size == 0 ? 20 : 15;
        var img = new Img(w, h);
        Oval(img, w / 2, h - h / 2, w / 2 - 1, h / 2 - 1, (x, y, q) =>
        {
            if (q > 0.82) return R0;
            if (y < -h / 5 && H(x, y, 5) > 0.35) return H(x, y, 6) > 0.6 ? M1 : M0;
            if (x > w / 6) return R1;
            return H(x, y, 7) > 0.8 ? R3 : R2;
        });
        return img;
    }

    // ---------- flat decor sheet: 10 frames of 16×16, pivot (0.5, 0) ----------
    static Img Flats()
    {
        var img = new Img(160, 16);
        void Dot(int f, int x, int y, Color32 c) => img.Set(f * 16 + x, y, c);
        // 0-2 flower clusters
        Color32[] petals = { Pink, Yel, Wht };
        for (int f = 0; f < 3; f++)
            for (int k = 0; k < 4; k++)
            {
                int x = 3 + (int)(H(k, f, 1) * 10), y = 5 + (int)(H(k, f, 2) * 8);
                Dot(f, x, y + 1, P1); Dot(f, x, y, Yel); Dot(f, x - 1, y, petals[f]); Dot(f, x + 1, y, petals[f]); Dot(f, x, y - 1, petals[f]);
            }
        // 3 fern sprig
        for (int t = 0; t < 9; t++) { Dot(3, 4 + t, 13 - t / 2, P1); if (t % 2 == 0) Dot(3, 4 + t, 12 - t / 2, P3); }
        // 4 pebbles
        foreach (var (x, y) in new[] { (4, 12), (9, 13), (12, 10), (6, 9) }) { Dot(4, x, y, R2); Dot(4, x + 1, y, R1); Dot(4, x, y + 1, R0); }
        // 5 shell
        for (int x = 5; x < 11; x++) for (int y = 9; y < 13; y++) if ((x - 8) * (x - 8) + (y - 12) * (y - 12) * 2 < 12) Dot(5, x, y, (x + y) % 2 == 0 ? Wht : Pink);
        // 6 starfish
        foreach (var (dx, dy) in new[] { (0, 0), (0, -1), (0, -2), (-1, 1), (-2, 2), (1, 1), (2, 2), (-1, -1), (-2, -1), (1, -1), (2, -1) }) Dot(6, 8 + dx, 11 + dy, Org);
        // 7 driftwood
        for (int x = 2; x < 14; x++) { Dot(7, x, 11 + (x > 9 ? -1 : 0), W2); Dot(7, x, 12 + (x > 9 ? -1 : 0), W0); }
        // 8 coconut
        Dot(8, 7, 11, Coco); Dot(8, 8, 11, Coco); Dot(8, 7, 12, T0); Dot(8, 8, 12, T0); Dot(8, 8, 10, T2);
        // 9 leaf litter
        foreach (var (x, y) in new[] { (3, 10), (8, 12), (12, 9), (6, 7) }) { Dot(9, x, y, Org); Dot(9, x + 1, y, FL); }
        return img;
    }

    // ---------- landmark: ruined stone temple, 150×110, pivot (0.5, 0) ----------
    static Img Temple()
    {
        var img = new Img(150, 110);
        Color32 Stone(int x, int y)
        {
            int bx = (x + (y / 6 % 2) * 6) % 12, by = y % 6;
            if (bx == 0 || by == 0) return R0;
            double n = H(x / 2, y / 2, 4);
            if (n > 0.8) return M0;
            return H(x, y, 3) > 0.7 ? R3 : R2;
        }
        Box(img, 10, 92, 139, 108, (x, y) => y == 92 ? R3 : Stone(x, y));              // base step
        Box(img, 22, 78, 127, 91, (x, y) => y == 78 ? R3 : Stone(x, y));
        Box(img, 36, 40, 113, 77, (x, y) => (x > 63 && x < 86 && y > 52) ? C(30, 30, 34) : Stone(x, y)); // cella with doorway
        Box(img, 30, 30, 119, 39, (x, y) => y == 30 ? R3 : Stone(x, y));               // lintel
        // broken roof tip and two cracked columns
        for (int y = 6; y < 30; y++) { int half = (y - 6) * 2; Box(img, 75 - half, y, 75 + half - (y < 18 ? 14 : 0), y, (x, yy) => Stone(x, yy)); }
        foreach (int cx in new[] { 16, 133 })
            Box(img, cx - 4, cx < 70 ? 46 : 58, cx + 4, 91, (x, y) => x == cx - 4 ? R0 : x == cx + 4 ? R1 : Stone(x, y));
        // vines and moss
        for (int v = 0; v < 9; v++)
        {
            int x = 34 + v * 10 + (int)(H(v, 0, 9) * 4), len = 8 + (int)(H(v, 1, 9) * 22);
            for (int t = 0; t < len; t++) img.Set(x + (t / 5) % 2, 31 + t, t % 4 == 0 ? M1 : M0);
        }
        Box(img, 66, 54, 84, 77, (x, y) => H(x, y, 21) > 0.97 ? C(150, 236, 170) : Clear); // faint glow motes in the doorway
        return img;
    }

    // ---------- candidate sheet ----------
    public static string Candidate()
    {
        var grass = Fill(Grass); var dark = Fill(Dark); var forest = Fill(Forest); var dirt = Fill(Dirt);
        var sand = Fill(Sand); var shallow = Fill(Shallow); var deep = Fill(Deep);
        var toSand = Dual(Sand, SW, Clear, 101, true);
        var toShallow = Dual(Shallow, Foam, SW, 102, true);
        var toDeep = Dual(Deep, B3, Clear, 103, true);
        var toDirt = Dual(Dirt, L0, Clear, 104, true);
        var toDark = Dual(Dark, D0, Clear, 105, false, Grass);
        var toForest = Dual(Forest, F0, Clear, 106, true);
        Palm(1, 6, out var palmT, out var palmC);
        Palm(2, -14, out var bentT, out var bentC);
        Broadleaf(3, false, out var jungT, out var jungC);
        Broadleaf(4, true, out var figT, out var figC);
        var shadow = TreeShadow();
        var flats = Flats();
        var temple = Temple();
        var bushes = new[] { Bush(1, 0), Bush(2, 1), Bush(3, 2) };
        var rocks = new[] { Rock(0), Rock(1) };

        // --- scene: the real Tropical v2 kinds around the delta and the beach ---
        if (!GameplayPrototype.CampMap.BakeStats("Tropical", null, out var st)) return "bake refused";
        string text = Resources.Load<TextAsset>("World/OutdoorMaps/Tropical_Layout").text;
        int wx0 = 1560, wy0 = 1790, sw = 640, sh = 360;
        int cx0 = wx0 / 16, cy0 = wy0 / 16, ncx = sw / 16 + 1, ncy = sh / 16 + 1;
        var scene = new Img(sw + 16, sh + 16);
        string K(int cx, int cy) => cx < 0 || cy < 0 || cx >= st.nx || cy >= st.ny ? "Grass" : st.kinds[cy * st.nx + cx];
        for (int j = 0; j < ncy; j++)
        for (int i = 0; i < ncx; i++)
        {
            string k = K(cx0 + i, cy0 + j);
            var f = k == "Dirt" ? dirt : k == "Sand" ? sand : k == "Shallow" || k == "Water" ? shallow : k == "Deep" ? deep : k == "Forest" ? forest : k == "Dark" ? dark : grass;
            int v = (int)(H(cx0 + i, cy0 + j, 3) * 4) % 4;
            scene.Blit(f, i * 16, j * 16, v * 16, 0, 16, 16);
        }
        var order = new (Img sheet, Func<string, bool> isB)[]
        {
            (toDark, k => k == "Dark" || k == "Forest"), (toForest, k => k == "Forest"), (toDirt, k => k == "Dirt"),
            (toSand, k => k == "Sand"), (toShallow, k => k == "Shallow" || k == "Water"), (toDeep, k => k == "Deep"),
        };
        foreach (var (sheet, isB) in order)
            for (int j = -1; j < ncy; j++)
            for (int i = -1; i < ncx; i++)
            {
                int m = (isB(K(cx0 + i, cy0 + j)) ? 1 : 0) + (isB(K(cx0 + i + 1, cy0 + j)) ? 2 : 0) + (isB(K(cx0 + i, cy0 + j + 1)) ? 4 : 0) + (isB(K(cx0 + i + 1, cy0 + j + 1)) ? 8 : 0);
                if (m == 0 || m == 15) continue;
                scene.Blit(sheet, 8 + i * 16, 8 + j * 16, m % 4 * 16, m / 4 * 16, 16, 16);
            }
        foreach (Match m in Regex.Matches(text, "\"flat\"\\s*:\\s*\"Flats\"\\s*,\\s*\"f\"\\s*:\\s*(\\d+)\\s*,\\s*\"x\"\\s*:\\s*(\\d+)\\s*,\\s*\"y\"\\s*:\\s*(\\d+)"))
        {
            int f = int.Parse(m.Groups[1].Value), x = int.Parse(m.Groups[2].Value) - wx0, y = int.Parse(m.Groups[3].Value) - wy0;
            if (x < -16 || y < -16 || x > sw + 16 || y > sh + 16) continue;
            scene.Blit(flats, x - 8, y - 16, f * 16, 0, 16, 16);
        }
        var items = new List<(int x, int y, string s)>();
        foreach (Match m in Regex.Matches(text, "\"sprite\"\\s*:\\s*\"([^\"]+)\"\\s*,\\s*\"x\"\\s*:\\s*(\\d+)\\s*,\\s*\"y\"\\s*:\\s*(\\d+)"))
        {
            int x = int.Parse(m.Groups[2].Value) - wx0, y = int.Parse(m.Groups[3].Value) - wy0;
            if (x < -60 || y < -10 || x > sw + 60 || y > sh + 90) continue;
            items.Add((x, y, m.Groups[1].Value));
        }
        items.Sort((a, b) => a.y.CompareTo(b.y));
        foreach (var (x, y, s) in items)
        {
            Img t = null, c = null, one = null;
            if (s == "Palm_Tall") { t = palmT; c = palmC; }
            else if (s == "Palm_Bent") { t = bentT; c = bentC; }
            else if (s == "Tree_Jungle") { t = jungT; c = jungC; }
            else if (s == "Tree_Fig") { t = figT; c = figC; }
            else if (s.StartsWith("Bush_")) one = bushes[s == "Bush_Fern" ? 0 : s == "Bush_Flower" ? 1 : 2];
            else if (s.StartsWith("Rock_")) one = rocks[s.EndsWith("_L") ? 0 : 1];
            else if (s == "Temple_Ruin") one = temple;
            if (t != null)
            {
                scene.Blit(shadow, x - 26, y - 8);
                scene.Blit(t, x - 40, y - 70);
                scene.Blit(c, x - 40, y - 70);
            }
            else if (one != null) scene.Blit(one, x - one.w / 2, y - one.h);
        }

        // --- sheet: swatches row, sprites row, scene ---
        var sheetImg = new Img(sw, 140 + sh);
        Box(sheetImg, 0, 0, sw - 1, 140 + sh - 1, (x, y) => C(28, 34, 40));
        int sx = 4;
        foreach (var f in new[] { grass, dark, forest, dirt, sand, shallow, deep }) { sheetImg.Blit(f, sx, 4, 0, 0, 32, 16); sheetImg.Blit(f, sx, 20, 32, 0, 32, 16); sx += 36; }
        sx = 4;
        foreach (var d in new[] { toSand, toShallow, toDeep, toDirt }) { sheetImg.Blit(d, sx, 40); sx += 68; }
        sheetImg.Blit(palmC, 280, 40, 0, 0, 80, 72); sheetImg.Blit(palmT, 280, 40); sheetImg.Blit(palmC, 280, 40);
        sheetImg.Blit(bentT, 340, 40); sheetImg.Blit(bentC, 340, 40);
        sheetImg.Blit(jungT, 400, 40); sheetImg.Blit(jungC, 400, 40);
        sheetImg.Blit(figT, 470, 40); sheetImg.Blit(figC, 470, 40);
        sheetImg.Blit(flats, 4, 112);
        for (int b = 0; b < 3; b++) sheetImg.Blit(bushes[b], 170 + b * 38, 110);
        sheetImg.Blit(rocks[0], 290, 116); sheetImg.Blit(rocks[1], 324, 120);
        sheetImg.Blit(temple, 488, 26, 0, 0, 150, 110);
        sheetImg.Blit(scene, 0, 140, 0, 0, sw, sh);
        string outPath = Root + "Docs/WorldArt/Tropical/v2_candidate.png";
        sheetImg.Save(outPath, 2);
        return outPath;
    }
}
