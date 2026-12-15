// GAME01 Home "wild start" candidate: overgrown lot (clearable weeds/rocks/stumps/logs/thorn bush), tent +
// campfire, expansion border (stakes, rope, price sign, fog), and UI mocks for clearing / expanding / beauty.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

public static partial class Ov
{
    // ---------- clearables ----------
    public static Px Weed(int k)
    {
        var px = new Px(16, 16);
        Color a = C(0x5E8A4A), b = C(0x4A7040), l = C(0x86A85E);
        for (int i = 0; i < 7; i++)
        {
            int x = 2 + i * 2, h = 5 + Hash(i, k, 3) % 6;
            for (int j = 0; j < h; j++) px.S(x + (j > h / 2 ? (i % 2 == 0 ? -1 : 1) : 0), 14 - j, j == h - 1 ? l : (j < 2 ? b : a));
        }
        if (k == 1) { px.S(5, 5, C(0xD8C870)); px.S(11, 6, C(0xD8C870)); }          // seed heads
        px.Outline(DOut);
        return px;
    }

    public static Px BigRock()
    {
        var px = new Px(26, 18);
        for (int y = 0; y < 18; y++) for (int x = 0; x < 26; x++)
        {
            double dx = (x + 0.5 - 13) / 12.0, dy = (y + 0.5 - 11) / 7.0;
            if (dx * dx + dy * dy > 1) continue;
            Color c = dy < -0.4 ? DStoneLt : (dy > 0.45 || dx > 0.55 ? DStoneDk : DStone);
            px.S(x, y, c);
        }
        px.HL(8, 12, 7, C(0xC4BEB6)); px.S(16, 12, DStoneDk); px.S(17, 13, DStoneDk); px.S(6, 13, C(0x6F8A4A)); px.S(7, 13, C(0x6F8A4A));
        px.Outline(DOut);
        return px;
    }

    public static Px Log()
    {
        var px = new Px(32, 14);
        px.R(4, 4, 24, 8, RBark); px.HL(4, 27, 4, RBarkLt); px.HL(4, 27, 11, RBarkDk);
        px.R(1, 4, 5, 8, C(0xC09A6A)); px.R(2, 5, 3, 6, C(0xD4B07E)); px.S(3, 7, C(0x8A6A44)); px.S(3, 8, C(0x8A6A44));
        px.S(14, 7, RBarkDk); px.S(15, 7, RBarkDk); px.S(21, 9, RBarkDk); px.S(10, 3, RLeafA[3]); px.S(24, 3, RLeafA[2]);
        px.Outline(DOut);
        return px;
    }

    // withered thorn bush (clearable, gives fibre)
    public static Px ThornBush()
    {
        var src = BushRef(1);
        var px = new Px(src.W, src.H);
        for (int y = 0; y < src.H; y++) for (int x = 0; x < src.W; x++)
        {
            var c = src.G(x, y); if (c.A == 0) continue;
            int g = (c.R + c.G + c.B) / 3;
            px.S(x, y, Color.FromArgb(255, Math.Min(255, g + 30), Math.Min(255, g + 18), Math.Max(0, g - 20)));   // dry olive-brown
        }
        for (int i = 0; i < 8; i++) px.S(4 + i * 4, 4 + (i % 3) * 5, C(0x5A3A26));
        return px;
    }

    // dust puff 16x16, frame 0-2
    public static Px Puff(int f)
    {
        var px = new Px(16, 16);
        int r = 3 + f * 2; var c = Color.FromArgb(200 - f * 60, 0xE0, 0xD4, 0xB8);
        for (int k = 0; k < 5; k++) { double a = k * 1.256; int cx = 8 + (int)(Math.Cos(a) * r), cy = 9 + (int)(Math.Sin(a) * r * 0.6); px.R(cx - 1, cy - 1, 3, 2, c); }
        return px;
    }

    // ---------- starter camp ----------
    public static Px Tent()
    {
        var px = new Px(48, 40);
        var cloth = C(0xD8C49A); var clothDk = C(0xB0985E); var clothLt = C(0xEAD8B0);
        for (int y = 0; y < 30; y++)
        {
            int half = 2 + y * 21 / 29;
            for (int x = 24 - half; x < 24 + half; x++) px.S(x, y + 6, x < 24 ? (x < 24 - half + 3 ? clothLt : cloth) : clothDk);
        }
        for (int y = 0; y < 16; y++) { int half = 1 + y * 7 / 15; px.HL(24 - half, 24 + half - 1, 20 + y, C(0x3A2A26)); }   // door
        px.VL(24, 2, 36, DWoodDk); px.S(23, 1, DWood); px.S(24, 1, DWood);
        px.HL(0, 3, 37, DWoodDk); px.HL(44, 47, 37, DWoodDk); px.S(2, 36, C(0x8A7A6A)); px.S(45, 36, C(0x8A7A6A));       // pegs + ropes
        for (int i = 0; i < 6; i++) { px.S(4 + i * 2, 35 - i * 3, C(0x8A7A6A)); px.S(43 - i * 2, 35 - i * 3, C(0x8A7A6A)); }
        px.HL(8, 40, 36, clothDk);
        px.Outline(DOut);
        return px;
    }

