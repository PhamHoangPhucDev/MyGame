// Builds Volcanic_Layout.txt, Aquatic_Layout.txt and Sky_Layout.txt (same schema as Camp_Layout.txt).
// node Docs/WorldArt/Regions/tools/make_layouts.mjs
// Pixels at PPU 16, origin top-left, y down. Deterministic: rerunning gives the same files.
import fs from "node:fs";

const W = 1600, H = 1120;

function hash(x, y, s) {
  let h = (Math.imul(x | 0, 374761393) + Math.imul(y | 0, 668265263) + Math.imul(s | 0, 2147483647)) >>> 0;
  h = Math.imul(h ^ (h >>> 13), 1274126177) >>> 0;
  return ((h ^ (h >>> 16)) & 0xffffff) / 0x1000000;
}
function segDist(px, py, ax, ay, bx, by) {
  const dx = bx - ax, dy = by - ay, l = dx * dx + dy * dy;
  const t = l ? Math.max(0, Math.min(1, ((px - ax) * dx + (py - ay) * dy) / l)) : 0;
  return Math.hypot(px - ax - t * dx, py - ay - t * dy);
}
const inEll = (x, y, e, pad) => ((x - e.x) / (e.rx + pad)) ** 2 + ((y - e.y) / (e.ry + pad)) ** 2 < 1;

