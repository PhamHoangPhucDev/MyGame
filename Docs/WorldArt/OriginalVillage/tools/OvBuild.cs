// GAME01 build mode (housing) UI candidate: sidebar + blueprint, construction + fast-forward, brush tools.
// Original GAME01 UI following Docs/UI/Reference/GAME01_UI_VIDEO_REFERENCE.md. Needs OvFarm.cs (UI helpers) etc.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

public static partial class Ov
{
    // 128 x 104 scaffold over a half-built house (pivot bottom centre)
    public static Px Scaffold()
    {
        var px = new Px(128, 104);
        var pl = C(0xEEE6E8); var tb = C(0x6A4030);
        px.R(10, 96, 108, 6, C(0x8C8680)); px.HL(10, 117, 96, C(0xA8A29A));
        px.R(14, 70, 100, 26, pl); px.R(14, 70, 3, 26, tb); px.R(111, 70, 3, 26, tb); px.R(14, 70, 100, 2, tb);   // walls half up
        for (int x = 34; x < 110; x += 24) px.R(x, 70, 2, 26, tb);
        // poles + planks
        for (int x = 8; x < 124; x += 22) { px.R(x, 30, 2, 70, DWoodLt); px.VL(x + 1, 30, 99, DWoodDk); }
        foreach (int y in new[] { 40, 62, 84 }) { px.R(6, y, 118, 3, DWood); px.HL(6, 123, y, DWoodLt); px.HL(6, 123, y + 2, DWoodDk); }
        for (int i = 0; i < 5; i++) { int x = 9 + i * 22; for (int k = 0; k < 20; k++) px.S(x + k, 42 + k, DWoodDk); }   // braces
        // roof frame (rafters only)
        for (int y = 0; y < 24; y++) { px.S(64 - y * 2, 16 + y, tb); px.S(64 + y * 2, 16 + y, tb); }
        px.HL(16, 112, 39, tb);
        px.Outline(DOut);
        return px;
    }

    static void Chevrons(Graphics g, int x, int y, Color c)
    {
        using (var b = new SolidBrush(c))
            for (int k = 0; k < 2; k++)
            {
                var pts = new[] { new Point(x + k * 12, y), new Point(x + k * 12 + 8, y + 8), new Point(x + k * 12, y + 16), new Point(x + k * 12 + 4, y + 16), new Point(x + k * 12 + 12, y + 8), new Point(x + k * 12 + 4, y) };
                g.FillPolygon(b, pts);
            }
    }

    static Bitmap LoadBmp(string p) { return File.Exists(p) ? new Bitmap(p) : null; }