    // campfire 16x20, frame 0-1 (flame flicker)
    public static Px Campfire(int f)
    {
        var px = new Px(16, 20);
        px.R(2, 15, 12, 3, RBark); px.HL(2, 13, 15, RBarkLt); px.S(4, 14, RBarkDk); px.S(11, 14, RBarkDk);
        for (int i = 0; i < 6; i++) { px.S(1 + i * 2 + (i % 2), 18, DStone); px.S(1 + i * 2 + (i % 2), 19, DStoneDk); }
        int s = f == 0 ? 0 : 1;
        Color o = C(0xF08A3A), y = C(0xF6D860), w = C(0xFFF4C8);
        for (int r = 0; r < 9; r++) { int half = Math.Max(0, 4 - r / 2 - (r > 6 ? 1 : 0)); px.HL(8 - half + (r > 4 ? s : 0), 8 + half - 1 + (r > 4 ? s : 0), 14 - r, r < 3 ? o : (r < 6 ? y : o)); }
        px.S(7 + s, 11, w); px.S(8 + s, 10, w); px.S(5, 6 - s, o); px.S(11, 7 + s, y);
        px.Outline(DOut);
        return px;
    }

    // ---------- expansion border ----------
    public static Px Stake()
    {
        var px = new Px(8, 20);
        px.R(3, 4, 2, 15, DWood); px.VL(3, 4, 18, DWoodLt); px.S(3, 3, DWood); px.S(4, 2, DWood);
        px.HL(0, 7, 8, C(0xC8403C)); px.S(5, 8, C(0xC8403C));                          // red ribbon
        px.Outline(DOut);
        return px;
    }

    public static Px PriceSign()
    {
        var px = new Px(28, 26);
        px.R(13, 12, 2, 13, DWoodDk);
        px.R(2, 2, 24, 12, C(0xD8B47A)); px.HL(2, 25, 2, C(0xE8CC98)); px.HL(2, 25, 13, C(0xB08E5A));
        var plus = C(0x5A3A26); px.HL(7, 11, 8, plus); px.VL(9, 6, 10, plus);            // "+" = expand
        px.R(15, 6, 3, 2, DWood); px.R(19, 6, 3, 2, DWood); px.R(15, 9, 3, 2, DStone); px.R(19, 9, 3, 2, DStone);
        px.Outline(DOut);
        return px;
    }

    static void Fog(Px o, Func<int, int, bool> locked)
    {
        for (int y = 0; y < o.H; y++) for (int x = 0; x < o.W; x++)
        {
            if (!locked(x, y)) continue;
            var c = o.G(x, y); int g = (c.R + c.G + c.B) / 3;
            bool edge = !locked(x - 6, y) || !locked(x + 6, y) || !locked(x, y - 6) || !locked(x, y + 6);
            if (edge && ((x + y) % 2 == 0)) { o.S(x, y, Color.FromArgb(255, (c.R * 2 + g) / 3 * 3 / 4, (c.G * 2 + g) / 3 * 3 / 4, (c.B * 2 + g) / 3 * 3 / 4)); continue; }
            if (edge) continue;
            o.S(x, y, Color.FromArgb(255, (c.R + g) / 2 * 55 / 100, (c.G + g) / 2 * 58 / 100, (c.B + g) / 2 * 66 / 100));
        }
    }

