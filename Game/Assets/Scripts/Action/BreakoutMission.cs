using System.Collections.Generic;
using UnityEngine;

public enum BreakoutStep { Escape, Guard, Weapon, Route, Ambush, Terminal, Defense, Opening, Captain, Exit, Complete }

public sealed class BreakoutMission : MonoBehaviour
{
    public DhakaMissionOne campaign;
    public EscapeMission Game=>campaign.game;
    public DhakaRunState State=>campaign.State;
    public Vector3 Point(float x,float z)=>campaign.Point(x,z);
    public BreakoutStep Step {get;private set;}
    public BreakoutWorld Art;
    public Transform World,Shutter,Gate,ExitGate,WarningLine;
    public Transform[] Traffic;
    public EscapeActor Guard;
    public BreakoutCaptain Captain;
    public readonly List<EscapeActor> Patrols=new List<EscapeActor>();
    public bool AlleyOpen {get;private set;}
    public bool TookAlley {get;private set;}
    public float DefenseTime {get;private set;}
    public float GateProgress {get;private set;}
    private float trafficTime,trafficCooldown,shutterProgress,exitProgress;
    private Vector3 safe;
    private float recovery;
    private Vector3 impactFrom;
    public int Remaining {get{int n=0;foreach(var e in Patrols)if(e!=null&&e.Alive)n++;return n;}}
    public string Objective=>Step switch {
        BreakoutStep.Escape=>"Leave the alley",BreakoutStep.Guard=>"Disarm the guard",BreakoutStep.Weapon=>"Collect the weapon",
        BreakoutStep.Route=>"Choose your route",BreakoutStep.Ambush=>"Survive the ambush",BreakoutStep.Terminal=>"Activate the gate",
        BreakoutStep.Defense=>"Hold the courtyard",BreakoutStep.Opening=>"Gate opening",BreakoutStep.Captain=>"Defeat the Captain",
        BreakoutStep.Exit=>"Reach the escape point",_=>"Breakout complete"
    };
    public string Hint=>Step switch {
        BreakoutStep.Escape=>"Full stick to sprint. Use the gap or vault.",BreakoutStep.Guard=>"Dodge the windup. Strike while he recovers.",
        BreakoutStep.Weapon=>"Stand by the drop and collect it.",BreakoutStep.Route=>"Traffic route: fast. Alley: open the shutter first.",
        BreakoutStep.Ambush=>"Keep moving between cover.",BreakoutStep.Terminal=>"Use the terminal beside the gate.",
        BreakoutStep.Defense=>"Clear the reinforcements while the gate powers up.",BreakoutStep.Captain=>"Dodge bursts and charges. Leave the shockwave ring. Ammo is on both sides; strike during EXPOSED.",
        BreakoutStep.Exit=>"Watch the final crossing, then sprint for the exit.",_=>"Progress saved."
    };
    public Vector3 Target {
        get {
            if(Step==BreakoutStep.Escape)return Point(2.5f,15);
            if(Step==BreakoutStep.Guard)return Guard.transform.position;
            if(Step==BreakoutStep.Weapon){foreach(var l in Game.loot)if(l!=null&&l.kind==EscapeLootKind.Weapon)return l.transform.position;}
            if(Step==BreakoutStep.Route)return Point(AlleyOpen?-12:12,52);
            if(Step==BreakoutStep.Ambush||Step==BreakoutStep.Defense){foreach(var e in Patrols)if(e.Alive)return e.transform.position;}
            if(Step==BreakoutStep.Captain)return Captain!=null?Captain.transform.position:Point(0,100);
            if(Step>=BreakoutStep.Exit)return Point(0,140);
            return Point(6,70);
        }
    }
    public void Build(){Art=gameObject.AddComponent<BreakoutWorld>();Art.Build(this);}
    public void Restore()
    {
        int cp=State.missionCheckpoint;Patrols.Clear();Captain=null;Guard=null;AlleyOpen=cp==2;TookAlley=false;DefenseTime=0;shutterProgress=AlleyOpen?1:0;trafficTime=0;trafficCooldown=1;recovery=0;GateProgress=cp==2?1:0;exitProgress=0;
        Game.HasGun=cp>0;Game.Magazine=cp>0?State.breakoutMagazine:0;Game.Reserve=cp>0?State.breakoutReserve:0;Game.ResetCampaignCombat();Game.Elapsed=0;
        Step=cp==2?BreakoutStep.Captain:cp==1?BreakoutStep.Route:BreakoutStep.Escape;
        safe=Point(0,cp==2?84:cp==1?25:3);Game.Teleport(safe);Game.player.transform.rotation=Quaternion.identity;Art.StyleActor(Game.player);
        if(cp==0){Guard=Spawn(0,18,false,"Street guard",165);Guard.dropsGun=true;}
        if(cp==2)SpawnCaptain();
        foreach(int z in new[]{25,57,83,118}){Game.Drop(Point(-8,z)+Vector3.down*.8f,EscapeLootKind.Ammo);Game.Drop(Point(8,z)+Vector3.down*.8f,EscapeLootKind.Health);}
        UpdateDoors();
    }
    private EscapeActor Spawn(float x,float z,bool ranged,string name,float hp)
    {
        var e=Game.SpawnEnemy(campaign.Origin+new Vector3(x,0,z),ranged);e.name=name;e.health=e.MaxHealth=hp;e.dropsGun=false;Art.StyleActor(e);return e;
    }
    private void Add(float x,float z,bool flanker=false){var e=Spawn(x,z,true,flanker?"Flanker":"Patrol",flanker?330:380);e.flanker=flanker;Patrols.Add(e);}
    private void SpawnCaptain(){var actor=Spawn(0,103,true,"Block Captain",1350);Captain=actor.gameObject.AddComponent<BreakoutCaptain>();Captain.Initialize(this,actor);Game.Drop(Point(-12,99)+Vector3.down*.8f,EscapeLootKind.Ammo);Game.Drop(Point(12,114)+Vector3.down*.8f,EscapeLootKind.Ammo);}
    public bool CanEngage(EscapeActor actor)=>actor==Guard?Step>=BreakoutStep.Guard:actor==Captain?.Actor?Step==BreakoutStep.Captain:Patrols.Contains(actor);
    public void Tick(float dt)
    {
        if(recovery>0){
            recovery=Mathf.Max(0,recovery-dt);
            float t=Mathf.SmoothStep(0,1,1-recovery/.52f);
            var target=Vector3.Lerp(impactFrom,Point(0,125),t);
            var shift=target-Game.player.transform.position;
            shift.y=0;Game.player.motor.Move(shift);
        }
        trafficTime+=dt;trafficCooldown-=dt;var p=Game.player.transform.position-campaign.Origin;
        for(int i=0;i<Traffic.Length;i++){
            bool final=i==2;float z=final?131:34+i*7;float x=final?Mathf.PingPong(trafficTime*6,36)-18:Mathf.PingPong(trafficTime*(i==0?5:4)+i*9,8)+9;
            Traffic[i].localPosition=new Vector3(x,0,z);
            if(trafficCooldown<=0&&Mathf.Abs(p.x-x)<2.5f&&Mathf.Abs(p.z-z)<1.5f){trafficCooldown=1.5f;Game.DamagePlayer(18);if(Game.Active){if(final){impactFrom=Game.player.transform.position;recovery=.52f;}else Game.Teleport(Point(10,29));campaign.Tell("Watch the traffic",2);}}
        }
        if(!Game.Active)return;
        if(AlleyOpen)shutterProgress=Mathf.Min(1,shutterProgress+dt);
        if(Step==BreakoutStep.Escape&&p.z>14){Step=BreakoutStep.Guard;campaign.Tell("Disarm the guard",2);}
        if(Step==BreakoutStep.Guard&&!Guard.Alive)Step=BreakoutStep.Weapon;
        if(Step==BreakoutStep.Weapon&&Game.HasGun){Step=BreakoutStep.Route;Checkpoint(1);}
        if(Step==BreakoutStep.Route&&p.z>49){TookAlley=p.x<0;Step=BreakoutStep.Ambush;Add(-7,58,true);Add(7,61);campaign.Tell("Ambush!",2);Game.fx.Voice("fight");}
        if(Step==BreakoutStep.Ambush&&Remaining==0){Step=BreakoutStep.Terminal;campaign.Tell("Gate terminal available",2);}
        if(Step==BreakoutStep.Defense){DefenseTime+=dt;if(DefenseTime>=14&&Remaining==0){Step=BreakoutStep.Opening;campaign.Tell("Gate opening",2);}}
        if(Step==BreakoutStep.Opening){GateProgress=Mathf.Min(1,GateProgress+dt/2);if(GateProgress>=1){Step=BreakoutStep.Captain;Checkpoint(2);SpawnCaptain();}}
        if(Step==BreakoutStep.Captain&&Captain!=null&&!Captain.Actor.Alive){Captain.StopVisuals();Step=BreakoutStep.Exit;campaign.Tell("Captain defeated. Get out!",3);Game.fx.Voice("victory");}
        if(Step==BreakoutStep.Exit){exitProgress=Mathf.Min(1,exitProgress+dt);if(p.z>138&&Mathf.Abs(p.x)<7)Complete();}
        if(p.y<-.8f||Mathf.Abs(p.x)>19.5f||p.z<0||p.z>145){Game.Teleport(safe);campaign.Tell("Returned to checkpoint",2);}
        UpdateDoors();
    }
    public string Context()
    {
        if(Step==BreakoutStep.Route&&!AlleyOpen&&Near(-14.4f,29))return "OPEN ALLEY";
        if(Step==BreakoutStep.Terminal&&Near(6,70))return "OPEN GATE";
        return "";
    }
    private bool Near(float x,float z)=>Vector3.Distance(Game.player.transform.position,Point(x,z))<2.8f;
    public void Interact(){if(!Game.Active)return;if(Context()=="OPEN ALLEY"){AlleyOpen=true;campaign.Tell("Alley unlocked",2);}else if(Context()=="OPEN GATE"){Step=BreakoutStep.Defense;DefenseTime=0;Add(-10,63,true);Add(10,65);Add(-6,72);campaign.Tell("Hold the courtyard",2);Game.fx.Voice("fight");}}
    private void Checkpoint(int cp){State.missionCheckpoint=cp;State.breakoutMagazine=Game.Magazine;State.breakoutReserve=Game.Reserve;safe=Point(0,cp==1?25:84);Game.player.health=100;campaign.Save();campaign.Tell("Checkpoint saved",2);}
    private void Complete(){Step=BreakoutStep.Complete;State.missionOneComplete=true;State.unlockedMission=Mathf.Max(2,State.unlockedMission);State.campaignMagazine=Game.Magazine;State.campaignReserve=Game.Reserve;Game.CompleteCampaign();campaign.Controls.ClearInput();campaign.Save();Game.fx.Voice("victory");}
    private void UpdateDoors(){Shutter.localPosition=new Vector3(-12,2-shutterProgress*5,36);Gate.localPosition=new Vector3(0,2-GateProgress*5,78);ExitGate.localPosition=new Vector3(0,2-exitProgress*5,122);}
}

