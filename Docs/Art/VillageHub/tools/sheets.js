const A=require('./art.js');const M=require('./map.js');const {Img,text,tw}=require('./lib.js');const P=A.P;
const OUT='D:/My Doc You/Game01/My project/Docs/Art/VillageHub/';
const C={bg:'1b1822',pn:'27222f',bd:'3d3548',gold:'e8c450',tx:'e8dcc0',mu:'9a90a8',red:'d8604a'};
function wrap(s,n){const out=[];for(const para of s.split('\n')){let l='';for(const w of para.split(' ')){if((l+' '+w).trim().length>n){out.push(l);l=w}else l=(l+' '+w).trim()}out.push(l)}return out}
function para(img,s,x,y,n,sc=2,c=C.tx,lh=null){const ls=wrap(s,n);lh=lh||sc*10;ls.forEach((l,i)=>text(img,l,x,y+i*lh,sc,c));return y+ls.length*lh}
function panel(img,x,y,w,h,title,sub){img.rect(x,y,w,h,C.pn);img.frame(x,y,w,h,C.bd,2);if(title){img.rect(x+2,y+2,w-4,34,'322b3c');text(img,title,x+12,y+10,2,C.gold);if(sub)text(img,sub,x+w-tw(sub,2)-12,y+10,2,C.mu)}}
function header(img,t,s){text(img,t,32,22,4,C.gold,'0e0c12');text(img,s,32,66,2,C.mu)}
function badge(img,x,y,label,col=C.gold){const w=Math.max(28,tw(label,2)+10);img.rect(x-w/2-2|0,y-16,w+4,32,'1b1822');img.rect(x-w/2|0,y-14,w,28,col);text(img,label,(x-tw(label,2)/2+1)|0,y-7,2,'1b1822')}
function dashed(img,x,y,w,h,c,t=3){for(let i=0;i<w;i+=16){img.rect(x+i,y,Math.min(9,w-i),t,c);img.rect(x+i,y+h-t,Math.min(9,w-i),t,c)}for(let j=0;j<h;j+=16){img.rect(x,y+j,t,Math.min(9,h-j),c);img.rect(x+w-t,y+j,t,Math.min(9,h-j),c)}}
const AREAS=[
 ['1','VILLAGE ENTRANCE','Thatched arch + lanterns on the south fence. Signpost and welcome board either side. Arch sits on the fence line so it never covers the spawn.',P.v2,[0,-8.4]],
 ['2','CENTRAL PLAZA','Octagon of cobbles. Red-roof well is the hub landmark, bench and flower planter. Open middle so the hero always crosses clear stone.',P.s2,[0.3,1.9]],
 ['3','WARDEN + QUEST POST','Warden: iron-bound dungeon board, amber shield crest, twin braziers by the north street. Lark: thatched quest board + blue scroll banner.',P.a2,[-4.0,4.3]],
 ['4','SHOP STALL','Mira. Red/cream striped awning, potions + apples on the counter, gold coin plaque. Shelf and crate sit outside the lane.',P.r1,[-4.3,2.0]],
 ['5','BLACKSMITH CORNER','Bram. Stone forge with glowing mouth and chimney smoke, ash-floor yard, anvil, quench barrel, sword rack.',P.e2,[6.4,1.7]],
 ['6','STORAGE / WAREHOUSE','Nell. Thatched plank warehouse with open doors on a boardwalk, crate stacks and grain sacks to the east.',P.t2,[5.4,-5.0]],
 ['7','TRAVEL / MAP BOARD','Framed parchment map with a compass rose, plus a teal-rune waystone. Faces the plaza so it reads from the street.',P.h1,[1.9,3.0]],
 ['8','TRAINING GATE','Crimson arch, sword plaque. Sand yard beyond with a straw dummy and archery target.',P.r1,[-3,7.0]],
 ['9','RESOURCE GATE','Teal arch, pickaxe plaque. Stone ground beyond with an ore cart, ore rock and log pile.',P.q2,[1,7.0]],
 ['10','FARM GATE','Gold arch, wheat plaque. Tilled rows beyond with a scarecrow, hay bale, wheat and pumpkins.',P.y2,[-1,7.0]]];
