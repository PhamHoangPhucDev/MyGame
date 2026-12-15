// GAME01 build mode production art: blueprint tile, tab icons, chevrons, wood/stone icons, brush swatches.
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    // 16x16 blueprint cell: translucent blue fill + light grid line on top/left
    public static Px BlueprintTile()
    {
        var px = new Px(16, 16);
        px.R(0, 0, 16, 16, Color.FromArgb(90, 0x5E, 0xB0, 0xE8));
        var line = Color.FromArgb(170, 0x8E, 0xC8, 0xF0);
        px.HL(0, 15, 0, line); px.VL(0, 0, 15, line);
        return px;
    }

    // tab icons 16x16: 0 buildings (house), 1 land (shovel), 2 decoration (flower), 3 remove (red X)
    public static Px TabIcon(int k)
    {
        var px = new Px(16, 16);
        switch (k)
        {
            case 0:
                for (int y = 0; y < 6; y++) px.HL(7 - y, 8 + y, 2 + y, y % 2 == 0 ? DRoof : DRoofDk);
                px.R(3, 8, 10, 6, C(0xEEE6E8)); px.R(7, 10, 3, 4, C(0x8A5A3A)); px.R(4, 9, 2, 2, C(0x7C96A6)); px.R(11, 9, 1, 2, C(0x7C96A6));
                break;
            case 1:
                px.R(7, 1, 2, 8, DWood); px.VL(7, 1, 8, DWoodLt); px.HL(5, 10, 1, DWoodDk);
                px.R(5, 9, 6, 5, C(0x9C948C)); px.HL(5, 10, 9, C(0xB8B2AA)); px.S(7, 14, C(0x9C948C)); px.S(8, 14, C(0x9C948C));
                break;
            case 2:
                px.VL(8, 8, 14, RLeafA[3]); px.S(6, 11, RLeafA[2]); px.S(10, 12, RLeafA[1]);
                px.R(7, 3, 3, 3, FlYellow); px.R(6, 4, 1, 1, FlPink); px.R(10, 4, 1, 1, FlPink); px.R(8, 2, 1, 1, FlPink); px.R(8, 6, 1, 1, FlPink);
                px.R(5, 3, 1, 3, FlPink); px.R(11, 3, 1, 3, FlPink); px.R(7, 1, 3, 1, FlPink); px.R(7, 7, 3, 1, FlPink);
                break;
            default:
                for (int i = 0; i < 10; i++) { px.S(3 + i, 3 + i, C(0xE04848)); px.S(4 + i, 3 + i, C(0xE04848)); px.S(12 - i, 3 + i, C(0xE04848)); px.S(13 - i, 3 + i, C(0xE04848)); }
                break;
        }
        px.Outline(DOut);
        return px;
    }

    // 28 x 16 fast-forward chevrons (white, second one dimmer)
    public static Px ChevronSprite()
    {
        var px = new Px(28, 16);
        for (int k = 0; k < 2; k++)
        {
            Color c = k == 0 ? Color.FromArgb(240, 0xF4, 0xF4, 0xF0) : Color.FromArgb(150, 0xF4, 0xF4, 0xF0);
            for (int y = 0; y < 16; y++) { int off = y < 8 ? y : 15 - y; for (int w = 0; w < 4; w++) px.S(2 + k * 12 + off + w, y, c); }
        }
        return px;
    }

    public static Px ResIcon(bool stone)
    {
        var px = new Px(16, 16);
        if (!stone)
        {
            for (int i = 0; i < 3; i++) { int y = 4 + i * 3; px.R(2 + i, y, 12 - i, 3, i % 2 == 0 ? DWood : DWoodLt); px.HL(2 + i, 13, y + 2, DWoodDk); px.R(13, y, 2, 3, C(0xD8B47A)); px.S(14, y + 1, DWoodDk); }
        }
        else
        {
            px.R(3, 6, 10, 7, DStone); px.R(5, 4, 7, 3, DStone); px.HL(5, 11, 4, DStoneLt); px.HL(3, 7, 6, DStoneLt); px.HL(3, 12, 12, DStoneDk); px.R(9, 8, 3, 3, DStoneDk); px.S(5, 9, DStoneLt);
        }
        px.Outline(DOut);
        return px;
    }

    // brush swatches 16x16 for the Land tab: 0 dirt path, 1 farm plot, 2 grass
    public static Px Swatch(int k)
    {
        var px = new Px(16, 16);
        var tex = k == 0 ? DirtRef(4) : (k == 1 ? Soil(false) : GrassRef(8));
        for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) px.S(x, y, tex.G(x, y));
        px.Outline(DOut);
        return px;
    }

    public static void RunBuild(string dir)
    {
        Directory.CreateDirectory(dir);
        Scaffold().Save(Path.Combine(dir, "BD_Scaffold.png"));
        BlueprintTile().Save(Path.Combine(dir, "BD_BlueprintTile.png"));
        ChevronSprite().Save(Path.Combine(dir, "BD_Chevrons.png"));
        string[] tabs = { "Buildings", "Land", "Decor", "Remove" };
        for (int k = 0; k < 4; k++) TabIcon(k).Save(Path.Combine(dir, "BD_Tab_" + tabs[k] + ".png"));
        ResIcon(false).Save(Path.Combine(dir, "BD_Icon_Wood.png"));
        ResIcon(true).Save(Path.Combine(dir, "BD_Icon_Stone.png"));
        string[] sw = { "Path", "Plot", "Grass" };
        for (int k = 0; k < 3; k++) Swatch(k).Save(Path.Combine(dir, "BD_Swatch_" + sw[k] + ".png"));
    }
}
