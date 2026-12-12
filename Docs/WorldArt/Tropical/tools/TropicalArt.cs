using System;
using System.IO;
using UnityEngine;

// Tropical Field art kit generator (candidate v1). Run outside Assets with:
// unity command script run --file Docs/WorldArt/Tropical/tools/TropicalArt.cs --entry TropicalArt.Candidate
// Hand-placed pixel rules, deterministic hash noise, no anti-aliasing; style matches the Goblin Forest Camp kit
// (soft dithered clusters, no black outline, muted-but-warmer greens).
public static class TropicalArt
{
    const string Out = "D:/My Doc You/Game01/My project/Docs/WorldArt/Tropical/";

    // ---------- palette ----------
    static readonly Color32 Clear = new Color32(0, 0, 0, 0);
    static readonly Color32 G0 = C(52, 104, 70), G1 = C(74, 132, 80), G2 = C(98, 156, 88), G3 = C(132, 182, 100);
    static readonly Color32 J0 = C(30, 70, 62), J1 = C(42, 90, 72), J2 = C(58, 112, 80);
    static readonly Color32 S0 = C(150, 124, 84), S1 = C(184, 158, 108), S2 = C(208, 186, 132), S3 = C(226, 208, 156);
    static readonly Color32 T0 = C(92, 64, 44), T1 = C(124, 88, 58), T2 = C(156, 116, 76), T3 = C(184, 144, 96);
    static readonly Color32 F0 = C(36, 98, 66), F1 = C(56, 128, 78), F2 = C(84, 160, 92), F3 = C(126, 192, 108);
    static readonly Color32 B0 = C(32, 92, 72), B1 = C(48, 120, 88), B2 = C(76, 150, 104), B3 = C(116, 182, 122);
    static readonly Color32 R0 = C(64, 60, 62), R1 = C(92, 88, 86), R2 = C(122, 116, 108), R3 = C(152, 146, 132), RC = C(40, 36, 40);
    static readonly Color32 W0 = C(52, 118, 146), W1 = C(76, 152, 176), W2 = C(124, 196, 210), W3 = C(214, 240, 242);
    static readonly Color32 P0 = C(214, 84, 98), P1 = C(246, 196, 92), Coco = C(110, 78, 50), Spark = C(255, 246, 196);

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
    static Color32 Grass(int x, int y)
    {
        double n = H(x, y, 1), m = H(x / 4, y / 3, 2), k = H(x / 2, y / 2, 21);
        if (n > 0.985) return G3;
        if (n > 0.955 && k > 0.5) return G2;
        if (m < 0.14 && k < 0.45) return G0;
        return G1;
    }

    static Color32 Sand(int x, int y)
    {
        double n = H(x, y, 3);
        if (n > 0.95) return S3;
        if (n < 0.06) return S0;
        if (H(x / 2, y / 2, 4) > 0.82) return S2;
        return S1;
    }

    static Color32 Jungle(int x, int y)
    {
        double n = H(x, y, 5);
        if (n > 0.93) return J2;
        if (H(x / 2, y / 3, 6) < 0.3) return J0;
        return J1;
    }