    // world mock: 24 x 18 units (384 x 288 px). Centre chunk x -5..5, y -4..6 open; the rest under fog.
    public static Px WildScene()
    {
        const int W = 384, H = 288;
        var o = new Px(W, H);
        var gr = GrassRef(8); var dt = DirtRef(4);
        Func<double, double, bool> clearing = (lx, ly) => Math.Pow(lx / 2.6, 2) + Math.Pow((ly - 1.2) / 1.6, 2) < 1 + 0.08 * Math.Sin(lx * 4 + ly * 3);
        Func<int, int, double> LX = (x, y) => x / 16.0 - 12; Func<int, int, double> LY = (x, y) => 10 - y / 16.0;
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            double lx = LX(x, y), ly = LY(x, y);
            bool c = clearing(lx, ly) || (Math.Abs(lx) < 0.6 && ly < 0 && ly > -4);
            bool rimC = !c && (clearing(lx + 0.07, ly) || clearing(lx - 0.07, ly) || clearing(lx, ly + 0.07) || clearing(lx, ly - 0.07));
            o.S(x, y, c ? dt.G(x % 64, y % 32) : (rimC ? RGrassRim : gr.G(x % 64, y % 64)));
        }
        Func<double, int> X = lx => (int)Math.Round((lx + 12) * 16); Func<double, int> Y = ly => (int)Math.Round((10 - ly) * 16);
        Action<Px, double, double> at = (p, lx, ly) => Feet(o, p, X(lx), Y(ly));
        // overgrowth everywhere (also under the fog)
        for (int ty = 0; ty < 18; ty++) for (int tx = 0; tx < 24; tx++)
        {
            double lx = tx - 12 + 0.5, ly = 10 - ty - 0.5;
            if (clearing(lx, ly) || (Math.Abs(lx) < 1 && ly < 0 && ly > -4.5)) continue;
            int h = Hash(tx, ty, 13);
            if (h % 3 == 0) at(Weed(h % 2), lx + (h % 5) * 0.08, ly);
            else if (h % 7 == 0) at(TallGrass(h % 3), lx, ly);
        }
        // clearables in the open chunk
        at(BigRock(), -3.6, 3.4); at(Stump(), 3.2, 4.6); at(Log(), -3.0, -1.6); at(ThornBush(), 3.8, -0.6); at(Stump(), -1.8, 5.2);
        at(Small(2), 2.4, -2.8); at(BigRock(), 4.2, 2.0); at(ThornBush(), -4.2, 0.8);
        // camp
        at(Tent(), -0.6, 2.6); at(Campfire(0), 1.6, 1.0); at(MailboxState(true), 1.6, -2.4); Blit(o, Emote(3), X(1.6) - 4, Y(-2.4) - 34);
        // trees outside
        Feet(o, TreeRef(1, 4), X(-8.5), Y(5.5)); Feet(o, TreeRef(0, 7), X(8.6), Y(6.0)); Feet(o, TreeRef(1, 6), X(-9.0), Y(-3.5)); Feet(o, TreeRef(0, 9), X(9.0), Y(-2.6));
        // gate
        at(GatePost(), -1.1, -6.6); at(GatePost(), 1.1, -6.6); at(GateSign(), 0, -6.6);
        // fog over locked chunks, then border stakes + rope + price signs on top
        Fog(o, (x, y) => { double lx = LX(x, y), ly = LY(x, y); return !(lx > -5 && lx < 5 && ly > -4.5 && ly < 6); });
        Color rope = C(0xC8B48A);
        for (double lx = -5; lx <= 5.01; lx += 0.05) { o.S(X(lx), Y(6) - 10, rope); o.S(X(lx), Y(-4.5) - 10, rope); }
        for (double ly = -4.5; ly <= 6.01; ly += 0.05) { o.S(X(-5), Y(ly) - 10, rope); o.S(X(5), Y(ly) - 10, rope); }
        for (double lx = -5; lx <= 5.01; lx += 2.5) { at(Stake(), lx, 6); at(Stake(), lx, -4.5); }
        for (double ly = -4.5; ly <= 6.01; ly += 2.625) { at(Stake(), -5, ly); at(Stake(), 5, ly); }
        at(PriceSign(), 5.6, 1.0); at(PriceSign(), 0.0, 6.6); at(PriceSign(), -5.6, 1.0);
        return o;
    }

    // UI mock over the world: clearing prompt, reward float, quest tracker, beauty badge, expansion panel; or beauty panel
    public static void MockWild(string ttf, string outPng, bool beautyPanel)
    {
        var scene = WildScene();
        using (var sb = ToBmp(scene))
        using (var bmp = new Bitmap(480, 270, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(bmp))
        {
            g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half;
            g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
            using (var bg = new SolidBrush(C(0x2A3A30))) g.FillRectangle(bg, 0, 0, 480, 270);
            g.DrawImage(sb, 48, -14, 384, 288);
            var f8 = UiFont(ttf, 8f); var f6 = UiFont(ttf, 6f);
            Color green = C(0x7ED67E), gold = C(0xF2D84A), cyan = C(0x8EC8F0), white = C(0xF4F4F0), red = C(0xE04848), grey = C(0x8A92A0);
            Color slate = C(0x1C1F26), border = C(0x4A5260);
            // beauty badge (top-right under coins)
            Panel(g, slate, border, 386, 30, 88, 24);
            OText(g, "DIEM DEP 4/10", f6, white, 392, 34);
            using (var tr = new SolidBrush(C(0x1A1A22))) g.FillRectangle(tr, 392, 45, 76, 3);
            using (var fl = new SolidBrush(gold)) g.FillRectangle(fl, 392, 45, 30, 3);
            // quest tracker (top-left under the HP)
            OText(g, "NHIEM VU", f6, gold, 8, 34); OText(g, "DON 5 GOC CAY  2/5", f6, white, 8, 44); OText(g, "DUNG LEU      XONG", f6, green, 8, 54);
            if (!beautyPanel)
            {
                // clearing a stump: hold E, gold bar, reward float
                int sx = 48 + (int)Math.Round((3.2 + 12) * 16), sy = -14 + (int)Math.Round((10 - 4.6) * 16);
                using (var tr = new SolidBrush(C(0x2A2A2A))) g.FillRectangle(tr, sx - 12, sy - 26, 24, 3);
                using (var fl = new SolidBrush(C(0xD8B040))) g.FillRectangle(fl, sx - 12, sy - 26, 16, 3);
                OText(g, "DON  E", f6, gold, sx - 14, sy - 36);
                OText(g, "+2", f6, gold, sx + 14, sy - 52); using (var ic = ToBmp(ResIcon(false))) g.DrawImage(ic, sx + 28, sy - 56, 12, 12);
                // expansion panel next to the east price sign
                int px0 = 300, py0 = 120;
                Panel(g, slate, border, px0, py0, 112, 74);
                OText(g, "MO RONG DAT", f6, white, px0 + 6, py0 + 6); OText(g, "PHIA DONG", f6, cyan, px0 + 6, py0 + 16);
                using (var w = ToBmp(ResIcon(false))) g.DrawImage(w, px0 + 6, py0 + 28, 12, 12);
                OText(g, "GO   14/20", f6, red, px0 + 22, py0 + 31);
                using (var s = ToBmp(ResIcon(true))) g.DrawImage(s, px0 + 6, py0 + 42, 12, 12);
                OText(g, "DA   12/10", f6, green, px0 + 22, py0 + 45);
                Panel(g, C(0x252A33), C(0x5A5E6A), px0 + 6, py0 + 56, 100, 14); OText(g, "MO RONG  E", f6, grey, px0 + 22, py0 + 60);
            }
            else
            {
                using (var dim = new SolidBrush(Color.FromArgb(120, 0, 0, 0))) g.FillRectangle(dim, 0, 0, 480, 270);
                Panel(g, slate, border, 120, 50, 240, 170);
                OText(g, "DIEM DEP NHA O", f8, white, 130, 58); OText(g, "X", f8, white, 346, 58);
                using (var p = new SolidBrush(border)) g.FillRectangle(p, 126, 70, 228, 1);
                OText(g, "HIEN TAI  4", f8, gold, 130, 78);
                using (var tr = new SolidBrush(C(0x1A1A22))) g.FillRectangle(tr, 130, 92, 220, 4);
                using (var fl = new SolidBrush(gold)) g.FillRectangle(fl, 130, 92, 88, 4);
                string[] tiers = { "10   NGHI HOI THEM 10% HP", "25   DAN LANG GHE THAM", "50   THU QUA MOI TUAN", "100  MO KHUON NHA DAC BIET" };
                for (int i = 0; i < 4; i++) { Panel(g, C(0x252A33), i == 0 ? gold : border, 130, 104 + i * 22, 220, 18); OText(g, tiers[i], f6, i == 0 ? white : grey, 138, 110 + i * 22); }
                OText(g, "+1 CO HOA  +2 CAY  +3 DUONG", f6, cyan, 130, 196); OText(g, "+5 CONG TRINH  +1 TRANG TRI", f6, cyan, 130, 206);
            }
            using (var big = new Bitmap(960, 540, PixelFormat.Format32bppArgb))
            using (var g2 = Graphics.FromImage(big))
            {
                g2.InterpolationMode = InterpolationMode.NearestNeighbor; g2.PixelOffsetMode = PixelOffsetMode.Half;
                g2.DrawImage(bmp, 0, 0, 960, 540);
                big.Save(outPng, ImageFormat.Png);
            }
        }
    }

    // sprite strip of the new pieces, x4
    public static void WildSheet(string outPng)
    {
        var o = new Px(240, 60);
        var gr = GrassRef(8);
        for (int y = 0; y < o.H; y++) for (int x = 0; x < o.W; x++) o.S(x, y, gr.G(x % 64, y % 64));
        Feet(o, Weed(0), 10, 26); Feet(o, Weed(1), 28, 26); Feet(o, BigRock(), 52, 26); Feet(o, Log(), 84, 26); Feet(o, ThornBush(), 120, 28);
        Feet(o, Stump(), 146, 26); for (int f = 0; f < 3; f++) Feet(o, Puff(f), 164 + f * 18, 26);
        Feet(o, Tent(), 30, 58); Feet(o, Campfire(0), 66, 58); Feet(o, Campfire(1), 84, 58);
        Feet(o, Stake(), 104, 58); Feet(o, PriceSign(), 124, 58);
        var big = new Px(o.W * 4, o.H * 4);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = o.P[x / 4, y / 4];
        big.Save(outPng);
    }
}

