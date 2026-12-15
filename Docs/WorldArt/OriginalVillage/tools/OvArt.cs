// GAME01 Original Village art generator (System.Drawing, C# 5).
// Original GAME01 designs drawn to match the measured style of the reference
// footage (scale, materials, outline, shading). Nothing is traced from the video.
// Run: see README in VILLAGE_REFERENCE_LOCK.md.
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

public static partial class Ov
{
    // ---------- palette (GAME01 original, tuned to the reference's value range) ----------
    public static readonly Color Clear = Color.FromArgb(0, 0, 0, 0);
    public static readonly Color Ink = C(0x2A1C1E);
    // cobble
    public static readonly Color CobGrout = C(0x857A6C);
    public static readonly Color CobDark = C(0x9C917F);
    public static readonly Color CobA = C(0xB3A893);
    public static readonly Color CobB = C(0xAA9F8A);
    public static readonly Color CobC = C(0xBCB29D);
    public static readonly Color CobLite = C(0xCBC2AE);
    // slabs + curb
    public static readonly Color SlabFill = C(0x96969A);
    public static readonly Color SlabFill2 = C(0x8F8F94);
    public static readonly Color SlabLite = C(0xA8A8AC);
    public static readonly Color SlabGrout = C(0x6C6C73);
    public static readonly Color SlabSpeck = C(0x86868C);
    public static readonly Color CurbLite = C(0xC6C6CA);
    public static readonly Color CurbMid = C(0xA9A9AF);
    public static readonly Color CurbDark = C(0x5C5C64);
    // building
    public static readonly Color Plaster = C(0xE6DEE2);
    public static readonly Color PlasterShade = C(0xC4B9C1);
    public static readonly Color PlasterDark = C(0xA89BA6);
    public static readonly Color Timber = C(0x5C3A2A);
    public static readonly Color TimberLite = C(0x7C5240);
    public static readonly Color TimberDark = C(0x3C2619);
    public static readonly Color Door = C(0x87593B);
    public static readonly Color DoorLine = C(0x664230);
    public static readonly Color DoorLite = C(0xA0704C);
    public static readonly Color Metal = C(0xC9C9BC);
    public static readonly Color Stone = C(0x8C8C93);
    public static readonly Color StoneLite = C(0xA6A6AC);
    public static readonly Color StoneDark = C(0x66666E);
    public static readonly Color Roof = C(0xB4483A);
    public static readonly Color RoofLite = C(0xCC604A);
    public static readonly Color RoofDark = C(0x84302A);
    public static readonly Color RoofDeep = C(0x6A2422);
    public static readonly Color Glass = C(0x7C96A6);
    public static readonly Color GlassLite = C(0xAEC4CE);
    public static readonly Color Shutter = C(0x4E7A52);
    public static readonly Color ShutterDark = C(0x37583B);
    public static readonly Color Wood = C(0x8A5A34);
    public static readonly Color WoodLite = C(0xA87246);
    public static readonly Color WoodDark = C(0x5E3B22);
    public static readonly Color Cloth = C(0x3E5E9A);
    public static readonly Color ClothLite = C(0x5A7CB8);
    public static readonly Color ClothDark = C(0x2C4272);
    public static readonly Color Leaf = C(0x4E9A4E);
    public static readonly Color LeafLite = C(0x7CC06A);
    public static readonly Color LeafDark = C(0x2F6A36);
    public static readonly Color Pink = C(0xE08AA8);
    public static readonly Color Yellow = C(0xE8C850);
    public static readonly Color Red = C(0xC8403C);
    public static readonly Color Blue = C(0x4A78C8);
    public static readonly Color Green = C(0x58B060);
    public static readonly Color Cork = C(0xA07448);
    public static readonly Color GlassHi = C(0xE8F0F2);
    public static readonly Color Iron = C(0x3C3C44);
    public static readonly Color IronLite = C(0x60606A);

    static Color Mix(Color a, Color b) { return Color.FromArgb(255, (a.R + b.R) / 2, (a.G + b.G) / 2, (a.B + b.B) / 2); }
    static Color C(int rgb) { return Color.FromArgb(255, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255); }

