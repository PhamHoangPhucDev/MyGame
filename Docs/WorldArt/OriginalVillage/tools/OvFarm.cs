// GAME01 Home farm + livestock art and UI mocks (art/UX only; logic is Cursor's). Clip palette, original art.
// Needs OvArt/OvGround/OvTown/OvRef/OvDeco/OvHome*. Frames face RIGHT; left = flipX in Unity.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

public static partial class Ov
{
    // ---------- animals ----------
    // chicken 16x16, frame f: 0-3 walk, 4-5 peck
    public static Px ChickenFrame(int kind, int f)
    {
        var px = new Px(16, 16);
        Color b = kind == 0 ? C(0xF2F0E8) : C(0xC8843A), sh = kind == 0 ? C(0xD2CEC2) : C(0x9C6428);
        int bob = (f == 1 || f == 3) ? 1 : 0;
        bool peck = f >= 4; int pk = f == 5 ? 2 : 1;
        int by = 7 + bob;
        px.R(4, by, 7, 5, b); px.HL(5, 10, by + 4, sh); px.R(3, by - 1, 2, 3, b); px.S(2, by - 2, b);   // body + tail
        px.R(6, by + 1, 3, 2, sh);                                                                     // wing
        int hx = peck ? 10 : 9, hy = peck ? by + pk : by - 4;
        px.R(hx, hy, 3, 4, b); px.S(hx + 1, hy - 1, C(0xC8403C)); px.S(hx + 2, hy - 1, C(0xC8403C));   // head + comb
        px.S(hx + 3, hy + 1, C(0xE8A030)); px.S(hx + 2, hy + 1, DOut); px.S(hx + 1, hy + 3, C(0xC8403C));
        Color leg = C(0xE8A030);
        int a = f % 2 == 0 ? 0 : 1;
        px.VL(6 + a, by + 5, 14, leg); px.VL(9 - a, by + 5, 14, leg);
        px.Outline(DOut);
        return px;
    }

    // duck 16x16: 0-3 walk, 4-5 swim (only the top shows, water ring under)
    public static Px DuckFrame(int kind, int f)
    {
        var px = new Px(16, 16);
        Color body = kind == 0 ? C(0xF2F0E8) : C(0x9C8466), head = kind == 0 ? C(0xF2F0E8) : C(0x3E8A5A), wing = kind == 0 ? C(0xD8D4C8) : C(0x7A644A);
        bool swim = f >= 4;
        int bob = swim ? (f == 5 ? 1 : 0) : ((f == 1 || f == 3) ? 1 : 0);
        int by = (swim ? 9 : 7) + bob;
        int tilt = !swim && (f == 1) ? -1 : (!swim && f == 3 ? 1 : 0);                                // waddle
        px.R(3, by + tilt, 9, 4, body); px.HL(4, 11, by - 1 + tilt, body); px.S(2, by - 1 + tilt, body);
        px.R(5, by + 1 + tilt, 4, 2, wing);
        px.R(10, by - 4, 3, 4, head); px.S(13, by - 3, C(0xE8A030)); px.S(14, by - 3, C(0xE8A030)); px.S(11, by - 3, DOut);
        if (kind == 1) px.HL(10, 12, by, C(0xF2F0E8));                                                  // mallard collar
        if (!swim) { int a = f % 2; px.VL(6 + a, by + 4, 13, C(0xE8A030)); px.VL(9 - a, by + 4, 13, C(0xE8A030)); px.S(7 + a, 13, C(0xE8A030)); px.S(10 - a, 13, C(0xE8A030)); }
        px.Outline(DOut);
        if (swim)
        {
            for (int x = 0; x < 16; x++) for (int y = by + 3; y < 16; y++) px.S(x, y, Color.FromArgb(0, 0, 0, 0));   // below the waterline
            int r = f == 5 ? 7 : 6;
            for (int x = 8 - r; x <= 8 + r; x++) { px.S(x, by + 3, DWaterLt); if (Math.Abs(x - 8) > r - 2) px.S(x, by + 2, DWaterLt); }
        }
        return px;
    }

