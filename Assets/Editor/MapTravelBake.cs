using System.IO;
using UnityEditor;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Bakes one 1 px-per-cell thumbnail per outdoor map for the world atlas, so the atlas never
    /// needs to build a map at runtime (CampMap refuses that while a map is live). Run through script run.</summary>
    public static class MapTravelBake
    {
        public const string Dir = "Assets/Resources/UI/MapTravel/Atlas/";

        public static string Thumbs()
        {
            int n = 0;
            foreach (var p in TravelDialog.Places)
            {
                if (!CampMap.BakeMinimap(p.id, out var cells, out _, out int nx, out int ny)) return "bake refused " + p.id;
                var t = new Texture2D(nx, ny, TextureFormat.RGBA32, false);
                var px = new Color32[nx * ny];
                for (int y = 0; y < ny; y++)
                    for (int x = 0; x < nx; x++) px[(ny - 1 - y) * nx + x] = cells[y * nx + x];
                t.SetPixels32(px);
                string path = Dir + "Thumb_" + p.id + ".png";
                File.WriteAllBytes(path, t.EncodeToPNG());
                AssetDatabase.ImportAsset(path);
                var imp = (TextureImporter)AssetImporter.GetAtPath(path);
                imp.textureType = TextureImporterType.Sprite;
                imp.spritePixelsPerUnit = 16;
                imp.filterMode = FilterMode.Point;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.mipmapEnabled = false;
                imp.npotScale = TextureImporterNPOTScale.None;
                imp.isReadable = false;
                imp.SaveAndReimport();
                n++;
            }
            return "thumbs " + n;
        }
    }
}
