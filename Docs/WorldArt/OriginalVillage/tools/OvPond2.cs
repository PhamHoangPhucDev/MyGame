// GAME01 pond tiles / saplings / extra decor production export. Needs OvPond.cs etc.
using System;
using System.IO;

public static partial class Ov
{
    public static void RunPond(string dir)
    {
        Directory.CreateDirectory(dir);
        // 4x4 sheet, cell index = corner mask (1 TL, 2 TR, 4 BR, 8 BL): row = mask / 4, col = mask % 4
        var sheet = new Px(64, 64);
        for (int m = 0; m < 16; m++) Blit(sheet, WaterTile(m, m), (m % 4) * 16, (m / 4) * 16);
        sheet.Save(Path.Combine(dir, "PD_WaterTiles.png"));
        string[] kinds = { "Leaf", "Teal" };
        for (int k = 0; k < 2; k++) for (int s = 0; s < 3; s++) Sapling(k, s).Save(Path.Combine(dir, "SP_" + kinds[k] + "_" + s + ".png"));
        for (int i = 0; i < DecorNames.Length; i++) DecorProp(i).Save(Path.Combine(dir, "DC_" + DecorNames[i] + ".png"));
    }
}
