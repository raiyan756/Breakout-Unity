using UnityEngine;

public sealed partial class InlandJourney
{
    private Material railBed;
    private void Train()
    {
        int end=Plan.Length;
        var shader=Resources.Load<Shader>("Breakout/RailYard");
        if(shader!=null){
            railBed=new Material(shader);palette[-6]=railBed;railBed.SetFloat("_Zone",Leg);
        }
        Box(world,"Passing tracks",0,-2.06f,end*.5f,76,.2f,end+60,railBed??Paint(0x253959));
        rearCars=EscapeArt.Pivot(world,"Passenger coaches",Vector3.zero);
        for(int j=-1;j<=(Leg==3?5:6);j++){
            int z=j*13+5;
            var car=EscapeArt.Pivot(Leg==2&&j<4?rearCars:world,"Coach",new Vector3(0,0,z));
            bool cab=Leg==3&&j>=5;
            var skin=Paint(cab?0xbf4a33:Leg==1?0x0a8290:Leg==2?0x324a76:0x174e71);
            Box(car,"Body",0,-1.01f,0,6.85f,1.94f,12.23f,skin);
            Box(car,"Roof",0,-.09f,0,6.68f,.21f,12.22f,Paint(cab?0xde6f42:j%2==0?0x88a8bd:0x7397b3));
            if(!cab){
                for(int k=-2;k<=2;k++){
                    Box(car,"Rib",k*1.04f,.031f,0,.051f,.016f,11.73f,Paint(0x657d94));
                    for(int side=-1;side<=1;side+=2)
                        Box(car,"Drain",side*2.62f,.055f,k*2.32f,.17f,.029f,1.83f,Paint(0xaac3cd));
                }
            }
            Box(car,"Coupling",0,-.23f,6.5f,3.6f,.37f,.86f,Paint(0x384c60));
            for(int s=-1;s<=1;s+=2){
                Box(car,"Windows",s*3.44f,-.61f,0,.1f,.68f,10.86f,Paint(0xffc564));
                Box(car,"Door rail",s*3.16f,.13f,0,.13f,.23f,12.14f,skin);
                Box(car,"Safety line",s*2.86f,.046f,0,.073f,.04f,12.09f,Paint(0xffcb77));
                Box(car,"Marker",s*2.92f,.16f,5.69f,.27f,.22f,.31f,Paint(0xff6539));
                for(int k=-1;k<=1;k++)Box(car,"Seam",0,.033f,k*4,5.62f,.027f,.08f,Paint(0x536f8c));
            }
            if(cab||Leg==1||Leg==3&&j>=3)continue;
            float x=j%2==0?2.1f:-2.1f;
            Box(car,"Vent",x,.11f,0,1.08f,.18f,2.2f,Paint(0x334967));
            for(int k=-2;k<=2;k++)Box(car,"Slat",x,.22f,k*.37f,.93f,.05f,.12f,Paint(0x91aac1));
        }
        for(int i=0;i<10;i++){
            float z=i*(end+28)/10f-11;
            for(int s=-1;s<=1;s+=2){
                var pole=EscapeArt.Pivot(world,"Passing signal",new Vector3(s*6.25f,0,z));
                Box(pole,"Post",0,.32f,0,.19f,4.48f,.2f,Paint(0x536785));
                Box(pole,"Arm",-s*.57f,2.47f,0,1.29f,.19f,.22f,Paint(0x57789b));
                Box(pole,"Lamp",-s*1.04f,2.34f,0,.65f,.33f,.46f,Paint(i%3==0?0x50dfed:0xffc462));
                if(Leg==1&&i>=2&&i<=6){
                    // Cutaway tunnel lining keeps the carriage and the signal path visible.
                    Box(pole,"Tunnel lining",s*.91f,1.16f,0,1.1f,6.1f,(end+28)*.101f,Paint(0x374664));
                    Box(pole,"Arch spring",-s*.24f,4,0,2.8f,.56f,.48f,Paint(0x637998)).localRotation=Quaternion.Euler(0,0,-s*36);
                    Box(pole,"Tunnel guide",s*.29f,1.48f,0,.12f,.15f,(end+28)*.1f,Paint(0x76e7ed));
                }
                scenery.Add(pole);
                float x=s<0?-12.4f:15.35f;
                var side=EscapeArt.Pivot(world,"Trackside",new Vector3(x,0,z));
                if(Leg==0||Leg==3){
                    Box(side,"Bridge girder",0,-.38f,0,1.68f,3.6f,2,Paint(0x244064));
                    Box(side,"Truss",0,.35f,3.5f,.49f,.62f,8.2f,Paint(0x38708c)).localRotation=Quaternion.Euler((i%2==0?1:-1)*24,0,0);
                    Box(side,"Pier",0,.5f,0,1.98f,.26f,2.28f,Paint(0x40617b));
                    if(i%2==0){
                        Box(side,"Cross brace",s*1.7f,.4f,2.9f,.37f,.31f,7.1f,Paint(0x426888)).localRotation=Quaternion.Euler(0,s*30,0);
                        Box(side,"Cross brace",s*1.7f,.4f,-2.9f,.37f,.31f,7.1f,Paint(0x426888)).localRotation=Quaternion.Euler(0,-s*30,0);
                    }
                    Box(side,"Light",0,1.5f,0,1.78f,.16f,2.1f,Paint(Leg==3?0xff6651:0x61ceeb));
                }else{
                    float h=2+i*7%5;
                    side.localPosition+=Vector3.right*s*(i%3)*1.45f;
                    Box(side,"Depot",0,h*.5f-2,0,6,h,7.85f,Paint(i%2==0?0x3f5683:0x2e4767));
                    Box(side,"Trim",0,h-1.9f,0,6.26f,.24f,8,Paint(Leg==1?0x3eb7b2:0xcb6848));
                    for(int k=-1;k<=1;k++)
                        Box(side,"Skylight",0,h-1.71f,k*2,3.7f,.19f,.51f,Paint(i%2==0?0xffb45f:0x75adcf));
                    if(i%2==1){
                        Box(side,"Service roof",.6f,h-1.48f,0,2.62f,.92f,6.74f,Paint(0x35436a));
                        for(int j=-1;j<=1;j+=2)
                            EscapeArt.Part(side,"Exhaust",new Vector3(.6f,h-.85f,j*1.7f),new Vector3(1.54f,.44f,1.54f),Paint(0x7897ac),PrimitiveType.Cylinder);
                    }
                }
                if(i%3==0)WorldModels.Place(side,Leg==1?"water-tower":"building-p",new Vector3(s*5.3f,-1.9f,0),
                    Leg==1?new Vector3(3.7f,9,3.7f):new Vector3(6.1f,5.9f,10.6f),s*90,0x607bb8);
                else WorldModels.Place(side,"tree_pineTallA_detailed",new Vector3(s*4.2f,-1.84f,0),new Vector3(2.8f,6.23f,2.8f),i*41,0x43678c);
                scenery.Add(side);
            }
        }
        otherTrain=EscapeArt.Pivot(world,"Oncoming express",new Vector3(10,0,end+28));
        for(int i=0;i<4;i++){
            float z=i*10.6f;
            Box(otherTrain,"Commuter",0,-.74f,z,4.56f,2.35f,10.32f,Paint(0xce483f));
            Box(otherTrain,"Roof",0,.48f,z,4.38f,.16f,9.87f,Paint(0xeab96f));
            Box(otherTrain,"Cooling unit",0,.64f,z,2.35f,.28f,4.37f,Paint(0x617993));
            Box(otherTrain,"Windshield",0,-.18f,z-5.18f,4.11f,.91f,.13f,Paint(0x193949));
        }
        for(int s=-1;s<=1;s+=2)Box(otherTrain,"Headlamp",s*1.5f,-.91f,-5.21f,.53f,.34f,.17f,EscapeArt.Light);
        gantry=EscapeArt.Pivot(world,"Overhead signal",Vector3.zero);
        Box(gantry,"Beam",0,1.91f,0,9.58f,.81f,.72f,Paint(0x3c4656));
        for(int i=-5;i<=5;i++)Box(gantry,"Band",i*.79f,1.91f,0,.43f,.84f,.75f,EscapeArt.Gold)
            .localRotation=Quaternion.Euler(0,0,-17);
        for(int s=-1;s<=1;s+=2){
            Box(gantry,"Support",s*4.58f,.24f,0,.36f,4.51f,.44f,Paint(0x7a8399));
            Box(gantry,"Alarm",s*3.78f,2.47f,0,.58f,.35f,.51f,Paint(0xff4335));
        }
        gantry.gameObject.SetActive(false);
        TrainTasks();
        AnimateExpress(0);
    }

