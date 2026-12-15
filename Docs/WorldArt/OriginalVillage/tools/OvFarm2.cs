// GAME01 farm/livestock production sheets (down/up/side) + emotes + UI sprites. Needs OvFarm.cs etc.
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    // dir 0 down (front), 1 up (back). f 0-3 walk, 4-5 extra (chicken peck, duck swim, dog sit)
    public static Px ChickenFB(int kind, int dir, int f)
    {
        var px = new Px(16, 16);
        Color b = kind == 0 ? C(0xF2F0E8) : C(0xC8843A), sh = kind == 0 ? C(0xD2CEC2) : C(0x9C6428);
        int bob = (f == 1 || f == 3) ? 1 : 0, by = 7 + bob;
        bool peck = f >= 4;
        px.R(4, by, 8, 5, b); px.HL(5, 10, by + 4, sh); px.S(4, by + 1, sh); px.S(11, by + 1, sh);
        if (dir == 1) { px.R(6, by - 2, 4, 3, b); px.HL(6, 9, by - 2, sh); }                         // tail feathers up
        if (!(dir == 1 && peck))
        {
            int hy = peck ? by + 1 + (f == 5 ? 1 : 0) : by - 4;
            px.R(6, hy, 4, 4, b); px.S(7, hy - 1, C(0xC8403C)); px.S(8, hy - 1, C(0xC8403C));
            if (dir == 0) { px.S(6, hy + 1, DOut); px.S(9, hy + 1, DOut); px.S(7, hy + 2, C(0xE8A030)); px.S(8, hy + 2, C(0xE8A030)); px.S(7, hy + 3, C(0xC8403C)); }
        }
        Color leg = C(0xE8A030); int a = f % 2;
        px.VL(6, by + 5, 14 - a, leg); px.VL(9, by + 5, 13 + a, leg);
        px.Outline(DOut);
        return px;
    }

    public static Px DuckFB(int kind, int dir, int f)
    {
        var px = new Px(16, 16);
        Color body = kind == 0 ? C(0xF2F0E8) : C(0x9C8466), head = kind == 0 ? C(0xF2F0E8) : C(0x3E8A5A), wing = kind == 0 ? C(0xD8D4C8) : C(0x7A644A);
        bool swim = f >= 4;
        int bob = swim ? (f == 5 ? 1 : 0) : ((f == 1 || f == 3) ? 1 : 0), by = (swim ? 9 : 7) + bob;
        int sway = !swim && f == 1 ? -1 : (!swim && f == 3 ? 1 : 0);
        px.R(3 + sway, by, 10, 4, body); px.R(3 + sway, by + 1, 2, 2, wing); px.R(11 + sway, by + 1, 2, 2, wing);
        if (dir == 1) { px.S(7 + sway, by - 1, body); px.S(8 + sway, by - 1, body); }                 // tail tip
        px.R(6, by - 4, 4, 4, head);
        if (kind == 1) px.HL(6, 9, by, C(0xF2F0E8));
        if (dir == 0) { px.S(6, by - 3, DOut); px.S(9, by - 3, DOut); px.R(6, by - 1, 4, 2, C(0xE8A030)); }
        if (!swim) { int a = f % 2; px.R(5, by + 4, 2, 2 - a, C(0xE8A030)); px.R(9, by + 4, 2, 1 + a, C(0xE8A030)); }
        px.Outline(DOut);
        if (swim)
        {
            for (int x = 0; x < 16; x++) for (int y = by + 3; y < 16; y++) px.S(x, y, Color.FromArgb(0, 0, 0, 0));
            int r = f == 5 ? 7 : 6;
            for (int x = 8 - r; x <= 8 + r; x++) { px.S(x, by + 3, DWaterLt); if (Math.Abs(x - 8) > r - 2) px.S(x, by + 2, DWaterLt); }
        }
        return px;
    }

    public static Px DogFB(int dir, int f)
    {
        var px = new Px(24, 20);
        Color fur = C(0xD8904A), furDk = C(0xB06A30), cream = C(0xF2E6CC), nose = C(0x2A2228);
        bool sit = f >= 4;
        int bob = !sit && (f == 1 || f == 3) ? 1 : 0;
        int by = (sit ? 9 : 8) + bob;
        // body
        px.R(7, by, 10, sit ? 8 : 7, fur); px.HL(7, 16, by + (sit ? 7 : 6), furDk);
        if (dir == 0) px.R(9, by + 1, 6, sit ? 6 : 4, cream);
        // legs
        int a = f % 2;
        if (!sit) { px.VL(8, by + 7, 18 - a, fur); px.VL(15, by + 7, 17 + a, fur); px.VL(10, by + 7, 17 + a, furDk); px.VL(13, by + 7, 18 - a, furDk); }
        else { px.HL(8, 10, by + 8, fur); px.HL(14, 16, by + 8, fur); }
        // head
        int hy = by - 7;
        px.R(8, hy, 8, 7, fur); px.S(8, hy - 2, fur); px.S(9, hy - 1, fur); px.S(15, hy - 2, fur); px.S(14, hy - 1, fur);   // ears
        if (dir == 0) { px.R(10, hy + 3, 4, 3, cream); px.S(11, hy + 3, nose); px.S(12, hy + 3, nose); px.S(9, hy + 2, nose); px.S(14, hy + 2, nose); px.S(11, hy + 5, C(0xC8403C)); }
        else
        {
            // curled tail on the back, wags on the extra frames
            int w = sit && f == 5 ? 1 : 0;
            px.R(10 + w, by - 1, 4, 3, fur); px.S(11 + w, by - 1, cream); px.S(12 + w, by, cream);
        }
        px.Outline(DOut);
        return px;
    }

    // emotes 8x8: 0 heart, 1 note, 2 zz, 3 "!"
    public static Px Emote(int k)
    {
        var px = new Px(8, 8);
        switch (k)
        {
            case 0: px.R(1, 2, 2, 2, C(0xE04848)); px.R(5, 2, 2, 2, C(0xE04848)); px.R(1, 3, 6, 2, C(0xE04848)); px.R(2, 5, 4, 1, C(0xE04848)); px.R(3, 6, 2, 1, C(0xE04848)); px.S(2, 2, C(0xF08A8A)); break;
            case 1: px.VL(5, 1, 5, C(0xF2D84A)); px.R(3, 5, 3, 2, C(0xF2D84A)); px.S(6, 1, C(0xF2D84A)); px.S(7, 2, C(0xF2D84A)); break;
            case 2: px.HL(1, 3, 2, C(0x8EC8F0)); px.S(2, 3, C(0x8EC8F0)); px.HL(1, 3, 4, C(0x8EC8F0)); px.HL(4, 6, 4, C(0x8EC8F0)); px.S(5, 5, C(0x8EC8F0)); px.HL(4, 6, 6, C(0x8EC8F0)); break;
            default: px.R(3, 1, 2, 4, C(0xF2D84A)); px.R(3, 6, 2, 1, C(0xF2D84A)); break;
        }
        px.Outline(C(0x141018));
        return px;
    }

    // UI sprites: 0 tile cursor (dashed gold), 1 ghost ok (green), 2 ghost bad (red); 16x16
    public static Px UiTile(int k)
    {
        var px = new Px(16, 16);
        Color c = k == 0 ? C(0xF2D84A) : (k == 1 ? C(0x7ED67E) : C(0xE04848));
        if (k > 0) { var fill = Color.FromArgb(70, c.R, c.G, c.B); px.R(1, 1, 14, 14, fill); }
        for (int i = 0; i < 16; i++)
        {
            bool on = k > 0 || (i / 2) % 2 == 0;
            if (!on) continue;
            px.S(i, 0, c); px.S(i, 15, c); px.S(0, i, c); px.S(15, i, c);
        }
        return px;
    }

    static void Sheet(string path, int cols, int rows, int cw, int ch, Func<int, int, Px> cell)
    {
        var o = new Px(cols * cw, rows * ch);
        for (int r = 0; r < rows; r++) for (int c = 0; c < cols; c++)
        {
            var p = cell(r, c); if (p == null) continue;
            Blit(o, p, c * cw + (cw - p.W) / 2, r * ch + (ch - p.H));
        }
        o.Save(path);
    }

    // rows: 0 down, 1 up, 2 side (faces right). cols: 0-3 walk, 4-5 extra.
    public static void RunFarm(string dir, string backdropPng, string ttf)
    {
        Directory.CreateDirectory(dir);
        for (int k = 0; k < 2; k++)
        {
            int kk = k;
            Sheet(Path.Combine(dir, "FM_Chicken_" + (k == 0 ? "White" : "Brown") + ".png"), 6, 3, 16, 16, (r, c) => r < 2 ? ChickenFB(kk, r, c) : ChickenFrame(kk, c));
            Sheet(Path.Combine(dir, "FM_Duck_" + (k == 0 ? "White" : "Mallard") + ".png"), 6, 3, 16, 16, (r, c) => r < 2 ? DuckFB(kk, r, c) : DuckFrame(kk, c));
        }
        Sheet(Path.Combine(dir, "FM_Dog.png"), 6, 3, 24, 20, (r, c) => r < 2 ? DogFB(r, c) : DogFrame(c));
        // crops: rows carrot, cabbage, tomato, pumpkin, corn; cols stage 0..3 (transparent overlays)
        Sheet(Path.Combine(dir, "FM_Crops.png"), 4, 5, 16, 16, (r, c) => Crop(r, c));
        Sheet(Path.Combine(dir, "FM_Soil.png"), 2, 1, 16, 16, (r, c) => Soil(c == 1));
        string[] ic = { "carrot", "cabbage", "tomato", "pumpkin", "corn", "egg", "duck_egg", "feather" };
        Sheet(Path.Combine(dir, "FM_Items.png"), 8, 1, 16, 16, (r, c) => Icon(ic[c]));
        Sheet(Path.Combine(dir, "FM_Emotes.png"), 4, 1, 8, 8, (r, c) => Emote(c));
        Sheet(Path.Combine(dir, "FM_UiTiles.png"), 3, 1, 16, 16, (r, c) => UiTile(c));
    }

    // review board of every production sheet, x4
    public static void FarmBoard(string dir, string outPng)
    {
        string[] files = { "FM_Chicken_White", "FM_Chicken_Brown", "FM_Duck_White", "FM_Duck_Mallard", "FM_Dog", "FM_Crops", "FM_Soil", "FM_Items", "FM_Emotes", "FM_UiTiles" };
        var o = new Px(260, 200);
        for (int y = 0; y < o.H; y++) for (int x = 0; x < o.W; x++) o.S(x, y, C(0x6A9E78));
        int[,] at = { { 4, 4 }, { 104, 4 }, { 4, 56 }, { 104, 56 }, { 4, 108 }, { 160, 108 }, { 228, 108 }, { 4, 178 }, { 228, 130 }, { 150, 178 } };
        for (int i = 0; i < files.Length; i++)
            using (var b = new Bitmap(Path.Combine(dir, files[i] + ".png")))
            {
                var p = new Px(b.Width, b.Height);
                for (int y = 0; y < b.Height; y++) for (int x = 0; x < b.Width; x++) p.P[x, y] = b.GetPixel(x, y);
                Blit(o, p, at[i, 0], at[i, 1]);
            }
        var big = new Px(o.W * 4, o.H * 4);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = o.P[x / 4, y / 4];
        big.Save(outPng);
    }
}

