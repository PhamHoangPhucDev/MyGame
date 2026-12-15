// Build UX v2 mockups (GAME01 original UI, style from GAME01_UI_VIDEO_REFERENCE.md).
// Run: Add-Type -Path gen_mock.cs -ReferencedAssemblies System.Drawing; [BuxMock]::Run(projectRoot, bgDir, outDir)
// bg_9x16.png 540x960 and bg_16x9.png 960x540 are clean Play Mode captures (UI canvases hidden). 1 UI ref px = 2 image px.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

public static class BuxMock
{
    const int U = 2;
    static Graphics g;
    static Font f8;
    static string Root, Hd, Ov, Bd;

    static Color C(int rgb, int a = 255) { return Color.FromArgb(a, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255); }
    static readonly Color Plum = C(0x4A3140), Card = C(0x6A4048), CardOn = C(0x82525A), PB = C(0xB89AA0), PDim = C(0x6E5560);
    static readonly Color Gold = C(0xF2D84A), Cyan = C(0x8EC8F0), Green = C(0x7ED67E), GreenDk = C(0x3E7A3E), Red = C(0xE04848), White = C(0xF4F4F0), Grey = C(0x8A92A0), Out = C(0x141018), Note = C(0x5ED0E0);

    // ---------- primitives (ref px) ----------
    static void R(float x, float y, float w, float h, Color c) { using (var b = new SolidBrush(c)) g.FillRectangle(b, x * U, y * U, w * U, h * U); }
    static void Box(float x, float y, float w, float h, Color fill, Color border) { R(x, y, w, h, border); R(x + 1, y + 1, w - 2, h - 2, fill); }
    static void Frame(float x, float y, float w, float h, Color c) { R(x, y, w, 1, c); R(x, y + h - 1, w, 1, c); R(x, y, 1, h, c); R(x + w - 1, y, 1, h, c); }
    static int TW(string s) { return s.Length * 8; }
    static void T(string s, float x, float y, Color c)
    {
        using (var o = new SolidBrush(Out))
        using (var b = new SolidBrush(c))
        {
            var sf = StringFormat.GenericTypographic;
            for (int dx = -1; dx <= 1; dx++) for (int dy = -1; dy <= 2; dy++) if (dx != 0 || dy != 0) g.DrawString(s, f8, o, x * U + dx * 2, y * U + dy * 2, sf);
            g.DrawString(s, f8, b, x * U, y * U, sf);
        }
    }
    static void TC(string s, float cx, float y, Color c) { T(s, cx - TW(s) / 2f, y, c); }

    static readonly string[] GCheck = { "........#", ".......##", "......##.", "#....##..", "##..##...", ".####....", "..##.....", "", "" };
    static readonly string[] GCross = { "##.....##", ".##...##.", "..##.##..", "...###...", "..##.##..", ".##...##.", "##.....##", "", "" };
    static readonly string[] GTurn = { "..####...", ".#....#..", "#......#.", "#.....###", "#......#.", ".#.......", "..####...", "", "" };
    static readonly string[] GUndo = { "..#......", ".##......", "#######..", ".##....#.", "..#.....#", "........#", "...#####.", "", "" };
    static readonly string[] GMove = { "....#....", "...###...", "....#....", ".#..#..#.", "#########", ".#..#..#.", "....#....", "...###...", "....#...." };
    static readonly string[] GStore = { "....#....", "....#....", "..#.#.#..", "...###...", "#...#...#", "#.......#", "#########", "", "" };
    static readonly string[] GInfo = { "...##....", "...##....", ".........", "..###....", "...##....", "...##....", "..####...", "", "" };
    static readonly string[] GFast = { "#...#....", "##..##...", "###.###..", "########.", "###.###..", "##..##...", "#...#....", "", "" };
    static readonly string[] GBin = { "..#####..", "#########", ".#.#.#.#.", ".#.#.#.#.", ".#.#.#.#.", ".#.#.#.#.", "..#####..", "", "" };
    static readonly string[] GClock = { ".#####.", "#..#..#", "#..#..#", "#..##.#", "#.....#", ".#####.", "" };
    static readonly string[] GLock = { ".###.", "#...#", "#####", "##.##", "#####", "" };
    static readonly string[] GCoin = { ".###.", "#####", "##.##", "#####", ".###.", "" };
    static readonly string[] GAim = { "...#...", "..###..", ".#.#.#.", "###.###", ".#.#.#.", "..###..", "...#...", "" };
    static readonly string[] GUp = { "...#...", "..###..", ".#####.", "#######", "" };

