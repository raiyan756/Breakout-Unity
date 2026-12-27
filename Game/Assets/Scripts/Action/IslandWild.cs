using UnityEngine;
using static CoastalMesh;
internal static class IslandWild {
    internal static void Pilot(Transform boat) {
        var b=new CoastalMesh(boat);
        b.Boulder(new(0,1.015f,-.34f),new(.325f,.425f,.241f),0x197d81,"paint");
        b.Boulder(new(0,1.46f,-.265f),new(.212f,.243f,.226f),0xae683e,"paint");
        b.Boulder(new(0,1.55f,-.288f),new(.225f,.212f,.238f),0x482620,"paint");
        b.Boulder(new(0,1.301f,-.32f),new(.285f,.092f,.252f),0xff5318,"paint");
        b.Box("paint",new(0,1,-.58f),new(.42f,.452f,.192f),0xa35527);
        for(int s=-1;s<=1;s+=2){
            b.Beam(new(s*.231f,1.175f,-.4f),new(s*.375f,1,.1f),.098f,0x106266);
            b.Box("paint",new(s*.15f,1.05f,-.685f),new(.058f,.36f,.04f),0x512916);
            float x=s*.45f;
            b.Box("paint",new(x,.482f,-2.17f),new(.445f,.81f,.48f),0x163049,-8);
            b.Box("paint",new(x,.844f,-2.13f),new(.463f,.13f,.51f),0xff6a17,-8);
            b.Box("paint",new(x,.961f,-2.11f),new(.45f,.112f,.488f),0x244b63,-8);
            for(int i=0;i<3;i++)b.Box("paint",new(x,.51f+i*.071f,-2.435f+i*.01f),new(.317f,.029f,.043f),0x6fa5b9);
            b.Beam(new(s*.85f,.62f,-1.64f),new(s*.89f,.86f,.74f),.058f,0xff7b16);
        }
        b.Finish();
    }
    static void Cottage(CoastalMesh b,float x,float y,float z,int side){
        for(int s=-1;s<=1;s+=2){
            for(int a=-1;a<=1;a+=2)b.Beam(new(x+a*2.36f,-.5f,z+s*2.23f),new(x+a*2.36f,y+.1f,z+s*2.23f),.175f,0x986645,"bark");
            b.Box("tile",new(x,y+2.9f,z+s*1.51f),new(6.1f,.18f,3.39f),0xffcab4,s*23);
            b.Box("wood",new(x-side*2.06f,y+1.39f,z+s*1.17f),new(.13f,1.4f,1.21f),0x376165);
            b.Box("paint",new(x+s*.96f,y+1.29f,z-2.53f),new(.95f,1.36f,.11f),0x1c4958);
            for(int a=-1;a<=1;a+=2)b.Box("paint",new(x+s*.96f+a*.61f,y+1.29f,z-2.56f),new(.26f,1.39f,.132f),0x148681);
        }
        b.Box("wood",new(x,y,z),new(5.63f,.33f,5.67f));
        b.Box("plaster",new(x,y+1.34f,z),new(4,2.45f,5),side<0?0xffb779:0xffdfac);
        b.Box("wood",new(x,y+2.455f,z),new(5.88f,.2f,5.66f));
        for(int k=0;k<6;k++)b.Box("wood",new(x,y+2.63f+k*.17f,z),new(4.02f,.187f,4.9f-k*.77f),0xe7ac77);
        for(int j=-2;j<=2;j++)b.Beam(new(x-side*2.62f,y,z+j*1.3f),new(x-side*2.62f,y+.98f,z+j*1.3f),.058f,0x52372b);
        b.Beam(new(x-side*2.62f,y+.98f,z-2.62f),new(x-side*2.62f,y+.98f,z+2.62f),.07f,0x86442a);
    }
    internal static void Dress(Transform root,int leg,int length,bool river){
        bool bridge=!river&&leg==2;
        var b=new CoastalMesh(root,538+leg);
        foreach(var r in root.GetComponentsInChildren<MeshRenderer>(true)){
            var t=r.transform;if(t.parent!=root&&t.parent.name!="Spray")continue;
            Vector3 p=t.localPosition;
            switch(t.name){
                case "Timber pier":case "Jetty":case "Pier freight":r.sharedMaterial=Mat("wood");break;
                case "Shallows":r.sharedMaterial=Mat("sand");break;
                case "Slat":r.sharedMaterial=Mat("wood");break;
                case "Timber":case "Splinter":r.sharedMaterial=Mat("bark");break;
                case "Capstone":case "Ruins":r.sharedMaterial=Mat("stone");break;
                case "Reed bank":r.sharedMaterial=Mat("bank");break;
                case "Boathouse": r.enabled=false; Cottage(b,p.x,.66f,p.z,p.x>0?1:-1); break;
                case "Wash": r.enabled=false;break;
                case "Shoal":r.enabled=false;
                    for(int j=0;j<31;j++){
                        float u=j*.203f;float a=b.Rand(1.44f,2.23f);
                        b.Boulder(new(p.x+Mathf.Sin(u)*a,.048f,p.z+Mathf.Cos(u)*a*.81f),new(.21f,.048f,b.Rand(.11f,.42f)),j%2==1?0xb4f2dc:0x60b8b7,"paint");
                    }
                    b.Boulder(new(p.x,.08f,p.z),new(1.93f,1.27f,1.42f));
                    b.Boulder(new(p.x+.92f,.17f,p.z-.27f),new(.94f,1.66f,.89f),0xffc990);break;
                case "Rock":case "Shutters":case "Roof":if(river)r.enabled=false;break;
                case "Cliff":case "Moss":case "Lip":case "Cascade":case "Foam":case "River rock":case "Wake":case "Riverbank":case "Post":case "Rope":case "Low trunk":case "Band":case "Streak":if(bridge)r.enabled=false;break;
            }
        }
        if(!river){
            for(int j=-3;j<=3;j++){
                float x=j*7;
                b.Boulder(new(x,-1,length+20+b.Rand(0,8)),new(10,b.Rand(11,24),11),0x6e9089,"bank");
                b.Palm(x,0,length+10,b.Rand(6.5f,11),-j);
                b.Crown(new(x,.08f,length+9),5.7f,19,true);
            }
        }
        if(river){
            for(int j=-3;j<=3;j++){
                float h=b.Rand(9,26);
                b.Boulder(new(j*10,-.8f,length+26+b.Rand(0,7)),new(12,h,11),0x78a4ac,"bank");
                b.Boulder(new(j*11,-1,length+19),new(9,b.Rand(3,7),6),0x658b68,"bank");
                b.Palm(j*10,0,length+13,b.Rand(6,10),b.Rand(-3,4));
            }
        }
        if(bridge){
            b.Beam(new(-3.5f,1.68f,26),new(3.5f,1.68f,26),.41f,0xfecf90,"bark",15);
            Cottage(b,9.91f,1.98f,22,1);
            for(int s=-1;s<=1;s+=2){
                b.Beam(new(1.14f*s,1.68f,26),new(1.7f*s,1.68f,26),.428f,0xffbb21,"paint",15);
                for(int j=0;j<8;j++){
                    float z=11+4*j,x=s*2.395f;
                    b.Beam(new(x,-.26f,z),new(x,1.17f,z),.116f,0xcb997a,"bark");
                    for(int k=0;k<4;k++)b.Beam(new(x,.81f+k*.057f,z),new(x,.858f+k*.057f,z),.139f,0xe3b879);
                    if(j<7)for(int u=0;u<2;u++)for(int k=0;k<4;k++){
                        Vector3 At(int i)=>new Vector3(x,.94f-u*.54f-.198f*Mathf.Sin(.7854f*i),z+i);
                        b.Beam(At(k),At(k+1),u==0?.039f:.024f,0xf2c683);
                    }
                }
            }
        }
        b.Finish();
        for(int s=-1;s<=1;s+=2){
            for(int z=-6;z<length+26;z+=6){
                bool wet=bridge&&z>=12&&z<41;
                float x=s*(river?15f:wet?10.25f:9.65f);
                if(wet||river){
                    b.Boulder(new(x+s*4,-.3f,z),new(5.2f,wet?3.61f:1.22f,5.23f),0xadcdb5);
                    for(int j=0;j<4;j++){
                        float rx=x-s*b.Rand(.1f,3.36f),rz=z+b.Rand(-3,3);
                        float rh=b.Rand(.51f,wet?2.8f:1.13f);
                        if(river&&Mathf.Abs(rx)<13)rx=13*s;
                        b.Boulder(new(rx,0,rz),new(1.44f,rh,1.66f),0xc7cfb0);
                        b.Crown(new(rx,rh*.77f,rz),rh*.78f,9);
                    }
                }
                if(!river||z%12!=0)b.Palm(x+s*b.Rand(.3f,2.8f),0,z+3,b.Rand(5.2f,9),-s*b.Rand(1.8f,4.7f));
                if(!wet&&!river){
                    float tx=x+s*b.Rand(1,6);
                    b.Beam(new(tx,-1,z),new(tx-2*s,14,z+2),.79f,0xdeca9e,"bark",9,.52f);
                    b.Crown(new(tx-s*2,10,z),5.25f,14,true);
                    for(int i=0;i<11;i++){
                        float dx=x+s*b.Rand(-2.26f,2.99f);
                        b.Crown(new(dx,0,z+b.Rand(-3,3)),b.Rand(.59f,2.49f),11);
                    }
                }
                if(z%12==0)b.Boulder(new(x+s*13,-1,z),new(9.45f,b.Rand(9,19),10.45f),0x99c7b8,"bank");
                if(z%30==0)b.Finish();
            }
            b.Finish();
        }
    }
}
