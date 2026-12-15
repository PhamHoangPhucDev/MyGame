// GAME01 Home district v3: sand yard (no grey terrace), low entrance posts (no arch/pergola), bigger pond with
// ducks and bridge, bigger vegetable garden with a chicken coop. Needs OvHome.cs + OvHome2.cs etc.
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    // 0 grass, 1 sand/soil, 3 stepping stone, 4 water (pond drawn as sprite on top, class keeps grass rim away)
    public static int HomeGround3(double lx, double ly)
    {
        double wob = 0.1 * Math.Sin(lx * 3.1 + ly * 1.7) + 0.07 * Math.Sin(ly * 4.3 - lx * 2.2);
        double yx = Math.Abs(lx) / (3.9 + wob), yy = Math.Abs(ly - 1.85) / (1.45 + wob);
        if (Math.Pow(yx, 6) + Math.Pow(yy, 6) < 1.0) return 1;                                              // soft-cornered yard
        if (Math.Pow((lx - 4.9) / 2.9, 2) + Math.Pow((ly + 4.1) / 2.2, 2) < 1.0 + wob) return 1;          // big garden
        for (int k = 0; k < 7; k++)
        {
            double sy = -6.8 + k * 1.0, sx = (k % 2 == 0) ? -0.35 : 0.35;
            double dx = (lx - sx) / 0.62, dy = (ly - sy) / 0.4;
            if (dx * dx + dy * dy < 1.0) return 3;
        }
        return 0;
    }

    // 10 x 18 small wooden lantern post for a build slot
    public static Px SlotPost()
    {
        var px = new Px(10, 18);
        px.R(4, 8, 2, 9, DWoodDk); px.VL(4, 8, 16, DWood);
        px.R(2, 2, 6, 6, DWoodDk); px.R(3, 3, 4, 4, C(0xF4D47A)); px.S(4, 4, C(0xFFF2B8)); px.HL(1, 8, 1, DWood);
        px.Outline(DOut);
        return px;
    }

    // 14 x 30 low entrance post with a lantern (pivot bottom centre)
    public static Px GatePost()
    {
        var px = new Px(14, 30);
        px.R(3, 10, 8, 19, DStone); px.VL(3, 10, 28, DStoneLt); px.VL(10, 10, 28, DStoneDk); px.HL(3, 10, 18, DStoneDk);
        px.R(2, 8, 10, 3, DStoneLt); px.HL(2, 11, 10, DStoneDk);
        px.R(4, 2, 6, 6, C(0x3E3A3C)); px.R(5, 3, 4, 4, C(0xF4D47A)); px.HL(3, 10, 1, C(0x3E3A3C));
        for (int y = 12; y < 28; y += 3) px.S(3, y, RLeafA[2]);
        px.Outline(DOut);
        return px;
    }

    // 104 x 64 big pond (pivot centre)
    public static Px PondBig()
    {
        var px = new Px(104, 64);
        var deep = C(0x4C86A0); var water = DWater; var lite = DWaterLt; var lip = C(0x7E766C);
        for (int y = 0; y < 64; y++) for (int x = 0; x < 104; x++)
        {
            double dx = (x + 0.5 - 52) / 49.0, dy = (y + 0.5 - 32) / 29.0;
            double a = Math.Atan2(dy, dx), r = Math.Sqrt(dx * dx + dy * dy);
            double edge = 1.0 + 0.05 * Math.Sin(a * 9) + 0.04 * Math.Cos(a * 4);
            if (r > edge) continue;
            Color c = r > edge - 0.07 ? lip : (dy < -0.55 + 0.1 * Math.Sin(dx * 6) ? deep : water);
            if (r <= edge - 0.07 && dy > 0.45) c = deep;
            px.S(x, y, c);
        }
        int[,] rip = { { 30, 22 }, { 62, 34 }, { 44, 44 }, { 74, 18 }, { 20, 36 } };
        for (int i = 0; i < 5; i++) { px.HL(rip[i, 0], rip[i, 0] + 5, rip[i, 1], lite); px.HL(rip[i, 0] + 1, rip[i, 0] + 3, rip[i, 1] - 1, lite); }
        int[,] pads = { { 18, 30 }, { 24, 40 }, { 80, 44 }, { 86, 30 }, { 70, 50 } };
        for (int i = 0; i < 5; i++)
        {
            int cx = pads[i, 0], cy = pads[i, 1];
            for (int y = -2; y <= 2; y++) for (int x = -3; x <= 3; x++) if (x * x / 9.0 + y * y / 4.0 <= 1 && !(x == 1 && y < 0)) px.S(cx + x, cy + y, x < 0 ? RLeafA[1] : RLeafA[2]);
        }
        px.S(81, 43, FlPink); px.S(80, 44, FlPink); px.S(82, 44, FlPink); px.S(81, 44, FlWhite);
        px.S(25, 39, FlWhite); px.S(24, 40, FlWhite); px.S(26, 40, FlWhite); px.S(25, 40, FlYellow);
        for (int i = 0; i < 9; i++) { int x = 10 + i * 3; for (int k = 0; k < 7 + i % 3 * 2; k++) px.S(x + (k > 6 ? 1 : 0), 14 - k - (i % 2), k < 2 ? RGrassRim : RGrassDk); if (i % 2 == 0) { px.S(x, 5 - i % 3, C(0x7A4A30)); px.S(x, 6 - i % 3, C(0x7A4A30)); } }
        int[,] st = { { 92, 40 }, { 96, 30 }, { 6, 38 }, { 86, 52 } };
        for (int i = 0; i < 4; i++) { px.R(st[i, 0], st[i, 1], 5, 4, DStone); px.HL(st[i, 0], st[i, 0] + 4, st[i, 1], DStoneLt); px.HL(st[i, 0], st[i, 0] + 4, st[i, 1] + 3, DStoneDk); }
        px.Outline(RGrassRim);
        return px;
    }

    // 12 x 10 duck (kind 0 white, 1 mallard), pivot centre
    public static Px Duck(int kind)
    {
        var px = new Px(12, 10);
        Color body = kind == 0 ? C(0xF2F0E8) : C(0x9C8466), head = kind == 0 ? C(0xF2F0E8) : C(0x3E8A5A);
        px.R(2, 5, 8, 3, body); px.HL(3, 8, 4, body); px.S(9, 4, body);
        px.R(7, 1, 3, 3, head); px.S(10, 2, C(0xE8A030)); px.S(11, 2, C(0xE8A030)); px.S(8, 2, DOut);
        px.HL(2, 9, 8, C(0x4C86A0)); px.S(4, 5, kind == 0 ? C(0xD8D4C8) : C(0x7A644A));
        px.Outline(DOut);
        for (int x = 0; x < 12; x++) if (px.G(x, 9) == DOut) px.S(x, 9, C(0x8CC0D4));
        return px;
    }

    // 88 x 60 garden rows (pivot centre)
    public static Px CropsBig()
    {
        var px = new Px(88, 60);
        for (int r = 0; r < 5; r++)
        {
            int y = 7 + r * 10;
            int inset = Math.Abs(r - 2) * 6;
            px.HL(6 + inset, 81 - inset, y + 3, RDirtDk2); px.HL(6 + inset, 81 - inset, y + 4, RDirtDk);
            for (int x = 10 + inset + (r % 2) * 4; x < 80 - inset; x += 9)
            {
                switch (r)
                {
                    case 0: px.R(x - 2, y - 1, 5, 4, C(0x9CC870)); px.HL(x - 1, x + 1, y - 2, C(0xB8DC8C)); px.S(x, y + 2, C(0x6E9A50)); break;
                    case 1: px.S(x, y, C(0xE0843A)); px.S(x + 1, y, C(0xE0843A)); px.S(x, y - 1, RLeafA[2]); px.S(x - 1, y - 2, RLeafA[1]); px.S(x + 1, y - 2, RLeafA[1]); break;
                    case 2: px.R(x - 2, y - 2, 5, 5, C(0xE0843A)); px.HL(x - 1, x + 1, y - 2, C(0xF0A458)); px.VL(x, y - 3, y - 2, RLeafA[3]); px.S(x + 2, y, C(0xB0601E)); break;   // pumpkins
                    case 3: px.S(x, y, RLeafA[2]); px.S(x - 1, y - 1, RLeafA[1]); px.S(x + 1, y - 1, RLeafA[1]); px.S(x, y - 2, RLeafA[0]); break;
                    default: px.R(x - 2, y - 1, 4, 3, C(0xC8403C)); px.S(x - 1, y - 1, C(0xE87060)); px.S(x, y - 2, RLeafA[3]); break;
                }
            }
        }
        return px;
    }

    // 40 x 36 chicken coop (pivot bottom centre)
    public static Px Coop()
    {
        var px = new Px(40, 36);
        px.R(6, 16, 28, 16, DWood); for (int y = 18; y < 32; y += 3) px.HL(6, 33, y, DWoodDk); px.VL(6, 16, 31, DWoodLt);
        px.R(16, 22, 8, 10, C(0x3A2A26)); px.R(4, 32, 4, 4, DWoodDk); px.R(32, 32, 4, 4, DWoodDk);
        for (int y = 0; y < 14; y++) px.HL(20 - y * 3 / 2 - 2, 20 + y * 3 / 2 + 1, y + 3, y % 3 == 2 ? DRoofDk : DRoof);
        px.HL(0, 39, 16, DRoofDk);
        px.R(24, 32, 10, 2, DWoodLt); for (int i = 0; i < 3; i++) px.S(25 + i * 3, 33, DWoodDk);              // ramp
        px.Outline(DOut);
        return px;
    }

    // 10 x 10 chicken
    public static Px Chicken(int kind)
    {
        var px = new Px(10, 10);
        Color b = kind == 0 ? C(0xF2F0E8) : C(0xC8843A);
        px.R(2, 4, 6, 4, b); px.R(5, 1, 3, 4, b); px.S(6, 0, C(0xC8403C)); px.S(8, 2, C(0xE8A030)); px.S(6, 2, DOut);
        px.S(1, 3, b); px.S(1, 4, b); px.S(4, 8, C(0xE8A030)); px.S(6, 8, C(0xE8A030));
        px.Outline(DOut);
        return px;
    }

    public static void PreviewHome3(string oldTreePng, string outPng, bool built)
    {
        const int N = 256;
        var o = new Px(N, N);
        var gr = GrassRef(8); var dt = DirtRef(4);
        Func<int, int, int> cls = (x, y) => HomeGround3(x / 16.0 - 8, 8 - y / 16.0);
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            int c = cls(x, y);
            Color col;
            if (c == 1) col = dt.G(x % 64, y % 32);
            else if (c == 3) { bool top = cls(x, y - 2) != 3; bool low = cls(x, y + 1) != 3; col = top ? StoneTop : (low ? StoneLow : StoneMid); }
            else
            {
                bool nb = (x > 0 && cls(x - 1, y) == 1) || (x < N - 1 && cls(x + 1, y) == 1) || (y > 0 && cls(x, y - 1) == 1) || (y < N - 1 && cls(x, y + 1) == 1);
                col = nb ? RGrassRim : gr.G(x % 64, y % 64);
            }
            o.S(x, y, col);
        }
        for (int ty = 0; ty < 16; ty++) for (int tx = 0; tx < 16; tx++)
        {
            int h = Hash(tx, ty, 91);
            if (cls(tx * 16 + 8, ty * 16 + 8) != 0 || cls(tx * 16, ty * 16) != 0 || cls(tx * 16 + 15, ty * 16 + 15) != 0) continue;
            if (h % 5 == 0) Blit(o, FlowerRef((h >> 4) % 3), tx * 16, ty * 16);
            else if (h % 7 == 0) Blit(o, TallGrass(h % 3), tx * 16, ty * 16);
        }
        Func<string, Px> load = p => { using (var b = new Bitmap(p)) { var q = new Px(b.Width, b.Height); for (int y = 0; y < b.Height; y++) for (int x = 0; x < b.Width; x++) q.P[x, y] = b.GetPixel(x, y); return q; } };
        var old = load(oldTreePng); var sh = TreeShadowRef();
        Func<float, int> X = lx => (int)Math.Round((lx + 8) * 16); Func<float, int> Y = ly => (int)Math.Round((8 - ly) * 16);
        Action<Px, float, float> at = (p, lx, ly) => Feet(o, p, X(lx), Y(ly));
        Action<Px, float, float> ctr = (p, lx, ly) => Blit(o, p, X(lx) - p.W / 2, Y(ly) - p.H / 2);
        Action<Px, float, float> tree = (t, lx, ly) => { if (TimeMode >= 0) Blit(o, DirShadow(t, TimeMode), X(lx) - 104, Y(ly) - 44); else Feet(o, sh, X(lx), Y(ly) + 4); Feet(o, t, X(lx), Y(ly)); };
        ctr(PondBig(), -4.7f, -3.9f); ctr(Bridge(), -4.2f, -3.8f); ctr(Duck(0), -6.0f, -2.9f); ctr(Duck(1), -3.0f, -4.8f); ctr(Duck(0), -2.3f, -4.5f);
        ctr(CropsBig(), 4.9f, -4.1f);
        tree(TreeRef(0, 7), -6.6f, 6.6f); tree(old, 6.6f, 6.8f); at(BushRef(0), -4.6f, 6.0f); at(BushRef(1), 4.4f, 6.2f);
        at(Fence(), -6.8f, 4.2f); at(Fence(), -4.8f, 4.2f); at(Fence(), 4.8f, 4.2f); at(Fence(), 6.8f, 4.2f);
        if (built) at(BigHouse(), 0f, 3.1f); else at(Foundation(), 0f, 3.0f);
        for (int i = 0; i < 4; i++) at(SlotPost(), HomeSlotX[i], HomeSlotY - 0.3f);
        tree(TreeRef(1, 6), -7.0f, 1.4f); tree(TreeRef(0, 3), 7.1f, 1.6f);
        at(Planter(2), -3.4f, 0.0f); at(Planter(5), 3.4f, 0.0f);
        at(FlowerRow(0), -1.6f, -1.1f); at(FlowerRow(3), 1.6f, -1.1f); at(FlowerRow(1), 1.6f, -6.6f);
        at(Coop(), 6.5f, -0.6f); ctr(Chicken(0), 5.3f, -0.9f); ctr(Chicken(1), 7.6f, -1.4f);
        at(LowFence(), 2.6f, -1.8f); at(Scarecrow(), 4.9f, -3.0f);
        at(Bench(), -1.9f, -6.6f); at(Mailbox(), 1.7f, -5.4f);
        at(GatePost(), -1.0f, -7.3f); at(GatePost(), 1.0f, -7.3f);
        at(BushRef(1), -7.2f, -7.3f); at(Small(2), -3.6f, -6.9f); at(BushRef(0), 7.3f, -7.2f); at(Small(1), 7.5f, -2.4f);
        var big = new Px(N * 3, N * 3);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = o.P[x / 3, y / 3];
        big.Save(outPng);
    }

    public static void RunHome3(string dir)
    {
        RunHome2(dir);
        SlotPost().Save(Path.Combine(dir, "HD_SlotPost.png"));
        GatePost().Save(Path.Combine(dir, "HD_GatePost.png"));
        PondBig().Save(Path.Combine(dir, "HD_PondBig.png"));
        Duck(0).Save(Path.Combine(dir, "HD_Duck_0.png")); Duck(1).Save(Path.Combine(dir, "HD_Duck_1.png"));
        CropsBig().Save(Path.Combine(dir, "HD_CropsBig.png"));
        Coop().Save(Path.Combine(dir, "HD_Coop.png"));
        Chicken(0).Save(Path.Combine(dir, "HD_Chicken_0.png")); Chicken(1).Save(Path.Combine(dir, "HD_Chicken_1.png"));
    }
}


