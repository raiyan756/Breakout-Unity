#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;

public sealed class AirfieldMissionCheck : MonoBehaviour
{
    private EscapeMission g;private DhakaMissionOne c;private DhakaMissionThree m;private DhakaCampaignFlight f;private Mouse mouse;
    private int checks,frames;private float seconds,maxFrame;
    private Touchscreen touch;private bool uiInput;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Launch(){if(Array.IndexOf(Environment.GetCommandLineArgs(),"-airfield-check")>=0)new GameObject("Mission 10 verification").AddComponent<AirfieldMissionCheck>();}
    private IEnumerator Start()
    {
        Application.runInBackground=true;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.SetStackTraceLogType(LogType.Log,StackTraceLogType.None);
        yield return new WaitForSeconds(1.5f);Screen.SetResolution(1281,720,false);yield return new WaitForSeconds(.3f);Screen.SetResolution(1280,720,false);yield return new WaitForSeconds(.3f);g=FindAnyObjectByType<EscapeMission>();c=g.campaign;m=c.airfield;f=m.Flight;g.Automated=true;Time.timeScale=1.5f;
        Check(c!=null&&m!=null&&c.Home,"campaign and Mission 10 initialize");
        if(Has("-verify-airfield-continue")){Check(c.CurrentMission==10&&c.State.missionThreeComplete&&c.State.unlockedMission==10,"cold launch restores completion and unlock");c.StartMission(true);Check(m.Step==DhakaAirfieldStep.Entry&&m.Guards.Count==18&&c.State.unlockedMission==10,"replay restores ground encounter without losing unlock");Finish("CONTINUE");yield break;}
        foreach(var device in InputSystem.devices)if(device is Mouse||device is Touchscreen||device is Keyboard)InputSystem.DisableDevice(device);mouse=InputSystem.AddDevice<Mouse>();
        c.State.activeCampaignMission=1;c.State.missionThreeStarted=false;c.State.missionThreeComplete=false;c.State.missionThreeCheckpoint=0;c.State.missionTwoComplete=false;c.State.missionOneComplete=true;c.State.unlockedMission=2;
        c.State.legacyFlight=false;c.State.inland=null;Check(!c.StartNumber(10),"Mission 10 locked before Mission 2 completion");c.State.missionTwoComplete=true;for(int id=3;id<=9;id++)c.State.Record(id).complete=true;c.State.UpgradeChapter();c.State.airfieldMagazine=9;c.State.airfieldReserve=43;
        c.OpenMap();yield return Click("mission-10");yield return Click("map-start");
        Check(c.CurrentMission==10&&g.Active&&m.Guards.Count==18,"map starts eighteen-defender Mission 10; selected="+c.SelectedMission+" current="+c.CurrentMission+" map="+c.MapOpen+" active="+g.Active+" guards="+m.Guards.Count);Check(g.Magazine==9&&g.Reserve==43,"earned ammo carries into airfield");
        Check(!c.power.World.gameObject.activeSelf&&!c.missionOneWorld.gameObject.activeSelf&&m.World.gameObject.activeSelf,"only daytime Mission 10 scenery is active");
        Check(!RenderSettings.fog&&g.view.backgroundColor.b>.8f&&RenderSettings.ambientLight.r>.6f,"bright clear daytime environment");
        Check(c.Controls.Root.Q<Button>("attack").worldBound.width>=64&&c.Controls.Root.Q<Button>("attack").resolvedStyle.display==DisplayStyle.Flex,"Mission 10 retains a visible large fire target");
        yield return Capture("Mission 10 Daytime Airfield.png");
        if(Has("-verify-airfield-landing")){
            c.State.missionThreeStarted=true;c.State.missionThreeCheckpoint=3;c.StartMission();
            foreach(var e in g.air.enemies)e.Damage(999);
            typeof(DhakaCampaignFlight).GetProperty("Phase").SetValue(f,DhakaFlightPhase.Approach);
            typeof(DhakaCampaignFlight).GetMethod("SetApproach",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(f,null);
            g.air.plane.position=new Vector3(0,20,f.Destination.z-100);yield return new WaitForSeconds(.3f);
            yield return Capture("Mission 10 Landing Diagnostic.png");yield return Click("interact");
            Debug.Log("LAND_DIAGNOSTIC phase="+f.Phase+" canLand="+f.CanLand+" active="+g.Active+" distance="+(f.Destination.z-g.air.plane.position.z));
            Check(f.Phase==DhakaFlightPhase.Landing,"mobile tap engages landing");yield return new WaitForSeconds(9.3f);Check(g.Stage==EscapeStage.Won,"landing completes");yield return Click("primary");Check(c.MapOpen,"completion map opens");Finish("LANDING");yield break;
        }
        if(Has("-verify-airfield-map")){m.Complete();yield return Capture("Mission 10 Map Diagnostic.png");yield return Click("primary");yield return Capture("Mission 10 Map After Click.png");Check(c.MapOpen,"completion primary opens map");yield return Click("mission-4");Check(!c.Controls.Root.Q<Button>("map-start").enabledSelf,"future mission cannot start");Finish("MAP");yield break;}
        if(Has("-verify-flight-systems")){yield return Systems();Finish("SYSTEMS");yield break;}
        if(Has("-verify-flight-only")){c.State.missionThreeStarted=true;c.State.missionThreeCheckpoint=2;c.StartMission();}
        else {
        Check(m.Context()=="","remote board/card interaction is blocked");m.Interact();Check(c.State.missionThreeCheckpoint==0,"remote use cannot skip combat");
        yield return Walk(m.Point(-8,6));c.Interact();Check(g.Reserve==55,"entrance ammunition is collected explicitly");
        for(int group=0;group<2;group++){
            yield return Walk(m.Point(-9,group==0?10:33));
            for(int i=group*6;i<group*6+6;i++)yield return Fight(m.Guards[i]);
            yield return Walk(m.Point(-9,group==0?31:58));yield return Walk(m.Point(8,group==0?31:58));c.Interact();
        }
        Check(m.Step==DhakaAirfieldStep.Card,"twelve defeated guards unlock access card");yield return Walk(m.Point(6,55));yield return Click("interact");Check(c.State.missionThreeCheckpoint==1&&m.Step==DhakaAirfieldStep.Hangar,"explicit card pickup saves ground checkpoint");
        int magazine=g.Magazine,reserve=g.Reserve;yield return KillPlayer();yield return Click("primary");Check(m.Guards.Count==6&&g.Magazine==magazine&&g.Reserve==reserve&&g.player.health==100,"ground retry preserves card and exact ammo");
        yield return Walk(m.Point(-8,58));c.Interact();yield return Walk(m.Point(-9,63));
        for(int i=0;i<6;i++)yield return Fight(m.Guards[i]);
        yield return Walk(m.Point(-9,85));yield return Walk(m.Point(8,85));c.Interact();yield return Walk(m.Point(6,86));yield return Click("interact");yield return new WaitForSeconds(2.2f);
        Check(m.Step==DhakaAirfieldStep.Board&&m.Gate.localPosition.y<-2,"cleared runway gate opens fully");
        yield return Walk(m.Point(0,89));yield return Walk(m.Point(0,101));yield return Capture("Mission 10 Earned Fighter.png");yield return Click("interact");
        Check(c.State.missionThreeCheckpoint==2&&g.Flying&&!g.player.motor.enabled,"boarding saves flight checkpoint and disables ground movement");
        }
        yield return new WaitForSeconds(6.3f);Check(f.Wave==1&&f.Living==3&&g.air.plane.position.y>=59,"assisted takeoff reaches safe flight and first incoming three-plane formation");
        yield return Capture("Mission 10 Air Battle.png");
        float deadline=Time.time+280;bool captured=false;int maximumLiving=0;bool radarSeen=false,aceSeen=false;
        while(g.Active&&f.Phase==DhakaFlightPhase.Battle&&Time.time<deadline){
            float t=f.FlightSeconds;maximumLiving=Mathf.Max(maximumLiving,f.Living);radarSeen|=f.RadarZone;aceSeen|=f.Ace!=null;
            g.TestCommand=new EscapeCommand{move=new Vector2(Mathf.Sin(t*.65f)*.45f,f.RadarZone?(g.air.plane.position.y>30?-.6f:0):Mathf.Sin(t*.8f)*.3f),fire=true,missile=g.air.Lock>=1,flare=g.air.MissileWarning,dodge=g.air.MissileWarning&&g.air.FlareCooldown>0};
            if(f.Wave>=3&&!captured){captured=true;yield return Capture("Mission 10 Interceptor Waves.png");}
            yield return null;
        }
        g.TestCommand=default;Check(g.Active&&f.Phase==DhakaFlightPhase.Approach,"live cannon/missile combat completes route and defeats Ace; hull="+g.air.Health+" destroyed="+g.air.Destroyed);
        Check(f.Travel>=f.RouteLength&&f.Ace!=null&&!f.Ace.Alive&&aceSeen,"destination requires full route and defeated Ace");Check(radarSeen&&f.Formations>=4&&maximumLiving<=6,"radar challenge and continuous formations respect six-attacker cap");Check(f.ProjectileCapacity<=128,"projectile reuse remains bounded during complete combat");Check(f.CannonShots>20&&f.MissilesFired>0,"actual cannon and locked missiles fired");Check(c.State.missionThreeCheckpoint==3,"mid-flight checkpoint saves through radar sector");
        // Fly toward the marked corridor; landing remains an explicit action.
        float landingDeadline=Time.time+35;while(g.Active&&!f.CanLand&&Time.time<landingDeadline){var p=g.air.plane.position;g.TestCommand=new EscapeCommand{move=new Vector2(Mathf.Clamp(-p.x*.15f,-1,1),p.y>21?-1:0)};yield return null;}
        g.TestCommand=default;Check(f.CanLand,"normal steering reaches landing corridor");yield return Capture("Mission 10 Landing Approach.png");yield return Click("interact");Check(f.Phase==DhakaFlightPhase.Landing,"LAND starts controlled approach");
        yield return new WaitForSeconds(9.3f);Check(g.Stage==EscapeStage.Won&&f.Phase==DhakaFlightPhase.Landed&&g.air.plane.position.y==1.5f,"assisted touchdown completes without crash");Check(c.State.missionThreeComplete&&c.State.unlockedMission==10,"Campaign completes on safe landing");
        var save=DhakaSaveStore.Read();Check(save!=null&&save.missionThreeComplete&&save.activeCampaignMission==10,"completion saved to disk");yield return Capture("Mission 10 Complete.png");yield return Click("primary");yield return Capture("Mission 10 Unlocked Map.png");Check(c.MapOpen,"completion primary opens mission map");yield return Click("mission-4");Check(!c.Controls.Root.Q<Button>("map-start").enabledSelf,"future Mission 4 remains labelled unavailable");Finish("MISSION");
    }
    private IEnumerator Systems()
    {
        c.State.missionThreeStarted=true;c.State.missionThreeCheckpoint=2;c.StartMission();yield return new WaitForSeconds(6.3f);
        Check(f.Phase==DhakaFlightPhase.Battle&&f.Living==3,"flight checkpoint starts three incoming interceptors");
        if(touch==null)touch=InputSystem.AddDevice<Touchscreen>();uiInput=true;Vector2 stick=ScreenPoint(c.Controls.Root.Q("move-stick").worldBound.center);float scale=Screen.width/c.Controls.Root.worldBound.width;
        int shots=f.CannonShots;float x=g.air.plane.position.x;Touch(1,stick,UnityEngine.InputSystem.TouchPhase.Began);yield return null;Touch(1,stick+new Vector2(40,10)*scale,UnityEngine.InputSystem.TouchPhase.Moved);Touch(2,ScreenPoint(c.Controls.Root.Q<Button>("attack").worldBound.center),UnityEngine.InputSystem.TouchPhase.Began);yield return new WaitForSeconds(.5f);
        Check(g.air.plane.position.x>x+3&&f.CannonShots>shots,"two fingers steer and fire simultaneously");Touch(1,stick,UnityEngine.InputSystem.TouchPhase.Ended);Touch(2,ScreenPoint(c.Controls.Root.Q<Button>("attack").worldBound.center),UnityEngine.InputSystem.TouchPhase.Ended);yield return new WaitForSeconds(.2f);uiInput=false;g.TestCommand=default;Check(c.Controls.Move==Vector2.zero&&!c.Controls.AttackHeld,"touch release clears steering and cannon");yield return Capture("M3 New Flight HUD.png");
        c.SetPaused(true);var pos=g.air.plane.position;float elapsed=f.FlightSeconds;yield return new WaitForSeconds(.3f);Check(g.air.plane.position==pos&&f.FlightSeconds==elapsed,"pause freezes flight");c.SetPaused(false);
        yield return Click("boost");yield return new WaitForSeconds(.5f);Check(f.Speed>40&&f.BoostCooldown>0,"mobile boost accelerates and starts cooldown");
        var missile=g.Projectile(g.air.plane.position+Vector3.forward*80,g.air.plane.position,1,24,true,true,true);missile.target=g.air.plane;yield return Click("melee");Check(!missile.gameObject.activeSelf&&g.air.FlareCooldown>0,"mobile flare recycles incoming missile");
        yield return Click("dodge");float hp=g.air.Health;g.air.Damage(50);Check(g.air.Health==hp&&g.air.RollCooldown>0,"roll protects during evasion");
        g.TestCommand=new EscapeCommand{move=Vector2.down};yield return new WaitForSeconds(3);g.TestCommand=default;Check(g.air.plane.position.y>=18&&g.Active,"low-altitude assist prevents accidental terrain contact");
        g.air.RollTime=0;g.air.plane.position=new Vector3(0,.5f,g.air.plane.position.z);yield return null;yield return null;Check(g.Stage==EscapeStage.Lost,"actual terrain impact fails cleanly");yield return Click("primary");Check(f.Phase==DhakaFlightPhase.Takeoff&&g.air.Health==240,"crash retries flight without repeating ground battle");
        c.State.missionThreeCheckpoint=3;c.StartMission();Check(f.Travel>=3100&&f.Phase==DhakaFlightPhase.Battle&&f.Living==3,"mid-route retry restores safe flight checkpoint");
        typeof(DhakaCampaignFlight).GetProperty("Phase").SetValue(f,DhakaFlightPhase.Approach);typeof(DhakaCampaignFlight).GetMethod("SetApproach",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(f,null);
        g.air.plane.position=new Vector3(50,60,f.Destination.z-12);yield return new WaitForSeconds(.5f);Check(f.GoArounds==1&&g.Active&&!c.State.missionThreeComplete,"missed landing offers go-around without completing mission");
        g.air.plane.position=new Vector3(0,20,f.Destination.z-100);yield return new WaitForSeconds(.5f);Check(f.CanLand,"aligned slow approach enables landing");yield return Capture("M3 Haven Approach.png");f.Land();shots=f.CannonShots;g.TestCommand=new EscapeCommand{fire=true,missile=true,move=Vector2.down};yield return new WaitForSeconds(9.3f);g.TestCommand=default;Check(g.Stage==EscapeStage.Won&&f.CannonShots==shots,"landing suppresses weapons and downward input");
    }
    private bool Has(string arg)=>Array.IndexOf(Environment.GetCommandLineArgs(),arg)>=0;
    private void Update(){if(g!=null&&g.Active){frames++;seconds+=Time.unscaledDeltaTime;maxFrame=Mathf.Max(maxFrame,Time.unscaledDeltaTime);if(uiInput)g.TestCommand=c.ReadInput();}}
    private Vector2 ScreenPoint(Vector2 p){float scale=Screen.width/c.Controls.Root.worldBound.width;return new Vector2(p.x*scale,Screen.height-p.y*scale);}
    private void Touch(int id,Vector2 p,UnityEngine.InputSystem.TouchPhase phase)=>InputSystem.QueueStateEvent(touch,new TouchState{touchId=id,position=p,phase=phase,pressure=phase==UnityEngine.InputSystem.TouchPhase.Ended?0:1});
    private IEnumerator Walk(Vector3 target){var nav=new EscapeEnemyNavigation();float end=Time.time+22;while(g.Active&&Time.time<end){var d=target-g.player.transform.position;d.y=0;if(d.magnitude<.55f)break;g.TestCommand=new EscapeCommand{move=new Vector2(nav.Steer(g.player,target).x,nav.Steer(g.player,target).z),sprint=true,aim=target};yield return null;}g.TestCommand=default;var delta=target-g.player.transform.position;delta.y=0;Check(delta.magnitude<.8f,"walk "+(target-m.Origin)+" position="+(g.player.transform.position-m.Origin));}
    private IEnumerator Fight(EscapeActor enemy){float end=Time.time+60;var nav=new EscapeEnemyNavigation();while(g.Active&&enemy.Alive&&Time.time<end){var d=enemy.transform.position-g.player.transform.position;d.y=0;bool ammo=g.Magazine+g.Reserve>0;bool sight=g.ClearSight(g.player.AimPoint,enemy.AimPoint,g.player,enemy);var move=d.magnitude>(ammo?10:2)||!sight?nav.Steer(g.player,enemy.transform.position):Vector3.zero;bool dodge=false;foreach(var e in m.Guards)if(e.Alive&&c.CanEngage(e)&&e.Windup>.1f)dodge=true;if(dodge){move=Vector3.Cross(Vector3.up,d.normalized);if(g.player.transform.position.x>10)move.x=-Mathf.Abs(move.x);if(g.player.transform.position.x< -10)move.x=Mathf.Abs(move.x);}
        if(g.player.health<50||g.Magazine+g.Reserve<15){EscapeLoot supply=null;float nearest=22;foreach(var item in g.loot)if(item!=null&&item.kind==(g.player.health<50?EscapeLootKind.Health:EscapeLootKind.Ammo)){float distance=Vector3.Distance(item.transform.position,g.player.transform.position);if(distance<nearest){nearest=distance;supply=item;}}if(supply!=null){if(nearest<2.7f)c.Interact();else move=nav.Steer(g.player,supply.transform.position);}}
        g.TestCommand=new EscapeCommand{move=new Vector2(move.x,move.z),sprint=true,dodge=dodge,fire=ammo,melee=!ammo,aim=enemy.AimPoint};yield return null;}
        g.TestCommand=default;Check(!enemy.Alive&&g.Active,"defeat "+enemy.name+" HP="+g.player.health+" ammo="+(g.Magazine+g.Reserve));c.Interact();}
    private IEnumerator KillPlayer(){yield return new WaitForSeconds(1.1f);g.DamagePlayer(999);yield return null;Check(g.Stage==EscapeStage.Lost,"ground death shows checkpoint retry");}
    private IEnumerator Click(string name)
    {
        yield return new WaitForSeconds(.3f);
        var b=c.Controls.Root.Q<Button>(name);Check(b!=null&&b.enabledInHierarchy&&b.worldBound.width>0,"UI action "+name);
        var point=b.worldBound.center;var screen=ScreenPoint(point);
        Debug.Log("CLICK_DIAGNOSTIC "+name+" picked="+c.Controls.Root.panel.Pick(point)?.name+" selected="+c.SelectedMission+" map="+c.MapOpen+" stage="+g.Stage);
        if(touch==null)touch=InputSystem.AddDevice<Touchscreen>();
        Touch(7,screen,UnityEngine.InputSystem.TouchPhase.Began);yield return new WaitForSeconds(.12f);
        Touch(7,screen,UnityEngine.InputSystem.TouchPhase.Ended);yield return new WaitForSeconds(.3f);
        if(g.Active){g.TestCommand=c.Controls.ConsumeInput();Debug.Log("COMMAND_DIAGNOSTIC "+name+" interact="+g.TestCommand.interact+" flare="+g.TestCommand.flare);yield return null;g.TestCommand=default;}
    }
    private IEnumerator Capture(string name){string path=Environment.GetEnvironmentVariable("DHAKA_TEST_OUTPUT");if(string.IsNullOrEmpty(path))yield break;yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(path,name));yield return new WaitForSeconds(.3f);}
    private void Check(bool ok,string text){if(!ok){Debug.LogError("DHAKA_AIRFIELD_FAILED "+text);Application.Quit(2);throw new Exception(text);}checks++;Debug.Log("AIRFIELD_CHECK "+text);}
    private void Finish(string label){Debug.Log("DHAKA_AIRFIELD_"+label+"_PASSED count="+checks+" averageFPS="+(frames/Mathf.Max(.001f,seconds)).ToString("F1")+" longestFrameMs="+(maxFrame*1000).ToString("F1"));Application.Quit(0);}
}
#endif