// ---------------- 1. LAYOUT
function layout(){const S=3,mx=32,my=104;const r=M.compose();const img=new Img(2160,1400,C.bg);
 header(img,'GAME01 VILLAGE HUB - LAYOUT CONCEPT','TOP-DOWN 3/4. 1 TILE = 16 PX = 1 UNIT (PPU 16). SHOWN AT 3X. COORDINATES ARE HUB-LOCAL (ORIGIN 0,80).');
 img.rect(mx-4,my-4,r.img.w*S+8,r.img.h*S+8,C.bd);img.blit(r.img,mx,my,S);
 const sx=x=>mx+M.wx(x)*S,sy=y=>my+M.wy(y)*S;
 dashed(img,sx(-8),sy(8),16*16*S,15*16*S,C.gold);text(img,'WALK BOUNDS X -8..8  Y -7..8',sx(-8)+10,sy(-7)-26,2,C.gold,'1b1822');
 AREAS.forEach(a=>badge(img,sx(a[4][0]),sy(a[4][1]),a[0]));badge(img,sx(3),sy(7.0),'L',P.p3);badge(img,sx(-2.4),sy(-2.0),'3');
 badge(img,sx(0),sy(-4.3),'SPAWN',C.tx);
 // tile ruler
 for(let x=-15;x<=15;x++){const X=sx(x);img.rect(X,my+r.img.h*S+6,1,x%4===0?10:5,C.mu);if(x%4===0)text(img,String(x),X-tw(String(x),1)/2|0,my+r.img.h*S+18,1,C.mu)}
 // legend
 const lx=1520;let y=104;panel(img,lx,y,610,1260,'AREAS','10 + LOCKED');y+=48;
 AREAS.forEach(a=>{img.rect(lx+14,y,26,26,a[3]);img.frame(lx+14,y,26,26,P.ol,2);text(img,a[0],lx+16+(a[0].length>1?0:6),y+7,2,'1b1822');text(img,a[1],lx+52,y+2,2,C.gold);y=para(img,a[2],lx+52,y+26,44,2,C.tx,19)+14});
 img.rect(lx+14,y,26,26,P.p2);img.frame(lx+14,y,26,26,P.ol,2);text(img,'L',lx+21,y+7,2,'1b1822');text(img,'BOSS GATE (LOCKED)',lx+52,y+2,2,C.gold);y=para(img,'Purple arch boarded with chains, skull plaque, dark crystal ground. Keeps the gate row complete.',lx+52,y+26,44,2,C.tx,19)+18;
 const rx=32,ryy=1110;panel(img,rx-4,ryy,1448,260,'LAYOUT RULES',null);y=ryy+50;
 ['Main street x -1..1 stays clear from spawn to the gate row.','Every service faces the street. Its sign and NPC sit within 1.5 tiles of the lane.','Only the arch, well, forge and shed are taller than 2 tiles, and none overlap a walk lane.','Gates snap to x -3 / -1 / 1 / 3 (now -2.7 / -0.9 / 0.9 / 2.7) so arches tile cleanly.','Zone glimpses behind each gate preview the zone: sand, tilled soil, stone, dark crystal.','Trees and the entrance arch use the existing canopy fade when the hero walks behind.'].forEach(s=>{img.rect(rx+12,y+4,6,6,C.gold);y=para(img,s,rx+28,y,115,2,C.tx,20)+14});
 img.save(OUT+'VH_01_Layout_Concept.png');return r}
