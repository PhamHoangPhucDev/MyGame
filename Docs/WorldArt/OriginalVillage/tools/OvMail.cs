// GAME01 Home map: "VE LANG" gate sign, mailbox states, letter/gift icons, letter UI mock. Needs OvFarm.cs etc.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

public static partial class Ov
{
    // 3x5 pixel glyphs for world signs (Vietnamese accents drawn separately above)
    static readonly string[] Glyph3 = {
        "V:101101101101010", "E:111100110100111", "L:100100100100111", "A:010101111101101", "N:101111111101101", "G:011100101101011" };
    static void Glyph(Px px, char ch, int x, int y, Color c)
    {
        foreach (var g in Glyph3)
            if (g[0] == ch)
                for (int i = 0; i < 15; i++) if (g[2 + i] == '1') px.S(x + i % 3, y + i / 3, c);
    }

    // 44 x 40 sign hung between the two gate posts (pivot bottom centre, place at the posts' feet)
    public static Px GateSign()
    {
        var px = new Px(44, 40);
        // short uprights on top of the posts + crossbeam
        px.R(5, 2, 3, 9, DWoodDk); px.VL(5, 2, 10, DWood); px.R(36, 2, 3, 9, DWoodDk); px.VL(36, 2, 10, DWood);
        px.R(1, 0, 42, 3, DWood); px.HL(1, 42, 0, DWoodLt); px.HL(1, 42, 2, DWoodDk);
        // chains
        px.VL(12, 3, 6, C(0x6A5A50)); px.VL(31, 3, 6, C(0x6A5A50));
        // board
        px.R(8, 7, 28, 13, C(0xD8B47A)); px.HL(8, 35, 7, C(0xE8CC98)); px.HL(8, 35, 19, C(0xB08E5A)); px.VL(35, 8, 19, C(0xB08E5A));
        Color ink = C(0x5A3A26);
        int ty = 13;
        // "Vá»€ LÃ€NG": V á»€ _ L Ã€ N G
        Glyph(px, 'V', 10, ty, ink); Glyph(px, 'E', 14, ty, ink);
        px.S(14, ty - 2, ink); px.S(15, ty - 3, ink); px.S(16, ty - 2, ink); px.S(17, ty - 5, ink); px.S(18, ty - 4, ink);    // circumflex + grave
        Glyph(px, 'L', 20, ty, ink); Glyph(px, 'A', 24, ty, ink); px.S(24, ty - 4, ink); px.S(25, ty - 3, ink);   // grave
        Glyph(px, 'N', 28, ty, ink); Glyph(px, 'G', 32, ty, ink);
        // little arrow pointing down the path
        px.Outline(DOut);
        return px;
    }

    // 12 x 24 mailbox; flagUp = new mail (red flag raised, letter peeking)
    public static Px MailboxState(bool flagUp)
    {
        var px = new Px(12, 24);
        px.R(5, 11, 2, 12, DWoodDk);
        px.R(1, 4, 10, 7, C(0x4E7AB0)); px.HL(1, 10, 4, C(0x6E9AD0)); px.HL(1, 10, 10, C(0x34588A));
        if (flagUp) { px.R(10, 0, 1, 6, C(0x6A5A50)); px.R(11, 0, 1, 3, C(0xC8403C)); px.R(2, 3, 5, 2, C(0xF2ECDC)); px.S(4, 3, C(0xC8403C)); }
        else { px.R(9, 6, 3, 1, C(0xC8403C)); px.S(11, 7, C(0xC8403C)); }
        px.Outline(DOut);
        return px;
    }

    public static Px LetterIcon()
    {
        var px = new Px(16, 16);
        px.R(2, 4, 12, 9, C(0xF2ECDC)); px.HL(2, 13, 12, C(0xD2C8B4));
        for (int i = 0; i < 6; i++) { px.S(2 + i, 4 + i, C(0xC8BCA4)); px.S(13 - i, 4 + i, C(0xC8BCA4)); }
        px.R(7, 8, 2, 2, C(0xC8403C));
        px.Outline(DOut);
        return px;
    }

    public static Px GiftIcon()
    {
        var px = new Px(16, 16);
        px.R(3, 7, 10, 7, C(0x4E7AB0)); px.R(2, 5, 12, 3, C(0x6E9AD0)); px.VL(7, 5, 13, C(0xE8C850)); px.VL(8, 5, 13, C(0xE8C850));
        px.S(5, 3, C(0xE8C850)); px.S(6, 4, C(0xE8C850)); px.S(10, 3, C(0xE8C850)); px.S(9, 4, C(0xE8C850)); px.HL(2, 13, 13, C(0x34588A));
        px.Outline(DOut);
        return px;
    }

