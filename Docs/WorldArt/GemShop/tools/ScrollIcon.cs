using System.IO;
using UnityEngine;

/// <summary>Teleport scroll icons, 16x16 like the gem icon: a vertical talisman strip on a wooden roll,
/// ink runes and a square seal. Normal = ivory paper, blue ink/seal. VIP = gold paper, red-purple ink/seal.
/// Run with script run: ScrollIcon.Preview / ScrollIcon.Export.</summary>
public static class ScrollIcon
{
    // y-down. o outline, r roll, p paper, s paper shade, i ink/seal, j seal light
    static readonly string[] Art =
    {
        "................",
        "...oooooooooo...",
        "..orrrrrrrrrro..",
        "...oooooooooo...",
        "....oppppppso...",
        "....opiiiipso...",
        "....oppipppso...",
        "....opiiiipso...",
        "....oppipppso...",
        "....oppppppso...",
        "....opiiiipso...",
        "....opijjipso...",
        "....opijjipso...",
        "....opiiiipso...",
        "....oppppppso...",
        "....oooooooo....",
    };

    static Color32 C(int hex) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);

    static Color32 Px(char c, bool vip)
    {
        switch (c)
        {
            case 'o': return C(0x141018);
            case 'r': return vip ? C(0x8A4A18) : C(0x8A6A44);
            case 'p': return vip ? C(0xF8D048) : C(0xF2E6C4);
            case 's': return vip ? C(0xC88A20) : C(0xC8B488);
            case 'i': return vip ? C(0xB02868) : C(0x2E62C8);
            case 'j': return vip ? C(0xFF86C0) : C(0x8AC8FF);
        }
        return new Color32(0, 0, 0, 0);
    }

    public static Color32[] Pixels(bool vip)
    {
        var px = new Color32[16 * 16];
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++) px[(15 - y) * 16 + x] = Px(Art[y][x], vip);
        return px;
    }

    static void Save(Color32[] px, int w, int h, string path)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        t.SetPixels32(px);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, t.EncodeToPNG());
    }

    /// <summary>x8 preview: gem icon (size reference), normal scroll, VIP scroll on the HUD plate colour.</summary>
    public static string Preview()
    {
        var gemTex = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/UI/Gems/UI_Icon_Gem.png");
        Color32[] gem = null;
        if (gemTex != null)
        {
            var rt = RenderTexture.GetTemporary(16, 16);
            Graphics.Blit(gemTex, rt);
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var read = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            read.ReadPixels(new Rect(0, 0, 16, 16), 0, 0); read.Apply();
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            gem = read.GetPixels32();
        }
        const int S = 8, W = 60, H = 20;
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
        Put(gem, 2, 2);
        Put(Pixels(false), 22, 2);
        Put(Pixels(true), 42, 2);
        Save(big, W * S, H * S, "Docs/WorldArt/GemShop/preview/scroll_candidates_x8.png");
        return "ok";
    }

    public static string Export()
    {
        Write("Assets/Resources/UI/Items/UI_Item_TeleportScroll.png", false);
        Write("Assets/Resources/UI/Items/UI_Item_TeleportScrollVip.png", true);
        return "exported";
    }

    static void Write(string path, bool vip)
    {
        Save(Pixels(vip), 16, 16, path);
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
    }
}