    static void Glyph(string[] rows, float x, float y, Color c, int s = 1)
    {
        for (int r = 0; r < rows.Length; r++) for (int k = 0; k < rows[r].Length; k++) if (rows[r][k] == '#') R(x + k * s, y + r * s, s, s, c);
    }

    // image px helpers
    static Bitmap Load(string p) { return File.Exists(p) ? new Bitmap(p) : null; }
    static void Img(string path, float x, float y, float scale, float alpha = 1f, Color? tint = null)
    {
        using (var bmp = Load(path))
        {
            if (bmp == null) return;
            var ia = new ImageAttributes();
            float tr = tint.HasValue ? tint.Value.R / 255f : 1f, tg = tint.HasValue ? tint.Value.G / 255f : 1f, tb = tint.HasValue ? tint.Value.B / 255f : 1f;
            ia.SetColorMatrix(new ColorMatrix(new[] { new[] { tr, 0, 0, 0, 0f }, new[] { 0, tg, 0, 0, 0f }, new[] { 0, 0, tb, 0, 0f }, new[] { 0, 0, 0, alpha, 0f }, new[] { 0, 0, 0, 0, 1f } }));
            g.DrawImage(bmp, new Rectangle((int)x, (int)y, (int)(bmp.Width * scale), (int)(bmp.Height * scale)), 0, 0, bmp.Width, bmp.Height, GraphicsUnit.Pixel, ia);
        }
    }
    static Size SizeOf(string path) { using (var b = Load(path)) return b == null ? new Size(16, 16) : b.Size; }
    /// <summary>Sprite drawn bottom-centre on (fx, fy) image px, optional 1-sprite-px gold outline.</summary>
    static RectangleF Sprite(string path, float fx, float fy, float scale, float alpha = 1f, Color? tint = null, Color? outline = null)
    {
        var s = SizeOf(path);
        float w = s.Width * scale, h = s.Height * scale, x = fx - w / 2f, y = fy - h;
        if (outline.HasValue)
        {
            Silhouette(path, x, y, scale, outline.Value);
        }
        Img(path, x, y, scale, alpha, tint);
        return new RectangleF(x, y, w, h);
    }
    static void Silhouette(string path, float x, float y, float scale, Color c)
    {
        using (var b = Load(path))
        {
            if (b == null) return;
            using (var br = new SolidBrush(c))
                for (int yy = 0; yy < b.Height; yy++) for (int xx = 0; xx < b.Width; xx++)
                {
                    if (b.GetPixel(xx, yy).A < 100) continue;
                    foreach (var d in new[] { new Point(-1, 0), new Point(1, 0), new Point(0, -1), new Point(0, 1) })
                    {
                        int nx = xx + d.X, ny = yy + d.Y;
                        bool empty = nx < 0 || ny < 0 || nx >= b.Width || ny >= b.Height || b.GetPixel(nx, ny).A < 100;
                        if (empty) g.FillRectangle(br, x + nx * scale, y + ny * scale, scale, scale);
                    }
                }
        }
    }

    // ---------- widgets (ref px) ----------
    static void Btn(float x, float y, float w, float h, string[] glyph, Color fill, Color border, Color ink)
    {
        Box(x, y, w, h, fill, border);
        R(x + 1, y + h - 2, w - 2, 1, Color.FromArgb(70, 0, 0, 0));
        if (glyph != null) Glyph(glyph, x + (w - 9) / 2f, y + (h - 7) / 2f, ink);
    }
    static void Key(string k, float cx, float y)
    {
        float w = TW(k) + 6;
        Box(cx - w / 2f, y, w, 12, C(0x20202A), C(0x5A5E6A));
        TC(k, cx, y + 2, Gold);
    }
    static void Wood(float x, float y) { Img(Path.Combine(Bd, "BD_Icon_Wood.png"), x * U, y * U, 1f); }
    static void Stone(float x, float y) { Img(Path.Combine(Bd, "BD_Icon_Stone.png"), x * U, y * U, 1f); }
    static void Cost(float x, float y, int wood, int ore, int haveW, int haveO, bool showZero = false)
    {
        Wood(x, y); T(wood.ToString(), x + 9, y, wood > haveW ? Red : White);
        if (ore > 0 || showZero) { float x2 = x + 9 + TW(wood.ToString()) + 4; Stone(x2, y); T(ore.ToString(), x2 + 9, y, ore > haveO ? Red : White); }
    }

