using System.Collections.Generic;
using UnityEngine;

public enum LifelineStep { Infiltrate, Power, Bridge, Cargo, Manifest, Keycard, Rescue, Warden, Escape, Complete }
public sealed class LifelineMission : MonoBehaviour
{
    public DhakaMissionOne campaign;public EscapeMission Game=>campaign.game;public DhakaRunState State=>campaign.State;
    public readonly Vector3 Origin=new Vector3(0,0,220);public Vector3 Point(float x,float z)=>Origin+new Vector3(x,1.05f,z);
    public LifelineWorld Art;public Transform World,Pilot,Key;public Transform[] PilotJoints;
    public LifelineStep Step {get;private set;}
    public bool WaterIsolated,RouteBridge,BridgePowered,ManifestRead,HasCard,PilotRescued,Remote,Medical,Alarm;
    public float Suspicion,BridgeProgress,RunSeconds,DamageTaken,EscapeRemaining,CraneCooldown,CraneDrop=-1;
    public int AlarmCount,ContainerIndex;public string FailureReason="";public LifelineWarden Warden;public EscapeActor Officer;
    public readonly List<EscapeActor> Guards=new List<EscapeActor>();private readonly Dictionary<EscapeActor,int> groups=new Dictionary<EscapeActor,int>();
    private float hazardCooldown,clock,lastHealth,scanPhase;private int lastShots,squadSequence;private bool cargoHit,alarmSquad,powerCounterattack,cargoSquad;private Vector3 safe;private float pilotProgress;private int pilotLeg;
    public static readonly string[] ContainerCodes={"A3","B7","C2"};
    public string Code=>ContainerCodes[ContainerIndex];public string Rating=>State.lifelineBestRank==3?"S":State.lifelineBestRank==2?"A":"B";
    public string Objective=>Step switch {LifelineStep.Infiltrate=>"Reach the power station",LifelineStep.Power=>!WaterIsolated?"Isolate the water feed":!RouteBridge?"Route power to the bridge":"Raise the bridge",LifelineStep.Bridge=>"Bridge deploying",LifelineStep.Cargo=>"Cross the cargo yard",LifelineStep.Manifest=>"Scan the cargo manifest",LifelineStep.Keycard=>Officer!=null&&Officer.Alive?"Recover the officer's keycard":"Collect the keycard",LifelineStep.Rescue=>"Free the pilot · "+Code,LifelineStep.Warden=>!Remote?"Collect the crane remote":Warden==null?"Find Warden":Warden.Plates==0?"Defeat Warden":"Crane hits   "+(2-Warden.Plates)+" / 2",LifelineStep.Escape=>"Escape lockdown · "+Mathf.CeilToInt(EscapeRemaining)+"s",_=>"Pilot rescued"};
    public string Hint=>Step switch {
        LifelineStep.Infiltrate=>"Stay outside patrol sightlines. Collect nearby ammo and reach POWER using cover.",
        LifelineStep.Power=>!WaterIsolated?"Orange sparks mean live water. Tap ISOLATE FEED at the first terminal.":!RouteBridge?"At ROUTE, tap USE to select BRIDGE.":"At the BRIDGE terminal, tap USE to deploy the crossing.",
        LifelineStep.Bridge=>"Watch for green lights, then cross the raised bridge.",
        LifelineStep.Cargo=>"Watch both forklifts and the hanging load. West path: wait for green steam-jet lights.",
        LifelineStep.Manifest=>"Find the MANIFEST terminal beside the white office. Tap USE to locate the pilot.",
        LifelineStep.Keycard=>Officer!=null&&Officer.Alive?"Defeat the blue-uniformed officer. Dodge his warning line and use cover.":"Move to the gold card dropped by the officer. Tap TAKE KEYCARD.",
        LifelineStep.Rescue=>"Find container "+Code+". Stand at its white front door and tap OPEN.",
        LifelineStep.Warden=>!Remote?"Take the remote from the CRANE REMOTE terminal.":Warden!=null&&Warden.Plates==0?"Both plates are gone. Tap FIRE.":"Lead Warden into the ring. Tap DROP LOAD and dodge out. Repeat for both plates.",
        LifelineStep.Escape=>"Sprint to extraction. Use each side OVERRIDE terminal to hold its gate open for 7 seconds.",
        _=>"Pilot safe. Open the mission map to continue."};
    public Vector3 Target=>Step switch {LifelineStep.Infiltrate=>Point(-10,30),LifelineStep.Power=>Point(!WaterIsolated?-10:!RouteBridge?-5:0,33),LifelineStep.Bridge=>Point(0,49),LifelineStep.Cargo=>Point(0,85),LifelineStep.Manifest=>Point(6,86),LifelineStep.Keycard=>Officer!=null?Officer.transform.position:Point(6,94),LifelineStep.Rescue=>Point((ContainerIndex-1)*10,97),LifelineStep.Warden=>!Remote?Point(-6,117):Warden!=null&&Warden.Exposed&&!CanDropLoad?Warden.Actor.AimPoint:DropCenter,LifelineStep.Escape=>EscapeTarget(),_=>Point(0,200)};
    private Vector3 EscapeTarget(){for(int i=0;i<3;i++)if(Game.player.transform.position.z<Origin.z+Art.ShutterZ[i]&&!Art.ShutterOpen(i))return Point(5,Art.ShutterZ[i]-2);return Point(0,200);}
    public bool InWater(Vector3 p){var d=p-Origin;return d.z>38&&d.z<47&&Mathf.Abs(d.x)<13.5f;}
    public float MovementScale=>InWater(Game.player.transform.position)&&!(BridgePowered&&Mathf.Abs(Game.player.transform.position.x)<3)? .65f:1;
    public void Build(){Art=gameObject.AddComponent<LifelineWorld>();Art.Build(this);World.gameObject.SetActive(false);}
    public void Restore()
    {
        int cp=State.missionTwoCheckpoint;Guards.Clear();groups.Clear();squadSequence=0;Officer=null;Warden=null;FailureReason="";
        WaterIsolated=RouteBridge=BridgePowered=cp>=1;ManifestRead=HasCard=PilotRescued=cp>=2;Remote=false;Medical=cp>0&&State.lifelineMedical;Alarm=cp>0&&State.lifelineAlarm;
        AlarmCount=cp>0?State.lifelineAlarms:0;RunSeconds=cp>0?State.lifelineSeconds:0;DamageTaken=cp>0?State.lifelineDamage:0;ContainerIndex=Mathf.Abs(State.seed%3);
        BridgeProgress=cp>=1?1:0;Suspicion=0;EscapeRemaining=32;CraneCooldown=0;CraneDrop=-1;clock=0;hazardCooldown=1;alarmSquad=false;powerCounterattack=false;cargoSquad=false;pilotProgress=0;pilotLeg=0;
        Game.HasGun=true;Game.Magazine=cp>0?State.powerCheckpointMagazine:State.campaignMagazine;Game.Reserve=cp>0?State.powerCheckpointReserve:State.campaignReserve;Game.ResetCampaignCombat();Game.Elapsed=0;Game.Shots=0;lastShots=0;lastHealth=100;
        Step=cp==3?LifelineStep.Escape:cp==2?LifelineStep.Warden:cp==1?LifelineStep.Cargo:LifelineStep.Infiltrate;
        safe=Point(0,cp==3?147:cp==2?110:cp==1?52:4);Game.Teleport(safe);Game.player.transform.rotation=Quaternion.identity;Art.Apply();campaign.breakout.Art.StyleActor(Game.player);
        if(cp==0){Spawn(-8,9,0,"Dock sentry",330);Spawn(6,11,0,"Harbor patrol",360);Game.Drop(Point(-2,5)+Vector3.down*.8f,EscapeLootKind.Ammo);Game.Drop(Point(2,5)+Vector3.down*.8f,EscapeLootKind.Ammo);}
        if(cp==1)SpawnCargoGuards();if(cp==2)SpawnWarden();
        foreach(int z in new[]{7,53,85,111,141}){Game.Drop(Point(-12,z)+Vector3.down*.8f,EscapeLootKind.Ammo);Game.Drop(Point(12,z)+Vector3.down*.8f,EscapeLootKind.Health);}
        if(Pilot!=null)Destroy(Pilot.gameObject);Pilot=EscapeArt.Person(World,false,out PilotJoints,out var pilotGun);Pilot.name="Rescued pilot";Pilot.localPosition=new Vector3((ContainerIndex-1)*10,0,96.5f);pilotGun.gameObject.SetActive(false);Art.StylePilot(Pilot);Pilot.gameObject.SetActive(PilotRescued);
        if(cp>=2){Pilot.localPosition=new Vector3(16.8f,0,cp==3?141:110);pilotLeg=2;}
        if(Key!=null)Destroy(Key.gameObject);Key=null;Art.Reset();UpdateWorld(0);
    }
    private EscapeActor Spawn(float x,float z,int group,string label,float hp){var lead=SpawnSingle(x,z,group,label,hp);if(group!=2){int wings=squadSequence++%2==0?1:2;for(int i=0;i<wings;i++){var pos=ReinforcementPoint(x,z,i);SpawnSingle(pos.x,pos.y,group,label+" wing "+(i+1),label=="Access officer"?360:hp);}}return lead;}
    private Vector2 ReinforcementPoint(float x,float z,int side){Physics.SyncTransforms();for(int ring=1;ring<=6;ring++)for(int k=0;k<8;k++){float a=(k+side*3)*Mathf.PI/4;var p=Point(Mathf.Clamp(x+Mathf.Cos(a)*ring*1.8f,-16,16),Mathf.Clamp(z+Mathf.Sin(a)*ring*1.8f,3,96));bool clear=true;foreach(var hit in Physics.OverlapCapsule(p-Vector3.up*.4f,p+Vector3.up*.5f,.6f,~0,QueryTriggerInteraction.Ignore))if(hit.enabled){clear=false;break;}if(clear)return new Vector2(p.x,p.z-Origin.z);}return new Vector2(side==0?-15:15,30);}
    private EscapeActor SpawnSingle(float x,float z,int group,string label,float hp){var e=Game.SpawnEnemy(Origin+new Vector3(x,0,z),true);e.name=label;e.health=e.MaxHealth=hp;e.dropsGun=false;e.flanker=group==1||group==3;e.RequireVisualDetection=group!=2;Guards.Add(e);groups[e]=group;Art.StyleEnemy(e,group);return e;}
    private void SpawnRescueGuards(){Officer=Spawn(6,94,1,"Access officer",450);Spawn(-7,92,1,"Container patrol",360);}
    private void SpawnCargoGuards(){if(cargoSquad)return;cargoSquad=true;Spawn(9,58,3,"Cargo interceptor",330);Spawn(-8,80,3,"Conveyor gunner",360);}
    private void SpawnWarden(){var e=Spawn(0,135,2,"Armored Warden",900);Warden=e.gameObject.AddComponent<LifelineWarden>();Warden.Initialize(this,e);}
    public bool CanEngage(EscapeActor e){if(!groups.TryGetValue(e,out int group))return false;if(group==2)return Step==LifelineStep.Warden;if(group==1)return Step>=LifelineStep.Manifest&&Step<=LifelineStep.Warden;if(group==3)return Step>=LifelineStep.Cargo&&Step<=LifelineStep.Rescue;return Step<=LifelineStep.Rescue;}
    public void RaiseAlarm(){if(Alarm)return;if(Step==LifelineStep.Infiltrate)campaign.Run.alarmAtDocks=true;Alarm=true;AlarmCount++;campaign.Tell("Alarm raised · patrol responding",3);Game.fx.Sound(EscapeSound.Alarm,Game.player.transform.position,.4f);if(!alarmSquad&&Step<=LifelineStep.Power){alarmSquad=true;Spawn(10,29,0,"Alarm responder",360);}}
    public void Tick(float dt)
    {
        clock+=dt;RunSeconds+=dt;hazardCooldown-=dt;CraneCooldown=Mathf.Max(0,CraneCooldown-dt);
        if(Game.player.health<lastHealth)DamageTaken+=lastHealth-Game.player.health;lastHealth=Game.player.health;var p=Game.player.transform.position-Origin;
        // This optional crate also counts towards the mission rank at full HP.
        if(!Medical&&Step>=LifelineStep.Manifest&&Step<=LifelineStep.Rescue&&FlatDistance(Game.player.transform.position,Point(-14,88))<=1.65f){
            Medical=true;
            float health=Game.player.health;
            Game.player.health=Mathf.Min(100,health+40);
            Game.fx.Sound(EscapeSound.Pickup,Game.player.transform.position,.35f);
            campaign.Controls.ShowPickup(0,Mathf.CeilToInt(Game.player.health-health),true);
            lastHealth=Game.player.health;
        }
        if(Step<=LifelineStep.Power){
            if(Game.Shots>lastShots)RaiseAlarm();bool spotted=false;
            foreach(var e in Guards){if(!e.Alive||groups[e]!=0)continue;if(e.LastHit>0&&e.LastHit>Time.time-.3f)RaiseAlarm();if(!Alarm){var to=Game.player.transform.position-e.transform.position;to.y=0;spotted|=to.magnitude<9&&Vector3.Dot(e.transform.forward,to.normalized)>.6f&&Game.ClearSight(e.AimPoint,Game.player.AimPoint,e,Game.player);}}
            for(int i=0;i<2;i++){Vector3 light=Point(i==0?-8:8,20);Vector3 dir=Quaternion.Euler(0,(i==0?145:215)+Mathf.Sin(clock*.55f+i)*28,0)*Vector3.forward;Art.SetSearchlight(i,light,dir);var d=Game.player.transform.position-light;d.y=0;spotted|=d.magnitude<16&&Vector3.Dot(dir,d.normalized)>.92f&&Game.ClearSight(light+Vector3.up*2,Game.player.AimPoint,null,Game.player);}
            Suspicion=Mathf.Clamp01(Suspicion+dt*(spotted?1.2f:-.9f));if(Suspicion>=1)RaiseAlarm();
        }
        lastShots=Game.Shots;
        if(InWater(Game.player.transform.position)&&!WaterIsolated&&hazardCooldown<=0)Hurt(18,Point(0,35),"Live water · isolate the feed");
        if(Step==LifelineStep.Infiltrate&&p.z>29){Step=LifelineStep.Power;campaign.Tell("Power station · isolate, route, deploy",3);}
        if(Step==LifelineStep.Bridge){BridgeProgress=Mathf.Min(1,BridgeProgress+dt/2);if(BridgeProgress>=1){BridgePowered=true;Step=LifelineStep.Cargo;SaveCheckpoint(1);SpawnCargoGuards();}}
        if(Step==LifelineStep.Cargo||p.z>50&&p.z<85){
            var fork=Art.Forklift.localPosition;if(Mathf.Abs(p.x-fork.x)<2&&Mathf.Abs(p.z-fork.z)<1.5f&&hazardCooldown<=0)Hurt(16,Point(0,54),"Forklift lane · wait for a gap");
            var cargo=Art.SwingCargo.localPosition;if(Mathf.Abs(p.x-cargo.x)<2.6f&&Mathf.Abs(p.z-70)<2&&cargo.y<2.4f&&hazardCooldown<=0)Hurt(20,Point(p.x<0?-10:10,66),"Watch the suspended load");
                        var second=Art.ForkliftTwo.localPosition;if(Mathf.Abs(p.x-second.x)<2&&Mathf.Abs(p.z-second.z)<1.5f&&hazardCooldown<=0)Hurt(22,Point(10,77),"Second forklift lane · wait behind the stripes");
            for(int i=0;i<2;i++){float z=i==0?64:76;if(Art.VentActive(i)&&Mathf.Abs(p.x+17)<1.4f&&Mathf.Abs(p.z-z)<1.8f&&hazardCooldown<=0)Hurt(22,Point(-17,z-3),"Steam jet · wait for the green light");}
            if(Mathf.Abs(p.x)<7&&p.z>75&&p.z<82)Game.player.Move(Vector3.right*2.2f,dt);
            if(Step==LifelineStep.Cargo&&p.z>84){Step=LifelineStep.Manifest;SpawnRescueGuards();campaign.Tell("Control room · locate the pilot",3);}
        }
        if(Step>=LifelineStep.Manifest&&Step<=LifelineStep.Rescue&&Officer!=null&&!Officer.Alive&&Key==null&&!HasCard){Key=Art.MakeKey(Officer.transform.position);}
        if(CraneDrop>=0){CraneDrop+=dt;if(CraneDrop>=.85f&&!cargoHit){cargoHit=true;var zone=DropCenter;if(Warden!=null&&Warden.Actor.Alive&&InDropZone(Warden.transform.position)){Warden.CargoImpact();Game.fx.Shake(.25f);campaign.Tell(Warden.Plates==0?"Both plates broken":"One more crane hit needed",2);}if(InDropZone(Game.player.transform.position))Game.DamagePlayer(22);Game.fx.Burst(zone,EscapeArt.Gold,14,2);}if(CraneDrop>3)CraneDrop=-1;}
        if(Step==LifelineStep.Warden&&Warden!=null&&!Warden.Actor.Alive){Warden.StopVisuals();Step=LifelineStep.Escape;EscapeRemaining=32;SaveCheckpoint(3);campaign.Tell("Lockdown · reach extraction",3);}
        if(Step==LifelineStep.Escape){EscapeRemaining=Mathf.Max(0,EscapeRemaining-dt);if(EscapeRemaining<=0){FailureReason="Lockdown sealed the terminal. Retry the escape checkpoint.";Game.Fail("Lockdown",FailureReason);}else if(p.z>=199&&Mathf.Abs(p.x)<8)Complete();}
        if(PilotRescued&&Pilot!=null&&Step!=LifelineStep.Complete){pilotProgress+=dt;var target=pilotLeg==0?new Vector3((ContainerIndex-1)*10,0,95):pilotLeg==1?new Vector3(16.8f,0,95):new Vector3(16.8f,0,141);var d=target-Pilot.localPosition;Pilot.localPosition=Vector3.MoveTowards(Pilot.localPosition,target,dt*4);if(d.magnitude<.2f&&pilotLeg<2)pilotLeg++;if(d.sqrMagnitude>.01f)Pilot.rotation=Quaternion.LookRotation(d.normalized);float swing=Mathf.Sin(clock*10)*25;PilotJoints[2].localRotation=Quaternion.Euler(swing,0,0);PilotJoints[3].localRotation=Quaternion.Euler(-swing,0,0);}
        if(p.y<-.8f||Mathf.Abs(p.x)>18||p.z<0||p.z>207)Game.Teleport(safe);
        UpdateWorld(dt);
    }
    public Vector3 DropCenter=>Point(0,132);
    public const float DropRadius=3.4f;
    public bool InDropZone(Vector3 position)=>FlatDistance(position,DropCenter)<DropRadius;
    public bool CanDropLoad=>Step==LifelineStep.Warden&&Remote&&Warden!=null&&Warden.Actor.Alive&&
        Warden.Plates>0&&CraneCooldown<=0&&!CraneFalling&&InDropZone(Warden.transform.position);
    public string CraneCue{
        get{
            if(Step!=LifelineStep.Warden||Warden==null||!Warden.Actor.Alive)return "";
            if(!Remote)return Near(-6,117)?"TAP TAKE REMOTE":"GO TO THE CRANE REMOTE";
            if(CraneFalling)return InDropZone(Game.player.transform.position)?"DODGE OUT OF THE RING!":"STAY OUTSIDE THE RING";
            if(Warden.Plates==0)return "ARMOR GONE   /   FIRE NOW";
            if(CanDropLoad)return Warden.Plates==2?"TAP DROP LOAD   /   1 OF 2":"TAP DROP LOAD   /   2 OF 2";
            if(Warden.Exposed)return "EXPOSED   /   FIRE NOW";
            if(CraneCooldown>0)return "KEEP MOVING   /   CRANE "+Mathf.CeilToInt(CraneCooldown)+"s";
            if(FlatDistance(Game.player.transform.position,DropCenter)>=6)return "RUN TO THE STRIPED RING";
            return "LURE WARDEN INTO THE RING";
        }
    }
    public bool CraneFalling=>CraneDrop>=0&&!cargoHit;
    private static float FlatDistance(Vector3 a,Vector3 b){a.y=b.y=0;return Vector3.Distance(a,b);}
    private void Hurt(float amount,Vector3 back,string text){hazardCooldown=1.6f;Game.DamagePlayer(amount);if(Game.Active){Game.Teleport(back);campaign.Tell(text,2);}}
    public bool Near(float x,float z)=>FlatDistance(Game.player.transform.position,Point(x,z))<2.8f;
    public string Context()
    {
        if(Step==LifelineStep.Power){if(Near(-10,33))return WaterIsolated?"FEED ISOLATED":"ISOLATE FEED";if(Near(-5,33))return RouteBridge?"ROUTE: BRIDGE":"ROUTE: DRAIN";if(Near(0,33))return "RAISE BRIDGE";}
        if(Step==LifelineStep.Manifest&&Near(6,86))return "SCAN MANIFEST";
        if(Step==LifelineStep.Keycard&&Officer!=null&&!Officer.Alive&&FlatDistance(Game.player.transform.position,Officer.transform.position)<2.8f)return "TAKE KEYCARD";
        if(Step==LifelineStep.Rescue)for(int i=0;i<3;i++)if(Near((i-1)*10,97))return "OPEN "+ContainerCodes[i];
        if(Step==LifelineStep.Warden){if(!Remote&&Near(-6,117))return "TAKE REMOTE";if(CanDropLoad)return "DROP LOAD";}
        if(Step==LifelineStep.Escape)for(int i=0;i<3;i++)if(Near(5,Art.ShutterZ[i]-2))return "OVERRIDE GATE";
        return "";
    }
    public void Interact()
    {
        if(!Game.Active)return;string action=Context();
        if(action=="ISOLATE FEED"){WaterIsolated=true;if(!powerCounterattack){powerCounterattack=true;Spawn(9,35,0,"Power station responder",330);}campaign.Tell("Feed isolated · counterattack incoming",3);}
        else if(action.StartsWith("ROUTE:")){RouteBridge=!RouteBridge;campaign.Tell(RouteBridge?"Power routed to bridge":"Power routed to drain",2);}
        else if(action=="RAISE BRIDGE"){if(!WaterIsolated)campaign.Tell("Isolate the live water first",2);else if(!RouteBridge)campaign.Tell("Route power to BRIDGE first",2);else Step=LifelineStep.Bridge;}
        else if(action=="SCAN MANIFEST"){ManifestRead=true;Step=LifelineStep.Keycard;campaign.Tell("Pilot located · container "+Code,3);}
        else if(action=="TAKE KEYCARD"){HasCard=true;if(Key!=null)Key.gameObject.SetActive(false);Step=LifelineStep.Rescue;campaign.Tell("Find container "+Code,3);}
        else if(action.StartsWith("OPEN ")){if(action=="OPEN "+Code){PilotRescued=true;Pilot.gameObject.SetActive(true);Step=LifelineStep.Warden;SaveCheckpoint(2);SpawnWarden();campaign.Tell("Pilot rescued · clear the escape route",3);Game.fx.Voice("victory");}else{RaiseAlarm();campaign.Tell("Empty container · manifest says "+Code,2);}}
        else if(action=="TAKE REMOTE"){Remote=true;campaign.Tell("Lure Warden onto the striped loading zone",3);}
        else if(action=="DROP LOAD"){CraneCooldown=7;CraneDrop=0;cargoHit=false;}
        else if(action=="OVERRIDE GATE"){for(int i=0;i<3;i++)if(Near(5,Art.ShutterZ[i]-2))Art.OverrideUntil[i]=RunSeconds+7;}
        UpdateWorld(0);
    }
    private void SaveCheckpoint(int cp){State.missionTwoCheckpoint=cp;State.powerCheckpointMagazine=Game.Magazine;State.powerCheckpointReserve=Game.Reserve;State.lifelineMedical=Medical;State.lifelineAlarm=Alarm;State.lifelineAlarms=AlarmCount;State.lifelineSeconds=RunSeconds;State.lifelineDamage=DamageTaken;safe=Point(0,cp==1?52:cp==2?110:147);Game.player.health=100;lastHealth=100;campaign.Save();}
    private void Complete(){Step=LifelineStep.Complete;State.missionTwoComplete=true;State.unlockedMission=Mathf.Max(3,State.unlockedMission);State.airfieldMagazine=Game.Magazine;State.airfieldReserve=Game.Reserve;int rank=Medical&&DamageTaken<90&&RunSeconds<600?3:DamageTaken<200&&RunSeconds<720?2:1;State.lifelineLastRank=rank;State.lifelineBestRank=Mathf.Max(rank,State.lifelineBestRank);State.lifelineLastSeconds=RunSeconds;State.lifelineLastDamage=DamageTaken;if(State.lifelineBestSeconds<=0||RunSeconds<State.lifelineBestSeconds)State.lifelineBestSeconds=RunSeconds;campaign.breakout.Art.StyleActor(Game.player);Game.CompleteCampaign();campaign.Controls.ClearInput();campaign.Save();Game.fx.Voice("victory");}
    private void UpdateWorld(float dt)=>Art.Tick(clock,dt);
}

