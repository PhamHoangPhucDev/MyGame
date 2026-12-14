// Aquatic Field v2: a sea-cliff along the north with a waterfall that drops into a turquoise lagoon. A big green coastal
// island fills the west, wide white beaches and tidal flats round it, then open deep sea to the east and south with
// three islands: the middle shipwreck island (reached by a sandbar ford), the north-east headland where the Coral Titan
// waits (a long boardwalk crosses the channel under the cliff, a second one joins it to the middle island) and the
// south-east atoll with its lighthouse (another ford). Coral in the shallows, mangroves on the edges, gulls and crabs.
// Ground kinds: grass = salt meadow, dark = meadow shade, forest = grove floor, sand = beach, ice = wet tidal sand,
// shallow = wadable lagoon water, deep = sea (blocks).
// node Docs/WorldArt/OutdoorV2/tools/aquatic.mjs
import { W, H, Field, hash, vn, lineDist, grounds, scatter, nooks, validate, write } from "./layout_lib.mjs";

const S = 131;
const map = new Field({ cliff: true });
const FALL_X = 1000;

// ---- coastline rings: sand, wet sand, shallow, then deep (later zones win) ----
const ring = (kind, e, grow) => map.zones.push({ kind, ell: [e[0], e[1], e[2] + grow, e[3] + Math.round(grow * 0.75)] });
const coastRibbon = (line, deep) => {
  map.zones.push({ kind: "sand", path: line, w: 340 }, { kind: "ice", path: line, w: 190 }, { kind: "shallow", path: line, w: 150 });
  if (deep) map.zones.push(deep);
};

// main island's east coast; the sea poly is everything east of it
const coast = [[1720, 60], [1700, 500], [1770, 820], [1640, 1150], [1600, 1450], [1680, 1750], [1520, 2050], [1480, 2300]];
coastRibbon(coast, { kind: "deep", poly: [...coast, [3260, 2300], [3260, 60]] });
// west coast strip
const west = [[-10, 60], [30, 700], [10, 1400], [-10, 2300]];
coastRibbon(west, { kind: "deep", path: west, w: 160 });
// the south bay
const bay = [1080, 2250, 300, 170];
ring("sand", bay, 160); ring("ice", bay, 110); ring("shallow", bay, 80); map.zones.push({ kind: "deep", ell: bay });
// headlands and coves so the coast is never a ruler line
for (const [x, y, rx, ry, k] of [[1760, 980, 120, 90, "grass"], [1640, 1600, 110, 80, "deep"], [1590, 620, 70, 120, "deep"], [1610, 1900, 120, 90, "grass"], [80, 1100, 120, 160, "deep"], [110, 420, 90, 120, "grass"]]) {
  if (k === "deep") { ring("shallow", [x, y, rx, ry], 60); map.zones.push({ kind: "deep", ell: [x, y, rx, ry] }); }
  else { ring("sand", [x, y, rx, ry], 60); map.zones.push({ kind: "grass", ell: [x, y, rx, ry] }); }
}
// the lagoon under the waterfall
const lagoon = [FALL_X, 300, 270, 170];
ring("sand", lagoon, 90); ring("ice", lagoon, 40);
// the fall lands in water: a shallow run from the cliff foot down into the lagoon
map.zones.push({ kind: "ice", path: [[FALL_X, 90], [FALL_X - 6, 150], [FALL_X, 210]], w: 96 }, { kind: "shallow", path: [[FALL_X, 90], [FALL_X - 6, 150], [FALL_X, 210]], w: 60 });
map.zones.push({ kind: "shallow", ell: lagoon });

// boardwalks: one long horizontal across the channel under the cliff, one vertical from the middle island to the headland
map.bridges.push({ x0: 1690, x1: 2290, y0: 352, y1: 376, hor: true });
map.bridges.push({ x0: 2244, x1: 2268, y0: 850, y1: 1215, hor: false });

