#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using System.IO;
using UnityEngine;

public sealed class ActionMissionCheck : MonoBehaviour
{
    private EscapeMission game;private int checks; private DhakaAdventure city; private DhakaActionBridge bridge; private GameObject traveller; private int moneyBefore; private float cityClock;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Launch()
    {
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-integrated-mission-check")>=0)new GameObject("Action mission verification").AddComponent<ActionMissionCheck>();
    }
    private IEnumerator Start()
    {
        yield return new WaitForSeconds(1);
                city=FindAnyObjectByType<DhakaAdventure>();bridge=city.action;game=bridge.mission;game.Automated=true;
        traveller=city.player.gameObject;
        Check(city.Find("tea")!=null&&city.Find("bus_terminal")!=null&&city.Find("office")!=null,"original city and services remain in Adventure scene");
        Check(game.player.gameObject==traveller,"combat uses the original traveller object");
        Check(!game.HasGun&&game.Magazine==0,"start unarmed");
        Check(game.enemies.Count==4,"initial patrol and two gate guards");
        yield return Capture("Escape Welcome.png");
        city.NewRun();
        city.OpenPlace(city.Find("stamp"));city.Choose(0);
        city.OpenPlace(city.Find("job"));city.Choose(0);
        bridge.Accept();
        yield return WalkCity(new Vector3(-8,1,-39));
        yield return WalkCity(new Vector3(-8,1,-12));
        yield return WalkCity(new Vector3(8,1,-12));
        yield return WalkCity(new Vector3(8,1,52));
        yield return WalkCity(new Vector3(0,1,52));
        yield return WalkCity(new Vector3(0,1,105));
        Check(bridge.InAction,"continuous road enters action district without scene change");
        moneyBefore=city.State.cash;cityClock=city.State.minutes;
        game.Begin();
        float deadline=Time.time+25;
        var guard=game.enemies[0];
        while(guard.Alive&&Time.time<deadline)
        {
            Vector3 delta=guard.transform.position-game.player.transform.position;
            game.TestCommand=new EscapeCommand{move=delta.magnitude>2?new Vector2(delta.x,delta.z).normalized:Vector2.zero,aim=guard.transform.position,melee=true};
            yield return null;
        }
        Check(!guard.Alive,"hand-to-hand takedown");
        Check(!game.HasGun,"enemy defeat does not auto-grant weapon");
        Check(game.NearestLoot()!=null,"physical dropped weapon reachable");
        game.TestCommand=new EscapeCommand{interact=true,aim=guard.transform.position};yield return null;yield return null;
        Check(game.HasGun&&game.Magazine==12,"explicit pickup grants gun with finite magazine");
        game.TestCommand=new EscapeCommand{fire=true,aim=game.player.transform.position+Vector3.forward*25};yield return new WaitForSeconds(.5f);
        Check(game.Magazine<12,"firing consumes bullets");
        game.TestCommand=new EscapeCommand{reload=true};yield return new WaitForSeconds(1.7f);
        Check(game.Magazine==12&&game.Reserve<24,"reload transfers reserve ammunition");
        Check(!game.ClearSight(bridge.DistrictOffset+new Vector3(-5,1,15),bridge.DistrictOffset+new Vector3(-5,1,21),game.player,game.player),"solid cover blocks fire sightline");
        game.Paused=true;float before=game.Elapsed;yield return new WaitForSeconds(.3f);Check(game.Elapsed==before,"pause freezes mission simulation");game.Paused=false;
        yield return Capture("Escape Ground.png");
        deadline=Time.time+90;
        while(game.Stage<EscapeStage.Takeoff && game.Stage!=EscapeStage.Lost && Time.time<deadline)
        {
            EscapeActor target=null;float closest=100;
            foreach(var enemy in game.enemies)if(enemy.Alive){float d=Vector3.Distance(enemy.transform.position,game.player.transform.position);if(d<closest){closest=d;target=enemy;}}
            Vector3 goal=game.Stage==EscapeStage.Board?game.PlanePoint:game.GatePoint;
            var delta=goal-game.player.transform.position;
            bool fight=target!=null&&closest<19&&game.ClearSight(game.player.AimPoint,target.AimPoint,game.player,target);
            game.TestCommand=new EscapeCommand{move=delta.magnitude>2.2f && (!fight||closest>14)?new Vector2(delta.x,delta.z).normalized:Vector2.zero,aim=fight?target.transform.position+Vector3.up*1.35f:goal,fire=fight,melee=closest<2.2f,interact=!fight,reload=game.Magazine==0,dodge=game.player.health<45&&Time.frameCount%90==0};
            yield return null;
        }
        Check(game.Stage==EscapeStage.Takeoff,"combat, terminal and boarding via normal commands");
        Check(EscapeMission.Checkpoint==2,"air checkpoint established");
        game.TestCommand=new EscapeCommand();yield return new WaitForSeconds(5.5f);
        Check(game.Stage==EscapeStage.Dogfight,"animated takeoff starts dogfight");
        Check(game.air.enemies.Count==2,"enemy fighters scramble after boarding");
        yield return Capture("Escape Dogfight.png");
        deadline=Time.time+150;
        bool aceSeen=false,usedMissile=false,usedFlare=false;
        while(game.Stage<EscapeStage.Won&&Time.time<deadline)
        {
            if(game.Stage==EscapeStage.Ace)aceSeen=true;
            if(game.air.Missiles<4)usedMissile=true;
            if(game.air.FlareCooldown>0)usedFlare=true;
            Vector2 steering=new Vector2(Mathf.Clamp(-game.air.plane.position.x*.08f,-1,1),Mathf.Clamp((60-game.air.plane.position.y)*.08f,-1,1));
            game.TestCommand=new EscapeCommand{move=steering,fire=true,missile=game.air.Lock>=1,flare=game.air.MissileWarning,dodge=game.air.MissileWarning&&game.air.FlareCooldown>1};
            yield return null;
        }
        Check(aceSeen,"boss wave follows wingmen");Check(usedMissile,"lock-on missile fired");Check(usedFlare,"flare counters incoming missile");
        Check(game.Stage==EscapeStage.Won,"complete ground-to-air escape without teleporting");
        Check(game.air.Destroyed==3,"all enemy aircraft destroyed");
        yield return Capture("Escape Victory.png");
        Check(city.State.cash==moneyBefore&&city.State.stamped&&city.State.parcel,"city cash and both errands survive combat");
        Check(city.State.minutes==cityClock,"office clock pauses during action mission");
        bridge.ReturnToCity();yield return null;yield return null;
        Check(!bridge.InAction&&city.player.gameObject.activeSelf&&city.player.enabled,"return restores city control");
        Check(city.player.gameObject==traveller,"same traveller survives flight and return");
        Check(city.State.actionHasGun&&city.State.cash==moneyBefore+350,"earned inventory and reward join shared progression");
        city.Save(false);var saved=DhakaSaveStore.Read();
        Check(saved!=null&&saved.actionCompleted&&saved.actionHasGun&&saved.stamped&&saved.parcel,"one save contains old errands and new action progress");
        city.OpenPlace(city.Find("drop"));city.Choose(0);
        Check(city.State.jobs==1&&!city.State.parcel,"old parcel job remains playable after action mission");
        yield return Capture("Integrated City Return.png");
        // The next scene isn't auto-tested recursively; static checkpoint remains available to the player.
        Debug.Log("DHAKA_INTEGRATED_MISSION_PASSED count="+checks);Application.Quit(0);
    }
    private IEnumerator WalkCity(Vector3 destination)
    {
        float deadline=Time.time+70;
        while(!bridge.InAction && Vector2.Distance(new Vector2(city.player.transform.position.x,city.player.transform.position.z),new Vector2(destination.x,destination.z))>.5f)
        {
            if(Time.time>deadline){Check(false,"city road remains traversable");yield break;}
            if(city.HasDialog){city.player.TouchMove=Vector2.zero;city.Choose(city.DialogTitle=="Bhai, shortcut ache!"?2:0);yield return null;continue;}
            Vector3 direction=destination-city.player.transform.position;direction.y=0;direction.Normalize();
            Vector3 forward=Vector3.ProjectOnPlane(city.player.view.forward,Vector3.up).normalized;
            Vector3 right=Vector3.ProjectOnPlane(city.player.view.right,Vector3.up).normalized;
            city.player.TouchMove=new Vector2(Vector3.Dot(direction,right),Vector3.Dot(direction,forward));
            yield return null;
        }
        city.player.TouchMove=Vector2.zero;yield return null;
    }
    private void Check(bool okay,string label)
    {
        if(!okay){Debug.LogError("DHAKA_ACTION_CHECK_FAILED: "+label+" stage="+(game==null?"null":game.Stage.ToString()));Application.Quit(2);throw new Exception(label);}
        checks++;Debug.Log("ACTION_CHECK "+label);
    }
    private IEnumerator Capture(string name)
    {
        yield return null;yield return null;yield return new WaitForEndOfFrame();string folder=Environment.GetEnvironmentVariable("DHAKA_TEST_OUTPUT");if(string.IsNullOrEmpty(folder))folder=Application.persistentDataPath;
        Directory.CreateDirectory(folder);ScreenCapture.CaptureScreenshot(Path.Combine(folder,name));yield return new WaitForSeconds(.2f);
    }
}
#endif
