// Sky Field v2: a great archipelago of floating islands in open sky. The portal stands on the Gate isle in the south-west;
// a cloud bank carries the road up to Highmeadow, the huge central island with its blue tarn and a stream that spills off
// the rim into the sky. The Windmill isle hangs to the west, the Shrine isle to the north (a rope bridge climbs to it), the
// Pillar isle to the east (a second rope bridge) with the Bell isle below it, and far to the north-east the marble
// Tempest Court where the Storm Titan waits, reached by a long cloud bank or the great rope bridge from the Shrine isle.
// Small islets drift everywhere so the sky is never empty.
// Ground kinds: grass = highland meadow, dark = meadow shade, forest = grove floor, sand = walkable cloud bank,
// ice = old marble paving, shallow = tarn water, deep = deep tarn (blocks), void = open sky (blocks).
// node Docs/WorldArt/OutdoorV2/tools/sky.mjs
import { W, H, Field, hash, vn, grounds, scatter, nooks, validate, write } from "./layout_lib.mjs";

const S = 177;
const map = new Field({ cliff: false });

// everything starts as sky; islands, clouds and water are painted over it in order (later zones win)
map.zones.push({ kind: "void", poly: [[-20, -20], [W + 20, -20], [W + 20, H + 20], [-20, H + 20]] });

// an island: a body ellipse plus rim lobes (capes and bays), meadow on top, an optional cloud skirt round some lobes,
// then shade and grove patches so the meadow is never one flat colour
const isles = [];
const island = (e, seed, skirt) => {
  const parts = [e];
  for (let k = 0; k < 10; k++) {
    const a = (k / 10) * Math.PI * 2 + hash(k, seed, S + 20) * 0.5, out = 0.72 + hash(seed, k, S + 21) * 0.22;
    const r = 0.2 + hash(k, k + seed, S + 22) * 0.2;
    parts.push([Math.round(e[0] + Math.cos(a) * e[2] * out), Math.round(e[1] + Math.sin(a) * e[3] * out), Math.round(e[2] * r), Math.round(e[3] * r * 1.1)]);
  }
  if (skirt) parts.forEach((p, i) => { if (i > 0 && hash(i, seed, S + 24) < skirt) map.zones.push({ kind: "sand", ell: [p[0], p[1] + 10, p[2] + 46, p[3] + 30] }); });
  for (const p of parts) map.zones.push({ kind: "grass", ell: p });
  isles.push(e);
};
const shade = e => {
  for (let k = 0; k < 7; k++) {
    const a = hash(k, e[0], S + 30) * Math.PI * 2, r = Math.sqrt(hash(e[1], k, S + 31)) * 0.6;
    const x = Math.round(e[0] + Math.cos(a) * e[2] * r), y = Math.round(e[1] + Math.sin(a) * e[3] * r);
    const rx = Math.round(e[2] * (0.14 + hash(k, k, S + 32) * 0.14)), ry = Math.round(rx * 0.62);
    map.zones.push({ kind: hash(x, y, S + 33) < 0.3 ? "forest" : "dark", ell: [x, y, rx, ry] });
  }
};

const gate = [520, 1900, 330, 230], main = [1240, 1080, 530, 420], west = [300, 640, 220, 260], north = [1420, 330, 430, 200];
const east = [2330, 1200, 450, 490], bell = [2560, 1960, 400, 210], court = [2820, 470, 330, 260];
island(gate, 1, 0.4); island(main, 2, 0.3); island(west, 3, 0.5); island(north, 4, 0.4);
island(east, 5, 0.3); island(bell, 6, 0.5); island(court, 7, 0.6);
for (const e of [gate, main, west, north, east, bell]) shade(e);

// drifting islets: meadow rocks too small to reach, some with a cloud skirt
for (const [x, y, rx, ry] of [[1000, 200, 70, 40], [180, 1260, 80, 48], [760, 1430, 60, 34], [1900, 640, 90, 50], [1980, 1700, 70, 40],
  [3060, 1100, 110, 60], [2950, 1560, 70, 40], [1500, 2080, 120, 56], [2100, 280, 60, 34], [3080, 1880, 60, 36], [1160, 1880, 80, 44], [2240, 2120, 70, 34]]) {
  if (hash(x, y, S + 40) < 0.5) map.zones.push({ kind: "sand", ell: [x, y + 8, rx + 34, ry + 22] });
  map.zones.push({ kind: "grass", ell: [x, y, rx, ry] });
}

