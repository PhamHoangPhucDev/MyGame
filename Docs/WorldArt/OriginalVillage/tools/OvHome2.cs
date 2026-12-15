// GAME01 Home district v2: big centre house on a stone terrace, stepping-stone path with flower rows and a
// pergola, pond with a wooden bridge, fenced vegetable garden. Clip palette, original art. Needs OvHome.cs etc.
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    // 0 grass, 1 garden soil, 2 terrace slab, 3 stepping stone
    public static int HomeGround2(double lx, double ly)
    {
        double wob = 0.1 * Math.Sin(lx * 3.1 + ly * 1.7) + 0.07 * Math.Sin(ly * 4.3 - lx * 2.2);
        if (Math.Abs(lx) <= 3.75 && ly >= 0.5 && ly <= 3.2) return 2;                                   // terrace
        if (Math.Pow((lx - 4.9) / 2.2, 2) + Math.Pow((ly + 3.9) / 1.7, 2) < 1.0 + wob) return 1;        // garden
        // stepping stones up the middle (two staggered columns), from the arch to the terrace
        for (int k = 0; k < 7; k++)
        {
            double sy = -6.6 + k * 1.0, sx = (k % 2 == 0) ? -0.35 : 0.35;
            double dx = (lx - sx) / 0.62, dy = (ly - sy) / 0.4;
            if (dx * dx + dy * dy < 1.0) return 3;
        }
        return 0;
    }

    static readonly Color StoneTop = C(0xB4ACA2), StoneMid = C(0x9C948A), StoneLow = C(0x7A726A);

    // 128 x 104 two-storey house with porch (pivot bottom centre)
    public static Px BigHouse()
    {
        var px = new Px(128, 104);
        var pl = C(0xEEE6E8); var plSh = C(0xD2C6CC); var tb = C(0x6A4030); var tbLt = C(0x8A5A44);
        var rf = C(0xC0503E); var rfLt = C(0xD86A50); var rfDk = C(0x8E3428); var glass = C(0x7C96A6); var glassLt = C(0xAEC4CE);
        // ground floor + upper floor walls
        px.R(14, 58, 100, 40, pl); px.R(14, 58, 100, 3, plSh);
        px.R(14, 58, 3, 40, tb); px.R(111, 58, 3, 40, tb); px.R(14, 76, 100, 2, tb);
        for (int x = 34; x < 110; x += 24) px.R(x, 58, 2, 18, tb);
        px.R(10, 96, 108, 6, C(0x8C8680)); px.HL(10, 117, 96, C(0xA8A29A)); px.HL(10, 117, 101, C(0x6E6862));     // plinth
        // porch roof over the door
        px.R(46, 78, 36, 4, rfDk); px.HL(44, 83, 78, rfLt); px.R(48, 82, 2, 14, tb); px.R(78, 82, 2, 14, tb);
        px.R(56, 82, 16, 14, C(0x8A5A3A)); px.VL(60, 83, 95, C(0x6E4630)); px.VL(64, 83, 95, C(0x6E4630)); px.VL(68, 83, 95, C(0x6E4630)); px.S(69, 89, C(0xE8C850));
        px.R(52, 98, 24, 2, C(0xA8A29A)); px.R(54, 100, 20, 2, C(0x8C8680));                                    // steps
        // lanterns beside the door
        px.R(51, 84, 3, 4, C(0xF4D47A)); px.R(74, 84, 3, 4, C(0xF4D47A));
        // ground-floor windows + flower boxes
        foreach (int wx in new[] { 22, 88 })
        {
            px.R(wx, 82, 16, 11, glass); px.R(wx + 1, 83, 5, 4, glassLt); px.VL(wx + 8, 82, 92, tb); px.HL(wx, wx + 15, 87, tb);
            px.R(wx - 1, 93, 18, 3, C(0x8A5A34));
            for (int k = 0; k < 8; k++) px.S(wx + k * 2, 92, k % 3 == 0 ? FlPink : (k % 3 == 1 ? FlYellow : FlWhite));
        }
        // upper windows with shutters
        foreach (int wx in new[] { 20, 46, 72, 98 })
        {
            if (wx > 108) continue;
            px.R(wx, 62, 10, 10, glass); px.R(wx + 1, 63, 3, 3, glassLt); px.VL(wx + 5, 62, 71, tb);
            px.R(wx - 3, 62, 2, 10, C(0x4E7A52)); px.R(wx + 11, 62, 2, 10, C(0x4E7A52));
        }
        // main roof (wide hip) + front gable
        for (int y = 10; y < 34; y++)
        {
            int l = 8 + Math.Max(0, 22 - y), r = 120 - Math.Max(0, 22 - y);
            for (int x = l; x < r; x++)
            {
                Color c = rf;
                if (y % 5 == 4 && ((x / 7 + y / 5) % 2 == 0)) c = rfDk;
                if (x < l + 3) c = rfLt; else if (x > r - 4) c = rfDk;
                px.S(x, y + 24, c);
            }
        }
        px.HL(6, 121, 57, rfDk); px.HL(6, 121, 58, rfDk);
        for (int y = 12; y < 40; y++)                                                                              // front gable
        {
            int half = 4 + y * 26 / 39;
            for (int x = 64 - half; x < 64 + half; x++) px.S(x, y + 2, x < 64 - half + 3 ? rfLt : (x > 64 + half - 4 ? rfDk : (y % 5 == 4 && (x / 6) % 2 == 0 ? rfDk : rf)));
        }
        for (int y = 0; y < 22; y++) px.HL(64 - y * 18 / 21, 64 + y * 18 / 21, 20 + y, pl);
        px.VL(64, 21, 41, tb); for (int y = 0; y < 22; y++) { px.S(64 - y * 18 / 21, 20 + y, tb); px.S(64 + y * 18 / 21, 20 + y, tb); }
        px.R(59, 28, 10, 9, glass); px.R(60, 29, 3, 3, glassLt); px.VL(64, 28, 36, tb);                           // round-ish attic window
        px.R(96, 22, 9, 12, C(0x8C8680)); px.HL(95, 105, 22, C(0x6E6862)); px.HL(96, 104, 23, C(0xA8A29A));       // chimney
        // ivy on the left corner
        for (int y = 60; y < 96; y += 2) { px.S(15 + (y / 2) % 3, y, RLeafA[2]); px.S(17 + (y / 3) % 2, y + 1, RLeafA[1]); }
        px.S(16, 70, FlPink); px.S(18, 84, FlWhite);
        px.Outline(DOut);
        return px;
    }

    // 128 x 40 foundation shown before the house is built: stone outline, timber pile, sign
    public static Px Foundation()
    {
        var px = new Px(128, 40);
        px.R(10, 22, 108, 16, C(0x8C8680)); px.R(16, 25, 96, 10, RDirt); px.HL(10, 117, 22, C(0xA8A29A)); px.HL(10, 117, 37, C(0x6E6862));
        for (int i = 0; i < 4; i++) { int y = 10 + i * 3; px.R(24 + i * 2, y, 30 - i * 4, 3, i % 2 == 0 ? DWood : DWoodLt); px.HL(24 + i * 2, 53 - i * 2, y + 2, DWoodDk); }
        px.R(84, 4, 2, 20, DWoodDk); px.R(78, 4, 16, 9, C(0xD8B47A)); px.HL(78, 93, 4, C(0xE8CC98)); px.HL(81, 90, 8, C(0x8A5A34));
        px.Outline(DOut);
        return px;
    }

    // 12 x 24 stone lantern marking a build slot (pivot bottom centre)
    public static Px SlotLantern()
    {
        var px = new Px(12, 24);
        px.R(3, 19, 6, 4, StoneMid); px.HL(3, 8, 19, StoneTop); px.R(4, 11, 4, 8, StoneMid); px.VL(4, 11, 18, StoneTop);
        px.R(2, 6, 8, 5, StoneMid); px.R(4, 7, 4, 3, C(0xF4D47A)); px.HL(1, 10, 5, StoneLow); px.HL(2, 9, 4, StoneTop); px.HL(4, 7, 2, StoneMid); px.S(5, 1, StoneMid); px.S(6, 1, StoneMid);
        px.Outline(DOut);
        return px;
    }

    // 64 x 64 flower pergola arching over the path (pivot bottom centre)
    public static Px Pergola()
    {
        var px = new Px(64, 64);
        px.R(6, 16, 4, 48, DWood); px.VL(6, 16, 63, DWoodLt); px.R(54, 16, 4, 48, DWood); px.VL(54, 16, 63, DWoodLt);
        for (int x = 2; x < 62; x++) { int y = 16 - (int)Math.Round(10 * Math.Sin((x - 2) / 59.0 * Math.PI)); px.S(x, y, DWoodDk); px.S(x, y + 1, DWood); px.S(x, y + 2, DWoodDk); }
        // flowering vine along arch + posts
        for (int x = 2; x < 62; x += 2)
        {
            int y = 16 - (int)Math.Round(10 * Math.Sin((x - 2) / 59.0 * Math.PI));
            px.S(x, y - 1, RLeafA[1]); px.S(x + 1, y + 3, RLeafA[2]); px.S(x, y + 4, RLeafA[3]);
            if (x % 6 == 0) px.S(x, y - 2, FlPink); else if (x % 6 == 2) px.S(x + 1, y + 2, FlWhite);
        }
        for (int y = 18; y < 62; y += 3) { px.S(5, y, RLeafA[2]); px.S(10, y + 1, RLeafA[1]); px.S(53, y + 1, RLeafA[2]); px.S(58, y, RLeafA[1]); if (y % 9 == 0) { px.S(10, y, FlPink); px.S(53, y, FlPurple); } }
        px.Outline(DOut);
        return px;
    }

    // 32 x 14 flower row (border planting), pivot bottom centre
    public static Px FlowerRow(int seed)
    {
        var px = new Px(32, 14);
        for (int x = 1; x < 31; x++) { int h = 4 + Hash(x, 1, seed) % 4; for (int k = 0; k < h; k++) px.S(x, 13 - k, k < 2 ? RLeafA[3] : RLeafA[2]); }
        Color[] fl = { FlPink, FlYellow, FlWhite, FlPurple, Red };
        for (int i = 0; i < 12; i++) { int x = 2 + i * 2 + Hash(i, 3, seed) % 2, y = 3 + Hash(i, 4, seed) % 4; var c = fl[Hash(i, 5, seed) % fl.Length]; px.S(x, y, c); px.S(x - 1, y + 1, c); px.S(x + 1, y + 1, c); px.S(x, y + 1, FlYellow); }
        px.Outline(RLeafA[4]);
        return px;
    }

    // 24 x 36 scarecrow (pivot bottom centre)
    public static Px Scarecrow()
    {
        var px = new Px(24, 36);
        px.R(11, 12, 2, 23, DWoodDk); px.R(3, 15, 18, 2, DWood);
        px.R(8, 14, 8, 10, C(0x4E7AB0)); px.HL(8, 15, 14, C(0x6E9AD0)); px.R(7, 23, 10, 2, C(0xC8A050));
        px.R(9, 6, 6, 7, C(0xE8D8A8)); px.S(10, 8, DOut); px.S(13, 8, DOut); px.HL(10, 13, 11, C(0xA87A50));
        px.R(6, 4, 12, 2, C(0xC8A050)); px.R(8, 0, 8, 5, C(0xB08E3E)); px.HL(8, 15, 3, C(0xC8403C));
        px.S(3, 14, C(0xE8CC78)); px.S(20, 14, C(0xE8CC78)); px.S(10, 25, C(0xE8CC78)); px.S(13, 25, C(0xE8CC78));
        px.Outline(DOut);
        return px;
    }

    // 40 x 22 wooden footbridge over the pond (pivot centre)
    public static Px Bridge()
    {
        var px = new Px(44, 18);
        px.R(0, 6, 44, 8, DWood); for (int x = 0; x < 44; x += 4) { px.VL(x, 6, 13, DWoodDk); px.VL(x + 1, 6, 13, DWoodLt); }
        px.HL(0, 43, 13, DWoodDk);
        px.HL(0, 43, 2, DWood); px.HL(0, 43, 3, DWoodDk); for (int x = 0; x < 44; x += 10) px.R(x, 2, 2, 5, DWoodDk);
        px.HL(0, 43, 15, DWood); px.HL(0, 43, 16, DWoodDk); for (int x = 0; x < 44; x += 10) px.R(x, 13, 2, 4, DWoodDk);
        px.Outline(DOut);
        return px;
    }

    // 16 x 12 vegetable-garden fence post + rail (short, low)
    public static Px LowFence()
    {
        var px = new Px(32, 14);
        px.HL(0, 31, 6, DWoodDk); px.HL(0, 31, 7, DWood);
        for (int x = 1; x < 32; x += 10) { px.R(x, 2, 3, 11, DWood); px.VL(x, 2, 12, DWoodLt); }
        px.Outline(DOut);
        return px;
    }

    public static void PreviewHome2(string oldTreePng, string outPng, bool built)
    {
        const int N = 256;
        var o = new Px(N, N);
        var gr = GrassRef(8); var dt = DirtRef(4);
        Func<int, int, int> cls = (x, y) => HomeGround2(x / 16.0 - 8, 8 - y / 16.0);
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            int c = cls(x, y);
            Color col;
            if (c == 1) col = dt.G(x % 64, y % 32);
            else if (c == 2) { col = SlabRef(Hash(x / 16, y / 16, 5)).G(x % 16, y % 16); }
            else if (c == 3) { bool top = cls(x, y - 2) != 3; bool low = cls(x, y + 1) != 3; col = top ? StoneTop : (low ? StoneLow : StoneMid); }
            else
            {
                bool nb = (x > 0 && cls(x - 1, y) != 0) || (x < N - 1 && cls(x + 1, y) != 0) || (y > 0 && cls(x, y - 1) != 0) || (y < N - 1 && cls(x, y + 1) != 0);
                col = nb ? RGrassRim : gr.G(x % 64, y % 64);
            }
            o.S(x, y, col);
        }
        // terrace curb
        for (int x = 4 * 16 + 4; x < 12 * 16 - 4; x++) { o.S(x, (int)((8 - 0.5) * 16) - 1, RCurbLt); o.S(x, (int)((8 - 0.5) * 16), RCurbDk); }
        for (int ty = 0; ty < 16; ty++) for (int tx = 0; tx < 16; tx++)
        {
            int h = Hash(tx, ty, 91);
            if (cls(tx * 16 + 8, ty * 16 + 8) != 0 || cls(tx * 16, ty * 16) != 0) continue;
            if (h % 5 == 0) Blit(o, FlowerRef((h >> 4) % 3), tx * 16, ty * 16);
            else if (h % 7 == 0) Blit(o, TallGrass(h % 3), tx * 16, ty * 16);
        }
        Func<string, Px> load = p => { using (var b = new Bitmap(p)) { var q = new Px(b.Width, b.Height); for (int y = 0; y < b.Height; y++) for (int x = 0; x < b.Width; x++) q.P[x, y] = b.GetPixel(x, y); return q; } };
        var old = load(oldTreePng); var sh = TreeShadowRef();
        Func<float, int> X = lx => (int)Math.Round((lx + 8) * 16); Func<float, int> Y = ly => (int)Math.Round((8 - ly) * 16);
        Action<Px, float, float> at = (p, lx, ly) => Feet(o, p, X(lx), Y(ly));
        Action<Px, float, float> ctr = (p, lx, ly) => Blit(o, p, X(lx) - p.W / 2, Y(ly) - p.H / 2);
        Action<Px, float, float> tree = (t, lx, ly) => { Feet(o, sh, X(lx), Y(ly) + 4); Feet(o, t, X(lx), Y(ly)); };
        ctr(Pond(), -4.8f, -3.4f); ctr(Bridge(), -4.8f, -3.3f); ctr(Crops(), 4.9f, -3.9f);
        // back
        tree(TreeRef(0, 7), -6.6f, 6.6f); tree(old, 6.6f, 6.8f); at(BushRef(0), -4.6f, 6.0f); at(BushRef(1), 4.4f, 6.2f);
        at(Fence(), -6.8f, 4.2f); at(Fence(), -4.8f, 4.2f); at(Fence(), 4.8f, 4.2f); at(Fence(), 6.8f, 4.2f);
        if (built) at(BigHouse(), 0f, 3.1f); else at(Foundation(), 0f, 3.1f);
        for (int i = 0; i < 4; i++) at(SlotLantern(), HomeSlotX[i], HomeSlotY - 0.2f);
        tree(TreeRef(1, 6), -7.0f, 1.4f); tree(TreeRef(0, 3), 7.1f, 1.0f);
        at(Planter(2), -3.0f, 0.1f); at(Planter(5), 3.0f, 0.1f);
        // path borders
        for (int k = 0; k < 3; k++) { at(FlowerRow(k), -1.7f, -1.2f - k * 1.6f); at(FlowerRow(k + 3), 1.7f, -1.2f - k * 1.6f); }
        at(Pergola(), 0f, -3.0f);
        at(LowFence(), 3.6f, -1.9f); at(LowFence(), 5.6f, -1.9f); at(Scarecrow(), 6.4f, -3.2f); at(Small(1), 7.2f, -5.8f);
        at(Bench(), -2.9f, -5.6f); at(LampRef(), -1.4f, -6.0f); at(LampRef(), 1.4f, -6.0f); at(Mailbox(), 2.4f, -5.4f);
        tree(TreeRef(1, 2), -7.2f, -7.4f); at(BushRef(0), 7.2f, -6.9f); at(Small(2), -7.0f, -1.4f);
        at(HomeArch(), 0f, -6.9f);
        var big = new Px(N * 3, N * 3);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = o.P[x / 3, y / 3];
        big.Save(outPng);
    }

    public static void RunHome2(string dir)
    {
        Directory.CreateDirectory(dir);
        RunHome(dir);
        BigHouse().Save(Path.Combine(dir, "HD_BigHouse.png"));
        Foundation().Save(Path.Combine(dir, "HD_Foundation.png"));
        SlotLantern().Save(Path.Combine(dir, "HD_SlotLantern.png"));
        Pergola().Save(Path.Combine(dir, "HD_Pergola.png"));
        for (int k = 0; k < 3; k++) FlowerRow(k).Save(Path.Combine(dir, "HD_FlowerRow_" + k + ".png"));
        Scarecrow().Save(Path.Combine(dir, "HD_Scarecrow.png"));
        Bridge().Save(Path.Combine(dir, "HD_Bridge.png"));
        LowFence().Save(Path.Combine(dir, "HD_LowFence.png"));
    }
}
