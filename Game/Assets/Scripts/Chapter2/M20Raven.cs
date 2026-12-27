using UnityEngine;

public sealed partial class EclipseCampaign {
    partial void Raven(){
        switch(Section){
            case 0:
                Stage("Fortress strait","Weave through the red buoys. Disable both sea gates.","BREACH",211,Mode.Launch);
                Waves(9);
                Task(-5,49,"Cut the harbor relay","CUT");Task(5,142,"Release the east gate","RELEASE");
                for(int i=0;i<7;i++){
                    int x=i%2==0?5:-5,z=21+i*26;
                    Hazard("buoys",x,z,2.8f,2);
                    for(int j=-1;j<=1;j++)Part(world,"Warning buoy",x+1.85f*j,.41f,z,1.12f,1.43f,1.12f,Red,PrimitiveType.Sphere);
                }
                Hazard("repair",0,101,4,2,Mint);
                break;
            case 1:
                Stage("Outer wall","Avoid the sentries. Get to your brother in the west wing.","ENTER",107);
                Waves(12);Sweep(19,4);
                Task(5,37,"Get Raven's keycard","TAKE");Task(-5,83,"Free your brother","FREE");
                used=v=>{if(v=="FREE")G.fx.Sound(EscapeSound.Success,Hero.AimPoint,.5f);};
                break;
            case 2:
                Stage("The core","Get your brother to safety before the core overheats.","ESCAPE",109,Mode.Foot,85);
                Waves(12);Escort(1);
                extraStatus=()=>"CORE";
                Task(-4,23,"Vent the coolant","VENT");Task(4,57,"Shut down the core","CUT");Task(0,93,"Unlock the garage","OPEN");
                Gap(39);Gap(74);
                break;
            case 3:
                Stage("Armor column","Dodge the marked lanes. Ram through the gate after the convoy falls.","RAM",245,Mode.Armor,86);
                Waves(9);Duel("Ironclad");
                Hazard("repair",0,92,4,2,Mint);Hazard("repair",0,203,4,2,Mint);
                for(int z=18;z<230;z+=38)Hazard("wreckage",z%4==0?-6:6,z,3,2,Red);
                break;
            case 4:
                Stage("Raven's tower","Break the relays to expose Raven. Move when the floor lights up.","PURSUE",115);
                Waves(9);
                squads[1]=new Squad{z=28,count=3};squads[2]=new Squad{z=47,count=3};
                Task(5,35,"Cut the first relay","CUT");Task(-5,72,"Disable the second relay","CUT");Task(4,90,"Drop Raven's shield","CUT");
                Duel("Raven",3);
                Hazard("repair",0,98,2,2,Mint);
                bool secondWave=false;
                animate=dt=>{
                    if(Chief==null||!Chief.Alive||secondWave||Chief.health>Chief.MaxHealth*.53f)return;
                    secondWave=true;Spawn(0);Spawn(1);Spawn(2);
                    c.Tell("RAVEN   /   You won't leave this tower.",2);
                };
                break;
            default:
                Stage("Last flight","Intercept Raven. Keep changing lanes, then return to the rescue ship.","EXTRACT",257,Mode.Helicopter,95);
                // Keep all four patrols but leave the last stretch clear for the moving duel.
                Waves(8,2);
                for(int j=0;j<squads.Count;j++)squads[j]=new Squad{z=5+j*41,count=2};
                Duel("Raven Prime");
                Task(5,57,"Climb out of the smoke","TRACK",4.2f);
                Task(-5,123,"Dive below the radar","EVADE",.7f);
                Task(4,177,"Follow the last signal","LOCK",4.1f);
                Hazard("repair",0,95,5,2,Mint);Hazard("repair",0,230,5,2,Mint);
                Model("ship-cargo-a",0,-2,Length+11,11,6,24);
                Pad(0,Length,1.3f);
                animate=dt=>drift=2.45f*Mathf.Sin(clock*1.85f);
                break;
        }
        if(Travel==Mode.Helicopter)return;
        for(int i=6;i<Length;i+=13)for(int side=-1;side<=1;side+=2){
            float x=side*(Riding?11:10);
            Box("Bastion",x,1.9f,i,1.6f,4.8f,8,Ink);
            Box("Trim",x,4.3f,i,1.68f,.25f,8.1f,Red);
            for(int j=-1;j<=1;j++)Box("Window",x-side*.83f,2.5f,i+j*2,.13f,1,1.2f,Section==2?Mint:Gold);
        }
    }
}
