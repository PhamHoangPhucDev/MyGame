using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Art for Volcanic, Aquatic and Sky Field. Run outside Assets with:
// unity command script run --file Docs/WorldArt/Regions/tools/RegionArt.cs --entry RegionArt.All
// Each region is a deliberate recolour of an approved kit: every source pixel is classed (ground green, dirt,
// water, stone, leaf, bark) and moved onto that region's 4-step ramp by its brightness, so the pixel clusters,
// shading and outlines of the source art stay intact. Boss, statue and icons swap exact palette colours.
public static class RegionArt
{
    const string Root = "D:/My Doc You/Game01/My project/";
    const string Res = Root + "Assets/Resources/World/OutdoorMaps/";
    const string Docs = Root + "Docs/WorldArt/Regions/";

    static readonly Color32 Clear = new Color32(0, 0, 0, 0);
    static Color32 C(int r, int g, int b) => new Color32((byte)r, (byte)g, (byte)b, 255);

    sealed class Img
    {
        public readonly int w, h;
        public readonly Color32[] p;
        public Img(int w, int h) { this.w = w; this.h = h; p = new Color32[w * h]; }
        public void Set(int x, int y, Color32 c) { if ((uint)x < w && (uint)y < h) p[y * w + x] = c; }
        public Color32 Get(int x, int y) => (uint)x < w && (uint)y < h ? p[y * w + x] : Clear;
        public void Blit(Img src, int ox, int oy)
        {
            for (int y = 0; y < src.h; y++)
            for (int x = 0; x < src.w; x++)
            {
                var c = src.p[y * src.w + x];
                if (c.a > 0) Set(ox + x, oy + y, c);
            }
        }
        public void Save(string path, int scale)
        {
            var t = new Texture2D(w * scale, h * scale, TextureFormat.RGBA32, false);
            var o = new Color32[w * h * scale * scale];
            for (int y = 0; y < h * scale; y++)
            for (int x = 0; x < w * scale; x++)
                o[(h * scale - 1 - y) * w * scale + x] = p[(y / scale) * w + x / scale];
            t.SetPixels32(o);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, t.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(t);
        }
    }

    static Img Load(string path)
    {
        var t = new Texture2D(2, 2);
        t.LoadImage(File.ReadAllBytes(path));
        var img = new Img(t.width, t.height);
        var up = t.GetPixels32();
        for (int y = 0; y < t.height; y++)
        for (int x = 0; x < t.width; x++)
            img.p[y * t.width + x] = up[(t.height - 1 - y) * t.width + x];
        UnityEngine.Object.DestroyImmediate(t);
        return img;
    }

    // ---------- themes ----------
    sealed class Theme
    {
        public string id, treeSource;
        public Color32[] ground, path, water, rock, leaf, bark, cliff;
        public float accentHue;           // hue (0..1) for telegraph, crack and icons
        // boss and statue: Frozen palette roles mapped to this region
        public Color32[] shell;           // 5 steps, dark to light (Frozen deep ice .. I3)
        public Color32[] core;            // 4 steps (Frozen K0..K3)
        public Color32[] top;             // 3 steps (Frozen N1..N3)
        public Color32 eye, glow, mouth, ink;
    }

    static Color32[] R(params int[] v)
    {
        var a = new Color32[v.Length / 3];
        for (int i = 0; i < a.Length; i++) a[i] = C(v[i * 3], v[i * 3 + 1], v[i * 3 + 2]);
        return a;
    }

    static readonly Theme Volcanic = new Theme
    {
        id = "Volcanic", treeSource = "Camp",
        ground = R(40, 36, 42, 60, 54, 60, 82, 74, 78, 108, 98, 98),
        path = R(58, 42, 40, 86, 60, 52, 112, 80, 66, 138, 104, 84),
        water = R(168, 38, 20, 226, 92, 24, 252, 164, 46, 255, 230, 138),
        rock = R(34, 30, 36, 56, 50, 56, 82, 74, 80, 118, 108, 110),
        leaf = R(84, 22, 28, 140, 40, 34, 200, 80, 42, 248, 148, 68),
        bark = R(24, 20, 24, 42, 36, 40, 64, 56, 58, 90, 80, 78),
        cliff = R(30, 24, 30, 54, 38, 42, 82, 56, 54, 116, 82, 72),
        accentHue = 0.055f,
        shell = R(40, 18, 20, 70, 30, 30, 104, 48, 40, 150, 66, 44, 196, 98, 52),
        core = R(150, 36, 18, 212, 76, 22, 246, 136, 40, 255, 206, 110),
        top = R(70, 62, 66, 98, 88, 90, 130, 118, 116),
        eye = C(255, 196, 80), glow = C(255, 244, 190), mouth = C(255, 120, 30), ink = C(22, 14, 16),
    };

