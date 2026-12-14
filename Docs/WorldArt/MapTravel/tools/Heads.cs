using System.IO;
using UnityEngine;

/// <summary>Map head icons cut from each monster's own Idle_Down_0 frame. Run with unity script run.</summary>
public static class Heads
{
    const string Mon = "Assets/Art/Rebuild/R2C/Monsters/";

    static Texture2D Load(string path)
    {
        var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        t.LoadImage(File.ReadAllBytes(path));
        t.filterMode = FilterMode.Point;
        return t;
    }

    static Color32[] Frame(Texture2D sheet, int x, int y, int w, int h)
    {
        var px = sheet.GetPixels32();
        var o = new Color32[w * h];
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
                o[j * w + i] = px[(y + j) * sheet.width + x + i];
        return o;
    }

    static void Save(Color32[] px, int w, int h, int scale, string path)
    {
        var t = new Texture2D(w * scale, h * scale, TextureFormat.RGBA32, false);
        var o = new Color32[w * h * scale * scale];
        for (int j = 0; j < h * scale; j++)
            for (int i = 0; i < w * scale; i++)
            {
                var c = px[(j / scale) * w + i / scale];
                if (scale > 1 && c.a == 0) c = ((i / 8 + j / 8) & 1) == 0 ? new Color32(60, 60, 70, 255) : new Color32(80, 80, 92, 255);
                o[j * w * scale + i] = c;
            }
        t.SetPixels32(o);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, t.EncodeToPNG());
    }

    public static string Dump(string sheet, int x, int y)
    {
        var s = Load(Mon + sheet);
        Save(Frame(s, x, y, 48, 48), 48, 48, 8, "Docs/WorldArt/MapTravel/preview/frame_" + Path.GetFileNameWithoutExtension(sheet) + ".png");
        return "ok " + s.width + "x" + s.height;
    }
}

public static class HeadCut
{
    const string Mon = "Assets/Art/Rebuild/R2C/Monsters/";
    const string Out = "Assets/Resources/UI/MapTravel/Heads/";
    public const int Size = 16, Inner = 14;

    /// <summary>Cuts the top 12x12 of the Idle_Down_0 figure and rings it with a 1 px #141018 outline.</summary>
    public static Color32[] Cut(string sheet)
    {
        string meta = File.ReadAllText(Mon + sheet + ".meta");
        var m = System.Text.RegularExpressions.Regex.Match(meta, @"name: \w+_Idle_Down_0\s+rect:\s+serializedVersion: 2\s+x: (\d+)\s+y: (\d+)\s+width: (\d+)\s+height: (\d+)");
        if (!m.Success) throw new System.Exception("no Idle_Down_0 in " + sheet);
        int fx = int.Parse(m.Groups[1].Value), fy = int.Parse(m.Groups[2].Value), fw = int.Parse(m.Groups[3].Value), fh = int.Parse(m.Groups[4].Value);
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(Mon + sheet));
        var px = tex.GetPixels32();
        System.Func<int, int, Color32> At = (i, j) => px[(fy + j) * tex.width + fx + i];
        int top = -1;
        for (int j = fh - 1; j >= 0 && top < 0; j--)
            for (int i = 0; i < fw; i++) if (At(i, j).a > 0) { top = j; break; }
        long sx = 0, n = 0;
        for (int j = top; j > top - Inner && j >= 0; j--)
            for (int i = 0; i < fw; i++) if (At(i, j).a > 0) { sx += i; n++; }
        int cx = (int)Mathf.Round((float)sx / Mathf.Max(1, n));
        var o = new Color32[Size * Size];
        for (int j = 0; j < Inner; j++)
            for (int i = 0; i < Inner; i++)
            {
                int si = cx - Inner / 2 + i, sj = top - (Inner - 1) + j;
                if (si < 0 || sj < 0 || si >= fw || sj >= fh) continue;
                var c = At(si, sj);
                if (c.a > 0) { c.a = 255; o[(j + 1) * Size + i + 1] = c; }
            }
        var ring = (Color32[])o.Clone();
        for (int j = 0; j < Size; j++)
            for (int i = 0; i < Size; i++)
            {
                if (o[j * Size + i].a > 0) continue;
                bool near = (i > 0 && o[j * Size + i - 1].a > 0) || (i < Size - 1 && o[j * Size + i + 1].a > 0)
                    || (j > 0 && o[(j - 1) * Size + i].a > 0) || (j < Size - 1 && o[(j + 1) * Size + i].a > 0);
                if (near) ring[j * Size + i] = new Color32(0x14, 0x10, 0x18, 255);
            }
        return ring;
    }

    static void Write(Color32[] c, int w, int h, int scale, string path, bool checker)
    {
        var t = new Texture2D(w * scale, h * scale, TextureFormat.RGBA32, false);
        var o = new Color32[w * h * scale * scale];
        for (int j = 0; j < h * scale; j++)
            for (int i = 0; i < w * scale; i++)
            {
                var k = c[(j / scale) * w + i / scale];
                if (checker && k.a == 0) k = ((i / 8 + j / 8) & 1) == 0 ? new Color32(60, 60, 70, 255) : new Color32(80, 80, 92, 255);
                o[j * w * scale + i] = k;
            }
        t.SetPixels32(o);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, t.EncodeToPNG());
    }

    public static string Preview(string sheet, string file)
    {
        var c = Cut(sheet);
        Write(c, Size, Size, 16, "Docs/WorldArt/MapTravel/preview/" + file + "_x16.png", true);
        return "ok " + file;
    }

    public static string Export(string sheet, string file)
    {
        Write(Cut(sheet), Size, Size, 1, Out + file + ".png", false);
        return "ok " + file;
    }
}

