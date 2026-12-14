// Frozen Field v2: an ice cliff along the north with a frozen icefall; a big walkable ice lake in the middle
// with a few open-water holes; a half-frozen river with one open stretch (bridged); snowfields with pine groves,
// an abandoned camp, mammoth bones and ice spires.
// node Docs/WorldArt/OutdoorV2/tools/frozen.mjs
import { W, H, Field, hash, vn, lineDist, grounds, scatter, nooks, validate, write } from "./layout_lib.mjs";

const S = 83;
const map = new Field({ cliff: true });

// ---- ice: the big lake, an east pond and the frozen river from the icefall ----
const lake = { x: 1700, y: 1130, rx: 560, ry: 300 };
const river = [[700, 96], [690, 300], [760, 520], [900, 720], [1100, 900], [1240, 1010]];
map.zones.push({ kind: "ice", path: river, w: 46 });
map.zones.push({ kind: "ice", ell: [lake.x, lake.y, lake.rx, lake.ry] });
map.zones.push({ kind: "ice", ell: [lake.x + 300, lake.y - 210, 220, 120] });
map.zones.push({ kind: "ice", ell: [2700, 1760, 230, 130] });
// Open water: a river stretch that never froze, and dark holes in the lake ice.
const open = [[722, 380], [760, 520], [840, 640]];
map.zones.push({ kind: "deep", path: open, w: 34 });
const holes = [[1540, 1060, 70, 38], [1880, 1230, 54, 30], [1980, 980, 40, 24], [2750, 1740, 52, 28]];
for (const [x, y, rx, ry] of holes) map.zones.push({ kind: "deep", ell: [x, y, rx, ry] });
// One plank bridge over the open stretch, two cell rows deep.
map.bridges.push({ x0: 680, x1: 830, y0: 496, y1: 520, hor: true });

// ---- roads (w is the half width); they circle the lake instead of crossing it ----
const portal = [1500, 2060];
map.paths.push(
  { p: [portal, [1480, 1820], [1500, 1600], [1440, 1480]], w: 22 },                                 // main north to the south shore
  { p: [[1440, 1480], [1150, 1420], [980, 1250], [900, 1000], [760, 820]], w: 17 },                    // west shore
  { p: [[1440, 1480], [1800, 1500], [2200, 1420], [2420, 1250], [2500, 1000]], w: 17 },                // east shore
  { p: [[760, 820], [640, 640], [600, 508], [900, 508], [1100, 440], [1400, 380]], w: 17 },             // bridge and north
  { p: [[1400, 380], [1800, 330], [2200, 300], [2500, 1000]], w: 17 },                                 // north ridge
  { p: [[2500, 1000], [2650, 700], [2800, 480], [2860, 320]], w: 17 },                                 // boss road
  { p: [[980, 1250], [700, 1400], [480, 1640], [420, 1800]], w: 17 },                                  // abandoned camp
  { p: [[1480, 1820], [1900, 1860], [2300, 1880], [2560, 1900]], w: 17 },                              // mammoth bones and the pond
  { p: [[760, 820], [500, 900], [260, 1000]], w: 17 },                                                 // west woods
);

