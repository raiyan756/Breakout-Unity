using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Citadel(Transform root,float end,int leg){
        var b=new CoastalMesh(root,2540+leg);
        for(int s=-1;s<=1;s+=2)for(int j=6;j<end+14;j+=13){
            float x=s*(leg==0||leg==3?11:10);
            if(leg==5){
                b.Boulder(new(19*s,-1,j),new(6,b.Rand(3,9),8),0x639289);
                b.Palm(s*15.55f,0,j+5,7.65f,-s*2.33f);
                continue;
            }
            b.Box("stone",new(x+s*1.72f,2.8f,j),new(2.9f,6.4f,7.36f),0x7896b4);
            for(int k=-2;k<=2;k++){
                b.Box("stone",new(x+s*.73f,6.39f,j+k*1.46f),new(1.21f,.92f,.77f),0x9bb0cc);
                b.Box("paint",new(x-s*.89f,1,j+k*1.41f),new(.17f,.21f,.83f),leg==2?0x40e5f2:0xff7343);
            }
            for(int k=-1;k<=1;k+=2)b.Box("paint",new(x-s*.88f,2.13f,j+3.42f*k),new(.18f,4.35f,.29f),0x384964);
            if(leg==2){
                for(int k=0;k<2;k++)b.Beam(new(x,.43f+k*.46f,j+3.76f),new(x,.43f+k*.46f,j+9.28f),.17f,k==0?0xd47a36:0x45bcdf);
            }else{
                b.Beam(new(x,3,j),new(x,7.98f,j),.078f,0xcddde6);
                b.Quad("paint",new(x,7.98f,j),new(x,6.63f,j),new(x+s*1.82f,6.54f,j+.6f),new(x+s*2.26f,7.77f,j+.78f),0xd83835);
            }
        }
        b.Finish();
    }
}