// islands: shallow ring, wet sand, beach, meadow, each with lobes (capes and coves) so no rim is a clean ellipse
const island = (e, seed) => {
  const parts = [e];
  for (let k = 0; k < 9; k++) {
    const a = (k / 9) * Math.PI * 2 + hash(k, seed, S + 20) * 0.5, out = 0.8 + hash(seed, k, S + 21) * 0.25;
    const r = 0.22 + hash(k, k + seed, S + 22) * 0.18;
    parts.push([Math.round(e[0] + Math.cos(a) * e[2] * out), Math.round(e[1] + Math.sin(a) * e[3] * out), Math.round(e[2] * r), Math.round(e[3] * r * 1.1)]);
  }
  for (const p of parts) ring("shallow", p, 150);
  for (const p of parts) ring("ice", p, 95);
  for (const p of parts) ring("sand", p, 70);
  for (const p of parts) map.zones.push({ kind: "grass", ell: p });
  // two coves bite into the beach
  for (let k = 0; k < 2; k++) {
    const a = hash(seed, k, S + 23) * Math.PI * 2;
    const c = [Math.round(e[0] + Math.cos(a) * (e[2] + 60)), Math.round(e[1] + Math.sin(a) * (e[3] + 45)), 60, 40];
    if (map.bridges.some(b => Math.abs(c[0] - (b.x0 + b.x1) / 2) < 200 && c[1] > b.y0 - 120 && c[1] < b.y1 + 120)) continue;
    ring("shallow", c, 30); 
  }
};
const east = [2720, 620, 430, 330], mid = [2050, 1420, 250, 170], atoll = [2750, 1830, 300, 190];
island(east, 1); island(mid, 2); island(atoll, 3);
map.zones.push({ kind: "shallow", ell: [2810, 1850, 120, 70] }); // the atoll's own little lagoon
// small islets out at sea (beach only)
for (const e of [[2480, 280, 70, 40], [3080, 1250, 90, 50], [1950, 1960, 80, 44], [2300, 2120, 60, 34]]) { ring("shallow", e, 60); map.zones.push({ kind: "sand", ell: e }); }
// fords: a sandbar in a shallow belt, main → middle and middle → atoll
const ford1 = [[1560, 1320], [1700, 1350], [1820, 1390]], ford2 = [[2330, 1520], [2470, 1640], [2580, 1730]];
for (const f of [ford1, ford2]) map.zones.push({ kind: "shallow", path: f, w: 150 }, { kind: "sand", path: f, w: 46 });

const nearBridge = (x, y, pad) => map.bridges.some(b => x > b.x0 - pad && x < b.x1 + pad && y > b.y0 - pad && y < b.y1 + pad);

// ---- roads (w is the half width): sandy trails winding over the island ----
const portal = [380, 1960];
map.paths.push(
  { p: [portal, [520, 1760], [760, 1560], [900, 1300], [860, 1000], [760, 700], [820, 520]], w: 18 },
  { p: [[900, 1300], [1250, 1250], [1560, 1320]], w: 16 },
  { p: [[1820, 1390], [2050, 1400], [2256, 1250], [2256, 830], [2500, 800], [2700, 560], [2850, 470]], w: 15 },
  { p: [[820, 520], [1300, 420], [1640, 364], [2340, 364], [2600, 420], [2850, 470]], w: 15 },
  { p: [[2050, 1400], [2330, 1520]], w: 14 },
  { p: [[2580, 1730], [2750, 1800], [2950, 1780]], w: 14 },
  { p: [[520, 1760], [300, 1450], [320, 1000], [420, 600], [760, 700]], w: 14 },
  { p: [[760, 1560], [1150, 1750], [1400, 1950]], w: 14 },
  { p: [[1250, 1250], [1300, 900], [1500, 700], [1300, 420]], w: 13 },
);

