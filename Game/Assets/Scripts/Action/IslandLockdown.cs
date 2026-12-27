using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Lockdown(Transform root,float end,int leg){
        var b=new CoastalMesh(root,1651+leg);
        foreach(var r in root.GetComponentsInChildren<MeshRenderer>())if(r.name=="Prison blocks")r.sharedMaterial=CoastalMesh.Mat("brick");
        for(int s=-1;s<=1;s+=2)for(int j=0;j<end+4;j+=5){
            float x=s*9.83f;
            for(int k=0;k<2;k++){
                b.Box("paint",new(x,.48f+1.84f*k,j),new(.14f,.12f,4.92f),0x233547);
                b.Box("paint",new(x,3.8f+k*.34f,j),new(.05f,.04f,5.1f),0x69788a);
            }
            b.Box("paint",new(x,2.21f,j+2.36f),new(.2f,4.46f,.18f),0x273348);
            b.Box("paint",new(x-s*.123f,1.42f,j+.86f),new(.19f,.51f,.42f),0x293238);
            b.Box("paint",new(x-s*.231f,1.43f,j+.86f),new(.057f,.29f,.24f),0xf49a42);
            if(j%20==0){
                b.Box("brick",new(14*s,3.25f,j),new(4,7,4));
                b.Box("paint",new(14*s,7.28f,j),new(4.84f,1.65f,4.81f),0x468ba4);
                b.Box("paint",new(14*s,8.21f,j),new(5.24f,.31f,5.32f),0x203246);
            }
        }
        b.Finish();
    }
}
