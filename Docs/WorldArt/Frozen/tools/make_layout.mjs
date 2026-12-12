// Builds Assets/Resources/World/OutdoorMaps/Frozen_Layout.txt (same schema as Camp_Layout.txt).
// node Docs/WorldArt/Frozen/tools/make_layout.mjs
// Pixels at PPU 16, origin top-left, y down. Deterministic: rerunning gives the same file.
import fs from "node:fs";

const W = 1600, H = 1120;
const OUT = new URL("../../../../Assets/Resources/World/OutdoorMaps/Frozen_Layout.txt", import.meta.url);
// Task 4 builds the walkable map; Task 5 switches the secrets and chests on.
const WITH_SECRETS = true;

function hash(x, y, s) {
  let h = (Math.imul(x | 0, 374761393) + Math.imul(y | 0, 668265263) + Math.imul(s | 0, 2147483647)) >>> 0;
  h = Math.imul(h ^ (h >>> 13), 1274126177) >>> 0;
  return ((h ^ (h >>> 16)) & 0xffffff) / 0x1000000;
}

// --- walkable network: a winding pass north, a west branch, an east branch under the frozen lake, a north-east climb ---
const portal = [760, 1088];
const paths = [
  { p: [[760, 1100], [740, 960], [700, 840], [640, 720], [620, 600], [660, 480], [720, 360], [760, 260]], w: 40 }, // main pass
  { p: [[620, 600], [500, 560], [380, 500], [290, 420], [250, 360]], w: 34 },                                      // west branch
  { p: [[640, 720], [800, 700], [960, 740], [1120, 770], [1280, 720]], w: 34 },                                     // east branch
  { p: [[1280, 720], [1330, 600], [1360, 470], [1380, 340]], w: 30 },                                               // north-east climb
];
const clears = [{ x: 740, y: 960, rx: 120, ry: 70, isl: 1 }];
const patches = [
  { x: 640, y: 720, rx: 84, ry: 52 },   // G2 frozen crossing
  { x: 250, y: 360, rx: 80, ry: 50 },   // G3 west hollow
  { x: 740, y: 300, rx: 96, ry: 56 },   // G4 north pass
  { x: 1120, y: 770, rx: 84, ry: 52 },  // G5 lakeside camp
  { x: 1380, y: 330, rx: 80, ry: 50 },  // G6 north-east ridge
];
const stream = [[1000, 96], [1010, 200], [990, 320], [1000, 420]];
const ponds = [{ x: 1000, y: 500, rx: 150, ry: 80 }];
const waterfallX = 1000;
const bridges = [];

// --- secrets: each opens a short hidden corridor from the trail into a tree-free nook ---
// [id, kind, entrance x, y, nook x, y, nook radius]. Falls sit on the open strip along the cliff foot.
const secretDefs = [
  ["frost_s01", "bush", 700, 1010, 628, 1004, 34],
  ["frost_s02", "crack", 668, 780, 580, 800, 36],
  ["frost_s03", "canopy", 690, 450, 780, 470, 34],
  ["frost_s04", "bush", 330, 470, 300, 540, 32],
  ["frost_s05", "crack", 180, 300, 96, 250, 36],
  ["frost_s06", "falls", 560, 100, 560, 120, 26],
  ["frost_s07", "bush", 960, 750, 980, 830, 34],
  ["frost_s08", "canopy", 1330, 600, 1240, 560, 34],
  ["frost_s09", "falls", 1250, 100, 1250, 120, 26],
  ["frost_s10", "crack", 1430, 270, 1500, 170, 72],
];
const nooks = secretDefs.map(([id, kind, ex, ey, nx, ny, r]) => ({ id, kind, ex, ey, nx, ny, r }));
const secrets = nooks.map((n, i) => ({ id: n.id, kind: n.kind, x: n.ex, y: n.ey, w: 36, h: 28, chest: "frost_c" + String(i + 1).padStart(2, "0") }));
// Rewards (spec 6.4): one step richer than Tropical; the deepest nook (s10) keeps an egg.
const loot = [
  ["pet_egg_shard", 3, 0], ["pet_egg_shard", 3, 0], ["pet_egg_shard", 4, 0],
  ["gem_ruby", 2, 0], ["gem_sapphire", 2, 0], ["gem_emerald", 1, 0],
  ["herb", 5, 70], ["ore", 5, 80], ["mystery_pet_egg", 1, 0], ["mystery_pet_egg", 1, 0],
];
const chests = nooks.map((n, i) => ({ id: "frost_c" + String(i + 1).padStart(2, "0"), item: loot[i][0], amount: loot[i][1], coins: loot[i][2],
  x: n.kind === "falls" ? n.nx : n.nx + (n.nx > n.ex ? 8 : -8), y: n.kind === "falls" ? n.ny + 4 : n.ny + 6 }));