    // dog 24x20 (shiba-like): 0-3 walk, 4-5 sit with tail wag
    public static Px DogFrame(int f)
    {
        var px = new Px(24, 20);
        Color fur = C(0xD8904A), furDk = C(0xB06A30), cream = C(0xF2E6CC), nose = C(0x2A2228);
        bool sit = f >= 4;
        int bob = !sit && (f == 1 || f == 3) ? 1 : 0;
        if (!sit)
        {
            int by = 8 + bob;
            px.R(5, by, 12, 6, fur); px.HL(6, 16, by + 5, furDk); px.R(7, by + 3, 8, 3, cream);           // body + belly
            px.R(15, by - 5, 6, 6, fur); px.R(18, by - 2, 4, 3, cream); px.S(22, by - 2, nose);           // head + muzzle
            px.S(15, by - 7, fur); px.S(16, by - 6, fur); px.S(19, by - 7, fur); px.S(20, by - 6, fur);  // ears
            px.S(18, by - 4, nose);                                                                         // eye
            px.R(3, by - 3, 3, 3, fur); px.S(3, by - 4, cream);                                             // curled tail
            int a = f % 2;
            int[] lx = { 6, 9, 13, 15 };
            for (int i = 0; i < 4; i++) { int off = ((i + a) % 2 == 0) ? 0 : 1; px.VL(lx[i] + (i < 2 ? off : -off), by + 6, 18, i % 2 == 0 ? fur : furDk); }
        }
        else
        {
            int wag = f == 5 ? 1 : 0;
            px.R(8, 8, 9, 9, fur); px.R(10, 11, 5, 6, cream); px.HL(8, 16, 17, furDk);                    // sitting body
            px.R(13, 2, 7, 7, fur); px.R(16, 5, 4, 3, cream); px.S(20, 5, nose); px.S(16, 4, nose);
            px.S(13, 0, fur); px.S(14, 1, fur); px.S(18, 0, fur); px.S(19, 1, fur);
            px.R(5 - wag, 10 - wag, 3, 3, fur); px.S(5 - wag, 9 - wag, cream);                             // tail wags
            px.VL(10, 17, 18, fur); px.VL(14, 17, 18, fur); px.HL(9, 11, 18, fur); px.HL(13, 15, 18, fur);
        }
        px.Outline(DOut);
        return px;
    }

    // ---------- crops ----------
    public static Px Soil(bool watered)
    {
        var px = new Px(16, 16);
        Color a = watered ? C(0x8A6444) : C(0xB08766), b = watered ? C(0x6E4C32) : C(0x8E6A4C), l = watered ? C(0x9C7454) : C(0xC29670);
        px.R(1, 1, 14, 14, a);
        for (int y = 3; y < 15; y += 4) { px.HL(2, 13, y, b); px.HL(2, 13, y - 1, l); }
        px.HL(1, 14, 1, l); px.HL(1, 14, 14, b);
        return px;
    }

