using UnityEngine;
using System.Collections.Generic;

public sealed partial class InlandJourney
{
    public bool Boating=>Number==3&&Leg>0;
    public float BoostRemaining {get;private set;}
    public float BoostWait {get;private set;}
    public bool Docking=>Driving&&Leg==3&&P.z>=Plan.Length-13&&!Crowded;
    public bool BossOpen=>bossArmor<=0;
    private float bossArmor,bankAngle;
    private float smokeDelay;
    private Transform crossing;
    private bool crossed;
    private float crossAge;
    private void MovingHazard(float dt){
        if(crossing==null||crossed||P.z<12)return;
        crossAge+=dt;
        float x=Boating?Mathf.Sin(crossAge*1.45f)*5.2f:3.6f;
        float z=Boating?38:62-crossAge*9;
        crossing.localPosition=new Vector3(x,Boating?.16f:0,z);
        if(P.z>z+4){crossed=true;crossing.gameObject.SetActive(false);return;}
        if(Mathf.Abs(P.z-z)>3.3f||Mathf.Abs(P.x-x)>(Boating?3.7f:2.27f))return;
        crossed=true;speed*=.38f;BoostRemaining=0;
        G.fx.Burst(crossing.position,EscapeArt.Gold,12,1);
        crossing.gameObject.SetActive(false);
        Impact(17,Boating?"Avoid drifting logs":"Dodge oncoming traffic");
    }
    private Transform aimRing;
    private EscapeActor vesselLock;
    private Vector2 vesselStick;
    private readonly List<Transform> kits=new List<Transform>();
    private void ResetRiver()
    {
        BoostRemaining=BoostWait=bossArmor=bankAngle=0;
        smokeDelay=crossAge=0;crossed=false;crossing=null;aimRing=null;vesselLock=null;vesselStick=default;kits.Clear();
        for(int i=0;i<hullSections.Length;i++){
            if(hullSections[i]!=null)Destroy(hullSections[i]);
            hullSections[i]=null;
        }
    }
    private void Drive(ref EscapeCommand cmd,float dt)
    {
        BoostWait=Mathf.Max(0,BoostWait-dt);
        BoostRemaining=Mathf.Max(0,BoostRemaining-dt);
        if(cmd.sprint&&BoostWait==0&&!Docking){
            BoostRemaining=1.35f;BoostWait=6;started=true;
            G.fx.Sound(EscapeSound.Whoosh,Hero.transform.position,.55f);
        }
        MovingHazard(dt);
        if(!G.Active)return;
        smokeDelay-=dt;
        if(Hero.health<35&&smokeDelay<=0){
            smokeDelay=.42f;
            G.fx.Burst(Hero.AimPoint-Vector3.forward,EscapeArt.Dark,4,.92f);
        }
        float throttle=cmd.move.y;
        float desired=started?Mathf.Lerp(6.4f,Boating?13.6f:17,Mathf.Max(0,throttle)):0;
        if(throttle<-.16f){desired=1.6f;BoostRemaining=0;}
        if(BoostRemaining>0)desired=Boating?19:22;
        if(Hero.health<35)desired*=.8f;
        if(Docking)desired=Mathf.Min(desired,5);
        if(Crowded&&P.z>Plan.Length-(Leg==3?18:2))desired=0;
        speed=Mathf.MoveTowards(speed,desired,dt*(desired>speed?13:26));
        float drift=!Boating?Wind:Leg==2&&P.z>60&&P.z<153?1.7f*Mathf.Sin(elapsed*1.6f):0;
        sideSpeed=Mathf.MoveTowards(sideSpeed,cmd.move.x*11.3f+drift,dt*(Mathf.Abs(cmd.move.x)<.1f?44:38));
        var start=P;
        float x=Mathf.Clamp(start.x+sideSpeed*dt,-Width,Width);
        float z=Mathf.Min(start.z+speed*dt,Plan.Length);
        foreach(var h in hazards){
            if(h.kind!=Hazard.Obstacle||Mathf.Abs(z-h.z)>=h.d||Mathf.Abs(x-h.x)>=h.w)continue;
            if(!h.bumped){
                h.bumped=true;c.Run.challengeFailed=true;
                Impact(15,Boating?"Hull scraped":"Wreck collision");speed*=.4f;BoostRemaining=0;
                G.fx.Burst(Hero.transform.position+Vector3.forward,EscapeArt.Light,8,.8f);
                if(!G.Active){cmd=default;return;}
            }
            // A bow strike deflects toward an open shoulder. Side contact only
            // removes inward motion. Never jump straight across the freighter.
            float direction=start.x<h.x?-1:1;
            if(Mathf.Abs(h.x+direction*(h.w+.25f))>Width)direction*=-1;
            if(start.z<=h.z-h.d+.005f){
                z=h.z-h.d-.01f;
                x=Mathf.MoveTowards(start.x,h.x+direction*(h.w+.25f),dt*8);
                speed=Mathf.Min(speed,4);
            }else x=h.x+direction*(h.w+.04f);
            sideSpeed=direction*3.2f;
        }
        if(Mathf.Abs(x)>Width-.01f&&Mathf.Sign(x)==Mathf.Sign(sideSpeed))sideSpeed=0;
        Hero.Move(new Vector3(x-start.x,0,z-start.z)/dt,dt);
        for(int i=kits.Count-1;i>=0;i--){
            var kit=kits[i];
            kit.localRotation=Quaternion.Euler(0,15*time,Mathf.Sin(time*3)*5);
            if(!Near(kit.position,2.25f)||Hero.health>=100&&BoostWait<=0)continue;
            Hero.health=Mathf.Min(100,Hero.health+30);BoostWait=0;
            G.fx.Sound(EscapeSound.Pickup,kit.position,.55f);
            G.fx.Burst(kit.position,EscapeArt.Light,6,1);
            kit.gameObject.SetActive(false);kits.RemoveAt(i);
            c.Tell(Boating?"Hull repaired   /   Boost ready":"Truck repaired   /   Boost ready",1.6f);
        }
        VehicleFire(cmd,dt);
        cmd=default;
    }

