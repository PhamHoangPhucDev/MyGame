using System.IO;
using UnityEngine;

/// <summary>World atlas art: one continent, the village in the middle and the six outdoor maps around it.
/// Regions come from a jittered nearest-centre split, so the fog masks reuse the same split. Run with script run.</summary>
public static class Atlas
{
    public const int W = 408, H = 308;
    const string Out = "Assets/Resources/UI/MapTravel/Atlas/";

    // Order: Village, Camp, Tropical, Frozen, Volcanic, Aquatic, Sky. Pixel centres, y down.
    public static readonly string[] Ids = { "Village", "Camp", "Tropical", "Frozen", "Volcanic", "Aquatic", "Sky" };
    public static readonly Vector2[] Centre =
    {
        new Vector2(204, 160), new Vector2(112, 128), new Vector2(104, 226), new Vector2(196, 58),
        new Vector2(304, 150), new Vector2(232, 252), new Vector2(330, 52),
    };
    static readonly float[] Reach = { 34, 70, 66, 72, 70, 74, 58 };

    static float Hash(int x, int y, int s)
    {
        unchecked
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + s * 2147483647);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
        }
    }

    static float Noise(float x, float y, int s)
    {
        int ix = Mathf.FloorToInt(x), iy = Mathf.FloorToInt(y);
        float fx = x - ix, fy = y - iy;
        fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
        float a = Hash(ix, iy, s), b = Hash(ix + 1, iy, s), c = Hash(ix, iy + 1, s), d = Hash(ix + 1, iy + 1, s);
        return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
    }

    static float Fbm(float x, float y, int s) => Noise(x / 24f, y / 24f, s) * 0.6f + Noise(x / 9f, y / 9f, s + 7) * 0.3f + Noise(x / 4f, y / 4f, s + 13) * 0.1f;

    /// <summary>Region index per pixel (y down), -1 = open sea. Sky (6) floats over the sea.</summary>
    public static int[] Regions()
    {
        var r = new int[W * H];
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                float jx = x + (Fbm(x, y, 3) - 0.5f) * 36f, jy = y + (Fbm(x, y, 5) - 0.5f) * 36f;
                int best = -1; float bd = float.MaxValue;
                for (int i = 0; i < Centre.Length; i++)
                {
                    float d = Vector2.Distance(new Vector2(jx, jy), Centre[i]) / Reach[i];
                    if (d < bd) { bd = d; best = i; }
                }
                r[y * W + x] = bd < 1f ? best : -1;
            }
        return r;
    }

    static Color32 C(int hex) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);

    static Color32 Paint(int region, int x, int y, int[] reg)
    {
        float n = Fbm(x, y, 11), d = Hash(x, y, 17);
        bool dith = ((x + y) & 1) == 0;
        switch (region)
        {
            case 0: // village: stone square, roofs
                return n > 0.55f ? C(0xC8B894) : C(0xB4A27E);
            case 1: // goblin camp forest
                return n > 0.5f ? C(0x3E7A3A) : C(0x356C33);
            case 2: // tropical jungle with palms
                return n > 0.5f ? C(0x5FA84A) : C(0x4E9440);
            case 3: // frozen: snow, ice and pines
                if (n < 0.36f) return dith ? C(0xA9D4EA) : C(0x8EC4E0);
                return n > 0.55f ? C(0xF2F6FA) : C(0xE0EAF2);
            case 4: // volcanic: dark rock with lava seams
                float seam = Mathf.Abs(Fbm(x * 1.6f, y * 1.6f, 29) - 0.5f);
                if (seam < 0.025f) return C(0xF2B03A);
                if (seam < 0.05f) return C(0xE8602A);
                return n > 0.5f ? C(0x5A4038) : C(0x46302C);
            case 5: // aquatic: shallow lagoon, sand islets, coral
                if (n > 0.62f) return C(0xE8D08A);
                if (n > 0.57f) return C(0xF4F0D8);
                return dith && d > 0.5f ? C(0x6CC8D6) : C(0x4FB6C8);
            case 6: // sky: cloud banks
                return n > 0.58f ? C(0xF4F4FA) : n > 0.45f ? C(0xDCDDF0) : C(0xC0C4E2);
        }
        // open sea
        return dith && Hash(x, y, 41) > 0.93f ? C(0x2E6A98) : (Fbm(x, y, 43) > 0.55f ? C(0x245C8A) : C(0x1E4E7A));
    }

    static Color32 Shade(Color32 c, float k) => new Color32((byte)(c.r * k), (byte)(c.g * k), (byte)(c.b * k), 255);

    public static Color32[] Continent(int[] reg)
    {
        var px = new Color32[W * H];
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                int r = reg[y * W + x];
                var c = Paint(r, x, y, reg);
                int up = y > 0 ? reg[(y - 1) * W + x] : -1, left = x > 0 ? reg[y * W + x - 1] : -1;
                int dn = y < H - 1 ? reg[(y + 1) * W + x] : -1, right = x < W - 1 ? reg[y * W + x + 1] : -1;
                if (r >= 0 && r != 6 && (up == -1 || left == -1 || dn == -1 || right == -1)) c = C(0xF4F0D8);          // surf line
                else if (r == -1 && (up >= 0 && up != 6 || left >= 0 && left != 6)) c = C(0x5FA8C8);                 // shallow rim
                else if (r == 6 && (dn == -1)) c = C(0x9A9CC8);                                                       // cloud underside
                else if (r >= 0 && ((up >= 0 && up != r) || (left >= 0 && left != r))) c = Shade(c, 0.62f);           // region border
                px[(H - 1 - y) * W + x] = c;                                                                           // PNG rows bottom-up
            }
        // dark frame
        for (int x = 0; x < W; x++) { px[x] = C(0x141018); px[(H - 1) * W + x] = C(0x141018); }
        for (int y = 0; y < H; y++) { px[y * W] = C(0x141018); px[y * W + W - 1] = C(0x141018); }
        return px;
    }

    static void Save(Color32[] px, int w, int h, string path)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        t.SetPixels32(px);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, t.EncodeToPNG());
    }

    public static string Preview()
    {
        var reg = Regions();
        var px = Continent(reg);
        AtlasStamps.All(px, reg);
        var big = new Color32[W * H * 4];
        for (int y = 0; y < H * 2; y++)
            for (int x = 0; x < W * 2; x++) big[y * W * 2 + x] = px[(y / 2) * W + x / 2];
        Save(big, W * 2, H * 2, "Docs/WorldArt/MapTravel/preview/atlas_candidate_x2.png");
        return "ok";
    }
}

