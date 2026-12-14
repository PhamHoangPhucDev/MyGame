// Shared helpers for the v2 outdoor layouts (200×140 cells, 3200×2240 px at PPU 16, origin top-left, y down).
// Each region script builds its own shape with these and calls write(). Deterministic: same input, same file.
import fs from "fs";

export const W = 3200, H = 2240;
const BLOCK = new Set(["deep", "lava", "void"]);
const WALK_ZONE = new Set(["grass", "dark", "forest", "sand", "ice", "shallow"]);

export function hash(x, y, s) {
  let h = (Math.imul(x | 0, 374761393) ^ Math.imul(y | 0, 668265263) ^ Math.imul(s + 7, 0x5bd1e995)) >>> 0;
  h = Math.imul(h ^ (h >>> 13), 1274126177) >>> 0;
  return ((h ^ (h >>> 16)) >>> 0) / 4294967296;
}

/** Smooth value noise in 0..1, period ~1 unit. */
export function vn(x, y, s) {
  const xi = Math.floor(x), yi = Math.floor(y), xf = x - xi, yf = y - yi;
  const u = xf * xf * (3 - 2 * xf), v = yf * yf * (3 - 2 * yf);
  const a = hash(xi, yi, s), b = hash(xi + 1, yi, s), c = hash(xi, yi + 1, s), d = hash(xi + 1, yi + 1, s);
  return a + (b - a) * u + (c - a) * v + (a - b - c + d) * u * v;
}

export function segDist(px, py, ax, ay, bx, by) {
  const dx = bx - ax, dy = by - ay, l = dx * dx + dy * dy;
  const t = l > 0 ? Math.max(0, Math.min(1, ((px - ax) * dx + (py - ay) * dy) / l)) : 0;
  return Math.hypot(ax + dx * t - px, ay + dy * t - py);
}

export function lineDist(x, y, pts) {
  let d = 1e9;
  for (let i = 1; i < pts.length; i++) d = Math.min(d, segDist(x, y, ...pts[i - 1], ...pts[i]));
  return d;
}

export function inPoly(x, y, p) {
  let inside = false;
  for (let i = 0, j = p.length - 1; i < p.length; j = i++)
    if ((p[i][1] > y) !== (p[j][1] > y) && x < ((p[j][0] - p[i][0]) * (y - p[i][1])) / (p[j][1] - p[i][1]) + p[i][0]) inside = !inside;
  return inside;
}

export const inEll = (x, y, e, pad = 0) => ((x - e.x) / (e.rx + pad)) ** 2 + ((y - e.y) / (e.ry + pad)) ** 2 < 1;

/** Same hit test as CampMap.InZone. */
export function zoneHit(z, x, y) {
  if (z.ell) { const [ex, ey, rx, ry] = z.ell; return ((x - ex) / rx) ** 2 + ((y - ey) / ry) ** 2 < 1; }
  if (z.poly) return inPoly(x, y, z.poly);
  if (z.path) return lineDist(x, y, z.path) <= z.w / 2;
  return false;
}

/** Map model the region scripts fill in, then query while placing things. */
export class Field {
  constructor({ cliff }) {
    this.cliff = cliff;
    this.zones = [];
    this.paths = [];   // {p:[[x,y]..], w} — w is the half width, as CampMap reads it
    this.patches = []; // dirt ellipses {x,y,rx,ry}
    this.bridges = []; // {x0,x1,y0,y1,hor}
    this.keepOut = []; // {x,y,r} no trees / props here
  }
  pathDist(x, y) {
    let d = 1e9;
    for (const p of this.paths) d = Math.min(d, lineDist(x, y, p.p) - p.w);
    return d;
  }
  onBridge(x, y) { return this.bridges.some(b => x >= b.x0 && x <= b.x1 && y >= b.y0 && y <= b.y1); }
  /** Zone kind at a point (last zone wins), paths turn walkable zones into dirt, "grass" when no zone. */
  kind(x, y) {
    let k = "grass";
    for (const z of this.zones) if (zoneHit(z, x, y)) k = z.kind;
    if ((WALK_ZONE.has(k)) && (this.pathDist(x, y) < 0 || this.patches.some(e => inEll(x, y, e)))) return "dirt";
    return k;
  }
  /** Blocked the way the engine blocks a 16 px cell: test its centre. */
  blockedCell(x, y) {
    const cx = Math.floor(x / 16) * 16 + 8, cy = Math.floor(y / 16) * 16 + 8;
    if (this.cliff && cy < 104) return true;
    if (cx < 0 || cy < 0 || cx > W || cy > H) return true;
    return BLOCK.has(this.kind(cx, cy)) && !this.onBridge(cx, cy);
  }
  /** Blocked within radius r (samples a ring). */
  blockedNear(x, y, r) {
    if (this.blockedCell(x, y)) return true;
    for (let a = 0; a < 8; a++) if (this.blockedCell(x + Math.cos(a * Math.PI / 4) * r, y + Math.sin(a * Math.PI / 4) * r)) return true;
    return false;
  }
  kept(x, y, pad = 0) { return this.keepOut.some(k => Math.hypot(x - k.x, y - k.y) < k.r + pad); }
}

