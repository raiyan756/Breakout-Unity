using UnityEngine;
using System.Collections.Generic;

public sealed partial class EclipseCampaign {
    readonly Dictionary<int,Material> paint=new();
    const int Mint=0x36efc3,Gold=0xffbd42,Red=0xf65235,Ink=0x243753,Ivory=0xffedc7,Blue=0x2c87ae;
    static Color ColorOf(int n)=>new Color32((byte)(n>>16),(byte)(n>>8),(byte)n,255);
    Material Mat(int id){
        if(!paint.TryGetValue(id,out var m)){
            m=new Material(EscapeArt.Concrete);m.DisableKeyword("_EMISSION");m.color=ColorOf(id);paint[id]=m;
        }
        return m;
    }
    Transform Part(Transform root,string name,float x,float y,float z,float w,float h,float d,int color,PrimitiveType form=PrimitiveType.Cube,bool solid=false)=>
        EscapeArt.Part(root,name,new Vector3(x,y,z),new Vector3(w,h,d),Mat(color),form,solid);
    Transform Box(string name,float x,float y,float z,float w,float h,float d,int color,bool solid=false)=>Part(world,name,x,y,z,w,h,d,color,PrimitiveType.Cube,solid);
    Transform Group(string name,float x,float y,float z)=>EscapeArt.Pivot(world,name,new Vector3(x,y,z));
    Transform Model(string name,float x,float y,float z,float w,float h,float d,float rot=0,int tint=0xffffff)=>
        WorldModels.Place(world,name,new Vector3(x,y,z),new Vector3(w,h,d),rot,tint);
    void Terrain(){
        bool sea=Travel==Mode.Dive||Travel==Mode.Launch||Travel==Mode.Helicopter;
        int baseTone=N switch{11=>0x917662,12=>0xcee6f5,13=>0x597787,14=>0x375066,15=>0x258d96,16=>0x72677d,17=>0x269ab8,18=>0x958253,19=>0x684657,_=>0x4b6881};
        Sky=ColorOf(N switch{11=>0xffb177,12=>0xc1e3ed,13=>0x516281,14=>0x545589,15=>0x209897,16=>0x576582,17=>0x78d3fa,18=>0xc7ce90,19=>0xfe8854,_=>0xa28499});
        if(Travel==Mode.Dive)Sky=ColorOf(0x2587a5);
        var floor=Box("Ground",0,-.26f,Length*.5f,22,.5f,Length+32,sea?0x269eab:baseTone,true);
        WorldModels.Finish(floor,sea?3:N==12?5:N==14?9:N==18?4:N==19?5:8,sea?0x248c99:baseTone);
        if(Travel==Mode.Helicopter||Travel==Mode.Launch){
            var ocean=Resources.Load<Shader>("Breakout/HarborWater");
            if(ocean!=null){
                var water=new Material(ocean);paint[-7]=water;water.SetFloat("_Live",0);water.SetFloat("_Coastal",1);
                water.SetTexture("_Grain",CoastalMesh.Tile("rock_face"));floor.GetComponent<Renderer>().sharedMaterial=water;
            }
        }
        Box("Horizon",0,-1.6f,Length*.5f,125,1,Length+120,sea?0x158fa4:N==19?0xf35625:baseTone);
        for(int s=-1;s<=1;s+=2){
            var rail=Box("Limit",s*(width+1.1f),1,Length*.5f,1,4,Length+15,Ink,true);
            rail.GetComponent<Renderer>().enabled=false;
            if(!sea)Box("Shoulder",s*(width+.1f),.013f,Length*.5f,.17f,.03f,Length+9,N==12?Blue:Gold);
            for(int k=0;k<Length/8+2;k++){
                float z=k*8-4;int seed=(k*17+s*3+Section*7+20)%11;
                float x=s*(13+seed*.27f);
                if(sea||N==12||N==18||N==19){
                    Model("rock_largeA",x,-.5f,z,6,1+seed*.28f,7,k*31,N==12?0xddeeff:N==19?0x7c4350:0xffffff);
                    if(N!=19&&Travel!=Mode.Dive)Model(N==12?"tree_pineRoundC":N==18||sea?"tree_palmDetailedTall":"tree_detailed_dark",x,1,z,4,5+seed*.35f,4,k*45,N==12?0xcceeff:0xffffff);
                    if(N==18)Model("plant_bushDetailed",s*9.8f,0,z+3,3,1.5f,3,k*61);
                }else{
                    Model(seed%2==0?"building-d":"building-skyscraper-b",x+s*3,-1,z,8,4+seed*.66f,7,90*seed,0xfff4dd);
                    Box("Edge lamp",s*10.6f,1,z,.18f,2,.18f,Ink);
                    Box("Lamp",s*10.6f,2,z,.25f,.59f,.25f,k%2==0?Mint:Gold);
                }
            }
        }
        for(int i=-1;i<=1;i+=2){
            Box("Exit",i*2,.98f,Length,.21f,1.98f,.2f,Mint);
            Box("Cap",i*2,2,Length,.54f,.32f,.6f,Ivory);
        }
        Box("Finish",0,.04f,Length,4,.07f,.48f,Mint);
    }
    Transform Landmark(float x,float z,string action,float height){
        var m=Group(action,x,Mathf.Max(0,height),z);
        Part(m,"Beacon",0,.08f,0,3,.07f,3,Gold,PrimitiveType.Cylinder);
        if(action=="RESCUE"||action=="FREE"||action=="GUIDE"){
            var prefab=Resources.Load<GameObject>("Characters/Player");
            if(prefab!=null){
                var npc=Instantiate(prefab,m,false);npc.transform.localPosition=Vector3.zero;
                npc.transform.localRotation=Quaternion.Euler(0,180,0);
                var a=npc.GetComponentInChildren<Animation>();if(a!=null)a.Play("idle");
            }
            Part(m,"Help",0,2.55f,0,.93f,.23f,.18f,Mint);
            Part(m,"Help",0,2.55f,0,.23f,.91f,.18f,Mint);
        }else{
            Part(m,"Console",0,.6f,0,1.42f,1.2f,1,Ink);
            Part(m,"Screen",0,1.28f,-.18f,1.22f,.25f,.83f,Mint).localRotation=Quaternion.Euler(-15,0,0);
            for(int i=0;i<3;i++)Part(m,"Signal",-.39f+.39f*i,.83f,-.52f,.24f,.16f,.06f,i==0?Gold:Ivory);
        }
        return m;
    }
    Transform Transport(Mode mode,bool enemy){
        var t=Group(mode.ToString(),0,0,0);
        int livery=enemy?Red:mode==Mode.FireTruck?0x05898c:0x0facc4;
        if(mode==Mode.Helicopter){
            Part(t,"Cabin",0,.78f,0,2.65f,2,4.45f,livery,PrimitiveType.Sphere);
            Part(t,"Glass",0,.95f,1.26f,2.32f,1.61f,2.3f,Ink,PrimitiveType.Sphere);
            Part(t,"Tail",0,1,-2.8f,.4f,.48f,4.82f,livery);
            Part(t,"Fin",0,1.48f,-4.8f,.23f,1.52f,.93f,Gold);
            Part(t,"Hub",0,1.9f,0,.28f,1.15f,.28f,Ink);
            var blades=EscapeArt.Pivot(t,"Blades",Vector3.up*2.42f);
            for(int i=0;i<2;i++)Part(blades,"Rotor",0,0,0,7.9f,.12f,.24f,Ink).localRotation=Quaternion.Euler(0,i*90,0);
            if(!enemy)rotor=blades;
            for(int side=-1;side<=1;side+=2){
                Part(t,"Skid",side*.97f,.055f,0,.118f,.13f,3.69f,Ink);
                for(int end=-1;end<=1;end+=2)Part(t,"Strut",side*.94f,.33f,end,.12f,.7f,.12f,Ink);
                Part(t,"Door glass",side*1.231f,1.08f,0,.091f,.62f,1.28f,0x2f526c);
                Part(t,"Door trim",side*1.32f,.69f,0,.08f,.127f,1.67f,Ivory);
            }
            for(int s=-1;s<=1;s+=2){
                Part(t,"Skid",s*1.05f,-.07f,.05f,.13f,.16f,3.67f,Ink);
                for(int k=-1;k<=1;k+=2)
                    Part(t,"Strut",s*.9f,.28f,k*1.13f,.12f,1,.14f,Ivory).localRotation=Quaternion.Euler(0,0,s*27);
                Part(t,"Door window",s*1.15f,1.1f,.05f,.33f,.87f,1.98f,0x285272,PrimitiveType.Sphere);
                Part(t,"Turbine",s*.66f,1.4f,-1.05f,.67f,.66f,1.95f,Ink,PrimitiveType.Sphere);
                Part(t,"Intake",s*.66f,1.41f,-1.83f,.43f,.43f,.33f,0x638797,PrimitiveType.Sphere);
                Part(t,"Tail stripe",0,1,-3.84f+s*.36f,.45f,.53f,.23f,Ivory);
                Part(t,"Stabilizer",s*.65f,1.18f,-4.04f,1.38f,.11f,.63f,livery);
                Part(t,"Rotor tip",s*3.91f,2.42f,0,.36f,.12f,.24f,Gold).SetParent(blades,true);
                Part(t,"Rotor tip",0,2.42f,s*3.91f,.24f,.12f,.36f,Gold).SetParent(blades,true);
            }
            Part(t,"Tail rotor",.18f,1.6f,-4.79f,.13f,1.74f,.17f,Ink).localRotation=Quaternion.Euler(38,0,0);
            Part(t,"Tail rotor",.18f,1.6f,-4.79f,.13f,1.74f,.17f,Ink).localRotation=Quaternion.Euler(-52,0,0);
        }else if(mode==Mode.Dive){
            if(enemy){
                Part(t,"Shark",0,.6f,0,1.45f,1.38f,4.65f,0x43647e,PrimitiveType.Sphere);
                Part(t,"Belly",0,.25f,.26f,1.35f,.78f,3.91f,0xc7e7df,PrimitiveType.Sphere);
                Part(t,"Tail",0,.6f,2.2f,.32f,2.12f,1.08f,0x37586c,PrimitiveType.Sphere);
                Part(t,"Dorsal",0,1.4f,.23f,.24f,1.33f,.74f,0x37586c).localRotation=Quaternion.Euler(32,0,0);
                Part(t,"Fins",0,.56f,0,3.25f,.18f,1.04f,0x4e7486,PrimitiveType.Sphere);
            }else{
                Part(t,"Wetsuit",0,.65f,0,.95f,.78f,2,Ink,PrimitiveType.Sphere);
                Part(t,"Mask",0,.66f,1,.71f,.74f,.74f,Gold,PrimitiveType.Sphere);
                Part(t,"Cylinder",0,1.02f,0,.55f,.56f,1.68f,Ivory,PrimitiveType.Sphere);
                for(int i=-1;i<=1;i+=2){
                    Part(t,"Arm",i*.61f,.61f,.55f,.28f,.28f,1.54f,Ink).localRotation=Quaternion.Euler(0,i*20,0);
                    Part(t,"Flipper",i*.34f,.59f,-1.35f,.39f,.23f,1.63f,Gold);
                }
            }
        }else if(mode==Mode.Cable){
            Part(t,"Gondola",0,1.35f,0,2.78f,2.38f,2.74f,livery);
            Part(t,"Glass",0,1.68f,0,2.84f,.93f,2.81f,Ink);
            Part(t,"Roof",0,2.57f,0,3,.2f,3,Ivory);
            Part(t,"Carrier",0,3.33f,0,.24f,1.47f,.23f,Gold);
            Part(t,"Roller",0,4,0,.5f,.48f,1.74f,Ink);
            for(int s=-1;s<=1;s+=2){
                Part(t,"Door frame",s*.89f,1.56f,-1.45f,.14f,1.93f,.09f,Ivory);
                Part(t,"Light",s*.86f,.62f,-1.39f,.49f,.23f,.14f,Gold);
                Part(t,"Runner",s*1.12f,2.69f,0,.12f,.15f,2.9f,Ink);
            }
        }else if(mode==Mode.Launch){
            WorldModels.Place(t,enemy?"boat-speed-d":"boat-speed-a",new Vector3(0,-.19f,0),new Vector3(2.23f,1.56f,4.54f));
            Part(t,"Pennant",0,1.21f,-.48f,.84f,.14f,.57f,livery);
            for(int side=-1;side<=1;side+=2)
                Part(t,"Wake",side*.94f,.11f,-2.53f,.25f,.1f,1.98f,0xb9f1ed,PrimitiveType.Sphere).localRotation=Quaternion.Euler(0,-side*24,0);
        }else if(mode==Mode.Bike||mode==Mode.Sled){
            Part(t,"Frame",0,.73f,0,.84f,.79f,2.73f,livery,PrimitiveType.Sphere);
            Part(t,"Fairing",0,1.07f,.94f,.97f,.92f,1.37f,livery,PrimitiveType.Sphere);
            Part(t,"Seat",0,1,-.42f,.72f,.31f,1.5f,Ink,PrimitiveType.Sphere);
            Part(t,"Brake light",0,.82f,-1.24f,.47f,.18f,.19f,Red);
            Part(t,"Handlebars",0,1.44f,.71f,1.47f,.1f,.12f,Ink);
            Part(t,"Visor",0,1.55f,1.1f,.92f,.48f,.46f,0x426483,PrimitiveType.Sphere);
            WorldModels.Contact(t,new Vector3(0,.08f,0),1.55f,3.91f);
            for(int i=-1;i<=1;i+=2){
                if(mode==Mode.Bike)Part(t,"Wheel",0,.46f,i*1.2f,.9f,.16f,.9f,Ink,PrimitiveType.Cylinder).localRotation=Quaternion.Euler(0,0,90);
                else Part(t,"Ski",i*.58f,.1f,0,.27f,.24f,3.32f,Gold);
                Part(t,"Sleeve",i*.44f,1.6f,.4f,.32f,.31f,1.07f,livery,PrimitiveType.Sphere).localRotation=Quaternion.Euler(20,i*17,0);
                Part(t,"Exhaust",i*.45f,.62f,-.74f,.19f,.19f,1.2f,0x96abb2);
                Part(t,"Boot",i*.39f,.74f,-.12f,.28f,.85f,.38f,Ink);
            }
            Part(t,"Rider",0,1.49f,0,.8f,.95f,.57f,Ink).localRotation=Quaternion.Euler(23,0,0);
            Part(t,"Helmet",0,2,.31f,.74f,.71f,.77f,enemy?Red:Gold,PrimitiveType.Sphere);
            Part(t,"Mask",0,2,.47f,.76f,.42f,.66f,Ink,PrimitiveType.Sphere);
            Part(t,"Jacket",0,1.44f,-.22f,.59f,.61f,.28f,livery).localRotation=Quaternion.Euler(23,0,0);
            Part(t,"Patch",0,1.51f,-.37f,.39f,.13f,.06f,Ivory);
        }else{
            var truck=WorldModels.Place(t,enemy?"suv":"truck",Vector3.zero,new Vector3(2.35f,2,4.56f));
            if(truck==null)Part(t,"Truck",0,1,0,2.3f,2,4.5f,livery);
            Part(t,"Rack",0,1.99f,0,2.2f,.3f,3.5f,livery);
            if(mode==Mode.FireTruck){
                if(enemy){
                    for(int s=-1;s<=1;s+=2)
                        Part(t,"Hostile chevron",s*.36f,2.27f,0,.33f,.1f,1.18f,Ink).localRotation=Quaternion.Euler(0,s*37,0);
                    Part(t,"Red beacon",0,2.39f,1.26f,1.65f,.26f,.46f,Red);
                }else{
                    Part(t,"Rescue cross",0,2.22f,0,.4f,.12f,1.48f,Ivory);
                    Part(t,"Rescue cross",0,2.23f,0,1.42f,.12f,.4f,Ivory);
                    Part(t,"Emergency bar",0,2.35f,1.39f,1.82f,.28f,.37f,Blue);
                    for(int s=-1;s<=1;s+=2){
                        Part(t,"Rescue lights",s*.61f,2.36f,1.39f,.42f,.3f,.42f,Mint);
                        Part(t,"Side panel",s*1.16f,1.21f,0,.13f,.72f,3.65f,0x0fabb0);
                    }
                }
            }
            if(mode==Mode.Armor){
                Part(t,"Hatch",0,2.34f,0,1.31f,.24f,1.3f,Ink,PrimitiveType.Cylinder);
                for(int s=-1;s<=1;s+=2)Part(t,"Side armor",s*1.18f,1.04f,0,.37f,.81f,3.77f,Ink);
            }
            if(mode!=Mode.FireTruck)for(int j=-1;j<=1;j++)Part(t,"Stripe",j*.66f,2.16f,0,.2f,.08f,3.2f,Ivory);
        }
        return t;
    }
}
