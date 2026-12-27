#if UNITY_EDITOR || DEBUG
using UnityEngine;
using System.Collections;

public sealed partial class MobileControlCheck {
    IEnumerator Gallery(){
        var state=c.State;
        string dir=System.Environment.GetEnvironmentVariable("PHASE_DIR")??Application.temporaryCachePath;
        Time.captureDeltaTime=1/30f;
        Application.targetFrameRate=-1;
        var root=c.Controls.Root;
        IEnumerator Photo(string title){
            yield return null;yield return null;
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir,title+".png"));yield return null;yield return null;
        }
        int[] sections={0,0,0,1,2,0,0,1,2,0,0,2,0,1,1,0,2,1,1,0,5};
        for(int i=1;i<=20;i++){
            if(i==2)state.missionOneComplete=true;
            else if(i==3)state.missionTwoComplete=true;
            else if(i==11)state.missionThreeComplete=true;
            else if(i>3)state.Record(i-1).complete=true;
            Check(c.StartNumber(i,true),"preview mission "+i);
            int leg=sections[i];
            if(leg!=0){c.Run.checkpoint=leg;c.RestoreCheckpoint();}
            int frames=i==4?60:i==18?31:i==3?44:i==1?14:19;
            for(int k=0;k<frames;k++){
                g.TestCommand=new EscapeCommand{move=Vector2.up,sprint=true,aim=g.player.AimPoint+Vector3.forward*9};
                yield return null;
            }
            g.TestCommand=default;
            Check(g.Active&&g.view.enabled,"visible gameplay "+i);
            root.style.opacity=0;yield return Photo(i.ToString("00"));
            root.style.opacity=1;yield return Photo(i.ToString("00")+"-hud");
            if(i==1){
                foreach(var pos in new[]{new Vector3(-10,1.05f,24.6f),new Vector3(-4,1.05f,53.55f)}){
                    g.Teleport(c.Origin+pos);for(int k=0;k<17;k++)yield return null;
                    yield return Photo(pos.z<30?"alley":"market");
                }
            }
            if(i==18){
                c.Run.checkpoint=2;c.RestoreCheckpoint();g.TestCommand=new EscapeCommand{move=Vector2.up};
                for(int k=0;k<96;k++)yield return null;
                yield return Photo("arch");g.TestCommand=default;
            }
        }
        Debug.Log("ISLANDS GALLERY PASSED "+checks);Application.Quit();
    }
}
#endif
