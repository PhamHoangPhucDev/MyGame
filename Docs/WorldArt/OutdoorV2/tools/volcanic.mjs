// Volcanic Field v2: two lava rivers cross the map west to east, joined by a lava channel in the east;
// stone bridges carry the roads over them (vertical decks over the rivers, a horizontal deck over the channel).
// Ash plains with charred groves, obsidian spikes, an old forge, and a caldera ringed with lava for the boss.
// No cliff: the map frame is an invisible wall ("border": true). The two v1 "falls" secrets become cracks.
// node Docs/WorldArt/OutdoorV2/tools/volcanic.mjs
import { W, H, Field, hash, vn, lineDist, grounds, scatter, nooks, validate, write } from "./layout_lib.mjs";

const S = 107;
const map = new Field({ cliff: false });

// ---- ground: ash plains (dark) and cinder fields (sand) under everything else ----
const ash = [[700, 1240, 430, 190], [2000, 1900, 560, 160], [1950, 1020, 320, 170], [520, 300, 380, 170], [2950, 1250, 240, 300]];
const cinder = [[1350, 300, 380, 150], [2650, 1700, 280, 130], [1150, 1900, 300, 120]];
for (const e of ash) map.zones.push({ kind: "dark", ell: e });
for (const e of cinder) map.zones.push({ kind: "sand", ell: e });

// ---- lava ----
const riverN = [[-20, 760], [400, 720], [800, 800], [1200, 760], [1600, 820], [2000, 760], [2400, 700], [2800, 760], [3220, 720]];
const riverS = [[-20, 1520], [500, 1480], [900, 1560], [1400, 1500], [1900, 1560], [2300, 1480], [2700, 1540], [3220, 1500]];
const channel = [[2380, 712], [2330, 950], [2380, 1200], [2320, 1490]];
const RW = 80;
map.zones.push({ kind: "lava", path: riverN, w: RW }, { kind: "lava", path: riverS, w: RW }, { kind: "lava", path: channel, w: 64 });
const pools = [[1500, 1080, 60, 34], [700, 1720, 50, 28], [2600, 1830, 70, 36], [1250, 420, 46, 26], [3000, 1380, 40, 24]];
for (const [x, y, rx, ry] of pools) map.zones.push({ kind: "lava", ell: [x, y, rx, ry] });
// caldera: a lava ring round the boss arena
const cal = { x: 2820, y: 330 };
map.zones.push({ kind: "lava", ell: [cal.x, cal.y, 330, 210] }, { kind: "grass", ell: [cal.x, cal.y, 250, 140] });

/** y of a west-east line at x. */
function lineY(pts, x) {
  for (let i = 1; i < pts.length; i++) {
    const [ax, ay] = pts[i - 1], [bx, by] = pts[i];
    if (x >= ax && x <= bx) return Math.round(ay + ((by - ay) * (x - ax)) / (bx - ax));
  }
  return pts[pts.length - 1][1];
}
// Vertical stone bridges over the rivers: centred on a cell seam, so the two cells under them (32 px) are walkable.
const vBridge = (x, y, half) => { const x0 = Math.floor(x / 16) * 16 + 4; map.bridges.push({ x0, x1: x0 + 24, y0: y - half, y1: y + half, hor: false }); return x0 + 12; };
const bS1 = vBridge(640, lineY(riverS, 652), 60), bS2 = vBridge(1700, lineY(riverS, 1712), 60);
const bN1 = vBridge(1000, lineY(riverN, 1012), 60), bN2 = vBridge(2600, lineY(riverN, 2612), 60);
const bC = vBridge(2820, 505, 50); // through the south of the caldera ring
// Horizontal bridge over the east channel, two cell rows deep.
map.bridges.push({ x0: 2260, x1: 2440, y0: 1088, y1: 1112, hor: true });