    static readonly Theme Aquatic = new Theme
    {
        id = "Aquatic", treeSource = "Tropical",
        ground = R(196, 168, 118, 218, 196, 146, 234, 216, 170, 246, 234, 198),
        path = R(156, 130, 94, 180, 156, 116, 200, 178, 138, 220, 202, 162),
        water = R(18, 92, 146, 28, 136, 178, 66, 186, 204, 168, 234, 236),
        rock = R(108, 94, 100, 144, 126, 122, 182, 164, 154, 218, 204, 190),
        leaf = R(14, 88, 94, 24, 124, 120, 52, 166, 146, 118, 212, 174),
        bark = R(94, 68, 50, 126, 94, 66, 158, 124, 86, 190, 158, 114),
        cliff = R(148, 108, 102, 184, 140, 126, 212, 176, 156, 236, 212, 192),
        accentHue = 0.49f,
        shell = R(10, 64, 84, 18, 104, 120, 34, 148, 152, 70, 196, 180, 156, 236, 216),
        core = R(150, 70, 90, 198, 102, 116, 236, 146, 146, 252, 202, 188),
        top = R(222, 206, 172, 238, 226, 196, 250, 244, 222),
        eye = C(255, 226, 120), glow = C(255, 250, 210), mouth = C(10, 40, 60), ink = C(12, 30, 40),
    };

    static readonly Theme Sky = new Theme
    {
        id = "Sky", treeSource = "Camp",
        ground = R(146, 186, 158, 176, 210, 178, 202, 228, 198, 228, 244, 224),
        path = R(168, 168, 194, 194, 194, 216, 216, 216, 234, 236, 236, 248),
        water = R(176, 194, 228, 206, 218, 242, 230, 236, 250, 252, 252, 255),
        rock = R(148, 144, 168, 180, 176, 198, 208, 204, 224, 234, 232, 246),
        leaf = R(146, 66, 116, 192, 100, 156, 230, 148, 194, 250, 204, 230),
        bark = R(108, 84, 94, 138, 110, 118, 168, 138, 146, 198, 172, 178),
        cliff = R(174, 162, 148, 204, 194, 178, 226, 218, 204, 244, 240, 230),
        accentHue = 0.13f,
        shell = R(120, 116, 150, 160, 158, 190, 198, 198, 224, 228, 228, 244, 252, 252, 255),
        core = R(176, 132, 40, 220, 172, 56, 246, 210, 96, 255, 240, 170),
        top = R(212, 224, 248, 232, 240, 252, 250, 252, 255),
        eye = C(120, 220, 255), glow = C(230, 250, 255), mouth = C(60, 70, 120), ink = C(40, 40, 72),
    };

    static readonly Theme[] Themes = { Volcanic, Aquatic, Sky };

    static Color32 Ramp(Color32[] r, float v)
    {
        v = Mathf.Clamp01(v);
        float f = v * (r.Length - 1);
        int i = Mathf.Min(r.Length - 2, (int)f);
        return Color32.Lerp(r[i], r[i + 1], f - i);
    }

    static Color32 Snap(Color32[] r, float v)
    {
        // nearest ramp step, keeping the pixel art's flat clusters (no new in-between colours)
        int i = Mathf.Clamp(Mathf.RoundToInt(Mathf.Clamp01(v) * (r.Length - 1)), 0, r.Length - 1);
        return r[i];
    }

    enum Mode { Ground, Tree, Cliff }

    static Color32 Recolor(Color32 c, Theme t, Mode mode)
    {
        if (c.a == 0) return c;
        Color.RGBToHSV(c, out float h, out float s, out float v);
        float deg = h * 360f;
        Color32[] ramp;
        float lo = 0.18f, span = 0.62f;
        if (mode == Mode.Cliff && s >= 0.12f && deg >= 150f && deg < 260f) ramp = t.water; // falls and foam
        else if (s >= 0.12f && deg >= 60f && deg < 185f) ramp = mode == Mode.Tree ? t.leaf : mode == Mode.Cliff ? t.leaf : t.ground;
        else if (s >= 0.12f && deg >= 185f && deg < 260f) ramp = t.water;
        else if (s >= 0.12f && deg >= 10f && deg < 60f) ramp = mode == Mode.Tree ? t.bark : t.path;
        else if (s >= 0.2f) ramp = t.leaf; // flowers, berries, coconuts: the region's accent foliage
        else ramp = mode == Mode.Cliff ? t.cliff : t.rock;
        var o = Snap(ramp, (v - lo) / span);
        o.a = c.a;
        return o;
    }

