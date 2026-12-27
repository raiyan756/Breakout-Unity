#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class MobileControlCheck {
    IEnumerator TapAtlas(string name){
        var element=c.Controls.Root.Q<Button>(name);
        Check(element!=null&&element.worldBound.width>=44&&element.worldBound.height>=44,"map touch area "+name);
        var p=ScreenPoint(element.worldBound.center);
        Touch(1,p,UnityEngine.InputSystem.TouchPhase.Began);yield return Frames();
        Touch(1,p,UnityEngine.InputSystem.TouchPhase.Ended);yield return Frames();
    }
    IEnumerator CheckEclipse(int number){
        var s=c.State;
        // Reproduce a pre-expansion save even on repeated development player runs.
        s.eclipse=null;
        s.missionOneComplete=s.missionTwoComplete=true;
        for(int i=3;i<=9;i++)s.Record(i).complete=true;
        s.missionThreeComplete=false;
        Check(!c.CanStart(11)&&!c.CanStart(20),"chapter gate");
        s.missionThreeComplete=true;s.UpgradeChapter();
        Check(c.CanStart(11)&&!c.CanStart(12),"old completion opens only 11");
        var snap=JsonUtility.ToJson(s.Record(1))+JsonUtility.ToJson(s.Record(10));
        if(number==-1){
            var dir=Environment.GetEnvironmentVariable("PHASE_DIR")??Application.temporaryCachePath;
            for(int n=11;n<=20;n++){
                Check(c.StartNumber(n,true),"load "+n);
                for(int leg=0;leg<c.eclipse.Sections;leg++){
                    c.Run.checkpoint=leg;c.RestoreCheckpoint();
                    yield return Frames();
                    Check(c.eclipse.Zone!=null&&g.Active&&g.player.model.gameObject.activeSelf!=c.eclipse.Riding,"restore "+n+"."+leg);
                    g.TestCommand=new EscapeCommand{move=Vector2.up,sprint=true};
                    for(int i=0;i<24;i++)yield return null;
                    g.TestCommand=default;
                    if(leg==0||c.eclipse.Riding||n==20)ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir,n+"-"+leg+".png"));
                    yield return Frames();
                }
                c.Run.complete=true;
            }
            c.StartNumber(19,true);c.Run.checkpoint=2;c.RestoreCheckpoint();c.Save();
            g.DamagePlayer(200);
            if(g.Stage!=EscapeStage.Lost)g.Fail("Retry","Checkpoint QA");
            c.StartMission();yield return Frames();
            Check(c.CheckpointNumber==2&&c.eclipse.Travel==EclipseCampaign.Mode.Cable&&g.player.health==100,"vehicle retry restored");
            c.StartNumber(20,true);c.Run.checkpoint=5;c.RestoreCheckpoint();c.Run.complete=true;
            g.CompleteCampaign();c.Save();yield return new WaitForSeconds(.6f);
            Check(c.Controls.Root.Q<Button>("primary").text=="MAIN MENU"&&!c.CanStart(21),"final chapter button");
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir,"ending.png"));yield return Frames();
            var finalSave=DhakaSaveStore.Read();
            Check(finalSave.activeCampaignMission==20&&finalSave.Record(20).checkpoint==5&&finalSave.Record(20).complete,"final checkpoint roundtrip");
            Check(c.StartNumber(1,true)&&g.player.model.gameObject.activeSelf&&!c.eclipse.Riding,"return to chapter one");
            Debug.Log("EC RESTORE PASSED checks="+checks);Application.Quit(0);yield break;
        }
        if(number==0){
            c.OpenMap();c.SelectedMission=11;yield return new WaitForSeconds(.42f);
            var root=c.Controls.Root;
            Check(root.Q("mission-11")!=null&&root.Q("mission-20")!=null,"chapter two pins");
            var dir=Environment.GetEnvironmentVariable("PHASE_DIR")??Application.temporaryCachePath;
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir,"atlas.png"));
            yield return Frames();
            Check(Resources.Load<Texture2D>("Breakout/Eclipse")!=null,"chapter art");
            var firstCrop=root.Q("mission-card").Q<Image>().uv;
            yield return TapAtlas("mission-20");
            Check(root.Q("mission-card").Q<Image>().uv!=firstCrop,"mission selection changes preview");
            Check(c.SelectedMission==20&&!root.Q<Button>("map-start").enabledSelf,"locked final pin");
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir,"locked.png"));yield return Frames();
            yield return TapAtlas("mission-19");yield return Frames();
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir,"volcano.png"));yield return Frames();
            yield return TapAtlas("chapter-1");Check(root.Q("mission-1")!=null,"return to chapter one");
            yield return TapAtlas("mission-2");
            Check(c.SelectedMission==2,"select a chapter one pin");
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir,"first.png"));yield return Frames();
            // A previous test save can point at a mission with missing prerequisites.
            int previousMission=s.activeCampaignMission;
            s.activeCampaignMission=20;
            yield return TapAtlas("chapter-2");
            Check(c.SelectedMission==11,"skip stale locked mission and select first available mission");
            s.activeCampaignMission=previousMission;
            float initial=root.Q("mission-11").worldBound.x;
            yield return TapAtlas("atlas-in");Check(root.Q("mission-11").worldBound.x<initial-5,"zoom in");
            yield return TapAtlas("atlas-out");yield return TapAtlas("atlas-fit");
            Check(Mathf.Abs(root.Q("mission-11").worldBound.x-initial)<2,"restore map scale");
            Screen.SetResolution(1600,720,false);yield return new WaitForSeconds(.5f);
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir,"wide.png"));yield return Frames();
            yield return TapAtlas("map-start");
            Check(c.CurrentMission==11&&!c.MapOpen,"map starts airport");
            c.OpenMap();yield return Frames();yield return TapAtlas("close-map");
            Check(!c.MapOpen,"close map");
            Debug.Log("EC MAP PASSED");Application.Quit(0);yield break;
        }
        if(number==-2){
            Time.captureDeltaTime=1/30f;Application.targetFrameRate=-1;QualitySettings.vSyncCount=0;
            for(int n=11;n<=20;n++){
                Check(c.CanStart(n)&&!c.CanStart(n+1),"next gate "+n);
                yield return PlayEclipse(n,snap);
            }
            var disk=DhakaSaveStore.Read();
            for(int n=11;n<=20;n++)Check(disk.Record(n).complete&&disk.Record(n).bestStars>0,"saved win "+n);
            Debug.Log("EC CAMPAIGN PASSED checks="+checks);Application.Quit(0);yield break;
        }
        for(int i=11;i<number;i++)s.Record(i).complete=true;
        yield return PlayEclipse(number,snap);Application.Quit(0);
    }
    IEnumerator PlayEclipse(int number,string snap){
        var s=c.State;
        Check(c.StartNumber(number,true),"start sequentially");
        Time.captureDeltaTime=1/30f;Application.targetFrameRate=-1;QualitySettings.vSyncCount=0;
        var e=c.eclipse;int last=-1,loss=0;
        int ticks=0;float nextLog=0;bool visual=Array.IndexOf(Environment.GetCommandLineArgs(),"-shots")>=0;
        while(ticks++<16200&&g.Stage!=EscapeStage.Won){
            if(g.Stage==EscapeStage.Lost){
                Debug.Log("EC LOST "+e.Section+" "+e.Failure);
                if(++loss>3)break;
                c.StartMission();last=-1;yield return null;continue;
            }
            if(last!=e.Section){
                last=e.Section;
                var saved=DhakaSaveStore.Read();
                Check(saved!=null&&saved.activeCampaignMission==number&&saved.Record(number).checkpoint==last,"checkpoint persisted "+last);
                Debug.Log("EC SECTION "+last+" "+e.Zone);
            }
            if(ticks>=nextLog){
                nextLog=ticks+240;
                Debug.Log("EC TRACE "+(g.player.transform.position-EclipseCampaign.Origin)+" hp="+g.player.health+" obj="+e.Objective+" action="+e.Action+" shots="+g.Shots+"/"+g.ShotsHit+" ammo="+g.Magazine+" foe="+e.TestEnemy);
            }
            if(visual&&ticks%180==40)ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Environment.GetEnvironmentVariable("PHASE_DIR")??Application.temporaryCachePath,number+"-"+last+"-"+ticks+".png"));
            if(c.CanRefillAmmo)c.RefillAmmo();
            g.TestCommand=e.DriveTest();
            yield return null;
        }
        Check(g.Stage==EscapeStage.Won,"finished "+number);
        Check(c.Completed&&c.Run.bestStars>0&&(number==20?!c.CanStart(21):c.CanStart(number+1)),"stars and next unlock");
        Check(snap==JsonUtility.ToJson(s.Record(1))+JsonUtility.ToJson(s.Record(10)),"chapter one records preserved");
        Debug.Log("EC PASSED "+number+" ticks="+ticks+" losses="+loss+" checks="+checks);
    }
}