    // Only the visible body of a shoal blocks the path. The extra clearance
    // used for hull collision must not block a shot down a clear channel.
#if UNITY_EDITOR || DEBUG
    public bool CheckWater(Vector3 from,Vector3 to)=>OpenWater(from,to);
#endif
    private bool OpenWater(Vector3 a,Vector3 b)
    {
        a-=Origin;b-=Origin;
        foreach(var h in hazards){
            if(h.kind!=Hazard.Obstacle)continue;
            float w=h.w-1,d=h.d-(h.w>5?1.5f:.8f);
            float min=Mathf.Max(Mathf.Min(a.z,b.z),h.z-d);
            float max=Mathf.Min(Mathf.Max(a.z,b.z),h.z+d);
            if(max<min)continue;
            float x0=a.x,x1=b.x;
            if(Mathf.Abs(b.z-a.z)>.001f){
                x0=Mathf.Lerp(a.x,b.x,(min-a.z)/(b.z-a.z));
                x1=Mathf.Lerp(a.x,b.x,(max-a.z)/(b.z-a.z));
            }
            if(Mathf.Max(x0,x1)>h.x-w&&Mathf.Min(x0,x1)<h.x+w)return false;
        }
        return true;
    }
    private void RiverSurface()
    {
        // Pack the two active boats into shader parameters rather than
        // spawning particles or transparent planes every frame.
        for(int i=0;i<2;i++){
            Vector4 wake=Vector4.zero,warning=Vector4.zero;
            if(i<rivals.Count){
                Rival r=rivals[i];
                var pos=r.hull.position;
                wake=new Vector4(pos.x,pos.z,r.hull.localScale.x,r.hull.forward.x);
                if(r.warned)warning=new Vector4(Origin.x+r.aimLane,r.flash.localScale.x*.5f,Mathf.Clamp01(1-r.clock),1);
            }
            water.SetVector(i==0?"_WakeA":"_WakeB",wake);
            water.SetVector(i==0?"_AlertA":"_AlertB",warning);
        }
    }
    public void PressVehicleFire(EscapeCommand cmd){started=true;VehicleFire(cmd,0,true);}
    private void VehicleFire(EscapeCommand cmd,float dt,bool pressed=false)
    {
        salvo-=dt;
        // Keep the live reticle on the same side as the movement thumb.
        if(!cmd.fire&&cmd.move!=Vector2.zero)cmd.fireDirection=cmd.move.normalized;
        Rival target=null;
        float best=float.PositiveInfinity;
        foreach(var r in rivals){
            if(!r.actor.Alive||!r.hull.gameObject.activeInHierarchy)continue;
            var delta=r.hull.position-Hero.transform.position;
            float d=delta.sqrMagnitude;
            if(r.actor==Boss&&!BossOpen)d+=80;
            if(d>=26*26)continue;
            bool keep=r.actor==vesselLock&&Vector2.Dot(vesselStick,cmd.move.normalized)>.94f;
            float score=cmd.fireDirection==Vector2.zero?d:EscapeCommand.AimScore(delta,cmd.move,cmd.fireDirection,keep);
            if(!c.InView(HullCenter(r)))continue;
            if(score<best&&OpenWater(Hero.transform.position,r.hull.position)){best=score;target=r;}
        }
        vesselLock=target?.actor;vesselStick=cmd.move.normalized;
        aimRing.gameObject.SetActive(target!=null);
        if(target!=null){
            aimRing.position=HullCenter(target)+Vector3.up*.85f;
            aimRing.localScale=target.hull.localScale;
            aimRing.localRotation=Quaternion.Euler(0,time*32,0);
        }
        if(!cmd.fire||(!pressed&&salvo>0))return;
        salvo=.155f;
        var from=Hero.AimPoint;
        Vector3 end=target!=null?HullCenter(target):from+cmd.ShotDirection*26;
        from+=Vector3.ClampMagnitude(end-from,2.5f)*.5f;
        G.fx.PlayerShot(from,end);G.fx.Sound(EscapeSound.Shot,from,.33f);
        if(target==null)return;
        bool shield=target.actor==Boss&&!BossOpen;
        target.actor.Damage(shield?6:36,from);
        G.fx.Burst(end,shield?EscapeArt.Light:EscapeArt.Gold,3,.5f);
        if(!target.actor.Alive){
            G.fx.Burst(end,EscapeArt.Gold,11,1.35f);
            G.fx.Sound(EscapeSound.Explosion,end,.5f);
            aimRing.gameObject.SetActive(false);
        }
    }
    private Vector3 HullCenter(Rival r)=>r.hull.position+Vector3.up*(r.actor==Boss?1.75f:1.02f);

