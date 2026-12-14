using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Dungeon trap sprites (Việc 4), 16x16 like the Stage2 spikes, and the dungeon ticket icon.
/// Fire tile: off (cold iron grate), warn (vents glow red), on (flame jet). Arrow slot: stone block with a dark slit, facing right.
/// Arrow: 8x3 shaft. Ticket: tan paper, green stamp and torn edge — distinct from both scroll icons.
/// Run with script run: TrapArt.Preview / TrapArt.Export.</summary>
public static class TrapArt
{
    // y-down. o outline, g grate dark, G grate light, s stone, S stone light, v vent, r red glow, R hot, y flame yellow, w flame white, f flame orange
    static readonly string[] FireOff =
    {
        "................",
        ".oooooooooooooo.",
        ".osSSSSSSSSSSso.",
        ".oSggggggggggSo.",
        ".oSgGvgGvgGvgSo.",
        ".oSggggggggggSo.",
        ".oSgGvgGvgGvgSo.",
        ".oSggggggggggSo.",
        ".oSgGvgGvgGvgSo.",
        ".oSggggggggggSo.",
        ".oSgGvgGvgGvgSo.",
        ".oSggggggggggSo.",
        ".osSSSSSSSSSSso.",
        ".osssssssssssso.",
        ".oooooooooooooo.",
        "................",
    };

    static readonly string[] FireWarn =
    {
        "................",
        ".oooooooooooooo.",
        ".osSSSSSSSSSSso.",
        ".oSggggggggggSo.",
        ".oSgGrgGrgGrgSo.",
        ".oSgrRrgrRrgrSo.",
        ".oSgGrgGrgGrgSo.",
        ".oSggggggggggSo.",
        ".oSgGrgGrgGrgSo.",
        ".oSgrRrgrRrgrSo.",
        ".oSgGrgGrgGrgSo.",
        ".oSggggggggggSo.",
        ".osSSSSSSSSSSso.",
        ".osssssssssssso.",
        ".oooooooooooooo.",
        "................",
    };

    static readonly string[] FireOn =
    {
        "....f...f..f....",
        "...fyf.fyffyf...",
        "..fyyyffywyyyf..",
        ".fyywyyyywwyyyf.",
        ".ofywwyyywwwyfo.",
        ".ofyywwywwyyyfo.",
        ".oSfyywwwyyyfSo.",
        ".oSgfyyyyyyfgSo.",
        ".oSgGfyyyyfGgSo.",
        ".oSggfRRRRfggSo.",
        ".oSgGrRgGrRrgSo.",
        ".oSggggggggggSo.",
        ".osSSSSSSSSSSso.",
        ".osssssssssssso.",
        ".oooooooooooooo.",
        "................",
    };

    // k slit, a arrow tip in the slit
    static readonly string[] Slot =
    {
        "................",
        ".oooooooooooooo.",
        ".oSSSSSSSSSSSSo.",
        ".oSssssssssssSo.",
        ".oSsSSsssSSssSo.",
        ".oSssssssssssSo.",
        ".oSsssskkkkkkko.",
        ".oSsssskkkkkaao.",
        ".oSsssskkkkkkko.",
        ".oSssssssssssSo.",
        ".oSsSSsssSSssSo.",
        ".oSssssssssssSo.",
        ".oSSSSSSSSSSSSo.",
        ".osssssssssssso.",
        ".oooooooooooooo.",
        "................",
    };

    // 8x3, pointing right. b shaft, t tip, e fletch
    static readonly string[] Arrow =
    {
        "e.....t.",
        "ebbbbbtt",
        "e.....t.",
    };

    // p paper, P paper shade, n stamp green, N stamp light, x torn edge, l ink line
    static readonly string[] Ticket =
    {
        "................",
        "................",
        "................",
        ".oooooooooooooo.",
        ".opppppppopppPo.",
        ".oplllllppnnnPo.",
        ".opppppppnNNnPo.",
        ".oplllpppnNNnPo.",
        ".opppppppnnnpPo.",
        ".oplllllpopppPo.",
        ".oPPPPPPPoPPPPo.",
        ".oxoxoxoxoxoxoo.",
        "................",
        "................",
        "................",
        "................",
    };

