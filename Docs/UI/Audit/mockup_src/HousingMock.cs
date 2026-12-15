// Housing UX mockups: real 1920x1080 captures + "after" edits + numbered notes + legend panel (VT323).
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

public static class HousingMock
{
    static string Src, Out, Proj;
    static PrivateFontCollection Pfc;
    static FontFamily Vt;

    static Color C(int rgb) { return Color.FromArgb(255, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255); }
    static Color C(int rgb, int a) { return Color.FromArgb(a, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255); }
    static readonly Color Plum = C(0x4A3140), PlumCard = C(0x6A4048), PB = C(0xB89AA0), PDim = C(0x6E5560);
    static readonly Color Gold = C(0xF2D84A), Cyan = C(0x8EC8F0), Green = C(0x7ED67E), Red = C(0xE04848), White = C(0xF4F4F0), Grey = C(0xA8A0B0), Ink = C(0x141018);

    // tag kinds
    const int ADD = 0, FIX = 1, DEL = 2, DONE = 3, KEEP = 4;
    static readonly string[] TagName = { "THÊM", "SỬA", "XOÁ", "ĐÃ SỬA", "GIỮ" };
    static readonly Color[] TagColor = { C(0x7ED67E), C(0xF2D84A), C(0xE04848), C(0x8EC8F0), C(0xA8A0B0) };

    class Note { public int Kind; public string Text; public Point At; public Rectangle Box; public bool Logic; }

    // ------------------------------------------------------------------ helpers

    static Bitmap Load(string name) { using (var b = new Bitmap(Path.Combine(Src, name))) return new Bitmap(b); }
    static Bitmap LoadAbs(string path) { using (var b = new Bitmap(path)) return new Bitmap(b); }

    static Graphics G(Bitmap b)
    {
        var g = Graphics.FromImage(b);
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
        g.SmoothingMode = SmoothingMode.None;
        return g;
    }

    static void Patch(Bitmap dst, Bitmap src, Rectangle r)
    {
        using (var g = G(dst)) g.DrawImage(src, r, r, GraphicsUnit.Pixel);
    }

    static void Paste(Bitmap dst, Bitmap src, Rectangle from, Rectangle to)
    {
        using (var g = G(dst)) g.DrawImage(src, to, from, GraphicsUnit.Pixel);
    }

    static Bitmap Crop(Bitmap src, Rectangle r)
    {
        var b = new Bitmap(r.Width, r.Height, PixelFormat.Format32bppArgb);
        using (var g = G(b)) g.DrawImage(src, new Rectangle(0, 0, r.Width, r.Height), r, GraphicsUnit.Pixel);
        return b;
    }

    /// <summary>dst = dst*(1-a) + src*a inside r.</summary>
    static void Blend(Bitmap dst, Bitmap src, Rectangle r, float a)
    {
        for (int y = r.Top; y < r.Bottom; y++)
            for (int x = r.Left; x < r.Right; x++)
            {
                var d = dst.GetPixel(x, y); var s = src.GetPixel(x, y);
                dst.SetPixel(x, y, Color.FromArgb(255, (int)(d.R * (1 - a) + s.R * a), (int)(d.G * (1 - a) + s.G * a), (int)(d.B * (1 - a) + s.B * a)));
            }
    }

    static Font F(float px) { return new Font(Vt, px, FontStyle.Regular, GraphicsUnit.Pixel); }

    static void Text(Graphics g, string s, float x, float y, float px, Color c, bool outline)
    {
        using (var f = F(px))
        {
            var sf = StringFormat.GenericTypographic;
            if (outline)
                using (var o = new SolidBrush(Ink))
                    for (int dx = -3; dx <= 3; dx += 3) for (int dy = -3; dy <= 3; dy += 3)
                        if (dx != 0 || dy != 0) g.DrawString(s, f, o, x + dx, y + dy, sf);
            using (var b = new SolidBrush(c)) g.DrawString(s, f, b, x, y, sf);
        }
    }

    static float TW(Graphics g, string s, float px)
    {
        using (var f = F(px)) return g.MeasureString(s, f, 4000, StringFormat.GenericTypographic).Width;
    }

