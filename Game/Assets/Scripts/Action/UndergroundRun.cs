using UnityEngine;

public sealed partial class InlandJourney
{
    private Transform labWater,labDoor,brother,oxygen,shieldRails;
    private readonly Transform[] breakers=new Transform[2];
    private int breakersOn,shieldLinks;
    private bool labAlarm;
    private Transform scanHead,scanPatch;
    private float exposedTime;
    private void ScanHall(float dt){
        if(!started||scanHead==null||labAlarm)return;
        float center=7.5f*Mathf.Sin(time*1.33f);
        scanPatch.localPosition=new Vector3(center,.11f,23);
        scanHead.LookAt(scanPatch.position);
        bool seen=Mathf.Abs(P.z-23)<2.8f&&Mathf.Abs(P.x-center)<2.45f;
        exposedTime=seen?exposedTime+dt:0;
        if(exposedTime>=.42f)LabAlarm();
    }
    private readonly Transform[] shieldSwitches=new Transform[3];
    private bool ShieldCircuit=>Number==8&&Leg==3&&Boss!=null&&Boss.Alive&&shieldLinks<3;
    private Vector3 ShieldPoint(int i)=>Point(i==0?-6:i==1?6:0,i==0?53:i==1?59:68);
    private void CutCircuit(){
        var panel=shieldSwitches[shieldLinks++];
        panel.GetComponent<Renderer>().sharedMaterial=Paint(0x35f697);
        G.fx.Burst(panel.position,EscapeArt.Light,8,.74f);
        G.fx.Sound(EscapeSound.Success,Hero.AimPoint,.52f);
        if(shieldLinks==3&&!bossWarning.gameObject.activeSelf)shieldRails.gameObject.SetActive(false);
    }
    private void LabAlarm(){
        if(labAlarm)return;
        labAlarm=true;if(scanPatch!=null)scanPatch.gameObject.SetActive(false);c.Tell("Alarm  /  Extra patrol incoming",2.5f);
        G.fx.Sound(EscapeSound.Alarm,Hero.AimPoint,.6f);
    }
    private float labTransition;
    private bool Switches=>Number==8&&Leg==0&&breakersOn<2;
    private bool Valve=>Number==8&&Leg==2&&!breathTaken;
    private Vector3 Circuit=>breakersOn==0?Point(5,22):Point(-5,36);
    private Vector3 AirValve=>Point(-5,40);
    private void ResetLab()
    {
        labWater=labDoor=brother=oxygen=shieldRails=null;
        scanHead=scanPatch=null;exposedTime=0;breakersOn=shieldLinks=0;labAlarm=false;labTransition=0;
        System.Array.Clear(shieldSwitches,0,3);
        System.Array.Clear(panels,0,panels.Length);
        System.Array.Clear(breakers,0,breakers.Length);
    }
    private Vector3 LabTarget()
    {
        if(ShieldCircuit)return ShieldPoint(shieldLinks);
        if(Switches)return Circuit;
        if(CodeRoom)return Relay;
        if(Valve)return AirValve;
        if(Boss!=null&&Boss.Alive)return Boss.AimPoint;
        var guard=Nearest();
        if(CloseOut&&guard!=null)return guard.AimPoint;
        return Goal;
    }
    private string LabObjective()
    {
        if(exposedTime>0&&!labAlarm)return "Move out of the scan";
        if(labTransition>0)return Leg==2?"Draining the lab":"Cell open";
        if(ShieldCircuit)return "Cut shield power   "+shieldLinks+" / 3";
        if(Switches)return "Restore power   "+breakersOn+" / 2";
        if(CodeRoom)return "Relays   "+links+" / 3";
        if(Valve)return "Open the blue valve";
        if(Boss!=null&&Boss.Alive)return Shielded(Boss)?"Escape the pulse":"Disable Sentinel";
        if(CloseOut&&Nearest()!=null)return "Clear the patrol";
        return Plan.Task;
    }
    private void LabUse(string use)
    {
        if(use=="SWITCH"){
            breakers[breakersOn++].GetComponent<Renderer>().sharedMaterial=Paint(0x35f697);
            c.Tell(breakersOn==1?"Power rerouted. Find the second panel.":"Both panels online. Reach the terminal.",1.6f);
        }else if(use=="VENT"){
            breathTaken=true;air=16;
            oxygen.localRotation=Quaternion.Euler(0,90,0);
            c.Tell("Air restored. Sprint past the last pipe.",1.7f);
        }else{
            labTransition=1.65f;
            c.Controls.ClearInput();
            foreach(var shot in FindObjectsByType<EscapeProjectile>())if(shot.game==G&&!shot.airborne){
                shot.gameObject.SetActive(false);shot.Despawn();
            }
        }
        G.fx.Sound(EscapeSound.Pickup,Hero.AimPoint,.58f);
    }
    private void FinishLab(float dt)
    {
        time+=dt;labTransition=Mathf.Max(0,labTransition-dt);
        float t=Mathf.SmoothStep(0,1,1-labTransition/1.65f);
        if(Leg==2)labWater.localPosition=new Vector3(0,.28f-t*.71f,Plan.Length*.5f);
        else{
            labDoor.localPosition=new Vector3(Plan.Lane+3.5f*Mathf.Min(1,t*2),0,Plan.Length+.65f);
            brother.localPosition=new Vector3(Plan.Lane,0,Plan.Length+2.3f-3.7f*Mathf.Max(0,t*2-1));
        }
        AnimateWorld(dt);
        if(labTransition==0)Next();
    }
    private void LabArt()
    {
        if(Leg<2){
            scanHead=EscapeArt.Pivot(world,"Security camera",new Vector3(9.8f,3.4f,23));
            Box(scanHead,"Housing",0,0,0,.74f,.66f,1.42f,Paint(0xf1e6ce));
            Box(scanHead,"Lens",0,0,.74f,.53f,.46f,.24f,Paint(0xe44d38));
            scanPatch=Block("Scanner footprint",0,.11f,23,4.9f,.052f,5.6f,0xf27739);
        }
        if(Leg==3)for(int i=0;i<3;i++){
            var at=ShieldPoint(i)-Origin;
            Block("Breaker stand",at.x,.44f,at.z,1.4f,.88f,1,0x254365);
            shieldSwitches[i]=Block("Shield breaker",at.x,1,at.z,1.46f,.29f,1.12f,0xffaf3b);
            for(int j=0;j<=i;j++)Block("Circuit ID",at.x+(j-i*.5f)*.36f,1.18f,at.z,.15f,.11f,.52f,0xffffff);
        }
        int end=Plan.Length;
        for(int j=0;j<=end/12;j++){
            for(int s=-1;s<=1;s+=2){
                int x=s*12,z=j*12;
                Box(world,"Coolant tank",x,2,z,2.2f,2.29f,2.2f,Paint(Leg==3?0xb65a75:0x4194b3)).localRotation=Quaternion.Euler(0,14,0);
                for(int k=-1;k<=1;k+=2)Block("Tank band",x,2+k,z,2.5f,.15f,2.54f,Leg==3?0xff9a42:0x8effe4);
                Block("Vent housing",x,3.46f,z+3,2.45f,.4f,2.49f,0x30516a);
                for(int k=-2;k<=2;k++)Block("Vent slat",x,3.71f,z+3+k*.43f,1.92f,.14f,.18f,0x7c99a1);
            }
        }
        if(Leg==0){
            for(int j=0;j<2;j++){
                float x=j==0?5:-5,z=j==0?22:36;
                Block("Switch housing",x,.54f,z,2,1.08f,1.46f,0x324459);
                breakers[j]=Block("Power switch",x,1.19f,z,1.5f,.24f,1,0xffa136);
                for(int k=-1;k<=1;k+=2)Block("Induction strip",x+k*1.5f,.08f,z,.18f,.08f,3.58f,0xffcf63);
            }
        }else if(Leg==1){
            for(int j=0;j<3;j++){
                float x=panelX[j],z=end-10;
                for(int k=0;k<=j;k++)Block("Relay index",x+(k-j*.5f)*.56f,.1f,z+1.33f,.35f,.11f,.96f,0xffde7c);
            }
        }else if(Leg==2){
            oxygen=EscapeArt.Pivot(world,"Air valve",new Vector3(-5,.94f,40));
            for(int s=-1;s<=1;s+=2){
                Box(oxygen,"Crossbar",s*.82f,0,0,.2f,.23f,1.7f,Paint(0x2666b8));
                Box(oxygen,"Handwheel",0,0,s*.76f,1.7f,.23f,.21f,Paint(0x2666b8));
            }
            for(int k=-1;k<=1;k+=2)Box(oxygen,"Valve guide",k*1.08f,.2f,0,.21f,.31f,2.14f,Paint(0xffbe24));
            Box(oxygen,"Lever",.42f,.23f,0,1.15f,.24f,.25f,EscapeArt.Light);
            for(int j=0;j<4;j++)Block("Air light",-5,.71f,37-j,.44f,.13f,.58f,0xa6fffc);
        }else{
            Block("Ward",Plan.Lane,0,end+2.5f,5,.23f,4.8f,0x30506b);
            brother=Civilian(Plan.Lane,end+2.3f);brother.localRotation=Quaternion.Euler(0,180,0);
            labDoor=EscapeArt.Pivot(world,"Cell",new Vector3(Plan.Lane,0,end+.65f));
            for(int k=-3;k<=3;k++)Box(labDoor,"Bar",k*.57f,1.32f,0,.14f,2.6f,.15f,Paint(0x396981));
            Box(labDoor,"Cell light",0,2.71f,0,3.86f,.23f,.26f,Paint(0xf66f43));
        }
    }
    private void SentinelFight(Rival r,float dt)
    {
        var e=r.actor;
        bool overdrive=e.health<=e.MaxHealth*.5f;
        float radius=overdrive?5.35f:4.65f;
        r.clock-=dt;
        var d=Flat(Hero.transform.position-e.transform.position);
        if(!r.warned){
            if(d.sqrMagnitude>.01f)e.transform.rotation=Quaternion.Slerp(e.transform.rotation,Quaternion.LookRotation(d),dt*9);
            var pace=d.magnitude>3.45f?e.ChaseDirection(Hero.transform.position):Vector3.Cross(Vector3.up,d.normalized)*r.lane;
            e.Move(pace*(overdrive?7.3f:5.4f),dt);BoundsCheck(e);
            if(r.clock>0||d.magnitude>6.2f)return;
            r.warned=true;r.clock=overdrive?1.07f:1.25f;
            r.flash.position=new Vector3(e.transform.position.x,.26f,e.transform.position.z);
            r.flash.localScale=new Vector3(radius,.09f,radius);
            r.flash.gameObject.SetActive(true);shieldRails.gameObject.SetActive(true);
            G.fx.Sound(EscapeSound.Alarm,e.AimPoint,.27f);
        }
        e.Move(Vector3.zero,dt);
        shieldRails.Rotate(0,115*dt,0);
        if(r.clock>0)return;
        G.fx.Burst(e.AimPoint,EscapeArt.Gold,13,2.5f);
        if(Flat(Hero.transform.position-r.flash.position).sqrMagnitude<radius*radius)G.DamagePlayer(overdrive?28:22);
        r.warned=false;r.clock=overdrive?1.24f:1.8f;r.lane*=-1;
        r.flash.gameObject.SetActive(false);shieldRails.gameObject.SetActive(ShieldCircuit);
    }
    private void PulseRing(Transform root)
    {
        root.GetComponent<Renderer>().enabled=false;
        for(int i=0;i<28;i++){
            float a=i*Mathf.PI/14;
            Box(root,"Arc",Mathf.Sin(a),0,Mathf.Cos(a),.19f,1,.047f,EscapeArt.Gold).localRotation=Quaternion.Euler(0,i*360f/28,0);
        }
    }
}
