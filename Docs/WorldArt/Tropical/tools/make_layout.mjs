// Builds Assets/Resources/World/OutdoorMaps/Tropical_Layout.txt (same schema as Camp_Layout.txt).
// node Docs/WorldArt/Tropical/tools/make_layout.mjs
// Pixels at PPU 16, origin top-left, y down. Deterministic: rerunning gives the same file.
import fs from "node:fs";

const W = 1600, H = 1120;
const OUT = new URL("../../../../Assets/Resources/World/OutdoorMaps/Tropical_Layout.txt", import.meta.url);

function hash(x, y, s) {
  let h = (Math.imul(x | 0, 374761393) + Math.imul(y | 0, 668265263) + Math.imul(s | 0, 2147483647)) >>> 0;
  h = Math.imul(h ^ (h >>> 13), 1274126177) >>> 0;
  return ((h ^ (h >>> 16)) & 0xffffff) / 0x1000000;
}

// --- walkable network ---
const portal = [800, 1088];
const paths = [
  { p: [[800, 1100], [800, 960], [792, 820], [790, 700], [806, 560], [816, 440], [820, 330]], w: 40 },        // main trail north
  { p: [[790, 700], [690, 668], [590, 640], [520, 560], [470, 470], [424, 440], [376, 400], [320, 320]], w: 34 }, // west branch over the bridge
  { p: [[806, 560], [920, 600], [1040, 640], [1180, 700]], w: 34 },                                              // east branch
  { p: [[1180, 700], [1250, 600], [1300, 470], [1340, 320]], w: 30 },                                            // north-east climb
];
// mob grounds and open spots (sand clearings)
const clears = [{ x: 800, y: 820, rx: 120, ry: 70, isl: 1 }];
const patches = [
  { x: 590, y: 650, rx: 80, ry: 50 },   // G2 lagoon beach
  { x: 310, y: 300, rx: 90, ry: 56 },   // G3 ruins
  { x: 820, y: 350, rx: 96, ry: 56 },   // G4 north glade
  { x: 1190, y: 705, rx: 84, ry: 52 },  // G5 east camp
  { x: 1345, y: 300, rx: 80, ry: 50 },  // G6 north-east ledge
];
const stream = [[420, 96], [432, 200], [414, 320], [424, 440], [410, 520], [420, 560]];
const ponds = [{ x: 420, y: 610, rx: 116, ry: 66 }];
const waterfallX = 420;
const bridges = [{ x0: 400, x1: 448, y0: 431, y1: 449, hor: true }];

// --- secrets: each opens a short hidden corridor from the trail into a tree-free nook ---
// [id, kind, entrance x, y, nook x, y, nook radius]. Falls sit on the open strip along the cliff foot.
const secretDefs = [
  ["trop_s01", "bush", 762, 980, 694, 972, 34],
  ["trop_s02", "crack", 842, 760, 916, 742, 36],
  ["trop_s03", "canopy", 724, 352, 650, 352, 34],
  ["trop_s04", "bush", 560, 506, 628, 478, 32],
  ["trop_s05", "crack", 214, 312, 146, 318, 36],
  ["trop_s06", "falls", 700, 100, 700, 120, 26],
  ["trop_s07", "bush", 984, 656, 1000, 726, 34],
  ["trop_s08", "canopy", 1300, 548, 1384, 540, 34],
  ["trop_s09", "falls", 1150, 100, 1150, 120, 26],
  ["trop_s10", "crack", 1440, 292, 1506, 218, 72],
];
const nooks = secretDefs.map(([id, kind, ex, ey, nx, ny, r]) => ({ id, kind, ex, ey, nx, ny, r }));
const secrets = nooks.map((n, i) => ({ id: n.id, kind: n.kind, x: n.ex, y: n.ey, w: 36, h: 28, chest: "trop_c" + String(i + 1).padStart(2, "0") }));
// Rewards (spec 6.3): shards, three gems, coins with a material, and the egg at the deepest nook (s10).
const loot = [
  ["pet_egg_shard", 2, 0], ["pet_egg_shard", 2, 0], ["pet_egg_shard", 3, 0], ["pet_egg_shard", 3, 0],
  ["gem_ruby", 1, 0], ["gem_sapphire", 1, 0], ["gem_emerald", 1, 0],
  ["herb", 5, 30], ["ore", 5, 30], ["mystery_pet_egg", 1, 0],
];
const chests = nooks.map((n, i) => ({ id: "trop_c" + String(i + 1).padStart(2, "0"), item: loot[i][0], amount: loot[i][1], coins: loot[i][2],
  x: n.kind === "falls" ? n.nx : n.nx + (n.nx > n.ex ? 8 : -8), y: n.kind === "falls" ? n.ny + 4 : n.ny + 6 }));
const inNook = (x, y, pad) => nooks.some(n =>
  Math.hypot(x - n.nx, y - n.ny) < n.r + pad || segDist(x, y, n.ex, n.ey, n.nx, n.ny) < 16 + pad);

