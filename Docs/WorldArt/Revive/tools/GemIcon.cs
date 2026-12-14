using System.IO;
using UnityEngine;

/// <summary>Kim cương icon, 16x16 like UI_Icon_Currency: a cut gem with a dark outline, light top facets, deep base. Run with script run.</summary>
public static class GemIcon
{
    // y-down. o outline, w shine, l light, m mid, d dark, b deep
    static readonly string[] Art =
    {
        "................",
        "................",
        "....oooooooo....",
        "...owwllmmmdo...",
        "..owlwlmmmddbo..",
        ".oowwllmmmddbboo",
        ".olllllmmmmdddbo",
        "..oldllmmmddbbo.",
        "...oldlmmmdbbo..",
        "....oldlmmdbo...",
        ".....oldmmbo....",
        "......oldbo.....",
        ".......omo......",
        "........o.......",
        "................",
        "................",
    };

    static Color32 C(int hex) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);

    static Color32 Px(char c)
    {
        switch (c)
        {
            case 'o': return C(0x141018);
            case 'w': return C(0xF4FFFF);
            case 'l': return C(0x8AF0F0);
            case 'm': return C(0x3CC8D8);
            case 'd': return C(0x2490B0);
            case 'b': return C(0x1A5A80);
        }
        return new Color32(0, 0, 0, 0);
    }

    public static Color32[] Pixels()
    {
        var px = new Color32[16 * 16];
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++) px[(15 - y) * 16 + x] = Px(Art[y][x]);
        return px;
    }

    static void Save(Color32[] px, int w, int h, string path)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        t.SetPixels32(px);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, t.EncodeToPNG());
    }

    /// <summary>x8 preview beside the gold coin icon on the HUD plate colour.</summary>
    public static string Preview()
    {
        var gem = Pixels();
        var coinTex = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/UI/Game01/Icons/UI_Icon_Currency.png");
        Color32[] coin = null;
        if (coinTex != null)
        {
            var rt = RenderTexture.GetTemporary(16, 16);
            Graphics.Blit(coinTex, rt);
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var read = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            read.ReadPixels(new Rect(0, 0, 16, 16), 0, 0); read.Apply();
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            coin = read.GetPixels32();
        }
        const int S = 8, W = 40, H = 20;
        var big = new Color32[W * S * H * S];
        var bg = C(0x2A2230);
        for (int i = 0; i < big.Length; i++) big[i] = bg;
        void Put(Color32[] src, int ox, int oy)
        {
            if (src == null) return;
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 16; x++)
                {
                    var c = src[y * 16 + x];
                    if (c.a < 128) continue;
                    for (int sy = 0; sy < S; sy++)
                        for (int sx = 0; sx < S; sx++) big[((oy + y) * S + sy) * W * S + (ox + x) * S + sx] = c;
                }
        }
        Put(coin, 2, 2);
        Put(gem, 22, 2);
        Save(big, W * S, H * S, "Docs/WorldArt/Revive/preview/gem_candidate_x8.png");
        return "ok";
    }

    public static string Export()
    {
        const string path = "Assets/Resources/UI/Gems/UI_Icon_Gem.png";
        Save(Pixels(), 16, 16, path);
        UnityEditor.AssetDatabase.ImportAsset(path);
        var imp = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(path);
        imp.textureType = UnityEditor.TextureImporterType.Sprite;
        imp.spriteImportMode = UnityEditor.SpriteImportMode.Single;
        imp.spritePixelsPerUnit = 16;
        imp.filterMode = FilterMode.Point;
        imp.textureCompression = UnityEditor.TextureImporterCompression.Uncompressed;
        imp.mipmapEnabled = false;
        imp.alphaIsTransparency = true;
        imp.SaveAndReimport();
        return "exported";
    }
}
