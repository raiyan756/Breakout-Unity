using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Reef(Transform root,float end,int leg){
        var b=new CoastalMesh(root,1905+leg);
        for(int s=-1;s<=1;s+=2)for(int j=-2;j<end+12;j+=6){
            if(leg==2){
                for(int k=0;k<4;k++)b.Box("paint",new(s*9.15f,1.49f,j+k*1.52f),new(.07f,3,.085f),0x182f4c);
                b.Beam(new(s*9.11f,3.26f,j),new(s*9.11f,3.26f,j+6),.18f,0x6cadb8);
                continue;
            }
            float x=s*b.Rand(11.86f,14);
            b.Boulder(new(x,-.26f,j),new(2.01f,1.86f,3),0x74bdb5);
            for(int i=0;i<6;i++){
                var a=new Vector3(x+s*b.Rand(-.39f,1),.53f,j+b.Rand(-2,2));
                var tip=a+new Vector3(b.Rand(-.35f,.35f),b.Rand(1.14f,3.9f),.26f);
                int hue=i%2==0?0xe77266:0xffbc64;
                b.Beam(a,tip,.124f,hue,"paint",6,.49f);
                for(int k=0;k<3;k++){
                    Vector3 point=Vector3.Lerp(a,tip,.41f+k*.16f);
                    b.Beam(point,point+new Vector3(k==1?-.45f:.35f,.63f,b.Rand(-.54f,.54f)),.096f,hue,"paint",6,.33f);
                }
            }
            b.Crown(new(x,.37f,j+2),1.8f,11);
        }
        b.Finish();
    }
}
