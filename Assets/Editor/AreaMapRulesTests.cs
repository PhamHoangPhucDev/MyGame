using UnityEngine;

namespace GameplayPrototype.EditorTools
{
    public static class AreaMapRulesTests
    {
        public static string Run()
        {
            AreaTrack.OnMapChanged();
            var map = WorldFoundation.FindField("zone_field_tropical");
            var chart = AreaCharts.BakeField(map);
            chart.WorldToTex(map.origin, out int cx, out int cy);
            var road = chart.tex.GetPixel(cx, cy);
            chart.WorldToTex(map.origin + new Vector2(-14f, -6f), out int rx, out int ry);
            var rock = chart.tex.GetPixel(rx, ry);
            chart.WorldToTex(map.origin + new Vector2(8f, 8f), out int gx, out int gy);
            var ground = chart.tex.GetPixel(gx, gy);
            bool colours = Same(road, AreaCharts.C(0xB89A6A)) && Same(rock, AreaCharts.C(0x5A4A48)) && Same(ground, AreaCharts.C(0x3E6B3A));

            bool facing = Mathf.Approximately(AreaMapMath.FacingAngle(Vector2.up), 0f)
                && Mathf.Approximately(AreaMapMath.FacingAngle(Vector2.right), 90f)
                && Mathf.Approximately(AreaMapMath.FacingAngle(Vector2.down), 180f);

            var view = Vector2.zero;
            var east = new Vector2(40f, 0f);
            bool edge = AreaMapMath.Outside(east, view) && AreaMapMath.EdgeSide(AreaMapMath.EdgeUi(east, view)) == "E";

            AreaTrack.PlaceFlag(chart.id, map.origin + new Vector2(4f, 0f));
            AreaTrack.Arrive(map.origin + new Vector2(6f, 0f));
            bool kept = AreaTrack.FlagHere(chart.id);
            AreaTrack.Arrive(map.origin + new Vector2(5f, 0f));
            bool cleared = !AreaTrack.FlagHere(chart.id);

            var clamped = AreaMapMath.ViewCenter(chart.Max, chart.Min, chart.Max);
            bool clamp = Mathf.Abs(clamped.x - (chart.Max.x - 12f)) < 0.01f;

            UiKit.Ensure();
            bool kit = UiKit.Get("UI_Map_Hero") != null && UiKit.Get("UI_Map_Frame") != null && UiKit.Get("UI_Map_Flag") != null;
            AreaTrack.OnMapChanged();
            AreaCharts.ClearCurrent();
            return (colours ? "terrain=ok" : "terrain=bad") + " facing=" + (facing ? "ok" : "bad")
                + " edge=" + (edge ? "E" : "bad") + " flag=" + (kept && cleared ? "ok" : "bad")
                + " clamp=" + (clamp ? "ok" : "bad") + " kit=" + (kit ? "ok" : "bad");
        }

        static bool Same(Color a, Color b)
        {
            return Mathf.Abs(a.r - b.r) < 0.02f && Mathf.Abs(a.g - b.g) < 0.02f && Mathf.Abs(a.b - b.b) < 0.02f;
        }
    }
}
