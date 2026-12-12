using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Three region titans, each with its own body: Magma (hunched boulder with a smoking crater on its back and lava
// seams), Coral (low turtle shell crowned with coral branches, head thrust forward, pincers), Storm (tall marble
// knight hovering on a cloud swirl, cloud wings, gold crest and a lightning halo).
// Same Pose fields and frame lists as the Frost Colossus (FrozenArt.cs), so all 15 rows keep their timing.
// unity command script run --file Docs/WorldArt/Regions/tools/TitanArt.cs --entry TitanArt.Candidate
// unity command script run --file Docs/WorldArt/Regions/tools/TitanArt.cs --entry TitanArt.Sheets
public static class TitanArt
{
    const string Root = "D:/My Doc You/Game01/My project/";
    static readonly Color32 Clear = new Color32(0, 0, 0, 0);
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

    static void Oval(Img img, int cx, int cy, int rx, int ry, Func<int, int, Color32> paint)
    {
        for (int y = -ry; y <= ry; y++)
        for (int x = -rx; x <= rx; x++)
            if ((x * x) / (double)(rx * rx) + (y * y) / (double)(ry * ry) <= 1.0) { var c = paint(x, y); if (c.a != 0) img.Set(cx + x, cy + y, c); }
    }

    static void Box(Img img, int x0, int y0, int x1, int y1, Func<int, int, Color32> paint)
    {
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) img.Set(x, y, paint(x, y));
    }

    static void Line(Img img, int x0, int y0, int x1, int y1, int half, Func<int, int, Color32> paint)
    {
        int n = Math.Max(1, Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)));
        bool steep = Math.Abs(y1 - y0) >= Math.Abs(x1 - x0);
        for (int k = 0; k <= n; k++)
        {
            int x = x0 + (x1 - x0) * k / n, y = y0 + (y1 - y0) * k / n;
            for (int w = -half; w <= half; w++) { if (steep) img.Set(x + w, y, paint(w, k)); else img.Set(x, y + w, paint(w, k)); }
        }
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

    // light from the top left, 4 steps
    static Color32 Shade(Color32[] r, int x, int y, int cx, int cy, int rx, int ry)
    {
        double nx = (x - cx) / (double)Math.Max(1, rx), ny = (y - cy) / (double)Math.Max(1, ry);
        double l = -0.6 * nx - 0.8 * ny;
        return l > 0.55 ? r[3] : l > 0.05 ? r[2] : l > -0.5 ? r[1] : r[0];
    }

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
        public int split;
        public bool rubble;
        public int frame;           // frame index inside its animation (cloud swirl / smoke)
    }

    // ================= Magma Titan =================
    static readonly Color32[] MR = { C(30, 22, 26), C(54, 40, 42), C(84, 60, 56), C(118, 88, 74) };
    static readonly Color32[] ML = { C(170, 40, 20), C(232, 98, 26), C(255, 172, 52), C(255, 238, 150) };
    static readonly Color32 MSmoke = C(96, 88, 92), MSmokeL = C(132, 124, 126), MInk = C(18, 10, 12);

    static Color32 MagmaRock(int x, int y, int cx, int cy, int rx, int ry)
    {
        var c = Shade(MR, x, y, cx, cy, rx, ry);
        // lava seams: a jagged network through the rock
        double s = Math.Abs(Math.Sin(x * 0.55 + Math.Sin(y * 0.4) * 1.6) + Math.Cos(y * 0.5 + x * 0.12));
        if (s < 0.09) return H(x, y, 71) > 0.5 ? ML[2] : ML[1];
        if (s < 0.16 && H(x, y, 72) > 0.6) return ML[0];
        return c;
    }

    static void MagmaFist(Img img, int fx, int fy)
    {
        Oval(img, fx, fy, 7, 6, (x, y) => MagmaRock(fx + x, fy + y, fx, fy, 7, 6));
        for (int k = -4; k <= 4; k += 4) { img.Set(fx + k, fy + 2, ML[2]); img.Set(fx + k, fy + 3, ML[1]); }
    }

    static void MagmaArm(Img img, int sx, int sy, int[] fist)
    {
        Line(img, sx, sy + 2, fist[0], fist[1] - 3, 4, (w, k) => Math.Abs(w) == 4 ? MR[0] : w < -1 ? MR[2] : (k % 7 == 3 && w == 0) ? ML[1] : MR[1]);
        MagmaFist(img, fist[0], fist[1]);
    }

    static void Crater(Img img, int cx, int top, Pose p)
    {
        // a squat cone with a glowing rim and a lava pool
        for (int y = 0; y < 8; y++)
        {
            int half = 4 + y;
            for (int x = -half; x <= half; x++) img.Set(cx + x, top + y, x < -half / 2 ? MR[2] : x < half / 2 ? MR[1] : MR[0]);
        }
        Box(img, cx - 3, top, cx + 3, top + 1, (x, y) => y == top ? ML[3] : ML[2]);
        img.Set(cx - 4, top, ML[1]); img.Set(cx + 4, top, ML[1]);
        // smoke puffs drift up with the frame
        int f = p.frame % 4;
        int[,] puffs = { { -2, -4, 2 }, { 2, -8, 3 }, { -1, -13, 2 } };
        for (int i = 0; i < 3; i++)
        {
            int px = cx + puffs[i, 0] + (f % 2 == 0 ? 0 : 1), py = top + puffs[i, 1] - f, r = puffs[i, 2];
            Oval(img, px, py, r, r, (x, y) => x + y < 0 ? MSmokeL : MSmoke);
        }
    }

    static Img MagmaBody(Pose p)
    {
        var body = new Img(64, 64);
        var back = new Img(64, 64);
        int b = p.bob;
        if (p.rubble)
        {
            Oval(body, 32, 57, 20, 3, (x, y) => Math.Abs(x) < 12 ? ML[1] : ML[0]);
            foreach (var r in new[] { new[] { 20, 53, 7, 5 }, new[] { 41, 54, 8, 4 }, new[] { 31, 49, 8, 6 }, new[] { 12, 56, 3, 2 }, new[] { 52, 56, 3, 2 } })
                Oval(body, r[0], r[1], r[2], r[3], (x, y) => MagmaRock(r[0] + x, r[1] + y, r[0], r[1], r[2], r[3]));
            Oval(body, 33, 44, 2, 2, (x, y) => MSmoke);
            return Ink(body, MInk);
        }
        bool side = p.view == 2;
        int tx = side ? 30 : 32;
        // legs: short and wide
        if (side)
        {
            Box(body, 34 + p.strideB, 50, 42 + p.strideB, 59 - p.liftB, (x, y) => y >= 58 - p.liftB ? MR[0] : MR[1]);
            Box(body, 22 + p.strideA, 50, 31 + p.strideA, 59 - p.liftA, (x, y) => y >= 58 - p.liftA ? MR[0] : x < 25 + p.strideA ? MR[2] : MR[1]);
        }
        else
        {
            Box(body, 18, 50, 28, 59 - p.liftA, (x, y) => y >= 58 - p.liftA ? MR[0] : x < 21 ? MR[2] : MR[1]);
            Box(body, 36, 50, 46, 59 - p.liftB, (x, y) => y >= 58 - p.liftB ? MR[0] : x < 39 ? MR[1] : MR[0]);
        }
        if (side) MagmaArm(back, 40, 28 + b, p.fistB);
        if (!side && !p.fistsFront) { MagmaArm(body, 12, 29 + b, p.fistA); MagmaArm(body, 52, 29 + b, p.fistB); }
        if (p.view == 1 && p.fistsFront) { MagmaArm(body, 12, 29 + b, p.fistA); MagmaArm(body, 52, 29 + b, p.fistB); }
        // hunched boulder torso: wide at the shoulders, low head
        int rx = side ? 15 : 19;
        if (p.split > 0)
        {
            Oval(body, tx - p.split, 40 + b, rx, 13, (x, y) => x > 0 ? Clear : MagmaRock(tx + x, 40 + b + y, tx, 40 + b, rx, 13));
            Oval(body, tx + p.split, 40 + b + p.split / 2, rx, 13, (x, y) => x <= 0 ? Clear : MagmaRock(tx + x, 40 + b + y, tx, 40 + b, rx, 13));
        }
        else Oval(body, tx, 40 + b, rx, 13, (x, y) => MagmaRock(tx + x, 40 + b + y, tx, 40 + b, rx, 13));
        // shoulder humps
        if (!side) foreach (int sx in new[] { tx - 12, tx + 12 }) Oval(body, sx, 28 + b, 9, 7, (x, y) => MagmaRock(sx + x, 28 + b + y, sx, 28 + b, 9, 7));
        else Oval(body, tx + 5, 28 + b, 10, 7, (x, y) => MagmaRock(tx + 5 + x, 28 + b + y, tx + 5, 28 + b, 10, 7));
        // crater on the back between the shoulders
        if (p.split == 0) Crater(body, side ? tx + 6 : tx, 15 + b, p);
        // head sunk low between the shoulders
        if (p.view != 1)
        {
            int hx = side ? tx - 9 : tx;
            Box(body, hx - 6, 30 + b, hx + 6, 38 + b, (x, y) => Shade(MR, x, y, hx, 34 + b, 7, 5));
            Color32 eye = p.eyes > 0 ? ML[3] : ML[2];
            if (p.eyes >= 0)
            {
                if (side) Box(body, hx - 5, 32 + b, hx - 2, 33 + b, (x, y) => eye);
                else { Box(body, hx - 5, 32 + b, hx - 2, 33 + b, (x, y) => eye); Box(body, hx + 2, 32 + b, hx + 5, 33 + b, (x, y) => eye); }
            }
            Box(body, side ? hx - 6 : hx - 4, 36 + b, side ? hx - 1 : hx + 4, 36 + b + (p.mouthOpen ? 2 : 0), (x, y) => p.mouthOpen ? ML[2] : ML[0]);
        }
        else
        {
            // back: lava seams run down the spine into the crater
            for (int y = 26 + b; y < 50 + b; y++) { body.Set(tx, y, ML[(y / 3) % 2 == 0 ? 2 : 1]); if (y % 4 == 0) body.Set(tx + 1, y, ML[1]); }
        }
        // chest core glow (down view)
        if (p.view == 0 && p.split == 0) { Oval(body, tx, 44 + b, 3, 2, (x, y) => x * x + y * y <= 1 ? ML[3] : ML[2]); }
        if (side) MagmaArm(body, 34, 31 + b, p.fistA);
        else if (p.fistsFront && p.view == 0) { MagmaArm(body, 12, 29 + b, p.fistA); MagmaArm(body, 52, 29 + b, p.fistB); }
        return Finish(back, body, p, MInk);
    }

    // ================= Coral Titan =================
    static readonly Color32[] CS = { C(10, 50, 70), C(18, 90, 108), C(40, 138, 146), C(108, 198, 188) };
    static readonly Color32[] CC = { C(136, 38, 68), C(198, 78, 100), C(240, 128, 130), C(255, 196, 178) };
    static readonly Color32[] CB = { C(96, 74, 56), C(140, 112, 82), C(186, 160, 118), C(222, 204, 160) };
    static readonly Color32 CPearl = C(255, 242, 206), CPearlL = C(255, 255, 240), CInk = C(10, 22, 32);

    static Color32 ShellPlate(int x, int y, int cx, int cy, int rx, int ry)
    {
        var c = Shade(CS, x, y, cx, cy, rx, ry);
        // hex plate seams
        int u = ((x - cx + 40) / 6), v = ((y - cy + 40 + (u % 2) * 3) / 6);
        bool seam = (x - cx + 40) % 6 == 0 || (y - cy + 40 + (u % 2) * 3) % 6 == 0;
        if (seam) return CS[0];
        if (H(u, v, 81) > 0.8) return CS[Math.Min(3, Array.IndexOf(CS, c) + 1)];
        return c;
    }

    static void CoralBranch(Img img, int bx, int by, int h, int lean, int seed)
    {
        int x = bx, y = by;
        for (int k = 0; k < h; k++)
        {
            x = bx + lean * k / h + (k % 4 == 2 ? (seed % 2 == 0 ? 1 : -1) : 0);
            y = by - k;
            img.Set(x, y, CC[1]); img.Set(x + 1, y, CC[0]); img.Set(x - 1, y, CC[2]);
            if (k == h / 2) for (int j = 1; j <= h / 3; j++) { img.Set(x - j, y - j, CC[2]); img.Set(x - j, y - j + 1, CC[1]); }
            if (k == h * 3 / 4) for (int j = 1; j <= h / 4; j++) { img.Set(x + j, y - j, CC[1]); img.Set(x + j + 1, y - j, CC[0]); }
        }
        img.Set(x, y - 1, CC[3]);
    }

    static void Claw(Img img, int fx, int fy, bool open)
    {
        // a heavy pincer: lower jaw and an upper hook
        Oval(img, fx, fy, 5, 4, (x, y) => Shade(CC, fx + x, fy + y, fx, fy, 5, 4));
        int gap = open ? 3 : 1;
        for (int k = 0; k < 6; k++)
        {
            img.Set(fx - 4 + k, fy - 4 - gap - (k < 3 ? k / 2 : 2 - (k - 3) / 2), CC[2]);
            img.Set(fx - 4 + k, fy - 3 - gap - (k < 3 ? k / 2 : 2 - (k - 3) / 2), CC[1]);
        }
        img.Set(fx + 2, fy - 4 - gap, CC[3]);
    }

    static void CoralArm(Img img, int sx, int sy, int[] fist, bool open)
    {
        Line(img, sx, sy + 2, fist[0], fist[1] - 2, 2, (w, k) => w == -2 ? CB[2] : w == 2 ? CB[0] : (k % 5 == 2 ? CB[0] : CB[1]));
        Claw(img, fist[0], fist[1], open);
    }

    static Img CoralBody(Pose p)
    {
        var body = new Img(64, 64);
        var back = new Img(64, 64);
        int b = p.bob;
        bool open = p.mouthOpen;
        if (p.rubble)
        {
            Oval(body, 32, 53, 18, 7, (x, y) => ShellPlate(32 + x, 53 + y, 32, 53, 18, 7));
            CoralBranch(body, 24, 48, 7, -3, 1); CoralBranch(body, 36, 47, 6, 3, 2);
            Oval(body, 12, 57, 3, 2, (x, y) => CC[1]); Oval(body, 53, 57, 3, 2, (x, y) => CC[1]);
            return Ink(body, CInk);
        }
        bool side = p.view == 2;
        int tx = side ? 32 : 32;
        // legs: short, splayed, sandy
        // stubby turtle legs with three toe claws
        Action<int, int> leg = (lx, ly) =>
        {
            Oval(body, lx, ly, 5, 4, (x, y) => Shade(CS, lx + x, ly + y, lx, ly, 5, 4));
            for (int k = -3; k <= 3; k += 3) body.Set(lx + k, ly + 4, CB[3]);
        };
        if (side) { leg(39 + p.strideB, 55 - p.liftB); leg(25 + p.strideA, 55 - p.liftA); }
        else { leg(16, 55 - p.liftA); leg(48, 55 - p.liftB); }
        if (side) CoralArm(back, 40, 40 + b, p.fistB, open);
        if (!side && !p.fistsFront) { CoralArm(body, 11, 40 + b, p.fistA, open); CoralArm(body, 53, 40 + b, p.fistB, open); }
        if (p.view == 1 && p.fistsFront) { CoralArm(body, 11, 40 + b, p.fistA, open); CoralArm(body, 53, 40 + b, p.fistB, open); }
        // low wide dome shell
        int rx = side ? 18 : 21;
        if (p.split > 0)
        {
            Oval(body, tx - p.split, 40 + b, rx, 12, (x, y) => x > 0 ? Clear : ShellPlate(tx + x, 40 + b + y, tx, 40 + b, rx, 12));
            Oval(body, tx + p.split, 40 + b + p.split / 2, rx, 12, (x, y) => x <= 0 ? Clear : ShellPlate(tx + x, 40 + b + y, tx, 40 + b, rx, 12));
        }
        else Oval(body, tx, 40 + b, rx, 12, (x, y) => ShellPlate(tx + x, 40 + b + y, tx, 40 + b, rx, 12));
        // shell rim
        for (int x = tx - rx + 2; x <= tx + rx - 2; x++) { body.Set(x, 50 + b, CB[2]); body.Set(x, 51 + b, CB[0]); }
        // coral crown growing from the shell
        if (p.split == 0)
        {
            if (side) { CoralBranch(body, tx + 4, 30 + b, 14, 3, 1); CoralBranch(body, tx + 12, 32 + b, 10, 5, 2); CoralBranch(body, tx - 4, 31 + b, 9, -2, 3); }
            else { CoralBranch(body, tx - 10, 31 + b, 12, -4, 1); CoralBranch(body, tx, 29 + b, 16, 0, 2); CoralBranch(body, tx + 10, 31 + b, 12, 4, 3); CoralBranch(body, tx - 17, 35 + b, 7, -3, 4); CoralBranch(body, tx + 17, 35 + b, 7, 3, 5); }
        }
        // head thrust forward and low, with a fin crest and pearl eyes
        if (p.view != 1)
        {
            int hx = side ? tx - 19 : tx, hy = side ? 42 + b : 45 + b;
            Oval(body, hx, hy, side ? 6 : 7, 5, (x, y) => Shade(CB, hx + x, hy + y, hx, hy, 7, 5));
            for (int k = 0; k < 5; k++) { body.Set(hx - 2 + k, hy - 6 - (k == 2 ? 2 : k == 1 || k == 3 ? 1 : 0), CC[2]); body.Set(hx - 2 + k, hy - 5, CC[1]); }
            Color32 eye = p.eyes > 0 ? CPearlL : CPearl;
            if (p.eyes >= 0)
            {
                if (side) { body.Set(hx - 3, hy - 1, eye); body.Set(hx - 2, hy - 1, eye); }
                else { body.Set(hx - 3, hy - 1, eye); body.Set(hx - 4, hy - 1, eye); body.Set(hx + 3, hy - 1, eye); body.Set(hx + 4, hy - 1, eye); }
            }
            Box(body, side ? hx - 5 : hx - 3, hy + 2, side ? hx - 1 : hx + 3, hy + 2 + (p.mouthOpen ? 1 : 0), (x, y) => CInk);
        }
        if (side) CoralArm(body, 26, 42 + b, p.fistA, open);
        else if (p.fistsFront && p.view == 0) { CoralArm(body, 11, 40 + b, p.fistA, open); CoralArm(body, 53, 40 + b, p.fistB, open); }
        return Finish(back, body, p, CInk);
    }

    // ================= Storm Titan =================
    static readonly Color32[] SM = { C(116, 112, 148), C(166, 164, 196), C(210, 210, 232), C(246, 246, 255) };
    static readonly Color32[] SG = { C(150, 108, 30), C(210, 164, 50), C(246, 214, 100), C(255, 244, 180) };
    static readonly Color32[] SCl = { C(176, 188, 220), C(214, 222, 244), C(240, 244, 252), C(255, 255, 255) };
    static readonly Color32 SBolt = C(130, 226, 255), SBoltW = C(236, 252, 255), SInk = C(36, 36, 66);

    static void CloudPuffs(Img img, int cx, int cy, int spread, int frame, int seed)
    {
        for (int k = 0; k < 6; k++)
        {
            int px = cx + (int)((H(k, seed, 91) - 0.5) * spread * 2) + ((frame + k) % 2 == 0 ? 0 : 1);
            int py = cy + (int)((H(k, seed, 92) - 0.5) * 6);
            int r = 3 + (int)(H(k, seed, 93) * 3);
            Oval(img, px, py, r + 1, r, (x, y) => x + y < -2 ? SCl[3] : y < 0 ? SCl[2] : y < r / 2 ? SCl[1] : SCl[0]);
        }
    }

    static void Wing(Img img, int sx, int sy, int dir, int frame)
    {
        int flap = frame % 2;
        for (int k = 0; k < 4; k++)
        {
            int px = sx + dir * (4 + k * 5), py = sy - 2 + k * 3 - (k == 3 ? flap : 0);
            int r = 6 - k;
            Oval(img, px, py, r + 1, r, (x, y) => y < -r / 2 ? SCl[3] : y < 1 ? SCl[2] : SCl[1]);
        }
    }

    static void StormArm(Img img, int sx, int sy, int[] fist, bool blazing)
    {
        Line(img, sx, sy + 2, fist[0], fist[1] - 3, 2, (w, k) => w == -2 ? SM[3] : w == 2 ? SM[0] : (k % 6 == 4 ? SG[1] : SM[1]));
        Oval(img, fist[0], fist[1], 4, 4, (x, y) => x * x + y * y <= 2 ? SBoltW : SBolt);
        if (blazing)
            for (int k = 0; k < 4; k++) { img.Set(fist[0] - 6 + k, fist[1] - 5 + (k % 2), SBoltW); img.Set(fist[0] + 3 + k, fist[1] - 3 - (k % 2), SBolt); }
        Box(img, sx - 3, sy - 2, sx + 3, sy + 2, (x, y) => y == sy - 2 ? SG[3] : SG[1]);
    }

    static Img StormBody(Pose p)
    {
        var body = new Img(64, 64);
        var back = new Img(64, 64);
        int b = p.bob;
        if (p.rubble)
        {
            CloudPuffs(body, 32, 55, 14, 0, 7);
            Box(body, 27, 49, 37, 54, (x, y) => y == 49 ? SG[3] : Shade(SG, x, y, 32, 51, 5, 3));
            body.Set(32, 47, SG[2]); body.Set(32, 48, SG[1]);
            return Ink(body, SInk);
        }
        bool side = p.view == 2;
        int tx = side ? 31 : 32;
        // lightning halo behind the head
        Oval(back, tx + (side ? -2 : 0), 16 + b, 11, 7, (x, y) =>
        {
            double q = (x * x) / 121.0 + (y * y) / 49.0;
            return q > 0.72 ? ((x + y + p.frame) % 3 == 0 ? SBoltW : SBolt) : Clear;
        });
        // cloud wings behind the shoulders
        if (!side) { Wing(back, tx - 10, 26 + b, -1, p.frame); Wing(back, tx + 10, 26 + b, 1, p.frame); }
        else Wing(back, tx + 6, 26 + b, 1, p.frame);
        if (side) StormArm(back, 38, 27 + b, p.fistB, p.eyes > 0);
        // cloud swirl in place of legs
        CloudPuffs(body, tx, 54, 12, p.frame + p.liftA + p.liftB, 3);
        if (!side && !p.fistsFront) { StormArm(body, 19, 27 + b, p.fistA, p.eyes > 0); StormArm(body, 45, 27 + b, p.fistB, p.eyes > 0); }
        if (p.view == 1 && p.fistsFront) { StormArm(body, 19, 27 + b, p.fistA, p.eyes > 0); StormArm(body, 45, 27 + b, p.fistB, p.eyes > 0); }
        // tall tapering torso: broad shoulders, narrow waist
        int split = p.split;
        for (int y = 24; y <= 48; y++)
        {
            int half = (side ? 8 : 12) - (y - 24) * (side ? 3 : 6) / 24;
            for (int x = -half; x <= half; x++)
            {
                int off = split > 0 ? (x <= 0 ? -split : split) : 0;
                var c = Shade(SM, x, y - 34, 0, 0, half + 1, 12);
                if (x == 0 && !side) c = SG[1];
                if (y == 24 || y == 25) c = SG[2];
                if (y == 44) c = SG[0];
                body.Set(tx + x + off, y + b + (split > 0 && x > 0 ? split / 2 : 0), c);
            }
        }
        // head: helmet with a tall gold crest
        if (split == 0)
        {
            int hx = side ? tx - 3 : tx;
            Box(body, hx - 5, 13 + b, hx + 5, 23 + b, (x, y) => Shade(SM, x, y, hx, 17 + b, 6, 6));
            for (int k = 0; k < 8; k++) { body.Set(hx + (side ? 2 : 0), 12 + b - k, SG[k < 2 ? 1 : 2]); body.Set(hx + (side ? 3 : 1), 12 + b - k + 1, SG[1]); }
            if (!side) foreach (int d in new[] { -1, 1 }) for (int k = 0; k < 4; k++) body.Set(hx + d * (6 + k / 2), 15 + b - k, SG[2]);
            if (p.view != 1)
            {
                // visor slit with glowing eyes
                Box(body, side ? hx - 5 : hx - 4, 17 + b, side ? hx - 1 : hx + 4, 18 + b, (x, y) => SInk);
                if (p.eyes >= 0)
                {
                    Color32 eye = p.eyes > 0 ? SBoltW : SBolt;
                    if (side) { body.Set(hx - 4, 17 + b, eye); body.Set(hx - 3, 17 + b, eye); }
                    else { body.Set(hx - 3, 17 + b, eye); body.Set(hx - 2, 17 + b, eye); body.Set(hx + 2, 17 + b, eye); body.Set(hx + 3, 17 + b, eye); }
                }
                if (p.mouthOpen) Box(body, side ? hx - 4 : hx - 2, 21 + b, side ? hx - 2 : hx + 2, 21 + b, (x, y) => SBolt);
                // chest gem
                if (!side) Oval(body, tx, 32 + b, 2, 2, (x, y) => x * x + y * y <= 1 ? SBoltW : SBolt);
            }
        }
        if (side) StormArm(body, 28, 28 + b, p.fistA, p.eyes > 0);
        else if (p.fistsFront && p.view == 0) { StormArm(body, 19, 27 + b, p.fistA, p.eyes > 0); StormArm(body, 45, 27 + b, p.fistB, p.eyes > 0); }
        return Finish(back, body, p, SInk);
    }

    static Img Finish(Img back, Img body, Pose p, Color32 ink)
    {
        var all = new Img(64, 64);
        all.Blit(Darken(back, 0.75f), 0, 0);
        all.Blit(body, 0, 0);
        var inked = Ink(all, ink);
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

    // ================= frames (same as FrozenArt.ColossusFrames) =================
    static List<Pose> Frames(string anim, int v)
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
        for (int i = 0; i < list.Count; i++) list[i].frame = i;
        return list;
    }

    static readonly string[] Anims = { "Idle", "Walk", "Attack", "Hurt", "Death" };

    static readonly (string folder, Func<Pose, Img> body, string ground)[] Titans =
    {
        ("MagmaTitan", MagmaBody, "Volcanic"),
        ("CoralTitan", CoralBody, "Aquatic"),
        ("StormTitan", StormBody, "Sky"),
    };

    static Img Cell(Func<Pose, Img> body, Pose p)
    {
        var cell = new Img(64, 64);
        Oval(cell, 32, 60, p.rubble ? 20 : 17, 3, (x, y) => new Color32(20, 20, 30, 80));
        cell.Blit(body(p), 0, 0);
        return cell;
    }

    static Img Ground(string region, int w, int h)
    {
        var fill = Load(Root + "Assets/Resources/World/OutdoorMaps/" + region + "/Ground/Fill_Grass.png");
        var img = new Img(w, h);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) img.p[y * w + x] = fill.Get(x % 16 + 16 * ((x / 16 + y / 16) % 4), y % 16);
        return img;
    }

    /// <summary>Review sheet: each titan Down / Up / Side idle, arms raised, slam; one row per titan.</summary>
    public static string Candidate()
    {
        var sheet = new Img(5 * 70 + 10, 3 * 72 + 8);
        for (int t = 0; t < Titans.Length; t++)
        {
            var g = Ground(Titans[t].ground, sheet.w, 72);
            sheet.Blit(g, 0, 4 + t * 72);
            var poses = new List<Pose>
            {
                Frames("Idle", 0)[0], Frames("Idle", 1)[0], Frames("Idle", 2)[0], Frames("Attack", 0)[1], Frames("Attack", 0)[2],
            };
            for (int i = 0; i < poses.Count; i++) BlendBlit(sheet, Cell(Titans[t].body, poses[i]), 8 + i * 70, 8 + t * 72);
        }
        sheet.Save(Root + "Docs/WorldArt/Regions/titans_candidate_v1.png", 3);
        return "ok";
    }

    /// <summary>Full 15-row sheets into each titan folder (same file names as before, so the import script re-slices them).</summary>
    public static string Sheets()
    {
        foreach (var (folder, body, ground) in Titans)
        {
            var sheet = new Img(256, 64 * 15);
            int row = 0;
            foreach (var anim in Anims)
                for (int v = 0; v < 3; v++, row++)
                {
                    var frames = Frames(anim, v);
                    for (int c = 0; c < frames.Count; c++) sheet.Blit(Cell(body, frames[c]), c * 64, row * 64);
                }
            sheet.Save(Root + "Assets/Art/Rebuild/R2C/Monsters/" + folder + "/" + folder + "_Sheet.png", 1);
            var prev = Ground(ground, 256, 64 * 15);
            BlendBlit(prev, sheet, 0, 0);
            prev.Save(Root + "Docs/WorldArt/Regions/" + folder + "_sheet_preview.png", 2);
        }
        return "ok";
    }
}