    static void TextC(Graphics g, string s, float cx, float y, float px, Color c, bool outline)
    {
        Text(g, s, cx - TW(g, s, px) / 2f, y, px, c, outline);
    }

    static void Fill(Graphics g, Rectangle r, Color c) { using (var b = new SolidBrush(c)) g.FillRectangle(b, r); }

    /// <summary>Flat panel with a 1 kit px (3 px) light border, video-reference style.</summary>
    static void Panel(Graphics g, Rectangle r, Color fill, Color border)
    {
        Fill(g, r, border);
        Fill(g, new Rectangle(r.X + 3, r.Y + 3, r.Width - 6, r.Height - 6), fill);
    }

    static void Dashed(Graphics g, Rectangle r, Color c)
    {
        using (var p = new Pen(c, 4f)) { p.DashStyle = DashStyle.Dash; g.DrawRectangle(p, r); }
    }

    static void Badge(Graphics g, int n, Point at, Color c)
    {
        var r = new Rectangle(at.X - 22, at.Y - 22, 44, 44);
        using (var b = new SolidBrush(Ink)) g.FillEllipse(b, new Rectangle(r.X - 3, r.Y - 3, r.Width + 6, r.Height + 6));
        using (var b = new SolidBrush(c)) g.FillEllipse(b, r);
        TextC(g, n.ToString(), at.X, at.Y - 19, 36, Ink, false);
    }

    static void Keycap(Graphics g, string k, int x, int y, int h)
    {
        int w = Math.Max(h, (int)TW(g, k, 30) + 18);
        Panel(g, new Rectangle(x, y, w, h), C(0x2A2430), C(0xE8C860));
        TextC(g, k, x + w / 2f, y + (h - 30) / 2f - 1, 30, Gold, false);
    }

    // ------------------------------------------------------------------ sheet

    static List<string> Wrap(Graphics g, string s, float px, float width)
    {
        var lines = new List<string>(); string cur = "";
        foreach (var word in s.Split(' '))
        {
            string t = cur.Length == 0 ? word : cur + " " + word;
            if (TW(g, t, px) > width && cur.Length > 0) { lines.Add(cur); cur = word; } else cur = t;
        }
        if (cur.Length > 0) lines.Add(cur);
        return lines;
    }

    /// <summary>Screenshot + numbered markers on the left, legend on the right; saves the PNG.</summary>
    static void Sheet(Bitmap shot, string title, string sub, List<Note> notes, string file)
    {
        const int LW = 680;
        using (var sheet = new Bitmap(1920 + LW, 1080, PixelFormat.Format32bppArgb))
        using (var g = G(sheet))
        {
            g.DrawImage(shot, new Rectangle(0, 0, 1920, 1080), new Rectangle(0, 0, 1920, 1080), GraphicsUnit.Pixel);
            for (int i = 0; i < notes.Count; i++)
            {
                var n = notes[i];
                if (n.Box.Width > 0) Dashed(g, n.Box, TagColor[n.Kind]);
                Badge(g, i + 1, n.At, TagColor[n.Kind]);
            }
            // legend
            Panel(g, new Rectangle(1920, 0, LW, 1080), C(0x2C2030), PB);
            Text(g, title, 1950, 22, 48, White, false);
            Text(g, sub, 1950, 74, 30, Grey, false);
            int lx = 1950;
            for (int k = 0; k < TagName.Length; k++)
            {
                Fill(g, new Rectangle(lx, 126, 22, 22), TagColor[k]);
                Text(g, TagName[k], lx + 30, 120, 30, TagColor[k], false);
                lx += (int)TW(g, TagName[k], 30) + 62;
            }
            Fill(g, new Rectangle(1950, 162, LW - 60, 3), PDim);
            float y = 182;
            for (int i = 0; i < notes.Count; i++)
            {
                var n = notes[i];
                Badge(g, i + 1, new Point(1972, (int)y + 22), TagColor[n.Kind]);
                string tag = TagName[n.Kind] + (n.Logic ? " · CURSOR" : "");
                Text(g, tag, 2008, y, 30, TagColor[n.Kind], false);
                y += 32;
                foreach (var line in Wrap(g, n.Text, 30, LW - 100)) { Text(g, line, 2008, y, 30, White, false); y += 30; }
                y += 16;
            }
            Text(g, "Mockup ghép từ ảnh chụp game thật; chưa sửa code.", 1950, 1040, 26, Grey, false);
            sheet.Save(Path.Combine(Out, file), ImageFormat.Png);
        }
    }

