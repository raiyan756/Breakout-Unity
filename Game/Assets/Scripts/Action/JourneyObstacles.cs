using UnityEngine;
using System.Collections.Generic;

public sealed partial class InlandJourney
{
    private enum Hazard { Obstacle, Mud, Gap, Rock, Beam, Laser, Traffic }
    private sealed class Danger
    {
        public Hazard kind;
        public bool bumped;
        public Transform shape,indicator;
        public float x,z,w,d,offset;
    }
    private readonly List<Danger> hazards=new List<Danger>();
    private void Mark(Hazard kind,Transform shape,float w,float d,Transform indicator=null)
    {
        var p=shape.localPosition;
        hazards.Add(new Danger{kind=kind,shape=shape,indicator=indicator,x=p.x,z=p.z,w=w,d=d,offset=hazards.Count*.93f});
    }
    private float transit,duck,climbTime;
    public bool Climbing=>climbTime>0;
    public float Reach=>Climbing?Mathf.Sin(climbTime*Mathf.PI):0;
    private void BeginClimb(){
        takeoff=Hero.transform.position;
        climbTime=1;
        Hero.velocity=Vector3.zero;Hero.transform.rotation=Quaternion.identity;
        Hero.gun.gameObject.SetActive(false);
        c.Controls.ClearInput();
    }
    private void Climb(float dt){
        climbTime=Mathf.Max(0,climbTime-dt);
        float t=1-climbTime;
        var basePoint=Goal+Vector3.forward*.32f;
        Vector3 p=Vector3.Lerp(takeoff,basePoint,Mathf.SmoothStep(0,1,t*3.3f));
        p.y+=Mathf.SmoothStep(0,1.52f,(t-.19f)*1.5f);
        p.z+=Mathf.SmoothStep(0,1.49f,(t-.72f)*3.58f);
        G.Teleport(p);
        if(climbTime>0)return;
        Hero.gun.gameObject.SetActive(G.HasGun);
        Next();
    }
    public float JumpPose=>transit>0&&!zipping?Mathf.Sin(Mathf.PI*Mathf.Clamp01(transit/.78f)):0;
    public bool RidingLine=>transit>0&&zipping;
    private Vector3 takeoff,landing;
    private bool zipping;
    private Danger Ahead(Hazard kind,float distance)
    {
        foreach(var h in hazards)if(h.kind==kind&&P.z>=h.z-h.d-distance&&P.z<=h.z+h.d)return h;
        return null;
    }
    private bool AtJump()
    {
        var lip=Ahead(Hazard.Gap,Number==5?5:3.9f);
        return CanCross&&lip!=null&&P.z<lip.z&&(Number!=5||Aligned(lip))&&ShelfGuard(lip)==null;
    }
    private bool AtBeam()=>duck<=0&&Ahead(Hazard.Beam,4.3f)!=null;
    private void BeginJump()
    {
        var gap=Ahead(Hazard.Gap,Number==5?5:3.9f);
        if(gap==null)return;
        takeoff=Hero.transform.position;landing=Point(Number==5?Mathf.Lerp(P.x,gap.x,.55f):P.x,gap.z+gap.d+1.3f);
        zipping=false;transit=.78f;Hero.dodgePose=.35f;Hero.velocity=Vector3.zero;
        G.fx.Sound(EscapeSound.Whoosh,takeoff,.4f);
    }
    private void BeginZip()
    {
        takeoff=Hero.transform.position;landing=Point(Plan.Lane,Plan.Length+11);
        zipping=true;transit=1.6f;Hero.velocity=Vector3.zero;G.fx.Sound(EscapeSound.Whoosh,takeoff,.7f);
    }
    private void Ride(float dt)
    {
        transit=Mathf.Max(0,transit-dt);
        float t=1-transit/(zipping?1.6f:.78f);
        G.Teleport(Vector3.Lerp(takeoff,landing,t)+Vector3.up*Mathf.Sin(Mathf.PI*t)*(zipping?1.2f:2.25f));
        if(started)elapsed+=dt;
        if(departing){
            platformTrain.localPosition=Vector3.right*(1.8f*t);
            if(transit==0)Next();
            return;
        }
        if(Number==9&&companion!=null){
            var foot=Hero.transform.position;
            companion.position=new Vector3(foot.x+1.1f,Mathf.Max(0,foot.y-1.05f),foot.z-.7f);
            if(!zipping&&P.z<Front){Fail("The roof collapsed.");return;}
        }
        if(OnRoof){time+=dt;SignalCrossing(dt,P.z);if(!G.Active)return;}
        if(Number==5){
            time+=dt;hurtDelay-=dt;
            foreach(var h in hazards)if(h.kind==Hazard.Rock)Rockfall(h,dt);
            if(Chased&&P.z<Front){Fail("Avalanche caught you.");return;}
        }
        AnimateWorld(dt);
        if(transit==0&&zipping)Next();
    }
    private void GroundInput(ref EscapeCommand cmd)
    {
        if(Number==4)JungleMotion(ref cmd);
        if(Number==6||InRapids||Number==5&&Leg==3)Hero.model.localScale=Vector3.Scale(originalScale,new Vector3(1,duck>0?.56f:1,1));
    }
    private void Obstacles(float dt,float previousZ)
    {
        if(!started)return;
        if(Chased&&P.z<Front){Fail(Number==5?"Avalanche caught you.":Number==4?"Swept away by the flood.":"The roof collapsed.");return;}
        if(Number==6){SignalCrossing(dt,previousZ);if(!G.Active)return;}
        if(Timed){limit=Mathf.Max(0,limit-dt);if(limit<=0){Fail("The bridge gave way.");return;}}
        if(Number==8&&Leg==2){
            air-=dt;
            if(air<=0){Fail("Out of air.");return;}
        }
        foreach(var h in hazards){
            if(!G.Active)return;
            float dz=P.z-h.z,dx=P.x-h.x;
            bool across=Mathf.Abs(dz)<h.d,hit=across&&Mathf.Abs(dx)<h.w;
            switch(h.kind){
                case Hazard.Obstacle: break; // Swept vehicle collision is handled by Drive.
                case Hazard.Gap:
                    if(across){
                        StartFall(OnRoof?"Missed the next car.":"Missed the jump.",Vector3.forward*Mathf.Sign(h.z-previousZ)*.62f);
                        return;
                    }
                    break;
                case Hazard.Rock:
                    Rockfall(h,dt);
                    break;
                case Hazard.Beam:
                    if(across&&duck<=0)Impact(22,"Duck at amber signs",!InRapids);
                    break;
                case Hazard.Laser:
                    bool live=Mathf.Repeat(time+h.offset,3.7f)<2.2f;
                    h.shape.gameObject.SetActive(live);h.indicator.gameObject.SetActive(!live);
                    if(!live)h.bumped=false;
                    if(live&&across){
                        if(!h.bumped){Impact(20,"Cross on green",false);if(Number==8)LabAlarm();}
                        h.bumped=true;
                        float edge=previousZ>h.z?1:-1;
                        if(G.Active)G.Teleport(Point(P.x,h.z+edge*(h.d+.03f)));
                    }
                    break;
                case Hazard.Traffic:
                    CityTraffic(h,across);
                    break;
            }
        }
    }
}
