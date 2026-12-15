// GAME01 tilled farm plot export (approved candidate 9): dry + watered, 9-slice friendly (border 5 px).
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    public static void RunField(string dir)
    {
        Directory.CreateDirectory(dir);
        var dry = FarmPlot2(48, 48, 3);
        dry.Save(Path.Combine(dir, "FD_FarmPlot.png"));
        var wet = new Px(48, 48);
        for (int y = 0; y < 48; y++) for (int x = 0; x < 48; x++)
        {
            var c = dry.G(x, y); if (c.A == 0) continue;
            wet.S(x, y, Color.FromArgb(255, c.R * 72 / 100, c.G * 70 / 100, c.B * 74 / 100));
        }
        wet.Save(Path.Combine(dir, "FD_FarmPlot_Watered.png"));
    }
}
