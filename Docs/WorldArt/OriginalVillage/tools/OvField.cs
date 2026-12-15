// GAME01 home ground per owner's reference (clip 28 style): flat green grass, light sand clearing with a jagged
// saw-tooth grass edge outlined in dark green, and rounded farm plots placed on the cleared sand. Original art.
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    static readonly Color FgGrass = C(0x6EA87E), FgGrass2 = C(0x68A278), FgBlade = C(0x84BC92), FgBladeDk = C(0x5C946C);
    static readonly Color FgRim = C(0x3E7052), FgRimIn = C(0x5C9670), FgRim2 = C(0x4A7E5C);
    static readonly Color FdSand = C(0xD4A47A), FdSand2 = C(0xCA9870), FdSandDk = C(0xBC8A64), FdPebble = C(0xE2B88C);
    static readonly Color PlOut = C(0x4A3020), PlIn = C(0x7E4E2E), PlFill = C(0x9E6638), PlFill2 = C(0x9A633A), PlHi = C(0xAE7444);

    // grass texture (flat + sparse "v" blades)
    static Color GrassPx(int x, int y)
    {
        int h = Hash(x / 5, y / 4, 101) % 9;
        Color c = PNoise2(x, y, 512, 512, 16, 16, 103) < 0.35 ? FgGrass2 : FgGrass;
        int bx = x % 5, by = y % 4;
        if (h == 0 && by == 1 && (bx == 1 || bx == 3)) c = FgBlade;
        if (h == 0 && by == 2 && bx == 2) c = FgBladeDk;
        if (h == 1 && by == 1 && bx == 2) c = FgBlade;
        return c;
    }

    static Color SandPx(int x, int y)
    {
        double n = PNoise2(x, y, 512, 512, 24, 24, 31);
        Color c = n < 0.32 ? FdSand2 : FdSand;
        if (n < 0.2) c = FdSandDk;
        int h = Hash(x, y, 33) % 97;
        if (h == 0) c = FdPebble; else if (h == 1) c = FdSandDk;
        return c;
    }

    // L1 BFS distance from every pixel where seed is true
    static int[] L1(bool[] seed, int W, int H)
    {
        var d = new int[W * H]; var q = new int[W * H]; int head = 0, tail = 0;
        for (int i = 0; i < W * H; i++) { if (seed[i]) { d[i] = 0; q[tail++] = i; } else d[i] = int.MaxValue; }
        while (head < tail)
        {
            int i = q[head++], x = i % W, y = i / W, nd = d[i] + 1;
            if (x > 0 && d[i - 1] > nd) { d[i - 1] = nd; q[tail++] = i - 1; }
            if (x < W - 1 && d[i + 1] > nd) { d[i + 1] = nd; q[tail++] = i + 1; }
            if (y > 0 && d[i - W] > nd) { d[i - W] = nd; q[tail++] = i - W; }
            if (y < H - 1 && d[i + W] > nd) { d[i + W] = nd; q[tail++] = i + W; }
        }
        return d;
    }

    // cut 45-degree chamfers into every square corner: opening (convex dirt corners) then closing (concave ones)
    public static bool[] ChamferMask(Func<int, int, bool> dirt, int W, int H, int r)
    {
        var m = new bool[W * H];
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) m[y * W + x] = dirt(x, y);
        var notM = new bool[W * H]; for (int i = 0; i < m.Length; i++) notM[i] = !m[i];
        var dg = L1(notM, W, H); var er = new bool[W * H]; for (int i = 0; i < m.Length; i++) er[i] = dg[i] > r;
        var de = L1(er, W, H); var op = new bool[W * H]; for (int i = 0; i < m.Length; i++) op[i] = de[i] <= r;
        var dd = L1(op, W, H); var dl = new bool[W * H]; for (int i = 0; i < m.Length; i++) dl[i] = dd[i] > r;
        var dn = L1(dl, W, H); var cl = new bool[W * H]; for (int i = 0; i < m.Length; i++) cl[i] = dn[i] > r;
        return cl;
    }

    // round every square corner: Euclidean opening (convex dirt corners) then closing (concave ones), disc radius r
    static bool[] Morph(bool[] m, int W, int H, int r, bool dilate)
    {
        var o = new bool[W * H];
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            bool hit = !dilate;
            for (int dy = -r; dy <= r && (dilate ? !hit : hit); dy++) for (int dx = -r; dx <= r; dx++)
            {
                if (dx * dx + dy * dy > r * r) continue;
                int xx = x + dx, yy = y + dy;
                bool v = (xx < 0 || yy < 0 || xx >= W || yy >= H) ? m[y * W + x] : m[yy * W + xx];   // outside = same as here
                if (dilate && v) { hit = true; break; }
                if (!dilate && !v) { hit = false; break; }
            }
            o[y * W + x] = hit;
        }
        return o;
    }

    public static bool[] RoundMask(Func<int, int, bool> dirt, int W, int H, int r)
    {
        var m = new bool[W * H];
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) m[y * W + x] = dirt(x, y);
        m = Morph(Morph(m, W, H, r, false), W, H, r, true);      // opening
        m = Morph(Morph(m, W, H, r, true), W, H, r, false);      // closing
        return m;
    }

    // Render: dirt(x,y) = cleared sand. Grass overhangs the sand with saw teeth (depth 1..6 px) and a dark rim.
    public static Px FieldGround(int W, int H, Func<int, int, bool> dirt0)
    {
        var cm = RoundMask(dirt0, W, H, 12);
        Func<int, int, bool> dirt = (x, y) => x >= 0 && y >= 0 && x < W && y < H && cm[y * W + x];
        // distance (L1, px) from each sand pixel to the nearest grass pixel
        var dist = new int[W * H];
        var q = new int[W * H]; int head = 0, tail = 0;
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { int i = y * W + x; if (!dirt(x, y)) { dist[i] = 0; q[tail++] = i; } else dist[i] = int.MaxValue; }
        while (head < tail)
        {
            int i = q[head++], x = i % W, y = i / W, nd = dist[i] + 1;
            if (x > 0 && dist[i - 1] > nd) { dist[i - 1] = nd; q[tail++] = i - 1; }
            if (x < W - 1 && dist[i + 1] > nd) { dist[i + 1] = nd; q[tail++] = i + 1; }
            if (y > 0 && dist[i - W] > nd) { dist[i - W] = nd; q[tail++] = i - W; }
            if (y < H - 1 && dist[i + W] > nd) { dist[i + W] = nd; q[tail++] = i + W; }
        }
        // grass mask including the teeth: a sand pixel close to grass becomes grass if inside a tooth
        var grass = new bool[W * H];
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            int i = y * W + x;
            if (dist[i] == 0) { grass[i] = true; continue; }
            grass[i] = dist[i] <= ToothDepth(x + y);
        }
        var o = new Px(W, H);
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            int i = y * W + x;
            if (!grass[i]) { o.S(x, y, SandPx(x, y)); continue; }
            bool rim = (x > 0 && !grass[i - 1]) || (x < W - 1 && !grass[i + 1]) || (y > 0 && !grass[i - W]) || (y < H - 1 && !grass[i + W]);
            bool rim2 = !rim && ((x > 2 && !grass[i - 3]) || (x < W - 3 && !grass[i + 3]) || (y > 2 && !grass[i - 3 * W]) || (y < H - 3 && !grass[i + 3 * W]) || (x > 1 && !grass[i - 2]) || (x < W - 2 && !grass[i + 2]) || (y > 1 && !grass[i - 2 * W]) || (y < H - 2 && !grass[i + 2 * W]));
            bool rimB = !rim && ((x > 0 && !grass[i - 1 - (i % W == 0 ? 0 : 0)] ) );
            bool rimTwo = !rim && ((x > 1 && !grass[i - 2]) || (x < W - 2 && !grass[i + 2]) || (y > 1 && !grass[i - 2 * W]) || (y < H - 2 && !grass[i + 2 * W]));
            o.S(x, y, rim ? FgRim : (rimTwo ? FgRim2 : (rim2 ? FgRimIn : GrassPx(x, y))));
        }
        // raised grass (light from the top-left):
        //  - south-facing edge: dark underside of the turf, a 2 px earth face, then a soft cast shadow on the sand
        //  - grass on the left of sand: a thin shadow to the right
        //  - north-facing edge: a light band just inside the rim (sun on the turf top)
        var face0 = C(0x3A6248); var face1 = C(0x8A6444); var face2 = C(0x74543A);
        var lit = C(0x86BE92);
        var res = new Px(W, H);
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) res.P[x, y] = o.P[x, y];
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            int i = y * W + x;
            if (grass[i])
            {
                // light band: grass pixel whose 2nd/3rd pixel above is sand (north-facing), inside the dark rim
                bool nearTop = (y > 1 && !grass[i - 2 * W]) || (y > 2 && !grass[i - 3 * W]);
                bool rimHere = (y > 0 && !grass[i - W]);
                if (nearTop && !rimHere) res.S(x, y, lit);
                continue;
            }
            // sand pixel: how far below the nearest grass above it?
            int k = 0; while (k < 7 && y - k - 1 >= 0 && !grass[i - (k + 1) * W]) k++;
            bool underGrass = y - k - 1 >= 0 && grass[i - (k + 1) * W];
            if (underGrass && k == 0) { res.S(x, y, face0); continue; }
            if (underGrass && k == 1) { res.S(x, y, face1); continue; }
            if (underGrass && (k == 2 || k == 3)) { res.S(x, y, k == 2 ? face2 : C(0x684A34)); continue; }
            var c = o.G(x, y);
            if (underGrass && k <= 6) { int pct = k == 4 ? 76 : (k == 5 ? 85 : 93); res.S(x, y, Color.FromArgb(255, c.R * pct / 100, c.G * pct / 100, c.B * pct / 100)); continue; }
            // shadow to the right of grass on the left
            if (x > 0 && grass[i - 1]) { res.S(x, y, Color.FromArgb(255, c.R * 84 / 100, c.G * 82 / 100, c.B * 80 / 100)); continue; }
            if (x > 1 && grass[i - 2]) { res.S(x, y, Color.FromArgb(255, c.R * 92 / 100, c.G * 91 / 100, c.B * 90 / 100)); }
        }
        return res;
    }

    // irregular saw edge: wavy base + two overlapping sharp tooth trains with random size per segment
    static double ToothDepth(int param)
    {
        // tidy scalloped border: round bumps of ~7 px, 3 px deep, base line only waves a little
        double wob = 1.2 * PNoise2(param, 0, 4096, 1, 128, 1, 51);
        double period = 7.0;
        double fr = param / period - Math.Floor(param / period);
        double t = 2 * fr - 1;                                                       // -1..1 across one bump
        double bump = Math.Sqrt(Math.Max(0, 1 - t * t)) * (2.6 + (Hash((int)Math.Floor(param / period), 1, 53) % 2) * 0.6);
        return 1 + wob + bump;
    }
    // rounded farm plot w x h px (multiples of 16), dark outline, inner bevel, soft blotches. 9-slice friendly.
    public static Px FarmPlot(int w, int h, int seed)
    {
        var px = new Px(w, h);
        int r = 4;
        Func<int, int, bool> inside = (x, y) =>
        {
            int cx = x < r ? r : (x > w - 1 - r ? w - 1 - r : x), cy = y < r ? r : (y > h - 1 - r ? h - 1 - r : y);
            double dx = x - cx, dy = y - cy; return dx * dx + dy * dy <= r * r + 1;
        };
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            if (!inside(x, y)) continue;
            bool edge = !inside(x - 1, y) || !inside(x + 1, y) || !inside(x, y - 1) || !inside(x, y + 1);
            bool edge2 = !edge && (!inside(x - 2, y) || !inside(x + 2, y) || !inside(x, y - 2) || !inside(x, y + 2));
            Color c;
            if (edge) c = PlOut;
            else if (edge2) c = (y < h / 2 && x < w - 3) ? PlIn : PlIn;
            else
            {
                double n = PNoise2(x, y, 256, 256, 16, 16, seed);
                c = n < 0.35 ? PlFill2 : PlFill;
                if (y == 2 && x > 3 && x < w - 4) c = PlHi;                 // lit inner top line
            }
            px.S(x, y, c);
        }
        return px;
    }

    public static void PreviewField(string heroPng, string outPng)
    {
        const int W = 176, H = 208;
        var hero = LoadPx(heroPng);
        // cleared sand area (expanded land), with the left/top grass border like the reference
        Func<int, int, bool> dirt = (x, y) => x > 34 && y > 16 && !(x > 150 && y > 190) && !(x < 70 && y > 196);
        var o = FieldGround(W, H, dirt);
        Blit(o, FarmPlot(96, 48, 3), 64, 46);
        Blit(o, FarmPlot(96, 48, 7), 64, 112);
        Feet(o, hero, 56, 136);
        // a flower on the grass like the reference
        o.S(10, 92, FlYellow); o.S(9, 93, FlYellow); o.S(11, 93, FlYellow); o.S(10, 94, FgBladeDk);
        var big = new Px(W * 3, H * 3);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = o.P[x / 3, y / 3];
        big.Save(outPng);
    }
}








