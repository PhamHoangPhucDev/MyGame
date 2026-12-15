const {Img,rng}=require('./lib.js');
const P={ol:'2a2028',
g0:'4c782e',g1:'5c8c38',g2:'6c9a46',g3:'8ab060',g4:'b0cc76',gd:'3f6a2c',
d0:'846c4a',d1:'9c7e52',d2:'b09262',d3:'c8a874',
s0:'5a544e',s1:'7a746a',s2:'a8a496',s3:'c8c4b4',
w0:'3a2620',w1:'543420',w2:'805230',w3:'a8744a',w4:'bc9c68',
t0:'7a5a2c',t1:'b08a40',t2:'d8b060',t3:'ecd08a',
i0:'2e3440',i1:'4a5262',i2:'6e7888',i3:'a4aebc',
e0:'8a2a1a',e1:'d4542a',e2:'f0902e',e3:'ffd25a',
c0:'b8ae96',c1:'e4dcc6',
r0:'7a2a2a',r1:'b43c34',r2:'d8604a',
b0:'1e2e5a',b1:'2c4c8a',b2:'4874ba',b3:'7aa4dc',
y0:'8a6420',y1:'c89a2e',y2:'e8c450',y3:'f6e08a',
q0:'1e4a4a',q1:'2e7070',q2:'4ca09a',q3:'86d0c0',
p0:'2e1e44',p1:'4e3270',p2:'7a52a0',p3:'a888cc',
a0:'6a3a16',a1:'a8601e',a2:'e0942e',
v0:'2e5a34',v1:'3a7a44',v2:'5aa05a',
h0:'2c4c78',h1:'4878b0',h2:'7ab0d8',h3:'c0e4f4',
f0:'3a4651',f1:'566c72',f2:'70a39a',f3:'7ebd9e',f4:'8fcbab',
k0:'6e3d34',k1:'9a5a48',k2:'bf7a5e',
u0:'c8642a',u1:'e8903a',sk:'f0c8a0',sk2:'c8946a',
bx0:'2e2638',bx1:'3e3448',bx2:'544a60'};
const RAMP={red:['r0','r1','r2'],blue:['b0','b1','b2','b3'],gold:['y0','y1','y2','y3'],teal:['q0','q1','q2','q3'],purple:['p0','p1','p2','p3'],amber:['a0','a1','a2','e3'],green:['v0','v1','v2','g4'],shop:['r0','r1','c1','c0']};
const EM={
sword:['......b','.....ba','....ba.','a..ba..','.aba...','..aa...','.a..a..'],
wheat:['..b.b..','.bab.b.','..bab..','.b.a.b.','..bab..','...a...','...a...'],
pick:['.aaaaa.','a..o..a','...o...','...o...','...o...','...o...','...o...'],
skull:['.aaaaa.','aaaaaaa','aoaaaoa','aoaaaoa','aaaoaaa','.aaaaa.','.a.a.a.'],
scroll:['.aaaaa.','abbbbba','.bobob.','.bbbbb.','.bobob.','abbbbba','.aaaaa.'],
coin:['..aaa..','.abbba.','abbobba','abbobba','abbobba','.abbba.','..aaa..'],
anvil:['aaaaaa.','.aaaaaa','..aaaa.','...aa..','...aa..','..aaaa.','.aaaaaa'],
crate:['aaaaaaa','aba.aba','a.bab.a','a..b..a','a.bab.a','aba.aba','aaaaaaa'],
compass:['...a...','..aba..','.a.b.a.','aabobaa','.a.b.a.','..aba..','...a...'],
leaf:['....aa.','..aaba.','.aabba.','.abbaa.','.abaa..','.oa....','o......'],
shield:['aaaaaaa','abbobba','aoooooa','abbobba','.abbba.','..aba..','...a...']};
function O(img){return img.outline(P.ol)}
function emb(img,name,x,y,a,b,o){img.bits(EM[name],x,y,{a:P[a]||a,b:P[b]||b,o:P[o]||o})}
// ---------- ground tiles (16x16, no outline)
function tCobble(seed=1){const t=new Img(16,16,P.s1);const R=rng(seed);for(let r=0;r<4;r++){let x=(r%2)*-3;while(x<16){const w=4+Math.floor(R()*3);t.rect(x+1,r*4+1,w-1,3,R()<.2?P.s3:P.s2);t.hl(x+1,r*4+1,w-1,P.s3);t.px(x+w-1,r*4+3,P.s1);x+=w}}return t}
function tAsh(seed=2){const t=new Img(16,16,'6a5e52');const R=rng(seed);for(let i=0;i<26;i++)t.px(R()*16,R()*16,R()<.5?'4e4640':'8a7c6a');t.px(R()*16,R()*16,P.e1);return t}
function tPlank(){const t=new Img(16,16,P.w1);for(let r=0;r<4;r++){t.rect(0,r*4,16,3,r%2?P.w2:P.w3);t.hl(0,r*4,16,P.w4);t.px(r%2?3:11,r*4+1,P.w0);t.px(r%2?13:5,r*4+1,P.w0)}return t}
function tTilled(){const t=new Img(16,16,P.d1);for(let r=0;r<4;r++){t.hl(0,r*4,16,P.d2);t.hl(0,r*4+2,16,P.d0);t.hl(0,r*4+3,16,'5e4630')}return t}
function tSand(seed=3){const t=new Img(16,16,'d4bc86');const R=rng(seed);for(let i=0;i<22;i++)t.px(R()*16,R()*16,R()<.5?'c0a470':'e8d4a0');return t}
function tStone(seed=4){const t=new Img(16,16,'8a8478');const R=rng(seed);for(let i=0;i<20;i++)t.px(R()*16,R()*16,R()<.5?P.s0:P.s2);t.rect(3,9,3,2,P.s2);t.hl(3,11,3,P.s0);t.rect(10,3,2,2,P.s2);return t}
function tBoss(seed=5){const t=new Img(16,16,P.bx1);const R=rng(seed);for(let i=0;i<18;i++)t.px(R()*16,R()*16,R()<.5?P.bx0:P.bx2);t.bits(['a.....','.a....','.a.a..','..a...','..a...'],5,6,{a:P.bx0});return t}
function tFlowers(base,seed=6){const t=new Img(16,16);t.blit(base,0,0);const R=rng(seed);const cs=[P.c1,P.y2,P.r2,P.b3,P.c1];for(let i=0;i<6;i++){const x=1+R()*13|0,y=1+R()*13|0,c=cs[i%5];t.px(x,y,c);t.px(x+1,y,c);t.px(x,y-1,c);t.px(x,y+1,P.g0)}return t}
function tPathEdgeDemo(dirt,grass){const t=new Img(16,16);t.blit(grass,0,0);for(let y=0;y<16;y++)for(let x=9;x<16;x++)t.px(x,y,dirt.get(x,y));for(let y=0;y<16;y++)t.px(8+((y*7)%3===0?1:0),y,P.d0);t.px(9,3,P.g3);t.px(9,11,P.g3);t.px(10,7,P.g1);return t}
// ---------- fences
function fenceRail(){const t=new Img(16,12);t.rect(0,3,16,2,P.w3);t.hl(0,3,16,P.w4);t.rect(0,7,16,2,P.w2);t.hl(0,8,16,P.w1);[1,13].forEach(x=>{t.rect(x,0,2,12,P.w2);t.vl(x,0,12,P.w3);t.hl(x,0,2,P.w4)});return O(t)}
function fenceRailV(){const t=new Img(4,16);t.rect(1,0,2,16,P.w2);t.vl(1,0,16,P.w3);t.rect(0,0,4,3,P.w3);t.rect(0,12,4,3,P.w3);t.hl(0,0,4,P.w4);t.hl(0,12,4,P.w4);return O(t)}
function picket(){const t=new Img(16,12);t.rect(0,6,16,2,P.w3);for(let x=0;x<16;x+=4){t.rect(x+1,1,2,11,P.c1);t.vl(x+2,1,11,P.c0);t.px(x+1,0,P.c1)}return O(t)}
function stoneWall(){const t=new Img(16,9,P.s1);[[0,0,6],[7,0,9],[0,3,4],[5,3,6],[12,3,4],[0,6,7],[8,6,8]].forEach(([x,y,w])=>{t.rect(x,y,w-1,2,P.s2);t.hl(x,y,w-1,P.s3)});t.hl(0,8,16,P.s0);return O(t)}
function ropeFence(){const t=new Img(16,10);[1,13].forEach(x=>{t.rect(x,1,2,9,P.w2);t.vl(x,1,9,P.w3);t.px(x,0,P.w3)});for(let x=3;x<13;x++)t.px(x,2+Math.round(Math.sin((x-3)/9*Math.PI)*2),P.t1);return O(t)}
function gateDoubleFarm(){const t=new Img(20,12);[0,18].forEach(x=>{t.rect(x,0,2,12,P.w2);t.vl(x,0,12,P.w3)});t.rect(2,3,16,2,P.w4);t.rect(2,8,16,2,P.w3);for(let i=0;i<6;i++){t.px(3+i*2,4+i,P.w2);t.px(4+i*2,4+i,P.w2)}t.vl(10,3,7,P.w1);return O(t)}
// ---------- signs & banners
function signpost(){const t=new Img(18,24);t.rect(8,4,2,20,P.w2);t.vl(8,4,20,P.w3);t.rect(1,3,14,5,P.w3);t.hl(1,3,14,P.w4);t.px(15,4,P.w3);t.px(16,5,P.w3);t.px(15,6,P.w3);t.rect(4,10,13,5,P.w3);t.hl(4,10,13,P.w4);t.px(3,11,P.w3);t.px(2,12,P.w3);t.px(3,13,P.w3);t.hl(3,5,8,P.w1);t.hl(6,12,8,P.w1);t.rect(7,22,4,2,P.w1);return O(t)}
function lampPost(){const t=new Img(9,26);t.rect(3,8,3,18,P.i1);t.vl(3,8,18,P.i2);t.rect(1,24,7,2,P.i1);t.rect(1,1,7,7,P.i1);t.rect(2,2,5,5,P.e3);t.rect(3,3,3,3,'fff2b0');t.hl(0,0,9,P.i2);t.px(4,0,P.i3);return O(t)}
function banner(ramp,emName){const R=RAMP[ramp].map(k=>P[k]);const t=new Img(12,28);t.rect(0,2,2,26,P.w1);t.vl(0,2,26,P.w3);t.rect(0,0,2,2,P.y2);t.rect(2,3,10,1,P.w3);t.rect(3,4,8,15,R[1]);t.vl(3,4,15,R[2]);t.vl(10,4,15,R[0]);t.hl(3,4,8,R[2]);t.px(3,19,R[1]);t.px(4,19,R[1]);t.px(5,20,R[1]);t.px(9,19,R[1]);t.px(10,19,R[1]);t.px(8,20,R[1]);
 emb(t,emName,3,8,R[3]||P.c1,P.c1,R[0]);t.rect(0,26,3,2,P.w1);return O(t)}