    static Note N(int kind, string text, int x, int y) { return N(kind, text, x, y, Rectangle.Empty, false); }
    static Note N(int kind, string text, int x, int y, Rectangle box) { return N(kind, text, x, y, box, false); }
    static Note N(int kind, string text, int x, int y, Rectangle box, bool logic)
    {
        var n = new Note(); n.Kind = kind; n.Text = text; n.At = new Point(x, y); n.Box = box; n.Logic = logic; return n;
    }

    // ------------------------------------------------------------------ shared edits

    static readonly Rectangle RBuff = new Rectangle(296, 134, 128, 48);
    static readonly Rectangle RHouse = new Rectangle(1612, 256, 292, 80);
    static readonly Rectangle RPrompt = new Rectangle(448, 968, 784, 96);
    static readonly Rectangle RSkills = new Rectangle(1495, 620, 425, 460);
    static readonly Rectangle RUse = new Rectangle(1362, 924, 132, 130);
    static readonly Rectangle RStick = new Rectangle(28, 716, 340, 352);
    static readonly Rectangle RZone = new Rectangle(778, 20, 364, 84);

    static void NextStepChip(Bitmap b, string text)
    {
        using (var g = G(b))
        {
            var r = new Rectangle(780, 108, 360, 48);
            Panel(g, r, C(0x2B2430, 235), PB);
            TextC(g, text, 960, 113, 30, Gold, false);
        }
    }

    static void MailDot(Bitmap b)
    {
        using (var g = G(b))
        {
            var r = new Rectangle(1084, 768, 30, 30);
            using (var o = new SolidBrush(Ink)) g.FillEllipse(o, new Rectangle(r.X - 3, r.Y - 3, r.Width + 6, r.Height + 6));
            using (var br = new SolidBrush(Red)) g.FillEllipse(br, r);
            TextC(g, "!", 1099, 768, 30, White, false);
        }
    }

    static void HintPill(Bitmap b, Bitmap clean, string mode, string hint, int width)
    {
        Patch(b, clean, new Rectangle(660, 884, 600, 120));
        using (var g = G(b))
        {
            var r = new Rectangle(960 - width / 2, 896, width, 96);
            Panel(g, r, C(0x2B2430, 220), PB);
            TextC(g, mode, 960, 904, 36, Green, true);
            TextC(g, hint, 960, 944, 36, Gold, true);
        }
    }

    static void IconInUse(Bitmap b, string icon)
    {
        using (var g = G(b))
        using (var ic = LoadAbs(Path.Combine(Proj, "Assets/Resources/UI/Interact/" + icon + ".png")))
        {
            var bg = b.GetPixel(1395, 955);
            using (var br = new SolidBrush(bg)) g.FillEllipse(br, new Rectangle(1386, 946, 82, 82));
            g.DrawImage(ic, new Rectangle(1397, 957, 60, 60), new Rectangle(0, 0, ic.Width, ic.Height), GraphicsUnit.Pixel);
        }
    }

    // ------------------------------------------------------------------ mockups

    static Bitmap MobileHome(Bitmap hud, Bitmap clean)
    {
        var b = new Bitmap(hud);
        Patch(b, clean, RBuff);
        NextStepChip(b, "Việc tiếp: thu hoạch cà rốt");
        MailDot(b);
        Blend(b, clean, RSkills, 0.55f);
        return b;
    }