    // Deflect early around the same obstacles used for player collision.
    // Separate the inside and outside patrols before the channel narrows.
    private float PatrolLane(float x,float z,float side,bool chief)
    {
        float margin=chief?1.1f:.2f;
        foreach(var h in hazards){
            if(h.kind!=Hazard.Obstacle)continue;
            float dz=Mathf.Abs(z-h.z);
            float clear=h.d+margin+1;
            if(dz>clear+8)continue;
            float left=h.x-h.w-margin-.45f,right=h.x+h.w+margin+.45f;
            float lane=side<0?left:right;
            if(left< -10)lane=right;
            if(right>10)lane=left;
            float wanted=lane==left?Mathf.Min(x,lane):Mathf.Max(x,lane);
            x=Mathf.Lerp(x,wanted,Mathf.SmoothStep(0,1,1-(dz-clear)/8));
        }
        return Mathf.Clamp(x,-10,10);
    }
    private void RiverPatrol(Rival r,float dt)
    {
        var e=r.actor;bool chief=e==Boss;
        float age=time-r.birth;
        bool fast=chief&&e.health<=e.MaxHealth*.5f;
        if(chief)bossArmor=Mathf.Max(0,bossArmor-dt);
        // Longitudinal clearance still matters where the shoals funnel all boats into one lane.
        bool convoy=Boss!=null&&Boss.Alive;
        float follow=r.slot==0?(chief?9:7.8f):r.slot==1?(convoy?16.3f:13.9f):(convoy?22.2f:20);
        float z=P.z+follow+Mathf.Max(0,1-age*.82f)*.65f+Mathf.Sin(time*1.4f)*.72f;
        r.phase+=dt*(fast?1.35f:.88f);
        float x=chief?Mathf.Sin(r.phase)*7.2f:r.slot==2?Mathf.Sin(r.phase)*2:r.lane*(5.8f+Mathf.Sin(age*1.65f)*3);
        x=PatrolLane(x,z,r.lane,chief);
        float turn=Mathf.Clamp((x-r.hull.localPosition.x)/dt,-10,10);
        r.hull.localPosition=new Vector3(x,.06f*Mathf.Sin(age*5),z);
        r.hull.localRotation=Quaternion.Euler(1.75f*Mathf.Sin(time*3),Mathf.LerpAngle(r.hull.localEulerAngles.y,turn*1.5f,dt*6),-turn*.66f);
        e.transform.position=r.hull.position;
        if(r.armor!=null)r.armor.gameObject.SetActive(!BossOpen);
        bool clear=OpenWater(e.transform.position,Hero.transform.position);
        if(!clear){
            r.clock=Mathf.Max(r.clock,.94f);r.warned=false;r.flash.gameObject.SetActive(false);
            return;
        }
        r.clock-=dt;
        float delay=chief?(fast?.68f:.9f):.68f;
        bool sweep=chief&&e.health<e.MaxHealth*.67f&&r.turns%2==1;
        float radius=sweep?3.1f:chief?2.1f:1.35f;
        if(r.clock<=delay&&!r.warned){
            r.warned=true;r.aimLane=P.x;r.flash.gameObject.SetActive(true);
            if(chief)bossArmor=delay;
        }
        if(!r.warned)return;
        r.flash.localPosition=new Vector3(r.aimLane,.09f,P.z+1);
        r.flash.localScale=new Vector3(radius*2,.045f,7);
        if(r.clock>0)return;
        Vector3 mark=Point(r.aimLane,P.z);
        if(OpenWater(r.hull.position,mark)){
            G.fx.EnemyShot(HullCenter(r),mark);G.fx.Burst(mark,EscapeArt.Light,7,1);
            if(Mathf.Abs(P.x-r.aimLane)<radius)Impact(sweep?24:chief?19:10,"Move out of the amber lane",false);
        }
        r.turns++;r.warned=false;r.flash.gameObject.SetActive(false);
        r.clock=chief?(e.health<e.MaxHealth*.33f?1.54f:fast?1.83f:2.1f):1.88f;
        r.burstLane=r.aimLane;r.rounds=chief?2:1;r.burstTime=.11f;
        if(chief)bossArmor=0;
    }
}