// ---- grounds: 14 homes, Lv 6 near the portal → Lv 8 near the boss (the colossus is Lv 9) ----
const team = (lv, n, seed) => Array.from({ length: n }, (_, i) => {
  const roll = hash(seed, i, S);
  const mob = lv <= 6 ? (roll < 0.4 ? "Goblin" : roll < 0.75 ? "Goblin Archer" : "Satyr")
    : lv === 7 ? (roll < 0.45 ? "Satyr" : roll < 0.75 ? "Gobrider" : "Goblin Archer")
    : roll < 0.4 ? "Elite Gobrider" : roll < 0.75 ? "Satyr" : roll < 0.93 ? "Gobrider" : "Warlord";
  return [mob, lv < 8 && hash(i, seed, S + 5) < 0.3 ? lv + 1 : lv];
});
const homes = [
  [1100, 1900, 6, 5], [1950, 2010, 6, 4], [700, 1780, 6, 5], [1150, 1620, 6, 6],
  [2350, 1640, 7, 5], [400, 1300, 7, 5], [720, 1090, 7, 6], [2860, 1450, 7, 5],
  [380, 700, 7, 4], [1100, 640, 8, 5], [1650, 560, 8, 6], [2950, 1060, 8, 5],
  [2150, 640, 8, 5], [2500, 420, 8, 4],
];
const list = homes.map(([x, y, lv, n], i) => [x, y, team(lv, n, i + 1)]);
// Each ground is trampled snow (baked Worn flats), ringed by ice pillars or bone totems.
const marksAt = [], groundFlats = [];
homes.forEach(([x, y], i) => {
  for (let s = 0; s < 8; s++) {
    const a = hash(x, s, S + 70) * Math.PI * 2, r = (s < 5 ? 6 : 30) + hash(s, y, S + 71) * (s < 5 ? 34 : 40);
    const p = { x: Math.round(x + Math.cos(a) * r * 1.3), y: Math.round(y + Math.sin(a) * r * 0.75) };
    groundFlats.push(s < 5 ? { ...p, flat: "Worn", s: String(s % 3) } : { ...p, s: s < 7 ? "15" : "5" });
  }
  map.keepOut.push({ x, y, r: 210 });
  const mark = i % 2 === 0 ? "Ice_Pillar" : "Bone_Totem";
  for (let s = 0; s < 3; s++) {
    const a = (s / 3) * Math.PI * 2 + hash(i, s, S + 80) * 0.7;
    marksAt.push([mark, Math.round(x + Math.cos(a) * 118), Math.round(y + Math.sin(a) * 74)]);
  }
});
const boss = { mob: "Frost Colossus", x: 2860, y: 290, lv: 9, gear: "frost_boss_mail" };
map.patches.push({ x: boss.x, y: boss.y, rx: 120, ry: 70 });
map.keepOut.push({ x: boss.x, y: boss.y, r: 260 }, { x: portal[0], y: portal[1], r: 170 });

// ---- landmarks ----
const marks = [
  ["Abandoned_Camp", 420, 1880, 150], ["Mammoth_Bones", 2300, 1960, 120], ["Ice_Spire", 1700, 1130, 90],
  ["Sled_Wreck", 2600, 1180, 90], ["Frozen_Shrine", 300, 300, 120],
];
for (const [, x, y, r] of marks) map.keepOut.push({ x, y, r });

// ---- secrets: same ids and loot as v1, kinds kept; the falls nooks sit at the ice-cliff foot ----
const secretList = [
  ["bush", 1470, 1900, 1330, 1880, 40], ["crack", 980, 1250, 860, 1290, 40], ["canopy", 640, 640, 470, 600, 38],
  ["bush", 2200, 1420, 2210, 1560, 40], ["crack", 2500, 1000, 2640, 960, 40], ["falls", 1300, 112, 1300, 136, 26],
  ["bush", 2300, 1880, 2190, 1770, 40], ["canopy", 2650, 700, 2780, 760, 38], ["falls", 2050, 112, 2050, 136, 26],
  ["crack", 2800, 480, 3000, 520, 60],
];
const loot = [["pet_egg_shard", 3, 0], ["pet_egg_shard", 3, 0], ["pet_egg_shard", 4, 0], ["gem_ruby", 2, 0], ["gem_sapphire", 2, 0],
  ["gem_emerald", 1, 0], ["herb", 5, 70], ["ore", 5, 80], ["mystery_pet_egg", 1, 0], ["mystery_pet_egg", 1, 0]];
for (const [, ex, ey, nx, ny, r] of secretList) map.keepOut.push({ x: nx, y: ny, r: r + 18 }, { x: (ex + nx) / 2, y: (ey + ny) / 2, r: 22 });
const { secrets, chests } = nooks("frost_", secretList, loot);