    // ---------- props ----------
    static Img Palm(int seed, bool flip)
    {
        var img = new Img(56, 72);
        // curved trunk from base (28,70) to crown (34,20)
        for (int t = 0; t <= 50; t++)
        {
            double f = t / 50.0;
            double cx = 28 + 6 * f * f * (flip ? -1 : 1);
            int y = 70 - t;
            int half = f < 0.4 ? 3 : 2;
            for (int dx = -half; dx <= half; dx++)
            {
                var c = dx <= -half + 0 ? T0 : dx >= half ? T2 : T1;
                if (t % 5 == 0 && dx > -half && dx < half) c = T3;
                img.Set((int)Math.Round(cx) + dx, y, c);
            }
            if (t < 3) { img.Set((int)cx - half - 1, y, T0); img.Set((int)cx + half + 1, y, T0); }
        }
        int kx = flip ? 22 : 34, ky = 20;
        // fronds: quadratic arcs with leaflets
        double[] ang = { -2.7, -2.1, -1.3, -0.5, 0.15, 0.75, -3.05 };
        for (int i = 0; i < ang.Length; i++)
        {
            double a = ang[i] + (H(i, seed, 7) - 0.5) * 0.25;
            double len = 20 + H(i, seed, 8) * 6;
            for (int s = 0; s <= len; s++)
            {
                double f = s / len;
                double x = kx + Math.Cos(a) * s;
                double y = ky + Math.Sin(a) * s + f * f * 12; // droop
                int leaf = (int)Math.Round(Math.Sin(Math.PI * Math.Min(1, f * 1.3 + 0.1)) * 4 + 1);
                // leaflets hang below the rib (shaded) and a short lit row above it
                for (int l = 1; l <= leaf; l++)
                {
                    var c = l == leaf ? F0 : l == 1 ? F2 : F1;
                    if (s % 3 == 0 && l == leaf) continue;
                    img.Set((int)x, (int)y + l, c);
                }
                if (leaf > 2 && s % 3 != 1) img.Set((int)x, (int)y - 1, F2);
                img.Set((int)x, (int)y, s < len * 0.6 ? F3 : F2);
            }
        }
        // coconuts
        img.Set(kx - 1, ky + 2, Coco); img.Set(kx, ky + 2, Coco); img.Set(kx + 1, ky + 3, Coco); img.Set(kx - 1, ky + 3, T0);
        return img;
    }

    static Img Broadleaf(int seed, bool flowers)
    {
        var img = new Img(44, 30);
        // overlapping rounded leaves, back to front
        for (int k = 0; k < 22; k++)
        {
            double a = H(k, seed, 9) * Math.PI, r = Math.Sqrt(H(k, seed, 10));
            int cx = 22 + (int)(Math.Cos(a) * r * 15) * (k % 2 == 0 ? 1 : -1), cy = 22 - (int)(Math.Sin(a) * r * 12) + (k > 15 ? 3 : 0);
            int rx = 5 + (int)(H(k, seed, 11) * 3), ry = 3 + (int)(H(k, seed, 12) * 2);
            bool front = cy > 15;
            for (int y = -ry; y <= ry; y++)
            for (int x = -rx; x <= rx; x++)
            {
                double d = (x * x) / (double)(rx * rx) + (y * y) / (double)(ry * ry);
                if (d > 1) continue;
                Color32 c = d > 0.75 ? B0 : y < -ry / 2 ? B2 : B1;
                if (x == 0 && y > -ry) c = B0; // vein
                if (y == -ry + 1 && Math.Abs(x) < rx / 2) c = B3;
                if (!front && c.r == B2.r) c = B1;
                img.Set(cx + x, cy + y, c);
            }
        }
        // base shadow line
        for (int x = 6; x < 38; x++) if (img.Get(x, 27).a > 0 || H(x, 27, seed) > 0.4) img.Set(x, 28, J0);
        if (flowers)
        {
            int[,] f = { { 12, 10 }, { 30, 12 }, { 22, 20 } };
            for (int i = 0; i < 3; i++)
            {
                int x = f[i, 0], y = f[i, 1];
                img.Set(x, y, P1); img.Set(x - 1, y, P0); img.Set(x + 1, y, P0); img.Set(x, y - 1, P0); img.Set(x, y + 1, P0);
            }
        }
        return img;
    }

    static Img CrackedRock()
    {
        var img = new Img(48, 40);
        // irregular stacked blocks
        for (int y = 4; y < 40; y++)
        for (int x = 0; x < 48; x++)
        {
            int row = (y - 4) / 9, off = row % 2 == 0 ? 0 : 7;
            bool seamY = (y - 4) % 9 == 0, seamX = (x + off) % 14 == 0;
            if (x < 1 + (y < 8 ? 2 : 0) || x > 46 - (y < 8 ? 2 : 0)) continue;
            Color32 c = R1;
            double n = H(x, y, 13);
            if (n > 0.9) c = R2; else if (n < 0.08) c = R0;
            if ((y - 4) % 9 == 1) c = R3;
            if (seamY || seamX) c = R0;
            img.Set(x, y, c);
        }
        // moss lip
        for (int x = 2; x < 46; x++)
        {
            int d = 4 + (H(x, 0, 14) > 0.6 ? 1 : 0) + (H(x, 1, 14) > 0.85 ? 2 : 0);
            for (int y = 2; y < d + 1; y++) img.Set(x, y, y == 2 ? G2 : G1);
        }
        // the tell: a jagged crack with dust at its foot
        int[] cx = { 24, 23, 23, 22, 23, 24, 24, 25, 24, 23, 22, 22, 23, 24, 25, 25, 24, 23, 23, 22, 22, 23, 24, 24, 23, 22, 22, 21, 21, 22, 23 };
        for (int i = 0; i < cx.Length; i++)
        {
            img.Set(cx[i], 6 + i, RC);
            if (i % 6 == 2) { img.Set(cx[i] + 1, 6 + i, RC); img.Set(cx[i] + 2, 5 + i, RC); }
            if (i % 7 == 4) { img.Set(cx[i] - 1, 6 + i, RC); img.Set(cx[i] - 2, 7 + i, RC); }
        }
        for (int x = 18; x < 28; x++) if (H(x, 2, 15) > 0.45) img.Set(x, 39, S2);
        return img;
    }