// Highmeadow's tarn and the stream that spills off the east rim into the sky
const tarn = [1300, 1180, 190, 110];
map.zones.push({ kind: "shallow", path: [[1440, 1210], [1560, 1290], [1700, 1300], [1830, 1340]], w: 54 });
map.zones.push({ kind: "shallow", ell: tarn }, { kind: "deep", ell: [1290, 1170, 90, 46] });

// marble: the Tempest Court, the Shrine plaza and the old stair-landing on the Pillar isle
map.zones.push({ kind: "ice", ell: [2830, 470, 190, 120] }, { kind: "ice", ell: [1560, 300, 120, 64] }, { kind: "ice", ell: [2380, 1330, 110, 66] });

// cloud banks you can walk on: Gate → Highmeadow, Windmill isle → Highmeadow, Pillar isle → Bell isle, Pillar isle → Court
const cloud = (p, w) => map.zones.push({ kind: "sand", path: p, w });
cloud([[690, 1720], [760, 1600], [830, 1470]], 160);
cloud([[480, 760], [620, 840], [780, 900]], 110);
cloud([[2420, 1620], [2470, 1760], [2530, 1820]], 160);
cloud([[2420, 760], [2520, 690], [2600, 660]], 110);

// rope bridges: Highmeadow → Shrine isle (vertical), Highmeadow → Pillar isle, and the great span Shrine isle → Court
map.bridges.push({ x0: 1388, x1: 1412, y0: 500, y1: 690, hor: false });
map.bridges.push({ x0: 1700, x1: 1950, y0: 1088, y1: 1112, hor: true });
map.bridges.push({ x0: 1800, x1: 2510, y0: 368, y1: 392, hor: true });

const nearBridge = (x, y, pad) => map.bridges.some(b => x > b.x0 - pad && x < b.x1 + pad && y > b.y0 - pad && y < b.y1 + pad);

// ---- roads (w is the half width): old stone paths ----
const portal = [520, 2010];
map.paths.push(
  { p: [portal, [560, 1880], [700, 1720], [820, 1500], [960, 1360], [1050, 1150], [1120, 940], [1400, 760], [1400, 690]], w: 18 },
  { p: [[1400, 500], [1400, 400], [1560, 300], [1800, 380]], w: 15 },
  { p: [[2510, 380], [2640, 410]], w: 15 },
  { p: [[1120, 940], [800, 920], [560, 800], [380, 660], [320, 520]], w: 15 },
  { p: [[960, 1360], [1250, 1400], [1500, 1340], [1660, 1180], [1720, 1100]], w: 15 },
  { p: [[1950, 1100], [2200, 1100], [2380, 1330], [2440, 1560], [2470, 1760], [2560, 1940], [2780, 1980]], w: 14 },
  { p: [[2200, 1100], [2330, 900], [2420, 760], [2600, 660], [2690, 590]], w: 14 },
  { p: [[560, 1880], [300, 1820], [240, 1960]], w: 13 },
  { p: [[1400, 760], [1600, 880], [1660, 1100]], w: 13 },
);

