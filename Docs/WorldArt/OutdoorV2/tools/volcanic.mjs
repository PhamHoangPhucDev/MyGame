// Volcanic Field v2: a black basalt cliff along the north with a lavafall that pours into a great lava lake (an island
// shrine in it). Two meandering lava rivers leave the lake, south-west and south-east, crossed by stone causeways.
// Fertile green volcanic meadows with fireleaf groves and ember palms, pale ash plains in the north-west, red cinder
// fields round the lake, an ancient emberwood tree, an old forge, and an open volcano summit for the Magma Titan.
// Ground kinds: grass = meadow, dark = meadow shade, forest = grove floor, sand = cinder, ice = ash plain (walkable).
// node Docs/WorldArt/OutdoorV2/tools/volcanic.mjs
import { W, H, Field, hash, vn, lineDist, grounds, scatter, nooks, validate, write } from "./layout_lib.mjs";

const S = 107;
const map = new Field({ cliff: true });
const FALL_X = 1500;

// ---- ground zones (later zones win) ----
const ash = [[560, 470, 500, 270], [2760, 430, 440, 300], [3000, 1150, 200, 160]];
const cinder = [[1700, 770, 480, 260], [2560, 1320, 230, 120], [700, 1480, 200, 90], [2800, 400, 270, 170]];
for (const e of ash) map.zones.push({ kind: "ice", ell: e });
for (const e of cinder) map.zones.push({ kind: "sand", ell: e });

// ---- lava: the fall river, the lake, two meandering rivers, organic banks, pools ----
const fallRiver = [[FALL_X, 40], [1480, 250], [1540, 420], [1610, 610]];
const riverSE = [[2050, 840], [2300, 1000], [2480, 1200], [2620, 1420], [2860, 1620], [3220, 1720]];
const riverSW = [[1340, 860], [1120, 1040], [920, 1260], [700, 1440], [420, 1560], [-20, 1620]];
const lake = [1700, 770, 400, 200];
// cinder banks along both rivers, under the lava
map.zones.push({ kind: "sand", path: riverSE, w: 170 }, { kind: "sand", path: riverSW, w: 156 }, { kind: "sand", path: fallRiver, w: 150 });
map.zones.push({ kind: "lava", path: fallRiver, w: 76 }, { kind: "lava", ell: lake },
  { kind: "lava", path: riverSE, w: 88 }, { kind: "lava", path: riverSW, w: 74 });

/** Point of a polyline at x (first segment spanning x, either direction). */
function atX(pts, x) {
  for (let i = 1; i < pts.length; i++) {
    const [ax, ay] = pts[i - 1], [bx, by] = pts[i];
    if ((x - ax) * (x - bx) <= 0 && ax !== bx) return Math.round(ay + ((by - ay) * (x - ax)) / (bx - ax));
  }
  throw new Error("x off line " + x);
}
function atY(pts, y) {
  for (let i = 1; i < pts.length; i++) {
    const [ax, ay] = pts[i - 1], [bx, by] = pts[i];
    if ((y - ay) * (y - by) <= 0 && ay !== by) return Math.round(ax + ((bx - ax) * (y - ay)) / (by - ay));
  }
  throw new Error("y off line " + y);
}

// stone causeways: vertical ones centred on a cell seam (the two cells under them walk), one horizontal over the fall river
const vBridge = (pts, x, half) => {
  const x0 = Math.floor(x / 16) * 16 + 4, y = atX(pts, x0 + 12);
  map.bridges.push({ x0, x1: x0 + 24, y0: y - half, y1: y + half, hor: false });
  return { x: x0 + 12, n: y - half - 20, s: y + half + 20 };
};
const bW1 = vBridge(riverSW, 820, 78), bW2 = vBridge(riverSW, 230, 66);
const bE1 = vBridge(riverSE, 2750, 86), bE2 = vBridge(riverSE, 3050, 70);
const fallX300 = atY(fallRiver, 300);
map.bridges.push({ x0: fallX300 - 84, x1: fallX300 + 84, y0: 288, y1: 312, hor: true });
const nearBridge = (x, y, pad) => map.bridges.some(b => x > b.x0 - pad && x < b.x1 + pad && y > b.y0 - pad && y < b.y1 + pad);