    static Img Waterfall(int frame)
    {
        var img = new Img(28, 60);
        for (int y = 0; y < 52; y++)
        for (int x = 2; x < 26; x++)
        {
            int lane = (int)(H(x, 0, 22) * 7) + 9;
            int phase = (y - frame * 4 + (int)(H(x, 1, 23) * 40)) % lane;
            if (phase < 0) phase += lane;
            Color32 c = H(x, 2, 24) < 0.25 ? W0 : W1;
            if (phase < 3) c = W2;
            if (phase == 0 && H(x, y / 6, 25) > 0.5) c = W3;
            if (x == 2 || x == 25) c = W0;
            img.Set(x, y, c);
        }
        // foam pool
        for (int y = 50; y < 60; y++)
        for (int x = 0; x < 28; x++)
        {
            double d = Math.Abs(x - 13.5) / 14.0 + (y - 50) / 14.0;
            if (d > 1) continue;
            double n = H(x + frame * 7, y, 16);
            img.Set(x, y, n > 0.55 ? W3 : n > 0.25 ? W2 : W1);
        }
        return img;
    }

    static Img Sparkle()
    {
        var img = new Img(7, 7);
        img.Set(3, 0, Spark); img.Set(3, 1, Spark); img.Set(3, 5, Spark); img.Set(3, 6, Spark);
        img.Set(0, 3, Spark); img.Set(1, 3, Spark); img.Set(5, 3, Spark); img.Set(6, 3, Spark);
        img.Set(3, 3, C(255, 255, 255)); img.Set(2, 2, P1); img.Set(4, 4, P1);
        return img;
    }

    // ---------- candidate board ----------
    public static string Candidate()
    {
        const int W = 320, Hh = 180;
        var scene = new Img(W, Hh);
        // ground: grass, jungle band at top, winding sand path
        for (int y = 0; y < Hh; y++)
        for (int x = 0; x < W; x++)
        {
            double edge = 34 + Math.Sin(x * 0.09) * 5 + H(x, 0, 17) * 3;
            double pathX = 150 + Math.Sin(y * 0.035) * 40 + (y < 60 ? (60 - y) * 1.1 : 0);
            double dp = Math.Abs(x - pathX);
            Color32 c = y < edge ? Jungle(x, y) : Grass(x, y);
            if (y >= edge - 2 && y < edge && H(x, y, 18) > 0.5) c = G0;
            if (y >= edge && dp < 13 + H(x, y, 19) * 2) c = Sand(x, y);
            else if (y >= edge && dp < 15 && H(x, y, 20) > 0.5) c = G0;
            scene.Set(x, y, c);
        }
        // cliff with waterfall on the left
        var rock = CrackedRock();
        for (int i = 0; i < 2; i++) scene.Blit(rock, 4 + i * 44, 18);
        var fall = Waterfall(0);
        scene.Blit(fall, 96, 6);
        // the cracked wall (secret) on the right
        scene.Blit(rock, 254, 20);
        // palms and bushes
        scene.Blit(Palm(1, false), 186, 40);
        scene.Blit(Palm(2, true), 40, 70);
        scene.Blit(Palm(3, false), 268, 96);
        scene.Blit(Broadleaf(4, false), 18, 140);
        scene.Blit(Broadleaf(5, true), 210, 132);
        // the secret bush hides a gap: a half-visible chest corner and a sparkle tell
        for (int y = 112; y < 122; y++) for (int x = 120; x < 132; x++) scene.Set(x, y, y == 112 ? T3 : x == 120 || x == 131 ? T0 : T1);
        scene.Blit(Broadleaf(6, false), 106, 100);
        scene.Blit(Sparkle(), 122, 98);
        scene.Save(Out + "candidate_v1_scene.png", 4);

        // parts board: each asset at 1x position, saved 4x
        var parts = new Img(330, 84);
        for (int i = 0; i < parts.p.Length; i++) parts.p[i] = C(40, 44, 52);
        int x0 = 4;
        foreach (var a in new[] { Palm(1, false), Broadleaf(6, true), CrackedRock(), Waterfall(0), Waterfall(1), Waterfall(2), Sparkle() })
        {
            parts.Blit(a, x0, 82 - a.h);
            x0 += a.w + 6;
        }
        var tiles = new Img(16, 16);
        for (int t = 0; t < 3; t++)
        {
            for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++)
                tiles.Set(x, y, t == 0 ? Grass(x, y) : t == 1 ? Sand(x, y) : Jungle(x, y));
            parts.Blit(tiles, x0 + t * 18, 66);
        }
        parts.Save(Out + "candidate_v1_parts.png", 4);
        return "ok " + Out;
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

