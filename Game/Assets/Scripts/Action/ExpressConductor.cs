using UnityEngine;

public sealed partial class InlandJourney
{
    private float conductorRest;
    private bool slam;
    private const float SlamRadius=3.45f;

    private void ConductorMarkers(Rival r)
    {
        r.flash.GetComponent<Renderer>().enabled=false;
        var path=EscapeArt.Pivot(r.flash,"Rush",Vector3.zero);
        for(int s=-1;s<=1;s+=2){
            Box(path,"Boundary",s*.49f,0,0,.052f,1,1,EscapeArt.Gold);
            Box(path,"Stripe",0,0,s*.48f,1,1,.032f,EscapeArt.Gold);
        }
        for(int j=-2;j<=2;j++)Box(path,"Dash",0,0,j*.18f,.09f,1,.085f,Paint(0xfa663c));
        var ring=EscapeArt.Pivot(r.flash,"Ring",Vector3.zero);
        for(int j=0;j<24;j++){
            float a=j*Mathf.PI/12;
            Box(ring,"Arc",Mathf.Sin(a)*.5f,0,Mathf.Cos(a)*.5f,.116f,1,.025f,EscapeArt.Gold)
                .localRotation=Quaternion.Euler(0,j*15,0);
        }
        r.armor=EscapeArt.Pivot(r.actor.transform,"Conductor badge",new Vector3(0,2.86f,0));
        Box(r.armor,"Panel",0,0,0,1.08f,.35f,.15f,Paint(0x213754));
        for(int j=-1;j<=1;j++)Box(r.armor,"Bar",j*.29f,0,-.1f,.16f,.25f,.12f,EscapeArt.Gold);
    }
    private void Conductor(Rival r,float dt)
    {
        var e=r.actor;
        r.armor.rotation=G.view.transform.rotation;
        bool fast=e.health<=e.MaxHealth*.5f;
        if(conductorRest>0){
            conductorRest=Mathf.Max(0,conductorRest-dt);
            e.Move(Vector3.zero,dt);return;
        }
        var delta=Flat(Hero.transform.position-e.transform.position);
        r.clock-=dt;
        if(!r.warned){
            slam=fast&&r.turns%2==1;
            float reach=slam?2.65f:9.6f;
            if(delta.sqrMagnitude>.01f)e.transform.rotation=Quaternion.Slerp(e.transform.rotation,Quaternion.LookRotation(delta),dt*12);
            if(delta.magnitude>reach)e.Move(e.ChaseDirection(Hero.transform.position)*(fast?9.4f:7.7f),dt);
            else if(!slam&&r.clock>0){
                float lateral=Origin.x+2.1f*r.lane-e.transform.position.x;
                e.Move(Vector3.right*Mathf.Clamp(lateral*5,-7,7),dt);
            }else e.Move(Vector3.zero,dt);
            BoundsCheck(e);
            if(r.clock>0||delta.magnitude>reach)return;
            r.warned=true;r.clock=slam?1.1f:fast?.78f:.98f;
            var start=e.transform.position;
            var v=Flat(Hero.transform.position-start);
            if(v.sqrMagnitude<.01f)v=Vector3.back;
            var end=Hero.transform.position+v.normalized*1.2f;
            end.x=Mathf.Clamp(end.x,Origin.x-Width,Origin.x+Width);
            end.z=Mathf.Clamp(end.z,1,Plan.Length+1);
            r.mark=end;
            var lane=Flat(end-start);
            var center=slam?start:start+lane*.5f;
            r.flash.position=new Vector3(center.x,.34f,center.z);
            r.flash.localScale=slam?new Vector3(SlamRadius*2,.06f,SlamRadius*2):new Vector3(2.35f,.06f,lane.magnitude+1);
            r.flash.rotation=slam||lane.sqrMagnitude<.01f?Quaternion.identity:Quaternion.LookRotation(lane);
            r.flash.GetChild(0).gameObject.SetActive(!slam);
            r.flash.GetChild(1).gameObject.SetActive(slam);
            r.flash.gameObject.SetActive(true);
            G.fx.Sound(EscapeSound.Alarm,start,.23f);
        }
        if(r.clock>0){e.Move(Vector3.zero,dt);return;}
        if(slam){
            if(delta.sqrMagnitude<SlamRadius*SlamRadius){
                G.DamagePlayer(24);
                if(G.Active)Hero.Move(Vector3.right*Mathf.Sign(delta.x)*.72f/dt,dt);
            }
        }else{
            var travel=Flat(r.mark-e.transform.position);
            e.Move(Vector3.ClampMagnitude(travel/dt,fast?19:16),dt);BoundsCheck(e);
            if(Flat(e.transform.position-Hero.transform.position).sqrMagnitude<=1.38f)G.DamagePlayer(28);
            else if(r.clock>-.83f&&travel.magnitude>.45f)return;
        }
        G.fx.Burst(e.transform.position,EscapeArt.Gold,9,1.2f);
        G.fx.Sound(EscapeSound.Hit,e.transform.position,.4f);
        conductorRest=fast?.62f:.92f;
        r.turns++;r.lane*=-1;r.warned=false;
        r.clock=fast?.48f:.72f;r.flash.gameObject.SetActive(false);
    }
}