// organic banks: lava swells along the rivers, kept clear of the causeways
for (const [line, w] of [[riverSE, 88], [riverSW, 74], [fallRiver, 76]])
  for (let i = 1; i < line.length; i++) {
    const [ax, ay] = line[i - 1], [bx, by] = line[i], len = Math.hypot(bx - ax, by - ay);
    for (let t = 90; t < len - 40; t += 210) {
      const px = ax + ((bx - ax) * t) / len, py = ay + ((by - ay) * t) / len;
      if (nearBridge(px, py, 140) || py < 140) continue;
      const r = hash(Math.round(px), Math.round(py), S + 3);
      map.zones.push({ kind: "lava", ell: [Math.round(px + (r - 0.5) * 30), Math.round(py + (r - 0.5) * 24), Math.round(w * 0.55 + r * 34), Math.round(w * 0.42 + r * 22)] });
    }
  }
const pools = [[2560, 250, 62, 38], [3030, 270, 70, 44], [2640, 590, 52, 30], [3010, 560, 56, 34], [2380, 1720, 54, 30], [900, 1880, 44, 26], [430, 820, 50, 28]];
for (const [x, y, rx, ry] of pools) map.zones.push({ kind: "lava", ell: [x, y, rx, ry] });
// islands in the lake (the big one carries the shrine)
map.zones.push({ kind: "grass", ell: [1600, 740, 110, 62] }, { kind: "sand", ell: [1870, 810, 60, 34] });

// ---- roads (w is the half width): winding trails, not corridors ----
const portal = [380, 2060];
map.paths.push(
  { p: [portal, [540, 1880], [720, 1720], [bW1.x, bW1.s], [bW1.x, bW1.n], [960, 1150], [1110, 900], [1240, 640], [1320, 360], [fallX300 - 100, 300], [fallX300 + 100, 300], [1760, 290], [2100, 400], [2480, 440], [2800, 400]], w: 18 },
  { p: [[720, 1720], [1200, 1920], [1800, 1960], [2400, 1900], [2700, 1760], [bE1.x, bE1.s], [bE1.x, bE1.n], [2700, 1240], [2480, 900], [2480, 440]], w: 15 },
  { p: [[2700, 1760], [2950, 1880], [bE2.x, bE2.s], [bE2.x, bE2.n], [3000, 1320], [2700, 1240]], w: 14 },
  { p: [[1240, 640], [820, 520], [420, 360]], w: 14 },
  { p: [[960, 1150], [520, 1100], [260, 980]], w: 14 },
  { p: [[540, 1880], [bW2.x, bW2.s], [bW2.x, bW2.n], [260, 1300], [260, 980]], w: 13 },
  { p: [[1800, 1960], [1760, 1500], [2000, 1180]], w: 14 },
);

// ---- grounds: 14 homes, Lv 9 by the portal → Lv 11 up by the cliff and the summit (the titan is Lv 12) ----
const team = (lv, n, seed) => Array.from({ length: n }, (_, i) => {
  const r = hash(seed, i, S);
  const mob = lv <= 9 ? (r < 0.3 ? "Goblin" : r < 0.55 ? "Goblin Archer" : r < 0.8 ? "Satyr" : "Dryad")
    : lv === 10 ? (r < 0.3 ? "Satyr" : r < 0.55 ? "Gobrider" : r < 0.8 ? "Dryad Rider" : "Goblin Archer")
    : r < 0.35 ? "Elite Gobrider" : r < 0.6 ? "Gobrider" : r < 0.85 ? "Dryad Rider" : "Warlord";
  return [mob, lv < 11 && hash(i, seed, S + 5) < 0.3 ? lv + 1 : lv];
});
const homes = [
  [720, 1960, 9, 5], [1250, 2040, 9, 4], [330, 1290, 9, 5], [1650, 1660, 9, 5],
  [1150, 1280, 10, 5], [2200, 1520, 10, 5], [2620, 2020, 10, 4], [560, 860, 10, 5],
  [1950, 1250, 10, 5], [3020, 2020, 10, 4], [880, 400, 11, 5], [1880, 420, 11, 6],
  [2300, 700, 11, 5], [3000, 1300, 11, 5],
];
const list = homes.map(([x, y, lv, n], i) => [x, y, team(lv, n, i + 1)]);
const marksAt = [], groundFlats = [];
homes.forEach(([x, y], i) => {
  for (let s = 0; s < 8; s++) {
    const a = hash(x, s, S + 70) * Math.PI * 2, r = (s < 5 ? 6 : 30) + hash(s, y, S + 71) * (s < 5 ? 34 : 40);
    const p = { x: Math.round(x + Math.cos(a) * r * 1.3), y: Math.round(y + Math.sin(a) * r * 0.75) };
    groundFlats.push(s < 5 ? { ...p, flat: "Worn", s: String(s % 3) } : { ...p, s: s < 7 ? "15" : "8" });
  }
  map.keepOut.push({ x, y, r: 190 });
  // two natural outcrops at irregular angles mark each camp
  for (let s = 0, tries = 0; s < 2 && tries < 24; tries++) {
    const a = hash(i, tries, S + 80) * Math.PI * 2, r = 110 + hash(tries, i, S + 81) * 30;
    const mx = Math.round(x + Math.cos(a) * r), my = Math.round(y + Math.sin(a) * r * 0.62);
    if (map.pathDist(mx, my) < 34 || map.blockedNear(mx, my, 14)) continue;
    marksAt.push([hash(i, tries, S + 82) < 0.5 ? "Obsidian_Spike" : "Basalt_Pillar", mx, my]);
    s++;
  }
});
const boss = { mob: "Magma Titan", x: 2800, y: 380, lv: 12, gear: "volc_boss_blade" };
map.patches.push({ x: boss.x, y: boss.y + 16, rx: 120, ry: 64 });
map.keepOut.push({ x: boss.x, y: boss.y, r: 250 }, { x: portal[0], y: portal[1], r: 170 });

