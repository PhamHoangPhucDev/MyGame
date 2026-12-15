// Builds the native-pixel hub map (PPU 16). World x -15..15, y -9..11 => 480x320 px.
const A=require('./art.js');const {Img,rng}=require('./lib.js');const P=A.P;
const ROOT='D:/My Doc You/Game01/My project/';
const L=f=>Img.load(ROOT+f);
const grassV=['GrassSoft','GrassSoft_N1','GrassSoft_N2','GrassSoft_N3'].map(n=>{try{return L('Assets/Art/Tiles/'+n+'.png')}catch(e){return null}}).filter(Boolean);
const dirtT=L('Assets/Art/Tiles/DirtM0.png');
const treeBig=L('Assets/Art/GoblinCampPhase4/Tree_Forest_C.png');
const treeSmall=L('Assets/Art/GoblinCampPhase4/Tree_Forest_C_Compact.png');
const heroSheet=L('Docs/ReferenceRebuild/R2/R2C_OriginalHero/idle/Aren_IdleDown_v1.png');
const hero=heroSheet.crop(0,0,32,32); // pivot bottom of feet at y=29
const X0=-15,Y1=11,W=30,H=20;
const wx=x=>Math.round((x-X0)*16), wy=y=>Math.round((Y1-y)*16);
// tile kinds per tile index (tx from -15..14, ty from -9..10, tile covers [tx,tx+1]x[ty,ty+1])
function kindAt(tx,ty){
  const inR=(x0,x1,y0,y1)=>tx>=x0&&tx<=x1&&ty>=y0&&ty<=y1;
  // zone glimpses behind gates (north)
  if(ty>=6&&ty<=8){if(inR(-4,-3,6,8))return 'sand';if(inR(-2,-1,6,8))return 'till';if(inR(0,1,6,8))return 'stone';if(inR(2,3,6,8))return 'boss'}
  if(inR(-4,3,4,4))return 'dirt';                    // gate apron
  if(inR(-3,2,-1,2)&&!((tx===-3||tx===2)&&(ty===-1||ty===2)))return 'cobble'; // plaza octagon
  if(inR(-2,1,3,3)||inR(-2,1,-2,-2)&&false)return 'cobble';
  if(inR(3,5,-2,-1))return 'ash';                    // smith yard
  if(inR(3,6,-4,-4))return 'plank';                  // storage boardwalk
  if(inR(-5,4,-2,-2)||inR(-5,4,-4,-4))return 'dirt'; // side lanes
  if(inR(-1,0,-9,3))return 'dirt';                   // main street
  if(inR(-2,1,-8,-6))return 'dirt';                  // entrance apron
  if(inR(-7,-6,-4,-2)||inR(-3,-3,3,3)||inR(2,2,3,3))return 'flower';
  if(tx<-9||tx>8||ty>9)return 'forest';
  return 'grass';}
const tiles={cobble:[1,2,3].map(s=>A.tCobble(s)),ash:A.tAsh(),plank:A.tPlank(),till:A.tTilled(),sand:A.tSand(),stone:A.tStone(),boss:A.tBoss()};
function buildGround(){const m=new Img(W*16,H*16);const R=rng(42);
 for(let ty=Y1-1,row=0;row<H;ty--,row++)for(let tx=X0,col=0;col<W;tx++,col++){const k=kindAt(tx,ty);const x=col*16,y=row*16;const g=grassV[Math.floor(R()*grassV.length)];
  if(k==='grass'||k==='forest'||k==='flower'){m.blit(k==='flower'?A.tFlowers(g,tx*31+ty):g,x,y);if(k==='forest'){const edge=kindAt(tx+1,ty)!=='forest'||kindAt(tx-1,ty)!=='forest'||kindAt(tx,ty-1)!=='forest';for(let j=0;j<16;j++)for(let i=0;i<16;i++){const c=m.get(x+i,y+j);m.px(x+i,y+j,[c[0]*.78|0,c[1]*.84|0,c[2]*.8|0,255])}}}
  else if(k==='dirt')m.blit(dirtT,x,y);else if(k==='cobble')m.blit(tiles.cobble[(tx+ty+30)%3],x,y);else m.blit(tiles[k],x,y);}
 // soft path edge: grass pixels touching dirt get a tuft, dirt pixels touching grass get dark rim
 const isD=(x,y)=>{const c=m.get(x,y);return c&&Math.abs(c[0]-0xb0)<14&&Math.abs(c[1]-0x92)<14&&Math.abs(c[2]-0x62)<14};
 const marks=[];for(let y=0;y<m.h;y++)for(let x=0;x<m.w;x++){if(!isD(x,y))continue;const nb=[[1,0],[-1,0],[0,1],[0,-1]].some(([dx,dy])=>{const c=m.get(x+dx,y+dy);return c&&c[1]>c[0]&&c[1]>0x80})&&true;if(nb)marks.push([x,y])}
 marks.forEach(([x,y])=>m.px(x,y,(x*7+y*3)%5===0?P.g3:P.d0));
 for(let i=0;i<260;i++){const x=R()*m.w|0,y=R()*m.h|0;if(isD(x,y))m.px(x,y,R()<.5?P.d1:P.d3)}
 return m}
