// GAME01 player-made pond autotiles (4-corner / marching squares, 16 tiles), saplings, and 10 extra decor props.
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    // corner mask bits: 1 = top-left, 2 = top-right, 4 = bottom-right, 8 = bottom-left (water at that corner)
    // Tiles are transparent outside the water so they sit on any ground. 16x16.
    public static Px WaterTile(int mask, int seed)
    {
        var px = new Px(16, 16);
        double tl = (mask & 1) != 0 ? 1 : 0, tr = (mask & 2) != 0 ? 1 : 0, br = (mask & 4) != 0 ? 1 : 0, bl = (mask & 8) != 0 ? 1 : 0;
        var deep = C(0x4C86A0); var water = DWater; var lite = DWaterLt; var lip = C(0x7E766C); var lipDk = C(0x5E5852);
        Func<double, double, double> field = (x, y) =>
        {
            double u = x / 16.0, v = y / 16.0;
            double top = tl + (tr - tl) * u, bot = bl + (br - bl) * u;
            double f = top + (bot - top) * v;
            // round the inner/outer corners
            return f;
        };
        for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++)
        {
            double f = field(x + 0.5, y + 0.5) + 0.05 * Math.Sin((x + y + seed) * 1.3);
            if (f < 0.42) continue;
            Color c;
            if (f < 0.50) c = lip;                               // stone/earth lip
            else if (f < 0.56) c = lipDk;                        // inner shadow line
            else if (f < 0.8) c = water;
            else c = deep;
            px.S(x, y, c);
        }
        // glints on open water
        if (mask == 15) { px.HL(4 + seed % 5, 7 + seed % 5, 5 + seed % 3, lite); px.HL(9 - seed % 4, 11 - seed % 4, 11, lite); }
        return px;
    }

    // sapling stages for a tree kind (0 leaf, 1 teal): 0 sprout 16x16, 1 sapling 24x32, 2 young 48x48 (stage 3 = full OV_Tree_*)
    public static Px Sapling(int kind, int stage)
    {
        var ramp = kind == 0 ? RLeafA : RLeafB;
        if (stage == 0)
        {
            var p = new Px(16, 16);
            p.R(5, 12, 6, 2, RDirtDk); p.VL(8, 6, 12, RBarkDk); p.S(7, 7, ramp[1]); p.S(6, 6, ramp[1]); p.S(9, 8, ramp[2]); p.S(10, 7, ramp[2]); p.S(8, 5, ramp[0]);
            p.Outline(DOut); return p;
        }
        if (stage == 1)
        {
            var p = new Px(24, 32);
            p.R(11, 16, 2, 15, RBark); p.VL(11, 16, 30, RBarkLt); p.R(8, 29, 8, 2, RDirtDk);
            int[,] cl = { { 12, 10, 6 }, { 8, 13, 4 }, { 16, 13, 4 } };
            var c = ClumpCanopy(24, 20, cl, ramp, 70 + kind);
            for (int y = 0; y < 20; y++) for (int x = 0; x < 24; x++) if (c.On(x, y)) p.S(x, y, c.G(x, y));
            p.Outline(DOut); return p;
        }
        var q = new Px(48, 48);
        q.R(21, 26, 5, 21, RBark); q.VL(21, 26, 46, RBarkLt); q.VL(25, 26, 46, RBarkDk);
        int[,] cl2 = { { 24, 16, 13 }, { 24, 8, 8 }, { 13, 18, 8 }, { 35, 18, 8 }, { 18, 25, 8 }, { 30, 25, 8 } };
        var c2 = ClumpCanopy(48, 34, cl2, ramp, 80 + kind);
        for (int y = 0; y < 34; y++) for (int x = 0; x < 48; x++) if (c2.On(x, y)) q.S(x, y, c2.G(x, y));
        q.Outline(DOut);
        return q;
    }

    // ---------- 10 decor props ----------
    public static Px DecorProp(int k)
    {
        Px px;
        switch (k)
        {
            case 0: // stepping slab (flat, 16x16)
                px = new Px(16, 16);
                for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) { double dx = (x + 0.5 - 8) / 7, dy = (y + 0.5 - 8) / 6; if (dx * dx + dy * dy < 1) px.S(x, y, dy < -0.5 ? StoneTop : (dy > 0.55 ? StoneLow : StoneMid)); }
                return px;
            case 1: // garden gate (32x24)
                px = new Px(32, 24);
                px.R(1, 2, 4, 21, DWood); px.R(27, 2, 4, 21, DWood); px.VL(1, 2, 22, DWoodLt); px.VL(27, 2, 22, DWoodLt);
                for (int x = 7; x < 26; x += 4) { px.R(x, 8, 3, 14, C(0xF2ECE0)); px.S(x + 1, 7, C(0xF2ECE0)); }
                px.HL(5, 26, 11, C(0xD2CCC0)); px.HL(5, 26, 18, C(0xD2CCC0)); px.S(15, 14, C(0xE8C850));
                for (int i = 0; i < 26; i++) { int x = 3 + i; int y = 2 - (int)Math.Round(2 * Math.Sin(i / 25.0 * Math.PI)); px.S(x, y + 1, RLeafA[2]); if (i % 5 == 0) px.S(x, y, FlPink); }
                break;
            case 2: // swing (32x40)
                px = new Px(32, 40);
                px.R(2, 4, 3, 35, DWood); px.R(27, 4, 3, 35, DWood); px.R(1, 2, 30, 3, DWood); px.HL(1, 30, 2, DWoodLt);
                px.VL(10, 5, 28, C(0x8A7A6A)); px.VL(21, 5, 28, C(0x8A7A6A)); px.R(8, 28, 16, 3, DWoodLt); px.HL(8, 23, 30, DWoodDk);
                break;
            case 3: // hanging lantern post (16x36)
                px = new Px(16, 36);
                px.R(3, 4, 2, 31, DWoodDk); px.HL(3, 12, 4, DWoodDk); px.VL(11, 5, 8, C(0x6A5A50));
                px.R(9, 9, 5, 6, C(0xC8403C)); px.R(10, 10, 3, 4, C(0xF4D47A)); px.HL(9, 13, 9, C(0x84302A)); px.HL(9, 13, 15, C(0x84302A));
                break;
            case 4: // white picket fence (32x20)
                px = new Px(32, 20);
                px.HL(0, 31, 8, C(0xD2CCC0)); px.HL(0, 31, 14, C(0xD2CCC0));
                for (int x = 1; x < 32; x += 5) { px.R(x, 4, 3, 15, C(0xF2ECE0)); px.S(x + 1, 3, C(0xF2ECE0)); px.VL(x + 2, 5, 18, C(0xC8C2B6)); }
                break;
            case 5: // potted plant (16x20)
                px = new Px(16, 20);
                px.R(4, 12, 8, 7, C(0xB86A44)); px.HL(3, 12, 12, C(0xD08458)); px.HL(4, 11, 18, C(0x8A4A30));
                int[,] cl = { { 8, 7, 5 }, { 5, 9, 3 }, { 11, 9, 3 } };
                var cp = ClumpCanopy(16, 13, cl, RLeafA, 91);
                for (int y = 0; y < 13; y++) for (int x = 0; x < 16; x++) if (cp.On(x, y)) px.S(x, y, cp.G(x, y));
                px.S(7, 4, FlYellow); px.S(10, 6, FlYellow);
                break;
            case 6: // stone bridge (48x24, flat-ish, spans a 2-tile stream)
                px = new Px(48, 24);
                for (int x = 0; x < 48; x++) { int arch = (int)Math.Round(4 * Math.Sin(x / 47.0 * Math.PI)); px.R(x, 6 - arch, 1, 12, x % 8 == 0 ? StoneLow : StoneMid); px.S(x, 6 - arch, StoneTop); px.S(x, 17 - arch, StoneLow); }
                for (int x = 0; x < 48; x += 6) { int arch = (int)Math.Round(4 * Math.Sin(x / 47.0 * Math.PI)); px.R(x, 3 - arch, 3, 3, StoneTop); }
                break;
            case 7: // small statue on a plinth (16x28)
                px = new Px(16, 28);
                px.R(3, 20, 10, 7, StoneMid); px.HL(3, 12, 20, StoneTop); px.HL(3, 12, 26, StoneLow);
                px.R(6, 9, 4, 11, C(0xB8B2AA)); px.R(5, 5, 6, 5, C(0xC8C2BA)); px.S(6, 6, StoneLow); px.S(9, 6, StoneLow); px.R(4, 11, 2, 5, C(0xB8B2AA)); px.R(10, 11, 2, 5, C(0xB8B2AA));
                px.S(7, 3, C(0xC8C2BA)); px.S(8, 3, C(0xC8C2BA)); px.S(5, 21, CbMoss); px.S(11, 24, CbMoss);
                break;
            case 8: // flower shelf (32x24)
                px = new Px(32, 24);
                px.R(2, 8, 2, 15, DWoodDk); px.R(28, 8, 2, 15, DWoodDk); px.R(1, 12, 30, 2, DWood); px.R(1, 19, 30, 2, DWood); px.HL(1, 30, 12, DWoodLt); px.HL(1, 30, 19, DWoodLt);
                Color[] fc = { FlPink, FlYellow, FlPurple, FlWhite };
                for (int i = 0; i < 4; i++) { int x = 4 + i * 7; px.R(x, 9, 4, 3, C(0xB86A44)); px.S(x + 1, 7, RLeafA[2]); px.S(x + 2, 6, fc[i]); px.S(x + 1, 6, fc[i]); px.S(x + 2, 7, RLeafA[1]); }
                for (int i = 0; i < 3; i++) { int x = 7 + i * 8; px.R(x, 16, 4, 3, C(0xB86A44)); px.S(x + 1, 14, RLeafA[2]); px.S(x + 2, 13, fc[(i + 1) % 4]); }
                break;
            default: // flower carpet patch (32x16, flat)
                px = new Px(32, 16);
                for (int y = 0; y < 16; y++) for (int x = 0; x < 32; x++)
                {
                    double dx = (x + 0.5 - 16) / 15, dy = (y + 0.5 - 8) / 7; if (dx * dx + dy * dy > 1) continue;
                    int h = Hash(x, y, 7) % 9;
                    px.S(x, y, h == 0 ? FlPink : (h == 1 ? FlYellow : (h == 2 ? FlPurple : (h == 3 ? FlWhite : (h < 6 ? RLeafA[1] : RLeafA[2])))));
                }
                return px;
        }
        px.Outline(DOut);
        return px;
    }

    public static readonly string[] DecorNames = { "Slab", "GardenGate", "Swing", "HangLantern", "WhiteFence", "PottedPlant", "StoneBridge", "Statue", "FlowerShelf", "FlowerCarpet" };

    // candidate board: a painted pond from a mask grid + all 16 tiles, sapling rows, decor row (x2)
    public static void PreviewPond(string outPng)
    {
        var o = new Px(400, 232);
        var gr = GrassRef(8);
        for (int y = 0; y < o.H; y++) for (int x = 0; x < o.W; x++) o.S(x, y, gr.G(x % 64, y % 64));
        // painted pond: vertex grid (water at grid points), irregular shape, tiles from the 4 corners
        string[] vg = {
            "000000000",
            "001110000",
            "011111100",
            "011111110",
            "001111110",
            "000111100",
            "000000000" };
        int ox = 8, oy = 8;
        for (int ty = 0; ty < vg.Length - 1; ty++) for (int tx = 0; tx < vg[0].Length - 1; tx++)
        {
            int m = (vg[ty][tx] == '1' ? 1 : 0) | (vg[ty][tx + 1] == '1' ? 2 : 0) | (vg[ty + 1][tx + 1] == '1' ? 4 : 0) | (vg[ty + 1][tx] == '1' ? 8 : 0);
            if (m == 0) continue;
            Blit(o, WaterTile(m, tx * 3 + ty), ox + tx * 16, oy + ty * 16);
        }
        // lily pads + reeds on the painted pond
        var pond = PondBig();
        for (int i = 0; i < 2; i++) { int cx = ox + 50 + i * 40, cy = oy + 44 + i * 10; for (int y = -2; y <= 2; y++) for (int x = -3; x <= 3; x++) if (x * x / 9.0 + y * y / 4.0 <= 1 && !(x == 1 && y < 0)) o.S(cx + x, cy + y, x < 0 ? RLeafA[1] : RLeafA[2]); }
        // the 16 tiles, labelled by mask order
        for (int m = 0; m < 16; m++) { int x = 150 + (m % 8) * 20, y = 10 + (m / 8) * 20; for (int yy = -1; yy < 17; yy++) for (int xx = -1; xx < 17; xx++) if (xx < 0 || yy < 0 || xx > 15 || yy > 15) o.S(x + xx, y + yy, C(0x2A3A30)); Blit(o, WaterTile(m, m), x, y); }
        // saplings: two kinds x 3 stages + full tree
        for (int k = 0; k < 2; k++)
        {
            int by = k == 0 ? 120 : 120;
            int bx = 150 + k * 125;
            Feet(o, Sapling(k, 0), bx + 8, by); Feet(o, Sapling(k, 1), bx + 30, by); Feet(o, Sapling(k, 2), bx + 64, by);
            Feet(o, TreeRef(k, 7), bx + 108 > 396 ? bx + 104 : bx + 108, by + 2);
        }
        // decor row
        int[] dxs = { 14, 44, 80, 108, 140, 172, 210, 252, 286, 332 };
        for (int k = 0; k < 10; k++) Feet(o, DecorProp(k), dxs[k] + 6, 220);
        var big = new Px(o.W * 2, o.H * 2);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = o.P[x / 2, y / 2];
        big.Save(outPng);
    }
}
