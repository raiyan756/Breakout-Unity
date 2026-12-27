using System.Collections.Generic;
using UnityEngine;

public sealed partial class EclipseCampaign {
    struct Squad {public float z;public int count;}
    readonly List<Squad> squads=new();
    sealed class Pursuer {
        public EscapeActor actor;
        public Transform model,warn;
        public float side,cool,lockX,age,altitude;
    }
    readonly List<Pursuer> foes=new();
    int wave,pattern;
    string bossName;
    float bossDelay,warning,attackX,attackZ,boost,salvo;
    Transform rig,rotor,ring;
    public float Height {get;private set;}
    public float Boost=>boost;
    bool Pending=>alarmWaiting>0||wave<squads.Count||bossName!=null&&Chief==null||Nearest()!=null;
    public bool Scripted(EscapeActor actor)=>actor.enemy&&(actor==Chief||Riding);
    public bool Protected(EscapeActor e)=>e==Chief&&Shield;
    void Waves(int total,int per=3){
        int groups=Mathf.CeilToInt(total/(float)per);
        for(int i=0;i<groups;i++)squads.Add(new Squad{z=5+(Length-31)*i/Mathf.Max(1,groups-1),count=Mathf.Min(per,total-i*per)});
    }
    void Duel(string name,int seals=0){bossName=name;sealCount=seals;}
    EscapeActor Nearest(){
        EscapeActor nearest=null;float min=float.MaxValue;
        foreach(var e in G.enemies)if(e!=null&&e.Alive){
            float d=(e.transform.position-Hero.transform.position).sqrMagnitude;
            if(d<min){nearest=e;min=d;}
        }
        return nearest;
    }
    public Vector3 Aim()=>Aim(Hero.AimPoint+Hero.transform.forward*30,Vector2.zero,Vector2.zero);
    public Vector3 Aim(Vector3 fallback,Vector2 preferred,Vector2 manual){
        var pos=Hero.AimPoint;
        float best=float.PositiveInfinity;
        foreach(var e in G.enemies){
            if(e==null||!e.Alive||!e.gameObject.activeInHierarchy||Protected(e))continue;
            Vector3 delta=e.AimPoint-pos;
            if(delta.sqrMagnitude>=19*19)continue;
            float score=EscapeCommand.AimScore(delta,preferred,manual);
            if(score>=best||!CanAim(pos,e))continue;
            best=score;fallback=e.AimPoint;
        }
        return fallback;
    }
    bool CanAim(Vector3 pos,EscapeActor e){
        Vector3 d=e.AimPoint-pos;
        if(!Physics.Raycast(pos,d,out var hit,d.magnitude))return true;
        var front=hit.collider.GetComponent<EscapeActor>();
        return front!=null&&front.enemy&&front.Alive&&!Protected(front);
    }
    void Spawn(int index,bool leader=false){
        float x=index switch {0=>-5,1=>5,2=>0,3=>-2.5f,_=>2.5f};
        float z=Mathf.Clamp(P.z+11+index*1.35f,5,Length+1);
        if(z-P.z<5)z=P.z-8;
        bool wolf=N==12&&Section==0&&index%3!=1;
        bool melee=wolf||N==16||N==13&&Section==0||index%3==0;
        var e=G.SpawnEnemy(Origin+new Vector3(x,0,z),!melee&&!Riding);
        e.dropsGun=false;e.name=leader?bossName:melee?"Pursuer":"Eclipse";
        e.health=e.MaxHealth=leader?950+35*(N-10):Riding?248:N==16?105:melee?146:171+(N-11)*5;
        e.flanker=index%3==1;e.transform.rotation=Quaternion.Euler(0,180,0);
        if(leader){
            Chief=e;bossDelay=1.32f;ring=Box("Warning",0,.1f,0,1,.06f,1,Gold);ring.gameObject.SetActive(false);
            c.Tell(bossName.ToUpperInvariant(),1.5f);
        }
        if(!Riding){
            if(wolf){
                e.name="Snow wolf";e.wildlife=e.gameObject.AddComponent<TrailWildlife>();
                e.wildlife.Build(e,false,Mat(0x98adbf),Mat(0x374d63),Mat(0xf5fcff));
                return;
            }
            c.breakout.Art.StyleActor(e);
            if(N==16){
                Part(e.transform,"Hazmat band",0,1.27f,0,.79f,.16f,.55f,0xacd732);
                for(int side=-1;side<=1;side+=2)Part(e.transform,"Spore",side*.35f,1.41f,-.1f,.31f,.34f,.32f,side<0?0x76ac32:0xe8c446,PrimitiveType.Sphere);
            }
            if(leader){e.model.localScale=Vector3.one*1.28f;BreakoutWorld.Armor(e.model,c.breakout.Art);}
            e.Alert();return;
        }
        e.motor.enabled=false;e.model.gameObject.SetActive(false);
        var rival=new Pursuer{actor=e,altitude=1.45f+.84f*index,side=index%3==0?-1:index%3==1?1:0,cool=1.04f+index*.19f};
        rival.model=Transport(Travel,true);if(Travel!=Mode.Dive)rival.model.localRotation=Quaternion.Euler(0,180,0);rival.model.position=e.transform.position;
        rival.warn=Box("Incoming",0,.12f,0,3,.08f,6,Gold);rival.warn.gameObject.SetActive(false);
        if(leader)rival.model.localScale=Vector3.one*1.45f;
        foes.Add(rival);
    }
    void Encounters(float dt){
        int count=0;
        foreach(var e in G.enemies)if(e.Alive)count++;
        // Alarm responses take open slots before the next scheduled patrol.
        if(alarmWaiting>0){
            while(alarmWaiting>0&&count<3){Spawn(alarmWaiting==2?1:0);alarmWaiting--;count++;}
        }else if(wave<squads.Count&&P.z>=squads[wave].z&&count==0){
            var next=squads[wave++];
            for(int i=0;i<next.count;i++)Spawn(i);
        }else if(wave>=squads.Count&&count==0&&bossName!=null&&Chief==null&&P.z>=Length*(N==20&&Section==5?.57f:.43f))Spawn(2,true);
        if(Riding){
            for(int i=foes.Count-1;i>=0;i--){
                var r=foes[i];
                if(!r.actor.Alive){r.model.gameObject.SetActive(false);r.warn.gameObject.SetActive(false);foes.RemoveAt(i);continue;}
                r.age+=dt;r.cool-=dt;
                bool leader=r.actor==Chief;
                float x=leader?Mathf.Sin(r.age*1.3f)*6:r.side*5.7f+Mathf.Sin(r.age*1.87f+r.side)*2.2f;
                float z=P.z+(leader?9:8+r.side*2)+Mathf.Max(0,1-r.age)*6;
                if(Vertical){
                    float altitudePhase=r.age*(leader?.86f:1.08f+r.side*.12f)+r.side*2.1f;
                    float target=(leader?3.36f:2.52f)+1.19f*Mathf.Sin(altitudePhase)+.33f*r.side;
                    r.altitude=Mathf.MoveTowards(r.altitude,target,dt*1.76f);
                    if(Travel==Mode.Helicopter){
                        foreach(var roof in roofs){
                            float distance=Mathf.Max(Mathf.Abs(z-roof.z)-9,Mathf.Abs(x-roof.x)-6);
                            r.altitude=Mathf.Max(r.altitude,roof.y+.67f-Mathf.Max(0,distance)*.28f);
                        }
                    }
                }
                r.model.localPosition=new Vector3(x,Vertical?r.altitude:0,z);
                r.actor.transform.position=r.model.position;
                if(Travel==Mode.Helicopter)r.model.Find("Blades").Rotate(0,dt*810,0);
                if(!leader){
                    if(r.cool<.74f&&!r.warn.gameObject.activeSelf){r.lockX=P.x;r.warn.gameObject.SetActive(true);}
                    r.warn.localPosition=new Vector3(r.lockX,.12f,P.z);
                    if(r.cool<=0){
                        G.fx.EnemyShot(r.model.position+Vector3.up,Point(r.lockX,P.z));
                        if(Mathf.Abs(P.x-r.lockX)<1.5f)Impact(10,"Change lanes at the marker");
                        r.warn.gameObject.SetActive(false);r.cool=1.72f;
                    }
                }
            }
        }
        if(Chief==null||!Chief.Alive){if(ring!=null)ring.gameObject.SetActive(false);warning=0;return;}
        float hp=Chief.health/Chief.MaxHealth;
        int phase=hp>.66f?0:hp>.33f?1:2;
        if(warning>0){
            warning=Mathf.Max(0,warning-dt);
            if(pattern==1)ring.localPosition=new Vector3(attackX,.15f,P.z);
            if(warning>0)return;
            bool hit=pattern==1?Mathf.Abs(P.x-attackX)<2.1f:Near(Point(attackX,attackZ),pattern==0?2.45f:4.15f);
            if(hit)Impact(20+phase*3,"Leave the gold zone");
            G.fx.Burst(ring.position,EscapeArt.Gold,15,1.8f);
            ring.gameObject.SetActive(false);bossDelay=1.4f-phase*.22f;
        }else{
            if(!Riding){
                var d=Flat(Hero.transform.position-Chief.transform.position);
                if(d.sqrMagnitude>.01f){
                    Chief.transform.rotation=Quaternion.LookRotation(d);
                    var dir=d.magnitude>6?Chief.ChaseDirection(Hero.transform.position):Vector3.Cross(Vector3.up,d.normalized)*Mathf.Sin(clock*1.9f);
                    Chief.Move(dir*(4.8f+phase),dt);
                }
            }
            bossDelay-=dt;
            if(bossDelay<=0){
                pattern=phase==0?0:phase==1?1:pattern==2?1:2;
                warning=pattern==2?1.3f:.98f;
                attackX=P.x;attackZ=P.z;
                ring.localPosition=new Vector3(attackX,.12f,attackZ);
                ring.localScale=pattern==1?new Vector3(4.2f,.055f,10):Vector3.Scale(new Vector3(1,0,1),Vector3.one*(pattern==2?8.3f:4.9f))+Vector3.up*.05f;
                ring.gameObject.SetActive(true);G.fx.Sound(EscapeSound.Alarm,Hero.AimPoint,.24f);
            }
        }
    }
    void Pilot(EscapeCommand cmd,float dt){
        boost=Mathf.Max(0,boost-dt);salvo-=dt;
        if(cmd.sprint&&boost<=0)boost=5;
        if(Vertical)Height=Mathf.Clamp(Height+cmd.move.y*5*dt,0,5);
        float speed=Vertical?5.8f:Mathf.Lerp(3,12,Mathf.Max(0,cmd.move.y));
        if(!Vertical&&cmd.move.y<-.25f)speed=0;
        if(boost>4)speed*=1.45f;
        if(Travel==Mode.Bike){
            bikeSpeed=Mathf.MoveTowards(bikeSpeed,speed,dt*(speed>bikeSpeed?12:15));
            speed=bikeSpeed;
        }
        float limit=Current==null?Length:Current.at.z-Origin.z;
        if(JumpAhead()!=null&&Vertical)speed=0;
        float x=Mathf.Clamp(P.x+(cmd.move.x*10+drift)*dt,-width,width);
        float z=Mathf.Min(P.z+speed*dt,limit);
        if(wreck!=null)x=ClearHull(x,z);
        if(Travel==Mode.Helicopter)AvoidRoofs(ref x,ref z);
        G.Teleport(Point(x,z));
        rig.localPosition=new Vector3(x,Vertical?Height:0,z);
        rig.localRotation=Quaternion.Euler(0,cmd.move.x*12,-cmd.move.x*13);
        if(rotor!=null)rotor.Rotate(0,dt*830,0);
        if(cmd.fire&&salvo<=0)PressVehicleFire(cmd);
    }
    public void PreviewVehicleAim(Vector2 stick){
        if(rig==null){c.ClearAssist();return;}
        SelectVehicleTarget(stick,Vector2.zero);
    }
    EscapeActor SelectVehicleTarget(Vector2 stick,Vector2 manual){
        var origin=rig.position+Vector3.up;
        EscapeActor target=null;
        float best=float.PositiveInfinity;
        foreach(var e in G.enemies){
            if(e==null||!e.Alive||!e.gameObject.activeInHierarchy||Protected(e))continue;
            var point=e.transform.position+Vector3.up;
            float score=EscapeCommand.AimScore(point-origin,stick,manual,c.KeepAssist(e,stick));
            if(score>=best||!c.InView(point)||!G.ClearSight(origin,point,Hero,e))continue;
            best=score;target=e;
        }
        return c.RememberAssist(target,stick);
    }
    public void PressVehicleFire(EscapeCommand cmd){
        started=true;
        salvo=.16f;
        var origin=rig.position+Vector3.up;
        var target=SelectVehicleTarget(cmd.fireDirection==Vector2.zero?Vector2.zero:cmd.move,cmd.fireDirection);
        var end=target!=null?target.transform.position+Vector3.up:origin+cmd.ShotDirection*26;
        G.fx.PlayerShot(origin,end);
        if(target!=null&&!Shield)target.Damage(33,Hero.AimPoint);
        G.fx.Sound(EscapeSound.Shot,origin,.32f);
    }
}
