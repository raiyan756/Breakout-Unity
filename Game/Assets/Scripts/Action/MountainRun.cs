using UnityEngine;

public sealed partial class InlandJourney
{
    private const float CableSeconds=5.4f,CableLength=44;
    private Transform climber,rescueFlag,carriage;
    private bool rescued;
    private float cableX;
    private int gates;
    private bool committed;
    public bool OnCable=>Number==5&&zipping&&transit>0;
    private bool RescuePending=>Number==5&&Leg==1&&!rescued;
    private Vector3 Survivor=>Point(-3.55f,32);
    private void ResetMountain()
    {
        if(peakMesh!=null)Destroy(peakMesh);
        peakMesh=null;shelf=null;drifts.Clear();
        climber=rescueFlag=carriage=null;
        rescued=false;gates=0;cableX=0;committed=false;
    }
    private Danger NextLip()
    {
        foreach(var h in hazards)if(h.kind==Hazard.Gap&&P.z<h.z)return h;
        return null;
    }
    private EscapeActor ShelfGuard(Danger gap)
    {
        // A one-way jump must not strand a required enemy behind the player.
        foreach(var e in G.enemies)if(e!=null&&e.Alive&&e.spawn.z<gap.z)return e;
        return null;
    }
    private bool Aligned(Danger gap)=>Mathf.Abs(P.x-gap.x)<=gap.w;
    private Vector3 MountainTarget()
    {
        if(OnCable)return gates<2?Point(gates==0?-2.3f:2.3f,Plan.Length+GateAt(gates)):Point(0,Plan.Length+CableLength);
        if(RescuePending)return Survivor;
        var lip=NextLip();
        if(lip!=null){
            var sentry=ShelfGuard(lip);
            return sentry!=null?sentry.AimPoint:Point(lip.x,lip.z-lip.d-1.2f);
        }
        var guard=Nearest();
        return CloseOut&&guard!=null?guard.AimPoint:Goal;
    }
    private string MountainObjective()
    {
        if(OnCable)return gates==0?"Swing left":gates==1?"Swing right":"Reach the far side";
        if(transit>0)return "Cross the gap";
        if(RescuePending)return Near(Survivor,2.6f)?"Help the climber":"Find the climber";
        if(AtBeam())return "Duck under the beam";
        var gap=NextLip();
        if(gap!=null&&ShelfGuard(gap)!=null)return "Clear this ledge";
        if(gap!=null&&P.z>=gap.z-gap.d-8){
            if(!Aligned(gap))return P.x<gap.x?"Move right to the stripes":"Move left to the stripes";
            return AtJump()?"Jump from the stripes":"Reach the stripes";
        }
        if(Leg==3&&P.z>=68)return "Board the train";
        if(CloseOut&&Nearest()!=null)return "Clear the patrol";
        return Plan.Task;
    }
    private void Rescue()
    {
        rescued=true;rescueFlag.gameObject.SetActive(false);
        climber.localRotation=Quaternion.Euler(0,150,0);
        G.fx.Sound(EscapeSound.Success,Survivor,.58f);
        G.fx.Burst(Survivor,EscapeArt.Light,6,.7f);
        Hero.health=Mathf.Min(100,Hero.health+25);
        c.Tell("Climber safe. Follow the blue flags.",2);
    }
    private float ShelfPosition(float z,float home)
    {
        // Guards have their own shelf. Keep the whole controller off the void.
        foreach(var h in hazards){
            if(h.kind!=Hazard.Gap)continue;
            z=home<h.z?Mathf.Min(z,h.z-h.d-.72f):Mathf.Max(z,h.z+h.d+.72f);
        }
        return z;
    }
    private void Rockfall(Danger h,float dt)
    {
        // Each warning belongs to exactly one impact and one rolling stone.
        float t=Mathf.Repeat(time+h.offset,4.65f);
        float approach=Mathf.Clamp01(t/1.65f);
        bool warning=t<1.65f;
        h.indicator.gameObject.SetActive(warning);
        if(warning)h.indicator.localScale=Vector3.one*(.68f+.32f*approach);
        bool visible=t>.86f&&t<3.28f;
        h.shape.gameObject.SetActive(visible);
        if(t<.75f)h.bumped=false;
        if(!visible)return;
        float after=Mathf.Max(0,t-1.65f);
        float side=h.x<0?1:-1;
        float x=h.x+side*after*7.6f;
        float y=1.11f+Mathf.Max(0,1-Mathf.Pow(Mathf.Clamp01((t-.86f)/.79f),2))*8;
        y+=Mathf.Sin(Mathf.Min(1,after*2.6f)*Mathf.PI)*.66f;
        if(Mathf.Abs(x)>5.2f)y-=Mathf.Pow(Mathf.Abs(x)-5.2f,2);
        h.shape.localPosition=new Vector3(x,y,h.z);
        h.shape.Rotate(0,0,-side*dt*340,Space.World);
        if(after<dt&&t>=1.65f&&Mathf.Abs(P.z-h.z)<13){
            G.fx.Burst(Point(h.x,h.z),EscapeArt.Light,6,.85f);
            G.fx.Sound(EscapeSound.Hit,Point(h.x,h.z),.34f);
        }
        if(!h.bumped&&t>=1.65f&&Mathf.Abs(P.z-h.z)<h.d&&Mathf.Abs(P.x-x)<h.w){
            h.bumped=true;c.Run.challengeFailed=true;Impact(21,"Wait for the rock to roll past");
        }
    }
    private static float GateAt(int index)=>index==0?15:31;
    private void StartCable()
    {
        takeoff=Hero.transform.position;
        zipping=true;transit=CableSeconds;gates=0;cableX=0;committed=false;
        Hero.transform.rotation=Quaternion.identity;Hero.velocity=Vector3.zero;
        Hero.gun.gameObject.SetActive(false);
        carriage.gameObject.SetActive(true);
        G.fx.Sound(EscapeSound.Whoosh,takeoff,.65f);
    }
    private void CableRide(float stick,float dt)
    {
        transit=Mathf.Max(0,transit-dt);
        time+=dt;elapsed+=dt;hurtDelay-=dt;
        G.CampaignCombat(default,dt,false);
        if(!G.Active)return;
        float t=1-transit/CableSeconds;
        float dist=t*CableLength;
        // Releasing the stick holds the current swing until the landing.
        if(!committed)cableX=Mathf.Clamp(cableX+stick*dt*5.7f,-2.65f,2.65f);
        if(gates<2){
            float remaining=GateAt(gates)-dist;
            float side=gates==0?-1:1;
            // The safety line pulls the rider clear after a missed approach.
            // Resolve each gate once and release control after the rear edge.
            if(remaining<=2.5f&&!committed){
                committed=true;
                if(cableX*side<.96f){
                    c.Run.challengeFailed=true;
                    Impact(24,"Swing toward the green side");
                    if(!G.Active)return;
                }else G.fx.Sound(EscapeSound.Pickup,Hero.transform.position,.33f);
            }
            if(committed){
                cableX=Mathf.MoveTowards(cableX,side*2.15f,dt*24);
                if(remaining<=1)cableX=side*2.15f;
                if(remaining<-.94f){gates++;committed=false;}
            }
        }
        float latch=Mathf.SmoothStep(0,1,t*7);
        float x=Mathf.Lerp(takeoff.x-Origin.x,cableX,latch)*(1-Mathf.SmoothStep(0,1,(t-.81f)/.19f));
        float z=Mathf.Lerp(takeoff.z,Plan.Length,latch)+dist;
        float lift=1.3f*latch*(1-Mathf.SmoothStep(0,1,(t-.85f)/.15f));
        var p=Point(x,z)+Vector3.up*lift;
        G.Teleport(p);
        carriage.localPosition=new Vector3(0,4.72f,z);
        var line=carriage.GetChild(0);
        var arm=new Vector3(x,lift-2.92f,0);
        line.localPosition=arm*.5f;line.localScale=new Vector3(.095f,arm.magnitude,.095f);
        line.localRotation=Quaternion.FromToRotation(Vector3.down,arm);
        AnimateWorld(dt);
        if(transit<=0){Hero.gun.gameObject.SetActive(true);zipping=false;Next();}
    }
}