    static Bitmap MobileFarm(Bitmap hud, Bitmap clean, Bitmap farmUi, Bitmap shop)
    {
        var b = new Bitmap(hud);
        Patch(b, clean, RBuff);
        Patch(b, clean, RSkills);
        IconInUse(b, "IC_Sow");
        using (var g = G(b))
        {
            // prompt plate text: what the E button does here
            var inner = b.GetPixel(470, 1015);
            Fill(g, new Rectangle(480, 994, 716, 48), inner);
            Text(g, "Gieo hạt cà rốt", 534, 1000, 36, White, true);
            // selected cell on the crop row + ripe timer
            using (var p = new Pen(Gold, 6f)) g.DrawRectangle(p, new Rectangle(955, 503, 68, 66));
            TextC(g, "CHÍN SAU 1:20", 989, 452, 30, Cyan, true);
            Fill(g, new Rectangle(953, 486, 72, 12), Ink);
            Fill(g, new Rectangle(956, 489, 40, 6), Green);
            // seed picker: 5 slots of 30 kit px
            TextC(g, "HẠT CÀ RỐT  x999", 960, 790, 36, Cyan, true);
            var icons = new Rectangle[] {
                new Rectangle(978, 705, 68, 68), new Rectangle(978, 785, 68, 68), new Rectangle(978, 294, 68, 68), new Rectangle(978, 375, 68, 68), Rectangle.Empty };
            for (int i = 0; i < 5; i++)
            {
                var s = new Rectangle(960 + (i - 2) * 96 - 45, 834, 90, 90);
                Panel(g, s, C(0x1A1620), i == 0 ? Gold : PDim);
                if (icons[i].Width > 0) g.DrawImage(shop, new Rectangle(s.X + 11, s.Y + 11, 68, 68), icons[i], GraphicsUnit.Pixel);
            }
            Text(g, "<", 660, 852, 60, Gold, true);
            Text(g, ">", 1236, 852, 60, Gold, true);
        }
        // real DONG and GIEO buttons from the farm-mode capture
        Paste(b, farmUi, new Rectangle(878, 98, 166, 54), new Rectangle(878, 98, 166, 54));
        Paste(b, farmUi, new Rectangle(818, 703, 286, 76), new Rectangle(818, 703, 286, 76));
        return b;
    }

    static void PcSkillRow(Bitmap b, Bitmap hud)
    {
        var orbs = new Point[] { new Point(1556, 986), new Point(1556, 862), new Point(1617, 757), new Point(1720, 697), new Point(1842, 697) };
        string[] keys = { "1", "2", "3", "4", "5", "R" };
        using (var g = G(b))
            for (int i = 0; i < 6; i++)
            {
                var s = new Rectangle(960 + (int)((i - 2.5f) * 90) - 39, 978, 78, 78);
                Panel(g, s, C(0x1A1620), i == 5 ? Gold : PDim);
                Rectangle from = i < 5 ? new Rectangle(orbs[i].X - 34, orbs[i].Y - 34, 68, 68) : new Rectangle(1782 - 60, 922 - 60, 120, 120);
                g.DrawImage(hud, new Rectangle(s.X + 7, s.Y + 7, 64, 64), from, GraphicsUnit.Pixel);
                Text(g, keys[i], s.Right - 22, s.Bottom - 36, 36, White, true);
            }
    }

    static void PcPrompt(Bitmap b, Bitmap clean)
    {
        var plate = Crop(b, RPrompt);
        Patch(b, clean, RPrompt);
        var to = new Rectangle(960 - RPrompt.Width / 2, 860, RPrompt.Width, RPrompt.Height);
        using (var g = G(b))
        {
            g.DrawImage(plate, to, new Rectangle(0, 0, plate.Width, plate.Height), GraphicsUnit.Pixel);
            Keycap(g, "E", to.X + 34, to.Y + 30, 36);
        }
        plate.Dispose();
    }

    static Bitmap PcHome(Bitmap mobileAfter, Bitmap hud, Bitmap clean)
    {
        var b = new Bitmap(mobileAfter);
        Patch(b, clean, RStick);
        Patch(b, clean, RSkills);
        Patch(b, clean, RUse);
        PcPrompt(b, clean);
        PcSkillRow(b, hud);
        using (var g = G(b)) Keycap(g, "B", 1846, 278, 36);
        return b;
    }

