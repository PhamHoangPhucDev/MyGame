// Generates the wooden-house build art (original pixel art, palette taken from HD_BigHouse / BD_Scaffold).
const P = require('./png');
const ROOT = 'D:/My Doc You/Game01/My project/Assets/Resources/World/HomeDistrict/';
const OUT = process.argv[2] || 'out/';
require('fs').mkdirSync(OUT, { recursive: true });
const house = P.read(ROOT + 'HD_BigHouse.png');
const C = h => [parseInt(h.slice(0, 2), 16), parseInt(h.slice(2, 4), 16), parseInt(h.slice(4, 6), 16), 255];
const OL = C('3a2a26'), WM = C('9c6a44'), WL = C('b88458'), WH = C('d8b47a'),
  MET = C('a8a29a'), METL = C('d2c6cc'), METD = C('6e6862'),
  TILE = C('c0503e'), TILED = C('8e3428'), TILEL = C('d86a50'),
  DUST = C('eeead8'), DUST2 = C('d2c6cc'), DUST3 = C('a8a29a'), SAWD = C('e8cc98');

const mk = (w, h) => P.blank(w, h);
function set(im, x, y, c) { if (x < 0 || y < 0 || x >= im.w || y >= im.h) return; im.px.set(c, (y * im.w + x) * 4); }
function get(im, x, y) { if (x < 0 || y < 0 || x >= im.w || y >= im.h) return [0, 0, 0, 0]; const i = (y * im.w + x) * 4; return im.px.slice(i, i + 4); }
function rect(im, x0, y0, x1, y1, c) { for (let y = y0; y <= y1; y++) for (let x = x0; x <= x1; x++) set(im, x, y, c); }
function copyH(im, f) { for (let y = 0; y < 104; y++) for (let x = 0; x < 128; x++) if (f(x, y)) { const c = get(house, x, y); if (c[3]) set(im, x, y, c); } }
function line(im, x0, y0, x1, y1, c) { const dx = Math.abs(x1 - x0), dy = Math.abs(y1 - y0), sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1; let e = dx - dy; for (;;) { set(im, x0, y0, c); if (x0 == x1 && y0 == y1) break; const e2 = 2 * e; if (e2 > -dy) { e -= dy; x0 += sx; } if (e2 < dx) { e += dx; y0 += sy; } } }

// timber pieces: dark outline, light top face, mid shade
function hbeam(im, x0, x1, y) {
  rect(im, x0, y - 1, x1, y - 1, OL); rect(im, x0, y, x1, y, WL); rect(im, x0, y + 1, x1, y + 1, WM); rect(im, x0, y + 2, x1, y + 2, OL);
  for (const yy of [y, y + 1]) { set(im, x0, yy, OL); set(im, x1, yy, OL); }
  for (let x = x0 + 5; x < x1; x += 11) set(im, x, y, WH);
}
function vpost(im, x, y0, y1) {
  rect(im, x - 1, y0, x - 1, y1, OL); rect(im, x, y0, x, y1, WL); rect(im, x + 1, y0, x + 1, y1, WM); rect(im, x + 2, y0, x + 2, y1, OL);
  rect(im, x - 1, y0, x + 2, y0, OL); set(im, x, y0 + 1, WH);
}
function dbeam(im, x0, y0, x1, y1) { line(im, x0, y0 - 1, x1, y1 - 1, OL); line(im, x0, y0, x1, y1, WL); line(im, x0, y0 + 1, x1, y1 + 1, WM); line(im, x0, y0 + 2, x1, y1 + 2, OL); }

// house regions
const isChim = (x, y) => x >= 94 && x <= 108 && y <= 33;
const roofPx = (x, y) => y <= 58 && get(house, x, y)[3] > 0 && !isChim(x, y);
const isOL = c => c[0] == 0x3a && c[1] == 0x2a;
const roofEdge = (x, y) => roofPx(x, y) && isOL(get(house, x, y));
const wallPx = (x, y) => y >= 59 && y <= 95 && x >= 14 && x <= 113;