// ---- vegetation in groves, open snowfields with frost-flower beds, and wildlife ----
const GROVE = 0.55;
const offBridge = (x, y) => !map.bridges.some(b => x > b.x0 - 30 && x < b.x1 + 30 && y > b.y0 - 40 && y < b.y1 + 40);
const free = (x, y) => !map.blockedNear(x, y, 14) && map.pathDist(x, y) > 22 && !map.kept(x, y) && offBridge(x, y);
const grove = (x, y) => {
  const edge = Math.min(x, W - x, y - 100, H - y);
  return vn(x / 280, y / 280, S) * 0.62 + vn(x / 95, y / 95, S + 3) * 0.38 + (edge < 150 ? 0.3 : 0);
};
const BUSH = ["Bush_Snowberry", "Bush_Frost", "Bush_Heather"];
const props = scatter(map, {
  step: 46, seed: S, free,
  pick: (x, y, h, k) => {
    if (k !== "grass") return null;
    const g = grove(x, y), r = hash(x, y, S + 6);
    if (g > GROVE) {
      if (h < 0.16) return BUSH[Math.floor(r * 3)];
      return r < 0.42 ? "Pine_Tall" : r < 0.7 ? "Pine_Snowy" : r < 0.86 ? "Spruce_Blue" : "Birch_Frost";
    }
    if (g > GROVE - 0.07) return h < 0.55 ? BUSH[Math.floor(r * 3)] : null;
    if (h < 0.045) return r < 0.22 ? "Pine_Dead" : r < 0.5 ? "Birch_Frost" : r < 0.8 ? "Pine_Snowy" : "Pine_Tall";
    if (h < 0.075) return r < 0.5 ? "Rock_Snow_L" : "Rock_Snow_M";
    if (h < 0.1) return BUSH[Math.floor(r * 3)];
    return null;
  },
});
// Ice shards stand on the lake shore.
for (let t = 0; t < Math.PI * 2; t += 0.21) {
  const x = Math.round(lake.x + Math.cos(t) * (lake.rx + 26)), y = Math.round(lake.y + Math.sin(t) * (lake.ry + 22));
  if (hash(x, y, S + 9) < 0.45 && map.kind(x, y) === "grass" && free(x, y)) props.push({ x, y, s: "Ice_Shard" });
}
const flats = [...groundFlats], life = [];
const meadow = (x, y) => grove(x, y) < GROVE - 0.1 && map.kind(x, y) === "grass" && map.pathDist(x, y) > 30 && !map.blockedNear(x, y, 24) && !map.kept(x, y, -60);
for (let y = 160; y < H - 120; y += 150)
  for (let x = 60; x < W - 60; x += 150) {
    const bx = Math.round(x + (hash(x, y, S + 50) - 0.5) * 110), by = Math.round(y + (hash(x, y, S + 51) - 0.5) * 90);
    if (hash(x, y, S + 52) > 0.36 || !meadow(bx, by)) continue;
    const kind = Math.floor(hash(x, y, S + 53) * 3);
    for (let f = 0; f < 9; f++) {
      const a = hash(f, x, y) * Math.PI * 2, r = Math.sqrt(hash(y, f, x)) * 26;
      flats.push({ x: Math.round(bx + Math.cos(a) * r * 1.4), y: Math.round(by + Math.sin(a) * r), s: String(f < 6 ? kind : 12) });
    }
    if (hash(x, y, S + 54) < 0.5) life.push({ x: bx + 4, y: by - 6, s: "Snowbird" });
  }