// ---------------- 2. ASSET GROUPS
function groups(){const S=4;const T=n=>n;const fam=[
 ['1 GROUND + PATHS','16X16 TILES, NO OUTLINE',[[M.grassV[0],'GRASS*'],[M.dirtT,'DIRT*'],[A.tPathEdgeDemo(M.dirtT,M.grassV[1]),'EDGE'],[A.tCobble(1),'COBBLE'],[A.tAsh(),'ASH'],[A.tPlank(),'PLANK'],[A.tTilled(),'TILLED'],[A.tSand(),'SAND'],[A.tStone(),'STONE'],[A.tBoss(),'DARK'],[A.tFlowers(M.grassV[2]),'FLOWER']]],
 ['2 FENCES','1 TILE MODULES',[[A.fenceRail(),'RAIL'],[A.fenceRailV(),'RAIL V'],[A.picket(),'PICKET'],[A.stoneWall(),'WALL'],[A.ropeFence(),'ROPE'],[A.gateDoubleFarm(),'FIELD GATE']]],
 ['3 SIGNPOSTS','POSTS + HANGING SIGNS',[[A.signpost(),'SIGNPOST'],[A.welcomeSign(),'WELCOME'],[A.lampPost(),'LAMP'],[A.hangSign('coin',P.y1,P.y2,P.y0),'SHOP'],[A.hangSign('anvil',P.i1,P.i3,P.i0),'SMITH'],[A.hangSign('crate',P.w1,P.w4,P.w0),'STORE'],[A.hangSign('scroll',P.b2,P.c1,P.b0),'QUEST']]],
 ['4 BANNERS','ZONE + SERVICE COLOUR',[[A.banner('green','leaf'),'VILLAGE'],[A.banner('amber','shield'),'WARDEN'],[A.banner('blue','scroll'),'QUEST'],[A.banner('shop','coin'),'SHOP'],[A.banner('red','sword'),'TRAIN'],[A.banner('gold','wheat'),'FARM'],[A.banner('teal','pick'),'RESRC'],[A.banner('purple','skull'),'BOSS']]],
 ['5 NOTICE BOARDS','INTERACT TARGETS',[[A.questBoard(),'QUEST'],[A.wardenBoard(),'DUNGEON'],[A.mapBoard(),'MAP']]],
 ['6 SHOP PROPS','MIRA',[[A.stall(),'STALL'],[A.potionShelf(),'SHELF'],[A.appleCrate(),'APPLES']]],
 ['7 BLACKSMITH PROPS','BRAM',[[A.forge(),'FORGE'],[A.anvil(),'ANVIL'],[A.weaponRack(),'RACK'],[A.quench(),'QUENCH'],[A.coal(),'COAL'],[A.grind(),'GRIND']]],
 ['8 CRATES SACKS BARRELS','+ WAREHOUSE (NELL)',[[A.shed(),'WAREHOUSE'],[A.crate(),'CRATE'],[A.crateStack(),'STACK'],[A.barrel(),'BARREL'],[A.barrel(true),'WATER'],[A.sack(),'SACK'],[A.sackPile(),'PILE'],[A.ledgerDesk(),'LEDGER']]],
 ['9 FARM PROPS','FARM GATE + ZONE',[[A.scarecrow(),'SCARECROW'],[A.hay(),'HAY'],[A.wheat(),'WHEAT'],[A.pumpkin(),'PUMPKIN'],[A.trough(),'TROUGH'],[A.tool(),'RAKE'],[A.picket(),'PICKET']]],
 ['10 RESOURCE GATE','GATE + ZONE PREVIEW',[[A.gateArch('teal','pick'),'GATE'],[A.oreCart(),'ORE CART'],[A.oreRock(),'ORE ROCK'],[A.logPile(),'LOGS'],[A.axeStump(),'STUMP']]],
 ['11 TRAINING PROPS','GATE + ZONE PREVIEW',[[A.gateArch('red','sword'),'GATE'],[A.dummy(),'DUMMY'],[A.target(),'TARGET'],[A.sandbag(),'BAG'],[A.weaponRack(true),'WOOD RACK'],[A.ropeFence(),'ROPE']]],
 ['12 HUB LANDMARKS','READ FROM ANY CAMERA',[[A.entranceArch(),'ENTRANCE'],[A.well(),'WELL'],[A.waystone(),'WAYSTONE'],[A.gateArch('gold','wheat'),'FARM GATE'],[A.gateArch('purple','skull',true),'LOCKED'],[A.brazier(),'BRAZIER'],[A.bench(),'BENCH'],[A.planter(),'PLANTER'],[A.bush(),'BUSH']]]];
 const cols=4,pw=620,ph=520,gx=24,gy=24,ox=32,oy=104;const img=new Img(ox*2+cols*pw+(cols-1)*gx,oy+3*ph+2*gy+70,C.bg);
 header(img,'GAME01 VILLAGE HUB - ASSET GROUPING','12 FAMILIES. ALL PROPS AT 4X OF NATIVE PPU-16 PIXELS. HERO (R2C AREN, LOCKED) SHOWN FOR SCALE. * = EXISTING TILE, REUSED.');
 fam.forEach((f,i)=>{const px=ox+(i%cols)*(pw+gx),py=oy+Math.floor(i/cols)*(ph+gy);panel(img,px,py,pw,ph,f[0],f[1]);
  // grid backdrop
  for(let y=py+44;y<py+ph-8;y+=48)img.rect(px+10,y,pw-20,1,'2f2938');
  // hero
  img.blit(M.hero,px+pw-140,py+ph-140,S);text(img,'HERO',px+pw-112,py+ph-22,1,C.mu);
  let x=px+16,y=py+52,rh=0;for(const [s,l] of f[2]){const cw=Math.max(s.w*S,tw(l,2))+18;if(x+cw>px+pw-(y+rh>py+ph-200?140:12)){x=px+16;y+=rh+40;rh=0}const bx=x+(cw-18-s.w*S)/2|0;img.blit(s,bx,y,S);text(img,l,x+(cw-18-tw(l,2))/2|0,y+s.h*S+8,2,C.tx);x+=cw;rh=Math.max(rh,s.h*S)}});
 text(img,'OUTLINE 1PX #2A2028 ON PROPS ONLY. GROUND TILES HAVE NO OUTLINE. LIGHT FROM TOP-LEFT. BOTTOM-CENTRE PIVOT ON EVERY PROP. SEE VH_06_PROP_LIST.MD FOR SIZES.',ox,img.h-46,2,C.mu);
 img.save(OUT+'VH_02_Asset_Groups.png')}
