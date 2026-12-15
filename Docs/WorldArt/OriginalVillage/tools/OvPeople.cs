// GAME01 village NPCs, original designs on Aren's grid: 32x32 cell, chibi build, 1 px dark outline,
// 4-frame idle (breath down 1 px on frames 1-2, blink on frame 3). Feet on row 29, like Aren.
using System.Collections.Generic;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    static readonly Color NpcInk = C(0x1A1C24);

    static Dictionary<char, Color> BasePal()
    {
        var p = new Dictionary<char, Color>();
        p['S'] = C(0xF0C8A0); p['s'] = C(0xD09C78); p['e'] = C(0x1A1C24); p['w'] = C(0xF0F4F8);
        p['T'] = C(0x3A3E4A); p['B'] = C(0x3A2A24); p['X'] = C(0x5A3622); p['Y'] = C(0xE8C850);
        return p;
    }

    static readonly string[] Mira =
    {
        "..HHHHHHHH..",
        ".HHHHHHHHHH.",
        "HHHhHHHHhHHH",
        "HHSSSSSSSSHH",
        "HHSSSSSSSSHH",
        "HhSeSSSSeShH",
        "HhSeSSSSeShH",
        ".hSSSssSSSh.",
        "..hsSSSSshH.",
        "..CCGGGGCCHH",
        ".SCGGGGGGCSH",
        ".SCGGGGGGCSh",
        ".sCGGgGGGCs.",
        "..KGGGGGGK..",
        "..KKggggKK..",
        "..KKKKKKKK..",
        "...KK..KK...",
        "...BB..BB...",
        "..BBB..BBB..",
    };

    static readonly string[] Bram =
    {
        "...SSSSSS...",
        "..SSSSSSSS..",
        ".SSSSSSSSSS.",
        ".SddSSSSddS.",
        ".SSSSSSSSSS.",
        ".SSeSSSSeSS.",
        ".sSeSSSSeSs.",
        ".sDSSssSSDs.",
        "..DDDDDDDD..",
        ".YYDDDDDDYY.",
        "SYYLLLLLLYYS",
        "SsYLLLLLLYsS",
        "s.YLLllLLY.s",
        "..TLLLLLLT..",
        "..TTllllTT..",
        "..TTTTTTTT..",
        "..TTT..TTT..",
        "..BBB..BBB..",
        ".BBBB..BBBB.",
    };

    static readonly string[] Lark =
    {
        "...RRRRRR...",
        "..RRRRRRRR..",
        ".RRrRRRRrRR.",
        ".RRSSSSSSRR.",
        ".RSSSSSSSSR.",
        ".rSeSSSSeSr.",
        "..SeSSSSeS..",
        "..SSSssSSS..",
        ".VVsSSSSsVV.",
        "UVUUNNNNUUVU",
        "UUUNXNNNNUUU",
        "UUUNNXNNNUUu",
        "uUUNNNXNNUUu",
        ".uUXXXXXXUu.",
        "..UNNNNNNU..",
        "..UTTTTTTU..",
        "...TT..TT...",
        "...BB..BB...",
        "..BBB..BBB..",
    };

    static readonly string[] Nell =
    {
        "....gGGg....",
        "...GGGGGG...",
        "..GGGGGGGG..",
        ".GGSSSSSSGG.",
        ".GSSSSSSSSG.",
        ".GSeSSSSeSG.",
        ".gSeSSSSeSg.",
        "..SSSssSSS..",
        "...sSSSSs...",
        "..QQQAAQQQ..",
        ".SQQAAAAQQS.",
        ".SQQAAAAQQS.",
        ".sQQAAAAYQs.",
        "..QQAaaAYQ..",
        "..QQQQQQQQ..",
        "..QQQQQQQQ..",
        "...QQQQQQ...",
        "...BB..BB...",
        "..BBB..BBB..",
    };

    static readonly string[] MapNpc =
    {
        "....ZZZZ....",
        "...ZZZZZZ...",
        "ZZZZZZZZZZZZ",
        ".zzRRRRRRzz.",
        "..RSSSSSSR..",
        "..SeSSSSeS..",
        "..SeSSSSeS..",
        "..SSSssSSS..",
        "...sSSSSs...",
        "..WFFWWFFW..",
        ".SWFFWWFFWPP",
        ".SWFFWWFFPPp",
        ".sWFFXXFFWs.",
        "..TFFFFFFT..",
        "..TTTTTTTT..",
        "..TTTTTTTT..",
        "...TT..TT...",
        "...BB..BB...",
        "..BBB..BBB..",
    };

    static readonly string[] Warden =
    {
        "............M.",
        "....OOOO...MMM",
        "...OOOOOO...M.",
        "..OOYOOYOO..I.",
        "..OSSSSSSO..I.",
        "..SeSSSSeS..I.",
        "..SeSSSSeS..I.",
        "..SSSssSSS..I.",
        "...sSSSSs...I.",
        "..LYEEEEYL..I.",
        ".LLEEEEEELLSI.",
        ".SLEEYYEELSSI.",
        ".sLEEEEEELs.I.",
        "..LXXXXXXL..I.",
        "..TEEEEEET..I.",
        "..TTTTTTTT..I.",
        "...TT..TT...I.",
        "...BB..BB...I.",
        "..BBB..BBB..I.",
    };

    static Px PersonSheet(string[] art, Dictionary<char, Color> pal)
    {
        var sheet = new Px(128, 32);
        int h = art.Length, w = art[0].Length;
        for (int f = 0; f < 4; f++)
        {
            var cell = new Px(32, 32);
            int x0 = 16 - (w + 1) / 2, y0 = 29 - h + 1;
            int breath = (f == 1 || f == 2) ? 1 : 0;
            for (int r = 0; r < h; r++)
            {
                // upper body (rows 0..12) sinks 1 px on breath frames; legs stay put
                int dy = r <= 12 ? breath : 0;
                for (int c = 0; c < w; c++)
                {
                    char ch = art[r][c];
                    if (ch == '.') continue;
                    if (f == 3 && ch == 'e' && r + 1 < h && art[r + 1][c] == 'e') ch = 'S';   // blink: hide top eye row
                    Color col;
                    if (!pal.TryGetValue(ch, out col)) continue;
                    cell.S(x0 + c, y0 + r + dy, col);
                }
                if (breath == 1 && r == 12)
                    for (int c = 0; c < w; c++) if (art[r][c] != '.' && !cell.On(x0 + c, y0 + 13)) { Color col; if (pal.TryGetValue(art[r][c], out col)) cell.S(x0 + c, y0 + 13, col); }
            }
            cell.Outline(NpcInk);
            for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) sheet.S(f * 32 + x, y, cell.G(x, y));
        }
        return sheet;
    }

    public static void RunPeople(string dir)
    {
        var p = BasePal();
        p['H'] = C(0xB4502E); p['h'] = C(0x8A3820); p['C'] = C(0xEDE3CC); p['G'] = C(0x5E9A54); p['g'] = C(0x3F7040); p['K'] = C(0x8A4A3A);
        PersonSheet(Mira, p).Save(Path.Combine(dir, "OV_Npc_Mira.png"));

        p = BasePal();
        p['d'] = C(0x5A4232); p['D'] = C(0x3A2A22); p['Y'] = C(0x7A808C); p['L'] = C(0x7A4E30); p['l'] = C(0x5A3622);
        PersonSheet(Bram, p).Save(Path.Combine(dir, "OV_Npc_Bram.png"));

        p = BasePal();
        p['R'] = C(0x6A4428); p['r'] = C(0x4A2E1A); p['U'] = C(0x3E5E9A); p['u'] = C(0x2C4272); p['V'] = C(0x5A7CB8); p['N'] = C(0xC8A878);
        PersonSheet(Lark, p).Save(Path.Combine(dir, "OV_Npc_Lark.png"));

        p = BasePal();
        p['G'] = C(0xB4B4BC); p['g'] = C(0x82828C); p['Q'] = C(0x6A4A5A); p['A'] = C(0xE8E0D0); p['a'] = C(0xC4B8A8);
        PersonSheet(Nell, p).Save(Path.Combine(dir, "OV_Npc_Nell.png"));

        p = BasePal();
        p['Z'] = C(0xD2AC5A); p['z'] = C(0x9A7838); p['R'] = C(0x5A3A24); p['W'] = C(0xEDE3CC); p['F'] = C(0x4E7A52); p['P'] = C(0xE6DCC0); p['p'] = C(0xBFB291);
        PersonSheet(MapNpc, p).Save(Path.Combine(dir, "OV_Npc_Map.png"));

        p = BasePal();
        p['O'] = C(0xB88A3A); p['L'] = C(0x7A4E30); p['E'] = C(0x3F6A4A); p['M'] = C(0xC8D0DC); p['I'] = C(0x8A5A34);
        PersonSheet(Warden, p).Save(Path.Combine(dir, "OV_Npc_Warden.png"));
    }
}
