// Tiny pixel-art canvas + PNG encoder (no deps).
const zlib = require('zlib');
const fs = require('fs');

const hex = h => [parseInt(h.slice(1,3),16), parseInt(h.slice(3,5),16), parseInt(h.slice(5,7),16)];

class Img {
  constructor(w, h) { this.w = w; this.h = h; this.d = new Uint8ClampedArray(w*h*4); }
  get(x,y){ const i=(y*this.w+x)*4; return [this.d[i],this.d[i+1],this.d[i+2],this.d[i+3]]; }
  a(x,y){ if(x<0||y<0||x>=this.w||y>=this.h) return 0; return this.d[(y*this.w+x)*4+3]; }
  set(x,y,c,al=255){ x|=0; y|=0; if(x<0||y<0||x>=this.w||y>=this.h) return; const [r,g,b]=typeof c==='string'?hex(c):c; const i=(y*this.w+x)*4; this.d[i]=r;this.d[i+1]=g;this.d[i+2]=b;this.d[i+3]=al; }
  clear(x,y){ const i=(y*this.w+x)*4; this.d[i+3]=0; }
  fill(c){ for(let y=0;y<this.h;y++)for(let x=0;x<this.w;x++)this.set(x,y,c); }
  rect(x0,y0,x1,y1,c){ for(let y=y0;y<=y1;y++)for(let x=x0;x<=x1;x++)this.set(x,y,c); }
  // pixel centre test against a predicate
  each(fn){ for(let y=0;y<this.h;y++)for(let x=0;x<this.w;x++)fn(x,y,x+0.5,y+0.5); }
  disc(cx,cy,r,c){ this.each((x,y,px,py)=>{ if((px-cx)**2+(py-cy)**2<=r*r) this.set(x,y,c); }); }
  ring(cx,cy,r0,r1,c){ this.each((x,y,px,py)=>{ const d=Math.hypot(px-cx,py-cy); if(d>=r0&&d<=r1) this.set(x,y,c); }); }
  poly(pts,c){ this.each((x,y,px,py)=>{ if(inPoly(px,py,pts)) this.set(x,y,c); }); }
  line(x0,y0,x1,y1,c){ let dx=Math.abs(x1-x0),sx=x0<x1?1:-1,dy=-Math.abs(y1-y0),sy=y0<y1?1:-1,e=dx+dy; for(;;){ this.set(x0,y0,c); if(x0===x1&&y0===y1)break; const e2=2*e; if(e2>=dy){e+=dy;x0+=sx;} if(e2<=dx){e+=dx;y0+=sy;} } }
  // put a 1px outline on transparent pixels touching opaque ones
  outline(c, diag=false){ const m=[]; for(let y=0;y<this.h;y++)for(let x=0;x<this.w;x++){ if(this.a(x,y))continue; let n=this.a(x-1,y)||this.a(x+1,y)||this.a(x,y-1)||this.a(x,y+1); if(diag) n=n||this.a(x-1,y-1)||this.a(x+1,y-1)||this.a(x-1,y+1)||this.a(x+1,y+1); if(n)m.push([x,y]); } m.forEach(([x,y])=>this.set(x,y,c)); }
  draw(src,ox,oy,scale=1){ for(let y=0;y<src.h*scale;y++)for(let x=0;x<src.w*scale;x++){ const sx=(x/scale)|0, sy=(y/scale)|0; const i=(sy*src.w+sx)*4; const al=src.d[i+3]; if(!al)continue; const tx=ox+x,ty=oy+y; if(tx<0||ty<0||tx>=this.w||ty>=this.h)continue; const j=(ty*this.w+tx)*4; const f=al/255; for(let k=0;k<3;k++)this.d[j+k]=src.d[i+k]*f+this.d[j+k]*(1-f); this.d[j+3]=Math.max(this.d[j+3],al); } }
  scaled(s){ const o=new Img(this.w*s,this.h*s); o.draw(this,0,0,s); return o; }
  clone(){ const o=new Img(this.w,this.h); o.d.set(this.d); return o; }
  // area-average resample (for non-integer sizes like 48 / 432 px)
  resample(W,H){ const o=new Img(W,H); const fx=this.w/W, fy=this.h/H; for(let Y=0;Y<H;Y++)for(let X=0;X<W;X++){ const x0=X*fx,x1=x0+fx,y0=Y*fy,y1=y0+fy; let acc=[0,0,0,0],tw=0; for(let y=Math.floor(y0);y<Math.ceil(y1);y++)for(let x=Math.floor(x0);x<Math.ceil(x1);x++){ const w=(Math.min(x+1,x1)-Math.max(x,x0))*(Math.min(y+1,y1)-Math.max(y,y0)); if(w<=0)continue; const i=(y*this.w+x)*4; const al=this.d[i+3]/255; acc[0]+=this.d[i]*al*w;acc[1]+=this.d[i+1]*al*w;acc[2]+=this.d[i+2]*al*w;acc[3]+=al*w; tw+=w; } const j=(Y*W+X)*4; const A=acc[3]; o.d[j]=A?acc[0]/A:0;o.d[j+1]=A?acc[1]/A:0;o.d[j+2]=A?acc[2]/A:0;o.d[j+3]=255*A/tw; } return o; }
  save(file){ fs.writeFileSync(file, encode(this)); }
}

