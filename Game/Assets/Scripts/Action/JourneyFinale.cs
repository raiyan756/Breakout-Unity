using UnityEngine;

public sealed partial class InlandJourney
{
    private readonly Transform[] panels=new Transform[3];
    private static readonly float[] panelX={4,-5,0};
    private int PanelNear()
    {
        for(int i=0;i<3;i++)if(Near(Point(panelX[i],Plan.Length-10),2.05f))return i;
        return -1;
    }
    private void LinkPanel()
    {
        int i=PanelNear();
        if(i!=links){
            c.Tell(i<links?"Already online":"Find the shorter unlit stack first",1.4f);
            return;
        }
        panels[links].GetComponent<Renderer>().sharedMaterial=Paint(0x41db97);
        links++;G.fx.Sound(EscapeSound.Pickup,Hero.transform.position,.5f);
        c.Tell(links==3?"Power restored":"Relay "+links+" online",1.2f);
    }
    private void Facility()
    {
        int end=Plan.Length;
        LabArt();
        WorldModels.Finish(Block("Lab floor",0,-.24f,end/2,44,.48f,end+38,Leg==3?0x665881:Leg==1?0x407985:0x83a9b0),8,Leg==3?0x655678:Leg==1?0x437687:0x6594a1);
        for(int j=0;j<12;j++){
            int z=j*8-6;
            Block("Expansion joint",0,.015f,z,22,.03f,.09f,0x4c7787);
            for(int s=-1;s<=1;s+=2){
                Block("Lab modules",s*13,1.55f,z,4,3,7.8f,0x356075);
                WorldModels.Place(world,"detail-tank",new Vector3(s*13,3.04f,z),new Vector3(4.9f,1.51f,2.91f),90,0xa3cbdf);
                for(int u=-1;u<=1;u+=2){
                    var pipe=EscapeArt.Part(world,"Return line",new Vector3(s*11.46f,3.4f,z+u*1.6f),
                        new Vector3(.34f,1.49f,.34f),Paint(u==1?0xfa9860:0x70dedb),PrimitiveType.Cylinder);
                    pipe.localRotation=Quaternion.Euler(90,0,0);
                }
                Block("Observation glass",s*10.95f,1.7f,z,.16f,1.35f,5.9f,0x88e5e2);
                Block("Fluorescent strip",s*10.7f,2.85f,z,.2f,.16f,6.8f,0xc7fff3);
                Block("Walkway",s*7,.035f,z,.15f,.04f,7.3f,0xffdf87);
            }
        }
        if(Leg<2){
            for(int j=0;j<3;j++){
                float z=15+j*14;
                var beam=Block("Live sensor",0,.63f,z,21,.21f,.25f,0xff4842);
                var guide=Block("Safe crossing",0,.06f,z,21,.06f,.43f,0x64f596);
                for(int s=-1;s<=1;s+=2)Block("Emitter",s*10,.61f,z,.55f,1.22f,.52f,0xfcb949);
                Mark(Hazard.Laser,beam,11,.52f,guide);
            }
        }
        if(Leg==1)for(int i=0;i<3;i++){
            panels[i]=Block("Power link",panelX[i],.42f,end-10,1.5f,.86f,.8f,0x385875);
            for(int j=0;j<=i;j++)Block("Power level",panelX[i],1+j*.3f,end-10,.87f,.2f,.55f,0xffce67);
        }
        if(Leg==2){
            labWater=Box(world,"Floodwater",0,.28f,end/2,21,.5f,end+10,water??Paint(0x38a8b8));
            Box(world,"Air pocket",-5,.64f,40,4,.13f,4,Paint(0x95fbfd));
            for(int j=0;j<3;j++){
                float s=j%2==0?-1:1;
                Block("Broken pipe",s*6,1,18+j*18,9,2,1.6f,0x4b7883,true);
            }
        }
        if(Leg==3)return;
        Block("Access panel",Plan.Lane,.7f,end+1.4f,1.7f,1.45f,.8f,0x285566);
        Block("Terminal",Plan.Lane,1.47f,end+1.35f,1.45f,.12f,.7f,0x60e5bc);
    }

    private void City()
    {
        int end=Plan.Length;
        CityProps();
        if(Leg==1)SplitTrail(0x677898,21);
        else WorldModels.Finish(Block("City deck",0,-.4f,end/2,23,.8f,end+45,Leg==0?0x62758b:0x47556d),9,Leg==0?0x536785:0x4f5b74);
        for(int i=0;i<16;i++){
            int side=i%2==0?1:-1,z=i*6-7,x=side*(15+i%3);
            float height=5+i%4;
            WorldModels.Place(world,i%3==0?"building-skyscraper-b":i%3==1?"building-skyscraper-d":"building-skyscraper-a",
                new Vector3(x,-6,z),new Vector3(7,height+5,10.77f),180,0x98c7e4);
            if(Leg!=1&&Leg!=3&&i%3!=1)
                WorldModels.Place(world,"traffic-light",new Vector3(side*10.61f,0,z),new Vector3(1.02f,4.42f,.8f),side*90);
            else WorldModels.Place(world,"light-curved",new Vector3(side*10.73f,0,z),new Vector3(.43f,5.33f,1.8f),side*90);
            for(int j=0;j<4;j++)Block("Window ribbon",x-side*3.53f,.62f+j*1.1f,z,.1f,.48f,8.4f,j%3==0?0xfbc679:0x6ad5e9);
            Block("Neon trim",x-side*3.57f,height-1,z,.16f,.18f,10.8f,0xec7d95);
        }
        if(Leg==0||Leg==2){
            for(int j=0;j<4;j++){
                float z=13+j*14;
                Block("Cross street",0,.03f,z,34,.05f,6,0x8491ac);
                var stripe=Block("Traffic stripe",0,.07f,z-3,21,.04f,.24f,0xffb74a);
                var car=Truck(world,true);car.localPosition=new Vector3(0,0,z);car.localRotation=Quaternion.Euler(0,j%2==0?90:-90,0);
                Mark(Hazard.Traffic,car,2.5f,1.52f,stripe);
            }

        }
        if(Leg==3){
            for(int i=0;i<4;i++)Block("Cover",i%2==0?-5:5,1,17+12*i,4,2,1.5f,0x6893a3,true);
            Block("Landing pad",0,.04f,end-8,16,.06f,16,0x617b8f);
            for(int s=-1;s<=1;s+=2)Block("Landing H",s*2,.09f,end-8,.74f,.035f,7,0xffe29c);
            Block("Landing H",0,.09f,end-8,4,.04f,.74f,0xffe29c);
        }
        if(Leg!=2)Rain();
    }
}
