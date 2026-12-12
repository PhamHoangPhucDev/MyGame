using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using GameplayPrototype;

/// <summary>
/// Frozen Field mini boss: slices the Frost Colossus sheet (drawn by Docs/WorldArt/Frozen/tools/FrozenArt.cs),
/// builds its animator and adds a "Frost Colossus" row to the R2C roster. Other roster rows are kept as they are.
/// </summary>
public static class R2CFrozenBossSetup
{
    public const string Label = "Frost Colossus";
    const string Dir = "Assets/Art/Rebuild/R2C/Monsters/FrostColossus";
    const string RosterPath = "Assets/Resources/R2C/R2CMonsterRoster.asset";
    const int Cell = 64;

    // Same order as FrozenArt.BossAnims: anim, frames, fps, loop. Rows are anim * 3 + view.
    static readonly (string anim, int frames, int fps, bool loop)[] Anims =
    {
        ("Idle", 4, 5, true), ("Walk", 4, 6, true), ("Attack", 4, 8, false), ("Hurt", 2, 10, false), ("Death", 4, 6, false)
    };
    static readonly string[] Views = { "Down", "Up", "Side" };

    [MenuItem("Game01/R2C/Frozen Boss Import")]
    public static void Import() => Run();

    public static string Run()
    {
        string sheet = Dir + "/FrostColossus_Sheet.png";
        SliceSheet(sheet);
        var ring = SliceRow(Dir + "/FrostColossus_Telegraph.png", "FrostColossus_Telegraph", 128, 128, 6, new Vector2(0.5f, 0.5f));
        var crack = SliceRow(Dir + "/FrostColossus_Crack.png", "FrostColossus_Crack", 96, 48, 1, new Vector2(0.5f, 0.5f));
        var ctrl = BuildController(LoadSprites(sheet));

        var roster = AssetDatabase.LoadAssetAtPath<R2CMonsterRoster>(RosterPath);
        var list = new List<R2CMonsterDef>();
        if (roster.monsters != null)
            foreach (var m in roster.monsters)
                if (m == null || m.label == null || !m.label.StartsWith(Label)) list.Add(m);
        list.Add(new R2CMonsterDef
        {
            label = Label,
            controller = ctrl,
            hp = 260,
            damage = 10,
            speed = 1.2f,
            aggro = 6f,
            meleeRange = 2.6f,
            cooldown = 2.6f,
            colliderSize = new Vector2(1.6f, 0.6f),
            bossBar = true,
            telegraph = ring,
            crack = crack[0],
            slamDamage = 18,
            slamRadius = 2.8f
        });
        roster.monsters = list.ToArray();
        EditorUtility.SetDirty(roster);
        AssetDatabase.SaveAssets();
        return "roster=" + list.Count + " states=" + ctrl.layers[0].stateMachine.states.Length;
    }

    static void SliceSheet(string path)
    {
        var imp = Prepare(path);
        int texH = Cell * Anims.Length * Views.Length;
        var rects = new List<SpriteRect>();
        for (int a = 0; a < Anims.Length; a++)
            for (int v = 0; v < Views.Length; v++)
                for (int f = 0; f < Anims[a].frames; f++)
                {
                    int row = a * Views.Length + v;
                    rects.Add(new SpriteRect
                    {
                        name = "FrostColossus_" + Anims[a].anim + "_" + Views[v] + "_" + f,
                        rect = new Rect(f * Cell, texH - (row + 1) * Cell, Cell, Cell),
                        alignment = SpriteAlignment.Custom,
                        pivot = new Vector2(0.5f, 4f / Cell),
                        spriteID = GUID.Generate()
                    });
                }
        Apply(imp, rects);
    }

    static Sprite[] SliceRow(string path, string prefix, int w, int h, int cols, Vector2 pivot)
    {
        var imp = Prepare(path);
        var rects = new List<SpriteRect>();
        for (int i = 0; i < cols; i++)
            rects.Add(new SpriteRect
            {
                name = cols == 1 ? prefix : prefix + "_" + i,
                rect = new Rect(i * w, 0, w, h),
                alignment = SpriteAlignment.Custom,
                pivot = pivot,
                spriteID = GUID.Generate()
            });
        Apply(imp, rects);
        var all = LoadSprites(path);
        var a = new Sprite[cols];
        for (int i = 0; i < cols; i++) a[i] = all[cols == 1 ? prefix : prefix + "_" + i];
        return a;
    }

    static TextureImporter Prepare(string path)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Multiple;
        imp.spritePixelsPerUnit = 16;
        imp.filterMode = FilterMode.Point;
        imp.mipmapEnabled = false;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.alphaIsTransparency = true;
        imp.wrapMode = TextureWrapMode.Clamp;
        var s = new TextureImporterSettings();
        imp.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect;
        s.spritePixelsPerUnit = 16;
        imp.SetTextureSettings(s);
        imp.SaveAndReimport();
        return imp;
    }

    static void Apply(TextureImporter imp, List<SpriteRect> rects)
    {
        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var dp = factory.GetSpriteEditorDataProviderFromObject(imp);
        dp.InitSpriteEditorDataProvider();
        dp.SetSpriteRects(rects.ToArray());
        var names = dp.GetDataProvider<ISpriteNameFileIdDataProvider>();
        var pairs = new List<SpriteNameFileIdPair>();
        foreach (var r in rects) pairs.Add(new SpriteNameFileIdPair(r.name, r.spriteID));
        names.SetNameFileIdPairs(pairs);
        dp.Apply();
        imp.SaveAndReimport();
    }

    static Dictionary<string, Sprite> LoadSprites(string path)
    {
        var d = new Dictionary<string, Sprite>();
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(path))
            if (o is Sprite s) d[s.name] = s;
        return d;
    }

    static AnimatorController BuildController(Dictionary<string, Sprite> sprites)
    {
        string path = Dir + "/FrostColossus.controller";
        if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
        var sm = ctrl.layers[0].stateMachine;
        AnimatorState idle = null;
        foreach (var (anim, count, fps, loop) in Anims)
            foreach (var view in Views)
            {
                var frames = new List<Sprite>();
                for (int i = 0; i < count; i++)
                {
                    if (!sprites.TryGetValue("FrostColossus_" + anim + "_" + view + "_" + i, out var sp))
                        throw new System.Exception("[Frozen boss] missing frame " + anim + " " + view + " " + i);
                    frames.Add(sp);
                }
                var state = sm.AddState(anim + "_" + view);
                state.motion = Clip(anim, view, frames, fps, loop);
                if (anim == "Idle" && view == "Down") idle = state;
            }
        sm.defaultState = idle;
        EditorUtility.SetDirty(ctrl);
        return ctrl;
    }

    static AnimationClip Clip(string anim, string view, List<Sprite> frames, int fps, bool loop)
    {
        string path = Dir + "/FrostColossus_" + anim + "_" + view + ".anim";
        if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
        var clip = new AnimationClip { name = anim + "_" + view, frameRate = 60 };
        var keys = new ObjectReferenceKeyframe[loop ? frames.Count : frames.Count + 1];
        for (int i = 0; i < frames.Count; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i / (float)fps, value = frames[i] };
        if (!loop)
            keys[frames.Count] = new ObjectReferenceKeyframe { time = frames.Count / (float)fps, value = frames[frames.Count - 1] };
        AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
        var st = AnimationUtility.GetAnimationClipSettings(clip);
        st.loopTime = loop;
        st.stopTime = (loop ? frames.Count : frames.Count + 1) / (float)fps;
        AnimationUtility.SetAnimationClipSettings(clip, st);
        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }
}