const REGIONS = [
  {
    id: "Volcanic", name: "Volcanic Field", prefix: "volc_", seed: 21, portal: [800, 1088], sign: [846, 1010], rest: [846, 1040],
    paths: [
      { p: [[800, 1100], [820, 960], [900, 840], [960, 720], [940, 600], [880, 480], [860, 360], [880, 260]], w: 40 },
      { p: [[940, 600], [800, 580], [660, 540], [520, 470], [380, 400], [300, 320]], w: 34 },
      { p: [[900, 840], [1060, 860], [1200, 820], [1330, 760]], w: 34 },
      { p: [[1330, 760], [1380, 640], [1410, 500], [1410, 390]], w: 30 },
    ],
    clears: [{ x: 820, y: 960, rx: 120, ry: 70, isl: 1 }],
    patches: [{ x: 940, y: 600, rx: 84, ry: 52 }, { x: 300, y: 320, rx: 80, ry: 50 }, { x: 870, y: 300, rx: 96, ry: 56 }, { x: 1330, y: 760, rx: 84, ry: 52 }, { x: 1400, y: 390, rx: 80, ry: 50 }],
    stream: [[1180, 96], [1170, 220], [1190, 340], [1180, 440]],
    ponds: [{ x: 1180, y: 530, rx: 130, ry: 70 }],
    waterfallX: 1180,
    secrets: [
      ["bush", 780, 1010, 700, 1000, 34], ["crack", 930, 780, 1010, 780, 36], ["canopy", 900, 420, 990, 430, 34],
      ["bush", 600, 510, 620, 440, 32], ["crack", 240, 300, 150, 250, 36], ["falls", 560, 100, 560, 120, 26],
      ["bush", 1130, 850, 1150, 930, 34], ["canopy", 1400, 560, 1490, 580, 34], ["falls", 1340, 100, 1340, 120, 26],
      ["crack", 1460, 330, 1500, 190, 72],
    ],
    loot: [["pet_egg_shard", 4, 0], ["pet_egg_shard", 4, 0], ["pet_egg_shard", 5, 0], ["gem_ruby", 2, 0], ["gem_sapphire", 3, 0], ["gem_emerald", 2, 0],
      ["herb", 6, 100], ["ore", 6, 120], ["mystery_pet_egg", 1, 0], ["mystery_pet_egg", 1, 0]],
    grounds: [
      [820, 960, [["Goblin", 9], ["Goblin", 9], ["Goblin Archer", 9]]],
      [940, 600, [["Satyr", 10], ["Gobrider", 10], ["Satyr", 10]]],
      [300, 320, [["Dryad", 10], ["Dryad Rider", 10], ["Dryad", 10]]],
      [870, 300, [["Elite Gobrider", 11], ["Goblin Archer", 11], ["Satyr", 11]]],
      [1330, 760, [["Warlord", 11], ["Gobrider", 11], ["Goblin", 11]]],
      [1400, 390, [["Warlord", 12], ["Elite Gobrider", 12], ["Satyr", 12]]],
    ],
    rocks: [[720, 900, "Boulder_M"], [900, 1010, "Log_Fallen"], [220, 360, "Boulder_L"], [360, 280, "Boulder_S"], [1260, 790, "Boulder_M"], [940, 270, "Stump"]],
    boss: { mob: "Magma Titan", x: 1486, y: 252, lv: 12, gear: "volc_boss_blade" },
  },
  {
    id: "Aquatic", name: "Aquatic Field", prefix: "aqua_", seed: 37, portal: [760, 1088], sign: [806, 1010], rest: [806, 1040],
    paths: [
      { p: [[760, 1100], [760, 980], [700, 860], [560, 780], [440, 680], [390, 560], [400, 440], [460, 330]], w: 40 },
      { p: [[700, 860], [860, 860], [1020, 900], [1180, 880], [1300, 800]], w: 34 },
      { p: [[1300, 800], [1320, 660], [1300, 520], [1340, 380]], w: 30 },
      { p: [[460, 330], [640, 300], [800, 280]], w: 32 },
    ],
    clears: [{ x: 760, y: 980, rx: 120, ry: 70, isl: 1 }],
    patches: [{ x: 560, y: 780, rx: 80, ry: 50 }, { x: 390, y: 520, rx: 78, ry: 50 }, { x: 790, y: 290, rx: 96, ry: 54 }, { x: 1180, y: 880, rx: 84, ry: 50 }, { x: 1340, y: 380, rx: 80, ry: 50 }],
    stream: [[1060, 96], [1050, 220], [1040, 360], [1000, 450]],
    ponds: [{ x: 900, y: 570, rx: 210, ry: 115 }],
    waterfallX: 1060,
    secrets: [
      ["bush", 720, 1000, 640, 1010, 34], ["crack", 630, 820, 590, 900, 36], ["canopy", 420, 620, 320, 640, 34],
      ["bush", 400, 440, 300, 420, 32], ["crack", 620, 300, 600, 200, 36], ["falls", 300, 100, 300, 120, 26],
      ["bush", 1020, 900, 1040, 980, 34], ["canopy", 1310, 600, 1410, 610, 34], ["falls", 1460, 100, 1460, 120, 26],
      ["crack", 1370, 330, 1480, 240, 72],
    ],
    loot: [["pet_egg_shard", 5, 0], ["pet_egg_shard", 5, 0], ["pet_egg_shard", 6, 0], ["gem_ruby", 3, 0], ["gem_sapphire", 3, 0], ["gem_emerald", 2, 0],
      ["herb", 8, 140], ["ore", 8, 160], ["mystery_pet_egg", 1, 0], ["mystery_pet_egg", 1, 0]],
    grounds: [
      [760, 980, [["Satyr", 12], ["Satyr", 12], ["Dryad", 12]]],
      [560, 780, [["Goblin", 13], ["Goblin Archer", 13], ["Goblin", 13]]],
      [390, 520, [["Dryad", 13], ["Dryad Rider", 13], ["Satyr", 13]]],
      [790, 290, [["Gobrider", 14], ["Elite Gobrider", 14], ["Goblin Archer", 14]]],
      [1180, 880, [["Warlord", 14], ["Satyr", 14], ["Dryad Rider", 14]]],
      [1340, 380, [["Warlord", 15], ["Elite Gobrider", 15], ["Dryad Rider", 15]]],
    ],
    rocks: [[660, 940, "Boulder_M"], [860, 1020, "Log_Fallen"], [320, 500, "Boulder_L"], [480, 300, "Boulder_S"], [1240, 860, "Log_Seat"], [860, 270, "Stump"]],
    boss: { mob: "Coral Titan", x: 1428, y: 284, lv: 15, gear: "aqua_boss_pearl" },
  },
  {
    id: "Sky", name: "Sky Field", prefix: "sky_", seed: 53, portal: [800, 1088], sign: [846, 1010], rest: [846, 1040],
    paths: [
      { p: [[800, 1100], [800, 960], [860, 840], [980, 760], [1080, 640], [1060, 500], [980, 380], [900, 290]], w: 40 },
      { p: [[860, 840], [700, 800], [540, 720], [420, 600], [380, 470], [400, 360]], w: 34 },
      { p: [[1080, 640], [1240, 620], [1340, 560], [1410, 440], [1440, 340]], w: 32 },
    ],
    clears: [{ x: 800, y: 960, rx: 120, ry: 70, isl: 1 }],
    patches: [{ x: 700, y: 800, rx: 80, ry: 50 }, { x: 380, y: 470, rx: 78, ry: 50 }, { x: 900, y: 290, rx: 96, ry: 54 }, { x: 1240, y: 620, rx: 84, ry: 50 }, { x: 1420, y: 430, rx: 80, ry: 48 }],
    stream: [[640, 96], [630, 220], [610, 330], [600, 390]],
    ponds: [{ x: 600, y: 450, rx: 110, ry: 64 }, { x: 1250, y: 890, rx: 130, ry: 70 }],
    waterfallX: 640,
    secrets: [
      ["bush", 840, 1010, 920, 1010, 34], ["crack", 620, 760, 600, 850, 36], ["canopy", 1070, 560, 1150, 480, 34],
      ["bush", 400, 560, 290, 560, 32], ["crack", 390, 370, 300, 290, 36], ["falls", 400, 100, 400, 120, 26],
      ["bush", 920, 800, 940, 880, 34], ["canopy", 1000, 360, 1090, 330, 34], ["falls", 1200, 100, 1200, 120, 26],
      ["crack", 1460, 320, 1500, 190, 72],
    ],
    loot: [["pet_egg_shard", 6, 0], ["pet_egg_shard", 6, 0], ["pet_egg_shard", 7, 0], ["gem_ruby", 3, 0], ["gem_sapphire", 3, 0], ["gem_emerald", 3, 0],
      ["herb", 10, 180], ["ore", 10, 200], ["mystery_pet_egg", 1, 0], ["mystery_pet_egg", 1, 0]],
    grounds: [
      [800, 960, [["Goblin", 15], ["Goblin Archer", 15], ["Goblin Archer", 15]]],
      [700, 800, [["Satyr", 16], ["Dryad", 16], ["Satyr", 16]]],
      [380, 470, [["Dryad Rider", 16], ["Dryad", 16], ["Gobrider", 16]]],
      [900, 290, [["Elite Gobrider", 17], ["Satyr", 17], ["Goblin Archer", 17]]],
      [1240, 620, [["Warlord", 17], ["Gobrider", 17], ["Dryad Rider", 17]]],
      [1420, 430, [["Warlord", 18], ["Elite Gobrider", 18], ["Warlord", 18]]],
    ],
    rocks: [[720, 920, "Boulder_M"], [900, 1030, "Log_Fallen"], [300, 470, "Boulder_L"], [460, 380, "Boulder_S"], [1300, 640, "Log_Seat"], [960, 270, "Stump"]],
    boss: { mob: "Storm Titan", x: 1486, y: 252, lv: 18, gear: "sky_boss_plate" },
  },
];

