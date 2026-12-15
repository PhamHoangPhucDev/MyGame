# Home ground v2 (approved candidate 1, 2026-10-30)

Visual only, in `HomeDistrict.BakeGround`. Brush rules, cells and save are unchanged.

- **Sand edge:** the cell mask is warped by value noise (about ±3 px), then closed and opened with r = 4. Concave and convex corners are both round, and edges no longer follow the 16 px grid. A plot always keeps sand under it (`plotPad`).
- **Grass:** large dithered colour patches (cool hollows and sunlit areas) hide the 64 px `OV_Grass` repeat.
- **Detail:** one hashed stamp per 11 px block. Grass gets tufts, small flowers, pebbles and leaves. Sand gets pebbles, cracks and leaves (`ScatterDetail`).
- **Sprites:** `OV_Flower` and `OV_TallGrass` sprites sit off the cell centre, and a third of the tall grass is dropped.
- **Kept as before:** the plot look (candidate 9), the raised turf, slabs, water tiles and the fog.
- **Cost:** a full `HomeDistrict.Rebuild` measured 159 ms in Play Mode.

Files:
- Backup: `backup/HomeDistrict_before_ground.cs.txt`.
- Prototype (Unity eval file): `proto_ground_eval.cs.txt`.
- Shots: `Docs/UI/screens_runtime/GROUND_before_*.png` and `GROUND_after_*.png`.
