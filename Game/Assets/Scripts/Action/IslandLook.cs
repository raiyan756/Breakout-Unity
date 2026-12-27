using UnityEngine;
using static CoastalMesh;

internal static class IslandLook {
    static readonly int[] plaster={0xffcb92,0xffe2ae,0xe99473,0x91d3c8,0xfddcbb};
    internal static void Light(DhakaMissionOne c){
        int n=c.CurrentMission;
        var sun=RenderSettings.sun;
        if(sun!=null)sun.transform.rotation=Quaternion.Euler(n==1?44:46,-44,0);
        if(n!=1&&n!=3&&n!=4)return;
        Color sky=Tint(n==4?0x9adbc1:n==3?0x8eddf2:0xffdda7);
        RenderSettings.fog=true;RenderSettings.fogColor=sky;
        RenderSettings.fogStartDistance=n==4?13:19;RenderSettings.fogEndDistance=n==4?56:78;
        c.game.view.backgroundColor=sky;
        if(sun!=null){sun.color=Tint(n==4?0xfff3cd:0xffebc8);sun.intensity=n==4?1.23f:1.14f;
            sun.shadowStrength=.84f;}
    }
    internal static void City(Transform market,Transform structures){
        // Dress the existing solids, so shop entrances and the market route retain their footprints.
        foreach(var r in structures.GetComponentsInChildren<MeshRenderer>(true)){
            string name=r.name;
            if(r.GetComponentInParent<BreakoutOccluder>()!=null&&r.sharedMaterial!=null&&r.sharedMaterial.HasProperty("_BaseColor"))
                r.sharedMaterial=Solid(r.sharedMaterial.GetColor("_BaseColor"));
            if(name=="Limestone paving")r.sharedMaterial=Mat("paving");
            if(name=="Terracotta roof")r.sharedMaterial=Mat("tile");
            if(name=="Roof tile ridge")r.enabled=false;
            if(name=="Cream stucco facade"||name=="Market block"||name=="Gate side wall")r.sharedMaterial=Mat("plaster");
            if(name=="Low entry barrier")r.sharedMaterial=Mat("brick");
        }
        var b=new CoastalMesh(market);
        b.Box("brick",new(0,1.95f,27.46f),new(12.96f,3.88f,.13f));
        for(int k=-1;k<=1;k++){
            float x=k*4.18f;
            b.Box("paint",new(x,1.48f,27.31f),new(3.16f,2.96f,.18f),0x204052);
            for(int j=-1;j<=1;j++)b.Box("paint",new(x+.98f*j,1.45f,27.18f),new(.88f,2.77f,.12f),k==0?0x1b6f76:0x4f8584);
            for(int j=-1;j<=1;j+=2)b.Box("plaster",new(x+j*1.86f,2,27.2f),new(.36f,4,.49f),0xffdfbb);
            for(int j=-3;j<=3;j++)b.Box("paint",new(x+j*.54f,3.14f,26.68f),new(.54f,.15f,1.48f),j%2==0?0xfff1cb:k==0?0x0b8e96:0xd2472b,-13);
        }
        b.Box("plaster",new(0,4.18f,27.23f),new(13.3f,.45f,.66f));
        b.Box("plaster",new(.7f,6.36f,36),new(10,3.16f,9),0xffcc8b);
        b.Box("tile",new(.7f,8,36),new(10.6f,.48f,9.5f));
        for(int j=-1;j<3;j++)b.Box("paint",new(j*2.44f-.46f,6.6f,31.47f),new(1.35f,1.74f,.14f),0x21616a);
        b.Finish(true);
        for(int s=-1;s<=1;s+=2){
            for(int block=0;block<4;block++){
                b=new CoastalMesh(structures,222+block*2+s);
                for(int i=block*3;i<block*3+3;i++){
                    float z=6+i*12;
                    float wall=i<2?8:19;
                    float x=wall*s;
                    float height=4.4f+(i%3)*.45f;
                    int levels=(s==1?i:i+1)%2+1;
                    for(int u=0;u<levels;u++){
                        float y=height+1.6f+u*3.12f;
                        b.Box("plaster",new(x+s*4.08f,y,z),new(8,3.2f,10),plaster[(i+u+s+2)%5]);
                        b.Box("paint",new(x+s*4,y-1.5f,z),new(8.38f,.21f,10.28f),0xf2d5aa);
                        for(int k=-1;k<=1;k++)Window(b,x,y,z+k*3,s);
                    }
                    b.Box("tile",new(x+s*4,height+levels*3.12f,z),new(8.85f,.39f,10.76f));
                    b.Box("sand",new(x-s*1.37f,.055f,z),new(2.74f,.12f,11.96f));
                    for(int k=0;k<12;k++)b.Box("plaster",new(x-s*2.74f,.075f,z-5.5f+k),new(.22f,.17f,.96f),0xffead3);
                    for(int k=-1;k<=1;k+=2){
                        float p=z+k*3;
                        b.Box("cedar",new(x-s*.71f,.46f,p),new(1.23f,.87f,1.44f),0xe9b987);
                        for(int j=-1;j<=1;j++)b.Box("paint",new(x-s*1.34f,.45f+j*.28f,p),new(.06f,.055f,1.43f),0x7f5135);
                        for(int j=0;j<13;j++){
                            Vector3 t=new(x-s*b.Rand(.32f,1.13f),b.Rand(.97f,1.1f),p+b.Rand(-.54f,.54f));
                            b.Boulder(t,new(.16f,.17f,.16f),j%3==0?0xe44d22:k>0?0x9aba37:0xffb428,"paint");
                        }
                    }
                    if(i<2){
                        for(int j=-1;j<=1;j++){
                            float p=z+j*3;
                            b.Box("wood",new(x-s*.125f,1.54f,p),new(.25f,2.69f,2.73f),0x84573e);
                            b.Box("paint",new(x-s*.286f,1.5f,p),new(.12f,2.45f,2.53f),i==1?0x18515c:0x245462);
                            for(int a=-1;a<=1;a++){
                                b.Box("paint",new(x-s*.362f,1.47f,p+1.11f*a),new(.085f,2.33f,.061f),0xf1bb7a);
                                b.Box("paint",new(x-s*.362f,1.56f+a*.93f,p),new(.082f,.067f,2.43f),0xf1bb7a);
                            }
                        }
                        for(int a=-8;a<=8;a++){
                            int tone=a%2==0?0xfff4c9:s<0?0xc34f2f:0x058c8e;
                            b.Box("paint",new(x-s*1.03f,3.03f,z+a*.532f),new(2.33f,.113f,.535f),tone,0,0,s*14);
                            b.Box("paint",new(x-s*2.16f,2.66f,z+a*.532f),new(.088f,.24f,.535f),tone);
                        }
                    }
                    b.Palm(x-s*.62f,0,z+4.61f,b.Rand(5.5f,8.1f),-s*1.5f);
                    b.Crown(new(x-s*.66f,.1f,z+4.64f),1.14f,11);
                }
                b.Finish(true);
            }
        }
        var bunting=new CoastalMesh(structures);
        for(int i=0;i<3;i++){
            float z=15+i*4.3f;
            Vector3 Pin(float x)=>new Vector3(x,5.95f+.019f*x*x,z+Mathf.Sin(i*4)*x*.34f);
            for(int j=-9;j<9;j++){
                var a=Pin(j);var t=Pin(j+1);
                bunting.Beam(a,t,.025f,0x57493c);
                var mid=(a+t)*.5f-Vector3.up*.61f;
                bunting.Quad("paint",a,mid,mid,Vector3.Lerp(a,t,.76f),new[]{0x079999,0xe65335,0xffbd42,0xfdefca}[(j+i+12)%4]);
            }
        }
        for(int k=-1;k<=1;k+=2){
            bunting.Box("paint",new(-1.5f+1.9f*k,.58f,11.165f),new(.35f,.58f,.058f),0xffd445,0,0,-24);
        }
        bunting.Box("paint",new(-1.5f,.92f,11.5f),new(5.05f,.045f,.68f),0xf8dcaf);
        bunting.Finish(true);
    }
    static void Window(CoastalMesh b,float x,float y,float z,int s){
        b.Box("paint",new(x,y,z),new(.18f,2.25f,1.48f),0xffebbf);
        b.Box("paint",new(x-s*.1f,y,z),new(.19f,1.96f,1.19f),0x223e54);
        for(int j=-1;j<=1;j+=2){
            b.Box("paint",new(x-s*.16f,y,z+j*.93f),new(.17f,2,.52f),0x267675);
            for(int v=-3;v<=3;v++)b.Box("paint",new(x-s*.26f,y+v*.23f,z+j*.93f),new(.075f,.066f,.49f),0x4d9387);
        }
        b.Box("cedar",new(x-s*.44f,y-1,z),new(.92f,.18f,2.6f));
        b.Box("paint",new(x-s*.85f,y-.27f,z),new(.07f,.09f,2.6f),0x31363b);
        for(int j=-4;j<=4;j++)b.Box("paint",new(x-s*.85f,y-.61f,z+j*.31f),new(.05f,.76f,.05f),0x283944);
        b.Crown(new(x-s*.61f,y-.8f,z+.89f),.61f,8);
    }
}