// ---- landmarks ----
const marks = [
  ["Ancient_Emberwood", 1960, 1580, 150], ["Old_Forge", 1440, 1770, 130], ["Fallen_Golem", 470, 640, 110],
  ["Ash_Shrine", 1600, 745, 70], ["Smoke_Vent", 2560, 760, 80],
];
for (const [, x, y, r] of marks) map.keepOut.push({ x, y, r });

// ---- secrets: same ids and loot as v1, kinds kept; the two falls nooks sit at the cliff foot ----
const secretList = [
  ["bush", 630, 1800, 500, 1760, 40], ["crack", 960, 1150, 860, 1060, 40], ["canopy", 1240, 640, 1140, 720, 38],
  ["bush", 1200, 1920, 1230, 2060, 40], ["crack", 2000, 1180, 2110, 1270, 40], ["falls", 1000, 112, 1000, 136, 26],
  ["bush", 2400, 1900, 2420, 2050, 40], ["canopy", 2700, 1240, 2820, 1150, 38], ["falls", 2200, 112, 2200, 136, 26],
  ["crack", 2480, 440, 2470, 590, 40],
];
const loot = [["pet_egg_shard", 4, 0], ["pet_egg_shard", 4, 0], ["pet_egg_shard", 5, 0], ["gem_ruby", 2, 0], ["gem_sapphire", 3, 0],
  ["gem_emerald", 2, 0], ["herb", 6, 100], ["ore", 6, 120], ["mystery_pet_egg", 1, 0], ["mystery_pet_egg", 1, 0]];
for (const [, ex, ey, nx, ny, r] of secretList) map.keepOut.push({ x: nx, y: ny, r: r + 18 }, { x: (ex + nx) / 2, y: (ey + ny) / 2, r: 22 });
const { secrets, chests } = nooks("volc_", secretList, loot);