    // Camp colours to tropical: teal greens warm toward leaf green, dirt becomes sand, water turns turquoise.
    static Color32 Tropicalize(Color32 c)
    {
        if (c.a == 0) return c;
        Color.RGBToHSV(c, out float h, out float sat, out float v);
        float deg = h * 360f;
        if (sat < 0.12f) return c;
        if (deg >= 70f && deg < 185f) { deg = Mathf.Lerp(deg, 112f, 0.55f); sat = Mathf.Min(1f, sat * 1.12f); v = Mathf.Min(1f, v * 1.05f); }
        else if (deg >= 12f && deg < 60f) { deg = 40f; sat *= 0.72f; v = Mathf.Min(1f, v * 1.28f + 0.04f); }
        else if (deg >= 185f && deg < 250f) { deg = 184f; sat = Mathf.Min(1f, sat * 1.1f); v = Mathf.Min(1f, v * 1.08f); }
        var o = (Color32)Color.HSVToRGB(deg / 360f, sat, v);
        o.a = c.a;
        return o;
    }

    static Img Recolor(Img src)
    {
        var o = new Img(src.w, src.h);
        for (int i = 0; i < src.p.Length; i++) o.p[i] = Tropicalize(src.p[i]);
        return o;
    }

    // Palm for an 80x72 tree slot (pivot 0.5, 0.028 => base near (40, 70)). Trunk and fronds go to separate images.
    static void PalmKit(int seed, int lean, out Img trunk, out Img canopy)
    {
        trunk = new Img(80, 72);
        canopy = new Img(80, 72);
        int len = 46 + seed % 3 * 4;
        int kx = 40, ky = 70 - len;
        for (int t = 0; t <= len; t++)
        {
            double f = t / (double)len;
            int cx = (int)Math.Round(40 + lean * f * f);
            int y = 70 - t;
            int half = f < 0.35 ? 3 : 2;
            for (int dx = -half; dx <= half; dx++)
            {
                var c = dx == -half ? T0 : dx == half ? T2 : T1;
                if (t % 5 == 0 && dx > -half && dx < half) c = T3;
                trunk.Set(cx + dx, y, c);
            }
            if (t < 3) { trunk.Set(cx - half - 1, y, T0); trunk.Set(cx + half + 1, y, T0); }
            if (t == len) kx = cx;
        }
        double[] ang = { -2.75, -2.25, -1.6, -1.0, -0.45, 0.1, 0.65, -3.1 };
        for (int i = 0; i < ang.Length; i++)
        {
            double a = ang[i] + (H(i, seed, 7) - 0.5) * 0.3;
            double ln = 22 + H(i, seed, 8) * 8;
            for (int st = 0; st <= ln; st++)
            {
                double f = st / ln;
                double x = kx + Math.Cos(a) * st * 1.15;
                double y = ky + Math.Sin(a) * st * 0.8 + f * f * 13;
                int leaf = (int)Math.Round(Math.Sin(Math.PI * Math.Min(1, f * 1.3 + 0.1)) * 4 + 1);
                for (int l = 1; l <= leaf; l++)
                {
                    var c = l == leaf ? F0 : l == 1 ? F2 : F1;
                    if (st % 3 == 0 && l == leaf) continue;
                    canopy.Set((int)x, (int)y + l, c);
                }
                if (leaf > 2 && st % 3 != 1) canopy.Set((int)x, (int)y - 1, F2);
                canopy.Set((int)x, (int)y, st < ln * 0.6 ? F3 : F2);
            }
        }
        canopy.Set(kx - 1, ky + 2, Coco); canopy.Set(kx, ky + 2, Coco); canopy.Set(kx + 1, ky + 3, Coco); canopy.Set(kx - 1, ky + 3, T0);
    }

