// GAME01 Original Village ground v2 (grass + dirt + grass fringes). System.Drawing, C# 5.
// Needs OvArt.cs (Px, Hash, C). Run (PowerShell, project root):
// $T="Docs\WorldArt\OriginalVillage\tools"; Add-Type -Path "$T\OvArt.cs","$T\OvBuildings.cs","$T\OvGround.cs" -ReferencedAssemblies System.Drawing; [Ov]::RunGround("Assets\Resources\World\OriginalVillage")
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    // grass: mid green with a slight teal lean, same value range as the old tile (#709E48)
    static readonly Color GrDeep = C(0x46703A), GrDark = C(0x578545), GrBase = C(0x699A4C), GrMid = C(0x75A652), GrLite = C(0x88B85C), GrTip = C(0xA0CA6C);
    // dirt: warm path brown, a touch darker than the cobbles so the street still reads first
    static readonly Color DtDeep = C(0x6E5034), DtDark = C(0x86633F), DtBase = C(0x9E7A4E), DtMid = C(0xAA8659), DtLite = C(0xBC9A6B), DtPeb = C(0xCDB48C);
    static readonly Color FlWhite = C(0xEEEAD8), FlYellow = C(0xE8C850), FlPink = C(0xE08AA8), FlBlue = C(0x8FA8E0);

    // periodic smooth value noise (0..1), period = n lattice cells over size px
    static double PNoise(int x, int y, int size, int n, int seed)
    {
        double fx = x * n / (double)size, fy = y * n / (double)size;
        int x0 = (int)Math.Floor(fx), y0 = (int)Math.Floor(fy);
        double tx = fx - x0, ty = fy - y0;
        tx = tx * tx * (3 - 2 * tx); ty = ty * ty * (3 - 2 * ty);
        Func<int, int, double> v = (a, b) => (Hash(((a % n) + n) % n, ((b % n) + n) % n, seed) % 1000) / 1000.0;
        double a0 = v(x0, y0) + (v(x0 + 1, y0) - v(x0, y0)) * tx;
        double a1 = v(x0, y0 + 1) + (v(x0 + 1, y0 + 1) - v(x0, y0 + 1)) * tx;
        return a0 + (a1 - a0) * ty;
    }

    static void Wrap(Px px, int x, int y, Color c) { px.S(((x % px.W) + px.W) % px.W, ((y % px.H) + px.H) % px.H, c); }

    // 3 px grass tuft: two light tips over a dark root (top-left light)
    static void Tuft(Px px, int x, int y, bool wrap)
    {
        Action<int, int, Color> s = (a, b, c) => { if (wrap) Wrap(px, a, b, c); else px.S(a, b, c); };
        s(x - 1, y, GrLite); s(x + 1, y - 1, GrTip); s(x, y, GrMid);
        s(x - 1, y + 1, GrDark); s(x, y + 1, GrDark); s(x + 1, y + 1, GrDark);
    }

    // periodic noise on a W x H canvas (nx, ny lattice cells), wraps on both axes
    static double PNoise2(int x, int y, int w, int h, int nx, int ny, int seed)
    {
        double fx = x * nx / (double)w, fy = y * ny / (double)h;
        int x0 = (int)Math.Floor(fx), y0 = (int)Math.Floor(fy);
        double tx = fx - x0, ty = fy - y0;
        tx = tx * tx * (3 - 2 * tx); ty = ty * ty * (3 - 2 * ty);
        Func<int, int, double> v = (a, b) => (Hash(((a % nx) + nx) % nx, ((b % ny) + ny) % ny, seed) % 1000) / 1000.0;
        double a0 = v(x0, y0) + (v(x0 + 1, y0) - v(x0, y0)) * tx;
        double a1 = v(x0, y0 + 1) + (v(x0 + 1, y0 + 1) - v(x0, y0 + 1)) * tx;
        return a0 + (a1 - a0) * ty;
    }

    // 128 px seamless grass, cut into 8x8 cells of 16 px in Unity. Soft patches, fine blade grain.
    public static Px Grass(int seed)
    {
        const int N = 128;
        var px = new Px(N, N);
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            double lo = PNoise(x, y, N, 5, seed) * 0.6 + PNoise(x, y, N, 11, seed + 11) * 0.4;
            bool chk = ((x + y) & 1) == 0;
            Color c = GrBase;
            if (lo > 0.64 || (lo > 0.60 && chk)) c = GrMid;           // dithered 1 px border, no hard blobs
            else if (lo < 0.30 || (lo < 0.34 && chk)) c = GrDark;
            px.S(x, y, c);
        }
        // blade grain: light tip over dark root, 1 px each
        for (int i = 0; i < 520; i++)
        {
            int x = Hash(i, 1, seed) % N, y = Hash(i, 2, seed) % N;
            Color tip = px.G(x, y) == GrMid ? GrLite : GrMid;
            if (px.G(x, y) == GrDark) tip = GrBase;
            Wrap(px, x, y, tip);
            Wrap(px, x, y + 1, px.G(x, y + 1) == GrDark ? GrDeep : GrDark);
        }
        for (int i = 0; i < 40; i++) Tuft(px, Hash(i, 3, seed) % N, Hash(i, 4, seed) % N, true);
        return px;
    }

    // 64 x 32 seamless dirt path (4x2 cells): worn light centre, darker packed edges, small pebbles.
    public static Px DirtV2(int seed)
    {
        const int W = 64, H = 32;
        var px = new Px(W, H);
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            double lo = PNoise2(x, y, W, H, 8, 4, seed) * 0.6 + PNoise2(x, y, W, H, 16, 8, seed + 3) * 0.4;
            double edge = Math.Abs(y - 15.5) / 16.0;                  // 0 centre .. 1 rim
            double v = lo - edge * 0.26 + 0.09;
            bool chk = ((x + y) & 1) == 0;
            Color c = DtBase;
            if (v > 0.66 || (v > 0.62 && chk)) c = DtMid;
            else if (v < 0.30 || (v < 0.34 && chk)) c = DtDark;
            int h = Hash(x, y, seed + 9) % 100;
            if (h < 3) c = DtDark; else if (h > 97 && edge < 0.6) c = DtLite;
            px.S(x, y, c);
        }
        // pebbles: lit top-left, shaded bottom-right
        for (int i = 0; i < 16; i++)
        {
            int x = Hash(i, 4, seed) % W, y = Hash(i, 6, seed) % H;
            Wrap(px, x, y, DtPeb);
            if (i % 2 == 0) { Wrap(px, x + 1, y, DtLite); Wrap(px, x + 2, y + 1, DtDeep); }
            Wrap(px, x + 1, y + 1, DtDeep);
            if (i % 3 == 0) Wrap(px, x, y + 1, DtDark);
        }
        return px;
    }

    // 16 px transparent grass details placed on top of the base grass.
    public static Px GrassDeco(int kind)
    {
        var px = new Px(16, 16);
        switch (kind)
        {
            case 0: Tuft(px, 5, 7, false); Tuft(px, 9, 9, false); Tuft(px, 7, 11, false); break;                  // tuft clump
            case 1: Tuft(px, 6, 6, false); px.S(10, 10, FlWhite); px.S(9, 11, FlWhite); px.S(11, 11, FlWhite); px.S(10, 12, FlWhite); px.S(10, 11, FlYellow); px.S(10, 13, GrDark); break; // daisy
            case 2: px.S(4, 5, FlYellow); px.S(4, 6, GrDark); px.S(11, 8, FlYellow); px.S(11, 9, GrDark); px.S(7, 12, FlYellow); px.S(7, 13, GrDark); break; // buttercups
            case 3: px.S(6, 7, FlPink); px.S(5, 8, FlPink); px.S(7, 8, FlPink); px.S(6, 8, FlWhite); px.S(6, 9, GrDark); Tuft(px, 10, 11, false); break; // pink bloom
            case 4: // clover patch
                for (int i = 0; i < 5; i++) { int x = 5 + (i * 3) % 7, y = 6 + (i * 5) % 6; px.S(x, y, GrLite); px.S(x + 1, y, GrMid); px.S(x, y + 1, GrMid); px.S(x + 1, y + 1, GrDark); }
                break;
            case 5: px.S(8, 8, C(0xB8B4A8)); px.S(9, 8, C(0x9C988C)); px.S(8, 9, C(0x8A867C)); px.S(9, 9, C(0x6E6A62)); px.S(4, 12, FlBlue); px.S(4, 13, GrDark); break; // pebble + bluebell
        }
        return px;
    }

    // Grass fringe drawn on the path tile, on the side that touches grass. side: 0 N, 1 E, 2 S, 3 W.
    public static Px GrassEdge(int side, int seed)
    {
        var px = new Px(16, 16);
        for (int i = 0; i < 16; i++)
        {
            int d = 1 + Hash(i / 2, side, seed) % 3;                 // 1..3 px reach, changes every 2 px
            if (Hash(i, side, seed + 4) % 5 == 0) d += 1;            // odd long blade
            for (int k = 0; k < d; k++)
            {
                Color c = k == d - 1 ? GrMid : GrBase;
                if (side == 2 && k == d - 1) c = GrLite;              // south fringe faces the light
                Put(px, side, i, k, c);
            }
            // soft soil shadow just past the north / west fringe (grass sits a bit higher than the path)
            if ((side == 0 || side == 3) && Hash(i, side, seed + 9) % 4 != 0) Put(px, side, i, d, Color.FromArgb(70, 40, 28, 20));
        }
        return px;
    }

    // Tiny corner tuft for a path tile whose only grass neighbour is diagonal. corner: 0 NW, 1 NE, 2 SE, 3 SW.
    public static Px GrassCorner(int corner)
    {
        var px = new Px(16, 16);
        int sx = (corner == 1 || corner == 2) ? 1 : 0, sy = (corner >= 2) ? 1 : 0;
        int[,] shape = { { 3, 2, 1 }, { 2, 1, 0 }, { 1, 0, 0 } };
        for (int j = 0; j < 3; j++) for (int i = 0; i < 3; i++)
        {
            if (shape[j, i] == 0) continue;
            int x = sx == 0 ? i : 15 - i, y = sy == 0 ? j : 15 - j;
            px.S(x, y, shape[j, i] >= 2 ? GrBase : GrMid);
        }
        return px;
    }

    static void Put(Px px, int side, int i, int k, Color c)
    {
        if (side == 0) px.S(i, k, c);
        else if (side == 2) px.S(i, 15 - k, c);
        else if (side == 3) px.S(k, i, c);
        else px.S(15 - k, i, c);
    }

    // Mock patch (grass field, dirt road, cobble street on the right) scaled x4, for review only.
    public static void PreviewGround(string cobblePng, string outPng)
    {
        var gr = Grass(21); var dt = DirtV2(4);
        Px cob; using (var b = new Bitmap(cobblePng)) { cob = new Px(b.Width, b.Height); for (int y = 0; y < b.Height; y++) for (int x = 0; x < b.Width; x++) cob.P[x, y] = b.GetPixel(x, y); }
        var deco = new Px[6]; for (int k = 0; k < 6; k++) deco[k] = GrassDeco(k);
        var edge = new Px[4]; for (int s = 0; s < 4; s++) edge[s] = GrassEdge(s, 31);
        const int W = 16, H = 10;
        Func<int, int, char> kind = (x, y) => (x < 0 || y < 0 || x >= W || y >= H) ? 'g' : (x >= 12 ? 'c' : ((y == 4 || y == 5) ? 'd' : 'g'));
        var outPx = new Px(W * 16, H * 16);
        Action<Px, int, int, int, int> blit = (src, sx, sy, dx, dy) =>
        {
            for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) { var c = src.G(sx + x, sy + y); if (c.A == 0) continue; var o = outPx.G(dx + x, dy + y); if (c.A < 255) c = Color.FromArgb(255, (c.R * c.A + o.R * (255 - c.A)) / 255, (c.G * c.A + o.G * (255 - c.A)) / 255, (c.B * c.A + o.B * (255 - c.A)) / 255); outPx.S(dx + x, dy + y, c); }
        };
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            char k = kind(x, y);
            if (k == 'g') { blit(gr, (x % 8) * 16, (y % 8) * 16, x * 16, y * 16); int h = Hash(x, y, 77); if (h % 7 == 0) blit(deco[(h >> 3) % 6], 0, 0, x * 16, y * 16); continue; }
            if (k == 'd') blit(dt, (x % 4) * 16, ((y - 4) % 2 + 2) % 2 * 16, x * 16, y * 16); else blit(cob, (x % 3) * 16, (y % 3) * 16, x * 16, y * 16);
            if (kind(x, y - 1) == 'g') blit(edge[0], 0, 0, x * 16, y * 16);
            if (kind(x + 1, y) == 'g') blit(edge[1], 0, 0, x * 16, y * 16);
            if (kind(x, y + 1) == 'g') blit(edge[2], 0, 0, x * 16, y * 16);
            if (kind(x - 1, y) == 'g') blit(edge[3], 0, 0, x * 16, y * 16);
        }
        var big = new Px(W * 64, H * 64);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = outPx.P[x / 4, y / 4];
        big.Save(outPng);
    }

    public static void RunGround(string assetDir)
    {
        Grass(21).Save(Path.Combine(assetDir, "OV_Grass.png"));
        DirtV2(4).Save(Path.Combine(assetDir, "OV_Dirt.png"));
        for (int k = 0; k < 6; k++) GrassDeco(k).Save(Path.Combine(assetDir, "OV_GrassDeco_" + k + ".png"));
        string[] sides = { "N", "E", "S", "W" };
        for (int s = 0; s < 4; s++) GrassEdge(s, 31).Save(Path.Combine(assetDir, "OV_GrassEdge_" + sides[s] + ".png"));
        string[] corners = { "NW", "NE", "SE", "SW" };
        for (int c = 0; c < 4; c++) GrassCorner(c).Save(Path.Combine(assetDir, "OV_GrassCorner_" + corners[c] + ".png"));
    }
}