for (const f of scatter(map, {
  step: 26, seed: S + 40,
  free: (x, y) => !map.blockedNear(x, y, 6) && !map.kept(x, y, -120),
  pick: (x, y, h, k) => {
    if (h > (k === "grass" ? 0.18 : 0.14)) return null;
    const f = hash(x, y, S + 41);
    if (k === "ice") return h < 0.09 ? (f < 0.5 ? "10" : f < 0.75 ? "11" : "9") : null;
    if (k === "dirt") return f < 0.5 ? "5" : f < 0.7 ? "4" : null;
    return f < 0.18 ? "9" : f < 0.34 ? "3" : f < 0.5 ? "12" : f < 0.62 ? "8" : f < 0.72 ? "13" : f < 0.8 ? "6" : f < 0.86 ? "7" : "14";
  },
})) flats.push(f);
for (const f of scatter(map, {
  step: 24, seed: S + 45,
  free: (x, y) => !map.blockedNear(x, y, 6) && map.pathDist(x, y) > 4,
  pick: (x, y, h, k) => (k === "grass" && h < 0.04 ? "14" : null),
})) flats.push(f);
// Wind-shaped drifts across the open snow (baked flats, free of the object budget).
for (const f of scatter(map, {
  step: 58, seed: S + 47,
  free: (x, y) => !map.blockedNear(x, y, 20) && map.pathDist(x, y) > 18 && !map.kept(x, y, -150),
  pick: (x, y, h, k) => ((k === "grass" || k === "dark") && h < 0.3 ? String(Math.floor(hash(x, y, S + 48) * 3)) : null),
})) flats.push({ ...f, flat: "Drift" });
// Sheen streaks and blown snow on the lake ice.
for (const f of scatter(map, {
  step: 54, seed: S + 49,
  free: (x, y) => !map.blockedNear(x, y, 18),
  pick: (x, y, h, k) => (k === "ice" && h < 0.42 ? (hash(x, y, S + 50) < 0.62 ? String(Math.floor(hash(y, x, S + 51) * 2)) : "2") : null),
})) flats.push({ ...f, flat: "Sheen" });
// Animal tracks: a hare or fox trail of paw prints wandering across the snow.
for (let t = 0; t < 70; t++) {
  let x = 120 + hash(t, 1, S + 90) * (W - 240), y = 200 + hash(t, 2, S + 90) * (H - 320), a = hash(t, 3, S + 90) * Math.PI * 2;
  const steps = 10 + Math.floor(hash(t, 4, S + 90) * 14);
  for (let s = 0; s < steps; s++) {
    a += (hash(t, s, S + 91) - 0.5) * 0.6;
    x += Math.cos(a) * 15; y += Math.sin(a) * 11;
    const k = map.kind(x, y);
    if ((k !== "grass" && k !== "dark") || map.blockedNear(x, y, 8)) break;
    flats.push({ x: Math.round(x), y: Math.round(y), s: "5" });
  }
}
// Reeds frozen into the river banks; hares in the snow; glints on the ice; wind wisps over open ground.
for (let i = 1; i < river.length; i++) {
  const [ax, ay] = river[i - 1], [bx, by] = river[i], len = Math.hypot(bx - ax, by - ay);
  for (let t = 0; t < len; t += 34) {
    const px = ax + ((bx - ax) * t) / len, py = ay + ((by - ay) * t) / len, nx = -(by - ay) / len, ny = (bx - ax) / len;
    for (const side of [-1, 1]) {
      const x = Math.round(px + nx * side * 58), y = Math.round(py + ny * side * 58);
      if (hash(x, y, S + 60) < 0.45 && map.kind(x, y) === "grass" && free(x, y)) props.push({ x, y, s: "Bush_Reeds" });
    }
  }
}
for (const p of scatter(map, {
  step: 96, seed: S + 61, free: (x, y) => offBridge(x, y) && !map.kept(x, y),
  pick: (x, y, h, k) => (k === "grass" && h < 0.18 && map.pathDist(x, y) > 20 ? "Hare"
    : k === "ice" && h < 0.6 ? "Ice_Glint"
    : k === "grass" && h > 0.7 && grove(x, y) < GROVE - 0.1 ? "Wind_Wisp" : null),
})) life.push(p);

// Snowbirds pecking beside the bushes.
for (const p of props.filter(p => p.s.startsWith("Bush") && hash(p.x, p.y, S + 95) < 0.3)) life.push({ x: p.x + 14, y: p.y + 4, s: "Snowbird" });
// ---- assemble ----
const L = {
  map: "Frozen Field",
  units: "pixels at PPU 16; origin top-left, y grows downward (Unity: worldY = -y/16)",
  size: [W, H],
  cliff: true,
  cleanEdges: true,
  tallGrass: 0.008,
  zones: map.zones,
  terrain: { clears: [], patches: map.patches, paths: map.paths, waterfallX: 700, bridges: map.bridges },
  portal,
  rest: [portal[0] + 46, portal[1] + 40],
  fires: [],
  flats: flats.map(f => ({ flat: f.flat || "Flats", f: Number(f.s), x: f.x, y: f.y })),
  items: [
    { sprite: "Portal_Frame", x: portal[0], y: portal[1], layer: "prop" },
    { sprite: "Signpost", x: portal[0] + 46, y: portal[1] - 78, layer: "prop" },
    ...marks.map(([s, x, y]) => ({ sprite: s, x, y, layer: "prop" })),
    ...marksAt.map(([s, x, y]) => ({ sprite: s, x, y, layer: "prop" })),
    ...props.map(p => ({ sprite: p.s, x: p.x, y: p.y, layer: "prop" })),
    ...life.map(p => ({ sprite: p.s, x: p.x, y: p.y, layer: "prop" })),
  ],
  mobs: grounds(map, list, S),
  secrets,
  chests,
  boss,
};
validate(map, L, secretList);
write("Frozen", "frozen.mjs", L);
const trees = props.filter(p => p.s.startsWith("Pine") || p.s.startsWith("Spruce") || p.s.startsWith("Birch")).length;
const objects = trees * 3 + (L.items.length - trees) + L.mobs.length + 20 + 40;
console.log(`Frozen: trees=${trees} bushes=${props.length - trees} life=${life.length} flats=${L.flats.length} mobs=${L.mobs.length} objects~${objects}`);
if (objects > 3300) throw new Error("object budget " + objects);