// --- mobs: about six grounds spread along the trail and branches ---
const mobs = [];
function ground(cx, cy, list) {
  list.forEach(([mob, lv], i) => {
    const a = (i / list.length) * Math.PI * 2 + 0.4;
    const x = Math.round(cx + Math.cos(a) * 46), y = Math.round(cy + Math.sin(a) * 26);
    mobs.push({ mob, sheet: mob.replace(/ /g, "") + "_Sheet", x, y, lv, boss: false, home: [cx, cy], radius: 130, patrol: null });
  });
}
ground(800, 820, [["Dryad", 4], ["Dryad", 4], ["Satyr", 4]]);
ground(590, 650, [["Satyr", 4], ["Satyr", 4], ["Dryad", 4]]);
ground(310, 300, [["Dryad", 5], ["Dryad", 5], ["Dryad Rider", 5]]);
ground(820, 350, [["Dryad", 5], ["Satyr", 5], ["Dryad", 5]]);
ground(1190, 705, [["Satyr", 5], ["Satyr", 5], ["Dryad Rider", 5]]);
ground(1345, 300, [["Dryad Rider", 6], ["Dryad Rider", 6], ["Satyr", 6]]);

// --- props: dense palm/jungle forest everywhere the trail, clearings and water are not ---
function segDist(px, py, ax, ay, bx, by) {
  const dx = bx - ax, dy = by - ay, l = dx * dx + dy * dy;
  const t = l ? Math.max(0, Math.min(1, ((px - ax) * dx + (py - ay) * dy) / l)) : 0;
  return Math.hypot(px - ax - t * dx, py - ay - t * dy);
}
function pathDist(x, y) {
  let d = 1e9;
  for (const p of paths) for (let i = 1; i < p.p.length; i++) d = Math.min(d, segDist(x, y, ...p.p[i - 1], ...p.p[i]) - p.w / 2);
  for (let i = 1; i < stream.length; i++) d = Math.min(d, segDist(x, y, ...stream[i - 1], ...stream[i]) - 18);
  return d;
}
const inEll = (x, y, e, pad) => ((x - e.x) / (e.rx + pad)) ** 2 + ((y - e.y) / (e.ry + pad)) ** 2 < 1;
const items = [{ sprite: "Portal_Frame", x: portal[0], y: portal[1], layer: "prop" }, { sprite: "Signpost", x: 846, y: 1010, layer: "prop" }];
const blocked = (x, y, pad) =>
  y < 112 || inNook(x, y, pad * 0.5) || x < 14 || x > W - 14 || y > H - 10 ||
  pathDist(x, y) < pad || [...clears, ...patches, ...ponds].some(e => inEll(x, y, e, pad)) ||
  Math.hypot(x - portal[0], y - portal[1]) < 90;
for (let y = 120; y < H; y += 34)
  for (let x = 10; x < W; x += 38) {
    const jx = x + Math.round((hash(x, y, 1) - 0.5) * 22), jy = y + Math.round((hash(x, y, 2) - 0.5) * 18);
    const near = pathDist(jx, jy);
    if (blocked(jx, jy, 26)) {
      // bushes line the trail edges
      if (!blocked(jx, jy, 12) && near > 0 && hash(x, y, 3) < 0.5) items.push({ sprite: ["Bush_Leaf", "Bush_Teal", "Bush_Dark"][Math.floor(hash(x, y, 4) * 3)], x: jx, y: jy, layer: "prop" });
      continue;
    }
    const r = hash(x, y, 5);
    const edge = Math.min(jx, W - jx, H - jy);
    const jungle = edge < 140 ? 0.65 : 0.3; // darker broadleaf jungle toward the rim
    let sprite;
    if (r < jungle) sprite = hash(x, y, 6) < 0.5 ? "Tree_TealDark" : "Tree_LeafDark";
    else sprite = ["Tree_Leaf", "Tree_Teal", "Tree_TealCool"][Math.floor(hash(x, y, 7) * 3)];
    if (hash(x, y, 8) < 0.12) sprite = ["Bush_Leaf", "Bush_Teal", "Bush_Dark"][Math.floor(hash(x, y, 9) * 3)];
    items.push({ sprite, x: jx, y: jy, layer: "prop" });
  }
// a few boulders and logs in the clearings' rims
[[700, 780, "Boulder_M"], [905, 860, "Log_Fallen"], [250, 270, "Boulder_L"], [372, 330, "Boulder_S"], [1260, 690, "Log_Seat"], [1400, 330, "Boulder_M"], [880, 330, "Stump"]]
  .forEach(([x, y, sprite]) => items.push({ sprite, x, y, layer: "prop" }));

const layout = {
  map: "Tropical Field",
  units: "pixels at PPU 16; origin top-left, y grows downward (Unity: worldY = -y/16)",
  size: [W, H],
  terrain: { clears, patches, paths, stream, ponds, waterfallX, cliffRimY: "24-38(noise)", cliffBaseY: "70-93(noise)", bridges },
  portal,
  rest: [846, 1040],
  fires: [],
  items,
  mobs,
  secrets,
  chests,
  // Mini boss guards the deepest nook, behind the cracked rock s10 and in front of the egg chest c10.
  boss: { mob: "Vine Warden", x: 1484, y: 248, lv: 6, gear: "trop_warden_charm" },
  notes: "Generated by Docs/WorldArt/Tropical/tools/make_layout.mjs",
};
fs.writeFileSync(OUT, JSON.stringify(layout, null, 1));
console.log(`items=${items.length} mobs=${mobs.length}`);