// ---- grounds: 14 homes, Lv 12 by the portal → Lv 14 on the headland (the titan is Lv 15) ----
const team = (lv, n, seed) => Array.from({ length: n }, (_, i) => {
  const r = hash(seed, i, S);
  const mob = lv <= 12 ? (r < 0.3 ? "Goblin" : r < 0.55 ? "Goblin Archer" : r < 0.8 ? "Satyr" : "Dryad")
    : lv === 13 ? (r < 0.3 ? "Satyr" : r < 0.55 ? "Gobrider" : r < 0.8 ? "Dryad Rider" : "Goblin Archer")
    : r < 0.35 ? "Elite Gobrider" : r < 0.6 ? "Gobrider" : r < 0.85 ? "Dryad Rider" : "Warlord";
  return [mob, lv < 14 && hash(i, seed, S + 5) < 0.3 ? lv + 1 : lv];
});
const homes = [
  [600, 1880, 12, 5], [1000, 1820, 12, 4], [300, 1330, 12, 5], [1230, 2050, 12, 4], [700, 1200, 12, 5],
  [420, 800, 13, 5], [1260, 1040, 13, 5], [1420, 1640, 13, 5], [1250, 640, 13, 5], [2000, 1470, 13, 5], [2660, 1850, 13, 5],
  [1520, 260, 14, 5], [2430, 700, 14, 6], [2960, 790, 14, 5],
];
const list = homes.map(([x, y, lv, n], i) => [x, y, team(lv, n, i + 1)]);
const marksAt = [], groundFlats = [];
homes.forEach(([x, y], i) => {
  for (let s = 0; s < 8; s++) {
    const a = hash(x, s, S + 70) * Math.PI * 2, r = (s < 5 ? 6 : 30) + hash(s, y, S + 71) * (s < 5 ? 34 : 40);
    const p = { x: Math.round(x + Math.cos(a) * r * 1.3), y: Math.round(y + Math.sin(a) * r * 0.75) };
    if (map.blockedNear(p.x, p.y, 6)) continue;
    groundFlats.push(s < 5 ? { ...p, flat: "Worn", s: String(s % 3) } : { ...p, s: s < 7 ? "5" : "8" });
  }
  map.keepOut.push({ x, y, r: 190 });
  // two sea rocks or a driftwood log mark each camp
  for (let s = 0, tries = 0; s < 2 && tries < 24; tries++) {
    const a = hash(i, tries, S + 80) * Math.PI * 2, r = 110 + hash(tries, i, S + 81) * 30;
    const mx = Math.round(x + Math.cos(a) * r), my = Math.round(y + Math.sin(a) * r * 0.62);
    if (map.pathDist(mx, my) < 34 || map.blockedNear(mx, my, 14)) continue;
    marksAt.push([hash(i, tries, S + 82) < 0.5 ? "Rock_Sea_L" : "Driftwood", mx, my]);
    s++;
  }
});
const boss = { mob: "Coral Titan", x: 2850, y: 470, lv: 15, gear: "aqua_boss_pearl" };
map.patches.push({ x: boss.x, y: boss.y + 16, rx: 120, ry: 64 });
map.keepOut.push({ x: boss.x, y: boss.y, r: 250 }, { x: portal[0], y: portal[1], r: 170 });

// ---- landmarks ----
const marks = [
  ["Shipwreck", 1960, 1600, 130], ["Lighthouse", 2980, 1760, 110], ["Tide_Shrine", 1180, 470, 90],
  ["Whale_Bones", 250, 640, 110], ["Coral_Arch", 2470, 1600, 70],
];
for (const [, x, y, r] of marks) map.keepOut.push({ x, y, r });

// ---- secrets: same ids, kinds and loot as v1; the two falls nooks sit at the cliff foot ----
const secretList = [
  ["bush", 520, 1760, 400, 1700, 40], ["crack", 900, 1300, 1000, 1380, 40], ["canopy", 760, 700, 640, 640, 38],
  ["bush", 1150, 1750, 1120, 1880, 40], ["crack", 1300, 900, 1420, 960, 40], ["falls", 520, 112, 520, 136, 26],
  ["bush", 2580, 1730, 2640, 1640, 40], ["canopy", 2500, 800, 2620, 900, 38], ["falls", 1400, 112, 1400, 136, 26],
  ["crack", 2600, 420, 2620, 560, 40],
];
const loot = [["pet_egg_shard", 5, 0], ["pet_egg_shard", 5, 0], ["pet_egg_shard", 6, 0], ["gem_ruby", 3, 0], ["gem_sapphire", 3, 0],
  ["gem_emerald", 2, 0], ["herb", 8, 140], ["ore", 8, 160], ["mystery_pet_egg", 1, 0], ["mystery_pet_egg", 1, 0]];
for (const [, ex, ey, nx, ny, r] of secretList) map.keepOut.push({ x: nx, y: ny, r: r + 18 }, { x: (ex + nx) / 2, y: (ey + ny) / 2, r: 22 });
const { secrets, chests } = nooks("aqua_", secretList, loot);

