using UnityEngine;

internal static partial class IslandRoutes {
    internal static void Rooftops(Transform root,float end,int leg){
        var b=new CoastalMesh(root,2159+leg);
        foreach(var tower in root.GetComponentsInChildren<MeshRenderer>()){
            if(tower.name!="Tower")continue;
            var p=tower.transform.localPosition;
            float h=tower.transform.localScale.y-.4f;
            for(float y=.55f;y<h-.2f;y+=.86f){
                for(int k=-2;k<=2;k++){
                    b.Box("paint",new(p.x+k*1.28f,y,p.z-3.52f),new(.93f,.41f,.07f),k%2==0?0x6cb7d8:0xffcc7c);
                    for(int s=-1;s<=1;s+=2)b.Box("paint",new(p.x+s*3.52f,y,p.z+k*1.28f),new(.07f,.41f,.96f),0x6aabc1);
                }
            }
            for(int s=-1;s<=1;s+=2)b.Box("paint",new(p.x+s*3.27f,h+.09f,p.z),new(.12f,.044f,6.58f),0xffc13f);
        }
        for(int s=-1;s<=1;s+=2)for(int j=0;j<end+26;j+=16){
            float x=s*b.Rand(18,23);
            if(leg==2){
                b.Boulder(new(x,0,j),new(6,b.Rand(6,14),10),0x85b5b3);
                b.Palm(x-s*4,.2f,j+6,7,-s*2);
            }else{
                float h=b.Rand(5,15);
                b.Box("plaster",new(x,h*.5f,j),new(7,h,9),0x6c95a9);
                for(int k=1;k<h;k+=2)b.Box("paint",new(x-s*3.55f,k,j),new(.16f,.86f,7.7f),0x285777);
                b.Box("paint",new(x,h,j),new(7.43f,.23f,9.41f),0xa4c3cc);
                b.Beam(new(x,h,j),new(x,h+2,j),.14f,0x304253);
            }
        }
        b.Finish();
    }
}
