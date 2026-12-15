// GAME01 dug-pond art v2 (Home tab DAT, brush DAO AO). Original art, clip palette, matches the approved ground v2.
// The pond is not a tile sheet any more: the same water vertices HomeLand stores are rasterised per pixel
// (marching-squares field -> low-frequency warp -> rounded corners), then shaded like the approved raised turf.
// This file is both the preview generator and the reference algorithm for the Unity port (HomeDistrict.BakePond).
// Run (PowerShell, project root):
//   Add-Type -Path "Docs\WorldArt\HomeDistrict\farm\tools\gen_pond.cs" -ReferencedAssemblies System.Drawing
//   [FarmPond]::Run((Get-Location).Path)
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

public static class FarmPond
{
    static Color C(int rgb, int a = 255) { return Color.FromArgb(a, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255); }

    // ---- palette (from BakeGround / OvDeco / OvRef so the pond sits on the approved grass) ----
    public static readonly Color EgDark = C(0x507868), EgMid = C(0x608878);           // grass edge band (BakeGround)
    public static readonly Color Face1 = C(0x9A6E48), Face2 = C(0x7E5A3A), FaceDk = C(0x5E4230); // earth bank (raised-turf colours)
    public static readonly Color WShallow = C(0x6AA8BE), WMid = C(0x5E9AB4), WDeep = C(0x4C86A0), WDeepest = C(0x427894), WShade = C(0x3E6A84);
    public static readonly Color Foam = C(0x8CC0D4), FoamHi = C(0xD6EEF4);
    public static readonly Color Stone = C(0x9A948C), StoneLt = C(0xB2ACA4), StoneDk = C(0x6E6862), Out = C(0x3A2A26);
    public static readonly Color[] Leaf = { C(0xB0D07A), C(0x98C26A), C(0x7EAE5A), C(0x5E9050), C(0x46765A) };
    public static readonly Color FlPink = C(0xE08AA8), FlWhite = C(0xEEEAD8), FlYellow = C(0xE8C850), Cattail = C(0x7A4A30);

    static readonly int[] Bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
    static int Hash(int x, int y, int s) { unchecked { int h = x * 374761393 + y * 668265263 + s * 982451653; h = (h ^ (h >> 13)) * 1274126177; return (h ^ (h >> 16)) & 0x7fffffff; } }
    static double Smooth(double t) { return t * t * (3 - 2 * t); }
    /// <summary>Value noise in [0,1], cell size in px (same idea as HomeDistrict.Noise).</summary>
    static double Noise(int x, int y, int size, int seed)
    {
        int x0 = (int)Math.Floor((double)x / size), y0 = (int)Math.Floor((double)y / size);
        double fx = Smooth((x - x0 * size) / (double)size), fy = Smooth((y - y0 * size) / (double)size);
        Func<int, int, double> v = (a, b) => (Hash(a, b, seed) % 1000) / 999.0;
        double top = v(x0, y0) + (v(x0 + 1, y0) - v(x0, y0)) * fx, bot = v(x0, y0 + 1) + (v(x0 + 1, y0 + 1) - v(x0, y0 + 1)) * fx;
        return top + (bot - top) * fy;
    }

