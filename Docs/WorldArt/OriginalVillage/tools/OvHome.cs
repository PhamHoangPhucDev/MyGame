// GAME01 Home district ("Nha" / Village Expansion) art + layout preview. Clip-style palette, original art.
// Needs OvArt/OvBuildings/OvPeople/OvGround/OvTown/OvRef/OvDeco.
// [Ov]::RunHome("Assets\Resources\World\HomeDistrict") ; [Ov]::PreviewHome(oldTreePng, outPng)
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    // shared layout (local units, 16 px each). Map square x -8..8, y -8..8; slots at y 1.5, x -2.2/-0.7/0.8/2.3.
    public static readonly float[] HomeSlotX = { -2.2f, -0.7f, 0.8f, 2.3f };
    public const float HomeSlotY = 1.5f;

    // ground class at a local point: 0 grass, 1 dirt path/plot. Wobbly edges, like the clip's sand paths.
    public static int HomeGround(double lx, double ly)
    {
        double wob = 0.12 * Math.Sin(lx * 3.1 + ly * 1.7) + 0.08 * Math.Sin(ly * 4.3 - lx * 2.2);
        if (Math.Abs(lx) < 0.95 + wob && ly < 0.4 && ly > -8.5) return 1;                    // main path from the gate
        if (ly > -0.55 + wob && ly < 0.55 + wob && Math.Abs(lx) < 3.3 + wob) return 1;     // yard path along the plots
        for (int i = 0; i < 4; i++)                                                          // the four build plots
        {
            double dx = (lx - HomeSlotX[i]) / 0.68, dy = (ly - (HomeSlotY + 0.25)) / 0.8;
            if (dx * dx + dy * dy < 1.0 + wob) return 1;
        }
        if (Math.Pow((lx - 4.6) / 2.3, 2) + Math.Pow((ly + 4.2) / 1.6, 2) < 1.0 + wob) return 1;   // vegetable garden
        return 0;
    }

    // 80 x 72 cottage (pivot bottom centre): white plaster, timber, red roof, flower box, chimney
    public static Px Cottage()
    {
        var px = new Px(80, 72);
        var plaster = C(0xEEE6E8); var plasterSh = C(0xD2C6CC); var timber = C(0x6A4030); var timberLt = C(0x8A5A44);
        var roof = C(0xC0503E); var roofLt = C(0xD86A50); var roofDk = C(0x8E3428);
        // walls
        px.R(10, 36, 60, 34, plaster); px.R(10, 36, 60, 3, plasterSh);
        px.R(10, 36, 3, 34, timber); px.R(67, 36, 3, 34, timber); px.R(10, 52, 60, 2, timber); px.R(38, 36, 3, 16, timber);
        px.R(8, 68, 64, 4, C(0x8C8680)); px.HL(8, 71, 68, C(0xA8A29A));                        // stone plinth
        // door
        px.R(33, 54, 14, 14, C(0x8A5A3A)); px.VL(36, 55, 67, C(0x6E4630)); px.VL(40, 55, 67, C(0x6E4630)); px.VL(44, 55, 67, C(0x6E4630));
        px.HL(33, 46, 54, timber); px.S(44, 61, C(0xE8C850));
        // windows with shutters + flower boxes
        foreach (int wx in new[] { 17, 51 })
        {
            px.R(wx, 40, 12, 9, C(0x7C96A6)); px.R(wx + 1, 41, 4, 3, C(0xAEC4CE)); px.VL(wx + 6, 40, 48, timber); px.HL(wx, wx + 11, 44, timber);
            px.R(wx - 3, 40, 2, 9, C(0x4E7A52)); px.R(wx + 13, 40, 2, 9, C(0x4E7A52));
            px.R(wx - 1, 49, 14, 3, C(0x8A5A34));
            for (int k = 0; k < 6; k++) px.S(wx + k * 2, 48, k % 3 == 0 ? FlPink : (k % 3 == 1 ? FlYellow : FlWhite));
        }
        // lower windows
        px.R(17, 57, 10, 7, C(0x7C96A6)); px.R(53, 57, 10, 7, C(0x7C96A6)); px.VL(22, 57, 63, timber); px.VL(58, 57, 63, timber);
        // roof (gable facing camera)
        for (int y = 0; y < 36; y++)
        {
            int half = 6 + y * 34 / 35;
            for (int x = 40 - half; x < 40 + half; x++)
            {
                Color c = roof;
                if (((y / 4) + (x / 6)) % 2 == 0 && y % 4 == 3) c = roofDk;                      // shingle rows
                if (x < 40 - half + 3) c = roofLt; else if (x > 40 + half - 4) c = roofDk;
                px.S(x, y + 2, c);
            }
        }
        // gable triangle with timber
        for (int y = 0; y < 18; y++) px.HL(40 - y * 13 / 17, 40 + y * 13 / 17, 18 + y, plaster);
        px.VL(40, 19, 35, timber); for (int y = 0; y < 18; y++) { px.S(40 - y * 13 / 17, 18 + y, timber); px.S(40 + y * 13 / 17, 18 + y, timber); }
        px.R(37, 24, 6, 6, C(0x7C96A6)); px.R(38, 25, 2, 2, C(0xAEC4CE));
        px.HL(4, 75, 36, roofDk); px.HL(4, 75, 37, roofDk);                                    // eaves
        px.R(56, 4, 7, 14, C(0x8C8680)); px.HL(55, 63, 4, C(0x6E6862)); px.HL(56, 62, 5, C(0xA8A29A));   // chimney
        px.Outline(DOut);
        return px;
    }

    // 18 x 24 plot marker: stake with a small sign board
    public static Px PlotMarker()
    {
        var px = new Px(18, 24);
        px.R(8, 9, 2, 14, DWoodDk); px.VL(8, 9, 22, DWood);
        px.R(2, 3, 14, 8, DWood); px.HL(2, 15, 3, DWoodLt); px.HL(2, 15, 10, DWoodDk);
        px.HL(5, 12, 6, C(0x5A3A26)); px.HL(5, 10, 8, C(0x5A3A26));                            // "writing"
        px.Outline(DOut);
        return px;
    }

    // 72 x 44 pond (pivot centre): scalloped grass lip, water with light ripples, lily pads, reeds, stones
    public static Px Pond()
    {
        var px = new Px(72, 44);
        var deep = C(0x4C86A0); var water = DWater; var lite = DWaterLt; var lip = C(0x7E766C);
        for (int y = 0; y < 44; y++) for (int x = 0; x < 72; x++)
        {
            double dx = (x + 0.5 - 36) / 33.0, dy = (y + 0.5 - 22) / 19.0;
            double a = Math.Atan2(dy, dx), r = Math.Sqrt(dx * dx + dy * dy);
            double edge = 1.0 + 0.05 * Math.Sin(a * 7);
            if (r > edge) continue;
            Color c = r > edge - 0.09 ? lip : (r > edge - 0.2 && dy < 0 ? deep : water);
            if (r <= edge - 0.09 && dy > 0.35) c = deep;
            px.S(x, y, c);
        }
        // ripples
        int[,] rip = { { 22, 16 }, { 40, 24 }, { 30, 30 }, { 50, 14 } };
        for (int i = 0; i < 4; i++) { px.HL(rip[i, 0], rip[i, 0] + 4, rip[i, 1], lite); px.HL(rip[i, 0] + 1, rip[i, 0] + 3, rip[i, 1] - 1, lite); }
        // lily pads + one flower
        int[,] pads = { { 16, 24 }, { 46, 30 }, { 54, 20 } };
        for (int i = 0; i < 3; i++)
        {
            int cx = pads[i, 0], cy = pads[i, 1];
            for (int y = -2; y <= 2; y++) for (int x = -3; x <= 3; x++) if (x * x / 9.0 + y * y / 4.0 <= 1 && !(x == 1 && y < 0)) px.S(cx + x, cy + y, x < 0 ? RLeafA[1] : RLeafA[2]);
        }
        px.S(47, 29, FlPink); px.S(46, 30, FlPink); px.S(48, 30, FlPink); px.S(47, 30, FlWhite);
        // reeds on the back rim
        for (int i = 0; i < 6; i++) { int x = 8 + i * 3; for (int k = 0; k < 7 + i % 3 * 2; k++) px.S(x + (k > 6 ? 1 : 0), 12 - k, k < 2 ? RGrassRim : RGrassDk); if (i % 2 == 0) { px.S(x, 4 - i % 3, C(0x7A4A30)); px.S(x, 5 - i % 3, C(0x7A4A30)); } }
        // rim stones
        int[,] st = { { 60, 30 }, { 64, 22 }, { 6, 26 } };
        for (int i = 0; i < 3; i++) { px.R(st[i, 0], st[i, 1], 5, 4, DStone); px.HL(st[i, 0], st[i, 0] + 4, st[i, 1], DStoneLt); px.HL(st[i, 0], st[i, 0] + 4, st[i, 1] + 3, DStoneDk); }
        px.Outline(RGrassRim);
        return px;
    }

    // 64 x 40 vegetable rows (pivot centre), drawn on top of the garden dirt patch
    public static Px Crops()
    {
        var px = new Px(64, 40);
        for (int r = 0; r < 4; r++)
        {
            int y = 6 + r * 9;
            px.HL(4, 59, y + 3, RDirtDk2); px.HL(4, 59, y + 4, RDirtDk);                       // furrow
            for (int k = 0; k < 7; k++)
            {
                int x = 7 + k * 8 + (r % 2) * 3;
                if (r == 0) { px.R(x - 2, y - 1, 5, 4, C(0x9CC870)); px.HL(x - 1, x + 1, y - 2, C(0xB8DC8C)); px.S(x, y + 2, C(0x6E9A50)); }      // cabbage
                else if (r == 1) { px.S(x, y, C(0xE0843A)); px.S(x + 1, y, C(0xE0843A)); px.S(x, y - 1, RLeafA[2]); px.S(x - 1, y - 2, RLeafA[1]); px.S(x + 1, y - 2, RLeafA[1]); }  // carrot tops
                else if (r == 2) { px.S(x, y, RLeafA[2]); px.S(x - 1, y - 1, RLeafA[1]); px.S(x + 1, y - 1, RLeafA[1]); px.S(x, y - 2, RLeafA[0]); }   // sprouts
                else { px.R(x - 2, y - 1, 4, 3, C(0xC8403C)); px.S(x - 1, y - 1, C(0xE87060)); px.S(x, y - 2, RLeafA[3]); }    // tomatoes
            }
        }
        return px;
    }

    // 56 x 52 wooden arch over the way back to the village (pivot bottom centre)
    public static Px HomeArch()
    {
        var px = new Px(56, 52);
        px.R(4, 12, 5, 40, DWood); px.VL(4, 12, 51, DWoodLt); px.VL(8, 12, 51, DWoodDk);
        px.R(47, 12, 5, 40, DWood); px.VL(47, 12, 51, DWoodLt); px.VL(51, 12, 51, DWoodDk);
        px.R(0, 6, 56, 6, DWood); px.HL(0, 55, 6, DWoodLt); px.HL(0, 55, 11, DWoodDk);
        px.R(16, 13, 24, 9, C(0xD8B47A)); px.HL(16, 39, 13, C(0xE8CC98)); px.HL(16, 39, 21, C(0xB08E5A));    // name board
        px.VL(20, 11, 13, C(0x6A5A50)); px.VL(35, 11, 13, C(0x6A5A50));
        for (int i = 0; i < 3; i++) { int x = 20 + i * 7; px.R(x, 16, 4, 3, C(0x8A5A34)); }                    // little house icon marks
        // climbing leaves on the posts
        for (int y = 14; y < 50; y += 3) { px.S(3, y, RLeafA[2]); px.S(9, y + 1, RLeafA[1]); px.S(46, y + 1, RLeafA[2]); px.S(52, y, RLeafA[1]); }
        px.S(9, 20, FlPink); px.S(46, 28, FlPink); px.S(3, 34, FlWhite);
        px.Outline(DOut);
        return px;
    }

    public static Px Mailbox()
    {
        var px = new Px(12, 22);
        px.R(5, 9, 2, 12, DWoodDk);
        px.R(1, 2, 10, 7, C(0x4E7AB0)); px.HL(1, 10, 2, C(0x6E9AD0)); px.HL(1, 10, 8, C(0x34588A)); px.R(9, 0, 1, 4, C(0xC8403C)); px.S(10, 0, C(0xC8403C));
        px.Outline(DOut);
        return px;
    }

    // review mock of the whole 16 x 16 tile map, x3
    public static void PreviewHome(string oldTreePng, string outPng)
    {
        const int N = 256;
        var o = new Px(N, N);
        var gr = GrassRef(8); var dt = DirtRef(4);
        Func<int, int, int> cls = (x, y) => HomeGround(x / 16.0 - 8, 8 - y / 16.0);             // y down in the image
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            int c = cls(x, y);
            if (c == 1) { o.S(x, y, dt.G(x % 64, y % 32)); continue; }
            bool rim = (x > 0 && cls(x - 1, y) == 1) || (x < N - 1 && cls(x + 1, y) == 1) || (y > 0 && cls(x, y - 1) == 1) || (y < N - 1 && cls(x, y + 1) == 1);
            o.S(x, y, rim ? RGrassRim : gr.G(x % 64, y % 64));
        }
        for (int ty = 0; ty < 16; ty++) for (int tx = 0; tx < 16; tx++)
        {
            int h = Hash(tx, ty, 91);
            if (cls(tx * 16 + 8, ty * 16 + 8) != 0) continue;
            if (h % 6 == 0) Blit(o, FlowerRef((h >> 4) % 3), tx * 16, ty * 16);
            else if (h % 9 == 0) Blit(o, TallGrass(h % 3), tx * 16, ty * 16);
        }
        Func<string, Px> load = p => { using (var b = new Bitmap(p)) { var q = new Px(b.Width, b.Height); for (int y = 0; y < b.Height; y++) for (int x = 0; x < b.Width; x++) q.P[x, y] = b.GetPixel(x, y); return q; } };
        var old = load(oldTreePng); var sh = TreeShadowRef();
        Func<float, int> X = lx => (int)Math.Round((lx + 8) * 16); Func<float, int> Y = ly => (int)Math.Round((8 - ly) * 16);
        Action<Px, float, float> at = (p, lx, ly) => Feet(o, p, X(lx), Y(ly));
        Action<Px, float, float> tree = (t, lx, ly) => { Feet(o, sh, X(lx), Y(ly) + 4); Feet(o, t, X(lx), Y(ly)); };
        Blit(o, Crops(), X(4.6f) - 32, Y(-4.2f) - 20);
        Blit(o, Pond(), X(-4.6f) - 36, Y(-3.6f) - 22);
        // back row (north) first
        tree(TreeRef(0, 7), -6.0f, 6.4f); tree(old, -2.2f, 7.0f); tree(TreeRef(1, 4), 2.6f, 6.6f); tree(TreeRef(0, 9), 6.4f, 6.2f);
        for (int i = 0; i < 6; i++) at(Fence(), -5.0f + i * 2f, 4.4f);
        at(Cottage(), -0.7f, 3.0f);                                                              // shows the built house on slot_house
        for (int i = 0; i < 4; i++) if (i != 1) at(PlotMarker(), HomeSlotX[i], HomeSlotY + 0.3f);
        tree(TreeRef(1, 6), -7.0f, 1.6f); tree(TreeRef(0, 3), 7.0f, 1.2f);
        at(BushRef(0), -4.6f, 1.0f); at(BushRef(1), 4.4f, 1.6f); at(Planter(2), -2.0f, -1.3f); at(Mailbox(), 1.6f, -1.0f);
        at(LampRef(), -1.6f, -2.6f); at(Bench(), -2.6f, -6.0f); at(Small(1), 7.0f, -2.6f); at(Small(4), 2.0f, -5.4f);
        tree(TreeRef(1, 2), -7.0f, -6.6f); at(BushRef(1), 6.8f, -6.8f); at(Small(2), -6.6f, -1.8f);
        at(HomeArch(), 0f, -6.4f);
        var big = new Px(N * 3, N * 3);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = o.P[x / 3, y / 3];
        big.Save(outPng);
    }

    public static void RunHome(string dir)
    {
        Directory.CreateDirectory(dir);
        Cottage().Save(Path.Combine(dir, "HD_Cottage.png"));
        PlotMarker().Save(Path.Combine(dir, "HD_PlotMarker.png"));
        Pond().Save(Path.Combine(dir, "HD_Pond.png"));
        Crops().Save(Path.Combine(dir, "HD_Crops.png"));
        HomeArch().Save(Path.Combine(dir, "HD_Arch.png"));
        Mailbox().Save(Path.Combine(dir, "HD_Mailbox.png"));
    }
}