public sealed partial class EclipseCampaign {
    // Drive the ordinary movement, action and firing input path, including cooldowns.
    internal string TestEnemy=>Nearest()==null?"none":(Nearest().transform.position-Origin).ToString()+" block="+string.Join(",",Array.ConvertAll(Physics.RaycastAll(Hero.AimPoint,(Nearest().AimPoint-Hero.AimPoint).normalized,Vector3.Distance(Hero.AimPoint,Nearest().AimPoint)),hit=>hit.collider.name));
    internal EscapeCommand DriveTest(){
        var target=Target-Origin;
        float dx=target.x-P.x,dz=target.z-P.z;
        var enemy=Nearest();
        bool fight=enemy!=null&&(enemy.transform.position-Hero.transform.position).magnitude<13&&!Shield;
        var input=new EscapeCommand{fire=enemy!=null&&!Shield,sprint=!Riding,aim=Aim(),interact=Action.Length>0};
        if(puzzle&&Current!=null&&!Near(Current.at))input.interact=false;
        if(Riding){
            float desired=Current==null?4.8f*Mathf.Sin(clock*1.48f):target.x;
            if(Chief!=null&&Chief.Alive&&warning>0)desired=attackX>=0?-4.35f:4.35f;
            if(Travel==Mode.Bike&&P.z>85&&P.z<104)desired=0;
            if(P.z>Length-5&&enemy==null)desired=0;
            float height=Current!=null&&Current.altitude>=0?Current.altitude:3;
            input.move=new Vector2(Mathf.Clamp(desired-P.x,-1,1),Vertical?Mathf.Clamp(height-Height,-1,1):.86f);
        }else{
            if(fight&&G.ClearSight(Hero.AimPoint,enemy.AimPoint,Hero,enemy)){
                dx=4.7f*Mathf.Sin(clock*1.37f)-P.x;dz=0;
                if(N==16&&enemy!=Chief&&Vector3.Distance(enemy.transform.position,Hero.transform.position)<5){
                    dz=P.z>6&&enemy.transform.position.z>P.z?-3:3;
                    input.dodge=Vector3.Distance(enemy.transform.position,Hero.transform.position)<2.25f;
                }
            }
            // The medic and stair objectives sit on opposite sides of alternating spills.
            // Steer through the clear side of each zone even while strafing.
            if(N==16&&Section==1){
                foreach(var hazard in zones){
                    if(hazard.kind!="toxic spill"||Mathf.Abs(P.z-hazard.z)>6)continue;
                    var side=Mathf.Sign(hazard.x);
                    if(side*(P.x+dx)>.6f)dx=.6f*side-P.x;
                    if(side*P.x>.75f){dz=0;input.dodge=false;}
                }
            }
            if(N==19&&Section==0&&P.z>28&&(P.z-28)%29<8){dx=0;dz=1;}
            if(warning>0&&Mathf.Abs(P.x-attackX)<3.2f)dx=attackX>=0?-4:4;
            input.move=Vector2.ClampMagnitude(new Vector2(dx,dz),1);
        }
        return input;
    }
}
#endif