public sealed class BreakoutCaptain : MonoBehaviour
{
    public BreakoutMission Mission;public EscapeActor Actor;public float Armor=240;
    public string AttackName {get;private set;}="HUNTING";public bool Vulnerable=>mode==3;
    public Vector3 LastShotOrigin {get;private set;}public Vector3 LastShotTarget {get;private set;}public Vector3 LastShotDirection {get;private set;}public int ShotsFired {get;private set;}public int Charges {get;private set;}public int Slams {get;private set;}
    private int mode,cycle,shots;private float clock,shotClock;private bool chargeHit;private Vector3 charge;private LineRenderer line,ring;
    public void Initialize(BreakoutMission mission,EscapeActor actor){Mission=mission;Actor=actor;actor.captain=this;actor.model.localScale=Vector3.one*1.25f;actor.motor.height=2.6f;actor.motor.radius=.65f;actor.motor.center=Vector3.up*1.3f;clock=.6f;line=Warning("Captain attack telegraph",2,.2f,.9f);ring=Warning("Captain shockwave warning",40,.13f,.13f);ring.loop=true;BreakoutWorld.Armor(actor.model,mission.Art);}
    private LineRenderer Warning(string name,int points,float start,float end){var l=new GameObject(name).AddComponent<LineRenderer>();l.transform.SetParent(transform);l.sharedMaterial=EscapeArt.Gold;l.positionCount=points;l.startWidth=start;l.endWidth=end;l.enabled=false;return l;}
    public void StopVisuals(){line.enabled=ring.enabled=false;}
    public float FilterDamage(float amount,Vector3 from){if(Armor<=0||Vulnerable)return amount;var d=from-transform.position;d.y=0;bool front=d.sqrMagnitude>.1f&&Vector3.Dot(transform.forward,d.normalized)>.15f;if(front){Armor=Mathf.Max(0,Armor-amount*.55f);return amount*.25f;}Armor=Mathf.Max(0,Armor-amount);return amount;}
    public void Tick(float dt)
    {
        var game=Mission.Game;if(!Actor.Alive){StopVisuals();return;}var d=game.player.transform.position-transform.position;d.y=0;clock-=dt;bool rage=Actor.health<Actor.MaxHealth*.5f;float radius=rage?5.5f:4.5f;
        if(mode==0){AttackName=rage?"ENRAGED":"HUNTING";Face(d,dt);if(d.magnitude>6)Actor.Move(Actor.ChaseDirection(game.player.transform.position)*(rage?8:6.5f),dt);else Actor.Move(Vector3.Cross(Vector3.up,d.normalized)*(Actor.spawn.x<=0?2.5f:-2.5f),dt);if(clock<=0){cycle++;mode=cycle%3==0?4:cycle%2==0?2:1;clock=mode==4?.85f:mode==2?.75f:.65f;charge=d.sqrMagnitude>.01f?d.normalized:transform.forward;shots=0;shotClock=0;chargeHit=false;AttackName=mode==4?"SHOCKWAVE":mode==2?"CHARGE":"BURST";}}
        else if(mode==1){if(clock>0&&d.sqrMagnitude>.01f)charge=d.normalized;line.enabled=clock>0;line.SetPosition(0,transform.position+Vector3.up*.12f);line.SetPosition(1,transform.position+charge*28+Vector3.up*.12f);Face(d,dt);Actor.AimGunAt(game.player.AimPoint);if(clock<=0){shotClock-=dt;if(shotClock<=0){shotClock=.14f;shots++;ShotsFired++;var target=game.player.AimPoint;var bullet=game.GunProjectile(Actor,target,32,14);LastShotOrigin=bullet.transform.position;LastShotTarget=target;LastShotDirection=bullet.direction;Actor.MuzzleTime=.09f;game.fx.Sound(EscapeSound.Shot,transform.position,.65f);}if(shots>=(rage?8:5))Recover(rage?.65f:.9f);}}
        else if(mode==2){line.enabled=clock>0;line.SetPosition(0,transform.position+Vector3.up*.12f);line.SetPosition(1,transform.position+charge*13+Vector3.up*.12f);Face(charge,dt);if(clock<=0){Actor.Move(charge*(rage?17:14),dt);if(!chargeHit&&d.magnitude<2.2f){chargeHit=true;game.DamagePlayer(32);game.fx.Shake(.25f);}if(clock<-.8f){Charges++;SlamEffect(1.8f);Recover(1.05f);}}}
        else if(mode==4){AttackName="SHOCKWAVE";ring.enabled=true;for(int i=0;i<40;i++){float a=i*Mathf.PI*2/40;ring.SetPosition(i,transform.position+new Vector3(Mathf.Sin(a)*radius,.1f,Mathf.Cos(a)*radius));}if(clock<=0){Slams++;if(d.magnitude<radius&&game.ClearSight(Actor.AimPoint,game.player.AimPoint,Actor,game.player))game.DamagePlayer(30);SlamEffect(radius);Recover(.9f);}}
        else {AttackName="EXPOSED";Actor.Move(Vector3.zero,dt);if(clock<=0){mode=0;clock=rage?.35f:.55f;}}
        Actor.attackPose=mode==1?.18f:0;var p=transform.position-Mission.campaign.Origin;if(Mathf.Abs(p.x)>17||p.z<84||p.z>119){Actor.motor.enabled=false;transform.position=Mission.campaign.Origin+new Vector3(Mathf.Clamp(p.x,-17,17),p.y,Mathf.Clamp(p.z,84,119));Actor.motor.enabled=true;}
    }
    private void Face(Vector3 d,float dt){if(d.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(d),dt*12);}
    private void SlamEffect(float radius){Mission.Game.fx.Shake(.24f);Mission.Game.fx.Sound(EscapeSound.Punch,transform.position,.8f);for(int i=0;i<12;i++){float a=i*Mathf.PI*2/12;Mission.Game.fx.Burst(transform.position+new Vector3(Mathf.Sin(a)*radius,.3f,Mathf.Cos(a)*radius),EscapeArt.Gold,2,.8f);}}
    private void Recover(float duration){mode=3;clock=duration;StopVisuals();AttackName="EXPOSED";}
}