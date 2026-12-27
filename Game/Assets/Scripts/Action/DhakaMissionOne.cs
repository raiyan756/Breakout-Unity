using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public enum DhakaMissionStep { Alley, Crossing, Guard, Weapon, GateGuard, Switch, Opening, Exit, Complete }

// Shared campaign input, camera and save coordinator. Both missions reuse the Adventure traveller.
[DefaultExecutionOrder(-50)]
public sealed class DhakaMissionOne : MonoBehaviour
{
    public EscapeMission game;
    public DhakaMissionTwo power;
    public LifelineMission lifeline;
    public DhakaMissionThree airfield;
    public BreakoutMission breakout;
    public Transform missionOneWorld;
    public int CurrentMission=>Mathf.Clamp(State.activeCampaignMission,1,20);
    public InlandJourney journey;
    public EclipseCampaign eclipse;
    public bool Second=>CurrentMission>10;
    public bool Inland=>CurrentMission>=3&&CurrentMission<=9;
    public string Title=>EclipseStory.Title(CurrentMission);
    public int CheckpointNumber=>Second||Inland?Run.checkpoint:CurrentMission==10?State.missionThreeCheckpoint:CurrentMission==2?State.missionTwoCheckpoint:State.missionCheckpoint;
    public ChapterRecord Run=>State.Record(CurrentMission);
    public void RecordHit(float damage){if(Run.running)Run.damage+=damage;}
    public bool FinishedRun(int number)=>IsCompleted(number)&&!State.Record(number).running;
    public bool Completed=>IsCompleted(CurrentMission);
    public bool MissionStarted=>Second||Inland?Run.started:CurrentMission==10?State.missionThreeStarted:CurrentMission==2?State.missionTwoStarted:State.campaignStarted;
    public bool IsCompleted(int n)=>n==1?State.missionOneComplete:n==2?State.missionTwoComplete:n==10?State.missionThreeComplete:(n>=3&&n<=9||n>=11&&n<=20)&&State.Record(n).complete;
    public bool CanStart(int n)=>n>=11&&n<=20?ChapterTwoOpen(n):n>=1&&n<=10&&(n==1||IsCompleted(n-1)||n==10&&State.legacyFlight);
    private bool ChapterTwoOpen(int n){
        for(int i=10;i<n;i++)if(!IsCompleted(i))return false;
        return true;
    }
    public DhakaMissionHud Controls {get;private set;}
    public DhakaMissionStep Step {get;private set;}
    public DhakaRunState State=>game.bridge.city.State;
    public readonly Vector3 Origin=new Vector3(0,0,110);
    public Vector3 Point(float x,float z)=>Origin+new Vector3(x,1.05f,z);
    public EscapeActor streetGuard, gateGuard;
    public readonly List<EscapeActor> gunEnemies=new List<EscapeActor>();
    public int CourtyardRemaining=>CountGunEnemies(false);
    public int GateRemaining=>CountGunEnemies(true);
    public int GunEnemiesRemaining=>CourtyardRemaining+GateRemaining;
    public Transform barrier, securityGate, targetMarker;
    public Transform[] cars;
    public bool MapOpen {get;private set;}
    public bool Home {get;private set;}=true;
    public bool Vaulting=>vaultTime>0;
    public float VaultLift=>Mathf.Sin(Mathf.PI*Mathf.Clamp01(vaultTime/.52f));
    public bool MobileLayout=true;
    public float Zoom {get;private set;}=8.5f;
    public string Notice="";
    public float NoticeUntil;
    public int SelectedMission=1;
    public float ActiveSeconds {get;private set;}
    private float trafficTime, trafficHitCooldown, vaultTime, gateProgress, saveTimer;
    private Vector3 vaultStart,vaultEnd,lastSafe;
    private bool ready;
    private Vector2 lastMove=Vector2.up;
    public string Objective=>Second?eclipse.Objective:Inland?journey.Objective:CurrentMission==1?breakout.Objective:CurrentMission==10?airfield.Objective:CurrentMission==2?lifeline.Objective:Step switch
    {
        DhakaMissionStep.Alley=>"Leave the alley",
        DhakaMissionStep.Crossing=>"Cross the street safely",
        DhakaMissionStep.Guard=>"Defeat the street guard",
        DhakaMissionStep.Weapon=>"Pick up the dropped weapon",
        DhakaMissionStep.GateGuard=>CourtyardRemaining>0?"Clear courtyard patrol ("+CourtyardRemaining+")":"Defeat gate guards ("+GateRemaining+")",
        DhakaMissionStep.Switch=>"Activate the gate switch",
        DhakaMissionStep.Opening=>"Wait for the gate to open",
        DhakaMissionStep.Exit=>"Reach the safe zone",
        _=>"Mission 1 Complete"
    };
    public Vector3 Target=>Second?eclipse.Target:Inland?journey.Target:CurrentMission==1?breakout.Target:CurrentMission==10?airfield.Target:CurrentMission==2?lifeline.Target:Step switch
    {
        DhakaMissionStep.Alley=>Point(3,17),
        DhakaMissionStep.Crossing=>Point(0,31),
        DhakaMissionStep.Guard=>streetGuard!=null?streetGuard.transform.position:Point(0,39),
        DhakaMissionStep.Weapon=>WeaponPoint(),
        DhakaMissionStep.GateGuard=>GunEnemyPoint(),
        DhakaMissionStep.Switch or DhakaMissionStep.Opening=>Point(5,68),
        _=>Point(0,83)
    };
    public string Hint=>Second?eclipse.Hint:Inland?journey.Hint:CurrentMission==1?breakout.Hint:CurrentMission==10?airfield.Hint:CurrentMission==2?lifeline.Hint:Step switch
    {
        DhakaMissionStep.Alley=>"Push the stick fully to sprint. Vault the low barrier or use the gap on the right.",
        DhakaMissionStep.Crossing=>"Watch both lanes. Cars hurt you. Wait for a gap, then sprint across.",
        DhakaMissionStep.Guard=>"Move close and hold PUNCH. Tap DODGE when the guard prepares an attack.",
        DhakaMissionStep.Weapon=>"Weapons must be earned. Stand near the drop and tap PICK UP.",
        DhakaMissionStep.GateGuard=>"Two patrols, then two gate guards. Use cover, FIRE and DODGE. Pick up health and ammo.",
        DhakaMissionStep.Switch=>"Go to the glowing switch beside the gate and tap OPEN GATE.",
        DhakaMissionStep.Opening=>"The gate is moving. Wait for the opening to clear.",
        DhakaMissionStep.Exit=>"Follow the green marker through the gate to safety.",
        _=>"Your progress is saved. Open the map to start Mission 2."
    };
    public void Build()
    {
        game.view=Camera.main;
        game.player=game.bridge.city.player.gameObject.AddComponent<EscapeActor>();game.player.Initialize(game,false,false,false);
        game.view.orthographic=true;game.view.orthographicSize=Zoom;game.view.farClipPlane=140;
        breakout=gameObject.AddComponent<BreakoutMission>();breakout.campaign=this;breakout.Build();
        power=gameObject.AddComponent<DhakaMissionTwo>();power.campaign=this;power.Build();
        lifeline=gameObject.AddComponent<LifelineMission>();lifeline.campaign=this;lifeline.Build();
        airfield=gameObject.AddComponent<DhakaMissionThree>();airfield.campaign=this;airfield.Build();
        eclipse=gameObject.AddComponent<EclipseCampaign>();eclipse.c=this;
        journey=gameObject.AddComponent<InlandJourney>();journey.c=this;
        Controls=gameObject.AddComponent<DhakaMissionHud>();Controls.mission=this;
        Application.targetFrameRate=60;QualitySettings.vSyncCount=0;QualitySettings.shadowDistance=35;
        Screen.sleepTimeout=SleepTimeout.NeverSleep;
        if(Application.isMobilePlatform){QualitySettings.antiAliasing=2;Screen.orientation=ScreenOrientation.LandscapeLeft;}
    }
    public void OpenCampaign()
    {
#if UNITY_EDITOR
        int preview=DhakaSaveStore.PreviewMission;
        if(preview>=1&&preview<=20){
            State.breakoutRevision=State.lifelineRevision=1;
            State.activeCampaignMission=preview;
            State.missionOneComplete=preview>1;State.missionTwoComplete=preview>2;State.missionThreeComplete=preview>10;
            for(int i=3;i<preview;i++)State.Record(i).complete=true;
        }
#endif
        State.UpgradeChapter();
        if(!CanStart(CurrentMission))State.activeCampaignMission=1;
        if(State.breakoutRevision==0){State.activeCampaignMission=1;State.missionCheckpoint=0;State.breakoutRevision=1;}
        if(State.lifelineRevision==0){State.missionTwoCheckpoint=0;State.lifelineRevision=1;}
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-m3-preview")>=0){State.activeCampaignMission=10;State.legacyFlight=true;State.missionOneComplete=State.missionTwoComplete=true;State.unlockedMission=Mathf.Max(3,State.unlockedMission);if(!State.missionThreeStarted){State.airfieldMagazine=12;State.airfieldReserve=72;}}
        RestoreCheckpoint();Home=true;game.Paused=true;ready=true;
    }
    public void StartMission(bool replay=false)
    {
        if(!CanStart(CurrentMission))return;
        if(Second||Inland){if(replay||!Run.started)Run.checkpoint=0;Run.started=true;}
        else if(CurrentMission==10){if(replay||!State.missionThreeStarted)State.missionThreeCheckpoint=0;State.missionThreeStarted=true;}
        else if(CurrentMission==2){if(replay||!State.missionTwoStarted)State.missionTwoCheckpoint=0;State.missionTwoStarted=true;}
        else{if(replay||!State.campaignStarted)State.missionCheckpoint=0;State.campaignStarted=true;}
        Run.Begin(replay,!replay&&game.Stage==EscapeStage.Lost&&!Home&&Run.running);
        Home=false;MapOpen=false;Controls.ClearInput();RestoreCheckpoint();Save();
        Tell(CheckpointNumber>0?"Checkpoint restored. You are ready to continue.":"MISSION "+CurrentMission+"  /  "+Title.ToUpperInvariant(),5);
        if(CheckpointNumber==0&&!game.Automated)Controls.BeginBriefing();
    }
    public bool StartNumber(int number,bool replay=false)
    {
        if(!CanStart(number))return false;
        State.activeCampaignMission=number;StartMission(replay);return true;
    }
    public void RestoreCheckpoint()
    {
        ClearAssist();
        eclipse.Clear();journey.Clear();airfield.Flight.Clear();airfield.Art.Apply(false);
        game.view.orthographic=true;game.view.farClipPlane=140;targetMarker.gameObject.SetActive(true);
        foreach(var enemy in game.enemies)if(enemy!=null){enemy.gameObject.SetActive(false);Destroy(enemy.gameObject);}game.enemies.Clear();
        foreach(var item in game.loot)if(item!=null)Destroy(item.gameObject);game.loot.Clear();
        foreach(var projectile in FindObjectsByType<EscapeProjectile>(FindObjectsSortMode.None)){projectile.gameObject.SetActive(false);Destroy(projectile.gameObject);}
        missionOneWorld.gameObject.SetActive(CurrentMission==1);power.World.gameObject.SetActive(false);lifeline.World.gameObject.SetActive(CurrentMission==2);airfield.World.gameObject.SetActive(CurrentMission==10);
        power.Atmosphere.Apply(false);
        if(CurrentMission==10)airfield.Art.Apply(true);
        vaultTime=0;ActiveSeconds=0;game.TestCommand=default;lastMove=Vector2.up;
        if(Second){eclipse.Restore();SnapCamera();return;}
        if(Inland){journey.Restore();SnapCamera();return;}
        if(CurrentMission==2){lifeline.Restore();SnapCamera();return;}
        if(CurrentMission==10){airfield.Restore();if(!airfield.Airborne)SnapCamera();else targetMarker.gameObject.SetActive(false);return;}
        breakout.Restore();breakout.Art.Apply();SnapCamera();
    }
    public void Tick()
    {
        if(!ready)return;
        var keyboard=Application.isMobilePlatform?null:Keyboard.current;
        if(Controls.BriefingOpen){if(keyboard!=null&&keyboard.escapeKey.wasPressedThisFrame)Controls.CloseBriefing();return;}
        if(!game.Automated&&keyboard!=null)
        {
            if(keyboard.escapeKey.wasPressedThisFrame){if(MapOpen)CloseMap();else if(!Home&&game.Stage<EscapeStage.Won)SetPaused(!game.Paused);}
            if(keyboard.mKey.wasPressedThisFrame&&!Home){if(MapOpen)CloseMap();else OpenMap();}
        }
        if(!game.Active){Controls.ClearInput();return;}
        float dt=Mathf.Min(Time.deltaTime,.05f);ActiveSeconds+=dt;if(Run.running)Run.seconds+=dt;trafficHitCooldown-=dt;
        var command=game.Automated?game.TestCommand:ReadInput();
        if(Second){eclipse.Tick(command,dt);if(game.Active)UpdateView(dt);return;}
        if(Inland){journey.Tick(command,dt);if(game.Active)UpdateView(dt);return;}
        if(command.interact)Interact();
        if(CurrentMission==10&&airfield.Airborne){targetMarker.gameObject.SetActive(false);airfield.Flight.Tick(command,dt);return;}
        if(CurrentMission==2)command.move*=lifeline.MovementScale;
        if(vaultTime>0)
        {
            vaultTime=Mathf.Max(0,vaultTime-dt);float t=1-vaultTime/.52f;
            game.Teleport(Vector3.Lerp(vaultStart,vaultEnd,t)+Vector3.up*(Mathf.Sin(t*Mathf.PI)*1.15f));
        }
        game.CampaignCombat(command,dt,!Vaulting);
        if(!game.Active)return;
        if(CurrentMission==2){lifeline.Tick(dt);UpdateView(dt);return;}
        if(CurrentMission==10){airfield.Tick(dt);UpdateView(dt);return;}
        breakout.Tick(dt);UpdateView(dt);
    }
    // A constant elevated angle keeps solid containers intact without pitch oscillation.
    // Frame the player, not the boss or animation bob; all camera work follows simulation.
    private readonly ChapterCamera lens=new ChapterCamera();
    private bool InVehicle=>Inland&&journey!=null&&journey.Driving;
    private void UpdateView(float dt)
    {
        targetMarker.position=Target-Vector3.up*.98f;
        targetMarker.localScale=Vector3.one*(1+Mathf.Sin(Time.time*3)*.08f);
        saveTimer+=dt;if(saveTimer>20){saveTimer=0;Save();}
    }
    private void LateUpdate()
    {
        if(ready&&game.Active&&!game.Flying){
            lens.Follow(this,Time.deltaTime,false);
            if(CurrentMission==18)eclipse.UpdateForeground(game.view.transform.position,Time.deltaTime);
            if(Home||MapOpen||Controls.BriefingOpen||Vaulting||InVehicle||
               Inland&&journey.TransitionActive||Second&&eclipse.Locked)ClearAssist();
            else if(Second&&eclipse.Riding)eclipse.PreviewVehicleAim(ToWorldDirection(Controls.Move));
            else if(game.HasGun)GroundTarget(ToWorldDirection(Controls.Move),Vector2.zero);
            else ClearAssist();
        }
    }
    private Vector2 ToWorldDirection(Vector2 input)
    {
        var camera=game.view.transform;
        var forward=Vector3.ProjectOnPlane(camera.forward,Vector3.up).normalized;
        var v=camera.right*input.x+forward*input.y;
        return new Vector2(v.x,v.z);
    }
    internal EscapeActor AssistedTarget {get;private set;}
    Vector2 previousStick;
    internal void ClearAssist(){AssistedTarget=null;previousStick=Vector2.zero;}
    internal bool InView(Vector3 point){
        var v=game.view.WorldToViewportPoint(point);
        return v.z>0&&v.x>0&&v.x<1&&v.y>0&&v.y<1;
    }
    internal bool KeepAssist(EscapeActor actor,Vector2 stick)=>
        actor==AssistedTarget&&Vector2.Dot(previousStick,stick.normalized)>.94f;
    internal EscapeActor RememberAssist(EscapeActor actor,Vector2 stick){
        AssistedTarget=actor;previousStick=stick.normalized;
        return actor;
    }
    // Re-evaluate on the actual tap as well as for the reticle. The reticle
    // can never authorize a shot at a dead, screened or out-of-cone target.
    internal EscapeActor GroundTarget(Vector2 stick,Vector2 manual){
        Vector3 origin=game.player.AimPoint;
        EscapeActor target=null;
        float best=float.PositiveInfinity;
        foreach(var e in game.enemies){
            if(e==null||!e.Alive||!e.gameObject.activeInHierarchy||!CanEngage(e)||
               Second&&eclipse.Protected(e)||Inland&&journey.Shielded(e))continue;
            var delta=e.AimPoint-origin;
            if(delta.sqrMagnitude>=19*19)continue;
            float score=EscapeCommand.AimScore(delta,stick,manual,KeepAssist(e,stick));
            if(score>=best||!InView(e.AimPoint))continue;
            // Match the horizontal path and layer mask used by Shoot, including
            // the first blocking surface. A visible head over a crate isn't enough.
            delta.y=0;
            if(!Physics.Raycast(origin,delta.normalized,out var hit,delta.magnitude+.1f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||
                hit.collider.GetComponentInParent<EscapeActor>()!=e)continue;
            target=e;best=score;
        }
        return RememberAssist(target,stick);
    }
    private void ResolveAim(ref EscapeCommand c)
    {
        Vector3 origin=game.player.AimPoint;
        var dir=c.move!=Vector2.zero?c.move.normalized:c.fireDirection!=Vector2.zero?c.fireDirection:lastMove;
        c.aim=origin+new Vector3(dir.x,0,dir.y)*30;
        if(game.HasGun&&!c.melee){
            if(c.fire||c.move==Vector2.zero){
                // The idle pose can use the previous preview. A shot always
                // validates the current input, line of sight and target health.
                var selected=c.fire?GroundTarget(c.move,c.fireDirection):AssistedTarget;
                if(selected!=null&&selected.Alive)c.aim=selected.AimPoint;
            }
            return;
        }
        if(!c.fire&&!c.melee&&c.move.sqrMagnitude>=.02f)return;
        float best=3.4f;
        foreach(var enemy in game.enemies){
            if(enemy==null||!enemy.Alive||!enemy.gameObject.activeInHierarchy||!CanEngage(enemy))continue;
            float distance=Vector3.Distance(enemy.AimPoint,origin);
            if(distance>=best||!game.ClearSight(origin,enemy.AimPoint,game.player,enemy))continue;
            best=distance;c.aim=enemy.AimPoint;
        }
    }

    // Execute a touch immediately. There is no queue, including during reload,
    // pause, scripted traversal, or an unavailable aircraft cannon.
    public void PressFire(Vector2 movement,Vector2 direction)
    {
        if(!ready||!game.Active||Home||MapOpen||Controls.BriefingOpen||Vaulting||
            Inland&&journey.TransitionActive||Second&&eclipse.Locked)return;
        if(game.Flying){
            if(CurrentMission==10)airfield.Flight.PressCannon(movement);
            return;
        }
        Vector2 move=ToWorldDirection(movement);
        // Sample once for this press. Screen-space steering has priority over
        // both thumb placement on FIRE and any previous target.
        var c=new EscapeCommand{fire=true,move=move,
            fireDirection=move!=Vector2.zero?move.normalized:ToWorldDirection(direction).normalized};
        if(InVehicle){journey.PressVehicleFire(c);return;}
        if(Second&&eclipse.Riding){eclipse.PressVehicleFire(c);return;}
        if(!game.HasGun){game.Punch();return;}
        if(game.ReloadRemaining>0)return;
        if(game.Magazine<=0){game.Reload();return;}
        ResolveAim(ref c);
        game.Shoot(c.aim,true);
    }
    public EscapeCommand ReadInput()
    {
        var c=Controls.ConsumeInput();var k=Application.isMobilePlatform?null:Keyboard.current;var mouse=Application.isMobilePlatform?null:Mouse.current;
        if(k!=null)
        {
            var move=new Vector2((k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0),(k.wKey.isPressed||k.upArrowKey.isPressed?1:0)-(k.sKey.isPressed||k.downArrowKey.isPressed?1:0));
            c.move=Vector2.ClampMagnitude(c.move+move,1);c.sprint|=k.leftShiftKey.isPressed||k.rightShiftKey.isPressed;
            c.melee|=k.fKey.isPressed;c.interact|=k.eKey.wasPressedThisFrame;c.reload|=k.rKey.wasPressedThisFrame;
            c.missile|=k.rKey.wasPressedThisFrame;c.flare|=k.qKey.wasPressedThisFrame;
            if(k.spaceKey.wasPressedThisFrame){if(CanVault())c.interact=true;else c.dodge=true;}
        }
        if(!game.Flying)c.fireDirection=ToWorldDirection(c.fireDirection).normalized;
        if(InVehicle||Second&&eclipse.Riding){
            if(mouse!=null&&!Controls.PointerOverUI){
                c.fire|=mouse.leftButton.wasPressedThisFrame;
                float scroll=mouse.scroll.ReadValue().y;
                if(Mathf.Abs(scroll)>0)ChangeZoom(scroll>0?-1:1);
            }
            return c;
        }
        if(CurrentMission==10&&airfield.Airborne){if(mouse!=null&&!Application.isMobilePlatform&&!Controls.PointerOverUI){c.fire|=mouse.leftButton.wasPressedThisFrame;c.missile|=mouse.rightButton.wasPressedThisFrame;float scroll=mouse.scroll.ReadValue().y;if(Mathf.Abs(scroll)>0)ChangeZoom(scroll>0?-1:1);}return c;}
        c.move=ToWorldDirection(c.move);
        if(c.move.sqrMagnitude>.02f)lastMove=c.move.normalized;
        ResolveAim(ref c);
        if(mouse!=null&&!Application.isMobilePlatform&&!Controls.PointerOverUI)
        {
            c.fire|=mouse.leftButton.wasPressedThisFrame;
            if(mouse.leftButton.isPressed){var ray=game.view.ScreenPointToRay(mouse.position.ReadValue());if(new Plane(Vector3.up,game.player.AimPoint).Raycast(ray,out float hit))c.aim=ray.GetPoint(hit);}
            float wheel=mouse.scroll.ReadValue().y;if(Mathf.Abs(wheel)>0)ChangeZoom(wheel>0?-1:1);
        }
        return c;
    }
    public bool CanEngage(EscapeActor enemy)=>Second?enemy.Alive&&enemy.gameObject.activeInHierarchy:Inland?journey.Engage(enemy):CurrentMission==1?breakout.CanEngage(enemy):CurrentMission==10?airfield.CanEngage(enemy):CurrentMission==2?lifeline.CanEngage(enemy):enemy==streetGuard?Step>=DhakaMissionStep.Guard:
        Step>=DhakaMissionStep.Guard&&Vector3.Distance(enemy.transform.position,game.player.transform.position)<6.5f ||
        Step>=DhakaMissionStep.GateGuard&&(!enemy.gateGuard||CourtyardRemaining==0);
    private int CountGunEnemies(bool atGate){int count=0;foreach(var enemy in gunEnemies)if(enemy!=null&&enemy.Alive&&enemy.gateGuard==atGate)count++;return count;}
    private EscapeActor AddGunEnemy(float x,float z,bool atGate,string name){var enemy=game.SpawnEnemy(Origin+new Vector3(x,0,z),true,atGate);enemy.name=name;gunEnemies.Add(enemy);return enemy;}
    private Vector3 GunEnemyPoint(){EscapeActor nearest=null;float distance=float.MaxValue;foreach(var enemy in gunEnemies)if(enemy.Alive&&CanEngage(enemy)){float d=Vector3.Distance(game.player.transform.position,enemy.transform.position);if(d<distance){distance=d;nearest=enemy;}}return nearest!=null?nearest.transform.position:Point(5,68);}
    private Vector3 WeaponPoint(){foreach(var item in game.loot)if(item!=null&&item.kind==EscapeLootKind.Weapon)return item.transform.position;return Point(0,39);}
    public bool CanVault()
    {
        if(CurrentMission!=1)return false;
        var p=game.player.transform.position-Origin;
        return !Vaulting&&breakout.Step==BreakoutStep.Escape&&p.x>-3.3f&&p.x<.9f&&p.z>8&&p.z<12.3f;
    }
    public string Context()
    {
        if(Second)return eclipse.Action;
        if(Inland&&journey.TransitionActive)return "";
        if(Inland&&journey.Action.Length>0)return journey.Action;
        if(CanVault())return "VAULT";
        if(CurrentMission==1&&breakout.Context().Length>0)return breakout.Context();
        if(CurrentMission==10&&airfield.Airborne)return airfield.Context();
        if(CurrentMission==10&&airfield.Context().Length>0)return airfield.Context();
        if(CurrentMission==2&&lifeline.Context().Length>0)return lifeline.Context();
        if(game.WeaponInReach()!=null)return "PICK UP";
        if(Step==DhakaMissionStep.Switch&&Vector3.Distance(game.player.transform.position,Point(5,68))<3)return "OPEN GATE";
        return "";
    }
    public void Interact()
    {
        if(!game.Active)return;
        if(Second){eclipse.Interact();return;}
        if(Inland&&journey.Interact())return;
        if(CurrentMission==1&&breakout.Context().Length>0){breakout.Interact();return;}
        if(CurrentMission==10&&airfield.Airborne){airfield.Interact();return;}
        if(CurrentMission==10&&airfield.Context().Length>0){airfield.Interact();return;}
        if(CurrentMission==2&&lifeline.Context().Length>0){lifeline.Interact();return;}
        if(CanVault())
        {
            vaultStart=game.player.transform.position;vaultEnd=new Vector3(vaultStart.x,1.05f,Origin.z+14);
            var feet=vaultEnd-Vector3.up*.98f;
            if(Physics.CheckCapsule(feet+Vector3.up*.4f,feet+Vector3.up*1.7f,.32f)){Tell("Landing blocked. Use the gap on the right.");return;}
            vaultTime=.52f;game.player.dodgePose=.5f;return;
        }
        var item=game.WeaponInReach();
        if(item!=null)
        {
            game.HasGun=true;game.Magazine=12;game.Reserve=24;game.player.gun.gameObject.SetActive(true);
            if(CurrentMission==1&&Step==DhakaMissionStep.Weapon)Advance(DhakaMissionStep.GateGuard);
            game.loot.Remove(item);Destroy(item.gameObject);game.fx.Sound(EscapeSound.Pickup,game.player.transform.position,.4f);return;
        }
        if(CurrentMission==1&&Step==DhakaMissionStep.Switch&&Vector3.Distance(game.player.transform.position,Point(5,68))<3)Advance(DhakaMissionStep.Opening);
    }
    private void TickTraffic(float dt)
    {
        trafficTime+=dt;
        for(int i=0;i<cars.Length;i++)
        {
            float direction=i==0?1:-1;float x=Mathf.Repeat(trafficTime*(i==0?6:5)+i*14,34)-17;
            cars[i].localPosition=new Vector3(x*direction,0,22+i*5);
            Vector3 p=game.player.transform.position-Origin;
            if(trafficHitCooldown<=0&&Mathf.Abs(p.x-cars[i].localPosition.x)<2.4f&&Mathf.Abs(p.z-cars[i].localPosition.z)<1.35f)
            {
                trafficHitCooldown=1.5f;game.DamagePlayer(18);
                if(game.Active){game.Teleport(Point(0,18));Tell("Traffic hit! Watch both lanes before crossing.");}
            }
        }
    }
    private void Advance(DhakaMissionStep step){Step=step;Tell(Objective,4);game.fx.Sound(EscapeSound.Success,game.player.transform.position,.3f);}
    private void SetCheckpoint(int checkpoint){State.missionCheckpoint=checkpoint;lastSafe=Point(0,checkpoint==1?32:75);game.player.health=100;Save();Tell("CHECKPOINT SAVED",4);}
    private void Complete(){Step=DhakaMissionStep.Complete;State.missionOneComplete=true;State.campaignMagazine=game.Magazine;State.campaignReserve=game.Reserve;State.unlockedMission=Mathf.Max(2,State.unlockedMission);game.CompleteCampaign();Controls.ClearInput();Save();game.fx.Sound(EscapeSound.Success,game.player.transform.position,.6f);}
    public void Tell(string value,float seconds=3){Notice=value;NoticeUntil=Time.unscaledTime+seconds;}
    public void Save(){game.bridge.city.Save(false);}
    public void ChangeZoom(float amount){Zoom=Mathf.Clamp(Zoom+amount,6.5f,14);}
    public bool CanRefillAmmo=>!(Second&&eclipse.Riding)&&!(Inland&&(journey.Driving||journey.TransitionActive))&&game.Active&&!Home&&!MapOpen&&!Controls.BriefingOpen&&!game.Flying&&game.HasGun&&game.Magazine<=0&&game.Reserve<=0&&game.ReloadRemaining<=0;
    public void RefillAmmo(){if(!CanRefillAmmo)return;game.Magazine=12;game.Reserve=48;game.ReloadRemaining=0;game.player.reloadPose=0;Save();Tell("Ammo replenished",2);game.fx.Sound(EscapeSound.Reload,game.player.transform.position,.4f);}
    public void SetPaused(bool paused){game.Paused=paused;Controls.ClearInput();if(paused)Save();}
    private bool pausedBeforeMap;
    public void OpenMap(){if(MapOpen)return;pausedBeforeMap=game.Paused;MapOpen=true;SelectedMission=FinishedRun(CurrentMission)?Mathf.Min(20,CurrentMission+1):CurrentMission;SetPaused(true);}
    public void CloseMap(){if(!MapOpen)return;MapOpen=false;Controls.ClearInput();if(!Home&&game.Stage<EscapeStage.Won)game.Paused=pausedBeforeMap;}
    public void ShowHome(){Home=true;MapOpen=false;SetPaused(true);}
    private void SnapCamera(){ChapterAtmosphere.Setup(this);IslandLook.Light(this);lens.Follow(this,0,true);}
    private void OnApplicationPause(bool paused){if(paused&&ready)SetPaused(true);}
    private void OnApplicationFocus(bool focus){if(!focus&&ready&&!game.Automated)SetPaused(true);}
}
