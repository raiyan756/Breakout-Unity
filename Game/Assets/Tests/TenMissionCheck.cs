#if UNITY_EDITOR || DEBUG
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class MobileControlCheck
{
    private void WalkSection(int n,int leg)
    {
        var state=c.State;state.Record(n).started=true;state.Record(n).checkpoint=leg;c.StartNumber(n);
        var route=c.journey;
        var plan=route.Plan;
        float dt=1f/30;
        int jumps=0;
        for(int i=0;i<2100&&g.Active&&route.Leg==leg;i++){
            var p=g.player.transform.position-InlandJourney.Origin;
            Vector3 target=route.Target-InlandJourney.Origin;
            float lane=0;
            if(n==8&&leg==2)lane=p.z<27?3:p.z<45?-4:3;
            if(p.z>=plan.Length-15||n==4&&leg!=3||n==5||n==6||n==7||n==8&&leg==0||n==9&&leg!=3)lane=target.x;
            var delta=new Vector2(lane-p.x,target.z-p.z);
            var cmd=new EscapeCommand{move=Vector2.ClampMagnitude(delta,1),sprint=true,aim=g.player.AimPoint+Vector3.forward*10};
            EscapeActor nearest=null;float distance=16;
            foreach(var e in g.enemies){
                if(!e.Alive)continue;
                float d=Vector3.Distance(g.player.AimPoint,e.AimPoint);
                if(d<distance&&g.ClearSight(g.player.AimPoint,e.AimPoint,g.player,e)){distance=d;nearest=e;}
            }
            if(nearest!=null){
                cmd.fire=true;cmd.aim=nearest.AimPoint;
                if(!((n==5&&leg==3)||(n==4&&leg==2)||(n==9&&leg==1)||(n==8&&leg==2))&&distance<9){
                    Vector3 away=g.player.transform.position-nearest.transform.position;
                    cmd.move=distance<6?new Vector2(away.x,away.z).normalized:Vector2.zero;
                    if(Mathf.Abs(p.x)>2)cmd.move.x=-Mathf.Sign(p.x)*.6f;
                    if(n==6&&route.Action=="DUCK")cmd.move=Vector2.up;
                    if(route.Boss!=null&&route.Boss.Alive&&n==6){
                        cmd.move=new Vector2(Mathf.Sin(i*.08f),distance<5?-1f:0f);
                        cmd.dodge=i%43==0;
                    }
                }
            }
            if(g.Magazine+g.Reserve==0)c.RefillAmmo();
            string act=route.Action;
            if(act.Length>0){
                cmd.interact=true;
                if(act=="JUMP")jumps++;
                if(n==6&&leg==2&&act=="RELEASE"&&route.Objective!="Release now")cmd.interact=false;
                if(act=="LINK"&&Vector3.Distance(route.Target,g.player.transform.position)>2)cmd.interact=false;
            }
            if(route.OnCable)cmd.move=new Vector2(Mathf.Clamp((target.x-p.x)*2,-1,1),0);
            route.Tick(cmd,dt);Physics.SyncTransforms();Physics.Simulate(dt);
        }
        Debug.Log("TRAVERSE "+n+"."+(leg+1)+" "+(route.Leg!=leg||g.Stage==EscapeStage.Won?"ok":"blocked")+" "+g.Stage+" hp="+g.player.health+" p="+(g.player.transform.position-InlandJourney.Origin)+" obj="+route.Objective+" jumps="+jumps+" hits="+g.ShotsHit+" shots="+g.Shots+" kills="+g.Kills+" B="+(route.Boss==null?"-":route.Boss.health.ToString()));
        Check(route.Leg!=leg||g.Stage==EscapeStage.Won,"traverse "+n+"."+(leg+1)+" on foot "+(g.player.transform.position-InlandJourney.Origin)+" "+route.Objective+" target="+(route.Target-InlandJourney.Origin));
    }

    // Manual physics frames exercise collision and movement. Unity Update
    // on hostile projectiles still needs a separate real-time playthrough.
    private IEnumerator CheckWalks()
    {
        var previous=Physics.simulationMode;
        try{
            Physics.simulationMode=SimulationMode.Script;
            c.State.missionOneComplete=c.State.missionTwoComplete=true;
            for(int n=3;n<=9;n++)c.State.Record(n).complete=true;
            for(int n=3;n<=9;n++){
                int sections=n==3||n==7?1:4;
                for(int k=0;k<sections;k++){WalkSection(n,k);yield return null;}
            }
        }finally{Physics.simulationMode=previous;}
    }

    private void CheckCameraRig()
    {
        var rig=new ChapterCamera();
        var originalZoom=c.Zoom;
        var view=g.view;
        Vector3 last=Vector3.zero;
        foreach(int n in new[]{1,2}){
            c.StartNumber(n,true);
            var origin=n==1?c.Origin:c.lifeline.Origin;
            g.Teleport(origin+new Vector3(0,1.05f,6));Physics.SyncTransforms();
            rig.Follow(c,0,true);
            var idle=view.transform.position;
            for(int i=0;i<120;i++)rig.Follow(c,1f/60,false);
            Check(!view.orthographic&&(view.transform.position-idle).sqrMagnitude<.0001f,"steady perspective "+n);
            float start=Vector3.Distance(idle,g.player.AimPoint);
            c.ChangeZoom(-2);
            for(int i=0;i<90;i++)rig.Follow(c,1f/60,false);
            Check(Vector3.Distance(view.transform.position,g.player.AimPoint)<start-1,"closer zoom "+n);
            c.ChangeZoom(originalZoom-c.Zoom);
            rig.Follow(c,0,true);
            bool visible=true;float maxStep=0;
            last=view.transform.position;
            for(int i=0;i<=100;i++){
                g.Teleport(origin+new Vector3(.45f*Mathf.Sin(.065f*i),1.05f,6+i*.086f));
                rig.Follow(c,1f/60,false);
                var pos=view.WorldToViewportPoint(g.player.AimPoint);
                visible&=pos.z>0&&pos.x>.18f&&pos.x<.82f&&pos.y>.14f&&pos.y<.83f;
                maxStep=Mathf.Max(maxStep,Vector3.Distance(last,view.transform.position));last=view.transform.position;
            }
            float peakAngle=0;
            float height=view.transform.position.y;
            var fixedView=view.transform.rotation;
            float heightError=0;
            for(int j=0;j<200;j++){
                int k=j<100?j:199-j;
                var point=n==1?new Vector3(0,1.05f,70+k*.17f):new Vector3(-1.65f-k*.035f,1.05f,16.92f);
                g.Teleport(origin+point);Physics.SyncTransforms();
                rig.Follow(c,1f/30,j==0);
                heightError=Mathf.Max(heightError,Mathf.Abs(view.transform.position.y-height));
                peakAngle=Mathf.Max(peakAngle,Quaternion.Angle(fixedView,view.transform.rotation));
            }
            Check(heightError<.001f,"fixed camera height through cover "+n);
            Check(peakAngle<.05f,"unchanged angle at gate or container "+n+" "+peakAngle);
            g.Teleport(origin+new Vector3(0,1.05f,6));Physics.SyncTransforms();rig.Follow(c,0,true);
            Check(visible&&maxStep<1.5f,"moving camera framing "+n+" "+maxStep);
        }
        var normal=view.transform.rotation;
        g.Teleport(c.lifeline.Origin+new Vector3(-5,1.05f,16.92f));
        Physics.SyncTransforms();rig.Follow(c,0,true);
        Check(Quaternion.Angle(normal,view.transform.rotation)<.05f,"container preserves aim angle");
        var pinch=new CampaignPinchZoom();
        Check(pinch.Sample(0,1,Vector2.zero,Vector2.right*90)==1&&pinch.Sample(0,1,Vector2.zero,Vector2.right*105)<1&&pinch.Sample(2,4,Vector2.zero,Vector2.right*180)==1,"pinch finger handoff");
    }

    private void CheckHaven()
    {
        const float dt=1f/30;
        var m=c.airfield;
        var f=m.Flight;
        g.Teleport(m.Point(0,103));m.Interact();
        Check(!g.Flying&&m.Step==DhakaAirfieldStep.Entry,"runway requires all objectives");
        foreach(var e in m.Guards)if(e.Alive)e.Damage(9999,g.player.transform.position);
        m.Tick(dt);g.Teleport(m.Point(6,55));m.Interact();
        Check(c.State.missionThreeCheckpoint==1&&m.Step==DhakaAirfieldStep.Hangar,"depot card saved");
        g.Teleport(m.Point(6,87));m.Interact();g.Teleport(m.Point(0,103));m.Interact();
        Check(m.Step==DhakaAirfieldStep.Board&&!g.Flying,"gate blocks early boarding");
        for(int i=0;i<64;i++)m.Tick(dt);
        m.Interact();
        Check(g.Flying&&f.Phase==DhakaFlightPhase.Takeoff&&c.State.missionThreeCheckpoint==2,"board plane");
        for(int i=0;i<185;i++)f.Tick(default,dt);
        Check(f.Phase==DhakaFlightPhase.Battle&&f.Living==3,"assisted takeoff");
        for(int i=0;i<150;i++)f.Tick(new EscapeCommand{missile=true,fire=i%10==0},dt);
        Check(f.MissilesFired>0&&f.CannonShots>0,"flight commands and lock");
        foreach(var e in g.air.enemies)if(e.Alive)e.Damage(9999);
        for(int i=0;i<75;i++)f.Tick(new EscapeCommand{move=i<30?new Vector2(-.7f,-.32f):Vector2.zero,sprint=i==0},dt);
        Check(f.Living>0&&f.BoostCooldown>0&&g.air.plane.position.x< -12,"next wave and steering");
        g.air.Health=160;
        for(int i=0;i<720&&f.Travel<960;i++)f.Tick(default,dt);
        Check(f.Supplies==1&&g.air.Health==195&&!m.Art.SupplyRing.gameObject.activeSelf,"gate applies once");
        for(int i=0;i<1900&&c.State.missionThreeCheckpoint<3;i++){
            if(i%120==0)foreach(var e in g.air.enemies)if(e.Alive)e.Damage(9999);
            f.Tick(default,dt);
        }
        Check(c.State.missionThreeCheckpoint==3&&f.RadarLaunches>0,"midway autosave");
        c.StartMission();
        Check(g.Flying&&c.CurrentMission==10&&f.Travel==3100&&f.Supplies==0,"resume in flight");
        int peak=0;
        bool lateWave=false;
        for(int i=0;i<2800&&f.Phase==DhakaFlightPhase.Battle;i++){
            f.Tick(default,dt);
            peak=Mathf.Max(peak,f.Living);
            if(f.Ace!=null&&!f.Ace.Alive&&f.Living>0)lateWave=true;
            if(i%130==0)foreach(var e in g.air.enemies)if(e.Alive)e.Damage(9999);
        }
        Check(f.Ace!=null&&!f.Ace.Alive&&lateWave&&peak<=6,"ace stays defeated through late waves");
        Check(f.Phase==DhakaFlightPhase.Approach&&f.Supplies==0&&f.Travel>=6000,"missed rings never block approach");
        g.air.plane.position=new Vector3(40,55,f.Destination.z-11);
        for(int i=0;i<4;i++)f.Tick(new EscapeCommand{interact=true},dt);
        Check(f.GoArounds==1&&!f.CanLand&&f.ApproachCue=="MOVE LEFT","missed approach redirects");
        for(int i=0;i<550&&!f.CanLand;i++){
            var p=g.air.plane.position;
            f.Tick(new EscapeCommand{move=Vector2.ClampMagnitude(new Vector2(-p.x,20-p.y)*.1f,1)},dt);
        }
        Check(f.CanLand&&m.Context()=="LAND","landing corridor via steering");
        m.Interact();
        for(int i=0;i<275&&g.Active;i++)f.Tick(default,dt);
        Check(f.Phase==DhakaFlightPhase.Landed&&g.Stage==EscapeStage.Won&&c.State.missionThreeComplete,"touchdown completes chapter");
    }

    private IEnumerator CheckChapter()
    {
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-traverse")>=0){yield return CheckWalks();yield break;}
        var legacy=new DhakaRunState{missionOneComplete=true,missionTwoComplete=true,missionThreeStarted=true,
            missionThreeCheckpoint=2,activeCampaignMission=3,third=new ChapterRecord{running=true,bestScore=14235}};
        legacy.UpgradeChapter();legacy.UpgradeChapter();
        Check(legacy.activeCampaignMission==10&&legacy.Record(10).bestScore==14235&&legacy.Record(3).bestScore==0&&legacy.legacyFlight,"flight and river records are independent");
        var s=c.State;
        s.missionOneComplete=s.missionTwoComplete=s.missionThreeComplete=s.missionThreeStarted=s.legacyFlight=false;
        s.inland=null;s.activeCampaignMission=1;s.UpgradeChapter();
        for(int i=1;i<=10;i++)Check(c.CanStart(i)==(i==1)&&c.Controls.Root.Q<Button>("mission-"+i)!=null,"map slot "+i);
        s.missionOneComplete=true;s.missionTwoComplete=true;s.UpgradeChapter();
        CheckCameraRig();
        s.missionThreeCheckpoint=0;
        for(int n=3;n<=9;n++){
            Check(!c.CanStart(n+1)&&c.StartNumber(n,true)&&g.Active,"start "+n+" in order");
            var route=c.journey;
            c.OpenMap();yield return null;c.CloseMap();
            Check(g.Active&&!c.MapOpen,"map returns to "+n);
            for(int part=0;part<4;part++){
                string tag="M"+n+"."+(part+1);
                var plan=route.Plan;
                Check(c.CheckpointNumber==part&&g.Active&&route.Action==""&&route.Hint.Length>0&&route.Objective.Length>0,tag+" checkpoint entry");
                var cameraPoint=g.view.WorldToViewportPoint(g.player.AimPoint);
                Check(cameraPoint.z>0&&cameraPoint.y>.09f&&cameraPoint.y<.86f&&cameraPoint.x>.10f&&cameraPoint.x<.9f,tag+" player in frame "+cameraPoint);
                var save=DhakaSaveStore.Read();
                Check(save!=null&&save.activeCampaignMission==n&&save.Record(n).checkpoint==part,tag+" disk checkpoint");
                if(part==1){
                    int beforeRetry=c.Run.retries;g.Fail("Test","retry");c.StartMission();
                    Check(g.Active&&route.Leg==part&&g.player.health==100&&c.Run.retries==beforeRetry+1,tag+" retry");
                }
                if(n==3&&part==1){
                    const float step=1f/30;
                    route.Tick(new EscapeCommand{sprint=true},step);
                    Check(route.BoostRemaining>1&&route.BoostWait==6,"boat surge");
                    float timer=route.BoostWait;
                    c.SetPaused(true);route.Tick(default,1);c.SetPaused(false);
                    Check(route.BoostWait==timer,"boat pause freezes boost");
                    route.Tick(new EscapeCommand{sprint=true,move=Vector2.down},step);
                    Check(route.BoostRemaining==0&&route.BoostWait<timer,"brake cancels surge and preserves cooldown");
                    g.Teleport(route.Point(-5,52));g.player.health=61;
                    route.Tick(default,step);
                    Check(g.player.health==91&&route.BoostWait==0,"repair restores hull and boost");
                    route.Tick(default,step);
                    Check(g.player.health==91,"repair only collected once");
                    c.StartMission();
                    // Wait out spawn protection before testing collision damage.
                    for(int k=0;k<32;k++)route.Tick(default,step);
                    g.Teleport(route.Point(-6,20.4f));
                    for(int k=0;k<38;k++)route.Tick(new EscapeCommand{move=Vector2.up},step);
                    var pos=g.player.transform.position-InlandJourney.Origin;
                    Check(pos.z>25.3f&&Mathf.Abs(pos.x+6)>=3&&g.player.health==85,"slide off shoal once "+pos+" hp "+g.player.health);
                    c.StartMission();
                }
                if(n==3&&part==2){
                    Check(!route.CheckWater(route.Point(2,97),route.Point(-8,118)),"freighter blocks crossfire");
                    Check(route.CheckWater(route.Point(-7,97),route.Point(-7,138)),"left channel remains open");
                    g.Teleport(route.Point(6,99));
                    for(int k=0;k<85;k++){
                        route.Tick(new EscapeCommand{move=Vector2.up,fire=true},1/30f);
                        var pos=g.player.transform.position-InlandJourney.Origin;
                        if(pos.z>99.5f&&pos.x> -5)throw new System.Exception("Freighter clipping "+pos);
                    }
                    Check(g.player.transform.position.z>103,"bow impact slides out of freighter path");
                    c.StartMission();
                }
                if(n==4&&part<2){
                    g.Teleport(route.Point(plan.Lane,plan.Length));
                    Check(!route.Interact()&&route.Leg==part,tag+" cannot skip trail tasks");
                    g.Teleport(route.Point(part==0?-4:5.5f,part==0?31:46));
                    Check(route.Action==""&&!route.Interact(),tag+" out of order ignored");
                    for(int j=0;j<(part==0?3:2);j++){
                        g.Teleport(route.Target-Vector3.forward*1.65f);Physics.SyncTransforms();
                        Check(route.Action==(part==0?"READ":"FREE")&&route.Interact(),tag+" marked task "+j);
                        Check(!route.Interact(),tag+" repeated tap ignored "+j);
                    }
                }
                if(n==4&&part==2){
                    const float step=1f/30;
                    for(int k=0;k<32;k++)route.Tick(default,step);
                    g.Teleport(route.Point(4,15));route.Tick(default,step);
                    for(int i=0;i<20&&g.Active;i++)route.Tick(default,step);
                    Check(g.Stage==EscapeStage.Lost&&route.Failure.Contains("river"),"missing the bridge is fatal");
                    c.StartMission();g.Teleport(route.Point(0,22));
                    Check(route.Action=="DUCK"&&route.Interact(),"trunk prompt");
                    for(int k=0;k<32;k++)route.Tick(new EscapeCommand{move=Vector2.up,sprint=true},step);
                    Check(g.player.health==100&&g.player.transform.position.z>27,"sprint under trunk");
                    c.StartMission();route.Tick(new EscapeCommand{move=Vector2.up},step);
                    for(int k=0;k<115&&g.Active;k++)route.Tick(default,step);
                    Check(g.Stage==EscapeStage.Lost&&route.Failure.Contains("flood"),"flood catches idle player");
                    c.StartMission();g.Teleport(route.Point(0,39));
                    for(int k=0;k<90&&g.Active;k++)route.Tick(default,step);
                    Check(g.enemies.Count==2,"both bank guards arrive");
                    foreach(var e in g.enemies){
                        Check(e.transform.position.z>=43.9f,"bank guard stays off water");
                        e.Damage(9999,g.player.transform.position);
                    }
                    // Isolate the flood from incoming melee damage.
                    g.Teleport(route.Point(0,48));
                    for(int k=0;k<450&&g.Active;k++)route.Tick(default,step);
                    Check(g.Active&&route.Status.StartsWith("SAFE"),"flood stops below high ground "+g.Stage+" "+route.Failure);
                    c.StartMission();
                }
                if(n==5&&part==0){
                    g.Teleport(route.Point(4,11));
                    Check(route.Action==""&&!route.Interact(),"jump requires marked lane");
                    for(int i=0;i<38;i++)route.Tick(default,1f/30);
                    for(int i=0;i<20;i++)route.Tick(new EscapeCommand{move=Vector2.up,sprint=true},1f/30);
                    for(int i=0;i<20&&g.Active;i++)route.Tick(default,1f/30);
                    Check(g.Stage==EscapeStage.Lost&&route.Failure.Contains("jump"),"missing a jump is fatal");
                    c.StartMission();
                    g.Teleport(route.Point(0,11));Physics.SyncTransforms();route.Tick(default,1f/30);
                    Check(route.Action=="JUMP","jump visible");
                    route.Interact();c.SetPaused(true);route.Tick(default,1);c.SetPaused(false);
                    Check(g.player.transform.position.z==11&&!route.Interact(),"jump pause and duplicate tap");
                    for(int i=0;i<26;i++)route.Tick(default,1/30f);
                    Check(g.player.transform.position.z>16,"jump crosses ravine");
                    foreach(var e in g.enemies)Check(e.transform.position.z>=16.4f,"guard stays on its shelf");
                    g.Teleport(route.Point(-2.7f,27));
                    Check(!route.Interact()&&route.Objective=="Clear this ledge","cannot strand a guard across a gap");
                    c.StartMission();
                }
                if(n==5&&part==1){
                    g.Teleport(route.Point(-2.73f,9));Physics.SyncTransforms();
                    for(int k=0;k<48;k++)route.Tick(default,1f/30);
                    Check(g.player.health==100,"rock warning precedes impact");
                    for(int k=0;k<12;k++)route.Tick(default,1f/30);
                    Check(g.player.health==79,"one impact per rolling rock");
                    c.StartMission();
                    g.Teleport(route.Point(0,plan.Length));
                    Check(!route.Interact()&&route.Objective=="Find the climber","rescue required");
                    g.player.health=65;g.Teleport(route.Target-Vector3.forward);
                    Check(route.Action=="HELP"&&route.Interact()&&g.player.health==90&&!route.Interact(),"rescue and recovery once");
                }
                if(n==7&&part==0){
                    g.Teleport(route.Point(4,60));Check(!route.Interact(),"depot requires fuel");
                    g.Teleport(route.Target);Check(route.Action=="FUEL"&&route.Interact()&&!route.Interact(),"fuel pickup once");
                }
                if(n==7&&part==1){
                    route.Tick(new EscapeCommand{sprint=true},1f/30);
                    Check(route.BoostRemaining>1,"off-road boost");
                    route.Tick(new EscapeCommand{move=Vector2.down},1f/30);
                    Check(route.BoostRemaining==0,"off-road brake");
                    g.Teleport(route.Point(5,55));g.player.health=50;route.Tick(default,1f/30);
                    Check(g.player.health==80&&route.BoostWait==0,"road kit restores vehicle");
                    c.StartMission();
                }
                if(n==6&&part==0){
                    g.Teleport(route.Point(3.08f,4));Physics.SyncTransforms();
                    for(int i=0;i<25&&g.Active;i++)route.Tick(new EscapeCommand{move=Vector2.right,sprint=true},1f/30);
                    Check(g.Stage==EscapeStage.Lost&&route.Failure.Contains("train"),"train edge fall");
                    c.StartMission();
                    g.Teleport(route.Point(0,10));Physics.SyncTransforms();
                    Check(route.Action=="DUCK","tunnel prompt");route.Interact();
                    for(int i=0;i<20;i++)route.Tick(new EscapeCommand{move=Vector2.up,sprint=true},1/30f);
                    for(int i=0;i<32;i++)route.Tick(default,1f/30);
                    Check(g.player.health==100&&g.player.transform.position.z>13,"passes moving signal");c.StartMission();
                    g.Teleport(route.Point(0,8));
                    for(int i=0;i<47;i++)route.Tick(default,1f/30);
                    Check(g.player.health==78&&c.Run.challengeFailed,"one signal hit while stationary "+g.player.health);c.StartMission();
                }
                if(n==6&&part==3){
                    for(int i=0;i<80;i++)route.Tick(default,1f/30);
                    Check(route.Status.Contains("75 s"),"engine timer waits for input");
                    route.Tick(new EscapeCommand{move=Vector2.up},1f/30);
                    c.SetPaused(true);route.Tick(default,80);c.SetPaused(false);
                    Check(route.Status.Contains("75 s"),"engine countdown pauses");
                    for(int i=0;i<760&&g.Active;i++)route.Tick(default,.1f);
                    Check(g.Stage==EscapeStage.Lost&&route.Failure.Contains("bridge"),"engine timeout loses at the bridge");
                    c.StartMission();
                }
                if(n==8&&part==0){
                    g.Teleport(route.Point(0,15));
                    for(int k=0;k<36;k++)route.Tick(new EscapeCommand{move=Vector2.up,sprint=true},1f/30);
                    Check(g.player.transform.position.z<15,"live gate holds the threshold");
                    for(int k=0;k<48;k++)route.Tick(new EscapeCommand{move=Vector2.up,sprint=true},1f/30);
                    Check(g.player.transform.position.z>16,"gate opens on green");
                    c.StartMission();
                }
                if(n==8&&part==2){
                    route.Tick(new EscapeCommand{move=Vector2.up},1f/30);
                    for(int k=0;k<490&&g.Active;k++)route.Tick(default,1f/30);
                    Check(g.Stage==EscapeStage.Lost&&route.Failure.Contains("air"),"lab air depletion");
                    c.StartMission();
                }
                if(n==8&&part==1){
                    g.Teleport(route.Point(-5,plan.Length-10));route.Interact();
                    Check(route.Objective.Contains("0 / 3"),"out-of-order relay rejected");c.StartMission();
                }
                if(n==5&&part==2){
                    // Approach both barriers in the blocked lane. A miss must
                    // cost health and still carry the rider past the panel.
                    g.Teleport(route.Point(0,plan.Length));
                    for(int k=0;k<6;k++){
                        route.Tick(default,1f/30);
                        foreach(var e in g.enemies)if(e.Alive)e.Damage(9999,g.player.transform.position);
                    }
                    Check(route.Interact()&&route.OnCable,"zipline latch");
                    bool first=false,second=false;
                    for(int k=0;k<290&&g.Active;k++){
                        route.Tick(new EscapeCommand{move=k<120?Vector2.right:Vector2.left},1f/60);
                        var at=g.player.transform.position-InlandJourney.Origin;
                        if(Mathf.Abs(at.z-plan.Length-15)<.1f)first=at.x<-.96f;
                        if(Mathf.Abs(at.z-plan.Length-31)<.1f)second=at.x>.96f;
                    }
                    Check(first&&second&&g.player.health==52,"zipline catches both misses once "+g.player.health);
                    c.StartMission();
                    Check(!route.OnCable&&g.player.gun.gameObject.activeSelf&&route.Leg==2,"restart resets cable state");
                }
                if(n==5&&part==3){
                    for(int i=0;i<150&&g.Active;i++)route.Tick(new EscapeCommand{move=Vector2.right,sprint=true},1/30f);
                    Check(!g.Active&&g.Stage==EscapeStage.Lost,tag+" avalanche catches idle player");c.StartMission();
                    g.Teleport(route.Point(0,15));
                    Check(route.Action=="DUCK"&&route.Interact(),"snow gantry duck");
                    for(int k=0;k<28;k++)route.Tick(new EscapeCommand{move=Vector2.up,sprint=true},1f/30);
                    Check(g.player.health==100&&g.player.transform.position.z>20,"clear low gantry");
                    g.Teleport(route.Point(0,71));
                    for(int k=0;k<575;k++)route.Tick(default,1f/30);
                    Check(g.Active&&route.Status=="PLATFORM","safe beyond station flags");c.StartMission();
                }
                int count=0;bool boss=false;
                if(route.Driving){
                    float evadeTo=0,truckGap=float.PositiveInfinity;bool sawShield=false,sawOpening=false,secondPhase=false,missedGate=false;
                    for(int i=0;i<3000&&g.Active&&route.Leg==part;i++){
                        var p=g.player.transform.position-InlandJourney.Origin;
                        float x=0;
                        if(route.Docking){
                            if(p.z>=plan.Length-.5f&&Mathf.Abs(p.x)>4.25f)missedGate=true;
                            x=missedGate?0:7;
                        }
                        else if(route.Boating&&route.Boss!=null&&route.Boss.Alive){
                            // Respond to the same shield warning as the player, using only the stick.
                            if(!route.BossOpen&&sawOpening)evadeTo=p.x>=0?-5.5f:5.5f;
                            sawShield|=!route.BossOpen;sawOpening=route.BossOpen;
                            secondPhase|=route.Boss.health<route.Boss.MaxHealth*.5f;
                            x=evadeTo;
                        }
                        else if(n==7&&route.Boss!=null&&route.Boss.Alive){
                            truckGap=Mathf.Min(truckGap,route.Boss.transform.position.z-g.player.transform.position.z);
                            if(route.Objective=="Dodge the amber lane"&&sawOpening)evadeTo=p.x>=0?-6:6;
                            sawOpening=route.Objective!="Dodge the amber lane";
                            x=evadeTo;
                        }
                        else if(n==3&&part==2&&p.z>86&&p.z<137)x=-7.5f;
                        else{
                            int spacing=n==3?20:part==2?17:21;
                            int k=Mathf.Max(0,Mathf.FloorToInt((p.z-(n==3?23:24)+spacing-3)/spacing));
                            float block=n==3?(k*7+part*2)%17-8:(k*11+4*part)%17-8;
                            x=block>=0?-4.5f:4.5f;
                        }
                        if(n==7&&route.Objective.StartsWith("Oncoming"))x=0;
                        float move=Mathf.Clamp((x-p.x)*.42f,-1,1);
                        float beforeHealth=g.player.health;
                        route.Tick(new EscapeCommand{move=new Vector2(move,Mathf.Abs(move)>.65f?0:.65f),fire=true},1/30f);
                        if(beforeHealth>g.player.health)Debug.Log("ROAD "+tag+" "+p+" HP="+g.player.health+" "+c.Notice);
                        if(g.Active&&route.Leg==part){count=Mathf.Max(count,g.enemies.Count);boss|=route.Boss!=null;}
                    }
                    if(n==3&&part==3){
                        Check(sawShield&&secondPhase,"Barracuda shield cycle and second phase");
                        Check(missedGate&&g.Stage==EscapeStage.Won,"missed landing stays playable until centered");
                    }
                    if(n==7&&part==3)Check(truckGap>=5.85f&&truckGap<15,"Road King separation "+truckGap);
                }else{
                    // Focus on spawn and objective gates. Resolve foot combat with
                    // test damage, leaving damage balance for interactive QA.
                    for(int i=0;i<plan.Count+3;i++){
                        g.Teleport(route.Point(0,plan.Length-5));Physics.SyncTransforms();
                        route.Tick(new EscapeCommand{move=Vector2.up},1/30f);
                        count=g.enemies.Count;boss|=route.Boss!=null;
                        if(n==8&&part==3&&route.Boss!=null&&route.Boss.Alive){
                            for(int j=0;j<150&&!route.Shielded(route.Boss);j++)route.Tick(default,1f/30);
                            var hp=route.Boss.health;
                            route.Boss.Damage(12,g.player.transform.position);
                            Check(route.Shielded(route.Boss)&&route.Boss.health==hp,"Sentinel shield protects core");
                            for(int panel=0;panel<3;panel++){
                                g.Teleport(route.Target);
                                Check(route.Action=="CUT POWER"&&route.Interact()&&!route.Interact(),"shield breaker "+panel);
                            }
                            for(int j=0;j<60&&route.Shielded(route.Boss);j++)route.Tick(default,1f/30);
                            route.Boss.Damage(12,g.player.transform.position);
                            Check(!route.Shielded(route.Boss)&&route.Boss.health<hp,"Sentinel opens after pulse");
                        }
                        if(n==6&&part==3&&route.Boss!=null&&route.Boss.Alive){
                            bool charge=false,pulse=false,rest=false;
                            var start=route.Boss.transform.position;
                            for(int j=0;j<210&&g.Active;j++){
                                if(j==73)route.Boss.Damage(route.Boss.MaxHealth*.53f,g.player.transform.position);
                                route.Tick(default,1f/30);
                                charge|=route.Objective=="Dodge the charge";
                                pulse|=route.Objective=="Leave the ring";
                                rest|=route.Objective=="Conductor exposed";
                            }
                            Check(charge&&pulse&&rest&&g.Active,"Conductor windup, rest and second phase "+charge+" "+pulse+" "+rest);
                            Check(Vector3.Distance(start,route.Boss.transform.position)>1,"Conductor moves across roof");
                        }
                        if(n==4&&part==3&&route.Boss!=null&&route.Boss.Alive){
                            var hunter=route.Boss;var before=hunter.transform.position;
                            bool gold=false,rush=false;
                            for(int j=0;j<180&&g.Active;j++){
                                if(j==64)hunter.Damage(hunter.MaxHealth*.55f,g.player.transform.position);
                                route.Tick(default,1f/30);Physics.SyncTransforms();
                                gold|=route.Objective=="Leave the gold mark";
                                rush|=route.Objective=="Dodge the rush";
                            }
                            Check(Vector3.Distance(before,hunter.transform.position)>1&&gold&&rush,"Hunter moves, marks, then rushes");
                        }
                        foreach(var enemy in g.enemies)if(enemy.Alive)enemy.Damage(9999,g.player.transform.position);
                    }
                    if(n==9&&(part==0||part==2)){
                        g.Teleport(route.Point(plan.Lane,plan.Length));Check(!route.Interact(),tag+" cannot skip the city tasks");
                        for(int j=0;j<(part==0?3:2);j++){
                            g.Teleport(route.Target);
                            Check(route.Action==(part==0?"GUIDE":"DIVERT")&&route.Interact()&&!route.Interact(),tag+" city task "+j);
                            route.Tick(default,1f/30);
                        }
                    }
                    if(n==8&&(part==0||part==2)){
                        g.Teleport(route.Point(plan.Lane,plan.Length));
                        Check(!route.Interact(),"lab gate requires all steps "+tag);
                        for(int k=0;k<(part==0?2:1);k++){
                            g.Teleport(route.Target-Vector3.forward);
                            Check(route.Action==(part==0?"SWITCH":"VENT")&&route.Interact()&&!route.Interact(),"lab interaction once "+tag+"."+k);
                        }
                        if(part==2)Check(route.Status.Contains("16 s"),"oxygen restored");
                    }
                    if(n==6&&part<3){
                        g.Teleport(route.Point(plan.Lane,plan.Length));
                        Check(route.Action!=plan.Use,tag+" cannot skip coach objectives");
                        for(int j=0;j<(part==0?1:part==1?3:2);j++){
                            var target=route.Target;
                            g.Teleport(target-Vector3.forward);Physics.SyncTransforms();
                            string use=part==0?"TAKE":part==1?"GUIDE":"RELEASE";
                            Check(route.Action==use,tag+" action "+use+" "+j+" actual "+route.Action);
                            if(part==2){
                                for(int k=0;k<75&&route.Objective=="Release now";k++)route.Tick(default,1f/30);
                                route.Interact();
                                Check(route.Target==target&&route.Action==use,tag+" mistimed release stays playable");
                                for(int k=0;k<75&&route.Objective!="Release now";k++)route.Tick(default,1f/30);
                                Check(route.Objective=="Release now",tag+" release window opens");
                            }
                            Check(route.Interact()&&route.Action!=use,tag+" completed task "+j+" once");
                            if(part==1)for(int k=0;k<26;k++)route.Tick(default,1f/30);
                        }
                    }
                    if(n==8&&part==1)foreach(float x in new[]{4f,-5f,0f}){
                        g.Teleport(route.Point(x,plan.Length-10));Physics.SyncTransforms();route.Interact();
                    }
                    g.Teleport(route.Point(plan.Lane,plan.Length-(n==4?1:0)));Physics.SyncTransforms();
                    Check(route.Action==plan.Use,tag+" action "+route.Action+" expected "+plan.Use);
                    route.Interact();
                    if(n==5&&part==3)for(int i=0;i<27&&g.Active;i++)route.Tick(default,1f/30);
                    if(plan.Use=="CLIMB"){
                        Check(route.Climbing&&!route.Interact(),tag+" climbing blocks repeat input");
                        c.SetPaused(true);route.Tick(default,2);c.SetPaused(false);
                        Check(route.Climbing&&route.Leg==part,tag+" climb pauses");
                        for(int i=0;i<36&&route.Leg==part;i++)route.Tick(default,1f/30);
                    }
                    if(n==9&&part>=2){
                        Check(!route.Interact(),"extraction cannot be triggered twice");
                        for(int j=0;j<85&&route.Leg==part&&g.Active;j++)route.Tick(default,1f/30);
                    }
                    if(n==8&&part>=2){
                        Check(!route.Interact()&&route.Leg==part,"lab transition ignores repeat tap");
                        for(int j=0;j<55&&route.Leg==part&&g.Active;j++)route.Tick(default,1f/30);
                    }
                    if(n==6&&part>=2){
                        Check(route.TrainFinishing&&!route.Interact(),tag+" finish blocks duplicate input");
                        c.SetPaused(true);route.Tick(default,4);c.SetPaused(false);
                        Check(route.TrainFinishing&&route.Leg==part,tag+" transition pauses");
                        for(int i=0;i<80&&route.Leg==part&&g.Active;i++)route.Tick(default,1f/30);
                    }
                    if(n==4&&part==1){
                        c.SetPaused(true);route.Tick(default,2);c.SetPaused(false);
                        Check(route.Leg==1&&!route.Interact()&&route.Action=="","bridge lowering pauses and ignores duplicate input");
                        for(int i=0;i<46&&route.Leg==part;i++)route.Tick(default,1/30f);
                    }
                    if(n==5&&part==2){
                        c.SetPaused(true);route.Tick(default,2);c.SetPaused(false);
                        Check(route.OnCable&&route.Objective=="Swing left"&&!route.Interact(),"cable input locked while paused");
                        for(int k=0;k<161;k++){
                            float steer=route.Objective=="Swing left"?-1:route.Objective=="Swing right"?1:0;
                            route.Tick(new EscapeCommand{move=Vector2.right*steer},1f/30);
                        }
                        Check(g.player.health==100&&route.Objective=="Reach the far side","cleared both cable gates");
                        for(int k=0;k<4&&route.Leg==part;k++)route.Tick(default,1f/30);
                    }
                    else if(plan.Use=="ZIPLINE")for(int i=0;i<52&&route.Leg==part;i++)route.Tick(default,1/30f);
                }
                Check(count==plan.Count+(plan.Boss.Length>0?1:0)&&boss==(plan.Boss.Length>0),tag+" encounter count "+count+" hp "+g.player.health+" position "+g.player.transform.position+" state "+g.Stage);
                Check(part<3?route.Leg==part+1&&g.Active:g.Stage==EscapeStage.Won&&s.Record(n).complete&&c.CanStart(n+1),tag+" exit, state "+g.Stage+" z="+g.player.transform.position.z);
                yield return null;
            }
            Check(s.Record(n).bestStars>=1&&s.Record(n).bestStars<=3,"stars "+n);
            Debug.Log("TEN_MISSION_OK "+n+" "+c.Title);
        }
        Check(c.StartNumber(10,true)&&c.airfield.Guards.Count==27&&g.Active,"M10 runway");
        CheckHaven();
        var end=DhakaSaveStore.Read();
        Check(end!=null&&end.activeCampaignMission==10&&end.Record(10).bestStars>0&&end.Record(3).complete,"ten mission round trip");
        int best=s.Record(3).bestScore;c.StartNumber(3,true);
        Check(c.Run.bestScore==best&&c.Run.checkpoint==0&&c.CanStart(10)&&!g.Flying,"replay retains unlocks and scores");
    }
}
#endif