function welcomeSign(){const t=new Img(18,22);t.rect(3,10,2,12,P.w2);t.rect(13,10,2,12,P.w2);t.rect(0,1,18,11,P.w2);t.rect(1,2,16,9,P.w3);t.hl(1,2,16,P.w4);emb(t,'leaf',5,3,P.v2,P.g4,P.w1);t.hl(13,5,2,P.w1);t.hl(13,7,2,P.w1);t.hl(2,5,2,P.w1);return O(t)}
// ---------- notice boards
function boardBase(w,h){const t=new Img(w,h);t.rect(2,6,3,h-6,P.w2);t.rect(w-5,6,3,h-6,P.w2);t.vl(2,6,h-6,P.w3);t.vl(w-5,6,h-6,P.w3);return t}
function questBoard(){const t=boardBase(26,26);t.rect(0,0,26,3,P.t1);t.hl(0,0,26,P.t2);t.hl(1,3,24,P.t0);t.rect(1,4,24,15,P.w1);t.rect(2,5,22,13,P.w2);
 [[3,6,6,7],[10,5,6,8],[17,6,6,6],[4,14,5,3],[12,14,7,3]].forEach(([x,y,w,h],i)=>{t.rect(x,y,w,h,P.c1);t.vl(x+w-1,y,h,P.c0);for(let j=y+2;j<y+h-1;j+=2)t.hl(x+1,j,w-3,P.c0);t.px(x+(w>>1),y,i%2?P.b2:P.r1)});
 t.rect(20,14,4,4,P.b2);t.px(21,15,P.b3);return O(t)}
