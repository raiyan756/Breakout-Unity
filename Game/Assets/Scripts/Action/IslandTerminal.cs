using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Terminal(Transform root,float end,int leg){
        var b=new CoastalMesh(root,1397+leg);
        for(int s=-1;s<=1;s+=2)for(int j=0;j<end;j+=12){
            float x=s*10.69f;
            for(int k=-2;k<=2;k++){
                b.Box("paint",new(x,1.85f,j+k*2.04f),new(.16f,3.76f,.095f),0xc8e8e8);
                b.Box("paint",new(x,2.81f,j+k*2.04f+.94f),new(.18f,.57f,1.69f),0x285973);
                b.Box("paint",new(x,2.4f,j+k*2.04f+.94f),new(.18f,.07f,1.82f),0x86d4ee);
            }
            for(int k=0;k<2;k++)b.Box("paint",new(x,1+k*1.19f,j),new(.25f,.085f,11.28f),0xe8e3de);
            b.Box("paint",new(s*10.37f,.45f,j),new(.52f,.89f,11.38f),0x183549);
            if(leg<2){
                b.Box("paint",new(s*10.3f,3.33f,j),new(.78f,.78f,3.53f),0x232d47);
                for(int i=0;i<3;i++)b.Box("paint",new(s*9.89f,3.34f,j+i*.73f-.72f),new(.04f,.49f,.22f),0xffb727,24);
                b.Crown(new(s*10.3f,.9f,j+4),1.16f,12);
            }else b.Palm(s*13,0,j,7.8f,-1.4f*s);
        }
        b.Finish();
    }
}