    // Broadleaf bush for a 36x26 slot (pivot 0.5, 0): a dense dome of rounded leaves.
    static Img BushKit(int seed, bool flowers, int tone)
    {
        var img = new Img(36, 26);
        Color32 d = tone == 2 ? J0 : B0, m = tone == 2 ? J1 : B1, l = tone == 2 ? B1 : B2, hi = tone == 2 ? B2 : B3;
        if (tone == 1) { d = C(28, 96, 86); m = C(44, 124, 106); l = C(70, 154, 124); hi = C(110, 184, 146); }
        for (int k = 0; k < 20; k++)
        {
            double a = H(k, seed, 9) * Math.PI, r = Math.Sqrt(H(k, seed, 10));
            int cx = 18 + (int)(Math.Cos(a) * r * 11) * (k % 2 == 0 ? 1 : -1), cy = 17 - (int)(Math.Sin(a) * r * 9) + (k > 13 ? 3 : 0);
            int rx = 4 + (int)(H(k, seed, 11) * 3), ry = 3 + (int)(H(k, seed, 12) * 2);
            for (int y = -ry; y <= ry; y++)
            for (int x = -rx; x <= rx; x++)
            {
                double q = (x * x) / (double)(rx * rx) + (y * y) / (double)(ry * ry);
                if (q > 1) continue;
                Color32 c = q > 0.72 ? d : y < -ry / 2 ? l : m;
                if (x == 0 && y > -ry) c = d;
                if (y == -ry + 1 && Math.Abs(x) < rx / 2) c = hi;
                img.Set(cx + x, cy + y, c);
            }
        }
        for (int x = 5; x < 31; x++) if (img.Get(x, 24).a > 0) img.Set(x, 25, J0);
        if (flowers)
        {
            int[,] f = { { 10, 9 }, { 25, 11 }, { 17, 18 } };
            for (int i = 0; i < 3; i++)
            {
                int x = f[i, 0], y = f[i, 1];
                img.Set(x, y, P1); img.Set(x - 1, y, P0); img.Set(x + 1, y, P0); img.Set(x, y - 1, P0); img.Set(x, y + 1, P0);
            }
        }
        return img;
    }