function wardenBoard(){const t=boardBase(30,30);t.rect(1,3,28,19,P.i0);t.rect(2,4,26,17,P.w1);t.rect(3,5,24,15,P.w2);for(let y=8;y<20;y+=4)t.hl(3,y,24,P.w1);
 [[1,3],[27,3],[1,20],[27,20]].forEach(([x,y])=>{t.rect(x,y,2,2,P.i2);t.px(x,y,P.i3)});t.rect(5,7,11,11,P.c1);t.frame(5,7,11,11,P.c0);t.bits(['r.....','.r..r.','..rr..','...r..','..r.r.','.r..rX'],7,9,{r:P.r1,X:P.ol});
 t.rect(18,7,7,5,P.c1);t.hl(19,9,5,P.c0);t.rect(18,13,7,5,P.c1);t.hl(19,15,5,P.c0);t.rect(11,0,9,7,P.i1);emb(t,'shield',12,0,P.a2,P.e3,P.a0);
 [0,26].forEach(x=>{t.rect(x+1,22,2,3,P.i1);t.rect(x,19,4,3,P.i1);t.px(x+1,17,P.e2);t.px(x+2,17,P.e3);t.px(x+1,18,P.e1);t.px(x+2,18,P.e2);t.px(x+2,16,P.e3)});return O(t)}