// ---- roads (w is the half width) ----
const portal = [380, 2060];
map.paths.push(
  { p: [portal, [600, 1800], [bS1, lineY(riverS, bS1) + 70], [bS1, lineY(riverS, bS1) - 70], [700, 1300], [1000, 1100], [bN1, lineY(riverN, bN1) + 70], [bN1, lineY(riverN, bN1) - 70], [1100, 500], [1500, 380], [2200, 400], [2600, 560], [bC, 600], [bC, 400]], w: 22 },
  { p: [[600, 1800], [1200, 1900], [1800, 1860], [2400, 1900], [2900, 1800]], w: 17 },
  { p: [[1800, 1860], [bS2, lineY(riverS, bS2) + 70], [bS2, lineY(riverS, bS2) - 70], [1700, 1250], [2000, 1100], [2440, 1100], [2700, 1100], [2900, 1000]], w: 17 },
  { p: [[2700, 1100], [bN2, lineY(riverN, bN2) + 70], [bN2, lineY(riverN, bN2) - 70], [2600, 560]], w: 17 },
  { p: [[1000, 1100], [500, 1050], [250, 900]], w: 17 },
  { p: [[1100, 500], [600, 400], [300, 300]], w: 17 },
  { p: [[700, 1300], [300, 1250]], w: 17 },
  { p: [[2000, 1100], [2000, 1300]], w: 17 },
);

// ---- grounds: 14 homes, Lv 9 near the portal → Lv 11 near the caldera (the titan is Lv 12) ----
const team = (lv, n, seed) => Array.from({ length: n }, (_, i) => {
  const r = hash(seed, i, S);
  const mob = lv <= 9 ? (r < 0.3 ? "Goblin" : r < 0.55 ? "Goblin Archer" : r < 0.8 ? "Satyr" : "Dryad")
    : lv === 10 ? (r < 0.3 ? "Satyr" : r < 0.55 ? "Gobrider" : r < 0.8 ? "Dryad Rider" : "Goblin Archer")
    : r < 0.35 ? "Elite Gobrider" : r < 0.6 ? "Gobrider" : r < 0.85 ? "Dryad Rider" : "Warlord";
  return [mob, lv < 11 && hash(i, seed, S + 5) < 0.3 ? lv + 1 : lv];
});
const homes = [
  [900, 1900, 9, 5], [1500, 2010, 9, 4], [300, 1290, 9, 6], [2150, 1720, 9, 5],
  [1250, 1250, 10, 5], [2800, 1990, 10, 5], [650, 980, 10, 4], [2000, 1330, 10, 5],
  [2900, 1250, 10, 6], [400, 430, 10, 5], [950, 580, 11, 5], [1600, 580, 11, 6],
  [2100, 270, 11, 5], [3000, 980, 11, 4],
];
const list = homes.map(([x, y, lv, n], i) => [x, y, team(lv, n, i + 1)]);
const marksAt = [], groundFlats = [];
homes.forEach(([x, y], i) => {
  for (let s = 0; s < 8; s++) {
    const a = hash(x, s, S + 70) * Math.PI * 2, r = (s < 5 ? 6 : 30) + hash(s, y, S + 71) * (s < 5 ? 34 : 40);
    const p = { x: Math.round(x + Math.cos(a) * r * 1.3), y: Math.round(y + Math.sin(a) * r * 0.75) };
    groundFlats.push(s < 5 ? { ...p, flat: "Worn", s: String(s % 3) } : { ...p, s: s < 7 ? "15" : "8" });
  }
  map.keepOut.push({ x, y, r: 200 });
  const mark = i % 2 === 0 ? "Obsidian_Spike" : "Basalt_Pillar";
  for (let s = 0; s < 3; s++) {
    const a = (s / 3) * Math.PI * 2 + hash(i, s, S + 80) * 0.7;
    marksAt.push([mark, Math.round(x + Math.cos(a) * 118), Math.round(y + Math.sin(a) * 74)]);
  }
});
const boss = { mob: "Magma Titan", x: cal.x, y: 300, lv: 12, gear: "volc_boss_blade" };
map.patches.push({ x: boss.x, y: boss.y + 20, rx: 150, ry: 80 });
map.keepOut.push({ x: cal.x, y: cal.y, r: 340 }, { x: portal[0], y: portal[1], r: 170 });