    static Img Recolored(Img src, Theme t, Mode m)
    {
        var o = new Img(src.w, src.h);
        for (int i = 0; i < src.p.Length; i++) o.p[i] = Recolor(src.p[i], t, m);
        return o;
    }

    static Img HueTo(Img src, float hue, float satMul = 1f)
    {
        var o = new Img(src.w, src.h);
        for (int i = 0; i < src.p.Length; i++)
        {
            var c = src.p[i];
            if (c.a == 0) { o.p[i] = c; continue; }
            Color.RGBToHSV(c, out float h, out float s, out float v);
            if (s < 0.15f) { o.p[i] = c; continue; }
            var n = (Color32)Color.HSVToRGB(hue, Mathf.Clamp01(s * satMul), v);
            n.a = c.a;
            o.p[i] = n;
        }
        return o;
    }

    // ---------- writing ----------
    static void Write(Img img, string assetRel, string twinRel)
    {
        string asset = "Assets/" + assetRel;
        img.Save(Root + asset, 1);
        UnityEditor.AssetDatabase.ImportAsset(asset, UnityEditor.ImportAssetOptions.ForceSynchronousImport);
        var src = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath("Assets/" + twinRel);
        var dst = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(asset);
        if (src == null || dst == null) throw new Exception("importer missing " + assetRel);
        var st = new UnityEditor.TextureImporterSettings();
        src.ReadTextureSettings(st);
        dst.SetTextureSettings(st);
        dst.SetPlatformTextureSettings(src.GetDefaultPlatformTextureSettings());
        dst.SaveAndReimport();
    }

    const string OM = "Resources/World/OutdoorMaps/";

    static int Kit(Theme t)
    {
        int n = 0;
        foreach (var file in Directory.GetFiles(Res + "Camp/Ground", "*.png"))
        {
            string name = Path.GetFileName(file);
            Write(Recolored(Load(file), t, Mode.Ground), OM + t.id + "/Ground/" + name, OM + "Camp/Ground/" + name);
            n++;
        }
        foreach (var file in Directory.GetFiles(Res + t.treeSource + "/Trees", "*.png"))
        {
            string name = Path.GetFileName(file);
            var m = name.StartsWith("Tree_Shadow") ? Mode.Ground : Mode.Tree;
            var img = Load(file);
            Write(name.StartsWith("Tree_Shadow") ? img : Recolored(img, t, m), OM + t.id + "/Trees/" + name, OM + "Camp/Trees/" + name);
            n++;
        }
        foreach (var file in Directory.GetFiles(Res + "Shared/Cliff", "*.png"))
        {
            string name = Path.GetFileName(file);
            Write(Recolored(Load(file), t, Mode.Cliff), OM + t.id + "/Cliff/" + name, OM + "Shared/Cliff/" + name);
            n++;
        }
        foreach (var name in new[] { "Rock_Cracked", "Rock_Rubble", "Sparkle" })
        {
            var src = Load(Res + "Tropical/Props/" + name + ".png");
            Write(name == "Sparkle" ? HueTo(src, t.accentHue) : Recolored(src, t, Mode.Cliff), OM + t.id + "/Props/" + name + ".png", OM + "Tropical/Props/" + name + ".png");
            n++;
        }
        // manifest: Camp rows moved to the region (props dropped), the cliff rows pointed at the region's cliff
        var o = new System.Text.StringBuilder();
        foreach (var line in File.ReadAllLines(Res + "Camp_ArtKit_Manifest.txt"))
        {
            if (line.StartsWith("Camp/Props/")) continue;
            string l = line.StartsWith("Camp/") ? t.id + "/" + line.Substring(5) : line;
            if (l.StartsWith("Shared/Cliff/")) l = t.id + "/Cliff/" + l.Substring(13);
            o.Append(l).Append('\n');
        }
        File.WriteAllText(Res + t.id + "_ArtKit_Manifest.txt", o.ToString());
        UnityEditor.AssetDatabase.ImportAsset("Assets/" + OM + t.id + "_ArtKit_Manifest.txt");
        return n;
    }

