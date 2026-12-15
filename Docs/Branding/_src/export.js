// Exports the Concept C (Dawn Blade) icon set into Assets/Art/Branding/
const {Img,text,textWidth}=require('./px');
const {C:cn,P,sceneC}=require('./concepts');
const path=require('path'); const fs=require('fs');
const OUT=process.argv[2]; fs.mkdirSync(OUT,{recursive:true});
const save=(img,name)=>{ img.save(path.join(OUT,name)); console.log(name,img.w+'x'+img.h); };

// Full icon (opaque, 64 grid)
const ic=new Img(64,64); cn.bg(ic); ic.draw(cn.fg(),0,0);
const i1024=ic.scaled(16);
save(i1024,'Hearthvale_Icon_1024.png');
save(ic.scaled(8),'Hearthvale_Icon_512.png');
save(ic.scaled(3),'Hearthvale_Icon_192.png');
for(const s of [180,152,120,48]) save(i1024.resample(s,s),`Hearthvale_Icon_${s}.png`);

// Android adaptive 432: 87-grid at 5 px (435) cropped to 432; sword stays inside the 66dp safe circle.
const G=87, o=11;
const crop=img=>{ const big=img.scaled(5), out=new Img(432,432); out.draw(big,-1,-1); return out; };
const bg=new Img(G,G); sceneC(bg,true,o);
const fg=new Img(G,G); fg.draw(cn.fg(),o,o);
save(crop(bg),'Hearthvale_Adaptive_Background_432.png');
save(crop(fg),'Hearthvale_Adaptive_Foreground_432.png');
// check: furthest opaque foreground pixel from centre vs safe radius (66/108 * 432 / 2 = 132)
const f=crop(fg); let maxD=0; f.each((x,y,px,py)=>{ if(f.a(x,y)) maxD=Math.max(maxD,Math.hypot(px-216,py-216)); });
console.log('foreground max radius',maxD.toFixed(1),'safe 132');
// preview of adaptive composite
const comp=crop(bg); comp.draw(f,0,0); save(comp,'_check_adaptive_composite.png');

// Splash logo 1024x512 (transparent + solid)
function logo(solid){ const l=new Img(256,128);
  if(solid){ l.fill(P.plum); l.each((x,y,px,py)=>{ if(Math.hypot((px-128)/2,py-64)>58) l.set(x,y,P.plumM); }); }
  l.draw(cn.badge(),96,0);
  const str='HEARTHVALE', s=2, w=textWidth(str,s), x=Math.round((256-w)/2), y=74;
  const t=new Img(256,128); text(t,str,x,y,s,r=>r<5?P.goldL:r<12?P.gold:P.goldD); t.outline(P.ink);
  const sh=new Img(256,128); text(sh,str,x,y+3,s,()=>P.plumD); sh.outline(P.plumD);
  l.draw(sh,0,0); l.draw(t,0,0);
  const dy=100; l.rect(78,dy,120,dy,P.goldD); l.rect(136,dy,178,dy,P.goldD); l.rect(124,dy-2,132,dy+2,P.ink);
  l.rect(126,dy-1,130,dy+1,P.gold); l.rect(127,dy-3,129,dy+3,P.ink); l.rect(127,dy-2,129,dy+2,P.gold); l.set(128,dy-1,P.goldL);
  return l.scaled(4); }
save(logo(false),'Hearthvale_Logo_Splash.png');
save(logo(true),'Hearthvale_Logo_Splash_Solid.png');