public static class HeadAll
{
    static readonly (string sheet, string file)[] All =
    {
        ("Goblin_Goblin_Sheet.png", "Head_Goblin"), ("GoblinArcher_GoblinArcher_Sheet.png", "Head_GoblinArcher"),
        ("Gobrider_Gobrider_Sheet.png", "Head_Gobrider"), ("GobriderElite_GobriderElite_Sheet.png", "Head_EliteGobrider"),
        ("GobriderWarlord_GobriderWarlord_Sheet.png", "Head_Warlord"), ("Satyr_Satyr_Sheet.png", "Head_Satyr"),
        ("Dryad_Dryad_Sheet.png", "Head_Dryad"), ("DryadRider_DryadRider_Sheet.png", "Head_DryadRider"),
    };

    // "?" on a slate disc, same 16x16 frame and ring colour.
    static readonly string[] Q =
    {
        "................",
        ".....######.....",
        "...##ssssss##...",
        "..#ssswwwwsss#..",
        ".#sssww..wwsss#.",
        ".#ssss...wwsss#.",
        "#sssssss.wwssss#",
        "#ssssss.wwsssss#",
        "#ssssssswwsssss#",
        "#ssssssswwsssss#",
        ".#sssssssssss.#.",
        ".#ssssswwsssss#.",
        "..#ssssww.sss#..",
        "...##ssssss##...",
        ".....######.....",
        "................",
    };

    public static string Run()
    {
        foreach (var a in All) HeadCut.Export(a.sheet, a.file);
        var t = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        var o = new Color32[256];
        for (int j = 0; j < 16; j++)
            for (int i = 0; i < 16; i++)
            {
                char c = Q[15 - j][i];
                o[j * 16 + i] = c == '#' ? new Color32(0x14, 0x10, 0x18, 255) : c == 's' ? new Color32(0x4A, 0x52, 0x66, 255)
                    : c == 'w' ? new Color32(0xF4, 0xF4, 0xF0, 255) : new Color32(0, 0, 0, 0);
            }
        t.SetPixels32(o);
        File.WriteAllBytes("Assets/Resources/UI/MapTravel/Heads/Head_Unknown.png", t.EncodeToPNG());
        UnityEditor.AssetDatabase.Refresh();
        int n = 0;
        foreach (var path in Directory.GetFiles("Assets/Resources/UI/MapTravel/Heads", "*.png"))
        {
            var imp = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(path.Replace('\\', '/'));
            imp.textureType = UnityEditor.TextureImporterType.Sprite;
            imp.spriteImportMode = UnityEditor.SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 16;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = UnityEditor.TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.SaveAndReimport();
            n++;
        }
        return "heads " + n;
    }

    public static string Sheet()
    {
        var files = Directory.GetFiles("Assets/Resources/UI/MapTravel/Heads", "*.png");
        var t = new Texture2D(files.Length * 18 * 6, 18 * 6, TextureFormat.RGBA32, false);
        var bg = new Color32[t.width * t.height];
        for (int k = 0; k < bg.Length; k++) bg[k] = new Color32(52, 70, 48, 255);
        t.SetPixels32(bg);
        for (int f = 0; f < files.Length; f++)
        {
            var h = new Texture2D(2, 2); h.LoadImage(File.ReadAllBytes(files[f]));
            for (int j = 0; j < 96; j++)
                for (int i = 0; i < 96; i++)
                {
                    var c = h.GetPixel(i / 6, j / 6);
                    if (c.a > 0) t.SetPixel(f * 108 + 6 + i, 6 + j, c);
                }
        }
        File.WriteAllBytes("Docs/WorldArt/MapTravel/preview/heads_sheet_x6.png", t.EncodeToPNG());
        return string.Join(",", System.Array.ConvertAll(files, Path.GetFileNameWithoutExtension));
    }
}
