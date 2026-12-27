using UnityEngine;

public sealed partial class InlandJourney
{
    // Progress is local to this checkpoint. The marker, action button and
    // objective all read the same list, including when backtracking.
    private int trailStep;
    private readonly Transform[] trailSigns=new Transform[3];
    private Transform bridgeLeaf,winchWheel,waterfall;
    private float lowering;
    private bool InRapids=>Number==4&&Leg==2;
    private bool FindingTrail=>Number==4&&(Leg==0&&trailStep<3||Leg==1&&trailStep<2);
    private Vector3 TrailPoint(int i)
    {
        if(Leg==1)return i==0?Point(-5.5f,21):Point(5.5f,46);
        return i==0?Point(4,13):i==1?Point(-4,31):Point(4,48);
    }
    private void ResetTrail()
    {
        slats.Clear();trailStep=0;lowering=0;
        bridgeLeaf=winchWheel=waterfall=null;hunterDash=false;hunterCrest=null;
        System.Array.Clear(trailSigns,0,trailSigns.Length);
    }
    private string TrailObjective {
        get {
            if(lowering>0)return "Lowering bridge";
            if(FindingTrail)return Leg==0?"Read tracks   "+trailStep+" / 3":"Release locks   "+trailStep+" / 2";
            if(Leg==2&&P.z<43)return AtBeam()?"Duck under the trunk":P.z<11?"Reach the bridge":"Outrun the flood";
            if(Boss!=null&&Boss.Alive)return bossWarning!=null&&bossWarning.gameObject.activeSelf?
                (hunterDash?"Dodge the rush":"Leave the gold mark"):"Defeat the Hunter";
            if(CloseOut&&Nearest()!=null)return "Clear the patrol";
            if(Leg==3&&Boss!=null)return "Search the map case";
            return Plan.Task;
        }
    }
    private Vector3 TrailTarget()
    {
        if(FindingTrail)return TrailPoint(trailStep);
        if(InRapids&&P.z<42)return Point(0,P.z<10?11:42);
        if(Leg==3&&Boss!=null&&Boss.Alive)return Boss.AimPoint;
        var guard=Nearest();
        return CloseOut&&guard!=null?guard.AimPoint:Goal;
    }
    private void ReadTrail()
    {
        var sign=trailSigns[trailStep];
        sign.gameObject.SetActive(false);
        var at=TrailPoint(trailStep++);
        G.fx.Sound(EscapeSound.Pickup,at,.6f);
        G.fx.Burst(at,EscapeArt.Light,7,.7f);
        if(Leg==1){
            // The whole locking post retracts, leaving a flush green plate.
            Block("Socket",at.x-Origin.x,.025f,at.z,1.55f,.06f,1.52f,0x526962);
            Block("Released pin",at.x-Origin.x,.072f,at.z,.84f,.05f,.84f,0x5ee4a1);
            c.Tell(trailStep==1?"First lock open. Find the second.":"Both locks open. Reach the winch.",2);
        }else c.Tell(trailStep==1?"Fresh tracks by the mud.":trailStep==2?"A torn strap. He went east.":"The tracks lead to the falls.",1.9f);
    }
    private void LowerBridge(float dt)
    {
        lowering=Mathf.Max(0,lowering-dt);
        float t=1-lowering/1.45f;
        bridgeLeaf.localRotation=Quaternion.Euler(-75*(1-Mathf.SmoothStep(0,1,t)),0,0);
        winchWheel.localRotation=Quaternion.Euler(0,0,t*540);
        AnimateWorld(dt);
        if(lowering==0)Next();
    }
    private void JungleMotion(ref EscapeCommand cmd)
    {
        foreach(var h in hazards){
            if(h.kind!=Hazard.Mud)continue;
            float dx=(P.x-h.x)/h.w,dz=(P.z-h.z)/h.d;
            if(dx*dx+dz*dz<1){cmd.move*=.52f;break;}
        }
        // Correct small diagonal thumb drift on the bridge, but leave
        // deliberate sidesteps and dodges under player control.
        if(InRapids&&P.z>9&&P.z<38&&cmd.move.y>.5f&&Mathf.Abs(cmd.move.x)<.28f)
            cmd.move.x=Mathf.Clamp(-P.x*.52f,-.45f,.45f);
    }