public sealed class LifelineWarden : MonoBehaviour
{
    private enum Phase { Hunt, Burst, Windup, Rush, Shockwave, Stagger }
    public LifelineMission Mission;
    public EscapeActor Actor;
    public int Plates=2;
    public float Exposure;
    public bool Exposed=>Exposure>0||Plates==0;
    public string AttackName {get; private set;}="SHIELDED";
    private bool Enraged=>Plates<2;
    private Phase phase;
    private float timer,shotDelay,strafeSide=1,ringRadius,lureTime;
    private int rounds;
    private bool rushNext,engaged,wasLuring;
    private Vector3 rushDirection;
    private LineRenderer warning,ring;
    private const float RushTime=.62f;
    private float RushSpeed=>Enraged?19:16;
    private float HuntSpeed=>Enraged?9.5f:7.8f;

    public void Initialize(LifelineMission m,EscapeActor actor)
    {
        Mission=m;Actor=actor;actor.warden=this;
        actor.model.localScale=Vector3.one*1.2f;
        actor.motor.height=2.5f;actor.motor.radius=.7f;actor.motor.center=Vector3.up*1.25f;
        m.Art.Armor(actor.model);
        warning=Warning("Warden attack warning",2,.14f,.65f);
        ring=Warning("Warden impact radius",40,.15f,.15f);
        ring.loop=true;
        Hunt(.85f);
    }

