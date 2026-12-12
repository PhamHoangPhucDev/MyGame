using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Frozen Field art kit generator. Run outside Assets with:
// unity command script run --file Docs/WorldArt/Frozen/tools/FrozenArt.cs --entry FrozenArt.Candidate
// Same rules as TropicalArt.cs: hand-placed pixels, deterministic hash noise, no anti-aliasing,
// soft clusters and no black outline on terrain. Cold palette: blue-white snow, teal pines, blue-grey rock, ice.
public static class FrozenArt
{
    const string Out = "D:/My Doc You/Game01/My project/Docs/WorldArt/Frozen/";

    // ---------- palette ----------
    static readonly Color32 Clear = new Color32(0, 0, 0, 0);
    static readonly Color32 N0 = C(150, 170, 198), N1 = C(198, 214, 232), N2 = C(226, 236, 246), N3 = C(250, 252, 255);
    static readonly Color32 Pa0 = C(138, 156, 184), Pa1 = C(168, 186, 210), Pa2 = C(186, 202, 224);
    static readonly Color32 I0 = C(64, 112, 164), I1 = C(102, 158, 204), I2 = C(154, 204, 232), I3 = C(218, 244, 252);
    static readonly Color32 Pn0 = C(22, 54, 62), Pn1 = C(34, 78, 78), Pn2 = C(52, 104, 94), Pn3 = C(78, 132, 108);
    static readonly Color32 T0 = C(70, 50, 46), T1 = C(98, 72, 58), T2 = C(124, 94, 72);
    static readonly Color32 K0 = C(68, 76, 100), K1 = C(96, 106, 132), K2 = C(130, 142, 168), K3 = C(172, 184, 206), KC = C(36, 44, 68);
    static readonly Color32 Spark = C(236, 252, 255);