// ---- landmarks ----
const marks = [
  ["Old_Forge", 1360, 1690, 130], ["Fallen_Golem", 520, 700, 110], ["Ash_Shrine", 1850, 430, 100],
  ["Smoke_Vent", 2560, 1330, 80], ["Obsidian_Ring", 2960, 1610, 100],
];
for (const [, x, y, r] of marks) map.keepOut.push({ x, y, r });

// ---- secrets: same ids and loot as v1; the two falls (s06, s09) become cracks ----
const secretList = [
  ["bush", 620, 1700, 480, 1690, 40], ["crack", 1000, 1100, 880, 1190, 40], ["canopy", 1100, 500, 1180, 620, 38],
  ["bush", 1200, 1900, 1230, 2040, 40], ["crack", 2000, 1100, 2080, 980, 40], ["crack", 300, 300, 170, 220, 40],
  ["bush", 2400, 1900, 2420, 2050, 40], ["canopy", 2700, 1100, 2760, 1220, 38], ["crack", 2900, 1800, 3060, 1760, 40],
  ["crack", 2200, 400, 2250, 530, 60],
];
const loot = [["pet_egg_shard", 4, 0], ["pet_egg_shard", 4, 0], ["pet_egg_shard", 5, 0], ["gem_ruby", 2, 0], ["gem_sapphire", 3, 0],
  ["gem_emerald", 2, 0], ["herb", 6, 100], ["ore", 6, 120], ["mystery_pet_egg", 1, 0], ["mystery_pet_egg", 1, 0]];
for (const [, ex, ey, nx, ny, r] of secretList) map.keepOut.push({ x: nx, y: ny, r: r + 18 }, { x: (ex + nx) / 2, y: (ey + ny) / 2, r: 22 });
const { secrets, chests } = nooks("volc_", secretList, loot);

// ---- vegetation: charred groves and fire-leaf thickets on the ash, open plains with ember blooms ----
const GROVE = 0.56;
const nearLava = (x, y) => lineDist(x, y, riverN) < 110 || lineDist(x, y, riverS) < 110 || lineDist(x, y, channel) < 96;
const offBridge = (x, y) => !map.bridges.some(b => x > b.x0 - 40 && x < b.x1 + 40 && y > b.y0 - 40 && y < b.y1 + 40);
const free = (x, y) => !map.blockedNear(x, y, 16) && map.pathDist(x, y) > 22 && !map.kept(x, y) && offBridge(x, y);
const grove = (x, y) => {
  const edge = Math.min(x, W - x, y, H - y);
  return vn(x / 280, y / 280, S) * 0.62 + vn(x / 95, y / 95, S + 3) * 0.38 + (edge < 140 ? 0.3 : 0);
};
const BUSH = ["Bush_Ember", "Bush_Thorn", "Bush_Ashfern"];
const props = scatter(map, {
  step: 46, seed: S, free,
  pick: (x, y, h, k) => {
    if (k === "sand") return h < 0.05 ? "Obsidian_Shard" : h < 0.09 ? "Rock_Basalt_M" : null;
    if (k === "dark") { const r = hash(x, y, S + 6); return h < 0.05 ? (r < 0.6 ? "Tree_Charred" : "Rock_Basalt_L") : h < 0.1 ? (r < 0.5 ? "Rock_Basalt_M" : "Bush_Ashfern") : null; }
    if (k !== "grass") return null;
    const g = grove(x, y), r = hash(x, y, S + 6);
    if (g > GROVE) {
      if (h < 0.18) return BUSH[Math.floor(r * 3)];
      if (nearLava(x, y)) return r < 0.7 ? "Tree_Charred" : "Tree_Ashpine";
      return r < 0.34 ? "Tree_Fireleaf" : r < 0.62 ? "Tree_Ashpine" : r < 0.86 ? "Tree_Charred" : "Tree_Emberpalm";
    }
    if (g > GROVE - 0.07) return h < 0.5 ? BUSH[Math.floor(r * 3)] : null;
    if (h < 0.035) return r < 0.4 ? "Tree_Charred" : r < 0.7 ? "Tree_Emberpalm" : "Tree_Fireleaf";
    if (h < 0.07) return r < 0.4 ? "Rock_Basalt_L" : r < 0.75 ? "Rock_Basalt_M" : "Obsidian_Shard";
    if (h < 0.09) return BUSH[Math.floor(r * 3)];
    return null;
  },
});
const flats = [...groundFlats], life = [];
const meadow = (x, y) => grove(x, y) < GROVE - 0.1 && map.kind(x, y) === "grass" && map.pathDist(x, y) > 30 && !map.blockedNear(x, y, 30) && !map.kept(x, y, -60);
for (let y = 160; y < H - 120; y += 150)
  for (let x = 60; x < W - 60; x += 150) {
    const bx = Math.round(x + (hash(x, y, S + 50) - 0.5) * 110), by = Math.round(y + (hash(x, y, S + 51) - 0.5) * 90);
    if (hash(x, y, S + 52) > 0.34 || !meadow(bx, by)) continue;
    const kind = Math.floor(hash(x, y, S + 53) * 3);
    for (let f = 0; f < 9; f++) {
      const a = hash(f, x, y) * Math.PI * 2, r = Math.sqrt(hash(y, f, x)) * 26;
      flats.push({ x: Math.round(bx + Math.cos(a) * r * 1.4), y: Math.round(by + Math.sin(a) * r), s: String(f < 6 ? kind : 3) });
    }
    if (hash(x, y, S + 54) < 0.6) life.push({ x: bx + 4, y: by - 8, s: "Ember_Moth" });
  }
