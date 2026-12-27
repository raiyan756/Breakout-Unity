using System.Collections.Generic;
using UnityEngine;

public enum DhakaFlightPhase { Takeoff, Battle, Approach, Landing, Landed }

// Corridor-based arcade flight. Route progress drives encounters, never a kill quota or idle timer.
public sealed class DhakaCampaignFlight : MonoBehaviour
{
    public DhakaMissionThree mission;
    public EscapeMission Game=>mission.Game;
    public EscapeAirCombat Air=>Game.air;
    public DhakaFlightPhase Phase {get;private set;}
    public int Wave {get;private set;}
    public float FlightSeconds {get;private set;}
    public float Speed {get;private set;}
    public float Travel {get;private set;}
    public float RouteLength {get;private set;}=6000;
    public float RouteProgress=>Mathf.Clamp01(Travel/RouteLength);
    public int CannonShots {get;private set;}
    public int MissilesFired {get;private set;}
    public int GoArounds {get;private set;}
    public int Formations {get;private set;}
    public int RadarLaunches {get;private set;}
    public EscapeFighter Ace {get;private set;}
    private bool Canyon=>Phase==DhakaFlightPhase.Battle&&RouteProgress>=.105f&&RouteProgress<.26f;
    private bool Squall=>Phase==DhakaFlightPhase.Battle&&RouteProgress>=.59f&&RouteProgress<.67f;
    private float CanyonCenter=>Mathf.Sin((Travel-750)*.008f)*28;
    private float hazardWait;
    private string CanyonCue{
        get{
            float drift=Air.plane.position.x-CanyonCenter;
            if(Air.plane.position.y>62||Mathf.Abs(drift)<29)return "Canyon   /   Stay above 62 m";
            return drift>0?"Canyon   /   Steer left or climb":"Canyon   /   Steer right or climb";
        }
    }
    public bool RadarZone=>Phase==DhakaFlightPhase.Battle&&RouteProgress>=.30f&&RouteProgress<.58f;
    public bool RadarSafe=>Air.plane!=null&&(Air.plane.position.y<38||Air.plane.position.x< -62);
    public bool Overheated {get;private set;}
    public bool Boosting=>boostTime>0&&Phase==DhakaFlightPhase.Battle;
    public float BoostCooldown {get;private set;}
    public int Living {get{int n=0;foreach(var e in Air.enemies)if(e!=null&&e.Alive&&!e.Retreating)n++;return n;}}
    public Vector3 Forward=>Quaternion.Euler(0,steering.x*32,0)*Vector3.forward;
    public Vector3 Destination=>Phase>=DhakaFlightPhase.Approach?new Vector3(0,12,landingZ):Air.plane!=null?new Vector3(0,20,Air.plane.position.z+Mathf.Max(420,RouteLength-Travel)):mission.Point(0,103);
    public bool CanLand=>Air.plane!=null&&Phase==DhakaFlightPhase.Approach&&Mathf.Abs(Air.plane.position.x)<10&&Air.plane.position.y<=25&&Mathf.Abs(steering.x)<.35f&&Speed<30&&landingZ-Air.plane.position.z<130&&landingZ-Air.plane.position.z>15;
    public string Objective=>Phase switch {
        DhakaFlightPhase.Takeoff=>"Runway departure · assisted takeoff",
        DhakaFlightPhase.Battle=>Canyon?CanyonCue:Squall?"Storm   /   Correct the drift":RadarZone?"Radar · fly low or go west":Ace!=null&&Ace.Alive?"Defeat ACE · reach Haven":"Haven airstrip · "+Mathf.CeilToInt(Mathf.Max(0,RouteLength-Travel))+" m",
        DhakaFlightPhase.Approach=>"Haven · "+Mathf.Max(0,Mathf.CeilToInt(landingZ-Air.plane.position.z))+" m · "+ApproachCue,
        DhakaFlightPhase.Landing=>"Landing assist · touchdown",
        _=>"Haven reached"
    };
    public string Hint=>Phase switch {
        DhakaFlightPhase.Takeoff=>"Auto climb. Steer with the stick. Wait for full lock to fire a missile.",
        DhakaFlightPhase.Battle=>Canyon?"Fly above the ridge or follow the center of the canyon.":Squall?"Counter the crosswind with the stick.":RadarZone?"Fly below 38 m OR left of the blue beacons to avoid radar missiles.":Ace!=null&&Ace.Alive?"ACE evades locks. Track the diamond, fire when LOCKED, and flare incoming missiles.":"Stick: steer / climb. Lock for MISSILE. FLARE counters missiles; BOOST gains speed.",
        DhakaFlightPhase.Approach=>"Line up below 25 m. Release the stick and tap LAND.",
        DhakaFlightPhase.Landing=>"Landing assist is active. Gear down; weapons safe.",
        _=>"Mission complete. Progress saved."
    };
    // One reusable rendering for the optional bonuses. Coordinates use route distance.
    private static readonly Vector3[] supplyPoints={
        new Vector3(-22,52,950),new Vector3(18,45,3790),new Vector3(-26,69,5260)
    };
    private int nextSupply;
    public int Supplies {get;private set;}
    public string ApproachCue {
        get{
            if(CanLand)return "TAP LAND";
            var p=Air.plane.position;
            if(landingZ-p.z<=15)return "GO AROUND";
            if(Mathf.Abs(p.x)>=10)return p.x>0?"MOVE LEFT":"MOVE RIGHT";
            if(p.y>25)return "DESCEND";
            if(Mathf.Abs(steering.x)>=.35f)return "CENTER STICK";
            return "HOLD LINE";
        }
    }
    private void UpdateSupply(Vector3 previous)
    {
        if(nextSupply>=supplyPoints.Length)return;
        var target=supplyPoints[nextSupply];
        float gap=target.z-Travel;
        if(gap>400)return;
        var ring=mission.Art.SupplyRing;
        var p=Air.plane.position;
        if(gap>0){
            if(!ring.gameObject.activeSelf){
                ring.gameObject.SetActive(true);
                mission.campaign.Tell("Optional green ring · hull repair + resupply",3);
            }
            ring.position=new Vector3(target.x,target.y,p.z+gap);
            ring.rotation=Quaternion.AngleAxis(FlightSeconds*32,Vector3.forward);
            return;
        }
        // Sample the intersection, even when a slow frame overshoots the hoop.
        Vector3 crossing=Vector3.Lerp(previous,p,1+gap/Mathf.Max(.001f,p.z-previous.z));
        ring.gameObject.SetActive(false);
        nextSupply++;
        if(new Vector2(crossing.x-target.x,crossing.y-target.y).sqrMagnitude>16*16)return;
        Supplies++;
        Air.Health=Mathf.Min(240,Air.Health+35);
        Air.Missiles=Mathf.Min(6,Air.Missiles+2);
        BoostCooldown=0;
        Game.fx.Burst(p,mission.Art.White,8,3);
        mission.campaign.Tell("RESUPPLIED · Hull repaired · Boost ready",2.5f);
    }
    private void Reinforce(float dt)
    {
        if(aceSpawned&&(Ace==null||Ace.Alive||RouteProgress>=.925f))return;
        int alive=Living;
        int limit=aceSpawned?3:5;
        formationClock-=dt;
        if(alive==0)formationClock=Mathf.Min(formationClock,2.25f);
        if(formationClock>0||alive>=limit)return;
        SpawnFormation(Mathf.Min(2,limit-alive),false);
        formationClock=7.8f;
    }
    private float phaseTime,gunCooldown,missileCooldown,landingZ,formationClock,radarClock,reloadClock,boostTime;
    private Vector2 steering;
    private Vector3 landingStart,departureOffset;
    private Quaternion departureRotation;
    private float departureFov;
    private bool boardingCamera;
    private bool aceSpawned,radarAnnounced,checkpointSaved;
    private readonly List<EscapeProjectile> projectiles=new List<EscapeProjectile>(96);
    private readonly Queue<EscapeProjectile> spare=new Queue<EscapeProjectile>();
    public int ProjectileCapacity=>projectiles.Count;
    private Material hostileMaterial;
    public void Clear()
    {
        if(Game.air==null)return;
        foreach(var p in projectiles)if(p!=null){p.gameObject.SetActive(false);Destroy(p.gameObject);}projectiles.Clear();spare.Clear();
        if(hostileMaterial!=null)Destroy(hostileMaterial);hostileMaterial=null;
        if(Air.plane!=null){Air.plane.gameObject.SetActive(false);Destroy(Air.plane.gameObject);}Air.plane=null;Air.model=null;
        foreach(var e in Air.enemies)if(e!=null){e.gameObject.SetActive(false);Destroy(e.gameObject);}Air.enemies.Clear();Air.Target=null;Air.Lock=0;Air.MissileWarning=false;Ace=null;
        mission.Art.SupplyRing.gameObject.SetActive(false);mission.Art.FlightGround.gameObject.SetActive(false);mission.Art.LandingRunway.gameObject.SetActive(false);mission.Art.RadarRoute.gameObject.SetActive(false);
    }
    public void Begin(bool midway)
    {
        boardingCamera=!midway&&!Game.view.orthographic&&Vector3.Distance(Game.view.transform.position,mission.Point(0,103))<44;
        departureOffset=Game.view.transform.position-(mission.Origin+new Vector3(0,1.5f,103));
        departureRotation=Game.view.transform.rotation;
        departureFov=Game.view.fieldOfView;
        Clear();RenderSettings.fog=false;Supplies=0;nextSupply=midway?1:0;Game.player.model.gameObject.SetActive(false);Game.player.motor.enabled=false;mission.Parked.gameObject.SetActive(false);
        Air.plane=new GameObject("Haven fighter").transform;Air.plane.position=midway?new Vector3(0,60,mission.Origin.z+3200):mission.Origin+new Vector3(0,1.5f,103);
        Air.model=EscapeArt.Jet(Air.plane,false);mission.Art.Brighten(Air.model);
        hazardWait=0;Air.Health=240;Air.Heat=0;Air.Missiles=6;Air.Destroyed=0;Air.FlareCooldown=0;Air.RollCooldown=0;Air.RollTime=0;
        Phase=midway?DhakaFlightPhase.Battle:DhakaFlightPhase.Takeoff;phaseTime=0;FlightSeconds=0;Travel=midway?3100:0;RouteLength=6000;Wave=midway?2:0;
        gunCooldown=missileCooldown=boostTime=BoostCooldown=0;formationClock=7;radarClock=3;reloadClock=6;steering=Vector2.zero;
        CannonShots=MissilesFired=GoArounds=Formations=RadarLaunches=0;aceSpawned=radarAnnounced=Overheated=false;checkpointSaved=midway;Speed=midway?38:0;
        Game.SetStage(midway?EscapeStage.Dogfight:EscapeStage.Takeoff);Game.view.orthographic=false;Game.view.fieldOfView=62;Game.view.farClipPlane=1000;
        hostileMaterial=new Material(EscapeArt.Gold);hostileMaterial.color=new Color(1,.23f,.08f);
        for(int i=0;i<64;i++){var p=CreateProjectile();p.gameObject.SetActive(false);spare.Enqueue(p);}
        mission.Art.FlightGround.gameObject.SetActive(true);mission.Art.CanyonPass(Travel);mission.Art.TrackLandscape(Air.plane.position);if(midway)SpawnFormation(3,false);UpdateCamera(1,true);
    }
    public void Tick(EscapeCommand command,float dt)
    {
        if(Air.plane==null||!Game.Active)return;
        Game.Elapsed+=dt;phaseTime+=dt;gunCooldown-=dt;missileCooldown-=dt;Air.FlareCooldown=Mathf.Max(0,Air.FlareCooldown-dt);Air.RollCooldown=Mathf.Max(0,Air.RollCooldown-dt);Air.RollTime=Mathf.Max(0,Air.RollTime-dt);BoostCooldown=Mathf.Max(0,BoostCooldown-dt);boostTime=Mathf.Max(0,boostTime-dt);
        if(Phase==DhakaFlightPhase.Takeoff){
            Speed=Mathf.Lerp(12,38,Mathf.Clamp01(phaseTime/6));var p=Air.plane.position;p.z+=Speed*dt;p.y=Mathf.Lerp(1.5f,60,Mathf.SmoothStep(0,1,Mathf.Clamp01((phaseTime-1)/5)));Air.plane.position=p;Air.model.localRotation=Quaternion.Euler(-12,0,0);
            if(phaseTime>=6){Phase=DhakaFlightPhase.Battle;phaseTime=0;Game.SetStage(EscapeStage.Dogfight);mission.Art.FlightGround.gameObject.SetActive(true);SpawnFormation(3,false);mission.campaign.Tell("CONTROL: Interceptors ahead. Lock on and defend yourself.",4);}
        }else if(Phase==DhakaFlightPhase.Landing){
            float t=Mathf.Clamp01(phaseTime/9);float range=landingZ+120-landingStart.z;
            float tangent=26*9/range;
            float smooth=t*t*(3-2*t)+tangent*t*(1-t)*(1-t);
            var end=new Vector3(0,1.5f,landingZ+120);
            var p=Vector3.Lerp(landingStart,end,smooth);
            p.y=Mathf.SmoothStep(landingStart.y,1.5f,Mathf.Min(1,t/.55f));
            Air.plane.position=p;
            if(phaseTime>=5&&phaseTime-dt<5)mission.campaign.Tell("BROTHER · I can see you! Welcome home, Ryan.",4);
            Air.model.localRotation=Quaternion.Slerp(Air.model.localRotation,Quaternion.identity,dt*5);Speed=range/9*(6*t*(1-t)+tangent*(1-t)*(1-3*t));SetGear(true);if(t>=1){Phase=DhakaFlightPhase.Landed;mission.Complete();}
        }else if(Phase!=DhakaFlightPhase.Landed){
            if(Air.plane.position.y<=1.1f){Air.Health=0;Game.fx.Burst(Air.plane.position,EscapeArt.Gold,12,5);Game.Fail("Aircraft lost","Terrain impact. Retry your flight checkpoint.");return;}
            if(command.sprint&&BoostCooldown<=0&&Phase==DhakaFlightPhase.Battle){boostTime=2;BoostCooldown=7;}
            steering=Vector2.Lerp(steering,Vector2.ClampMagnitude(command.move,1),1-Mathf.Exp(-dt*5.5f));Speed=Mathf.MoveTowards(Speed,Phase==DhakaFlightPhase.Approach?26:Boosting?58:38,dt*20);
            var previous=Air.plane.position;var p=previous;float forwardSpeed=Speed*Mathf.Cos(steering.x*32*Mathf.Deg2Rad);p+=new Vector3(steering.x*(Boosting?24:32),steering.y*24,forwardSpeed)*dt;
            if(Squall)p.x+=Mathf.Sin(FlightSeconds*1.38f)*dt*12;
            p.x=Mathf.Clamp(p.x,-100,100);p.y=Mathf.Clamp(p.y,0,125);Air.plane.position=p;
            if(p.y<=1.1f){Air.Health=0;Game.fx.Burst(p,EscapeArt.Gold,12,5);Game.Fail("Aircraft lost","Terrain impact.");return;}
            if(p.y<12&&previous.y>=12)mission.campaign.Tell("PULL UP",1.5f);
            hazardWait-=dt;
            if(Canyon&&Travel>=750&&p.y<62&&Mathf.Abs(p.x-CanyonCenter)>45&&hazardWait<=0){
                hazardWait=1.6f;Air.Damage(18);mission.campaign.Tell("Ridge  /  Climb above 62 m",1.25f);
                if(!Game.Active)return;
            }
            if(command.dodge&&Air.RollCooldown<=0){Air.RollTime=.8f;Air.RollCooldown=4;Game.fx.Sound(EscapeSound.Whoosh,p,.35f);}
            float roll=Air.RollTime>0?(1-Air.RollTime/.8f)*360:-steering.x*42;Air.model.localRotation=Quaternion.Euler(-steering.y*18,steering.x*32,roll);SetGear(false);
            if(Phase==DhakaFlightPhase.Battle){
                FlightSeconds+=dt;Travel+=forwardSpeed*dt;mission.Art.CanyonPass(Travel);UpdateSupply(previous);Weapons(command,dt);foreach(var e in Air.enemies)if(e!=null&&e.Alive)e.Tick(dt);
                if(!Game.Active)return;
                if(RadarZone&&!radarAnnounced){radarAnnounced=true;mission.campaign.Tell("CONTROL: Radar ahead. Below 38 m or west of the blue beacons!",5);}
                mission.Art.RadarRoute.gameObject.SetActive(RadarZone);mission.Art.RadarRoute.position=new Vector3(-68,38,p.z+100);
                if(RadarZone&&!RadarSafe){radarClock-=dt;if(radarClock<=0){radarClock=4.5f;RadarLaunches++;var missile=Game.Projectile(new Vector3(65,5,p.z+150),p,74,18,true,true,true);missile.target=Air.plane;Game.fx.Sound(EscapeSound.Alarm,p,.25f);}}else radarClock=2;
                if(!checkpointSaved&&RouteProgress>=.52f){checkpointSaved=true;mission.Checkpoint(3);Air.Health=Mathf.Min(240,Air.Health+60);mission.campaign.Tell("CONTROL: Radar exit checkpoint saved. Haven is ahead.",4);}
                if(!aceSpawned&&RouteProgress>=.67f){aceSpawned=true;SpawnFormation(3,true);mission.campaign.Tell("ACE SQUADRON INBOUND · defeat the leader to clear Haven",5);}
                Reinforce(dt);
                if(aceSpawned&&Ace!=null&&!Ace.Alive&&Travel>=RouteLength){Phase=DhakaFlightPhase.Approach;phaseTime=0;foreach(var e in Air.enemies)if(e!=null&&e.Alive)e.Retreating=true;SetApproach();ClearProjectiles();mission.campaign.Tell("HAVEN: Airspace clear. Align with the runway and descend.",5);}
            }else if(Phase==DhakaFlightPhase.Approach){
                foreach(var e in Air.enemies)if(e!=null&&e.Alive)e.Tick(dt);
                if(command.interact&&CanLand)Land();else if(Air.plane.position.z>landingZ-10){GoArounds++;SetApproach();mission.campaign.Tell("HAVEN: Go around. Center your wings and try the marked approach.",4);}
            }
        }
        mission.Art.TrackLandscape(Air.plane.position);UpdateCamera(dt,false);Air.MissileWarning=false;
        foreach(var p in projectiles)if(p!=null&&p.gameObject.activeSelf&&p.hostile&&p.missile)Air.MissileWarning=true;
        foreach(Transform part in Air.model)if(part.name=="Exhaust")part.localScale=new Vector3(.4f,.4f,Phase==DhakaFlightPhase.Landed?.1f:(Boosting?3.2f:1.7f)+Mathf.Sin(Game.Elapsed*30)*.15f);
    }
    private bool InLockCone(EscapeFighter e,float dot)=>e!=null&&e.Alive&&!e.Retreating&&Vector3.Distance(e.transform.position,Air.plane.position)<220&&Vector3.Dot(Forward,(e.transform.position-Air.plane.position).normalized)>dot;
    public void PressCannon(Vector2 stick=default)
    {
        if(Phase!=DhakaFlightPhase.Battle||Overheated)return;
        gunCooldown=.11f;Air.Heat=Mathf.Min(1,Air.Heat+.055f);if(Air.Heat>=.98f)Overheated=true;CannonShots++;
        // Flight uses pitch and yaw, not a flat ground bearing. When a thumb
        // reverses, don't let the previous lock or smoothed bank pull the shot back.
        bool manual=stick!=Vector2.zero;
        Vector3 axis=manual?Quaternion.Euler(-stick.y*18,stick.x*32,0)*Vector3.forward:Forward;
        var origin=Air.plane.position+axis*4;
        var aim=origin+axis*176;
        if(!manual&&InLockCone(Air.Target,.88f)){
            float lead=Vector3.Distance(Air.Target.transform.position,Air.plane.position)/200;
            aim=Air.Target.transform.position+Air.Target.Velocity*lead;
        }
        Game.Projectile(origin,aim,215,22,false,true);
        Game.fx.Sound(EscapeSound.Shot,Air.plane.position,.12f);
    }
    private void Weapons(EscapeCommand command,float dt)
    {
        EscapeFighter candidate=null;float best=.86f;foreach(var e in Air.enemies)if(InLockCone(e,.86f)){float dot=Vector3.Dot(Forward,(e.transform.position-Air.plane.position).normalized);if(dot>best){best=dot;candidate=e;}}
        if(!InLockCone(Air.Target,.78f)){Air.Target=candidate;Air.Lock=0;}Air.Lock=Air.Target!=null?Mathf.Min(1,Air.Lock+dt/1.05f):0;
        Air.Heat=Mathf.Max(0,Air.Heat-dt*(command.fire?.15f:.45f));if(Overheated&&Air.Heat<.28f)Overheated=false;
        if(command.fire&&gunCooldown<=0)PressCannon();
        if(command.missile&&missileCooldown<=0&&Air.Missiles>0&&Air.Target!=null&&Air.Lock>=1){missileCooldown=1.2f;Air.Missiles--;MissilesFired++;var p=Game.Projectile(Air.plane.position+Forward*4,Air.Target.transform.position,145,125,false,true,true);p.target=Air.Target.transform;Game.fx.Sound(EscapeSound.Whoosh,Air.plane.position,.35f);}
        reloadClock-=dt;if(reloadClock<=0){reloadClock=6;Air.Missiles=Mathf.Min(6,Air.Missiles+1);}
        if(command.flare&&Air.FlareCooldown<=0){Air.FlareCooldown=5;foreach(var p in projectiles)if(p!=null&&p.gameObject.activeSelf&&p.hostile&&p.missile)p.Despawn();Game.fx.Burst(Air.plane.position-Vector3.forward*3,EscapeArt.Gold,8,3);Game.fx.Sound(EscapeSound.Whoosh,Air.plane.position,.25f);}
    }
    private void SpawnFormation(int count,bool ace)
    {
        // The final formation joins gradually, never exceeds six active fighters.
        if(ace){int retained=0;foreach(var e in Air.enemies)if(e!=null&&e.Alive){if(retained++>=3)e.Retreating=true;}}
        Wave++;Formations++;for(int i=0;i<count;i++){
            EscapeFighter e=null;foreach(var old in Air.enemies)if(old!=null&&old!=Ace&&!old.Alive){e=old;break;}
            if(e==null){e=new GameObject("Interceptor").AddComponent<EscapeFighter>();e.game=Game;e.model=EscapeArt.Jet(e.transform,true);mission.Art.Brighten(e.model);Air.enemies.Add(e);}
            int side=(i+Wave)%5-2;e.ResetFlight(ace&&i==0,side);e.name=e.ace?"ACE / Spectre":"Interceptor "+Wave+"-"+i;e.transform.position=Air.plane.position+new Vector3(side*35,12+i*9,260+i*24);e.gameObject.SetActive(true);if(e.ace)Ace=e;
        }
        if(!ace&&Wave>1)mission.campaign.Tell("CONTROL: New contacts approaching ahead.",2.5f);
    }
    private void SetApproach(){Air.Target=null;Air.Lock=0;Air.RollTime=0;landingZ=Air.plane.position.z+420;mission.Art.LandingRunway.position=new Vector3(0,0,landingZ);mission.Art.LandingRunway.gameObject.SetActive(true);mission.Art.RadarRoute.gameObject.SetActive(false);}
    public void Land(){if(!CanLand)return;Phase=DhakaFlightPhase.Landing;phaseTime=0;landingStart=Air.plane.position;Air.RollTime=0;steering=Vector2.zero;ClearProjectiles();mission.campaign.Controls.ClearInput();}
    private void ClearProjectiles(){foreach(var p in projectiles)if(p!=null&&p.gameObject.activeSelf)p.Despawn();}
    private EscapeProjectile CreateProjectile(){var t=EscapeArt.Part(null,"Pooled flight projectile",Vector3.zero,Vector3.one,EscapeArt.Gold);var p=t.gameObject.AddComponent<EscapeProjectile>();p.game=Game;p.Pool=this;projectiles.Add(p);return p;}
    public EscapeProjectile Shot(Vector3 origin,Vector3 target,float speed,float damage,bool hostile,bool missile){var p=spare.Count>0?spare.Dequeue():CreateProjectile();p.transform.position=origin;p.transform.localScale=missile?new Vector3(.22f,.22f,1.5f):new Vector3(.14f,.14f,1.1f);p.GetComponent<Renderer>().sharedMaterial=hostile?hostileMaterial:EscapeArt.Gold;p.target=null;p.direction=(target-origin).normalized;p.speed=speed;p.damage=damage;p.hostile=hostile;p.airborne=true;p.missile=missile;p.life=missile?6:3;p.gameObject.SetActive(true);return p;}
    public void Recycle(EscapeProjectile p){if(!p.gameObject.activeSelf)return;p.gameObject.SetActive(false);p.target=null;spare.Enqueue(p);}
    private void SetGear(bool on){foreach(Transform p in Air.model)if(p.name=="Landing gear")p.gameObject.SetActive(on);}
    private void UpdateCamera(float dt,bool snap)
    {
        var cam=Game.view;
        float pan=Phase>=DhakaFlightPhase.Landing?Mathf.SmoothStep(0,1,(phaseTime-4)/5):0;
        var point=Air.plane.position+Vector3.Lerp(new Vector3(steering.x*1.7f,5.12f+steering.y*1.33f,-17.4f-(Boosting?1.45f:0)),new Vector3(-16,4,-7),pan);
        var look=Quaternion.Slerp(Quaternion.LookRotation(new Vector3(steering.x*5,-5+steering.y*4,87)),Quaternion.LookRotation(new Vector3(16,-1.2f,7)),pan);
        if(boardingCamera&&Phase==DhakaFlightPhase.Takeoff&&phaseTime<1.45f){
            float blend=Mathf.SmoothStep(0,1,phaseTime/1.45f);
            cam.transform.position=Vector3.Lerp(Air.plane.position+departureOffset,point,blend);
            cam.transform.rotation=Quaternion.Slerp(departureRotation,look,blend);
            cam.fieldOfView=Mathf.Lerp(departureFov,56+(mission.campaign.Zoom-7.5f)*2.5f,blend);
            return;
        }
        cam.transform.position=snap?point:Vector3.Lerp(cam.transform.position,point,1-Mathf.Exp(-dt*9));
        cam.transform.rotation=snap?look:Quaternion.Slerp(cam.transform.rotation,look,1-Mathf.Exp(-dt*10));
        cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,56+(mission.campaign.Zoom-7.5f)*2.5f+(Boosting?4:0),1-Mathf.Exp(-dt*6));
    }
}
