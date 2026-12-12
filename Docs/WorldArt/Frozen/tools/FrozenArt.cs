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

    // ---------- full kit ----------
    const string Res = "D:/My Doc You/Game01/My project/Assets/Resources/World/OutdoorMaps/";

    static Img Load(string path)
    {
        var t = new Texture2D(2, 2);
        t.LoadImage(File.ReadAllBytes(path));
        var img = new Img(t.width, t.height);
        var up = t.GetPixels32();
        for (int y = 0; y < t.height; y++)
        for (int x = 0; x < t.width; x++)
            img.p[y * t.width + x] = up[(t.height - 1 - y) * t.width + x];
        UnityEngine.Object.DestroyImmediate(t);
        return img;
    }

    static Color32 Ramp(Color32 a, Color32 b, Color32 c, Color32 d, float v)
    {
        v = Mathf.Clamp01(v);
        if (v < 1f / 3f) return Color32.Lerp(a, b, v * 3f);
        if (v < 2f / 3f) return Color32.Lerp(b, c, (v - 1f / 3f) * 3f);
        return Color32.Lerp(c, d, (v - 2f / 3f) * 3f);
    }

    /// <summary>Camp colours to winter. ground: greens become snow, dirt a trodden path, water ice, stone blue-grey.
    /// cliff: rock becomes ice, the grass lip snow.</summary>
    static Color32 Frostize(Color32 c, bool cliff)
    {
        if (c.a == 0) return c;
        Color.RGBToHSV(c, out float h, out float sat, out float v);
        float deg = h * 360f;
        Color32 o;
        if (sat >= 0.12f && deg >= 60f && deg < 185f) o = Ramp(N0, N1, N2, N3, (v - 0.22f) / 0.5f);          // grass and leaves
        else if (sat >= 0.12f && deg >= 185f && deg < 260f) o = Ramp(I0, I1, I2, I3, (v - 0.3f) / 0.6f);    // water
        else if (cliff) o = Ramp(I0, I1, I2, I3, (v - 0.18f) / 0.6f);                                        // rock face
        else if (sat >= 0.12f && deg >= 10f && deg < 60f) o = Ramp(Pa0, Pa0, Pa1, Pa2, (v - 0.25f) / 0.55f); // dirt
        else o = Ramp(K0, K1, K2, K3, (v - 0.2f) / 0.6f);                                                     // stone, pave
        o.a = c.a;
        return o;
    }

    static Img Frosted(Img src, bool cliff)
    {
        var o = new Img(src.w, src.h);
        for (int i = 0; i < src.p.Length; i++) o.p[i] = Frostize(src.p[i], cliff);
        return o;
    }

    /// <summary>Pine for an 80x72 tree slot (base near (40, 70)); trunk and foliage go to separate images.</summary>
    static void PineKit(int seed, int tall, bool dark, bool frosty, out Img trunk, out Img canopy)
    {
        var pine = Pine(seed, tall);
        int ox = 40 - pine.w / 2, oy = 71 - pine.h;
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        for (int y = 0; y < pine.h; y++)
        for (int x = 0; x < pine.w; x++)
        {
            var c = pine.Get(x, y);
            if (c.a == 0) continue;
            bool wood = c.Equals(T0) || c.Equals(T1) || c.Equals(T2);
            bool foot = c.Equals(N0) && y == pine.h - 1;
            if (dark && !wood && (c.Equals(Pn1) || c.Equals(Pn2))) c = c.Equals(Pn2) ? Pn1 : Pn0;
            if (frosty && !wood && c.Equals(Pn2)) c = C(96, 140, 140);
            if (frosty && !wood && c.Equals(Pn1)) c = C(62, 104, 112);
            (wood || foot ? trunk : canopy).Set(ox + x, oy + y, c);
        }
    }

    /// <summary>36x26 bush slot (pivot 0.5, 0). drift: plain snow mound; otherwise a shrub with snow on top.</summary>
    static Img BushKit(int seed, bool drift, bool dark)
    {
        var img = new Img(36, 26);
        if (drift)
        {
            var d = SnowDrift(seed);
            for (int y = 0; y < d.h; y++) for (int x = 0; x < d.w; x++)
            {
                int tx = x * 36 / 44, ty = y + 2;
                var c = d.Get(x, y);
                if (c.a > 0) img.Set(tx, ty, c);
            }
            return img;
        }
        Color32 lo = dark ? Pn0 : Pn1, mid = dark ? Pn1 : Pn2, hi = dark ? Pn2 : Pn3;
        for (int k = 0; k < 18; k++)
        {
            double a = H(k, seed, 9) * Math.PI, r = Math.Sqrt(H(k, seed, 10));
            int cx = 18 + (int)(Math.Cos(a) * r * 11) * (k % 2 == 0 ? 1 : -1), cy = 17 - (int)(Math.Sin(a) * r * 8) + (k > 12 ? 3 : 0);
            int rx = 4 + (int)(H(k, seed, 11) * 3), ry = 3 + (int)(H(k, seed, 12) * 2);
            for (int y = -ry; y <= ry; y++)
            for (int x = -rx; x <= rx; x++)
            {
                double q = (x * x) / (double)(rx * rx) + (y * y) / (double)(ry * ry);
                if (q > 1) continue;
                img.Set(cx + x, cy + y, q > 0.72 ? lo : y < -ry / 2 ? hi : mid);
            }
        }
        // snow on every top edge
        var snow = new List<(int, int)>();
        for (int x = 0; x < 36; x++) for (int y = 1; y < 26; y++)
            if (img.Get(x, y).a > 0 && img.Get(x, y - 1).a == 0) { snow.Add((x, y)); if (H(x, y, seed) > 0.4) snow.Add((x, y + 1)); }
        foreach (var (x, y) in snow) img.Set(x, y, x < 18 ? N3 : N2);
        for (int x = 5; x < 31; x++) if (img.Get(x, 24).a > 0) img.Set(x, 25, N0);
        return img;
    }

    /// <summary>Icicle in place of a hanging vine: 3 px wide, tapering, lit on the left.</summary>
    static Img Icicle(int h)
    {
        var img = new Img(3, h);
        for (int y = 0; y < h; y++)
        {
            float f = y / (float)h;
            img.Set(1, y, f > 0.85f ? I2 : I3);
            if (f < 0.6f) { img.Set(0, y, I2); img.Set(2, y, I1); }
        }
        return img;
    }

    /// <summary>Frozen fall strip: frames of frameW x frameH laid in a row, glint running down.</summary>
    static Img FallStrip(int frames, int fw, int fh)
    {
        var img = new Img(frames * fw, fh);
        for (int f = 0; f < frames; f++)
        for (int x = 1; x < fw - 1; x++)
        for (int y = 0; y < fh; y++)
        {
            Color32 c = (x % 4 == 0) ? I0 : (x % 4 == 1) ? I2 : I1;
            int g = (y - f * (fh / frames) + (int)(H(x, 1, 23) * fh)) % fh;
            if (g < 0) g += fh;
            if (g < 2 && x % 4 != 0) c = I3;
            if (x == 1 || x == fw - 2) c = I0;
            img.Set(f * fw + x, y, c);
        }
        return img;
    }

    static Img FoamStrip()
    {
        var img = new Img(112, 6);
        for (int f = 0; f < 4; f++)
        for (int x = 0; x < 28; x++)
        for (int y = 0; y < 6; y++)
        {
            double d = Math.Abs(x - 13.5) / 14.0 + (5 - y) / 7.0;
            if (d > 1) continue;
            Color32 c = d < 0.4 ? I3 : d < 0.75 ? N2 : N1;
            if (H(x + f * 5, y, 61) > 0.9) c = N3;
            img.Set(f * 28 + x, y, c);
        }
        return img;
    }

    static void Write(Img img, string rel, string twin)
    {
        img.Save(Res + rel, 1);
        string asset = "Assets/Resources/World/OutdoorMaps/" + rel;
        UnityEditor.AssetDatabase.ImportAsset(asset, UnityEditor.ImportAssetOptions.ForceSynchronousImport);
        var src = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath("Assets/Resources/World/OutdoorMaps/" + twin);
        var dst = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(asset);
        if (src == null || dst == null) throw new Exception("importer missing " + rel);
        var st = new UnityEditor.TextureImporterSettings();
        src.ReadTextureSettings(st);
        dst.SetTextureSettings(st);
        dst.SetPlatformTextureSettings(src.GetDefaultPlatformTextureSettings());
        dst.SaveAndReimport();
    }

    public static string Kit()
    {
        int n = 0;
        string camp = Res + "Camp/";
        foreach (var file in Directory.GetFiles(camp + "Ground", "*.png"))
        {
            string name = Path.GetFileName(file);
            Write(Frosted(Load(file), false), "Frozen/Ground/" + name, "Camp/Ground/" + name);
            n++;
        }
        foreach (var name in new[] { "Tree_Shadow", "Stump" })
        {
            Write(Frosted(Load(camp + "Trees/" + name + ".png"), false), "Frozen/Trees/" + name + ".png", "Camp/Trees/" + name + ".png");
            n++;
        }
        var pines = new[] { ("Tree_Teal", 1, 66, false, false), ("Tree_Leaf", 2, 54, false, false), ("Tree_TealCool", 3, 60, false, true),
            ("Tree_TealDark", 4, 68, true, false), ("Tree_LeafDark", 5, 58, true, false) };
        foreach (var (name, seed, tall, dark, frosty) in pines)
        {
            PineKit(seed, tall, dark, frosty, out var trunk, out var canopy);
            Write(trunk, "Frozen/Trees/" + name + "_Trunk.png", "Camp/Trees/" + name + "_Trunk.png");
            Write(canopy, "Frozen/Trees/" + name + "_Canopy.png", "Camp/Trees/" + name + "_Canopy.png");
            n += 2;
        }
        Write(BushKit(6, true, false), "Frozen/Trees/Bush_Leaf.png", "Camp/Trees/Bush_Leaf.png");
        Write(BushKit(4, false, false), "Frozen/Trees/Bush_Teal.png", "Camp/Trees/Bush_Teal.png");
        Write(BushKit(5, false, true), "Frozen/Trees/Bush_Dark.png", "Camp/Trees/Bush_Dark.png");
        n += 3;
        string sh = Res + "Shared/Cliff/";
        Write(Frosted(Load(sh + "Cliff_Face.png"), true), "Frozen/Cliff/Cliff_Face.png", "Shared/Cliff/Cliff_Face.png");
        Write(Frosted(Load(sh + "Cave_Mouth.png"), true), "Frozen/Cliff/Cave_Mouth.png", "Shared/Cliff/Cave_Mouth.png");
        int[] vines = { 7, 11, 14, 17 };
        for (int i = 0; i < 4; i++) Write(Icicle(vines[i]), "Frozen/Cliff/Vine_" + i + ".png", "Shared/Cliff/Vine_" + i + ".png");
        Write(FallStrip(6, 20, 48), "Frozen/Cliff/Waterfall.png", "Shared/Cliff/Waterfall.png");
        Write(FoamStrip(), "Frozen/Cliff/Waterfall_Foam.png", "Shared/Cliff/Waterfall_Foam.png");
        n += 8;

        // manifest: Camp rows moved to Frozen (props dropped), the cliff rows pointed at the ice versions
        var o = new System.Text.StringBuilder();
        foreach (var line in File.ReadAllLines(Res + "Camp_ArtKit_Manifest.txt"))
        {
            if (line.StartsWith("Camp/Props/")) continue;
            string l = line.StartsWith("Camp/") ? "Frozen/" + line.Substring(5) : line;
            if (l.StartsWith("Shared/Cliff/")) l = "Frozen/Cliff/" + l.Substring(13);
            o.Append(l).Append((char)10);
        }
        File.WriteAllText(Res + "Frozen_ArtKit_Manifest.txt", o.ToString());
        UnityEditor.AssetDatabase.ImportAsset("Assets/Resources/World/OutdoorMaps/Frozen_ArtKit_Manifest.txt");
        return "wrote " + n + " sprites + manifest";
    }

    // ---------- secrets ----------
    static Img IceRubble()
    {
        var img = new Img(48, 18);
        int[,] shards = { { 8, 12, 6, 4 }, { 20, 13, 8, 5 }, { 33, 12, 7, 4 }, { 42, 14, 4, 3 }, { 14, 15, 4, 2 }, { 27, 16, 5, 2 } };
        for (int i = 0; i < shards.GetLength(0); i++)
        {
            int cx = shards[i, 0], cy = shards[i, 1], rx = shards[i, 2], ry = shards[i, 3];
            for (int y = -ry; y <= ry; y++)
            for (int x = -rx; x <= rx; x++)
            {
                // angular chunks: diamond-ish instead of round
                double q = Math.Abs(x) / (double)rx + Math.Abs(y) / (double)ry * 0.8;
                if (q > 1) continue;
                img.Set(cx + x, cy + y, q > 0.78 ? I0 : y < 0 ? (x < 0 ? I3 : I2) : I1);
            }
        }
        for (int x = 2; x < 46; x++) if (H(x, 3, 26) > 0.5) img.Set(x, 17, N1);
        for (int x = 4; x < 44; x++) if (H(x, 4, 27) > 0.82) img.Set(x, 4 + (int)(H(x, 5, 27) * 5), Spark);
        return img;
    }

    public static string SecretsArt()
    {
        Write(IceWall(true, 2), "Frozen/Props/Rock_Cracked.png", "Shared/Props/Crate.png");
        Write(IceRubble(), "Frozen/Props/Rock_Rubble.png", "Shared/Props/Crate.png");
        Write(Sparkle(), "Frozen/Props/Sparkle.png", "Shared/Props/Crate.png");
        return "ok";
    }

    /// <summary>Frost statue home decor: an ice crystal spire on a snowy stone plinth, with an outline like the other garden decor.</summary>
    static Img Statue()
    {
        var img = new Img(18, 30);
        // plinth
        for (int y = 24; y < 30; y++) for (int x = 1; x < 17; x++)
            img.Set(x, y, y == 24 ? N3 : y == 25 ? N2 : y == 29 ? K0 : (x < 3 || x > 14) ? K1 : K2);
        for (int x = 2; x < 16; x++) if (H(x, 7, 50) > 0.5) img.Set(x, 26, N1);
        // central spire: tall diamond prism, lit on the left facet
        for (int y = 1; y < 24; y++)
        {
            int half = y < 6 ? (y + 1) / 2 : y > 19 ? 3 + (23 - y) / 2 : 4;
            for (int x = -half; x <= half; x++)
            {
                Color32 c = x < -half / 2 ? I3 : x < 0 ? I2 : x == 0 ? I2 : x < half ? I1 : I0;
                if (x == 0 && y > 3) c = I3;
                img.Set(9 + x, y, c);
            }
        }
        // two side shards leaning out
        int[,] side = { { 4, 12, -1 }, { 14, 11, 1 } };
        for (int i = 0; i < 2; i++)
        {
            int sx = side[i, 0], sy = side[i, 1], d = side[i, 2];
            for (int k = 0; k < 11; k++)
            {
                int x = sx + d * (k < 4 ? 0 : (k - 4) / 3) - d * 0, y = sy + k;
                int w = k < 2 ? 1 : 2;
                for (int j = 0; j < w; j++) img.Set(x + j * d * -1, y, j == 0 ? (d < 0 ? I3 : I1) : I0);
            }
        }
        // glints
        img.Set(7, 6, Spark); img.Set(8, 9, Spark); img.Set(6, 14, Spark); img.Set(9, 0, Spark);
        var o = new Img(20, 31);
        o.Blit(img, 1, 0);
        Color32 ink = C(34, 46, 70);
        var mark = new List<int>();
        for (int y = 0; y < o.h; y++)
        for (int x = 0; x < o.w; x++)
        {
            if (o.Get(x, y).a != 0) continue;
            if (o.Get(x - 1, y).a != 0 || o.Get(x + 1, y).a != 0 || o.Get(x, y - 1).a != 0 || o.Get(x, y + 1).a != 0) mark.Add(y * o.w + x);
        }
        foreach (int i in mark) o.p[i] = ink;
        return o;
    }

    public static string StatueArt()
    {
        string asset = "Assets/Resources/World/HomeDistrict/Garden/DC_FrostStatue.png";
        Statue().Save(Path.GetFullPath(asset), 1);
        Statue().Save(Out + "statue_x8.png", 8);
        UnityEditor.AssetDatabase.ImportAsset(asset, UnityEditor.ImportAssetOptions.ForceSynchronousImport);
        var src = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath("Assets/Resources/World/HomeDistrict/Garden/DC_TropIdol.png");
        var dst = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(asset);
        if (src == null || dst == null) throw new Exception("importer missing DC_FrostStatue");
        var st = new UnityEditor.TextureImporterSettings();
        src.ReadTextureSettings(st);
        dst.SetTextureSettings(st);
        dst.SetPlatformTextureSettings(src.GetDefaultPlatformTextureSettings());
        dst.SaveAndReimport();
        return "ok " + (Resources.Load<Sprite>("World/HomeDistrict/Garden/DC_FrostStatue") != null);
    }

    // ---------- frost boss ----------
    static readonly Color32 FE = C(140, 236, 255), FGlow = C(236, 255, 255), FInk = C(24, 30, 52), FMouth = C(20, 40, 70);

    static void Oval(Img img, int cx, int cy, int rx, int ry, Func<int, int, Color32> paint)
    {
        for (int y = -ry; y <= ry; y++)
        for (int x = -rx; x <= rx; x++)
            if ((x * x) / (double)(rx * rx) + (y * y) / (double)(ry * ry) <= 1.0) img.Set(cx + x, cy + y, paint(x, y));
    }

    static void Box(Img img, int x0, int y0, int x1, int y1, Func<int, int, Color32> paint)
    {
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) img.Set(x, y, paint(x, y));
    }

    static Img Ink(Img src, Color32 ink)
    {
        var o = new Img(src.w, src.h);
        o.Blit(src, 0, 0);
        for (int y = 0; y < o.h; y++)
        for (int x = 0; x < o.w; x++)
        {
            if (src.Get(x, y).a != 0) continue;
            if (src.Get(x - 1, y).a != 0 || src.Get(x + 1, y).a != 0 || src.Get(x, y - 1).a != 0 || src.Get(x, y + 1).a != 0) o.Set(x, y, ink);
        }
        return o;
    }

    static Img Darken(Img src, float k)
    {
        var o = new Img(src.w, src.h);
        for (int i = 0; i < src.p.Length; i++)
        {
            var c = src.p[i];
            if (c.a == 0) continue;
            o.p[i] = new Color32((byte)(c.r * k), (byte)(c.g * k), (byte)(c.b * k), c.a);
        }
        return o;
    }

    static void BlendBlit(Img dst, Img src, int ox, int oy)
    {
        for (int y = 0; y < src.h; y++)
        for (int x = 0; x < src.w; x++)
        {
            var c = src.p[y * src.w + x];
            if (c.a == 0) continue;
            var b = dst.Get(ox + x, oy + y);
            float a = c.a / 255f;
            dst.Set(ox + x, oy + y, new Color32((byte)(c.r * a + b.r * (1 - a)), (byte)(c.g * a + b.g * (1 - a)), (byte)(c.b * a + b.b * (1 - a)), 255));
        }
    }

    /// <summary>One pose of the Frost Colossus. Same fields as the Vine Warden pose so its frame lists carry over.</summary>
    sealed class Pose
    {
        public int view;            // 0 down, 1 up, 2 side (faces left)
        public int bob;
        public int liftA, liftB;
        public int strideA, strideB;
        public int[] fistA = { 12, 48 }, fistB = { 52, 48 };
        public bool fistsFront;
        public int eyes = 0;        // -1 none, 0 normal, 1 blazing
        public bool mouthOpen;
        public float flash;
        public int lean;
        public int droop;
        public int split;
        public bool rubble;
    }

    // faceted ice: light from the top left, with diagonal facet seams
    static Color32 Facet(int x, int y, int cx, int cy, int rx, int ry)
    {
        double nx = (x - cx) / (double)rx, ny = (y - cy) / (double)ry;
        double l = -0.6 * nx - 0.8 * ny + ((((x + 2 * y) % 9) + 9) % 9 == 0 ? 0.35 : 0) + ((((2 * x - y) % 13) + 13) % 13 == 0 ? -0.3 : 0);
        return l > 0.8 ? I3 : l > 0.3 ? I2 : l > -0.25 ? I1 : l > -0.7 ? I0 : C(44, 82, 132);
    }

    static Color32 Stone(int x, int y, int cx, int cy, int rx, int ry)
    {
        double nx = (x - cx) / (double)rx, ny = (y - cy) / (double)ry;
        double l = -0.6 * nx - 0.8 * ny;
        return l > 0.5 ? K3 : l > 0.0 ? K2 : l > -0.5 ? K1 : K0;
    }

    static void Spike(Img img, int bx, int by, int h, int half, int lean)
    {
        for (int k = 0; k < h; k++)
        {
            int w = half - half * k / h;
            int x0 = bx + lean * k / h;
            for (int dx = -w; dx <= w; dx++) img.Set(x0 + dx, by - k, dx < 0 ? I3 : dx == 0 ? I2 : I1);
        }
        img.Set(bx + lean, by - h, Spark);
    }

    // a square ice gauntlet
    static void Fist(Img img, int cx, int cy)
    {
        Box(img, cx - 5, cy - 5, cx + 5, cy + 4, (x, y) => Facet(x, y, cx, cy, 6, 5));
        Box(img, cx - 5, cy + 5, cx + 5, cy + 5, (x, y) => I0);
        for (int x = cx - 3; x <= cx + 3; x += 3) img.Set(x, cy + 1, I0);
    }

    static void ArmLine(Img img, int x0, int y0, int x1, int y1)
    {
        int n = Math.Max(1, Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)));
        bool steep = Math.Abs(y1 - y0) >= Math.Abs(x1 - x0);
        for (int k = 0; k <= n; k++)
        {
            int x = x0 + (x1 - x0) * k / n, y = y0 + (y1 - y0) * k / n;
            for (int w = -3; w <= 3; w++)
            {
                Color32 c = w <= -2 ? K2 : w >= 2 ? K0 : K1;
                if (k % 6 == 3 && Math.Abs(w) < 3) c = I2; // frost rings around the stone arm
                if (steep) img.Set(x + w, y, c); else img.Set(x, y + w, c);
            }
        }
    }

    static void ColossusArm(Img img, int sx, int sy, int[] fist)
    {
        ArmLine(img, sx, sy + 3, fist[0], fist[1] - 3);
        Fist(img, fist[0], fist[1]);
        // shoulder pauldron: an ice block with a spike
        Oval(img, sx, sy, 7, 6, (x, y) => Facet(sx + x, sy + y, sx, sy, 7, 6));
        Spike(img, sx + (sx < 32 ? -2 : 2), sy - 4, 9, 3, sx < 32 ? -3 : 3);
        for (int x = sx - 5; x <= sx + 5; x++) if (img.Get(x, sy - 5).a != 0) img.Set(x, sy - 5, N3);
    }

    static void CLegs(Img img, Pose p)
    {
        if (p.view == 2)
        {
            Box(img, 33 + p.strideB, 50, 40 + p.strideB, 59 - p.liftB, (x, y) => y >= 57 - p.liftB ? I1 : K0);
            Box(img, 24 + p.strideA, 50, 31 + p.strideA, 59 - p.liftA, (x, y) => y >= 57 - p.liftA ? I2 : x < 27 + p.strideA ? K2 : K1);
            return;
        }
        Box(img, 20, 50, 29, 59 - p.liftA, (x, y) => y >= 57 - p.liftA ? (x < 24 ? I3 : I1) : x < 23 ? K2 : x < 27 ? K1 : K0);
        Box(img, 35, 50, 44, 59 - p.liftB, (x, y) => y >= 57 - p.liftB ? (x < 39 ? I2 : I1) : x < 38 ? K1 : K0);
    }

    static void CFace(Img body, Pose p, int b, int tx)
    {
        Color32 eye = p.eyes > 0 ? FGlow : FE;
        if (p.view == 1)
        {
            // back: a ridge of crystals down the spine
            for (int k = 0; k < 4; k++) Spike(body, tx + (k % 2 == 0 ? -1 : 1), 32 + b + k * 5, 7, 3, k % 2 == 0 ? -2 : 2);
            return;
        }
        bool side = p.view == 2;
        int hx = side ? tx - 6 : tx;
        // head: a dark stone block set into the ice shoulders
        Box(body, hx - 8, 24 + b, hx + 8, 37 + b, (x, y) => Stone(x, y, hx, 30 + b, 9, 7));
        // heavy angled brow
        for (int x = hx - 8; x <= hx + 8; x++) { int d = Math.Abs(x - hx); body.Set(x, 28 + b + (d < 3 ? 1 : 0), I3); body.Set(x, 29 + b + (d < 3 ? 1 : 0), FInk); }
        foreach (int ex in side ? new[] { hx - 6 } : new[] { hx - 6, hx + 2 })
        {
            Box(body, ex, 31 + b, ex + 4, 33 + b, (x, y) => FInk);
            if (p.eyes >= 0) { Box(body, ex + 1, 31 + b, ex + 3, 32 + b, (x, y) => eye); body.Set(ex + 1, 31 + b, FGlow); }
        }
        // jaw with icicle teeth
        int m0 = side ? hx - 8 : hx - 6, m1 = side ? hx + 1 : hx + 6;
        Box(body, m0, 35 + b, m1, 38 + b + (p.mouthOpen ? 2 : 0), (x, y) => FMouth);
        for (int x = m0; x <= m1; x++) { if ((x & 1) == 0) body.Set(x, 35 + b, I3); if ((x & 1) == 1 && p.mouthOpen) body.Set(x, 39 + b, I2); }
        // horns: two crystals off the head
        if (side) Spike(body, hx + 4, 24 + b, 10, 2, 4);
        else { Spike(body, hx - 6, 24 + b, 9, 2, -3); Spike(body, hx + 6, 24 + b, 9, 2, 3); }
    }

    static Img ColossusBody(Pose p)
    {
        var body = new Img(64, 64);
        int b = p.bob;
        if (p.rubble)
        {
            foreach (var r in new[] { new[] { 22, 54, 9, 6 }, new[] { 41, 55, 10, 5 }, new[] { 31, 49, 9, 6 }, new[] { 13, 57, 4, 3 }, new[] { 51, 57, 4, 3 } })
                Oval(body, r[0], r[1], r[2], r[3], (x, y) => Facet(r[0] + x, r[1] + y, r[0], r[1], r[2], r[3]));
            Spike(body, 26, 47, 8, 3, -2); Spike(body, 37, 48, 7, 2, 3);
            Box(body, 27, 50, 35, 54, (x, y) => Stone(x, y, 31, 52, 5, 3));
            return Ink(body, FInk);
        }
        bool side = p.view == 2;
        int tx = side ? 30 : 32, rx = side ? 13 : 17;
        var back = new Img(64, 64);
        if (side) ColossusArm(back, 38, 30 + b, p.fistB);
        CLegs(body, p);
        if (!side && !p.fistsFront) { ColossusArm(body, 13, 31 + b, p.fistA); ColossusArm(body, 51, 31 + b, p.fistB); }
        if (p.view == 1 && p.fistsFront) { ColossusArm(body, 13, 31 + b, p.fistA); ColossusArm(body, 51, 31 + b, p.fistB); }
        // torso: a broad faceted ice chest, split for death
        Func<int, int, Color32> chest = (x, y) => Facet(tx + x, 40 + b + y, tx, 40 + b, rx, 13);
        if (p.split > 0)
        {
            Oval(body, tx - p.split, 40 + b, rx, 13, (x, y) => x > 0 ? Clear : chest(x, y));
            Oval(body, tx + p.split, 40 + b + p.split / 2, rx, 13, (x, y) => x <= 0 ? Clear : chest(x, y));
        }
        else Oval(body, tx, 40 + b, rx, 13, chest);
        // snow lying on the shoulders
        for (int x = tx - rx + 3; x <= tx + rx - 3; x++)
            for (int y = 26 + b; y < 34 + b; y++)
                if (body.Get(x, y).a != 0 && body.Get(x, y - 1).a == 0) { body.Set(x, y, N3); if (H(x, y, 71) > 0.4) body.Set(x, y + 1, N2); }
        // a frozen core glowing in the chest (down view only)
        if (p.view == 0) { Oval(body, tx, 45 + b, 3, 3, (x, y) => x * x + y * y <= 2 ? FGlow : FE); }
        CFace(body, p, b, tx);
        if (side) ColossusArm(body, 35, 32 + b, p.fistA);
        else if (p.fistsFront && p.view == 0) { ColossusArm(body, 13, 31 + b, p.fistA); ColossusArm(body, 51, 31 + b, p.fistB); }
        var all = new Img(64, 64);
        all.Blit(Darken(back, 0.72f), 0, 0);
        all.Blit(body, 0, 0);
        var inked = Ink(all, FInk);
        if (p.flash > 0)
            for (int k = 0; k < inked.p.Length; k++)
            {
                var c = inked.p[k];
                if (c.a == 0) continue;
                inked.p[k] = new Color32((byte)(c.r + (255 - c.r) * p.flash), (byte)(c.g + (255 - c.g) * p.flash), (byte)(c.b + (255 - c.b) * p.flash), c.a);
            }
        if (p.lean != 0) { var sh = new Img(64, 64); sh.Blit(inked, p.lean, 0); inked = sh; }
        return inked;
    }

    static Img ColossusCell(Pose p)
    {
        var cell = new Img(64, 64);
        Oval(cell, 32, 60, p.rubble ? 20 : 17, 3, (x, y) => new Color32(30, 50, 90, 80));
        cell.Blit(ColossusBody(p), 0, 0);
        return cell;
    }

    public static string BossCandidate()
    {
        var poses = new[]
        {
            new Pose { view = 0 },
            new Pose { view = 1 },
            new Pose { view = 2, fistA = new[] { 32, 49 }, fistB = new[] { 42, 47 } },
            new Pose { view = 0, fistA = new[] { 16, 8 }, fistB = new[] { 48, 8 }, eyes = 1, mouthOpen = true },
        };
        var warden = Load("D:/My Doc You/Game01/My project/Assets/Art/Rebuild/R2C/Monsters/VineWarden/VineWarden_Sheet.png");
        var sheet = new Img(16 + 5 * 72, 84);
        for (int y = 0; y < sheet.h; y++) for (int x = 0; x < sheet.w; x++) sheet.p[y * sheet.w + x] = Snow(x, y);
        for (int i = 0; i < poses.Length; i++) BlendBlit(sheet, ColossusCell(poses[i]), 8 + i * 72, 12);
        // the Vine Warden at the same scale, for comparison
        var w = new Img(64, 64); for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) w.p[y * 64 + x] = warden.Get(x, y);
        BlendBlit(sheet, w, 8 + 4 * 72, 12);
        sheet.Save(Out + "boss_candidate_v1.png", 4);
        return "ok";
    }

    /// <summary>Frames of one animation in one view, in the R2C order (same poses as the Vine Warden).</summary>
    static List<Pose> ColossusFrames(string anim, int v)
    {
        var list = new List<Pose>();
        bool side = v == 2;
        Func<Pose> P = () => side ? new Pose { view = 2, fistA = new[] { 32, 49 }, fistB = new[] { 42, 47 } } : new Pose { view = v };
        switch (anim)
        {
            case "Idle":
                foreach (int bob in new[] { 0, 1, 1, 0 }) { var p = P(); p.bob = bob; p.fistA[1] += bob; p.fistB[1] += bob; list.Add(p); }
                break;
            case "Walk":
                for (int f = 0; f < 4; f++)
                {
                    var p = P();
                    p.bob = f % 2;
                    int sw = f == 0 ? 2 : f == 2 ? -2 : 0;
                    if (side) { p.strideA = f == 0 ? -3 : f == 2 ? 3 : 0; p.strideB = -p.strideA; p.liftA = f == 1 ? 2 : 0; p.liftB = f == 3 ? 2 : 0; p.fistA[0] -= sw; p.fistB[0] += sw; }
                    else { p.liftA = f == 0 ? 2 : 0; p.liftB = f == 2 ? 2 : 0; p.fistA[1] += sw; p.fistB[1] -= sw; }
                    list.Add(p);
                }
                break;
            case "Attack":
                for (int f = 0; f < 4; f++)
                {
                    var p = P();
                    p.eyes = 1;
                    p.mouthOpen = f >= 1;
                    int[][] a, bb;
                    if (side) { a = new[] { new[] { 26, 20 }, new[] { 28, 8 }, new[] { 10, 55 }, new[] { 22, 44 } }; bb = new[] { new[] { 42, 22 }, new[] { 36, 8 }, new[] { 14, 53 }, new[] { 40, 42 } }; }
                    else if (v == 0) { a = new[] { new[] { 10, 22 }, new[] { 16, 8 }, new[] { 24, 56 }, new[] { 12, 40 } }; bb = new[] { new[] { 54, 22 }, new[] { 48, 8 }, new[] { 40, 56 }, new[] { 52, 40 } }; }
                    else { a = new[] { new[] { 10, 22 }, new[] { 16, 8 }, new[] { 24, 16 }, new[] { 12, 40 } }; bb = new[] { new[] { 54, 22 }, new[] { 48, 8 }, new[] { 40, 16 }, new[] { 52, 40 } }; }
                    p.fistA = a[f]; p.fistB = bb[f];
                    if (f == 2) { p.bob = 2; p.fistsFront = v == 0; }
                    list.Add(p);
                }
                break;
            case "Hurt":
                { var p = P(); p.flash = 0.65f; p.lean = side ? 2 : 0; p.bob = -1; p.eyes = 1; list.Add(p); }
                { var p = P(); p.lean = side ? 1 : 0; list.Add(p); }
                break;
            case "Death":
                { var p = P(); p.flash = 0.45f; p.eyes = 1; list.Add(p); }
                { var p = P(); p.bob = 3; p.eyes = -1; p.fistA[1] = 55; p.fistB[1] = 55; list.Add(p); }
                { var p = P(); p.bob = 7; p.eyes = -1; p.split = 2; p.fistA[1] = 57; p.fistB[1] = 57; list.Add(p); }
                list.Add(new Pose { view = v, rubble = true });
                break;
        }
        return list;
    }

    static readonly string[] BossAnims = { "Idle", "Walk", "Attack", "Hurt", "Death" };

    static Img FrostTelegraph()
    {
        var img = new Img(768, 128);
        Color32 rim = C(90, 170, 230), fill = new Color32(150, 210, 255, 90), hit = new Color32(220, 246, 255, 160), fade = new Color32(190, 230, 255, 60);
        int R = 42;
        for (int cIdx = 0; cIdx < 6; cIdx++)
        {
            int cx = cIdx * 128 + 64, cy = 64;
            int inner = cIdx < 4 ? new[] { 8, 18, 30, 42 }[cIdx] : R;
            Color32 f = cIdx == 4 ? hit : cIdx == 5 ? fade : fill;
            for (int y = -R; y <= R; y++)
            for (int x = -R; x <= R; x++)
            {
                double d = Math.Sqrt(x * x + y * y);
                if (d <= inner) img.Set(cx + x, cy + y, f);
                if (cIdx < 5 && d > R - 1.5 && d <= R) img.Set(cx + x, cy + y, rim);
            }
            if (cIdx < 4)
                for (int a = 0; a < 360; a += 30)
                {
                    // small ice crystals around the rim
                    double r = a * Math.PI / 180;
                    int lx = cx + (int)Math.Round(Math.Cos(r) * (R + 2)), ly = cy + (int)Math.Round(Math.Sin(r) * (R + 2));
                    img.Set(lx, ly, I3); img.Set(lx, ly - 1, I2); img.Set(lx, ly + 1, I1); img.Set(lx - 1, ly, I2); img.Set(lx + 1, ly, I1);
                }
        }
        return img;
    }

    static Img FrostCrack()
    {
        var img = new Img(96, 48);
        var rnd = new System.Random(11);
        for (int arm = 0; arm < 9; arm++)
        {
            double a = arm * Math.PI * 2 / 9 + rnd.NextDouble() * 0.4;
            double x = 48, y = 24;
            int len = 14 + rnd.Next(18);
            for (int k = 0; k < len; k++)
            {
                x += Math.Cos(a) * 1.4; y += Math.Sin(a) * 0.7;
                a += (rnd.NextDouble() - 0.5) * 0.6;
                img.Set((int)x, (int)y, C(40, 80, 130));
                if (k < len / 2) img.Set((int)x, (int)y + 1, I2);
                if (k % 6 == 4) { img.Set((int)x, (int)y - 1, I3); img.Set((int)x, (int)y - 2, Spark); }
            }
        }
        Oval(img, 48, 24, 6, 3, (x, y) => x * x + y * y < 6 ? I3 : C(40, 80, 130));
        return img;
    }

    public static string BossSheet()
    {
        string dir = "D:/My Doc You/Game01/My project/Assets/Art/Rebuild/R2C/Monsters/FrostColossus/";
        Directory.CreateDirectory(dir);
        var sheet = new Img(256, 64 * 15);
        int row = 0;
        foreach (var anim in BossAnims)
            for (int v = 0; v < 3; v++, row++)
            {
                var frames = ColossusFrames(anim, v);
                for (int c = 0; c < frames.Count; c++) sheet.Blit(ColossusCell(frames[c]), c * 64, row * 64);
            }
        sheet.Save(dir + "FrostColossus_Sheet.png", 1);
        FrostTelegraph().Save(dir + "FrostColossus_Telegraph.png", 1);
        FrostCrack().Save(dir + "FrostColossus_Crack.png", 1);
        var prev = new Img(256, 64 * 15);
        for (int y = 0; y < prev.h; y++) for (int x = 0; x < prev.w; x++) prev.p[y * prev.w + x] = Snow(x, y);
        BlendBlit(prev, sheet, 0, 0);
        prev.Save(Out + "boss_sheet_preview.png", 2);
        return "ok rows=" + row;
    }

    // ---- Frost mail item icon (16x16): an ice-plated chest piece ----
    static Img MailIcon()
    {
        var img = new Img(16, 16);
        // body plate
        Box(img, 3, 4, 12, 13, (x, y) => Facet(x, y, 7, 8, 6, 6));
        // shoulders
        Box(img, 1, 3, 4, 6, (x, y) => Facet(x, y, 2, 4, 3, 3));
        Box(img, 11, 3, 14, 6, (x, y) => Facet(x, y, 13, 4, 3, 3));
        // neck opening
        Box(img, 6, 3, 9, 5, (x, y) => Clear);
        Box(img, 6, 4, 9, 4, (x, y) => K1);
        // center ridge and frost core
        for (int y = 6; y < 13; y++) img.Set(7, y, I3);
        img.Set(8, 8, FE); img.Set(8, 9, FGlow); img.Set(9, 9, FE); img.Set(8, 10, FE);
        // snow on the shoulders, crystal spikes
        img.Set(1, 2, N3); img.Set(2, 2, N3); img.Set(13, 2, N3); img.Set(14, 2, N2);
        img.Set(1, 1, I3); img.Set(14, 1, I2);
        // belt
        for (int x = 3; x <= 12; x++) img.Set(x, 12, x == 7 || x == 8 ? N3 : K1);
        return Ink(img, FInk);
    }

    public static string MailArt()
    {
        string asset = "Assets/Art/UI/Game01/Icons/Items/UI_Item_FrostMail.png";
        MailIcon().Save(Path.GetFullPath(asset), 1);
        MailIcon().Save(Out + "mail_icon_preview.png", 12);
        UnityEditor.AssetDatabase.ImportAsset(asset, UnityEditor.ImportAssetOptions.ForceSynchronousImport);
        var src = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath("Assets/Art/UI/Game01/Icons/Items/UI_Item_WardenCharm.png");
        var dst = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(asset);
        if (src == null || dst == null) throw new Exception("importer missing UI_Item_FrostMail");
        var st = new UnityEditor.TextureImporterSettings();
        src.ReadTextureSettings(st);
        dst.SetTextureSettings(st);
        dst.SetPlatformTextureSettings(src.GetDefaultPlatformTextureSettings());
        dst.SaveAndReimport();
        return "ok " + (UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(asset) != null);
    }
}
