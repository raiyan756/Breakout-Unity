#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;

public sealed class PowerMissionCheck : MonoBehaviour
{
    private EscapeMission game;private DhakaMissionOne campaign;private DhakaMissionTwo power;private Mouse mouse;private int checks,frames;private float seconds,maxFrame;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Launch()
    {
        var args=Environment.GetCommandLineArgs();if(Array.IndexOf(args,"-power-mission-check")>=0||Array.IndexOf(args,"-power-systems-check")>=0)new GameObject("Mission 2 verification").AddComponent<PowerMissionCheck>();
    }
    private IEnumerator Start()
    {
        Application.runInBackground=true;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        Application.SetStackTraceLogType(LogType.Log,StackTraceLogType.None);
        yield return new WaitForSeconds(1.5f);game=FindAnyObjectByType<EscapeMission>();campaign=game.campaign;power=campaign.power;game.Automated=true;
        Check(game.player.gameObject==game.bridge.city.player.gameObject,"same player and Adventure scene");
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-verify-power-continue")>=0)
        {
            Check(campaign.CurrentMission==2&&campaign.State.missionTwoComplete&&campaign.State.unlockedMission==3,"cold launch restores Mission 2 and Mission 3 unlock");
            campaign.StartMission(true);Check(!power.BreakerOff&&!power.FuseCollected&&power.Step==DhakaPowerStep.Checkpoint&&campaign.State.unlockedMission==3,"Mission 2 replay resets puzzle without losing unlock");Finish("CONTINUE");yield break;
        }
        foreach(var device in InputSystem.devices)if(device is Mouse)InputSystem.DisableDevice(device);mouse=InputSystem.AddDevice<Mouse>();
        var state=campaign.State;state.missionThreeComplete=false;state.missionThreeStarted=false;state.missionThreeCheckpoint=0;state.activeCampaignMission=1;state.missionOneComplete=false;state.missionTwoComplete=false;state.missionTwoStarted=false;state.missionTwoCheckpoint=0;state.unlockedMission=1;
        Check(!campaign.StartNumber(2)&&campaign.CurrentMission==1,"Mission 2 cannot start before Mission 1 is complete");
        state.missionOneComplete=true;state.unlockedMission=2;state.campaignMagazine=7;state.campaignReserve=19;
        campaign.OpenMap();yield return Click("mission-2");Check(campaign.Controls.Root.Q<Button>("map-start").enabledSelf,"unlocked Mission 2 has enabled play button");yield return Click("map-start");
        Check(campaign.CurrentMission==2&&game.Active&&game.HasGun&&game.Magazine==7&&game.Reserve==19,"map starts Mission 2 with earned weapon and exact carried ammunition");
        Check(!campaign.missionOneWorld.gameObject.activeSelf&&power.World.gameObject.activeSelf,"only current mission scenery is active");
        Check(power.Guards.Count==6&&power.Remaining(3)==0,"six initial shooters; two defense waves spawn later");
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-power-systems-check")>=0){yield return Systems();Finish("SYSTEMS");yield break;}
        yield return Capture("Mission 2 Start.png");
        yield return Walk(power.Point(-6,6));campaign.Interact();Check(game.Reserve==31,"early ammo cache is explicitly collected");
        yield return Fight(power.Guards[0]);yield return Fight(power.Guards[1]);yield return null;Check(power.Step==DhakaPowerStep.Isolate,"both feeder guards must fall before isolation");
        yield return Walk(power.Point(7,17));campaign.Interact();
        // Walk the dry route while the crossing remains live, then test its damage separately.
        yield return Walk(power.Point(-8.5f,7));yield return Walk(power.Point(-8.5f,28));
        Check(!power.BreakerOff&&!power.LiveWater(game.player.transform.position),"dry walkway crosses live water without disabling the hazard");
        yield return Capture("Mission 2 Live Crossing.png");
        yield return Walk(power.Point(-8.5f,18));game.Teleport(power.Point(0,22));float hp=game.player.health;yield return new WaitForSeconds(.15f);
        Check(game.player.health<hp&&game.player.transform.position.z<power.Origin.z+20,"live-water contact damages and recovers to pavement");
        yield return Walk(power.Point(-8.5f,18));yield return Walk(power.Point(-8.5f,13));yield return Walk(power.Point(-7,13));
        Check(campaign.Context()=="ISOLATE POWER","breaker context appears within reach");yield return Click("interact");
        Check(power.BreakerOff&&!power.LiveWater(power.Point(0,23))&&power.Step==DhakaPowerStep.Depot,"breaker visibly and functionally de-energizes water");
        yield return Walk(power.Point(-8.5f,13));yield return Walk(power.Point(-8.5f,18));yield return Walk(power.Point(0,18));hp=game.player.health;
        yield return Walk(power.Point(0,29));Check(game.player.health==hp,"isolated water can be crossed without electrical damage");
        yield return Walk(power.Point(-7,29));yield return Fight(power.Guards[2]);yield return Walk(power.Point(-7,37));yield return Fight(power.Guards[3]);yield return null;
        Check(!power.AlarmTriggered,"side route avoids the live tripwire and extra patrol");
        Check(power.Step==DhakaPowerStep.Fuse,"depot guards protect the replacement fuse");yield return Walk(power.Point(6,35));yield return Walk(power.Point(6,38));yield return Click("interact");
        Check(power.FuseCollected&&campaign.State.missionTwoCheckpoint==1&&!power.FuseCrate.gameObject.activeSelf,"explicit fuse pickup saves checkpoint 1 and removes crate");
        int savedMagazine=game.Magazine,savedReserve=game.Reserve;yield return KillPlayer();yield return Click("primary");
        Check(game.Active&&power.FuseCollected&&power.BreakerOff&&!power.FuseInstalled&&power.Remaining(0)==0&&power.Remaining(1)==0,"checkpoint 1 retry retains puzzle progress and cleared depot");
        Check(game.Magazine==savedMagazine&&game.Reserve==savedReserve,"checkpoint restores actual ammunition rather than free refills");
        yield return Walk(power.Point(-6,49));yield return Fight(power.Guards[0]);yield return Walk(power.Point(-6,58));yield return Fight(power.Guards[1]);
        yield return Walk(power.Point(0,58));Check(campaign.Context()=="INSTALL FUSE","cleared station enables installation");yield return Click("interact");yield return new WaitForSeconds(.6f);
        yield return Walk(power.Point(-6,58));Check(power.Step==DhakaPowerStep.Generator&&power.FuseCollected&&!power.FuseInstalled,"walking away cancels installation without losing fuse");
        yield return Walk(power.Point(0,58));yield return Click("interact");yield return new WaitForSeconds(3.2f);
        Check(power.FuseInstalled&&power.Step==DhakaPowerStep.StartGenerator,"installation completes while player stays nearby");yield return Click("interact");
        Check(campaign.State.missionTwoCheckpoint==2&&power.Remaining(3)==2&&power.Step==DhakaPowerStep.Defend,"generator start saves checkpoint 2 and spawns two raiders");
        yield return Capture("Mission 2 Generator.png");yield return KillPlayer();yield return Click("primary");
        Check(power.FuseInstalled&&power.BreakerOff&&power.Remaining(3)==2&&game.player.health==100,"checkpoint 2 retry recreates final encounter and installed fuse");
        yield return Click("map");float elapsed=game.Elapsed,progress=power.Progress;Vector3 enemy=power.Guards[0].transform.position;yield return new WaitForSeconds(.4f);
        Check(game.Elapsed==elapsed&&power.Progress==progress&&power.Guards[0].transform.position==enemy,"map pauses timer, generator and enemy AI");yield return Click("mission-3");Check(!campaign.Controls.Root.Q<Button>("map-start").enabledSelf,"Mission 3 remains locked during Mission 2");yield return Click("close-map");
        yield return Fight(power.Guards[0]);yield return Walk(power.Point(-6,58));yield return Fight(power.Guards[1]);yield return null;
        Check(power.DefenseWave==2&&power.Remaining(3)==2,"defeating first defense wave summons north flankers");
        Check(power.Guards[3].health==135,"armored final raider has greater durability");
        yield return Fight(power.Guards[2]);yield return Walk(power.Point(6,58));yield return Walk(power.Point(8,65));campaign.Interact();yield return Fight(power.Guards[3]);
        yield return Walk(power.Point(-6,66));yield return new WaitForSeconds(6.2f);
        Check(power.PowerOn&&power.Step==DhakaPowerStep.Exit&&power.GateOpening==1,"startup and raider defeat restore power and fully open gate");
        Check(power.PowerIndicator.sharedMaterial==EscapeArt.Light&&power.Lamps[0].sharedMaterial==EscapeArt.Light,"power restoration lights the station and streetlamps");
        yield return Capture("Mission 2 Power Restored.png");yield return Walk(power.Point(-6,69));yield return Walk(power.Point(0,69));yield return Walk(power.Point(0,73));yield return Walk(power.Point(0,84.6f));
        Check(game.Stage==EscapeStage.Won&&campaign.State.missionTwoComplete&&campaign.State.unlockedMission==3,"exit completes Mission 2 and unlocks Mission 3");
        var save=DhakaSaveStore.Read();Check(save!=null&&save.activeCampaignMission==2&&save.missionTwoComplete&&save.unlockedMission==3,"Mission 2 completion is persisted in shared save");
        yield return Capture("Mission 2 Complete.png");yield return Click("primary");yield return Click("mission-3");Check(campaign.Controls.Root.Q<Button>("map-start").enabledSelf,"completed Mission 2 enables Mission 3");int carriedMagazine=game.Magazine,carriedReserve=game.Reserve;yield return Click("map-start");Check(campaign.CurrentMission==3&&game.Magazine==carriedMagazine&&game.Reserve==carriedReserve,"Mission 2 transfers earned inventory to Mission 3");campaign.OpenMap();
        yield return Click("mission-1");yield return Click("map-start");Check(campaign.CurrentMission==1&&!game.HasGun&&campaign.State.missionTwoComplete,"Mission 1 replay stays available and keeps Mission 2 completion");
        campaign.StartNumber(2,true);Check(campaign.State.unlockedMission==3&&!power.BreakerOff&&!power.FuseInstalled,"Mission 2 replay resets puzzle and retains unlock");Finish("MISSION");
    }
    private IEnumerator Systems()
    {
        Check(power.Context()=="","remote interaction cannot bypass guard or distance checks");power.Interact();Check(!power.BreakerOff&&!power.FuseCollected,"interact at spawn does not grant puzzle items");
        Check(!game.ClearSight(power.Origin+new Vector3(-3,1.3f,8),power.Origin+new Vector3(-3,1.3f,12),game.player,game.player),"Mission 2 concrete cover blocks sight and bullets");
        Check(RenderSettings.ambientMode==UnityEngine.Rendering.AmbientMode.Flat&&power.Atmosphere.isActiveAndEnabled,"Mission 2 applies its own night lighting and pooled rain");
        game.Teleport(power.Point(0,22));campaign.SetPaused(true);float health=game.player.health;yield return new WaitForSeconds(.3f);Check(game.player.health==health,"paused live water does no damage");campaign.SetPaused(false);yield return new WaitForSeconds(1.2f);Check(game.player.transform.position.z<power.Origin.z+20,"hazard recovery after resume");
        power.Guards[0].Damage(999,Vector3.zero);power.Guards[1].Damage(999,Vector3.zero);yield return null;game.Teleport(power.Point(-7,13));campaign.Interact();game.Teleport(power.Point(0,31.5f));
        float alarmDeadline=Time.time+4.5f;while(!power.AlarmTriggered&&Time.time<alarmDeadline)yield return null;
        Check(power.AlarmTriggered&&power.Remaining(1)==3,"live tripwire summons one additional armed patrol");yield return new WaitForSeconds(.2f);Check(power.Remaining(1)==3,"tripwire alarm cannot repeatedly spawn guards");
        campaign.State.missionTwoCheckpoint=1;campaign.State.powerCheckpointMagazine=0;campaign.State.powerCheckpointReserve=0;campaign.StartMission();
        Check(power.FuseCollected&&game.Magazine==0&&game.Reserve==0,"empty-ammo checkpoint remains empty");
        yield return Walk(power.Point(-6,49));yield return Fight(power.Guards[0],false);yield return Walk(power.Point(-6,58));yield return Fight(power.Guards[1],false);
        Check(power.Remaining(2)==0&&game.Magazine==0,"station guards can be beaten using melee with no ammo");
        game.Teleport(power.Point(0,58));campaign.Interact();yield return new WaitForSeconds(3.2f);campaign.Interact();yield return null;
        Check(power.Remaining(3)==2,"starting generator creates exactly two raiders");campaign.Interact();Check(power.Remaining(3)==2,"repeated interaction cannot duplicate reinforcements");
        campaign.State.powerCheckpointMagazine=12;campaign.State.powerCheckpointReserve=24;campaign.StartMission();
        game.Teleport(power.Point(0,80));float progress=power.Progress;yield return new WaitForSeconds(.5f);Check(power.Progress==progress&&!power.PowerOn,"startup does not progress when player abandons generator");
        Check(power.GateOpening==0,"gate stays locked before startup and raider clearance");
        // Isolate the startup rule with living enemies kept outside attack range.
        foreach(var guard in power.Guards){guard.motor.enabled=false;guard.transform.position=power.Origin+new Vector3(guard.transform.position.x,0,5);guard.spawn=guard.transform.position;guard.motor.enabled=true;}
        game.Teleport(power.Point(0,58));yield return new WaitForSeconds(12.2f);Check(!power.PowerOn&&power.Remaining(3)>0,"timer alone cannot finish both defense waves");
        game.Teleport(power.Point(0,50)+Vector3.down*20);yield return null;yield return null;Check(game.player.transform.position.y>0,"Mission 2 recovers out-of-bounds falls");
        campaign.ShowHome();campaign.OpenMap();yield return Click("mission-1");yield return Click("map-start");Check(campaign.CurrentMission==1&&campaign.State.missionTwoCheckpoint==2,"switching missions retains the power checkpoint");
        campaign.OpenMap();yield return Click("mission-2");yield return Click("map-start");Check(power.FuseInstalled&&campaign.CurrentMission==2&&power.Remaining(3)==2,"returning through map restores checkpoint 2 without duplicate actors");
    }
    private void Update(){if(game!=null&&game.Active){frames++;seconds+=Time.unscaledDeltaTime;maxFrame=Mathf.Max(maxFrame,Time.unscaledDeltaTime);}}
    private IEnumerator KillPlayer(){float deadline=Time.time+3;while(game.Stage!=EscapeStage.Lost&&Time.time<deadline){game.DamagePlayer(999);yield return new WaitForSeconds(.25f);}Check(game.Stage==EscapeStage.Lost,"lethal damage exposes checkpoint retry");}
    private IEnumerator Walk(Vector3 target,float timeout=18)
    {
        float deadline=Time.time+timeout;
        while(game.Active&&Time.time<deadline){var d=target-game.player.transform.position;d.y=0;if(d.magnitude<.55f)break;game.TestCommand=new EscapeCommand{move=new Vector2(d.x,d.z).normalized,aim=target};yield return null;}
        game.TestCommand=default;var remaining=target-game.player.transform.position;remaining.y=0;Check(remaining.magnitude<.8f,"walk reaches "+(target-power.Origin).ToString("F1")+"; position="+(game.player.transform.position-power.Origin));
    }
    private IEnumerator Fight(EscapeActor enemy,bool ranged=true)
    {
        float deadline=Time.time+25;
        while(game.Active&&enemy.Alive&&Time.time<deadline)
        {
            var d=enemy.transform.position-game.player.transform.position;d.y=0;
            game.TestCommand=new EscapeCommand{move=d.magnitude>(ranged?11:2)?new Vector2(d.x,d.z).normalized:Vector2.zero,aim=enemy.AimPoint,fire=ranged,melee=!ranged};yield return null;
        }
        game.TestCommand=default;Check(!enemy.Alive&&game.Active,"defeat "+enemy.name+" with "+(ranged?"gun":"melee")+"; HP="+game.player.health);
    }
    private IEnumerator Click(string name)
    {
        yield return new WaitForSeconds(.2f);var b=campaign.Controls.Root.Q<Button>(name);Check(b!=null&&b.resolvedStyle.display!=DisplayStyle.None&&b.enabledSelf,"usable UI button "+name);
        float scale=Screen.width/campaign.Controls.Root.worldBound.width;Vector2 p=b.worldBound.center;var position=new Vector2(p.x*scale,Screen.height-p.y*scale);
        InputSystem.QueueStateEvent(mouse,new MouseState{position=position});yield return null;InputSystem.QueueStateEvent(mouse,new MouseState{position=position}.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left));yield return null;yield return null;InputSystem.QueueStateEvent(mouse,new MouseState{position=position});yield return new WaitForSeconds(.15f);
        if(game.Active){var command=campaign.Controls.ConsumeInput();if(command.interact){game.TestCommand=command;yield return null;game.TestCommand=default;}}
    }
    private IEnumerator Capture(string name){string path=Environment.GetEnvironmentVariable("DHAKA_TEST_OUTPUT");if(string.IsNullOrEmpty(path))yield break;yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(path,name));yield return new WaitForSeconds(.25f);}
    private void Check(bool passed,string message){if(!passed){Debug.LogError("DHAKA_POWER_FAILED "+message);Application.Quit(2);throw new Exception(message);}checks++;Debug.Log("POWER_CHECK "+message);}
    private void Finish(string label){Debug.Log("DHAKA_POWER_"+label+"_PASSED count="+checks+" averageFPS="+(frames/Mathf.Max(.001f,seconds)).ToString("F1")+" longestFrameMs="+(maxFrame*1000).ToString("F1"));Application.Quit(0);}
}
#endif
