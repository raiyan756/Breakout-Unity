using UnityEngine;
using System.Collections.Generic;

// One leg is loaded at a time. A checkpoint is the entrance of the next leg.
public sealed partial class InlandJourney : MonoBehaviour
{
    public DhakaMissionOne c;
    private EscapeMission G=>c.game;
    private EscapeActor Hero=>G.player;
    public int Number=>c.CurrentMission;
    public int Leg=>c.Run.checkpoint;
    public JourneyLeg Plan=>JourneyPlan.For(Number)[Leg];
    public bool Driving=>(Number==3||Number==7)&&Leg>0;
    public EscapeActor Boss {get;private set;}
    public string Failure {get;private set;}
    public static readonly Vector3 Origin=new Vector3(240,0,0);
    public Vector3 Point(float x,float z)=>Origin+new Vector3(x,1.05f,z);
    private Vector3 P=>Hero.transform.position-Origin;
    private Transform world;
    private Vector3 originalScale;
    private float time,elapsed,hurtDelay,air,limit,sideSpeed,speed;
    private int spawned,links;
    private bool started,chiefSent,breathTaken;
    private float Width=>Number==6?3.1f:Number==5?5:Driving?11:10;
    private Vector3 Goal=>Point(Plan.Lane,Plan.Length);
    private bool CodeRoom=>Number==8&&Leg==1&&links<3;
    private bool Chased=>Number==5&&Leg==3||Number==4&&Leg==2||Number==9&&Leg==1;
    private float Front=>InRapids?Mathf.Min(43,elapsed*3.8f-9):Number==5?Mathf.Min(67,elapsed*4.72f-9):elapsed*3.45f-9;
    private bool Timed=>Number==6&&Leg==3;
    private bool Crowded=>spawned<Plan.Count+(Number==8&&labAlarm?2:0)||Plan.Boss.Length>0&&!chiefSent||Nearest()!=null;
    private float RelayX=>links==0?4:links==1?-5:0;
    private Vector3 Relay=>Point(RelayX,Plan.Length-10);
    private static Vector3 Flat(Vector3 d){d.y=0;return d;}
    private bool Near(Vector3 point,float radius=2.7f)=>Flat(Hero.transform.position-point).sqrMagnitude<=radius*radius;
    private EscapeActor Nearest()
    {
        EscapeActor target=null;float best=float.MaxValue;
        foreach(var e in G.enemies)if(e!=null&&e.Alive&&e.gameObject.activeSelf){
            float d=(e.transform.position-Hero.transform.position).sqrMagnitude;
            if(d<best){target=e;best=d;}
        }
        return target;
    }
    public bool Engage(EscapeActor enemy)=>enemy.Alive&&enemy.gameObject.activeInHierarchy;
    private bool CloseOut=>P.z>Plan.Length-12;
    public Vector3 Target {
        get {
            if(Number==9)return CityTarget();
            if(Number==8)return LabTarget();
            if(FuelNeeded)return FuelPoint;
            if(Number==6)return ExpressTarget();
            if(Number==5)return MountainTarget();
            if(Number==4)return TrailTarget();
            var enemy=Nearest();
            if(enemy!=null&&(CloseOut||enemy==Boss)&&!Driving)return enemy.transform.position+Vector3.up;
            return Goal;
        }
    }
    public string Objective {
        get {
            string danger=EdgeCue();if(danger!=null)return danger;
            if(Number==9)return CityObjective();
            if(Number==8)return LabObjective();
            if(FuelNeeded)return "Collect fuel";
            if(Driving&&crossing!=null&&!crossed&&crossing.localPosition.z-P.z<18)return Boating?"Dodge the drifting timber":"Oncoming truck  /  Pass near center";
            if(Number==7&&Docking)return "Enter between green lights";
            if(Number==7&&Boss!=null&&Boss.Alive)return bossWarning.gameObject.activeSelf?"Dodge the amber lane":"Defeat Road King";
            if(Number==7&&Mathf.Abs(Wind)>1.7f)return Wind>0?"Crosswind   /   Steer left":"Crosswind   /   Steer right";
            if(Number==6)return ExpressObjective();
            if(Number==5)return MountainObjective();
            if(Number==4)return TrailObjective;
            if(Docking)return "Land between the green lights";
            if(Boating&&Boss!=null&&Boss.Alive)return BossOpen?"Tap FIRE on Barracuda":"Dodge the amber lane";
            if(Boating&&Leg==2&&P.z>=72&&P.z<133)return "Keep left of the ship";
            if(CloseOut&&Nearest()!=null)return Boss!=null&&Boss.Alive?"Defeat "+Plan.Boss:"Clear the patrol";
            return Plan.Task;
        }
    }
    public string Hint=>ShieldCircuit?"Follow the diamond. Tap CUT POWER at all three consoles to disable the shield.":Number==6&&SignalWarning?"Tap DUCK as the overhead signal approaches.":Number==6&&TaskPending?Plan.Hint:OnCable?"Steer left for the first opening and right for the second. Release to hold your side.":RescuePending?"Reach the orange tent. Tap HELP beside the climber.":FindingTrail?Plan.Hint:InRapids&&P.z<43?"Sprint down the middle. Tap DUCK at the fallen trunk. High ground is beyond the flags.":Docking?"Steer to the middle of the beach. Look for the green lights.":Boss!=null&&Boss.Alive?BossHint:
        CloseOut&&Nearest()!=null?"Finish the patrol. Follow the marker if a guard is behind you.":
        Number==3&&Leg==2&&P.z>72&&P.z<137?"Keep LEFT of the freighter. Pull back to slow down.":Plan.Hint;
    public bool TransitionActive=>Falling||Climbing||lowering>0||transit>0||OnCable||TrainFinishing||labTransition>0||extraction>0;
    public string Status=>labTransition>0?"":TrainFinishing?Mathf.RoundToInt(trainVelocity*3.6f)+" km/h":OnCable?Mathf.CeilToInt(transit*CableLength/CableSeconds)+" m":Number==5&&Leg==3&&P.z>=68?"PLATFORM":Driving?Mathf.RoundToInt(speed*3.6f)+" km/h   ·   "+Mathf.Max(0,Mathf.CeilToInt(Plan.Length-P.z))+" m":
        Number==8&&Leg==2?"AIR   "+Mathf.CeilToInt(air)+" s    /    "+G.Magazine:
        Timed?"BRIDGE   "+Mathf.CeilToInt(limit)+" s    /    "+G.Magazine:
        InRapids&&P.z>44?"SAFE   /   "+G.Magazine:
        Chased?"LEAD   "+Mathf.Max(0,(int)(P.z-Front))+" m    /    "+G.Magazine:"";
    public string Action {
        get {
            if(!c.Inland||world==null||Falling||Driving||transit>0||lowering>0)return "";
            if(Climbing||labTransition>0||extraction>0)return "";
            if(Plaza||Garage)return Near(CityPoint,2.48f)?(Plaza?"GUIDE":"DIVERT"):"";
            if(ShieldCircuit)return Near(ShieldPoint(shieldLinks),2.5f)?"CUT POWER":"";
            if(Switches)return Near(Circuit,2.43f)?"SWITCH":"";
            if(Valve)return Near(AirValve,2.65f)?"VENT":"";
            if(FuelNeeded)return Near(FuelPoint)?"FUEL":"";
            if(OnRoof&&SignalWarning)return "DUCK";
            if(AtJump())return "JUMP";
            if(Number==6)return ExpressAction();
            if(RescuePending)return Near(Survivor,2.6f)?"HELP":"";
            if(FindingTrail)return Near(TrailPoint(trailStep),2.45f)?(Leg==0?"READ":"FREE"):"";
            if(AtBeam())return "DUCK";
            if(CodeRoom&&PanelNear()>=0)return "LINK";
            return !CodeRoom&&Near(Goal)&&!Crowded?Plan.Use:"";
        }
    }

