// GAME01 tall-grass v3: masses built from layered blades (back rows first, front rows overlap), wind as a rolling
// wave that bends blade tips, a blade "skirt" over the legs that matches the field, and soft two-layer mist.
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    static readonly Color[] BladeDark = { C(0x467A5C), C(0x4E8464) };
    static readonly Color[] BladeMid = { C(0x5C9672), C(0x64A07A) };
    static readonly Color[] BladeLite = { C(0x78B48A), C(0x80BC90) };
    static readonly Color BladeTip = C(0x9ACCA2), BladeTipWind = C(0xB2DCB4), FieldUnder = C(0x4C8064);

    // wind bend (px) for a blade whose root is at x on frame f (0..7, 8-frame loop). Rolling wave to the right.
    static double Bend(int x, int f) { return 2.2 * Math.Sin(x * 0.07 - f * Math.PI / 4) + 0.6; }

    // one blade: root (rx, ry), height h, shade s, frame f
    static void Blade(Px dst, int rx, int ry, int h, int s, int f, Func<int, int, bool> clip)
    {
        double bend = Bend(rx, f);
        bool windy = bend > 2.0;
        for (int k = 0; k < h; k++)
        {
            double t = k / (double)(h - 1);
            int x = rx + (int)Math.Round(bend * t * t);
            int y = ry - k;
            if (clip != null && !clip(x, y)) continue;
            Color c = k == h - 1 ? (windy ? BladeTipWind : BladeTip) : (t > 0.65 ? BladeLite[s] : (t > 0.3 ? BladeMid[s] : BladeDark[s]));
            dst.S(x, y, c);
            if (k < h / 2) dst.S(x + 1, y, t > 0.3 ? BladeMid[s] : BladeDark[s]);    // 2 px thick at the base
        }
    }

    // paint a field: mass(x,y) says where roots may grow. Rows every 3 px (back to front), blades every 2-3 px.
    public static void PaintMeadow3(Px o, Func<int, int, bool> mass, int f)
    {
        // dark under-colour so gaps between blades read as depth
        for (int y = 0; y < o.H; y++) for (int x = 0; x < o.W; x++) if (mass(x, y)) o.S(x, y, FieldUnder);
        for (int ry = 0; ry < o.H + 8; ry += 3)
            for (int rx = (ry / 3) % 2; rx < o.W; rx += 2 + Hash(rx, ry, 5) % 2)
            {
                if (!mass(rx, ry)) continue;
                int h = 7 + Hash(rx, ry, 11) % 5;                                   // 7..11 px blades
                Blade(o, rx, ry, h, Hash(rx, ry, 13) % 2, f, null);
            }
        // shadow lip under the bottom edge
        for (int y = 1; y < o.H; y++) for (int x = 0; x < o.W; x++)
            if (!mass(x, y) && mass(x, y - 1)) { var c = o.G(x, y); o.S(x, y, Color.FromArgb(255, c.R * 3 / 4, c.G * 3 / 4, c.B * 3 / 4)); }
    }

    // blades drawn over a character's legs, same look as the field (feet at fx, fy). 2 rows in front of the feet.
    public static void SkirtOver(Px o, int fx, int fy, int f)
    {
        for (int row = 0; row < 2; row++)
        {
            int ry = fy + 1 + row * 2;
            for (int rx = fx - 9 + row; rx <= fx + 9; rx += 2)
            {
                double edge = Math.Abs(rx - fx) / 9.0;
                int h = (int)Math.Round((7 + Hash(rx, ry, 11) % 3) * (1 - edge * 0.35));
                Blade(o, rx, ry, h, Hash(rx, ry, 13) % 2, f, null);
            }
        }
    }

    // soft mist band: 4 stepped alphas, long and thin, very light blue-grey
    public static Px MistBand(int w, int h, int seed)
    {
        var px = new Px(w, h);
        var c = C(0xDCE6EA);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            double dx = (x + 0.5 - w / 2.0) / (w / 2.0);
            double wave = 0.18 * Math.Sin(x * 0.05 + seed);
            double dy = (y + 0.5 - h / 2.0) / (h / 2.0) + wave;
            double r = dx * dx * 0.9 + dy * dy;
            if (r > 1) continue;
            int a = r < 0.15 ? 58 : (r < 0.4 ? 42 : (r < 0.7 ? 28 : 14));
            if (a == 14 && (x + y) % 2 == 1) continue;
            px.S(x, y, Color.FromArgb(a, c.R, c.G, c.B));
        }
        return px;
    }

    public static void PreviewMeadow3(string heroPng, string outPng)
    {
        const int W = 240, H = 150;
        Px hero = LoadPx(heroPng);
        var board = new Px(W * 2 + 12, H * 2 + 12);
        for (int y = 0; y < board.H; y++) for (int x = 0; x < board.W; x++) board.S(x, y, C(0x22252C));
        var gr = GrassRef(8); var dt = DirtRef(4);
        var bandsA = new[] { MistBand(180, 22, 1), MistBand(140, 18, 4) };
        var bandsB = new[] { MistBand(160, 20, 7), MistBand(200, 26, 2) };
        int heroX = 150, heroY = 100;
        Func<int, int, bool> mass = (x, y) =>
        {
            if (x < 92) return false;
            double ex = (x - heroX) / 30.0, ey = (y - heroY) / 18.0;
            if (ex * ex + ey * ey < 1 + 0.15 * Math.Sin(x * 0.4 + y * 0.3)) return true;
            double edge = (x - 92) / 30.0;
            double n = PNoise2(x, y, 1024, 1024, 24, 24, 5) * 0.65 + PNoise2(x, y, 1024, 1024, 64, 64, 7) * 0.35;
            return n > 0.45 + Math.Max(0, 1 - edge) * 0.2;
        };
        int[] frames = { 0, 2, 4, 6 };                                            // 4 of the 8 wind frames
        for (int p = 0; p < 4; p++)
        {
            int f = frames[p];
            var o = new Px(W, H);
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) o.S(x, y, (x > 24 && x < 48 && y > 56) ? dt.G(x % 64, y % 32) : gr.G(x % 64, y % 64));
            // field rows behind the hero, hero, then rows in front (rows with roots below the feet)
            Px back = new Px(W, H); for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) back.P[x, y] = o.P[x, y];
            PaintMeadow3(o, (x, y) => mass(x, y), f);
            Feet(o, hero, heroX, heroY);
            SkirtOver(o, heroX, heroY, f);
            Feet(o, hero, 36, 112);
            // mist: faint cool tint deeper in, then two layers of bands drifting opposite ways
            for (int y = 0; y < H; y++) for (int x = 120; x < W; x++)
            {
                double k = Math.Min(1.0, (x - 120) / 70.0) * 0.10;
                var c = o.G(x, y);
                o.S(x, y, Color.FromArgb(255, (int)(c.R + (0xD4 - c.R) * k), (int)(c.G + (0xE0 - c.G) * k), (int)(c.B + (0xE8 - c.B) * k)));
            }
            Blit(o, bandsA[0], 100 + p * 4, 22); Blit(o, bandsA[1], 150 + p * 4, 96);
            Blit(o, bandsB[0], 160 - p * 3, 58); Blit(o, bandsB[1], 110 - p * 3, 124);
            Blit(board, o, 4 + (p % 2) * (W + 4), 4 + (p / 2) * (H + 4));
        }
        var big = new Px(board.W * 2, board.H * 2);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = board.P[x / 2, y / 2];
        big.Save(outPng);
    }
}
