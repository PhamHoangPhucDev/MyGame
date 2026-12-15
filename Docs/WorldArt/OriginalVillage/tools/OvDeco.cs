// GAME01 Original Village decoration pass (clip-style palette). Original art. Needs OvArt/OvGround/OvTown/OvRef.
// $T="Docs\WorldArt\OriginalVillage\tools"; Add-Type -Path "$T\OvArt.cs","$T\OvBuildings.cs","$T\OvPeople.cs","$T\OvGround.cs","$T\OvTown.cs","$T\OvRef.cs","$T\OvDeco.cs" -ReferencedAssemblies System.Drawing; [Ov]::RunDeco("Assets\Resources\World\OriginalVillage")
using System;
using System.Drawing;
using System.IO;

public static partial class Ov
{
    static readonly Color DOut = C(0x3A2A26);                       // soft dark outline used by the clip props
    static readonly Color DWood = C(0x9C6A44), DWoodLt = C(0xB88458), DWoodDk = C(0x6E4630);
    static readonly Color DStone = C(0x9A948C), DStoneLt = C(0xB2ACA4), DStoneDk = C(0x6E6862);
    static readonly Color DWater = C(0x5E9AB4), DWaterLt = C(0x8CC0D4);
    static readonly Color DRoof = C(0xB4483A), DRoofDk = C(0x84302A);

    // 40 x 46 well: stone ring, water, two posts and a little red roof (pivot bottom centre)
    public static Px Well()
    {
        var px = new Px(40, 46);
        // ring (front face) and top
        px.R(6, 30, 28, 14, DStone);
        for (int x = 6; x < 34; x += 7) { px.VL(x, 30, 43, DStoneDk); }
        px.HL(6, 33, 36, DStoneDk); px.HL(6, 33, 30, DStoneLt);
        px.R(5, 25, 30, 6, DStoneLt); px.R(9, 26, 22, 4, DWater); px.HL(10, 20, 27, DWaterLt); px.HL(5, 34, 30, DStoneDk);
        // posts + roof
        px.R(7, 8, 3, 18, DWood); px.VL(7, 8, 25, DWoodLt); px.R(30, 8, 3, 18, DWoodDk);
        px.HL(8, 31, 13, DWoodDk);                                 // crossbar
        px.VL(20, 14, 22, C(0x6A5A50)); px.R(18, 22, 5, 4, DWood); px.HL(18, 22, 22, DWoodLt);   // rope + bucket
        for (int y = 0; y < 9; y++) px.HL(19 - y * 2, 20 + y * 2, y + 1, y < 2 ? C(0xCC604A) : (y % 3 == 2 ? DRoofDk : DRoof));
        px.Outline(DOut);
        return px;
    }

    // 32 x 18 wooden planter box with flowers
    public static Px Planter(int seed)
    {
        var px = new Px(32, 18);
        px.R(2, 9, 28, 8, DWood); px.HL(2, 29, 9, DWoodLt); px.HL(2, 29, 16, DWoodDk); px.VL(10, 10, 16, DWoodDk); px.VL(20, 10, 16, DWoodDk);
        Color[] fl = { FlPink, FlYellow, FlWhite, FlPurple, Red };
        for (int i = 0; i < 9; i++)
        {
            int x = 4 + i * 3, y = 3 + Hash(i, 1, seed) % 4;
            px.S(x, y + 2, RLeafA[3]); px.S(x, y + 3, RLeafA[3]); px.S(x + 1, y + 3, RLeafA[2]); px.S(x - 1, y + 4, RLeafA[2]); px.S(x, y + 5, RLeafA[3]);
            var c = fl[Hash(i, 2, seed) % fl.Length];
            px.S(x, y, c); px.S(x - 1, y + 1, c); px.S(x + 1, y + 1, c); px.S(x, y + 1, FlYellow == c ? FlWhite : FlYellow);
        }
        px.Outline(DOut);
        return px;
    }