    public void Clear()
    {
        if(world!=null){if(c!=null&&G!=null&&Hero!=null&&Hero.model!=null)Hero.model.localScale=originalScale;world.gameObject.SetActive(false);Destroy(world.gameObject);world=null;}
        if(c!=null&&G!=null&&Hero!=null&&Hero.model!=null)Hero.model.gameObject.SetActive(true);
        foreach(var mat in palette.Values)Destroy(mat);
        palette.Clear();hazards.Clear();rivals.Clear();scenery.Clear();wheels.Clear();
        vehicle=null;companion=null;frontWall=null;Boss=null;bossWarning=null;
        platformTrain=null;departing=false;fallTime=lean=climbTime=transit=duck=0;zipping=false;ResetRiver();ResetTrail();ResetMountain();ResetExpress();ResetLab();ResetSiege();turbines.Clear();depotFuel=null;
    }
    public void Restore()
    {
        c.Run.checkpoint=Mathf.Clamp(c.Run.checkpoint,0,3);
        world=new GameObject(c.Title+" / "+Plan.Place).transform;world.position=Origin;
        time=elapsed=hurtDelay=sideSpeed=speed=0;air=16;limit=75;links=spawned=0;
        chiefSent=started=breathTaken=false;
        Failure="Retry this section. "+Plan.Hint;
        G.HasGun=true;G.Magazine=12;G.Reserve=72;G.Shots=0;G.Elapsed=0;
        G.ResetCampaignCombat();G.Teleport(Point(0,3));Hero.transform.rotation=Quaternion.identity;
        c.breakout.Art.Apply();c.breakout.Art.StyleActor(Hero);
        originalScale=Hero.model.localScale;MakeWorld();ExtraCrossing();
        if(Driving){
            Hero.model.gameObject.SetActive(false);vehicle=Vehicle(world,false);
            vehicle.localPosition=new Vector3(0,0,3);
        }else{
            G.Drop(Point(InRapids?-2:-Width*.6f,10)-Vector3.up*.75f,EscapeLootKind.Ammo);
            G.Drop((Number==5?Point(2,24):InRapids?Point(3,48):Point(Width*.55f,Plan.Length*.62f))-Vector3.up*.75f,EscapeLootKind.Health);
        }
        Physics.SyncTransforms();
    }
    public bool Interact()
    {
        string use=Action;if(use=="")return false;
        if(Number==9&&(Plaza||Garage||Leg>=2)){CityUse();return true;}
        if(use=="CUT POWER"){CutCircuit();return true;}
        if(Number==8&&(Switches||Valve||Leg>=2)){LabUse(use);return true;}
        if(FuelNeeded){TakeFuel();return true;}
        if(use=="JUMP"){BeginJump();return true;}
        if(Number==6){ExpressUse(use);return true;}
        if(RescuePending){Rescue();return true;}
        if(FindingTrail){ReadTrail();return true;}
        if(Number==4&&Leg==1&&use=="LOWER"){
            lowering=1.45f;G.fx.Sound(EscapeSound.Whoosh,Goal,.65f);return true;
        }
        if(Number==5&&Leg==3&&use=="BOARD"){
            departing=true;takeoff=Hero.transform.position;landing=Point(1.8f,77.75f)+Vector3.up*.33f;
            c.Controls.ClearInput();transit=.78f;G.fx.Sound(EscapeSound.Whoosh,takeoff,.45f);return true;
        }
        if(use=="CLIMB"){BeginClimb();return true;}
        if(use=="DUCK"){duck=1.55f;Hero.dodgePose=.32f;return true;}
        if(CodeRoom){LinkPanel();return true;}
        if(use=="ZIPLINE"){if(Number==5)StartCable();else BeginZip();return true;}
        Next();return true;
    }
    private void Next()
    {
        if(!G.Active)return;
        var record=c.Run;
        G.fx.Sound(EscapeSound.Success,Hero.transform.position,.6f);
        if(Leg==3){
            record.complete=true;c.State.UpgradeChapter();G.CompleteCampaign();
            c.Controls.ClearInput();c.Save();return;
        }
        record.checkpoint++;c.Controls.ClearInput();
        c.RestoreCheckpoint();c.Save();c.Tell("Checkpoint   /   "+Plan.Place,2);
    }
    public void Tick(EscapeCommand cmd,float dt)
    {
        if(!G.Active||dt<=0)return;
        if(Falling){Fall(dt);return;}
        if(Climbing){Climb(dt);return;}
        if(extraction>0){FinishCity(dt);return;}
        if(labTransition>0){FinishLab(dt);return;}
        if(TrainFinishing){FinishExpress(dt);return;}
        if(lowering>0){LowerBridge(dt);return;}
        if(OnCable){CableRide(cmd.move.x,dt);return;}
        if(transit>0){Ride(dt);return;}
        if(cmd.interact){int before=Leg;c.Interact();if(!G.Active||Leg!=before||Climbing||transit>0||lowering>0||TrainFinishing||labTransition>0||extraction>0)return;}
        time+=dt;hurtDelay-=dt;duck=Mathf.Max(0,duck-dt);
        if(cmd.move.sqrMagnitude>.02f||cmd.fire||P.z>4)started=true;
        if(started)elapsed+=dt;
        float previousZ=P.z;
        if(OnRoof)Balance(ref cmd,dt);
        if(Driving)Drive(ref cmd,dt);else GroundInput(ref cmd);
        if(!G.Active)return;
        G.CampaignCombat(cmd,dt,!Driving);
        if(!G.Active)return;
        var p=P;
        if(Mathf.Abs(p.x)>Edge){
            StartFall(OnRoof?"Fell from the train.":Number==3?"Fell off the pier.":InRapids?"Swept away by the river.":"Fell from the cliff.",Vector3.right*Mathf.Sign(p.x));return;
        }
        if(p.y<-.1f){G.Teleport(Point(0,3));c.Tell("Back on the trail");}
        else if(Mathf.Abs(p.x)>Width&&Edge>50||p.z<1||p.z>Plan.Length+1)
            G.Teleport(Point(Mathf.Clamp(p.x,-Width,Width),Mathf.Clamp(p.z,1,Plan.Length+1)));
        if(started)Encounter(dt);
        if(!G.Active)return;
        if(Number==8)ScanHall(dt);
        if(OnRoof){PassingTrain(dt);if(!G.Active)return;}
        if(Number==9){Flyover(dt);if(!G.Active)return;RoofBreak(dt);if(Falling)return;}
        Obstacles(dt,previousZ);
        if(!G.Active)return;
        if(Falling)return;
        AnimateWorld(dt);
        if(Driving&&P.z>=Plan.Length-.6f&&!Crowded&&(!Docking||Mathf.Abs(P.x)<4.25f))Next();
    }
    private void Fail(string reason)
    {
        Failure=reason+" "+Plan.Hint;c.Run.challengeFailed=true;G.Fail("Try again",Failure);
    }
    private void Impact(float damage,string message,bool challenge=true)
    {
        if(hurtDelay>0||!G.Active)return;
        hurtDelay=Driving?.44f:1.15f;if(challenge)c.Run.challengeFailed=true;
        G.DamagePlayer(damage);c.Tell(message,1.2f);
    }
}