// ---- vegetation: sea pines and pandanus groves on the meadows, mangroves on the shallow edges, dune grass on the beach ----
const GROVE = 0.5;
const free = (x, y) => !map.blockedNear(x, y, 16) && map.pathDist(x, y) > 22 && !map.kept(x, y) && !nearBridge(x, y, 40);
const grove = (x, y) => vn(x / 300, y / 300, S) * 0.62 + vn(x / 95, y / 95, S + 3) * 0.38;
const nearDeep = (x, y, r) => map.blockedNear(x, y, r);
const props = scatter(map, {
  step: 44, seed: S, free,
  pick: (x, y, h, k) => {
    const r = hash(x, y, S + 6);
    if (k === "shallow") return h < 0.1 && !nearDeep(x, y, 40) && map.kind(x + 40, y) !== "shallow" ? "Tree_Mangrove" : h < 0.13 ? "Rock_Sea_M" : null;
    if (k === "ice") return h < 0.06 ? "Rock_Sea_M" : h < 0.09 ? "Driftwood" : null;
    if (k === "sand") return h < 0.08 ? (r < 0.6 ? "Bush_Beachgrass" : "Tree_Pandanus") : h < 0.11 ? "Rock_Sea_M" : null;
    if (k !== "grass" && k !== "dark" && k !== "forest") return null;
    const g = grove(x, y);
    if (g > GROVE) {
      if (h < 0.16) return r < 0.5 ? "Bush_Seagrape" : "Bush_Hibiscus";
      return r < 0.45 ? "Tree_Seapine" : r < 0.85 ? "Tree_Pandanus" : "Tree_Mangrove";
    }
    if (g > GROVE - 0.07) return h < 0.5 ? (r < 0.6 ? "Bush_Seagrape" : "Bush_Hibiscus") : null;
    if (h < 0.03) return r < 0.6 ? "Tree_Pandanus" : "Tree_Seapine";
    if (h < 0.05) return "Rock_Sea_L";
    if (h < 0.075) return r < 0.5 ? "Bush_Hibiscus" : "Bush_Beachgrass";
    return null;
  },
});
const flats = [...groundFlats], life = [];
// meadow flower patches with butterflies
const meadow = (x, y) => grove(x, y) < GROVE - 0.1 && map.kind(x, y) === "grass" && map.pathDist(x, y) > 30 && !map.blockedNear(x, y, 30) && !map.kept(x, y, -60);
for (let y = 160; y < H - 120; y += 140)
  for (let x = 60; x < W - 60; x += 140) {
    const bx = Math.round(x + (hash(x, y, S + 50) - 0.5) * 100), by = Math.round(y + (hash(x, y, S + 51) - 0.5) * 80);
    if (hash(x, y, S + 52) > 0.42 || !meadow(bx, by)) continue;
    const kind = Math.floor(hash(x, y, S + 53) * 3);
    for (let f = 0; f < 10; f++) {
      const a = hash(f, x, y) * Math.PI * 2, r = Math.sqrt(hash(y, f, x)) * 28;
      flats.push({ x: Math.round(bx + Math.cos(a) * r * 1.4), y: Math.round(by + Math.sin(a) * r), s: String(f < 7 ? kind : f < 9 ? 12 : 3) });
    }
    if (hash(x, y, S + 54) < 0.7) life.push({ x: bx + 4, y: by - 8, s: "Butterfly" });
  }
