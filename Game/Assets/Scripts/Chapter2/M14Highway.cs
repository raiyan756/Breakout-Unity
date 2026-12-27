using UnityEngine;

public sealed partial class EclipseCampaign {
    const float LaunchSpeed=7f;
    bool ReadyToJump=>Travel!=Mode.Bike||bikeSpeed>=LaunchSpeed;
    float bikeSpeed;
    partial void Highway(){
        bikeSpeed=0;
        if(Section==0){
            Stage("Parking garage","Power the gate. Pick up the keys by the yellow bike and clear the exit.","RIDE",72);
            Task(-5,20,"Start generator","POWER");Task(4,52,"Collect the keys","TAKE");Waves(8);
            Transport(Mode.Bike,false).localPosition=new Vector3(2,0,Length+3);
        }else{
            Stage(Section==1?"Coast expressway":Section==2?"Flood tunnel":"Red Rider",
                "Push up to accelerate. Pull down to brake. Take ramps above 25 km/h. Use FIRE against pursuers.",
                Section==1?"TUNNEL":Section==2?"BOARD":"RECOVER",218,Mode.Bike,76);
            Waves(Section==3?6:9);
            if(Section==3)Duel("Red Rider");
            else {Gap(58,"JUMP",0,3);Gap(146,"JUMP",0,3);}
            if(Section==2){
                var truck=Transport(Mode.Armor,true);truck.localPosition=new Vector3(0,0,Length+2);
                Box("Loading ramp",0,.4f,Length-1,4,.27f,5,Gold).localRotation=Quaternion.Euler(-10,0,0);
            }
            for(int j=0;j<7;j++){
                float x=j%2==0?-5.6f:5.6f;
                var car=Model(j%2==0?"taxi":"suv",x,0,30+j*32,2.6f,1.75f,4.9f,180);
                if(car!=null)moving.Add(car);
            }
            animate=dt=>{
                foreach(var t in moving){
                    t.localPosition+=Vector3.back*(dt*3.5f);
                    var p=t.localPosition;
                    if(p.z>P.z&&p.z-P.z<14&&Mathf.Abs(P.x-p.x)<2.45f)urgent="Oncoming car  /  Change lane";
                    if(Mathf.Abs(P.x-p.x)<1.94f&&Mathf.Abs(P.z-p.z)<2.75f){
                        c.Run.challengeFailed=true;
                        if(bikeSpeed>12.8f){Loss("High-speed crash.");return;}
                        Impact(22,"Brake and steer clear");bikeSpeed=2;
                    }
                }
            };
            Hazard("repair",0,100,4,2,Mint);
            extraStatus=()=>Mathf.RoundToInt(bikeSpeed*3.6f)+" km/h";
        }
        for(int i=0;i<Length;i+=8){
            for(int s=-1;s<=1;s+=2){
                Box("Lane stripe",s*3.4f,.024f,i,.18f,.03f,4,Ivory);
                Box("Crash rail",s*10.3f,.6f,i,.38f,1.2f,7.93f,0x66809b);
                if(Section==2){
                    Box("Tunnel wall",s*11.3f,2.7f,i,1.6f,5.4f,8,Ink);
                    Box("Light strip",s*10.45f,3.4f,i,.32f,.17f,7.92f,i%16==0?Mint:Gold);
                }
            }
        }
    }
}
