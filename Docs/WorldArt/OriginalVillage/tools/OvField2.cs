// GAME01 home ground v2, matched to the owner's reference screenshot: no outline/scallops. Grass meets sand on an
// almost straight line; on the grass side a cool dark band (#507868 / #608878) sits against the sand and breaks up
// into short dark blade strokes running perpendicular to the edge. Sand is flat. Plot colours sampled too.
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    static readonly Color EgDark = C(0x507868), EgMid = C(0x608878), EgMid2 = C(0x609078), EgSoft = C(0x68A080);
    static readonly Color G2Base = C(0x72AA82), GrStroke = C(0x7AB28A);
    static readonly Color SdBase = C(0xD2A27A), SdSpeck = C(0xC08E68);
    static readonly Color Pl2Out = C(0x341408), Pl2In = C(0x6A3A12), Pl2Fill = C(0x925A1E), Pl2Fill2 = C(0x8A5624), Pl2Hi = C(0x9A6238);

    static Color Grass2(int x, int y)
    {
        int h = Hash(x / 6, y / 5, 201) % 11;
        int bx = x % 6, by = y % 5;
        if (h == 0 && (by == 1 || by == 2) && bx == 2) return GrStroke;          // faint 2 px blade
        if (h == 1 && by == 2 && (bx == 1 || bx == 3)) return GrStroke;
        return G2Base;
    }

    public static Px FieldGround2(int W, int H, Func<int, int, bool> dirt0)
    {
        var sand = RoundMask(dirt0, W, H, 10);
        // tiny 1-2 px unevenness along the boundary: nudge sand pixels next to grass
        var s2 = (bool[])sand.Clone();
        for (int y = 1; y < H - 1; y++) for (int x = 1; x < W - 1; x++)
        {
            int i = y * W + x; if (!sand[i]) continue;
            bool edge = !sand[i - 1] || !sand[i + 1] || !sand[i - W] || !sand[i + W];
            if (edge && Hash(x / 2, y / 2, 211) % 3 == 0) s2[i] = false;                // grass bites 1 px in here and there
        }
        sand = s2;
        Func<int, int, bool> S = (x, y) => x >= 0 && y >= 0 && x < W && y < H && sand[y * W + x];
        var o = new Px(W, H);
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            if (S(x, y))
            {
                Color c = SdBase;
                if (Hash(x, y, 221) % 61 == 0) c = SdSpeck;
                o.S(x, y, c);
                continue;
            }
            // distance to sand along the column (vertical) and along the row (horizontal), up to 9 px
            int dv = 99, dh = 99;
            for (int k = 1; k <= 9; k++) { if (S(x, y + k) || S(x, y - k)) { dv = k; break; } }
            for (int k = 1; k <= 9; k++) { if (S(x + k, y) || S(x - k, y)) { dh = k; break; } }
            int d = Math.Min(dv, dh);
            Color col = Grass2(x, y);
            if (d <= 9)
            {
                // thin band (2 px) + sparse, irregular blade strokes (about 1 column in 3), lengths 1..6
                int line = dv <= dh ? x : y;
                int hs = Hash(line, dv <= dh ? 1 : 2, 231);
                bool stroke = hs % 3 == 0 || (hs % 7 == 1 && Hash(line + 1, 4, 231) % 2 == 0);
                int len = 3 + hs % 4 + (hs % 11 == 0 ? 2 : 0);                           // 3..8 from the sand
                if (d == 1) col = EgDark;                                                 // 1 px dark line on the sand
                else if (d == 2) col = (Hash(x, y, 235) % 4 == 0) ? EgSoft : EgMid;      // broken mid line
                else if (stroke && d <= len) col = d <= len - 1 ? EgMid : EgSoft;        // a blade, lighter tip
                else if (d == 3 && Hash(x, y, 237) % 3 == 0) col = EgSoft;               // a few soft pixels
            }
            o.S(x, y, col);
        }
        // raised turf (light from the top-left), clean straight bands:
        //  sand right under grass: 2 px earth face, then a 2 px soft shadow; sand right of grass: 1 px shadow;
        //  grass right under sand (north-facing): its first grass row gets a 1 px light line.
        var face1 = C(0x9A6E48); var face2 = C(0x7E5A3A); var lit = C(0x86BE96);
        var r = new Px(W, H);
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) r.P[x, y] = o.P[x, y];
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            bool sd = S(x, y);
            if (!sd)
            {
                if (S(x, y - 1) && !S(x, y + 1)) r.S(x, y, lit);                     // grass top facing the sun
                continue;
            }
            Color c = o.G(x, y);
            if (!S(x, y - 1)) { r.S(x, y, face1); continue; }
            if (!S(x, y - 2)) { r.S(x, y, face2); continue; }
            if (!S(x, y - 3)) { r.S(x, y, Color.FromArgb(255, c.R * 80 / 100, c.G * 78 / 100, c.B * 76 / 100)); continue; }
            if (!S(x, y - 4)) { r.S(x, y, Color.FromArgb(255, c.R * 90 / 100, c.G * 89 / 100, c.B * 88 / 100)); continue; }
            if (!S(x - 1, y)) { r.S(x, y, Color.FromArgb(255, c.R * 84 / 100, c.G * 82 / 100, c.B * 80 / 100)); continue; }
        }
        return r;
    }

    // tilled plot: rounded rect, soft dark-brown outline, horizontal ridges (lit top, body, shaded side) with dark
    // furrows between them. Ridge pitch 6 px so crops sit on ridges (rows at y = 5, 11, 17, ...).
    static readonly Color TpOut = C(0x5A3016), TpRim = C(0x7A461E), TpFurrow = C(0x643612), TpRidgeHi = C(0xA86E3A), TpRidge = C(0x966030), TpRidgeLo = C(0x80502A);
    public static Px FarmPlot2(int w, int h, int seed)
    {
        var px = new Px(w, h);
        int r = 4;
        Func<int, int, bool> inside = (x, y) =>
        {
            int cx = x < r ? r : (x > w - 1 - r ? w - 1 - r : x), cy = y < r ? r : (y > h - 1 - r ? h - 1 - r : y);
            double dx = x - cx, dy = y - cy; return x >= 0 && y >= 0 && x < w && y < h && dx * dx + dy * dy <= r * r + 1;
        };
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            if (!inside(x, y)) continue;
            bool edge = !inside(x - 1, y) || !inside(x + 1, y) || !inside(x, y - 1) || !inside(x, y + 1);
            bool edge2 = !edge && (!inside(x - 2, y) || !inside(x + 2, y) || !inside(x, y - 2) || !inside(x, y + 2));
            Color c;
            if (edge) c = TpOut;
            else if (edge2) c = TpRim;
            else
            {
                // 4 big soil mounds across the plot height (inside the 2 px rim): lit top, speckled body, dark foot,
                // then a dark furrow with crumbs. Speckles are single pixels (no horizontal streaks).
                int inner = h - 4, pitch = Math.Max(8, inner / 4);
                int p = (y - 2) % pitch; if (p < 0) p += pitch;
                int body = pitch - 3;                                              // mound rows, then 3 furrow rows
                int hs = Hash(x, y, seed + 7) % 23;
                if (p == 0) c = TpRidgeHi;
                else if (p < body - 1) c = hs == 0 ? TpRidgeHi : (hs < 4 ? TpRidgeLo : TpRidge);
                else if (p == body - 1) c = TpRidgeLo;
                else c = hs < 3 ? TpRidgeLo : TpFurrow;
                // round the mound ends near the plot rim
                if (p == 0 && (x < 4 || x > w - 5)) c = TpRidge;
            }
            px.S(x, y, c);
        }
        return px;
    }

    public static void PreviewField2(string heroPng, string outPng)
    {
        const int W = 176, H = 208;
        var hero = LoadPx(heroPng);
        Func<int, int, bool> dirt = (x, y) => x > 34 && y > 16 && !(x > 150 && y > 190) && !(x < 70 && y > 196);
        var o = FieldGround2(W, H, dirt);
        Blit(o, FarmPlot2(96, 48, 3), 64, 46);
        Blit(o, FarmPlot2(96, 48, 7), 64, 112);
        Feet(o, hero, 56, 136);
        o.S(10, 92, FlYellow); o.S(9, 93, FlYellow); o.S(11, 93, FlYellow); o.S(10, 94, EgMid);
        var big = new Px(W * 3, H * 3);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = o.P[x / 3, y / 3];
        big.Save(outPng);
    }
}



