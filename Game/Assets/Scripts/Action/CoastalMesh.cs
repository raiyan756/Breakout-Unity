using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Bake scenery into small per-material chunks. Decorative mesh data never enters physics.
internal sealed class CoastalMesh {
    static readonly Dictionary<string,Material> mats=new();
    static readonly Dictionary<string,Texture2D> textures=new();
    internal static Texture2D Tile(string name){
        if(!textures.TryGetValue(name,out var t)||t==null){
            t=Resources.Load<Texture2D>("Preview3D/"+name);
            if(t!=null){t.wrapMode=TextureWrapMode.Repeat;t.anisoLevel=4;textures[name]=t;}
        }
        return t;
    }
    internal static Color32 Tint(int rgb)=>new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
    internal static Material Mat(string id){
        if(mats.TryGetValue(id,out var cached)&&cached!=null)return cached;
        var m=new Material(Resources.Load<Shader>("Preview3D/Coast")){name="Coast "+id};
        var (key,w,h,gain)=id switch{
            "stone"=>("rock_face",3f,3f,1.58f),
            "paving"=>("cobblestone_floor_08",3.4f,3.4f,1.38f),
            "wood"=>("wooden_planks",3f,2f,1.52f),
            "cedar"=>("wood_table_001",2.8f,1.4f,1.84f),
            "bark"=>("bark_brown_01",1.8f,2.8f,1.24f),
            "tile"=>("roof_tiles",3f,3f,1.34f),
            "plaster"=>("plastered_wall_02",4f,4f,1.65f),
            "brick"=>("red_brick",3.2f,3.2f,1.36f),
            "bank"=>("aerial_grass_rock",7f,7f,1.4f),
            "sand"=>("coast_sand_rocks_02",4f,4f,1.32f),
            _=>("",1f,1f,1f)
        };
        if(key!="")m.SetTexture("_BaseMap",Tile(key));
        m.SetVector("_Tile",new Vector4(w,h,0,0));m.SetFloat("_Gain",gain);
        m.SetFloat("_Foliage",id=="leaf"?1:0);mats[id]=m;return m;
    }
    internal static Material Solid(Color color){
        var key="solid-"+ColorUtility.ToHtmlStringRGB(color);
        if(!mats.TryGetValue(key,out var m)||m==null){
            m=new Material(Mat("paint")){name=key};
            m.SetColor("_BaseColor",color);mats[key]=m;
        }
        return m;
    }
    sealed class Section {
        internal readonly List<Vector3> p=new();
        internal readonly List<Vector2> u=new();
        internal readonly List<Color32> c=new();
        internal readonly List<int> f=new();
    }
    readonly Dictionary<string,Section> layers=new();
    readonly Transform root;
    readonly System.Random rng;
    internal CoastalMesh(Transform root,int seed=42){this.root=root;rng=new System.Random(seed);}
    internal float Rand(float a,float b)=>Mathf.Lerp(a,b,(float)rng.NextDouble());
    internal void Quad(string id,Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,int end=0){
        if(!layers.TryGetValue(id,out var layer)){layer=new Section();layers.Add(id,layer);}
        int k=layer.p.Count;
        layer.p.Add(a);layer.p.Add(b);layer.p.Add(c);layer.p.Add(d);
        var col=Tint(tint);var tip=end==0?col:Tint(end);
        layer.c.Add(col);layer.c.Add(tip);layer.c.Add(tip);layer.c.Add(col);
        layer.u.Add(Vector2.zero);layer.u.Add(Vector2.up);layer.u.Add(Vector2.one);layer.u.Add(Vector2.right);
        layer.f.Add(k);layer.f.Add(k+1);layer.f.Add(k+2);
        layer.f.Add(k);layer.f.Add(k+2);layer.f.Add(k+3);
    }
    internal void Box(string id,Vector3 p,Vector3 s,int color=0xffffff,float pitch=0,float yaw=0,float roll=0){
        var q=Quaternion.Euler(pitch,yaw,roll);
        Vector3 a=q*Vector3.right*(s.x*.5f),b=q*Vector3.up*(s.y*.5f),d=q*Vector3.forward*(s.z*.5f);
        Quad(id,p-a-b-d,p-a+b-d,p+a+b-d,p+a-b-d,color);
        Quad(id,p+a-b+d,p+a+b+d,p-a+b+d,p-a-b+d,color);
        Quad(id,p+a-b-d,p+a+b-d,p+a+b+d,p+a-b+d,color);
        Quad(id,p-a-b+d,p-a+b+d,p-a+b-d,p-a-b-d,color);
        Quad(id,p-a+b-d,p-a+b+d,p+a+b+d,p+a+b-d,color);
        Quad(id,p-a-b+d,p-a-b-d,p+a-b-d,p+a-b+d,color);
    }
    internal void Beam(Vector3 a,Vector3 b,float radius,int color,string tex="paint",int sides=7,float tip=1){
        Vector3 face=(b-a).normalized;
        var axis=Vector3.Cross(face,Mathf.Abs(face.y)>.9f?Vector3.forward:Vector3.up).normalized;
        var side=Vector3.Cross(face,axis);
        Vector3 last=axis*radius;
        for(int k=1;k<=sides;k++){
            float f=k*6.283185f/sides;
            var next=(Mathf.Cos(f)*axis+Mathf.Sin(f)*side)*radius;
            Quad(tex,a+next,b+next*tip,b+last*tip,a+last,color);
            if(radius>.12f){Quad(tex,b,b+last*tip,b+next*tip,b,color);Quad(tex,a,a+next,a+last,a,color);}
            last=next;
        }
    }
    internal void Boulder(Vector3 pos,Vector3 scale,int tone=0xdfddcb,string texture="stone"){
        const int n=8;float heading=Rand(0,6);
        Vector3 Ring(int i,int j){
            float a=heading+i*Mathf.PI*2/n+j*.18f;
            float r=(j==0?.91f:j==1?1:j==2?.73f:.32f)*(.95f+.1f*Mathf.Sin(4*i+j));
            return pos+Vector3.Scale(scale,new Vector3(r*Mathf.Cos(a),j==0?-.57f:j==1?.08f:j==2?.61f+.1f*Mathf.Sin(i*2):.88f,r*Mathf.Sin(a)));
        }
        for(int i=0;i<n;i++){
            for(int j=0;j<3;j++)Quad(texture,Ring(i,j),Ring(i,j+1),Ring((i+1)%n,j+1),Ring((i+1)%n,j),tone);
            Quad(texture,Ring(i,3),pos+Vector3.up*(scale.y*.88f),pos+Vector3.up*(scale.y*.88f),Ring((i+1)%n,3),tone);
        }
    }
    internal void Crown(Vector3 origin,float scale,int count,bool palm=false){
        for(int i=0;i<count;i++){
            float a=i*2.4f+Rand(-.23f,.23f),len=Rand(.7f,1.19f)*scale;
            var d=new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));
            var side=new Vector3(d.z,0,-d.x);
            float up=Rand(.4f,1.45f),fall=palm?.85f:.44f;
            Vector3 Leaf(float t)=>origin+d*(len*t)+Vector3.up*len*(t*up-t*t*fall);
            int shade=i%3==0?0x176349:i%3==1?0x337f3a:0x538d36;
            int bright=i%3==0?0x66a634:i%3==1?0xaac94c:0x88ba4b;
            int pieces=palm?9:3;
            for(int j=0;j<pieces;j++){
                float t=j/(float)pieces,u=(j+1)/(float)pieces;
                float w=Mathf.Sin(.02f+Mathf.PI*t)*len*(palm?.16f:.14f);
                float v=Mathf.Sin(.02f+Mathf.PI*u)*len*(palm?.16f:.14f);
                for(int s=-1;s<=1;s+=2){
                    Vector3 l=Leaf(t),r=Leaf(u);
                    var edge=(s*side+d*(palm?.62f:.16f)-Vector3.up*.38f);
                    Quad("leaf",l,r,r+edge*v,l+edge*w*(palm?.72f:1),j==0?0x104839:shade,j==pieces-1?bright:shade);
                }
            }
            if(palm)for(int j=0;j<3;j++)Beam(Leaf(j/3f),Leaf((j+1)/3f),.024f,0x9baf46,"paint",3);
        }
    }
    internal void Palm(float x,float y,float z,float h,float lean){
        var p=new Vector3(x,y,z);
        Vector3 Stem(float t)=>p+new Vector3(lean*t*t,h*t,.43f*Mathf.Sin(t*2));
        for(int i=0;i<6;i++)Beam(Stem(i/6f),Stem((i+1)/6f),.24f-i*.022f,0xffdfb6,"bark",7,.87f);
        Crown(Stem(1),h*.45f,12,true);
    }
    internal void Finish(bool keepReadable=false){
        foreach(var pair in layers){
            var data=pair.Value;
            var m=new Mesh{name="Coastal "+pair.Key};
            if(data.p.Count>65000)m.indexFormat=IndexFormat.UInt32;
            m.SetVertices(data.p);m.SetColors(data.c);m.SetUVs(0,data.u);m.SetTriangles(data.f,0);
            m.RecalculateNormals();m.RecalculateBounds();if(!keepReadable)m.UploadMeshData(true);
            var obj=new GameObject(m.name);obj.transform.SetParent(root,false);
            obj.AddComponent<MeshFilter>().sharedMesh=m;
            var r=obj.AddComponent<MeshRenderer>();r.sharedMaterial=Mat(pair.Key);
            if(pair.Key=="leaf")r.shadowCastingMode=ShadowCastingMode.TwoSided;
            obj.AddComponent<PreviewMeshLife>().owned=m;
        }
        layers.Clear();
    }
}
