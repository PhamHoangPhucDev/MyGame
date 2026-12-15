// GAME01 Original Village: buildings + props for the full village (after owner approval 2026-10-27).
// All designs are GAME01 originals in the locked style (see VILLAGE_REFERENCE_LOCK.md).
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    public class Spec
    {
        public string Name;
        public int W = 112;            // sprite width
        public int WallH = 36;         // wall height under the eave
        public Color[] RoofPal;        // base, lite, dark, deep
        public int Wall;               // 0 plaster + timber, 1 stone, 2 planks
        public int Door;               // 0 single, 1 double, 2 barn
        public int DoorX;              // door centre x (px)
        public int[] Windows = new int[0];
        public int ChimneyX = -1;
        public int ForgeX = -1;        // open forge alcove centre x
        public int GableHalf = 30;
    }

    public static readonly Color[] RoofRed = { C(0xB4483A), C(0xCC604A), C(0x84302A), C(0x6A2422) };
    public static readonly Color[] RoofSlate = { C(0x4E5E86), C(0x6878A4), C(0x36426A), C(0x262E4C) };
    public static readonly Color[] RoofCharcoal = { C(0x5A5A62), C(0x76767E), C(0x3E3E46), C(0x2C2C32) };
    public static readonly Color[] RoofBrown = { C(0x8A5A3A), C(0xA6744E), C(0x64402A), C(0x4A2E1E) };
    static readonly Color Coal = C(0x2A2024), Ember = C(0xE8742C), EmberHi = C(0xFFC040);
    static readonly Color Paper = C(0xE6DCC0), PaperDark = C(0xBFB291), InkBlue = C(0x3A4A6A);

    public static Spec Apothecary() { return new Spec { Name = "Apothecary", RoofPal = RoofRed, Wall = 0, Door = 0, DoorX = 31, Windows = new[] { 78 }, ChimneyX = 90 }; }
    public static Spec Smithy() { return new Spec { Name = "Smithy", RoofPal = RoofCharcoal, Wall = 1, Door = 0, DoorX = 82, ForgeX = 34, ChimneyX = 22 }; }
    public static Spec GuildHall() { return new Spec { Name = "GuildHall", W = 144, WallH = 40, RoofPal = RoofSlate, Wall = 0, Door = 1, DoorX = 72, Windows = new[] { 30, 114 }, GableHalf = 38 }; }
    public static Spec Storehouse() { return new Spec { Name = "Storehouse", RoofPal = RoofBrown, Wall = 2, Door = 2, DoorX = 56, Windows = new[] { 92 }, GableHalf = 28 }; }

    public static Px Building(Spec s)
    {
        int W = s.W, wallTop = 58, wallBot = wallTop + s.WallH - 1, H = wallTop + s.WallH + 6;
        var px = new Px(W, H);
        Color roof = s.RoofPal[0], lite = s.RoofPal[1], dark = s.RoofPal[2], deep = s.RoofPal[3];
        int cx = W / 2;
        // shingles
        for (int y = 4; y <= 55; y++)
        {
            int row = (y - 4) / 5, inRow = (y - 4) % 5;
            for (int x = 1; x <= W - 2; x++)
            {
                int off = (row & 1) * 3, col = (x + off) % 6;
                Color c = roof;
                if (inRow == 0 && col >= 1 && col <= 3) c = lite;
                if (col == 0 && inRow < 4) c = dark;
                if (inRow == 4) c = (col == 0 || col == 1 || col == 5) ? deep : dark;
                if (inRow == 3 && (col == 1 || col == 5)) c = dark;
                if (Hash((x + off) / 6, row, W) % 7 == 0 && inRow == 1 && col >= 2 && col <= 4) c = lite;
                px.S(x, y, c);
            }
        }
        px.R(1, 1, W - 2, 3, deep); px.HL(1, W - 2, 4, dark);
        px.R(cx - 3, 1, 6, 10, deep); px.VL(cx - 3, 1, 10, dark); px.VL(cx + 2, 1, 10, Ink);
        if (s.ChimneyX >= 0)
        {
            int x0 = s.ChimneyX - 5;
            px.R(x0, 0, 10, 17, Stone); px.VL(x0, 0, 16, StoneLite); px.VL(x0 + 9, 0, 16, StoneDark);
            px.R(x0 - 1, 0, 12, 2, IronLite);
            for (int y = 4; y < 17; y += 4) px.HL(x0 + 1, x0 + 8, y, StoneDark);
            px.R(x0 - 1, 17, 12, 2, deep);
        }
        // gable
        int gh = s.GableHalf;
        for (int y = 10; y <= 54; y++)
        {
            int half = (int)Math.Round((y - 10) * gh / 44.0);
            int x0 = cx - half, x1 = cx - 1 + half;
            for (int x = x0; x <= x1; x++)
            {
                Color c = Plaster;
                if (s.Wall != 0) c = ((x - x0) % 5 == 0) ? WoodDark : ((x - x0) % 5 == 1 ? WoodLite : Wood);
                px.S(x, y, c);
            }
            for (int t = 0; t < 3; t++) { px.S(x0 - t, y, t == 0 ? TimberLite : Timber); px.S(x1 + t, y, t == 2 ? TimberDark : Timber); }
        }
        if (s.Wall == 0)
        {
            px.R(cx - 2, 20, 3, 35, Timber); px.VL(cx - 2, 20, 54, TimberLite);
            px.R(cx - gh + 10, 40, (gh - 10) * 2, 3, Timber); px.HL(cx - gh + 10, cx + gh - 11, 40, TimberLite);
        }
        for (int y = 23; y <= 33; y++) for (int x = cx - 6; x <= cx + 5; x++)
        {
            double dx = x - (cx - 0.5), dy = y - 28, d = Math.Sqrt(dx * dx + dy * dy);
            if (d <= 5.2) px.S(x, y, d > 4 ? Timber : (dx + dy < -1 ? GlassLite : Glass));
        }
        // eave
        px.R(0, 54, W, 4, Timber); px.HL(0, W - 1, 54, TimberLite); px.HL(0, W - 1, 57, TimberDark);
        // walls
        int wl = 6, wr = W - 7;
        if (s.Wall == 0)
        {
            px.R(wl, wallTop, wr - wl + 1, s.WallH, Plaster);
            px.R(wl, wallTop, wr - wl + 1, 3, PlasterShade); px.HL(wl, wr, wallTop + 3, PlasterShade);
            px.R(wl, wallTop, 4, s.WallH, Timber); px.VL(wl, wallTop, wallBot, TimberLite);
            px.R(wr - 3, wallTop, 4, s.WallH, Timber); px.VL(wr, wallTop, wallBot, TimberDark);
            px.R(wl, wallBot - 4, wr - wl + 1, 3, Timber); px.HL(wl, wr, wallBot - 4, TimberLite);
            // bay posts halfway between door and each window
            for (int i = 0; i < s.Windows.Length; i++)
            {
                int mid = (s.Windows[i] + s.DoorX) / 2;
                px.R(mid - 2, wallTop, 4, s.WallH, Timber); px.VL(mid - 2, wallTop, wallBot, TimberLite);
            }
        }
        else if (s.Wall == 1)
        {
            for (int y = wallTop; y <= wallBot; y++)
            {
                int row = (y - wallTop) / 6, inRow = (y - wallTop) % 6, off = (row & 1) * 6;
                for (int x = wl; x <= wr; x++)
                {
                    int col = (x - wl + off) % 12;
                    Color c = (Hash((x - wl + off) / 12, row, 3) % 3 == 0) ? StoneDark : Stone;
                    if (c == StoneDark) c = Mix(Stone, StoneDark);
                    if (inRow == 0) c = StoneLite;
                    if (inRow == 5 || col == 0) c = StoneDark;
                    px.S(x, y, c);
                }
            }
            px.R(wl, wallTop, wr - wl + 1, 2, PlasterDark);
        }
        else
        {
            for (int y = wallTop; y <= wallBot; y++) for (int x = wl; x <= wr; x++)
            {
                int col = (x - wl) % 6;
                Color c = col == 0 ? WoodDark : (col == 1 ? WoodLite : Wood);
                if (Hash(x / 6, y / 9, 4) % 11 == 0 && col == 3) c = WoodDark;
                px.S(x, y, c);
            }
            px.R(wl, wallTop, wr - wl + 1, 3, WoodDark);
            px.R(wl, wallTop, 4, s.WallH, Timber); px.R(wr - 3, wallTop, 4, s.WallH, Timber);
        }
        // plinth
        px.R(4, H - 8, W - 8, 8, Stone); px.HL(4, W - 5, H - 8, StoneLite); px.HL(4, W - 5, H - 1, StoneDark);
        for (int x = 4; x < W - 4; x += 7) { px.VL(x, H - 7, H - 5, StoneDark); px.VL(x + 3, H - 4, H - 2, StoneDark); }
        px.HL(4, W - 5, H - 5, StoneDark);
        // door: bottom sits on the step (H-3)
        int dw = s.Door == 0 ? 22 : (s.Door == 1 ? 30 : 36);
        int dh = s.Door == 0 ? 25 : (s.Door == 1 ? 28 : 30);
        int dx0 = s.DoorX - dw / 2, dy1 = H - 3, dy0 = dy1 - dh + 1;
        px.R(dx0 - 2, dy0 - 2, dw + 4, dh + 2, TimberDark);
        px.R(dx0, dy0, dw, dh, Door);
        for (int x = dx0 + 4; x < dx0 + dw; x += 5) px.VL(x, dy0 + 1, dy1, DoorLine);
        px.VL(dx0, dy0, dy1, DoorLite);
        px.S(dx0, dy0, TimberDark); px.S(dx0 + dw - 1, dy0, TimberDark);
        if (s.Door == 0)
        {
            px.HL(dx0, dx0 + dw - 1, dy0 + 8, DoorLine); px.HL(dx0, dx0 + dw - 1, dy0 + 18, DoorLine);
            px.R(dx0 + dw - 5, dy0 + 13, 2, 2, Metal);
        }
        else if (s.Door == 1)
        {
            px.VL(s.DoorX - 1, dy0, dy1, TimberDark); px.VL(s.DoorX, dy0, dy1, DoorLine);
            px.HL(dx0, dx0 + dw - 1, dy0 + 9, DoorLine); px.HL(dx0, dx0 + dw - 1, dy0 + 20, DoorLine);
            px.R(s.DoorX - 4, dy0 + 14, 2, 2, Metal); px.R(s.DoorX + 2, dy0 + 14, 2, 2, Metal);
            // arch over the double door
            px.HL(dx0 - 2, dx0 + dw + 1, dy0 - 3, Timber); px.HL(dx0, dx0 + dw - 1, dy0 - 4, TimberLite);
        }
        else
        {
            for (int i = 0; i < dw; i++)
            {
                int y = dy0 + (int)Math.Round(i * (dh - 1) / (double)(dw - 1));
                px.S(dx0 + i, y, TimberDark); px.S(dx0 + i, dy1 - (y - dy0), TimberDark);
            }
            px.HL(dx0, dx0 + dw - 1, dy0, TimberDark); px.HL(dx0, dx0 + dw - 1, dy0 + dh / 2, TimberDark);
            px.VL(s.DoorX, dy0, dy1, TimberDark);
        }
        px.R(dx0 - 2, H - 2, dw + 4, 2, StoneLite);
        // windows
        for (int i = 0; i < s.Windows.Length; i++)
        {
            int wx = s.Windows[i] - 10, wy = wallTop + 8;
            if (s.Wall == 2)
            {
                px.R(wx + 3, wy - 2, 14, 11, TimberDark); px.R(wx + 4, wy - 1, 12, 9, Glass);
                px.VL(wx + 10, wy - 1, wy + 7, TimberDark); px.S(wx + 5, wy, GlassLite); px.S(wx + 6, wy - 1, GlassLite);
                continue;
            }
            px.R(wx - 1, wy - 1, 22, 17, TimberDark);
            px.R(wx, wy, 20, 15, Glass);
            for (int k = 0; k < 6; k++) px.S(wx + 2 + k, wy + 6 - k, GlassLite);
            px.VL(wx + 10, wy, wy + 14, TimberDark); px.HL(wx, wx + 19, wy + 7, TimberDark);
            if (s.Wall == 0)
            {
                px.R(wx - 7, wy - 1, 5, 17, Shutter); px.VL(wx - 5, wy, wy + 15, ShutterDark);
                px.R(wx + 22, wy - 1, 5, 17, Shutter); px.VL(wx + 24, wy, wy + 15, ShutterDark);
                px.R(wx - 2, wy + 16, 24, 4, WoodDark); px.HL(wx - 2, wx + 21, wy + 16, Wood);
                for (int x = wx - 1; x < wx + 21; x += 3) { px.S(x, wy + 15, Leaf); px.S(x + 1, wy + 14, (x / 3) % 2 == 0 ? Pink : Yellow); px.S(x + 1, wy + 15, LeafDark); }
            }
        }
        // forge alcove: dark opening, glowing coals, stone lip
        if (s.ForgeX >= 0)
        {
            int fx = s.ForgeX - 14, fy = wallBot - 19;
            px.R(fx - 2, fy - 2, 32, 24, StoneDark);
            px.R(fx, fy, 28, 20, Coal);
            px.R(fx + 3, fy + 12, 22, 5, Ember);
            for (int x = fx + 4; x < fx + 24; x += 3) px.S(x, fy + 12, EmberHi);
            px.S(fx + 8, fy + 10, Ember); px.S(fx + 16, fy + 9, Ember); px.S(fx + 12, fy + 7, EmberHi);
            px.R(fx - 2, fy + 18, 32, 4, StoneLite); px.HL(fx - 2, fx + 29, fy + 21, StoneDark);
        }
        px.Outline(Ink);
        return px;
    }

    // Hanging sign on an iron bracket. icon: 0 flask, 1 anvil, 2 scroll, 3 crate.
    public static Px SignBoard(int icon)
    {
        var px = new Px(26, 28);
        px.HL(2, 24, 1, Iron); px.HL(2, 24, 2, IronLite);
        px.S(24, 0, Iron); px.S(25, 1, Iron); px.S(25, 2, Iron); px.S(24, 3, Iron);
        px.S(20, 3, Iron); px.S(19, 4, Iron); px.S(18, 5, Iron); px.S(18, 6, Iron);
        px.VL(5, 3, 6, Iron); px.VL(20, 3, 6, Iron);
        px.R(2, 7, 22, 19, Wood); px.HL(2, 23, 7, WoodLite); px.VL(2, 7, 25, WoodLite);
        px.HL(2, 23, 25, WoodDark); px.VL(23, 7, 25, WoodDark);
        px.R(4, 9, 18, 15, WoodDark); px.R(5, 10, 16, 13, Wood);
        if (icon == 0)
        {
            px.R(11, 11, 4, 2, Cork); px.R(11, 13, 4, 2, GlassHi);
            for (int y = 15; y <= 21; y++) { int h = y < 17 ? 3 : (y > 20 ? 3 : 4); for (int x = 13 - h; x <= 12 + h; x++) px.S(x, y, Green); }
            px.HL(10, 15, 17, LeafDark); px.S(10, 16, GlassHi); px.S(9, 18, GlassHi);
            px.S(17, 13, LeafLite); px.S(18, 12, LeafLite); px.S(18, 13, Leaf); px.S(19, 12, Leaf); px.S(17, 14, LeafDark);
        }
        else if (icon == 1)
        {
            px.R(7, 13, 13, 3, IronLite); px.R(5, 13, 3, 2, IronLite); px.HL(7, 19, 13, Metal);
            px.R(10, 16, 7, 2, Iron); px.R(8, 18, 11, 3, Iron); px.HL(8, 18, 18, IronLite);
            px.S(16, 11, EmberHi); px.S(18, 10, Ember);
        }
        else if (icon == 2)
        {
            px.R(7, 12, 12, 9, Paper); px.VL(7, 12, 20, PaperDark); px.R(6, 11, 2, 11, Cork); px.R(18, 11, 2, 11, Cork);
            px.HL(9, 16, 14, InkBlue); px.HL(9, 15, 16, InkBlue); px.HL(9, 16, 18, InkBlue);
            px.S(17, 19, Red); px.S(16, 20, Red);
        }
        else
        {
            px.R(7, 12, 12, 10, WoodLite); px.HL(7, 18, 12, Yellow); px.HL(7, 18, 16, WoodDark);
            for (int i = 0; i < 10; i++) px.S(7 + i + (i > 4 ? 1 : 0), 12 + i, WoodDark);
            px.VL(7, 12, 21, WoodDark); px.VL(18, 12, 21, WoodDark); px.HL(7, 18, 21, WoodDark);
        }
        px.Outline(Ink);
        return px;
    }

    public static Px Anvil()
    {
        var px = new Px(22, 14);
        px.R(4, 2, 14, 4, IronLite); px.R(1, 2, 4, 2, IronLite); px.HL(4, 17, 2, Metal);
        px.R(8, 6, 6, 3, Iron); px.R(5, 9, 12, 4, Wood); px.HL(5, 16, 9, WoodLite); px.HL(5, 16, 12, WoodDark);
        px.S(15, 1, EmberHi);
        px.Outline(Ink);
        return px;
    }

    public static Px Crate()
    {
        var px = new Px(16, 14);
        px.R(1, 1, 14, 12, Wood); px.HL(1, 14, 1, WoodLite); px.HL(1, 14, 12, WoodDark);
        px.VL(1, 1, 12, WoodDark); px.VL(14, 1, 12, WoodDark); px.HL(1, 14, 6, WoodDark);
        for (int i = 0; i < 12; i++) px.S(2 + i, 1 + (i * 11) / 12, WoodDark);
        px.Outline(Ink);
        return px;
    }

    // Wooden signpost at a street exit (gate). dir: 0 up, 1 left, 2 right.
    public static Px Signpost(int dir)
    {
        var px = new Px(24, 30);
        px.R(11, 8, 3, 22, Wood); px.VL(11, 8, 29, WoodLite); px.VL(13, 8, 29, WoodDark);
        int y0 = 4;
        if (dir == 0)
        {
            px.R(6, y0 + 2, 13, 7, WoodLite); px.HL(6, 18, y0 + 8, WoodDark);
            for (int i = 0; i < 4; i++) px.HL(12 - i, 12 + i, y0 - 2 + i + 1, WoodLite);
        }
        else
        {
            int x0 = dir == 1 ? 4 : 3;
            px.R(x0 + (dir == 1 ? 3 : 0), y0, 15, 8, WoodLite); px.HL(x0, x0 + 18, y0 + 7, WoodDark);
            for (int i = 0; i < 4; i++)
            {
                int tip = dir == 1 ? x0 + i : x0 + 17 - i;
                px.VL(tip, y0 + 3 - i, y0 + 4 + i, WoodLite);
            }
        }
        px.HL(8, 15, y0 + 4, WoodDark);
        px.Outline(Ink);
        return px;
    }

    public static Px NoticeBoard(bool map)
    {
        var px = new Px(26, 28);
        px.R(3, 10, 3, 18, WoodDark); px.R(20, 10, 3, 18, WoodDark);
        px.R(1, 2, 24, 16, Wood); px.HL(1, 24, 2, WoodLite); px.HL(1, 24, 17, WoodDark);
        px.R(0, 0, 26, 3, Timber); px.HL(0, 25, 0, TimberLite);
        if (map)
        {
            px.R(4, 5, 18, 11, Paper); px.VL(4, 5, 15, PaperDark);
            px.HL(6, 14, 8, Green); px.VL(14, 8, 13, InkBlue); px.HL(14, 20, 13, InkBlue); px.S(17, 9, Red); px.S(18, 9, Red); px.S(9, 12, LeafDark);
        }
        else
        {
            px.R(4, 5, 7, 9, Paper); px.R(13, 4, 8, 7, Paper); px.R(14, 12, 6, 4, Paper);
            px.HL(5, 9, 7, InkBlue); px.HL(5, 8, 9, InkBlue); px.HL(14, 19, 6, InkBlue); px.HL(14, 18, 8, InkBlue);
            px.S(7, 5, Red); px.S(16, 4, Red);
        }
        px.Outline(Ink);
        return px;
    }

    // Closed wooden barrier for the locked Future Region.
    public static Px Barrier()
    {
        var px = new Px(36, 22);
        px.R(1, 4, 4, 18, WoodDark); px.R(31, 4, 4, 18, WoodDark);
        px.R(5, 7, 26, 4, Wood); px.HL(5, 30, 7, WoodLite); px.R(5, 14, 26, 4, Wood); px.HL(5, 30, 14, WoodLite);
        for (int i = 0; i < 26; i++) { px.S(5 + i, 7 + (i * 10) / 26, WoodDark); px.S(5 + i, 17 - (i * 10) / 26, WoodDark); }
        px.R(14, 9, 8, 6, Red); px.HL(14, 21, 9, Pink); px.R(17, 11, 2, 2, GlassHi);
        px.Outline(Ink);
        return px;
    }

    public static Px Dirt(int seed)
    {
        var px = new Px(32, 32);
        Color a = C(0xB08A5C), b = C(0xA07C50), lite = C(0xC49E6E), dark = C(0x8A6A44);
        for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
        {
            int h = Hash(x / 2, y / 2, seed) % 17;
            Color c = h < 9 ? a : (h < 14 ? b : (h < 16 ? lite : dark));
            px.S(x, y, c);
        }
        for (int i = 0; i < 7; i++) { int x = Hash(i, 3, seed) % 30, y = Hash(i, 5, seed) % 30; px.S(x, y, lite); px.S(x + 1, y + 1, dark); }
        return px;
    }

    public static void Run(string assetDir)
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
        for (int qy = 0; qy < 3; qy++) for (int qx = 0; qx < 3; qx++)
            Split(cobA, slabA, qx, qy).Save(Path.Combine(assetDir, "OV_Split_" + qx + qy + ".png"));
        Dirt(4).Save(Path.Combine(assetDir, "OV_Dirt.png"));
        Building(Apothecary()).Save(Path.Combine(assetDir, "OV_Shop_Apothecary.png"));
        Building(Smithy()).Save(Path.Combine(assetDir, "OV_Shop_Smithy.png"));
        Building(GuildHall()).Save(Path.Combine(assetDir, "OV_Shop_GuildHall.png"));
        Building(Storehouse()).Save(Path.Combine(assetDir, "OV_Shop_Storehouse.png"));
        SignBoard(0).Save(Path.Combine(assetDir, "OV_Sign_Apothecary.png"));
        SignBoard(1).Save(Path.Combine(assetDir, "OV_Sign_Smithy.png"));
        SignBoard(2).Save(Path.Combine(assetDir, "OV_Sign_GuildHall.png"));
        SignBoard(3).Save(Path.Combine(assetDir, "OV_Sign_Storehouse.png"));
        Table().Save(Path.Combine(assetDir, "OV_Table_Wares.png"));
        Barrel().Save(Path.Combine(assetDir, "OV_Barrel.png"));
        HerbCrate().Save(Path.Combine(assetDir, "OV_Crate_Herbs.png"));
        Crate().Save(Path.Combine(assetDir, "OV_Crate.png"));
        Anvil().Save(Path.Combine(assetDir, "OV_Anvil.png"));
        Signpost(0).Save(Path.Combine(assetDir, "OV_Signpost_Up.png"));
        Signpost(1).Save(Path.Combine(assetDir, "OV_Signpost_Left.png"));
        Signpost(2).Save(Path.Combine(assetDir, "OV_Signpost_Right.png"));
        NoticeBoard(false).Save(Path.Combine(assetDir, "OV_NoticeBoard.png"));
        NoticeBoard(true).Save(Path.Combine(assetDir, "OV_MapBoard.png"));
        Barrier().Save(Path.Combine(assetDir, "OV_Barrier.png"));
        Shadow(44, 14).Save(Path.Combine(assetDir, "OV_Shadow_Tree.png"));
    }
}