function base(im) { copyH(im, (x, y) => y >= 96); rect(im, 10, 95, 117, 95, OL); }
function sill(im) { hbeam(im, 15, 112, 92); }
function planks(im) {
  for (let k = 0; k < 3; k++) {
    const y = 90 - k * 3, x0 = 22 + k, x1 = 40 - k;
    rect(im, x0, y, x1, y, OL); rect(im, x0, y + 1, x1, y + 1, WL); rect(im, x0, y + 2, x1, y + 2, WM);
    for (const yy of [y + 1, y + 2]) { set(im, x0, yy, OL); set(im, x1, yy, OL); }
    if (k == 0) rect(im, x0, y + 3, x1, y + 3, OL);
  }
  set(im, 26, 85, WH); set(im, 33, 88, WH);
}
function tilePile(im) {
  for (let k = 0; k < 3; k++) {
    const y = 90 - k * 2, x0 = 92 + k, x1 = 102 - k;
    rect(im, x0, y - 1, x1, y - 1, OL); rect(im, x0, y, x1, y, k % 2 ? TILE : TILEL); rect(im, x0, y + 1, x1, y + 1, TILED);
    for (const yy of [y, y + 1]) { set(im, x0, yy, OL); set(im, x1, yy, OL); }
  }
  rect(im, 92, 92, 102, 92, OL);
}
const POSTS = [15, 35, 59, 82, 110];
function frameGround(im, top) { for (const x of POSTS) vpost(im, x, top, 91); }
function braces(im) { dbeam(im, 18, 88, 31, 79); dbeam(im, 107, 88, 94, 79); }
function rafters(im, dense) {
  // roof silhouette rebuilt as bare timber
  for (let y = 0; y <= 58; y++) for (let x = 0; x < 128; x++) if (roofEdge(x, y)) set(im, x, y, roofPx(x, y + 1) && roofPx(x, y - 1) ? WM : OL);
  for (let y = 0; y <= 58; y++) for (let x = 0; x < 128; x++) if (roofEdge(x, y) && (!roofPx(x - 1, y) || !roofPx(x + 1, y) || !roofPx(x, y - 1))) set(im, x, y, OL);
  for (let x = 12; x <= 116; x += dense ? 8 : 12) {
    let top = -1; for (let y = 0; y < 57; y++) if (roofPx(x, y)) { top = y; break; }
    if (top < 0) continue;
    rect(im, x, top + 1, x, 55, WL); rect(im, x + 1, top + 1, x + 1, 55, OL);
  }
  dbeam(im, 40, 40, 64, 20); dbeam(im, 64, 20, 88, 40); vpost(im, 63, 21, 40);
  hbeam(im, 8, 119, 56);
}
function battens(im, toY) { for (let y = 16; y < toY; y += 4) for (let x = 0; x < 128; x++) if (roofPx(x, y) && !roofEdge(x, y) && roofPx(x, y + 1) && !roofEdge(x, y + 1)) { set(im, x, y, WL); set(im, x, y + 1, OL); } }
function ladder(im) {
  for (const x of [114, 119]) { line(im, x, 94, x + 4, 62, OL); line(im, x + 1, 94, x + 5, 62, WM); }
  for (let y = 90; y > 64; y -= 5) { const t = Math.round((94 - y) / 8); rect(im, 116 + t, y, 119 + t, y, WL); }
}

// ---- 4 frame stages (same 128x104 canvas as HD_BigHouse) ----
const S = [];
{ const im = mk(128, 104); base(im); sill(im); for (const x of [15, 110]) vpost(im, x, 85, 91); planks(im); tilePile(im); S.push(im); }                    // 0 foundation + sill
{ const im = mk(128, 104); base(im); frameGround(im, 62); hbeam(im, 15, 62, 76); sill(im); braces(im); planks(im); ladder(im); S.push(im); }            // 1 posts
{ const im = mk(128, 104); base(im); copyH(im, (x, y) => wallPx(x, y) && y >= 78 && x >= 18 && x <= 58); rafters(im, true);
  frameGround(im, 61); hbeam(im, 15, 112, 59); hbeam(im, 15, 112, 76); sill(im); braces(im); ladder(im); S.push(im); }                                // 2 beams + rafters
{ const im = mk(128, 104); base(im); copyH(im, (x, y) => wallPx(x, y)); rafters(im, false); battens(im, 44);
  copyH(im, (x, y) => roofPx(x, y) && y >= 44); copyH(im, (x, y) => isChim(x, y) && y >= 27); rect(im, 96, 26, 106, 26, OL);
  hbeam(im, 30, 96, 58); ladder(im); S.push(im); }                                                                                                     // 3 half roof
S.forEach((im, i) => P.write(OUT + 'BD_HouseFrame_' + i + '.png', im));