    // crop kind 0 carrot, 1 cabbage, 2 tomato, 3 pumpkin, 4 corn; stage 0 seeds, 1 sprout, 2 growing, 3 ripe
    public static Px Crop(int kind, int stage)
    {
        var px = new Px(16, 16);
        Color lf = RLeafA[2], lfL = RLeafA[1], lfD = RLeafA[3];
        if (stage == 0) { px.S(5, 8, C(0x5A3A26)); px.S(10, 6, C(0x5A3A26)); px.S(8, 11, C(0x5A3A26)); return px; }
        if (stage == 1) { px.VL(8, 9, 11, lfD); px.S(7, 9, lfL); px.S(9, 8, lfL); px.Outline(Color.FromArgb(140, 40, 60, 40)); return px; }
        switch (kind)
        {
            case 0:
                if (stage == 2) { for (int i = 0; i < 3; i++) px.VL(6 + i * 2, 5 + i % 2, 11, i == 1 ? lfL : lf); }
                else { for (int i = 0; i < 4; i++) px.VL(5 + i * 2, 3 + i % 2, 9, i % 2 == 0 ? lfL : lf); px.R(6, 10, 5, 3, C(0xE0843A)); px.HL(7, 9, 10, C(0xF0A458)); px.S(8, 13, C(0xC06A28)); }
                break;
            case 1:
                if (stage == 2) { px.R(6, 8, 5, 4, lf); px.HL(7, 9, 8, lfL); }
                else { px.R(4, 6, 9, 7, C(0x9CC870)); px.R(6, 7, 5, 4, C(0xB8DC8C)); px.HL(4, 12, 12, C(0x6E9A50)); px.VL(8, 7, 11, C(0x88B464)); }
                break;
            case 2:
                px.VL(8, 3, 13, lfD); px.S(6, 6, lf); px.S(10, 5, lf); px.S(6, 9, lfL); px.S(10, 10, lf);
                if (stage == 2) { px.S(7, 7, C(0x9CC870)); px.S(9, 9, C(0x9CC870)); }
                else { px.R(5, 6, 3, 3, C(0xC8403C)); px.S(5, 6, C(0xE87060)); px.R(9, 9, 3, 3, C(0xC8403C)); px.S(9, 9, C(0xE87060)); px.R(9, 3, 2, 2, C(0xC8403C)); }
                break;
            case 3:
                px.HL(3, 12, 12, lfD); px.S(4, 10, lf); px.S(11, 9, lf);
                if (stage == 2) { px.R(7, 9, 3, 3, C(0x9CC870)); }
                else { px.R(5, 7, 7, 6, C(0xE0843A)); px.VL(8, 7, 12, C(0xC06A28)); px.HL(6, 10, 7, C(0xF0A458)); px.S(8, 6, lfD); px.S(8, 5, lfD); }
                break;
            default:
                px.VL(7, 2 + (3 - stage) * 3, 13, lf); px.VL(9, 3 + (3 - stage) * 3, 13, lfL); px.S(6, 8, lfL); px.S(10, 7, lf);
                if (stage == 3) { px.R(7, 5, 2, 4, C(0xE8C850)); px.S(7, 4, C(0xF6E8A8)); }
                break;
        }
        px.Outline(Color.FromArgb(160, 40, 50, 36));
        return px;
    }