    // ---------- Frozen palette roles (FrozenArt.cs) ----------
    static readonly Color32 I0 = C(64, 112, 164), I1 = C(102, 158, 204), I2 = C(154, 204, 232), I3 = C(218, 244, 252), IDeep = C(44, 82, 132);
    static readonly Color32 K0 = C(68, 76, 100), K1 = C(96, 106, 132), K2 = C(130, 142, 168), K3 = C(172, 184, 206);
    static readonly Color32 N0 = C(150, 170, 198), N1 = C(198, 214, 232), N2 = C(226, 236, 246), N3 = C(250, 252, 255);
    static readonly Color32 Spark = C(236, 252, 255), FE = C(140, 236, 255), FGlow = C(236, 255, 255), FInk = C(24, 30, 52), FMouth = C(20, 40, 70);
    static readonly Color32 StatueInk = C(34, 46, 70);

    static Dictionary<int, Color32> Roles(Theme t)
    {
        var d = new Dictionary<int, Color32>();
        void Add(Color32 a, Color32 b) { d[Key(a)] = b; }
        Add(IDeep, t.shell[0]); Add(I0, t.shell[1]); Add(I1, t.shell[2]); Add(I2, t.shell[3]); Add(I3, t.shell[4]);
        Add(K0, t.core[0]); Add(K1, t.core[1]); Add(K2, t.core[2]); Add(K3, t.core[3]);
        Add(N0, t.top[0]); Add(N1, t.top[0]); Add(N2, t.top[1]); Add(N3, t.top[2]);
        Add(Spark, t.glow); Add(FE, t.eye); Add(FGlow, t.glow); Add(FInk, t.ink); Add(FMouth, t.mouth); Add(StatueInk, t.ink);
        return d;
    }

    static int Key(Color32 c) => (c.r << 16) | (c.g << 8) | c.b;

    // Exact palette swap; colours not in the table (blended shadows, flashes) move by hue only.
    static Img Swap(Img src, Theme t)
    {
        var d = Roles(t);
        var o = new Img(src.w, src.h);
        for (int i = 0; i < src.p.Length; i++)
        {
            var c = src.p[i];
            if (c.a == 0) { o.p[i] = c; continue; }
            if (d.TryGetValue(Key(c), out var n)) { n.a = c.a; o.p[i] = n; continue; }
            // hurt/death flashes are Frozen colours lerped toward white: find the nearest role and lerp the same way
            o.p[i] = NearestRole(c, d);
        }
        return o;
    }

    static Color32 NearestRole(Color32 c, Dictionary<int, Color32> d)
    {
        int best = -1; float bestD = float.MaxValue; float bestF = 0;
        foreach (var kv in d)
        {
            var a = new Color32((byte)(kv.Key >> 16), (byte)(kv.Key >> 8), (byte)kv.Key, 255);
            // c = a + (255 - a) * f for some f: estimate f from the brightest channel gap
            for (int k = 0; k <= 10; k++)
            {
                float f = k / 10f;
                float dr = a.r + (255 - a.r) * f - c.r, dg = a.g + (255 - a.g) * f - c.g, db = a.b + (255 - a.b) * f - c.b;
                float dd = dr * dr + dg * dg + db * db;
                if (dd < bestD) { bestD = dd; best = kv.Key; bestF = f; }
            }
        }
        var m = d[best];
        var o = new Color32((byte)(m.r + (255 - m.r) * bestF), (byte)(m.g + (255 - m.g) * bestF), (byte)(m.b + (255 - m.b) * bestF), c.a);
        return o;
    }

    static readonly Dictionary<string, (string folder, string decor, string icon, string iconSrc)> Names = new Dictionary<string, (string, string, string, string)>
    {
        { "Volcanic", ("MagmaTitan", "DC_VolcStatue", "UI_Item_MagmaBlade", "UI_Item_TrainingBlade") },
        { "Aquatic", ("CoralTitan", "DC_AquaStatue", "UI_Item_TidePearl", "UI_Item_WardenCharm") },
        { "Sky", ("StormTitan", "DC_SkyStatue", "UI_Item_StormPlate", "UI_Item_FrostMail") },
    };

    static void Decor(Theme t)
    {
        var n = Names[t.id];
        Write(Swap(Load(Root + "Assets/Resources/World/HomeDistrict/Garden/DC_FrostStatue.png"), t),
            "Resources/World/HomeDistrict/Garden/" + n.decor + ".png", "Resources/World/HomeDistrict/Garden/DC_FrostStatue.png");
    }

