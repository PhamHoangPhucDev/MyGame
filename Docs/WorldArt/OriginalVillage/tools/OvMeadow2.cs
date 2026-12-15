// GAME01 tall-grass v2 (clip-19 style): tall grass as soft MASSES (not tufts) with a scalloped blade edge on top,
// a shadow lip below, faint vertical strokes, a wind gust band sweeping across, a "grass skirt" that hides the
// lower legs, and clean banded mist wisps. Original art.
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    static readonly Color MgFill = C(0x5F9A78), MgFill2 = C(0x5A9474), MgStroke = C(0x6EA886), MgTip = C(0x84BC96), MgTipHi = C(0x9ACCA6), MgShadow = C(0x4C8064), MgGust = C(0x6BA684);

    // mass field over a scene: true where tall grass grows
    static bool MassAt(double lx, double ly, int seed)
    {
        double n = PNoise2((int)(lx * 16), (int)(ly * 16), 1024, 1024, 24, 24, seed) * 0.65 + PNoise2((int)(lx * 16), (int)(ly * 16), 1024, 1024, 64, 64, seed + 2) * 0.35;
        return n > 0.47;
    }

    // paints tall grass masses into o for frame f (0-3). mass(x, y) in pixel space.
    public static void PaintMeadow(Px o, Func<int, int, bool> mass, int f)
    {
        int W = o.W, H = o.H;
        int[] sway = { -1, 0, 1, 0 };
        var g = new Px(W, H);
        // 1) fill + faint strokes + gust band
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            if (!mass(x, y)) continue;
            Color c = ((x / 3 + y / 5) % 7 == 0) ? MgFill2 : MgFill;
            int band = ((x + y / 2 - f * 10) % 72 + 72) % 72;                  // gust sweeps right
            if (band < 9) c = MgGust;
            int hsh = Hash(x / 2, y / 3, 17) % 29;
            if (hsh == 0) c = MgStroke;                                          // short vertical stroke (2 px)
            if (Hash(x / 2, (y + 1) / 3, 17) % 29 == 0 && (y % 3) == 1) c = MgStroke;
            g.S(x, y, c);
        }
        // 2) shadow lip under the bottom edge, blade silhouettes over the top edge
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            bool m = mass(x, y);
            if (!m && y > 0 && mass(x, y - 1)) { g.S(x, y, MgShadow); if (y + 1 < H && !mass(x, y + 1)) g.S(x, y + 1, Color.FromArgb(110, 0x3E, 0x6A, 0x52)); }
            if (m && (y == 0 || !mass(x, y - 1)))
            {
                int h = 2 + Hash(x / 2, y, 23) % 4;                              // blade tips poke up 2-5 px
                if (x % 2 == 1) h = Math.Max(1, h - 2);
                for (int k = 1; k <= h; k++)
                {
                    double t = k / (double)h;
                    int xx = x + (int)Math.Round(sway[(f + x / 24) % 4] * t * t);
                    g.S(xx, y - k, k == h ? MgTipHi : MgTip);
                }
                g.S(x, y, MgTip);
            }
        }
        Blit(o, g, 0, 0);
    }

    // grass skirt drawn OVER a character standing inside a mass: 18 x 10, feet at (9, 8). frame f sway.
    public static Px GrassSkirt(int f)
    {
        var px = new Px(18, 10);
        int[] sway = { -1, 0, 1, 0 };
        for (int x = 0; x < 18; x++)
        {
            int top = 6 + (Hash(x / 2, 1, 31) % 2) - (x % 2);
            if (x < 2 || x > 15) top += 2;                                      // rounder ends
            for (int y = top; y < 10; y++) px.S(x, y, y == top ? MgTip : (y == top + 1 ? MgStroke : MgFill));
            int tipH = 1 + Hash(x, 2, 31) % 3;
            for (int k = 1; k <= tipH; k++) px.S(x + (k == tipH ? sway[f] : 0), top - k, k == tipH ? MgTipHi : MgTip);
        }
        return px;
    }

    // clean mist wisp: long ellipse, 3 stepped alpha bands, no noise. w x h.
    public static Px MistWisp(int w, int h)
    {
        var px = new Px(w, h);
        var c = C(0xE2ECEA);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            double dx = (x + 0.5 - w / 2.0) / (w / 2.0), dy = (y + 0.5 - h / 2.0) / (h / 2.0);
            double r = dx * dx + dy * dy * 1.0;
            if (r > 1) continue;
            int a = r < 0.25 ? 70 : (r < 0.6 ? 46 : 24);
            px.S(x, y, Color.FromArgb(a, c.R, c.G, c.B));
        }
        return px;
    }

    public static void PreviewMeadow2(string heroPng, string outPng)
    {
        const int W = 240, H = 150;
        Px hero = LoadPx(heroPng);
        var board = new Px(W * 2 + 12, H * 2 + 12);
        for (int y = 0; y < board.H; y++) for (int x = 0; x < board.W; x++) board.S(x, y, C(0x22252C));
        var gr = GrassRef(8); var dt = DirtRef(4);
        var wisps = new[] { MistWisp(150, 22), MistWisp(110, 16), MistWisp(170, 26) };
        int heroX = 150, heroY = 104;                       // hero feet inside a mass
        Func<int, int, bool> mass = (x, y) =>
        {
            if (x < 96) return false;                       // explored side: no tall grass
            double ex = (x - heroX) / 26.0, ey = (y - heroY) / 16.0; if (ex * ex + ey * ey < 1 + 0.15 * Math.Sin(x * 0.4 + y * 0.3)) return true;   // the hero stands in a soft patch
            double edge = (x - 96) / 30.0;                  // patches thin out toward the explored edge
            double n = PNoise2(x, y, 1024, 1024, 24, 24, 5) * 0.65 + PNoise2(x, y, 1024, 1024, 64, 64, 7) * 0.35; return n > 0.47 + Math.Max(0, 1 - edge) * 0.2;
        };
        for (int f = 0; f < 4; f++)
        {
            var o = new Px(W, H);
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) o.S(x, y, (x > 24 && x < 48 && y > 56) ? dt.G(x % 64, y % 32) : gr.G(x % 64, y % 64));
            PaintMeadow(o, mass, f);
            Feet(o, hero, heroX, heroY);
            Feet(o, GrassSkirt(f), heroX, heroY + 2);       // hides the lower legs
            Feet(o, hero, 36, 112);
            // light mist over the unexplored side: a faint cool tint + 3 wisps drifting 3 px per frame
            for (int y = 0; y < H; y++) for (int x = 120; x < W; x++)
            {
                double k = Math.Min(1.0, (x - 120) / 60.0) * 0.12;
                var c = o.G(x, y);
                o.S(x, y, Color.FromArgb(255, (int)(c.R + (0xD8 - c.R) * k), (int)(c.G + (0xE4 - c.G) * k), (int)(c.B + (0xE6 - c.B) * k)));
            }
            Blit(o, wisps[0], 110 + f * 3, 20); Blit(o, wisps[1], 150 - f * 2, 62); Blit(o, wisps[2], 120 + f * 4, 118);
            Blit(board, o, 4 + (f % 2) * (W + 4), 4 + (f / 2) * (H + 4));
        }
        var big = new Px(board.W * 2, board.H * 2);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = board.P[x / 2, y / 2];
        big.Save(outPng);
    }
}