    private void TrainTasks()
    {
        float end=Plan.Length;
        if(Leg==0){
            passToken=EscapeArt.Pivot(world,"Keycard",Vector3.zero);
            Box(passToken,"Card",0,0,0,.94f,.52f,.18f,EscapeArt.Gold);
            Box(passToken,"Stripe",0,.07f,-.1f,.86f,.13f,.05f,Paint(0x253a55));
            passToken.gameObject.SetActive(false);
        }
        if(Leg==1||Leg==2){
            for(int i=0;i<TaskCount;i++){
                var point=Hinge(i)-Origin;point.y=0;
                var parent=Leg==2?rearCars:world;
                var node=EscapeArt.Pivot(parent,Leg==1?"Emergency hatch":"Release lock",point);
                if(Leg==1){
                    Box(node,"Hatch",0,.074f,0,1.91f,.12f,2.18f,Paint(0x233d5c));
                    passengers[i]=Civilian(point.x,point.z);
                    passengers[i].localRotation=Quaternion.Euler(0,180,0);
                    seats[i]=passengers[i].localPosition;
                    lamps[i]=Box(node,"Exit light",0,.17f,-1,1.82f,.18f,.23f,Paint(0xff982f));
                    for(int j=-1;j<=1;j+=2)Box(node,"Rail",j*.92f,.2f,0,.09f,.2f,2.09f,Paint(0xffdf95));
                }else{
                    float toward=-Mathf.Sign(point.x);
                    Box(node,"Plate",0,.14f,0,1.12f,.28f,1.14f,Paint(0x263f53));
                    lamps[i]=Box(node,"Lock light",0,.44f,0,.73f,.34f,.73f,Paint(0xff982f));
                    var dial=EscapeArt.Pivot(node,"Gauge",new Vector3(toward*1.9f,0,1.37f));
                    Box(dial,"Gauge base",0,.096f,0,3.1f,.12f,1.02f,Paint(0x1d304e));
                    Box(dial,"Green zone",0,.168f,0,1.175f,.06f,.92f,Paint(0x15cf74));
                    needles[i]=Box(dial,"Needle",0,.24f,0,.17f,.12f,1.25f,EscapeArt.Light);
                }
            }
        }
        if(Leg==3){
            bridgeEnd=EscapeArt.Pivot(world,"Bridge break",Vector3.forward*(end+30));
            for(int k=-4;k<=4;k++){
                float dz=.36f*Mathf.Sin(k*7);
                Box(bridgeEnd,"Fracture",k*1.21f,-1.6f,dz,1.27f,.77f,.88f,Paint(0x55677a)).localRotation=Quaternion.Euler(12*k,14,4*k);
                Box(bridgeEnd,"End marker",k*1.21f,-1.08f,dz,.76f,.23f,.4f,Paint(0xff5634));
            }
            Block("Cab",0,1.09f,end+4.5f,6.38f,2.2f,4.6f,0x1b4867);
            Block("Windshield",0,1.36f,end+2.1f,5.6f,1.04f,.11f,0x74bccc);
            Block("Roof",0,2.32f,end+4.4f,6.52f,.26f,4.97f,0xf08c41);
            for(int k=-2;k<=2;k++)Block("Cab slots",0,2.5f,end+4.55f+k*.48f,3.85f,.11f,.23f,0xa74d3f);
            for(int s=-1;s<=1;s+=2){
                Block("Beacon",s*2.68f,2.61f,end+2.68f,.46f,.42f,.46f,0xffde57);
                Block("Instrument",s*1.6f,.49f,end+1.4f,.94f,.97f,.78f,0x4f6778);
                Block("Panel",s*1.6f,1,end+1.4f,.69f,.085f,.47f,0x50edbe);
            }
            Block("Pedestal",0,.46f,end+.82f,1.26f,.92f,1.19f,0x25455d);
            brakeArm=EscapeArt.Pivot(world,"Emergency brake",new Vector3(0,.94f,end+.82f));
            Box(brakeArm,"Stem",0,.5f,0,.19f,1,.18f,Paint(0x4a566a));
            Box(brakeArm,"Grip",0,1,0,1.3f,.32f,.33f,Paint(0xff4134));
            brakeArm.localRotation=Quaternion.Euler(32,0,0);
        }else{
            Block("Access panel",Plan.Lane,.095f,end,2.24f,.17f,2.19f,Leg==0?0x1164b5:0x1d475e);
            for(int s=-1;s<=1;s+=2)Block("Exit light",Plan.Lane+s*.99f,.2f,end,.12f,.17f,2,0x47fdbc);
        }
    }
}