    static Color32 C(int r, int g, int b) => new Color32((byte)r, (byte)g, (byte)b, 255);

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
        // y grows downward, like the layout files
        public void Set(int x, int y, Color32 c) { if ((uint)x < w && (uint)y < h) p[y * w + x] = c; }
        public Color32 Get(int x, int y) => (uint)x < w && (uint)y < h ? p[y * w + x] : Clear;
        public void Blit(Img src, int ox, int oy)
        {
            for (int y = 0; y < src.h; y++)
            for (int x = 0; x < src.w; x++)
            {
                var c = src.p[y * src.w + x];
                if (c.a > 0) Set(ox + x, oy + y, c);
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

    // ---------- ground ----------
    static Color32 Snow(int x, int y)
    {
        double n = H(x, y, 1), m = H(x / 5, y / 3, 2), k = H(x / 2, y / 2, 21);
        if (n > 0.985) return N3;
        if (n > 0.95 && k > 0.5) return N2;
        // wind ripples: thin wavy bright lines with a soft shade under each
        double wave = Math.Sin(x * 0.012 + y * 0.21 + Math.Sin(x * 0.05) * 0.9);
        bool seg = H((x + y * 3) / 18, y / 6, 33) > 0.62;
        if (seg && wave > 0.97 && H(x, y, 31) > 0.15) return N2;
        if (seg && wave < -0.99 && H(x, y, 32) > 0.55) return N0;
        if (m < 0.05 && k < 0.35) return N0;
        return N1;
    }

    static Color32 Trodden(int x, int y)
    {
        double n = H(x, y, 3);
        // footprints: little paired dents every few rows
        if ((y % 7 == 0 || y % 7 == 1) && (x % 9 == 2 || x % 9 == 6) && H(x / 9, y / 7, 4) > 0.35) return Pa0;
        if (n > 0.93) return Pa2;
        if (n < 0.05) return Pa0;
        return Pa1;
    }

    static Color32 Ice(int x, int y)
    {
        // frozen lake: smooth with diagonal glints
        int d = (x + y * 2) % 23;
        if (d == 0 && H(x / 6, y / 4, 5) > 0.4) return I3;
        if (d == 1 && H(x / 6, y / 4, 5) > 0.4) return I2;
        return H(x / 3, y / 2, 6) < 0.18 ? I0 : I1;
    }

    // ---------- props ----------
    /// <summary>Snow-laden pine: stacked tiers lit from the left, snow on each tier's upper edge.</summary>
    static Img Pine(int seed, int tall)
    {
        int w = tall * 2 / 3 + 8, hgt = tall + 8;
        var img = new Img(w, hgt);
        int cx = w / 2;
        // trunk
        for (int y = hgt - 9; y < hgt - 1; y++)
            for (int dx = -2; dx <= 1; dx++) img.Set(cx + dx, y, dx == -2 ? T0 : dx == 1 ? T0 : y % 3 == 0 ? T2 : T1);
        int tiers = Math.Max(3, tall / 14);
        int top = 2, bottom = hgt - 8;
        for (int t = 0; t < tiers; t++)
        {
            double f0 = t / (double)tiers, f1 = (t + 1.35) / tiers;
            int y0 = top + (int)((bottom - top) * f0), y1 = Math.Min(bottom, top + (int)((bottom - top) * f1));
            for (int y = y0; y <= y1; y++)
            {
                double g = (y - y0) / (double)Math.Max(1, y1 - y0);
                double half = 2 + g * (w / 2 - 3) * (0.45 + 0.55 * (t + 1) / tiers);
                int jag = H(y, t, seed) > 0.6 ? 1 : 0;
                for (int dx = -(int)half - jag; dx <= (int)half + jag; dx++)
                {
                    Color32 c = dx < -half * 0.35 ? Pn2 : dx > half * 0.45 ? Pn0 : Pn1;
                    if (y == y1 || y == y1 - 1) c = Pn0;            // tier underside
                    if (dx < -half * 0.6 && H(dx, y, seed + 3) > 0.7) c = Pn3;
                    img.Set(cx + dx, y, c);
                }
            }
        }
        // snow lies on every ledge: foliage pixels with open air (or a tier underside) above them
        var snow = new List<(int, int, int)>();
        for (int x = 0; x < w; x++)
        for (int y = 1; y < bottom; y++)
        {
            var here = img.Get(x, y);
            if (here.a == 0 || here.Equals(T0) || here.Equals(T1) || here.Equals(T2)) continue;
            var above = img.Get(x, y - 1);
            bool ledge = above.a == 0 || (above.Equals(Pn0) && img.Get(x, y - 2).a == 0);
            if (!ledge) continue;
            bool lit = x < cx + 1;
            snow.Add((x, y, lit ? 0 : 1));
            if (H(x, y, seed + 5) > 0.35) snow.Add((x, y + 1, 2));
        }
        foreach (var (x, y, k) in snow) img.Set(x, y, k == 0 ? N3 : k == 1 ? N2 : N1);
        // ground shadow
        for (int x = cx - w / 3; x < cx + w / 3; x++) if (img.Get(x, hgt - 1).a == 0 && H(x, 0, seed) > 0.25) img.Set(x, hgt - 1, N0);
        return img;
    }

    /// <summary>Blue-grey boulder with a snow cap.</summary>
    static Img IceRock(int seed)
    {
        var img = new Img(24, 18);
        for (int y = 0; y < 18; y++)
        for (int x = 0; x < 24; x++)
        {
            double dx = (x - 11.5) / 11.5, dy = (y - 10.5) / 7.5;
            double d = dx * dx + dy * dy + (H(x, y, seed) - 0.5) * 0.12;
            if (d > 1 || y < 4) continue;
            Color32 c = dx + dy < -0.5 ? K2 : dx + dy > 0.7 ? K0 : K1;
            if (dx < -0.2 && dy < -0.2 && H(x, y, seed + 1) > 0.6) c = K3;
            if (Math.Abs(x - (8 + y / 3)) == 0 && y > 9) c = K0; // facet line
            img.Set(x, y, c);
        }
        // snow cap
        for (int x = 3; x < 21; x++)
        {
            int topY = 4; while (topY < 18 && img.Get(x, topY).a == 0) topY++;
            int cap = 2 + (H(x, 1, seed) > 0.55 ? 1 : 0) - (x < 5 || x > 18 ? 1 : 0);
            for (int y = topY - 1; y < topY - 1 + cap; y++) img.Set(x, y, y == topY - 1 ? N3 : N2);
        }
        return img;
    }

    /// <summary>The snow drift secret: a soft mound with twig tips; one darker hollow is the tell.</summary>
    static Img SnowDrift(int seed)
    {
        var img = new Img(44, 24);
        for (int y = 0; y < 24; y++)
        for (int x = 0; x < 44; x++)
        {
            double dx = (x - 21.5) / 21.5, dy = (y - 17) / 13.0;
            if (y > 21 || dx * dx + dy * dy * (dy < 0 ? 1 : 3) + (H(x / 2, y / 2, seed) - 0.5) * 0.15 > 1) continue;
            Color32 c = dx * 0.7 + dy < -0.55 ? N3 : dx * 0.7 + dy > 0.35 ? N0 : dx > 0.25 ? N1 : N2;
            img.Set(x, y, c);
        }
        // hollow tell on the right side
        for (int y = 12; y < 18; y++) for (int x = 29; x < 35; x++) if (Math.Abs(x - 32) + Math.Abs(y - 15) * 1.4 < 4) img.Set(x, y, Pa0);
        // twig tips
        foreach (var t in new[] { (10, 4), (17, 2), (26, 3), (35, 7) })
        {
            img.Set(t.Item1, t.Item2, T1); img.Set(t.Item1, t.Item2 + 1, T0); img.Set(t.Item1 + 1, t.Item2 - 1, T1);
        }
        return img;
    }

    /// <summary>Ice wall block; with crack = the smash secret (jagged dark seam and frost dust at the foot).</summary>
    static Img IceWall(bool crack, int seed)
    {
        var img = new Img(48, 40);
        for (int y = 4; y < 40; y++)
        for (int x = 0; x < 48; x++)
        {
            int row = (y - 4) / 9, off = row % 2 == 0 ? 0 : 7;
            bool seamY = (y - 4) % 9 == 0, seamX = (x + off) % 14 == 0;
            if (x < 1 + (y < 8 ? 2 : 0) || x > 46 - (y < 8 ? 2 : 0)) continue;
            Color32 c = I1;
            double n = H(x, y, 13 + seed);
            if (n > 0.9) c = I2; else if (n < 0.07) c = I0;
            if ((y - 4) % 9 == 1 || (y - 4) % 9 == 2 && (x + off) % 14 < 5) c = I2;
            if ((x + off) % 14 == 1 && (y - 4) % 9 < 4) c = I3;   // glint on each block corner
            if (seamY || seamX) c = I0;
            img.Set(x, y, c);
        }
        // snow lip
        for (int x = 2; x < 46; x++)
        {
            int d = 4 + (H(x, 0, 14 + seed) > 0.6 ? 1 : 0) + (H(x, 1, 14 + seed) > 0.85 ? 2 : 0);
            for (int y = 1; y < d + 1; y++) img.Set(x, y, y == 1 ? N3 : y == d ? N1 : N2);
            // icicles under the lip
            if (H(x, 2, 15 + seed) > 0.82) for (int y = d + 1; y < d + 3 + (int)(H(x, 3, 15) * 3); y++) img.Set(x, y, I3);
        }
        if (!crack) return img;
        int[] cx = { 24, 23, 23, 22, 23, 24, 24, 25, 24, 23, 22, 22, 23, 24, 25, 25, 24, 23, 23, 22, 22, 23, 24, 24, 23, 22, 22, 21, 21, 22, 23 };
        for (int i = 0; i < cx.Length; i++)
        {
            img.Set(cx[i], 7 + i, KC);
            img.Set(cx[i] + 1, 7 + i, I3);
            if (i % 6 == 2) { img.Set(cx[i] + 1, 7 + i, KC); img.Set(cx[i] + 2, 6 + i, KC); }
            if (i % 7 == 4) { img.Set(cx[i] - 1, 7 + i, KC); img.Set(cx[i] - 2, 8 + i, KC); }
        }
        for (int x = 16; x < 30; x++) if (H(x, 2, 16) > 0.4) img.Set(x, 39, N3);
        return img;
    }

    /// <summary>Frozen waterfall: icicle columns with a slow glint running down.</summary>
    static Img FrozenFall(int frame)
    {
        var img = new Img(28, 60);
        for (int x = 2; x < 26; x++)
        {
            int len = 46 + (int)(H(x, 0, 22) * 8);
            for (int y = 0; y < len; y++)
            {
                Color32 c = (x % 4 == 0) ? I0 : (x % 4 == 1) ? I2 : I1;
                int glint = (y - frame * 3 + (int)(H(x, 1, 23) * 40)) % 24;
                if (glint < 0) glint += 24;
                if (glint < 2 && x % 4 != 0) c = I3;
                if (y >= len - 3 && x % 2 == 1) c = Clear;   // icicle tips
                if (c.a > 0) img.Set(x, y, c);
            }
        }
        // frozen splash mound at the foot
        for (int y = 50; y < 60; y++)
        for (int x = 0; x < 28; x++)
        {
            double d = Math.Abs(x - 13.5) / 14.0 + (y - 50) / 12.0;
            if (d > 1) continue;
            img.Set(x, y, d < 0.35 ? I3 : d < 0.7 ? N2 : N1);
        }
        return img;
    }

    static Img Sparkle()
    {
        var img = new Img(7, 7);
        img.Set(3, 0, Spark); img.Set(3, 1, Spark); img.Set(3, 5, Spark); img.Set(3, 6, Spark);
        img.Set(0, 3, Spark); img.Set(1, 3, Spark); img.Set(5, 3, Spark); img.Set(6, 3, Spark);
        img.Set(3, 3, C(255, 255, 255)); img.Set(2, 2, I2); img.Set(4, 4, I2);
        return img;
    }

    // ---------- candidate board ----------
    public static string Candidate()
    {
        const int W = 320, Hh = 180;
        var scene = new Img(W, Hh);
        for (int y = 0; y < Hh; y++)
        for (int x = 0; x < W; x++)
        {
            double edge = 34 + Math.Sin(x * 0.09) * 5 + H(x, 0, 17) * 3;
            double pathX = 150 + Math.Sin(y * 0.035) * 40 + (y < 60 ? (60 - y) * 1.1 : 0);
            double dp = Math.Abs(x - pathX);
            double lake = Math.Pow((x - 262) / 46.0, 2) + Math.Pow((y - 150) / 22.0, 2);
            Color32 c = y < edge ? K1 : Snow(x, y);
            if (y >= edge && dp < 12 + H(x, y, 19) * 2) c = Trodden(x, y);
            if (lake < 1) c = lake > 0.82 ? N0 : Ice(x, y);
            scene.Set(x, y, c);
        }
        // ice cliff band with the frozen fall
        for (int i = 0; i < 7; i++) scene.Blit(IceWall(false, i), -8 + i * 44, 4);
        scene.Blit(FrozenFall(0), 96, 6);
        scene.Blit(IceWall(true, 9), 254, 22);          // the smash secret
        scene.Blit(Pine(1, 64), 188, 30);
        scene.Blit(Pine(2, 52), 36, 66);
        scene.Blit(Pine(3, 72), 266, 70);
        scene.Blit(Pine(4, 44), 10, 118);
        scene.Blit(IceRock(1), 222, 124);
        scene.Blit(IceRock(2), 60, 150);
        // the snow drift hides a chest corner; sparkle tell
        for (int y = 112; y < 122; y++) for (int x = 120; x < 132; x++) scene.Set(x, y, y == 112 ? T2 : x == 120 || x == 131 ? T0 : T1);
        scene.Blit(SnowDrift(6), 104, 104);
        scene.Blit(Sparkle(), 122, 100);
        scene.Save(Out + "candidate_v1_scene.png", 4);

        var parts = new Img(360, 92);
        for (int i = 0; i < parts.p.Length; i++) parts.p[i] = C(40, 44, 52);
        int x0 = 4;
        foreach (var a in new[] { Pine(1, 64), Pine(3, 44), SnowDrift(6), IceWall(true, 9), IceRock(1), FrozenFall(0), FrozenFall(3), Sparkle() })
        {
            parts.Blit(a, x0, 90 - a.h);
            x0 += a.w + 6;
        }
        parts.Save(Out + "candidate_v1_parts.png", 4);
        return "ok";
    }
}