// ---------------- 3. COLOUR + MATERIAL
function colour(){const img=new Img(2160,1440,C.bg);header(img,'GAME01 VILLAGE HUB - COLOUR + MATERIAL DIRECTION','SOFT NATURAL GREENS, WARM DIRT, READABLE SILHOUETTES. RAMPS ARE 3-4 STEPS, NO GRADIENTS, NO ANTI-ALIASING.');
 const ramps=[['OUTLINE / SHADOW',['ol','w0','bx0'],'SHARED WITH EXISTING CRATE, BARREL, ROCK'],['GRASS *',['g0','g1','g2','g3','g4'],'GRASSSOFT TILES - DO NOT REPAINT'],['DIRT PATH *',['d0','d1','d2','d3'],'DIRTM AUTOTILE - EDGE USES D0'],['STONE / COBBLE',['s0','s1','s2','s3'],'PLAZA, WELL, FORGE, ARCH FEET'],['WOOD',['w0','w1','w2','w3','w4'],'FENCES, STALL, BOARDS, CRATES'],['THATCH / STRAW',['t0','t1','t2','t3'],'ROOFS, HAY, DUMMY, SCARECROW'],['IRON',['i0','i1','i2','i3'],'ANVIL, LAMPS, BANDS, RIVETS'],['EMBER / FIRE',['e0','e1','e2','e3'],'FORGE MOUTH, BRAZIER, LANTERN'],['CLOTH / PAPER',['c0','c1'],'NOTICES, SACKS, AWNING STRIPE'],['WATER',['h0','h1','h2','h3'],'WELL, TROUGH, QUENCH BARREL'],['FOLIAGE *',['f0','f1','f2','f3','f4'],'TREE_FOREST_C - REUSED'],['BARK / LOG *',['k0','k1','k2'],'TREE TRUNKS, LOG PILE, STUMP']];
 let y=110;const x0=32;panel(img,x0-12,y-12,1060,ramps.length*72+40,null);ramps.forEach(([n,ks,note])=>{text(img,n,x0,y+8,2,C.gold);text(img,note,x0,y+30,1,C.mu);ks.forEach((k,i)=>{const sx=x0+290+i*150;img.rect(sx,y,58,46,P[k]);img.frame(sx,y,58,46,'0e0c12',2);text(img,'#'+P[k].toUpperCase(),sx+64,y+18,1,C.tx);text(img,k.toUpperCase(),sx+64,y+6,1,C.mu)});y+=72});
 // zone identity keys
 const zx=1120;let zy=110;panel(img,zx-12,zy-12,1050,560,'ZONE + SERVICE IDENTITY','ONE HUE PER STOP');zy+=36;
 const keys=[['VILLAGE','leaf','green','ENTRANCE, WELCOME'],['WARDEN','shield','amber','DUNGEON BOARD'],['QUEST - LARK','scroll','blue','QUEST BOARD'],['SHOP - MIRA','coin','shop','STALL'],['SMITH - BRAM','anvil','iron','FORGE'],['STORE - NELL','crate','wood','WAREHOUSE'],['TRAVEL','compass','sky','MAP + WAYSTONE'],['TRAINING','sword','red','GATE 8'],['FARM','wheat','gold','GATE 10'],['RESOURCE','pick','teal','GATE 9'],['BOSS (LOCKED)','skull','purple','LOCKED GATE']];
 const extra={iron:['i0','i2','i3','e2'],wood:['w0','w2','w4','t2'],sky:['h0','h1','h3','q2']};
 keys.forEach(([n,e,r],i)=>{const kx=zx+(i%2)*520,ky=zy+Math.floor(i/2)*84;const R=(A.RAMP[r]||extra[r]).map(k=>P[k]);const t=new Img(9,9,R[0]);t.rect(1,1,7,7,R[1]);A.emb(t,e,1,1,R[3]||P.c1,P.c1,R[0]);img.blit(t,kx,ky,7);text(img,n,kx+76,ky+6,2,C.gold);R.forEach((c,j)=>img.rect(kx+76+j*34,ky+30,30,26,c));text(img,keys[i][3],kx+76+R.length*34+8,ky+38,1,C.mu)});
 // material samples
 const my=700;panel(img,zx-12,my-12,1050,330,'MATERIAL SAMPLES','6X');const shed=A.shed(),anv=A.anvil(),fg=A.forge();
 const mats=[[A.tCobble(2),'COBBLE'],[M.dirtT,'DIRT*'],[M.grassV[1],'GRASS*'],[A.tAsh(),'ASH YARD'],[A.tPlank(),'PLANKS'],[A.tTilled(),'TILLED'],[A.tSand(),'SAND'],[A.tStone(),'STONE'],[shed.crop(14,3,16,12),'THATCH'],[shed.crop(2,24,16,12),'PLANK WALL'],[fg.crop(1,14,16,12),'STONE WALL'],[anv.crop(1,1,16,10),'IRON']];
 mats.forEach(([t,n],i)=>{const mx=zx+(i%6)*170,yy=my+36+Math.floor(i/6)*136;img.blit(t,mx,yy,6);text(img,n,mx,yy+t.h*6+6,1,C.tx)});
 // rules
 const ry=1046;panel(img,zx-12,ry-12,1050,392,'PIXEL RULES',null);let qy=ry+36;
 ['PPU 16, point filter, no mipmaps, compression none - same as GrassSoft and Tree_Forest_C.','Max 4 shades per material plus the shared outline. Pick from these ramps; no new mid-tones.','Light comes from the top-left: top edge lightest, right and bottom edges one step darker.','Hero contrast: armour is cool blue-grey, so ground stays warm/green and props stay mid-value. Nothing pure white or black.','Shadows: reuse Environment/Shadow.png under props (soft ellipse), never baked into the sprite.','Glow (forge, braziers, lanterns, waystone rune) is pixel colour only; optional additive light later.'].forEach(s=>{img.rect(zx+4,qy+4,4,4,C.gold);qy=para(img,s,zx+16,qy,84,2,C.tx,20)+8});
 // value check strip: hub crop in greyscale
 const r=M.compose({heroAt:[0,-2.6]});const crop=r.img.crop(M.wx(-6),M.wy(3),M.wx(6)-M.wx(-6),M.wy(-5)-M.wy(3));const g=new Img(crop.w,crop.h);for(let j=0;j<crop.h;j++)for(let i=0;i<crop.w;i++){const c=crop.get(i,j);const v=(c[0]*.3+c[1]*.59+c[2]*.11)|0;g.px(i,j,[v,v,v,255])}
 const vy=110+ramps.length*72+48;panel(img,x0-12,vy-12,1060,1440-vy-8,'VALUE CHECK','GREYSCALE, HERO MUST POP');img.blit(crop,x0+4,vy+36,2);img.blit(g,x0+4+crop.w*2+20,vy+36,2);
 img.save(OUT+'VH_03_Colour_Material.png')}
