// Detail 4 farm/pond mockups (GAME01 original UI, same widgets as build/ux_v2/gen_mock.cs).
// Run: Add-Type -Path gen_pond.cs,gen_farm_mock.cs -ReferencedAssemblies System.Drawing; [FarmMock]::Run(projectRoot)
#pragma warning disable 169, 414, 649, 169
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

public static class FarmMock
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

    // ================= farm / pond mockups (detail 4) =================
    // 9:16 capture (bg/bg_9x16.png): 1 cell = 56 px, Home origin at (46, 515). 16:9 capture: 1 cell = 32 px, origin (416, 286).
    static float PX(float lx) { return 46 + lx * 56; }
    static float PY(float ly) { return 515 - ly * 56; }
    static float LX(float lx) { return 416 + lx * 32; }
    static float LY(float ly) { return 286 - ly * 32; }

    static readonly string[] GBrush1 = { ".......", ".#####.", ".#####.", ".#####.", ".#####.", ".#####.", "......." };
    static readonly string[] GBrush2 = { "###.###", "###.###", "###.###", ".......", "###.###", "###.###", "###.###" };
    static readonly string[] GRect = { "#######", "#.....#", "#.....#", "#.....#", "#.....#", "#.....#", "#######" };

    /// <summary>Pond layer from FarmPond at its true place: rows top-first, top row = cell ly = lyTop, left col = lx0.</summary>
    static void Pond(string[] rows, float lx0, float lyTop, Func<float, float> X, Func<float, float> Y, float unit, int frame, float alpha)
    {
        bool[] m; int w, h;
        using (var bmp = FarmPond.Render(rows, frame, 7, out m, out w, out h))
        {
            var ia = new ImageAttributes();
            ia.SetColorMatrix(new ColorMatrix(new[] { new[] { 1f, 0, 0, 0, 0 }, new[] { 0, 1f, 0, 0, 0 }, new[] { 0, 0, 1f, 0, 0 }, new[] { 0, 0, 0, alpha, 0 }, new[] { 0, 0, 0, 0, 1f } }));
            float x = X(lx0 - 1), y = Y(lyTop + 2), s = unit / 16f;
            g.DrawImage(bmp, new Rectangle((int)x, (int)y, (int)(w * s), (int)(h * s)), 0, 0, w, h, GraphicsUnit.Pixel, ia);
        }
    }

    /// <summary>Ghost cells of a dig area: thin green frame per valid cell, red fill on a blocked one, outer frame.</summary>
    static void DigGhost(float lx0, float lyTop, int nx, int ny, Func<int, int, bool> ok, Func<float, float> X, Func<float, float> Y, float unit)
    {
        for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++)
        {
            float x = X(lx0 + i), y = Y(lyTop - j + 1);
            if (ok(i, j)) { using (var p = new Pen(C(0xBFF0FF, 150), 2)) g.DrawRectangle(p, x + 2, y + 2, unit - 4, unit - 4); }
            else { using (var b = new SolidBrush(C(0xE04848, 140))) g.FillRectangle(b, x + 2, y + 2, unit - 4, unit - 4); using (var p = new Pen(Red, 2)) g.DrawRectangle(p, x + 1, y + 1, unit - 2, unit - 2); }
        }
        using (var p = new Pen(Cyan, 3) { DashPattern = new[] { 3f, 2f } }) g.DrawRectangle(p, X(lx0), Y(lyTop + 1), nx * unit, ny * unit);
    }

    /// <summary>Dig confirm bar: [check + stone cost] [x]. Cost red when short.</summary>
    static void DigBar(float cx, float y, int ore, int have, bool keys)
    {
        float w = 46, x = cx - (w + 4 + 22) / 2f;
        bool ok = ore <= have;
        Btn(x, y, w, 22, null, ok ? GreenDk : C(0x4A4A52), ok ? Green : Grey, White);
        Glyph(GCheck, x + 4, y + 8, ok ? White : Grey);
        Stone(x + 16, y + 7); T(ore.ToString(), x + 25, y + 7, ok ? White : Red);
        Btn(x + w + 4, y, 22, 22, GCross, Plum, PB, C(0xF0B0B0));
        if (!keys) return;
        Key("ENTER", x + w / 2f, y + 24);
        Key("ESC", x + w + 15, y + 24);
    }

    /// <summary>Brush-size row: 1x1, 2x2, drag rectangle. sel 0..2.</summary>
    static void BrushRow(float x, float y, int sel, bool labels)
    {
        var gl = new[] { GBrush1, GBrush2, GRect };
        string[] lab = { "1", "2X2", "KEO" };
        for (int i = 0; i < 3; i++)
        {
            float bx = x + i * (labels ? 40 : 24);
            Box(bx, y, labels ? 38 : 22, 18, i == sel ? CardOn : Plum, i == sel ? Gold : PDim);
            Glyph(gl[i], bx + 4, y + 5, i == sel ? White : Grey);
            if (labels) T(lab[i], bx + 13, y + 5, i == sel ? White : Grey);
        }
    }

    static void Toast(string s, float cx, float y, Color ink)
    {
        float w = TW(s) + 12;
        Box(cx - w / 2f, y, w, 16, C(0x4A3140, 240), ink);
        TC(s, cx, y + 4, ink);
    }

    // ---------- 1. 9:16 drag a rectangle, preview + total stones, check/cross ----------
    static void PortraitDrag(string bg, string outPng)
    {
        var bmp = Begin(bg, 540, 960);
        // area cells x 3..6, y -4..-6; (6, -4) is under the tree canopy -> skipped
        string[] rows = { "###.", "####" };
        GridLines(540, 960, 56, 46, 515, new PointF(PX(5), PY(-6)), 3.4f, new[] { new Rectangle(0, 0, 540, 96), new Rectangle(0, 860, 540, 100) });
        Pond(rows, 3, -5, PX, PY, 56, 1, 0.72f);
        DigGhost(3, -5, 4, 2, (i, j) => !(i == 3 && j == 0), PX, PY, 56);
        // start corner marker + finger on the end corner
        using (var b = new SolidBrush(Cyan)) g.FillEllipse(b, PX(3) - 6, PY(-4) - 6, 12, 12);
        Finger(PX(7) - 4, PY(-6) - 4);
        Chip("VUONG CAY", PX(7.3f) / U, PY(-4) / U - 16, Red);
        Chip("7 O", PX(4.2f) / U - 60, PY(-4) / U - 26, Cyan);
        DigBar(PX(4.2f) / U, PY(-4) / U - 30, 7, 993, false);
        NoteBox(0, 0, 270, 14, "TAI THO / SAFE AREA");
        TopBar(4, 18, 262, true);
        Hint("KEO 1 NGON = VUNG  2 NGON = NHIN", 135, 404);
        // collapsed sheet: land tab, dig card, brush row
        Box(4, 418, 262, 50, Plum, PB);
        Tabs(8, 425, 1);
        Box(98, 422, 136, 24, CardOn, Gold);
        Img(Path.Combine(Hd, "HD_PondBig.png"), 100 * U, 425 * U, 0.4f);
        T("DAO AO", 126, 424, White);
        Stone(126, 434); T("1 MOI O", 135, 434, Cyan);
        Btn(240, 423, 22, 22, GUp, Card, PB, White);
        BrushRow(8, 447, 2, true);

        NoteBox(0, 470, 270, 10, null);
        End(bmp, outPng, "9:16 MOBILE  KEO VUNG + XEM TRUOC + TONG DA");
    }

    // ---------- 2. 9:16 after the check: finished pond, undo toast ----------
    static void PortraitDone(string bg, string outPng)
    {
        var bmp = Begin(bg, 540, 960);
        string[] rows = { "###.", "####" };
        Pond(rows, 3, -5, PX, PY, 56, 2, 1f);
        NoteBox(0, 0, 270, 14, "TAI THO / SAFE AREA");
        TopBar(4, 18, 262, true);
        // undo pulses once after a dig, toast names what one tap undoes
        using (var p = new Pen(Gold, 3)) g.DrawRectangle(p, (4 + 262 - 66) * U - 2, (18 + 2) * U - 2, 18 * U + 4, 16 * U + 4);
        Toast("DA DAO 7 O  -7 DA", 135, 44, Green);
        Toast("CHAM <- DE HOAN TAC CA VUNG", 135, 62, White);
        Box(4, 418, 262, 50, Plum, PB);
        Tabs(8, 425, 1);
        Box(98, 422, 136, 24, CardOn, Gold);
        Img(Path.Combine(Hd, "HD_PondBig.png"), 100 * U, 425 * U, 0.4f);
        T("DAO AO", 126, 424, White);
        Stone(126, 434); T("1 MOI O", 135, 434, Cyan);
        Btn(240, 423, 22, 22, GUp, Card, PB, White);
        BrushRow(8, 447, 2, true);
        NoteBox(0, 470, 270, 10, null);
        End(bmp, outPng, "9:16 MOBILE  KET QUA + HOAN TAC");
    }

    // ---------- 3. 16:9 land sidebar (renamed, brush row) + 2x2 brush stroke ----------
    static void LandscapeLand(string bg, string outPng)
    {
        var bmp = Begin(bg, 960, 540);
        GridLines(960, 540, 32, 416, 286, new PointF(LX(5), LY(-6)), 4f, new[] { new Rectangle(0, 0, 330, 540), new Rectangle(330, 0, 630, 64) });
        // committed part of the stroke (already water) + 2x2 brush under the finger
        string[] rows = { "..##", "####", "####" };
        Pond(rows, 3, -4, LX, LY, 32, 0, 1f);
        float bx = LX(6), by = LY(-5);
        using (var b = new SolidBrush(C(0x8EC8F0, 90))) g.FillRectangle(b, bx, by, 64, 64);
        using (var p = new Pen(Cyan, 2)) g.DrawRectangle(p, bx + 1, by + 1, 62, 62);
        Finger(bx + 32, by + 32);
        Chip("+10 O  -10 DA", LX(5) / U, LY(-3) / U - 18, Gold);
        SideBar(1, () =>
        {
            BrushRow(14, 46, 1, true);
            CardL(14, 68, Path.Combine(Bd, "BD_Swatch_Path.png"), "DUONG DAT", 0, 0, null, false, 0, "MIEN PHI");
            CardL(14, 114, Path.Combine(Bd, "BD_Swatch_Plot.png"), "LUONG RAU", 0, 0, null, false, 0, "MIEN PHI");
            CardL(14, 160, Path.Combine(Hd, "HD_PondBig.png"), "DAO AO", 0, 0, null, true, 0, " ");
            Stone(60, 178); T("1 MOI O", 69, 178, White);
            CardL(14, 206, Path.Combine(Bd, "BD_Swatch_Grass.png"), "LAP CO", 0, 0, null, false, 0, "MIEN PHI");
        });
        TopBar(166, 6, 306, true);
        Hint("KEO MOT NET  1 NET = 1 LAN HOAN TAC", 316, 252);
        End(bmp, outPng, "16:9 MOBILE  TAB DAT + CO 2X2");
    }

    static void SideBar(int tab, Action cards)
    {
        Box(8, 7, 150, 256, C(0x4A3140, 242), PB);
        T(tab == 0 ? "CONG TRINH" : tab == 1 ? "DAT" : "TRANG TRI", 14, 12, White);
        Btn(138, 10, 16, 14, null, Plum, PB, White); T("X", 142, 13, White);
        Tabs(14, 27, tab);
        cards();
    }

    // ---------- 4. PC: the three tabs after the re-sort, drag rectangle with mouse ----------
    static void PanelAt(float ox, string title, int tab, Action cards)
    {
        Box(ox, 7, 150, 256, C(0x4A3140, 242), PB);
        T(title, ox + 6, 12, White);
        Tabs(ox + 6, 27, tab);
        cards();
    }
    static void PcTabs(string bg, string outPng)
    {
        var bmp = Begin(bg, 960, 540);
        using (var b = new SolidBrush(C(0x141018, 120))) g.FillRectangle(b, 0, 0, 960, 540);
        string coop = Path.Combine(Hd, "HD_Coop.png");
        PanelAt(6, "CONG TRINH", 0, () =>
        {
            CardL(12, 50, Path.Combine(Hd, "HD_BigHouse.png"), "NHA GO", 3, 2, "30S", false, 0);
            CardL(12, 97, coop, "CHUONG GA", 2, 0, "20S", true, 0);
            CardL(12, 144, Path.Combine(Hd, "HD_Foundation.png"), "KHO THOC", 3, 1, "24S", false, 0);
            CardL(12, 191, Path.Combine(Hd, "HD_Foundation.png"), "XUONG MOC", 4, 2, "36S", false, 2);
        });
        PanelAt(162, "DAT", 1, () =>
        {
            BrushRow(168, 46, 2, true);
            CardL(168, 68, Path.Combine(Bd, "BD_Swatch_Path.png"), "DUONG DAT", 0, 0, null, false, 0, "MIEN PHI");
            CardL(168, 114, Path.Combine(Bd, "BD_Swatch_Plot.png"), "LUONG RAU", 0, 0, null, false, 0, "MIEN PHI");
            CardL(168, 160, Path.Combine(Hd, "HD_PondBig.png"), "DAO AO", 0, 0, null, true, 0, " ");
            Stone(214, 178); T("1 MOI O", 223, 178, White);
            CardL(168, 206, Path.Combine(Bd, "BD_Swatch_Grass.png"), "LAP CO", 0, 0, null, false, 0, "MIEN PHI");
        });
        PanelAt(318, "TRANG TRI", 2, () =>
        {
            Box(324, 48, 30, 12, CardOn, Gold); T("TAT", 327, 50, White);
            Box(356, 48, 30, 12, Plum, PDim); T("CAY", 359, 50, Grey);
            Box(388, 48, 30, 12, Plum, PDim); T("RAO", 391, 50, Grey);
            Box(420, 48, 30, 12, Plum, PDim); T("VAT", 423, 50, Grey);
            CardL(324, 64, Path.Combine(Ov, "OV_Tree_Leaf.png"), "CAY LA", 0, 0, null, false, 0, "x5");
            CardL(324, 111, Path.Combine(Ov, "OV_Tree_Teal.png"), "CAY XANH", 0, 0, null, false, 0, "x2");
            CardL(324, 158, Path.Combine(Ov, "OV_Bush_Leaf.png"), "BUI LA", 0, 0, null, false, 0, "x3");
            CardL(324, 205, Path.Combine(Ov, "OV_Bench.png"), "GHE", 0, 0, null, false, 0, "x0");
        });
        Hint("KEO CHUOT = VUNG  ENTER DAO  ESC HUY  CTRL+Z LUI", 240, 252);
        End(bmp, outPng, "PC  3 TAB SAU KHI PHAN LOAI + PHIM");
    }

    public static string Run(string projectRoot)
    {
        Hd = Path.Combine(projectRoot, "Assets", "Resources", "World", "HomeDistrict");
        Ov = Path.Combine(projectRoot, "Assets", "Resources", "World", "OriginalVillage");
        Bd = Path.Combine(Hd, "Build");
        string farm = Path.Combine(projectRoot, "Docs", "WorldArt", "HomeDistrict", "farm");
        string bgDir = Path.Combine(farm, "tools", "bg");
        var pfc = new PrivateFontCollection();
        pfc.AddFontFile(Path.Combine(projectRoot, "Assets", "Resources", "Fonts", "PressStart2P-Regular.ttf"));
        f8 = new Font(pfc.Families[0], 16f, GraphicsUnit.Pixel);
        PortraitDrag(Path.Combine(bgDir, "bg_9x16.png"), Path.Combine(farm, "MOCK_FARM_9x16_drag.png"));
        PortraitDone(Path.Combine(bgDir, "bg_9x16.png"), Path.Combine(farm, "MOCK_FARM_9x16_done.png"));
        LandscapeLand(Path.Combine(bgDir, "bg_16x9.png"), Path.Combine(farm, "MOCK_FARM_16x9_land.png"));
        PcTabs(Path.Combine(bgDir, "bg_16x9.png"), Path.Combine(farm, "MOCK_FARM_PC_tabs.png"));
        return "ok";
    }
}