function mapBoard(){const t=boardBase(26,26);t.rect(0,1,26,18,P.w1);t.rect(1,2,24,16,P.w3);t.rect(2,3,22,14,P.c1);t.rect(3,4,8,5,P.g3);t.rect(13,10,7,6,P.g3);t.rect(4,11,5,4,P.d3);
 for(let x=2;x<24;x++)t.px(x,9+Math.round(Math.sin(x/3)*1.5),P.h1);t.bits(['r.r','.r.','r.r'],16,4,{r:P.r1});t.px(6,6,P.b2);t.px(7,13,P.y1);emb(t,'compass',17,10,P.w1,P.q2,P.r1);t.rect(11,0,4,2,P.q2);return O(t)}
// ---------- shop
function stall(){const t=new Img(48,38);[1,44].forEach(x=>{t.rect(x,8,3,30,P.w2);t.vl(x,8,30,P.w3)});t.rect(2,22,44,16,P.w2);for(let x=2;x<46;x+=5)t.vl(x,24,14,P.w1);t.rect(1,20,46,3,P.w4);t.hl(1,20,46,'d8bc88');
 for(let x=0;x<48;x++){const st=Math.floor(x/6)%2;const c=st?P.c1:P.r1;t.vl(x,0,9,c);if(!st)t.px(x,0,P.r2);if(x%6===2||x%6===3)t.px(x,9,c)}t.hl(0,8,48,P.r0);
 [[4,P.r1],[7,P.r2],[5,P.r1]].forEach(([x,c],i)=>{t.rect(x,15+(i%2)+(i>1?-2:0),3,3,c);t.px(x,15+(i%2),P.c1)});t.rect(13,14,3,6,P.b2);t.px(14,13,P.i3);t.rect(17,15,3,5,P.q2);t.px(18,14,P.i3);t.rect(21,16,3,4,P.r2);t.px(22,15,P.i3);
 t.rect(27,16,7,4,P.t1);t.hl(27,16,7,P.t2);t.rect(36,16,8,4,P.w3);t.rect(37,14,2,2,P.y2);t.rect(40,14,2,2,P.y2);t.px(41,13,P.y3);
 t.rect(31,25,9,9,P.w3);emb(t,'coin',32,26,P.y1,P.y2,P.y0);return O(t)}
function potionShelf(){const t=new Img(16,22);t.rect(0,0,16,22,P.w1);t.rect(1,1,14,20,P.w2);[6,13,20].forEach(y=>t.hl(1,y,14,P.w3));[[2,2,P.r1],[6,2,P.b2],[10,3,P.q2],[2,9,P.q2],[7,9,P.y2],[11,8,P.r2],[3,16,P.p2],[8,16,P.b2]].forEach(([x,y,c])=>{t.rect(x,y+1,3,4-(y%2),c);t.px(x+1,y,P.i3);t.px(x,y+1,P.c1)});return O(t)}
function appleCrate(){const t=new Img(16,12);t.rect(0,3,16,9,P.w2);t.hl(0,3,16,P.w3);t.hl(0,7,16,P.w1);t.vl(5,4,8,P.w1);t.vl(10,4,8,P.w1);for(let i=0;i<5;i++){t.rect(1+i*3,i%2,3,3,i%3?P.r1:P.g3);t.px(1+i*3,i%2,P.c1)}return O(t)}
function hangSign(e,a,b,o){const t=new Img(12,14);t.vl(3,0,3,P.i2);t.vl(8,0,3,P.i2);t.rect(0,3,12,11,P.w2);t.rect(1,4,10,9,P.w3);emb(t,e,2,5,a,b,o);return O(t)}
// ---------- blacksmith
function forge(){const t=new Img(34,36);t.rect(20,0,9,14,P.s1);for(let y=1;y<14;y+=3)t.hl(20,y,9,P.s0);t.rect(19,0,11,2,P.s0);t.rect(21,0,7,1,'3a3634');
 t.rect(0,12,34,24,P.s1);for(let r=0;r<6;r++){let x=(r%2)*3-3;while(x<34){t.rect(x+1,15+r*4-2,5,3,P.s2);t.hl(x+1,15+r*4-2,5,P.s3);x+=6}}t.rect(0,12,34,2,P.s0);t.hl(0,12,34,P.s3);
 t.rect(9,20,16,12,'2a1c18');t.rect(10,22,14,10,P.e0);t.rect(11,25,12,7,P.e1);t.rect(13,27,8,5,P.e2);t.rect(15,29,4,3,P.e3);t.hl(9,19,16,P.s0);t.vl(8,20,12,P.s0);t.vl(25,20,12,P.s0);
 t.rect(0,30,7,6,P.w2);t.hl(0,30,7,P.w3);t.rect(1,31,5,4,P.k1);return O(t)}