    static Color32 C(int hex) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);

    static Color32 Px(char c)
    {
        switch (c)
        {
            case 'o': return C(0x141018);
            case 'g': return C(0x2A2A30);
            case 'G': return C(0x4A4A54);
            case 's': return C(0x5C5A60);
            case 'S': return C(0x7C7A80);
            case 'v': return C(0x101014);
            case 'r': return C(0xB8282A);
            case 'R': return C(0xFF5A3A);
            case 'y': return C(0xFFC83A);
            case 'w': return C(0xFFF6C8);
            case 'f': return C(0xF0701E);
            case 'k': return C(0x08080A);
            case 'a': return C(0xC8C8D0);
            case 'b': return C(0x8A6238);
            case 't': return C(0xD8D8E0);
            case 'e': return C(0xE04848);
            case 'p': return C(0xE8D2A0);
            case 'P': return C(0xB89A68);
            case 'n': return C(0x2E8A3A);
            case 'N': return C(0x8AE07A);
            case 'x': return C(0xE8D2A0);
            case 'l': return C(0x6A5038);
        }
        return new Color32(0, 0, 0, 0);
    }

    static Color32[] Pixels(string[] art)
    {
        int h = art.Length, w = art[0].Length;
        var px = new Color32[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++) px[(h - 1 - y) * w + x] = Px(art[y][x]);
        return px;
    }

    static void Save(Color32[] px, int w, int h, string path)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        t.SetPixels32(px);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, t.EncodeToPNG());
    }

    static Color32[] ReadSprite(string path, out int w, out int h)
    {
        var tex = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        w = tex != null ? tex.width : 16; h = tex != null ? tex.height : 16;
        if (tex == null) return null;
        var rt = RenderTexture.GetTemporary(w, h);
        Graphics.Blit(tex, rt);
        var prev = RenderTexture.active; RenderTexture.active = rt;
        var read = new Texture2D(w, h, TextureFormat.RGBA32, false);
        read.ReadPixels(new Rect(0, 0, w, h), 0, 0); read.Apply();
        RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
        return read.GetPixels32();
    }

    /// <summary>x8 preview on a dungeon-floor colour: Stage2 spikes (style reference), fire off/warn/on, arrow slot + arrow,
    /// then ticket beside the two scroll icons and the gem.</summary>
    public static string Preview()
    {
        const int S = 8, W = 120, H = 44;
        var big = new Color32[W * S * H * S];
        var floor = C(0x6A5642);
        var plate = C(0x2A2230);
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                var c = y < 22 ? plate : floor;
                for (int sy = 0; sy < S; sy++)
                    for (int sx = 0; sx < S; sx++) big[(y * S + sy) * W * S + x * S + sx] = c;
            }
        void Put(Color32[] src, int w, int h, int ox, int oy)
        {
            if (src == null) return;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    var c = src[y * w + x];
                    if (c.a < 128) continue;
                    // src row 0 = bottom; preview y grows downward from the top of the image file (file row 0 = bottom too)
                    for (int sy = 0; sy < S; sy++)
                        for (int sx = 0; sx < S; sx++) big[((oy + y) * S + sy) * W * S + (ox + x) * S + sx] = c;
                }
        }
        // Image rows count from the bottom, so the trap row (top of the picture) sits at y 25..41.
        Put(ReadSprite("Assets/Art/Dungeon/Stage2/Stage2_Spikes.png", out int sw, out int sh), sw, sh, 3, 25);
        Put(Pixels(FireOff), 16, 16, 23, 25);
        Put(Pixels(FireWarn), 16, 16, 43, 25);
        Put(Pixels(FireOn), 16, 16, 63, 25);
        Put(Pixels(Slot), 16, 16, 83, 25);
        Put(Pixels(Arrow), 8, 3, 104, 32);
        Put(ReadSprite("Assets/Resources/UI/Gems/UI_Icon_Gem.png", out _, out _), 16, 16, 3, 3);
        Put(ReadSprite("Assets/Resources/UI/Items/UI_Item_TeleportScroll.png", out _, out _), 16, 16, 23, 3);
        Put(ReadSprite("Assets/Resources/UI/Items/UI_Item_TeleportScrollVip.png", out _, out _), 16, 16, 43, 3);
        Put(Pixels(Ticket), 16, 16, 63, 3);
        Save(big, W * S, H * S, "Docs/WorldArt/Dungeon/preview/trap_candidates_x8.png");
        return "ok";
    }

    public static string Export()
    {
        const string T = "Assets/Resources/World/Dungeon/Traps/";
        Write(Pixels(FireOff), 16, 16, T + "Trap_Fire_Off.png");
        Write(Pixels(FireWarn), 16, 16, T + "Trap_Fire_Warn.png");
        Write(Pixels(FireOn), 16, 16, T + "Trap_Fire_On.png");
        Write(Pixels(Slot), 16, 16, T + "Trap_ArrowSlot.png");
        Write(Pixels(Arrow), 8, 3, T + "Trap_Arrow.png");
        // Same pixels as the approved Stage2 spikes; a Resources copy so build players can load it.
        var spike = ReadSprite("Assets/Art/Dungeon/Stage2/Stage2_Spikes.png", out int sw, out int sh);
        if (spike != null) Write(spike, sw, sh, T + "Trap_Spike.png");
        Write(Pixels(Ticket), 16, 16, "Assets/Resources/UI/Items/UI_Item_DungeonTicket.png");
        return "exported";
    }

    static void Write(Color32[] px, int w, int h, string path)
    {
        Save(px, w, h, path);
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
