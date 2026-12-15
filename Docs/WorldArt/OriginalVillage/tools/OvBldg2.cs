// GAME01 home buildings production export: barn, workshop, cottage (house tier 2) + building shadow sheets.
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    // returns "name|cellW|cellH|footYFromTop" lines for the spec
    public static string RunBuildingsArt(string hdDir, string dnDir)
    {
        Directory.CreateDirectory(hdDir); Directory.CreateDirectory(dnDir);
        Barn().Save(Path.Combine(hdDir, "HD_Barn.png"));
        Workshop().Save(Path.Combine(hdDir, "HD_Workshop.png"));
        Cottage().Save(Path.Combine(hdDir, "HD_Cottage.png"));
        var list = new[] {
            Tuple.Create("Tent", Tent()), Tuple.Create("Cottage", Cottage()), Tuple.Create("BigHouse", BigHouse()),
            Tuple.Create("Barn", Barn()), Tuple.Create("Workshop", Workshop()), Tuple.Create("Coop", Coop()) };
        var sb = new System.Text.StringBuilder();
        foreach (var b in list)
        {
            int cw = b.Item2.W * 2, ch = b.Item2.H / 2 + 24, fy = b.Item2.H / 2 + 8;
            var sheet = new Px(cw, ch * 5);
            for (int t = 0; t < 5; t++) Blit(sheet, BuildingShadow(b.Item2, t), 0, t * ch);
            sheet.Save(Path.Combine(dnDir, "DN_BldgShadow_" + b.Item1 + ".png"));
            sb.Append(b.Item1).Append('|').Append(cw).Append('|').Append(ch).Append('|').Append(fy).Append('\n');
        }
        return sb.ToString();
    }
}
