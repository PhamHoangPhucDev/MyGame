// GAME01 day/night production export. Needs OvNight.cs etc.
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    static Px LoadPx(string p) { using (var b = new Bitmap(p)) { var q = new Px(b.Width, b.Height); for (int y = 0; y < b.Height; y++) for (int x = 0; x < b.Width; x++) q.P[x, y] = b.GetPixel(x, y); return q; } }

    public static void RunDayNight(string dir, string forestCPng, string ovDir)
    {
        Directory.CreateDirectory(dir);
        // tree shadows: one sheet per tree, 5 rows (Morning, Noon, Afternoon, Evening, Night), cell 208x64, foot at (104, 44)
        var trees = new[] { Tuple.Create("ForestC", LoadPx(forestCPng)), Tuple.Create("Leaf", LoadPx(Path.Combine(ovDir, "OV_Tree_Leaf.png"))), Tuple.Create("Teal", LoadPx(Path.Combine(ovDir, "OV_Tree_Teal.png"))) };
        foreach (var t in trees)
        {
            var sheet = new Px(208, 64 * 5);
            for (int k = 0; k < 5; k++) Blit(sheet, DirShadow(t.Item2, k), 0, k * 64);
            sheet.Save(Path.Combine(dir, "DN_TreeShadow_" + t.Item1 + ".png"));
        }
        Glow(14, 0xF4C878).Save(Path.Combine(dir, "DN_Glow_Lamp.png"));
        Glow(16, 0xF4C878).Save(Path.Combine(dir, "DN_Glow_Window.png"));
        Glow(5, 0xE8F070).Save(Path.Combine(dir, "DN_Glow_Firefly.png"));
        HouseNightWindows().Save(Path.Combine(dir, "DN_House_NightWindows.png"));
        Sheet(Path.Combine(dir, "DN_Firefly.png"), 4, 1, 8, 8, (r, c) => Firefly(c));
        Sheet(Path.Combine(dir, "DN_Butterfly.png"), 4, 2, 8, 8, (r, c) => Butterfly(r, c));
        Sheet(Path.Combine(dir, "DN_Fish.png"), 4, 1, 16, 8, (r, c) => FishShadow(c));
        Sheet(Path.Combine(dir, "DN_Ripple.png"), 4, 1, 16, 8, (r, c) => Ripple(c));
        Sheet(Path.Combine(dir, "DN_Sparkle.png"), 3, 1, 8, 8, (r, c) => Sparkle(c));
        Sheet(Path.Combine(dir, "DN_Frog.png"), 5, 1, 16, 12, (r, c) => Frog(c));
    }
}
