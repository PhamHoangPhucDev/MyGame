// GAME01 day/night + pond life art: directional tree shadows, time tints, lamp/window glow, fireflies,
// butterflies, fish, ripples, frog, water sparkle. Needs OvHome3.cs etc.
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    // time keys: 0 morning (sun east -> shadows west), 1 noon, 2 afternoon, 3 evening, 4 night
    public static readonly string[] TimeNames = { "Morning", "Noon", "Afternoon", "Evening", "Night" };
    static readonly double[] ShDx = { -0.85, -0.05, 0.45, 0.95, 0.0 };
    static readonly double[] ShDy = { -0.22, -0.12, -0.18, -0.25, 0.0 };
    static readonly int[] ShA = { 80, 95, 85, 70, 35 };
    public static int TimeMode = -1;                 // used by PreviewHome3's tree drawing when >= 0

    // shadow of an 80x72 tree (foot at 40,72) on a 208 x 64 canvas, foot at (104, 44). Night = soft round blob.
    public static Px DirShadow(Px tree, int t)
    {
        var px = new Px(208, 64);
        const int FX = 104, FY = 44; const double HC = 46;
        var col = Color.FromArgb(ShA[t], 22, 52, 44);
        if (t == 4)
        {
            for (int y = 0; y < 64; y++) for (int x = 0; x < 208; x++) { double dx = (x + 0.5 - FX) / 22.0, dy = (y + 0.5 - FY) / 6.0; if (dx * dx + dy * dy <= 1) px.S(x, y, col); }
            return px;
        }
        double ox = ShDx[t] * HC, oy = ShDy[t] * HC;
        // canopy silhouette, squashed and shifted
        int top = 72, bot = 0, left = 80, right = 0;
        for (int y = 0; y < 52; y++) for (int x = 0; x < 80; x++) if (tree.On(x, y)) { if (y < top) top = y; if (y > bot) bot = y; if (x < left) left = x; if (x > right) right = x; }
        double cy = (top + bot) / 2.0;
        for (int y = 0; y < 52; y++) for (int x = 0; x < 80; x++)
        {
            if (!tree.On(x, y)) continue;
            int sx = (int)Math.Round(FX + (x - 40) + ox), sy = (int)Math.Round(FY + (y - cy) * 0.5 + oy - 4);
            px.S(sx, sy, col); px.S(sx, sy + 1, col);
        }
        // trunk shadow from the foot to under the canopy
        for (int i = 0; i <= 20; i++) { double k = i / 20.0; int sx = (int)Math.Round(FX + ox * k * 0.8), sy = (int)Math.Round(FY + oy * k * 0.8); for (int w = -3; w <= 3; w++) px.S(sx + w, sy, col); }
        return px;
    }

    // multiply-style tint for previews (Unity: global light colour / intensity, see the spec)
    public static readonly int[] TintRGB = { 0xFFE8C8, 0xFFFFFF, 0xFFF4E0, 0xF0A868, 0x5A6AA8 };
    public static readonly double[] TintK = { 0.18, 0.0, 0.08, 0.35, 0.55 };
    static Color Tint(Color c, int t)
    {
        int rgb = TintRGB[t]; double k = TintK[t];
        int r = (rgb >> 16) & 255, g = (rgb >> 8) & 255, b = rgb & 255;
        Func<int, int, int> m = (a, tt) => (int)Math.Round(a * (1 - k) + a * tt / 255.0 * k);
        return Color.FromArgb(c.A, m(c.R, r), m(c.G, g), m(c.B, b));
    }

    // stepped warm glow (additive look, drawn as alpha rings), radius r
    public static Px Glow(int r, int rgb)
    {
        var px = new Px(r * 2, r * 2);
        Color c0 = C(rgb);
        for (int y = 0; y < r * 2; y++) for (int x = 0; x < r * 2; x++)
        {
            double d = Math.Sqrt((x + 0.5 - r) * (x + 0.5 - r) + (y + 0.5 - r) * (y + 0.5 - r)) / r;
            int a = d < 0.35 ? 90 : (d < 0.65 ? 55 : (d < 1 ? 25 : 0));
            if (a > 0 && ((x + y) % 2 == 0 || d < 0.65)) px.S(x, y, Color.FromArgb(a, c0.R, c0.G, c0.B));
        }
        return px;
    }

    static void AddGlow(Px dst, Px glow, int cx, int cy)
    {
        for (int y = 0; y < glow.H; y++) for (int x = 0; x < glow.W; x++)
        {
            var g = glow.G(x, y); if (g.A == 0) continue;
            int X = cx - glow.W / 2 + x, Y = cy - glow.H / 2 + y; var o = dst.G(X, Y);
            dst.S(X, Y, Color.FromArgb(255, Math.Min(255, o.R + g.R * g.A / 255), Math.Min(255, o.G + g.G * g.A / 255), Math.Min(255, o.B + g.B * g.A / 255 / 2)));
        }
    }

    // ---------- animated sprites ----------
    // firefly 8x8, frame 0-3 (blink)
    public static Px Firefly(int f)
    {
        var px = new Px(8, 8);
        int[] a = { 255, 180, 80, 180 };
        var core = Color.FromArgb(a[f], 0xF6, 0xF0, 0x8A); var halo = Color.FromArgb(a[f] / 3, 0xE8, 0xF0, 0x70);
        px.S(4, 4, core); if (f != 2) { px.S(3, 4, halo); px.S(5, 4, halo); px.S(4, 3, halo); px.S(4, 5, halo); }
        return px;
    }

    // butterfly 8x8, kind 0 white, 1 orange; frame 0-3 (wings open -> closed)
    public static Px Butterfly(int kind, int f)
    {
        var px = new Px(8, 8);
        Color w = kind == 0 ? C(0xF2F0E8) : C(0xF0A458), d = kind == 0 ? C(0xC8C4BA) : C(0xC06A28);
        int[] span = { 3, 2, 1, 2 };
        int s = span[f];
        px.VL(4, 2, 5, DOut);
        for (int i = 1; i <= s; i++) { px.VL(4 - i, 2, 4, w); px.VL(4 + i, 2, 4, w); px.S(4 - i, 5, d); px.S(4 + i, 5, d); }
        px.S(3, 1, DOut); px.S(5, 1, DOut);
        return px;
    }

    // fish shadow under the water 16x8, frame 0-3 (tail swish), faces right
    public static Px FishShadow(int f)
    {
        var px = new Px(16, 8);
        var c = Color.FromArgb(110, 28, 60, 80);
        px.R(5, 3, 7, 3, c); px.HL(6, 10, 2, c); px.HL(6, 10, 6, c); px.S(12, 4, c); px.S(13, 4, c);
        int t = f == 1 ? -1 : (f == 3 ? 1 : 0);
        px.S(3, 3 + t, c); px.S(4, 4, c); px.S(3, 5 + t, c); px.S(2, 2 + t, c); px.S(2, 6 + t, c);
        return px;
    }

    // ripple ring 16x8, frame 0-3 (grows and fades)
    public static Px Ripple(int f)
    {
        var px = new Px(16, 8);
        int[] rx = { 2, 4, 6, 7 }; int[] ry = { 1, 2, 3, 3 }; int[] a = { 230, 190, 130, 70 };
        var c = Color.FromArgb(a[f], 0x8C, 0xC0, 0xD4);
        for (int i = 0; i < 64; i++) { double ang = i * Math.PI * 2 / 64; int x = (int)Math.Round(8 + Math.Cos(ang) * rx[f]), y = (int)Math.Round(4 + Math.Sin(ang) * ry[f]); px.S(x, y, c); }
        return px;
    }

    // frog 16x12 on a lily pad: 0-1 idle (throat), 2-4 jump (crouch, air, land)
    public static Px Frog(int f)
    {
        var px = new Px(16, 12);
        var g = C(0x6EA850); var gd = C(0x4E7A3A); var belly = C(0xC8DC8C);
        int lift = f == 3 ? 4 : 0;
        if (f != 3) for (int y = -2; y <= 2; y++) for (int x = -6; x <= 6; x++) if (x * x / 36.0 + y * y / 4.0 <= 1 && !(x == 2 && y < 0)) px.S(8 + x, 9 + y, x < 0 ? RLeafA[1] : RLeafA[2]);
        int by = 6 - lift + (f == 2 ? 1 : 0);
        px.R(5, by, 6, 3, g); px.HL(6, 9, by + 2, gd); px.R(6, by - 2, 4, 2, g); px.S(6, by - 3, g); px.S(9, by - 3, g);
        px.S(6, by - 3, C(0x2A2228)); px.S(9, by - 3, C(0x2A2228));
        if (f == 1) px.R(7, by + 1, 2, 1, belly);
        if (f == 3) { px.S(4, by + 3, gd); px.S(11, by + 3, gd); px.S(3, by + 4, gd); px.S(12, by + 4, gd); }
        else { px.S(4, by + 2, gd); px.S(11, by + 2, gd); }
        px.Outline(DOut);
        if (f == 4) { px.S(1, 10, DWaterLt); px.S(14, 10, DWaterLt); px.S(0, 11, DWaterLt); px.S(15, 11, DWaterLt); }
        return px;
    }

    // water sparkle 8x8, frame 0-2
    public static Px Sparkle(int f)
    {
        var px = new Px(8, 8);
        var c = Color.FromArgb(f == 1 ? 255 : 160, 0xE8, 0xF6, 0xFA);
        px.S(4, 4, c); if (f == 1) { px.S(4, 2, c); px.S(4, 6, c); px.S(2, 4, c); px.S(6, 4, c); } else if (f == 0) { px.S(3, 4, c); px.S(5, 4, c); }
        return px;
    }

    // house window glow overlay for night (same canvas as HD_BigHouse, pivot bottom centre)
    public static Px HouseNightWindows()
    {
        var px = new Px(128, 104);
        var lit = C(0xF4D47A); var hot = C(0xFFF0B0);
        Action<int, int, int, int> win = (x, y, w, h) => { px.R(x, y, w, h, lit); px.R(x + 1, y + 1, Math.Max(1, w / 3), Math.Max(1, h / 3), hot); };
        win(22, 82, 16, 11); win(88, 82, 16, 11);
        foreach (int wx in new[] { 20, 46, 72, 98 }) win(wx, 62, 10, 10);
        win(59, 28, 10, 9);
        px.R(51, 84, 3, 4, hot); px.R(74, 84, 3, 4, hot);
        return px;
    }

    // ---------- candidate board: 4 times of day of the home map centre + animated strips ----------
    public static void PreviewDayNight(string oldTreePng, string outPng)
    {
        const int PW = 256, PH = 256;      // whole home map per panel
        var board = new Px(PW * 2 + 12, PH * 2 + 12 + 40);
        for (int y = 0; y < board.H; y++) for (int x = 0; x < board.W; x++) board.S(x, y, C(0x22252C));
        int[] times = { 0, 1, 3, 4 };
        string tmp = Path.Combine(Path.GetTempPath(), "game01_dn_tmp.png");
        for (int p = 0; p < 4; p++)
        {
            int t = times[p];
            TimeMode = t;
            PreviewHome3(oldTreePng, tmp, true);
            TimeMode = -1;
            Px full; using (var b = new Bitmap(tmp)) { full = new Px(b.Width / 3, b.Height / 3); for (int y = 0; y < full.H; y++) for (int x = 0; x < full.W; x++) full.P[x, y] = b.GetPixel(x * 3, y * 3); }
            var panel = new Px(PW, PH);
            int x0 = 0, y0 = 0;
            for (int y = 0; y < PH; y++) for (int x = 0; x < PW; x++) panel.P[x, y] = Tint(full.G(x0 + x, y0 + y), t);
            if (t == 4 || t == 3)
            {
                var win = HouseNightWindows();
                // house feet at local (0, 3.1) -> image (128, 78.4); canvas 128x104 bottom-centre
                int hx = 128 - 64 - x0, hy = (int)Math.Round((8 - 3.1) * 16) - 104 - y0;
                if (t == 4) Blit(panel, win, hx, hy);
                var glowL = Glow(14, 0xF4C878);
                foreach (var lx in new[] { -2.2f, -0.7f, 0.8f, 2.3f }) AddGlow(panel, glowL, (int)Math.Round((lx + 8) * 16) - x0, (int)Math.Round((8 - 1.2) * 16) - y0 - 12);
                if (t == 4)
                {
                    AddGlow(panel, Glow(16, 0xF4C878), 128 - x0 - 30, (int)Math.Round((8 - 3.1) * 16) - y0 - 16); AddGlow(panel, Glow(16, 0xF4C878), 128 - x0 + 32, (int)Math.Round((8 - 3.1) * 16) - y0 - 16);
                    int[,] ff = { { 30, 96 }, { 52, 110 }, { 140, 40 }, { 160, 88 }, { 18, 60 }, { 120, 118 } };
                    for (int i = 0; i < ff.GetLength(0); i++) { Blit(panel, Firefly(i % 4), ff[i, 0], ff[i, 1]); AddGlow(panel, Glow(5, 0xE8F070), ff[i, 0] + 4, ff[i, 1] + 4); }
                }
            }
            if (t == 1) { Blit(panel, Butterfly(0, 0), 46, 92); Blit(panel, Butterfly(1, 2), 150, 64); }
            Blit(board, panel, 4 + (p % 2) * (PW + 4), 4 + (p / 2) * (PH + 4));
        }
        // animated strips
        int sy = PH * 2 + 14;
        for (int f = 0; f < 4; f++) Blit(board, Butterfly(0, f), 6 + f * 10, sy);
        for (int f = 0; f < 4; f++) Blit(board, Butterfly(1, f), 6 + f * 10, sy + 10);
        for (int f = 0; f < 4; f++) Blit(board, Firefly(f), 50 + f * 10, sy + 4);
        var water = new Px(130, 32); for (int y = 0; y < 32; y++) for (int x = 0; x < 130; x++) water.S(x, y, DWater);
        for (int f = 0; f < 4; f++) Blit(water, FishShadow(f), 2 + f * 18, 2);
        for (int f = 0; f < 4; f++) Blit(water, Ripple(f), 2 + f * 18, 12);
        for (int f = 0; f < 3; f++) Blit(water, Sparkle(f), 78 + f * 10, 4);
        for (int f = 0; f < 5; f++) Blit(water, Frog(f), 40 + f * 18, 20);
        Blit(board, water, 94, sy);
        var big = new Px(board.W * 2, board.H * 2);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = board.P[x / 2, y / 2];
        big.Save(outPng);
    }
}