    static void Icon(Theme t)
    {
        var n = Names[t.id];
        string dir = "Art/UI/Game01/Icons/Items/";
        var src = Load(Root + "Assets/" + dir + n.iconSrc + ".png");
        var img = n.iconSrc == "UI_Item_FrostMail" ? Swap(src, t) : HueTo(src, t.accentHue, 1.15f);
        Write(img, dir + n.icon + ".png", dir + n.iconSrc + ".png");
    }

    static void Boss(Theme t)
    {
        var n = Names[t.id];
        string src = Root + "Assets/Art/Rebuild/R2C/Monsters/FrostColossus/FrostColossus_";
        string dir = Root + "Assets/Art/Rebuild/R2C/Monsters/" + n.folder + "/";
        Directory.CreateDirectory(dir);
        Swap(Load(src + "Sheet.png"), t).Save(dir + n.folder + "_Sheet.png", 1);
        HueTo(Load(src + "Telegraph.png"), t.accentHue).Save(dir + n.folder + "_Telegraph.png", 1);
        HueTo(Load(src + "Crack.png"), t.accentHue).Save(dir + n.folder + "_Crack.png", 1);
    }

    /// <summary>One review sheet per region: ground fills, trees, bush, cliff, secret props, statue, boss idle, icon.</summary>
    static void Preview(Theme t)
    {
        var n = Names[t.id];
        string r = Res + t.id + "/";
        var sheet = new Img(420, 150);
        var fill = Load(r + "Ground/Fill_Grass.png");
        var path = Load(r + "Ground/Fill_Dirt.png");
        var water = Load(r + "Ground/Fill_Water.png");
        for (int y = 0; y < sheet.h; y++)
        for (int x = 0; x < sheet.w; x++)
        {
            var src = x > 300 && y > 100 ? water : (x / 16 + y / 16) % 7 == 3 ? path : fill;
            sheet.p[y * sheet.w + x] = src.Get(x % 16 + 16 * ((x / 16 + y / 16) % 4), y % 16);
        }
        var cliff = Load(r + "Cliff/Cliff_Face.png");
        for (int x = 0; x < 420; x += 16) sheet.Blit(Crop(cliff, 0, 0, 16, 56), x, -20);
        int px = 6;
        foreach (var tree in new[] { "Tree_Teal", "Tree_LeafDark", "Tree_TealCool" })
        {
            var tr = Load(r + "Trees/" + tree + "_Trunk.png"); var ca = Load(r + "Trees/" + tree + "_Canopy.png");
            sheet.Blit(tr, px - 10, 72); sheet.Blit(ca, px - 10, 72); px += 60;
        }
        sheet.Blit(Load(r + "Trees/Bush_Leaf.png"), 186, 112);
        sheet.Blit(Load(r + "Props/Rock_Cracked.png"), 226, 98);
        sheet.Blit(Load(r + "Cliff/Waterfall.png").CropFrame(20, 48), 284, 32);
        sheet.Blit(Load(Root + "Assets/Resources/World/HomeDistrict/Garden/" + n.decor + ".png"), 312, 96);
        var boss = Load(Root + "Assets/Art/Rebuild/R2C/Monsters/" + n.folder + "/" + n.folder + "_Sheet.png");
        sheet.Blit(Crop(boss, 0, 0, 64, 64), 336, 66);
        sheet.Blit(Load(Root + "Assets/Art/UI/Game01/Icons/Items/" + n.icon + ".png"), 400, 130);
        sheet.Save(Docs + t.id.ToLowerInvariant() + "_preview.png", 3);
    }

    static Img Crop(Img src, int x0, int y0, int w, int h)
    {
        var o = new Img(w, h);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) o.p[y * w + x] = src.Get(x0 + x, y0 + y);
        return o;
    }

    static Img CropFrame(this Img src, int w, int h) => Crop(src, 0, 0, w, h);

    public static string All()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var t in Themes)
        {
            int n = Kit(t);
            Decor(t);
            Icon(t);
            Boss(t);
            sb.Append(t.id).Append('=').Append(n).Append(' ');
        }
        UnityEditor.AssetDatabase.Refresh();
        foreach (var t in Themes) Preview(t);
        return sb.ToString();
    }

    public static string Previews()
    {
        foreach (var t in Themes) Preview(t);
        return "ok";
    }
}