function build(R) {
  const S = R.seed;
  const nooks = R.secrets.map(([kind, ex, ey, nx, ny, r], i) => ({ id: R.prefix + "s" + String(i + 1).padStart(2, "0"), kind, ex, ey, nx, ny, r }));
  const secrets = nooks.map((n, i) => ({ id: n.id, kind: n.kind, x: n.ex, y: n.ey, w: 36, h: 28, chest: R.prefix + "c" + String(i + 1).padStart(2, "0") }));
  const chests = nooks.map((n, i) => ({ id: R.prefix + "c" + String(i + 1).padStart(2, "0"), item: R.loot[i][0], amount: R.loot[i][1], coins: R.loot[i][2],
    x: n.kind === "falls" ? n.nx : n.nx + (n.nx > n.ex ? 8 : -8), y: n.kind === "falls" ? n.ny + 4 : n.ny + 6 }));
  const inNook = (x, y, pad) => nooks.some(n => Math.hypot(x - n.nx, y - n.ny) < n.r + pad || segDist(x, y, n.ex, n.ey, n.nx, n.ny) < 16 + pad);

  // sanity: no nook or chest in water, every entrance on or next to a path
  const pathDist = (x, y) => {
    let d = 1e9;
    for (const p of R.paths) for (let i = 1; i < p.p.length; i++) d = Math.min(d, segDist(x, y, ...p.p[i - 1], ...p.p[i]) - p.w / 2);
    return d;
  };
  const streamDist = (x, y) => { let d = 1e9; for (let i = 1; i < R.stream.length; i++) d = Math.min(d, segDist(x, y, ...R.stream[i - 1], ...R.stream[i]) - 18); return d; };
  for (const n of nooks) {
    if (R.ponds.some(e => inEll(n.nx, n.ny, e, n.r)) || streamDist(n.nx, n.ny) < n.r) throw new Error(R.id + " nook in water " + n.id);
    if (n.kind !== "falls" && pathDist(n.ex, n.ey) > 30 && ![...R.clears, ...R.patches].some(e => inEll(n.ex, n.ey, e, 30))) throw new Error(R.id + " entrance off path " + n.id + " d=" + pathDist(n.ex, n.ey).toFixed(0));
  }

  const mobs = [];
  for (const [cx, cy, list] of R.grounds)
    list.forEach(([mob, lv], i) => {
      const a = (i / list.length) * Math.PI * 2 + 0.4;
      const x = Math.round(cx + Math.cos(a) * 46), y = Math.round(cy + Math.sin(a) * 26);
      mobs.push({ mob, sheet: mob.replace(/ /g, "") + "_Sheet", x, y, lv, boss: false, home: [cx, cy], radius: 130, patrol: null });
    });

  const nearAll = (x, y) => Math.min(pathDist(x, y), streamDist(x, y));
  const items = [{ sprite: "Portal_Frame", x: R.portal[0], y: R.portal[1], layer: "prop" }, { sprite: "Signpost", x: R.sign[0], y: R.sign[1], layer: "prop" }];
  const blocked = (x, y, pad) =>
    y < 112 || inNook(x, y, pad * 0.5) || x < 14 || x > W - 14 || y > H - 10 ||
    nearAll(x, y) < pad || [...R.clears, ...R.patches, ...R.ponds].some(e => inEll(x, y, e, pad)) ||
    Math.hypot(x - R.portal[0], y - R.portal[1]) < 90;
  for (let y = 120; y < H; y += 34)
    for (let x = 10; x < W; x += 38) {
      const jx = x + Math.round((hash(x, y, S + 1) - 0.5) * 22), jy = y + Math.round((hash(x, y, S + 2) - 0.5) * 18);
      const near = nearAll(jx, jy);
      if (blocked(jx, jy, 26)) {
        if (!blocked(jx, jy, 12) && near > 0 && hash(x, y, S + 3) < 0.45) items.push({ sprite: ["Bush_Leaf", "Bush_Teal", "Bush_Dark"][Math.floor(hash(x, y, S + 4) * 3)], x: jx, y: jy, layer: "prop" });
        continue;
      }
      const edge = Math.min(jx, W - jx, H - jy);
      const deep = edge < 140 ? 0.65 : 0.3;
      let sprite = hash(x, y, S + 5) < deep
        ? (hash(x, y, S + 6) < 0.5 ? "Tree_TealDark" : "Tree_LeafDark")
        : ["Tree_Leaf", "Tree_Teal", "Tree_TealCool"][Math.floor(hash(x, y, S + 7) * 3)];
      if (hash(x, y, S + 8) < 0.12) sprite = ["Bush_Leaf", "Bush_Teal", "Bush_Dark"][Math.floor(hash(x, y, S + 9) * 3)];
      items.push({ sprite, x: jx, y: jy, layer: "prop" });
    }
  for (const [x, y, sprite] of R.rocks) items.push({ sprite, x, y, layer: "prop" });

  const layout = {
    map: R.name,
    units: "pixels at PPU 16; origin top-left, y grows downward (Unity: worldY = -y/16)",
    size: [W, H],
    terrain: { clears: R.clears, patches: R.patches, paths: R.paths, stream: R.stream, ponds: R.ponds, waterfallX: R.waterfallX, cliffRimY: "24-38(noise)", cliffBaseY: "70-93(noise)", bridges: [] },
    portal: R.portal,
    rest: R.rest,
    fires: [],
    items,
    mobs,
    secrets,
    chests,
    // Mini boss guards the deepest nook, behind the cracked wall s10 and in front of the egg chest c10.
    boss: R.boss,
    notes: "Generated by Docs/WorldArt/Regions/tools/make_layouts.mjs",
  };
  const out = new URL("../../../../Assets/Resources/World/OutdoorMaps/" + R.id + "_Layout.txt", import.meta.url);
  fs.writeFileSync(out, JSON.stringify(layout, null, 1));
  console.log(`${R.id}: items=${items.length} mobs=${mobs.length} secrets=${secrets.length}`);
}

REGIONS.forEach(build);
