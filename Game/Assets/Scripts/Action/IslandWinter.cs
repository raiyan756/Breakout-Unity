using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Winter(Transform root,float end,int leg){
        var b=new CoastalMesh(root,1524+leg);
        foreach(var r in root.GetComponentsInChildren<MeshRenderer>()){
            if(r.name!="Cabin")continue;
            var p=r.transform.localPosition;float x=p.x,z=p.z;
            r.sharedMaterial=CoastalMesh.Mat("wood");
            for(int s=-1;s<=1;s+=2){
                b.Box("paint",new(x+s*1.01f,3.55f,z),new(2.48f,.27f,5.75f),0xe7f6ff,0,0,-s*23);
                b.Box("bark",new(x+s*1.49f,1.31f,z-2.52f),new(.23f,2.74f,.22f));
                b.Box("wood",new(x+s*1.73f,1.33f,z),new(.09f,2.53f,1.46f),0x873a24);
            }
            b.Box("brick",new(x+.85f,3.89f,z+1),new(.61f,1.82f,.73f));
            b.Box("paint",new(x,1.33f,z-2.69f),new(.072f,1.19f,.083f),0x472d2b);
        }
        for(int s=-1;s<=1;s+=2)for(int j=-3;j<end+25;j+=7){
            var p=new Vector3(s*b.Rand(13.8f,17),-.35f,j);
            b.Boulder(p,new(3,b.Rand(1,3),4),0xc8e4ff,"paint");
            for(int k=0;k<4;k++){
                var at=p+Vector3.up*(.82f+k*1.34f);
                b.Beam(at,at+Vector3.up*3,2.36f-.37f*k,0x234d64,"paint",9,.02f);
                b.Beam(at+Vector3.up*.38f,at+Vector3.up*3.25f,2.15f-.39f*k,0xe5f8ff,"paint",9,.02f);
            }
        }
        b.Finish();
    }
}