    // ---------- item icons 16x16 (full-bleed, 1 px dark outline) ----------
    public static Px Icon(string id)
    {
        var px = new Px(16, 16);
        switch (id)
        {
            case "carrot":
                for (int i = 0; i < 9; i++) { px.HL(3 + i / 2, 9 - i / 3, 5 + i, C(0xE0843A)); }
                px.R(4, 5, 5, 3, C(0xE0843A)); px.HL(4, 7, 5, C(0xF0A458)); px.S(6, 9, C(0xC06A28)); px.S(5, 11, C(0xC06A28));
                px.VL(9, 1, 5, RLeafA[2]); px.VL(11, 2, 5, RLeafA[1]); px.S(10, 3, RLeafA[3]); px.S(12, 3, RLeafA[2]);
                break;
            case "cabbage":
                px.R(3, 4, 10, 9, C(0x88B464)); px.R(4, 3, 8, 11, C(0x88B464)); px.R(5, 5, 6, 6, C(0xB8DC8C)); px.VL(8, 4, 12, C(0x6E9A50)); px.HL(4, 11, 13, C(0x5E8A44)); px.S(5, 4, C(0xCCE8A4));
                break;
            case "tomato":
                px.R(3, 5, 10, 8, C(0xC8403C)); px.R(4, 4, 8, 10, C(0xC8403C)); px.R(5, 5, 3, 2, C(0xE87060)); px.HL(4, 11, 13, C(0x9A2C2A));
                px.HL(6, 10, 3, RLeafA[2]); px.VL(8, 2, 4, RLeafA[3]);
                break;
            case "pumpkin":
                px.R(2, 6, 12, 7, C(0xE0843A)); px.R(3, 5, 10, 9, C(0xE0843A)); px.VL(6, 5, 13, C(0xC06A28)); px.VL(10, 5, 13, C(0xC06A28)); px.HL(4, 7, 6, C(0xF0A458)); px.HL(3, 12, 13, C(0xA8561E));
                px.R(7, 2, 2, 3, RLeafA[3]); px.S(9, 3, RLeafA[2]);
                break;
            case "corn":
                px.R(6, 2, 4, 11, C(0xE8C850)); for (int y = 3; y < 13; y += 2) px.HL(6, 9, y, C(0xF6E8A8)); px.VL(5, 4, 14, RLeafA[2]); px.VL(10, 5, 14, RLeafA[1]); px.S(4, 13, RLeafA[3]); px.S(11, 14, RLeafA[3]);
                break;
            case "egg":
                px.R(5, 3, 6, 10, C(0xF2ECDC)); px.R(4, 5, 8, 7, C(0xF2ECDC)); px.R(6, 4, 2, 3, C(0xFFFFFF)); px.HL(5, 10, 12, C(0xD2C8B4)); px.VL(11, 6, 11, C(0xD2C8B4));
                break;
            case "duck_egg":
                px.R(5, 3, 6, 10, C(0xCFE4E0)); px.R(4, 5, 8, 7, C(0xCFE4E0)); px.R(6, 4, 2, 3, C(0xF0FAF8)); px.HL(5, 10, 12, C(0xA8C4C0)); px.S(8, 8, C(0xA8C4C0)); px.S(9, 10, C(0xA8C4C0));
                break;
            default: // feather
                for (int i = 0; i < 10; i++) { px.HL(4 + i / 2, 7 + i / 2, 12 - i, C(0xF2F0E8)); }
                px.S(4, 13, C(0x9C948A)); for (int i = 0; i < 9; i++) px.S(5 + i / 2, 12 - i, C(0xC8C4BA));
                break;
        }
        px.Outline(DOut);
        return px;
    }

    // ---------- sheets ----------
    static void Strip(Px dst, Func<int, Px> frame, int n, int dx, int dy, int cell)
    {
        for (int i = 0; i < n; i++) { var f = frame(i); Blit(dst, f, dx + i * cell + (cell - f.W) / 2, dy + (cell - f.H)); }
    }

    // ---------- UI mocks (Graphics; PressStart2P like the current HUD, 1 px outline text) ----------
    static PrivateFontCollection _pfc;
    static Font UiFont(string ttf, float px)
    {
        if (_pfc == null) { _pfc = new PrivateFontCollection(); _pfc.AddFontFile(ttf); }
        return new Font(_pfc.Families[0], px, GraphicsUnit.Pixel);
    }
    static void OText(Graphics g, string s, Font f, Color c, float x, float y)
    {
        using (var dk = new SolidBrush(Color.FromArgb(255, 0x14, 0x10, 0x18)))
        {
            for (int ox = -1; ox <= 1; ox++) for (int oy = -1; oy <= 2; oy++) if (ox != 0 || oy != 0) g.DrawString(s, f, dk, x + ox, y + oy);
        }
        using (var b = new SolidBrush(c)) g.DrawString(s, f, b, x, y);
    }
    static void Panel(Graphics g, Color fill, Color border, int x, int y, int w, int h)
    {
        using (var b = new SolidBrush(fill)) { g.FillRectangle(b, x + 1, y, w - 2, h); g.FillRectangle(b, x, y + 1, w, h - 2); }
        using (var p = new SolidBrush(border)) { g.FillRectangle(p, x + 1, y, w - 2, 1); g.FillRectangle(p, x + 1, y + h - 1, w - 2, 1); g.FillRectangle(p, x, y + 1, 1, h - 2); g.FillRectangle(p, x + w - 1, y + 1, 1, h - 2); }
    }
    static Bitmap ToBmp(Px p) { var b = new Bitmap(p.W, p.H, PixelFormat.Format32bppArgb); for (int y = 0; y < p.H; y++) for (int x = 0; x < p.W; x++) b.SetPixel(x, y, p.P[x, y]); return b; }