    static void GridLines(int w, int h, float unit, float ox, float oy, PointF spot, float radius, Rectangle[] holes)
    {
        float startX = ox - (float)Math.Ceiling(ox / unit) * unit, startY = oy - (float)Math.Ceiling(oy / unit) * unit;
        for (float x = startX; x < w; x += unit)
            for (float y = startY; y < h; y += unit)
            {
                float cx = x + unit / 2f, cy = y + unit / 2f;
                bool hidden = false;
                foreach (var r in holes) if (r.Contains((int)cx, (int)cy)) hidden = true;
                if (hidden) continue;
                double d = Math.Sqrt((cx - spot.X) * (cx - spot.X) + (cy - spot.Y) * (cy - spot.Y)) / unit;
                int a = d < radius ? 60 : 24;
                using (var p = new SolidBrush(Color.FromArgb(a, 255, 255, 255)))
                {
                    g.FillRectangle(p, x, y, unit, 2);
                    g.FillRectangle(p, x, y, 2, unit);
                }
            }
    }
    static void Cells(float x0, float y0, int nx, int ny, float unit, Func<int, int, bool> ok, bool outline = true)
    {
        for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++)
        {
            bool good = ok(i, j);
            using (var b = new SolidBrush(good ? C(0x7ED67E, 140) : C(0xE04848, 150))) g.FillRectangle(b, x0 + i * unit + 2, y0 + j * unit + 2, unit - 2, unit - 2);
        }
        if (!outline) return;
        bool all = true; for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++) all &= ok(i, j);
        using (var p = new Pen(all ? Green : Red, 2)) g.DrawRectangle(p, x0 + 1, y0 + 1, nx * unit - 2, ny * unit - 2);
    }
    static void Chip(string s, float cx, float y, Color ink)
    {
        float w = TW(s) + 8;
        Box(cx - w / 2f, y, w, 14, Plum, ink);
        TC(s, cx, y + 3, ink);
    }
    static void Finger(float x, float y)
    {
        using (var b = new SolidBrush(Color.FromArgb(70, 255, 255, 255))) g.FillEllipse(b, x - 22, y - 22, 44, 44);
        using (var p = new Pen(Color.FromArgb(200, 255, 255, 255), 3)) g.DrawEllipse(p, x - 22, y - 22, 44, 44);
    }
    static void Dotted(float x1, float y1, float x2, float y2, Color c)
    {
        using (var p = new Pen(c, 2) { DashPattern = new[] { 2f, 2f } }) g.DrawLine(p, x1, y1, x2, y2);
    }
    static void NoteBox(float x, float y, float w, float h, string label)
    {
        using (var p = new Pen(Note, 2) { DashPattern = new[] { 3f, 2f } }) g.DrawRectangle(p, x * U, y * U, w * U, h * U);
        if (label != null) T(label, x + 2, y + 2, Note);
    }
    static void Cursor(float x, float y)
    {
        string[] a = { "#.......", "##......", "#W#.....", "#WW#....", "#WWW#...", "#WWWW#..", "#WWWWW#.", "#WWW####", "#W#W#...", "##.#W#..", "#..#W#..", "....##.." };
        for (int r = 0; r < a.Length; r++) for (int k = 0; k < a[r].Length; k++)
        {
            if (a[r][k] == '.') continue;
            using (var b = new SolidBrush(a[r][k] == 'W' ? White : Out)) g.FillRectangle(b, x + k * 3, y + r * 3, 3, 3);
        }
    }

    static void TopBar(float x, float y, float w, bool undo)
    {
        Box(x, y, w, 20, C(0x4A3140, 235), PB);
        T("XAY DUNG", x + 5, y + 6, Green);
        float rx = x + w;
        Btn(rx - 46, y + 2, 42, 16, null, GreenDk, Green, White); TC("XONG", rx - 25, y + 6, White);
        Btn(rx - 66, y + 2, 18, 16, GUndo, undo ? Card : Plum, undo ? PB : PDim, undo ? White : Grey);
        float mx = x + 76;
        Wood(mx, y + 6); T("12", mx + 9, y + 6, White);
        Stone(mx + 30, y + 6); T("4", mx + 39, y + 6, White);
        Glyph(GCoin, mx + 54, y + 7, Gold, 1); T("999", mx + 61, y + 6, White);
    }
    static void FloatBar(float cx, float y, int wood, int ore, bool ok, bool keys, bool rotate = true)
    {
        float w = 46, x = cx - (w + 4 + 22 + 4 + 22) / 2f;
        Btn(x, y, w, 22, null, ok ? GreenDk : C(0x4A4A52), ok ? Green : Grey, White);
        Glyph(GCheck, x + 4, y + 8, ok ? White : Grey);
        Cost(x + 15, y + 7, wood, ore, ok ? 99 : 0, 99);
        float rx = x + w + 4;
        if (rotate) Btn(rx, y, 22, 22, GTurn, Card, PB, White);
        Btn(rx + (rotate ? 26 : 0), y, 22, 22, GCross, Plum, PB, C(0xF0B0B0));
        if (!keys) return;
        Key("E", x + w / 2f, y + 24);
        if (rotate) Key("R", rx + 11, y + 24);
        Key("ESC", rx + (rotate ? 26 : 0) + 11, y + 24);
    }
    struct Act { public string[] glyph; public string label, key; public Color ink; }
    /// <summary>Below the feet (y); flips above (aboveY = bottom edge) when it would pass maxY.</summary>
    static void Menu(float cx, float y, Act[] acts, bool keys, float minX, float maxX, float maxY = 9999, float aboveY = 0)
    {
        float bw = 30, gap = 4, w = acts.Length * bw + (acts.Length - 1) * gap;
        float x = Math.Max(minX, Math.Min(maxX - w, cx - w / 2f));
        float hgt = keys ? 52 : 40;
        if (y + hgt > maxY) y = aboveY - hgt;
        Box(x - 3, y - 3, w + 6, (keys ? 52 : 40) + 2, C(0x4A3140, 225), PB);
        for (int i = 0; i < acts.Length; i++)
        {
            float bx = x + i * (bw + gap);
            Btn(bx, y, bw, 22, acts[i].glyph, Card, PB, acts[i].ink);
            string l = acts[i].label;
            T(l, bx + bw / 2f - TW(l) / 2f, y + 25, White);
            if (keys) Key(acts[i].key, bx + bw / 2f, y + 36);
        }
    }

    // portrait card 60x92
    static void CardP(float x, float y, string pic, float picScale, string name1, string name2, int wood, int ore, string time, bool sel, int state)
    {
        Box(x, y, 60, 92, sel ? CardOn : Card, sel ? Gold : PB);
        if (pic != null)
        {
            var s = SizeOf(pic); float sc = Fit(s, 64f);
            float w = s.Width * sc, h = s.Height * sc;
            Img(pic, (x + 30) * U - w / 2, (y + 4) * U + (72 - h) / 2 + 2, sc, state == 2 ? 0.45f : 1f, state == 2 ? C(0x9090A0) : (Color?)null);
        }
        if (state == 2) { R(x + 48, y + 3, 9, 8, Plum); Glyph(GLock, x + 50, y + 4, Gold); }
        TC(name1, x + 30, y + 42, White);
        if (name2 != null) TC(name2, x + 30, y + 52, White);
        if (state == 2) { TC("CAP 3", x + 30, y + 66, Red); return; }
        Cost(x + 8, y + 64, wood, ore, 12, 4, true);
        if (state == 1) { R(x + 4, y + 84, 52, 3, C(0x2A2A2A)); R(x + 4, y + 84, 23, 3, C(0xD8B040)); TC("45%", x + 30, y + 75, Gold); return; }
        if (state == 3) { TC("XONG", x + 30, y + 75, Green); return; }
        Glyph(GClock, x + 12, y + 76, Cyan); T(time, x + 22, y + 76, Cyan);
    }
    // landscape card 138x44
    static void CardL(float x, float y, string pic, string name, int wood, int ore, string time, bool sel, int state, string extra = null)
    {
        Box(x, y, 138, 44, sel ? CardOn : Card, sel ? Gold : PB);
        if (pic != null)
        {
            var s = SizeOf(pic); float sc = Fit(s, 72f);
            float w = s.Width * sc, h = s.Height * sc;
            Img(pic, (x + 22) * U - w / 2, (y + 22) * U - h / 2, sc, state == 2 ? 0.45f : 1f, state == 2 ? C(0x9090A0) : (Color?)null);
        }
        if (state == 2) { R(x + 34, y + 3, 9, 8, Plum); Glyph(GLock, x + 36, y + 4, Gold); }
        T(name, x + 46, y + 5, White);
        if (extra != null) { T(extra, x + 46, y + 18, extra.StartsWith("MIEN") ? Cyan : White); return; }
        if (state == 2) { T("CAN CAP 3", x + 46, y + 18, Red); return; }
        Cost(x + 46, y + 18, wood, ore, 12, 4, true);
        if (state == 1) { R(x + 46, y + 36, 86, 3, C(0x2A2A2A)); R(x + 46, y + 36, 38, 3, C(0xD8B040)); T("45%", x + 102, y + 28, Gold); return; }
        Glyph(GClock, x + 46, y + 30, Cyan); T(time, x + 56, y + 30, Cyan);
    }
    static void Tabs(float x, float y, int sel)
    {
        string[] icons = { "BD_Tab_Buildings", "BD_Tab_Land", "BD_Tab_Decor", "BD_Tab_Remove" };
        for (int s = 0; s < 4; s++)
        {
            Box(x + s * 22, y, 20, 18, s == sel ? CardOn : Plum, s == sel ? Gold : PDim);
            Img(Path.Combine(Bd, icons[s] + ".png"), (x + s * 22 + 2) * U, (y + 1) * U, 2f, s == sel ? 1f : 0.55f);
        }
    }
    static void Hint(string s, float cx, float y) { TC(s, cx, y, Gold); }

    // ---------- mock screens ----------
    static int _h;
    static float Fit(Size s, float box) { float sc = Math.Min(box / s.Width, box / s.Height); return (float)Math.Max(0.5, Math.Floor(sc * 2) / 2); }
    static Bitmap Begin(string bg, int w, int h)
    {
        var bmp = new Bitmap(w, h + 36, PixelFormat.Format32bppArgb);
        _h = h;
        g = Graphics.FromImage(bmp);
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.SmoothingMode = SmoothingMode.None;
        g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
        using (var b = new Bitmap(bg)) g.DrawImage(b, 0, 0, w, h);
        return bmp;
    }
    static void End(Bitmap bmp, string outPath, string title)
    {
        using (var b = new SolidBrush(C(0x141018))) g.FillRectangle(b, 0, _h, bmp.Width, 36);
        T(title, 4, _h / U + 5, Note);
        g.Dispose();
        bmp.Save(outPath, ImageFormat.Png);
        bmp.Dispose();
    }

    // Portrait: one cell = 56 px, Home origin at (270, 564).
    static float PX(float lx) { return 270 + lx * 56; }
    static float PY(float ly) { return 564 - ly * 56; }

    static void Portrait1(string bg, string outPng)
    {
        var bmp = Begin(bg, 540, 960);
        string coop = Path.Combine(Hd, "HD_Coop.png");
        // ghost: coop foot 2x1 cells, x [-4,-2), y [0,1)
        float cx = PX(-3), footTop = PY(1), footBot = PY(0);
        GridLines(540, 960, 56, 270, 564, new PointF(cx, footBot - 28), 3.2f, new[] { new Rectangle(0, 0, 540, 96), new Rectangle(0, 880, 540, 80) });
        Cells(PX(-4), footTop, 2, 1, 56, (i, j) => true);
        var r = Sprite(coop, cx, footBot - 10, 3.5f, 0.6f, C(0xC8FFC8));
        // finger 1.5 cells below the foot, ghost floats above it
        Finger(cx + 6, footBot + 84);
        Dotted(cx + 6, footBot + 62, cx, footBot - 4, C(0xFFFFFF, 180));
        FloatBar(cx / U + 8, r.Top / U - 30, 2, 0, true, false);
        // safe areas
        NoteBox(0, 0, 270, 14, "TAI THO / SAFE AREA");
        NoteBox(0, 470, 270, 10, null);
        TopBar(4, 18, 262, false);
        // collapsed sheet
        Hint("KEO DO DE DOI CHO", 135, 422);
        Box(4, 436, 262, 32, Plum, PB);
        Tabs(8, 443, 0);
        Box(98, 440, 136, 24, CardOn, Gold);
        Img(coop, 101 * U, 441 * U, 1f);
        T("CHUONG GA", 122, 443, White);
        Cost(122, 453, 2, 0, 12, 4, true);
        Glyph(GClock, 172, 454, Cyan); T("20S", 181, 454, Cyan);
        Btn(240, 441, 22, 22, GUp, Card, PB, White);
        End(bmp, outPng, "9:16 MOBILE  CAM GHOST + KEO");
    }

    static void Portrait2(string bg, string outPng)
    {
        var bmp = Begin(bg, 540, 960);
        string coop = Path.Combine(Hd, "HD_Coop.png");
        float cx = PX(3.5f), footBot = PY(1);
        GridLines(540, 960, 56, 270, 564, new PointF(-999, -999), 0f, new[] { new Rectangle(0, 0, 540, 96), new Rectangle(0, 680, 540, 280) });
        var r = Sprite(coop, cx, footBot, 3.5f, 1f, null, Gold);
        // name tag above, clamped inside the safe frame
        float tx = Math.Min(266 - 52, cx / U);
        Box(tx - 52, r.Top / U - 34, 104, 30, Plum, Gold);
        TC("CHUONG GA", tx, r.Top / U - 31, White);
        T("60%", tx - 48, r.Top / U - 21, Gold); T("0:08", tx + 16, r.Top / U - 21, Cyan);
        R(tx - 48, r.Top / U - 11, 96, 3, C(0x2A2A2A)); R(tx - 48, r.Top / U - 11, 58, 3, C(0xD8B040));
        var acts = new[]
        {
            new Act { glyph = GMove, label = "DOI", ink = White },
            new Act { glyph = GTurn, label = "XOAY", ink = White },
            new Act { glyph = GBin, label = "GO", ink = C(0xF0B0B0) },
            new Act { glyph = GInfo, label = "INFO", ink = Cyan },
            new Act { glyph = GFast, label = "8", ink = Gold },
        };
        Menu(cx / U, footBot / U + 6, acts, false, 6, 264);
        Glyph(GCoin, 254, footBot / U + 32, Gold);
        TopBar(4, 18, 262, true);
        NoteBox(0, 0, 270, 14, "TAI THO / SAFE AREA");
        // expanded sheet with v2 cards
        Hint("KEO DE DOI   CHAM TRONG DE BO", 135, 326);
        Box(4, 340, 262, 128, Plum, PB);
        T("CONG TRINH", 10, 346, White);
        Tabs(160, 343, 0);
        CardP(8, 366, Path.Combine(Hd, "HD_BigHouse.png"), 0, "NHA GO", null, 3, 2, "30S", false, 0);
        CardP(72, 366, coop, 0, "CHUONG", "GA", 2, 0, "20S", false, 1);
        CardP(136, 366, Path.Combine(Hd, "HD_Foundation.png"), 0, "KHO", "THOC", 3, 1, "24S", false, 0);
        CardP(200, 366, Path.Combine(Hd, "HD_Foundation.png"), 0, "XUONG", "MOC", 4, 2, "36S", false, 2);
        NoteBox(0, 470, 270, 10, null);
        End(bmp, outPng, "9:16 MOBILE  CHON CONG TRINH");
    }

    // Landscape: one cell = 32 px, Home origin at (480, 310).
    static float LX(float lx) { return 480 + lx * 32; }
    static float LY(float ly) { return 310 - ly * 32; }

    static void SideBar(int tab, Action cards)
    {
        Box(8, 7, 150, 256, C(0x4A3140, 242), PB);
        T(tab == 0 ? "CONG TRINH" : tab == 1 ? "DAT" : "TRANG TRI", 14, 12, White);
        Btn(138, 10, 16, 14, null, Plum, PB, White); T("X", 142, 13, White);
        Tabs(14, 27, tab);
        cards();
    }

    static void Landscape1(string bg, string outPng)
    {
        var bmp = Begin(bg, 960, 540);
        GridLines(960, 540, 32, 480, 310, new PointF(LX(7), LY(3)), 4f, new[] { new Rectangle(0, 0, 330, 540), new Rectangle(330, 0, 630, 64) });
        // stroke in progress: path cells (5..8, y4) then (8, 3); (8, 2) blocked by the tree
        var cells = new[] { new Point(4, 4), new Point(5, 4), new Point(6, 4), new Point(7, 4), new Point(8, 4), new Point(8, 3) };
        foreach (var c in cells)
        {
            Img(Path.Combine(Bd, "BD_Swatch_Path.png"), LX(c.X), LY(c.Y + 1), 2f, 0.85f);
            using (var p = new Pen(Gold, 2)) g.DrawRectangle(p, LX(c.X) + 1, LY(c.Y + 1) + 1, 30, 30);
        }
        using (var b = new SolidBrush(C(0xE04848, 150))) g.FillRectangle(b, LX(8) + 2, LY(3) + 2, 30, 30);
        using (var p = new Pen(Red, 2)) g.DrawRectangle(p, LX(8) + 1, LY(3) + 1, 30, 30);
        Finger(LX(8) + 16, LY(2) + 16);
        Chip("+6 DUONG DAT", LX(8) / U - 30, LY(5) / U - 4, Gold);
        Chip("VUONG DO KHAC", LX(8) / U + 8, LY(2) / U + 20, Red);
        SideBar(1, () =>
        {
            CardL(14, 50, Path.Combine(Bd, "BD_Swatch_Path.png"), "DUONG DAT", 0, 0, null, true, 0, "MIEN PHI");
            CardL(14, 97, Path.Combine(Bd, "BD_Swatch_Plot.png"), "LUONG RAU", 0, 0, null, false, 0, "MIEN PHI");
            CardL(14, 144, Path.Combine(Hd, "HD_PondBig.png"), "DAO AO", 0, 0, null, false, 0, " ");
            Stone(60, 162); T("1 MOI O", 69, 162, White);
            CardL(14, 191, Path.Combine(Bd, "BD_Swatch_Grass.png"), "CO", 0, 0, null, false, 0, "MIEN PHI");
        });
        TopBar(166, 6, 306, true);
        Hint("KEO MOT NET  2 NGON NHIN/ZOOM", 306, 252);
        Btn(450, 240, 22, 22, GAim, Card, PB, White);
        End(bmp, outPng, "16:9 MOBILE  VE DAT + LUI");
    }

    static void Pc1(string bg, string outPng)
    {
        var bmp = Begin(bg, 960, 540);
        string coop = Path.Combine(Hd, "HD_Coop.png");
        float cx = LX(5), footTop = LY(-3), footBot = LY(-4);
        GridLines(960, 540, 32, 480, 310, new PointF(cx, footTop), 4f, new[] { new Rectangle(0, 0, 330, 540), new Rectangle(330, 0, 630, 64) });
        Cells(LX(4), footTop, 2, 1, 32, (i, j) => i == 0);
        var r = Sprite(coop, cx, footBot - 6, 2f, 0.75f, C(0xFFB0B0));
        Chip("VUONG DO KHAC", cx / U, footBot / U + 3, Red);
        FloatBar(cx / U, r.Top / U - 40, 2, 0, false, true);
        Cursor(cx + 4, footTop + 10);
        SideBar(0, () =>
        {
            CardL(14, 50, Path.Combine(Hd, "HD_BigHouse.png"), "NHA GO", 3, 2, "30S", false, 0);
            CardL(14, 97, coop, "CHUONG GA", 2, 0, "20S", true, 0);
            CardL(14, 144, Path.Combine(Hd, "HD_Foundation.png"), "KHO THOC", 3, 1, "24S", false, 0);
            CardL(14, 191, Path.Combine(Hd, "HD_Foundation.png"), "XUONG MOC", 4, 2, "36S", false, 2);
            Key("1", 148, 54); Key("2", 148, 101); Key("3", 148, 148); Key("4", 148, 195);
        });
        TopBar(166, 6, 306, false);
        Hint("E DAT  R XOAY  ESC HUY  LAN ZOOM", 316, 252);
        End(bmp, outPng, "PC  GHOST DO + LY DO + PHIM");
    }

    static void Pc2(string bg, string outPng)
    {
        var bmp = Begin(bg, 960, 540);
        string bench = Path.Combine(Ov, "OV_Bench.png");
        float fx = 639, fy = 405;
        GridLines(960, 540, 32, 480, 310, new PointF(-999, -999), 0f, new[] { new Rectangle(0, 0, 330, 540), new Rectangle(330, 0, 630, 64) });
        var r = Sprite(bench, fx, fy + 6, 2f, 1f, null, Gold);
        Box(fx / U - 20, r.Top / U - 18, 40, 14, Plum, Gold); TC("GHE", fx / U, r.Top / U - 15, White);
        var acts = new[]
        {
            new Act { glyph = GMove, label = "DOI", key = "M", ink = White },
            new Act { glyph = GTurn, label = "XOAY", key = "R", ink = White },
            new Act { glyph = GStore, label = "CAT", key = "DEL", ink = White },
            new Act { glyph = GInfo, label = "INFO", key = "I", ink = Cyan },
        };
        Menu(fx / U, fy / U + 8, acts, true, 166, 474, 268, r.Top / U - 22);
        SideBar(2, () =>
        {
            Box(14, 48, 30, 12, CardOn, Gold); T("TAT", 17, 50, White);
            Box(46, 48, 30, 12, Plum, PDim); T("CAY", 49, 50, Grey);
            Box(78, 48, 30, 12, Plum, PDim); T("RAO", 81, 50, Grey);
            Box(110, 48, 30, 12, Plum, PDim); T("VAT", 113, 50, Grey);
            CardL(14, 64, bench, "GHE", 0, 0, null, false, 0, "x0");
            CardL(14, 111, Path.Combine(Ov, "OV_Tree_Leaf.png"), "CAY LA", 0, 0, null, false, 0, "x5");
            CardL(14, 158, Path.Combine(Ov, "OV_Planter_A.png"), "CHAU HOA 1", 0, 0, null, false, 0, "x2");
            CardL(14, 205, Path.Combine(Ov, "OV_Bush_Leaf.png"), "BUI LA", 0, 0, null, false, 0, "x3");
        });
        // tooltip of the hovered card (selection stays while browsing)
        Box(162, 112, 150, 46, C(0x4A3140, 245), PB);
        T("CAY LA", 168, 118, Gold);
        T("x5 TRONG KHO", 168, 130, White);
        T("DEP +1  PHIM 2", 168, 142, Grey);
        Cursor(120 * U, 130 * U);
        TopBar(166, 6, 306, true);
        // bottom hint hidden: the menu already shows its keys
        End(bmp, outPng, "PC  CHON DECOR + MENU");
    }

    public static string Run(string projectRoot, string bgDir, string outDir)
    {
        Root = projectRoot;
        Hd = Path.Combine(projectRoot, "Assets", "Resources", "World", "HomeDistrict");
        Ov = Path.Combine(projectRoot, "Assets", "Resources", "World", "OriginalVillage");
        Bd = Path.Combine(Hd, "Build");
        var pfc = new PrivateFontCollection();
        pfc.AddFontFile(Path.Combine(projectRoot, "Assets", "Resources", "Fonts", "PressStart2P-Regular.ttf"));
        f8 = new Font(pfc.Families[0], 16f, GraphicsUnit.Pixel);
        Portrait1(Path.Combine(bgDir, "bg_9x16.png"), Path.Combine(outDir, "MOCK_9x16_place.png"));
        Portrait2(Path.Combine(bgDir, "bg_9x16.png"), Path.Combine(outDir, "MOCK_9x16_select.png"));
        Landscape1(Path.Combine(bgDir, "bg_16x9.png"), Path.Combine(outDir, "MOCK_16x9_land.png"));
        Pc1(Path.Combine(bgDir, "bg_16x9.png"), Path.Combine(outDir, "MOCK_PC_place.png"));
        Pc2(Path.Combine(bgDir, "bg_16x9.png"), Path.Combine(outDir, "MOCK_PC_select.png"));
        return "ok";
    }
}
