// Tropical Field v2: cliff and waterfall in the north feed a river that runs south-east into a delta;
// sea along the south and east edges with a sand beach; palm groves, a ruined temple, a fishing hut.
// node Docs/WorldArt/OutdoorV2/tools/tropical.mjs
import { W, H, Field, hash, vn, lineDist, grounds, scatter, nooks, validate, write } from "./layout_lib.mjs";

const S = 61;
const map = new Field({ cliff: true });
const wave = (t, a, b, s) => Math.round(a * Math.sin(t / 170 + s) + b * Math.sin(t / 67 + s * 2));

// ---- sea: sand beach, shallow surf, deep water along the south and east edges ----
function coast(offset) {
  const south = [], east = [];
  for (let x = 0; x <= W; x += 80) south.push([x, 2130 + wave(x, 28, 16, 1) - offset]);
  for (let y = 120; y <= H; y += 80) east.push([3060 + wave(y, 26, 14, 4) - offset, y]);
  return {
    south: [...south, [W, H], [0, H]],
    east: [...east, [W, H], [W, 120]],
  };
}
const sand = coast(210), surf = coast(64), deep = coast(0);
for (const c of [sand, surf, deep]) {
  const kind = c === sand ? "sand" : c === surf ? "shallow" : "deep";
  map.zones.push({ kind, poly: c.south }, { kind, poly: c.east });
}

// ---- river: deep from the waterfall to the delta, then three shallow arms to the sea ----
const river = [[900, 96], [880, 300], [960, 520], [1080, 700], [1180, 900], [1270, 1100], [1400, 1300], [1600, 1460], [1760, 1530]];
const arms = [
  [[1760, 1530], [1900, 1640], [2000, 1820], [2050, 2160]],
  [[1760, 1530], [2150, 1660], [2450, 1800], [2600, 2160]],
  [[1760, 1530], [2200, 1500], [2600, 1450], [2950, 1400], [3120, 1380]],
];
map.zones.push({ kind: "shallow", ell: [1820, 1570, 170, 96] });
for (const a of arms) map.zones.push({ kind: "shallow", path: a, w: 72 });
map.zones.push({ kind: "deep", path: river, w: 60 });

/** x of the river centre line at height y (river runs downwards). */
function riverX(y) {
  for (let i = 1; i < river.length; i++) {
    const [ax, ay] = river[i - 1], [bx, by] = river[i];
    if (y >= ay && y <= by) return Math.round(ax + ((bx - ax) * (y - ay)) / (by - ay));
  }
  return river[river.length - 1][0];
}
// Bridges cover two cell rows (centres 16k+8 and 16k+24) so the blocker gap is a real walkway.
for (const by of [544, 1184]) {
  const x = riverX(by + 12);
  map.bridges.push({ x0: x - 60, x1: x + 60, y0: by, y1: by + 24, hor: true });
}

// ---- roads (w is the half width) ----
const portal = [1300, 2000];
map.paths.push(
  { p: [portal, [1260, 1760], [1100, 1500], [950, 1250], [800, 1000]], w: 34 },            // main north
  { p: [[800, 1000], [560, 1080], [320, 1180]], w: 28 },                                    // west jungle
  { p: [[800, 1000], [700, 760], [600, 520], [520, 330]], w: 28 },                           // temple
  { p: [[950, 1250], [1150, 1210], [riverX(1196), 1196], [1500, 1180], [1800, 1100], [2150, 1000]], w: 30 }, // east bridge
  { p: [[2150, 1000], [2300, 760], [2500, 540], [2700, 380], [2820, 300]], w: 28 },          // boss road
  { p: [[2150, 1000], [2450, 1060], [2760, 1100]], w: 26 },                                  // highlands
  { p: [[1260, 1760], [1600, 1800], [1900, 1830], [2300, 1860], [2650, 1940]], w: 28 },       // delta fords
  { p: [[600, 520], [800, 556], [riverX(556), 556], [1300, 600], [1700, 640], [2050, 700], [2300, 760]], w: 26 }, // north bridge
);

// ---- grounds: 14 homes, Lv 4 near the portal → Lv 6 near the boss ----
const team = (lv, n, seed) => Array.from({ length: n }, (_, i) => {
  const roll = hash(seed, i, S);
  const mob = roll < 0.42 ? "Dryad" : roll < 0.8 ? "Satyr" : "Dryad Rider";
  return [mob, lv < 6 && hash(i, seed, S + 5) < 0.3 ? lv + 1 : lv];
});
const homes = [
  [900, 1890, 4, 5], [1650, 1990, 4, 4], [360, 1500, 4, 5], [700, 1360, 4, 6],
  [300, 950, 5, 5], [260, 480, 5, 6], [640, 640, 5, 4], [1450, 420, 5, 5],
  [1700, 860, 5, 6], [2350, 1640, 5, 5], [2550, 1250, 6, 5], [2850, 840, 6, 6],
  [2250, 480, 6, 5], [2620, 640, 6, 4],
];
const list = homes.map(([x, y, lv, n], i) => [x, y, team(lv, n, i + 1)]);
for (const [x, y] of homes) {
  map.patches.push({ x, y, rx: 70, ry: 42 });
  map.keepOut.push({ x, y, r: 230 });
}
const boss = { mob: "Vine Warden", x: 2820, y: 300, lv: 6, gear: "trop_warden_charm" };
map.patches.push({ x: boss.x, y: boss.y, rx: 110, ry: 66 });
map.keepOut.push({ x: boss.x, y: boss.y, r: 260 }, { x: portal[0], y: portal[1], r: 170 });

