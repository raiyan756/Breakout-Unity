using UnityEngine;

public sealed partial class EclipseCampaign {
    partial void Hospital(){
        if(Section==0){
            Stage("Emergency ward","Follow the light. Restore both power feeds.","ENTER",88);
            Task(-5,24,"Collect the fuse","TAKE");
            Task(5,57,"Restore the generator","POWER");
            Waves(12,4);
            var torch=Group("Search beam",0,2,0).gameObject.AddComponent<Light>();
            torch.type=LightType.Spot;torch.range=16;torch.spotAngle=62;torch.intensity=6;torch.color=ColorOf(Ivory);
            var lamps=new Transform[8];
            for(int i=0;i<8;i++)lamps[i]=Box("Ward lamp",i%2==0?-8:8,2,9+i*10,.4f,.35f,2,Ink);
            animate=dt=>{
                torch.transform.position=Hero.AimPoint+Vector3.up;
                torch.transform.rotation=Quaternion.Euler(18,Mathf.Sin(clock*2)*13,0);
            };
            used=verb=>{
                if(verb!="POWER")return;
                foreach(var l in lamps)l.GetComponent<Renderer>().sharedMaterial=Mat(Mint);
                torch.enabled=false;
            };
        }else if(Section==1){
            Stage("Isolation","Guide the two survivors past the spills.","GO DOWN",98);
            Task(4,17,"Find the medic","GUIDE");Task(-5,51,"Free the second survivor","FREE");
            Task(4,83,"Unlock the subway stairs","OPEN");
            Waves(14,5);
            Escort(0);
            for(int i=0;i<4;i++)Hazard("toxic spill",i%2==0?-5:5,29+i*15,3.8f,2,0x91ca47);
        }else if(Section==2){
            Stage("Last train","Stay inside the blue zone while the train arrives.","BOARD",78);
            Escort(2);
            Task(0,37,"Call the train","CALL");Task(0,39,"Hold the blue platform","OPEN");
            Waves(15,5);
            squads[1]=new Squad{z=33,count=5};squads[2]=new Squad{z=35,count=5};
            Box("Safe platform",0,.035f,38,13,.05f,12,Blue);
            float hold=16;
            animate+=dt=>{
                if(step!=1||hold<=0)return;
                bool inside=Mathf.Abs(P.x)<=6.5f&&Mathf.Abs(P.z-38)<=6;
                if(inside)hold-=dt;
                urgent=inside?"Protect the platform   /   "+Mathf.CeilToInt(Mathf.Max(hold,0))+"s":"Return to the blue platform";
            };
            validate=verb=>verb!="OPEN"||hold<=0;
            var train=Group("Night express",12,0,130);
            for(int i=0;i<3;i++){
                Part(train,"Coach",0,1.6f,15*i,4,3.2f,14,Ivory);
                Part(train,"Stripe",0,1,15*i,4.08f,.35f,14,Red);
                for(int j=-2;j<=2;j++)Part(train,"Glass",-2.05f,2,15*i+j*2.6f,.1f,1,2,Ink);
            }
            animate+=dt=>{if(step>0)train.localPosition=Vector3.MoveTowards(train.localPosition,new Vector3(12,0,34),dt*6.1f);};
        }else{
            Stage("Quarantine","Close the vents. Avoid the Mutant's pulse.","ESCAPE",94);
            Task(-5,43,"Close the first vent","SEAL");Task(5,68,"Seal the second vent","SEAL");
            Waves(8,4);Duel("Mutant",2);
            Hazard("repair",0,75,2,2,Mint);
            animate=dt=>{
                if(Chief==null||!Chief.Alive)return;
                if(Chief.health<Chief.MaxHealth*.5f&&!alert){
                    alert=true;
                    for(int i=0;i<3;i++)Spawn(i);
                    c.Tell("Mutant called reinforcements",2);
                }
            };
        }
        for(int i=0;i<Length/12;i++){
            int side=i%2==0?1:-1;float z=10+i*12;
            if(Section<2){
                Box("Gurney",side*8,.6f,z,1.1f,.87f,2.5f,Blue,true);
                Box("Mattress",side*8,1.12f,z,1.21f,.27f,2.62f,Ivory);
                Box("Cross",side*10,2,z,.28f,1.9f,.46f,Red);
                Box("Cross",side*10,2,z+0.01f,.28f,.46f,1.9f,Red);
            }else{
                Box("Pillar",side*9,1.55f,z,1,3.1f,1,Ink,true);
                Box("Station light",side*9,2.65f,z,1.1f,.42f,1.1f,Gold);
            }
        }
    }
    void Escort(int initial){
        var team=new Transform[2];int count=0;
        void Add(){
            var npc=count<initial?Landmark(count==0?-1:1,1,"GUIDE",0):Landmark(P.x,P.z,"GUIDE",0);
            npc.name="Escort "+(count+1);
            npc.Find("Beacon").gameObject.SetActive(false);
            team[count++]=npc;
        }
        while(count<initial)Add();
        used=v=>{if(v=="GUIDE"||v=="FREE")Add();};
        animate=dt=>{
            if(N==16&&count>0&&!c.Run.challengeFailed){
                foreach(var foe in G.enemies){
                    if(foe==null||!foe.Alive||foe.attackPose<=0)continue;
                    if(Flat(foe.transform.position-team[0].position).sqrMagnitude>4)continue;
                    c.Run.challengeFailed=true;c.Tell("Medic hit  /  Keep moving",1.5f);break;
                }
            }
            for(int i=0;i<count;i++){
                var npc=team[i];var offset=new Vector3(i==0?-1:1,0,-2.1f);
                Vector3 to=Flat(P)+offset;
                to.x=Mathf.Clamp(to.x,-6.6f,6.6f);
                Vector3 dir=to-npc.localPosition;
                if(dir.sqrMagnitude<.05f)continue;
                npc.localRotation=Quaternion.LookRotation(dir);
                npc.localPosition=Vector3.MoveTowards(npc.localPosition,to,dt*(dir.sqrMagnitude>12?12.5f:8.6f));
            }
        };
        extraStatus=()=>"CREW "+count+(N==16?"/2":"");
    }
}