    static void Write(Img img, string rel, string campTwin)
    {
        string path = Res + rel;
        img.Save(path, 1);
        string asset = "Assets/Resources/World/OutdoorMaps/" + rel;
        UnityEditor.AssetDatabase.ImportAsset(asset, UnityEditor.ImportAssetOptions.ForceSynchronousImport);
        var src = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath("Assets/Resources/World/OutdoorMaps/" + campTwin);
        var dst = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(asset);
        if (src == null || dst == null) throw new Exception("importer missing " + rel);
        var s = new UnityEditor.TextureImporterSettings();
        src.ReadTextureSettings(s);
        dst.SetTextureSettings(s);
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
            Write(Recolor(Load(file)), "Tropical/Ground/" + name, "Camp/Ground/" + name);
            n++;
        }
        foreach (var name in new[] { "Tree_LeafDark", "Tree_TealDark" })
            foreach (var part in new[] { "_Canopy", "_Trunk" })
            {
                Write(Recolor(Load(camp + "Trees/" + name + part + ".png")), "Tropical/Trees/" + name + part + ".png", "Camp/Trees/" + name + part + ".png");
                n++;
            }
        foreach (var name in new[] { "Tree_Shadow", "Stump" })
        {
            Write(Recolor(Load(camp + "Trees/" + name + ".png")), "Tropical/Trees/" + name + ".png", "Camp/Trees/" + name + ".png");
            n++;
        }
        var palms = new[] { ("Tree_Leaf", 1, 7), ("Tree_Teal", 2, -6), ("Tree_TealCool", 3, 4) };
        foreach (var (name, seed, lean) in palms)
        {
            PalmKit(seed, lean, out var trunk, out var canopy);
            Write(trunk, "Tropical/Trees/" + name + "_Trunk.png", "Camp/Trees/" + name + "_Trunk.png");
            Write(canopy, "Tropical/Trees/" + name + "_Canopy.png", "Camp/Trees/" + name + "_Canopy.png");
            n += 2;
        }
        Write(BushKit(6, true, 0), "Tropical/Trees/Bush_Leaf.png", "Camp/Trees/Bush_Leaf.png");
        Write(BushKit(4, false, 1), "Tropical/Trees/Bush_Teal.png", "Camp/Trees/Bush_Teal.png");
        Write(BushKit(5, false, 2), "Tropical/Trees/Bush_Dark.png", "Camp/Trees/Bush_Dark.png");
        n += 3;