    static bool[] Morph(bool[] m, int w, int h, int r, bool grow)
    {
        var o = new bool[m.Length];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            bool hit = !grow;
            for (int dy = -r; dy <= r && hit != grow; dy++) for (int dx = -r; dx <= r; dx++)
            {
                if (dx * dx + dy * dy > r * r + r) continue;
                int xx = x + dx, yy = y + dy;
                bool v = xx >= 0 && yy >= 0 && xx < w && yy < h && m[yy * w + xx];
                if (grow && v) { hit = true; break; }
                if (!grow && !v) { hit = false; break; }
            }
            o[y * w + x] = hit;
        }
        return o;
    }

    /// <summary>
    /// Water mask at 16 px per unit for dug cells given as ASCII rows ('#' = dug cell, top row first).
    /// Pixel grid has a 1-cell margin on every side. Image rows go down.
    /// </summary>
    public static bool[] Mask(string[] rows, out int w, out int h, out int cw, out int ch, int seed = 7)
    {
        ch = rows.Length + 2; cw = 0; foreach (var r in rows) cw = Math.Max(cw, r.Length); cw += 2;
        w = cw * 16; h = ch * 16;
        var vert = new bool[(cw + 1) * (ch + 1)];
        for (int j = 0; j < rows.Length; j++) for (int i = 0; i < rows[j].Length; i++)
            if (rows[j][i] == '#') for (int a = 0; a <= 1; a++) for (int b = 0; b <= 1; b++) vert[(j + 1 + b) * (cw + 1) + (i + 1 + a)] = true;
        int W = w, H = h, CW = cw;
        Func<double, double, double> field = (u, v) =>
        {
            int i = (int)Math.Floor(u), j = (int)Math.Floor(v);
            if (i < 0 || j < 0 || i >= CW || j >= H / 16) return 0;
            double fu = u - i, fv = v - j;
            Func<int, int, double> V = (a, b) => vert[(j + b) * (CW + 1) + (i + a)] ? 1 : 0;
            double top = V(0, 0) + (V(1, 0) - V(0, 0)) * fu, bot = V(0, 1) + (V(1, 1) - V(0, 1)) * fu;
            return top + (bot - top) * fv;
        };
        var m = new bool[w * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            // warp by low-frequency noise so the shore never follows the 16 px cells (same trick as ground v2)
            double wx = x + (Noise(x, y, 22, seed + 1) - 0.5) * 8 + (Noise(x, y, 6, seed + 3) - 0.5) * 1.5;
            double wy = y + (Noise(x, y, 22, seed + 2) - 0.5) * 8 + (Noise(x, y, 6, seed + 4) - 0.5) * 1.5;
            m[y * w + x] = field((wx + 0.5) / 16.0, (wy + 0.5) / 16.0) >= 0.5;
        }
        m = Morph(Morph(m, w, h, 5, true), w, h, 5, false);   // closing: round inner corners
        m = Morph(Morph(m, w, h, 6, false), w, h, 6, true);   // opening: round outer corners
        return m;
    }

    /// <summary>Chamfer distance (px) from each water pixel to the nearest dry pixel.</summary>
    static int[] Depth(bool[] m, int w, int h)
    {
        var d = new int[m.Length];
        for (int i = 0; i < d.Length; i++) d[i] = m[i] ? 9999 : 0;
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int i = y * w + x; if (d[i] == 0) continue;
            if (x > 0) d[i] = Math.Min(d[i], d[i - 1] + 2); else d[i] = 2;
            if (y > 0) d[i] = Math.Min(d[i], d[i - w] + 2); else d[i] = 2;
            if (x > 0 && y > 0) d[i] = Math.Min(d[i], d[i - w - 1] + 3);
            if (x < w - 1 && y > 0) d[i] = Math.Min(d[i], d[i - w + 1] + 3);
        }
        for (int y = h - 1; y >= 0; y--) for (int x = w - 1; x >= 0; x--)
        {
            int i = y * w + x; if (d[i] == 0) continue;
            if (x < w - 1) d[i] = Math.Min(d[i], d[i + 1] + 2); else d[i] = 2;
            if (y < h - 1) d[i] = Math.Min(d[i], d[i + w] + 2); else d[i] = 2;
            if (x < w - 1 && y < h - 1) d[i] = Math.Min(d[i], d[i + w + 1] + 3);
            if (x > 0 && y < h - 1) d[i] = Math.Min(d[i], d[i + w - 1] + 3);
        }
        for (int i = 0; i < d.Length; i++) d[i] /= 2;
        return d;
    }

    /// <summary>Pond layer (transparent where dry, so it sits on the baked ground). frame 0..3 animates the glints.</summary>
    public static Bitmap Render(string[] rows, int frame, int seed, out bool[] mask, out int w, out int h)
    {
        int cw, ch;
        mask = Mask(rows, out w, out h, out cw, out ch, seed);
        var m = mask; int W = w, H = h;
        Func<int, int, bool> M = (x, y) => x >= 0 && y >= 0 && x < W && y < H && m[y * W + x];
        var d = Depth(m, w, h);
        var px = new Color[w * h];
        for (int i = 0; i < px.Length; i++) px[i] = Color.Transparent;

        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int i = y * w + x;
            if (!m[i])
            {
                // grass edge band hugging the shore (1-2 px), like the sand edge of ground v2
                bool n1 = M(x - 1, y) || M(x + 1, y) || M(x, y - 1) || M(x, y + 1);
                bool n2 = !n1 && (M(x - 2, y) || M(x + 2, y) || M(x, y + 2) || M(x, y - 2));
                if (n1) px[i] = EgDark; else if (n2 && Hash(x, y, seed) % 3 != 0) px[i] = EgMid;
                continue;
            }
            // far (top) bank: earth face 3 px, waterline, shadow band under it
            int up = 0; while (up < 8 && M(x, y - up - 1)) up++;
            Color c;
            if (up == 0) c = Face1;
            else if (up == 1) c = Face2;
            else if (up == 2) c = FaceDk;
            else if (up <= 4) c = WShade;
            else
            {
                int dd = d[i];
                double t = Math.Min(1.0, (dd - 1) / 14.0) + (Noise(x, y, 12, seed + 9) - 0.5) * 0.35 + (Bayer[(y & 3) * 4 + (x & 3)] / 16.0 - 0.5) * 0.18;
                c = t < 0.22 ? WShallow : t < 0.66 ? WMid : t < 0.92 ? WDeep : WDeepest;
            }
            // left/right banks: 1 px darker earth, near (bottom) bank: 1 px wet lip + foam line
            bool bottom = !M(x, y + 1);
            if (up > 2 && (!M(x - 1, y) || !M(x + 1, y))) c = Face2;
            if (up > 2 && bottom) c = Foam;
            else if (up > 2 && !M(x, y + 2) && Hash(x, y, seed + 5) % 4 != 0) c = WShallow;
            px[i] = c;
        }

        // animated glints: 2-4 per deep cell pocket, phase from hash, 4 frames (stretch -> full -> shrink -> off)
        for (int gy = 6; gy < h; gy += 15) for (int gx = 5; gx < w; gx += 23)
        {
            int ox = gx + Hash(gx, gy, seed + 11) % 7, oy = gy + Hash(gx, gy, seed + 12) % 5;
            if (!M(ox, oy) || d[oy * w + ox] < 5) continue;
            int ph = (frame + Hash(gx, gy, seed + 13)) % 4;
            int len = ph == 0 ? 2 : ph == 1 ? 4 : ph == 2 ? 3 : 0;
            for (int k = 0; k < len; k++) if (M(ox + k, oy)) px[oy * w + ox + k] = k == 1 && ph == 1 ? FoamHi : Foam;
            if (ph == 1 && M(ox + 1, oy - 1)) px[(oy - 1) * w + ox + 1] = Foam;
        }

        Action<int, int, Color> S = (x, y, col) => { if (x >= 0 && y >= 0 && x < W && y < H) px[y * W + x] = col; };
        // lily pads on open water, picked by hash per dug cell (about 1 in 3 cells, never on the shade band)
        for (int j = 0; j < ch; j++) for (int ii = 0; ii < cw; ii++)
        {
            int cx = ii * 16 + 4 + Hash(ii, j, seed + 21) % 8, cy = j * 16 + 5 + Hash(ii, j, seed + 22) % 7;
            if (Hash(ii / 2, j / 2, seed + 20) % 3 != 0 || Hash(ii, j, seed + 25) % 2 != 0) continue;
            if (!M(cx, cy) || d[cy * w + cx] < 5 || !M(cx, cy - 6)) continue;
            for (int y = -2; y <= 2; y++) for (int x = -3; x <= 3; x++)
                if (x * x / 9.0 + y * y / 4.0 <= 1 && !(x == 1 && y < 0)) S(cx + x, cy + y, y >= 1 ? Leaf[3] : (x < 0 ? Leaf[1] : Leaf[2]));
            S(cx - 3, cy + 1, Leaf[4]); S(cx + 3, cy + 1, Leaf[4]);
            if (Hash(ii, j, seed + 23) % 2 == 0) { var fl = Hash(ii, j, seed + 24) % 2 == 0 ? FlPink : FlWhite; S(cx - 1, cy - 1, fl); S(cx, cy - 2, fl); S(cx + 1, cy - 1, fl); S(cx, cy - 1, FlYellow); }
        }
        // reeds / cattails: clumps standing on the grass just outside the left, right and far shore
        // one clump per 20 px run of the far / side shore: 3-5 blades, the tallest ones carry a cattail head
        var used = new HashSet<int>();
        for (int y = 2; y < h - 2; y++) for (int x = 2; x < w - 2; x++)
        {
            bool shore = !M(x, y) && (M(x, y + 1) || ((M(x + 1, y) || M(x - 1, y)) && M(x, y + 4)));
            if (!shore) continue;
            int key = (y / 20) * 1000 + x / 20;
            if (used.Contains(key) || Hash(x / 20, y / 20, seed + 30) % 3 != 0 || Hash(x, y, seed + 33) % 6 != 0) continue;
            used.Add(key);
            int n = 3 + Hash(x, y, seed + 34) % 3;
            for (int b = 0; b < n; b++)
            {
                int bx = x - n + b * 2, hgt = 5 + Hash(bx, y, seed + 31) % 5, lean = b < n / 2 ? -1 : 1;
                for (int k = 0; k < hgt; k++) S(bx + (k > hgt - 3 ? lean : 0), y + 1 - k, k < 2 ? Leaf[4] : (b % 2 == 0 ? Leaf[3] : Leaf[2]));
                if (hgt >= 8 && Hash(bx, y, seed + 32) % 2 == 0) { S(bx, y + 1 - hgt, Cattail); S(bx, y + 2 - hgt, Cattail); S(bx, y + 3 - hgt, Cattail); }
            }
        }
        // stones half sunk in the near / side shore: 6x4 with light top, dark base and the soft prop outline
        used.Clear();
        for (int y = 2; y < h - 2; y++) for (int x = 3; x < w - 6; x++)
        {
            if (!M(x, y) || M(x, y + 1)) continue;                       // last water pixel of the near shore
            int key = (y / 24) * 1000 + x / 24;
            if (used.Contains(key) || Hash(x / 24, y / 24, seed + 40) % 2 != 0 || Hash(x, y, seed + 41) % 5 != 0) continue;
            used.Add(key);
            int sw = 5 + Hash(x, y, seed + 42) % 3;
            for (int yy = 0; yy < 4; yy++) for (int xx = 0; xx < sw; xx++)
            {
                if ((yy == 0 || yy == 3) && (xx == 0 || xx == sw - 1)) continue;
                S(x + xx, y - 2 + yy, yy == 0 ? StoneLt : yy == 3 ? StoneDk : Stone);
            }
            for (int xx = 1; xx < sw - 1; xx++) S(x + xx, y + 2, Out);
            S(x + 1, y - 1, StoneLt);
            if (Hash(x, y, seed + 43) % 2 == 0) { S(x + sw, y + 1, Stone); S(x + sw + 1, y + 1, StoneDk); S(x + sw, y + 2, Out); }
        }

        var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) bmp.SetPixel(x, y, px[y * w + x]);
        return bmp;
    }

    // ---------- preview board ----------
    static Bitmap Tile(string path, int w, int h)
    {
        var b = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (var t = new Bitmap(path)) using (var g = Graphics.FromImage(b))
            for (int y = 0; y < h; y += t.Height) for (int x = 0; x < w; x += t.Width) g.DrawImage(t, x, y, t.Width, t.Height);
        return b;
    }

    /// <summary>Current look: marching-squares tiles from PD_WaterTiles (sheet cell = corner mask).</summary>
    static Bitmap OldPond(string sheet, string[] rows, int w, int h)
    {
        int cw = w / 16, ch = h / 16;
        var vert = new bool[(cw + 1) * (ch + 1)];
        for (int j = 0; j < rows.Length; j++) for (int i = 0; i < rows[j].Length; i++)
            if (rows[j][i] == '#') for (int a = 0; a <= 1; a++) for (int b = 0; b <= 1; b++) vert[(j + 1 + b) * (cw + 1) + (i + 1 + a)] = true;
        var o = new Bitmap(w + 16, h + 16, PixelFormat.Format32bppArgb);
        using (var s = new Bitmap(sheet)) using (var g = Graphics.FromImage(o))
        {
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            // tile of cell (i, j) spans vertices (i..i+1, j..j+1); mask 1 TL, 2 TR, 4 BR, 8 BL
            for (int j = -1; j < ch; j++) for (int i = -1; i < cw; i++)
            {
                Func<int, int, bool> V = (a, b) => a >= 0 && b >= 0 && a <= cw && b <= ch && vert[b * (cw + 1) + a];
                int mk = (V(i, j) ? 1 : 0) | (V(i + 1, j) ? 2 : 0) | (V(i + 1, j + 1) ? 4 : 0) | (V(i, j + 1) ? 8 : 0);
                if (mk == 0) continue;
                // tiles are centred on cells: vertex (i, j) sits at the cell centre, so shift by half a cell
                g.DrawImage(s, new Rectangle(i * 16 + 8 + 8, j * 16 + 8 + 8, 16, 16), (mk % 4) * 16, (mk / 4) * 16, 16, 16, GraphicsUnit.Pixel);
            }
        }
        return o;
    }

    static void Put(Graphics g, Image im, int x, int y, int s) { g.DrawImage(im, new Rectangle(x, y, im.Width * s, im.Height * s), 0, 0, im.Width, im.Height, GraphicsUnit.Pixel); }

    public static string Run(string root)
    {
        string hd = Path.Combine(root, "Assets", "Resources", "World", "HomeDistrict");
        string ov = Path.Combine(root, "Assets", "Resources", "World", "OriginalVillage");
        string outDir = Path.Combine(root, "Docs", "WorldArt", "HomeDistrict", "farm");
        // the shape used for the "before" capture, a bigger dragged rectangle with a bite, and a 2x2-brush blob
        string[] shapeA = { ".##.", "###.", "####", ".##." };
        string[] shapeB = { "######", "######", "######", "###..." };
        string[] shapeC = { "..##....", ".####...", "########", ".#######", "...###.." };
        var shapes = new[] { shapeA, shapeB, shapeC };
        const int S = 4;
        int boardW = 1680, boardH = 1020;
        using (var board = new Bitmap(boardW, boardH, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(board))
        {
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            g.Clear(C(0x141018));
            using (var grass = Tile(Path.Combine(ov, "OV_Grass.png"), boardW / S, (boardH - 40) / S)) Put(g, grass, 0, 40, S);
            var font = new Font("Consolas", 18f, FontStyle.Bold, GraphicsUnit.Pixel);
            Action<string, int, int> Label = (s, x, y) => { g.FillRectangle(new SolidBrush(C(0x141018, 220)), x - 4, y - 2, s.Length * 10 + 10, 26); g.DrawString(s, font, Brushes.White, x, y); };
            Label("DUG POND v2 (x4)  -  left: now (PD_WaterTiles)   middle: new   right: decor pond HD_PondBig (target look)", 8, 8);
            // row 1: shape A old vs new + PondBig
            int w, h; bool[] mk;
            using (var nw = Render(shapeA, 1, 7, out mk, out w, out h))
            using (var old = OldPond(Path.Combine(hd, "Garden", "PD_WaterTiles.png"), shapeA, w, h))
            using (var big = new Bitmap(Path.Combine(hd, "HD_PondBig.png")))
            {
                Put(g, old, 20, 70, S); Label("NOW", 30, 74);
                Put(g, nw, 20 + old.Width * S + 30, 70, S); Label("NEW", 40 + old.Width * S + 30, 74);
                Put(g, big, 20 + old.Width * S + 60 + nw.Width * S, 80, S); Label("HD_PondBig", 30 + old.Width * S + 60 + nw.Width * S, 74);
            }
            // row 2: rectangle drag (shape B) and 2x2 brush blob (shape C), frames 0 and 2 to show the glint animation
            using (var b0 = Render(shapeB, 0, 3, out mk, out w, out h)) { Put(g, b0, 20, 520, S); Label("NEW: 6x4 drag, frame 0", 30, 524); }
            using (var c2 = Render(shapeC, 2, 5, out mk, out w, out h)) { Put(g, c2, 20 + 8 * 16 * S + 40, 520, S); Label("NEW: 2x2 brush blob, frame 2", 30 + 8 * 16 * S + 40, 524); }
            board.Save(Path.Combine(outDir, "FARM_POND_v2_compare_x4.png"), ImageFormat.Png);
        }
        // glint animation strip of shape A (4 frames, x4) for review
        int ww, hh; bool[] m2;
        using (var f0 = Render(shapeA, 0, 7, out m2, out ww, out hh))
        using (var strip = new Bitmap(ww * 4 * 3 + 30, hh * 3, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(strip))
        {
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            using (var grass = Tile(Path.Combine(ov, "OV_Grass.png"), strip.Width / 3, hh)) Put(g, grass, 0, 0, 3);
            for (int f = 0; f < 4; f++) using (var fr = Render(shapeA, f, 7, out m2, out ww, out hh)) Put(g, fr, f * (ww * 3 + 10), 0, 3);
            strip.Save(Path.Combine(outDir, "FARM_POND_v2_glint_frames_x3.png"), ImageFormat.Png);
        }
        return "ok";
    }
}
