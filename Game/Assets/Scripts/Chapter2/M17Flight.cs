using UnityEngine;

public sealed partial class EclipseCampaign {
    partial void RescueFlight(){
        if(Section==0){
            Stage("Coast guard base","Collect the manifest and power the helicopter.","LIFT OFF",108);
            Task(-5,31,"Get the rescue manifest","TAKE");
            Task(5,72,"Power the helipad","POWER");
            Waves(15);
            for(int i=0;i<4;i++){
                int x=(i%2==0?1:-1)*7;
                Box("Supply case",x,.64f,18+i*23,2.9f,1.29f,3.4f,Blue,true);
                Box("Case seal",x,1.3f,18+i*23,.4f,.1f,3.5f,Gold);
            }
            Transport(Mode.Helicopter,false).localPosition=new Vector3(0,.45f,Length+3);
            Pad(0,Length,0);return;
        }
        if(Section==1){
            Stage("Rooftop rescue","Steer across the coast. Match the roof height, then tap Rescue.","FLY ON",177,Mode.Helicopter);
            for(int i=0;i<3;i++){
                int x=i==1?5:-5,z=34+i*52;float y=i==1?1.2f:4;
                Pad(x,z,y);Task(x,z,"Hover at roof "+(i+1),"RESCUE",y+.68f);
            }
        }else if(Section==2){
            Stage("Crosswind ridge","Watch the winds. Climb over each ridge and collect fuel.","CLIMB",202,Mode.Helicopter);
            Task(4,43,"Climb to the beacon","PING",4.4f);
            Task(-5,104,"Pick up fuel","FUEL",1);
            Task(5,159,"Clear the high pass","PING",4.4f);
            for(int i=0;i<3;i++){
                float z=56+59*i;
                for(int side=-1;side<=1;side+=2)Model("rock_largeA",side*8,-.3f,z,8,4.3f,8,i*43,0x728897);
                Box("Ridge",0,1.2f,z,13,2.4f,2,Ink);
                Box("Warning",0,2.45f,z,13,.23f,2,Gold);
                animate+=dt=>{
                    if(P.z>z-14&&P.z<z&&Height<3.1f)urgent="Climb above the gold ridge";
                    if(Mathf.Abs(P.z-z)<1.5f&&Height<2.7f)Impact(24,"Pull up at gold ridges");
                };
            }
        }else{
            Stage("Night Falcon","Dodge the marked lanes. Bring the crew down to the island pad.","LAND",181,Mode.Helicopter);
            Task(-5,42,"Find the signal","TRACK",3.8f);
            Task(5,91,"Reach the fuel buoy","FUEL",1);
            Task(0,172,"Descend onto the helipad","TOUCH",1.03f);
            Pad(0,172,.35f);Duel("Night Falcon");
        }
        Waves(6,2);
        used=v=>{if(v=="FUEL"||v=="RESCUE")fuel=100;};
        extraStatus=()=>"FUEL "+Mathf.Max(0,Mathf.CeilToInt(fuel));
        animate+=dt=>{
            drift=Mathf.Sin(clock*1.63f)*(Section==2?4.6f:1.32f);
            fuel-=dt*(Section==1?3.8f:2.85f);
            if(fuel<22){c.Run.challengeFailed=true;urgent="Fuel low  /  Follow the beacon";}
            if(fuel<=0)Loss("Fuel exhausted.");
        };
        Hazard("repair",0,Length-21,3,2,Mint);
    }
    readonly System.Collections.Generic.List<Vector3> roofs=new();
    // Positions are section-local. Reserve room for the cabin and tail as the craft crosses the far edge.
    void AvoidRoofs(ref float x,ref float z){
        foreach(var roof in roofs){
            float altitude=roof.y+.52f;
            if(Mathf.Abs(x-roof.x)>5.45f||z<roof.z-6.36f||z>roof.z+9.2f||Height>=altitude)continue;
            if(P.z<=roof.z-6.36f)z=roof.z-6.37f;
            else if(Mathf.Abs(P.x-roof.x)>5.45f)x=roof.x+Mathf.Sign(P.x-roof.x)*5.46f;
            else Height=altitude;
            urgent="Climb to "+(roof.y+.68f).ToString("0.0")+" m";
        }
    }
    void Pad(float x,float z,float y){
        if(Travel==Mode.Helicopter)roofs.Add(new Vector3(x,y,z));
        Box("Tower",x,y*.5f-.25f,z,7,y+.4f,7,Ink);
        Box("Roof",x,y,z,7.2f,.12f,7.2f,Blue);
        for(int i=-1;i<=1;i+=2)Box("H",x+1.45f*i,y+.1f,z,.48f,.08f,4,Ivory);
        Box("H",x,y+.1f,z,3,.08f,.5f,Ivory);
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)Box("Light",x+3*i,y+.25f,z+3*j,.3f,.32f,.3f,Gold);
    }
}
