using UnityEngine;

public sealed partial class InlandJourney
{
    private float fallTime,lean;
    private Vector3 fallStart,fallVector;
    private string fallReason;
    private bool Falling=>fallTime>0;
    private float Edge=>Number==3&&!Driving?10.94f:Number==6?3.16f:Number==5?5.16f:InRapids&&P.z>12&&P.z<38?2.45f:100;
    private Transform sideWarning;
    private float sideDelay;
    private bool sideActive;
    private void PassingTrain(float dt){
        if(otherTrain==null||sideWarning==null||Leg==3||!started)return;
        if(!sideActive){
            if(otherTrain.localPosition.z-P.z>39||otherTrain.localPosition.z-P.z<32)return;
            sideDelay=.95f;sideActive=true;
            sideWarning.localPosition=new Vector3(P.x,.22f,P.z);
            sideWarning.gameObject.SetActive(true);
            G.fx.Sound(EscapeSound.Alarm,Hero.AimPoint,.24f);
        }
        sideDelay-=dt;
        if(sideDelay>0)return;
        sideActive=false;sideWarning.gameObject.SetActive(false);
        G.fx.EnemyShot(otherTrain.position+Vector3.up*2,sideWarning.position);
        if(Near(sideWarning.position,1.37f))Impact(12,"Move off the train marker",false);
    }
    private bool OnRoof=>Number==6;
    private bool CanCross {
        get {
            if(Number==4)return !FindingTrail;
            if(OnRoof)return Leg==0?!TaskPending:Leg==1?trainStep>=3:Leg!=2||trainStep>=1;
            return true;
        }
    }
    private void ExtraCrossing(){
        if(Number==4&&Leg<2){
            float z=Leg==0?56:57;
            Mark(Hazard.Gap,Block("Sinkhole",0,.052f,z,21,.08f,3.2f,0x342635),10,1.6f);
            for(int i=-5;i<=5;i++){
                Block("Broken earth",i*2,.13f,z+1.6f,1.86f,.34f,.47f,0x816047);
                Block("Takeoff",i*2,.1f,z-2.15f,1.42f,.05f,.95f,0xffbc38);
            }
        }
        sideWarning=null;sideActive=false;
        if(OnRoof){
            sideWarning=Block("Passing train warning",0,.22f,0,2.7f,.05f,2.7f,0xff8657);
            sideWarning.gameObject.SetActive(false);
            float z=Leg==1?50.5f:Leg==3?24.5f:37.5f;
            Mark(Hazard.Gap,Block("Open coupling",0,.092f,z,6.73f,.035f,1.32f,0x243649),3.3f,.66f);
            for(int j=-3;j<=3;j++)
                Block("Jump line",j*.88f,.125f,z-1.2f,.58f,.05f,.9f,0xfabd35);
            Block("Far car",0,.115f,z+.94f,6.45f,.05f,.32f,0x72edbf);
        }
    }
    private string EdgeCue(){
        if(Falling)return fallReason;
        if(OnRoof&&SignalWarning)return "DUCK  /  Overhead signal";
        if(Mathf.Abs(P.x)>Edge-.78f)return P.x>0?"Edge  /  Move left":"Edge  /  Move right";
        if(Number==4||OnRoof||Number==9&&Leg==1){
            var gap=Ahead(Hazard.Gap,7);
            if(gap!=null&&P.z<gap.z&&CanCross){
                if(ShelfGuard(gap)!=null)return "Stop  /  Clear this side";
                return AtJump()?"Tap JUMP now":"Gap ahead  /  Prepare to jump";
            }
        }
        if(sideActive)return "Passing train  /  Move off mark";
        return null;
    }
    private void StartFall(string reason,Vector3 direction){
        fallReason=reason;fallStart=Hero.transform.position;fallTime=.58f;
        fallVector=direction;Hero.velocity=Vector3.zero;c.Controls.ClearInput();
        G.fx.Sound(EscapeSound.Whoosh,fallStart,.65f);
    }
    private void Fall(float dt){
        fallTime=Mathf.Max(0,fallTime-dt);
        float t=1-fallTime/.58f;
        G.Teleport(fallStart+fallVector*t-Vector3.up*(4*t*t));
        Hero.transform.rotation=Quaternion.Euler(48*t,0,fallVector.x*65*t);
        if(!Falling){
            Hero.health=0;
            Fail(fallReason);
        }
    }
    private void Balance(ref EscapeCommand cmd,float dt){
        if(!started||cmd.move.sqrMagnitude<.01f){lean=0;return;}
        float curve=Mathf.Sin(time*1.74f+Leg);
        lean=Mathf.MoveTowards(lean,Mathf.Abs(curve)>.65f?curve*.24f:0,dt*.58f);
        cmd.move.x=Mathf.Clamp(cmd.move.x+lean,-1,1);
    }
}
