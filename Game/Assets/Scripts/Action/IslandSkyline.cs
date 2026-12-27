using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Skyline(Transform root,float end,int leg){
        var b=new CoastalMesh(root,1143+leg);
        for(int j=0;j<16;j++){
            int s=j%2==0?1:-1,z=j*6-7;
            float x=s*(15+j%3),h=5+j%4;
            for(int u=-4;u<=4;u++){
                b.Box("paint",new(x-s*3.625f,2.2f,z+u*1.025f),new(.18f,4.82f,.083f),0x20324b);
                if((u+j)%4==0)b.Box("paint",new(x-s*3.623f,1.72f,z+u*1.025f+.49f),new(.095f,.47f,.78f),0xffd299);
            }
            b.Box("paint",new(x,h+.05f,z),new(7.4f,.21f,10.8f),0x354658);
            b.Box("plaster",new(x,h+.8f,z-2),new(3.2f,1.51f,3.22f),0x8096ac);
            for(int u=0;u<6;u++)b.Box("paint",new(x-1.64f*s,h+.38f+u*.14f,z-2),new(.08f,.064f,2.32f),0x293351);
            b.Beam(new(x,h,z+1),new(x,h+3,z+1),.074f,0x223549);
            b.Boulder(new(x,h+3,z+1),new(.13f,.25f,.13f),0xff6547,"paint");
            if(leg==0||leg==2){b.Palm(s*12.1f,0,z+5.53f,5.68f,-1.25f*s);b.Crown(new(s*11.8f,0,z+5.52f),1.4f,9);}
        }
        b.Finish();
    }
}