    private bool hunterDash;
    private Transform hunterCrest;
    private void Hunter(Rival r,float dt)
    {
        var e=r.actor;
        bool enraged=e.health<=e.MaxHealth*.5f;
        if(hunterCrest==null){
            hunterCrest=EscapeArt.Pivot(e.transform,"Hunter crest",new Vector3(0,2.98f,0));
            for(int side=-1;side<=1;side+=2)
                Box(hunterCrest,"Chevron",side*.22f,0,0,.58f,.16f,.24f,Paint(0xe93f27)).localRotation=Quaternion.Euler(0,0,side*31);
        }
        hunterCrest.rotation=G.view.transform.rotation;
        Vector3 delta=Flat(Hero.transform.position-e.transform.position);
        float distance=delta.magnitude;
        r.clock-=dt;
        if(!r.warned){
            // Run for a different tree between warnings. Pursue the player
            // directly if the trail bends out of sight.
            bool visible=G.ClearSight(e.AimPoint,Hero.AimPoint,e,Hero);
            float lane=r.lane*6.3f;
            float z=Mathf.Clamp(P.z+(P.z<Plan.Length-7?6:-6),3,Plan.Length-2);
            Vector3 dest=Point(lane,z);
            bool pursue=!visible||distance>14;
            Vector3 offset=Flat(dest-e.transform.position);
            Vector3 dir=pursue?e.ChaseDirection(Hero.transform.position):offset.normalized;
            if(!pursue&&offset.magnitude<1.1f){r.lane*=-1;dir=Vector3.zero;}
            if(distance<3&&visible)dir=-delta.normalized;
            e.Move(dir*(enraged?9.7f:7.8f),dt);
            BoundsCheck(e);
            if(delta.sqrMagnitude>.01f)e.transform.rotation=Quaternion.Slerp(e.transform.rotation,Quaternion.LookRotation(delta),12*dt);
            if(r.clock>0||distance>15||!G.ClearSight(e.AimPoint,Hero.AimPoint,e,Hero))return;
            hunterDash=enraged&&r.turns%2==1;
            r.warned=true;r.mark=Hero.AimPoint;
            r.clock=hunterDash?.96f:enraged?.68f:.91f;
            var path=Flat(r.mark-e.AimPoint);
            var mid=hunterDash?e.transform.position+path*.5f:r.mark;
            r.flash.position=new Vector3(mid.x,.13f,mid.z);
            r.flash.localScale=hunterDash?new Vector3(2.8f,.05f,path.magnitude+1):new Vector3(2.4f,.05f,2.4f);
            r.flash.rotation=hunterDash&&path.sqrMagnitude>.01f?Quaternion.LookRotation(path):Quaternion.identity;
            r.flash.gameObject.SetActive(true);
        }
        e.AimGunAt(r.mark);
        if(r.clock>0){e.Move(Vector3.zero,dt);return;}
        if(hunterDash){
            Vector3 toMark=Flat(r.mark-e.AimPoint);
            e.Move(Vector3.ClampMagnitude(toMark/dt,17),dt);
            BoundsCheck(e);
            if(Flat(e.transform.position-Hero.transform.position).sqrMagnitude<2.25f&&G.ClearSight(e.AimPoint,Hero.AimPoint,e,Hero))
                Impact(26,"Sidestep the marked path",false);
            else if(r.clock>-.9f&&toMark.magnitude>.62f)return;
            G.fx.Burst(e.transform.position,EscapeArt.Gold,6,.72f);
        }else{
            G.GunProjectile(e,r.mark,32,17);e.MuzzleTime=.1f;
            G.fx.Sound(EscapeSound.Shot,e.transform.position,.48f);
        }
        r.warned=false;r.flash.gameObject.SetActive(false);r.turns++;
        r.lane=e.transform.position.x>Origin.x?-1:1;
        r.clock=enraged?.94f:1.28f;
    }
}