function smoke(){const t=new Img(12,14);t.ell(6,10,4,3,'8a8894a0');t.ell(5,5,3,3,'a8a6b080');t.ell(8,2,2,2,'c0bec860');return t}
function anvil(){const t=new Img(18,12);t.rect(0,0,15,4,P.i2);t.hl(0,0,15,P.i3);t.rect(15,1,3,2,P.i2);t.rect(4,4,7,3,P.i1);t.rect(2,7,11,2,P.i1);t.rect(1,9,13,3,P.w1);t.hl(1,9,13,P.w2);return O(t)}
function weaponRack(wood=false){const t=new Img(22,22);t.rect(0,4,2,18,P.w2);t.rect(20,4,2,18,P.w2);t.rect(0,4,22,2,P.w3);t.rect(0,16,22,2,P.w2);const bl=wood?P.w4:P.i3,bd=wood?P.w3:P.i2;
 [4,9,14].forEach(x=>{t.rect(x,0,2,13,bl);t.vl(x+1,0,13,bd);t.rect(x-1,12,4,1,P.y1);t.rect(x,13,2,3,P.w1)});return O(t)}
function quench(){const t=new Img(13,15);t.rect(0,2,13,13,P.w2);t.hl(0,6,13,P.i1);t.hl(0,11,13,P.i1);t.vl(2,2,13,P.w3);t.ell(6.5,2.5,6.5,2.5,P.w1);t.ell(6.5,2.5,5,1.6,P.h1);t.px(4,2,P.h3);return O(t)}
function coal(){const t=new Img(16,9);t.ell(8,5,8,4,'2a2a30');[[4,4],[8,3],[11,5],[6,6]].forEach(([x,y])=>t.px(x,y,P.i1));t.px(9,5,P.e1);t.rect(0,7,16,2,P.w1);return O(t)}
function grind(){const t=new Img(16,14);t.ell(8,6,6,6,P.s2);t.ell(8,6,4,4,P.s1);t.rect(7,5,2,2,P.w1);t.rect(1,11,14,3,P.w2);t.vl(2,6,6,P.w2);t.vl(13,6,6,P.w2);return O(t)}
// ---------- containers
function crate(){const t=new Img(14,14,P.w2);t.frame(0,0,14,14,P.w1);t.hl(1,1,12,P.w3);for(let i=1;i<13;i++){t.px(i,i,P.w3);t.px(13-i,i,P.w3)}t.px(1,1,P.w4);return O(t)}
function crateStack(){const t=new Img(22,26);const c=crate();t.blit(c,6,0);t.blit(c,0,10);t.blit(c,7,10);return t}
function barrel(open=false){const t=new Img(12,15);t.rect(0,2,12,13,P.w2);t.vl(1,2,13,P.w3);t.vl(10,2,13,P.w1);t.hl(0,6,12,P.i1);t.hl(0,11,12,P.i1);t.ell(6,2.5,6,2.5,P.w3);if(open){t.ell(6,2.5,4.5,1.5,P.h1);t.px(4,2,P.h3)}else{t.hl(2,2,8,P.w4)}return O(t)}
function sack(c1=P.c1,c0=P.c0){const t=new Img(12,13);t.ell(6,8,6,5,c1);t.ell(7,9,4,3.5,c0);t.ell(5,7,3,3,c1);t.rect(4,1,4,3,c1);t.hl(4,3,4,P.t0);t.px(3,0,c1);t.px(8,0,c1);return O(t)}
function sackPile(){const t=new Img(26,17);const s=sack(),g=sack(P.t2,P.t1);t.blit(s,0,3);t.blit(g,12,3);t.blit(s,6,0);return t}
function ledgerDesk(){const t=new Img(18,13);t.rect(0,2,18,4,P.w3);t.hl(0,2,18,P.w4);t.rect(1,6,2,7,P.w2);t.rect(15,6,2,7,P.w2);t.rect(4,0,8,3,P.c1);t.vl(8,0,3,P.c0);t.rect(13,0,2,3,P.ol);t.px(14,0,P.c1);return O(t)}
function shed(){const t=new Img(50,42);t.rect(1,14,48,28,P.w2);for(let x=1;x<49;x+=4)t.vl(x,14,28,P.w1);t.hl(1,14,48,P.w3);
 for(let y=0;y<15;y++){const ins=Math.max(0,4-y);t.hl(ins,y,50-ins*2,y%3===0?P.t2:P.t1)}t.hl(0,14,50,P.t0);t.hl(4,0,42,P.t3);for(let x=3;x<47;x+=5)t.vl(x,4,8,P.t0);
 t.rect(15,22,20,20,P.w0);t.rect(16,23,18,19,'1e1612');t.rect(18,32,8,8,P.w2);t.frame(18,32,8,8,P.w1);t.rect(27,35,6,6,P.c1);t.ell(30,35,3,1.5,P.c1);
 t.rect(11,22,4,20,P.w3);t.vl(11,22,20,P.w4);t.rect(35,22,4,20,P.w3);t.vl(38,22,20,P.w1);t.rect(20,15,10,7,P.w3);emb(t,'crate',21,15,P.w1,P.w4,P.w0);return O(t)}
