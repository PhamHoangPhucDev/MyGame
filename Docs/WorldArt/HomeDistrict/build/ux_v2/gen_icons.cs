// Build UX v2 button icons: white pixel glyph + 1 px dark outline, tinted in Unity (Image.color).
// Run: Add-Type -Path gen_icons.cs -ReferencedAssemblies System.Drawing; [BuxIcons]::Run(outDir)
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

public static class BuxIcons
{
    static readonly string[][] Glyphs =
    {
        new[] { "Check", "........#", ".......##", "......##.", "#....##..", "##..##...", ".####....", "..##....." },
        new[] { "Cross", "##.....##", ".##...##.", "..##.##..", "...###...", "..##.##..", ".##...##.", "##.....##" },
        new[] { "Turn", "..####...", ".#....#..", "#......#.", "#.....###", "#......#.", ".#.......", "..####..." },
        new[] { "Undo", "..#......", ".##......", "#######..", ".##....#.", "..#.....#", "........#", "...#####." },
        new[] { "Move", "....#....", "...###...", "....#....", ".#..#..#.", "#########", ".#..#..#.", "....#....", "...###...", "....#...." },
        new[] { "Store", "....#....", "....#....", "..#.#.#..", "...###...", "#...#...#", "#.......#", "#########" },
        new[] { "Bin", "..#####..", "#########", ".#.#.#.#.", ".#.#.#.#.", ".#.#.#.#.", ".#.#.#.#.", "..#####.." },
        new[] { "Info", "...##....", "...##....", ".........", "..###....", "...##....", "...##....", "..####..." },
        new[] { "Fast", "#...#....", "##..##...", "###.###..", "########.", "###.###..", "##..##...", "#...#...." },
        new[] { "Clock", ".#####.", "#..#..#", "#..#..#", "#..##.#", "#.....#", ".#####." },
        new[] { "Lock", ".###.", "#...#", "#####", "##.##", "#####" },
        new[] { "Coin", ".###.", "#####", "##.##", "#####", ".###." },
        new[] { "Aim", "...#...", "..###..", ".#.#.#.", "###.###", ".#.#.#.", "..###..", "...#..." },
        new[] { "Up", "...#...", "..###..", ".#####.", "#######" },
        new[] { "Down", "#######", ".#####.", "..###..", "...#..." },
    };

    public static string Run(string outDir)
    {
        Directory.CreateDirectory(outDir);
        var ink = Color.FromArgb(255, 0x14, 0x10, 0x18);
        foreach (var gl in Glyphs)
        {
            int h = gl.Length - 1, w = gl[1].Length;
            using (var bmp = new Bitmap(w + 2, h + 2, PixelFormat.Format32bppArgb))
            {
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    if (gl[y + 1][x] != '#') continue;
                    for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                    {
                        int px = x + 1 + dx, py = y + 1 + dy;
                        if (bmp.GetPixel(px, py).A == 0) bmp.SetPixel(px, py, ink);
                    }
                }
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                    if (gl[y + 1][x] == '#') bmp.SetPixel(x + 1, y + 1, Color.White);
                bmp.Save(Path.Combine(outDir, "BD_Ux_" + gl[0] + ".png"), ImageFormat.Png);
            }
        }
        return "ok " + Glyphs.Length;
    }
}
