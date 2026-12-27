using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Motorway(Transform root,float end,int leg){
        var b=new CoastalMesh(root,1778+leg);
        for(int s=-1;s<=1;s+=2)for(int j=0;j<end+12;j+=8){
            float x=s*10.04f;
            for(int k=0;k<2;k++){
                b.Beam(new(x,.42f+k*.57f,j-4),new(x,.42f+k*.57f,j+4),.068f,0xdcedef);
                b.Box("paint",new(x-s*.02f,.79f,j+2*k),new(.18f,.48f,.61f),j%16==0?0xffce4e:0xe96032);
            }
            if(leg==2){
                b.Box("paint",new(x+s*.45f,2.48f,j+3),new(.45f,5,.65f),0x678796);
                b.Box("paint",new(x+s*.12f,2.02f,j),new(.26f,.51f,5.82f),0x406479);
                for(int k=-1;k<=1;k++)b.Box("paint",new(x+s*.11f,4.5f,j+1.23f*k),new(.39f,.44f,.81f),0xa0efff);
            }else if(j%16==0){
                b.Beam(new(12*s,0,j),new(12*s,5,j),.12f,0x25415b);
                b.Beam(new(12*s,5,j),new(10*s,5.8f,j),.091f,0x25415b);
                b.Box("paint",new(10*s,5.62f,j),new(1,.24f,.57f),0xffe697);
                b.Palm(s*13.2f,0,j+5,7.87f,-s*1.45f);
            }
            if(j%48==40)b.Finish();
        }
        b.Finish();
    }
}