    // ------------------------------------------------------------------ entry

    public static string Run(string src, string outDir, string proj)
    {
        Src = src; Out = outDir; Proj = proj;
        Pfc = new PrivateFontCollection();
        Pfc.AddFontFile(Path.Combine(proj, "Assets/Resources/Fonts/VT323-Regular.ttf"));
        Vt = Pfc.Families[0];
        Directory.CreateDirectory(Out);
        var made = new List<string>();

        var homeHud = Load("S_home_hud.png"); var homeClean = Load("S_home_clean.png");
        // The frozen capture greys out XAY DUNG (time scale 0 gates it); take the live green button from the earlier shot.
        using (var live = Load("MK_home.png")) Paste(homeHud, live, new Rectangle(1614, 258, 288, 76), new Rectangle(1614, 258, 288, 76));
        var buildHud = Load("S_build_hud.png"); var buildClean = Load("S_build_clean.png");
        var pondHud = Load("S_pond_hud.png");
        var farmUi = Load("MK_farmui.png");
        var shop = LoadAbs(Path.Combine(proj, "Docs/UI/screens_runtime/FONT_shop_16x9.png"));

        // ---- mobile 1: home
        var mHome = MobileHome(homeHud, homeClean);
        Sheet(mHome, "NHÀ Ở · MOBILE NGANG", "1/4  Bình thường · 1920×1080", new List<Note> {
            N(DONE, "Nhà đã xây: bảng nhà chỉ còn nút XÂY DỰNG to (96×26), không còn chữ viết tắt.", 1590, 296, RHouse),
            N(DONE, "Thanh gợi ý thấp và hẹp, không che cổng; câu phản hồi giữ 4 giây.", 1262, 1016, RPrompt),
            N(ADD, "Thẻ 'Việc tiếp' dưới tên khu: bước tiếp theo cho người mới (H3).", 1166, 132, new Rectangle(776, 104, 368, 56), true),
            N(DEL, "Nút BUFF là nút test: ẩn trong bản chơi thật.", 444, 158, RBuff),
            N(ADD, "Chấm đỏ trên hộp thư khi có thư mới hoặc quà chưa nhận.", 1150, 782),
            N(FIX, "Khu nhà an toàn: vòng skill và nút đánh mờ 55% để sân thoáng; chạm vẫn dùng được.", 1480, 610, RSkills),
            N(KEEP, "Nút E tròn đổi icon theo việc (vuốt ve, gieo, tưới, thu hoạch, nhặt trứng).", 1340, 900, RUse),
        }, "HOUSING_UX_MOCKUP_mobile_1_home.png");
        made.Add("mobile_1_home");

        // ---- mobile 2: build
        var mBuild = new Bitmap(buildHud);
        var chip = new Rectangle(748, 1028, 298, 50);
        Paste(mBuild, buildHud, chip, new Rectangle(748, 616, 298, 50));
        Patch(mBuild, buildClean, new Rectangle(740, 1024, 320, 56));
        Patch(mBuild, buildClean, RUse);
        HintPill(mBuild, buildClean, "XÂY DỰNG", "CHẠM / KÉO ĐỂ ĐỔI CHỖ", 520);
        Sheet(mBuild, "NHÀ Ở · MOBILE NGANG", "2/4  Chế độ Xây dựng · tab TRANG TRÍ", new List<Note> {
            N(DONE, "Sidebar plum: tab 32×26, nút XONG 44×20 có vùng chạm rộng, lọc 'TẤT CẢ', thẻ HẾT tô đỏ.", 500, 176, new Rectangle(22, 154, 456, 772)),
            N(DONE, "Thanh ✓ / ↻ / ✕ nổi ngay trên đồ đang cầm; ✓ xám và rung khi có lý do chặn.", 1070, 708, new Rectangle(746, 674, 300, 68)),
            N(FIX, "Chip lý do ('VƯỚNG ĐƯỜNG') lật lên trên thanh khi đồ ở gần mép dưới, không bị cắt.", 730, 600, new Rectangle(744, 612, 306, 58)),
            N(DEL, "Nút E tròn không dùng trong chế độ xây: ẩn cùng joystick và skill.", 1430, 900, RUse),
            N(FIX, "Dòng chế độ + gợi ý có nền plum mờ, dễ đọc trên cỏ và sương.", 1250, 944, new Rectangle(698, 892, 524, 104)),
        }, "HOUSING_UX_MOCKUP_mobile_2_build.png");
        made.Add("mobile_2_build");

        // ---- mobile 3: pond / land
        var mPond = new Bitmap(pondHud);
        Patch(mPond, buildClean, RUse);
        HintPill(mPond, buildClean, "XÂY DỰNG", "KÉO MỘT NÉT   2 NGÓN ĐỂ NHÌN", 560);
        Sheet(mPond, "NHÀ Ở · MOBILE NGANG", "3/4  Đào ao / vẽ đất · tab ĐẤT", new List<Note> {
            N(DONE, "Tab ĐẤT: 4 cọ (đường, luống, ao, cỏ) và nút hoàn tác cạnh XONG.", 500, 176, new Rectangle(22, 154, 456, 772)),
            N(DONE, "Ô đang vẽ tô đỏ khi không hợp lệ, lý do hiện ngay dưới ô.", 1160, 870, new Rectangle(846, 750, 292, 146)),
            N(DEL, "Ẩn nút E tròn trong chế độ xây.", 1430, 900, RUse),
            N(FIX, "Gợi ý thao tác có nền, không lẫn vào cổng làng.", 1270, 944, new Rectangle(678, 892, 564, 104)),
        }, "HOUSING_UX_MOCKUP_mobile_3_pond.png");
        made.Add("mobile_3_pond");

        // ---- mobile 4: farm
        var mFarm = MobileFarm(homeHud, homeClean, farmUi, shop);
        Sheet(mFarm, "NHÀ Ở · MOBILE NGANG", "4/4  Chế độ ruộng (gieo / tưới / thu hoạch)", new List<Note> {
            N(KEEP, "Khung vàng trên ô đang chọn, thời gian chín và thanh tiến độ ngay trên ô.", 1136, 470, new Rectangle(870, 444, 236, 130)),
            N(DONE, "Nút ĐÓNG thật thay cho việc chạm vào chữ 'NÔNG TRẠI'.", 1070, 124, new Rectangle(874, 94, 174, 62)),
            N(DONE, "Ô hạt 30 px, nút GIEO 96×26 cho ngón cái; < > đổi trang hạt.", 1300, 878, new Rectangle(640, 700, 640, 230)),
            N(FIX, "Nút E tròn đổi icon theo việc trên ô (IC_Sow / IC_Water / IC_Harvest).", 1428, 898, RUse),
            N(DEL, "Ẩn vòng skill và nút đánh khi ở chế độ ruộng (giống Xây dựng).", 1700, 640, RSkills),
            N(FIX, "Đứng ở luống mà gợi ý hiện 'Nền nhà': thu bán kính điểm Nền nhà để không trùm ruộng.", 430, 1000, RPrompt, true),
        }, "HOUSING_UX_MOCKUP_mobile_4_farm.png");
        made.Add("mobile_4_farm");

        // ---- PC 1: home
        var pHome = PcHome(mHome, homeHud, homeClean);
        Sheet(pHome, "NHÀ Ở · PC", "1/3  Bình thường · chuột + bàn phím", new List<Note> {
            N(FIX, "Không joystick, không vòng skill: hàng phím 1–5 + R ở giữa đáy.", 1260, 1016, new Rectangle(717, 974, 486, 86)),
            N(FIX, "Thanh gợi ý nâng lên trên hàng skill, có ô phím [E].", 1300, 904, new Rectangle(568, 856, 784, 100)),
            N(ADD, "Phím tắt [B] hiện trên nút XÂY DỰNG.", 1590, 296, RHouse),
            N(ADD, "Thẻ 'Việc tiếp' (giống mobile, H3).", 1166, 132, new Rectangle(776, 104, 368, 56), true),
            N(DEL, "Ẩn nút BUFF (test).", 444, 158, RBuff),
            N(ADD, "Chấm đỏ hộp thư.", 1150, 782),
        }, "HOUSING_UX_MOCKUP_pc_1_home.png");
        made.Add("pc_1_home");

        // ---- PC 2: build
        var pBuild = new Bitmap(mBuild);
        HintPill(pBuild, buildClean, "XÂY DỰNG [ESC]", "NHẤP / E ĐẶT   R XOAY   ESC HỦY", 640);
        using (var g = G(pBuild))
        {
            Keycap(g, "E", 782, 744, 34);
            Keycap(g, "R", 912, 744, 34);
            Keycap(g, "ESC", 980, 744, 34);
        }
        Sheet(pBuild, "NHÀ Ở · PC", "2/3  Chế độ Xây dựng", new List<Note> {
            N(KEEP, "Sidebar giữ cỡ gọn trên PC (tab 20×18); ảnh này dùng cỡ mobile để so sánh.", 500, 176, new Rectangle(22, 154, 456, 772)),
            N(ADD, "Phím tắt dưới thanh nổi: E đặt, R xoay, ESC huỷ.", 1070, 762, new Rectangle(770, 738, 290, 46)),
            N(FIX, "Gợi ý theo chuột: 'NHẤP / E ĐẶT  R XOAY  ESC HỦY', có nền.", 1300, 944, new Rectangle(638, 892, 644, 104)),
            N(DONE, "Chip lý do lật lên trên thanh.", 730, 600, new Rectangle(744, 612, 306, 58)),
            N(DEL, "PC không có nút E tròn.", 1430, 900, RUse),
        }, "HOUSING_UX_MOCKUP_pc_2_build.png");
        made.Add("pc_2_build");

        // ---- PC 3: farm
        var pFarm = new Bitmap(mFarm);
        Patch(pFarm, homeClean, RStick);
        Patch(pFarm, homeClean, RUse);
        Patch(pFarm, homeClean, new Rectangle(810, 696, 300, 90));
        Patch(pFarm, homeClean, new Rectangle(870, 90, 180, 70));
        Patch(pFarm, homeClean, new Rectangle(640, 840, 70, 90));
        Patch(pFarm, homeClean, new Rectangle(1220, 840, 70, 90));
        // Farm mode on PC: the prompt plate makes room for the seed bar; an empty cell shows its action, not a timer.
        Patch(pFarm, homeClean, RPrompt);
        Patch(pFarm, homeClean, new Rectangle(862, 440, 256, 62));
        using (var g = G(pFarm))
        {
            TextC(g, "NÔNG TRẠI [ESC]", 960, 108, 36, Green, true);
            Keycap(g, "Q", 660, 860, 40);
            Keycap(g, "R", 1222, 860, 40);
            TextC(g, "GIEO", 966, 454, 36, Gold, true);
            Keycap(g, "E", 1004, 452, 36);
        }
        Sheet(pFarm, "NHÀ Ở · PC", "3/3  Chế độ ruộng", new List<Note> {
            N(FIX, "Nhãn 'NÔNG TRẠI [ESC]' thay nút ĐÓNG (PC đóng bằng ESC).", 1150, 124, new Rectangle(760, 96, 400, 56)),
            N(FIX, "Ô trống: gợi ý 'GIEO [E]' nổi ngay trên ô thay cho nút GIEO; ô đang lớn thì hiện thời gian chín.", 1110, 470, new Rectangle(900, 444, 170, 54)),
            N(FIX, "Đổi hạt bằng Q / R (có ô phím) thay cho < >.", 600, 878, new Rectangle(650, 850, 650, 64)),
            N(DEL, "Không joystick, không nút E tròn, không vòng skill.", 200, 700, RStick),
            N(DEL, "Ẩn thanh gợi ý trong chế độ ruộng: chỗ đó dành cho ô hạt.", 430, 1000, RPrompt),
            N(KEEP, "Ô hạt 5 loại, số lượng trong ô giống mobile.", 1300, 800),
        }, "HOUSING_UX_MOCKUP_pc_3_farm.png");
        made.Add("pc_3_farm");

        return string.Join(", ", made);
    }
}