// ---------- farm
function hay(){const t=new Img(16,12,P.t2);t.rect(0,0,16,3,P.t3);for(let x=1;x<16;x+=3)t.vl(x,3,9,P.t1);t.hl(0,6,16,P.t0);t.hl(0,11,16,P.t0);t.px(3,0,P.y3);return O(t)}
function pumpkin(){const t=new Img(11,9);t.ell(5.5,5,5.5,4,P.u0);t.vl(3,2,6,P.u1);t.vl(7,2,6,P.u1);t.vl(5,2,6,'a84a20');t.rect(5,0,2,2,P.v1);t.px(7,0,P.g3);return O(t)}
function wheat(){const t=new Img(12,15);[[1,4],[4,1],[7,3],[10,2]].forEach(([x,y])=>{t.vl(x,y+4,15-y-4,P.t1);t.rect(x-1,y,3,5,P.y2);t.px(x,y,P.y3);t.px(x-1,y+2,P.t1)});return O(t)}
function scarecrow(){const t=new Img(18,30);t.rect(8,6,2,24,P.w2);t.rect(0,10,18,2,P.w2);t.rect(5,9,8,11,P.b1);t.vl(5,9,11,P.b2);t.rect(7,12,4,3,P.r1);t.rect(0,9,3,4,P.t2);t.rect(15,9,3,4,P.t2);t.rect(6,20,6,3,P.t2);t.rect(6,2,6,6,P.c0);t.px(7,4,P.ol);t.px(10,4,P.ol);t.hl(8,6,2,P.ol);t.rect(4,1,10,2,P.t1);t.rect(6,0,6,1,P.t0);return O(t)}
function trough(){const t=new Img(22,11);t.rect(0,2,22,7,P.w2);t.hl(0,2,22,P.w3);t.rect(2,3,18,3,P.h1);t.hl(3,3,6,P.h3);t.rect(1,9,3,2,P.w1);t.rect(18,9,3,2,P.w1);return O(t)}
function tool(){const t=new Img(12,22);t.vl(5,0,18,P.w3);t.vl(6,0,18,P.w2);t.rect(1,17,10,2,P.i2);for(let x=1;x<11;x+=2)t.vl(x,19,3,P.i2);return O(t)}
// ---------- resource
function oreCart(){const t=new Img(26,18);t.rect(1,5,24,9,P.w2);t.hl(1,5,24,P.w3);t.vl(1,5,9,P.i1);t.vl(24,5,9,P.i1);t.hl(1,9,24,P.i1);[[3,1,P.s1],[8,0,P.q2],[13,1,P.s2],[18,2,P.q3],[11,3,P.s1]].forEach(([x,y,c])=>{t.rect(x,y,5,5,c);t.px(x,y,P.s3)});t.px(9,1,P.q3);
 [5,19].forEach(x=>{t.ell(x+1,15,3,3,P.i1);t.rect(x,14,2,2,P.i3)});return O(t)}
