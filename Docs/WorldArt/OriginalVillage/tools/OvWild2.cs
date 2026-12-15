// GAME01 wild-start production export. Needs OvWild.cs etc.
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    // 16x16 fog tiles: 0 solid (inside a locked chunk), 1 dithered edge (one tile wide along the border)
    public static Px FogTile(int k)
    {
        var px = new Px(16, 16);
        var c = Color.FromArgb(150, 14, 22, 26);
        for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++)
            if (k == 0 || (x + y) % 2 == 0) px.S(x, y, k == 0 ? c : Color.FromArgb(110, 14, 22, 26));
        return px;
    }

    public static void RunWild(string dir)
    {
        Directory.CreateDirectory(dir);
        Weed(0).Save(Path.Combine(dir, "WL_Weed_0.png"));
        Weed(1).Save(Path.Combine(dir, "WL_Weed_1.png"));
        BigRock().Save(Path.Combine(dir, "WL_BigRock.png"));
        Small(2).Save(Path.Combine(dir, "WL_SmallRocks.png"));
        Log().Save(Path.Combine(dir, "WL_Log.png"));
        ThornBush().Save(Path.Combine(dir, "WL_ThornBush.png"));
        Stump().Save(Path.Combine(dir, "WL_Stump.png"));
        Sheet(Path.Combine(dir, "WL_Puff.png"), 3, 1, 16, 16, (r, c) => Puff(c));
        Tent().Save(Path.Combine(dir, "WL_Tent.png"));
        Sheet(Path.Combine(dir, "WL_Campfire.png"), 2, 1, 16, 20, (r, c) => Campfire(c));
        Stake().Save(Path.Combine(dir, "WL_Stake.png"));
        PriceSign().Save(Path.Combine(dir, "WL_PriceSign.png"));
        FogTile(0).Save(Path.Combine(dir, "WL_Fog.png"));
        FogTile(1).Save(Path.Combine(dir, "WL_FogEdge.png"));
    }
}
