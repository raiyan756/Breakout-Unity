using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Shrine(Transform root,float end,int leg){
        var b=new CoastalMesh(root,2286+leg);
        foreach(var r in root.GetComponentsInChildren<MeshRenderer>())
            if(r.name=="Obelisk"||r.name=="Plinth"||r.name=="Lintel")r.sharedMaterial=CoastalMesh.Mat("stone");
        for(int s=-1;s<=1;s+=2)for(int j=0;j<end+8;j+=14){
            float x=s*9.7f;
            for(int k=0;k<4;k++)b.Box("paint",new(x,.75f+k*1.04f,j),new(1.45f,.093f,1.45f),k%2==0?0xeeaa46:0x604736);
            b.Box("stone",new(x,4.9f,j),new(1.48f,.63f,1.42f),0xddb67b);
            b.Crown(new(x,5.11f,j),1.84f,12);
            for(int k=0;k<4;k++){
                float z=j+2+k*3;
                b.Boulder(new(x+s*1.9f,0,z),new(1.87f,b.Rand(1,3.9f),2.27f),0xb6b476);
                b.Crown(new(x+s*.78f,.38f,z),1.47f,13);
            }
            if(leg!=2)b.Palm(x+s*3,.12f,j+4.62f,8,-s*3);
            for(int i=0;i<3;i++){
                var v=new Vector3(x-s*.73f,4.71f,j+.35f*i-.34f);
                b.Beam(v,v+Vector3.down*b.Rand(1.13f,2.9f),.061f,0x437b38);
            }
        }
        b.Finish();
    }
}
