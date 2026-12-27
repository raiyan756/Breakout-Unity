using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Ward(Transform root,float end,int leg){
        var b=new CoastalMesh(root,2032+leg);
        for(int s=-1;s<=1;s+=2)for(int j=0;j<end+4;j+=8){
            float x=s*10.47f;
            if(leg==2){
                b.Box("wood",new(x,.16f,j),new(1.24f,.32f,7.94f));
                for(int k=0;k<4;k++)b.Box("paint",new(x,.81f,j+k*2-3),new(.12f,1.33f,.12f),0xffc853);
                b.Box("paint",new(x,1.45f,j),new(.14f,.16f,8),0x30394e);
                continue;
            }
            b.Box("plaster",new(x,1.6f,j),new(.57f,3.2f,7.98f),0x93bcb8);
            b.Box("paint",new(x-s*.3f,.81f,j),new(.09f,.18f,8),0x387380);
            b.Box("paint",new(x-s*.32f,1.91f,j+2),new(.12f,1.34f,3.3f),0x2b4659);
            for(int i=-1;i<=1;i++)b.Box("paint",new(x-s*.41f,1.91f,j+2+i),new(.142f,1.27f,.83f),i==0?0x568394:0x7bc3c4);
            b.Box("paint",new(x-s*.33f,1.23f,j-1.67f),new(.13f,2.46f,2.19f),0x36475d);
            for(int i=-1;i<=1;i+=2)b.Box("paint",new(x-s*.45f,1.52f,j-1.67f+i*.51f),new(.07f,.71f,.56f),0x85a5b6);
            if(j%16==0)b.Crown(new(x,.08f,j+3.84f),1.25f,9);
        }
        b.Finish();
    }
}