    private LineRenderer Warning(string label,int count,float start,float end)
    {
        var line=new GameObject(label).AddComponent<LineRenderer>();
        line.transform.SetParent(transform);
        line.sharedMaterial=Mission.Art.Warning;
        line.positionCount=count;line.startWidth=start;line.endWidth=end;
        line.enabled=false;
        return line;
    }

    public void StopVisuals(){if(warning!=null)warning.enabled=false;if(ring!=null)ring.enabled=false;}
    public float FilterDamage(float amount)
    {
        if(!Exposed)return 0;
        float max=Plates==1?Mathf.Max(0,Actor.health-Actor.MaxHealth*.5f):Actor.health;
        float damage=Mathf.Min(max,amount*1.35f);
        if(Plates==1&&damage>=max)Exposure=0;
        return damage;
    }

    public void CargoImpact()
    {
        Plates=Mathf.Max(0,Plates-1);Exposure=9;
        Stagger(1.35f);
        Actor.health=Mathf.Max(0,Actor.health-100);Actor.LastHit=Time.time;
        if(Actor.health<=0){Actor.health=1;Actor.Damage(2,transform.position);}
    }

    private void Hunt(float seconds)
    {
        StopVisuals();phase=Phase.Hunt;timer=seconds;
        AttackName=Enraged?"ENRAGED":"HUNTING";
    }
    private void Stagger(float seconds)
    {
        StopVisuals();phase=Phase.Stagger;timer=seconds;
        AttackName=Exposed?"EXPOSED":"STAGGERED";
    }
    private static Vector3 Flat(Vector3 v){v.y=0;return v;}
    private void Face(Vector3 direction,float dt)
    {
        if(direction.sqrMagnitude>.001f)
            transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(direction),1-Mathf.Exp(-15*dt));
    }

    // Constrain the requested motion before collision resolution. Never teleport through cover.
    private void Move(Vector3 velocity,float dt)
    {
        if(dt<=0)return;
        var local=transform.position-Mission.Origin;
        var next=local+velocity*dt;
        velocity.x=(Mathf.Clamp(next.x,-14,14)-local.x)/dt;
        velocity.z=(Mathf.Clamp(next.z,115,144)-local.z)/dt;
        Actor.Move(velocity,dt);
    }
    private void Pursue(Vector3 target,Vector3 delta,float dt,bool strafe)
    {
        var local=target-Mission.Origin;
        local.x=Mathf.Clamp(local.x,-13.8f,13.8f);
        local.z=Mathf.Clamp(local.z,115,144);
        Vector3 goal=Mission.Origin+local;
        if(!strafe)
        {
            float distance=Flat(goal-transform.position).magnitude;
            Move(distance>.15f?Actor.ChaseDirection(goal)*Mathf.Min(HuntSpeed,distance/dt):Vector3.zero,dt);
            return;
        }
        Vector3 side=Vector3.Cross(Vector3.up,delta.normalized)*strafeSide;
        // Keep close targets inside slam range while circling them.
        float spacing=phase==Phase.Burst?5:3.8f;
        Vector3 advance=delta.normalized*Mathf.Clamp((delta.magnitude-spacing)*.45f,-1,1);
        var before=transform.position;
        Move((side+advance).normalized*(Enraged?5.5f:4.4f),dt);
        if(Flat(transform.position-before).sqrMagnitude<dt*dt)strafeSide*=-1;
    }
    private void ShowLine(Vector3 offset)
    {
        Vector3 foot=transform.position+Vector3.up*.12f;
        warning.enabled=true;warning.SetPosition(0,foot);warning.SetPosition(1,foot+offset);
    }
    private Vector3 CraneApproach(Vector3 toPlayer)
    {
        // World navigation ignores actors. Pick a side of the player when
        // they stand between the Warden and the loading zone.
        var toCenter=Flat(Mission.DropCenter-transform.position);
        var forward=toCenter.normalized;
        float along=Vector3.Dot(toPlayer,forward);
        if(along<=0||along>=toCenter.magnitude)return Mission.DropCenter;
        var side=Vector3.Cross(Vector3.up,forward);
        float offset=Vector3.Dot(side,toPlayer);
        if(Mathf.Abs(offset)>=1.65f)return Mission.DropCenter;
        return Mission.Game.player.transform.position+side*(offset>0?-2.2f:2.2f);
    }
    private void PrepareSlam(float delay)
    {
        StopVisuals();phase=Phase.Shockwave;AttackName="SHOCKWAVE";
        timer=delay;ringRadius=Enraged?5.6f:4.8f;
        for(int i=0;i<ring.positionCount;i++)
        {
            float angle=i*Mathf.PI*2/ring.positionCount;
            ring.SetPosition(i,transform.position+new Vector3(Mathf.Sin(angle)*ringRadius,.12f,Mathf.Cos(angle)*ringRadius));
        }
        ring.enabled=true;
    }
    private bool ClearToPlayer()=>Mission.Game.ClearSight(Actor.AimPoint, Mission.Game.player.AimPoint,Actor,Mission.Game.player);
    private bool CanImpact()=>Mission.Game.ClearSight(Actor.AimPoint-Vector3.up*.5f,Mission.Game.player.AimPoint-Vector3.up*.5f,Actor,Mission.Game.player);

    public void Tick(float dt)
    {
        if(!Actor.Alive||Mission.Step!=LifelineStep.Warden){StopVisuals();return;}
        if(dt<=0)return;
        var game=Mission.Game;
        var player=game.player.transform.position;
        var delta=Flat(player-transform.position);
        float distance=delta.magnitude;
        Exposure=Mathf.Max(0,Exposure-dt);
        if(!engaged)
        {
            if(distance>26||player.z<Mission.Origin.z+108)return;
            engaged=true;
        }
        timer-=dt;
        Face(phase==Phase.Windup||phase==Phase.Rush?rushDirection:delta,dt);
        if(phase==Phase.Stagger)
        {
            Move(Vector3.zero,dt);
            if(timer<=0)Hunt(.32f);
            return;
        }

        // Once the player catches the boss inside the marked area, preserve the
        // hit through the crane's descent even if the player immediately dodges.
        bool inside=Mission.InDropZone(transform.position);
        if(inside&&Mission.CraneFalling)
        {
            StopVisuals();AttackName="BRACING";Move(Vector3.zero,dt);
            return;
        }
        bool lure=Mission.Remote&&Plates>0&&Mission.CraneCooldown<=0&&Flat(player-Mission.DropCenter).sqrMagnitude<36;
        if(!lure){wasLuring=false;lureTime=0;}
        if(lure&&!wasLuring)
        {
            if(inside){wasLuring=true;PrepareSlam(1.25f);}
            else if(phase!=Phase.Rush)
            {
                lureTime+=dt;
                if(lureTime<3.8f)
                {
                    Hunt(.3f);Pursue(CraneApproach(delta),delta,dt,false);return;
                }
                // Don't abandon attacks indefinitely if the approach is blocked.
                wasLuring=true;
            }
        }

        switch(phase)
        {
            case Phase.Hunt:
                AttackName=Enraged?"ENRAGED":"HUNTING";
                bool clear=ClearToPlayer();
                Pursue(player,delta,dt,clear&&distance<6);
                if(timer>0||!clear||distance>21)return;
                if(distance<4.8f&&CanImpact()){PrepareSlam(.85f);rushNext=false;return;}
                if(rushNext&&distance<15&&CanImpact())
                {
                    rushDirection=delta.normalized;phase=Phase.Windup;timer=.58f;AttackName="CHARGE";rushNext=false;
                    ShowLine(rushDirection*RushSpeed*RushTime);
                }
                else
                {
                    phase=Phase.Burst;timer=.52f;shotDelay=0;rounds=Enraged?8:6;
                    AttackName="BURST";rushNext=true;strafeSide*=-1;
                }
                break;
            case Phase.Burst:
                if(!ClearToPlayer()||distance>24){Hunt(.2f);return;}
                Pursue(player,delta,dt,true);
                var aim=game.player.AimPoint;
                Actor.AimGunAt(aim);
                if(timer>0){ShowLine(Flat(player-transform.position));return;}
                warning.enabled=false;shotDelay-=dt;
                if(shotDelay>0)return;
                if(!ClearToPlayer()){Hunt(.2f);return;}
                game.GunProjectile(Actor,aim,Enraged?39:35,Enraged?16:15);
                Actor.MuzzleTime=.085f;Actor.attackPose=.15f;
                game.fx.Sound(EscapeSound.Shot,transform.position,.55f);
                shotDelay+=Enraged?.11f:.13f;
                if(--rounds<=0)Hunt(Enraged?.55f:.75f);
                break;
            case Phase.Windup:
                Move(Vector3.zero,dt);
                if(timer<=0){StopVisuals();phase=Phase.Rush;timer=RushTime;}
                break;
            case Phase.Rush:
                var start=transform.position;
                Move(rushDirection*RushSpeed,dt);
                if(Flat(player-transform.position).sqrMagnitude<4&&CanImpact())
                {
                    game.DamagePlayer(Enraged?38:33);Stagger(.45f);
                }
                else if(timer<=0||Vector3.Dot(transform.position-start,rushDirection)<RushSpeed*dt*.35f)
                    Stagger(.42f);
                break;
            case Phase.Shockwave:
                Move(Vector3.zero,dt);
                if(timer>0)return;
                if(distance<ringRadius&&CanImpact())game.DamagePlayer(Enraged?36:32);
                game.fx.Sound(EscapeSound.Punch,transform.position,.8f);
                for(int i=0;i<ring.positionCount;i+=4)game.fx.Burst(ring.GetPosition(i),EscapeArt.Gold,2,.8f);
                Stagger(.5f);
                break;
        }
    }
}
