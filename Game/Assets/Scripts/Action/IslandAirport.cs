using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Airport(Transform root,float end,int leg){
        var b=new CoastalMesh(root,1270+leg);
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<6;j++){
                float x=15.72f*s,z=10+j*18;
                for(int k=0;k<11;k++)b.Box("paint",new(x,.24f+k*.44f,z),new(.13f,.073f,7.89f),0x415872);
                for(int k=-2;k<=2;k++)b.Box("paint",new(x,5.93f,z+2.2f*k),new(.19f,1.22f,1.96f),0x22577c);
                for(int u=-1;u<=1;u+=2){
                    b.Box("paint",new(x,2.5f,z+4.28f*u),new(.44f,5.18f,.46f),0x36455d);
                    for(int v=0;v<5;v++)b.Box("paint",new(x-s*.24f,.42f+v,z+4.28f*u),new(.06f,.47f,.52f),0xffad42,20);
                }
                b.Palm(x+4*s,0,z+8.6f,7,-s*1.22f);
            }
            for(int j=0;j<18;j++){
                b.Boulder(new(s*b.Rand(42,65),-2,j*20),new(15,b.Rand(7,25),15),0x72988d,"bank");
                b.Box("paint",new(s*8.32f,.038f,109+12*j),new(.46f,.051f,4.6f),0xffe9ae);
            }
        }
        b.Finish(true);
    }
}
