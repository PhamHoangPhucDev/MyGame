// GAME01 Original Village "clip style" pass (v3): calm, low-contrast, desaturated palette measured
// from the reference board (VILLAGE_REFERENCE_BOARD.png). Original GAME01 art; nothing traced.
// Needs OvArt.cs + OvGround.cs + OvTown.cs. Run (PowerShell, project root):
// $T="Docs\WorldArt\OriginalVillage\tools"; Add-Type -Path "$T\OvArt.cs","$T\OvBuildings.cs","$T\OvPeople.cs","$T\OvGround.cs","$T\OvTown.cs","$T\OvRef.cs" -ReferencedAssemblies System.Drawing; [Ov]::RunRef("Assets\Resources\World\OriginalVillage")
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    // measured from the clip (quantised board samples), then tidied into ramps
    static readonly Color RGrass = C(0x72AA82), RGrassDk = C(0x64A078), RGrassLt = C(0x80B890), RGrassRim = C(0x5A9070);
    static readonly Color RDirt = C(0xD2A27A), RDirtDk = C(0xC29670), RDirtDk2 = C(0xB08766), RDirtLt = C(0xDCB088);
    static readonly Color RCob = C(0x9A9088), RCob2 = C(0xA1978E), RCobLow = C(0x8A8078), RCobTop = C(0xA9A097), RCobGrout = C(0x6A6058);
    static readonly Color RCurbLt = C(0xB4AEA6), RCurbMid = C(0x8E8882), RCurbDk = C(0x5E5852);
    static readonly Color RBark = C(0xA05A3C), RBarkDk = C(0x7A4030), RBarkLt = C(0xB8704C), RBarkOut = C(0x5A2E24);
    static readonly Color RShadow = Color.FromArgb(70, 30, 70, 60);
    static readonly Color FlPurple = C(0xB8A0E0), FlPurpleLt = C(0xDCCCF4);
    // canopy ramps: [hi, lite, base, shade, rim]
    static readonly Color[] RLeafA = { C(0xB0D07A), C(0x98C26A), C(0x7EAE5A), C(0x5E9050), C(0x46765A) };   // yellow-green
    static readonly Color[] RLeafB = { C(0x96D2AC), C(0x78C29A), C(0x62A68A), C(0x4E8678), C(0x3C6466) };   // blue-teal

    // 64 px seamless grass: one flat sage tone, sparse 2 px blade strokes.
    public static Px GrassRef(int seed)
    {
        const int N = 64;
        var px = new Px(N, N);
        px.R(0, 0, N, N, RGrass);
        for (int i = 0; i < 46; i++)
        {
            int x = Hash(i, 1, seed) % N, y = Hash(i, 2, seed) % N;
            if (i % 5 == 0) { Wrap(px, x, y, RGrassLt); continue; }
            // tiny "v" blade
            Wrap(px, x, y, RGrassDk); Wrap(px, x, y + 1, RGrassDk);
            if (i % 2 == 0) Wrap(px, x + 1, y - 1, RGrassDk);
        }
        return px;
    }

    // 64 x 32 seamless dirt: flat sand with a few soft specks.
    public static Px DirtRef(int seed)
    {
        const int W = 64, H = 32;
        var px = new Px(W, H);
        px.R(0, 0, W, H, RDirt);
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
            if (PNoise2(x, y, W, H, 8, 4, seed) < 0.16) px.S(x, y, RDirtDk);   // faint patch
        for (int i = 0; i < 14; i++)
        {
            int x = Hash(i, 4, seed) % W, y = Hash(i, 6, seed) % H;
            Wrap(px, x, y, RDirtDk2); if (i % 2 == 0) Wrap(px, x + 1, y, RDirtDk);
            if (i % 3 == 0) Wrap(px, x - 1, y - 1, RDirtLt);
        }
        return px;
    }

    // Scalloped grass rim drawn on a dirt / street cell, on the side touching grass. side: 0 N, 1 E, 2 S, 3 W.
    public static Px GrassRimRef(int side, int seed)
    {
        var px = new Px(16, 16);
        // bumps every 5-6 px; depth 1..4 px following a half-circle per bump
        for (int i = 0; i < 16; i++)
        {
            int period = 7, phase = (i + Hash(side, 1, seed) % period) % period;
            double t = (phase + 0.5) / period * 2 - 1;                // -1..1 across a bump
            int d = 1 + (int)Math.Round(Math.Sqrt(Math.Max(0, 1 - t * t)) * 3);
            for (int k = 0; k < d; k++) Put(px, side, i, k, k == d - 1 ? RGrassRim : RGrass);
            if (side == 0 || side == 3) Put(px, side, i, d, Color.FromArgb(50, 60, 40, 30));    // soft shade under the lip
        }
        return px;
    }

    public static Px GrassRimCornerRef(int corner)
    {
        var px = new Px(16, 16);
        int sx = (corner == 1 || corner == 2) ? 1 : 0, sy = corner >= 2 ? 1 : 0;
        int[,] shape = { { 2, 2, 1 }, { 2, 1, 0 }, { 1, 0, 0 } };
        for (int j = 0; j < 3; j++) for (int i = 0; i < 3; i++)
        {
            if (shape[j, i] == 0) continue;
            px.S(sx == 0 ? i : 15 - i, sy == 0 ? j : 15 - j, shape[j, i] == 2 ? RGrass : RGrassRim);
        }
        return px;
    }

    // 96 px seamless cobble, rounded ~12 px stones in one flat mauve-grey, darker lower lip, dark grout.
    public static Px CobbleRef(int seed)
    {
        const int N = 96, G = 8;
        var px = new Px(N, N);
        var ptx = new double[G * G]; var pty = new double[G * G]; var tone = new Color[G * G];
        double cell = N / (double)G;
        for (int j = 0; j < G; j++) for (int i = 0; i < G; i++)
        {
            int k = j * G + i;
            ptx[k] = (i + 0.25 + (Hash(i, j, seed) % 500) / 1000.0) * cell;
            pty[k] = (j + 0.25 + (Hash(i, j, seed + 7) % 500) / 1000.0) * cell;
            tone[k] = Hash(i, j, seed + 3) % 4 == 0 ? RCob2 : RCob;
        }
        var owner = new int[N, N]; var gap = new bool[N, N];
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            double d1 = 1e9, d2 = 1e9; int best = 0;
            for (int k = 0; k < G * G; k++)
            for (int oy = -1; oy <= 1; oy++) for (int ox = -1; ox <= 1; ox++)
            {
                double dx = (x + 0.5) - (ptx[k] + ox * N), dy = ((y + 0.5) - (pty[k] + oy * N)) * 1.1;
                double d = Math.Sqrt(dx * dx + dy * dy);
                if (d < d1) { d2 = d1; d1 = d; best = k; } else if (d < d2) d2 = d;
            }
            owner[x, y] = best; gap[x, y] = d2 - d1 < 0.9;
        }
        // round the corners twice so stones read as pebbles
        for (int pass = 0; pass < 2; pass++)
        {
            var g2 = (bool[,])gap.Clone();
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                if (gap[x, y]) continue;
                int n = 0;
                if (gap[(x + N - 1) % N, y]) n++; if (gap[(x + 1) % N, y]) n++;
                if (gap[x, (y + N - 1) % N]) n++; if (gap[x, (y + 1) % N]) n++;
                if (n >= 2 && (gap[(x + N - 1) % N, y] || gap[(x + 1) % N, y]) && (gap[x, (y + N - 1) % N] || gap[x, (y + 1) % N])) g2[x, y] = true;
            }
            gap = g2;
        }
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            if (gap[x, y]) { px.S(x, y, RCobGrout); continue; }
            bool low = gap[x, (y + 1) % N];
            bool top = gap[x, (y + N - 1) % N];
            Color c = tone[owner[x, y]];
            if (low) c = RCobLow; else if (top && Hash(x, y, seed) % 2 == 0) c = RCobTop;
            px.S(x, y, c);
        }
        return px;
    }

    // Thin curb where the street meets grass: dark joint line, light lip, mid face (3 px). side: 0 N, 1 E, 2 S, 3 W.
    public static Px CurbRef(int side)
    {
        var px = new Px(16, 16);
        for (int i = 0; i < 16; i++)
        {
            Put(px, side, i, 0, RCurbDk);
            Put(px, side, i, 1, RCurbLt);
            Put(px, side, i, 2, RCurbMid);
            Put(px, side, i, 3, RCurbDk);
        }
        return px;
    }

    public static Px CurbCornerRef(int corner)
    {
        var px = new Px(16, 16);
        int sx = (corner == 1 || corner == 2) ? 1 : 0, sy = corner >= 2 ? 1 : 0;
        for (int j = 0; j < 4; j++) for (int i = 0; i < 4; i++)
        {
            Color c = (i == 3 || j == 3) ? RCurbDk : ((i == 0 || j == 0) ? RCurbDk : (i == 1 || j == 1 ? RCurbLt : RCurbMid));
            px.S(sx == 0 ? i : 15 - i, sy == 0 ? j : 15 - j, c);
        }
        return px;
    }

    // Clump canopy like the clip: overlapping round leaf clumps with scalloped edges, painted back (top)
    // to front (bottom). Each clump: lit cap, base body, shade lip, 1 px coloured rim where it meets air
    // or an earlier clump. clumps: {cx, cy, r}.
    static Px ClumpCanopy(int w, int h, int[,] clumps, Color[] ramp, int seed)
    {
        var px = new Px(w, h);
        int n = clumps.GetLength(0);
        var owner = new int[w, h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) owner[x, y] = -1;
        for (int k = 0; k < n; k++)
        {
            double bx = clumps[k, 0], by = clumps[k, 1], r = clumps[k, 2];
            int lobes = Math.Max(5, (int)(r * 0.75));
            double ph = (Hash(k, 1, seed) % 100) / 100.0 * Math.PI;
            for (int y = (int)(by - r) - 3; y <= by + r + 3; y++) for (int x = (int)(bx - r) - 3; x <= bx + r + 3; x++)
            {
                if (x < 0 || y < 0 || x >= w || y >= h) continue;
                double dx = x + 0.5 - bx, dy = (y + 0.5 - by) * 1.08;
                double a = Math.Atan2(dy, dx);
                double rr = r + 2.2 * Math.Abs(Math.Sin(a * lobes / 2.0 + ph)) - 1.2;      // scalloped edge
                if (dx * dx + dy * dy <= rr * rr) owner[x, y] = k;
            }
        }
        int top = h, bot = 0;
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (owner[x, y] >= 0) { if (y < top) top = y; if (y > bot) bot = y; }
        int[] ox = { -1, 1, 0, 0 }, oy = { 0, 0, -1, 1 };
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int k = owner[x, y]; if (k < 0) continue;
            double bx = clumps[k, 0], by = clumps[k, 1], r = clumps[k, 2];
            double dy = (y + 0.5 - by) / r, dx = (x + 0.5 - bx) / r;
            double v = (y - top) / (double)Math.Max(1, bot - top);         // whole-canopy height 0..1
            // one big soft form: lit upper third, shaded lower quarter, clump caps add the lumps
            Color c = ramp[2];
            if (dy < -0.3) c = ramp[1];
            if (dy < -0.66 && dx > -0.6 && dx < 0.3) c = ramp[0];
            if (dy > 0.55 || v > 0.84) c = ramp[3];
            if (Hash(x, y, seed) % 23 == 0 && c != ramp[3]) c = c == ramp[2] ? ramp[1] : ramp[2];   // sparse leaf grain
            // back clump just above a front clump: thin soft shade arc (separates the lumps)
            int below = y + 1 < h ? owner[x, y + 1] : -1;
            if (below > k && v < 0.8) c = ramp[3];
            // outer rim
            bool air = false;
            for (int i = 0; i < 4; i++)
            {
                int xx = x + ox[i], yy = y + oy[i];
                if (xx < 0 || yy < 0 || xx >= w || yy >= h || owner[xx, yy] < 0) air = true;
            }
            if (air) c = ramp[4];
            px.S(x, y, c);
        }
        return px;
    }

    // 80 x 72 tree on the same canvas/pivot as Tree_Forest_C. kind 0 yellow-green, 1 blue-teal.
    public static Px TreeRef(int kind, int seed)
    {
        var px = new Px(80, 72);
        // trunk: 8 px, slight lean, small root flare
        for (int y = 38; y < 71; y++)
        {
            int lean = y < 52 ? 1 : 0;
            int l = 36 + lean - (y >= 66 ? (y - 65) : 0), r = 44 + lean + (y >= 67 ? (y - 66) : 0);
            for (int x = l; x < r; x++)
            {
                Color c = RBark;
                if (x <= l + 1) c = RBarkLt; else if (x >= r - 2) c = RBarkDk;
                if (x == 40 + lean && y > 50 && y < 64 && y % 4 != 0) c = RBarkDk;
                px.S(x, y, c);
            }
        }
        px.S(38, 70, RBarkDk); px.S(42, 70, RBarkDk);
        var mark = new bool[80, 72];
        for (int y = 38; y < 72; y++) for (int x = 0; x < 80; x++)
            if (!px.On(x, y) && (px.On(x - 1, y) || px.On(x + 1, y) || px.On(x, y - 1))) mark[x, y] = true;
        for (int y = 0; y < 72; y++) for (int x = 0; x < 80; x++) if (mark[x, y]) px.S(x, y, RBarkOut);
        int j = seed % 3;
        int[,] cl = {
            { 40, 27, 27 },
            { 40, 11 + j % 2, 13 }, { 25 - j, 17, 14 }, { 56 + j, 17, 14 },
            { 15, 31, 12 }, { 65, 31, 12 },
            { 29, 37, 14 }, { 51, 37, 14 } };
        var can = ClumpCanopy(80, 52, cl, kind == 0 ? RLeafA : RLeafB, seed);
        for (int y = 0; y < 52; y++) for (int x = 0; x < 80; x++) if (can.On(x, y)) px.S(x, y, can.G(x, y));
        return px;
    }

    // 36 x 26 bush, pivot bottom centre. kind 0 teal, 1 yellow-green.
    public static Px BushRef(int kind)
    {
        int[,] cl = { { 18, 13, 11 }, { 18, 8, 8 }, { 9, 14, 8 }, { 27, 14, 8 }, { 18, 18, 8 } };
        return ClumpCanopy(36, 26, cl, kind == 0 ? RLeafB : RLeafA, 50 + kind);
    }

    // small grass flowers like the clip: 3x3 crosses (and a 1 px sparkle)
    public static Px FlowerRef(int kind)
    {
        var px = new Px(16, 16);
        Color a = kind == 0 ? FlPurple : (kind == 1 ? FlYellow : FlWhite);
        Color b = kind == 0 ? FlPurpleLt : (kind == 1 ? C(0xF6E8A8) : C(0xFFFFFF));
        int[,] spots = kind == 2 ? new int[,] { { 5, 6 }, { 11, 11 } } : new int[,] { { 7, 7 } };
        for (int i = 0; i < spots.GetLength(0); i++)
        {
            int x = spots[i, 0], y = spots[i, 1];
            px.S(x, y, b); px.S(x - 1, y, a); px.S(x + 1, y, a); px.S(x, y - 1, a); px.S(x, y + 1, a);
            px.S(x, y + 2, RGrassDk);
        }
        return px;
    }

    // 16 px grey paving slab like the clip's street borders: flat fill, 1 px grout on top/left, soft lower lip.
    static readonly Color RSlab = C(0x868079), RSlab2 = C(0x7E7873), RSlabLo = C(0x75706B), RSlabGrout = C(0x5E5A57), RSlabHi = C(0x938D86);
    public static Px SlabRef(int seed)
    {
        var px = new Px(16, 16);
        Color f = seed % 3 == 0 ? RSlab2 : RSlab;
        px.R(0, 0, 16, 16, f);
        px.HL(0, 15, 0, RSlabGrout); px.VL(0, 0, 15, RSlabGrout);
        px.HL(1, 15, 1, RSlabHi); px.VL(1, 1, 15, RSlabHi);
        px.HL(1, 15, 15, RSlabLo); px.VL(15, 1, 15, RSlabLo);
        if (seed % 4 == 1) { px.S(6, 9, RSlabLo); px.S(7, 9, RSlabLo); px.S(7, 10, RSlabLo); }   // small chip
        return px;
    }

    // tree shadow: round, darker, wider than the trunk (clip style)
    public static Px TreeShadowRef()
    {
        var px = new Px(52, 18);
        for (int y = 0; y < 18; y++) for (int x = 0; x < 52; x++)
        { double dx = (x + 0.5 - 26) / 26.0, dy = (y + 0.5 - 9) / 9.0; if (dx * dx + dy * dy <= 1) px.S(x, y, Color.FromArgb(85, 30, 70, 60)); }
        return px;
    }

    // ---------- preview: street + dirt path + grass with the existing apothecary, old tree and new pieces ----------
    public static void PreviewRef(string oldTreePng, string housePng, string slabPng, string outPng)
    {
        const int W = 22, H = 16;
        var cob = CobbleRef(3); var gr = GrassRef(8); var dt = DirtRef(4);
        var curb = new Px[4]; for (int s = 0; s < 4; s++) curb[s] = CurbRef(s);
        var cc = new Px[4]; for (int c = 0; c < 4; c++) cc[c] = CurbCornerRef(c);
        var rim = new Px[4]; for (int s = 0; s < 4; s++) rim[s] = GrassRimRef(s, 31);
        // 'c' street, 'd' dirt, 's' slab forecourt, 'g' grass
        Func<int, int, char> kind = (x, y) =>
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return 'g';
            if (x >= 14 && x < 17) return 'c';
            if (y >= 12 && y < 15 && x >= 10) return 'c';
            if (x >= 13 && x < 18) return 's';
            if (y >= 11 && y < 16 && x >= 9) return 's';
            if (y >= 6 && y < 8 && x < 13) return 'd';
            return 'g';
        };
        var o = new Px(W * 16, H * 16);
        int[] dxs = { 0, 1, 0, -1 }, dys = { -1, 0, 1, 0 };
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            char k = kind(x, y);
            if (k == 'g') { BlitCell(o, gr, (x % 4) * 16, (y % 4) * 16, x * 16, y * 16); int h = Hash(x, y, 77); if (h % 9 == 0) Blit(o, FlowerRef((h >> 4) % 3), x * 16, y * 16); continue; }
            if (k == 'd') BlitCell(o, dt, (x % 4) * 16, ((y - 6) % 2) * 16, x * 16, y * 16);
            else if (k == 's') Blit(o, SlabRef(Hash(x, y, 5)), x * 16, y * 16);
            else BlitCell(o, cob, (x % 6) * 16, (y % 6) * 16, x * 16, y * 16);
            bool any = false;
            for (int s = 0; s < 4; s++)
            {
                char n = kind(x + dxs[s], y + dys[s]);
                if (k == 'c' && n != 'c') { Blit(o, curb[s], x * 16, y * 16); any = true; }
                if (k == 's' && n == 'g') Blit(o, curb[s], x * 16, y * 16);
                if (k == 'd' && n == 'g') Blit(o, rim[s], x * 16, y * 16);
            }
            if (k == 'c' && !any)
            {
                if (kind(x - 1, y - 1) != 'c') Blit(o, cc[0], x * 16, y * 16);
                if (kind(x + 1, y - 1) != 'c') Blit(o, cc[1], x * 16, y * 16);
                if (kind(x + 1, y + 1) != 'c') Blit(o, cc[2], x * 16, y * 16);
                if (kind(x - 1, y + 1) != 'c') Blit(o, cc[3], x * 16, y * 16);
            }
        }
        Func<string, Px> load = p => { using (var b = new Bitmap(p)) { var q = new Px(b.Width, b.Height); for (int y = 0; y < b.Height; y++) for (int x = 0; x < b.Width; x++) q.P[x, y] = b.GetPixel(x, y); return q; } };
        var old = load(oldTreePng); var house = load(housePng);
        var shadow = TreeShadowRef();
        Action<Px, int, int> tree = (t, fx, fy) => { Feet(o, shadow, fx, fy + 4); Feet(o, t, fx, fy); };
        Feet(o, house, 64, 92);
        Feet(o, BushRef(0), 140, 90);
        tree(TreeRef(1, 4), 300, 84);
        tree(TreeRef(0, 7), 180, 80);
        Feet(o, BushRef(1), 20, 150);
        tree(old, 330, 166);
        tree(TreeRef(0, 9), 80, 196);
        Feet(o, BushRef(0), 30, 250);
        tree(TreeRef(1, 6), 150, 250);
        var big = new Px(o.W * 3, o.H * 3);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = o.P[x / 3, y / 3];
        big.Save(outPng);
    }

    // Preview with a 45 degree street like the clip: cobble core, axis-aligned slab border cut on the
    // diagonal, curb lines along both diagonal edges. Pixel-classified (production would use diagonal tiles).
    public static void PreviewDiag(string oldTreePng, string housePng, string outPng)
    {
        const int PW = 352, PH = 256, C0 = 120, CORE = 46, BAND = 70;
        var cob = CobbleRef(3); var gr = GrassRef(8); var dt = DirtRef(4);
        var rim = new Px[4]; for (int s = 0; s < 4; s++) rim[s] = GrassRimRef(s, 31);
        var o = new Px(PW, PH);
        Func<int, int, int> dist = (x, y) => (x - y) - C0;            // signed, along x
        for (int y = 0; y < PH; y++) for (int x = 0; x < PW; x++)
        {
            int d = Math.Abs(dist(x, y));
            Color c;
            if (d < CORE) c = cob.G(x % 96, y % 96);
            else if (d < BAND) { var sl = SlabRef(Hash(x / 16, y / 16, 5)); c = sl.G(x % 16, y % 16); }
            else
            {
                bool dirt = y >= 96 && y < 128 && dist(x, y) < 0;
                c = dirt ? dt.G(x % 64, (y - 96) % 32) : gr.G(x % 64, y % 64);
            }
            // curb lines on the two diagonal edges
            if (d == CORE - 1) c = RCurbDk; else if (d == CORE) c = RCurbLt; else if (d == CORE + 1) c = RCurbMid; else if (d == CORE + 2) c = RCurbDk;
            if (d == BAND) c = RCurbDk; else if (d == BAND + 1) c = RCurbLt; else if (d == BAND + 2) c = RCurbDk;
            o.S(x, y, c);
        }
        // grass rim on the dirt path (top + bottom edges), flowers on grass cells
        for (int x = 0; x < PW; x += 16)
        {
            if (dist(x, 127) >= -BAND) continue;
            for (int r = 0; r < 2; r++)
            {
                var rp = rim[r == 0 ? 0 : 2]; int oy0 = r == 0 ? 96 : 112;
                for (int yy = 0; yy < 16; yy++) for (int xx = 0; xx < 16; xx++)
                {
                    var c = rp.G(xx, yy); if (c.A == 0) continue;
                    int X = x + xx, Y = oy0 + yy; if (X >= PW || -dist(X, Y) <= BAND + 2) continue;
                    var b = o.G(X, Y); if (c.A < 255) c = Color.FromArgb(255, (c.R * c.A + b.R * (255 - c.A)) / 255, (c.G * c.A + b.G * (255 - c.A)) / 255, (c.B * c.A + b.B * (255 - c.A)) / 255);
                    o.S(X, Y, c);
                }
            }
        }
        for (int ty = 0; ty < PH / 16; ty++) for (int tx = 0; tx < PW / 16; tx++)
        {
            int h = Hash(tx, ty, 77);
            if (h % 8 != 0) continue;
            int x = tx * 16, y = ty * 16;
            if (Math.Abs(dist(x, y)) < BAND + 18 || Math.Abs(dist(x + 15, y + 15)) < BAND + 18) continue;
            if (y >= 80 && y < 144 && dist(x, y) < 0) continue;
            Blit(o, FlowerRef((h >> 4) % 3), x, y);
        }
        Func<string, Px> load = p => { using (var b = new Bitmap(p)) { var q = new Px(b.Width, b.Height); for (int y = 0; y < b.Height; y++) for (int x = 0; x < b.Width; x++) q.P[x, y] = b.GetPixel(x, y); return q; } };
        var old = load(oldTreePng); var house = load(housePng);
        var shadow = TreeShadowRef();
        Action<Px, int, int> tree = (t, fx, fy) => { Feet(o, shadow, fx, fy + 4); Feet(o, t, fx, fy); };
        Feet(o, house, 56, 92);
        Feet(o, BushRef(0), 132, 92);
        tree(TreeRef(0, 7), 300, 70);
        tree(old, 340, 150);
        Feet(o, BushRef(1), 20, 152);
        tree(TreeRef(0, 9), 70, 200);
        tree(TreeRef(1, 4), 190, 236);
        Feet(o, BushRef(0), 24, 252);
        Feet(o, BushRef(1), 262, 30);
        var big = new Px(PW * 3, PH * 3);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = o.P[x / 3, y / 3];
        big.Save(outPng);
    }

    public static void RunRef(string assetDir)
    {
        GrassRef(8).Save(Path.Combine(assetDir, "OV_Grass.png"));
        DirtRef(4).Save(Path.Combine(assetDir, "OV_Dirt.png"));
        CobbleRef(3).Save(Path.Combine(assetDir, "OV_Cobble_V3.png"));
        string[] sides = { "N", "E", "S", "W" }, corners = { "NW", "NE", "SE", "SW" };
        for (int s = 0; s < 4; s++) { GrassRimRef(s, 31).Save(Path.Combine(assetDir, "OV_GrassEdge_" + sides[s] + ".png")); CurbRef(s).Save(Path.Combine(assetDir, "OV_StreetCurb_" + sides[s] + ".png")); }
        for (int c = 0; c < 4; c++) { GrassRimCornerRef(c).Save(Path.Combine(assetDir, "OV_GrassCorner_" + corners[c] + ".png")); CurbCornerRef(c).Save(Path.Combine(assetDir, "OV_StreetCurbCorner_" + corners[c] + ".png")); }
        for (int k = 0; k < 3; k++) FlowerRef(k).Save(Path.Combine(assetDir, "OV_Flower_" + k + ".png"));
        TreeRef(0, 7).Save(Path.Combine(assetDir, "OV_Tree_Leaf.png"));
        TreeRef(1, 4).Save(Path.Combine(assetDir, "OV_Tree_Teal.png"));
        BushRef(0).Save(Path.Combine(assetDir, "OV_Bush_Teal.png"));
        BushRef(1).Save(Path.Combine(assetDir, "OV_Bush_Leaf.png"));
        var sheet = new Px(64, 64);
        for (int j = 0; j < 4; j++) for (int i = 0; i < 4; i++) Blit(sheet, SlabRef(Hash(i, j, 5)), i * 16, j * 16);
        sheet.Save(Path.Combine(assetDir, "OV_SlabV3.png"));
        TreeShadowRef().Save(Path.Combine(assetDir, "OV_Shadow_TreeV3.png"));
    }
}
