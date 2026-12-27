#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;

public sealed class MobileMissionCheck : MonoBehaviour
{
    private EscapeMission game;private DhakaMissionOne mission;private Mouse mouse;private Touchscreen touch;private Keyboard keyboard;private int checks;private bool inputMode;
    private int activeFrames;private float activeTime,maxFrame;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Launch()
    {
        var args=Environment.GetCommandLineArgs();
        if(Array.IndexOf(args,"-mobile-mission-check")>=0||Array.IndexOf(args,"-mobile-input-check")>=0)new GameObject("Mobile campaign verification").AddComponent<MobileMissionCheck>();
    }
    private IEnumerator Start()
    {
        Application.runInBackground=true;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        yield return new WaitForSeconds(1.5f);
        game=FindAnyObjectByType<EscapeMission>();mission=game.campaign;game.Automated=true;
        Check(mission!=null&&mission.Home,"campaign opens in original Adventure scene");
        Check(game.player.gameObject==game.bridge.city.player.gameObject,"original traveller is reused");
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-verify-continue")>=0)
        {
            Check(mission.State.missionOneComplete&&mission.State.unlockedMission==2,"cold application launch restores saved completion and unlock");
            mission.StartMission(true);Check(mission.State.unlockedMission==2&&!game.HasGun,"cold launch replay preserves progress and starts unarmed");Finish("CONTINUE");yield break;
        }
        foreach(var device in InputSystem.devices)if(device is Mouse||device is Keyboard||device is Touchscreen)InputSystem.DisableDevice(device);
        mouse=InputSystem.AddDevice<Mouse>();keyboard=InputSystem.AddDevice<Keyboard>();touch=InputSystem.AddDevice<Touchscreen>();
        mission.State.missionThreeComplete=false;mission.State.missionThreeStarted=false;mission.State.missionThreeCheckpoint=0;mission.State.activeCampaignMission=1;mission.State.missionTwoStarted=false;mission.State.missionTwoComplete=false;mission.State.campaignStarted=false;mission.State.missionOneComplete=false;mission.State.missionCheckpoint=0;mission.State.unlockedMission=1;
        mission.OpenCampaign();
        yield return Capture("Mission 1 Welcome.png");
        yield return Click("primary");Check(game.Active&&!game.HasGun,"start button starts unarmed Mission 1");
        Check(game.enemies.Count==5&&mission.gunEnemies.Count==4,"Mission 1 has one melee guard and four gun enemies");
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-verify-mission-transfer")>=0)
        {
            yield return Click("map");yield return Click("mission-2");yield return Click("close-map");
            mission.State.missionCheckpoint=2;mission.StartMission();yield return new WaitForSeconds(1.2f);game.DamagePlayer(999);yield return Click("primary");yield return Walk(mission.Point(0,81.6f));yield return Capture("Mission 1 Complete.png");
            yield return Click("primary");yield return Click("mission-2");yield return Capture("Mission Transition Diagnostic.png");
            Debug.Log("TRANSFER_DIAGNOSTIC map="+mission.MapOpen+" selected="+mission.SelectedMission+" complete="+mission.State.missionOneComplete+" home="+mission.Home+" canStart="+mission.CanStart(2)+" button="+mission.Controls.Root.Q<Button>("map-start").enabledSelf);
            Check(mission.MapOpen&&mission.SelectedMission==2&&mission.Controls.Root.Q<Button>("map-start").enabledSelf,"completion map enables Mission 2");
            yield return Click("map-start");Check(mission.CurrentMission==2&&game.Active,"completion button starts Mission 2");Finish("TRANSFER");yield break;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-mobile-input-check")>=0){yield return Inputs();Finish("INPUT");yield break;}
        yield return Walk(mission.Point(0,10));Check(mission.CanVault(),"low barrier exposes vault action");
        game.TestCommand=new EscapeCommand{interact=true};yield return null;game.TestCommand=default;yield return new WaitForSeconds(.7f);
        Check(game.player.transform.position.z>mission.Origin.z+13&&!mission.Vaulting,"vault lands on clear ground and releases controls");
        yield return Walk(mission.Point(0,18));Check(mission.Step==DhakaMissionStep.Crossing,"leaving alley advances objective");
        float health=game.player.health;
        yield return Walk(mission.Point(0,31.5f),true,20);
        Check(mission.State.missionCheckpoint==1&&mission.Step==DhakaMissionStep.Guard,"live traffic crossing reaches checkpoint 1");
        yield return Capture("Mission 1 Street.png");
        yield return Fight(mission.streetGuard,false);yield return null;
        Check(!game.HasGun&&mission.Step==DhakaMissionStep.Weapon,"guard drops a weapon without auto equipping");
        Vector3 weapon=mission.Target;yield return Walk(weapon);
        game.TestCommand=new EscapeCommand{interact=true};yield return null;game.TestCommand=default;yield return null;
        Check(game.HasGun&&game.Magazine==12&&mission.Step==DhakaMissionStep.GateGuard,"explicit pickup unlocks next objective");
        game.TestCommand=new EscapeCommand{fire=true,aim=game.player.AimPoint+Vector3.left*20};yield return new WaitForSeconds(.6f);game.TestCommand=default;
        Check(game.Magazine<12,"shots consume finite ammo");game.Reload();yield return new WaitForSeconds(1.7f);Check(game.Magazine==12&&game.Reserve<24,"reload transfers reserve ammo");
        Check(!game.ClearSight(mission.Origin+new Vector3(-2.8f,1.2f,48),mission.Origin+new Vector3(-2.8f,1.2f,54),game.player,game.player),"concrete cover blocks bullets and enemy sight");
        yield return Click("map");float elapsed=game.Elapsed;var car=mission.cars[0].position;yield return new WaitForSeconds(.3f);
        Check(mission.MapOpen&&game.Elapsed==elapsed&&mission.cars[0].position==car,"map freezes combat, timer and traffic");
        yield return Click("mission-2");Check(!mission.Controls.Root.Q<Button>("map-start").enabledSelf,"locked mission cannot start");yield return Capture("Mission Map Locked.png");
        yield return Click("close-map");Check(game.Active,"closing map resumes gameplay");
        yield return Walk(mission.Point(-6,44));yield return new WaitForSeconds(1.2f);
        int hostileShots=0;foreach(var enemy in mission.gunEnemies)hostileShots+=enemy.ShotsFired;
        Check(hostileShots>0,"armed patrols actually fire projectiles at player");
        yield return FightSquad(true);yield return null;
        Check(mission.Step==DhakaMissionStep.Switch,"all four gun enemies must fall before switch enables");
        yield return Walk(mission.Point(0,63));yield return Walk(mission.Point(4.8f,66.3f));
        Check(mission.Context()=="OPEN GATE","gate switch has context action");
        yield return Click("interact");yield return new WaitForSeconds(2.4f);
        Check(mission.State.missionCheckpoint==2&&mission.Step==DhakaMissionStep.Exit,"gate fully opens and checkpoint 2 saves");
        Check(mission.securityGate.position.y<-2,"open gate clears player capsule");
        yield return new WaitForSeconds(1);game.DamagePlayer(1000);Check(game.Stage==EscapeStage.Lost,"death shows retry screen");yield return Click("primary");
        Check(game.Active&&mission.Step==DhakaMissionStep.Exit&&game.player.health==100&&game.HasGun,"retry restores health, earned gun and gate checkpoint");
        yield return Walk(mission.Point(0,81.6f));Check(mission.State.missionOneComplete&&mission.State.unlockedMission==2&&game.Stage==EscapeStage.Won,"safe zone completes Mission 1 and unlocks only Mission 2");
        var saved=DhakaSaveStore.Read();Check(saved!=null&&saved.missionOneComplete&&saved.unlockedMission==2,"completion persists to disk");
        yield return Capture("Mission 1 Complete.png");yield return Click("primary");yield return Click("mission-2");
        yield return Capture("Mission Map Unlocked.png");
        Check(mission.MapOpen&&mission.SelectedMission==2&&mission.Controls.Root.Q<Button>("map-start").enabledSelf,"Mission 2 becomes playable after Mission 1; map="+mission.MapOpen+" selected="+mission.SelectedMission+" complete="+mission.State.missionOneComplete+" enabled="+mission.Controls.Root.Q<Button>("map-start").enabledSelf);
        int earnedMagazine=game.Magazine,earnedReserve=game.Reserve;yield return Click("map-start");
        Check(mission.CurrentMission==2&&game.HasGun&&game.Magazine==earnedMagazine&&game.Reserve==earnedReserve,"actual Mission 1 completion starts Mission 2 with earned inventory");
        mission.StartNumber(1,true);
        mission.CloseMap();mission.ShowHome();mission.OpenCampaign();Check(mission.State.missionOneComplete&&mission.State.unlockedMission==2,"campaign reopening preserves unlock");
        mission.StartMission(true);yield return null;Check(!game.HasGun&&mission.Step==DhakaMissionStep.Alley&&mission.State.unlockedMission==2,"replay resets encounter without removing campaign unlock");
        Finish("MISSION");
    }
    private void Update(){if(game!=null&&game.Active){activeFrames++;activeTime+=Time.unscaledDeltaTime;maxFrame=Mathf.Max(maxFrame,Time.unscaledDeltaTime);if(inputMode)game.TestCommand=mission.ReadInput();}}
    private IEnumerator Inputs()
    {
        inputMode=true;
        var before=game.player.transform.position;
        InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.UpArrow));yield return new WaitForSeconds(.6f);InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
        float walk=(game.player.transform.position-before).magnitude;Check(walk>1.4f,"physical up-arrow binding moves forward");
        before=game.player.transform.position;InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.UpArrow,Key.LeftShift));yield return new WaitForSeconds(.4f);InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
        Check((game.player.transform.position-before).magnitude/.4f>walk/.6f*1.4f,"Shift sprint is visibly faster than walking");
        mission.StartMission(true);yield return new WaitForSeconds(.2f);
        Vector2 center=ScreenPoint(mission.Controls.Root.Q("move-stick").worldBound.center);var up=center+Vector2.up*54*(Screen.width/mission.Controls.Root.worldBound.width);
        Touch(1,center,UnityEngine.InputSystem.TouchPhase.Began);yield return null;Touch(1,up,UnityEngine.InputSystem.TouchPhase.Moved);yield return new WaitForSeconds(.15f);
        Check(mission.Controls.Move.y>.8f,"touch joystick tracks full upward drag");
        var attack=ScreenPoint(mission.Controls.Root.Q<Button>("attack").worldBound.center);Touch(2,attack,UnityEngine.InputSystem.TouchPhase.Began);yield return new WaitForSeconds(.2f);
        Check(mission.Controls.AttackHeld&&mission.Controls.Move.y>.8f,"two simultaneous fingers move and attack; held="+mission.Controls.AttackHeld+" move="+mission.Controls.Move);
        Touch(2,attack,UnityEngine.InputSystem.TouchPhase.Ended);Touch(1,up,UnityEngine.InputSystem.TouchPhase.Ended);yield return new WaitForSeconds(.15f);
        Check(!mission.Controls.AttackHeld&&mission.Controls.Move==Vector2.zero,"finger release clears movement and attack");
        Touch(1,center,UnityEngine.InputSystem.TouchPhase.Began);yield return null;Touch(1,up,UnityEngine.InputSystem.TouchPhase.Moved);yield return null;
        yield return Click("pause");Check(game.Paused&&mission.Controls.Move==Vector2.zero&&!mission.Controls.AttackHeld,"pause cancels captured touch input");
        Touch(1,up,UnityEngine.InputSystem.TouchPhase.Canceled);yield return Click("primary");before=game.player.transform.position;yield return new WaitForSeconds(.3f);Check(Vector3.Distance(before,game.player.transform.position)<.1f,"resume does not retain stuck input");
        float zoom=mission.Zoom;yield return Click("zoom-out");Check(mission.Zoom>zoom,"zoom out button works");yield return Click("zoom-in");Check(mission.Zoom==zoom,"zoom in button works");
        mission.ChangeZoom(100);Check(mission.Zoom==14,"zoom far bound");mission.ChangeZoom(-100);Check(mission.Zoom==7.5f,"zoom near bound");mission.ChangeZoom(3);
        // Collision fixtures test actual movement, not direct transform advancement.
        inputMode=false;mission.StartMission(true);yield return Walk(mission.Point(0,10));
        game.TestCommand=new EscapeCommand{move=Vector2.up,sprint=true,aim=mission.Point(0,20)};yield return new WaitForSeconds(.6f);game.TestCommand=default;
        Check(game.player.transform.position.z<mission.Origin.z+11,"barrier blocks walking without passing through");
        yield return Walk(mission.Point(2.5f,10));yield return Walk(mission.Point(2.5f,16));Check(game.player.transform.position.z>mission.Origin.z+15,"wide alternate gap passes without snagging");
        // A car collision is a bounded damage event with a clear safe return.
        game.Teleport(mission.Origin+new Vector3(mission.cars[0].localPosition.x,1.05f,22));float hp=game.player.health;yield return new WaitForSeconds(.1f);
        Check(game.player.health<hp&&game.player.transform.position.z<mission.Origin.z+20,"traffic damages and returns player to pavement without trapping");
        mission.StartMission(true);yield return Walk(mission.Point(0,10));
        var blocker=GameObject.CreatePrimitive(PrimitiveType.Cube);blocker.transform.position=mission.Point(0,14);blocker.transform.localScale=new Vector3(2,2,2);Physics.SyncTransforms();mission.Interact();Check(!mission.Vaulting,"blocked vault landing is rejected");Destroy(blocker);yield return null;
        // A checkpoint fight remains finishable after every bullet has been spent.
        mission.State.missionCheckpoint=1;mission.StartMission();yield return Fight(mission.streetGuard,false);yield return null;yield return Walk(mission.Target);mission.Interact();
        game.Magazine=0;game.Reserve=0;game.Reload();Check(game.ReloadRemaining==0,"empty inventory cannot manufacture ammo");
        yield return Walk(mission.Point(-6,44));yield return FightSquad(false);
        Check(mission.GunEnemiesRemaining==0,"melee can finish all four gun enemies with zero ammo");
        game.Teleport(mission.Point(0,65)+Vector3.down*20);yield return null;yield return null;Check(game.player.transform.position.y>0,"out-of-bounds recovery returns to safe ground");
        Screen.SetResolution(1600,720,false);yield return new WaitForSeconds(.6f);yield return Capture("Mission 1 Wide Mobile Layout.png");
        Check(mission.Controls.Root.Q("move-stick").worldBound.xMax<mission.Controls.Root.Q<Button>("attack").worldBound.xMin,"wide mobile joystick and attack controls do not overlap");
        Screen.SetResolution(960,720,false);yield return new WaitForSeconds(.6f);yield return Capture("Mission 1 Tablet Layout.png");
        Check(mission.Controls.Root.Q("move-stick").worldBound.xMax<mission.Controls.Root.Q<Button>("attack").worldBound.xMin,"tablet joystick and attack controls do not overlap");
    }
    private IEnumerator Walk(Vector3 target,bool sprint=false,float timeout=18)
    {
        float deadline=Time.time+timeout;
        while(Time.time<deadline)
        {
            var delta=target-game.player.transform.position;delta.y=0;if(delta.magnitude<.55f)break;
            game.TestCommand=new EscapeCommand{move=new Vector2(delta.x,delta.z).normalized,aim=target,sprint=sprint};yield return null;
        }
        game.TestCommand=default;var remaining=target-game.player.transform.position;remaining.y=0;
        Check(remaining.magnitude<.8f,"walk reaches "+(target-mission.Origin).ToString("F1")+" without snagging; position="+(game.player.transform.position-mission.Origin));
    }
    private IEnumerator Fight(EscapeActor enemy,bool ranged)
    {
        float deadline=Time.time+30;bool warning=false;
        while(enemy.Alive&&game.Active&&Time.time<deadline)
        {
            warning|=enemy.Windup>0;var delta=enemy.transform.position-game.player.transform.position;delta.y=0;
            game.TestCommand=new EscapeCommand{move=delta.magnitude>(ranged?11:2)?new Vector2(delta.x,delta.z).normalized:Vector2.zero,aim=enemy.AimPoint,fire=ranged,melee=!ranged};yield return null;
        }
        game.TestCommand=default;Check(!enemy.Alive&&game.Active,"fight defeats "+enemy.name+" using "+(ranged?"earned gun":"melee"));
    }
    private IEnumerator FightSquad(bool ranged)
    {
        foreach(var enemy in mission.gunEnemies)
        {
            // Approach on the open west lane, then use a clear firing lane beyond each cover.
            if(enemy.gateGuard&&mission.CourtyardRemaining==0)
            {
                yield return Walk(mission.Point(-6,60));
            }
            yield return Fight(enemy,ranged);
            if(game.player.health<80)
            {
                EscapeLoot medicine=null;float distance=float.MaxValue;
                foreach(var item in game.loot)if(item!=null&&item.kind==EscapeLootKind.Health){float d=Vector3.Distance(item.transform.position,game.player.transform.position);if(d<distance){distance=d;medicine=item;}}
                if(medicine!=null)
                {
                    // Reach the pickup by a wide side route rather than straight through cover.
                    float x=medicine.original.x;yield return Walk(new Vector3(x,1.05f,game.player.transform.position.z));yield return Walk(medicine.original);mission.Interact();
                }
            }
        }
    }
    private void Touch(int id,Vector2 pos,UnityEngine.InputSystem.TouchPhase phase)=>InputSystem.QueueStateEvent(touch,new TouchState{touchId=id,position=pos,phase=phase,pressure=phase==UnityEngine.InputSystem.TouchPhase.Ended?0:1});
    private Vector2 ScreenPoint(Vector2 panel){float scale=Screen.width/mission.Controls.Root.worldBound.width;return new Vector2(panel.x*scale,Screen.height-panel.y*scale);}
    private IEnumerator Click(string name)
    {
        yield return new WaitForSeconds(.2f);var button=mission.Controls.Root.Q<Button>(name);Check(button!=null&&button.resolvedStyle.display!=DisplayStyle.None,"visible button "+name);
        var point=ScreenPoint(button.worldBound.center);InputSystem.QueueStateEvent(mouse,new MouseState{position=point});yield return null;
        InputSystem.QueueStateEvent(mouse,new MouseState{position=point}.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left));yield return null;yield return null;
        InputSystem.QueueStateEvent(mouse,new MouseState{position=point});yield return new WaitForSeconds(.15f);
        // Gameplay consumes the same queued action commands as the live touch input.
        if(!inputMode&&game.Active){var command=mission.Controls.ConsumeInput();if(command.interact||command.dodge||command.reload){game.TestCommand=command;yield return null;game.TestCommand=default;}}
    }
    private IEnumerator Capture(string name)
    {
        string output=Environment.GetEnvironmentVariable("DHAKA_TEST_OUTPUT");if(string.IsNullOrEmpty(output))yield break;
        yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(output,name));yield return new WaitForSeconds(.25f);
    }
    private void Check(bool value,string label){if(!value){Debug.LogError("DHAKA_MOBILE_FAILED "+label);Application.Quit(2);throw new Exception(label);}checks++;Debug.Log("MOBILE_CHECK "+label);}
    private void Finish(string kind){Debug.Log("DHAKA_MOBILE_"+kind+"_PASSED count="+checks+" averageFPS="+(activeFrames/Mathf.Max(.001f,activeTime)).ToString("F1")+" longestFrameMs="+(maxFrame*1000).ToString("F1"));Application.Quit(0);}
}
#endif
