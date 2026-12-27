using UnityEngine;
using System.Collections.Generic;

public sealed partial class InlandJourney
{
    private readonly List<Transform> turbines=new List<Transform>();
    private Transform Bike(){
        var bike=EscapeArt.Pivot(world,"Outrider",Vector3.zero);
        for(int side=-1;side<=1;side+=2){
            var tire=EscapeArt.Part(bike,"Tire",new Vector3(0,.48f,side*.99f),new Vector3(.95f,.16f,.95f),Paint(0x273544),PrimitiveType.Cylinder);
            tire.localRotation=Quaternion.Euler(0,0,90);
            Box(bike,"Fork",0,.76f,side*.83f,.21f,1.02f,.21f,Paint(0xfeb13e)).localRotation=Quaternion.Euler(-side*19,0,0);
        }
        Box(bike,"Body",0,.91f,.05f,.72f,.66f,1.64f,Paint(0xd34832));
        Box(bike,"Rider",0,1.52f,.06f,.71f,.92f,.54f,Paint(0x35465a)).localRotation=Quaternion.Euler(24,0,0);
        EscapeArt.Part(bike,"Helmet",new Vector3(0,2,.31f),Vector3.one*.64f,Paint(0xffc441),PrimitiveType.Sphere);
        Box(bike,"Handlebar",0,1.45f,.68f,1.04f,.12f,.19f,Paint(0x254253));
        return bike;
    }
    private Transform depotFuel;
    private bool FuelNeeded=>Number==7&&Leg==0&&depotFuel!=null&&depotFuel.gameObject.activeSelf;
    private Vector3 FuelPoint=>Point(-4,20);
    private float Wind=>Number==7&&Leg==2&&started&&P.z>22&&P.z<217?
        Mathf.Sin(time*1.7f)*(1.7f+1.6f*Mathf.Sin(time*.72f))*Mathf.Clamp01(speed/12):0;
    private void TakeFuel()
    {
        depotFuel.gameObject.SetActive(false);
        G.fx.Sound(EscapeSound.Pickup,Hero.AimPoint,.55f);
        c.Tell("Fuel secured. Clear the depot and take the truck.",2);
    }
    private void RoadSet()
    {
        if(!Driving){
            depotFuel=EscapeArt.Pivot(world,"Fuel can",new Vector3(-4,.63f,20));
            Box(depotFuel,"Can",0,0,0,.94f,1.25f,.72f,Paint(0xffbc36));
            Box(depotFuel,"Handle",0,.78f,0,.43f,.18f,.28f,Paint(0x683e26));
            Box(depotFuel,"Band",0,0,0,1,.26f,.78f,Paint(0xb54e28));
            for(int s=-1;s<=1;s+=2)for(int j=0;j<5;j++){
                int z=7+j*12;
                Block("Freight bay",s*12,1.65f,z,3.2f,3.3f,8.6f,j%2==0?0x44828b:0xc26543);
                for(int i=-1;i<=1;i++)Block("Seam",s*12,3.34f,z+i*3,3.28f,.12f,.16f,0xecc389);
            }
            return;
        }
        VehicleReticle();
        // Keep the pickups on the open shoulder, away from truck crossings.
        if(Leg==2){Repair(-5,32);Repair(5,134);Repair(-5,202);}
        else {Repair(5,55);Repair(-5,118);}
        if(Leg==3){
            int z=Plan.Length;
            for(int s=-1;s<=1;s+=2){
                Block("Shelter wall",s*10,2.18f,z+4,11,4.4f,7,0x7a7d73);
                Block("Entry strip",s*4.55f,2.05f,z+.4f,.4f,4.1f,.3f,0x3ff59b);
                for(int j=0;j<4;j++)Block("Safety paint",s*(6+j*2.35f),2.15f,z+.46f,.66f,4,.14f,0xffca4e)
                    .localRotation=Quaternion.Euler(0,0,s*19);
            }
            Block("Shelter",0,4.7f,z+5,31,.72f,8,0xa7b8ac);
            Block("Entrance",0,2,z+7.2f,10,4.1f,.29f,0x355362);
        }
    }
    private void RoadRival(Rival r,float dt)
    {
        var e=r.actor;bool king=e==Boss;
        bool fast=king&&e.health<=e.MaxHealth*.5f;
        r.phase+=dt*(fast?1.82f:1.22f);
        float age=time-r.birth;
        // The leading vehicle owns the charge lane. Escorts keep the rear lanes clear.
        bool convoy=Boss!=null&&Boss.Alive;
        float follow=r.slot==0?(king?9:7.7f):r.slot==1?(convoy?16.3f:14.4f):(convoy?22.4f:20.5f);
        float z=P.z+follow+Mathf.Max(0,1-age*.9f)*.65f;
        float x=king?Mathf.Sin(r.phase)*6.5f:r.slot==2?Mathf.Sin(r.phase)*2:r.lane*(5.3f+2.6f*Mathf.Sin(r.phase));
        bool ram=king&&r.turns%2==0||!king&&r.slot==0&&!r.bike&&r.turns%3==2;
        r.clock-=dt;
        float warning=ram?(fast?.84f:1.02f):.61f;
        if(!r.warned&&r.clock<=warning){
            r.aimLane=P.x;r.warned=true;r.flash.gameObject.SetActive(true);
        }
        if(r.warned){
            r.flash.localPosition=new Vector3(r.aimLane,.16f,P.z+2.1f);
            r.flash.localScale=new Vector3(ram?4.7f:2.9f,.065f,8.6f);
            if(ram){
                x=Mathf.Lerp(x,r.aimLane,Mathf.SmoothStep(0,1,(warning-r.clock)*3.1f));
                z=Mathf.Lerp(z,P.z+5.9f,Mathf.SmoothStep(0,1,1-r.clock/.54f));
            }
        }
        x=PatrolLane(x,z,r.lane,king);
        Vector3 dest=new Vector3(x,0,z);
        if(r.slot==0&&r.turns>0&&!r.warned)dest=Vector3.MoveTowards(r.hull.localPosition,dest,dt*26);
        if(r.slot==0)dest.z=Mathf.Clamp(dest.z,P.z+5.9f,P.z+follow+.65f);
        float turn=Mathf.Clamp((dest.x-r.hull.localPosition.x)/dt,-10,10);
        r.hull.localPosition=dest;
        r.hull.localRotation=Quaternion.Slerp(r.hull.localRotation,Quaternion.Euler(0,turn*1.1f,-turn*.55f),dt*7);
        e.transform.position=r.hull.position;
        if(!king&&!OpenWater(e.transform.position,Hero.transform.position)){
            r.clock=.75f;r.warned=false;r.flash.gameObject.SetActive(false);return;
        }
        if(r.clock>0)return;
        var mark=Point(r.aimLane,P.z);
        if(!ram)G.fx.EnemyShot(HullCenter(r),mark);
        if(ram&&Mathf.Abs(P.x-r.aimLane)<2.35f)sideSpeed=(P.x<r.aimLane?-1:1)*9;
        G.fx.Burst(mark,EscapeArt.Gold,6,1);
        if(Mathf.Abs(P.x-r.aimLane)<(ram?2.35f:1.45f))Impact(ram?(king?26:17):king?17:9,"Leave the amber lane",false);
        r.flash.gameObject.SetActive(false);r.warned=false;r.turns++;
        r.clock=king?(e.health<e.MaxHealth*.33f?1.33f:fast?1.62f:1.95f):r.bike?1.27f:1.55f;
        if(!ram){r.burstLane=r.aimLane;r.rounds=king?4:2;r.burstTime=.1f;}
    }
}
