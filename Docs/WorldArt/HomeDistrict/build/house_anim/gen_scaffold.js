// Generic tileable scaffold pieces for any building under construction (same wood palette as BD_Scaffold).
const P = require('./png');
const OUT = process.argv[2] || 'out/';
const C = h => [parseInt(h.slice(0, 2), 16), parseInt(h.slice(2, 4), 16), parseInt(h.slice(4, 6), 16), 255];
const OL = C('3a2a26'), WM = C('9c6a44'), WL = C('b88458'), WH = C('d8b47a'), WD = C('6e4630');
function set(im, x, y, c) { im.px.set(c, (y * im.w + x) * 4); }
// pole: 4 x 16, tiles vertically (binding rope band near the top of each tile)
{ const im = P.blank(4, 16);
  for (let y = 0; y < 16; y++) { set(im, 0, y, OL); set(im, 1, y, WL); set(im, 2, y, WM); set(im, 3, y, OL); }
  set(im, 1, 5, WH); set(im, 2, 11, WD);
  for (const x of [1, 2]) { set(im, x, 1, WD); set(im, x, 2, OL); }
  P.write(OUT + 'BD_Pole.png', im); }
// plank: 16 x 4, tiles horizontally (nail + board seam each tile)
{ const im = P.blank(16, 4);
  for (let x = 0; x < 16; x++) { set(im, x, 0, OL); set(im, x, 1, WL); set(im, x, 2, WM); set(im, x, 3, OL); }
  set(im, 15, 1, OL); set(im, 15, 2, OL); set(im, 3, 1, WH); set(im, 9, 2, WD); set(im, 13, 1, OL);
  P.write(OUT + 'BD_Plank.png', im); }
console.log('ok');