    // 32 x 20 picket fence section (repeatable along x)
    public static Px Fence()
    {
        var px = new Px(32, 20);
        px.HL(0, 31, 8, DWoodDk); px.HL(0, 31, 9, DWood); px.HL(0, 31, 14, DWoodDk); px.HL(0, 31, 15, DWood);
        for (int x = 1; x < 32; x += 6)
        {
            px.R(x, 3, 4, 16, DWood); px.VL(x, 3, 18, DWoodLt); px.VL(x + 3, 3, 18, DWoodDk);
            px.S(x + 1, 2, DWood); px.S(x + 2, 2, DWood);
        }
        px.Outline(DOut);
        return px;
    }

    // 32 x 20 bench
    public static Px Bench()
    {
        var px = new Px(32, 20);
        px.R(2, 3, 28, 4, DWood); px.HL(2, 29, 3, DWoodLt);           // back rest
        px.R(2, 10, 28, 4, DWood); px.HL(2, 29, 10, DWoodLt); px.HL(2, 29, 13, DWoodDk);
        px.R(4, 7, 2, 12, DWoodDk); px.R(26, 7, 2, 12, DWoodDk); px.R(4, 14, 2, 5, DWoodDk); px.R(26, 14, 2, 5, DWoodDk);
        px.Outline(DOut);
        return px;
    }

    // 16 x 40 street lamp, clip palette
    public static Px LampRef()
    {
        var px = new Px(16, 40);
        var iron = C(0x3E3A3C); var ironLt = C(0x5E5A5C);
        px.R(5, 36, 6, 3, iron); px.R(7, 12, 2, 25, iron); px.VL(7, 12, 36, ironLt);
        px.HL(4, 11, 11, iron); px.HL(5, 10, 3, iron); px.S(7, 2, iron); px.S(8, 2, iron); px.S(7, 1, iron); px.S(8, 1, iron);
        px.R(5, 4, 6, 7, C(0xF4D47A)); px.R(6, 5, 4, 4, C(0xFFF2B8)); px.VL(5, 4, 10, iron); px.VL(10, 4, 10, iron);
        px.Outline(DOut);
        return px;
    }

    // small props: 0 sack pile, 1 hay bale, 2 rock cluster, 3 stump, 4 crate stack of pumpkins
    public static Px Small(int kind)
    {
        var px = new Px(24, 18);
        switch (kind)
        {
            case 0:
                px.R(3, 7, 9, 10, C(0xD8C49A)); px.HL(3, 11, 7, C(0xE8D8B4)); px.VL(11, 8, 16, C(0xB8A47A)); px.HL(6, 8, 6, C(0xB8A47A));
                px.R(12, 9, 9, 8, C(0xCCB68A)); px.HL(12, 20, 9, C(0xE0CEA6)); px.VL(20, 10, 16, C(0xAC9670));
                break;
            case 1:
                px.R(2, 6, 20, 11, C(0xD8B45A)); px.HL(2, 21, 6, C(0xEACB78)); px.HL(2, 21, 16, C(0xB08E3E));
                px.VL(8, 6, 16, C(0x8C6A2A)); px.VL(16, 6, 16, C(0x8C6A2A));
                for (int i = 0; i < 6; i++) px.S(3 + i * 3, 9 + i % 3, C(0xB08E3E));
                break;
            case 2:
                px.R(2, 9, 10, 7, DStone); px.HL(3, 10, 9, DStoneLt); px.HL(2, 11, 15, DStoneDk); px.R(9, 12, 3, 3, DStoneDk);
                px.R(12, 11, 9, 5, DStone); px.HL(13, 19, 11, DStoneLt); px.HL(12, 20, 15, DStoneDk);
                px.S(6, 12, RLeafB[2]); px.S(7, 12, RLeafB[2]); px.S(15, 13, RLeafB[2]);
                break;
            case 3:
                px.R(6, 8, 12, 8, RBark); px.VL(6, 8, 15, RBarkLt); px.VL(17, 8, 15, RBarkDk); px.R(4, 15, 16, 2, RBarkDk);
                px.R(6, 5, 12, 4, C(0xD2A27A)); px.HL(7, 16, 5, C(0xDCB088)); px.HL(8, 15, 7, C(0xB08766));
                break;
            case 4:
                px.R(2, 8, 20, 9, DWood); px.HL(2, 21, 8, DWoodLt); px.HL(2, 21, 16, DWoodDk); px.VL(11, 8, 16, DWoodDk);
                for (int i = 0; i < 3; i++) { int x = 4 + i * 6; px.R(x, 3, 5, 5, C(0xE0843A)); px.HL(x + 1, x + 3, 3, C(0xF0A458)); px.S(x + 2, 2, RLeafA[3]); }
                break;
        }
        px.Outline(DOut);
        return px;
    }

