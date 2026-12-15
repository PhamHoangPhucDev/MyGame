// GAME01 home buildings candidate: barn, workshop, house tiers (tent -> cottage -> big house) and
// directional building shadows for the 5 time keys. Needs OvNight.cs, OvWild.cs, OvHome*.cs etc.
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    // 96 x 88 red barn (pivot bottom centre): gambrel roof, white trim, X doors, hay loft
    public static Px Barn()
    {
        var px = new Px(96, 88);
        Color red = C(0xB4483A), redDk = C(0x84302A), redLt = C(0xCC604A), trim = C(0xF2ECE0), roof = C(0x5E4A44), roofDk = C(0x3E302C), roofLt = C(0x7A6660);
        px.R(10, 40, 76, 44, red); px.VL(10, 40, 83, redLt); px.VL(85, 40, 83, redDk);
        for (int x = 14; x < 86; x += 6) px.VL(x, 42, 82, redDk);                                     // board lines
        px.R(8, 84, 80, 3, C(0x8C8680)); px.HL(8, 87, 84, C(0xA8A29A));
        // gambrel roof
        for (int y = 0; y < 40; y++)
        {
            int half = y < 14 ? 14 + y * 2 : 42 + (y - 14) / 4;
            for (int x = 48 - half; x < 48 + half; x++) px.S(x, y + 2, x < 48 - half + 3 ? roofLt : (x > 48 + half - 4 ? roofDk : (y % 4 == 3 ? roofDk : roof)));
        }
        px.HL(4, 91, 41, roofDk);
        // gable front (white trim triangle area with loft door)
        for (int y = 0; y < 22; y++) { int half = 6 + y; px.HL(48 - half, 48 + half - 1, 20 + y, red); }
        for (int y = 0; y < 22; y++) { px.S(48 - 6 - y, 20 + y, trim); px.S(48 + 5 + y, 20 + y, trim); }
        px.R(41, 26, 14, 12, C(0x6A4030)); px.R(42, 27, 12, 10, C(0xD8B45A)); for (int i = 0; i < 4; i++) px.HL(42, 53, 28 + i * 2, C(0xC09A3E));   // hay in the loft
        px.HL(40, 55, 25, trim); px.HL(40, 55, 38, trim); px.VL(40, 25, 38, trim); px.VL(55, 25, 38, trim);
        // big X doors
        px.R(30, 56, 36, 28, red); px.HL(30, 65, 56, trim); px.VL(30, 56, 83, trim); px.VL(65, 56, 83, trim); px.VL(47, 56, 83, trim); px.VL(48, 56, 83, trim);
        for (int i = 0; i < 27; i++) { px.S(31 + i * 16 / 27, 57 + i, trim); px.S(46 - i * 16 / 27, 57 + i, trim); px.S(49 + i * 16 / 27, 57 + i, trim); px.S(64 - i * 16 / 27, 57 + i, trim); }
        // windows
        px.R(16, 52, 8, 8, trim); px.R(17, 53, 6, 6, C(0x7C96A6)); px.R(72, 52, 8, 8, trim); px.R(73, 53, 6, 6, C(0x7C96A6));
        // hay bale + pitchfork outside
        px.R(70, 76, 14, 8, C(0xD8B45A)); px.HL(70, 83, 76, C(0xEACB78)); px.VL(76, 76, 83, C(0x8C6A2A));
        px.Outline(DOut);
        return px;
    }

    // 96 x 80 workshop (pivot bottom centre): timber shed, open front with workbench, saw, log pile, chimney
    public static Px Workshop()
    {
        var px = new Px(96, 80);
        Color wall = C(0x9C6A44), wallDk = C(0x6E4630), wallLt = C(0xB88458), stone = DStone, roof = C(0x5E7A88), roofDk = C(0x3E5664), roofLt = C(0x7E9AA8);
        px.R(8, 64, 80, 14, stone); for (int x = 8; x < 88; x += 8) px.VL(x, 64, 77, DStoneDk); px.HL(8, 87, 64, DStoneLt);   // stone base
        px.R(10, 34, 76, 30, wall); for (int y = 37; y < 64; y += 4) px.HL(10, 85, y, wallDk); px.VL(10, 34, 63, wallLt);
        // open front bay (dark interior) with a workbench and a saw
        px.R(34, 42, 40, 22, C(0x3A2A26)); px.R(36, 54, 36, 4, DWood); px.HL(36, 71, 54, DWoodLt); px.R(38, 58, 2, 6, DWoodDk); px.R(68, 58, 2, 6, DWoodDk);
        for (int i = 0; i < 9; i++) px.S(42 + i, 52 - (i % 2), C(0xC9C9BC)); px.R(51, 50, 3, 3, DWood);           // saw on the bench
        px.R(58, 50, 6, 4, C(0xD8B47A));                                                                         // plank
        px.VL(34, 42, 63, wallDk); px.VL(73, 42, 63, wallDk); px.HL(34, 73, 42, wallDk);
        // window left
        px.R(16, 42, 12, 10, C(0x7C96A6)); px.R(17, 43, 4, 3, C(0xAEC4CE)); px.VL(22, 42, 51, wallDk); px.HL(16, 27, 47, wallDk);
        // slate roof (shed style, higher at the back)
        for (int y = 0; y < 30; y++) { int l = 4 + (29 - y) / 6, r = 92 - (29 - y) / 6; for (int x = l; x < r; x++) px.S(x, y + 6, x < l + 2 ? roofLt : (x > r - 3 ? roofDk : (y % 5 == 4 ? roofDk : ((x / 6 + y / 5) % 2 == 0 ? roof : C(0x56707E))))); }
        px.HL(2, 93, 35, roofDk);
        px.R(70, 0, 8, 14, stone); px.HL(69, 78, 0, DStoneDk); px.HL(70, 77, 1, DStoneLt);                      // chimney
        // log pile + axe stump on the right
        for (int i = 0; i < 3; i++) for (int k = 0; k < 3 - i; k++) { int cx = 80 + k * 5 + i * 2, cy = 74 - i * 4; px.R(cx, cy, 5, 4, C(0xC09A6A)); px.S(cx + 2, cy + 1, C(0x8A6A44)); }
        px.Outline(DOut);
        return px;
    }

    // generic directional shadow for a building sprite (pivot bottom centre). Canvas (w*2) x (h/2+24), foot at (w, h/2+8).
    public static Px BuildingShadow(Px b, int t)
    {
        int W = b.W * 2, H = b.H / 2 + 24, FX = W / 2, FY = b.H / 2 + 8;
        var px = new Px(W, H);
        var col = Color.FromArgb(Math.Min(255, ShA[t] + 30), 22, 52, 44);
        double hc = b.H * 0.85;
        if (t == 4)
        {
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { double dx = (x + 0.5 - FX) / (b.W * 0.48), dy = (y + 0.5 - FY) / 5.0; if (dx * dx + dy * dy <= 1) px.S(x, y, col); }
            return px;
        }
        double ox = ShDx[t] * hc, oy = ShDy[t] * hc;
        for (int y = 0; y < b.H; y++) for (int x = 0; x < b.W; x++)
        {
            if (!b.On(x, y)) continue;
            double up = (b.H - 1 - y) / (double)b.H;                // 0 at the foot .. 1 at the top
            int sx = (int)Math.Round(FX + (x - b.W / 2) + ox * up), sy = (int)Math.Round(FY + oy * up - (b.H - 1 - y) * 0.12);
            px.S(sx, sy, col); px.S(sx, sy + 1, col);
        }
        return px;
    }

    // candidate board: house tiers row, barn + workshop + coop row, shadow strip for the big house (5 keys)
    public static void PreviewBuildings(string outPng)
    {
        var o = new Px(400, 300);
        var gr = GrassRef(8);
        for (int y = 0; y < o.H; y++) for (int x = 0; x < o.W; x++) o.S(x, y, gr.G(x % 64, y % 64));
        Action<Px, int, int, int> put = (b, fx, fy, t) =>
        {
            var s = BuildingShadow(b, t);
            Blit(o, s, fx - s.W / 2, fy - (b.H / 2 + 8));
            Feet(o, b, fx, fy);
        };
        // row 1: tiers (noon-ish afternoon light so the shadow reads)
        put(Tent(), 50, 90, 2); put(Cottage(), 150, 96, 2); put(BigHouse(), 300, 112, 2);
        // row 2: barn, workshop, coop
        put(Barn(), 70, 214, 2); put(Workshop(), 190, 210, 2); put(Coop(), 300, 196, 2);
        // row 3: big-house shadow at the 5 keys (shadow only, small)
        for (int t = 0; t < 5; t++)
        {
            var s = BuildingShadow(Coop(), t);
            int fx = 40 + t * 80, fy = 280;
            Blit(o, s, fx - s.W / 2, fy - (Coop().H / 2 + 8));
            Feet(o, Coop(), fx, fy);
        }
        var big = new Px(o.W * 2, o.H * 2);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = o.P[x / 2, y / 2];
        big.Save(outPng);
    }
}

