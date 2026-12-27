using System.Collections.Generic;
using UnityEngine;

public enum DhakaPowerStep { Checkpoint, Isolate, Depot, Fuse, Generator, Installing, StartGenerator, Defend, Exit, Complete }

public sealed class DhakaMissionTwo : MonoBehaviour
{
    public DhakaMissionOne campaign;
    public EscapeMission Game=>campaign.game;
    public DhakaRunState State=>campaign.State;
    public readonly Vector3 Origin=new Vector3(0,0,220);
    public Vector3 Point(float x,float z)=>Origin+new Vector3(x,1.05f,z);
    public Transform World,Gate,FuseCrate,GeneratorRotor,ElectricArcs;
    public Transform Tripwire;
    public DhakaPowerAtmosphere Atmosphere;
    public Renderer Water,PowerIndicator;
    public readonly List<Renderer> Lamps=new List<Renderer>();
    public readonly List<EscapeActor> Guards=new List<EscapeActor>();
    private readonly Dictionary<EscapeActor,int> groups=new Dictionary<EscapeActor,int>();
    public DhakaPowerStep Step {get;private set;}
    public bool BreakerOff {get;private set;}
    public bool FuseCollected {get;private set;}
    public bool FuseInstalled {get;private set;}
    public bool PowerOn {get;private set;}
    public float Progress {get;private set;}
    public float GateOpening {get;private set;}
    public int DefenseWave {get;private set;}
    public bool AlarmTriggered {get;private set;}
    public bool LaserLive=>Step==DhakaPowerStep.Depot&&!AlarmTriggered&&Game.Elapsed%4<2.5f;
    private float shockCooldown;
    private Vector3 safeGround;
    public bool InWater(Vector3 position){var p=position-Origin;return Mathf.Abs(p.x)<7.6f&&p.z>20&&p.z<27;}
    public bool LiveWater(Vector3 position)=>!BreakerOff&&InWater(position);
    public float MovementScale=>InWater(Game.player.transform.position)?.65f:1;
    public int Remaining(int group){int count=0;foreach(var guard in Guards)if(guard!=null&&guard.Alive&&groups[guard]==group)count++;return count;}
    public string Objective=>Step switch
    {
        DhakaPowerStep.Checkpoint=>"Clear checkpoint patrol ("+Remaining(0)+")",
        DhakaPowerStep.Isolate=>"Switch off the live feeder",
        DhakaPowerStep.Depot=>"Clear the fuse depot ("+Remaining(1)+")",
        DhakaPowerStep.Fuse=>"Collect the replacement fuse",
        DhakaPowerStep.Generator=>Remaining(2)>0?"Clear the power station ("+Remaining(2)+")":"Install the fuse in the generator",
        DhakaPowerStep.Installing=>"Installing fuse... "+Mathf.RoundToInt(Progress*100)+"%",
        DhakaPowerStep.StartGenerator=>"Start the generator",
        DhakaPowerStep.Defend=>"Wave "+DefenseWave+"/2: "+Remaining(3)+" raiders / "+Mathf.RoundToInt(Progress*100)+"%",
        DhakaPowerStep.Exit=>"Power restored! Reach the exit",
        _=>"Mission 2 Complete"
    };
    public Vector3 Target=>Step switch
    {
        DhakaPowerStep.Checkpoint=>GuardPoint(0,Point(3,13)),
        DhakaPowerStep.Isolate=>Point(-7,15),
        DhakaPowerStep.Depot=>GuardPoint(1,Point(6,40)),
        DhakaPowerStep.Fuse=>Point(6,40),
        DhakaPowerStep.Generator=>Remaining(2)>0?GuardPoint(2,Point(0,59)):Point(0,59),
        DhakaPowerStep.Installing or DhakaPowerStep.StartGenerator=>Point(0,59),
        DhakaPowerStep.Defend=>GuardPoint(3,Point(0,59)),
        _=>Point(0,85)
    };
    public string Hint=>Step switch
    {
        DhakaPowerStep.Checkpoint=>"Your earned weapon carries over from Mission 1. Use cover and collect supplies.",
        DhakaPowerStep.Isolate=>"Sparking water is live. Use the dry walkway or shut off the feeder before crossing.",
        DhakaPowerStep.Depot=>"Avoid the pulsing red tripwire: use the side lane or wait for it to go dark. An alarm brings another guard.",
        DhakaPowerStep.Fuse=>"Stand beside the marked crate and tap TAKE FUSE. This saves checkpoint 1.",
        DhakaPowerStep.Generator=>"Carry the fuse north. Clear the station, then use the generator panel.",
        DhakaPowerStep.Installing=>"Stay close for three seconds. Moving away cancels installation; you keep the fuse.",
        DhakaPowerStep.StartGenerator=>"Collect ammo before START POWER. Two waves attack from opposite sides; checkpoint 2 saves before the fight.",
        DhakaPowerStep.Defend=>"Stay within 12 m during startup. Clear both waves. The final armored raider takes more hits. Use cover and supplies.",
        DhakaPowerStep.Exit=>"Streetlights are on and the powered gate is opening. Follow the green exit marker.",
        _=>"Mission 3 unlocked. Your campaign progress is saved."
    };
    public void Build(){DhakaPowerWorld.Build(this);World.gameObject.SetActive(false);}
    public void Restore()
    {
        Guards.Clear();groups.Clear();int cp=State.missionTwoCheckpoint;
        BreakerOff=cp>=1;FuseCollected=cp>=1;FuseInstalled=cp>=2;PowerOn=false;Progress=0;GateOpening=0;shockCooldown=0;DefenseWave=0;AlarmTriggered=false;
        Step=cp==2?DhakaPowerStep.Defend:cp==1?DhakaPowerStep.Generator:DhakaPowerStep.Checkpoint;
        // Mission 2 is locked until the weapon has been earned in Mission 1.
        Game.HasGun=true;Game.Magazine=cp>0?State.powerCheckpointMagazine:State.campaignMagazine;Game.Reserve=cp>0?State.powerCheckpointReserve:State.campaignReserve;
        Game.ResetCampaignCombat();Game.Elapsed=0;Game.Kills=0;Game.Shots=0;Game.ShotsHit=0;
        Game.player.model.localRotation=Quaternion.identity;Game.player.attackPose=0;Game.player.hitPose=0;
        if(cp==0){Spawn(3,13,0,"Feeder guard east");Spawn(-5,16,0,"Feeder guard west");Spawn(-5,34,1,"Depot patrol west");Spawn(5,37,1,"Depot patrol east");}
        if(cp<2){Spawn(-5,56,2,"Station guard west");Spawn(5,60,2,"Station guard east");}
        else SpawnRaiders();
        Drop(-6,6,EscapeLootKind.Ammo);Drop(7,17,EscapeLootKind.Health);
        Drop(-8,32,EscapeLootKind.Health);Drop(-8,45,EscapeLootKind.Health);Drop(7,46,EscapeLootKind.Ammo);
        Drop(-7,59,EscapeLootKind.Ammo);Drop(8,65,EscapeLootKind.Health);Drop(-8,68,EscapeLootKind.Health);
        safeGround=Point(cp==0?0:-6,cp==0?3:cp==1?44:64);
        Game.Teleport(safeGround);Game.player.transform.rotation=Quaternion.identity;Gate.localPosition=new Vector3(0,2,77);
        UpdateWorld(0);
    }
    private EscapeActor Spawn(float x,float z,int group,string name)
    {
        var actor=Game.SpawnEnemy(Origin+new Vector3(x,0,z),true);actor.name=name;Guards.Add(actor);groups.Add(actor,group);return actor;
    }
    private void SpawnRaiders()
    {
        DefenseWave++;
        if(DefenseWave==1){Spawn(-8,52,3,"South raider west");Spawn(8,54,3,"South raider east");}
        else
        {
            Spawn(-8,71,3,"North flanker");var heavy=Spawn(8,71,3,"Armored grid enforcer");heavy.health=heavy.MaxHealth=135;heavy.model.localScale=Vector3.one*1.12f;heavy.motor.height=2.35f;heavy.motor.center=Vector3.up*1.175f;
            EscapeArt.Part(heavy.model,"Armored chest plate",new Vector3(0,1.25f,.25f),new Vector3(.55f,.48f,.15f),EscapeArt.Gold);
            EscapeArt.Part(heavy.model,"Armored visor",new Vector3(0,1.88f,.24f),new Vector3(.45f,.14f,.1f),EscapeArt.Gold);
            campaign.Tell("SECOND WAVE / Armored raider approaching from the north!",5);Game.fx.Sound(EscapeSound.Alarm,Game.player.transform.position,.4f);
        }
    }
    private void Drop(float x,float z,EscapeLootKind kind)=>Game.Drop(Origin+new Vector3(x,.25f,z),kind);
    public bool CanEngage(EscapeActor actor)
    {
        if(!groups.TryGetValue(actor,out int group))return false;
        if(Vector3.Distance(actor.transform.position,Game.player.transform.position)<6.5f)return true;
        return group==0||group==1&&Step>=DhakaPowerStep.Depot||group==2&&Step>=DhakaPowerStep.Generator||group==3&&Step>=DhakaPowerStep.Defend;
    }
    private Vector3 GuardPoint(int group,Vector3 fallback)
    {
        EscapeActor closest=null;float distance=float.MaxValue;
        foreach(var actor in Guards)if(actor.Alive&&groups[actor]==group){float d=Vector3.Distance(Game.player.transform.position,actor.transform.position);if(d<distance){distance=d;closest=actor;}}
        return closest!=null?closest.transform.position:fallback;
    }
    public void Tick(float dt)
    {
        shockCooldown-=dt;
        if(LiveWater(Game.player.transform.position)&&shockCooldown<=0)
        {
            shockCooldown=1.2f;Game.DamagePlayer(18);
            if(Game.Active){Game.Teleport(Point(0,18));campaign.Tell("LIVE WATER! Use the dry walkway or turn off the feeder.",5);}
        }
        if(!Game.Active)return;
        var position=Game.player.transform.position-Origin;
        if(LaserLive&&Mathf.Abs(position.x)<3.7f&&Mathf.Abs(position.z-31.5f)<.5f)
        {
            AlarmTriggered=true;Spawn(7,36,1,"Alarm response guard");campaign.Tell("TRIPWIRE ALARM! An extra guard is approaching.",5);Game.fx.Sound(EscapeSound.Alarm,Game.player.transform.position,.5f);
        }
        if(Step==DhakaPowerStep.Checkpoint&&Remaining(0)==0)Advance(DhakaPowerStep.Isolate);
        if(Step==DhakaPowerStep.Depot&&Remaining(1)==0)Advance(DhakaPowerStep.Fuse);
        if(Step==DhakaPowerStep.Installing)
        {
            if(Vector3.Distance(Game.player.transform.position,Point(0,59))>3){Progress=0;Advance(DhakaPowerStep.Generator);campaign.Tell("Installation paused. Bring the fuse back to the generator.");}
            else{Progress=Mathf.Min(1,Progress+dt/3);if(Progress>=1){FuseInstalled=true;Progress=0;Advance(DhakaPowerStep.StartGenerator);}}
        }
        if(Step==DhakaPowerStep.Defend)
        {
            if(Vector3.Distance(Game.player.transform.position,Point(0,59))<=12)Progress=Mathf.Min(1,Progress+dt/12);
            if(Remaining(3)==0&&DefenseWave==1)SpawnRaiders();
            if(Progress>=1&&Remaining(3)==0&&DefenseWave==2){PowerOn=true;Advance(DhakaPowerStep.Exit);campaign.Tell("POWER RESTORED  /  Exit gate opening",5);}
        }
        if(PowerOn)GateOpening=Mathf.Min(1,GateOpening+dt/2);
        UpdateWorld(dt);
        Vector3 local=Game.player.transform.position-Origin;
        if(local.y<-.8f||Mathf.Abs(local.x)>12.8f||local.z<0||local.z>90){Game.Teleport(safeGround);campaign.Tell("Returned to safe ground.");}
        if(Step==DhakaPowerStep.Exit&&GateOpening>=1&&local.z>=84&&Mathf.Abs(local.x)<5)Complete();
    }
    private bool Near(float x,float z)=>Vector3.Distance(Game.player.transform.position,Point(x,z))<2.8f;
    public string Context()
    {
        if(Step==DhakaPowerStep.Isolate&&Near(-7,15))return "ISOLATE POWER";
        if(Step==DhakaPowerStep.Fuse&&Near(6,40))return "TAKE FUSE";
        if(Step==DhakaPowerStep.Generator&&Remaining(2)==0&&Near(0,59))return "INSTALL FUSE";
        if(Step==DhakaPowerStep.StartGenerator&&Near(0,59))return "START POWER";
        return "";
    }
    public void Interact()
    {
        if(!Game.Active)return;
        string action=Context();
        if(action=="ISOLATE POWER"){BreakerOff=true;Advance(DhakaPowerStep.Depot);campaign.Tell("Feeder isolated. The water is safe to cross.",5);}
        else if(action=="TAKE FUSE"){FuseCollected=true;Advance(DhakaPowerStep.Generator);Checkpoint(1);}
        else if(action=="INSTALL FUSE"){Progress=0;Advance(DhakaPowerStep.Installing);}
        else if(action=="START POWER"){Progress=0;Advance(DhakaPowerStep.Defend);Checkpoint(2);SpawnRaiders();campaign.Tell("Generator starting. First wave approaching from the south!",5);}
        UpdateWorld(0);
    }
    private void Checkpoint(int checkpoint)
    {
        State.missionTwoCheckpoint=checkpoint;State.powerCheckpointMagazine=Game.Magazine;State.powerCheckpointReserve=Game.Reserve;
        safeGround=Point(-6,checkpoint==1?44:64);Game.player.health=100;campaign.Save();campaign.Tell("CHECKPOINT "+checkpoint+" SAVED",4);
    }
    private void Advance(DhakaPowerStep step){Step=step;campaign.Tell(Objective,4);Game.fx.Sound(EscapeSound.Success,Game.player.transform.position,.3f);}
    private void Complete()
    {
        Step=DhakaPowerStep.Complete;State.missionTwoComplete=true;State.unlockedMission=Mathf.Max(3,State.unlockedMission);
        State.airfieldMagazine=Game.Magazine;State.airfieldReserve=Game.Reserve;
        Game.CompleteCampaign();campaign.Controls.ClearInput();campaign.Save();Game.fx.Sound(EscapeSound.Success,Game.player.transform.position,.6f);
    }
    private void UpdateWorld(float dt)
    {
        Water.sharedMaterial=BreakerOff?EscapeArt.Glass:Atmosphere.LiveWaterMaterial;
        ElectricArcs.gameObject.SetActive(!BreakerOff);ElectricArcs.localScale=new Vector3(1,1+Mathf.Sin(Game.Elapsed*16)*.2f,1);
        Tripwire.gameObject.SetActive(LaserLive);
        FuseCrate.gameObject.SetActive(!FuseCollected);PowerIndicator.sharedMaterial=PowerOn?EscapeArt.Light:FuseInstalled?EscapeArt.Gold:EscapeArt.Red;
        Gate.localPosition=new Vector3(0,2-GateOpening*5,77);
        foreach(var lamp in Lamps)lamp.sharedMaterial=PowerOn?EscapeArt.Light:EscapeArt.Dark;
        if(FuseInstalled&&Step>=DhakaPowerStep.Defend)GeneratorRotor.Rotate(0,0,dt*(PowerOn?420:180));
    }
}