public static class AtlasStamps
{
    static Color32 C(int hex) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);

    // Stamps drawn y-down; '.' keeps the ground.
    static readonly string[] Tree = { ".aa.", "abba", "abbc", ".cc.", ".tt." };
    static readonly string[] Pine = { "..s..", ".sas.", ".aab.", "aaabb", "..t.." };
    static readonly string[] Palm = { "a.a.a", ".aaa.", "a.t.a", "..t..", "..t.." };
    static readonly string[] House = { ".rrr.", "rrrrr", "wwdww", "wwdww" };
    static readonly string[] Coral = { "p.p", ".p.", "ppp" };
    static readonly string[] Cone =
    {
        "......llll......",
        ".....kLLLLk.....",
        "....kkkLLkkk....",
        "...kkkmkkkkkk...",
        "..kkmkkkkkkmkk..",
        ".kkkkkkmkkkkkkk.",
        "kkmkkkkkkkkmkkkk",
    };

    static void Stamp(Color32[] px, int[] reg, int region, string[] s, int ox, int oy, System.Func<char, Color32?> col)
    {
        for (int j = 0; j < s.Length; j++)
            for (int i = 0; i < s[j].Length; i++)
            {
                int x = ox + i, y = oy + j;
                if (x < 1 || y < 1 || x >= Atlas.W - 1 || y >= Atlas.H - 1 || reg[y * Atlas.W + x] != region) continue;
                var c = col(s[j][i]);
                if (c.HasValue) px[(Atlas.H - 1 - y) * Atlas.W + x] = c.Value;
            }
    }

    static float Hash(int x, int y, int s)
    {
        unchecked
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + s * 2147483647);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
        }
    }

    public static void All(Color32[] px, int[] reg)
    {
        // Sky casts a shadow on the sea below it.
        for (int y = 0; y < Atlas.H; y++)
            for (int x = 0; x < Atlas.W; x++)
            {
                int sy = y - 8, sx = x - 4;
                if (sy < 0 || sx < 0 || reg[y * Atlas.W + x] != -1 || reg[sy * Atlas.W + sx] != 6) continue;
                var c = px[(Atlas.H - 1 - y) * Atlas.W + x];
                px[(Atlas.H - 1 - y) * Atlas.W + x] = new Color32((byte)(c.r * 0.7f), (byte)(c.g * 0.7f), (byte)(c.b * 0.75f), 255);
            }
        for (int gy = 0; gy < Atlas.H; gy += 7)
            for (int gx = 0; gx < Atlas.W; gx += 7)
            {
                int x = gx + (int)(Hash(gx, gy, 1) * 4), y = gy + (int)(Hash(gx, gy, 2) * 3);
                if (x >= Atlas.W || y >= Atlas.H) continue;
                int r = reg[y * Atlas.W + x];
                float h = Hash(gx, gy, 3);
                if (r == 1 && h > 0.25f)
                    Stamp(px, reg, 1, Tree, x, y, ch => ch == 'a' ? C(0x5C9A48) : ch == 'b' ? C(0x3E7A3A) : ch == 'c' ? C(0x24461F) : ch == 't' ? C(0x5A3A24) : (Color32?)null);
                else if (r == 2 && h > 0.55f)
                    Stamp(px, reg, 2, Palm, x, y, ch => ch == 'a' ? C(0x2F7A3A) : ch == 't' ? C(0x8A5A34) : (Color32?)null);
                else if (r == 3 && h > 0.6f)
                    Stamp(px, reg, 3, Pine, x, y, ch => ch == 's' ? C(0xF4F8FC) : ch == 'a' ? C(0x3C6A5A) : ch == 'b' ? C(0x2A4C42) : ch == 't' ? C(0x4A3426) : (Color32?)null);
                else if (r == 5 && h > 0.88f)
                    Stamp(px, reg, 5, Coral, x, y, ch => ch == 'p' ? C(0xE07A8A) : (Color32?)null);
            }
        // Village: a cross of road and houses round the square.
        var v = Atlas.Centre[0];
        for (int y = 0; y < Atlas.H; y++)
            for (int x = 0; x < Atlas.W; x++)
                if (reg[y * Atlas.W + x] == 0 && (Mathf.Abs(x - v.x) < 3 || Mathf.Abs(y - v.y) < 3))
                    px[(Atlas.H - 1 - y) * Atlas.W + x] = ((x + y) & 1) == 0 ? C(0x9C8A6A) : C(0x8E7C5E);
        int[,] homes = { { -20, -18 }, { 8, -18 }, { -20, 8 }, { 8, 8 }, { -6, -26 }, { 16, -4 } };
        for (int k = 0; k < homes.GetLength(0); k++)
            Stamp(px, reg, 0, House, (int)v.x + homes[k, 0], (int)v.y + homes[k, 1],
                ch => ch == 'r' ? C(0xB04A3A) : ch == 'w' ? C(0xE8DCC0) : ch == 'd' ? C(0x5A3A24) : (Color32?)null);
        // Volcano in the middle of its land.
        var c0 = Atlas.Centre[4];
        Stamp(px, reg, 4, Cone, (int)c0.x - 8, (int)c0.y - 4,
            ch => ch == 'k' ? C(0x2E2220) : ch == 'm' ? C(0x46302C) : ch == 'L' ? C(0xF2B03A) : ch == 'l' ? C(0xE8602A) : (Color32?)null);
    }
}