// ---- grounds: 14 homes, Lv 15 near the portal → Lv 17 on the far isles (the titan is Lv 18) ----
const team = (lv, n, seed) => Array.from({ length: n }, (_, i) => {
  const r = hash(seed, i, S);
  const mob = lv <= 15 ? (r < 0.3 ? "Goblin" : r < 0.55 ? "Goblin Archer" : r < 0.8 ? "Satyr" : "Dryad")
    : lv === 16 ? (r < 0.3 ? "Satyr" : r < 0.55 ? "Gobrider" : r < 0.8 ? "Dryad Rider" : "Goblin Archer")
    : r < 0.35 ? "Elite Gobrider" : r < 0.6 ? "Gobrider" : r < 0.85 ? "Dryad Rider" : "Warlord";
  return [mob, lv < 17 && hash(i, seed, S + 5) < 0.3 ? lv + 1 : lv];
});
const homes = [
  [300, 1760, 15, 5], [780, 1940, 15, 4], [1000, 1380, 15, 5], [860, 1180, 15, 5],
  [340, 560, 16, 5], [1050, 760, 16, 5], [1320, 1380, 16, 5], [1620, 960, 16, 5], [1200, 330, 16, 5], [1700, 300, 16, 5],
  [2300, 1000, 17, 5], [2280, 1480, 17, 6], [2620, 1980, 17, 5], [2560, 1250, 17, 5],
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
  // a broken column or a sky rock marks each camp
  for (let s = 0, tries = 0; s < 2 && tries < 24; tries++) {
    const a = hash(i, tries, S + 80) * Math.PI * 2, r = 110 + hash(tries, i, S + 81) * 30;
    const mx = Math.round(x + Math.cos(a) * r), my = Math.round(y + Math.sin(a) * r * 0.62);
    if (map.pathDist(mx, my) < 34 || map.blockedNear(mx, my, 14)) continue;
    marksAt.push([hash(i, tries, S + 82) < 0.5 ? "Column_Broken" : "Rock_Sky_L", mx, my]);
    s++;
  }
});
const boss = { mob: "Storm Titan", x: 2850, y: 450, lv: 18, gear: "sky_boss_plate" };
map.keepOut.push({ x: boss.x, y: boss.y, r: 230 }, { x: portal[0], y: portal[1], r: 170 });

// ---- landmarks ----
const marks = [
  ["Wind_Shrine", 1560, 270, 110], ["Windmill", 250, 760, 100], ["Cloud_Pillars", 2440, 1300, 90],
  ["Sky_Bell", 2420, 2000, 90], ["Star_Dial", 1100, 1240, 70],
];
for (const [, x, y, r] of marks) map.keepOut.push({ x, y, r });

// ---- secrets: same ids, kinds and loot as v1; the two "falls" nooks become canopy nooks (no cliff here) ----
const secretList = [
  ["bush", 700, 1720, 600, 1790, 40], ["crack", 960, 1360, 900, 1460, 40], ["canopy", 1120, 940, 1220, 1000, 38],
  ["bush", 520, 780, 420, 760, 40], ["crack", 380, 660, 470, 600, 40], ["canopy", 1250, 1400, 1150, 1450, 38],
  ["bush", 2200, 1100, 2140, 1200, 40], ["canopy", 1600, 880, 1520, 820, 38], ["canopy", 1400, 400, 1290, 440, 38],
  ["crack", 2650, 420, 2660, 560, 40],
];
const loot = [["pet_egg_shard", 6, 0], ["pet_egg_shard", 6, 0], ["pet_egg_shard", 7, 0], ["gem_ruby", 3, 0], ["gem_sapphire", 3, 0],
  ["gem_emerald", 3, 0], ["herb", 10, 180], ["ore", 10, 200], ["mystery_pet_egg", 1, 0], ["mystery_pet_egg", 1, 0]];
for (const [, ex, ey, nx, ny, r] of secretList) map.keepOut.push({ x: nx, y: ny, r: r + 18 }, { x: (ex + nx) / 2, y: (ey + ny) / 2, r: 22 });
const { secrets, chests } = nooks("sky_", secretList, loot);

// ---- vegetation: silver birches and wind pines in groves, blossom trees round the tarn and the shrine ----
const GROVE = 0.52;
const free = (x, y) => !map.blockedNear(x, y, 18) && map.pathDist(x, y) > 22 && !map.kept(x, y) && !nearBridge(x, y, 40);
const grove = (x, y) => vn(x / 280, y / 280, S) * 0.62 + vn(x / 90, y / 90, S + 3) * 0.38;
const props = scatter(map, {
  step: 44, seed: S, free,
  pick: (x, y, h, k) => {
    const r = hash(x, y, S + 6);
    if (k === "sand") return h < 0.04 ? "Rock_Sky_M" : null;
    if (k === "ice") return h < 0.1 ? "Column_Broken" : h < 0.14 ? "Crystal_Shard" : null;
    if (k === "shallow") return null;
    if (k !== "grass" && k !== "dark" && k !== "forest") return null;
    const g = grove(x, y);
    if (g > GROVE) {
      if (h < 0.16) return r < 0.5 ? "Bush_Lavender" : "Bush_Cloudberry";
      return r < 0.42 ? "Tree_Silverbirch" : r < 0.8 ? "Tree_Windpine" : "Tree_Blossom";
    }
    if (g > GROVE - 0.07) return h < 0.5 ? (r < 0.5 ? "Bush_Lavender" : r < 0.8 ? "Bush_Feathergrass" : "Bush_Cloudberry") : null;
    if (h < 0.03) return r < 0.6 ? "Tree_Blossom" : "Tree_Silverbirch";
    if (h < 0.05) return r < 0.5 ? "Rock_Sky_L" : "Crystal_Shard";
    if (h < 0.075) return r < 0.5 ? "Bush_Feathergrass" : "Bush_Lavender";
    return null;
  },
});
const flats = [...groundFlats], life = [];
// the earthen side of every island hangs under its south rim (baked), so the isles read as floating
for (let cy = 1; cy < H / 16; cy++)
  for (let cx = 0; cx < W / 16; cx++) {
    const x = cx * 16 + 8, y = cy * 16 + 8, up = map.kind(x, y - 16);
    if (map.kind(x, y) !== "void" || up === "void" || up === "sand" || up === "shallow" || map.onBridge(x, y) || map.onBridge(x, y - 16)) continue;
    flats.push({ x, y: cy * 16 + 34, flat: "Rim", s: String(cx % 4) });
  }
