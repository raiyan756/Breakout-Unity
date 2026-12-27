using System.Collections.Generic;
using UnityEngine;

// Each section is a save boundary. No generated transforms persist in the save.
public sealed partial class EclipseCampaign:MonoBehaviour {
    public DhakaMissionOne c;
    EscapeMission G=>c.game;
    EscapeActor Hero=>G.player;
    public int N=>c.CurrentMission;
    public int Section=>c.Run.checkpoint;
    public static readonly Vector3 Origin=new(480,0,0);
    public Vector3 Point(float x,float z)=>Origin+new Vector3(x,1.05f,z);
    Vector3 P=>Hero.transform.position-Origin;
    static Vector3 Flat(Vector3 p){p.y=0;return p;}
    bool Near(Vector3 p,float radius=2.65f)=>Flat(Hero.transform.position-p).sqrMagnitude<radius*radius;
    public enum Mode { Foot,FireTruck,Sled,Bike,Dive,Helicopter,Cable,Launch,Armor }
    public Mode Travel {get;private set;}
    public bool Riding=>Travel!=Mode.Foot;
    public bool Vertical=>Travel==Mode.Helicopter||Travel==Mode.Dive;
    public bool Locked=>jump>0||fall>0||ending>0;
    public string Failure {get;private set;}
    public string Zone {get;private set;}
    public string Hint {get;private set;}
    public Color Sky {get;private set;}
    public float Length {get;private set;}
    public int Sections {get;private set;}
    public EscapeActor Chief {get;private set;}
    public string BossCue=>warning>0?pattern==0?"LEAVE THE GOLD MARK":pattern==1?"CHANGE LANES":"MOVE OUTSIDE THE PULSE":Shield?"SHIELD ON   /   USE "+Current.verb:"EXPOSED   /   FIRE NOW";
    public bool Shield=>Chief!=null&&Chief.Alive&&sealCount>step;
    Transform world;
    int step,sealCount;
    float clock,elapsed,jump,fall,ending,finishTime,hurtTimer;
    float width=9;
    bool started;
    string exit,urgent,failReason;
    Vector3 exitPoint,jumpStart,jumpEnd;
    sealed class Stop {
        public Vector3 at;
        public string title,verb;
        public Transform model;
        public float altitude;
    }
    readonly List<Stop> stops=new();
    Stop Current=>step<stops.Count?stops[step]:null;
    bool puzzle;
    public Vector3 Target {
        get{
            if(Current!=null)return Current.altitude>=0?Current.at+Vector3.up*Current.altitude:Current.at;
            var foe=Nearest();
            if(foe!=null&&(foe==Chief||P.z>Length-12))return foe.AimPoint;
            return exitPoint;
        }
    }
    string ExitState=>Pending?"Clear the remaining patrol":exit;
    public string Objective=>ending>0?"Extraction secured":fall>0?failReason:urgent??(Current!=null?Current.title+"   "+step+"/"+stops.Count:
        Chief!=null&&Chief.Alive?"Defeat "+Chief.name:P.z>Length-12?ExitState:Zone);
    public string Action{
        get{
            if(Locked)return "";
            var h=JumpAhead();
            if(h!=null)return ReadyToJump?h.verb:"";
            if(puzzle&&Current!=null){
                foreach(var node in stops)if(node.model.gameObject.activeSelf&&Near(node.at,2.45f))return "MATCH";
                return "";
            }
            if(Current!=null){
                if(!Near(Current.at,3)||!LevelOK(Current)||validate!=null&&!validate(Current.verb))return "";
                return Current.verb;
            }
            return !Pending&&Near(exitPoint,3)?exit:"";
        }
    }
    bool LevelOK(Stop s)=>s.altitude<0||Mathf.Abs(Height-s.altitude)<1.05f;
    void Task(float x,float z,string title,string verb,float altitude=-1){
        var item=new Stop{at=Point(x,z),title=title,verb=verb,altitude=altitude};
        item.model=Landmark(x,z,verb,altitude);
        stops.Add(item);
    }
    void Stage(string zone,string instructions,string finish,int distance=84,Mode mode=Mode.Foot,float seconds=0){
        Zone=zone;Hint=instructions;exit=finish;Length=distance;Travel=mode;finishTime=seconds;
        exitPoint=Point(0,distance);width=mode==Mode.Foot?9:10;
        G.HasGun=true;
        Terrain();
    }
    void Configure(){
        switch(N){
            case 11:Airport();break;case 12:Frost();break;case 13:Prison();break;
            case 14:Highway();break;case 15:Ocean();break;case 16:Hospital();break;
            case 17:RescueFlight();break;case 18:Temple();break;case 19:Volcano();break;case 20:Raven();break;
        }
    }
    partial void Airport(); partial void Frost(); partial void Prison(); partial void Highway(); partial void Ocean();
    partial void Hospital(); partial void RescueFlight(); partial void Temple(); partial void Volcano(); partial void Raven();
    public void Clear(){
        if(world!=null){world.gameObject.SetActive(false);Destroy(world.gameObject);}
        foreach(var mat in paint.Values)Destroy(mat);
        flames.Clear();paint.Clear();stops.Clear();zones.Clear();squads.Clear();foes.Clear();moving.Clear();
        arches.Clear();roofs.Clear();wreck=null;Chief=null;rig=rotor=ring=null;world=null;Travel=Mode.Foot;
        puzzle=false;alert=false;started=false;finishTime=jump=fall=ending=clock=elapsed=hurtTimer=warning=drift=boost=salvo=0;
        fuel=100;Height=2;step=sealCount=pattern=wave=0;bossDelay=2;urgent=null;bossName=null;
        ResetEvents();
    }
    public void Restore(){
        Sections=N==20?6:4;
        c.Run.checkpoint=Mathf.Clamp(c.Run.checkpoint,0,Sections-1);
        world=new GameObject("Eclipse "+N+" / "+(Section+1)).transform;world.position=Origin;
        Configure();
        if(N==20)IslandRoutes.Citadel(world,Length,Section);
        if(N==19)IslandRoutes.Caldera(world,Length,Section);
        if(N==18)IslandRoutes.Shrine(world,Length,Section);
        if(N==17)IslandRoutes.Rooftops(world,Length,Section);
        if(N==16)IslandRoutes.Ward(world,Length,Section);
        if(N==15)IslandRoutes.Reef(world,Length,Section);
        if(N==14)IslandRoutes.Motorway(world,Length,Section);
        if(N==13)IslandRoutes.Lockdown(world,Length,Section);
        if(N==12)IslandRoutes.Winter(world,Length,Section);
        if(N==11)IslandRoutes.Terminal(world,Length,Section);
        Failure="Return to "+Zone+". "+Hint;
        G.Magazine=G.HasGun?12:0;G.Reserve=G.HasGun?96:0;G.Shots=G.ShotsHit=0;G.Elapsed=0;
        G.ResetCampaignCombat();G.Teleport(Point(0,3));Hero.transform.rotation=Quaternion.identity;
        if(Riding){Hero.model.gameObject.SetActive(false);rig=Transport(Travel,false);rig.localPosition=P;}
        else{
            G.Drop(Point(3,Length*.44f)+Vector3.down*.75f,EscapeLootKind.Health);
            G.Drop(Point(-3,Length*.72f)+Vector3.down*.75f,EscapeLootKind.Health);
        }
        Physics.SyncTransforms();
    }
    public void Interact(){
        string use=Action;if(use=="")return;
        var gap=JumpAhead();
        if(gap!=null){
            jumpStart=Hero.transform.position;
            jumpEnd=Point(gap.x,gap.z+gap.depth+1.55f);jump=.84f;
            Hero.velocity=Vector3.zero;G.fx.Sound(EscapeSound.Whoosh,jumpStart,.4f);return;
        }
        if(Current!=null){
            if(puzzle&&!Near(Current.at)){
                foreach(var node in stops)node.model.gameObject.SetActive(true);
                step=0;c.Run.challengeFailed=true;Alarm();c.Tell("Wrong order  /  Sequence reset",2);return;
            }
            used?.Invoke(Current.verb);
            var stop=Current;
            stop.model.gameObject.SetActive(false);step++;
            G.fx.Burst(stop.at,EscapeArt.Light,10,1);
            G.fx.Sound(EscapeSound.Success,stop.at,.4f);
            c.Tell(step==stops.Count?"Objective complete":stops[step].title,1.6f);
            return;
        }
        if(Section+1<Sections){
            c.Run.checkpoint++;c.Controls.ClearInput();c.RestoreCheckpoint();c.Save();
            c.Tell("CHECKPOINT   /   "+Zone.ToUpperInvariant(),2.4f);
        }else{
            ending=N==20?4.6f:2.1f;c.Controls.ClearInput();
            G.fx.Sound(EscapeSound.Success,Hero.AimPoint,.55f);
            c.Tell(N==20?"BROTHER   /   We're clear, Ryan.":"CONTROL   /   Extraction confirmed.",2);
        }
    }
    void Loss(string why){
        Failure=why+" "+Hint;G.Fail("Try again",Failure);
    }
    void Impact(float amount,string why){
        if(hurtTimer>0||!G.Active)return;
        hurtTimer=.95f;G.DamagePlayer(amount);
        if(G.Active)c.Tell(why,1.3f);else Failure=why+" "+Hint;
    }
    public void Tick(EscapeCommand cmd,float dt){
        if(!G.Active||dt<=0)return;
        if(ending>0){
            if(N==20&&ending>2.4f&&ending-dt<=2.4f){
                c.Tell("RYAN   /   We're going home.",2.3f);
                G.fx.Burst(Hero.AimPoint+Vector3.forward*5,EscapeArt.Gold,24,2.4f);
            }
            ending-=dt;
            if(rig!=null)rig.localPosition+=Vector3.forward*dt*4;
            if(ending<=0){c.Run.complete=true;G.CompleteCampaign();c.Controls.ClearInput();c.Save();}
            return;
        }
        if(fall>0){
            fall=Mathf.Max(0,fall-dt);G.Teleport(Hero.transform.position-Vector3.up*dt*7);
            if(fall<=0)Loss(failReason);
            return;
        }
        if(!started)started=cmd.move.sqrMagnitude>.005f||cmd.interact||cmd.fire;
        if(!started)return;
        urgent=null;clock+=dt;elapsed+=dt;hurtTimer-=dt;
        if(paint.TryGetValue(-7,out var ocean))ocean.SetFloat("_Clock",clock);
        if(finishTime>0&&elapsed>=finishTime){Loss("Time expired.");return;}
        if(jump>0){
            jump=Mathf.Max(0,jump-dt);float t=1-jump/.84f;
            G.Teleport(Vector3.Lerp(jumpStart,jumpEnd,t)+Vector3.up*(Mathf.Sin(t*Mathf.PI)*2.8f));
            if(rig!=null)rig.localPosition=P;
            if(N==18&&Section==1)animate?.Invoke(dt);
            return;
        }
        if(cmd.interact&&Action.Length>0){var oldWorld=world;int before=step;Interact();if(world!=oldWorld||Locked||before!=step)return;}
        BeforeMove(ref cmd,dt);
        if(!G.Active)return;
        if(Riding){Pilot(cmd,dt);if(!G.Active)return;cmd=default;}
        G.CampaignCombat(cmd,dt,!Riding);
        if(!G.Active)return;
        if(Mathf.Abs(P.x)>width||P.z<1||P.z>Length+1)
            G.Teleport(Point(Mathf.Clamp(P.x,-width,width),Mathf.Clamp(P.z,1,Length+1)));
        Events(dt);if(!G.Active||fall>0)return;
        Encounters(dt);
        if(!G.Active)return;
        if(Current!=null&&Near(Current.at,10)&&!LevelOK(Current))urgent=(Height<Current.altitude?"Rise to ":"Descend to ")+Current.altitude.ToString("0.0")+" m";
        if(Current!=null&&Current.model!=null)Current.model.localRotation=Quaternion.Euler(0,Mathf.Sin(clock*2)*9,0);
    }
}