// prop placement list: [sprite, worldX, worldY(bottom), label]
function props(){const p=[];const add=(s,x,y,id)=>p.push({s,x,y,id});
 const FR=A.fenceRail(),FV=A.fenceRailV();
 for(let x=-8;x<-1.5;x+=1)add(FR,x+0.5,-7.7);for(let x=2;x<8;x+=1)add(FR,x+0.5,-7.7);         // south fence
 for(let y=-7.7;y<4.6;y+=1){add(FV,-8.1,y+1);add(FV,8.1,y+1)}                                    // side fences
 for(let x=-8;x<-4;x+=1)add(FR,x+0.5,4.7);for(let x=4;x<8;x+=1)add(FR,x+0.5,4.7);               // north fence ends
 add(A.entranceArch(),0,-7.7,'1');add(A.signpost(),-2.6,-5.7);add(A.welcomeSign(),3.4,-6.3);add(A.bush(),-4.6,-6.6);add(A.bush(),5.6,-6.5);
 add(A.lampPost(),-1.6,-4.3);add(A.lampPost(),1.6,-4.3);
 // quest (Lark)
 add(A.questBoard(),-4.6,-3.15,'3');add(A.banner('blue','scroll'),-6.2,-3.0);add(A.barrel(),-2.6,-2.75);
 // storage (Nell)
 add(A.shed(),5.4,-3.15,'6');add(A.crateStack(),7.3,-3.3);add(A.sackPile(),7.4,-4.7);
 // shop (Mira)
 add(A.stall(),-4.3,-1.05,'4');add(A.appleCrate(),-6.6,-1.0);add(A.potionShelf(),-6.7,-0.1);
 // smith (Bram)
 add(A.forge(),4.6,-1.05,'5');add(A.smoke(),5.1,1.2);add(A.anvil(),2.4,-0.6);add(A.quench(),6.6,-1.0);add(A.weaponRack(),7.0,0.3);
 // plaza
 add(A.well(),-1.75,1.0,'2');add(A.mapBoard(),1.85,1.1,'7');add(A.waystone(),3.3,1.4);add(A.bench(),-1.0,-0.6);add(A.planter(),-3.6,2.4);
 // warden
 add(A.wardenBoard(),-2.4,3.3,'W');add(A.brazier(),1.6,3.2);add(A.brazier(),-0.9,3.2);
 // gates (snapped to -3,-1,1,3)
 const FS=A.fenceRail();[-4,-2,0,2,4].forEach(x=>add(FS,x,4.75));
 add(A.gateArch('red','sword'),-3,4.6,'8');add(A.gateArch('gold','wheat'),-1,4.6,'10');add(A.gateArch('teal','pick'),1,4.6,'9');add(A.gateArch('purple','skull',true),3,4.6,'B');
 // glimpses
 add(A.dummy(),-3.5,7.4);add(A.target(),-2.6,8.6);add(A.ropeFence(),-3.0,9.0);
 add(A.scarecrow(),-1.5,8.6);add(A.wheat(),-0.6,7.0);add(A.pumpkin(),-1.6,6.4);add(A.hay(),-0.5,8.3);
 add(A.oreCart(),0.9,7.0);add(A.oreRock(),1.4,8.6);add(A.logPile(),0.5,9.2);
 add(A.crystal(),2.6,7.4);add(A.crystal(),3.5,8.4);
 // NPCs
 add(A.villager(P.r1,'5a2a20',P.c1),-3.0,-1.75,'Mira');add(A.villager(P.i1,'2a2028',P.w2),3.0,-1.75,'Bram');
 add(A.villager(P.b2,'c89a2e'),-3.0,-3.75,'Lark');add(A.villager(P.v1,'7a3a1a',P.t1),3.0,-3.75,'Nell');add(A.villager(P.a1,'3a2620',P.i2),0,3.0,'Warden');
 // trees (current VillageHubDress positions)
 [[-6.6,-6.2],[6.6,-6.2],[-6.6,6.6],[6.6,6.6]].forEach(([x,y])=>add(treeSmall,x,y));
 [[-12.4,-4],[12.4,-4],[-12.4,4.5],[12.4,4.5],[-9.6,0.2],[9.6,0.2],[-11,9],[11,9],[-6,10.6],[6,10.6]].forEach(([x,y])=>add(treeBig,x,y));
 return p}
function compose({showHero=true,heroAt=[0,-5]}={}){const m=buildGround();const ps=props();if(showHero)ps.push({s:hero,x:heroAt[0],y:heroAt[1]-3/16,id:'HERO'});
 ps.sort((a,b)=>b.y-a.y);
 // shadows
 for(const o of ps){if(o.s.h<10||o.s===A.smoke)continue;const cx=wx(o.x),cy=wy(o.y);m.ell(cx,cy-1,Math.min(o.s.w*0.42,14),2.2,'2a202850')}
 for(const o of ps)m.blit(o.s,Math.round(wx(o.x)-o.s.w/2),wy(o.y)-o.s.h);
 return {img:m,props:ps}}
module.exports={compose,wx,wy,hero,treeBig,treeSmall,grassV,dirtT,tiles,X0,Y1,W,H};