// ---- vegetation: fireleaf groves and ember palms on the meadows, ash pines up north, charred trees by the lava ----
const GROVE = 0.53;
const lavaLines = [riverSE, riverSW, fallRiver];
const nearLava = (x, y) => lavaLines.some(l => lineDist(x, y, l) < 104) || ((x - lake[0]) / (lake[2] + 90)) ** 2 + ((y - lake[1]) / (lake[3] + 80)) ** 2 < 1;
const free = (x, y) => !map.blockedNear(x, y, 16) && map.pathDist(x, y) > 22 && !map.kept(x, y) && !nearBridge(x, y, 40);
const grove = (x, y) => {
  const edge = Math.min(x, W - x, H - y);
  return vn(x / 300, y / 300, S) * 0.62 + vn(x / 95, y / 95, S + 3) * 0.38 + (edge < 140 ? 0.28 : 0);
};
const BUSH = ["Bush_Ember", "Bush_Thorn", "Bush_Ashfern"];
const props = scatter(map, {
  step: 44, seed: S, free,
  pick: (x, y, h, k) => {
    const r = hash(x, y, S + 6);
    if (k === "ice") return h < 0.05 ? (r < 0.6 ? "Tree_Charred" : "Rock_Basalt_L") : h < 0.1 ? (r < 0.5 ? "Rock_Basalt_M" : "Bush_Thorn") : null;
    if (k === "sand") return h < 0.06 ? "Obsidian_Shard" : h < 0.09 ? "Rock_Basalt_M" : null;
    if (k !== "grass" && k !== "dark" && k !== "forest") return null;
    const g = grove(x, y);
    if (g > GROVE) {
      if (h < 0.17) return BUSH[r < 0.6 ? 0 : 2];
      if (nearLava(x, y)) return r < 0.6 ? "Tree_Charred" : "Tree_Emberpalm";
      if (y < 700) return r < 0.55 ? "Tree_Ashpine" : r < 0.85 ? "Tree_Fireleaf" : "Tree_Charred";
      return r < 0.5 ? "Tree_Fireleaf" : r < 0.72 ? "Tree_Emberpalm" : r < 0.9 ? "Tree_Ashpine" : "Tree_Charred";
    }
    if (g > GROVE - 0.07) return h < 0.5 ? BUSH[r < 0.6 ? 0 : 2] : null;
    if (h < 0.03) return r < 0.5 ? "Tree_Fireleaf" : r < 0.8 ? "Tree_Emberpalm" : "Tree_Charred";
    if (h < 0.055) return r < 0.5 ? "Rock_Basalt_L" : "Rock_Basalt_M";
    if (h < 0.08) return BUSH[r < 0.6 ? 0 : 2];
    return null;
  },
});
const flats = [...groundFlats], life = [];
// meadow flower patches with ember moths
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
    if (hash(x, y, S + 54) < 0.7) life.push({ x: bx + 4, y: by - 8, s: "Ember_Moth" });
  }
for (const f of scatter(map, {
  step: 26, seed: S + 40,
  free: (x, y) => !map.blockedNear(x, y, 8) && !map.kept(x, y, -120),
  pick: (x, y, h, k) => {
    if (h > (k === "grass" || k === "dark" ? 0.17 : 0.12)) return null;
    const f = hash(x, y, S + 41);
    if (k === "dirt") return f < 0.4 ? "4" : null;
    if (k === "ice") return f < 0.4 ? "6" : f < 0.6 ? "7" : f < 0.75 ? "8" : null;
    if (k === "sand") return f < 0.35 ? "9" : f < 0.6 ? "10" : null;
    if (nearLava(x, y) && f < 0.4) return f < 0.2 ? "5" : "11";
    return f < 0.18 ? "12" : f < 0.32 ? "3" : f < 0.44 ? "0" : f < 0.54 ? "1" : f < 0.62 ? "2" : f < 0.72 ? "13" : f < 0.82 ? "14" : f < 0.9 ? "4" : null;
  },
})) flats.push(f);
// pale ash drifts on the ash plains (baked)
for (const f of scatter(map, {
  step: 52, seed: S + 47,
  free: (x, y) => !map.blockedNear(x, y, 20) && map.pathDist(x, y) > 18 && !map.kept(x, y, -150),
  pick: (x, y, h, k) => (k === "ice" && h < 0.45 ? String(Math.floor(hash(x, y, S + 48) * 3)) : null),
})) flats.push({ ...f, flat: "Ash" });
// a little scorch on the banks, bubbles and glints on the lava, crust rafts drifting on it
for (const line of lavaLines)
  for (let i = 1; i < line.length; i++) {
    const [ax, ay] = line[i - 1], [bx, by] = line[i], len = Math.hypot(bx - ax, by - ay);
    for (let t = 0; t < len; t += 34) {
      const px = ax + ((bx - ax) * t) / len, py = ay + ((by - ay) * t) / len, nx = -(by - ay) / len, ny = (bx - ax) / len;
      for (const side of [-1, 1]) {
        const x = Math.round(px + nx * side * 66), y = Math.round(py + ny * side * 66);
        if (map.kind(x, y) !== "lava" && !map.blockedNear(x, y, 6) && hash(x, y, S + 62) < 0.22) flats.push({ x, y, flat: "Scorch", s: String(Math.floor(hash(y, x, S + 63) * 3)) });
      }
      const r = hash(Math.round(px), Math.round(py), S + 64);
      if (r < 0.45 && !nearBridge(px, py, 30) && py > 130) life.push({ x: Math.round(px + (r - 0.22) * 50), y: Math.round(py), s: r < 0.2 ? "Lava_Bubble" : "Lava_Glint" });
    }
  }