// meadow flower patches with butterflies
const meadow = (x, y) => grove(x, y) < GROVE - 0.1 && map.kind(x, y) === "grass" && map.pathDist(x, y) > 30 && !map.blockedNear(x, y, 34) && !map.kept(x, y, -60);
for (let y = 160; y < H - 120; y += 140)
  for (let x = 60; x < W - 60; x += 140) {
    const bx = Math.round(x + (hash(x, y, S + 50) - 0.5) * 100), by = Math.round(y + (hash(x, y, S + 51) - 0.5) * 80);
    if (hash(x, y, S + 52) > 0.45 || !meadow(bx, by)) continue;
    const kind = Math.floor(hash(x, y, S + 53) * 3);
    for (let f = 0; f < 10; f++) {
      const a = hash(f, x, y) * Math.PI * 2, r = Math.sqrt(hash(y, f, x)) * 28;
      flats.push({ x: Math.round(bx + Math.cos(a) * r * 1.4), y: Math.round(by + Math.sin(a) * r), s: String(f < 7 ? kind : f < 9 ? 14 : 3) });
    }
    if (hash(x, y, S + 54) < 0.7) life.push({ x: bx + 4, y: by - 8, s: "Butterfly" });
  }
for (const f of scatter(map, {
  step: 26, seed: S + 40,
  free: (x, y) => !map.blockedNear(x, y, 8) && !map.kept(x, y, -120),
  pick: (x, y, h, k) => {
    if (h > (k === "grass" || k === "dark" ? 0.17 : 0.13)) return null;
    const f = hash(x, y, S + 41);
    if (k === "dirt") return f < 0.4 ? "4" : null;
    if (k === "sand") return f < 0.25 ? "11" : null;
    if (k === "ice") return f < 0.35 ? "9" : f < 0.55 ? "6" : f < 0.7 ? "7" : null;
    if (k === "shallow") return null;
    return f < 0.16 ? "12" : f < 0.3 ? "3" : f < 0.42 ? "0" : f < 0.52 ? "1" : f < 0.6 ? "2" : f < 0.7 ? "13" : f < 0.78 ? "5" : f < 0.86 ? "10" : f < 0.92 ? "4" : null;
  },
})) flats.push(f);
// marble tiles baked on the paving, fallen petals under the blossom trees
for (const f of scatter(map, {
  step: 36, seed: S + 47,
  free: (x, y) => !map.blockedNear(x, y, 10) && map.pathDist(x, y) > 10 && !map.kept(x, y, -150),
  pick: (x, y, h, k) => (k === "ice" && h < 0.22 ? "M" + Math.floor(hash(x, y, S + 48) * 3) : null),
})) flats.push({ x: f.x, y: f.y, flat: "Marble", s: f.s.slice(1) });
for (const t of props.filter(p => p.s === "Tree_Blossom"))
  for (let k = 0; k < 2; k++) flats.push({ x: t.x + Math.round((hash(t.x, k, S + 90) - 0.5) * 50), y: t.y + 6 + Math.round(hash(k, t.y, S + 91) * 10), flat: "Petals", s: String(k + (t.x % 2)) });