public static class AtlasExport
{
    const string Out = "Assets/Resources/UI/MapTravel/Atlas/";

    static float Hash(int x, int y, int s)
    {
        unchecked
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + s * 2147483647);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
        }
    }

    static void Save(Color32[] px, string path)
    {
        var t = new Texture2D(Atlas.W, Atlas.H, TextureFormat.RGBA32, false);
        t.SetPixels32(px);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, t.EncodeToPNG());
    }

    /// <summary>Atlas_Continent.png and one translucent mist overlay per map region (Fog_Camp ... Fog_Sky).</summary>
    public static string Run()
    {
        var reg = Atlas.Regions();
        var px = Atlas.Continent(reg);
        AtlasStamps.All(px, reg);
        Save(px, Out + "Atlas_Continent.png");
        for (int r = 1; r < Atlas.Ids.Length; r++)
        {
            var fog = new Color32[Atlas.W * Atlas.H];
            for (int y = 0; y < Atlas.H; y++)
                for (int x = 0; x < Atlas.W; x++)
                {
                    bool inside = false;
                    for (int dy = -2; dy <= 2 && !inside; dy++)
                        for (int dx = -2; dx <= 2 && !inside; dx++)
                        {
                            int sx = x + dx, sy = y + dy;
                            if (sx >= 0 && sy >= 0 && sx < Atlas.W && sy < Atlas.H && reg[sy * Atlas.W + sx] == r) inside = true;
                        }
                    if (!inside) continue;
                    float n = Mathf.PerlinNoise(x / 14f + r * 7f, y / 10f) * 0.7f + Mathf.PerlinNoise(x / 5f, y / 5f + r) * 0.3f;
                    byte a = (byte)(n > 0.55f ? 170 : n > 0.4f ? 140 : 110);
                    byte v = (byte)(n > 0.55f ? 236 : n > 0.4f ? 214 : 190);
                    fog[(Atlas.H - 1 - y) * Atlas.W + x] = new Color32(v, v, (byte)Mathf.Min(255, v + 12), a);
                }
            Save(fog, Out + "Fog_" + Atlas.Ids[r] + ".png");
        }
        UnityEditor.AssetDatabase.Refresh();
        int n2 = 0;
        foreach (var path in Directory.GetFiles(Out, "*.png"))
        {
            var imp = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(path.Replace('\\', '/'));
            imp.textureType = UnityEditor.TextureImporterType.Sprite;
            imp.spriteImportMode = UnityEditor.SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 16;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = UnityEditor.TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.npotScale = UnityEditor.TextureImporterNPOTScale.None;
            imp.SaveAndReimport();
            n2++;
        }
        return "atlas files " + n2;
    }
}