for (let i = 0; i < 26; i++) {
  const a = (i / 26) * Math.PI * 2, rr = 0.55 + hash(i, 3, S + 66) * 0.35;
  life.push({ x: Math.round(lake[0] + Math.cos(a) * lake[2] * rr), y: Math.round(lake[1] + Math.sin(a) * lake[3] * rr), s: i % 3 ? "Lava_Glint" : "Lava_Bubble" });
}
for (const [x, y, rx] of pools) life.push({ x, y, s: "Lava_Bubble" }, { x: x + Math.round(rx / 2), y: y - 6, s: "Lava_Glint" });
for (const f of scatter(map, {
  step: 30, seed: S + 90, free: () => true,
  pick: (x, y, h, k) => (k === "lava" && y > 120 && !nearBridge(x, y, 20) && h < 0.62 ? String(h < 0.12 ? 0 : h < 0.2 ? 1 : h < 0.27 ? 2 : h < 0.46 ? 3 : 4) : null),
})) flats.push({ ...f, flat: "Crust" });
// embers off the banks, salamanders on warm ground, smoke from the vent, the forge and the summit pools
for (const p of scatter(map, {
  step: 96, seed: S + 61, free: (x, y) => !nearBridge(x, y, 30) && !map.kept(x, y) && !map.blockedNear(x, y, 8),
  pick: (x, y, h, k) => (k !== "lava" && nearLava(x, y) && h < 0.5 ? "Ember_Float"
    : (k === "sand" || k === "ice") && h < 0.2 && map.pathDist(x, y) > 20 ? "Salamander" : null),
})) life.push(p);
life.push({ x: 2560, y: 740, s: "Smoke_Puff" }, { x: 2575, y: 730, s: "Ember_Float" }, { x: 1484, y: 1700, s: "Smoke_Puff" });
for (const [x, y] of pools.slice(0, 4)) life.push({ x: x + 10, y: y - 20, s: "Smoke_Puff" });
life.push({ x: FALL_X - 20, y: 150, s: "Ember_Float" }, { x: FALL_X + 24, y: 170, s: "Ember_Float" });
// the shrine island: two ember palms, a bush and a ring of fire flowers
marksAt.push(["Tree_Emberpalm", 1520, 778], ["Tree_Emberpalm", 1684, 782], ["Bush_Ember", 1536, 722], ["Bush_Ashfern", 1668, 728]);
for (let i = 0; i < 16; i++) { const a = (i / 16) * Math.PI * 2; flats.push({ x: Math.round(1600 + Math.cos(a) * 78), y: Math.round(752 + Math.sin(a) * 38), s: String(i % 3) }); }
life.push({ x: 1600, y: 700, s: "Ember_Moth" });
marksAt.push(["Smoke_Vent", 2620, 300], ["Smoke_Vent", 3060, 420]);
life.push({ x: 2620, y: 286, s: "Smoke_Puff" }, { x: 3060, y: 406, s: "Smoke_Puff" });
// The summit: irregular obsidian outcrops and basalt blocks, scorch and embers round the titan's ground.
for (let i = 0; i < 90; i++) {
  const a = hash(i, 1, S + 97) * Math.PI * 2, r = 130 + hash(i, 2, S + 97) * 150;
  const x = Math.round(boss.x + Math.cos(a) * r * 1.4), y = Math.round(boss.y + Math.sin(a) * r * 0.75);
  if (y < 140 || map.blockedNear(x, y, 14) || map.pathDist(x, y) < 28) continue;
  const q = hash(i, 3, S + 97);
  if (q < 0.45) marksAt.push([q < 0.15 ? "Obsidian_Spike" : q < 0.3 ? "Rock_Basalt_L" : "Obsidian_Shard", x, y]);
  else if (q < 0.7) flats.push({ x, y, flat: "Scorch", s: String(i % 3) });
  else if (q < 0.85) life.push({ x, y, s: "Ember_Float" });
  else flats.push({ x, y, s: q < 0.93 ? "9" : "5" });
}

// ---- assemble ----
const L = {
  map: "Volcanic Field",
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
write("Volcanic", "volcanic.mjs", L);
const trees = props.filter(p => p.s.startsWith("Tree")).length;
const objects = trees * 3 + (L.items.length - trees) + L.mobs.length + 20 + 40 + map.bridges.length * 8;
console.log(`Volcanic: trees=${trees} bushes=${props.length - trees} life=${life.length} flats=${L.flats.length} mobs=${L.mobs.length} objects~${objects}`);
if (objects > 3300) throw new Error("object budget " + objects);