// ---------------- 4/5. FRAMING
const HUD16=[[0,0,.21,.12,'HP / CLASS'],[.40,.02,.20,.08,'ZONE TAG'],[.86,.02,.14,.13,'BAG COIN'],[.27,.80,.46,.20,'DIALOG + HOTBAR'],[.91,.85,.09,.15,'ATK']];
const HUD9=[[0,0,.48,.09,'HP'],[.70,0,.30,.10,'BAG'],[.30,.09,.40,.06,'ZONE'],[0,.82,.32,.18,'STICK'],[.60,.77,.40,.23,'SKILLS'],[.15,.62,.70,.08,'PROMPT']];
function frameShot(cx,cy,tw_,th_,heroAt,S){const r=M.compose({heroAt});const x=Math.round(M.wx(cx-tw_/2)),y=Math.round(M.wy(cy+th_/2));const c=new Img(tw_*16,th_*16);for(let j=0;j<c.h;j+=16)for(let i=0;i<c.w;i+=16)c.blit(M.grassV[(i+j)/16%4|0],i,j);c.blit(r.img.crop(x,y,tw_*16,th_*16),0,0);const o=new Img(c.w*S,c.h*S);o.blit(c,0,0,S);return o}
function hudOver(img,x,y,w,h,zones){zones.forEach(([a,b,c,d,l])=>{const X=x+a*w|0,Y=y+b*h|0,W=c*w|0,H=d*h|0;img.rect(X,Y,W,H,'1b182290');img.frame(X,Y,W,H,C.red,2);text(img,l,X+6,Y+6,1,C.tx)})}
function framing169(){const S=2,tw_=30,th_=17;const shots=[['A  ARRIVAL - HERO AT SPAWN (CAM 0, 0.1)',0,0.1,[0,-5]],['B  HERO AT THE GATES (CAM 0, 0.5)',0,0.5,[0,4.1]]];const fw=tw_*16*S,fh=th_*16*S;const img=new Img(32*2+fw*2+32,104+fh+80+300,C.bg);
 header(img,'GAME01 VILLAGE HUB - 16:9 FRAMING','LANDSCAPE 1920X1080, ABOUT 30 X 17 TILES. CAMERAFOLLOW CLAMPS TO HUB BOUNDS, SO THE VIEW IS NEARLY STATIC. RED = CURRENT HUD.');
 shots.forEach(([n,cx,cy,h],i)=>{const x=32+i*(fw+32),y=110;text(img,n,x,y,2,C.gold);const f=frameShot(cx,cy,tw_,th_,h,S);img.rect(x-3,y+27,fw+6,fh+6,C.bd);img.blit(f,x,y+30);hudOver(img,x,y+30,fw,fh,HUD16)});
 let y=110+fh+60;['The hub (16 x 15 tiles inside the fence) is narrower and shorter than one landscape view, so the camera barely moves. Design this as one composed screen: the village reads as a whole.','Trees at x 9.6 and 12.4 frame the left and right thirds. Keep them outside the fence; never put an interactable past x +/-8.','The top HUD band (y 7 to 8.5) hides the back of the gate glimpses. Keep the readable zone props at y 6 to 7.5, right behind each arch.','The bottom HUD (dialog + hotbar) covers y -5.5 to -8.5 around x 0. Only the entrance arch, fence and road sit there; the hero spawn at y -5 stays just above it.','Bag / coin HUD (top right) only covers trees. Hp panel (top left) only covers trees.'].forEach(s=>{img.rect(36,y+4,5,5,C.gold);y=para(img,s,50,y,155,2,C.tx,22)+6});img.save(OUT+'VH_05_Framing_16x9.png')}
