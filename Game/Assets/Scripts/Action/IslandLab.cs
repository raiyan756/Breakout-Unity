using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Lab(Transform root,float end,int leg){
        var b=new CoastalMesh(root,1016+leg);
        for(int s=-1;s<=1;s+=2)for(int j=-6;j<end+14;j+=8){
            float x=10.72f*s;
            b.Box("paint",new(x,1.49f,j-3.75f),new(.63f,3.12f,.46f),0x273d56);
            for(int k=-2;k<=2;k++)b.Box("paint",new(x,1.7f,j+k*1.19f),new(.14f,1.48f,.093f),0x24445c);
            for(int k=0;k<2;k++){
                float y=.355f+k*.352f;
                b.Beam(new(x-s*.19f,y,j-4),new(x-s*.19f,y,j+4),.15f,k==0?0xa5c1cb:0xf9944c,"paint",9);
                for(int u=-1;u<=1;u+=2)b.Beam(new(x-s*.19f,y,j+2*u),new(x-s*.19f,y,j+2*u+.18f),.212f,0x254158);
            }
            b.Box("paint",new(x,2.57f,j),new(.49f,.19f,6.52f),0x1b3545);
            b.Box("paint",new(x-s*.26f,2.58f,j),new(.05f,.087f,5.43f),leg==2?0xffc274:0x7affe1);
            for(int k=0;k<7;k++)b.Box("paint",new(x,3.1f,j-1.52f+k*.53f),new(1,.1f,.31f),0x526a76);
            b.Box("paint",new(x-s*.42f,1.57f,j-3.77f),new(.22f,.71f,.29f),0xe9a452);
        }
        b.Finish();
    }
}
