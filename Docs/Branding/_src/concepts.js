// Three original Hearthvale emblem concepts on a 64x64 pixel grid.
// Each concept: bg(img) paints the full-bleed background, fg() returns a transparent emblem layer.
const {Img}=require('./px');
const P={ plum:'#4A3140', plumD:'#2E1E28', plumM:'#3E2836', plumL:'#5C3C4E', card:'#6A4048', border:'#B89AA0',
  gold:'#E8C870', goldD:'#B08A3A', goldL:'#F6E6A8', ink:'#141018', white:'#F4F4F0', cream:'#F6EFE2', creamD:'#D6C2A4',
  red:'#C8303C', redD:'#8A1E28', orange:'#F08A3A', yellow:'#F2D84A', cyan:'#5ED0E0', blue:'#8EC8F0',
  green:'#7ED67E', greenD:'#3E7A44', greenDD:'#2A5232', slate:'#1C1F26', slateL:'#252A33', slateB:'#4A5260',
  steel:'#AEB6C8', steelD:'#5A5E6A', wood:'#8A5A3A', woodD:'#5A3A28', navy:'#283A5C', navyD:'#1E2C48', violet:'#A070E0' };
const CLASS=[P.red,P.cyan,P.green,P.yellow,P.violet]; // 5 class gems
const C=32; // centre (pixel-edge coords)

function vignette(img,inner,mid,outer,r1,r2){ img.each((x,y,px,py)=>{ const d=Math.hypot(px-C,py-C); img.set(x,y,d<r1?inner:d<r2?mid:outer); }); }
function gem(l,cx,cy,col){ // 3x3 plus-shaped gem with highlight
  l.set(cx,cy-1,col);l.set(cx-1,cy,col);l.set(cx,cy,col);l.set(cx+1,cy,col);l.set(cx,cy+1,col); l.set(cx,cy-1,P.white); }
function flame(l,cx,top,h){ // teardrop flame: orange body, yellow core, white heart
  const w=h*0.42;
  l.poly([[cx,top],[cx+w*0.55,top+h*0.3],[cx+w,top+h*0.62],[cx+w*0.8,top+h*0.9],[cx,top+h],[cx-w*0.8,top+h*0.9],[cx-w,top+h*0.62],[cx-w*0.55,top+h*0.3]],P.orange);
  const t2=top+h*0.32,h2=h*0.68,w2=w*0.55;
  l.poly([[cx,t2],[cx+w2,t2+h2*0.6],[cx+w2*0.7,t2+h2*0.9],[cx,t2+h2],[cx-w2*0.7,t2+h2*0.9],[cx-w2,t2+h2*0.6]],P.yellow);
  l.rect(Math.floor(cx)-1,Math.floor(top+h*0.72),Math.floor(cx),Math.floor(top+h*0.86),P.white);
}

// ---------- A: Hearth Shield ----------
const A={ name:'A', title:'Hearth Shield',
  bg(img){ vignette(img,P.plumL,P.plum,P.plumM,20,30); img.each((x,y,px,py)=>{ if(Math.hypot(px-C,py-C)>38) img.set(x,y,P.plumD); }); },
  fg(){ const l=new Img(64,64);
    const outer=[[17,13],[47,13],[47,32],[45,39],[41,45],[36,49.5],[32,52],[28,49.5],[23,45],[19,39],[17,32]];
    const inner=[[19,15],[45,15],[45,32],[43,38.5],[39.5,43.5],[35,47.5],[32,49.5],[29,47.5],[24.5,43.5],[21,38.5],[19,32]];
    l.poly(outer,P.goldD);
    l.poly(outer.map(([x,y])=>[x-0.6,y-0.6]),P.gold);           // lit top-left rim
    l.rect(18,13,46,13,P.goldL); l.rect(17,14,17,30,P.goldL);
    l.poly(inner,P.navy);
    l.each((x,y,px,py)=>{ if(inPolyL(l,px,py,inner) && px+py>66) l.set(x,y,P.navyD); });
    // chief band with five class gems
    l.rect(19,15,45,20,P.plumD); l.rect(19,21,45,21,P.goldD);
    [22,27,32,37,42].forEach((x,i)=>gem(l,x,18,CLASS[i]));
    // cottage
    for(let i=0;i<=8;i++) l.rect(32-1-i-1,23+i,32+i+1,23+i,i<7?P.gold:P.goldD);          // roof
    l.rect(38,23,39,27,P.redD); l.rect(38,23,39,23,P.card);                                 // chimney
    l.rect(24,32,39,42,P.cream); l.rect(37,32,39,42,P.creamD);                              // walls
    l.rect(26,34,27,35,P.yellow); l.rect(36,34,37,35,P.goldD);                              // windows
    l.rect(29,35,34,42,P.ink); l.rect(30,34,33,34,P.ink);                                   // hearth door frame
    l.rect(30,36,33,42,P.orange); l.rect(31,35,32,35,P.orange);
    l.rect(31,38,32,42,P.yellow); l.rect(31,41,32,42,P.white);                              // glow
    l.rect(22,43,41,44,P.greenD); l.rect(24,43,39,43,P.green);                              // ground
    l.each((x,y,px,py)=>{ if(!inPolyL(l,px,py,outer)) l.clear(x,y); });                    // clip to shield
    l.outline(P.ink);
    return l; } };
function inPolyL(_,x,y,p){ return require('./px').inPoly(x,y,p); }

