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
  { p: [portal, [1260, 1760], [1100, 1500], [950, 1250], [800, 1000]], w: 22 },            // main north
  { p: [[800, 1000], [560, 1080], [320, 1180]], w: 17 },                                    // west jungle
  { p: [[800, 1000], [700, 760], [600, 520], [520, 330]], w: 17 },                           // temple
  { p: [[950, 1250], [1150, 1210], [riverX(1196), 1196], [1500, 1180], [1800, 1100], [2150, 1000]], w: 19 }, // east bridge
  { p: [[2150, 1000], [2300, 760], [2500, 540], [2700, 380], [2820, 300]], w: 17 },          // boss road
  { p: [[2150, 1000], [2450, 1060], [2760, 1100]], w: 17 },                                  // highlands
  { p: [[1260, 1760], [1600, 1800], [1900, 1830], [2300, 1860], [2650, 1940]], w: 17 },       // delta fords
  { p: [[600, 520], [800, 556], [riverX(556), 556], [1300, 600], [1700, 640], [2050, 700], [2300, 760]], w: 17 }, // north bridge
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
// Each ground is a trampled clearing: hand-drawn worn spots and pebbles (baked flats, so no cell-shaped dirt),
// ringed by its own landmark.
const marksAt = [], groundFlats = [];
homes.forEach(([x, y], i) => {
  for (let s = 0; s < 8; s++) {
    const a = hash(x, s, S + 70) * Math.PI * 2, r = (s < 5 ? 6 : 30) + hash(s, y, S + 71) * (s < 5 ? 34 : 40);
    const p = { x: Math.round(x + Math.cos(a) * r * 1.3), y: Math.round(y + Math.sin(a) * r * 0.75) };
    groundFlats.push(s < 5 ? { ...p, flat: "Worn", s: String(s % 3) } : { ...p, s: s < 7 ? "15" : "4" });
  }
  map.keepOut.push({ x, y, r: 210 });
  const mark = i % 2 === 0 ? "Menhir" : "Tiki_Totem";
  for (let s = 0; s < 3; s++) {
    const a = (s / 3) * Math.PI * 2 + hash(i, s, S + 80) * 0.7;
    marksAt.push([mark, Math.round(x + Math.cos(a) * 118), Math.round(y + Math.sin(a) * 74)]);
  }
});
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

// ---- vegetation in groves (GameObjects), open meadows with flower beds, and wildlife ----
// grove(): >GROVE dense jungle, GROVE-0.07..GROVE brush fringe, below that open meadow.
const GROVE = 0.52;
const nearWater = (x, y) => lineDist(x, y, river) < 80 || arms.some(a => lineDist(x, y, a) < 90);
const offBridge = (x, y) => !map.bridges.some(b => x > b.x0 - 30 && x < b.x1 + 30 && y > b.y0 - 40 && y < b.y1 + 40);
const free = (x, y) => !map.blockedNear(x, y, 14) && map.pathDist(x, y) > 22 && !map.kept(x, y) && offBridge(x, y);
const grove = (x, y) => {
  const edge = Math.min(x, W - x, y - 100, H - y);
  return vn(x / 280, y / 280, S) * 0.62 + vn(x / 95, y / 95, S + 3) * 0.38 + (edge < 150 ? 0.3 : 0);
};
const BUSH = ["Bush_Fern", "Bush_Hibiscus", "Bush_Monstera"];
const props = scatter(map, {
  step: 46, seed: S, free,
  pick: (x, y, h, k) => {
    if (k !== "grass" && k !== "sand") return null;
    const g = grove(x, y), r = hash(x, y, S + 6);
    const palmy = k === "sand" || nearWater(x, y);
    if (g > GROVE) {
      if (h < 0.16) return BUSH[Math.floor(r * 3)];
      if (palmy) return r < 0.5 ? "Palm_Tall" : r < 0.8 ? "Palm_Bent" : "Palm_Twin";
      return r < 0.46 ? "Tree_Jungle" : r < 0.72 ? "Tree_Fig" : r < 0.86 ? "Tree_Frangipani" : "Palm_Tall";
    }
    if (g > GROVE - 0.07) return h < 0.55 ? BUSH[Math.floor(r * 3)] : null;
    if (k === "sand" && h < 0.07) return r < 0.6 ? "Palm_Tall" : "Palm_Bent";
    if (h < 0.025) return palmy ? "Palm_Bent" : r < 0.5 ? "Tree_Frangipani" : "Tree_Jungle";
    if (h < 0.04) return r < 0.5 ? "Rock_Mossy_L" : "Rock_Mossy_M";
    return null;
  },
});
// Flower beds in the meadows, each with a butterfly or two; plain scatter elsewhere.
const flats = [...groundFlats], life = [];
const meadow = (x, y) => grove(x, y) < GROVE - 0.1 && map.kind(x, y) === "grass" && map.pathDist(x, y) > 30 && !map.blockedNear(x, y, 24) && !map.kept(x, y, -60);
for (let y = 160; y < H - 120; y += 150)
  for (let x = 60; x < W - 60; x += 150) {
    const bx = Math.round(x + (hash(x, y, S + 50) - 0.5) * 110), by = Math.round(y + (hash(x, y, S + 51) - 0.5) * 90);
    if (hash(x, y, S + 52) > 0.42 || !meadow(bx, by)) continue;
    const kind = Math.floor(hash(x, y, S + 53) * 3);
    for (let f = 0; f < 9; f++) {
      const a = hash(f, x, y) * Math.PI * 2, r = Math.sqrt(hash(y, f, x)) * 26;
      flats.push({ x: Math.round(bx + Math.cos(a) * r * 1.4), y: Math.round(by + Math.sin(a) * r), s: String(f < 6 ? kind : 3) });
    }
    life.push({ x: bx + 4, y: by - 10, s: hash(x, y, S + 54) < 0.5 ? "Butterfly_Orange" : "Butterfly_Blue" });
  }