function framing916(){const S=3,tw_=9,th_=16;const shots=[['ARRIVAL',0,-0.3,[0,-5]],['SHOP + QUEST SIDE',-3.5,0.5,[-2.6,-2.4]],['SMITH + STORAGE SIDE',3.5,0.5,[2.6,-2.4]],['GATE ROW',0,0.5,[0,4.1]]];const fw=tw_*16*S,fh=th_*16*S;const img=new Img(32*2+fw*4+3*28,104+fh+70+330,C.bg);
 header(img,'GAME01 VILLAGE HUB - 9:16 FRAMING','PORTRAIT 576X1024, ABOUT 9 X 16 TILES. THE HUB IS 16 TILES TALL, SO THE CAMERA PANS LEFT/RIGHT (X -3.5..3.5), NOT UP. RED = CURRENT MOBILE HUD.');
 shots.forEach(([n,cx,cy,h],i)=>{const x=32+i*(fw+28),y=110;text(img,(i+1)+'  '+n,x,y,2,C.gold);const f=frameShot(cx,cy,tw_,th_,h,S);img.rect(x-3,y+27,fw+6,fh+6,C.bd);img.blit(f,x,y+30);hudOver(img,x,y+30,fw,fh,HUD9)});
 let y=110+fh+56;['Portrait shows the full street from entrance to gates in one view, but only 9 tiles wide. Walking left or right pans the camera to x -3.5 or 3.5 and brings that side of the village in.','Centred (shots 1 and 4) the side services sit at the screen edge. Their inner face must carry the identity: awning stripes + coin plaque, forge mouth + anvil, warehouse door, quest board. Every NPC stands inside x +/-3.','Panned (shots 2 and 3) the whole service is on screen with its secondary props (shelf, apples, rack, crates).','The gate row (four arches, 2 tiles apart) spans x -4..4 and fits the centred view. Do not add a fifth arch.','Joystick and skill arc cover the bottom 20%. Props south of the lanes (y < -4.5) stay under 1.5 tiles tall so the hero is never lost behind them.'].forEach(s=>{img.rect(36,y+4,5,5,C.gold);y=para(img,s,50,y,140,2,C.tx,22)+6});img.save(OUT+'VH_04_Framing_9x16.png')}
// ---------------- native map export (for Cursor to trace)
function native(){const r=M.compose({showHero:true});r.img.save(OUT+'VH_00_Hub_Native_1x.png')}
require('fs').mkdirSync(OUT,{recursive:true});
layout();groups();colour();framing169();framing916();native();console.log('done');