const inNook = (x, y, pad) => nooks.some(n =>
  Math.hypot(x - n.nx, y - n.ny) < n.r + pad || segDist(x, y, n.ex, n.ey, n.nx, n.ny) < 16 + pad);

// --- mobs: six grounds along the pass and branches, Lv.6-9 (spec 2) ---
const mobs = [];
function ground(cx, cy, list) {
  list.forEach(([mob, lv], i) => {
    const a = (i / list.length) * Math.PI * 2 + 0.4;
    const x = Math.round(cx + Math.cos(a) * 46), y = Math.round(cy + Math.sin(a) * 26);
    mobs.push({ mob, sheet: mob.replace(/ /g, "") + "_Sheet", x, y, lv, boss: false, home: [cx, cy], radius: 130, patrol: null });
  });
}
ground(740, 960, [["Goblin", 6], ["Goblin", 6], ["Goblin Archer", 6]]);
ground(640, 720, [["Satyr", 7], ["Satyr", 7], ["Goblin Archer", 7]]);
ground(250, 360, [["Gobrider", 7], ["Goblin", 7], ["Goblin Archer", 7]]);
ground(740, 300, [["Satyr", 8], ["Gobrider", 8], ["Satyr", 8]]);
ground(1120, 770, [["Elite Gobrider", 8], ["Goblin Archer", 8], ["Satyr", 8]]);
ground(1380, 330, [["Warlord", 9], ["Elite Gobrider", 9], ["Satyr", 9]]);

// --- props: snowy pine forest everywhere the trail, clearings and ice are not ---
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
const items = [{ sprite: "Portal_Frame", x: portal[0], y: portal[1], layer: "prop" }, { sprite: "Signpost", x: 806, y: 1010, layer: "prop" }];
const blocked = (x, y, pad) =>
  y < 112 || inNook(x, y, pad * 0.5) || x < 14 || x > W - 14 || y > H - 10 ||
  pathDist(x, y) < pad || [...clears, ...patches, ...ponds].some(e => inEll(x, y, e, pad)) ||
  Math.hypot(x - portal[0], y - portal[1]) < 90;
for (let y = 120; y < H; y += 34)
  for (let x = 10; x < W; x += 38) {
    const jx = x + Math.round((hash(x, y, 11) - 0.5) * 22), jy = y + Math.round((hash(x, y, 12) - 0.5) * 18);
    const near = pathDist(jx, jy);
    if (blocked(jx, jy, 26)) {
      // snow drifts and shrubs line the trail edges
      if (!blocked(jx, jy, 12) && near > 0 && hash(x, y, 13) < 0.45) items.push({ sprite: ["Bush_Leaf", "Bush_Teal", "Bush_Dark"][Math.floor(hash(x, y, 14) * 3)], x: jx, y: jy, layer: "prop" });
      continue;
    }
    const r = hash(x, y, 15);
    const edge = Math.min(jx, W - jx, H - jy);
    const deep = edge < 140 ? 0.65 : 0.3; // darker spruce toward the rim
    let sprite;
    if (r < deep) sprite = hash(x, y, 16) < 0.5 ? "Tree_TealDark" : "Tree_LeafDark";
    else sprite = ["Tree_Leaf", "Tree_Teal", "Tree_TealCool"][Math.floor(hash(x, y, 17) * 3)];
    if (hash(x, y, 18) < 0.12) sprite = ["Bush_Leaf", "Bush_Teal", "Bush_Dark"][Math.floor(hash(x, y, 19) * 3)];
    items.push({ sprite, x: jx, y: jy, layer: "prop" });
  }
// a few boulders and logs on the clearings' rims
[[650, 900, "Boulder_M"], [860, 1000, "Log_Fallen"], [180, 400, "Boulder_L"], [330, 330, "Boulder_S"], [1200, 760, "Log_Seat"], [1440, 360, "Boulder_M"], [820, 290, "Stump"]]
  .forEach(([x, y, sprite]) => items.push({ sprite, x, y, layer: "prop" }));

const layout = {
  map: "Frozen Field",
  units: "pixels at PPU 16; origin top-left, y grows downward (Unity: worldY = -y/16)",
  size: [W, H],
  terrain: { clears, patches, paths, stream, ponds, waterfallX, cliffRimY: "24-38(noise)", cliffBaseY: "70-93(noise)", bridges },
  portal,
  rest: [806, 1040],
  fires: [],
  items,
  mobs,
  secrets: WITH_SECRETS ? secrets : [],
  chests: WITH_SECRETS ? chests : [],
  // Mini boss guards the deepest nook, behind the cracked ice wall s10 and in front of the egg chest c10.
  boss: { mob: "Frost Colossus", x: 1476, y: 214, lv: 9, gear: "frost_boss_mail" },
  notes: "Generated by Docs/WorldArt/Frozen/tools/make_layout.mjs",
};
fs.writeFileSync(OUT, JSON.stringify(layout, null, 1));
console.log(`items=${items.length} mobs=${mobs.length} secrets=${layout.secrets.length}`);