for (const f of scatter(map, {
  step: 26, seed: S + 40,
  free: (x, y) => !map.blockedNear(x, y, 6) && !map.kept(x, y, -120),
  pick: (x, y, h, k) => {
    if (h > (k === "grass" ? 0.2 : 0.12)) return null;
    const f = hash(x, y, S + 41);
    if (k === "sand") return f < 0.3 ? "5" : f < 0.5 ? "6" : f < 0.75 ? "7" : "8";
    if (k === "shallow") return nearWater(x, y) && f < 0.5 ? (f < 0.35 ? "10" : "11") : null;
    if (k === "dirt") return f < 0.5 ? "4" : null;
    return f < 0.2 ? "9" : f < 0.4 ? "3" : f < 0.65 ? "12" : f < 0.8 ? "13" : "14";
  },
})) flats.push(f);
for (const f of scatter(map, {
  step: 22, seed: S + 45,
  free: (x, y) => !map.blockedNear(x, y, 6) && map.pathDist(x, y) > 4,
  pick: (x, y, h, k) => (k === "grass" && h < 0.16 ? "14" : null),
})) flats.push(f);
// Surf along the beach: one lapping foam segment every 32 px of coastline.
for (let x = 16; x < W - 160; x += 32) {
  for (let y = 1800; y < H; y += 4)
    if (map.kind(x, y) === "shallow") { if (map.kind(x, y - 6) === "sand") life.push({ x, y: y + 2, s: "Shore_Foam" }); break; }
}
for (let y = 200; y < 2000; y += 32) {
  for (let x = 2860; x < W; x += 4)
    if (map.kind(x, y) === "shallow") { if (map.kind(x - 6, y) === "sand") life.push({ x: x + 2, y, s: "Shore_FoamV" }); break; }
}
// Reeds on the river banks, crabs on the sand, glints on open water.
for (const line of [river, ...arms])
  for (let i = 1; i < line.length; i++) {
    const [ax, ay] = line[i - 1], [bx, by] = line[i], len = Math.hypot(bx - ax, by - ay);
    for (let t = 0; t < len; t += 34) {
      const px = ax + ((bx - ax) * t) / len, py = ay + ((by - ay) * t) / len, nx = -(by - ay) / len, ny = (bx - ax) / len;
      for (const side of [-1, 1]) {
        const x = Math.round(px + nx * side * 50), y = Math.round(py + ny * side * 50);
        if (hash(x, y, S + 60) < 0.45 && map.kind(x, y) === "grass" && free(x, y) && !map.blockedNear(x, y, 6)) props.push({ x, y, s: "Bush_Reeds" });
      }
    }
  }
for (const p of scatter(map, {
  step: 120, seed: S + 61, free: (x, y) => offBridge(x, y),
  pick: (x, y, h, k) => (k === "sand" && h < 0.4 && !map.kept(x, y) && map.pathDist(x, y) > 20 ? "Crab" : (k === "deep" || k === "shallow") && h < 0.55 ? "Water_Glint" : null),
})) life.push(p);

// ---- assemble ----
const L = {
  map: "Tropical Field",
  units: "pixels at PPU 16; origin top-left, y grows downward (Unity: worldY = -y/16)",
  size: [W, H],
  cliff: true,
  cleanEdges: true,
  tallGrass: 0.012,
  zones: map.zones,
  terrain: { clears: [], patches: map.patches, paths: map.paths, waterfallX: 900, bridges: map.bridges },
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
write("Tropical", "tropical.mjs", L);
const trees = props.filter(p => p.s.startsWith("Palm") || p.s.startsWith("Tree")).length;
const objects = trees * 3 + (L.items.length - trees) + L.mobs.length + 20 + 40;
console.log(`Tropical: trees=${trees} bushes=${props.length - trees} life=${life.length} flats=${L.flats.length} mobs=${L.mobs.length} objects~${objects}`);
if (objects > 3300) throw new Error("object budget " + objects);
