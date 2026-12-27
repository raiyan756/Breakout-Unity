using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Express(Transform root,float end,int leg){
        var b=new CoastalMesh(root,762+leg);
        foreach(var t in root.GetComponentsInChildren<Transform>()){
            if(t.name!="Coach")continue;
            var car=new CoastalMesh(t);
            for(int s=-1;s<=1;s+=2){
                car.Beam(new(s*3.29f,.048f,-5.88f),new(s*3.29f,.048f,5.88f),.045f,0xfaad55);
                for(int j=-5;j<6;j+=2){
                    car.Box("paint",new(s*3.45f,-.76f,j),new(.065f,1.02f,1.54f),0x102c42);
                    car.Box("paint",new(s*3.50f,-.73f,j),new(.056f,.76f,1.36f),j%3==0?0xffc67c:0x81b9cc);
                    car.Box("paint",new(s*3.53f,-.73f,j),new(.04f,.79f,.055f),0x1c364a);
                    car.Box("paint",new(s*2.95f,.051f,j),new(.24f,.05f,.093f),0xe9eef0);
                }
            }
            car.Finish();
        }
        for(int s=-1;s<=1;s+=2)for(int j=0;j<end+40;j+=12){
            b.Boulder(new(18*s,-3,j),new(8.25f,b.Rand(4,9),8),0x78999a,"bank");
            for(int k=0;k<3;k++)b.Crown(new(11.9f*s,-1,j+k*3),2.7f,11);
        }
        b.Finish();
    }
}
