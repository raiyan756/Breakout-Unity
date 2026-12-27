#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;

public sealed partial class MobileControlCheck : MonoBehaviour
{
    private EscapeMission g;private DhakaMissionOne c;private Touchscreen touch;private int checks;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Launch(){if(Array.IndexOf(Environment.GetCommandLineArgs(),"-mobile-control-check")>=0){QualitySettings.SetQualityLevel(0,true);new GameObject("Mobile control checks").AddComponent<MobileControlCheck>();}}
    private IEnumerator Start()
    {
        Application.runInBackground=true;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        yield return new WaitForSeconds(2);Screen.SetResolution(1281,720,false);yield return new WaitForSeconds(.3f);Screen.SetResolution(1280,720,false);yield return new WaitForSeconds(.3f);g=FindAnyObjectByType<EscapeMission>();c=g.campaign;g.Automated=true;
        foreach(var device in InputSystem.devices)if(device is Mouse||device is Touchscreen||device is Keyboard)InputSystem.DisableDevice(device);
        touch=InputSystem.AddDevice<Touchscreen>();
        var flags=Environment.GetCommandLineArgs();
        if(Array.IndexOf(flags,"-fire-check")>=0){yield return FireRegression();yield break;}
        if(Array.IndexOf(flags,"-islands-gallery")>=0){yield return Gallery();yield break;}
        if(Array.IndexOf(flags,"-islands-cases")>=0){yield return IslandCases();yield break;}
        if(Array.IndexOf(flags,"-islands-ui")>=0){yield return Discovery();yield break;}
        if(Array.IndexOf(flags,"-play-tour")>=0){yield return Tour();yield break;}
        foreach(var arg in Environment.GetCommandLineArgs())if(arg.StartsWith("-eclipse=")){
            yield return CheckEclipse(int.Parse(arg.Substring(9)));yield break;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-ten-only")>=0){
            yield return CheckChapter();
            Debug.Log("TEN_PASSED checks="+checks);
            Application.Quit(0);
            yield break;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-warden-only")>=0)
        {
            CheckWarden();
            Debug.Log("WARDEN_PASSED checks="+checks);
            Application.Quit(0);
            yield break;
        }
        c.State.campaignStarted=true;c.State.activeCampaignMission=1;c.State.missionCheckpoint=1;c.State.breakoutRevision=1;c.State.breakoutMagazine=12;c.State.breakoutReserve=48;c.StartMission();
        foreach(var e in g.enemies)e.gameObject.SetActive(false);yield return new WaitForSeconds(.3f);
        if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null){
        var stick=c.Controls.Root.Q<VisualElement>("move-stick");
        // UI Toolkit computes worldBound in a layout pass after first activation.
        for(int frame=0;frame<15&&stick.worldBound.width==0;frame++)yield return null;
        var gap=stick.parent.worldBound.yMax-stick.worldBound.yMax;
        Check(Mathf.Abs(stick.worldBound.width-184)<1&&Mathf.Abs(gap-76)<1,"joystick bounds "+stick.worldBound+" lower inset "+gap);
        foreach(var pair in new[]{("attack",142),("interact",102),("dodge",90),("reload",90),("melee",76)}){
            var b=c.Controls.Root.Q<Button>(pair.Item1);
            Check(b.style.width.value.value==pair.Item2&&b.style.height.value.value==pair.Item2,"touch target "+pair.Item1);
        }
        var p=ScreenPoint(stick.worldBound.center);var fire=ScreenPoint(c.Controls.Root.Q<Button>("attack").worldBound.center);float zoom=c.Zoom;
        Touch(1,p,UnityEngine.InputSystem.TouchPhase.Began);Touch(2,fire,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();
        foreach(var direction in new[]{Vector2.up,Vector2.right,Vector2.down,Vector2.left}){
            Touch(1,p+direction*180,UnityEngine.InputSystem.TouchPhase.Moved);yield return Frames();
            Check(Vector2.Dot(c.Controls.Move,direction)>.98f&&c.Controls.AttackHeld,"captured joystick turns outside ring while firing "+direction);
        }
        Check(Mathf.Abs(zoom-c.Zoom)<.001f,"move plus fire does not activate pinch");
        Touch(1,p,UnityEngine.InputSystem.TouchPhase.Canceled);Touch(2,fire,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();Check(c.Controls.Move==Vector2.zero&&!c.Controls.AttackHeld,"cancel releases joystick and attack");
        c.Controls.ClearInput();g.Automated=false;yield return new WaitForSeconds(.24f);
        Touch(1,p,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();
        Touch(1,p+Vector2.up*105,UnityEngine.InputSystem.TouchPhase.Moved);yield return Frames();
        int runningShots=g.Shots;
        Touch(2,fire,UnityEngine.InputSystem.TouchPhase.Began);
        Touch(2,fire,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
        Check(g.Shots==runningShots+1&&c.Controls.Move.magnitude>.9f,"short FIRE tap while sprinting");
        Touch(3,fire,UnityEngine.InputSystem.TouchPhase.Began);yield return null;
        Touch(3,fire,UnityEngine.InputSystem.TouchPhase.Ended);yield return new WaitForSeconds(.41f);
        Check(g.Shots==runningShots+2,"second sprint tap fires once, shots="+(g.Shots-runningShots));
        for(int i=4;i<7;i++){
            Touch(i,fire,UnityEngine.InputSystem.TouchPhase.Began);
            Touch(i,fire,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
        }
        yield return new WaitForSeconds(.68f);
        Check(g.Shots==runningShots+5,"three rapid sprint taps fire individually");
        Touch(7,fire,UnityEngine.InputSystem.TouchPhase.Began);yield return new WaitForSeconds(.45f);
        Touch(7,fire,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
        int released=g.Shots;yield return new WaitForSeconds(.25f);
        Check(released==runningShots+6&&g.Shots==released,"holding while sprinting fires once and stops");
        Touch(1,p,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
        g.Automated=true;
        }else Debug.Log("MOBILE_CONTROL_UI_SKIPPED headless; verify joystick on physical Android");
        var animation=g.player.model.GetComponentInChildren<Animation>();
        animation.cullingType=AnimationCullingType.AlwaysAnimate;g.Teleport(c.Point(-8,25));
        g.TestCommand=new EscapeCommand{move=Vector2.right*.5f,aim=g.player.transform.position+Vector3.right*40};yield return new WaitForSeconds(.5f);
        Check(animation.IsPlaying("walk")&&Mathf.Abs(animation["walk"].speed-1.75f/1.8f)<.1f,"slow movement uses speed-matched walk");
        g.TestCommand=new EscapeCommand{move=Vector2.right,sprint=true,aim=g.player.transform.position+Vector3.right*40};yield return new WaitForSeconds(2);
        Check(animation.IsPlaying("run")&&animation["run"].wrapMode==WrapMode.Loop,"run stays animated after repeated cycles");
        var knee=animation.GetComponentsInChildren<Transform>().First(t=>t.name=="LeftLeg");var pose=knee.localRotation;
        // A loop can reach the same angle twice. Sample the motion between endpoints.
        float kneeTravel=0;
        for(float elapsed=0;elapsed<.18f;elapsed+=Time.deltaTime){
            yield return null;
            kneeTravel=Mathf.Max(kneeTravel,Quaternion.Angle(pose,knee.localRotation));
        }
        Check(kneeTravel>3,"running legs continue moving instead of freezing");
        g.TestCommand=default;yield return new WaitForSeconds(.2f);Check(animation.IsPlaying("idle"),"releasing movement returns to idle");
        // Check the authored width on frame zero and the fade independently.
        float oldStep=Time.captureDeltaTime;Time.captureDeltaTime=1f/60;
        g.Shoot(g.player.AimPoint+Vector3.forward*25);
        var trail=GameObject.Find("Player bullet trail");
        Check(trail!=null&&trail.GetComponent<LineRenderer>().startWidth is >=.09f and <=.11f,"legible trail at launch");
        for(int frame=0;frame<5;frame++)yield return null;
        Check(trail.activeInHierarchy&&trail.GetComponent<LineRenderer>().widthMultiplier>.8f,"full trail at 83ms");
        for(int frame=0;frame<6;frame++)yield return null;
        Check(!trail.activeSelf&&GameObject.Find("Player bullet trail")==null,"bullet trails return to pool");
        Time.captureDeltaTime=oldStep;
        c.State.missionOneComplete=true;c.State.missionTwoCheckpoint=0;c.StartNumber(2);yield return Frames();
        int initialReserve=g.Reserve;
        var supplyPoint=g.player.transform.position+Vector3.forward*.5f;
        var ammoPickup=g.Drop(supplyPoint,EscapeLootKind.Ammo);
        var medPickup=g.Drop(supplyPoint,EscapeLootKind.Health);
        g.player.health=75;
        yield return Frames();
        Check(g.player.health==100&&g.Reserve==initialReserve+12&&!g.loot.Contains(ammoPickup)&&!g.loot.Contains(medPickup),"walking over supplies restores ammo and caps health without a tap");
        var spareKit=g.Drop(supplyPoint,EscapeLootKind.Health);
        yield return Frames();
        Check(g.loot.Contains(spareKit)&&g.Reserve==initialReserve+12,"full health keeps spare kit and consumed ammo is counted once");
        g.loot.Remove(spareKit);Destroy(spareKit.gameObject);g.Reserve=initialReserve;
        Check(c.lifeline.Guards.Count==5,"M2 opening reduced from six guards to five");
        yield return new WaitForSeconds(8);
        Check(c.lifeline.Guards.All(e=>e.ShotsFired==0)&&g.player.health==100,"M2 waits for detection at spawn");
        var sentry=c.lifeline.Guards[0];foreach(var e in c.lifeline.Guards)if(e!=sentry)e.gameObject.SetActive(false);
        sentry.motor.enabled=false;sentry.transform.position=c.lifeline.Origin+new Vector3(0,0,8);sentry.spawn=sentry.transform.position;sentry.transform.rotation=Quaternion.identity;sentry.motor.enabled=true;
        g.Teleport(c.lifeline.Point(0,3));yield return new WaitForSeconds(1);Check(!sentry.Alerted&&sentry.ShotsFired==0,"nearby player behind guard is not automatically detected");
        var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.transform.position=c.lifeline.Origin+new Vector3(0,2,10.5f);wall.transform.localScale=new Vector3(7,4,1);
        g.Teleport(c.lifeline.Point(0,14));Physics.SyncTransforms();yield return new WaitForSeconds(1);Check(!sentry.Alerted&&sentry.ShotsFired==0,"solid cover blocks first detection");
        Destroy(wall);yield return new WaitForSeconds(2);Check(sentry.Alerted&&sentry.ShotsFired>0,"guard spots and fires when player is in clear view");
        c.State.missionTwoCheckpoint=1;c.StartNumber(2);yield return Frames();Check(c.lifeline.Guards.Count==5,"cargo squad also reduced modestly");
        foreach(var guard in c.lifeline.Guards)guard.gameObject.SetActive(false);
        g.player.Damage(40,Vector3.zero);
        for(int i=0;i<90;i++)g.CampaignCombat(default,.05f,true);
        Check(g.player.health==60&&!g.Recovering,"damage prevents immediate healing");
        c.SetPaused(true);yield return new WaitForSeconds(.3f);Check(g.player.health==60,"pause freezes regeneration");c.SetPaused(false);
        for(int i=0;i<30;i++)g.CampaignCombat(default,.05f,true);
        Check(Mathf.Abs(g.player.health-64)<.1f&&g.Recovering,"four HP after one second of recovery");
        g.player.Damage(10,Vector3.zero);Check(!g.Recovering,"new hit interrupts healing");
        for(int i=0;i<250;i++)g.CampaignCombat(default,.05f,true);
        Check(Mathf.Abs(g.player.health-80)<.01f,"recovery caps at eighty");
        g.player.health=100;g.CampaignCombat(default,.05f,true);Check(g.player.health==100,"medical health above cap preserved");
        g.Magazine=0;g.Reserve=8;g.Reload();Check(g.ReloadRemaining>0&&!c.CanRefillAmmo,"reserve uses timed reload");
        for(int i=0;i<32;i++)g.CampaignCombat(default,.05f,true);
        Check(g.Magazine==8&&g.Reserve==0,"reload transfers remaining rounds");
        g.Magazine=0;c.RefillAmmo();Check(g.Magazine==12&&g.Reserve==48,"empty refill works");
        c.State.missionTwoCheckpoint=1;c.Run.seconds=222;c.Save();var saved=DhakaSaveStore.Read();
        Check(saved!=null&&saved.missionTwoCheckpoint==1&&saved.Record(2).seconds==222,"checkpoint and time survive disk round trip");
        c.State.missionTwoComplete=true;c.State.missionThreeStarted=true;c.State.missionThreeCheckpoint=2;c.State.legacyFlight=true;c.StartNumber(10);
        Check(g.Flying&&g.air.Health==240,"boarding checkpoint restores flight");
        c.Run.seconds=380;g.air.Health=155;c.airfield.Complete();yield return Frames();
        Check(c.Run.bestStars==3&&c.Controls.Root.Q<Button>("primary").text=="OPEN MAP"&&c.CanStart(11)&&!c.CanStart(12),"final landing opens chapter results");
        yield return new WaitForSeconds(.42f);
        var nextChapter=ScreenPoint(c.Controls.Root.Q<Button>("primary").worldBound.center);
        Touch(8,nextChapter,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();
        Touch(8,nextChapter,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
        Check(c.MapOpen&&c.SelectedMission==11&&c.Controls.Root.Q<Button>("mission-11")!=null,"landing button opens second map at mission 11");
        c.CloseMap();
        int high=c.Run.bestScore;c.StartMission(true);
        Check(c.CheckpointNumber==0&&!g.Flying&&c.Run.seconds==0&&c.Run.bestScore==high,"replay resets run and preserves best score");
        c.Run.seconds=700;c.Run.Finish(10,90);c.Save();saved=DhakaSaveStore.Read();
        Check(saved.Record(10).bestStars==3&&saved.Record(10).lastStars==1&&saved.Record(10).bestSeconds==380,"weaker replay preserves stars and best time");
        var rec=new ChapterRecord();rec.Begin(true,false);rec.Begin(false,true);rec.Finish(1,0);Check(rec.lastStars==2,"retry loses only M1 challenge star");
        rec.Begin(true,false);rec.alarmAtDocks=true;rec.Finish(2,0);Check(rec.lastStars==2,"alarm loses only M2 challenge star");
        Debug.Log("MOBILE_CONTROL_PASSED checks="+checks);Application.Quit(0);
    }
    private void CheckWarden()
    {
        c.State.missionOneComplete=true;c.State.missionTwoStarted=true;c.State.missionTwoCheckpoint=2;
        c.StartNumber(2);Physics.SyncTransforms();
        var m=c.lifeline;var w=m.Warden;
        Check(g.Active&&w!=null&&w.Plates==2,"M2 checkpoint restores Warden");
        void Player(float x,float z){g.Teleport(m.Point(x,z));Physics.SyncTransforms();}
        void Step(int ticks){for(int i=0;i<ticks;i++)g.CampaignCombat(default,.02f,true);}
        var start=w.transform.position;Step(25);
        float speed=(start.z-w.transform.position.z)*2;
        Check(speed>7.4f&&speed<8.2f,"immediate shielded pursuit speed "+speed);
        Player(4,116);Step(25);
        Check(w.AttackName=="BURST","moving burst with warning");
        start=w.transform.position;Player(-4,116);Step(23);
        var shots=FindObjectsByType<EscapeProjectile>().Where(p=>p.hostile).ToArray();
        Check(shots.Length==1&&Vector3.Dot(shots[0].direction,(g.player.AimPoint-shots[0].transform.position).normalized)>.999f,"burst tracks new player position");
        Check(Vector3.Distance(start,w.transform.position)>1.5f,"keeps moving during burst");
        Step(31);
        Check(FindObjectsByType<EscapeProjectile>().Count(p=>p.hostile)==6,"six projectiles in first burst");
        Player(0,116);
        for(int i=0;i<100&&w.AttackName!="CHARGE";i++)Step(1);
        Check(w.AttackName=="CHARGE","charge follows burst");
        start=w.transform.position;Step(21);
        Check(Vector3.Distance(w.transform.position,start)<.15f,"charge direction is telegraphed before movement");
        Player(12,116);Step(19);
        Check(Vector3.Distance(w.transform.position,start)>2.5f,"fast committed rush is dodgeable");
        Step(45);
        Check(g.player.health==100,"dodged rush causes no contact damage");
        Check(!m.CanDropLoad&&m.CraneCue.Contains("REMOTE"),"remote guidance precedes drop");
        Player(-6,117);m.Interact();Check(m.Remote,"remote available during pursuit");
        Player(0,128.5f);
        for(int i=0;i<180&&w.AttackName!="SHOCKWAVE";i++)Step(1);
        Check(m.InDropZone(w.transform.position)&&w.AttackName=="SHOCKWAVE","lure reaches crane with readable window");
        w.Actor.Damage(999,g.player.AimPoint);Check(w.Actor.health==900,"plates block ordinary damage");
        Check(m.CanDropLoad&&m.CraneCue.Contains("1 OF 2"),"first plate drop guidance");
        m.Interact();Player(10,119);
        Check(!m.CanDropLoad&&m.CraneCue.Contains("OUTSIDE"),"drop locks and shows safe zone guidance");
        for(int i=0;i<45;i++){Step(1);m.Tick(.02f);}
        Check(w.Plates==1&&w.Exposed&&w.Actor.health==800&&g.player.health==100,"dodge during descent preserves first cargo hit");
        w.Actor.Damage(999,g.player.AimPoint);
        Check(w.Actor.health==450&&!w.Exposed,"second plate protects remaining health");
        Step(66);start=w.transform.position;Step(12);
        Check(Vector3.Distance(start,w.transform.position)>.24f*9,"faster chase after first plate");
        for(int i=0;i<320;i++)m.Tick(.02f);
        Player(0,128.5f);
        for(int i=0;i<180&&w.AttackName!="SHOCKWAVE";i++)Step(1);
        Check(m.InDropZone(w.transform.position)&&m.CraneCooldown<=0,"second lure after cooldown");
        Check(m.CanDropLoad&&m.CraneCue.Contains("2 OF 2"),"second plate drop guidance");
        m.Interact();Player(9,118);
        for(int i=0;i<46;i++){Step(1);m.Tick(.02f);}
        Check(w.Plates==0&&w.Exposed,"second drop removes shield");
        w.Actor.Damage(999,g.player.AimPoint);m.Tick(.02f);
        Check(m.Step==LifelineStep.Escape&&c.CheckpointNumber==3,"defeat opens lockdown exit");

        c.State.missionTwoCheckpoint=2;c.StartNumber(2);w=m.Warden;Player(0,131);
        for(int i=0;i<70&&w.AttackName!="SHOCKWAVE";i++)Step(1);
        Check(w.AttackName=="SHOCKWAVE","close player gets shockwave warning");
        var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.transform.position=(g.player.AimPoint+w.Actor.AimPoint)*.5f;
        wall.transform.localScale=new Vector3(8,4,.4f);Physics.SyncTransforms();
        Step(45);Check(g.player.health==100,"cover stops shockwave");
        wall.SetActive(false);Destroy(wall);
        for(int i=0;i<110&&g.player.health==100;i++)Step(1);
        Check(g.player.health==68,"unprotected shockwave lands once");

        c.StartNumber(2);w=m.Warden;
        Player(-6,117);m.Interact();
        w.Actor.motor.enabled=false;
        w.transform.position=m.Origin+new Vector3(0,0,122);
        w.Actor.motor.enabled=true;
        Player(0,128.5f);
        for(int i=0;i<130&&!m.InDropZone(w.transform.position);i++)Step(1);
        Check(m.InDropZone(w.transform.position),"boss can pass a player blocking the direct path to the crane");
    }
    private IEnumerator AssistRegression(){
        var state=c.State;
        state.missionOneComplete=state.missionTwoComplete=state.missionThreeComplete=true;
        for(int i=3;i<=11;i++)if(i!=10)state.Record(i).complete=true;
        Check(c.StartNumber(12,true),"aim test / snowfield");
        yield return new WaitForSeconds(.35f);
        var joy=ScreenPoint(c.Controls.Root.Q<VisualElement>("move-stick").worldBound.center);
        var fire=ScreenPoint(c.Controls.Root.Q<Button>("attack").worldBound.center);
        foreach(var e in g.enemies)if(e!=null)e.gameObject.SetActive(false);
        Vector3 p=g.player.transform.position;
        var a=g.SpawnEnemy(p+new Vector3(5,0,2.9f),true);
        var rear=g.SpawnEnemy(p-Vector3.right*2,true);
        g.Magazine=12;int first=g.Shots;
        Physics.SyncTransforms();Time.timeScale=0;
        Touch(1,joy,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();
        Touch(1,joy+Vector2.right*110,UnityEngine.InputSystem.TouchPhase.Moved);yield return Frames();
        Check(c.AssistedTarget==a&&g.Shots==first,"preview 30 degrees, no automatic shot");
        var hitAt=fire-Vector2.right*55;
        Touch(2,hitAt,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();
        Touch(2,hitAt,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
        Check(g.Shots==first+1&&a.health==a.MaxHealth-30&&rear.health==rear.MaxHealth,"hit off-axis enemy not closer rear enemy");
        var b=g.SpawnEnemy(p+new Vector3(4.8f,0,-2.7f),true);
        Physics.SyncTransforms();
        Check(c.GroundTarget(Vector2.right,default)==a,"no flicker on near tie");
        a.health=0;a.motor.enabled=false;
        Check(c.GroundTarget(Vector2.right,default)==b,"retarget when first enemy dies");
        Check(c.GroundTarget(Vector2.left,default)==rear,"stick reversal clears lock");
        Check(c.GroundTarget(default,default)==rear,"stationary center selects nearest");
        var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.transform.position=p+new Vector3(2,0,-1);
        wall.transform.localScale=new Vector3(.45f,5,3);Physics.SyncTransforms();
        Check(c.GroundTarget(Vector2.right,default)==null,"blocked target excluded");
        c.PressFire(Vector2.right,Vector2.left);
        Check(g.Shots==first+2&&b.health==b.MaxHealth&&g.player.transform.forward.x>.999f,"cover blocks damage, fallback follows stick");
        wall.SetActive(false);Destroy(wall);
        b.transform.position=p+new Vector3(3,0,4);Physics.SyncTransforms();
        Check(c.GroundTarget(Vector2.right,default)==null,"out of cone remains unselected");
        foreach(float angle in new[]{39.9f,40f,40.1f,90f,180f}){
            var displacement=Quaternion.Euler(0,angle,0)*Vector3.forward;
            Check(float.IsPositiveInfinity(EscapeCommand.AimScore(displacement,Vector2.up,Vector2.zero,true))==(angle>40),"angular gate "+angle);
        }
        Touch(1,joy,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
        Time.timeScale=1;c.Controls.ClearInput();
    }
    private IEnumerator FireRegression()
    {
        c.State.missionOneComplete=c.State.missionTwoComplete=c.State.missionThreeComplete=true;
        for(int i=3;i<=9;i++)c.State.Record(i).complete=true;
        Check(c.StartNumber(4,true),"open jungle");
        c.Run.checkpoint=1;c.RestoreCheckpoint();
        yield return new WaitForSeconds(.4f);
        var joy=ScreenPoint(c.Controls.Root.Q<VisualElement>("move-stick").worldBound.center);
        var fire=ScreenPoint(c.Controls.Root.Q<Button>("attack").worldBound.center);
        // With the movement stick neutral the outer ring still provides free aim.
        Time.captureDeltaTime=1f/30;
        int start=g.Shots;
        for(int k=0;k<8;k++){
            float angle=k*Mathf.PI/4;
            var dir=new Vector2(Mathf.Sin(angle),Mathf.Cos(angle));
            var at=fire+dir*55;
            Touch(2,at,UnityEngine.InputSystem.TouchPhase.Began);
            yield return Frames();
            Check(g.Shots==start+k+1,"single stationary rim shot "+k);
            var line=GameObject.Find("Player bullet trail").GetComponent<LineRenderer>();
            var v=line.GetPosition(1)-line.GetPosition(0);
            Check(Vector2.Dot(new Vector2(v.x,v.z).normalized,dir)>.95f,"rim direction "+k);
            Touch(2,at,UnityEngine.InputSystem.TouchPhase.Ended);
            yield return new WaitForSeconds(.17f);
        }
        Check(!c.Controls.AttackHeld,"release FIRE");
        c.Controls.ClearInput();g.ResetCampaignCombat();g.Magazine=12;g.Reserve=24;
        foreach(int hold in new[]{0,9}){
            start=g.Shots;
            for(int k=0;k<5;k++){
                Touch(3,fire,UnityEngine.InputSystem.TouchPhase.Began);
                for(int frame=0;frame<hold;frame++)yield return null;
                Touch(3,fire,UnityEngine.InputSystem.TouchPhase.Ended);
                yield return Frames();
                Check(g.Shots==start+k+1&&!c.ReadInput().fire,"tap consumed before next input "+hold+" / "+k);
            }
            yield return new WaitForSeconds(.4f);
            Check(g.Shots==start+5,"no delayed shots "+hold);
        }
        g.ResetCampaignCombat();g.Magazine=1;g.Reserve=12;start=g.Shots;
        Touch(8,fire,UnityEngine.InputSystem.TouchPhase.Began);yield return new WaitForSeconds(.5f);
        Check(g.Shots==start+1&&g.Magazine==0&&g.ReloadRemaining==0,"no implicit reload on last shot");
        Touch(8,fire,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
        Touch(8,fire,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();
        Check(g.ReloadRemaining>0&&g.Shots==start+1,"empty fire starts reload only");
        Touch(8,fire,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
        for(int k=0;k<3;k++){
            Touch(8,fire,UnityEngine.InputSystem.TouchPhase.Began);
            Touch(8,fire,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
        }
        yield return new WaitForSeconds(1.8f);
        Check(g.Shots==start+1&&g.Magazine==12&&!c.ReadInput().fire,"reload never banks presses");
        Touch(8,fire,UnityEngine.InputSystem.TouchPhase.Began);yield return new WaitForSeconds(.8f);
        Check(g.Shots==start+2&&g.Magazine==11,"one long press after reload fires once");
        Touch(8,fire,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
        foreach(var (n,leg) in new[]{(3,1),(7,1),(11,2),(12,2),(14,1),(15,1),(17,1),(18,2),(19,2),(20,0),(20,3),(20,5)}){
            for(int i=11;i<n;i++)c.State.Record(i).complete=true;
            Check(c.StartNumber(n,true),"enter "+n);
            c.Run.checkpoint=leg;c.RestoreCheckpoint();yield return Frames();
            Check((c.Inland&&c.journey.Driving)||(c.Second&&c.eclipse.Riding),"vehicle "+n);
            yield return new WaitForSeconds(.2f);
            Touch(9,fire,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();
            Check(GameObject.Find("Player bullet trail")!=null&&!c.ReadInput().fire,"instant vehicle shot "+n);
            yield return new WaitForSeconds(.35f);
            Check(GameObject.Find("Player bullet trail")==null,"no repeated vehicle shot "+n);
            Touch(9,fire,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
            g.Automated=false;
            Touch(1,joy,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();
            foreach(Vector2 side in new[]{Vector2.right,Vector2.left}){
                // Reverse and fire on the same input update, touching the opposite rim.
                Touch(1,joy+side*110,UnityEngine.InputSystem.TouchPhase.Moved);
                Touch(2,fire-side*55,UnityEngine.InputSystem.TouchPhase.Began);
                yield return Frames();
                var trail=GameObject.Find("Player bullet trail");
                Check(trail!=null,"vehicle reacted "+n+"/"+leg);
                var beam=trail.GetComponent<LineRenderer>();
                var v=beam.GetPosition(1)-beam.GetPosition(0);v.y=0;
                Check(v.normalized.x*side.x>=EscapeCommand.AssistCos-.00001f,"vehicle side "+side.x+" M"+n+"/"+leg);
                Touch(2,fire-side*55,UnityEngine.InputSystem.TouchPhase.Ended);
                yield return new WaitForSeconds(.18f);
            }
            Touch(1,joy,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
            g.Automated=true;
        }
        // Unlike the directional unit checks above, use the live input path for
        // locomotion and measure actual travel during simultaneous hit reactions.
        foreach(int hz in new[]{30,60}){
            Time.captureDeltaTime=1f/hz;
            Check(c.StartNumber(4,true),"live sprint scene "+hz);
            c.Run.checkpoint=1;c.RestoreCheckpoint();yield return new WaitForSeconds(1.1f);
            g.Automated=false;
            Touch(1,joy,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();
            Touch(1,joy+Vector2.up*110,UnityEngine.InputSystem.TouchPhase.Moved);yield return Frames();
            var before=g.player.transform.position;
            var rotation=g.view.transform.rotation;
            int ammo=g.Magazine;start=g.Shots;
            for(int k=0;k<10;k++){
                var at=fire+55*(k%3==0?Vector2.down:k%3==1?Vector2.left:Vector2.right);
                Touch(2,at,UnityEngine.InputSystem.TouchPhase.Began);
                if(k==0||k==5)g.DamagePlayer(2,Vector3.left);
                yield return null;
                Touch(2,at,UnityEngine.InputSystem.TouchPhase.Ended);
                yield return null;
                Check(g.Shots==start+k+1&&g.Magazine==ammo-k-1,"live sprint shot "+k+" at "+hz);
                Check(Vector3.Dot(g.player.transform.forward,Vector3.forward)>=EscapeCommand.AssistCos-.00001f,"stick beats opposite rim "+hz+" / "+k);
                Check(Vector3.Dot(g.player.gun.forward,g.player.transform.forward)>.98f&&g.player.HasShotPose,"hands aligned "+k);
                Check(Quaternion.Angle(rotation,g.view.transform.rotation)<.1f,"steady moving camera "+k);
                for(int j=2;j<hz/10;j++)yield return null;
            }
            Touch(1,joy,UnityEngine.InputSystem.TouchPhase.Ended);
            float travel=g.player.transform.position.z-before.z;
            Check(travel>5.6f&&g.player.health<100,"sprint with impacts "+hz+"Hz distance "+travel);
            yield return new WaitForSeconds(.36f);
            Check(g.Shots==start+10&&!g.player.HasShotPose,"release after 10 running taps "+hz);
            g.Automated=true;
        }
        yield return AssistRegression();
        Check(c.StartNumber(10,true),"jet controls");
        c.State.missionThreeCheckpoint=3;c.RestoreCheckpoint();yield return new WaitForSeconds(.4f);
        var flight=c.airfield.Flight;
        Check(flight.Phase==DhakaFlightPhase.Battle,"flight combat");
        g.Automated=false;Touch(1,joy,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();
        foreach(Vector2 side in new[]{Vector2.right,Vector2.left,Vector2.up,Vector2.down}){
            int count=flight.CannonShots;
            Touch(1,joy+side*110,UnityEngine.InputSystem.TouchPhase.Moved);
            Touch(2,fire,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();
            Check(flight.CannonShots==count+1,"jet single tap "+side);
            var shot=FindObjectsByType<EscapeProjectile>(FindObjectsSortMode.None)
                .Where(p=>p.airborne&&!p.hostile&&!p.missile).OrderByDescending(p=>p.life).First();
            Check(shot.direction.z>0&&Vector2.Dot(side,new Vector2(shot.direction.x,shot.direction.y))>.24f,"jet bearing "+side);
            Touch(2,fire,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
        }
        Touch(1,joy,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
        g.Automated=true;
        Debug.Log("FIRE_REGRESSION_PASSED "+checks);Application.Quit();
    }
    private IEnumerator Frames(){yield return null;yield return null;}
    private Vector2 ScreenPoint(Vector2 p){float scale=Screen.width/c.Controls.Root.worldBound.width;return new Vector2(p.x*scale,Screen.height-p.y*scale);}
    private void Touch(int id,Vector2 p,UnityEngine.InputSystem.TouchPhase phase)=>InputSystem.QueueStateEvent(touch,new TouchState{touchId=id,position=p,phase=phase,pressure=phase==UnityEngine.InputSystem.TouchPhase.Ended||phase==UnityEngine.InputSystem.TouchPhase.Canceled?0:1});
    private void Check(bool pass,string label){if(!pass){Debug.LogError("MOBILE_CONTROL_FAILED "+label);Application.Quit(2);throw new Exception(label);}checks++;Debug.Log("MOBILE_CONTROL_CHECK "+label);}
}
#endif