    // kind 0: select + blueprint, 1: constructing + fast forward, 2: brush tools (path / plot / tree)
    public static void MockBuild(string projectRoot, string backdropPng, string ttf, string outPng, int kind)
    {
        string ov = Path.Combine(projectRoot, "Assets", "Resources", "World", "OriginalVillage");
        string hd = Path.Combine(projectRoot, "Assets", "Resources", "World", "HomeDistrict");
        using (var src = new Bitmap(backdropPng))
        using (var bmp = new Bitmap(480, 270, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(bmp))
        {
            g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half;
            g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
            g.DrawImage(src, new Rectangle(0, 0, 480, 270), new Rectangle(32, 0, 960, 540), GraphicsUnit.Pixel);
            var f8 = UiFont(ttf, 8f); var f6 = UiFont(ttf, 6f);
            Color green = C(0x7ED67E), gold = C(0xF2D84A), cyan = C(0x8EC8F0), white = C(0xF4F4F0), red = C(0xE04848), grey = C(0x8A92A0);
            Color plum = C(0x4A3140), card = C(0x6A4048), pb = C(0xB89AA0);
            if (kind == 0)
            {
                // cover the built house: show the foundation spot
                OText(g, "XAY DUNG [ESC]", f8, green, 240 - 56, 8);
                Panel(g, plum, pb, 6, 26, 118, 214);
                OText(g, "CHON", f8, white, 14, 34); OText(g, "X", f8, white, 110, 34);
                string[] tabs = { "CONG TRINH", "DAT", "TRANG TRI" };
                for (int i = 0; i < 3; i++) { Panel(g, i == 0 ? card : plum, pb, 10 + i * 37, 46, 36, 12); OText(g, tabs[i].Substring(0, Math.Min(5, tabs[i].Length)), f6, i == 0 ? white : grey, 13 + i * 37, 49); }
                string[] names = { "NHA GO", "CHUONG GA", "KHO THOC", "XUONG MOC" };
                string[] cost = { "GO 20 DA 10", "GO 8", "GO 15 DA 5", "GO 25 DA 15" };
                string[] files = { Path.Combine(hd, "HD_BigHouse.png"), Path.Combine(hd, "HD_Coop.png"), Path.Combine(hd, "HD_Foundation.png"), Path.Combine(hd, "HD_Foundation.png") };
                for (int i = 0; i < 4; i++)
                {
                    int y = 62 + i * 44;
                    Panel(g, card, i == 0 ? gold : pb, 10, y, 110, 40);
                    using (var ic = LoadBmp(files[i])) if (ic != null) { float s = Math.Min(36f / ic.Width, 30f / ic.Height); g.DrawImage(ic, 12 + (36 - ic.Width * s) / 2, y + 5 + (30 - ic.Height * s) / 2, ic.Width * s, ic.Height * s); }
                    OText(g, names[i], f6, white, 52, y + 6); OText(g, cost[i], f6, i == 3 ? red : cyan, 52, y + 16);
                    OText(g, i == 3 ? "CAN CAP 3" : "2 PHUT", f6, i == 3 ? red : grey, 52, y + 26);
                }
                // blueprint ghost over the yard, snapped to a 16 px grid
                int gx = 196, gy = 28, gw = 128, gh = 104;
                using (var bp = new SolidBrush(Color.FromArgb(90, 0x5E, 0xB0, 0xE8))) g.FillRectangle(bp, gx, gy + 40, gw, gh - 40);
                using (var pen = new Pen(Color.FromArgb(160, 0x8E, 0xC8, 0xF0))) for (int x = gx; x <= gx + gw; x += 16) g.DrawLine(pen, x, gy + 40, x, gy + gh);
                using (var pen = new Pen(Color.FromArgb(160, 0x8E, 0xC8, 0xF0))) for (int y = gy + 40; y <= gy + gh; y += 16) g.DrawLine(pen, gx, y, gx + gw, y);
                using (var house = LoadBmp(Path.Combine(hd, "HD_BigHouse.png"))) if (house != null) { var cm = new ColorMatrix { Matrix33 = 0.45f }; var ia = new ImageAttributes(); ia.SetColorMatrix(cm); g.DrawImage(house, new Rectangle(gx, gy, 128, 104), 0, 0, 128, 104, GraphicsUnit.Pixel, ia); }
                using (var pen = new Pen(green)) g.DrawRectangle(pen, gx, gy + 40, gw - 1, gh - 41);
                // cost tooltip at the cursor
                Panel(g, C(0x1C1F26), C(0x4A5260), gx + gw + 6, gy + 50, 92, 46);
                OText(g, "NHA GO", f6, white, gx + gw + 12, gy + 56);
                OText(g, "GO  20/32", f6, green, gx + gw + 12, gy + 67); OText(g, "DA  10/4", f6, red, gx + gw + 12, gy + 77); OText(g, "THIEU DA", f6, red, gx + gw + 12, gy + 87);
                OText(g, "DAT  E    XOAY  R    HUY  ESC", f6, gold, gx - 30, gy + gh + 8);
            }
            else if (kind == 1)
            {
                // construction site with progress + fast forward
                using (var cover = new SolidBrush(C(0x72AA82))) g.FillRectangle(cover, 180, 0, 160, 110);
                using (var sc = ToBmp(Scaffold())) g.DrawImage(sc, 196, 4, 128, 104);
                Chevrons(g, 210, 20, Color.FromArgb(220, 0xF4, 0xF4, 0xF0)); Chevrons(g, 222, 20, Color.FromArgb(140, 0xF4, 0xF4, 0xF0));
                OText(g, "2.0x TOC DO", f8, white, 244, 24);
                // progress bar over the site (no frame: track + flat fill + label above)
                OText(g, "DANG XAY  NHA GO", f6, white, 214, 112);
                using (var tr = new SolidBrush(C(0x1A1A22))) g.FillRectangle(tr, 212, 122, 96, 4);
                using (var fl = new SolidBrush(C(0xD8B040))) g.FillRectangle(fl, 212, 122, 58, 4);
                OText(g, "60%   0:48", f6, gold, 318, 120);
                Panel(g, C(0x252A33), gold, 214, 132, 92, 16); OText(g, "XONG NGAY 15 XU", f6, gold, 219, 137);
                // top banner when done (shown for reference)
                OText(g, "XAY DUNG [ESC]", f8, green, 240 - 56, 8);
            }
            else
            {
                OText(g, "XAY DUNG [ESC]", f8, green, 240 - 56, 8);
                Panel(g, plum, pb, 6, 26, 118, 214);
                OText(g, "CHON", f8, white, 14, 34); OText(g, "X", f8, white, 110, 34);
                string[] tabs = { "CONG", "DAT", "TRANG" };
                for (int i = 0; i < 3; i++) { Panel(g, i == 1 ? card : plum, pb, 10 + i * 37, 46, 36, 12); OText(g, tabs[i], f6, i == 1 ? white : grey, 13 + i * 37, 49); }
                string[] names = { "DUONG DAT", "LUONG RAU", "CO", "CAY SOI", "HOA" };
                string[] cnt = { "x99", "x6", "x99", "x2", "x7" };
                string[] files = { null, null, null, Path.Combine(ov, "OV_Tree_Leaf.png"), Path.Combine(ov, "OV_Flower_0.png") };
                Color[] sw = { C(0xD2A27A), C(0x8E6A4C), C(0x72AA82), Color.Empty, Color.Empty };
                for (int i = 0; i < 5; i++)
                {
                    int y = 62 + i * 34;
                    Panel(g, card, i == 0 ? gold : pb, 10, y, 110, 30);
                    if (files[i] != null) using (var ic = LoadBmp(files[i])) { if (ic != null) { float s = Math.Min(26f / ic.Width, 24f / ic.Height); g.DrawImage(ic, 13 + (26 - ic.Width * s) / 2, y + 3 + (24 - ic.Height * s) / 2, ic.Width * s, ic.Height * s); } }
                    else using (var b = new SolidBrush(sw[i])) g.FillRectangle(b, 15, y + 7, 16, 16);
                    OText(g, names[i], f6, white, 44, y + 7); OText(g, cnt[i], f6, cyan, 44, y + 17);
                }
                // path brush: 3 tiles painted ghost (green) + a red cell blocked by the pond
                int bx = 330, by = 186;
                for (int i = 0; i < 4; i++)
                {
                    bool bad = i == 3;
                    using (var b = new SolidBrush(Color.FromArgb(90, bad ? 0xE0 : 0xD2, bad ? 0x48 : 0xA2, bad ? 0x48 : 0x7A))) g.FillRectangle(b, bx + i * 16, by, 16, 16);
                    using (var pen = new Pen(bad ? red : green)) g.DrawRectangle(pen, bx + i * 16, by, 15, 15);
                }
                OText(g, "VE  LMB   XOA  RMB", f6, gold, bx - 10, by + 22);
                OText(g, "-3 DUONG DAT", f6, cyan, bx - 10, by - 12);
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
}