// ---- hammer: 4 frames 16x16 (raise, swing, strike, rebound); grip pivot bottom-right, head hits bottom-left ----
{ const sh = mk(64, 16); [-75, -40, 0, -12].forEach((a, f) => {
    const ox = f * 16, r = a * Math.PI / 180, px = ox + 13, py = 13;
    const hx = Math.round(px - 9 * Math.cos(r)), hy = Math.round(py + 9 * Math.sin(r));
    line(sh, px, py - 1, hx, hy - 1, OL); line(sh, px, py + 1, hx, hy + 1, OL); line(sh, px + 1, py, hx + 1, hy, OL); line(sh, px, py, hx, hy, WM);
    const pts = []; for (let k = -2; k <= 2; k++) pts.push([hx + Math.round(-Math.sin(r) * k), hy + Math.round(-Math.cos(r) * k), k]);
    for (const [cx, cy] of pts) rect(sh, cx - 1, cy - 1, cx + 1, cy + 1, OL);
    for (const [cx, cy, k] of pts) set(sh, cx, cy, k < 0 ? METL : k > 1 ? METD : MET);
    if (f == 2) { set(sh, ox + 1, 15, DUST); set(sh, ox + 6, 15, DUST); set(sh, ox + 2, 12, WH); set(sh, ox + 0, 13, DUST2); }
  });
  P.write(OUT + 'BD_Hammer_Sheet.png', sh); }

// ---- saw: 4 frames 24x16, blade strokes back and forth across a plank, sawdust falls ----
{ const sh = mk(96, 16); [0, 3, 6, 3].forEach((dx, f) => {
    const ox = f * 24;
    rect(sh, ox + 1, 11, ox + 22, 11, OL); rect(sh, ox + 1, 12, ox + 22, 12, WL); rect(sh, ox + 1, 13, ox + 22, 13, WM); rect(sh, ox + 1, 14, ox + 22, 14, OL);
    for (const yy of [12, 13]) { set(sh, ox + 1, yy, OL); set(sh, ox + 22, yy, OL); set(sh, ox + 12, yy, OL); }
    const bx = ox + 2 + dx;
    rect(sh, bx, 5, bx + 10, 5, OL); rect(sh, bx, 6, bx + 10, 6, METL); rect(sh, bx, 7, bx + 10, 9, MET);
    rect(sh, bx - 1, 6, bx - 1, 9, OL); for (let x = bx; x <= bx + 10; x++) set(sh, x, 10, x % 2 ? OL : METD);
    rect(sh, bx + 11, 4, bx + 14, 10, OL); rect(sh, bx + 12, 5, bx + 13, 9, WM); set(sh, bx + 12, 5, WL); set(sh, bx + 12, 7, OL); set(sh, bx + 13, 7, OL);
    const d = [[11, 15], [13, 15], [10, 15], [14, 15]][f];
    set(sh, ox + d[0], d[1], SAWD); set(sh, ox + d[0] + 3, 15, SAWD); if (f % 2) set(sh, ox + 9, 15, WH); else set(sh, ox + 15, 15, WH);
  });
  P.write(OUT + 'BD_Saw_Sheet.png', sh); }

// ---- dust: 6 frames 24x24, puff rises and thins out ----
{ const sh = mk(144, 24); for (let f = 0; f < 6; f++) {
    const ox = f * 24, t = f / 5;
    const blobs = [[12, 18, 4], [7, 19, 3], [17, 19, 3], [10, 14, 3], [15, 13, 3]];
    blobs.forEach(([bx, by, br], k) => {
      if (k >= 2 + f) return;
      const cx = ox + bx + (k % 2 ? 1 : -1) * Math.round(t * 3), cy = by - Math.round(t * 8) - (k > 2 ? Math.round(t * 2) : 0), r = br + Math.round(t * 2);
      for (let y = -r; y <= r; y++) for (let x = -r; x <= r; x++) {
        const d = x * x + y * y; if (d > r * r) continue;
        if (f >= 3 && ((x + y + f) & 1) && d > (r - 1) * (r - 1)) continue;
        if (f >= 4 && ((x ^ y) & 1)) continue;
        set(sh, cx + x, cy + y, y < -r / 3 ? DUST : (y > r / 3 ? DUST3 : DUST2));
      }
    });
  }
  P.write(OUT + 'BD_Dust_Sheet.png', sh); }
console.log('ok');
