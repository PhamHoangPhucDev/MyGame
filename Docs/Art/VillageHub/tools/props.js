const A=require('./art.js');const fs=require('fs');const P=A.P;
const OUT='D:/My Doc You/Game01/My project/Docs/Art/VillageHub/';
// zone, sprite name, family, sprite, anchor (hub-local), collider, priority, VillageArtSet slot, note
const R=[
['Entrance','VH_EntranceArch','Landmark',A.entranceArch(),'0, -7.7','2 post boxes 0.4x0.3 at the feet','P1','post (replace EntranceL/R)','Sits on the fence line; canopy fade like trees'],
['Entrance','VH_Signpost','Signpost',A.signpost(),'-2.6, -5.7','0.2x0.2 post','P2','',''],
['Entrance','VH_WelcomeBoard','Notice board',A.welcomeSign(),'3.4, -6.3','2 post boxes','P2','','Replaces the current "Notice" placeholder art'],
['Entrance','VH_LampPost','Signpost',A.lampPost(),'+/-1.6, -4.3','0.2x0.2','P2','','Pair; flanks the street'],
['Entrance','VH_FenceRail','Fence',A.fenceRail(),'y -7.7 and 4.7 rows','edge collider along the row','P1','','Tiles every 1 unit'],
['Entrance','VH_FenceRailV','Fence',A.fenceRailV(),'x +/-8.1 columns','edge collider','P1','','Side fence'],
['Plaza','VH_Tile_Cobble_A/B/C','Ground',A.tCobble(1),'tiles x -3..2, y -1..2','none','P1','new cobble[] slot','3 variants; octagon footprint'],
['Plaza','VH_Well','Landmark',A.well(),'-1.75, 1.0','ellipse/box 1.6x0.6 at base','P1','well','Hub landmark'],
['Plaza','VH_Bench','Hub prop',A.bench(),'-1.0, -0.6','1.2x0.3','P3','',''],
['Plaza','VH_Planter','Hub prop',A.planter(),'-3.6, 2.4','0.9x0.3','P3','',''],
['Warden','VH_WardenBoard','Notice board',A.wardenBoard(),'-2.4, 3.3','2 post boxes','P1','post (replace DungeonL)','Dungeon board; interaction stays on Warden NPC'],
['Warden','VH_Brazier','Hub prop',A.brazier(),'-0.9 / 1.6, 3.2','0.4x0.2','P2','post (replace DungeonR)','Pixel glow only; optional 2-frame flicker'],
['Warden','VH_Banner_Warden','Banner',A.banner('amber','shield'),'optional','0.15x0.15 pole','P3','',''],
['Quest','VH_QuestBoard','Notice board',A.questBoard(),'-4.6, -3.15','2 post boxes','P1','banner slot neighbour','Lark stands at -3, -3.75'],
['Quest','VH_Banner_Quest','Banner',A.banner('blue','scroll'),'-6.2, -3.0','0.15x0.15 pole','P1','banner','Blue = quest'],
['Quest','VH_Barrel','Container',A.barrel(),'-2.6, -2.75','0.6x0.3','P3','',''],
['Shop','VH_Stall','Shop prop',A.stall(),'-4.3, -1.05','counter box 2.6x0.4','P1','stall','Coin plaque on the street-facing end'],
['Shop','VH_PotionShelf','Shop prop',A.potionShelf(),'-6.7, -0.1','0.9x0.3','P2','',''],
['Shop','VH_AppleCrate','Shop prop',A.appleCrate(),'-6.6, -1.0','0.9x0.3','P2','',''],
['Shop','VH_HangSign_Shop','Signpost',A.hangSign('coin',P.y1,P.y2,P.y0),'on stall post','none','P3','',''],
['Smith','VH_Forge','Blacksmith prop',A.forge(),'4.6, -1.05','box 2.0x0.6','P1','forge','Mouth faces south/street'],
['Smith','VH_Smoke','VFX',A.smoke(),'5.1, 1.2','none','P3','','3-frame loop, alpha allowed'],
['Smith','VH_Anvil','Blacksmith prop',A.anvil(),'2.4, -0.6','0.9x0.3','P1','',''],
['Smith','VH_QuenchBarrel','Blacksmith prop',A.quench(),'6.6, -1.0','0.7x0.3','P2','',''],
['Smith','VH_WeaponRack','Blacksmith prop',A.weaponRack(),'7.0, 0.3','1.2x0.3','P2','',''],
['Smith','VH_CoalPile','Blacksmith prop',A.coal(),'optional','none','P3','',''],
['Smith','VH_Grindstone','Blacksmith prop',A.grind(),'optional','0.8x0.3','P3','',''],
['Smith','VH_Tile_Ash','Ground',A.tAsh(),'tiles x 3..5, y -2..-1','none','P2','','Smith yard floor'],
['Storage','VH_Warehouse','Container',A.shed(),'5.4, -3.15','box 2.8x0.6 (door gap optional)','P1','crates','Thatch roof, open doors'],
['Storage','VH_CrateStack','Container',A.crateStack(),'7.3, -3.3','1.2x0.4','P1','crates',''],
['Storage','VH_Crate','Container',A.crate(),'loose','0.8x0.4','P2','','Matches Environment/Crate.png palette'],
['Storage','VH_SackPile','Container',A.sackPile(),'7.4, -4.7','1.4x0.3','P2','',''],
['Storage','VH_Sack','Container',A.sack(),'loose','0.6x0.3','P3','',''],
['Storage','VH_LedgerDesk','Container',A.ledgerDesk(),'optional','1.0x0.3','P3','',''],
['Storage','VH_Tile_Plank','Ground',A.tPlank(),'tiles x 3..6, y -4','none','P2','','Boardwalk'],
['Travel','VH_MapBoard','Notice board',A.mapBoard(),'1.85, 1.1','2 post boxes','P1','board','Map interaction'],
['Travel','VH_Waystone','Landmark',A.waystone(),'3.3, 1.4','0.7x0.3','P2','','Rune can pulse (2 frames)'],
['Training gate','VH_Gate_Training','Gate',A.gateArch('red','sword'),'-3, 4.6 (now -2.7, 5.4)','2 post boxes 0.25x0.25','P1','arch','Crimson + sword'],
['Training gate','VH_Dummy','Training prop',A.dummy(),'-3.5, 7.4','0.4x0.3','P2','','Zone glimpse'],
['Training gate','VH_Target','Training prop',A.target(),'-2.6, 8.6','0.6x0.2','P3','',''],
['Training gate','VH_SandBag','Training prop',A.sandbag(),'zone','0.5x0.3','P3','','Also usable inside Training zone'],
['Training gate','VH_WeaponRack_Wood','Training prop',A.weaponRack(true),'zone','1.2x0.3','P3','',''],
['Training gate','VH_RopeFence','Fence',A.ropeFence(),'zone','edge','P3','',''],
['Training gate','VH_Tile_Sand','Ground',A.tSand(),'tiles x -4..-3, y 6..8','none','P2','',''],
['Resource gate','VH_Gate_Resource','Gate',A.gateArch('teal','pick'),'1, 4.6 (now 0.9, 5.4)','2 post boxes','P1','arch','Teal + pickaxe'],
['Resource gate','VH_OreCart','Resource prop',A.oreCart(),'0.9, 7.0','1.4x0.4','P2','',''],
['Resource gate','VH_OreRock','Resource prop',A.oreRock(),'1.4, 8.6','1.0x0.4','P2','','Also the Resource-zone node look'],
['Resource gate','VH_LogPile','Resource prop',A.logPile(),'0.5, 9.2','1.3x0.4','P3','',''],
['Resource gate','VH_AxeStump','Resource prop',A.axeStump(),'zone','0.8x0.4','P3','',''],
['Resource gate','VH_Tile_Stone','Ground',A.tStone(),'tiles x 0..1, y 6..8','none','P2','',''],
['Farm gate','VH_Gate_Farm','Gate',A.gateArch('gold','wheat'),'-1, 4.6 (now -0.9, 5.4)','2 post boxes','P1','arch','Gold + wheat'],
['Farm gate','VH_Scarecrow','Farm prop',A.scarecrow(),'-1.5, 8.6','0.3x0.2','P2','',''],
['Farm gate','VH_HayBale','Farm prop',A.hay(),'-0.5, 8.3','0.9x0.4','P2','',''],
['Farm gate','VH_Wheat','Farm prop',A.wheat(),'-0.6, 7.0','none','P2','','Farm plot growth stage art can reuse'],
['Farm gate','VH_Pumpkin','Farm prop',A.pumpkin(),'-1.6, 6.4','none','P3','',''],
['Farm gate','VH_Trough','Farm prop',A.trough(),'zone','1.2x0.3','P3','',''],
['Farm gate','VH_Rake','Farm prop',A.tool(),'zone','none','P3','',''],
['Farm gate','VH_Picket','Fence',A.picket(),'zone','edge','P3','',''],
['Farm gate','VH_FieldGate','Fence',A.gateDoubleFarm(),'zone','edge','P3','',''],
['Farm gate','VH_Tile_Tilled','Ground',A.tTilled(),'tiles x -2..-1, y 6..8','none','P2','',''],
['Boss gate','VH_Gate_Locked','Gate',A.gateArch('purple','skull',true),'3, 4.6 (now 2.7, 5.4)','2 post boxes + bar','P2','arch','Swap to an open purple arch on unlock'],
['Boss gate','VH_Crystal','Resource prop',A.crystal(),'2.6, 7.4 / 3.5, 8.4','0.5x0.3','P3','',''],
['Boss gate','VH_Tile_DarkGround','Ground',A.tBoss(),'tiles x 2..3, y 6..8','none','P3','',''],
['Shared','VH_Banner_Village','Banner',A.banner('green','leaf'),'any','pole','P3','',''],
['Shared','VH_Bush','Hub prop',A.bush(),'fence edges','none','P2','','Matches Environment/Bush palette'],
['Shared','VH_Tile_PathEdge','Ground',A.tPathEdgeDemo(A.tCobble(1),A.tCobble(1)),'auto','none','P2','dirt','Use existing DirtM/DirtJoin autotile; only add a 1px D0 rim'],
['Shared','VH_Tile_Flowers','Ground',A.tFlowers(A.tSand()),'decor','none','P3','grass[]','Overlay variant of GrassSoft'],
];
const ZONES=['Entrance','Plaza','Warden','Quest','Shop','Smith','Storage','Travel','Training gate','Resource gate','Farm gate','Boss gate','Shared'];
const TITLE={Entrance:'1. Village entrance',Plaza:'2. Central plaza',Warden:'3a. Warden post (dungeon board)',Quest:'3b. Quest post (Lark)',Shop:'4. Shop stall (Mira)',Smith:'5. Blacksmith corner (Bram)',Storage:'6. Storage / warehouse (Nell)',Travel:'7. Travel / map board','Training gate':'8. Training gate','Resource gate':'9. Resource gathering gate','Farm gate':'10. Farm gate','Boss gate':'Locked boss gate (bonus)',Shared:'Shared across the hub'};
// sizes: outlined sprites include 1px outline; tiles are 16x16
const rows=R.map(r=>{const s=r[3];const w=s.w,h=s.h;return {zone:r[0],name:r[1],family:r[2],w,h,tiles:(w/16).toFixed(2).replace(/\.?0+$/,'')+' x '+(h/16).toFixed(2).replace(/\.?0+$/,''),anchor:r[4],collider:r[5],pri:r[6],slot:r[7],note:r[8],pivot:r[2]==='Ground'?'center':'bottom-center (0.5, 0)'}});
const q=v=>/[",]/.test(v)?'"'+v.replace(/"/g,'""')+'"':v;
fs.writeFileSync(OUT+'VH_06_Prop_List.csv',['zone,sprite,family,width_px,height_px,size_tiles,pivot,hub_anchor,collider,priority,villageartset_slot,notes',...rows.map(r=>[r.zone,r.name,r.family,r.w,r.h,r.tiles,r.pivot,r.anchor,r.collider,r.pri,r.slot,r.note].map(x=>q(String(x))).join(','))].join('\n')+'\n');
let md='# Village Hub prop list, grouped by zone\n\nEvery size below was measured from the concept sprites in `VH_02_Asset_Groups.png`. Props include their 1 px outline; ground tiles are 16x16 with no outline. All art is PPU 16, point filter, no mipmaps, no compression.\n\n- **Pivot:** bottom-centre (0.5, 0) on every prop, centre on tiles.\n- **Anchor:** hub-local position (hub origin is world 0, 80). It matches the current `VillageHubDress` / `WorldNavigator` spots unless the note says otherwise.\n- **Collider:** a small foot box only, so the hero can walk close and stay visible. Tall parts never block.\n- **Priority:** P1 is needed for the hub to read. P2 adds identity. P3 is dressing.\n- **Slot:** the existing `VillageArtSet` field it can fill. If the slot is empty, a new field is needed.\n\nThe same data is in `VH_06_Prop_List.csv`.\n\n';
for(const z of ZONES){const rs=rows.filter(r=>r.zone===z);if(!rs.length)continue;md+='## '+TITLE[z]+'\n\n| Sprite | Family | Px | Tiles | Anchor | Collider | Pri | Slot | Note |\n|---|---|---|---|---|---|---|---|---|\n';rs.forEach(r=>md+=`| \`${r.name}\` | ${r.family} | ${r.w}x${r.h} | ${r.tiles} | ${r.anchor} | ${r.collider} | ${r.pri} | ${r.slot||''} | ${r.note||''} |\n`);md+='\n'}
const c={P1:0,P2:0,P3:0};rows.forEach(r=>c[r.pri]++);
md+=`## Totals\n\n${rows.length} sprites: ${c.P1} P1, ${c.P2} P2, ${c.P3} P3. ${rows.filter(r=>r.family==="Ground").length} of them are 16x16 ground tiles.\n`;
fs.writeFileSync(OUT+'VH_06_Prop_List.md',md);console.log(rows.length,c);
