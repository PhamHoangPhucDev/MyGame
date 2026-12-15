// Builds the 3-concept preview into Docs/Branding/
const {Img,hex,text,textWidth}=require('./px');
const {A,B,C,P}=require('./concepts');
const path=require('path'); const fs=require('fs');
const OUT=process.argv[2]; fs.mkdirSync(OUT,{recursive:true});

function icon(cn){ const i=new Img(64,64); cn.bg(i); i.draw(cn.fg(),0,0); return i; }
function logo(cn,bg=true){ // 256x128 grid
  const l=new Img(256,128); if(bg){ l.fill(P.plum); l.each((x,y,px,py)=>{ const d=Math.hypot((px-128)/2,py-64); if(d>58) l.set(x,y,P.plumM); }); }
  const em=cn.badge?cn.badge():cn.fg(); l.draw(em,96,0);
  const str='HEARTHVALE', s=2, w=textWidth(str,s), x=Math.round((256-w)/2), y=74;
  const t=new Img(256,128);
  text(t,str,x,y,s,r=>r<5?P.goldL:r<12?P.gold:P.goldD);
  const sh=new Img(256,128); text(sh,str,x,y+3,s,()=>P.plumD); sh.outline(P.plumD);
  t.outline(P.ink);
  l.draw(sh,0,0); l.draw(t,0,0);
  // divider with diamond
  const dy=100; l.rect(78,dy,120,dy,P.goldD); l.rect(136,dy,178,dy,P.goldD); l.rect(124,dy-2,132,dy+2,P.ink);
  l.rect(126,dy-1,130,dy+1,P.gold); l.rect(127,dy-3,129,dy+3,P.ink); l.rect(127,dy-2,129,dy+2,P.gold); l.set(128,dy-1,P.goldL);
  return l; }

const concepts=[A,B,C];
const sheet=new Img(1480,40+concepts.length*300); sheet.fill(P.slate);
concepts.forEach((cn,k)=>{
  const ic=icon(cn), big=ic.scaled(16); big.save(path.join(OUT,`Hearthvale_${cn.name}_icon_1024.png`));
  const i48=big.resample(48,48); i48.save(path.join(OUT,`Hearthvale_${cn.name}_icon_48.png`));
  const lg=logo(cn); lg.scaled(4).save(path.join(OUT,`Hearthvale_${cn.name}_logo.png`));
  const oy=30+k*300;
  text(sheet,cn.name,24,oy+100,6,()=>P.gold);
  sheet.draw(ic,100,oy,4);
  // masked preview: iOS rounded square (outside greyed) + Android adaptive safe circle (66%)
  const m=ic.scaled(4); const R=256*0.2237;
  m.each((x,y,px,py)=>{ const cx=Math.min(Math.max(px,R),256-R), cy=Math.min(Math.max(py,R),256-R); if(Math.hypot(px-cx,py-cy)>R) m.set(x,y,'#3A3F4A');
    const d=Math.hypot(px-128,py-128); if(Math.abs(d-256*0.33)<0.8 && (x+y)%6<3) m.set(x,y,P.cyan); });
  sheet.draw(m,380,oy);
  sheet.draw(i48,660,oy+104);                    // true 48 px
  sheet.draw(i48,724,oy+56,3);                   // 48 px blown up x3 to inspect
  sheet.draw(lg,900,oy,2);
});
sheet.save(path.join(OUT,'Hearthvale_logo_options.png'));
console.log('ok');