// ---- landmarks ----
const marks = [
  ["Temple_Ruin", 520, 250, 150], ["Fish_Hut", 2720, 1700, 110], ["Boat_Wreck", 520, 2020, 110],
  ["Stone_Idol", 950, 1250, 80], ["Lookout_Tower", 2480, 320, 90],
];
for (const [, x, y, r] of marks) map.keepOut.push({ x, y, r });

// ---- secrets: same ids and loot as v1, kinds kept; the falls nooks sit at the cliff foot ----
const secretList = [
  ["bush", 1268, 1850, 1130, 1820, 40], ["crack", 560, 1080, 520, 1190, 40], ["canopy", 700, 760, 860, 740, 38],
  ["bush", 1500, 1180, 1520, 1300, 40], ["crack", 2450, 1060, 2460, 950, 40], ["falls", 1500, 112, 1500, 136, 26],
  ["bush", 1600, 1800, 1610, 1690, 40], ["canopy", 2500, 540, 2400, 400, 38], ["falls", 2300, 112, 2300, 136, 26],
  ["crack", 2700, 380, 2930, 220, 60],
];
const loot = [["pet_egg_shard", 2, 0], ["pet_egg_shard", 2, 0], ["pet_egg_shard", 3, 0], ["pet_egg_shard", 3, 0], ["gem_ruby", 1, 0],
  ["gem_sapphire", 1, 0], ["gem_emerald", 1, 0], ["herb", 5, 30], ["ore", 5, 30], ["mystery_pet_egg", 1, 0]];
for (const [, ex, ey, nx, ny, r] of secretList) map.keepOut.push({ x: nx, y: ny, r: r + 18 }, { x: (ex + nx) / 2, y: (ey + ny) / 2, r: 22 });
const { secrets, chests } = nooks("trop_", secretList, loot);

// ---- trees, bushes, rocks (GameObjects) and flat decor (baked) ----
const nearWater = (x, y) => lineDist(x, y, river) < 80 || arms.some(a => lineDist(x, y, a) < 90);
const free = (x, y) => !map.blockedNear(x, y, 14) && map.pathDist(x, y) > 22 && !map.kept(x, y) &&
  !map.bridges.some(b => x > b.x0 - 30 && x < b.x1 + 30 && y > b.y0 - 40 && y < b.y1 + 40);
const wild = (x, y) => {
  const edge = Math.min(x, W - x, y - 100, H - y);
  const rim = edge < 160 ? 0.7 : 0;
  return Math.max(rim, 0.08 + 0.55 * Math.max(0, vn(x / 300, y / 300, S) - 0.35) * 1.8);
};
const props = scatter(map, {
  step: 50, seed: S, free,
  pick: (x, y, h, k) => {
    if (k === "shallow" || k === "dirt") return null;
    const d = wild(x, y);
    if (h > d) return h < d + 0.05 ? ["Bush_Fern", "Bush_Flower", "Bush_Leafy"][Math.floor(hash(x, y, S + 9) * 3)] : null;
    if (k === "sand" || nearWater(x, y)) return hash(x, y, S + 4) < 0.5 ? "Palm_Tall" : "Palm_Bent";
    const r = hash(x, y, S + 6);
    return r < 0.08 ? (r < 0.04 ? "Rock_Mossy_L" : "Rock_Mossy_M") : r < 0.55 ? "Tree_Jungle" : r < 0.85 ? "Tree_Fig" : "Palm_Tall";
  },
});
const flats = scatter(map, {
  step: 30, seed: S + 40,
  free: (x, y) => !map.blockedNear(x, y, 6) && !map.kept(x, y, -120),
  pick: (x, y, h, k) => {
    if (h > 0.16 || k === "shallow") return null;
    const f = hash(x, y, S + 41);
    if (k === "sand") return f < 0.3 ? "5" : f < 0.5 ? "6" : f < 0.75 ? "7" : "8";
    if (k === "dirt") return f < 0.6 ? "4" : null;
    return f < 0.45 ? String(Math.floor(f * 6.6)) : f < 0.7 ? "3" : f < 0.85 ? "9" : "4";
  },
});

// ---- assemble ----
const L = {
  map: "Tropical Field",
  units: "pixels at PPU 16; origin top-left, y grows downward (Unity: worldY = -y/16)",
  size: [W, H],
  cliff: true,
  tallGrass: 0.012,
  zones: map.zones,
  terrain: { clears: [], patches: map.patches, paths: map.paths, waterfallX: 900, bridges: map.bridges },
  portal,
  rest: [portal[0] + 46, portal[1] + 40],
  fires: [],
  flats: flats.map(f => ({ flat: "Flats", f: Number(f.s), x: f.x, y: f.y })),
  items: [
    { sprite: "Portal_Frame", x: portal[0], y: portal[1], layer: "prop" },
    { sprite: "Signpost", x: portal[0] + 46, y: portal[1] - 78, layer: "prop" },
    ...marks.map(([s, x, y]) => ({ sprite: s, x, y, layer: "prop" })),
    ...props.map(p => ({ sprite: p.s, x: p.x, y: p.y, layer: "prop" })),
  ],
  mobs: grounds(map, list, S),
  secrets,
  chests,
  boss,
};
validate(map, L, secretList);
write("Tropical", "tropical.mjs", L);
const trees = props.filter(p => p.s.startsWith("Palm") || p.s.startsWith("Tree")).length;
console.log(`Tropical: items=${L.items.length} trees=${trees} flats=${L.flats.length} mobs=${L.mobs.length} grounds=${homes.length}`);
