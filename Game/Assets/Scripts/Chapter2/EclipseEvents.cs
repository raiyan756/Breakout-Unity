using UnityEngine;
using System.Collections.Generic;

public sealed partial class EclipseCampaign {
    sealed class ZoneEvent{
        public string kind,verb;
        public float x,z,w,depth,timer;
        public Transform mesh;
        public bool spent;
    }
    readonly List<ZoneEvent> zones=new();
    readonly List<Transform> moving=new();
    bool alert;
    int alarmWaiting;
    float fuel,drift;
    System.Action<float> animate;
    System.Func<string,bool> validate;
    System.Action<string> used;
    System.Func<string> extraStatus;
    System.Func<string> extraCue;
    System.Func<Vector2,Vector2> adjust;
    void ResetEvents(){
        alarmWaiting=0;animate=null;validate=null;used=null;extraStatus=null;extraCue=null;adjust=null;
    }
    public string Status {
        get{
            string extra=extraStatus?.Invoke()??"";
            if(finishTime>0)extra+="   "+Mathf.CeilToInt(finishTime-elapsed)+"s";
            return extra;
        }
    }
    void BeforeMove(ref EscapeCommand cmd,float dt){
        if(adjust!=null)cmd.move=adjust(cmd.move);
    }
    void Gap(float z,string verb="JUMP",float to=0,float depth=1.68f){
        var gap=Box("Chasm",0,.044f,z,width*2,.06f,depth*2,N==19?0xff5b15:0x263c51);
        for(int i=-4;i<=4;i++)Box("Launch stripe",i*width*.21f,.09f,z-depth-.84f,width*.153f,.06f,1.15f,Gold);
        Box("Landing",to,.086f,z+depth+.9f,4,.1f,.67f,Mint);
        zones.Add(new ZoneEvent{x=to,z=z,kind="gap",verb=verb,depth=depth,mesh=gap});
    }
    // These crossings are one way. A required stop on the near bank takes precedence.
    bool MissingStop(ZoneEvent gap)=>!Riding&&Current!=null&&Current.at.z-Origin.z<gap.z-gap.depth;
    ZoneEvent JumpAhead(){
        foreach(var h in zones)if(h.kind=="gap"&&!MissingStop(h)&&P.z<h.z&&P.z>h.z-h.depth-(Riding?7.4f:5.4f))return h;
        return null;
    }
    ZoneEvent Hazard(string kind,float x,float z,float w=2,float depth=1.6f,int color=Red){
        var mesh=Box(kind,x,.09f,z,w*2,.13f,depth*2,color);
        var h=new ZoneEvent{kind=kind,x=x,z=z,w=w,depth=depth,mesh=mesh};
        zones.Add(h);return h;
    }
    void Alarm(){
        if(alert)return;
        alert=true;c.Run.challengeFailed=true;
        alarmWaiting=2;
        G.fx.Sound(EscapeSound.Alarm,Hero.AimPoint,.55f);c.Tell("ALARM   /   Patrol inbound",2.2f);
    }
    void Fall(string message){
        if(N==12||N==14||N==19)c.Run.challengeFailed=true;
        failReason=message;fall=.52f;c.Controls.ClearInput();
        G.fx.Sound(EscapeSound.Whoosh,Hero.AimPoint,.55f);
    }
    void Events(float dt){
        animate?.Invoke(dt);
        if(!G.Active)return;
        if(extraCue!=null)urgent=extraCue()??urgent;
        foreach(var h in zones){
            if(h.spent)continue;
            float dz=Mathf.Abs(P.z-h.z);
            if(h.kind=="gap"){
                if(MissingStop(h)&&P.z<h.z+h.depth&&P.z>h.z-h.depth-10){
                    urgent="Return to the marker  /  "+Current.title;
                    if(P.z>h.z-h.depth-.84f){
                        var at=Hero.transform.position;
                        at.z=Origin.z+h.z-h.depth-.84f;
                        G.Teleport(at);
                        Hero.velocity=Vector3.zero;
                    }
                    continue;
                }
                if(dz<h.depth){Fall("Missed the crossing.");return;}
                if(P.z<h.z&&dz<h.depth+(Travel==Mode.Bike?17:9)){
                    urgent=!ReadyToJump?"Speed up  /  Reach 25 km/h":JumpAhead()!=null?"Tap "+h.verb+" now":"Gap ahead";
                }
                continue;
            }
            bool inside=dz<h.depth&&Mathf.Abs(P.x-h.x)<h.w;
            if(!inside)continue;
            switch(h.kind){
                case "pit":Fall("The floor gave way.");return;
                case "scan":Alarm();break;
                case "repair":
                    Hero.health=Mathf.Min(100,Hero.health+32);fuel=100;
                    h.spent=true;h.mesh.gameObject.SetActive(false);
                    G.fx.Sound(EscapeSound.Pickup,Hero.AimPoint,.42f);break;
                case "ice":case "wind":break;
                default:Impact(17,"Avoid "+h.kind);break;
            }
        }
    }
}