        // manifest: shared rows as in Camp, Camp/Ground + Camp/Trees rows pointed at Tropical, Camp/Props dropped
        var lines = File.ReadAllLines(Res + "Camp_ArtKit_Manifest.txt");
        var o = new System.Text.StringBuilder();
        foreach (var line in lines)
        {
            if (line.StartsWith("Camp/Props/")) continue;
            o.Append(line.StartsWith("Camp/") ? "Tropical/" + line.Substring(5) : line).Append('\n');
        }
        File.WriteAllText(Res + "Tropical_ArtKit_Manifest.txt", o.ToString());
        UnityEditor.AssetDatabase.ImportAsset("Assets/Resources/World/OutdoorMaps/Tropical_ArtKit_Manifest.txt");
        return "wrote " + n + " sprites + manifest";
    }
    static Img Rubble()
    {
        var img = new Img(48, 18);
        int[,] rocks = { { 8, 12, 6, 4 }, { 20, 13, 8, 5 }, { 33, 12, 7, 4 }, { 42, 14, 4, 3 }, { 14, 15, 4, 2 }, { 27, 16, 5, 2 } };
        for (int i = 0; i < rocks.GetLength(0); i++)
        {
            int cx = rocks[i, 0], cy = rocks[i, 1], rx = rocks[i, 2], ry = rocks[i, 3];
            for (int y = -ry; y <= ry; y++)
            for (int x = -rx; x <= rx; x++)
            {
                double q = (x * x) / (double)(rx * rx) + (y * y) / (double)(ry * ry);
                if (q > 1) continue;
                img.Set(cx + x, cy + y, q > 0.7 ? R0 : y < 0 ? R2 : R1);
            }
        }
        for (int x = 2; x < 46; x++) if (H(x, 3, 26) > 0.55) img.Set(x, 17, S2);
        for (int x = 4; x < 44; x++) if (H(x, 4, 27) > 0.8) img.Set(x, 4 + (int)(H(x, 5, 27) * 5), R3);
        return img;
    }

    public static string SecretsArt()
    {
        Write(CrackedRock(), "Tropical/Props/Rock_Cracked.png", "Shared/Props/Crate.png");
        Write(Rubble(), "Tropical/Props/Rock_Rubble.png", "Shared/Props/Crate.png");
        Write(Sparkle(), "Tropical/Props/Sparkle.png", "Shared/Props/Crate.png");
        return "ok";
    }
    /// <summary>Jungle idol home decor: a carved stone totem with moss, a leaf crown and glowing eyes. 18x30, y down.</summary>
    static Img Idol()
    {
        var img = new Img(18, 30);
        Color32 E = C(150, 236, 170), M = C(78, 146, 84);
        // plinth
        for (int y = 26; y < 30; y++) for (int x = 1; x < 17; x++) img.Set(x, y, y == 26 ? R3 : y == 29 ? R0 : (x < 3 || x > 14) ? R1 : R2);
        // body
        for (int y = 7; y < 26; y++)
        for (int x = 3; x < 15; x++)
        {
            Color32 c = x == 3 || x == 14 ? R0 : x < 6 ? R1 : x > 11 ? R1 : R2;
            if (H(x, y, 41) > 0.86) c = R3;
            img.Set(x, y, c);
        }
        // brow ridge and eye sockets
        for (int x = 4; x < 14; x++) img.Set(x, 11, R3);
        for (int x = 4; x < 14; x++) img.Set(x, 12, RC);
        foreach (int ex in new[] { 5, 10 })
        {
            for (int y = 13; y < 16; y++) for (int x = ex; x < ex + 3; x++) img.Set(x, y, RC);
            img.Set(ex + 1, 14, E); img.Set(ex + 1, 13, Spark);
        }
        // nose and wide mouth with teeth
        for (int y = 15; y < 19; y++) { img.Set(8, y, R3); img.Set(9, y, R1); }
        for (int x = 5; x < 13; x++) { img.Set(x, 20, RC); img.Set(x, 22, RC); }
        for (int x = 5; x < 13; x++) img.Set(x, 21, (x & 1) == 0 ? R3 : RC);
        img.Set(4, 21, RC); img.Set(13, 21, RC);
        // belly band
        for (int x = 3; x < 15; x++) img.Set(x, 24, (x % 3) == 0 ? R3 : R0);
        // moss on the shoulders and top
        for (int y = 7; y < 10; y++) for (int x = 3; x < 15; x++) if (H(x, y, 43) > 0.35 || y == 7) img.Set(x, y, y == 7 ? M : F1);
        for (int y = 16; y < 26; y++) { if (H(3, y, 44) > 0.6) img.Set(3, y, F1); if (H(14, y, 45) > 0.55) img.Set(14, y, M); }
        // leaf crown
        int[,] leaves = { { 2, 6, -1 }, { 5, 3, 0 }, { 9, 1, 0 }, { 12, 3, 0 }, { 15, 6, 1 } };
        for (int i = 0; i < leaves.GetLength(0); i++)
        {
            int lx = leaves[i, 0], ly = leaves[i, 1], d = leaves[i, 2];
            for (int k = 0; k <= 6 - ly; k++)
            {
                int x = lx + (d * k) / 2, y = ly + k;
                img.Set(x, y, k == 0 ? F3 : F2);
                img.Set(x + 1, y, F0);
            }
        }
        img.Set(9, 0, P1); img.Set(8, 1, P0); img.Set(10, 1, P0);
        // dark outline like the other garden decor, drawn on a canvas one pixel larger each side
        var o = new Img(20, 31);
        o.Blit(img, 1, 0);
        Color32 ink = C(52, 36, 32);
        var mark = new System.Collections.Generic.List<int>();
        for (int y = 0; y < o.h; y++)
        for (int x = 0; x < o.w; x++)
        {
            if (o.Get(x, y).a != 0) continue;
            if (o.Get(x - 1, y).a != 0 || o.Get(x + 1, y).a != 0 || o.Get(x, y - 1).a != 0 || o.Get(x, y + 1).a != 0) mark.Add(y * o.w + x);
        }
        foreach (int i in mark) o.p[i] = ink;
        return o;
    }

    public static string IdolArt()
    {
        string asset = "Assets/Resources/World/HomeDistrict/Garden/DC_TropIdol.png";
        Idol().Save(Path.GetFullPath(asset), 1);
        UnityEditor.AssetDatabase.ImportAsset(asset, UnityEditor.ImportAssetOptions.ForceSynchronousImport);
        var src = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath("Assets/Resources/World/HomeDistrict/Garden/DC_Statue.png");
        var dst = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(asset);
        if (src == null || dst == null) throw new Exception("importer missing DC_TropIdol");
        var st = new UnityEditor.TextureImporterSettings();
        src.ReadTextureSettings(st);
        dst.SetTextureSettings(st);
        dst.SetPlatformTextureSettings(src.GetDefaultPlatformTextureSettings());
        dst.SaveAndReimport();
        return "ok " + (UnityEngine.Resources.Load<UnityEngine.Sprite>("World/HomeDistrict/Garden/DC_TropIdol") != null);
    }
}
