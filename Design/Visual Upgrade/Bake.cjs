const fs=require('fs'),packs={"nature-kit":"tree_palmDetailedTall tree_palmDetailedShort tree_pineTallA_detailed tree_pineRoundC tree_oak tree_detailed_dark grass_leafsLarge plant_bushDetailed flower_purpleA grass_large rock_largeA stone_tallB cactus_tall cactus_short tent_detailedOpen log_stackLarge","city-kit-industrial":"water-tower detail-tank chimney-medium solar-panel-landscape building-p","city-kit-commercial":"building-skyscraper-a building-skyscraper-b building-skyscraper-d detail-parasol-a building-d","city-kit-roads":"light-curved traffic-light construction-barrier","car-kit":"truck suv taxi","watercraft-kit":"boat-speed-a boat-speed-d ship-cargo-a buoy-flag boat-tug-a"}
let list=[]
for(let [pack,keys] of Object.entries(packs)) {
 let root=pack+'/Models/OBJ format/',tex=root+'Textures/pixels.bin',img=fs.existsSync(tex)?fs.readFileSync(tex):null
 for(let name of keys.split(' ')){
 let file=root+name, cols={},mt
 for(let line of fs.readFileSync(file+'.mtl','utf8').split(/\r?\n/)){
 let [op,k,...a]=line.trim().split(/\s+/)
 if(op==='newmtl')mt=k
 if(op==='Kd')cols[mt]=[k,...a].map(v=>Math.round(Number(v)*255))
 }
 let v=[null],uv=[null],faces=[],group='',n=0, map=new Map(),points=[],min=[1e5,1e5,1e5],max=min.map(i=>-i),counts={}
 for(let line of fs.readFileSync(file+'.obj','utf8').split(/\r?\n/)){
 let [op,...p]=line.trim().split(/\s+/)
 if(op==='g')group=p[0]
 if(op==='v')v.push(p.slice(0,3).map(Number))
 if(op==='vt')uv.push(p.map(Number))
 if(op==='usemtl')mt=p[0]
 if(op!=='f')continue
 let face=p.map(key=>{
 let id=mt+'/'+key
 if(map.has(id))return map.get(id)
 let [i,j]=key.split('/').map(Number),xyz=v[i],color=cols[mt]
 if(img){
 let w=img.readInt32LE(0),h=img.readInt32LE(4),u=uv[j],x=Math.max(0,Math.min(w-1,Math.floor(w*u[0]))),y=Math.max(0,Math.min(h-1,Math.floor(h*(1-u[1]))))
 let offset=8+4*(y*w+x);color=[img[offset+2],img[offset+1],img[offset]]
 }
 let rgb=color.join('_');counts[rgb]=(counts[rgb]||0)+1
 for(let a=0;a<3;a++){min[a]=Math.min(min[a],xyz[a]);max[a]=Math.max(max[a],xyz[a])}
 let idx=points.length;map.set(id,idx);points.push([...xyz,...color]);return idx})
 for(let k=2;k<face.length;k++)faces.push(face[0],face[k-1],face[k])
 }
 let span=max.map((a,i)=>a-min[i]);console.log(name,span.map(x=>x.toFixed(2)).join(' '),points.length,Object.entries(counts).sort((a,b)=>b[1]-a[1]).slice(0,3).map(p=>p[0]).join(' '))
 if(span.some(x=>x<=0)||!points.length||points.length>65000)throw Error(name)
 let b=Buffer.alloc(1+name.length+8+points.length*10+faces.length*2);let o=b.writeUInt8(name.length);o+=b.write(name,o);o=b.writeUInt32LE(points.length,o);o=b.writeUInt32LE(faces.length,o)
 for(let p of points){
 for(let j=0;j<3;j++)o=b.writeUInt16LE(Math.round((p[j]-min[j])/span[j]*65535),o)
 for(let j=3;j<6;j++)o=b.writeUInt8(p[j],o)
 o=b.writeUInt8(Math.round(255*(.64+.36*Math.min(1,(p[1]-min[1])/span[1]*2.2))),o)
 }
 for(let k of faces)o=b.writeUInt16LE(k,o)
 list.push(b)
 }}
fs.writeFileSync(process.argv[2],Buffer.concat([Buffer.from([list.length]),...list]))