/** Mobs on a squashed ring around each home; list entries: [homeX, homeY, [[mob, lv], ...]]. */
export function grounds(map, list, seed) {
  const mobs = [];
  for (const [hx, hy, team] of list) {
    team.forEach(([mob, lv], i) => {
      let x = 0, y = 0;
      for (let tries = 0; tries < 12; tries++) {
        const a = (i / team.length) * Math.PI * 2 + hash(hx, hy, seed + tries) * 0.8;
        const r = 60 + hash(hx + i, hy, seed + 30 + tries) * 30;
        x = Math.round(hx + Math.cos(a) * r);
        y = Math.round(hy + Math.sin(a) * r * 0.65);
        if (!map.blockedNear(x, y, 12)) break;
      }
      mobs.push({ mob, sheet: mob.replace(/ /g, "") + "_Sheet", x, y, lv, boss: false, home: [hx, hy], radius: 160, patrol: null });
    });
  }
  return mobs;
}

/** Jittered grid scatter. pick(x, y, h, kind) returns a sprite name or null. */
export function scatter(map, { step, seed, pick, free }) {
  const out = [];
  for (let y = 120; y < H - 8; y += step)
    for (let x = 12; x < W - 12; x += step) {
      const jx = Math.round(x + (hash(x, y, seed + 1) - 0.5) * step * 0.6);
      const jy = Math.round(y + (hash(x, y, seed + 2) - 0.5) * step * 0.5);
      if (jx < 8 || jx > W - 8 || jy > H - 6) continue;
      if (free && !free(jx, jy)) continue;
      const k = map.kind(jx, jy);
      const s = pick(jx, jy, hash(x, y, seed + 3), k);
      if (s) out.push({ x: jx, y: jy, s });
    }
  return out;
}

/** Secrets and chests from [kind, entranceX, entranceY, nookX, nookY, r] and loot [[item, amount, coins], ...]. */
export function nooks(prefix, list, loot) {
  const secrets = [], chests = [];
  list.forEach(([kind, ex, ey, nx, ny], i) => {
    const n = String(i + 1).padStart(2, "0");
    secrets.push({ id: prefix + "s" + n, kind, x: ex, y: ey, w: 36, h: 28, chest: prefix + "c" + n });
    const [item, amount, coins] = loot[i];
    chests.push({ id: prefix + "c" + n, item, amount, coins, x: kind === "falls" ? nx : nx + (nx > ex ? 8 : -8), y: kind === "falls" ? ny + 4 : ny + 6 });
  });
  return { secrets, chests };
}

/** Throws on anything MapContract would reject, so a bad layout never reaches Unity. */
export function validate(map, L, list) {
  const fail = m => { throw new Error(L.map + ": " + m); };
  if (map.blockedNear(L.portal[0], L.portal[1], 20)) fail("portal blocked");
  const homes = new Bag();
  for (const m of L.mobs) {
    if (map.blockedCell(m.x, m.y)) fail("mob on blocked cell " + m.mob + " " + m.x + "," + m.y);
    if (!m.boss) homes.add(m.home[0] + "," + m.home[1], m.lv);
  }
  if (homes.size < 12 || homes.size > 15) fail("grounds " + homes.size);
  const keys = [...homes.keys()].map(k => k.split(",").map(Number));
  for (let i = 0; i < keys.length; i++) {
    const n = homes.get(keys[i].join(",")).length;
    if (n < 4 || n > 6) fail("mobs per ground " + keys[i] + " " + n);
    for (let j = i + 1; j < keys.length; j++) if (Math.hypot(keys[i][0] - keys[j][0], keys[i][1] - keys[j][1]) < 240) fail("grounds too close " + keys[i] + " " + keys[j]);
  }
  for (const [kind, ex, ey, nx, ny, r] of list) {
    if (map.blockedNear(nx, ny, 10)) fail("nook blocked " + nx + "," + ny);
    if (kind === "falls" && !map.cliff) fail("falls secret without a cliff");
    if (kind !== "falls" && map.pathDist(ex, ey) > 30) fail("entrance off path " + ex + "," + ey + " d=" + map.pathDist(ex, ey).toFixed(0));
  }
  for (const c of L.chests) if (map.blockedCell(c.x, c.y)) fail("chest blocked " + c.id);
  for (const s of L.secrets) if (map.blockedCell(s.x, s.y)) fail("secret blocked " + s.id);
  const d = (x, y) => Math.hypot(x - L.portal[0], y - L.portal[1]);
  const far = Math.max(...keys.map(k => d(...k)));
  if (d(L.boss.x, L.boss.y) <= far) fail("boss not farthest");
  if (map.blockedNear(L.boss.x, L.boss.y, 16)) fail("boss blocked");
  const near = keys.reduce((a, k) => (d(...k) < d(...a) ? k : a));
  const farK = keys.reduce((a, k) => (d(...k) > d(...a) ? k : a));
  if (Math.max(...homes.get(near.join(","))) > Math.min(...homes.get(farK.join(",")))) fail("levels do not rise");
}

class Bag extends Map {
  add(k, v) { if (!this.has(k)) this.set(k, []); this.get(k).push(v); }
}

export function write(region, file, L) {
  const out = new URL("../../../../Assets/Resources/World/OutdoorMaps/" + region + "_Layout.txt", import.meta.url);
  L.notes = "Generated by Docs/WorldArt/OutdoorV2/tools/" + file;
  fs.writeFileSync(out, JSON.stringify(L, null, 1));
}
