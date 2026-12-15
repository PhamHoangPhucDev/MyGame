// GAME01 Original Village town dressing v2: richer cobbles, kerb stones, tree variants, bushes and small props.
// System.Drawing, C# 5. Needs OvArt.cs + OvGround.cs. Run (PowerShell, project root):
// $T="Docs\WorldArt\OriginalVillage\tools"; Add-Type -Path "$T\OvArt.cs","$T\OvBuildings.cs","$T\OvPeople.cs","$T\OvGround.cs","$T\OvTown.cs" -ReferencedAssemblies System.Drawing; [Ov]::RunTown("Assets\Resources\World\OriginalVillage")
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    // cobbles: same 12 px stones, wider warm/cool tone range, deeper grout
    static readonly Color Cb1 = C(0xB9AE98), Cb2 = C(0xA89D88), Cb3 = C(0xC4BBA6), Cb4 = C(0x9F988C), Cb5 = C(0xB3A285);
    static readonly Color CbGrout = C(0x6F665A), CbShade = C(0x8E8474), CbLite = C(0xD6CDB8), CbMoss = C(0x6F8A4A);
    // kerb
    static readonly Color KbTop = C(0xCFCBC0), KbMid = C(0xAAA69C), KbDark = C(0x6E6A64), KbJoint = C(0x5A5650);
    // foliage
    static readonly Color FOut = C(0x24452C), FDeep = C(0x2F6036), FShade = C(0x3A7642), FBase = C(0x4E9450), FLite = C(0x68AE62), FHi = C(0x8CC47A);
    static readonly Color POut = C(0x1E3A30), PShade = C(0x2C5A44), PBase = C(0x3C7652), PLite = C(0x56966A), PHi = C(0x78B482);
    static readonly Color Bark = C(0x6A4630), BarkDark = C(0x4A2E20), BarkLite = C(0x8A6044);

    // 96 px seamless cobble (6x6 cells of 16 px), 8x8 stones = 12 px each.
    public static Px CobbleV2(int seed)
    {
        const int N = 96, G = 8;
        var px = new Px(N, N);
        var ptx = new double[G * G]; var pty = new double[G * G]; var tone = new Color[G * G];
        double cell = N / (double)G;
        Color[] tones = { Cb1, Cb1, Cb2, Cb3, Cb4, Cb5, Cb2, Cb1 };
        for (int j = 0; j < G; j++) for (int i = 0; i < G; i++)
        {
            int k = j * G + i;
            ptx[k] = (i + 0.2 + (Hash(i, j, seed) % 600) / 1000.0) * cell;
            pty[k] = (j + 0.2 + (Hash(i, j, seed + 7) % 600) / 1000.0) * cell;
            // gentle large-scale wear: some areas lighter (foot traffic), some darker
            double wear = PNoise((int)ptx[k], (int)pty[k], N, 3, seed + 21);
            tone[k] = tones[Hash(i, j, seed + 3) % tones.Length];
            if (wear < 0.3 && Hash(i, j, seed + 5) % 2 == 0) tone[k] = Cb4;
            if (wear > 0.7 && Hash(i, j, seed + 6) % 2 == 0) tone[k] = Cb3;
        }
        var owner = new int[N, N]; var edge = new bool[N, N];
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            double d1 = 1e9, d2 = 1e9; int best = 0;
            for (int k = 0; k < G * G; k++)
            for (int oy = -1; oy <= 1; oy++) for (int ox = -1; ox <= 1; ox++)
            {
                double dx = (x + 0.5) - (ptx[k] + ox * N), dy = ((y + 0.5) - (pty[k] + oy * N)) * 1.15;
                double d = Math.Sqrt(dx * dx + dy * dy);
                if (d < d1) { d2 = d1; d1 = d; best = k; } else if (d < d2) d2 = d;
            }
            owner[x, y] = best; edge[x, y] = d2 - d1 < 1.5;
        }
        var round = new bool[N, N];
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            if (edge[x, y]) { round[x, y] = true; continue; }
            int n = 0;
            if (edge[(x + N - 1) % N, y]) n++; if (edge[(x + 1) % N, y]) n++;
            if (edge[x, (y + N - 1) % N]) n++; if (edge[x, (y + 1) % N]) n++;
            round[x, y] = n >= 3;
        }
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            if (round[x, y])
            {
                // grout, with a little moss where it is darkest
                px.S(x, y, Hash(x, y, seed + 13) % 23 == 0 ? CbMoss : CbGrout);
                continue;
            }
            int xl = (x + N - 1) % N, xr = (x + 1) % N, yu = (y + N - 1) % N, yd = (y + 1) % N;
            bool top = round[x, yu] || round[xl, y];
            bool bot = round[x, yd] || round[xr, y];
            bool bot2 = round[x, (y + 2) % N];
            Color t = tone[owner[x, y]];
            Color c = t;
            if (top && !bot) c = Lighten(t, 22);
            else if (bot) c = CbShade;
            else if (bot2 && !top) c = Mix(t, CbShade);
            int h = Hash(x, y, seed + 11) % 53;
            if (h == 0) c = CbShade; else if (h == 1) c = Lighten(t, 12);
            px.S(x, y, c);
        }
        // a few hairline cracks across single stones
        for (int i = 0; i < 6; i++)
        {
            int k = Hash(i, 9, seed) % (G * G);
            int cx = (int)ptx[k], cy = (int)pty[k];
            for (int s = -2; s <= 2; s++) { int x = ((cx + s) % N + N) % N, y = ((cy + (s * (i % 2 == 0 ? 1 : -1)) / 2) % N + N) % N; if (!round[x, y]) px.S(x, y, CbShade); }
        }
        return px;
    }

    static Color Lighten(Color c, int d) { return Color.FromArgb(255, Math.Min(255, c.R + d), Math.Min(255, c.G + d), Math.Min(255, c.B + d)); }

    // Kerb on a cobble cell, along the side that touches grass. side: 0 N, 1 E, 2 S, 3 W. 4 px deep.
    public static Px Kerb(int side)
    {
        var px = new Px(16, 16);
        bool vertical = side == 1 || side == 3;
        for (int i = 0; i < 16; i++)
        {
            bool joint = i == 7 || i == 15;
            for (int k = 0; k < 4; k++)
            {
                Color c;
                if (joint) c = KbJoint;
                else if (k == 0) c = KbMid;            // outer lip (grass side)
                else if (k == 1) c = KbTop;            // top face
                else if (k == 2) c = KbMid;
                else c = KbDark;                       // drop to the cobbles
                if (!joint && k == 1 && (i == 0 || i == 8)) c = Lighten(KbTop, 14);
                if (!joint && k == 2 && Hash(i, side, 5) % 6 == 0) c = KbDark;
                Put(px, side, i, k, c);
            }
            // cast shadow on the cobbles below a north / west kerb
            if (side == 0 || side == 3) Put(px, side, i, 4, Color.FromArgb(60, 30, 24, 18));
            // grass tuft spilling over the lip now and then
            if (Hash(i / 2, side, 9) % 4 == 0) Put(px, side, i, 0, GrMid);
        }
        return px;
    }

    // Outer kerb corner (grass only diagonal): 4x4 block. corner: 0 NW, 1 NE, 2 SE, 3 SW.
    public static Px KerbCorner(int corner)
    {
        var px = new Px(16, 16);
        int sx = (corner == 1 || corner == 2) ? 1 : 0, sy = corner >= 2 ? 1 : 0;
        for (int j = 0; j < 4; j++) for (int i = 0; i < 4; i++)
        {
            Color c = (i == 3 || j == 3) ? KbDark : (i == 0 || j == 0 ? KbMid : KbTop);
            px.S(sx == 0 ? i : 15 - i, sy == 0 ? j : 15 - j, c);
        }
        return px;
    }

    // canopy made of overlapping blobs, shaded per blob from the top-left, then outlined
    static void Canopy(Px px, int[,] blobs, Color hi, Color lite, Color baseC, Color shade, Color deep, Color outline, int seed)
    {
        int n = blobs.GetLength(0);
        for (int b = 0; b < n; b++)
        {
            int bx = blobs[b, 0], by = blobs[b, 1], r = blobs[b, 2];
            for (int y = by - r; y <= by + r; y++) for (int x = bx - r; x <= bx + r; x++)
            {
                double dx = x - bx, dy = (y - by) * 1.1;
                double d = Math.Sqrt(dx * dx + dy * dy);
                if (d > r) continue;
                double l = (dx + dy) / r;               // -1 top-left .. 1 bottom-right
                Color c = baseC;
                if (l < -0.75 && d > r * 0.45) c = hi;
                else if (l < -0.25) c = lite;
                else if (l > 0.7) c = deep;
                else if (l > 0.25) c = shade;
                if (Hash(x, y, seed) % 13 == 0) c = (c == lite || c == hi) ? baseC : lite;   // leaf grain
                px.S(x, y, c);
            }
        }
        px.Outline(outline);
    }

    // 80 x 72 round oak, same canvas + bottom-centre pivot as Tree_Forest_C (TreeForestCFoot fits it).
    public static Px TreeOak(int seed)
    {
        var px = new Px(80, 72);
        // trunk + root flare
        px.R(36, 44, 8, 26, Bark); px.VL(36, 44, 69, BarkLite); px.VL(43, 44, 69, BarkDark); px.VL(41, 50, 66, BarkDark);
        px.R(33, 67, 14, 3, Bark); px.HL(33, 46, 69, BarkDark); px.S(32, 69, BarkDark); px.S(47, 69, BarkDark);
        px.R(30, 48, 3, 2, Bark); px.R(45, 46, 4, 2, Bark);       // stub branches
        int[,] blobs = { { 40, 26, 17 }, { 25, 32, 12 }, { 55, 31, 13 }, { 32, 16, 11 }, { 50, 15, 11 }, { 40, 38, 12 }, { 20, 24, 8 }, { 61, 22, 8 } };
        var canopy = new Px(80, 72);
        Canopy(canopy, blobs, FHi, FLite, FBase, FShade, FDeep, FOut, seed);
        for (int y = 0; y < 72; y++) for (int x = 0; x < 80; x++) if (canopy.On(x, y)) px.S(x, y, canopy.G(x, y));
        // dark under-canopy band over the trunk top
        for (int x = 34; x <= 45; x++) if (!canopy.On(x, 50)) px.S(x, 50, BarkDark);
        TrunkOutline(px);
        return px;
    }

    // 80 x 72 conifer: stacked tiers, cooler teal greens.
    public static Px TreePine(int seed)
    {
        var px = new Px(80, 72);
        px.R(37, 52, 6, 18, Bark); px.VL(37, 52, 69, BarkLite); px.VL(42, 52, 69, BarkDark);
        px.R(34, 68, 12, 2, Bark); px.HL(34, 45, 69, BarkDark);
        var c = new Px(80, 72);
        int[] tierTop = { 2, 14, 26, 37 }, tierH = { 16, 18, 19, 19 }, tierW = { 12, 18, 24, 28 };
        for (int t = 0; t < 4; t++)
            for (int y = 0; y < tierH[t]; y++)
            {
                int w = 2 + (tierW[t] * y) / tierH[t];
                int yy = tierTop[t] + y;
                for (int x = 40 - w; x <= 40 + w - 1; x++)
                {
                    // ragged hem on each tier's bottom row
                    if (y >= tierH[t] - 2 && Hash(x / 2, t, seed) % 3 == 0) continue;
                    double l = (x - 40) / (double)Math.Max(1, w);
                    Color col = l < -0.45 ? PLite : (l > 0.35 ? PShade : PBase);
                    if (y < 3 && l < 0.2) col = PHi;
                    if (y == tierH[t] - 3 && l > -0.6) col = PShade;          // shadow under the next tier
                    if (Hash(x, yy, seed) % 11 == 0) col = col == PLite ? PBase : PLite;
                    c.S(x, yy, col);
                }
            }
        c.Outline(POut);
        for (int y = 0; y < 72; y++) for (int x = 0; x < 80; x++) if (c.On(x, y)) px.S(x, y, c.G(x, y));
        TrunkOutline(px);
        return px;
    }

    static void TrunkOutline(Px px)
    {
        // 1 px outline only where the trunk touches empty canvas
        var mark = new bool[px.W, px.H];
        for (int y = 40; y < px.H; y++) for (int x = 0; x < px.W; x++)
        {
            if (px.On(x, y)) continue;
            if ((IsBark(px.G(x - 1, y)) || IsBark(px.G(x + 1, y)) || IsBark(px.G(x, y + 1)))) mark[x, y] = true;
        }
        for (int y = 0; y < px.H; y++) for (int x = 0; x < px.W; x++) if (mark[x, y]) px.S(x, y, Ink);
    }

    static bool IsBark(Color c) { return c == Bark || c == BarkDark || c == BarkLite; }

    // 32 x 24 bush (pivot bottom centre). kind 0 plain, 1 with berries, 2 flowering.
    public static Px Bush(int kind)
    {
        var px = new Px(32, 24);
        int[,] blobs = kind == 0 ? new int[,] { { 16, 13, 9 }, { 9, 16, 6 }, { 23, 15, 7 }, { 14, 8, 5 } }
                                 : new int[,] { { 15, 14, 8 }, { 22, 13, 7 }, { 9, 17, 5 }, { 18, 8, 5 } };
        var c = new Px(32, 24);
        Canopy(c, blobs, FHi, FLite, FBase, FShade, FDeep, FOut, 40 + kind);
        for (int y = 0; y < 24; y++) for (int x = 0; x < 32; x++) if (c.On(x, y)) px.S(x, y, c.G(x, y));
        if (kind > 0)
        {
            Color a = kind == 1 ? Red : FlPink, b = kind == 1 ? C(0x8C2A2A) : FlWhite;
            int[,] dots = { { 12, 9 }, { 19, 11 }, { 9, 14 }, { 24, 15 }, { 16, 16 }, { 21, 7 } };
            for (int i = 0; i < 6; i++) { px.S(dots[i, 0], dots[i, 1], a); px.S(dots[i, 0] + 1, dots[i, 1] + 1, b); }
        }
        return px;
    }

    // 32 x 16 flower bed: low wooden edging, soil, mixed blooms.
    public static Px FlowerBed(int seed)
    {
        var px = new Px(32, 16);
        px.R(1, 4, 30, 11, WoodDark); px.R(2, 5, 28, 9, DtDark); px.HL(2, 29, 5, DtDeep);
        px.HL(1, 30, 14, Wood); px.HL(1, 30, 15, WoodDark); px.VL(1, 4, 15, Wood); px.VL(30, 4, 15, WoodDark);
        Color[] fl = { FlPink, FlYellow, FlWhite, FlBlue, Red };
        for (int i = 0; i < 14; i++)
        {
            int x = 3 + (i * 2) % 26, y = 3 + Hash(i, 1, seed) % 8;
            px.S(x, y + 1, FShade); px.S(x, y + 2, FDeep); px.S(x + 1, y + 2, FBase);
            px.S(x, y, fl[Hash(i, 2, seed) % fl.Length]);
        }
        px.Outline(Ink);
        return px;
    }

    public static Px Rock()
    {
        var px = new Px(16, 12);
        px.R(3, 4, 10, 6, StoneLite); px.R(2, 6, 12, 4, Stone); px.HL(4, 11, 3, StoneLite); px.HL(3, 13, 9, StoneDark);
        px.R(10, 6, 3, 3, StoneDark); px.S(5, 4, CurbLite); px.S(6, 4, CurbLite); px.S(4, 5, CurbLite);
        px.S(8, 7, CbMoss); px.S(9, 7, CbMoss);
        px.Outline(Ink);
        return px;
    }

    public static Px Stump()
    {
        var px = new Px(16, 14);
        px.R(3, 5, 10, 7, Bark); px.VL(3, 5, 11, BarkLite); px.VL(12, 5, 11, BarkDark);
        px.R(2, 11, 12, 2, BarkDark);
        px.R(3, 2, 10, 4, C(0xC09A6A)); px.HL(4, 11, 2, C(0xD4B07E)); px.HL(5, 10, 4, C(0xA07C50)); px.S(7, 3, C(0x8A6A44)); px.S(8, 3, C(0x8A6A44));
        px.Outline(Ink);
        return px;
    }

    // 16 x 40 street lamp (pivot bottom centre).
    public static Px Lamp()
    {
        var px = new Px(16, 40);
        px.R(6, 36, 4, 3, Iron); px.HL(5, 10, 38, Iron);
        px.R(7, 12, 2, 25, Iron); px.VL(7, 12, 36, IronLite);
        px.HL(4, 11, 11, Iron); px.HL(5, 10, 3, Iron);                       // lantern cap + base
        px.R(5, 4, 6, 7, C(0xF4D47A)); px.R(6, 5, 4, 5, C(0xFFF0B0));       // warm glass
        px.VL(5, 4, 10, Iron); px.VL(10, 4, 10, Iron); px.VL(8, 4, 10, Iron);
        px.HL(6, 9, 2, Iron); px.S(7, 1, Iron); px.S(8, 1, Iron);
        px.Outline(Ink);
        return px;
    }

    // ---------- preview ----------
    static void Blit(Px dst, Px src, int dx, int dy)
    {
        for (int y = 0; y < src.H; y++) for (int x = 0; x < src.W; x++)
        {
            var c = src.G(x, y); if (c.A == 0) continue;
            var o = dst.G(dx + x, dy + y);
            if (c.A < 255) c = Color.FromArgb(255, (c.R * c.A + o.R * (255 - c.A)) / 255, (c.G * c.A + o.G * (255 - c.A)) / 255, (c.B * c.A + o.B * (255 - c.A)) / 255);
            dst.S(dx + x, dy + y, c);
        }
    }
    static void BlitCell(Px dst, Px src, int sx, int sy, int dx, int dy)
    {
        for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) dst.S(dx + x, dy + y, src.G(sx + x, sy + y));
    }
    // props are placed by their feet (bottom centre)
    static void Feet(Px dst, Px src, int fx, int fy) { Blit(dst, src, fx - src.W / 2, fy - src.H); }

    // Mock street corner (old tree from GoblinCamp for comparison), scaled x3.
    public static void PreviewTown(string oldTreePng, string outPng)
    {
        const int W = 22, H = 14;
        var cob = CobbleV2(3); var gr = Grass(21);
        var kerb = new Px[4]; for (int s = 0; s < 4; s++) kerb[s] = Kerb(s);
        var kc = new Px[4]; for (int c = 0; c < 4; c++) kc[c] = KerbCorner(c);
        Func<int, int, bool> street = (x, y) => (x >= 9 && x < 13) || (y >= 8 && y < 12 && x >= 4);
        Func<int, int, bool> grassAt = (x, y) => x < 0 || y < 0 || x >= W || y >= H ? false : !street(x, y);
        var o = new Px(W * 16, H * 16);
        int[] dxs = { 0, 1, 0, -1 }, dys = { -1, 0, 1, 0 };
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            if (!street(x, y)) { BlitCell(o, gr, (x % 8) * 16, (y % 8) * 16, x * 16, y * 16); int h = Hash(x, y, 77); if (h % 9 == 0) Blit(o, GrassDeco((h >> 4) % 6), x * 16, y * 16); continue; }
            BlitCell(o, cob, (x % 6) * 16, (y % 6) * 16, x * 16, y * 16);
            bool any = false;
            for (int s = 0; s < 4; s++) if (grassAt(x + dxs[s], y + dys[s])) { Blit(o, kerb[s], x * 16, y * 16); any = true; }
            if (!any)
            {
                if (grassAt(x - 1, y - 1)) Blit(o, kc[0], x * 16, y * 16);
                if (grassAt(x + 1, y - 1)) Blit(o, kc[1], x * 16, y * 16);
                if (grassAt(x + 1, y + 1)) Blit(o, kc[2], x * 16, y * 16);
                if (grassAt(x - 1, y + 1)) Blit(o, kc[3], x * 16, y * 16);
            }
        }
        Px old; using (var b = new Bitmap(oldTreePng)) { old = new Px(b.Width, b.Height); for (int y = 0; y < b.Height; y++) for (int x = 0; x < b.Width; x++) old.P[x, y] = b.GetPixel(x, y); }
        var sh = Shadow(44, 14);
        Action<Px, int, int> tree = (t, fx, fy) => { Feet(o, sh, fx, fy + 4); Feet(o, t, fx, fy); };
        // back row first (painter's order by feet y)
        Feet(o, Bush(0), 24, 40); Feet(o, Bush(2), 52, 46);
        tree(TreePine(5), 30, 120);
        Feet(o, Lamp(), 140, 124);
        tree(old, 260, 116);
        Feet(o, Rock(), 300, 120);
        tree(TreeOak(7), 100, 124);
        Feet(o, FlowerBed(2), 230, 124); Feet(o, Stump(), 330, 40);
        Feet(o, Bush(1), 300, 210); Feet(o, Lamp(), 220, 214);
        tree(TreeOak(9), 40, 220); tree(TreePine(6), 120, 222);
        var big = new Px(o.W * 3, o.H * 3);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = o.P[x / 3, y / 3];
        big.Save(outPng);
    }

    public static void RunTown(string assetDir)
    {
        CobbleV2(3).Save(Path.Combine(assetDir, "OV_Cobble_V2.png"));
        string[] sides = { "N", "E", "S", "W" }, corners = { "NW", "NE", "SE", "SW" };
        for (int s = 0; s < 4; s++) Kerb(s).Save(Path.Combine(assetDir, "OV_Kerb_" + sides[s] + ".png"));
        for (int c = 0; c < 4; c++) KerbCorner(c).Save(Path.Combine(assetDir, "OV_KerbCorner_" + corners[c] + ".png"));
        TreeOak(7).Save(Path.Combine(assetDir, "OV_Tree_Oak.png"));
        TreePine(5).Save(Path.Combine(assetDir, "OV_Tree_Pine.png"));
        for (int k = 0; k < 3; k++) Bush(k).Save(Path.Combine(assetDir, "OV_Bush_" + k + ".png"));
        FlowerBed(2).Save(Path.Combine(assetDir, "OV_FlowerBed.png"));
        Rock().Save(Path.Combine(assetDir, "OV_Rock.png"));
        Stump().Save(Path.Combine(assetDir, "OV_Stump.png"));
        Lamp().Save(Path.Combine(assetDir, "OV_Lamp.png"));
    }
}