    // world mock around the gate (x4) + letter window mock (x2)
    public static void MockMail(string ttf, string worldOut, string uiOut)
    {
        // --- world patch 160 x 96 px: stepping stones, gate posts + sign, mailbox with "!" ---
        var o = new Px(160, 96);
        var gr = GrassRef(8);
        for (int y = 0; y < o.H; y++) for (int x = 0; x < o.W; x++) o.S(x, y, gr.G(x % 64, y % 64));
        for (int k = 0; k < 4; k++)
        {
            int sx = 80 + (k % 2 == 0 ? -6 : 6), sy = 10 + k * 22;
            for (int y = -6; y <= 6; y++) for (int x = -10; x <= 10; x++)
                if (x * x / 100.0 + y * y / 36.0 < 1) o.S(sx + x, sy + y, y < -4 ? StoneTop : (y > 4 ? StoneLow : StoneMid));
        }
        Feet(o, FlowerRow(1), 112, 80); Feet(o, Bench(), 46, 84);
        Feet(o, GatePost(), 62, 78); Feet(o, GatePost(), 98, 78); Feet(o, GateSign(), 80, 78);
        Feet(o, MailboxState(true), 108, 60); Blit(o, Emote(3), 104, 30);
        using (var bmp = ToBmp(o))
        using (var big = new Bitmap(640, 384, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(big))
        {
            g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half;
            g.DrawImage(bmp, 0, 0, 640, 384);
            g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
            var f = UiFont(ttf, 16f);
            OText(g, "DOC THU  E", f, C(0xF2D84A), 452, 150);
            big.Save(worldOut, ImageFormat.Png);
        }

        // --- letter window 480 x 270 (one game screen at 1/4), drawn over a dim backdrop ---
        using (var ui = new Bitmap(480, 270, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(ui))
        {
            g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half;
            g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
            using (var bg = ToBmp(o)) g.DrawImage(bg, new Rectangle(0, 0, 480, 270), new Rectangle(0, 0, 160, 90), GraphicsUnit.Pixel);
            using (var dim = new SolidBrush(Color.FromArgb(120, 0, 0, 0))) g.FillRectangle(dim, 0, 0, 480, 270);
            var f8 = UiFont(ttf, 8f); var f6 = UiFont(ttf, 6f);
            Color slate = C(0x1C1F26), row = C(0x252A33), border = C(0x4A5260), white = C(0xF4F4F0), cyan = C(0x8EC8F0), gold = C(0xF2D84A), green = C(0x7ED67E);
            Panel(g, slate, border, 70, 40, 340, 190);
            OText(g, "HOP THU", f8, white, 80, 48); OText(g, "X", f8, white, 396, 48);
            using (var p = new SolidBrush(border)) g.FillRectangle(p, 76, 60, 328, 1);
            // inbox list (left)
            string[] who = { "MIRA", "BRAM", "LARK" };
            for (int i = 0; i < 3; i++)
            {
                Panel(g, i == 0 ? row : slate, i == 0 ? gold : border, 78, 66 + i * 26, 92, 22);
                using (var ic = ToBmp(i == 1 ? GiftIcon() : LetterIcon())) g.DrawImage(ic, 81, 69 + i * 26, 16, 16);
                OText(g, who[i], f6, white, 102, 70 + i * 26);
                OText(g, i == 2 ? "DA DOC" : "MOI", f6, i == 2 ? C(0x8A92A0) : cyan, 102, 79 + i * 26);
            }
            // letter body (right)
            OText(g, "TU: MIRA - TIEM THUOC", f6, cyan, 180, 68);
            string[] body = { "CHAO BAN! VUON NHA BAN", "DEP QUA. TANG BAN IT HAT", "DE TRONG THEM NHE.", "", "NHIEM VU: THU HOACH 5 CA ROT", "THUONG:" };
            for (int i = 0; i < body.Length; i++) OText(g, body[i], f6, i == 4 ? gold : white, 180, 84 + i * 11);
            for (int i = 0; i < 2; i++)
            {
                Panel(g, C(0x20202A), C(0x5A5E6A), 180 + i * 26, 152, 22, 22);
                using (var ic = ToBmp(i == 0 ? Icon("carrot") : GiftIcon())) g.DrawImage(ic, 183 + i * 26, 155, 16, 16);
                OText(g, i == 0 ? "5" : "1", f6, white, 194 + i * 26, 165);
            }
            OText(g, "+20 XU", f6, gold, 236, 160);
            Panel(g, C(0x252A33), green, 300, 196, 50, 20); OText(g, "NHAN", f8, green, 309, 202);
            Panel(g, C(0x252A33), border, 354, 196, 50, 20); OText(g, "DONG", f8, white, 363, 202);
            using (var big = new Bitmap(960, 540, PixelFormat.Format32bppArgb))
            using (var g2 = Graphics.FromImage(big))
            {
                g2.InterpolationMode = InterpolationMode.NearestNeighbor; g2.PixelOffsetMode = PixelOffsetMode.Half;
                g2.DrawImage(ui, 0, 0, 960, 540);
                big.Save(uiOut, ImageFormat.Png);
            }
        }
    }

    public static void RunMail(string dir)
    {
        GateSign().Save(Path.Combine(dir, "HD_GateSign.png"));
        MailboxState(false).Save(Path.Combine(dir, "HD_Mailbox_Closed.png"));
        MailboxState(true).Save(Path.Combine(dir, "HD_Mailbox_NewMail.png"));
        LetterIcon().Save(Path.Combine(dir, "HD_Icon_Letter.png"));
        GiftIcon().Save(Path.Combine(dir, "HD_Icon_Gift.png"));
    }
}

