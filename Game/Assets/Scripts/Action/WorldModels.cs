using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Shared Kenney CC0 meshes. Normalized coordinates keep existing game-space footprints.
public static class WorldModels
{
    static readonly Dictionary<string,Mesh> library=new Dictionary<string,Mesh>();
    static readonly Dictionary<int,Material> paints=new Dictionary<int,Material>();
    static Material shadow;
    static bool loaded;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset(){
        library.Clear();paints.Clear();shadow=null;loaded=false;
    }
    static void Load(){
        loaded=true;
        var asset=Resources.Load<TextAsset>("Breakout/WorldModels");
        if(asset==null)return;
        using(var reader=new BinaryReader(new MemoryStream(asset.bytes))){
            int total=reader.ReadByte();
            for(int i=0;i<total;i++){
                string key=reader.ReadString();
                int n=reader.ReadInt32(),indices=reader.ReadInt32();
                var points=new Vector3[n];var colors=new Color32[n];var triangles=new int[indices];
                for(int j=0;j<n;j++){
                    points[j]=new Vector3(reader.ReadUInt16()/65535f-.5f,reader.ReadUInt16()/65535f,reader.ReadUInt16()/65535f-.5f);
                    colors[j]=new Color32(reader.ReadByte(),reader.ReadByte(),reader.ReadByte(),reader.ReadByte());
                }
                for(int j=0;j<indices;j++)triangles[j]=reader.ReadUInt16();
                var mesh=new Mesh{name=key,vertices=points,colors32=colors,triangles=triangles};
                mesh.RecalculateNormals();mesh.RecalculateBounds();mesh.UploadMeshData(true);
                library.Add(key,mesh);
            }
        }
        Resources.UnloadAsset(asset);
    }
    public static void Finish(Transform t,int district,int rgb){
        var shader=Resources.Load<Shader>("Breakout/DistrictSurface");
        if(shader==null)return;
        int key=(district<<24)|rgb;
        if(!paints.TryGetValue(key,out var mat)||mat==null){
            mat=new Material(shader);
            mat.SetFloat("_District",district);
            mat.color=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
            paints[key]=mat;
        }
        t.GetComponent<Renderer>().sharedMaterial=mat;
    }
    public static Material Paint(int color){
        if(paints.TryGetValue(color,out var mat)&&mat!=null)return mat;
        mat=new Material(EscapeArt.Concrete);
        mat.DisableKeyword("_EMISSION");
        mat.color=new Color32((byte)(color>>16),(byte)(color>>8),(byte)color,255);
        paints[color]=mat;
        return mat;
    }
    public static Transform Place(Transform root,string key,Vector3 pos,Vector3 size,float heading=0,int tint=0xffffff){
        if(!loaded)Load();
        if(!library.TryGetValue(key,out var mesh))return null;
        if(!paints.TryGetValue(~tint,out var mat)||mat==null){
            var shader=Resources.Load<Shader>("Breakout/WorldFinish");
            if(shader==null)return null;
            mat=new Material(shader){enableInstancing=true};
            mat.SetColor("_Tint",new Color32((byte)(tint>>16),(byte)(tint>>8),(byte)tint,255));
            paints[~tint]=mat;
        }
        var t=EscapeArt.Pivot(root,key,pos);
        t.localRotation=Quaternion.Euler(0,heading,0);t.localScale=size;
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        var r=t.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=mat;
        if(size.y<1.1f)r.shadowCastingMode=ShadowCastingMode.Off;
        return t;
    }
    public static Transform Contact(Transform root,Vector3 pos,float width,float length){
        if(shadow==null){
            var shader=Resources.Load<Shader>("Breakout/GroundContact");
            if(shader==null)return null;
            shadow=new Material(shader){enableInstancing=true};
        }
        var t=EscapeArt.Part(root,"Soft contact",pos,new Vector3(width,length,1),shadow,PrimitiveType.Quad);
        t.localRotation=Quaternion.Euler(90,0,0);t.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        return t;
    }
}