for (const f of scatter(map, {
  step: 26, seed: S + 40,
  free: (x, y) => !map.blockedNear(x, y, 8) && !map.kept(x, y, -120),
  pick: (x, y, h, k) => {
    if (h > (k === "grass" ? 0.17 : 0.12)) return null;
    const f = hash(x, y, S + 41);
    if (k === "dirt") return f < 0.5 ? "4" : f < 0.7 ? "8" : null;
    if (nearLava(x, y) && f < 0.5) return f < 0.25 ? "5" : "11";
    return f < 0.16 ? "9" : f < 0.3 ? "3" : f < 0.44 ? "12" : f < 0.56 ? "6" : f < 0.66 ? "10" : f < 0.74 ? "13" : f < 0.8 ? "7" : f < 0.9 ? "4" : "14";
  },
})) flats.push(f);
// Ash drifts on the plains and scorched ground along the lava banks (baked flats).
for (const f of scatter(map, {
  step: 58, seed: S + 47,
  free: (x, y) => !map.blockedNear(x, y, 20) && map.pathDist(x, y) > 18 && !map.kept(x, y, -150),
  pick: (x, y, h, k) => ((k === "grass" || k === "dark") && h < 0.3 ? String(Math.floor(hash(x, y, S + 48) * 3)) : null),
})) flats.push({ ...f, flat: "Ash" });
for (const line of [riverN, riverS, channel])
  for (let i = 1; i < line.length; i++) {
    const [ax, ay] = line[i - 1], [bx, by] = line[i], len = Math.hypot(bx - ax, by - ay);
    for (let t = 0; t < len; t += 30) {
      const px = ax + ((bx - ax) * t) / len, py = ay + ((by - ay) * t) / len, nx = -(by - ay) / len, ny = (bx - ax) / len;
      for (const side of [-1, 1]) {
        const x = Math.round(px + nx * side * 58), y = Math.round(py + ny * side * 58);
        if (map.kind(x, y) === "grass" && !map.blockedNear(x, y, 6) && hash(x, y, S + 62) < 0.3) flats.push({ x, y, flat: "Scorch", s: String(Math.floor(hash(y, x, S + 63) * 3)) });
      }
      // bubbles and glints on the lava itself
      const r = hash(Math.round(px), Math.round(py), S + 64);
      if (r < 0.45 && offBridge(px, py)) life.push({ x: Math.round(px + (r - 0.22) * 60), y: Math.round(py), s: r < 0.22 ? "Lava_Bubble" : "Lava_Glint" });
    }
  }
