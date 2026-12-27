using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Caldera(Transform root,float end,int leg){
        var b=new CoastalMesh(root,2413+leg);
        for(int s=-1;s<=1;s+=2)for(int j=-6;j<end+23;j+=6){
            float x=b.Rand(13.7f,17)*s,h=b.Rand(1.5f,6.4f);
            b.Boulder(new(x,-.7f,j),new(2.83f,h,4.9f),0x95717c);
            for(int k=0;k<5;k++){
                float height=b.Rand(1,5),z=j+k*1.2f;
                var at=new Vector3(s*b.Rand(11.71f,13),-.6f,z);
                b.Beam(at,at+Vector3.up*height,.83f,0x544159,"stone",6,.92f);
                b.Beam(at+Vector3.up*(height-.26f),at+Vector3.up*(height-.185f),.794f,0xff783d,"paint",6);
                if(leg==2){
                    var a=new Vector3(s*b.Rand(4,9),.052f,z);
                    b.Beam(a,a+new Vector3(-s*b.Rand(1,3),0,1.1f),.038f,0xffc153);
                }
            }
            if(j%36==0)b.Finish();
        }
        b.Finish();
    }
}
