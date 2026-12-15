// GAME01 tall-grass meadow (wild, non-buildable land / open world ground) with wind sway, split into a back layer
// and a front layer that covers the lower legs, plus light drifting mist for unexplored areas. Original art.
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    static readonly Color TgShadow = C(0x3E6A50), TgBase = C(0x568C68), TgMid = C(0x6CA47C), TgLite = C(0x8CC294), TgTip = C(0xACD8A4), TgGround = C(0x54866A);

    // clumps per tile variant: (centreX, rootRow 0..15, height, bladeCount)
    static int[][] Clumps(int variant)
    {
        var list = new System.Collections.Generic.List<int[]>();
        int n = variant == 2 ? 3 : 6;
        for (int i = 0; i < n; i++)
        {
            int cx = 1 + (i * 5 + Hash(i, 1, 40 + variant) % 4) % 15;
            int ry = (variant == 2 ? 6 : 2) + (i * 3 + Hash(i, 2, 40 + variant) % 3) % (variant == 2 ? 8 : 10);
            int h = (variant == 2 ? 7 : 10) + Hash(i, 3, 40 + variant) % (variant == 2 ? 3 : 5);
            int blades = 4 + Hash(i, 4, 40 + variant) % 2;
            list.Add(new[] { cx, ry, h, blades });
        }
        list.Sort((a, b) => a[1].CompareTo(b[1]));
        return list.ToArray();
    }

    // frame f 0-3 sway; part 0 = back (all clumps), 1 = front (clumps rooted in the lowest 5 rows only)
    // Canvas 16 x 28: the tile occupies rows 12..27, blades rise up to ~14 px above their root.
    public static Px TallGrass(int variant, int f, int part)
    {
        var px = new Px(16, 28);
        int[] sway = { -1, 0, 1, 0 };
        foreach (var cl in Clumps(variant))
        {
            int cx = cl[0], ry = cl[1] + 12, h = cl[2], nb = cl[3];
            bool front = cl[1] >= 11;
            if (part == 1 && !front) continue;
            // ground shadow under the clump (back layer only)
            if (part == 0) for (int x = -3; x <= 3; x++) px.S(((cx + x) % 16 + 16) % 16, ry + 1, Color.FromArgb(120, 0x2E, 0x52, 0x3E));
            for (int b = 0; b < nb; b++)
            {
                double spread = (b - (nb - 1) / 2.0) * 0.9;                 // fan out
                int bh = h - Math.Abs(b - nb / 2) * 2 - (b % 2);
                for (int k = 0; k < bh; k++)
                {
                    double t = k / (double)Math.Max(1, bh - 1);
                    int x = cx + (int)Math.Round(spread * t * 2.0 + sway[f] * t * t * 2.5);
                    int y = ry - k;
                    Color c = k == bh - 1 ? TgTip : (t > 0.6 ? TgLite : (t > 0.3 ? TgMid : (k < 2 ? TgShadow : TgBase)));
                    px.S(((x % 16) + 16) % 16, y, c);
                }
            }
        }
        if (part == 0 && variant == 1) { px.S(4, 15, FlPurple); px.S(12, 19, FlWhite); }
        // dense low fringe along the tile's bottom rows: in the front layer it always covers the feet
        if (variant != 2)
            for (int x = 0; x < 16; x += 2)
            {
                int hh = 4 + Hash(x, variant, 61) % 4, root = 26 + (x / 2) % 2;
                for (int k = 0; k < hh; k++)
                {
                    double t = k / (double)(hh - 1);
                    int xx = x + (int)Math.Round(sway[f] * t * t * 1.5);
                    px.S(((xx % 16) + 16) % 16, root - k, k == hh - 1 ? TgTip : (t > 0.5 ? TgLite : (k == 0 ? TgShadow : TgBase)));
                }
            }
        return px;
    }

    // light mist blob (dithered alpha), w x h, variant seed; drifts in Unity
    public static Px MistBlob(int w, int h, int seed)
    {
        var px = new Px(w, h);
        var c = C(0xDCE8E4);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            double dx = (x + 0.5 - w / 2.0) / (w / 2.0), dy = (y + 0.5 - h / 2.0) / (h / 2.0);
            double r = dx * dx + dy * dy;
            double n = PNoise2(x, y, w, h, 6, 3, seed) * 0.6 + PNoise2(x, y, w, h, 12, 6, seed + 1) * 0.4;
            double v = (1 - r) * 0.9 + (n - 0.5) * 0.7;
            if (v <= 0.05) continue;
            int a = v > 0.55 ? 80 : (v > 0.3 ? 55 : 30);
            if (a == 30 && (x + y) % 2 == 1) continue;                       // dither the thin edge
            px.S(x, y, Color.FromArgb(a, c.R, c.G, c.B));
        }
        return px;
    }

    // seamless 32x32 haze tile (very low alpha), scrolls slowly as a base layer over unexplored land
    public static Px HazeTile()
    {
        var px = new Px(32, 32);
        for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
        {
            double n = PNoise2(x, y, 32, 32, 4, 4, 5);
            int a = n > 0.6 ? 40 : (n > 0.4 ? 26 : 14);
            px.S(x, y, Color.FromArgb(a, 0xD2, 0xDE, 0xDC));
        }
        return px;
    }

    // ---------- candidate: 4 frames of a meadow scene with the hero standing in it + mist ----------
    public static void PreviewMeadow(string heroPng, string outPng)
    {
        const int W = 224, H = 144;
        Px hero = LoadPx(heroPng);
        var board = new Px(W * 2 + 12, H * 2 + 12 + 64);
        for (int y = 0; y < board.H; y++) for (int x = 0; x < board.W; x++) board.S(x, y, C(0x22252C));
        var gr = GrassRef(8); var dt = DirtRef(4);
        var blobs = new[] { MistBlob(96, 40, 3), MistBlob(80, 32, 9), MistBlob(112, 44, 15) };
        var haze = HazeTile();
        for (int f = 0; f < 4; f++)
        {
            var o = new Px(W, H);
            // ground: explored short grass on the left 6 tiles (with a dirt path), wild meadow on the right
            Func<int, int, bool> wild = (tx, ty) => tx >= 6 || (ty <= 1 && tx >= 3);
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) o.S(x, y, (x > 20 && x < 44 && y > 60) ? dt.G(x % 64, y % 32) : gr.G(x % 64, y % 64));
            int tilesX = W / 16, tilesY = H / 16;
            // back layer for every wild tile (row by row), then characters, then front layers by row (Y-sort)
            int heroWildX = 150, heroWildY = 100, heroYardX = 34, heroYardY = 110;   // feet positions
            for (int ty = -1; ty < tilesY + 1; ty++)
            {
                for (int tx = 0; tx < tilesX; tx++)
                {
                    if (!wild(tx, Math.Max(0, ty))) continue;
                    int v = Hash(tx, ty, 3) % 5 == 0 ? 1 : (Hash(tx, ty, 4) % 4 == 0 ? 2 : 0);
                    if (tx == 6 || (ty == 1 && tx < 6)) v = 2;                                     // sparse edge row next to the yard
                    int fr = (f + tx / 2) % 4;                                                     // wind wave across columns
                    Blit(o, TallGrass(v, fr, 0), tx * 16, ty * 16 - 12);
                }
            }
            // characters (hero inside the meadow + hero on short grass for comparison)
            Feet(o, hero, heroWildX, heroWildY); Feet(o, hero, heroYardX, heroYardY);
            // front layer only for tiles whose bottom edge is below the hero's feet (they are "in front")
            for (int ty = 0; ty < tilesY + 1; ty++) for (int tx = 0; tx < tilesX; tx++)
            {
                if (!wild(tx, ty)) continue;
                int bottom = ty * 16 + 16;
                bool coversHero = bottom > heroWildY - 2 && bottom - 16 <= heroWildY && Math.Abs(tx * 16 + 8 - heroWildX) <= 16;
                if (!coversHero) continue;
                int v = Hash(tx, ty, 3) % 5 == 0 ? 1 : (Hash(tx, ty, 4) % 4 == 0 ? 2 : 0);
                if (tx == 6) v = 2;
                int fr = (f + tx / 2) % 4;
                Blit(o, TallGrass(v, fr, 1), tx * 16, ty * 16 - 12);
            }
            // mist over the unexplored part (x >= 112): haze tiles + 3 drifting blobs (2 px per frame)
            for (int y = 0; y < H; y++) for (int x = 112; x < W; x++)
            {
                var hz = haze.G(((x + f * 2) % 32 + 32) % 32, y % 32);
                var c = o.G(x, y); int a = hz.A * Math.Min(1, (x - 112) / 24 + 1) ;
                double k = a / 255.0 * Math.Min(1.0, (x - 112) / 32.0 + 0.2);
                o.S(x, y, Color.FromArgb(255, (int)(c.R + (hz.R - c.R) * k), (int)(c.G + (hz.G - c.G) * k), (int)(c.B + (hz.B - c.B) * k)));
            }
            Blit(o, blobs[0], 120 + f * 3, 14); Blit(o, blobs[1], 160 - f * 2, 70); Blit(o, blobs[2], 128 + f * 2, 104);
            Blit(board, o, 4 + (f % 2) * (W + 4), 4 + (f / 2) * (H + 4));
        }
        // strip: tile variants x 4 frames (back) and front layers, at the bottom
        int sy = H * 2 + 16;
        for (int v = 0; v < 3; v++) for (int f = 0; f < 4; f++)
        {
            int x = 6 + (v * 4 + f) * 18;
            for (int yy = 0; yy < 16; yy++) for (int xx = 0; xx < 16; xx++) board.S(x + xx, sy + 12 + yy, gr.G(xx, yy));
            Blit(board, TallGrass(v, f, 0), x, sy);
            Blit(board, TallGrass(v, f, 1), x, sy + 30);
        }
        var big = new Px(board.W * 2, board.H * 2);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = board.P[x / 2, y / 2];
        big.Save(outPng);
    }
}

