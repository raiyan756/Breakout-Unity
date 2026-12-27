using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Outlands(Transform root,float end,int leg){
        var b=new CoastalMesh(root,889+leg);
        foreach(var r in root.GetComponentsInChildren<MeshRenderer>())
            if(r.name=="Dune basin")r.sharedMaterial=CoastalMesh.Mat("sand");
        for(int s=-1;s<=1;s+=2)for(int j=-8;j<end+40;j+=11){
            float x=b.Rand(19.2f,26)*s,h=b.Rand(3,11);
            b.Boulder(new(x,-1,j),new(6.1f,h,8.6f),0xffb467,"sand");
            if((j+8)%33==0){
                b.Boulder(new(x,-.5f,j),new(5,h+2.2f,5.4f),0xd7815a);
                b.Boulder(new(x,h*.68f,j),new(3.87f,1.9f,4.64f),0xffca92,"sand");
            }
            for(int k=0;k<3;k++){
                float dx=s*b.Rand(13.3f,15.7f),z=j+k*3;
                b.Boulder(new(dx,-.11f,z),new(.68f,b.Rand(.48f,1.33f),1.33f),0xf2ad79);
                b.Crown(new(dx,.02f,z+1),.82f,7);
            }
            if(j%2==0){
                float dx=s*12.48f;
                b.Beam(new(dx,0,j),new(dx,2.31f,j),.086f,0x533b36);
                b.Box("paint",new(dx,1.92f,j),new(1.15f,.83f,.1f),0xffb21d);
                for(int t=-1;t<=1;t+=2)b.Box("paint",new(dx,1.92f+t*.142f,j-.07f),new(.65f,.114f,.045f),0x4b3733,0,0,t*s*29);
            }
            if(j%55==-8||j%55==47)b.Finish();
        }
        b.Finish();
    }
}