// clouds drifting below the islands, wind wisps over the meadows, glints on the tarn and swallows on the paths
for (const p of scatter(map, {
  step: 100, seed: S + 61, free: (x, y) => !nearBridge(x, y, 40) && !map.kept(x, y),
  pick: (x, y, h, k) => {
    if (k === "void") return h < 0.3 && map.kind(x, y - 48) === "void" && map.kind(x - 30, y) === "void" && map.kind(x + 30, y) === "void" ? "Cloud_Drift" : null;
    if (k === "shallow") return h < 0.4 ? "Water_Glint" : null;
    if ((k === "grass" || k === "dark") && map.pathDist(x, y) > 24) return h < 0.08 ? "Wind_Wisp" : h < 0.12 ? "Swallow" : null;
    return null;
  },
})) life.push(p);
for (let i = 0; i < 12; i++) {
  const a = (i / 12) * Math.PI * 2, rr = 0.5 + hash(i, 3, S + 66) * 0.35;
  const x = Math.round(tarn[0] + Math.cos(a) * tarn[2] * rr), y = Math.round(tarn[1] + 10 + Math.sin(a) * tarn[3] * rr * 0.6);
  if (map.kind(x, y) === "shallow") life.push({ x, y, s: "Water_Glint" });
}
// the Tempest Court: broken columns and crystals round the marble ring
for (let i = 0; i < 10; i++) {
  const a = (i / 10) * Math.PI * 2 + hash(i, 1, S + 95) * 0.3, rr = 190 + hash(i, 2, S + 95) * 30;
  const x = Math.round(boss.x + Math.cos(a) * rr), y = Math.round(boss.y + 20 + Math.sin(a) * rr * 0.65);
  if (map.blockedNear(x, y, 14) || map.pathDist(x, y) < 26) continue;
  marksAt.push([i % 3 === 0 ? "Crystal_Shard" : i % 3 === 1 ? "Column_Broken" : "Rock_Sky_L", x, y]);
}
flats.push({ x: boss.x - 20, y: boss.y + 70, flat: "Rose", s: "0" });
marksAt.push(["Tree_Blossom", 1440, 230], ["Tree_Blossom", 1690, 240], ["Bush_Lavender", 1620, 340], ["Tree_Blossom", 1120, 1070], ["Tree_Blossom", 1500, 1060]);

// ---- assemble ----
const L = {
  map: "Sky Field",
  units: "pixels at PPU 16; origin top-left, y grows downward (Unity: worldY = -y/16)",
  size: [W, H],
  cliff: false,
  border: true,
  cleanEdges: true,
  tallGrass: 0.008,
  zones: map.zones,
  terrain: { clears: [], patches: map.patches, paths: map.paths, bridges: map.bridges },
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
if (process.env.ASCII) { const ch = { void: " ", grass: ".", dark: ".", forest: ".", sand: "~", ice: "#", shallow: "w", deep: "W", dirt: "+" }; const mk = {}; homes.forEach(([x, y, lv]) => mk[Math.floor(y / 64) + "," + Math.floor(x / 64)] = String(lv - 10)); mk[Math.floor(boss.y / 64) + "," + Math.floor(boss.x / 64)] = "B"; mk[Math.floor(portal[1] / 64) + "," + Math.floor(portal[0] / 64)] = "P"; for (const b of map.bridges) for (let y = b.y0; y <= b.y1; y += 32) for (let x = b.x0; x <= b.x1; x += 32) mk[Math.floor(y / 64) + "," + Math.floor(x / 64)] = "="; for (let y = 0; y < H; y += 64) { let s = ""; for (let x = 0; x < W; x += 64) s += mk[Math.floor(y / 64) + "," + Math.floor(x / 64)] || ch[map.kind(x + 32, y + 32)] || "?"; console.log(s); } }
validate(map, L, secretList);
write("Sky", "sky.mjs", L);
const trees = props.filter(p => p.s.startsWith("Tree")).length;
const objects = trees * 3 + (L.items.length - trees) + L.mobs.length + 20 + 40 + map.bridges.length * 8;
console.log(`Sky: trees=${trees} bushes=${props.length - trees} life=${life.length} flats=${L.flats.length} mobs=${L.mobs.length} objects~${objects} isles=${isles.length}`);
if (objects > 3300) throw new Error("object budget " + objects);