    // ---------- canvas ----------
    public class Px
    {
        public int W, H; public Color[,] P;
        public Px(int w, int h) { W = w; H = h; P = new Color[w, h]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) P[x, y] = Clear; }
        public void S(int x, int y, Color c) { if (x >= 0 && y >= 0 && x < W && y < H) P[x, y] = c; }
        public Color G(int x, int y) { if (x < 0 || y < 0 || x >= W || y >= H) return Clear; return P[x, y]; }
        public void R(int x, int y, int w, int h, Color c) { for (int yy = y; yy < y + h; yy++) for (int xx = x; xx < x + w; xx++) S(xx, yy, c); }
        public void HL(int x0, int x1, int y, Color c) { for (int x = x0; x <= x1; x++) S(x, y, c); }
        public void VL(int x, int y0, int y1, Color c) { for (int y = y0; y <= y1; y++) S(x, y, c); }
        public bool On(int x, int y) { return G(x, y).A > 0; }
        // 1 px outer outline around everything drawn so far.
        public void Outline(Color c)
        {
            var mark = new bool[W, H];
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
            {
                if (On(x, y)) continue;
                if (On(x - 1, y) || On(x + 1, y) || On(x, y - 1) || On(x, y + 1)) mark[x, y] = true;
            }
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (mark[x, y]) P[x, y] = c;
        }
        public void Save(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            using (var b = new Bitmap(W, H, PixelFormat.Format32bppArgb))
            {
                for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) b.SetPixel(x, y, P[x, y]);
                b.Save(path, ImageFormat.Png);
            }
        }
    }

    // deterministic hash noise
    static int Hash(int x, int y, int s) { unchecked { int h = x * 374761393 + y * 668265263 + s * 982451653; h = (h ^ (h >> 13)) * 1274126177; return (h ^ (h >> 16)) & 0x7fffffff; } }

    // ---------- ground ----------
    public static Px Cobble(int seed)
    {
        // 48 px tile, 4x4 stones = ~12 px stones (reference size). Placed as 3x3 quarters of 16 px.
        const int N = 48, G = 4;
        var px = new Px(N, N);
        var ptx = new double[G * G]; var pty = new double[G * G]; var tone = new Color[G * G];
        double cell = N / (double)G;
        Color[] tones = { CobA, CobB, CobC };
        for (int j = 0; j < G; j++) for (int i = 0; i < G; i++)
        {
            int k = j * G + i;
            ptx[k] = (i + 0.2 + (Hash(i, j, seed) % 600) / 1000.0) * cell;
            pty[k] = (j + 0.2 + (Hash(i, j, seed + 7) % 600) / 1000.0) * cell;
            tone[k] = tones[Hash(i, j, seed + 3) % 3];
        }
        var owner = new int[N, N];
        var edge = new bool[N, N];
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            double d1 = 1e9, d2 = 1e9; int best = 0;
            for (int k = 0; k < G * G; k++)
            for (int oy = -1; oy <= 1; oy++) for (int ox = -1; ox <= 1; ox++)
            {
                // slightly squashed metric: stones read wider than tall (top-down 3/4)
                double dx = (x + 0.5) - (ptx[k] + ox * N), dy = ((y + 0.5) - (pty[k] + oy * N)) * 1.15;
                double d = Math.Sqrt(dx * dx + dy * dy);
                if (d < d1) { d2 = d1; d1 = d; best = k; } else if (d < d2) d2 = d;
            }
            owner[x, y] = best;
            edge[x, y] = d2 - d1 < 1.5;
        }
        // round the stone corners: a pixel touching grout on two sides becomes grout
        var round = new bool[N, N];
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            if (edge[x, y]) { round[x, y] = true; continue; }
            int n = 0;
            if (edge[(x + N - 1) % N, y]) n++;
            if (edge[(x + 1) % N, y]) n++;
            if (edge[x, (y + N - 1) % N]) n++;
            if (edge[x, (y + 1) % N]) n++;
            round[x, y] = n >= 3;
        }
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            if (round[x, y]) { px.S(x, y, CobGrout); continue; }
            int xl = (x + N - 1) % N, xr = (x + 1) % N, yu = (y + N - 1) % N, yd = (y + 1) % N;
            int yd2 = (y + 2) % N;
            bool top = round[x, yu] || round[xl, y];
            bool bot = round[x, yd] || round[xr, y];
            bool bot2 = round[x, yd2];
            Color c = tone[owner[x, y]];
            if (top && !bot) c = CobLite;
            else if (bot) c = CobDark;
            else if (bot2 && !top) c = Mix(tone[owner[x, y]], CobDark);
            if (Hash(x, y, seed + 11) % 41 == 0) c = CobDark;
            px.S(x, y, c);
        }
        return px;
    }

    public static Px Slab(int seed)
    {
        var px = new Px(16, 16);
        px.R(0, 0, 16, 16, seed == 0 ? SlabFill : SlabFill2);
        px.HL(0, 14, 0, SlabLite); px.VL(0, 0, 14, SlabLite);
        px.HL(0, 15, 15, SlabGrout); px.VL(15, 0, 15, SlabGrout);
        for (int i = 0; i < 6; i++)
        {
            int x = 2 + Hash(i, 1, seed) % 12, y = 2 + Hash(i, 2, seed) % 12;
            px.S(x, y, SlabSpeck);
        }
        if (seed == 1) { px.S(9, 6, SlabGrout); px.S(10, 7, SlabGrout); px.S(10, 8, SlabSpeck); }
        return px;
    }

    // Curb drawn on the cobble cell that touches a raised slab edge.
    public static Px CurbTop()
    {
        var px = new Px(16, 16);
        px.HL(0, 15, 0, CurbLite); px.HL(0, 15, 1, CurbMid); px.HL(0, 15, 2, CurbDark);
        return px;
    }
    public static Px CurbLeft()
    {
        var px = new Px(16, 16);
        px.VL(0, 0, 15, CurbMid); px.VL(1, 0, 15, CurbLite); px.VL(2, 0, 15, CurbDark);
        return px;
    }
    public static Px CurbRight()
    {
        var px = new Px(16, 16);
        px.VL(15, 0, 15, CurbMid); px.VL(14, 0, 15, CurbLite); px.VL(13, 0, 15, CurbDark);
        return px;
    }

    // Diagonal split: slab below-left of the line from top-left to bottom-right, cobble above-right.
    // qx,qy pick which 16x16 quadrant of the cobble tile shows, so seams line up with neighbours.
    public static Px Split(Px cob, Px slab, int qx, int qy)
    {
        var px = new Px(16, 16);
        for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++)
        {
            bool slabSide = x < y;
            px.S(x, y, slabSide ? slab.G(x, y) : cob.G(qx * 16 + x, qy * 16 + y));
        }
        for (int i = 0; i < 16; i++)
        {
            // stair-step curb, 2 px light + dark shadow on the cobble side
            px.S(i, i, CurbLite); px.S(i - 1, i, CurbMid); px.S(i + 1, i, CurbDark);
        }
        return px;
    }

    // ---------- building: GAME01 apothecary (original design) ----------
    // v1 apothecary, kept for history; the live one is Building(Apothecary) in OvBuildings.cs
    public static Px ShopV1()
    {
        const int W = 112, H = 100;
        var px = new Px(W, H);
        // roof planes (left + right of gable), shingles in staggered rows
        // scalloped shingles: 6 px wide, 5 px rows, rounded dark bottom edge
        for (int y = 4; y <= 55; y++)
        {
            int row = (y - 4) / 5, inRow = (y - 4) % 5;
            for (int x = 1; x <= 110; x++)
            {
                int off = (row & 1) * 3;
                int col = (x + off) % 6;
                Color c = Roof;
                if (inRow == 0 && col >= 1 && col <= 3) c = RoofLite;
                if (col == 0 && inRow < 4) c = RoofDark;
                if (inRow == 4) c = (col == 0 || col == 1 || col == 5) ? RoofDeep : RoofDark;
                if (inRow == 3 && (col == 1 || col == 5)) c = RoofDark;
                if (Hash((x + off) / 6, row, 5) % 7 == 0 && inRow == 1 && col >= 2 && col <= 4) c = RoofLite;
                px.S(x, y, c);
            }
        }
        // back ridge band
        px.R(1, 1, 110, 3, RoofDeep);
        px.HL(1, 110, 4, RoofDark);
        // ridge cap down the middle up to the gable apex
        px.R(53, 1, 6, 10, RoofDeep); px.VL(53, 1, 10, RoofDark); px.VL(58, 1, 10, Ink);
        // chimney (right plane)
        px.R(86, 0, 10, 17, Stone); px.VL(86, 0, 16, StoneLite); px.VL(95, 0, 16, StoneDark);
        px.HL(86, 95, 0, StoneDark); px.R(85, 0, 12, 2, IronLite);
        for (int y = 4; y < 17; y += 4) px.HL(87, 94, y, StoneDark);
        px.R(85, 17, 12, 2, RoofDeep);
        // front gable triangle: apex (56,10), base y 54 from x 26..86
        for (int y = 10; y <= 54; y++)
        {
            int half = (int)Math.Round((y - 10) * 30.0 / 44.0);
            int x0 = 56 - half, x1 = 55 + half;
            for (int x = x0; x <= x1; x++) px.S(x, y, Plaster);
            // bargeboards 3 px
            for (int t = 0; t < 3; t++) { px.S(x0 - t, y, t == 0 ? TimberLite : Timber); px.S(x1 + t, y, t == 2 ? TimberDark : Timber); }
        }
        px.R(54, 20, 3, 35, Timber); px.VL(54, 20, 54, TimberLite);      // king post
        px.R(36, 40, 40, 3, Timber); px.HL(36, 75, 40, TimberLite);     // tie beam
        // round attic vent
        for (int y = 23; y <= 33; y++) for (int x = 50; x <= 61; x++)
        {
            double dx = x - 55.5, dy = y - 28;
            double d = Math.Sqrt(dx * dx + dy * dy);
            if (d <= 5.2) px.S(x, y, d > 4 ? Timber : (dx + dy < -1 ? GlassLite : Glass));
        }
        // eave board + shadow
        px.R(0, 54, W, 4, Timber); px.HL(0, W - 1, 54, TimberLite); px.HL(0, W - 1, 57, TimberDark);
        // walls
        px.R(6, 58, 100, 36, Plaster);
        px.R(6, 58, 100, 3, PlasterShade); px.HL(6, 105, 61, PlasterShade);
        // timber frame
        px.R(6, 58, 4, 36, Timber); px.VL(6, 58, 93, TimberLite);
        px.R(102, 58, 4, 36, Timber); px.VL(105, 58, 93, TimberDark);
        px.R(50, 58, 4, 36, Timber); px.VL(50, 58, 93, TimberLite);
        px.R(6, 89, 100, 3, Timber); px.HL(6, 105, 89, TimberLite);
        // braces in the right panel, under the window
        for (int i = 0; i < 10; i++) { px.S(54 + i, 88 - i, Timber); px.S(55 + i, 88 - i, Timber); px.S(101 - i, 88 - i, Timber); px.S(100 - i, 88 - i, Timber); }
        // plinth
        px.R(4, 92, 104, 8, Stone); px.HL(4, 107, 92, StoneLite); px.HL(4, 107, 99, StoneDark);
        for (int x = 4; x < 108; x += 7) { px.VL(x, 93, 95, StoneDark); px.VL(x + 3, 96, 98, StoneDark); }
        px.HL(4, 107, 95, StoneDark);
        // door (left panel), 24 x 30, rounded top, step in the plinth
        int dx0 = 20, dy0 = 66;
        px.R(dx0 - 2, dy0 - 2, 28, 34, TimberDark);
        px.R(dx0, dy0, 24, 32, Door);
        for (int x = dx0 + 4; x < dx0 + 24; x += 5) px.VL(x, dy0 + 1, dy0 + 31, DoorLine);
        px.VL(dx0, dy0, dy0 + 31, DoorLite);
        px.HL(dx0, dx0 + 23, dy0 + 10, DoorLine); px.HL(dx0, dx0 + 23, dy0 + 22, DoorLine);
        px.S(dx0, dy0, TimberDark); px.S(dx0 + 23, dy0, TimberDark);
        px.R(dx0 + 19, dy0 + 15, 2, 2, Metal); px.S(dx0 + 19, dy0 + 17, Iron);
        px.R(dx0 - 2, 98, 28, 2, StoneLite);
        // window with shutters and a flower box (right panel)
        int wx = 68, wy = 66;
        px.R(wx - 1, wy - 1, 22, 17, TimberDark);
        px.R(wx, wy, 20, 15, Glass);
        for (int i = 0; i < 6; i++) px.S(wx + 2 + i, wy + 6 - i, GlassLite);
        px.VL(wx + 10, wy, wy + 14, TimberDark); px.HL(wx, wx + 19, wy + 7, TimberDark);
        px.R(wx - 7, wy - 1, 5, 17, Shutter); px.VL(wx - 5, wy, wy + 15, ShutterDark);
        px.R(wx + 22, wy - 1, 5, 17, Shutter); px.VL(wx + 24, wy, wy + 15, ShutterDark);
        px.R(wx - 2, wy + 16, 24, 4, WoodDark); px.HL(wx - 2, wx + 21, wy + 16, Wood);
        for (int x = wx - 1; x < wx + 21; x += 3)
        {
            px.S(x, wy + 15, Leaf); px.S(x + 1, wy + 14, (x / 3) % 2 == 0 ? Pink : Yellow); px.S(x + 1, wy + 15, LeafDark);
        }
        px.Outline(Ink);
        return px;
    }

    // Hanging sign on an iron bracket: green flask + leaf (Mira sells potions).
    public static Px Sign()
    {
        var px = new Px(26, 28);
        // bracket arm from the right (wall) to the left
        px.HL(2, 24, 1, Iron); px.HL(2, 24, 2, IronLite);
        px.S(24, 0, Iron); px.S(25, 1, Iron); px.S(25, 2, Iron); px.S(24, 3, Iron);
        px.S(20, 3, Iron); px.S(19, 4, Iron); px.S(18, 5, Iron); px.S(18, 6, Iron);
        px.VL(5, 3, 6, Iron); px.VL(20, 3, 6, Iron);
        // board
        px.R(2, 7, 22, 19, Wood); px.HL(2, 23, 7, WoodLite); px.VL(2, 7, 25, WoodLite);
        px.HL(2, 23, 25, WoodDark); px.VL(23, 7, 25, WoodDark);
        px.R(4, 9, 18, 15, WoodDark); px.R(5, 10, 16, 13, Wood);
        // flask
        px.R(11, 11, 4, 2, Cork); px.R(11, 13, 4, 2, GlassHi);
        for (int y = 15; y <= 21; y++) { int h = y < 17 ? 3 : (y > 20 ? 3 : 4); for (int x = 13 - h; x <= 12 + h; x++) px.S(x, y, Green); }
        px.HL(10, 15, 17, LeafDark); px.S(10, 16, GlassHi); px.S(9, 18, GlassHi);
        // leaf
        px.S(17, 13, LeafLite); px.S(18, 12, LeafLite); px.S(18, 13, Leaf); px.S(19, 12, Leaf); px.S(17, 14, LeafDark);
        px.Outline(Ink);
        return px;
    }

    public static Px Table()
    {
        var px = new Px(36, 22);
        px.R(4, 12, 3, 10, WoodDark); px.R(29, 12, 3, 10, WoodDark);
        px.R(1, 8, 34, 4, Wood); px.HL(1, 34, 8, WoodLite);
        // blue cloth with a scalloped hem
        px.R(1, 10, 34, 4, Cloth); px.HL(1, 34, 10, ClothLite);
        for (int x = 1; x <= 34; x += 4) { px.S(x + 1, 14, Cloth); px.S(x + 2, 14, Cloth); px.S(x + 1, 15, ClothDark); }
        px.HL(1, 34, 13, ClothDark);
        // wares: red bottle, blue bottle, herb jar, small crate
        px.R(4, 3, 3, 5, Red); px.S(5, 2, Cork); px.S(4, 4, GlassHi);
        px.R(9, 4, 4, 4, Blue); px.S(10, 3, Cork); px.S(11, 2, Cork); px.S(9, 5, GlassHi);
        px.R(16, 2, 6, 6, GlassHi); px.R(17, 4, 4, 3, Leaf); px.HL(16, 21, 2, Cork);
        px.R(24, 4, 8, 4, WoodLite); px.HL(24, 31, 4, Wood); px.S(26, 3, Yellow); px.S(28, 3, Red); px.S(30, 3, Green);
        px.Outline(Ink);
        return px;
    }

    public static Px Barrel()
    {
        var px = new Px(14, 18);
        px.R(2, 3, 10, 14, Wood); px.R(1, 5, 12, 10, Wood);
        px.VL(4, 3, 16, WoodDark); px.VL(9, 3, 16, WoodDark); px.VL(2, 4, 15, WoodLite);
        px.HL(1, 12, 6, Iron); px.HL(1, 12, 13, Iron);
        px.R(3, 1, 8, 3, WoodLite); px.HL(3, 10, 3, WoodDark);
        px.Outline(Ink);
        return px;
    }

    public static Px HerbCrate()
    {
        var px = new Px(20, 16);
        px.R(1, 6, 18, 10, Wood); px.HL(1, 18, 6, WoodLite); px.HL(1, 18, 11, WoodDark); px.VL(9, 7, 15, WoodDark);
        for (int x = 2; x <= 17; x++)
        {
            int h = 2 + Hash(x, 0, 9) % 4;
            for (int y = 6 - h; y < 6; y++) px.S(x, y, y == 6 - h ? LeafLite : (x % 3 == 0 ? LeafDark : Leaf));
        }
        px.Outline(Ink);
        return px;
    }

    public static Px Shadow(int w, int h)
    {
        var px = new Px(w, h);
        Color s = Color.FromArgb(70, 20, 40, 30);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            double dx = (x + 0.5 - w / 2.0) / (w / 2.0), dy = (y + 0.5 - h / 2.0) / (h / 2.0);
            if (dx * dx + dy * dy <= 1) px.S(x, y, s);
        }
        return px;
    }

    // checkpoint-1 export list, kept for history. The live list is Run() in OvBuildings.cs.
    public static void RunV1(string assetDir)
    {
        var cobA = Cobble(1); var cobB = Cobble(2);
        var slabA = Slab(0); var slabB = Slab(1);
        cobA.Save(Path.Combine(assetDir, "OV_Cobble_A.png"));
        cobB.Save(Path.Combine(assetDir, "OV_Cobble_B.png"));
        slabA.Save(Path.Combine(assetDir, "OV_Slab_A.png"));
        slabB.Save(Path.Combine(assetDir, "OV_Slab_B.png"));
        CurbTop().Save(Path.Combine(assetDir, "OV_Curb_Top.png"));
        CurbLeft().Save(Path.Combine(assetDir, "OV_Curb_Left.png"));
        CurbRight().Save(Path.Combine(assetDir, "OV_Curb_Right.png"));
        for (int q = 0; q < 4; q++) Split(cobA, slabA, q & 1, q >> 1).Save(Path.Combine(assetDir, "OV_Split_" + q + ".png"));
        ShopV1().Save(Path.Combine(assetDir, "OV_Shop_Apothecary.png"));
        Sign().Save(Path.Combine(assetDir, "OV_Sign_Apothecary.png"));
        Table().Save(Path.Combine(assetDir, "OV_Table_Wares.png"));
        Barrel().Save(Path.Combine(assetDir, "OV_Barrel.png"));
        HerbCrate().Save(Path.Combine(assetDir, "OV_Crate_Herbs.png"));
        Shadow(44, 14).Save(Path.Combine(assetDir, "OV_Shadow_Tree.png"));
    }
}