// ---------- B: Five-Gem Medallion ----------
const B={ name:'B', title:'Five-Gem Medallion',
  bg(img){ vignette(img,P.slateL,'#20242C',P.slate,22,32);
    [[6,8],[55,6],[58,52],[8,56],[50,30],[12,30],[30,4],[34,59]].forEach(([x,y],i)=>img.set(x,y,i%2?P.blue:P.border)); },
  fg(){ const l=new Img(64,64);
    // staff (top-left orb -> bottom-right)
    for(let t=0;t<=26;t++){ const x=21+t,y=21+t; l.set(x,y,P.wood); l.set(x+1,y,P.woodD); l.set(x,y+1,P.woodD); }
    l.disc(19.5,19.5,3.6,P.cyan); l.rect(18,17,19,18,P.white); l.set(21,21,'#2E8C9C'); l.set(20,22,'#2E8C9C');
    // sword (hilt bottom-left -> tip top-right)
    for(let t=0;t<=22;t++){ const x=25+t,y=39-t; l.set(x,y,P.steel); l.set(x+1,y,P.steel); l.set(x,y-1,P.white); l.set(x+1,y+1,P.steelD); }
    l.set(48,15,P.white); l.set(49,14,P.white);
    for(let i=-4;i<=4;i++) { l.set(24+i,40+i,P.gold); l.set(25+i,40+i,P.goldD); }  // crossguard
    for(let t=1;t<=5;t++){ l.set(23-t,41+t,P.woodD); l.set(24-t,41+t,P.wood); }     // grip
    l.disc(17,48,1.8,P.gold);                                                       // pommel
    // medallion
    l.disc(C,C,13.5,P.goldD); l.disc(C-0.5,C-0.5,13,P.gold); l.ring(C,C,12,12.9,P.goldL);
    l.disc(C,C,10.5,P.ink); l.disc(C,C,9.8,P.plum); l.disc(C+1.2,C+1.2,8.5,P.plum);
    l.each((x,y,px,py)=>{ const d=Math.hypot(px-C,py-C); if(d<9.8 && px+py>67) l.set(x,y,P.plumD); });
    flame(l,C,22.5,16);
    for(let k=0;k<5;k++){ const a=-Math.PI/2+k*2*Math.PI/5; gem(l,Math.round(C-0.5+Math.cos(a)*11.6),Math.round(C-0.5+Math.sin(a)*11.6),CLASS[k]); }
    l.outline(P.ink);
    return l; } };

// ---------- C: Dawn Blade over the Village ----------
// o = integer offset so the same scene can be drawn on a larger grid (adaptive icon layers)
function sceneC(img,withSky,o=0){
  const bands=['#2A1E3A','#352442','#4A3140','#6A4048','#8E4A4A','#B85E44','#D8803E'];
  if(withSky) img.each((x,y)=>img.set(x,y,bands[Math.min(6,Math.floor(Math.max(0,y-o-4)/6))]));
  img.disc(C+o,34+o,15.5,P.orange); img.disc(C+o,34+o,13.5,P.yellow); img.disc(C+o,34+o,11,P.goldL);   // rising sun
  // village rooftops silhouette (extra houses only show on wider grids)
  const roofs=[[-12,37,4],[-4,38,4],[6,35,5],[15,38,4],[23,39,4],[41,39,4],[49,35,5],[58,38,4],[67,36,5],[76,39,4]];
  roofs.forEach(([cx,top,w])=>{ cx+=o; top+=o; for(let i=0;i<=w;i++) img.rect(cx-i,top+i,cx+i,top+i,P.plumD); img.rect(cx-w+1,top+w,cx+w-1,50+o,P.plumD); img.rect(cx-1,top+w+2,cx,top+w+3,P.yellow); });
  img.rect(4+o,33+o,4+o,35+o,P.plumD); img.rect(51+o,33+o,51+o,35+o,P.plumD); // chimneys
  // hills
  img.each((x,y,px,py)=>{ px-=o; py-=o; const h1=46+Math.sin(px*0.12)*1.5; const h2=50+Math.cos(px*0.09+1)*1.2; if(py>h2) img.set(x,y,P.greenDD); else if(py>h1) img.set(x,y,P.greenD); });
}
const h2f=px=>50+Math.cos(px*0.09+1)*1.2;
function swordC(l){
  l.rect(30,24,34,46,P.steel); l.rect(30,24,30,46,P.white); l.rect(34,24,34,46,P.steelD); l.rect(32,26,32,44,P.steelD); // blade + fuller
  l.rect(31,47,33,48,P.steel); l.set(32,49,P.steel);                                                                      // tip in ground
  l.rect(22,20,42,22,P.gold); l.rect(22,22,42,22,P.goldD); l.rect(21,20,21,21,P.goldD); l.rect(43,20,43,21,P.goldD);    // crossguard
  l.set(27,21,P.red); l.set(37,21,P.red); gem(l,32,21,P.cyan);
  l.rect(31,13,33,19,P.woodD); [14,16,18].forEach(y=>l.rect(31,y,33,y,P.wood));                                         // grip
  l.rect(30,9,34,12,P.gold); l.rect(31,8,33,8,P.gold); l.rect(30,12,34,12,P.goldD); l.set(31,9,P.goldL);                  // pommel
}
const Cc={ name:'C', title:'Dawn Blade',
  bg(img){ sceneC(img,true); },
  fg(){ const l=new Img(64,64); swordC(l); l.outline(P.ink); return l; },
  badge(){ // circular badge for the text logo
    const s=new Img(64,64); sceneC(s,true); const fg=Cc.fg(); s.draw(fg,0,0);
    const l=new Img(64,64); l.each((x,y,px,py)=>{ const d=Math.hypot(px-C,py-C); if(d<=27){ const [r,g,b]=s.get(x,y); l.set(x,y,[r,g,b]); } });
    l.ring(C,C,27,29,P.gold); l.ring(C,C,28.4,29,P.goldD); l.outline(P.ink); return l; } };

module.exports={A,B,C:Cc,P,sceneC};