    // 16 x 16 tall grass tuft (darker sage blades), transparent
    public static Px TallGrass(int seed)
    {
        var px = new Px(16, 16);
        for (int i = 0; i < 7; i++)
        {
            int x = 3 + i * 2 - (i % 2), h = 4 + Hash(i, 3, seed) % 5;
            for (int k = 0; k < h; k++) px.S(x + (k > h - 2 && i % 2 == 0 ? 1 : 0), 14 - k, k == h - 1 ? RGrassLt : (k < 2 ? RGrassRim : RGrassDk));
        }
        return px;
    }

    // review sheet: every prop on the clip grass + a slab strip, x3
    public static void PreviewDeco(string outPng)
    {
        var o = new Px(256, 112);
        var gr = GrassRef(8);
        for (int y = 0; y < o.H; y++) for (int x = 0; x < o.W; x++) o.S(x, y, gr.G(x % 64, y % 64));
        for (int y = 88; y < 112; y++) for (int x = 0; x < 256; x++) o.S(x, y, SlabRef(Hash(x / 16, y / 16, 5)).G(x % 16, y % 16));
        Feet(o, Well(), 28, 60); Feet(o, LampRef(), 62, 60); Feet(o, Bench(), 92, 60);
        Feet(o, Planter(2), 132, 60); Feet(o, Fence(), 172, 50); Feet(o, Fence(), 204, 50);
        Feet(o, TallGrass(1), 236, 52); Feet(o, TallGrass(2), 248, 62);
        for (int k = 0; k < 5; k++) Feet(o, Small(k), 20 + k * 28, 84);
        Feet(o, BushRef(0), 170, 84); Feet(o, BushRef(1), 214, 84);
        Feet(o, Planter(5), 40, 108); Feet(o, Small(4), 120, 108); Feet(o, LampRef(), 200, 108);
        var big = new Px(o.W * 3, o.H * 3);
        for (int y = 0; y < big.H; y++) for (int x = 0; x < big.W; x++) big.P[x, y] = o.P[x / 3, y / 3];
        big.Save(outPng);
    }

    public static void RunDeco(string assetDir)
    {
        Well().Save(Path.Combine(assetDir, "OV_Well.png"));
        LampRef().Save(Path.Combine(assetDir, "OV_LampV3.png"));
        Bench().Save(Path.Combine(assetDir, "OV_Bench.png"));
        Planter(2).Save(Path.Combine(assetDir, "OV_Planter_A.png"));
        Planter(5).Save(Path.Combine(assetDir, "OV_Planter_B.png"));
        Fence().Save(Path.Combine(assetDir, "OV_Fence.png"));
        string[] small = { "Sacks", "Hay", "Rocks", "Stump", "Pumpkins" };
        for (int k = 0; k < 5; k++) Small(k).Save(Path.Combine(assetDir, "OV_" + small[k] + ".png"));
        TallGrass(1).Save(Path.Combine(assetDir, "OV_TallGrass_0.png"));
        TallGrass(2).Save(Path.Combine(assetDir, "OV_TallGrass_1.png"));
    }
}