    // mock: farming mode (landscape 480x270 = 1920x1080 / 4), backdrop = home map overview (32 px/unit -> /2)
    public static void MockFarm(string backdropPng, string ttf, string outPng, bool decorMode)
    {
        using (var src = new Bitmap(backdropPng))
        using (var bmp = new Bitmap(480, 270, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(bmp))
        {
            g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half;
            g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
            // backdrop: centre of the home map, half size (16 px per unit)
            g.DrawImage(src, new Rectangle(0, 0, 480, 270), new Rectangle(32, 240, 960, 540), GraphicsUnit.Pixel);
            var f8 = UiFont(ttf, 8f); var f6 = UiFont(ttf, 6f);
            Color green = C(0x7ED67E), gold = C(0xF2D84A), cyan = C(0x8EC8F0), white = C(0xF4F4F0), red = C(0xE04848);
            if (!decorMode)
            {
                OText(g, "NONG TRAI [ESC]", f8, green, 240 - 60, 8);
                // tile cursor (dashed) on a crop cell + gold harvest bar above it
                int cx = 344, cy = 222;
                using (var pen = new Pen(gold, 1) { DashPattern = new float[] { 2, 2 } }) g.DrawRectangle(pen, cx, cy, 15, 15);
                using (var tr = new SolidBrush(C(0x2A2A2A))) g.FillRectangle(tr, cx - 4, cy - 7, 24, 3);
                using (var fl = new SolidBrush(C(0xD8B040))) g.FillRectangle(fl, cx - 4, cy - 7, 15, 3);
                OText(g, "THU HOACH  E", f6, gold, cx - 20, cy - 16);
                // seed picker bottom-centre: Q < [slot] > E  name x4
                int sx = 196, sy = 226;
                OText(g, "Q", f8, gold, sx - 18, sy + 6); OText(g, "R", f8, gold, sx + 98, sy + 6);
                for (int i = 0; i < 4; i++)
                {
                    Panel(g, C(0x20202A), i == 1 ? gold : C(0x5A5E6A), sx + i * 22, sy, 20, 20);
                    using (var ic = ToBmp(Icon(new[] { "carrot", "cabbage", "tomato", "pumpkin" }[i]))) g.DrawImage(ic, sx + i * 22 + 2, sy + 2, 16, 16);
                    OText(g, (4 - i).ToString(), f6, white, sx + i * 22 + 13, sy + 13);
                }
                OText(g, "HAT BAP CAI x3", f6, cyan, sx + 4, sy - 10);
                // reward banner top-centre (fades in, holds 2 s)
                OText(g, "+3", f8, gold, 200, 26);
                using (var ic = ToBmp(Icon("carrot"))) g.DrawImage(ic, 222, 22, 16, 16);
                OText(g, "CA ROT", f8, white, 242, 26);
                // animal prompt near the chicken
                OText(g, "NHAT TRUNG  E", f6, gold, 392, 98);
            }
            else
            {
                OText(g, "TRANG TRI [ESC]", f8, green, 240 - 60, 8);
                Panel(g, C(0x4A3140), C(0xB89AA0), 6, 30, 108, 196);
                OText(g, "CHON", f8, white, 14, 38); OText(g, "X", f8, white, 100, 38);
                using (var p = new SolidBrush(C(0xB89AA0))) g.FillRectangle(p, 12, 50, 96, 1);
                string[] names = { "GHE", "DEN", "CHAU HOA", "HANG RAO", "BUI CAY", "DA" };
                string[] files = { "OV_Bench", "OV_LampV3", "OV_Planter_A", "OV_Fence", "OV_Bush_Leaf", "OV_Rocks" };
                for (int i = 0; i < 6; i++)
                {
                    int y = 56 + i * 27;
                    Panel(g, C(0x6A4048), i == 0 ? gold : C(0xB89AA0), 12, y, 96, 24);
                    OText(g, names[i], f6, white, 44, y + 6); OText(g, "x" + (i == 0 ? 1 : 2), f6, cyan, 44, y + 14);
                    var path = Path.Combine(Path.GetDirectoryName(backdropPng), "..", "..", "..", "..", "Assets", "Resources", "World", "OriginalVillage", files[i] + ".png");
                    if (File.Exists(path)) using (var ic = new Bitmap(path)) { float s = Math.Min(28f / ic.Width, 20f / ic.Height); g.DrawImage(ic, 14 + (28 - ic.Width * s) / 2, y + 2 + (20 - ic.Height * s) / 2, ic.Width * s, ic.Height * s); }
                }
                // ghost at the cursor: valid (green) + an invalid example (red) over the pond
                int gx = 300, gy = 120;
                using (var ok = new SolidBrush(Color.FromArgb(70, 0x7E, 0xD6, 0x7E))) g.FillRectangle(ok, gx, gy, 32, 16);
                using (var pen = new Pen(green)) g.DrawRectangle(pen, gx, gy, 31, 15);
                var benchPath = Path.Combine(Path.GetDirectoryName(backdropPng), "..", "..", "..", "..", "Assets", "Resources", "World", "OriginalVillage", "OV_Bench.png");
                if (File.Exists(benchPath)) using (var b = new Bitmap(benchPath)) { var cm = new ColorMatrix { Matrix33 = 0.75f }; var ia = new ImageAttributes(); ia.SetColorMatrix(cm); g.DrawImage(b, new Rectangle(gx, gy - 4, 32, 20), 0, 0, 32, 20, GraphicsUnit.Pixel, ia); }
                using (var bad = new SolidBrush(Color.FromArgb(70, 0xE0, 0x48, 0x48))) g.FillRectangle(bad, 150, 170, 16, 16);
                using (var pen = new Pen(red)) g.DrawRectangle(pen, 150, 170, 15, 15);
                OText(g, "DAT  E    XOAY  R    CAT  Q", f6, gold, gx - 40, gy + 22);
                OText(g, "KHONG DAT DUOC", f6, red, 128, 190);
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

    // candidate sheet: animals (side), crops x stages, icons; x4
    public static void FarmSheet(string outPng)
    {
        var o = new Px(200, 162);
        for (int y = 0; y < o.H; y++) for (int x = 0; x < o.W; x++) o.S(x, y, C(0x2A2E36));
        var gr = GrassRef(8);
        for (int y = 4; y < 86; y++) for (int x = 4; x < 196; x++) o.S(x, y, gr.G(x % 64, y % 64));
        Strip(o, i => ChickenFrame(0, i), 6, 8, 6, 18); Strip(o, i => ChickenFrame(1, i), 6, 116, 6, 13);
        Strip(o, i => DuckFrame(0, i), 6, 8, 28, 18); Strip(o, i => DuckFrame(1, i), 6, 116, 28, 13);
        for (int x = 8 + 4 * 18; x < 8 + 6 * 18; x++) for (int y = 38; y < 46; y++) o.S(x, y, DWater);
        Strip(o, i => DogFrame(i), 6, 8, 60, 28);
        // crops: soil + 4 stages for each kind
        for (int k = 0; k < 5; k++) for (int s = 0; s < 4; s++)
        {
            int x = 8 + s * 18 + (k % 2) * 92, y = 90 + (k / 2) * 19;
            Blit(o, Soil(s == 0), x, y); Blit(o, Crop(k, s), x, y);
        }
        string[] ic = { "carrot", "cabbage", "tomato", "pumpkin", "corn", "egg", "duck_egg", "feather" };
        for (int i = 0; i < ic.Length; i++) Blit(o, Icon(ic[i]), 100 + (i % 4) * 22, 128 + (i / 4) * 17);
        var big = new Px(o.W * 4, o.H * 4);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = o.P[x / 4, y / 4];
        big.Save(outPng);
    }
}


