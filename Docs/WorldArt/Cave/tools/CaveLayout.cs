using System.IO;
using System.Text;
using System.Text.RegularExpressions;

/// <summary>Training cave layout (Việc 4): Volcanic ground, every mob doubled for dense grounds.
/// The copy stands halfway to its home (or 24 px aside when that is too close). The region boss block is removed.
/// Run: unity command script run --file Docs/WorldArt/Cave/tools/CaveLayout.cs --entry CaveLayout.Build</summary>
public static class CaveLayout
{
    const string Src = "Assets/Resources/World/OutdoorMaps/Volcanic_Layout.txt";
    const string Dst = "Assets/Resources/World/OutdoorMaps/Cave_Layout.txt";

    static readonly Regex Mob = new Regex(
        "(?<ind>[ \\t]*)\\{\\s*\"mob\"[\\s\\S]*?\"x\"\\s*:\\s*(?<x>-?\\d+)\\s*,\\s*\"y\"\\s*:\\s*(?<y>-?\\d+)[\\s\\S]*?\"home\"\\s*:\\s*\\[\\s*(?<hx>-?\\d+)\\s*,\\s*(?<hy>-?\\d+)\\s*\\][\\s\\S]*?\\n[ \\t]*\\}");

    public static string Build()
    {
        string json = File.ReadAllText(Src);
        int n = 0;
        string outJson = Mob.Replace(json, m =>
        {
            int x = int.Parse(m.Groups["x"].Value), y = int.Parse(m.Groups["y"].Value);
            int hx = int.Parse(m.Groups["hx"].Value), hy = int.Parse(m.Groups["hy"].Value);
            int cx = (x + hx) / 2, cy = (y + hy) / 2;
            if ((cx - x) * (cx - x) + (cy - y) * (cy - y) < 16 * 16) { cx = x + 24; cy = y; }
            string copy = Regex.Replace(m.Value, "\"x\"\\s*:\\s*-?\\d+\\s*,\\s*\"y\"\\s*:\\s*-?\\d+",
                "\"x\": " + cx + ",\n   \"y\": " + cy, RegexOptions.None, System.TimeSpan.FromSeconds(2));
            n++;
            return m.Value + ",\n" + copy;
        });
        // The region boss block ("boss": {...}) goes: the cave has no boss.
        outJson = Regex.Replace(outJson, ",\\s*\"boss\"\\s*:\\s*\\{[^{}]*\\}", "");
        if (outJson.Contains("\"boss\": true") || outJson.Contains("\"boss\": {")) return "FAIL boss in layout";
        File.WriteAllText(Dst, outJson, new UTF8Encoding(false));
        UnityEditor.AssetDatabase.ImportAsset(Dst);
        return "cave mobs " + (n * 2) + " (volcanic " + n + ")";
    }
}