function logPile(){const t=new Img(24,15);[[0,6],[8,6],[16,6],[4,0],[12,0]].forEach(([x,y])=>{t.ell(x+4,y+4.5,4,4.5,P.k1);t.ell(x+4,y+4.5,2.5,3,P.k2);t.px(x+4,y+4,P.k1);t.vl(x,y+2,5,P.k0)});return O(t)}
function oreRock(){const t=new Img(20,15);t.ell(10,9,10,6,P.s1);t.ell(8,7,7,5,P.s2);t.hl(4,3,8,P.s3);[[12,5],[5,9],[14,9]].forEach(([x,y])=>{t.rect(x,y,2,3,P.q2);t.px(x,y,P.q3);t.px(x+2,y+1,P.q1)});t.hl(1,14,18,P.s0);return O(t)}
function axeStump(){const t=new Img(16,14);t.rect(1,6,14,8,P.k0);t.ell(8,6,7,3,P.k1);t.ell(8,6,4,1.5,P.k2);t.vl(9,0,7,P.w3);t.rect(5,0,4,3,P.i2);t.px(5,0,P.i3);return O(t)}
function crystal(){const t=new Img(14,16);t.rect(5,1,4,14,P.p2);t.vl(5,1,14,P.p3);t.rect(1,6,3,9,P.p1);t.rect(10,4,3,11,P.p1);t.vl(10,4,11,P.p2);t.px(6,0,P.p3);t.px(2,5,P.p2);t.px(11,3,P.p2);return O(t)}
// ---------- training
function dummy(){const t=new Img(16,26);t.rect(7,10,2,16,P.w2);t.rect(1,11,14,2,P.w2);t.rect(4,9,8,10,P.t2);t.vl(4,9,10,P.t3);t.hl(4,13,8,P.t0);t.hl(4,16,8,P.t0);t.rect(5,2,6,7,P.c0);t.hl(5,2,6,P.c1);t.px(6,5,P.ol);t.px(9,5,P.ol);t.rect(4,1,8,2,P.r1);t.rect(5,24,6,2,P.w1);return O(t)}
function target(){const t=new Img(16,22);t.vl(2,8,14,P.w2);t.vl(13,8,14,P.w2);t.vl(8,10,12,P.w2);t.ell(8,8,8,8,P.c1);t.ell(8,8,6,6,P.r1);t.ell(8,8,4,4,P.c1);t.ell(8,8,2,2,P.r1);t.vl(10,4,4,P.w4);return O(t)}
function sandbag(){const t=new Img(14,24);t.rect(0,0,14,2,P.w2);t.vl(7,0,4,P.t1);t.ell(7,13,6,9,P.c0);t.ell(6,12,4,7,P.c1);t.hl(1,10,12,P.t0);t.hl(1,16,12,P.t0);return O(t)}
// ---------- landmarks
function entranceArch(){const t=new Img(52,38);[1,45].forEach(x=>{t.rect(x,8,6,30,P.w2);t.vl(x,8,30,P.w3);t.vl(x+5,8,30,P.w1);t.rect(x-1,30,8,8,P.s1);for(let y=32;y<38;y+=3)t.hl(x-1,y,8,P.s0);t.hl(x-1,30,8,P.s3)});
 t.rect(0,6,52,6,P.w2);t.hl(0,6,52,P.w3);t.hl(0,11,52,P.w1);for(let x=0;x<52;x++){const y=Math.max(0,3-Math.min(x,51-x));t.vl(x,y,6-y,x%4?P.t1:P.t2)}t.hl(2,0,48,P.t3);
 t.vl(18,12,4,P.i2);t.vl(33,12,4,P.i2);t.rect(15,16,22,10,P.w3);t.frame(15,16,22,10,P.w1);emb(t,'leaf',23,17,P.v2,P.g4,P.w1);t.hl(17,21,4,P.w1);t.hl(31,21,4,P.w1);
 [9,41].forEach(x=>{t.vl(x+1,12,3,P.i2);t.rect(x,15,3,4,P.i1);t.px(x+1,16,P.e3);t.px(x+1,17,P.e2)});return O(t)}
function well(){const t=new Img(30,32);[3,25].forEach(x=>{t.rect(x,6,2,18,P.w2);t.vl(x,6,18,P.w3)});for(let x=0;x<30;x++){const y=Math.max(0,4-Math.min(x,29-x));t.vl(x,y,8-y,x%3?P.r1:P.r2)}t.hl(0,8,30,P.r0);t.hl(3,0,24,P.r2);
 t.hl(5,12,20,P.w1);t.rect(13,13,4,4,P.w3);t.ell(15,25,13,6.5,P.s1);t.ell(15,23,13,6,P.s2);t.ell(15,23,10,4,P.s0);t.ell(15,23,9,3.2,P.h0);t.hl(11,22,5,P.h2);for(let x=4;x<27;x+=5)t.vl(x,26,5,P.s0);return O(t)}
