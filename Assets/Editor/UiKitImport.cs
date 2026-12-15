#if UNITY_EDITOR
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace GameplayPrototype.EditorTools
{
    public static class UiKitImport
    {
        const string ArtRoot = "Assets/Art/UI/Game01";
        const string Manifest = "Docs/UI/GAME01_UI_ASSET_MANIFEST.csv";

        [MenuItem("Game01/Import UI Kit")]
        public static void ApplyMenu()
        {
            Debug.Log(Apply());
            Debug.Log(RebuildCatalog());
        }

        const string CatalogPath = "Assets/Resources/UI/UiStyleCatalog.asset";
        const string PixelFontGuid = "f8b59729f1212134b96390bb3c14ec84";

        [MenuItem("Game01/Rebuild UI Style Catalog")]
        public static void RebuildCatalogMenu() => Debug.Log(RebuildCatalog());

        /// <summary>Fills the runtime catalog (loaded from Resources at play time) with every kit sprite and the pixel font.</summary>
        public static string RebuildCatalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<UiStyleCatalog>(CatalogPath);
            if (catalog == null)
            {
                Directory.CreateDirectory("Assets/Resources/UI");
                catalog = ScriptableObject.CreateInstance<UiStyleCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }
            var list = new System.Collections.Generic.List<UiStyleCatalog.Entry>();
            foreach (string guid in AssetDatabase.FindAssets("t:Sprite", new[] { ArtRoot }))
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(guid));
                if (sprite != null) list.Add(new UiStyleCatalog.Entry { name = sprite.name, sprite = sprite });
            }
            list.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            catalog.sprites.Clear();
            catalog.sprites.AddRange(list);
            var font = AssetDatabase.LoadAssetAtPath<Font>(AssetDatabase.GUIDToAssetPath(PixelFontGuid));
            if (font != null) catalog.font = font;
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            return "UI style catalog: " + list.Count + " sprites, font " + (catalog.font != null ? catalog.font.name : "missing");
        }

        public static string Apply()
        {
            var borders = ReadBorders();
            int png = 0, sliced = 0, missing = 0;
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { ArtRoot });
            var seen = new System.Collections.Generic.HashSet<string>();
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (!path.EndsWith(".png")) continue;
                png++;
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.alphaIsTransparency = true;
                importer.spritePixelsPerUnit = 100f;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.filterMode = FilterMode.Point;
                importer.SetTextureSettings(settings);
                string name = Path.GetFileNameWithoutExtension(path);
                seen.Add(name);
                if (borders.TryGetValue(name, out Vector4 border))
                {
                    importer.spriteBorder = border;
                    sliced++;
                }
                importer.SaveAndReimport();
            }
            foreach (var name in borders.Keys)
                if (!seen.Contains(name)) missing++;
            AssetDatabase.SaveAssets();
            return "png=" + png + " sliced=" + sliced + " missing=" + missing + " borders=" + borders.Count;
        }

        static System.Collections.Generic.Dictionary<string, Vector4> ReadBorders()
        {
            var map = new System.Collections.Generic.Dictionary<string, Vector4>();
            string full = Path.Combine(Directory.GetCurrentDirectory(), Manifest);
            if (!File.Exists(full)) return map;
            var rx = new Regex(@"9-slice border L,T,R,B = (\d+),(\d+),(\d+),(\d+)");
            foreach (string line in File.ReadAllLines(full))
            {
                var match = rx.Match(line);
                if (!match.Success) continue;
                int file = line.IndexOf("export/");
                if (file < 0) continue;
                int end = line.IndexOf(".png", file);
                if (end < 0) continue;
                string name = Path.GetFileNameWithoutExtension(line.Substring(file, end - file));
                float l = float.Parse(match.Groups[1].Value);
                float t = float.Parse(match.Groups[2].Value);
                float r = float.Parse(match.Groups[3].Value);
                float b = float.Parse(match.Groups[4].Value);
                map[name] = new Vector4(l, b, r, t);
            }
            return map;
        }
    }
}
#endif