function inPoly(x,y,p){ let c=false; for(let i=0,j=p.length-1;i<p.length;j=i++){ const [xi,yi]=p[i],[xj,yj]=p[j]; if(((yi>y)!==(yj>y))&&(x<(xj-xi)*(y-yi)/(yj-yi)+xi)) c=!c; } return c; }

const CRC=(()=>{const t=new Uint32Array(256);for(let n=0;n<256;n++){let c=n;for(let k=0;k<8;k++)c=c&1?0xedb88320^(c>>>1):c>>>1;t[n]=c>>>0;}return t;})();
function crc(buf){ let c=0xffffffff; for(const b of buf)c=CRC[(c^b)&255]^(c>>>8); return (c^0xffffffff)>>>0; }
function chunk(type,data){ const l=Buffer.alloc(4); l.writeUInt32BE(data.length); const td=Buffer.concat([Buffer.from(type),data]); const c=Buffer.alloc(4); c.writeUInt32BE(crc(td)); return Buffer.concat([l,td,c]); }
function encode(img){ const ih=Buffer.alloc(13); ih.writeUInt32BE(img.w,0); ih.writeUInt32BE(img.h,4); ih[8]=8; ih[9]=6; const raw=Buffer.alloc((img.w*4+1)*img.h); for(let y=0;y<img.h;y++){ raw[y*(img.w*4+1)]=0; Buffer.from(img.d.buffer, y*img.w*4, img.w*4).copy(raw, y*(img.w*4+1)+1); } return Buffer.concat([Buffer.from([137,80,78,71,13,10,26,10]),chunk('IHDR',ih),chunk('IDAT',zlib.deflateSync(raw,{level:9})),chunk('IEND',Buffer.alloc(0))]); }

// 8x9 chunky pixel font (original glyphs, 2px strokes)
const FONT={
H:["11....11","11....11","11....11","11....11","11111111","11....11","11....11","11....11","11....11"],
E:["11111111","11......","11......","11......","1111111.","11......","11......","11......","11111111"],
A:["..1111..",".111111.","11....11","11....11","11111111","11....11","11....11","11....11","11....11"],
R:["1111111.","11....11","11....11","11....11","1111111.","11..11..","11...11.","11....11","11....11"],
T:["11111111","...11...","...11...","...11...","...11...","...11...","...11...","...11...","...11..."],
V:["11....11","11....11","11....11","11....11",".11..11.",".11..11.","..1111..","..1111..","...11..."],
L:["11......","11......","11......","11......","11......","11......","11......","11......","11111111"],
B:["1111111.","11....11","11....11","11....11","1111111.","11....11","11....11","11....11","1111111."],
C:[".111111.","11....11","11......","11......","11......","11......","11......","11....11",".111111."],
};
// draw text; colorFn(row) gives colour per glyph pixel row (0..8*scale-1)
function text(img,str,x,y,scale,colorFn,gap=1){ for(const ch of str){ const g=FONT[ch]; if(g){ for(let r=0;r<9;r++)for(let c=0;c<8;c++) if(g[r][c]==='1') for(let sy=0;sy<scale;sy++)for(let sx=0;sx<scale;sx++) img.set(x+c*scale+sx,y+r*scale+sy,colorFn(r*scale+sy)); } x+=(8+gap)*scale; } }
const textWidth=(str,scale,gap=1)=>str.length*(8+gap)*scale-gap*scale;

module.exports={Img,hex,inPoly,text,textWidth};
