const fs=require('fs'),zlib=require('zlib');
function decode(file){const b=fs.readFileSync(file);let p=8,w,h,bd,ct,pal=null,trns=null,idat=[];
while(p<b.length){const len=b.readUInt32BE(p),t=b.toString('ascii',p+4,p+8),d=b.slice(p+8,p+8+len);p+=12+len;
if(t==='IHDR'){w=d.readUInt32BE(0);h=d.readUInt32BE(4);bd=d[8];ct=d[9];if(d[12])throw 'interlaced'}
else if(t==='PLTE')pal=d;else if(t==='tRNS')trns=d;else if(t==='IDAT')idat.push(d);}
if(bd!==8)throw 'bd '+bd;const ch={0:1,2:3,3:1,4:2,6:4}[ct];const raw=zlib.inflateSync(Buffer.concat(idat));const st=w*ch;const out=Buffer.alloc(w*h*4);let prev=Buffer.alloc(st);
for(let y=0;y<h;y++){const f=raw[y*(st+1)];const line=Buffer.from(raw.slice(y*(st+1)+1,(y+1)*(st+1)));
for(let x=0;x<st;x++){const a=x>=ch?line[x-ch]:0,bb=prev[x],c=x>=ch?prev[x-ch]:0;let v=line[x];
if(f===1)v+=a;else if(f===2)v+=bb;else if(f===3)v+=(a+bb)>>1;else if(f===4){const pp=a+bb-c,pa=Math.abs(pp-a),pb=Math.abs(pp-bb),pc=Math.abs(pp-c);v+=(pa<=pb&&pa<=pc)?a:(pb<=pc?bb:c);}line[x]=v&255;}
for(let x=0;x<w;x++){let r,g,b2,al=255;if(ct===6){[r,g,b2,al]=line.slice(x*4,x*4+4)}else if(ct===2){[r,g,b2]=line.slice(x*3,x*3+3)}else if(ct===3){const i=line[x];r=pal[i*3];g=pal[i*3+1];b2=pal[i*3+2];if(trns&&i<trns.length)al=trns[i]}else if(ct===0){r=g=b2=line[x]}else{r=g=b2=line[x*2];al=line[x*2+1]}
out.set([r,g,b2,al],(y*w+x)*4);}prev=line;}return{w,h,data:out};}
const crcT=new Int32Array(256).map((_,n)=>{let c=n;for(let k=0;k<8;k++)c=c&1?0xedb88320^(c>>>1):c>>>1;return c});
function crc(b){let c=-1;for(const x of b)c=crcT[(c^x)&255]^(c>>>8);return (c^-1)>>>0}
function chunk(t,d){const l=Buffer.alloc(4);l.writeUInt32BE(d.length);const td=Buffer.concat([Buffer.from(t),d]);const c=Buffer.alloc(4);c.writeUInt32BE(crc(td));return Buffer.concat([l,td,c])}
function encode(file,w,h,data){const raw=Buffer.alloc((w*4+1)*h);for(let y=0;y<h;y++){raw[y*(w*4+1)]=0;data.copy(raw,y*(w*4+1)+1,y*w*4,(y+1)*w*4)}
const ih=Buffer.alloc(13);ih.writeUInt32BE(w,0);ih.writeUInt32BE(h,4);ih[8]=8;ih[9]=6;fs.writeFileSync(file,Buffer.concat([Buffer.from([137,80,78,71,13,10,26,10]),chunk('IHDR',ih),chunk('IDAT',zlib.deflateSync(raw,{level:9})),chunk('IEND',Buffer.alloc(0))]))}
module.exports={decode,encode};
