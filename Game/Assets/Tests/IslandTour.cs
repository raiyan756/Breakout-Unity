#if UNITY_EDITOR || DEBUG
// Desktop-only campaign audit. No calls to teleport, damage, completion or checkpoint setters.
using UnityEngine;
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine.UIElements;

public sealed partial class MobileControlCheck{
    int n,tick,step,retries,prevCP,segmentStart;
    float dt,clock,steptime,hold,stall,off,occluded,clipped,peakCam,peakOcclusion,camJump,nextFrame;
    Collider[] solids=new Collider[48];
    int convoyConflicts;
    int overlaps,groundFrames,enemyOverlaps;float actorMax;
    float lastOverlap,maxOverlap;
    int stalls,frames,losses,refills,flips;
    string folder,lastState;
    bool screens;
    Vector3 prev,oldCam,origin;
    Quaternion lastRot;
    Vector3 P=>g.player.transform.position-origin;
    static Vector2 XY(Vector3 p)=>new Vector2(p.x,p.z);
    Vector2 Go(float x,float z)=>Vector2.ClampMagnitude((new Vector2(x,z)-XY(P))*2.5f,1);
    float Dist(float x,float z)=>Vector2.Distance(new Vector2(x,z),XY(P));
    Vector2 Path(float x,float z,float radius=.53f){
        if(Dist(x,z)<radius)Advance();
        return Go(x,z);
    }
    void Advance(){step++;steptime=0;hold=0;}
    string Mode=>n==1?c.breakout.Step.ToString():n==2?c.lifeline.Step.ToString():n==10?(g.Flying?c.airfield.Flight.Phase.ToString():c.airfield.Step.ToString()):c.journey.Plan.Place;
    string Status=>n+"."+c.CheckpointNumber+" t="+clock.ToString("F1")+" "+Mode+" wp="+step+" hero="+P.ToString("F1")+" hp="+(g.Flying?g.air.Health:g.player.health).ToString("F0")+" obj="+c.Objective;
    void Capture(string label){
        if(!screens||frames>160)return;
        string dest=PathFor(label);
        var cam=g.view;var old=cam.targetTexture;var oldActive=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(1024,480,24,RenderTextureFormat.ARGB32);
        cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
        var tex=new Texture2D(1024,480,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,1024,480),0,0);tex.Apply();
        File.WriteAllBytes(dest,tex.EncodeToPNG());
        cam.targetTexture=old;RenderTexture.active=oldActive;RenderTexture.ReleaseTemporary(rt);Destroy(tex);
        Debug.Log("PHOTO "+System.IO.Path.GetFileName(dest)+" "+Status);
    }
    string PathFor(string label)=>System.IO.Path.Combine(folder,$"{n:00}-{frames++:000}-{label}.png");
    void Measure(EscapeCommand last,bool fresh){
        var cam=g.view;
        Vector3 at=g.Flying?g.air.plane.position:g.player.AimPoint;
        var point=cam.WorldToViewportPoint(at);
        if(point.z<0||point.y<0||point.y>1||point.x<0||point.x>1){off+=dt;Debug.Log("OUT OF FRAME "+Status+" viewport="+point+" cam="+cam.transform.position);}
        if(!fresh){
            float a=Quaternion.Angle(cam.transform.rotation,lastRot);
            peakCam=Mathf.Max(a,peakCam);
            if(a>4){if(a>peakCam-.02f)Capture("angle");flips++;if(flips==1||a>=peakCam)Debug.Log("PAN "+Status+" angle="+a.ToString("F2")+" old="+lastRot.eulerAngles+" new="+cam.transform.eulerAngles);}
            if((cam.transform.position-oldCam).magnitude>2.5f)Debug.Log("SHIFT "+Status+" dist="+(cam.transform.position-oldCam).magnitude);
            camJump=Mathf.Max(camJump,(cam.transform.position-oldCam).magnitude);
        }
        if(!g.Flying){
            var body=g.player.motor;
            if(body.enabled&&!(c.Inland&&c.journey.Driving)){
                groundFrames++;
                var center=body.transform.TransformPoint(body.center);
                float r=body.radius-.065f;
                var up=Vector3.up*(body.height*.5f-body.radius);
                int count=Physics.OverlapCapsuleNonAlloc(center-up,center+up,r,solids,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                bool inside=false;
                for(int j=0;j<count;j++){
                    var wall=solids[j];
                    if(wall is CharacterController||wall.GetComponentInParent<EscapeActor>()!=null||wall.bounds.max.y<center.y-.58f)continue;
                    if(!Physics.ComputePenetration(body,body.transform.position,body.transform.rotation,wall,wall.transform.position,wall.transform.rotation,out var normal,out var depth)||depth<.095f||Mathf.Abs(normal.y)>.7f)continue;
                    if(maxOverlap==0||depth>maxOverlap+.09f||clock-lastOverlap>1){
                        Debug.Log("INSIDE "+Status+" prop="+wall.name+" depth="+depth+" normal="+normal);
                        Capture("overlap");lastOverlap=clock;
                    }
                    maxOverlap=Mathf.Max(maxOverlap,depth);inside=true;
                }
                if(inside)overlaps++;
            }
            if(tick%3==0)foreach(var enemy in g.enemies){
                if(!enemy.Alive||enemy.motor==null||!enemy.motor.enabled)continue;
                var b=enemy.motor;var center=b.transform.TransformPoint(b.center);
                int count=Physics.OverlapSphereNonAlloc(center,b.radius,solids,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                for(int j=0;j<count;j++){
                    var wall=solids[j];if(wall is CharacterController||wall.GetComponentInParent<EscapeActor>()!=null)continue;
                    if(!Physics.ComputePenetration(b,b.transform.position,b.transform.rotation,wall,wall.transform.position,wall.transform.rotation,out var norm,out var d)||d<.1f||Mathf.Abs(norm.y)>.7f)continue;
                    enemyOverlaps++;
                    if(d>actorMax+.035f){
                        actorMax=d;
                        Debug.Log("ACTOR_INSIDE "+Status+" type="+enemy.name+" pos="+(enemy.transform.position-origin)+" wall="+wall.name+" overlap="+d);
                        Capture("npc");
                    }
                }
            }
            var line=cam.transform.position-at;
            bool hidden=Physics.Raycast(at,line.normalized,out var hit,line.magnitude,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&hit.collider.GetComponentInParent<EscapeActor>()==null;
            if(hidden){occluded+=dt;clipped+=dt;peakOcclusion=Mathf.Max(peakOcclusion,clipped);}
            else clipped=0;
            if(hidden&&clipped>=.28f&&clipped<.28f+dt){Debug.Log("COVER "+Status+" by="+hit.collider.name);Capture("cover");}
            if(last.move.magnitude>.58f&&!fresh&&XY(P-prev).magnitude<.008f)stall+=dt;else stall=0;
            if(stall>=.88f&&stall<.88f+dt){
                Debug.Log("STOP "+Status+" stick="+last.move+" prompt="+c.Context()+" notice="+c.Notice);
                Capture("blocked");stalls++;
            }
        }
        lastRot=cam.transform.rotation;oldCam=cam.transform.position;prev=P;
    }
    void StartLeg(){
        prevCP=c.CheckpointNumber;segmentStart=tick;
        hold=steptime=stall=clipped=0;step=0;evadeTo=0;readyEvade=true;
        if(n==1&&prevCP==1)step=2;
        if(n==2&&prevCP==1)step=5;
        if(n==2&&prevCP==2)step=16;
        if(n==2&&prevCP==3)step=20;
        if(n==10&&prevCP==1)step=4;
        lastState="";
    }
    IEnumerator Tour(){
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        var args=Environment.GetCommandLineArgs();
        int first=1,end=10,rate=30;
        foreach(string a in args){
            if(a.StartsWith("-from="))first=int.Parse(a.Substring(6));
            if(a.StartsWith("-until="))end=int.Parse(a.Substring(7));
            if(a.StartsWith("-hz="))rate=int.Parse(a.Substring(4));
        }
        folder=Environment.GetEnvironmentVariable("PHASE_DIR");screens=SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null;
        QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;Time.captureDeltaTime=dt=1f/rate;
        AudioListener.volume=0;
        Debug.Log("TOUR "+first+"-"+end+" graphics="+SystemInfo.graphicsDeviceType+" dt="+dt+" save="+DhakaSaveStore.SavePath);
        yield return null;
        var s=c.State;
        if(first>1&&!c.CanStart(first)){
            Debug.Log("FIXTURE separate mission setup "+first);
            s.missionOneComplete=true;
            if(first>2)s.missionTwoComplete=true;
            for(int i=3;i<first;i++)s.Record(i).complete=true;
            s.UpgradeChapter();
        }
        for(n=first;n<=end;n++){
            if(!c.StartNumber(n,true)){Debug.LogError("LOCKED "+n);Application.Quit(2);yield break;}
            origin=n==1?c.Origin:n==2?c.lifeline.Origin:n==10?c.airfield.Origin:InlandJourney.Origin;
            actorMax=0;enemyOverlaps=groundFrames=overlaps=0;maxOverlap=lastOverlap=0;clock=off=occluded=peakCam=peakOcclusion=camJump=0;tick=losses=refills=stalls=frames=flips=retries=0;
            nextFrame=1;StartLeg();
            g.TestCommand=default;
            yield return null;
            while(clock<560){
                if(g.Stage==EscapeStage.Won)break;
                if(!g.Active){
                    Debug.Log("LOST "+Status+" stage="+g.Stage+" msg="+c.Notice);Capture("loss");
                    if(g.Stage!=EscapeStage.Lost||++losses>5)break;
                    c.StartMission();g.TestCommand=default;StartLeg();yield return null;continue;
                }
                bool fresh=tick==0||prevCP!=c.CheckpointNumber||tick==segmentStart;
                if(fresh)StartLeg();
                if(c.Inland&&c.journey.Driving&&!c.journey.ConvoyClear())convoyConflicts++;
                Measure(g.TestCommand,fresh);if(tick%4==0&&(n==1&&(P.z>38&&P.z<43||P.z>76&&P.z<90)||n==2&&P.z>149&&P.z<155))Capture("corner");
                string state=Mode+"."+step;
                if(state!=lastState){
                    Debug.Log("STEP "+Status);lastState=state;steptime=0;
                    if(clock>.08f)Capture("step");
                }
                if(n==2&&c.lifeline.Step==LifelineStep.Warden&&tick%30==0)Debug.Log("WARDEN "+Status+" boss="+(c.lifeline.Warden.transform.position-origin)+" health="+c.lifeline.Warden.Actor.health+" plates="+c.lifeline.Warden.Plates);
                if(clock>=nextFrame){
                    Debug.Log("PROBE "+Status+" ctx="+c.Context()+" note="+c.Notice+" hpAmmo="+g.Magazine+"/"+g.Reserve+(g.Flying?" air="+g.air.plane.position+" active="+c.airfield.Flight.Living:""));
                    Capture("play");nextFrame+=g.Flying?12:7;
                }
                if((stall>5||steptime>(g.Flying?265:n==2?64:105))){Debug.LogError("BLOCK "+Status+" notice="+c.Notice);Capture("stop");break;}
                if(!g.Flying&&g.HasGun&&g.Magazine+g.Reserve==0&&c.CanRefillAmmo){c.RefillAmmo();refills++;}
                g.TestCommand=n==1?Town():n==2?Docks():n==10?Airport():InlandInput();
                clock+=dt;steptime+=dt;tick++;
                yield return null;
            }
            g.TestCommand=default;
            if(n==3||n==7){Check(convoyConflicts==0,"convoy "+n+" conflict frames="+convoyConflicts);convoyConflicts=0;}
            Debug.Log("RESULT "+n+" "+g.Stage+" seconds="+clock.ToString("F1")+" losses="+losses+" refills="+refills+" stalls="+stalls+" off="+off.ToString("F2")+" hidden="+occluded.ToString("F2")+" longest="+peakOcclusion.ToString("F2")+" angle="+peakCam.ToString("F2")+" flips="+flips+" jump="+camJump.ToString("F2")+" overlap="+overlaps+"/"+groundFrames+" max="+maxOverlap.ToString("F2")+" npcs="+enemyOverlaps+" "+(n==10?"travel="+c.airfield.Flight.Travel+" shots="+c.airfield.Flight.CannonShots+" missiles="+c.airfield.Flight.MissilesFired+" waves="+c.airfield.Flight.Formations:""));
            if(g.Stage!=EscapeStage.Won){Application.Quit(3);yield break;}
            yield return null;
        }
        Debug.Log("FINISH "+first+"-"+end);
        if(Array.IndexOf(args,"-islands-full")>=0){
            Check(first==1&&end==10&&c.CanStart(11)&&!c.CanStart(12),"progressed from a fresh save to Haven");
            string snap=JsonUtility.ToJson(s.Record(1))+JsonUtility.ToJson(s.Record(10));
            for(int id=11;id<=20;id++){
                Check(c.CanStart(id)&&!c.CanStart(id+1),"sequential unlock "+id);
                yield return PlayEclipse(id,snap);
            }
            var disk=DhakaSaveStore.Read();
            for(int id=1;id<=20;id++)Check(disk.Record(id).bestStars>0,"persisted stars "+id);
            Debug.Log("ISLANDS FULL PASSED "+checks);
        }
        Application.Quit(0);
    }
    EscapeActor Target(float radius=19){
        EscapeActor best=null;
        foreach(var e in g.enemies){
            if(e==null||!e.Alive||!c.CanEngage(e))continue;
            float d=Vector3.Distance(e.transform.position,g.player.transform.position);
            if(d>=radius||!g.ClearSight(g.player.AimPoint,e.AimPoint,g.player,e))continue;
            best=e;radius=d;
        }
        return best;
    }
    EscapeCommand Move(Vector2 move,bool use=false,bool evade=false,bool engage=true){
        var e=engage?Target(g.HasGun?19:2.6f):null;
        return new EscapeCommand{move=move,aim=e!=null?e.AimPoint:g.player.AimPoint+new Vector3(move.x,0,move.y+0.0001f).normalized*9,
           sprint=move.magnitude>.78f,interact=use,fire=e!=null,dodge=evade,reload=g.HasGun&&g.Magazine<5&&e==null};
    }
    EscapeCommand Town(){
        var m=c.breakout;
        switch(m.Step){
            case BreakoutStep.Escape:return Move(Go(0,16),c.CanVault());
            case BreakoutStep.Guard:return Move(Vector2.ClampMagnitude(XY(m.Guard.transform.position-g.player.transform.position),1));
            case BreakoutStep.Weapon:return Move(Vector2.ClampMagnitude(XY(m.Target-g.player.transform.position),1),true);
            case BreakoutStep.Route:
                if(step==2)return Move(Path(-12,25));
                if(!m.AlleyOpen)return Move(Go(-13.3f,28.6f),m.Context()=="OPEN ALLEY");
                return Move(Go(-11.7f,53));
            case BreakoutStep.Ambush:
                if(P.z<53)return Move(Go(-10,54));
                return Move(Target()!=null?Vector2.zero:Go(-1,57));
            case BreakoutStep.Terminal:return Move(Go(6,68.8f),m.Context()=="OPEN GATE");
            case BreakoutStep.Defense:return Move(Target()!=null?Vector2.zero:Go(0,71));
            case BreakoutStep.Opening:return Move(Go(0,74));
            case BreakoutStep.Captain:
                if(P.z<86)return Move(Go(0,90));
                return Move(Go(6*Mathf.Sin(steptime),96+6*Mathf.Cos(steptime)),false, tick%46==0);
            default:return Move(Go(0,141));
        }
    }
    EscapeCommand Docks(){
        var m=c.lifeline;
        string a=m.Context();
        switch(m.Step){
            case LifelineStep.Infiltrate:
                if(step==0){
                    if(P.x< -14.85f)Advance();
                    return Move(Vector2.left,c.Context()=="PICK UP",steptime>.7f);
                }
                return Move(Go(-15.95f,30.6f),false,P.z<22);
            case LifelineStep.Power:
                return Move(Go(!m.WaterIsolated?-10:!m.RouteBridge?-5:0,31.65f),a=="ISOLATE FEED"||a=="ROUTE: DRAIN"||a=="RAISE BRIDGE",false,true);
            case LifelineStep.Bridge:return Move(Go(1.45f,31.2f));
            case LifelineStep.Cargo:
                if(P.z<50)return Move(Go(1.55f,53));
                if(step==5)return Move(Path(-17,53));
                if(step==6||step==8){
                    int i=step==6?0:1;
                    if(P.z>=60.7f+i*12&&m.Art.VentClearTime(i)>1.46f)Advance();
                    return Move(Go(-17,61+i*12));
                }
                if(step==7)return Move(Path(-17,69));
                return Move(Go(-17,85.5f));
            case LifelineStep.Manifest:
                if(step==9&&P.x<-12&&!m.Medical)return Move(Go(-14,86.8f),a=="MEDICAL KIT");
                if(P.x<-13&&P.z>85.65f)return Move(Go(-12,84.8f));
                return Move(Go(6,84.87f),a=="SCAN MANIFEST");
            case LifelineStep.Keycard:
                var target=m.Officer.transform.position-origin;
                if(Target()!=null&&steptime<32){
                    return Move(Go(-3.1f+9.05f*Mathf.Cos(steptime*.91f),88.6f+2.34f*Mathf.Sin(steptime*1.6f)),a=="TAKE KEYCARD",true);
                }
                return Move(Go(target.x,target.z),a=="TAKE KEYCARD");
            case LifelineStep.Rescue:
                if(Target()!=null&&steptime<29)return Move(Go(-3+8*Mathf.Cos(steptime),89),false,true);
                return Move(Go((m.ContainerIndex-1)*10,95.55f),a=="OPEN "+m.Code);
            case LifelineStep.Warden:
                if(!m.Remote){
                    if(P.z<98&&Mathf.Abs(P.x+5)>1)return Move(Go(-5,95.4f));if(P.z<109)return Move(Go(-5,110));
                    return Move(Go(-6,115.6f),a=="TAKE REMOTE");
                }
                var boss=m.Warden;
                if(m.CraneFalling)return Move(Go(-6,127),false,m.CraneDrop<.12f);
                if(!boss.Exposed){
                    var at=boss.transform.position-origin;
                    bool drop=m.CraneCooldown<=0&&m.InDropZone(boss.transform.position);
                    if(m.CraneCooldown>0)return Move(Go(6*Mathf.Cos(steptime*1.31f),124),false,true,false);
                    return Move(Go(0,130.4f),drop,false,false);
                }
                return Move(Go(Mathf.Sin(steptime*1.2f)*5,124.5f),false,true);
            case LifelineStep.Escape:
                if(step==20)return Move(Path(6.6f,148));
                if(step>=30)return Move(Go(0,201));
                int gate=(step-21)/3;float z=m.Art.ShutterZ[gate];int sub=(step-21)%3;
                if(sub==0){
                    if(a=="OVERRIDE GATE"){Advance();return Move(Vector2.zero,true);}
                    if(gate==1&&P.z<166.7f)return Move(Go(0,167));return Move(Go(5,z-2.7f));
                }
                if(sub==1)return Move(Path(0,z-2.75f));
                return Move(Path(0,z+3));
        }
        return default;
    }
    float evadeTo;
    bool readyEvade;
    EscapeCommand InlandInput(){
        var route=c.journey;
        var p=P;
        int leg=route.Leg;
        Vector3 target=route.Target-InlandJourney.Origin;
        if(route.Driving){
            float x=0;
            if(route.Docking)x=0;
            else if(route.Boss!=null&&route.Boss.Alive){
                bool open=n==3?route.BossOpen:route.Objective!="Dodge the amber lane";
                if(!open&&readyEvade)evadeTo=p.x>=0?-5.85f:5.85f;
                readyEvade=open;x=evadeTo;
            }else if(n==3&&leg==2&&p.z>86&&p.z<137)x=-7.5f;
            else{
                int spacing=n==3?20:leg==2?17:21;
                int k=Mathf.Max(0,Mathf.FloorToInt((p.z-(n==3?23:24)+spacing-3)/spacing));
                float block=n==3?(k*7+leg*2)%17-8:(k*11+4*leg)%17-8;
                x=block>=0?-4.5f:4.5f;
            }
            if(n==7&&route.Objective.StartsWith("Oncoming"))x=0;float move=Mathf.Clamp((x-p.x)*.42f,-1,1);
            return new EscapeCommand{move=new Vector2(move,Mathf.Abs(move)>.65f?0:.65f),fire=true};
        }
        float lane=0;
        if(n==8&&leg==2)lane=p.z<27?3:p.z<45?-4:3;
        if(p.z>=route.Plan.Length-15||n==4&&leg!=3||n==5||n==6||n==7||n==8&&leg==0||n==9&&leg!=3)lane=target.x;
        if(n==7&&leg==0&&p.z>=23&&p.z<=48)lane=0;var delta=new Vector2(lane-p.x,target.z-p.z);
        var cmd=new EscapeCommand{move=Vector2.ClampMagnitude(delta,1),sprint=true,aim=g.player.AimPoint+Vector3.forward*10};
        var nearest=Target(16);
        if(nearest!=null){
            cmd.fire=true;cmd.aim=nearest.AimPoint;
            Vector3 away=g.player.transform.position-nearest.transform.position;
            float distance=away.magnitude;
            if(!((n==5&&leg==3)||(n==4&&leg==2)||(n==9&&leg==1)||(n==8&&leg==2))&&distance<9){
                cmd.move=distance<6?XY(away).normalized:Vector2.zero;
                if(Mathf.Abs(p.x)>2)cmd.move.x=-Mathf.Sign(p.x)*.6f;
                if(n==6&&route.Action=="DUCK")cmd.move=Vector2.up;
                if(route.Boss!=null&&route.Boss.Alive&&n==6){
                    cmd.move=new Vector2(Mathf.Sin(steptime*2.4f),distance<5?-1f:0f);cmd.dodge=tick%43==0;
                }
            }
        }
        // Sidestep on safe ground instead of walking backwards off a ledge.
        if(nearest!=null&&!route.TransitionActive){
            if(n==5&&leg!=3||n==4&&leg<2||n==6){
                if(Vector3.Distance(nearest.transform.position,g.player.transform.position)<10){
                    cmd.move=new Vector2(Mathf.Clamp((Mathf.Sin(steptime*2.3f)*(n==6?1.55f:2.8f)-p.x)*.8f,-1,1),0);
                    cmd.dodge=false;
                }
            }
            if(n==4&&leg==3||n==7||n==8&&leg!=2||n==9&&leg!=1){
                if(Vector3.Distance(nearest.transform.position,g.player.transform.position)<11){
                    cmd.move=new Vector2(Mathf.Clamp((Mathf.Sin(steptime*1.37f)*5-p.x)*1.6f,-1,1),0);
                    cmd.dodge=false;
                }
            }
        }
        if(n==6&&Mathf.Abs(p.x)>2.18f){cmd.move.x=-Mathf.Sign(p.x)*.65f;cmd.dodge=false;}
        if(n==5&&leg!=3&&Mathf.Abs(p.x)>4.33f)cmd.move.x=-Mathf.Sign(p.x);
        if(n==6&&leg==3&&route.Boss!=null&&route.Boss.Alive){
            cmd.move=new Vector2(Mathf.Clamp((Mathf.Sin(steptime*2.6f)*1.98f-p.x),-1,1),0);
            cmd.dodge=false;
        }
        if(tick%120==0)Debug.Log("PATH "+Status+" act="+route.Action+" target="+target+" left="+g.enemies.FindAll(e=>e.Alive).Count+" hp="+g.player.health);
        if(n==8&&route.Objective.StartsWith("Cut shield")){
            cmd.move=Vector2.ClampMagnitude(new Vector2(target.x-p.x,target.z-p.z),1);cmd.fire=false;
        }
        if(n==9&&route.Objective.StartsWith("Roof falling")&&p.z<route.Plan.Length-9)cmd.move.y=1;
        string act=route.Action;
        if(act.Length>0){
            cmd.interact=true;
            if(n==6&&leg==2&&act=="RELEASE"&&route.Objective!="Release now")cmd.interact=false;
            if(act=="LINK"&&Vector3.Distance(route.Target,g.player.transform.position)>2)cmd.interact=false;
        }
        if(route.OnCable)cmd.move=new Vector2(Mathf.Clamp((target.x-p.x)*2,-1,1),0);
        return cmd;
    }
    EscapeCommand Airport(){
        var m=c.airfield;
        if(g.Flying){
            var f=m.Flight;
            var p=g.air.plane.position;
            if(f.Phase==DhakaFlightPhase.Approach)return new EscapeCommand{move=Vector2.ClampMagnitude(new Vector2(-p.x*.14f,(20-p.y)*.12f),1),interact=f.CanLand};
            if(f.Phase!=DhakaFlightPhase.Battle)return default;
            float t=f.FlightSeconds;
            var move=new Vector2(Mathf.Sin(t*.65f)*.45f,f.RadarZone?(p.y>30?-.6f:0):Mathf.Sin(t*.8f)*.3f);
            return new EscapeCommand{move=move,fire=true,missile=g.air.Lock>=1,flare=g.air.MissileWarning,dodge=g.air.MissileWarning&&g.air.FlareCooldown>0};
        }
        if(m.Step==DhakaAirfieldStep.Card){
            if(P.z<54&&Mathf.Abs(P.x)>1.35f)return Move(Go(0,Mathf.Min(53,P.z)));
            if(P.z<54)return Move(Go(0,55));
            return Move(Go(6,55),m.Context()=="TAKE CARD");
        }
        if(m.Step==DhakaAirfieldStep.Board)return Move(Go(0,103),m.Context()=="BOARD PLANE");
        int group=m.Step==DhakaAirfieldStep.Entry?0:m.Step==DhakaAirfieldStep.Depot?1:2;
        if(group==2&&m.Remaining(2)==0){
            if(P.z<85)return Move(Go(0,86));
            return Move(Go(6,86),m.Context()=="OPEN RUNWAY");
        }
        float z=group==0?7:group==1?29:58;
        if(Target()!=null){
            float x=8.8f*Mathf.Sin(steptime*.88f);
            return Move(Go(x,z),false,true);
        }
        if(steptime>34){
            var toward=m.Target-origin;
            return Move(Go(P.z<toward.z-2?0:toward.x,toward.z));
        }
        if(P.z<z-1&&Mathf.Abs(P.x)>1.25f)return Move(Go(0,P.z));
        if(P.z<z-1)return Move(Go(0,z));
        if(P.x> -8.3f)return Move(Go(-9.6f,P.z));
        return Move(Go(-9.7f,z+16));
    }
}



#endif