// Cooled crust rafts and bright swirls drifting on all the lava (baked flats, no tile grid).
for (const f of scatter(map, {
  step: 30, seed: S + 90, free: () => true,
  pick: (x, y, h, k) => (k === "lava" && offBridge(x, y) && h < 0.62 ? String(h < 0.12 ? 0 : h < 0.2 ? 1 : h < 0.27 ? 2 : h < 0.46 ? 3 : 4) : null),
})) flats.push({ ...f, flat: "Crust" });
// The caldera: a ring of obsidian spikes and basalt pillars round the arena, embers off the rim, bubbles in the ring.
for (let i = 0; i < 12; i++) {
  const a = (i / 12) * Math.PI * 2 + 0.2;
  const x = Math.round(cal.x + Math.cos(a) * 214), y = Math.round(cal.y + Math.sin(a) * 118);
  if (Math.abs(x - bC) < 50 && y > cal.y) continue;
  marksAt.push([i % 3 === 1 ? "Basalt_Pillar" : "Obsidian_Spike", x, y]);
}
for (let i = 0; i < 20; i++) {
  const a = (i / 20) * Math.PI * 2, x = Math.round(cal.x + Math.cos(a) * 290), y = Math.round(cal.y + Math.sin(a) * 176);
  if (Math.abs(x - bC) < 40 && y > cal.y) continue;
  life.push({ x, y, s: i % 2 ? "Lava_Bubble" : "Lava_Glint" });
  if (i % 3 === 0) life.push({ x: Math.round(cal.x + Math.cos(a) * 236), y: Math.round(cal.y + Math.sin(a) * 140), s: "Ember_Float" });
}
for (let i = 0; i < 14; i++) {
  const a = hash(i, 1, S + 95) * Math.PI * 2, r = 0.35 + hash(i, 2, S + 95) * 0.5;
  flats.push({ x: Math.round(cal.x + Math.cos(a) * 230 * r), y: Math.round(cal.y + Math.sin(a) * 125 * r), flat: "Scorch", s: String(i % 3) });
}
for (const [x, y, rx] of pools) life.push({ x, y, s: "Lava_Bubble" }, { x: x + Math.round(rx / 2), y: y - 6, s: "Lava_Glint" });
// Embers rising off the banks and vents, salamanders on warm stones, smoke from the forge and vent.
for (const p of scatter(map, {
  step: 92, seed: S + 61, free: (x, y) => offBridge(x, y) && !map.kept(x, y) && !map.blockedNear(x, y, 8),
  pick: (x, y, h, k) => (k === "grass" && nearLava(x, y) && h < 0.55 ? "Ember_Float"
    : k === "grass" && h < 0.14 && map.pathDist(x, y) > 20 ? "Salamander"
    : k === "grass" && h > 0.82 && grove(x, y) < GROVE - 0.1 ? "Ember_Float" : null),
})) life.push(p);
life.push({ x: 1400, y: 1600, s: "Smoke_Puff" }, { x: 2560, y: 1300, s: "Smoke_Puff" }, { x: 2575, y: 1290, s: "Ember_Float" });

// ---- assemble ----
const L = {
  map: "Volcanic Field",
  units: "pixels at PPU 16; origin top-left, y grows downward (Unity: worldY = -y/16)",
  size: [W, H],
  cliff: false,
  border: true,
  cleanEdges: true,
  tallGrass: 0.006,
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
validate(map, L, secretList);
write("Volcanic", "volcanic.mjs", L);
const trees = props.filter(p => p.s.startsWith("Tree")).length;
const objects = trees * 3 + (L.items.length - trees) + L.mobs.length + 20 + 40 + map.bridges.length * 8;
console.log(`Volcanic: trees=${trees} bushes=${props.length - trees} life=${life.length} flats=${L.flats.length} mobs=${L.mobs.length} objects~${objects}`);
if (objects > 3300) throw new Error("object budget " + objects);