for (const f of scatter(map, {
  step: 26, seed: S + 40,
  free: (x, y) => !map.blockedNear(x, y, 8) && !map.kept(x, y, -120),
  pick: (x, y, h, k) => {
    if (h > (k === "grass" || k === "dark" ? 0.17 : 0.14)) return null;
    const f = hash(x, y, S + 41);
    if (k === "dirt") return f < 0.4 ? "4" : null;
    if (k === "sand") return f < 0.3 ? "5" : f < 0.45 ? "6" : f < 0.6 ? "10" : f < 0.7 ? "8" : f < 0.8 ? "14" : null;
    if (k === "ice") return f < 0.35 ? "9" : f < 0.55 ? "5" : f < 0.7 ? "7" : null;
    if (k === "shallow") return f < 0.3 ? "11" : null;
    return f < 0.18 ? "12" : f < 0.32 ? "3" : f < 0.44 ? "0" : f < 0.54 ? "1" : f < 0.62 ? "2" : f < 0.75 ? "13" : f < 0.85 ? "4" : null;
  },
})) flats.push(f);
// ripples on the wet sand and coral reefs in the shallows (baked)
for (const f of scatter(map, {
  step: 40, seed: S + 47,
  free: (x, y) => !map.blockedNear(x, y, 12) && map.pathDist(x, y) > 14 && !map.kept(x, y, -150) && !nearBridge(x, y, 20),
  pick: (x, y, h, k) => (k === "ice" && h < 0.55 ? "R" + Math.floor(hash(x, y, S + 48) * 3) : k === "shallow" && h < 0.2 ? "C" + Math.floor(hash(x, y, S + 49) * 4) : null),
})) flats.push({ x: f.x, y: f.y, flat: f.s[0] === "R" ? "Ripple" : "Coral", s: f.s.slice(1) });
// glints and leaping fish on the sea, crabs and gulls on the beaches
for (const p of scatter(map, {
  step: 90, seed: S + 61, free: (x, y) => !nearBridge(x, y, 30) && !map.kept(x, y),
  pick: (x, y, h, k) => {
    if (k === "deep") return y > 140 && h < 0.3 ? (h < 0.08 ? "Fish_Jump" : "Water_Glint") : null;
    if (k === "shallow") return h < 0.25 ? "Water_Glint" : null;
    if ((k === "sand" || k === "ice") && map.pathDist(x, y) > 20) return h < 0.16 ? "Crab" : h < 0.24 ? "Seagull" : null;
    return null;
  },
})) life.push(p);
for (let i = 0; i < 14; i++) {
  const a = (i / 14) * Math.PI * 2, rr = 0.45 + hash(i, 3, S + 66) * 0.4;
  life.push({ x: Math.round(lagoon[0] + Math.cos(a) * lagoon[2] * rr), y: Math.round(lagoon[1] + 40 + Math.sin(a) * lagoon[3] * rr * 0.6), s: "Water_Glint" });
}
life.push({ x: FALL_X - 30, y: 230, s: "Water_Glint" }, { x: FALL_X + 34, y: 240, s: "Water_Glint" });
// the headland round the titan: sea rocks, coral and shells scattered over the open ground
for (let i = 0; i < 70; i++) {
  const a = hash(i, 1, S + 97) * Math.PI * 2, r = 130 + hash(i, 2, S + 97) * 140;
  const x = Math.round(boss.x + Math.cos(a) * r * 1.4), y = Math.round(boss.y + Math.sin(a) * r * 0.75);
  if (y < 140 || map.blockedNear(x, y, 14) || map.pathDist(x, y) < 28) continue;
  const q = hash(i, 3, S + 97);
  if (q < 0.35) marksAt.push([q < 0.15 ? "Rock_Sea_L" : "Coral_Spire", x, y]);
  else if (q < 0.7) flats.push({ x, y, s: q < 0.5 ? "5" : q < 0.6 ? "6" : "10" });
  else if (q < 0.8) life.push({ x, y, s: "Crab" });
}
// the lighthouse atoll: pandanus and gulls; the shipwreck beach: driftwood and crates
marksAt.push(["Tree_Pandanus", 2620, 1960], ["Tree_Pandanus", 2900, 1960], ["Bush_Hibiscus", 2560, 1780], ["Driftwood", 1880, 1640], ["Driftwood", 2060, 1650]);
life.push({ x: 2990, y: 1700, s: "Seagull" }, { x: 2010, y: 1580, s: "Seagull" }, { x: 2470, y: 1560, s: "Water_Glint" });

// ---- assemble ----
const L = {
  map: "Aquatic Field",
  units: "pixels at PPU 16; origin top-left, y grows downward (Unity: worldY = -y/16)",
  size: [W, H],
  cliff: true,
  cleanEdges: true,
  tallGrass: 0.008,
  zones: map.zones,
  terrain: { clears: [], patches: map.patches, paths: map.paths, waterfallX: FALL_X, bridges: map.bridges },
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
write("Aquatic", "aquatic.mjs", L);
const trees = props.filter(p => p.s.startsWith("Tree")).length;
const objects = trees * 3 + (L.items.length - trees) + L.mobs.length + 20 + 40 + map.bridges.length * 8;
console.log(`Aquatic: trees=${trees} bushes=${props.length - trees} life=${life.length} flats=${L.flats.length} mobs=${L.mobs.length} objects~${objects}`);
if (objects > 3300) throw new Error("object budget " + objects);