function waystone(){const t=new Img(16,30);t.rect(3,4,10,22,P.s1);t.vl(3,4,22,P.s2);t.vl(12,4,22,P.s0);t.rect(4,1,8,3,P.s1);t.hl(5,0,6,P.s2);t.rect(1,24,14,6,P.s0);t.hl(1,24,14,P.s2);t.bits(['..a..','.aba.','a.b.a','.aba.','..a..','..a..','.a.a.','a...a'],5,8,{a:P.q2,b:P.q3});return O(t)}
function gateArch(ramp,emName,locked=false){const R=RAMP[ramp].map(k=>P[k]);const t=new Img(26,34);[1,21].forEach(x=>{t.rect(x,7,4,27,P.w2);t.vl(x,7,27,P.w3);t.vl(x+3,7,27,P.w1)});t.rect(0,6,26,5,P.w2);t.hl(0,6,26,P.w3);t.hl(0,10,26,P.w1);
 for(let x=0;x<26;x++){const y=Math.max(0,3-Math.min(x,25-x));t.vl(x,y,6-y,x%3?R[1]:R[2])}t.hl(2,0,22,R[2]);t.rect(8,8,10,10,R[0]);t.rect(9,9,8,8,R[1]);emb(t,emName,9,9,R[3]||P.c1,P.c1,R[0]);
 [0,22].forEach(x=>{t.rect(x+1,12,3,8,R[1]);t.vl(x+1,12,8,R[2]);t.px(x+2,20,R[1])});
 if(locked){t.rect(5,20,16,3,P.w1);t.rect(5,26,16,3,P.w1);for(let x=5;x<21;x+=2){t.px(x,24,P.i2);t.px(x+1,25,P.i2)}t.rect(11,22,4,5,P.i2);t.rect(12,23,2,2,P.ol)}return O(t)}
function brazier(){const t=new Img(12,18);t.rect(5,8,2,10,P.i1);t.rect(2,16,8,2,P.i1);t.rect(0,5,12,4,P.i1);t.hl(0,5,12,P.i2);t.rect(2,2,8,3,P.e1);t.rect(3,0,6,3,P.e2);t.rect(5,0,2,2,P.e3);return O(t)}
function bench(){const t=new Img(22,10);t.rect(0,2,22,3,P.w3);t.hl(0,2,22,P.w4);t.rect(0,0,22,2,P.w2);t.rect(2,5,2,5,P.w1);t.rect(18,5,2,5,P.w1);return O(t)}
function planter(){const t=new Img(16,12);t.rect(0,5,16,7,P.w2);t.hl(0,5,16,P.w3);t.rect(1,1,14,5,P.g1);[[2,1,P.r2],[6,0,P.y2],[10,1,P.c1],[13,2,P.b3],[4,3,P.y2]].forEach(([x,y,c])=>{t.px(x,y,c);t.px(x+1,y,c)});return O(t)}
function bush(){const t=new Img(20,14);t.ell(10,8,10,6,P.g1);t.ell(8,6,6,4,P.g2);t.ell(13,7,4,3,P.g2);t.hl(5,3,5,P.g4);t.px(12,5,P.g3);t.hl(2,13,16,P.g0);return O(t)}
function villager(body,hair='3a2620',acc=null){const t=new Img(12,19);t.rect(3,1,6,6,P.sk);t.rect(3,0,6,2,hair);t.vl(3,2,2,hair);t.vl(8,2,2,hair);t.px(4,4,P.ol);t.px(7,4,P.ol);t.rect(2,7,8,8,body);t.rect(3,15,2,4,P.w1);t.rect(7,15,2,4,P.w1);t.rect(1,8,1,5,body);t.rect(10,8,1,5,body);if(acc)t.hl(2,11,8,acc);return O(t)}
module.exports={P,RAMP,EM,emb,tCobble,tAsh,tPlank,tTilled,tSand,tStone,tBoss,tFlowers,tPathEdgeDemo,fenceRail,fenceRailV,picket,stoneWall,ropeFence,gateDoubleFarm,signpost,lampPost,banner,welcomeSign,questBoard,wardenBoard,mapBoard,stall,potionShelf,appleCrate,hangSign,forge,smoke,anvil,weaponRack,quench,coal,grind,crate,crateStack,barrel,sack,sackPile,ledgerDesk,shed,hay,pumpkin,wheat,scarecrow,trough,tool,oreCart,logPile,oreRock,axeStump,crystal,dummy,target,sandbag,entranceArch,well,waystone,gateArch,brazier,bench,planter,bush,villager};
